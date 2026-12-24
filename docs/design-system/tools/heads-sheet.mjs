// Draws a sheet of the players' new heads in plain Node: no browser, no Unity.
//   node docs/design-system/tools/heads-sheet.mjs     writes pictures/heads-1.png and says what it measured
// Everything is at game size: 77 pixels for a Block, the figure at 0.8. The cave and the city are the real pictures of step 1; the four other lands are only plain stand-ins.
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { Page, colour } from './raster.mjs';
import { readPng, fromLinear, toLinear } from './sheet.mjs';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { Scene, lamp } from '../../sandbox/look/step-1/scene.mjs';
import { behind } from '../../sandbox/look/step-1/view.mjs';
import { write } from '../../sandbox/look/words.mjs';
const here = dirname(fileURLToPath(import.meta.url)), Mask = createRequire(import.meta.url)('../art/mask-art.js'), { C } = createRequire(import.meta.url)('../art/lantern-art.js');
const W = 1920, H = 1080, BLOCK = 76.8, SIZE = BLOCK * 0.8 / 100, FOUR = ['wick', 'reed', 'tallow', 'glim'], page = new Page(W, H).cover(() => colour(C.abyss)), words = [];
// Which pixels are whose fire and mask, for measuring.
const trace = Object.fromEntries(FOUR.map(w => [w, new Float32Array(W * H)]));
function figure(who, x, y, { k = 1, box, ...more } = {}) {
  const over = new Float32Array(W * H), draw = (only, trace) => page.draw(Mask.player({ who, ...more, only }), { x, y, scale: SIZE * k, box, trace });
  draw('flame', trace[who]); draw('body', over); for (let i = 0; i < W * H; i++) trace[who][i] *= 1 - over[i]; draw('mask', trace[who]);
}

// ---------------------------------------------------------------- The grounds
const mix = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t), smooth = (a, b, v) => { const t = Math.max(0, Math.min(1, (v - a) / (b - a))); return t * t * (3 - 2 * t); }, hash = (x, y) => { const v = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return v - Math.floor(v); };
const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), a = x - i, b = y - j, p = a * a * (3 - 2 * a), q = b * b * (3 - 2 * b); return (hash(i, j) * (1 - p) + hash(i + 1, j) * p) * (1 - q) + (hash(i, j + 1) * (1 - p) + hash(i + 1, j + 1) * p) * q; };
/** One of the real scenes, 80 pixels for a Block, made as large as the game shows it. */
function real(kind, wide, high) {
  const cols = Math.ceil(wide / BLOCK) + 1, city = kind === 'city', view = behind([200, 85]), rows = [...Array(3).fill((city ? '~' : '.').repeat(cols)), '#'.repeat(cols)], s = new Scene(rows, { inside: 3, day: 'bright', lamps: city ? [] : [lamp(-3, 1)], ...(city ? { view: (x, y, c) => view(x + 13.5, y + 9, c) } : {}) });
  const f = 80 / BLOCK, top = (3 + GROUND) * 80 - high * f; return (x, y) => { const u = Math.min(s.wide - 1.001, (x + 0.5) * f - 0.5), v = Math.max(0, Math.min(s.high - 1.001, top + (y + 0.5) * f - 0.5)), i = Math.max(0, Math.floor(u)), j = Math.floor(v), a = Math.max(0, u - i), b = v - j, at = (p, q, k) => s.rgb[(q * s.wide + p) * 3 + k]; return [0, 1, 2].map(k => 255 * fromLinear(Math.min(1, (at(i, j, k) * (1 - a) + at(i + 1, j, k) * a) * (1 - b) + (at(i, j + 1, k) * (1 - a) + at(i + 1, j + 1, k) * a) * b))); };
}
const LAND = {
  green: { sky: ['#6fb4e0', '#cfeaf2'], far: '#a5cfcf', near: '#86b985', top: '#8fc75a', body: '#4d6b3a', deep: '#40502f' },
  snow: { sky: ['#a9c6dc', '#e9f1f5'], far: '#d3e0ea', near: '#e2ebf1', top: '#ffffff', body: '#e4ecf2', deep: '#c0cfdc' },
  sand: { sky: ['#8fc4de', '#f3e8c9'], far: '#ead7a4', near: '#e5cb8c', top: '#f8e6b4', body: '#e6c988', deep: '#cfae6d' },
  sky: { sky: ['#4f9fdc', '#9fd3f0'] }
};
function land(kind, wide, high, k = 1) {
  const q = Object.fromEntries(Object.entries(LAND[kind]).map(([n, v]) => [n, Array.isArray(v) ? v.map(colour) : colour(v)])), floor = high - GROUND * BLOCK * k;
  return (x, y) => {
    let c = mix(q.sky[0], q.sky[1], y / high); const cloud = smooth(0.56, 0.78, noise(x / 90 / k, y / 26 / k) * 0.65 + noise(x / 34 / k, y / 13 / k) * 0.35); c = mix(c, [250, 252, 253], cloud * (kind === 'sky' ? 0.85 : 0.5)); if (!q.top) return c;
    const hill = (f, up, seed) => floor - up * BLOCK * k * (0.35 + noise(x / f / k + seed, seed)); if (y > hill(190, 1.3, 4)) c = q.far; if (y > hill(120, 0.75, 9)) c = mix(q.near, q.far, 0.25);
    const edge = floor + (kind === 'green' ? -3.5 * k * hash(Math.floor(x / 2 / k), 3) : 1.2 * k * (noise(x / 20 / k, 7) - 0.5)); if (y >= edge) c = y < floor + 6 * k ? q.top : mix(q.body, q.deep, smooth(0, GROUND * BLOCK * k, y - floor) * 0.8 + 0.2 * noise(x / 9 / k, y / 5 / k)); return c;
  };
}

// ---------------------------------------------------------------- The sheet
const GROUND = 0.32, TOP = 214, MIDDLE = 228, LARGE = H - TOP - 2 * MIDDLE, PLACES = [0.13, 0.35, 0.575, 0.84];
// 1. As black shapes.
page.cover(() => colour('#dfe5e6'), [0, 0, W, TOP]); const black = { flat: C.ink };
[['Full health', { h: 1 }], ['The last flame', { h: 0.45 }], ['The masks alone', null]].forEach(([name, o], n) => {
  words.push([n * 640 + 12, 6, name, 14, '#33424c']);
  FOUR.forEach((who, i) => { const x = n * 640 + 640 * PLACES[i], y = TOP - 14; if (o) page.draw(Mask.player({ who, glow: 0, ...o }), { x, y, scale: SIZE, ...black }); else { const [a, b] = [[-34, 16], [-26, 14], [-42, 18], [-62, 38]][i]; page.draw(Mask.mask(who), { x: x + a, y: TOP / 2 + 26, scale: SIZE, ...black }); page.draw(Mask.mask(who), { x: x + b, y: TOP / 2 + 40, scale: SIZE * 2, ...black }); } });
});
// 2. In colour on six grounds.
const DAY = 0.075; [['Dark cave', 'cave', 0.3], ['The city', 'city', 0.2], ['Green land by day', 'green', DAY], ['Snow', 'snow', DAY], ['Yellow sand', 'sand', DAY], ['Open sky', 'sky', DAY]].forEach(([name, kind, shine], n) => {
  const x0 = n % 3 * 640, y0 = TOP + Math.floor(n / 3) * MIDDLE, box = [x0, y0, 640, MIDDLE]; page.cover(kind === 'cave' || kind === 'city' ? real(kind, 640, MIDDLE) : land(kind, 640, MIDDLE), box); words.push([x0 + 12, y0 + 6, name, 14, n < 2 ? '#efe8d8' : '#26353f']);
  FOUR.forEach((who, i) => figure(who, x0 + 640 * PLACES[i], y0 + MIDDLE - (kind === 'sky' ? 14 + 16 * (i % 2) : GROUND * BLOCK), { box, glow: shine }));
});
// 3. Twice as large.
[['cave', 0.3], ['snow', DAY]].forEach(([kind, shine], n) => {
  const x0 = n * 960, y0 = H - LARGE, box = [x0, y0, 960, LARGE]; if (kind === 'cave') { const small = real('cave', 480, Math.ceil(LARGE / 2)); page.cover((x, y) => small(x / 2 - 0.25, y / 2 - 0.25), box); } else page.cover(land(kind, 960, LARGE, 2), box); words.push([x0 + 12, y0 + 6, 'Twice as large', 14, n ? '#26353f' : '#efe8d8']);
  FOUR.forEach((who, i) => figure(who, x0 + 960 * [0.14, 0.36, 0.6, 0.86][i], H - GROUND * BLOCK * 2, { k: 2, box, glow: shine }));
});

// ---------------------------------------------------------------- What is measured in the finished picture
const picture = page.picture(), lab = (r, g, b) => { [r, g, b] = [r, g, b].map(v => toLinear(v / 255)); const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
const DANGERS = Object.fromEntries(['slam', 'sweep', 'toll', 'snare'].map(d => [d, lab(...colour(C[d]))]));
for (const who of FOUR) {
  const least = Object.fromEntries(Object.keys(DANGERS).map(d => [d, [1e9]])); for (let i = 0; i < W * H; i++) { if (trace[who][i] < 0.6) continue; const c = lab(...picture.data.subarray(i * 4, i * 4 + 3)); for (const d in DANGERS) { const f = 100 * Math.hypot(...c.map((v, k) => v - DANGERS[d][k])); if (f < least[d][0]) least[d] = [f, i % W, Math.floor(i / W)]; } }
  console.log(`${who.padEnd(7)} nearest to a danger's colour: ` + Object.entries(least).map(([d, [f, x, y]]) => `${d} ${f.toFixed(1)} (${x}, ${y})`).join(', '));
}
// Heights in Blocks, alone on empty paper, to the tip of the longest tongue and without the outline round it (1.2 pixels).
const alone = svg => { const t = new Float32Array(160000); new Page(400, 400).draw(svg, { x: 200, y: 380, scale: SIZE, trace: t }); let top = 400, left = 400; for (let i = 0; i < 160000; i++) if (t[i] > 0.5) { top = Math.min(top, Math.floor(i / 400)); left = Math.min(left, i % 400); } return [(380 - top - 1.2) / BLOCK, (200 - left - 1.2) / BLOCK]; };
for (const who of FOUR) {
  const [mask] = alone(Mask.player({ who, only: 'mask' })), fire = (h, sparks) => alone(Mask.player({ who, h, glow: 0, only: 'flame', sparks })), [full, back] = fire(1, false), [high] = fire(1, true), [last] = fire(0.45, false);
  const q = new Page(200, 200).draw(Mask.mask(who), { x: 100, y: 120, scale: SIZE }).picture().data, rows = new Map(); for (let y = 103; y < 118; y++) for (let x = 92; x < 102; x++) { const i = (y * 200 + x) * 4; if (lab(...q.subarray(i, i + 3))[0] > 0.93) rows.set(y, (rows.get(y) ?? 0) + 1); }
  console.log(`${who.padEnd(7)} top of the fire ${full.toFixed(2)} above the feet (with sparks ${high.toFixed(2)}), ${back.toFixed(2)} back; above the mask ${(full - mask).toFixed(2)}, at the last flame ${(last - mask).toFixed(2)}; left eye ${rows.size} pixels high, ${Math.max(...rows.values())} wide; mask metal at most ${Math.max(...Mask.TONE[who].metal.slice(1).map(c => lab(...colour(c))[0])).toFixed(2)} light`);
}
console.log(`A stretched hand: its tip is ${(Mask.REACH * 0.008).toFixed(2)} from the shoulder, ${((Mask.REACH + 5) * 0.008).toFixed(2)} from the middle of the body`);
const out = join(here, '../pictures/heads-1.png'), plain = out.replace('.png', '-plain.png'); writePng(plain, picture, 1); write(plain, out, words); rmSync(plain); writePng(out, readPng(out), 7); console.log('pictures/heads-1.png');
