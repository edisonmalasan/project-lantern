// Measures the view behind the World against look.md: seams, level edges, lightness, reserved colours.
//   node docs/sandbox/look/step-1/check-view.mjs [1]    with a number: how much of its light the clock's face keeps in the Dim, otherwise 0.36
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { light } from '../brush.mjs';
import { token } from '../cave.mjs';
import { readPng, fromLinear, toLinear } from '../../../design-system/tools/sheet.mjs';
import { here } from './list.mjs';
import { VIEW, behind, deep } from './view.mjs';

const lab = ([r, g, b]) => { const l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), m = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b); return [0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s, 1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s, 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s]; };
let bad = 0; const verdict = ok => { if (!ok) bad++; return ok ? 'good' : 'BAD'; };

console.log('Seams: the step from the last column to the first, beside the steps between neighbours inside (0 to 255, on the mist, mean of a column)');
for (const q of VIEW.filter(q => q.repeats && existsSync(join(here, `view-${q.name}.png`)))) {
  const p = readPng(join(here, `view-${q.name}.png`)), haze = [109, 152, 155], step = (n, m, at) => { let sum = 0; for (let k = 0; k < m; k++) { const [i, j] = at(k); for (let c = 0; c < 3; c++) { const u = p.data[i + 3] / 255, v = p.data[j + 3] / 255; sum += Math.abs((p.data[i + c] - haze[c]) * u - (p.data[j + c] - haze[c]) * v); } } return sum / m / 3; };
  const side = (a, b) => step(0, p.height, y => [(y * p.width + a) * 4, (y * p.width + b) * 4]), down = (a, b) => step(0, p.width, x => [(a * p.width + x) * 4, (b * p.width + x) * 4]);
  for (const [name, f, many] of [['sideways', side, p.width], ...(q.repeats === 'both' ? [['up and down', down, p.height]] : [])]) { const inside = Array.from({ length: many - 1 }, (_, k) => f(k, k + 1)).sort((a, b) => a - b), seam = f(many - 1, 0), high = inside[Math.floor(inside.length * 0.98)]; console.log(`  ${q.name.padEnd(12)} ${name.padEnd(12)} seam ${seam.toFixed(2)}, inside ${(inside.reduce((a, b) => a + b) / inside.length).toFixed(2)} on average, 98 of 100 under ${high.toFixed(2)}: ${verdict(seam <= Math.max(high, 0.5))}`); }
}

console.log('The view alone, at half size, from ten places along the World and from five in the deep. L: 0 black, 1 white. Ink is 0.18; the view must stay lighter');
const W = 960, H = 540, PX = W / 25, marks = ['danger-slam', 'danger-sweep', 'danger-toll', 'danger-snare', 'thread'].map(k => [k, lab(light(token[k]))]), table = v => Math.round(255 * fromLinear(Math.min(1, v)));
const cams = Array.from({ length: 10 }, (_, k) => [12.5 + k * 41.6, 85, false]).concat([[60, 85, true], [270, 85, true], [140, 100, false], [330, 113, false]]);
const face = Number(process.argv[2] ?? 0.36);
for (const [x, y, dim, cave] of cams.concat([[180, 48, false, true], [40, 30, false, true], [251, 21, false, true], [333, 12, false, true], [390, 57, false, true]])) {
  const see = cave ? deep([x, y], { high: 14.0625 }) : behind([x, y], { dim, face, high: 14.0625 }), L = new Float32Array(W * H), c = [0, 0, 0, 0], all = []; let near = [999, ''], run = 0, where = '';
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { see((i + 0.5) / PX, (j + 0.5) / PX, c); const q = lab([0, 1, 2].map(k => toLinear(table(c[k]) / 255))); L[j * W + i] = q[0]; all.push(q[0]); for (const [k, m] of marks) { const d = 100 * Math.hypot(q[0] - m[0], q[1] - m[1], q[2] - m[2]); if (d < near[0]) near = [d, k]; } }
  // A level edge: it gets at least 0.06 lighter or darker within three pixels downwards, along a row.
  for (let j = 0; j < H - 3; j++) for (let i = 0, now = 0; i < W; i++) { now = Math.abs(L[(j + 3) * W + i] - L[j * W + i]) > 0.06 ? now + 1 : 0; if (now > run) { run = now; where = `at ${((i - now / 2) / PX).toFixed(1)}, ${(j / PX).toFixed(1)}`; } }
  all.sort((a, b) => a - b); const at = s => all[Math.floor(s * (all.length - 1))];
  console.log(`  camera ${String(Math.round(x)).padStart(3)}, ${y} ${cave ? 'cave  ' : dim ? 'Dim   ' : 'Bright'} L ${at(0.001).toFixed(2)} to ${at(0.999).toFixed(2)}, middle ${at(0.5).toFixed(2)}; longest level edge ${(run / PX).toFixed(1)} ${where}: ${verdict(run / PX <= 1)}; nearest reserved ${near[1]} ${near[0].toFixed(0)}: ${verdict(near[0] >= 8)}; lighter than ink: ${verdict(at(0) > 0.2)}${cave ? '' : `; the pale line on tops, ${dim ? 0.65 : 0.87}, is ${((dim ? 0.65 : 0.87) - at(0.995)).toFixed(2)} lighter than all but its brightest 5 in 1000: ${verdict((dim ? 0.65 : 0.87) - at(0.995) >= 0.15)}`}`);
}
console.log(bad ? `${bad} BAD` : 'All good'); process.exitCode = bad ? 1 : 0;
