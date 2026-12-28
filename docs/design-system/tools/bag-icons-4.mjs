// The fourth sheet of bag icons, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/bag-icons-4.mjs [--check]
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

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), name = 'bag-icons-4';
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

/** A daisy of the Meadow, r from its middle to a petal's middle. */
const daisy = (x, y, r) => [0, 72, 144, 216, 288].map(a => {
  const t = (a - 90) * Math.PI / 180;
  return E(x + r * Math.cos(t), y + r * Math.sin(t), r * .72, r * .72, ivory, out(1.4));
}).join('') + E(x, y, r * .8, r * .8, brass);
/** A paper moth of the Moth Lamp, wings open. */
const moth = (x, y, turn, k = 1) => G(shape('M0 -1Q-3 -7.4 -8 -5.6Q-9 -.6 -4.6 1Q-7 5.4 -3 6.4Q-.6 6 0 3.4Q.6 6 3 6.4Q7 5.4 4.6 1Q9 -.6 8 -5.6Q3 -7.4 0 -1Z', light, 1.8) + L('M0 -2.4V4.4', leather, 1.3), `translate(${x} ${y}) rotate(${turn}) scale(${k})`);
/** A mouse's head, looking out. */
const mouse = (x, y, turn, fur) => G([
  E(-5.4, -4.4, 4.2, 4.4, fur, out(1.8)), E(5.4, -4.4, 4.2, 4.4, fur, out(1.8)), E(-5.6, -4.2, 2.3, 2.5, '#c2a894'), E(5.6, -4.2, 2.3, 2.5, '#c2a894'),
  shape('M-5.8 -.6Q-5 -4.8 0 -4.8Q5 -4.8 5.8 -.6Q4.6 4 0 8.4Q-4.6 4 -5.8 -.6Z', fur, 1.8), P('M-2.8 4.4Q0 1.4 2.8 4.4L0 7.4Z', ivory),
  E(-2.8, .2, 1, 1.1, ink), E(2.8, .2, 1, 1.1, ink), E(0, 7, 1.5, 1.2, ink),
].join(''), `translate(${x} ${y}) rotate(${turn})`);
/** A root that turns inwards and grows thin: its middle line and how thick it is there. */
const spiral = Array.from({ length: 61 }, (_, i) => {
  const t = i / 60, a = 2.45 + t * 8.1, r = 15.8 * (1 - t) ** .8 + 2.2;
  return [23.8 + r * Math.cos(a), 21.2 + r * Math.sin(a), 5.2 * (1 - t) ** .75 + .7];
});
const beads = (c, more) => spiral.map(([x, y, w]) => E(x, y, w + more, w + more, c)).join('');
/** Where the curls of the moss wool lie: middle, size, turn. */
const fleece = [[15, 14.6, 7], [25.6, 10.6, 6.6, 40], [33, 18.6, 6.4, 100], [22.6, 20.6, 6.6, 20], [9.6, 24.6, 6.6, -40], [18, 31.6, 7.4, 10], [29.6, 29, 7, 60]].map(([x, y, r, t = 0]) => [x, y, r, t]);
/** A small bell that is asleep, hanging on its cord from the top. */
const sleeper = (x, y, turn, c, dark) => L(`M${x} 2.6V${y - 7}`, ink, 4) + L(`M${x} 3V${y - 7}`, paperSh, 1.4) + G([
  E(0, 8, 2.6, 2.6, dark, out(1.7)), E(0, -7.4, 2, 2, c, out(1.7)),
  shape('M-3 -6.4H3Q6.4 -4 6.2 2Q6.4 5 8 7.4H-8Q-6.4 5 -6.2 2Q-6.4 -4 -3 -6.4Z', c, 1.9), P('M2.4 -5.4Q5.4 -3 5.2 2Q5.4 4.6 6.4 6.4H1.4Q4 1 2.4 -5.4Z', dark),
  L('M-4.4 .4Q-3 2.2 -1.4 .4M1.4 .4Q3 2.2 4.4 .4', ink, 1.4),
].join(''), `translate(${x} ${y}) rotate(${turn})`);

const art = {
  // The flask of the Brewing Shelf (sandbox/look/step-3/potions.mjs), with its mark.
  'rest-potion': [
    shape('M17 13H27V17Q38 22 38 30.6Q38 41 26 41H18Q6 41 6 30.6Q6 22 17 17Z', snow),
    P('M8 27.4Q15 24.6 22 27Q29 29.4 36 26.6Q38 39.6 26 39.8H18Q6 39.6 8 27.4Z', '#7fa79c'), P('M29.6 28.2Q33 28 36 26.6Q38 39.6 26 39.8H20Q30 38 29.6 28.2Z', '#557d78'),
    L('M22 28.6V37.4M17.6 33H26.4', ink, 5.4), L('M22 28.6V37.4M17.6 33H26.4', light, 2.6),
    shape('M14.6 9.6H29.4V14H14.6Z', snowSh, 1.8), shape('M17.6 3H26.4L25.4 9.6H18.6Z', woodLt, 1.8),
  ].join(''),

  // The shade of the Moth Lamp, hung in the air, and its paper moths.
  'porch-light': [
    rim('M22 9V5.4Q22 2.6 25 3', brass, 1.6),
    E(22, 30.6, 6.2, 7.4, light, out(2)), E(22, 32.6, 2.8, 3.4, brassLt),
    shape('M16.4 8.6H27.6Q29.6 18 36 23.4L34.8 28L32 25.6L30 29L27 26L24.6 29.6L22 26.2L19.4 29.6L17 26L14 29L12 25.6L9.2 28L8 23.4Q14.4 18 16.4 8.6Z', '#a3936f'),
    P('M23.6 9.6H26.8Q28.6 18.6 34.6 23.6L25 23.4Q25.6 16 23.6 9.6Z', '#6f644c'), L('M18.6 10Q17.4 17.6 13 22.6M22 10V22.6', '#6f644c', 1.4), L('M9.4 23.4H34.6', ink, 1.5),
    moth(10.4, 35, -18, .95), moth(34.8, 13, 20, .85),
  ].join(''),

  // Three, looking out of the Button Thief's sack.
  'button-mice': [
    mouse(11.6, 17, -16, '#756c60'), mouse(32.4, 18.4, 16, '#756c60'), mouse(22, 11.6, 0, '#91867a'),
    shape('M10.4 24Q16 27 22.4 24.4Q29 27.4 34.6 23.4L32.8 28.4Q37.4 31.4 36.6 36.4L40.4 41H12Q5 40.6 6.4 34.6Q7.6 30.4 12 28.6Z', leatherLt),
    P('M32 29Q36.4 32 35.6 36.6L38 39.9H22Q32 37 30 27.6L33 25.4Z', leather), L('M13 28.8Q22 31.4 31.6 28.6', ink, 1.5),
    E(20.4, 35, 4.2, 4.2, brass, out(1.7)), E(18.9, 35, .95, .95, ink), E(21.9, 35, .95, .95, ink),
  ].join(''),

  // The servants' cord. It is of light, so it is the palest thing here.
  'bell-pull': [
    shape('M12 3H32V8.4L28 9.6Q26.6 13 22 13Q17.4 13 16 9.6L12 8.4Z', brass), P('M23 4H31V7.6L27.4 8.8Q26 11.6 23 11.8Z', brassDk),
    L('M22 12Q25.4 17 22 24', ink, 7), L('M22 12Q25.4 17 22 24', light, 3.6), L('M21.4 15.6L25 14M21.6 19.6L25 18M20.8 23L24 21.6', slateDk, 1.3),
    shape('M16.6 28Q15 34 13 41.4L17 39.8L19.4 42L22 40L24.6 42L27 39.8L31 41.4Q29 34 27.4 28Z', light), L('M18.8 31.6L17.6 37.6M22 31.6V37.6M25.2 31.6L26.4 37.6', creamSh, 1.5),
    E(22, 25.4, 5.6, 4.2, brassLt, out(1.9)), L('M16.4 30H27.6', brass, 2.6),
  ].join(''),

  // Three under the ceiling, eyes shut.
  'sleepy-bells': [
    sleeper(11, 18.4, 7, brass, brassDk), sleeper(33, 21.4, -7, brass, brassDk), sleeper(22, 31, 3, brassLt, brass),
    rim('M4 4H40', woodDk, 2),
  ].join(''),

  // A small Gulp in it, hopping mad. The middle stays clear.
  'under-glass': [
    G([
      E(22, 4.6, 3.2, 3.2, snow, out(1.9)),
      shape('M8.6 34V21Q8.6 7.6 22 7.6Q35.4 7.6 35.4 21V34Z', '#2b4553'), P('M31 13.6Q34.2 17 34.2 22V33H30.8Q32.8 23 31 13.6Z', steelDk), L('M12.8 26V20.6Q13.2 15.4 17 13', snow, 2),
      shape('M14 26.6Q13.4 16.4 22 16.2Q30.6 16.4 30 26.6Q27 28 25 26.8Q22 29 19 26.8Q17 28 14 26.6Z', jelly, 1.8), L('M17 19.8L20.4 21.6M27 19.8L23.6 21.6', ink, 1.6), E(19, 23, 1.3, 1.5, ink), E(25, 23, 1.3, 1.5, ink),
      L('M7.6 33.8H36.4', ink, 5), L('M7.6 33.8H36.4', snowSh, 2),
    ].join(''), 'rotate(12 36 34) translate(2 1.6) scale(.92)'),
    shape('M3 37H41V41.4H3Z', wood, 1.9),
  ].join(''),

  // Flat, with the pale line that throws you up. Dented where you come down.
  'soft-landing': [
    rim('M22 20V5.6M16.4 11L22 5L27.6 11', ivory, 2),
    shape('M3 29Q3 25.6 7 25.8Q14 26 22 29.6Q30 26 37 25.8Q41 25.6 41 29V34.6Q41 39.4 36 39.4H8Q3 39.4 3 34.6Z', '#5f8a6d'), P('M4.2 33.6Q22 37.4 39.8 32.6V34.6Q39.8 38.2 36 38.2H8Q4.2 38.2 4.2 34.6Z', '#3f6351'),
    L('M5.4 28.4Q14 28 22 31.8Q30 28 38.6 28.4', '#b3d0ab', 2.2),
  ].join(''),

  // Old Hush's: a spool under a small bronze bell crown, its thread running off.
  reel: G([
    rim('M30 33Q41 35 38.6 25Q36.6 17.6 41 12', '#a9cfd6', 1.7),
    shape('M10.6 13H31.4V34H10.6Z', '#a9cfd6'), P('M25 13H30.4V34H23Q26 24 25 13Z', '#64909b'), L('M11.6 17.4L30.4 19.4M11.6 21.6L30.4 23.6M11.6 25.8L30.4 27.8M11.6 30L30.4 32', ink, 1.3),
    shape('M5 8H37Q38 14.6 33 14.6H9Q4 14.6 5 8Z', brass), P('M24 9H36Q36.4 13.4 33 13.4H22Z', brassDk),
    shape('M9 32.6H33Q38 32.6 37 39.4H5Q4 32.6 9 32.6Z', brass), P('M22 33.8H33Q36.4 33.8 36 38.2H24Z', brassDk),
    shape('M17.6 8V4.6Q21 1.6 24.4 4.6V8Z', brass, 1.8),
  ].join(''), 'rotate(-16 22 22) translate(1.8 1.6) scale(.9)'),

  boat: G([
    shape('M2.6 18.4Q7 21.6 14 21.8H31Q37.6 21.4 41.6 15.8Q42 30 33 35.4H12.6Q4 31 2.6 18.4Z', '#6f8a86'),
    P('M5 27.4Q22 31.6 39.8 25.6Q38 31.8 32.6 34.2H13Q7.4 31.8 5 27.4Z', '#465f60'), L('M5 26Q22 30.4 40 24.4', ink, 1.4),
    L('M3 18.6Q8 22 14 22H31Q37.4 21.4 41.4 16', ink, 5), L('M3.4 18.8Q8 22 14 22H31Q37.4 21.4 41 16.4', woodLt, 2.2),
    rim('M25 5L14.6 31', wood, 2), shape('M15.6 28Q19 30 17.6 33.6L14.4 40.4Q10 39.6 9.6 36L12.6 29.4Q13.6 27.2 15.6 28Z', woodLt, 1.8),
  ].join(''), 'rotate(-4 22 22) translate(1 .6) scale(.955)'),

  // Crooked, with the fork the thread takes. Its apples are gone: one core is left.
  'apple-tree': [
    shape('M17 41Q19.4 36 17.4 30.6Q15.4 26 11 22.6L13.6 19.6Q18.4 22 21 25.6Q22 20 21 14L24.8 13.4Q26 19 25.4 24.4Q28.6 20.4 32.6 19L34.6 22.2Q27.6 26 25.6 31.6Q25 36.6 28.6 41L23 39.4Z', wood),
    P('M22 28Q24.6 27.6 27 25.4Q24.6 29.4 24.6 32Q24 36 26 39.2L22.8 38Q23.6 33 22 28Z', woodDk),
    shape('M4 23Q.8 17.4 5.6 14.4Q6.6 9.4 12 11.4Q17.4 11.4 16.6 16.4Q19.4 21 14.6 23.4Q8.6 26.4 4 23Z', '#5c8253'), P('M5 21.4Q11 23.4 16.6 17.6Q18 21.2 14.2 22.4Q8.8 25 5 21.4Z', '#3f6143'),
    shape('M15.4 14.6Q11.6 9 17 6Q20 1.4 25 4Q31 3.6 30.6 9Q32.6 14.4 27 15.4Q20.6 18 15.4 14.6Z', '#5c8253'), P('M16.4 13.2Q24 14 29.8 9.4Q31 13.6 26.6 14.2Q20.6 16.6 16.4 13.2Z', '#3f6143'),
    shape('M29.6 23Q26.4 18 31 15Q33.4 10.8 37.4 13.4Q42.4 14.4 40.8 19Q41.8 24 36.8 24.6Q32.4 26.6 29.6 23Z', '#5c8253'), P('M31 22Q36.6 22 40 18.4Q40.6 23 36.4 23.4Q33 25 31 22Z', '#3f6143'),
    G(shape('M-5 -5.4Q0 -7.6 5 -5.4Q4.4 -3 1.8 -1.8Q1 0 1.8 1.8Q4.4 3 5 5.4Q0 7 -5 5.4Q-4.4 3 -1.8 1.8Q-1 0 -1.8 -1.8Q-4.4 -3 -5 -5.4Z', ivory, 1.8) + P('M-4.4 -5Q0 -7 4.4 -5Q4 -3.6 1.8 -2.4H-1.8Q-4 -3.6 -4.4 -5ZM-4.4 5Q0 6.4 4.4 5Q4 3.8 1.8 2.6H-1.8Q-4 3.8 -4.4 5Z', '#9e7366') + L('M0 -6Q.4 -8.4 2 -9', ink, 1.7), 'translate(35.6 35) rotate(18)'),
  ].join(''),

  // A lump out of a Gulp: no eyes, and it still wobbles.
  jelly: [
    shape('M7.6 38.6Q4 38 5.4 33Q9.6 24 13.4 14.4Q15 8.4 20.6 10.4Q27 13 32 9Q37 7 37 13.4Q35 24 37 33Q38 38.4 33 38.6Q21 41.6 7.6 38.6Z', '#83ac78'),
    P('M32 14.6Q32.4 24 35.6 33Q36.6 37 33 37.4Q21 40.4 8 37.4Q5.8 36.6 6.6 33Q19 36.8 29 32Q32.6 26 32 14.6Z', jellyDk), P('M16 15Q23.6 17.8 31 13.8Q24 20.6 14.8 18.8Z', '#c4d9ab'),
    E(17, 27, 2.2, 2.2, '#c4d9ab'), E(24, 30.4, 1.4, 1.4, '#c4d9ab'),
    rim('M4.4 22Q2.6 17.6 5 13', ivory, 1.5), rim('M39.8 24Q41.4 19 39.6 14.4', ivory, 1.5),
  ].join(''),

  // From the bed in a Gulp. One is already the flower it wants to be.
  'flower-seed': [
    rim('M25 16Q26 10 31.4 10', '#7ea06c', 2.2), daisy(34, 9.6, 4.2),
    G(shape('M0 -15Q11 -4 9.6 6Q7 14.4 0 14.4Q-7 14.4 -9.6 6Q-11 -4 0 -15Z', paper) + P('M2 -11.4Q9.6 -3 8.4 5.8Q6 13.2 0 13.4Q6 2 2 -11.4Z', paperSh) + L('M-4.6 -4Q-6.4 3 -4 9M.4 -6.6Q-.6 2 .4 10M5 -4Q6 3 4.4 8.4', leatherDk, 2), 'translate(19 26) rotate(24)'),
    G(shape('M0 -7.6Q5.8 -2 5 3Q3.6 7.4 0 7.4Q-3.6 7.4 -5 3Q-5.8 -2 0 -7.6Z', paper, 1.9) + L('M-1.6 -1.4V3.8M1.8 -1.4V3.8', leatherDk, 1.6), 'translate(35 33.4) rotate(-30)'),
  ].join(''),

  // A piece of comb, running.
  honey: [
    shape('M14 4.6H25L29 11.4H36.4L41 19L36.4 26.6H29.6Q29 29 29.4 33Q31 41 26.4 41Q22 41 23 34Q23.4 27.6 20.6 27.6Q18.4 27.6 18.4 30Q18 32.6 15.8 32.6Q13.4 32.6 13.4 29.6Q13.4 27.4 11.6 26.6L8.4 26.6L4 19L8.4 11.6Z', '#bf9c4c'),
    ...[[19.4, 11.4], [11.4, 19.4], [27, 19.4]].map(([x, y]) => P(`M${x - 4.8} ${y}L${x - 2.4} ${y - 4.4}H${x + 2.4}L${x + 4.8} ${y}L${x + 2.4} ${y + 4.4}H${x - 2.4}Z`, '#6e5429', out(1.4))),
    P('M25 20.6L26 17.4H29L31 19.6L29 22.4H26Z', brassLt), P('M31 25.4H28.4Q27.6 29.6 28.2 33Q29.2 39.8 26.6 39.8Q28.4 32 26 26.4L35.6 25.4Z', '#8d6f36'),
  ].join(''),

  // Grown, not shorn: a tuft of the hill, all curls, with what else grows there.
  'moss-wool': [
    rim('M34 31Q41 29.6 40.4 34.4Q39 38 36 36', '#7b9357', 2), rim('M8 15Q3.6 12.6 6 8.4Q9 6.6 10 9.4', '#7b9357', 2),
    fleece.map(([x, y, r]) => E(x, y, r, r, '#7b9357', out(2.4))).join(''), fleece.map(([x, y, r]) => E(x, y, r - .4, r - .4, '#7b9357')).join(''),
    fleece.slice(4).map(([x, y, r]) => E(x + .6, y + 1.4, r - 1.8, r - 1.8, '#5f7a48')).join(''),
    fleece.map(([x, y, r, t]) => G(L('M-5.6 1.6Q-5.4 -5 .6 -5Q5 -4.4 4.4 .2Q3.4 4 -.4 3Q-2.6 1.4 -.6 -.6', '#36492f', 1.7), `translate(${x} ${y}) rotate(${t}) scale(${r / 7.4})`)).join(''),
    daisy(30.6, 14, 3.2),
  ].join(''),

  // The Hill Ram's: roots twisted into a spiral.
  'root-horn': [
    L('M10.8 30Q5.2 33 5.4 40.6M13.4 32Q12.6 37 19.4 40.4', ink, 4.8), L('M10.8 30Q5.2 33 5.4 40.6M13.4 32Q12.6 37 19.4 40.4', wood, 1.7),
    beads(ink, 1.5), beads(wood, 0),
    // Two roots round each other: each line goes from the outer edge to the inner one, a good way further on.
    [1, 8, 15, 22, 29, 36, 43].map(i => {
      const at = (k, side) => {
        const [x, y, w] = spiral[k], [u, v] = spiral[k + 1], s = Math.hypot(u - x, v - y);
        return [x + side * (v - y) / s * w, y - side * (u - x) / s * w];
      };
      const p = at(i, .95), q = at(i + 3, .3), t = at(i + 6, -.4), e = at(i + 9, -.95);
      return L(`M${p}C${q} ${t} ${e}`, woodDk, 2);
    }).join(''),
    shape('M34 9.4Q34 4 40 4Q40.6 9.8 35.8 11Z', '#7ea06c', 1.7),
  ].join(''),

  acorn: G([
    rim('M22 9Q21 4.6 25 2.6', woodDk, 2.2),
    shape('M11 19H33Q34 31 26 37Q23.6 38.6 22 42Q20.4 38.6 18 37Q10 31 11 19Z', woodLt), P('M27 19H32Q32.6 30.4 25.4 36Q23.4 37.6 22 40Q21.8 38 20.4 36.8Q28 30 27 19Z', wood),
    shape('M7.4 20.4Q6.4 9 22 8.6Q37.6 9 36.6 20.4Q30 23.4 22 23.4Q14 23.4 7.4 20.4Z', leather), L('M10 16.6L15 21.4M14.4 12.4L22.6 21.8M21 10.8L30 20.8M28.6 11.4L34.4 17.6M34 16L29.4 21M29.6 12L21.4 21.8M23 10.8L14 20.8M15.4 11.6L9.6 17.8', leatherDk, 1.4),
  ].join(''), 'rotate(24 22 22) translate(1.2 1.4) scale(.94)'),
};

// Drawn up to the rim. This leaves them the clear pixel every icon has; the widest five need a little more.
const wide = new Set(['porch-light', 'button-mice', 'sleepy-bells', 'under-glass', 'root-horn']);
for (const id of Object.keys(art)) art[id] = G(art[id], wide.has(id) ? 'translate(2.6 2.7) scale(.88)' : 'translate(1.3 1.3) scale(.94)');

const labels = {
  'rest-potion': 'Rest potion', 'porch-light': 'Porch Light', 'button-mice': 'Button Mice', 'bell-pull': 'Bell Pull', 'sleepy-bells': 'Sleepy Bells',
  'under-glass': 'Under Glass', 'soft-landing': 'Soft Landing', reel: 'Reel', boat: 'Boat', 'apple-tree': 'Apple tree',
  jelly: 'Jelly', 'flower-seed': 'Flower seed', honey: 'Honey', 'moss-wool': 'Moss wool', 'root-horn': 'Root horn', acorn: 'Acorn',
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
for (const [path, margin] of [['../sandbox/look/step-1/icons', 0], ['art/first-world/icons-painted'], ['art/first-world/bag-icons-2'], ['art/first-world/house-icons'], ['art/first-world/bag-icons-3']])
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
const step = 116, page = new Picture(1060, 640), text = [[22, 14, 'Bag icons', 22, '#dfd9c6'], [140, 21, 'Fourth sheet, 16 new drawings', 14, '#97b2be']], boxes = [];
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
