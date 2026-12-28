// node docs/design-system/tools/side-ground.mjs whitewood [make]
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
      ['ice', '#578cad']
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

function close(name, swatch) {
  const raw = Picture.open(path(land + '-' + name + '.png')), q = new Picture(N, N);
  assert(raw.w === 1254 && raw.h === 1254);
  lay(q, raw, sized(N / raw.w));
  // The resampler counts samples beyond the canvas as clear. Divide that coverage
  // back out before matching the ends, or both outer columns carry a dark hairline.
  const p = q.p;
  for (let i = 0; i < p.length; i += 4) {
    for (let k = 0; k < 3; k++) p[i+k] /= p[i+3];
    p[i+3] = 1;
  }
  joinEnds(q, N * 4, 4);
  joinEnds(q, 4, N * 4);

  // Register each field to the brief's swatch in OKLab. Keep the variation of the brush.
  const bias = hexLab(swatch);
  for (let i = 0; i < p.length; i += 4) {
    const colour = lab(p[i], p[i+1], p[i+2]);
    for (let k = 0; k < 3; k++) bias[k] -= colour[k] / (N*N);
  }
  for (let i = 0; i < p.length; i += 4) {
    const c = lab(p[i], p[i+1], p[i+2]);
    for (let k = 0; k < 3; k++) c[k] += bias[k];
    // Roll snow highlights off below L 88, keeping the separate walking edge brighter.
    if (name === 'snow') c[0] = .877 - .03 * Math.log1p(Math.exp((.849 - c[0]) / .03));
    const rgb = unlab(c);
    for (let k = 0; k < 3; k++) p[i+k] = clamp(rgb[k]);
  }
  writePng(path(dir + name + '-cuts.png'), q.bytes());
}

// The green-weighted blend in sandbox/look.md. d and l run from zero to one.
function light(sky, d, l) {
  const day = mix(spec.none, sky.map(v => 1.25*v), d*d);
  const bulb = mix(spec.none, lamp.map(v => 1.25*v), l*l);
  return mix(day, bulb, bulb[1] ** 4 / (bulb[1] ** 4 + day[1] ** 4));
}
const world = [];
for (const sky of [spec.day, spec.dim]) for (let d = 0; d <= 10; d++)
  for (let l = 0; l <= 5; l++) world.push(light(sky, d/10, l/5));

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
  const one = v => nearestDanger(q, [[v,v,v]]);
  const results = [one(1), one(1/3), nearestDanger(q, [lamp]), minDanger66(q), nearestDanger(q, world)];
  console.log(name, 'L (mean, max), C max', ...[mean, brightest, chroma].map(v => v.toFixed(2)));
  console.log('  full, third, lamp, 66, 132:', results.map(r => r.best.toFixed(2) + ' ' + r.of).join(', '));
  for (const r of results) assert(r.best >= 8, name + ' too near ' + r.of);
  if (name === 'snow') assert(brightest <= 88);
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
    assert(rim/N <= 1.75 * inside, name + ' dark or bright rim on ' + axis);
  }
  return mean;
}

if (action === 'make') mkdirSync(path(dir), { recursive: true });
const tiles = {};
for (const [name, swatch] of spec.tiles) {
  if (action === 'make') close(name, swatch);
  const q = Picture.open(path(dir + name + '-cuts.png'));
  tiles[name] = { q, L: action === 'view' ? null : check(name, q) };
}

if (action !== 'check') {
  const { proofs } = await import('./side-ground-view.mjs');
  proofs(land, tiles, (night, d, l) => light(night ? spec.dim : spec.day, d, l));
}
