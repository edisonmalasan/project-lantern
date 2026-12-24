// How the parts of the Hill Ram lie and move. Blocks, y down, from the spot on the ground under its middle; it looks to the right. Turns in degrees, clockwise.
const rad = a => a * Math.PI / 180, turnBy = ([u, v], a) => [u * Math.cos(rad(a)) - v * Math.sin(rad(a)), u * Math.sin(rad(a)) + v * Math.cos(rad(a))];
/** A place of the master in Blocks. */
export const place = (x, y) => [(x - 530) / 312, (y - 1201) / 312];
const J = Object.fromEntries(Object.entries({ body: [450, 1000], collar: [650, 850], 'sod-1': [520, 900], 'sod-2': [680, 905], neck: [735, 880], eye: [799, 866], fringe: [760, 762], tail: [246, 832], trunk: [352, 715], 'leaves-1': [342, 424], 'leaves-2': [450, 395], 'leaves-3': [512, 486], nest: [478, 520], bench: [463, 706], daisy: [537, 710] }).map(([k, v]) => [k, place(...v)]));
const ACORNS = [[640, 738], [694, 758], [749, 770]].map(v => place(...v));
export const LEGS = [{ kind: 'back', x: 378, far: true }, { kind: 'front', x: 740, far: true }, { kind: 'back', x: 205 }, { kind: 'front', x: 555 }];
const HIP = place(0, 1035)[1], KNEE = place(0, 1115)[1], FAR = 0.66;
/**
 * sink: how far the body is lower. tilt: its turn. head, collar, fringe, tail, oak: turns. leaves: turns of the three clumps. acorns: turns.
 * legs: [upper, lower, x, y] for each of LEGS: its two turns, and how far the foot is moved. A foot that is turned stands on its edge. sods: how many are left. birds: { on: 'nest' } or { x, y, turn, pose }. folded: it lies down. glow: how strong the danger is, drawn by code. fallen: what lies on the ground.
 */
export function ram({ x = 0, sink = 0, tilt = 0, head = 0, headX = 0, headY = 0, fringe = 0, tail = 0, oak = 0, leaves = [0, 0, 0], acorns = [0, 0, 0], legs = [], sods = 2, birds = [], daisy = 0, folded = false, glow = 0, fallen = [] } = {}) {
  const out = [], put = (name, [u, v], turn = 0, more = {}) => out.push({ name, x: +(u + x).toFixed(4), y: +v.toFixed(4), turn: +turn.toFixed(2), ...more }), body = ([u, v]) => { const q = turnBy([u - J.body[0], v - J.body[1]], tilt); return [J.body[0] + q[0], J.body[1] + q[1] + sink]; };
  const neck = body(J.neck).map((v, k) => v + (k ? headY : headX)), onHead = p => { const q = turnBy([p[0] - J.neck[0], p[1] - J.neck[1]], tilt + head); return [neck[0] + q[0], neck[1] + q[1]]; }, H = tilt + head;
  const root = body(J.trunk), onOak = p => { const q = turnBy([p[0] - J.trunk[0], p[1] - J.trunk[1]], tilt + oak); return [root[0] + q[0], root[1] + q[1]]; }, O = tilt + oak;
  put('tail', body(J.tail), tilt + tail);
  if (!folded) LEGS.forEach((l, i) => { const [upper = 0, lower = 0, dx = 0, dy = 0] = legs[i] ?? [], foot = [place(l.x, 0)[0] + dx, dy - 0.15 * Math.abs(Math.sin(rad(lower)))], up = turnBy([0, KNEE], lower), knee = [foot[0] + up[0], foot[1] + up[1]], hip = turnBy([0, HIP - KNEE], upper), more = l.far ? { light: FAR } : {}; put(l.kind + '-upper', [knee[0] + hip[0], knee[1] + hip[1]], upper, more); put(l.kind + '-lower', knee, lower, more); });
  const C = tilt + head * 0.4, ruff = body(J.collar).map((v, k) => v + (k ? headY : headX) * 0.5), glowing = glow ? [['horn-glow', { much: glow }]] : [];
  if (folded) { put('head', neck, H); put('horn', body(J.neck).map((v, k) => v + (k ? 0.62 : -0.47)), tilt + 8); } // Lying down, head and horn are behind the hill: what is seen of the horn is an old root.
  put('collar-back', ruff, C); if (!folded) { for (const [n, more] of glowing) put(n, neck, H, more); put('horn-far', neck, H, { light: 0.72 }); if (glow) put('horn-far-hot', neck, H, { much: glow, light: 0.8 }); put('head', neck, H); } put('body', body(J.body), tilt);
  if (sods > 1) put('sod-1', body(J['sod-1']), tilt); if (sods > 0) put('sod-2', body(J['sod-2']), tilt);
  put('leaves-2', onOak(J['leaves-2']), O + leaves[1]); put('trunk', root, O); put('leaves-1', onOak(J['leaves-1']), O + leaves[0]); put('leaves-3', onOak(J['leaves-3']), O + leaves[2]);
  for (const b of birds) if (b.on === 'nest') put('bird-sits', onOak([J.nest[0] + b.x, J.nest[1] + b.y]), O, b.sx ? { sx: b.sx } : {}); put('nest', onOak(J.nest), O);
  put('bench', body(J.bench), tilt); put('daisy', body(J.daisy), tilt + daisy); put('collar', ruff, C);
  if (folded) put('fringe', body(J.fringe).map((v, k) => v + (k ? 0.47 : -0.13)), tilt + fringe); else { put('eye', onHead(J.eye), H); put('horn', neck, H); if (glow) put('horn-hot', neck, H, { much: glow }); put('fringe', onHead(J.fringe), H + fringe); ACORNS.slice(0, acorns.length).forEach((p, i) => put('acorn', onHead(p), acorns[i])); }
  for (const b of birds) if (b.on !== 'nest') put('bird-' + (b.pose ?? 'sits'), [b.x, b.y], b.turn ?? 0, b.sx ? { sx: b.sx } : {});
  for (const f of fallen) put(f.name, [f.x, f.y], f.turn ?? 0);
  return out;
}

const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v, ease = t => { t = clamp(t); return t * t * (3 - 2 * t); };
/** A leg whose foot is dx before its hip and dy over the ground. The upper stone turns more than the lower one, so the sole stays nearly flat. The hip slides a little; the grass hides it. */
export const step = (dx, up = 0, bend = 0) => [clamp(-dx * 125, -35, 35) - bend, clamp(-dx * 45, -14, 14) + bend * 0.9, dx, -up];
/** Where a foot is in its step. t: 0 to 1, of that `stand` of it on the ground, where it goes back as fast as the ram goes on. */
const foot = (t, half, stand, high) => { t = ((t % 1) + 1) % 1; if (t < stand) return step(half - 2 * half * t / stand); const u = (t - stand) / (1 - stand), s = ease(u); return step(-half + 2 * half * s, high * Math.sin(Math.PI * u), 16 * Math.min(1, high / 0.09) * Math.sin(Math.PI * u)); };
export const WALK = { speed: 0.9, half: 0.25, stand: 0.66 }; WALK.time = 2 * WALK.half / WALK.stand / WALK.speed; // Its feet do not slide: this follows from how far such short legs reach.
export const TROT = { speed: 3, half: 0.29, stand: 0.4 }; TROT.time = 2 * TROT.half / TROT.stand / TROT.speed;
const mid = (p, q, m) => p + (q - p) * m;
/**
 * m: 0 is the walk, 1 the trot, between them it changes over. u: how many rounds of the legs are done. much: 0 to 1, how long its steps are.
 * Walk: far hind leg, far front leg, near hind leg, near front leg, one after the other. Trot: always two together, a hind leg and the front leg of the other side.
 * The body drops on each foot that comes down and gets up slowly.
 */
export function gait(u, m = 0, much = 1) {
  const order = [0.5, mid(0.75, 1, m), 0, mid(0.25, 0.5, m)], half = mid(WALK.half, TROT.half, m), legs = order.map(o => foot(u + o, half * much, mid(WALK.stand, TROT.stand, m), mid(0.09, 0.12, m) * much)); let sink = 0, tilt = 0;
  order.forEach((o, i) => { const since = ((u + o) % 1 + 1) % 1, drop = Math.min(1, since / mid(0.05, 0.1, m)) * Math.exp(-Math.max(0, since - mid(0.05, 0.1, m)) * 7); sink += mid(0.062, 0.05, m) * drop; tilt += (i % 2 ? 1.5 : -1.3) * drop; });
  return { legs, sink: 0.012 + sink * much, tilt: tilt * much + 1.2 * m * much, head: 3 + (2.6 * Math.sin(u * Math.PI * 4 + 0.6) + 5 * m) * much };
}
export const walk = (t, much = 1) => gait(t / WALK.time, 0, much), trot = (t, much = 1) => gait(t / TROT.time, 1, much);
/** The warning lasts 0.7 s. Birds first, then the head, then a front leg that scratches twice. */
export function warn(t) {
  const down = ease((t - 0.12) / 0.26), k = clamp((t - 0.26) / 0.44) * 2, s = k % 1, on = t > 0.26 && t < 0.7, scratch = !on ? 0 : s < 0.35 ? ease(s / 0.35) : 1 - 1 * ease((s - 0.35) / 0.65);
  return { head: 3 + 31 * down, headY: 0.06 * down, headX: 0.02 * down, sink: 0.012 + 0.045 * down, tilt: 3 * down, glow: ease(t / 0.18), legs: [step(-0.07 * down), step(0.04 * down), step(-0.09 * down), on ? step((0.02 + 0.2 * scratch - 0.1 * (1 - scratch)) * ease((t - 0.26) / 0.06), s < 0.35 ? 0.1 * Math.sin(Math.PI * s / 0.35) : 0, s < 0.35 ? 14 * Math.sin(Math.PI * s / 0.35) : 0) : step(0)] };
}
/** t: seconds since the start, v: how fast it is, out of 1. A gallop: hind legs together, front legs together. */
export function rush(t, v = 1) {
  const u = t / 0.27, legs = [0.08, 0.55, 0, 0.47].map(o => foot(u + o, 0.29, 0.4, 0.15)), b = Math.sin(u * Math.PI * 2);
  return { head: 34 - 2 * b, headY: 0.06, headX: 0.04, sink: 0.05 - 0.035 * b, tilt: 3 + 2.4 * Math.cos(u * Math.PI * 2), glow: 1, legs, oak: -9 * v, leaves: [-13 * v, -9 * v, -11 * v], tail: -24 * v, fringe: -13 * v, acorns: [38 * v, 34 * v, 41 * v] };
}
const NEST = [{ on: 'nest', x: 0.03, y: -0.13 }];
/** The attitudes that code goes to and from. */
export const POSES = {
  lies: ram({ folded: true, sink: 0.295, tilt: 0, head: 8, headX: -0.62, headY: 0.1, fringe: 20, tail: -8, leaves: [2, 0, 3], birds: NEST }),
  stands: ram({ birds: NEST }),
  walks: ram({ ...walk(0.2), oak: 1.5, leaves: [2, -1, 3], tail: -6, fringe: -4, acorns: [6, 4, 7], birds: NEST }),
  trots: ram({ ...trot(0.09), oak: -2.5, leaves: [-4, -2, -3], tail: -9, fringe: -7, acorns: [11, 9, 13], birds: NEST }),
  warns: ram({ ...warn(0.42), oak: 2, leaves: [4, 2, 5], tail: 10, fringe: -9, acorns: [-9, -7, -10], birds: [{ x: -0.38, y: -3.12, pose: 'wings-up', turn: 14 }, { x: 0.42, y: -2.98, pose: 'wings-down', turn: 12, sx: -1 }] }),
  rushes: ram(rush(0.1)),
  stunned: ram({ sink: 0.075, tilt: -4, head: 17, headY: 0.03, oak: 9, leaves: [12, 7, 9], tail: 12, fringe: -12, acorns: [-16], legs: [step(-0.1), step(0.15), step(-0.13), step(0.17)], fallen: [{ name: 'acorn', x: 0.98, y: -0.1, turn: 74 }, { name: 'acorn', x: -0.75, y: -0.11, turn: -98 }] }),
  hurt: ram({ sink: 0.03, tilt: 1.5, head: 12, headY: 0.02, sods: 0, oak: -10, leaves: [-7, -4, -5], tail: 8, fringe: 3, acorns: [-3, -3, -3], legs: [step(0), step(-0.05), step(0.05), step(0)], fallen: [{ name: 'sod-1-loose', x: -0.25, y: -0.25, turn: -7 }, { name: 'sod-2-loose', x: 0.62, y: -0.25, turn: 9 }] })
};

/**
 * The movements one after another, for the moving picture: it walks, trots, stops, warns, rushes 10 Blocks and brakes. Gives for each picture the parts, where it is and how fast.
 * What hangs on it is not drawn by hand: oak, leaves, tail, fringe and acorns are weights on springs that the body pulls along, so they are always late. The game can do the same.
 */
export const TIMES = { walk: 1.95, change: 0.6, trot: 1.75, stop: 0.6, stand: 0.25, warn: 0.7, rush: 0.77, brake: 0.42, rest: 1.0 };
export function film(perSecond = 20) {
  const T = TIMES, a = T.walk + T.change + T.trot, b = a + T.stop, c = b + T.stand, d = c + T.warn, e = d + T.rush, f = e + T.brake, end = f + T.rest, FULL = 13, UP = 0.09, out = [], h = 1 / 400;
  // name: how stiff, how much it is held back, what slowing down or speeding up does, what the wind of its own speed does, what the ground's push does, how far it may go
  const LATE = { oak: [70, 6, 0.55, -0.62, 6, 9], leaf0: [120, 6, 1.1, -0.95, 14, 16], leaf1: [150, 7, 0.9, -0.65, 11, 14], leaf2: [135, 6, 1, -0.8, 13, 15], tail: [90, 5, 1.6, -1.9, 26, 30], fringe: [150, 9, -0.8, -1.0, 24, 18], acorn0: [130, 3.2, -2.6, 2.7, 20, 48], acorn1: [150, 3.2, -2.6, 2.5, 22, 48], acorn2: [112, 3.2, -2.6, 2.9, 18, 48] }, now = Object.fromEntries(Object.keys(LATE).map(k => [k, [0, 0]]));
  let x = 0, v = 0, u = 0, run = 0, sinkWas = 0, fast = 0, last = null; // Speed and legs come from the same three numbers, so that no foot slides: how much of a trot it is, how long the steps are, how many rounds a second.
  const trots = t => t < a ? ease((t - T.walk) / T.change) : 1 - ease((t - a) / T.stop), long = t => 1 - ease((t - a) / T.stop), rounds = t => mid(1 / WALK.time, 1 / TROT.time, trots(t)), reach = t => 2 * mid(WALK.half, TROT.half, trots(t)) / mid(WALK.stand, TROT.stand, trots(t)) * long(t);
  const speed = t => t < b ? reach(t) * rounds(t) : t < d ? 0 : t < e ? FULL * clamp((t - d) / UP) : t < f ? FULL * (1 - clamp((t - e) / T.brake)) ** 1.6 : 0;
  const mixed = (p, q, m) => { const n = {}; for (const k of new Set([...Object.keys(p), ...Object.keys(q)])) { const i = p[k] ?? 0, j = q[k] ?? 0; n[k] = Array.isArray(i) || Array.isArray(j) ? (i || j).map((_, z) => Array.isArray((i || j)[z]) ? (i || j)[z].map((_, y) => (i[z]?.[y] ?? 0) * (1 - m) + (j[z]?.[y] ?? 0) * m) : (i[z] ?? 0) * (1 - m) + (j[z] ?? 0) * m) : i * (1 - m) + j * m; } return n; };
  const still = { legs: [0, 0, 0, 0].map(() => step(0)), sink: 0.012, head: 3 }, brace = { legs: [step(0.2), step(0.26), step(0.13), step(0.22)], sink: 0.09, tilt: 5, head: 20 };
  const at = t => t < b ? gait(u, trots(t), long(t)) : t < c ? still : t < d ? warn(t - c) : t < e ? mixed(warn(0.69), rush(run), ease((t - d) / 0.1)) : t < f ? mixed({ ...rush(run), glow: 1 - ease((t - e) / 0.3) }, brace, ease((t - e) / 0.13)) : mixed(brace, still, ease((t - f) / 0.55));
  for (let n = 0, t = -1.2; t < end; t += h) {
    const was = v; v = speed(t); x += t < 0 ? 0 : v * h; if (t < b) u += h * rounds(t); if (t >= d) run += h; const p = at(t), ax = Math.max(-45, Math.min(45, (v - was) / h)), push = (p.sink - sinkWas) / h; sinkWas = p.sink; fast += ((last === null ? 0 : (p.head ?? 0) - last) / h - fast) * 0.05; last = p.head ?? 0;
    const wind = 2.2 * Math.sin(t * 1.7) + 1.4 * Math.sin(t * 3.1 + 1);
    for (const [k, [stiff, hold, pull, air, bump, most]] of Object.entries(LATE)) { const q = now[k], small = k === 'oak' ? 0.3 : 1, force = -stiff * (q[0] - air * v - wind * small) - hold * q[1] - pull * ax * 8 + bump * push * (v > 3 ? 7 : 20) + (k === 'fringe' || k[0] === 'a' ? -fast * 1.3 : 0); q[1] += force * h; q[0] += q[1] * h; if (Math.abs(q[0]) > most) { q[0] = Math.sign(q[0]) * most; q[1] *= 0.5; } }
    if (t >= n / perSecond - 1e-9) { const g = k => now[k][0], w = t - c, fly = i => { const r = w - i * 0.07; return { x: -0.17 + (i ? 0.75 : -0.5) * r - (t > d ? x - film.start : 0) * 0.98, y: -2.5 - 1.9 * r + 0.1 * Math.sin(r * 30), turn: i ? 14 : -10, sx: i ? 1 : -1, pose: Math.floor((r + 9) * 11) % 2 ? 'wings-up' : 'wings-down' }; };
      if (t < d) film.start = x; const back = clamp((t - (end - 0.85)) / 0.6), birds = t < c ? [{ on: 'nest', x: 0.03, y: -0.13 }] : back >= 1 ? [{ on: 'nest', x: 0.03, y: -0.13 }] : back > 0 ? [{ x: -0.13 - 2.4 * (1 - back) ** 1.4, y: -2.33 - 1.5 * (1 - back) ** 2, turn: 6, pose: Math.floor(t * 11) % 2 ? 'wings-up' : 'wings-down' }] : t < e ? [fly(0), fly(1)] : [];
      out.push({ t, x, v, trots: t >= T.walk && t < b, warns: t >= c && t < d, w, rushes: t >= d && t < f, parts: ram({ ...p, oak: g('oak'), leaves: [g('leaf0'), g('leaf1'), g('leaf2')], tail: g('tail'), fringe: g('fringe') + (t >= c && t < f ? -9 * ease((t - c - 0.3) / 0.12) * (t < e ? 1 : 1 - ease((t - e) / T.brake)) : 0), acorns: [g('acorn0'), g('acorn1'), g('acorn2')], birds }) }); n++; }
  } return out;
}
