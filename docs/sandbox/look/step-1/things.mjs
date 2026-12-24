// How every single thing is painted, for stands, icons and Mobs. As the Lantern Spirits: dark shapes, two tones, a few hair-thin lights.
// No dark line goes round a single part. Parts are told apart by tone, by a thin pale edge and by the shadow they throw on what lies under them.
// Only the whole thing has a dark line, thin and uneven, and it is gone where light from the upper left hits the edge: contour(), called last.
import { blend, clamp, curve, light, mix, noise, smooth } from '../brush.mjs';
import { C, PALE } from '../cave.mjs';
import { BRASS, BRASS_LIT } from './ground.mjs';

export const times = (c, k) => c.map(v => v * k), INK = times(C.abyss, 0.8), TAU = Math.PI * 2;
export const WOOD = light('#5f574c'), DARK_WOOD = light('#433e38'), IRON = light('#3d484e'), CANVAS = light('#3b4d51'), LINEN = light('#8f8a7d'), CLAY = light('#6d655a'), SLATE = light('#566168'), GLASS = light('#93a5a4');
export const FLAME = light('#ffd98f'), CORE = light('#fff2cf'), COOL = light('#eef3ea');

export const box = (l, t, r, b) => [[l, t], [r, t], [r, b], [l, b]];
export const arc = (x, y, rx, ry, a, b, many = 14) => Array.from({ length: many + 1 }, (_, k) => { const t = mix(a, b, k / many) * TAU; return [x + Math.cos(t) * rx, y + Math.sin(t) * ry]; });
export const oval = (x, y, rx, ry = rx, many = 22) => arc(x, y, rx, ry, 0, 1, many).slice(0, -1);
/** A box with worn corners, each worn a little differently. */
export const soft = (l, t, r, b, q) => { const n = k => q * (0.35 + 0.5 * Math.abs(Math.sin((l + r * 3 + t * 7) * 13 + k * 2.4))); return [[l, t + n(1)], [l + n(2), t], [r - n(3), t], [r, t + n(4)], [r, b - n(5)], [r - n(6), b], [l + n(7), b], [l, b - n(8)]]; };
/** The same shape on the other side as well: points from top to bottom, x counted from the middle. */
export const both = (pts, x = 0) => [...pts.map(([u, v]) => [x + u, v]), ...pts.slice().reverse().map(([u, v]) => [x - u, v])];
export const turned = (pts, a, x = 0, y = 0) => pts.map(([u, v]) => [x + (u - x) * Math.cos(a) - (v - y) * Math.sin(a), y + (u - x) * Math.sin(a) + (v - y) * Math.cos(a)]);
/** Old wood: a few long dark grains, and tone that changes slowly along them. up: they run upwards. */
export const grain = (seed, up = false) => (x, y) => { const [u, v] = up ? [y, x] : [x, y], line = noise(u * 0.55 + seed * 9.3, v * 13 + seed * 3.1, 740); return (1 + 0.16 * noise(u * 1.1 + seed * 5, v * 5, 741)) * (1 - 0.42 * smooth(0.07, 0.015, Math.abs(line))); };
export const rough = seed => (x, y) => 1 + 0.13 * noise(x * 6 + seed * 7, y * 6, 742) + 0.07 * noise(x * 19, y * 19 + seed, 743);
/** What lies on the paper so far, as a stamp that a shadow stays inside of. */
const under = p => ({ x: 0, y: 0, w: p.wide, h: p.high, a: p.a.slice() });
/** c: its colour. o: 0 if it throws no shadow. rim: how clear its lit edge is. deep: how much darker its dark side is. skin: what its surface does to the colour. */
/** p.hair: how much thicker the thin lights are, for pictures that are shown small. */
export function put(p, loop, c, { o = 1, rim = 0.5, deep = 0.42, skin, holes = [] } = {}) {
  const xs = loop.map(q => q[0]), ys = loop.map(q => q[1]), l = Math.min(...xs), r = Math.max(...xs), t = Math.min(...ys), b = Math.max(...ys), w = r - l || 1, h = b - t || 1, k = Math.min(0.02, Math.min(w, h) * 0.18);
  if (o) { const on = under(p); p.lay(p.area(loop.map(([x, y]) => [x + k, y + k * 1.4])), INK, 0.5, on).lay(p.line([...loop, loop[0]].map(([x, y]) => [x + k * 0.5, y + k * 0.6]), 0.022), INK, 0.5, on); }
  const face = p.area(loop, ...holes), [u, v] = w > h * 1.8 ? [0.12, 0.95] : h > w * 1.8 ? [0.95, 0.1] : [0.5, 0.6]; // The dark side: below on what lies, at the right on what stands.
  p.lay(face, (x, y) => { const d = u * (x - l) / w + v * (y - t) / h + 0.05 * noise(x * 7, y * 7, 744); return times(c, mix(1.14, 1.14 - deep * 1.25, smooth(0.5, 0.66, d)) * (skin ? skin(x, y) : 1)); });
  const n = loop.length, way = Math.sign(loop.reduce((s, [x, y], i) => { const [q, z] = loop[(i + 1) % n]; return s + x * z - q * y; }, 0)), lit = loop.map((q, i) => { const s = loop[(i + 1) % n], dx = s[0] - q[0], dy = s[1] - q[1], d = Math.hypot(dx, dy) || 1; return way * (dy * -0.5 - dx * -0.87) / d > 0.3; });
  if (rim) { // Hair-thin, and it runs out at both ends.
    const start = lit.findIndex((v, i) => v && !lit[(i + n - 1) % n]), hair = run => { const all = run.flatMap((q, i) => i === run.length - 1 ? [q] : Array.from({ length: 5 }, (_, k) => [mix(q[0], run[i + 1][0], k / 5), mix(q[1], run[i + 1][1], k / 5)])); p.lay(p.line(all, s => 0.026 * (p.hair ?? 1) * (0.35 + 0.65 * Math.sin(Math.PI * clamp(s * 1.15 + 0.06)) ** 0.5)), (x, y) => blend(c, PALE, 0.5 + 0.25 * noise(x * 5, y * 5, 745)), rim * 1.25, face); };
    if (start < 0) { if (lit[0]) hair([...loop, loop[0]]); } else for (let i = 0, run = []; i <= n; i++) { const k = (start + i) % n; if (i < n && lit[k]) { if (!run.length) run.push(loop[k]); run.push(loop[(k + 1) % n]); } else if (run.length) { hair(run); run = []; } }
  }
  return face;
}
/** A bar or a rope: dark, with a lighter side towards the light. */
export const bar = (p, pts, wide, c, { o = 1, rim = 0.45 } = {}) => { const w = typeof wide === 'function' ? wide : () => wide, m = w(0.5); if (o) p.lay(p.line(pts.map(([x, y]) => [x + 0.012, y + 0.016]), t => w(t) + 0.016), INK, 0.5, under(p)); p.lay(p.line(pts, w), times(c, 0.66)); p.lay(p.line(pts.map(([x, y]) => [x - 0.16 * m, y - 0.17 * m]), t => w(t) * 0.6), times(c, 1.12)); if (rim) p.lay(p.line(pts.map(([x, y]) => [x - 0.3 * m, y - 0.32 * m]), t => Math.min(0.013, w(t) * 0.2) + 0.004), blend(c, PALE, 0.6), rim); };
export const knob = (p, x, y, r, c = BRASS) => { p.lay(p.dot(x + 0.008, y + 0.012, r + 0.006), INK, 0.6, under(p)); p.lay(p.dot(x, y, r), times(c, 0.55)).lay(p.dot(x - r * 0.14, y - r * 0.16, r * 0.76), times(c, 1.1)).lay(p.dot(x - r * 0.36, y - r * 0.4, r * 0.2), BRASS_LIT, 0.85); };
export const seam = (p, pts, c = INK, w = 0.018, much = 0.6) => p.lay(p.line(pts, t => w * 0.8 * (0.55 + 0.45 * Math.sin(Math.PI * clamp(t, 0.05, 0.95)))), c, much);
export const stitches = (p, [a, b], many, c) => { for (let k = 0; k < many; k++) { const at = t => [mix(a[0], b[0], t), mix(a[1], b[1], t)]; p.lay(p.line([at((k + 0.2) / many), at((k + 0.65) / many)], 0.014), c, 0.7); } };
/** The dark line round the whole thing: about 0.02 wide at the lower right, uneven, none where the light hits. */
export function contour(p) {
  const { wide, high, per, a } = p, R = Math.ceil(0.034 * per), old = a.slice(), at = (x, y) => x < 0 || y < 0 || x >= wide || y >= high ? 0 : old[y * wide + x];
  for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
    const i = y * wide + x; if (old[i] > 0.97) continue; let near = 1e9, sx = 0, sy = 0, sum = 0;
    for (let v = -R; v <= R; v++) for (let u = -R; u <= R; u++) { const q = at(x + u, y + v); if (q < 0.5) continue; const d = Math.hypot(u, v); if (d > R) continue; near = Math.min(near, d); sx += u * q; sy += v * q; sum += q; }
    if (!sum) continue; const long = Math.hypot(sx, sy) || 1, lit = (sx * 0.5 + sy * 0.87) / long; // The thing lies at the lower right of this place: here the light hits.
    const width = per * 0.024 * clamp(1 - smooth(-0.1, 0.75, lit)) * (0.8 + 0.45 * noise(x / per * 4, y / per * 4, 746)), much = clamp(width - near + 1) * (width > 0.4 ? 1 : 0); if (much <= 0) continue;
    const add = (1 - old[i]) * much; for (let k = 0; k < 3; k++) p.rgb[i * 3 + k] += INK[k] * add; a[i] += add;
  }
}
/** A flame that stands on x, y. s: how large. */
export const flame = (p, x, y, s, core = CORE, outer = FLAME) => { const f = q => curve([[x, y], [x - 0.075 * s * q, y - 0.06 * s], [x - 0.05 * s * q, y - 0.15 * s * q], [x + 0.012 * s, y - 0.29 * s * q], [x + 0.055 * s * q, y - 0.15 * s * q], [x + 0.075 * s * q, y - 0.06 * s]], 5, true); p.lay(p.area(f(1)), outer, 0.95).lay(p.area(f(0.62)), core); };
