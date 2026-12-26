// The contact sheets of step 1.
//   node docs/sandbox/look/step-1/show.mjs ground    all of group (a), put together
//   node docs/sandbox/look/step-1/show.mjs stands    group (b), first half, lit and unlit
//   node docs/sandbox/look/step-1/show.mjs street    group (b), second half
//   node docs/sandbox/look/step-1/show.mjs three     the chest, the workbench and the lamp, large
//   node docs/sandbox/look/step-1/show.mjs icons     group (c)
//   node docs/sandbox/look/step-1/show.mjs mobs-52   the Mobs of #52 in every pose
//   node docs/sandbox/look/step-1/show.mjs mobs      group (d), in every pose, and how their dangers look to colour-blind eyes
//   node docs/sandbox/look/step-1/show.mjs hand      group (f), held, in a blow and in use
//   node docs/sandbox/look/step-1/show.mjs small     group (g), where they are used and without colour
//   node docs/sandbox/look/step-1/show.mjs timber    natural timber, beside silt, stone and what is built from it
//   node docs/sandbox/look/step-1/show.mjs view-day  the view behind the World on one whole screen; view-dim: the same in the Dim; view-clock: high up; view-cave: through a hole
//   node docs/sandbox/look/step-1/show.mjs walls     the four back walls that players build: by day, in the dark and without colour
//   node docs/sandbox/look/step-1/show.mjs again     what was returned and is shown again
//   node docs/sandbox/look/step-1/show.mjs sight     what must be found quickly, for colour-blind eyes
//   node docs/sandbox/look/step-1/show.mjs edges     tops, slopes, steps and holes of each kind
import { join } from 'node:path';
import { readFileSync, rmSync, statSync } from 'node:fs';
import { readPng, toLinear } from '../../../design-system/tools/sheet.mjs';
import { say, token } from '../cave.mjs';
import { light, place } from '../brush.mjs';
import { write } from '../words.mjs';
import { screen, writePng } from './canvas.mjs';
import { behind, deep } from './view.mjs';
import { GROUND as B, here, icons } from './list.mjs';
import { Scene, lamp, spirit } from './scene.mjs';

const W = 1920, H = 1080, page = new Float32Array(W * H * 3);
/** Puts a scene on the page, with its upper left corner at x, y. */
const onto = (s, x, y) => { for (let j = 0; j < s.high && y + j < H; j++) for (let i = 0; i < s.wide && x + i < W; i++) for (let k = 0; k < 3; k++) page[((y + j) * W + x + i) * 3 + k] = s.rgb[(j * s.wide + i) * 3 + k]; };
function finish(name, words) {
  const picture = screen(page, W, H), plain = join(here, name + '-plain.png'), file = join(here, name + '.png'); writePng(plain, picture, 1); measure(picture.data);
  write(plain, file, words); rmSync(plain); writePng(file, readPng(file), 7); say(`${name}.png, ${(statSync(file).size / 1048576).toFixed(2)} MB`);
}
/** The same distance as in check-colours.mjs: under 8 is the same colour to the eye. */
export function measure(data) {
  const lab = ([r, g, b]) => { const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
  const table = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255)), dangers = ['slam', 'sweep', 'toll', 'snare'].map(d => ({ d, m: lab(light(token['danger-' + d])), least: 1e9 })); let same = 0;
  for (let i = 0; i < data.length; i += 4) { const q = lab([table[data[i]], table[data[i + 1]], table[data[i + 2]]]); let bad = false; for (const g of dangers) { const f = 100 * Math.hypot(q[0] - g.m[0], q[1] - g.m[1], q[2] - g.m[2]); if (f < g.least) { g.least = f; g.at = [i / 4 % W, Math.floor(i / 4 / W)]; } if (f < 8) bad = true; } if (bad) same++; }
  console.log(`Pixels in the colour of a danger: ${same}. Closest: ` + dangers.map(g => `${g.d} ${g.least.toFixed(1)} at ${g.at}`).join(', '));
}

/** How colours reach other eyes. */
const EYES = { grey: [[0.2126, 0.7152, 0.0722], [0.2126, 0.7152, 0.0722], [0.2126, 0.7152, 0.0722]], protan: [[0.152286, 1.052583, -0.204868], [0.114503, 0.786281, 0.099216], [-0.003882, -0.048116, 1.051998]], deutan: [[0.367322, 0.860646, -0.227968], [0.280085, 0.672501, 0.047413], [-0.01182, 0.04294, 0.968881]], tritan: [[1.255528, -0.076749, -0.178779], [-0.078411, 0.930809, 0.147602], [0.004733, 0.691367, 0.3039]] };

/** Lays an icon on a round slot of the bag. */
const iconOn = (picture, slot) => (part, x, y, size, grey) => { const r = size * 0.62; for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) if (Math.hypot(i, j) <= r) for (let k = 0; k < 3; k++) page[(Math.round(y + j) * W + Math.round(x + i)) * 3 + k] = slot[k]; place(picture, part, { x, y, scale: size / 72 }, (i, c, a) => { if (grey) { const v = 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]; c = [v, v, v]; } for (let k = 0; k < 3; k++) page[i * 3 + k] += (c[k] - page[i * 3 + k]) * a; }, { B: 1, W, H }); };

/** Puts a Mob together from its parts. */
const mobs = () => { const poses = JSON.parse(readFileSync(join(here, 'poses.json'), 'utf8')); return (s, who, pose, x, y) => { for (const p of poses[who][pose]) s.piece('mobs', p.name, x + p.x, y + p.y, { turn: p.turn, sx: p.sx, brown: true, own: /lamp|danger|rivet|eye|ball|light/.test(p.name) }); }; };

/** A Lantern Spirit with something in its hand. What is held is shown as its file is, wherever it is: whoever holds it shines on it. */
const armed = () => {
  const holds = JSON.parse(readFileSync(join(here, 'holds.json'), 'utf8')), RAD = Math.PI / 180;
  return (s, who, x, foot, face, item, { act, time = 0.05, frame = '', angle, swing = 0, pose, bare = false } = {}) => {
    const how = holds[item], held = (hx, hy, turn) => {
      const a = how.carry === null ? 0 : angle !== undefined ? 90 - angle : act ? turn : 90 - how.carry; if (item !== 'nine-skips-stone') s.piece('hand', item + frame, hx, hy, { own: true, turn: face * a, sx: face }); else s.piece('hand', item + (frame || '-1'), hx + face * 0.06, hy - 0.05, { own: true });
      if (!bare) for (const [name, u, v, hangs] of how.parts ?? []) s.piece('hand', name + (name.startsWith('candle') ? '-1' : ''), hx + face * (u * Math.cos(a * RAD) - v * Math.sin(a * RAD)), hy + u * Math.sin(a * RAD) + v * Math.cos(a * RAD), { own: true, turn: hangs ? face * swing : 0, sx: face, tint: name.includes('edge') ? light(token[who]) : undefined });
    };
    s.soft(x, foot - 0.9, who === 'wick' ? 1.4 : 1, light(token[who]), who === 'wick' ? 0.1 : 0.06); s.figure(who, x, foot, face, act, time, undefined, { held, pose });
  };
};

/** A picture of a scene in another size: 80 pixels a Block become 76.8, as on a screen 25 Blocks wide. */
function whole(s) { for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const u = (x + 0.5) * s.wide / W - 0.5, v = (y + 0.5) * s.wide / W - 0.5, x0 = Math.max(0, Math.min(s.wide - 2, Math.floor(u))), y0 = Math.max(0, Math.min(s.high - 2, Math.floor(v))), a = u - x0, b = v - y0; for (let k = 0; k < 3; k++) { const o = (y0 * s.wide + x0) * 3 + k; page[(y * W + x) * 3 + k] = (s.rgb[o] * (1 - a) + s.rgb[o + 3] * a) * (1 - b) + (s.rgb[o + s.wide * 3] * (1 - a) + s.rgb[o + s.wide * 3 + 3] * a) * b; } } }
/** A street with a house, players and a Mob, before the view. */
function street(name, dim) {
  const rows = ['~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~,,,,~~~~~~~~~~~~~~~~', '~~~~~,,,,~~~~~~~~~~~~~~~~', '~~~~~,,,,~~~~~~~~~~~~####', '~~~~~,,,,~~~~~~~~~~######', '#########################', 'ssss#####################'];
  const s = new Scene(rows, { inside: 3, view: behind([200, 85], { dim }), day: dim ? 'dim' : 'bright', lamps: [lamp(17.5, 9.4)] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more }), own = (n, x, y) => put(n, x, y, { own: true }), F = 12;
  put('house-window', 6.9, 9.7); own('house-window-light', 6.9, 9.7); const solid = [[4, 7], [5, 7], [6, 7], [7, 7], [8, 7], [9, 7]].map(q => ['stone', ...q, true]); for (let y = 8; y < 12; y++) { solid.push(['timber', 4, y]); if (y < 10) solid.push(['timber', 9, y]); }
  solid.forEach(([k, x, y, top], i) => { s.piece('ground', `built-${k}-${1 + (i * 2) % 3}`, x, y + 1, { brown: k === 'timber' }); if (top) s.piece('ground', 'cap-' + k, x, y + 1); }); put('house-door-frame', 9.5, F); put('house-eaves-1', 3.5, 8); put('house-eaves-3', 10.5, 8);
  ['left', 'middle', 'right'].forEach((n, k) => s.piece('ground', 'platform-' + n, 13 + k, 9, { brown: true })); put('tree-foot', 1.6, F); put('tree-trunk-1', 1.6, F - 1); put('tree-crown-1', 1.6, F - 2); put('lamp-post', 17.5, F); own('lamp-post-light', 17.5, F); s.soft(17.5, 9.45, 1.7, light('#ffe6b8'), 0.12); s.lay('Drawn/signs', 'hook', { x: 17.9, y: 10.5, size: 0.62 });
  for (const [n, x, y] of [[1, 11.2, F], [2, 16.4, F], [4, 20.2, 11], [3, 23, 10]]) s.piece('ground', 'grass-' + n, x, y, { brown: true }); s.soft(12.5, 11.1, 1.5, light(token.wick), 0.1); s.figure('wick', 12.5, F, 1); mobs()(s, 'trundler', 'usual', 15.2, F); s.soft(23, 9, 1, light(token.reed), 0.06); s.figure('reed', 23, 10, -1);
  whole(s); finish(name, []);
}

const sheets = {
  /** High over the street: the clock behind a platform. */
  'view-clock'() {
    const rows = Array.from({ length: 14 }, (_, y) => y === 7 ? '###~~~~~~~~~~~~~~~~~~~~~~' : y > 7 ? '####~~~~~~~~~~~~~~~~~~~~~' : '~~~~~~~~~~~~~~~~~~~~~~~~~'), s = new Scene(rows, { inside: 3, view: behind([200, 94]), day: 'bright' }), plank = (x, y, n) => { for (let k = 0; k < n; k++) s.piece('ground', 'platform-' + (k === 0 ? 'left' : k === n - 1 ? 'right' : 'middle'), x + k, y, { brown: true }); };
    plank(6, 7, 4); plank(10.5, 6, 6); plank(19, 9, 5); s.soft(12, 4.1, 1.5, light(token.wick), 0.1); s.figure('wick', 12, 5, 1); mobs()(s, 'wick-snipper', 'usual', 14.6, 5); s.soft(20.5, 7, 1, light(token.reed), 0.06); s.figure('reed', 20.5, 8, -1); s.lay('Drawn/signs', 'hook', { x: 8, y: 2.6, size: 0.62 }); whole(s); finish('view-clock', []);
  },
  /** A large chamber with a torn hole in its back wall. Left: lamps, right: none near. */
  'view-cave'() {
    const rows = ['#########################', '#####...............#####', '###...................###', '###....      .........###', '##....        ....  ...##', '##....        ...    ..##', '##.....      ....    ..##', '##........  ......   ..##', '##.....................##', '##.....................##', '##.....................##', '###....................##', '#########################', '#########################'], s = new Scene(rows, { inside: 3, view: deep([180, 48]), lamps: [lamp(4.5, 10.6), spirit(12.6, 11)] });
    s.piece('stands', 'lamp', 4.5, 12, { brown: true }); s.piece('stands', 'lamp-light', 4.5, 12, { own: true }); s.soft(4.5, 11.3, 1.2, light('#ffe6b8'), 0.12); s.soft(12.6, 11.1, 1.5, light(token.wick), 0.1); s.figure('wick', 12.6, 12, 1); mobs()(s, 'wick-snipper', 'usual', 16, 12); for (const [x, y] of [[7, 8], [17.6, 8]]) for (let k = 0; k < 4; k++) s.piece('ground', 'platform-' + ['left', 'middle', 'middle', 'right'][k], x + k, y, { brown: true }); mobs()(s, 'wick-snipper', 'usual', 19.4, 7); s.soft(8.7, 6, 1, light(token.reed), 0.06); s.figure('reed', 8.7, 7, 1); whole(s); finish('view-cave', []);
  },
  'view-day'() { street('view-day', false); }, 'view-dim'() { street('view-dim', true); },
  walls() {
    const city = behind([200, 85]), DAY = 440, DARK = 400, STRIP = 120, inside = '~;;;;;,,,,,:::::"""""""~', KIND = ['stone', 'timber', 'brick', 'glass'];
    const house = (rows, floor, more) => {
      const s = new Scene(rows, more), put = (k, x, y, n, top) => { s.piece('ground', `built-${k}-${n}`, x, y + 1, { brown: k === 'timber' }); if (top) s.piece('ground', 'cap-' + k, x, y + 1); };
      KIND.forEach((k, n) => { const x = 1 + n * 5; for (let y = 1; y < floor; y++) put(k, x, y, 1 + (y + n) % 3); }); for (let y = 1; y < floor; y++) put('stone', 22, y, 1 + y % 3);
      for (let x = 1; x < 23; x++) put(KIND[Math.min(3, Math.floor((x - 1) / 5))], x, 0, 1 + x % 3, true); return s;
    };
    const day = house([inside, inside, inside, inside, inside, '#'.repeat(24)], 5, { city: true, view: (x, y, c) => city(x - 5, y + 7, c) }), dark = house(['..', '.;', '".', '.:'].map(([a, b]) => a + inside.slice(1, -1) + b).concat('#'.repeat(24)), 4, { view: deep([180, 48]), lamps: [lamp(12.5, 2.6)] });
    for (const [s, floor, x] of [[day, 5, 8.3], [dark, 4, 12.5]]) { s.piece('stands', 'lamp', x, floor, { brown: true }); s.piece('stands', 'lamp-light', x, floor, { own: true }); s.soft(x, floor - 0.7, 1.2, light('#ffe6b8'), 0.12); }
    for (const [s, floor, who, x, way] of [[day, 5, 'reed', 4, 1], [day, 5, 'wick', 13.6, 1], [day, 5, 'reed', 19.5, -1], [dark, 4, 'reed', 4, 1], [dark, 4, 'wick', 14.4, -1], [dark, 4, 'reed', 19.5, -1]]) { s.soft(x, floor - 0.9, 1.3, light(token[who]), 0.07); s.figure(who, x, floor, way); }
    onto(day, 0, 0); onto(dark, 0, DAY); const grey = (from, to) => { for (let y = 0; y < STRIP; y++) for (let x = 0; x < W; x++) { const i = ((from + y) * W + x) * 3, v = 0.2126 * page[i] + 0.7152 * page[i + 1] + 0.0722 * page[i + 2]; page.fill(v, ((to + y) * W + x) * 3, ((to + y) * W + x) * 3 + 3); } };
    grey(280, DAY + DARK); grey(DAY + 200, DAY + DARK + STRIP);
    finish('walls', [...['Stone', 'Timber (as it was)', 'Brick', 'Glass, before the city'].map((t, n) => [170 + n * 400, 92, t, 14, '#efe8d8']), [1372, 532, 'Glass, before the far cave', 14, '#efe8d8'], [90, 532, 'In the dark, one lamp', 14, '#efe8d8'], [1846, 497, 'one alone', 13, '#efe8d8'], [6, 577, 'one alone', 13, '#efe8d8'], [90, 846, 'By day, without colour', 14, '#efe8d8'], [90, 966, 'In the dark, without colour', 14, '#efe8d8']]);
  },
  ground() {
    const rows = ['########sssshhhhhhhhffff', '###...............hhhhff', '##........   .......hhff', '#........     ......hhff', '.........     .......hff', '.........    .........hf', '..,,,,,................f', '..,,,,,................f', '..,,,,,...ddd..........f', 'ssssssssdddddd###......f', 'sssss####dbbd####......f', 'ss######bbbb#####......f', '######bb#####hhhiihhhhhf'];
    const s = new Scene(rows, { inside: 4.5, lamps: [lamp(4.5, 7.4), spirit(11.4, 6.9)] }), put = (n, x, y, more) => s.piece('ground', n, x, y, more), mark = (n, x, y, more) => s.piece('marks', n, x, y, more);
    // Large stones: only where all their Blocks are rubble.
    for (const q of JSON.parse(readFileSync(join(here, 'stones.json'), 'utf8'))) for (const i of [0, 16]) { const x = q.x + i, y = q.y; if (Array.from({ length: 12 }, (_, k) => k * Math.PI / 6).every(a => s.at(Math.floor(x + Math.cos(a) * (q.r - 0.06)), Math.floor(y + Math.sin(a) * (q.r - (Math.sin(a) < 0 ? 0.01 : 0.06)))) === 'd')) put('stone-large-' + q.picture, x, y); }
    // A house: roof of stone, one wall of timber with a window, one of brick over the open door.
    const build = (k, x, y, n, top) => { put(`built-${k}-${n}`, x, y + 1, { brown: k === 'timber' }); if (top) put('cap-' + k, x, y + 1); };
    for (let x = 1; x < 8; x++) build(['stone', 'stone', 'hard', 'stone', 'brick', 'brick', 'timber'][x - 1], x, 5, 1 + x % 3, true); build('timber', 1, 6, 1); build('glass', 1, 7, 1); build('timber', 1, 8, 2); build('brick', 7, 6, 1);
    ['left', 'middle', 'middle', 'right'].forEach((n, k) => put('platform-' + n, 18 + k, 11, { brown: true })); put('platform-single', 19, 8, { brown: true });
    [1, 2, 3].forEach(k => { put('crack-firm-' + k, 13 + k, 10); put('crack-loose-' + k, 1 + k, 10); mark('trickle-' + k, 7.6 + k, 1); });
    for (const [n, x, y] of [[1, 0.5, 9], [2, 8.4, 9], [3, 14.5, 9], [4, 15.6, 9], [2, 16.4, 9]]) put('grass-' + n, x, y); for (const [n, x, y] of [[1, 4.4, 1], [2, 6.1, 1], [3, 3.4, 1], [1, 16.3, 1]]) put('root-' + n, x, y); for (const [n, x, y] of [[1, 17.4, 12], [2, 22.5, 12], [3, 9.6, 9]]) put('pebble-' + n, x, y);
    for (const [x, y] of [[10.3, 11.4], [11.6, 10.4], [6.6, 12.4], [16.6, 12.4]]) mark('glint', x, y, { own: true });
    for (let k = 1; k < 10; k++) mark('crumb-' + k, 13.7 + 0.32 * k, 7.9 - 0.35 * Math.sin(k), { turn: k * 40 });
    s.soft(4.5, 8.1, 1.5, light(token.wick), 0.12); s.figure('wick', 4.5, 9, 1); s.soft(11.4, 7, 1, light(token.reed), 0.07); s.figure('reed', 11.4, 8, 1);
    mark('aim', 16.5, 9.5, { own: true }); mark('aim-far', 20.5, 12.5, { own: true }); mark('aim-no', 22.5, 3.5, { own: true });
    onto(s, 0, 0); finish('ground-group', [[20, 1050, 'Everything of group (a), put together only from its files, at true size. At the right no lamp is near.', 17], [240, 800, 'half dug: loose', 14, '#efe8d8'], [1130, 850, 'half dug: firm', 14, '#efe8d8'], [1125, 565, '9 crumbs', 14], [820, 330, 'torn back wall', 14, '#efe8d8'], [700, 145, 'about to fall', 14, '#efe8d8'], [1325, 690, 'aimed at', 14, '#efe8d8'], [1590, 942, 'too far', 14, '#efe8d8'], [1705, 270, 'refused', 14, '#efe8d8']]);
  },
  /** The three things that show how everything of group (b) is painted. Left: lit, right: no lamp near. */
  three() {
    for (const bright of [true, false]) {
      const s = new Scene([',,,,,.......', ',,,,,.......', ',,,,,.......', '############', '############', '############', '############'], { inside: 3, lamps: bright ? [lamp(3, 0.8), lamp(8.5, 0.8)] : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more });
      put('workbench', 1.5, 3); s.soft(3.4, 2.1, 1.4, light(token.wick), 0.08); s.figure('wick', 3.4, 3, 1); put('lamp', 5, 3); put('lamp', 6, 3); if (bright) put('lamp-light', 6, 3, { own: true }); put('chest-1', 7.2, 3); put('chest-light', 7.2, 3, { own: true }); put('chest-1', 8.5, 3); put('chest-2', 9.8, 3); put('chest-3', 11.1, 3);
      onto(s, bright ? 0 : 960, 0);
    }
    for (const [n, y0] of [[0, 400], [960, 740]]) for (let y = 0; y < 330; y++) for (let x = 0; x < W; x++) for (let k = 0; k < 3; k++) page[((y0 + y) * W + x) * 3 + k] = page[((88 + (y >> 1)) * W + n + (x >> 1)) * 3 + k];
    finish('three', [[20, 380, 'Lit, at true size', 15, '#efe8d8'], [980, 380, 'No lamp near', 15, '#efe8d8'], [20, 424, 'Twice as large', 15, '#efe8d8']]);
  },
  /** Group (b), first half: the same things in full light, with every lamp lit, and below with no lamp near and every lamp out. */
  stands() {
    const words = [], rows = [',,,,,,,,,,,,,,,,,.......', ',,,,,,,,,,,,,,,,,.......', ',,,,,,,,,,,,,,,,,.......', '########################', '....................#...', '....................#...', '########################'];
    for (const bright of [true, false]) {
      const s = new Scene(rows, { inside: 3, lamps: bright ? [2, 8, 14, 20].flatMap(x => [lamp(x, 1.3), lamp(x + 2, 5)]) : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more }), own = (n, x, y) => put(n, x, y, { own: true }), hook = (x, y) => s.lay('Drawn/signs', 'hook', { x, y, size: 0.62 }), say = (text, x, y) => bright && words.push([x * B, y * B, text, 13, '#efe8d8']);
      const wick = (x, y) => { if (bright) s.soft(x, y - 0.9, 1.5, light(token.wick), 0.1); s.figure('wick', x, y, 1); }, reed = (x, y) => { s.soft(x, y - 1, 1, light(token.reed), 0.06); s.figure('reed', x, y, -1); };
      put('lamp-post', 0.9, 3); hook(1.3, 1.5); if (bright) { own('lamp-post-light', 0.9, 3); s.soft(0.9, 0.45, 1.6, light('#ffe6b8'), 0.12); } wick(2.4, 3); put('workbench', 4.4, 3); put('forge-2', 6.8, 3); if (bright) { own('forge-2-light-1', 6.8, 3); s.soft(6.55, 2.7, 1.3, light('#ffe6b8'), 0.12); }
      put('door-open', 8.6, 3); put('door-shut', 9.6, 3); put('table', 11.3, 3); put('chair', 12.9, 3); put('bed', 14.6, 3); reed(16.4, 3); put('chest-1', 17.7, 3); own('chest-light', 17.7, 3); put('chest-1', 18.9, 3); put('chest-2', 20.1, 3); put('chest-3', 21.3, 3); put('dinner-bell-1', 22.4, 3); put('dinner-bell-2', 23.4, 3);
      put('lamp', 0.6, 6); put('lamp', 1.6, 6); put('pearl-lamp', 2.6, 6); put('pearl-lamp', 3.6, 6); put('paper-lantern', 4.6, 4); put('paper-lantern', 5.6, 4); if (bright) { own('lamp-light', 1.6, 6); own('pearl-lamp-light', 3.6, 6); own('paper-lantern-light', 5.6, 4); for (const [x, y] of [[1.6, 5.35], [3.6, 5.5], [5.6, 4.5]]) s.soft(x, y, 1.2, light('#ffe6b8'), 0.12); } own('lamp-mine', 1.6, 4.6);
      wick(6.6, 6); [1, 2, 3].forEach(k => put('pot-' + k, 6.7 + k, 6)); [1, 2, 3, 4].forEach(k => put('shard-' + k, 10.1 + 0.3 * k, 5.86 - (k % 2) * 0.03, { turn: k * 25 })); put('practice-dummy-1', 12.2, 6); put('practice-dummy-2', 13.3, 6); put('popper', 14.3, 6); [1, 2, 3].forEach(k => { put('popper', 14.3 + 0.75 * k, 6); own('popper-light-' + k, 14.3 + 0.75 * k, 6); }); reed(17.5, 6);
      put('hook-arm-1', 18.5, 4.5); hook(18.5, 4.5); put('hook-arm-3', 19.5, 5); hook(19.5, 5); put('hook-arm-2', 21.5, 5); hook(21.5, 5); own('lamp-mine', 23, 5);
      for (const [t, x, y] of [['Lamp post', 1.75, 0.3], ['Workbench', 3.9, 1.35], ['Forge 2', 5.95, 0.5], ['Door: open, shut', 8.1, 0.75], ['Table', 11.05, 1.85], ['Chair', 12.65, 1.55], ['Bed', 14.4, 1.65], ['Chest: not opened yet, shut, open, empty', 17.7, 1.6], ['Dinner bell', 22.3, 1.6], ['Lamp', 0.4, 4.75], ['Pearl lamp', 2.6, 4.7], ['Paper lantern', 4.55, 5.25], ['Pots, and a broken one', 7.4, 4.9], ['Practice dummy, hit', 11.8, 4.55], ['Popper, its fuse grows shorter', 14.1, 5.15], ['What holds a hook', 18.1, 5.75], ['Woken up here', 22.45, 5.6]]) say(t, x, y);
      onto(s, 0, bright ? 0 : 7 * B);
    }
    finish('stands-group', [...words, [20, 540, 'Group (b), first half, in full light and with every lamp lit. Below: no lamp near and every lamp out. The hook is the one of the game.', 15, '#efe8d8']]);
  },
  /** Group (b), second half: a street with a house, lit, and below with no lamp near. */
  street() {
    const words = [], rows = ['........................', '......ooooooooooo.......', '........T,,,,,T.......#.', '........T,,,,,T...######', '........T,,,,,..........', '........T,,,,,..........', '########################'].map(r => r.replaceAll(/[oT]/g, '.')), solid = [];
    for (let x = 6; x <= 16; x++) solid.push(['stone', x, 1, true]); for (let y = 2; y < 6; y++) { solid.push(['timber', 8, y]); if (y < 4) solid.push(['timber', 14, y]); }
    for (const bright of [true, false]) {
      const s = new Scene(rows, { inside: 3, lamps: bright ? [lamp(2.5, 2.5), lamp(10.6, 3.2), lamp(17, 3.5), lamp(21, 1.2), lamp(21.5, 5)] : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more }), own = (n, x, y) => put(n, x, y, { own: true }), say = (text, x, y) => bright && words.push([x * B, y * B, text, 13, '#efe8d8']);
      const tree = (x, foot, trunks, crown) => { trunks.forEach((k, i) => put('tree-trunk-' + k, x, foot - 1 - i)); put('tree-foot', x, foot); put('tree-crown-' + crown, x, foot - 1 - trunks.length); }; tree(1.8, 6, [1, 2], 1); put('tree-branch-1', 0.95, 3.7); tree(5, 6, [3], 2); put('tree-branch-2', 5.85, 4.3, { sx: -1 });
      put('house-window', 10.4, 3.4); if (bright) { own('house-window-light', 10.4, 3.4); s.soft(10.4, 3.4, 1.8, light('#ffe6b8'), 0.08); }
      solid.forEach(([k, x, y, top], i) => { s.piece('ground', `built-${k}-${1 + (i * 2) % 3}`, x, y + 1, { brown: k === 'timber' }); if (top) s.piece('ground', 'cap-' + k, x, y + 1); }); put('house-door-frame', 14.5, 6); ['1', '2'].forEach((k, i) => put('house-eaves-' + k, 6.5 + i, 2)); ['2', '3'].forEach((k, i) => put('house-eaves-' + k, 15.5 + i, 2));
      put('old-bed-1', 9.8, 6); put('old-bed-2', 11.2, 6); own('spare-flame-1', 12.7, 6); s.soft(12.7, 5.5, 1.5, light('#ffe6b8'), 0.1);
      put('scrap-heap-1', 16.7, 6); put('scrap-heap-2', 18.1, 6); [1, 2, 3].forEach(k => { put('lampcap-' + k, 18.5 + k, 6); own('lampcap-light-' + k, 18.5 + k, 6); s.soft(18.5 + k, 5.6, 1, light('#dcebd6'), 0.05); }); put('glowbud-1', 22.5, 6); put('glowbud-2', 23.3, 6);
      put('sign-quiet', 18.9, 1.6); put('flat-stone-1', 18.6, 3); put('flat-stone-2', 19.6, 3); own('spare-flame-3', 20.5, 3); own('spare-flame-taken', 21.4, 3); put('pipe-mouth', 23, 2.5); put('buried-lamp', 20, 4); own('buried-lamp-light', 20, 4); s.soft(20.5, 3.5, 0.9, light('#ffe6b8'), 0.08);
      if (bright) s.soft(3.4, 5.1, 1.5, light(token.wick), 0.1); s.figure('wick', 3.4, 6, 1); s.soft(14.5, 5, 1, light(token.reed), 0.06); s.figure('reed', 14.5, 6, -1);
      for (const [t, x, y] of [['Street tree', 2.9, 3.5], ['House: window, eaves, door frame', 9.3, 2.4], ['Old bed, and taken', 9.6, 4.75], ['Spare flame', 12, 4.8], ['Scrap heap, and taken', 16.3, 4.75], ['Lampcaps', 20, 4.75], ['Glowbud', 22.4, 4.75], ['The sign, without words', 18.2, 0.75], ['Flat stones', 18.5, 2.5], ['Spare flame, and taken', 20, 1.75], ['Drain pipe', 22.9, 1.75], ['Buried lamp', 20, 4.25]]) say(t, x, y);
      onto(s, 0, bright ? 0 : 7 * B);
    }
    finish('street-group', [...words, [20, 540, 'Group (b), second half, lit. Below: no lamp near.', 15, '#efe8d8']]);
  },
  /** Group (c): all Items, larger, at the size of the bag in colour and in grey, and lying on the ground. */
  icons() {
    const list = JSON.parse(readFileSync(join(here, 'icons.json'), 'utf8')), picture = readPng(join(here, 'icons.png')), ink = light('#0b111b'), slot = light('#141d2a'), words = [], names = icons.map(q => list.parts.find(p => p.name === q.name)); for (let i = 0; i < W * H; i++) for (let k = 0; k < 3; k++) page[i * 3 + k] = ink[k];
    const lay = iconOn(picture, slot);
    names.forEach((p, n) => { const x = 68 + (n % 14) * 137, y = 56 + Math.floor(n / 14) * 128; lay(p, x, y, 84); words.push([x - p.name.length * 3, y + 60, p.name, 11, '#efe8d8']); lay(p, 28 + (n % 20) * 47, 560 + Math.floor(n / 20) * 48, 36); lay(p, 988 + (n % 20) * 47, 560 + Math.floor(n / 20) * 48, 36, true); });
    for (const bright of [true, false]) { const s = new Scene(['............', '............', '............', 'ssssss######', '############'], { inside: 3, lamps: bright ? [lamp(3, 0.5), lamp(9, 0.5)] : [] }); s.soft(6, 2.1, 1.3, light(token.wick), 0.08); s.figure('wick', 6, 3, 1); names.slice(0, 40).forEach((p, n) => { const x = 0.3 + (n % 20) * 0.6; if (n < 20 && Math.abs(x - 6) < 0.5) return; s.piece('icons', p.name, x, n < 20 ? 2.75 : 1.2, { size: 0.5, brown: true }); }); onto(s, bright ? 0 : 960, 712); }
    finish('icons-group', [...words, [14, 528, 'As large as in the bag (36), in colour and in grey', 13, '#efe8d8'], [14, 734, 'Lying in the World, half a Block large (the upper row floats only here), lit and with no lamp near', 13, '#efe8d8']]);
  },
  /** Group (d): every pose, lit and with no lamp near, and the three attacks side by side in the dark, as four kinds of eyes see them. */
  mobs() {
    const words = [], mob = mobs(), down = (s, pose, x, y) => { s.piece('stands', 'pipe-mouth', x, y, { brown: true }); mob(s, 'downpipe', pose, x, y); };
    for (const bright of [true, false]) {
      const top = bright ? 0 : 440, tell = (t, x, y) => bright && words.push([x * B, y * B, t, 13, '#efe8d8']), wick = (s, x, y, f = 1) => { if (bright) s.soft(x, y - 0.9, 1.4, light(token.wick), 0.1); s.figure('wick', x, y, f); }, reed = (s, x, y, f = -1) => { s.soft(x, y - 1, 1, light(token.reed), 0.06); s.figure('reed', x, y, f); };
      const a = new Scene(['........................', '........................', '........................', '########################'], { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 0.6)) : [] }), F = 3;
      wick(a, 0.7, F); [['usual', 2.3], ['warning', 4.9], ['attack', 7.4], ['rest', 10.2], ['stunned', 12.6]].forEach(([p, x]) => mob(a, 'trundler', p, x, F)); reed(a, 14.6, F); [['usual', 16.1], ['warning', 18], ['attack', 20.3], ['rest', 22.6]].forEach(([p, x]) => mob(a, 'wick-snipper', p, x, F));
      const b = new Scene(['#.....#.....#.....#......', '#.....#.....#.....#......', '#.....#.....#.....#......', '#########################'].map(r => r.slice(0, 24)), { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 0.6)) : [] });
      ['usual', 'warning', 'attack', 'rest'].forEach((p, k) => down(b, p, 1 + 6 * k, 1.2)); wick(b, 3, F, -1); reed(b, 10.7, F); [1, 2, 3].forEach(k => b.piece('mobs', 'water-splash-' + k, 19.8 + 1.15 * k, F, { brown: true })); b.piece('mobs', 'water-ball-2', 16.7, 1.4, { own: true });
      // 40 pixels of air above each row are left out.
      const cut = (s, y) => { for (let j = 0; j < 220; j++) for (let i = 0; i < W; i++) for (let k = 0; k < 3; k++) page[((y + j) * W + i) * 3 + k] = s.rgb[((j + 60) * s.wide + i) * 3 + k]; }; cut(a, top); cut(b, top + 220);
      if (bright) for (const [t, x, y] of [['Trundler: usual', 1.6, 0.25], ['warning', 4.5, 0.25], ['attack', 7, 0.25], ['rest', 9.8, 0.25], ['stunned', 12.2, 0.25], ['Wick Snipper: usual', 15.3, 0.25], ['warning', 17.8, 0.25], ['attack', 20, 0.25], ['rest', 22.4, 0.25], ['Downpipe: usual', 1.2, 4], ['warning', 7.2, 4], ['attack', 13.2, 4], ['rest', 19.2, 4], ['its water breaks', 21.4, 4.4]]) tell(t, x, y);
    }
    const s = new Scene(['.........', '.........', '.........', '#########'], { inside: 3 }); mob(s, 'trundler', 'attack', 1.1, 3); mob(s, 'wick-snipper', 'attack', 3.8, 3); mob(s, 'downpipe', 'attack', 4.6, 1.9);
    [['The three attacks, no lamp near', null], ['Without colour', EYES.grey], ['Without blue (tritan)', EYES.tritan]].forEach(([name, m], n) => { for (let y = 0; y < 200; y++) for (let x = 0; x < 636; x++) { const o = ((y + 70) * s.wide + x) * 3, c = [s.rgb[o], s.rgb[o + 1], s.rgb[o + 2]], q = m ? m.map(v => Math.max(0, v[0] * c[0] + v[1] * c[1] + v[2] * c[2])) : c; for (let k = 0; k < 3; k++) page[((880 + y) * W + n * 642 + x) * 3 + k] = q[k]; } words.push([n * 642 + 12, 890, name, 13, '#efe8d8']); });
    finish('mobs-group', words);
  },
  /** The second three, for #52: in every pose, lit and with no lamp near, and their dangers for other eyes. */
  'mobs-52'() {
    const words = [], mob = mobs(), rows = [[['silt-diver', 'usual', 2.9], ['silt-diver', 'warning', 5.3], ['silt-diver', 'attack', 8], ['silt-diver', 'rest', 10.6], ['button-thief', 'usual', 14], ['button-thief', 'warning', 16], ['button-thief', 'attack', 18.2], ['button-thief', 'rest', 20.6], ['button-thief', 'frozen', 22.6]], [['moth-lamp', 'usual', 2.9], ['moth-lamp', 'warning', 6.4], ['moth-lamp', 'attack', 10], ['moth-lamp', 'rest', 14.2]]], says = { usual: { 'silt-diver': 'Silt Diver: usual', 'moth-lamp': 'Moth Lamp: usual', 'button-thief': 'Button Thief: usual' } };
    const map = ['........................', '........................', '........................', '########################'], tall = ['........................', ...map], page2 = [];
    for (const bright of [true, false]) rows.forEach((row, n) => {
      const F = n ? 4 : 3, s = new Scene(n ? tall : map, { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 0.6)) : [] }), top = (bright ? 0 : 440) + (n ? 190 : 0), high = n ? 250 : 190, from = n ? 78 : 70; page2.push([s, F]);
      if (!n) { s.soft(0.8, F - 0.9, 1.4, light(token.wick), 0.1); s.figure('wick', 0.8, F, 1); s.soft(12.2, F - 1, 1, light(token.reed), 0.06); s.figure('reed', 12.2, F, -1); } else { s.soft(0.8, F - 0.9, 1.4, light(token.wick), 0.1); s.figure('wick', 0.8, F, 1); s.soft(18, F - 1, 1, light(token.reed), 0.06); s.figure('reed', 18, F, -1); ['trundler', 'wick-snipper'].forEach((who, k) => mob(s, who, 'usual', 20.2 + 2.2 * k, F)); }
      for (const [who, pose, x] of row) { mob(s, who, pose, x, F); if (bright) words.push([(x - 0.55) * B, top + 14, says[pose]?.[who] ?? pose, 13, '#efe8d8']); } for (let j = 0; j < high; j++) for (let i = 0; i < W; i++) for (let k = 0; k < 3; k++) page[((top + j) * W + i) * 3 + k] = s.rgb[((j + from) * s.wide + i) * 3 + k];
    });
    const [a] = page2[2], [b] = page2[3];
    [['The three attacks, no lamp near', null], ['Without colour', EYES.grey], ['Without blue (tritan)', EYES.tritan]].forEach(([name, m], n) => { for (const [s, x0, wide, to, y0] of [[a, 6.95, 2.1, 0, 65], [a, 17.4, 2.2, 170, 65], [b, 9.4, 3.2, 356, 145]]) for (let y = 0; y < 190; y++) for (let x = 0; x < wide * B && to + x < 636; x++) { const o = ((y + y0) * s.wide + Math.round(x0 * B) + x) * 3, c = [0, 1, 2].map(k => s.rgb[o + k]), v = m ? m.map(q => Math.max(0, q[0] * c[0] + q[1] * c[1] + q[2] * c[2])) : c; for (let k = 0; k < 3; k++) page[((884 + y) * W + n * 642 + to + x) * 3 + k] = v[k]; } words.push([n * 642 + 12, 888, name, 13, '#efe8d8']); });
    finish('mobs-52', words);
  },
  /** Group (f): carried, in the blow, in use, and with no lamp near. */
  hand() {
    const words = [], hold = armed(), mob = mobs(), F = 4, HIGH = 270, map = ['........................', '........................', '........................', '........................', '########################'], scenes = [];
    const band = (n, bright, paint) => { const s = new Scene(map, { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 1.2)) : [] }), say = (x, t) => words.push([x * B, n * HIGH + 6, t, 13, '#efe8d8']); paint(s, say); for (let y = 0; y < HIGH; y++) for (let x = 0; x < W * 3; x++) page[(n * HIGH + y) * W * 3 + x] = s.rgb[(y + 78) * s.wide * 3 + x]; scenes.push(s); };
    const flame = (s, who, x, y, k = 1, big = false, turn = 0) => { const n = big ? 'candle-big' : 'candle-flame'; s.piece('hand', `${n}-edge-${k}`, x, y, { own: true, turn, tint: light(token[who]) }); s.piece('hand', `${n}-${k}`, x, y, { own: true, turn }); };
    band(0, true, (s, say) => [['hand-stray-hand', 'Stray Hand'], ['hand-springbow', 'Springbow'], ['hand-pocket-candle', 'Pocket Candle'], ['hand-street-lamp', 'Street Lamp'], ['nine-skips-stone', 'Nine Skips'], ['hand-low-note', 'Low Note'], ['hand-baton', 'Baton of Flock'], ['hand-doorknocker', 'Doorknocker']].forEach(([item, t], n) => { hold(s, n % 2 ? 'reed' : 'wick', 1.5 + n * 2.95 + (n === 3 ? 0.5 : 0), F, 1, item, { frame: item === 'hand-springbow' ? '-1' : '' }); say(0.9 + n * 2.95, t); }));
    band(1, true, (s, say) => {
      hold(s, 'wick', 1.1, F, 1, 'hand-stray-hand', { act: 'attack' }); say(0.3, 'A blow'); s.piece('hand', 'stray-hand-outline', 5.05, F - 0.92, { own: true }); hold(s, 'wick', 4, F, 1, 'hand-stray-hand', { act: 'attack', time: 0.1 }); say(3.4, 'The third');
      [2, 3, 4].forEach((k, n) => hold(s, n % 2 ? 'wick' : 'reed', 7.6 + n * 1.75, F, 1, 'hand-springbow', { angle: 95, act: 'attack', time: 0.05, frame: '-' + k })); s.piece('hand', 'bolt', 13.1, F - 1.05, { own: true }); s.piece('hand', 'bolt-rope', 13.1, F - 1.6, { own: true, turn: -8 }); say(7, 'Three clicks, a bolt, a rope shot');
      hold(s, 'reed', 15, F, 1, 'hand-street-lamp', { act: 'attack', swing: 38 }); say(14.4, 'Its lamp swings late'); hold(s, 'wick', 19.3, F, 1, 'hand-low-note', { act: 'attack' }); s.piece('hand', 'low-note-dust-1', 21, F, { brown: true }); s.piece('hand', 'low-note-dust-2', 21.7, F, { brown: true }); s.piece('hand', 'low-note-dust-3', 22.4, F, { brown: true }); say(18.9, 'Low Note, its dust');
    });
    band(2, true, (s, say) => {
      s.piece('hand', 'hand-street-lamp', 1, F - 0.48, { turn: -90, brown: true }); s.piece('hand', 'hand-street-lamp-head', 1.42, F - 2.67, { brown: true }); s.piece('hand', 'hand-street-lamp-light', 1.42, F - 2.67, { own: true }); say(1.9, 'Planted');
      hold(s, 'wick', 3.4, F, 1, 'hand-pocket-candle'); flame(s, 'wick', 4.7, F - 0.9, 2); flame(s, 'wick', 5.5, F - 0.95, 3); flame(s, 'wick', 6.3, F, 1); flame(s, 'reed', 6.75, F, 2); say(3, 'Flames: thrown, stuck'); flame(s, 'wick', 7.8, F - 0.8, 1, true); flame(s, 'reed', 9.2, F - 0.8, 2, true); say(7.3, 'Big Spark of each');
      const box = (x, k, up) => { if (k === 2 && up) { for (let n = 0; n < 3; n++) s.piece('hand', 'grumpy-box-spring', x, F - 0.95 - n * 0.3, { turn: -90, brown: true }); s.piece('hand', 'grumpy-box-fist', x, F - 1.74, { turn: -90, brown: true }); } if (up === 0) { for (let n = 0; n < 4; n++) s.piece('hand', 'grumpy-box-spring', x + 0.6 + n * 0.3, F - 0.5, { brown: true }); s.piece('hand', 'grumpy-box-fist', x + 1.7, F - 0.5, { brown: true }); } s.piece('hand', 'grumpy-box-crank', x + 0.47, F - 0.45, { brown: true }); s.piece('hand', 'grumpy-box-stand-' + k, x, F, { brown: true }); };
      box(11, 1); box(12.7, 3); box(14.4, 2, true); box(16, 1, 0); mob(s, 'wick-snipper', 'rest', 18.8, F); say(10.6, 'Grumpy Box: waits, sulks, throws, hits');
      const pot = (x, k, turn) => { for (const [u, a] of [[-0.12, turn], [0.12, -turn]]) s.piece('hand', 'kettle-leg', x + u, F - 0.29, { turn: a, brown: true }); s.piece('hand', 'kettle-' + k, x, F - 0.66, { brown: true, turn: k === 1 ? 4 : -4 }); s.piece('hand', 'kettle-eyes', x, F - 0.66, { own: true, turn: k === 1 ? 4 : -4 }); }; pot(20.6, 1, 16); pot(21.8, 2, -12); say(20.2, 'Walking Kettle');
      [1, 2, 3, 4].forEach((k, n) => s.piece('hand', 'nine-skips-stone-' + k, 22.85 + (n % 2) * 0.6, F - 2 + n * 0.42, { own: true })); say(22.5, 'The stone');
    });
    band(3, false, (s, say) => {
      [['hand-scrap-pick', 'Scrap pick'], ['hand-bell-pick', 'Bell pick'], ['hand-axe', 'Axe'], ['hand-snipper-axe', 'Snipper axe'], ['hand-snipper-hammer', 'Snipper hammer']].forEach(([item, t], n) => { hold(s, n % 2 ? 'wick' : 'reed', 0.8 + n * 1.95, F, 1, item); say(0.35 + n * 1.95, t); });
      hold(s, 'wick', 10.6, F, 1, 'hand-bell-pick', { act: 'attack' }); mob(s, 'trundler', 'rest', 14.8, F); s.piece('hand', 'door-of-light', 14.3, F - 0.75, { own: true }); hold(s, 'reed', 13, F, 1, 'hand-doorknocker', { act: 'attack', swing: -80 }); say(12.6, 'Three knocks: its door');
      hold(s, 'wick', 17.3, F, 1, 'hand-stray-hand'); hold(s, 'reed', 19.8, F, 1, 'hand-pocket-candle'); hold(s, 'wick', 22, F, 1, 'hand-street-lamp', { act: 'run', time: 0.1, angle: 250, swing: -14 }); say(17, 'No lamp near');
    });
    finish('hand-group', words);
  },
  /** Group (g): the small signs where they are used, lit, with no lamp near and without colour, then twice as large. */
  small() {
    const mob = mobs(), F = 3, map = ['........................', '........................', '........................', '########################'], words = [], own = { own: true }, hud = Object.fromEntries(['wick', 'reed', 'tallow', 'glim'].map(w => [w, readPng(join(here, '../../../../game/Assets/Lantern/Resources/Hud/sign-' + w + '.png'))]));
    const scene = bright => {
      const s = new Scene(map, { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 0.6)) : [] }), friend = (who, x, y, turn, tall = 0.37) => { s.piece('small', 'friend-arrow', x, y, { ...own, turn }); const p = hud[who]; place(p, { x: 0, y: 0, width: p.width, height: p.height, hingeX: p.width / 2, hingeY: p.height / 2 }, { x, y, scale: tall / p.height }, (i, c, a) => s.put(i, c, a), s.paper); };
      s.soft(0.8, 2.1, 1.4, light(token.wick), 0.1); s.figure('wick', 0.8, F, 1); mob(s, 'trundler', 'rest', 3.7, F); const T = light(token.thread); for (let i = Math.round(1.1 * B); i < Math.round(2.95 * B); i++) for (const d of [-1, 0, 1]) s.put(Math.round(2.3 * B + d) * s.wide + i, d ? T : light('#e9fcff'), 1); s.piece('small', 'thread-on-mob', 3.1, 2.3, own);
      [1, 2, 3, 4, 5].forEach(k => s.piece('small', 'ping-' + k, 5.6 + k, F - 0.1, own)); [2, 4].forEach((k, n) => s.piece('small', 'ping-' + k, 11.4 + n * 0.6, F - 0.1, { ...own, size: 0.5 }));
      ['stone', 'felt', 'brass-bar', 'bell-pick', 'silt-pearl', 'low-note'].forEach((name, n) => { const x = 13.4 + n; s.piece('icons', name, x, F - 0.28, { size: 0.55, brown: true }); if (n) s.piece('small', 'rarity-mark-' + n, x + 0.24, F - 0.62, own); });
      ['burning', 'open'].forEach((n, k) => s.piece('small', 'sign-' + n, 19.8 + k * 0.6, 1.2, { ...own, size: 0.9 })); friend('reed', 22.2, 1.3, 0); friend('wick', 23.3, 2.2, 40); friend('glim', 22.2, 2.4, 180); friend('tallow', 23.3, 1.1, -30); return s;
    };
    const lit = scene(true), dark = scene(false), copy = (s, x0, y0, w, h, X, Y, k, m) => { for (let y = 0; y < h * k; y++) for (let x = 0; x < w * k; x++) { const o = ((y0 + Math.floor(y / k)) * s.wide + x0 + Math.floor(x / k)) * 3, c = [s.rgb[o], s.rgb[o + 1], s.rgb[o + 2]], q = m ? m.map(v => Math.max(0, v[0] * c[0] + v[1] * c[1] + v[2] * c[2])) : c; for (let n = 0; n < 3; n++) page[((Y + y) * W + X + x) * 3 + n] = q[n]; } };
    copy(lit, 0, 40, W, 220, 0, 0, 1); copy(dark, 0, 40, W, 220, 0, 220, 1); copy(lit, 0, 40, W, 220, 0, 440, 1, EYES.grey);
    copy(lit, 200, 130, 300, 135, 0, 664, 2); copy(lit, 480, 150, 540, 120, 600, 664, 2); copy(lit, 1030, 170, 490, 70, 0, 938, 2); copy(lit, 1545, 72, 375, 70, 1000, 938, 2);
    for (const [t, x, y] of [['Lit. The thread holds a Mob', 1.6, 0.15], ['Pings: here, Come, Wait, Help, Look; half as large in a boss fight', 6, 0.15], ['Dropped things: Still, Ticking, Chiming, Striking, Midnight, Thirteenth', 13, 0.15], ['Burning, Open', 19.4, 0.15], ['To a friend', 21.9, 0.15], ['No lamp near', 0.2, 2.9], ['Without colour', 0.2, 5.65], ['Twice as large', 0.2, 8.4]]) words.push([x * B, y * B, t, 12, '#efe8d8']);
    finish('small-group', words);
  },
  /** Natural timber: tops, slopes, steps, holes and undersides, where it meets silt and stone, and beside what players build from it. Lit, then with no lamp near. */
  timber() {
    const rows = ['ttttt..........tttt######', 'tttt............ttt######', '.tt..............tt.#####', '....................#####', '..........tt.............', '...................t.....', 'tttt..............ttt....', 'ttttt...tt.......ttttt...', 'ttttttttt.tttttttttttsss', 'sttttttttttttt.ttttttsss', 'ssstttt##ttttttttsstt####', 'sssss####tttttssssss#####', 'ssss######ttsssssss######'].map(r => r.slice(0, 24)), cut = 540, words = [];
    for (const bright of [true, false]) {
      const s = new Scene(rows, { inside: 4.5, slopes: [[4, 7, 'bl'], [17, 7, 'br'], [21, 7, 'bl']], lamps: bright ? [lamp(5, 3), lamp(13, 6), lamp(21, 4)] : [] });
      for (let y = 0; y < 3; y++) for (let x = 0; x < 3; x++) { s.piece('ground', `built-timber-${1 + (x + 2 * y) % 3}`, 12 + x, 8 - y, { brown: true }); if (y === 2) s.piece('ground', 'cap-timber', 12 + x, 6, { brown: true }); }
      s.soft(6.4, 7.2, 1.4, light(token.wick), 0.1); s.figure('wick', 6.4, 8, 1); s.figure('reed', 11, 8, 1);
      for (let y = 0; y < cut; y++) for (let x = 0; x < W * 3; x++) page[((bright ? 0 : cut) + y) * W * 3 + x] = s.rgb[(y + 300) * s.wide * 3 + x];
    }
    for (const [t, x, y] of [['Natural timber', 0.4, 0.3], ['Built from it', 12.6, 0.85], ['No lamp near', 0.4, 7.05]]) words.push([x * B, y * B, t, 14, '#efe8d8']);
    finish('timber-group', words);
  },
  /** What was returned and is shown again: lit, with no lamp near and without colour, then twice as large. */
  again() {
    const mob = mobs(), F = 3, own = { own: true }, map = ['........................', '........................', '........................', '########################'], words = [];
    const scene = bright => {
      const s = new Scene(map, { inside: 3, lamps: bright ? [3, 9, 15, 21].map(x => lamp(x, 0.6)) : [] }), pot = (x, k, turn) => { for (const [u, a] of [[-0.12, turn], [0.12, -turn]]) s.piece('hand', 'kettle-leg', x + u, F - 0.32, { turn: a, brown: true }); const t = { turn: k === 1 ? 4 : -4 }; s.piece('hand', 'kettle-' + k, x, F - 0.7, { brown: true, ...t }); s.piece('hand', 'kettle-eyes', x, F - 0.7, { ...own, ...t }); };
      [1, 2, 3, 4, 5].forEach(k => s.piece('small', 'ping-' + k, 0.2 + k, F, own)); [1, 2, 3, 4, 5].forEach(k => s.piece('small', 'ping-' + k, 5.6 + k * 0.6, F, { ...own, size: 0.5 }));
      ['felt', 'brass-bar', 'bell-pick'].forEach((name, n) => { const x = 10.2 + n; s.piece('icons', name, x, F - 0.28, { size: 0.55, brown: true }); s.piece('small', 'rarity-mark-' + (n + 1), x + 0.24, F - 0.62, own); });
      s.soft(14, 2.1, 1.4, light(token.wick), 0.1); s.figure('wick', 14, F, 1); pot(16.6, 1, 16); pot(18, 2, -12); mob(s, 'wick-snipper', 'usual', 19.8, F); mob(s, 'trundler', 'usual', 22.1, F); return s;
    };
    const lit = scene(true), dark = scene(false), copy = (s, x0, y0, w, h, X, Y, k, m) => { for (let y = 0; y < h * k; y++) for (let x = 0; x < w * k; x++) { const o = ((y0 + Math.floor(y / k)) * s.wide + x0 + Math.floor(x / k)) * 3, c = [s.rgb[o], s.rgb[o + 1], s.rgb[o + 2]], q = m ? m.map(v => Math.max(0, v[0] * c[0] + v[1] * c[1] + v[2] * c[2])) : c; for (let n = 0; n < 3; n++) page[((Y + y) * W + X + x) * 3 + n] = q[n]; } };
    copy(lit, 0, 40, W, 220, 0, 0, 1); copy(dark, 0, 40, W, 220, 0, 220, 1); copy(lit, 0, 40, W, 220, 0, 440, 1, EYES.grey);
    copy(lit, 50, 140, 700, 110, 0, 664, 2); copy(lit, 780, 170, 240, 80, 1420, 664, 2); copy(lit, 1240, 160, 480, 95, 0, 888, 2); copy(dark, 1240, 160, 478, 95, 964, 888, 2);
    for (const [t, x, y] of [['Pings: Here, Come, Wait, Help, Look; half as large in a boss fight', 0.8, 0.15], ['Ticking, Chiming, Striking', 10, 0.15], ["The Kettle's eyes, beside Mobs", 16, 0.15], ['No lamp near', 0.2, 2.9], ['Without colour', 0.2, 5.65], ['Twice as large', 0.2, 8.4]]) words.push([x * B, y * B, t, 12, '#efe8d8']);
    finish('again', words);
  },
  /** What a player must find quickly, for eyes that see colours differently: as it is, without colour, and for three kinds of colour blindness. */
  sight() {
    const words = [], ways = [['As it is', null], ['Without colour', EYES.grey], ['Without red (protan)', EYES.protan], ['Without green (deutan)', EYES.deutan], ['Without blue (tritan)', EYES.tritan]];
    for (const bright of [true, false]) {
      const s = new Scene(['............', '............', '............'].map((r, i) => i === 2 ? '############' : r), { lamps: bright ? [lamp(3, 0.5), lamp(9, 0.5)] : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more });
      [1, 2, 3].forEach(k => { put('popper', 0.2 + k * 0.9, 2); put('popper-light-' + k, 0.2 + k * 0.9, 2, { own: true }); }); put('lamp', 4, 2); put('lamp-light', 4, 2, { own: true }); put('lamp-mine', 4, 0.6, { own: true }); put('bed', 5.8, 2); put('lamp-mine', 5.8, 0.6, { own: true }); put('hook-arm-1', 7.5, 0.5); s.lay('Drawn/signs', 'hook', { x: 7.5, y: 0.5, size: 0.62 }); put('hook-arm-3', 8.6, 0.9); s.lay('Drawn/signs', 'hook', { x: 8.6, y: 0.9, size: 0.62 }); s.figure('wick', 10, 2, 1); s.figure('reed', 11.2, 2, -1);
      ways.forEach(([name, m], n) => { const y0 = n * 216; for (let y = 0; y < 208; y++) for (let x = 0; x < 960; x++) { const o = (Math.min(s.high - 1, y) * s.wide + x) * 3, c = [s.rgb[o], s.rgb[o + 1], s.rgb[o + 2]], q = m ? m.map(v => Math.max(0, v[0] * c[0] + v[1] * c[1] + v[2] * c[2])) : c; for (let k = 0; k < 3; k++) page[((y0 + y) * W + x + (bright ? 0 : 960)) * 3 + k] = q[k]; } if (bright) words.push([12, y0 + 200, name, 14, '#efe8d8']); });
    }
    finish('sight', words);
  },
  edges() {
    // For each kind: a top, a slope up and down, a step, a hole of one Block, an underside, and a piece that hangs free.
    const at = (k, soft) => ['............', '............', `..${k}.........`, `.${k}${k}${k}....${k}${k}..`, `${k}${k}${k}${k}${k}.${k}${k}${k}${k}${k}.`, `${k}${k}.${k}${k}.${k}${k}${k}${soft}${k}${k}`], kinds = [['#', 's', 'Stone, with silt in it'], ['s', 'd', 'Silt, with rubble in it'], ['d', 'd', 'Rubble'], ['h', '#', 'Hard stone, with stone in it'], ['b', '#', 'Brass ore, with stone in it'], ['f', 'h', 'Old wall, with hard stone in it']], words = [];
    kinds.forEach(([k, soft, name], n) => {
      const col = n % 2, row = Math.floor(n / 2), dark = false, s = new Scene(at(k, soft).slice(1), { inside: 5, slopes: [[1, 2, 'br'], [3, 2, 'bl'], [7, 2, 'br'], [10, 3, 'bl']], lamps: [spirit(2.6, 0.3), lamp(8.5, 0.5)] });
      if (n === 0) { s.soft(6.5, 2.2, 1.4, light(token.wick), 0.1); s.figure('wick', 6.5, 3, 1); } if (n === 3) s.figure('reed', 6.5, 3, -1);
      for (let j = 0; j < s.high; j++) for (let i = 0; i < s.wide; i++) { const f = 1; for (let q = 0; q < 3; q++) s.rgb[(j * s.wide + i) * 3 + q] *= f; }
      onto(s, col * 960, row * 360 - 40 + 0); words.push([col * 960 + 14, row * 360 + 4, name, 17, '#efe8d8']);
    });
    finish('edges', words);
  }
};
for (const name of process.argv.slice(2)) sheets[name]();
