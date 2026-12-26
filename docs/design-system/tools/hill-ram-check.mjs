// Read the files a PC would receive. No Unity needed.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { readPng } from './sheet.mjs';
import { Picture } from './painted.mjs';
import { colours, draw } from './hill-ram.mjs';
import { minDanger66, signal, dangers } from './painted-light.mjs';
import { at, cuts, show } from './hill-ram-view.mjs';
import { motions } from './hill-ram-motion.mjs';

const file = ext => new URL('../art/hill-ram/hill-ram' + ext, import.meta.url);
const list = JSON.parse(readFileSync(file('.json'))), sheet = readPng(file('.png'));
const names = new Set();
assert.equal(list.name, 'hill-ram');
assert.equal(list.pixelsPerUnit, 160);
for (const side of ['width', 'height']) {
  assert.equal(sheet[side], list[side]);
  assert.equal(sheet[side] % 4, 0);
}
const occupied = new Uint8Array(sheet.width * sheet.height);
for (const { name, x, y, width, height, hingeX, hingeY } of list.parts) {
  assert(!names.has(name), name);
  names.add(name);
  assert([x, y, width, height].every(Number.isInteger) && x >= 0 && y >= 0 &&
    x + width <= sheet.width && y + height <= sheet.height, name);
  assert(hingeX >= 0 && hingeX <= width && hingeY >= 0 && hingeY <= height, name);
  let solid = 0;
  for (let j = 0; j < height; j++) for (let i = 0; i < width; i++) {
    const p = (y + j) * sheet.width + x + i, alpha = sheet.data[p * 4 + 3];
    assert(!occupied[p], name + ' overlaps another cut');
    occupied[p] = 1;
    if (alpha >= 128) solid++;
    if (!i || !j || i === width - 1 || j === height - 1) assert.equal(alpha, 0, name + ' clipped');
  }
  assert(solid, name + ' empty');
}
assert.equal(names.size, 24);
console.log(names.size, 'parts,', list.width, 'x', list.height);
const atlas = Picture.open(file('.png'));
const raw = colours(atlas), warm = minDanger66(atlas);
console.log('Source', raw.least.toFixed(2), raw.of, 'day + lamp', warm.best.toFixed(2), warm.of);
assert(raw.bad === 0 && raw.pink >= 10 && warm.best >= 8 && warm.brightEdge === 0);

const motion = JSON.parse(readFileSync(file('-motion.json')));
assert(JSON.stringify(motion) === JSON.stringify(motions()), 'Rebuild the motion file');
assert.equal(motion.sheet, list.name);
assert.equal(motion.warningPart, 'horn');
assert.equal(motion.danger, 'slam');
assert.deepEqual(Object.keys(dangers).sort(), ['slam', 'snare', 'sweep', 'toll']);
const moves = Object.fromEntries(motion.moves.map(m => [m.name, m]));
// Mob.cs and MobsThere.cs. Stamping is not yet a warning. A rush has no timer on the PC.
for (const [name, seconds] of Object.entries({ stamps: 1, warns: .7, rests: 1.2, stunned: 2.4 })) {
  assert.equal(moves[name].seconds, seconds);
}
for (const name of ['lies', 'stands', 'walks', 'trots', 'rushes']) assert(moves[name].loop, name);
for (const m of motion.moves) {
  assert.equal(m.keys[0].time, 0);
  assert.equal(m.keys.at(-1).time, m.seconds);
  for (const layer of m.layers) {
    assert(names.has(layer.name), layer.name);
    assert(layer.sx && layer.sy && layer.light > 0, layer.name);
  }
  for (const [i, k] of m.keys.entries()) {
    assert(!i || k.time > m.keys[i - 1].time, m.name);
    assert(k.pose.length === 3 * m.layers.length && k.pose.every(Number.isFinite), m.name);
    assert.equal(k.warning, +['warns', 'rushes'].includes(m.name), m.name);
  }
  if (m.loop) assert.deepEqual(m.keys.at(-1).pose, m.keys[0].pose, m.name + ' jumps at seam');
}

// A dark outline at half coverage, a plane, and the empty hole in the spiral.
const sample = new Picture(3, 1);
sample.p.set([.003, .004, .006, .5, .1, .08, .05, 1, 0, 0, 0, 0]);
for (const light of [[1, 1, 1], [1.12, .86, .52], [0, 0, 0]]) {
  const hot = signal(sample, light, dangers.slam);
  for (let i = 0; i < 3; i++) {
    assert.equal(hot.p[i], Math.fround(sample.p[i] * light[i]));
    assert.equal(hot.p[4 + i], Math.fround(dangers.slam[i]));
  }
  assert.equal(hot.p[3], .5);
  assert.deepEqual([...hot.p.slice(7)], [1, 0, 0, 0, 0]);
}

// At game size, compare the same pose twice. White on black measures the exposed
// horns after all the parts in front (especially the turf) have covered them.
const mask = {};
for (const [name, cut] of Object.entries(cuts)) {
  const picture = new Picture(cut.picture.w, cut.picture.h), p = picture.p;
  for (let i = 0; i < p.length; i += 4) {
    p[i + 3] = cut.picture.p[i + 3];
    if (name === 'horn') p[i] = p[i + 3];
  }
  mask[name] = { ...cut, picture };
}
const proof = new Picture(300 * 5, 340 * 2);
for (const [i, m] of motion.moves.entries()) {
  const frame = at(m.name, m.seconds * .41).map(q => ({ ...q, hot: false }));
  show(proof, frame, { x: 150.37 + 300 * (i % 5), y: 325.62 + 340 * Math.floor(i / 5), flip: i % 2 > 0 });
}
const scaled = minDanger66(proof);
assert(scaled.best >= 8, JSON.stringify(scaled));
let fewest = Infinity, tested = 0;
for (const m of [moves.warns, moves.rushes]) {
  for (const [i, k] of m.keys.entries()) {
    const frame = at(m.name, k.time), cold = frame.map(q => ({ ...q, hot: false }));
    assert.equal(frame.filter(q => q.hot).length, 2);
    for (const light of [[1, 1, 1], [1.12, .86, .52], [1/3, 1/3, 1/3]]) {
      const view = { x: 150.35, y: 326.7, per: 77, flip: !!(i % 2), light };
      const [off, on, exposed] = Array.from({ length: 3 }, () => new Picture(300, 340));
      show(off, cold, view);
      show(on, frame, view);
      draw(exposed, mask, frame.map(q => ({ ...q, light: 1 })), { ...view, light: 1 });
      let red = 0;
      for (let j = 0; j < on.p.length; j += 4) {
        assert.equal(on.p[j + 3], off.p[j + 3]);
        if (!exposed.p[j]) {
          for (let c = j; c < j + 3; c++) assert.equal(on.p[c], off.p[c], 'warning outside horn');
        } else if (dangers.slam.every((v, c) => Math.abs(on.p[j + c] - v) < .01)) red++;
      }
      assert(red > 140, m.name + ' warning lost at ' + k.time);
      fewest = Math.min(fewest, red);
      tested++;
    }
  }
}
console.log('At 77 px/Block, ordinary paint', scaled.best.toFixed(2), scaled.of,
  'and at least', fewest, 'Slam pixels in', tested, 'warning and rush samples. No spill.');
