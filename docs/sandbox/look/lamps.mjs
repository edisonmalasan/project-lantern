// The light: it walks through the air, round corners, and seeps about one Block into the ground.
import { B, W, H, clamp } from './brush.mjs';
import { OLD, each, find, ground, hint, say, token } from './cave.mjs';

const STEP = 10, LW = W / STEP, LH = H / STEP, slow = new Float32Array(LW * LH), lit = new Float32Array(LW * LH * 3);
const [lx, ly] = find('L'), [wx, wy] = find('W'), [rx, ry] = find('R'), [mx, my] = find('m'), [ox, oy] = find('o');
// How much of a player's own colour is in the light. It tints the ground by at most a quarter, so that silt stays brown beside Reed.
const [OF_WICK, OF_REED] = OLD ? [0.33, 0.24] : [0.25, 0.07];
export const LAMP = [lx + 0.5, ly + 1 - 2.62], CAP = [mx + 0.5, my + 0.36], HOOK = [ox + 0.5, oy + 0.5], WICK = [wx + 0.5, wy + 1], REED = [rx + 0.42, ry + 1];
export const lights = [
  { at: LAMP, reach: 8.6, much: 1.02, colour: hint('#ffc45c', 0.33) },
  { at: [WICK[0], WICK[1] - 0.88], reach: 6.4, much: 1.05, colour: hint(token.wick, OF_WICK) },
  { at: [rx + 0.5, ry + 0.02], reach: 4.8, much: 1, colour: hint(token.reed, OF_REED) },
  { at: CAP, reach: 2.9, much: 0.65, colour: hint('#d3efe0', 0.33) },
  { at: HOOK, reach: 1.5, much: 0.3, colour: hint(token.thread, 0.33), own: true } // It lights only itself, not the edges of stone.
];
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
/** Lets all lamps shine. Call it once the ground has its shape. */
export function shineLamps() {
  for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) { let s = 0; for (let j = 2; j < STEP; j += 3) for (let i = 2; i < STEP; i += 3) s += ground[(y * STEP + j) * W + x * STEP + i]; slow[y * LW + x] = 1 + 4 * s / 9; }
  each((x, y, c) => { if (c === '=') for (let i = 0; i < 6; i++) for (let j = 0; j < 2; j++) slow[(y * 6 + j) * LW + x * 6 + i] = 4; });
  for (const l of lights) {
    let from = Float32Array.from(walked(...l.at, l.reach), d => d >= l.reach ? 0 : (1 - (d / l.reach) ** 2) ** 2 / (1 + (d / (l.reach * 0.42)) ** 2));
    // Two soft passes, so that no direction of the grid shows.
    for (let pass = 0; pass < 2; pass++) { const to = new Float32Array(LW * LH); for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) { let s = 0, w = 0; for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) { const px = x + i, py = y + j; if (px < 0 || py < 0 || px >= LW || py >= LH) continue; const k = (2 - Math.abs(i)) * (2 - Math.abs(j)); s += from[py * LW + px] * k; w += k; } to[y * LW + x] = s / w; } from = to; }
    for (let i = 0; i < LW * LH; i++) for (let k = 0; k < 3; k++) lit[i * 3 + k] += from[i] * l.much * l.colour[k];
  }
  say('light has walked');
}
/** The light at a pixel. */
export function lightAt(x, y, out = [0, 0, 0]) {
  const u = clamp((x + 0.5) / STEP - 0.5, 0, LW - 1.001), v = clamp((y + 0.5) / STEP - 0.5, 0, LH - 1.001), i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, o = (j * LW + i) * 3, r = LW * 3;
  for (let k = 0; k < 3; k++) out[k] = (lit[o + k] * (1 - a) + lit[o + 3 + k] * a) * (1 - b) + (lit[o + r + k] * (1 - a) + lit[o + r + 3 + k] * a) * b;
  return out;
}
/** How squarely an edge at (x, y), in Blocks, looking along (nx, ny), faces a lamp: 0 to 1. A little is left beyond the lamp's reach. */
export function facing(x, y, nx, ny) {
  return Math.max(...lights.filter(l => !l.own).map(({ at, reach }) => { const dx = at[0] - x, dy = at[1] - y, d = Math.hypot(dx, dy); return clamp((dx * nx + dy * ny) / d + 0.1) * (0.3 * clamp(2.2 - d / reach) + 0.7 * clamp(1 - (d / reach) ** 2)); }));
}
