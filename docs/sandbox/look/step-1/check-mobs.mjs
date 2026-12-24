// Tests how large the Mobs are drawn against mob-numbers.md, "How large each is": while a Mob stands or walks its drawing goes at most 0.2 beyond its body.
//   node docs/sandbox/look/step-1/check-mobs.mjs
// The body stands on the ground, its middle where the pose has its 0. Arms, legs, moths and what hurts do not count.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { readPng } from '../../../design-system/tools/sheet.mjs';
import { here } from './list.mjs';

const MORE = 0.2, sheet = JSON.parse(readFileSync(join(here, 'mobs.json'), 'utf8')), picture = readPng(join(here, 'mobs.png')), poses = JSON.parse(readFileSync(join(here, 'poses.json'), 'utf8')), parts = Object.fromEntries(sheet.parts.map(p => [p.name, p]));
const table = Object.fromEntries([...readFileSync(join(here, '../../mob-numbers.md'), 'utf8').matchAll(/^\| \d+ \| ([A-Z][^|]+?) \| ([\d.]+) \| ([\d.]+) \|\s*$/gm)].map(([, name, wide, high]) => [name.toLowerCase().replaceAll(' ', '-'), [+wide, +high]]));
/** Not the body; and those that are not drawn over the ground while they walk. floats: how far the body is above the ground. */
const LOOSE = /danger|hand|arm|leg|bubble|^moth-\d|ball|splash/, HIDDEN = { downpipe: 'only its eye looks out', 'silt-diver': 'it swims under the silt' }, FLOATS = { 'moth-lamp': 0.1 };
const near = v => Math.round(v * 100) / 100; let bad = 0, seen = 0;
for (const [who, all] of Object.entries(poses)) {
  const size = table[who]; if (!size) { console.log(`${who}: not in the table of mob-numbers.md, BAD`); bad++; continue; } if (HIDDEN[who]) { console.log(`${who.padEnd(13)} ${HIDDEN[who]}: nothing to measure`); continue; }
  let l = 1e9, r = -1e9, t = 1e9, b = -1e9;
  for (const q of all.usual) { if (LOOSE.test(q.name)) continue; const p = parts[q.name], c = Math.cos(q.turn * Math.PI / 180), s = Math.sin(q.turn * Math.PI / 180);
    for (let j = 0; j < p.height; j++) for (let i = 0; i < p.width; i++) { if (picture.data[((p.y + j) * picture.width + p.x + i) * 4 + 3] < 128) continue; const u = (i + 0.5 - p.hingeX) / sheet.pixelsPerUnit * (q.sx ?? 1), v = (j + 0.5 - p.hingeY) / sheet.pixelsPerUnit, x = q.x + u * c - v * s, y = q.y + u * s + v * c; l = Math.min(l, x); r = Math.max(r, x); t = Math.min(t, y); b = Math.max(b, y); } }
  const up = FLOATS[who] ?? 0, over = { left: -size[0] / 2 - l, right: r - size[0] / 2, above: -t - up - size[1], below: b + up }, most = Math.max(...Object.values(over)), good = most <= MORE + 0.005; seen++; if (!good) bad++;
  console.log(`${who.padEnd(13)} body ${size[0]} x ${size[1]}, drawn from ${near(l)} to ${near(r)} and up to ${near(-t)}; beyond it: ${Object.entries(over).map(([k, v]) => `${k} ${near(v)}`).join(', ')}: ${good ? 'good' : 'BAD'}`);
}
if (!seen) bad++; console.log(bad ? bad + ' BAD' : `${seen} measured. All good`); process.exitCode = bad ? 1 : 0;
