// Cuts the painted Gulp and Crumb (art/meadow-repaint-1) into the pieces that move, at the size the game needs, in the form of the players' parts.
//   node docs/design-system/tools/gulp-crumb-parts.mjs        writes art/gulp-crumb/gulp.png, gulp.json, crumb.png and crumb.json
// Nothing is painted anew. What lies behind a cut is made from the painting beside it; the red edge of the warning is worked out from the outline of the jelly.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Picture, clamp, copy, smooth, thin } from './painted.mjs';
import { real, soft } from './drawn.mjs';
import { writePng } from './sheet.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), from = join(home, 'art/meadow-repaint-1'), to = join(home, 'art/gulp-crumb');
export const PER = 200; // Pixels for a Block: 2.6 times what a screen of 1920 x 1080 shows.
const load = sheet => { const q = Picture.open(join(from, sheet + '-cuts.png')), list = JSON.parse(readFileSync(join(from, sheet + '-cuts.json'), 'utf8')); return name => { const { box: [l, t, r, b], pivot: [x, y] } = list[name], to = new Picture(r - l, b - t); for (let v = 0; v < to.h; v++) to.p.set(q.p.subarray(((v + t) * q.w + l) * 4, ((v + t) * q.w + r) * 4), v * to.w * 4); return { q: to, at: [x - l, y - t] }; }; };
/** A piece of a cut: its box, and its hinge, both in pixels of the cut. */
const piece = ({ q }, [l, t, r, b], at) => { const to = new Picture(r - l, b - t); for (let v = Math.max(0, -t); v < to.h && v + t < q.h; v++) for (let u = 0; u < to.w; u++) { if (u + l < 0 || u + l >= q.w) continue; const i = ((v + t) * q.w + u + l) * 4; to.p.set(q.p.subarray(i, i + 4), (v * to.w + u) * 4); } return { q: to, at: [at[0] - l, at[1] - t] }; };
/** Makes it smaller by averaging. sx, sy: pixels of the sheet for one of the cut. */
function sized({ q, at }, sx, sy = sx) {
  const w = Math.ceil(q.w * sx) + 2, h = Math.ceil(q.h * sy) + 2, to = new Picture(w, h), nx = Math.max(2, Math.ceil(2 / sx)), ny = Math.max(2, Math.ceil(2 / sy)), c = [0, 0, 0, 0];
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const o = (y * w + x) * 4; for (let v = 0; v < ny; v++) for (let u = 0; u < nx; u++) { q.at((x - 1 + (u + .5) / nx) / sx, (y - 1 + (v + .5) / ny) / sy, c); for (let k = 0; k < 4; k++) to.p[o + k] += c[k] / nx / ny; } }
  return { q: to, at: [at[0] * sx + 1, at[1] * sy + 1] };
}
/** Without its empty edges; the hinge may then lie outside. */
function trimmed({ q, at }) { let l = q.w, t = q.h, r = 0, b = 0; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .002) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } return piece({ q }, [l - 1, t - 1, r + 1, b + 1], at); }
/** Rows of parts, 6 pixels of air round each, as in Resources/Figures. y is counted from the top. */
function pack(name, all, wide, more = {}) {
  const parts = Object.fromEntries(Object.entries(all).map(([n, p]) => [n, trimmed(p)]));
  let x = 6, y = 6, row = 0; const list = []; for (const [n, p] of Object.entries(parts)) { if (x + p.q.w + 6 > wide) { x = 6; y += row + 6; row = 0; } list.push({ name: n, x, y, width: p.q.w, height: p.q.h, hingeX: +p.at[0].toFixed(2), hingeY: +p.at[1].toFixed(2) }); x += p.q.w + 6; row = Math.max(row, p.q.h); }
  const sheet = new Picture(wide, Math.ceil((y + row + 6) / 4) * 4); for (const l of list) { const { q } = parts[l.name]; for (let v = 0; v < q.h; v++) sheet.p.set(q.p.subarray(v * q.w * 4, (v + 1) * q.w * 4), ((l.y + v) * wide + l.x) * 4); }
  mkdirSync(to, { recursive: true }); writePng(join(to, name + '.png'), sheet.bytes()); writeFileSync(join(to, name + '.json'), JSON.stringify({ name, pixelsPerUnit: PER, width: wide, height: sheet.h, ...more, parts: list }, null, 1) + '\n'); console.log(name, wide, 'x', sheet.h, (wide * sheet.h * 16 / 3 / 1048576).toFixed(1), 'MB in memory, uncompressed with the smaller copies;', list.length, 'parts');
}
const S = PER / 77;

// ---------------------------------------------------------------- The Gulp. Sizes and places as passed by the Art Director (painted-first-minutes.md), given there in pixels of 77 to a Block.
{
  const cut = load('gulp'), out = {}, whole = (n, w, h) => { const p = cut(n); return sized(p, w * PER / p.q.w, h * PER / p.q.h); };
  const jelly = cut('jelly'); thin(jelly.q, (x, y, i) => .36 + .64 * smooth(.65, .32, jelly.q.p[i * 4 + 1])); out.jelly = sized(jelly, 103 * S / 920, 72 * S / 313);
  { // The warning's edge: a band of full red just inside the outline with a pale line inside it, and for the way down the underside alone, with teeth. White here, so that the game gives it the colour of the danger.
    const j = out.jelly.q, w = j.w + 40, h = j.h + 50, X = 20, Y = 20, full = new Picture(w, h), raw = cut('jelly'), hard = sized(raw, 103 * S / 920, 72 * S / 313).q; for (let y = 0; y < j.h; y++) for (let x = 0; x < j.w; x++) { const A = hard.p[(y * j.w + x) * 4 + 3]; for (let k = 0; k < 4; k++) full.p[((y + Y) * w + x + X) * 4 + k] = A; }
    const D = new Float32Array(w * h).fill(1e6), near = (i, k, c) => { if (D[k] + c < D[i]) D[i] = D[k] + c; }; for (let i = 0; i < w * h; i++) if (full.p[i * 4 + 3] < .5) D[i] = 0;
    for (let y = 1; y < h; y++) for (let x = 1; x < w - 1; x++) { const i = y * w + x; near(i, i - 1, 1); near(i, i - w, 1); near(i, i - w - 1, 1.414); near(i, i - w + 1, 1.414); } for (let y = h - 2; y >= 0; y--) for (let x = w - 2; x > 0; x--) { const i = y * w + x; near(i, i + 1, 1); near(i, i + w, 1); near(i, i + w + 1, 1.414); near(i, i + w - 1, 1.414); }
    const rim = new Picture(w, h), pale = new Picture(w, h), under = new Picture(w, h), underPale = new Picture(w, h), underInk = new Picture(w, h), foot = Y + out.jelly.at[1], set = (q, i, a) => { for (let k = 0; k < 4; k++) q.p[i * 4 + k] = Math.max(q.p[i * 4 + k], a); };
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = y * w + x, d = D[i], band = smooth(4, 6, d) * smooth(19, 16.5, d); if (band) set(rim, i, band); const line = smooth(17.5, 19, d) * smooth(23, 21.5, d); if (line) set(pale, i, line);
      const low = smooth(foot - 46, foot - 34, y); if (band * low) set(under, i, band * low); if (line * low) set(underPale, i, line * low); const cx = x - X - out.jelly.at[0], t = Math.abs(cx) < 104 ? 17 * (1 - Math.abs(((cx + 1000 * 23) % 23) / 23 - .5) * 2) : 0, v = y - (foot - 5); if (v >= 0 && v < t + 1) set(under, i, clamp(t - v + .5)); }
    { const c = real('#0b111b'), R = 4; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { let a = 0; for (let v = -R - 1; v <= R + 1; v++) for (let u = -R - 1; u <= R + 1; u++) { const X2 = x + u, Y2 = y + v; if (X2 < 0 || Y2 < 0 || X2 >= w || Y2 >= h) continue; a = Math.max(a, under.p[(Y2 * w + X2) * 4 + 3] * clamp(R + 1 - Math.hypot(u, v))); } const i = (y * w + x) * 4; for (let k = 0; k < 3; k++) underInk.p[i + k] = c[k] * a; underInk.p[i + 3] = a; } } // Dark round the red, so that it holds on bright grass, on snow and in grey.
    const at = [X + out.jelly.at[0], foot]; out.rim = { q: rim, at }; out.pale = { q: pale, at }; out.underInk = { q: underInk, at }; out.under = { q: under, at }; out.underPale = { q: underPale, at };
    const glow = soft(copy(rim), 7); out.glow = { q: glow, at }; }
  out.eyeA = whole('eyeA', 5.5 / 77, 8 / 77); out.eyeB = whole('eyeB', 5 / 77, 7 / 77);
  out.flowers = whole('flowers', .96, .89); out.wall = whole('wall', .92, .90); out.hive = whole('hive', .93, .94); out.lamp = whole('lamp', .65, .99); out.bag = whole('bag', .86, .94);
  // The gate: two posts and the leaf between them. The leaf hangs on the tall post, which is the side that guards. Its free ends lie over the short post: that post is made whole again from its own wood between the rails.
  const gate = cut('gate'), g = [.90 * PER / gate.q.w, 1.015 * PER / gate.q.h], H = gate.q.h, none = (q, x, y) => q.p.fill(0, (y * q.w + x) * 4, (y * q.w + x) * 4 + 4), edge = y => y < 54 ? 326 : 333 - (y - 54) / 210 * 6; // edge: where the ink line of the tall post begins, row by row.
  const short = piece(gate, [0, 0, 90, H], gate.at); for (let y = 92; y < H; y++) for (let x = 60; x < 90; x++) { if (x > 84) none(short.q, x, y); else if (y > 92 && y < 142 || y > 212 && y < 270) short.q.p.copyWithin((y * 90 + x) * 4, (200 * 90 + x) * 4, (200 * 90 + x + 1) * 4); }
  const leaf = piece(gate, [71, 60, 342, H], [334, H]); for (let y = 0; y < leaf.q.h; y++) { const Y = y + 60, stop = Math.floor(edge(Y)) - 2 - 71, row = y * leaf.q.w; for (let x = 0; x < 20; x++) if (Y < 95 && (x < 14 || Y < 88) || x < 14 && ( Y > 139 && Y < 221 || Y > 271)) none(leaf.q, x, y); for (let x = stop; x < leaf.q.w; x++) leaf.q.p.copyWithin((row + x) * 4, (row + stop - 1) * 4, (row + stop) * 4); }
  out.leaf = sized(leaf, ...g); out.short = sized(short, ...g);
  const post = piece(gate, [320, 0, gate.q.w, H], [334, H]); for (let y = 0; y < H; y++) for (let x = 0; x < 20; x++) if (x + 320 < edge(y)) none(post.q, x, y);
  { const big = sized(post, ...g), m = 5, q = new Picture(big.q.w + m, big.q.h), ink = real('#0b111b'), A = (x, y) => x < 0 || x >= big.q.w ? 0 : big.q.p[(y * big.q.w + x) * 4 + 3]; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) { const o = (y * q.w + x) * 4; let a = 0; if (x > 20) for (let k = 0; k <= m; k++) a = Math.max(a, A(x - k, y)); const s = A(x, y); for (let k = 0; k < 3; k++) q.p[o + k] = (x < big.q.w ? big.q.p[(y * big.q.w + x) * 4 + k] : 0) + ink[k] * a * (1 - s); q.p[o + 3] = s + a * (1 - s); } out.post = { q, at: big.at }; } // Its outer edge is heavier, so that one sees which side guards.
  pack('gulp', out, 1024);
}
// ---------------------------------------------------------------- Crumb. The head turns on the brass neck, the shoes go under the apron, the arm lies behind the body as in the painting.
{
  const cut = load('crumb'), out = {}, k = 103 / 996 * S, body = cut('body'), [px, py] = body.at, NECK = [312, 455], HEM = 896;
  const row = (q, y, to0, to1) => { for (let v = to0; v < to1; v++) q.p.copyWithin(v * q.w * 4, y * q.w * 4, (y + 1) * q.w * 4); };
  { const head = piece(body, [0, 0, body.q.w, 520], NECK), { q } = head; row(q, 452, 453, 480); q.p.fill(0, 480 * q.w * 4); for (let y = 440; y < 480; y++) for (let x = 0; x < q.w; x++) if (x < 276 || x > 366) q.p.fill(0, (y * q.w + x) * 4, (y * q.w + x) * 4 + 4); out.head = sized(head, k); }
  { const trunk = piece(body, [0, 0, body.q.w, body.q.h], [px, py]), { q } = trunk; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) { const collar = 453 + (x < 276 ? (276 - x) * -.02 : 0), i = (y * q.w + x) * 4; if (y < collar || y > HEM + 16) q.p.fill(0, i, i + 4); } out.body = sized(trunk, k); }
  for (const [name, l, r] of [['shoeA', 96, 288], ['shoeB', 288, 482]]) { const shoe = piece(body, [l, 870, r, body.q.h], [(l + r) / 2, py]), { q } = shoe; row(q, 45, 0, 45); out[name] = sized(shoe, k); }
  const arm = cut('arm'), bun = cut('bun'); out.arm = sized(arm, .053 * S); out.bun = sized(bun, 23 * S / bun.q.w);
  const rel = ([x, y]) => [+((x - px) * k / PER).toFixed(4), +((py - y) * k / PER).toFixed(4)]; // Places on the body, from the middle of the feet, right and up in Blocks.
  pack('crumb', out, 512, { rig: { neck: rel(NECK), shoeA: rel([192, py]), shoeB: rel([385, py]), elbow: [+(13.74 / 77).toFixed(4), +(38.37 / 77).toFixed(4)], hand: rel([95, 540]) } });
}
