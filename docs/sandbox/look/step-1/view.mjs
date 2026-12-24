// The view behind the World (#60), by the rules of look.md, "The view behind". Writes view-sky.png, view-city.png and so on, and view.json with where each lies.
//   node docs/sandbox/look/step-1/view.mjs [names]     all of them, or only some
// Places: x to the right, y down, 0 at the height of the street. Nothing in it is level for longer than a Block, nothing is ink, nothing has a pale line on top.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { blend, clamp, curve, hash, light, mix, noise, smooth } from '../brush.mjs';
import { say } from '../cave.mjs';
import { Canvas, open, writePng } from './canvas.mjs';
import { here } from './list.mjs';
import { arc, times } from './things.mjs';

/** The only list. follows: 1 stays with the camera, 0 stays in the World. below: how many Blocks of the picture lie under the street. soft: in Blocks. */
export const VIEW = [
  { name: 'sky', follows: 1, wide: 25, high: 14, size: [4, 512] }, { name: 'city-far', follows: 0.85, wide: 40, high: 9, per: 48, below: 1, soft: 0.036, repeats: true },
  { name: 'city', follows: 0.7, wide: 48, high: 11, per: 64, below: 4, soft: 0.028, repeats: true }, { name: 'city-lights', follows: 0.7, wide: 48, high: 11, per: 32, below: 4, repeats: true },
  { name: 'roofs', follows: 0.45, wide: 64, high: 6, per: 64, below: 2, soft: 0.026, repeats: true }, { name: 'mist', follows: null, wide: 25, high: 8, size: [4, 256] }
];
const C = Object.fromEntries(Object.entries({ top: '#22414b', low: '#6d989b', far: '#527f86', city: '#3f6c75', roofs: '#2f5862', mist: '#6d989b', window: '#d8c78f' }).map(([k, v]) => [k, light(v)]));

// ---------------------------------------------------------------- One tower, from the foot up
const dice = seed => { let k = 0; return () => hash(seed, k++, 780); };
/** A part of a building: lighter at the left and towards the foot, where the mist is, with a faint edge on the left. */
function part(p, loop, c, { x, half, edge = 0.4 }) {
  const face = p.area(loop); p.lay(face, (u, v) => times(c, mix(1.09, 0.86, smooth(-0.9, 0.9, (u - x) / half)) * (1 + 0.05 * noise(u * 2.3, v * 1.1, 781)))); const m = loop.length;
  for (let i = 0; i < m; i++) { const [a, b] = [loop[i], loop[(i + 1) % m]], dy = b[1] - a[1], dx = b[0] - a[0]; if ((a[0] + b[0]) / 2 < x && Math.abs(dy) > Math.abs(dx) * 0.8) p.lay(p.line([a, b], 0.045), blend(c, C.mist, 0.75), edge, face); }
}
const tip = (x, y, w, h, bend = 0.34) => [...curve([[x - w, y], [x - w * bend * 1.5, y - h * 0.32], [x - w * 0.13, y - h * 0.82], [x, y - h]], 5), ...curve([[x, y - h], [x + w * 0.13, y - h * 0.82], [x + w * bend * 1.5, y - h * 0.32], [x + w, y]], 5).slice(1)];
/** A spire ends in a drop, as the flame of a lamp. */
const spire = (p, x, y, w, h, c) => { part(p, tip(x, y, w, h), c, { x, half: w }); const s = Math.max(0.035, w * 0.13); p.lay(p.area(curve([[x, y - h - s * 2.6], [x + s, y - h - s * 0.2], [x, y - h + s], [x - s, y - h - s * 0.2]], 5, true)), c); };
const lancet = (x, y, w, h) => [[x - w / 2, y], [x - w / 2, y - h * 0.6], ...curve([[x - w / 2, y - h * 0.6], [x - w * 0.34, y - h * 0.84], [x, y - h]], 3).slice(1), ...curve([[x, y - h], [x + w * 0.34, y - h * 0.84], [x + w / 2, y - h * 0.6]], 3).slice(1), [x + w / 2, y]];
/** kind: spire, lantern (a glass room under a needle), belfry (an open arch with a bell in it), broken, hall (a steep long roof). half: how wide at the foot. top: how high. */
function tower(p, x, kind, half, top, c, seed, windows, order) {
  const r = dice(seed), foot = 5, see = (y, w, many, tall) => { for (let k = 0; k < many; k++) { const u = x + (k - (many - 1) / 2) * w * 1.15 / many, wide = Math.min(0.17, w * 0.62 / many); windows.push({ x: u, y, w: wide, h: tall, order, c }); } };
  if (kind === 'hall') { // A steep hipped roof with a fleche on it.
    const eave = top * 0.42, w = half; part(p, [[x - w, foot], [x - w * 0.97, -eave], [x + w * 0.97, -eave], [x + w, foot]], c, { x, half: w }); part(p, curve([[x - w * 1.12, -eave + 0.06], [x - w * 0.55, -eave - (top - eave) * 0.42], [x - w * 0.12, -top * 0.98], [x + 0.02, -top], [x + w * 0.16, -top * 0.97], [x + w * 0.6, -eave - (top - eave) * 0.4], [x + w * 1.12, -eave + 0.06]], 4), times(c, 0.94), { x, half: w, edge: 0.55 }); spire(p, x + w * 0.05, -top * 0.93, 0.13, 0.85, times(c, 0.94)); for (const s of [-0.5, 0.45]) spire(p, x + s * w * 1.9, -eave * 0.9, 0.09, 0.62, c); see(-eave * 0.32, w * 1.5, 4, 0.42); return; }
  const tiers = kind === 'broken' ? 2 : 2 + (r() > 0.45 ? 1 : 0), body = top * (kind === 'spire' ? 0.62 : kind === 'broken' ? 0.98 : 0.66); let y = foot, w = half;
  for (let k = 0; k < tiers; k++) {
    const next = -body * [0.45 + 0.1 * r(), tiers === 2 ? 1 : 0.78, 1][k], last = k === tiers - 1, up = w * 0.95;
    if (kind === 'broken' && last) { const s = r() > 0.5 ? 1 : -1; part(p, [[x - w, y], [x - up, next + (s > 0 ? 0.1 : 1.25)], [x - up * 0.62, next + (s > 0 ? -0.2 : 0.85)], [x - up * 0.35, next + (s > 0 ? 0.35 : 0.95)], [x + up * 0.05, next + 0.42], [x + up * 0.3, next + (s > 0 ? 0.95 : 0.2)], [x + up * 0.66, next + (s > 0 ? 0.8 : -0.22)], [x + up, next + (s > 0 ? 1.3 : 0.12)], [x + w, y]], c, { x, half: w }); for (const [u, h] of [[-0.3, 0.55], [0.34, 0.42]]) p.lay(p.line([[x + u * w, next + 0.7], [x + u * w * 1.05, next + 0.35 - h]], 0.03), c); see(next + 1.75, w, 2, 0.36); return; }
    part(p, [[x - w, y], [x - up, next], [x + up, next], [x + w, y]], c, { x, half: w }); // The stage, and the sloped skirt under the next one.
    part(p, [[x - up, next + 0.3], [x - up * 1.22, next + 0.03], [x - up * 1.1, next - 0.07], [x, next - 0.14], [x + up * 1.1, next - 0.07], [x + up * 1.22, next + 0.03], [x + up, next + 0.3]], times(c, 0.96), { x, half: w });
    if (!last || kind === 'spire') for (const s of [-1, 1]) spire(p, x + s * up * 1.08, next + 0.02, Math.max(0.05, w * 0.15), 0.45 + 0.55 * w, c);
    const tall = Math.min(0.5, w * 0.75); see(next + 0.62 + tall * 0.6 + 0.3 * r(), w * 1.3, w > 0.5 ? 3 : w > 0.32 ? 2 : 1, tall); if (y < foot) for (const s of [-0.36, 0.36]) if (w > 0.42) p.lay(p.line([[x + s * w * 1.7, y - 0.15], [x + s * w * 1.66, next + 0.4]], 0.03), times(c, 0.86), 0.7);
    y = next - 0.05; w *= last ? 1 : 0.72;
  }
  const rest = top + y; // What is left for its head; y is negative here.
  if (kind === 'spire') spire(p, x, y, w * 1.02, rest, times(c, 0.95));
  if (kind === 'lantern') { const h = rest * 0.4, g = w * 0.78; for (const s of [-1, -0.33, 0.33, 1]) p.lay(p.line([[x + s * g, y + 0.05], [x + s * g * 0.86, y - h]], s % 1 ? 0.035 : 0.06), c); p.lay(p.area([[x - g, y], [x - g * 0.86, y - h], [x + g * 0.86, y - h], [x + g, y]]), times(c, 1.25), 0.62); windows.push({ x, y: y - h * 0.12, w: g * 0.62, h: h * 0.72, order, c, room: true }); part(p, curve([[x - g * 1.2, y - h + 0.05], [x - g * 0.6, y - h - 0.2], [x, y - h - 0.42], [x + g * 0.6, y - h - 0.2], [x + g * 1.2, y - h + 0.05]], 4), times(c, 0.95), { x, half: g }); spire(p, x, y - h - 0.25, g * 0.34, rest - h - 0.25, times(c, 0.95)); }
  if (kind === 'belfry') { const h = rest * 0.52, g = w * 0.98; const wall = [[x - g, y + 0.03], [x - g, y - h], [x, y - h - g * 0.35], [x + g, y - h], [x + g, y + 0.03]]; part(p, wall, c, { x, half: g }); p.cut(p.area(lancet(x, y, g * 1.12, h * 0.98)), 0.9); const b = g * 0.3, v = y - h * 0.24; p.lay(p.line([[x, v - b * 1.5], [x, y - h * 0.95]], 0.03), c).lay(p.area(curve([[x - b * 1.15, v], [x - b * 0.72, v - b * 0.7], [x - b * 0.5, v - b * 1.4], [x, v - b * 1.7], [x + b * 0.5, v - b * 1.4], [x + b * 0.72, v - b * 0.7], [x + b * 1.15, v], [x, v + b * 0.2]], 4, true)), c); spire(p, x, y - h + 0.06, g * 1.15, rest - h, times(c, 0.95)); for (const s of [-1, 1]) spire(p, x + s * g, y - h + 0.04, 0.07, 0.5, c); }
}
/** A thin arch that leaps from a high tower to a lower one. */
const leap = (p, [x0, y0], [x1, y1], c) => { const l = curve([[x0, y0], [mix(x0, x1, 0.4), mix(y0, y1, 0.16)], [mix(x0, x1, 0.8), mix(y0, y1, 0.58)], [x1, y1]], 6); p.lay(p.line(l, 0.07), c); p.lay(p.line(l.map(([x, y]) => [x, y + 0.2]), 0.03), c, 0.9); for (let k = 2; k < l.length - 1; k += 3) p.lay(p.line([l[k], [l[k][0], l[k][1] + 0.2]], 0.026), c, 0.9); };
/** The foot fades away, so that no lower end is ever seen. */
const foot = (p, q, from) => { for (let i = 0; i < p.a.length; i++) { const y = (Math.floor(i / p.wide) + 0.5) / p.per - p.oy / p.per, k = smooth(q.below, q.below - from, y); if (k < 1) { p.a[i] *= k; for (let c = 0; c < 3; c++) p.rgb[i * 3 + c] *= k; } } return p; };

// ---------------------------------------------------------------- The layers
/** Set out by hand: groups that lean together, and low gaps between them where the clock and the wave are seen. */
const CITY = [[13.9, 'spire', 0.4, 3.7], [3.1, 'spire', 0.52, 4.1], [21.4, 'hall', 1.15, 2.7], [26.3, 'lantern', 0.42, 4.2], [36.9, 'spire', 0.36, 3.3], [45.9, 'lantern', 0.4, 4.3], [9.6, 'hall', 1.05, 2.5], [18.9, 'lantern', 0.5, 5], [32.6, 'belfry', 0.62, 4.7], [41.6, 'broken', 0.66, 4.3], [5, 'spire', 0.78, 6.9], [15.9, 'belfry', 0.85, 6.3], [30, 'lantern', 0.8, 6.8], [39.3, 'spire', 0.7, 5.7], [44, 'spire', 0.74, 6.4], [7.4, 'lantern', 0.58, 5.2], [27.9, 'broken', 0.6, 4.9], [24, 'spire', 0.44, 3.4], [34.7, 'hall', 1, 2.3], [11.8, 'broken', 0.42, 2.9], [0.6, 'hall', 0.95, 2.8]];
let windows = [];
const lit = w => !w.room && w.y < -2 && hash(Math.round(w.x * 7), Math.round(w.y * 9), 782) < 0.2 || w.room && hash(Math.round(w.x * 7), 1, 783) < 0.5;
const layers = {
  sky(q) { const p = new Canvas(...q.size, 1); return p.cover((x, y) => { const t = y / q.size[1]; return blend(C.top, C.low, smooth(0, 0.8, t) * 0.6 + 0.4 * clamp(t / 0.8)); }); },
  mist(q) { const p = new Canvas(...q.size, 1); p.cover(() => C.mist); for (let i = 0; i < p.a.length; i++) { const k = smooth(0, 0.82, (Math.floor(i / 4) + 0.5) / q.size[1]); p.a[i] = k; for (let c = 0; c < 3; c++) p.rgb[i * 3 + c] *= k; } return p; },
  'city-far'(q, p) { const none = []; for (let k = 0; k < 25; k++) { const r = dice(900 + k), x = (k + 0.7 * r()) * q.wide / 25, group = 0.5 + 0.5 * Math.sin(x / q.wide * Math.PI * 6 + 1); tower(p, x, ['spire', 'spire', 'lantern', 'spire', 'belfry'][Math.floor(r() * 5)], 0.22 + 0.24 * r(), 3 + 4.6 * clamp(group * 0.75 + 0.35 * r() - 0.05), times(C.far, 0.95 + 0.1 * r()), 950 + k, none, k); } for (const w of none) if (!w.room) p.lay(p.area(lancet(w.x, w.y, w.w, w.h)), times(C.far, 0.84), 0.8); return foot(p, q, 0.9); },
  city(q, p) { windows = []; CITY.forEach(([x, kind, half, top], k) => tower(p, x, kind, half, top, times(C.city, 0.93 + 0.12 * hash(k, 3, 784)), 60 + k, windows, k)); leap(p, [5.55, -3.6], [7.1, -2.5], C.city); leap(p, [29.5, -3.5], [28.3, -2.7], C.city); leap(p, [16.5, -3.2], [18.6, -2.2], C.city); leap(p, [43.4, -3.5], [42.1, -2.5], C.city); for (const w of seen()) if (!w.room) p.lay(p.area(lancet(w.x, w.y, w.w, w.h)), times(w.c, 0.74), 0.9); return foot(p, q, 1.4); },
  'city-lights'(q, p) { if (!windows.length) layers.city(VIEW.find(l => l.name === 'city'), paper('city')); for (const w of seen().filter(lit)) { p.lay(p.halo(w.x, w.y - w.h * 0.45, w.room ? 0.42 : 0.3), C.window, 0.2); p.lay(p.area(lancet(w.x, w.y, w.w * (w.room ? 0.8 : 1), w.h)), C.window, w.room ? 0.62 : 0.9); } return p.blur(0.6); },
  roofs(q, p) { const n = 28; for (const back of [0, 1]) for (let k = back; k < n; k += 2) roof(p, q, k, n); return foot(p, q, 0.5); }
};
/** Windows that no later tower hides. */
const seen = () => windows.filter(w => !CITY.some(([x, , half, top], k) => k > w.order && [-48, 0, 48].some(d => Math.abs(w.x - x - d) < half * 1.35 + w.w && w.y > -top)));
/** A house close by, seen over its neighbours: a gable that looks at you, a steep hipped roof, or a round turret. With chimneys, dormers, and now and then the hand of a clock as a vane. */
function roof(p, q, k, n) {
  const r = dice(300 + k), back = k % 2 === 0, x = (Math.floor(k / 2) + (back ? 0.55 : 0.05) + 0.25 * r()) * q.wide / (n / 2), kind = ['gable', 'hip', 'gable', 'hip', 'turret', 'gable', 'hip'][(k * 3 + 1) % 7], w = kind === 'turret' ? 0.6 + 0.15 * r() : 1.05 + 0.5 * r(), top = back ? 2.6 + 1 * r() : 1.7 + 0.9 * r(), c = times(C.roofs, back ? 1.16 : 0.94);
  const slope = kind === 'gable' ? 1.35 + 0.25 * r() : 1.5 + 0.3 * r(), eave = top - w * slope, lean = (r() - 0.5) * 0.12 * w, peak = x + lean, wall = times(c, 0.9);
  const chimney = (u, h, s) => { const cx = x + u * w, y = -(eave + (1 - Math.abs(u)) * w * slope); part(p, [[cx - s, y + 0.8], [cx - s * 0.88, y - h], [cx + s * 0.88, y - h - 0.05], [cx + s, y + 0.8]], times(c, 0.97), { x: cx, half: s }); part(p, [[cx - s * 1.16, y - h + 0.12], [cx - s * 1.22, y - h], [cx + s * 1.22, y - h - 0.05], [cx + s * 1.16, y - h + 0.09]], c, { x: cx, half: s }); for (const [d, up] of [[-0.55, 0.2], [0.05, 0.15], [0.6, 0.24]]) p.lay(p.area([[cx + (d - 0.22) * s, y - h], [cx + (d - 0.17) * s, y - h - up], [cx + (d + 0.17) * s, y - h - up - 0.02], [cx + (d + 0.22) * s, y - h]]), c); };
  if (kind !== 'turret') { const side = r() > 0.5 ? 1 : -1; if (r() > 0.2) chimney(side * (0.4 + 0.2 * r()), 0.5 + 0.35 * r(), 0.19 + 0.06 * r()); if (r() > 0.55) chimney(-side * (0.3 + 0.2 * r()), 0.4 + 0.3 * r(), 0.14); }
  if (kind === 'gable') { // The wall under the roof, and the roof's two boards that stand out over it.
    const face = [[x - w * 0.9, 3], [x - w * 0.9, -eave], [peak, -top + 0.12], [x + w * 0.9, -eave], [x + w * 0.9, 3]]; part(p, face, wall, { x, half: w }); const inside = p.area(face); for (const [u, h] of [[-0.52, 0.12], [0.02, 0.62], [0.55, 0.1]]) p.lay(p.line([[x + u * w, 1], [x + u * w * 0.98, -eave - h * w]], 0.045), times(wall, 0.8), 0.75, inside); // Its beams.
    p.lay(p.line([[x - w * 0.5, -eave + 0.3], [x, -eave - w * 0.42]], 0.045), times(wall, 0.8), 0.75, inside).lay(p.line([[x + w * 0.52, -eave + 0.28], [x + 0.02, -eave - w * 0.44]], 0.045), times(wall, 0.8), 0.75, inside); p.lay(p.area(lancet(peak * 0.5 + x * 0.5, -eave - w * 0.5, 0.2, 0.46)), times(wall, 0.68)); for (const u of [-0.3, 0.28]) p.lay(p.area(lancet(x + u * w, -eave + 0.75, 0.24, 0.55)), times(wall, 0.7));
    for (const s of [-1, 1]) { const low = [x + s * w * 1.16, -eave + 0.3]; p.lay(p.line([low, [mix(low[0], peak, 0.5), mix(low[1], -top, 0.5) + 0.03], [peak, -top]], 0.17), times(c, s < 0 ? 1.08 : 0.84)); if (s < 0) p.lay(p.line([[low[0] - 0.02, low[1] - 0.06], [peak - 0.05, -top - 0.03]], 0.045), blend(c, C.mist, 0.7), 0.45); }
    p.lay(p.line([[peak, -top + 0.1], [peak, -top - 0.34]], t => 0.09 * (1 - t) + 0.025), c);
  } else if (kind === 'hip') {
    part(p, [[x - w * 0.92, 3], [x - w * 0.92, -eave], [x + w * 0.92, -eave], [x + w * 0.92, 3]], wall, { x, half: w }); const loop = [[x - w * 1.16, -eave + 0.16], [x - w * 0.96, -eave - 0.14], [peak - 0.24, -top + 0.05], [peak - 0.1, -top - 0.02], [peak + 0.16, -top + 0.06], [peak + 0.3, -top + 0.2], [x + w * 0.96, -eave - 0.14], [x + w * 1.16, -eave + 0.16]], face = p.area(loop); part(p, loop, c, { x, half: w, edge: 0.6 });
    p.lay(p.line([[peak + 0.2, -top + 0.1], [x + w * 0.5, -eave + 0.1]], 0.04), times(c, 0.8), 0.7, face); for (let m = 0; m < 26; m++) { const t = r(), y = mix(-eave, -top, t), u = x + (r() - 0.5) * 2 * w * (1 - t); p.lay(p.line([[u, y], [u + 0.13 + 0.12 * r(), y + 0.015]], 0.026), times(c, r() > 0.5 ? 0.84 : 1.13), 0.6, face); }
    const u = x - w * (0.18 + 0.2 * r()), y = -eave - 0.22, s = 0.22; part(p, [[u - s, y], [u - s, y - 0.38], [u + s, y - 0.38], [u + s, y]], wall, { x: u, half: s }); p.lay(p.area(lancet(u, y - 0.03, 0.2, 0.38)), times(c, 0.68)); part(p, [[u - s * 1.35, y - 0.32], [u, y - 0.82], [u + s * 1.35, y - 0.32]], times(c, 1.05), { x: u, half: s, edge: 0.6 }); p.lay(p.line([[peak - 0.05, -top], [peak - 0.05, -top - 0.36]], t => 0.07 * (1 - t) + 0.022), c);
  } else { part(p, [[x - w, 3], [x - w * 0.95, -eave - 0.1], [x + w * 0.95, -eave - 0.1], [x + w, 3]], wall, { x, half: w }); spire(p, x, -eave + 0.05, w * 1.24, top - eave, c); for (const u of [-0.42, 0.36]) p.lay(p.area(lancet(x + u * w, -eave + 0.72, 0.2, 0.55)), times(wall, 0.68)); }
  if (r() > 0.6 && kind !== 'turret') { const y = -top - 0.3; p.lay(p.area([[peak - 0.24, y + 0.07], [peak + 0.05, y - 0.05], [peak + 0.34, y - 0.14], [peak + 0.08, y + 0.04]]), c); } // The hand of a clock.
}

// ---------------------------------------------------------------- Put together from the files
/** The view as the game lays it: every layer goes along with the camera by its share. Gives a function of a place in Blocks, y down, counted from the upper left of the picture. */
export function behind([cx, cy], { dim = false, middle = 200, street = 80, wide = 25, high = 14 } = {}) {
  const all = Object.fromEntries(VIEW.map(q => [q.name, { ...q, picture: open(join(here, `view-${q.name}.png`), 1) }])), less = dim ? [0.27, 0.32, 0.42] : [1, 1, 1], s = [0, 0, 0, 0], up = cy - street - 5;
  /** Reads a picture softly between its pixels. Colour is weighed by how solid each pixel is. */
  const read = (p, x, y, round) => { const u = x - 0.5, v = y - 0.5, x0 = Math.floor(u), y0 = Math.floor(v); s[0] = s[1] = s[2] = s[3] = 0; const c = [0, 0, 0, 0]; for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) { let a = x0 + i, b = y0 + j; if (round) a = ((a % p.width) + p.width) % p.width; else a = Math.min(p.width - 1, Math.max(0, a)); if (b < 0 || b >= p.height) { if (!round) b = b < 0 ? 0 : p.height - 1; else continue; } const w = (i ? u - x0 : 1 - u + x0) * (j ? v - y0 : 1 - v + y0); p.at(a, b, c); for (let k = 0; k < 3; k++) s[k] += c[k] * c[3] * w; s[3] += c[3] * w; } };
  const over = (c, by, own) => { for (let k = 0; k < 3; k++) c[k] = c[k] * (1 - s[3] * by) + s[k] * by * (own ? 1 : less[k]); };
  const layer = (c, x, h, name, own) => { const q = all[name], f = q.follows; read(q.picture, (x - (middle + (cx - middle) * f)) * q.per, (q.high - q.below - (h - street - up * f)) * q.per, true); over(c, 1, own); };
  /** top: how high over the street it begins, seen from the street. with: the layer it moves with. */
  const mist = (c, h, top, by, name) => { const y = (street + top + up * all[name].follows - h) / all.mist.high * all.mist.picture.height; if (y > 0) { read(all.mist.picture, 2, Math.min(y, all.mist.picture.height - 0.5), false); over(c, by); } };
  return (px, py, c) => { const x = cx - wide / 2 + px, h = cy + high / 2 - py; c[0] = c[1] = c[2] = 0; read(all.sky.picture, 2, py / high * all.sky.picture.height, false); over(c, 1); mist(c, h, 4.5, 0.5, 'city-far'); layer(c, x, h, 'city-far'); mist(c, h, 4, 0.45, 'city'); layer(c, x, h, 'city'); layer(c, x, h, 'city-lights', true); mist(c, h, 3.5, 0.5, 'roofs'); layer(c, x, h, 'roofs'); mist(c, h, 1.9, 0.6, 'roofs'); };
}

// ---------------------------------------------------------------- To files
const paper = name => { const q = VIEW.find(l => l.name === name); return new Canvas(q.wide * q.per, q.high * q.per, q.per, { y: q.high - q.below, wrap: 'x' }); };
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const only = process.argv.slice(2);
  for (const q of VIEW) { if (!layers[q.name] || only.length && !only.includes(q.name)) continue; const p = layers[q.name](q, q.size ? null : paper(q.name)); if (q.soft) p.blur(q.soft * q.per); writePng(join(here, `view-${q.name}.png`), p.picture(1)); say(q.name); }
  writeFileSync(join(here, 'view.json'), JSON.stringify(VIEW, null, 1) + '\n');
}
