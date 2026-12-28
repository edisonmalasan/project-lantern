// The eight bag icons of Nobody Home's gifts, in the cell, side, ink and materials of bag-icons-2.mjs.
//   node docs/design-system/tools/house-icons.mjs [--check]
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

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), sheet = join(base, 'art/first-world/house-icons');
const cell = 56, side = 44, pad = 6, columns = 4;
const ink = '#0b111b', wood = '#92765a', woodDk = '#5f4b38', woodLt = '#b9a07f', straw = '#a59770', strawDk = '#6d6146', strawLt = '#c9bd96';
const iron = '#4d5d69', ironDk = '#2b3843', steel = '#93abb4', brass = '#b5995b', brassDk = '#7c653a', brassLt = '#d8cb98', ivory = '#dfd9c6', creamSh = '#8a959c', moss = '#5b7a6b', mossDk = '#3d5550', glass = '#4d6b76', light = '#f3dfa6';
const shape = (d, c, w = 2) => P(d, c, out(w)), rim = (d, c, w) => L(d, ink, w + 3.2) + L(d, c, w);
/** The blank sign, x, y: its nail. */
const sign = (x, y, w, h, t = -6) => L(`M${x - w * .3} ${y + 5}L${x} ${y}L${x + w * .3} ${y + 5}`, ink, 1.8) + G(shape(`M${-w / 2} 0H${w / 2}V${h}H${-w / 2}Z`, ivory, 1.7), `translate(${x} ${y + 4}) rotate(${t})`);
/** A foot of roots on the lower edge. */
const foot = (x, y, w = 4.5) => shape(`M${x - 2.4} ${y - 7}C${x - 2.6} ${y - 4} ${x - w} ${y - 4} ${x - w} ${y}H${x + w}C${x + w} ${y - 4} ${x + 2.6} ${y - 4} ${x + 2.4} ${y - 7}Z`, wood, 1.7) + L(`M${x} ${y - .6}V${y - 2.6}`, ink, 1.3);

export const art = {
  // Its frame says door, before the straw says House. The blank sign stays on the piece itself: here it hid the boards.
  'house-door': [
    shape('M8.6 6H35.4V41H8.6Z', woodDk), P('M12.6 10H31.4V41H12.6Z', ink),
    shape('M13.6 9H30.4C29 20 31.8 30 30.4 40.4H13.6C12.2 30 15 20 13.6 9Z', '#ad9271', 1.6),
    P('M26 9H29.6C28.2 20 31 30 29.6 39.6H25.6C26.8 30 24.6 20 26 9Z', '#84694f'), L('M19.4 27.6L19.2 39.4M24.8 27.6L25 39.4', ink, 1.3),
    E(22, 19.6, 5, 5, light, out(1.9)), P('M17 19.6A5 5 0 0 1 27 19.6Q22 21.6 17 19.6Z', woodDk, out(1.5)),
    E(27, 30.4, 1.9, 1.9, brassLt, out(1.5)),
    shape('M6.6 41.6V38.8H37.4V41.6Z', woodLt, 1.6),
    shape('M6.4 4.6L37.4 2.6L38.4 8.4L35 11.6L31.4 8L27.4 12L23.4 8.4L19.4 12.4L15.6 8.8L11.6 12.6L6.6 9.6Z', straw, 1.9),
    P('M7.4 7.4L37.2 5.4L37.4 8L35 10.2L31.4 6.6L27.4 10.6L23.4 7L19.4 11L15.6 7.4L11.6 11.2L7.6 9Z', strawDk),
  ].join(''),

  'house-table': [
    L('M36 18C42 21 42.5 28 38.5 29.5', ink, 5.4) + L('M36 18C42 21 42.5 28 38.5 29.5', wood, 2.4),
    shape('M13 19H17L16.5 35H13Z', woodDk, 1.6) + shape('M27 19H31L30 35H26.5Z', woodDk, 1.6),
    shape('M5 19H12C12 25 9.5 28 10.5 34H6C6.5 28 4 25 5 19Z', wood, 1.8), foot(8, 38),
    shape('M29 19H38C39 25 34.5 26 34.5 29L35.5 34H31C31.5 29 28 25 29 19Z', wood, 1.8), P('M34 20H37.2C38 24 33.6 26 33.6 29L34.4 34H33C32 28 35 25 34 20Z', woodDk), foot(33, 38),
    shape('M5 17H37V21Q30 24 21 22Q12 24 5 21Z', woodDk, 1.8),
    shape('M2.6 11.4H40.6L39.8 18H3.6Z', wood), P('M3.7 12.4H39.6L39.4 14.4H3.9Z', woodLt),
    sign(21, 20, 12, 7, 4),
  ].join(''),

  'house-chair': [
    shape('M14.5 27H17.5V38H14.5ZM26.5 27H29.5V38H26.5Z', woodDk, 1.6), L('M13 33.5H31', ink, 4.4) + L('M13 33.5H31', woodDk, 1.6),
    shape('M11 28C12.5 20 9.5 14 10.5 9C9.6 6 11 3.6 13 2C16 5 15.6 8 14.6 11C14 16 16 22 15 28Z', wood, 1.9),
    shape('M29 28C28 20 30 15 29 11C28.4 7 31 5.4 33 5.6C37 6 38 10.6 36 14.6C34 15 33.6 13 33.2 11.4C34.4 16 31.8 22 33 28Z', wood, 1.9), P('M33 6.6C36 7 37 10.6 35.4 13.6L33.2 9.6C33.8 16 31 22 32 28H31C30.4 20 33 14 33 6.6Z', woodDk),
    shape('M13.5 12.4Q21.5 4.6 30.5 12.6L29.4 17Q21.5 12.6 14.2 17Z', wood, 1.8), P('M14.4 15.6Q21.6 10.4 29.5 15L29 16Q21.5 11.6 14.8 16Z', woodDk),
    shape('M9.5 28H14L13 37H10Z', wood, 1.7), foot(11.5, 41, 4.4), shape('M29.5 28H34L34 37H31Z', wood, 1.7), foot(32.5, 41, 4.4),
    shape('M7.4 24H36.6L35.6 30H8.4Z', wood), P('M8.6 25H35.4V26.8H8.8Z', woodLt),
  ].join(''),

  'house-bed': [
    rim('M39 36C40.6 30 38 27 38.6 23.6C39.4 20.6 42 22.4 40.8 24.4', wood, 2.6),
    shape('M4.6 13H14.6L14 36H5.4Z', wood, 1.9), P('M10.6 14H13.8L13.2 35H10.4Z', woodDk),
    shape('M7.4 19Q9.6 16 11.8 19V23.6H7.4Z', glass, 1.5),
    shape('M5 30.6H40V35.4H5Z', wood, 1.8), P('M6 33.4H39V34.6H6Z', woodDk), foot(8.4, 40, 4.8), foot(38, 40, 3.8),
    shape('M13 23.6C12 18.4 15.6 17 20 17.8C24.6 17.4 25.4 21 24.4 25.6L23 31H13Z', ivory, 1.8), P('M14 26.4Q19 27.4 23.4 24V30.4H14Z', creamSh),
    shape('M21 23.4C26 20.6 31 20.4 34 22.4Q36.6 23.4 39 23.4L39.6 33.4Q36.6 35.4 33.6 33.6Q30 35.6 27 33.8Q23.4 35.6 20 33.6Q22 28 21 23.4Z', moss),
    P('M21.6 28.6Q30 25.8 38.6 27.6L38.8 32.8Q36.6 34 33.6 32.6Q30 34.6 27 32.8Q23.4 34.6 21 32.8Q21.8 30.6 21.6 28.6Z', mossDk),
    shape('M20.4 23.6L25 21.8Q23.6 28 25 34.4Q22 35.4 19.4 33.6Q21.4 28 20.4 23.6Z', strawLt, 1.5),
    shape('M11 9L10.6 4L15 3.4L15.4 11Z', iron, 1.6),
    shape('M2.8 13.6Q5 7.6 9.8 7.2Q15 7.8 17 14L15.6 17.4L13.4 14.2L10.8 18L8 14.2L5.4 17.6Z', straw, 1.9), P('M3.8 13.2Q10 10.6 16 13.4L15.4 15.6L13.4 13L10.8 16.4L8 13L5.4 16Z', strawDk),
  ].join(''),

  'house-chest': [
    foot(9.5, 40.6, 5.4), foot(34.5, 40.6, 5.4),
    shape('M4.6 19H39.4L38.6 38H5.4Z', wood), P('M28 20H38.4L37.8 37H27Z', woodDk),
    shape('M9 20H14V37.8H9.2ZM30 20H35L34.8 37.8H30Z', iron, 1.6), L('M10.8 26V35', steel, 1.4),
    shape('M2.8 18.6C3.6 11 11 7 22 7C33 7 40.4 11 41.2 18.6L39.6 23.4L36 19.6L32.4 24L28.6 19.8L22 20.4L15.4 19.8L11.6 24L8 19.6L4.4 23.4Z', straw),
    P('M3.9 17.4Q22 14.4 40.1 17.4L39.4 21.4L36 18L32.4 22.2L28.6 18.4L22 19L15.4 18.4L11.6 22.2L8 18L4.6 21.4Z', strawDk), L('M11 12.6Q15 10.4 21 10', strawLt, 1.8),
    shape('M17 18.4H27V25.6Q26 29.4 22 30.6Q18 29.4 17 25.6Z', brass, 1.9), P('M23.6 19.4H26V25.4Q25.4 28.4 22.4 29.4Q24.6 25 23.6 19.4Z', brassDk),
    E(22, 22.6, 1.5, 1.5, ink) + L('M22 23V26', ink, 1.7),
  ].join(''),

  'house-lamp': [
    shape('M25 12L24.2 4.6L29.4 3.8L30.4 13Z', iron, 1.7), L('M23 4.4L30.4 3', ink, 4.2) + L('M23.2 4.4L30.2 3', iron, 1.8),
    foot(13, 41.4, 4.8), foot(31, 41.4, 4.8),
    shape('M11 18H33L32.6 35H11.4Z', wood), P('M14 19.6H30V33.4H14Z', ink),
    P('M15 20.4H29V32.6H15Z', light), L('M22 20V22.6M15 26H17.6M26.6 26H29', ink, 2),
    shape('M22 32C18.8 31.6 18.8 28.6 20.4 26.6C21.4 25.2 21.8 23.6 22 21.8C23.6 24.4 25.4 26.4 25.2 28.8C25 31 24 32 22 32Z', '#fffbea', 0).replace('stroke-width="0"', 'stroke-width="1"').replace(ink, '#c3a566'),
    shape('M9.4 33.6H34.6V37.4H9.4Z', wood, 1.8), P('M10.4 35.4H33.6V36.4H10.4Z', woodDk),
    shape('M5.4 18C8 11.6 14 8.6 22 8.6C30 8.6 36 11.6 38.6 18L36.4 23L33 19.4L29.6 23.6L26 19.6L22 23L18 19.6L14.4 23.6L11 19.4L7.6 23Z', straw), P('M6.6 17.2Q22 13.6 37.4 17.2L36.2 21L33 17.8L29.6 21.8L26 18L22 21.2L18 18L14.4 21.8L11 17.8L7.8 21Z', strawDk), L('M13 13.6Q16.4 11.4 21 11.2', strawLt, 1.7),
  ].join(''),

  // Forged by hand. The tip is bent, as if it had made up its mind to hold.
  'house-nail': [
    G([
      shape('M17.6 4H26.4C26 16 25.6 26 24.4 36C24 41 21 45.4 16 47C18.4 43.4 19 40 18.8 36C18 26 17.8 16 17.6 4Z', iron),
      P('M22.6 5H25.4C25 16 24.6 26 23.4 36C22.8 40.6 20.4 44 17.6 45.6C20.6 42 21.4 39 21.6 36C22 26 22.8 16 22.6 5Z', ironDk),
      L('M19.8 9L20 17', steel, 1.6),
      shape('M10 1.4L14 -4.6H30L34 1.4L31.6 5H12.4Z', iron), P('M12.4 .4L15 -3.4H27L25.4 .6Z', steel), P('M25.4 .6L27 -3.4H29.4L32.4 .8L31 3.8H13L12 1.6Z', ironDk), L('M12.4 1.4H31', ink, 1.3),
      L('M16.8 20.4L27.4 18.6M17 23.8L27.2 22', ink, 4.6), L('M27 20L34 15.6M27.4 21L35 22.4', ink, 4),
      L('M27 20L34 15.6M27.4 21L35 22.4', straw, 1.9), L('M16.8 20.4L27.4 18.6', strawLt, 2.3), L('M17 23.8L27.2 22', straw, 2.3),
    ].join(''), 'translate(24.4 22) rotate(-38) scale(.8) translate(-22 -20.8)'),
  ].join(''),

  // Its bow is the front of a house with the window open. It opens a door, and says no more than that.
  latchkey: [
    G([
      shape('M18.8 22H25.2V46.4L22 49L18.8 46.4Z', brass),
      P('M22.6 22H24.2V46L22.6 47.4Z', brassDk),
      shape('M25 33.6H32.6V38.2H29.8V40.4H33.6V45H25Z', brass, 1.9),
      P('M25 36.4H31.6V37.2H28.8V41.4H32.6V44H25Z', brassDk),
      shape('M26.6 1L30.6 1V7H26.6Z', brassDk, 1.8),
      shape('M22 -3L35.6 8.4L33 12L32 11.4L31.6 22.6H12.4L12 11.4L11 12L8.4 8.4Z', brass),
      P('M22 -1L34.2 8.6L33 10.4L31 9.4L30.6 21.4H26Q29 14 22 -1Z', brassDk), L('M11.4 8.4L21 .6', brassLt, 1.8),
      shape('M17.6 19V12.6Q22 7.2 26.4 12.6V19Z', '#00ff00', 1.9),
      shape('M16.6 23H27.4V26.6H16.6Z', brassLt, 1.7),
    ].join(''), 'translate(22 21.4) rotate(33) scale(.78) translate(-22 -22.6)'),
  ].join(''),
};
// The six pieces were drawn to the rim. This leaves them the clear pixel every icon has.
for (const name of ['door', 'table', 'chair', 'bed', 'chest', 'lamp']) art['house-' + name] = G(art['house-' + name], 'translate(1.3 1.1) scale(.94)');

const copy = (src, dst, x, y, w, h, dx, dy) => { for (let row = 0; row < h; row++) { const i = ((y + row) * src.w + x) * 4; dst.p.set(src.p.subarray(i, i + w * 4), ((dy + row) * dst.w + dx) * 4); } };
const fill = (q, x, y, w, h, colour) => { const pixel = [...real(colour), 1]; for (let v = y; v < y + h; v++) for (let u = x; u < x + w; u++) q.p.set(pixel, 4 * (v * q.w + u)); };
function icon(svg) {
  const q = drawn(svg, side * 4, side * 4, { scale: 4 });
  // Pure green is a hole: the bag shows through the window of the key.
  if (svg.includes('#00ff00')) for (let i = 0; i < q.p.length; i += 4) { const [r, g, b, a] = q.p.subarray(i, i + 4), much = Math.max(0, g - Math.max(r, b)); if (a && much > .05) { const left = Math.max(0, 1 - much / a); for (let k = 0; k < 3; k++) q.p[i + k] = k === 1 ? Math.min(r, b) * left : q.p[i + k] * left; q.p[i + 3] = a * left; } }
  return q.smaller(0, 0, side, side, .25);
}
function pack() {
  const names = Object.keys(art), atlas = new Picture(columns * cell, Math.ceil(names.length / columns) * cell);
  const parts = names.map((name, i) => { const x = i % columns * cell, y = Math.floor(i / columns) * cell; copy(icon(art[name]), atlas, 0, 0, side, side, x + pad, y + pad); return { name, x, y, width: cell, height: cell, hingeX: cell / 2, hingeY: cell / 2 }; });
  return { png: atlas.bytes(), list: { name: 'house-icons', pixelsPerUnit: cell, width: atlas.w, height: atlas.h, parts } };
}
const grey = q => { const g = new Picture(q.w, q.h); for (let i = 0; i < q.p.length; i += 4) { g.p.fill(.2126 * q.p[i] + .7152 * q.p[i + 1] + .0722 * q.p[i + 2], i, i + 3); g.p[i + 3] = q.p[i + 3]; } return g; };
const over = (page, q, x, y) => { for (let v = 0; v < q.h; v++) for (let u = 0; u < q.w; u++) { const i = (v * q.w + u) * 4, o = ((y + v) * page.w + x + u) * 4, a = q.p[i + 3]; for (let k = 0; k < 3; k++) page.p[o + k] = q.p[i + k] + page.p[o + k] * (1 - a); } };

const atlas = pack(), check = process.argv[2] === '--check'; assert(process.argv.length === 2 || check, 'Use --check or no words');
if (!check) { writePng(sheet + '.png', atlas.png); writeFileSync(sheet + '.json', JSON.stringify(atlas.list, null, 1) + '\n'); }
assert.deepEqual(JSON.parse(readFileSync(sheet + '.json')), atlas.list, 'Rebuild the list'); assert(readPng(sheet + '.png').data.equals(atlas.png.data), 'Rebuild the sheet');
const saved = Picture.open(sheet + '.png'), cuts = new Map(atlas.list.parts.map(p => { const q = new Picture(side, side); copy(saved, q, p.x + pad, p.y + pad, side, side, 0, 0); return [p.name, q]; }));
const first = Picture.open(join(base, '../sandbox/look/step-1/icons.png')), firstList = JSON.parse(readFileSync(join(base, '../sandbox/look/step-1/icons.json'))).parts;
/** The plain piece's icon, from the first sheet, at our side. */
const plainIcon = name => { const p = firstList.find(q => q.name === name); assert(p, 'No plain ' + name); return first.smaller(p.x, p.y, side, side, side / p.width); };

// Clear margins, names not used before, outlines apart at 32 px, paint away from the dangers in the bag.
for (const other of ['icons-painted', 'step-2-ui', 'bag-icons-2']) for (const p of JSON.parse(readFileSync(join(base, 'art/first-world', other + '.json'))).parts) assert(!cuts.has(p.name), 'Already drawn: ' + p.name);
for (const [name, q] of cuts) { assert(q.p.some((v, i) => i % 4 === 3 && v === 1), 'Empty ' + name); for (let i = 0; i < side; i++) for (const j of [0, side - 1]) assert(!q.p[(j * side + i) * 4 + 3] && !q.p[(i * side + j) * 4 + 3], 'Clips: ' + name); }
const mask = q => { const s = q.smaller(0, 0, 32, 32, 32 / side); return Uint8Array.from({ length: 1024 }, (_, i) => s.p[4 * i + 3] >= .5); };
const masks = [...cuts].map(([name, q]) => [name, mask(q)]); let closest = 1, pair = '';
for (const [i, [a, m]] of masks.entries()) for (const [b, n] of masks.slice(0, i)) { let any = 0, not = 0; for (let k = 0; k < 1024; k++) { any += m[k] | n[k]; not += m[k] ^ n[k]; } if (not / any < closest) { closest = not / any; pair = a + ' and ' + b; } }
console.log('Closest outlines at 32 px:', pair, (closest * 100).toFixed(1) + '% apart'); assert(closest >= .25, 'Too alike at 32 px');
let nearest = Infinity, which = ''; const targets = Object.entries(dangers).map(([k, rgb]) => [k, lab(...rgb)]);
for (const [name, big] of cuts) for (const q of [big, big.smaller(0, 0, 32, 32, 32 / side)]) { const on = new Picture(q.w, q.h); fill(on, 0, 0, q.w, q.h, deep); over(on, q, 0, 0); const { data } = on.bytes(); for (let i = 0; i < data.length; i += 4) { const c = lab(...[0, 1, 2].map(k => toLinear(data[i + k] / 255))); for (const [k, t] of targets) { const d = 100 * Math.hypot(c[0] - t[0], c[1] - t[1], c[2] - t[2]); if (d < nearest) { nearest = d; which = name + ' to ' + k; } } } }
console.log('Nearest to a danger, in the bag:', nearest.toFixed(2), which); assert(nearest >= 8, 'Too near a danger');

if (!check) {
  // A bag of 56 px places: House over plain, then the two that have no plain one; in colour, in grey, and at 32 px.
  const plains = ['door', 'table', 'chair', 'bed', 'chest', 'lamp'], names = [...cuts.keys()], page = new Picture(864, 470), labels = [[22, 14, 'In the bag', 22, '#dfd9c6'], [150, 21, 'House furniture over the plain pieces, House nail and Latchkey', 14, '#97b2be']]; fill(page, 0, 0, page.w, page.h, deep);
  const place = (q, x, y) => { fill(page, x, y, 56, 56, '#304651'); fill(page, x + 1, y + 1, 54, 54, '#1a2733'); if (q) over(page, q, x + 28 - q.w / 2, y + 28 - q.h / 2); };
  const words = ['Door', 'Table', 'Chair', 'Bed', 'Chest', 'Lamp', 'House nail', 'Latchkey']; words.forEach((w, i) => labels.push([170 + i * 88, 54, w, 14, '#dae2dc', true]));
  const small = q => q.smaller(0, 0, 32, 32, 32 / side), same = q => q;
  [['House', 0, same], ['Plain', 1, same], ['House, grey', 0, grey], ['Plain, grey', 1, grey], ['House, 32 px', 0, small], ['32 px, grey', 0, q => grey(small(q))]].forEach(([title, old, how], r) => {
    const y = 78 + r * 64; labels.push([22, y + 18, title, 14, '#b6d5d6']); names.forEach((name, i) => { if (!old || i < 6) place(how(old ? plainIcon(plains[i]) : cuts.get(name)), 142 + i * 88, y); });
  });
  const to = join(base, 'pictures/house-icons.png'); writePng(to + '.plain.png', page.bytes()); try { write(to + '.plain.png', to, labels); } finally { unlinkSync(to + '.plain.png'); } writePng(to, readPng(to));
}
