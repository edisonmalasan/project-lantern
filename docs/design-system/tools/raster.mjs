// Turns the SVG text of the drawings into pixels in plain Node: no browser, little memory.
// It knows only what the drawings use: g, path, circle, ellipse, rect, linear and radial gradients, round lines, opacity. Colours mix as in a browser.
const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v, TAU = Math.PI * 2;
export class Page {
  constructor(width, height) { Object.assign(this, { width, height, rgb: new Float32Array(width * height * 3) }); }
  /** use: the colour (0 to 255 each) of every pixel, as a function of x and y. box: x, y, width, height. */
  cover(use, [x0, y0, w, h] = [0, 0, this.width, this.height]) { for (let y = y0; y < y0 + h; y++) for (let x = x0; x < x0 + w; x++) { const c = use(x - x0, y - y0), o = (y * this.width + x) * 3; for (let k = 0; k < 3; k++) this.rgb[o + k] = c[k]; } return this; }
  /** Draws SVG text. box: nothing is drawn outside it. flat: one colour for everything. trace: gathers how much of each pixel was covered. */
  draw(svg, { x = 0, y = 0, scale = 1, box = [0, 0, this.width, this.height], flat, trace } = {}) { paint(this, svg, [scale, 0, 0, scale, x, y], box, flat && colour(flat), trace); return this; }
  picture() { const { width, height, rgb } = this, data = Buffer.alloc(width * height * 4); for (let i = 0; i < width * height; i++) { for (let k = 0; k < 3; k++) data[i * 4 + k] = clamp(Math.round(rgb[i * 3 + k]), 0, 255); data[i * 4 + 3] = 255; } return { width, height, data }; }
}
export const colour = c => { if (c === 'white') c = '#ffffff'; c = c.slice(1); if (c.length === 3) c = [...c].map(v => v + v).join(''); if (!/^[0-9a-f]{6}$/i.test(c)) throw new Error('Not a colour: ' + c); return [0, 2, 4].map(i => parseInt(c.slice(i, i + 2), 16)); };
const times = (m, n) => [m[0] * n[0] + m[2] * n[1], m[1] * n[0] + m[3] * n[1], m[0] * n[2] + m[2] * n[3], m[1] * n[2] + m[3] * n[3], m[0] * n[4] + m[2] * n[5] + m[4], m[1] * n[4] + m[3] * n[5] + m[5]];
function transform(text) {
  let m = [1, 0, 0, 1, 0, 0];
  for (const [, name, inner] of (text || '').matchAll(/(\w+)\(([^)]*)\)/g)) {
    const v = inner.trim().split(/[\s,]+/).map(Number);
    if (name === 'translate') m = times(m, [1, 0, 0, 1, v[0], v[1] || 0]); else if (name === 'scale') m = times(m, [v[0], 0, 0, v[1] ?? v[0], 0, 0]);
    else if (name === 'rotate') { const a = v[0] * Math.PI / 180, c = Math.cos(a), s = Math.sin(a); if (v.length > 1) m = times(m, [1, 0, 0, 1, v[1], v[2]]); m = times(m, [c, s, -s, c, 0, 0]); if (v.length > 1) m = times(m, [1, 0, 0, 1, -v[1], -v[2]]); } else throw new Error('Unknown: ' + name);
  }
  return m;
}
function arc(x1, y1, rx, ry, turn, large, sweep, x2, y2) {
  if (!rx || !ry) return [[x2, y2]]; const f = turn * Math.PI / 180, c = Math.cos(f), s = Math.sin(f), dx = (x1 - x2) / 2, dy = (y1 - y2) / 2, u = c * dx + s * dy, v = -s * dx + c * dy, more = Math.sqrt(Math.max(1, u * u / rx / rx + v * v / ry / ry)); rx *= more; ry *= more;
  const k = (large === sweep ? -1 : 1) * Math.sqrt(Math.max(0, (rx * rx * ry * ry - rx * rx * v * v - ry * ry * u * u) / (rx * rx * v * v + ry * ry * u * u || 1e-9))), cu = k * rx * v / ry, cv = -k * ry * u / rx, a = Math.atan2((v - cv) / ry, (u - cu) / rx); let d = Math.atan2((-v - cv) / ry, (-u - cu) / rx) - a;
  if (sweep && d < 0) d += TAU; if (!sweep && d > 0) d -= TAU; const many = Math.max(2, Math.ceil(Math.abs(d) / (Math.max(rx, ry) > 120 ? 0.05 : Math.max(rx, ry) > 30 ? 0.07 : 0.2)));
  return Array.from({ length: many }, (_, i) => { const t = a + d * (i + 1) / many, p = rx * Math.cos(t), q = ry * Math.sin(t); return [c * p - s * q + cu * c - cv * s + (x1 + x2) / 2, s * p + c * q + cu * s + cv * c + (y1 + y2) / 2]; });
}
/** The outlines of a path as points. */
export function flatten(d) {
  const all = []; let now, x = 0, y = 0, sx = 0, sy = 0, cmd, i = 0, lx = 0, ly = 0; const t = d.match(/[a-zA-Z]|-?(?:\d*\.\d+|\d+\.?)(?:e-?\d+)?/g) || [], num = () => { const v = Number(t[i++]); if (Number.isNaN(v)) throw new Error('Bad path: ' + d); return v; };
  const curve = f => { for (let k = 1; k <= 10; k++) now.push(f(k / 10)); };
  while (i < t.length) {
    if (/[a-zA-Z]/.test(t[i])) cmd = t[i++]; const C = cmd.toUpperCase(), r = cmd !== C, X = () => num() + (r ? x : 0), Y = () => num() + (r ? y : 0);
    if (C === 'M') { x = X(); y = Y(); now = [[x, y]]; all.push(now); sx = x; sy = y; cmd = r ? 'l' : 'L'; }
    else if (C === 'L') { const a = X(), b = Y(); now.push([x = a, y = b]); } else if (C === 'H') now.push([x = X(), y]); else if (C === 'V') now.push([x, y = Y()]);
    else if (C === 'C' || C === 'S') { const x0 = x, y0 = y, [a, b] = C === 'C' ? [X(), Y()] : [2 * x - lx, 2 * y - ly], p = X(), q = Y(), u = X(), v = Y(); curve(k => { const j = 1 - k; return [j * j * j * x0 + 3 * j * j * k * a + 3 * j * k * k * p + k * k * k * u, j * j * j * y0 + 3 * j * j * k * b + 3 * j * k * k * q + k * k * k * v]; }); lx = p; ly = q; x = u; y = v; continue; }
    else if (C === 'Q') { const x0 = x, y0 = y, a = X(), b = Y(), u = X(), v = Y(); curve(k => { const j = 1 - k; return [j * j * x0 + 2 * j * k * a + k * k * u, j * j * y0 + 2 * j * k * b + k * k * v]; }); x = u; y = v; }
    else if (C === 'A') { const rx = num(), ry = num(), a = num(), l = num(), s = num(), u = X(), v = Y(); now.push(...arc(x, y, rx, ry, a, l, s, u, v)); x = u; y = v; }
    else if (C === 'Z') { now.closed = true; x = sx; y = sy; } else throw new Error('Unknown in a path: ' + cmd);
    lx = x; ly = y;
  }
  return all;
}
const boxOf = (points, [bx, by, bw, bh], more) => { let l = 1e9, t = 1e9, r = -1e9, b = -1e9; for (const [x, y] of points) { l = Math.min(l, x); r = Math.max(r, x); t = Math.min(t, y); b = Math.max(b, y); } l = Math.max(bx, Math.floor(l - more)); t = Math.max(by, Math.floor(t - more)); return { x: l, y: t, w: Math.max(0, Math.min(bx + bw, Math.ceil(r + more)) - l), h: Math.max(0, Math.min(by + bh, Math.ceil(b + more)) - t) }; };
/** How much of each pixel lies inside the outlines (filled as a browser does: outlines that run the same way add up). */
function inside(loops, limit) {
  const s = boxOf(loops.flat(), limit, 1), a = new Float32Array(s.w * s.h), rows = 6;
  for (let y = 0; y < s.h; y++) for (let r = 0; r < rows; r++) {
    const v = s.y + y + (r + 0.5) / rows, cuts = [];
    for (const l of loops) for (let i = 0, j = l.length - 1; i < l.length; j = i++) if (l[i][1] > v !== l[j][1] > v) cuts.push([l[i][0] + (v - l[i][1]) / (l[j][1] - l[i][1]) * (l[j][0] - l[i][0]) - s.x, l[i][1] > l[j][1] ? 1 : -1]);
    cuts.sort((p, q) => p[0] - q[0]); let wind = 0;
    for (let c = 0; c + 1 < cuts.length; c++) { wind += cuts[c][1]; if (!wind) continue; const p = clamp(cuts[c][0], 0, s.w), q = clamp(cuts[c + 1][0], 0, s.w); for (let x = Math.floor(p); x < Math.min(s.w, Math.ceil(q)); x++) a[y * s.w + x] += Math.max(0, Math.min(q, x + 1) - Math.max(p, x)) / rows; }
  }
  return { ...s, a };
}
function along(loops, width, limit) {
  const r = Math.max(width, 0.001) / 2, s = boxOf(loops.flat(), limit, r + 1.5), a = new Float32Array(s.w * s.h);
  for (const l of loops) { const pts = l.closed ? [...l, l[0]] : l.length === 1 ? [l[0], l[0]] : l; for (let n = 0; n + 1 < pts.length; n++) {
    const ax = pts[n][0] - s.x, ay = pts[n][1] - s.y, dx = pts[n + 1][0] - s.x - ax, dy = pts[n + 1][1] - s.y - ay, long = dx * dx + dy * dy || 1e-9, far = r + 1;
    for (let y = Math.max(0, Math.floor(Math.min(ay, ay + dy) - far)); y <= Math.min(s.h - 1, Math.max(ay, ay + dy) + far); y++) for (let x = Math.max(0, Math.floor(Math.min(ax, ax + dx) - far)); x <= Math.min(s.w - 1, Math.max(ax, ax + dx) + far); x++) {
      const px = x + 0.5 - ax, py = y + 0.5 - ay, t = clamp((px * dx + py * dy) / long), d = Math.hypot(px - dx * t, py - dy * t), much = r >= 0.5 ? clamp(r - d + 0.5) : clamp(1 - d) * 2 * r; if (much > a[y * s.w + x]) a[y * s.w + x] = much;
    }
  } }
  return { ...s, a };
}
function paint(page, svg, start, limit, flat, trace) {
  const grads = {}, attrs = text => Object.fromEntries([...text.matchAll(/([\w:-]+)="([^"]*)"/g)].map(m => [m[1], m[2]]));
  for (const [, kind, head, body] of svg.matchAll(/<(linear|radial)Gradient([^>]*)>(.*?)<\/\1Gradient>/gs)) {
    const a = attrs(head), stops = [...body.matchAll(/<stop([^>]*)\/>/g)].map(m => attrs(m[1])).map(s => [Number(s.offset), colour(s['stop-color']), Number(s['stop-opacity'] ?? 1)]), table = new Float32Array(257 * 4);
    for (let i = 0; i <= 256; i++) { const t = i / 256; let n = stops.findIndex(s => s[0] >= t); if (n < 0) n = stops.length - 1; const q = stops[n], p = stops[Math.max(0, n - 1)], k = q[0] > p[0] ? clamp((t - p[0]) / (q[0] - p[0])) : 1; for (let c = 0; c < 3; c++) table[i * 4 + c] = p[1][c] + (q[1][c] - p[1][c]) * k; table[i * 4 + 3] = p[2] + (q[2] - p[2]) * k; }
    grads[a.id] = { kind, a, table };
  }
  const { rgb, width } = page;
  const lay = (stamp, fill, much, m, local) => {
    if (much <= 0 || !stamp.w || !stamp.h) return; let at = null, c = flat;
    const ref = /^url\(#(.+)\)$/.exec(fill);
    if (ref) {
      const g = grads[ref[1]]; if (!g) throw new Error('No gradient ' + ref[1]); const v = (k, d) => Number(g.a[k] ?? d); let q = m;
      if (g.a.gradientUnits !== 'userSpaceOnUse') { let l = 1e9, t = 1e9, r = -1e9, b = -1e9; for (const [x, y] of local.flat()) { l = Math.min(l, x); r = Math.max(r, x); t = Math.min(t, y); b = Math.max(b, y); } q = times(m, [r - l, 0, 0, b - t, l, t]); }
      const det = q[0] * q[3] - q[1] * q[2]; if (Math.abs(det) < 1e-12) return; const back = (x, y) => [((x - q[4]) * q[3] - (y - q[5]) * q[2]) / det, ((y - q[5]) * q[0] - (x - q[4]) * q[1]) / det];
      if (g.kind === 'linear') { const x1 = v('x1', 0), y1 = v('y1', 0), dx = v('x2', 1) - x1, dy = v('y2', 0) - y1, long = dx * dx + dy * dy; at = (x, y) => { const [u, w] = back(x, y); return Math.round(clamp(((u - x1) * dx + (w - y1) * dy) / long) * 256) * 4; }; }
      else { const cx = v('cx', 0.5), cy = v('cy', 0.5), r = v('r', 0.5); at = (x, y) => { const [u, w] = back(x, y); return Math.round(clamp(Math.hypot(u - cx, w - cy) / r) * 256) * 4; }; }
      at.table = g.table;
    } else if (!c) c = colour(fill);
    for (let j = 0; j < stamp.h; j++) for (let i = 0; i < stamp.w; i++) {
      let a = Math.min(1, stamp.a[j * stamp.w + i]) * much; if (a <= 0) continue; const o = (stamp.y + j) * width + stamp.x + i; let r, g, b;
      if (at) { const t = at(stamp.x + i + 0.5, stamp.y + j + 0.5); [r, g, b] = flat ?? [at.table[t], at.table[t + 1], at.table[t + 2]]; a *= at.table[t + 3]; } else [r, g, b] = c;
      rgb[o * 3] += (r - rgb[o * 3]) * a; rgb[o * 3 + 1] += (g - rgb[o * 3 + 1]) * a; rgb[o * 3 + 2] += (b - rgb[o * 3 + 2]) * a; if (trace) trace[o] += (1 - trace[o]) * a;
    }
  };
  const stack = [{ m: start, o: 1 }];
  for (const [, end, name, text] of svg.replace(/<defs>.*?<\/defs>|<(linear|radial)Gradient.*?<\/\1Gradient>/gs, '').matchAll(/<(\/?)(\w+)([^>]*?)\/?>/g)) {
    const top = stack[stack.length - 1]; if (name === 'g') { if (end) stack.pop(); else { const a = attrs(text); stack.push({ m: times(top.m, transform(a.transform)), o: top.o * Number(a.opacity ?? 1) }); } continue; } if (end || name === 'svg') continue;
    const a = attrs(text), m = a.transform ? times(top.m, transform(a.transform)) : top.m, n = k => Number(a[k] ?? 0); let local;
    if (name === 'path') local = flatten(a.d); else if (name === 'circle' || name === 'ellipse') { const rx = n(name === 'circle' ? 'r' : 'rx'), ry = n(name === 'circle' ? 'r' : 'ry'), l = Array.from({ length: 40 }, (_, k) => [n('cx') + rx * Math.cos(k / 40 * TAU), n('cy') + ry * Math.sin(k / 40 * TAU)]); l.closed = true; local = [l]; }
    else if (name === 'rect') { const l = [[n('x'), n('y')], [n('x') + n('width'), n('y')], [n('x') + n('width'), n('y') + n('height')], [n('x'), n('y') + n('height')]]; l.closed = true; local = [l]; } else throw new Error('Unknown: ' + name);
    const out = local.map(l => Object.assign(l.map(([x, y]) => [m[0] * x + m[2] * y + m[4], m[1] * x + m[3] * y + m[5]]), { closed: l.closed })), o = top.o * Number(a.opacity ?? 1);
    if (a.fill && a.fill !== 'none') lay(inside(out, limit), a.fill, o * Number(a['fill-opacity'] ?? 1), m, local); else if (!a.fill && name !== 'path') lay(inside(out, limit), '#000000', o, m, local);
    const wide = Number(a['stroke-width'] ?? 1); if (a.stroke && a.stroke !== 'none' && wide > 0) lay(along(out, wide * Math.sqrt(Math.abs(m[0] * m[3] - m[1] * m[2])), limit), a.stroke, o * Number(a['stroke-opacity'] ?? 1), m, local);
  }
}
