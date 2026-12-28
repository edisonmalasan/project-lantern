// The new weapons while they are used: what is in the hand, what flies, what runs and what stays for a while.
// 160 units a Block; 0,0 is the cell's top left corner; everything points or looks right. What is held has its hinge where the fist is.
// A cut whose name ends in -edge, and those of the boot's shadow, are white: the game multiplies them with the player's colour, as with the candle's flames.
import { INK, IRON, TIMBER, BRASS } from './house-parts.mjs';
import { Thing } from './world-thing-parts.mjs';
import { drawn } from './drawn.mjs';

const f = v => Math.round(v * 10) / 10;
// Each material: its colour, its shadow, its light.
const HIDE = ['#cdd8da', '#8ea3ac', '#edf2f0'], FAR = ['#9fb1b8', '#7b8f99', '#b4c3c7'], CLAW = '#4a5a66', MOUTH = '#33404a';
const LEATHER = ['#7a5a43', '#523d30', '#a07d5e'], SOLE = ['#d3cbb2', '#9a917b', '#ece6d2'], LACE = '#d8c492';
const WOOD = ['#9b7d57', '#6a5440', '#c0a47a'], FOAM = ['#c9d2b2', '#8f9d83', '#eef1dd'], ICE = ['#b3c8cd', '#7f9aa5', '#e6f0ef'];
const BONE = ['#d9d1b8', '#a19a84', '#efe9d6'], STRIPE = '#5f6a76', JELLY = ['#699978', '#456b5a', '#a3c7a0'], SILT = ['#9c8558', '#6b5a3f', '#c2ab79'];
const STONE = ['#8d8f89', '#5d6160', '#b4b5aa'], GLOW = ['#cfc47a', '#9c9256', '#f1eab8'], PAPER = ['#e2dcc8', '#aaa38f', '#f6f2e4'], STEM = ['#6f8a5e', '#485f45', '#8fa77a'];
const STRIPED = ['#6d8089', '#4c5c66'];
const WHITE = '#ffffff', CORE = '#fdf8e6';

/** The same path, turned (degrees, clockwise), made larger and moved. It takes M L C Q Z only. */
const T = (d, x, y, turn = 0, k = 1, ky = k) => { const c = Math.cos(turn * Math.PI / 180), s = Math.sin(turn * Math.PI / 180); return d.replace(/(-?[\d.]+)[ ,]+(-?[\d.]+)/g, (_, a, b) => `${f(x + a * k * c - b * ky * s)} ${f(y + a * k * s + b * ky * c)}`); };
const ball = (x, y, a, b = a) => { const p = a * .552, q = b * .552; return `M${f(x - a)} ${f(y)}C${f(x - a)} ${f(y - q)} ${f(x - p)} ${f(y - b)} ${f(x)} ${f(y - b)}C${f(x + p)} ${f(y - b)} ${f(x + a)} ${f(y - q)} ${f(x + a)} ${f(y)}C${f(x + a)} ${f(y + q)} ${f(x + p)} ${f(y + b)} ${f(x)} ${f(y + b)}C${f(x - p)} ${f(y + b)} ${f(x - a)} ${f(y + q)} ${f(x - a)} ${f(y)}Z`; };
/** A drop with its thick end at x, y and its tail behind it, towards turn. */
const tear = (x, y, r, long, turn = 0) => T(`M${r} 0C${r} ${r * .75} ${r * .5} ${r} 0 ${r}C${-r} ${r} ${-r * 1.3} ${r * .4} ${-long} 0C${-r * 1.3} ${-r * .4} ${-r} ${-r} 0 ${-r}C${r * .5} ${-r} ${r} ${-r * .75} ${r} 0Z`, x, y, turn);
const all = (marks, ...m) => marks.map(([d, c]) => [T(d, ...m), c]);

// ---------------------------------------------------------------- Cold Nose
// White hide, claws and nostrils of Nine Breaths. Three of the nine are left on its back; the tenth is its own, and larger than them all.
const NW = 232, NH = 200;
const LEG = 'M-13 -14C-15 4 -10 16 -8 25C-13 30 -13 38 -7 40L15 40C20 35 17 29 9 27C10 14 14 2 13 -14Z';
const LEGLINE = 'M-13 2C-13 12 -9 18 -8 25C-13 30 -13 38 -7 40L15 40C20 35 17 29 9 27C10 18 12 12 13 2';
const EAR = 'M-13 -28C-20 -46 -20 -58 -14 -70C2 -62 12 -50 15 -32Z';
const HEAD = 'M-22 12L-34 10L-26 1L-37 -7L-25 -12L-31 -25L-18 -26C-15 -30 -12 -33 -8 -34C8 -40 24 -34 32 -24C42 -20 54 -18 60 -10C64 0 58 10 48 14C34 19 20 24 4 26C-8 27 -18 22 -22 12Z';
const JAW = 'M4 14C20 18 36 14 46 14C46 24 36 31 22 32C10 32 2 26 4 14Z';
const TAIL = 'M10 8C-8 14 -34 10 -50 -10C-60 -24 -60 -40 -50 -52C-44 -36 -30 -24 -4 -18C6 -14 12 -4 10 8Z';
const BODY = 'M2 -8C-2 -34 18 -44 44 -42C64 -44 92 -44 98 -18C102 4 90 18 70 16C52 12 36 14 22 18C8 18 2 8 2 -8Z';
/** at: the rump. turn: of the whole animal. legs: back far, back near, front far, front near, in degrees. head: [turn, forward, down], tail: its turn, open: how far the jaw hangs. */
function animal({ at: [x, y], turn = 0, legs, lift = [0, 0, 0, 0], head = [0, 0, 0], tail = 0, open = 0, asleep = false, squash = 1, high = NH, long = 1, wall }) {
  const c = new Thing(NW, high), o = (d, u = 0, v = 0, t = 0) => T(T(d, u * long, v * squash, t), x, y, turn);
  // wall: how far away the wall is that all four soles lie flat on. The leg then slants to it, legs[i] forward.
  const flat = (d, i, u) => d.replace(/(-?[\d.]+)[ ,]+(-?[\d.]+)/g, (_, a, b) => { const q = Math.min(1, Math.max(0, (+b + 14) / 39)); return `${f(u * long + +a + legs[i] * q * q * (3 - 2 * q))} ${f(+b > 25 ? wall - 40 + +b : -8 + (wall - 7) * q)}`; });
  const limb = (i, u, far) => { const m = far ? FAR : HIDE, k = d => wall ? T(flat(d, i, u), x, y, turn) : o(T(d, 0, 0, 0, 1, 1 - lift[i]), u, 2, legs[i]);
    c.part(k(LEG), m, [[k('M2 -20L24 -20L24 50L4 50C8 24 6 6 2 -20Z'), m[1]]], 4.6, k(LEGLINE)); c.line(k('M0 39L1 34M7 39L8 34M13 38L13 34'), 3.4, CLAW); };
  limb(0, 26, true); limb(2, 88, true);
  c.part(o(TAIL, 6, -14, tail), HIDE, [[o('M20 20C-10 22 -40 14 -62 -20L-46 -22C-30 -8 -10 -2 12 -4Z', 6, -14, tail), HIDE[1]], [o('M-50 -46C-52 -32 -44 -18 -32 -12C-40 -24 -46 -34 -46 -44Z', 6, -14, tail), HIDE[2]]]);
  const trunk = d => o(T(d, 0, 0, 0, long, 1));
  c.part(trunk(BODY), HIDE, [[trunk('M-10 -6C20 4 60 6 110 -10L110 30L-10 30Z'), HIDE[1]], [trunk('M14 -30C28 -38 50 -38 70 -37C52 -32 30 -30 16 -22Z'), HIDE[2]]]);
  for (const u of [30, 48, 66]) c.mark(o(ball(u, -31, 4.6, 3.2)));
  limb(1, 16, false); limb(3, 78, false);
  if (wall) for (const u of [16, 78]) c.mark(o(ball(u, -5, 20, 17)), HIDE[0]);
  const [hu, hv, ht] = [92 * long + head[1], -28 + head[2], head[0]], h = d => o(d, hu, hv, ht);
  c.part(h(T(EAR, 16, 1, 12)), FAR);
  if (open) { const j = d => h(T(d, 0, 0, open)); c.part(h(T('M0 0L54 0L44 18L4 24Z', 0, 4, open * .6)), [MOUTH], [], 3); c.part(j(JAW), HIDE, [[j('M0 24C20 28 36 24 48 14L48 40L0 40Z'), HIDE[1]]], 4.4); c.mark(j('M34 15L38 6L42 14Z'), HIDE[2]); }
  c.part(h(HEAD), HIDE, [[h('M-30 8C-10 16 20 14 66 -2L66 40L-30 40Z'), HIDE[1]], [h('M-14 -22C-6 -32 12 -34 24 -26C10 -26 -4 -22 -14 -12Z'), HIDE[2]]]);
  c.part(h(EAR), HIDE, [[h('M-10 -36C-14 -48 -14 -56 -11 -62C-2 -54 4 -46 6 -36Z'), HIDE[1]]]);
  if (open) c.mark(h('M36 16L41 25L45 14Z'), HIDE[2]); else c.line(h('M53 10C42 13 32 12 23 8'), 3);
  c.line(h(asleep ? 'M12 -9C16 -5 21 -5 25 -9' : 'M18 -13L18.4 -9'), asleep ? 3.4 : 8.4);
  // The nose: large, wet, and the first thing one sees.
  c.mark(h(ball(56, -9, 13.5, 11.5))); c.line(h('M50 -14C52 -17 56 -18 59 -17'), 4, '#8397a3');
  c.mouth = [48, 16].map((_, i) => { const m = h('M50 16').match(/-?[\d.]+/g).map(Number); return m[i]; });
  return c;
}
const F = NH - 54;
const nose = {
  'nose-stand': { at: [60, F], legs: [6, -4, 4, -4] },
  'nose-run-1': { at: [56, F - 6], turn: -4, legs: [-46, -34, 42, 30], lift: [.1, .1, .2, .1], head: [6, 0, 0], tail: 26 },
  'nose-run-2': { at: [54, F - 12], turn: -9, legs: [60, 46, -52, -64], lift: [.06, 0, .1, .1], head: [10, 4, 2], tail: 38 },
  'nose-run-3': { at: [54, F - 13], turn: 2, legs: [50, 62, -56, -44], lift: [.1, .1, .05, .1], head: [2, 6, 2], tail: 34 },
  'nose-run-4': { at: [58, F - 5], turn: 6, legs: [-26, -40, 14, 30], lift: [.2, .2, .02, .1], head: [-4, 0, -2], tail: 20 },
  'nose-lean': { at: [44, F + 3], turn: -7, legs: [26, 16, -40, -50], lift: [.16, .16, .08, .04], head: [14, -10, 4], tail: 60 },
  'nose-bite': { at: [58, F - 7], turn: -5, legs: [50, 40, -46, -60], lift: [0, 0, .1, .1], head: [-22, 14, -2], tail: 30, open: 44 },
  'nose-sit': { at: [76, F + 12], turn: -34, legs: [-34, -26, 34, 30], lift: [.42, .42, -.42, -.42], head: [40, -4, -2], tail: 14 },
  'nose-come': { at: [58, 86], turn: 10, legs: [84, 70, 60, 46], lift: [.3, .3, .3, .3], head: [18, -8, 4], tail: 70 },
  'nose-haul-1': { at: [54, F - 2], turn: 6, legs: [28, 12, -20, -34], lift: [.02, .1, .3, .24], head: [18, 2, 6], tail: 8, open: 22 },
  'nose-haul-2': { at: [54, F - 2], turn: 6, legs: [6, 30, -36, -18], lift: [.1, .04, .22, .32], head: [22, 0, 6], tail: 0, open: 22 },
  'nose-hold': { at: [46, F - 4], turn: 12, legs: [22, 34, -44, -30], lift: [0, .04, .36, .3], head: [16, 4, 8], tail: 34, open: 24 }
};
/** Up or down a shaft one Block wide: stretched along the wall, all four paws flat on it, its tail against the other. The hinge is in the shaft's middle. */
const CLIMB = 272;
const climb = i => animal({ at: [111, 214 - i * 14], turn: -90, high: CLIMB, long: i ? 1.08 : 1.24, wall: 67, legs: i ? [18, -30, -10, 44] : [-34, 12, 50, -2], head: [i ? 26 : 20, i ? -4 : -2, i ? 18 : 20], tail: i ? 18 : 14 });
/** Still for two seconds: all of it is gone but its nose, and what it breathes. */
function hidden() {
  const c = new Thing(96, 80);
  c.part('M10 80C20 58 34 42 52 34C64 30 74 38 72 50C66 60 58 68 52 80Z', HIDE, [['M28 84C40 66 56 58 80 46L80 84Z', HIDE[1]]], 4.4, 'M12 74C20 58 34 42 52 34C64 30 74 38 72 50C66 60 60 66 56 74').line('M64 54C56 56 50 62 46 70', 3);
  c.mark(T(ball(0, 0, 14, 11.5), 66, 37, -36)).line('M58 35C59 31 62 28 66 28', 4, '#8397a3');
  c.cord('M84 26C91 23 90 16 83 17', 3, HIDE[0]);
  return c;
}

// ---------------------------------------------------------------- The Other Boot
// 0 to 100 across, sole at 0, up is negative. The street, or nothing, is under the sole's own line.
const lace = (c, d, w) => c.line(d, w + 6).line(d, w, LACE);
function boot(w, h, k, { x = 4, floor = h - 4, street = false, tall = 1, loose = true, ink = 6 } = {}) {
  const c = new Thing(w, h), o = d => T(d, x, floor, 0, k), top = -96 * tall, s = street ? -9 : 0;
  const upper = `M4 ${s - 13}C10 ${s - 40} 6 ${top + 40} 4 ${top}L54 ${top - 4}C55 ${top + 34} 52 ${s - 56} 58 ${s - 48}C66 ${s - 42} 80 ${s - 42} 90 ${s - 34}C98 ${s - 27} 100 ${s - 20} 99 ${s - 12}Z`;
  c.part(o(upper), LEATHER, [
    [o(`M-2 ${s - 24}C24 ${s - 20} 40 ${s - 26} 52 ${s - 36}C66 ${s - 24} 84 ${s - 20} 104 ${s - 24}L104 0L-2 0Z`), LEATHER[1]], [o(`M-2 ${top - 6}L14 ${top - 6}C18 ${top + 40} 16 ${s - 40} 12 ${s - 10}L-2 ${s - 10}Z`), LEATHER[1]],
    [o(`M66 ${s - 38}C76 ${s - 39} 86 ${s - 35} 92 ${s - 28}C82 ${s - 32} 74 ${s - 33} 66 ${s - 33}Z`), LEATHER[2]], [o(`M18 ${top - 2}L29 ${top - 2}C31 ${top + 26} 31 ${top + 34} 29 ${s - 48}C25 ${s - 44} 22 ${s - 44} 20 ${s - 46}C22 ${top + 34} 21 ${top + 20} 18 ${top - 2}Z`), LEATHER[2]]], ink);
  // Its tongue leans out, and a seam runs round the toe.
  c.line(o(`M72 ${s - 41}C68 ${s - 32} 70 ${s - 22} 76 ${s - 13}M27 ${s - 14}C24 ${s - 34} 26 ${s - 46} 30 ${s - 54}`), 3.4);
  // The sole: thick and pale, right across all that it hits.
  const sole = `M0 ${s - 15}L100 ${s - 15}L100 ${s}L38 ${s}L35 ${s - 5}L29 ${s - 5}L28 ${s}L0 ${s}Z`;
  c.part(o(sole), SOLE, [[o(`M-4 ${s - 6}L26 ${s - 6}L28 ${s - 9}L40 ${s - 9}L42 ${s - 5}L104 ${s - 5}L104 4L-4 4Z`), SOLE[1]], [o(`M0 ${s - 15}L100 ${s - 15}L100 ${s - 12}L0 ${s - 12}Z`), SOLE[2]]], ink);
  c.line(o([8, 17, 48, 58, 68, 78, 88].map(u => `M${u} ${s - 5}L${u} ${s - 1}`).join('')), 4);
  const rows = tall > .8 ? [-44, -57, -70, -83] : [-44, -56];
  for (const [i, v] of rows.entries()) lace(c, o(`M${36 - i} ${s + v + 2}L${57 - i * 1.2} ${s + v - 3}`), 1.7 * k);
  if (loose) lace(c, o(`M55 ${s - 60}C72 ${s - 78} 86 ${s - 74} 80 ${s - 64}C74 ${s - 55} 64 ${s - 64} 74 ${s - 70}C88 ${s - 76} 96 ${s - 60} 90 ${s - 47}`), 1.5 * k);
  if (street) {
    // It has come through somewhere: cobbles stick to it, and a patch and a street sign to its side.
    let u = 0; for (const [i, l] of [11, 13, 10, 14, 11, 13, 12, 16].entries()) { const a = u, b = u + l; u = b; c.part(o(`M${a + .4} -8.6L${b - .4} -8.6L${b - (i === 7 ? 0 : .8)} 0L${a + (i ? .8 : 0)} 0Z`), STONE, [[o(`M${a} -3.6L${b} -3.6L${b} 3L${a} 3Z`), STONE[1]], [o(`M${a + 2} -7.6L${b - 3} -7.6L${b - 3} -6.6L${a + 2} -6.6Z`), STONE[2]]], 4.4); }
    c.part(o('M12 -47L28 -50L30 -36L14 -33Z'), WOOD, [[o('M12 -39L32 -43L32 -30L12 -30Z'), WOOD[1]]], 5).line(o('M10 -43L15 -44M20 -52L20.6 -46M31 -44L26 -43M22 -31L21 -37'), 5, SOLE[1]);
  }
  return c;
}
/** Out of the dark: its shaft comes from nowhere. */
const fading = (c, tall) => { const q = c.picture(); for (let y = 0; y < tall; y++) { const m = Math.min(1, y / tall) ** 1.4; for (let i = y * q.w * 4; i < (y + 1) * q.w * 4; i++) q.p[i] *= m; } return q; };
function bootHeld() {
  const c = new Thing(168, 136), k = bootPaths(d => T(d, 134, 112, -90, .74));
  lace(c, 'M70 70C44 82 22 66 22 88C22 104 40 100 36 116', 2.8);
  c.back.push(...k.back); c.front.push(...k.front); return c;
}
// From the player's middle to exactly 1.4 Blocks, and 1 Block high. Turn it for the other three ways.
function bootKick() {
  const c = new Thing(236, 168), y = 84;
  // Three streaks behind it: it goes forward and not down.
  for (const [v, a, l] of [[24, 30, 66], [y + 8, 12, 60], [146, 42, 88]]) c.part(`M${a} ${v}C${a + 24} ${v - 5} ${l} ${v - 6} ${l + 18} ${v - 5}L${l + 18} ${v + 5}C${l} ${v + 6} ${a + 24} ${v + 5} ${a} ${v}Z`, [SOLE[2]], [], 4);
  const m = d => T(d, 149, 158, -32, .9);
  const k = bootPaths(m); c.back.push(...k.back); c.front.push(...k.front);
  lace(c, 'M112 66C86 34 44 40 26 66C18 78 14 82 8 84', 3);
  return c;
}
/** The boot again, laid out by any path map. */
function bootPaths(m) {
  const c = new Thing(8, 8), b = boot(8, 8, 1, { x: 0, floor: 0, loose: false, ink: 5 });
  c.back = b.back.map(m); c.front = b.front.map(p => p.svg ? { svg: p.svg.replace(/ d="([^"]+)"/g, (_, d) => ` d="${m(d)}"`) } : { ...p, d: m(p.d), edge: m(p.edge), marks: p.marks.map(([d, q]) => [m(d), q]) });
  return c;
}
// Its shadow on the ground: a sole's outline from left to right, in three pieces, and a notch for each kick.
const shadowEnd = () => { const c = new Thing(64, 56); c.front.push({ svg: `<path d="M64 14L34 14C18 14 8 20 8 28C8 36 18 42 34 42L64 42Z" fill="${INK}" fill-opacity=".5"/>` }); return c.line('M70 14L34 14C18 14 8 20 8 28C8 36 18 42 34 42L70 42', 12).line('M70 14L34 14C18 14 8 20 8 28C8 36 18 42 34 42L70 42', 6, WHITE); };
const shadowMiddle = () => { const c = new Thing(16, 56); c.front.push({ svg: `<path d="M-8 14L24 14L24 42L-8 42Z" fill="${INK}" fill-opacity=".5"/>` }); return c.line('M-8 14L24 14M-8 42L24 42', 12).line('M-8 14L24 14M-8 42L24 42', 6, WHITE); };
const shadowNotch = () => new Thing(24, 56).line('M12 0L12 28', 15).line('M12 2L12 28', 8, WHITE);

// ---------------------------------------------------------------- Camel Spit
// The front of a camel on a stick, sewn from sacking, with a wooden muzzle. It has no manners.
function camel(spits) {
  const c = new Thing(176, 176);
  c.part('M22 162C26 140 40 118 44 92C46 74 46 60 54 44L70 36C92 26 112 36 118 54C108 62 104 76 100 92C94 118 74 146 64 164C48 168 32 168 22 162Z', WOOD, [['M70 36L130 40L100 92C94 118 74 146 60 170L44 170C70 130 82 100 80 70Z', WOOD[1]], ['M52 60C50 90 42 120 32 146C50 122 58 92 60 62Z', WOOD[2]]]);
  c.line('M48 100L60 104M42 118L54 124M34 136L46 142', 4.4, LACE);
  c.part('M52 46C40 38 34 24 40 12C54 14 64 26 66 38Z', WOOD, [['M48 36C42 28 42 22 44 18C52 24 56 30 58 38Z', WOOD[1]]], 4.6);
  c.part('M66 40C74 24 96 22 112 34C116 44 112 56 104 62C88 66 70 58 66 40Z', WOOD, [['M74 36C82 28 96 28 106 36C96 34 84 36 76 44Z', WOOD[2]]], 4.6);
  if (spits) {
    c.part('M100 42C116 36 132 40 144 46C154 48 158 56 154 62C150 72 128 76 108 72C98 66 96 50 100 42Z', BONE, [['M96 62C116 68 140 66 160 56L160 90L96 90Z', BONE[1]]], 4.8);
    c.part(ball(152, 57, 9, 11), [INK], [], 3); c.line('M126 48L128 46', 6);
    c.line('M84 46C90 42 96 42 100 46', 4.4);
  } else {
    c.part('M102 66C114 72 130 74 142 70C144 82 132 90 116 88C104 86 98 76 102 66Z', BONE, [['M98 80C116 84 132 80 146 70L146 100L98 100Z', BONE[1]]], 4.6);
    c.part('M100 40C116 32 138 38 150 48C158 56 154 68 142 70C126 74 110 70 102 66C96 58 96 46 100 40Z', BONE, [['M96 60C116 66 138 64 160 54L160 90L96 90Z', BONE[1]], ['M108 44C120 40 132 44 140 50C128 48 116 48 108 52Z', BONE[2]]], 4.8);
    c.line('M138 54L142 53', 6); c.mark(ball(91, 47, 6, 7)); c.line('M80 40C88 34 98 36 104 42', 4.6);
  }
  // The hem, and the stick that is held.
  c.part('M34 158L52 160L48 172L32 170Z', TIMBER, [], 4.4);
  return c.part('M20 148C34 156 52 158 68 154L66 168C50 171 32 170 17 162Z', STRIPED, [['M44 150L72 146L72 176L44 176Z', STRIPED[1]]], 4.6);
}
/** Froth: a hard shape with a few bubbles, and no glow. */
function glob(two) {
  const c = new Thing(112, 80);
  c.part(two ? 'M88 40C90 54 80 66 66 68C52 70 44 62 32 62C22 62 16 58 6 60C14 52 22 52 28 46C20 42 14 42 8 34C20 32 30 34 38 26C46 14 62 10 74 16C84 20 88 30 88 40Z' : 'M88 40C88 54 78 68 64 68C50 68 42 58 30 54C20 52 14 48 4 48C12 40 22 40 30 36C24 30 22 28 18 20C30 20 38 22 44 20C54 10 68 10 78 18C86 24 88 32 88 40Z', FOAM, [['M96 44C84 60 60 62 34 52L30 80L100 80Z', FOAM[1]], [ball(68, 27, 9, 6), FOAM[2]]]);
  return c.line(two ? 'M52 38C54 32 62 32 63 38C63 44 53 45 52 38Z' : 'M50 44C52 37 61 38 61 44C60 50 51 51 50 44Z', 2.8).mark(ball(76, 44, 3.6), FOAM[2]);
}
/** Hanging on a Mob that it slows. The hinge is on the Mob's upper edge. */
function stuck() {
  const c = new Thing(144, 112);
  c.part('M12 30C16 12 44 8 72 10C102 8 128 14 132 30C136 44 128 50 126 62C124 74 112 74 111 62C110 52 104 50 100 56C96 70 98 88 90 96C82 102 74 94 76 80C78 66 72 54 64 56C56 58 58 74 48 76C38 76 40 62 34 54C22 52 8 46 12 30Z', FOAM, [['M4 34C30 46 60 34 84 44C110 40 126 40 142 30L142 112L4 112Z', FOAM[1]], ['M24 24C36 16 54 16 68 17C54 22 38 24 28 32Z', FOAM[2]], [T(ball(0, 0, 4, 10), 84, 78), FOAM[0]]]);
  return c.line('M94 26C96 19 106 19 107 26C107 33 95 33 94 26Z', 2.8).line('M46 40C48 34 55 35 55 40C54 45 47 45 46 40Z', 2.6);
}
/** The third one: right in its eyes. A splash as broad as a head, with the circle that it now runs in. */
function inEyes() {
  const c = new Thing(136, 120);
  c.part('M66 20C72 6 80 6 82 20C84 30 98 26 110 20C122 16 126 24 116 32C106 40 116 46 126 52C132 60 124 66 112 64C102 62 100 70 104 82C106 94 96 96 90 86C84 76 78 78 74 92C70 108 60 106 60 92C60 78 50 78 40 86C28 94 22 86 32 76C40 68 30 62 18 62C6 60 6 50 18 48C32 46 34 40 26 30C20 20 28 14 38 22C50 32 62 32 66 20Z', FOAM, [['M4 60C40 76 90 70 134 52L134 120L4 120Z', FOAM[1]], ['M44 32C54 34 62 32 68 28C62 40 50 42 42 40Z', FOAM[2]]]);
  return c.line('M70 54C68 50 74 48 77 52C81 58 74 65 67 63C57 60 57 46 68 42C80 39 90 48 88 59', 4.6);
}
const splat = () => new Thing(80, 112).part('M76 8C76 40 76 70 76 104C60 104 60 90 58 78C40 86 30 78 44 68C20 66 14 54 40 52C24 40 32 32 50 40C52 26 60 12 76 8Z', FOAM, [['M80 60C60 66 40 60 20 58L20 112L80 112Z', FOAM[1]]]);
/** One of seven that make the cone: 5 Blocks long, 0.75 wide at its end. Its point is the hinge. */
function ray() {
  const c = new Thing(808, 136), y = 68, wide = u => 4 + 56 * u / 800;
  c.front.push({ svg: `<path d="M20 ${y - 4}L760 ${y - 58}C790 ${y - 40} 800 ${y - 20} 800 ${y}C800 ${y + 20} 790 ${y + 40} 760 ${y + 58}L20 ${y + 4}Z" fill="${FOAM[0]}" fill-opacity=".34"/>` });
  // Long strings of it, and before them the globs. Few have ink, so that whoever stands in it is still seen.
  c.front.push({ svg: [[60, 420, -.5, 5], [90, 560, .5, 6], [40, 640, 0, 6], [380, 740, -.75, 7], [430, 770, .3, 7], [520, 770, -.25, 6], [500, 740, .8, 6]].map(([a, b, v, t], i) => `<path d="${tear(b, y + v * wide(b), t, b - a, Math.atan2(v * wide(b), b) * 180 / Math.PI)}" fill="${FOAM[i % 2 ? 0 : 2]}"/>`).join('') });
  const list = []; let n = 0;
  for (const [u, v, r] of [[150, .1, 8], [262, -.45, 10], [340, .5, 13], [450, -.1, 12], [540, -.62, 17], [600, .5, 18], [778, -.06, 21], [764, .6, 20], [768, -.62, 19]]) { const q = v * wide(u), way = Math.atan2(q, u) * 180 / Math.PI; list.push([tear(u, y + q, r, r * 2.6, way), FOAM[n % 3 === 1 ? 2 : 0]]); n++; }
  return c.many(list, 6);
}
// What the big one leaves: ice, up to 3 Blocks wide, flat on the ground.
const icePiece = (w, d, more, light) => { const c = new Thing(w, 48); c.part(d, ICE, [[more, ICE[1]], [light, ICE[2]]], 4.6); return c; };
const iceEnd = () => icePiece(80, 'M88 48L6 48C6 38 18 36 26 34C34 26 50 26 62 24L88 24Z', 'M0 42C30 38 60 40 90 38L90 52L0 52Z', 'M30 34C44 28 64 28 90 27L90 31C66 32 46 33 30 36Z');
const iceMiddle = two => icePiece(80, two ? 'M-8 24L20 24C32 24 36 28 48 28C62 28 68 24 88 24L88 48L-8 48Z' : 'M-8 24L30 24C36 14 44 14 48 24L88 24L88 48L-8 48Z', 'M-10 38C30 41 50 37 90 38L90 52L-10 52Z', 'M-10 27C20 27 40 31 90 27L90 31C40 35 20 32 -10 31Z').line(two ? 'M30 33L38 39L36 44' : 'M60 32L54 38L60 44', 2.8, ICE[1]);

// ---------------------------------------------------------------- Long Sting
// Bones and striped skin. From the hand: the haft, links of half a Block, and a last Block with the sting.
function haft() {
  const c = new Thing(136, 56);
  c.part('M6 18C16 14 48 18 62 17L62 39C48 38 16 42 6 38C2 34 2 22 6 18Z', WOOD, [['M0 30L70 29L70 50L0 50Z', WOOD[1]], ['M10 21L54 21L54 24L10 24Z', WOOD[2]]]).line('M18 17L21 39M32 18L35 38M46 18L49 38', 4.4, STRIPE);
  c.part('M60 13L74 12L76 43L62 43Z', BRASS, [['M58 30L80 29L80 48L58 48Z', BRASS[1]]], 4.4);
  c.part('M75 18C92 14 112 18 134 23L134 33C112 38 92 42 75 38Z', BONE, [['M70 30L140 29L140 44L70 44Z', BONE[1]]], 4.4).line('M90 17L93 39M106 18L109 37M121 21L123 35', 4.8, STRIPE);
  return c;
}
function link() {
  const c = new Thing(96, 48);
  c.part('M8 24C8 16 30 17 48 18C66 17 88 16 88 24C88 32 66 31 48 30C30 31 8 32 8 24Z', ['#c3b48c', '#8b7f62'], [['M0 25L96 25L96 40L0 40Z', '#8b7f62']], 4.4).line('M27 17L30 31M46 18L49 30M65 17L68 31', 5, STRIPE);
  c.part('M78 24C72 16 78 8 85 12C92 8 98 16 92 24C98 32 92 40 85 36C78 40 72 32 78 24Z', BONE, [['M70 26L98 26L98 44L70 44Z', BONE[1]]], 4);
  return c;
}
function tip() {
  const c = new Thing(176, 80), y = 36;
  c.part(`M8 ${y}C8 ${y - 8} 30 ${y - 7} 56 ${y - 7}L70 ${y - 9}L70 ${y + 9}L56 ${y + 7}C30 ${y + 7} 8 ${y + 8} 8 ${y}Z`, ['#c3b48c'], [[`M0 ${y + 1}L80 ${y + 1}L80 ${y + 16}L0 ${y + 16}Z`, '#8b7f62']], 4.4).line(`M28 ${y - 7}L31 ${y + 7}M46 ${y - 7}L49 ${y + 7}`, 5, STRIPE);
  c.part(`M66 ${y - 14}C80 ${y - 24} 100 ${y - 22} 112 ${y - 12}C132 ${y - 14} 154 ${y - 8} 167 ${y + 6}C150 ${y + 2} 134 ${y + 4} 120 ${y + 14}C108 ${y + 26} 82 ${y + 24} 68 ${y + 14}C60 ${y + 6} 60 ${y - 6} 66 ${y - 14}Z`, BONE, [[`M56 ${y + 6}C90 ${y + 12} 116 ${y + 4} 170 ${y + 4}L170 ${y + 40}L56 ${y + 40}Z`, BONE[1]], [`M76 ${y - 12}C86 ${y - 17} 98 ${y - 16} 106 ${y - 8}C94 ${y - 10} 84 ${y - 8} 74 ${y - 4}Z`, BONE[2]]]);
  return c.line(`M112 ${y - 11}C108 ${y - 2} 112 ${y + 6} 118 ${y + 13}`, 3.6);
}
const crack = () => new Thing(112, 112).part('M108 56L70 62L86 88L62 70L52 108L48 68L18 84L42 60L4 52L42 48L26 18L52 42L62 6L64 44L92 28L72 50Z', [SOLE[2]], [], 5);
/** Over the marked one: the sting itself. Your own is pale and has a full ring; a friend's is dark, and its ring is open. */
function mark(own) {
  const c = new Thing(88, 104), m = own ? BONE : ['#33424f', '#25323d', '#4c6070'], edge = own ? BONE[2] : '#8ba0aa', ring = own ? 'M44 12C62 12 74 22 74 36C74 50 62 60 44 60C26 60 14 50 14 36C14 22 26 12 44 12Z' : 'M24 18C14 26 12 42 22 52M64 18C74 26 76 42 66 52';
  c.line(ring, 13).line(ring, 6, edge);
  const s = 'M34 22C42 14 54 18 56 30C58 44 54 58 60 70C64 80 56 92 42 98C48 88 46 80 40 70C32 56 26 34 34 22Z';
  if (!own) c.line(s, 11).line(s, 6.4, edge);
  c.part(s, m, [['M46 14C50 40 44 60 54 80L44 104L76 104L70 14Z', m[1]]], own ? 5 : 1);
  return c.line('M36 38C42 42 50 42 56 38M39 52C44 56 50 56 55 52', 3.4, own ? STRIPE : edge);
}

// ---------------------------------------------------------------- Ten Drops
// Ten stalks out of the pond, a light on each. Thrown, the stalks are bare until the next ten have grown.
const stalks = Array.from({ length: 10 }, (_, i) => { const a = (-72 + i * 16) * Math.PI / 180, l = i % 2 ? 100 : 74; return [40 + Math.cos(a) * l, 104 + Math.sin(a) * l * .92, a]; });
function sprig(full) {
  const c = new Thing(168, 208);
  for (const [x, y, a] of stalks) c.cord(`M40 104Q${f(40 + Math.cos(a - .25) * 46)} ${f(104 + Math.sin(a - .25) * 44)} ${f(x)} ${f(y)}`, 4, STEM[full ? 0 : 1]);
  c.part('M8 96C22 90 40 92 54 98L54 110C40 116 22 118 8 112Z', STEM, [['M0 106L60 105L60 122L0 122Z', STEM[1]], ['M14 98L44 99L44 102L14 101Z', STEM[2]]], 4.8);
  c.line('M20 94L22 114M32 93L34 115', 3.4);
  for (const [x, y] of stalks) if (full) c.mark(ball(x, y, 12.5)).mark(ball(x, y, 9), CORE); else c.mark(ball(x, y, 6)).mark(ball(x, y, 3), STEM[2]);
  return c;
}
// The body of a drop is 0.35 Blocks across. Round it a soft glow, without an edge, goes out to where it touches: 0.5 Blocks. That of the Big Spark is larger.
const bead = (x, y, r, long) => T(`M${r} 0C${r} ${r * .55} ${r * .55} ${r} 0 ${r}C${-r * .6} ${r} ${-r * .8} ${r * .5} ${-r} ${r * .3}C${-r * 1.3} ${r * .1} ${-long * .8} ${r * .1} ${-long} 0C${-long * .8} ${-r * .1} ${-r * 1.3} ${-r * .1} ${-r} ${-r * .3}C${-r * .8} ${-r * .5} ${-r * .6} ${-r} 0 ${-r}C${r * .55} ${-r} ${r} ${-r * .55} ${r} 0Z`, x, y);
const DROPS = { false: [104, 88, 62, 44, 28, 40, 58], true: [152, 112, 96, 56, 34, 47, 84] };
const shining = (w, h, svg) => ({ w, h, pad: 0, picture() { const S = 3; return drawn(svg, this.w * S, this.h * S, { x: this.pad * S, y: this.pad * S, scale: S }).smaller(0, 0, this.w, this.h, 1 / S); } });
const dropEdge = big => { const [w, h, x, y, r, far, long] = DROPS[big]; return shining(w, h, `<defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="${x}" cy="${y}" r="${far}"><stop offset="0" stop-color="#fff" stop-opacity=".62"/><stop offset=".62" stop-color="#fff" stop-opacity=".42"/><stop offset=".84" stop-color="#fff" stop-opacity=".13"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs><path d="${ball(x, y, far)}" fill="url(#g)"/><path d="${bead(x, y, r, long)}" fill="${INK}"/><path d="${bead(x, y, r - 3.5, long - 6)}" fill="#fff"/>`); };
const drop = big => { const [w, h, x, y, r, , long] = DROPS[big]; return new Thing(w, h).mark(bead(x + 1, y, r - 9.5, long - 16), '#f6e9bd').mark(bead(x + 2, y, r - 14, long - 24), CORE); };
const splash = () => { const c = new Thing(112, 112), list = [ball(56, 56, 13)]; for (let i = 0; i < 6; i++) { const a = i * 60 + 12; list.push(T(tear(40, 0, 7.5, 20), 56, 56, a)); } return c.many(list.map(d => [d, CORE]), 8); };
/** Without Light it only coughs. */
const dry = () => { const c = new Thing(120, 88), m = ['#8d979a', '#697478', '#aab3b3']; return c.part('M14 48C10 34 26 26 36 32C42 16 66 16 70 32C82 22 104 32 100 48C108 60 92 72 80 64C70 76 50 76 44 64C32 72 14 64 14 48Z', m, [['M4 54C30 60 80 62 112 48L112 88L4 88Z', m[1]], ['M42 32C48 24 60 24 64 32C56 30 48 32 42 38Z', m[2]]]).line('M32 46C30 40 38 38 41 43M72 50C70 44 80 42 83 48', 3); };

// ---------------------------------------------------------------- Pond on a Stick
// All seven heads are the same green pond; what it hit last is stuck in it. Each head's hinge is its middle, 1.2 Blocks across.
const HW = 208, HH = 208;
function stick(empty) {
  const c = new Thing(164, 56), o = d => T(d, 2, 0, 0, .74, 1);
  c.part(o('M4 21C40 17 90 23 130 20C160 18 186 20 206 22L206 34C186 37 160 35 130 37C90 40 40 35 4 37C0 33 0 25 4 21Z'), TIMBER, [[o('M0 29C60 31 130 28 216 29L216 50L0 50Z'), TIMBER[1]], [o('M20 22C60 20 100 25 150 22L150 25C100 28 60 23 20 25Z'), TIMBER[2]]]);
  c.line(o('M92 24C98 22 102 28 96 31M160 27L176 28'), 2.8).line(o('M22 19L27 38M34 20L39 37M46 20L51 38'), 5, STEM[0]);
  if (empty) c.part(o('M178 18C192 12 210 16 211 28C212 40 204 40 202 48C198 54 192 52 192 44C192 38 182 40 176 36Z'), JELLY, [[o('M170 30L216 30L216 56L170 56Z'), JELLY[1]]], 4.6);
  return c;
}
/** The pond that holds on to the stick. */
const collar = c => c.part('M8 86C26 78 44 82 60 88L60 122C44 128 26 130 8 122C2 112 2 96 8 86Z', JELLY, [['M0 106L64 106L64 136L0 136Z', JELLY[1]]], 5);
const heads = {
  pond: () => { const c = collar(new Thing(HW, HH));
    // A pond in the middle of a swing: it breaks like a wave, and drips.
    c.part('M34 108C26 66 54 28 104 16C146 6 184 16 200 44C184 38 166 42 158 54C154 64 162 72 174 80C196 96 200 124 184 144C178 152 172 154 170 164C169 174 160 176 157 166C155 158 148 158 143 164C137 172 138 186 134 196C130 204 120 203 118 194C116 184 118 172 108 166C98 162 92 168 90 176C87 184 78 183 77 174C76 162 66 160 54 148C42 138 36 124 34 108Z', JELLY, [['M30 118C60 150 120 150 150 116C160 104 160 92 150 82C170 84 190 80 206 90L206 208L30 208Z', JELLY[1]], ['M46 92C48 56 78 32 122 27C94 38 66 58 58 84C54 98 46 102 46 92Z', JELLY[2]]], 5.6);
    // Rings on the water, a leaf of a water lily and some duckweed.
    c.line('M62 104C64 74 88 52 122 44M80 132C74 104 92 76 126 66M106 140C92 122 100 98 124 90', 3.4, JELLY[2]);
    c.part('M122 116C130 98 160 96 176 108L152 116L178 122C166 138 130 136 122 116Z', STEM, [['M120 120C140 130 164 128 182 116L182 142L120 142Z', STEM[1]]], 4.4);
    for (const [x, y] of [[92, 152], [104, 156], [96, 163], [142, 146]]) c.part(ball(x, y, 4.6, 3.6), STEM, [], 2.6);
    return c; },
  heavy: () => { const c = collar(new Thing(HW, HH));
    c.part('M44 20L192 12L198 192L128 196L125 124L48 128Z', STONE, [['M150 6L210 6L210 210L40 210L46 160L156 154Z', STONE[1]], ['M52 27L140 22L140 30L60 35L62 76L54 76Z', STONE[2]]], 6);
    c.line('M46 74L120 71L122 16M120 71L195 68M126 124L196 121M160 69L161 122M86 72L87 126M127 160L197 157', 5);
    return c.part('M40 88C60 74 72 84 78 96C90 90 100 100 92 112C82 124 60 126 42 122Z', JELLY, [['M36 108C60 114 80 112 100 104L100 130L36 130Z', JELLY[1]]], 4.6).part('M160 196C158 178 172 176 180 184C190 178 200 184 198 194Z', JELLY, [], 4.4); },
  plank: () => { const c = collar(new Thing(304, HH));
    for (const [i, [y, l]] of [[10, 286], [72, 298], [134, 280]].entries()) c.part(`M42 ${y}L${l} ${y - (i ? 0 : 2)}L${l - 6} ${y + 22}L${l + 2} ${y + 36}L${l - 4} ${y + 58}L40 ${y + 60}Z`, TIMBER, [[`M30 ${y + 36}L304 ${y + 34}L304 ${y + 70}L30 ${y + 70}Z`, TIMBER[1]], [`M50 ${y + 6}L${l - 40} ${y + 5}L${l - 40} ${y + 10}L50 ${y + 11}Z`, TIMBER[2]]]).line(`M${110 + i * 30} ${y + 24}C${150 + i * 20} ${y + 18} ${190 + i * 10} ${y + 30} ${230 + i * 10} ${y + 24}`, 3);
    c.part('M212 4L232 3L234 200L214 201Z', TIMBER, [['M224 0L240 0L240 206L224 206Z', TIMBER[1]]], 5).nail(223, 36, 4.6).nail(224, 102, 4.6).nail(225, 168, 4.6);
    return c.part('M40 84C64 74 84 82 92 98C88 122 64 128 42 124Z', JELLY, [['M34 108C60 114 80 112 100 104L100 130L34 130Z', JELLY[1]]], 4.6); },
  springy: () => { const c = new Thing(HW, HH), coil = '#b9a56f';
    collar(c);
    // A mattress on end: four coils between two boards.
    for (const y of [60, 104, 148]) { let d = `M66 ${y - 12}`; for (let i = 0; i < 4; i++) d += `C${66 + i * 24 + 26} ${y - 22} ${66 + i * 24 + 26} ${y + 22} ${66 + i * 24 + 12} ${y + 12}C${66 + i * 24 - 2} ${y + 4} ${66 + i * 24 + 10} ${y - 16} ${66 + i * 24 + 24} ${y - 12}`; c.line(d, 11).line(d, 5.4, coil); }
    c.part('M50 38L70 37L72 171L52 172Z', JELLY, [['M62 0L80 0L80 208L62 208Z', JELLY[1]]], 5);
    c.part('M160 14C186 8 200 20 198 40C204 60 202 84 198 104C204 130 202 150 198 168C200 190 184 200 162 196C156 180 160 160 158 140C154 110 158 80 156 60C158 44 154 30 160 14Z', JELLY, [['M182 0L210 0L210 208L170 208C184 150 178 60 182 0Z', JELLY[1]], ['M166 24C164 44 166 60 166 80C172 60 172 40 176 22Z', JELLY[2]]], 5.4);
    return c.line('M166 66C172 70 186 70 196 66M164 122C172 126 186 126 197 122', 3.6); },
  round: () => { const c = new Thing(176, 176), m = 88, bark = []; for (let i = 0; i < 30; i++) { const a = i / 30 * Math.PI * 2, r = [80, 77, 74][i % 3]; bark.push(`${f(m + Math.cos(a) * r)} ${f(m + Math.sin(a) * r)}`); }
    // It rolls: so its light lies in rings and not on one side.
    c.part(`M${bark.join('L')}Z`, ['#6e6252'], [], 6); c.line(ball(m, m, 68), 6, '#463e36'); c.part(ball(m, m, 60), WOOD, [[ball(m, m, 60) + ball(m, m, 48), WOOD[0]], [ball(m, m, 46), WOOD[2]]], 4.6);
    c.line(ball(m + 1, m, 34) + ball(m + 2, m + 1, 21), 3.4, WOOD[1]); c.line(`M${m} 30L${m + 3} 62M134 118L108 100M40 116L66 102`, 4.4);
    return c.part(ball(m + 2, m + 1, 14), JELLY, [[ball(m + 6, m + 5, 9), JELLY[1]], [ball(m - 2, m - 4, 4), JELLY[2]]], 4.4); },
  sticky: () => { const c = collar(new Thing(HW, HH));
    const s = (a, b, l) => `C${a} ${l * .7} ${a + 4} ${l} ${(a + b) / 2} ${l}C${b - 4} ${l} ${b} ${l * .7}`;
    c.part(`M34 96C34 66 58 44 96 42C140 38 186 54 194 86C199 100 196 110 188 114${s(188, 170, 188)} 168 128C160 122 154 126 152 130${s(152, 130, 200)} 128 134C120 128 112 132 110 136${s(110, 92, 176)} 90 138C82 130 74 134 72 138${s(72, 54, 194)} 52 132C40 126 34 112 34 96Z`, SILT, [['M20 104C70 120 130 116 204 88L204 208L20 208Z', SILT[1]], ['M60 74C70 58 90 52 112 52C94 58 78 66 68 84Z', SILT[2]]], 5.6);
    // What stuck to it on the way: two leaves and a twig that stands out.
    c.cord('M150 34L186 6M168 20L170 8', 4.6, TIMBER[0]); c.part('M84 92C98 74 124 76 136 88C124 108 98 110 84 92Z', JELLY, [], 4.4).line('M88 92L130 89', 2.8); c.part('M128 52C136 40 152 42 158 50C150 62 136 62 128 52Z', JELLY, [], 4.4); return c; },
  shining: () => { const c = collar(new Thing(HW, HH));
    c.part('M40 104C36 78 60 60 100 58C140 56 168 74 174 102C178 128 168 160 144 176C116 190 76 184 56 158C44 142 42 126 40 104Z', JELLY, [['M30 128C80 156 150 140 204 90L204 208L30 208Z', JELLY[1]], [ball(108, 118, 54, 48), '#93a570'], [ball(108, 118, 41, 36), '#e3da9c'], [ball(108, 118, 22, 19), GLOW[2]]], 5.6);
    // Lampcaps grew through it.
    for (const [x, y, k, t] of [[112, 50, 1.9, -8], [172, 106, 1.4, 74], [66, 178, 1.3, 214]]) { const o = d => T(d, x, y, t, k); c.part(o('M-6 16L-5 -2L5 -2L6 16Z'), BONE, [], 4); c.part(o('M-22 0C-20 -18 -8 -26 0 -26C10 -26 20 -16 22 0C10 6 -10 6 -22 0Z'), GLOW, [[o('M4 -30L30 -30L30 10L4 10Z'), GLOW[1]], [o('M-12 -8C-10 -16 -4 -20 0 -20C-4 -14 -6 -10 -6 -4Z'), GLOW[2]]], 4.4); }
    return c; }
};

// ---------------------------------------------------------------- Returned Post
function bag() {
  const c = new Thing(136, 176);
  c.cord('M68 14C36 34 22 70 22 100M68 14C100 34 116 70 114 100', 6, LEATHER[2]);
  for (const [x, y, t] of [[44, 92, -16], [92, 90, 14], [68, 84, -2]]) { const o = d => T(d, x, y, t); c.part(o('M-28 -20L28 -20L28 26L-28 26Z'), PAPER, [[o('M10 -24L32 -24L32 30L10 30Z'), PAPER[1]]], 4.4).line(o('M-27 -19L0 4L27 -19'), 3); }
  c.part('M12 98L124 98L120 158C118 166 112 168 104 168L32 168C24 168 18 166 16 158Z', LEATHER, [['M88 92L130 92L126 172L82 172C92 150 92 120 88 92Z', LEATHER[1]]]);
  c.part('M10 96L126 96L122 120C106 136 88 140 68 140C48 140 30 136 14 120Z', LEATHER, [['M6 112C40 126 96 126 130 112L130 144L6 144Z', LEATHER[1]], ['M20 101L80 101L80 105L20 105Z', LEATHER[2]]]);
  return c.part('M58 124L78 124L78 150L58 150Z', BRASS, [['M68 120L82 120L82 154L68 154Z', BRASS[1]]], 4.4).line('M68 134L68 141', 4.4);
}
// Thrown flat like a card: its broad side, half turned, and its edge. Behind each lies its rim in the thrower's colour.
const cards = [
  ['M-38 -26L38 -26L38 26L-38 26Z', 'M-37 -25L0 6L37 -25M-37 25L-12 -2M37 25L12 -2', 'M-38 6L38 6L38 30L-38 30Z'],
  ['M-40 -12L36 -18L40 12L-36 18Z', 'M-39 -12L2 4L36 -17', 'M-40 6L42 0L42 24L-40 24Z'],
  ['M-40 -5L38 -7L40 5L-38 7Z', 'M-22 0L22 -1', 'M-42 1L42 0L42 12L-42 12Z']
];
const card = i => { const [d, l, s] = cards[i].map(p => T(p, 60, 48, -6)); return new Thing(112, 96).part(d, PAPER, [[s, PAPER[1]]], 4.4).line(l, 3); };
const cardEdge = i => { const d = T(cards[i][0], 60, 48, -6), tail = `M4 ${[34, 42, 46][i]}L22 ${[32, 40, 45][i]}M2 ${[62, 58, 53][i]}L22 ${[60, 56, 52][i]}`; return new Thing(112, 96).line(d, 20).line(tail, 9).line(tail, 4.4, WHITE).line(d, 13.5, WHITE); };
/** The thump of the stamp where one hits: a postmark, crooked. */
const stamp = () => { const c = new Thing(128, 112), ring = T(ball(0, 0, 38, 36), 48, 56), back = 'M36 70L54 70C68 70 68 48 54 48L34 48M42 39L33 48L42 57', waves = 'M88 40C98 34 106 46 122 38M90 56C100 50 108 62 124 54M88 72C98 66 106 78 122 70'; return c.line(ring, 13).line(waves, 11).line(ring, 6, PAPER[2]).line(waves, 4.6, PAPER[2]).line(back, 12).line(back, 5.4, PAPER[2]); };

/** Moved down until its lowest paint is on the floor, or so far above it. */
function grounded(q, up) { let low = q.h - 1; const has = y => { for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .5) return true; return false; }; while (!has(low)) low--; const by = q.h - 1 - up - low, row = q.w * 4, p = q.p.slice(); q.p.fill(0); for (let y = Math.max(0, by); y < q.h; y++) if (y - by < q.h) q.p.set(p.subarray((y - by) * row, (y - by + 1) * row), y * row); q.by = by; return q; }
const cell = draw => air => { const c = draw(); if (air) Object.assign(c, { pad: 8, w: c.w + 16, h: c.h + 16 }); return c.picture(); };
/** With 8 px of air all round. */
const airy = p => /^(nose|other-boot-[sl]|spit-ice|spit-splat)/.test(p.name) ? p : { ...p, w: p.w + 16, h: p.h + 16, hingeX: p.hingeX + 8, hingeY: p.hingeY + 8, air: true };
const piece = (name, w, h, hingeX, hingeY, draw, more = {}) => airy({ name, w, h, hingeX, hingeY, draw, ...more }), held = { held: true }, own = { ownLight: true }, edge = { ownLight: true, tint: true };
/** Where what it carries hangs from: Blocks from the hinge, up is positive. Filled as the cuts are drawn. */
export const mouths = {};
for (const [name, pose] of Object.entries(nose)) { nose[name] = animal(pose); }
/** hingeX, hingeY: from the cell's upper left. The animal's is on the floor under its middle; what flies has it in its middle. */
export const pieces = [
  ...Object.entries(nose).map(([name, c]) => piece(name, NW, NH, 104, name === 'nose-come' ? 88 : NH, () => { const q = name === 'nose-come' ? c.picture() : grounded(c.picture(), { 'nose-run-2': 14, 'nose-run-3': 10 }[name] ?? 0), [x, y] = c.mouth; mouths[name] = [(x - 104) / 160, ((name === 'nose-come' ? 88 : NH) - y - (q.by ?? 0)) / 160].map(v => Math.round(v * 1000) / 1000); return q; })),
  piece('nose-climb-1', NW, CLIMB, 100, 136, cell(() => climb(0))), piece('nose-climb-2', NW, CLIMB, 100, 136, cell(() => climb(1))),
  piece('nose-hide', 96, 80, 48, 80, cell(hidden)),
  piece('hand-boot', 168, 136, 70, 92, cell(bootHeld), held), piece('other-boot-kick', 236, 168, 8, 84, cell(bootKick)),
  piece('other-boot-small', 528, 420, 264, 420, () => fading(boot(528, 420, 5.17, { x: 5.5, tall: .78 }), 90)), piece('other-boot-large', 808, 700, 404, 700, () => fading(boot(808, 700, 7.92, { x: 8, street: true, tall: .88, ink: 7 }), 150)),
  piece('other-boot-shadow-end', 64, 56, 4, 42, cell(shadowEnd), edge), piece('other-boot-shadow-middle', 16, 56, 0, 42, cell(shadowMiddle), edge), piece('other-boot-shadow-notch', 24, 56, 12, 42, cell(shadowNotch), edge),
  piece('hand-camel-spit-1', 176, 176, 44, 150, cell(() => camel(false)), held), piece('hand-camel-spit-2', 176, 176, 44, 150, cell(() => camel(true)), held),
  piece('spit-1', 112, 80, 56, 40, cell(() => glob(false))), piece('spit-2', 112, 80, 56, 40, cell(() => glob(true))), piece('spit-splat', 80, 112, 80, 56, cell(splat)),
  piece('spit-stuck', 144, 112, 72, 20, cell(stuck)), piece('spit-eyes', 136, 120, 68, 58, cell(inEyes)), piece('spit-ray', 808, 136, 0, 68, cell(ray)),
  piece('spit-ice-end', 80, 48, 4, 48, cell(iceEnd)), piece('spit-ice-middle-1', 80, 48, 0, 48, cell(() => iceMiddle(false))), piece('spit-ice-middle-2', 80, 48, 0, 48, cell(() => iceMiddle(true))),
  piece('hand-long-sting', 136, 56, 32, 28, cell(haft), held), piece('sting-link', 96, 48, 8, 24, cell(link)), piece('sting-tip', 176, 80, 8, 36, cell(tip)), piece('sting-crack', 112, 112, 56, 56, cell(crack), own),
  piece('sting-mark', 88, 104, 44, 104, cell(() => mark(true)), own), piece('sting-mark-friend', 88, 104, 44, 104, cell(() => mark(false)), own),
  piece('hand-ten-drops', 168, 208, 26, 104, cell(() => sprig(true)), held), piece('hand-ten-drops-bare', 168, 208, 26, 104, cell(() => sprig(false)), held),
  piece('drop', 104, 88, 62, 44, cell(() => drop(false)), own), piece('drop-edge', 104, 88, 62, 44, cell(() => dropEdge(false)), edge), piece('drop-big', 152, 112, 96, 56, cell(() => drop(true)), own), piece('drop-big-edge', 152, 112, 96, 56, cell(() => dropEdge(true)), edge),
  piece('drop-splash', 112, 112, 56, 56, cell(splash), own), piece('drop-dry', 120, 88, 60, 44, cell(dry)),
  piece('hand-pond-stick', 164, 56, 29, 29, cell(() => stick(false)), held), piece('hand-pond-stick-empty', 164, 56, 29, 29, cell(() => stick(true)), held),
  ...Object.entries(heads).map(([name, draw]) => name === 'plank' ? piece('pond-plank', 304, HH, 24, 104, cell(draw)) : name === 'round' ? piece('pond-round', 176, 176, 88, 88, cell(draw)) : piece('pond-' + name, HW, HH, 24, 104, cell(draw))),
  piece('hand-returned-post', 136, 176, 68, 96, cell(bag), held), ...[0, 1, 2].flatMap(i => [piece('post-card-' + (i + 1), 112, 96, 60, 48, cell(() => card(i))), piece(`post-card-edge-${i + 1}`, 112, 96, 60, 48, cell(() => cardEdge(i)), edge)]),
  piece('post-stamp', 128, 112, 48, 56, cell(stamp), own)
];
