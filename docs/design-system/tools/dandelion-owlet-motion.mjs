// OwletMind owns the 2.5 s stop and six-second regrowth. Swoop owns the path and the end of danger.
import { clip, times, on } from './hill-ram-motion.mjs';
import { smooth, thin } from './painted.mjs';

export function prepare(reduce) {
  reduce('art/dandelion-owlet/owlet-cuts', {
    'full-head': [124], 'bald-body': [74], bud: [84], 'wing-up': [146], 'wing-down': [124],
    claws: [70], 'seed-1': [35], 'seed-2': [32],
    // The near eye with its own pale rim, and a piece of plain fluff to close the eyes.
    eye: [40, { box: [321, 236, 397, 312], pivot: [359, 274] },
      q => thin(q, (x, y) => Math.hypot(x - 20, y - 20) <= 20 ? 1 : 0)],
    lid: [22, { box: [224, 228, 308, 312], pivot: [266, 270] }]
  });
}
const wave = t => Math.sin(2 * Math.PI * t);
const part = (name, x, y, turn = 0, sx = 1, sy = 1, light = 1) => ({ name, x, y, turn, sx, sy, light });
const seed = (i, x, y, angle) => part('seed-' + (1 + i % 2), x, y, angle);

// Keep eye cuts in the head's local space even as it bows and turns.
function face(head, shut, glow) {
  if (!shut && !glow) return [];
  const out = [];
  for (const [x, y, w, h] of [[72, -45, 1, 1], [173.5, -60, .69, .85]]) {
    const place = (name, sx, sy) => {
      const scale = name === 'eye' ? .46 : .92;
      return on(head, name, x * 124 / 525 / 160, y * 124 / 525 / 160, 0, sx * scale, sy * scale);
    };
    if (shut) out.push(place('lid', w, h), place('eye', w, h * .14));
    else out.push({ ...place('eye', w, h), grows: true });
  }
  return out;
}
function owl({ lift = 0, nod = 0, flap = 0, stretch = 0, shut = false, glow = false, growth, folded = false } = {}) {
  const head = part('full-head', 0, (glow ? -.607 : -.46) - lift, nod);
  const wing = folded ? 'wing-down' : 'wing-up';
  const back = on(head, wing, .24, -.05, folded ? -20 - nod : flap - 7, .8, .83, .76);
  const front = on(head, wing, -.21, -.04, folded ? 23 - nod : -flap, -1);
  const claws = part('claws', (glow ? -.015 : -.06) + .12 * stretch, (glow ? -.4 : -.332) - lift + .014 * stretch,
    7 - 17 * stretch, glow ? 1.23 : 1, glow ? 1.1 : .88);
  return { parts: [back, claws, head, ...face(head, shut, glow), front], glow, growth };
}

function ready(t) {
  const up = smooth(.04, .49, t), plunge = smooth(.55, .7, t);
  return owl({ glow: true, growth: 1 + .32 * smooth(0, .48, t), flap: 24 - 70 * up + 52 * plunge,
    nod: -11 * up + 20 * plunge, stretch: up, lift: .035 * up - .035 * plunge });
}
function dive(t) {
  const a = wave(t / .26);
  return owl({ glow: true, growth: 1.32, nod: 9 + 5 * a, stretch: 1, flap: 6 + 14 * a });
}
function bare(t, run) {
  const phase = t / .28, hop = run ? Math.abs(wave(phase)) : 0;
  const dip = run ? 0 : .07 * Math.exp(-3 * t) * wave(2.8 * t);
  const head = part('bald-body', 0, -.22 - .037 * hop + dip, run ? 15 + 6 * wave(phase) : -6 + 4 * wave(t));
  const legs = [-1, 1].map(side => part('claws', side * .052,
    -.188 - (run ? .042 * Math.max(0, side * wave(phase)) : 0),
    run ? -29 * side * wave(phase) : 0, .48, .53, side > 0 ? 1 : .68));
  return { parts: [on(head, 'wing-down', .06, -.08, -24, .42, .48, .8), ...legs, head,
    on(head, 'wing-down', -.04, -.07, run ? 24 + 10 * wave(phase) : 13, -.63, .58)] };
}

function scatter(t, count) {
  return { parts: Array.from({ length: count }, (_, i) => {
    const a = 2 * Math.PI * i / count + .16 * Math.sin(37 * i), u = t * (i % 2 ? .83 : 1);
    const radius = .16 + (1.15 + .4 * Math.cos(21 * i)) * (1 - Math.exp(-3 * u));
    return seed(i, Math.cos(a) * radius + .22 * u, -.52 + Math.sin(a) * radius * .53 - 1.14 * u + .88 * u * u,
      42 * wave(.7 * t + i / count));
  }) };
}

export function motions() {
  return { sheet: 'dandelion-owlet', warningPart: 'claws', alsoWarns: 'eye', danger: 'slam', moves: [
    // A daytime landscape option from the painting. OwletMind never issues a bud act.
    clip('bud', 2, true, times(2, 8), t => ({ parts: [part('bud', 0, 0, 4 * wave(t / 2))] })),
    clip('sleeps', 2, true, times(2, 8), t => owl({ shut: true, folded: true, nod: 10 + 3 * wave(t / 2) })),
    clip('circles', .36, true, times(.36, 12), t => owl({ lift: .032 * wave(t / .36),
      flap: 48 * wave(t / .36), nod: 4 * wave(t / .36 + .25) })),
    clip('warns', .7, false, times(.7, 14), ready),
    clip('strikes', .26, true, times(.26, 8), dive),
    clip('trail', .48, false, times(.48, 6), t => ({ parts: [seed(0, -.15 - .4 * t, -.5 - .37 * t, 26 * wave(t)),
      seed(1, -.35 - .2 * t, -.3 + .18 * t, -24 * wave(t))] })),
    clip('rests', 1.5, false, times(1.5, 24), t => owl({ nod: 17 - 13 * smooth(.9, 1.5, t),
      flap: 17 + 22 * wave(4 * t), lift: .03 * wave(4 * t) })),
    clip('bumped', 2.5, false, times(2.5, 20), t => owl({ folded: true, shut: true,
      nod: 18 + Math.exp(-3 * t) * 23 * wave(2 * t), lift: Math.exp(-4 * t) * .11 * Math.abs(wave(2 * t)) })),
    clip('bare', 2.5, false, times(2.5, 24), t => bare(t, false)),
    clip('flees', .28, true, times(.28, 12), t => bare(t, true)),
    clip('shed', .9, false, times(.9, 10), t => scatter(t, 10)),
    clip('hurt', .3, false, times(.3, 6), t => scatter(t, 2)),
    clip('beaten', 1.6, false, times(1.6, 14), t => scatter(t, 14))
  ] };
}
