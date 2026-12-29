// The fifth sheet of bag icons, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/bag-icons-5.mjs [--check]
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

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), name = 'bag-icons-5';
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

/** The Lamplighters' badge, the same on all three pieces: a flame on brass. */
const badge = (x, y, r) => E(x, y, r, r, brassLt, out(1.6)) + G(P('M0 -5.4Q4.4 -.6 3.4 2.2Q2.4 4.6 0 4.6Q-2.4 4.6 -3.4 2.2Q-4 0 -1.4 -1.8Q-.2 -3 0 -5.4Z', ink), `translate(${x} ${y}) scale(${r / 6.4})`);
/** A dandelion's seed, hanging from its hairs. */
const seed = (x, y, turn, k) => G([
  L('M0 13V0' + [-78, -52, -26, 0, 26, 52, 78].map(a => `M0 0L${(10.4 * Math.sin(a * Math.PI / 180)).toFixed(1)} ${(-10.4 * Math.cos(a * Math.PI / 180)).toFixed(1)}`).join(''), ink, 4.6),
  L('M0 13V0' + [-78, -52, -26, 0, 26, 52, 78].map(a => `M0 0L${(10.4 * Math.sin(a * Math.PI / 180)).toFixed(1)} ${(-10.4 * Math.cos(a * Math.PI / 180)).toFixed(1)}`).join(''), light, 1.7),
  shape('M0 11Q3 14 2.2 18L0 21.4L-2.2 18Q-3 14 0 11Z', wood, 1.7),
].join(''), `translate(${x} ${y}) rotate(${turn}) scale(${k})`);
/** A finger of the Mole's glove, its nail full of earth. */
const finger = (x, y, turn, long) => G([
  shape(`M-4 4V${-long}Q-4 ${-long - 4} 0 ${-long - 4}Q4 ${-long - 4} 4 ${-long}V4Z`, slateDk, 1.9),
  shape(`M-3.6 ${-long + 1}Q-4 ${-long - 6} 1 ${-long - 11}Q4.6 ${-long - 5} 3.6 ${-long + 1}Q0 ${-long + 3} -3.6 ${-long + 1}Z`, ivory, 1.7),
  P(`M-3.6 ${-long + 1}Q-3.8 ${-long - 1.6} -3 ${-long - 3}Q0 ${-long - .6} 3.6 ${-long - 2.6}L3.6 ${-long + 1}Q0 ${-long + 3} -3.6 ${-long + 1}ZM-.8 ${-long - 8.4}L1 ${-long - 10.4}L2.4 ${-long - 7.4}Z`, woodDk),
].join(''), `translate(${x} ${y}) rotate(${turn})`);

/** The Hill Ram's horn, seen from the side as on the Ram itself: x, y, thickness. */
const horn = Array.from({ length: 51 }, (_, i) => {
  const t = i / 50, a = -.9 - t * 7.4, r = 10.6 * (1 - t) ** .8 + 1.4;
  return [16 + r * Math.cos(a), 24.4 + r * Math.sin(a), 4.1 * (1 - t) ** .7 + .6];
});

const art = {
  // Bent to fit a brow: it lies across the mask, and its ends come down at the temples.
  'lamplighter-cage': [
    shape('M2.6 31Q3 14.6 16 11.6L22 6L28 11.6Q41 14.6 41.4 31L35.4 35.6Q34.6 25 26.4 23L22 27L17.6 23Q9.4 25 8.6 35.6Z', steel),
    P('M28 12.8Q39.6 16 40.2 30.6L36 33.8Q34.6 23.6 26 21.6L22 25.2L17.4 21.4Q9.6 23 8 32.6L8 34L8.8 34Q10 24.4 17.6 22.8L22 26.8L26.6 22.8Q34 24.6 35.8 34L40.2 30.6Q39.6 16 28 12.8Z', steelDk),
    E(7.4, 27.6, 1.3, 1.3, ink), E(36.6, 27.6, 1.3, 1.3, ink), E(11.4, 19.4, 1.3, 1.3, ink), E(32.6, 19.4, 1.3, 1.3, ink), badge(22, 16.4, 6),
  ].join(''),

  // One sleeve is still up at the lamp.
  'lamplighter-coat': [
    shape('M14 9L9 11.4Q4.4 19 2.4 29.6L8.4 31.4Q10.4 25 12.6 21L12.4 26L7 40.4L17 41.6L18.6 37.4L20 41.8L30.6 40.4L26 26L26.2 20.6Q35 18.4 41.6 10.4L37.4 4.4Q32 9.4 25.6 9Z', slate),
    P('M26 10Q32.6 10.4 37.2 6L40 10.2Q33.4 17.4 25 19.4L24.8 26.2L29 39.4L21 40.6L19.4 36V20Z', slateDk), P('M3.8 28.6L7.6 29.8L8.8 26.2L4.6 25ZM40 10.2L37.2 6L34.2 8.2L37 12.8Z', brass), P('M9.6 36.6L17.6 37.6L16.4 40.4L8.4 39.4ZM28 36.6L19.8 37.6L20.8 40.6L29 39.4Z', brass),
    shape('M13 8Q19 4.6 25.4 8L25.8 13.4L19.2 18.4L12.8 13.4Z', slateDk, 1.8), P('M15.8 8.6Q19 7.4 22.6 8.6L19.2 14.8Z', ink), L('M19.2 18.4L18.8 37', ink, 1.6),
    badge(23.4, 22.6, 4.2), E(15.8, 23, 1.3, 1.3, brassLt), E(15.4, 29, 1.3, 1.3, brassLt),
  ].join(''),

  // A pair that stands ready by the door.
  'lamplighter-boots': [[21, 1], [23, -1]].map(([x, m]) => G([
    shape('M-14.4 6H-2.4L-3.4 23Q-3 30 -2.4 36.4H-20Q-20.6 28.6 -13.4 26.6Z', slate), P('M-6 11H-3.8L-4.8 23Q-4.4 30 -3.8 35.2H-18.6Q-7.4 33 -6 11Z', slateDk),
    shape('M-20 36Q-21 28.8 -15.6 27.2Q-11.8 30 -12 36Z', brass, 1.7), shape('M-20.6 35.6H-1.4V40.4H-20.6Z', leather, 1.8), shape('M-16 4H-1V10H-16Z', brass, 1.8), badge(-8.4, 17, 4.2),
  ].join(''), `translate(${x} .8) scale(${m * .96} .97)`)).join(''),

  // Torn from the Crowcoat. Leave two pixels of cloth between patches at 32 px.
  'patch-cloth': [
    shape('M5 7L17 9.4L27 4.4L39.4 8L37.6 19L41 30L35 27.4L34.4 37L28.4 31L24.6 41.4L19.4 32.6L12.6 37L13 28L4 29L8.4 18.4Z', '#75655a'),
    P('M38 9.6L36.2 19L38.8 27.4L33.4 25L33 33.4L28 28.4L24.6 37.6L20 30.4L31 23Z', '#51453f'),
    shape('M10 13L20 11.8L21.2 21.8L11.2 23Z', paper, 1.8),
    shape('M25.9 22.6L31.6 16.2L37.4 22L31.6 28.6Z', slateDk, 1.8),
    L('M15.6 20L16.2 25.4M26.6 17L30.6 20.4', ivory, 2),
  ].join(''),

  // Hung over a nail, so soft that it falls in folds; the pale lines are its shine.
  velvet: [
    shape('M22.4 6.4Q29 5.4 31.6 10.4Q33.6 19 40.4 29.4Q38 33.4 33.6 32Q31.4 35.4 27.4 33Q24.6 27 23.6 20Q22.6 32 19 41Q15 42.4 12.6 39.4Q8.4 40.4 6 36.6Q2.8 36.4 3 33Q11.4 22 14.4 11.4Q16.6 6 22.4 6.4Z', '#566473'),
    P('M23.4 13Q27.4 22 33 30.8Q31.4 33.4 28 32Q25.4 26 24.4 18ZM21.8 13.4Q18.4 28 13 38.4Q15.4 40.6 18.2 39.8Q21.6 31 22.4 20ZM18.4 12Q13.4 25 6.4 35.4Q4.6 35 4.2 33.4Q12.6 22 15.6 12Z', '#323c48'),
    L('M18.6 14.4Q15.4 26 9.4 36.8M26.4 11Q30 21 36.4 30', snowSh, 1.7),
    L('M15.8 9.4Q22 13.4 30.6 9.4', ink, 1.6), E(22.8, 6.4, 3.2, 3.2, brass, out(1.8)),
  ].join(''),

  // They come off the Dandelion Owlet's face one by one.
  'dandelion-down': [seed(27, 14.4, 16, 1.06), seed(11, 19, -24, .72), seed(33.6, 35.2, 38, .5)].join(''),

  // Two, with nothing on them: whoever wears them makes no sound.
  'felt-soles': [[13.4, 22.6, -9, 1], [30.8, 21.4, 9, -1]].map(([x, y, t, m]) => G([
    shape('M-1 -18Q7.6 -18 7.4 -8Q7 -3 5 1.6Q4.6 5 6 9.6Q6.4 18 -.4 18Q-6.4 18 -6.4 10Q-5.4 4 -7 -1.6Q-10 -17 -1 -18Z', '#8d9a8c'),
    P('M2.4 -16.8Q6.6 -15 6.2 -8Q5.8 -3.4 3.8 1.4Q3.4 5 4.8 9.8Q5 16.8 -.4 16.8Q3 9 .6 2Q4.6 -8 2.4 -16.8Z', '#63716a'),
    L('M-1.6 -14.4Q-5.6 -13 -5.4 -8M-5 -4.6L-4 -1M-3.6 2.4L-3.6 5.4M-4 8.8Q-4.4 13.6 -1.8 14.8M3.4 -11.6L3.6 -8M3 -4.4L1.8 -1M1.6 3L2.2 6.4', ivory, 1.5),
  ].join(''), `translate(${x} ${y}) rotate(${t}) scale(${m} 1)`)).join(''),

  // The Snipper's handle, and a cord that somebody tied twice.
  'second-knot': [
    E(12, 11.4, 7, 7, 'none', `stroke="${ink}" stroke-width="7.4"`), E(12, 11.4, 7, 7, 'none', `stroke="${steel}" stroke-width="3.8"`),
    rim('M16 16.4Q24 21 32 23Q40.6 26 39 33.6Q36.6 40.4 29.4 38.4Q22.6 35 26.4 28', light, 3.2), rim('M26.4 28Q29 23.4 33.4 19.6Q36 16.4 35 11.4', light, 3.2),
    rim('M26.6 32.6Q22 33.6 19.4 38.4', light, 3.2),
    // 4.7 drawing units along the cord become three pixels in the small bag.
    G(shape('M-5.6 -2.4Q-5.4 -6 -1.6 -5.4Q4.6 -4 5.6 2.4Q5.4 6 1.6 5.4Q-4.6 4 -5.6 -2.4Z', light, 1.9) + P('M-2 3Q3 5.4 4.6 2.6Q4 0 2.6 -1.6Q2.6 2 -2 3Z', paperSh) + L('M-3.5 2.8Q.8 1.6 2.4 -4.4', ink, 2.3), 'translate(24.7 20.7) rotate(-10)'),
  ].join(''),

  // A coil of it, its end already looking for something to light.
  'spare-fuse': [
    rim('M35 26Q41 20 35.6 14.6Q32 11 34 7.4', brassLt, 2.6),
    ...[34.4, 29.6, 24.8].map(y => E(20.6, y, 15.4, 6, 'none', `stroke="${ink}" stroke-width="7"`) + E(20.6, y, 15.4, 6, 'none', `stroke="${brass}" stroke-width="3.6"`)),
    L('M8.4 36.4L11.4 40M14.4 38.6L17 41.6M21 39L23 41.8M27.4 38L29.4 40.6M8 31.6L11 35M15 33.8L17.4 37M22 34.2L24 37.2M28.4 32.8L30.6 35.8M8 26.6L11 30.2M15 29L17.4 32.2M22 29.4L24 32.4M28.4 28L30.6 31', brassDk, 1.4),
    L('M34 5.6V2.6M29.6 7.4L27.2 5.4M38.4 7.4L40.8 5.4', ink, 4.6), L('M34 5.6V2.6M29.6 7.4L27.2 5.4M38.4 7.4L40.8 5.4', light, 1.7),
  ].join(''),

  // Out of a Gulp, and some of it came along: soles of jelly.
  'bouncing-boots': G([
    shape('M9 4H23.6L23 17.4Q34.6 18.6 36 27H8Q10 15 9 4Z', leather), P('M19 9H22.4L22 18.6Q32.8 19.8 34.4 25.8H10Q23 23 19 9Z', leatherDk), shape('M7.6 3H25V8.6H7.6Z', leatherLt, 1.8),
    L('M16.6 13.4L22.4 14.4M16.4 17.4L22.6 18.6', brassLt, 1.7),
    shape('M5.4 26Q21 28.4 37.6 26Q40.4 30 37.4 33.6Q33 32.6 30 35.4Q26.6 37.6 23.4 35Q19.6 33 16 35.6Q12 37.6 9.4 34.4Q3.4 32 5.4 26Z', '#83ac78'), P('M7 31.4Q21 33 38 29.4Q38.4 31.4 36.8 32.4Q32.6 31.4 29.4 34.2Q26.8 36.2 24 34Q19.6 31.6 15.4 34.4Q12.6 36 10.2 33.4Q7.4 32.6 7 31.4Z', jellyDk), L('M8.4 28.8Q20 30.4 34 28.6', '#c4d9ab', 1.6),
    rim('M10.4 41Q15 44 19.6 41M25 41Q29.6 44 34 41', ivory, 1.5),
  ].join(''), 'rotate(-13 22 22) translate(1.6 .4) scale(.93)'),

  // A helmet of the Hill Ram's stone, with the horn on.
  'hard-head': [
    shape('M12 27Q9 5 25 3.4Q38.6 4.4 40 17.4L42.4 21.4L33 23L31.4 28L37.6 38.6L28.6 41L22 32Z', '#8f9a99'), P('M27 4.8Q37.4 6.6 38.6 18L40 20.4L31.8 21.8L30 28L35.4 37.6L29.2 39.4L24.6 32Q32 20 27 4.8Z', '#626d70'),
    P('M31.4 15.4L39.4 13.8L40 17.2L32 18.8Z', ink), L('M31 5.4L29.4 9.4L32.6 11.8', ink, 1.7), P('M18 7.4Q22 4.4 27 4.8Q25 8.4 19 10Z', '#7b9357'),
    horn.map(([x, y, w]) => E(x, y, w + 1.8, w + 1.8, ink)).join(''), horn.map(([x, y, w]) => E(x, y, w, w, wood)).join(''),
    [3, 8, 13, 18, 23, 28, 33].map(i => {
      const [x, y, w] = horn[i], [u, v] = horn[i + 2], s = Math.hypot(u - x, v - y), a = (v - y) / s * w, b = (u - x) / s * w;
      return L(`M${x + a} ${y - b}L${u - a * .8} ${v + b * .8}`, woodDk, 1.7);
    }).join(''),
  ].join(''),

  // A mask to tie on, and it has the mouth that the Turnip lantern lacks.
  'turnip-grin': [
    rim('M7 19Q3 21 4.4 26Q2.4 29 4 33M37 19Q41 21 39.6 26Q41.6 29 40 33', slate, 2),
    shape('M21 11Q16 9 14.4 2.6Q20 3 22 7Q24.6 2 30.6 3.4Q28.6 9.4 23.4 11Z', '#7ea06c', 1.8),
    shape('M22 10Q38.6 10 38 21.4Q37 32.6 24.6 36.4L22 42L19.4 36.4Q7 32.6 6 21.4Q5.4 10 22 10Z', ivory), P('M7.2 20Q7.4 11.4 22 11.4Q36.6 11.4 36.8 20Q30 16.4 22 17.4Q14 16.4 7.2 20Z', '#8b7788'), P('M36.8 21.6Q35.4 31.8 23.8 35.4L22 39V36Q32 30 33.4 19.4L36.8 20.4Z', creamSh),
    E(15.4, 21, 2.7, 3.1, ink), E(27.8, 21.4, 2, 2.3, ink), P('M9.8 24.4Q15 28.4 22 28.4Q29 28.4 34.2 24.4Q32 33.6 22 34Q12 33.6 9.8 24.4Z', ink), P('M15.6 27.4H19.4V30.6H16ZM24.8 27.8H28.4L28 30.8H24.8Z', ivory),
  ].join(''),

  'dirty-fingernails': [
    finger(12.4, 24.4, -22, 5), finger(18.8, 21.6, -7, 7.4), finger(25.6, 21.6, 8, 7), finger(31.4, 25, 26, 4), finger(14, 33.6, -72, 2.6),
    shape('M10 24Q22 18.6 33.6 24Q33.6 31 29 36H15.4Q10 31 10 24Z', slateDk), P('M27.4 23Q31.6 23.6 32.4 24.8Q32 31 28.4 34.8H20Q29.4 32 27.4 23Z', '#232f3c'), L('M16.4 26.4V29M22 25.4V28.4M27.4 26.2V28.8', steelDk, 1.7),
    shape('M14 34.4H30.4V40.8H14Z', leather, 1.8), E(26.4, 37.6, 1.4, 1.4, brassLt), E(38.6, 35, 1.9, 1.7, woodDk, out(1.5)), E(39, 41, 1.3, 1.1, woodDk, out(1.4)),
  ].join(''),

  // Goggles with an owl's look, and its down round the glasses.
  'round-eyes': [
    L('M4.6 20Q1.8 12 6.6 6.6M39.4 20Q42.2 12 37.4 6.6', ink, 6.6), L('M4.6 20Q1.8 12 6.6 6.6M39.4 20Q42.2 12 37.4 6.6', leatherLt, 3.2),
    ...[12.4, 31.6].map(x => shape(Array.from({ length: 30 }, (_, i) => {
      const a = i * Math.PI / 15, r = i % 2 ? 8.4 : 10.6 + i % 3 * .6;
      return `${i ? 'L' : 'M'}${(x + r * Math.cos(a)).toFixed(1)} ${(24 + r * Math.sin(a)).toFixed(1)}`;
    }).join('') + 'Z', light, 1.8)),
    ...[12.4, 31.6].map(x => E(x, 24, 7, 7, brass, out(1.6)) + E(x, 24, 4.7, 4.7, ink) + E(x - 1.5, 22.2, 1.4, 1.5, light)),
    shape('M19.6 27.6H24.4L22 34.4Z', wood, 1.7),
  ].join(''),

  // A tail of it, thick and pale at the end.
  fur: G([
    shape('M37 4.4Q41.6 6.4 40 10.6Q34.6 11 33.6 15.4L38.4 16L33.6 20.4L36.4 23.4L31.4 26L32.4 30.4L26.6 31.4L26 36.6L20.4 35.4L17 40L13 36.6L6.4 39.6L7.4 33.4L3 31L7.6 26.6L6 21.6L11.6 20.6L12.4 15L17.6 16L20.4 10.4L24 12.6Q29 4 37 4.4Z', '#b19a78'),
    P('M38 8.4Q31.6 9.6 31 16L34.4 17.2L30.6 20.2L32.6 23L28.4 25L28.8 28.6L24 29.2L23.4 33.6L18.6 32.6Q28 24 28.4 15Q31 8 38 8.4Z', '#7b684f'),
    P('M7.8 27.4L12.4 25.6L12.6 29L16.6 28.6L16 32.6L19 34.2L16.6 38L13 35L8.2 37.4L8.8 32.8L5 30.8Z', ivory),
    L('M27 12.6Q23 16 21.6 20.6M19 18.4Q16 20.6 15 24.6M24 21.6Q22.6 25.6 19.4 28', '#7b684f', 1.7),
  ].join(''), 'rotate(6 22 22)'),

  // The only thing in the bag that is still warm.
  'summer-gem': [
    G([
      shape('M15 9H29L36.6 18.6L22 38L7.4 18.6Z', '#d2b769'), P('M15 9H22L16 18.6H7.4Z', light), P('M22 9H29L36.6 18.6H28Z', '#b89a50'), P('M22 9L28 18.6H16Z', brassLt), P('M28 18.6H36.6L22 38Z', '#86692f'), P('M7.4 18.6H16L22 38Z', brassLt),
      L('M8.4 18.6H35.6M22 10L16 18.6L22 36L28 18.6Z', ink, 1.3), shape('M15 9H29L36.6 18.6L22 38L7.4 18.6Z', 'none'),
    ].join(''), 'rotate(-14 22 22) translate(3 3.4) scale(.86)'),
    rim('M5 9L7.6 11.4M20 2.8L20.4 5.4M37 7.4L34.8 10M41 24L38.6 23.6M35.4 37.4L33.4 35.2M4.4 28L6.8 27', light, 1.7),
  ].join(''),
};

// Drawn up to the rim. This leaves them the clear pixel every icon has.
const wide = new Set(['second-knot', 'spare-fuse', 'bouncing-boots', 'hard-head', 'turnip-grin', 'dirty-fingernails', 'round-eyes', 'dandelion-down', 'lamplighter-coat', 'lamplighter-boots', 'summer-gem', 'fur']);
for (const id of Object.keys(art)) art[id] = G(art[id], wide.has(id) ? 'translate(2.6 2.7) scale(.88)' : 'translate(1.3 1.3) scale(.94)');

const labels = {
  'lamplighter-cage': 'Brow plate', 'lamplighter-coat': 'Coat', 'lamplighter-boots': 'Boots', 'patch-cloth': 'Patch cloth', velvet: 'Velvet', 'dandelion-down': 'Dandelion down',
  'felt-soles': 'Felt Soles', 'second-knot': 'Second Knot', 'spare-fuse': 'Spare Fuse', 'bouncing-boots': 'Bouncing Boots', 'hard-head': 'Hard Head', 'turnip-grin': 'Turnip Grin',
  'dirty-fingernails': 'Dirty Fingernails', 'round-eyes': 'Round Eyes', fur: 'Fur', 'summer-gem': 'Summer gem',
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
assert.deepEqual(Object.keys(labels), Object.keys(art));

const cuts = icons(sheet), older = new Map();
for (const [path, margin] of [['../sandbox/look/step-1/icons', 0], ['art/first-world/icons-painted'], ['art/first-world/bag-icons-2'], ['art/first-world/house-icons'], ['art/first-world/bag-icons-3'], ['art/first-world/bag-icons-4']])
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

// The bag's places of 56 px, eight in a row: in colour, in grey, and both at 32 px.
const step = 116, page = new Picture(1060, 640), text = [[22, 14, 'Bag icons', 22, '#dfd9c6'], [140, 21, 'Fifth sheet, 16 new drawings', 14, '#97b2be']], boxes = [];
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
for (const y of [86, 374]) ['44 px', 'Grey', '32 px', '32 px, grey'].forEach((t, r) => text.push([22, y + r * 62 + 18, t, 14, '#b6d5d6']));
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
