// Draws a sheet of the players' new heads in plain Node: no browser, no Unity.
//   node docs/design-system/tools/heads-sheet.mjs     writes pictures/heads-1.png and says what it measured
// Everything is at game size: 77 pixels for a Block, the figure at 0.8.
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { Page, colour } from './raster.mjs';
import { readPng } from './sheet.mjs';
import { BLOCK, DANGERS, FOUR, GROUND, SIZE, lab, land, real } from './heads-grounds.mjs';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { write } from '../../sandbox/look/words.mjs';
const here = dirname(fileURLToPath(import.meta.url)), Mask = createRequire(import.meta.url)('../art/mask-art.js'), { C } = createRequire(import.meta.url)('../art/lantern-art.js');
const W = 1920, H = 1080, page = new Page(W, H).cover(() => colour(C.abyss)), words = [];
// Which pixels are whose fire and mask, for measuring.
const trace = Object.fromEntries(FOUR.map(w => [w, new Float32Array(W * H)]));
function figure(who, x, y, { k = 1, box, ...more } = {}) {
  const over = new Float32Array(W * H), draw = (only, trace) => page.draw(Mask.player({ who, ...more, only }), { x, y, scale: SIZE * k, box, trace });
  draw('flame', trace[who]); draw('body', over); for (let i = 0; i < W * H; i++) trace[who][i] *= 1 - over[i]; draw('mask', trace[who]);
}

// ---------------------------------------------------------------- The sheet
const TOP = 214, MIDDLE = 228, LARGE = H - TOP - 2 * MIDDLE, PLACES = [0.13, 0.35, 0.575, 0.84];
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
const picture = page.picture();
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
