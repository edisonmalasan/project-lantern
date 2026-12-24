// From a painting to parts for the game, in plain Node: cut out of magenta, made smaller, outline taken away where parts meet, tint matched to the master.
// How and why: docs/design-system/painted.md. Colours are real light, already multiplied with how solid a pixel is; the lightness of OKLab runs from 0 to 1 here.
import { readPng, toLinear, fromLinear } from './sheet.mjs';

export const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v, smooth = (a, b, v) => { const t = clamp((v - a) / (b - a)); return t * t * (3 - 2 * t); };
const LINEAR = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255));
export const lab = (r, g, b) => { const l = Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), m = Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), s = Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b); return [0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s, 1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s, 0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s]; };
export const unlab = ([l, a, b]) => { const p = (l + 0.3963377774 * a + 0.2158037573 * b) ** 3, q = (l - 0.1055613458 * a - 0.0638541728 * b) ** 3, r = (l - 0.0894841775 * a - 1.291485548 * b) ** 3; return [4.0767416621 * p - 3.3077115913 * q + 0.2309699292 * r, -1.2684380046 * p + 2.6097574011 * q - 0.3413193965 * r, -0.0041960863 * p - 0.7034186147 * q + 1.707614701 * r]; };
export const hexLab = hex => lab(...[1, 3, 5].map(i => toLinear(parseInt(hex.slice(i, i + 2), 16) / 255)));

export class Picture {
  constructor(w, h) { this.w = w; this.h = h; this.p = new Float32Array(w * h * 4); }
  /** The four numbers at a place between pixels, 0,0 is the corner of the first one. */
  at(x, y, out) {
    x -= 0.5; y -= 0.5; const i = Math.floor(x), j = Math.floor(y), a = x - i, b = y - j; out[0] = out[1] = out[2] = out[3] = 0;
    for (let q = 0; q < 2; q++) for (let k = 0; k < 2; k++) { const u = i + k, v = j + q; if (u < 0 || v < 0 || u >= this.w || v >= this.h) continue; const m = (k ? a : 1 - a) * (q ? b : 1 - b), o = (v * this.w + u) * 4; for (let c = 0; c < 4; c++) out[c] += this.p[o + c] * m; } return out;
  }
  /** A piece of it, made smaller by k. x, y: its upper left corner here. Every pixel is the mean of what it covers. */
  smaller(x, y, w, h, k) {
    const to = new Picture(w, h), n = Math.max(2, Math.ceil(1.6 / k)), c = [0, 0, 0, 0]; for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const o = (j * w + i) * 4; for (let v = 0; v < n; v++) for (let u = 0; u < n; u++) { this.at(x + (i + (u + 0.5) / n) / k, y + (j + (v + 0.5) / n) / k, c); for (let q = 0; q < 4; q++) to.p[o + q] += c[q] / n / n; } } return to;
  }
  /** As pixels of a file. Clear pixels take the colour of their neighbours, or a dark rim appears in the game. */
  bytes() {
    const { w, h, p } = this, data = Buffer.alloc(w * h * 4); let known = new Uint8Array(w * h);
    for (let i = 0; i < w * h; i++) { const a = clamp(p[i * 4 + 3]); data[i * 4 + 3] = Math.round(a * 255); if (data[i * 4 + 3] < 1) { data[i * 4 + 3] = 0; continue; } known[i] = 1; for (let k = 0; k < 3; k++) data[i * 4 + k] = Math.round(255 * fromLinear(clamp(p[i * 4 + k] / a))); }
    for (let pass = 0; pass < 4; pass++) { const next = known.slice(); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = y * w + x; if (known[i]) continue; const s = [0, 0, 0]; let m = 0; for (let v = -1; v <= 1; v++) for (let u = -1; u <= 1; u++) { const a = x + u, b = y + v, j = b * w + a; if (a < 0 || b < 0 || a >= w || b >= h || !known[j]) continue; m++; for (let k = 0; k < 3; k++) s[k] += data[j * 4 + k]; } if (m) { next[i] = 1; for (let k = 0; k < 3; k++) data[i * 4 + k] = Math.round(s[k] / m); } } known = next; }
    return { width: w, height: h, data };
  }
  static open(file) { const { width, height, data } = readPng(file), q = new Picture(width, height); for (let i = 0; i < width * height; i++) { const a = data[i * 4 + 3] / 255; q.p[i * 4 + 3] = a; for (let k = 0; k < 3; k++) q.p[i * 4 + k] = LINEAR[data[i * 4 + k]] * a; } return q; }
}

/**
 * Cuts a painting out of its magenta ground. The ground is not quite even, so its strength is taken from the picture's own rim.
 * How solid a pixel is follows from how much magenta is left in it. Half solid pixels take the colour of the solid ones beside them: no pink rim.
 */
export function cut(file, reach = 4) {
  const { width: w, height: h, data } = readPng(file), q = new Picture(w, h), p = q.p, much = i => Math.min(LINEAR[data[i * 4]], LINEAR[data[i * 4 + 2]]) - LINEAR[data[i * 4 + 1]], rim = []; for (let x = 0; x < w; x += 7) rim.push(much(x), much((h - 1) * w + x)); rim.sort((a, b) => a - b); const full = rim[Math.floor(rim.length * 0.1)] - 0.04;
  const solid = new Uint8Array(w * h); for (let i = 0; i < w * h; i++) { const a = 1 - clamp((much(i) - 0.015) / full); p[i * 4 + 3] = a < 0.03 ? 0 : a; if (a < 0.97) continue; solid[i] = 1; const c = [0, 1, 2].map(k => LINEAR[data[i * 4 + k]]), over = Math.max(0, Math.min(c[0], c[2]) - c[1]); p[i * 4] = c[0] - over; p[i * 4 + 1] = c[1]; p[i * 4 + 2] = c[2] - over; p[i * 4 + 3] = 1; }
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = y * w + x, a = p[i * 4 + 3]; if (solid[i] || !a) continue; const s = [0, 0, 0]; let m = 0; for (let r = 1; r <= reach && !m; r++) for (let v = -r; v <= r; v++) for (let u = -r; u <= r; u++) { const X = x + u, Y = y + v, j = Y * w + X; if (X < 0 || Y < 0 || X >= w || Y >= h || !solid[j]) continue; m++; for (let k = 0; k < 3; k++) s[k] += p[j * 4 + k]; } if (!m) { p[i * 4 + 3] = 0; continue; } for (let k = 0; k < 3; k++) p[i * 4 + k] = s[k] / m * a; }
  return q;
}
/** The part inside a box of a sheet, alone: only what hangs together with its largest piece, and a little air round it. */
export function alone(sheet, [l, t, r, b], air = 6) {
  l -= air; t -= air; r += air; b += air; const w = r - l, h = b - t, q = new Picture(w, h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const X = l + x, Y = t + y; if (X < 0 || Y < 0 || X >= sheet.w || Y >= sheet.h) continue; for (let k = 0; k < 4; k++) q.p[(y * w + x) * 4 + k] = sheet.p[(Y * sheet.w + X) * 4 + k]; }
  const of = new Int32Array(w * h), sizes = [0]; for (let i = 0; i < w * h; i++) { if (of[i] || q.p[i * 4 + 3] < 0.1) continue; const id = sizes.length, stack = [i]; let many = 0; of[i] = id; while (stack.length) { const j = stack.pop(), x = j % w, y = (j - x) / w; many++; for (let v = -1; v <= 1; v++) for (let u = -1; u <= 1; u++) { const X = x + u, Y = y + v, o = Y * w + X; if (X < 0 || Y < 0 || X >= w || Y >= h || of[o] || q.p[o * 4 + 3] < 0.1) continue; of[o] = id; stack.push(o); } } sizes.push(many); }
  const best = sizes.indexOf(Math.max(...sizes)); let cutOff = false; for (let i = 0; i < w * h; i++) { const x = i % w, y = (i - x) / w; if (of[i] !== best) q.p.fill(0, i * 4, i * 4 + 4); else if (!x || !y || x === w - 1 || y === h - 1) cutOff = true; } if (cutOff) throw new Error('A part is cut off by its box: ' + [l, t, r, b]);
  return q;
}
/** How far each pixel is from the painted outline (the dark blue-black line at the rim), in pixels. Inside dark lines do not count: only what hangs together with the outside. */
export function fromOutline(q) {
  const { w, h, p } = q, line = new Uint8Array(w * h), stack = []; const navy = i => { const a = p[i * 4 + 3]; if (a < 0.5) return true; const [L, , b] = lab(p[i * 4] / a, p[i * 4 + 1] / a, p[i * 4 + 2] / a); return L < 0.31 && b < 0.004; };
  for (let x = 0; x < w; x++) for (const i of [x, (h - 1) * w + x]) if (!line[i]) { line[i] = 1; stack.push(i); } for (let y = 0; y < h; y++) for (const i of [y * w, y * w + w - 1]) if (!line[i]) { line[i] = 1; stack.push(i); }
  while (stack.length) { const j = stack.pop(), x = j % w, y = (j - x) / w; for (const [u, v] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const X = x + u, Y = y + v, o = Y * w + X; if (X < 0 || Y < 0 || X >= w || Y >= h || line[o] || !navy(o)) continue; line[o] = 1; stack.push(o); } }
  const d = Float32Array.from(line, v => v ? 0 : 1e6), near = (i, x, y, u, v, c) => { const X = x + u, Y = y + v; if (X >= 0 && Y >= 0 && X < w && Y < h) d[i] = Math.min(d[i], d[Y * w + X] + c); };
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = y * w + x; near(i, x, y, -1, 0, 1); near(i, x, y, 0, -1, 1); near(i, x, y, -1, -1, 1.414); near(i, x, y, 1, -1, 1.414); } for (let y = h - 1; y >= 0; y--) for (let x = w - 1; x >= 0; x--) { const i = y * w + x; near(i, x, y, 1, 0, 1); near(i, x, y, 0, 1, 1); near(i, x, y, 1, 1, 1.414); near(i, x, y, -1, 1, 1.414); } return d;
}
/** Makes pixels clearer. much: a function of the place in the picture, 0 to 1, how much is left. */
export function thin(q, much) { for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) { const i = (y * q.w + x) * 4; if (!q.p[i + 3]) continue; const m = clamp(much(x + 0.5, y + 0.5, i / 4)); if (m < 1) for (let k = 0; k < 4; k++) q.p[i + k] *= m; } return q; }
export const copy = q => { const c = new Picture(q.w, q.h); c.p.set(q.p); return c; };
/** Adds one tint to a whole part. In the dark it fades out, so that outlines keep their colour. */
export function tint(q, f) { for (let i = 0; i < q.w * q.h * 4; i += 4) { const a = q.p[i + 3]; if (!a) continue; const l = lab(q.p[i] / a, q.p[i + 1] / a, q.p[i + 2] / a), m = clamp((l[0] - 0.24) / 0.12); if (!m) continue; const c = unlab(l.map((v, k) => v + f[k] * m)); for (let k = 0; k < 3; k++) q.p[i + k] = clamp(c[k]) * a; } return q; }

/** The painter's outlines are a little purple, and of another purple on each sheet. All of them get the ink of the players and the ground, #0b111b. Brown and green shadows keep their colour. */
export function ink(q) { const to = hexLab('#0b111b'); for (let i = 0; i < q.w * q.h * 4; i += 4) { const a = q.p[i + 3]; if (!a) continue; const l = lab(q.p[i] / a, q.p[i + 1] / a, q.p[i + 2] / a), m = smooth(0.4, 0.28, l[0]) * smooth(-0.004, -0.024, l[2]); if (!m) continue; const c = unlab([l[0] * (1 - 0.28 * m), l[1] + (to[1] - l[1]) * m, l[2] + (to[2] - l[2]) * m]); for (let k = 0; k < 3; k++) q.p[i + k] = clamp(c[k]) * a; } return q; }

/** Lays a picture on another by a chain of moves m = [a, b, c, d, e, f] (as in SVG). dark: how much light falls on it, one number or three. */
export function lay(page, q, m, { much = 1, dark = 1 } = {}) {
  const [a, b, c, d, e, f] = m, det = a * d - b * c, xs = [0, q.w * a, q.h * c, q.w * a + q.h * c].map(v => v + e), ys = [0, q.w * b, q.h * d, q.w * b + q.h * d].map(v => v + f), k = Math.sqrt(Math.abs(det)), n = Math.max(1, Math.ceil(1 / k)), s = [0, 0, 0, 0], sum = [0, 0, 0, 0], lit = Array.isArray(dark) ? dark : [dark, dark, dark];
  for (let y = Math.max(0, Math.floor(Math.min(...ys))); y < Math.min(page.h, Math.ceil(Math.max(...ys))); y++) for (let x = Math.max(0, Math.floor(Math.min(...xs))); x < Math.min(page.w, Math.ceil(Math.max(...xs))); x++) {
    sum[0] = sum[1] = sum[2] = sum[3] = 0; for (let v = 0; v < n; v++) for (let u = 0; u < n; u++) { const X = x + (u + 0.5) / n - e, Y = y + (v + 0.5) / n - f, i = (X * d - Y * c) / det, j = (Y * a - X * b) / det; if (i < -1 || j < -1 || i > q.w + 1 || j > q.h + 1) continue; q.at(i, j, s); for (let z = 0; z < 4; z++) sum[z] += s[z]; }
    const A = sum[3] / n / n * much; if (A <= 0.002) continue; const o = (y * page.w + x) * 4; for (let z = 0; z < 3; z++) page.p[o + z] = sum[z] / n / n * much * lit[z] + page.p[o + z] * (1 - A); page.p[o + 3] = A + page.p[o + 3] * (1 - A);
  }
}
export const chain = (m, n) => [m[0] * n[0] + m[2] * n[1], m[1] * n[0] + m[3] * n[1], m[0] * n[2] + m[2] * n[3], m[1] * n[2] + m[3] * n[3], m[0] * n[4] + m[2] * n[5] + m[4], m[1] * n[4] + m[3] * n[5] + m[5]], move = (x, y) => [1, 0, 0, 1, x, y], turned = a => { const c = Math.cos(a * Math.PI / 180), s = Math.sin(a * Math.PI / 180); return [c, s, -s, c, 0, 0]; }, sized = (x, y = x) => [x, 0, 0, y, 0, 0];
