// The pictures for the first evening in Unity: cuts the last passed paintings and writes one list of all of them. Plain Node: no Unity, no browser.
//   node docs/design-system/tools/first-world.mjs objects     art/first-world/objects.png and .json: painted lamp, Scrap heap and Workbench
//   node docs/design-system/tools/first-world.mjs stall       art/first-world/stall.png and .json: Crumb's stall out of art/crumbs-stall, in the sizes it was passed in
//   node docs/design-system/tools/first-world.mjs stands      pictures/first-world-stall.png: the stall put together by the list alone, with Crumb in it
//   node docs/design-system/tools/first-world.mjs list        art/first-world/first-world.json, the list for the programmer, and the tables in unity-pictures.md
//   node docs/design-system/tools/first-world.mjs check       is every file there, does every side divide by 4, does every box lie in its sheet, is the list up to date
//   node docs/design-system/tools/first-world.mjs picture     pictures/first-world-sheets.png: each part, taken from its file by the list alone
//   node docs/design-system/tools/first-world.mjs new         pictures/first-world-new.png: what was drawn last, together in one place
//   node docs/design-system/tools/first-world.mjs flat        pictures/flat-objects.png: lamp, Scrap heap and Workbench before and now, and in the painted Meadow
//   node docs/design-system/tools/first-world.mjs copy FOLDER 1 what pass 1 needs, or with 2 more, into FOLDER as Unity wants it: Drawn, World, a list for every sheet, and the .meta files. For game/Assets/Lantern/Resources, but only when the Lead Programmer says so
//   node docs/design-system/tools/first-world.mjs oaks        pictures/oaks-with-hooks.png: a grove of a made World, each bough over its hook
// Where the numbers for the cuts come from: painted-first-minutes.md. What is on the list and why: first-world-sheets.md.
import { createHash } from 'node:crypto';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Picture, alone, cut } from './painted.mjs';
import { lamp as flatLamp, scrap as flatScrap, workbench } from './flat-objects.mjs';
import { colours } from './hill-ram.mjs';
import { checkIcons } from './audition-icons.mjs';
import { checkUI } from './step-2-ui-check.mjs';
import { real } from './drawn.mjs';
import { writePng } from './sheet.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), root = join(base, '../..'), to = join(base, 'art/first-world'), say = console.log;
const json = file => JSON.parse(readFileSync(file, 'utf8')), up4 = v => Math.ceil(v / 4) * 4, round = v => +v.toFixed(2);

// ---------------------------------------------------------------- The three passed paintings that were not cut yet
const PER = 160;
/** Lays a cut on the page: its point `at` of the painting comes to x, y. sx, sy: page pixels for one of the painting. turn: degrees, clockwise. Each page pixel is the mean of what it covers. */
function put(page, sheet, box, at, x, y, sx, sy = sx, turn = 0, change) {
  const air = 6, q = alone(sheet, box, air), C = Math.cos(turn * Math.PI / 180), S = Math.sin(turn * Math.PI / 180), N = Math.ceil(2 / Math.min(sx, sy)), c = [0, 0, 0, 0], a = [at[0] - box[0] + air, at[1] - box[1] + air]; if (change) change(q);
  for (let Y = 0; Y < page.h; Y++) for (let X = 0; X < page.w; X++) {
    const s = [0, 0, 0, 0]; for (let v = 0; v < N; v++) for (let u = 0; u < N; u++) { const dx = X + (u + .5) / N - x, dy = Y + (v + .5) / N - y; q.at((dx * C + dy * S) / sx + a[0], (dy * C - dx * S) / sy + a[1], c); for (let k = 0; k < 4; k++) s[k] += c[k] / N / N; }
    const i = (Y * page.w + X) * 4, rest = 1 - s[3]; for (let k = 0; k < 4; k++) page.p[i + k] = s[k] + page.p[i + k] * rest;
  }
}
/** Warm pixels a quarter of the way to their own grey, or lamplight brings the brass too near to the Snare's orange. */
const calm = q => { for (let i = 0; i < q.p.length; i += 4) { const [r, g, b] = q.p.subarray(i, i + 3); if (r <= g || g <= b) continue; const y = .2126 * r + .7152 * g + .0722 * b; for (let k = 0; k < 3; k++) q.p[i + k] = .75 * q.p[i + k] + .25 * y; } };
/** before: the paintings as they were, only to compare. */
function objects(before) {
  const [lamp, scrap, bench] = before ? ['first-lamp-2.png', 'first-scrap-1.png', 'first-workbench-1.png'].map(n => cut(join(base, n))) : [flatLamp(join(base, 'first-lamp-2.png')), flatScrap(join(base, 'first-scrap-1.png')), workbench()], z = PER / 77, L = PER / 800;
  // Each cell stands on its foot: the middle of its lowest line. The same names and the same 0,0 as in look/step-1/stands.json, so that a painted one can take the place of a drawn one.
  const grass = (p, x, y) => put(p, scrap, [98, 741, 1441, 951], [769.5, 951], x, y + z, 100 * z / 1343, 16 * z / 210), cells = [
    ['lamp', 128, 184, (p, x, y) => put(p, lamp, [193, 84, 772, 948], [482.5, 948], x, y, L, L, 0, calm)],
    ['lamp-light', 128, 184, (p, x, y) => put(p, lamp, [1029, 309, 1265, 703], [1147, 703], x + 4 * L, y - 463 * L, L * .76)],
    ['scrap-heap-1', 224, 152, (p, x, y) => { put(p, scrap, [111, 85, 646, 648], [378.5, 648], x - 20 * z, y - z, 45 * z / 535, 55 * z / 563, -4); put(p, scrap, [850, 77, 1437, 647], [1143.5, 647], x + 16 * z, y - 2 * z, 55 * z / 587, 54 * z / 570, 10); grass(p, x, y); }],
    ['scrap-heap-2', 224, 152, grass],
    ['workbench', 336, 200, (p, x, y) => put(p, bench, [70, 149, 1468, 910], [769, 910], x, y, PER / 700, PER / 670)]];
  const gap = 8, below = 4, wide = up4(cells.reduce((s, c) => s + c[1] + gap, gap)), high = up4(Math.max(...cells.map(c => c[2])) + 2 * gap), sheet = new Picture(wide, high), parts = []; let x = gap;
  for (const [name, w, h, draw] of cells) {
    const p = new Picture(w, h); draw(p, w / 2, h - below); let edge = 0; for (let i = 0; i < w * h; i++) { const X = i % w, Y = (i - X) / w; if ((!X || !Y || X === w - 1 || Y === h - 1) && p.p[i * 4 + 3] > .02) edge++; } const c = colours(p); say(name.padEnd(14), `nearest to a danger ${c.least.toFixed(2)} (${c.of})`, edge ? `BAD: ${edge} pixels cut off at the rim` : 'whole'); if (edge || c.least < 8) process.exitCode = 1;
    for (let y = 0; y < h; y++) sheet.p.set(p.p.subarray(y * w * 4, (y + 1) * w * 4), ((y + gap) * wide + x) * 4); parts.push({ name, x, y: gap, width: w, height: h, hingeX: w / 2, hingeY: h - below }); x += w + gap;
  }
  if (before) return { sheet, parts }; mkdirSync(to, { recursive: true }); writePng(join(to, 'objects.png'), sheet.bytes()); writeFileSync(join(to, 'objects.json'), JSON.stringify({ name: 'objects', pixelsPerUnit: PER, width: wide, height: high, parts }, null, 1) + '\n'); say('art/first-world/objects.png', wide, 'x', high);
}

/** Crumb's stall as it was passed: painted-meadow.md, 1. Crumb's bakery stall. scale: wide and high, for a screen of 77 pixels a Block. at: right of the stall's foot and up from it, in those pixels. cell: place and size on the new sheet, and where the pivot lies in it. In the order of drawing. */
const STALL = { back: { scale: [.308, .365], at: [0, 0], cell: [8, 8, 480, 336, 238, 322] }, crumb: { at: [-4, 12] }, bun: { part: 'crumb-bun', at: [-45, 60] }, front: { scale: [.316, .285], at: [0, 0], cell: [496, 8, 488, 144, 244, 134] }, roof: { scale: [.305, .295], at: [0, 134], cell: [496, 160, 552, 184, 276, 170] }, lamp: { scale: [.145, .145], at: [-88, 148], cell: [1056, 8, 72, 112, 36, 12] }, flame: { scale: [.175, .175], at: [-88, 114], cell: [1056, 128, 32, 44, 16, 36] } };
function stall() {
  const from = join(base, 'art/crumbs-stall/stall-cuts'), cuts = json(from + '.json'), whole = Picture.open(from + '.png'), sheet = new Picture(1136, 352), parts = [];
  for (const [name, { scale, cell }] of Object.entries(STALL)) {
    if (!cell) continue; const [x, y, w, h, hx, hy] = cell, p = new Picture(w, h); put(p, whole, cuts[name].box, cuts[name].pivot, hx, hy, scale[0] * PER / 77, scale[1] * PER / 77); let edge = 0; for (let i = 0; i < w * h; i++) { const X = i % w, Y = (i - X) / w; if ((!X || !Y || X === w - 1 || Y === h - 1) && p.p[i * 4 + 3] > .02) edge++; }
    const c = colours(p); say(name.padEnd(6), `nearest to a danger ${c.least.toFixed(2)} (${c.of})`, edge ? `BAD: ${edge} pixels cut off at the rim` : 'whole'); if (edge || c.least < 8) process.exitCode = 1; for (let v = 0; v < h; v++) sheet.p.set(p.p.subarray(v * w * 4, (v + 1) * w * 4), ((v + y) * sheet.w + x) * 4); parts.push({ name, x, y, width: w, height: h, hingeX: hx, hingeY: hy });
  }
  writePng(join(to, 'stall.png'), sheet.bytes()); writeFileSync(join(to, 'stall.json'), JSON.stringify({ name: 'stall', pixelsPerUnit: PER, width: sheet.w, height: sheet.h, parts }, null, 1) + '\n'); say('art/first-world/stall.png', sheet.w, 'x', sheet.h);
}

// ---------------------------------------------------------------- The list
/** What lies over what, back to front. The number in the list is the place here. */
const LAYERS = ['sky', 'clouds', 'far hills', 'middle hills', 'hedges', 'back wall', 'back wall edge', 'plants and trees', 'objects', 'ground', 'ground edge', 'on the ground', 'mobs', 'thread', 'players', 'signs'];
/** Each layer's sorting order in Unity, one for each of LAYERS. The players' fire (-20), the thread (4) and the players (5) are what the game has today: SpiritFigure, ThreadLook. All of the World lies behind the fire, 10 apart, so that a thing of several parts has room. */
const ORDERS = [-150, -140, -130, -120, -110, -100, -90, -80, -70, -60, -50, -40, -30, 4, 5, 6];
const STEP1 = 'docs/sandbox/look/step-1/', CUTS = 'docs/design-system/art/meadow-cuts/', AGAIN = 'docs/design-system/art/meadow-repaint-1/', OWN = 'docs/design-system/art/first-world/', MOVING = 'docs/design-system/art/gulp-crumb/', GAME = 'game/Assets/Lantern/Resources/';
/** What the programmer takes first. A thing with two pictures has them in two passes, so nobody has to choose. */
const PASSES = { 0: 'the first evening: plain Blocks, docs/design-system/plain-blocks.json', 1: 'the first pictures: all drawn. Only Meadow soil is painted, for it has no drawn one, and its drawn edges and turf were made for it. The oak stays plain', 2: 'the painted Meadow, all of it at once' };
/** Pictures that stand in for a painting. */
const NOTES = Object.fromEntries(['icon-forge-3', 'icon-cold-iron-bar', 'icon-meadow-soil', 'icon-hammer'].map(n => [n, 'drawn, to be painted']));
const png = file => { const b = readFileSync(join(root, file)); if (b.toString('latin1', 1, 4) !== 'PNG') throw new Error(file + ' is no picture here (git lfs pull?)'); return [b.readUInt32BE(16), b.readUInt32BE(20)]; };
function list() {
  const files = [], parts = [], file = (path, look, per, more = {}) => { const [width, height] = png(path); files.push({ file: path, sheet: (more.repeats ? 'World/' : 'Drawn/') + basename(path, '.png'), look, width, height, pixelsPerUnit: per, compressed: true, repeats: false, inTheGame: path.startsWith(GAME), ...more }); return { path, look, per, width, height }; };
  const part = (f, name, layer, x, y, width, height, hingeX, hingeY, more = {}) => { if (!LAYERS.includes(layer)) throw new Error('No layer ' + layer); const { sheet } = files.find(q => q.file === f.path); parts.push({ name, file: f.path, sheet, picture: name, key: '', x, y, width, height, hingeX: round(hingeX), hingeY: round(hingeY), blocksWide: round(width / f.per), blocksHigh: round(height / f.per), layer: LAYERS.indexOf(layer), layerName: layer, ownLight: false, compressed: files.find(q => q.file === f.path).compressed, ...more }); };
  // Large drawings and paintings that repeat every 16 Blocks. 0,0 is the lower left corner.
  const fill = (path, name, look, per, layer, key) => { const f = file(path, look, per, { repeats: true }); part(f, name, layer, 0, 0, f.width, f.height, 0, f.height, { key }); };
  for (const [name, key] of [['stone', '#'], ['hard', 'h'], ['silt', 's'], ['rubble', 'r'], ['brass', 'v'], ['cold-iron', 'i'], ['frame', 'E']]) fill(`${STEP1}ground-${name}.png`, 'ground-' + name, 'drawn', 80, 'ground', key);
  fill(CUTS + 'earth-cuts.png', 'painted-soil', 'painted', 72.5, 'ground', 'd'); fill(CUTS + 'stone-cuts.png', 'painted-stone', 'painted', 72.5, 'ground', '#');
  fill(STEP1 + 'ground-wall.png', 'back-wall-natural', 'drawn', 80, 'back wall', ''); fill(STEP1 + 'ground-wall-built.png', 'back-wall-timber', 'drawn', 80, 'back wall', '');
  // Sheets that already have a list in the form of PictureSheet: take from it what the first World needs.
  const from = (dir, sheet, look, wanted, before = '', more) => { const s = json(join(root, dir, sheet + '.json')), f = file(`${dir}${sheet}.png`, look, s.pixelsPerUnit, { list: `${dir}${sheet}.json`, ...more }), left = new Set(wanted.flatMap(w => w[0])); for (const p of s.parts) for (const [names, layer, key = '', own = false] of wanted) if (names.includes(p.name)) { part(f, before + p.name, layer, p.x, p.y, p.width, p.height, p.hingeX, p.hingeY, { key, ownLight: own, picture: p.name, ...(NOTES[before + p.name] ? { note: NOTES[before + p.name] } : {}) }); left.delete(p.name); } if (left.size) throw new Error(`${sheet} has no ${[...left]}`); };
  const many = (name, n) => Array.from({ length: n }, (_, i) => `${name}-${i + 1}`), every = (dir, sheet) => json(join(root, dir, sheet + '.json')).parts.map(p => p.name);
  from(STEP1, 'ground', 'drawn', [[many('built-timber', 3), 'ground', 'w'], [['cap-timber'], 'ground edge', 'w'], [['platform-left', 'platform-middle', 'platform-right', 'platform-single'], 'ground', '-'], [many('stone-large', 8), 'ground', 'r'], [[...many('crack-firm', 3), ...many('crack-loose', 3)], 'ground edge'], [many('grass', 4), 'ground edge', 'd']]);
  from(STEP1, 'marks', 'drawn', [[['aim', 'aim-far', 'aim-no'], 'signs', '', true], [['glint'], 'signs', '', true], [many('crumb', 9), 'on the ground']]);
  // In the hand: between the two arms of whoever holds it. How it is swung: dig-and-place.md.
  from(STEP1, 'hand', 'drawn', [[['hand-scrap-pick', 'hand-bell-pick', 'hand-axe', 'hand-snipper-axe', 'hand-hammer', 'hand-snipper-hammer'], 'players', '', true]]);
  from(STEP1, 'stands', 'drawn', [[['lamp'], 'objects', 'L'], [['lamp-light'], 'objects', 'L', true], [['lamp-mine'], 'signs', '', true], [['door-shut', 'door-open'], 'objects', 'D'], [['table'], 'objects', 'A'], [['chair'], 'objects', 'C'], [many('chest', 3), 'objects', 'c'], [['workbench'], 'objects', 'K'], [['bed'], 'objects', 'B'], [many('scrap-heap', 2), 'objects'], [['forge-2', 'forge-3'], 'objects'], [[...many('forge-2-light', 3), ...many('forge-3-light', 3)], 'objects', '', true]]);
  from(STEP1, 'icons', 'drawn', [[['stone', 'rubble', 'silt', 'timber', 'brass-ore', 'hard-stone', 'cold-iron-ore', 'lamp', 'platform', 'workbench', 'chest', 'door', 'table', 'chair', 'bed', 'hook', 'scrap', 'scrap-pick', 'axe', 'stray-hand', 'bell-pick', 'meadow-soil', 'hammer', 'forge-2', 'forge-3', 'brass-bar', 'cold-iron-bar'], 'signs', '', true]], 'icon-');
  from(OWN, 'objects', 'painted', [[['lamp'], 'objects', 'L'], [['lamp-light'], 'objects', 'L', true], [many('scrap-heap', 2), 'objects'], [['workbench'], 'objects', 'K']], 'painted-');
  from(OWN, 'forge-3-painted', 'painted', [[['forge-3'], 'objects'], [many('forge-3-light', 3), 'objects', '', true]], 'painted-');
  from(OWN, 'icons-painted', 'painted', [[every(OWN, 'icons-painted'), 'signs', '', true]], 'painted-icon-');
  from(OWN, 'step-2-ui', 'drawn', [[every(OWN, 'step-2-ui'), 'signs', '', true]], 'ui-');
  // Crumb's stall: how its parts go together is in `sets`. All of it is one thing that stands there, so a Mob or player walks past in front of it.
  from(OWN, 'stall', 'painted', [[['back', 'front', 'roof', 'lamp'], 'objects'], [['flame'], 'objects', '', true]], 'stall-');
  // The traps. Pins lie behind their organ and over all other things: so the organ is with the Mobs, and a pin one layer below.
  const traps = every(OWN, 'traps'), organ = traps.filter(n => n.startsWith('pin-organ') && n !== 'pin-organ-key-turns' && !n.endsWith('-light'));
  from(OWN, 'traps', 'drawn', [[organ, 'mobs', 'P'], [[...traps.filter(n => n.startsWith('pin-organ') && n.endsWith('-light')), 'pin-organ-key-turns'], 'mobs', 'P', true], [['pin'], 'on the ground', 'P', true], [['trip-thread-stake', 'trip-thread-nail', 'trip-thread-loose'], 'objects', 't'], [many('trip-thread-line', 2), 'objects', ':'], [['trap-glint'], 'mobs', ':', true]]);
  from(OWN, 'turf', 'drawn', [[every(OWN, 'turf'), 'ground edge', 'd']]);
  from(GAME + 'Drawn/', 'signs', 'drawn', [[['hook'], 'objects', 'o', true]]);
  // All edge sheets have the same 52 places, so one list serves them all, and their masks too.
  for (const [name, layer] of [['stone'], ['hard'], ['silt'], ['rubble'], ['ore'], ['frame'], ['soil'], ['wall', 'back wall edge']]) for (const mask of ['', '-mask']) file(`${STEP1}edge-${name}${mask}.png`, 'drawn', 80, { list: `${STEP1}edge-${name}.json`, layer: LAYERS.indexOf(layer ?? 'ground edge'), isMask: !!mask });
  // Cut paintings with boxes from edge to edge and pivots on the sheet.
  const boxes = (path, before, per, layer, more) => { const s = json(join(root, path + '.json')), f = file(path + '.png', 'painted', per, { list: path + '.json' }); for (const [name, c] of Object.entries(s)) if (c?.box) { const [l, t, r, b] = c.box; part(f, before + name, layer, l, t, r - l, b - t, c.pivot[0] - l, c.pivot[1] - t, { picture: name, ...more }); } };
  boxes(CUTS + 'oak-wood', 'oak-wood-', 77, 'plants and trees', { key: 'T' }); boxes(CUTS + 'oak-swing-wood', 'oak-wood-', 77, 'plants and trees', { key: 'T' }); boxes(AGAIN + 'oak-cuts', 'oak-leaves-', 77, 'plants and trees', { key: 'T' });
  for (const [sheet, layer] of [['clouds', 'clouds'], ['far', 'far hills'], ['middle', 'middle hills'], ['mill', 'middle hills'], ['hedges', 'hedges'], ['flowers', 'plants and trees'], ['hazel', 'plants and trees'], ['buried', 'ground']]) boxes(CUTS + sheet + '-cuts', sheet + '-', 77, layer);
  for (const who of ['gulp', 'crumb']) from(MOVING, who, 'painted', [[every(MOVING, who), 'mobs']], who + '-');
  for (const mob of ['hill-ram', 'crowcoat', 'dandelion-owlet']) {
    const dir = 'docs/design-system/art/' + mob + '/';
    from(dir, mob, 'painted', [[every(dir, mob), 'mobs']], mob + '-',
      { motion: dir + mob + '-motion.json' });
  }
  // Which leaves hang on which oak, and where. Places are from the foot of the tree, right and up, in Blocks.
  // hook: the middle of its hook, from the foot too. The low oak carries it in its crown. All others under the lowest bend of the long bough: the hook's drawing reaches 0.7 up, and 0.1 of that lies behind the wood.
  const { points: { hook: bend }, pivot: thick } = json(join(base, 'art/meadow-cuts/wood-cuts.json')).hook, hangs = o => { const b = o.boughs.find(q => q.piece === 'hook'); return b ? { right: round(b.at[0] + (bend[0] - thick[0]) * b.scale / 77), up: round(b.at[1] - (bend[1] - thick[1]) * b.scale / 77 - .6) } : { right: 0, up: 5.5 }; };
  const { about: _, ...oaks } = json(join(base, 'art/meadow-cuts/oak-trees.json')), trees = Object.entries(oaks).map(([name, o]) => ({ name: 'oak-' + name, wood: 'oak-wood-' + name, hook: hangs(o), leaves: o.leaves.map(l => ({ part: 'oak-leaves-' + l.piece, right: l.at[0], up: l.at[1], scale: l.scale, flip: !!l.flip, sway: l.sway, behindTheWood: !!l.back })) }));
  const sets = [{ name: 'crumbs-stall', pieces: Object.entries(STALL).map(([n, { at, cell, part }]) => ({ ...(cell || part ? { part: part ?? 'stall-' + n } : { who: n, move: 'stand' }), right: round(at[0] / 77), up: round(at[1] / 77) })) }];
  const about = 'Made by tools/first-world.mjs list. Never edit by hand. x, y, width, height: the box, in pixels from the upper left of the sheet. hingeX, hingeY: the point the picture is placed and turned by, from the upper left of the box. That is the form PictureSheet reads. blocksWide, blocksHigh: how large it is in the World at scale 1. layer: the place in layers, back to front. orders: the sorting order of each layer in Unity; what has several parts counts up from there, in the order of drawing. key: its letter in first-playtest-world.md. ownLight: darkness does not dim it. sheet: the name the game loads the file by, without its ending. picture: the name of the part in the list of its own sheet. note: what is not final. pass: when it is taken, see passes. sets: things of several parts, in the order of drawing, each placed from the foot of the thing, right and up, in Blocks; who: not a part, but whoever stands there, in that move. Never show parts of pass 1 and pass 2 as things in one view. compressed: BC7 (High Quality). Players are not in this list: Resources/Figures stays uncompressed.';
  // Drawn and painted things never stand in one view (Art Director). So every part says when it is taken, and a file as soon as one of its parts is.
  for (const p of parts) p.pass = files.find(f => f.file === p.file).look === 'drawn' || p.name === 'painted-soil' ? 1 : 2; for (const f of files) f.pass = Math.min(...parts.filter(p => p.file === f.file).map(p => p.pass), f.look === 'drawn' ? 1 : 2);
  return { about, passes: PASSES, layers: LAYERS, orders: ORDERS, files, parts, trees, sets };
}
const text = () => { const { about, passes, layers, orders, files, parts, trees, sets } = list(), rows = a => '[\n' + a.map(v => '  ' + JSON.stringify(v)).join(',\n') + '\n ]'; return `{\n "about": ${JSON.stringify(about)},\n "passes": ${JSON.stringify(passes)},\n "layers": ${JSON.stringify(layers)},\n "orders": ${JSON.stringify(orders)},\n "files": ${rows(files)},\n "parts": ${rows(parts)},\n "trees": ${rows(trees)},\n "sets": ${rows(sets)}\n}\n`; };

// ---------------------------------------------------------------- What Unity is told about each picture
const plainText = file => readFileSync(file, 'utf8').replaceAll('\r', ''), idOf = name => createHash('md5').update('lantern-world-' + name).digest('hex'), withId = (text, name) => text.replace(/guid: \w+/, 'guid: ' + idOf(name)), most = f => Math.max(f.width, f.height) > 2048 ? 4096 : 2048;
/** What differs from signs.png.meta, the settings of the sheets that the game has already: [there, here]. */
const settings = f => [...(most(f) > 2048 ? [['maxTextureSize: 2048', 'maxTextureSize: 4096']] : []), ...(f.compressed ? [['textureCompression: 0', 'textureCompression: 2']] : []), ...(f.repeats ? [['wrapU: 1', 'wrapU: 0'], ['wrapV: 1', 'wrapV: 0']] : []), ...(f.isMask ? [['sRGBTexture: 1', 'sRGBTexture: 0'], ['alphaIsTransparency: 1', 'alphaIsTransparency: 0']] : [])];
const metaOf = (f, like) => settings(f).reduce((t, [from, into]) => { if (!t.includes(from)) throw new Error(`signs.png.meta has no "${from}" any more`); return t.replaceAll(from, into); }, withId(like, f.sheet));
/** The tables of unity-pictures.md: files with the same settings share a row. */
function tables() {
  const { files, parts } = list(), rows = pass => { const by = new Map(); for (const f of files.filter(q => q.pass === pass && !q.inTheGame)) {
    const own = parts.filter(p => p.file === f.file), layers = [...new Set(own.length ? own.map(p => p.layer) : [f.layer])].sort((a, b) => a - b), all = f.list && !f.repeats && !f.isMask ? json(join(root, f.list)) : null, many = all ? (all.parts ?? own).length : 0, shines = own.filter(p => p.ownLight).length;
    const cells = [`${f.width} × ${f.height}`, f.pixelsPerUnit, f.repeats ? 'not cut: repeats every 16 Blocks' : f.isMask ? 'at the places of its edge sheet' : 'by its list', f.repeats ? 'Repeat' : 'Clamp', f.isMask ? 'plain numbers' : 'sRGB', most(f), layers.map(l => `${LAYERS[l]} ${ORDERS[l]}`).join(', '), layers.every(l => l < LAYERS.indexOf('back wall')) ? 'the day only' : !own.length || !shines ? 'lit' : shines === own.length ? 'own light' : 'both, see `ownLight`'], key = cells.join('|') + (f.isMask || !f.list ? '' : f.list.includes('/edge-') ? 'edge' : f.sheet), row = by.get(key) ?? { names: [], many, cells }; row.names.push('`' + f.sheet + '`'); by.set(key, row); }
    return ['| File | Pixels | Pixels a unit | Cut | Wrap | Colour | Max size | Layer and sorting order | Light |', '|---|---|---|---|---|---|---|---|---|', ...[...by.values()].map(({ names, many, cells }) => `| ${names.join(', ')} | ${cells.map((c, i) => i === 2 && many ? `${c}, ${many} pictures` : c).join(' | ')} |`)].join('\n'); };
  return [1, 2].map(p => `<!-- pass ${p}: written by tools/first-world.mjs list -->\n${rows(p)}\n<!-- end -->`);
}
const PAGE = join(base, 'unity-pictures.md'), page1 = () => { let t = plainText(PAGE); tables().forEach((table, i) => { const old = new RegExp(`<!-- pass ${i + 1}: [^]*?<!-- end -->`); if (!old.test(t)) throw new Error('unity-pictures.md has no place for pass ' + (i + 1)); t = t.replace(old, () => table); }); return t; };

// ---------------------------------------------------------------- Does it hold?
function check() {
  let bad = 0; const wrong = s => { bad++; say('WRONG:', s); }, file = join(to, 'first-world.json'), l = JSON.parse(readFileSync(file, 'utf8')); if (readFileSync(file, 'utf8').replaceAll('\r', '') !== text()) wrong('the list is older than the sheets: run it again with `list`'); if (plainText(PAGE) !== page1()) wrong('the tables of unity-pictures.md are old: run `list`'); if (l.orders.length !== l.layers.length || l.orders.some((o, i) => i && o <= l.orders[i - 1])) wrong('the sorting orders do not go from back to front');
  // The number by which Unity knows a file: no two alike, and none that a file of the game has already.
  { const assets = join(root, 'game/Assets'), taken = new Map(readdirSync(assets, { recursive: true }).filter(n => n.endsWith('.meta')).map(n => [readFileSync(join(assets, n), 'utf8').match(/guid: (\w+)/)?.[1], n.replaceAll('\\', '/')])), mine = [...l.files.filter(f => !f.inTheGame).flatMap(f => [f.sheet + '.png', f.sheet + '.json'].map((n, i) => [idOf(i ? n : f.sheet), n])), [idOf('World'), 'World'], [idOf('Drawn'), 'Drawn'], [idOf('World/first-world.json'), 'World/first-world.json']], seen = new Set();
    for (const f of l.files.filter(f => f.motion)) {
      const path = f.sheet + '-motion.json', motion = json(join(root, f.motion));
      mine.push([idOf(path), path]);
      const pictures = new Set(l.parts.filter(p => p.sheet === f.sheet).map(p => p.picture));
      if (motion.sheet !== basename(f.sheet)) wrong(f.motion + ' belongs to a different sheet');
      for (const m of motion.moves) for (const layer of m.layers)
        if (!pictures.has(layer.name)) wrong(f.motion + ' needs ' + layer.name);
    }
    for (const [id, name] of mine) { if (seen.has(id)) wrong(name + ' has the number of another file'); seen.add(id); const other = taken.get(id); if (other && other !== `Lantern/Resources/${name}.meta`) wrong(`${name} has the number of ${other}`); } const like = plainText(join(root, GAME, 'Drawn/signs.png.meta')); for (const f of l.files) metaOf(f, like); say(`${mine.length} numbers for Unity, ${taken.size} files in the game: none twice`); }
  const by = new Map(), names = new Set(); for (const f of l.files) { by.set(f.file, f); if (!existsSync(join(root, f.file))) { wrong(f.file + ' is missing'); continue; } const [w, h] = png(f.file); if (w !== f.width || h !== f.height) wrong(`${f.file} is ${w} x ${h}`); if (f.compressed && (w % 4 || h % 4)) wrong(`${f.file}: ${w} x ${h} does not divide by 4`); if (f.list && !existsSync(join(root, f.list))) wrong(f.list + ' is missing'); }
  const sheets = l.files.map(f => f.sheet), f0 = p => by.get(p.file)?.sheet !== p.sheet; sheets.forEach((n, i) => { if (sheets.indexOf(n) !== i) wrong(n + ' is the name of two sheets'); }); for (const f of l.files) if (Math.max(f.width, f.height) > 4096) wrong(f.file + ' is larger than 4096');
  const open = new Map(); for (const p of l.parts) { if (f0(p)) wrong(p.name + ' names another sheet than its file'); if (names.has(p.name)) wrong(p.name + ' is there twice'); names.add(p.name); const f = by.get(p.file); if (!f) { wrong(`${p.name}: ${p.file} is not among the files`); continue; } if (p.x < 0 || p.y < 0 || p.x + p.width > f.width || p.y + p.height > f.height) wrong(`${p.name} reaches out of ${p.file}`); if (Math.abs(p.blocksWide - p.width / f.pixelsPerUnit) > .01 || Math.abs(p.blocksHigh - p.height / f.pixelsPerUnit) > .01) wrong(p.name + ' has another size in Blocks'); if (l.layers[p.layer] !== p.layerName) wrong(p.name + ' has another layer');
    let q = open.get(p.file); if (!q) { open.clear(); open.set(p.file, q = Picture.open(join(root, p.file))); } let most = 0; for (let y = p.y; y < p.y + p.height; y += 2) for (let x = p.x; x < p.x + p.width; x += 2) most = Math.max(most, q.p[(y * q.w + x) * 4 + 3]); if (most < .1) wrong(p.name + ' is empty'); }
  // The oaks one swings from, as near together as a made World puts their hooks: 7 columns, all turned the same way. Free air round each hook, and between the twigs and the next trunk.
  { const AIR = 1.5, NEXT = 7, WIDE = .45, swing = l.trees.filter(t => t.name.startsWith('oak-swing')), wood = t => { const p = l.parts.find(q => q.name === t.wood), s = Picture.open(join(root, p.file)), per = by.get(p.file).pixelsPerUnit; return { t, spots: (test) => { const list = []; for (let y = p.y; y < p.y + p.height; y++) { const up = (p.y + p.hingeY - y) / per - t.hook.up; if (test(up)) for (let x = p.x; x < p.x + p.width; x++) if (s.p[(y * s.w + x) * 4 + 3] > .3) list.push([(x - p.x - p.hingeX) / per - t.hook.right, up]); } return list; } }; };
    for (const a of swing.map(wood)) { const low = a.spots(up => up > -5 && up < .45), beside = side => Math.min(...low.filter(([x]) => (x - side) * (side ? -1 : 1) > 0 && Math.abs(x - side) > WIDE).map(([x, up]) => Math.hypot(Math.abs(x - side) - WIDE, Math.max(0, Math.abs(up) - .6)))), own = beside(0), next = beside(NEXT), tip = -Math.min(...a.spots(up => up > -.5 && up < 2).map(v => v[0])), bark = Math.max(...a.spots(up => up > -2 && up < .3).map(v => v[0])), left = NEXT - bark - tip;
      say(`${a.t.name}: ${own.toFixed(2)} Blocks of free air from its hook to its own trunk, ${next.toFixed(2)} from the next hook to its bark, ${left.toFixed(2)} from the next tree's twigs to its bark`); if (Math.min(own, next) < AIR) wrong(a.t.name + ': less than ' + AIR + ' Blocks of air beside a hook'); if (left < .1) wrong(a.t.name + ': the twigs of the next tree reach its trunk'); } }
  // Pass 1 has a picture for every letter of the first World but the oak, which stays plain, and no thing in it is painted.
  const first = l.parts.filter(p => p.pass === 1); for (const k of '#hsrwviE-doLDACcKBPt:') if (!first.some(p => p.key === k)) wrong(`pass 1 has nothing for ${k}`); for (const p of first) if (by.get(p.file).look === 'painted' && p.name !== 'painted-soil') wrong(p.name + ' is painted and in pass 1');
  for (const t of l.trees) for (const n of [t.wood, ...t.leaves.map(v => v.part)]) if (!names.has(n)) wrong(`${t.name} needs ${n}`);
  checkIcons(l);
  checkUI(l);
  for (const t of l.sets) for (const n of t.pieces) if (n.part && l.parts.find(p => p.name === n.part)?.pass !== 2) wrong(`${t.name} needs ${n.part} in pass 2`);
  const mb = (v, bytes) => (v * bytes * 4 / 3 / 1048576).toFixed(1), all = look => l.files.filter(f => !f.inTheGame && f.look === look).reduce((s, f) => s + f.width * f.height, 0); say(`${l.files.length} files, ${l.parts.length} parts, ${l.trees.length} trees. In graphics memory with BC7: drawn ${mb(all('drawn'), 1)} MB, painted ${mb(all('painted'), 1)} MB (as they are: ${mb(all('drawn'), 4)} and ${mb(all('painted'), 4)})`); for (const k of [1, 2]) { const f = l.files.filter(q => q.pass === k && !q.inTheGame); say(`pass ${k}: ${f.length} files to copy, ${l.parts.filter(p => p.pass === k).length} parts, ${mb(f.reduce((s, q) => s + q.width * q.height, 0), 1)} MB`); } say(bad ? bad + ' wrong' : 'ok: every file is there, all sides divide by 4, every box lies in its sheet and is not empty'); if (bad) process.exitCode = 1;
}

// ---------------------------------------------------------------- The proof: what stands in the World, by the list alone
async function picture() {
  const { write } = await import('../../sandbox/look/words.mjs'), l = json(join(to, 'first-world.json')), S = 77, W = 1920, H = 1080, page = new Picture(W, H), open = new Map(), sheet = f => { if (!open.has(f)) { if (open.size > 2) open.delete(open.keys().next().value); open.set(f, Picture.open(join(root, f))); } return open.get(f); }, part = n => l.parts.find(p => p.name === n) ?? (() => { throw new Error('No ' + n); })(), words = [], sky = real('#7fa9b4'), deep = real('#46585c');
  for (let i = 0; i < W * H; i++) page.p.set([...(i < W * 640 ? sky : deep), 1], i * 4);
  const lay = (name, x, y, scale = 1) => { const p = part(name), k = p.blocksWide / p.width * S * scale, q = sheet(p.file), w = Math.ceil(p.width * k) + 2, h = Math.ceil(p.height * k) + 2, X = Math.round(x - p.hingeX * k), Y = Math.round(y - p.hingeY * k), s = q.smaller(p.x, p.y, w, h, k); for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { if (i > p.width * k || j > p.height * k || X + i < 0 || Y + j < 0 || X + i >= W || Y + j >= H) continue; const o = (j * w + i) * 4, t = ((Y + j) * W + X + i) * 4, rest = 1 - s.p[o + 3]; for (let c = 0; c < 4; c++) page.p[t + c] = s.p[o + c] + page.p[t + c] * rest; } };
  const floor = 610, tree = (name, x) => { const t = l.trees.find(v => v.name === name); for (const v of t.leaves) if (v.behindTheWood) lay(v.part, x + v.right * S, floor - v.up * S, v.scale); lay(t.wood, x, floor); for (const v of t.leaves) if (!v.behindTheWood) lay(v.part, x + v.right * S, floor - v.up * S, v.scale); };
  tree('oak-low', 345); lay('hook', 345, floor - 5.5 * S); let x = 700; const row = (names, label, wide) => { for (const n of names) lay(n, x + wide / 2, floor); words.push([x + wide / 2, 640, label, 14, '#f3ead2', true]); x += wide + 14; };
  row(['lamp', 'lamp-light'], 'lamp, drawn', 80); row(['painted-lamp', 'painted-lamp-light'], 'painted', 80); row(['workbench'], 'Workbench, drawn', 175); row(['painted-workbench'], 'painted', 175); row(['scrap-heap-1'], 'Scrap, drawn', 105); row(['painted-scrap-heap-1'], 'painted', 110); row(['painted-scrap-heap-2'], 'taken', 110); row(['chest-1'], 'Chest', 95); x = 700;
  const high = 330, stand = (n, label, wide) => { lay(n, x + wide / 2, high); words.push([x + wide / 2, high + 8, label, 14, '#1b2a30', true]); x += wide + 26; }; stand('table', 'Table', 160); stand('chair', 'Chair', 70); stand('bed', 'Bed', 170); stand('door-shut', 'Door, shut', 70); stand('door-open', 'open', 95); stand('chest-2', 'Chest, open', 95); lay('hook', x + 40, high - 50); words.push([x + 40, high + 8, 'Hook', 14, '#1b2a30', true]); x += 106; lay('platform-single', x, high); words.push([x + 39, high + 8, 'Platform', 14, '#1b2a30', true]);
  const G = [['painted-soil', 'Meadow soil, painted'], ['ground-stone', 'Stone'], ['painted-stone', 'Stone, painted'], ['ground-hard', 'Hard stone'], ['ground-silt', 'Silt'], ['ground-rubble', 'Rubble'], ['ground-brass', 'Brass ore'], ['ground-cold-iron', 'Cold iron ore'], ['ground-frame', 'Frame'], ['back-wall-timber', 'Back wall, built'], ['back-wall-natural', 'Back wall, natural']];
  G.forEach(([n, label], i) => { const p = part(n), k = p.blocksWide / p.width * S, s = sheet(p.file).smaller(0, 0, 154, 308, k), X = 16 + i * 172; for (let j = 0; j < 308; j++) for (let c = 0; c < 154; c++) page.p.set(s.p.subarray((j * 154 + c) * 4, (j * 154 + c) * 4 + 4), ((690 + j) * W + X + c) * 4); words.push([X + 77, 1006, label, 14, '#f3ead2', true]); });
  words.push([16, 1046, 'Every picture is taken from its file by first-world.json alone, at true size: 77 pixels for a Block. Made outside Unity.', 15, '#c8d4d6']); const out = join(base, 'pictures/first-world-sheets.png'), raw = join(process.env.TEMP ?? '/tmp', 'first-world-sheets.png'); writePng(raw, page.bytes()); write(raw, out, words); say(out);
}

/** Three oaks of a made World, their hooks 8 and 7 columns apart and 6.5 above the ground: placed by the hooks, by the list alone. */
async function grove() {
  const { write } = await import('../../sandbox/look/words.mjs'), l = json(join(to, 'first-world.json')), S = 77, W = 1920, H = 1080, page = new Picture(W, H), open = new Map(), sheet = f => { if (!open.has(f)) open.set(f, Picture.open(join(root, f))); return open.get(f); }, floor = 1000, sky = real('#8fb6bd'), earth = real('#2d3a28'), words = [];
  for (let i = 0; i < W * H; i++) page.p.set([...(i < W * floor ? sky : earth), 1], i * 4);
  const lay = (name, x, y, scale = 1) => { const p = l.parts.find(q => q.name === name), k = p.blocksWide / p.width * S * scale, q = sheet(p.file), w = Math.ceil(p.width * k) + 2, h = Math.ceil(p.height * k) + 2, X = Math.round(x - p.hingeX * k), Y = Math.round(y - p.hingeY * k), s = q.smaller(p.x, p.y, w, h, k); for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { if (i > p.width * k || j > p.height * k || X + i < 0 || Y + j < 0 || X + i >= W || Y + j >= H) continue; const o = (j * w + i) * 4, t = ((Y + j) * W + X + i) * 4, rest = 1 - s.p[o + 3]; for (let c = 0; c < 4; c++) page.p[t + c] = s.p[o + c] + page.p[t + c] * rest; } };
  const hooks = [[2.5, 'oak-swing-1'], [10.5, 'oak-swing-2'], [17.5, 'oak-swing-1']]; for (const [at, name] of hooks) { const t = l.trees.find(v => v.name === name), x = (at - t.hook.right) * S; for (const v of t.leaves) if (v.behindTheWood) lay(v.part, x + v.right * S, floor - v.up * S, v.scale); lay(t.wood, x, floor + 6); for (const v of t.leaves) if (!v.behindTheWood) lay(v.part, x + v.right * S, floor - v.up * S, v.scale); lay('hook', at * S, floor - t.hook.up * S); words.push([at * S, 1018, 'hook', 14, '#f3ead2', true], [x, 1018, `${name}, foot ${Math.abs(t.hook.right)} aside`, 14, '#f3ead2', true]); }
  words.push([16, 1050, 'True size, 77 pixels for a Block. Trees are placed by their hooks, 8 and 7 columns apart, with their middle 6.5 Blocks above the ground. By first-world.json alone, made outside Unity.', 15, '#c8d4d6']); const out = join(base, 'pictures/oaks-with-hooks.png'), raw = join(process.env.TEMP ?? '/tmp', 'oaks-with-hooks.png'); writePng(raw, page.bytes()); write(raw, out, words); say(out);
}

/** What was drawn last, together: soil with turf, both traps, both Forges, and the icons. */
async function fresh() {
  const { Scene, lamp } = await import('../../sandbox/look/step-1/scene.mjs'), { screen, writePng: write1 } = await import('../../sandbox/look/step-1/canvas.mjs'), { write } = await import('../../sandbox/look/words.mjs'), { onScene, moment } = await import('./traps.mjs'), { lay } = await import('./turf.mjs'), { light, mix, place } = await import('../../sandbox/look/brush.mjs'), { readPng } = await import('./sheet.mjs'), B = 80;
  const rows = ['~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~eeeee~~~~~~~~~e~~~', 'eeeee~eeeeeee~~e~~eeeeeee', 'eeeeeeeeeeeeeeeeeeeeeeeee', '#########################', ',,,,,,,..................', ',,,,,,,..................', ',,,,,,,..................', '#########################', '#########################', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~'], slopes = [[7, 2, 'br'], [11, 2, 'bl']], top = light('#8cc0d0'), low = light('#e6ecca'), panel = light('#18222b');
  const s = new Scene(rows, { slopes, lamps: [...[1, 5, 9, 13, 17, 21].map(x => lamp(x + 0.5, 6.5, 8))], view: (x, y, o) => { for (let k = 0; k < 3; k++) o[k] = y > 10 ? panel[k] : mix(top[k], low[k], Math.min(1, y / 4)); } }), foot = 9, words = [], label = (x, y, text) => words.push([x * 77, y, text, 14, '#f3ead2', true]); lay(s, rows, slopes);
  const put = (name, x, own) => s.piece('stands', name, x, foot, { own }); put('forge-2', 1.7); put('forge-2-light-1', 1.7, true); put('forge-3', 4.9); put('forge-3-light-1', 4.9, true); label(1.7, 704, 'Forge 2, as before'); label(4.9, 704, 'Forge 3');
  const { machine, flying, upright } = onScene(s); for (const [x, t, say] of [[8, -1, 'at rest'], [10.2, 0.4, 'warns'], [12.4, 0.92, 'fires']]) { flying(x, foot, moment(t)); machine(x, foot, t); label(x, 704, say); } upright(19.6, foot, 2); label(19.6, 704, 'Trip thread'); const T = '../../../design-system/art/first-world/traps', at = (n, x, y, o) => s.piece(T, n, x, y, o); at('trip-thread-stake', 21.6, foot - 0.5); at('trip-thread-stake', 23.6, foot - 0.5); at('trip-thread-line-1', 21.6, foot - 0.5); at('trip-thread-line-2', 22.6, foot - 0.5); at('trap-glint', 22.4, foot - 0.5, { own: true });
  const file = join(process.env.TEMP ?? '/tmp', 'first-world-new.png'); write1(file, screen(s.rgb, s.wide, s.high), 1); const page = Picture.open(file).smaller(0, 0, 1924, 1078, 77 / B);
  // Icons as large as their file, and as they are shown in the bag.
  const sheet = readPng(join(root, STEP1, 'icons.png')), list = json(join(root, STEP1, 'icons.json')).parts, pairs = [['silt', 'meadow-soil', 'Silt', 'Meadow soil'], ['snipper-hammer', 'hammer', 'Snipper hammer', 'Hammer'], ['brass-bar', 'cold-iron-bar', 'Brass bar', 'Cold iron'], ['forge-2', 'forge-3', 'Forge 2', 'Forge 3']], paper = { B: 1, W: page.w, H: page.h };
  pairs.forEach((q, i) => [0, 1].forEach(n => { const x = 130 + i * 470 + n * 190; for (const [dx, scale] of [[-24, 1], [46, 0.5]]) place(sheet, list.find(p => p.name === q[n]), { x: x + dx, y: 930, turn: 0, sx: 1, sy: 1, scale }, (k, c, a) => { for (let j = 0; j < 3; j++) page.p[k * 4 + j] += (c[j] - page.p[k * 4 + j]) * a; }, paper); words.push([x, 984, q[n + 2] + (n ? ', new' : ''), 14, n ? '#f3ead2' : '#a9b6bc', true]); }));
  words.push([16, 14, 'Meadow soil with its edges and turf', 17, '#1b2a30'], [16, 862, 'Icons as large as in the file, and as in the bag', 17, '#f3ead2'], [16, 1046, 'True size, 77 pixels for a Block. Forge 3 and the new icons are drawn, to be painted. Made outside Unity.', 15, '#c8d4d6']); const out = join(base, 'pictures/first-world-new.png'); writePng(file, page.bytes()); write(file, out, words); say(out);
}

/** Lamp, Scrap heap and Workbench: before and now, large and at true size in the painted Meadow, by day and in the Dim. */
async function flat() {
  const { shoot, lighting } = await import('./meadow-together.mjs'), { write } = await import('../../sandbox/look/words.mjs'), S = 77, page = new Picture(1920, 1080), ground = real('#7f949d'), words = [], CAM = 300, now = { sheet: Picture.open(join(to, 'objects.png')), parts: json(join(to, 'objects.json')).parts }, old = objects(true);
  for (let i = 0; i < page.p.length; i += 4) page.p.set([...ground, 1], i);
  const lay = ({ sheet, parts }, name, x, foot, k, light) => { const p = parts.find(q => q.name === name), w = Math.ceil(p.width * k), h = Math.ceil(p.height * k), s = sheet.smaller(p.x, p.y, w, h, k), X = Math.round(x - p.hingeX * k), Y = Math.round(foot - p.hingeY * k), m = [1, 1, 1]; for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const o = (j * w + i) * 4, t = ((Y + j) * 1920 + X + i) * 4, a = s.p[o + 3]; if (!a || X + i < 0 || X + i >= 1920) continue; if (light) light(X + i, Y + j, m); for (let c = 0; c < 3; c++) page.p[t + c] = s.p[o + c] * m[c] + page.p[t + c] * (1 - a); } };
  [[old, 0, 'As painted'], [now, 960, 'Now']].forEach(([from, x, text]) => { for (const [name, at] of [['lamp', 75], ['lamp-light', 75], ['scrap-heap-1', 250], ['scrap-heap-2', 480], ['workbench', 762]]) lay(from, name, x + at, 262, 1.05); words.push([x + 16, 14, text, 17, '#10202a']); });
  for (const [night, top] of [[0, 300], [1, 692]]) { const view = shoot(night, CAM, 0), grid = lighting(night, CAM), from = 524, high = 388; page.p.set(view.p.subarray(from * 1920 * 4, (from + high) * 1920 * 4), top * 1920 * 4); const light = (x, y, m) => { const o = ((y - top + from >> 1) * 960 + (x >> 1)) * 3; for (let k = 0; k < 3; k++) m[k] = grid[o + k]; }, y = 752 - from + top; lay(now, 'scrap-heap-1', 716, y, S / PER, light); lay(now, 'lamp', 960, y, S / PER, light); lay(now, 'lamp-light', 960, y, S / PER); lay(now, 'workbench', 356, 831 - from + top, S / PER, light); words.push([16, top + 12, night ? 'In the Dim' : 'By day, at true size. The right one of the two lamps is the one of the approved trial', 17, night ? '#f3ead2' : '#10202a']); }
  const seen = new Picture(1920, 780); seen.p.set(page.p.subarray(300 * 1920 * 4)); const c = colours(seen); say(`the whole Meadow with them, by day and in the Dim: nearest to a danger ${c.least.toFixed(1)} (${c.of})`); if (c.least < 8) process.exitCode = 1;
  const out = join(base, 'pictures/flat-objects.png'), raw = join(process.env.TEMP ?? '/tmp', 'flat-objects.png'); writePng(raw, page.bytes()); write(raw, out, words); say(out);
}

/** The stall by day and in the Dim, by the list alone: two of its own size, and once twice as large. */
async function stands() {
  const { write } = await import('../../sandbox/look/words.mjs'), { figure, sheet: puppet } = await import('./gulp-crumb.mjs'), { CrumbPuppet } = await import('../art/gulp-crumb/motion.mjs'), l = json(join(to, 'first-world.json')), set = l.sets.find(s => s.name === 'crumbs-stall'), page = new Picture(1280, 560), words = [], crumb = puppet('crumb');
  const at = (x0, wide, foot, S, night) => {
    const sky = real(night ? '#1a2c40' : '#a9c4bf'), soil = real(night ? '#15110f' : '#463527'), shade = night ? [.62, .5, .34] : [1, 1, 1]; for (let y = 0; y < page.h; y++) for (let x = x0; x < x0 + wide; x++) page.p.set([...(y < foot ? sky : soil), 1], (y * page.w + x) * 4);
    for (const n of set.pieces) { const x = x0 + wide / 2 + n.right * S, y = foot - n.up * S; if (n.who) { const c = new CrumbPuppet(crumb.rig); c.play(n.move); for (let i = 0; i < 240; i++) c.update(1 / 240); figure(page, crumb, { ...c.parts(), faces: -1 }, x, y, S, shade); continue; } const p = l.parts.find(q => q.name === n.part), k = S / l.files.find(f => f.file === p.file).pixelsPerUnit, q = Picture.open(join(root, p.file)); const m = p.ownLight ? [1, 1, 1] : shade, d = alone(q, [p.x, p.y, p.x + p.width, p.y + p.height], 0), u = new Picture(d.w, d.h); u.p.set(d.p); put(page, tinted(u, m), [0, 0, d.w, d.h], [p.hingeX, p.hingeY], x, y, k); }
  };
  const tinted = (q, m) => { for (let i = 0; i < q.p.length; i++) if (i % 4 < 3) q.p[i] *= m[i % 4]; return q; };
  at(0, 330, 420, 77, false); at(330, 330, 420, 77, true); at(660, 620, 480, 160, false); words.push([165, 500, 'At game size, by day', 15, '#f3ead2', true], [495, 500, 'In lamplight', 15, '#f3ead2', true], [970, 520, 'As large as the file: 160 pixels a Block', 15, '#f3ead2', true]);
  const out = join(base, 'pictures/first-world-stall.png'), raw = join(process.env.TEMP ?? '/tmp', 'first-world-stall.png'); writePng(raw, page.bytes()); write(raw, out, words); say(out);
}

// ---------------------------------------------------------------- For Unity
/** Copies every picture that is not in the game yet, with a list in the one form that PictureSheet reads, and with the settings that Unity must import it with. A .meta that is there already stays, for its id is used elsewhere. */
function toUnity(folder, pass = 2) {
  if (!folder) throw new Error('Say where to: first-world.mjs copy FOLDER'); const l = json(join(to, 'first-world.json')), out = resolve(folder), like = plainText(join(root, GAME, 'Drawn/signs.png.meta')), plain = plainText(join(root, GAME, 'Drawn/signs.json.meta')), id = withId;
  const meta = (file, text) => { if (!existsSync(file + '.meta')) writeFileSync(file + '.meta', text); }; let many = 0, lists = 0;
  for (const dir of ['Drawn', 'World']) { mkdirSync(join(out, dir), { recursive: true }); meta(join(out, dir), id('fileFormatVersion: 2\nguid: 0\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n', dir)); }
  for (const f of l.files) {
    if (f.inTheGame || f.pass > pass) continue; const file = join(out, f.sheet); copyFileSync(join(root, f.file), file + '.png'); many++; meta(file + '.png', metaOf(f, like));
    if (f.motion) {
      copyFileSync(join(root, f.motion), file + '-motion.json');
      meta(file + '-motion.json', id(plain, f.sheet + '-motion.json'));
    }
    if (f.repeats || f.isMask) continue; const own = json(join(root, f.list)), parts = own.parts ?? l.parts.filter(p => p.sheet === f.sheet).map(p => ({ name: p.picture, x: p.x, y: p.y, width: p.width, height: p.height, hingeX: p.hingeX, hingeY: p.hingeY })); if (!Number.isInteger(f.pixelsPerUnit)) throw new Error(f.sheet + ': PictureSheet reads whole pixels for a Block only');
    writeFileSync(file + '.json', JSON.stringify({ name: basename(f.sheet), pixelsPerUnit: f.pixelsPerUnit, width: f.width, height: f.height, parts }) + '\n'); meta(file + '.json', id(plain, f.sheet + '.json')); lists++;
  }
  copyFileSync(join(to, 'first-world.json'), join(out, 'World/first-world.json')); meta(join(out, 'World/first-world.json'), id(plain, 'World/first-world.json')); say(`${many} pictures, ${lists} lists of parts and first-world.json, each with its .meta, in ${out}`);
}

const what = process.argv[2]; if (what === 'objects') objects(); else if (what === 'stall') stall(); else if (what === 'stands') await stands(); else if (what === 'list') { writeFileSync(join(to, 'first-world.json'), text()); writeFileSync(PAGE, page1()); say('art/first-world/first-world.json, unity-pictures.md'); } else if (what === 'check') check(); else if (what === 'picture') await picture(); else if (what === 'oaks') await grove(); else if (what === 'new') await fresh(); else if (what === 'flat') await flat(); else if (what === 'copy') toUnity(process.argv[3], +(process.argv[4] ?? 2)); else say('objects, stall, stands, list, check, picture, oaks, new, flat or copy FOLDER PASS');
