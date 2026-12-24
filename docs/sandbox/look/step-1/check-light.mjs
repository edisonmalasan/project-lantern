// Tests how the scenes here show a picture against look.md, "How bright a picture is shown", and how the files are kept.
//   node docs/sandbox/look/step-1/check-light.mjs
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { fromLinear, readPng, toLinear } from '../../../design-system/tools/sheet.mjs';
import { here } from './list.mjs';
import { DAY, FULL, LAMP, NONE, shown, walk } from './scene.mjs';

let bad = 0; const verdict = ok => { if (!ok) bad++; return ok ? 'good' : 'BAD'; }, stone = readPng(join(here, 'ground-stone.png')), o = (300 * stone.width + 400) * 4, file = [...stone.data.subarray(o, o + 3)];
console.log(`The example of look.md. The pixel in the file is ${file}: ${verdict(String(file) === '75,90,97')}`);
for (const [name, day, d, l, want] of [['lamp, full', 'bright', 0, 1, [92, 99, 93]], ['lamp, half', 'bright', 0, 0.5, [48, 56, 56]], ['open sky, Bright', 'bright', 1, 0, [75, 93, 104]], ['open sky, Dim', 'dim', 1, 0, [45, 61, 74]], ['nothing', 'bright', 0, 0, [15, 28, 35]], ['both, Bright', 'bright', 1, 1, [86, 97, 97]], ['both, Dim', 'dim', 1, 0.5, [46, 60, 69]]]) {
  const got = file.map((v, k) => Math.round(255 * fromLinear(Math.min(1, toLinear(v / 255) * shown(k, FULL.ground, NONE.plain, DAY[day], d, l))))); console.log(`  ${name.padEnd(17)} ${got}, wanted ${want}: ${verdict(got.every((v, k) => Math.abs(v - want[k]) <= 1))}`);
}
const line = walk(20, 1, () => false, [[0, 0, 130]]); console.log(`A lamp in open air is full out to ${line.lastIndexOf(60)} Blocks and gone at ${line.indexOf(0)}: ${verdict(line.lastIndexOf(60) === 7 && line.indexOf(0) === 13)}`);
console.log('How much of each file would be brighter than white right at a lamp, and so lose its colour:');
for (const [name, full] of [...['stone', 'rubble', 'silt', 'timber', 'brass', 'hard', 'cold-iron', 'frame', 'built'].map(n => ['ground-' + n, FULL.ground]), ['ground-wall', FULL.wall], ['ground-wall-built', FULL.wall], ['ground-wall-stone', FULL.wall], ['ground-wall-brick', FULL.wall], ['ground-wall-glass', FULL.wall], ...['stone', 'rubble', 'silt', 'timber', 'hard', 'ore', 'frame'].map(n => ['edge-' + n, FULL.ground]), ['edge-wall', FULL.wall], ['ground', FULL.thing], ['marks', FULL.thing], ['stands', FULL.thing], ['icons', FULL.thing], ['mobs', FULL.thing], ['hand', FULL.thing]]) {
  if (!existsSync(join(here, name + '.png'))) continue; const p = readPng(join(here, name + '.png')), list = existsSync(join(here, name + '.json')) ? JSON.parse(readFileSync(join(here, name + '.json'), 'utf8')).parts : null, boxes = list ? list.filter(q => !/light|danger|eye|lamp-mine|ball|rivet|trundler-lamp|flame|candle-big|outline/.test(q.name)) : [{ x: 0, y: 0, width: p.width, height: p.height }]; let all = 0, over = 0, top = 0;
  for (const q of boxes) for (let y = q.y; y < q.y + q.height; y++) for (let x = q.x; x < q.x + q.width; x++) { const i = (y * p.width + x) * 4; if (p.data[i + 3] < 128) continue; all++; const m = Math.max(...[0, 1, 2].map(k => toLinear(p.data[i + k] / 255) * full * LAMP[k])); if (m > 1) over++; top = Math.max(top, m); }
  console.log(`  ${name.padEnd(18)} ${(100 * over / all).toFixed(2).padStart(6)} of 100 pixels, the brightest ${top.toFixed(2)}`);
}
console.log(bad ? bad + ' BAD' : 'All good'); process.exitCode = bad ? 1 : 0;
