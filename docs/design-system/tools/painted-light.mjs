// The colour step and the daylight and lamp check for painted parts, shared by both Hill Ram sheets.
import { readFileSync } from 'node:fs';
import { copy, lab, smooth } from './painted.mjs';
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

// Brown things in sandbox/look.md, including furniture and traps.
export const lamp=[1.21,.97,.73];
export function worldLight(dim,d,l) {
  const none=[.096,.102,.102], sky=dim ? [.30,.37,.46] : [.79,.86,.92];
  const at=(colour,v)=>colour.map((c,i)=>none[i]+(1.25*c-none[i])*v*v);
  const day=at(sky,d), bulb=at(lamp,l);
  const k=bulb[1]**4/(day[1]**4+bulb[1]**4);
  return day.map((c,i)=>c+(bulb[i]-c)*k);
}
export const worldLevels=[];
for (const dim of [false,true]) for (let d=0;d<=10;d++) for (let l=0;l<=5;l++)
  worldLevels.push(worldLight(dim,d/10,l/5));

// Fragment rule in painted.md. Picture stores linear RGB already multiplied by alpha.
// The mask comes from unlit paint. Only the coloured planes supply their own light.
export function signal(part, light, danger) {
  const q = copy(part), p = q.p;
  for (let i = 0; i < p.length; i += 4) {
    const a = p[i + 3];
    if (!a) continue;
    const y = (.2126 * p[i] + .7152 * p[i + 1] + .0722 * p[i + 2]) / a;
    const paint = smooth(.015, .055, y), glint = .42 * smooth(.115, .175, y);
    for (let c = 0; c < 3; c++)
      p[i + c] = p[i + c] * light[c] * (1 - paint) + a * (danger[c] + (1 - danger[c]) * glint) * paint;
  }
  return q;
}

// For each level, light and round the 256 values of each channel once.
const levels = [];
for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) {
  levels.push([1.12, .86, .52].map(k => Math.min(1.2, d / 10 + l / 5 * k)));
}
export const minDanger66 = pic => nearestDanger(pic, levels);
export function nearestDanger(pic, multipliers) {
  const lights = multipliers.map(rgb => rgb.map(light =>
    Float64Array.from({ length: 256 }, (_, i) =>
      toLinear(Math.round(fromLinear(Math.min(1, toLinear(i / 255) * light)) * 255) / 255))));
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
