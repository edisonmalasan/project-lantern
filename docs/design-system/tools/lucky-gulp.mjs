// node docs/design-system/tools/lucky-gulp.mjs make | check
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, chain, lay, move, sized, thin } from './painted.mjs';
import { drawn, E, L, P, real } from './drawn.mjs';
import { coolWarm, dangers, minDanger66, nearestDanger } from './painted-light.mjs';
import { light } from './night-twin-view.mjs';
import { readPng, writePng } from './sheet.mjs';
import { bee, flightPose, lucky, wellPose } from '../art/lucky-gulp/motion.mjs';
import { proof } from './lucky-gulp-view.mjs';

const mode = process.argv[2], make = mode === 'make';
assert(make || mode === 'check', 'Use make or check');
const path = n => fileURLToPath(new URL('../' + n, import.meta.url));
const dir = path('art/lucky-gulp/'), dest = dir + 'lucky-gulp', ink = '#0b111b', pale = '#fff0db';
const per = 200, width = 408, height = 192;
const parts = [], page = new Picture(width, height);
const compose = (...ms) => ms.reduce(chain);

function clean(name) {
  const q = Picture.open(dir + name + '-1.png'), rgb = real(ink);
  assert.deepEqual([q.w, q.h], [1254, 1254]);
  for (let i = 0; i < q.p.length; i += 4) {
    const a = q.p[i + 3];
    if (a < .06) q.p.fill(0, i, i + 4);
    else if (a < .85) for (let c = 0; c < 3; c++) q.p[i + c] = a * rgb[c];
    else if (a > .95) for (let c = 0; c < 4; c++) q.p[i + c] /= a;
  }
  return q;
}

function add(name, x, y, q, hingeX, hingeY) {
  const part = { name, x, y, width: q.w, height: q.h, hingeX, hingeY };
  assert([x, y, q.w, q.h].every(v => v % 4 === 0));
  assert(x >= 4 && y >= 4 && x + q.w <= width - 4 && y + q.h <= height - 4);
  for (const p of parts) assert(x >= p.x + p.width + 4 || y >= p.y + p.height + 4 ||
    p.x >= x + q.w + 4 || p.y >= y + q.h + 4, 'Missing gap at ' + name);
  parts.push(part);
  lay(page, q, move(x, y));
}

// Half-alpha bounds, then the size of the paint without padding, then its pin in the padded rectangle.
function fit(src, name, box, x, y, w, h, hx, hy, cool = 0) {
  const [l, t, r, b] = box, q = new Picture(4 * Math.ceil(w / 4) + 8, 4 * Math.ceil(h / 4) + 8);
  lay(q, src, compose(move(4, 4), sized(w / (r - l), h / (b - t)), move(-l, -t)));
  coolWarm(q, cool);
  add(name, x, y, q, hx, hy);
}

function cut() {
  const gold = clean('lucky'), wild = clean('bee');
  fit(gold, 'gold', [34, 155, 628, 604], 4, 4, 140, 120, 74, 124, .10);
  fit(gold, 'well', [708, 68, 1178, 652], 156, 4, 88, 112, 48, 116);
  fit(gold, 'pail', [154, 746, 488, 1157], 4, 136, 26, 32, 17, 5);
  fit(gold, 'coin', [777, 790, 1108, 1130], 44, 136, 40, 40, 24, 24, .20);
  fit(wild, 'bee', [220, 176, 1064, 571], 96, 136, 76, 36, 42, 22, .08);
  fit(wild, 'fore', [49, 689, 603, 1124], 184, 136, 48, 38, 50, 40);
  fit(wild, 'hind', [779, 825, 1162, 1119], 256, 148, 36, 28, 38, 30);
  const cord = 'M6 5V27';
  add('rope', 304, 148, drawn(L(cord, ink, 6) + L(cord, '#d6bd7d', 2), 12, 32), 6, 5);

  // The ring marks the outside of the hurt disc. Keep the centre clear for the bee's stripes.
  const sweep = JSON.parse(readFileSync(path('tokens.json'))).color.tokens.find(t => t.name === 'danger-sweep').value.game;
  const ring = (r, col) => E(60, 60, r, r, col), hand = 'M103 60L124 60';
  const circle = drawn(ring(53, ink) + ring(49, sweep) + ring(43, pale) + ring(40, ink), 144, 120);
  thin(circle, (x, y) => Math.hypot(x - 60, y - 60) - 36);
  const pointer = drawn(L(hand, ink, 18) + L(hand, pale, 11) + L(hand, sweep, 6) +
    P('M110 44L139 60L110 76Z', ink) + P('M114 51L131 60L114 69Z', pale) + P('M116 55L126 60L116 65Z', sweep), 144, 120);
  lay(circle, pointer, move(0, 0));
  add('sting', 256, 4, circle, 60, 60);
  add('tick', 320, 148, drawn(E(12, 12, 8, 8, ink) + E(12, 12, 5, 5, pale), 24, 24), 12, 12);
}

function readBack() {
  const list = { name: 'lucky-gulp', pixelsPerUnit: per, width, height, parts };
  const motion = { lucky, bee };
  const png = page.bytes();
  if (make) {
    writeFileSync(dir + 'moves.json', JSON.stringify(motion, null, 2) + '\n');
    writeFileSync(dest + '.json', JSON.stringify(list, null, 2) + '\n');
    writePng(dest + '.png', png);
  }
  const saved = JSON.parse(readFileSync(dest + '.json')), image = readPng(dest + '.png');
  assert.deepEqual(saved, list, 'Stale Lucky Gulp list');
  assert.deepEqual(JSON.parse(readFileSync(dir + 'moves.json')), motion, 'Stale Lucky Gulp moves');
  assert(image.width === width && image.height === height && image.data.equals(png.data), 'Stale Lucky Gulp sheet');
  const sheet = Picture.open(dest + '.png'), cuts = {};
  for (const p of saved.parts) {
    const q = new Picture(p.width, p.height);
    lay(q, sheet, move(-p.x, -p.y));
    for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) {
      if (!x || !y || x === q.w - 1 || y === q.h - 1)
        assert(q.p[4 * (y * q.w + x) + 3] < .01, 'Tight crop on ' + p.name);
    }
    cuts[p.name] = { q, at: [p.hingeX, p.hingeY] };
  }
  return cuts;
}

function checks(cuts) {
  const read = n => readFileSync(path('../../game/Assets/Lantern/Rules/' + n + '.cs'), 'utf8');
  const values = (src, re) => src.match(re).slice(1).map(Number);
  const mob = read('Mob').split('new Mob(MobKind.LuckyGulp,')[1].split('))')[0], rule = read('Bee');
  assert.deepEqual(values(mob, /hit: (\d+), width: ([\d.]+)f, height: ([\d.]+)f/), [0, lucky.width, lucky.height]);
  assert.deepEqual(values(mob, /air: ([\d.]+)f, ground: ([\d.]+)f/), [lucky.air, lucky.ground]);
  assert.deepEqual(values(read('LuckyRun'), /HopsFor = (\d+), SinksFor = (\d+)[\s\S]*?MostCoins = (\d+)/),
    [lucky.hopsFor, lucky.sinksFor, lucky.mostCoins]);
  assert.deepEqual(values(rule, /EachHit = (\d+)[\s\S]*?Warning = ([\d.]+), Apart = ([\d.]+)/), [bee.count, bee.warning, bee.apart]);
  assert.deepEqual(values(rule, /speed: (\d+), far: (\d+), across: ([\d.]+)f/), [bee.speed, bee.far, bee.across]);
  const a = (q, x, y) => q.p[4 * (q.w * y + x) + 3];
  const { gold, well, sting } = cuts;
  assert.deepEqual(gold.at, [gold.q.w / 2, gold.q.h - 4]);
  const xs = [], ys = [];
  for (let y = 0; y < gold.q.h; y++) for (let x = 0; x < gold.q.w; x++)
    if (a(gold.q, x, y) >= .5) { xs.push(x); ys.push(y); }
  assert.deepEqual([Math.min(...xs), Math.max(...xs) + 1, Math.min(...ys), Math.max(...ys) + 1], [4, 4 + per * lucky.width, 4, gold.at[1]]);
  assert.equal(gold.at[1] - 4, per * lucky.height);
  assert(a(well.q, well.at[0] + lucky.pin[0], well.at[1] + lucky.pin[1]) > .95);
  for (const part of ['fore', 'hind', 'pail']) {
    const { q, at } = cuts[part];
    assert(a(q, ...at) > .5, part + ' pin outside paint');
  }
  for (const duration of [lucky.air, .56]) for (let i = 0; i <= 40; i++) {
    const t = i * duration / 40, p = wellPose('air', t, { duration });
    assert(Math.abs(p.angle - lucky.hang - i * 9) < 1e-6);
    assert(p.eyes.every(([x]) => x - 6 > p.well[0] + 44), 'Well crosses an eye');
  }
  const test = { from: [2, 3], to: [-1, 7], leaves: 1, flies: false };
  for (const [flies, time, d] of [[false, 2, 0], [true, .9, 0], [true, 1.5, 4], [true, 3, 8]]) {
    const p = flightPose({ ...test, flies }, time);
    assert(Math.hypot(p.x - 2 + .6 * d, p.y - 3 - .8 * d) < 1e-6 && p.flip === -1);
  }
  const [cx, cy] = sting.at;
  assert.equal(a(sting.q, cx, cy), 0);
  // Any wing angle. Its furthest painted point plus the offset of the shoulder must fit inside the ink.
  for (const side of ['fore', 'hind']) {
    const { q, at } = cuts[side];
    let reach = 0;
    for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++)
      if (a(q, x, y) >= .5) reach = Math.max(reach, Math.hypot(x + .5 - at[0], y + .5 - at[1]));
    assert(reach * bee.tucked + Math.hypot(...bee.shoulder) < 49, side + ' wing outside warning');
  }
  for (let i = 0; i < 360; i++) {
    const t = i * Math.PI / 180, r = per * bee.across / 2;
    assert(a(sting.q, Math.floor(cx + r * Math.cos(t)), Math.floor(cy + r * Math.sin(t))) > .98);
  }
  const c = 4 * (cy * sting.q.w + cx - 46);
  assert(dangers.sweep.every((v, k) => Math.abs(sting.q.p[c + k] - v) < .001), 'Wrong Sweep colour');
  const day = [[1, 1, 1]], levels = land => [false, true].flatMap(dim => Array.from({ length: 66 },
    (_, i) => light(land, dim, i % 11 / 10, Math.floor(i / 11) / 5)));
  const meadow = levels('meadow'), city = levels('city');
  for (const name of ['gold', 'well', 'pail', 'coin', 'rope', 'bee', 'fore', 'hind']) {
    const { q } = cuts[name];
    const tests = [nearestDanger(q, day), minDanger66(q), nearestDanger(q, meadow), nearestDanger(q, city)];
    console.log(name, 'source / 66 / Meadow / City:', tests.map(t => t.of + ' ' + t.best.toFixed(2)).join(' / '), 'fringe', tests[0].brightEdge);
    assert.equal(tests[0].brightEdge, 0);
    assert(tests.every(t => t.best >= 8), name + ' too close to danger');
  }
}

cut();
const cuts = readBack();
checks(cuts);
proof(cuts, make);
