// The contact sheets of step 1.
//   node docs/sandbox/look/step-1/show.mjs ground    all of group (a), put together
//   node docs/sandbox/look/step-1/show.mjs stands    group (b), first half, lit and unlit
//   node docs/sandbox/look/step-1/show.mjs edges     tops, slopes, steps and holes of each kind
import { join } from 'node:path';
import { readFileSync, rmSync, statSync } from 'node:fs';
import { readPng, toLinear } from '../../../design-system/tools/sheet.mjs';
import { say, token } from '../cave.mjs';
import { light } from '../brush.mjs';
import { write } from '../words.mjs';
import { screen, writePng } from './canvas.mjs';
import { GROUND as B, here } from './list.mjs';
import { LAMP_LIGHT, REED_LIGHT, Scene, WICK_LIGHT, lamp } from './scene.mjs';

const W = 1920, H = 1080, page = new Float32Array(W * H * 3);
/** Puts a scene on the page, with its upper left corner at x, y. */
const onto = (s, x, y) => { for (let j = 0; j < s.high && y + j < H; j++) for (let i = 0; i < s.wide && x + i < W; i++) for (let k = 0; k < 3; k++) page[((y + j) * W + x + i) * 3 + k] = s.rgb[(j * s.wide + i) * 3 + k]; };
function finish(name, words) {
  const picture = screen(page, W, H), plain = join(here, name + '-plain.png'), file = join(here, name + '.png'); writePng(plain, picture); measure(picture.data);
  write(plain, file, words); rmSync(plain); writePng(file, readPng(file)); say(`${name}.png, ${(statSync(file).size / 1048576).toFixed(2)} MB`);
}
/** The same distance as in check-colours.mjs: under 8 is the same colour to the eye. */
export function measure(data) {
  const lab = ([r, g, b]) => { const q = [Math.cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b), Math.cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b), Math.cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b)]; return [0.2104542553 * q[0] + 0.793617785 * q[1] - 0.0040720468 * q[2], 1.9779984951 * q[0] - 2.428592205 * q[1] + 0.4505937099 * q[2], 0.0259040371 * q[0] + 0.7827717662 * q[1] - 0.808675766 * q[2]]; };
  const table = Float32Array.from({ length: 256 }, (_, i) => toLinear(i / 255)), dangers = ['slam', 'sweep', 'toll', 'snare'].map(d => ({ d, m: lab(light(token['danger-' + d])), least: 1e9 })); let same = 0;
  for (let i = 0; i < data.length; i += 4) { const q = lab([table[data[i]], table[data[i + 1]], table[data[i + 2]]]); let bad = false; for (const g of dangers) { const f = 100 * Math.hypot(q[0] - g.m[0], q[1] - g.m[1], q[2] - g.m[2]); if (f < g.least) { g.least = f; g.at = [i / 4 % W, Math.floor(i / 4 / W)]; } if (f < 8) bad = true; } if (bad) same++; }
  console.log(`Pixels in the colour of a danger: ${same}. Closest: ` + dangers.map(g => `${g.d} ${g.least.toFixed(1)} at ${g.at}`).join(', '));
}

const sheets = {
  ground() {
    const rows = ['########sssshhhhhhhhffff', '###...............hhhhff', '##........   .......hhff', '#........     ......hhff', '.........     .......hff', '.........    .........hf', '..,,,,,................f', '..,,,,,................f', '..,,,,,...ddd..........f', 'ssssssssdddddd###......f', 'sssss####dbbd####......f', 'ss######bbbb#####......f', '######bb#####hhhiihhhhhf'];
    const s = new Scene(rows, { inside: 4.5, lamps: [lamp(4.5, 7.4, 8.5), lamp(11.4, 6.9, 7.5, REED_LIGHT, 0.95)] }), put = (n, x, y, more) => s.piece('ground', n, x, y, more), mark = (n, x, y, more) => s.piece('marks', n, x, y, more);
    // Large stones: only where all their Blocks are rubble.
    for (const q of JSON.parse(readFileSync(join(here, 'stones.json'), 'utf8'))) for (const i of [0, 16]) { const x = q.x + i, y = q.y; if (Array.from({ length: 12 }, (_, k) => k * Math.PI / 6).every(a => s.at(Math.floor(x + Math.cos(a) * (q.r - 0.06)), Math.floor(y + Math.sin(a) * (q.r - (Math.sin(a) < 0 ? 0.01 : 0.06)))) === 'd')) put('stone-large-' + q.picture, x, y); }
    // A house: roof of stone, one wall of timber with a window, one of brick over the open door.
    const build = (k, x, y, n, top) => { put(`built-${k}-${n}`, x, y + 1, { brown: k === 'timber' }); if (top) put('cap-' + k, x, y + 1); };
    for (let x = 1; x < 8; x++) build(['stone', 'stone', 'hard', 'stone', 'brick', 'brick', 'timber'][x - 1], x, 5, 1 + x % 3, true); build('timber', 1, 6, 1); build('glass', 1, 7, 1); build('timber', 1, 8, 2); build('brick', 7, 6, 1);
    ['left', 'middle', 'middle', 'right'].forEach((n, k) => put('platform-' + n, 18 + k, 11)); put('platform-single', 19, 8);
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
      const s = new Scene([',,,,,.......', ',,,,,.......', ',,,,,.......', '############', '############', '############', '############'], { inside: 3, lamps: bright ? [lamp(3, 0.8, 9, LAMP_LIGHT, 0.8), lamp(8.5, 0.8, 9, LAMP_LIGHT, 0.8)] : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more });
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
      const s = new Scene(rows, { inside: 3, lamps: bright ? [2, 8, 14, 20].flatMap(x => [lamp(x, 1.3, 9, LAMP_LIGHT, 0.62), lamp(x + 2, 5, 8, LAMP_LIGHT, 0.55)]) : [] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more }), own = (n, x, y) => put(n, x, y, { own: true }), hook = (x, y) => s.lay('Drawn/signs', 'hook', { x, y, size: 0.62 }), say = (text, x, y) => bright && words.push([x * B, y * B, text, 13, '#efe8d8']);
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
  edges() {
    // For each kind: a top, a slope up and down, a step, a hole of one Block, an underside, and a piece that hangs free.
    const at = (k, soft) => ['............', '............', `..${k}.........`, `.${k}${k}${k}....${k}${k}..`, `${k}${k}${k}${k}${k}.${k}${k}${k}${k}${k}.`, `${k}${k}.${k}${k}.${k}${k}${k}${soft}${k}${k}`], kinds = [['#', 's', 'Stone, with silt in it'], ['s', 'd', 'Silt, with rubble in it'], ['d', 'd', 'Rubble'], ['h', '#', 'Hard stone, with stone in it'], ['b', '#', 'Brass ore, with stone in it'], ['f', 'h', 'Old wall, with hard stone in it']], words = [];
    kinds.forEach(([k, soft, name], n) => {
      const col = n % 2, row = Math.floor(n / 2), dark = false, s = new Scene(at(k, soft).slice(1), { inside: 5, slopes: [[1, 2, 'br'], [3, 2, 'bl'], [7, 2, 'br'], [10, 3, 'bl']], lamps: [lamp(2.6, 0.3, 7.5, WICK_LIGHT), lamp(8.5, 0.5, 6.5)] });
      if (n === 0) { s.soft(6.5, 2.2, 1.4, light(token.wick), 0.1); s.figure('wick', 6.5, 3, 1); } if (n === 3) s.figure('reed', 6.5, 3, -1);
      for (let j = 0; j < s.high; j++) for (let i = 0; i < s.wide; i++) { const f = 1; for (let q = 0; q < 3; q++) s.rgb[(j * s.wide + i) * 3 + q] *= f; }
      onto(s, col * 960, row * 360 - 40 + 0); words.push([col * 960 + 14, row * 360 + 4, name, 17, '#efe8d8']);
    });
    finish('edges', words);
  }
};
for (const name of process.argv.slice(2)) sheets[name]();
