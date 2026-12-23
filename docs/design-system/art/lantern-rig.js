/* Project Lantern: a Lantern Spirit as separate pictures, for Unity. `parts` draws each piece with its hinge at 0,0.
   `place` says where every piece goes for a pose, from back to front. The C# version must give the same numbers.
   Units are those of lantern-art.js: 100 to a unit in Unity before the root's scale, up is negative, turns are clockwise. */
(function (root) {
  'use strict';
  const A = root.LanternArt || (typeof require !== 'undefined' ? require('./lantern-art.js') : null);
  const { C, WHO, HEAD, HEART, WEAPON, strip, cowl, flame, eyes, glow, path: p, dot, group: g, at, rad, taper, limb, foot, smoke, ember, wisp, rim, PALE } = A;
  const ARM = 15, THIGH = 0.48, SHIN = 0.52, EYES = ['open', 'fierce', 'soft', 'hurt', 'wide'];

  // What differs from one Lantern Spirit to another.
  function rig(who) {
    const w = WHO[who], wide = w.head === 'wide', tall = w.head === 'tall', h = HEAD[w.head](w, true);
    return {
      hip: w.hip, body: w.body, arm: ARM, thigh: w.hip * THIGH, shin: w.hip * SHIN,
      stripLength: tall ? [66, 70, 74, 62, 54] : wide ? [42, 44, 46, 42, 36] : [56, 58, 58, 50, 44], stripWidth: wide ? 27 : tall ? 18 : 19, stripGap: wide ? 6 : 3.4, stripSpread: wide ? 1.2 : 1,
      cowl: wide ? 23 : tall ? 15 : 18, heart: HEART[w.head],
      lampAt: h.lamp ? h.lamp.at : [0, 0], lampSwing: h.lamp ? h.lamp.swing : 0, looseAt: h.loose ? h.loose.at : [0, 0], looseSwing: h.loose ? h.loose.swing : 0,
      flameAt: [h.flame.x, h.flame.y], flameSize: h.flame.s, flameHeight: h.flame.h, flameMost: h.flame.most ?? 9
    };
  }

  /** Every piece: its drawing with the hinge at 0,0, and the box [x, y, width, height] it fits in. */
  function parts(who, weapon) {
    const w = WHO[who], k = rig(who), h = HEAD[w.head](w, true), list = [];
    const add = (name, art, box) => list.push({ name, art, box });
    for (let i = 0; i < 5; i++) { const l = k.stripLength[i], half = k.stripWidth / 2 + 7; add('strip' + i, strip(0, 0, 0, l, k.stripWidth, -4, w, i === 2 || i === 3), [-half, -7, half * 2, l * 1.08 + 11]); }
    add('cowl', cowl(w, k.cowl), [-k.cowl * 1.16 - 3, -7, k.cowl * 2.32 + 6, 30]);
    add('torso', taper(0, -k.body + 2, 0, 0, 7.5, 6, C.ink), [-10, -k.body - 8, 20, k.body + 16]);
    add('thigh', limb(0, 0, 0, k.thigh, 4, 2.7, w), [-6, -6, 12, k.thigh + 12]);
    add('shin', limb(0, 0, 0, k.shin, 2.8, 1.5, w), [-5, -5, 10, k.shin + 9]);
    add('foot', foot(w), [-5, -7, 16, 10]);
    add('upperarm', limb(0, 0, 0, ARM, 3.4, 2.8, w), [-6, -6, 12, ARM + 12]);
    add('forearm', limb(0, 0, 0, ARM, 2.8, 2.5, w) + dot(0, ARM, 3.5, C.ink), [-6, -5, 12, ARM + 11]);
    add('weapon', WEAPON[weapon || 'blade'](), { blade: [-15, -12, 91, 24], spear: [-60, -13, 165, 26], hammer: [-22, -27, 110, 54] }[weapon || 'blade']);
    const big = { round: [-34, -66, 68, 74], tall: [-28, -94, 56, 100], wide: [-48, -58, 97, 66], hook: [-20, -10, 40, 54] }[w.head];
    if (h.base) add('hood', h.base, [-24, -66, 62, 78]);
    add('glass', h.glass, big);
    add('front', h.front, big);
    if (h.loose) add('loose', h.loose.art, w.head === 'round' ? [-10, -20, 20, 22] : [-23, -5, 26, 20]);
    add('flame', flame(0, 0, w, k.flameSize, { h: 1, tilt: 0 }), [-19, -38, 38, 41]);
    for (const e of EYES) add('eyes-' + e, eyes(e, 0, 0, 0.98 * k.flameSize), [-12, -10, 24, 20]);
    add('glow', glow(0, 0, 92, w.colour, 1), [-93, -93, 186, 186]);
    return list;
  }

  /** Where each piece goes: { part, x, y, turn, sx, sy, alpha }, from back to front. `strips` are the cloak's angles. */
  function place(who, pose) {
    const k = rig(who), out = [], hipY = -(k.hip + (pose.lift || 0) - (pose.crouch || 0));
    const put = (part, x, y, turn, sx, sy, alpha) => out.push({ part, x, y, turn, sx: sx ?? 1, sy: sy ?? 1, alpha: alpha ?? 1 });
    const collar = at(0, hipY, 180 - pose.lean, k.body), shoulder = at(0, hipY, 180 - pose.lean, k.body - 7);
    const limb = (names, x, y, angles, first, second) => {
      const knee = at(x, y, angles[0], first), end = at(knee[0], knee[1], angles[1], second);
      put(names[0], x, y, -angles[0]); put(names[1], knee[0], knee[1], -angles[1]);
      return end;
    };
    const piece = i => put('strip' + i, collar[0] + (i - 2) * k.stripGap, collar[1] + 4, -pose.strips[i] * k.stripSpread);
    const within = (o, turn, q) => { const c = Math.cos(rad(turn)), s = Math.sin(rad(turn)); return [o[0] + q[0] * c - q[1] * s, o[1] + q[0] * s + q[1] * c]; };
    const f = pose.flame, heart = within(collar, pose.head, k.heart), ring = f.ring ?? 0;
    put('glow', heart[0], heart[1], 0, 0.8 + f.h * 0.2, 0.8 + f.h * 0.2, 0.34);
    limb(['upperarm', 'forearm'], shoulder[0] - 4, shoulder[1], pose.arms[0], k.arm, k.arm);
    piece(0); piece(4);
    for (let i = 0; i < 2; i++) { const foot = limb(['thigh', 'shin'], i ? 4 : -3, hipY, pose.legs[i], k.thigh, k.shin); put('foot', foot[0], foot[1], pose.legs[i][2] || 0); }
    put('torso', 0, hipY, pose.lean);
    piece(1); piece(3); piece(2);
    const slot = out.length, hand = limb(['upperarm', 'forearm'], shoulder[0] + 5, shoulder[1], pose.arms[1], k.arm, k.arm);
    if (pose.weapon !== null && pose.weapon !== undefined) out.splice(slot, 0, { part: 'weapon', x: hand[0], y: hand[1], turn: 90 - pose.weapon, sx: 1, sy: 1, alpha: 1 });
    put('cowl', collar[0], collar[1], pose.lean * 0.92);
    if (k.lampSwing) put('hood', collar[0], collar[1], pose.head);
    const lamp = within(collar, pose.head, k.lampAt), turn = pose.head + ring * k.lampSwing;
    put('glass', lamp[0], lamp[1], turn);
    // The flame is one picture. Its height stretches it and its lean turns it; the eyes are never stretched.
    const root = within(lamp, turn, k.flameAt), tall = Math.min(f.h, k.flameMost) * k.flameHeight;
    put('flame', root[0], root[1], turn + Math.atan2(f.tilt, 32) * 180 / Math.PI, 1, tall);
    if (f.eyes) { const e = within(root, turn, [2.6 * k.flameSize, -11.5 * k.flameSize]); put('eyes-' + f.eyes, e[0], e[1], turn); }
    put('front', lamp[0], lamp[1], turn);
    if (k.looseSwing) { const q = within(collar, pose.head, k.looseAt); put('loose', q[0], q[1], pose.head + ring * k.looseSwing); }
    return out;
  }

  /** The pieces of a Ghost. `k` turns a strength in the drawing into one that looks the same in Unity. */
  function ghostParts(who, k) {
    const w = WHO[who], h = HEAD[w.head](w, false), list = [];
    const add = (name, art, box) => list.push({ name, art, box });
    const big = { round: [-34, -66, 68, 74], tall: [-28, -94, 56, 100], wide: [-48, -58, 97, 66], hook: [-20, -10, 40, 54] }[w.head];
    if (h.base) add('ghost-hood', g(h.base, '', 'opacity=".82"'), [-24, -66, 62, 78]);
    add('ghost-lamp', g(h.glass + h.front, '', 'opacity=".82"'), big);
    [[34, 72], [42, 94], [32, 66]].forEach(([wide, long], i) => add('smoke' + i, smoke(i, k), [-wide / 2, -5, wide, long]));
    add('rim', rim(k), [-16, -5, 32, 9]);
    add('wisp', wisp(k), [-9, -39, 18, 38]);
    add('ember', ember(w, k), [-19, -19, 38, 38]);
    add('haze', glow(0, 0, 78, PALE, 1), [-79, -79, 158, 158]);
    return list;
  }

  const COLLAR = 66; // How high a Ghost's lamp floats above where its feet were.

  /** Where each piece of a Ghost goes. revive is 0 to 1: how far a friend has got with bringing it back. */
  function placeGhost(who, pose, revive, clock) {
    const k = rig(who), out = [], turn = pose.head, ring = pose.flame.ring ?? 0;
    const put = (part, x, y, angle, sx, sy, alpha) => out.push({ part, x, y, turn: angle, sx: sx ?? 1, sy: sy ?? 1, alpha: alpha ?? 1 });
    const within = (x, y) => { const c = Math.cos(rad(turn)), s = Math.sin(rad(turn)); return [x * c - y * s, -COLLAR + x * s + y * c]; };
    put('haze', 0, -COLLAR - 20, 0, 1, 1, 0.2);
    for (const i of [0, 2, 1]) put('smoke' + i, (i - 1) * 7, -COLLAR, -pose.strips[i + 1]);
    if (k.lampSwing) put('ghost-hood', 0, -COLLAR, turn);
    const lamp = within(...k.lampAt);
    put('ghost-lamp', lamp[0], lamp[1], turn + ring * k.lampSwing);
    if (k.looseSwing) { const q = within(...k.looseAt); put('loose', q[0], q[1], turn + ring * k.looseSwing, 1, 1, 0.82); }
    put('rim', 0, -COLLAR, turn);
    const at = within(k.heart[0], k.heart[1] + 12), size = (0.92 + 0.08 * Math.sin(clock * 2.6)) * (1 + 1.6 * revive);
    put('wisp', at[0], at[1], turn, Math.sin(clock * 1.3));
    put('ember', at[0], at[1], turn, size, size);
    return out;
  }

  root.LanternRig = { parts, place, ghostParts, placeGhost, rig, EYES };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternRig;
})(typeof window !== 'undefined' ? window : globalThis);
