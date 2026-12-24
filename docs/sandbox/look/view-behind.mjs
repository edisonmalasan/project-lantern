// The view behind the World (look.md, "The view behind"): can today's pictures repeat, what do the new ones cost, and a test picture.
//   node docs/sandbox/look/view-behind.mjs          checks and sums only, no browser
//   node docs/sandbox/look/view-behind.mjs --draw   also paints view-behind.png and measures it. Uses Microsoft Edge, twice, a few seconds each
// The shapes in the test picture are stand-ins made from the city's own towers. The Artist draws the real ones.
import { createRequire } from 'node:module';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { draw, readPng, writePng, toLinear, fromLinear } from '../../design-system/tools/sheet.mjs';

const here = dirname(fileURLToPath(import.meta.url)), load = createRequire(import.meta.url), room = join(here, '../../../game/Assets/Lantern/Resources/Room');

// ---------------------------------------------------------------- The layers, from far to near. This is the only list.
// follows: 1 stays with the camera, 0 stays in the World. wide, high: in Blocks. per: pixels for a Block. A layer with `repeats` comes again every `wide` Blocks.
const LAYERS = [
  { name: 'sky', follows: 1, wide: 25, high: 14, size: [4, 512], plain: true },
  { name: 'wave', follows: 0.97, wide: 60, high: 20, per: 24, repeats: true },
  { name: 'clock-tower', follows: null, wide: 10, high: 16, per: 64 },
  { name: 'clock-hands', follows: null, wide: 2, high: 8, per: 64 },
  { name: 'city-far', follows: 0.85, wide: 40, high: 9, per: 48, repeats: true },
  { name: 'city', follows: 0.7, wide: 48, high: 11, per: 64, repeats: true },
  { name: 'city-lights', follows: 0.7, wide: 48, high: 11, per: 32, repeats: true },
  { name: 'roofs', follows: 0.45, wide: 64, high: 6, per: 64, repeats: true },
  { name: 'mist', follows: null, wide: 25, high: 8, size: [4, 256], plain: true },
  { name: 'cave-far', follows: 0.85, wide: 32, high: 16, per: 48, repeats: true },
  { name: 'cave-near', follows: 0.6, wide: 32, high: 16, per: 64, repeats: true }
];
const sizeOf = q => q.size ?? [q.wide * q.per, q.high * q.per], VIEW = [25, 14];

// ---------------------------------------------------------------- Do today's pictures repeat?
/** How much two columns of pixels differ, 0 to 255, seen on the haze behind them. */
function apart(p, a, b) {
  let sum = 0;
  for (let y = 0; y < p.height; y++) { const i = (y * p.width + a) * 4, j = (y * p.width + b) * 4; for (let k = 0; k < 3; k++) { const g = [47, 85, 96][k], u = p.data[i + 3] / 255, v = p.data[j + 3] / 255; sum += Math.abs(g + (p.data[i + k] - g) * u - g - (p.data[j + k] - g) * v); } }
  return sum / p.height / 3;
}
console.log("Today's pictures, side by side with themselves: the step at the seam, beside the steps inside the picture (0 to 255, mean of a column)");
for (const name of ['far', 'city', 'mid', 'beams', 'near']) {
  const p = readPng(join(room, name + '.png')), steps = Array.from({ length: p.width - 1 }, (_, x) => apart(p, x, x + 1)).sort((a, b) => a - b), seam = apart(p, p.width - 1, 0);
  const mean = steps.reduce((a, b) => a + b) / steps.length, clear = [];
  for (let x = 0; x < p.width; x++) { let most = 0; for (let y = 0; y < p.height; y++) most = Math.max(most, p.data[(y * p.width + x) * 4 + 3]); if (most < 8) clear.push(x); }
  const cut = clear.length ? clear.at(-1) - clear[0] : 0, below = steps.filter(s => s < seam).length / steps.length;
  console.log(`  ${name.padEnd(6)} ${p.width} x ${p.height}: seam ${seam.toFixed(1)}, inside ${mean.toFixed(1)} on average, ${steps.at(-1).toFixed(1)} at most; the seam is stronger than ${Math.floor(below * 100)} of 100 steps.` + (cut ? ` Empty columns from ${clear[0]} to ${clear.at(-1)}: cut there it repeats every ${cut} pixels` : ' No empty column to cut it at'));
}

// ---------------------------------------------------------------- What the new ones cost
let memory = 0;
console.log('\nThe new pictures. Packed (BC7) one byte for each pixel, a third more for the smaller copies; the two strips are not packed (4 bytes)');
for (const q of LAYERS) {
  const [w, h] = sizeOf(q), bytes = w * h * (q.plain ? 4 : 1) * 4 / 3, again = q.repeats ? q.wide / (1 - q.follows) : 0; memory += bytes;
  if (!q.plain && (w % 4 || h % 4)) throw new Error(q.name + ' cannot be packed: both sides must divide by four');
  if (q.repeats && q.wide < VIEW[0] + 5) throw new Error(q.name + ' would show the same thing twice on one screen');
  console.log(`  ${q.name.padEnd(12)} ${String(w).padStart(4)} x ${String(h).padEnd(4)} ${(bytes / 1048576).toFixed(2).padStart(6)} MB` + (again ? `, the same again after ${Math.round(again)} Blocks of walking` : ''));
}
const today = ['far', 'city', 'mid', 'beams', 'near'].map(n => { const b = readFileSync(join(room, n + '.png')); return b.readUInt32BE(16) * b.readUInt32BE(20) * 4 / 3; }).reduce((a, b) => a + b);
console.log(`  All ${(memory / 1048576).toFixed(1)} MB. The Bell's room today: ${(today / 1048576).toFixed(1)} MB. Both together ${((memory + today) / 1048576).toFixed(1)} MB`);
if (!process.argv.includes('--draw')) process.exit();

// ---------------------------------------------------------------- The test picture. World x to the right and y up, in Blocks; 100 units of the drawing are one Block
const A = load('../../design-system/art/lantern-art.js'), D = load('../../design-system/art/world-art.js');
const G = 80, MIDDLE = 200, HALF = 200, by = Object.fromEntries(LAYERS.map(q => [q.name, q.follows])), n = v => Math.round(v * 10) / 10;
const BRIGHT = { top: '#22414b', low: '#6d989b', wave: '#2c525d', foam: '#8fb6b5', clock: '#3b636c', far: '#527f86', city: '#3f6c75', roofs: '#2f5862', mist: '#6d989b' };
// The Dim is the same pictures in less light, bluer. Windows and the clock keep theirs.
const DIM = [0.27, 0.32, 0.42], hex = c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16) / 255);
const dimmed = c => '#' + hex(c).map((v, k) => Math.round(255 * fromLinear(toLinear(v) * DIM[k])).toString(16).padStart(2, '0')).join('');
const DARK = Object.fromEntries(Object.entries(BRIGHT).map(([k, c]) => [k, dimmed(c)]));
let id = 0;
const fade = (stops, box) => { const i = 'v' + ++id; return `<linearGradient id="${i}" x1="0" y1="0" x2="0" y2="1">${stops.map(([o, c, a]) => `<stop offset="${o}" stop-color="${c}" stop-opacity="${a}"/>`).join('')}</linearGradient><rect x="${n(box[0])}" y="${n(box[1])}" width="${n(box[2])}" height="${n(box[3])}" fill="url(#${i})"/>`; };
const soft = (art, much) => { const i = 'b' + ++id; return `<filter id="${i}" x="-5%" y="-5%" width="110%" height="110%"><feGaussianBlur stdDeviation="${much}"/></filter><g filter="url(#${i})">${art}</g>`; };

/** Draws `one(k)` for each time a repeating layer is seen, moved to where this layer is for this camera. `base`: the World height of its foot, seen from the street. */
function repeated(name, base, cam, one) {
  const f = by[name], wide = LAYERS.find(q => q.name === name).wide, x0 = MIDDLE + (cam[0] - MIDDLE) * f, y0 = base + (cam[1] - G - 5) * f;
  let art = ''; for (let k = Math.floor((cam[0] - 14 - x0) / wide); k * wide + x0 < cam[0] + 14; k++) art += `<g transform="translate(${n((x0 + k * wide) * 100)} ${n(-y0 * 100)})">${one}</g>`;
  return art;
}
/** Towers over one period. One that reaches over an end is drawn at the other end too, so that there is no seam. */
function towers(wide, from, to, thin, thick, colour, lit, seed, step) {
  const r = D.chance(seed); let art = '';
  for (let x = 0, i = 0; x < wide * 100 - step * 40; x += step * 100 * (0.75 + r() * 0.5), i++) { const w = (thin + r() * (thick - thin)) * 100, h = (from + r() * (to - from)) * 100, one = at => D.tower(at, 260, w, h + 260, colour, seed + i * 7, i % 3 === 0 ? lit : null); art += one(x) + (x < 400 ? one(x + wide * 100) : x > wide * 100 - 400 ? one(x - wide * 100) : ''); }
  return art;
}
/** Steep roofs with thin chimneys, without a level edge. */
function roofs(wide, colour, light, seed) {
  const r = D.chance(seed); let art = '';
  for (let x = 0; x < wide * 100 - 120; x += 210 + r() * 170) {
    const w = 150 + r() * 90, h = 190 + r() * 210, c = (r() - 0.5) * w, k = r() < 0.4, one = at => `<path d="M${n(at - w)} 500V${n(-h * 0.3)}Q${n(at - w * 0.3)} ${n(-h * 0.45)} ${n(at)} ${n(-h)}Q${n(at + w * 0.3)} ${n(-h * 0.45)} ${n(at + w)} ${n(-h * 0.3)}V500Z" fill="${colour}"/><path d="M${n(at + c - 13)} 0V${n(-h * 0.9)}L${n(at + c)} ${n(-h * 0.9 - 26)}L${n(at + c + 13)} ${n(-h * 0.9)}V0Z" fill="${colour}"/>` + (k ? `<path d="${D.lancet(at, 22, -h * 0.34, -h * 0.34 + 24)}" fill="${light}"/>` : '');
    art += one(x) + (x < 300 ? one(x + wide * 100) : x > wide * 100 - 300 ? one(x - wide * 100) : '');
  }
  return art;
}
/** The standing wave: a body, a lip of foam and long lines that hang down its face. Everything in it comes again after 60 Blocks. */
function wave(c) {
  const P = 6000, peak = (x, times, tall, turn) => { const q = ((x / P * times + turn) % 1 + 1) % 1; return -tall * (q < 0.72 ? (q / 0.72) ** 2.2 : ((1 - q) / 0.28) ** 1.5); };
  const y = x => peak(x, 7, 210, 0.2) + peak(x, 17, 70, 0.55) + peak(x, 4, 90, 0.7), pts = Array.from({ length: 241 }, (_, i) => [i * 25, y(i * 25)]), r = D.chance(5);
  let art = `<path d="M0 2000${pts.map(q => `L${q[0]} ${n(q[1])}`).join('')}V2000Z" fill="${c.wave}"/>`, foam = '';
  // Foam only where the crest is steep. Along a flat part it would look like the lit edge of something to stand on.
  for (let i = 1; i < pts.length; i++) { const steep = Math.min(1, Math.abs(pts[i][1] - pts[i - 1][1]) / 25); if (steep > 0.45) foam += `<path d="M${pts[i - 1][0]} ${n(pts[i - 1][1] + 8)}L${pts[i][0]} ${n(pts[i][1] + 8)}" stroke="${c.foam}" stroke-width="${n(14 * steep)}" stroke-linecap="round" opacity=".5"/>`; }
  for (let i = 0; i < 90; i++) { const x = 60 + r() * (P - 120), long = 160 + r() * 620; foam += `<path d="M${n(x)} ${n(y(x) + 10)}q${n(r() * 40 - 20)} ${n(long / 2)} ${n(r() * 30 - 15)} ${n(long)}" fill="none" stroke="${c.foam}" stroke-width="${n(3 + r() * 9)}" opacity="${n((0.06 + r() * 0.16) * 100) / 100}"/>`; }
  return art + foam;
}
function clock(c, dim) {
  const [x, y, r] = [0, 0, 400], i = 'c' + ++id, face = dim ? '#a9b09a' : '#b4c2b2';
  return `<radialGradient id="${i}"><stop offset="0" stop-color="${face}"/><stop offset=".6" stop-color="${face}" stop-opacity=".6"/><stop offset="1" stop-color="${face}" stop-opacity=".12"/></radialGradient>` +
    `<path d="M-300 1400V200L-420 60L-330 -330L-120 -450L0 -760L120 -450L330 -330L420 60L300 200V1400Z" fill="${c.clock}"/><circle r="392" fill="url(#${i})"/>` + D.clockFace(x, y, r, c.clock, [[-6, 0.88], [-0.5, 0.6]]);
}
/** Seen from the street: everything over the ground. */
function city(cam, dim) {
  const c = dim ? DARK : BRIGHT, lit = dim ? '#d8c78f' : '#b9b48f', [l, t] = [(cam[0] - 13) * 100, -(cam[1] + 7.5) * 100], sky = fade([[0, c.top, 1], [0.75, c.low, 1], [1, c.low, 1]], [l, t, 2600, 1500]);
  const mist = (name, base, much) => { const y = -(base + 3.5 + (cam[1] - G - 5) * by[name]) * 100; return fade([[0, c.mist, 0], [0.6, c.mist, much], [1, c.mist, much]], [l, y, 2600, 1100]); };
  const share = (cam[0] - MIDDLE) / HALF, clockAt = [cam[0] - 6 * share, cam[1] + 2.5 - (cam[1] - G - 5) * 0.05];
  return sky + soft(repeated('wave', G + 9.4, cam, wave(c)), 7) + soft(`<g transform="translate(${n(clockAt[0] * 100)} ${n(-clockAt[1] * 100)}) scale(.84)">${clock(c, dim)}</g>`, 3.4) + mist('city-far', G + 1, 0.5) +
    soft(repeated('city-far', G, cam, towers(40, 3, 7.6, 0.5, 1, c.far, null, 31, 1.5)), 3) + mist('city', G + 0.5, 0.45) +
    soft(repeated('city', G - 1, cam, towers(48, 3, 8, 0.7, 1.5, c.city, lit, 77, 2.6)), 2.4) + mist('roofs', G, 0.5) +
    soft(repeated('roofs', G - 0.4, cam, roofs(64, c.roofs, lit, 19)), 2) + mist('roofs', G - 1.6, 0.6);
}
/** The far cave: old arches over arches, pointed above and below, so that no part of it is level. It repeats sideways, and up and down. */
function cave(cam) {
  const net = (name, w, h, thick, colour) => { const f = by[name], x0 = MIDDLE + (cam[0] - MIDDLE) * f, y0 = 40 + (cam[1] - 40) * f; let d = '';
    for (let j = Math.floor((cam[1] - 9 - y0) / h) * 1; j * h + y0 < cam[1] + 9 + h; j++) for (let i = Math.floor((cam[0] - 14 - x0) / w); i * w + x0 < cam[0] + 14 + w; i++) { const x = (x0 + (i + (j & 1) / 2) * w) * 100, y = -(y0 + j * h) * 100, a = (w - thick) * 50, b = h * 88; d += `M${n(x)} ${n(y - b)}C${n(x + a * 0.5)} ${n(y - b * 0.62)} ${n(x + a)} ${n(y - b * 0.4)} ${n(x + a)} ${n(y)}C${n(x + a)} ${n(y + b * 0.4)} ${n(x + a * 0.5)} ${n(y + b * 0.62)} ${n(x)} ${n(y + b)}C${n(x - a * 0.5)} ${n(y + b * 0.62)} ${n(x - a)} ${n(y + b * 0.4)} ${n(x - a)} ${n(y)}C${n(x - a)} ${n(y - b * 0.4)} ${n(x - a * 0.5)} ${n(y - b * 0.62)} ${n(x)} ${n(y - b)}Z`; }
    return `<path d="M${n((cam[0] - 14) * 100)} ${n(-(cam[1] + 9) * 100)}h2800v1800h-2800Z${d}" fill="${colour}" fill-rule="evenodd"/>`; };
  const [l, t] = [(cam[0] - 13) * 100, -(cam[1] + 8) * 100];
  return fade([[0, '#2d4d56', 1], [1, '#3a626b', 1]], [l, t, 2600, 1600]) + soft(net('cave-far', 3.2, 4, 0.8, '#294a54'), 3) + fade([[0, '#3a626b', 0.16], [1, '#3a626b', 0.34]], [l, t, 2600, 1600]) + soft(net('cave-near', 6.4, 8, 1.5, '#1d3843'), 2.2);
}

const PLACES = [[200, 85, false], [16, 85, true], [330, 112, false], [200, 55, null]], INK = A.C.ink;
const hero = (x, y, who) => A.spirit({ who, pose: 'idle', x: x * 100, y: -y * 100, scale: 0.8, time: 1.3 });
/** What stands in front, very plain: enough to see whether the view keeps behind it. */
function front([cx, cy, dim]) {
  if (cy > 100) return `<path d="M${(cx - 2) * 100} ${-(cy - 1) * 100}h400v30h-400Z" fill="${INK}"/><path d="M${(cx - 2) * 100} ${-(cy - 1) * 100}h400" stroke="${A.C.lit}" stroke-width="5"/>` + hero(cx, cy - 1, 'reed');
  if (dim === null) {
    const hole = 'M19350 -5790C19420 -5900 19700 -5860 19850 -5900C20040 -5950 20120 -5830 20270 -5840C20420 -5850 20480 -5700 20440 -5580C20420 -5470 20300 -5440 20180 -5400C20050 -5360 19940 -5250 19800 -5270C19640 -5290 19560 -5380 19440 -5420C19330 -5460 19290 -5660 19350 -5790Z', i = 'h' + ++id;
    const ground = 'M18600 -6400H21400V-4700H18600ZM18990 -5050L18960 -5700L19150 -5980L19500 -6080L20500 -6060L20880 -5900L21010 -5500L20980 -5050Z';
    return `<radialGradient id="${i}" gradientUnits="userSpaceOnUse" cx="20560" cy="-5180" r="900"><stop offset="0" stop-color="#6b6a62"/><stop offset=".5" stop-color="#33383b"/><stop offset="1" stop-color="#121c23"/></radialGradient><path d="M18600 -6400H21400V-4700H18600Z${hole}" fill="url(#${i})" fill-rule="evenodd"/><path d="${hole}" fill="none" stroke="#05080d" stroke-opacity=".5" stroke-width="16"/><path d="${ground}" fill="${INK}" fill-rule="evenodd"/><path d="M18990 -5050H20980" stroke="${A.C.lit}" stroke-width="5"/>` + hero(205.3, 50.5, 'wick') + hero(194.2, 50.5, 'reed');
  }
  const step = [[-13, 0], [-8, 0], [-8, 1], [-4, 1], [-4, 0], [5, 0], [5, 1], [9, 1], [9, 2], [13, 2]].map(([x, y]) => [Math.max(0, cx + x) * 100, -(G + 1 + y) * 100]);
  return `<path d="M${step.map(q => q.join(' ')).join('L')}V${-(G - 5) * 100}H${step[0][0]}Z" fill="${INK}"/><path d="M${step.map(q => q.join(' ')).join('L')}" fill="none" stroke="${A.C.lit}" stroke-width="5"/>` + hero(cx - 1.5, G + 1, 'wick') + hero(cx + 2.4, G + 1, 'reed');
}
const sheet = withFront => `<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080" style="display:block">${PLACES.map((q, i) => { id = i * 1000; const h = 25 * 540 / 960; return `<svg x="${i % 2 * 960}" y="${(i >> 1) * 540}" width="960" height="540" viewBox="${(q[0] - 12.5) * 100} ${-(q[1] + h / 2) * 100} 2500 ${h * 100}">${q[2] === null ? cave(q) : city(q, q[2])}${withFront ? front(q) : ''}</svg>`; }).join('')}<path d="M960 0V1080M0 540H1920" stroke="#05080d" stroke-width="6"/></svg>`;
writePng(join(here, 'view-behind.png'), draw(sheet(true), 1920, 1080));

// ---------------------------------------------------------------- Is any of it taken for ground, a danger or a hook? Measured on the view alone
const bare = draw(sheet(false), 1920, 1080), tokens = Object.fromEntries(JSON.parse(readFileSync(join(here, '../../design-system/tokens.json'), 'utf8')).color.tokens.map(t => [t.name, t.value.game]));
const lab = rgb => { const [r, g, b] = rgb.map(toLinear), l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), m = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b); return [0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s, 1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s, 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s]; };
const marks = ['danger-slam', 'danger-sweep', 'danger-toll', 'danger-snare', 'thread'].map(k => [k, lab(hex(tokens[k]))]), PX = 960 / 25;
console.log('\nThe view alone, L is lightness 0 to 1 (ink is ' + lab(hex(INK))[0].toFixed(2) + ', the pale line of the tops ' + lab(hex(A.C.lit))[0].toFixed(2) + ')');
PLACES.forEach((q, i) => {
  const [ox, oy] = [i % 2 * 960 + 4, (i >> 1) * 540 + 4], L = new Float32Array(952 * 532), all = []; let near = [999, ''];
  for (let y = 0; y < 532; y++) for (let x = 0; x < 952; x++) { const j = ((y + oy) * 1920 + x + ox) * 4, c = lab([0, 1, 2].map(k => bare.data[j + k] / 255)); L[y * 952 + x] = c[0]; all.push(c[0]); for (const [k, m] of marks) { const d = 100 * Math.hypot(c[0] - m[0], c[1] - m[1], c[2] - m[2]); if (d < near[0]) near = [d, k]; } }
  // The longest level edge: a run along a row where the picture gets at least 0.06 lighter or darker within three pixels downwards. Tops of real ground are such runs, Blocks long.
  let run = 0; for (let y = 0; y < 529; y++) for (let x = 0, now = 0; x < 952; x++) { now = Math.abs(L[(y + 3) * 952 + x] - L[y * 952 + x]) > 0.06 ? now + 1 : 0; run = Math.max(run, now); }
  all.sort((a, b) => a - b); const at = s => all[Math.floor(s * (all.length - 1))].toFixed(2);
  console.log(`  ${['street, Bright', 'street, Dim', 'high up, Bright', 'far cave'][i].padEnd(16)} L ${at(0.01)} to ${at(0.99)}, middle ${at(0.5)}; longest level edge ${(run / PX).toFixed(1)} Blocks; nearest reserved colour ${near[1]}, ${near[0].toFixed(0)} away (under 8 counts as the same)`);
});
