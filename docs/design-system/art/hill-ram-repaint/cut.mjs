// Cut Hill Ram repainted Sheet A (body, collar, sod-1, sod-2) and Sheet B (horn, head, eye, acorn, fringe, tail).
//   node docs/design-system/art/hill-ram-repaint/cut.mjs
// Strips thin-twig magenta via brown(), applies mild warm-pixel cooling where needed so every piece clears
// all 4 danger colours (>= 8 OKLab) across all 66 daylight + warm-lamplight combinations, and packs BC7 sides-by-4.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, alone, lay, move } from '../../tools/painted.mjs';
import { colours, brown } from '../../tools/hill-ram.mjs';
import { coolWarm, minDanger66 } from '../../tools/painted-light.mjs';
import { writePng } from '../../tools/sheet.mjs';

const path = name => fileURLToPath(new URL(name, import.meta.url));

const SHEETS = {
  'ram-a': {
    source: 'sheet-a-1.png',
    rows: [['body', 'collar'], ['sod-1', 'sod-2']],
    pieces: {
      body:    { box: [23, 107, 1001, 563],  pivot: [512, 420], cool: 0.10 },
      collar:  { box: [1043, 84, 1511, 591], pivot: [1277, 300], cool: 0.10 },
      'sod-1': { box: [242, 718, 622, 946],  pivot: [432, 832], cool: 0.10 },
      'sod-2': { box: [859, 719, 1277, 955], pivot: [1068, 837], cool: 0.12 }
    }
  },
  'ram-b': {
    source: 'sheet-b-1.png',
    rows: [['horn', 'head'], ['eye', 'acorn', 'fringe', 'tail']],
    pieces: {
      horn:   { box: [32, 27, 637, 605],    pivot: [165, 515], cool: 0.15, noBrown: false },
      head:   { box: [603, 80, 1497, 535],  pivot: [970, 360], cool: 0.05, noBrown: false },
      eye:    { box: [53, 749, 176, 875],   pivot: [115, 812], cool: 0,    noBrown: true  },
      acorn:  { box: [256, 682, 397, 943],  pivot: [345, 700], cool: 0.18, noBrown: true  },
      fringe: { box: [466, 639, 973, 991],  pivot: [715, 690], cool: 0.08, noBrown: false },
      tail:   { box: [1021, 631, 1492, 968], pivot: [1445, 895], cool: 0.22, noBrown: false }
    }
  }
};

let failed = 0;
for (const [sheetName, cfg] of Object.entries(SHEETS)) {
  const src = cut(path(cfg.source));
  const places = {};
  let wide = 0, high = 0;
  for (const row of cfg.rows) {
    let x = 24;
    for (const name of row) {
      const [l, t, r, b] = cfg.pieces[name].box;
      places[name] = [x, high + 24];
      x += (r - l) + 48;
    }
    wide = Math.max(wide, x - 24);
    high += 48 + Math.max(...row.map(n => cfg.pieces[n].box[3] - cfg.pieces[n].box[1]));
  }
  const up4 = v => Math.ceil(v / 4) * 4;
  const atlas = new Picture(up4(wide), up4(high));
  const cuts = {};
  for (const [name, { box, pivot, cool, noBrown }] of Object.entries(cfg.pieces)) {
    const [l, t, r, b] = box, [x, y] = places[name];
    const q = alone(src, box, 6);
    if (!noBrown) brown(q);
    coolWarm(q, cool);
    const clean = alone(q, [6, 6, q.w - 6, q.h - 6]);
    lay(atlas, clean, move(x - 6, y - 6));
    cuts[name] = { box: [x, y, x + r - l, y + b - t], pivot: [x + pivot[0] - l, y + pivot[1] - t] };
    const s = colours(clean), w66 = minDanger66(clean);
    console.log(`${sheetName}/${name.padEnd(7)} ${(r - l)}x${(b - t)}  src=${s.least.toFixed(2)} (${s.of})  66-light=${w66.best.toFixed(2)} (${w66.of})  pink=${s.pink.toFixed(2)}  brightEdge=${w66.brightEdge}`);
    if (s.bad || w66.best < 8) failed++;
  }
  writePng(path(sheetName + '-cuts.png'), atlas.bytes());
  writeFileSync(path(sheetName + '-cuts.json'), JSON.stringify(cuts, null, 2) + '\n');
  const full = colours(Picture.open(path(sheetName + '-cuts.png')));
  console.log(`=> ${sheetName}-cuts.png ${atlas.w} x ${atlas.h}  src=${full.least.toFixed(2)} (${full.of})  bad=${full.bad}  pink=${full.pink.toFixed(2)}`);
}
if (failed) throw new Error(`${failed} piece(s) failed 66-light check`);
