// Check the actual packed PNG with the dimensions and colours of the step 2 cards.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { Picture, lab } from './painted.mjs';
import { dangers } from './painted-light.mjs';
import { real } from './drawn.mjs';
import { fromLinear, toLinear } from './sheet.mjs';

const base = new URL('../art/first-world/', import.meta.url);
const json = file => JSON.parse(readFileSync(new URL(file + '.json', base)));
export const rooms = ['door', 'light', 'table', 'chair', 'walls', 'back', 'size', 'safe'];
export const walls = ['stone', 'timber', 'brick', 'glass'];
export const deep = '#111c28', sky = '#7cc0e8'; // Long Meadow, top of the daylight sky
const reference = readFileSync(new URL('../../sandbox/machines-and-building.md', import.meta.url), 'utf8');
export const paints = [...reference.matchAll(/^\| (\d+) \| \*\*([^*]+)\*\* .*?`(#[0-9a-f]{6})`/gm)]
  .filter(([, n]) => +n <= 12 || +n >= 25).map(([, n, name, colour]) => ({ number: +n, name, colour }));

export function readUI() {
  const list = json('step-2-ui'), atlas = Picture.open(new URL('step-2-ui.png', base));
  const cuts = new Map(list.parts.map(p => [p.name, p]));
  function take(name, size) {
    const p = cuts.get(name);
    assert(p, 'Missing ' + name);
    return atlas.smaller(p.x, p.y, size, size, size / p.width);
  }
  return { atlas, list, take };
}

const targets = Object.entries(dangers).map(([name, rgb]) => [name, lab(...rgb)]);
const round = n => toLinear(Math.round(fromLinear(n) * 255) / 255);
function sweep(samples, background) {
  const [r, g, b] = real(background), seen = new Set();
  let nearest = Infinity, which;
  for (const [name, { p }] of samples) {
    for (let i = 0; i < p.length; i += 4) {
      const clear = 1 - p[i + 3];
      const rgb = [round(p[i] + r * clear), round(p[i+1] + g * clear), round(p[i+2] + b * clear)];
      const key = rgb.join(',');
      if (seen.has(key)) continue;
      seen.add(key);
      const [L, a, c] = lab(...rgb);
      for (const [danger, t] of targets) {
        const d = 100 * Math.hypot(L - t[0], a - t[1], c - t[2]);
        if (d < nearest) { nearest = d; which = name + ' vs ' + danger; }
      }
    }
  }
  console.log(background, nearest.toFixed(2), which);
  assert(nearest >= 8, 'too close to a danger');
}

// Compare flat alpha at the smallest display size, including full against broken copies.
function checkShapes(take) {
  const silhouettes = [];
  let closest = 1, pair;
  for (const suffix of ['', '-missing']) for (const room of rooms) {
    const name = 'room-' + room + suffix, q = take(name, 32);
    const mask = Uint8Array.from({ length: 32*32 }, (_, i) => q.p[i*4+3] >= .5);
    for (const [other, m] of silhouettes) {
      let union = 0, changes = 0;
      for (let i = 0; i < mask.length; i++) {
        union += mask[i] | m[i];
        changes += mask[i] ^ m[i];
      }
      if (changes / union < closest) { closest = changes / union; pair = [name, other]; }
    }
    silhouettes.push([name, mask]);
  }
  console.log('At 32 px, closest silhouettes differ across', (100 * closest).toFixed(1) + '% of their union:', ...pair);
  assert(closest >= .25, 'room silhouettes too similar');
}

// At 720p the face of a pot must still show both its exact listed colour and its own mark.
function checkPaint(take) {
  const marks = new Set();
  for (const { number, name, colour } of paints) {
    const { data, width } = take('paint-' + number, 37).bytes();
    const rgba = parseInt(colour.slice(1) + 'ff', 16);
    let flat = 0, pattern = '';
    for (let i = 0; i < data.length; i += 4) if (data.readUInt32BE(i) === rgba) flat++;
    assert(flat > 300, name + ' lost its colour');
    for (let y = 9; y <= 27; y++) for (let x = 9; x <= 27; x++) {
      const green = data[4*(width*y+x) + 1];
      pattern += (number === 12 || number === 27 ? green > 155 : green < 80) ? 'x' : '.';
    }
    assert(pattern.includes('x') && !marks.has(pattern), name + ' needs a distinct mark');
    marks.add(pattern);
  }
}

export function checkUI(world) {
  const { atlas, list, take } = readUI();
  assert.deepEqual(paints.map(c => c.number), [1,2,3,4,5,6,7,8,9,10,11,12,25,26,27]);
  assert.deepEqual([list.name, list.pixelsPerUnit, list.width, list.height], ['step-2-ui', 112, atlas.w, atlas.h]);
  assert.equal(list.parts.length, 36);
  const expected = new Map([
    ...rooms.flatMap(n => [['room-' + n, 48], ['room-' + n + '-missing', 48]]),
    ['event-umbrella', 78], ...paints.map(c => ['paint-' + c.number, 56]), ...walls.map(w => ['wall-' + w, 56])
  ]);
  const samples = [], occupied = new Uint8Array(atlas.w * atlas.h);
  for (const p of list.parts) {
    const size = expected.get(p.name);
    assert(size, p.name);
    expected.delete(p.name);
    assert.deepEqual([p.width, p.height, p.hingeX, p.hingeY], [size * 2, size * 2, size, size]);
    assert([p.x, p.y, atlas.w, atlas.h].every(n => n >= 0 && n % 4 === 0));
    assert(p.x + p.width <= atlas.w && p.y + p.height <= atlas.h);
    let full = 0;
    for (let y = 0; y < p.height; y++) for (let x = 0; x < p.width; x++) {
      const i = (p.y + y) * atlas.w + p.x + x;
      assert(!occupied[i]++, p.name + ' overlaps another cut');
      const alpha = atlas.p[i*4+3];
      if (alpha > .5) full++;
      if (!x || !y || x === p.width-1 || y === p.height-1) assert.equal(alpha, 0, p.name + ' clipped');
    }
    assert(full > 100, p.name + ' empty');
    for (const n of [size, Math.round(size * 2/3)]) samples.push([p.name + '@' + n, take(p.name, n)]);
  }
  assert.equal(expected.size, 0);
  samples.push(['sheet', atlas]);
  for (const bg of [deep, sky, '#f1f4d8']) sweep(samples, bg);
  checkShapes(take);
  checkPaint(take);
  if (world) {
    const rows = world.parts.filter(p => p.sheet === 'Drawn/step-2-ui');
    assert.deepEqual(rows.map(p => p.picture), list.parts.map(p => p.name));
    for (const p of rows) assert.deepEqual([p.pass, p.ownLight, p.layerName, world.orders[p.layer]], [1, true, 'signs', 6]);
  }
}
