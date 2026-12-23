// Checks that colours which mean different things stay apart, for normal and colour-blind sight,
// and that text is readable on its ground. Run: node docs/design-system/tools/check-colours.mjs
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

const here = dirname(fileURLToPath(import.meta.url));
const tokens = JSON.parse(readFileSync(join(here, '..', 'tokens.json'), 'utf8')).color.tokens;
const value = name => {
  const found = tokens.find(t => t.name === name);
  if (!found) throw new Error('no colour called ' + name);
  const v = typeof found.value === 'string' ? found.value : Object.values(found.value)[0];
  return v.startsWith('{') ? value(v.slice(1, -1)) : v;
};
const rgb = hex => [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16) / 255);
const lin = c => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4);
const luminance = hex => { const [r, g, b] = rgb(hex).map(lin); return 0.2126 * r + 0.7152 * g + 0.0722 * b; };
export const contrast = (a, b) => {
  const [x, y] = [luminance(a), luminance(b)].sort((p, q) => q - p);
  return (x + 0.05) / (y + 0.05);
};
// Machado, Oliveira and Fernandes (2009), full strength.
const SIGHT = {
  normal: [1, 0, 0, 0, 1, 0, 0, 0, 1],
  protan: [0.152286, 1.052583, -0.204868, 0.114503, 0.786281, 0.099216, -0.003882, -0.048116, 1.051998],
  deutan: [0.367322, 0.860646, -0.227968, 0.280085, 0.672501, 0.047413, -0.01182, 0.04294, 0.968881],
  tritan: [1.255528, -0.076749, -0.178779, -0.078411, 0.930809, 0.147602, 0.004733, 0.691367, 0.3039]
};
const oklab = (hex, m) => {
  const c = rgb(hex).map(lin);
  const [r, g, b] = [0, 3, 6].map(i => Math.min(1, Math.max(0, m[i] * c[0] + m[i + 1] * c[1] + m[i + 2] * c[2])));
  const l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
  const n = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
  const s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
  return [0.2104542553 * l + 0.793617785 * n - 0.0040720468 * s,
    1.9779984951 * l - 2.428592205 * n + 0.4505937099 * s,
    0.0259040371 * l + 0.7827717662 * n - 0.808675766 * s];
};
const apart = (a, b, m) => 100 * Math.hypot(...oklab(a, m).map((x, i) => x - oklab(b, m)[i]));

const players = ['wick', 'reed', 'tallow', 'glim'];
const dangers = ['danger-slam', 'danger-sweep', 'danger-toll', 'danger-snare'];
const reach = ['thread'];
let failed = 0;
const pairs = (left, right, least) => {
  for (const a of left) for (const b of right) {
    if (left === right && left.indexOf(b) <= left.indexOf(a)) continue;
    const row = Object.entries(SIGHT).map(([k, m]) => [k, apart(value(a), value(b), m)]);
    const worst = row.reduce((x, y) => (y[1] < x[1] ? y : x));
    const bad = worst[1] < least;
    if (bad) failed++;
    console.log(`${bad ? 'CLOSE' : 'ok   '} ${a} / ${b}: ${row.map(([k, d]) => k + ' ' + d.toFixed(0)).join(', ')}`);
  }
};
console.log('Players against dangers (at least 10)'); pairs(players, dangers, 10);
console.log('Players against hooks and threads (at least 10)'); pairs(players, reach, 10);
console.log('Dangers against hooks and threads (at least 10)'); pairs(dangers, reach, 10);
console.log('Players against each other (at least 8; their shapes differ too)'); pairs(players, players, 8);
console.log('Text on its grounds (at least 4.5)');
for (const [ink, ground] of [['paper', 'abyss'], ['paper', 'deep'], ['mist', 'abyss'], ['mist', 'deep'],
  ['wick', 'abyss'], ['abyss', 'wick'], ['reed', 'abyss'], ['tallow', 'abyss'], ['glim', 'abyss'], ['thread', 'abyss']]) {
  const c = contrast(value(ink), value(ground));
  if (c < 4.5) failed++;
  console.log(`${c < 4.5 ? 'LOW  ' : 'ok   '} ${ink} on ${ground}: ${c.toFixed(1)}`);
}
console.log('Shapes that carry meaning against the haze behind play (at least 3)');
for (const mark of [...players, ...dangers, ...reach]) {
  const c = contrast(value(mark), value('haze'));
  if (c < 3) failed++;
  console.log(`${c < 3 ? 'LOW  ' : 'ok   '} ${mark} on haze: ${c.toFixed(1)}`);
}
console.log(failed ? failed + ' to fix' : 'All colours pass.');
process.exitCode = failed ? 1 : 0;
