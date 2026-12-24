// The pictures of the painted Hill Ram for people (test-hill-ram.md, steps 5 and 6). Plain Node: no browser, no Unity.
//   node docs/design-system/tools/hill-ram-show.mjs sheet <painted meadow.png>    pictures/hill-ram-sheet.png: all attitudes at game size, 77 pixels for a Block
//   node docs/design-system/tools/hill-ram-show.mjs film [numbers of pictures]    pictures/hill-ram-moves.png: walk, warning, rush at twice the game size, a moving PNG. With numbers: only those, still, to look at
// The painted meadow is one of the pictures the painter tried a style with; only pieces without figures are cut from it.
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync, statSync } from 'node:fs';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { write } from '../../sandbox/look/words.mjs';
import { B, E, G, L, P, drawn, hills, leaves, mix, n, out, r, real, seeded, soft, under } from './drawn.mjs';
import { moving } from './moving.mjs';
import { Page, colour } from './raster.mjs';
import { fromLinear, toLinear } from './sheet.mjs';
import { Picture, clamp, copy, hexLab, lab, lay, move, sized, chain, smooth, unlab } from './painted.mjs';
import { GLOWS, K, draw, glow, make } from './hill-ram.mjs';
import { POSES, TIMES, film } from './hill-ram-rig.mjs';
const here = dirname(fileURLToPath(import.meta.url)), PICTURES = join(here, '../pictures'), Mask = createRequire(import.meta.url)('../art/mask-art.js'), INK = '#0b111b', say = console.log;
const { parts, master } = make(); Object.assign(parts, glow(parts));

// ---------------------------------------------------------------- The drawn Meadow, the same drawing as in docs/sandbox/look/lands/four-lands.mjs, in layers so that it can pass by. 56 units are a Block, the ground is at 0.
/** per: pixels for a Block. w, h: the window. floor: where the ground is in it. far: how many Blocks the camera travels. Gives a function that draws it for a camera at x Blocks. */
function meadow({ per, w, h, floor, far }) {
  const u = per / B, W = w / u, PACE = [0.03, 0.12, 0.3, 0.45, 1], wide = PACE.map(p => Math.ceil(w + far * per * p) + 4), units = wide.map(v => v / u); seeded(11);
  const sky = new Picture(w, h), tone = ['#7cc0e8', '#bfe3ee', '#f1f4d8'].map(real); for (let y = 0; y < h; y++) { const t = clamp((y - floor + 340 * u) / (400 * u)), c = t < 0.55 ? mix(tone[0], tone[1], t / 0.55) : mix(tone[1], tone[2], (t - 0.55) / 0.45); for (let x = 0; x < w; x++) sky.p.set([...c, 1], (y * w + x) * 4); }
  const cloud = (x, y, s) => G(leaves(0, 0, 92, 26, 13, '#ffffff') + leaves(-20, -20, 46, 26, 9, '#ffffff') + leaves(34, -14, 38, 20, 8, '#ffffff') + E(4, 15, 70, 9, '#d5e6f0'), `translate(${n(x)} ${y}) scale(${s})`), clouds = []; for (let x = 70, i = 0; x < units[0] + 80; x += 235, i++) clouds.push(cloud(x, [-172, -204, -150][i % 3], [.72, .5, .6][i % 3]));
  const bush = (from, to, step, y, c, big) => { let s = ''; for (let x = from; x < to; x += step * r(.6, 1.5)) s += leaves(x, y + r(-4, 4), r(12, 20) * big, r(11, 16) * big, 8, c); return s; };
  const mill = x => G(P('M-13 0L-9 -52H9L13 0Z', '#e7ecd2') + P('M-12 -50L0 -68L12 -50Z', '#7d9a86') + [18, 108, 198, 288].map(t => G(P('M-1 0L-2 -44H7L2 0Z', '#f7f7e6', 'stroke="#8fb39a" stroke-width="1"'), `translate(0 -50) rotate(${t + 12})`)).join(''), `translate(${x} -84) scale(1.1)`), house = (x, y) => G(P('M-14 0V-13H14V0Z', '#eef0da') + P('M-18 -12L0 -28L18 -12Z', '#b79f72'), `translate(${x} ${y}) scale(.9)`);
  const make2 = (svg, i, blur, up = 300) => ({ q: soft(drawn(svg, wide[i], Math.min(floor + 4, Math.ceil(up * u)), { x: 0, y: Math.min(floor + 4, Math.ceil(up * u)) - 4, scale: u }), Math.round(blur * u)), pace: PACE[i] });
  const layers = [make2(clouds.join(''), 0, 1.8), make2(hills(units[1], -104, 14, 150, '#c3dfd0') + mill(W * .63) + hills(units[1], -76, 12, 120, '#9fce9c') + house(W * .3, -70) + house(W * .3 + 34, -66), 1, 0.9, 200), make2(bush(0, units[2], 74, -58, '#82bb80', 1) + hills(units[2], -48, 8, 90, '#86c077'), 2, 0.6, 120)];
  // The ground: the passed drawing of soft ground in the brown of the Meadow, darker further down; stones; grass over the edge; flowers.
  const deepH = h - floor + Math.ceil(46 * u), g = new Picture(wide[4], deepH), top = Math.ceil(46 * u), stone = Picture.open(join(here, '../../sandbox/look/step-1/ground-silt.png')), lo = real('#4a3524').map(fromLinear), hi = real('#a37c54').map(fromLinear), deep = real('#2a2019'), c4 = [0, 0, 0, 0], f = 80 / per * 0.85;
  for (let y = 0; y < deepH - top; y++) for (let x = 0; x < g.w; x++) { stone.at((x * f) % (stone.w - 2) + 1, (y * f + 200) % (stone.h - 2) + 1, c4); const v = clamp(1.9 * fromLinear(0.2126 * c4[0] + 0.7152 * c4[1] + 0.0722 * c4[2])), t = v < 2 / 3 ? v * 1.5 : 1, d = smooth(0.2, 2.6, y / per) * 0.85; g.p.set([...mix([0, 1, 2].map(k => toLinear(lo[k] + (hi[k] - lo[k]) * t)), deep, d), 1], ((y + top) * g.w + x) * 4); }
  let s = ''; const long = units[4]; for (let i = 0; i < long / 26; i++) s += E(r(0, long), r(26, 120), r(4, 12), r(3, 7), i % 3 ? '#4d3828' : '#a58562', 'opacity=".75"');
  let d = 'M-3 4', x = -3; while (x < long) { const q = r(5, 13), t = r(6, 10); d += `Q${n(x + t * .3)} ${n(-q * .5)} ${n(x + t * .75)} ${n(-q)}Q${n(x + t * .7)} ${n(-q * .4)} ${n(x += t)} ${n(-r(1, 3))}`; } d += `L${n(x)} 6`; while (x > 0) { const q = r(8, 21), t = r(9, 16); d += `Q${n(x - t * .2)} ${n(q * .7)} ${n(x - t * .55)} ${n(q)}Q${n(x - t * .8)} ${n(q * .6)} ${n(x -= t)} ${n(r(5, 8))}`; }
  const flower = (x, c, q) => L(`M${n(x)} -2q3 ${n(-q / 2)} 0 ${n(-q)}`, '#3f7a3c', 2) + [0, 72, 144, 216, 288].map(t => G(E(0, -4.4, 3, 4.6, c, out(.9)), `translate(${n(x)} ${n(-2 - q)}) rotate(${t})`)).join('') + `<circle cx="${n(x)}" cy="${n(-2 - q)}" r="2.4" fill="#f0c84a" ${out(.8)}/>`;
  let fl = ''; for (let x = 24, i = 0; x < long; x += r(24, 190), i++) fl += flower(x, ['#ffffff', '#dfe6ff', '#fff3b8'][i % 3], r(14, 24)); lay(g, drawn(fl + s + P(d + 'Z', '#6fae43', out(1.6)) + L(`M0 1H${n(long)}`, '#cdea8a', 2.6), g.w, deepH, { x: 0, y: top, scale: u }), move(0, 0));
  return (page, at, dy = 0) => { under(page, sky, 0, dy); for (const l of layers) under(page, l.q, at * per * l.pace, floor + 4 - l.q.h + dy); under(page, g, at * per, floor - top + dy); };
}
const shadow = (page, x, y, per, wide = 1.15, much = 0.4) => { for (let v = -Math.ceil(per * 0.09); v <= per * 0.09; v++) for (let u = -Math.ceil(per * wide); u <= per * wide; u++) { const d = Math.hypot(u / per / wide, v / per / 0.09), X = Math.round(x + u), Y = Math.round(y + v); if (d >= 1 || X < 0 || Y < 0 || X >= page.w || Y >= page.h) continue; const k = 1 - much * smooth(1, 0.5, d), o = (Y * page.w + X) * 4; for (let c = 0; c < 3; c++) page.p[o + c] *= k; } };

// ---------------------------------------------------------------- All attitudes at game size
function contactSheet(from) {
  const W = 1920, H = 1080, PER = 77, page = new Picture(W, H), ROW = 270, words = [], NAMES = [['stands', 'stands'], ['walks', 'walks'], ['trots', 'trots'], ['warns', 'warns'], ['rushes', 'rushes'], ['stunned', 'stunned'], ['hurt', 'hurt, both sods gone'], ['lies', 'lies']], STEP = 226;
  const wick = drawn(Mask.player({ who: 'wick', pose: 'idle', glow: .075 }), 240, 240, { x: 120, y: 200, scale: PER * 0.8 / 100 }), put = (x, y, flip) => lay(page, wick, chain(move(x, y), chain(sized(flip ? -1 : 1, 1), move(-120, -200))));
  const row = (y, names, { flip = false, x0 = 112, step = STEP, dark = '#26353f' } = {}) => names.forEach(([k, name], i) => { const x = x0 + i * step; shadow(page, x, y, PER); draw(page, parts, POSES[k], { x, y, per: PER, flip }); if (name) words.push([Math.max(4, x - 112), y - 262, name, 13, dark]); });
  // 1. The painted Meadow: two pieces of it without figures, twice as large and mirrored where they meet.
  const art = Picture.open(from), pieces = [[1200, 330, 472, false], [1200, 330, 472, true], [0, 305, 296, true]]; let at = 0; for (const [x, y, w, mirror] of pieces) { lay(page, (() => { const q = new Picture(w, 135); for (let v = 0; v < 135; v++) for (let u = 0; u < w; u++) for (let k = 0; k < 4; k++) q.p[(v * w + u) * 4 + k] = art.p[((y + v) * art.w + x + (mirror ? w - 1 - u : u)) * 4 + k]; return q; })(), [1.55 + 0.5, 0, 0, 2, at, 0]); at += w * 2.05; }
  for (let y = ROW; y < ROW + 6; y++) for (let x = 0; x < W; x++) page.p.set([0, 0, 0, 0], (y * W + x) * 4);
  row(262, NAMES); put(1868, 262, true);
  // 2. The drawn Meadow, looking the other way.
  const field = meadow({ per: PER, w: W, h: ROW, floor: 246, far: 0 }), piece = (y, x0 = 0, x1 = W) => { const q = new Picture(W, ROW); field(q, 0); for (let v = 0; v < ROW; v++) page.p.set(q.p.subarray((v * W + x0) * 4, (v * W + x1) * 4), ((y + v) * W + x0) * 4); };
  piece(ROW); row(ROW + 246, NAMES.map(v => [v[0]]), { flip: true, x0: 206 }); put(42, ROW + 246, false);
  const black = q => { const c = copy(q), v = real(INK); for (let i = 0; i < c.p.length; i += 4) for (let k = 0; k < 3; k++) c.p[i + k] = v[k] * c.p[i + 3]; return c; }, shapes = Object.fromEntries(Object.entries(parts).map(([k, q]) => [k, { ...q, picture: black(q.picture) }]));
  const white = q => { const c = copy(q); for (let i = 0; i < c.p.length; i += 4) for (let k = 0; k < 3; k++) c.p[i + k] = c.p[i + 3]; return c; }, glowing = { ...shapes, ...Object.fromEntries(GLOWS.map(k => [k, { ...parts[k], picture: white(parts[k].picture) }])) };
  // 3. In the dark with one lamp: the same place, and what falls on it. The glow of the horns is light itself, so it stays.
  piece(ROW * 2); const y3 = ROW * 2 + 246, lampAt = [838, y3 - 150], order = [['lies', 128], ['stands', 372], ['walks', 616], ['warns', 1036, true], ['rushes', 1292, true], ['stunned', 1540, true], ['hurt', 1790, true]], self = new Picture(W, H), one = (page, parts, [k, x, flip]) => draw(page, parts, POSES[k], { x, y: y3, per: PER, flip }); order.forEach(o => { one(page, parts, o); one(self, glowing, o); }); put(812, y3);
  for (let y = ROW * 2; y < ROW * 3; y++) for (let x = 0; x < W; x++) { const d = Math.hypot(x - lampAt[0], y - lampAt[1]) / PER, l = 0.95 * Math.max(0, 1 - d / 12) ** 2, o = (y * W + x) * 4, own = clamp(self.p[o] * 0.9); for (let k = 0; k < 3; k++) page.p[o + k] *= Math.max(own, [0.022, 0.032, 0.05][k] + l * [1, 0.8, 0.52][k]); }
  { const halo = new Picture(120, 120); for (let y = 0; y < 120; y++) for (let x = 0; x < 120; x++) { const d = Math.hypot(x - 59.5, y - 59.5), v = 0.55 * Math.max(0, 1 - d / 58) ** 3 + (d < 6 ? 0.9 : 0); halo.p.set([1, 0.78, 0.42, 1].map(c => c * Math.min(1, v)), (y * 120 + x) * 4); } lay(page, halo, move(lampAt[0] - 60, lampAt[1] - 60)); }
  words.push([12, ROW * 2 + 6, 'In the dark, one lamp in the middle', 13, '#d8d2c2']);
  // 4. Without colour; as black shapes; and beside the master.
  piece(ROW * 3, 0, 1010); [['stands', 128, false], ['rushes', 380, true], ['lies', 640, false], ['hurt', 890, true]].forEach(([k, x, flip]) => { shadow(page, x, ROW * 3 + 246, PER); draw(page, parts, POSES[k], { x, y: ROW * 3 + 246, per: PER, flip }); });
  for (let y = ROW * 3; y < H; y++) for (let x = 0; x < 1010; x++) { const o = (y * W + x) * 4, l = unlab([lab(page.p[o], page.p[o + 1], page.p[o + 2])[0], 0, 0]); for (let k = 0; k < 3; k++) page.p[o + k] = l[k]; } words.push([12, ROW * 3 + 6, 'Without colour', 13, '#26353f']);
  const plain = (x0, x1, c) => { const v = real(c); for (let y = ROW * 3; y < H; y++) for (let x = x0; x < x1; x++) page.p.set([...v, 1], (y * W + x) * 4); }; plain(1014, 1380, '#dfe5e6'); plain(1384, W, '#93a89a');
  NAMES.forEach(([k], i) => { const x = 1062 + i % 4 * 88, y = ROW * 3 + 92 + Math.floor(i / 4) * 78; draw(page, shapes, POSES[k].filter(q => !GLOWS.includes(q.name) && !q.name.startsWith('bird')), { x, y, per: 40 / 2.87, flip: i % 2 > 0 }); }); words.push([1026, ROW * 3 + 6, 'As a black shape, 40 pixels high', 13, '#26353f']);
  const mk = PER / 312 / K; lay(page, master, [mk, 0, 0, mk, 1530 - 530 * PER / 312, ROW * 3 + 246 - 1201 * PER / 312]); draw(page, parts, POSES.stands.filter(q => q.name !== 'bird-sits'), { x: 1790, y: ROW * 3 + 246, per: PER }); words.push([1396, ROW * 3 + 6, 'The master', 13, '#1c2a24'], [1660, ROW * 3 + 6, 'From its parts', 13, '#1c2a24']);
  const tmp = join(PICTURES, 'hill-ram-sheet.tmp.png'), to = join(PICTURES, 'hill-ram-sheet.png'); writePng(tmp, page.bytes(), 3); write(tmp, to, words); rmSync(tmp); say(to, Math.round(statSync(to).size / 1024) + ' KB');
}

// ---------------------------------------------------------------- The moving picture
function movie(only) {
  const W = 1152, H = 616, PER = 154, FLOOR = 540, RATE = 20, frames = film(RATE), last = frames.at(-1).x, T = TIMES; // The camera stands while the ram walks, goes with it when it trots, and stands again while it warns.
  const KEYS = [[0, 0], [T.walk, 0], [T.walk + T.change + 0.5, 1], [T.walk + T.change + T.trot, 1], [T.walk + T.change + T.trot + T.stop + T.stand, 2], [T.walk + T.change + T.trot + T.stop + T.stand + T.warn, 2], [T.walk + T.change + T.trot + T.stop + T.stand + T.warn + 0.35, 3], [T.walk + T.change + T.trot + T.stop + T.stand + T.warn + T.rush + T.brake + 0.2, 4], [99, 4]], SPOTS = [0, 3.9, 3.1, 4.1, 3.2];
  const spot = f => { const k = KEYS.findIndex(q => q[0] > f.t) - 1, [t0, p] = KEYS[Math.max(0, k)], [t1, q] = KEYS[Math.max(0, k) + 1], at = p => p ? SPOTS[p] : 2.05 + Math.min(f.x, WALKED); return at(p) + (at(q) - at(p)) * clamp((f.t - t0) / (t1 - t0)); }, WALKED = frames.findLast(f => f.t < T.walk).x, raw = frames.map(f => f.x - spot(f));
  const cams = raw.map((_, i) => { let s = 0, w = 0; for (let k = -6; k <= 6; k++) { const m = Math.exp(-((k / 2.6) ** 2)); s += m * raw[clamp(i + k, 0, raw.length - 1)]; w += m; } return s / w + 2.05; }), LEFT = 2.05, travel = Math.max(...cams) + 1; const field = meadow({ per: PER, w: W, h: H, floor: FLOOR, far: travel }), page = new Picture(W, H), dust = [], shots = []; seeded(5);
  const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], earth = [real('#8a6a49'), real('#c9bd8c'), real('#5d9a3a')];
  const clod = (x, y, q, c, a, soft) => { for (let v = Math.floor(y - q); v <= y + q; v++) for (let u = Math.floor(x - q); u <= x + q; u++) { if (u < 0 || v < 0 || u >= W || v >= H) continue; const far = Math.hypot(u + 0.5 - x, v + 0.5 - y), m = a * (soft ? smooth(q, 0, far) : clamp(q - far + 0.5)), o = (v * W + u) * 4; if (m > 0) for (let k = 0; k < 3; k++) page.p[o + k] += (c[k] - page.p[o + k]) * m; } };
  const pictures = frames.map((f, i) => { // Earth that a hoof throws up, where the rig has a foot that pushes.
    if (f.warns && f.w > 0.35 || f.rushes) { const foot = f.parts.filter(p => p.name === (f.warns ? 'front-lower' : 'back-lower')).at(-1), many = f.warns ? 3 : f.v > 3 ? 7 : 4; for (let k = 0; k < many; k++) dust.push({ x: f.x + foot.x + r(-.1, .1), y: -0.04, vx: -r(.6, f.warns ? 2.2 : 3) + f.v * 0.18, vy: -r(.8, f.warns ? 2 : 3.2), q: r(.025, .06), t: f.t, c: Math.floor(r(0, 2.9)), puff: k % 3 === 0 && !f.warns }); } return i; });
  const shoot = i => {
    const f = frames[i], cam = Math.max(0, cams[i]), x = (LEFT + f.x - cam) * PER; field(page, cam); shadow(page, x, FLOOR + 1, PER, 1.2, 0.42); draw(page, parts, f.parts, { x, y: FLOOR, per: PER });
    for (const d of dust) { const t = f.t - d.t; if (t < 0 || t > 0.65) continue; const X = (LEFT + d.x + d.vx * t - cam) * PER, Y = FLOOR + Math.min(0, d.y + d.vy * t + (d.puff ? 1.2 : 5) * t * t) * PER; clod(X, Y, (d.puff ? d.q * (4 + 9 * t) : d.q * (1 - t * 0.5)) * PER, earth[d.puff ? 1 : d.c], d.puff ? 0.75 * (1 - t / 0.65) : 1 - smooth(0.4, 0.65, t), d.puff); }
    const b = Buffer.alloc(W * H * 3); for (let y = 0; y < H; y++) for (let u = 0; u < W; u++) { const o = (y * W + u) * 4, q = (y * W + u) * 3, m = (BAYER[(y & 3) * 4 + (u & 3)] / 16 - 0.47) * 3.4; for (let k = 0; k < 3; k++) b[q + k] = clamp(Math.round(255 * fromLinear(clamp(page.p[o + k])) + m), 0, 255); } return b;
  };
  if (only) { shots.push(...only.map(shoot)); const cols = 2, q = { width: W * cols, height: H * Math.ceil(only.length / cols) }; q.data = Buffer.alloc(q.width * q.height * 4, 255); shots.forEach((b, i) => { for (let y = 0; y < H; y++) for (let u = 0; u < W; u++) b.copy(q.data, ((Math.floor(i / cols) * H + y) * q.width + (i % cols) * W + u) * 4, (y * W + u) * 3, (y * W + u) * 3 + 3); }); const to = process.env.OUT; writePng(to, q, 3); say(to); return; }
  say(moving(join(PICTURES, 'hill-ram-moves.png'), { wide: W, high: H, rate: RATE, many: pictures.length, shoot }));
}
if (process.argv[2] === 'sheet') contactSheet(process.argv[3]); else if (process.argv[2] === 'film') movie(process.argv[3]?.split(',').map(Number)); else say('sheet <painted meadow.png> or film');
