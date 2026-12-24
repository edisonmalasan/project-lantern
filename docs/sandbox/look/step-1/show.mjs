// The contact sheets of step 1.
//   node docs/sandbox/look/step-1/show.mjs kinds     the new grounds beside stone and brass, lit and unlit
import { join } from 'node:path';
import { rmSync, statSync } from 'node:fs';
import { readPng, toLinear } from '../../../design-system/tools/sheet.mjs';
import { say, token } from '../cave.mjs';
import { light } from '../brush.mjs';
import { write } from '../words.mjs';
import { screen, writePng } from './canvas.mjs';
import { GROUND as B, here } from './list.mjs';
import { REED_LIGHT, Scene, WICK_LIGHT, lamp } from './scene.mjs';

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
  },
  kinds() {
    const rows = ['........................', '........................', 's#######hhhhhhhhhhffffff', 'ss##bb##hhhiiihhhhffffff', 'ss#bbb##hhhhiiihhhffffff', 'sss#b###hhhhhhihhhffffff'], tops = [0, 1].map(dark => {
      const s = new Scene(rows, { inside: 6, lamps: dark ? [] : [lamp(1.8, 0.7, 7.5, WICK_LIGHT), lamp(8.4, 0.5, 8), lamp(15.4, 0.6, 8.5), lamp(21.6, 0.8, 7.5, REED_LIGHT)] });       s.soft(1.8, 1.12, 1.5, light(token.wick), 0.12); s.figure('wick', 1.8, 2, 1); s.soft(21.6, 1.05, 1, light(token.reed), 0.07); s.figure('reed', 21.6, 2, -1); return s;
    });
    tops.forEach((s, n) => onto(s, 0, 60 + n * 540));
    const names = [[45, 'Silt'], [170, 'Stone'], [400, 'Brass ore in stone'], [720, 'Hard stone'], [1000, 'Cold iron ore in hard stone'], [1660, 'Old wall: nobody can dig it']];
    finish('kinds', [0, 1].flatMap(n => [...names.map(([x, t]) => [x, 33 + n * 540, t, 18, '#efe8d8', true]), [20, 5 + n * 540, n ? 'The same with no lamp near' : 'In the light of four lamps, 80 pixels for a Block, as in the game at 1920 x 1080', 18]]));
  }
};
for (const name of process.argv.slice(2)) sheets[name]();
