// Paints rarities.png: the frames of the six Rarities, large, at true size, in grey, and in a bag (ticket #22).
//   node docs/sandbox/look/rarities.mjs
// The outline tells the Rarity and the colour only agrees. All sizes are in pixels of a frame of 56 x 56.
import { rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { B, W, H, N, clamp, light, Sheet, lift, area, pen, halo, place } from './brush.mjs';
import { readPng, writePng, fromLinear, toLinear } from '../../design-system/tools/sheet.mjs';
import { C, here, paint, resources, say, shine } from './cave.mjs';
import { layOn } from './living.mjs';
import { BRASS, SCRAPS, lampcap } from './made.mjs';
import { dangerColours } from './measure.mjs';
import { write } from './words.mjs';

const out = new Sheet(), INK = light('#0b111b'), { lay } = layOn(out), put = (c, a = 1) => lift((i, q) => out.put(i, c, q * a));
for (let i = 0; i < N; i++) out.put(i, INK, 1);

// ---------------------------------------------------------------- The frames
const TAU = Math.PI * 2, round = (r, from = 0, to = TAU, many = 90) => Array.from({ length: many + 1 }, (_, k) => { const a = from + (to - from) * k / many; return [Math.sin(a) * r, -Math.cos(a) * r]; });
/** A circle with square notches cut into it. at: where, in turns from the top. */
function notched(r, at, wide, deep) {
  const half = Math.asin(wide / 2 / r), line = [];
  at.forEach((t, k) => { const a = t * TAU, b = (at[k + 1] ?? at[0] + 1) * TAU, turn = ([x, y]) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)], low = -(r * Math.cos(half) - deep); line.push([-wide / 2, low], [wide / 2, low]); line.splice(-2, 2, turn([-wide / 2, low]), turn([wide / 2, low])); line.push(...round(r, a + half, b - half, Math.ceil(80 / at.length))); });
  return [...line, line[0]];
}
/** A gear: teeth stand on a circle. */
const gear = (r, high, teeth, share) => { const line = []; for (let k = 0; k < teeth; k++) { const a = k / teeth * TAU, w = share * TAU / teeth / 2; line.push(...round(r + high, a - w, a + w, 4), ...round(r, a + w * 1.12, a + TAU / teeth - w * 1.12, 6)); } return [...line, line[0]]; };
const star = (long, short, points) => Array.from({ length: points * 2 }, (_, k) => round(k % 2 ? short : long, k / points / 2 * TAU, 0, 1)[0]);

export const FRAMES = [
  { name: 'Still', rim: '#66737a', draw: f => { f.line(round(26), 3); } },
  { name: 'Ticking', rim: '#5f9c8c', draw: f => { f.line(notched(26, [0, 0.5], 10, 5.5), 3); } },
  { name: 'Chiming', rim: '#94774d', draw: f => { f.line(notched(26, [0, 1 / 3, 2 / 3], 10, 5.5), 3); } },
  { name: 'Striking', rim: '#c9d6da', draw: f => { f.line(gear(21.5, 4.8, 8, 0.52), 3); } },
  { name: 'Midnight', rim: '#2f4fa8', draw: f => {
    f.fill(star(28, 20.8, 12), '#c9d6da'); f.fill(star(25.4, 19.6, 12), '#2f4fa8'); f.fill(star(21.6, 17.6, 12), '#101c40');
    for (const [x, y, r] of [[-13.5, -11.5, 1.1], [14.5, -8.5, 0.8], [12, 13, 1.2], [-15.5, 6.5, 0.8], [-3, 17, 0.7]]) f.spot(x, y, r, '#ffffff');
  } },
  { name: 'Thirteenth', rim: '#f4f7f8', draw: f => { f.light(0, 3.5, 21, 7, 0.42); f.fill(round(21, 0, TAU).map(([x, y]) => [x, y + 3.5]), '#000000'); f.line(round(21).map(([x, y]) => [x, y + 3.5]), 4); f.line([[0, -26.2], [0, -23.4]], 3.4); } }
];
/** Draws a frame with its middle at (x, y) in pixels of the picture, so many times as large as in the game. */
function frame(n, x, y, size) {
  const { draw, rim } = FRAMES[n], at = ([u, v]) => [(x + u * size) / B, (y + v * size) / B], scale = size;
  draw({
    line: (pts, wide, colour = rim) => { pen(pts.map(at), wide * scale); put(light(colour)); },
    fill: (pts, colour) => { area([pts.map(at)]); put(light(colour)); },
    spot: (u, v, r, colour) => { pen([at([u, v]), at([u + 0.01, v])], r * 2 * scale); put(light(colour)); },
    // Soft light round a disc.
    light: (u, v, r, far, much) => { const [cx, cy] = [x + u * scale, y + v * scale], R = (r + far) * scale; for (let j = Math.floor(cy - R); j <= cy + R; j++) for (let i = Math.floor(cx - R); i <= cx + R; i++) { const d = Math.hypot(i + 0.5 - cx, j + 0.5 - cy) / scale - r; if (d < far) out.add(j * W + i, [1, 1, 1], much * clamp(1 - Math.max(0, d) / far) ** 2); } }
  });
}

// ---------------------------------------------------------------- The things: each fits a circle of 36
const px = v => v / B, hud = name => { const p = readPng(join(resources, 'Hud', name + '.png')); return (x, y, tall) => place(p, { x: 0, y: 0, width: p.width, height: p.height, hingeX: p.width / 2, hingeY: p.height / 2 }, { x: px(x), y: px(y), scale: tall / p.height / B }, (i, c, a) => out.put(i, c, a)); };
const THINGS = {
  blade: (x, y) => { pen([[px(x - 12), px(y + 12)], [px(x - 5), px(y + 5)]], 3); put(C['bronze-dark']); lay('Figures/body-wick-wick', 'weapon', { x: px(x - 7.5), y: px(y + 7.5), turn: -45, size: 0.78 }); },
  lampcap: (x, y) => { paint.rgb.fill(0); shine.rgb.fill(0); lampcap(px(x), px(y + 16), 0.42, 0); for (let j = y - 19; j < y + 19; j++) for (let i = x - 19; i < x + 19; i++) { const o = (j * W + i) * 3, d = Math.hypot(i + 0.5 - x, j + 0.5 - y), much = clamp((18.5 - d) / 7); for (let k = 0; k < 3; k++) out.rgb[o + k] += (paint.rgb[o + k] * 0.7 + shine.rgb[o + k]) * much; } },
  scrap: (x, y) => { const { shape, fold, holes } = SCRAPS[1](), at = ([u, v]) => [px(x + (u * 0.94 - v * 0.34) * 15), px(y + (u * 0.34 + v * 0.94) * 15)], line = shape.map(at); pen([...line, line[0]], 4); put(C.abyss); area([line]); put(BRASS.map(v => v * 1.45)); area([fold.map(at)]); put(BRASS.map(v => v * 0.6)); for (const h of holes) { const [u, v] = at(h); pen([[u, v], [u + 1e-4, v]], 5); put(C.abyss); } for (let k = 0; k + 1 < line.length; k++) if (line[k + 1][0] - line[k][0] > Math.abs(line[k + 1][1] - line[k][1]) * 0.3) { pen([line[k], line[k + 1]], 1.6); put(light('#e9d7a4')); } },
  hook: (x, y) => { halo(px(x), px(y), px(17)); lift((i, a) => out.add(i, C.thread, a * 0.12)); lay('Drawn/signs', 'hook', { x: px(x), y: px(y + 3), size: 0.56 }); },
  lamp: (x, y) => hud('lamp-wick')(x, y, 34),
  bead: (x, y) => hud('bead')(x, y, 34)
};
const thing = (name, x, y) => THINGS[name](Math.round(x), Math.round(y));

// ---------------------------------------------------------------- The page
const words = [], ACROSS = k => 210 + k * 300, MINE = ['bead', 'lampcap', 'scrap', 'hook', 'lamp', 'blade'], SHAPES = ['plain circle', '2 notches', '3 notches', 'gear with 8 teeth', 'star with 12 points', 'white ring, mark above it'];
const slot = (n, what, x, y) => { frame(n, x, y, 1); if (what) thing(what, x, y + (n === 5 ? 3.5 : 0)); };
FRAMES.forEach((f, n) => {
  const x = ACROSS(n); frame(n, x, 185, 4); words.push([x, 315, f.name, 22, '#efe8d8', true], [x, 345, SHAPES[n], 15, '#a9b6bc', true]);
  slot(n, MINE[n], x, 480);
});
words.push([20, 14, '4 times as large, empty', 15], [20, 420, 'True size, 56 x 56', 15], [20, 550, 'The same in grey', 15]);
// A bag of 5 x 3 with mixed Rarities, most of them common. Two slots are empty.
const BAG = [[0, 'bead'], [0, 'scrap'], [3, 'blade'], [1, 'lampcap'], [0, 'hook'], [1, 'lamp'], null, [5, 'lamp'], [0, 'lampcap'], [2, 'scrap'], [4, 'blade'], [2, 'bead'], [0, 'blade'], null, [1, 'hook']], STEP = 64, bagAt = [560, 810];
const panel = (x, y) => { const box = g => [[x - 44 - g, y - 44 - g], [x + 4 * STEP + 44 + g, y - 44 - g], [x + 4 * STEP + 44 + g, y + 2 * STEP + 44 + g], [x - 44 - g, y + 2 * STEP + 44 + g]].map(([u, v]) => [px(u), px(v)]); area([box(2)]); put(light('#2a3742')); area([box(0)]); put(INK); };
panel(...bagAt); BAG.forEach((b, k) => { const x = bagAt[0] + k % 5 * STEP, y = bagAt[1] + Math.floor(k / 5) * STEP; if (b) slot(b[0], b[1], x, y); else { pen(round(22).map(([u, v]) => [px(x + u), px(y + v)]), 1); put(light('#1d2832')); } });
words.push([bagAt[0] - 44, bagAt[1] - 76, 'A bag at true size', 15], [bagAt[0] + 560 - 44, bagAt[1] - 76, 'The same bag in grey', 15]);

// The copies in grey, pixel for pixel.
const grey = (x0, y0, w, h, dx, dy) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const a = ((y0 + j) * W + x0 + i) * 3, b = ((y0 + dy + j) * W + x0 + dx + i) * 3, v = 0.2126 * out.rgb[a] + 0.7152 * out.rgb[a + 1] + 0.0722 * out.rgb[a + 2]; out.rgb[b] = out.rgb[b + 1] = out.rgb[b + 2] = v; } };
FRAMES.forEach((_, n) => grey(ACROSS(n) - 36, 444, 72, 72, 0, 130)); grey(bagAt[0] - 48, bagAt[1] - 48, 4 * STEP + 96, 2 * STEP + 96, 560, 0);

// How different two frames are in grey at true size: the share of the 56 x 56 pixels that differ clearly.
const L = (n, i, j) => 100 * Math.cbrt(out.rgb[((610 - 28 + j) * W + ACROSS(n) - 28 + i) * 3]);
console.log('Pixels of the outline that differ clearly in grey, of 56 x 56. The middle, where the thing lies, is left out:');
for (let a = 0; a < 6; a++) console.log('  ' + FRAMES[a].name.padEnd(11) + FRAMES.map((_, b) => { let c = 0; for (let j = 0; j < 56; j++) for (let i = 0; i < 56; i++) if (Math.hypot(i - 27.5, j - 27.5) > 18 && Math.abs(L(a, i, j) - L(b, i, j)) > 15) c++; return String(c).padStart(6); }).join(''));

const data = Buffer.alloc(N * 4), plain = join(tmpdir(), `rarities-${process.pid}.png`);
for (let i = 0; i < N; i++) { for (let k = 0; k < 3; k++) data[i * 4 + k] = clamp(Math.round(255 * fromLinear(clamp(out.rgb[i * 3 + k]))), 0, 255); data[i * 4 + 3] = 255; }
writePng(plain, { width: W, height: H, data }); dangerColours(data, Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255))); write(plain, join(here, 'rarities.png'), words); rmSync(plain); say('rarities.png');
