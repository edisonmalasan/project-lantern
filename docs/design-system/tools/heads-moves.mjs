// The four players with their masks in motion (new-heads.md), at the size and the speeds of the game. Plain Node: no browser, no Unity.
//   node docs/design-system/tools/heads-moves.mjs film                    pictures/heads-moves.png, 8 seconds round and round
//   node docs/design-system/tools/heads-moves.mjs strip                   pictures/heads-moves-strip.png: single pictures out of it, side by side, for reading without a player
//   node docs/design-system/tools/heads-moves.mjs look <out.png> <n,n,…>  only these pictures of the film, in full
//   node docs/design-system/tools/heads-moves.mjs room                    how near the fire comes to the upper edge of each panel; fails under 8 pixels
//   node docs/design-system/tools/heads-moves.mjs measure [figures|colours]   hands, eyes and roofs in every second picture; colours in every fifth
// 77 pixels for a Block, the figure at 0.8. The numbers of the movement are in art/mask-motion.js.
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { Page, colour } from './raster.mjs';
import { readPng } from './sheet.mjs';
import { moving } from './moving.mjs';
import { BLOCK, DANGERS, SIZE, hash, lab, land, mix, noise, real } from './heads-grounds.mjs';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { write } from '../../sandbox/look/words.mjs';
const here = dirname(fileURLToPath(import.meta.url)), need = createRequire(import.meta.url), Mask = need('../art/mask-art.js'), { MaskPuppet, HEIGHT } = need('../art/mask-motion.js'), { C, group } = need('../art/lantern-art.js'), Bell = need('../art/bell-art.js'), say = console.log;
const W = 1920, H = 1080, RATE = 30, LONG = 8, MANY = RATE * LONG, DT = 1 / RATE, UNIT = 125, DAY = 0.075, DARK = 0.3, G = 54, UP = 19.4;

// ---------------------------------------------------------------- What happens. Every scene gives what is seen in each picture: figures, Ghosts, threads and rings, in Blocks from its own left end.
const step = (v, to, by) => v < to ? Math.min(to, v + by) : Math.max(to, v - by), state = (who, p, x, y, face, roof, extra) => ({ who, x, y, face, roof, p, ...extra, fresh: extra.puppet.since < 0.08 || !!extra.puppet.over, puppet: undefined });
/** Runs in, jumps, holds the hook for three half swings and flies on. mirrored: to the left. */
function swing(who, mirrored, wide) {
  const p = new MaskPuppet(who, { seed: who.length + (mirrored ? 1 : 0) }), out = [], hook = [6.3, 4.95], n = 6; let x = -1, y = 0, vx = 9, vy = 0, mode = 'run', rope = 0, last = 0, turns = 0, since = 0; p.play('run');
  for (let i = -8; i < MANY / 2; i++) {
    if (i >= 0) for (let k = 0; k < n; k++) {
      const h = DT / n; since += h; if (mode === 'run' && x >= 1.7 && x < 3) { mode = 'air'; vy = UP; since = 0; p.play('jump', true); }
      if (mode === 'air') { vy -= G * (vy < 0 ? 1.7 : 1) * h; vy = Math.max(-20, vy); if (since > 0.24 && x < 5) { mode = 'hold'; rope = Math.hypot(hook[0] - x, hook[1] - y - 0.5); last = 0; p.act('throw'); p.play('swing', true); } }
      if (mode === 'hold') { vy -= 50 * h; const dx = x - hook[0], dy = y + 0.5 - hook[1], l = Math.hypot(dx, dy), ux = dx / l, uy = dy / l, out1 = vx * ux + vy * uy; if (l >= rope && out1 > 0) { vx -= out1 * ux; vy -= out1 * uy; } if (l > rope) { x = hook[0] + ux * rope; y = hook[1] - 0.5 + uy * rope; } const way = Math.sign(vx); if (last && way !== last) turns++; last = way || last; if (turns >= 2 && dx > 1.7 && vx > 0) { mode = 'air'; since = 1; vx = Math.max(vx, 7); vy = Math.max(vy, 7); p.play('jump', true); } }
      x += vx * h; y += vy * h; if (y <= 0 && mode === 'air') { y = 0; vy = 0; mode = 'run'; vx = 9; p.play('land', true); since = 0; } if (mode === 'run' && p.clip === 'land' && p.done) p.play('run'); if (mode === 'air' && vy < -1.5) p.play('fall');
    }
    const pose = p.update(DT, vx, vy); if (i >= 0) out.push([state(who, pose, mirrored ? wide - x : x, y, mirrored ? -1 : 1, 0, { puppet: p, hook: mode === 'hold' ? [mirrored ? wide - hook[0] : hook[0], hook[1]] : null, what: mode === 'hold' ? 'swing' : p.over || p.clip })]);
  } return out;
}
const ROOFS = [[4.5, 8.5, 2], [10.5, 14.5, 1.5], [16.5, 20.5, 1]];
/** Reed under the three roofs, there and back. */
function roofs() {
  const p = new MaskPuppet('reed', { seed: 2 }), out = []; let x = 1.7, v = 0, face = 1; for (let i = -10; i < MANY; i++) {
    const t = i / RATE, goal = t < 0.4 ? 0 : t < 3.6 ? (x < 23.1 ? 9 : 0) : t < 4.1 ? 0 : (x > 2 ? -9 : 0); if (goal * face < 0) { face = -face; p.turn(); p.play('turn', true); }
    for (let k = 0; k < 4; k++) { v = step(v, goal, (goal ? 90 : 110) * DT / 4); x += v * DT / 4; } const near = (r, by) => x > r[0] - by && x < r[1] + by, low = ROOFS.find(r => r[2] === 1 && near(r, 0.55)), above = Math.min(9, ...ROOFS.filter(r => near(r, 0.32)).map(r => r[2]));
    if (low) p.play('gap'); else if (Math.abs(v) > 1) { if (p.clip !== 'turn' || p.done) p.play('run'); } else p.play('idle'); const pose = p.update(DT, v * face, 0, above < 9 ? above * UNIT : 0); if (i >= 0) out.push([state('reed', pose, x, 0, face, above < 9 ? above : 0, { puppet: p, what: p.clip, low: p.low })]);
  } return out;
}
/** The four together: two hits, down to the last flame, a jump there, and healed again. */
function hurt() {
  const all = ['wick', 'reed', 'tallow', 'glim'].map((who, i) => ({ who, i, p: new MaskPuppet(who, { seed: i }), home: [1.2, 3.05, 5.15, 7.3][i], x: 0, y: 0, vx: 0, vy: 0 })), out = [], at = (t, a, i) => Math.abs(t - a - i * 0.12) < DT / 2;
  for (let n = -10; n < MANY; n++) { const t = n / RATE, now = []; for (const q of all) {
    const { p, i } = q; if (at(t, 1, i) || at(t, 2.3, i)) { p.flames -= 2; p.hit(); q.vx = -3.4; q.vy = 5; } if (at(t, 3.6, i)) { q.vy = 14; p.play('jump', true); } if (at(t, 5, i) || at(t, 6.2, i)) p.play('heal', true); if (p.clip === 'heal' && p.done) { p.flames = Math.min(5, p.flames + 2); p.play('idle'); }
    for (let k = 0; k < 4; k++) { const h = DT / 4; if (q.y > 0 || q.vy > 0) { q.vy -= G * h; q.y = Math.max(0, q.y + q.vy * h); q.x += q.vx * h; if (!q.y) { q.vy = 0; q.vx = 0; p.play(p.flames < 3 && p.clip === 'fall' ? 'land' : 'idle', true); } } else q.x = step(q.x, 0, 1.2 * h); }
    if (q.y > 0 && q.vy < -1 && p.clip === 'jump') p.play('fall'); if (p.clip === 'land' && p.done) p.play('idle'); const pose = p.update(DT, q.vx, q.vy); now.push(state(q.who, pose, q.home + q.x, q.y, 1, 0, { puppet: p, what: p.clip, flames: p.flames }));
  } if (n >= 0) out.push(now); } return out;
}
/** Glim and two Tolls: a jump through a high gap, then a run through a low one. The rings are as fast and as thick as in the game. */
function toll() {
  const p = new MaskPuppet('glim', { seed: 3 }), out = [], RINGS = [{ t: 0.9, gap: -170 }, { t: 3.4, gap: 164 }, { t: 5.6, gap: -170 }], centre = [7.35, 1.3]; let x = 1.6, y = 0, vx = 0, vy = 0; for (let i = -10; i < MANY; i++) {
    const t = i / RATE, at = a => Math.abs(t - a) < DT / 2; if (at(1.12) || at(5.82)) { vy = UP; p.play('jump', true); } const goal = t > 3.5 && t < 4.15 ? 9 : t > 6.9 ? (x > 1.6 ? -9 : 0) : t > 1.1 && t < 1.7 ? 2.5 : 0; if (t > 6.9 && goal && !p.away) { p.away = 1; p.turn(); p.play('turn', true); } if (p.away === 1 && !goal && Math.abs(vx) < 1) { p.away = 2; p.turn(); }
    for (let k = 0; k < 4; k++) { const h = DT / 4; vx = step(vx, goal, (goal ? 90 : 110) * h); x += vx * h; if (y > 0 || vy > 0) { vy = Math.max(-20, vy - G * (vy < 0 ? 1.7 : 1) * h); y = Math.max(0, y + vy * h); if (!y) { vy = 0; p.play('land', true); } } } const face = p.away === 1 ? -1 : 1;
    if (y > 0) { if (vy < -1.5) p.play('fall'); } else if (Math.abs(vx) > 1.5) { if (p.clip !== 'turn' || p.done) p.play('run'); } else if (p.clip !== 'land' || p.done) p.play('idle'); const pose = p.update(DT, vx * face, vy), rings = RINGS.filter(r => t > r.t && t < r.t + 1.5).map(r => ({ x: centre[0], y: centre[1], r: 0.3 + 8 * (t - r.t), gap: r.gap }));
    if (i >= 0) out.push([state('glim', pose, x, y, face, 0, { puppet: p, what: p.clip }), ...rings.map(ring => ({ ring }))]);
  } return out;
}
/** Tallow falls, floats as a Ghost, and Wick brings them back: the ember grows, the fire burns up, the eyes light last. */
function revive() {
  const t1 = 1.5, t2 = 4.6, a = new MaskPuppet('tallow', { seed: 1 }), b = new MaskPuppet('wick', { seed: 4 }), out = []; let x = -1.5, v = 0, gy = 1; a.flames = 1; a.high = HEIGHT(1); for (let i = -10; i < MANY; i++) {
    const t = i / RATE, goal = t < 0.6 ? 0 : t < 5.8 ? (x < 2.75 ? 9 : 0) : 9, now = []; for (let k = 0; k < 4; k++) { v = step(v, goal, (goal ? 90 : 110) * DT / 4); x += v * DT / 4; } b.play(Math.abs(v) > 1 ? 'run' : 'idle'); const pose = b.update(DT, v, 0); if (x < 9.5) now.push(state('wick', pose, x, 0, 1, 0, { puppet: b, what: b.clip }));
    if (t < t2 + 0.13 || t >= 7.6) { gy = 0.95 + 0.07 * Math.sin(t * TAUS / 2); a.drift(DT, 0.6 * Math.cos(t * 1.57), 0); now.push({ ghost: { who: 'tallow', revive: Math.min(1, Math.max(0, (t - t1) / (t2 - t1))) * (t >= 7.6 ? 0 : 1), flow: a.flow.map(f => [f[0], f[1]]), own: a.own, strips: [-14 + 5 * Math.sin(t * 1.57), 2 + 4 * Math.sin(t * 1.57 + 1), 16 + 5 * Math.sin(t * 1.57 + 2)], head: 3 * Math.sin(t * 1.57), beat: 1 + 0.08 * Math.sin(t * 6.28) }, x: 4.55, y: gy }); a.high = HEIGHT(1) * 1.05; if (t < t2) a.play('fall'); }
    else { if (a.clip === 'fall') { a.play('land', true); a.flames = 2; } if (a.clip === 'land' && a.done) a.play('idle'); if (Math.abs(t - 7.35) < DT / 2) { a.flames = 1; a.hit(); } now.push(state('tallow', a.update(DT, a.clip === 'hurt' ? -2 : 0, 0), 4.55, a.clip === 'hurt' ? 0.25 : 0, 1, 0, { puppet: a, what: a.clip, flames: a.flames })); }
    if (i >= 0) out.push(now);
  } return out;
}
const TAUS = Math.PI * 2;

// ---------------------------------------------------------------- Where it is seen
const THIRD = 640, HALF = 960 / BLOCK, PANELS = [
  { name: 'Run, jump, swing, let go: to the right', at: 170, kind: 'meadow', box: [0, 0, 960, 450], under: 34, glow: DAY, show: () => [...swing('wick', false, HALF), ...swing('glim', false, HALF)] },
  { name: 'The same to the left', light: true, kind: 'meadow', box: [960, 0, 960, 450], under: 34, glow: DAY, show: () => [...swing('tallow', true, HALF), ...swing('reed', true, HALF)] },
  { name: 'Roofs of 2, 1.5 and 1 Block: the fire ducks fast and comes up slowly', kind: 'cave', box: [0, 450, W, 220], under: 25, glow: DARK, roofs: ROOFS, show: roofs },
  { name: 'Two hits, the last flame, two heals', kind: 'snow', box: [0, 670, THIRD, 410], under: 25, glow: DAY, show: hurt },
  { name: 'Glim and the Toll', kind: 'city', box: [THIRD, 670, THIRD, 410], under: 25, glow: DARK, show: toll },
  { name: 'A Ghost comes back, the eyes last', kind: 'cave', box: [THIRD * 2, 670, THIRD, 410], under: 25, glow: DARK, show: revive }
];
const rockAt = (x, y, w, h, x0, y0) => { const e = Math.min(x, y, w - 1 - x, h - 1 - y), c = mix([66, 60, 66], [34, 31, 40], noise((x0 + x) / 15, (y0 + y) / 9) * 0.8); return e < 2 ? colour(C.ink) : e < 3.5 ? [104, 96, 98] : c; };
/** The painted distance of the Meadow trial with a plain strip of turf in front. */
function meadow([x0, , w, h], under) {
  const q = readPng(join(here, '../art/meadow-trial/clearing.png')), k = q.width / W, floor = h - under, top = 250; return (x, y) => {
    const edge = floor + 1.5 * hash(Math.floor((x + x0) / 3), 2), lip = floor + 13 + 7 * noise((x + x0) / 7, 3); if (y >= edge) return y < edge + 2 ? colour('#0b111b') : y < edge + 4 ? colour('#a9c25c') : y < lip ? mix(colour('#4f7d2c'), colour('#24451f'), (y - floor) / 20) : mix(colour('#3a261c'), colour('#171216'), Math.min(1, (y - floor - 10) / 22));
    const u = (x + x0) * k, v = (y + top) * k, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, at = (p, r, c) => q.data[(Math.min(q.height - 1, r) * q.width + Math.min(q.width - 1, p)) * 4 + c]; return [0, 1, 2].map(c => (at(i, j, c) * (1 - a) + at(i + 1, j, c) * a) * (1 - b) + (at(i, j + 1, c) * (1 - a) + at(i + 1, j + 1, c) * a) * b); };
}
/** The still background with its words, drawn once. */
function ground() {
  const page = new Page(W, H), words = []; for (const q of PANELS) { const [x, y, w, h] = q.box, shift = q.under - 0.32 * BLOCK; if (q.kind === 'meadow') page.cover(meadow(q.box, q.under), q.box); else { const f = q.kind === 'snow' ? land('snow', w, h) : real(q.kind, w, h); page.cover((a, b) => f(a, Math.min(h - 1, Math.max(0, b + shift))), q.box); }
    for (const [a, b, up] of q.roofs ?? []) { const l = Math.round(x + a * BLOCK), r = Math.round(x + b * BLOCK), low = Math.round(y + h - q.under - up * BLOCK); page.cover((u, v) => rockAt(u, v + 20, r - l, low - y + 20, l, y), [l, y, r - l, low - y]); }
    if (x) page.cover(() => colour(C.ink), [x - 1, y, 2, h]); if (y) page.cover(() => colour(C.ink), [x, y - 1, w, 2]); words.push([x + (q.at ?? 12), y + 6, q.name, 14, q.light || q.kind === 'cave' || q.kind === 'city' ? '#efe8d8' : '#26353f']); }
  const file = join(here, `../pictures/heads-moves-${process.pid}.tmp.png`); writePng(file, page.picture(), 1); write(file, file + '.png', words); const p = readPng(file + '.png'); rmSync(file); rmSync(file + '.png'); const rgb = new Float32Array(W * H * 3); for (let i = 0; i < W * H; i++) for (let k = 0; k < 3; k++) rgb[i * 3 + k] = p.data[i * 4 + k]; return rgb;
}
const page = new Page(W, H); let still; const scenes = () => { for (const q of PANELS) q.frames ??= q.show(); };
const flipped = (svg, face) => face < 0 ? group(svg, 'scale(-1 1)') : svg;
/** Draws one panel of one picture. traces: { fire, over }, for measuring. */
function panel(q, i, traces) {
  const [x0, y0, w, h] = q.box, floor = y0 + h - q.under, X = x => x0 + x * BLOCK, Y = y => floor - y * BLOCK, box = q.box, put = (svg, s, more) => page.draw(flipped(svg, s.face), { x: X(s.x), y: Y(s.y), scale: SIZE, box, ...more }), solid = b => { for (let y = b[1]; y < b[1] + b[3]; y++) page.rgb.set(still.subarray((y * W + b[0]) * 3, (y * W + b[0] + b[2]) * 3), (y * W + b[0]) * 3); };
  const things = q.frames[i]; for (const { ring } of things) if (ring) page.draw(Bell.ring(0, 0, ring.r * 100, ring.gap, 50), { x: X(ring.x), y: Y(ring.y), scale: BLOCK / 100, box });
  if (things.some(s => s.ring)) solid([x0, floor, w, q.under]);
  for (const s of things) {
    if (s.ghost) { page.draw(Mask.ghost(s.ghost), { x: X(s.x), y: Y(s.y), scale: SIZE, box, trace: traces?.fire }); continue; } if (!s.who) continue; const o = { who: s.who, pose: s.p, h: s.p.h, glow: q.glow };
    put(Mask.player({ ...o, only: 'flame' }), s, { trace: traces?.fire }); for (const [a, b, up] of q.roofs ?? []) solid([Math.round(X(a)), y0, Math.round(X(b)) - Math.round(X(a)), Math.round(floor - up * BLOCK) - y0]);
    if (s.hook) { const [hx, hy] = Mask.handAt(s.who, s.p), a = [X(s.x) + s.face * hx * SIZE, Y(s.y) + hy * SIZE], b = [X(s.hook[0]), Y(s.hook[1])], l = (c, wide) => `<path d="M${a[0].toFixed(1)} ${a[1].toFixed(1)}L${b[0].toFixed(1)} ${b[1].toFixed(1)}" fill="none" stroke="${c}" stroke-width="${wide}" stroke-linecap="round"/>`; page.draw(l(C.ink, 5) + l(C.thread, 3) + l(C.threadCore, 1.5), { box }); }
    put(Mask.player({ ...o, only: 'body' }), s, { trace: traces?.over }); put(Mask.player({ ...o, only: 'mask' }), s, { trace: traces?.face });
  }
  if (q.kind === 'meadow') { const x = q.box[0] ? HALF - 6.3 : 6.3, held = things.some(s => s.hook); page.draw(`<circle cx="0" cy="0" r="9" fill="${C.ink}"/><circle cx="0" cy="0" r="5.4" fill="none" stroke="${C.thread}" stroke-width="3"/><circle cx="0" cy="0" r="${held ? 3.4 : 2}" fill="${C.threadCore}"/>`, { x: X(x), y: Y(4.95), box }); }
}
function shoot(i) { still ??= ground(); scenes(); page.rgb.set(still); for (const q of PANELS) panel(q, i); const b = Buffer.alloc(W * H * 3); for (let k = 0; k < b.length; k++) { const v = page.rgb[k]; b[k] = v < 0 ? 0 : v > 255 ? 255 : v + 0.5; } return b; }

if (process.argv[2] === 'film') say(moving(join(here, '../pictures/heads-moves.png'), { wide: W, high: H, rate: RATE, many: MANY, shoot, still: true, rest: 1 }));
else if (process.argv[2] === 'look') for (const v of process.argv[4].split(',').map(Number)) { const t = Date.now(); shoot(v); const out = process.argv[3].replace('.png', `-${v}.png`); writePng(out, page.picture(), 1); say(out, Date.now() - t + ' ms'); }
else if (process.argv[2] === 'strip') strip(); else if (process.argv[2] === 'measure') measure(); else if (process.argv[2] === 'room') room(); else say('film, strip, look, room or measure');

/** Is a fire cut off by the upper edge of its panel? */
function room() {
  scenes(); for (const q of PANELS) { let least = [Infinity]; q.frames.forEach((things, i) => { for (const s of things) if (s.who) { const c = Mask.headAt(s.who, s.p), top = Mask.topOf(s.who, s.p.h, s.p.flow.map(f => [f[0], f[1] - s.p.head]), s.p.head, c[0], c[1], 4, s.p.own), left = q.box[3] - q.under - s.y * BLOCK - top * SIZE; if (left < least[0]) least = [left, i, s.who]; } }); say(`${q.name.padEnd(70)} ${least[0].toFixed(1)} pixels left (picture ${least[1]}, ${least[2]})`); if (least[0] < 8) process.exitCode = 1; }
}

/** Moments of the film side by side, cut out round one figure, at game size. */
function strip() {
  const wide = 240, high = 216, S = (k, who, list) => [k, who, list], ROWS = [S(0, 'wick', [2, 7, 10, 14, 20, 29, 42, 52]), S(1, 'reed', [122, 127, 131, 136, 144, 154, 166, 174]), S(2, 'reed', [14, 26, 42, 46, 58, 63, 72, 84]), S(3, 'tallow', [30, 38, 41, 60, 76, 118, 126, 172]), null], TOLL = S(4, 'glim', [30, 44, 46, 47, 48, 111, 112, 113]), BACK = S(5, 'tallow', [20, 70, 100, 125, 136, 140, 146, 224]); ROWS[4] = TOLL;
  const out = new Page(wide * 8, high * 6), words = [], T = [...ROWS, BACK]; still ??= ground(); scenes(); T.forEach(([k, who, list], r) => list.forEach((i, c) => {
    const q = PANELS[k], [x0, y0, w, h] = q.box; page.rgb.set(still); panel(q, i); const s = q.frames[i].find(s => s.who === who || s.ghost?.who === who), cx = Math.round(Math.min(x0 + w - wide / 2, Math.max(x0 + wide / 2, x0 + s.x * BLOCK - 12 * (s.face ?? 1)))), cy = Math.round(Math.max(y0 + high / 2, Math.min(y0 + h - high / 2, y0 + h - q.under - s.y * BLOCK - 52)));
    for (let y = 0; y < high; y++) for (let x = 0; x < wide; x++) { const a = ((cy - high / 2 + y) * W + cx - wide / 2 + x) * 3, b = ((r * high + y) * out.width + c * wide + x) * 3; for (let v = 0; v < 3; v++) out.rgb[b + v] = x < 1 || y < 1 ? 10 : page.rgb[a + v]; } words.push([c * wide + 7, r * high + high - 21, `${(i / RATE).toFixed(2)} s  ${s.ghost ? 'Ghost' : s.what}${s.roof ? ', roof ' + s.roof : ''}`, 12, q.kind === 'meadow' && !q.light || q.kind === 'snow' ? '#f3ead0' : '#f3ead0']);
  })); out.cover((x, y) => { const o = (y * out.width + x) * 3; return y % high < high - 22 ? [out.rgb[o], out.rgb[o + 1], out.rgb[o + 2]] : [out.rgb[o] * 0.25 + 8, out.rgb[o + 1] * 0.25 + 12, out.rgb[o + 2] * 0.25 + 18]; });
  const to = join(here, '../pictures/heads-moves-strip.png'), plain = to + '.tmp.png'; writePng(plain, out.picture(), 1); write(plain, to, words); rmSync(plain); writePng(to, readPng(to), 7); say('pictures/heads-moves-strip.png');
}
/** Every second picture: are the hands seen, how large are the eyes, does the fire fit under the roofs, how near does it come to a danger's colour. */
function measure() {
  scenes(); if (process.argv[3] !== "figures") still ??= ground(); const least = {}, low = (key, v, i) => { if (!least[key] || v < least[key][0]) least[key] = [v, i]; }, w = 260, h = 260, count = {}, own = { ...Mask.HAND };
  const shot = (s, only, without) => { let calls = 0; if (without !== undefined) for (const k in own) Mask.HAND[k] = t => calls++ === without ? '' : own[k](t); const svg = Mask.player({ who: s.who, pose: s.p, h: s.p.h, glow: DAY, only }); Object.assign(Mask.HAND, own); return new Page(w, h).cover(() => [118, 152, 160]).draw(svg, { x: 130, y: 210, scale: SIZE }).picture().data; };
  if (process.argv[3] !== 'colours') for (const [k, q] of PANELS.entries()) for (let i = k % 2; i < MANY; i += 2) for (const s of q.frames[i]) {
    if (!s.who) continue; const key = `${s.what.padEnd(9)}${s.who}`; count[key] = (count[key] ?? 0) + 1; const a = shot(s); if (!s.fresh) [0, 1].forEach(hand => { const b = shot(s, undefined, hand); let seen = 0; for (let p = 0; p < a.length; p += 4) if ([0, 1, 2].some(v => Math.abs(a[p + v] - b[p + v]) >= 16)) seen++; low(`hand ${hand ? 'front' : 'back '} ${key}`, seen, i); });
    const m = shot(s, 'mask'), hip = Mask.headAt(s.who, s.p), t = s.p.head * Math.PI / 180; [-3.9, 9.7].forEach(ex => { const ey = -14.6, X = 130 + (hip[0] + ex * Math.cos(t) - ey * Math.sin(t)) * SIZE, Y = 210 + (hip[1] + ex * Math.sin(t) + ey * Math.cos(t)) * SIZE, rows = new Map(); for (let y = Math.round(Y) - 7; y < Y + 7; y++) for (let x = Math.round(X) - 4; x < X + 4.5; x++) { const o = (y * w + x) * 4; if (lab(m[o], m[o + 1], m[o + 2])[0] > 0.85) rows.set(y, (rows.get(y) ?? 0) + 1); } low(`eyes ${s.p.eyes.padEnd(7)}${s.who.padEnd(7)}high`, rows.size, i); low(`eyes ${s.p.eyes.padEnd(7)}${s.who.padEnd(7)}wide`, Math.max(0, ...rows.values()), i); });
    if (s.roof) { const top = Mask.topOf(s.who, s.p.h, s.p.flow.map(f => [f[0], f[1] - s.p.head]), s.p.head, hip[0], hip[1], 4, s.p.own); low(`room under a roof of ${s.roof}, in Blocks`, +(s.roof - top / UNIT).toFixed(2), i); }
  }
  for (const [k, v] of Object.entries(least).sort()) say(`${k.padEnd(44)} least ${v[0]}  (picture ${v[1]})`);
  if (process.argv[3] === 'figures') return; const near = {}; for (let i = 0; i < MANY; i += 5) { page.rgb.set(still); PANELS.forEach(q => { for (const s of q.frames[i]) { const who = s.who ?? s.ghost?.who; if (!who) continue; const t = { fire: new Float32Array(W * H), over: new Float32Array(W * H) }; t.face = t.fire; const all = q.frames[i]; q.frames[i] = all.filter(v => v === s || v.ring); panel(q, i, t); q.frames[i] = all; const [x0, y0, bw, bh] = q.box; for (let y = y0; y < y0 + bh; y++) for (let x = x0; x < x0 + bw; x++) { const p = y * W + x; if (t.fire[p] < 0.6 || t.over[p] > 0.3) continue; const c = lab(page.rgb[p * 3], page.rgb[p * 3 + 1], page.rgb[p * 3 + 2]); for (const d in DANGERS) { const f = 100 * Math.hypot(...c.map((v, z) => v - DANGERS[d][z])), key = who + ' ' + d; if (!near[key] || f < near[key][0]) near[key] = [f, i, x, y]; } } } }); }
  for (const [k, [f, i, x, y]] of Object.entries(near).sort()) say(`${k.padEnd(14)} nearest ${f.toFixed(1)} (picture ${i}, ${x}, ${y})`);
}
