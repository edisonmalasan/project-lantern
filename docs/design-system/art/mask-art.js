/* Project Lantern: the players with a mask, a living flame behind it, and one small glowing hand shape (decision 67).
   It uses the coats, legs and weapons of lantern-art.js and will replace the lamp heads there. The same measures: 100 is one unit
   in Unity, feet at 0,0, up is negative. A head's own 0,0 is the collar; everybody looks to the right. */
(function (root) {
  'use strict';
  const A = typeof module !== 'undefined' && module.exports ? require('./lantern-art.js') : root.LanternArt;
  const { WHO, POSES, WEAPON, C, at, n, line, path: p, group: g, dot, glow, linear, uid, limb, foot, taper, strip, cowl } = A, INK = C.ink;
  const st = w => `stroke="${INK}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;

  // ---------------------------------------------------------------- Colours
  // flame: at the mask, the player's colour, the deeper tone of the tips. metal: the bright edge, then dark metal from light to shade.
  const TONE = {
    wick: { flame: ['#fff9e6', '#ffda72', '#d3b34e', '#706336'], metal: ['#ffdc8a', '#554521', '#322710', '#18120a'], skin: '#ffd98a', shade: '#a87a24', hot: '#fffaf0' },
    reed: { flame: ['#f5fffa', '#8fe6c0', '#3fae86', '#1c6f5b'], metal: ['#a8f0d4', '#215c50', '#12382f', '#081a17'], skin: '#a9efd0', shade: '#2a8a6c', hot: '#f5fffa' },
    tallow: { flame: ['#fffdf4', '#f8ebc8', '#d9c293', '#94794c'], metal: ['#f6ead0', '#5a5144', '#38332c', '#191715'], skin: '#fbf0d4', shade: '#a8946a', hot: '#ffffff' },
    glim: { flame: ['#f6f9ff', '#98bbff', '#5a80ea', '#2b4bb4'], metal: ['#b9ccff', '#31488f', '#1a2a60', '#0b1230'], skin: '#a9c1ff', shade: '#3f62cc', hot: '#f6f9ff' }
  };

  // ---------------------------------------------------------------- Fire
  // Every flame must fit behind every mask, so all tongues grow from the same three points: the middle of the brow and the two temples.
  const BROW = [2.5, -27], BACK = [-8, -17], FRONT = [11.5, -18], ROOTS = { brow: BROW, back: BACK, front: FRONT };
  // A tongue: points of its spine from the root to the tip, how wide it is at its belly, how the belly lies on each side, and what splits off.
  // fork: [where on the spine (0 to 1), side, how far it goes, which way (degrees from the spine), how wide]. sparks: bits that have left the tip: [x, y, size, turn].
  // The most needed tongue comes first. On a weak PC the fourth is left out, and the fire must still look right.
  const FIRE = {
    // Lower and wilder at the sides, one high tongue, all of it leaning back.
    wick: [
      { spine: [BROW, [3, -48], [-9, -63], [-5, -82], [-20, -107]], w: 16, l: 1.05, r: 0.9, fork: [[0.5, 1, 27, 30, 9.5], [0.36, -1, 20, 34, 8]], sparks: [[-27, -115, 4.4, -30], [-17, -122, 2.8, 0]] },
      { spine: [BACK, [-22, -35], [-35, -39], [-43, -55], [-61, -60]], w: 15, l: 0.85, r: 1.1, fork: [[0.52, 1, 18, 36, 8]], sparks: [[-70, -65, 3.4, -55]] },
      { spine: [FRONT, [20.5, -39], [15, -54], [25, -69]], w: 13, l: 0.9, r: 1.05 },
      { spine: [BACK, [-25, -15], [-36, -11], [-52, -20]], w: 11.5, l: 0.8, r: 1.1 }
    ],
    // One tall spire and a smaller one behind it. The one in front hugs the spire: two points left and right of it would be horns. Nothing hangs.
    reed: [
      { spine: [BROW, [9, -60], [1, -84], [8, -110], [-2, -139]], w: 15, l: 1.05, r: 0.95, fork: [[0.44, 1, 34, 24, 11]], sparks: [[-6, -150, 4.2, -10], [3, -158, 2.6, 8]] },
      { spine: [BACK, [-19, -49], [-14, -70], [-27, -95]], w: 14, l: 1.05, r: 0.85, sparks: [[-33, -105, 3.2, -24]] },
      { spine: [FRONT, [17, -31], [18, -43], [12.5, -58]], w: 10.5, l: 0.9, r: 0.95 },
      { spine: [BACK, [-23, -24], [-29, -34], [-44, -39]], w: 11, l: 0.85, r: 1.1 }
    ],
    // A mane: longest above and behind, short in front, never the same length twice.
    tallow: [
      { spine: [BROW, [-6, -44], [-20, -56], [-17, -77]], w: 23, l: 1.1, r: 0.95, fork: [[0.36, 1, 25, 38, 12], [0.42, -1, 22, 40, 11]], sparks: [[-20, -87, 3.8, -8]] },
      { spine: [BACK, [-32, -19], [-44, -18], [-63, -31]], w: 20, l: 1.1, r: 1, fork: [[0.4, -1, 23, 40, 10]], sparks: [[-73, -36, 3.2, -60]] },
      { spine: [FRONT, [23, -33], [28, -40], [43, -52]], w: 18.5, l: 0.95, r: 1.1, fork: [[0.42, 1, 17, 42, 9]] },
      { spine: [FRONT, [31, -13], [38, -9], [51, -15]], w: 13.5, l: 1, r: 1.05 }
    ],
    // One long comet tail that thins out and breaks up, and two short tongues under it. Brow and forehead stay free: the fire leans back at once.
    glim: [
      { spine: [BROW, [-15, -53], [-41, -56], [-63, -73], [-84, -69], [-102, -77]], w: 17, l: 0.95, r: 1, fork: [[0.14, 1, 30, 34, 12], [0.36, 1, 27, 30, 10.5], [0.54, -1, 25, 26, 9.5]], sparks: [[-112, -81, 4.2, -70], [-107, -69, 2.8, -100], [-121, -77, 2.4, -80]] },
      { spine: [BACK, [-30, -31], [-43, -30], [-62, -41]], w: 13, l: 0.9, r: 1.05 },
      { spine: [BACK, [-24, -9], [-35, -7], [-50, -14]], w: 12.5, l: 0.9, r: 1.1 }
    ]
  };
  /** A smooth line through points, at 0 to 1. Gives the place and the way it runs. */
  function onSpine(s, u) {
    const f = u * (s.length - 1), i = Math.min(s.length - 2, Math.floor(f)), t = f - i, P = k => s[Math.max(0, Math.min(s.length - 1, k))], [a, b, c, d] = [P(i - 1), P(i), P(i + 1), P(i + 2)];
    const v = k => 0.5 * (2 * b[k] + (c[k] - a[k]) * t + (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t * t + (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t * t * t), e = k => 0.5 * (c[k] - a[k] + 2 * (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t + 3 * (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t * t), long = Math.hypot(e(0), e(1)) || 1;
    return [v(0), v(1), e(0) / long, e(1) / long];
  }
  const smooth = pts => { const mid = (a, b) => `${n((a[0] + b[0]) / 2)} ${n((a[1] + b[1]) / 2)}`; return pts.slice(1, -1).map((v, i) => `Q${n(v[0])} ${n(v[1])} ${i === pts.length - 3 ? `${n(pts[pts.length - 1][0])} ${n(pts[pts.length - 1][1])}` : mid(v, pts[i + 2])}`).join(''); };
  /** The outline of a flame along a spine: narrow at its root, a belly low down, then hollow towards a sharp tip. */
  function lick(spine, w, l = 1, r = 1, many = 11) {
    const L = [], R = []; for (let i = 0; i <= many; i++) { const u = i / many, [x, y, dx, dy] = onSpine(spine, u), wide = w * (0.66 + 0.62 * Math.sin(Math.PI * Math.min(1, u * 1.5 + 0.06))) * (1 - u) ** 0.86, sway = 0.2 * Math.sin(u * 8.5); L.push([x + dy * wide * (l + sway), y - dx * wide * (l + sway)]); R.push([x - dy * wide * (r - sway), y + dx * wide * (r - sway)]); }
    const tip = L[many]; return `M${n(L[0][0])} ${n(L[0][1])}${smooth(L)}L${n(tip[0])} ${n(tip[1])}${smooth(R.reverse())}Z`;
  }
  const spark = ([x, y, r, turn]) => { const q = (a, b) => { const c = Math.cos(turn * Math.PI / 180), s = Math.sin(turn * Math.PI / 180); return `${n(x + (a * c - b * s) * r)} ${n(y + (a * s + b * c) * r)}`; }; return `M${q(0, 1.3)}C${q(-1.3, 1)} ${q(-0.9, -0.5)} ${q(0.3, -2.3)}C${q(0.4, -0.8)} ${q(1.4, 0.7)} ${q(0, 1.3)}Z`; };
  /** h: 1 at full health, 0.45 at the last flame. What stands out behind the mask shortens by that much, and grows thinner more slowly: the first BEHIND of a tongue is hidden by the mask. */
  const BEHIND = 23;
  function tongue(t, health) {
    const [rx, ry] = t.spine[0], [ex, ey] = t.spine[t.spine.length - 1], full = Math.hypot(ex - rx, ey - ry), h = (BEHIND + (full - BEHIND) * health) / full, near = q => q.map(([x, y]) => [rx + (x - rx) * h, ry + (y - ry) * h]), spine = near(t.spine), w = t.w * (0.5 + 0.5 * h), parts = [lick(spine, w, t.l, t.r)];
    for (const [u, side, long, turn, wide] of t.fork ?? []) {
      const [x, y, dx, dy] = onSpine(spine, u), way = (a, d) => { const f = a * side * Math.PI / 180; return [(dx * Math.cos(f) - dy * Math.sin(f)) * d, (dx * Math.sin(f) + dy * Math.cos(f)) * d]; }, k = long * h, a = way(turn, k * 0.45), b = way(turn * 1.35, k * 0.75), c = way(turn * 0.7, k * 1.05);
      parts.push(lick([[x - dx * 4 * h, y - dy * 4 * h], [x + a[0], y + a[1]], [x + b[0], y + b[1]], [x + c[0], y + c[1]]], wide * (0.5 + 0.5 * h), 1, 1, 8));
    }
    const sparks = health > 0.6 ? near((t.sparks ?? []).map(q => [q[0], q[1]])).map((q, i) => spark([...q, t.sparks[i][2], t.sparks[i][3]])) : [];
    // The hot heart: a smaller flame inside, near the mask.
    const heart = lick(spine.length > 4 ? [0, 0.22, 0.44, 0.64].map(u => onSpine(spine, u).slice(0, 2)) : [0, 0.25, 0.48, 0.68].map(u => onSpine(spine, u).slice(0, 2)), w * 0.44, 0.9, 1.1, 9);
    const end = spine[spine.length - 1]; return { d: parts.join(''), sparks: sparks.join(''), heart, from: [rx, ry], long: Math.hypot(end[0] - rx, end[1] - ry) };
  }
  /** The fire of a player: all dark outlines first, so that the tongues become one fire. shape: whose flame, if it is not their own. tongues: 3 on a weak PC. */
  function fire(who, h = 1, { shape = who, tongues = 4, sparks = true } = {}) {
    const c = TONE[who].flame, all = FIRE[shape].slice(0, tongues).map(t => { const q = tongue(t, h); return sparks ? q : { ...q, sparks: '' }; }), outline = all.map(q => p(q.d + q.sparks, INK, st(4))).join('');
    return outline + all.map((q, i) => { i = all.length - 1 - i; q = all[i]; const [id, inner] = [uid('f'), uid('h')], round = (name, stops, r) => `<radialGradient id="${name}" gradientUnits="userSpaceOnUse" cx="${n(q.from[0])}" cy="${n(q.from[1])}" r="${n(r)}">${stops.map(s => `<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="${s[2] ?? 1}"/>`).join('')}</radialGradient>`;
      return round(id, [[0.16, c[0]], [0.42, c[1]], [0.7, c[2]], [1.02, c[3]]], q.long) + round(inner, [[0, '#ffffff'], [0.45, c[0], 0.95], [0.72, c[1], 0]], q.long * 0.9) + p(q.d, `url(#${id})`) + p(q.sparks, c[2]) + p(q.heart, `url(#${inner})`); }).join('');
  }

  // ---------------------------------------------------------------- Masks: dark metal, one bright edge, at most three marks, two eyes
  const cog = (() => { // Tallow's: the rim of a wheel, wider than high, with four large notches cut in. Nothing stands up: between the notches the rim is one even curve.
    const q = [], cx = 2.5, cy = -19.5, rx = 26.5, ry = 20, cut = [[-152, 11], [-111, 11], [-69, 11], [-28, 11]], P = (a, k) => [cx + Math.cos(a * Math.PI / 180) * rx * k, cy + Math.sin(a * Math.PI / 180) * ry * k];
    let a = -196; const run = to => { for (; a < to; a += 5) q.push(P(a, 1)); q.push(P(to, 1)); a = to; };
    for (const [m, half] of cut) { run(m - half); q.push(P(m - half * 0.72, 0.77), P(m + half * 0.72, 0.77)); a = m + half; } run(16);
    return `M${q.map(v => `${n(v[0])} ${n(v[1])}`).join('L')}C24 -4 13 1.5 2.5 3.5C-8 1.5 -19 -4 -23 -14Z`;
  })();
  const MASK = {
    // Smooth and round, with three hour marks on the brow.
    wick: { d: 'M-16.5 -22C-16.5 -34.5 -7.5 -41.5 2.5 -41.5C12.5 -41.5 20 -34.5 19.8 -22C19.6 -11 12 -3 2.8 3C-6.4 -3 -16 -11 -16.5 -22Z', marks: c => [-38, 0, 38].map(a => { const t = a * Math.PI / 180; return line(`M${n(2.4 + Math.sin(t) * 12.2)} ${n(-23.6 - Math.cos(t) * 10.4)}L${n(2.2 + Math.sin(t) * 15)} ${n(-23.6 - Math.cos(t) * 13.6)}`, c, 2.4); }).join('') },
    // Long and narrow, a point above and below.
    reed: { d: 'M-12.6 -27C-12 -38 -4 -46 2.9 -59C9.4 -46 16.8 -38 17.2 -27C17.6 -14 10 1 2.9 14C-4 1 -13 -14 -12.6 -27Z', marks: c => line('M2.9 -47V-33', c, 2.4) + line('M2.9 -1.5V5', c, 2.2) },
    tallow: { d: cog, marks: c => line('M-8.5 -31C-3 -33 8 -33 13.5 -31', c, 2.2) },
    // Half a mask: it covers brow and eyes and runs out in a short tip, straight back. Under the tip the fire shows, or it would be a hood. Below it the face is dark.
    glim: { d: 'M-11 -5.4C-15.4 -6.6 -17.6 -11.4 -21 -13.6C-24 -15.4 -27.4 -16.4 -31 -17C-25.4 -19.4 -21.4 -23 -18 -28.4C-13 -36.4 -5 -40.4 4 -40.2C14 -39.6 21.6 -33 21.4 -22C21.2 -12.6 18.4 -5 12.4 -3.6C8 -2.8 5 -4.6 3 -8.6C0.4 -4.4 -5 -3.6 -11 -5.4Z', marks: c => line('M-6.4 -33.6L-4.4 -29.4', c, 2.4) + line('M4 -35.8V-31', c, 2.4) }
  };
  const EYE = 'M-3 0.6C-3 -3 -1.2 -5.6 1.4 -8.4C2.8 -5 3.5 -2.4 3.3 0.8C3.1 4 1.8 5.6 0 5.6C-1.9 5.6 -3 3.8 -3 0.6Z', EYES = { y: -14.6, x: [-3.9, 9.7] };
  const face = 'M-10.5 -17C-9 -4 -2 3.4 3.4 5C9.4 3.4 14 -4 15.6 -17Z';
  function mask(who, eyes = 'open') {
    const m = MASK[who], M = TONE[who].metal, [id, def] = linear([[0, M[1]], [0.45, M[2]], [1, M[3]]], 0.2, 0, 0.75, 1), w = WHO[who], edge = uid('e');
    void edge; const eye = (x, s, k = 1, turn = 0, tall = 1) => g(p(EYE, w.flame[0]), `translate(${x} ${EYES.y}) rotate(${turn}) scale(${n(s * 1.16 * k)} ${n(1.12 * tall)})`), hole = (x, s) => g(p(EYE, '#05070c'), `translate(${x} ${EYES.y}) scale(${s * 1.95} 1.62)`);
    const look = { open: () => eye(EYES.x[0], -1) + eye(EYES.x[1], 1, 0.95) }[eyes];
    // The bright edge lies inside the outline: the same outline, a little smaller.
    return def + (who === 'glim' ? p(face, INK, st(3.6)) + p(face, '#0a0f1c') : '') + p(m.d, INK, st(4)) + p(m.d, M[0], `stroke="${M[0]}" stroke-width="0.4"`) + g(p(m.d, `url(#${id})`, `stroke="${M[2]}" stroke-width="0.6"`), inset(who)) + m.marks(M[0]) + EYES.x.map((x, i) => hole(x, i ? 1 : -1)).join('') + EYES.x.map(x => glow(x, EYES.y, 8, w.colour, 0.5)).join('') + look();
  }
  // How much smaller the metal inside the bright edge is, so that the edge is about 2.4 wide all round.
  const inset = who => { const [cx, cy, sx, sy] = { wick: [1.7, -19, 0.862, 0.888], reed: [2.3, -21, 0.83, 0.905], tallow: [2.5, -18, 0.905, 0.87], glim: [0.4, -20.5, 0.905, 0.85] }[who]; return `translate(${cx} ${cy}) scale(${sx} ${sy}) translate(${-cx} ${-cy})`; };

  // ---------------------------------------------------------------- Hands
  const PALM = 'M-4.8 -3.2C-1.8 -6.4 5.8 -6 12 0.8C6.8 5.2 -1 6.4 -4.8 3.2Z', THUMB = 'M-1.6 2C2.6 3 5.4 5.4 6.6 9.6C2 9.2 -2.4 6.4 -4 2.6Z';
  const HAND = {
    open: t => p(THUMB, t.skin, st(2)) + p(PALM, t.skin, st(2)) + line('M-1 -2C3 -3 5.6 -2.4 8 -0.4', t.hot, 1.4),
    pinch: t => p('M-2.6 2.4C-0.6 7.6 6.6 8 11 1.4C7 3 2.4 2 -1 -0.4Z', t.skin, st(2)) + p(PALM, t.skin, st(2)) + line('M-1 -2C3 -3 5.6 -2.4 8 -0.4', t.hot, 1.4),
    grip: t => p('M-6.4 -3.6C-3.8 -7.4 4 -7.4 6.4 -3.6C7.8 -0.4 7 4.7 3.6 6.4C0.6 7.4 -3.6 7 -5.8 4.7C-7.7 2.1 -7.7 -1.3 -6.4 -3.6Z', t.skin, st(2)) + line('M-3.4 -3.6C-1 -5.2 1.8 -5.2 3.6 -3.4', t.hot, 1.4) + line('M-4.6 3C-1.6 4.2 1.6 3.8 4 1.8', t.shade, 1.4)
  };
  /** A loose end of thread: its dark edge first, or it is lost in front of snow. */
  const loose = d => line(d, INK, 5) + line(d, C.thread, 2.9) + line(d, C.threadCore, 1.6);
  /** A slim dark arm that turns to fire towards the hand. */
  function arm(who, s, e, h, kind, turn, shine) {
    const t = TONE[who], id = uid('a'), seg = (a, b, c, w) => line(`M${n(a[0])} ${n(a[1])}L${n(b[0])} ${n(b[1])}`, c, w);
    return `<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="${n(e[0])}" y1="${n(e[1])}" x2="${n(h[0])}" y2="${n(h[1])}"><stop offset="0.1" stop-color="#10151f"/><stop offset="0.62" stop-color="${t.shade}"/><stop offset="1" stop-color="${t.skin}"/></linearGradient>` +
      seg(s, e, INK, 7) + seg(e, h, INK, 7) + seg(s, e, '#10151f', 4.4) + seg(e, h, `url(#${id})`, 3.8) + line(`M${n(s[0] + 1)} ${n(s[1] - 1.4)}L${n(e[0] + 0.6)} ${n(e[1] - 1.4)}`, WHO[who].line, 0.9, 'opacity="0.5"') + glow(h[0], h[1], 19, WHO[who].colour, 0.75 * shine) +
      g(HAND[kind](t) + (kind === 'pinch' ? loose('M11 1C21 -9 27 5 19 9C10 13 7 24 16 29C22 32 26 27 24 23') : ''), `translate(${n(h[0])} ${n(h[1])}) rotate(${n(turn)})`);
  }

  // ---------------------------------------------------------------- The whole figure
  const POSE = { idle: { ...POSES.idle, arms: [[-52, -100], [36, 66]], hands: ['pinch', 'grip'], turn: [-166, null] } };
  /** who, pose, h: how high the flame is, from 0.45 to 1. weapon: its name, or null. flame, tongues, sparks: see fire. glow: how strong the soft light round it is: 0.3 in the dark, a quarter of that by day. only: 'flame', 'mask', or 'body' for one of the three. */
  function player(o) {
    const who = o.who, w = WHO[who], b = POSE[o.pose ?? 'idle'], shine = (o.glow ?? 0.3) / 0.3, hipY = -(w.hip + (b.lift ?? 0) - (b.crouch ?? 0)), [cx, cy] = at(0, hipY, 180 - b.lean, w.body), [sx, sy] = at(0, hipY, 180 - b.lean, w.body - 7);
    const hand = (i, dx) => { const s = [sx + dx, sy], e = at(...s, b.arms[i][0], 19), h = at(...e, b.arms[i][1], 19), kind = b.hands[i]; return { h, art: arm(who, s, e, h, kind, b.turn?.[i] ?? (kind === 'grip' && i && b.weapon != null ? 90 - b.weapon : Math.atan2(h[1] - e[1], h[0] - e[0]) * 180 / Math.PI), shine) }; }, back = hand(0, -4), front = hand(1, 5);
    const piece = (i, lit) => strip(cx + (i - 2) * w.cut.gap, cy + 4, b.strips[i] * w.cut.spread, w.cut.lengths[i], w.cut.width, b.bend, w, lit), leg = (x, a) => { const k = at(x, hipY, a[0], w.hip * 0.48), f = at(...k, a[1], w.hip * 0.52); return limb(x, hipY, ...k, 4, 2.7, w) + limb(...k, ...f, 2.8, 1.5, w) + g(foot(w), `translate(${n(f[0])} ${n(f[1])}) rotate(${a[2] ?? 0})`); };
    const head = inner => g(inner, `translate(${n(cx)} ${n(cy)}) rotate(${b.head})`), weapon = o.weapon === null || b.weapon == null ? '' : g(WEAPON[o.weapon ?? 'blade'](), `translate(${n(front.h[0])} ${n(front.h[1])}) rotate(${n(90 - b.weapon)})`);
    const flame = (o.glow === 0 ? '' : head(glow(-4, -34, 92, w.colour, o.glow ?? 0.3))) + head(fire(who, o.h ?? 1, { shape: o.flame, tongues: o.tongues, sparks: o.sparks })), face = head(mask(who, o.eyes)), body = piece(0, false) + piece(4, false) + leg(-3, b.legs[0]) + leg(4, b.legs[1]) + taper(cx, cy + 2, 0, hipY, 7.5, 6, INK) + piece(1, false) + piece(3, true) + piece(2, true) + back.art + weapon + front.art + g(cowl(w, w.cut.cowl), `translate(${n(cx)} ${n(cy)}) rotate(${n(b.lean * 0.92)})`) + head(p('M-7 -8H9L10 3H-9Z', INK));
    return o.only === 'flame' ? flame : o.only === 'mask' ? face : o.only === 'body' ? body : flame + body + face;
  }

  // How far the tip of a stretched hand is from the shoulder: the two parts of the arm and the hand.
  const REACH = 19 + 19 + 12;

  const api = { ROOTS, REACH, TONE, FIRE, MASK, HAND, POSE, EYES, fire, mask, arm, loose, player };
  root.LanternMask = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
