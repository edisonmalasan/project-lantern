// Checks that colours which mean different things stay apart, for normal and colour-blind sight,
// that text is readable on its ground, and that nothing the game shows is painted in a danger's colour unless it is
// a danger: it reads every pixel of the finished pictures. Run: node docs/design-system/tools/check-colours.mjs [--all]
// --all also lists the parts that pass.
import { readFileSync, readdirSync, existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join, basename } from 'node:path';
import { readPng } from './sheet.mjs';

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
const oklab = (colour, m) => {
  const c = (typeof colour === 'string' ? rgb(colour) : colour).map(lin);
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
// The finished pictures, part by part. A new part is not an attack until it is named here.
const ATTACKS = {
  bell: ['eye-slam', 'eye-sweep', 'eye-toll', 'eye-snare', 'tooth', 'hand', 'diamond'],
  dangers: ['slam-column', 'slam-tooth', 'wave', 'strike-fall', 'strike-sweep', 'sweep-hand', 'sweep-edge', 'ring', 'ring-hour', 'ring-end', 'origin', 'snare-mark', 'snare-band', 'snare-cage']
};
const NEAR = 8, SEEN = 0.1; // Closer than this is the same colour to the eye; fainter than this is not seen.
const hot = dangers.map(d => [d.slice(7), Object.entries(SIGHT).map(([, m]) => oklab(value(d), m))]);
const known = new Map();
/** For each kind of sight, the danger that a colour is closest to and how far away it is. */
const closest = (r, g, b) => {
  const key = r << 16 | g << 8 | b;
  if (!known.has(key)) known.set(key, Object.values(SIGHT).map((m, i) => {
    const q = oklab([r / 255, g / 255, b / 255], m);
    return hot.map(([k, labs]) => [100 * Math.hypot(...q.map((x, j) => x - labs[i][j])), k]).reduce((x, y) => (y[0] < x[0] ? y : x));
  }));
  return known.get(key);
};
const resources = join(here, '../../../game/Assets/Lantern/Resources'), all = process.argv.includes('--all');
console.log(`Finished pictures: no part that is not an attack within ${NEAR} of a danger`);
let read = 0;
const mixed = [];
for (const folder of ['Drawn', 'Figures', 'Hud', 'Room']) {
  if (!existsSync(join(resources, folder))) continue;
  for (const file of readdirSync(join(resources, folder)).filter(f => f.endsWith('.png'))) {
    const picture = readPng(join(resources, folder, file)), name = basename(file, '.png'), list = join(resources, folder, name + '.json');
    const parts = existsSync(list) ? JSON.parse(readFileSync(list, 'utf8')).parts : [{ name: '', x: 0, y: 0, width: picture.width, height: picture.height }];
    for (const attack of ATTACKS[name] || []) if (!parts.some(p => p.name === attack)) { failed++; console.log(`GONE  ${folder}/${name} has no part ${attack}`); }
    for (const part of parts) {
      if ((ATTACKS[name] || []).includes(part.name)) continue;
      read++;
      const near = [0, 0, 0, 0], least = [[1e9], [1e9], [1e9], [1e9]];
      let seen = 0;
      for (let y = part.y; y < part.y + part.height; y++) for (let x = part.x; x < part.x + part.width; x++) {
        const o = (y * picture.width + x) * 4, a = picture.data[o + 3] / 255;
        if (a < SEEN) continue;
        seen += a;
        closest(picture.data[o], picture.data[o + 1], picture.data[o + 2]).forEach((c, i) => {
          if (c[0] < NEAR) near[i] += a;
          if (c[0] < least[i][0]) least[i] = [...c, '#' + Buffer.from(picture.data.subarray(o, o + 3)).toString('hex')];
        });
      }
      const share = near.map(n => 100 * n / (seen || 1)), bad = near[0] > 0, worst = Math.max(...share.slice(1));
      if (bad) failed++;
      if (worst > 25) mixed.push(`${part.name || name} (${worst.toFixed(0)}%, ${Object.keys(SIGHT)[1 + share.slice(1).indexOf(worst)]})`);
      if ((bad || all) && seen) console.log(`${bad ? 'CLOSE' : 'ok   '} ${folder}/${name} ${part.name}: ${Object.keys(SIGHT).map((k, i) => `${k} ${share[i].toFixed(1)}% (nearest ${least[i][0].toFixed(0)}, ${least[i][1]}, ${least[i][2]})`).join(', ')}`);
    }
  }
}
console.log(`${read} parts read.`);
// To colour-blind eyes a middle tone of bronze or green can match a danger, whatever is chosen. So a danger never relies on
// its colour alone: it has a dark edge, a pale line and a shape of its own. These parts have the most of such tones.
if (mixed.length) console.log('Only shape and edge tell these from a danger in colour-blind sight: ' + mixed.join(', '));
console.log(failed ? failed + ' to fix' : 'All colours pass.');
process.exitCode = failed ? 1 : 0;
