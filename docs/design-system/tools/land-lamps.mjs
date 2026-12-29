// The lamps of the lands as they stand in the World, in the cells of the plain lamp.
//   node docs/design-system/tools/land-lamps.mjs          the sheet, its list and the proof picture
//   node docs/design-system/tools/land-lamps.mjs check    are they up to date, do feet and cells fit, are the outlines apart, does the paint keep away from the danger colours
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { pieces } from './land-lamp-parts.mjs';
import { Picture, chain, lay, move, sized } from './painted.mjs';
import { nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { background } from './trap-views.mjs';
import { save, spirit } from './side-ground-view.mjs';
import { worldLight } from './traps-step3.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const file = path('art/first-world/land-lamps'), stands = path('../sandbox/look/step-1/stands'), house = path('art/first-world/house-furniture');
const width = 480, height = 368;
const action = process.argv[2] ?? 'make'; assert(['make', 'check'].includes(action) && process.argv.length < 4, 'Use no word, or check');

/** Cells of a saved sheet, by name. */
function cells(from, names) {
  const sheet = Picture.open(from + '.png'), parts = JSON.parse(readFileSync(from + '.json')).parts;
  return new Map(names.map(name => { const p = parts.find(q => q.name === name), q = new Picture(p.width, p.height); lay(q, sheet, move(-p.x, -p.y)); return [name, { ...p, q }]; }));
}

function build() {
  const plain = cells(stands, ['lamp', 'lamp-light']), data = Buffer.alloc(width * height * 4), parts = [];
  for (const [i, { name, plain: as, ownLight, draw }] of pieces.entries()) {
    // Two rows: the lamps, and each one's light under it.
    const q = draw().bytes(), x = 4 + (i >> 1) * 120, y = 4 + i % 2 * 184, { hingeX, hingeY } = plain.get(as);
    for (let v = 0; v < q.height; v++) q.data.copy(data, ((y + v) * width + x) * 4, v * q.width * 4, (v + 1) * q.width * 4);
    parts.push({ name, x, y, width: q.width, height: q.height, hingeX, hingeY, ownLight });
  }
  return { png: { width, height, data }, list: { name: 'land-lamps', pixelsPerUnit: 160, width, height, parts } };
}

const made = build();
if (action === 'make') { writePng(file + '.png', made.png); writeFileSync(file + '.json', JSON.stringify(made.list, null, 2) + '\n'); }
assert.deepEqual(JSON.parse(readFileSync(file + '.json')), made.list, 'Rebuild the list');
assert(readPng(file + '.png').data.equals(made.png.data), 'Rebuild the sheet');

const all = new Map([...cells(stands, ['lamp', 'lamp-light']), ...cells(house, ['house-lamp', 'house-lamp-light']), ...cells(file, made.list.parts.map(p => p.name))]);
const names = ['lamp', 'house-lamp', 'turnip-lamp', 'cone-lamp', 'shade-lamp', 'cave-lamp'], B = 77;
if (action === 'make') proof();
check();

function check() {
  const wrong = [], need = (ok, words) => ok || wrong.push(words), lights = [];
  for (const dim of [false, true]) for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) lights.push(worldLight(dim, d / 10, l / 5));
  for (const p of made.list.parts) {
    const like = all.get(p.ownLight ? 'lamp-light' : 'lamp'), { q } = all.get(p.name), at = (x, y) => q.p[(y * q.w + x) * 4 + 3];
    need([p.width, p.height, p.hingeX, p.hingeY].join() === [like.width, like.height, like.hingeX, like.hingeY].join(), p.name + ' has another cell or foot than the plain one');
    need([p.x, p.y, p.width, p.height].every(v => v % 4 === 0), p.name + ' off the grid');
    for (let y = 0; y < q.h; y++) need(at(0, y) < .1 && at(q.w - 1, y) < .1, p.name + ' is cut off at the side');
    for (let x = 0; x < q.w; x++) need(at(x, 0) < .1, p.name + ' is cut off above');
    const solid = [q.w, q.h, -1, -1];
    for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (at(x, y) > .5) { solid[0] = Math.min(solid[0], x); solid[1] = Math.min(solid[1], y); solid[2] = Math.max(solid[2], x); solid[3] = Math.max(solid[3], y); }
    if (!p.ownLight) need(solid[3] === q.h - 1, p.name + ' does not stand on the floor');
    const sets = p.ownLight ? [[[1, 1, 1]]] : [[[1, 1, 1]], [[1 / 3, 1 / 3, 1 / 3]], [[1.21, .97, .73]], lights], found = sets.map(l => nearestDanger({ bytes: () => q.bytes() }, l));
    // Lit, as a player sees it: the light over the lamp.
    if (!p.ownLight) { const lit = new Picture(q.w, q.h); lay(lit, q, move(0, 0)); lay(lit, all.get(p.name + '-light').q, move(0, 0)); found.push(nearestDanger({ bytes: () => lit.bytes() }, [[1, 1, 1]])); }
    console.log(p.name.padEnd(18), `solid ${((solid[2] - solid[0] + 1) / 160).toFixed(2)} x ${((solid[3] - solid[1] + 1) / 160).toFixed(2)}`, found.map(r => r.best.toFixed(2) + ' ' + r.of).join(', '));
    found.forEach((r, k) => need(r.best >= (k < 3 && !p.ownLight ? 11 : 8), `${p.name} too near ${r.of}: ${r.best.toFixed(2)}`));
  }
  // Outlines alone, at the size of the game.
  const masks = names.map(name => { const { q } = all.get(name), s = q.smaller(0, 0, 54, 85, B / 160); return Uint8Array.from({ length: s.w * s.h }, (_, i) => s.p[i * 4 + 3] >= .5); });
  const pairs = masks.flatMap((m, i) => masks.slice(0, i).map((n, j) => { let any = 0, not = 0; m.forEach((v, k) => { any += v | n[k]; not += v ^ n[k]; }); return [not / any, names[i], names[j]]; })).sort((a, b) => a[0] - b[0]);
  console.log('Closest outlines at 77 px a Block:', pairs.slice(0, 3).map(([d, a, b]) => `${a} and ${b} ${(d * 100).toFixed(1)}%`).join(' · '));
  need(pairs[0][0] >= .25, 'Outlines too alike');
  assert(!wrong.length, [...new Set(wrong)].join('\n'));
}

function proof() {
  const words = { lamp: 'Plain', 'house-lamp': 'House', 'turnip-lamp': 'Turnip', 'cone-lamp': 'Cone', 'shade-lamp': 'Shade', 'cave-lamp': 'Cave' };
  const step = 2.75, first = 2.5, w = Math.round((first + step * names.length - .2) * B), floor = 160, h = 206, head = 56, large = 250, page = new Picture(w, head + 4 * h + large);
  const labels = [[19, 11, 'The lamps of the lands', 24, '#f3ead2'], [w - 415, 18, 'Out left, lit right    /    77 px per Block, below 160', 16, '#c8d4d6']];
  for (let i = 0; i < page.p.length; i += 4) page.p.set([.0035, .006, .011, 1], i);
  const put = (on, name, x, y, size, dark) => { const p = all.get(name); lay(on, p.q, chain(move(x, y), chain(sized(size / 160), move(-p.hingeX, -p.hingeY))), { dark: name.endsWith('-light') ? 1 : dark }); };
  const wall = Picture.open(path('../sandbox/look/step-1/ground-wall-built.png'));
  ['Bright', 'Dim', 'Grey at 1/3 light', 'In a timber room, by lamplight'].forEach((title, n) => {
    const night = n === 1 || n === 3, lit = names.map((_, i) => first + step * i + 1.1), one = background(w, h, floor, night, night ? lit : [-20]);
    const light = x => n === 3 ? worldLight(true, .15, .92) : worldLight(night, 1, night ? Math.max(0, 1 - Math.min(...lit.map(l => Math.abs(x - l))) / 8) : 0);
    if (n === 3) for (let y = 0; y < floor; y++) for (let x = 0; x < w; x++) { const c = [0, 0, 0, 0], l = light(0); wall.at((x * 80 / B) % (wall.w - 1) + .5, (y * 80 / B) % (wall.h - 1) + .5, c); for (let k = 0; k < 3; k++) one.p[(y * w + x) * 4 + k] = c[k] * l[k]; }
    names.forEach((name, i) => {
      const x = first + step * i; put(one, name, x * B, floor, B, light(x)); put(one, name, (x + 1.1) * B, floor, B, light(x + 1.1)); put(one, name + '-light', (x + 1.1) * B, floor, B);
      labels.push([(x + .55) * B, head + n * h + floor + 20, words[name], 15, '#dedccf', true]);
    });
    spirit(one, 'wick', .9 * B, floor, 'idle', night ? .3 : .075);
    if (n === 2) for (let i = 0; i < one.p.length; i += 4) one.p.fill((one.p[i] * .2126 + one.p[i + 1] * .7152 + one.p[i + 2] * .0722) / 3, i, i + 3);
    page.p.set(one.p, (head + n * h) * w * 4); labels.push([15, head + n * h + 9, title, 15, '#ffffff']);
  });
  // Large, and every outline as a black shape.
  const top = head + 4 * h, foot = top + 200, gap = w / (names.length + .1);
  names.forEach((name, i) => {
    const x = gap * (i + .32); put(page, name, x, foot, 160, 1); put(page, name + '-light', x, foot, 160);
    const { q, hingeX, hingeY } = all.get(name), flat = new Picture(q.w, q.h);
    for (let k = 0; k < q.p.length; k += 4) flat.p.set([.55 * q.p[k + 3], .6 * q.p[k + 3], .62 * q.p[k + 3], q.p[k + 3]], k);
    lay(page, flat, chain(move(x + gap * .46, foot), chain(sized(B / 160), move(-hingeX, -hingeY)))); labels.push([x + gap * .2, foot + 14, words[name], 15, '#dedccf', true]);
  });
  save(page, 'land-lamps', labels);
}
