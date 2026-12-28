/* Project Lantern: the moves for digging and placing. They lie on top of whatever the legs do, as a swing of the blade does. They have no clock of
   their own: a dig is a function of WorldHand.Progress, so the blow falls when the rules count it. Angles as in lantern-motion.js: 0 down, 90 ahead, 180 up.
   How to use them: docs/design-system/dig-and-place.md. Needs lantern-art.js, lantern-motion.js, mask-art.js and mask-motion.js. */
(function (root) {
  'use strict';
  const node = typeof module !== 'undefined' && module.exports, Motion = node ? require('./lantern-motion.js') : root.LanternMotion, Masks = node ? require('./mask-motion.js') : root.LanternMaskMotion;
  const RAD = Math.PI / 180, ARM = 19, clamp = (v, a, b) => v < a ? a : v > b ? b : v;

  // ---------------------------------------------------------------- Numbers
  const FEEL = {
    swing: 0.33,   // About so many seconds lie between two blows. A Block that takes longer gets more blows.
    full: 0.2,     // Quicker blows than this swing less far, so that nothing flickers.
    into: 0.06,    // Seconds to blend into a move, as between all moves.
    out: 0.08,     // Seconds to fade out, as a swing of the blade does.
    grip: -13,     // The second hand holds the handle here, behind the first.
    up: 45         // The Spot lies higher or lower than this many degrees: the move for up or down.
  };
  /** How many blows a Block, a cut or a piece of back wall takes. seconds: `takes` in WorldHand. */
  const blows = seconds => Math.max(1, Math.round(seconds / FEEL.swing));
  /** Where the loop is: 0 and 1 are both the blow. */
  const phase = (progress, many) => { const p = clamp(progress, 0, 1) * many; return p >= many ? 1 : p % 1; };
  /** How far the swing goes, 0 to 1. */
  const reach = (seconds, many) => clamp(seconds / many / FEEL.full, 0, 1);
  /** Which of the three cracks shows, 1 to 3: one for each third of the way. The first is there with the first blow, when the button goes down; they run on by themselves after it. */
  const crack = progress => 1 + Math.min(2, Math.floor(clamp(progress, 0, 1) * 3));
  /** Which of the three moves: ahead and up are the way from the shoulder to the middle of the Spot. */
  const way = (ahead, up) => { const a = Math.atan2(up, Math.abs(ahead)) / RAD; return a > FEEL.up ? 'Up' : a < -FEEL.up ? 'Down' : 'Level'; };

  // ---------------------------------------------------------------- Moves
  /** The two angles of an arm whose hand is at x, y (down is positive) from its shoulder. The elbow hangs. */
  function bent(x, y) { const d = clamp(Math.hypot(x, y), 1, 2 * ARM - 0.05), to = Math.atan2(x, y) / RAD, in1 = Math.acos(d / 2 / ARM) / RAD; return [to - in1, to + in1]; }
  /** One key of a dig. arm: the front one. weapon: where the tool points. Both hands are on the handle. */
  const key = (t, lean, head, arm, weapon) => { const to = (a, l) => [Math.sin(a * RAD) * l, Math.cos(a * RAD) * l], [ax, ay] = to(arm[0], ARM), [bx, by] = to(arm[1], ARM), [gx, gy] = to(weapon, FEEL.grip); return { t, lean, head, weapon, arms: [bent(9 + ax + bx + gx, ay + by + gy), arm] }; };
  const STAND = { legs: [[-16, -10, 0], [18, 2, 0]], crouch: 0, lift: 0, hands: ['grip', 'grip'], turn: [null, null], eyes: 'open' };
  /** One more key between any two, so that the second hand stays on the handle all the way. */
  const halved = keys => keys.flatMap((k, i) => i ? [k.map((v, n) => Array.isArray(v) ? v.map((q, m) => (q + keys[i - 1][n][m]) / 2) : (v + keys[i - 1][n]) / 2), k] : [k]);
  const dig = keys => ({ base: 'attack', loop: true, steady: true, length: 1, keys: halved(keys).map(k => ({ ...STAND, ...key(...k) })) });
  const push = (lean, head, back, out) => ({ base: 'idle', length: 0.16, keys: [[0, 0.7], [0.03, 1], [0.08, 1], [0.16, 0]].map(([t, k]) => ({ ...STAND, t, lean: lean * k + 2, head: head * k, arms: [[-30, -24], [0, 1].map(i => back[i] + (out[i] - back[i]) * k)], weapon: null, hands: ['open', 'open'] })) });
  // Share of the loop, lean, head, front arm, tool. The first and the last key are the blow. Slow up, quick down.
  const CLIPS = {
    digUp: dig([[0, -7, -14, [112, 138], 146], [0.08, -6, -13, [106, 130], 134], [0.3, 0, -10, [76, 98], 92], [0.5, 4, -8, [56, 74], 60], [0.68, 5, -8, [50, 68], 50], [0.8, 3, -9, [62, 82], 68], [0.9, -2, -12, [88, 112], 106], [1, -7, -14, [112, 138], 146]]),
    digLevel: dig([[0, 17, 3, [60, 80], 112], [0.08, 14, 3, [64, 86], 122], [0.3, 6, 1, [88, 110], 160], [0.5, -1, -2, [101, 122], 188], [0.68, -3, -3, [104, 126], 196], [0.8, 2, -1, [98, 120], 180], [0.9, 10, 1, [80, 102], 148], [1, 17, 3, [60, 80], 112]]),
    digDown: dig([[0, 22, 12, [34, 52], 62], [0.08, 20, 11, [40, 60], 72], [0.3, 12, 9, [64, 86], 106], [0.5, 5, 7, [84, 106], 138], [0.68, 3, 6, [90, 112], 148], [0.8, 7, 7, [80, 102], 130], [0.9, 15, 10, [58, 78], 98], [1, 22, 12, [34, 52], 62]]),
    placeUp: push(-5, -12, [70, 116], [124, 146]), placeLevel: push(8, 3, [24, 100], [82, 92]), placeDown: push(14, 12, [2, 80], [30, 40])
  };
  const NAMES = { digUp: 'DigUp', digLevel: 'DigLevel', digDown: 'DigDown', placeUp: 'PlaceUp', placeLevel: 'PlaceLevel', placeDown: 'PlaceDown' };
  /** Tools strike with the edge that is below. Swung upwards they are turned over: draw the tool with sy = -1. */
  const turnedOver = name => name === 'digUp';

  /** What the mask's own moves give at a moment of a dig. t: phase. far: reach. */
  function sample(name, t, far = 1) {
    const clip = CLIPS[name], base = Masks.POSES[clip.base], full = k => ({ ...base, ...k, flame: { ...base.flame } }), keys = clip.keys; let i = 0; while (i < keys.length - 2 && t >= keys[i + 1].t) i++;
    const share = clamp((t - keys[i].t) / (keys[i + 1].t - keys[i].t), 0, 1), pose = Motion.blend(full(keys[i]), full(keys[i + 1]), clip.steady ? share : share * share * (3 - 2 * share)), rest = { hands: keys[i].hands, eyes: keys[i].eyes, turn: keys[i].turn };
    return { ...(far < 1 ? Motion.blend(full(keys[0]), pose, far) : pose), ...rest };
  }
  /** Laid over what the body does. free: 'both' arms, or 'one' while the other holds the thread or the player is bent in a gap 1 Block high; then body and head stay as they are too. */
  function onTop(below, top, { free = 'both', stands = false } = {}) {
    const one = free === 'one', q = { ...below, weapon: top.weapon, arms: [one ? below.arms[0] : top.arms[0], top.arms[1]], hands: [one ? below.hands[0] : top.hands[0], top.hands[1]], turn: [one ? below.turn?.[0] ?? null : top.turn[0], null] };
    return one ? q : { ...q, lean: top.lean, head: top.head, legs: stands ? top.legs : below.legs };
  }

  // ---------------------------------------------------------------- What flies off
  /** first: which of the nine crumbs. hit: how many at a blow, broken: at the last one. They start on the side of the Block that is struck. Blocks and seconds. */
  const CRUMBS = { hit: 2, broken: 5, lives: 0.5, falls: 16, out: [1.2, 3.4], up: [0.8, 3.2], turns: 500, size: [0.8, 1.2], kinds: { stone: 1, wood: 4, soft: 7 } };
  /** One crumb, t seconds after its blow. a, b, c: its three chances, 0 to 1. side: 1 flies right, -1 left. */
  function crumb(t, a, b, c, side) { if (t < 0 || t >= CRUMBS.lives) return null; const m = ([l, h], v) => l + (h - l) * v; return { x: side * m(CRUMBS.out, a) * t, y: m(CRUMBS.up, b) * t - CRUMBS.falls * t * t / 2, turn: side * CRUMBS.turns * (c - 0.3) * t, size: m(CRUMBS.size, c) * Math.min(1, (CRUMBS.lives - t) / 0.1) }; }

  const api = { FEEL, CLIPS, NAMES, CRUMBS, blows, phase, reach, crack, way, sample, onTop, turnedOver, crumb }; root.LanternDigMotion = api;
  if (node) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
