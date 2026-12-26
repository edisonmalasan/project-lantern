// The pictures for the first evening in Unity: cuts the last passed paintings and writes one list of all of them. Plain Node: no Unity, no browser.
//   node docs/design-system/tools/first-world.mjs objects     art/first-world/objects.png and .json: painted lamp, Scrap heap and Workbench
//   node docs/design-system/tools/first-world.mjs list        art/first-world/first-world.json, the list for the programmer
//   node docs/design-system/tools/first-world.mjs check       is every file there, does every side divide by 4, does every box lie in its sheet, is the list up to date
//   node docs/design-system/tools/first-world.mjs picture     pictures/first-world-sheets.png: each part, taken from its file by the list alone
//   node docs/design-system/tools/first-world.mjs oaks        pictures/oaks-with-hooks.png: a grove of a made World, each bough over its hook
// Where the numbers for the cuts come from: painted-first-minutes.md. What is on the list and why: first-world-sheets.md.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Picture, alone, cut } from './painted.mjs';
import { colours } from './hill-ram.mjs';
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
function objects() {
  const open = name => cut(join(base, name)), lamp = open('first-lamp-2.png'), scrap = open('first-scrap-1.png'), bench = open('first-workbench-1.png'), z = PER / 77, L = PER / 800;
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
  mkdirSync(to, { recursive: true }); writePng(join(to, 'objects.png'), sheet.bytes()); writeFileSync(join(to, 'objects.json'), JSON.stringify({ name: 'objects', pixelsPerUnit: PER, width: wide, height: high, parts }, null, 1) + '\n'); say('art/first-world/objects.png', wide, 'x', high);
}

// ---------------------------------------------------------------- The list
/** What lies over what, back to front. The number in the list is the place here. */
const LAYERS = ['sky', 'clouds', 'far hills', 'middle hills', 'hedges', 'back wall', 'back wall edge', 'plants and trees', 'objects', 'ground', 'ground edge', 'on the ground', 'mobs', 'thread', 'players', 'signs'];
const STEP1 = 'docs/sandbox/look/step-1/', CUTS = 'docs/design-system/art/meadow-cuts/', AGAIN = 'docs/design-system/art/meadow-repaint-1/', OWN = 'docs/design-system/art/first-world/', MOVING = 'docs/design-system/art/gulp-crumb/', GAME = 'game/Assets/Lantern/Resources/';
const png = file => { const b = readFileSync(join(root, file)); if (b.toString('latin1', 1, 4) !== 'PNG') throw new Error(file + ' is no picture here (git lfs pull?)'); return [b.readUInt32BE(16), b.readUInt32BE(20)]; };
function list() {
  const files = [], parts = [], file = (path, look, per, more = {}) => { const [width, height] = png(path); files.push({ file: path, look, width, height, pixelsPerUnit: per, compressed: true, repeats: false, inTheGame: path.startsWith(GAME), ...more }); return { path, look, per, width, height }; };
  const part = (f, name, layer, x, y, width, height, hingeX, hingeY, more = {}) => { if (!LAYERS.includes(layer)) throw new Error('No layer ' + layer); parts.push({ name, file: f.path, key: '', x, y, width, height, hingeX: round(hingeX), hingeY: round(hingeY), blocksWide: round(width / f.per), blocksHigh: round(height / f.per), layer: LAYERS.indexOf(layer), layerName: layer, ownLight: false, compressed: files.find(q => q.file === f.path).compressed, ...more }); };
  // Large drawings and paintings that repeat every 16 Blocks. 0,0 is the lower left corner.
  const fill = (path, name, look, per, layer, key) => { const f = file(path, look, per, { repeats: true }); part(f, name, layer, 0, 0, f.width, f.height, 0, f.height, { key }); };
  for (const [name, key] of [['stone', '#'], ['hard', 'h'], ['silt', 's'], ['rubble', 'r'], ['brass', 'v'], ['cold-iron', 'i'], ['frame', 'E']]) fill(`${STEP1}ground-${name}.png`, 'ground-' + name, 'drawn', 80, 'ground', key);
  fill(CUTS + 'earth-cuts.png', 'painted-soil', 'painted', 72.5, 'ground', 'd'); fill(CUTS + 'stone-cuts.png', 'painted-stone', 'painted', 72.5, 'ground', '#');
  fill(STEP1 + 'ground-wall.png', 'back-wall-natural', 'drawn', 80, 'back wall', ''); fill(STEP1 + 'ground-wall-built.png', 'back-wall-timber', 'drawn', 80, 'back wall', '');
  // Sheets that already have a list in the form of PictureSheet: take from it what the first World needs.
  const from = (dir, sheet, look, wanted, before = '', more) => { const s = json(join(root, dir, sheet + '.json')), f = file(`${dir}${sheet}.png`, look, s.pixelsPerUnit, { list: `${dir}${sheet}.json`, ...more }), left = new Set(wanted.flatMap(w => w[0])); for (const p of s.parts) for (const [names, layer, key = '', own = false] of wanted) if (names.includes(p.name)) { part(f, before + p.name, layer, p.x, p.y, p.width, p.height, p.hingeX, p.hingeY, { key, ownLight: own }); left.delete(p.name); } if (left.size) throw new Error(`${sheet} has no ${[...left]}`); };
  const many = (name, n) => Array.from({ length: n }, (_, i) => `${name}-${i + 1}`), every = (dir, sheet) => json(join(root, dir, sheet + '.json')).parts.map(p => p.name);
  from(STEP1, 'ground', 'drawn', [[many('built-timber', 3), 'ground', 'w'], [['cap-timber'], 'ground edge', 'w'], [['platform-left', 'platform-middle', 'platform-right', 'platform-single'], 'ground', '-'], [many('stone-large', 8), 'ground', 'r'], [[...many('crack-firm', 3), ...many('crack-loose', 3)], 'ground edge'], [many('grass', 4), 'ground edge', 'd']]);
  from(STEP1, 'marks', 'drawn', [[['aim', 'aim-far', 'aim-no'], 'signs', '', true], [['glint'], 'signs', '', true], [many('crumb', 9), 'on the ground']]);
  from(STEP1, 'stands', 'drawn', [[['lamp'], 'objects', 'L'], [['lamp-light'], 'objects', 'L', true], [['lamp-mine'], 'signs', '', true], [['door-shut', 'door-open'], 'objects', 'D'], [['table'], 'objects', 'A'], [['chair'], 'objects', 'C'], [many('chest', 3), 'objects', 'c'], [['workbench'], 'objects', 'K'], [['bed'], 'objects', 'B'], [many('scrap-heap', 2), 'objects']]);
  from(STEP1, 'icons', 'drawn', [[['stone', 'rubble', 'silt', 'timber', 'brass-ore', 'hard-stone', 'cold-iron-ore', 'lamp', 'platform', 'workbench', 'chest', 'door', 'table', 'chair', 'bed', 'hook', 'scrap', 'scrap-pick', 'axe', 'stray-hand', 'bell-pick'], 'signs', '', true]], 'icon-');
  from(OWN, 'objects', 'painted', [[['lamp'], 'objects', 'L'], [['lamp-light'], 'objects', 'L', true], [many('scrap-heap', 2), 'objects'], [['workbench'], 'objects', 'K']], 'painted-');
  from(GAME + 'Drawn/', 'signs', 'drawn', [[['hook'], 'objects', 'o', true]]);
  // All edge sheets have the same 52 places, so one list serves them all, and their masks too.
  for (const [name, layer] of [['stone'], ['hard'], ['silt'], ['rubble'], ['ore'], ['frame'], ['wall', 'back wall edge']]) for (const mask of ['', '-mask']) file(`${STEP1}edge-${name}${mask}.png`, 'drawn', 80, { list: `${STEP1}edge-${name}.json`, layer: LAYERS.indexOf(layer ?? 'ground edge'), isMask: !!mask });
  // Cut paintings with boxes from edge to edge and pivots on the sheet.
  const boxes = (path, before, per, layer, more) => { const s = json(join(root, path + '.json')), f = file(path + '.png', 'painted', per, { list: path + '.json' }); for (const [name, c] of Object.entries(s)) if (c?.box) { const [l, t, r, b] = c.box; part(f, before + name, layer, l, t, r - l, b - t, c.pivot[0] - l, c.pivot[1] - t, more); } };
  boxes(CUTS + 'oak-wood', 'oak-wood-', 77, 'plants and trees', { key: 'T' }); boxes(CUTS + 'oak-swing-wood', 'oak-wood-', 77, 'plants and trees', { key: 'T' }); boxes(AGAIN + 'oak-cuts', 'oak-leaves-', 77, 'plants and trees', { key: 'T' });
  for (const [sheet, layer] of [['clouds', 'clouds'], ['far', 'far hills'], ['middle', 'middle hills'], ['mill', 'middle hills'], ['hedges', 'hedges'], ['flowers', 'plants and trees'], ['hazel', 'plants and trees'], ['buried', 'ground']]) boxes(CUTS + sheet + '-cuts', sheet + '-', 77, layer);
  for (const who of ['gulp', 'crumb']) from(MOVING, who, 'painted', [[every(MOVING, who), 'mobs']], who + '-');
  // Which leaves hang on which oak, and where. Places are from the foot of the tree, right and up, in Blocks.
  // hook: the middle of its hook, from the foot too. The low oak carries it in its crown. All others under the lowest bend of the long bough: the hook's drawing reaches 0.7 up, and 0.1 of that lies behind the wood.
  const { points: { hook: bend }, pivot: thick } = json(join(base, 'art/meadow-cuts/wood-cuts.json')).hook, hangs = o => { const b = o.boughs.find(q => q.piece === 'hook'); return b ? { right: round(b.at[0] + (bend[0] - thick[0]) * b.scale / 77), up: round(b.at[1] - (bend[1] - thick[1]) * b.scale / 77 - .6) } : { right: 0, up: 5.5 }; };
  const { about: _, ...oaks } = json(join(base, 'art/meadow-cuts/oak-trees.json')), trees = Object.entries(oaks).map(([name, o]) => ({ name: 'oak-' + name, wood: 'oak-wood-' + name, hook: hangs(o), leaves: o.leaves.map(l => ({ part: 'oak-leaves-' + l.piece, right: l.at[0], up: l.at[1], scale: l.scale, flip: !!l.flip, sway: l.sway, behindTheWood: !!l.back })) }));
  const about = 'Made by tools/first-world.mjs list. Never edit by hand. x, y, width, height: the box, in pixels from the upper left of the sheet. hingeX, hingeY: the point the picture is placed and turned by, from the upper left of the box. That is the form PictureSheet reads. blocksWide, blocksHigh: how large it is in the World at scale 1. layer: the place in layers, back to front. key: its letter in first-playtest-world.md. ownLight: darkness does not dim it. compressed: BC7 (High Quality). Players are not in this list: Resources/Figures stays uncompressed.';
  return { about, layers: LAYERS, files, parts, trees };
}
const text = () => { const { about, layers, files, parts, trees } = list(), rows = a => '[\n' + a.map(v => '  ' + JSON.stringify(v)).join(',\n') + '\n ]'; return `{\n "about": ${JSON.stringify(about)},\n "layers": ${JSON.stringify(layers)},\n "files": ${rows(files)},\n "parts": ${rows(parts)},\n "trees": ${rows(trees)}\n}\n`; };

// ---------------------------------------------------------------- Does it hold?
function check() {
  let bad = 0; const wrong = s => { bad++; say('WRONG:', s); }, file = join(to, 'first-world.json'), l = JSON.parse(readFileSync(file, 'utf8')); if (readFileSync(file, 'utf8').replaceAll('\r', '') !== text()) wrong('the list is older than the sheets: run it again with `list`');
  const by = new Map(), names = new Set(); for (const f of l.files) { by.set(f.file, f); if (!existsSync(join(root, f.file))) { wrong(f.file + ' is missing'); continue; } const [w, h] = png(f.file); if (w !== f.width || h !== f.height) wrong(`${f.file} is ${w} x ${h}`); if (f.compressed && (w % 4 || h % 4)) wrong(`${f.file}: ${w} x ${h} does not divide by 4`); if (f.list && !existsSync(join(root, f.list))) wrong(f.list + ' is missing'); }
  const open = new Map(); for (const p of l.parts) { if (names.has(p.name)) wrong(p.name + ' is there twice'); names.add(p.name); const f = by.get(p.file); if (!f) { wrong(`${p.name}: ${p.file} is not among the files`); continue; } if (p.x < 0 || p.y < 0 || p.x + p.width > f.width || p.y + p.height > f.height) wrong(`${p.name} reaches out of ${p.file}`); if (Math.abs(p.blocksWide - p.width / f.pixelsPerUnit) > .01 || Math.abs(p.blocksHigh - p.height / f.pixelsPerUnit) > .01) wrong(p.name + ' has another size in Blocks'); if (l.layers[p.layer] !== p.layerName) wrong(p.name + ' has another layer');
    let q = open.get(p.file); if (!q) { open.clear(); open.set(p.file, q = Picture.open(join(root, p.file))); } let most = 0; for (let y = p.y; y < p.y + p.height; y += 2) for (let x = p.x; x < p.x + p.width; x += 2) most = Math.max(most, q.p[(y * q.w + x) * 4 + 3]); if (most < .1) wrong(p.name + ' is empty'); }
  for (const t of l.trees) for (const n of [t.wood, ...t.leaves.map(v => v.part)]) if (!names.has(n)) wrong(`${t.name} needs ${n}`);
  const mb = (v, bytes) => (v * bytes * 4 / 3 / 1048576).toFixed(1), all = look => l.files.filter(f => !f.inTheGame && f.look === look).reduce((s, f) => s + f.width * f.height, 0); say(`${l.files.length} files, ${l.parts.length} parts, ${l.trees.length} trees. In graphics memory with BC7: drawn ${mb(all('drawn'), 1)} MB, painted ${mb(all('painted'), 1)} MB (as they are: ${mb(all('drawn'), 4)} and ${mb(all('painted'), 4)})`); say(bad ? bad + ' wrong' : 'ok: every file is there, all sides divide by 4, every box lies in its sheet and is not empty'); if (bad) process.exitCode = 1;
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

const what = process.argv[2]; if (what === 'objects') objects(); else if (what === 'list') { writeFileSync(join(to, 'first-world.json'), text()); say('art/first-world/first-world.json'); } else if (what === 'check') check(); else if (what === 'picture') await picture(); else if (what === 'oaks') await grove(); else say('objects, list, check, picture or oaks');
