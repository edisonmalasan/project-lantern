// Puts the players together again out of the finished parts in the game's Resources/Figures, as Unity will, to see and measure whether they are right.
//   node docs/design-system/tools/masks-parts.mjs check            compares them with the drawings, pixel by pixel, and the moves in mask-motion.json with the ones here
//   node docs/design-system/tools/masks-parts.mjs picture [file]   draws pictures/masks-parts.png
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { readPng, toLinear, writePng } from './sheet.mjs';
import { Page, colour } from './raster.mjs';
import { Picture } from './painted.mjs';
import { drawn } from './drawn.mjs';
import { FIGURES, inUnity } from './build-parts.mjs';

import { write } from '../../sandbox/look/words.mjs';
import { BLOCK, SIZE, land, mix, noise, real } from './heads-grounds.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url), art = n => load(join(home, 'art', n + '.js'));
const Mask = art('mask-art'), Rig = art('mask-rig'), Moves = art('mask-motion'), Motion = art('lantern-motion'), Dig = art('dig-motion'), { FOUR } = Rig;

/** All parts of one player: name → { where it lies, its sheet }. gamma: colours are mixed as in a web page and not as real light. */
const sheets = {};
function partsOf(mask, shape, hue, gamma) {
  const key = [mask, shape, hue, gamma].join(); if (sheets[key]) return sheets[key]; const all = {};
  for (const name of [`body-${mask}-${hue}`, `face-${mask}-${hue}`, `fire-${shape}-${hue}`]) {
    const about = JSON.parse(readFileSync(join(FIGURES, name + '.json'), 'utf8')), file = join(FIGURES, name + '.png'); let q = Picture.open(file);
    if (gamma) { const { data } = readPng(file); for (let i = 0; i < q.p.length; i += 4) for (let k = 0; k < 3; k++) q.p[i + k] = data[i + k] / 255 * q.p[i + 3]; }
    for (const p of about.parts) all[p.name] = { ...p, sheet: q, per: about.pixelsPerUnit / 100 };
  }
  return sheets[key] = all;
}
/** Lays placed parts on a picture (its colours in 0 to 1, already multiplied with how solid they are). at: where the feet are; scale: pixels for one unit; mirror: looks to the left. */
export function assemble(to, parts, list, { at: [X, Y], scale, mirror = false, tint } = {}) {
  const N = 3, c = [0, 0, 0, 0];
  for (const o of list) {
    const q = parts[o.part]; if (!q) throw new Error('There is no part called ' + o.part); const f = o.turn * Math.PI / 180, C = Math.cos(f), S = Math.sin(f), l = -q.hingeX / q.per, t = -q.hingeY / q.per, r = l + q.width / q.per, b = t + q.height / q.per, side = mirror ? -1 : 1;
    const corners = [[l, t], [r, t], [r, b], [l, b]].map(([x, y]) => [X + side * scale * (o.x + x * o.sx * C - y * o.sy * S), Y + scale * (o.y + x * o.sx * S + y * o.sy * C)]), x0 = Math.max(0, Math.floor(Math.min(...corners.map(v => v[0])))), x1 = Math.min(to.w, Math.ceil(Math.max(...corners.map(v => v[0])))), y0 = Math.max(0, Math.floor(Math.min(...corners.map(v => v[1])))), y1 = Math.min(to.h, Math.ceil(Math.max(...corners.map(v => v[1]))));
    for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) {
      let a = 0, R = 0, G = 0, B = 0; for (let v = 0; v < N; v++) for (let u = 0; u < N; u++) {
        const px = side * (x + (u + 0.5) / N - X) / scale - o.x, py = (y + (v + 0.5) / N - Y) / scale - o.y, sx = (px * C + py * S) / o.sx * q.per + q.hingeX, sy = (-px * S + py * C) / o.sy * q.per + q.hingeY; if (sx < 0 || sy < 0 || sx > q.width || sy > q.height) continue; q.sheet.at(q.x + sx, q.y + sy, c); R += c[0]; G += c[1]; B += c[2]; a += c[3];
      } if (!a) continue; const k = o.alpha / N / N, i = (y * to.w + x) * 4, rest = 1 - a * k; to.p[i] = to.p[i] * rest + R * k; to.p[i + 1] = to.p[i + 1] * rest + G * k; to.p[i + 2] = to.p[i + 2] * rest + B * k; to.p[i + 3] = to.p[i + 3] * rest + a * k;
    }
  } return to;
}
/** A player in the middle of a move, as the game has them there. */
export function at(who, clip, seconds, ahead, up, more = {}) { const p = new Moves.MaskPuppet(who, more); p.flames = more.flames ?? 5; let q; for (let t = 0; t < 1.5; t += 1 / 60) { p.play(['idle', 'run', 'jump', 'fall', 'swing', 'gap'].includes(clip) ? clip : 'idle'); q = p.update(1 / 60, ahead, up); } p.play(clip, true); if (clip === 'hurt') p.hit(); for (let t = 0; t < seconds; t += 1 / 60) q = p.update(1 / 60, ahead, up); return q; }

/** Where a thread begins when the hand is in rock. The first is the Lead Programmer's: only the last 4 units, the tip of the hand, are in it. */
function threads() {
  const p = new Moves.MaskPuppet('reed'); p.play('swing', true); const { Hand } = Rig.points('reed', p.update(1 / 60, 8, 2)), wrong = [], near = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]) < 0.001, exit = [Hand[0] * 50 / (-Hand[1] - 50), -100];
  const expect = (what, solid, there) => { const got = Rig.threadFrom(Hand, solid); if (!near(got, there)) wrong.push(`${what}: begins at ${got}, not at ${there}`); };
  expect('only the tip of the hand in rock', (x, y) => y <= -103, exit); expect('the hand just touches rock', (x, y) => y <= Hand[1], exit); expect('rock between middle and hand', (x, y) => y <= -80 && y >= -90, exit); expect('nothing in the way', () => false, Hand); expect('rock just beyond the hand', (x, y) => y < Hand[1] - 0.01, Hand);
  console.log(wrong.length ? 'Thread, WRONG: ' + wrong.join('; ') : 'Thread: begins in the right place in 5 of 5 cases'); if (wrong.length) process.exitCode = 1;
}

const SCENES = [['idle', 0.4, 0, 0], ['run', 0.1, 9, 0], ['jump', 0.1, 6, 9], ['fall', 0.2, 3, -12], ['dash', 0.08, 22, 0], ['attack', 0.05, 3, 0], ['downhit', 0.06, 0, -6], ['swing', 0.3, 8, 2], ['heal', 0.5, 0, 0], ['hurt', 0.05, -6, 3], ['gap', 0.1, 4, 0]];
function check() {
  const W = 420, H = 420, scale = 1.2, X = 210, Y = 330, ground = [148, 181, 166]; let worst = { much: 0 }; const rows = [];
  for (const who of FOUR) for (const [clip, seconds, ahead, up] of SCENES) {
    const pose = at(who, clip, seconds, ahead, up), page = new Page(W, H).cover(() => ground); page.draw(Mask.player({ who, pose, h: pose.h, flow: pose.flow, own: pose.own, loose: pose.loose, eyes: pose.eyes, glow: 0 }), { x: X, y: Y, scale });
    const to = new Picture(W, H); for (let i = 0; i < W * H; i++) { for (let k = 0; k < 3; k++) to.p[i * 4 + k] = ground[k] / 255; to.p[i * 4 + 3] = 1; } assemble(to, partsOf(who, who, who, true), Rig.place(who, pose, { shine: 0 }), { at: [X, Y], scale });
    let far = 0, sum = 0, body = 0; const off = new Uint8Array(W * H); for (let i = 0; i < W * H; i++) { let d = 0, drawnHere = 0; for (let k = 0; k < 3; k++) { d = Math.max(d, Math.abs(to.p[i * 4 + k] * 255 - page.rgb[i * 3 + k])); drawnHere = Math.max(drawnHere, Math.abs(page.rgb[i * 3 + k] - ground[k])); } if (drawnHere > 6) body++; sum += d; if (d > 60) off[i] = 1; } for (let y = 1; y < H - 1; y++) for (let x = 1; x < W - 1; x++) { let n = 0; for (let v = -1; v <= 1; v++) for (let u = -1; u <= 1; u++) n += off[(y + v) * W + x + u]; if (n >= 9) far++; }
    rows.push({ who, clip, far, mean: sum / body }); if (process.argv[3]) { const both = new Picture(W * 2, H); for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) for (let k = 0; k < 3; k++) { both.p[(y * W * 2 + x) * 4 + k] = page.rgb[(y * W + x) * 3 + k] / 255; both.p[(y * W * 2 + x + W) * 4 + k] = to.p[(y * W + x) * 4 + k]; } if (process.argv[3] === who + '-' + clip) writePng(process.argv[4], { width: W * 2, height: H, data: Buffer.from(Float32Array.from(both.p, (v, i) => i % 4 === 3 ? 255 : Math.max(0, Math.min(255, v * 255)))) }); }
  }
  for (const who of FOUR) console.log(who.padEnd(7), rows.filter(r => r.who === who).map(r => `${r.clip} ${r.mean.toFixed(1)}${r.far ? '/' + r.far : ''}`).join('  ')); console.log('Mean difference of a figure\'s pixels, of 255; after the stroke: pixels in the middle of a spot of 3 x 3 that differs by more than 60.');
  // The moves out of the file, read as Unity will, against the ones here.
  const file = JSON.parse(readFileSync(join(FIGURES, 'mask-motion.json'), 'utf8')); let far = 0, many = 0, where = '';
  for (const who of FOUR) { const clips = { ...Moves.clipsFor(who), ...Dig.CLIPS }, here = Motion.sampler(clips, Moves.POSES, Moves.blend);
    for (const move of [...file.moves, file.gaps.find(g => g.mask === who).move]) {
      const back = { ...clips[move.name], keys: move.keys.map(k => ({ t: k.time, lean: k.lean, head: k.head, lift: k.lift, crouch: k.crouch, legs: [k.legs.slice(0, 3), k.legs.slice(3)], arms: [k.arms.slice(0, 2), k.arms.slice(2)], weapon: k.armed ? k.weapon : null, hands: k.hands.map(h => file.hands[h]), turn: k.turned.map((v, i) => v ? k.turn[i] : null), eyes: file.eyes[k.eyes], flame: { h: k.fire } })) }, there = Motion.sampler({ [move.name]: back }, Moves.POSES, Moves.blend);
      for (let i = 0; i <= 40; i++) { const a = here(move.name, move.seconds * i / 40), b = there(move.name, move.seconds * i / 40); many++; const n = q => [q.lean, q.head, q.lift, q.crouch, ...q.legs.flat(), ...q.arms.flat(), q.weapon ?? 999, q.flame.h, Rig.EYES.indexOf(q.eyes ?? 'open'), ...q.hands.map(h => Rig.HANDS.indexOf(h)), ...[0, 1].map(j => q.turn?.[j] ?? 999)]; n(a).forEach((v, j) => { const d = Math.abs(v - n(b)[j]); if (d > far) { far = d; where = `${who} ${move.name} ${i}/40, number ${j}: ${v} and ${n(b)[j]}`; } }); }
    } }
  console.log(`Moves: ${many} poses out of the file, the largest difference ${far.toFixed(4)} (${where})`); if (far > 0.01 || rows.some(r => r.mean > 6 || r.far > 40)) process.exitCode = 1;
}

/** Light and haze as strong as Unity needs them: their strength in `place` is that of a web page. */
const lit = list => list.map(o => o.part === 'glow' || o.part === 'haze' ? { ...o, alpha: inUnity(Math.min(1, o.alpha)) } : o);
function picture(out) {
  const W = 1920, H = 1080, page = new Page(W, H).cover(() => colour('#0b111b')), words = [], LIGHT = '#efe8d8', INKY = '#26353f', KINDS = ['cave', 'green', 'sand', 'snow'], NAME = ['Wick', 'Reed', 'Tallow', 'Glim'], say = (x, y, text, light, size = 14) => words.push([Math.round(x), Math.round(y), text, size, light ? LIGHT : INKY]);
  const ground = (kind, [x, y, w, h], k) => { if (kind === 'cave') { const small = real('cave', Math.ceil(w / k), Math.ceil(h / k)); page.cover((a, b) => small((a + 0.5) / k - 0.5, (b + 0.5) / k - 0.5), [x, y, w, h]); } else page.cover(land(kind, w, h, k), [x, y, w, h]); }, todo = [], strokes = [];
  const figure = (mask, list, x, y, k) => todo.push([mask, lit(list), { at: [x, y], scale: SIZE * k }]), full = {}, cheap = { tongues: 3, sparks: false, shine: 0 };
  FOUR.forEach((who, i) => {
    const x = i * 480, dark = !i, day = dark ? 0.3 : 0.075; ground(KINDS[i], [x, 0, 476, 400], 2); ground(KINDS[i], [x, 404, 476, 236], 1);
    const still = at(who, 'idle', 0.6, 0, 0, { seed: i }), few = at(who, 'idle', 0.6, 0, 0, { seed: i, tongues: 3 }); figure(who, Rig.place(who, still, { ...full, shine: day }), x + 120, 400 - 48, 2); figure(who, Rig.place(who, few, cheap), x + 350, 400 - 48, 2); say(x + 12, 8, NAME[i] + ', four tongues', dark); say(x + 250, 8, 'three, no sparks, no glow', dark);
    const run = at(who, 'run', 0.12, 9, 0, { seed: i }), run3 = at(who, 'run', 0.12, 9, 0, { seed: i, tongues: 3 }), swing = at(who, 'attack', 0.05, 3, 0, { seed: i }); figure(who, Rig.place(who, run, { shine: day }), x + 82, 640 - 25, 1); figure(who, Rig.place(who, run3, cheap), x + 215, 640 - 25, 1); const hit = Rig.place(who, swing, { shine: day }); hit.push({ part: 'slash', x: 0, y: -50, turn: 0, sx: 1, sy: 1, alpha: 0.8 }); figure(who, hit, x + 330, 640 - 25, 1); say(x + 12, 410, 'Game size', dark);
    const gx = i * 240, revive = [0, 0.4, 0.75, 1][i]; ground('cave', [gx, 644, 236, 436], 2); const p = new Moves.MaskPuppet(who, { seed: i }); let q; for (let t = 0; t < 1; t += 1 / 60) q = p.drift(1 / 60, 0, 0); figure(who, Rig.placeGhost(who, { strips: [-9, 0, 9], head: 0, ...q }, revive, 0.4), gx + 118, 950, 2); say(gx + 12, 652, ['Ghost', 'Revive 0.4', '0.75', '1: the eyes'][i], true);
    const e = Rig.rig(who).ember; if (i < 3) { const ex = gx + 118 + e[0] * SIZE * 2, ey = 950 + (e[1] - Rig.rig(who).ghostHeight) * SIZE * 2; strokes.push(`<path d="M${ex + 14} ${ey}L${ex + 74} ${ey}" fill="none" stroke="${LIGHT}" stroke-width="1.6"/>`); if (!i) say(ex + 50, ey + 6, 'ember', true); }
  });
  [['glim', false], ['reed', true]].forEach(([who, rock], j) => {
    const x = 960 + j * 480, X = x + 210, Y = 1010, k = 2 * SIZE; ground('green', [x, 644, 476, 436], 2); const pose = at(who, 'swing', 0.4, 4, 2, { seed: 2 }), { Hand, Heart } = Rig.points(who, pose), edge = -8, low = 102; if (rock) page.cover((a, b) => { const c = mix([66, 60, 66], [38, 35, 42], noise(a / 30, b / 18) * 0.8); const e = Math.min(a, Math.round(Y - low * k) - 645 - b); return e < 4 ? colour('#0b111b') : e < 7 ? [104, 96, 98] : c; }, [Math.round(X + edge * k), 644, 476 - Math.round(X + edge * k - x), Math.round(Y - low * k) - 644]);
    const solid = (a, b) => rock && a > edge && -b > low, from = Rig.threadFrom(Hand, solid), hook = rock ? [x + 440, Y - 74 * k] : [x + 420, 690], a = [X + from[0] * k, Y + from[1] * k], l = (c, w) => `<path d="M${a[0]} ${a[1]}L${hook[0]} ${hook[1]}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round"/>`; todo.push(['svg', l('#0b111b', 9) + l('#8fe9ff', 5.6) + l('#f4feff', 2.4)]); figure(who, Rig.place(who, pose, { shine: 0.075 }), X, Y, 2);
    const h = Rig.BOX.half * k, mark = ([mx, my], c) => `<circle cx="${X + mx * k}" cy="${Y + my * k}" r="7" fill="none" stroke="#0b111b" stroke-width="4.4"/><circle cx="${X + mx * k}" cy="${Y + my * k}" r="7" fill="none" stroke="${c}" stroke-width="2"/>`; strokes.push(`<path d="M${X - h} ${Y}L${X - h} ${Y - Rig.BOX.high * k}L${X + h} ${Y - Rig.BOX.high * k}L${X + h} ${Y}Z" fill="none" stroke="#ffffff" stroke-width="1.6"/>` + mark(Hand, '#ffffff') + mark(Heart, '#ffe08a') + (rock ? mark(from, '#8fe9ff') : ''));
    say(x + 12, 652, rock ? 'Hand in rock:' : 'The thread begins at Hand (white).', false); say(x + 12, 672, rock ? 'it begins at the box' : 'A friend\'s holds Heart (yellow)', false);
  });
  const to = new Picture(W, H), back = page.picture().data; { const light = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255)); for (let i = 0; i < W * H; i++) { for (let k = 0; k < 3; k++) to.p[i * 4 + k] = light[back[i * 4 + k]]; to.p[i * 4 + 3] = 1; } }
  const over = svg => { const q = drawn(svg, W, H); for (let i = 0; i < W * H * 4; i += 4) { const a = q.p[i + 3]; if (a) for (let k = 0; k < 3; k++) to.p[i + k] = to.p[i + k] * (1 - a) + q.p[i + k]; } }; for (const [who, list, where] of todo) who === 'svg' ? over(list) : assemble(to, partsOf(who, who, who, false), list, where); over(strokes.join(''));
  const plain = out.replace('.png', '-plain.png'); writePng(plain, to.bytes()); write(plain, out, words); rmSync(plain); writePng(out, readPng(out)); console.log(out);
}
if (process.argv[2] === 'check') { threads(); check(); } else if (process.argv[2] === 'picture') picture(process.argv[3] ?? join(home, 'pictures/masks-parts.png'));
