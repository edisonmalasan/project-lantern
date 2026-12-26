/* Project Lantern: a player with a mask as separate pictures, for Unity. `parts` draws every piece with its hinge at 0,0; `place` says where each goes
   for a pose, from back to front. The C# version must give the same numbers. Units as in lantern-art.js: 100 to a unit in Unity before the root's
   scale, up is negative, turns are clockwise. Three kinds of sheet, because mask, shape of the flame and colour are chosen freely:
   body-<mask>-<colour>, face-<mask>-<colour> and fire-<shape>-<colour>. The colours have the names of the four whose they are. */
(function (root) {
  'use strict';
  const node = typeof module !== 'undefined' && module.exports, Art = node ? require('./lantern-art.js') : root.LanternArt, Mask = node ? require('./mask-art.js') : root.LanternMask;
  const { WHO, C, PALE, at, rad, taper, limb, foot, group: g, dot } = Art, { FIRE, STIRS, HAND, TONE } = Mask;
  const FOUR = ['wick', 'reed', 'tallow', 'glim'], EYES = ['open', 'fierce', 'soft', 'hurt', 'wide'], HANDS = ['open', 'pinch', 'grip'], ARM = 19, THIGH = 0.48, SHIN = 0.52, FLOAT = 66;

  /** What differs from one mask to another. */
  function rig(who) {
    const w = WHO[who]; return { hip: w.hip, body: w.body, arm: ARM, thigh: w.hip * THIGH, shin: w.hip * SHIN, stripLength: w.cut.lengths, stripWidth: w.cut.width, stripGap: w.cut.gap, stripSpread: w.cut.spread, chest: w.body * 0.62, ember: [2.9, -13], ghostHeight: FLOAT };
  }
  /** What differs from one flame to another. from: its root in the head. turn: how it lies in its picture's place at rest. long: from root to tip. points: its outline, for the roof (topOf). */
  const flames = shape => FIRE[shape].map((t, i) => { const q = Mask.leaning(t, i, 1); return { from: q.root, turn: q.a, long: Mask.tongue(shape, i).long, points: Array.from({ length: STIRS }, (_, v) => hull(Mask.tongue(shape, i, v).points)) }; });
  /** The corners of an outline: all that can ever be its highest point. */
  function hull(all) { const p = [...all].sort((a, b) => a[0] - b[0] || a[1] - b[1]), side = l => { const h = []; for (const q of l) { while (h.length > 1 && (h.at(-1)[0] - h.at(-2)[0]) * (q[1] - h.at(-2)[1]) - (h.at(-1)[1] - h.at(-2)[1]) * (q[0] - h.at(-2)[0]) <= 0) h.pop(); h.push(q); } h.pop(); return h; }; return [...side(p), ...side(p.reverse())].map(v => v.map(x => Math.round(x * 10) / 10)); }

  /** The box round an outline, with room for its line. */
  const round = (points, more) => { const x = points.map(p => p[0]), y = points.map(p => p[1]), l = Math.floor(Math.min(...x) - more), t = Math.floor(Math.min(...y) - more); return [l, t, Math.ceil(Math.max(...x) + more) - l, Math.ceil(Math.max(...y) + more) - t]; };
  const adder = () => { const list = []; return [list, (name, art, box) => list.push({ name, art, box })]; };

  /** Coat, legs, arms and weapon. */
  function body(who, hue = who) {
    const w = { ...WHO[hue], cut: WHO[who].cut, hip: WHO[who].hip, body: WHO[who].body }, k = rig(who), [list, add] = adder(), half = k.stripWidth / 2;
    for (let i = 0; i < 5; i++) add('strip' + i, Mask.panel(0, k.stripLength[i], Mask.BEND, w, [0, 1, 2, 1, 0][i]), [-half - 8, -9, half * 2 + 14, k.stripLength[i] * 1.12 + 15]);
    add('cowl', Mask.cape(w), [-w.cut.cowl * 1.14 - 6, -8, w.cut.cowl * 2.28 + 11, 39]);
    add('torso', taper(0, -k.body + 2, 0, 0, 7.5, 6, C.ink), [-10, -k.body - 8, 20, k.body + 16]); add('neck', Mask.neck(), [-11, -10, 23, 15]);
    add('thigh', limb(0, 0, 0, k.thigh, 4, 2.7, w), [-6, -6, 12, k.thigh + 12]); add('shin', limb(0, 0, 0, k.shin, 2.8, 1.5, w), [-5, -5, 10, k.shin + 9]); add('foot', foot(w), [-5, -7, 16, 10]);
    add('upperarm', Mask.upperArm(hue, [0, 0], [0, ARM]), [-6, -6, 13, ARM + 12]); add('forearm', Mask.foreArm(hue, [0, 0], [0, ARM]), [-6, -6, 12, ARM + 12]);
    add('weapon', Mask.blade(), [-20, -17, 99, 34]); return list;
  }
  /** The mask, the five pairs of eyes, the hands, and what a Ghost has of them.  */
  function face(who, hue = who) {
    const [list, add] = adder(), box = { wick: [-23, -47, 49, 57], reed: [-20, -65, 45, 86], tallow: [-31, -46, 66, 56], glim: [-38, -46, 66, 60] }[who];
    add('mask', Mask.plate(who, false, hue), box); add('ghost-mask', Mask.plate(who, true, hue) + Mask.eyesOf(who, 'dark', 0, hue), box); add('ghost-eyes', Mask.eyesOf(who, 'coal', 1, hue), [-13, -28, 32, 24]);
    for (const e of EYES) add('eyes-' + e, Mask.eyesOf(who, e, 0, hue), [-16, -29, 38, 30]);
    for (const h of HANDS) add('hand-' + h, HAND[h](TONE[hue]), h === 'pinch' ? [-9, -14, 42, 49] : [-12, -11, 28, 26]);
    add('ember', dot(0, 0, 5, WHO[hue].flame[1]), [-6, -6, 12, 12]);
    [0, 1, 2].forEach(i => { const l = [64, 86, 58][i]; add('smoke-line' + i, Mask.smokeInk(i), [-18, -5, 36, l + 9]); add('smoke' + i, Mask.smokePale(i), [-12, -4, 24, l * 0.8 + 8]); }); return list;
  }
  /** Four tongues, each in STIRS drawings, line and fill apart: all lines lie behind all fills. Each lies flat to the right of its root, so that Unity's own turning and stretching is enough. */
  function fire(shape, hue = shape) {
    const [list, add] = adder(); flames(shape).forEach((t, i) => { for (let v = 0; v < STIRS; v++) { const flat = art => g(art, `rotate(${-t.turn}) translate(${-t.from[0]} ${-t.from[1]})`), c = Math.cos(rad(-t.turn)), s = Math.sin(rad(-t.turn)), box = round(Mask.tongue(shape, i, v).points.map(([x, y]) => { x -= t.from[0]; y -= t.from[1]; return [x * c - y * s, x * s + y * c]; }), 4); add(`line${i}-${v}`, flat(Mask.tongueLine(shape, i, v)), box); add(`fire${i}-${v}`, flat(Mask.tongueFill(hue, shape, i, v)), box); } });
    add('core', Mask.core(hue, shape), [-34, -56, 62, 60]); add('spark', Mask.sparkOf(hue), [-10, -14, 20, 24]);
    const steam = FIRE[shape].map((_, i) => Mask.leaning(FIRE[shape][i], i, 0.5, [0.12, 190])), all = steam.flatMap((q, i) => Mask.tongue(shape, i).points.map(p => Mask.placed(q, p)));
    [0, 1].forEach(l => add(l ? 'steam' : 'steam-line', steam.map((q, i) => g(Mask.vapour(shape, i, l), Mask.setAs(q))).join(''), round(all, 2))); return list;
  }

  const within = (o, turn, q) => { const c = Math.cos(rad(turn)), s = Math.sin(rad(turn)); return [o[0] + q[0] * c - q[1] * s, o[1] + q[0] * s + q[1] * c]; };
  /** The fire's pieces, for a head at collar that is turned by turn. */
  function burning(put, shape, h, collar, turn, { flow, own = [], loose = [] }, tongues, sparks) {
    const set = FIRE[shape].slice(0, tongues).map((t, i) => Mask.leaning(t, i, h, flow && [flow[i][0], flow[i][1] - turn], own[i])), where = set.map(q => within(collar, turn, q.root));
    if (sparks) for (const [x, y, r, a] of loose) { const q = within(collar, turn, [x, y]); put('spark', q[0], q[1], turn + a, r / Mask.SPARK, r / Mask.SPARK); }
    set.forEach((q, i) => put(`line${i}-${own[i]?.stir ?? 0}`, where[i][0], where[i][1], turn + q.a + q.turn, q.long, q.wide)); for (let i = set.length - 1; i >= 0; i--) put(`fire${i}-${own[i]?.stir ?? 0}`, where[i][0], where[i][1], turn + set[i].a + set[i].turn, set[i].long, set[i].wide);
    const s = h < 1 ? 0.72 + 0.28 * h : 1, core = within(collar, turn, [1 - s, -24 + 24 * s]); put('core', core[0], core[1], turn, s, s);
  }
  /** Where the joints are: collar, both shoulders, both hands. */
  function joints(who, pose) {
    const k = rig(who), hipY = -(k.hip + (pose.lift || 0) - (pose.crouch || 0)), spine = l => at(0, hipY, 180 - pose.lean, l), shoulder = spine(k.body - 7), hand = i => { const from = [shoulder[0] + [-4, 5][i], shoulder[1]], elbow = at(...from, pose.arms[i][0], k.arm); return { from, elbow, end: at(...elbow, pose.arms[i][1], k.arm) }; };
    return { hipY, collar: spine(k.body), chest: spine(k.chest), back: hand(0), front: hand(1) };
  }
  /** Where each piece goes: { part, x, y, turn, sx, sy, alpha }. pose: what MaskPuppet.update gives. shape: whose flame. tongues, sparks, shine: 3, false and 0 on a weak PC. */
  function place(who, pose, { shape = who, tongues = 4, sparks = true, shine = 0.3 } = {}) {
    const k = rig(who), out = [], put = (part, x, y, turn, sx = 1, sy = 1, alpha = 1) => out.push({ part, x, y, turn, sx, sy, alpha }), { hipY, collar, back, front } = joints(who, pose), piece = i => put('strip' + i, collar[0] + (i - 2) * k.stripGap, collar[1] + 4, -pose.strips[i] * (pose.flat ? 1 : k.stripSpread));
    if (shine) { const q = within(collar, pose.head, [-4, -34]); put('glow', q[0], q[1], 0, 1, 1, shine); } burning(put, shape, pose.h, collar, pose.head, pose, tongues, sparks); piece(0); piece(4);
    for (let i = 0; i < 2; i++) { const [a, b, toe] = pose.legs[i], x = i ? 4 : -3, knee = at(x, hipY, a, k.thigh), end = at(...knee, b, k.shin); put('thigh', x, hipY, -a); put('shin', knee[0], knee[1], -b); put('foot', end[0], end[1], toe || 0); }
    put('torso', 0, hipY, pose.lean); piece(1); piece(3); piece(2);
    const armed = pose.weapon !== null && pose.weapon !== undefined, arm = (q, i) => { const way = -pose.arms[i][1] + 90, kind = pose.hands[i]; put('upperarm', q.from[0], q.from[1], -pose.arms[i][0]); put('forearm', q.elbow[0], q.elbow[1], -pose.arms[i][1]); if (shine) put('glow', q.end[0], q.end[1], 0, 19 / 92, 19 / 92, 0.75 * shine / 0.3); put('hand-' + kind, q.end[0], q.end[1], pose.turn?.[i] ?? (kind === 'grip' && i && armed ? 90 - pose.weapon : way)); };
    arm(back, 0); if (armed) put('weapon', front.end[0], front.end[1], 90 - pose.weapon); arm(front, 1); put('cowl', collar[0], collar[1], pose.lean * 0.92); put('neck', collar[0], collar[1], pose.head); put('mask', collar[0], collar[1], pose.head); put('eyes-' + pose.eyes, collar[0], collar[1], pose.head); return out;
  }
  /** A Ghost. pose: { strips (three), head, flow, own }. revive: 0 to 1. The fire burns up from the mask outwards, the eyes light last. */
  function placeGhost(who, pose, revive, clock, { shape = who, tongues = 4 } = {}) {
    const k = rig(who), out = [], put = (part, x, y, turn, sx = 1, sy = 1, alpha = 1) => out.push({ part, x, y, turn, sx, sy, alpha }), collar = [0, -k.ghostHeight], turn = pose.head ?? 0, size = (1 + 1.4 * revive) * (1 + 0.08 * Math.sin(clock * 6.28)), ember = within(collar, turn, k.ember);
    put('haze', 0, collar[1] - 20, 0, 1, 1, 0.2 * (1 - revive)); for (const part of ['smoke-line', 'smoke']) for (const i of [0, 2, 1]) put(part + i, (i - 1) * 7, collar[1] - 4, -pose.strips[i], 1, 1, 1 - 0.35 * revive);
    if (revive < 1) for (const part of ['steam-line', 'steam']) put(part, collar[0], collar[1], turn, 1, 1, 1 - revive); if (revive > 0) burning(put, shape, revive, collar, turn, pose, tongues, false);
    put('glow', ember[0], ember[1], 0, 0.28 * size, 0.28 * size, 0.55); put('ember', ember[0], ember[1], turn, size, size);
    if (revive < 1) { put('ghost-mask', collar[0], collar[1], turn); put('ghost-eyes', collar[0], collar[1], turn, 1, 1, 0.45 + 0.55 * revive); } else { put('mask', collar[0], collar[1], turn); put('eyes-open', collar[0], collar[1], turn); } return out;
  }
  /** Hand: where your own thread begins. Heart: where a friend's takes hold of you. For a Ghost both are its ember (k.ember in its head). */
  function points(who, pose) { const q = joints(who, pose); return { Hand: q.back.end, Heart: q.chest }; }
  const BOX = { half: 50, high: 100 }; // What can be hit, in these units: 0.8 Blocks wide and high.
  /** Where the drawn thread starts: at the hand, unless the hand is in something solid, or something solid lies between the middle of the box and the hand; then where that line leaves the box. solid(x, y): is this place in rock? Places from the feet, up is negative. */
  function threadFrom(hand, solid) {
    const mid = [0, -BOX.high / 2], d = [hand[0] - mid[0], hand[1] - mid[1]], long = Math.hypot(...d); let cut = solid(hand[0], hand[1]); for (let s = 0; s <= long && !cut; s += 4) cut = solid(mid[0] + d[0] * s / long, mid[1] + d[1] * s / long); if (cut || !long) { const t = Math.min(1, BOX.half / Math.abs(d[0] || 1e-9), BOX.high / 2 / Math.abs(d[1] || 1e-9)); return [mid[0] + d[0] * t, mid[1] + d[1] * t]; } return hand;
  }
  const api = { FOUR, EYES, HANDS, rig, flames, body, face, fire, place, placeGhost, joints, points, threadFrom, BOX, PALE }; root.LanternMaskRig = api;
  if (node) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
