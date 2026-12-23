// Way B: the game counts in half Blocks. Boulders, broken masonry and tongues of silt lie under the grid, and the half Blocks simply cut through them.
import { B, W, N, clamp, mix, smooth, blend, hash, noise, hills, lift, pen, nearest } from './brush.mjs';
import { C, COLS, PALE, ROWS, STONE, UMBER, UMBER_DARK, UMBER_PALE, around, borders, deep, dug, each, edge, fill, grey, ground, inBuilt, inStone, kind, letter, paint, pieces, say, wash } from './cave.mjs';
import { HOOK } from './lamps.mjs';
import { boards, cracks, dressed, ore } from './made.mjs';
import { above, drawLines, fallen, findFeet, grass, topLine } from './trim.mjs';

// ---------------------------------------------------------------- The finer grid
const PAST = 8, WIDE = COLS * 2 + 2 * PAST, HIGH = ROWS * 2 + 2 * PAST;
const natural = k => k && k !== 'built';
/** The cave in half Blocks. Slopes are left out: they were air before. */
let grid = Array.from({ length: HIGH }, (_, j) => Array.from({ length: WIDE }, (_, i) => { const x = (i - PAST) >> 1, y = (j - PAST) >> 1; return letter(x, y) === 'q' ? undefined : kind(x, y); }));
const at = (x, y) => grid[clamp(y + PAST, 0, HIGH - 1)][clamp(x + PAST, 0, WIDE - 1)];
/** Air that must stay as it is: what a player dug or built, and room round everything that stands in the cave. */
const kept = (x, y) => { const c = letter(x >> 1, y >> 1); return 'tRbB=LWmo'.includes(c) || Math.abs((x + 0.5) / 2 - HOOK[0]) < 1.2 && y < HOOK[1] * 2 || around.some(([i, j]) => 'tRbBx'.includes(letter((x + i) >> 1, (y + j) >> 1))); };
/** Nature does not know the grid: ceilings and walls move in or out by one half Block here and there. Tops stay as they are, so they are level. */
function grow() {
  const roof = (x, y) => natural(at(x, y - 1)), wall = (x, y) => natural(at(x - 1, y)) ? -1 : natural(at(x + 1, y)) ? 1 : 0, floor = (x, y) => natural(at(x, y + 1));
  const next = grid.map(r => r.slice()), put = (x, y, k) => { next[y + PAST][x + PAST] = k; };
  for (let y = 0; y < ROWS * 2; y++) for (let x = 0; x < COLS * 2; x++) {
    const k = at(x, y), rough = noise(x * 0.43 + 0.2, y * 0.43, 404), h = hash(x, y, 401);
    if (!k && !kept(x, y) && !floor(x, y)) {
      const side = wall(x, y);
      if (roof(x, y) && side) { if (h < 0.85) put(x, y, at(x, y - 1)); } // A corner of the roof fills up.
      else if (roof(x, y) && rough > 0.08) put(x, y, at(x, y - 1));
      else if (side && rough > 0.12 && !floor(x, y + 1)) put(x, y, at(x + side, y));
    } else if (natural(k) && at(x, y - 1) && at(x, y - 2)) { // Never the top of anything, nor what carries it: tops stay level.
      const open = around.filter(([i, j]) => !at(x + i, y + j)); if (!open.length || open.some(([i, j]) => kept(x + i, y + j)) || 'xv'.includes(letter(x >> 1, y >> 1))) continue;
      if (open.length > 1 ? h < 0.7 : rough < -0.12) put(x, y, undefined);
    }
  }
  grid = next;
  // No half Block may hang alone, and no hole of one half Block may stay.
  for (let y = 0; y < ROWS * 2; y++) for (let x = 0; x < COLS * 2; x++) { const all = around.map(([i, j]) => at(x + i, y + j)), full = all.filter(natural).length; if (natural(at(x, y)) && full < 2) put(x, y, undefined); else if (!at(x, y) && full > 2 && !kept(x, y)) put(x, y, all.find(natural)); }
  // Two kinds of natural ground also meet in half Blocks.
  const kinds = next.map(r => r.slice());
  for (let y = 0; y < ROWS * 2; y++) for (let x = 0; x < COLS * 2; x++) { const k = at(x, y), other = around.map(([i, j]) => at(x + i, y + j)).find(q => natural(q) && q !== k); if (natural(k) && other && noise(x * 0.4, y * 0.4, 403) > 0.22 && !'xv'.includes(letter(x >> 1, y >> 1)) && around.every(([i, j]) => at(x + i, y + j))) kinds[y + PAST][x + PAST] = other; }
  grid = kinds;
}
export const halves = true;
export let ceiling = 2;
export const truth = () => borders(at, { size: 0.5, cut: null });
export function shape() {
  grow();
  const rounds = truth(); findFeet(rounds);
  for (const r of rounds) for (const s of r) pieces.push(Object.assign([[s.x, s.y], [s.x + s.dx, s.y + s.dy]], { s, style: s.body !== 'built' && dug(...s.air) ? 'dug' : s.body }));
  fill(ground, rounds.map(r => r.map(s => [s.x, s.y])));
  Object.assign(edge, nearest(pieces, 2.4));
  each((x, y, c) => { if (c === 'B') fill(inBuilt, [[[x, y], [x + 1, y], [x + 1, y + 1], [x, y + 1]]]); });
  ceiling = (() => { let y = Math.floor(HOOK[1] * 2); while (y > 0 && !at(Math.floor(HOOK[0] * 2), y)) y--; return (y + 1) / 2; })();
  say(`${rounds.length} bodies, ${pieces.length} pieces of edge`);
}

// ---------------------------------------------------------------- The large shapes
/**
 * Shapes that fill the plane, about `wide` x `high` Blocks each. Says for a place: the number of its shape, how far off the
 * shape's own outline is (corners are round), and which way the nearest side of the outline looks.
 */
function heap(x, y, { wide, high, round, seed, loose = 0.8 }) {
  const u = x / wide, v = y / high, cy = Math.floor(v), seeds = [];
  for (let j = cy - 2; j <= cy + 2; j++) { const shift = 0.5 * (j & 1), cx = Math.floor(u - shift); for (let i = cx - 2; i <= cx + 2; i++) { const px = i + shift + 0.5 + loose * (hash(i, j, seed) - 0.5), py = j + 0.5 + loose * 0.8 * (hash(i, j, seed + 1) - 0.5); seeds.push([(u - px) ** 2 + (v - py) ** 2, px, py, i, j]); } }
  let own = seeds[0]; for (const s of seeds) if (s[0] < own[0]) own = s;
  let sum = 0, near = 9, nx = 0, ny = 0;
  for (const s of seeds) {
    if (s === own) continue;
    const dx = s[1] - own[1], dy = s[2] - own[2], long = Math.hypot(dx, dy), far = (s[0] - own[0]) / (2 * long), k = Math.hypot(dx / long / wide, dy / long / high), d = far / k;
    if (d > 4) continue; sum += Math.exp(-d / round); if (d < near) { near = d; nx = dx / long / wide / k; ny = dy / long / high / k; }
  }
  return { n: hash(own[3], own[4], seed + 2), far: Math.max(0, -round * Math.log(sum)), nx, ny, x: (u - own[1]) * wide, y: (v - own[2]) * high };
}
const LIGHT = [-0.36, -0.93];
/** Light on a shape: its slanting border is bright where it looks up and dark where it looks down, and its face is flat. */
function faced(s, border) { const slant = smooth(border, 0, s.far) * (s.far < border ? 1 : 0), up = s.nx * LIGHT[0] + s.ny * LIGHT[1]; return slant > 0 ? up * mix(0.55, 1, slant) : 0; }

const SEAM = C.abyss.map(v => v * 0.8);
function stone(x, y) {
  const wx = x + 0.22 * noise(x * 0.7, y * 0.7, 410) + 0.05 * noise(x * 2.6, y * 2.6, 411), wy = y + 0.22 * noise(x * 0.7, y * 0.7, 412) + 0.05 * noise(x * 2.6, y * 2.6, 413), s = heap(wx, wy, { wide: 4, high: 2.7, round: 0.1, seed: 420 });
  const dark = smooth(0.075, 0.03, s.far), edgeLight = faced(s, 0.62);
  let tone = 0.34 + 0.3 * s.n + 0.72 * edgeLight + 0.1 * hills(x * 0.8, y * 1.3, 414) - 0.1 * clamp(s.y / 1.5, -1, 1);
  let colour = STONE;
  if (s.n < 0.38) { // Broken masonry: a piece of an old wall, lying as it fell.
    const turn = (hash(Math.floor(s.n * 9999), 1, 415) - 0.5) * 0.9, u = s.x * Math.cos(turn) + s.y * Math.sin(turn), v = -s.x * Math.sin(turn) + s.y * Math.cos(turn), row = Math.floor(v / 0.62 + 40), q = u / 1.15 + 40 + 0.5 * (row & 1), brick = Math.floor(q), t = v / 0.62 + 40 - row, joint = Math.min(Math.min(q - brick, brick + 1 - q) * 1.15, Math.min(t, 1 - t) * 0.62);
    tone += 0.3 * (hash(brick, row, 416) - 0.5) + 0.12 * smooth(0.13, 0.03, t * 0.62) - 0.1;
    if (joint < 0.045) return blend(blend(colour[0], SEAM, 0.75), SEAM, dark);
  }
  const c = blend(colour[0], colour[1], clamp(tone) * 1.05), lit = clamp(edgeLight) * smooth(0.06, 0.09, s.far) * smooth(0.17, 0.1, s.far), foot = smooth(0.62, 0.6, s.far) * smooth(0.56, 0.6, s.far) * clamp(edgeLight * 9 + 0.2);
  return blend(blend(c, PALE, 0.55 * lit + 0.14 * foot), SEAM, dark);
}
function silt(x, y) {
  const wy = y + 0.75 * noise(x * 0.3, y * 0.22, 430) + 0.09 * noise(x * 1.3, y * 1.1, 431), s = heap(x + 0.3 * noise(x * 0.6, y, 432), wy, { wide: 5, high: 0.78, round: 0.06, seed: 440, loose: 0.7 });
  const dark = smooth(0.05, 0.012, s.far), up = faced(s, 0.24), tone = 0.28 + 0.4 * s.n + 0.5 * up + 0.08 * hills(x * 2.4, y * 2.4, 433), c = blend(UMBER_DARK, UMBER, clamp(tone) * 1.05);
  return blend(blend(c, UMBER_PALE, 0.35 * clamp(up) * smooth(0.12, 0.05, s.far)), blend(SEAM, UMBER_DARK, 0.62), dark * 0.85);
}
function rubble(x, y) {
  const s = heap(x + 0.1 * noise(x * 1.7, y * 1.7, 450), y + 0.1 * noise(x * 1.7, y * 1.7, 451), { wide: 0.98, high: 0.86, round: 0.055, seed: 460, loose: 0.95 }), dark = smooth(0.06, 0.02, s.far), up = faced(s, 0.26);
  const c = blend(blend(UMBER, STONE[1], 0.45), UMBER_PALE, 0.1 + 0.4 * s.n), tone = clamp(0.5 + 0.55 * up + 0.12 * hills(x * 2, y * 2, 452));
  return blend(blend(blend(c, UMBER_DARK, 0.65), c, tone), SEAM, dark);
}

export function body() {
  const loose = new Float32Array(N), look = { stone, silt, rubble };
  for (let i = 0; i < N; i++) {
    if (ground[i] <= 0) continue;
    const px = i % W, py = Math.floor(i / W), x = (px + 0.5) / B, y = (py + 0.5) / B, k = at(Math.floor(x * 2), Math.floor(y * 2)); if (!natural(k)) continue;
    deep[i] = smooth(0.3, 1.5, edge.far[i] + 0.16 * noise(x * 1.3, y * 1.3, 80));
    inStone[i] = k === 'stone' ? 1 : 0; loose[i] = 1 - inStone[i];
    paint.put(i, look[k](x, y), 1);
    // The cut: a thin shadow just inside it. No outline is fitted to it.
    const shadow = smooth(0.1, 0, edge.far[i]) * 0.62; for (let q = 0; q < 3; q++) paint.rgb[i * 3 + q] *= 1 - shadow;
  }
  // Where two kinds of ground meet, a thin dark seam.
  for (let i = 2 * W; i < N - 2 * W; i++) if (ground[i] >= 1 && !inBuilt[i] && (Math.abs(inStone[i] - inStone[i - 2]) + Math.abs(inStone[i] - inStone[i + 2]) + Math.abs(inStone[i] - inStone[i - 2 * W]) + Math.abs(inStone[i] - inStone[i + 2 * W])) > 0 && ground[i - 2] * ground[i + 2] * ground[i - 2 * W] * ground[i + 2 * W] >= 1) paint.put(i, C.abyss, 0.7);
  const vein = []; each((x, y, c) => { if (c === 'v') vein.push([x, y]); }); ore(vein);
  say('the ground');
  boards(); dressed(); cracks();
  topLine(); drawLines();
  // The top of loose ground is pale too, but broken, so that nobody takes it for something a thread holds.
  for (const p of pieces) if (above(p) && (p.style === 'silt' || p.style === 'dug' || p.style === 'rubble')) { const [[ax, ay], [bx]] = p; for (let k = 0; k < 3; k++) { const h = q => hash(ax * 20 + k, ay * 20, 470 + q); if (h(0) < 0.35) continue; const l = mix(ax, bx, (k + 0.2 * h(1)) / 3); pen([[l, ay + 0.025], [l + 0.07 + 0.08 * h(2), ay + 0.025]], 2.4); wash(UMBER_PALE, 0.8); } }
  grass(); fallen();
  say('edges and grass');
}
