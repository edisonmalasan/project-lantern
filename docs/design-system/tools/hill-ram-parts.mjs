// node docs/design-system/tools/hill-ram-parts.mjs
// Keep the old colour trial in painted/ reproducible. Only its approved C and D cuts carry over.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { sheet } from '../../sandbox/look/step-1/canvas.mjs';
import { Picture, lay, move } from './painted.mjs';
import { coolWarm } from './painted-light.mjs';
import { PER } from './hill-ram.mjs';
const id = process.argv[2] ?? 'hill-ram';
const { motions, prepare } = await import('./' + id + '-motion.mjs');

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const json = name => JSON.parse(readFileSync(path(name + '.json')));
const cuts = [];

// Leave room on every side for filtering. Hinge coordinates include that margin.
function pack(name, picture, x, y) {
  const wide = picture.w + 8, high = picture.h + 8, padded = new Picture(wide, high);
  lay(padded, picture, move(4, 4));
  cuts.push({ name, picture: padded.bytes(), canvas: { wide, high },
    hinge: [x, y].map(v => +(v + 4).toFixed(2)) });
}

function reduce(source, sizes) {
  const atlas = Picture.open(path(source + '.png')), pieces = json(source);
  for (const [name, [wide, from = name, trim]] of Object.entries(sizes)) {
    const { box: [l, t, r, b], pivot } = typeof from === 'string' ? pieces[from] : from;
    const scale = wide / (r - l);
    const part = atlas.smaller(l, t, wide, Math.ceil((b - t) * scale), scale);
    if (trim) trim(part);
    pack(name, part, (pivot[0] - l) * scale, (pivot[1] - t) * scale);
  }
}

if (prepare) prepare(reduce);
else {
  reduce('art/hill-ram-repaint/ram-a-cuts', {
    body: [366], collar: [158], 'sod-1': [105], 'sod-2': [115]
  });
  reduce('art/hill-ram-repaint/ram-b-cuts', {
    horn: [157], head: [197], eye: [17], acorn: [22], fringe: [94], tail: [83]
  });
  reduce('art/meadow-repaint-1/oak-cuts', {
    'leaves-1': [150, 'wing'], 'leaves-2': [134, 'shelf'], 'leaves-3': [98, 'tip']
  });

  const previous = 'painted/hill-ram', old = Picture.open(path(previous + '.png'));
  for (const { name, x, y, width, height, hingeX, hingeY } of json(previous).parts) {
    const id = name.slice('ram-'.length);
    if (!/^(front-|back-|bird-|trunk$|bench$|nest$|daisy$)/.test(id)) continue;
    const part = new Picture(width, height);
    lay(part, old, move(-x, -y));
    coolWarm(part, .42);
    pack(id, part, hingeX, hingeY);
  }
}

mkdirSync(path('art/' + id), { recursive: true });
const out = path('art/' + id + '/' + id);
const list = sheet(out, id, PER, cuts, { gap: 8 });
writeFileSync(out + '.json', JSON.stringify(list, null, 1) + '\n');
const { moves, ...header } = motions();
// One key per line so a small timing change is a small diff.
const rows = moves.map(m => JSON.stringify(m).replaceAll('{"time":', '\n   {"time":'));
writeFileSync(out + '-motion.json', JSON.stringify(header).slice(0, -1)
  + ',\n "moves": [\n  ' + rows.join(',\n  ') + '\n ]\n}\n');
