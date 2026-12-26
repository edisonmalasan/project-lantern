/* Project Lantern: the players with a mask, a living flame behind it, and one small glowing hand shape (decision 67).
   It uses the coats, legs and weapons of lantern-art.js and will replace the lamp heads there. The same measures: 100 is one unit
   in Unity, feet at 0,0, up is negative. A head's own 0,0 is the collar; everybody looks to the right. */
(function (root) {
  'use strict';
  const A = typeof module !== 'undefined' && module.exports ? require('./lantern-art.js') : root.LanternArt;
  const { WHO, POSES, WEAPON, C, at, n, line, path: p, group: g, dot, glow, linear, uid, limb, foot, taper, strip, cowl, smoke, PALE } = A, INK = C.ink;
  const st = w => `stroke="${INK}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;
  /** The outside line of style.md: thin on the lit turn, above and in front, and swelling below and behind. thin: how far it reaches there; heavy: how much more on the other side. */
  const inked = (d, thin = 1.9, heavy = 1.7) => p(d, INK, st(n(thin * 2))) + g(p(d, INK, st(n(thin * 2))), `translate(${n(-heavy * 0.62)} ${n(heavy * 0.78)})`);
  const blend = (a, b, t) => '#' + [1, 3, 5].map(i => Math.round(parseInt(a.slice(i, i + 2), 16) * (1 - t) + parseInt(b.slice(i, i + 2), 16) * t).toString(16).padStart(2, '0')).join('');

  // ---------------------------------------------------------------- Colours
  // flame: at the mask, the player's colour, the deeper tone of the tips. metal: the bright edge, then dark metal from light to shade.
  const TONE = {
    wick: { flame: ['#fff9e6', '#ffda72', '#cfb553', '#6e6538'], metal: ['#ffdc8a', '#554521', '#322710', '#18120a'], skin: '#ffd98a', shade: '#a87a24', hot: '#fffaf0' },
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
  /**
   * A tongue is a drawing that is turned and stretched round its root, never bent: so Unity can do the same with one picture.
   * It has STIRS drawings that take turns, which is what makes it burn. Everything below says where the drawing goes.
   * h: 1 at full health, 0.45 at the last flame. What stands out behind the mask shortens by that much, and grows thinner more slowly: the first BEHIND of a tongue is hidden by the mask.
   */
  const BEHIND = 23, STIRS = 3, SPREAD = [-3, 9, -13, 17], TURN = 0.8;
  const axis = t => { const [rx, ry] = t.spine[0], [ex, ey] = t.spine[t.spine.length - 1]; return { root: [rx, ry], full: Math.hypot(ex - rx, ey - ry), a: Math.atan2(ey - ry, ex - rx) * 180 / Math.PI }; };
  /** flow, the wind in the fire: [how much, 0 to 1; where to, in degrees: 180 is straight back, -90 up, 0 forward]. Fire that is blown back goes over the head, never under the chin. own: what this tongue does by itself: { turn, long }. */
  function leaning(t, i, h, flow, own = {}) {
    const { root, full, a } = axis(t); let turn = own.turn ?? 0; if (flow && flow[0]) { const up = d => ((d - 90) % 360 + 360) % 360; turn += (up(flow[1] + SPREAD[i]) - up(a)) * flow[0] * TURN; }
    const long = (BEHIND + (full - BEHIND) * h) / full * (own.long ?? 1); return { root, a, turn, full, long, wide: 0.5 + 0.5 * Math.min(1, long) };
  }
  const setAs = q => `translate(${n(q.root[0])} ${n(q.root[1])}) rotate(${n(q.a + q.turn)}) scale(${n(q.long)} ${n(q.wide)}) rotate(${n(-q.a)}) translate(${n(-q.root[0])} ${n(-q.root[1])})`;
  const placed = (q, [x, y]) => { const R = d => { const f = d * Math.PI / 180; return [Math.cos(f), Math.sin(f)]; }, [c, s] = R(-q.a), [C, S] = R(q.a + q.turn), u = x - q.root[0], v = y - q.root[1], X = (u * c - v * s) * q.long, Y = (u * s + v * c) * q.wide; return [q.root[0] + X * C - Y * S, q.root[1] + X * S + Y * C]; };
  /** One drawing of a tongue: stir 0 is the one of the sheets; in the others the middle of the flame has moved on and the tip has whipped. */
  const drawnTongues = {};
  function tongue(shape, i, stir = 0) {
    const key = shape + i + stir; if (drawnTongues[key]) return drawnTongues[key];
    const t = FIRE[shape][i], { full, a } = axis(t), last = t.spine.length - 1, side = [-Math.sin(a * Math.PI / 180), Math.cos(a * Math.PI / 180)], much = [0, 0.075, -0.06][stir] * full;
    const spine = t.spine.map((v, k) => { if (!k || !stir) return v; const u = k / last, w = much * Math.sin(u * 4.4 + stir * 1.9) * (0.45 + 0.55 * u); return [v[0] + side[0] * w, v[1] + side[1] * w]; });
    // Its dark side is the one that looks down or back. It begins above the root, so that round the mask all tongues are one light.
    const dark = -side[0] * 0.5 + side[1] * 0.85 > 0 ? 'r' : 'l';
    const body = [lick(spine, t.w, t.l, t.r)], lit = [litPart(spine, t.w, t.l, t.r, dark)];
    (t.fork ?? []).forEach(([u, sd, long, turn, wide], f) => {
      const [x, y, dx, dy] = onSpine(spine, Math.min(0.9, u + [0, 0.05, -0.04][stir])), k = long * [1, 0.86, 1.1][(stir + f) % 3], way = (b, d) => { const q = b * sd * Math.PI / 180; return [(dx * Math.cos(q) - dy * Math.sin(q)) * d, (dx * Math.sin(q) + dy * Math.cos(q)) * d]; }, one = way(turn, k * 0.45), two = way(turn * 1.35, k * 0.75), end = way(turn * 0.7, k * 1.05), branch = [[x - dx * 4, y - dy * 4], [x + one[0], y + one[1]], [x + two[0], y + two[1]], [x + end[0], y + end[1]]];
      body.push(lick(branch, wide, 1, 1, 8)); lit.push(litPart(branch, wide, 1, 1, dark, 8));
    });
    const upTo = q => (spine.length > 4 ? [0, 0.22, 0.44, 0.64] : [0, 0.25, 0.48, 0.68]).map(u => onSpine(spine, u * q).slice(0, 2));
    return drawnTongues[key] = { body: body.join(''), lit: lit.join(''), heart: lick(upTo(1), t.w * 0.5, dark === 'l' ? 0.6 : 1.1, dark === 'r' ? 0.6 : 1.1, 9), from: t.spine[0], long: full, sparks: t.sparks ?? [], points: [...body.join('').matchAll(/(-?[\d.]+) (-?[\d.]+)/g)].map(m => [+m[1], +m[2]]) };
  }
  /** The light part of a tongue: the whole of it at the root, then the dark side takes over from below. */
  function litPart(spine, w, l, r, dark, many = 11) {
    const L = [], R = [], end = 0.95; for (let i = 0; i <= many; i++) { const u = i / many * end, [x, y, dx, dy] = onSpine(spine, u), wide = w * (0.66 + 0.62 * Math.sin(Math.PI * Math.min(1, u * 1.5 + 0.06))) * (1 - u / end) ** 0.9 * (1 - u) ** 0.1, sway = 0.2 * Math.sin(u * 8.5), k = Math.min(1, Math.max(0, (u - 0.12) / 0.3)), shy = 1 - 1.05 * k * k * (3 - 2 * k); L.push([x + dy * wide * (l + sway) * (dark === 'l' ? shy : 0.96), y - dx * wide * (l + sway) * (dark === 'l' ? shy : 0.96)]); R.push([x - dy * wide * (r - sway) * (dark === 'r' ? shy : 0.96), y + dx * wide * (r - sway) * (dark === 'r' ? shy : 0.96)]); }
    const tip = L[many]; return `M${n(L[0][0])} ${n(L[0][1])}${smooth(L)}L${n(tip[0])} ${n(tip[1])}${smooth(R.reverse())}Z`;
  }
  /** The layers of a tongue at its place in the head: its line, and its three colours from the dark side to the heart. */
  const tongueLine = (shape, i, stir) => { const q = tongue(shape, i, stir); return p(q.body, INK, st(4.2)) + g(p(q.body, INK, st(4.2)), 'translate(-0.8 1.1)'); };
  function tongueFill(who, shape, i, stir) {
    const c = TONE[who].flame, q = tongue(shape, i, stir), id = uid('f'), ramp = [[0.2, c[1]], [0.4, c[2]], [0.98, c[3]]];
    return `<radialGradient id="${id}" gradientUnits="userSpaceOnUse" cx="${n(q.from[0])}" cy="${n(q.from[1])}" r="${n(q.long)}">${ramp.map(s => `<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="1"/>`).join('')}</radialGradient>` + p(q.body, `url(#${id})`) + p(q.lit, c[1]) + p(q.heart, blend(c[0], c[1], 0.18));
  }
  /** The one core of the fire: a pale light behind brow and temples that lies over all tongues, so that nobody sees where they meet. */
  const CORE = { wick: [0, 0, 1], reed: [-1, 1, 0.94], tallow: [0, 0, 1.1], glim: [-11, 6, 0.92] };
  const core = (who, shape = who) => { const id = uid('k'), [x, y, k] = CORE[shape], c = TONE[who].flame; return g(`<radialGradient id="${id}" gradientUnits="userSpaceOnUse" cx="1" cy="-26" r="25"><stop offset="0" stop-color="${c[0]}" stop-opacity="1"/><stop offset="0.6" stop-color="${c[0]}" stop-opacity="0.92"/><stop offset="1" stop-color="${c[1]}" stop-opacity="0"/></radialGradient>` + p('M-13 -14C-17 -24 -15 -34 -10 -40C-8 -38 -6 -40 -4 -47C1 -42 5 -44 7 -45C10 -39 13 -36 14 -31C16 -25 14 -18 12 -13C6 -4 -6 -4 -13 -14Z', `url(#${id})`), `translate(${x} ${y}) scale(${k})`); };
  const SPARK = 4.4, sparkOf = who => p(spark([0, 0, SPARK, 0]), INK, st(3.4)) + p(spark([0, 0, SPARK, 0]), TONE[who].flame[1]);
  /** The fire of a player: all dark outlines first, so that the tongues become one fire. shape: whose flame, if it is not their own. tongues: 3 on a weak PC. own: what each tongue does by itself, [{ turn, long, stir }]. loose: sparks that have left, [x, y, size, turn] in the head. */
  function fire(who, h = 1, { shape = who, tongues = 4, sparks = true, flow, own = [], loose } = {}) {
    const many = Math.min(tongues, FIRE[shape].length), set = Array.from({ length: many }, (_, i) => leaning(FIRE[shape][i], i, h, Array.isArray(flow?.[0]) ? flow[i] : flow, own[i])), all = set.map((q, i) => [setAs(q), own[i]?.stir ?? 0]);
    const off = loose ?? (sparks && h > 0.6 ? set.flatMap((q, i) => tongue(shape, i).sparks.map(([x, y, r, a]) => [...placed(q, [x, y]), r, a + q.turn])) : []);
    return off.map(([x, y, r, a]) => g(sparkOf(who), `translate(${n(x)} ${n(y)}) rotate(${n(a)}) scale(${n(r / SPARK)})`)).join('') + all.map(([m, v], i) => g(tongueLine(shape, i, v), m)).join('') + all.map((_, k) => { const i = many - 1 - k; return g(tongueFill(who, shape, i, all[i][1]), all[i][0]); }).join('') + g(core(who, shape), h < 1 ? `translate(1 -24) scale(${n(0.72 + 0.28 * h)}) translate(-1 24)` : '');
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
    wick: { d: 'M-16.5 -22C-16.5 -34.5 -7.5 -41.5 2.5 -41.5C12.5 -41.5 20 -34.5 19.8 -22C19.6 -11 12 -3 2.8 3C-6.4 -3 -16 -11 -16.5 -22Z', marks: c => [[-43, 9.6, 4.2], [0, 8.6, 5.2], [43, 9.6, 4.2]].map(([a, r, w]) => { const q = (x, y) => { const t = a * Math.PI / 180, X = 2 + (x * Math.cos(t) - y * Math.sin(t)), Y = -21.5 + x * Math.sin(t) + y * Math.cos(t); return `${n(X)} ${n(Y)}`; }; return p(`M${q(-w / 2, -19)}L${q(w / 2, -19)}L${q(w * 0.27, -r)}L${q(-w * 0.27, -r)}Z`, c); }).join('') },
    // Long and narrow, a point above and below.
    reed: { d: 'M-12.6 -27C-12 -38 -4 -46 2.9 -59C9.4 -46 16.8 -38 17.2 -27C17.6 -14 10 1 2.9 14C-4 1 -13 -14 -12.6 -27Z', marks: c => line('M2.9 -47V-33', c, 2.4) + line('M2.9 -1.5V5', c, 2.2) },
    tallow: { d: cog, marks: c => line('M-8.5 -31C-3 -33 8 -33 13.5 -31', c, 2.2) },
    // Half a mask: it covers brow and eyes and runs out in a short tip, straight back. Under the tip the fire shows, or it would be a hood. Below it the face is dark.
    glim: { d: 'M-11 -5.4C-15.4 -6.6 -17.6 -11.4 -21 -13.6C-24 -15.4 -27.4 -16.4 -31 -17C-25.4 -19.4 -21.4 -23 -18 -28.4C-13 -36.4 -5 -40.4 4 -40.2C14 -39.6 21.6 -33 21.4 -22C21.2 -12.6 18.4 -5 12.4 -3.6C8 -2.8 5 -4.6 3 -8.6C0.4 -4.4 -5 -3.6 -11 -5.4Z', marks: c => line('M-6.4 -33.6L-4.4 -29.4', c, 2.4) + line('M4 -35.8V-31', c, 2.4) }
  };
  // The light plane on the forehead of each mask, cut off hard above the eyes.
  const BROW_LIGHT = {
    wick: 'M-10.4 -27C-9.4 -34.4 -4 -38.6 2.6 -38.6C9.8 -38.6 15.4 -34 16.2 -26C12 -29.4 7.4 -28 3 -25.4C-1.4 -29 -6.4 -29.6 -10.4 -27Z',
    reed: 'M-7.4 -31C-5.6 -38.6 -0.6 -44.6 3 -53C7.6 -44 12.6 -38.6 13.8 -30C10 -32.4 6.4 -30.4 3.2 -26.6C0.4 -31 -3.6 -33 -7.4 -31Z',
    tallow: 'M-17 -26C-12.6 -31.4 -5.6 -34 2.6 -34C12 -34 19.6 -30.8 23 -24.4C16 -28 9 -27.4 3 -24.4C-3 -28.4 -10.4 -28.8 -17 -26Z',
    glim: 'M-14 -26.4C-10.4 -33.4 -4 -37 4 -37C12.4 -36.6 18 -31.6 18.4 -24.6C13.4 -28.4 8 -27.8 3.4 -25C-1.4 -28.8 -8 -29 -14 -26.4Z'
  };
  const EYE = 'M-3 0.6C-3 -3 -1.2 -5.6 1.4 -8.4C2.8 -5 3.5 -2.4 3.3 0.8C3.1 4 1.8 5.6 0 5.6C-1.9 5.6 -3 3.8 -3 0.6Z', EYES = { y: -14.6, x: [-3.9, 9.7] };
  // The other four pairs, for the right eye; the left one is its mirror. At rest an eye is a tall drop. Fierce is low and cut off aslant towards the nose, hurt the other way round, soft is half closed, wide is round.
  const LOOK = {
    wide: 'M0 -8.4C3.2 -8.4 4.7 -4.4 4.7 -0.6C4.7 3.8 2.8 6.6 0 6.6C-2.8 6.6 -4.7 3.8 -4.7 -0.6C-4.7 -4.4 -3.2 -8.4 0 -8.4Z',
    fierce: 'M-4.7 1.2L5.4 -5.8C6.4 -0.6 4.4 4.6 0.6 5.2C-2.4 5.6 -4.4 4 -4.7 1.2Z',
    soft: 'M-4.7 -3.6C-1.8 -2.4 1.8 -2.4 4.7 -3.6C5.3 2.6 3.2 6.6 0 6.6C-3.2 6.6 -5.3 2.6 -4.7 -3.6Z',
    hurt: 'M-4.2 -6.4L4.9 1.4C4.2 4.8 1.8 5.8 -0.6 5.4C-3.8 4.8 -5 -0.4 -4.2 -6.4Z'
  };
  const face = 'M-10.5 -17C-9 -4 -2 3.4 3.4 5C9.4 3.4 14 -4 15.6 -17Z';
  // The hole of an eye at its place in the mask, so that both holes look at the same ember.
  const moved = (x, k) => EYE.replace(/(-?[\d.]+) (-?[\d.]+)/g, (_, a, b) => `${n(x + a * k)} ${n(EYES.y + b * 1.15)}`);
  /** The plate alone. out: a Ghost's, with a pale thin edge. Two flat metals: the light one above and in front, the dark one below and round the eyes; one bright edge, broader where the light falls. */
  function plate(who, out, hue = who) {
    const m = MASK[who], M = TONE[hue].metal, rim = out ? PALE : M[0], hole = (x, s) => g(p(EYE, '#05070c'), `translate(${x} ${EYES.y}) scale(${s * 1.95} 1.62)`);
    return (who === 'glim' ? inked(face, 1.6, 1) + p(face, '#0a0f1c') : '') + inked(m.d, 2, 1.7) + g(p(m.d, rim, `stroke="${rim}" stroke-width="0.4"`), '', out ? 'opacity="0.7"' : '') + g(p(m.d, blend(M[2], M[3], 0.45), `stroke="${M[3]}" stroke-width="${out ? 2.2 : 0.6}"`), inset(who)) + (out ? '' : p(BROW_LIGHT[who], blend(M[1], M[2], 0.35))) + (out ? g(m.marks(PALE), '', 'opacity="0.35"') : m.marks(M[0]) + EYES.x.map((x, i) => hole(x, i ? 1 : -1)).join(''));
  }
  /** One pair of eyes, at its place in every mask: open, wide, fierce, soft, hurt, or out for a Ghost, which is dark with a coal in it; then ember says how strongly the ember behind shines through, 0 to 1. hue: whose colour. */
  function eyesOf(who, eyes = 'open', ember = 0, hue = who) {
    const w = WHO[hue], pair = (d, paint, extra) => EYES.x.map((x, i) => g(p(d, paint, extra), `translate(${x} ${EYES.y}) scale(${i ? 1 : -1} 1)`)).join(''), shine = () => EYES.x.map(x => glow(x, EYES.y, 8, w.colour, 0.5)).join('');
    if (eyes === 'out') return eyesOf(who, 'dark', 0, hue) + eyesOf(who, 'coal', ember, hue);
    if (eyes === 'dark') return EYES.x.map((x, i) => g(p(EYE, '#05070c'), `translate(${x} ${EYES.y}) scale(${(i ? 1 : -1) * 1.75} 1.5)`)).join('');
    if (eyes === 'coal') { const id = uid('m'); return `<radialGradient id="${id}" gradientUnits="userSpaceOnUse" cx="2.9" cy="-12" r="17"><stop offset="0" stop-color="${TONE[hue].flame[1]}" stop-opacity="${n(0.5 + 0.5 * ember)}"/><stop offset="1" stop-color="${TONE[hue].flame[3]}" stop-opacity="${n(0.3 + 0.5 * ember)}"/></radialGradient>` + EYES.x.map((x, i) => `<path d="${moved(x, i ? 1.2 : -1.2)}" fill="url(#${id})"/>`).join(''); }
    if (eyes !== 'open') return pair(LOOK[eyes], '#05070c', 'stroke="#05070c" stroke-width="5.4" stroke-linejoin="round"') + shine() + pair(LOOK[eyes], w.flame[0]);
    return shine() + EYES.x.map((x, i) => g(p(EYE, w.flame[0]), `translate(${x} ${EYES.y}) scale(${n((i ? 1 : -1) * 1.16 * (i ? 0.95 : 1))} 1.12)`)).join('');
  }
  const mask = (who, eyes = 'open', ember = 0, hue = who) => plate(who, eyes === 'out', hue) + eyesOf(who, eyes, ember, hue);
  // How much smaller the metal inside the bright edge is, so that the edge is about 2.4 wide all round.
  const inset = who => { const [cx, cy, sx, sy] = { wick: [1.7, -19, 0.862, 0.888], reed: [2.3, -21, 0.83, 0.905], tallow: [2.5, -18, 0.905, 0.87], glim: [0.4, -20.5, 0.905, 0.85] }[who]; return `translate(${n(cx - 0.5)} ${n(cy + 0.4)}) scale(${sx} ${sy}) translate(${-cx} ${-cy})`; };

  // ---------------------------------------------------------------- What is worn on the head
  // One brow plate in three widths. The middle of the brow and the two temples are at the same height in all masks. [middle, half the width]
  const WIDTH = { reed: ['narrow', 2.4, 13.4], wick: ['middle', 1.7, 16.4], glim: ['middle', 1.7, 16.4], tallow: ['wide', 2.5, 22.6] };
  function browPlate(who) {
    const [, cx, half] = WIDTH[who], x = k => n(cx + half * k), [id, def] = linear([[0, '#8d9aa0'], [0.5, '#5f6d75'], [1, '#39444c']], 0.3, 0, 0.6, 1);
    return def + p(`M${x(-1)} -30.4C${x(-0.62)} -36 ${x(-0.3)} -38.6 ${x(0)} -38.8C${x(0.3)} -38.6 ${x(0.62)} -36 ${x(1)} -30.4L${x(0.96)} -21.4L${x(0.76)} -25.4C${x(0.5)} -29.4 ${x(0.24)} -30.6 ${x(0)} -28.8C${x(-0.24)} -30.6 ${x(-0.5)} -29.4 ${x(-0.76)} -25.4L${x(-0.96)} -21.4Z`, `url(#${id})`, st(2)) + line(`M${x(-0.84)} -31C${x(-0.5)} -35.4 ${x(-0.24)} -37 ${x(0)} -37.1C${x(0.24)} -37 ${x(0.5)} -35.4 ${x(0.84)} -31`, '#c3ced0', 1.3) + [-0.74, 0.74].map(k => dot(x(k), -29.4, 1.3, '#d9b765')).join('');
  }
  /** One hat of an Outfit: soft felt, its tip sinks to the back, a feather fixed at the temple. It sits on the brow in front of the fire: 1.2 masks wide and 0.25 Blocks high at most. */
  function hat(who) {
    const box = { wick: [1.7, 18.2], reed: [2.4, 15], tallow: [2.5, 26.5], glim: [1.7, 19.6] }[who], cx = box[0], half = box[1] * 1.16, x = k => n(cx + half * k), [id, def] = linear([[0, '#7d8a5a'], [0.5, '#55633f'], [1, '#333f2a']], 0.35, 0, 0.6, 1);
    return def + p(`M${x(-0.58)} -35C${x(-0.7)} -44 ${x(-0.86)} -50 ${x(-0.92)} -54C${x(-0.7)} -60.6 ${x(-0.1)} -61.4 ${x(0.24)} -58C${x(0.5)} -54 ${x(0.58)} -45 ${x(0.62)} -35Z`, `url(#${id})`, st(2.4)) + line(`M${x(-0.7)} -53C${x(-0.4)} -50.6 ${x(-0.3)} -46 ${x(-0.32)} -43`, '#2c3724', 1.6) + p(`M${x(-0.62)} -41C${x(-0.2)} -39 ${x(0.3)} -39 ${x(0.62)} -41L${x(0.64)} -35.4C${x(0.3)} -33.4 ${x(-0.2)} -33.4 ${x(-0.6)} -35.4Z`, '#a98a4c') +
      p(`M${x(-1)} -34.4C${x(-0.5)} -38.6 ${x(0.5)} -38.6 ${x(1)} -34.4C${x(0.5)} -30.6 ${x(-0.5)} -30.6 ${x(-1)} -34.4Z`, `url(#${id})`, st(2.4)) + line(`M${x(-0.8)} -35C${x(-0.4)} -37 ${x(0.4)} -37 ${x(0.8)} -35`, '#a3b07c', 1.2) + p(`M${x(-0.52)} -37.4C${x(-0.74)} -44 ${x(-1.06)} -48 ${x(-1.36)} -49.4C${x(-1.34)} -44 ${x(-1)} -38.6 ${x(-0.52)} -37.4Z`, '#d6c79a', st(2));
  }

  // ---------------------------------------------------------------- Hands
  /** A loose end of thread: its dark edge first, or it is lost in front of snow. */
  const loose = d => line(d, INK, 5) + line(d, C.thread, 2.9) + line(d, C.threadCore, 1.6);
  const PALM = 'M-4.8 -3.2C-1.8 -6.4 5.8 -6 12 0.8C6.8 5.2 -1 6.4 -4.8 3.2Z', THUMB = 'M-1.6 2C2.6 3 5.4 5.4 6.6 9.6C2 9.2 -2.4 6.4 -4 2.6Z';
  const HAND = {
    open: t => inked(THUMB, 1.2, 0.6) + inked(PALM, 1.3, 1) + p(THUMB, blend(t.skin, t.shade, 0.55)) + p(PALM, t.skin) + p('M-3 -3C0 -5 5.4 -4.4 10 -0.2C5.6 0 0.6 -1.4 -3 -3Z', t.hot),
    pinch: t => { const under = 'M-2.6 2.4C-0.6 7.6 6.6 8 11 1.4C7 3 2.4 2 -1 -0.4Z'; return inked(under, 1.2, 0.6) + inked(PALM, 1.3, 1) + p(under, blend(t.skin, t.shade, 0.55)) + p(PALM, t.skin) + p('M-3 -3C0 -5 5.4 -4.4 10 -0.2C5.6 0 0.6 -1.4 -3 -3Z', t.hot) + loose('M11 1C21 -9 27 5 19 9C10 13 7 24 16 29C22 32 26 27 24 23'); },
    grip: t => { const fist = 'M-6.4 -3.6C-3.8 -7.4 4 -7.4 6.4 -3.6C7.8 -0.4 7 4.7 3.6 6.4C0.6 7.4 -3.6 7 -5.8 4.7C-7.7 2.1 -7.7 -1.3 -6.4 -3.6Z'; return inked(fist, 1.4, 1) + p(fist, t.skin) + p('M-6.6 0.6C-3 3.4 2.6 3.6 6.8 0C7 3.4 5.6 5.6 3.6 6.4C0.6 7.4 -3.6 7 -5.8 4.7C-6.5 3.6 -6.8 2 -6.6 0.6Z', blend(t.skin, t.shade, 0.6)) + p('M-5 -3.6C-2.6 -6.4 3 -6.4 5.2 -3.4C2 -2.6 -2 -2.6 -5 -3.6Z', t.hot); }
  };
  /** A slim dark arm that turns to fire towards the hand. */
  function arm(who, s, e, h, kind, turn, shine) {
    return upperArm(who, s, e) + foreArm(who, e, h) + glow(h[0], h[1], 19, WHO[who].colour, 0.75 * shine) + g(HAND[kind](TONE[who]), `translate(${n(h[0])} ${n(h[1])}) rotate(${n(turn)})`);
  }
  const part = (a, b, c, w) => line(`M${n(a[0])} ${n(a[1])}L${n(b[0])} ${n(b[1])}`, c, w);
  function upperArm(who, s, e) { return part(s, e, INK, 7) + part(s, e, '#10151f', 4.4); }
  function foreArm(who, e, h) { const t = TONE[who], id = uid('a'); return `<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="${n(e[0])}" y1="${n(e[1])}" x2="${n(h[0])}" y2="${n(h[1])}"><stop offset="0.1" stop-color="#10151f"/><stop offset="0.62" stop-color="${t.shade}"/><stop offset="1" stop-color="${t.skin}"/></linearGradient>` + part(e, h, INK, 7) + part(e, h, `url(#${id})`, 3.8); }

  // ---------------------------------------------------------------- Coat and blade
  const BEND = -4; // How much a panel is bent when it moves: always the same, because it is one picture.
  const neck = () => p('M-7 -8H9L10 3H-9Z', INK);
  /**
   * One panel of a coat, hinged at the collar. Cut and size as in lantern-art.js. Two flat cloths and no line between them: the back half of each panel lies in a shadow nearly as dark as the ink,
   * so the shadows of neighbours run together into one dark. rank: 0 at the back, 1 in the middle, 2 in front.
   */
  function panel(angle, length, bend, w, rank) {
    const k = w.cut, half = k.width / 2, q = (a, b) => `${n(a * half + bend * b * b)} ${n(b * length)}`, wide = b => k.top + (k.end - k.top) * b, hem = (b, e) => `C${q(-e * 0.3, b + k.slant * 0.1)} ${q(e * 0.3, b + k.slant * 0.5)} ${q(e, b + k.slant)}`;
    const d = `M${q(-k.top, -0.06)}C${q(-k.top - 0.1, 0.2)} ${q(-k.middle, 0.5)} ${q(-k.end, 0.98 - k.slant)}${hem(1 - k.slant * 0.8, k.end)}C${q(k.middle, 0.5)} ${q(k.top + 0.1, 0.2)} ${q(k.top, -0.06)}Z`, deep = blend(w.cloak[0], INK, 0.35), cloth = rank ? w.cloak[1] : blend(w.cloak[0], w.cloak[1], 0.3), light = blend(w.cloak[1], w.cloak[2], rank === 2 ? 0.42 : 0.22);
    // The shadow: from the collar down, its edge running out to a fold at the hem.
    const shadow = `M${q(-k.top, -0.06)}C${q(-k.top - 0.1, 0.2)} ${q(-k.middle, 0.5)} ${q(-k.end, 0.98 - k.slant)}C${q(-k.end * 0.7, 0.985 - k.slant * 0.85)} ${q(-0.4, 0.985 - k.slant * 0.7)} ${q(-0.2, 0.985 - k.slant * 0.55)}C${q(-0.34, 0.7)} ${q(0.02, 0.5)} ${q(k.top * 0.9, 0.12)}L${q(k.top, -0.06)}Z`;
    const plane = `M${q(wide(0.4) * 0.86, 0.4)}C${q(k.end * 0.6, 0.62)} ${q(k.end * 0.36, 0.8)} ${q(k.end * 0.3, 0.955)}C${q(k.end * 0.5, 0.96)} ${q(k.end * 0.7, 0.975)} ${q(k.end * 0.9, 0.985)}C${q(k.end * 0.92, 0.8)} ${q(k.end * 0.9, 0.6)} ${q(wide(0.4) * 0.86, 0.4)}Z`;
    return g(inked(d, 1.2, rank ? 1.1 : 1.6) + p(d, cloth) + (rank ? p(plane, light) : '') + p(shadow, deep) + (rank === 2 ? line(`M${q(-0.05, 0.985 - k.slant * 0.45)}C${q(0.3, 0.965)} ${q(0.5, 0.97)} ${q(k.end * 0.9, 0.972)}`, blend(w.cloak[2], w.line, 0.35), 1.5) : ''), `rotate(${n(-angle)})`);
  }
  /** The shoulders: one shape with three tails, one light plane in front and one dark that begins with the hard shadow under the mask. */
  function cape(w) {
    const h = w.cut.cowl, x = v => n(v * h), d = `M${x(-0.6)} -3C${x(-0.92)} 2 ${x(-1.06)} 9 ${x(-1.14)} 18L${x(-0.7)} 22L${x(-0.6)} 20.6L${x(0.02)} 25L${x(0.62)} 20.6L${x(0.72)} 22L${x(1.14)} 18C${x(1.06)} 9 ${x(0.92)} 2 ${x(0.6)} -3Z`;
    return inked(d, 1.7, 1.5) + p(d, blend(w.cloak[1], w.cloak[2], 0.5)) + p(`M${x(-0.6)} -3C${x(-0.92)} 2 ${x(-1.06)} 9 ${x(-1.14)} 18L${x(-0.7)} 22L${x(-0.6)} 20.6L${x(-0.1)} 24.2C${x(-0.2)} 17 ${x(-0.16)} 12 ${x(0)} 8.4C${x(0.3)} 9.4 ${x(0.62)} 7 ${x(0.86)} 2.6L${x(0.6)} -3Z`, blend(w.cloak[1], w.cloak[0], 0.55)) + p(`M${x(0.56)} 20.8C${x(0.46)} 16 ${x(0.5)} 12 ${x(0.62)} 9C${x(0.62)} 13 ${x(0.66)} 17 ${x(0.76)} 21.4Z`, blend(w.cloak[1], w.cloak[0], 0.55)) +
      line(`M${x(0.1)} 24L${x(0.52)} 20.9`, blend(w.cloak[2], w.line, 0.55), 1.5) + line(`M${x(0.8)} 20.7L${x(1.08)} 18`, blend(w.cloak[2], w.line, 0.55), 1.5);
  }
  /** The hour hand of a tower clock as a blade: broad all the way, its long back straight, its tip cut aslant. Two bronzes, one cut along the middle, one light edge. As long as the old one: 74.6 from the fist. */
  function blade() {
    const steel = 'M14 -5.6L22 -9.4L57 -11.6L74.6 1.4L52 8.8L22 7.8L14 5.2Z';
    return inked('M-6 -2.4H16V2.4H-6Z', 0.6, 0.4) + dot(-10, 0, 6.6, INK) + dot(-10, -0.4, 4.4, '#8a7443') + p('M-13.6 -1.4C-13 -4.4 -8.4 -5.6 -6.4 -2.6C-9 -3 -11.4 -2.6 -13.6 -1.4Z', '#d9bd7c') + inked(steel, 1.6, 1.4) + p(steel, '#a98f55') + p('M14 0.6L72 1.7L52 8.8L22 7.8L14 5.2Z', '#54462f') + p('M22 -9.4L57 -11.6L74.6 1.4L56.4 -7.8L23 -6.4Z', '#efd79b') + line('M25 0.4L50 0.8', INK, 2) + inked('M11 -10.4L16.4 -11.4L17.6 10.2L12 9.4Z', 1.1, 0.7) + p('M11 -10.4L16.4 -11.4L17.6 10.2L12 9.4Z', '#6f5b36') + p('M11 -10.4L16.4 -11.4L16.8 -3L11.5 -2.6Z', '#c0a468');
  }

  // ---------------------------------------------------------------- The whole figure
  // The poses of lantern-art.js with what is new: where the head looks, the hands, the eyes, and the wind in the fire (see blown). duck: how much of its height the fire has in this pose.
  // flat: the coat lies as said here, for a short and a long one alike.
  // legs: false: the feet stand on the ground at these two places and the knees find themselves. crouch below 1 is a part of the leg.
  const pose = (name, more) => ({ ...POSES[name], hands: ['open', 'grip'], ...more });
  const POSE = {
    idle: { ...POSES.idle, arms: [[-52, -100], [36, 66]], hands: ['pinch', 'grip'], turn: [-166, null] },
    // The open hand trails above the blade, with coat between the two.
    run: pose('run', { arms: [[-90, -94], POSES.run.arms[1]], head: 6, flow: [0.62, 192] }),
    jump: pose('jump', { head: -6, flow: [0.3, 170] }),
    fall: pose('fall', { head: 7, eyes: 'wide', flow: [0.55, -98] }),
    dash: pose('dash', { head: 12, eyes: 'fierce', flow: [0.9, 186] }),
    attack: pose('attack', { head: 8, eyes: 'fierce', flow: [0.45, 200] }),
    downhit: pose('downhit', { head: 14, eyes: 'fierce', flow: [0.5, -104] }),
    // The raised fist is beside the face, never behind it: the thread begins there.
    swing: pose('swing', { arms: [[96, 120], POSES.swing.arms[1]], head: -8, hands: ['grip', 'grip'], flow: [0.5, 186] }),
    heal: pose('heal', { head: 9, hands: ['open', 'open'], eyes: 'soft' }),
    // The open hand flies out in front of the coat's back; forward it would be behind the mask.
    hurt: pose('hurt', { arms: [[-64, -96], POSES.hurt.arms[1]], head: -16, hands: ['open', 'grip'], eyes: 'hurt', duck: 0.6, flow: [0.3, -30] }),
    // In a gap 1 Block high: bent forward, the face in front, coat, weapon and fire behind.
    bent: { lean: 66, head: 9, crouch: 0.3, legs: false, feet: [-19, 21], arms: [[58, 84], [-34, -70]], hands: ['open', 'grip'], weapon: -88, strips: [-82, -77, -72, -66, -60], flat: true, bend: -4, flow: [0.92, 184] }
  };
  /** The two angles of a leg whose foot stands at fx, dy below the hip. The knee points forward. */
  function knee(x, dy, fx, a, b) { const far = Math.min(a + b - 0.01, Math.hypot(fx - x, dy)), to = Math.atan2(fx - x, dy), in1 = Math.acos((a * a + far * far - b * b) / (2 * a * far)), one = to + in1, k = [x + Math.sin(one) * a, Math.cos(one) * a], two = Math.atan2(fx - k[0], dy - k[1]); return [one * 180 / Math.PI, two * 180 / Math.PI, 0]; }
  /** The highest point of a flame above the feet, in the units of the drawing, if the collar is at cy and the head turned by turn. */
  function topOf(shape, h, flow, turn, cx, cy, tongues = 4, own = []) { const s = Math.sin(turn * Math.PI / 180), c = Math.cos(turn * Math.PI / 180); let top = -1e9; FIRE[shape].slice(0, tongues).forEach((t, i) => { const q = leaning(t, i, h, Array.isArray(flow?.[0]) ? flow[i] : flow, own[i]); for (const v of tongue(shape, i, own[i]?.stir ?? 0).points) { const [X, Y] = placed(q, v); top = Math.max(top, -(cy + X * s + Y * c)); } }); return top; }
  /** How far it has ducked, 0 to 1: its height and its wind then. */
  const ducked = (h, [f, to], turn, e) => { to = ((to - 90) % 360 + 360) % 360 + 90; return { h: h - e * Math.max(0, h - 0.45), flow: [f + e * Math.max(0, 0.8 - f), to + (186 - turn - to) * e] }; };
  /** The fire under a roof: it grows shorter, down to 0.45, and leans back at the same time, only as far as it must. Gives its height, its wind, and whether it fits. */
  function under(shape, h, flow, turn, cx, cy, roof, tongues = 4) {
    for (let k = 0; ; k += 0.05) { const e = Math.min(1, k), { h: at, flow: wind } = ducked(h, flow ?? [0, 186], turn, e), top = topOf(shape, at, wind, turn, cx, cy, tongues); if (top + 2 <= roof || e >= 1) return { h: at, flow: wind, top, fits: top + 2 <= roof }; }
  }
  /** who, hue (whose colour, if not their own), pose, h: how high the flame is, from 0.45 to 1. roof: how high above the feet solid rock begins, in the units of the drawing. worn: 'plate' or 'hat'. weapon: its name, or null. flame, tongues, sparks: see fire. glow: how strong the soft light round it is: 0.3 in the dark, a quarter of that by day. only: 'flame', 'mask', or 'body' for one of the three. */
  function player(o) {
    const who = o.who, hue = o.hue ?? who, w = { ...WHO[hue], cut: WHO[who].cut, hip: WHO[who].hip, body: WHO[who].body }, b = typeof o.pose === 'object' ? o.pose : POSE[o.pose ?? 'idle'], shine = (o.glow ?? 0.3) / 0.3, hipY = -(w.hip + (b.lift ?? 0) - (b.crouch < 1 ? b.crouch * w.hip : b.crouch ?? 0)), [cx, cy] = at(0, hipY, 180 - b.lean, w.body), [sx, sy] = at(0, hipY, 180 - b.lean, w.body - 7);
    const hand = (i, dx) => { const s = [sx + dx, sy], e = at(...s, b.arms[i][0], 19), h = at(...e, b.arms[i][1], 19), kind = b.hands[i]; return { h, art: arm(hue, s, e, h, kind, b.turn?.[i] ?? (kind === 'grip' && i && b.weapon != null ? 90 - b.weapon : Math.atan2(h[1] - e[1], h[0] - e[0]) * 180 / Math.PI), shine) }; }, back = hand(0, -4), front = hand(1, 5);
    const piece = (i, rank) => g(panel(b.strips[i] * (b.flat ? 1 : w.cut.spread), w.cut.lengths[i], b.bend, w, rank), `translate(${n(cx + (i - 2) * w.cut.gap)} ${n(cy + 4)})`), leg = (x, a) => { const k = at(x, hipY, a[0], w.hip * 0.48), f = at(...k, a[1], w.hip * 0.52); return limb(x, hipY, ...k, 4, 2.7, w) + limb(...k, ...f, 2.8, 1.5, w) + g(foot(w), `translate(${n(f[0])} ${n(f[1])}) rotate(${a[2] ?? 0})`); };
    const legs = b.legs || [-3, 4].map((x, i) => knee(x, -hipY, b.feet[i], w.hip * 0.48, w.hip * 0.52));
    let high = (o.h ?? 1) * (b.duck ?? 1), one = q => [q[0], q[1] - b.head], flow = b.flow && (Array.isArray(b.flow[0]) ? b.flow.map(one) : one(b.flow)); if (b.duck) high = Math.max(0.45, high); if (o.roof) ({ h: high, flow } = under(o.flame ?? who, high, flow, b.head, cx, cy, o.roof, o.tongues));
    const head = inner => g(inner, `translate(${n(cx)} ${n(cy)}) rotate(${b.head})`), weapon = o.weapon === null || b.weapon == null ? '' : g(o.weapon && o.weapon !== 'blade' ? WEAPON[o.weapon]() : blade(), `translate(${n(front.h[0])} ${n(front.h[1])}) rotate(${n(90 - b.weapon)})`);
    const flame = (o.glow === 0 ? '' : head(glow(-4, -34, 92, w.colour, o.glow ?? 0.3))) + head(fire(hue, high, { shape: o.flame ?? who, tongues: o.tongues, sparks: o.sparks, flow, own: b.own, loose: b.loose })), face = head(mask(who, o.eyes ?? b.eyes, 0, hue) + (o.worn === 'plate' ? browPlate(who) : o.worn === 'hat' ? hat(who) : '')), body = piece(0, 0) + piece(4, 0) + leg(-3, legs[0]) + leg(4, legs[1]) + taper(cx, cy + 2, 0, hipY, 7.5, 6, INK) + piece(1, 1) + piece(3, 1) + piece(2, 2) + back.art + weapon + front.art + g(cape(w), `translate(${n(cx)} ${n(cy)}) rotate(${n(b.lean * 0.92)})`) + head(neck());
    return o.only === 'flame' ? flame : o.only === 'mask' ? face : o.only === 'body' ? body : flame + body + face;
  }

  /** Smoke is two flat shapes: a dark breath, without which a Ghost has no body in front of snow, and one pale wisp in it. */
  const smokeOf = i => { const [l, w] = [[64, 21], [86, 27], [58, 19]][i], q = (x, y) => `${n(x * w)} ${n(y * l)}`, shape = k => `M${q(-0.5 * k, -0.03)}C${q(-0.66 * k, 0.2)} ${q(-0.2 * k, 0.42)} ${q(-0.34 * k, 0.6)}C${q(-0.44 * k, 0.76)} ${q(0, 0.86)} ${q(0.12, k)}C${q(0.04, 0.84 * k)} ${q(0.5 * k, 0.74 * k)} ${q(0.36 * k, 0.54)}C${q(0.24 * k, 0.36)} ${q(0.66 * k, 0.2)} ${q(0.5 * k, -0.03)}Z`; return [shape(1), shape(0.62)]; };
  const smokeInk = i => p(smokeOf(i)[0], '#33475a', 'opacity="0.55"'), smokePale = i => p(smokeOf(i)[1], PALE, 'opacity="0.55"');
  /** What is left over the mask of a Ghost: its fire's outline in smoke, all tongues one shape, half as high. */
  const vapour = (shape, i, layer) => p(tongue(shape, i)[layer ? 'lit' : 'body'], layer ? PALE : '#33475a', `opacity="${layer ? 0.5 : 0.55}"`);
  /** A Ghost: the mask with its fire out. Its own 0,0 is the collar. revive: 0 to 1; the fire burns up from the mask outwards, and the eyes light last, at 1. flow: the wind. head: how it is turned. only: 'fire' for what lies behind the mask, 'mask' for the rest. */
  function ghost(o) {
    const who = o.who, w = WHO[who], back = o.revive ?? 0, strips = o.strips ?? [-14, 2, 16], size = (1 + 1.4 * back) * (o.beat ?? 1), shape = o.flame ?? who, flow = o.flow ?? [0.12, 190], over = art => o.head ? g(art, `rotate(${n(o.head)})`) : art;
    const wisps = f => [0, 2, 1].map(i => g(f(i), `translate(${(i - 1) * 7} -4) rotate(${n(-strips[i])})`, `opacity="${n(1 - 0.35 * back)}"`)).join(''), steam = l => FIRE[shape].map((t, i) => g(vapour(shape, i, l), setAs(leaning(t, i, 0.5, Array.isArray(flow[0]) ? flow[i] : flow, o.own?.[i])))).join('');
    const behind = glow(0, -20, 78, PALE, 0.2 * (1 - back)) + wisps(smokeInk) + wisps(smokePale) + over((back < 1 ? g(steam(0) + steam(1), '', `opacity="${n(1 - back)}"`) : '') + (back ? glow(0, -26, 60 + 30 * back, w.colour, 0.3 * back) + fire(who, back, { shape, sparks: false, flow, own: o.own }) : '') + glow(2.9, -14, 26 * size, w.colour, 0.55) + dot(2.9, -13, 5 * size, w.flame[1]));
    const front = over(mask(who, back >= 1 ? 'open' : 'out', back)); return o.only === 'fire' ? behind : o.only === 'mask' ? front : behind + front;
  }
  /** Hand: the middle of a hand, where your own thread begins, from the feet, in the units of the drawing, down is positive. which: 0 the back one, 1 the one with the weapon. */
  function handAt(who, b, which = 0) { const w = WHO[who], hipY = -(w.hip + (b.lift ?? 0) - (b.crouch < 1 ? b.crouch * w.hip : b.crouch ?? 0)), [sx, sy] = at(0, hipY, 180 - b.lean, w.body - 7); return at(...at(sx + [-4, 5][which], sy, b.arms[which][0], 19), b.arms[which][1], 19); }
  /** Where the collar is, from the feet: a head's own 0,0. */
  const headAt = (who, b) => { const w = WHO[who]; return at(0, -(w.hip + (b.lift ?? 0) - (b.crouch < 1 ? b.crouch * w.hip : b.crouch ?? 0)), 180 - b.lean, w.body); };
  /** Where the tips of both hands are in a pose, from the middle of the body, forward and up, in the units of the drawing. */
  function handsOf(who, name) {
    const w = WHO[who], b = typeof name === 'object' ? name : POSE[name], hipY = -(w.hip + (b.lift ?? 0) - (b.crouch < 1 ? b.crouch * w.hip : b.crouch ?? 0)), [sx, sy] = at(0, hipY, 180 - b.lean, w.body - 7); return { shoulder: [sx, -sy], hands: [-4, 5].map((dx, i) => { const e = at(sx + dx, sy, b.arms[i][0], 19), h = at(...e, b.arms[i][1], 19), long = Math.hypot(h[0] - e[0], h[1] - e[1]); return [h[0] + (h[0] - e[0]) / long * 12, -(h[1] + (h[1] - e[1]) / long * 12)]; }) };
  }

  // How far the tip of a stretched hand is from the shoulder: the two parts of the arm and the hand.
  const REACH = 19 + 19 + 12;

  // ---------------------------------------------------------------- In a scene
  const put = (o, art) => { const s = o.scale ?? 1; return g(art, `translate(${n(o.x ?? 0)} ${n(o.y ?? 0)}) scale(${o.flip ? -s : s} ${s})`); }, poseOf = o => typeof o.pose === 'object' ? o.pose : POSE[o.pose ?? 'idle'];
  /** A player somewhere: what `player` takes, and x, y, scale, flip. With a named pose, time lets the fire burn. A pose of MaskPuppet brings its own fire. */
  function spirit(o) {
    const b = poseOf(o), t = o.time, own = t === undefined || b.own ? b.own : [0, 1, 2, 3].map(i => ({ stir: Math.floor(t * 9 + [0, 1.1, 2.2, 0.6][i]) % STIRS, turn: 4 * Math.sin(t * 6 + i * 1.7) })); return put(o, player({ ...o, pose: { ...b, own }, h: o.h ?? b.h }));
  }
  /** A Ghost somewhere: what `ghost` takes, and x, y, scale, flip. x, y is its collar. */
  const floating = o => put(o, ghost(o));
  /** Where your own thread begins, and where a friend's takes hold of you. */
  const inScene = (o, [x, y]) => { const s = o.scale ?? 1; return [(o.x ?? 0) + x * s * (o.flip ? -1 : 1), (o.y ?? 0) + y * s]; }, handIn = o => inScene(o, handAt(o.who, poseOf(o))), heartIn = o => { const b = poseOf(o), w = WHO[o.who], c = b.crouch ?? 0; return inScene(o, at(0, -(w.hip + (b.lift ?? 0) - (c < 1 ? c * w.hip : c)), 180 - b.lean, w.body * 0.62)); };

  const api = { spirit, floating, handIn, heartIn, ROOTS, REACH, TONE, FIRE, STIRS, SPREAD, MASK, HAND, POSE, EYES, LOOK, WIDTH, PALE, fire, tongue, tongueLine, tongueFill, core, sparkOf, leaning, setAs, placed, mask, plate, eyesOf, browPlate, hat, arm, upperArm, foreArm, loose, BEND, neck, panel, cape, blade, SPARK, smokeInk, smokePale, vapour, player, ghost, headAt, handAt, handsOf, knee, ducked, under, topOf };
  root.LanternMask = api;
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis);
