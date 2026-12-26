// What stands in the World: furniture, lamps, hooks and pots. The street, plants and houses are in street.mjs. Writes the sheet stands.
//   node docs/sandbox/look/step-1/stands.mjs
// x goes from the middle of the Spots the thing stands on, y from its floor, up is less than 0 (what hangs: from the ceiling, down).
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { blend, clamp, curve, hash, light, mix, noise } from '../brush.mjs';
import { C, PALE, UMBER, UMBER_PALE, say } from '../cave.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { BRASS, BRASS_DARK, BRASS_LIT } from './ground.mjs';
import { here, stands } from './list.mjs';
import { street } from './street.mjs';
import { CANVAS, CLAY, COOL, CORE, DARK_WOOD, FLAME, GLASS, INK, IRON, LINEN, SLATE, TAU, WOOD, arc, bar, both, box, contour, flame, grain, knob, oval, put, rough, seam, soft, stitches, times, turned } from './things.mjs';

// ---------------------------------------------------------------- Furniture
const LID = -0.44;
/** An iron corner with a point that stands out a little. x, y: the corner; s, v: which way it reaches. */
const claw = (p, x, y, s, v, far = 0.12) => { put(p, [[x + s * 0.018, y + v * -0.02], [x + s * -far, y], [x + s * -far * 0.62, y + v * 0.035], [x + s * -0.035, y + v * far * 0.55], [x, y + v * far * 1.1]], IRON, { rim: 0.6 }); p.lay(p.dot(x - s * 0.036, y + v * 0.034, 0.011), C.steel, 0.55); };
function chest(p, h, k) { // A travelling trunk: canvas, wooden slats, iron corners and a round brass latch like a watch.
  const slats = (t, b, n) => { for (const x of [-0.24, 0.24]) put(p, box(x - 0.034, t, x + 0.034, b), WOOD, { skin: grain(x + n, true) }); };
  const lid = (y, tall, half) => curve([[-half, y], [-half + 0.015, y - tall * 0.5], [-half * 0.62, y - tall * 0.84], [0, y - tall], [half * 0.62, y - tall * 0.84], [half - 0.015, y - tall * 0.5], [half, y]], 5);
  if (k) { // The lid stands open behind. Its lining is quilted and dark.
    put(p, [[-0.42, LID + 0.02], ...lid(-0.72, 0.27, 0.45), [0.42, LID + 0.02]], DARK_WOOD, { skin: grain(2) }); put(p, [[-0.37, LID + 0.02], ...lid(-0.71, 0.205, 0.39), [0.37, LID + 0.02]], times(CLAY, 0.42), { rim: 0.12, skin: rough(1) });
    for (const [x, y] of [[-0.22, -0.74], [0, -0.79], [0.22, -0.74], [-0.11, -0.63], [0.11, -0.63]]) { for (const s of [-1, 1]) seam(p, [[x, y], [x + s * 0.11, y + 0.11]], INK, 0.014, 0.5); p.lay(p.dot(x, y, 0.011), LINEN, 0.8); }
    p.lay(p.area(box(-0.4, -0.56, 0.4, LID)), INK, 0.92);
    if (k === 1) { put(p, curve([[-0.36, -0.42], [-0.32, -0.54], [-0.2, -0.6], [-0.08, -0.53], [-0.03, -0.42]], 5), times(LINEN, 0.85), { skin: rough(3) }); for (const l of [[[-0.28, -0.44], [-0.23, -0.52], [-0.17, -0.57]], [[-0.14, -0.44], [-0.13, -0.51]]]) seam(p, curve(l, 4), INK, 0.02, 0.55); put(p, oval(0.1, -0.49, 0.095), times(BRASS, 0.85), { holes: [oval(0.1, -0.49, 0.045)] }); bar(p, [[0.24, -0.42], [0.33, -0.65]], 0.036, IRON); }
  }
  put(p, [[-0.42, LID], [0.42, LID], [0.4, -0.03], [-0.4, -0.03]], CANVAS, { skin: rough(1) }); slats(LID, -0.03, 0); seam(p, [[-0.4, -0.12], [0.4, -0.12]], INK, 0.014, 0.4);
  for (const s of [-1, 1]) { claw(p, s * 0.405, -0.03, s, -1); put(p, [[s * 0.41, -0.05], [s * 0.26, -0.035], [s * 0.36, -0.018], [s * 0.45, 0]], times(IRON, 0.8), { rim: 0.2 }); }
  if (!k) {
    put(p, [...lid(LID - 0.04, 0.29, 0.435), [0.435, LID], [-0.435, LID]], CANVAS, { skin: rough(2) }); slats(-0.69, LID - 0.005, 3); put(p, [[-0.43, LID - 0.075], [0.43, LID - 0.075], [0.495, LID - 0.004], [0.42, LID - 0.012], [-0.42, LID - 0.012], [-0.495, LID - 0.004]], DARK_WOOD, { skin: grain(5) }); for (const s of [-1, 1]) claw(p, s * 0.43, LID - 0.012, s, -1, 0.1);
    p.lay(p.line([[-0.43, LID], [0.43, LID]], 0.02), INK); put(p, oval(0, LID - 0.012, 0.1), times(BRASS, 0.9), { rim: 0.8 }); p.lay(p.area(oval(0, LID - 0.012, 0.072)), times(BRASS_DARK, 0.5)).lay(p.line([[0, LID - 0.062], [0, LID - 0.012], [0.034, LID + 0.012]], 0.016), BRASS_LIT); knob(p, 0, LID - 0.12, 0.018);
  } else { put(p, [[-0.485, LID - 0.02], [-0.41, LID - 0.012], [0.41, LID - 0.012], [0.485, LID - 0.02], [0.42, LID + 0.036], [-0.42, LID + 0.036]], DARK_WOOD, { skin: grain(6), rim: 0.65 }); for (const s of [-1, 1]) claw(p, s * 0.42, LID, s, 1, 0.1); put(p, [[-0.045, LID], [0.045, LID], [0.04, LID + 0.07], [0, LID + 0.115], [-0.04, LID + 0.07]], times(BRASS, 0.9), { rim: 0.7 }); p.lay(p.dot(0, LID + 0.05, 0.015), INK); }
}
function chestLight(p) { // Out of the gap, over the lid and the front: a thin line, and soft light upwards.
  const y = LID; for (const [x, far, much] of [[0, 0.42, 0.07], [-0.26, 0.26, 0.07], [0.26, 0.26, 0.07]]) p.lay(p.halo(x, y - 0.06, far), light('#ffe6b8'), much); for (const [w, a] of [[0.17, 0.12], [0.1, 0.22]]) p.lay(p.line([[-0.43, y - 0.01], [0.43, y - 0.01]], q => w * Math.sin(Math.PI * clamp(q, 0.06, 0.94)) ** 0.5), light('#ffe0a4'), a); p.lay(p.line([[-0.44, y], [0.44, y]], q => 0.034 * Math.sin(Math.PI * clamp(q, 0.03, 0.97)) ** 0.4), CORE);
  p.cut(p.area(oval(0, y - 0.012, 0.106)), 1);
}
const leg = (p, x, t, b, w = 0.12, c = DARK_WOOD) => put(p, box(x - w / 2, t, x + w / 2, b), c, { skin: grain(x + 5, true) });
function workbench(p) {
  for (const s of [-1, 1]) put(p, [[s * 0.78, -0.78], [s * 0.66, -0.78], [s * 0.735, 0], [s * 0.82, 0]].sort((a, b) => a[1] - b[1] || (a[1] ? a[0] - b[0] : b[0] - a[0])), DARK_WOOD, { skin: grain(s + 5, true) }); bar(p, [[-0.7, -0.7], [0.7, -0.7]], 0.045, DARK_WOOD, { rim: 0 });
  put(p, soft(-0.84, -0.235, 0.84, -0.165, 0.02), DARK_WOOD, { skin: grain(4) });
  // On the shelf: a box and a tin.
  put(p, soft(-0.55, -0.44, -0.22, -0.235, 0.012), times(WOOD, 0.8), { skin: grain(6) }); seam(p, [[-0.43, -0.35], [-0.34, -0.35]], INK, 0.03, 0.9); put(p, both([[0.075, -0.41], [0.08, -0.235]], 0.1), IRON); p.lay(p.area(box(0.022, -0.36, 0.178, -0.3)), LINEN, 0.4); put(p, box(0.012, -0.425, 0.188, -0.4), times(IRON, 1.1));
  put(p, soft(-0.97, -0.88, 0.97, -0.77, 0.035), WOOD, { skin: grain(1), rim: 0.65 }); for (const x of [-0.33, 0.42]) seam(p, [[x, -0.875], [x, -0.775]], INK, 0.018, 0.75); for (const [x, y, w] of [[-0.05, -0.85, 0.16], [0.6, -0.84, 0.1], [0.2, -0.865, 0.06], [-0.75, -0.835, 0.08]]) seam(p, [[x, y], [x + w, y + 0.014]], INK, 0.016, 0.7);
  // The vice: two jaws, a screw between them and its handle.
  bar(p, [[-0.7, -0.99], [-0.33, -0.99]], 0.04, SLATE); put(p, [[-0.84, -0.88], [-0.83, -0.94], [-0.775, -1.0], [-0.79, -1.19], [-0.62, -1.215], [-0.655, -1.12], [-0.7, -1.07], [-0.7, -0.95], [-0.61, -0.92], [-0.6, -0.88]], IRON, { skin: rough(1) }); put(p, [[-0.53, -1.215], [-0.42, -1.18], [-0.385, -1.06], [-0.4, -0.91], [-0.46, -0.91], [-0.475, -1.06], [-0.51, -1.12]], IRON, { skin: rough(2) }); bar(p, [[-0.35, -1.13], [-0.31, -0.91]], 0.022, SLATE); for (const [x, y] of [[-0.352, -1.14], [-0.307, -0.9]]) p.lay(p.dot(x, y, 0.02), SLATE);
  // A plane with a curl of wood, and a saw that hangs at the front.
  put(p, [[0.08, -0.88], [0.1, -0.965], [0.22, -0.97], [0.36, -0.985], [0.43, -0.93], [0.44, -0.88]], WOOD, { skin: grain(7) }); put(p, curve([[0.32, -0.965], [0.3, -1.04], [0.37, -1.08], [0.4, -0.965]], 4), DARK_WOOD); put(p, [[0.2, -0.96], [0.25, -1.06], [0.28, -1.05], [0.25, -0.96]], SLATE); p.lay(p.line(curve([[0.53, -0.885], [0.6, -0.89], [0.62, -0.95], [0.57, -0.97], [0.55, -0.93]], 5), 0.014), LINEN);
  const saw = pts => turned(pts, 0.16, 0.3, -0.62), teeth = Array.from({ length: 23 }, (_, k) => [0.58 - k * 0.0195, -0.455 - 0.0035 * k + (k % 2 ? 0.014 : 0)]);
  p.lay(p.line([[0.65, -0.77], [0.65, -0.66]], 0.012), LINEN, 0.8); put(p, saw([[0.15, -0.6], [0.58, -0.62], ...teeth]), SLATE, { rim: 0.8 }); put(p, saw([[0.56, -0.645], [0.68, -0.665], [0.77, -0.64], [0.725, -0.56], [0.76, -0.46], [0.7, -0.42], [0.57, -0.44]]), WOOD, { skin: grain(9) }); p.lay(p.area(saw(oval(0.65, -0.54, 0.034, 0.055, 12))), INK, 0.9);
}
const MOUTH = [...arc(-0.24, -0.45, 0.33, 0.33, 0.5, 1, 16), [0.09, -0.16], [-0.57, -0.16]];
function stove(p, h) { // Of stone, with a pipe that goes up at the right.
  // The chimney: an iron pipe with two collars and a hat.
  put(p, box(0.5, -2.02, 0.76, -0.9), IRON, { skin: rough(1), deep: 0.5 }); for (const y of [-1.86, -1.4]) put(p, soft(0.46, y, 0.8, y + 0.075, 0.02), IRON); put(p, [[0.44, -2.05], [0.63, -2.17], [0.82, -2.05]], IRON); for (const x of [0.52, 0.74]) bar(p, [[x, -2.04], [x, -1.98]], 0.03, IRON, { rim: 0 });
  put(p, [[-0.96, 0], [-0.94, -0.86], [-0.88, -0.98], [0.82, -0.98], [0.9, -0.86], [0.93, 0]], times(CLAY, 0.62), { skin: rough(2) });
  // Its stones, laid in courses round the mouth.
  const in_ = (x, y) => Math.hypot(x + 0.24, Math.min(0, y + 0.45)) < 0.44 && y < -0.1;
  for (let r = 0; r < 4; r++) for (let k = 0, x = -0.93 + (r % 2) * -0.14; x < 0.9; k++) { const w = 0.25 + 0.13 * h(r * 9 + k), a = Math.max(x, -0.915), b = Math.min(x + w, 0.885), t = -0.93 + r * 0.225, mid = (a + b) / 2; x += w + 0.012; if (b - a < 0.07 || [a, mid, b].some(u => in_(u, t + 0.17) || in_(u, t + 0.06))) continue; put(p, soft(a + 0.012, t + 0.012, b - 0.012, t + 0.205, 0.035), times(CLAY, 0.62 + 0.26 * h(r * 9 + k + 40)), { o: 0.012, rim: 0.28, skin: rough(k + r) }); }
  for (let k = 0; k < 9; k++) { const a = Math.PI * (1 + (k + 0.5) / 9), q = 0.155, at = (r, s) => [-0.24 + Math.cos(a + s) * r, -0.45 + Math.sin(a + s) * r]; put(p, [at(0.345, -q), at(0.47, -q), at(0.47, q), at(0.345, q)], times(SLATE, 0.78 + 0.25 * h(k + 80)), { o: 0.014, rim: 0.3 }); }
  p.lay(p.area(MOUTH), INK); for (const x of [-0.42, -0.24, -0.06]) bar(p, [[x, -0.16], [x, -0.24]], 0.04, IRON, { rim: 0.2 }); bar(p, [[-0.56, -0.25], [0.08, -0.25]], 0.035, IRON, { rim: 0.2 }); for (let k = 0; k < 7; k++) p.lay(p.dot(-0.5 + k * 0.088, -0.3 - 0.03 * h(k + 60), 0.045), times(C.ink, 0.9));
  put(p, soft(-0.68, -0.14, 0.2, -0.05, 0.02), SLATE); // The sill.
  put(p, soft(-0.98, -1.06, 0.96, -0.96, 0.025), SLATE, { skin: rough(5), rim: 0.3 }); put(p, soft(0.42, -0.84, 0.7, -0.6, 0.03), IRON); for (const y of [-0.77, -0.72, -0.67]) seam(p, [[0.47, y], [0.65, y]], INK, 0.026, 0.85);
}
function forge(p, h) {
  stove(p, h);
  // The melting pot in its ring, with a lip to pour and tongs beside it.
  put(p, [[-0.66, -1.3], ...curve([[-0.64, -1.27], [-0.6, -1.13], [-0.46, -1.06], [-0.14, -1.06], [0, -1.13], [0.04, -1.27]], 4), [0.06, -1.3]], IRON, { skin: rough(6), deep: 0.5 }); put(p, [[-0.76, -1.38], [0.1, -1.38], [0.08, -1.3], [-0.66, -1.3]], SLATE); bar(p, [[0.22, -1.08], [0.36, -1.46]], 0.035, IRON); bar(p, [[0.3, -1.08], [0.27, -1.47]], 0.035, IRON); p.lay(p.dot(0.3, -1.25, 0.03), INK).lay(p.dot(0.3, -1.25, 0.016), SLATE);
}
function fire(p, k) { // In the mouth. Pale gold.
  const inside = p.area(MOUTH), G = light('#e9b765'); p.lay(p.halo(-0.24, -0.32, 0.5), light('#ffdf9c'), 0.62, inside);
  for (const [n, x, tall, w] of [[0, -0.44, 0.24, 0.1], [1, -0.32, 0.36, 0.13], [2, -0.17, 0.42, 0.14], [3, -0.04, 0.26, 0.1]]) { const t = tall * (0.78 + 0.4 * hash(n, k, 745)), s = 0.09 * (hash(n, k, 746) - 0.5), fire = q => curve([[x - w * q, -0.26], [x - w * 0.75 * q, -0.3 - t * 0.35 * q], [x + s, -0.3 - t * q], [x + w * 0.8 * q, -0.3 - t * 0.3 * q], [x + w * q, -0.26]], 5); p.lay(p.area(fire(1)), blend(G, FLAME, 0.7), 0.9, inside).lay(p.area(fire(0.6)), CORE, 0.95, inside); }
  for (let n = 0; n < 7; n++) p.lay(p.dot(-0.5 + n * 0.088, -0.285, 0.026 + 0.012 * hash(n, k, 747)), n % 2 ? CORE : FLAME, 0.9, inside); for (const x of [-0.42, -0.24, -0.06]) p.cut(p.line([[x, -0.16], [x, -0.26]], 0.05));
}
function forgeLight(p, h, k) { // The fire, and the metal in the pot.
  fire(p, k);
  p.lay(p.line([[-0.7, -1.385], [0.06, -1.385]], 0.04), FLAME, 0.9).lay(p.line([[-0.6 + 0.12 * k, -1.388], [-0.3 + 0.1 * k, -1.388]], 0.022), CORE); p.lay(p.halo(-0.32, -1.4, 0.3), light('#ffe6b8'), 0.22);
}
/** Forge 3 grows out of Forge 2: the same stove. A bell stands on its head as the pot, for its owner has beaten a bell to make it. */
const BRONZE = blend(BRASS, light('#5d6f58'), 0.55), RIM = -1.66;
function forge3(p, h) {
  stove(p, h);
  for (const y of [-1.87, -1.41]) put(p, soft(0.45, y, 0.81, y + 0.09, 0.02), BRASS, { rim: 0.7 }); // Brass collars on the pipe.
  for (const [a, b] of [[0.52, 0.66], [0.84, 0.98]]) put(p, [...arc(-0.24, -0.45, 0.49, 0.49, a, b, 8), ...arc(-0.24, -0.45, 0.42, 0.42, b, a, 8)], BRASS, { o: 0.012, rim: 0.6 }); // Two clasps round the mouth.
  // The yoke: a foot, two arms, and a cog at the right that tips the bell.
  put(p, soft(-0.72, -1.1, 0.1, -1.03, 0.02), BRASS_DARK, { rim: 0.6 }); for (const s of [-1, 1]) put(p, [[-0.31 + s * 0.27, -1.08], [-0.31 + s * 0.4, -1.08], [-0.31 + s * 0.5, -1.4], [-0.31 + s * 0.45, -1.5], [-0.31 + s * 0.38, -1.42]], times(BRASS, 0.8), { rim: 0.6 });
  // The bell, its mouth up: narrow at the crown, swinging out to a thick lip.
  const half = [[0.075, -1.1], [0.17, -1.14], [0.235, -1.22], [0.27, -1.34], [0.32, -1.47], [0.43, -1.57], [0.47, RIM + 0.02]], bell = put(p, both(half, -0.31), BRONZE, { skin: rough(8), rim: 0.9, deep: 0.5 }); for (const [y, w, m] of [[-1.22, 0.24, 0.026], [-1.5, 0.35, 0.04]]) p.lay(p.line(curve([[-0.31 - w, y], [-0.31, y + 0.05], [-0.31 + w, y]], 8), m), BRASS_LIT, 0.55, bell);
  put(p, soft(-0.81, RIM - 0.03, 0.19, RIM + 0.05, 0.025), times(BRONZE, 1.25), { rim: 0.9 }); for (const s of [-1, 1]) knob(p, -0.31 + s * 0.43, -1.44, 0.035);
  const teeth = Array.from({ length: 10 }, (_, k) => [0, 0.26, 0.5, 0.76].map((t, n) => { const a = (k + t) / 10 * TAU, r = n === 1 || n === 2 ? 0.15 : 0.115; return [0.3 + Math.cos(a) * r, -1.25 + Math.sin(a) * r]; })).flat(); bar(p, [[0.12, -1.44], [0.3, -1.25]], 0.045, IRON); put(p, teeth, BRASS, { rim: 0.8 }); p.lay(p.dot(0.3, -1.25, 0.05), INK).lay(p.dot(0.3, -1.25, 0.03), SLATE);
}
function forge3Light(p, h, k) {
  fire(p, k); const inside = p.area(MOUTH); p.lay(p.halo(-0.24, -0.3, 0.34), CORE, 0.5, inside);
  p.lay(p.line([[-0.74, RIM - 0.035], [0.12, RIM - 0.035]], 0.045), FLAME, 0.95).lay(p.line([[-0.62 + 0.14 * k, RIM - 0.038], [-0.22 + 0.1 * k, RIM - 0.038]], 0.026), CORE); p.lay(p.halo(-0.31, RIM - 0.06, 0.36), light('#ffe6b8'), 0.26);
}
const turnedLeg = (p, x, t) => put(p, both([[0.065, t], [0.065, t + 0.1], [0.035, t + 0.13], [0.06, t + 0.2], [0.045, t + 0.42], [0.028, t + 0.52], [0.05, t + 0.55], [0.035, 0]], x), DARK_WOOD, { skin: grain(x + 2, true) });
function table(p) {
  for (const x of [-0.8, 0.8]) turnedLeg(p, x, -0.74); put(p, box(-0.86, -0.74, 0.86, -0.6), DARK_WOOD, { skin: grain(2) }); put(p, box(-0.24, -0.72, 0.24, -0.6), times(WOOD, 0.85), { o: 0.018, skin: grain(3) }); knob(p, 0, -0.655, 0.032);
  put(p, soft(-0.965, -0.85, 0.965, -0.74, 0.04), WOOD, { skin: grain(5) }); for (const x of [-0.5, 0.31]) seam(p, [[x, -0.84], [x, -0.75]], INK, 0.016, 0.5);
}
function chair(p) { // A high back that ends in a point, like a narrow window.
  const back = q => curve([[-0.2 * q, -0.5], [-0.215 * q, -0.8], [-0.14 * q, -0.86 - 0.17 * q], [0, -0.9 - 0.26 * q], [0.14 * q, -0.86 - 0.17 * q], [0.215 * q, -0.8], [0.2 * q, -0.5]], 5);
  put(p, back(1), DARK_WOOD, { holes: [back(0.74)], skin: grain(1, true), rim: 0.7 }); for (const x of [-0.075, 0, 0.075]) bar(p, [[x, -0.5], [x * 1.05, x ? -0.99 : -1.06]], 0.022, WOOD, { rim: 0.3 });
  for (const [x, u] of [[-0.22, -0.28], [0.22, 0.28]]) bar(p, [[x, -0.44], [u, -0.02]], t => 0.05 - 0.018 * t, DARK_WOOD); bar(p, [[-0.24, -0.19], [0.24, -0.19]], 0.026, DARK_WOOD); put(p, soft(-0.31, -0.5, 0.31, -0.425, 0.03), WOOD, { skin: grain(2) }); put(p, curve([[-0.25, -0.5], [-0.22, -0.545], [0, -0.555], [0.22, -0.545], [0.25, -0.5]], 4), times(CLAY, 0.8), { skin: rough(1) });
}
function bed(p, h) { // Iron ends with a ring in each, a thin mattress and a blanket of patches.
  const end = (x, top, r) => { bar(p, [[x, -0.02], [x, top + 0.1]], 0.045, IRON); put(p, both([[0.004, top - 0.045], [0.022, top + 0.03], [0.036, top + 0.06], [0.02, top + 0.1], [0.034, top + 0.12]], x), IRON, { rim: 0.7 }); };
  end(-0.96, -0.98); end(0.96, -0.68); put(p, box(-0.95, -0.3, 0.95, -0.22), IRON); for (const x of [-0.7, -0.35, 0, 0.35, 0.7]) seam(p, curve([[x - 0.06, -0.21], [x + 0.03, -0.17], [x - 0.03, -0.14], [x + 0.06, -0.1]], 3), SLATE, 0.018, 0);
  put(p, soft(-0.92, -0.45, 0.92, -0.28, 0.06), LINEN, { skin: rough(1) }); for (let k = 0; k < 6; k++) seam(p, [[-0.84 + k * 0.07, -0.43], [-0.84 + k * 0.07, -0.3]], SLATE, 0.02, 0.4);
  put(p, curve([[-0.9, -0.45], [-0.91, -0.57], [-0.8, -0.64], [-0.55, -0.62], [-0.44, -0.54], [-0.45, -0.45]], 5), blend(LINEN, C.fog, 0.35), { skin: rough(2) }); seam(p, curve([[-0.84, -0.5], [-0.72, -0.53], [-0.6, -0.5]], 4), INK, 0.016, 0.45);
  const top = x => -0.5 - 0.07 * Math.sin(clamp((x + 0.5) / 1.4) * Math.PI) - 0.018 * Math.sin(x * 9), low = x => -0.17 + 0.02 * Math.sin(x * 11 + 1), xs = Array.from({ length: 25 }, (_, k) => -0.5 + k * 1.43 / 24), all = p.area([...xs.map(x => [x, top(x)]), ...xs.slice().reverse().map(x => [x, low(x)])]);
  put(p, [...xs.map(x => [x, top(x)]), ...xs.slice().reverse().map(x => [x, low(x)])], times(SLATE, 0.8), { skin: rough(3) });
  const colours = [times(SLATE, 0.8), times(CLAY, 0.9), SLATE, times(blend(LINEN, UMBER, 0.4), 0.85), times(CLAY, 0.6), times(SLATE, 0.65), times(CLAY, 0.75), times(UMBER_PALE, 0.6)];
  for (let r = 0; r < 2; r++) for (let k = 0; k < 6; k++) { const a = -0.5 + k * 0.245 - r * 0.09, b = a + 0.235, t = r ? -0.355 : -0.6, w = r ? -0.14 : -0.365, c = colours[(k * 3 + r * 5) % 8]; p.lay(p.area(box(a, t, b, w)), (x, y) => times(c, (0.95 - 0.5 * (y + 0.36)) * rough(k)(x, y)), 1, all); p.lay(p.line([[a - 0.005, t], [a - 0.005, w]], 0.014), INK, 0.55, all); }
  p.lay(p.line(xs.map(x => [x, -0.36]), 0.016), INK, 0.5, all); for (const k of [1, 3, 4]) stitches(p, [[-0.47 + k * 0.245, -0.345], [-0.3 + k * 0.245, -0.345]], 4, LINEN); stitches(p, [[0.25, -0.52], [0.25, -0.38]], 3, LINEN);
  p.lay(p.line(xs.map(x => [x, top(x) + 0.016]), 0.03), blend(SLATE, PALE, 0.6), 0.4, all).lay(p.line(xs.map(x => [x, low(x) - 0.02]), 0.05), INK, 0.35, all); put(p, [...xs.slice(0, 4).map(x => [x, top(x) - 0.004]), ...xs.slice(0, 4).reverse().map(x => [x - 0.01, -0.2])], LINEN, { o: 0.018 }); // The turned over edge.
  bar(p, [[-0.96, -0.86], [-0.96, -0.3]], 0.045, IRON);
}
function doorShut(p) { // From its edge. It fills the way, so it is as solid as a wall; a little of its face shows how thick it is.
  put(p, box(-0.24, -2, 0.24, -1.9), DARK_WOOD, { skin: grain(1) }); put(p, box(-0.24, -0.07, 0.24, 0), DARK_WOOD, { skin: grain(2) });
  put(p, [[0.07, -1.9], [0.19, -1.86], [0.19, -0.1], [0.07, -0.07]], times(WOOD, 0.55), { skin: grain(3, true), rim: 0 }); put(p, box(-0.12, -1.9, 0.08, -0.07), WOOD, { skin: grain(4, true) }); seam(p, [[-0.03, -1.88], [-0.03, -0.09]], INK, 0.014, 0.35);
  for (const y of [-1.55, -0.42]) { put(p, box(-0.15, y - 0.07, 0.11, y + 0.07), IRON, { o: 0.022 }); put(p, [[0.1, y - 0.065], [0.2, y - 0.055], [0.2, y + 0.055], [0.1, y + 0.065]], times(IRON, 0.7), { o: 0.014, rim: 0 }); for (const x of [-0.08, 0.04]) p.lay(p.dot(x, y, 0.024), INK).lay(p.dot(x - 0.003, y - 0.004, 0.015), SLATE); }
  for (const s of [-1, 1]) { bar(p, [[s * 0.12, -0.95], [s * 0.21, -0.95]], 0.035, BRASS_DARK, { rim: 0 }); knob(p, s * 0.235, -0.95, 0.046); }
}
function doorOpen(p) { // Swung towards us: narrow, its near edge taller than the one at the hinges, and darker than the shut one.
  const L = -0.3, R = 0.2, at = (u, v) => [mix(L, R, u), mix(mix(-1.8, -1.985, u), mix(-0.12, -0.015, u), v)], quad = (a, b, t, w) => [at(a, t), at(b, t), at(b, w), at(a, w)], wood = times(WOOD, 0.55);
  put(p, box(L - 0.075, -1.88, L + 0.005, -0.06), times(DARK_WOOD, 0.8), { skin: grain(6, true), rim: 0.3 });
  put(p, [at(1, 0), [R + 0.065, -1.955], [R + 0.065, -0.03], at(1, 1)], WOOD, { skin: grain(4, true), rim: 0.6 }); put(p, quad(0, 1, 0, 1), wood, { rim: 0.35, skin: grain(1, true) }); for (const u of [0.22, 0.45, 0.7]) seam(p, [at(u, 0.005), at(u, 0.995)], INK, 0.022, 0.8);
  for (const v of [0.2, 0.8]) { put(p, [at(-0.03, v - 0.03), at(0.72, v - 0.024), at(0.86, v), at(0.72, v + 0.024), at(-0.03, v + 0.03)], times(IRON, 0.75), { rim: 0.4 }); for (const u of [0.12, 0.36, 0.6]) p.lay(p.dot(...at(u, v), 0.012), SLATE); }
  const [x, y] = at(0.5, 0.4); put(p, oval(x, y, 0.095, 0.16), times(IRON, 0.75), { rim: 0.45 }); p.lay(p.area(oval(x, y, 0.066, 0.122)), times(GLASS, 0.24)).lay(p.line([[x - 0.035, y + 0.04], [x + 0.02, y - 0.08]], 0.018), GLASS, 0.4); for (const l of [[[x, y - 0.12], [x, y + 0.12]], [[x - 0.066, y], [x + 0.066, y]]]) p.lay(p.line(l, 0.016), times(IRON, 0.7));
  const [a, b] = at(0.88, 0.53); p.lay(p.line(arc(a, b + 0.05, 0.022, 0.05, 0, 0.99, 12), 0.016), times(BRASS, 0.8)); knob(p, a, b, 0.026);
}

// ---------------------------------------------------------------- Lamps. The lit picture lies over the one that is out: only what shines
const CHIMNEY = both([[0.034, -1.05], [0.042, -0.88], [0.1, -0.76], [0.118, -0.68], [0.082, -0.57], [0.07, -0.52]]);
function oilLamp(p) { // An oil lamp for a table: a tall glass, a drop for a belly, a wheel for the wick. No hat and no frame: those are Wick's.
  p.lay(p.area(CHIMNEY), GLASS, 0.26).lay(p.line(CHIMNEY.slice(0, 6), 0.014), INK, 0.6).lay(p.line(CHIMNEY.slice(6), 0.014), PALE, 0.55).lay(p.line([[-0.022, -1.0], [-0.03, -0.88], [-0.074, -0.75], [-0.084, -0.68]], 0.014), PALE, 0.8); p.lay(p.line([[0, -0.52], [0, -0.585]], 0.026), LINEN, 0.9);
  put(p, both([[0.085, -0.535], [0.105, -0.5], [0.05, -0.455]]), times(BRASS, 0.85), { rim: 0.7 }); bar(p, [[0.06, -0.485], [0.165, -0.485]], 0.014, BRASS_DARK, { rim: 0 }); knob(p, 0.175, -0.485, 0.026);
  p.lay(p.line(curve([[-0.17, -0.36], [-0.275, -0.38], [-0.285, -0.25], [-0.12, -0.2]], 6), 0.022), times(BRASS, 0.6)).lay(p.line(curve([[-0.175, -0.365], [-0.28, -0.385], [-0.29, -0.25]], 6), 0.008), BRASS_LIT, 0.8);
  put(p, both(curve([[0.04, -0.46], [0.13, -0.41], [0.205, -0.34], [0.17, -0.25], [0.04, -0.17]], 5)), times(SLATE, 0.8), { deep: 0.6, skin: rough(1) }); p.lay(p.line(arc(-0.01, -0.32, 0.145, 0.085, 0.54, 0.68, 6), 0.02), PALE, 0.75);
  put(p, both(curve([[0.03, -0.18], [0.025, -0.13], [0.07, -0.075], [0.17, -0.035], [0.2, 0]], 5)), times(BRASS, 0.85), { rim: 0.7 });
}
function oilLight(p) { p.lay(p.area(CHIMNEY), light('#ffe0a4'), 0.6).lay(p.halo(0, -0.7, 0.32), light('#ffe6b8'), 0.55); flame(p, 0, -0.57, 0.74); for (const l of [CHIMNEY.slice(0, 6), CHIMNEY.slice(6)]) p.lay(p.line(l, 0.012), CORE, 0.7); }
function mine(p) { // Morning: half a sun that comes up over a line. Nothing else in the game has this shape.
  const go = (o, c, a) => { p.lay(p.area([...arc(0, 0.09, 0.09 + o, 0.09 + o, 0.5, 1, 14)]), c, a).lay(p.line([[-0.19, 0.115], [0.19, 0.115]], 0.036 + o * 2), c, a); for (let k = 0; k < 5; k++) { const t = Math.PI * (1.1 + 0.2 * k), r = k % 2 ? 0.2 : 0.22; p.lay(p.line([[Math.cos(t) * 0.14, 0.08 + Math.sin(t) * 0.14], [Math.cos(t) * r, 0.08 + Math.sin(t) * r]], 0.034 + o * 2), c, a); } }; go(0.022, INK, 0.75); go(0, light('#f4e9cd'), 1);
}
const TOP = -2.62, HEAD = [[-0.17, TOP + 0.3], [-0.245, TOP - 0.2], [0.245, TOP - 0.2], [0.17, TOP + 0.3]], BARS = [-0.2, 0, 0.2].map(u => [[u * 0.8, TOP + 0.3], [u * 1.16, TOP - 0.2]]);
function post(p) {
  const c = times(IRON, 0.8); put(p, both([[0.045, TOP + 0.5], [0.05, -0.55], [0.09, -0.46], [0.14, -0.38], [0.17, -0.16], [0.25, -0.1], [0.27, 0]]), c, { skin: rough(1), deep: 0.45 }); for (const y of [-0.86, -1.75]) put(p, soft(-0.085, y - 0.04, 0.085, y + 0.04, 0.02), c); for (const x of [-0.07, 0.07]) seam(p, [[x, -0.36], [x * 1.25, -0.16]], INK, 0.022, 0.6);
  // The arm for the hook: it goes out to the right and bends back in a curl.
  bar(p, curve([[0.03, -1.78], [0.16, -1.98], [0.36, -2.0], [0.4, -1.9]], 6), 0.045, c); bar(p, [[0.03, -1.98], [0.36, -1.98]], 0.035, c, { rim: 0.3 }); knob(p, 0.39, -1.88, 0.034, times(IRON, 1.1));
  p.lay(p.area(HEAD), GLASS, 0.34).lay(p.line([[-0.15, TOP - 0.15], [-0.1, TOP + 0.2]], 0.03), PALE, 0.5); bar(p, [[0, TOP + 0.28], [0, TOP + 0.16]], 0.05, LINEN, { rim: 0 }); for (const l of [...BARS, [HEAD[0], HEAD[3]]]) bar(p, l, 0.028, c, { o: 0.016, rim: 0.3 });
  put(p, both([[0.22, TOP + 0.29], [0.17, TOP + 0.38], [0.06, TOP + 0.44], [0.05, TOP + 0.52]]), c); put(p, both([[0.01, TOP - 0.44], [0.04, TOP - 0.36], [0.23, TOP - 0.27], [0.32, TOP - 0.2], [0.32, TOP - 0.17]]), c);
}
function postLight(p) { p.lay(p.area(HEAD), light('#ffe0a4'), 0.72).lay(p.halo(0, TOP + 0.06, 0.46), light('#ffe6b8'), 0.55); flame(p, 0, TOP + 0.2, 1.05); for (const l of BARS) p.cut(p.line(l, 0.034), l === BARS[1] ? 0.55 : 0.9); p.cut(p.area(both([[0.02, TOP - 0.5], [0.23, TOP - 0.28], [0.33, TOP - 0.17]])), 0.85).cut(p.area(both([[0.22, TOP + 0.29], [0.17, TOP + 0.5]])), 0.85); }
const BELLY = t => 0.29 * Math.sin(Math.PI * (0.16 + 0.68 * t)) ** 0.8, PAPERS = both(Array.from({ length: 15 }, (_, k) => [BELLY(k / 14), 0.24 + 0.46 * k / 14]).map(q => q));
const ribs = (p, c, w, much) => { for (let k = 1; k < 7; k++) { const t = k / 7, y = 0.24 + 0.46 * t, r = BELLY(t); p.lay(p.line(curve([[-r, y], [0, y + 0.03], [r, y]], 6), w), c, much); } };
function paper(p) { // Ribbed paper with a mended tear. It hangs from a thread and weighs nothing.
  bar(p, [[0, 0], [0, 0.2]], 0.018, DARK_WOOD, { o: 0.012, rim: 0 }); put(p, PAPERS, times(LINEN, 0.95), { deep: 0.45 }); ribs(p, INK, 0.016, 0.42); put(p, soft(-0.15, 0.19, 0.15, 0.25, 0.015), DARK_WOOD, { o: 0.02 }); put(p, soft(-0.14, 0.695, 0.14, 0.75, 0.015), DARK_WOOD, { o: 0.02 });
  put(p, turned(box(0.06, 0.38, 0.17, 0.48), 0.25, 0.11, 0.43), times(CLAY, 0.95), { o: 0.01, rim: 0 }); stitches(p, [[0.055, 0.37], [0.165, 0.4]], 3, INK); bar(p, [[0, 0.76], [0, 0.82]], 0.02, DARK_WOOD, { o: 0.012, rim: 0 }); for (const u of [-0.03, 0, 0.03]) p.lay(p.line([[u * 0.4, 0.82], [u, 0.95]], 0.03), INK).lay(p.line([[u * 0.4, 0.82], [u, 0.94]], 0.016), LINEN, 0.9);
}
function paperLight(p) { const a = p.area(PAPERS); p.lay(a, light('#f0cf8f'), 0.8).lay(p.halo(0, 0.5, 0.36), CORE, 0.95, a); ribs(p, light('#a98a55'), 0.016, 0.45); p.lay(p.area(turned(box(0.06, 0.38, 0.17, 0.48), 0.25, 0.11, 0.43)), light('#d9b87c'), 0.6); p.cut(p.area(box(-0.16, 0.17, 0.16, 0.255)), 1).cut(p.area(box(-0.15, 0.69, 0.15, 0.77)), 1); }
const FAN = (s, r) => curve(Array.from({ length: 11 }, (_, k) => { const a = Math.PI * (1.02 + 0.96 * k / 10), q = r * (k % 2 ? 1 : 0.93); return [Math.cos(a) * q * 0.95 + s, -0.42 + Math.sin(a) * q]; }), 4), SHELL = [...FAN(0, 0.36), [0.12, -0.34], [-0.12, -0.34]];
function pearl(p) { // A shell of glass that stands open, and the pearl in it.
  put(p, both([[0.06, -0.35], [0.045, -0.2], [0.075, -0.17], [0.045, -0.13], [0.2, -0.05], [0.24, 0]]), BRASS); p.lay(p.area(SHELL), (x, y) => times(GLASS, 0.62 + 0.5 * clamp(-y - 0.42))); for (let k = 1; k < 10; k += 2) { const a = Math.PI * (1.02 + 0.96 * (k + 1) / 10); if (k < 9) p.lay(p.line([[Math.cos(a) * 0.09, -0.38 + Math.sin(a) * 0.05], [Math.cos(a) * 0.31, -0.42 + Math.sin(a) * 0.33]], 0.016), INK, 0.45); } p.lay(p.line(FAN(0, 0.35), 0.014), PALE, 0.8);
  put(p, [...arc(0, -0.4, 0.3, 0.12, 0, 0.5, 14)], times(GLASS, 0.8), { rim: 0.2 }); p.lay(p.line([[-0.31, -0.405], [0.31, -0.405]], 0.026), PALE, 0.55); put(p, oval(0, -0.48, 0.1), blend(LINEN, C.fog, 0.5), { o: 0.024, deep: 0.5 }); p.lay(p.dot(-0.03, -0.515, 0.022), PALE);
}
function pearlLight(p) { const a = p.area(SHELL); p.lay(a, light('#cfd8cc'), 0.42).lay(p.halo(0, -0.48, 0.42), COOL, 0.62); p.lay(p.area(oval(0, -0.48, 0.1)), COOL).lay(p.dot(0, -0.48, 0.06), [1, 1, 1]); p.lay(p.line(FAN(0, 0.345), 0.02), COOL, 0.6); }

// ---------------------------------------------------------------- What holds a hook. The hook itself is the game's own; its ring is at 0, -0.3
function arm(p, h, k) {
  if (k === 0) { put(p, soft(-0.2, -0.5, 0.2, -0.43, 0.015), IRON); for (const x of [-0.13, 0.13]) p.lay(p.dot(x, -0.465, 0.017), INK, 0.9); bar(p, [[0, -0.44], [0, -0.31]], 0.05, IRON); }
  if (k === 1) { put(p, soft(-0.55, -0.44, -0.42, 0.16, 0.02), IRON); for (const y of [-0.37, 0.09]) p.lay(p.dot(-0.46, y, 0.02), INK, 0.9).lay(p.dot(-0.463, y - 0.004, 0.011), SLATE); bar(p, curve([[-0.43, 0.02], [-0.34, -0.1], [-0.28, -0.26], [-0.12, -0.36]], 6), 0.04, IRON); bar(p, [[-0.43, -0.37], [0.02, -0.37]], 0.055, IRON); bar(p, [[0, -0.37], [0, -0.3]], 0.04, IRON, { rim: 0 }); }
  if (k === 2) { const plate = oval(0, 0, 0.22, 0.27, 8); put(p, plate, times(IRON, 0.72), { rim: 0.25, skin: rough(1) }); for (let q = 0; q < 4; q++) { const a = Math.PI / 4 + q * Math.PI / 2; p.lay(p.dot(Math.cos(a) * 0.175, Math.sin(a) * 0.21, 0.014), SLATE); } bar(p, [[0, -0.36], [0, -0.22]], 0.036, IRON); }
}

// ---------------------------------------------------------------- Pots and their pieces. Grey clay, never red clay
function pot(p, h, k) {
  if (k === 0) { // Tall, with two ears.
    for (const s of [-1, 1]) bar(p, curve([[s * 0.1, -0.72], [s * 0.27, -0.72], [s * 0.25, -0.52]], 5), 0.045, CLAY); put(p, both(curve([[0.13, -0.84], [0.09, -0.74], [0.24, -0.52], [0.26, -0.36], [0.17, -0.1], [0.14, 0]], 5)), CLAY, { skin: rough(1), deep: 0.55 }); put(p, soft(-0.16, -0.88, 0.16, -0.81, 0.025), CLAY); for (const y of [-0.46, -0.4]) p.lay(p.line(curve([[-0.24, y], [0, y + 0.035], [0.24, y]], 5), 0.022), LINEN, 0.65);
  } else if (k === 1) { // Round, with a cloth tied over it.
    put(p, both(curve([[0.14, -0.52], [0.28, -0.42], [0.335, -0.26], [0.26, -0.08], [0.17, 0]], 5)), SLATE, { skin: rough(2), deep: 0.6 }); p.lay(p.line(arc(-0.02, -0.27, 0.24, 0.18, 0.52, 0.66, 6), 0.034), PALE, 0.35); for (let n = 0; n < 5; n++) p.lay(p.line([[-0.2 + n * 0.1, -0.2], [-0.15 + n * 0.1, -0.14], [-0.1 + n * 0.1, -0.2]], 0.02), LINEN, 0.6);
    put(p, curve([[-0.2, -0.45], [-0.15, -0.54], [-0.13, -0.61], [0, -0.64], [0.13, -0.61], [0.15, -0.54], [0.21, -0.44], [0.1, -0.48], [0, -0.44], [-0.1, -0.49]], 4, true), LINEN, { o: 0.024 }); bar(p, curve([[-0.15, -0.54], [0, -0.52], [0.15, -0.54]], 4), 0.024, DARK_WOOD, { o: 0.012, rim: 0 });
  } else { // Broad and squat, cracked and glued with brass.
    put(p, both(curve([[0.3, -0.44], [0.27, -0.36], [0.33, -0.24], [0.27, -0.08], [0.2, 0]], 5)), times(CLAY, 0.8), { skin: rough(3), deep: 0.5 }); put(p, soft(-0.345, -0.51, 0.345, -0.43, 0.03), CLAY); p.lay(p.line([[0.06, -0.43], [0.1, -0.34], [0.04, -0.27], [0.12, -0.17], [0.09, -0.08]], 0.034), INK, 0.8).lay(p.line([[0.06, -0.43], [0.1, -0.34], [0.04, -0.27], [0.12, -0.17], [0.09, -0.08]], 0.018), BRASS_LIT, 0.8); p.lay(p.line([[0.04, -0.27], [-0.08, -0.22]], 0.026), INK, 0.8).lay(p.line([[0.04, -0.27], [-0.07, -0.225]], 0.013), BRASS_LIT, 0.8);
  }
}
const shard = (p, h, k) => { const l = [[[-0.1, -0.05], [-0.01, -0.1], [0.1, -0.06], [0.05, 0.07], [-0.05, 0.05]], [[-0.09, 0.06], [-0.04, -0.09], [0.09, 0.04]], [[-0.11, -0.02], [0.02, -0.07], [0.11, 0.02], [0, 0.04]], [[-0.07, -0.08], [0.06, -0.07], [0.09, 0.03], [-0.03, 0.09]]][k]; put(p, l, [CLAY, SLATE, times(CLAY, 0.8), LINEN][k], { o: 0.02, rim: 0.6, skin: rough(k) }); };

// ---------------------------------------------------------------- To play with
const RAG = times(blend(CLAY, SLATE, 0.45), 0.75);
function dummy(p, h, k) { // A rag doll on a pole, with two buttons for eyes. Hit: it bends away. No lines for the blow: the game has its own sparks.
  const lean = k ? 0.2 : 0, at = pts => turned(pts, lean, 0, -0.3), sack = blend(LINEN, UMBER, 0.45);
  put(p, both([[0.06, -0.12], [0.2, -0.06], [0.3, 0]]), DARK_WOOD); bar(p, at([[0, -0.1], [0, -0.5]]).map(([x, y], i) => i ? [x, y] : [0, -0.1]), 0.07, WOOD);
  bar(p, at([[-0.32, k ? -0.6 : -0.74], [k ? 0.2 : 0.32, k ? -0.86 : -0.74]]), 0.05, WOOD); for (const s of [-1, 1]) { const y = -0.74 + (k ? s * -0.11 : 0), at = pts => turned(pts.map(([u, v]) => [k && s > 0 ? 0.17 + (u - 0.17) * 0.35 : u, v]), lean, 0, -0.3); put(p, at(curve([[s * 0.17, y - 0.07], [s * 0.33, y - 0.055], [s * 0.36, y + 0.03], [s * 0.17, y + 0.08]], 4)), RAG, { o: 0.024 }); for (const q of [-0.03, 0, 0.03]) p.lay(p.line(at([[s * 0.35, y + q * 0.6], [s * 0.42, y + q * 1.6]]), 0.018), UMBER_PALE); }
  put(p, at(both(curve([[0.13, -0.88], [0.2, -0.78], [0.23, -0.52], [0.15, -0.36], [0.05, -0.32]], 5))), RAG, { skin: rough(1) }); for (const [q, c] of [[0.115, LINEN], [0.09, RAG], [0.036, LINEN]]) p.lay(p.area(at(oval(0, -0.6, q))), c, 0.9); stitches(p, at([[-0.17, -0.42], [0.16, -0.42]]), 5, LINEN);
  put(p, at(curve([[0, -0.88], [-0.15, -0.94], [-0.18, -1.08], [-0.1, -1.2], [0.02, -1.23], [0.13, -1.18], [0.18, -1.05], [0.14, -0.93]], 5, true)), sack, { skin: rough(2) }); p.lay(p.line(at([[-0.12, -0.885], [0.12, -0.885]]), 0.024), WOOD);
  for (const [x, r] of [[-0.07, 0.04], [0.075, 0.032]]) { const [u, v] = at([[x, -1.07]])[0]; p.lay(p.dot(u, v, r + 0.006), INK).lay(p.dot(u, v, r * 0.9), times(BRASS, 0.8)).lay(p.dot(u - r * 0.25, v - r * 0.3, r * 0.3), BRASS_LIT, 0.6); for (const s of [-1, 1]) p.lay(p.dot(u + s * 0.011, v, 0.008), INK); } p.lay(p.line(at(k ? oval(0, -0.965, 0.03, 0.026, 10) : [[-0.05, -0.97], [0, -0.96], [0.06, -0.975]]), 0.02), INK, 0.85); stitches(p, at([[0.05, -1.2], [0.13, -1.13]]), 3, INK);
}
function dinnerBell(p, h, k) { // A flat bent bar, open at one corner. Nothing about it is a bell with a clapper.
  for (const s of [-1, 1]) bar(p, [[s * 0.28, 0], [s * 0.28, -1.0]], 0.05, DARK_WOOD); bar(p, [[-0.36, -1.0], [0.36, -1.0]], 0.065, WOOD); for (const s of [-1, 1]) put(p, box(s * 0.28 - 0.09, -0.05, s * 0.28 + 0.09, 0), DARK_WOOD);
  const a = k ? 0.3 : 0, at = pts => turned(pts, a, 0, -0.96); bar(p, at([[0, -0.97], [0, -0.82]]), 0.016, LINEN, { o: 0.012, rim: 0 }); bar(p, at([[0.07, -0.42], [0.185, -0.42], [0, -0.8], [-0.185, -0.42], [-0.03, -0.42]]), 0.052, SLATE); 
  const b = k ? [[0.1, -0.68], [0.3, -0.58]] : [[0.2, -0.93], [0.17, -0.68]]; bar(p, b, 0.032, IRON); if (!k) p.lay(p.dot(0.2, -0.94, 0.02), INK);
}
const FUSE = curve([[-0.12, -0.42], [-0.14, -0.51], [-0.05, -0.56], [0.04, -0.5], [0.12, -0.54]], 8);
function popper(p) { // A squat tin with a paper label: a toy that bangs.
  bar(p, FUSE, 0.026, LINEN, { o: 0.016, rim: 0 }); put(p, soft(-0.225, -0.38, 0.225, 0, 0.03), SLATE, { deep: 0.6 }); p.lay(p.area(box(-0.22, -0.3, 0.22, -0.09)), times(LINEN, 0.95)).lay(p.area(box(0.09, -0.3, 0.22, -0.09)), INK, 0.22); put(p, soft(-0.25, -0.42, 0.25, -0.35, 0.02), IRON); put(p, soft(-0.24, -0.045, 0.24, 0, 0.015), IRON, { o: 0.018 }); knob(p, -0.12, -0.43, 0.04);
  for (let k = 0; k < 8; k++) { const a = k / 8 * TAU; p.lay(p.line([[-0.02 + Math.cos(a) * 0.035, -0.195 + Math.sin(a) * 0.035], [-0.02 + Math.cos(a) * (k % 2 ? 0.065 : 0.09), -0.195 + Math.sin(a) * (k % 2 ? 0.065 : 0.09)]], 0.02), IRON); }
}
function popperLight(p, h, k) { const n = [FUSE.length - 1, Math.round(FUSE.length * 0.6), Math.round(FUSE.length * 0.25)][k], [x, y] = FUSE[n]; if (k) p.lay(p.line(FUSE.slice(n), 0.034), INK, 0.9); p.lay(p.halo(x, y, 0.17), light('#ffe6b8'), 0.55); for (let q = 0; q < 6; q++) { const a = q / 6 * TAU + k * 0.5, r = q % 2 ? 0.085 : 0.13; p.lay(p.line([[x, y], [x + Math.cos(a) * r, y + Math.sin(a) * r]], t => 0.036 * (1 - t) + 0.006), CORE); } p.lay(p.dot(x, y, 0.036), [1, 1, 1]); }

// ---------------------------------------------------------------- To the sheet
/** Nothing that stands about is brighter than a Lantern Spirit before it, and a lamp that is out must look out. */
const TONE = 0.7, DIMMER = { 'paper-lantern': 0.62, 'pearl-lamp': 0.68, 'door-open': 0.85, popper: 0.85 };
const draw = { chest, 'chest-light': chestLight, workbench, 'forge-2': forge, 'forge-2-light': forgeLight, 'forge-3': forge3, 'forge-3-light': forge3Light, table, chair, bed, 'door-shut': doorShut, 'door-open': doorOpen, lamp: oilLamp, 'lamp-light': oilLight, 'lamp-mine': mine, 'lamp-post': post, 'lamp-post-light': postLight, 'paper-lantern': paper, 'paper-lantern-light': paperLight, 'pearl-lamp': pearl, 'pearl-lamp-light': pearlLight, 'hook-arm': arm, pot, shard, 'practice-dummy': dummy, 'dinner-bell': dinnerBell, popper, 'popper-light': popperLight, ...street };
const ORIGIN = { corner: () => [0, 0], middle: q => [q.w / 2, q.h / 2], foot: q => [q.w / 2, q.h], top: q => [q.w / 2, 0], wall: q => [0, q.h / 2] };
const all = stands.filter(q => draw[q.name]).flatMap(q => Array.from({ length: q.frames }, (_, k) => {
  const [x, y] = ORIGIN[q.at](q), wide = Math.round(q.w * q.per / 4) * 4, high = Math.round(q.h * q.per / 4) * 4, canvas = new Canvas(wide, high, q.per, { x, y }), n = stands.indexOf(q); draw[q.name](canvas, v => hash(n * 20 + k, v, 749), k); if (!q.own) canvas.rgb.forEach((v, i, all) => { all[i] = v * TONE * (DIMMER[q.name] ?? 1); }); if (!q.own && q.name !== 'buried-lamp') contour(canvas);
  return { name: q.frames > 1 ? `${q.name}-${k + 1}` : q.name, canvas, lift: q.own ? 1 : 2, hinge: q.at === 'corner' ? [0, q.per] : [x * q.per, y * q.per] };
}));
writeFileSync(join(here, 'stands.json'), JSON.stringify(sheet(join(here, 'stands'), 'stands', 160, all, { wide: 1600 })) + '\n'); say(`${all.length} pictures`);
