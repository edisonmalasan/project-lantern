// The two finds shared by all four masks. Draw here in screen pixels at 77 px per Block.
// Draw the fan opening from its pin, then its curved ribs under tension. No stretched copies.
import { drawn, E, G, L, P, out } from './drawn.mjs';
import { INK } from './house-parts.mjs';
import { SCALE } from './worn-costume-parts.mjs';

const teal = '#4b7f80', deep = '#2e5558', ivory = '#dfd9c6', shade = '#8a959c', brass = '#b5995b', gold = '#d8cb98';
const bead = (x, y, r) => E(x, y, r, r, brass, out(.85)) + E(x - r * .26, y - r * .3, r * .44, r * .37, gold);
const rod = (d, colour, w) => L(d, INK, w + 1.6) + L(d, colour, w);
const folded = P('M0 1L-8.5 -6Q-5.7 -9.5 0 -9.5Q5.8 -9.5 8.5 -6Z', ivory, out(1))
  + P('M0 0L-8 -6Q-6.4 -7.8 -4.4 -8.3ZM0 0V-9Q2 -9 4.3 -8.4Z', teal)
  + P('M0 0L7 -7L7.9 -6Z', shade)
  + L('M-4.5 -8.6L0 0V-9.3M0 0L4.5 -8.6', INK, .73) + bead(0, 0, 1.6);

// The middle strip goes behind the flame. The four scallops unfurl in front of the sides.
const back = rod('M0 0V-14.4', brass, 1.25) + bead(0, -14.6, .98)
  + P('M-6 -11Q0 -14.6 6 -11V-4H-6Z', teal, out(1));
function canopy(half, top, rim, rib) {
  const a = half - 1.35, b = rib, c = a * .39, t = top;
  const side = (inner, outer) =>
    P(`M${c * .52} ${t}Q${a * .87} ${t - 1.5} ${a} ${rim}Q${(a + b) / 2} ${rim - 4.7} ${b} ${rim}Q${(b + c) / 2} ${rim - 5} ${c} ${rim}Q${c} ${t * .75} ${c * .52} ${t}Z`, outer, out(1.05))
    + P(`M${c * .52} ${t}Q${b * .92} ${t + .6} ${b} ${rim}Q${(b + c) / 2} ${rim - 5} ${c} ${rim}Q${c} ${t * .75} ${c * .52} ${t}Z`, inner, out(.95))
    + bead(b, rim, .92) + bead(a, rim, .92);
  return rod(`M${-c} ${rim - 1}Q0 ${-rim - 1} ${c} ${rim - 1}`, brass, .92)
    + G(side(ivory, teal), 'scale(-1 1)') + side(teal, ivory)
    + P(`M${a * .81} ${rim - 5}Q${a * .91} ${rim - 4} ${a - .62} ${rim - .9}Q${a * .86} ${rim - 2.7} ${a * .78} ${rim - 2.2}Z`, shade)
    + bead(0, 0, 1.6);
}

// The handle, sand, leaning T, two-pixel lip and three points of the sandcastle are one cut.
const pail = rod('M-5.7 6Q-5.2 0 0 0Q5.2 0 5.7 6', '#93abb4', .85)
  + G(rod('M-2.3 6V.75M-4.3 .75H-.3', '#a37e55', 1.15), 'rotate(-20 -2.3 5)')
  + P('M-5.4 6Q-3.9 2.6 -.7 3.8Q2.8 1.9 5.7 6Z', '#e6dba9', out(.9))
  + P('M-6 6H6L4.5 16.45H-4.5Z', teal, out(1.1))
  + P('M3.1 6H5.4L4 15.9H.4Q3 12 3.1 6Z', deep)
  + P('M-6.5 5.5H6.5V7.5H-6.5Z', '#6ba0a0', out(1))
  + P('M-2.9 10L-1.9 9L-.9 10.7L.1 9L1.1 10.5L2.8 9.4L2.2 13.3H-2.4Z', gold);

const rows = [
  ['parasol-folded', 64, 32, 48, folded],
  ['parasol-1', 84, 42, 56, canopy(12, -10.6, -2.2, 7)],
  ['parasol-2', 128, 64, 60, canopy(19, -11.5, -2, 12)],
  ['parasol-3', 176, 88, 60, canopy(26, -11.7, -1.7, 17)],
  ['parasol-open', 196, 98, 60, canopy(29, -11.7, -1.5, 19)],
  ['parasol-back', 48, 24, 56, back],
  ['bucket-and-spade', 60, 30, 8, pail]
];
export const findHeight = 72;
export function findCuts() {
  return rows.map(([name, width, hingeX, hingeY, svg]) => ({
    name, width, height: findHeight, hingeX, hingeY,
    draw: () => drawn(svg, width, findHeight, { x: hingeX, y: hingeY, scale: SCALE / .616 })
  }));
}

// Coordinates in mask drawing units, before mirroring. The brow turns with the head.
export const finds = {
  brow: { wick: [2.5, -31], reed: [2.9, -35], tallow: [2.5, -30], glim: [3, -30] },
  opening: rows.slice(0, 5).map(([name], i) => ({ seconds: i * 25 / 1000, name })),
  back: 'parasol-back',
  hip: { wick: [-33, -10], reed: [-28, -10], tallow: [-37, -11], glim: [-32, -10] },
  ghostX: -17,
  bucket: 'bucket-and-spade', swingDegrees: 12
};

// Each peer passes the visible places in order. The elapsed time starts afresh on entry.
export function visible(places, state) {
  const hat = places.find(v => v === 'ParasolHat' || v === 'WoodenHead');
  const { slow, up, fall, dash, forced, tether, ghost, seconds = 0, step = 0, run } = state;
  const spread = slow && up && fall && !dash && !forced && !tether && !ghost;
  const parasol = hat === 'ParasolHat' && finds.opening.findLast(v => v.seconds <= (spread ? Math.max(0, seconds) : 0)).name;
  const angle = run && !ghost ? finds.swingDegrees * (1 - Math.cos(2 * Math.PI * step)) / 2 : 0;
  return { parasol, wooden: hat === 'WoodenHead', bucket: places.includes('BucketAndSpade'), angle };
}
