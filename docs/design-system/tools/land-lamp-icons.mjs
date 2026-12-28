// The bag icons of the four lamps of the lands, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/land-lamp-icons.mjs [--check]
import assert from 'node:assert/strict';
import { readFileSync, unlinkSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { E, G, L, P, drawn, out, real } from './drawn.mjs';
import { Picture, lab } from './painted.mjs';
import { dangers } from './painted-light.mjs';
import { readPng, toLinear, writePng } from './sheet.mjs';
import { deep } from './step-2-ui-check.mjs';
import { write } from '../../sandbox/look/words.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), name = 'land-lamp-icons';
const sheet = join(base, 'art/first-world', name), picture = join(base, 'pictures', name + '.png');
const cell = 56, side = 44, pad = (cell - side) / 2, columns = 4;

const ink = '#0b111b';
const wood = '#a37e55', woodDk = '#6c4f35', woodLt = '#c4a277', scale = '#8d7055', scaleDk = '#57432f', scaleLt = '#b39a7c';
const ivory = '#dfd9c6', creamSh = '#a49f90', skin = '#8b7788', skinDk = '#62525f', leaf = '#87b07b', leafDk = '#4a7854';
const ice = '#578cad', iceTop = '#d4ebf4', iceLow = '#36627f', sacking = '#b3a27a', sackingDk = '#7a6e52', patch = '#6c7d86';
const rock = '#9a9c94', rockTop = '#c0c1b6', rockLow = '#62686a', crystal = '#a9c9cd', crystalDk = '#658c96', light = '#f3ecc8', warm = '#ecd08c';
const shape = (d, c, w = 2) => P(d, c, out(w));
const flame = (x, y, k) => G(P('M0 0C-6 0 -7 -6 -4 -10C-2 -13 -1 -15 1 -19C3 -14 7 -10 6 -5C5.6 -1.6 3 0 0 0Z', light), `translate(${x} ${y}) scale(${k})`);

/** A scale of the cone, its tip up. */
const flake = (x, y, turn, k = 1) => G(shape('M-5 5Q-6.6 -2 -3 -5.4L0 -8.6L3 -5.4Q6.6 -2 5 5Z', scale, 1.8 / k) + P('M.6 -7L2.4 -4.8Q5.4 -1.6 4 4.4H.8Q3 -1 .6 -7Z', scaleDk) + L('M-3.4 -2.6L-1.4 -5', scaleLt, 1.5), `translate(${x} ${y}) rotate(${turn}) scale(${k})`);
const gem = (x, y, turn, w, h) => G(shape(`M${-w} 0V${-h + w}L${-w * .2} ${-h}L${w} ${-h + w * 1.3}V0Z`, crystal, 1.9) + P(`M${w * .1} 0V${-h + w * 1.6}L${-w * .1} ${-h + 1.2}L${w * .86} ${-h + w * 1.4}V0Z`, crystalDk), `translate(${x} ${y}) rotate(${turn})`);

// Lit, all four: what they are for. The same things as in the World, with fewer parts.
const art = {
  'turnip-lamp': [
    shape('M4 38H30V42H4Z', wood, 1.9), shape('M7 38.6V5H12.4V38.6Z', wood, 1.9), P('M10.4 9V38H11.6V9Z', woodDk), shape('M4 3H34V8H4Z', wood, 1.9), P('M5 6H33V7.2H5Z', woodDk), L('M14 4.4H28', woodLt, 1.2),
    L('M27.6 8V14', ink, 2.2), shape('M26.6 16Q21 14.6 19.6 10.6Q25 10.4 27.6 13.6Q30.4 9.8 36 10.4Q34 15 28.6 16Z', leaf, 1.7), P('M28 15.2Q30.6 11.6 34.6 11.2Q33 14.6 28.4 15.4Z', leafDk),
    shape('M27.4 15.4Q41 14.8 41 24.4Q40.6 32 31 35Q29.4 37.4 29.8 41Q26.4 39 25.4 35Q15 32 14.8 24.4Q14.6 15 27.4 15.4Z', ivory), P('M27.4 16.4Q39.4 16 40 23Q34 19.6 27.6 20.6Q21 19.6 15.8 23Q16.4 16 27.4 16.4Z', skin), P('M39.8 24Q39.6 31 30.4 34.2Q28.8 36 28.8 38.6Q26.6 36.4 28 33.4Q37 30 37.4 22.4Z', creamSh),
    shape('M27.8 33.4Q24.6 32.6 22 30.4Q18.6 27.4 18.8 22.6Q22.6 23.4 24.6 26Q25.4 22 27.8 19.6Q30.2 22 31 26Q33 23.4 36.8 22.6Q37 27.4 33.6 30.4Q31 32.6 27.8 33.4Z', light, 1.7), L('M27.8 32.6V25.6M27.4 32.4L22.6 26.6M28.2 32.4L33 26.6', '#c9a565', 1.2),
  ].join(''),

  'cone-lamp': G([
    shape('M12.4 28H22L23 34.4L28.4 38.4V42H5.4V38.4L11.4 34.4Z', ice), P('M17.4 30H21L21.8 35L27 39V41H18L19.4 36Z', iceLow), L('M9.4 39.6L13.6 35.4', iceTop, 2),
    flake(17, 9, 0, .86), flake(12.4, 14, -38, .84), flake(21.6, 14, 38, .84), flake(9.8, 20, -62, .88), flake(24.2, 20, 62, .88), flake(10.4, 26, -76, .84), flake(23.6, 26, 76, .84), flake(13.8, 29.4, -24, .66), flake(20.2, 29.4, 24, .66),
    P('M17 11Q23.6 17.6 22 23.6Q20.8 28.4 17 29.4Q13.2 28.4 12 23.6Q10.4 17.6 17 11Z', warm, out(1.8)), flame(16.6, 28, .74),
  ].join(''), 'translate(4.4 0)'),

  'shade-lamp': [
    shape('M10 42Q10.6 37.4 22 37.4Q33.4 37.4 34 42Z', ivory, 1.9), P('M24 38.4Q31.6 38.8 32.6 41H22Q25 40 24 38.4Z', creamSh),
    shape('M24 30Q30 27.4 33.4 30.6Q36.6 33 41 30.6L40 34L41.4 37Q36 38.4 32 35.4Q28.6 33 24 35Z', ivory, 1.7), P('M25 33.4Q29.4 31.4 33 34.2Q36.6 36.6 40 35.6V36.2Q36 37.2 32.4 34.8Q29 32.6 25 34Z', creamSh),
    shape('M19.4 24H24.6V37Q24.6 39.6 22 39.6Q19.4 39.6 19.4 37Z', ivory, 1.9), P('M22.4 24H23.8V38H22.4Z', creamSh), L('M19.4 32.6L24.6 30.4M19.4 36.4L24.6 34.2', ink, 1.4),
    shape('M19.8 9V6.6Q16.4 7 16.2 4.4Q16.4 1.8 19.4 2.2Q21.2 2.6 22 4Q22.8 2.6 24.6 2.2Q27.6 1.8 27.8 4.4Q27.6 7 24.2 6.6V9Z', ivory, 1.8),
    G([shape('M15.4 8.6H28.6Q31.6 18 40.4 27.4L36.6 31L33.4 28L29.6 32.4L25.8 28.6L22 32.8L18.2 28.6L14.4 32.4L10.6 28L7.4 31L3.6 27.4Q12.4 18 15.4 8.6Z', sacking), P('M25.4 9.6H27.8Q31 18.6 39 27.4L36.6 29.6L33.4 26.4L30.6 29.8Q30.4 19 25.4 9.6Z', sackingDk),
    P('M20.6 14Q27.8 20 27 27.4L25.6 27L22 31L18.4 27L16 28.6Q14 21 20.6 14Z', warm), flame(21.4, 28.4, .6), shape('M9.8 19.6L15 18L16.4 23.4L10.6 25Z', patch, 1.5)].join(''), 'translate(0 1.4) scale(1 .84)'),
  ].join(''),

  'cave-lamp': [
    gem(14.6, 24, -16, 3.8, 18), gem(31, 24, 20, 3.5, 16), gem(9, 25, -38, 3, 12.6), gem(36, 25, 42, 2.8, 10),
    shape('M19.4 24V15.4H25V24Z', ivory, 1.8), P('M22.6 16.4H24V24H22.6Z', creamSh), G(P('M0 0C-6 0 -7 -6 -4 -10C-2 -13 -1 -15 1 -19C3 -14 7 -10 6 -5C5.6 -1.6 3 0 0 0Z', light, out(2.2)), 'translate(22 15.4) scale(.68)'),
    shape('M3 22Q12 24.4 22 24.4Q32 24.4 41 22L40 26.6L37.6 33L35.8 28.4L32.4 28.8L30.8 35L28.6 30Q26.4 31 26.4 35Q27.6 38.4 35 42H9Q16.4 38.4 17.6 35Q17.6 31 15.6 29.8L13.6 37L11.4 28.8L8.6 28L6.6 32.4L4.6 26.8Z', rock),
    P('M25 25.2Q33 25 39.6 23.2L38.8 26L37.6 29.8L36.4 27L31.6 27.6L30.8 31.6L29.4 28.6Q24.6 29.4 25.2 35Q26 38.6 31 41H21Q24 35 22.6 30Z', rockLow), L('M6 24.6Q13 26.4 21 26.4', rockTop, 1.7), L('M13 41Q22 36.6 31 41', ink, 1.3),
  ].join(''),
};

for (const id of Object.keys(art)) art[id] = G(art[id], id === 'cave-lamp' ? 'translate(2.7 2.4) scale(.88)' : 'translate(1.9 1.8) scale(.915)');
const labels = { 'turnip-lamp': 'Turnip lamp', 'cone-lamp': 'Cone lamp', 'shade-lamp': 'Shade lamp', 'cave-lamp': 'Cave lamp' };

function copy(src, dst, x, y, w, h, dx, dy) {
  for (let row = 0; row < h; row++) {
    const i = ((y + row) * src.w + x) * 4;
    dst.p.set(src.p.subarray(i, i + w * 4), ((dy + row) * dst.w + dx) * 4);
  }
}

function fill(q, x, y, w, h, colour) {
  const pixel = [...real(colour), 1];
  for (let v = y; v < y + h; v++) for (let u = x; u < x + w; u++) q.p.set(pixel, 4 * (v * q.w + u));
}

function over(page, q, x, y) {
  for (let v = 0; v < q.h; v++) for (let u = 0; u < q.w; u++) {
    const i = (v * q.w + u) * 4, o = ((y + v) * page.w + x + u) * 4, a = q.p[i + 3];
    for (let k = 0; k < 3; k++) page.p[o + k] = q.p[i + k] + page.p[o + k] * (1 - a);
  }
}

function pack() {
  const names = Object.keys(art), atlas = new Picture(columns * cell, Math.ceil(names.length / columns) * cell);
  const parts = names.map((id, i) => {
    const x = i % columns * cell, y = Math.floor(i / columns) * cell;
    copy(drawn(art[id], side * 4, side * 4, { scale: 4 }).smaller(0, 0, side, side, .25), atlas, 0, 0, side, side, x + pad, y + pad);
    return { name: id, x, y, width: cell, height: cell, hingeX: cell / 2, hingeY: cell / 2 };
  });
  return { png: atlas.bytes(), list: { name, pixelsPerUnit: cell, width: atlas.w, height: atlas.h, parts } };
}

/** Every icon of a sheet at our side. The first sheet of all fills its cells, the later ones leave 6 px of 56. */
function icons(path, margin = pad) {
  const atlas = Picture.open(path + '.png');
  return new Map(JSON.parse(readFileSync(path + '.json')).parts.map(p =>
    [p.name, atlas.smaller(p.x + margin, p.y + margin, side, side, side / (p.width - 2 * margin))]));
}

const small = q => q.smaller(0, 0, 32, 32, 32 / side);
function grey(q) {
  const g = new Picture(q.w, q.h);
  for (let i = 0; i < q.p.length; i += 4) {
    g.p.fill(.2126 * q.p[i] + .7152 * q.p[i + 1] + .0722 * q.p[i + 2], i, i + 3);
    g.p[i + 3] = q.p[i + 3];
  }
  return g;
}

const mask = q => { const s = small(q); return Uint8Array.from({ length: 1024 }, (_, i) => s.p[4 * i + 3] >= .5); };
function apart(m, n) {
  let any = 0, not = 0;
  for (let i = 0; i < m.length; i++) { any += m[i] | n[i]; not += m[i] ^ n[i]; }
  return not / any;
}

const wrong = [], need = (ok, words) => ok || wrong.push(words);
const atlas = pack(), check = process.argv[2] === '--check';
assert(process.argv.length === 2 || check, 'Use --check or no words');
if (!check) {
  writePng(sheet + '.png', atlas.png);
  writeFileSync(sheet + '.json', JSON.stringify(atlas.list, null, 1) + '\n');
}
assert.deepEqual(JSON.parse(readFileSync(sheet + '.json')), atlas.list, 'Rebuild the list');
assert(readPng(sheet + '.png').data.equals(atlas.png.data), 'Rebuild the sheet');
assert.deepEqual(Object.keys(labels), atlas.list.parts.map(p => p.name));

const cuts = icons(sheet), older = new Map();
for (const [path, margin] of [['../sandbox/look/step-1/icons', 0], ['art/first-world/icons-painted'], ['art/first-world/bag-icons-2'], ['art/first-world/house-icons'], ['art/first-world/bag-icons-3'], ['art/first-world/bag-icons-4'], ['art/first-world/bag-icons-5'], ['art/first-world/bag-icons-6']])
  for (const [id, q] of icons(join(base, path), margin)) older.set(id, q); // The later drawing of a thing counts.
for (const p of JSON.parse(readFileSync(join(base, 'art/first-world/step-2-ui.json'))).parts) assert(!cuts.has(p.name), 'Already drawn: ' + p.name);

for (const [id, q] of cuts) {
  assert(!older.has(id), 'Already drawn: ' + id);
  assert(q.p.some((v, i) => i % 4 === 3 && v === 1), 'Empty: ' + id);
  for (let i = 0; i < side; i++) for (const j of [0, side - 1])
    need(!q.p[(j * side + i) * 4 + 3] && !q.p[(i * side + j) * 4 + 3], 'Clips: ' + id);
}

// Outlines at 32 px: each new one against all the others, new and old.
const masks = [...cuts].map(([id, q]) => [id, mask(q)]), known = [...older].map(([id, q]) => [id, mask(q)]);
const pairs = [];
masks.forEach(([a, m], i) => {
  for (const [b, n] of masks.slice(0, i)) pairs.push([apart(m, n), a, b, true]);
  for (const [b, n] of known) pairs.push([apart(m, n), a, b, false]);
});
pairs.sort((a, b) => a[0] - b[0]);
const say = ([d, a, b]) => `${a} and ${b} ${(d * 100).toFixed(1)}%`;
console.log('Closest outlines at 32 px, new:', pairs.filter(p => p[3]).slice(0, 3).map(say).join(' · '));
console.log('Against the', known.length, 'older icons:', pairs.filter(p => !p[3]).slice(0, 5).map(say).join(' · '));
// The older sheets have pairs as near as 13%: those share a rough round or square, and differ inside it.
for (const p of pairs) need(p[0] >= (p[3] ? .25 : .2), 'Too alike at 32 px: ' + say(p));

let nearest = Infinity, which = '';
const targets = Object.entries(dangers).map(([k, rgb]) => [k, lab(...rgb)]);
for (const [id, big] of cuts) for (const q of [big, small(big)]) {
  const on = new Picture(q.w, q.h);
  fill(on, 0, 0, q.w, q.h, deep); over(on, q, 0, 0);
  const { data } = on.bytes();
  for (let i = 0; i < data.length; i += 4) {
    const c = lab(...[0, 1, 2].map(k => toLinear(data[i + k] / 255)));
    for (const [k, t] of targets) {
      const d = 100 * Math.hypot(c[0] - t[0], c[1] - t[1], c[2] - t[2]);
      if (d < nearest) { nearest = d; which = id + ' to ' + k; }
    }
  }
}
console.log('Nearest to a danger, in the bag:', nearest.toFixed(2), which);
need(nearest >= 8, 'Too near a danger');

// The bag's places of 56 px, the plain lamp and the House's first: in colour, in grey, and both at 32 px.
const step = 116, page = new Picture(840, 360), text = [[22, 14, 'The lamps of the lands, in the bag', 22, '#dfd9c6']], boxes = [];
fill(page, 0, 0, page.w, page.h, deep);
[['lamp', older.get('lamp'), 'Lamp'], ['house-lamp', older.get('house-lamp'), 'House lamp'], ...[...cuts].map(([id, q]) => [id, q, labels[id]])].forEach(([id, q, label], i) => {
  assert(q, 'No icon: ' + id);
  const x = 122 + i * step, y = 96;
  text.push([x + 28, y - 26, label, 14, '#dae2dc', true]);
  [q, grey(q), small(q), grey(small(q))].forEach((pic, r) => {
    const top = y + r * 62;
    fill(page, x, top, 56, 56, '#304651'); fill(page, x + 1, top + 1, 54, 54, '#1a2733');
    over(page, pic, x + 28 - pic.w / 2, top + 28 - pic.h / 2);
    boxes.push([x, top]);
  });
});
['44 px', 'Grey', '32 px', '32 px, grey'].forEach((t, r) => text.push([22, 96 + r * 62 + 18, t, 14, '#b6d5d6']));
const expected = page.bytes();
if (!check) {
  const plain = picture + '.plain.png';
  writePng(plain, expected);
  try { write(plain, picture, text); } finally { unlinkSync(plain); }
  writePng(picture, readPng(picture));
}
const png = readPng(picture);
assert.deepEqual([png.width, png.height], [page.w, page.h]);
for (const [x, y] of boxes) for (let row = 0; row < 56; row++) {
  const i = ((y + row) * page.w + x) * 4;
  assert(png.data.subarray(i, i + 224).equals(expected.data.subarray(i, i + 224)), 'Rebuild the picture');
}
console.log(cuts.size, 'icons,', boxes.length, 'samples match the picture');
// Last, so that a new drawing can be looked at before it passes.
assert(!wrong.length, [...new Set(wrong)].join('\n'));
