import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import { G, P, drawn } from './drawn.mjs';
import { Picture, chain, move, sized } from './painted.mjs';
import { FOUR, SCALE } from './worn-costume-parts.mjs';
import { finds, visible } from './worn-finds.mjs';
import { body, brow, handle, stamp } from './worn-finds-view.mjs';

const load = createRequire(import.meta.url), Mask = load('../art/mask-art.js'), Rig = load('../art/mask-rig.js');

function checkPlaces() {
  const hat = 'ParasolHat', wood = 'WoodenHead', pail = 'BucketAndSpade';
  const fall = { slow: true, up: true, fall: true, seconds: .1 };
  assert.equal(visible([wood, hat], fall).parasol, false);
  assert.equal(visible([null, hat, wood], fall).wooden, false);
  assert.equal(visible([null, pail, hat], fall).parasol, 'parasol-open');
  assert.equal(visible([null, pail], fall).parasol, false);
  assert.equal(visible([hat, null], fall).bucket, false);
  for (const [key, value] of Object.entries({ slow: false, up: false, fall: false, dash: true, forced: true, tether: true, ghost: true }))
    assert.equal(visible([hat], { ...fall, [key]: value }).parasol, 'parasol-folded', key);
  for (const { seconds, name } of finds.opening) assert.equal(visible([hat], { ...fall, seconds }).parasol, name);
  assert.notEqual(visible([hat], { ...fall, seconds: .099 }).parasol, 'parasol-open');
  for (const [step, angle] of [[0, 0], [.5, 12], [1, 0]]) assert.equal(visible([pail], { run: true, step }).angle, angle);
  assert.equal(visible([pail], { run: false, step: .5 }).angle, 0);
}

function size(cuts, unit, names) {
  let l = Infinity, r = -Infinity, t = Infinity, b = -Infinity;
  for (const name of names) {
    const { q, hingeX, hingeY } = cuts.get(name);
    for (let i = 0; i < q.w * q.h; i++) if (q.p[i * 4 + 3] >= .5) {
      const x = i % q.w - hingeX, y = Math.floor(i / q.w) - hingeY;
      l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1);
    }
  }
  return [r - l, b - t].map(v => Math.round(v * unit / SCALE));
}

const N = 340, x = 170, y = 300, origin = chain(move(x, y), sized(SCALE));
const solid = q => Uint8Array.from({ length: N * N }, (_, i) => q.p[4 * i + 3] >= .5);
const ink = svg => solid(drawn(svg, N, N, { x, y, scale: SCALE }));
function placed(cut, transform) {
  const page = new Picture(N, N);
  stamp(page, cut, chain(origin, transform));
  return solid(page);
}

function checkBrow(who, cuts) {
  const mask = ink(P(Mask.MASK[who].d, '#ffffff'));
  const front = finds.opening.map(v => placed(cuts.get(v.name), brow(who, move(0, 0))));
  const eyes = Object.keys(Mask.LOOK).map(look => ink(Mask.eyesOf(who, look)));
  for (const hat of front) {
    assert(!hat.some((v, i) => v && (i >= (y - 24 * SCALE) * N || eyes.some(e => e[i]))), who + ' eyes or rim');
  }
  // The centre is behind the fire. Only the front scallops and button can cover its edge.
  let least = 1;
  const b = body(who, 'fall'), winds = [{ flow: [.1, 190] }, { flow: [.55, -105] },
    { flow: b.flow.map(([f, to]) => [f, to - b.head]), own: b.own }];
  for (const shape of FOUR) for (const h of [1, .45]) for (const wind of winds) {
    const flame = ink(Mask.fire(who, h, { shape, sparks: false, ...wind })), edge = [];
    for (let i = N; i < N * N - N; i++)
      if (flame[i] && !mask[i] && !(flame[i - 1] && flame[i + 1] && flame[i - N] && flame[i + N])) edge.push(i);
    assert(edge.length > 50, 'Missing flame');
    for (const hat of front) least = Math.min(least, edge.filter(i => !hat[i]).length / edge.length);
  }
  assert(least >= 2 / 3, who + ' fire only ' + least);
  return least;
}

function checkHip(who, cut) {
  const art = new Map(Rig.body(who).map(q => [q.name, q.art]));
  const paint = list => ink(list.map(q => G(art.get(q.part), `translate(${q.x} ${q.y}) rotate(${q.turn}) scale(${q.sx} ${q.sy})`)).join(''));
  let outside;
  for (const pose of ['idle', 'run', 'fall', 'swing', 'dig']) {
    const b = body(who, pose), parts = Rig.place(who, b, { shine: 0 }), { hipY } = Rig.joints(who, b);
    const pail = placed(cut, handle(who, hipY, pose === 'run' ? 12 : 0));
    const boots = paint(parts.filter(q => q.part === 'foot'));
    assert(!boots.some((v, i) => v && pail[i]), who + ' boot in ' + pose);
    const coat = paint(parts.filter(q => q.part.startsWith('strip')));
    assert(pail.some((v, i) => v && coat[i]), who + ' loose pail in ' + pose);
    if (pose === 'idle') {
      let all = 0, free = 0;
      for (let i = 0; i < pail.length; i++) if (pail[i]) { all++; free += !coat[i]; }
      outside = free / all;
      assert(outside >= .43 && outside <= .57, who + ' pail outside coat ' + outside);
    }
  }
  return outside;
}

export function checkFinds(cuts, unit) {
  checkPlaces();
  assert.deepEqual(size(cuts, unit, ['parasol-folded']), [18, 12]);
  assert.deepEqual(size(cuts, unit, ['parasol-open', finds.back]), [58, 18]);
  assert.deepEqual(size(cuts, unit, [finds.bucket]), [14, 18]);
  for (const who of FOUR) {
    const flame = checkBrow(who, cuts), outside = checkHip(who, cuts.get(finds.bucket));
    console.log(`${who}: eyes, rim and boots clear, at least ${(100 * flame).toFixed(1)}% of fire. ${(100 * outside).toFixed(1)}% of pail outside standing coat.`);
  }
}
