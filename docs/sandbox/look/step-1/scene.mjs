// Puts the pictures of this folder together the way the game will: large drawings fixed in the World, light on top. For contact sheets only.
import { existsSync } from 'node:fs';
import { join } from 'node:path';
import { clamp, mix, smooth, light, noise } from '../brush.mjs';
import { C, hint, token } from '../cave.mjs';
import { layOn } from '../living.mjs';
import { open } from './canvas.mjs';
import { GROUND as B, here } from './list.mjs';

/** Letters of the maps here, and which kind lies over which where two meet: the later one over the earlier. */
export const KINDS = { d: 'rubble', s: 'silt', '#': 'stone', b: 'brass', h: 'hard', i: 'cold-iron', f: 'frame' }, ORDER = Object.values(KINDS);
const DARK = [0.012, 0.021, 0.026], PLAIN = [0.0175, 0.0185, 0.0185], INK = C.ink.map(v => v * 0.8), ABYSS = C.abyss;
export const WICK_LIGHT = hint(token.wick, 0.25), REED_LIGHT = hint(token.reed, 0.07), LAMP_LIGHT = hint('#ffc45c', 0.33);

const files = new Map();
export const drawing = name => { if (!files.has(name)) files.set(name, open(join(here, `ground-${name}.png`))); return files.get(name); };

export class Scene {
  /** rows: a map, one letter for a Block, '.' the back wall, ',' boards of a house, ' ' nothing. lamps: [{ at: [x, y], reach, much, colour }]. */
  constructor(rows, { lamps = [], inside = 3.2 } = {}) {
    const wide = rows[0].length * B, high = rows.length * B;
    Object.assign(this, { rows, lamps, inside, wide, high, rgb: new Float32Array(wide * high * 3), lit: new Float32Array(wide * high * 3), paper: { B, W: wide, H: high } });
    const at = (x, y) => rows[clamp(y, 0, rows.length - 1)][clamp(x, 0, rows[0].length - 1)]; this.at = at;
    Object.assign(this, layOn(this, this.paper));
    this.soft = (x, y, r, c, a) => { for (let j = Math.max(0, Math.floor((y - r) * B)); j < Math.min(high, (y + r) * B); j++) for (let i = Math.max(0, Math.floor((x - r) * B)); i < Math.min(wide, (x + r) * B); i++) { const d = Math.hypot((i + 0.5) / B - x, (j + 0.5) / B - y) / r; if (d < 1) this.add(j * wide + i, c, (1 - d) ** 2 * (1 + d) * a); } };
    this.#ground();
  }
  put(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += (c[k] - this.rgb[i * 3 + k]) * a; }
  add(i, c, a) { for (let k = 0; k < 3; k++) this.rgb[i * 3 + k] += c[k] * a; }
  /** The light at a pixel, without what stands in its way. */
  light(x, y, out) {
    out[0] = out[1] = out[2] = 0;
    for (const l of this.lamps) { const d = Math.hypot(x - l.at[0], y - l.at[1]) / l.reach; if (d >= 1) continue; const f = l.much * (1 - d * d) ** 2 / (1 + (d / 0.42) ** 2); for (let k = 0; k < 3; k++) out[k] += f * l.colour[k]; }
    return out;
  }
  /** Which kind is seen at a place: the harder one lies over the softer one with a ragged edge. */
  kind(x, y) {
    const own = KINDS[this.at(Math.floor(x), Math.floor(y))]; if (!own) return null;
    const u = x + 0.11 * noise(x * 2.1, y * 2.1, 31) + 0.05 * noise(x * 7, y * 7, 32), v = y + 0.11 * noise(x * 2.1, y * 2.1, 33) + 0.05 * noise(x * 7, y * 7, 34), other = KINDS[this.at(Math.floor(u), Math.floor(v))];
    let best = own; for (const k of [other]) if (k && ORDER.indexOf(k) > ORDER.indexOf(best)) best = k; return best;
  }
  /** How far the nearest air is, in Blocks, up to 4. */
  far(x, y) {
    let least = 4; const cx = Math.floor(x), cy = Math.floor(y);
    for (let j = cy - 4; j <= cy + 4; j++) for (let i = cx - 4; i <= cx + 4; i++) { if (j < 0 || i < 0 || j >= this.rows.length || i >= this.rows[0].length || KINDS[this.rows[j][i]]) continue; least = Math.min(least, Math.hypot(Math.max(i - x, 0, x - i - 1), Math.max(j - y, 0, y - j - 1))); }
    return least;
  }
  /** How far the nearest ground is from a place in the air. */
  solid(x, y) {
    let least = 1.2; const cx = Math.floor(x), cy = Math.floor(y);
    for (let j = cy - 1; j <= cy + 1; j++) for (let i = cx - 1; i <= cx + 1; i++) if (j >= 0 && KINDS[this.at(i, j)]) least = Math.min(least, Math.hypot(Math.max(i - x, 0, x - i - 1), Math.max(j - y, 0, y - j - 1)));
    return least;
  }
  #ground() {
    const { wide, high, rgb, lit } = this, l = [0, 0, 0], c = [0, 0, 0, 0], side = 16 * B, kinds = new Array(wide * high);
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) kinds[y * wide + x] = this.kind((x + 0.5) / B, (y + 0.5) / B);
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) {
      const i = y * wide + x, u = (x + 0.5) / B, v = (y + 0.5) / B, kind = kinds[i], behind = this.at(Math.floor(u), Math.floor(v)); this.light(u, v, l); lit.set(l, i * 3);
      if (!kind && behind === ' ') continue;
      drawing(kind ?? (behind === ',' ? 'wall-built' : 'wall')).at(x % side, y % side, c); let deep = 0, shade = 1;
      if (kind) {
        deep = smooth(0.5, this.inside, this.far(u, v));
        if ([2, -2, 2 * wide, -2 * wide].some(o => kinds[i + o] && kinds[i + o] !== kind)) for (let k = 0; k < 3; k++) c[k] += (ABYSS[k] - c[k]) * 0.72;
      } else shade = mix(0.26, 1, smooth(0, 1.05, this.solid(u, v)));
      const dark = kind === 'silt' ? PLAIN : DARK;
      for (let k = 0; k < 3; k++) rgb[i * 3 + k] = mix(c[k] * shade * (dark[k] * 11 + l[k] * (kind ? 3.4 : 2)), INK[k], deep) + (kind ? 0 : l[k] * 0.016);
    }
  }
  /** Lays a picture from a sheet down, 0,0 at x, y in Blocks. own: it shines by itself. */
  piece(sheet, name, x, y, { own = false, much = 1, turn = 0, sx = 1, sy = 1 } = {}) { sheet.lay(this, name, x, y, { own, much, turn, sx, sy }); }
}
/** The pale line on a top, until the edge sheets are there. */
export function plainTops(scene) {
  const { rows, wide } = scene, pale = C.edge;
  rows.forEach((row, y) => [...row].forEach((k, x) => { if (!KINDS[k] || y === 0 || KINDS[rows[y - 1][x]]) return; for (let j = 0; j < 4; j++) for (let i = 0; i < B; i++) { const o = (y * B + j) * wide + x * B + i; if ((k === 's' || k === 'd') && noise(o % wide / 9, y, 3) < -0.1) continue; const l = scene.lit; scene.put(o, [0, 1, 2].map(q => pale[q] * (DARK[q] * 11 + 1.5 * l[o * 3 + q] / (1 + 0.35 * l[o * 3 + q]))), j < 3 ? 1 : 0.4); } }));
}
export const lamp = (x, y, reach = 8.6, colour = LAMP_LIGHT, much = 1.02) => ({ at: [x, y], reach, much, colour });
export { light };
