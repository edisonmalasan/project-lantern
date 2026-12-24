// Great-Uncle Gulp as one closed line through 16 points, each on its spring. A shape is only a list of 16 places. A try in plain colours, nothing for the game yet (painted.md, last section).
// Blocks; x to the right, y UP here, 0 is the grass. Places 0 to 3 run along his underside from left to right, 4 to 7 up his right side, 8 to 11 back over his top, 12 to 15 down his left side.
const clamp = (v, a = 0, b = 1) => v < a ? a : v > b ? b : v, ease = t => { t = clamp(t); return t * t * (3 - 2 * t); }, mix = (a, b, m) => a + (b - a) * m, mixed = (p, q, m) => p.map((v, i) => [mix(v[0], q[i][0], m), mix(v[1], q[i][1], m)]);
/** The holes: middle, width, depth. The boxes in which he hurts and can be hit: middle, width, height. */
export const HOLE = { A: { x: 22.4, w: 3, d: 5 }, B: { x: 33.6, w: 7, d: 3 } }, BOX = { hill: { x: 9.8, w: 14, h: 9 }, tower: { x: 22.4, w: 4.5, h: 14 }, pancake: { x: 33.6, w: 18, h: 3.5 }, wave: { h: 1 } };
/** What he has swallowed: width and height. */
export const THINGS = { tree: [3, 4.5], cottage: [4, 3.5], boat: [4, 1.3], cart: [3, 2], cow: [1.7, 1.2] };
export const TIMES = { hill: 1.7, sink: 1, pour: 2.2, climb: 1.95, stand: 0.7, lean: 0.75, pour2: 1.9, climb2: 1.5, end: 1.6 };
const T = TIMES, AT = {}; { let t = 0; for (const [k, v] of Object.entries(T)) { AT[k] = t; t += v; } AT.over = t; } export { AT };

// ---------------------------------------------------------------- The shapes
const both = (x, right, top) => [...right.map(([u, v]) => [x + u, v]), ...top.map(([u, v]) => [x + u, v]), ...[...right].reverse().map(([u, v]) => [x - u, v])];
/** The hill. Water has no belly: he runs out flat at the foot, as thick syrup does, and only his top is full. high: 1 as he stands. */
export const hill = (high = 1, wide = 1, x = BOX.hill.x) => [[x - 8 * wide, -0.25], [x - 2.5, -0.3], [x + 2.5, -0.3], [x + 8 * wide, -0.25], ...both(x, [[9.25 * wide, 0.35], [8 * wide, 3.3 * high], [7.75 * wide, 7.4 * high], [6.7 * wide, 10.2 * high]], [[3.8 * wide, 11.3 * high], [1.25 * wide, 11.85 * high], [-1.25 * wide, 11.85 * high], [-3.8 * wide, 11.3 * high]])];
/** In a hole, filled up to `level` over the bottom (0 to 1). There is more of him than room, so the rest lies in a heap on top: `heap` high. */
const HEAP = { A: 3.4, B: 2.7 };
function inside({ x, w, d }, level, heap) { const r = w / 2 + 0.35, foot = r + 2.4 * clamp(heap / 1.5), top = mix(-d, 0, level) + heap; return [[x - r, -d - 0.3], [x - r / 3, -d - 0.3], [x + r / 3, -d - 0.3], [x + r, -d - 0.3], ...both(x, [[r, mix(-d, Math.min(0, top), 0.6)], [mix(r, foot, clamp(heap * 2)), Math.min(0.3, top - 0.1)], [mix(r, r + 1.1, clamp(heap)), top - heap * 0.45], [mix(r - 0.2, r + 0.1, clamp(heap)), top - heap * 0.06]], [[r * 0.6, top + 0.25], [r * 0.2, top + 0.4], [-r * 0.2, top + 0.4], [-r * 0.6, top + 0.25]])]; }
/** The tower keeps his foot in the hole. */
export const tower = (h = 14, x = HOLE.A.x) => [[x - 1.9, -5.3], [x - 0.6, -5.3], [x + 0.6, -5.3], [x + 1.9, -5.3], ...both(x, [[1.7, -1.2], [3.9, 0.35], [2.8, h * 0.45], [2.95, h * 0.95]], [[1.7, h * 1.07], [0.55, h * 1.11], [-0.55, h * 1.11], [-1.7, h * 1.07]])];
export const pancake = (h = 3.5, wide = 18, x = HOLE.B.x) => [[x - 3.9, -3.3], [x - 1.3, -3.3], [x + 1.3, -3.3], [x + 3.9, -3.3], ...both(x, [[3.8, -0.9], [wide * 0.53, -0.15], [wide * 0.545, h * 0.6], [wide * 0.515, h * 1.12]], [[wide * 0.3, h * 1.24], [wide * 0.1, h * 1.28], [-wide * 0.1, h * 1.28], [-wide * 0.3, h * 1.24]])];
/** The way he runs: along the grass to the edge of the hole, over it and down. s: how far along, up: how high over the ground there. */
const way = (s, up, edge) => { if (s <= edge) return [s, up]; const down = s - edge, turn = clamp(down / 1.2) * Math.PI / 2; return [edge + up * Math.sin(turn) * 0.95 + Math.min(down, 0.5), up * Math.cos(turn) - down * (turn / (Math.PI / 2))]; };
/** The wave: from tail to head, thickest behind the head. */
function wave(tail, head, h, edge, t) { const long = head - tail, on = (k, up) => { const s = tail + long * k; return way(s, up * (1 + 0.1 * Math.sin(s * 1.5 - t * 11)), edge); }, off = Math.min(1.2, long * 0.2); return [on(0, -0.25), on(0.33, -0.3), on(0.67, -0.3), on(1, -0.25), way(head + 0.45, h * 0.3, edge), way(head + 0.5, h * 0.62, edge), way(head + 0.15, h * 0.98, edge), way(head - off * 0.6, h * 1.18, edge), on(0.8, h * 1.12), on(0.62, h * 1.02), on(0.44, h * 0.96), on(0.27, h * 0.92), on(0.13, h * 0.86), way(tail - 0.1, h * 0.62, edge), way(tail - 0.4, h * 0.3, edge), way(tail - 0.35, 0, edge)]; }

// ---------------------------------------------------------------- Where he wants to be at a time: his 16 places, his box, his things
const REST = {
  hill: { cottage: [0.6, 5.5, -7], tree: [4.7, 5.6, 28], cart: [-4.6, 2, 5], boat: [3.4, 1.7, -12], cow: [-0.6, 2, 9] },
  A: { boat: [-0.6, -2.4, 88], cart: [0.35, -0.6, 82], cow: [0.5, -4.1, 20], cottage: [0.9, 2.5, 9], tree: [-1.6, 2.4, -62] },
  tower: { cottage: [0.45, 3.1, 9], cow: [-0.9, 5.7, -14], tree: [-1.3, 8.1, -66], cart: [0.5, 1.0, 5], boat: [1.15, 12, 21] },
  B: { cottage: [1.2, -1.1, 6], cart: [-1.9, -1.8, -8], cow: [3.6, 1.2, 14], boat: [1.2, 1.8, -10], tree: [-2.6, 1.5, -78] },
  pancake: { cottage: [-1.6, 1.85, 4], tree: [4.6, 1.75, 84], boat: [-6.4, 1.1, -7], cart: [0.9 + 7, 1.3, -6], cow: [1.6, 2.6, 12] }
};
/** One pouring, w seconds after its start: out of `from` (16 places) into a hole. */
function pour(w, t, from, back, front, high, hole, long) {
  const edge = hole.x - hole.w / 2, end = edge + hole.d + 0.4, head = Math.min(front + 8 * w, end), last = long - 0.35, tail = mix(back, edge - 2, ease(w / last) * 0.8 + clamp(w / last) * 0.2), h = Math.max(1.95, high * (1 - ease(w / 0.8))) * clamp((edge + 2 - tail) / 3, 0.5, 1), full = (end - front) / 8, fill = ease((w - full * 0.85) / (long - full * 0.85) * 1.5), heap = HEAP[hole === HOLE.A ? 'A' : 'B'] * ease((w - full * 1.05) / (long - full * 1.05));
  const run = mixed(from, wave(tail, head, h, edge, t), ease(w / 0.55)), list = mixed(run, inside(hole, 0.12 + 0.88 * fill, heap), ease((w - full * 0.95) / (long - full) * 1.05));
  return { list, tail, head: Math.min(head, edge), h, box: w < 0.7 ? null : tail < edge - 6 ? [tail + 3, Math.min(head - 0.7, edge - 0.3), 0, BOX.wave.h] : null };
}
const FLOATS = { cow: 0.95, boat: 0.8, cart: 0.62, cottage: 0.42, tree: 0.16 };
/** Things go with the water: at first where they were, then in a row in the wave, then into the hole. */
function carried(w, long, p, from, rest, hole, t) { return Object.fromEntries(Object.entries(FLOATS).map(([k, f], i) => { const [a, b] = THINGS[k], flat = k === 'tree' ? -84 : 0, half = k === 'tree' ? a / 2 : b / 2, in1 = ease((w - i * 0.04) / 0.6), fall = ease((w - long * (0.42 + i * 0.08)) / 0.5), side = k === 'tree' ? b / 2 : a / 2, x = Math.max(p.tail + side - 0.3, mix(p.tail, p.head - 0.6, f)), q = [x, half + 0.12 + 0.14 * Math.sin(t * 9 + i * 2), flat + 9 * Math.sin(t * 6 + i * 1.7)], s = from[k], e = [hole.x + rest[k][0], rest[k][1], rest[k][2]]; return [k, s.map((v, j) => mix(mix(v, q[j], in1), e[j], fall))]; })); }
const placed = (rest, x, up = 1, lean = 0) => Object.fromEntries(Object.entries(rest).map(([k, [u, v, a]]) => [k, [...tilt([x + u, v > 0 ? v * up : v], x, lean), a - lean]])), tilt = ([px, py], x, lean) => { if (!lean || py < 0) return [px, py]; const r = lean * Math.PI / 180, u = px - x; return [x + u * Math.cos(r) + py * Math.sin(r), py * Math.cos(r) - u * Math.sin(r)]; };
const rect = (b, h = b.h, w = b.w) => [b.x - w / 2, b.x + w / 2, 0, h];
export function wants(t) {
  const k = Object.keys(AT).filter(k => k !== 'over').findLast(k => t >= AT[k]) ?? 'hill', w = t - Math.max(0, AT[k]);
  if (k === 'hill') return { k, list: hill(1 + 0.012 * Math.sin(t * 3)), box: rect(BOX.hill), things: placed(REST.hill, BOX.hill.x) };
  const sunk = v => { const m = ease(v / 0.6), n = t => 0.11 * m * Math.sin(t); return hill(1 - 0.27 * m, 1 + 0.1 * m, BOX.hill.x + 0.5 * m).map(([x, y], i) => [x + n(t * 57 + i * 2.4), y + (y > 0.5 ? n(t * 63 + i * 1.9) : 0)]); }, slid = v => { const m = ease(v / 0.8); return placed(Object.fromEntries(Object.entries(REST.hill).map(([k, [x, y, a]]) => [k, [x + (2.6 - 0.2 * Math.max(0, x)) * m, Math.max(THINGS[k][1] * 0.55, y * (1 - 0.3 * m)), a + 13 * m]])), BOX.hill.x); };
  if (k === 'sink') return { k, list: sunk(w), box: rect(BOX.hill, 9 * (1 - 0.32 * ease(w / 0.45))), things: slid(w) };
  if (k === 'pour') { const p = pour(w, t, sunk(1), 0.8, 19.6, 6, HOLE.A, T.pour); return { k, list: p.list, box: p.box, things: carried(w, T.pour, p, slid(1), REST.A, HOLE.A, t) }; }
  const up = v => 1 - (1 - clamp(v)) ** 1.7;
  if (k === 'climb') { const m = up(w / (T.climb - 0.25)), h = 14 * m * (1 + 0.045 * Math.sin(Math.PI * clamp((w - 1.05) / 0.75))); return { k, list: mixed(inside(HOLE.A, 1, HEAP.A), tower(Math.max(3.4, h)), ease(w / 0.45)), box: w > 0.35 ? rect(BOX.tower, 14 * Math.max(0, up((w - 0.22) / (T.climb - 0.25)) - 0.03)) : null, things: Object.fromEntries(Object.entries(REST.tower).map(([n, [x, y, a]]) => { const s = REST.A[n], g = ease((w - 0.1) / 1.3); return [n, [HOLE.A.x + mix(s[0], x, g), mix(s[1], y, clamp(m * 1.05) * ease(w / 0.9)), mix(s[2], a, g)]]; })) }; }
  const leaning = k === 'stand' ? 0 : -3.5 * ease(w / 0.3) * (1 - ease((w - 0.28) / 0.2)) + 17 * ease((w - 0.25) / 0.5), bent = list => list.map((p, i) => tilt(p, HOLE.A.x, leaning));
  if (k === 'stand' || k === 'lean') return { k, list: bent(tower()), box: rect(BOX.tower), turn: leaning, things: placed(REST.tower, HOLE.A.x, 1, leaning) };
  const LEFT = HOLE.A.x + 1.5, over = tower().map(p => tilt(p, HOLE.A.x, 17));
  if (k === 'pour2') { const p = pour(w, t, over, LEFT - 4.5, LEFT + 2.6, 7, HOLE.B, T.pour2); return { k, list: p.list, box: p.box, things: carried(w, T.pour2, p, placed(REST.tower, HOLE.A.x, 1, 17), REST.B, HOLE.B, t) }; }
  const g = k === 'climb2' ? up(w / (T.climb2 - 0.3)) : 1, wide = k === 'climb2' ? mix(8, 18, ease((w - 0.1) / (T.climb2 - 0.35))) : 18, hump = k === 'climb2' ? 1 + 0.75 * Math.sin(Math.PI * clamp(w / 0.9)) : 1;
  return { k, list: k === 'climb2' ? mixed(inside(HOLE.B, 1, HEAP.B), pancake(3.5 * g * hump, wide), ease(w / 0.4)) : pancake(), box: k === 'climb2' ? w > 0.5 ? rect(BOX.pancake, 3.5 * up((w - 0.2) / (T.climb2 - 0.3)), mix(8, 18, ease((w - 0.3) / (T.climb2 - 0.3))) - 1.2) : null : rect(BOX.pancake), things: Object.fromEntries(Object.entries(REST.pancake).map(([n, [x, y, a]]) => { const s = REST.B[n], m = k === 'climb2' ? ease((w - 0.1) / 1.1) : 1; return [n, [HOLE.B.x + mix(s[0], x, m), mix(s[1], y, k === 'climb2' ? ease(w / 0.8) : 1), mix(s[2], a, m)]]; })) };
}

// ---------------------------------------------------------------- The springs
/** The line as it is drawn: through all 16 points, softly. */
export function skin(p, each = 8) { const out = []; for (let i = 0; i < 16; i++) { const [a, b, c, d] = [p[(i + 15) % 16], p[i], p[(i + 1) % 16], p[(i + 2) % 16]]; for (let k = 0; k < each; k++) { const t = k / each, t2 = t * t, t3 = t2 * t; out.push([0, 1].map(z => 0.5 * (2 * b[z] + (c[z] - a[z]) * t + (2 * a[z] - 5 * b[z] + 4 * c[z] - d[z]) * t2 + (3 * b[z] - a[z] - 3 * c[z] + d[z]) * t3))); } } return out; }
export const within = (loop, x, y) => { let on = false; for (let i = 0, j = loop.length - 1; i < loop.length; j = i++) if (loop[i][1] > y !== loop[j][1] > y && x < loop[j][0] + (y - loop[j][1]) / (loop[i][1] - loop[j][1]) * (loop[i][0] - loop[j][0])) on = !on; return on; };
export const corners = ([x, y, a], [w, h]) => { const r = -a * Math.PI / 180, c = Math.cos(r), s = Math.sin(r); return [[-1, -1], [1, -1], [1, 1], [-1, 1]].map(([u, v]) => [x + u * w / 2 * c - v * h / 2 * s, y + u * w / 2 * s + v * h / 2 * c]); };
const inHole = x => Object.values(HOLE).find(h => Math.abs(x - h.x) < h.w / 2 + 0.05);
/** How far a tower really leans, in degrees: his box has to follow him and not the plan. */
const leans = p => Math.atan2((p[7][0] + p[12][0]) / 2 - HOLE.A.x, (p[7][1] + p[12][1]) / 2) * 180 / Math.PI;
/** All pictures: his points, his things, his box. Everything is late, and the heavier the later. */
export function film(perSecond = 20) {
  const h = 1 / 400, first = wants(0), pts = hill(1.05, 0.98).map(p => ({ p: [...p], v: [0, p[1] > 1 ? -p[1] * 0.75 : 0] })), things = Object.fromEntries(Object.entries(first.things).map(([k, q]) => [k, { q: [q[0], q[1] + 0.5, q[2]], v: [0, -3, 0] }])), out = [], cock = { a: 0, v: 0, x: 0, vx: 0 }; let was = first, n = 0;
  for (let t = 0; t < AT.over; t += h) {
    const now = wants(t); now.list = now.list.map(([x, y], i) => y > 0.6 ? [x + 0.15 * Math.sin(i * 1.7 - t * 5.2), y + 0.15 * Math.sin(i * 1.3 - t * 4.4)] : [x, y]); // it never quite stands still in him
    const quick = now.k.startsWith('pour') ? 1 : now.k === 'lean' ? 0.35 : 0, stiff = mix(75, 210, quick), hold = mix(3.6, 13, quick), side = mix(65, 25, quick), off = pts.map((q, i) => [0, 1].map(z => now.list[i][z] - q.p[z]));
    pts.forEach((q, i) => { for (let z = 0; z < 2; z++) { const go = clamp((now.list[i][z] - was.list[i][z]) / h, -14, 14), near = (off[(i + 1) % 16][z] + off[(i + 15) % 16][z]) / 2; q.f = q.f ?? [0, 0]; q.f[z] = stiff * off[i][z] + hold * (go - q.v[z]) + side * (off[i][z] - near); } });
    for (const q of pts) for (let z = 0; z < 2; z++) { q.v[z] += q.f[z] * h; q.p[z] += q.v[z] * h; } pts.forEach((q, i) => { if (i > 3 && i < 16 && q.p[1] < 0.05 && now.list[i][1] >= 0.05 && !inHole(q.p[0])) { q.p[1] = 0.05; q.v[1] = Math.max(0, q.v[1]); } });
    const loop = n % 1 === 0 ? skin(pts.map(q => q.p), 4) : null, middle = pts.reduce((s, q) => [s[0] + q.p[0] / 16, s[1] + q.p[1] / 16], [0, 0]);
    for (const [k, b] of Object.entries(things)) { const [w, g] = THINGS[k], mass = Math.sqrt(w * g), K = 58 / mass ** 0.7 * (quick ? 1.8 : 1), C = 2 * 0.3 * Math.sqrt(K), want = now.things[k]; for (let z = 0; z < 3; z++) b.v[z] += (K * (want[z] - b.q[z]) + C * (clamp((want[z] - was.things[k][z]) / h, -200, 200) * 0.6 - b.v[z])) * h;
      // The ground carries them; the walls of a hole push them to its middle.
      const hole = inHole(b.q[0]), all = corners(b.q, THINGS[k]), low = Math.min(...all.map(p => p[1])), half = Math.max(...all.map(p => Math.abs(p[0] - b.q[0]))), fits = hole && half < hole.w / 2 + 0.2, floor = fits ? -hole.d : 0; if (low < floor) { b.v[1] += Math.min(0.5, floor - low) * 260 * h; b.v[1] *= 1 - 6 * h; }
      if (fits && low < -0.2) { const over = Math.abs(b.q[0] - hole.x) + half - hole.w / 2; if (over > 0) b.v[0] -= Math.sign(b.q[0] - hole.x) * Math.min(1, over) * 200 * h; }
      if (!within(loop, b.q[0], b.q[1])) { const d = [middle[0] - b.q[0], middle[1] - b.q[1]], l = Math.hypot(...d) || 1; b.v[0] += d[0] / l * 26 * h; b.v[1] += d[1] / l * 26 * h; } // his skin pushes back what would leave him
      for (let z = 0; z < 3; z++) b.q[z] += b.v[z] * h; }
    const top = pts[10], pull = clamp(top.f[0], -120, 120); cock.v += (-70 * cock.a - 4 * cock.v - pull * 14 - top.v[0] * 40) * h; cock.a = clamp(cock.a + cock.v * h, -75, 75);
    was = now; if (t >= n / perSecond - 1e-9) { out.push({ t, k: now.k, points: pts.map(q => [...q.p]), things: Object.fromEntries(Object.entries(things).map(([k, b]) => [k, [...b.q]])), box: now.box, turn: now.turn === undefined ? 0 : leans(pts.map(q => q.p)), cock: cock.a }); n++; }
  } return out;
}
