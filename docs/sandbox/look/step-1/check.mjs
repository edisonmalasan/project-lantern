// Looks at the finished pictures: do the large drawings join themselves, and are all of them there?
//   node docs/sandbox/look/step-1/check.mjs
import { join } from 'node:path';
import { readdirSync, statSync } from 'node:fs';
import { drawings, here } from './list.mjs';
import { open } from './canvas.mjs';

for (const { name } of drawings) {
  const p = open(join(here, name + '.png')), n = p.width, d = p.data, step = (a, b) => Math.abs(d[a] - d[b]) + Math.abs(d[a + 1] - d[b + 1]) + Math.abs(d[a + 2] - d[b + 2]);
  // The change over the seam, against the usual change from one line of pixels to the next. Both must be about the same.
  const across = x => { let s = 0; for (let y = 0; y < n; y++) s += step((y * n + x) * 4, (y * n + (x + 1) % n) * 4); return s / n; }, down = y => { let s = 0; for (let x = 0; x < n; x++) s += step((y * n + x) * 4, ((y + 1) % n * n + x) * 4); return s / n; };
  const all = f => Array.from({ length: n - 1 }, (_, k) => f(k)).sort((a, b) => a - b), rank = (f, l) => l.filter(v => v < f(n - 1)).length / l.length, [a, b] = [rank(across, all(across)), rank(down, all(down))];
  console.log(`${name.padEnd(18)} ${n} x ${p.height}  seam at the side ${across(n - 1).toFixed(1)} (more than ${Math.round(a * 100)}% of the lines inside), below ${down(n - 1).toFixed(1)} (${Math.round(b * 100)}%)`);
}
const pngs = readdirSync(here).filter(f => f.endsWith('.png')); console.log(`${pngs.length} pictures, ${(pngs.reduce((s, f) => s + statSync(join(here, f)).size, 0) / 1048576).toFixed(2)} MB`);
