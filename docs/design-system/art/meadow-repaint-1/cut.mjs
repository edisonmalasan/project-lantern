// Run with Node. Cut the first Meadow repaints at source resolution.
// For each cut give the source rectangle (right & bottom excluded) and pivot, both from top left.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, alone, lay, move } from '../../tools/painted.mjs';
import { colours } from '../../tools/hill-ram.mjs';
import { writePng } from '../../tools/sheet.mjs';

const path = name => fileURLToPath(new URL(name, import.meta.url));
const sheets = {
  oak: {
    source: 'oak-2.png', columns: 2,
    pieces: {
      arch:    [[27, 18, 734, 318], [564, 193]],
      shelf:   [[771, 45, 1511, 312], [1230, 204]],
      fork:    [[16, 352, 749, 670], [419, 604]],
      wing:    [[771, 350, 1510, 671], [1250, 555]],
      fringe:  [[18, 689, 743, 1000], [417, 845]],
      tip:     [[769, 702, 1502, 989], [1172, 883]]
    }
  }
};

// Remove the remaining magenta along the sunlit leaf edges in linear light.
function prepare(name, q) {
  const p = q.p;
  for (let i = 0; i < p.length; i += 4) {
    p[i] = Math.min(p[i], .92 * p[i + 1]);
    p[i + 2] = Math.min(p[i + 2], 1.10 * p[i + 1]);
  }
}

for (const [sheet, { source, columns, pieces }] of Object.entries(sheets)) {
  const src = cut(path(source));
  const names = Object.keys(pieces);
  const boxes = Object.values(pieces).map(([box]) => box);
  const width = 48 + Math.max(...boxes.map(([l, , r]) => r - l));
  const height = 48 + Math.max(...boxes.map(([, t, , b]) => b - t));
  const atlas = new Picture(columns * width, Math.ceil(names.length / columns) * height);
  const cuts = {};
  for (const [i, name] of names.entries()) {
    const [box, [u, v]] = pieces[name];
    const [l, t, r, b] = box;
    const q = alone(src, box, 6);
    prepare(name, q);
    const x = i % columns * width + 24, y = Math.floor(i / columns) * height + 24;
    lay(atlas, q, move(x - 6, y - 6));
    cuts[name] = { box: [x, y, x + r - l, y + b - t], pivot: [x + u - l, y + v - t] };
  }
  const file = path(sheet + '-cuts.png');
  writePng(file, atlas.bytes());
  const result = colours(Picture.open(file));
  console.log(sheet, result);
  if (result.bad) throw new Error(sheet + ' is too close to a warning');
  writeFileSync(path(sheet + '-cuts.json'), JSON.stringify(cuts, null, 2) + '\n');
}
