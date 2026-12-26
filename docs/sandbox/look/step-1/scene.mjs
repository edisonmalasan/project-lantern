// Puts the pictures of this folder together the way the game will: large drawings fixed in the World, light on top. For contact sheets only.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { blend, clamp, mix, smooth, light, hash, place } from '../brush.mjs';
import { C } from '../cave.mjs';
import { layOn } from '../living.mjs';
import { readPng } from '../../../design-system/tools/sheet.mjs';
import { LIFT, open } from './canvas.mjs';
import { GROUND as B, QUARTERS, here } from './list.mjs';

/** Letters of the maps here, and which kind lies over which where two meet: the later one over the earlier. */
export const KINDS = { d: 'rubble', s: 'silt', e: 'soil', t: 'timber', '#': 'stone', b: 'brass', h: 'hard', i: 'cold-iron', f: 'frame' }, ORDER = Object.values(KINDS);
/** Letters of the back walls that somebody built. */
const WALLS = { ',': 'wall-built', ';': 'wall-stone', ':': 'wall-brick', '"': 'wall-glass' }, GLASS = '"';
const INK = C.ink.map(v => v * 0.8), ABYSS = C.abyss;
/** look.md, How bright a picture is shown. On the screen = the pixel in the file x this. d, l: how strong day and lamp light are there, 0 to 1. */
export const FULL = { ground: 1.25, thing: 1.25, wall: 0.9 }, DAY = { bright: [0.79, 0.86, 0.92], dim: [0.3, 0.37, 0.46] }, LAMP = [1.21, 0.97, 0.73], NONE = { plain: [0.066, 0.116, 0.143], brown: [0.096, 0.102, 0.102] };
/** The two whole colours are blended, weighed by their green. The larger number of each colour by itself would turn things pink where lamp and day meet. */
export const shown = (k, full, none, day, d, l) => { const by = q => [none[q] + (full * day[q] - none[q]) * d * d, none[q] + (full * LAMP[q] - none[q]) * l * l], [a, b] = by(1), w = b ** 4 / (a ** 4 + b ** 4), [x, y] = by(k); return x + (y - x) * w; };
/** How strong light is in each Block of a map, 0 to 60, as Lantern/Rules/Light.cs walks it: ten less for each Block of air, fifty for one of ground, 7 for 5 on a slant. from: [[x, y, strength]]. */
export function walk(wide, high, solid, from) {
  const level = new Int32Array(wide * high), take = Int32Array.from(level, (_, i) => solid(i % wide, Math.floor(i / wide)) ? 50 : 10), buckets = []; const put = (i, n) => { if (n > level[i]) { level[i] = n; (buckets[n] ??= []).push(i); } };
  for (const [x, y, n] of from) if (x >= 0 && y >= 0 && x < wide && y < high) put(y * wide + x, n);
  for (let now = buckets.length - 1; now > 0; now--) for (const i of buckets[now] ?? []) { if (level[i] !== now) continue; const x = i % wide, y = Math.floor(i / wide);
    for (let v = -1; v <= 1; v++) for (let u = -1; u <= 1; u++) { const a = x + u, b = y + v; if (!u && !v || a < 0 || b < 0 || a >= wide || b >= high) continue; const lost = u && v ? Math.trunc(Math.max(take[i], Math.min(take[y * wide + a], take[b * wide + x])) * 7 / 5) : take[i]; put(b * wide + a, now - lost); } }
  return level.map(v => Math.min(60, v));
}

/** Brown things would turn green in the blue-green dark, so for them it has no colour. */
const BROWN = new Set(['silt', 'soil', 'brass', 'timber']);
const files = new Map();
export const drawing = name => { if (!files.has(name)) files.set(name, name === 'soil' ? earth() : open(join(here, `ground-${name}.png`))); return files.get(name); };
/** The painted earth of the Meadow: 72.5 pixels for a Block instead of 80. It is seen as bright as its file is. */
const earth = () => { const f = open(join(here, '../../../design-system/art/meadow-cuts/earth-cuts.png')), k = f.width / (16 * B); return { ...f, at: (x, y, out) => f.at(Math.floor(x * k), Math.floor(y * k), out) }; };
const small = new Map(), pieceSheet = name => { if (!small.has(name)) { const list = JSON.parse(readFileSync(join(here, name + '.json'), 'utf8')); small.set(name, { picture: readPng(join(here, name + '.png')), per: list.pixelsPerUnit, parts: Object.fromEntries(list.parts.map(p => [p.name, p])) }); } return small.get(name); };
const FAR = [light('#2d4d56'), light('#3a626b')]; // The far cave behind a hole, above and below: look.md, The view behind.
const sheets = new Map(), edgeSheet = kind => { if (!sheets.has(kind)) { const file = join(here, 'edge-' + kind); sheets.set(kind, { lines: open(file + '.png'), mask: readPng(file + '-mask.png'), parts: Object.fromEntries(JSON.parse(readFileSync(file + '.json', 'utf8')).parts.map(p => [p.name, p])) }); } return sheets.get(kind); };

export class Scene {
  /** rows: a map, one letter for a Block, '.' the back wall, ',' boards of a house, ';' ':' and '"' built of stone, brick and glass, ' ' a torn hole, '~' the open sky. view: what is seen there, a function of the place that fills a colour. day: 'bright' or 'dim', for the light that comes in from the open sky. lamps: [{ at: [x, y], reach }], reach in Blocks. slopes: [[x, y, corner that is solid]]. city: the glass looks at the city, so daylight comes in there. */
  constructor(rows, { lamps = [], inside = 3.2, slopes = [], view = null, day = 'bright', city = false } = {}) {
    const wide = rows[0].length * B, high = rows.length * B;
    Object.assign(this, { rows, lamps, inside, slopes, view, day, wide, high, rgb: new Float32Array(wide * high * 3), paper: { B, W: wide, H: high } });
    const at = (x, y) => rows[clamp(y, 0, rows.length - 1)][clamp(x, 0, rows[0].length - 1)]; this.at = at;
    Object.assign(this, layOn(this, this.paper));
    this.soft = (x, y, r, c, a) => { for (let j = Math.max(0, Math.floor((y - r) * B)); j < Math.min(high, (y + r) * B); j++) for (let i = Math.max(0, Math.floor((x - r) * B)); i < Math.min(wide, (x + r) * B); i++) { const d = Math.hypot((i + 0.5) / B - x, (j + 0.5) / B - y) / r; if (d < 1) this.add(j * wide + i, c, (1 - d) ** 2 * (1 + d) * a); } };
    const w = rows[0].length, h = rows.length, solid = (x, y) => !!KINDS[rows[y][x].toLowerCase()], born = day === 'dim' ? 40 : 110, sky = []; rows.forEach((row, y) => [...row].forEach((q, x) => { if (q === '~' || q === GLASS && city) sky.push([x, y, born]); }));
    this.levels = [[walk(w, h, solid, sky), Math.min(60, born)], [walk(w, h, solid, lamps.map(q => [Math.floor(q.at[0]), Math.floor(q.at[1]), q.reach * 10 + 10])), 60]]; this.colour = DAY[day];
    this.#ground();
  }
  put(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += (c[k] - this.rgb[i * 3 + k]) * a; }
  add(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += c[k] * a; }
  /** What the pixel in the file is multiplied with at this place. Day and lamp light go over softly from Block to Block. */
  shown(x, y, full, none, out) {
    const w = this.rows[0].length, h = this.rows.length, u = clamp(x - 0.5, 0, w - 1), v = clamp(y - 0.5, 0, h - 1), i = Math.min(w - 2, Math.floor(u)), j = Math.min(h - 2, Math.floor(v)), a = u - i, b = v - j, o = j * w + i;
    const [d, l] = this.levels.map(([q, most]) => mix(mix(q[o], q[o + 1], a), mix(q[o + w], q[o + w + 1], a), b) / most); for (let k = 0; k < 3; k++) out[k] = shown(k, full, none, this.colour, d, l); return out;
  }
  /** How far the nearest air is, in Blocks, up to 4. */
  far(x, y) {
    let least = 4; const cx = Math.floor(x), cy = Math.floor(y);
    for (let j = cy - 4; j <= cy + 4; j++) for (let i = cx - 4; i <= cx + 4; i++) { if (j < 0 || i < 0 || j >= this.rows.length || i >= this.rows[0].length || KINDS[this.rows[j][i]]) continue; least = Math.min(least, Math.hypot(Math.max(i - x, 0, x - i - 1), Math.max(j - y, 0, y - j - 1))); }
    return least;
  }
  /** How much ground is round each place, softly, about a Block wide: the shadow of the ground on the back wall. Blurred, so it is round and has no rays. */
  #shadow(much) {
    const { wide, high } = this, S = 8, w = Math.ceil(wide / S), h = Math.ceil(high / S), r = 4; let from = new Float32Array(w * h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) from[y * w + x] = Math.min(1, much[Math.min(high - 1, y * S + 4) * wide + Math.min(wide - 1, x * S + 4)]);
    for (let pass = 0; pass < 3; pass++) for (const [dx, dy] of [[1, 0], [0, 1]]) { const to = new Float32Array(w * h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { let s = 0; for (let k = -r; k <= r; k++) s += from[clamp(y + k * dy, 0, h - 1) * w + clamp(x + k * dx, 0, w - 1)]; to[y * w + x] = s / (2 * r + 1); } from = to; }
    return (x, y) => { const u = clamp((x + 0.5) / S - 0.5, 0, w - 1.001), v = clamp((y + 0.5) / S - 0.5, 0, h - 1.001), i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, o = j * w + i; return mix(mix(from[o], from[o + 1], a), mix(from[o + w], from[o + w + 1], a), b); };
  }
  /**
   * Each quarter of a Block asks its three neighbours twice. Against air: which edge is seen, and its lines. Against softer ground as well:
   * how far this kind reaches over it, with a dark rim. Under it lies the softer drawing.
   */
  #ground() {
    const { wide, high, rgb } = this, l = [0, 0, 0], c = [0, 0, 0, 0], u = [0, 0, 0, 0], side = 16 * B, paint = new Float32Array(wide * high * 3), much = new Float32Array(wide * high), soft = new Uint8Array(wide * high), kindAt = (x, y) => KINDS[this.at(x, y).toLowerCase()], rank = k => ORDER.indexOf(k);
    const over = (i, p, a) => { if (a <= 0) return; for (let k = 0; k < 3; k++) paint[i * 3 + k] += (p[k] - paint[i * 3 + k]) * a; much[i] += (1 - much[i]) * a; };
    const lines = [], stampBlock = (kind, name, x, y, use) => { const e = edgeSheet(kind), p = e.parts[name], left = Math.round(x * B + B / 2 - p.hingeX), top = Math.round(y * B + B / 2 - p.hingeY); for (let j = 0; j < p.height; j++) for (let i = 0; i < p.width; i++) { const px = left + i, py = top + j; if (px >= 0 && py >= 0 && px < wide && py < high) use(py * wide + px, px, py, p.x + i, p.y + j, e); } };
    this.rows.forEach((row, y) => [...row].forEach((letter, x) => {
      const kind = kindAt(x, y); if (!kind) return; const main = drawing(kind), sheetOf = { brass: 'ore', 'cold-iron': 'ore' }[kind] ?? kind;
      const lay = (name, mask, from, rim) => { const put = (i, px, py, r, b) => { from.at(px % side, py % side, c); const dark = rim ? (r - b) * 0.8 : 0; for (let k = 0; k < 3; k++) c[k] += (ABYSS[k] - c[k]) * dark; over(i, c, r); soft[i] = BROWN.has(kind) ? 1 : 0; }; if (mask) stampBlock(sheetOf, name, x, y, (i, px, py, sx, sy, e) => { const o = (sy * e.mask.width + sx) * 4; if (e.mask.data[o]) put(i, px, py, e.mask.data[o] / 255, e.mask.data[o + 2] / 255); }); else { const q = QUARTERS.indexOf(name), x0 = x * B + (q % 2) * B / 2, y0 = y * B + (q >> 1) * B / 2; for (let j = 0; j < B / 2; j++) for (let i = 0; i < B / 2; i++) put((y0 + j) * wide + x0 + i, x0 + i, y0 + j, 1, 1); } };
      const cut = this.slopes.find(s => s[0] === x && s[1] === y); if (cut) { lay('slope-' + cut[2], true, main); lines.push([sheetOf, 'slope-' + cut[2], x, y]); return; }
      QUARTERS.forEach((q, n) => {
        const dx = q[1] === 'l' ? -1 : 1, dy = q[0] === 't' ? -1 : 1, near = [[dx, 0], [0, dy], [dx, dy]].map(([i, j]) => kindAt(x + i, y + j)), look = 1 + Math.floor(3 * hash(x * 4 + n, y, 670)), which = is => !is(near[0]) ? is(near[1]) ? 'side' : 'outer' : !is(near[1]) ? 'level' : !is(near[2]) && ![[dx, 0], [0, dy]].some(([i, j]) => this.slopes.some(s => s[0] === x + i && s[1] === y + j)) ? 'inner' : null; // Beside a slope an inner corner needs nothing.
        const air = which(k => k), all = which(k => k && rank(k) >= rank(kind)); const name = w => `${q}-${w}-${look}`;
        if (all !== air) { const under = near.filter(k => k && rank(k) < rank(kind)).sort((p, r) => rank(p) - rank(r))[0]; if (air) lay(name(air), true, drawing(under)); else lay(q, false, drawing(under)); }
        if (all) lay(name(all), true, main, all !== air); else lay(q, false, main);
        if (air) lines.push([sheetOf, name(air), x, y]);
      });
    }));
    for (const [kind, name, x, y] of lines) stampBlock(kind, name, x, y, (i, px, py, sx, sy, e) => { e.lines.at(sx, sy, u); over(i, u, u[3]); });
    const shadow = this.#shadow(much), hole = new Float32Array(wide * high).fill(1); let torn = false;
    // Where the back wall is torn open (a space on the map), its own edge pieces cut it.
    this.rows.forEach((row, y) => [...row].forEach((letter, x) => { if (letter === GLASS) torn = true; if (letter !== ' ') return; torn = true; for (let j = 0; j < B; j++) hole.fill(0, (y * B + j) * wide + x * B, (y * B + j) * wide + (x + 1) * B); }));
    const wallLines = []; if (torn) this.rows.forEach((row, y) => [...row].forEach((letter, x) => { if (letter === ' ') return; QUARTERS.forEach((q, n) => {
      const dx = q[1] === 'l' ? -1 : 1, dy = q[0] === 't' ? -1 : 1, [a, b, d] = [[dx, 0], [0, dy], [dx, dy]].map(([i, j]) => this.at(x + i, y + j) !== ' '), w = !a ? b ? 'side' : 'outer' : !b ? 'level' : !d ? 'inner' : null; if (!w) return;
      const x0 = x * B + (n % 2) * B / 2, y0 = y * B + (n >> 1) * B / 2, name = `${q}-${w}-${1 + Math.floor(3 * hash(x * 4 + n, y, 671))}`; for (let j = 0; j < B / 2; j++) hole.fill(0, (y0 + j) * wide + x0, (y0 + j) * wide + x0 + B / 2); wallLines.push([name, x, y]);
    }); }));
    for (const [name, x, y] of wallLines) stampBlock('wall', name, x, y, (i, px, py, sx, sy, e) => { hole[i] = Math.max(hole[i], e.mask.data[(sy * e.mask.width + sx) * 4] / 255); });
    const trim = new Float32Array(wallLines.length ? wide * high * 4 : 0); for (const [name, x, y] of wallLines) stampBlock('wall', name, x, y, (i, px, py, sx, sy, e) => { e.lines.at(sx, sy, u); const a = u[3]; for (let k = 0; k < 3; k++) trim[i * 4 + k] += (u[k] - trim[i * 4 + k]) * a; trim[i * 4 + 3] += (1 - trim[i * 4 + 3]) * a; });
    const open_ = new Map(this.slopes.map(([x, y, corner]) => [y * this.rows[0].length + x, this.at(x, y + (corner[0] === 'b' ? -1 : 1))])); // Behind a slope lies what is behind its open side.
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
      const i = y * wide + x, p = (x + 0.5) / B, v = (y + 0.5) / B, behind = open_.get(Math.floor(v) * this.rows[0].length + Math.floor(p)) ?? this.at(Math.floor(p), Math.floor(v)), body = much[i]; 
      if (behind === '~') { if (body < 1 && this.view) { this.view(p, v, c); for (let k = 0; k < 3; k++) rgb[i * 3 + k] = c[k] * (1 - body); } } else if (torn && body < 1 && this.view) { this.view(p, v, c); for (let k = 0; k < 3; k++) rgb[i * 3 + k] = c[k] * (1 - body); } else if (torn && body < 1) for (let k = 0; k < 3; k++) rgb[i * 3 + k] = mix(FAR[0][k], FAR[1][k], smooth(1, 7, v)) * (1 - body);
      if (behind !== '~' && hole[i] > 0 && body < 1) { drawing(WALLS[behind] ?? 'wall').at(x % side, y % side, c); const clear = c[3]; this.shown(p, v, FULL.wall, behind === ',' || behind === ':' ? NONE.brown : NONE.plain, l); const shade = mix(1, 0.26, smooth(0.02, 0.52, shadow(x, y))); const t = trim.length ? trim[i * 4 + 3] : 0; for (let k = 0; k < 3; k++) { if (t) c[k] = mix(c[k], trim[i * 4 + k] / t, t); rgb[i * 3 + k] = mix(rgb[i * 3 + k], c[k] * LIFT * shade * l[k] * (1 - body), hole[i] * clear); } }
      if (body > 0) { const deep = smooth(0.5, this.inside, this.far(p, v)), none = this.shown(p, v, FULL.ground, soft[i] ? NONE.brown : NONE.plain, l); for (let k = 0; k < 3; k++) rgb[i * 3 + k] += mix(paint[i * 3 + k] / body * LIFT * none[k], INK[k], deep) * body; }
    }
  }
  /** Lays a picture from a sheet down, 0,0 at x, y in Blocks. own: it shines by itself, or somebody holds it. tint: a colour to multiply with. */
  piece(sheet, name, x, y, { own = false, much = 1, turn = 0, sx = 1, sy = 1, size = 1, brown = false, tint } = {}) {
    const s = pieceSheet(sheet), part = s.parts[name]; if (!part) throw new Error('No picture ' + sheet + '/' + name); const l = [0, 0, 0], none = brown ? NONE.brown : NONE.plain;
    place(s.picture, part, { x, y, turn, sx, sy, scale: size / s.per }, (i, c, a) => { if (!own) { this.shown((i % this.wide + 0.5) / B, (Math.floor(i / this.wide) + 0.5) / B, FULL.thing, none, l); c = c.map((v, k) => Math.min(1, v * l[k])); } if (tint) c = c.map((v, k) => v * tint[k]); this.put(i, c, a * much); }, this.paper);
  }
}
/** reach in Blocks: a lamp 12, a Lantern Spirit full of Light 8. */
export const lamp = (x, y, reach = 12) => ({ at: [x, y], reach }), spirit = (x, y) => lamp(x, y, 8);
export { light };
