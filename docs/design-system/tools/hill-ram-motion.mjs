// Bake joints into keys for a PC. The trial's walk, trot, scrape and gallop stay in hill-ram-rig.
import { ram, step, WALK, TROT, walk, trot, warn, rush } from './hill-ram-rig.mjs';
import { smooth } from './painted.mjs';

const sine = u => Math.sin(u * 2 * Math.PI);
const restFeet = () => [step(0), step(0), step(0), step(0)];
const round = v => +v.toFixed(4);

// An offset in the parent's own coordinates. Both horns and the eye turn about the neck.
export function on(parent, name, right, down, turn = 0, sx = 1, sy = 1, light = 1) {
  const a = parent.turn * Math.PI / 180, c = Math.cos(a), s = Math.sin(a);
  return { name, x: parent.x + c * right - s * down, y: parent.y + s * right + c * down,
    turn: parent.turn + turn, sx, sy, light };
}

// The new collar is a tuft, the neck stub goes under it. The spiral grows from above
// the eye socket. Hang the acorns from the tuft, clear of the eye even at full tilt.
function pose(p) {
  const parts = ram({ ...p, glow: 0, birds: [] });
  const get = name => parts.find(q => q.name === name);
  const body = get('body'), head = get('head');
  const out = [on(body, 'tail', -.8, -.37, p.tail ?? 0, 1.15, 1.15)];
  if (!p.folded) {
    for (const q of parts.filter(q => /-(upper|lower)$/.test(q.name)))
      out.push({ ...q, y: q.y + .014 }); // The stone soles end just above the old hinge.
    out.push(on(head, 'horn', -.23, -.25, 1, 1, 1, .66), head,
      on(head, 'eye', .377, -.128), on(head, 'horn', -.31, -.21));
  }
  out.push(on(body, 'body', .01, -.09, 0, 1, 1.42));
  const fall = p.fall ?? 0;
  out.push(on(body, 'sod-1', -.12 - .81 * fall, -.49 + .95 * fall ** 2, -9 - 10 * fall),
    on(body, 'sod-2', .34 + .52 * fall, -.41 + .85 * fall ** 2, 4 + 10 * fall));
  const tree = on(body, 'trunk', -.32, -1.005, p.oak ?? 0, 1.15, 1.4);
  const nest = on(tree, 'nest', .46, -.89);
  const leaf = (i, x, y, turn, sx, sy) =>
    on(tree, 'leaves-' + i, x, y, turn + (p.leaves?.[i - 1] ?? 0), sx, sy);
  out.push(leaf(2, .44, -1.49, 4, 1.24, 1.55), tree,
    leaf(1, .02, -1.14, -4, 1.24, 1.47), leaf(3, .91, -1.04, 18, 1.14, 1.42));
  if (p.birds !== false) {
    for (const side of [-1, 1]) {
      const u = Math.max(0, (p.flight ?? 0) - (side > 0 ? .055 : 0));
      out.push(on(nest, 'bird-sits', side * (.08 + u * 1.15), -.18 - u * 1.65, side * u * 15, side));
    }
  }
  out.push(nest, on(body, 'bench', .09, -.89), on(body, 'daisy', .31, -.78, p.daisy ?? 0));
  if (!p.folded) {
    out.push(get('collar'));
    out.push(on(head, 'fringe', -.074, -.32, p.fringe ?? 0));
    for (const [i, turn] of (p.acorns ?? [0, 0, 0]).entries())
      out.push(on(head, 'acorn', -.33 + i * .144, -.255 + i * .031, turn));
  } else out.push(on(body, 'collar', .74, -.24, 16));
  return out;
}

export function clip(name, seconds, loop, times, sample) {
  let layers;
  const keys = times.map(time => {
    const p = sample(loop && time === seconds ? 0 : time), parts = p.parts ?? pose(p);
    layers ??= parts.map(({ name, sx = 1, sy = 1, light = 1, minHealth, grows }) =>
      ({ name, sx, sy, light, minHealth, grows }));
    if (parts.length !== layers.length || parts.some((q, i) => q.name !== layers[i].name))
      throw Error('A part changed order in ' + name);
    return { time: round(time), warning: p.glow ? 1 : 0, growth: p.growth && round(p.growth),
      wings: p.flight === undefined ? 0 : 1 + Math.floor(time * 12) % 2,
      pose: parts.flatMap(q => [round(q.x), round(q.y), round(q.turn)]) };
  });
  return { name, loop, seconds: round(seconds), layers, keys };
}
export const times = (seconds, n) => Array.from({ length: n + 1 }, (_, i) => seconds * (i / n));

function breathe(t) {
  const a = sine(t / 2.4);
  return { sink: .015 * a, head: 2 + 2 * a, oak: -a, leaves: [3 * a, a, 2 * a],
    tail: 8 * a, fringe: -4 * a, acorns: [4 * a, 3 * a, 5 * a] };
}
function gait(name, cycle, feet) {
  return clip(name, cycle.time, true, times(cycle.time, 16), t => {
    const a = sine(t / cycle.time), b = sine(2 * t / cycle.time - .14);
    return { ...feet(t), oak: -cycle.speed + 2 * a, leaves: [4 * b, 2 * b, 3 * b],
      tail: 8 * a, fringe: -5 + 5 * b, acorns: [9 * b, 7 * b, 10 * b] };
  });
}
function stamp(t) {
  const rise = smooth(0, .2, t), lift = smooth(.25, .5, t) * (1 - smooth(.5, .62, t));
  const thud = smooth(.56, .64, t) * (1 - smooth(.64, .9, t)), legs = restFeet();
  legs[3] = step(.18 * lift, .21 * lift, 23 * lift);
  return { legs, head: 16 - 22 * rise + 10 * thud, sink: .24 * (1 - rise) + .096 * thud,
    headX: -.24 * (1 - rise), headY: .1 * (1 - rise), oak: -5 * lift + 7 * thud,
    tilt: -3 * lift + 4 * thud, tail: -12 * lift, acorns: [-15 * thud, -10 * thud, -12 * thud] };
}
function warning(t) {
  const a = smooth(.12, .38, t), puff = sine(smooth(.43, .66, t));
  return { ...warn(t), glow: 1, flight: t, oak: 2 * a, fringe: -9 * a - 9 * puff,
    headY: .06 * a - .028 * puff, tail: 10 * a, acorns: [-9 * a, -7 * a, -10 * a] };
}
function recover(t, seconds) {
  const droop = 1 - smooth(seconds - .48, seconds, t), knock = Math.exp(-4 * t) * sine(2 * t);
  return { birds: false, head: 18 * droop + 14 * knock, sink: .07 * droop, tilt: -4 * droop,
    tail: 10 * droop, oak: 6 * droop + 6 * knock, leaves: [13 * knock, 10 * knock, 8 * knock],
    acorns: [-24 * knock, -18 * knock, -21 * knock],
    legs: [-.1, .15, -.13, .17].map(x => step(x * droop)) };
}

export function motions() {
  return { sheet: 'hill-ram', warningPart: 'horn', danger: 'slam',
    wings: ['bird-sits', 'bird-wings-up', 'bird-wings-down'],
    moves: [
      clip('lies', 2.4, true, times(2.4, 8), t => ({ ...breathe(t), folded: true, sink: .37 + .01 * sine(t / 2.4) })),
      clip('stands', 2.4, true, times(2.4, 8), breathe),
      gait('walks', WALK, walk), gait('trots', TROT, trot),
      clip('stamps', 1, false, [0, .2, .25, .4, .5, .56, .62, .64, .75, .9, 1], stamp),
      clip('warns', .7, false, [0, .07, .12, .18, .26, .3, .337, .38, .43, .48, .52, .557, .62, .66, .69, .7], warning),
      clip('rushes', .27, true, times(.27, 14), t => ({ ...rush(t), birds: false })),
      ...[1.2, 2.4].map(s => clip(s === 1.2 ? 'rests' : 'stunned', s, false,
        [0, .1, .2, .32, .42, .57, s - .48, s - .24, s], t => recover(t, s))),
      clip('hurt', .32, false, [0, .08, .18, .32], t => {
        const hit = 1 - smooth(.06, .32, t);
        return { fall: t / .32, head: 12 * hit, oak: -10 * hit, tail: 8 * hit, sink: .04 * hit };
      })
    ] };
}
