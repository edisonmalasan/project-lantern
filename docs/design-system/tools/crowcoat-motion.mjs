// CoatMind, Swing and Mob.cs. Draw from the feet. Positive angles go clockwise.
import { clip, times, on } from './hill-ram-motion.mjs';
import { smooth } from './painted.mjs';

export function prepare(reduce) {
  reduce('art/crowcoat/crowcoat-cuts', {
    coat: [151], basket: [95], rake: [198], hayfork: [380], boot: [55],
    'crow-peek': [61], 'crow-fly': [90], 'crow-walk': [90],
    // A second cut of the rake handle. The original sheet has no pole.
    pole: [248, { box: [885, 77, 1278, 124], pivot: [889, 100] }]
  });
}

const sine = phase => Math.sin(phase * 2 * Math.PI);
const part = (name, x, y, turn = 0, sx = 1, sy = 1, light = 1) => ({ name, x, y, turn, sx, sy, light });
function coat({ sway = 0, lean = 0, sink = 0, head = 0, fork = 18, rake = 10, fold = 0,
  stiff = false, hangs = false, feet, glow = false, rustle = 0 } = {}) {
  const body = part('coat', sway, -.25 + sink, lean);
  const arm = on(body, 'hayfork', .27, -.79, fork - lean, hangs ? .57 : 1);
  const back = on(body, 'rake', -.17, -.83, rake - lean, -1, -1, .82);
  const basket = on(body, 'basket', .024, -1.07, head);
  const pieces = [back, arm];
  if (hangs) {
    pieces.unshift(part('pole', 0, 0, -90));
    // Five heads tipped down in a row. The middle of the perch is behind the basket.
    for (const [i, x] of [-1.06, -.73, .56, .88, 1.2].entries())
      pieces.push(part('crow-peek', x, -1.07, i < 2 ? 32 : -32, i < 2 ? .85 : -.85, .85));
  } else {
    pieces.push(...(feet ?? [part('boot', -.18, 0, 0, 1, 1, .7), part('boot', .14, 0)]));
  }
  pieces.push(body);
  if (!hangs) {
    // Lose the outer pairs at two and one thirds of Health. One eye always gives it away.
    const peek = (x, y, turn, side, minHealth) => ({
      ...on(body, 'crow-peek', x, y, turn, side, 1), minHealth
    });
    if (!stiff) pieces.push(
      peek(-.34, -.57, -9 + rustle, -1, 21), peek(.27, -.37, -10 - rustle, 1, 21),
      peek(.28, -.84, 8 + rustle, 1, 11), peek(-.21, -.95, 8 - rustle, -1, 11));
    pieces.push(peek(.045, -.62 - fold, 9 + rustle, 1, 1));
  }
  pieces.push(basket);
  return { parts: pieces, glow };
}

function walk(t) {
  const u = t / .32, bob = sine(u * 2);
  const feet = [-1, 1].map((side, i) => {
    const f = (u + i / 2) % 1, lift = f < .5 ? 0 : Math.sin((f - .5) * 2 * Math.PI);
    // Five Blocks/s. During contact the sole moves back the distance the Host advanced.
    return part('boot', .4 - 1.6 * Math.min(f, 1 - f), -.16 * lift, -18 * lift, 1, 1, i ? 1 : .7);
  });
  return coat({ feet, sway: .056 * sine(u), lean: 5 + 2 * sine(u), sink: -.042 * bob,
    head: -4 + 6 * sine(u - .1), fork: 17 + 3 * bob, rake: 9 - 5 * bob, rustle: 6 * sine(u) });
}

function wind(t) {
  const lift = smooth(.04, .57, t), shake = sine(t * 10) * Math.sin(t / .8 * Math.PI);
  return coat({ glow: true, fork: 18 - 60 * lift + 2 * shake, rake: 10 + 14 * lift,
    lean: -4 * lift, sink: .045 * lift, head: 9 * lift, rustle: 14 * shake });
}
function swing(t) {
  const a = smooth(0, .14, t), settle = smooth(.14, .2, t);
  return coat({ glow: true, fork: -42 + 61 * a - 2 * settle, rake: 24 - 26 * a,
    lean: -4 + 9 * a, sink: .045 + .035 * a, head: 9 - 17 * a, rustle: -8 * a });
}
function recover(t) {
  const a = 1 - smooth(.38, 1.5, t), wobble = Math.exp(-4 * t) * sine(2 * t);
  return coat({ fork: 18 - a - 2 * wobble, rake: 10 - 12 * a, lean: 5 * a,
    sink: .08 * a, head: -8 * a + 12 * wobble, rustle: -8 * a });
}

function beaten(t) {
  const drop = smooth(0, .38, t), roll = smooth(.16, .71, t), run = smooth(.59, 1.4, t);
  const step = Math.sin(run * 12 * Math.PI);
  return { parts: [
    part('rake', -.17, -1.08 + .99 * drop, 10 * (1 - drop), -1, -1),
    part('hayfork', .27, -1.04 + .82 * drop, 18 * (1 - drop)),
    part('boot', -.18, 0), part('boot', .14, 0),
    part('coat', 0, -.25 - .24 * drop, 90 * drop),
    part('basket', -.03 - .72 * roll, -1.31 + .92 * roll, -97 * roll),
    part('crow-walk', .12 + 2.4 * run, -.52 * (1 - drop) - .04 * Math.abs(step), -5 * step)
  ] };
}

export function motions() {
  return { sheet: 'crowcoat', warningPart: 'hayfork', danger: 'sweep', moves: [
    clip('thing', 1, true, [0, 1], () => coat({ hangs: true, rake: 0, fork: 0 })),
    clip('stands', 2, true, times(2, 12), t => coat({ head: 5 * sine(t / 2), fold: .035 * sine(t), rustle: 5 * sine(t) })),
    clip('walks', .32, true, times(.32, 16), walk),
    clip('frozen', 1, true, [0, 1], () => coat({ stiff: true, fork: 0, rake: 0 })),
    clip('warns', .8, false, times(.8, 32), wind),
    clip('strikes', .2, false, times(.2, 10), swing),
    clip('rests', 1.5, false, [0, .08, .18, .38, .62, .9, 1.25, 1.5], recover),
    // Overlay only. The two lost birds leave while the remaining crows keep their act.
    clip('hurt', .5, false, times(.5, 8), t => ({ parts: [-1, 1].map(side =>
      part('crow-fly', side * (.28 + 2.65 * t), -.82 + t - 6 * t * t, -side * 27 * sine(t * 4), side)) })),
    clip('beaten', 1.4, false, times(1.4, 36), beaten)
  ] };
}
