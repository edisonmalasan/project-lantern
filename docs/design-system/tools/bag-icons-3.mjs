// The third sheet of bag icons, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/bag-icons-3.mjs [--check]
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

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), name = 'bag-icons-3';
const sheet = join(base, 'art/first-world', name), picture = join(base, 'pictures', name + '.png');
const cell = 56, side = 44, pad = (cell - side) / 2, columns = 8;

const ink = '#0b111b', brass = '#b5995b', brassLt = '#d8cb98';
const wood = '#a37e55', woodDk = '#6c4f35', woodLt = '#c4a277';
const steel = '#93abb4', steelDk = '#576d77', slate = '#4c6b80', slateDk = '#34495a';
const snow = '#c9d5dc', snowSh = '#8fa4b3', ivory = '#dfd9c6', creamSh = '#8a959c', paper = '#dcd5be', paperSh = '#a9a693';
const leather = '#6f5644', leatherDk = '#46362c', leatherLt = '#957a62', green = '#5b7a6b', greenDk = '#3d5550', light = '#f3ecc8';
const shape = (d, c, w = 2) => P(d, c, out(w));
const rim = (d, c, w) => L(d, ink, w + 3.2) + L(d, c, w);

/** A stamp's or a ticket's edge: a box with small bites, n across and m down. */
function bitten(x, y, w, h, n, m) {
  const a = w / (2 * n + 1), b = h / (2 * m + 1), r = 1.15;
  let d = `M${x} ${y}`;
  for (let i = 0; i < n; i++) d += `h${a}q${a / 2} ${b * r} ${a} 0`;
  d += `h${a}`;
  for (let i = 0; i < m; i++) d += `v${b}q${-a * r} ${b / 2} 0 ${b}`;
  d += `v${b}`;
  for (let i = 0; i < n; i++) d += `h${-a}q${-a / 2} ${-b * r} ${-a} 0`;
  d += `h${-a}`;
  for (let i = 0; i < m; i++) d += `v${-b}q${a * r} ${-b / 2} 0 ${-b}`;
  return d + 'Z';
}

const art = {
  // The Night's stub. Two small mittens, one the mirror of the other: twins brought together.
  'claim-ticket': [
    rim('M10 16C4 10 9 3.6 14.6 6C18.6 8 16.6 12 12.6 14', brassLt, 1.5),
    G([
      shape('M3 13H41V19Q36.6 21.5 41 24V31H3V24Q7.4 21.5 3 19Z', paper),
      P('M4 27H40V30H4Z', paperSh),
      E(9.4, 17, 1.9, 1.9, ink),
      L('M13.6 15V16.6M13.6 19.6V21.4M13.6 24.4V26.2', ink, 1.6),
      P('M18 26V19Q18 16 20.6 16Q23.2 16 23.2 19V20.4L25.4 19.4Q26.6 21 25 22.6L23.2 24V26Z', slateDk),
      P('M37.4 26V19Q37.4 16 34.8 16Q32.2 16 32.2 19V20.4L30 19.4Q28.8 21 30.4 22.6L32.2 24V26Z', slateDk),
    ].join(''), 'rotate(-14 22 22) translate(1.4 4) scale(.94)'),
  ].join(''),

  // Warm: high and round, one cut on the crown, three wisps.
  bun: [
    rim('M13 15C9 11 16 9.6 12.4 5.4', ivory, 1.9), rim('M22 13C18 9 26 8 22 4.4', ivory, 1.9), rim('M31 15C27 11 34 9.6 30.4 5.4', ivory, 1.9),
    shape('M4 31C4 20 12 15.4 22 15.4C32 15.4 40 20 40 31C40 38 34 40.6 22 40.6C10 40.6 4 38 4 31Z', '#c7ab6f'),
    P('M5 31Q12 35 24 34Q35 33 38 25Q40.6 33 37 36.6Q32 39.6 22 39.6Q5 39.6 5 31Z', '#92754a'),
    P('M13 24Q22 17 31 23.4Q23 22.4 20 26.4Q17 23 13 24Z', brassLt), L('M13 24Q22 17 31 23.4', ink, 1.5),
  ].join(''),

  // Cold: fallen in, cracked, with crumbs. The shape says it, not the paint.
  'cold-bun': [
    shape('M3 32C3 25 8 20.6 14.4 20.4C19.6 20.4 21 25.4 25.6 24.8C30.4 23.6 41 24 41 32.6C41 38.4 35 40.4 22 40.4C9 40.4 3 38.4 3 32Z', '#8f8a7a'),
    P('M4 32Q11 36 22 35.4Q34 35 39.4 29Q41 36 34 38.4Q30 39.4 22 39.4Q4 39.4 4 32Z', '#5d5b53'),
    L('M8.6 27.6Q13 23.4 18.6 26.8', ink, 1.5), L('M27.4 25.6L25 29.4L29.4 31.4L26.8 36.4M29.4 31.4L33.4 30.4', ink, 1.8),
  ].join(''),

  // One big old boot. Its lace is long, and nobody has tied it.
  'other-boot': [
    shape('M9 5L25 3.4L25.4 19Q27 23 34 24.6Q41 26.6 40.6 34H8.4Q10.6 20 9 5Z', leather),
    P('M10 32Q21 33 25 28Q32 32 39.4 30L39.4 33H9.8Z', leatherDk), P('M10.4 6L14 5.6Q15 20 13 32H9.8Q11.6 19 10.4 6Z', leatherDk),
    shape('M7 33H41V39.6H21.6L20 37.6H17.4L17 41H7Z', ivory), P('M8 37.6H16V40H8ZM21 37.4H40V38.6H22Z', creamSh),
    shape('M8 4.4L25.6 2.6L26 8L8.6 9.6Z', leatherLt, 1.8),
    L('M18.6 13.4L25 12.4M19 17.6L25.6 16.8M20.4 22L27.4 20.4', ink, 4), L('M18.6 13.4L25 12.4M19 17.6L25.6 16.8M20.4 22L27.4 20.4', brassLt, 1.7),
    rim('M25.4 12.4C31 9 37 9 36.6 14C36 18.6 30.6 17.4 33 13.4C35 10.4 40 12 40.4 19', brassLt, 1.7),
  ].join(''),

  // From far away: a small lantern in its window.
  stamp: G([
    shape(bitten(7, 3.6, 30, 37, 4, 5), paper, 1.9),
    P('M12.4 9H31.6V35.2H12.4Z', slate), P('M12.4 28Q22 23.6 31.6 28V35.2H12.4Z', slateDk),
    L('M18.6 16C18.6 10.4 25.4 10.4 25.4 16', ivory, 1.7),
    P('M16.6 16H27.4L26.2 19H17.8ZM17 29H27V31.6H17Z', ivory), P('M18.2 20H25.8V28.2H18.2Z', light), L('M22 20V28.2', slateDk, 1.5),
  ].join(''), 'rotate(9 22 22) translate(1.6 1.6) scale(.927)'),

  // The map stands up out of the open letter: a way, and the ring at its end.
  'map-letter': [
    shape('M2.8 30.6L22 22L41.2 30.6V41H2.8Z', paperSh),
    G(shape('M11.4 4.6L18.4 2.6L27 4.8L34 2.6V35H11.4Z', '#c2b78f', 1.9) + P('M18.4 3.8L26.6 6V34H18.4Z', '#978f6c')
      + L('M14.6 26.6L15.6 25.4M18.6 21.6L20.4 20.6M23.6 19L24.8 17.6', ink, 2.3) + E(27.6, 12, 3, 3, 'none', `stroke="${ink}" stroke-width="2.1"`), 'rotate(14 22 30) translate(1 1.6)'),
    shape('M2.8 29.4L22 36.4L41.2 29.4V41.2H2.8Z', paper), P('M4 39.6L16.6 34.6L22 36.4L27.4 34.6L40 39.6V40.2H4Z', paperSh), L('M4 40.4L17 34.8M40 40.4L27 34.8', ink, 1.5),
  ].join(''),

  // The Postman's bag, with a letter that nobody would take.
  'returned-post': [
    rim('M6.6 27C5 11 12 4.4 19 4.4C28 4.4 37 13 37.4 27', leatherLt, 2.6),
    G(shape('M16 13H37V27H16Z', paper, 1.8) + L('M16.6 14L26.4 21.6L36.4 14', ink, 1.6), 'rotate(9 26 20)'),
    shape('M2.8 23H41.2L40 37Q39.4 41 35.4 41H8.6Q4.6 41 4 37Z', leather), P('M31 24H40L38.8 37Q38.4 39.8 35.4 40H29Q32 32 31 24Z', leatherDk),
    shape('M2.8 23H41.2L40 29.6Q31 35 22 35Q13 35 4 29.6Z', leatherLt, 1.9), P('M4.6 27Q13 32 22 32Q31 32 39.6 27L39.2 29.2Q31 34 22 34Q13 34 4.8 29.2Z', leather),
    shape('M19 30.4H25V37.4H19Z', brass, 1.7), L('M22 33.2V35', ink, 1.6),
  ].join(''),

  // Six broad paws and a row of nostrils down the back: only Nine Breaths wears this. The middle pair of paws lies under it.
  'white-hide': [
    shape('M16.6 3.4Q22 1.8 27.4 3.4L28.6 8.4Q33.6 8.6 38.4 5.2L41.4 12.4Q35.6 14.4 32.6 18Q31.2 22 33 26.2Q36 29.8 41.4 31.4L38.6 38.8Q31.4 38 27.4 34L22 42L16.6 34Q12.6 38 5.4 38.8L2.6 31.4Q8 29.8 11 26.2Q12.8 22 11.4 18Q8.4 14.4 2.6 12.4L5.6 5.2Q10.4 8.6 15.4 8.4Z', snow),
    P('M25 3.8L26.6 4.2L27.8 9.4Q33.4 9.8 37.8 6.8L40 11.8Q34.4 14 31.6 17.6Q30 22 32 26.6Q35 30.4 40 32L38 37.6Q31.6 36.8 27.2 32.4L22.4 39.6Q30 20 25 3.8Z', snowSh),
    L('M7 7.6L6 10.4M9.6 8.8L8.6 11.4M7 36.4L6 33.8M9.6 35.6L8.6 33M14.6 20.4Q15.6 22 14.6 24', creamSh, 1.5),
    ...[8.4, 14.8, 21.2, 27.6].map(y => E(21.4, y, 2.4, 1.9, ink)),
  ].join(''),

  claw: [
    shape('M4.6 33C3 24 9 18 16 19.6C22 21 25 27 23 33C21.6 39 9 41 4.6 33Z', snow),
    P('M6 33.4Q14 35 17 29Q19 24.6 17 21Q23.4 24 21.8 32Q19.6 37.6 13 37.4Q8 37 6 33.4Z', snowSh),
    shape('M12 22C13 10 25 2.4 40.6 6.6C31 9 27.6 17 26.6 29Q24 33.6 19.6 31Q13 27.6 12 22Z', steelDk),
    P('M14 21.4C15.6 12 25 5.6 34 6.8C25 9.4 20 17 19.4 28.4Q14.6 25.6 14 21.4Z', steel), L('M16.6 18Q18.6 12.6 23.6 9.8', snow, 1.6),
  ].join(''),

  // Broken off, hollow. The Thigh Bone is whole and lies the other way.
  bone: [
    shape('M7 17C2 15 2.4 7 9 6.6C9 1.6 18 1.4 19.4 8C20.4 13 23 16 26.6 19.4L33.6 26L29.6 28.4L30.4 33L25 31.8L22.6 36L15.6 26C13 22 12 18.6 7 17Z', ivory),
    P('M8 15.4Q14 15 16.4 20Q20 27 29 28.4L29 31.4L24.4 30.4L22.4 33.6L16.4 25C14 21 12.4 17.2 8 15.4Z', creamSh),
    L('M9.6 7.4L12.4 10', ink, 1.7), shape('M31 34.4L36.6 32L40 36.6L34.6 40.4Z', ivory, 1.7),
    shape('M35 24.6L38 22.4L40 26.6Z', ivory, 1.4),
  ].join(''),

  // Skin over long fingers, like an awning. It still hangs as if somebody stood under it.
  'striped-skin': [
    shape('M4 6Q20 1.6 40.4 9.6Q41.4 17 37 23Q33.4 21 31 27.4Q26 25.4 23.6 32Q18.6 30.4 15.4 37Q12 34 6.6 40.4Q8.4 22 4 6Z', '#cfc09c'),
    P('M10.6 5L17 4.4Q19 19 14 35.4Q12 34.6 9.6 36.2Q14 20 10.6 5Z', slateDk), P('M23 4.8L29.4 6Q29 17 22.4 30.6Q20 30.4 18.4 31.6Q25 17 23 4.8Z', slateDk), P('M34.6 7.6L39.4 9.8Q40 16 36.6 21.4Q34 20.8 32.4 22.6Q35.4 15 34.6 7.6Z', slateDk),
    L('M4.6 6.4Q20 2.4 40 10', ink, 4), L('M4.6 6.4Q20 2.4 40 10', ivory, 1.7),
  ].join(''),

  // A finger of the shade: thin, three joints, bent.
  'long-bone': [
    rim('M7 38.4Q8 26 15 18.6Q24 9.4 37.6 6', ivory, 2.7),
    E(6.4, 36.6, 2.6, 2.6, ivory, out(1.7)), E(9.6, 39, 2.4, 2.4, ivory, out(1.7)), L('M7 37.4L9 38.4', ivory, 2),
    E(15, 18.8, 3.7, 3.5, ivory, out(1.8)), P('M12.4 20.6Q16 21.6 17.8 18Q18.4 21.6 15 21.6Q13.2 21.6 12.4 20.6Z', creamSh),
    E(36.6, 4.8, 2.4, 2.4, ivory, out(1.7)), E(38.6, 7.8, 2.4, 2.4, ivory, out(1.7)), L('M36.6 5.6L38 7.4', ivory, 2),
  ].join(''),

  'fir-cone': [
    rim('M39.4 7.4Q32 4 25 8.4', woodDk, 2.4), rim('M36.4 6L40 13M33 5.4L35.4 14M29.4 6.2L30.6 12', green, 1.9),
    G([
      [36, [0], 4.6], [31.6, [-4, 4], 4.6], [27, [-7.4, 0, 7.4], 5], [22, [-9.6, -3.4, 3.4, 9.6], 5], [17, [-8.8, 0, 8.8], 5.6], [12.6, [-5, 5], 5.6], [9, [0], 6],
    ].map(([y, xs, r]) => xs.map(x => {
      const c = 22 + x, dark = x > 3;
      return shape(`M${c - r} ${y - 2}Q${c - r} ${y + 4} ${c} ${y + 6}Q${c + r} ${y + 4} ${c + r} ${y - 2}Q${c} ${y - 7} ${c - r} ${y - 2}Z`, dark ? woodDk : '#92765a', 1.7)
        + (dark ? '' : L(`M${c - r * .45} ${y + 2.4}Q${c} ${y + 3.8} ${c + r * .3} ${y + 3}`, woodLt, 1.3));
    }).join('')).join(''), 'rotate(24 22 22) translate(-1 1.4) scale(.93)'),
  ].join(''),

  // Somebody's head, with the light still in it. No mouth: the grin is a thing of its own.
  'turnip-lantern': G([
    rim('M9.4 27C6 -2 38 -2 34.6 27', steel, 1.7),
    G([
      shape('M20 13C15 10 14.6 5 17 2C21 4 22 8 22 11C23 6 27 3.6 30 5C30.4 9 27 12.4 24 13.4Z', green, 2),
      shape('M22 12.4C34 10.4 41 16 40 24C39 32 29 34.4 24.6 37L22.6 42L20 37C15 34.4 5 32 4 24C3 16 10 10.4 22 12.4Z', '#c9c3b2', 2.3),
      P('M5.2 23C5 16 11 11.8 22 13.6C33 11.8 39 16 38.8 22Q31 17.4 22 19.6Q13 17.4 5.2 23Z', '#7b6a80'), P('M38.8 23Q38.4 31 28 34Q24.6 35.4 23.6 37L22.6 39.4L21 36.2Q34 31 32 19Q37 20 38.8 23Z', '#8d8a85'),
      shape('M9.6 24.4L18.6 22.4Q19.4 29.4 14.4 29.4Q10.4 29 9.6 24.4ZM34.4 24.4L25.4 22.4Q24.6 29.4 29.6 29.4Q33.6 29 34.4 24.4Z', light, 2),
    ].join(''), 'translate(3.6 8.6) scale(.82)'),
  ].join(''), 'rotate(17 22 22) translate(1.6 1.4) scale(.94)'),

  // Coarse cloth off a costume, rolled up, with its patch.
  sacking: G([
    shape('M12 12H34.4L36 41L32.6 39.4L30 43.4L26.8 40.2L23.6 44.6L20.4 40.8L17 44.8L14 40.8L10.8 42.6Z', '#a3936f'),
    P('M12.6 17Q24 20 34.4 16.4L34.8 21Q22 24.4 12.6 21.8Z', '#6f644c'), P('M30 21.4L34.8 20L35.4 39L32.6 37.8L30 41Z', '#6f644c'),
    L('M17 38V41M23.6 38V41', '#6f644c', 1.4),
    shape('M15 24.6L25 23.4L26.2 32.4L16.4 33.8Z', slate, 1.6), L('M13.6 27.2L17 26.8M19.6 22L20.2 25.6M24 29.4L27.8 28.8M21 31L21.6 34.8', ivory, 1.6),
    shape('M7 4.6H37Q41.4 6 41.4 11.4Q41.4 17 37 18H7Z', '#a3936f'), P('M8 13.6Q24 15.4 40 13Q39.4 16.4 37 17H8Z', '#6f644c'),
    E(7.4, 11.3, 4.6, 6.8, woodLt, out(2)), L('M7.6 14.4C4.4 13.6 5 8 7.8 8C10 8.4 9.6 12 7.6 11.8', ink, 1.4), L('M16 8H20M24 9.4H29M32 7.4H35', woodLt, 1.4),
  ].join(''), 'rotate(-19 22 22) translate(3.6 3) scale(.86)'),

  // Rolled up, and already running off again.
  bandage: [
    shape('M10 24.6Q22 29 23 34.6Q24.6 40 31 36Q36.6 32 41.4 35L39.4 37L40.4 40.2Q36 38.6 32.6 40.6Q21 44.4 17.4 37.6Q15.6 32.6 9 31Z', ivory),
    P('M10.6 28.4Q18.6 30.4 20.6 36.4Q24 42 31.6 38.4Q36 35.8 39 37.4L39 39Q35.6 37.8 32 39.6Q21.6 42.8 18.4 37.4Q16.6 32.2 10.4 30Z', creamSh),
    shape('M13 3Q28 1.6 32 7.4V21Q29.6 28.4 13 30.6Z', ivory), P('M24.6 3.6Q30.4 4.8 31 8.4V21Q29.6 25.6 20.6 28.2Q27 16 24.6 3.6Z', creamSh), L('M18 9Q26.4 9.4 31.4 13M19 18.6Q26 17.4 31.4 20.6', ink, 1.5),
    E(11.8, 16.8, 8.8, 13.8, ivory, out(2)), E(12, 17, 5.3, 8.9, 'none', `stroke="${creamSh}" stroke-width="2"`), E(12.2, 17.2, 2.2, 4.2, ink),
  ].join(''),
};

// Drawn up to the rim. This leaves them the clear pixel every icon has.
for (const id of Object.keys(art)) art[id] = G(art[id], 'translate(1.3 1.3) scale(.94)');

const labels = {
  'claim-ticket': 'Claim ticket', bun: 'Bun', 'cold-bun': 'Cold bun', 'other-boot': 'The Other Boot', stamp: 'Stamp', 'map-letter': 'Map letter',
  'returned-post': 'Returned Post', 'white-hide': 'White hide', claw: 'Claw', bone: 'Bone', 'striped-skin': 'Striped skin', 'long-bone': 'Long bone',
  'fir-cone': 'Fir cone', 'turnip-lantern': 'Turnip lantern', sacking: 'Sacking', bandage: 'Bandage',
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
for (const [path, margin] of [['../sandbox/look/step-1/icons', 0], ['art/first-world/icons-painted'], ['art/first-world/bag-icons-2'], ['art/first-world/house-icons']])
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
console.log('Warm and cold bun:', say(pairs.find(p => p[1] === 'cold-bun' && p[2] === 'bun')));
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
const step = 116, page = new Picture(1060, 640), text = [[22, 14, 'Bag icons', 22, '#dfd9c6'], [140, 21, 'Third sheet, 16 new drawings', 14, '#97b2be']], boxes = [];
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
