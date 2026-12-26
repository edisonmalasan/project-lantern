import { readFileSync } from 'node:fs';
import { lab } from './painted.mjs';
// The colour step and the daylight and lamp check for painted parts, shared by both Hill Ram sheets.
import { toLinear, fromLinear } from './sheet.mjs';

export function coolWarm(q, amount) {
  if (!amount) return;
  for (let i = 0; i < q.p.length; i += 4) {
    if (q.p[i + 3] <= 0) continue;
    const r = q.p[i], g = q.p[i + 1], b = q.p[i + 2];
    if (r <= g || g <= b) continue;
    const y = 0.2126 * r + 0.7152 * g + 0.0722 * b;
    for (let k = 0; k < 3; k++) q.p[i + k] += amount * (y - q.p[i + k]);
  }
}

const tokens = JSON.parse(readFileSync(new URL('../tokens.json', import.meta.url))).color.tokens;
export const dangers = Object.fromEntries(tokens.filter(t => t.name.startsWith('danger-'))
  .map(t => [t.name.slice(7), [1, 3, 5].map(i => toLinear(parseInt(t.value.game.slice(i, i + 2), 16) / 255))]));
const targets = Object.entries(dangers).map(([name, rgb]) => [name, lab(...rgb)]);

// For each level, light and round the 256 values of each channel once.
const lights = [];
for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) {
  lights.push([1.12, .86, .52].map(k => {
    const light = Math.min(1.2, d / 10 + l / 5 * k);
    return Float64Array.from({ length: 256 }, (_, i) =>
      toLinear(Math.round(fromLinear(Math.min(1, toLinear(i / 255) * light)) * 255) / 255));
  }));
}
export function minDanger66(pic) {
  const bytes = pic.bytes().data, seen = new Set();
  let best = 999, of = '', brightEdge = 0;
  for (let i = 0; i < bytes.length; i += 4) {
    const a = bytes[i + 3];
    if (a > 10 && a < 180 && (bytes[i] + bytes[i + 1] + bytes[i + 2]) / 3 > 180) brightEdge++;
    if (a < 128) continue;
    const r = bytes[i], g = bytes[i + 1], b = bytes[i + 2], rgb = r << 16 | g << 8 | b;
    if (seen.has(rgb)) continue;
    seen.add(rgb);
    for (const [lr, lg, lb] of lights) {
      const L = lab(lr[r], lg[g], lb[b]);
      for (const [k, q] of targets) {
        const v = Math.hypot(L[0] - q[0], L[1] - q[1], L[2] - q[2]) * 100;
        if (v < best) { best = v; of = k; }
      }
    }
  }
  return { best, of, brightEdge };
}
