// Way C: edge pieces that join, the classic way. Every piece is drawn once, by itself, and kept in way-c-pieces.png. The cave is put
// together only from those pieces: no outline over a whole body, and no texture that runs on from one piece into the next.
// A piece is one Block large and lies over the point where four Blocks meet, so it shows which of the four are ground.
import { join } from 'node:path';
import { B, W, N, clamp, mix, smooth, light, blend, hash, noise, hills, lift, area, pen, dot, curve, nearest } from './brush.mjs';
import { writePng, fromLinear } from '../../design-system/tools/sheet.mjs';
import { C, COLS, EDGE, PALE, ROWS, STONE, UMBER, UMBER_DARK, UMBER_PALE, borders, cover, deep, dug, each, edge, fill, ground, here, inBuilt, kind, letter, paint, pieces, rim, say, shine, slope, wash } from './cave.mjs';
import { boards, cracks, dressed, ore, star } from './made.mjs';
import { blade, drawLines } from './trim.mjs';

// ---------------------------------------------------------------- The work place: each piece is drawn here alone, and then kept
const AT = 8, ROOM = 2, set = [];
/** Draws a piece and keeps it. draw gets the place of its upper left corner. It is drawn on black and on white, which tells how clear it is. */
function piece(group, draw, size = 1, off = 0) {
  const w = Math.round(size * B), x0 = Math.round((AT + off) * B), p = { group, w, off, rgb: new Float32Array(w * w * 3), glow: new Float32Array(w * w * 3), alpha: new Float32Array(w * w), line: new Float32Array(w * w), lifts: new Float32Array(w * w), stars: [] };
  const clear = white => { for (let y = (AT - ROOM) * B; y < (AT + 1 + ROOM) * B; y++) for (let x = (AT - ROOM) * B; x < (AT + 1 + ROOM) * B; x++) { const i = y * W + x; ground[i] = cover[i] = rim[i] = 0; deep[i] = 1; for (let k = 0; k < 3; k++) { paint.rgb[i * 3 + k] = white; shine.rgb[i * 3 + k] = 0; } } };
  for (const white of [1, 0]) {
    clear(white); p.stars.length = 0; draw(AT, AT, p);
    for (let j = 0; j < w; j++) for (let i = 0; i < w; i++) {
      const q = j * w + i, o = (x0 + j) * W + x0 + i;
      if (white) p.alpha[q] = paint.rgb[o * 3 + 1];
      else { p.alpha[q] = clamp(1 - p.alpha[q] + paint.rgb[o * 3 + 1]); for (let k = 0; k < 3; k++) { p.rgb[q * 3 + k] = p.alpha[q] > 1e-3 ? paint.rgb[o * 3 + k] / p.alpha[q] : 0; p.glow[q * 3 + k] = shine.rgb[o * 3 + k]; } p.line[q] = rim[o]; p.lifts[q] = deep[o]; }
    }
  }
  clear(0); for (let y = (AT - ROOM) * B; y < (AT + 1 + ROOM) * B; y++) deep.fill(0, y * W + (AT - ROOM) * B, y * W + (AT + 1 + ROOM) * B);
  set.push(p); return p;
}

// ---------------------------------------------------------------- Shapes: 1 upper left, 2 upper right, 4 lower right, 8 lower left
const turnedBy = (pts, n) => { for (let k = 0; k < n; k++) pts = pts.map(([x, y]) => [1 - y, x]); return pts; };
const EDGES = { 1: ['corner', 0], 2: ['corner', 1], 4: ['corner', 2], 8: ['corner', 3], 3: ['side', 0], 6: ['side', 1], 12: ['side', 2], 9: ['side', 3], 11: ['bay', 0], 7: ['bay', 1], 14: ['bay', 2], 13: ['bay', 3] };
/** The edges of a piece, each with the ground on its right hand, and the outline of the ground. Every edge leaves the piece at the same agreed point, or the pieces would not join. */
function outline(bits, make) {
  if (bits === 15) return [{ line: [], loop: [[0, 0], [1, 0], [1, 1], [0, 1]] }];
  const parts = bits === 5 ? [1, 4] : bits === 10 ? [2, 8] : [bits];
  return parts.map(b => {
    const [type, turn] = EDGES[b], line = make(type, turn), rest = { corner: [[0, 0]], side: [[0, 0], [1, 0]], bay: [[0, 1], [0, 0], [1, 0]] }[type];
    return { type, turn, line: turnedBy(line, turn), loop: turnedBy([...line, ...rest], turn) };
  });
}
// The middle of an edge before it is turned. corner: ground at the upper left. side: ground above. bay: air at the lower right.
const up = (type, turn) => type === 'side' && turn === 2;
const chipped = v => (type, turn) => {
  const h = k => hash(turn * 9 + v, { corner: 1, side: 2, bay: 3 }[type], 500 + k), much = up(type, turn) ? 0.034 : 0.08, o = k => (h(k) * 2 - 1) * much;
  if (type === 'side') return [[1, 0.5], [0.72 + 0.1 * h(1), 0.5 + o(2)], [0.3 + 0.12 * h(3), 0.5 + o(4)], [0, 0.5]];
  const c = 0.09 + 0.07 * h(5), d = 0.09 + 0.07 * h(6);
  if (type === 'corner') return v && (turn === 2 || turn === 3) ? [[0.5, 0], [0.5, 0.33], [0.44, 0.41], [0.36, 0.5], [0, 0.5]] : [[0.5, 0], [0.5 + o(7) * 0.4, 0.24], [0.5, 0.5 - c], [0.5 - d, 0.5], [0, 0.5]];
  return [[1, 0.5], [0.5 + c, 0.5], [0.5, 0.5 + d], [0.5, 1]];
};
const rounded = (v, inset = 0, r = 0.28) => (type, turn) => {
  const e = 0.5 - inset, much = up(type, turn) ? 0.03 : 0.06, wave = t => much * Math.sin(Math.PI * t) * noise(t * 3 + v * 5, turn * 3, 510);
  if (type === 'side') return Array.from({ length: 11 }, (_, k) => [1 - k / 10, e + wave(k / 10)]);
  const arc = (cx, cy, from, way) => Array.from({ length: 7 }, (_, k) => { const a = from + way * k / 6 * Math.PI / 2; return [cx + Math.cos(a) * r, cy + Math.sin(a) * r]; });
  return type === 'corner' ? [[e, 0], ...arc(e - r, e - r, 0, 1), [0, e]] : [[1, e], ...arc(e + r, e + r, -Math.PI / 2, -1), [e, 1]];
};
const looks = ([ax, ay], [bx, by]) => { const l = Math.hypot(bx - ax, by - ay) || 1; return [(by - ay) / l, -(bx - ax) / l]; }; // Which way an edge looks, out of the ground.

// ---------------------------------------------------------------- What each kind looks like inside one piece
/** Bends a place, but not at the sides of the piece: there all pieces must agree. */
const bend = (u, v, n, much) => v + much * Math.sin(Math.PI * u) * Math.sin(Math.PI * v) * noise(u * 2.2 + n * 3.7, v * 2 + n, 520);
const calm = (u, v) => clamp(16 * u * (1 - u) * v * (1 - v));
function stone(u, v, n, much = 0.17) {
  const w = bend(u, v, n, much), beds = Math.abs(w - 0.72), h = k => hash(n, k, 521);
  // One joint runs on from piece to piece. The upright ones begin at it and end inside the piece.
  let joint = beds, side = 9; for (let k = 0; k < 2; k++) { if (h(k) < 0.4) continue; const x = 0.24 + 0.5 * h(k + 2) + 0.05 * noise(v * 4, n, 522), above = k === 0, t = above ? (0.72 - w) / (0.35 + 0.25 * h(k + 4)) : (w - 0.72) / 0.24; if (t > 0 && t < 1) { side = Math.min(side, Math.abs(u - x) + 0.05 * t); } }
  joint = Math.min(joint, side);
  const colour = blend(STONE[0], STONE[1], clamp(0.5 + calm(u, v) * (0.5 * (h(8) - 0.5) + 0.35 * hills(u * 2 + n * 5, v * 3, 523)))), lip = Math.exp(-(((w - 0.79) / 0.026) ** 2));
  return blend(blend(colour, EDGE, 0.17 * lip), C.abyss, 0.92 * (1 - smooth(0.02, 0.05, joint)));
}
function silt(u, v, n) {
  const w = bend(u, v, n, 0.34) * 3 - 0.5, layer = Math.floor(w), t = w - layer, tone = [0.7, 0.25, 0.5][(layer + 3) % 3];
  const c = blend(UMBER_DARK, UMBER, clamp(0.3 + 0.5 * tone + 0.34 * (0.5 - smooth(0, 1, t)) + 0.12 * calm(u, v) * hills(u * 3 + n * 4, v * 3, 530)));
  return blend(c, UMBER_PALE, 0.24 * Math.exp(-(((t - 0.05) / 0.07) ** 2)) * (0.45 + 0.4 * calm(u, v) * noise(u * 2 + n, layer, 531)));
}
const filled = (X, Y, bits, make, colour) => {
  const parts = outline(bits, make); area(parts.map(p => p.loop.map(([u, v]) => [X + u, Y + v])));
  lift((i, a) => { const u = (i % W + 0.5) / B - X, v = (Math.floor(i / W) + 0.5) / B - Y; ground[i] = a; if (u > 0 && v > 0 && u < 1 && v < 1) paint.put(i, colour(u, v), a); });
  return parts.filter(p => p.line.length).map(p => ({ ...p, line: p.line.map(([u, v]) => [X + u, Y + v]) }));
};
function trimStone(parts, v) {
  for (const { line } of parts) for (let k = 0; k + 1 < line.length; k++) {
    const [a, b] = [line[k], line[k + 1]], [nx, ny] = looks(a, b), long = Math.hypot(b[0] - a[0], b[1] - a[1]);
    for (let q = 0; q < long * 7; q++) { const h = m => hash(Math.round(a[0] * 99) + q, Math.round(a[1] * 99) + v * 7, 540 + m); if (h(0) < 0.45) continue; const t = (q + h(1)) / (long * 7), deepen = 0.07 + 0.2 * h(2) ** 2, x = mix(a[0], b[0], t) - nx * 0.05, y = mix(a[1], b[1], t) - ny * 0.05; pen([[x, y], [x - nx * deepen + 0.03, y - ny * deepen]], m => 1.9 * (1 - m)); wash(EDGE, 0.26, ground); }
    if (ny < -0.6) { pen([a, b], 3.6); lift((i, c) => { rim[i] = Math.max(rim[i], c); }); }
    else if (v === 0 && long > 0.3) { const m = (t => [mix(a[0], b[0], t), mix(a[1], b[1], t)]); pen([m(0.08), m(0.5), m(0.95)], t => 0.6 + 2.2 * Math.sin(Math.PI * t) ** 0.6); lift((i, c) => { rim[i] = Math.max(rim[i], c * 0.6); shine.add(i, C.edge, 0.05 * c); }); }
  }
}
function trimLoose(parts, v, many) {
  for (const { line } of parts) for (let k = 0; k + 1 < line.length; k++) {
    const [a, b] = [line[k], line[k + 1]], [nx, ny] = looks(a, b), h = m => hash(Math.round(a[0] * 97), Math.round(a[1] * 97) + v * 11, 550 + m);
    if (ny < -0.6) { if (many < 3 && h(0) > 0.38) { pen([[a[0], a[1] + 0.02], [mix(a[0], b[0], 0.62), mix(a[1], b[1], 0.62) + 0.02]], 2.4); wash(UMBER_PALE, 0.85); } continue; }
    for (let q = 0; q < many; q++) if (h(q + 3) > (ny > 0.5 ? 0.3 : 0.6)) { const t = h(q + 6), out = 0.06 * h(q + 9); dot(mix(a[0], b[0], t) + nx * out, mix(a[1], b[1], t) + ny * out, 0.012 + 0.03 * h(q + 12) ** 2); wash(blend(UMBER_DARK, UMBER_PALE, h(q + 15) * 0.8), 1); }
  }
}
function roundStone(x, y, r, n) {
  const ring = (k = 1, dx = 0, dy = 0) => curve(Array.from({ length: 7 }, (_, i) => { const a = i / 7 * Math.PI * 2 + n, q = r * k * (0.84 + 0.22 * hash(n, i, 98)); return [x + dx * r + Math.cos(a) * q * 1.05, y + dy * r + Math.sin(a) * q * 0.95]; }), 3, true), c = blend(blend(UMBER, STONE[1], 0.45), UMBER_PALE, 0.15 + 0.4 * hash(n, 1, 99));
  area([ring()]); wash(C.abyss, 0.95); area([ring(0.93)]); wash(blend(c, UMBER_DARK, 0.62), 1); area([ring(0.74, -0.08, -0.14)]); wash(c, 1);
}
/** Rubble. A stone that is cut by the side of the piece must be the same in every piece: one at each Block's middle, one half way between two. */
function rubble(X, Y, bits, v) {
  const has = [bits & 1, bits & 2, bits & 4, bits & 8], parts = filled(X, Y, bits, rounded(v, 0.13, 0.34), () => blend(C.abyss, UMBER_DARK, 0.35)); trimLoose(parts, v, 3);
  const corners = [[0, 0], [1, 0], [1, 1], [0, 1]];
  corners.forEach(([u, w], k) => { if (has[k]) roundStone(X + u, Y + w, 0.33, 3); });
  corners.forEach(([u, w], k) => { const [p, q] = corners[(k + 1) % 4]; if (has[k] && has[(k + 1) % 4]) roundStone(X + (u + p) / 2, Y + (w + q) / 2, 0.17, 5); });
  if (bits === 15) { roundStone(X + 0.5, Y + 0.5, [0.31, 0.24, 0.29, 0.2][v], 7 + v); if (v % 2) for (const [u, w, r] of [[0.29, 0.71, 0.09], [0.73, 0.3, 0.07]]) roundStone(X + u, Y + w, r, 12 + v); }
  // Along an edge two or three smaller ones, which never reach the sides.
  else for (const { line, type, turn } of parts) { const list = type === 'side' ? [[0.3, 0.1], [0.72, 0.08]] : type === 'corner' ? [[0.55, 0.1]] : [[0.5, 0.15]]; list.forEach(([t, r], k) => { const p = line[Math.round(t * (line.length - 1))], q = line[Math.min(line.length - 1, Math.round(t * (line.length - 1)) + 1)], [nx, ny] = looks(p, q), back = up(type, turn) ? -0.02 : 0.02; roundStone(p[0] - nx * (r - 0.13 + back) * 0.9 + 0.05 * (v - 0.5), p[1] - ny * (r - 0.13 + back) * 0.9, r + 0.02 * v, 20 + k + turn + v * 5); }); }
}
/** A slope is one Block by itself, not four quarters. It overlaps its two neighbours a little, to hide their edges. */
function slopePiece(X, Y, turn, v) {
  const h = k => hash(turn, v, 560 + k), cut = [[1, 0], [0.76 + 0.03 * h(0), 0.24 + 0.1 * (h(1) - 0.5)], [0.5 + 0.1 * (h(2) - 0.5), 0.5 + 0.1 * (h(3) - 0.5)], [0.24, 0.76 + 0.1 * (h(4) - 0.5)], [0, 1]];
  const line = turnedBy(cut, turn).map(([u, w]) => [X + u, Y + w]), loop = turnedBy([...cut, [-0.1, 0.9], [-0.1, -0.1], [0.9, -0.1]], turn).map(([u, w]) => [X + u, Y + w]);
  area([loop]); lift((i, a) => { const u = (i % W + 0.5) / B - X, w = (Math.floor(i / W) + 0.5) / B - Y; ground[i] = a; paint.put(i, stone((u + 1.5) % 1, (w + 1.5) % 1, 30 + turn * 2 + v, 0), a); });
  trimStone([{ line }], v);
}

// ---------------------------------------------------------------- The set
const COMMON = new Set([3, 6, 9, 12, 1, 2, 4, 8, 7, 11, 13, 14]), FILLINGS = 4;
const kit = { stone: {}, silt: {}, rubble: {}, slope: {}, ore: [{}, {}], seam: { across: [], upright: [] }, grass: [], roots: [], feet: {} };
function drawSet() {
  const makers = {
    stone: (bits, v) => piece('stone', (X, Y) => trimStone(filled(X, Y, bits, chipped(v), (u, w) => stone(u, w, bits + v * 16)), v)),
    silt: (bits, v) => piece('silt', (X, Y) => { const parts = filled(X, Y, bits, rounded(v), (u, w) => silt(u, w, bits + v * 16)); for (let k = 0; k < 8; k++) { const h = q => hash(bits * 9 + k, v, 570 + q), u = X + 0.1 + 0.8 * h(0), w = Y + 0.1 + 0.8 * h(1), r = 0.01 + 0.03 * h(2) ** 3; pen([[u, w], [u + r * 1.6, w + r * 0.4]], r * 2 * B); wash(h(3) < 0.55 ? UMBER_PALE : C.abyss, 0.45, ground); } trimLoose(parts, v, 2); }),
    rubble: (bits, v) => piece('rubble', (X, Y) => rubble(X, Y, bits, v))
  };
  for (const [name, make] of Object.entries(makers)) for (let bits = 1; bits < 16; bits++) kit[name][bits] = Array.from({ length: bits === 15 ? FILLINGS : COMMON.has(bits) ? 2 : 1 }, (_, v) => make(bits, v));
  for (let turn = 0; turn < 4; turn++) kit.slope[turn] = [0, 1].map(v => piece('slope', (X, Y) => slopePiece(X, Y, turn, v), 1.2, -0.1));
  // Ore: which of its four sides go on into another ore Block, 16 cases.
  const sides = [[0, -1], [1, 0], [0, 1], [-1, 0]];
  for (let v = 0; v < 2; v++) for (let bits = 0; bits < 16; bits++) kit.ore[v][bits] = piece('ore', (X, Y, p) => {
    for (let y = (AT - ROOM) * B; y < (AT + 1 + ROOM) * B; y++) ground.fill(1, y * W + (AT - ROOM) * B, y * W + (AT + 1 + ROOM) * B);
    const all = []; ore([[X, Y], ...sides.filter((_, k) => bits & 1 << k).map(([i, j]) => [X + i, Y + j])], { key: (x, y) => x % 1 ? [71, 5] : y % 1 ? [72, 6] : [73 + v, 7], stars: all });
    p.stars.push([clamp(all[0][0] - X, 0.25, 0.75), clamp(all[0][1] - Y, 0.25, 0.75)]); // Its own star is the first.
  });
  const crackLine = (n, w) => Array.from({ length: 9 }, (_, k) => [k / 8, 0.5 + 0.13 * Math.sin(Math.PI * k / 8) * (hash(k, n, 580) * 2 - 1)]).map(([a, b]) => w ? [b, a] : [a, b]);
  for (const [name, w] of [['across', 0], ['upright', 1]]) for (let v = 0; v < 2; v++) kit.seam[name].push(piece('seam', (X, Y) => { const l = crackLine(v + w * 2, w).map(([a, b]) => [X + a, Y + b]); pen(l, t => 5 + 5 * Math.sin(Math.PI * t)); wash(C.abyss, 0.85); }));
  for (let v = 0; v < 3; v++) kit.grass.push(piece('grass', (X, Y) => { for (let k = 0; k < 13; k++) { const h = q => hash(k, v, 590 + q), clump = Math.sin(Math.PI * (k + 0.5) / 13) * (0.4 + 0.6 * h(3)); if (h(0) < 0.25) continue; blade(X + (k + h(1)) / 13, Y + 0.5, (0.06 + 0.17 * clump) * (0.6 + 0.8 * h(2)), 0.09 * (h(4) - 0.35), k % 3 === 0); } }));
  for (let v = 0; v < 2; v++) kit.roots.push(piece('roots', (X, Y) => { for (let k = 0; k < 2; k++) { const h = q => hash(k, v, 600 + q), x = X + 0.2 + 0.6 * h(0), tall = 0.18 + 0.28 * h(1); pen(Array.from({ length: 7 }, (_, q) => [x + 0.06 * noise(x * 3, q * 0.5, 185) * q / 6, Y + 0.47 + tall * q / 6]), q => 2.6 * (1 - q * 0.8)); wash(blend(C.ink, C.mid, 0.25), 1); } }));
  for (const way of [-1, 1]) kit.feet[way] = piece('feet', (X, Y) => { for (let k = 0; k < 5; k++) { const h = q => hash(k, way, 610 + q), r = 0.034 + 0.03 * h(0) * (1 - k / 7); const x = X + 0.5 + way * (0.07 + 0.38 * (k / 5) ** 1.2), y = Y + 0.5 - r * 0.7, ring = (q, d = 0) => curve(Array.from({ length: 5 }, (_, i) => { const a = i / 5 * Math.PI * 2 + 6 * h(2), w = r * q * (0.85 + 0.3 * h(3 + i)); return [x - d * r * 0.4 + Math.cos(a) * w * 1.25, y - d * r + Math.sin(a) * w]; }), 2, true); area([ring(1.25)]); wash(C.abyss, 0.7); area([ring(1)]); wash(blend(STONE[0], UMBER_DARK, 0.4), 1); area([ring(0.72, 0.28)]); wash(blend(STONE[1], PALE, 0.5), 1); } });
}
/** The whole set on one sheet, in plain light. */
function saveSet() {
  const cell = 84, cols = 22, spots = []; let x = 0, y = 0, last = null;
  for (const p of set) { if (last && p.group !== last && (['silt', 'rubble', 'ore', 'slope', 'seam'].includes(p.group)) || x >= cols) { x = 0; y += last !== p.group && x !== 0 ? 1.25 : 1; } spots.push([x++, y, p]); last = p.group; }
  const width = cols * cell + 24, height = Math.ceil((y + 1) * cell) + 24, data = Buffer.alloc(width * height * 4), back = light('#3c4650');
  for (let i = 0; i < width * height; i++) { for (let k = 0; k < 3; k++) data[i * 4 + k] = 255 * fromLinear(back[k]); data[i * 4 + 3] = 255; }
  for (const [cx, cy, p] of spots) for (let j = 0; j < p.w; j++) for (let i = 0; i < p.w; i++) {
    const q = j * p.w + i, o = ((Math.round(cy * cell) + 12 + j + Math.round((72 - p.w) / 2)) * width + cx * cell + 18 + i + Math.round((60 - p.w) / 2)) * 4;
    for (let k = 0; k < 3; k++) data[o + k] = 255 * fromLinear(clamp(mix(back[k], mix(p.rgb[q * 3 + k] * (p.group === 'ore' ? 1.1 : 2.6), EDGE[k] * 1.5, p.line[q]), Math.max(p.alpha[q], p.line[q])) + p.glow[q * 3 + k] * 0.5));
  }
  writePng(join(here, 'way-c-pieces.png'), { width, height, data });
  const count = {}; for (const p of set) count[p.group] = (count[p.group] ?? 0) + 1;
  say(`way-c-pieces.png: ${set.length} pieces, ${Object.entries(count).map(([k, v]) => `${k} ${v}`).join(', ')}`);
}

// ---------------------------------------------------------------- Putting the cave together
const natural = k => k && k !== 'built', whole = (x, y) => letter(x, y) !== 'q' && kind(x, y), plan = [], pick = (list, x, y, s) => list[Math.floor(hash(x, y, s) * list.length)];
/** Lays a piece down with its upper left corner at (x, y). use: which of its four quarters are laid. */
const layDown = (p, x, y, { use, over } = {}) => plan.push({ p, x, y, use, over });
function put({ p, x, y, use, over }, what) {
  const x0 = Math.round((x + p.off) * B), y0 = Math.round((y + p.off) * B);
  for (let j = 0; j < p.w; j++) for (let i = 0; i < p.w; i++) {
    const px = x0 + i, py = y0 + j; if (px < 0 || py < 0 || px >= W || py * W >= N || use && !use[(j >= p.w / 2 ? 2 : 0) + (i >= p.w / 2 ? 1 : 0)]) continue;
    what(py * W + px, j * p.w + i, p, over);
  }
}
function assemble() {
  for (let gy = 0; gy <= ROWS; gy++) for (let gx = 0; gx <= COLS; gx++) {
    const four = [[-1, -1], [0, -1], [-1, 0], [0, 0]].map(([i, j]) => [gx + i, gy + j]), kinds = four.map(([x, y]) => whole(x, y)), bits = (kinds[0] ? 1 : 0) + (kinds[1] ? 2 : 0) + (kinds[3] ? 4 : 0) + (kinds[2] ? 8 : 0);
    // A quarter of air belongs to the ground under or over it, else to the one beside it.
    const owner = kinds.map((k, n) => k || kinds[n ^ 2] || kinds[n ^ 1] || kinds[n ^ 3]);
    for (const m of ['stone', 'silt', 'rubble']) if (kinds.includes(m)) layDown(pick(kit[m][bits], gx, gy, 700), gx - 0.5, gy - 0.5, { use: owner.map(k => k === m) });
  }
  each((x, y) => { const s = slope(x, y); if (s) { const turn = { '-1,-1': 0, '1,-1': 1, '1,1': 2, '-1,1': 3 }[s.join()]; layDown(pick(kit.slope[turn], x, y, 701), x, y); } });
}
const orna = [];
function ornaments() {
  const vein = (x, y) => letter(x, y) === 'v', add = (p, x, y, much = 1) => orna.push({ p, x, y, over: much });
  each((x, y, c) => {
    const k = whole(x, y);
    if (natural(k)) for (const [i, j, name] of [[1, 0, 'upright'], [0, 1, 'across']]) { const o = whole(x + i, y + j); if (natural(o) && o !== k) add(pick(kit.seam[name], x, y, 702), x + i / 2, y + j / 2); }
    if (vein(x, y)) { const v = hash(x, y, 703) < 0.5 ? 0 : 1, p = kit.ore[v][(vein(x, y - 1) ? 1 : 0) + (vein(x + 1, y) ? 2 : 0) + (vein(x, y + 1) ? 4 : 0) + (vein(x - 1, y) ? 8 : 0)]; add(p, x, y); for (const [u, w] of p.stars) star(x + u, y + w); }
    if (natural(k) && k !== 'rubble' && !kind(x, y - 1) && !dug(x, y - 1) && hash(x, y, 704) > 0.3) add(pick(kit.grass, x, y, 705), x, y - 0.5);
    if (k === 'stone' && !kind(x, y + 1) && hash(x, y, 706) > 0.5) add(pick(kit.roots, x, y, 707), x, y + 0.5);
    if (k === 'stone' && !kind(x, y - 1) && letter(x, y - 1) !== 'b') for (const way of [-1, 1]) if (whole(x - way, y - 1) === 'stone') add(kit.feet[way], x - (way > 0 ? 0.5 : -0.5), y - 0.5);
  });
}

export function shape() {
  drawSet(); saveSet(); assemble(); ornaments();
  for (const one of plan) put(one, (i, q, p) => { ground[i] = Math.max(ground[i], p.alpha[q]); });
  each((x, y, c) => { if (c === 'B') fill(inBuilt, [[[x, y], [x + 1, y], [x + 1, y + 1], [x, y + 1]]]); });
  for (let i = 0; i < N; i++) if (inBuilt[i]) ground[i] = Math.max(ground[i], inBuilt[i]);
  // The shadow on the wall behind and the dark inside come from the Blocks, not from what is drawn.
  for (const r of borders(kind)) for (const s of r) pieces.push(Object.assign([[s.x, s.y], [s.x + s.dx, s.y + s.dy]], { s, style: s.body }));
  Object.assign(edge, nearest(pieces, 2.4));
  say(`${plan.length} pieces laid for the ground, ${orna.length} on top of it`);
}
/** How dark the inside is: worked out for each half Block and blended between them, as a game would. */
function darkness() {
  const w = COLS * 2 + 1, h = ROWS * 2 + 1, far = new Float32Array(w * h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { let best = 2.5; for (let j = -3; j <= 2; j++) for (let i = -3; i <= 2; i++) { const cx = Math.floor(x / 2) + i, cy = Math.floor(y / 2) + j; if (cx < 0 || cy < 0 || cx >= COLS || cy >= ROWS || whole(cx, cy)) continue; best = Math.min(best, Math.hypot(Math.max(cx - x / 2, 0, x / 2 - cx - 1), Math.max(cy - y / 2, 0, y / 2 - cy - 1))); } far[y * w + x] = best; }
  return (x, y) => { const u = clamp(x * 2, 0, w - 1.001), v = clamp(y * 2, 0, h - 1.001), i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, o = j * w + i; return mix(mix(far[o], far[o + 1], a), mix(far[o + w], far[o + w + 1], a), b); };
}
export function body() {
  const far = darkness();
  for (let i = 0; i < N; i++) if (ground[i] > 0) deep[i] = smooth(0.3, 1.5, far((i % W + 0.5) / B, (Math.floor(i / W) + 0.5) / B));
  for (const one of plan) put(one, (i, q, p) => { const a = p.alpha[q]; if (a <= 0 && !p.line[q]) return; paint.put(i, [p.rgb[q * 3], p.rgb[q * 3 + 1], p.rgb[q * 3 + 2]], a); rim[i] = Math.max(rim[i] * (1 - a), p.line[q]); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] = shine.rgb[i * 3 + k] * (1 - a) + p.glow[q * 3 + k]; });
  const lines = rim.slice(); rim.fill(0);
  for (const one of orna.filter(o => o.p.group === 'seam' || o.p.group === 'ore')) put(one, over);
  for (let i = 0; i < N; i++) rim[i] = lines[i];
  say('the ground');
  boards(); dressed(); cracks(); each((x, y, c) => { if (c === 'B' && !kind(x, y - 1)) { pen([[x, y], [x + 1, y]], 3.6); lift((i, a) => { rim[i] = Math.max(rim[i], a); }); } });
  drawLines();
  for (const one of orna.filter(o => o.p.group !== 'seam' && o.p.group !== 'ore')) put(one, over);
  say('what grows on it');
}
function over(i, q, p) { const a = p.alpha[q]; if (a <= 0) return; paint.put(i, [p.rgb[q * 3], p.rgb[q * 3 + 1], p.rgb[q * 3 + 2]], a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] = shine.rgb[i * 3 + k] * (1 - a) + p.glow[q * 3 + k]; if (p.group === 'ore') deep[i] *= mix(1, p.lifts[q], 1 - smooth(1.5, 2.3, edge.far[i])); }
