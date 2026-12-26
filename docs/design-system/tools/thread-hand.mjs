// Which hand and which pose is best for a player's own thread? Measures how much of the thread runs over the mask for every direction of the hook, and draws the choices side by side.
//   MASKS=<folder with mask-art.js> node docs/design-system/tools/thread-hand.mjs        prints the numbers and writes pictures/thread-hand.png
// A study only: it changes nothing in the figures.
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { Picture, lay, move } from './painted.mjs';
import { drawn, real } from './drawn.mjs';
import { writePng } from './sheet.mjs';
import { write } from '../../sandbox/look/words.mjs';
const home = join(dirname(fileURLToPath(import.meta.url)), '..'), Mask = createRequire(import.meta.url)(resolve(process.env.MASKS ?? join(home, 'art'), 'mask-art.js'));
// Directions as in the drawings: 0 is down, 90 ahead, 180 up, 270 behind. The arm that points at the hook is a little bent, so that it never looks like a stick.
const swing = Mask.POSE.swing, aimed = to => ({ ...swing, arms: [[to - 10, to + 8], swing.arms[1]] }), CHOICES = [
  ['today: the free hand, held out ahead', () => swing, 0, false], ['the hand with the blade', () => swing, 1, false], ['the free arm points at the hook', aimed, 0, false], ['the same, and the thread runs behind the mask', aimed, 0, true]];
const W = 260, H = 330, FOOT = [130, 235], outline = new Map();
const face = (who, pose, key) => { if (!outline.has(key)) outline.set(key, drawn(Mask.player({ who, pose, only: 'mask' }), W * 2, H * 2, { x: FOOT[0] * 2, y: FOOT[1] * 2, scale: 2 })); return outline.get(key); };
/** How many units of the thread, 50 to a Block, lie over the mask. */
function over(who, [, poseOf, which], to) { const pose = poseOf(to), q = face(who, pose, who + (poseOf === aimed ? 'a' : 's')), [hx, hy] = Mask.handAt(who, pose, which), hook = [Math.sin(to * Math.PI / 180) * 250, -110 + Math.cos(to * Math.PI / 180) * 250], L = Math.hypot(hook[0] - hx, hook[1] - hy); let n = 0; for (let s = 0; s < L; s += .5) { const x = Math.round((hx + (hook[0] - hx) * s / L + FOOT[0]) * 2), y = Math.round((hy + (hook[1] - hy) * s / L + FOOT[1]) * 2); if (x >= 0 && y >= 0 && x < q.w && y < q.h && q.p[(y * q.w + x) * 4 + 3] > .5) n += .5; } return n; }
const at = Array.from({ length: 13 }, (_, i) => 90 + i * 15);
for (const who of ['wick', 'reed']) { console.log(who.padEnd(48), at.map(a => String(a).padStart(4)).join('')); for (const c of CHOICES) { const l = at.map(a => c[3] ? 0 : over(who, c, a)); console.log(c[0].padEnd(48), l.map(v => String(Math.round(v)).padStart(4)).join(''), '  worst', Math.max(...l), ' mean', (l.reduce((a, b) => a + b) / l.length).toFixed(1)); } }
// The picture: rows are the choices, columns the directions of the hook.
const COLS = [105, 135, 180, 225, 255], w = 256, h = 292, page = new Picture(COLS.length * w, CHOICES.length * h), sky = real('#46606a'); for (let i = 0; i < page.w * page.h; i++) page.p.set([...sky, 1], i * 4);
CHOICES.forEach((c, j) => COLS.forEach((to, i) => { const pose = c[1](to), [hx, hy] = Mask.handAt('reed', pose, c[2]), k = 1.15, X = w * .47, Y = 313, hook = [Math.sin(to * Math.PI / 180) * 400, -110 + Math.cos(to * Math.PI / 180) * 400], line = `<path d="M${hx} ${hy}L${hook[0]} ${hook[1]}" stroke="#8fe6ff" stroke-width="5" stroke-linecap="round" fill="none"/><path d="M${hx} ${hy}L${hook[0]} ${hook[1]}" stroke="#ffffff" stroke-width="2" fill="none"/>`, part = only => Mask.player({ who: 'reed', pose, only, glow: 0 }), art = c[3] ? part('flame') + part('body') + line + part('mask') : part('flame') + part('body') + part('mask') + line; lay(page, drawn(art, w, h, { x: X, y: Y, scale: k }), move(i * w, j * h)); }));
const raw = join(tmpdir(), 'thread-hand.png'), out = join(home, 'pictures/thread-hand.png'); writePng(raw, page.bytes()); write(raw, out, CHOICES.map((c, j) => [10, j * h + 262, c[0], 18, '#f3ead2'])); rmSync(raw); console.log(out);
