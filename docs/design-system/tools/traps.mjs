// The first two traps, drawn in the way of the pictures of step 1: Pin organ and Trip thread. Plain Node: no Unity, no browser.
//   node docs/design-system/tools/traps.mjs            art/first-world/traps.png and .json
//   node docs/design-system/tools/traps.mjs check      every part is whole, and what is no warning keeps its distance from the colours of dangers
//   node docs/design-system/tools/traps.mjs picture    pictures/traps.png: at true size, in time with their sounds, by day, in the dark and without colour
// Numbers: docs/sandbox/step-3-numbers.md, 3C. How the parts go together: docs/design-system/traps.md.
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { blend, clamp, curve, hash, light, mix } from '../../sandbox/look/brush.mjs';
import { PALE } from '../../sandbox/look/cave.mjs';
import { Canvas, sheet } from '../../sandbox/look/step-1/canvas.mjs';
import { BRASS, BRASS_DARK, BRASS_LIT } from '../../sandbox/look/step-1/ground.mjs';
import { CANVAS, CORE, DARK_WOOD, INK, IRON, LINEN, SLATE, WOOD, arc, bar, box, contour, grain, knob, oval, put, rough, seam, soft, times, turned } from '../../sandbox/look/step-1/things.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), to = join(base, 'art/first-world'), say = console.log, PER = 160, TONE = 0.7;
const RED = light('#f3443b'), RED_DARK = light('#6e1c1b'), HOT = light('#ffd9cf'), STEEL = light('#8c999e');

// ---------------------------------------------------------------- Pin organ. It faces right. 0,0 is the middle of its foot, its muzzles are at 0.5.
/** How high each pin flies, from the floor. The first pin leaves the highest pipe. All lie in the one Block that its pins hit. */
export const HOLES = [0.78, 0.65, 0.52, 0.39, 0.26], KEY = [-0.16, 0.47];
/** lid: how far the bellows are up, 0 to 1. pins: which of the five are in their pipes. out: how far their tips look out, in Blocks. kick: how far the pipes are pushed back. */
function organ(p, { lid = 0, pins = [0, 1, 2, 3, 4], out = 0, kick = 0 }) {
  const top = -0.9 - 0.34 * lid, L = -0.47, R = 0.2;
  // The bellows between box and lid: pleats of old cloth, wider when they are full.
  if (lid > 0.04) { const many = 4, high = (-0.86 - top) / many; for (let k = 0; k < many; k++) { const t = top + 0.02 + k * high, w = 0.025 + 0.03 * lid; put(p, [[L + 0.05, t], [R - 0.05, t], [R - 0.05 + w, t + high / 2], [R - 0.05, t + high], [L + 0.05, t + high], [L + 0.05 - w, t + high / 2]], times(k % 2 ? CANVAS : LINEN, k % 2 ? 1.25 : 0.62), { o: 0.01, rim: 0.35, deep: 0.55 }); } }
  // Pins first, so that they lie in their pipes.
  for (const k of pins) { const y = -HOLES[k], tip = 0.47 + out; if (out > 0) { p.lay(p.line([[0.3, y], [tip - 0.04, y]], 0.058), INK); p.lay(p.area([[0.3, y - 0.021], [tip - 0.08, y - 0.021], [tip, y], [tip - 0.08, y + 0.021], [0.3, y + 0.021]]), times(STEEL, 1.5)); p.lay(p.line([[0.3, y - 0.008], [tip - 0.05, y - 0.006]], 0.014), PALE); } }
  // Five pipes, one over the other. The upper ones begin further back, as in an organ that lies on its side.
  for (let k = 4; k >= 0; k--) { const y = -HOLES[k], from = -0.02 - 0.03 * k - kick, end = 0.47 - kick, there = pins.includes(k); put(p, [[from, y - 0.052], [end - 0.05, y - 0.052], [end - 0.05, y + 0.052], [from, y + 0.052]], times(BRASS, 0.8), { o: 0.012, rim: 0.75, deep: 0.6 }); put(p, soft(end - 0.06, y - 0.062, end + 0.015, y + 0.062, 0.01), times(BRASS, 1.05), { o: 0.01, rim: 0.8 }); p.lay(p.area(oval(end + 0.004, y, 0.014, 0.04, 14)), there && !out ? times(STEEL, 1.2) : INK); if (!there) p.lay(p.area(oval(end - 0.012, y, 0.03, 0.046, 14)), INK, 0.95); }
  // The box, with a round plate that the key sits in, and its foot.
  put(p, soft(L, -0.88, R, -0.1, 0.02), WOOD, { skin: grain(3, true), rim: 0.6 }); for (const x of [-0.3, 0.03]) seam(p, [[x, -0.86], [x, -0.12]], INK, 0.016, 0.7);
  for (const y of [-0.86, -0.17]) put(p, soft(L - 0.015, y, R + 0.015, y + 0.065, 0.008), BRASS_DARK, { o: 0.012, rim: 0.6 }); for (const x of [L + 0.03, R - 0.03]) for (const y of [-0.828, -0.138]) knob(p, x, y, 0.016, BRASS);
  put(p, oval(KEY[0], -KEY[1], 0.215, 0.215, 30), times(IRON, 0.8), { rim: 0.6, skin: rough(3) }); p.lay(p.area(oval(KEY[0], -KEY[1], 0.165, 0.165, 28)), times(IRON, 0.5)); for (let k = 0; k < 5; k++) { const a = -Math.PI / 2 + k * Math.PI * 2 / 5; p.lay(p.line([[KEY[0] + Math.cos(a) * 0.17, -KEY[1] + Math.sin(a) * 0.17], [KEY[0] + Math.cos(a) * 0.205, -KEY[1] + Math.sin(a) * 0.205]], 0.022), BRASS_LIT, 0.8); }
  put(p, soft(-0.5, -0.1, 0.44, 0, 0.02), DARK_WOOD, { skin: grain(5), rim: 0.55 }); put(p, [[0.24, -0.1], [0.27, -0.19], [0.36, -0.19], [0.4, -0.1]], BRASS_DARK, { o: 0.01 });
  // The lid, with a weight on it that presses the air into the pipes.
  put(p, soft(L - 0.02, top - 0.045, R + 0.02, top + 0.03, 0.015), DARK_WOOD, { skin: grain(6), rim: 0.7 }); put(p, soft(-0.24, top - 0.12, -0.04, top - 0.04, 0.025), IRON, { rim: 0.7, skin: rough(7) });
}
/** The tips alone, by their own light: in the dark they say which way the pins will fly. */
function tips(p, pins, out) { for (const k of pins) { const y = -HOLES[k], tip = 0.47 + out; p.lay(p.line([[0.485, y], [tip - 0.03, y]], 0.058), INK).lay(p.area([[0.485, y - 0.021], [Math.max(0.485, tip - 0.08), y - 0.021], [tip, y], [Math.max(0.485, tip - 0.08), y + 0.021], [0.485, y + 0.021]]), light('#f4e9e2')); } }
/** The key: a ring on either side, seen from in front. It is turned by the game round its middle. hot: as the sign of danger, with its dark edge and pale line. */
function key(p, hot) {
  const wing = s => curve([[0, -0.03], [s * 0.07, -0.05], [s * 0.13, -0.105], [s * 0.215, -0.085], [s * 0.24, 0], [s * 0.215, 0.085], [s * 0.13, 0.105], [s * 0.07, 0.05], [0, 0.03]], 5), hole = s => oval(s * 0.158, 0, 0.036, 0.044, 16);
  for (const s of [-1, 1]) { if (hot) { p.lay(p.line([...wing(s), wing(s)[0]], 0.05), INK); p.lay(p.area(wing(s), hole(s)), RED).lay(p.line([...wing(s), wing(s)[0]].map(([x, y]) => [x * 0.86 + s * 0.02, y * 0.78]), 0.016), HOT, 0.95); p.lay(p.line([...hole(s), hole(s)[0]], 0.014), INK); } else { put(p, wing(s), RED_DARK, { rim: 0.8, holes: [hole(s)] }); } }
  p.lay(p.dot(0, 0, 0.056), INK).lay(p.dot(0, 0, 0.038), hot ? HOT : times(RED_DARK, 0.7)); if (!hot) p.lay(p.line([[-0.2, -0.05], [-0.14, -0.078]], 0.018), light('#e8b9ae'), 0.9);
}
/** A pin on its way to the right. 0,0 is its tip, where the rules say that it is. */
function pin(p) {
  p.lay(p.line([[-1.15, 0], [-0.55, 0]], t => 0.055 * t), HOT, 0.35); // The air behind it.
  const body = [[-0.55, -0.026], [-0.14, -0.026], [0, 0], [-0.14, 0.026], [-0.55, 0.026]]; p.lay(p.line([...body, body[0]], 0.06), INK).lay(p.dot(-0.56, 0, 0.105), INK); p.lay(p.area(body), light('#f4e9e2')); p.lay(p.dot(-0.56, 0, 0.078), RED).lay(p.line(arc(-0.56, 0, 0.05, 0.05, 0.5, 0.8, 8), 0.02), HOT); p.lay(p.line([[-0.46, 0.012], [-0.14, 0.012]], 0.014), RED, 0.8);
}

// ---------------------------------------------------------------- Trip thread. Old twisted string: thin, dull, straight and without any light of its own. The players' thread is thick, blue-white, bent, and shines.
const HEMP = light('#8b8268');
/** A stake with an eye that stands on the floor under the end of the thread. 0,0 is the eye, the middle of its Spot; the floor is at 0.5. */
function stake(p) {
  put(p, [[-0.03, -0.02], [0.03, -0.02], [0.045, 0.44], [0.075, 0.5], [-0.075, 0.5], [-0.045, 0.44]], DARK_WOOD, { skin: grain(8, true), rim: 0.6 }); put(p, [[-0.13, 0.5], [-0.1, 0.45], [0.1, 0.45], [0.13, 0.5]], IRON, { rim: 0.6 }); eye(p);
}
/** A nail with an eye, for the upper end of an upright thread: it sits in whatever is behind it. */
function nail(p) { put(p, soft(-0.075, -0.1, 0.075, 0.1, 0.02), times(DARK_WOOD, 1.1), { skin: grain(9, true), rim: 0.6 }); for (const y of [-0.07, 0.07]) knob(p, 0, y, 0.014, IRON); eye(p); }
/** The eye, and the red wax the thread is fixed with: the small thing that warns by day. */
function eye(p) { p.lay(p.dot(0, 0, 0.064), INK).lay(p.dot(0, 0, 0.05), BRASS).lay(p.dot(-0.008, -0.01, 0.036), times(BRASS_LIT, 0.8)).lay(p.dot(0, 0, 0.026), RED_DARK).lay(p.dot(-0.008, -0.009, 0.009), light('#e8b9ae')); }
/** String along points: a dark edge, a dull body, and the twist as short slanted strokes. */
function string(p, points, w = 0.03) {
  p.lay(p.line(points, w + 0.018), INK, 0.8).lay(p.line(points, w), times(HEMP, 0.95)); let far = 0; for (let i = 0; i + 1 < points.length; i++) { const [a, b] = [points[i], points[i + 1]], d = Math.hypot(b[0] - a[0], b[1] - a[1]), u = [(b[0] - a[0]) / d, (b[1] - a[1]) / d]; for (; far < d; far += 0.0625) { const c = [a[0] + u[0] * far, a[1] + u[1] * far], k = w * 0.42; p.lay(p.line([[c[0] - u[0] * k + u[1] * k, c[1] - u[1] * k - u[0] * k], [c[0] + u[0] * k - u[1] * k, c[1] + u[1] * k + u[0] * k]], 0.014), times(HEMP, 0.38), 0.85); } far -= d; }
}
/** One Block of it, from edge to edge. 0,0 is its left end. For an upright thread the game turns it a quarter. */
function line(p, n) { string(p, [[-0.03125, 0], [1.03125, 0]]); if (n) { p.lay(p.dot(0.5, 0, 0.04), INK).lay(p.dot(0.5, 0, 0.028), times(HEMP, 1.05)); p.lay(p.line([[0.51, 0.01], [0.535, 0.075]], 0.02), times(HEMP, 0.8)); } }
/** What hangs from an eye while the thread is untied. */
function loose(p) { const c = curve([[0, 0], [0.035, 0.12], [-0.02, 0.24], [0.02, 0.34], [0.09, 0.37], [0.12, 0.31], [0.07, 0.28], [0.03, 0.34]], 6); string(p, c, 0.028); for (const [x, y] of [[0.0, 0.385], [0.055, 0.4]]) p.lay(p.line([[0.03, 0.34], [x, y]], 0.013), times(HEMP, 0.8)); }
/** A flash that runs along the thread. Long and thin: the star on ore has four points, this one has two. */
function glint(p) { p.lay(p.halo(0, 0, 0.12), HOT, 0.4); p.lay(p.line([[-0.34, 0], [0, 0], [0.34, 0]], t => 0.05 * Math.sin(Math.PI * clamp(t, 0.001, 0.999)) ** 1.6), light('#fff0e6')); p.lay(p.dot(0, 0, 0.034), light('#ffffff')); }

// ---------------------------------------------------------------- The sheet
const ORGAN = { w: 1.375, h: 1.5, x: 0.6, y: 1.44 }, TIPS = { w: 0.3, h: 0.7, x: -0.425, y: 0.875 }, at = (w, h, x, y) => ({ w, h, x, y });
const LIST = [
  ['pin-organ-ready', ORGAN, p => organ(p, {})],
  // One for each click of the key, 0.12 s apart. The lid goes up and the tips come out.
  ...[1, 2, 3, 4, 5].map(k => [`pin-organ-warning-${k}`, ORGAN, p => organ(p, { lid: [0.3, 0.55, 0.75, 0.9, 1][k - 1], out: 0.035 * k })]),
  ...[1, 2, 3, 4, 5].map(k => [`pin-organ-warning-${k}-light`, TIPS, p => tips(p, [0, 1, 2, 3, 4], 0.035 * k), true]),
  // One for each pin that has left.
  ...[1, 2, 3, 4, 5].map(k => [`pin-organ-fires-${k}`, ORGAN, p => organ(p, { lid: 1 - k * 0.18, out: 0.175, pins: [0, 1, 2, 3, 4].slice(k), kick: k < 5 ? 0.03 : 0 })]),
  ...[1, 2, 3, 4].map(k => [`pin-organ-fires-${k}-light`, TIPS, p => tips(p, [0, 1, 2, 3, 4].slice(k), 0.175), true]),
  // 0 to 4 pins are back in their pipes. The first to leave is the first to come back.
  ...[0, 1, 2, 3, 4].map(k => [`pin-organ-rests-${k}`, ORGAN, p => organ(p, { pins: [0, 1, 2, 3, 4].slice(0, k) })]),
  ['pin-organ-key', at(0.6, 0.6, 0.3, 0.3), p => key(p, false)], ['pin-organ-key-turns', at(0.6, 0.6, 0.3, 0.3), p => key(p, true), true], ['pin', at(1.25, 0.25, 1.2, 0.125), pin, true],
  ['trip-thread-stake', at(0.4, 0.7, 0.2, 0.15), stake], ['trip-thread-nail', at(0.3, 0.3, 0.15, 0.15), nail], ...[0, 1].map(n => [`trip-thread-line-${n + 1}`, at(1, 0.2, 0, 0.1), p => line(p, n), false, true]), ['trip-thread-loose', at(0.35, 0.5, 0.125, 0.05), loose], ['trap-glint', at(0.75, 0.25, 0.375, 0.125), glint, true]
];
function make() {
  const all = LIST.map(([name, q, draw, own, open]) => { const c = new Canvas(Math.round(q.w * PER / 4) * 4, Math.round(q.h * PER / 4) * 4, PER, q); draw(c); if (!own) { c.rgb.forEach((v, i, a) => { a[i] = v * TONE; }); if (!open) contour(c); } return { name, canvas: c, lift: own ? 1 : 2, hinge: [q.x * PER, q.y * PER].map(Math.round) }; });
  const l = sheet(join(to, 'traps'), 'traps', PER, all, { wide: 1100 }); writeFileSync(join(to, 'traps.json'), JSON.stringify(l) + '\n'); say(`traps.png ${l.width} x ${l.height}, ${l.parts.length} parts`);
}

/** Every part is whole; what is no warning is far from the colours of dangers, as it is seen: at half of what is in the file, by full daylight. */
async function check() {
  const { Picture } = await import('./painted.mjs'), { colours } = await import('./hill-ram.mjs'), l = JSON.parse(readFileSync(join(to, 'traps.json'), 'utf8')), s = Picture.open(join(to, 'traps.png')); let bad = l.width % 4 || l.height % 4 ? 1 : 0;
  for (const q of l.parts) {
    const c = new Picture(q.width, q.height); let edge = 0; for (let y = 0; y < q.height; y++) { c.p.set(s.p.subarray(((q.y + y) * s.w + q.x) * 4, ((q.y + y) * s.w + q.x + q.width) * 4), y * q.width * 4); for (let x = 0; x < q.width; x++) if ((!x || !y || x === q.width - 1 || y === q.height - 1) && c.p[(y * q.width + x) * 4 + 3] > 0.02) edge++; }
    const own = LIST.find(v => v[0] === q.name)[3], line = q.name.includes('-line-'), n = colours(c), wrong = edge && !line || !own && n.least < 8; if (wrong) bad++; say(wrong ? 'BAD' : 'ok ', q.name.padEnd(22), `${q.width} x ${q.height}`.padEnd(10), own ? 'shines by itself' : `nearest to a danger ${n.least.toFixed(1)} (${n.of})`, edge ? `${edge} pixels at the rim${line ? ', as it must' : ''}` : '');
  }
  if (bad) process.exitCode = 1; say(bad ? bad + ' wrong' : 'all ok');
  const { checkStep3 } = await import('./traps-step3.mjs');
  checkStep3();
}
/** How the organ looks t seconds after somebody set it off: which picture, how far the key has turned, whether it is hot, which pins are in the air and how far from the muzzle. */
export function moment(t) {
  const clicks = Math.min(4, Math.floor(t / 0.12 + 1e-6)), turned = t < 0 ? 0 : t < 0.6 ? 72 * (clicks + Math.min(1, (t - clicks * 0.12) / 0.05)) : 360, pins = HOLES.map((up, i) => ({ up, far: (t - 0.6 - i * 0.1) * 16 })).filter(q => q.far >= 0 && q.far <= 12);
  if (t < 0 || t >= 3.75 - 0.09) return { name: 'pin-organ-ready', turned: 0, hot: false, pins: [] }; if (t < 0.6) return { name: `pin-organ-warning-${clicks + 1}`, light: true, turned, hot: true, pins };
  const left = Math.min(5, 1 + Math.floor((t - 0.6) / 0.1 + 1e-6)), back = Math.floor((t - 1.75 - 0.15) / 0.34 + 1); if (t < 1.2) return { name: `pin-organ-fires-${left}`, light: left < 5, turned, hot: t < 1.05, pins }; return { name: `pin-organ-rests-${Math.max(0, Math.min(4, back))}`, turned: 0, hot: false, pins };
}
/** Puts both traps into a Scene of step 1, as the game will: by moment() and the places in traps.md. */
export function onScene(s) {
  const put = (name, x, y, o) => s.piece('../../../design-system/art/first-world/traps', name, x, y, o); return {
    machine(x, foot, t) { const m = moment(t); put(m.name, x, foot); if (m.light) put(m.name + '-light', x, foot, { own: true }); put('pin-organ-key' + (m.hot ? '-turns' : ''), x + KEY[0], foot - KEY[1], { own: m.hot, turn: m.turned }); },
    flying(x, foot, m, most = 99) { for (const q of m.pins) if (q.far < most) put('pin', x + 0.5 + q.far, foot - q.up, { own: true }); },
    upright(x, foot, long) { put('trip-thread-stake', x, foot - 0.5); for (let k = 0; k < long; k++) put(`trip-thread-line-${k % 2 + 1}`, x, foot - 0.5 - k, { turn: -90 }); put('trip-thread-nail', x, foot - 0.5 - long); }
  };
}
async function picture() {
  const { Scene, lamp } = await import('../../sandbox/look/step-1/scene.mjs'), { writePng, screen } = await import('../../sandbox/look/step-1/canvas.mjs'), { write } = await import('../../sandbox/look/words.mjs'), { drawn } = await import('./drawn.mjs'), { Picture } = await import('./painted.mjs'), { createRequire } = await import('node:module'), load = createRequire(import.meta.url), Mask = load(join(base, 'art/mask-art.js')), Bell = load(join(base, 'art/bell-art.js'));
  const B = 80, T = '../../../design-system/art/first-world/traps', n = 25, solid = '#'.repeat(n), air = '.'.repeat(n), rows = [solid, air, air, solid, air, air, solid, air, air, solid, air, air, air, air, solid];
  const s = new Scene(rows, { lamps: [...[1, 5, 9, 13, 17, 21, 24].map(x => lamp(x + 0.5, 1.2, 5)), ...[2, 8, 14, 20].map(x => lamp(x + 0.5, 11, 7))] }), put = (name, x, y, o) => s.piece(T, name, x, y, o), words = [];
  const { machine, flying, upright } = onScene(s);
  const layer = (svg, x, y) => { const w = 12 * B, h = 4 * B, q = drawn(svg, w, h, { x: 0, y: 0, scale: B / 100 }); for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const a = q.p[(j * w + i) * 4 + 3], X = i + Math.round(x * B), Y = j + Math.round(y * B); if (a > 0.003 && X < s.wide && Y < s.high) s.put(Y * s.wide + X, [0, 1, 2].map(k => q.p[(j * w + i) * 4 + k] / a), a); } };
  const TIMES = [[-1, 'at rest'], [0.01, '0.00 first click'], [0.14, '0.12'], [0.26, '0.24'], [0.4, '0.36'], [0.52, '0.48 last click'], [0.62, '0.60 first pin'], [0.82, '0.80'], [1.01, '1.00 last pin'], [2.7, 'three are back']];
  for (const [y, light] of [[3, 1], [6, 0]]) TIMES.forEach(([t, say], k) => { const x = 1.2 + k * 2.45; flying(x, y, moment(t), 1.2); machine(x, y, t); if (light) words.push([x * 77, 238, say, 14, '#f3ead2', true]); });
  // How it lies in the World: an upright thread between two Platforms' height and floor, set off 0.95 s ago, then a level one, one that was just touched, and a player's own thread.
  const foot = 14;
  upright(8.5, foot, 2); put('trap-glint', 8.5, foot - 1.6, { own: true, turn: -90 }); flying(1.3, foot, moment(1.02)); machine(1.3, foot, 1.02);
  for (const x of [11.5, 15.5]) put('trip-thread-stake', x, foot - 0.5); for (let k = 0; k < 4; k++) put(`trip-thread-line-${k % 2 + 1}`, 11.5 + k, foot - 0.5); put('trap-glint', 12.6, foot - 0.5, { own: true });
  for (const x of [16.6, 19.4]) { put('trip-thread-stake', x, foot - 0.5); put('trip-thread-loose', x, foot - 0.5); }
  const who = 'wick', pose = Mask.POSE.stand ?? Object.values(Mask.POSE)[0], man = (x, w) => Mask.spirit({ who: w, pose, x, y: 400, scale: 0.8, time: 0.3 }); layer(man(130, who), 9, 10); const S = { who: 'reed', pose, x: 270, y: 400, scale: 0.8, time: 0.3 }, [hx, hy] = Mask.handIn(S); layer(Mask.spirit(S) + Bell.thread(hx, hy, 480, 60, { time: 0.4 }), 19.7, 10);
  s.piece('../../../../game/Assets/Lantern/Resources/Drawn/signs', 'hook', 24.5, 10.6, { own: true });
  // The third row is the first one without colour.
  for (let y = 0; y < 3 * B; y++) for (let x = 0; x < s.wide; x++) { const a = (y * s.wide + x) * 3, b = ((y + 6 * B) * s.wide + x) * 3, v = 0.2126 * s.rgb[a] + 0.7152 * s.rgb[a + 1] + 0.0722 * s.rgb[a + 2]; if (y >= B) s.rgb.fill(v, b, b + 3); }
  const full = screen(s.rgb, s.wide, s.high), raw = join(process.env.TEMP ?? '/tmp', 'traps.png'); writePng(raw, full, 1); const q = Picture.open(raw).smaller(0, 0, 1924, 1155, 77 / B); (await import('./sheet.mjs')).writePng(raw, q.bytes());
  words.push([16, 26, 'Pin organ, seconds after somebody set it off, by lamplight', 17, '#f3ead2'], [16, 257, 'The same in the dark: key and tips shine by themselves', 17, '#f3ead2'], [16, 488, 'The same without colour', 17, '#f3ead2'], [16, 719, 'In the World: the last pin has just left. All five are in the air, 1.6 Blocks apart', 17, '#f3ead2'], [8.5 * 77, 1092, 'Trip thread, upright, with its glint', 14, '#f3ead2', true], [13.5 * 77, 1092, 'level', 14, '#f3ead2', true], [18 * 77, 1092, 'just touched', 14, '#f3ead2', true], [23 * 77, 1092, "a player's thread", 14, '#f3ead2', true], [16, 1122, 'True size, 77 pixels for a Block. By a script, with the light rules of the game. Made outside Unity.', 15, '#c8d4d6']);
  const out = join(base, 'pictures/traps.png'); write(raw, out, words); say(out);
}
const main = process.argv[1] && fileURLToPath(import.meta.url).toLowerCase() === resolve(process.argv[1]).toLowerCase(), what = process.argv[2]; if (!main); else if (!what) make(); else if (what === 'check') await check(); else if (what === 'picture') await picture(); else say('nothing, check or picture');
