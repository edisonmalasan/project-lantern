// The grounds behind the sheets of the players' heads, and how their colours are measured. Used by heads-sheet.mjs and heads-sheet-2.mjs.
// The cave and the city are the real pictures of step 1; the four other lands are only plain stand-ins.
import { createRequire } from 'node:module';
import { colour } from './raster.mjs';
import { fromLinear, toLinear } from './sheet.mjs';
import { Scene, lamp } from '../../sandbox/look/step-1/scene.mjs';
import { behind } from '../../sandbox/look/step-1/view.mjs';
const { C } = createRequire(import.meta.url)('../art/lantern-art.js');
/** GROUND: how much ground a strip shows, in Blocks. */
export const BLOCK = 76.8, SIZE = BLOCK * 0.8 / 100, FOUR = ['wick', 'reed', 'tallow', 'glim'], GROUND = 0.32;
export const mix = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t), smooth = (a, b, v) => { const t = Math.max(0, Math.min(1, (v - a) / (b - a))); return t * t * (3 - 2 * t); }, hash = (x, y) => { const v = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return v - Math.floor(v); };
export const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), a = x - i, b = y - j, p = a * a * (3 - 2 * a), q = b * b * (3 - 2 * b); return (hash(i, j) * (1 - p) + hash(i + 1, j) * p) * (1 - q) + (hash(i, j + 1) * (1 - p) + hash(i + 1, j + 1) * p) * q; };
/** One of the real scenes, 80 pixels for a Block, made as large as the game shows it. */
export function real(kind, wide, high) {
  const cols = Math.ceil(wide / BLOCK) + 1, city = kind === 'city', view = behind([200, 85]), rows = [...Array(3).fill((city ? '~' : '.').repeat(cols)), '#'.repeat(cols)], s = new Scene(rows, { inside: 3, day: 'bright', lamps: city ? [] : [lamp(-3, 1)], ...(city ? { view: (x, y, c) => view(x + 13.5, y + 9, c) } : {}) });
  const f = 80 / BLOCK, top = (3 + GROUND) * 80 - high * f; return (x, y) => { const u = Math.min(s.wide - 1.001, (x + 0.5) * f - 0.5), v = Math.max(0, Math.min(s.high - 1.001, top + (y + 0.5) * f - 0.5)), i = Math.max(0, Math.floor(u)), j = Math.floor(v), a = Math.max(0, u - i), b = v - j, at = (p, q, k) => s.rgb[(q * s.wide + p) * 3 + k]; return [0, 1, 2].map(k => 255 * fromLinear(Math.min(1, (at(i, j, k) * (1 - a) + at(i + 1, j, k) * a) * (1 - b) + (at(i, j + 1, k) * (1 - a) + at(i + 1, j + 1, k) * a) * b))); };
}
const LAND = {
  green: { sky: ['#6fb4e0', '#cfeaf2'], far: '#a5cfcf', near: '#86b985', top: '#8fc75a', body: '#4d6b3a', deep: '#40502f' },
  snow: { sky: ['#a9c6dc', '#e9f1f5'], far: '#d3e0ea', near: '#e2ebf1', top: '#ffffff', body: '#e4ecf2', deep: '#c0cfdc' },
  sand: { sky: ['#8fc4de', '#f3e8c9'], far: '#ead7a4', near: '#e5cb8c', top: '#f8e6b4', body: '#e6c988', deep: '#cfae6d' },
  sky: { sky: ['#4f9fdc', '#9fd3f0'] }
};
export function land(kind, wide, high, k = 1) {
  const q = Object.fromEntries(Object.entries(LAND[kind]).map(([n, v]) => [n, Array.isArray(v) ? v.map(colour) : colour(v)])), floor = high - GROUND * BLOCK * k;
  return (x, y) => {
    let c = mix(q.sky[0], q.sky[1], y / high); const cloud = smooth(0.56, 0.78, noise(x / 90 / k, y / 26 / k) * 0.65 + noise(x / 34 / k, y / 13 / k) * 0.35); c = mix(c, [250, 252, 253], cloud * (kind === 'sky' ? 0.85 : 0.5)); if (!q.top) return c;
    const hill = (f, up, seed) => floor - up * BLOCK * k * (0.35 + noise(x / f / k + seed, seed)); if (y > hill(190, 1.3, 4)) c = q.far; if (y > hill(120, 0.75, 9)) c = mix(q.near, q.far, 0.25);
    const edge = floor + (kind === 'green' ? -3.5 * k * hash(Math.floor(x / 2 / k), 3) : 1.2 * k * (noise(x / 20 / k, 7) - 0.5)); if (y >= edge) c = y < floor + 6 * k ? q.top : mix(q.body, q.deep, smooth(0, GROUND * BLOCK * k, y - floor) * 0.8 + 0.2 * noise(x / 9 / k, y / 5 / k)); return c;
  };
}

/** OKLab of a colour of 0 to 255. */
export const lab = (r, g, b) => { [r, g, b] = [r, g, b].map(v => toLinear(v / 255)); const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
export const DANGERS = Object.fromEntries(['slam', 'sweep', 'toll', 'snare'].map(d => [d, lab(...colour(C[d]))]));
