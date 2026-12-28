// Digging and placing: the moves as data, a check, and the pictures. Plain Node: no Unity, no browser.
//   node docs/design-system/tools/dig-and-place.mjs            art/dig-and-place.json: the six moves in the form of mask-motion.json, and all other numbers
//   node docs/design-system/tools/dig-and-place.mjs check      the blow falls at Progress 1, both hands are on the tool, nothing is hidden or near a danger's colour, the game's 14 moves are as they were, also in mask-motion-next.json, byte for byte
//   node docs/design-system/tools/dig-and-place.mjs motion     art/mask-motion-next.json: the game's mask-motion.json with the six moves in it, after Hurt. The Lead copies it over the game's own when the C# is written (ticket U10)
//   node docs/design-system/tools/dig-and-place.mjs picture    pictures/dig-and-place.png: at game size, in full light and in a third of it
//   node docs/design-system/tools/dig-and-place.mjs moments    pictures/dig-moments.png: each move step by step, and the cracks on every kind of Block
//   node docs/design-system/tools/dig-and-place.mjs moving     pictures/dig-moving.png: two seconds that move (a PNG with frames, any browser plays it)
// The moves themselves: art/dig-motion.js. How the game uses them: dig-and-place.md.
import { execFileSync } from 'node:child_process';
import { readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { crc32, deflateSync } from 'node:zlib';
import { hash, light } from '../../sandbox/look/brush.mjs';
import { screen, writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { KINDS, Scene, lamp } from '../../sandbox/look/step-1/scene.mjs';
import { write } from '../../sandbox/look/words.mjs';
import { drawn } from './drawn.mjs';
import { colours } from './hill-ram.mjs';
import { Picture } from './painted.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), root = join(base, '../..'), load = createRequire(import.meta.url), say = console.log, RAD = Math.PI / 180, B = 80, SIZE = 0.8, SCREEN = 77;
const Dig = load(join(base, 'art/dig-motion.js')), Rig = load(join(base, 'art/mask-rig.js')), Masks = load(join(base, 'art/mask-motion.js')), Art = load(join(base, 'art/lantern-art.js'));
const PLAIN = JSON.parse(readFileSync(join(base, 'plain-blocks.json'), 'utf8')).blocks;

// ---------------------------------------------------------------- What belongs to each kind of Block
/** How solid a crack lies on its Block: the white ones on firm ground would shout louder than the players. */
const STRENGTH = { 'crack-firm': 0.65, 'crack-loose': 1 }, CRUMB_LIGHT = 2.6;
/** The frame shines by itself, so in the dark it must stay below the players' flames. far is half as strong in its picture already. */
const AIM = { target: 0.75, second: 0.5, no: 0.75, far: 1 };
const SOFT = ['MeadowSoil', 'Rubble', 'Silt'], WOOD = ['Timber', 'HouseTimber'];
/** Cracks go by how a Block is dug (BlockType: Loose or Firm), crumbs by what it is made of. Their colour is the plain Block's lighter one, so both passes have the same. */
const kinds = () => Object.fromEntries(Object.entries(PLAIN).filter(([, q]) => q.hardness).map(([name, q]) => [name, { cracks: q.ground === 'Loose' ? 'crack-loose' : 'crack-firm', crumbs: SOFT.includes(name) ? 'soft' : WOOD.includes(name) ? 'wood' : 'stone', tint: TINT[name] ?? q.top }]));
/** The crumbs' colour, where the plain Block's lighter one would not do: grass on soil, and wood and stone that would look orange or blue beside a player. */
const TINT = { MeadowSoil: '#7d6552', Stone: '#79837f', HardStone: '#596066', BrassOre: '#a08a55', ColdIronOre: '#8b999f', Timber: '#8f7d69', HouseTimber: '#84725f', Brick: '#84675f', Silt: '#94866c' };
const TOOLS = { Pick: { 1: 'hand-scrap-pick', 3: 'hand-bell-pick' }, Axe: { 1: 'hand-axe', 2: 'hand-snipper-axe' }, Hammer: { 1: 'hand-hammer', 2: 'hand-snipper-hammer' } };

async function data() {
  const { move } = await import('./build-parts.mjs'), { grip, ...feel } = Dig.FEEL;
  return { about: 'Made by tools/dig-and-place.mjs. Never edit by hand: the moves are in art/dig-motion.js. moves: as in mask-motion.json. In a dig, time is the share of one blow, 0 and 1 are the blow. turnedOver: draw the tool with sy = -1.', feel, turnedOver: ['digUp'], tools: TOOLS, cracks: STRENGTH, aim: AIM, crumbs: Dig.CRUMBS, kinds: kinds(), moves: Object.entries(Dig.CLIPS).map(([n, c]) => move(n, c)) };
}
const FILE = join(base, 'art/dig-and-place.json'), text = d => `{\n${Object.entries(d).map(([k, v]) => ` "${k}": ${k === 'moves' ? `[\n${v.map(m => '  ' + JSON.stringify(m)).join(',\n')}\n ]` : JSON.stringify(v)}`).join(',\n')}\n}\n`;

// ---------------------------------------------------------------- A player in a scene
const arts = new Map(), artOf = who => { if (!arts.has(who)) arts.set(who, new Map([...Rig.body(who), ...Rig.face(who), ...Rig.fire(who)].map(q => [q.name, q.art]))); return arts.get(who); };
const svg = (who, list, over = '') => `<g transform="${over}">${list.map(q => `<g transform="translate(${q.x.toFixed(2)} ${q.y.toFixed(2)}) rotate(${q.turn.toFixed(2)}) scale(${q.sx} ${q.sy})">${artOf(who).get(q.part)}</g>`).join('')}</g>`;
/** What the body does by itself, after a while of it. */
function body(who, clip, { ahead = 0, up = 0, time = 0.3 } = {}) { const p = new Masks.MaskPuppet(who, { seed: who === 'reed' ? 1.7 : 0.4 }); p.play(clip); for (let t = 0; t < time; t += 1 / 60) p.update(1 / 60, ahead, up); return p; }
/** move: 'digLevel' and so on. t: phase of a dig, or seconds of a push. free: 'one' when it hangs or is bent. */
function posed(who, { below = body(who, 'idle').update(1 / 60, 0, 0), move, t = 0, far = 1, free = 'both', stands = true }) { return move ? { ...below, ...Dig.onTop(below, Dig.sample(move, t, far), { free, stands }) } : below; }
/** Lays them into a Scene. dim: how much light falls on them; flame and eyes shine by themselves, a tool is seen as they are. Gives the hands, in Blocks. */
function person(s, who, x, foot, face, pose, { item, over = false, dim = 1, held, thread } = {}) {
  const list = Rig.place(who, pose, { shine: 0 }), R = Math.round(1.1 * B), UP = Math.round(2.1 * B), HIGH = UP + Math.round(0.25 * B), px = Math.round(x * B), py = Math.round(foot * B), k = SIZE * B / 100, at = pose.weapon == null ? -1 : list.findIndex(q => q.part === 'weapon'), fire = list.findIndex(q => q.part === 'thigh'), eyes = list.length - 1;
  const lay = (from, to, much) => { if (to <= from) return; const q = drawn(svg(who, list.slice(from, to).filter(p => p.part !== 'glow'), `scale(${face} 1)`), R * 2, HIGH, { x: R, y: UP, scale: k }); for (let v = 0; v < HIGH; v++) for (let u = 0; u < R * 2; u++) { const X = px - R + u, Y = py - UP + v, o = (v * R * 2 + u) * 4, a = q.p[o + 3]; if (a <= 0 || X < 0 || Y < 0 || X >= s.wide || Y >= s.high) continue; const i = (Y * s.wide + X) * 3; for (let c = 0; c < 3; c++) s.rgb[i + c] = q.p[o + c] * much + s.rgb[i + c] * (1 - a); } };
  const front = list.findLast(q => q.part.startsWith('hand-')), back = list.find(q => q.part.startsWith('hand-')), place = q => [x + face * q.x * SIZE / 100, foot + q.y * SIZE / 100], [hx, hy] = place(front);
  s.soft(x, foot - 0.9, 1.3, light(Art.WHO[who].colour), 0.05 * (dim < 1 ? 1.6 : 1)); lay(0, fire, 1); if (thread) thread(place(back));
  const w = at >= 0 ? list[at] : null; lay(fire, at >= 0 ? at : list.indexOf(front) - 2, dim); if (w && item) s.piece('hand', item, hx, hy, { own: true, tint: [dim, dim, dim], turn: face * w.turn, sx: face, sy: over ? -1 : 1 }); if (held) s.piece('icons', held, hx + face * 0.12, hy - 0.02, { own: true, tint: [dim, dim, dim], size: 0.4 });
  lay(at >= 0 ? at + 1 : list.indexOf(front) - 2, eyes, dim); lay(eyes, eyes + 1, 1); return { hand: [hx, hy], back: place(back) };
}
/** Crumbs of a blow t seconds ago at x, y. */
function crumbs(s, kind, x, y, side, t, many, seed, dim = 1, floor = 1e9) { const q = kinds()[kind], tint = light(q.tint).map(v => v * CRUMB_LIGHT * dim); for (let i = 0; i < many; i++) { const h = k => hash(seed * 13 + i, k, 912), c = Dig.crumb(t, h(1), h(2), h(3), side), Y = y + 0.7 * (h(5) - 0.5) - (c?.y ?? 0); if (c && Y < floor) s.piece('marks', `crumb-${Dig.CRUMBS.kinds[q.crumbs] + Math.floor(3 * h(4))}`, x + c.x, Y, { own: true, tint, turn: c.turn, size: c.size }); } }
const crack = (s, kind, x, y, k) => { const q = kinds()[kind]; s.piece('ground', `${q.cracks}-${k}`, x, y + 1, { much: STRENGTH[q.cracks] }); };
/** Everything lit gets a third of its light; what is drawn after this shines by itself or brings its own dimming. */
const darken = (s, k) => { for (let i = 0; i < s.rgb.length; i++) s.rgb[i] *= k; };
const whole = (s, per = SCREEN) => { const file = join(tmpdir(), `dig-${process.pid}.png`); writePng(file, screen(s.rgb, s.wide, s.high), 1); const q = Picture.open(file).smaller(0, 0, Math.floor(s.wide / B) * per, Math.floor(s.high / B) * per, per / B); rmSync(file); return q; };
const under = (page, q, x, y) => { for (let v = 0; v < q.h && v + y < page.h; v++) page.p.set(q.p.subarray(v * q.w * 4, (v * q.w + Math.min(q.w, page.w - x)) * 4), ((v + y) * page.w + x) * 4); };
const finish = (page, name, words) => { const raw = join(tmpdir(), `dig-raw-${process.pid}.png`), out = join(base, 'pictures', name); writePng(raw, page.bytes()); write(raw, out, words); rmSync(raw); say(out); };
/** A thread from a hand to where it holds: ink, then pale. */
const rope = (s, to) => from => { for (const [r, c, a] of [[0.045, '#0b111b', 0.9], [0.022, '#cfeee6', 1]]) line(s, from, to, r, light(c), a); };
function line(s, [ax, ay], [bx, by], r, c, a) { const L = Math.hypot(bx - ax, by - ay); for (let j = Math.floor((Math.min(ay, by) - r) * B); j <= (Math.max(ay, by) + r) * B; j++) for (let i = Math.floor((Math.min(ax, bx) - r) * B); i <= (Math.max(ax, bx) + r) * B; i++) { if (i < 0 || j < 0 || i >= s.wide || j >= s.high) continue; const x = (i + 0.5) / B - ax, y = (j + 0.5) / B - ay, t = Math.max(0, Math.min(1, (x * (bx - ax) + y * (by - ay)) / L / L)), d = Math.hypot(x - t * (bx - ax), y - t * (by - ay)), m = Math.max(0, Math.min(1, (r - d) * B + 0.5)); if (m) s.put(j * s.wide + i, c, m * a); } }

// ---------------------------------------------------------------- Pictures
const MAP = ['sss##############.........', 'sss....##..##.#..........', 'sss....##..##.#..........', 'sss....##.....#.....,,,,,', 'sss....##.....#.....,,,,,', 'sss########s#############', 'ssss#####################'].map(r => r.slice(0, 25));
function show(dim) {
  const F = 5, s = new Scene(MAP, { inside: 3, lamps: [lamp(5, 3, 12), lamp(11, 4, 12), lamp(17, 3, 12), lamp(22, 3, 12)] }), aims = [], aim = (x, y, how = 'target') => aims.push([x + 0.5, y + 0.5, how]);
  s.piece('stands', 'tree-foot', 18.9, F, { brown: true }); for (const k of [1, 2, 3]) s.piece('stands', 'tree-trunk-1', 18.9, F - k, { brown: true }); s.piece('ground', 'built-stone-1', 23, F, {}); 
  for (const y of [3, 4]) { crack(s, 'Stone', 7, y, 3); crack(s, 'Silt', 2, y, 1); } crack(s, 'Stone', 11, 2, 1); crack(s, 'Silt', 11, 5, 1); crack(s, 'Stone', 14, 3, 1); if (dim < 1) darken(s, dim);
  crumbs(s, 'Silt', 3, 4, 1, 0.12, 5, 3, dim); person(s, 'reed', 4.1, F, -1, posed('reed', { move: 'digLevel', t: 0 }), { item: 'hand-scrap-pick', dim }); aim(2, 4); aim(2, 3, 'second');
  crumbs(s, 'Stone', 7, 4, -1, 0.24, 2, 5, dim); person(s, 'wick', 5.9, F, 1, posed('wick', { move: 'digLevel', t: 0.72 }), { item: 'hand-scrap-pick', dim }); aim(7, 4); aim(7, 3, 'second');
  crumbs(s, 'Stone', 11.5, 3.1, 1, 0.2, 2, 8, dim); person(s, 'wick', 11, F, 1, posed('wick', { move: 'digUp', t: 1 }), { item: 'hand-bell-pick', over: true, dim }); aim(11, 2);
  crumbs(s, 'Silt', 11.7, 5, -1, 0.14, 2, 11, dim); person(s, 'reed', 12.6, F, -1, posed('reed', { move: 'digDown', t: 0 }), { item: 'hand-scrap-pick', dim }); aim(11, 5);
  const hang = body('reed', 'swing', { ahead: -1, time: 0.8 }).update(1 / 60, -1, 0); crumbs(s, 'Stone', 15, 3.4, 1, 0.16, 2, 14, dim); person(s, 'reed', 16, 3.9, -1, posed('reed', { below: hang, move: 'digLevel', t: 1, free: 'one' }), { item: 'hand-scrap-pick', dim, thread: rope(s, [15.6, 1]) }); aim(14, 3);
  crumbs(s, 'Timber', 18.6, 4.3, -1, 0.16, 2, 17, dim); person(s, 'wick', 17.7, F, 1, posed('wick', { move: 'digLevel', t: 0 }), { item: 'hand-axe', dim }); aim(18, 4);
  person(s, 'reed', 20.5, F, 1, posed('reed', { move: 'digLevel', t: 0.95 }), { item: 'hand-hammer', dim }); person(s, 'wick', 22.8, F, 1, posed('wick', { move: 'placeLevel', t: 0.05 }), { held: 'stone', dim }); aim(24, 3); aim(16, 1, 'far');
  for (const [x, y, how] of aims) s.piece('marks', how === 'far' || how === 'no' ? 'aim-' + how : 'aim', x, y, { own: true, much: AIM[how] }); return whole(s);
}
function picture() {
  const page = new Picture(1925, 1078), a = show(1), b = show(1 / 3); under(page, a, 0, 0); under(page, b, 0, 539); const at = (x, y, t) => [x * SCREEN, y, t, 14, '#f3ead2', true];
  finish(page, 'dig-and-place.png', [0, 539].flatMap((y, n) => [at(3.6, y + 432, 'Reed, silt: the blow'), at(6.6, y + 474, n ? 'Wick, stone. A third of the light' : 'Wick, stone: arms up'), at(10.9, y + 474, 'up'), at(12.8, y + 474, 'down'), at(16, y + 432, 'on the thread'), at(17.9, y + 474, 'axe'), at(20.5, y + 474, 'hammer'), at(22.9, y + 474, 'a Block goes down')]));
}
function moments() {
  const rows = Array.from({ length: 9 }, () => '.........................'), s = new Scene([...rows.map((r, y) => [2, 5, 8].includes(y) ? '#########################' : r)].map(r => r), { inside: 3, lamps: [2, 7, 12, 17, 22].flatMap(x => [1, 4, 7].map(y => lamp(x + 0.5, y, 12))) }), words = [], T = [0, 0.1, 0.3, 0.5, 0.7, 0.8, 0.9, 1], note = (x, y, t) => words.push([x * SCREEN, y * SCREEN, t, 13, '#f3ead2', true]);
  [['digLevel', 'hand-scrap-pick'], ['digUp', 'hand-axe'], ['digDown', 'hand-hammer']].forEach(([m, item], r) => T.forEach((t, i) => { person(s, r % 2 ? 'reed' : 'wick', 1 + i * 2, 2 + r * 3, 1, posed(r % 2 ? 'reed' : 'wick', { move: m, t }), { item, over: Dig.turnedOver(m) }); note(1 + i * 2, 2.1 + r * 3, i ? i === 7 ? 'the next blow' : String(t) : 'blow'); }));
  ['placeUp', 'placeLevel', 'placeDown'].forEach((m, r) => [0, 0.05, 0.13].forEach((t, i) => { person(s, r % 2 ? 'wick' : 'reed', 17.6 + i * 1.9, 2 + r * 3, 1, posed(r % 2 ? 'wick' : 'reed', { move: m, t }), { held: t < 0.03 ? 'stone' : undefined }); note(17.6 + i * 1.9, 2.1 + r * 3, `${m.slice(5).toLowerCase()}, ${t} s`); }));
  const gap = body('wick', 'gap', { ahead: 4 }).update(1 / 60, 4, 0); [0, 0.7].forEach((t, i) => { person(s, 'wick', 23.4, 5 + i * 3, 1, posed('wick', { below: gap, move: 'digLevel', t, free: 'one' }), { item: 'hand-scrap-pick' }); note(23.4, 5.1 + i * 3, 'bent'); });
  const HIGH = 13 * SCREEN, page = new Picture(1925, HIGH), q = whole(s); under(page, q, 0, 0);
  // Below: the three cracks on the drawn and on the plain Blocks.
  const list = [['Stone', '#'], ['Silt', 's'], ['MeadowSoil', 'e'], ['Rubble', 'd'], ['Timber', 't'], ['BrassOre', 'b'], ['HardStone', 'h'], ['ColdIronOre', 'i']].filter(([, l]) => KINDS[l]), block = new Scene(['.'.repeat(25), '.' + list.map(([, l]) => l.repeat(3)).join('').padEnd(24, '.').slice(0, 24), '.' + list.map(([, l]) => l.repeat(3)).join('').padEnd(24, '.').slice(0, 24), '.'.repeat(25)], { inside: 9, lamps: [2, 6, 10, 14, 18, 22].flatMap(x => [lamp(x, 0, 14), lamp(x, 3, 14)]) });
  list.forEach(([kind], n) => { const p = PLAIN[kind]; for (let k = 0; k < 3; k++) { const x = 1 + n * 3 + k, fill = light(p.fill); for (let j = 0; j < B; j++) for (let i = 0; i < B; i++) block.put((2 * B + j) * block.wide + x * B + i, fill, 1); crack(block, kind, x, 1, k + 1); crack(block, kind, x, 2, k + 1); } });
  const c = whole(block); under(page, c, 0, HIGH - c.h); list.forEach(([kind], n) => words.push([(2.5 + n * 3) * SCREEN, HIGH - 0.92 * SCREEN + 6, kind, 13, '#f3ead2', true])); words.push([12.5 * SCREEN, HIGH - 3.45 * SCREEN, 'The cracks in the first, second and last third of the time. Above: drawn Blocks. Below: plain Blocks', 14, '#f3ead2', true]);
  finish(page, 'dig-moments.png', words);
}

// ---------------------------------------------------------------- Two seconds that move
function moving() {
  const WIDE = 17, FPS = 30, LONG = 2, PER = 56, F = 3, LOW = 7, frames = [], [reed, wick] = ['reed', 'wick'].map(w => body(w, 'run', { ahead: 2 })), hang = body('reed', 'swing', { time: 0.8 }), lays = body('wick', 'idle'), grounds = new Map();
  const map = (a, b) => { const row = [...'sssssss...#####'.padEnd(WIDE, '.')]; for (let i = 0; i < a; i++) row[6 - i] = '.'; for (let i = 0; i < b; i++) row[10 + i] = '.'; return ['#'.repeat(WIDE), row.join(''), row.join(''), '#'.repeat(WIDE), '##.....##........'.slice(0, WIDE), '##.....##........', '##.....##........', '#'.repeat(WIDE)]; };
  for (let n = 0; n < FPS * LONG; n++) {
    const time = n / FPS + 1e-6, soft = Math.floor(time * 3), hard = Math.floor(time * 1.5), key = soft + '-' + hard; if (!grounds.has(key)) grounds.set(key, new Scene(map(soft, hard), { inside: 3, lamps: [3, 9, 14].flatMap(x => [lamp(x, 1, 14), lamp(x, 5, 14)]) }));
    const s = Object.assign(Object.create(Scene.prototype), grounds.get(key)); s.rgb = Float32Array.from(grounds.get(key).rgb); s.paper = grounds.get(key).paper; const fresh = grounds.get(key); const keep = fresh.rgb; fresh.rgb = s.rgb;
    const p1 = time * 3 % 1, p2 = time * 1.5 % 1, n1 = Dig.blows(1 / 3), n2 = Dig.blows(1 / 1.5); for (const y of [1, 2]) { crack(fresh, 'Silt', 6 - soft, y, Dig.crack(p1)); if (hard < 3) crack(fresh, 'Stone', 10 + hard, y, Dig.crack(p2)); }
    // The legs keep the pace: the run is drawn for 9 Blocks a second.
    const step = (p, v) => { p.time -= (1 - v / 9 * 1.6) / FPS; return p.update(1 / FPS, v, 0); }, below1 = step(reed, 3), below2 = step(wick, 1.5), x1 = 8.1 - time * 3, x2 = 8.9 + time * 1.5;
    for (let k = Math.max(0, soft - 1); k <= soft; k++) crumbs(fresh, 'Silt', 7 - k + (k ? 1 : 0) - 0.05, 2, 1, time - k / 3, k ? 5 : 2, k + 3, 1, F); for (let k = Math.max(0, Math.floor(time * 3) - 1); k <= Math.floor(time * 3); k++) crumbs(fresh, 'Stone', 10 + Math.floor((k + 0.01) / 2) - (k && k % 2 === 0 ? 1 : 0) + 0.05, 2, -1, time - k / 3, k && k % 2 === 0 ? 5 : 2, k + 40, 1, F);
    person(fresh, 'reed', x1, F, -1, posed('reed', { below: below1, move: 'digLevel', t: Dig.phase(p1, n1), stands: false }), { item: 'hand-scrap-pick' }); person(fresh, 'wick', x2, F, 1, posed('wick', { below: below2, move: 'digLevel', t: Dig.phase(p2, n2), stands: false }), { item: 'hand-scrap-pick' });
    // Below: one arm on the thread, and a row laid with eight presses.
    const taut = hang.update(1 / FPS, 0, 0), many = Math.floor(time * 4), push = time * 4 % 1 / 4, at = k => [12 + k % 4, LOW - (k >> 2)], calm = lays.update(1 / FPS, 0, 0); for (const y of [4, 5]) crack(fresh, 'Stone', 7, y, Dig.crack(p2)); crumbs(fresh, 'Stone', 6.95, 5, -1, p2 % 0.5 / 1.5, 2, many >> 1 | 64); person(fresh, 'reed', 5.7, 5.9, 1, posed('reed', { below: taut, move: 'digLevel', t: Dig.phase(p2, n2), free: 'one' }), { item: 'hand-scrap-pick', thread: rope(fresh, [6, 4]) });
    for (let k = 0; k <= many; k++) fresh.piece('ground', `built-stone-${1 + k % 3}`, ...at(k), {}); person(fresh, 'wick', 10.9, LOW, 1, { ...posed('wick', { below: calm, move: push < 0.16 ? 'placeLevel' : undefined, t: push }), weapon: null }, { held: 'stone' }); const q = whole(fresh, PER); fresh.rgb = keep; frames.push(q.bytes().data); if (!n) frames.size = [q.w, q.h];
  }
  if (process.argv[3]) { const [w, h] = frames.size, pick = frames.filter((_, n) => n % 3 === 0).slice(0, 16), q = new Picture(w * 2, h * 8); pick.forEach((d, n) => { for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let k = 0; k < 4; k++) q.p[((y + (n >> 1) * h) * w * 2 + x + n % 2 * w) * 4 + k] = d[(y * w + x) * 4 + k] / 255; }); writePng(process.argv[3], { width: w * 2, height: h * 8, data: Buffer.from(q.p.map(v => v * 255)) }); }
  const out = join(base, 'pictures/dig-moving.png'); writeFileSync(out, film(frames, ...frames.size, FPS)); say(out, (readFileSync(out).length / 1e6).toFixed(1), 'MB', frames.length, 'pictures');
}
/** A PNG with frames: each holds only what changed since the one before. */
function film(frames, w, h, fps) {
  const chunk = (type, d) => { const b = Buffer.alloc(12 + d.length); b.writeUInt32BE(d.length); b.write(type, 4, 'latin1'); d.copy(b, 8); b.writeUInt32BE(crc32(b.subarray(4, 8 + d.length)) >>> 0, 8 + d.length); return b; }, u32 = (...v) => { const b = Buffer.alloc(v.length * 4); v.forEach((x, i) => b.writeUInt32BE(x, i * 4)); return b; };
  const pack = (d, before) => { const raw = Buffer.alloc((w * 4 + 1) * h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const o = (y * w + x) * 4, t = y * (w * 4 + 1) + 1 + x * 4; let same = !!before; for (let k = 0; k < 3 && same; k++) same = Math.abs(d[o + k] - before[o + k]) <= 2; if (same) { for (let k = 0; k < 3; k++) d[o + k] = before[o + k]; continue; } for (let k = 0; k < 3; k++) raw[t + k] = d[o + k]; raw[t + 3] = 255; } return deflateSync(raw, { level: 9 }); };
  const out = [Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', Buffer.concat([u32(w, h), Buffer.from([8, 6, 0, 0, 0])])), chunk('acTL', u32(frames.length, 0))]; let seq = 0;
  frames.forEach((d, n) => { const z = pack(d, n ? frames[n - 1] : null); out.push(chunk('fcTL', Buffer.concat([u32(seq++, w, h, 0, 0), Buffer.from([0, 1, 0, fps, 0, n ? 1 : 0])]))); out.push(n ? chunk('fdAT', Buffer.concat([u32(seq++), z])) : chunk('IDAT', z)); }); out.push(chunk('IEND', Buffer.alloc(0))); return Buffer.concat(out);
}

// ---------------------------------------------------------------- For the game
const GAMES = join(root, 'game/Assets/Lantern/Resources/Figures/mask-motion.json'), NEXT = join(base, 'art/mask-motion-next.json'), plain = file => readFileSync(file, 'utf8').replaceAll('\r', '');
/** The game's file as text, with the six moves put behind the last one. Nothing else is written anew, so nothing else can change. */
async function next() {
  const { move, motion, digs } = await import('./build-parts.mjs'); if (digs()) return JSON.stringify(motion(), null, 1) + '\n'; const old = plain(GAMES), end = '\n ],\n "gaps": ['; if (old.split(end).length !== 2) throw new Error('mask-motion.json has another form'); const [head, tail] = old.split(end);
  return head + Object.entries(Dig.CLIPS).map(([n, c]) => ',\n' + JSON.stringify(move(n, c), null, 1).replace(/^/gm, '  ')).join('') + end + tail;
}
/** Compares the two files as they lie there, whoever wrote them. */
async function sameButSix(wrong) {
  const old = plain(GAMES), now = plain(NEXT); if (JSON.parse(old).moves.length === 20) return now === old ? say('mask-motion-next.json is what the game has now') : wrong('mask-motion-next.json and the game\'s own differ'); const a = JSON.parse(old), b = JSON.parse(now), names = b.moves.map(m => m.name), six = Object.keys(Dig.CLIPS); let from = 0, to = 0; while (from < old.length && old[from] === now[from]) from++; while (to < old.length - from && old.at(-1 - to) === now.at(-1 - to)) to++;
  if (now !== await next()) wrong('mask-motion-next.json is old: run the script with `motion`'); if (from + to !== old.length) wrong(`mask-motion-next.json changes what the game has, from byte ${from} on`);
  if (a.moves.length !== 14 || names.join() !== [...a.moves.map(m => m.name), ...six].join()) wrong('the moves are in another order: ' + names); if (JSON.stringify(a.gaps) !== JSON.stringify(b.gaps)) wrong('the move in a gap has changed');
  // The old moves tell what a move and a key look like: the same names in the same order, lists as long.
  const form = v => Array.isArray(v) ? v.map(q => typeof q) : typeof v, of = q => JSON.stringify(Object.entries(q).map(([k, v]) => [k, k === 'keys' ? 0 : form(v)])); for (const m of b.moves.slice(14)) { if (of(m) !== of(a.moves[0])) wrong(m.name + ' has another form than the game reads'); for (const k of m.keys) if (of(k) !== of(a.moves[0].keys[0])) wrong(m.name + ': a key has another form than the game reads'); }
  say(`mask-motion-next.json: ${old.length} bytes as the game has them, ${now.length - old.length} new. ${names.map((n, i) => `${n} ${i}`).slice(13).join(', ')}, then gap ${names.length}`);
}

// ---------------------------------------------------------------- Check
async function check() {
  const { motion } = await import('./build-parts.mjs'), bad = [], wrong = t => bad.push(t), rules = f => readFileSync(join(root, 'game/Assets/Lantern/Rules', f), 'utf8'), WHO = Rig.FOUR, DIGS = Object.keys(Dig.CLIPS).filter(n => n.startsWith('dig')), TRY = Array.from({ length: 21 }, (_, i) => i / 20);
  if (JSON.stringify(motion()) !== JSON.stringify(JSON.parse(readFileSync(join(root, 'game/Assets/Lantern/Resources/Figures/mask-motion.json'), 'utf8')))) wrong('the moves the game has would change');
  if (readFileSync(FILE, 'utf8').replaceAll('\r\n', '\n') !== text(await data())) wrong('dig-and-place.json is old: run the script without a word behind it');
  await sameButSix(wrong);
  // The times, read out of the rules.
  const speeds = n => rules('Digging.cs').match(new RegExp(n + 'Speeds = \\{([^}]*)\\}'))[1].split(',').map(parseFloat), most = +rules('Digging.cs').match(/FastestDigging = ([\d.]+)/)[1], cut = +rules('Gather.cs').match(/axe > 0 \? ([\d.]+) \/ axe/)[1], takes = [];
  for (const kind of ['Loose', 'Firm']) speeds(kind).forEach((v, i) => takes.push([`${kind}, pick ${i + 1}`, 1 / Math.min(v, most)])); takes.push(['Hard, pick 3', 1.5 / speeds('Firm')[2]], ['axe 1', cut], ['axe 2', cut / 2], ['hammer 1', 1 / 3], ['hammer 2', 1 / 6]);
  for (const [name, seconds] of takes) { const n = Dig.blows(seconds); say(name.padEnd(14), seconds.toFixed(3) + ' s', `${n} blows, ${(seconds / n).toFixed(3)} s each, swing ${Dig.reach(seconds, n).toFixed(2)}`); if (Dig.phase(1, n) !== 1 || Dig.phase(0, n) !== 0) wrong(name + ': the blow does not fall at Progress 1'); if (seconds / n > 0.5) wrong(name + ': too slow a swing'); }
  // Where the striking end of the tool is, in the units of the drawing: 0.66 Blocks along the handle and 0.38 to the side of its edge.
  const tip = (who, name, t) => { const pose = { ...body0(who), ...Dig.sample(name, t) }, h = Rig.joints(who, pose), a = pose.weapon * RAD, s = Dig.turnedOver(name) ? 1 : -1, e = a + s * Math.PI / 2; return [h.front.end[0] + (0.66 * Math.sin(a) + 0.38 * Math.sin(e)) / SIZE * 100, h.front.end[1] + (0.66 * Math.cos(a) + 0.38 * Math.cos(e)) / SIZE * 100]; };
  const TO = { digUp: [0, -1], digLevel: [1, 0], digDown: [0, 1] }, still = Object.fromEntries(WHO.map(w => [w, body(w, 'idle').update(1 / 60, 0, 0)])); function body0(who) { return still[who]; }
  for (const who of WHO) for (const name of DIGS) {
    const along = t => { const q = tip(who, name, t); return q[0] * TO[name][0] + q[1] * TO[name][1]; }, all = TRY.map(along), end = along(1); const [p, q] = [0, 1].map(t => { const v = Dig.sample(name, t); return [v.lean, v.head, v.weapon, ...v.arms.flatMap(a => a.slice(0, 2))]; }); if (p.some((v, i) => Math.abs((v - q[i] + 540) % 360 - 180) > 0.01)) wrong(`${name}: the loop does not close`); if (end < Math.max(...all) - 6) wrong(`${who} ${name}: the tool is not furthest at the blow (${end.toFixed(0)} of ${Math.max(...all).toFixed(0)})`); if (along(1) - along(0.9) < 5) wrong(`${who} ${name}: no force in the blow`);
    // At the top of a level swing the second arm is stretched out, and its hand holds the very end of the handle: 8.4 units, 5 pixels.
    let off = 0, feet = 0; for (const t of TRY) { const pose = posed(who, { below: still[who], move: name, t }), j = Rig.joints(who, pose), a = pose.weapon * RAD, g = [j.front.end[0] + Math.sin(a) * Dig.FEEL.grip, j.front.end[1] + Math.cos(a) * Dig.FEEL.grip]; off = Math.max(off, Math.hypot(j.back.end[0] - g[0], j.back.end[1] - g[1])); for (const f of Rig.place(who, pose, { shine: 0 }).filter(q => q.part === 'foot')) feet = Math.max(feet, Math.abs(f.y)); } if (off > 9) wrong(`${who} ${name}: the second hand is ${off.toFixed(1)} units beside the handle`); if (feet > 5) wrong(`${who} ${name}: a foot is ${feet.toFixed(1)} units off the ground`);
  }
  // How much of the front hand lies behind the mask or the cape.
  const W = 220; for (const who of WHO) { let worst = [0]; for (const name of Object.keys(Dig.CLIPS)) for (const t of name.startsWith('dig') ? [0, 0.3, 0.6, 0.85] : [0, 0.05, 0.12]) { const list = Rig.place(who, posed(who, { below: still[who], move: name, t }), { shine: 0 }), i = list.findLastIndex(q => q.part.startsWith('hand-')), one = l => drawn(svg(who, l), W, W, { x: 100, y: 180, scale: 1 }).p, a = one([list[i]]), b = one(list.slice(i + 1)); let all = 0, hid = 0; for (let o = 3; o < a.length; o += 4) if (a[o] > 0.5) { all++; if (b[o] > 0.5) hid++; } if (hid / all > worst[0]) worst = [hid / all, name, t]; } say(who.padEnd(7), 'front hand hidden at most', (100 * worst[0]).toFixed(0) + ' %', worst[1] ?? '', worst[2] ?? ''); if (worst[0] > 0.4) wrong(`${who}: the hand is hidden in ${worst[1]}`); }
  // Colours: the tools as they are, the crumbs as they are tinted.
  const sheet = n => [Picture.open(join(root, 'docs/sandbox/look/step-1', n + '.png')), JSON.parse(readFileSync(join(root, 'docs/sandbox/look/step-1', n + '.json'), 'utf8')).parts], part = ([s, parts], name, tint = [1, 1, 1]) => { const q = parts.find(p => p.name === name); if (!q) { wrong('no picture ' + name); return new Picture(1, 1); } const c = new Picture(q.width, q.height); for (let y = 0; y < q.height; y++) for (let x = 0; x < q.width; x++) for (let k = 0; k < 4; k++) c.p[(y * q.width + x) * 4 + k] = s.p[((y + q.y) * s.w + x + q.x) * 4 + k] * (tint[k] ?? 1); return c; }, hands = sheet('hand'), marks = sheet('marks');
  const near = (name, q) => { const c = colours(q); if (c.least < 8) wrong(`${name} comes near ${c.of}: ${c.least.toFixed(1)}`); return c.least; }; say('tools, distance to a danger:', Object.values(TOOLS).flatMap(t => Object.values(t)).map(n => `${n} ${near(n, part(hands, n)).toFixed(1)}`).join(', '));
  say('crumbs:', Object.entries(kinds()).map(([kind, q]) => `${kind} ${Math.min(...[0, 1, 2].flatMap(i => [1, 1 / 3].map(d => near(kind + ' crumbs', part(marks, `crumb-${Dig.CRUMBS.kinds[q.crumbs] + i}`, light(q.tint).map(v => v * CRUMB_LIGHT * d)))))).toFixed(1)}`).join(', '));
  if (bad.length) { bad.forEach(b => say('WRONG: ' + b)); process.exitCode = 1; } else say('ok');
}

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  const what = process.argv[2] ?? 'list'; if (what === 'list') { writeFileSync(FILE, text(await data())); say(FILE); } else if (what === 'motion') { writeFileSync(NEXT, await next()); say(NEXT); } else if (what === 'check') await check(); else if (what === 'picture') picture(); else if (what === 'moments') moments(); else if (what === 'moving') moving(); else say('list, check, motion, picture, moments or moving');
}
