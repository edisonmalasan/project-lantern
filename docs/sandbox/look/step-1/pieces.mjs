// The single pieces of the ground: what players build, cracks, the aim frame, crumbs and what grows. Writes the sheets ground and marks, and stones.json.
//   node docs/sandbox/look/step-1/pieces.mjs
import { join } from 'node:path';
import { writeFileSync } from 'node:fs';
import { clamp, mix, light, blend, curve, hash, noise } from '../brush.mjs';
import { C, EDGE as WHITE_EDGE, PALE, STONE, UMBER, UMBER_DARK, UMBER_PALE, grey, say } from '../cave.mjs';
import { GLINT } from '../made.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { pebble, strew } from './ground.mjs';
import { here, pieces } from './list.mjs';

const EDGE = WHITE_EDGE.map(v => v * 0.62), INK = C.abyss.map(v => v * 0.8), PAPER = light('#efe8d8'), box = (l, t, r, b) => [[l, t], [r, t], [r, b], [l, b]], times = (c, k) => c.map(v => v * k);
/** A colour with the tint of another and its own lightness (the L of OKLab). */
const tinted = (c, tint) => { const L = ([r, g, b]) => 0.2104542553 * Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b) + 0.793617785 * Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b) - 0.0040720468 * Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b); return times(tint, (L(c) / L(tint)) ** 3); };
const WARM_STONE = blend(grey(C.far, 0.85), UMBER, 0.45); // As warm as this the built stone looked like wood beside a lamp. Now it has the cool tint of the large stone drawing, taken from its middle colour.
const COLOUR = Object.fromEntries(Object.entries({ stone: tinted(WARM_STONE, light('#4c585f')), mortar: WARM_STONE, timber: blend(light('#665b4a'), grey(light('#665b4a'), 1), 0.4), hard: light('#56636e'), brick: blend(light('#6f625a'), UMBER, 0.35) }).map(([k, c]) => [k, times(c, 0.74)])); // No wall in lamp light is brighter or warmer than a Lantern Spirit before it.

// ---------------------------------------------------------------- What a player built: one cut piece for each Block, straight joints, nothing chipped
const built = {
  stone(p, h) {
    const face = times(COLOUR.stone, 0.62 + 0.2 * h(0)); p.lay(p.area(box(0, 0, 1, 1)), INK).lay(p.area(box(0.03, 0.03, 0.97, 0.97)), (x, y) => times(face, 1 + 0.07 * noise(x * 5 + h(1) * 90, y * 5, 700)));
    p.lay(p.line([[0.05, 0.95], [0.05, 0.05], [0.95, 0.05]], 0.028), PALE, 0.3).lay(p.line([[0.95, 0.07], [0.95, 0.95], [0.06, 0.95]], 0.036), INK, 0.45);
    for (let k = 0; k < 9; k++) for (const [y, way] of [[0.09, 1], [0.91, -1]]) { const u = 0.12 + k * 0.095 + 0.02 * h(10 + k), long = 0.05 + 0.03 * h(20 + k + way); p.lay(p.line([[u, y], [u - 0.012 * way, y + long * way]], 0.024), INK, 0.34); }
    for (let k = 0; k < 6; k++) p.lay(p.dot(0.2 + 0.6 * h(30 + k), 0.24 + 0.52 * h(40 + k), 0.012 + 0.012 * h(50 + k)), INK, 0.45);
  },
  timber(p, h) { // Two planed beams that lie flat, held by a peg at each end.
    p.lay(p.area(box(0, 0, 1, 1)), INK);
    for (const n of [0, 1]) { const t = n * 0.5, tone = 0.78 + 0.3 * h(n), grain = (x, y) => times(COLOUR.timber, tone * (1 + 0.1 * noise(x * 1.4 + 9 * h(2), y * 26 + n * 7, 701) + 0.12 * noise(x * 0.8, y * 9 + 20 * h(3), 702) - 0.28 * ((y - t) / 0.5 - 0.5)));
      p.lay(p.area(box(0.025, t + 0.025, 0.975, t + 0.475)), grain).lay(p.line([[0.04, t + 0.045], [0.96, t + 0.045]], 0.024), light('#b5a88c'), 0.45);
      for (const x of [0.11, 0.89]) p.lay(p.dot(x, t + 0.25, 0.042), INK, 0.8).lay(p.dot(x, t + 0.255, 0.028), times(COLOUR.timber, 0.55)); if (h(4 + n) > 0.55) { const x = 0.3 + 0.4 * h(6 + n), y = t + 0.17 + 0.16 * h(8 + n); p.lay(p.line([[x - 0.05, y], [x + 0.05, y]], 0.05), times(COLOUR.timber, 0.4), 0.8); } }
  },
  hard(p, h) { // Two or three upright facets of the column it was cut from, between straight joints. No bevel and no shine, or it is glass.
    const many = h(0) > 0.45 ? 3 : 2, cuts = [0.03, ...(many === 3 ? [0.26 + 0.12 * h(1), 0.62 + 0.14 * h(2)] : [0.4 + 0.24 * h(1)]), 0.97], tone = many === 3 ? [1.2, 0.86, 0.56] : [1.05, 0.62]; p.lay(p.area(box(0, 0, 1, 1)), INK);
    for (let k = 0; k < many; k++) { const c = times(COLOUR.hard, tone[k] * (0.92 + 0.16 * h(5 + k))); p.lay(p.area(box(cuts[k], 0.03, cuts[k + 1], 0.97)), (x, y) => times(c, 1 + 0.09 * noise(x * 17 + 40 * h(3), y * 0.9, 705) + 0.05 * noise(x * 5, y * 2.5 + 9 * h(4), 706))); if (k) p.lay(p.line([[cuts[k], 0.03], [cuts[k], 0.97]], 0.022), k === 1 ? PALE : INK, k === 1 ? 0.22 : 0.4); }
  },
  brick(p, h) { // Four courses, half a brick to the side in each second one. It joins itself.
    p.lay(p.area(box(0, 0, 1, 1)), times(UMBER_DARK, 0.6));
    for (let r = 0; r < 4; r++) for (let k = 0; k < 3; k++) { const l = k * 0.5 - (r % 2) * 0.25, a = Math.max(0, l + 0.018), b = Math.min(1, l + 0.482), t = r * 0.25 + 0.018; if (b - a < 0.02) continue; const edge = l < 0 || l + 0.5 > 1, c = times(COLOUR.brick, 0.82 + (edge ? 0.1 : 0.42 * h(r * 3 + k))); p.lay(p.area(box(a, t, b, t + 0.214)), c).lay(p.line([[a, t + 0.018], [b, t + 0.018]], 0.024), PALE, 0.3).lay(p.line([[a, t + 0.2], [b, t + 0.2]], 0.026), INK, 0.35); }
  },
  glass(p, h) { // Four panes in a lead frame. One sees through; only slanted streaks say that something is there.
    const tint = grey(light('#9fb2b4'), 0.5); p.lay(p.area(box(0, 0, 1, 1)), tint, 0.13);
    for (const [a, w] of [[0.18 + 0.2 * h(0), 0.12], [0.42 + 0.2 * h(0), 0.045]]) p.lay(p.area([[a, 0.04], [a + w, 0.04], [a + w - 0.34, 0.96], [a - 0.34, 0.96]].map(([x, y]) => [clamp(x + 0.2, 0.04, 0.96), y])), PALE, 0.28);
    for (const l of [[[0, 0.03], [1, 0.03]], [[0, 0.97], [1, 0.97]], [[0.03, 0], [0.03, 1]], [[0.97, 0], [0.97, 1]]]) p.lay(p.line(l, 0.075), INK).lay(p.line(l, 0.036), times(C.steel, 0.26));
    for (const l of [[[0.5, 0.05], [0.5, 0.95]], [[0.05, 0.5], [0.95, 0.5]]]) p.lay(p.line(l, 0.05), INK, 0.9).lay(p.line(l, 0.022), times(C.steel, 0.22)); p.lay(p.dot(0.5, 0.5, 0.045), INK).lay(p.dot(0.5, 0.5, 0.026), times(C.steel, 0.3));
  }
};
/** The pale flat cap on the top of a built wall: this is where one stands. */
const cap = kind => p => {
  const c = { stone: blend(COLOUR.stone, PALE, 0.25), timber: blend(COLOUR.timber, light('#b5a88c'), 0.35), hard: times(COLOUR.hard, 1.15), brick: blend(COLOUR.mortar, PALE, 0.15), glass: times(C.steel, 0.3) }[kind];
  p.lay(p.area(box(0, 0, 1, 0.2)), INK).lay(p.area(box(0, 0.012, 1, 0.165)), (x, y) => times(c, 1 - 1.6 * (y - 0.04) + (kind === 'timber' ? 0.12 * noise(x * 1.2, y * 30, 703) : 0))).lay(p.line([[-0.1, 0.022], [1.1, 0.022]], 0.05), EDGE);
};

// ---------------------------------------------------------------- The platform: light planks on short braces. One can drop through it, so it is thin
function platform(left, right) {
  return p => {
    const wood = times(COLOUR.timber, 0.95), brace = (x, way) => { p.lay(p.area(box(x - 0.09, 0.18, x + 0.09, 0.5)), INK).lay(p.area(box(x - 0.05, 0.18, x + 0.05, 0.47)), times(wood, 0.62)); p.lay(p.line([[x, 0.46], [x + way * 0.27, 0.22]], 0.15), INK).lay(p.line([[x, 0.46], [x + way * 0.27, 0.22]], 0.085), times(wood, 0.7)); };
    if (left) brace(0.2, 1); if (right) brace(0.8, -1);
    const l = left ? 0.02 : 0, r = right ? 0.98 : 1; p.lay(p.area(box(l, 0, r, 0.29)), INK);
    for (const [a, b, n] of [[l + (left ? 0.025 : 0), 0.52, 1], [0.55, r - (right ? 0.025 : 0), 2]]) p.lay(p.area(box(a, 0.03, b, 0.255)), (x, y) => times(wood, 1.05 + 0.12 * noise(x * 1.5 + n * 9, y * 22, 704) - 1.1 * (y - 0.13)));
    for (const x of [0.46, 0.61]) p.lay(p.dot(x, 0.14, 0.026), INK, 0.8).lay(p.dot(x, 0.135, 0.017), C.steel, 0.6);
    p.lay(p.line([[left ? 0.035 : -0.1, 0.029], [right ? 0.965 : 1.1, 0.029]], 0.058), EDGE);
  };
}

// ---------------------------------------------------------------- Half dug
function crack(p, x, y, a, long, wide, colour, seed) {
  const pts = [[x, y]]; let turn = a;
  for (let k = 0; k < Math.ceil(long / 0.08); k++) { turn += (hash(seed, k, 710) - 0.5) * 1.15; x = clamp(x + Math.cos(turn) * 0.08, 0.03, 0.97); y = clamp(y + Math.sin(turn) * 0.08, 0.03, 0.97); if (Math.min(x, y, 1 - x, 1 - y) <= 0.03) break; pts.push([x, y]); if (k > 0 && wide > 0.03 && hash(seed, k, 711) > 0.58) crack(p, x, y, turn + (hash(seed, k, 712) > 0.5 ? 0.9 : -0.9), long * 0.45, wide * 0.55, colour, seed * 7 + k + 1); }
  p.lay(p.line(pts, t => wide * 2.2 * (1 - t * 0.8)), INK, 0.85).lay(p.line(pts, t => wide * (1 - t * 0.75)), colour, 0.95);
}
const cracks = loose => (p, h, k) => { const [many, long, wide] = [[3, 0.22, 0.03], [5, 0.34, 0.038], [6, 0.5, 0.046]][k]; for (let n = 0; n < many; n++) crack(p, 0.46, 0.5, n * 6.283 / [5, 5, 6][k] * (k ? 1 : 1.6) + (loose ? 0.75 : 0.4), long * (0.85 + 0.3 * hash(n, loose ? 1 : 2, 713)), wide * (loose ? 0.85 : 1), loose ? UMBER_PALE : times(C.steel, 1.05), n + (loose ? 40 : 1)); };

// ---------------------------------------------------------------- The Block you aim at. Not thread blue, which means "hold here"
const CORNERS = [[-0.5, -0.5, 1, 1], [0.5, -0.5, -1, 1], [0.5, 0.5, -1, -1], [-0.5, 0.5, 1, -1]], corners = (p, much = 1) => { for (const [x, y, i, j] of CORNERS) { const l = [[x + i * 0.22, y], [x, y], [x, y + j * 0.22]]; p.lay(p.line(l, 0.1), INK, 0.85 * much).lay(p.line(l, 0.055), PAPER, much); } };
const aim = {
  aim(p) { const l = [...box(-0.5, -0.5, 0.5, 0.5), [-0.5, -0.5]]; p.lay(p.line(l, 0.075), INK, 0.85).lay(p.line(l, 0.032), PAPER, 0.75); for (const [x, y, i, j] of CORNERS) p.lay(p.line([[x + i * 0.22, y], [x, y], [x, y + j * 0.22]], 0.055), PAPER); },
  'aim-far'(p) { corners(p, 0.5); },
  'aim-no'(p) { // Broken across, and the two halves have slipped: the shape says no, without a colour.
    for (const [dx, dy, l] of [[-0.05, 0.045, [[0.02, -0.44], [-0.06, -0.5], [-0.5, -0.5], [-0.5, 0.5], [-0.2, 0.5], [-0.12, 0.42]]], [0.05, -0.045, [[0.12, -0.42], [0.2, -0.5], [0.5, -0.5], [0.5, 0.5], [0.06, 0.5], [-0.02, 0.44]]]]) { const at = l.map(([x, y]) => [x + dx, y + dy]); p.lay(p.line(at, 0.09), INK, 0.85).lay(p.line(at, 0.045), PAPER); }
  }
};

// ---------------------------------------------------------------- Small things that fly, fall and grow
function crumb(p, h, k) {
  const c = [grey(light('#a9adab'), 0.6), light('#a89c84'), light('#a59b8a')][Math.floor(k / 3)], dark = times(c, 0.45), rim = l => p.lay(p.line([...l, l[0]], 0.022), INK, 0.8);
  if (k < 3) { const l = Array.from({ length: 5 }, (_, i) => { const a = (i + 0.5 * h(i)) / 5 * 6.283, r = 0.062 + 0.034 * h(10 + i); return [Math.cos(a) * r * 1.1, Math.sin(a) * r]; }); rim(l); p.lay(p.area(l), dark).lay(p.area([l[4], l[3], [0.01, 0.01], l[0]].map(([x, y]) => [x * 0.92 - 0.004, y * 0.92 - 0.006])), c); }
  else if (k < 6) { const a = 0.5 * (h(1) - 0.5), n = 0.02 + 0.012 * h(2), l = [[-0.1, -n], [0.04, -n * 1.3], [0.105, 0], [0.05, n * 0.4], [0.075, n * 1.4], [-0.095, n]].map(([x, y]) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)]); rim(l); p.lay(p.area(l), dark).lay(p.line([l[0], l[1], l[2]], 0.022), c); }
  else { const r = 0.05 + 0.022 * h(1), ring = (q, y = 0) => curve(Array.from({ length: 6 }, (_, i) => { const a = i / 6 * 6.283; return [Math.cos(a) * r * q * (0.85 + 0.35 * h(20 + i)), Math.sin(a) * r * q * (0.8 + 0.3 * h(20 + i)) + y]; }), 4, true); p.lay(p.area(ring(1.2)), INK, 0.7).lay(p.area(ring(1)), dark).lay(p.area(ring(0.66, -0.012)), c); for (let i = 0; i < 2; i++) p.lay(p.dot((h(30 + i) - 0.5) * 0.19, 0.06 + 0.03 * h(32 + i), 0.01), c, 0.8); }
}
function trickle(p, h, k) { // Three moments: it starts, it runs, it thins out.
  const dust = times(UMBER_PALE, 1.05), [low, much] = [[0.32, 1], [0.72, 1], [0.76, 0.5]][k], from = k === 2 ? 0.3 : 0;
  for (let n = 0; n < 3; n++) { const x = (n - 1) * 0.15 + 0.07 * (h(n) - 0.5), long = low * (0.7 + 0.3 * h(5 + n)); p.lay(p.line([[x, from], [x + 0.012, mix(from, long, 0.5)], [x, long]], t => 0.05 * (1 - t) + 0.012), dust, 0.32 * much); }
  for (let n = 0; n < 26 * much + 4; n++) { const x = (h(20 + n) - 0.5) * 0.46, y = from + (low - from) * h(60 + n) ** 0.8, r = 0.007 + 0.013 * h(100 + n) ** 2; p.lay(p.dot(x, y, r + 0.005), INK, 0.4).lay(p.dot(x, y, r), dust, 0.95); }
}
function glint(p) { for (const [u, v, r] of [[1, 0, 0.18], [0, 1, 0.27]]) p.lay(p.line([[-u * r, -v * r], [0, 0], [u * r, v * r]], t => 0.075 * Math.sin(Math.PI * clamp(t, 0.001, 0.999)) ** 1.8), GLINT); p.lay(p.dot(0, 0, 0.045), GLINT).lay(p.halo(0, 0, 0.28), light('#f3dda0'), 0.35); }
function grass(p, h, k) {
  const many = [7, 9, 6, 8][k], tall = [0.26, 0.3, 0.17, 0.22][k];
  for (let n = 0; n < many; n++) { const x = (n / (many - 1) - 0.5) * 0.36 + 0.05 * (h(n) - 0.5), t = tall * (0.45 + 0.6 * h(10 + n)) * (1 - 1.2 * Math.abs(x)), lean = 0.12 * (h(20 + n) - 0.38) + x * 0.25, at = [[x, 0], [x + lean * 0.35, -t * 0.6], [x + lean * 1.2, -t]]; p.lay(p.line(curve(at, 4), q => 0.046 * (1 - q) + 0.008), times(blend(C.verdigris, C.ink, 0.62), 1)); if (n % 3 === 0) p.lay(p.line(curve(at, 4).slice(4), 0.014), PALE, 0.35); }
}
function root(p, h, k) {
  for (let n = 0; n < [3, 2, 4][k]; n++) { const x = (n - 1) * 0.1 + 0.05 * (h(n) - 0.5), tall = (0.28 + 0.48 * h(10 + n)) * [1, 0.75, 0.6][k], at = curve(Array.from({ length: 5 }, (_, i) => [clamp(x + 0.1 * (h(20 + n * 5 + i) - 0.5) * i / 2, -0.17, 0.17), tall * i / 4]), 4); p.lay(p.line(at, q => 0.04 * (1 - q * 0.75)), blend(UMBER_DARK, C.mid, 0.35)); if (h(50 + n) > 0.6) p.lay(p.dot(...at[at.length - 1], 0.02), PALE, 0.7); }
}
function crumbs(p, h, k) { for (let n = 0; n < 3; n++) { const r = 0.03 + 0.022 * h(n) * (n === k ? 1.3 : 0.8), x = (n - 1) * 0.085 + 0.02 * (h(5 + n) - 0.5); pebble(p, { x, y: -r * 0.85, r, n: Math.floor(h(9 + n) * 8) }); } }

// ---------------------------------------------------------------- The large stones of rubble
const LARGE = [0.39, 0.37, 0.35, 0.36, 0.29, 0.27, 0.28, 0.26];
function large(p, h, k) {
  const r = LARGE[k]; pebble(p, { x: 0, y: 0, r, n: k + 8 });
  for (let n = 0; n < 5; n++) p.lay(p.dot((h(n) - 0.6) * r, (h(5 + n) - 0.6) * r, 0.01 + 0.014 * h(10 + n)), UMBER_DARK, 0.45);
  if (k % 3 === 0) p.lay(p.line([[-0.1 * r, -0.62 * r], [0.05 * r, -0.2 * r], [-0.06 * r, 0.12 * r]], t => 0.026 * (1 - t)), INK, 0.5);
}
/** Where they lie in 16 x 16 Blocks, counted from the upper left of the drawing, y down. Never moved by digging. */
function places() {
  const all = strew([[0.38, 700], [0.28, 1200]], 720, 1.0); return all.map((s, n) => { const big = s.r > 0.32, list = big ? [0, 1, 2, 3] : [4, 5, 6, 7]; return { x: +s.x.toFixed(3), y: +s.y.toFixed(3), r: LARGE[list[Math.floor(4 * hash(n, 1, 721))]], picture: 1 + list[Math.floor(4 * hash(n, 1, 721))] }; });
}

// ---------------------------------------------------------------- To the sheets
const draw = { ...Object.fromEntries(Object.entries(built).map(([k, f]) => ['built-' + k, f])), ...Object.fromEntries(Object.keys(built).map(k => ['cap-' + k, cap(k)])), 'platform-left': platform(true, false), 'platform-middle': platform(false, false), 'platform-right': platform(false, true), 'platform-single': platform(true, true), 'stone-large': large, 'crack-firm': cracks(false), 'crack-loose': cracks(true), ...aim, crumb, trickle, glint, grass, root, pebble: crumbs };
const ORIGIN = { corner: () => [0, 0], middle: q => [q.w / 2, q.h / 2], foot: q => [q.w / 2, q.h], top: q => [q.w / 2, 0] };
const all = pieces.flatMap((q, n) => Array.from({ length: q.frames }, (_, k) => {
  const [x, y] = ORIGIN[q.at](q), wide = Math.round(q.w * q.per / 4) * 4, high = Math.round(q.h * q.per / 4) * 4, canvas = new Canvas(wide, high, q.per, { x, y }); draw[q.name](canvas, v => hash(n * 20 + k, v, 730), k);
  // Of a corner piece 0,0 is the lower left corner of its Block, also when the piece only fills the Block's upper part.
  return { per: q.per, name: q.frames > 1 ? `${q.name}-${k + 1}` : q.name, canvas, lift: q.own ? 1 : 2, hinge: q.at === 'corner' ? [0, q.per] : [x * q.per, y * q.per] };
}));
for (const [name, per] of [['ground', 80], ['marks', 160]]) writeFileSync(join(here, name + '.json'), JSON.stringify(sheet(join(here, name), name, per, all.filter(p => p.per === per), { wide: per === 80 ? 512 : 800 })) + '\n');
const stones = places(); writeFileSync(join(here, 'stones.json'), '[' + stones.map(s => JSON.stringify(s)).join(',\n') + ']\n'); say(`${all.length} pieces, ${stones.length} large stones in 16 x 16 Blocks`);
