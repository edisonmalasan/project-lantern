// The boat, the apple tree, the empty plot, the signposts and the memory lamp: their sheet, its list and the picture that shows them.
//   node docs/design-system/tools/world-things.mjs          make all three
//   node docs/design-system/tools/world-things.mjs check    are they up to date; do they stand, carry and leave room as the rules say; are outlines and danger colours far enough apart
import assert from 'node:assert/strict';
import { readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, chain, lay, move, sized } from './painted.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { background } from './trap-views.mjs';
import { save, spirit } from './side-ground-view.mjs';
import { light } from './night-twin-view.mjs';
import { sheetCuts } from './peg-view.mjs';
import { real } from './drawn.mjs';
import { APPLES, hook, things } from './world-thing-parts.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const file = path('art/first-world/world-things'), width = 1648, height = 1248, B = 77;
const action = process.argv[2] ?? 'make'; assert(['make', 'check'].includes(action) && process.argv.length < 4, 'Use no word, or check');
const places = {
  'apple-tree': [4, 4], boat: [812, 4], 'plot-chimney': [812, 500], 'signpost-whitewood': [1012, 500], 'signpost-dunes': [1260, 500],
  'plot-doorstep': [812, 852], 'plot-note': [1020, 852], 'memory-lamp': [1172, 852], 'memory-lamp-light': [1324, 852], 'memory-lamp-reel': [1476, 852], apple: [1572, 852], 'plot-footing': [812, 1036]
};
// Where each piece stands in its object: columns from the object's lowest left Spot to the hinge, on the floor.
const put = {
  boat: [['boat', 2.5]], 'apple-tree': [['apple-tree', .5]], signpost: [['signpost-whitewood', .5], ['signpost-dunes', .5]], 'memory-lamp': [['memory-lamp', .5], ['memory-lamp-light', .5], ['memory-lamp-reel', 1.05]],
  'empty-plot': [['plot-footing', 1], ['plot-footing', 3, true], ['plot-footing', 5], ['plot-footing', 7, true], ['plot-doorstep', 1.5], ['plot-note', 2.5], ['plot-chimney', 6.5]]
};

function build() {
  const data = Buffer.alloc(width * height * 4), parts = [];
  for (const { name, w, h, hingeX, ownLight = false, draw } of things) {
    const [x, y] = places[name], q = draw().bytes(); assert(q.width === w && q.height === h, name);
    assert([x, y, w, h].every(v => v % 4 === 0) && x + w <= width - 4 && y + h <= height - 4, name + ' off the grid or the sheet');
    for (const o of parts) assert(x + w + 4 <= o.x || o.x + o.width + 4 <= x || y + h + 4 <= o.y || o.y + o.height + 4 <= y, name + ' touches ' + o.name);
    for (let v = 0; v < h; v++) q.data.copy(data, ((y + v) * width + x) * 4, v * w * 4, (v + 1) * w * 4);
    parts.push({ name, x, y, width: w, height: h, hingeX, hingeY: h, ownLight });
  }
  const objects = Object.fromEntries(Object.entries(put).map(([k, v]) => [k, v.map(([part, x, turned = false]) => ({ part, x, turned }))]));
  // Blocks from the foot of the trunk to the middle of the hook, and of each apple while it hangs.
  const tree = things.find(t => t.name === 'apple-tree'), at = (x, y) => [(x - tree.hingeX) / 160, (tree.h - y) / 160];
  return { png: { width, height, data }, list: { name: 'world-things', pixelsPerUnit: 160, width, height, parts, objects, hook: at(hook.x, hook.y), apples: APPLES.map(v => at(...v)) } };
}

const made = build();
if (action === 'make') { writePng(file + '.png', made.png); writeFileSync(file + '.json', JSON.stringify(made.list, null, 2) + '\n'); }
assert.deepEqual(JSON.parse(readFileSync(file + '.json')), JSON.parse(JSON.stringify(made.list)), 'Rebuild the list');
assert(readPng(file + '.png').data.equals(made.png.data), 'Rebuild the sheet');
const cuts = new Map([...sheetCuts('art/first-world/world-things'), ...sheetCuts('../sandbox/look/step-1/stands', ['lamp', 'lamp-light', 'lamp-post', 'lamp-post-light', 'practice-dummy-1', 'practice-dummy-2', 'dinner-bell-1', 'dinner-bell-2'])]);
const signs = path('../../game/Assets/Lantern/Resources/Drawn/signs'), hookCut = (() => { const p = JSON.parse(readFileSync(signs + '.json')).parts.find(v => v.name === 'hook'), q = new Picture(p.width, p.height); lay(q, Picture.open(signs + '.png'), move(-p.x, -p.y)); return { ...p, q }; })();
const show = (page, name, x, y, dark = 1, turned = false, k = B / 160) => { const p = cuts.get(name); lay(page, p.q, chain(move(x, y), chain(sized(turned ? -k : k, k), move(-p.hingeX, -p.hingeY))), { dark: p.ownLight || name.endsWith('-light') ? 1 : dark }); };
const showObject = (page, name, x, y, dark, skip = () => false) => { for (const [part, at, turned] of put[name]) if (!skip(part)) show(page, part, x + at * B, y, dark(x + at * B), turned); };
const showHook = (page, x, y) => lay(page, hookCut.q, chain(move(x, y), chain(sized(.62 * B / hookCut.height), move(-hookCut.width / 2, -hookCut.height / 2))));

const wrong = [], need = (ok, words) => ok || wrong.push(words);
check(); outlines(); proof();
assert(!wrong.length, '\n' + [...new Set(wrong)].join('\n'));

function check() {
  const levels = ['meadow', 'city'].map(land => [false, true].flatMap(dim => Array.from({ length: 66 }, (_, i) => light(land, dim, (i % 11) / 10, Math.floor(i / 11) / 5)))), lows = Array(6).fill(Infinity);
  for (const p of made.list.parts) {
    const { q } = cuts.get(p.name), at = (x, y) => q.p[(y * q.w + x) * 4 + 3];
    if (p.name !== 'plot-footing') for (let y = 0; y < q.h; y++) need(at(0, y) < .02 && at(q.w - 1, y) < .02, p.name + ' is cut off at a side');
    for (let x = 0; x < q.w; x++) need(at(x, 0) < .02, p.name + ' is cut off above');
    if (!p.ownLight && !['apple', 'memory-lamp-reel'].includes(p.name)) { let n = 0; for (let x = 0; x < q.w; x++) n += at(x, q.h - 1) > .5; need(n > 12, p.name + ' does not stand on the floor'); }
    const found = p.ownLight ? [nearestDanger(q, [[1, 1, 1]])] : [nearestDanger(q, [[1, 1, 1]]), nearestDanger(q, [[1 / 3, 1 / 3, 1 / 3]]), nearestDanger(q, [[1.21, .97, .73]]), minDanger66(q), ...levels.map(l => nearestDanger(q, l))];
    found.forEach((r, i) => { lows[i] = Math.min(lows[i], r.best); need(r.best >= 8, `${p.name} within ${r.best.toFixed(2)} of ${r.of} in light ${i}`); });
  }
  console.log(made.list.parts.length + ' cuts. Nearest danger (raw, third, lamp, 66, Meadow 132, City 132): ' + lows.map(v => v.toFixed(2)).join(' / '));
  // The boat: a level Platform, 5 Blocks wide and exactly 3 high, with room under it for two bodies 1.6 high side by side, a Block each and one between.
  { const { q, hingeX, hingeY } = cuts.get('boat'), at = (x, y) => q.p[(y * q.w + x) * 4 + 3]; let off = 0;
    for (let x = hingeX - 396; x < hingeX + 396; x++) { let y = 0; while (at(x, y) < .5) y++; off = Math.max(off, Math.abs(y - (hingeY - 480))); }
    let left = hingeX, right = hingeX; const free = x => { for (let y = hingeY - 256; y < hingeY; y++) if (at(x, y) > .1) return false; return true; };
    while (free(left - 1)) left--; while (free(right + 1)) right++;
    console.log(`Boat: its top is at most ${off} of 160 px off 3 Blocks. Between the inner oars ${((right - left) / 160).toFixed(2)} Blocks are free, 1.6 high.`);
    need(off <= 2, 'The boat is no level Platform'); need(right - left >= 320, 'Too little room under the boat'); }
  // The tree: nothing round its hook but the bough from which that hangs.
  { const { q } = cuts.get('apple-tree'); let near = Infinity; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .1 && (y > hook.y || Math.abs(x - hook.x) > 80)) near = Math.min(near, Math.hypot(x - hook.x, y - hook.y));
    console.log(`Apple tree: hook ${made.list.hook[1]} Blocks up, ${made.list.hook[0]} aside; leaves stay ${(near / 160).toFixed(2)} Blocks from its middle.`);
    need(made.list.hook[0] === 0 && made.list.hook[1] === 6.5 && near >= 64, 'The hook is not where the rules have it, or not clear'); }
}

/** Each thing alone as a shape, with what it could be taken for. */
function outlines() {
  const names = ['signpost-whitewood', 'signpost-dunes', 'plot-note', 'plot-doorstep', 'memory-lamp', 'plot-chimney', 'lamp', 'lamp-post', 'dinner-bell-1', 'practice-dummy-1'];
  const masks = names.map(name => { const q = new Picture(160, 260); show(q, name, 80, 258); return Uint8Array.from({ length: q.w * q.h }, (_, i) => q.p[i * 4 + 3] >= .5); });
  const pairs = masks.flatMap((m, i) => masks.slice(0, i).map((n, j) => { let any = 0, not = 0; m.forEach((v, k) => { any += v | n[k]; not += v ^ n[k]; }); return [100 * not / any, names[j], names[i]]; })).sort((a, b) => a[0] - b[0]);
  console.log('Nearest outlines: ' + pairs.slice(0, 3).map(([d, a, b]) => `${a} and ${b} ${d.toFixed(1)}%`).join(' · '));
  need(pairs[0][0] >= 25, 'Outlines too alike');
}

function proof() {
  const w = 37 * B, floor = 640, h = floor + 50, head = 60, rows = [['Bright', 'meadow', false], ['Dim', 'meadow', true], ['Dim, by lamplight', 'meadow', true], ['Grey at one-third light', 'city', false], ['Outlines alone', 'city', false]];
  const all = new Picture(w, head + rows.length * h), ink = [...real('#0b111b'), 1], mist = '#c7d5d8', labels = [[20, 10, 'Things that stand in the World', 26, '#f3ead2'], [w - 177, 17, '77 px per Block', 16, mist]];
  for (let i = 0; i < all.p.length; i += 4) all.p.set(ink, i);
  rows.forEach(([title, land, dim], n) => {
    const flat = n === 4, warm = n === 2, memoryAt = 29.4, lamps = warm ? [1, 4, 8.5, 12, 16, 19.5, 23, 26.5, memoryAt + .5, 32.6, 36] : [memoryAt + .5, 32.6], y = head + n * h;
    const page = flat ? new Picture(w, h) : background(w, h, floor, dim, lamps);
    const dark = x => flat ? 1 : light(land, dim, warm ? .36 : 1, dim ? Math.max(0, 1 - Math.min(...lamps.map(l => Math.abs(x / B - l))) / 7) : 0);
    const say = (x, s) => labels.push([x * B, y + floor + 17, s, 15, mist, true]), glow = dim ? .3 : .075, who = (name, x, up = 0) => spirit(page, name, x * B, floor - up * B, 'idle', flat ? 0 : glow);
    who('wick', .8); say(.8, 'Wick');
    showObject(page, 'boat', 1.9 * B, floor, dark); who('tallow', 3.9); who('reed', 5.3); who('glim', 5, 3); say(4.4, 'Boat   /   room for two, one on top');
    // As it comes out of him, and as it stands ever after. The apples lie 1 and 3 columns from the trunk.
    for (const [x, hangs] of [[9.6, true], [15.4, false]]) {
      showObject(page, 'apple-tree', (x - .5) * B, floor, dark); if (!flat) showHook(page, x * B, floor - 6.5 * B); else showHook(page, x * B, floor - 6.5 * B);
      const p = cuts.get('apple'); for (const [i, [u, v]] of made.list.apples.entries()) { const X = hangs ? x + u : x + [-3, -1, 1, 3][i]; show(page, 'apple', X * B, floor - (hangs ? v * B - p.height * B / 320 : 0), dark(X * B)); }
    }
    say(9.6, 'Apple tree   /   as he spits it out'); say(15.4, 'Its apples have fallen');
    showObject(page, 'empty-plot', 18.9 * B, floor, dark); say(20.4, 'Doorstep'); say(21.4, 'Note'); say(25.4, 'Chimney'); say(23.3, 'Empty plot');
    show(page, 'signpost-whitewood', 27.8 * B - 8, floor, dark(27.8 * B)); say(27.6, 'To the Whitewood'); 
    const m = memoryAt; for (const [x, has] of [[m, false], [m + 1.7, true]]) { showObject(page, 'memory-lamp', x * B, floor, dark, part => part.endsWith('reel') && has); }
    say(m + 1.2, 'Memory lamp   /   Reel taken');
    show(page, 'signpost-dunes', 33 * B, floor, dark(33 * B), true); say(33.1, 'To the Dunes');
    show(page, 'lamp-post', 34.6 * B, floor, dark(34.6 * B)); if (!flat) show(page, 'lamp-post-light', 34.6 * B, floor);
    show(page, 'dinner-bell-1', 35.5 * B, floor, dark(35.5 * B)); show(page, 'practice-dummy-1', 36.3 * B, floor, dark(36.3 * B)); say(35.6, 'Drawn before');
    if (n === 3) for (let j = 0; j < page.p.length; j += 4) page.p.fill((page.p[j] * .2126 + page.p[j + 1] * .7152 + page.p[j + 2] * .0722) / 3, j, j + 3);
    if (flat) { const c = real('#93a5ab'); for (let j = 0; j < page.p.length; j += 4) { const a = page.p[j + 3]; for (let k = 0; k < 3; k++) page.p[j + k] = c[k] * a + ink[k] * (1 - a); page.p[j + 3] = 1; } }
    all.p.set(page.p, y * w * 4); labels.push([18, y + 9, title, 16, '#ffffff']);
  });
  if (action === 'make') save(all, 'world-things', labels);
  const saved = readPng(path('pictures/world-things.png')), expected = all.bytes(); assert.deepEqual([saved.width, saved.height], [w, all.h]);
  for (let n = 0; n < rows.length; n++) { const a = 4 * w * (head + n * h + 34), b = 4 * w * (head + n * h + floor + 12); need(expected.data.subarray(a, b).equals(saved.data.subarray(a, b)), 'Stale picture, row ' + n); }
}
