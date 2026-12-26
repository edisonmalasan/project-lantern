// Draws pictures/hud.png out of the finished files in the game's Resources/Hud: the display as the game lays it out, and all badges of the four players.
//   node docs/design-system/tools/hud-show.mjs
import { rmSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { readPng, toLinear, writePng } from './sheet.mjs';
import { Picture } from './painted.mjs';
import { write } from '../../sandbox/look/words.mjs';
import { FOUR, land } from './heads-grounds.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), HUD = join(home, '../../game/Assets/Lantern/Resources/Hud'), W = 1920, H = 1080, to = new Picture(W, H), words = [], LIGHT = '#efe8d8', NAME = { wick: 'Wick', reed: 'Reed', tallow: 'Tallow', glim: 'Glim' };
const pixel = (x, y, [r, g, b], a = 1) => { const i = (y * W + x) * 4; [r, g, b].forEach((v, k) => { to.p[i + k] = to.p[i + k] * (1 - a) + toLinear(v / 255) * a; }); to.p[i + 3] = 1; }, fill = (x, y, w, h, c, a) => { for (let j = Math.round(y); j < Math.round(y + h); j++) for (let i = Math.round(x); i < Math.round(x + w); i++) pixel(i, j, c, a); };
const files = {}, file = name => files[name] ??= Picture.open(join(HUD, name + '.png'));
/** A picture of the display, its upper left corner at x, y, w wide. */
function put(name, x, y, w) { const q = file(name), k = w / q.w; x = Math.round(x); y = Math.round(y); const s = q.smaller(0, 0, Math.round(w), Math.round(q.h * k), k); for (let j = 0; j < s.h; j++) for (let i = 0; i < s.w; i++) { const o = (j * s.w + i) * 4, a = s.p[o + 3], u = x + i, v = y + j; if (!a || u < 0 || v < 0 || u >= W || v >= H) continue; const t = (v * W + u) * 4; for (let c = 0; c < 3; c++) to.p[t + c] = to.p[t + c] * (1 - a) + s.p[o + c]; } }
const mid = (name, x, y, w) => put(name, x - w / 2, y - file(name).h / file(name).w * w / 2, w), PLATE = [11, 17, 27], BACKING = [8, 12, 20];
/** As PlayerDisplay.cs lays it out, with the darker plate the Lead Programmer chose (224 of 255). */
function display(who, x, y, k, health, light, own) {
  fill(x, y, 316 * k, 128 * k, BACKING, 224 / 255); put((health ? 'lamp-' : 'lamp-out-') + who, x + 8 * k, y + 8 * k, 84 * k); words.push([x + 104 * k, y + 5 * k, NAME[who] + (own ? ' (you)' : ''), own ? 20 : 19, LIGHT]);
  for (let i = 0; i < 5; i++) mid((i < health ? 'flame-' : 'flame-out-') + who, x + (118 + i * 38) * k, y + 66 * k, 28 * k); for (let i = 0; i < 9; i++) { const third = i % 3 === 2; mid((third ? 'bead-third' : 'bead') + (i < light ? '' : '-out'), x + (115 + i * 20 + Math.floor(i / 3) * 8) * k, y + 107 * k, (third ? 22 : 14) * k); }
}
const view = readPng(join(home, 'pictures/meadow-style-day.png')); for (let y = 0; y < 480; y++) for (let x = 0; x < W; x++) pixel(x, y, view.data.subarray((y * view.width + x) * 4, (y * view.width + x) * 4 + 3));
display('wick', 24, 24, 1, 4, 5, true); display('reed', 24, 164, 0.75, 3, 9); display('tallow', 24, 268, 0.75, 0, 2); display('glim', 24, 372, 0.75, 1, 3);
fill(600, 72, 720, 12, PLATE, 0.8); fill(600, 72, 446, 12, [239, 232, 216]); mid('boss-frame', 960, 78, 840); words.push([915, 28, 'The Bell', 24, '#26353f']);
fill(1500, 264, 392, 36, PLATE, 0.92); FOUR.forEach((who, i) => { fill(1500 + i * 100, 300, 92, 104, PLATE, 0.92); put('sign-' + who, 1514 + i * 100, 306, 64); mid('sign-' + who, 1546 + i * 100, 376, 30); }); words.push([1510, 272, 'Sign of each, twice as large and at 24 pixels', 14, LIGHT]);
const snow = land('snow', W / 2, 180), all = [...FOUR.map(w => 'lamp-' + w), ...FOUR.map(w => 'lamp-out-' + w)]; fill(0, 480, W / 2, 180, [30, 42, 48]); for (let y = 0; y < 180; y++) for (let x = 0; x < W / 2; x++) pixel(W / 2 + x, 480 + y, snow(x, y));
all.forEach((name, i) => { put(name, 40 + i * 114, 520, 84); put(name, W / 2 + 40 + i * 114, 520, 84); }); words.push([14, 486, 'As large as in the game, 84 x 112: alive and as Ghosts', 14, LIGHT], [W / 2 + 14, 486, 'On snow', 14, '#26353f']);
fill(0, 660, W, 420, [70, 100, 107]); all.forEach((name, i) => { put(name, 14 + i * 238, 720, 226); words.push([22 + i * 238, 684, NAME[FOUR[i % 4]] + (i < 4 ? '' : ', a Ghost'), 16, LIGHT]); });
const out = join(home, 'pictures/hud.png'), plain = out.replace('.png', '-plain.png'); writePng(plain, to.bytes()); write(plain, out, words); rmSync(plain); writePng(out, readPng(out)); console.log(out);
