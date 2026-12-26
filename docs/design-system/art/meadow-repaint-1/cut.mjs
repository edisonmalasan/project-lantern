// Run with Node. Cut the Meadow's paintings at source resolution. All of them, or only those named:
//   node docs/design-system/art/meadow-repaint-1/cut.mjs [crumb gulp oak wood flowers hazel buried clouds far middle hedges mill tiles]
// The three repaints are written beside this script, everything else into ../meadow-cuts.
// For each cut give the source rectangle (right & bottom excluded) and pivot, both from top left.
// Instead of a pivot 'foot', 'top' or 'middle' may stand: the middle of its lowest or highest solid pixels, or of its box.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, cut, alone, lay, move, smooth, thin } from '../../tools/painted.mjs';
import { colours } from '../../tools/hill-ram.mjs';
import { closed } from '../../tools/meadow-ground.mjs';
import { RECOLOUR, earth, joined, stone } from './recolour.mjs';
import { writePng } from '../../tools/sheet.mjs';

const path = name => fileURLToPath(new URL(name, import.meta.url));
const sheets = {
  crumb: {
    source: 'crumb-1.png', columns: 3,
    pieces: {
      body: [[81, 16, 592, 1012], [420, 1012]],
      arm:  [[876, 299, 1374, 502], [937, 394]],
      bun:  [[906, 667, 1278, 905], [1092, 905]]
    }
  },
  gulp: {
    source: 'gulp-1.png', columns: 3,
    pieces: {
      jelly:   [[58, 21, 978, 334], [518, 334]],
      eyeA:    [[1146, 131, 1210, 223], [1178, 177]],
      eyeB:    [[1308, 132, 1376, 224], [1342, 178]],
      flowers: [[38, 379, 452, 646], [245, 646]],
      gate:    [[548, 361, 969, 644], [758.5, 644]],
      wall:    [[1064, 404, 1486, 647], [1275, 647]],
      hive:    [[81, 687, 437, 1004], [259, 1004]],
      lamp:    [[652, 680, 834, 1003], [743, 1003]],
      bag:     [[1001, 756, 1455, 1003], [1228, 1003]]
    }
  },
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
  },
  // The construction sheets of painted-meadow.md. rows: how they lie on the finished sheet. points: other places that matter, in the same way as pivots.
  wood: {
    source: '../../meadow-oak-wood.png', to: '../meadow-cuts/', rows: [['roots', 'plain', 'knotted', 'fork'], ['left', 'right'], ['hook']],
    pieces: {
      roots:   [[26, 66, 518, 339], [273, 318], { neck: [276, 87] }],
      plain:   [[574, 66, 780, 333], [667, 315], { neck: [716, 87] }],
      knotted: [[881, 66, 1075, 333], [957, 315], { neck: [946, 87] }],
      fork:    [[1138, 69, 1483, 333], [1303, 315], { left: [1172, 82], right: [1436, 82], crotch: [1298, 162] }],
      left:    [[93, 400, 639, 660], [628, 605]],
      right:   [[868, 382, 1432, 650], [880, 598]],
      hook:    [[56, 680, 1436, 980], [1424, 925], { hook: [600, 902] }]
    }
  },
  flowers: {
    source: '../../meadow-flowers.png', to: '../meadow-cuts/', rows: [['white', 'whiteTurned', 'blue', 'blueTurned', 'yellow', 'yellowTurned'], ['seedShort', 'seedTall', 'seedBent', 'bladeWide', 'bladeLow', 'bladeTall']],
    pieces: {
      white: [[90, 126, 254, 372], 'foot'], whiteTurned: [[363, 83, 503, 373], 'foot'], blue: [[566, 131, 741, 373], 'foot'], blueTurned: [[837, 86, 1006, 373], 'foot'],
      yellow: [[1068, 135, 1234, 373], 'foot'], yellowTurned: [[1319, 85, 1447, 373], 'foot'],
      seedShort: [[88, 503, 203, 954], 'foot'], seedTall: [[322, 413, 416, 955], 'foot'], seedBent: [[501, 557, 698, 955], 'foot'],
      bladeWide: [[771, 499, 993, 955], 'foot'], bladeLow: [[1000, 626, 1175, 953], 'foot'], bladeTall: [[1272, 466, 1467, 952], 'foot']
    }
  },
  hazel: {
    source: '../../meadow-hazel.png', to: '../meadow-cuts/', rows: [['stems1', 'stems2', 'stems3', 'stems4'], ['crown1', 'crown2', 'crown3', 'crown4']],
    pieces: {
      stems1: [[57, 220, 372, 449], 'foot'], stems2: [[470, 148, 683, 449], 'foot'], stems3: [[768, 292, 1089, 449], 'foot'], stems4: [[1144, 187, 1460, 450], 'foot'],
      crown1: [[45, 621, 381, 862], [213, 860]], crown2: [[426, 557, 687, 862], [556.5, 860]], crown3: [[732, 673, 1099, 862], [915.5, 860]], crown4: [[1133, 581, 1487, 863], [1310, 860]]
    }
  },
  buried: {
    source: '../../meadow-in-earth.png', to: '../meadow-cuts/', rows: [['stone1', 'stone2', 'stone3', 'stone4', 'crumb1', 'crumb2', 'crumb3'], ['root1', 'root2', 'root3', 'root4', 'boot']],
    pieces: {
      stone1: [[122, 140, 303, 228], 'middle'], stone2: [[454, 124, 715, 238], 'middle'], stone3: [[871, 157, 1034, 225], 'middle'], stone4: [[1211, 124, 1409, 237], 'middle'],
      root1: [[98, 356, 303, 611], 'top'], root2: [[472, 356, 707, 640], 'top'], root3: [[869, 355, 1020, 546], 'top'], root4: [[1232, 357, 1409, 698], 'top'],
      crumb1: [[143, 809, 250, 883], 'middle'], crumb2: [[450, 792, 595, 901], 'middle'], crumb3: [[804, 818, 884, 877], 'middle'], boot: [[1060, 758, 1387, 932], 'foot']
    }
  },
  clouds: {
    source: '../../meadow-clouds.png', to: '../meadow-cuts/', rows: [['high', 'broad'], ['bank'], ['curl', 'wisp']],
    pieces: { high: [[36, 48, 767, 356], 'middle'], broad: [[810, 91, 1501, 333], 'middle'], bank: [[70, 458, 1471, 626], 'middle'], curl: [[117, 726, 635, 940], 'middle'], wisp: [[746, 804, 1450, 925], 'middle'] }
  },
  far: {
    source: '../../meadow-far-hills.png', to: '../meadow-cuts/', rows: [['far1'], ['far2'], ['far3'], ['far4']],
    pieces: { far1: [[70, 128, 1466, 257], [70, 256]], far2: [[70, 346, 1466, 480], [70, 479]], far3: [[70, 600, 1467, 692], [70, 691]], far4: [[70, 784, 1466, 927], [70, 926]] }
  },
  middle: {
    source: '../../meadow-middle-hills.png', to: '../meadow-cuts/', rows: [['middle1'], ['middle2'], ['middle3'], ['middle4']],
    pieces: { middle1: [[49, 109, 1487, 248], [49, 247], { mill: [990, 110] }], middle2: [[49, 343, 1487, 480], [49, 479]], middle3: [[50, 587, 1487, 707], [50, 706]], middle4: [[49, 801, 1487, 935], [49, 934]] }
  },
  hedges: {
    source: '../../meadow-trees-hedges.png', to: '../meadow-cuts/', rows: [['wide', 'round', 'forked', 'leaning'], ['hedge1', 'hedge2'], ['broken1', 'broken2']],
    pieces: {
      wide: [[57, 151, 448, 366], 'foot'], round: [[514, 95, 747, 366], 'foot'], forked: [[799, 112, 1153, 366], 'foot'], leaning: [[1215, 155, 1439, 366], 'foot'],
      hedge1: [[42, 447, 730, 604], 'foot'], hedge2: [[784, 481, 1493, 604], 'foot'], broken1: [[57, 710, 727, 901], 'foot'], broken2: [[783, 706, 1483, 901], 'foot']
    }
  },
  mill: {
    source: '../../meadow-mill.png', to: '../meadow-cuts/', rows: [['house', 'sails']],
    pieces: { house: [[155, 209, 584, 824], [370, 810], { hub: [366, 353] }], sails: [[756, 186, 1396, 817], [1076, 498]] }
  }
};

// Work in premultiplied linear light. Cool only the warm fills that approach Snare.
// The oak needs separate treatment for magenta spill along the sunlit edges.
function prepare(sheet, name, q, place) {
  if (RECOLOUR[sheet]) return RECOLOUR[sheet](q, name, place);
  if (sheet !== 'oak') {
    const amount = { hive: .30, flowers: .12, arm: .25, bun: .25 }[name];
    if (!amount) return;
    for (let i = 0; i < q.p.length; i += 4) {
      const r = q.p[i], g = q.p[i + 1], b = q.p[i + 2];
      if (r <= g || g <= b) continue;
      const y = .2126 * r + .7152 * g + .0722 * b;
      for (let k = 0; k < 3; k++) q.p[i + k] += amount * (y - q.p[i + k]);
    }
    return;
  }
  const p = q.p;
  // Thin the wash left between the small sunlit leaves. Keep solid twigs.
  thin(q, (x, y, i) => smooth(.74, .98, p[4 * i + 3]));
  for (let i = 0; i < p.length; i += 4) {
    if (!p[i + 3]) continue;
    const green = p[i + 1];
    const fringe = smooth(.05, .14, green) * smooth(.28, .65, p[i + 2] / (green || 1));
    const coverage = Math.min(p[i + 3], p[i - 1], p[i + 7],
      p[i + 3 - 4 * q.w], p[i + 3 + 4 * q.w]);
    const ink = (1 - .92 * fringe) * (.12 + .88 * smooth(0, 1, coverage));
    for (let k = 0; k < 3; k++) p[i + k] *= ink;
    p[i] = Math.min(p[i], .92 * p[i + 1]);
    p[i + 2] = Math.min(p[i + 2], 1.10 * p[i + 1]);
  }
}

/** A pivot that is not given in numbers, from what is solid. */
function pin(q, [l, t], how) {
  if (Array.isArray(how)) return how;
  if (how === 'middle') return [l + (q.w - 12) / 2, t + (q.h - 12) / 2];
  const line = how === 'top' ? [8, 14] : [q.h - 14, q.h - 8]; let a = 1e9, b = -1;
  for (let y = line[0]; y < line[1]; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .5) { a = Math.min(a, x); b = Math.max(b, x); }
  return [l - 6 + (a + b + 1) / 2, how === 'top' ? t + 4 : t + q.h - 16];
}

const wanted = process.argv.slice(2), chosen = name => !wanted.length || wanted.includes(name);
for (const [sheet, { source, columns, rows, to = '', pieces }] of Object.entries(sheets)) {
  if (!chosen(sheet)) continue;
  const src = cut(path(source));
  const names = Object.keys(pieces), size = name => { const [l, t, r, b] = pieces[name][0]; return [r - l, b - t]; };
  // Where the upper left corner of each box lies on the finished sheet, always with 48 px between two.
  const places = {}; let wide = 0, high = 0;
  if (rows) for (const row of rows) {
    let x = 24; for (const name of row) { places[name] = [x, high + 24]; x += size(name)[0] + 48; }
    wide = Math.max(wide, x - 24); high += 48 + Math.max(...row.map(name => size(name)[1]));
  } else {
    const width = 48 + Math.max(...names.map(name => size(name)[0])), height = 48 + Math.max(...names.map(name => size(name)[1]));
    names.forEach((name, i) => { places[name] = [i % columns * width + 24, Math.floor(i / columns) * height + 24]; });
    wide = columns * width; high = Math.ceil(names.length / columns) * height;
  }
  if (Object.keys(places).length !== names.length) throw new Error(sheet + ': a piece has no place');
  const up4 = v => Math.ceil(v / 4) * 4, atlas = new Picture(up4(wide), up4(high)), cuts = {}; // BC7 wants sides that are multiples of 4.
  for (const name of names) {
    const [box, how, points] = pieces[name], [l, t, r, b] = box, [x, y] = places[name];
    const q = alone(src, box, 6), [u, v] = pin(q, box, how);
    prepare(sheet, name, q, [l - 6, t - 6]);
    // Tightening the edge can detach a few specks. Drop them before packing.
    const clean = alone(q, [6, 6, q.w - 6, q.h - 6]);
    lay(atlas, clean, move(x - 6, y - 6));
    cuts[name] = { box: [x, y, x + r - l, y + b - t], pivot: [x + u - l, y + v - t] };
    if (points) cuts[name].points = Object.fromEntries(Object.entries(points).map(([k, [a, c]]) => [k, [x + a - l, y + c - t]]));
  }
  write(to + sheet, atlas); writeFileSync(path(to + sheet + '-cuts.json'), JSON.stringify(cuts, null, 2) + '\n');
}
function write(name, picture) {
  const file = path(name + '-cuts.png'); writePng(file, picture.bytes());
  const result = colours(Picture.open(file)); console.log(name, picture.w + ' x ' + picture.h, result);
  if (result.bad) throw new Error(name + ' is too close to a warning');
}
// The two fillings repeat in all directions. Each stands for 16 x 16 Blocks.
if (chosen('tiles')) for (const [name, source, change] of [['earth', '../../meadow-earth.png', earth], ['stone', '../../meadow-field-stone.png', stone]]) {
  const q = (name === 'stone' ? joined : closed)(Picture.open(path(source)), 94); change(q); write('../meadow-cuts/' + name, q);
}
