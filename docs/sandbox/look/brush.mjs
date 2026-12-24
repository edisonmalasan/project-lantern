// Small drawing tools for paint.mjs, in plain Node: no browser and no Unity. Colours are kept in real light (linear).
// Places are given in Blocks; one Block is B pixels.
import { toLinear } from '../../design-system/tools/sheet.mjs';

export const B = 60, W = 32 * B, H = 18 * B, N = W * H;
export const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v;
export const mix = (a, b, t) => a + (b - a) * t;
export const smooth = (a, b, v) => { const t = clamp((v - a) / (b - a)); return t * t * (3 - 2 * t); };
export const light = hex => [1, 3, 5].map(i => toLinear(parseInt(hex.slice(i, i + 2), 16) / 255));
export const blend = (a, b, t) => [0, 1, 2].map(k => mix(a[k], b[k], t));

/** The same number from 0 to 1 every time for the same place. */
export function hash(x, y = 0, s = 0) {
  let h = Math.imul(x | 0, 374761393) ^ Math.imul(y | 0, 668265263) ^ Math.imul(s | 0, 1274126177) ^ 0x5bd1e995;
  h = Math.imul(h ^ h >>> 15, 2246822519); h = Math.imul(h ^ h >>> 13, 3266489917);
  return ((h ^ h >>> 16) >>> 0) / 4294967296;
}
/** Smooth hills and valleys from -1 to 1, about one to a unit. */
export function noise(x, y, s = 0) {
  const ix = Math.floor(x), iy = Math.floor(y), fx = x - ix, fy = y - iy, u = fx * fx * fx * (fx * (fx * 6 - 15) + 10), v = fy * fy * fy * (fy * (fy * 6 - 15) + 10);
  return 2 * mix(mix(hash(ix, iy, s), hash(ix + 1, iy, s), u), mix(hash(ix, iy + 1, s), hash(ix + 1, iy + 1, s), u), v) - 1;
}
export const hills = (x, y, s = 0) => (noise(x, y, s) * 4 + noise(x * 2.03 + 7, y * 2.03, s + 1) * 2 + noise(x * 4.1, y * 4.1 + 3, s + 2)) / 7;

/** A colour for every pixel, painted from back to front. */
export class Sheet {
  constructor() { this.rgb = new Float32Array(N * 3); }
  put(i, c, a) { const q = this.rgb; i *= 3; for (let k = 0; k < 3; k++) q[i + k] += (c[k] - q[i + k]) * a; }
  add(i, c, a) { const q = this.rgb; i *= 3; for (let k = 0; k < 3; k++) q[i + k] += c[k] * a; }
}

// How much of each pixel the shape being drawn covers. One shape is one stamp, so that it never darkens itself where it overlaps.
const cover = new Float32Array(N), touched = new Int32Array(N);
let count = 0;
const touch = (i, a) => { if (a <= 0) return; if (cover[i] === 0) touched[count++] = i; if (a > cover[i]) cover[i] = a; };
/** Ends a shape: calls use(pixel, how much is covered) for each pixel of it. */
export function lift(use) { for (let n = 0; n < count; n++) { const i = touched[n], a = cover[i]; cover[i] = 0; use(i, Math.min(1, a)); } count = 0; }

/** The inside of closed outlines. A second outline inside the first is a hole. */
export function area(loops) {
  let top = 1e9, low = -1e9;
  for (const l of loops) for (const [, y] of l) { top = Math.min(top, y); low = Math.max(low, y); }
  const rows = 4, sum = new Float32Array(W);
  for (let y = Math.max(0, Math.floor(top * B)); y < Math.min(H, Math.ceil(low * B)); y++) {
    sum.fill(0);
    for (let r = 0; r < rows; r++) {
      const at = (y + (r + 0.5) / rows) / B, cuts = [];
      for (const l of loops) for (let i = 0, j = l.length - 1; i < l.length; j = i++) if (l[i][1] > at !== l[j][1] > at) cuts.push(l[i][0] + (at - l[i][1]) / (l[j][1] - l[i][1]) * (l[j][0] - l[i][0]));
      cuts.sort((a, b) => a - b);
      for (let c = 0; c + 1 < cuts.length; c += 2) {
        const a = clamp(cuts[c] * B, 0, W), b = clamp(cuts[c + 1] * B, 0, W);
        for (let x = Math.floor(a); x < Math.min(W, Math.ceil(b)); x++) sum[x] += Math.max(0, Math.min(b, x + 1) - Math.max(a, x)) / rows;
      }
    }
    for (let x = 0; x < W; x++) if (sum[x] > 0) touch(y * W + x, sum[x]);
  }
}
/** A pen line through points. wide: in pixels, or a function of how far along it is (0 to 1). */
export function pen(points, wide) {
  const w = typeof wide === 'function' ? wide : () => wide, last = points.length - 1;
  for (let n = 0; n < last; n++) {
    const [ax, ay] = [points[n][0] * B, points[n][1] * B], [bx, by] = [points[n + 1][0] * B, points[n + 1][1] * B], ra = w(n / last) / 2, rb = w((n + 1) / last) / 2;
    const dx = bx - ax, dy = by - ay, long = dx * dx + dy * dy || 1e-9, far = Math.max(ra, rb) + 1;
    for (let y = Math.max(0, Math.floor(Math.min(ay, by) - far)); y <= Math.min(H - 1, Math.max(ay, by) + far); y++) for (let x = Math.max(0, Math.floor(Math.min(ax, bx) - far)); x <= Math.min(W - 1, Math.max(ax, bx) + far); x++) {
      const px = x + 0.5 - ax, py = y + 0.5 - ay, t = clamp((px * dx + py * dy) / long), r = mix(ra, rb, t);
      const d = Math.hypot(px - dx * t, py - dy * t);
      // A line thinner than a pixel is a fainter line.
      touch(y * W + x, clamp(r - d + 0.5) * Math.min(1, r * 2));
    }
  }
}
export const dot = (x, y, r) => pen([[x, y], [x + 1e-4, y]], r * 2 * B);
/** Soft round light. */
export function halo(x, y, r) {
  const cx = x * B, cy = y * B, R = r * B;
  for (let j = Math.max(0, Math.floor(cy - R)); j < Math.min(H, cy + R); j++) for (let i = Math.max(0, Math.floor(cx - R)); i < Math.min(W, cx + R); i++) { const d = Math.hypot(i + 0.5 - cx, j + 0.5 - cy) / R; if (d < 1) touch(j * W + i, (1 - d) ** 2 * (1 + d) / 1); }
}
/** A smooth line through points. */
export function curve(points, each = 8, closed = false) {
  const out = [], n = points.length, at = i => closed ? points[(i + n) % n] : points[clamp(i, 0, n - 1)];
  for (let i = 0; i < (closed ? n : n - 1); i++) {
    const [a, b, c, d] = [at(i - 1), at(i), at(i + 1), at(i + 2)];
    for (let k = 0; k < each; k++) { const t = k / each; out.push([0, 1].map(q => 0.5 * (2 * b[q] + (c[q] - a[q]) * t + (2 * a[q] - 5 * b[q] + 4 * c[q] - d[q]) * t * t + (3 * b[q] - a[q] - 3 * c[q] + d[q]) * t * t * t))); }
  }
  if (!closed) out.push(points[n - 1]);
  return out;
}

/** For every pixel the nearest piece of the lines and how far away it is in Blocks, up to reach. */
export function nearest(pieces, reach) {
  const far = new Float32Array(N).fill(reach), who = new Int32Array(N).fill(-1), R = reach * B;
  pieces.forEach(([[ax, ay], [bx, by]], n) => {
    ax *= B; ay *= B; bx *= B; by *= B;
    const dx = bx - ax, dy = by - ay, long = dx * dx + dy * dy || 1e-9;
    for (let y = Math.max(0, Math.floor(Math.min(ay, by) - R)); y <= Math.min(H - 1, Math.max(ay, by) + R); y++) for (let x = Math.max(0, Math.floor(Math.min(ax, bx) - R)); x <= Math.min(W - 1, Math.max(ax, bx) + R); x++) {
      const px = x + 0.5 - ax, py = y + 0.5 - ay, t = clamp((px * dx + py * dy) / long), d = Math.hypot(px - dx * t, py - dy * t) / B, i = y * W + x;
      if (d < far[i]) { far[i] = d; who[i] = n; }
    }
  });
  return { far, who };
}

/** Lays part of a painted picture down. scale: Blocks for one of its pixels. use(pixel, colour, how clear). */
export function place(picture, part, { x, y, turn = 0, sx = 1, sy = 1, scale }, use, { B, W, H } = PAPER) {
  // Halve it until it is less than twice too large, so that no detail is lost in between.
  let w = part.width, h = part.height, k = scale * B * Math.max(Math.abs(sx), Math.abs(sy)), step = 1, d = new Float32Array(w * h * 4);
  for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const o = ((part.y + j) * picture.width + part.x + i) * 4, q = (j * w + i) * 4, a = picture.data[o + 3] / 255; d[q + 3] = a; for (let c = 0; c < 3; c++) d[q + c] = LINEAR[picture.data[o + c]] * a; }
  while (k * step * 2 <= 1.01 && w > 3 && h > 3) {
    const W2 = Math.ceil(w / 2), H2 = Math.ceil(h / 2), e = new Float32Array(W2 * H2 * 4);
    for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) for (let c = 0; c < 4; c++) e[((j >> 1) * W2 + (i >> 1)) * 4 + c] += d[(j * w + i) * 4 + c] / 4;
    d = e; w = W2; h = H2; step *= 2;
  }
  const a = turn * Math.PI / 180, cos = Math.cos(a), sin = Math.sin(a), ex = scale * sx * step, ey = scale * sy * step, hx = part.hingeX / step, hy = part.hingeY / step;
  const corners = [[-hx, -hy], [w - hx, -hy], [-hx, h - hy], [w - hx, h - hy]].map(([u, v]) => [x + u * ex * cos - v * ey * sin, y + u * ex * sin + v * ey * cos]);
  const xs = corners.map(c => c[0] * B), ys = corners.map(c => c[1] * B), c = [0, 0, 0];
  for (let j = Math.max(0, Math.floor(Math.min(...ys))); j < Math.min(H, Math.ceil(Math.max(...ys))); j++) for (let i = Math.max(0, Math.floor(Math.min(...xs))); i < Math.min(W, Math.ceil(Math.max(...xs))); i++) {
    const dx = (i + 0.5) / B - x, dy = (j + 0.5) / B - y, u = (dx * cos + dy * sin) / ex + hx - 0.5, v = (-dx * sin + dy * cos) / ey + hy - 0.5, u0 = Math.floor(u), v0 = Math.floor(v);
    let alpha = 0; c[0] = c[1] = c[2] = 0;
    for (let q = 0; q < 2; q++) for (let p = 0; p < 2; p++) {
      const m = u0 + p, n = v0 + q; if (m < 0 || n < 0 || m >= w || n >= h) continue;
      const o = (n * w + m) * 4, s = (p ? u - u0 : 1 - u + u0) * (q ? v - v0 : 1 - v + v0);
      alpha += d[o + 3] * s; for (let z = 0; z < 3; z++) c[z] += d[o + z] * s;
    }
    if (alpha > 0.002) use(j * W + i, [c[0] / alpha, c[1] / alpha, c[2] / alpha], alpha);
  }
}
const PAPER = { B, W, H }; // The paper of the pictures here. Those of step-1 are of other sizes.
const LINEAR = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255));
