// The sixth sheet of bag icons, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/bag-icons-6.mjs [--check]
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

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), name = 'bag-icons-6';
const sheet = join(base, 'art/first-world', name), picture = join(base, 'pictures', name + '.png');
const cell = 56, side = 44, pad = (cell - side) / 2, columns = 8;

const ink = '#0b111b', brass = '#b5995b', brassLt = '#d8cb98';
const brassDk = '#7c653a', jelly = '#9bbb80', jellyDk = '#598763';
const wood = '#a37e55', woodDk = '#6c4f35', woodLt = '#c4a277';
const steel = '#93abb4', steelDk = '#576d77', slate = '#4c6b80', slateDk = '#34495a';
const snow = '#c9d5dc', snowSh = '#8fa4b3', ivory = '#dfd9c6', creamSh = '#8a959c', paper = '#dcd5be', paperSh = '#a9a693';
const leather = '#6f5644', leatherDk = '#46362c', leatherLt = '#957a62', green = '#5b7a6b', greenDk = '#3d5550', light = '#f3ecc8';
const shape = (d, c, w = 2) => P(d, c, out(w));
const rim = (d, c, w) => L(d, ink, w + 3.2) + L(d, c, w);

// The lands' own colours, from painted-side-lands.md.
const snowTop = '#e6eff5', snowFill = '#cad9e4', snowLow = '#90adc4', frozen = '#556573', frozenTop = '#7d909e', frozenLow = '#374450';
const ice = '#578cad', iceTop = '#d4ebf4', iceLow = '#36627f', sand = '#c4ab72', sandTop = '#e6dba9', sandLow = '#947c4f';
const rock = '#80664a', rockTop = '#a38968', rockLow = '#57442f', cut = '#947b5c', cutTop = '#b89f7d', cutLow = '#66523b';
const leaf = '#87b07b', leafDk = '#4a7854', salt = '#6e8f7c', saltDk = '#486357', teal = '#4b7f80', tealDk = '#2e5558';

/** One of the thumbs' skates: a wooden sole on a blade that curls up in front, with its strap. */
const skate = (x, y, turn, k) => G([
  L('M-14 9H8Q16.4 8.6 16 2.6Q15 -.8 12 1.4', ink, 6), L('M-9 3V9M5 3V9', ink, 5.6), L('M-9 3V9M5 3V9', steelDk, 2.2), L('M-14 9H8Q16.4 8.6 16 2.6Q15 -.8 12 1.4', steel, 2.6),
  shape('M-14 -1.4H8Q11.4 -.6 11 3.4H-14Z', wood, 1.9), P('M-13 1.4H10V2.6H-13Z', woodDk),
  L('M-8.6 -1Q-8.4 -9.4 -2.4 -9.4Q3.8 -9.4 4 -1', ink, 6.2), L('M-8.6 -1Q-8.4 -9.4 -2.4 -9.4Q3.8 -9.4 4 -1', leatherLt, 3), shape('M-5 -11.8H.4V-7H-5Z', brass, 1.6),
].join(''), `translate(${x} ${y}) rotate(${turn}) scale(${k})`);

const art = {
  // Cut off below, so there is an end to hold it by.
  cactus: G([
    shape('M12 40V15.4Q12 7 22 7Q32 7 32 15.4V40Z', leaf), P('M26 8Q31 10 31 15.4V39H26.6Q28.6 20 26 8Z', leafDk), L('M16.6 13V37.6M21.6 11V37.6M26.4 13V37.6', leafDk, 1.7),
    L('M12 15L7.4 12.4M12 22.4L7 21.4M12 30L7.4 30.4M32 17L36.6 14.4M32 25L37 24.4M32 33L36.6 33.6', ink, 2.2),
    shape('M11 37H33V42H11Z', '#c4cf9d', 1.9), L('M15.6 39.6H28.4', leafDk, 1.2),
    [-62, -22, 22, 62].map(t => G(shape('M0 0Q-3.4 -3.4 0 -7.6Q3.4 -3.4 0 0Z', '#dfd7c0', 1.6), `translate(22 8.6) rotate(${t})`)).join(''), E(22, 7.4, 1.6, 1.4, brass),
  ].join(''), 'rotate(14 22 24) translate(2.6 1.8) scale(.88)'),

  // Thick leaves in a low fan, with the salt on their tips.
  saltwort: [
    ...[[-74, 15, 0], [74, 15, 0], [-50, 19, 1], [50, 19, 1], [-26, 22, 0], [26, 22, 0], [0, 24, 1]].map(([t, long, lit]) => G([
      shape(`M-2.4 0Q-6 ${-long * .6} -3.4 ${-long + 2}Q0 ${-long - 3} 3.4 ${-long + 2}Q6 ${-long * .6} 2.4 0Z`, lit ? '#8dab93' : salt, 1.9), P(`M1 -2Q3.4 ${-long * .6} 1.6 ${-long + 1.6}Q3.4 ${-long + 2} 3 ${-long * .5}Q3 -4 1.8 -1Z`, saltDk),
      E(-1.4, -long + 1, 1.5, 1.5, ivory), E(1.6, -long + 4, 1.1, 1.1, ivory), E(-1.8, -long * .56, 1.2, 1.2, ivory),
    ].join(''), `translate(22 34) rotate(${t})`)),
    shape('M12 33.4Q22 29.4 32 33.4L29.4 38.6H14.6Z', saltDk, 1.9),
  ].join(''),

  // Seven Coats had seven: a hood of fur, and one hem below the other.
  'one-more-coat': [
    shape('M13 24Q11 32 8.6 38.4L15 41.4L22 39.8L29 41.4L35.4 38.4Q33 32 31 24Z', '#8d7a5e'), P('M29.4 28Q32 34 33.8 37.8L29 40L24 38.8Z', '#5f503c'),
    shape('M13 21Q11.6 28 9.8 32.8L16 35.8L22 34L28 35.8L34.2 32.8Q32.4 28 31 21Z', slate, 1.8), P('M29.4 24Q31 29 32.6 32.2L28 34.2L24 33Z', slateDk),
    ...[1, -1].map(m => G(shape('M6 -1L16.6 6.6L13.4 12.6L5 9Z', m > 0 ? tealDk : teal, 1.8) + shape('M14.6 3.6L20 7L15.8 15L10.8 11.8Z', '#b19a78', 1.7), `translate(22 18) scale(${m} 1)`)),
    shape('M14 17Q12.8 22.6 11.4 27L16.4 29.6L22 27.8L27.6 29.6L32.6 27Q31.2 22.6 30 17Z', teal, 1.8), P('M28.6 19Q30 24 31 26.4L27.6 28L24 26.8Z', tealDk), E(22, 24, 1.6, 1.6, brassLt),
    shape(Array.from({ length: 26 }, (_, i) => { const a = i * Math.PI / 13, r = i % 2 ? 8 : 10.6; return `${i ? 'L' : 'M'}${(22 + r * Math.cos(a)).toFixed(1)} ${(12 + r * Math.sin(a)).toFixed(1)}`; }).join('') + 'Z', '#b19a78', 1.8),
    E(22, 12.4, 5.2, 5.6, ink), L('M15.6 7.6L17.4 9.6M28.4 7.6L26.6 9.6M14.6 14.4L16.4 14.2M29.4 14.4L27.6 14.2', '#7b684f', 1.5),
  ].join(''),

  // A scarf to hold it in with. One small cloud got out.
  'hold-your-breath': [
    shape('M23 24L34.4 20.4L38.6 36.4L35.6 39.4L34 36.8L31.4 40.6L29.6 37.8L26.4 41Z', '#7e9fb8'), P('M25 31.6L36 28.2L36.8 31.4L25.6 34.8Z', slateDk),
    shape('M4 17.6Q5 10.4 19 10.4Q33 10.4 34.4 17.6Q36 27 19.4 28Q3 27 4 17.6Z', '#a9c0cf'), P('M5.4 21Q8 27 19.4 26.6Q32 26 33.2 20Q30 23 19.4 23.2Q8 23 5.4 21Z', slate), E(19.2, 15.4, 9.8, 2.8, ink),
    L('M9 20.4L8.6 25M14 22L13.8 27M24.8 22L25 27M30 20.4L30.4 25', slateDk, 1.7),
    shape('M16.6 22L26 19.6L28.4 27.6L19.6 30Z', '#7e9fb8', 1.8), E(36.6, 7.6, 3.4, 3, snowTop, out(1.7)), E(31.6, 5, 2, 1.8, snowTop, out(1.6)),
  ].join(''),

  // Two, small enough for thumbs.
  'thumb-skates': [skate(24.6, 14.6, -9, .87), skate(19.6, 31.4, -9, .88)].join(''),

  // Sand in it already.
  'bucket-and-spade': [
    rim('M8.6 19Q10 4.4 20.4 4.4Q31 4.4 32 19', steel, 1.8),
    rim('M27 19L35.4 6.4', wood, 2.2), rim('M32.2 4.4L38.8 8.6', wood, 2.2),
    shape('M9 19Q14 12.4 21 14.4Q28 12 32 19Z', sandTop, 1.8),
    shape('M6 18.6H34.6L31 40.6H9.6Z', teal), P('M27 19.6H33.4L30 39.6H22Q26.4 31 27 19.6Z', tealDk), shape('M4.6 17.4H36V22H4.6Z', '#6ba0a0', 1.8),
    P('M13 28L17 25.4L18.6 28.6L21.4 25.4L23.4 28.6L26.6 27L25.6 34.4H14.4Z', brassLt),
  ].join(''),

  // On a strip of what Nobody was wound in. Three small pictures, one of them found.
  'shopping-list': G([
    shape('M12 5H33V33Q33 40 27 40H9Q13.4 38.6 13 33Z', paper), P('M29.4 6H32V33Q32 38.8 27 38.8H13.6Q29 37.6 29.4 30Z', paperSh), shape('M9.4 2.6H35.6V7.6H9.4Z', ivory, 1.8), shape('M13 33.4H27.4Q27 40 21 40H9Q13.4 38.6 13 33.4Z', ivory, 1.7),
    P('M17 11.4L20 9.8L23 11.4V15.4H17Z', slateDk), E(20, 21, 2.9, 2.5, leafDk), P('M20 25.4L23.2 30.4H16.8Z', leather), L('M25.4 13L26.8 14.6L29.6 10.6', ink, 1.7), L('M25.6 21H29M25.6 28.6H29', ink, 1.6),
  ].join(''), 'rotate(-9 22 22)'),

  // Of the Kind Shade's wing, with a cord for the chin.
  'parasol-hat': [
    L('M11.4 26Q13 40.4 22 40.4Q31 40.4 32.6 26', ink, 5), L('M11.4 26Q13 40.4 22 40.4Q31 40.4 32.6 26', leatherLt, 1.9), E(22, 40, 2, 2, brass, out(1.6)),
    shape('M22 5.4Q38 8.6 41 26Q36.4 23.4 33 27Q28 23.4 22 27Q16 23.4 11 27Q7.6 23.4 3 26Q6 8.6 22 5.4Z', ivory), P('M22 5.4Q10.6 11 11 26.2Q7.6 23 3.6 25Q7 9.6 22 5.4ZM22 5.4Q33.4 11 33 26.2Q28 22.8 22 26.2Z', teal), P('M33 12Q38 17 40.2 24.8Q36.4 23 33.2 25.8Q33.6 18 33 12Z', creamSh),
    L('M22 6Q10.6 11 11 26M22 6V26M22 6Q33.4 11 33 26', ink, 1.4), rim('M22 5V3.4', brass, 2), ...[[3.4, 26.8], [11, 28], [22, 28], [33, 28], [40.6, 26.8]].map(([x, y]) => E(x, y, 1.6, 1.6, brass, out(1.5))),
  ].join(''),

  // The front half. The jaw hangs on a nail.
  'wooden-head': [
    rim('M33 10Q38 7.6 37 13.4', wood, 2.6),
    shape('M27.4 7.4Q34.6 8.6 34.4 17Q33.6 24 37 30L41 36V41H21.6Q22.6 34 20.4 27.6L20 21.6L10 23.6Q3.6 24.4 3 18.4Q3 12.4 10 12.4L19 10.6Q22.6 6.6 27.4 7.4Z', wood), P('M29.4 9Q33.4 11 33 17Q32.4 24.6 35.8 30.6L39.8 36.4V39.6H31Q30.6 22 29.4 9Z', woodDk),
    shape('M8.4 25L17.6 23.4L20.6 28Q17.4 33.6 11.4 32.4Q7 30.6 8.4 25Z', woodLt, 1.8), E(19.4, 25.6, 1.3, 1.3, ink), L('M25.4 21Q27.4 29 27 37', woodDk, 1.6),
    E(23, 14.4, 3.6, 3.4, ivory, out(1.6)), E(22, 15.8, 1.6, 1.4, ink), P('M19 14.6Q19.4 10.4 23 10.4Q26.8 10.6 27 14.6Z', leather), L('M18.6 14.8H27.2M19 15L16.8 16.6', ink, 1.5),
    E(6.6, 16.2, 1.2, 1.4, ink), L('M4 20.6Q9 21.6 16.4 19M4 20.6L5.6 18.6', ink, 1.4), L('M22.4 37H39.8', ink, 4.6), L('M22.4 37H39.8', brass, 1.9),
    shape('M21.4 8.4L20 4L23.4 5.2L25 1.8L27.4 4.8L30.4 3.6L29.8 8.6Z', '#7b684f', 1.7),
  ].join(''),

  // Blocks: a piece of the ground itself, as Stone, Silt and Meadow soil are.
  snow: [
    shape('M4 39.6Q3 31 7.4 24Q5.6 14.6 12.4 12Q15.4 5.4 21.4 8Q27.6 9.6 26 17Q28.6 22 26.4 28Q32 28.6 33 33Q39.4 34 41.4 39.6Z', snowFill),
    P('M5.2 36.6Q13 38.4 18 32Q23 31.4 24 25Q25.4 21 24.4 18.6Q27.2 22.4 24.8 29.2Q31 29.6 32 34Q37 34.8 39.8 38.6H5Z', snowLow),
    L('M9.8 21Q9.8 15.6 14.4 14.8Q16.4 10.6 20.6 11', snowTop, 2.6), E(14, 23.4, 1.4, 1.4, snowTop), E(20, 19, 1.4, 1.4, snowTop), E(17, 29, 1.3, 1.3, snowTop),
    E(35.6, 21, 4.6, 4.4, snowFill, out(1.9)), P('M39.2 19.8Q39.2 24.4 35.2 24.4Q32.6 24.2 32 22Q36.8 23.4 39.2 19.8Z', snowLow),
  ].join(''),

  'frozen-soil': [
    shape('M9 14H35L36 23L31 29.4L32 35L24 41.4L20 36.4L13.4 37.4L12.4 29.6L8.4 24Z', frozen), P('M34 15L34.6 22.6L29.6 29L30.4 34.2L24 39.4L21 35Q30 30 27 15Z', frozenLow),
    shape('M2.6 14.4L10 7.6L20 9L31 6.6L41.4 14L40.6 23.6L37.4 17.8L34.6 20L31.6 26L28 18L24 21.6L20.4 17.6L16.6 25.4L13 18L10 19.4L7.6 29L5.4 18.6Z', snowFill, 1.9), P('M39.8 14.4L39.6 19L37.4 15.6L34 18L31.6 22.4L28.4 15.8L24 19L20.2 15.2L16.6 21.6L13.4 15.8L9 17.6L7.6 23.4L6.4 16.4L4.6 14.6L10 13L31 12.4Z', snowLow),
    L('M20 25L22.6 29.6L20 33.4M22.6 29.6L27.4 31', ink, 1.6), L('M12.6 23.6L15.6 27.4', frozenTop, 1.8),
  ].join(''),

  // Clear, hard and straight, and a chip of it. The gleam is the one that marks it underfoot.
  ice: G([[12, 2.6, 1], [2, 22.6, .52]].map(([x, y, k]) => G([
      shape('M0 8L8 0H28V21L20 30H0Z', ice, 2 / k), P('M20 8L28 0V21L20 30Z', iceLow), P('M0 8L8 0H28L20 8Z', '#a5cfdf'),
      L('M.6 8H20V29.2M20 8L27.4 .8', ink, 1.5 / k), P('M3 23.6L14 10.4H18L3 28ZM7 10.4H10.4L3 19.4V15.2Z', iceTop),
    ].join(''), `translate(${x} ${y}) scale(${k})`)).join(''), 'rotate(6 22 22) translate(2.6 1.6) scale(.92)'),

  // The dune with its sharp crest. It runs away at the foot.
  sand: [
    shape('M2.6 37.6Q12 34.6 17 24Q21 14 30 9.4Q29 20 33 28Q36 34.6 41.4 37.6Q22 41 2.6 37.6Z', sand), P('M30 9.4Q29 20 33 28Q36 34.6 41 37.2Q32 39 25 39Q30.4 31 27 23Q26 15 30 9.4Z', sandLow),
    L('M10 34.4Q17 34.6 21.4 29.4M17 26.6Q21.6 26.4 23.4 21.6', sandTop, 1.9), L('M5 37Q14 38.6 24 38.4', sandLow, 1.5), E(35.4, 15.4, 1.7, 1.6, sandTop, out(1.5)), E(39, 21.4, 1.4, 1.3, sandTop, out(1.4)),
  ].join(''),

  // As the wind left it: the soft courses are worn away, the hard ones stand out.
  sandstone: [
    shape('M3 12L9 8.6L12.4 4.4L23 3L27 6L35.6 7.4L37.6 14L33 16.6L34.6 21L38.6 23.4L37.4 29L41.6 32.6L40.4 41H11L8.6 36L15 32L13.4 27.4L18.4 24L16.6 19L8 18.4Z', rock),
    P('M12.6 6L22.6 4.4L26 7L34.4 8.4L35 10.4L10 11.4ZM17.4 19.4L32.6 17.4L33.4 20.4L18.8 23ZM15 28L37 24.4L36.2 28.4L16 31.4Z', rockTop),
    P('M36.4 13.2L31.6 15.6L16 17.8L8.8 17.2L6 14.4ZM18.6 24.8L36.8 23.4L37.2 24L15.4 27.4ZM39.6 35L39 39.6H11.8L10 36.4Q28 38 39.6 35Z', rockLow),
    L('M4.4 12.6L20 13L36.6 11.6M16.4 32L40 31.4', ink, 1.6), L('M24.6 13L23 17.4M29.6 24.6L31.4 30M22 33.4L24.4 38', ink, 1.4),
  ].join(''),

  // Two dressed stones. The upper one has the old border.
  'cut-sandstone': [
    shape('M7 25H41V40H7Z', cut), P('M8 26H40V28.4H8Z', cutTop), P('M8 36.6H40V39H8Z', cutLow), L('M24 25V40', ink, 1.8),
    G([shape('M3 6H30V21.6H3Z', cut), P('M4 7H29V9.4H4Z', cutTop), P('M4 18.4H29V20.6H4Z', cutLow), L('M7.6 16.4V11.8H13V15.4H10.6M16 16.4V11.8H21.4V15.4H19M24.4 16.4V11.8', ink, 1.4)].join(''), 'rotate(-4 17 14) translate(.6 1.6)'),
  ].join(''),
};

// Drawn up to the rim. This leaves them the clear pixel every icon has.
const wide = new Set([ 'one-more-coat', 'thumb-skates', 'shopping-list', 'parasol-hat', 'wooden-head']);
for (const id of Object.keys(art)) art[id] = G(art[id], wide.has(id) ? 'translate(2.6 2.7) scale(.88)' : 'translate(1.3 1.3) scale(.94)');
// The back walls are the swatches of the build strip, not drawn again: a framed square means a wall, a loose piece a Block.
const walls = { 'stone-wall': 'wall-stone', 'timber-wall': 'wall-timber', 'brick-wall': 'wall-brick', 'glass-wall': 'wall-glass' };

const labels = {
  cactus: 'Cactus', saltwort: 'Saltwort', 'one-more-coat': 'One More Coat', 'hold-your-breath': 'Hold Your Breath', 'thumb-skates': 'Thumb Skates', 'bucket-and-spade': 'Bucket, Spade',
  'shopping-list': 'Shopping List', 'parasol-hat': 'Parasol Hat', 'wooden-head': 'Wooden Head', snow: 'Snow', 'frozen-soil': 'Frozen soil', ice: 'Ice', sand: 'Sand', sandstone: 'Raw sandstone',
  'cut-sandstone': 'Cut sandstone', 'stone-wall': 'Stone wall', 'timber-wall': 'Timber wall', 'brick-wall': 'Brick wall', 'glass-wall': 'Glass wall',
};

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
  const names = [...Object.keys(art), ...Object.keys(walls)], strip = join(base, 'art/first-world/step-2-ui'), swatches = Picture.open(strip + '.png');
  const swatch = new Map(JSON.parse(readFileSync(strip + '.json')).parts.map(p => [p.name, p]));
  const wall = p => swatches.smaller(p.x, p.y, side, side, side / p.width);
  const atlas = new Picture(columns * cell, Math.ceil(names.length / columns) * cell);
  const parts = names.map((id, i) => {
    const x = i % columns * cell, y = Math.floor(i / columns) * cell;
    copy(art[id] ? drawn(art[id], side * 4, side * 4, { scale: 4 }).smaller(0, 0, side, side, .25) : wall(swatch.get(walls[id])), atlas, 0, 0, side, side, x + pad, y + pad);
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
for (const [path, margin] of [['../sandbox/look/step-1/icons', 0], ['art/first-world/icons-painted'], ['art/first-world/bag-icons-2'], ['art/first-world/house-icons'], ['art/first-world/bag-icons-3'], ['art/first-world/bag-icons-4'], ['art/first-world/bag-icons-5']])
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
const pairs = [], isWall = id => id in walls;
masks.forEach(([a, m], i) => {
  for (const [b, n] of masks.slice(0, i)) if (!isWall(a) || !isWall(b)) pairs.push([apart(m, n), a, b, true]);
  for (const [b, n] of known) pairs.push([apart(m, n), a, b, false]);
});
pairs.sort((a, b) => a[0] - b[0]);
const inside = q => { const on = new Picture(32, 32); fill(on, 0, 0, 32, 32, '#1a2733'); over(on, grey(small(q)), 0, 0); return on.bytes().data.filter((_, i) => i % 4 === 0); };
// How much two pictures differ in grey, on the mean: 1 is black against white.
const greys = (a, b) => { const m = inside(cuts.get(a)), n = inside(cuts.get(b) ?? older.get(b)); return m.reduce((t, v, k) => t + Math.abs(v - n[k]), 0) / 255 / m.length; };
const say = ([d, a, b]) => `${a} and ${b} ${(d * 100).toFixed(1)}%`;
console.log('Closest outlines at 32 px, new:', pairs.filter(p => p[3]).slice(0, 3).map(say).join(' · '));
console.log('Against the', known.length, 'older icons:', pairs.filter(p => !p[3] && !isWall(p[1])).slice(0, 5).map(say).join(' · '));
// The older sheets have pairs as near as 13%: those share a rough round or square, and differ inside it.
// A wall is a square and stays one. If something is near its outline, the picture must differ, in grey.
for (const p of pairs) need(p[0] >= (p[3] ? .25 : .2) || isWall(p[1]) && greys(p[1], p[2]) >= .1, 'Too alike at 32 px: ' + say(p));

const panes = Object.keys(walls).flatMap((a, i, all) => all.slice(0, i).map(b => [greys(a, b), a, b])).sort((a, b) => a[0] - b[0]);
const squares = pairs.filter(p => isWall(p[1]) && p[0] < .2).map(([, a, b]) => [greys(a, b), a, b]).sort((a, b) => a[0] - b[0]);
console.log('Walls in grey, each other:', say(panes[0]), squares.length ? '· what is as square: ' + say(squares[0]) : '');
need(panes[0][0] >= .1, 'Too alike in the frame: ' + say(panes[0]));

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

// The bag's places of 56 px, eight in a row: in colour, in grey, and both at 32 px.
const step = 116, page = new Picture(1060, 928), text = [[22, 14, 'Bag icons', 22, '#dfd9c6'], [140, 21, 'Sixth sheet, 15 new drawings and the four back walls', 14, '#97b2be']], boxes = [];
fill(page, 0, 0, page.w, page.h, deep);
[...cuts].forEach(([id, q], i) => {
  const x = 122 + i % columns * step, y = 86 + Math.floor(i / columns) * 288;
  text.push([x + 28, y - 26, labels[id], 14, '#dae2dc', true]);
  [q, grey(q), small(q), grey(small(q))].forEach((pic, r) => {
    const top = y + r * 62;
    fill(page, x, top, 56, 56, '#304651'); fill(page, x + 1, top + 1, 54, 54, '#1a2733');
    over(page, pic, x + 28 - pic.w / 2, top + 28 - pic.h / 2);
    boxes.push([x, top]);
  });
});
for (const y of [86, 374, 662]) ['44 px', 'Grey', '32 px', '32 px, grey'].forEach((t, r) => text.push([22, y + r * 62 + 18, t, 14, '#b6d5d6']));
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
