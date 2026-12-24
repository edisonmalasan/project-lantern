// Puts the pictures of this folder together the way the game will: large drawings fixed in the World, light on top. For contact sheets only.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { blend, clamp, mix, smooth, light, hash, place } from '../brush.mjs';
import { C, hint, token } from '../cave.mjs';
import { layOn } from '../living.mjs';
import { readPng } from '../../../design-system/tools/sheet.mjs';
import { LIFT, open } from './canvas.mjs';
import { GROUND as B, QUARTERS, here } from './list.mjs';

/** Letters of the maps here, and which kind lies over which where two meet: the later one over the earlier. */
export const KINDS = { d: 'rubble', s: 'silt', '#': 'stone', b: 'brass', h: 'hard', i: 'cold-iron', f: 'frame' }, ORDER = Object.values(KINDS);
const DARK = [0.012, 0.021, 0.026], PLAIN = [0.0175, 0.0185, 0.0185], INK = C.ink.map(v => v * 0.8), ABYSS = C.abyss;
export const WICK_LIGHT = hint(token.wick, 0.25), REED_LIGHT = hint(token.reed, 0.07), LAMP_LIGHT = hint('#ffc45c', 0.33);

/** Brown things turn green in the blue-green dark, so for them the dark has no colour. */
const BROWN = new Set(['silt', 'brass', 'timber']);
const files = new Map();
export const drawing = name => { if (!files.has(name)) files.set(name, open(join(here, `ground-${name}.png`))); return files.get(name); };
const small = new Map(), pieceSheet = name => { if (!small.has(name)) { const list = JSON.parse(readFileSync(join(here, name + '.json'), 'utf8')); small.set(name, { picture: readPng(join(here, name + '.png')), per: list.pixelsPerUnit, parts: Object.fromEntries(list.parts.map(p => [p.name, p])) }); } return small.get(name); };
const FAR = [light('#2d4d56'), light('#3a626b')]; // The far cave behind a hole, above and below: look.md, The view behind.
const sheets = new Map(), edgeSheet = kind => { if (!sheets.has(kind)) { const file = join(here, 'edge-' + kind); sheets.set(kind, { lines: open(file + '.png'), mask: readPng(file + '-mask.png'), parts: Object.fromEntries(JSON.parse(readFileSync(file + '.json', 'utf8')).parts.map(p => [p.name, p])) }); } return sheets.get(kind); };

export class Scene {
  /** rows: a map, one letter for a Block, '.' the back wall, ',' boards of a house, ' ' a torn hole, '~' the open sky. view: what is seen there, a function of the place that fills a colour. day: the light of the sky. lamps: [{ at: [x, y], reach, much, colour }]. slopes: [[x, y, corner that is solid]]. */
  constructor(rows, { lamps = [], inside = 3.2, slopes = [], view = null, day = [0, 0, 0] } = {}) {
    const wide = rows[0].length * B, high = rows.length * B;
    Object.assign(this, { rows, lamps, inside, slopes, view, day, wide, high, rgb: new Float32Array(wide * high * 3), lit: new Float32Array(wide * high * 3), paper: { B, W: wide, H: high } });
    const at = (x, y) => rows[clamp(y, 0, rows.length - 1)][clamp(x, 0, rows[0].length - 1)]; this.at = at;
    Object.assign(this, layOn(this, this.paper));
    this.soft = (x, y, r, c, a) => { for (let j = Math.max(0, Math.floor((y - r) * B)); j < Math.min(high, (y + r) * B); j++) for (let i = Math.max(0, Math.floor((x - r) * B)); i < Math.min(wide, (x + r) * B); i++) { const d = Math.hypot((i + 0.5) / B - x, (j + 0.5) / B - y) / r; if (d < 1) this.add(j * wide + i, c, (1 - d) ** 2 * (1 + d) * a); } };
    this.#ground();
  }
  put(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += (c[k] - this.rgb[i * 3 + k]) * a; }
  add(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += c[k] * a; }
  /** The light at a pixel, without what stands in its way. */
  light(x, y, out) {
    for (let k = 0; k < 3; k++) out[k] = this.day[k];
    for (const l of this.lamps) { const d = Math.hypot(x - l.at[0], y - l.at[1]) / l.reach; if (d >= 1) continue; const f = l.much * (1 - d * d) ** 2 / (1 + (d / 0.42) ** 2); for (let k = 0; k < 3; k++) out[k] += f * l.colour[k]; }
    return out;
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
    const { wide, high, rgb, lit } = this, l = [0, 0, 0], c = [0, 0, 0, 0], u = [0, 0, 0, 0], side = 16 * B, paint = new Float32Array(wide * high * 3), much = new Float32Array(wide * high), soft = new Uint8Array(wide * high), kindAt = (x, y) => KINDS[this.at(x, y).toLowerCase()], rank = k => ORDER.indexOf(k);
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
    this.rows.forEach((row, y) => [...row].forEach((letter, x) => { if (letter !== ' ') return; torn = true; for (let j = 0; j < B; j++) hole.fill(0, (y * B + j) * wide + x * B, (y * B + j) * wide + (x + 1) * B); }));
    const wallLines = []; if (torn) this.rows.forEach((row, y) => [...row].forEach((letter, x) => { if (letter === ' ') return; QUARTERS.forEach((q, n) => {
      const dx = q[1] === 'l' ? -1 : 1, dy = q[0] === 't' ? -1 : 1, [a, b, d] = [[dx, 0], [0, dy], [dx, dy]].map(([i, j]) => this.at(x + i, y + j) !== ' '), w = !a ? b ? 'side' : 'outer' : !b ? 'level' : !d ? 'inner' : null; if (!w) return;
      const x0 = x * B + (n % 2) * B / 2, y0 = y * B + (n >> 1) * B / 2, name = `${q}-${w}-${1 + Math.floor(3 * hash(x * 4 + n, y, 671))}`; for (let j = 0; j < B / 2; j++) hole.fill(0, (y0 + j) * wide + x0, (y0 + j) * wide + x0 + B / 2); wallLines.push([name, x, y]);
    }); }));
    for (const [name, x, y] of wallLines) stampBlock('wall', name, x, y, (i, px, py, sx, sy, e) => { hole[i] = Math.max(hole[i], e.mask.data[(sy * e.mask.width + sx) * 4] / 255); });
    const trim = new Float32Array(wallLines.length ? wide * high * 4 : 0); for (const [name, x, y] of wallLines) stampBlock('wall', name, x, y, (i, px, py, sx, sy, e) => { e.lines.at(sx, sy, u); const a = u[3]; for (let k = 0; k < 3; k++) trim[i * 4 + k] += (u[k] - trim[i * 4 + k]) * a; trim[i * 4 + 3] += (1 - trim[i * 4 + 3]) * a; });
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
      const i = y * wide + x, p = (x + 0.5) / B, v = (y + 0.5) / B, behind = this.at(Math.floor(p), Math.floor(v)), body = much[i]; this.light(p, v, l); lit.set(l, i * 3);
      if (behind === '~') { if (body < 1 && this.view) { this.view(p, v, c); for (let k = 0; k < 3; k++) rgb[i * 3 + k] = c[k] * (1 - body); } } else if (torn && body < 1 && this.view) { this.view(p, v, c); for (let k = 0; k < 3; k++) rgb[i * 3 + k] = c[k] * (1 - body); } else if (torn && body < 1) for (let k = 0; k < 3; k++) rgb[i * 3 + k] = mix(FAR[0][k], FAR[1][k], smooth(1, 7, v)) * (1 - body);
      if (behind !== '~' && hole[i] > 0 && body < 1) { drawing(behind === ',' ? 'wall-built' : 'wall').at(x % side, y % side, c); const shade = mix(1, 0.26, smooth(0.02, 0.52, shadow(x, y))); const t = trim.length ? trim[i * 4 + 3] : 0; for (let k = 0; k < 3; k++) { if (t) c[k] = mix(c[k], trim[i * 4 + k] / t, t); rgb[i * 3 + k] = mix(rgb[i * 3 + k], (c[k] * shade * (DARK[k] * 11 + l[k] * 2) + l[k] * 0.016) * (1 - body), hole[i]); } }
      if (body > 0) { const deep = smooth(0.5, this.inside, this.far(p, v)), dark = soft[i] ? PLAIN : DARK; for (let k = 0; k < 3; k++) rgb[i * 3 + k] += mix(paint[i * 3 + k] / body * (dark[k] * 11 + l[k] * 3.4), INK[k], deep) * body; }
    }
  }
  /** Lays a picture from a sheet down, 0,0 at x, y in Blocks. own: it shines by itself. */
  piece(sheet, name, x, y, { own = false, much = 1, turn = 0, sx = 1, sy = 1, size = 1, brown = false } = {}) {
    const s = pieceSheet(sheet), part = s.parts[name]; if (!part) throw new Error('No picture ' + sheet + '/' + name); const l = [0, 0, 0], dark = brown ? PLAIN : DARK;
    place(s.picture, part, { x, y, turn, sx, sy, scale: size / s.per }, (i, c, a) => { if (!own) { this.light((i % this.wide + 0.5) / B, (Math.floor(i / this.wide) + 0.5) / B, l); c = c.map((v, k) => v / LIFT * (dark[k] * 11 + l[k] * 3.4)); } this.put(i, c, a * much); }, this.paper);
  }
}
export const lamp = (x, y, reach = 8.6, colour = LAMP_LIGHT, much = 1.02) => ({ at: [x, y], reach, much, colour });
export { light };
