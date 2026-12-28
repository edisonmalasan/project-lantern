// Group (f): what a Lantern Spirit holds, throws and puts down. Writes the sheet hand, and holds.json: how each thing is carried.
//   node docs/sandbox/look/step-1/hand.mjs
// Units are Blocks. A held thing points to the right, 0,0 is the hand; the edge that hits first is below. The shapes are those of the icons, so that a thing is known in the bag and in the hand.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { blend, clamp, curve, hash, light, mix, smooth } from '../brush.mjs';
import { C, PALE, UMBER, UMBER_PALE, say } from '../cave.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { BRASS, BRASS_DARK, BRASS_LIT } from './ground.mjs';
import { hand, here } from './list.mjs';
import { DARK_WOOD, INK, IRON, LINEN, SLATE, TAU, WOOD, arc, bar, both, box, contour, flame, knob, oval, put, rough, seam, soft, stitches, times, turned } from './things.mjs';

const STEEL = light('#5c6970'), SHEARS = light('#76848b'), BRONZE = blend(BRASS, light('#6f7a55'), 0.4), WAX = light('#b3aa92'), BLACK = light('#2a3339'), CREAM = light('#fff6dc'), WARM = light('#f4e2b4');
const closed = l => [...l, l[0]], to = (x, y) => pts => pts.map(([u, v]) => [u + x, v + y]);
/** From a thing that stands to one that lies: up becomes right, its front below. */
const lie = pts => pts.map(([u, v]) => [-v, u]);
/** A handle of old wood, bound where the hand holds it, from x = a to b. */
const handle = (p, a, b, w = 0.036) => { put(p, [[a, -w * 1.25], [a + 0.06, -w * 0.95], [0.3, -w * 0.8], [b, -w], [b, w], [0.3, w * 0.75], [a + 0.06, w], [a, w * 1.3]], WOOD, { skin: rough(1), rim: 0.7 }); for (const x of [-0.07, -0.02, 0.03, 0.08]) bar(p, [[x - 0.012, -w * 1.15], [x + 0.012, w * 1.15]], 0.032, times(LINEN, 0.62), { o: 0, rim: 0.3 }); };
const cog = (x, y, r, teeth) => Array.from({ length: teeth }, (_, k) => [0, 0.24, 0.5, 0.74].map((t, n) => { const q = (k + t) / teeth * TAU, s = n === 1 || n === 2 ? r : r * 0.78; return [x + Math.cos(q) * s, y + Math.sin(q) * s]; })).flat();
const edge = (p, pts, w = 0.026) => p.lay(p.line(pts, t => w * (0.45 + 0.55 * Math.sin(Math.PI * clamp(t, 0.08, 0.92)))), PALE, 0.8);

// ---------------------------------------------------------------- Tools
function scrapPick(p) { // Two pieces of scrap that never belonged together, held by a cogwheel.
  handle(p, -0.2, 0.7); put(p, [[0.6, -0.36], [0.665, -0.3], [0.735, -0.1], [0.74, 0.08], [0.7, 0.26], [0.62, 0.38], [0.52, 0.43], [0.58, 0.3], [0.61, 0.16], [0.605, 0.0], [0.59, -0.14], [0.54, -0.28]], IRON, { skin: rough(1), rim: 0.95 });
  edge(p, [[0.52, 0.43], [0.62, 0.38], [0.7, 0.26]]); seam(p, [[0.67, -0.2], [0.63, -0.12]], INK, 0.024, 0.8); p.lay(p.area(cog(0.665, 0, 0.122, 8)), INK, 0.6); put(p, cog(0.665, 0, 0.108, 8), STEEL, { rim: 0.8 }); p.lay(p.dot(0.665, 0, 0.038), INK).lay(p.dot(0.665, 0, 0.022), BRASS_DARK);
}
function bellPick(p) { // Cut from the rim of a bell: one even curve.
  handle(p, -0.2, 0.72); const f = put(p, curve([[0.46, -0.46], [0.66, -0.27], [0.765, 0], [0.66, 0.27], [0.46, 0.46], [0.55, 0.24], [0.6, 0], [0.55, -0.24]], 7, true), blend(BRASS, BRONZE, 0.5), { rim: 1, deep: 0.55 });
  p.lay(p.line(curve([[0.535, -0.33], [0.655, -0.15], [0.69, 0], [0.655, 0.15], [0.535, 0.33]], 7), 0.016), BRASS_LIT, 0.7, f).lay(p.line(curve([[0.55, -0.27], [0.63, -0.1], [0.645, 0], [0.63, 0.1], [0.55, 0.27]], 7), 0.014), INK, 0.6, f);
  put(p, soft(0.585, -0.075, 0.79, 0.075, 0.02), BRASS_DARK, { rim: 0.9 }); for (const x of [0.635, 0.735]) knob(p, x, 0, 0.018, BRASS);
}
function axe(p) {
  handle(p, -0.2, 0.8); put(p, [[0.6, -0.055], [0.74, -0.055], [0.755, 0.1], [0.845, 0.32], [0.69, 0.385], [0.47, 0.32], [0.585, 0.12]], IRON, { rim: 0.85, skin: rough(3) }); edge(p, curve([[0.84, 0.325], [0.69, 0.38], [0.48, 0.325]], 6), 0.036);
  seam(p, curve([[0.63, 0.12], [0.6, 0.2], [0.55, 0.26]], 5), PALE, 0.018, 0.4); put(p, box(0.59, -0.085, 0.75, -0.045), IRON, { rim: 0.8 }); knob(p, 0.67, 0.0, 0.02, STEEL);
}
function snipperAxe(p) { // One half of the Wick Snipper: its blade is the axe, its ring looks out behind.
  const ring = closed(oval(0.655, -0.2, 0.1, 0.1, 20)); p.lay(p.line(ring, 0.072), INK, 0.7).lay(p.line(ring, 0.05), times(SHEARS, 0.8)).lay(p.line(arc(0.655, -0.2, 0.108, 0.108, 0.5, 0.82), 0.014), PALE, 0.7); handle(p, -0.2, 0.78);
  put(p, [[0.71, -0.12], [0.735, 0.08], [0.845, 0.29], [0.67, 0.4], [0.44, 0.415], [0.22, 0.33], [0.43, 0.25], [0.56, 0.09], [0.6, -0.12]], SHEARS, { rim: 1, deep: 0.5 }); edge(p, curve([[0.835, 0.3], [0.67, 0.392], [0.44, 0.408], [0.24, 0.335]], 6), 0.036); seam(p, curve([[0.65, 0.12], [0.6, 0.24], [0.48, 0.31]], 5), INK, 0.022, 0.55);
  p.lay(p.dot(0.66, 0, 0.062), INK, 0.7); knob(p, 0.66, 0, 0.05, BRASS); p.lay(p.line([[0.632, 0.02], [0.688, -0.02]], 0.014), INK, 0.8);
}
function hammer(p) { // The plain one of the icon: a square face below, a wedge above.
  handle(p, -0.2, 0.74); put(p, [[0.56, -0.06], [0.55, -0.2], [0.6, -0.37], [0.64, -0.36], [0.655, -0.2], [0.74, -0.06]], IRON, { rim: 0.8 }); put(p, soft(0.55, -0.1, 0.75, 0.2, 0.025), IRON, { rim: 0.8, deep: 0.55 }); put(p, soft(0.525, 0.18, 0.775, 0.31, 0.03), SHEARS, { rim: 0.9 }); edge(p, [[0.55, 0.3], [0.75, 0.3]], 0.03); knob(p, 0.65, 0, 0.022, STEEL);
}
function snipperHammer(p) { // The handle rings and the thick rivet end of the same shears.
  const ring = closed(oval(0.67, 0.0, 0.1, 0.1, 20).map(([x, y]) => [x, y - 0.255])); p.lay(p.line(ring, 0.078), INK, 0.7).lay(p.line(ring, 0.055), times(SHEARS, 0.8)).lay(p.line(arc(0.67, -0.255, 0.108, 0.108, 0.5, 0.82), 0.014), PALE, 0.7); handle(p, -0.2, 0.74);
  put(p, soft(0.565, -0.17, 0.775, 0.26, 0.03), SHEARS, { rim: 0.95, deep: 0.6, skin: rough(5) }); put(p, soft(0.535, 0.215, 0.805, 0.335, 0.025), STEEL, { rim: 0.9 }); edge(p, [[0.55, 0.328], [0.79, 0.328]], 0.022); seam(p, [[0.59, 0.15], [0.76, 0.15]], INK, 0.024, 0.6);
  p.lay(p.dot(0.67, 0, 0.062), INK, 0.7); knob(p, 0.67, 0, 0.05, BRASS); p.lay(p.line([[0.642, 0.02], [0.698, -0.02]], 0.014), INK, 0.8);
}

// ---------------------------------------------------------------- Stray Hand
const leaf = s => curve([[0.02, s * 0.034], [0.14, s * 0.036], [0.22, s * 0.06], [0.42, s * 0.142], [0.62, s * 0.1], [0.88, s * 0.042], [1.15, 0]], 7), HOLE = curve([[0.3, 0], [0.42, -0.05], [0.56, 0], [0.42, 0.05]], 6, true);
function strayHand(p) { // Broad, bronze, longer than an arm. Pierced, as the hands of old clocks are; one side lit, the other dark.
  const ring = closed(oval(-0.19, 0, 0.09, 0.09, 24)); p.lay(p.line(ring, 0.082), INK, 0.75).lay(p.line(ring, 0.058), times(BRASS, 0.8)).lay(p.line(arc(-0.196, -0.006, 0.1, 0.1, 0.45, 0.85), 0.015), BRASS_LIT, 0.95);
  bar(p, [[-0.1, 0], [0.06, 0]], 0.056, times(DARK_WOOD, 1.1)); for (const x of [-0.07, -0.03, 0.01]) seam(p, [[x - 0.01, -0.028], [x + 0.01, 0.028]], LINEN, 0.016, 0.6);
  const up = leaf(-1), low = leaf(1); put(p, [...up, ...low.slice().reverse()], BRASS, { rim: 1, deep: 0, holes: [HOLE] }); p.lay(p.area([...low, [0.02, 0]], HOLE), times(BRASS_DARK, 0.62), 0.92);
  p.lay(p.line([[0.58, 0], [1.13, 0]], t => 0.014 * (1 - 0.6 * t)), BRASS_LIT, 0.95).lay(p.line([[0.1, 0], [0.29, 0]], 0.012), BRASS_LIT, 0.8).lay(p.line(closed(HOLE), 0.018), INK, 0.7).lay(p.line(HOLE.slice(8, 20), 0.01), BRASS_LIT, 0.6);
  put(p, curve([[0.07, -0.062], [0.115, -0.048], [0.115, 0.048], [0.07, 0.062], [0.045, 0]], 3, true), BRASS_DARK, { rim: 0.9 }); seam(p, [[0.7, -0.05], [0.73, -0.015]], INK, 0.016, 0.7); // A notch from long ago.
}
function strayOutline(p) { // One line round the whole hand, ring and all.
  const all = [...leaf(-1), ...leaf(1).slice().reverse(), ...arc(-0.19, 0, 0.125, 0.125, 0.05, 0.95, 26)], c = blend(PALE, CREAM, 0.5); p.lay(p.area(all), c, 0.1); p.lay(p.line(closed(all), 0.05), c, 0.18).lay(p.line(closed(all), 0.02), c, 0.95); p.lay(p.line(closed(HOLE), 0.013), c, 0.7).lay(p.line(closed(oval(-0.19, 0, 0.055, 0.055, 24)), 0.013), c, 0.7); }

// ---------------------------------------------------------------- Springbow
function springbow(p, h, k) { // The bow is the spring of a bed. With each click the string is a notch further back, and the spring pressed closer together.
  const nock = [0.33, 0.18, 0.06, -0.06][k], bend = [0.05, 0.11, 0.16, 0.21][k], tall = [0.47, 0.435, 0.4, 0.36][k], limb = u => [0.46 - bend * (0.35 + 0.65 * u * u) + bend * 0.35, u * tall];
  const many = 11, line = curve(Array.from({ length: many }, (_, n) => { const u = n / (many - 1) * 2 - 1, [x, y] = limb(u), end = Math.abs(u) > 0.95 ? 0.1 : 1; return [x + (n % 2 ? 0.066 : -0.066) * end, y]; }), 7), ends = [limb(-1), limb(1)];
  bar(p, curve([[0.1, 0.03], [0.04, 0.09], [-0.1, 0.105], [-0.19, 0.155]], 6), t => 0.034 - 0.01 * t, IRON, { rim: 0.8 }); // The long lever that lets go: a crossbow has no trigger.
  put(p, [...curve([[-0.27, 0.01], [-0.2, -0.045], [-0.08, -0.05], [0.1, -0.052], [0.53, -0.045]], 5), [0.545, 0], ...curve([[0.53, 0.04], [0.3, 0.035], [0.1, 0.055], [-0.04, 0.045], [-0.14, 0.055], [-0.2, 0.1], [-0.27, 0.12]], 5)], times(DARK_WOOD, 1.15), { rim: 1, skin: rough(1) }); seam(p, curve([[-0.2, 0.03], [0.05, 0.005], [0.36, -0.005]], 6), INK, 0.018, 0.55); for (const x of [-0.045, 0.0, 0.045]) bar(p, [[x - 0.01, -0.052], [x + 0.01, 0.05]], 0.034, times(LINEN, 0.62), { o: 0, rim: 0.3 });
  for (const [x, n] of [[0.18, 1], [0.13, 2], [0.08, 3]]) { p.lay(p.dot(x, -0.052, 0.024), INK); p.lay(p.dot(x, -0.054, 0.016), k >= n ? BRASS_LIT : times(BRASS_DARK, 0.6)); } // Three notches: a bright one for each click.
  for (const e of ends) p.lay(p.line([e, [nock, -0.055]], 0.03), INK, 0.6).lay(p.line([e, [nock, -0.055]], 0.016), times(LINEN, 1.15)); if (k) { bar(p, [[nock, -0.07], [0.5, -0.07]], 0.028, WOOD); put(p, [[0.49, -0.11], [0.6, -0.07], [0.49, -0.03]], STEEL, { rim: 1 }); }
  bar(p, line, 0.044, STEEL, { rim: 1 }); for (const [x, y] of ends) knob(p, x, y, 0.03, BRASS_DARK); put(p, soft(0.4, -0.055, 0.52, 0.055, 0.015), IRON, { rim: 0.8 }); knob(p, 0.46, 0, 0.022, BRASS); if (k) p.lay(p.dot(nock, -0.058, 0.022), INK).lay(p.dot(nock, -0.06, 0.014), LINEN);
}
const shaft = p => { bar(p, [[-0.25, 0], [0.18, 0]], 0.036, WOOD); for (const s of [-1, 1]) put(p, [[-0.27, s * 0.012], [-0.29, s * 0.075], [-0.19, s * 0.07], [-0.13, s * 0.012]], times(WAX, s < 0 ? 0.95 : 0.65), { rim: 0.5 }); };
const bolt = p => { shaft(p); put(p, [[0.15, -0.06], [0.28, 0], [0.15, 0.06], [0.18, 0]], STEEL, { rim: 1 }); };
function ropeBolt(p) { // As its icon: a straight bolt with an arrow's head, and its rope as one round coil that hangs from the shaft.
  const y = 0.125, r = 0.1, ring = closed(oval(-0.02, y, r, r, 26)); p.lay(p.line(ring, 0.076), INK, 0.8).lay(p.line(ring, 0.054), times(LINEN, 0.9)).lay(p.line(closed(oval(-0.02, y, r, r, 26)), 0.01), INK, 0.55).lay(p.line(arc(-0.02, y, r + 0.017, r + 0.017, 0.48, 0.82), 0.012), PALE, 0.75);
  shaft(p); put(p, [[0.13, -0.075], [0.33, 0], [0.13, 0.075], [0.17, 0]], STEEL, { rim: 1 }); bar(p, [[-0.028, -0.034], [-0.012, 0.05]], 0.046, LINEN, { rim: 0.6 });
}

// ---------------------------------------------------------------- Pocket Candle
function candle(p) { // A stub on a brass plate with a ring for one finger.
  p.lay(p.line(closed(oval(0, 0, 0.066, 0.075, 18)), 0.055), INK, 0.7).lay(p.line(closed(oval(0, 0, 0.066, 0.075, 18)), 0.034), BRASS).lay(p.line(arc(0, 0, 0.072, 0.08, 0.5, 0.8), 0.011), BRASS_LIT, 0.9);
  put(p, [[0.055, -0.035], [0.075, -0.045], [0.12, 0.005], [0.38, 0.005], [0.425, -0.045], [0.445, -0.035], [0.4, 0.05], [0.33, 0.075], [0.17, 0.075], [0.1, 0.05]], BRASS, { rim: 1, deep: 0.5 }); put(p, [[0.19, 0.07], [0.31, 0.07], [0.33, 0.1], [0.17, 0.1]], BRASS_DARK, { rim: 0.6 });
  put(p, curve([[0.15, 0.01], [0.145, -0.17], [0.19, -0.185], [0.25, -0.205], [0.325, -0.18], [0.33, 0.01], [0.24, 0.03]], 4, true), WAX, { deep: 0.5, rim: 0.8 }); for (const [x, l] of [[0.18, 0.1], [0.225, 0.05], [0.3, 0.13]]) p.lay(p.line([[x, -0.17], [x, -0.17 + l]], t => 0.032 + 0.012 * t), times(WAX, 1.25), 0.85); p.lay(p.line([[0.24, -0.19], [0.242, -0.26]], 0.022), INK);
}
/** One flame that stands on 0,0; lean and height change from frame to frame. */
const tongue = (k, tall, wide, q) => { const lean = [0.02, -0.03, 0.05][k] * tall * 3, h = tall * [1, 0.92, 1.06][k] * q, w = wide * [1, 1.08, 0.94][k] * q; return curve([[0, 0], [-w * 0.75, -h * 0.13], [-w * 0.86, -h * 0.34], [-w * 0.32 + lean * 0.4, -h * 0.68], [lean, -h], [w * 0.42 + lean * 0.4, -h * 0.6], [w * 0.9, -h * 0.31], [w * 0.7, -h * 0.12]], 6, true); };
const at0 = (pts, y) => pts.map(([u, v]) => [u, v + y]);
function candleFlame(p, h, k) { p.lay(p.area(at0(tongue(k, 0.345, 0.092, 0.9), -0.014)), blend(WARM, CREAM, 0.55), 0.97).lay(p.area(at0(tongue(k, 0.33, 0.085, 0.58), -0.022)), [1, 1, 0.95]); }
/** White, so that it takes any colour. */
function candleFlameEdge(p, h, k) { p.lay(p.halo(0, -0.15, 0.15), [1, 1, 1], 0.32); p.lay(p.area(tongue(k, 0.36, 0.104, 1.07)), [1, 1, 1], 0.95); }
/** The Big Spark is the small flame grown large: one slender body that leans and streams back. Its tongues all run the same way: one long one, and three shorter ones that come off its sides. k: its two frames.
 * a: how far along its axis, 0 in the hot middle, 1 at the longest tip. b: how far beside it, in Blocks, + is the front. */
const HOT = [0.27, 0.43], AXIS = [-0.6, -1.13], LONG = Math.hypot(...AXIS), along = ([a, b]) => [HOT[0] + AXIS[0] * a - AXIS[1] / LONG * b, HOT[1] + AXIS[1] * a + AXIS[0] / LONG * b];
const big = k => {
  const s = k ? 1 : -1, legs = [
    [[0, 0.225], [0.14, 0.24], [0.32, 0.2], [0.5, 0.2 + 0.02 * s], [0.68 + 0.04 * s, 0.25 + 0.03 * s]], [[0.68 + 0.04 * s, 0.25 + 0.03 * s], [0.54, 0.15], [0.42, 0.105]],
    [[0.42, 0.105], [0.58, 0.085 + 0.02 * s], [0.78, 0.07 + 0.03 * s], [0.96, 0.02 - 0.05 * s]], [[0.96, 0.02 - 0.05 * s], [0.78, -0.02 + 0.02 * s], [0.6, -0.06], [0.47, -0.075]],
    [[0.47, -0.075], [0.62, -0.12], [0.79 - 0.05 * s, -0.17 + 0.03 * s]], [[0.79 - 0.05 * s, -0.17 + 0.03 * s], [0.58, -0.205], [0.4, -0.2], [0.27, -0.175]],
    [[0.27, -0.175], [0.37, -0.24], [0.5 + 0.04 * s, -0.33 - 0.02 * s]], [[0.5 + 0.04 * s, -0.33 - 0.02 * s], [0.3, -0.31], [0.12, -0.27], [0, -0.225]], Array.from({ length: 9 }, (_, n) => [-Math.sin(n / 8 * Math.PI) * 0.225 / LONG, -Math.cos(n / 8 * Math.PI) * 0.225])];
  return legs.flatMap((l, n) => curve(l, 8).slice(n ? 1 : 0)).map(along);
};
function candleBig(p, h, k) { p.lay(p.area(big(k)), (x, y) => blend([1, 1, 0.97], times(WARM, 0.92), smooth(0.08, 0.95, Math.hypot(x - HOT[0], y - HOT[1]))), 0.97); } // One soft change from white to pale gold, no steps.
function candleBigEdge(p, h, k) { p.lay(p.halo(0.12, 0.2, 0.54), [1, 1, 1], 0.4); const l = big(k); p.lay(p.area(l), [1, 1, 1], 0.95).lay(p.line(closed(l), 0.062), [1, 1, 1], 0.95); }

// ---------------------------------------------------------------- Street Lamp
function lampPost(p) { // Lying: its foot at the left, its bent end at the right, over the front. The black iron of the street's own lamps.
  const c = BLACK, line = curve([[-0.42, 0], [0.4, -0.012], [1.2, -0.02], [1.8, 0.0], [2.15, 0.07], [2.31, 0.2], [2.3, 0.335], [2.21, 0.385]], 8), w = t => mix(0.095, 0.05, clamp(t * 1.15));
  p.lay(p.line(line, t => w(t) + 0.03), INK, 0.8).lay(p.line(line, w), times(c, 0.75)).lay(p.line(line.map(([x, y]) => [x, y - 0.014]), t => w(t) * 0.55), times(c, 1.55)).lay(p.line(line.map(([x, y]) => [x, y - 0.026]), t => 0.013), PALE, 0.65);
  bar(p, curve([[1.72, 0.0], [1.86, 0.17], [2.06, 0.16], [2.13, 0.06]], 7), 0.034, c); knob(p, 1.95, 0.105, 0.026, IRON); // A curl of iron under the bend: here it was hit once.
  put(p, [[-0.58, -0.15], [-0.52, -0.155], [-0.47, -0.1], [-0.36, -0.075], [-0.2, -0.062], [-0.2, 0.062], [-0.36, 0.075], [-0.47, 0.1], [-0.52, 0.155], [-0.58, 0.15]], times(c, 1.25), { rim: 0.9, skin: rough(2) }); for (const x of [-0.47, -0.36]) seam(p, [[x, -0.09], [x, 0.09]], INK, 0.026, 0.8);
  for (const x of [0.42, 1.25]) { put(p, soft(x - 0.03, -0.075, x + 0.03, 0.06, 0.012), times(c, 1.4), { rim: 0.9 }); } for (const x of [-0.09, -0.04, 0.01, 0.06, 0.11]) bar(p, [[x - 0.012, -0.056], [x + 0.012, 0.05]], 0.034, times(LINEN, 0.62), { o: 0, rim: 0.35 }); // Bound with cloth where it is held.
  p.lay(p.line(closed(oval(2.19, 0.395, 0.026, 0.026, 12)), 0.018), times(c, 1.5)); p.lay(p.area([[-0.6, -0.17], [-0.56, -0.16], [-0.55, -0.05], [-0.57, 0.05], [-0.545, 0.16], [-0.6, 0.17]]), times(UMBER, 0.9), 0.8); // Ground still hangs on its foot.
}
const PANE = [[-0.135, 0.2], [0.135, 0.2], [0.09, 0.47], [-0.09, 0.47]];
function lampHead(p) {
  const c = BLACK; p.lay(p.line(closed(oval(0, 0, 0.03, 0.03, 12)), 0.022), times(c, 1.5)); bar(p, [[0, 0.03], [0, 0.1]], 0.03, c); p.lay(p.area(PANE), times(light('#ffe0a4'), 0.16), 0.9);
  put(p, [[-0.185, 0.205], [-0.075, 0.11], [0.075, 0.11], [0.185, 0.205]], times(c, 1.3), { rim: 1 }); for (const s of [-1, 1]) bar(p, [[s * 0.135, 0.2], [s * 0.09, 0.47]], 0.026, c, { o: 0 }); put(p, [[-0.11, 0.46], [0.11, 0.46], [0.06, 0.53], [0, 0.565], [-0.06, 0.53]], times(c, 1.3), { rim: 0.8 }); seam(p, [[0.03, 0.22], [0.07, 0.3], [0.04, 0.36]], PALE, 0.012, 0.8); // One cracked pane.
}
function lampLight(p) { p.lay(p.halo(0, 0.33, 0.24), light('#ffe2a8'), 0.42); p.lay(p.area(PANE.map(([x, y]) => [x * 0.86, 0.335 + (y - 0.335) * 0.9])), light('#ffe0a4'), 0.95); flame(p, 0, 0.45, 0.72, CREAM, light('#fff0cc')); }

// ---------------------------------------------------------------- Nine Skips and Low Note
function stone(p, h, k) { const f = put(p, curve(Array.from({ length: 9 }, (_, n) => { const a = n / 9 * TAU; return [Math.cos(a) * 0.225 * (0.95 + 0.08 * hash(n, 9, 764)), Math.sin(a) * 0.145 * (0.94 + 0.1 * hash(n, 8, 764))]; }), 6, true), light('#59626a'), { rim: 0.9, deep: 0.5, skin: rough(1) }); for (let n = 0; n < k; n++) { const q = [0.8, 0.52, 0.24][n]; p.lay(p.line(closed(oval(0, 0, 0.215 * q, 0.135 * q, 26)), 0.026), blend(LINEN, PALE, 0.6), 0.95, f); } }
function fork(p) {
  const c = light('#46525a'), u = [[1.0, -0.115], [0.42, -0.115], [0.3, -0.1], [0.235, 0], [0.3, 0.1], [0.42, 0.115], [1.0, 0.115]]; bar(p, [[-0.14, 0], [0.25, 0]], 0.062, c, { rim: 0.9 }); bar(p, curve(u, 6), 0.076, c, { rim: 1 }); for (const s of [-1, 1]) { p.lay(p.line([[1.0, s * 0.115 - 0.036], [1.0, s * 0.115 + 0.036]], 0.02), PALE, 0.7); }
  knob(p, -0.18, 0, 0.055, STEEL); put(p, soft(0.12, -0.05, 0.18, 0.05, 0.012), BRASS_DARK, { rim: 0.9 }); for (const x of [-0.06, -0.015, 0.03, 0.075]) bar(p, [[x - 0.01, -0.036], [x + 0.01, 0.036]], 0.03, times(LINEN, 0.6), { o: 0, rim: 0.3 }); seam(p, [[0.55, -0.12], [0.86, -0.12]], INK, 0.014, 0.5);
}
function dust(p, h, k) { // Grit thrown up by a blow from below. Never a cloud: the ground jumps, nothing burns.
  const c = blend(SLATE, UMBER_PALE, 0.35); put(p, curve([[-0.22, -0.005], [-0.1, -[0.07, 0.05, 0.025][k]], [0.03, -[0.05, 0.035, 0.02][k]], [0.12, -[0.075, 0.045, 0.02][k]], [0.22, -0.005]], 5), times(c, 0.8), { o: 0, rim: 0.7 });
  for (let n = 0; n < 9; n++) { const x = (h(n) - 0.5) * (0.26 + 0.09 * k), y = -(0.06 + h(n + 20) * [0.16, 0.32, 0.2][k]), r = (0.014 + 0.02 * h(n + 40)) * [1.1, 1, 0.75][k]; p.lay(p.area(turned([[x - r, y - r * 0.5], [x + r * 0.4, y - r], [x + r, y + r * 0.3], [x - r * 0.3, y + r]], h(n + 60) * 6, x, y)), times(c, n % 3 ? 1.1 : 1.7)); if (k < 2) p.lay(p.line([[x, y + r * 1.6], [x * 0.95, y + r * 1.6 + 0.05]], 0.01), c, 0.4); }
}

// ---------------------------------------------------------------- Flock: the baton, the Grumpy Box, the Walking Kettle
function baton(p) { put(p, [[0.0, -0.022], [0.7, -0.01], [0.74, 0], [0.7, 0.01], [0.0, 0.022]], times(LINEN, 1.1), { rim: 0.8, deep: 0.5 }); put(p, curve([[-0.12, 0], [-0.08, -0.046], [0, -0.052], [0.1, -0.026], [0.1, 0.026], [0, 0.052], [-0.08, 0.046]], 5, true), times(WOOD, 0.95), { rim: 0.9 }); p.lay(p.line([[0.105, -0.03], [0.105, 0.03]], 0.026), BRASS); knob(p, 0.74, 0, 0.026, BRASS); }
const PAINT = blend(light('#5f7a68'), SLATE, 0.3), CREAMY = light('#a89d80'), GLOVE = light('#75604a');
function grumpyBox(p, h, k) { // Tired and stern: heavy level lids, a flat mouth. 0: it waits, 1: open, 2: it sulks.
  const top = -0.87, wood = PAINT;
  if (k === 1) { const lid = [[-0.5, -1.4], [0.44, -1.455], [0.46, -1.375], [-0.49, -1.315]]; bar(p, [[-0.42, -1.34], [-0.44, top]], 0.035, IRON); bar(p, [[0.36, -1.4], [0.43, top]], 0.035, IRON); put(p, lid, times(wood, 1.2), { rim: 0.9 }); p.lay(p.area([[-0.44, top - 0.05], [0.44, top - 0.05], [0.45, top + 0.05], [-0.45, top + 0.05]]), INK); }
  const f = put(p, soft(-0.455, top, 0.455, -0.045, 0.03), wood, { rim: 0.8, skin: rough(1) }); for (const y of [-0.62, -0.34]) seam(p, [[-0.44, y], [0.44, y + 0.008]], INK, 0.018, 0.45); for (const s of [-1, 1]) { p.lay(p.area(box(s > 0 ? 0.335 : -0.415, top + 0.03, s > 0 ? 0.415 : -0.335, -0.07)), CREAMY, 0.65, f); for (const y of [-0.76, -0.16]) p.lay(p.dot(s * 0.375, y, 0.016), INK, 0.8); put(p, box(s * 0.36 - 0.07, -0.06, s * 0.36 + 0.07, 0), times(DARK_WOOD, 1.1), { rim: 0.6 }); }
  p.lay(p.area([[0.19, -0.11], [0.31, -0.24], [0.33, -0.08]]), times(WOOD, 0.95), 0.85, f).lay(p.area([[-0.32, -0.8], [-0.2, -0.82], [-0.26, -0.74]]), times(WOOD, 0.95), 0.85, f); // Paint has come off.
  for (const s of [-1, 1]) { const x = s * 0.165, y = -0.6; p.lay(p.area(oval(x, y, 0.115, 0.1, 22)), times(wood, 0.55), 1, f); if (k < 2) { const deep = 0.075; p.lay(p.area(arc(x, y - 0.02, 0.098, deep, 0, 0.5, 14)), times(CREAMY, 1.25)).lay(p.dot(x + 0.01, y + 0.015, 0.03), INK); } p.lay(p.line([[x - 0.12, y - (k === 1 ? 0.028 : 0.015)], [x + 0.12, y - (k === 1 ? 0.028 : 0.015)]], 0.055), times(wood, 1.25)).lay(p.line([[x - 0.115, y + (k === 1 ? -0.002 : 0.012)], [x + 0.115, y + (k === 1 ? -0.002 : 0.012)]], 0.024), INK); seam(p, curve([[x - 0.07, y + 0.12], [x, y + 0.14], [x + 0.07, y + 0.11]], 4), INK, 0.022, 0.6); }
  put(p, [[-0.03, -0.55], [0.03, -0.55], [0.055, -0.41], [0, -0.385], [-0.055, -0.41]], times(wood, 1.2), { rim: 0.8 }); if (k === 1) { p.lay(p.area(curve([[-0.17, -0.25], [0, -0.275], [0.17, -0.25], [0.15, -0.195], [0, -0.18], [-0.15, -0.195]], 5, true)), INK); p.lay(p.line([[-0.1, -0.155], [0.1, -0.155]], 0.012), PALE, 0.3); } else p.lay(p.line(k ? curve([[-0.17, -0.215], [0, -0.255], [0.17, -0.215]], 6) : [[-0.17, -0.245], [0.17, -0.245]], 0.045), INK).lay(p.line(k ? [[-0.1, -0.2], [0.1, -0.2]] : [[-0.12, -0.21], [0.12, -0.21]], 0.012), PALE, 0.35);
  if (k !== 1) { put(p, soft(-0.5, -0.99, 0.5, top + 0.01, 0.02), times(wood, 1.3), { rim: 1 }); p.lay(p.line([[-0.46, top - 0.03], [0.46, top - 0.03]], 0.012), INK, 0.5); put(p, soft(-0.06, -0.92, 0.06, -0.8, 0.015), BRASS_DARK, { rim: 0.9 }); }
}
function crank(p) { bar(p, [[0, 0], [0.085, -0.06]], 0.036, STEEL); knob(p, 0, 0, 0.034, BRASS_DARK); put(p, turned(soft(0.05, -0.105, 0.13, -0.025, 0.02), 0.4, 0.09, -0.065), WOOD, { rim: 0.9 }); }
function fist(p) { // A boxing glove of patched leather.
  put(p, curve([[0.06, -0.16], [0.18, -0.22], [0.36, -0.21], [0.46, -0.08], [0.45, 0.1], [0.35, 0.2], [0.18, 0.21], [0.05, 0.15]], 6, true), GLOVE, { rim: 1, deep: 0.55, skin: rough(4) }); put(p, curve([[0.09, -0.12], [0.14, -0.235], [0.27, -0.25], [0.32, -0.17], [0.25, -0.1], [0.16, -0.06]], 5, true), times(GLOVE, 1.2), { rim: 0.9 }); seam(p, curve([[0.13, -0.05], [0.24, -0.08], [0.32, -0.15]], 5), INK, 0.026, 0.75);
  put(p, [[0.28, 0.02], [0.41, 0.0], [0.42, 0.12], [0.3, 0.14]], times(CREAMY, 0.6), { rim: 0.4 }); for (const l of [[[0.28, 0.04], [0.41, 0.02]], [[0.3, 0.125], [0.415, 0.105]]]) stitches(p, l, 4, LINEN); put(p, soft(-0.05, -0.13, 0.08, 0.13, 0.015), times(CREAMY, 0.8), { rim: 0.8 }); for (const y of [-0.05, 0.03]) seam(p, [[-0.04, y], [0.07, y]], INK, 0.016, 0.6);
}
function spring(p) { const w = x => 0.115 * Math.cos((x + 0.15) / 0.3 * TAU * 1.5), pts = Array.from({ length: 40 }, (_, k) => { const x = -0.16 + k / 39 * 0.32; return [x, w(x)]; }), back = pts.filter(([x]) => Math.sin((x + 0.15) / 0.3 * TAU * 1.5) < 0); bar(p, pts, 0.04, STEEL, { rim: 0.9 }); void back; }
const EYES_AT = [[0.1, 0.025], [0.205, 0.022]];
function kettle(p, h, k) { // Small, dented, black. The spout is its nose, the lid its pride. Drawn a little lower than the middle: the lid needs room.
  const c = light('#39434a'), y = 0.16; bar(p, curve([[-0.2, y - 0.16], [-0.27, y - 0.44], [0.02, y - 0.56 - 0.03 * k], [0.21, y - 0.4], [0.19, y - 0.16]], 7), 0.045, WOOD); const nose = k ? [0.405, y - 0.3] : [0.41, y - 0.18]; bar(p, curve([[0.21, y + 0.1], [0.35, y + (k ? -0.02 : 0.03)], nose], 6), t => 0.13 - 0.07 * t, c, { rim: 1 }); p.lay(p.line([[nose[0] - 0.035, nose[1] - 0.022], [nose[0] + 0.035, nose[1]]], 0.03), INK); // Proud, it holds its nose higher.
 
  const f = put(p, curve([[-0.2, y - 0.15], [0.18, y - 0.15], [0.31, y + 0.05], [0.26, y + 0.22], [0, y + 0.28], [-0.27, y + 0.22], [-0.335, y + 0.04]], 6, true), c, { rim: 1, deep: 0.6, skin: rough(2) }); p.lay(p.area(curve([[-0.24, y + 0.03], [-0.14, y - 0.02], [-0.11, y + 0.1], [-0.2, y + 0.15]], 5, true)), INK, 0.45, f); seam(p, curve([[-0.23, y + 0.04], [-0.15, y + 0.0], [-0.115, y + 0.07]], 5), PALE, 0.014, 0.5); // The dent.
  const up = k ? 0.13 : 0, tip = k ? -0.16 : 0, lid = pts => turned(pts, tip, 0.12, y - 0.16).map(([u, v]) => [u, v - up * 0.75]); if (k) p.lay(p.area(oval(-0.01, y - 0.155, 0.17, 0.035)), INK); put(p, lid(curve([[-0.19, y - 0.15], [-0.11, y - 0.235], [0.09, y - 0.235], [0.17, y - 0.15]], 5)), times(c, 1.35), { rim: 1 }); knob(p, ...lid([[-0.01, y - 0.265]])[0], 0.04, BRASS_DARK);
  for (const [x, r] of EYES_AT) p.lay(p.dot(x, y + 0.0, r + 0.014), INK, 0.8).lay(p.dot(x, y + 0.0, r), light('#f4e2b4')); // Two small pale dots beside its nose, as on its icon. No mouth.
  if (k) { const puff = (x, v, r, a) => p.lay(p.area(curve(Array.from({ length: 8 }, (_, n) => { const q = n / 8 * TAU; return [x + Math.cos(q) * r * (0.85 + 0.3 * hash(n, r * 99, 771)), v + Math.sin(q) * r * (0.85 + 0.3 * hash(n, r * 77, 772))]; }), 4, true)), blend(LINEN, PALE, 0.5), a); puff(0.43, y - 0.41, 0.045, 0.75); puff(0.4, y - 0.51, 0.055, 0.55); puff(0.35, y - 0.6, 0.05, 0.35); }
}
function kettleEyes(p) { for (const [x, r] of EYES_AT) p.lay(p.dot(x, 0.16, r), light('#fdf6e6')); } // The same two dots, shining by themselves. Hard edges, no slit, no glow: yellow with a slit is a Mob.
function kettleLeg(p) { bar(p, [[0, 0], [-0.045, 0.14], [0.0, 0.3]], t => 0.024 - 0.006 * t, STEEL); p.lay(p.dot(-0.045, 0.14, 0.017), IRON); put(p, curve([[-0.025, 0.296], [0.015, 0.29], [0.05, 0.31], [0.12, 0.328], [0.04, 0.338], [-0.025, 0.336]], 3, true), times(IRON, 1.05), { rim: 0.7 }); } // As thin as the Thief's, with a small pointed foot.

// ---------------------------------------------------------------- Doorknocker
function knocker(p) { // A small stern old face, worn on the fist by two straps. The ring hangs from its mouth.
  const m = times(blend(BRASS, BRASS_DARK, 0.5), 1), o = to(0.13, 0); for (const y of [-0.07, 0.07]) bar(p, [[-0.07, y * 0.8], [0.06, y]], 0.05, times(DARK_WOOD, 1.1)); put(p, o(curve([[0, -0.27], [0.1, -0.245], [0.15, -0.13], [0.14, 0.02], [0.09, 0.14], [0, 0.235], [-0.09, 0.14], [-0.14, 0.02], [-0.15, -0.13], [-0.1, -0.245]], 6, true)), m, { rim: 1, deep: 0.5 });
  for (const s of [-1, 1]) { put(p, o([[s * 0.02, -0.125], [s * 0.13, -0.155], [s * 0.135, -0.115], [s * 0.03, -0.09]]), times(BRASS, 1.1), { rim: 0.9 }); p.lay(p.line(o([[s * 0.036, -0.07], [s * 0.105, -0.073]]), 0.026), INK, 0.95); for (const [x, y] of [[0.035, 0.15], [0.075, 0.09]]) seam(p, o([[s * x * 0.8, 0.055], [s * x, y]]), INK, 0.024, 0.65); }
  put(p, o([[-0.016, -0.12], [0.016, -0.12], [0.034, -0.01], [0, 0.008], [-0.034, -0.01]]), times(BRASS, 1.1), { rim: 0.9 }); p.lay(p.line(o([[-0.06, 0.042], [0.06, 0.042]]), 0.03), INK); for (const x of [-0.05, 0, 0.05]) seam(p, o([[x, -0.235], [x * 1.1, -0.18]]), INK, 0.018, 0.6);
}
function knockerRing(p) { const r = arc(0, 0.2, 0.165, 0.19, -0.2, 0.7, 26); bar(p, r, t => 0.052 + 0.03 * Math.sin(Math.PI * t), BRASS, { rim: 1 }); knob(p, 0, 0.395, 0.05, BRASS_DARK); knob(p, 0, 0.012, 0.026, BRASS_DARK); }
function lightDoor(p) { // It stands ajar: a finger's width of light, and the edge of the little door beside it.
  const c = light('#fff8e2'); p.lay(p.halo(0, 0, 0.25), c, 0.4); for (let k = -3; k < 4; k++) p.lay(p.halo(0, k * 0.105, 0.14), c, 0.3); const top = curve([[-0.035, -0.36], [0, -0.41], [0.04, -0.43]], 4); p.lay(p.area([[-0.035, 0.42], ...top, [0.04, 0.42]]), c);
  p.lay(p.area([[0.04, -0.43], [0.17, -0.37], [0.17, 0.48], [0.04, 0.42]]), times(DARK_WOOD, 0.85), 0.97); for (const [t, b] of [[-0.31, -0.03], [0.06, 0.36]]) p.lay(p.line([[0.075, t], [0.14, t + 0.03], [0.14, b + 0.03], [0.075, b], [0.075, t]], 0.013), INK, 0.8); p.lay(p.line([[0.045, -0.42], [0.045, 0.415]], 0.014), c, 0.9).lay(p.line([[0.04, -0.43], [0.17, -0.37], [0.17, 0.48]], 0.012), c, 0.5); knob(p, 0.07, 0.02, 0.018, BRASS); p.lay(p.line([[-0.05, 0.43], [-0.05, -0.35], [-0.005, -0.425], [0.04, -0.45]], 0.014), c, 0.55);
}

// ---------------------------------------------------------------- How each is carried
/** carry, run: which way it points, as `weapon` in lantern-motion.js: 0 down, 90 ahead, 180 up. The blow itself is that of the figures' moves. null: it stays upright. parts: what else belongs to it, where, from the hand. */
export const HOLDS = {
  'hand-scrap-pick': { carry: 120, run: 120 }, 'hand-bell-pick': { carry: 120, run: 120 }, 'hand-axe': { carry: 150, run: 150 }, 'hand-snipper-axe': { carry: 150, run: 150 }, 'hand-snipper-hammer': { carry: 150, run: 150 }, 'hand-hammer': { carry: 150, run: 150 },
  'hand-stray-hand': { carry: 128, run: -112 }, 'hand-springbow': { carry: 104, run: 104 }, 'hand-pocket-candle': { carry: null, parts: [['candle-flame-edge', 0.24, -0.25], ['candle-flame', 0.24, -0.25]] },
  'hand-street-lamp': { carry: 226, run: 250, parts: [['hand-street-lamp-head', 2.19, 0.42, 'hangs'], ['hand-street-lamp-light', 2.19, 0.42, 'hangs']] }, 'nine-skips-stone': { carry: 90 }, 'hand-low-note': { carry: 140, run: -112 }, 'hand-baton': { carry: 115, run: 115 },
  'hand-doorknocker': { carry: null, parts: [['hand-doorknocker-ring', 0.13, 0.05, 'hangs']] }
};

// ---------------------------------------------------------------- To the sheet
const TONE = 0.85, HANGS = { 'hand-street-lamp-head': 0.06, 'hand-street-lamp-light': 0.06, 'hand-doorknocker-ring': 0.07, 'kettle-leg': 0.05 };
const draw = {
  'hand-scrap-pick': scrapPick, 'hand-bell-pick': bellPick, 'hand-axe': axe, 'hand-snipper-axe': snipperAxe, 'hand-snipper-hammer': snipperHammer, 'hand-hammer': hammer, 'hand-stray-hand': strayHand, 'stray-hand-outline': strayOutline, 'hand-springbow': springbow, bolt, 'bolt-rope': ropeBolt,
  'hand-pocket-candle': candle, 'candle-flame': candleFlame, 'candle-flame-edge': candleFlameEdge, 'candle-big': candleBig, 'candle-big-edge': candleBigEdge, 'hand-street-lamp': lampPost, 'hand-street-lamp-head': lampHead, 'hand-street-lamp-light': lampLight,
  'nine-skips-stone': stone, 'hand-low-note': fork, 'low-note-dust': dust, 'hand-baton': baton, 'grumpy-box-stand': grumpyBox, 'grumpy-box-crank': crank, 'grumpy-box-fist': fist, 'grumpy-box-spring': spring, 'hand-doorknocker': knocker, 'hand-doorknocker-ring': knockerRing, 'door-of-light': lightDoor, kettle, 'kettle-leg': kettleLeg, 'kettle-eyes': kettleEyes
};
const ORIGIN = { hand: q => q.grip, foot: q => [q.w / 2, q.h], middle: q => [q.w / 2, q.h / 2], top: q => [q.w / 2, HANGS[q.name]], wrist: q => [0.08, q.h / 2] };
const all = hand.flatMap((q, n) => Array.from({ length: q.frames }, (_, k) => {
  const [x, y] = ORIGIN[q.at](q), canvas = new Canvas(Math.round(q.w * q.per / 4) * 4, Math.round(q.h * q.per / 4) * 4, q.per, { x, y }); draw[q.name](canvas, v => hash(n * 20 + k, v, 774), k); if (!q.own) { canvas.rgb.forEach((v, i, all) => { all[i] = v * TONE; }); contour(canvas); }
  for (const [u, v] of [[0, 1], [1, 0]]) for (const end of [0, 1]) { const long = u ? canvas.wide : canvas.high; let cut = 0; for (let i = 0; i < long; i++) { const px = u ? i : end * (canvas.wide - 1), py = v ? i : end * (canvas.high - 1); if (canvas.a[py * canvas.wide + px] > 0.3) cut++; } if (cut && !(q.at === 'foot' && u && end)) console.log(`${q.name} ${k + 1}: cut off at its ${u ? end ? 'lower' : 'upper' : end ? 'right' : 'left'} side, ${cut} pixels`); }
  return { name: q.frames > 1 ? `${q.name}-${k + 1}` : q.name, canvas, lift: q.own ? 1 : 2, hinge: [Math.round(x * q.per * 100) / 100, Math.round(y * q.per * 100) / 100] };
}));
writeFileSync(join(here, 'hand.json'), JSON.stringify(sheet(join(here, 'hand'), 'hand', 160, all, { wide: 1024 })) + '\n'); writeFileSync(join(here, 'holds.json'), JSON.stringify(HOLDS, null, 1) + '\n'); say(`${all.length} pictures`);
