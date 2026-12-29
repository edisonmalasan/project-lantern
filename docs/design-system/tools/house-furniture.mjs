// Nobody Home's six pieces of furniture, on one page in the cells of the plain ones.
//   node docs/design-system/tools/house-furniture.mjs          the sheet, its list and the proof picture
//   node docs/design-system/tools/house-furniture.mjs check    are they up to date, do feet and cells fit the plain pieces, does the paint keep away from the danger colours
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { pieces } from './house-parts.mjs';
import { Picture, chain, lay, move, sized } from './painted.mjs';
import { nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { background } from './trap-views.mjs';
import { save, spirit, stamp } from './side-ground-view.mjs';
import { worldLight } from './traps-step3.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const file = path('art/first-world/house-furniture'), stands = path('../sandbox/look/step-1/stands');
const plain = new Map(JSON.parse(readFileSync(stands + '.json')).parts.map(p => [p.name, p]));
const width = 1024, height = 512, B = 77;
const AT = { 'house-door-shut': [4, 4], 'house-door-open': [104, 4], 'house-table': [284, 4], 'house-bed': [284, 152], 'house-chest-1': [628, 4], 'house-chest-2': [808, 4], 'house-chest-3': [628, 184], 'house-chair': [808, 184], 'house-lamp': [4, 332], 'house-lamp-light': [104 + 16, 332] };

function build() {
  const data = Buffer.alloc(width * height * 4), parts = [], cells = new Map();
  for (const { name, plain: as, ownLight, draw } of pieces) {
    const q = draw().bytes(), [x, y] = AT[name], { hingeX, hingeY } = plain.get(as);
    for (let v = 0; v < q.height; v++) q.data.copy(data, ((y + v) * width + x) * 4, v * q.width * 4, (v + 1) * q.width * 4);
    parts.push({ name, x, y, width: q.width, height: q.height, hingeX, hingeY, ownLight }); cells.set(name, q);
  }
  return { png: { width, height, data }, list: { name: 'house-furniture', pixelsPerUnit: 160, width, height, parts }, cells };
}

/** The solid pixels of a cell: left, top, right, bottom. */
function bounds({ width: w, height: h, data }, x0 = 0, y0 = 0, cw = w, ch = h) {
  const b = [cw, ch, -1, -1];
  for (let y = 0; y < ch; y++) for (let x = 0; x < cw; x++) if (data[((y + y0) * w + x + x0) * 4 + 3] > 127) { b[0] = Math.min(b[0], x); b[1] = Math.min(b[1], y); b[2] = Math.max(b[2], x); b[3] = Math.max(b[3], y); }
  return b;
}

function check({ png, list, cells }) {
  assert.deepEqual(JSON.parse(readFileSync(file + '.json')), list, 'Rebuild the list');
  const saved = readPng(file + '.png'); assert(saved.width === width && saved.height === height && saved.data.equals(png.data), 'Rebuild the sheet');
  const old = readPng(stands + '.png'), lamp = [1.21, .97, .73], world = [];
  for (const dim of [false, true]) for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) world.push(worldLight(dim, d / 10, l / 5));
  const least = [Infinity, Infinity, Infinity, Infinity], where = [];
  for (const [i, p] of list.parts.entries()) {
    const like = plain.get(pieces[i].plain), q = cells.get(p.name);
    assert.deepEqual([p.width, p.height, p.hingeX, p.hingeY], [like.width, like.height, like.hingeX, like.hingeY], p.name + ' has another cell or foot than ' + like.name);
    assert([p.x, p.y, p.width, p.height].every(v => v % 4 === 0) && p.x + p.width <= width - 4 && p.y + p.height <= height - 4, p.name + ' off the grid');
    for (const o of list.parts) assert(o === p || o.x >= p.x + p.width + 4 || p.x >= o.x + o.width + 4 || o.y >= p.y + p.height + 4 || p.y >= o.y + o.height + 4, p.name + ' lies too near ' + o.name);
    // Nothing is cut off at the sides. The floor cuts the feet, and the shut door fills its doorway.
    for (let y = 0; y < p.height; y++) for (const x of [0, p.width - 1]) assert(q.data[(y * p.width + x) * 4 + 3] < 26, p.name + ' is cut off at the side, row ' + y);
    if (p.name !== 'house-door-shut') for (let x = 0; x < p.width; x++) assert(q.data[x * 4 + 3] < 26, p.name + ' is cut off above');
    const own = bounds(q), theirs = bounds(old, like.x, like.y, like.width, like.height);
    if (!p.ownLight) assert(own[3] === p.height - 1, p.name + ' does not stand on the floor');
    if (p.name === 'house-door-shut') assert(own[1] === 0, 'A gap over the shut door');
    if (p.name === 'house-table') assert(Math.abs(own[1] - theirs[1]) <= 3, 'Another height to stand on');
    const wide = v => (v[2] - v[0] + 1) / 160, high = v => (v[3] - v[1] + 1) / 160;
    const results = [[[1, 1, 1]], [[1 / 3, 1 / 3, 1 / 3]], [lamp], world].map(l => nearestDanger({ bytes: () => q }, p.ownLight ? [[1, 1, 1]] : l));
    console.log(p.name.padEnd(17), `solid ${wide(own).toFixed(2)} x ${high(own).toFixed(2)}, plain ${wide(theirs).toFixed(2)} x ${high(theirs).toFixed(2)}`.padEnd(42), results.map(r => r.best.toFixed(2) + ' ' + r.of).join(', '));
    results.forEach(({ best, of }, k) => { if (best < least[k]) { least[k] = best; where[k] = `${p.name} to ${of}`; } assert(best >= (k < 3 && !p.ownLight ? 11 : 8), `${p.name} too near ${of} (${best.toFixed(2)}) in light ${k}`); });
  }
  console.log('Nearest to a danger: ' + ['full light', 'a third', 'under a lamp', 'all 132 lights'].map((n, i) => `${n} ${least[i].toFixed(2)} (${where[i]})`).join('; '));
}

/** Plain and House in turn on one floor, read from the saved sheet with the pivots of its list. */
function proof() {
  const sheet = Picture.open(file + '.png'), list = JSON.parse(readFileSync(file + '.json')), parts = new Map(), wall = Picture.open(path('../sandbox/look/step-1/ground-wall-built.png'));
  for (const p of list.parts) { const q = new Picture(p.width, p.height); lay(q, sheet, move(-p.x, -p.y)); parts.set(p.name, { ...p, q }); }
  // The middle of the plain one, how far on the House one stands, the words, the picture.
  const row = [[1.75, .85, 'Door, shut', 'door-shut'], [3.95, 1.1, 'Door, open', 'door-open'], [7, 2.2, 'Table', 'table'], [10.9, 1, 'Chair', 'chair'], [13.7, 2.3, 'Bed', 'bed'], [17.9, 1.25, 'Chest, shut', 'chest-1'], [20.6, 1.25, 'Chest, open', 'chest-2'], [23.3, 1.25, 'Chest, empty', 'chest-3'], [25.9, .95, 'Lamp, out', 'lamp'], [28, 1.05, 'Lamp, lit', 'lamp', 'lamp-light']];
  const w = Math.round(31 * B), floor = 226, h = 276, head = 56, all = new Picture(w, head + 4 * h), labels = [[19, 11, 'House furniture beside the plain', 24, '#f3ead2'], [w - 420, 18, 'Plain left, House right    /    77 px per Block', 16, '#c8d4d6']];
  for (let i = 0; i < all.p.length; i += 4) all.p.set([.0035, .006, .011, 1], i);
  ['Bright', 'Dim', 'Grey at 1/3 light', 'In a timber room, by lamplight'].forEach((title, n) => {
    const night = n === 1 || n === 3, lamps = [28, 29.05], page = background(w, h, floor, night, night ? lamps : [-20]);
    const near = x => Math.max(0, 1 - Math.min(...lamps.map(l => Math.abs(x - l))) / 8), light = x => n === 3 ? worldLight(true, .15, .92) : worldLight(night, 1, night ? near(x) : 0);
    if (n === 3) for (let y = 0; y < floor; y++) for (let x = 0; x < w; x++) { const c = [0, 0, 0, 0], l = light(0); wall.at((x * 80 / B) % (wall.w - 1) + .5, (y * 80 / B) % (wall.h - 1) + .5, c); for (let k = 0; k < 3; k++) page.p[(y * w + x) * 4 + k] = c[k] * l[k]; }
    const house = (name, x) => { const p = parts.get('house-' + name); lay(page, p.q, chain(move(x * B, floor), chain(sized(B / 160), move(-p.hingeX, -p.hingeY))), { dark: p.ownLight ? 1 : light(x) }); };
    for (const [x, on, words, ...names] of row) { for (const name of names) { stamp(page, name, x * B, floor, name.endsWith('light') ? 1 : light(x)); house(name, x + on); } labels.push([(x + on / 2) * B, head + n * h + floor + 20, words, 15, '#dedccf', true]); }
    spirit(page, 'wick', .6 * B, floor, 'idle', night ? .3 : .075); spirit(page, 'reed', 30.3 * B, floor, 'idle', night ? .3 : .075);
    if (n === 2) for (let i = 0; i < page.p.length; i += 4) page.p.fill((page.p[i] * .2126 + page.p[i + 1] * .7152 + page.p[i + 2] * .0722) / 3, i, i + 3);
    all.p.set(page.p, (head + n * h) * w * 4); labels.push([15, head + n * h + 9, title, 15, '#ffffff']);
  });
  save(all, 'house-furniture', labels);
}

const action = process.argv[2] ?? 'make'; assert(['make', 'check'].includes(action), 'Use no word, or check');
const made = build();
if (action === 'make') { writePng(file + '.png', made.png); writeFileSync(file + '.json', JSON.stringify(made.list, null, 2) + '\n'); proof(); }
check(made);
