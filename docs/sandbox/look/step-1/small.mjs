// Group (g): the small signs. Writes the sheet small.
//   node docs/sandbox/look/step-1/small.mjs
// They shine by themselves and are read by their shape alone: white on ink, thick lines, nothing that a danger uses (no diamond, no clock hand, no closed rim with minute marks).
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { curve, light } from '../brush.mjs';
import { say, token } from '../cave.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { here, signs } from './list.mjs';
import { TAU, arc, oval } from './things.mjs';

const WHITE = light('#f4f7f8'), DARK = light('#0b111b'), closed = l => [...l, l[0]];
const disc = (p, x, y, r) => p.lay(p.dot(x, y, r), DARK, 0.88);

// ---------------------------------------------------------------- Lasting effects
function burning(p) {
  disc(p, 0, 0, 0.235); const out = [...curve([[0, 0.145], [-0.09, 0.115], [-0.12, 0.03], [-0.085, -0.055], [-0.085, -0.135]], 6), ...curve([[-0.085, -0.135], [-0.035, -0.075], [-0.012, -0.02]], 5).slice(1), ...curve([[-0.012, -0.02], [0.03, -0.075], [0.035, -0.17]], 5).slice(1), ...curve([[0.035, -0.17], [0.1, -0.075], [0.122, 0.03], [0.09, 0.115], [0, 0.145]], 6).slice(1)];
  p.lay(p.area(out), WHITE); p.lay(p.area(curve([[0.0, 0.12], [-0.045, 0.085], [-0.03, 0.035], [0.012, -0.005], [0.045, 0.045], [0.04, 0.095]], 5, true)), DARK);
}
function open(p) { // The frame of a door, and its leaf standing open to the right. The light is where it was.
  disc(p, 0, 0, 0.235); p.lay(p.line([[-0.105, 0.125], [-0.105, -0.135], [0.03, -0.135], [0.03, 0.125]], 0.034), WHITE); p.lay(p.area([[0.06, -0.15], [0.15, -0.1], [0.15, 0.175], [0.06, 0.125]]), WHITE); p.lay(p.dot(0.088, 0.015, 0.018), DARK);
}

// ---------------------------------------------------------------- The thread's knot
function knot(p) { // Two turns drawn tight round what it holds, and a bright knot on them. The thread's own colour: who can use it finds it by that.
  const T = light(token.thread), CORE = light('#e9fcff'), run = (l, w) => { p.lay(p.line(l, w + 0.03), DARK, 0.75).lay(p.line(l, w), T).lay(p.line(l, w * 0.42), CORE); };
  p.lay(p.halo(0, 0, 0.24), T, 0.3);
  for (const x of [0.085, 0]) run(curve([[x + 0.045, -0.19], [x - 0.02, -0.105], [x - 0.045, 0], [x - 0.02, 0.105], [x + 0.045, 0.19]], 7), 0.034);
  run([[-0.25, 0], [-0.045, 0]], 0.034); run(curve([[-0.045, 0], [-0.085, 0.055], [-0.09, 0.115]], 6), 0.024);
  p.lay(p.dot(-0.045, 0, 0.066), DARK, 0.8).lay(p.dot(-0.045, 0, 0.053), T).lay(p.dot(-0.05, -0.008, 0.032), CORE);
}

// ---------------------------------------------------------------- Pings
const PIN = () => { const a = 0.33; return [[0, -0.05], ...arc(0, -0.45, 0.285, 0.285, 0.25 + a / TAU, 1.25 - a / TAU, 48)]; };
function ping(p, k) { // A pin whose tip stands on the thing meant, with the word in it as a picture.
  const pin = PIN(), y = -0.45; p.lay(p.line(closed(pin), 0.07), DARK, 0.8).lay(p.area(pin), DARK, 0.88).lay(p.line(closed(pin), 0.034), WHITE); const w = (l, t = 0.04) => p.lay(p.line(l, t), WHITE);
  if (k === 0) p.lay(p.dot(0, y, 0.07), WHITE); // Here.
  if (k === 1) { p.lay(p.dot(0, y, 0.042), WHITE); for (const s of [-1, 1]) { w([[s * 0.205, y], [s * 0.1, y]]); w([[s * 0.145, y - 0.062], [s * 0.083, y], [s * 0.145, y + 0.062]]); } } // Come: from both sides to one spot.
  if (k === 2) for (const s of [-1, 1]) w([[s * 0.062, y - 0.1], [s * 0.062, y + 0.1]], 0.066); // Wait: two bars, as on every player of music.
  if (k === 3) { p.lay(p.area([[-0.04, y - 0.155], [0.04, y - 0.155], [0.022, y + 0.045], [-0.022, y + 0.045]]), WHITE); p.lay(p.dot(0, y + 0.115, 0.036), WHITE); } // Help.
  if (k === 4) { const lid = s => curve([[-0.175, y], [-0.08, y - s * 0.095], [0.08, y - s * 0.095], [0.175, y]], 7); w(lid(1), 0.034); w(lid(-1), 0.034); p.lay(p.dot(0, y, 0.054), WHITE); } // Look: an eye.
}

// ---------------------------------------------------------------- Arrow to a friend
function arrow(p) { // An open ring for the friend's lamp, with a point. Not the small arrow head that stands over yourself.
  const r = 0.2, a = 0.6, loop = [[0.305, 0], ...arc(0, 0, r, r, a / TAU, 1 - a / TAU, 44)]; p.lay(p.line(closed(loop), 0.075), DARK, 0.8).lay(p.area(loop), DARK, 0.7); p.lay(p.area([[0.305, 0], ...arc(0, 0, r + 0.0, r, a / TAU, -a / TAU, 10)]), WHITE); p.lay(p.line(closed(loop), 0.034), WHITE);
}

// ---------------------------------------------------------------- Marks of the Rarities, as their frames but with fewer and deeper parts: here they are 23 pixels wide on the screen
const ring = (r, from = 0, to = 1, many = 40) => arc(0, 0, r, r, from - 0.25, to - 0.25, many);
function mark(p, k) {
  const RIM = ['#6fb3a0', '#b08d5e', '#c9d6da', '#4a6fd6', '#f4f7f8'].map(light)[k], under = l => p.lay(p.line(closed(l), 0.045), DARK, 0.85);
  if (k < 2) { const many = k + 2, gap = 0.075; p.lay(p.dot(0, 0, 0.135), DARK, 0.85); for (let n = 0; n < many; n++) p.lay(p.line(ring(0.098, n / many + gap, (n + 1) / many - gap, 20), 0.042), RIM); p.lay(p.dot(0, 0, 0.03), RIM); }
  if (k === 2) { const l = Array.from({ length: 6 }, (_, n) => [[0.082, -0.3], [0.128, -0.2], [0.128, 0.2], [0.082, 0.3]].map(([r, t]) => { const a = (n + t) / 6 * TAU - Math.PI / 2; return [Math.cos(a) * r, Math.sin(a) * r]; })).flat(); under(l); p.lay(p.area(l), RIM).lay(p.dot(0, 0, 0.045), DARK); }
  if (k === 3) { const s = (long, short) => Array.from({ length: 24 }, (_, n) => { const a = n / 24 * TAU - Math.PI / 2, r = n % 2 ? short : long; return [Math.cos(a) * r, Math.sin(a) * r]; }); p.lay(p.area(s(0.146, 0.092)), light('#c9d6da')).lay(p.area(s(0.116, 0.08)), RIM).lay(p.dot(0, 0, 0.052), light('#101c40')).lay(p.dot(0, 0, 0.022), WHITE); }
  if (k === 4) { p.lay(p.halo(0, 0.02, 0.13), WHITE, 0.35).lay(p.dot(0, 0.022, 0.1), [0, 0, 0]).lay(p.line(closed(oval(0, 0.022, 0.092, 0.092, 30)), 0.028), RIM); p.lay(p.line([[0, -0.128], [0, -0.09]], 0.034), RIM); }
}

const draw = { 'sign-burning': burning, 'sign-open': open, 'thread-on-mob': knot, ping, 'friend-arrow': arrow, 'rarity-mark': mark };
const all = signs.flatMap(q => Array.from({ length: q.frames }, (_, k) => {
  const at = q.at === 'foot' ? [q.w / 2, q.h] : [q.w / 2, q.h / 2], canvas = new Canvas(Math.round(q.w * q.per / 4) * 4, Math.round(q.h * q.per / 4) * 4, q.per, { x: at[0], y: at[1] }); draw[q.name](canvas, k);
  return { name: q.frames > 1 ? `${q.name}-${k + 1}` : q.name, canvas, lift: 1, hinge: at.map(v => v * q.per) };
}));
writeFileSync(join(here, 'small.json'), JSON.stringify(sheet(join(here, 'small'), 'small', 160, all, { wide: 512 })) + '\n'); say(`${all.length} pictures`);
