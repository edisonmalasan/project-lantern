// Group (d), the second three Mobs of step 1, for #52: Silt Diver, Moth Lamp, Button Thief. mobs.mjs paints them, together with the first three.
import { blend, clamp, curve, light, mix, noise, smooth } from '../brush.mjs';
import { C, PALE, UMBER } from '../cave.mjs';
import { BRASS, BRASS_DARK } from './ground.mjs';
import { CANVAS, DARK_WOOD, INK, IRON, LINEN, SLATE, TAU, WOOD, arc, bar, grain, knob, oval, put, rough, seam, stitches, times } from './things.mjs';

const closed = l => [...l, l[0]], DIVE = blend(BRASS_DARK, UMBER, 0.45), COAT = times(blend(CANVAS, UMBER, 0.45), 0.8), SHADE = times(blend(LINEN, UMBER, 0.5), 0.8), SACK = times(blend(LINEN, UMBER, 0.55), 0.72), FELT = light('#6a5f57'), PAPER = blend(LINEN, C.fog, 0.35), CLOTH = (s, k = 46) => (x, y) => (1 + 0.1 * noise(x * 5 + s, y * 5, 780)) * (1 + 0.07 * Math.sin(x * k + y * 9) * Math.sin(y * k - x * 9));
/** t: what mobs.mjs shares: eye, rim, pale, minutes, DANGER, part, at. */
export function second({ eye, rim, pale, minutes, DANGER, part, at }) {
  // ---------------------------------------------------------------- Silt Diver: a round old helmet that swims in silt with two spades for hands
  function helmet(p) {
    bar(p, curve([[-0.3, -0.3], [-0.46, -0.38], [-0.53, -0.26], [-0.5, -0.12]], 6), 0.075, times(FELT, 0.75)); for (const t of [[-0.42, -0.36], [-0.51, -0.27]]) seam(p, [[t[0] - 0.03, t[1] + 0.03], [t[0] + 0.03, t[1] - 0.03]], INK, 0.024, 0.7); // A torn end of its air hose.
    put(p, curve([[-0.36, 0.3], [0.36, 0.3], [0.5, 0.46], [0.45, 0.54], [0.2, 0.52], [0, 0.555], [-0.22, 0.52], [-0.46, 0.54], [-0.5, 0.45]], 4, true), times(DIVE, 0.85), { skin: rough(21), deep: 0.55 }); for (const x of [-0.37, -0.19, 0, 0.19, 0.37]) knob(p, x, 0.445 + 0.05 * Math.abs(x), 0.026, BRASS_DARK); // Its collar.
    const ball = oval(0, -0.06, 0.45, 0.43, 34), face = put(p, ball, DIVE, { skin: rough(22), rim: 0.75, deep: 0.55 });
    p.lay(p.line(curve([[-0.34, 0.24], [0, 0.31], [0.34, 0.24]], 7), 0.06), INK, 0.4, face); for (const x of [-0.28, -0.1, 0.1, 0.27]) p.lay(p.dot(x, 0.27 - 0.35 * x * x, 0.015), BRASS, 0.7);
    seam(p, curve([[-0.13, -0.48], [-0.22, -0.2], [-0.16, 0.22]], 7), INK, 0.03, 0.6); for (let k = 0; k < 6; k++) { const y = -0.38 + k * 0.1; p.lay(p.dot(-0.235 + 0.4 * (y + 0.1) ** 2, y, 0.012), BRASS, 0.55, face); } // Two halves, riveted.
    put(p, oval(-0.36, -0.07, 0.055, 0.115), times(IRON, 0.7), { rim: 0.4 }); p.lay(p.line(closed(oval(-0.36, -0.07, 0.055, 0.115)), 0.025), BRASS_DARK).lay(p.line([[-0.36, -0.18], [-0.36, 0.04]], 0.016), BRASS_DARK); // The small window at its side.
    put(p, [[-0.07, -0.55], [0.09, -0.55], [0.12, -0.465], [-0.1, -0.465]], BRASS_DARK, { rim: 0.6 }); bar(p, [[-0.1, -0.565], [0.12, -0.565]], 0.035, IRON); // The valve on top.
    p.lay(p.area(curve([[0.22, 0.25], [0.35, 0.05], [0.42, 0.08], [0.33, 0.24]], 5, true)), times(UMBER, 0.7), 0.4, face); seam(p, curve([[-0.02, -0.42], [0.09, -0.36], [0.07, -0.31]], 4), INK, 0.028, 0.7); p.lay(p.line(curve([[0.0, -0.405], [0.09, -0.34]], 4), 0.012), PALE, 0.4, face); // Silt that stuck, and a dent.
  }
  function spade(p) { // It hangs from the wrist, its edge down.
    bar(p, curve([[-0.01, 0], [0.02, 0.12], [0, 0.26]], 5), 0.13, times(FELT, 0.8)); for (const y of [0.05, 0.12, 0.19]) seam(p, curve([[-0.06, y], [0, y + 0.02], [0.07, y - 0.005]], 4), INK, 0.026, 0.65); bar(p, [[-0.08, 0.235], [0.08, 0.235]], 0.055, BRASS_DARK);
    const f = put(p, [[-0.19, 0.345], [-0.195, 0.5], ...curve([[-0.18, 0.58], [-0.11, 0.68], [0, 0.74]], 5), ...curve([[0, 0.74], [0.11, 0.68], [0.18, 0.58]], 5).slice(1), [0.195, 0.5], [0.19, 0.345], [0.06, 0.325], [0.045, 0.27], [-0.045, 0.27], [-0.06, 0.325]], times(SLATE, 0.85), { skin: rough(24), rim: 0.8, deep: 0.55 });
    p.lay(p.line([[0, 0.29], [0, 0.6]], t => 0.075 * (1 - 0.7 * t)), INK, 0.45, f).lay(p.line([[-0.016, 0.3], [-0.012, 0.49]], 0.014), PALE, 0.4, f); for (const s of [-1, 1]) seam(p, curve([[s * 0.07, 0.42], [s * 0.095, 0.53], [s * 0.06, 0.62]], 5), INK, 0.026, 0.5); p.lay(p.area(curve([[-0.13, 0.66], [-0.05, 0.6], [0.03, 0.67], [0.12, 0.62], [0.14, 0.75], [-0.1, 0.76]], 4, true)), times(UMBER, 0.6), 0.5, f);
  }
  function diverEye(p, h, k) { // Its front window: a ring with four bolts, and behind it the eye.
    p.lay(p.dot(0, 0, 0.225), INK).lay(p.dot(0, 0, 0.212), times(BRASS_DARK, 0.62)).lay(p.line(arc(0, 0, 0.2, 0.2, 0.5, 0.82), 0.016), PALE, 0.4); for (let q = 0; q < 4; q++) { const a = (q + 0.5) / 4 * TAU; p.lay(p.dot(Math.cos(a) * 0.186, Math.sin(a) * 0.186, 0.022), INK, 0.8).lay(p.dot(Math.cos(a) * 0.186 - 0.004, Math.sin(a) * 0.186 - 0.004, 0.014), SLATE); }
    eye(p, 0, 0, 0.152, ['usual', 'narrow', 'half'][k]);
  }
  function bubbles(p, h, k) { // They break through the silt. The mound says that something swims there.
    const c = times(blend(C.fog, SLATE, 0.55), 0.8); put(p, curve([[-0.29, -0.01], [-0.16, -0.05 - 0.02 * k], [0.02, -0.035], [0.15, -0.075 + 0.015 * k], [0.29, -0.01], [0, 0]], 5, true), times(blend(SLATE, UMBER, 0.5), 0.6), { rim: 0.7, o: 0.01 });
    for (const [x, y, r] of [[[-0.12, -0.1, 0.05], [0.06, -0.13, 0.075], [0.18, -0.09, 0.035]], [[-0.15, -0.12, 0.07], [0.02, -0.19, 0.04], [0.13, -0.12, 0.06]], [[-0.07, -0.12, 0.085], [0.11, -0.22, 0.05], [-0.18, -0.25, 0.028]]][k]) { p.lay(p.dot(x, y, r + 0.008), INK, 0.8).lay(p.dot(x, y, r), times(c, 0.42)).lay(p.line(arc(x, y, r * 0.86, r * 0.86, 0.45, 0.85), 0.014), PALE, 0.7).lay(p.line(arc(x, y, r * 0.78, r * 0.78, 0.02, 0.24), 0.012), c, 0.7).lay(p.dot(x - r * 0.36, y - r * 0.4, r * 0.17), PALE, 0.9); }
  }
  function diverDanger(p) { // Out of the ground: four long bent teeth from one low jaw, about to close.
    const c = DANGER.slam, tooth = (x, w, tx, ty, bow) => { const a = [x - w, -0.03], t = [tx, ty], b = [x + w, -0.03], q = (e, k, o) => [mix(e[0], t[0], k) + o * bow, mix(e[1], t[1], k)]; return [...curve([a, q(a, 0.3, 0.05), q(a, 0.66, 0.06), t], 7), ...curve([t, q(b, 0.66, 0.085), q(b, 0.3, 0.06), b], 7).slice(1)]; };
    const teeth = [[-0.46, 0.155, -0.36, -0.56, -0.8], [0.465, 0.15, 0.37, -0.6, 0.8], [-0.155, 0.175, -0.08, -0.92, -0.6], [0.17, 0.165, 0.12, -0.78, 0.6]], jaw = curve([[-0.63, -0.04], [-0.3, -0.07], [0, -0.055], [0.32, -0.075], [0.63, -0.04]], 7), w = t => 0.04 + 0.07 * Math.sin(Math.PI * t);
    const all = teeth.map(q => tooth(...q)); for (const t of all) p.lay(p.line(closed(t), 0.05), INK); p.lay(p.line(jaw, t => w(t) + 0.045), INK); for (const t of all) p.lay(p.area(t), c); p.lay(p.line(jaw, w), c);
    for (const [x, , tx, ty, bow] of teeth) p.lay(p.line(curve([[x + 0.045 * bow, ty * 0.24], [mix(x, tx, 0.55) + 0.075 * bow, ty * 0.52], [mix(x, tx, 0.82) + 0.045 * bow, ty * 0.8]], 6), t => 0.036 * (1 - 0.65 * t)), pale(c));
  }

  // ---------------------------------------------------------------- Moth Lamp: a tall thin coat with a lampshade for a head
  function coat(p) {
    for (const s of [-1, 1]) { bar(p, [[s * 0.07, -0.24], [s * 0.075, -0.05]], 0.042, times(DARK_WOOD, 0.8)); put(p, curve([[s * 0.075 - 0.04, -0.07], [s * 0.075 + 0.05, -0.065], [s * 0.075 + 0.13, -0.012], [s * 0.075 - 0.045, -0.006]], 4, true), times(DARK_WOOD, 0.75), { rim: 0.4 }); }
    bar(p, curve([[-0.13, -1.34], [-0.24, -1.05], [-0.22, -0.76]], 6), t => 0.085 - 0.02 * t, times(COAT, 0.75)); // The far sleeve.
    const f = put(p, [...curve([[-0.07, -1.56], [-0.15, -1.4], [-0.15, -1.1], [-0.2, -0.6], [-0.27, -0.2]], 7), [-0.2, -0.235], [-0.16, -0.14], [-0.08, -0.22], [-0.01, -0.12], [0.06, -0.215], [0.14, -0.13], [0.18, -0.225], [0.26, -0.18], ...curve([[0.26, -0.18], [0.2, -0.6], [0.15, -1.1], [0.16, -1.4], [0.07, -1.56]], 7).slice(1)], COAT, { skin: CLOTH(3), deep: 0.55, rim: 0.7 });
    for (const [a, b, c] of [[[-0.08, -1.0], [-0.12, -0.6], [-0.17, -0.24]], [[0.02, -0.9], [0.02, -0.55], [-0.01, -0.2]], [[0.09, -1.05], [0.12, -0.6], [0.17, -0.25]]]) { p.lay(p.line(curve([a, b, c], 8), t => 0.012 + 0.045 * t), INK, 0.4, f); p.lay(p.line(curve([a, b, c], 8).map(([x, y]) => [x - 0.026, y]), t => 0.004 + 0.012 * t), PALE, 0.16, f); }
    p.lay(p.area([[-0.04, -1.55], [0.05, -1.55], [0.025, -1.18]]), INK, 0.55, f); for (const y of [-1.08, -0.94, -0.8]) knob(p, 0.03, y, 0.02, BRASS_DARK); put(p, curve([[-0.08, -1.57], [-0.02, -1.49], [0.08, -1.57], [0.115, -1.43], [0.02, -1.37], [-0.125, -1.42]], 4, true), times(COAT, 1.2), { rim: 0.6 }); // Its collar.
    bar(p, curve([[0.13, -1.36], [0.23, -1.12], [0.17, -0.88], [0.05, -0.84]], 7), t => 0.09 - 0.02 * t, times(COAT, 1.05)); for (const [x, y] of [[-0.06, -0.86], [-0.075, -0.825], [-0.06, -0.79]]) p.lay(p.line(curve([[0.05, -0.835], [-0.01, y + 0.01], [x, y]], 4), t => 0.024 * (1 - 0.5 * t)), times(LINEN, 0.75)); p.lay(p.line([[0.055, -0.88], [0.05, -0.79]], 0.03), times(COAT, 0.6)); // Its long hand, held before it.
    bar(p, [[0, -1.66], [0, -1.53]], 0.05, times(IRON, 0.8)); seam(p, [[-0.15, -0.52], [-0.05, -0.49]], LINEN, 0.018, 0.4); stitches(p, [[-0.17, -0.44], [-0.05, -0.41]], 4, LINEN); // Its neck, and a mended place.
  }
  function shade(p) {
    const low = x => 0.115 + 0.05 * (1 - (x / 0.53) ** 2); p.lay(p.area([...arc(0, 0.115, 0.52, 0.075, 0, 1, 30)]), INK); for (let k = 0; k < 27; k++) { const x = -0.51 + k * 0.0392, l = 0.1 + 0.035 * Math.abs(Math.sin(k * 2.3)); if (k === 7 || k === 8 || k === 19) continue; bar(p, curve([[x, low(x) - 0.01], [x + 0.008 * Math.sin(k), low(x) + l * 0.6], [x - 0.006, low(x) + l]], 4), 0.022, times(SHADE, k % 2 ? 0.95 : 0.75), { o: 0.01, rim: 0.3 }); } // Its fringe. Three threads are gone.
    const f = put(p, [...curve([[-0.17, -0.31], [-0.22, -0.16], [-0.36, 0.0], [-0.53, 0.115]], 6), ...curve([[-0.53, 0.115], [-0.27, 0.155], [0, 0.17], [0.27, 0.155], [0.53, 0.115]], 6).slice(1), ...curve([[0.53, 0.115], [0.36, 0.0], [0.22, -0.16], [0.17, -0.31]], 6).slice(1)], SHADE, { skin: CLOTH(5, 60), rim: 0.8, deep: 0.5 });
    for (const [a, b] of [[-0.08, -0.26], [0.02, 0.05], [0.11, 0.31]]) { const l = curve([[a, -0.31], [mix(a, b, 0.35), -0.13], [b, low(b)]], 6); p.lay(p.line(l, 0.026), INK, 0.45, f).lay(p.line(l.map(([x, y]) => [x - 0.014, y]), 0.01), PALE, 0.35, f); }
    bar(p, curve([[-0.525, 0.11], [-0.27, 0.15], [0, 0.165], [0.27, 0.15], [0.525, 0.11]], 6), 0.034, times(BRASS_DARK, 0.9)); bar(p, [[-0.18, -0.315], [0.18, -0.315]], 0.04, BRASS_DARK); knob(p, 0, -0.35, 0.028, BRASS_DARK);
    p.lay(p.area([[-0.33, 0.02], [-0.26, -0.03], [-0.23, 0.05], [-0.3, 0.09]]), times(FELT, 0.75), 0.9, f); stitches(p, [[-0.34, 0.025], [-0.26, -0.035]], 3, LINEN); stitches(p, [[-0.3, 0.095], [-0.225, 0.05]], 3, LINEN); // A patch.
  }
  function shadeLight(p, h, k) { p.lay(p.dot(0, 0, 0.16), INK).lay(p.dot(0, 0, 0.148), times(IRON, 0.4)).lay(p.line(arc(0, 0, 0.138, 0.138, 0.5, 0.8), 0.013), PALE, 0.35); eye(p, 0, 0, 0.114, ['usual', 'narrow', 'half'][k]); }
  /** Folded from an old page: two pairs of wings, a crease for a body. s: how large. */
  const moth = (p, k, c, s, ink = INK) => {
    const g = l => l.map(([x, y]) => [x * s, y * s]), wings = k ? [[[0, 0.1], [-0.3, -0.75], [-0.68, -0.95], [-0.52, -0.2]], [[0, 0.1], [0.3, -0.75], [0.68, -0.95], [0.52, -0.2]], [[0, 0.1], [-0.42, -0.02], [-0.45, 0.4], [-0.12, 0.4]], [[0, 0.1], [0.42, -0.02], [0.45, 0.4], [0.12, 0.4]]] : [[[0, -0.1], [-0.42, -0.62], [-0.98, -0.5], [-0.72, 0.08]], [[0, -0.1], [0.42, -0.62], [0.98, -0.5], [0.72, 0.08]], [[0, -0.02], [-0.6, 0.12], [-0.6, 0.62], [-0.16, 0.42]], [[0, -0.02], [0.6, 0.12], [0.6, 0.62], [0.16, 0.42]]];
    wings.forEach((w, n) => { p.lay(p.line(closed(g(w)), 0.02), ink, 0.8); }); wings.forEach((w, n) => { const f = p.area(g(w)); p.lay(f, times(c, [1.12, 0.8, 0.9, 0.66][n])); p.lay(p.line(g([w[0], w[2]]), 0.009), ink, 0.45, f); if (n < 2) for (const t of [0.35, 0.55, 0.75]) p.lay(p.line(g([[mix(w[0][0], w[1][0], t), mix(w[0][1], w[1][1], t)], [mix(w[0][0], w[3][0], t), mix(w[0][1], w[3][1], t)]]), 0.007), ink, 0.35, f); });
    p.lay(p.line(g([[0, -0.3], [0, 0.45]]), 0.03 * s / 0.16), times(c, 0.5)); for (const q of [-1, 1]) p.lay(p.line(g(curve([[0, -0.28], [q * 0.1, -0.5], [q * 0.26, -0.58]], 4)), 0.01), times(c, 0.8));
  };
  const paperMoth = (p, h, k) => moth(p, k, PAPER, 0.17);
  function mothDanger(p, h, k) { // In the fan each one flies in a closed rim, as all that is thrown.
    const c = DANGER.toll, out = oval(0, 0, 0.198, 0.198, 40); p.lay(p.area(out), blend(times(c, 0.12), INK, 0.3), 0.94); moth(p, k, pale(c), 0.115, times(c, 0.12)); rim(p, closed(out), c, 0.045); p.lay(p.line(closed(oval(0, 0, 0.2, 0.2, 40)), 0.013), pale(c)); minutes(p, 0.178, 12, 0.045, c, 0.018);
  }

  // ---------------------------------------------------------------- Button Thief: a hunched sack on spindle legs. Its eyes are two of its buttons
  const button = (p, x, y, r, c, holes = 4) => { knob(p, x, y, r, c); p.lay(p.line(closed(oval(x, y, r * 0.72)), r * 0.13), INK, 0.4); for (let k = 0; k < holes; k++) { const a = (k + 0.5) / holes * TAU; p.lay(p.dot(x + Math.cos(a) * r * 0.32, y + Math.sin(a) * r * 0.32, r * 0.13), INK, 0.95); } if (holes === 4) p.lay(p.line([[x - r * 0.24, y - r * 0.24], [x + r * 0.24, y + r * 0.24]], r * 0.11), LINEN, 0.8); };
  function sack(p) {
    put(p, curve([[-0.3, -0.4], [-0.4, -0.54], [-0.27, -0.55], [-0.2, -0.47], [-0.12, -0.57], [-0.08, -0.4], [-0.18, -0.33]], 4, true), times(SACK, 0.9), { skin: CLOTH(7), rim: 0.6 }); // The tied end.
    const f = put(p, curve([[-0.22, -0.4], [0.02, -0.43], [0.27, -0.33], [0.4, -0.12], [0.4, 0.12], [0.31, 0.36], [0.05, 0.47], [-0.25, 0.44], [-0.45, 0.24], [-0.49, -0.04], [-0.4, -0.28]], 6, true), SACK, { skin: CLOTH(8), deep: 0.55, rim: 0.75 });
    bar(p, curve([[-0.33, -0.35], [-0.21, -0.38], [-0.08, -0.42]], 4), 0.045, times(LINEN, 0.8)); bar(p, curve([[-0.3, -0.35], [-0.38, -0.24], [-0.35, -0.13]], 5), 0.022, times(LINEN, 0.8));
    for (const l of [[[-0.24, -0.33], [-0.34, -0.1], [-0.34, 0.16]], [[-0.14, -0.35], [-0.18, -0.12], [-0.1, 0.02]], [[0.05, 0.42], [0.2, 0.33], [0.3, 0.16]], [[-0.38, 0.27], [-0.22, 0.36], [-0.08, 0.36]]]) { p.lay(p.line(curve(l, 7), t => 0.045 * Math.sin(Math.PI * clamp(t * 0.9 + 0.08))), INK, 0.34, f); p.lay(p.line(curve(l, 7).map(([x, y]) => [x - 0.022, y - 0.012]), 0.01), PALE, 0.14, f); }
    const shut = curve([[-0.36, 0.06], [-0.12, 0.15], [0.12, 0.16], [0.37, 0.07]], 7); p.lay(p.line(shut, 0.032), INK, 0.8, f); p.lay(p.line(shut.map(([x, y]) => [x, y + 0.022]), 0.012), PALE, 0.3, f); for (const [x, y] of [[-0.24, 0.1], [0, 0.155], [0.23, 0.12]]) for (const d of [-0.035, 0.035]) p.lay(p.line([[x + d - 0.006, y - 0.055], [x + d + 0.006, y + 0.055]], 0.013), LINEN, 0.7); // Sewn shut like a mouth.
    button(p, -0.24, 0.105, 0.072, times(WOOD, 1.1)); button(p, 0, 0.158, 0.082, BRASS_DARK); button(p, 0.235, 0.118, 0.066, SLATE); button(p, -0.36, -0.03, 0.036, times(LINEN, 0.8), 2); button(p, -0.07, 0.34, 0.032, times(WOOD, 1.2), 2);
    put(p, [[-0.31, 0.21], [-0.15, 0.24], [-0.17, 0.38], [-0.33, 0.34]], times(FELT, 0.8), { rim: 0.3 }); stitches(p, [[-0.32, 0.225], [-0.15, 0.255]], 4, LINEN); stitches(p, [[-0.165, 0.25], [-0.185, 0.37]], 3, LINEN);
  }
  function leg(p) { // Turned on a lathe, once a chair's.
    const w = t => 0.044 + 0.015 * Math.max(0, Math.sin(t * Math.PI * 3)) * (1 - 0.4 * t); bar(p, [[0, 0], [0.01, 0.42]], w, WOOD); for (const y of [0.09, 0.21, 0.32]) seam(p, [[-0.035, y], [0.045, y]], INK, 0.022, 0.6);
    put(p, curve([[-0.045, 0.42], [0.045, 0.41], [0.07, 0.47], [0.145, 0.5], [0.155, 0.545], [-0.055, 0.55]], 4), times(DARK_WOOD, 0.85), { rim: 0.7 }); p.lay(p.line([[-0.05, 0.535], [0.145, 0.535]], 0.016), INK, 0.7);
  }
  function arm(p) { // It hangs from the shoulder, its long fingers down.
    bar(p, curve([[0, 0], [0.045, 0.18], [0.0, 0.38]], 6), t => 0.075 - 0.02 * t, times(SACK, 1.05)); for (const y of [0.1, 0.2, 0.3]) seam(p, [[-0.015, y + 0.015], [0.07, y - 0.01]], INK, 0.022, 0.6); bar(p, [[-0.05, 0.385], [0.05, 0.385]], 0.045, times(LINEN, 0.8));
    for (const l of [[[-0.02, 0.4], [-0.085, 0.5], [-0.05, 0.62]], [[0, 0.4], [-0.005, 0.54], [0.015, 0.635]], [[0.02, 0.4], [0.085, 0.5], [0.07, 0.61]]]) bar(p, curve(l, 6), t => 0.036 * (1 - 0.45 * t), times(DARK_WOOD, 1.05));
  }
  function thiefEye(p, h, k) {
    for (const [x, r] of [[-0.105, 0.095], [0.115, 0.108]]) {
      if (k === 2) { p.lay(p.dot(x, 0, r), INK).lay(p.dot(x, 0, r * 0.88), times(WOOD, 0.45)).lay(p.line(arc(x, 0, r * 0.8, r * 0.8, 0.5, 0.8), 0.011), PALE, 0.3).lay(p.line(curve([[x - r * 0.65, 0.005], [x, r * 0.26], [x + r * 0.65, 0.005]], 5), 0.022), INK); continue; }
      eye(p, x, 0, r, k ? 'narrow' : 'usual'); if (!k) for (const s of [-1, 1]) p.lay(p.dot(x + s * r * 0.5 + r * 0.2 * (s < 0 ? 0 : 0.35), r * 0.02, r * 0.09), INK, 0.7); // Two holes at the sides of the slit: a button.
      if (k && x < 0 || k && x > 0) p.lay(p.line(arc(x, 0, r * 0.93, r * 0.93, 0.55, 0.9), 0.012), PALE, 0.3);
    }
  }
  function luggage(p) { // It has pulled in its legs and hopes. The tip of one shoe has stayed outside.
    put(p, curve([[0.38, -0.1], [0.49, -0.1], [0.57, -0.06], [0.58, -0.008], [0.38, -0.008]], 4), times(DARK_WOOD, 0.85), { rim: 0.6 });
    bar(p, curve([[-0.15, -0.7], [-0.13, -0.83], [0.02, -0.86], [0.16, -0.82], [0.17, -0.69]], 6), 0.055, DARK_WOOD); for (const x of [-0.15, 0.17]) knob(p, x, -0.7, 0.032, BRASS_DARK);
    const f = put(p, curve([[-0.47, -0.66], [-0.2, -0.7], [0.2, -0.69], [0.46, -0.65], [0.51, -0.4], [0.48, -0.08], [0.2, -0.02], [-0.22, -0.02], [-0.5, -0.07], [-0.52, -0.38]], 5, true), SACK, { skin: CLOTH(11), deep: 0.5, rim: 0.75 }); p.lay(p.line(curve([[-0.51, -0.47], [-0.2, -0.45], [0.2, -0.455], [0.5, -0.47]], 6), 0.03), INK, 0.75, f).lay(p.line(curve([[-0.51, -0.45], [-0.2, -0.43], [0.2, -0.435], [0.5, -0.45]], 6), 0.011), PALE, 0.3, f);
    for (const [x, c, r] of [[-0.29, times(WOOD, 1.1), 0.072], [0.3, SLATE, 0.066]]) { bar(p, curve([[x, -0.68], [x + 0.012, -0.35], [x, -0.03]], 6), 0.075, times(DARK_WOOD, 0.95)); button(p, x + 0.008, -0.45, r, c); } button(p, 0.01, -0.445, 0.08, BRASS_DARK); // Its three buttons, as buckles.
    for (const [x, y] of [[-0.47, -0.62], [0.46, -0.61], [0.47, -0.1], [-0.48, -0.1]]) put(p, oval(x * 0.96, y, 0.05, 0.05), times(DARK_WOOD, 0.9), { rim: 0.5 }); put(p, [[-0.17, -0.31], [0.12, -0.33], [0.13, -0.16], [-0.16, -0.14]], times(LINEN, 0.75), { rim: 0.3 }); for (const [y, l] of [[-0.27, 0.2], [-0.225, 0.14]]) seam(p, [[-0.12, y], [-0.12 + l, y - 0.012]], INK, 0.018, 0.6); bar(p, curve([[-0.16, -0.23], [-0.24, -0.27], [-0.28, -0.4]], 5), 0.014, times(LINEN, 0.8)); // A label with nothing on it that can be read.
  }
  function grabDanger(p) { // The hand of a clock again, but bent, because this one grabs.
    const c = DANGER.sweep, mid = t => 0.1 * t * t, half = s => curve([[0.05, 0.028], [0.14, 0.028], [0.3, 0.095], [0.46, 0.06], [0.64, 0]].map(([y, w]) => [s * w + mid(y / 0.64), y]), 7), hand = [...half(-1), ...half(1).reverse().slice(1)], ring = closed(oval(0, 0, 0.068)); p.lay(p.line(closed(hand), 0.045), INK).lay(p.line(ring, 0.085), INK).lay(p.area(hand), c).lay(p.line(ring, 0.046), c); p.lay(p.line(curve([[mid(0.36), 0.23], [mid(0.6), 0.385], [mid(0.84), 0.54]], 5), t => 0.028 * (1 - 0.6 * t)), pale(c));
  }

  // ---------------------------------------------------------------- Their poses, from the spot on the ground under the middle
  const dive = (o, tilt, eyeFrame, hands) => [...hands.map(([s, turn]) => part('diver-hand', at(o, tilt, [s * 0.4, 0.4]), tilt + s * turn, s < 0 ? { sx: -1 } : {})), part('diver-helmet', o, tilt), part('diver-eye-' + eyeFrame, at(o, tilt, [0.14, -0.05]), tilt * 0.5)];
  const lampPose = (tilt, eyeFrame, moths, back = 0) => { const top = [back, -1.64], o = at(top, tilt, [0, -0.13]); return [part('moth-body', [0, 0]), part('moth-shade', o, tilt), part('moth-shade-light-' + eyeFrame, at(o, tilt, [0.04, 0.235]), tilt * 0.4), ...moths]; };
  const thief = (o, tilt, eyeFrame, legs, turn, danger) => { const hip = x => at(o, tilt, [x, 0.4]), hand = at(o, tilt, [0.28, 0.05]); return [...legs.map((a, k) => part('thief-leg', hip(k ? 0.17 : -0.17), a)), part('thief-body', o, tilt), part('thief-eye-' + eyeFrame, at(o, tilt, [0.15, -0.14]), tilt), part('thief-arm', hand, turn), ...(danger ? [part('thief-danger', at(hand, turn, [0, 0.4]), turn)] : [])]; };
  const fly = (n, x, y, turn = 0) => part('moth-' + n, [x, y], turn), fan = (n, a, r) => part('moth-danger-' + n, [0.45 + Math.cos(a) * r, -1.35 + Math.sin(a) * r]);
  return {
    draw: { 'diver-helmet': helmet, 'diver-hand': spade, 'diver-eye': diverEye, 'diver-bubble': bubbles, 'diver-danger': diverDanger, 'moth-body': coat, 'moth-shade': shade, 'moth-shade-light': shadeLight, moth: paperMoth, 'moth-danger': mothDanger, 'thief-body': sack, 'thief-leg': leg, 'thief-arm': arm, 'thief-eye': thiefEye, 'thief-luggage': luggage, 'thief-danger': grabDanger },
    posed: {
      'silt-diver': { usual: [part('diver-bubble-1', [-0.75, 0]), part('diver-bubble-2', [-0.1, 0]), part('diver-bubble-3', [0.6, 0])], warning: [part('diver-danger', [0, 0])], attack: [part('diver-danger', [0, 0]), ...dive([0, -1.12], -6, 2, [[-1, -104], [1, -158]])], rest: dive([0, -0.58], 13, 3, [[-1, -60], [1, -99]]) },
      'moth-lamp': { usual: lampPose(0, 1, [fly(1, -0.72, -1.75, -15), fly(2, 0.72, -1.95, 12), fly(1, 0.62, -1.15, 20)]), warning: lampPose(-24, 2, [fly(2, -0.66, -1.9, -10), fly(1, -0.2, -2.32, 8), fan(1, 0.45, 0.2)]), attack: lampPose(-40, 2, [fan(1, -0.35, 1.0), fan(2, 0.02, 1.35), fan(1, 0.4, 1.05), fan(2, 0.78, 1.4), fan(1, 1.15, 1.0)]), rest: lampPose(10, 3, []) },
      'button-thief': { usual: thief([0, -0.955], 6, 1, [14, -16], 12), warning: thief([-0.02, -0.985], -8, 2, [8, -10], -152, true), attack: thief([0.05, -0.93], 14, 2, [32, -22], -82, true), rest: thief([0, -0.95], 16, 1, [58, -52], 40), frozen: [part('thief-luggage', [0, 0])] }
    }
  };
}
