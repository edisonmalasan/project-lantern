// Read the files a PC would receive. No Unity needed.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { readPng } from './sheet.mjs';
import { Picture } from './painted.mjs';
import { colours, draw, size } from './hill-ram.mjs';
import { minDanger66, nearestDanger, signal, dangers } from './painted-light.mjs';
import { readMob, mobLight, daylight, lamp } from './hill-ram-view.mjs';
import { DAY } from '../../sandbox/look/step-1/scene.mjs';
const id = process.argv[2] ?? 'hill-ram';
const { at, cuts, show } = readMob(id);
const { motions } = await import('./' + id + '-motion.mjs');

const file = ext => new URL('../art/' + id + '/' + id + ext, import.meta.url);
const list = JSON.parse(readFileSync(file('.json'))), sheet = readPng(file('.png'));
const names = new Set();
assert.equal(list.name, id);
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

console.log(names.size, 'parts,', list.width, 'x', list.height);
const atlas = Picture.open(file('.png'));
const raw = colours(atlas), warm = minDanger66(atlas);
console.log('Source', raw.least.toFixed(2), raw.of, 'day + lamp', warm.best.toFixed(2), warm.of);
assert(raw.bad === 0 && raw.pink >= 10 && warm.best >= 8);
// Only the two parachutes have pale, translucent filaments without an ink outline.
// Keep the fringe check on the stalks and every other cut. Reject pink spill even on fluff.
let filaments = 0;
if (id === 'dandelion-owlet') for (const name of ['seed-1', 'seed-2']) {
  const { data, width, height } = cuts[name].picture.bytes();
  for (let i = 0; i < data.length; i += 4) {
    if (data[i + 3] <= 10 || data[i + 3] >= 180 || data[i] + data[i+1] + data[i+2] <= 540) continue;
    assert(i / 4 / width < height / 2 && data[i+2] <= data[i+1], name + ' fringe');
    filaments++;
  }
}
assert.equal(warm.brightEdge, filaments, 'pale edge outside seed fluff');
const world = [];
for (const day of [DAY.bright, DAY.dim]) for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++)
  world.push(mobLight(day, d / 10, l / 5));
const lit = nearestDanger(atlas, world);
console.log('World light, Bright and Dim', lit.best.toFixed(2), lit.of);
assert(lit.best >= 8);

const motion = JSON.parse(readFileSync(file('-motion.json')));
assert(JSON.stringify(motion) === JSON.stringify(motions()), 'Rebuild the motion file');
assert.equal(motion.sheet, list.name);

assert.deepEqual(Object.keys(dangers).sort(), ['slam', 'snare', 'sweep', 'toll']);
const moves = Object.fromEntries(motion.moves.map(m => [m.name, m]));
assert.equal(Object.keys(moves).length, motion.moves.length);
const strike = id === 'hill-ram' ? 'rushes' : 'strikes';
if (id === 'hill-ram') {
  assert.equal(names.size, 24);
  assert.equal(motion.warningPart, 'horn');
  assert.equal(motion.danger, 'slam');
  assert.equal(Object.keys(moves).length, 10);
  assert(moves.hurt);
  assert(motion.wings.every(name => names.has(name)));
  const still = at('stands', 0);
  const [left, top, right, foot] = size(cuts, still, ['body', 'collar', 'head', 'front-lower', 'back-lower', 'horn']);
  assert(left >= -1.4 && right <= 1.4 && Math.abs(top + 2) <= .1 && Math.abs(foot) <= .02);
  assert(Math.abs(size(cuts, still)[1] + 3.5) <= .101, 'oak height');
  assert(Math.abs(size(cuts, still, ['horn'])[2] - 1.2) <= .1, 'standing horn tip');
  const early = at('warns', .1);
  assert.equal(early.filter(p => p.name.startsWith('bird-wings-')).length, 2);
  assert(early.find(p => p.name === 'head').turn < 5);
  assert(at('warns', .4).find(p => p.name === 'head').turn >= 34);
  const hoof = t => at('stamps', t).findLast(p => p.name === 'front-lower').y;
  assert(hoof(.5) < hoof(.64) - .14, 'forefoot must lift before the stamp');
  // Mob.cs and MobsThere.cs. Stamping is not yet a warning. A rush has no timer on the PC.
  for (const [name, seconds] of Object.entries({ stamps: 1, warns: .7, rests: 1.2, stunned: 2.4 })) {
    assert.equal(moves[name].seconds, seconds);
  }
  for (const name of ['lies', 'stands', 'walks', 'trots', 'rushes']) assert(moves[name].loop, name);
} else if (id === 'crowcoat') {
  assert.deepEqual([motion.warningPart, motion.danger], ['hayfork', 'sweep']);
  assert.deepEqual([moves.warns.seconds, moves.strikes.seconds, moves.rests.seconds], [.8, .2, 1.5]);
  assert(moves.thing && moves.stands && moves.walks.loop && moves.hurt && moves.beaten);
  assert.deepEqual(at('frozen', 0), at('frozen', .6));
  assert.deepEqual(at('warns', .8), at('strikes', 0));
  assert.deepEqual(at('strikes', .2).map(q => ({ ...q, hot: false })), at('rests', 0));
  const fork = t => size(cuts, at('strikes', t), ['hayfork']);
  for (const k of moves.strikes.keys) assert(fork(k.time)[3] <= .02, 'fork through ground');
  assert(fork(0)[1] < -2 && fork(.08)[2] >= 2.44 && fork(.2)[3] > -.22, 'fork must swing through the reach');
  for (const [hp, count] of [[30, 5], [20, 3], [10, 1]])
    assert.equal(at('walks', .1, hp).filter(p => p.name === 'crow-peek').length, count);
} else if (id === 'dandelion-owlet') {
  assert.deepEqual([motion.warningPart, motion.alsoWarns, motion.danger], ['claws', 'eye', 'slam']);
  assert.deepEqual([moves.warns.seconds, moves.rests.seconds, moves.bumped.seconds, moves.bare.seconds],
    [.7, 1.5, 2.5, 2.5]);
  assert(moves.sleeps && moves.circles.loop && moves.strikes.loop && moves.flees.loop && moves.beaten);
  for (const name of ['bare', 'flees']) {
    const frame = at(name, .1);
    assert(frame.some(q => q.name === 'bald-body'));
    assert(!frame.some(q => q.hot || q.name.startsWith('seed-') || q.name === 'full-head'));
  }
  const eye = t => at('warns', t).find(p => p.name === 'eye').sx;
  assert(eye(.7) > eye(0) * 1.2 && eye(.3) > eye(.1));
  assert.deepEqual(at('warns', .7), at('strikes', 0));
  assert(size(cuts, at('warns', 0), ['wing-up'])[1] > size(cuts, at('warns', .5), ['wing-up'])[1] + .3);
  assert(Math.abs(size(cuts, at('strikes', 0), ['claws'])[3]) < .045);
}
const used = new Set(motion.moves.flatMap(m => m.layers.map(q => q.name)).concat(motion.wings ?? []));
assert.deepEqual(names, used, 'unused cut or missing picture');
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
    assert.equal(k.warning, +['warns', strike].includes(m.name), m.name);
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
// signal after all the parts in front have covered it.
const mask = {};
for (const [name, cut] of Object.entries(cuts)) {
  const picture = new Picture(cut.picture.w, cut.picture.h), p = picture.p;
  for (let i = 0; i < p.length; i += 4) {
    p[i + 3] = cut.picture.p[i + 3];
    if (name === motion.warningPart) p[i] = p[i + 3];
    if (name === motion.alsoWarns) p[i + 1] = p[i + 3];
  }
  mask[name] = { ...cut, picture };
}
const wide = id === 'hill-ram' ? 300 : 420, high = 340;
const proof = new Picture(wide * 5, high * Math.ceil(motion.moves.length / 5));
for (const [i, m] of motion.moves.entries()) {
  const frame = at(m.name, m.seconds * .41).map(q => ({ ...q, hot: false }));
  show(proof, frame, { x: wide / 2 + .37 + wide * (i % 5), y: 325.62 + high * Math.floor(i / 5), flip: i % 2 > 0 });
}
const scaled = minDanger66(proof);
assert(scaled.best >= 8, JSON.stringify(scaled));
const scaledWorld = nearestDanger(proof, world);
assert(scaledWorld.best >= 8, JSON.stringify(scaledWorld));
console.log('At game size under World light', scaledWorld.best.toFixed(2), scaledWorld.of);
let fewest = Infinity, tested = 0;
for (const m of [moves.warns, moves[strike]]) {
  for (const [i, k] of m.keys.entries()) {
    const frame = at(m.name, k.time), cold = frame.map(q => ({ ...q, hot: false }));
    assert.equal(frame.filter(q => q.hot).length, id === 'hill-ram' ? 2 : motion.alsoWarns ? 3 : 1);
    for (const light of [daylight, lamp, [1/3, 1/3, 1/3]]) {
      const view = { x: wide / 2 + .35, y: id === 'hill-ram' ? 326.7 : 299.7, per: 77, flip: !!(i % 2), light };
      const [off, on, exposed] = Array.from({ length: 3 }, () => new Picture(wide, high));
      show(off, cold, view);
      show(on, frame, view);
      draw(exposed, mask, frame.map(q => ({ ...q, light: 1 })), { ...view, light: 1 });
      let solidSignal = 0, secondary = 0;
      for (let j = 0; j < on.p.length; j += 4) {
        assert.equal(on.p[j + 3], off.p[j + 3]);
        if (exposed.p[j + 1]) {
          if (on.p[j] - off.p[j] > .1 || off.p[j + 1] - on.p[j + 1] > .1) secondary++;
        } else if (!exposed.p[j]) {
          for (let c = j; c < j + 3; c++) assert.equal(on.p[c], off.p[c], 'warning outside part');
        } else if (dangers[motion.danger].every((v, c) => Math.abs(on.p[j + c] - v) < .01)) solidSignal++;
      }
      if (motion.alsoWarns) assert(secondary > 8, 'eye warning lost');
      assert(solidSignal > (id === 'hill-ram' ? 140 : 30), m.name + ' warning lost at ' + k.time + ', only ' + solidSignal);
      fewest = Math.min(fewest, solidSignal);
      tested++;
    }
  }
}
console.log('At 77 px/Block, ordinary paint', scaled.best.toFixed(2), scaled.of,
  'and at least', fewest, motion.danger, 'pixels in', tested, 'warning and attack samples. No spill.');
