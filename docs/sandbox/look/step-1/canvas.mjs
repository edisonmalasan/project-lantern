// A sheet of paper of any size to paint on, for all pictures of step 1: plain Node, no browser, no Unity. Colours are real light (linear).
// Places are given in Blocks from the paper's own 0,0; y goes down, as in the other scripts here.
import { writeFileSync } from 'node:fs';
import { crc32, deflateSync } from 'node:zlib';
import { clamp, mix, hash } from '../brush.mjs';
import { readPng, fromLinear, toLinear } from '../../../design-system/tools/sheet.mjs';

/** What the light falls on is dark, and a file has few dark steps. So it is kept this much brighter, and taken back when it is lit. */
export const LIFT = 2;
const LINEAR = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255));

export class Canvas {
  /** wide, high in pixels. per: pixels for a Block. x, y: where 0,0 lies, in Blocks from the upper left. wrap: what leaves on one side comes in on the other; 'x': only sideways. */
  constructor(wide, high, per, { x = 0, y = 0, wrap = false } = {}) {
    Object.assign(this, { wide, high, per, ox: x * per, oy: y * per, wrap, rgb: new Float32Array(wide * high * 3), a: new Float32Array(wide * high) });
  }
  /** The part of the paper that points may touch, in pixels. */
  #box(points, more) {
    let l = 1e9, t = 1e9, r = -1e9, b = -1e9;
    for (const [x, y] of points) { l = Math.min(l, x); r = Math.max(r, x); t = Math.min(t, y); b = Math.max(b, y); }
    l = Math.floor(l * this.per + this.ox - more); t = Math.floor(t * this.per + this.oy - more); r = Math.ceil(r * this.per + this.ox + more); b = Math.ceil(b * this.per + this.oy + more);
    if (!this.wrap) { l = Math.max(0, l); t = Math.max(0, t); r = Math.min(this.wide, r); b = Math.min(this.high, b); }
    return { x: l, y: t, w: Math.max(0, r - l), h: Math.max(0, b - t) };
  }
  /** A stamp: the inside of closed outlines. A second outline inside the first is a hole. */
  area(...loops) {
    const box = this.#box(loops.flat(), 1), { x: bx, y: by, w, h } = box, a = new Float32Array(w * h), rows = 5;
    const at = loops.map(l => l.map(([x, y]) => [x * this.per + this.ox - bx, y * this.per + this.oy - by]));
    for (let y = 0; y < h; y++) for (let r = 0; r < rows; r++) {
      const v = y + (r + 0.5) / rows, cuts = [];
      for (const l of at) for (let i = 0, j = l.length - 1; i < l.length; j = i++) if (l[i][1] > v !== l[j][1] > v) cuts.push(l[i][0] + (v - l[i][1]) / (l[j][1] - l[i][1]) * (l[j][0] - l[i][0]));
      cuts.sort((p, q) => p - q);
      for (let c = 0; c + 1 < cuts.length; c += 2) { const p = clamp(cuts[c], 0, w), q = clamp(cuts[c + 1], 0, w); for (let x = Math.floor(p); x < Math.min(w, Math.ceil(q)); x++) a[y * w + x] += Math.max(0, Math.min(q, x + 1) - Math.max(p, x)) / rows; }
    }
    return { ...box, a };
  }
  /** A stamp: a line through points. width in Blocks, or a function of how far along it is (0 to 1). Thinner than a pixel is fainter. */
  line(points, width) {
    const of = typeof width === 'function' ? width : () => width, last = points.length - 1, most = Math.max(...Array.from({ length: 9 }, (_, k) => of(k / 8))) * this.per / 2;
    const box = this.#box(points, most + 1.5), { x: bx, y: by, w, h } = box, a = new Float32Array(w * h);
    for (let n = 0; n < last; n++) {
      const [ax, ay] = [points[n][0] * this.per + this.ox - bx, points[n][1] * this.per + this.oy - by], [cx, cy] = [points[n + 1][0] * this.per + this.ox - bx, points[n + 1][1] * this.per + this.oy - by], ra = of(n / last) * this.per / 2, rb = of((n + 1) / last) * this.per / 2;
      const dx = cx - ax, dy = cy - ay, long = dx * dx + dy * dy || 1e-9, far = Math.max(ra, rb) + 1;
      for (let y = Math.max(0, Math.floor(Math.min(ay, cy) - far)); y <= Math.min(h - 1, Math.max(ay, cy) + far); y++) for (let x = Math.max(0, Math.floor(Math.min(ax, cx) - far)); x <= Math.min(w - 1, Math.max(ax, cx) + far); x++) {
        const px = x + 0.5 - ax, py = y + 0.5 - ay, t = clamp((px * dx + py * dy) / long), r = mix(ra, rb, t), much = clamp(r - Math.hypot(px - dx * t, py - dy * t) + 0.5) * Math.min(1, r * 2);
        if (much > a[y * w + x]) a[y * w + x] = much;
      }
    }
    return { ...box, a };
  }
  dot(x, y, r) { return this.line([[x, y], [x + 1e-4, y]], r * 2); }
  /** A stamp: soft round light. */
  halo(x, y, r) {
    const box = this.#box([[x - r, y - r], [x + r, y + r]], 0), a = new Float32Array(box.w * box.h);
    for (let j = 0; j < box.h; j++) for (let i = 0; i < box.w; i++) { const d = Math.hypot(box.x + i + 0.5 - this.ox - x * this.per, box.y + j + 0.5 - this.oy - y * this.per) / (r * this.per); if (d < 1) a[j * box.w + i] = (1 - d) ** 2 * (1 + d); }
    return { ...box, a };
  }
  #each(stamp, use) {
    for (let j = 0; j < stamp.h; j++) for (let i = 0; i < stamp.w; i++) {
      const a = stamp.a[j * stamp.w + i]; if (a <= 0) continue;
      const x = stamp.x + i, y = stamp.y + j; if (this.wrap === 'x' && (y < 0 || y >= this.high)) continue; const u = this.wrap ? ((x % this.wide) + this.wide) % this.wide : x, v = this.wrap ? ((y % this.high) + this.high) % this.high : y;
      use(v * this.wide + u, Math.min(1, a), x, y);
    }
  }
  /** Lays a stamp down. colour: a colour, or a function of the place that gives one. much: how clear. only: another stamp that it stays inside of. */
  lay(stamp, colour, much = 1, only) {
    const of = typeof colour === 'function' ? colour : null, { rgb, a: clear } = this;
    this.#each(stamp, (i, a, x, y) => {
      if (only) { const u = x - only.x, v = y - only.y; if (u < 0 || v < 0 || u >= only.w || v >= only.h) return; a *= only.a[v * only.w + u]; }
      a *= much; if (a <= 0) return;
      const c = of ? of((x + 0.5 - this.ox) / this.per, (y + 0.5 - this.oy) / this.per) : colour;
      for (let k = 0; k < 3; k++) rgb[i * 3 + k] += (c[k] - rgb[i * 3 + k]) * a;
      clear[i] += (1 - clear[i]) * a;
    });
    return this;
  }
  /** Adds light without covering. */
  glow(stamp, colour, much = 1) { this.#each(stamp, (i, a) => { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += colour[k] * a * much; }); return this; }
  /** Takes away what lies under a stamp. */
  cut(stamp, much = 1) { this.#each(stamp, (i, a) => { const left = 1 - a * much; this.a[i] *= left; for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] *= left; }); return this; }
  /** Makes all of it softer. by: in pixels. */
  blur(by) {
    const { wide, high, rgb, a, wrap } = this, r = Math.ceil(by * 2.6), w = Array.from({ length: 2 * r + 1 }, (_, k) => Math.exp(-((k - r) ** 2) / (2 * by * by))), sum = w.reduce((p, q) => p + q);
    for (const [data, n] of [[rgb, 3], [a, 1]]) for (const down of [false, true]) {
      const long = down ? high : wide, many = down ? wide : high, round = down ? wrap === true : wrap, step = (down ? wide : 1) * n, side = (down ? 1 : wide) * n, line = new Float32Array(long);
      for (let q = 0; q < many; q++) for (let c = 0; c < n; c++) { const o = q * side + c; for (let i = 0; i < long; i++) line[i] = data[o + i * step]; for (let i = 0; i < long; i++) { let v = 0; for (let k = -r; k <= r; k++) { let j = i + k; if (round) j = (j + long) % long; else j = j < 0 ? 0 : j >= long ? long - 1 : j; v += line[j] * w[k + r]; } data[o + i * step] = v / sum; } }
    }
    return this;
  }
  /** A colour for every pixel, looked at in 4 places so that lines are smooth. */
  cover(use) {
    const { wide, high, per, rgb, a } = this;
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
      const o = (y * wide + x) * 3; rgb[o] = rgb[o + 1] = rgb[o + 2] = 0; a[o / 3] = 1;
      for (const [p, q] of [[0.25, 0.25], [0.75, 0.25], [0.25, 0.75], [0.75, 0.75]]) { const c = use((x + p - this.ox) / per, (y + q - this.oy) / per); for (let k = 0; k < 3; k++) rgb[o + k] += c[k] / 4; }
    }
    return this;
  }
  /** As pixels of a file. lift: how much brighter it is kept. Clear pixels take the colour of those next to them, or a dark rim appears in the game. */
  picture(lift = LIFT) {
    const { wide, high, rgb, a } = this, n = wide * high, data = Buffer.alloc(n * 4); let clear = false;
    for (let i = 0; i < n; i++) { const alpha = clamp(Math.round(a[i] * 255), 0, 255); data[i * 4 + 3] = alpha; if (alpha === 0) { clear = true; continue; } for (let k = 0; k < 3; k++) data[i * 4 + k] = clamp(Math.round(255 * fromLinear(clamp(rgb[i * 3 + k] / a[i] * lift))), 0, 255); }
    if (clear) {
      let known = Uint8Array.from({ length: n }, (_, i) => data[i * 4 + 3] ? 1 : 0);
      for (let pass = 0; pass < 4; pass++) {
        const next = known.slice();
        for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
          const i = y * wide + x; if (known[i]) continue; let s = [0, 0, 0], m = 0;
          for (let q = -1; q <= 1; q++) for (let p = -1; p <= 1; p++) { const u = x + p, v = y + q; if (u < 0 || v < 0 || u >= wide || v >= high) continue; const j = v * wide + u; if (known[j]) { m++; for (let k = 0; k < 3; k++) s[k] += data[j * 4 + k]; } }
          if (m) { next[i] = 1; for (let k = 0; k < 3; k++) data[i * 4 + k] = Math.round(s[k] / m); }
        }
        known = next;
      }
    }
    return { width: wide, height: high, data };
  }
}

/** Writes a PNG, smaller than sheet.mjs does: for each row the filter that packs best, and no clearness where nothing is clear. */
/** level: how hard it is packed. 9 takes 4 seconds for a page with grain. */
export function writePng(file, { width, height, data }, level = 9) {
  let solid = true; for (let i = 3; i < data.length; i += 4) if (data[i] !== 255) { solid = false; break; }
  const each = solid ? 3 : 4, row = width * each, raw = Buffer.alloc((row + 1) * height); let before = Buffer.alloc(row), now = Buffer.alloc(row); const tries = Array.from({ length: 5 }, () => Buffer.alloc(row));
  for (let y = 0; y < height; y++) {
    for (let x = 0; x < width; x++) for (let k = 0; k < each; k++) now[x * each + k] = data[(y * width + x) * 4 + k];
    const sums = [0, 0, 0, 0, 0];
    for (let i = 0; i < row; i++) {
      const v = now[i], a = i < each ? 0 : now[i - each], b = before[i], c = i < each ? 0 : before[i - each], q = a + b - c, pa = Math.abs(q - a), pb = Math.abs(q - b), pc = Math.abs(q - c);
      [v, v - a, v - b, v - (a + b >> 1), v - (pa <= pb && pa <= pc ? a : pb <= pc ? b : c)].forEach((d, f) => { tries[f][i] = d; const e = d & 255; sums[f] += e < 128 ? e : 256 - e; });
    }
    let best = 0; for (let f = 1; f < 5; f++) if (sums[f] < sums[best]) best = f;
    raw[y * (row + 1)] = best; tries[best].copy(raw, y * (row + 1) + 1); [before, now] = [now, before];
  }
  const chunk = (name, body) => { const all = Buffer.alloc(body.length + 12); all.writeUInt32BE(body.length); all.write(name, 4, 'latin1'); body.copy(all, 8); all.writeUInt32BE(crc32(all.subarray(4, body.length + 8)), body.length + 8); return all; }, head = Buffer.alloc(13);
  head.writeUInt32BE(width, 0); head.writeUInt32BE(height, 4); head[8] = 8; head[9] = solid ? 2 : 6;
  writeFileSync(file, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', deflateSync(raw, { level, memLevel: 9 })), chunk('IEND', Buffer.alloc(0))]));
}

/** Puts many small pictures on one sheet with a list, in the form the game reads (PictureSheet). all: [{ name, canvas, hinge: [x, y] in pixels, lift, picture: its pixels, if they are ready }]. solid: no clear pixels between them. */
export function sheet(file, name, per, all, { wide = 1024, gap = 2, solid = false } = {}) {
  const parts = []; let x = gap, y = gap, row = 0;
  for (const p of [...all].sort((a, b) => b.canvas.high - a.canvas.high || a.name.localeCompare(b.name, 'en', { numeric: true }))) {
    const { wide: w, high: h } = p.canvas; if (x + w + gap > wide) { x = gap; y += row + gap; row = 0; }
    parts.push({ ...p, x, y, w, h }); x += w + gap; row = Math.max(row, h);
  }
  const height = Math.ceil((y + row + gap) / 4) * 4, data = Buffer.alloc(wide * height * 4); if (solid) for (let i = 3; i < data.length; i += 4) data[i] = 255;
  for (const p of parts) { const { data: from } = p.picture ?? p.canvas.picture(p.lift); for (let j = 0; j < p.h; j++) from.copy(data, ((p.y + j) * wide + p.x) * 4, j * p.w * 4, (j + 1) * p.w * 4); }
  writePng(file + '.png', { width: wide, height, data });
  return { name, pixelsPerUnit: per, width: wide, height, parts: parts.map(p => ({ name: p.name, x: p.x, y: p.y, width: p.w, height: p.h, hingeX: p.hinge[0], hingeY: p.hinge[1] })) };
}

/** Reads a file back as real light. */
export function open(file, lift = LIFT) {
  const { width, height, data } = readPng(file);
  return { width, height, data, at: (x, y, out = [0, 0, 0]) => { const o = (y * width + x) * 4; for (let k = 0; k < 3; k++) out[k] = LINEAR[data[o + k]] / lift; out[3] = data[o + 3] / 255; return out; } };
}

/** The last step of a sheet for people: bright light is bent softly, as in paint.mjs, and a little unrest hides the steps. */
export function screen(rgb, wide, high) {
  const data = Buffer.alloc(wide * high * 4);
  for (let i = 0; i < wide * high; i++) { for (let k = 0; k < 3; k++) { const v = rgb[i * 3 + k]; data[i * 4 + k] = clamp(Math.round(255 * fromLinear(v < 0.6 ? v : 0.6 + 0.4 * (1 - Math.exp(-(v - 0.6) / 0.4))) + hash(i % wide, Math.floor(i / wide), k) - 0.5), 0, 255); } data[i * 4 + 3] = 255; }
  return { width: wide, height: high, data };
}
