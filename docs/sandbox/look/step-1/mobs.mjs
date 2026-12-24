// Group (d): the Mobs of step 1, as parts that the game turns and moves. Writes mobs.png, mobs.json and poses.json.
//   node docs/sandbox/look/step-1/mobs.mjs
// All of them look to the right. Eyes are small and hard-edged, in the colour of the Bell's eyes. A danger's colour is only in the parts named "danger" and in the water ball.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { blend, clamp, curve, hash, light, mix, noise, smooth } from '../brush.mjs';
import { C, PALE, UMBER, say, token } from '../cave.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { BRASS, BRASS_DARK } from './ground.mjs';
import { here, mobs } from './list.mjs';
import { SMALL, second } from './mobs-52.mjs';
import { DARK_WOOD, INK, IRON, LINEN, SLATE, TAU, WOOD, arc, bar, contour, grain, knob, oval, put, rough, seam, soft, stitches, times } from './things.mjs';

const EYE = light('#ffcf5c'), DEEP = times(light('#8a6326'), 0.35), FELT = light('#6a5f57'), closed = l => [...l, l[0]];
// ---------------------------------------------------------------- What all three share: an eye behind glass, and the rim of a danger
/** kind: usual, narrow (it means harm), swirl (stunned), half (tired). It looks to the right. */
function eye(p, x, y, r, kind) {
  const glass = p.area(oval(x, y, r)); p.lay(glass, INK);
  if (kind === 'swirl') { p.lay(p.line(Array.from({ length: 50 }, (_, k) => { const t = k / 49, a = t * TAU * 2.1; return [x + Math.cos(a) * r * 0.84 * t, y + Math.sin(a) * r * 0.84 * t]; }), r * 0.2), times(EYE, 0.75), 1, glass); return; }
  const lens = kind === 'narrow' ? curve([[x - r * 0.95, y - r * 0.42], [x - r * 0.1, y - r * 0.22], [x + r * 0.95, y + r * 0.3], [x + r * 0.2, y + r * 0.5], [x - r * 0.5, y + r * 0.28]], 6, true) : kind === 'half' ? [...arc(x, y, r * 0.86, r * 0.86, 0.02, 0.48, 14), [x, y + r * 0.2]] : oval(x, y, r * 0.86);
  p.lay(p.area(lens), kind === 'half' ? times(EYE, 0.6) : EYE, 1, glass); const at = kind === 'narrow' ? [x + r * 0.34, y + r * 0.12, 0.42] : kind === 'half' ? [x + r * 0.1, y + r * 0.42, 0.44] : [x + r * 0.2, y, 0.66];
  p.lay(p.area(curve([[at[0], at[1] - r * at[2]], [at[0] + r * 0.15, at[1]], [at[0], at[1] + r * at[2]], [at[0] - r * 0.15, at[1]]], 5, true)), INK, 1, p.area(lens)); if (kind === 'usual') p.lay(p.dot(x - r * 0.36, y - r * 0.38, r * 0.13), light('#fff2cf'), 0.9);
}
const DANGER = Object.fromEntries(['slam', 'sweep', 'toll'].map(k => [k, light(token['danger-' + k])]));
/** A dark edge, the colour, and the pale line inside it: as the Bell's dangers. */
const rim = (p, line, c, w = 0.05) => p.lay(p.line(line, w + 0.034), INK).lay(p.line(line, w), c);
const pale = c => blend(c, [1, 1, 1], 0.72);

// ---------------------------------------------------------------- Trundler: a low handcart that hunches under its load, its lamp hung out in front like a face
function cart(p) {
  const wood = blend(WOOD, UMBER, 0.2); bar(p, curve([[-0.3, 0.0], [-0.55, -0.02], [-0.66, -0.16], [-0.6, -0.34]], 6), 0.055, times(DARK_WOOD, 0.8)); // The far arm.
  put(p, curve([[-0.38, 0.02], [-0.41, -0.13], [-0.27, -0.27], [-0.02, -0.42], [0.18, -0.48], [0.36, -0.36], [0.47, -0.12], [0.48, 0.0]], 6), times(blend(LINEN, UMBER, 0.45), 0.62), { skin: rough(3), deep: 0.55 }); // What it carries, under a sack.
  for (const l of [[[-0.27, -0.25], [-0.2, -0.13], [-0.26, -0.04]], [[0.06, -0.4], [0.1, -0.24], [0.02, -0.06]], [[0.3, -0.34], [0.27, -0.18], [0.36, -0.06]]]) seam(p, curve(l, 6), INK, 0.03, 0.55);
  bar(p, curve([[-0.32, -0.02], [-0.1, -0.24], [0.12, -0.47]], 6), 0.026, LINEN, { o: 0.014 }); bar(p, curve([[0.42, -0.02], [0.34, -0.24], [0.12, -0.47]], 6), 0.026, LINEN, { o: 0.014 }); knob(p, 0.12, -0.47, 0.028, LINEN); stitches(p, [[-0.1, -0.15], [0.02, -0.12]], 4, LINEN);
  bar(p, curve([[0.44, 0.1], [0.5, -0.3], [0.62, -0.43], [0.72, -0.34]], 7), t => 0.06 - 0.022 * t, IRON); // The neck for its lamp.
  for (const x of [-0.3, 0.3]) put(p, [[x - 0.1, 0.2], [x + 0.1, 0.2], [x + 0.045, 0.47], [x - 0.045, 0.47]], IRON, { skin: rough(6) });
  put(p, [[-0.45, -0.06], [0.53, -0.03], [0.49, 0.26], [-0.4, 0.28]], wood, { skin: grain(2), deep: 0.55 }); seam(p, [[-0.42, 0.1], [0.51, 0.11]], INK, 0.026, 0.85);
  for (const x of [-0.27, 0.14]) { put(p, soft(x - 0.032, -0.06, x + 0.032, 0.28, 0.01), IRON, { rim: 0.4 }); for (const y of [0.02, 0.2]) p.lay(p.dot(x, y, 0.013), SLATE); }
  bar(p, curve([[-0.5, -0.075], [0, -0.045], [0.56, -0.05]], 6), 0.06, times(wood, 1.1)); // The rail.
  put(p, curve([[0.47, -0.1], [0.58, -0.12], [0.66, 0.08], [0.7, 0.27], [0.6, 0.31], [0.47, 0.29]], 4, true), times(IRON, 0.95), { skin: rough(7), deep: 0.6 }); for (const y of [-0.03, 0.2]) p.lay(p.dot(0.54 + y * 0.12, y, 0.018), SLATE); // The shovel-like bumper it rams with.
  bar(p, curve([[-0.22, 0.12], [-0.5, 0.16], [-0.73, 0.08], [-0.775, -0.12], [-0.72, -0.3]], 7), 0.07, DARK_WOOD); bar(p, curve([[-0.775, -0.1], [-0.765, -0.2], [-0.72, -0.31]], 4), 0.092, times(LINEN, 0.75)); for (const [x, y] of [[-0.775, -0.135], [-0.765, -0.19], [-0.75, -0.245]]) seam(p, [[x - 0.035, y - 0.004], [x + 0.04, y + 0.014]], INK, 0.022, 0.6); knob(p, -0.22, 0.12, 0.036, SLATE); // The near arm, held up.
}
function wheel(p) { // Wrapped in felt, so that you do not hear it come.
  const R = curve(Array.from({ length: 16 }, (_, k) => { const a = k / 16 * TAU, r = 0.255 + 0.014 * (hash(k, 1, 770) - 0.5) * 2; return [Math.cos(a) * r, Math.sin(a) * r]; }), 4, true); put(p, R, FELT, { skin: (x, y) => 1 + 0.35 * noise(x * 34, y * 34, 771), holes: [oval(0, 0, 0.172).reverse()], rim: 0.35, deep: 0.5 });
  for (let k = 0; k < 14; k++) { const a = (k + 0.5) / 14 * TAU, at = r => [Math.cos(a) * r, Math.sin(a) * r]; p.lay(p.line([at(0.19), at(0.225)], 0.016), LINEN, 0.6); } p.lay(p.line(closed(oval(0, 0, 0.165)), 0.04), times(DARK_WOOD, 0.9)).lay(p.line(arc(0, 0, 0.176, 0.176, 0.5, 0.8), 0.012), PALE, 0.35);
  for (let k = 0; k < 6; k++) { const a = k / 6 * TAU + 0.26; bar(p, [[Math.cos(a) * 0.04, Math.sin(a) * 0.04], [Math.cos(a) * 0.16, Math.sin(a) * 0.16]], 0.036, WOOD, { o: 0.012 }); } knob(p, 0, 0, 0.05, BRASS_DARK);
}
function cartLamp(p, h, k) {
  bar(p, [[0, -0.23], [0, -0.18]], 0.04, times(IRON, 0.5), { rim: 0 }); p.lay(p.dot(0, 0.015, 0.2), INK).lay(p.dot(0, 0.015, 0.185), times(IRON, 0.42)).lay(p.line(arc(0, 0.015, 0.175, 0.175, 0.52, 0.8), 0.014), PALE, 0.35);
  eye(p, 0, 0.015, 0.142, ['usual', 'narrow', 'swirl', 'half'][k]); p.lay(p.area([[-0.2, -0.09], [-0.09, -0.21], [0.1, -0.21], [0.23, -0.07], [0.12, -0.115], [-0.1, -0.12]]), times(IRON, 0.5)).lay(p.line([[-0.19, -0.095], [-0.085, -0.2], [0.09, -0.2]], 0.014), PALE, 0.4); // Its hood is its brow.
}
function cartDanger(p) { // A slim bar that lies on the bumper and passes behind the lamp, and three long bent teeth that grow out of it.
  const c = DANGER.slam, teeth = [[[-0.33, -0.44], [0.33, -0.42], [-0.27, -0.2]], [[-0.27, -0.17], [0.425, 0.05], [-0.25, 0.16]], [[-0.26, 0.17], [0.33, 0.41], [-0.33, 0.43]]].map(([a, t, b]) => [...curve([a, [mix(a[0], t[0], 0.3), mix(a[1], t[1], 0.3) - 0.035], [mix(a[0], t[0], 0.68), mix(a[1], t[1], 0.68) - 0.05], t], 6), ...curve([t, [mix(b[0], t[0], 0.6), mix(b[1], t[1], 0.6) + 0.005], [mix(b[0], t[0], 0.25), mix(b[1], t[1], 0.25) - 0.02], b], 6).slice(1)]);
  const spine = curve([[-0.33, -0.4], [-0.29, -0.2], [-0.27, 0.02], [-0.31, 0.27], [-0.41, 0.5]], 8), w = t => 0.05 + 0.055 * Math.sin(Math.PI * t); for (const t of teeth) p.lay(p.line(closed(t), 0.05), INK); p.lay(p.line(spine, t => w(t) + 0.05), INK); for (const t of teeth) p.lay(p.area(t), c); p.lay(p.line(spine, w), c);
  for (const [a, b] of [[[-0.12, -0.37], [0.2, -0.417]], [[-0.1, -0.05], [0.28, 0.018]], [[-0.13, 0.27], [0.2, 0.363]]]) p.lay(p.line(curve([a, [mix(a[0], b[0], 0.5), mix(a[1], b[1], 0.5) - 0.022], b], 6), t => 0.03 * (1 - 0.6 * t)), pale(c));
}

// ---------------------------------------------------------------- Wick Snipper: a tailor's shears that walks on its points
function blade(p) { // Its cutting edge is on the left.
  const steel = times(SLATE, 0.95); put(p, curve([[-0.13, -0.38], [-0.05, -0.39], [0.03, -0.2], [0.12, -0.03], [0.135, 0.25], [0.105, 0.58], [0.02, 0.97]], 6).concat([[-0.015, 0.97], [-0.065, 0.5], [-0.075, 0.12], [-0.08, -0.04]], curve([[-0.08, -0.04], [-0.1, -0.2], [-0.13, -0.38]], 4).slice(1, -1)), steel, { rim: 0.8, deep: 0.5, skin: (x, y) => 1 + 0.1 * noise(x * 40, y * 2.5, 772) });
  p.lay(p.line(curve([[0.045, 0.1], [0.055, 0.4], [0.015, 0.84]], 6), t => 0.03 * (1 - 0.7 * t)), INK, 0.6); p.lay(p.line([[-0.064, 0.14], [-0.052, 0.5], [-0.008, 0.94]], 0.018), PALE, 0.8); p.lay(p.area([[-0.075, 0.5], [-0.035, 0.52], [-0.07, 0.55]]), INK, 0.9); // A nick in the edge.
  put(p, oval(0, 0, 0.125), IRON, { rim: 0.4 });
}
function grip(p) { // A ring for the fingers, half of it bound with cloth.
  const ring = closed(oval(0, 0.0, 0.165, 0.215, 26)); bar(p, [[0, 0.3], [0, 0.2]], 0.085, IRON); p.lay(p.line(ring, 0.1), INK, 0.8).lay(p.line(ring, 0.082), times(IRON, 0.7)).lay(p.line(ring.map(([x, y]) => [x - 0.01, y - 0.012]), 0.05), times(IRON, 1.35)).lay(p.line(arc(0, 0, 0.19, 0.24, 0.5, 0.78), 0.014), PALE, 0.55);
  const cloth = arc(0, 0, 0.165, 0.215, 0.62, 0.98, 14); bar(p, cloth, 0.105, times(blend(LINEN, UMBER, 0.3), 0.8), { o: 0.02 }); for (let k = 1; k < 7; k++) { const a = mix(0.62, 0.98, k / 7) * TAU; seam(p, [[Math.cos(a) * 0.118, Math.sin(a) * 0.165], [Math.cos(a + 0.16) * 0.213, Math.sin(a + 0.16) * 0.265]], INK, 0.022, 0.65); }
}
function rivet(p, h, k) { p.lay(p.dot(0, 0, 0.175), INK).lay(p.dot(0, 0, 0.16), times(BRASS_DARK, 0.6)).lay(p.line(arc(0, 0, 0.15, 0.15, 0.5, 0.82), 0.014), PALE, 0.4); eye(p, 0, 0, 0.118, ['usual', 'narrow', 'half'][k]); }
function bladeDanger(p) { // The hand of a clock: an open ring at the rivet, a narrow neck, a broad leaf, its point where the cut ends.
  const c = DANGER.sweep, half = s => curve([[s * 0.026, 0.05], [s * 0.028, 0.14], [s * 0.112, 0.3], [s * 0.075, 0.48], [0, 0.715]], 7), hand = [...half(-1), ...half(1).reverse().slice(1)], ring = closed(oval(0, 0, 0.072)); p.lay(p.line(closed(hand), 0.045), INK).lay(p.line(ring, 0.09), INK).lay(p.area(hand), c).lay(p.line(ring, 0.05), c); p.lay(p.line([[0, 0.24], [0, 0.6]], t => 0.03 * (1 - 0.6 * t)), pale(c));
}

// ---------------------------------------------------------------- Downpipe: a crooked drain pipe that leans out of the wall. Its eye is in its elbow
/** A round pipe along a line: r says how thick it is at each place. */
function tube(p, pts, r, c, more = {}) {
  const n = pts.length - 1, side = s => pts.map(([x, y], i) => { const a = pts[Math.max(0, i - 1)], b = pts[Math.min(n, i + 1)], d = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1, k = (typeof r === 'function' ? r(i / n, s) : r) * s; return [x + (b[1] - a[1]) / d * k, y - (b[0] - a[0]) / d * k]; }), up = side(1), down = side(-1), face = put(p, [...up, ...down.slice().reverse()], c, { rim: 0, deep: 0, ...more });
  const at = (q, t) => pts.map((_, i) => [mix(up[i][0], down[i][0], q), mix(up[i][1], down[i][1], q)]); p.lay(p.line(at(0.96), t => r(t) * 0.85), INK, 0.42, face).lay(p.line(at(0.99), t => r(t) * 0.36), INK, 0.4, face).lay(p.line(at(0.24), t => r(t) * 0.3), times(c, 1.5), 0.4, face).lay(p.line(at(0.07), 0.016), blend(c, PALE, 0.65), 0.75, face); return { up, down, face };
}
const LEAD = blend(IRON, SLATE, 0.35), band = (p, t, i, c = IRON, w = 0.06) => { const [a, b] = [t.up[i], t.down[i]], long = Math.hypot(b[0] - a[0], b[1] - a[1]), e = [(b[0] - a[0]) / long * 0.02, (b[1] - a[1]) / long * 0.02], l = [[a[0] - e[0], a[1] - e[1]], [b[0] + e[0], b[1] + e[1]]]; bar(p, l, w, c, { o: 0.02 }); };
function pipeHead(p, h, k) {
  const line = curve([[[-0.62, 0], [-0.5, 0], [-0.25, -0.02], [-0.02, -0.12], [0.2, -0.06], [0.3, 0.14]], [[-0.62, 0], [-0.5, 0], [-0.27, 0], [-0.04, -0.06], [0.2, -0.02], [0.32, 0.13]], [[-0.62, 0], [-0.5, 0], [-0.25, -0.02], [-0.02, -0.08], [0.17, -0.04], [0.27, 0.05]], [[-0.62, 0], [-0.5, 0], [-0.26, 0], [-0.03, -0.08], [0.13, 0.04], [0.16, 0.22]]][k], 8), n = line.length - 1;
  const own = q => 0.2 + 0.8 * q; /* The first fifth lies outside the picture, so that it joins the neck. */ const kinds = [t => 0.19 + 0.03 * Math.exp(-(((t - 0.5) / 0.16) ** 2)) - 0.03 * smooth(0.7, 1, t), (t, s = 1) => 0.19 + (s < 0 ? 0.05 : 0.17) * Math.exp(-(((t - 0.52) / 0.2) ** 2)) - 0.06 * smooth(0.75, 1, t), t => 0.19 - 0.02 * Math.exp(-(((t - 0.5) / 0.2) ** 2)) + 0.02 * smooth(0.75, 1, t), t => 0.185 - 0.035 * smooth(0.5, 1, t)], thick = (t, s) => kinds[k](clamp((t - 0.2) / 0.8), s);
  const t = tube(p, line, thick, LEAD, { skin: rough(4 + k) }); band(p, t, 11, times(IRON, 1.1)); band(p, t, Math.round(n * own(0.8)), times(IRON, 1.1), 0.05);
  // Rust runs down from the band, and a dent where somebody once hit it.
  p.lay(p.area(curve([[t.up[13][0], t.up[13][1] + 0.12], [t.up[13][0] + 0.05, t.up[13][1] + 0.1], [t.up[13][0] + 0.035, t.up[13][1] + 0.26]], 4, true)), UMBER, 0.45, t.face); if (k === 1) for (const q of [0.2, 0.8]) seam(p, curve([t.up, t.up, t.up].map((_, i) => { const j = Math.round(n * own(0.42 + 0.12 * i)); return [mix(t.up[j][0], t.down[j][0], q), mix(t.up[j][1], t.down[j][1], q)]; }), 5), PALE, 0.02, 0.35);
  // The mouth: a flared lip, seen a little from the side, dark inside.
  const [a, b] = [line[n - 1], line[n]], d = Math.atan2(b[1] - a[1], b[0] - a[0]), wide = [0.2, 0.145, 0.25, 0.175][k], deep = [0.085, 0.05, 0.15, 0.06][k], at = (u, v) => [b[0] + Math.cos(d) * u - Math.sin(d) * v, b[1] + Math.sin(d) * u + Math.cos(d) * v], lip = (q, x = 0) => oval(0, 0, 1, 1, 26).map(([u, v]) => at(x + u * deep * q, v * wide * q));
  put(p, lip(1.12), SLATE, { rim: 0.8, deep: 0.5 }); p.lay(p.area(lip(0.8, 0.015)), INK); p.lay(p.line(lip(0.72, 0.015).slice(2, 11), 0.018), LEAD, 0.55);
  if (k === 3) for (const [x, y, s] of [[b[0] + 0.01, b[1] + 0.09, 0.032], [b[0] - 0.02, b[1] + 0.21, 0.022]]) p.lay(p.area(curve([[x, y - s * 2.4], [x + s, y], [x, y + s], [x - s, y]], 5, true)), blend(C.fog, SLATE, 0.3)).lay(p.dot(x - s * 0.3, y - s * 0.1, s * 0.3), PALE);
}
function pipeNeck(p, h, k) { // The second one is the last: it comes out of the dark of the wall pipe.
  const t = tube(p, Array.from({ length: 9 }, (_, i) => [mix(-0.42, 0.42, i / 8), 0]), () => 0.19, LEAD, { skin: rough(9) }); if (!k) { bar(p, [[-0.17, -0.21], [-0.17, 0.21]], 0.075, times(IRON, 1.1), { o: 0.02 }); for (const y of [-0.12, 0.13]) p.lay(p.dot(-0.17, y, 0.014), SLATE); } seam(p, curve([[0.02, -0.05], [0.09, 0.0], [0.07, 0.07], [0.13, 0.12]], 4), INK, 0.026, 0.7);
  if (k) for (let i = 0; i < p.a.length; i++) { const x = (i % p.wide + 0.5) / p.per - 0.3, y = Math.abs((Math.floor(i / p.wide) + 0.5) / p.per - 0.25), from = -0.2 - 0.14 * (y / 0.2) ** 2 + 0.05, clear = smooth(from - 0.05, from + 0.05, x), lit = smooth(from, 0.14, x); p.a[i] *= clear; for (let c = 0; c < 3; c++) p.rgb[i * 3 + c] *= clear * lit; }
}
function pipeEye(p, h, k) { p.lay(p.dot(0, 0, 0.17), INK).lay(p.dot(0, 0, 0.155), times(IRON, 0.5)).lay(p.line(arc(0, 0, 0.145, 0.145, 0.5, 0.82), 0.014), PALE, 0.4); for (let q = 0; q < 6; q++) { const a = q / 6 * TAU + 0.3; p.lay(p.dot(Math.cos(a) * 0.137, Math.sin(a) * 0.137, 0.011), SLATE, 0.8); } eye(p, 0, 0, 0.112, ['usual', 'narrow', 'half'][k]); }
const minutes = (p, r, many, long, c, w = 0.018) => { for (let k = 0; k < many; k++) { const a = k / many * TAU, l = k % 3 ? long * 0.62 : long; p.lay(p.line([[Math.cos(a) * r, Math.sin(a) * r], [Math.cos(a) * (r - l), Math.sin(a) * (r - l)]], w), c); } };
function pipeDanger(p) { const c = DANGER.toll; rim(p, closed(oval(0, 0, 0.29, 0.29, 40)), c, 0.05); p.lay(p.line(closed(oval(0, 0, 0.292, 0.292, 40)), 0.014), pale(c)); minutes(p, 0.262, 12, 0.075, c, 0.022); }
function ball(p, h, k) { // Slow, heavy water. The rim is closed: there is no way through it.
  const c = DANGER.toll, w = k ? 1 : -1, loop = q => curve(Array.from({ length: 12 }, (_, i) => { const a = i / 12 * TAU; return [Math.cos(a) * q * (1 + 0.035 * w * Math.cos(2 * a)), Math.sin(a) * q * (1 - 0.035 * w * Math.cos(2 * a))]; }), 5, true), out = loop(0.4), dark = blend(times(c, 0.1), INK, 0.35);
  p.lay(p.area(out), (x, y) => blend(dark, times(c, 0.3), smooth(0.05, 0.42, Math.hypot(x + 0.05, y + 0.08))), 0.94); for (const [r, a, b, m] of [[0.2, 0.05, 0.3, 0.55], [0.13, 0.55, 0.78, 0.4]]) p.lay(p.line(arc(0.02 * w, 0.02, r, r * 0.8, a + 0.1 * k, b + 0.1 * k), 0.022), times(c, 0.55), m); rim(p, closed(out), c, 0.06); p.lay(p.line(closed(loop(0.403)), 0.016), pale(c)); minutes(p, 0.36, 12, 0.08, c, 0.024);
  p.lay(p.line(arc(0, 0, 0.27, 0.27, 0.55, 0.68), 0.035), pale(c), 0.9);
}
function splash(p, h, k) { // Heavy water, on what it hit: a low uneven crown, that falls apart, and a few last drops. Harmless at once, so nothing of the violet is left.
  const c = times(blend(C.fog, SLATE, 0.5), 0.85), drop = (x, y, s, lean = 0) => { put(p, curve([[x + lean * s, y - s * 2.3], [x + s * 0.8, y - s * 0.2], [x, y + s], [x - s * 0.8, y - s * 0.2]], 5, true), c, { o: 0, rim: 0, deep: 0.5 }); p.lay(p.dot(x - s * 0.25, y - s * 0.05, s * 0.25), PALE, 0.75); };
  const crown = (tops, low) => curve([[tops[0][0] - 0.12, -0.025], ...tops.flatMap(([x, y, w], n) => [[x - w * 0.75, y * 0.55], [x - w * 0.85, y * 0.86], [x, y], [x + w * 0.9, y * 0.88], [x + w * 0.7, y * 0.55], ...(n < tops.length - 1 ? [[(x + tops[n + 1][0]) / 2, low * (0.8 + 0.4 * h(n))]] : [])]), [tops[tops.length - 1][0] + 0.13, -0.025]], 5);
  if (k === 0) { put(p, crown([[-0.22, -0.23, 0.04], [0.0, -0.3, 0.05], [0.21, -0.2, 0.035]], -0.13), times(c, 0.55), { o: 0, rim: 0.2 }); put(p, crown([[-0.32, -0.2, 0.05], [-0.13, -0.13, 0.045], [0.1, -0.18, 0.055], [0.3, -0.26, 0.045]], -0.075), c, { o: 0.02, rim: 0.7, deep: 0.5 }); drop(-0.38, -0.34, 0.026, 0.4); drop(0.35, -0.42, 0.03, -0.3); }
  if (k === 1) { put(p, crown([[-0.4, -0.08, 0.08], [-0.15, -0.14, 0.055], [0.12, -0.075, 0.09], [0.4, -0.11, 0.05]], -0.045), c, { o: 0, rim: 0.7, deep: 0.5 }); for (const [x, y, s, l] of [[-0.45, -0.27, 0.036, 0.5], [-0.17, -0.36, 0.05, 0.2], [0.05, -0.22, 0.028, 0], [0.2, -0.43, 0.034, -0.2], [0.44, -0.31, 0.046, -0.5]]) drop(x, y, s, l); }
  if (k === 2) { put(p, curve([[-0.56, -0.012], [-0.3, -0.04], [0, -0.03], [0.26, -0.042], [0.55, -0.012], [0, -0.004]], 5, true), c, { o: 0, rim: 0.6 }); for (const [x, y, s] of [[-0.38, -0.12, 0.028], [-0.06, -0.21, 0.034], [0.24, -0.1, 0.024], [0.47, -0.17, 0.026]]) drop(x, y, s); }
}

// ---------------------------------------------------------------- How the parts lie in each pose. x and y in Blocks, y down, from the spot on the ground under its middle; for the Downpipe from the middle of the pipe where the wall ends. turn in degrees, clockwise.
const rad = a => a * Math.PI / 180, at = ([x, y], a, [u, v]) => [x + u * Math.cos(rad(a)) - v * Math.sin(rad(a)), y + u * Math.sin(rad(a)) + v * Math.cos(rad(a))], part = (name, [x, y], turn = 0, more = {}) => ({ name, x: +x.toFixed(3), y: +y.toFixed(3), turn, ...more });
/** The cart turns round the axle of one wheel. */
const cartPose = (lampFrame, tilt = 0, axle = -0.3, danger = false, roll = 0) => { const o = [axle, -0.27], b = (u, v) => at(o, tilt, [u - axle, v + 0.27]); return [part('trundler-wheel', b(-0.3, -0.27), roll), part('trundler-wheel', b(0.3, -0.27), roll + 20), part('trundler-body', b(0, -0.72), tilt), ...(danger ? [part('trundler-danger', b(1.01, -0.6), tilt)] : []), part('trundler-lamp-' + lampFrame, b(0.73, -0.82), tilt * 0.4)]; };
/** The two blades turn round the rivet; each has its ring at its upper end. cut: the danger lies along the second blade. */
const shears = (o, base, open, eyeFrame, cut = false) => { const one = (turn, s) => [part('snipper-grip', at(o, turn, [-0.13 * s, -0.62]), turn - 6 * s), part('snipper-blade', o, turn, s < 0 ? { sx: -1 } : {})]; return [...one(base + open, -1), ...one(base - open, 1), ...(cut ? [part('snipper-danger', at(o, base - open, [0.02, 0.29]), base - open)] : []), part('snipper-rivet-' + eyeFrame, o)]; };
const pipePose = (necks, head, eyeFrame, tilt = 0, more = []) => { const x0 = 0.5, o = [x0 + 0.6 * necks, 0], b = (u, v) => at(o, tilt, [u, v]); return [...Array.from({ length: necks }, (_, k) => part('downpipe-neck-' + (k ? 1 : 2), [x0 + 0.3 + 0.6 * k, 0])), part('downpipe-head-' + head, b(0.5, 0), tilt), part('downpipe-eye-' + eyeFrame, b(0.47, [-0.11, -0.07, -0.08, -0.08][head - 1])), ...more]; };
const more = second({ eye, rim, pale, minutes, DANGER, part, at });
export const POSED = {
  ...more.posed,
  trundler: { usual: cartPose(1), warning: cartPose(2, -25, -0.3, true), attack: cartPose(2, 7, 0.3, true, 40), rest: cartPose(4, 4, 0.3), stunned: cartPose(3, -25, -0.3) },
  'wick-snipper': { usual: shears([0, -0.92], 0, 14, 1), warning: shears([-0.2, -0.93], -44, 36, 2, true), attack: shears([-0.1, -0.85], -84, 4, 2, true), rest: shears([-0.25, -0.83], -31, 19, 3) },
  downpipe: { usual: [part('downpipe-eye-1', [0.6, 0])], warning: pipePose(1, 2, 2, 0, [part('downpipe-danger', [1.95, 0.15])]), attack: pipePose(1, 3, 2, 0, [part('water-ball-1', [2.6, 0.16])]), rest: pipePose(1, 4, 3, 16) }
};

// ---------------------------------------------------------------- To the sheet
const TONE = 0.85, draw = { ...more.draw, 'trundler-body': cart, 'trundler-wheel': wheel, 'trundler-lamp': cartLamp, 'trundler-danger': cartDanger, 'snipper-blade': blade, 'snipper-rivet': rivet, 'snipper-grip': grip, 'snipper-danger': bladeDanger, 'downpipe-head': pipeHead, 'downpipe-eye': pipeEye, 'downpipe-neck': pipeNeck, 'downpipe-danger': pipeDanger, 'water-ball': ball, 'water-splash': splash };
const ORIGIN = { foot: q => [q.w / 2, q.h], middle: q => [q.w / 2, q.h / 2], 'rivet hole': q => [q.w / 2, 0.4], 'round end': q => [q.w / 2, 0.12] };
const all = mobs.flatMap((q, n) => Array.from({ length: q.frames }, (_, k) => {
  const [x, y] = ORIGIN[q.at](q), by = /^moth-(body|shade)/.test(q.name) ? SMALL : 1, canvas = new Canvas(Math.round(q.w * q.per), Math.round(q.h * q.per), q.per * by, { x: x / by, y: y / by }); draw[q.name](canvas, v => hash(n * 20 + k, v, 773), k); if (!q.own) { canvas.rgb.forEach((v, i, all) => { all[i] = v * TONE; }); contour(canvas); }
  return { name: q.frames > 1 ? `${q.name}-${k + 1}` : q.name, canvas, lift: q.own ? 1 : 2, hinge: [x * q.per, y * q.per] };
}));
writeFileSync(join(here, 'mobs.json'), JSON.stringify(sheet(join(here, 'mobs'), 'mobs', 160, all, { wide: 1024 })) + '\n'); writeFileSync(join(here, 'poses.json'), JSON.stringify(POSED, null, 1) + '\n'); say(`${all.length} pictures`);
