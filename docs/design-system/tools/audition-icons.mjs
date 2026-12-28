// node docs/design-system/tools/audition-icons.mjs   (then first-world.mjs list and check)
import assert from 'node:assert/strict';
import { readFileSync, readdirSync, unlinkSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { lab, Picture } from './painted.mjs';
import { dangers } from './painted-light.mjs';
import { real } from './drawn.mjs';
import { readPng, toLinear, writePng } from './sheet.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..');
const originals = join(base, 'art/audition-icons'), sheet = join(base, 'art/first-world/icons-painted');
const deep = '#111c28', cell = 56, side = 44, columns = 7;
// Archive stem, saved ItemKind, saved number. The three Meadow names belong to the display only.
const items = [
  ['01-hedge-blade', 'StrayHand', 7],
  ['02-icicle', 'Icicle', 118],
  ['05-hazel-bow', 'Springbow', 26],
  ['07-snow-roller', 'SnowRoller', 112],
  ['09-dandelion-clock', 'PocketCandle', 27],
  ['13-walking-kettle', 'WalkingKettle', 28],
  ['40-popper', 'Popper', 48],
  ['45-rope-shot', 'RopeShot', 46],
  ['49-bell-pick', 'BellPick', 47],
  ['57-glowbud', 'Glowbud', 66],
  ['58-lampcap', 'Lampcap', 14],
  ['59-frost-mint', 'FrostMint', 98],
  ['61-workbench', 'Workbench', 24],
  ['62-forge', 'Forge2', 36],
];
const key = kind => kind.replace(/([a-z])([A-Z0-9])/g, '$1-$2').toLowerCase();

function pack() {
  const atlas = new Picture(columns * cell, Math.ceil(items.length / columns) * cell);
  const margin = (cell - side) / 2;
  const parts = items.map(([stem, kind], n) => {
    const original = Picture.open(join(originals, stem + '.png'));
    assert.deepEqual([original.w, original.h], [384, 384], stem);
    const { p } = original.smaller(0, 0, side, side, side / 384);
    const x = n % columns * cell, y = Math.floor(n / columns) * cell;
    // The mix is linear, so it also works on Picture's alpha-multiplied colours.
    for (let v = 0; v < side; v++) for (let u = 0; u < side; u++) {
      const i = (v * side + u) * 4, o = ((y + margin + v) * atlas.w + x + margin + u) * 4;
      const Y = .2126 * p[i] + .7152 * p[i + 1] + .0722 * p[i + 2];
      for (let k = 0; k < 3; k++) atlas.p[o + k] = .65 * (.70 * p[i + k] + .30 * Y);
      atlas.p[o + 3] = p[i + 3];
    }
    return { name: key(kind), x, y, width: cell, height: cell, hingeX: cell / 2, hingeY: cell / 2 };
  });
  return { atlas, list: { name: 'icons-painted', pixelsPerUnit: cell, width: atlas.w, height: atlas.h, parts } };
}

function onDeep(panel) {
  const bg = real(deep);
  for (let i = 0; i < panel.p.length; i += 4) {
    for (let k = 0; k < 3; k++) panel.p[i + k] += bg[k] * (1 - panel.p[i + 3]);
    panel.p[i + 3] = 1;
  }
  return panel;
}

// Check the saved PNG after a second 8-bit rounding on the bag backing, including every edge pixel.
const targets = Object.entries(dangers).map(([name, rgb]) => [name, lab(...rgb)]);
function nearest(panel, part) {
  let distance = Infinity, warning;
  for (let y = part.y; y < part.y + cell; y++) for (let x = part.x; x < part.x + cell; x++) {
    const i = (y * panel.width + x) * 4;
    const [l, a, b] = lab(...[0, 1, 2].map(k => toLinear(panel.data[i + k] / 255)));
    for (const [name, target] of targets) {
      const d = 100 * Math.hypot(l - target[0], a - target[1], b - target[2]);
      if (d < distance) { distance = d; warning = name; }
    }
  }
  assert(distance >= 8, part.name + ' too close to ' + warning + ' at ' + distance);
  return part.name + ' ' + warning + ' ' + distance.toFixed(2);
}

export function checkIcons(world) {
  assert.deepEqual(targets.map(([name]) => name).sort(), ['slam', 'snare', 'sweep', 'toll']);
  const list = JSON.parse(readFileSync(sheet + '.json'));
  const png = readPng(sheet + '.png');
  assert.deepEqual(readdirSync(originals).filter(n => n.endsWith('.png')).sort(), items.map(([stem]) => stem + '.png'));
  const rules = readFileSync(join(base, '../../game/Assets/Lantern/Rules/Item.cs'), 'utf8');
  for (const [, kind, id] of items)
    assert.match(rules, new RegExp('^\\s*' + kind + '\\s*=\\s*' + id + '\\s*,', 'm'));
  assert.equal(list.parts.length, 14);
  const rows = world.parts.filter(p => p.sheet === 'Drawn/icons-painted');
  assert.equal(rows.length, 14);
  for (const row of rows) {
    assert.equal(row.name, 'painted-icon-' + row.picture);
    assert.deepEqual([row.pass, row.ownLight, row.layerName, world.orders[row.layer]], [2, true, 'signs', 6]);
  }
  const expected = pack();
  assert.deepEqual(list, expected.list);
  assert.deepEqual(rows.map(p => p.picture), list.parts.map(p => p.name));
  assert.deepEqual([png.width, png.height], [392, 112]);
  assert(png.data.equals(expected.atlas.bytes().data), 'Rebuild icons-painted.png from the approved originals');
  // The audition rounded only the composite. The shipped PNG also rounds the transparent icon.
  for (const [name, picture] of [['Audition', expected.atlas], ['Bag PNG', Picture.open(sheet + '.png')]]) {
    const panel = onDeep(picture).bytes();
    console.log(name + ' on ' + deep + ' (OKLab x 100): ' + list.parts.map(p => nearest(panel, p)).join(', '));
  }
}

// Use the same cave and player scale as heads-sheet.mjs. Read the published cells back at 1:1.
async function proof() {
  const { Page, colour } = await import('./raster.mjs');
  const { real: scene, BLOCK, SIZE, FOUR, GROUND } = await import('./heads-grounds.mjs');
  const { write } = await import('../../sandbox/look/words.mjs');
  const Mask = createRequire(import.meta.url)('../art/mask-art.js');
  const panel = onDeep(Picture.open(sheet + '.png')).bytes();
  const { parts } = JSON.parse(readFileSync(sheet + '.json'));
  const width = 944, high = 232, step = high + 100, top = 52;
  const page = new Page(width, top + step * 2).cover(() => colour(deep));
  const cave = scene('cave', width, high);
  const words = [[22, 12, 'Bag and quick bar', 20, '#dae2dc'], [633, 16, '44 px in a 56 px place     /     77 px per Block', 14]];
  for (const [row, h] of [1, .45].entries()) {
    const y = top + row * step, box = [0, y, width, high];
    page.cover(cave, box);
    words.push([22, y + 10, row ? 'Last flame' : 'Full health', 15, '#c2cfd3']);
    FOUR.forEach((who, i) => {
      const x = (i + .5) * width / FOUR.length;
      page.draw(Mask.player({ who, h, glow: .3 }), { x, y: y + high - GROUND * BLOCK, scale: SIZE, box });
    });
    parts.forEach((part, i) => {
      const left = 28 + i * 64, down = y + high + 10;
      page.cover((u, v) => {
        const j = ((part.y + v) * panel.width + part.x + u) * 4;
        return panel.data.subarray(j, j + 3);
      }, [left, down, cell, cell]);
      words.push([left + cell / 2, down + cell, items[i][0].slice(0, 2), 13, '#91aab6', true]);
    });
  }
  const out = join(base, 'pictures/audition-icons.png'), plain = out + '.plain.png';
  writePng(plain, page.picture());
  try { write(plain, out, words); } finally { unlinkSync(plain); }
  writePng(out, readPng(out));
}

if (process.argv[1] && pathToFileURL(process.argv[1]).href === import.meta.url) {
  const { atlas, list } = pack();
  writePng(sheet + '.png', atlas.bytes());
  writeFileSync(sheet + '.json', JSON.stringify(list, null, 1) + '\n');
  await proof();
}
