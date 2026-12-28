// node docs/design-system/tools/bag-icons-2.mjs [--check]
// A separate sheet. Read the first set for comparison only.
import assert from 'node:assert/strict';
import { readFileSync, unlinkSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { E, G, L, P, drawn, out, real } from './drawn.mjs';
import { Picture, lab } from './painted.mjs';
import { dangers } from './painted-light.mjs';
import { readPng, toLinear, writePng } from './sheet.mjs';
import { deep, paints } from './step-2-ui-check.mjs';
import { write } from '../../sandbox/look/words.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..');
const sheet = name => join(base, 'art/first-world', name);
const name = 'bag-icons-2', cell = 56, side = 44, pad = (cell - side) / 2, columns = 7;

// Same materials, ink and stroke weights as audition-icons.mjs.
const ink = '#0b111b', brass = '#b5995b', brassDk = '#7c653a', brassLt = '#d8cb98';
const wood = '#a37e55', woodDk = '#6c4f35', woodLt = '#c4a277';
const iron = '#3c4b57', ironDk = '#232e38', steel = '#93abb4', steelDk = '#576d77';
const mint = '#4c8882', mintDk = '#2e5c5b', frost = '#b6d5d6';
const snow = '#c9d5dc', snowSh = '#8fa4b3', ivory = '#dfd9c6', creamSh = '#8a959c';
const jelly = '#9bbb80', jellyDk = '#598763';
const shape = (d, c, w = 2) => P(d, c, out(w));
const rim = (d, c, w) => L(d, ink, w + 3.2) + L(d, c, w);

// One chestnut, bare or tied to a Conker. The pale scar sits at the foot.
const nut = [
  shape('M22 4Q24 9 31 11C39 15 42 26 36 34C31 41 11 41 6 32C1 24 6 15 14 11Q20 8 22 4Z', '#985f39'),
  P('M27 11Q32 13 34 15C42 25 36 35 29 36L10 34Q31 29 27 11Z', woodDk),
  shape('M7 32Q20 24 37 31Q35 39 21 39Q11 39 7 32Z', woodLt, 1.6),
  L('M12 21Q13 17 18 15', brassLt, 2.3),
  L('M20 9L17 6M23 8L26 5', wood, 1.7),
].join('');

// Cell-local coordinates, including the six pixels around the art.
const tint = { x: 17, y: 26, width: 22, height: 13 };
const paint = number => paints.find(p => p.number === number).colour;

const art = {
  'paint-pot': [
    rim('M7 19C7 0 37 0 37 19', steel, 2.3),
    shape('M16 4Q22 2 28 4L27 8Q22 7 17 8Z', wood, 1.6),
    shape('M7 16H37L36 36Q22 41 8 36Z', steelDk),
    P('M8 17H13L14 36L9 35Z', steel),
    shape('M5 14Q22 11 39 14V18H5Z', steel, 1.8),
    L('M9 15L19 14.5', snow, 1.6),
    shape('M7 35Q22 37 37 35V39Q22 42 7 39Z', steel, 1.8),
    P('M9 18H35V35H9Z', ink),
    // The solid swatch is filled after reducing the drawing, before the game filters it.
  ].join(''),

  brush: [
    shape('M5 33C8 30 15 29 16 24L14 20L19 15L30 26L25 31L21 29C16 30 15 38 11 40C6 42 2 37 5 33Z', wood),
    P('M6 38Q11 38 14 33Q18 26 23 26L25 30Q20 26 16 34Q11 42 6 38Z', woodDk),
    E(9, 35, 1.65, 1.65, ink),
    shape('M16 15L28 3L41 16L29 28Z', brassLt),
    P('M23 21L35 11L40 16L29 27Z', wood),
    shape('M23 8L28 3L41 16L36 21L33 18L34 15Q30 17 29 13Q28 10 26 12Z', mint, 1.5),
    L('M20 15L24 11M27 22L31 18', woodDk, 1.4),
    shape('M13 19L18 13L31 26L25 31Z', steel, 1.8),
    P('M20 25L25 21L30 26L25 30Z', steelDk),
    L('M17 18L22 23', snow, 1.5),
  ].join(''),

  'paint-roller': [
    rim('M30 10L36 8L39 18L22 25L23 30', steel, 2.4),
    shape('M4 13Q4 10 7 9L29 3Q34 3 35 13L33 16L10 22Q5 22 4 13Z', mint),
    P('M10 17L33 11L34 14L32 15L10 21Z', mintDk),
    E(8, 15.5, 3.9, 6.3, frost, out(1.8)),
    E(8, 16, 1.5, 2.5, iron),
    L('M13 11L24 8', frost, 1.7),
    shape('M18 28L26 26L29 38Q26 42 21 40Z', wood),
    P('M23 28L25 28L28 38L25 39Z', woodDk),
    L('M20 31L26 29.5', brassLt, 2),
  ].join(''),

  scraper: [
    shape('M20 27L26 21L39 33Q42 36 38 39Q35 42 32 39Z', wood),
    P('M22 27L24 25L38 38Q36 41 33 38Z', woodDk),
    E(35, 35, 1.6, 1.6, brassLt),
    shape('M18 3L30 18L23 25L18 28L3 18Z', steel),
    P('M5 18L11 12L26 21L19 27Z', steelDk),
    L('M6 18L18 6', snow, 2),
    shape('M17 27L27 17L31 21L21 31Z', brass, 1.8),
    L('M22 26L27 21', brassLt, 1.5),
  ].join(''),

  'thigh-bone': [
    shape('M5 28C6 24 10 23 14 24Q20 21 23 13C19 3 32 0 33 9C42 7 44 21 32 20Q23 24 20 31C22 41 10 44 10 35Q2 35 5 28Z', ivory),
    P('M6 32Q11 33 13 29Q11 38 17 36L19 31Q20 37 16 39Q11 40 11 34Q7 34 6 32Z', creamSh),
    P('M18 29Q21 21 30 17Q38 18 39 12Q42 19 32 19Q25 22 18 29Z', creamSh),
    L('M33 9L31 12M10 35L12 32', ink, 1.6),
  ].join(''),

  'camel-spit': [
    shape('M4 38Q11 32 10 16L6 8Q12 6 15 11C20 4 27 6 27 13L32 17Q35 20 30 23L32 26Q24 30 20 24Q23 35 15 40Z', woodLt),
    P('M6 37Q14 31 14 17L10 11L14 13Q16 13 17 19L19 28Q21 35 14 39Z', wood),
    P('M20 18Q25 15 30 17L32 20L28 23L31 26Q22 29 20 24Z', brassLt),
    L('M30 22Q26 23 25 21M16 13L19 14', ink, 1.8),
    E(20, 15, 1.8, 2.2, ink),
    E(29, 18.5, 1.3, 1.1, ink),
    shape('M33 22Q37 16 40 18C43 22 40 27 33 22Z', frost, 1.6),
    E(38, 29, 2.2, 2.2, mint, out(1.5)),
  ].join(''),

  'cold-nose': [
    shape('M6 23Q3 14 7 5Q13 6 17 13Q22 11 27 13Q31 6 37 5Q41 14 38 23L41 28L37 29L38 33Q30 34 25 39H19Q14 34 6 33L7 29L3 28Z', snow),
    P('M8 10L14 16L8 21ZM36 10L30 16L36 21Z', steelDk),
    P('M6 27L12 29L10 26Q15 31 22 31Q29 31 34 26L32 29L38 27L35 32Q29 33 25 38H19Q15 33 9 32Z', snowSh),
    E(14, 23, 1.8, 2.4, ink), E(30, 23, 1.8, 2.4, ink),
    E(22, 31, 9, 6.2, ivory),
    shape('M15 29C15 24 29 24 29 29Q28 33 22 35Q16 33 15 29Z', ink, 1.3),
    L('M18 28L21 27.5', steel, 1.6),
  ].join(''),

  conker: [
    rim('M24 20C31 2 3 -2 6 16C8 25 18 11 9 6', brassLt, 2.4),
    G(nut, 'translate(14 13) scale(.71)'),
    shape('M19 19L26 15L30 20L22 25Z', brass, 1.8),
    L('M21 20L26 17', brassLt, 1.6),
    shape('M18 26Q22 34 39 28L40 32Q24 39 17 30Z', brass, 1.7),
    E(28, 32, 1.65, 1.65, ink),
  ].join(''),

  'long-sting': [
    rim('M12 31C10 20 38 26 37 13C36 2 15 3 8 14', brass, 4),
    L('M17 6L19 10M26 4L26 8M35 9L32 12M36 17L32 16M28 24L27 19M19 26L17 22', ironDk, 2.7),
    shape('M14 12Q6 17 11 24Q0 20 5 11L11 8Z', ivory, 1.8),
    P('M5 14L10 11L7 16L9 22Z', creamSh),
    shape('M4 36L13 26L19 31L10 41Z', wood),
    L('M8 34L12 37M11 31L15 34', woodDk, 2),
    shape('M12 26L15 23L21 29L18 32Z', brassLt, 1.7),
  ].join(''),

  'pond-on-a-stick': [
    rim('M7 37L25 19', wood, 5.4),
    L('M7 36L17 26', woodLt, 1.6),
    L('M9 30L14 35M12 27L17 32', woodDk, 2.2),
    shape('M14 23C9 19 14 12 19 13C21 5 36 6 36 13C42 14 43 23 38 25L38 30C37 34 32 34 32 29L32 25Q27 29 22 25C20 31 15 30 14 23Z', jelly),
    P('M15 22Q18 25 22 21Q32 25 39 17Q41 21 37 24V30Q35 34 33 30L33 23Q28 28 21 23Q18 30 15 22Z', jellyDk),
    L('M18 17L21 16', ivory, 2.1),
    shape('M15 6Q22 4 26 11Q19 13 15 6ZM26 11Q27 4 33 3Q33 10 26 11Z', mint, 1.6),
  ].join(''),

  'stay-there': [
    shape('M8 21L17 19L21 24L15 29L13 38L5 40L8 29L4 26Z', wood),
    P('M14 25L19 24L14 29L12 37L8 38L11 29Z', woodDk),
    E(11, 27, 1.9, 1.9, brassLt),
    rim('M16 29Q24 32 24 24', brass, 1.7),
    shape('M8 18L25 10L33 22L15 27Z', iron),
    P('M10 18L22 13L24 16L12 21Z', steelDk),
    shape('M12 15L16 13L23 25L18 27Z', brass, 1.7),
    shape('M18 11L26 5L37 23L27 26Z', brass),
    P('M24 19L31 15L35 22L28 25Z', brassDk),
    shape('M25 6C28 2 38 2 38 10C43 12 42 21 38 22C37 28 33 28 32 23L32 18Q26 19 27 13Q22 11 25 6Z', jelly, 1.8),
    P('M28 15Q36 16 37 9Q43 16 37 21Q35 30 33 22V17Z', jellyDk),
    E(30, 8, 2.2, 1.7, ivory),
  ].join(''),

  // A fan of ten separate, round drops, with Wick's warm edge on the Bag sample.
  'ten-drops': [
    L('M5 36Q6 29 10 23M8 36L31 13M11 39L17 37', mintDk, 2),
    ...[[6,18,3.5], [14,8,4], [25,6,3.2], [36,10,4.2], [38,22,3.5],
      [34,34,4.2], [23,37,3.4], [26,21,5.5], [15,22,3.5], [14,32,4]].map(([x,y,r]) =>
      E(x, y, r, r, brass, out(1.7)) + E(x - .4, y - .5, r - 1.45, r - 1.45, ivory)),
  ].join(''),

  'little-uncle': [
    shape('M5 32C9 29 4 14 22 14C40 14 35 29 39 32Q46 41 30 39Q20 42 13 39Q-2 41 5 32Z', jelly),
    P('M5 34Q10 38 14 35Q28 39 33 22Q34 32 39 34Q43 39 30 38Q20 41 13 38Q2 40 5 34Z', jellyDk),
    E(16, 23, 1.9, 2.7, ink), E(28, 23, 1.9, 2.7, ink),
    P('M22 28C16 22 14 34 10 28Q10 37 22 32Q34 37 34 28C30 34 28 22 22 28Z', ink),
    G([
      shape('M11 16Q10 4 21 4Q33 4 32 16Z', iron),
      P('M21 5Q28 6 26 14H31Q31 5 21 5Z', ironDk),
      L('M12 13H31', brass, 2.5),
      shape('M7 14Q22 16 36 14Q35 20 22 19Q8 19 7 14Z', iron, 1.7),
    ].join(''), 'rotate(-8 22 17)'),
  ].join(''),

  chestnut: nut,
};

function fill(q, x, y, w, h, colour) {
  const pixel = [...real(colour), 1];
  for (let v = y; v < y + h; v++) for (let u = x; u < x + w; u++) q.p.set(pixel, 4 * (v * q.w + u));
}

function copy(src, dst, x, y, w, h, dx, dy) {
  for (let row = 0; row < h; row++) {
    const i = ((y + row) * src.w + x) * 4;
    dst.p.set(src.p.subarray(i, i + w * 4), ((dy + row) * dst.w + dx) * 4);
  }
}

function pack() {
  const atlas = new Picture(columns * cell, 2 * cell);
  const parts = Object.entries(art).map(([key, svg], index) => {
    const x = index % columns * cell, y = Math.floor(index / columns) * cell;
    const part = { name: key, x, y, width: cell, height: cell, hingeX: cell / 2, hingeY: cell / 2 };
    const q = drawn(svg, side * 4, side * 4, { scale: 4 }).smaller(0, 0, side, side, .25);
    copy(q, atlas, 0, 0, side, side, x + pad, y + pad);
    if (key === 'paint-pot') {
      part.tint = tint;
      fill(atlas, x + tint.x, y + tint.y, tint.width, tint.height, paint(8));
    }
    return part;
  });
  return { png: atlas.bytes(), list: { name, pixelsPerUnit: cell, width: atlas.w, height: atlas.h, parts } };
}

function read(key) {
  const atlas = Picture.open(sheet(key) + '.png');
  const list = JSON.parse(readFileSync(sheet(key) + '.json'));
  const parts = new Map(list.parts.map(part => [part.name, part]));
  function cut(id) {
    const part = parts.get(id), q = new Picture(side, side);
    assert(part, 'Missing ' + id);
    copy(atlas, q, part.x + pad, part.y + pad, side, side, 0, 0);
    return q;
  }
  return { list, parts, cut };
}

function samples(q) {
  const small = q.smaller(0, 0, 32, 32, 32 / side);
  const bg = real(deep);
  return [q, small, small].map((src, index) => {
    const dst = new Picture(src.w, src.h);
    for (let i = 0; i < src.p.length; i += 4) {
      for (let k = 0; k < 3; k++) dst.p[i + k] = src.p[i + k] + bg[k] * (1 - src.p[i + 3]);
      if (index === 2) {
        const grey = .2126 * dst.p[i] + .7152 * dst.p[i + 1] + .0722 * dst.p[i + 2];
        dst.p.fill(grey, i, i + 3);
      }
      dst.p[i + 3] = 1;
    }
    return dst;
  });
}

const land = ['thigh-bone', 'camel-spit', 'cold-nose', 'conker', 'long-sting'];
function checkShapes(cut) {
  const masks = [];
  let closest = 1, pair;
  for (const id of land) {
    const small = cut(id).smaller(0, 0, 32, 32, 32 / side);
    const mask = Uint8Array.from({ length: 32 * 32 }, (_, i) => small.p[4 * i + 3] >= .5);
    for (const [other, previous] of masks) {
      let union = 0, changes = 0;
      for (let i = 0; i < mask.length; i++) {
        union += mask[i] | previous[i];
        changes += mask[i] ^ previous[i];
      }
      if (changes / union < closest) { closest = changes / union; pair = [other, id]; }
    }
    masks.push([id, mask]);
  }
  console.log('Closest 32 px land silhouettes:', ...pair, (closest * 100).toFixed(1) + '% of union differs');
  assert(closest >= .25, 'Too similar at 32 px');
}

function checkColours(rows) {
  const targets = Object.entries(dangers).map(([key, rgb]) => [key, lab(...rgb)]);
  let nearest = Infinity, which;
  for (const [key, pictures] of rows) for (const q of pictures) {
    const { data } = q.bytes();
    for (let i = 0; i < data.length; i += 4) {
      const [l, a, b] = lab(...[0, 1, 2].map(k => toLinear(data[i + k] / 255)));
      for (const [danger, t] of targets) {
        const d = 100 * Math.hypot(l - t[0], a - t[1], b - t[2]);
        if (d < nearest) { nearest = d; which = key + ' vs ' + danger; }
      }
    }
  }
  console.log('Nearest warning on', deep, nearest.toFixed(2), which);
  assert(nearest >= 8, 'Too close to a warning');
}

function tinted(set, colour) {
  const pot = set.cut('paint-pot');
  const { x, y, width, height } = set.parts.get('paint-pot').tint;
  fill(pot, x - pad, y - pad, width, height, colour);
  return pot;
}

function check(set, original, expected) {
  assert.deepEqual(set.list, expected.list);
  const png = readPng(sheet(name) + '.png');
  assert.deepEqual([png.width, png.height, set.parts.size], [392, 112, 14]);
  assert(png.data.equals(expected.png.data), 'Rebuild bag-icons-2.png');
  const ui = read('step-2-ui');
  for (const key of set.parts.keys()) {
    assert(!original.parts.has(key) && !ui.parts.has(key), 'Already drawn: ' + key);
    const q = set.cut(key);
    assert(q.p.some((v, i) => i % 4 === 3 && v === 1), 'Empty: ' + key);
    for (let i = 0; i < side; i++) for (const j of [0, side - 1]) {
      assert(!q.p[(j * side + i) * 4 + 3] && !q.p[(i * side + j) * 4 + 3], 'Clips: ' + key);
    }
  }
  assert.equal(paints.length, 15);
  assert(set.cut('paint-pot').bytes().data.equals(tinted(set, paint(8)).bytes().data));
  checkShapes(set.cut);
  checkColours([
    ...Array.from(set.parts.keys(), key => [key, samples(set.cut(key))]),
    ...paints.map(p => [p.name, samples(tinted(set, p.colour))]),
  ]);
  console.log('14 cells, 15 pot colours, no repeated cuts');
}

// Read both sheets from disk. Keep all three samples at their exact pixel sizes.
function proof(set, original, onlyCheck) {
  const page = new Picture(1116, 492), text = [], boxes = [];
  function place(pic, x, y) {
    copy(pic, page, 0, 0, pic.w, pic.h, x, y);
    boxes.push([x, y, pic.w, pic.h]);
  }
  const warm = '#dfd9c6', quiet = '#97b2be', line = '#304651', title = '#dae2dc';
  fill(page, 0, 0, page.w, page.h, deep);
  const groups = [
    ['Paint & materials', ['paint-pot', 'brush', 'paint-roller', 'scraper', 'chestnut'],
      ['Pot of paint', 'Paintbrush', 'Paint roller', 'Scraper', 'Chestnut'], 'bell-pick', 'Bell pick'],
    ['Land weapons', land, ['Thigh Bone', 'Camel Spit', 'Cold Nose', 'Conker', 'Long Sting'], 'icicle', 'Icicle'],
    ['Great-Uncle Gulp', ['pond-on-a-stick', 'stay-there', 'ten-drops', 'little-uncle'],
      ['Pond on a Stick', 'Stay There', 'Ten Drops', 'Little Uncle'], 'walking-kettle', 'Walking Kettle'],
  ];
  text.push([22, 14, 'Bag icons', 22, warm], [140, 21, '14 new drawings', 14, quiet]);
  const centres = [172, 234, 296];
  function row(x, y, label, q) {
    text.push([x, y - 11, label, 16, title]);
    samples(q).forEach((pic, j) => {
      place(pic, x + centres[j] - pic.w / 2, y - pic.h / 2);
    });
  }
  groups.forEach(([heading, keys, labels, ref, refLabel], col) => {
    const x = 22 + col * 368;
    text.push([x, 62, heading, 16, '#b6d5d6']);
    ['44 px', '32 px', '32 px grey'].forEach((label, j) => text.push([x + centres[j], 64, label, 13, quiet, true]));
    fill(page, x + 3, 94, 323, 1, line);
    keys.forEach((key, i) => row(x, 125 + i * 56, labels[i], set.cut(key)));
    row(x, 451, refLabel, original.cut(ref));
  });
  fill(page, 761, 319, 323, 1, line);
  text.push([758, 332, 'Paints', 15, quiet], [758, 351, '32 px', 13, quiet]);
  paints.forEach(({ colour }, j) => {
    const pic = samples(tinted(set, colour))[1];
    place(pic, 828 + j % 8 * 32, 324 + Math.floor(j / 8) * 32);
  });
  fill(page, 25, 394, 1059, 1, line);
  text.push([22, 400, 'From the first sheet', 14, quiet]);
  const out = join(base, 'pictures/bag-icons-2-compare.png'), plain = out + '.plain.png';
  const expected = page.bytes();
  if (!onlyCheck) {
    writePng(plain, expected);
    try { write(plain, out, text); } finally { unlinkSync(plain); }
    writePng(out, readPng(out));
  }
  // Catch stale samples and lettering that crosses into an icon. No font dependency for --check.
  const png = readPng(out);
  assert.deepEqual([png.width, png.height], [page.w, page.h]);
  for (const [x, y, w, h] of boxes) for (let row = 0; row < h; row++) {
    const i = ((y + row) * page.w + x) * 4, end = i + w * 4;
    assert(png.data.subarray(i, end).equals(expected.data.subarray(i, end)), 'Check comparison at ' + [x, y]);
  }
  console.log(boxes.length, 'samples match the comparison PNG');
}

const onlyCheck = process.argv[2] === '--check';
assert(process.argv.length === 2 || onlyCheck, 'Use --check or no arguments');
const expected = pack();
if (!onlyCheck) {
  writePng(sheet(name) + '.png', expected.png);
  writeFileSync(sheet(name) + '.json', JSON.stringify(expected.list, null, 1) + '\n');
}
const current = read(name), original = read('icons-painted');
check(current, original, expected);
proof(current, original, onlyCheck);
