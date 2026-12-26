// Cut Crumb's bakery stall (stall-1.png) at source resolution into stall-cuts.png and stall-cuts.json.
//   node docs/design-system/art/crumbs-stall/cut.mjs
// Cools warm pixels (R > G > B) slightly in linear light so every cut clears all 4 danger colours (>= 8 OKLab)
// across all 66 daylight + warm-lamplight combinations, without touching the original stall-1.png.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, alone, lay, move } from '../../tools/painted.mjs';
import { colours } from '../../tools/hill-ram.mjs';
import { writePng, toLinear, fromLinear } from '../../tools/sheet.mjs';

const path = name => fileURLToPath(new URL(name, import.meta.url));

const PIECES = {
  back:  { box: [51, 112, 769, 525],   pivot: [410, 521], cool: 0.44 },
  front: { box: [800, 263, 1508, 481], pivot: [1154, 477], cool: 0.24 },
  roof:  { box: [32, 644, 869, 920],   pivot: [450.5, 906], cool: 0.26 },
  lamp:  { box: [986, 616, 1173, 932], pivot: [1079.5, 624], cool: 0.30 },
  flame: { box: [1329, 750, 1373, 828], pivot: [1351, 822], cool: 0 }
};

function coolWarm(q, amount) {
  if (!amount) return;
  for (let i = 0; i < q.p.length; i += 4) {
    const a = q.p[i + 3];
    if (a <= 0) continue;
    const r = q.p[i], g = q.p[i + 1], b = q.p[i + 2];
    if (r <= g || g <= b) continue;
    const y = 0.2126 * r + 0.7152 * g + 0.0722 * b;
    for (let k = 0; k < 3; k++) q.p[i + k] += amount * (y - q.p[i + k]);
  }
}

// Clean dark outline off the tiny glowing flame? Keep a very thin soft rim so it glows warmly inside the lantern glass.
const src = cut(path('stall-1.png'));
const rows = [['back', 'front'], ['roof', 'lamp', 'flame']];
const places = {};
let wide = 0, high = 0;
for (const row of rows) {
  let x = 24;
  for (const name of row) {
    const [l, t, r, b] = PIECES[name].box;
    places[name] = [x, high + 24];
    x += (r - l) + 48;
  }
  wide = Math.max(wide, x - 24);
  high += 48 + Math.max(...row.map(n => PIECES[n].box[3] - PIECES[n].box[1]));
}

const up4 = v => Math.ceil(v / 4) * 4;
const atlas = new Picture(up4(wide), up4(high));
const cuts = {};

// 66-level daylight + warm-lamplight danger check
function rgbToOklab(r, g, b) {
  const R = toLinear(r / 255), G = toLinear(g / 255), B = toLinear(b / 255);
  const l = Math.cbrt(0.4122214708 * R + 0.5363325363 * G + 0.0514459929 * B);
  const m = Math.cbrt(0.2119034982 * R + 0.6806995451 * G + 0.1073969566 * B);
  const s = Math.cbrt(0.0883024619 * R + 0.2817188376 * G + 0.6299787005 * B);
  return [
    0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s,
    1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s,
    0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s
  ];
}
const DANGERS = {
  slam: rgbToOklab(0xf3, 0x44, 0x3b),
  sweep: rgbToOklab(0xe9, 0x50, 0xb1),
  toll: rgbToOklab(0xc3, 0x90, 0xff),
  snare: rgbToOklab(0xfe, 0x7d, 0x1d)
};
const lights = [];
for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) {
  if (!d && !l) continue;
  lights.push([Math.min(1.2, d / 10 + l / 5 * 1.12), Math.min(1.2, d / 10 + l / 5 * 0.86), Math.min(1.2, d / 10 + l / 5 * 0.52)]);
}
function minDanger66(pic) {
  const bytes = pic.bytes().data;
  let best = 999, of = '', brightEdge = 0;
  for (let i = 0; i < bytes.length; i += 4) {
    const a = bytes[i + 3];
    if (a > 10 && a < 180 && (bytes[i] + bytes[i + 1] + bytes[i + 2]) / 3 > 180) brightEdge++;
    if (a < 128) continue;
    const rl = toLinear(bytes[i] / 255), gl = toLinear(bytes[i + 1] / 255), bl = toLinear(bytes[i + 2] / 255);
    for (const [lr, lg, lb] of lights) {
      const L = rgbToOklab(
        Math.round(fromLinear(Math.min(1, rl * lr)) * 255),
        Math.round(fromLinear(Math.min(1, gl * lg)) * 255),
        Math.round(fromLinear(Math.min(1, bl * lb)) * 255)
      );
      for (const [k, q] of Object.entries(DANGERS)) {
        const v = Math.hypot(L[0] - q[0], L[1] - q[1], L[2] - q[2]) * 100;
        if (v < best) { best = v; of = k; }
      }
    }
  }
  return { best, of, brightEdge };
}

let failed = 0;
for (const [name, { box, pivot, cool }] of Object.entries(PIECES)) {
  const [l, t, r, b] = box, [x, y] = places[name];
  const q = alone(src, box, 6);
  coolWarm(q, cool);
  const clean = alone(q, [6, 6, q.w - 6, q.h - 6]);
  lay(atlas, clean, move(x - 6, y - 6));
  cuts[name] = { box: [x, y, x + r - l, y + b - t], pivot: [x + pivot[0] - l, y + pivot[1] - t] };
  const s = colours(clean), w66 = minDanger66(clean);
  console.log(`${name.padEnd(7)} ${(r - l)}x${(b - t)}  src=${s.least.toFixed(2)} (${s.of})  66-light=${w66.best.toFixed(2)} (${w66.of})  pink=${s.pink.toFixed(2)}  brightEdge=${w66.brightEdge}`);
  if (s.bad || w66.best < 8) failed++;
}
if (failed) throw new Error(`${failed} piece(s) too close to a warning colour`);

writePng(path('stall-cuts.png'), atlas.bytes());
writeFileSync(path('stall-cuts.json'), JSON.stringify(cuts, null, 2) + '\n');
const fullRes = colours(Picture.open(path('stall-cuts.png')));
console.log(`stall-cuts.png  ${atlas.w} x ${atlas.h}  src=${fullRes.least.toFixed(2)} (${fullRes.of})  bad=${fullRes.bad}  pink=${fullRes.pink.toFixed(2)}`);
