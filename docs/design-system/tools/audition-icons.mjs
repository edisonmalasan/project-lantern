// node docs/design-system/tools/audition-icons.mjs   (then first-world.mjs list and check)
import assert from 'node:assert/strict';
import { readFileSync, readdirSync, unlinkSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { lab, Picture } from './painted.mjs';
import { dangers } from './painted-light.mjs';
import { P, E, L, out, drawn, real } from './drawn.mjs';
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

// Flat two-fill + crisp dark-ink vector drawings in a 44 x 44 box, matched to step-2-ui.mjs and style.md.
const ink = '#0b111b';
const shape = (d, colour, w = 2.0) => P(d, colour, out(w));
const rim = (d, colour, w) => L(d, ink, w + 3.2) + L(d, colour, w);

const brass = '#b5995b', brassDk = '#7c653a', brassLt = '#d8cb98';
const wood = '#a37e55', woodDk = '#6c4f35', woodLt = '#c4a277';
const iron = '#3c4b57', ironDk = '#232e38', steel = '#93abb4', steelDk = '#576d77';
const capBlue = '#3e5e8c', capDk = '#273c5e', gill = '#cbb776', gillDk = '#8d7843', stem = '#b8a989', stemDk = '#86785d';
const leaf = '#5a7e45', leafDk = '#37522c', leafLt = '#82a35d';
const iceLt = '#9cc0cf', iceMid = '#618ba8', iceDk = '#3c5a78', snow = '#c9d5dc', snowSh = '#8fa4b3';
const mint = '#4c8882', mintDk = '#2e5c5b', frost = '#b6d5d6', ivory = '#dfd9c6', cream = '#c9c4b2', creamSh = '#8a959c';

const drawings = {
  'stray-hand': [
    shape('M6 38C5 34 8 31 11 32L13 36C12 39 8 40 6 38Z', brass, 1.8),
    shape('M8 31L13 36L16 33L11 28Z', woodDk, 1.8),
    rim('M13 31L17 27', wood, 3.2),
    shape('M11 23Q15 26 17 24L14 19Q16 14 21 15L20 11Q24 7 29 9L29 6Q35 5 39 5C39 11 37 16 34 18L36 20Q34 25 29 25L31 28Q27 32 22 30L20 35Q17 32 18 28L13 27Z', leaf, 1.9),
    P('M18 26L38 6C38 11 36 16 33 18L35 20Q33 24 28 24L30 27Q26 31 22 29L19 33Q18 29 18 26Z', leafDk),
    L('M15 28L36 8M23 20L24 14M27 16L31 19M20 23L26 25', brassLt, 1.6),
    L('M12 24Q16 26 19 31', brass, 1.8),
  ].join(''),

  'icicle': [
    shape('M6 38L9 32L13 36Z', iceLt, 1.7),
    rim('M11 33L19 25', iceDk, 4.2),
    L('M12 29L16 33M15 26L19 30', iceMid, 1.4),
    shape('M18 20L24 14L27 11L38 5L33 17L30 20L27 25L22 26Z', iceMid, 1.9),
    P('M19 21L27 11L37 6L26 19Z', iceLt),
    L('M22 21L35 8M25 13L29 17', ivory, 1.2),
    shape('M14 20Q16 17 20 20L25 25Q26 29 22 29L15 24Z', snow, 1.8),
    P('M18 24L24 26Q25 29 22 29L16 25Z', snowSh),
  ].join(''),

  'springbow': [
    L('M11 37L37 10', brassLt, 1.5),
    rim('M10 38C6 31 8 22 15 19C18 17 15 12 19 8C23 4 31 5 37 10', leaf, 2.8),
    L('M10 33C9 27 11 22 16 19C19 16 17 11 21 8', leafLt, 1.2),
    shape('M12 18L17 15L20 19L15 22Z', brass, 1.6),
    shape('M36 9L41 5L39 11ZM37 11L41 13L36 14Z', leaf, 1.3),
    shape('M9 34L4 32L7 37ZM10 37L5 39L10 40Z', leaf, 1.3),
    shape('M15 13L10 11L13 16Z', leafLt, 1.2),
  ].join(''),

  'snow-roller': [
    shape('M9 28L16 30L13 39H6L7 33Z', wood, 1.9),
    P('M12 30L16 30L13 39H9Z', woodDk),
    rim('M14 31L19 35L23 30', brass, 1.8),
    shape('M7 26C9 20 15 17 22 13L31 23C25 27 21 31 15 30L9 29Z', iceMid, 2.0),
    P('M13 29L29 20L31 23C25 27 21 31 15 30Z', iceDk),
    E(31.5, 13.5, 8.2, 8.2, snow, out(2.0)),
    P('M25 19C29 23 37 21 39 13C39 19 34 23 27 22Z', snowSh),
    shape('M21 12L25 9L36 20L32 24Z', snowSh, 1.9),
    P('M22 12L25 9L31 15L28 18Z', snow),
    L('M15 21L21 25M20 19L16 26M18 19V26M14.5 22.5H21.5', ivory, 1.2),
  ].join(''),

  'pocket-candle': [
    rim('M8 38C6 35 10 34 13 31C15 28 18 28 21 23L25 18', leaf, 2.4),
    shape('M17 26L11 23L14 29Z', leafLt, 1.4),
    shape('M16 33L23 32L18 36Z', leaf, 1.4),
    shape('M28 4L31 5.5L34 5.5L36 8L38.5 10L38.5 13L39.5 16L37.5 19L37 22L34 24L31 25.5L27 25.5L23.5 24.5L21 22.5L18.5 20L18 16.5L17.5 13L19.5 10L21.5 7L24.5 5.5Z', cream, 1.8),
    P('M20 21C25 26 35 25 38 15C39 21 34 26 27 25.5C23 25.5 21 23.5 20 21Z', creamSh),
    L('M28 15L28 7M28 15L35 9M28 15L36 17M28 15L32 23M28 15L21 10M28 15L20 18', '#9ea6a8', 1.0),
    E(28, 15, 2.6, 2.6, brass, out(1.2)),
  ].join(''),

  'walking-kettle': [
    rim('M11 22C5 15 9 5 21 4C30 4 31 11 27 17', steelDk, 2.5),
    rim('M15 30L11 35', brass, 2.2),
    rim('M27 30L31 34', brass, 2.2),
    shape('M7 33L13 34L12 37L14 39V41H6L5 38Z', wood, 1.8),
    P('M6 38H14V41H6Z', woodDk),
    shape('M28 33L34 31L36 35L39 36L38 40L31 40Z', wood, 1.8),
    P('M31 37L38 36L38 40L31 40Z', woodDk),
    shape('M29 21C34 19 34 11 40 10C38 14 39 23 31 28Z', brass, 2.0),
    P('M30 25C35 22 36 15 39 12C38 18 36 24 30 27Z', brassDk),
    shape('M10 28C9 20 14 15 21 15C28 15 33 20 32 28C31 33 26 35 21 35C15 35 11 33 10 28Z', brass, 2.0),
    P('M12 30C18 33 27 31 31 23C32 30 28 34 21 34C15 34 12 32 12 30Z', brassDk),
    shape('M14 16Q21 10 28 16Z', brassLt, 1.8),
    E(21, 10.5, 2.6, 2.2, brass, out(1.6)),
    L('M15 20Q17 18 20 18', brassLt, 1.4),
  ].join(''),

  'popper': [
    rim('M25 12C26 6 31 6 34 9', stem, 2.2),
    shape('M36 4L37.5 7.5L41 7L38.5 9.8L41 13L37 11.8L35 15L34.8 11.2L31.5 10L34.8 8.4Z', brassLt, 1.4),
    shape('M19 11L29 14L27 20L17 17Z', brass, 1.9),
    P('M24 13L28 14.5L26.5 19L22.5 18Z', brassDk),
    E(20, 26.5, 13.2, 13.2, iron, out(2.0)),
    P('M10 34C16 39 29 38 32 26C33 34 26 39 18 39C14 39 11 37 10 34Z', ironDk),
    L('M12 20Q14 16 18 15', steel, 1.8),
    shape('M7 24Q19 32 33 27L32 32Q19 37 8 29Z', brass, 1.8),
    P('M24 29.5L32 27.5L31.5 31.5L23.5 33.5Z', brassDk),
    E(19.5, 30.5, 5.2, 5.2, brass, out(1.8)),
    P('M19.5 26.8L20.7 29.3L23.2 30.5L20.7 31.7L19.5 34.2L18.3 31.7L15.8 30.5L18.3 29.3Z', brassLt),
  ].join(''),

  'rope-shot': [
    rim('M24 14C29 5 39 6 38 13C38 19 30 20 26 20', brass, 2.8),
    shape('M15 20L19 11L25 15L21 24Z', brassLt, 1.7),
    shape('M20 25L29 18L34 22L25 29Z', brassLt, 1.7),
    rim('M10 31L21 20', wood, 3.8),
    rim('M15 36L26 25', wood, 3.8),
    shape('M5 36L11 27L15 31Z', steel, 1.8),
    P('M5 36L12 29L15 31Z', steelDk),
    shape('M10 40L16 32L20 36Z', steel, 1.8),
    P('M10 40L17 34L20 36Z', steelDk),
    shape('M13 24L17 20L21 24L17 28Z', brass, 1.7),
    shape('M18 29L22 25L26 29L22 33Z', brass, 1.7),
  ].join(''),

  'bell-pick': [
    L('M17 18V21', brass, 1.8),
    shape('M13 28Q15 21 17 21Q19 21 21 28L23 30H11Z', brass, 1.8),
    P('M17 21Q19 21 21 28L22 29H17Z', brassDk),
    E(17, 31, 1.8, 1.8, brassLt, out(1.2)),
    rim('M19 16L34 36', wood, 3.6),
    shape('M27 28L31 25L35 31L31 34Z', iceMid, 1.7),
    P('M28 28L31 26L33 29L30 31Z', iceLt),
    shape('M32 34L36 31L39 35L35 38Z', brass, 1.7),
    shape('M5 33C6 21 12 13 20 11C27 7 34 7 40 10C33 11 26 14 21 17C14 20 9 26 5 33Z', steel, 1.9),
    P('M5 33C9 25 14 19 20 16L22 14C14 17 8 23 5 33Z', steelDk),
    shape('M14 15L19 9L25 12L23 19L17 19Z', brass, 1.8),
    P('M19 13L24 12L23 18L19 18Z', brassDk),
  ].join(''),

  'glowbud': [
    shape('M20 38C18 28 11 23 5 26C9 31 11 37 20 38Z', leaf, 1.9),
    P('M20 38C15 35 10 31 6 27C10 32 13 37 20 38Z', leafDk),
    shape('M20 38C25 30 33 28 39 33C34 36 29 40 20 38Z', leaf, 1.9),
    P('M20 38C26 36 33 35 38 33C34 37 28 40 20 38Z', leafDk),
    rim('M20 37C17 24 17 10 26 8C31 7 33 10 33 13', leaf, 2.6),
    shape('M18 16L11 13L15 19Z', leafLt, 1.5),
    shape('M24 23C24 16 28 12 33 12C37 13 39 18 37 25L33 23L30 27L28 23Z', brass, 1.9),
    P('M27 23C27 17 30 14 33 14C35 15 36 19 34 24L31 25Z', brassLt),
    P('M29 22C29 18 31 16 32.5 16C34 17 34 20 32.5 23Z', ivory),
    shape('M29 12Q33 10 37 13L33 15Z', leafLt, 1.5),
  ].join(''),

  'lampcap': [
    shape('M9 36L13 31L18 34L22 31L26 35L32 32L34 37L27 39H12Z', leafDk, 1.8),
    shape('M17 22L24 22L23 36L16 36Z', stem, 1.9),
    P('M21 22L24 22L23 36L20 36Z', stemDk),
    shape('M6 21C10 27 27 26 35 18C27 13 13 13 6 21Z', gill, 1.9),
    P('M21 23C26 23 31 20 34 18C29 16 24 16 21 19Z', gillDk),
    L('M12 22L16 18M19 24L20 18M26 21L24 17', ink, 1.2),
    shape('M4 21C5 12 13 5 21 5C29 5 35 11 36 17C27 14 13 15 4 21Z', capBlue, 2.0),
    P('M21 5C29 5 35 11 36 17C31 15 26 14 22 14C24 10 23 7 21 5Z', capDk),
    P('M18 8.5L19 10.7L21.2 11.5L19 12.3L18 14.5L17 12.3L14.8 11.5L17 10.7Z', brassLt),
    E(11, 15, 1.3, 1.3, brassLt),
    E(25.5, 10.2, 1.1, 1.1, brassLt),
    shape('M26 28L31 28L28 37L23 36Z', stem, 1.8),
    shape('M21 27C25 31 34 31 38 28C33 25 25 24 21 27Z', gill, 1.7),
    shape('M20 26C21 20 27 18 32 19C36 20 39 24 38 28C33 25 25 25 20 26Z', capBlue, 1.9),
    P('M31 19C36 20 39 24 38 28C35 26 32 25 30 25Z', capDk),
    E(30.5, 22, 1.2, 1.2, brassLt),
    shape('M11 37L16 33L21 37L17 39Z', leaf, 1.5),
  ].join(''),

  'frost-mint': [
    rim('M11 39L19 25', leaf, 2.8),
    shape('M18 20C17 13 21 8 29 6C31 12 30 18 23 23Z', mint, 1.9),
    P('M23 23L29 7C31 12 30 18 23 23Z', mintDk),
    L('M18 14L21 10L24 9L29 6L30 11L28 16', frost, 1.6),
    shape('M19 25C12 25 7 21 5 14C12 12 18 15 21 22Z', mint, 1.9),
    P('M19 25C12 25 7 21 6 15L19 23Z', mintDk),
    L('M13 25L8 21L5 14L11 13L16 15', frost, 1.6),
    shape('M19 26C24 19 32 19 39 24C36 31 30 35 20 31Z', mint, 1.9),
    P('M20 29L38 24C36 31 30 35 20 31Z', mintDk),
    L('M24 20L30 19L35 21L39 24L35 30L29 33', frost, 1.6),
    L('M20 20L27 10M18 23L9 16M21 27L34 25', '#234244', 1.1),
  ].join(''),

  'workbench': [
    shape('M10 25H15V37H10ZM26 25H31V37H26Z', woodDk, 1.8),
    shape('M13 31H29V35H13Z', woodDk, 1.7),
    shape('M6 23H12V39H6ZM21 25H27V39H21Z', wood, 1.9),
    P('M9 24H12V39H9ZM24 25H27V39H24Z', woodDk),
    shape('M4 18L26 13L38 17V24L16 27L4 23Z', wood, 2.0),
    P('M5 18L26 14L37 17L16 21Z', woodLt),
    P('M16 21L37 17V23L16 26Z', woodDk),
    L('M5 18L16 21L37 17', ink, 1.5),
    shape('M29 21L36 19V27L29 29Z', steelDk, 1.9),
    P('M30 22L35 20.5V24L30 25.5Z', steel),
    rim('M34 25L40 31', brass, 2.0),
    E(40.5, 31.5, 2.2, 2.2, brassLt, out(1.5)),
    rim('M13 13L20 18', woodDk, 2.2),
    shape('M8 9L14 6L17 11L11 14Z', steel, 1.8),
    P('M11 11L16 9L17 11L11 14Z', steelDk),
    shape('M21 16L32 10L34 15L23 18Z', steel, 1.7),
    L('M23 18L33 15', ink, 1.2),
    shape('M31 9L37 8L39 14L33 15Z', brass, 1.7),
  ].join(''),

  'forge-2': [
    shape('M21 15C21 9 27 9 27 6H34C34 13 28 14 28 17Z', brass, 1.9),
    P('M27 11C30 10 31 8 31 6H34C34 12 29 14 28 16Z', brassDk),
    shape('M24 5Q31 2 38 5L36 8H26Z', brassLt, 1.8),
    shape('M19 14H30V18H19Z', brassDk, 1.7),
    shape('M5 38C5 22 12 14 22 14C32 14 39 22 39 38Z', steelDk, 2.0),
    P('M7 37C7 24 13 16 22 16C18 20 16 28 16 37Z', steel),
    P('M25 16C32 17 37 24 37 37H29C29 28 28 21 25 16Z', iron),
    L('M8 27H14M10 20L15 22M29 21L35 20M30 28H37M14 16L17 21M27 16L25 21', ink, 1.5),
    shape('M14 37V28C14 21 30 21 30 28V37Z', brassDk, 1.9),
    P('M16 36V29C16 25 20 25 22 22C24 25 28 25 28 29V36Z', brass),
    P('M18 36C18 31 21 29 22 26C23 29 26 31 26 36Z', brassLt),
    P('M20 36C20 33 22 30 22 30C22 30 24 33 24 36Z', ivory),
    shape('M16 35H28V38H16Z', ironDk, 1.6),
    L('M19 35V32H25V35', ink, 1.5),
    E(9.5, 34.5, 2.6, 2.6, 'none', `stroke="${brass}" stroke-width="2"`),
  ].join(''),
};

function renderFlat(name, sz = side) {
  const up = sz * 4;
  return drawn(drawings[name], up, up, { scale: up / 44 }).smaller(0, 0, sz, sz, 1 / 4);
}

function renderOld(stemName, sz = side) {
  const original = Picture.open(join(originals, stemName + '.png'));
  assert.deepEqual([original.w, original.h], [384, 384], stemName);
  const q = original.smaller(0, 0, sz, sz, sz / 384);
  for (let i = 0; i < q.p.length; i += 4) {
    const Y = .2126 * q.p[i] + .7152 * q.p[i + 1] + .0722 * q.p[i + 2];
    for (let k = 0; k < 3; k++) q.p[i + k] = .65 * (.70 * q.p[i + k] + .30 * Y);
  }
  return q;
}

function pack() {
  const atlas = new Picture(columns * cell, Math.ceil(items.length / columns) * cell);
  const margin = (cell - side) / 2;
  const parts = items.map(([, kind], n) => {
    const name = key(kind);
    const { p } = renderFlat(name, side);
    const x = n % columns * cell, y = Math.floor(n / columns) * cell;
    for (let v = 0; v < side; v++) for (let u = 0; u < side; u++) {
      const i = (v * side + u) * 4, o = ((y + margin + v) * atlas.w + x + margin + u) * 4;
      for (let k = 0; k < 4; k++) atlas.p[o + k] = p[i + k];
    }
    return { name, x, y, width: cell, height: cell, hingeX: cell / 2, hingeY: cell / 2 };
  });
  return { atlas, list: { name: 'icons-painted', pixelsPerUnit: cell, width: atlas.w, height: atlas.h, parts } };
}

function onDeep(panel) {
  const bg = real(deep);
  const out = new Picture(panel.w, panel.h);
  for (let i = 0; i < panel.p.length; i += 4) {
    for (let k = 0; k < 3; k++) out.p[i + k] = panel.p[i + k] + bg[k] * (1 - panel.p[i + 3]);
    out.p[i + 3] = 1;
  }
  return out;
}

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
  assert.deepEqual(readdirSync(originals).filter(n => n.endsWith('.png')).sort(), items.map(([s]) => s + '.png'));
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
  assert(png.data.equals(expected.atlas.bytes().data), 'Rebuild icons-painted.png with audition-icons.mjs');
  for (const [name, picture] of [['Drawn', expected.atlas], ['Bag PNG', Picture.open(sheet + '.png')]]) {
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
  const words = [[22, 12, 'Bag and quick bar (flat two-fill ink)', 20, '#dae2dc'], [633, 16, '44 px in a 56 px place     /     77 px per Block', 14]];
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

// Side-by-side comparison: old colour-mixed audition vs new flat two-fill icons at 44 px, 32 px colour & 32 px greyscale, plus step-2-ui reference.
async function compareProof() {
  const { write } = await import('../../sandbox/look/words.mjs');
  const uiSheet = Picture.open(join(base, 'art/first-world/step-2-ui.png'));
  const uiList = JSON.parse(readFileSync(join(base, 'art/first-world/step-2-ui.json'), 'utf8'));
  const crop = (src, x, y, w, h) => {
    const q = new Picture(w, h);
    for (let r = 0; r < h; r++) q.p.set(src.p.subarray(((y + r) * src.w + x) * 4, ((y + r) * src.w + x + w) * 4), r * w * 4);
    return q;
  };
  const cellW = 122, pad = 24, headH = 54, blockH = 204;
  const W = pad * 2 + 8 * cellW, H = headH + blockH * 2 + 12;
  const data = new Uint8Array(W * H * 4);
  for (let i = 0; i < W * H; i++) { data[i * 4] = 0x11; data[i * 4 + 1] = 0x1c; data[i * 4 + 2] = 0x28; data[i * 4 + 3] = 255; }
  const blit = (bytes, w, h, ox, oy, grey = false) => {
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      const si = (y * w + x) * 4, di = ((oy + y) * W + (ox + x)) * 4;
      if (!grey) data.set(bytes.subarray(si, si + 4), di);
      else {
        const Y = .2126 * toLinear(bytes[si] / 255) + .7152 * toLinear(bytes[si + 1] / 255) + .0722 * toLinear(bytes[si + 2] / 255);
        const s = Y <= .0031308 ? 12.92 * Y : 1.055 * (Y ** (1 / 2.4)) - .055;
        const v = Math.max(0, Math.min(255, Math.round(s * 255)));
        data[di] = data[di + 1] = data[di + 2] = v; data[di + 3] = 255;
      }
    }
  };
  const words = [
    [24, 12, 'Bag icons: old audition vs flat two-fill (44 px, 32 px, 32 px grey)', 18, '#dae2dc'],
    [712, 16, 'Left = old   /   Right = new   /   Col 8 = step-2-ui', 13, '#91aab6']
  ];
  items.forEach(([stemName, kind], idx) => {
    const name = key(kind);
    const old44 = renderOld(stemName, 44), old32 = old44.smaller(0, 0, 32, 32, 32 / 44);
    const new44 = renderFlat(name, 44), new32 = new44.smaller(0, 0, 32, 32, 32 / 44);
    const row = Math.floor(idx / 7), col = idx % 7;
    const x = pad + col * cellW, y0 = headH + row * blockH;
    blit(onDeep(old44).bytes().data, 44, 44, x + 4, y0);
    blit(onDeep(new44).bytes().data, 44, 44, x + 56, y0);
    blit(onDeep(old32).bytes().data, 32, 32, x + 10, y0 + 58);
    blit(onDeep(new32).bytes().data, 32, 32, x + 62, y0 + 58);
    blit(onDeep(old32).bytes().data, 32, 32, x + 10, y0 + 104, true);
    blit(onDeep(new32).bytes().data, 32, 32, x + 62, y0 + 104, true);
    words.push([x + 52, y0 + 144, stemName.slice(0, 2) + ' ' + name, 12, '#91aab6', true]);
  });
  for (const [row, pair] of [['room-door', 'room-light'], ['room-table', 'room-safe']].entries()) {
    const x = pad + 7 * cellW, y0 = headH + row * blockH;
    pair.forEach((rname, k) => {
      const p = uiList.parts.find(u => u.name === rname);
      const full = crop(uiSheet, p.x, p.y, p.width, p.height);
      const r44 = full.smaller(0, 0, 44, 44, 44 / p.width), r32 = full.smaller(0, 0, 32, 32, 32 / p.width);
      blit(onDeep(r44).bytes().data, 44, 44, x + 4 + k * 52, y0);
      blit(onDeep(r32).bytes().data, 32, 32, x + 10 + k * 52, y0 + 58);
      blit(onDeep(r32).bytes().data, 32, 32, x + 10 + k * 52, y0 + 104, true);
    });
    words.push([x + 52, y0 + 144, 'step-2-ui', 12, '#91aab6', true]);
  }
  const out = join(base, 'pictures/bag-icons-compare.png'), plain = out + '.plain.png';
  writePng(plain, { width: W, height: H, data });
  try { write(plain, out, words); } finally { unlinkSync(plain); }
  writePng(out, readPng(out));
}

if (process.argv[1] && pathToFileURL(process.argv[1]).href === import.meta.url) {
  const { atlas, list } = pack();
  writePng(sheet + '.png', atlas.bytes());
  writeFileSync(sheet + '.json', JSON.stringify(list, null, 1) + '\n');
  await proof();
  await compareProof();
}
