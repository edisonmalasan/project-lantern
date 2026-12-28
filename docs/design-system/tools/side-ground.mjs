// node docs/design-system/tools/side-ground.mjs whitewood|dunes [make|view]
// make closes the paintings and writes the pictures. Without it, check the exported files in place.
import assert from 'node:assert/strict';
import { mkdirSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Picture, clamp, hexLab, lab, lay, sized, smooth, unlab } from './painted.mjs';
import { writePng } from './sheet.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { mix } from './drawn.mjs';

const lands = {
  whitewood: {
    day: [.80,.86,.92], dim: [.27,.37,.54], none: [.066,.116,.143],
    tiles: [
      ['snow', '#cad9e4'],
      ['frozen-soil', '#556573'],
      ['ice', '#578cad', '-3']
    ]
  },
  dunes: {
    day: [.92,.86,.74], dim: [.32,.37,.52], none: [.096,.102,.102],
    tiles: [
      ['sand', '#c4ab72'],
      ['packed-sand', '#a88e5d'],
      ['sandstone', '#80664a'],
      ['cut-sandstone', '#947b5c', '-2']
    ]
  }
};

const [land, action = 'check'] = process.argv.slice(2);
assert(Object.hasOwn(lands, land) && ['make','check','view'].includes(action), 'Choose a land and make, check or view');
const spec = lands[land], dir = 'art/' + land + '-cuts/';
const path = file => fileURLToPath(new URL('../' + file, import.meta.url));
const N = 1160, lamp = [1.21,.97,.73];

// Both ends of a brush stroke are already in register in these paintings. Keep them:
// scale the whole period, then spread the tiny colour step across its last few samples.
function joinEnds(q, stride, step) {
  for (let i = 0; i < N; i++) for (let k = 0; k < 3; k++) {
    const a = i * stride + k, b = a + (N - 1) * step;
    const gap = q.p[b] - q.p[a];
    for (let j = 0; j < 8; j++) {
      const correction = gap * .39 * smooth(8, 0, j);
      q.p[a + j * step] += correction;
      q.p[b - j * step] -= correction;
    }
  }
}

// The last two rows of D4 double the mortar at the top. Wrap halfway down a stone
// instead, so matching the ends leaves the thin dark joints and their bevels intact.
function courses(raw) {
  const field = new Picture(raw.w, raw.h - 2), row = raw.w * 4;
  for (let y = 0; y < field.h; y++) {
    const i = (y + 45) % field.h * row;
    field.p.set(raw.p.subarray(i, i + row), y * row);
  }
  return field;
}

function close(name, swatch, suffix = '') {
  const raw = Picture.open(path(land + '-' + name + suffix + '.png')), q = new Picture(N, N);
  assert(raw.w === 1254 && raw.h === 1254);
  const field = name === 'cut-sandstone' ? courses(raw) : raw;
  lay(q, field, sized(N / field.w, N / field.h));
  // The resampler counts samples beyond the canvas as clear. Divide that coverage
  // back out before matching the ends, or both outer columns carry a dark hairline.
  const p = q.p;
  for (let i = 0; i < p.length; i += 4) {
    for (let k = 0; k < 3; k++) p[i+k] /= p[i+3];
    p[i+3] = 1;
  }
  joinEnds(q, N * 4, 4);
  joinEnds(q, 4, N * 4);
  tint(q, name, swatch);
  writePng(path(dir + name + '-cuts.png'), q.bytes());
}

function tint(q, name, swatch) {
  const p = q.p;
  // Register each field to the brief's swatch in OKLab. Keep the variation of the brush.
  const bias = hexLab(swatch);
  // Leave a fraction of a lightness step for rounding the two gaps to eight-bit colour.
  if (name === 'sand') bias[0] += .003;
  if (name === 'sandstone') bias[0] -= .002;
  for (let i = 0; i < p.length; i += 4) {
    const colour = lab(p[i], p[i+1], p[i+2]);
    for (let k = 0; k < 3; k++) bias[k] -= colour[k] / (q.w*q.h);
  }
  for (let i = 0; i < p.length; i += 4) {
    const c = lab(p[i], p[i+1], p[i+2]);
    for (let k = 0; k < 3; k++) c[k] += bias[k];
    // Roll snow highlights off below L 88, keeping the separate walking edge brighter.
    if (name === 'snow') c[0] = .877 - .03 * Math.log1p(Math.exp((.849 - c[0]) / .03));
    // Quiet the repeating planes while keeping the narrow cracks distinct in grey.
    if (name === 'ice') {
      const contrast = .8 + .2 * smooth(.50,.46,c[0]);
      const L = .616 + contrast * (c[0] - .616);
      c[0] = L > .70 ? .70 + .018 * Math.tanh((L-.70)/.018) : L;
    }
    if (name === 'cut-sandstone' && c[0] > .69) c[0] = .69 + .085 * Math.tanh((c[0] - .69) / .085);
    if (land === 'dunes') {
      // The warm lamp adds red. Hold back orange in the shadows and keep C below 8.
      c[1] = Math.min(c[1], .021 - .014*smooth(.56,.72,c[0]));
      const chroma = Math.hypot(c[1], c[2]);
      const scale = Math.min(1, .076 / chroma);
      c[1] *= scale;
      c[2] *= scale;
    }
    const rgb = unlab(c);
    for (let k = 0; k < 3; k++) p[i+k] = clamp(rgb[k]);
  }
}

// The green-weighted blend in sandbox/look.md. d and l run from zero to one.
function light(sky, d, l, full = 1.25) {
  const day = mix(spec.none, sky.map(v => full*v), d*d);
  const bulb = mix(spec.none, lamp.map(v => full*v), l*l);
  return mix(day, bulb, bulb[1] ** 4 / (bulb[1] ** 4 + day[1] ** 4));
}
function sweep(full) {
  const lights = [];
  for (const sky of [spec.day, spec.dim]) for (let d = 0; d <= 10; d++)
    for (let l = 0; l <= 5; l++) lights.push(light(sky, d/10, l/5, full));
  return lights;
}
const world = sweep(1.25);

function checkLight(name, q, onWall = false) {
  const data = q.bytes(), exported = { bytes: () => data };
  const one = v => nearestDanger(exported, [[v,v,v]]);
  const results = [one(1), one(1/3), nearestDanger(exported, [lamp]), minDanger66(exported), nearestDanger(exported, world)];
  if (onWall) {
    assert.equal(results[0].brightEdge, 0, name + ' pale fringe');
    results.push(nearestDanger(exported, sweep(.9)));
  }
  console.log('  full, third, lamp, 66, 132' + (onWall ? ', wall' : '') + ':',
    results.map(r => r.best.toFixed(2) + ' ' + r.of).join(', '));
  for (const r of results) assert(r.best >= 8, name + ' too near ' + r.of);
}

// Find the darkest row of each mortar joint, including the course across the wrap.
function checkCourses(L, mean) {
  const joints = [];
  let low = Infinity;
  for (let y = 0; y < N; y++) {
    let row = 0;
    for (let x = 0; x < N; x++) row += L[y*N+x] / N;
    if (row >= mean - 12) low = Infinity;
    else if (row < low) {
      if (low === Infinity) joints.push(y);
      else joints[joints.length-1] = y;
      low = row;
    }
  }
  const heights = joints.map((y,i) => ((joints[i+1] ?? joints[0]+N) - y) * 16 / N);
  console.log('  courses', heights.length, 'height in Blocks', Math.min(...heights).toFixed(2), Math.max(...heights).toFixed(2));
  assert.equal(heights.length, 14);
  assert(heights.every(h => h >= 1 && h <= 1.3));
}

function check(name, q) {
  assert(q.w === N && q.h === N && N % 4 === 0);
  const lightness = new Float32Array(N*N);
  let sum = 0, brightest = 0, chroma = 0;
  for (let i = 0; i < q.p.length; i += 4) {
    assert.equal(q.p[i+3], 1);
    const [L, a, b] = lab(q.p[i], q.p[i+1], q.p[i+2]);
    sum += lightness[i/4] = 100 * L;
    brightest = Math.max(brightest, 100 * L);
    chroma = Math.max(chroma, 100 * Math.hypot(a, b));
  }
  const mean = sum / (N*N);
  console.log(name, 'L (mean, max), C max', ...[mean, brightest, chroma].map(v => v.toFixed(2)));
  checkLight(name, q);
  if (name === 'snow') assert(brightest <= 88);
  if (name === 'ice') {
    assert(Math.abs(mean-61.6) <= .2 && brightest <= 72, 'The surface gleam must lead');
    // Exclude the rare cracks and glints. The broad planes must carry the contrast.
    const sorted = lightness.slice().sort();
    const low = sorted[Math.floor(sorted.length*.01)], high = sorted[Math.floor(sorted.length*.99)];
    console.log('  planes L (1st, 99th percentiles), crack min', low.toFixed(2), high.toFixed(2), sorted[0].toFixed(2));
    assert(low >= 52.5 && low <= 54 && high >= 69.5 && high <= 71, 'Check ice plane contrast');
    assert(high-low >= 16 && high-low <= 18.5 && sorted[0] <= 48, 'Check ice planes and cracks');
  }
  if (name === 'cut-sandstone') {
    assert(brightest <= 78);
    checkCourses(lightness, mean);
  }
  if (land === 'dunes') assert(chroma <= 8);
  for (const [axis,step,stride] of [['x',1,N],['y',N,1]]) {
    let wrap = 0, inside = 0, rim = 0;
    for (let i = 0; i < N; i++) {
      const a = stride*i, b = a + step*(N-1);
      wrap += Math.abs(lightness[a] - lightness[b]);
      rim += (Math.abs(lightness[a] - lightness[a+step]) + Math.abs(lightness[b] - lightness[b-step]))/2;
      for (let j = a; j < a + step*(N-1); j += step) inside += Math.abs(lightness[j] - lightness[j+step]);
    }
    wrap /= N;
    inside /= N*(N-1);
    console.log('  ' + axis, 'wrap / rim / inside', wrap.toFixed(3), (rim/N).toFixed(3), inside.toFixed(3));
    assert(wrap <= 1.25 * inside, name + ' visible step across ' + axis);
    if (name === 'ice') assert(wrap <= .15, 'Ice join on ' + axis);
    assert(rim/N <= 1.75 * inside, name + ' dark or bright rim on ' + axis);
  }
  return mean;
}

if (action === 'make') mkdirSync(path(dir), { recursive: true });
const tiles = {};
for (const [name, swatch, suffix] of spec.tiles) {
  if (action === 'make') close(name, swatch, suffix);
  const q = Picture.open(path(dir + name + '-cuts.png'));
  tiles[name] = { q, L: action === 'view' ? null : check(name, q) };
}

if (land === 'dunes' && action !== 'view') {
  const loose = tiles.sand.L, packed = tiles['packed-sand'].L, stone = tiles.sandstone.L;
  assert(loose - packed >= 9.1 && loose - stone >= 22.1 && packed - stone >= 13);
  // A common linear light multiplier scales OKLab lightness by its cube root.
  console.log('  third-light L, falling / held / rock:', ...[loose,packed,stone].map(l => (l/Math.cbrt(3)).toFixed(2)));
}
let carvings;
if (land === 'dunes') {
  const { stones } = await import('./dunes-carvings.mjs');
  const [,swatch] = spec.tiles.find(([name]) => name === 'cut-sandstone');
  carvings = stones(action, q => tint(q, 'cut-sandstone', swatch));
  if (action !== 'view') checkLight('carvings', carvings.sheet, true);
}
if (action !== 'check') {
  const { proofs } = await import('./side-ground-view.mjs');
  proofs(land, tiles, (night, d, l, full) => light(night ? spec.dim : spec.day, d, l, full), carvings);
}
