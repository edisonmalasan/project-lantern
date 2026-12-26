// Read the files a PC would receive. No Unity needed.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { readPng } from './sheet.mjs';
import { Picture } from './painted.mjs';
import { colours } from './hill-ram.mjs';
import { minDanger66 } from './painted-light.mjs';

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
