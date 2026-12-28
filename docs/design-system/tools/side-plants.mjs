// node docs/design-system/tools/side-plants.mjs whitewood|dunes|frost-mint [make|view]
// node docs/design-system/tools/side-plants.mjs frost-mint compare
// make cuts the painted sheet and draws the pictures. Without it, check the exported files in place.
// 160 px are a Block. The list says where each part lies, where it stands, and how the trees of every height are put together.
import assert from 'node:assert/strict';
import { mkdirSync, readFileSync, unlinkSync, writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, alone, chain, clamp, cut, ink, lab, lay, move, sized, smooth, unlab } from './painted.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { mix, real } from './drawn.mjs';
import { readPng, writePng } from './sheet.mjs';
import { write } from '../../sandbox/look/words.mjs';

const PER = 160, GAP = 8, lamp = [1.21, .97, .73], none = [.096, .102, .102];
const path = file => fileURLToPath(new URL('../' + file, import.meta.url));

// Each part: its box on the painting, how much smaller, and where it goes on the sheet. foot: the row it stands on.
// from, to: a slice of a longer part. A lower slice of a cactus reaches a little under the one above, which fades out over it.
const lands = {
  whitewood: {
    file: 'whitewood-fir', day: [.80, .86, .92], dim: [.27, .37, .54], ground: 'snow', sky: [['#94b7d4', '#e5e2d5'], ['#122042', '#3a5e82']],
    size: [1024, 1024], k: .82,
    parts: {
      'skirt-1': { box: [18, 40, 810, 375], at: [8, 8] },
      'skirt-2': { box: [31, 407, 687, 670], at: [8, 300] },
      'skirt-3': { box: [37, 705, 633, 960], at: [8, 796] },
      'skirt-4': { box: [702, 287, 1179, 546], at: [522, 796] },
      tip: { box: [746, 607, 1014, 968], at: [572, 300], foot: 930 },
      stump: { box: [1365, 812, 1512, 968], at: [688, 8], foot: 954 },
      trunk: { box: [1156, 49, 1346, 977], at: [850, 8], foot: 957 }
    }
  },
  dunes: {
    file: 'dunes-plants', day: [.92, .86, .74], dim: [.32, .37, .52], ground: 'sand', sky: [['#67adc0', '#ede4c8'], ['#1b2350', '#57648c']],
    size: [1024, 928], k: .8,
    parts: {
      crown: { box: [18, 20, 1024, 688], at: [8, 8], foot: 424 },
      // The palm's trunk in three, each cut along the ragged lip of a ring. For a tall palm the middle comes twice.
      'palm-foot': { box: [1025, 16, 1185, 1005], at: [828, 8], from: 676, foot: 996 },
      'palm-middle': { box: [1025, 16, 1185, 1005], at: [828, 300], from: 350, to: 676 },
      'palm-top': { box: [1025, 16, 1185, 1005], at: [828, 616], to: 350 },
      'palm-stump': { box: [1198, 937, 1278, 1001], at: [700, 830], k: 1.2, foot: 994 },
      // Painted six Blocks high and too thin for its prick box. So three pieces of one Block each, 1.2 times the painting.
      'cactus-top': { box: [1352, 125, 1471, 983], at: [8, 560], k: 1.2, to: 258, foot: 258, rim: [0, 1] },
      'cactus-middle': { box: [1352, 125, 1471, 983], at: [196, 560], k: 1.2, from: 540, to: 673, foot: 673, rim: [1, 1] },
      'cactus-foot': { box: [1352, 125, 1471, 983], at: [384, 560], k: 1.2, from: 403, to: 540, foot: 536, rim: [1, 0] },
      // Two pairs of needles from the straight ribs. The cut end serves both shorter plants.
      'cactus-one': { box: [1352, 125, 1471, 983], at: [8, 756], k: 1.2, from: 268, to: 405, foot: 403, rim: [0, 0], blunt: true },
      saltwort: { box: [42, 732, 439, 983], at: [572, 560], k: .42, foot: 976 },
      thornbush: { box: [503, 727, 975, 977], at: [572, 680], k: .52, foot: 970 }
    }
  }
};

const [land, action = 'check'] = process.argv.slice(2);
// W5 shares the Whitewood light. Pin the herb by its stem, a root by its cut
// and a buried pebble by its centre. All pins here are in the original painting.
const mint = land === 'frost-mint';
assert((mint || Object.hasOwn(lands, land)) && (['make', 'check', 'view'].includes(action) || (mint && action === 'compare')), 'Choose a land and make, check or view');
const spec = mint ? {
  ...lands.whitewood, file: 'whitewood-frost-mint', size: [1016, 916], k: 1,
  parts: {
    'mint-1': { box: [44,96,265,416], at: [720,8], k: .46, pin: 155, foot: 416 },
    'mint-2': { box: [289,145,607,416], at: [840,8], k: .47, pin: 449, foot: 416 },
    'mint-3': { box: [635,138,869,416], at: [720,176], k: .48, pin: 713, foot: 416 },
    'boulder-1': { box: [31,468,319,638], at: [720,332], k: .78, pin: 175, foot: 625 },
    'boulder-2': { box: [354,491,546,631], at: [852,176], k: .74, pin: 450, foot: 624 },
    'pebble-1': { box: [589,562,682,630], at: [720,492], k: .88, pin: 635, foot: 596 },
    'pebble-2': { box: [716,586,773,630], at: [832,492], k: .88, pin: 745, foot: 608 },
    'pebble-3': { box: [808,597,852,630], at: [916,492], k: .88, pin: 830, foot: 614 },
    'root-1': { box: [88,727,212,944], at: [720,586], k: .59, pin: 174, foot: 737 },
    'root-2': { box: [340,724,510,964], at: [810,586], k: .59, pin: 441, foot: 735 },
    'root-3': { box: [612,727,767,945], at: [720,752], k: .59, pin: 715, foot: 736 },
    'birch-1': { box: [888,140,1095,924], at: [8,8], pin: 953, foot: 922 },
    'birch-2': { box: [1094,36,1337,924], at: [240,8], pin: 1178, foot: 922 },
    'birch-3': { box: [1310,250,1505,924], at: [504,8], pin: 1406, foot: 922 }
  }
} : lands[land];
const dir = 'art/' + (mint ? 'whitewood' : land) + '-cuts/', out = dir + (mint ? 'frost-mint-cuts' : 'plants-cuts');

// ---- Cutting

const at = (q, x, y) => (y * q.w + x) * 4;
const dark = (q, i) => { const a = q.p[i + 3]; return a > .5 ? lab(q.p[i] / a, q.p[i + 1] / a, q.p[i + 2] / a)[0] : 1; };

// The row near this one where the dark line under a ring runs.
function lipNear(q, row) {
  let best = row, least = Infinity;
  for (let y = row - 21; y <= row + 21; y++) {
    let sum = 0, many = 0;
    for (let v = y - 2; v <= y + 2; v++) for (let x = 0; x < q.w; x++) if (q.p[at(q, x, v) + 3] > .5) { sum += dark(q, at(q, x, v)); many++; }
    if (sum / many < least) { least = sum / many; best = y; }
  }
  return best;
}

// Follows that line and takes away what is below it.
function alongTheLip(q, row) {
  const lips = [];
  for (let x = 0; x < q.w; x++) {
    let best = row, least = 1;
    for (let y = row - 10; y <= row + 10; y++) {
      const L = dark(q, at(q, x, y)) + .002 * Math.abs(y - row);
      if (L < least) { least = L; best = y; }
    }
    lips.push(best);
  }
  for (let x = 0; x < q.w; x++) {
    // One column that finds the wrong line would leave a tooth.
    const near = lips.slice(Math.max(0, x - 2), x + 3).sort((a, b) => a - b), lip = near[near.length >> 1];
    for (let y = lip + 2; y < q.h; y++) for (let k = 0; k < 4; k++) q.p[at(q, x, y) + k] *= y === lip + 2 ? .5 : 0;
  }
}

// How far left and right the paint of a row goes, without the needles: they are short and thin, the body is wide.
function bodyOf(q, y) {
  let l = 0, r = q.w - 1;
  const rows = [y - 4, y, y + 4].filter(v => v >= 0 && v < q.h);
  const solid = x => rows.every(v => q.p[at(q, x, v) + 3] > .5);
  while (l < r && !solid(l)) l++;
  while (r > l && !solid(r)) r--;
  return [l, r + 1];
}

// The usual one of 24 rows, so that a needle does not count.
function usual(q, from) {
  const rows = Array.from({ length: 24 }, (_, i) => bodyOf(q, from + i)), half = k => rows.map(v => v[k]).sort((a, b) => a - b)[12];
  return [half(0), half(1)];
}

const LAP = 14; // Pixels of the sheet.
const FADE = 22;
const RIB = 98; // How wide the cactus is where two pieces meet, in pixels of the painting.
function part(sheet, name, p) {
  const [l, t, r, b] = p.box, k = p.k ?? spec.k, whole = alone(sheet, p.box);
  let from = (p.from ?? t - 6) - t + 6, to = (p.to ?? b + 6) - t + 6, stands = (p.foot ?? t) - t + 6;
  // At native size keep one-pixel twigs and the marks at the edge of the bark sharp.
  if (name.startsWith('birch-')) return { q: whole, x: 0, y: stands };
  if (name.startsWith('palm-')) {
    // A lower piece begins a little above the lip that will lie over it.
    if (p.from) from = lipNear(whole, from) - LAP / k;
    if (p.to) { stands = lipNear(whole, to); alongTheLip(whole, stands); to = stands + 14; }
  }
  // Four more pixels on the sheet at the upper end of a lower piece lie under the piece above.
  const over = p.rim?.[0] ? 4 / k : 0, top = from - over, high = Math.round((to - top) * k), wide = Math.ceil(whole.w * k);
  if (!p.rim) return { q: whole.smaller(0, top, wide, high, k), x: 0, y: (stands - top) * k };

  // The upper piece goes on for some rows and fades out, so that the ribs run into each other.
  const fade = p.rim[1] ? FADE : 0, q = new Picture(wide + 20, high + fade), c = [0, 0, 0, 0], N = 4;
  const ends = [];
  if (p.rim[0] || p.blunt) ends[0] = usual(whole, Math.round(from + 5));
  ends[1] = usual(whole, Math.round(to - 29));
  const middles = ends.map(([a, b]) => (a + b) / 2), wides = ends.map(([a, b]) => RIB / (b - a));
  for (let y = 0; y < q.h; y++) {
    const Y = top + (y + .5) / k, f = clamp((Y - from) / (to - from)), left = clamp(1 - (y + .5 - high) / FADE);
    // It has the common width where it meets another piece, and the painted one at a free end.
    const between = (list, free) => (list[0] ?? free ?? list[1] ?? 1) * (1 - f) + (list[1] ?? free ?? list[0] ?? 1) * f;
    const middle = between(middles), width = between(wides, 1);
    for (let x = 0; x < q.w; x++) for (let v = 0; v < N; v++) for (let u = 0; u < N; u++) {
      // Rows outside the slice are clamped, or the flat end would be half clear.
      const X = middle + (x + (u + .5) / N - q.w / 2) / k / width, row = top + (y + (v + .5) / N) / k;
      whole.at(X, clamp(row, .5, whole.h - .5), c);
      for (let z = 0; z < 4; z++) q.p[at(q, x, y) + z] += c[z] * left / N / N;
    }
  }
  if (p.blunt) {
    // Fold the side ink over the cut, easing only the two outer corners.
    const [a,b] = bodyOf(q,10), sample = at(q,a+1,10), ink = q.p.slice(sample,sample+3);
    for (let x=a-1; x<=b; x++) {
      const edge = 11 * smooth(11,0,Math.min(x-a,b-1-x));
      for (let y=0; y<17; y++) {
        const i = at(q,x,y), cover = smooth(edge-1,edge+1,y+.5);
        const fill = smooth(edge+3,edge+5,y+.5);
        for (let z=0; z<3; z++) q.p[i+z] = cover*(q.p[i+z]*fill + ink[z]*q.p[i+3]*(1-fill));
        q.p[i+3] *= cover;
      }
    }
  }
  return { q, x: q.w / 2, y: (stands - top) * k };
}

// The bare twigs are thinner than the ordinary cutter's search for solid ink.
// In the three birch boxes green measures coverage against magenta. Beyond
// solid bark, a higher green value picks out the pale horizontal marks.
function birches(raw, file) {
  const { data } = readPng(file), bark = real('#7a9ab3'), mark = real('#b7cbd9');
  for (const [name, p] of Object.entries(spec.parts)) {
    if (!name.startsWith('birch-')) continue;
    const [l,t,r,b] = p.box;
    for (let y=t; y<b; y++) for (let x=l; x<r; x++) {
      const i = at(raw,x,y), green = data[i+1], a = clamp((green-12)/124);
      const bright = smooth(160,202,green);
      for (let k=0; k<3; k++) raw.p[i+k] = a * (bark[k] + bright*(mark[k]-bark[k]));
      raw.p[i+3] = a;
    }
  }
}

function make() {
  mkdirSync(path(dir), { recursive: true });
  // The fir's outline has the ink of the players already, and its deep shadows must stay blue.
  const raw = cut(path(spec.file + '.png')), painting = land === 'dunes' ? ink(raw) : raw, [W, H] = spec.size, sheet = new Picture(W, H), parts = {};
  if (mint) birches(raw, path(spec.file + '.png'));
  for (const [name, p] of Object.entries(spec.parts)) {
    const { q, x, y } = part(painting, name, p), [X, Y] = p.at;
    calm(q, name.startsWith('mint-'));
    lay(sheet, q, move(X, Y));
    let pivot = x;
    if (p.pin != null) pivot = (p.pin - p.box[0] + 6) * (p.k ?? spec.k);
    else if (!p.rim) {
      // It stands on the middle of its trunk: a skirt under its peak, the others where they are held.
      const row = name.startsWith('skirt') ? null : Math.min(q.h - 6, Math.max(5, Math.round(y) - (name.startsWith('palm-') || name === 'crown' ? 14 : name === 'trunk' ? 90 : 30)));
      if (row === null) { let sum = 0, many = 0; for (let v = 0; v < 26; v++) for (let u = 0; u < q.w; u++) { const a = q.p[at(q, u, v) + 3]; sum += a * u; many += a; } pivot = sum / many; }
      else if (name === 'crown') pivot = (516 - p.box[0] + 6) * (p.k ?? spec.k);
      else { const [a, b] = bodyOf(q, row); pivot = (a + b) / 2; }
    }
    parts[name] = { box: [X, Y, X + q.w, Y + q.h], pivot: [+(X + pivot).toFixed(1), +(Y + y).toFixed(1)] };
    // The middle of the upper end: the next piece of the trunk stands there.
    if (/^(palm-(foot|middle|top)|trunk)$/.test(name)) {
      const lap = p.from ? LAP : 6, [a, b] = bodyOf(q, lap + 8);
      parts[name].neck = [+(X + (a + b) / 2).toFixed(1), Y + lap];
    }
  }
  if (parts.trunk) {
    // The same trunk without its roots, for the upper half of a tall fir.
    const { box: [l, t, r], pivot, neck } = parts.trunk, foot = pivot[1] - 130;
    parts.shaft = { box: [l, t, r, foot + 1 | 0], pivot: [pivot[0], foot | 0], neck };
  }
  writePng(path(out + '.png'), sheet.bytes());
  const rows = o => Object.entries(o).map(([k, v]) => `  ${JSON.stringify(k)}: ${JSON.stringify(v)}`).join(',\n');
  writeFileSync(path(out + '.json'), `{\n "about": ${JSON.stringify(about)},\n "per": ${PER},\n "parts": {\n${rows(parts)}\n },\n "trees": {\n${rows(trees(parts))}\n }\n}\n`);
}

// Warm wood and the tan of a fresh cut come near the orange of a Snare under a lamp.
function calm(q, leaf) {
  for (let i = 0; i < q.p.length; i += 4) {
    const a = q.p[i + 3];
    if (!a) continue;
    // What is left of the pink ground between two leaves.
    const pink = Math.max(0, Math.min(q.p[i], q.p[i + 2]) - q.p[i + 1]);
    q.p[i] -= pink;
    q.p[i + 2] -= pink;
    const c = lab(q.p[i] / a, q.p[i + 1] / a, q.p[i + 2] / a);
    if (leaf) {
      // Move the main teal plane to #4c8882 and the frost to #b6d5d6.
      // Leave the ink and the dark underside of each tooth alone.
      const frost = smooth(.63,.83,c[0]), teal = smooth(.38,.54,c[0]) * (1-frost);
      c[0] += .032*teal;
      c[1] -= .014*teal + .006*frost;
      c[2] += .002*teal + .029*frost;
      const rgb = unlab(c);
      for (let k = 0; k < 3; k++) q.p[i+k] = clamp(rgb[k])*a;
      continue;
    }
    if (c[1] <= 0 || c[2] <= 0) continue;
    const most = .062, chroma = Math.hypot(c[1], c[2]);
    c[1] = Math.min(c[1], .018);
    if (chroma > most) { c[1] *= most / chroma; c[2] *= most / chroma; }
    const rgb = unlab(c);
    for (let k = 0; k < 3; k++) q.p[i + k] = clamp(rgb[k]) * a;
  }
}

// ---- Trees

const about = 'Pixels count from the upper left of the sheet, right and bottom edges excluded. pivot: where the part stands or hangs. ' +
  (mint ? 'Only mint is gathered. Birches belong to plane 3. Boulders, buried roots and pebbles are scenery.'
    : 'neck: where the next piece stands. trees: from back to front, [part, right, up, scale, mirrored], places in Blocks from the middle of the foot of the tree.');
const round = v => +v.toFixed(3);

function trees(parts) {
  const all = {};
  if (mint) return all;
  if (land === 'whitewood') {
    const size = name => { const [l, t, r, b] = parts[name].box; return [(r - l) / PER, (b - t) / PER]; };
    const skirts = [1, 2, 3, 4].map(i => 'skirt-' + i), high = (parts.trunk.pivot[1] - parts.trunk.neck[1]) / PER;
    for (let tall = 6; tall <= 12; tall++) {
      const thick = 1 + (tall - 6) * .05, list = [['trunk', 0, 0, thick, 0]];
      // A second trunk stands on the first, and the boughs hide where they meet.
      if (tall - 1.5 > high * thick) list.push(['shaft', 0, Math.min(high * thick - .3, tall - 1.2 - (parts.shaft.pivot[1] - parts.shaft.neck[1]) / PER * .86 * thick), .86 * thick, 0]);
      const first = tall - 1.25, wide = 2.9 + (tall - 6) * .27, last = 2.05 + (tall - 6) * .1;
      const many = Math.round((first - last) / .98), tiers = [];
      let before = '';
      for (let i = 0; i <= many; i++) {
        const goal = 1.95 + (wide - 1.95) * (i / many) ** .85;
        const name = skirts.filter(s => s !== before).sort((a, b) => Math.abs(Math.log(size(a)[0] / goal)) - Math.abs(Math.log(size(b)[0] / goal)))[0];
        before = name;
        tiers.push([name, (i % 3 - 1) * .05, first - (first - last) * (i / many) ** 1.18, goal / size(name)[0], i % 2]);
      }
      list.push(...tiers.reverse(), ['tip', 0, tall - (parts.tip.pivot[1] - parts.tip.box[1]) / PER, 1, 0]);
      all['fir-' + tall] = list.map(p => p.map((v, i) => i ? round(v) : v));
    }
  } else {
    for (let tall = 6; tall <= 9; tall++) {
      const pieces = ['palm-foot', 'palm-middle', ...(tall > 7 ? ['palm-middle'] : []), 'palm-top'];
      const build = k => {
        let x = 0, y = 0, scale = k;
        const list = pieces.map((name, i) => {
          if (name === pieces[i - 1]) scale *= .93;
          const { pivot, neck } = parts[name], row = [name, x, y, scale, 0];
          x += (neck[0] - pivot[0]) / PER * scale;
          y += (pivot[1] - neck[1]) / PER * scale;
          return row;
        });
        return [...list, ['crown', x, y - .06, k, 0]];
      };
      const top = list => { const [, , y, k] = list.at(-1); return y + k * (parts.crown.pivot[1] - parts.crown.box[1]) / PER; };
      all['palm-' + tall] = build(tall / top(build(1))).map(p => p.map((v, i) => i ? round(v) : v));
    }
    all['cactus-1'] = [['cactus-one', 0, 0, 1, 0]];
    all['cactus-2'] = [['cactus-foot', 0, 0, 1, 0], ['cactus-one', 0, 1, 1, 0]];
    all['cactus-3'] = [['cactus-foot', 0, 0, 1, 0], ['cactus-middle', 0, 1, 1, 0], ['cactus-top', 0, 2, 1, 0]];
  }
  return all;
}

// ---- Checking

function light(sky, d, l, full = 1.25, base = none) {
  const day = mix(base, sky.map(v => full * v), d * d), bulb = mix(base, lamp.map(v => full * v), l * l);
  return mix(day, bulb, bulb[1] ** 4 / (bulb[1] ** 4 + day[1] ** 4));
}

function checkMint(sheet, parts, pic) {
  for (const [name, {box:[l,t,r,b], pivot:[x,y]}] of Object.entries(parts)) {
    const p = spec.parts[name], k = p.k ?? spec.k;
    assert.deepEqual([l,t], p.at);
    assert.equal(r-l, Math.ceil((p.box[2]-p.box[0]+12)*k));
    assert.equal(b-t, Math.round((p.box[3]-p.box[1]+12)*k));
    assert(Math.abs(x-l-(p.pin-p.box[0]+6)*k) < .06 && Math.abs(y-t-(p.foot-p.box[1]+6)*k) < .06, name + ' pin');
    const herb = name.startsWith('mint-');
    let solid = 0, edge = 0, rim = 0, stem = 0;
    for (let v = t; v < b; v++) for (let u = l; u < r; u++) {
      const i = at(sheet,u,v), a = sheet.p[i+3];
      if (!a) continue;
      assert(u > l && v > t && u < r-1 && v < b-1, name + ' clipped');
      if (!herb) { solid++; continue; }
      if (a < .5) continue;
      solid++;
      assert(u >= x-PER/2 && u+1 <= x+PER/2 && v >= y-PER && v+1 <= y, name + ' outside its Spot');
      if (v+.5 > y-3 && Math.abs(u+.5-x) < 2) stem++;
      const L = dark(sheet,i);
      if (L >= .75) rim++;
      if (L <= .30) edge++;
    }
    assert(solid > 100, name + ' empty');
    if (herb) {
      assert(stem && edge > solid*.05 && rim > solid*.035, name + ' needs stem, ink and frost');
      console.log('  ' + name, 'ink and frost (%)', (100*edge/solid).toFixed(1), (100*rim/solid).toFixed(1));
    }
  }
  // Also test the buried pieces in the cool ground and birches on the distant plane.
  for (const [label, full, base] of [['ground',1.25,[.066,.116,.143]], ['plane 3',1,none]]) {
    const lights = [];
    for (const sky of [spec.day,spec.dim]) for (let d=0; d<=10; d++) for (let l=0; l<=5; l++)
      lights.push(light(sky, d/10, l/5, full, base));
    const n = nearestDanger(pic, lights);
    console.log('  ' + label, n.best.toFixed(2), n.of);
    assert(n.best >= 8, label + ' too near ' + n.of);
  }
}

// Cactus.Overlaps. Inspect the assembled sprites at their packed pivots,
// including the joins and the first and last rows that can hurt a player.
async function checkCactus() {
  const { atlas } = await import('./frost-mint-view.mjs');
  const draw = atlas(out);
  for (const per of [77, PER]) for (const h of [1,2,3]) {
    const centre = Math.ceil(per/2), q = new Picture(2*centre,h*per);
    draw(q,'cactus-'+h,centre,q.h,1,1,per);
    const top = Math.ceil((h-Math.min(h,2.5))*per-.5), half = Math.floor(.3*per+.5);
    for (let y=top; y<q.h; y++) for (let x=centre-half; x<centre+half; x++)
      assert(q.p[at(q,x,y)+3] >= .5, 'Clear prick pixel on cactus-'+h+' at '+per+' px, column '+x+', row '+y);
    console.log('  cactus-'+h, per+' px, solid prick box', 2*half, 'x', q.h-top);
  }
}

function check() {
  const sheet = Picture.open(path(out + '.png')), list = JSON.parse(readFileSync(path(out + '.json')));
  assert.deepEqual([sheet.w, sheet.h], spec.size);
  assert(sheet.w % 4 === 0 && sheet.h % 4 === 0);
  assert.equal(list.per, PER);
  assert.deepEqual(Object.keys(list.parts).filter(n => n !== 'shaft'), Object.keys(spec.parts));
  assert.deepEqual(list.trees, trees(list.parts), 'Append make');
  const boxes = Object.entries(list.parts).filter(([n]) => n !== 'shaft').map(([name, { box }]) => [name, box]), rest = sheet.p.slice();
  for (const [i, [name, [l, t, r, b]]] of boxes.entries()) {
    assert(l >= GAP / 2 && t >= GAP / 2 && r <= sheet.w - GAP / 2 && b <= sheet.h - GAP / 2, name + ' lies at the edge of the sheet');
    for (const [other, [L, T, R, B]] of boxes.slice(i + 1)) assert(r + 4 <= L || R + 4 <= l || b + 4 <= T || B + 4 <= t, name + ' touches ' + other);
    for (let y = t; y < b; y++) for (let x = l; x < r; x++) rest[at(sheet, x, y) + 3] = 0;
  }
  assert(rest.every((v, i) => i % 4 !== 3 || !v), 'Paint between the parts');

  const bytes = sheet.bytes(), pic = { bytes: () => bytes }, one = v => nearestDanger(pic, [[v, v, v]]), world = [];
  for (const sky of [spec.day, spec.dim]) for (let d = 0; d <= 10; d++) for (let l = 0; l <= 5; l++) world.push(light(sky, d / 10, l / 5));
  const near = [one(1), one(1 / 3), nearestDanger(pic, [lamp]), minDanger66(pic), nearestDanger(pic, world)];
  console.log(land, 'full, third, lamp, 66, 132:', near.map(v => v.best.toFixed(2) + ' ' + v.of).join(', '));
  let pink = 0;
  for (let i = 0; i < sheet.p.length; i += 4) {
    const a = sheet.p[i + 3];
    if (a > .1 && Math.min(sheet.p[i], sheet.p[i + 2]) - sheet.p[i + 1] > .02 * a) pink++;
  }
  console.log('  pixels with pink left in them:', pink);
  if (mint) {
    assert.equal(near[0].brightEdge, 0, 'Pale fringe on the Whitewood cut');
    checkMint(sheet, list.parts, pic);
  }
  if (land === 'dunes') {
    // The prick box is 0.6 wide and 2.5 high: the drawing must be wider, or it pricks from outside.
    for (const name of ['cactus-foot', 'cactus-middle', 'cactus-top', 'cactus-one']) {
      const [l, t, r, b] = list.parts[name].box, q = new Picture(r - l, b - t);
      lay(q, sheet, move(-l, -t));
      const [x, y] = bodyOf(q, Math.round((b - t) * (name === 'cactus-top' ? .6 : .5)));
      console.log('  ' + name, 'wide', ((y - x) / PER).toFixed(2), 'high', ((list.parts[name].pivot[1] - t) / PER).toFixed(2));
      assert(y - x > .6 * PER);
    }
  }
  for (const v of near) assert(v.best >= 8, 'Too near ' + v.of);
  assert.equal(pink, 0);
}

// ---- The picture

function view() {
  const S = 77, sheet = Picture.open(path(out + '.png')), { parts, trees: all } = JSON.parse(readFileSync(path(out + '.json')));
  const tile = Picture.open(path(dir + spec.ground + '-cuts.png')), W = 25 * S, H = 13 * S, foot = 12.35 * S, page = new Picture(W, 2 * H);
  const row = land === 'whitewood'
    ? [['fir-6', 2], ['fir-8', 6], ['fir-12', 11.2], ['fir-10', 16.6], ['fir-7', 21], ['stump', 23.8]]
    : [['palm-6', 3], ['saltwort', 6.2], ['palm-9', 9.6], ['cactus-3', 13], ['cactus-1', 14.2], ['thornbush', 15.6], ['palm-7', 18.4], ['cactus-2', 21.2], ['saltwort', 22.3], ['palm-stump', 23.9]];
  const cache = {};
  const stamp = (name, x, y, k, mirrored, dim) => {
    const { box: [l, t, r, b], pivot } = parts[name];
    if (!cache[name]) { cache[name] = new Picture(r - l, b - t); lay(cache[name], sheet, move(-l, -t)); }
    const s = S / PER * k;
    lay(page, cache[name], chain(move(x, y), chain(sized(mirrored ? -s : s, s), move(l - pivot[0], t - pivot[1]))), { dark: dim });
  };
  for (const night of [0, 1]) {
    const sky = spec.sky[night].map(real), lit = light(night ? spec.dim : spec.day, 1, 0), base = night * H, c = [0, 0, 0, 0];
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const i = at(page, x, y + base), d = y - foot, colour = mix(...sky, smooth(0, H, y));
      if (d >= 0) { tile.at(clamp((x * 1160 / 16 / S) % 1160, .5, 1159.5), (d + 20) * 1160 / 16 / S, c); for (let k = 0; k < 3; k++) colour[k] = d < 2.5 ? .006 : c[k] * lit[k]; }
      page.p.set([...colour, 1], i);
    }
    for (const [name, x] of row) for (const [piece, right, up, k, mirrored] of all[name] ?? [[name, 0, 0, 1, 0]])
      stamp(piece, x * S + right * S, base + foot + 2 - up * S, k, mirrored, lit);
  }
  const plain = path('pictures/' + land + '-plants-plain.png');
  writePng(plain, page.bytes());
  try { write(plain, path('pictures/' + land + '-plants.png'), [[22, 14, 'Bright', 19, '#0b111b'], [22, H + 14, 'Dim', 19, '#eae6d8'], [W - 190, 14, '77 px per Block', 18, '#0b111b']]); }
  finally { unlinkSync(plain); }
}

if (action === 'make') make();
if (land === 'dunes') await checkCactus();
check();
if (action === 'compare') {
  const { compare } = await import('./side-plants-view.mjs');
  compare(lands, light);
} else if (action !== 'check') {
  if (mint) {
    const { viewMint } = await import('./frost-mint-view.mjs');
    viewMint(spec, dir, out, light);
  } else view();
}
