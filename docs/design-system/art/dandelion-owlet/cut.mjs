// Cut Dandelion Owlet (owlet-1.png) at source resolution into owlet-cuts.png and owlet-cuts.json.
//   node docs/design-system/art/dandelion-owlet/cut.mjs
// Strips faint magenta spill on thin seed tufts, checks all 8 parts against all 4 danger colours (>= 8 OKLab)
// across source and all 66 daylight + warm-lamplight combinations, and packs BC7 sides-by-4.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, alone, lay, move } from '../../tools/painted.mjs';
import { colours, brown } from '../../tools/hill-ram.mjs';
import { writePng, toLinear, fromLinear } from '../../tools/sheet.mjs';

const path = name => fileURLToPath(new URL(name, import.meta.url));

const PIECES = {
  'full-head': { box: [45, 25, 570, 524],    pivot: [308, 320], cool: 0.22, despill: true },
  'bald-body': { box: [690, 184, 935, 427],  pivot: [812, 345], cool: 0.08 },
  bud:         { box: [1118, 59, 1412, 506], pivot: [1228, 496], cool: 0.08 },
  'wing-up':   { box: [29, 575, 487, 918],   pivot: [46, 895],  cool: 0.05 },
  'wing-down': { box: [485, 664, 868, 976],  pivot: [510, 710], cool: 0.05 },
  claws:       { box: [923, 695, 1147, 888], pivot: [995, 705], cool: 0.08 },
  'seed-1':    { box: [1206, 688, 1327, 868], pivot: [1266, 778], cool: 0.16, despill: true },
  'seed-2':    { box: [1396, 702, 1502, 861], pivot: [1449, 782], cool: 0.16, despill: true }
};

function coolWarm(q, amount) {
  if (!amount) return;
  for (let i = 0; i < q.p.length; i += 4) {
    if (q.p[i + 3] <= 0) continue;
    const r = q.p[i], g = q.p[i + 1], b = q.p[i + 2];
    if (r <= g || g <= b) continue;
    const y = 0.2126 * r + 0.7152 * g + 0.0722 * b;
    for (let k = 0; k < 3; k++) q.p[i + k] += amount * (y - q.p[i + k]);
  }
}

/** Remove any faint magenta edge tint on pale cream dandelion filaments without darkening the cream. */
function despillPale(q) {
  for (let i = 0; i < q.p.length; i += 4) {
    const a = q.p[i + 3];
    if (a <= 0) continue;
    const r = q.p[i] / a, g = q.p[i + 1] / a, b = q.p[i + 2] / a;
    if (r > g * 1.06 && b >= g * 0.80) {
      q.p[i] = Math.min(r, g * 1.05) * a;
      q.p[i + 2] = Math.min(b, g * 0.98) * a;
    }
  }
}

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

const src = cut(path('owlet-1.png'));
const rows = [['full-head', 'bald-body', 'bud'], ['wing-up', 'wing-down', 'claws', 'seed-1', 'seed-2']];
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
let failed = 0;
for (const [name, { box, pivot, cool, despill }] of Object.entries(PIECES)) {
  const [l, t, r, b] = box, [x, y] = places[name];
  const q = alone(src, box, 6);
  if (despill) despillPale(q); else brown(q);
  coolWarm(q, cool);
  const clean = alone(q, [6, 6, q.w - 6, q.h - 6]);
  lay(atlas, clean, move(x - 6, y - 6));
  cuts[name] = { box: [x, y, x + r - l, y + b - t], pivot: [x + pivot[0] - l, y + pivot[1] - t] };
  const s = colours(clean), w66 = minDanger66(clean);
  console.log(`${name.padEnd(10)} ${(r - l)}x${(b - t)}  src=${s.least.toFixed(2)} (${s.of})  66-light=${w66.best.toFixed(2)} (${w66.of})  pink=${s.pink.toFixed(2)}  brightEdge=${w66.brightEdge}`);
  if (s.bad || w66.best < 8) failed++;
}
if (failed) throw new Error(`${failed} piece(s) failed 66-light check`);

writePng(path('owlet-cuts.png'), atlas.bytes());
writeFileSync(path('owlet-cuts.json'), JSON.stringify(cuts, null, 2) + '\n');
const full = colours(Picture.open(path('owlet-cuts.png')));
console.log(`=> owlet-cuts.png ${atlas.w} x ${atlas.h}  src=${full.least.toFixed(2)} (${full.of})  bad=${full.bad}  pink=${full.pink.toFixed(2)}`);
