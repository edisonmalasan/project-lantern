// Paints the test cave of cave.txt, to find out how Blocks can look (ticket #22). Plain Node: no browser, no Unity.
//   node docs/sandbox/look/paint.mjs            writes way-a.png beside this file
//   node docs/sandbox/look/paint.mjs --measure  also says how far the drawn edge strays from the true one
// Way A: Blocks of one material that touch become one body with a drawn edge, and one large drawing lies across it.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { readPng, writePng, fromLinear, toLinear } from '../../design-system/tools/sheet.mjs';
import { B, W, H, N, clamp, mix, smooth, light, blend, hash, noise, hills, Sheet, lift, area, pen, dot, halo, curve, nearest, place } from './brush.mjs';

const here = dirname(fileURLToPath(import.meta.url)), load = createRequire(import.meta.url), root = join(here, '../../..');
const resources = join(root, 'game/Assets/Lantern/Resources'), say = text => console.log(`${(process.uptime()).toFixed(1).padStart(5)} s  ${text}`);
const token = Object.fromEntries(JSON.parse(readFileSync(join(root, 'docs/design-system/tokens.json'), 'utf8')).color.tokens.map(t => [t.name, t.value.game]));
const C = Object.fromEntries(Object.entries(token).filter(([, v]) => v[0] === '#').map(([k, v]) => [k, light(v)]));

// ---------------------------------------------------------------- The cave: what each letter is
const map = readFileSync(join(here, 'cave.txt'), 'utf8').trim().split(/\r?\n/), COLS = 32, ROWS = 18;
const letter = (x, y) => map[clamp(y, 0, ROWS - 1)][clamp(x, 0, COLS - 1)];
const around = [[1, 0], [-1, 0], [0, 1], [0, -1]];
/** stone, silt, rubble, built, or nothing for air. */
const kind = (x, y) => {
  const c = letter(x, y);
  if (c === 'x') return around.some(([i, j]) => letter(x + i, y + j) === 's') ? 'silt' : 'stone';
  return { '#': 'stone', v: 'stone', s: 'silt', d: 'rubble', B: 'built' }[c];
};
const solid = (x, y) => !!kind(x, y), firm = (x, y) => kind(x, y) === 'stone', dug = (x, y) => 'tR'.includes(letter(x, y));
const each = use => { for (let y = 0; y < ROWS; y++) for (let x = 0; x < COLS; x++) use(x, y, letter(x, y)); };
const find = c => { let at; each((x, y, q) => { if (q === c) at = [x, y]; }); return at; };

// ---------------------------------------------------------------- The edge of a body
const PAST = 4;
/** Follows the border of the Blocks that `is` picks, with the body on the right hand, as closed rounds of steps one Block long. */
function borders(is) {
  const steps = new Map(), key = (x, y) => x + ',' + y;
  // The ground goes on outside the picture, far enough that its end is never seen.
  const inside = (x, y) => x >= -PAST && y >= -PAST && x < COLS + PAST && y < ROWS + PAST;
  for (let y = -PAST; y < ROWS + PAST; y++) for (let x = -PAST; x < COLS + PAST; x++) {
    if (!is(x, y)) continue;
    const out = (i, j) => !is(x + i, y + j) || !inside(x + i, y + j);
    const step = (ax, ay, dx, dy, nx, ny) => { const k = key(ax, ay); if (!steps.has(k)) steps.set(k, []); steps.get(k).push({ x: ax, y: ay, dx, dy, nx, ny, body: kind(x, y), air: [x + nx, y + ny] }); };
    if (out(0, -1)) step(x, y, 1, 0, 0, -1);
    if (out(1, 0)) step(x + 1, y, 0, 1, 1, 0);
    if (out(0, 1)) step(x + 1, y + 1, -1, 0, 0, 1);
    if (out(-1, 0)) step(x, y + 1, 0, -1, -1, 0);
  }
  const rounds = [];
  while (steps.size) {
    const round = [], start = steps.keys().next().value;
    let at = start, before = null;
    do {
      const choices = steps.get(at), n = Math.max(0, choices.findIndex(s => before && s.dx === -before.dy && s.dy === before.dx)), s = choices.splice(n, 1)[0];
      if (!choices.length) steps.delete(at);
      round.push(s); before = s; at = key(s.x + s.dx, s.y + s.dy);
    } while (at !== start);
    rounds.push(round);
  }
  return rounds;
}
const LOOSE_ROUND = 0.28; // A corner of radius r is cut back by 0.41 r, and the edge may stray 0.12.
/** Draws one round by hand: chips for stone, soft for loose, straight for built, scooped where a player dug. */
function drawn(round) {
  const points = [], n = round.length;
  const styleOf = s => s.body === 'built' ? 'built' : dug(...s.air) ? 'dug' : s.body;
  const inset = s => s.body === 'rubble' ? 0.13 : 0; // Its stones stick out of it instead.
  for (let i = 0; i < n; i++) {
    const s = round[i], before = round[(i + n - 1) % n], after = round[(i + 1) % n], style = styleOf(s), top = s.ny < 0, salt = s.nx * 3 + s.ny * 5 + 20;
    const turnIn = before.dx * s.dy - before.dy * s.dx, turnOut = s.dx * after.dy - s.dy * after.dx; // 1: the body's own corner. -1: a corner of the air.
    const put = (t, off, soft) => points.push({ at: [s.x + s.dx * t + s.nx * (off - inset(s)), s.y + s.dy * t + s.ny * (off - inset(s))], s, style, soft });
    const h = k => hash(s.x * 2 + s.dx, s.y * 2 + s.dy, salt + k * 31);
    if (style === 'built') { if (turnIn) put(0, 0); if (turnOut) put(1, 0); continue; }
    if (style === 'stone') {
      if (!turnIn && styleOf(before) !== 'stone') put(0, 0);
      const cut = q => turnIn > 0 || q ? 0.09 + 0.09 * h(q ? 1 : 2) : 0.07, much = top ? 0.035 : 0.085;
      if (turnIn) put(styleOf(before) === 'rubble' ? 0 : cut(0) * (turnIn > 0 ? 1 : 0.8), 0);
      for (const [k, t] of [[3, 0.3], [4, 0.68]]) if (h(k) > 0.22) put(t + (h(k + 2) - 0.5) * 0.24, (h(k + 4) * 2 - 1) * much);
      if (turnOut && styleOf(after) !== 'rubble') put(1 - cut(1) * (turnOut > 0 ? 1 : 0.8), 0);
      else if (styleOf(after) !== 'stone') put(1, 0);
      continue;
    }
    const r = style === 'rubble' ? 0.34 : LOOSE_ROUND, from = turnIn && styleOf(before) !== 'stone' ? r : 0, to = turnOut ? 1 - r : 1;
    const wander = t => {
      const px = s.x + s.dx * t, py = s.y + s.dy * t, ends = Math.min(1, (turnIn ? t - from : 1) / 0.2, (turnOut ? to - t : 1) / 0.2);
      if (style === 'dug') { const along = (px + py) * 1.7 + 0.3 * noise(px * 0.7, py * 0.7, 5), bite = Math.sin(Math.PI * (along - Math.floor(along))); return (top ? -0.045 : -0.1) * bite * Math.max(0.3, ends) + (top ? 0.005 : 0.02); }
      return noise(px * 1.1 + 3, py * 1.1, 9) * (top ? 0.045 : 0.09) * Math.max(0, ends);
    };
    for (let t = from; t < to - 0.01; t += 0.1) put(t, wander(t), true);
    if (turnOut && styleOf(after) !== 'built') {
      // A quarter round to the next step.
      const cx = s.x + s.dx * (1 - r) - s.nx * r * turnOut, cy = s.y + s.dy * (1 - r) - s.ny * r * turnOut;
      if (styleOf(after) === 'stone') { put(to, 0, true); if (style === 'rubble') put(1, 0, true); }
      else for (let k = 0; k <= 5; k++) { const a = k / 6 * Math.PI / 2; points.push({ at: [cx + (s.nx * Math.cos(a) * turnOut + s.dx * Math.sin(a)) * r - s.nx * inset(s), cy + (s.ny * Math.cos(a) * turnOut + s.dy * Math.sin(a)) * r - s.ny * inset(s)], s, style, soft: true }); }
    } else if (turnOut) put(1, 0, true);
  }
  return points;
}
const bodies = borders(solid).map(drawn), stones = borders(firm).map(drawn), built = borders((x, y) => kind(x, y) === 'built').map(drawn);
const loops = rounds => rounds.map(r => r.map(p => p.at));
const pieces = [];
for (const r of bodies) r.forEach((p, i) => { const q = r[(i + 1) % r.length]; pieces.push(Object.assign([p.at, q.at], { s: p.s, style: q.style === 'rubble' ? 'rubble' : p.style })); });
const mask = (shape, much = 1) => { const m = new Float32Array(N); area(shape); lift((i, a) => { m[i] = a * much; }); return m; };

const ground = mask(loops(bodies)), inStone = mask(loops(stones)), inBuilt = mask(loops(built));
const edge = nearest(pieces, 1.75);
say(`${bodies.length} bodies, ${pieces.length} pieces of edge`);

// ---------------------------------------------------------------- The light: it walks through the air and seeps into the ground
const STEP = 10, LW = W / STEP, LH = H / STEP;
const slow = new Float32Array(LW * LH);
for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) { let s = 0; for (let j = 2; j < STEP; j += 3) for (let i = 2; i < STEP; i += 3) s += ground[(y * STEP + j) * W + x * STEP + i]; slow[y * LW + x] = 1 + 4 * s / 9; }
each((x, y, c) => { if (c === '=') for (let i = 0; i < 6; i++) for (let j = 0; j < 2; j++) slow[(y * 6 + j) * LW + x * 6 + i] = 4; });
const WAYS = [[1, 0], [0, 1], [1, 1], [1, -1], [2, 1], [1, 2], [2, -1], [1, -2], [3, 1], [1, 3], [3, -1], [1, -3]].flatMap(([x, y]) => [[x, y], [-x, -y]]);
/** How far light has walked from there to each place, in Blocks. */
function walked(fx, fy, reach) {
  const far = new Float32Array(LW * LH).fill(1e9), queue = Array.from({ length: Math.ceil(reach * 20) + 40 }, () => []);
  const push = (d, i) => { const k = Math.floor(d * 20); if (k < queue.length) queue[k].push(i); };
  const sx = fx * B / STEP - 0.5, sy = fy * B / STEP - 0.5;
  for (let y = Math.round(sy) - 2; y <= Math.round(sy) + 2; y++) for (let x = Math.round(sx) - 2; x <= Math.round(sx) + 2; x++) if (x >= 0 && y >= 0 && x < LW && y < LH) { const d = Math.hypot(x - sx, y - sy) * STEP / B; far[y * LW + x] = d; push(d, y * LW + x); }
  for (const bucket of queue) for (let n = 0; n < bucket.length; n++) {
    const i = bucket[n], x = i % LW, y = (i - x) / LW;
    for (const [dx, dy] of WAYS) {
      const px = x + dx, py = y + dy; if (px < 0 || py < 0 || px >= LW || py >= LH) continue;
      const j = py * LW + px, mid = (y + (dy >> 1)) * LW + x + (dx >> 1), d = far[i] + Math.hypot(dx, dy) * STEP / B * Math.max((slow[i] + slow[j]) / 2, slow[mid]);
      if (d < far[j] - 1e-4) { far[j] = d; push(d, j); }
    }
  }
  return far;
}
const [lx, ly] = find('L'), [wx, wy] = find('W'), [rx, ry] = find('R'), [mx, my] = find('m'), [ox, oy] = find('o');
const LAMP = [lx + 0.5, ly + 1 - 2.62], CAP = [mx + 0.5, my + 0.36], HOOK = [ox + 0.5, oy + 0.5];
const lights = [
  { at: LAMP, reach: 8.6, much: 1.3, colour: light('#ffdca6') },
  { at: [wx + 0.5, wy + 0.12], reach: 6.4, much: 1.35, colour: light('#ffd98e') },
  { at: [rx + 0.5, ry + 0.02], reach: 4.6, much: 1.25, colour: light('#9df0c6') },
  { at: CAP, reach: 2.9, much: 0.75, colour: light('#d3efe0') },
  { at: HOOK, reach: 1.5, much: 0.4, colour: light(token.thread) }
];
const DARK = [0.012, 0.021, 0.026];
const lit = new Float32Array(LW * LH * 3);
for (const l of lights) {
  let far = walked(...l.at, l.reach);
  const shine = Float32Array.from(far, d => d >= l.reach ? 0 : (1 - (d / l.reach) ** 2) ** 2 / (1 + (d / (l.reach * 0.42)) ** 2));
  // Two soft passes, so that no direction of the grid shows.
  let from = shine;
  for (let pass = 0; pass < 2; pass++) { const to = new Float32Array(LW * LH); for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) { let s = 0, w = 0; for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) { const px = x + i, py = y + j; if (px < 0 || py < 0 || px >= LW || py >= LH) continue; const k = (2 - Math.abs(i)) * (2 - Math.abs(j)); s += from[py * LW + px] * k; w += k; } to[y * LW + x] = s / w; } from = to; }
  for (let i = 0; i < LW * LH; i++) for (let k = 0; k < 3; k++) lit[i * 3 + k] += from[i] * l.much * l.colour[k];
}
/** The light at a pixel. */
function lightAt(x, y, out) {
  const u = clamp((x + 0.5) / STEP - 0.5, 0, LW - 1.001), v = clamp((y + 0.5) / STEP - 0.5, 0, LH - 1.001), i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, o = (j * LW + i) * 3, r = LW * 3;
  for (let k = 0; k < 3; k++) out[k] = (lit[o + k] * (1 - a) + lit[o + 3 + k] * a) * (1 - b) + (lit[o + r + k] * (1 - a) + lit[o + r + 3 + k] * a) * b;
  return out;
}
say('light has walked');

// ---------------------------------------------------------------- What everything is made of (paint), and what shines by itself (glow)
const paint = new Sheet(), shine = new Sheet(), deep = new Float32Array(N); // deep: 0 in the air and at the edge, 1 where the ground is only ink.
const only = (m, c, a = 1) => i => { if (m[i] > 0) paint.put(i, c, a * m[i]); };
const wash = (c, a = 1, where) => lift((i, q) => { const w = where ? where[i] : 1; if (w > 0) paint.put(i, c, q * a * w); });
const glows = (c, a = 1) => lift((i, q) => shine.add(i, c, q * a));

// The deep city, far below, seen where nobody closed the back wall.
const openAt = (x, y) => letter(x, y) === 'w' || solid(x, y) && [-1, 0, 1].some(i => [-1, 0, 1].some(j => letter(x + i, y + j) === 'w'));
const open = new Float32Array(N);
for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
  const bx = (x + 0.5) / B, by = (y + 0.5) / B; if (bx < 2 || bx > 15 || by < 2 || by > 10) continue;
  const px = bx + 0.26 * hills(bx * 0.9, by * 0.9, 40) - 0.5, py = by + 0.26 * hills(bx * 0.9 + 9, by * 0.9, 41) - 0.5, i = Math.floor(px), j = Math.floor(py), a = smooth(0, 1, px - i), b = smooth(0, 1, py - j), q = (m, n) => openAt(m, n) ? 1 : 0;
  open[y * W + x] = 'bBtR'.includes(letter(Math.floor(bx), Math.floor(by))) ? 0 : mix(mix(q(i, j), q(i + 1, j), a), mix(q(i, j + 1), q(i + 1, j + 1), a), b);
}
{
  const HAZE = blend(C.far, C.mid, 0.35), see = open.map(v => smooth(0.47, 0.53, v)), city = new Sheet();
  for (let i = 0; i < N; i++) if (see[i] > 0) city.put(i, blend(C.mid, HAZE, smooth(3.5 * B, 9 * B, Math.floor(i / W))), 1);
  for (const [file, scale, x, y, clear] of [['far', 0.0125, 8.6, 5.2, 0.9], ['city', 0.0085, 7.2, 5.9, 1], ['mid', 0.0125, 9.4, 6.8, 0.75]]) {
    const picture = readPng(join(resources, 'Room', file + '.png')), w = Math.min(picture.width, Math.ceil(11 / scale)), h = Math.min(picture.height, Math.ceil(7.5 / scale));
    place(picture, { x: (picture.width - w) >> 1, y: (picture.height - h) >> 1, width: w, height: h, hingeX: w / 2, hingeY: h / 2 }, { x, y, scale }, (i, c, a) => { if (see[i] > 0) city.put(i, c, a * clear); });
  }
  for (let i = 0; i < N; i++) if (see[i] > 0) {
    const y = i / W / B, lip = smooth(0.5, 0.78, open[i]);
    for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] = mix(city.rgb[i * 3 + k], HAZE[k], 0.25 + 0.3 * smooth(6, 9, y)) * 0.5 * see[i] * (1 - ground[i]) * (0.25 + 0.75 * lip);
  }
}
say('the deep city');

// The natural back wall: soft shapes behind each other, like cut paper. No outline.
const nearLoose = (x, y) => { let best = 9, who = 'silt'; for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) { const k = kind(Math.floor(x) + i, Math.floor(y) + j); if (k !== 'silt' && k !== 'rubble') continue; const d = Math.hypot(x - Math.floor(x) - i - 0.5, y - Math.floor(y) - j - 0.5); if (d < best) { best = d; who = k; } } return who; };
const UMBER = light('#5d5548'), UMBER_PALE = light('#8b8373'), UMBER_DARK = light('#2c2a27');
/** Rock is nearly grey. Its blue comes from the dark round it, so that a warm lamp stays warm on it and does not turn green. */
const grey = (c, t) => { const v = 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]; return blend(c, [v * 1.12, v * 0.98, v * 0.95], t); };
const EDGE = grey(blend(C.edge, C.steel, 0.3), 0.6), PALE = grey(C.fog, 0.6);
const WALL = [blend(C.haze, C.mid, 0.35), blend(C.haze, C.mid, 0.8), blend(C.mid, C.far, 0.3), blend(C.mid, C.far, 0.62)].map(c => grey(c, 0.72));
const fold = (x, y) => noise(x * 0.42 + 0.3 * noise(x * 0.5, y * 0.6, 3), y * 0.14, 11) * 1.7 + 0.16 * hills(x * 1.7, y * 0.6, 14) + 1.9;
/** How much natural ground lies round a place, from 0 to 1, whatever the Blocks' own edges. */
function shoulder(x, y) {
  x += 0.35 * hills(x * 0.8, y * 0.8, 30); y += 0.35 * hills(x * 0.8 + 5, y * 0.8, 31);
  let sum = 0, all = 0;
  for (let j = -3; j <= 3; j++) for (let i = -3; i <= 3; i++) { const cx = Math.floor(x) + i, cy = Math.floor(y) + j, q = (cx + 0.5 - x) ** 2 + (cy + 0.5 - y) ** 2, w = Math.exp(-q / 1.9); all += w; if (solid(cx, cy) && kind(cx, cy) !== 'built' && cy < 13) sum += w; }
  return sum / all;
}
for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
  const i = y * W + x; if (ground[i] >= 1) continue;
  const bx = (x + 0.5) / B, by = (y + 0.5) / B, c = letter(Math.floor(bx), Math.floor(by));
  const n = fold(bx, by), step = clamp(Math.floor(n), 0, 3), part = n - Math.floor(n);
  // One pixel of the shape behind shows through its edge, or the edge would be ragged.
  const slope = Math.hypot(fold(bx + 1 / B, by) - n, fold(bx, by + 1 / B) - n), colour = blend(WALL[Math.max(0, step - 1)], WALL[step], step > 0 && n < 4 ? clamp(part / (slope * 1.3 + 1e-6)) : 1);
  // The upper lip of each shape catches light, and its foot is in the shadow of the one before it.
  const lip = step > 0 && n < 4 ? Math.exp(-part * 22) : 0, foot = 1 - 0.28 * smooth(0.55, 1, part), grain = 1 + 0.07 * hills(bx * 3.1, by * 1.2, 17);
  for (let k = 0; k < 3; k++) colour[k] = (colour[k] + lip * 0.05 * PALE[k]) * foot * grain;
  if (dug(Math.floor(bx), Math.floor(by))) {
    const v = by * 1.6 + 0.8 * hills(bx * 0.4, by * 0.5, 21), t = v - Math.floor(v), q = blend(UMBER_DARK, UMBER, 0.42 + 0.25 * hash(Math.floor(v), 3)), into = smooth(22 - 0.1, 22.5, bx + 0.25 * noise(by * 1.4, 2, 8));
    for (let k = 0; k < 3; k++) colour[k] = mix(colour[k], q[k] * (1 - 0.35 * smooth(0.8, 1, t)), into);
  }
  const o = open[i], see = smooth(0.47, 0.53, o), rim = smooth(0.3, 0.47, o) * (1 - see);
  for (let k = 0; k < 3; k++) paint.rgb[i * 3 + k] = colour[k] * (1 - see) * (1 + 0.35 * rim);
  // The rock behind bulges out beside the ground, with a slanting edge of its own that takes no notice of the Blocks: it hides their steps.
  const s = shoulder(bx, by), bulge = smooth(0.2, 0.225, s) * (1 - see), rounding = Math.exp(-(((s - 0.235) / 0.012) ** 2)) * (1 - see);
  for (let k = 0; k < 3; k++) paint.rgb[i * 3 + k] = paint.rgb[i * 3 + k] * (1 - 0.42 * bulge) + 0.035 * rounding * PALE[k];
  // Shadow of the ground on the wall behind it. This is what makes the ground stand in front.
  const shade = mix(0.3, 1, smooth(0, 0.85, edge.far[i]));
  for (let k = 0; k < 3; k++) paint.rgb[i * 3 + k] *= shade;
}
// Long soft pen lines down the folds, and old arches the rock has swallowed.
const air = ground.map((g, i) => (1 - g) * (1 - smooth(0.4, 0.5, open[i])));
for (let n = 0; n < 70; n++) {
  const x = 3 + 20 * hash(n, 1, 50), y = 2.5 + 9 * hash(n, 2, 50), long = 0.7 + 1.6 * hash(n, 3, 50), pts = [];
  for (let k = 0; k <= 8; k++) pts.push([x + 0.35 * noise(x * 0.5, (y + long * k / 8) * 0.6, 3), y + long * k / 8]);
  pen(pts, t => 2.4 * Math.sin(Math.PI * t) ** 0.7); wash(hash(n, 4, 50) < 0.6 ? C.ink : PALE, hash(n, 4, 50) < 0.6 ? 0.3 : 0.13, air);
}
const lancet = (x, foot, half, tall) => { const pts = []; for (let k = 0; k <= 12; k++) { const a = k / 12 * Math.PI / 3; pts.push([x + half - 2 * half * (1 - Math.cos(a)), foot - tall - 2 * half * Math.sin(a)]); } return [[x + half, foot], ...pts, ...pts.slice(0, -1).reverse().map(([u, v]) => [2 * x - u, v]), [x - half, foot]]; };
for (const [x, foot, half, tall] of [[19.4, 13.2, 1.55, 2.5], [11.2, 13.2, 1.25, 3.3]]) {
  area([lancet(x, foot, half, tall)]); wash(WALL[0], 0.5, air);
  pen(lancet(x, foot, half + 0.14, tall), 9); wash(WALL[3], 0.3, air);
  pen(lancet(x, foot, half, tall), 2.4); wash(C.ink, 0.5, air);
  for (let k = 0; k < 9; k++) { const a = -0.95 + k * 0.24, q = lancet(x, foot, half, tall)[Math.round(3 + k * 2.4)]; if (q) { pen([q, [q[0] + (q[0] - x) * 0.1, q[1] - 0.13]], 1.6); wash(C.ink, 0.4, air); } }
}
say('the back wall');

// ---------------------------------------------------------------- The ground
const cutAt = (v, seed, much) => { let k = Math.floor(v); const at = q => q + (hash(q, seed, 77) - 0.5) * much; if (v < at(k)) k--; else if (v >= at(k + 1)) k++; return [k, v - at(k), at(k + 1) - v]; };
const STONE = [grey(blend(C.cloth, C.haze, 0.6), 0.45), grey(blend(C.haze, C.mid, 0.75), 0.5)];
function stone(x, y) {
  // Beds that lean and bend, cut into slabs of 2 to 5 Blocks. Nothing here knows where a Block ends.
  const v = (y + 0.13 * x + 0.75 * hills(x * 0.13, y * 0.13, 60)) / 1.12, [bed, up, down] = cutAt(v, 1, 0.55);
  const u = (x + 0.32 * (up - 0.5) * (hash(bed, 5) < 0.5 ? 1 : -1) + 0.12 * noise(x, y * 1.7, 62)) / 3.1 + hash(bed, 9) * 5, [slab, left, right] = cutAt(u, bed + 40, 0.6);
  const joint = Math.min(up * 1.12, down * 1.12, left * 3.1, right * 3.1), press = 0.5 + 0.5 * noise(x * 0.8, y * 0.8, 64);
  const colour = blend(STONE[0], STONE[1], clamp(0.25 + 0.6 * hash(bed, slab, 65) + 0.22 * hills(x * 0.9 + y * 0.3, y * 2.1, 66)));
  const lip = Math.exp(-(((Math.min(up * 1.12, left * 3.1) - 0.075) / 0.03) ** 2)) * (0.35 + 0.65 * press), gap = 1 - smooth(0.012 + 0.03 * press, 0.035 + 0.035 * press, joint);
  return blend(blend(colour, EDGE, 0.26 * lip), C.abyss, 0.92 * gap);
}
function silt(x, y) {
  // Settled in water: each layer is pale where it begins and darkens downwards, and they swell and thin out. No lines, or it looks like planks.
  const v = (y + 0.95 * noise(x * 0.34, y * 0.3, 70) + 0.16 * noise(x * 1.1, y * 0.9, 71)) / 0.36, [layer, up, down] = cutAt(v, 3, 0.8), t = up / (up + down), tone = hash(layer, 8);
  const colour = blend(UMBER_DARK, UMBER, clamp(0.3 + 0.5 * tone + 0.34 * (0.5 - smooth(0, 1, t)) + 0.1 * hills(x * 2.6, y * 2.6, 73)));
  return blend(colour, UMBER_PALE, 0.24 * Math.exp(-(((t - 0.05) / 0.07) ** 2)) * clamp(0.5 + noise(x * 0.6, layer * 3.1, 72)));
}
for (let i = 0; i < N; i++) {
  if (ground[i] <= 0) continue;
  const x = (i % W + 0.5) / B, y = (Math.floor(i / W) + 0.5) / B, d = ground[i] >= 1 ? edge.far[i] : 0;
  deep[i] = smooth(0.3, 1.5, d + 0.16 * noise(x * 1.3, y * 1.3, 80));
  let c;
  if (inBuilt[i] > 0.5) c = STONE[1];
  else {
    const f = inStone[i];
    c = f > 0 ? stone(x, y) : null;
    if (f < 1) { const l = nearLoose(x, y) === 'silt' ? silt(x, y) : blend(C.abyss, UMBER_DARK, 0.35); c = c ? blend(l, c, f) : l; }
  }
  // The ground turns away from the light just under its edge, and that rounds it.
  paint.put(i, c, ground[i]);
}
say('the ground');

// Where stone meets silt or rubble inside the ground: a dark seam.
const loose = ground.map((g, i) => g * (1 - inStone[i]) * (1 - inBuilt[i])), rock = ground.map((g, i) => g * inStone[i] * (1 - inBuilt[i]));
for (const r of stones) r.forEach((p, i) => { const s = p.s; if (kind(...s.air) && kind(...s.air) !== 'built') { pen([p.at, r[(i + 1) % r.length].at], 3); wash(C.abyss, 0.75); } });

// Grit in the silt.
each((x, y) => { if (kind(x, y) === 'silt') for (let k = 0; k < 9; k++) { const h = q => hash(x * 30 + k, y * 30, 85 + q), u = x + h(0), v = y + h(1), r = 0.01 + 0.03 * h(2) ** 3; pen([[u, v], [u + r * 1.6, v + r * 0.4]], r * 2 * B); wash(h(3) < 0.55 ? UMBER_PALE : C.abyss, 0.45, loose); } });

// Rubble: round stones of mixed size with dark gaps. They, not the Blocks, make its edge.
const heap = [];
each((x, y) => { if (kind(x, y) === 'rubble') heap.push([x, y]); });
const isRubble = (x, y) => kind(Math.floor(x), Math.floor(y)) === 'rubble', balls = [], cover = new Float32Array(N); // cover: where a round stone is, also outside its Block.
for (const [size, tries] of [[0.36, 26], [0.25, 60], [0.16, 130], [0.09, 260]]) for (const [cx, cy] of heap) for (let n = 0; n < tries; n++) {
  const r = size * (0.85 + 0.3 * hash(n, cx * 40 + cy, 90)), x = cx + hash(n, cx * 40 + cy, 91 + size * 100), y = cy + hash(n, cx * 40 + cy, 95 + size * 100);
  // It may stick out of the true edge by at most 0.08.
  const reach = r - 0.075; if (![0, 1, 2, 3, 4, 5, 6, 7].every(k => { const a = k * Math.PI / 4, qx = x + Math.cos(a) * reach, qy = y + Math.sin(a) * reach; return solid(Math.floor(qx), Math.floor(qy)); })) continue;
  if (![0, 1, 2, 3].every(k => { const a = k * Math.PI / 2, qx = x + Math.cos(a) * r * 0.7, qy = y + Math.sin(a) * r * 0.7; return isRubble(qx, qy) || !solid(Math.floor(qx), Math.floor(qy)); })) continue;
  if (balls.some(b => Math.hypot(b.x - x, b.y - y) < (b.r + r) * 0.97 + 0.012)) continue;
  balls.push({ x, y, r, n: balls.length });
}
const pebble = ({ x, y, r, n }, k = 1, dx = 0, dy = 0) => curve(Array.from({ length: 7 }, (_, i) => { const a = i / 7 * Math.PI * 2 + n, q = r * k * (0.84 + 0.22 * hash(n, i, 98)); return [x + dx * r + Math.cos(a) * q * 1.05, y + dy * r + Math.sin(a) * q * 0.95]; }), 3, true);
function round(b, tone) {
  const ring = pebble(b), c = blend(blend(UMBER, STONE[1], 0.45), UMBER_PALE, 0.15 + 0.4 * hash(b.n, 1, 99));
  area([ring]); lift((i, a) => { paint.put(i, C.abyss, 0.95 * a); cover[i] = Math.max(cover[i], a); });
  area([pebble(b, 0.93)]); wash(blend(c, UMBER_DARK, 0.62), tone);
  area([pebble(b, 0.74, -0.08, -0.14)]); wash(c, tone);
  if (b.r > 0.12) { const top = pebble(b, 0.8, -0.05, -0.08).filter(([u, v]) => v < b.y - b.r * 0.3).sort((p, q) => p[0] - q[0]); if (top.length > 3) { pen(top, t => 2 * Math.sin(Math.PI * t)); wash(PALE, 0.35 * tone); } }
}
for (const b of balls) round(b, 1);

const BRASS = C.bronze.map((v, k) => v * [1.45, 1.05, 0.95][k]);
// Brass scraps in the stone: broken gears, torn plates, bent strips and clock hands.
const vein = [], scraps = [], glints = []; each((x, y, c) => { if (c === 'v') vein.push([x, y]); });
const isVein = (x, y) => letter(Math.floor(x), Math.floor(y)) === 'v';
for (const [size, tries] of [[0.34, 10], [0.22, 16], [0.13, 40]]) for (const [cx, cy] of vein) for (let n = 0; n < tries; n++) {
  const h = k => hash(cx * 50 + n, cy * 50 + size * 100, 200 + k), x = cx + h(0), y = cy + h(1), r = size * (0.85 + 0.3 * h(2));
  if (![[r, 0], [-r, 0], [0, r], [0, -r]].every(([i, j]) => isVein(x + i * 0.75, y + j * 0.75)) || scraps.some(s => Math.hypot(s.x - x, s.y - y) < (s.r + r) * 0.92)) continue;
  scraps.push({ x, y, r, turn: h(3) * Math.PI * 2, type: scraps.length % 4, n: scraps.length });
}
for (const { x, y, r, turn, type, n } of scraps) {
  const at = (u, v) => [x + (u * Math.cos(turn) - v * Math.sin(turn)) * r, y + (u * Math.sin(turn) + v * Math.cos(turn)) * r], ring = (q, from, to, many) => Array.from({ length: many + 1 }, (_, k) => { const a = from + (to - from) * k / many; return at(Math.cos(a) * q, Math.sin(a) * q); });
  let shape, folded, holes = [];
  if (type === 0) { // Part of a gear.
    const teeth = [], span = 3.7, many = r > 0.2 ? 7 : 5; for (let k = 0; k < many; k++) for (const [t, q] of [[0.08, 0.78], [0.2, 1.02], [0.55, 1.02], [0.68, 0.78]]) { const a = (k + t) / many * span; teeth.push(at(Math.cos(a) * q, Math.sin(a) * q)); }
    shape = [...teeth, ...ring(0.46, 0, span, 12).reverse()];
  } else if (type === 1) { shape = [[-0.9, -0.5], [-0.1, -0.72], [0.12, -0.5], [0.78, -0.62], [0.9, 0.3], [0.42, 0.42], [0.3, 0.7], [-0.7, 0.5]].map(q => at(...q)); folded = [[0.12, -0.5], [0.78, -0.62], [0.9, 0.3], [0.42, 0.42]].map(q => at(...q)); holes = [at(-0.6, -0.2), at(-0.45, 0.28)]; } // A torn plate.
  else if (type === 2) { shape = [[-1, -0.32], [-0.2, -0.05], [0.25, -0.5], [1, -0.28], [0.95, 0.06], [0.32, -0.12], [-0.12, 0.36], [-1, 0.04]].map(q => at(...q)); folded = [[-0.2, -0.05], [0.25, -0.5], [0.32, -0.12], [-0.12, 0.36]].map(q => at(...q)); } // A kinked strip.
  else { shape = [[-1, -0.06], [-0.5, -0.1], [-0.36, -0.28], [-0.08, -0.28], [0.08, -0.13], [0.55, -0.2], [1.05, 0], [0.55, 0.2], [0.08, 0.13], [-0.08, 0.28], [-0.36, 0.28], [-0.5, 0.1], [-1, 0.06]].map(q => at(...q)); holes = [at(-0.22, 0)]; } // A clock hand.
  pen([...shape, shape[0]], 5); wash(C.abyss, 0.95, rock); area([shape]); lift((i, a) => { if (rock[i] > 0) { paint.put(i, BRASS, a * rock[i]); shine.add(i, C.bronze, 0.03 * a * rock[i] * (1 - deep[i])); } });
  if (folded) { area([folded]); wash(C['bronze-dark'], 0.6, rock); }
  for (const [u, v] of holes) { dot(u, v, r * 0.09 + 0.008); wash(C.abyss, 1, rock); }
  // The upper edges catch the light.
  for (let k = 0; k < shape.length; k++) { const [a, b] = [shape[k], shape[(k + 1) % shape.length]]; if (b[0] - a[0] > Math.abs(b[1] - a[1]) * 0.35) { pen([a, b], 1.8); wash(light('#e6cf94'), 0.85, rock); } }
  if (r > 0.16 && hash(n, 2, 210) > 0.5) glints.push(shape[2]);
}

// Built by a player: dressed stones, one to a Block, straight and neat, with a cap on top.
const board = blend(light('#3a352c'), C.cloth, 0.35);
each((x, y, c) => {
  if (c !== 'b') return;
  area([[[x, y], [x + 1, y], [x + 1, y + 1], [x, y + 1]]]); wash(board, 1);
  for (let k = 0; k < 2; k++) {
    const l = x + k * 0.5, tone = hash(l * 2, 4, 110);
    area([[[l + 0.02, y], [l + 0.48, y], [l + 0.48, y + 1], [l + 0.02, y + 1]]]); wash(blend(board, blend(UMBER, C.mid, 0.3), 0.25 + 0.4 * tone), 1);
    for (let g = 0; g < 2; g++) { const u = l + 0.13 + 0.2 * g + 0.05 * hash(l * 2, g, 111); pen(Array.from({ length: 6 }, (_, q) => [u + 0.025 * noise(u * 9, (y + q / 5) * 1.3, 112), y + q / 5]), 1.2); wash(C.abyss, 0.35); }
    pen([[l + 0.03, y], [l + 0.03, y + 1]], 1.2); wash(PALE, 0.16); pen([[l, y], [l, y + 1]], 2.6); wash(C.abyss, 0.9);
    if (y === 10 || y === 12) { dot(l + 0.25, y + (y === 10 ? 0.35 : 0.72), 0.028); wash(C.steel, 0.6); }
  }
});
each((x, y, c) => {
  if (c !== 'b') return;
  for (const [row, at] of [[10, 0.35], [12, 0.72]]) if (y === row) { area([[[x, y + at - 0.09], [x + 1, y + at - 0.09], [x + 1, y + at + 0.09], [x, y + at + 0.09]]]); wash(blend(board, UMBER, 0.55), 1); pen([[x, y + at - 0.08], [x + 1, y + at - 0.08]], 1.6); wash(PALE, 0.3); pen([[x, y + at + 0.1], [x + 1, y + at + 0.1]], 2.4); wash(C.abyss, 0.8); for (const q of [0.25, 0.75]) { dot(x + q, y + at, 0.03); wash(C.steel, 0.7); } }
  // Shadow of the roof and the wall on the boards.
  const dark = (from, to, way) => { for (let j = 0; j < B; j++) for (let i = 0; i < B; i++) { const t = way ? i / B : j / B, p = (y * B + j) * W + x * B + i; paint.put(p, C.abyss, 0.6 * (1 - smooth(from, to, t))); } };
  if (!'b'.includes(letter(x, y - 1))) dark(0, 0.6, 0);
  if (kind(x - 1, y)) dark(0, 0.5, 1);
});
each((x, y, c) => {
  if (c !== 'B') return;
  const tone = hash(x, y, 120), face = blend(grey(C.far, 0.85), UMBER, 0.3 + 0.35 * tone).map(v => v * (0.62 + 0.2 * tone)), box = (l, t, r, b) => [[[x + l, y + t], [x + r, y + t], [x + r, y + b], [x + l, y + b]]];
  const capped = !solid(x, y - 1), t = capped ? 0.2 : 0;
  area(box(0, 0, 1, 1)); wash(C.abyss, 1);
  area(box(0.03, t + 0.03, 0.97, 0.97)); wash(face, 1);
  pen([[x + 0.05, y + 0.95], [x + 0.05, y + t + 0.055], [x + 0.95, y + t + 0.055]], 2); wash(PALE, 0.3);
  pen([[x + 0.95, y + t + 0.07], [x + 0.95, y + 0.95], [x + 0.06, y + 0.95]], 2.6); wash(C.abyss, 0.45);
  // Marks of the chisel along its margins, and a few pits.
  for (let k = 0; k < 9; k++) { const u = x + 0.12 + k * 0.095 + 0.02 * hash(x * 9 + k, y, 121), low = 0.05 + 0.03 * hash(x * 9 + k, y, 122); pen([[u, y + t + 0.09], [u - 0.012, y + t + 0.09 + low]], 1.6); wash(C.abyss, 0.34); pen([[u, y + 0.91], [u + 0.012, y + 0.91 - low]], 1.6); wash(C.abyss, 0.34); }
  for (let k = 0; k < 6; k++) { dot(x + 0.2 + 0.6 * hash(x * 9 + k, y, 123), y + t + 0.24 + (0.5 - t) * hash(x * 9 + k, y, 124), 0.012 + 0.012 * hash(k, x, 125)); wash(C.abyss, 0.45); }
  if (capped) { area(box(-0.0, 0, 1.0, 0.18)); wash(blend(face, PALE, 0.22), 1); pen([[x, y + 0.185], [x + 1, y + 0.185]], 2.4); wash(C.abyss, 0.9); }
});

// Cracks: pale and branching in stone, dents in silt.
function crack(x, y, a, long, wide) {
  const pts = [[x, y]]; let turn = a;
  const steps = Math.ceil(long / 0.1);
  for (let k = 0; k < steps; k++) { turn += (hash(x * 97 + k, y * 89, 130) - 0.5) * 1.1; x += Math.cos(turn) * 0.1; y += Math.sin(turn) * 0.1; pts.push([x, y]); if (k > 0 && wide > 1.6 && hash(x * 97, y * 89 + k, 131) > 0.62) crack(x, y, turn + (hash(k, x * 50, 132) > 0.5 ? 0.9 : -0.9), long * 0.45, wide * 0.55); }
  pen(pts, t => wide * 2.1 * (1 - t * 0.8)); wash(C.abyss, 0.85, ground); pen(pts, t => wide * (1 - t * 0.75)); wash(C.steel, 0.95, ground);
}
const grains = [];
each((x, y, c) => {
  if (c !== 'x') return;
  if (kind(x, y) === 'stone') { for (let k = 0; k < 5; k++) crack(x + 0.42, y + 0.5, k * 1.26 + 0.4, 0.46, 2.4); return; }
  for (let k = 0; k < 4; k++) {
    // Where the blade went in: a gouge, open towards the one who digs, with a pale lower lip.
    const v = y + 0.14 + 0.23 * k + 0.08 * hash(x, y * 7 + k, 141), long = 0.42 + 0.4 * hash(x, y * 7 + k, 140), tilt = 0.24 * (hash(k, y, 142) - 0.5), cut = d => Array.from({ length: 7 }, (_, n) => [x + 0.03 + long * n / 6, v + d + tilt * n / 6 + 0.05 * Math.sin(n / 6 * Math.PI)]);
    pen(cut(0), t => 9 * (1 - t) ** 0.7 + 1); wash(C.abyss, 0.8, ground); pen(cut(0.075), t => 2.6 * (1 - t) + 0.4); wash(UMBER_PALE, 0.95, ground);
  }
  for (let k = 0; k < 9; k++) grains.push([x - 0.02 - 0.3 * hash(k, y, 143), y + 0.1 + 0.95 * hash(k, y, 144), 0.014 + 0.02 * hash(k, y, 145)]);
});

// ---------------------------------------------------------------- The edges
const above = p => p.s.ny < 0, below = p => p.s.ny > 0;
// Short pen strokes from the edge of the stone inwards, as in the drawings of the hall.
for (const p of pieces) {
  if (p.style !== 'stone') continue;
  const [[ax, ay], [bx, by]] = p, long = Math.hypot(bx - ax, by - ay), nx = (by - ay) / long, ny = -(bx - ax) / long;
  for (let k = 0; k < long * 7; k++) { const t = (k + hash(ax * 90 + k, ay * 70, 150)) / (long * 7), deepen = 0.07 + 0.2 * hash(ax * 90 + k, ay * 70, 151) ** 2, x = mix(ax, bx, t) - nx * 0.05, y = mix(ay, by, t) - ny * 0.05; if (hash(ax * 90 + k, ay * 70, 152) < 0.45) continue; pen([[x, y], [x - nx * deepen + 0.03, y - ny * deepen]], q => 1.9 * (1 - q)); wash(EDGE, 0.26, rock); }
}
// The unbroken pale line of everything a thread holds on to.
const FIRM = new Set(['stone', 'built']), rim = new Float32Array(N);
for (const p of pieces) if (FIRM.has(p.style)) { const w = above(p) ? 3.6 : 2.9; pen([p[0], p[1]], w); lift((i, a) => { rim[i] = Math.max(rim[i], a * (above(p) ? 1 : below(p) ? 0.8 : 0.72)); }); }
for (let i = 0; i < N; i++) if (rim[i] > 0) { paint.put(i, EDGE, rim[i]); shine.add(i, C.edge, 0.035 * rim[i]); deep[i] *= 1 - rim[i]; }

// Loose ground has no line: dots of light on top, crumbs below.
for (const p of pieces) {
  if (FIRM.has(p.style)) continue;
  const [[ax, ay], [bx, by]] = p, h = k => hash(ax * 113, ay * 127, 160 + k), long = Math.hypot(bx - ax, by - ay);
  if (above(p) && p.style !== 'rubble' && h(0) > 0.38) { pen([[ax, ay + 0.02], [mix(ax, bx, 0.62), mix(ay, by, 0.62) + 0.02]], 2.4); wash(UMBER_PALE, 0.85); }
  if (!above(p) && long < 0.3) {
    const under = below(p), many = under ? (p.style === 'rubble' ? 3 : 2) : 1;
    for (let k = 0; k < many; k++) if (h(k + 3) > (under ? 0.25 : 0.6)) { const t = h(k + 6), out = 0.07 * h(k + 9), r = 0.012 + 0.03 * h(k + 12) ** 2; dot(mix(ax, bx, t) + p.s.nx * out, mix(ay, by, t) + p.s.ny * out, r); wash(blend(UMBER_DARK, UMBER_PALE, h(k + 15) * 0.8), 1); }
    if (under && h(20) > 0.94) grains.push([ax, ay + 0.15 + 0.9 * h(21), 0.013 + 0.012 * h(22)]);
  }
}
for (const [x, y, r] of grains) { dot(x, y, r); wash(UMBER_PALE, 0.9, air); }

// Grass on natural ground that has a floor, and roots and drips under stone.
for (const p of pieces) {
  const [[ax, ay], [bx, by]] = p, long = Math.hypot(bx - ax, by - ay);
  if (above(p) && (p.style === 'stone' || p.style === 'silt')) for (let k = 0; k < long * 13; k++) {
    const t = (k + hash(ax * 70 + k, ay * 60, 170)) / (long * 13), x = mix(ax, bx, t), y = mix(ay, by, t), clump = noise(x * 0.9, y, 172); if (clump < 0.02) continue;
    const tall = (0.06 + 0.2 * clump) * (0.6 + 0.8 * hash(ax * 70 + k, ay * 60, 171)), lean = 0.09 * (hash(ax * 70 + k, ay * 60, 173) - 0.35);
    pen([[x, y + 0.03], [x + lean * 0.4, y - tall * 0.6], [x + lean * 1.4, y - tall]], q => 2.8 * (1 - q) + 0.5); wash(blend(C.verdigris, C.ink, 0.78), 1);
    if (k % 3 === 0) { pen([[x + lean * 0.4, y - tall * 0.6], [x + lean * 1.4, y - tall]], 1); wash(PALE, 0.35); }
  }
  if (below(p) && p.style === 'stone') for (let k = 0; k < 2; k++) {
    const h = q => hash(ax * 80 + k, ay * 75, 180 + q); if (h(0) < 0.62) continue;
    const x = mix(ax, bx, h(1)), y = mix(ay, by, h(1)), tall = 0.18 + 0.75 * h(2) ** 2;
    pen(Array.from({ length: 7 }, (_, q) => [x + 0.09 * noise(x * 3, q * 0.5, 185) * q / 6, y - 0.03 + tall * q / 6]), q => 2.6 * (1 - q * 0.8)); wash(blend(C.ink, C.mid, 0.25), 1);
    if (h(3) > 0.6) { dot(x + 0.09 * noise(x * 3, 3, 185), y + tall, 0.022); wash(PALE, 0.7); }
  }
}
say('edges, grass and crumbs');

// ---------------------------------------------------------------- Things
const timber = []; each((x, y, c) => { if (c === '=') timber.push([x, y]); });
{
  const x0 = Math.min(...timber.map(t => t[0])), x1 = Math.max(...timber.map(t => t[0])) + 1, y = timber[0][1], WOOD = blend(light('#5b4c37'), C.cloth, 0.2);
  for (const [at, way] of [[x0 + 0.45, 1], [x1 - 0.45, -1]]) { const brace = [[at, y + 0.95], [at + way * 0.62, y + 0.27]]; pen(brace, 10); wash(C.abyss, 1); pen(brace, 6); wash(blend(WOOD, C.abyss, 0.35), 1); area([[[at - 0.09, y + 0.2], [at + 0.09, y + 0.2], [at + 0.09, y + 1.1], [at - 0.09, y + 1.1]]]); wash(C.abyss, 1); area([[[at - 0.05, y + 0.2], [at + 0.05, y + 0.2], [at + 0.05, y + 1.06], [at - 0.05, y + 1.06]]]); wash(blend(WOOD, C.abyss, 0.3), 1); }
  area([[[x0, y], [x1, y], [x1 - 0.03, y + 0.3], [x0 + 0.03, y + 0.3]]]); wash(C.abyss, 1);
  const cuts = [x0 + 0.02, x0 + 1.55, x0 + 2.7, x1 - 0.02];
  for (let k = 0; k < 3; k++) {
    const [l, r] = [cuts[k] + 0.02, cuts[k + 1] - 0.02]; area([[[l, y + 0.03], [r, y + 0.03], [r, y + 0.26], [l, y + 0.26]]]); wash(blend(WOOD, UMBER_PALE, 0.25 * hash(k, 1, 190)), 1);
    for (let g = 0; g < 3; g++) { pen(Array.from({ length: 9 }, (_, q) => [mix(l + 0.05, r - 0.05, q / 8), y + 0.09 + g * 0.055 + 0.02 * noise(l + q * 0.4, g * 5, 191)]), 1.1); wash(C.abyss, 0.45); }
    for (const q of [l + 0.09, r - 0.09]) { dot(q, y + 0.14, 0.03); wash(C.steel, 0.75); }
  }
  pen([[x0, y + 0.015], [x1, y + 0.015]], 3.4); lift((i, a) => { paint.put(i, EDGE, a); shine.add(i, C.edge, 0.035 * a); });
  pen([[x0 + 0.02, y], [x0 + 0.03, y + 0.29], [x1 - 0.03, y + 0.29], [x1 - 0.02, y]], 2.2); wash(C.edge, 0.6);
}
{ // The street lamp of the drowned city.
  const POST = C.ink.map(v => v * 0.6), x = LAMP[0], foot = ly + 1, [, top] = LAMP, at = pts => pts.map(([u, v]) => [x + u, v]), shape = (pts, c = POST) => { const all = at([...pts, ...pts.slice().reverse().map(([u, v]) => [-u, v])]); area([all]); wash(c, 1); return all; };
  const post = shape([[0.34, foot], [0.34, foot - 0.1], [0.22, foot - 0.16], [0.17, foot - 0.42], [0.075, foot - 0.52], [0.055, top + 0.62], [0.13, top + 0.56], [0.13, top + 0.48], [0.05, top + 0.42], [0.2, top + 0.34]]);
  pen(post.slice(0, 10), 1.8); wash(C.edge, 0.3); pen(post.slice(10), 1.4); wash(C.edge, 0.2);
  for (const v of [0.9, 1.35]) { area([at([[-0.1, foot - v], [0.1, foot - v], [0.1, foot - v - 0.07], [-0.1, foot - v - 0.07]])]); wash(POST, 1); pen(at([[-0.1, foot - v - 0.07], [0.1, foot - v - 0.07]]), 1.5); wash(C.edge, 0.3); }
  const glass = at([[-0.17, top + 0.34], [-0.25, top - 0.22], [0.25, top - 0.22], [0.17, top + 0.34]]);
  area([glass]); lift((i, a) => { paint.put(i, [0, 0, 0], a); shine.add(i, light('#ffd98f'), a * 0.62); });
  halo(x, top + 0.1, 0.42); lift((i, a) => shine.add(i, light('#fff2cf'), a * 1.1));
  halo(x, top, 1.7); glows(light('#ffdf9e'), 0.16);
  for (const u of [-0.21, 0, 0.21]) { pen(at([[u * 0.8, top + 0.34], [u * 1.19, top - 0.22]]), u ? 3.4 : 2.2); lift((i, a) => { paint.put(i, POST, a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a * 0.9; }); }
  for (const [pts, line] of [[[[-0.34, top - 0.2], [0.34, top - 0.2], [0.27, top - 0.29], [-0.27, top - 0.29]], [0, 1]], [[[-0.27, top - 0.28], [0.27, top - 0.28], [0.07, top - 0.56], [0.03, top - 0.72], [0, top - 0.78], [-0.03, top - 0.72], [-0.07, top - 0.56]], [1, 6]], [[[-0.23, top + 0.32], [0.23, top + 0.32], [0.17, top + 0.42], [-0.17, top + 0.42]], [0, 1]]]) {
    area([at(pts)]); lift((i, a) => { paint.put(i, POST, a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a; }); pen(at(pts.slice(line[0], line[1] + 1)), 1.8); wash(C.edge, 0.3);
  }
}
/** A lampcap: a mushroom whose cap is a pleated lamp shade. The light sits under it. */
function lampcap(x, foot, s, lean) {
  const cx = x + lean, cy = foot - s, half = 0.44 * s, tall = 0.42 * s;
  const stem = curve([[x - 0.05 * s, foot], [x - 0.035 * s + lean * 0.3, foot - 0.45 * s], [cx - 0.045 * s, cy + 0.12 * s]], 6), other = curve([[x + 0.07 * s, foot], [x + 0.045 * s + lean * 0.3, foot - 0.45 * s], [cx + 0.045 * s, cy + 0.12 * s]], 6);
  area([[...stem, ...other.reverse()]]); lift((i, a) => { paint.put(i, blend(C.fog, C.paper, 0.4), a); shine.add(i, C.fog, 0.05 * a); });
  const dome = Array.from({ length: 13 }, (_, k) => { const a = Math.PI * (1 + k / 12); return [cx + Math.cos(a) * half, cy + 0.1 * s + Math.sin(a) * tall]; }), hem = Array.from({ length: 13 }, (_, k) => [cx + half * (1 - k / 6), cy + 0.1 * s + 0.045 * s * Math.abs(Math.sin(k / 12 * Math.PI * 6))]);
  halo(cx, cy + 0.2 * s, 1.15 * s); glows(light('#cfeee2'), 0.3);
  area([[...dome, ...hem]]); lift((i, a) => { paint.put(i, blend(C.haze, C.verdigris, 0.35), a); for (let k = 0; k < 3; k++) shine.rgb[i * 3 + k] *= 1 - a; const v = ((Math.floor(i / W) + 0.5) / B - cy + tall) / (tall + 0.1 * s); shine.add(i, light('#cdeedd'), a * 0.42 * smooth(0.35, 1.05, v)); });
  for (let k = 1; k < 6; k++) { const u = -1 + k / 3; pen(curve([[cx + u * half * 0.12, cy + 0.1 * s - tall * 0.99], [cx + u * half * 0.75, cy - tall * 0.42], [cx + u * half, cy + 0.12 * s]], 5), 1.5); wash(C.ink, 0.6); }
  pen(dome, 2); wash(C.steel, 0.8); pen(hem, 2.6); lift((i, a) => shine.add(i, light('#e8fff4'), a * 0.55));
}
lampcap(CAP[0] + 0.42, my + 1.02, 0.42, 0.05); lampcap(CAP[0] - 0.4, my + 1.02, 0.3, -0.05); lampcap(CAP[0], my + 1.02, 0.8, 0.03);
for (const [x, y] of glints) { for (const [u, v] of [[1, 0], [0, 1]]) { pen([[x - u * 0.09, y - v * 0.09], [x, y], [x + u * 0.09, y + v * 0.09]], t => 2.6 * Math.sin(Math.PI * t)); lift((i, a) => { const l = lightAt(i % W, Math.floor(i / W), [0, 0, 0]); shine.add(i, light('#fff0c4'), a * clamp(0.3 + l[1] * 2)); }); } }
say('timber, lamp and lampcaps');

// ---------------------------------------------------------------- Light falls on the paint
const out = new Sheet(), l = [0, 0, 0], INK = C.ink.map(v => v * 0.8);
for (let i = 0; i < N; i++) {
  lightAt(i % W, Math.floor(i / W), l);
  const body = Math.max(ground[i], cover[i]), free = 1 - body, misty = free * (1 - 0.6 * smooth(0.47, 0.53, open[i]));
  for (let k = 0; k < 3; k++) {
    const o = i * 3 + k, fall = l[k] * mix(2, 3.4, body * (1 - rim[i])), v = paint.rgb[o] * (DARK[k] * 11 + fall / (1 + 0.35 * rim[i] * fall));
    out.rgb[o] = mix(v, INK[k], deep[i]) + shine.rgb[o] + misty * l[k] * 0.016;
  }
}
say('lit');

// ---------------------------------------------------------------- Those who live here: they carry their own light, so they are laid on last
const sheets = new Map(), sheet = name => { if (!sheets.has(name)) { const list = JSON.parse(readFileSync(join(resources, name + '.json'), 'utf8')); sheets.set(name, { picture: readPng(join(resources, name + '.png')), parts: Object.fromEntries(list.parts.map(p => [p.name, p])), per: list.pixelsPerUnit }); } return sheets.get(name); };
const lay = (name, part, at, clear = 1, tint) => { const s = sheet(name); place(s.picture, s.parts[part], { ...at, scale: (at.size ?? 1) / s.per }, (i, c, a) => out.put(i, tint ? c.map((v, k) => v * tint[k]) : c, a * clear)); };
const Rig = load(join(root, 'docs/design-system/art/lantern-rig.js')), { Puppet } = load(join(root, 'docs/design-system/art/lantern-motion.js'));
function figure(who, x, foot, face, act, time) {
  const puppet = new Puppet(); for (let k = 0; k < 90; k++) puppet.update(1 / 60, 0, 0);
  if (act) { puppet.act(act); for (let k = 0; k < Math.round(time * 60); k++) puppet.update(1 / 60, 0, 0); }
  for (const p of Rig.place(who, puppet.pose)) if (p.part !== 'glow') lay('Figures/' + who, p.part, { x: x + face * p.x * 0.008, y: foot + p.y * 0.008, turn: face * p.turn, sx: face * p.sx, sy: p.sy, size: 0.8 }, p.alpha);
}
const soft = (x, y, r, c, a) => { halo(x, y, r); lift((i, q) => out.add(i, c, q * a)); };
{
  const chain = sheet('Drawn/room').parts['hanging-chain'], top = 2, end = HOOK[1] - 0.5; // The ceiling over the hook is two Blocks up.
  for (let y = end; y > top - 0.1; y -= chain.height / 100) lay('Drawn/room', 'hanging-chain', { x: HOOK[0], y: y - chain.height / 100 }, 1, [1.4, 1.4, 1.4]);
  soft(...HOOK, 1.1, C.thread, 0.16); lay('Drawn/signs', 'hook', { x: HOOK[0], y: HOOK[1], size: 0.62 });
}
soft(wx + 0.5, wy + 0.12, 1.5, light(token.wick), 0.16); figure('wick', wx + 0.5, wy + 1, 1);
soft(rx + 0.45, ry + 0.02, 1.2, light(token.reed), 0.13); figure('reed', rx + 0.42, ry + 1, 1, 'attack', 0.05);
lay('Figures/reed', 'slash', { x: rx + 0.42, y: ry + 0.55, size: 0.92 }, 0.8);
lay('Drawn/signs', 'sliver', { x: rx + 1.85, y: ry + 0.28, turn: -150 }, 0.9); lay('Drawn/signs', 'sliver', { x: rx + 1.8, y: ry + 0.75, turn: 160 }, 0.9);

// ---------------------------------------------------------------- To the screen
const data = Buffer.alloc(N * 4), LINEAR8 = Array.from({ length: 256 }, (_, i) => toLinear(i / 255));
for (let i = 0; i < N; i++) { for (let k = 0; k < 3; k++) { const v = out.rgb[i * 3 + k]; data[i * 4 + k] = clamp(Math.round(255 * fromLinear(v < 0.6 ? v : 0.6 + 0.4 * (1 - Math.exp(-(v - 0.6) / 0.4))) + (hash(i % W, Math.floor(i / W), k) - 0.5)), 0, 255); } data[i * 4 + 3] = 255; }
writePng(join(here, 'way-a.png'), { width: W, height: H, data });
say(`way-a.png, ${Math.round(process.memoryUsage().rss / 1048576)} MB of memory`);

if (process.argv.includes('--measure')) {
  // The true edge is the border of the Blocks. Every point of the drawn one, against it. Corners are cut, so they count apart.
  const worst = {};
  for (const p of pieces) for (let k = 0; k < 4; k++) {
    const x = mix(p[0][0], p[1][0], k / 4), y = mix(p[0][1], p[1][1], k / 4); if (x < 0 || y < 0 || x > COLS || y > ROWS || p.style === 'rubble') continue;
    let near = 9;
    for (let j = Math.floor(y) - 1; j <= y + 1; j++) for (let i = Math.floor(x) - 1; i <= x + 1; i++) for (const [dx, dy] of around) if (solid(i, j) && !solid(i + dx, j + dy)) { const ex = i + (dx > 0), ey = j + (dy > 0), d = dx ? Math.hypot(x - ex, y - clamp(y, j, j + 1)) : Math.hypot(x - clamp(x, i, i + 1), y - ey); near = Math.min(near, d); }
    const corner = Math.hypot(x - Math.round(x), y - Math.round(y)) < 0.3 && new Set([[0, 0], [-1, 0], [0, -1], [-1, -1]].map(([i, j]) => solid(Math.round(x) + i, Math.round(y) + j))).size > 1 && [[0, 0], [-1, 0], [0, -1], [-1, -1]].filter(([i, j]) => solid(Math.round(x) + i, Math.round(y) + j)).length % 2 === 1;
    const name = p.style + (corner ? ' corner' : above(p) ? ' top' : ''); worst[name] = Math.max(worst[name] ?? 0, near);
  }
  for (const b of balls) for (const [x, y] of pebble(b)) if (!solid(Math.floor(x), Math.floor(y))) { const d = Math.min(...[[Math.ceil(x) - x, 1, 0], [x - Math.floor(x), -1, 0], [Math.ceil(y) - y, 0, 1], [y - Math.floor(y), 0, -1]].map(([d, i, j]) => solid(Math.floor(x) + i, Math.floor(y) + j) ? d : 9)); if (d < 9) worst['rubble stones out'] = Math.max(worst['rubble stones out'] ?? 0, d); }
  console.log('Furthest from the true edge, in Blocks:', Object.entries(worst).map(([k, v]) => `${k} ${v.toFixed(3)}`).join(', '));
  // The same distance as in check-colours.mjs: under 8 is the same colour to the eye.
  const lab = ([r, g, b]) => { const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
  const dangers = ['slam', 'sweep', 'toll', 'snare'].map(d => [d, lab(C['danger-' + d])]), least = dangers.map(([d]) => [d, 1e9]); let same = 0;
  for (let i = 0; i < N; i++) { const q = lab([0, 1, 2].map(k => LINEAR8[data[i * 4 + k]])); let bad = false; dangers.forEach(([, m], n) => { const d = 100 * Math.hypot(q[0] - m[0], q[1] - m[1], q[2] - m[2]); if (d < least[n][1]) least[n] = [least[n][0], d, i % W, Math.floor(i / W), '#' + data.subarray(i * 4, i * 4 + 3).toString('hex')]; if (d < 8) bad = true; }); if (bad) same++; }
  console.log(`Pixels in the colour of a danger: ${same}. Closest:`, least.map(([d, v, x, y, c]) => `${d} ${v.toFixed(1)} (${c} at ${x}, ${y})`).join(', '));
}
