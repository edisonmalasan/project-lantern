// How far the ground that is painted strays from the ground that is solid, and whether anything has the colour of a danger.
import { B, W, H, N, clamp } from './brush.mjs';
import { C, borders, cover, dug, ground, kind } from './cave.mjs';

export function measure(data, LINEAR8, way) {
  const steps = (way.truth?.() ?? borders(kind)).flat(), near = new Map();
  for (const s of steps) for (let j = Math.floor(Math.min(s.y, s.y + s.dy)) - 1; j <= Math.max(s.y, s.y + s.dy) + 1; j++) for (let i = Math.floor(Math.min(s.x, s.x + s.dx)) - 1; i <= Math.max(s.x, s.x + s.dx) + 1; i++) { const k = i + j * 100; if (!near.has(k)) near.set(k, []); near.get(k).push(s); }
  // Every pixel where the ground ends, against the border of the Blocks. A corner is cut or rounded, so corners count apart.
  const worst = {}, isBody = i => Math.max(ground[i], cover[i]) >= 0.5;
  for (let y = 1; y < H - 1; y++) for (let x = 1; x < W - 1; x++) {
    const i = y * W + x; if (!isBody(i) || isBody(i - 1) && isBody(i + 1) && isBody(i - W) && isBody(i + W)) continue;
    const u = (x + 0.5) / B, v = (y + 0.5) / B; let far = 9, who = null;
    for (const s of near.get(Math.floor(u) + Math.floor(v) * 100) ?? []) { const t = clamp(((u - s.x) * s.dx + (v - s.y) * s.dy) / (s.long * s.long)), d = Math.hypot(u - s.x - s.dx * t, v - s.y - s.dy * t); if (d < far - 1e-6) { far = d; who = [s, t]; } }
    if (who && kind(Math.floor(u + 0.2), Math.floor(v)) !== who[0].body && [[0.25, 0], [-0.25, 0], [0, 0.25], [0, -0.25]].some(([i, j]) => kind(Math.floor(u + i), Math.floor(v + j)) === 'rubble')) who = [{ ...who[0], body: 'rubble' }, who[1]]; // Where stone meets rubble the gap belongs to the rubble.
    if (!who) { worst['ground where there is none'] = 9; continue; }
    const [s, t] = who, corner = Math.min(t, 1 - t) * s.long < 0.3, top = s.ny < -0.9, name = `${s.body === 'silt' && dug(...s.air) ? 'dug silt' : s.body} ${corner ? 'corner' : top ? 'top' : 'side'}`;
    if (!(name in worst) || far > worst[name][0]) worst[name] = [far, x, y];
  }
  console.log('Furthest from the true edge, in Blocks:\n' + Object.entries(worst).sort().map(([k, v]) => `  ${k.padEnd(18)} ${v[0].toFixed(3)} at ${v[1]}, ${v[2]}`).join('\n'));
  dangerColours(data, LINEAR8);
}
/** Looks for pixels in the colour of a danger. */
export function dangerColours(data, LINEAR8) {
  // The same distance as in check-colours.mjs: under 8 is the same colour to the eye.
  const lab = ([r, g, b]) => { const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
  const dangers = ['slam', 'sweep', 'toll', 'snare'].map(d => [d, lab(C['danger-' + d])]), least = dangers.map(([d]) => [d, 1e9]); let same = 0;
  for (let i = 0; i < N; i++) { const q = lab([0, 1, 2].map(k => LINEAR8[data[i * 4 + k]])); let bad = false; dangers.forEach(([, m], n) => { const d = 100 * Math.hypot(q[0] - m[0], q[1] - m[1], q[2] - m[2]); if (d < least[n][1]) least[n] = [least[n][0], d, i % W, Math.floor(i / W), '#' + data.subarray(i * 4, i * 4 + 3).toString('hex')]; if (d < 8) bad = true; }); if (bad) same++; }
  console.log(`Pixels in the colour of a danger: ${same}. Closest:`, least.map(([d, v, x, y, c]) => `${d} ${v.toFixed(1)} (${c} at ${x}, ${y})`).join(', '));
}
