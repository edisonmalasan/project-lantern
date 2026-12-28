// Worn finds on the Lantern Spirit. Make the sheet, its list and the pictures that show them.
//   node docs/design-system/tools/worn-costumes.mjs          make all
//   node docs/design-system/tools/worn-costumes.mjs check    are they up to date; do they keep the rule for what is worn on the head; are players still told apart
import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import { readFileSync, writeFileSync } from 'node:fs';
import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { Picture, chain, lay, move } from './painted.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { background } from './trap-views.mjs';
import { save } from './side-ground-view.mjs';
import { light } from './night-twin-view.mjs';
import { drawn, real } from './drawn.mjs';
import { CELL, FOUR, SCALE, pieces } from './worn-costume-parts.mjs';
import { findCuts, findHeight, finds } from './worn-finds.mjs';
import { wearing, findScenes } from './worn-finds-view.mjs';
import { checkFinds } from './worn-finds-check.mjs';

const Mask = createRequire(import.meta.url)('../art/mask-art.js');
const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const file = path('art/first-world/worn-costumes'), B = 77, UNIT = .8 * B / 100, GHOST = .75;
const action = process.argv[2] ?? 'make', only = process.argv[3]; assert(['make', 'check'].includes(action), 'Use no word, or check');
const wrong = [], need = (ok, words) => ok || wrong.push(words);

// ---------------------------------------------------------------- The sheet
function build() {
  const w = CELL.w * SCALE, h = CELL.h * SCALE, width = 4 + 4 * (w + 4), y = 4 + 2 * (h + 4);
  const height = y + findHeight + 4, data = Buffer.alloc(width * height * 4), parts = [];
  function add({ name, draw, width: cw, height: ch, hingeX, hingeY }, x, y) {
    const q = draw().bytes();
    assert(x + cw + 4 <= width && y + ch + 4 <= height && !((x | y | cw | ch) % 4));
    for (let v = 0; v < ch; v++) q.data.copy(data, ((y + v) * width + x) * 4, v * cw * 4, (v + 1) * cw * 4);
    parts.push({ name, x, y, width: cw, height: ch, hingeX, hingeY });
  }
  for (const p of pieces) add({ ...p, width: w, height: h, hingeX: CELL.x * SCALE, hingeY: CELL.y * SCALE },
    4 + FOUR.indexOf(p.who) * (w + 4), 4 + (p.hat ? 1 : 0) * (h + 4));
  let x = 4;
  for (const p of findCuts()) { add(p, x, y); x += p.width + 4; }
  return { png: { width, height, data }, list: { name: 'worn-costumes', pixelsPerUnit: SCALE * 100, ghost: GHOST, width, height, parts, finds } };
}
const made = only ? { list: JSON.parse(readFileSync(file + '.json')) } : build();
if (!only && action === 'make') { writePng(file + '.png', made.png); writeFileSync(file + '.json', JSON.stringify(made.list, null, 2) + '\n'); }
const saved = readPng(file + '.png');
if (!only) { assert.deepEqual(JSON.parse(readFileSync(file + '.json')), JSON.parse(JSON.stringify(made.list)), 'Rebuild the list'); assert(saved.data.equals(made.png.data), 'Rebuild the sheet'); }
const LIN = Float32Array.from({ length: 256 }, (_, i) => { const v = i / 255; return v <= .04045 ? v / 12.92 : ((v + .055) / 1.055) ** 2.4; });
function cutOf(png, [x, y, w, h]) { const q = new Picture(w, h); for (let v = 0; v < h; v++) for (let u = 0; u < w; u++) { const i = ((y + v) * png.width + x + u) * 4, o = (v * w + u) * 4, a = png.data[i + 3] / 255; for (let k = 0; k < 3; k++) q.p[o + k] = LIN[png.data[i + k]] * a; q.p[o + 3] = a; } return q; }
const cuts = new Map(made.list.parts.map(p => [p.name, { ...p, q: cutOf(saved, [p.x, p.y, p.width, p.height]) }]));
const WORN = { grin: 'turnip-grin-', hat: 'wooden-head-' };
// Whoever lives has a fire on their head: what they wear is never darker than this.
const OWN = [.62, .56, .46], lit = dark => dark.map((v, i) => Math.max(v, OWN[i]));
/** Lays what somebody wears on their head. place: the collar and the turn of the head, both on the page; k: pixels for one unit of the drawing. */
function dress(page, who, worn, [x, y], turn, k, o = {}) {
  const s = k / SCALE, a = turn * Math.PI / 180, c = Math.cos(a) * s, z = Math.sin(a) * s;
  for (const w of worn) { const p = cuts.get(WORN[w] + who); lay(page, p.q, chain(o.left ? [-c, z, z, c, x, y] : [c, z, -z, c, x, y], move(-p.hingeX, -p.hingeY)), { dark: o.dark ?? 1, much: o.much ?? 1 }); }
}

// ---------------------------------------------------------------- The rule for the head
function check() {
  const levels = ['meadow', 'city'].map(land => [false, true].flatMap(dim => Array.from({ length: 66 }, (_, i) => light(land, dim, (i % 11) / 10, Math.floor(i / 11) / 5)))), lows = Array(7).fill(Infinity);
  for (const p of cuts.values()) {
    const { q } = p, at = (x, y) => q.p[(y * q.w + x) * 4 + 3];
    for (let i = 0; i < q.w; i++) need(at(i, 0) < .02 && at(i, q.h - 1) < .02, p.name + ' is cut off above or below'); for (let i = 0; i < q.h; i++) need(at(0, i) < .02 && at(q.w - 1, i) < .02, p.name + ' is cut off at a side');
    [nearestDanger(q, [[1, 1, 1]]), nearestDanger(q, [[1 / 3, 1 / 3, 1 / 3]]), nearestDanger(q, [[1.21, .97, .73]]), minDanger66(q), nearestDanger(q, [OWN]), ...levels.map(l => nearestDanger(q, l))].forEach((r, i) => { lows[i] = Math.min(lows[i], r.best); need(r.best >= 8, `${p.name} within ${r.best.toFixed(2)} of ${r.of} in light ${i}`); });
  }
  console.log(`${cuts.size} cuts on ${made.list.width} x ${made.list.height}. Nearest danger (raw, third, lamp, 66, own fire, Meadow 132, City 132): ${lows.map(v => v.toFixed(2)).join(' / ')}`);
  // Head alone, upright, on a page of 2 px a unit.
  const N = 440, X = 220, Y = 330, k = 2, shape = svg => { const q = drawn(svg, N, N, { x: X, y: Y, scale: k }); return Uint8Array.from({ length: N * N }, (_, i) => q.p[i * 4 + 3] >= .5); }, cover = (who, worn) => { const q = new Picture(N, N); dress(q, who, worn, [X, Y], 0, k); return Uint8Array.from({ length: N * N }, (_, i) => q.p[i * 4 + 3] >= .5); };
  const span = m => { let l = N, r = 0, t = N, b = 0; for (let i = 0; i < N * N; i++) if (m[i]) { const x = i % N, y = (i - x) / N; l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } return { w: (r - l) / k, h: (b - t) / k, l, r, t, b }; };
  for (const who of FOUR) {
    const body = Mask.MASK[who].d, m = shape(`<path d="${body}" fill="#fff"/>`), lit = Object.keys(Mask.LOOK).map(e => eyes(who, e)), open = eyes(who, 'open'), both = cover(who, ['grin', 'hat']), grin = cover(who, ['grin']), hat = cover(who, ['hat']);
    function eyes(w, e) { const q = drawn(Mask.eyesOf(w, e), N, N, { x: X, y: Y, scale: k }); return Uint8Array.from({ length: N * N }, (_, i) => q.p[i * 4 + 3] > .9 && q.p[i * 4] + q.p[i * 4 + 1] + q.p[i * 4 + 2] > .9); }
    let hidEye = 0, eye = 0; for (const e of [...lit, open]) for (let i = 0; i < N * N; i++) if (e[i]) { eye++; hidEye += both[i]; } need(eye > 500, 'No eyes found'); need(!hidEye, `${who}: ${hidEye} pixels of the eyes are covered`);
    // The bright edge: the outer 2 units of the mask, from the temples (24 above the collar) down.
    let edge = 0, hid = 0; for (let y = Y - 24 * k; y < N - 4; y++) for (let x = 4; x < N - 4; x++) { const i = y * N + x; if (!m[i]) continue; if (m[i - 3] && m[i + 3] && m[i - 3 * N] && m[i + 3 * N]) continue; edge++; hid += both[i]; } need(hid / edge <= .08, `${who}: ${(hid / edge * 100).toFixed(1)}% of the bright edge is covered`);
    // With each of the four fires, for a mask may have any.
    let least4 = 1; for (const other of FOUR) { const fire = shape(Mask.fire(who, 1, { shape: other, sparks: false, flow: [.1, 190] })); let rim = 0, clear = 0; for (let y = 1; y < N - 1; y++) for (let x = 1; x < N - 1; x++) { const i = y * N + x; if (!fire[i] || m[i] || fire[i - 1] && fire[i + 1] && fire[i - N] && fire[i + N]) continue; rim++; clear += !both[i]; } need(rim > 500, 'No fire found'); least4 = Math.min(least4, clear / rim); need(clear / rim >= .67, `${who} with the fire of ${other}: only ${(clear / rim * 100).toFixed(0)}% of it is clear`); }
    let size = 0, brow = 0, skin = 0; for (let i = 0; i < N * N; i++) if (m[i]) { size++; brow += hat[i]; skin += grin[i]; } need(brow / size <= .34, `${who}: the hat covers ${(brow / size * 100).toFixed(0)}% of the mask`);
    const h = span(hat), wide = h.w / span(m).w, high = h.h * .008; need(wide <= 1.2 && high <= .25, `${who}: the hat is ${wide.toFixed(2)} masks wide and ${high.toFixed(3)} Blocks high`);
    let clash = 0; for (let i = 0; i < N * N; i++) clash += grin[i] && hat[i]; need(!clash, `${who}: the hat covers ${clash} pixels of the grin`);
    console.log(`${who.padEnd(7)}eyes free · ${(100 - hid / edge * 100).toFixed(0)}% of the bright edge · at least ${(least4 * 100).toFixed(0)}% of any fire's outline · hat ${wide.toFixed(2)} masks wide, ${high.toFixed(2)} Blocks high, on ${(brow / size * 100).toFixed(0)}% of the mask · grin on ${(skin / size * 100).toFixed(0)}%`);
  }
  // Everybody with both on is still nearest to themselves, and the four are as far apart as ever.
  const whole = (who, worn, pose = 'idle') => { const q = figure(who, pose, worn, 0); return Uint8Array.from({ length: q.w * q.h }, (_, i) => q.p[i * 4 + 3] >= .5); }, apart = (a, b) => { let any = 0, not = 0; a.forEach((v, i) => { any += v | b[i]; not += v ^ b[i]; }); return 100 * not / any; };
  const bare = FOUR.map(w => whole(w, [])), worn = FOUR.map(w => whole(w, ['grin', 'hat'])); let least = [1e9], own = 0;
  FOUR.forEach((a, i) => { own = Math.max(own, apart(worn[i], bare[i])); FOUR.forEach((b, j) => { if (i === j) return; for (const [q, words] of [[worn[j], 'both in costume'], [bare[j], 'one in costume']]) { const d = apart(worn[i], q); if (d < least[0]) least = [d, a, b, words]; } }); });
  need(least[0] >= 25, `Outlines too alike: ${least[1]} and ${least[2]}`); need(own < least[0] / 2, 'A costume changes an outline too much'); console.log(`A costume changes a player's outline by ${own.toFixed(1)}% at most. The nearest two players: ${least[1]} and ${least[2]}, ${least[0].toFixed(1)}% (${least[3]})`);
  for (const pose of ['idle', 'run', 'fall']) {
    const outlines = FOUR.map(who => {
      const q = wearing(who, { pose, slow: true, up: true, seconds: .1, step: .5 }, { cuts, glow: 0, light: {}, unit: UNIT });
      return Uint8Array.from({ length: q.w * q.h }, (_, i) => q.p[i * 4 + 3] >= .5);
    });
    const near = Math.min(...outlines.flatMap((a, i) => outlines.slice(0, i).map(b => apart(a, b))));
    need(near >= 25, 'Outlines too alike with both finds in ' + pose);
    console.log(`Both finds, ${pose}: nearest outlines ${near.toFixed(1)}% apart`);
  }
}

// ---------------------------------------------------------------- The pictures
/** Somebody in costume, their feet at 100, 190. */
function figure(who, pose, worn, glow, { k = UNIT, dark = [1, 1, 1], left = false, w = 200, h = 260, x = 100, y = 190, eyes } = {}) {
  const b = Mask.POSE[pose], page = new Picture(w, h), [hx, hy] = Mask.headAt(who, b);
  lay(page, drawn(Mask.spirit({ who, pose, eyes, scale: k, x, y, glow, time: .3, flip: left }), w, h), move(0, 0)); dress(page, who, worn, [x + hx * k * (left ? -1 : 1), y + hy * k], b.head ?? 0, k, { dark: lit(dark), left }); return page;
}
function ghost(who, worn, glow, dark) { const page = new Picture(200, 260); lay(page, drawn(Mask.floating({ who, x: 100, y: 130, scale: UNIT }), 200, 260), move(0, 0)); dress(page, who, worn, [100, 130], 0, UNIT, { dark: dark.map(v => v * .85), much: GHOST }); return page; }
const both = ['grin', 'hat'], crow = (() => { const png = readPng(path('art/crowcoat/crowcoat-cuts.png')), list = JSON.parse(readFileSync(path('art/crowcoat/crowcoat-cuts.json'))); return Object.fromEntries(['coat', 'basket', 'boot'].map(n => { const [l, t, r, b] = list[n].box; return [n, { q: cutOf(png, [l, t, r - l, b - t]), x: list[n].pivot[0] - l, y: list[n].pivot[1] - t }]; })); })();
function crowcoat(page, x, floor, dark) { for (const [n, dx, up, k] of [['boot', -.18, 0, .18], ['boot', .14, 0, .18], ['coat', 0, .25, .182], ['basket', .024, 1.32, .164]]) { const c = crow[n]; lay(page, c.q, chain([k, 0, 0, k, x + dx * B, floor - up * B], move(-c.x, -c.y)), { dark }); } }
const props = new Map();
function prop(sheet, name) {
  if (!props.has(name)) {
    const list = JSON.parse(readFileSync(path(sheet + '.json'))), p = list.parts.find(p => p.name === name);
    props.set(name, { ...p, ppu: list.pixelsPerUnit, q: cutOf(readPng(path(sheet + '.png')), [p.x, p.y, p.width, p.height]) });
  }
  return props.get(name);
}
const scenes = [
  ...findScenes(FOUR),
  { name: 'worn-costumes', title: 'Turnip Grin and Wooden Head  /  standing', wide: 32, floor: 250, lamps: [3.5, 10.5, 17.5, 24.5], paint(s) {
    [['Nothing worn', []], ['Turnip Grin', ['grin']], ['Wooden Head', ['hat']], ['Both', both]].forEach(([words, worn], i) => { FOUR.forEach((who, j) => s.who(who, 1.2 + i * 7.2 + j * 1.6, worn)); s.say(3.6 + i * 7.2, words); });
    s.crow(30.4); s.say(30.4, 'Crowcoat, a Mob');
  } },
  { name: 'worn-costumes-moving', title: 'Turnip Grin and Wooden Head  /  running, in a fall, as a Ghost', wide: 35.5, floor: 270, lamps: [3.5, 10.5, 17.5, 24.5, 31.5], paint(s) {
    FOUR.forEach((who, j) => { s.who(who, 1.2 + j * 1.6, both, 'run', 0, j > 1); s.who(who, 8.2 + j * 1.6, both, 'fall', .7); [['grin'], ['hat'], both].forEach((worn, i) => s.ghost(who, 15.1 + i * 7 + j * 1.6, worn)); });
    [[3.6, 'Running'], [10.6, 'In a fall'], [17.5, 'Ghosts, Turnip Grin'], [24.5, 'Ghosts, Wooden Head'], [31.5, 'Ghosts, both']].forEach(v => s.say(...v));
  } },
  { name: 'worn-costumes-close', title: 'Turnip Grin and Wooden Head  /  three times as large', wide: 26, floor: 480, lamps: [6, 18], rows: ['Bright', 'Dim, by lamplight'], paint(s) {
    FOUR.forEach((who, j) => { s.close(who, 2.3 + j * 3, ['grin'], ['open', 'fierce', 'soft', 'hurt'][j]); s.close(who, 14.8 + j * 3, both, 'open'); }); s.say(6.8, 'Turnip Grin, four looks of the eyes'); s.say(19.3, 'Both');
  } }
];
function render(scene, dim, warm, flat, grey, land, labels, top) {
  const w = Math.round(scene.wide * B), h = scene.floor + 50, lamps = warm ? scene.lamps : [scene.wide + 40], page = flat ? new Picture(w, h) : background(w, h, scene.floor, dim, lamps), glow = flat ? 0 : dim ? .3 : .075;
  const dark = x => flat ? [1, 1, 1] : light(land, dim, warm ? .36 : 1, dim ? Math.max(0, 1 - Math.min(...lamps.map(l => Math.abs(x - l))) / 7) : 0);
  scene.paint({
    find: (who, x, state, up = 0) => {
      const light = state.ghost ? { dark: dark(x).map(v => v * .85), much: GHOST } : { dark: lit(dark(x)) };
      const pick = state.pose === 'dig' && prop('../sandbox/look/step-1/hand', 'hand-bell-pick');
      const hook = state.pose === 'swing' && prop('../../game/Assets/Lantern/Resources/Drawn/signs', 'hook');
      const q = wearing(who, state, { cuts, pick, hook, glow, light, unit: UNIT });
      lay(page, q, move(Math.round(x * B) - q.w / 2, Math.round(scene.floor - up * B) - 184 * (state.zoom ?? 1)));
    },
    who: (who, x, worn, pose = 'idle', up = 0, left = false) => lay(page, figure(who, pose, worn, glow, { dark: dark(x), left }), move(Math.round(x * B) - 100, Math.round(scene.floor - up * B) - 190)),
    ghost: (who, x, worn) => lay(page, ghost(who, worn, glow, dark(x)), move(Math.round(x * B) - 100, scene.floor - 190)), crow: x => crowcoat(page, x * B, scene.floor, dark(x)),
    close: (who, x, worn, eyes) => lay(page, figure(who, 'idle', worn, glow, { k: UNIT * 3, w: 620, h: 560, x: 310, y: 510, dark: dark(x), eyes }), move(Math.round(x * B) - 310, scene.floor - 510)),
    say: (x, words) => labels.push([Math.round(x * B), top + scene.floor + 17, words, 15, '#c7d5d8', true])
  });
  if (grey) for (let j = 0; j < page.p.length; j += 4) page.p.fill((page.p[j] * .2126 + page.p[j + 1] * .7152 + page.p[j + 2] * .0722) / 3, j, j + 3);
  if (flat) { const c = real('#93a5ab'), ink = real('#0b111b'); for (let j = 0; j < page.p.length; j += 4) { const a = page.p[j + 3]; for (let k = 0; k < 3; k++) page.p[j + k] = c[k] * a + ink[k] * (1 - a); page.p[j + 3] = 1; } }
  return page;
}
function proof(scene) {
  const five = [['Bright', false, false, false, false, 'meadow'], ['Dim', true, false, false, false, 'meadow'], ['Dim, by lamplight', true, true, false, false, 'city'], ['Grey at one-third light', false, false, false, true, 'city'], ['Outlines alone', false, false, true, false, 'city']], ink = [...real('#0b111b'), 1], head = 60;
  const rows = five.filter(v => !scene.rows || scene.rows.includes(v[0])), w = Math.round(scene.wide * B), h = scene.floor + 50, all = new Picture(w, head + rows.length * h), labels = [[20, 10, scene.title, 26, '#f3ead2'], ...scene.rows ? [] : [[w - 177, 17, '77 px per Block', 16, '#c7d5d8']]];
  for (let i = 0; i < all.p.length; i += 4) all.p.set(ink, i);
  rows.forEach(([title, ...how], n) => { const y = head + n * h; all.p.set(render(scene, ...how, labels, y).p, y * w * 4); labels.push([18, y + 9, title, 16, '#ffffff']); });
  if (action === 'make') save(all, scene.name, labels);
  const old = readPng(path(`pictures/${scene.name}.png`)), now = all.bytes(); assert.deepEqual([old.width, old.height], [w, all.h]);
  for (let n = 0; n < rows.length; n++) { const a = 4 * w * (head + n * h + 40), b = 4 * w * (head + n * h + scene.floor + 12); need(now.data.subarray(a, b).equals(old.data.subarray(a, b)), `Stale picture ${scene.name}, row ${n}`); }
}
if (only) proof(scenes.find(v => v.name === only));
else {
  const pictures = Promise.all(scenes.map(async v => need(await new Promise(done => spawn(process.execPath, [fileURLToPath(import.meta.url), action, v.name], { stdio: 'inherit' }).on('exit', done)) === 0, 'Picture ' + v.name)));
  check(); await pictures;
  checkFinds(cuts, UNIT);
}
assert(!wrong.length, '\n' + [...new Set(wrong)].join('\n'));
