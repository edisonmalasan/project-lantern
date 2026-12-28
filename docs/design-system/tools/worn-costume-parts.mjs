// The two costumes of the Lantern Spirit: Turnip Grin on the face and Wooden Head above it. One cut of each for every mask.
// The measures are those of art/mask-art.js: 0,0 is the collar, up is negative, everybody looks right, 1 is 0.008 Blocks.
// What the README asks of whatever is worn on the head: the mask's outline and bright edge, both eyes and two thirds of the fire stay free.
import { createRequire } from 'node:module';
import { drawn } from './drawn.mjs';
import { INK, BRASS } from './house-parts.mjs';

const Mask = createRequire(import.meta.url)('../art/mask-art.js');
export const FOUR = ['wick', 'reed', 'tallow', 'glim'], SCALE = 2;
/** Every cell in units of the drawing: from its left and upper edge to the collar, and its size. */
export const CELL = { x: 48, y: 68, w: 96, h: 88 };

const f = v => Math.round(v * 100) / 100;
const P = (d, c, x = '') => `<path d="${d}" fill="${c}" ${x}/>`, L = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
/** Moves and stretches a path of M L C Q Z. */
const T = (d, x, y, k = 1, ky = k, turn = 0) => { const c = Math.cos(turn * Math.PI / 180), s = Math.sin(turn * Math.PI / 180); return d.replace(/(-?[\d.]+)[ ,]+(-?[\d.]+)/g, (_, a, b) => `${f(x + a * k * c - b * ky * s)} ${f(y + a * k * s + b * ky * c)}`); };
const paint = svg => drawn(svg, CELL.w * SCALE, CELL.h * SCALE, { x: CELL.x * SCALE, y: CELL.y * SCALE, scale: SCALE });
/** Keeps of a picture what lies in a shape, and not in another. */
function within(q, inside, outside) { const a = paint(P(inside, '#fff')), b = outside && paint(P(outside, '#fff') + L(outside, '#fff', 3)); for (let i = 0; i < q.w * q.h; i++) { const k = a.p[i * 4 + 3] * (b ? 1 - b.p[i * 4 + 3] : 1); for (let j = 0; j < 4; j++) q.p[i * 4 + j] *= k; } return q; }
const over = (q, top) => { for (let i = 0; i < q.p.length; i += 4) { const k = 1 - top.p[i + 3]; for (let j = 0; j < 4; j++) q.p[i + j] = top.p[i + j] + q.p[i + j] * k; } return q; };

// ---------------------------------------------------------------- Turnip Grin
// A slice of turnip with a grin cut into it, tied on under the eyes. Its skin is dull, only the grin is light, and less so than the eyes.
const SKIN = ['#85747f', '#5e5160', '#a08e96'], FLESH = ['#d8cba0', '#a99a75'], LEAF = ['#7ea06c', '#527050', '#a5bf8a'];
// cheek: how far left and right of the middle, 2.9, the grin ends, and how high; low: its lowest point; thick: how thick it is there.
const FACE = {
  wick: { cheek: 13.4, up: -15.6, low: -.6, thick: 6.6 }, reed: { cheek: 10.8, up: -13.6, low: 4.6, thick: 10.4 },
  tallow: { cheek: 19.6, up: -16.4, low: -2, thick: 5.6 }, glim: { cheek: 13.2, up: -4.6, low: 5.6, thick: 8.4 }
};
// The open eye of mask-art.js.
const LID = 'M-3 0.6C-3 -3 -1.2 -5.6 1.4 -8.4C2.8 -5 3.5 -2.4 3.3 0.8C3.1 4 1.8 5.6 0 5.6C-1.9 5.6 -3 3.8 -3 0.6Z';
// Where the leaf is tied to: the temple at the back.
const TEMPLE = { wick: [-19.6, -23, 0], reed: [-15.8, -25, 0], tallow: [-26.4, -20, 0], glim: [-22.6, -27.4, 24] };
function turnip(who) {
  const { cheek: c, up, low, thick } = FACE[who], m = 2.9, own = Mask.MASK[who].d, half = who === 'glim';
  // Glim's is half a mask: there the slice hangs under it, as a chin.
  const slice = half ? 'M-13.6 -14C-13.4 -2 -6.4 8.6 3 10.4C12 8.6 18.4 -2 18.8 -14Z' : own;
  const skin = half ? slice : `M-40 -20C-30 -19 ${m - c * .9} -20 ${m - c * .62} -10C${m - 5} -5 ${m - 2} -8 ${m} -11C${m + 2} -8 ${m + 5} -5 ${m + c * .62} -10C${m + c * .9} -20 34 -19 44 -20L44 20L-40 20Z`;
  const lip = (y, k) => `C${f(m - c * .8)} ${f(up + (y - up) * .72 * k)} ${f(m - c * .4)} ${f(y)} ${m} ${f(y)}C${f(m + c * .4)} ${f(y)} ${f(m + c * .8)} ${f(up + (y - up) * .72 * k)} ${f(m + c)} ${up}`;
  const back = (y, k) => `C${f(m + c * .74)} ${f(up + (y - up) * .72 * k)} ${f(m + c * .4)} ${f(y)} ${m} ${f(y)}C${f(m - c * .4)} ${f(y)} ${f(m - c * .74)} ${f(up + (y - up) * .72 * k)} ${f(m - c)} ${up}Z`;
  const grin = `M${f(m - c)} ${up}${lip(low, 1)}${back(low - thick, .96)}`;
  let art = P(skin, SKIN[0]) + P(half ? 'M8 -14C9 -4 4 4 -6 6L2 14L24 8L22 -14Z' : `M${m + c * .74} -13C${m + c * .6} -5 ${m + 2} ${low - 1} ${m - 12} ${low + 2}L${m} 20L44 20L44 -20Z`, SKIN[1]) + (half ? '' : L(skin, INK, 1.7));
  if (who === 'wick' || who === 'reed') {
    // Allow the pale band two pixels at its bend. Measure from the middle
    // of that band to the tips, keeping the single nick away from the bend.
    const unit = 1 / (.008 * 77), w = (who === 'wick' ? 4.5 : 4) * unit, y = who === 'wick' ? -2.7 : .4;
    const arc = T('M-1 -2C-.64 -1 -.38 -1 0 -1C.38 -1 .64 -1 1 -2C.84 .05 .46 1 0 1C-.46 1 -.84 .05 -1 -2Z', m, y, w, unit);
    const nick = T('M-2.2 -1.6L-1.1 -1.6L-1.25 -.08L-2 -.08Z', m, y, unit);
    art += L(arc, INK, 2.3) + P(arc, FLESH[0]) + P(nick, INK);
  } else {
    art += L(grin, INK, 3) + P(grin, FLESH[0]) + P(`M${m} ${f(low - thick * .4)}C${f(m + c * .4)} ${f(low - thick * .4)} ${f(m + c * .8)} ${f(up + (low - up) * .6)} ${f(m + c)} ${up}${back(low + 1, 1).replace(/C[^C]*Z$/, '')}L${m} ${f(low + 1)}Z`, FLESH[1], 'fill-opacity=".55"');
    // Cut with a knife, like a lantern's: one tooth left standing above, one below, and the rest is an open grin.
    const s = c / 13.4, tooth = (u, up2) => { const x = m + u * s, y = low - thick / 2 - u * u * .045 * (half ? 1 : 1.3) / s, w = 2.1 * Math.max(1, s * .9), a = up2 ? y - thick * .72 : y + thick * .72, b = y + (up2 ? .5 : -.5); return `M${f(x - w)} ${f(a)}L${f(x + w)} ${f(a)}L${f(x + w * .8)} ${f(b)}L${f(x - w * .9)} ${f(b)}Z`; };
    for (const [u, up2] of [[-4.6, true], [4.2, false]]) art += P(tooth(u, up2), INK);
  }
  let q = paint(art); const rim = half ? null : insetOf(who);
  if (half) q = over(paint(L(slice, INK, 4.4)), within(q, slice)), q = within(q, 'M-40 -60L44 -60L44 30L-40 30Z', own);
  else q = within(q, rim);
  // No paint over an eye, however it looks: open, wide, fierce, soft or hurt.
  const eyes = paint(Mask.EYES.x.map((x, i) => [...Object.values(Mask.LOOK), LID].map(d => { const e = T(d.replace(/([MLC])/g, ' $1 '), x, Mask.EYES.y, i ? 1.16 : -1.16, 1.12); return P(e, '#fff') + L(e, '#fff', 2.4); }).join('')).join(''));
  for (let i = 0; i < q.w * q.h; i++) for (let j = 0; j < 4; j++) q.p[i * 4 + j] *= 1 - eyes.p[i * 4 + 3];
  // One leaf, tied to the temple at the back: it swings there, and says what this was.
  const [x, y, turn] = TEMPLE[who], o = d => T(d, x, y, 1, 1, turn), leaf = 'M0 0C-6 -5 -13 -4 -17 2C-13 1 -13 4 -15 7C-9 8 -3 6 0 0Z', small = 'M0 0C-2 4 -7 6 -8 12C-3 12 1 8 1 1Z';
  const tie = L(o('M0 0L6 1.4'), INK, 2.6) + L(o('M0 0L6 1.4'), '#d8c492', 1.1) + L(o(leaf) + o(small), INK, 3.6) + P(o(small), LEAF[1]) + P(o(leaf), LEAF[0]) + P(o('M-1 1C-6 1 -11 2 -14.6 6.4C-9 7.4 -3 5.6 0 0Z'), LEAF[1]) + L(o('M-2 -.4C-7 -1.4 -11 -.8 -14 1.6'), LEAF[2], 1.1) + P(o('M-1.8 -2L1.4 -1.8L1.5 1.8L-1.6 2Z'), '#d8c492', `stroke="${INK}" stroke-width="1.4" stroke-linejoin="round"`);
  return over(q, paint(tie));
}
/** The metal inside a mask's bright edge, as one path. It repeats inset() of mask-art.js. */
function insetOf(who) { const [cx, cy, sx, sy] = { wick: [1.7, -19, .862, .888], reed: [2.3, -21, .83, .905], tallow: [2.5, -18, .905, .87] }[who]; return T(Mask.MASK[who].d.replace(/([MLC])/g, ' $1 '), cx - .5 - cx * sx, cy + .4 - cy * sy, sx, sy); }

// ---------------------------------------------------------------- Wooden Head
// The front half of a camel from a fair: painted wood, a sleepy lid, too many teeth, and nothing behind the brass band. It sits on the brow and looks where its wearer looks.
const WOOD = ['#9a7350', '#664a38', '#bf976b'], MUZZLE = ['#c0a27c', '#8f7355'], TEETH = '#d9d0b4', HAIR = ['#5d4a3c', '#7b6450'];
// The middle and the width. Tallow's sits forward: in the middle it left two tips of the fire that looked like horns.
const SPREAD = { wick: [1.8, .94], reed: [2.6, .74], tallow: [8.6, 1.1], glim: [1.6, 1.04] };
function camel(who) {
  const [m, k] = SPREAD[who], o = d => T(d, m, -2.6, k, .92), stroke = (d, w) => L(d, INK, w);
  const head = o('M-18 -33C-19 -40 -18.6 -47 -15 -52.6C-11 -58.4 -3 -60 3 -56.6C7 -54 9 -50.6 13 -49.8C18 -49.4 20.4 -46.4 20 -42.6C19.8 -39.6 18 -38 15.6 -37.6C14.6 -34.6 11 -33.4 7 -34C-1 -36.4 -10 -36 -18 -33Z');
  const muzzle = o('M9 -52C15 -50.8 21 -49 20.4 -42.6C20 -39 17 -37.4 13 -37.6C8.6 -38.4 6 -42 6.2 -46C6.4 -48.6 7.4 -51 9 -52Z'), ear = o('M-9.4 -53.4C-13.6 -58 -18.6 -58.6 -21 -56.6C-19.4 -52.4 -14.6 -49.6 -9.8 -50.4Z'), tuft = o('M-6 -56.6C-7.4 -59.6 -5.4 -61.8 -2.6 -62.4C-2.8 -61.2 -2 -60.8 -.6 -61.6C.8 -62.2 2.6 -61.8 3.6 -60.6C2.2 -60 3.4 -58.6 4.6 -57C1 -58 -3 -58 -6 -56.6Z');
  const gums = o('M6.4 -41.6C9.4 -38.8 14 -38 18.8 -39.2C18 -36.4 14.6 -34.6 11 -34.8C7.6 -35.4 5.8 -38 6.4 -41.6Z');
  let art = stroke(head, 4.4) + stroke(ear, 4.2) + stroke(tuft, 4) + stroke(muzzle, 4);
  art += P(tuft, HAIR[0]) + P(o('M-4.4 -58C-5 -60 -3.6 -61.2 -2.8 -61.4C-2.4 -60 -1 -59.4 .6 -60.4L1 -58.4Z'), HAIR[1]);
  art += P(head, WOOD[0]) + P(o('M-18 -33C-18.6 -37 -18.6 -40 -18.2 -43C-10 -39.6 -3 -41 3 -45C5 -40 9 -36 15 -37C14 -34 11 -33.4 7 -34C-1 -36.4 -10 -36 -18 -33Z'), WOOD[1]) + P(o('M-14.4 -50C-11 -56.4 -4 -58.4 2 -55.4C-3 -56 -9 -54.4 -11.6 -49Z'), WOOD[2]);
  art += P(ear, WOOD[1]) + P(o('M-12 -52.4C-14.6 -55.4 -17.6 -56.6 -19.4 -56C-17.4 -53.4 -15 -52 -12 -51.6Z'), WOOD[0]);
  art += P(gums, INK) + [7.6, 10, 12.4, 14.8, 17].map((x, i) => P(o(`M${x - .9} ${[-40.4, -39.4, -38.9, -38.7, -38.8][i]}L${x + .95} ${[-39.6, -39, -38.7, -38.6, -39.2][i]}L${x + .7} ${[-36.8, -36.4, -36, -36.3, -37][i]}L${x - .7} ${[-37.4, -36.7, -36, -36, -36.6][i]}Z`), TEETH)).join('');
  art += P(muzzle, MUZZLE[0]) + P(o('M7 -44C10 -41.6 15 -41.4 20.2 -44C20.4 -40 17 -37.6 13 -37.6C9 -38.2 6.6 -41 7 -44Z'), MUZZLE[1]) + stroke(o('M16.6 -46.6L18 -45.4'), 1.9) + stroke(o('M9.4 -51.4C7.2 -48.6 6.6 -45 8 -41.4'), 1.4);
  // A sleepy lid with lashes. It is paint: it never shines.
  art += P(o('M-3 -49.6C-2 -53 4.6 -53.6 6 -50C5 -46.8 -1.6 -46.4 -3 -49.6Z'), '#cfc5a8', `stroke="${INK}" stroke-width="1.7"`) + P(o('M1.4 -50L5 -50C4.8 -47.8 1.8 -47.6 1.4 -50Z'), INK) + P(o('M-3.4 -49.6C-2.4 -53.8 5 -54.2 6.4 -50C3 -50.8 0 -50.6 -3.4 -49.6Z'), HAIR[1]) + stroke(o('M-3.6 -49.4C0 -50.8 3.4 -50.8 6.6 -49.8'), 1.6);
  // Where the other half was: the brass band, and its nails.
  const band = o('M-19 -33.4C-19.6 -40 -19.4 -46 -17 -51L-12.6 -48.8C-14.4 -44 -14.6 -39 -14 -34.4Z'); art += P(band, BRASS[0], `stroke="${INK}" stroke-width="2" stroke-linejoin="round"`) + P(o('M-18.6 -34C-18.8 -37 -18.8 -39.6 -18.6 -42L-14.6 -41C-14.6 -38.6 -14.4 -36.6 -14.2 -34.8Z'), BRASS[1]) + [[-16.4, -45.6], [-16.8, -38]].map(([x, y]) => stroke(o(`M${x} ${y}L${x + .1} ${y}`), 2)).join('');
  // Grain, and a chip in the paint.
  return paint(art + L(o('M-10.6 -45C-7 -47 -5.6 -44.6 -8 -43.6M-9.6 -38.8C-5 -40 -1 -40.6 2 -42.6'), WOOD[1], 1.2) + P(o('M-8 -52.6L-5.6 -53.8L-4.6 -52L-6.4 -51.2Z'), MUZZLE[0]));
}
export const pieces = FOUR.flatMap(who => [{ name: 'turnip-grin-' + who, who, draw: () => turnip(who) }, { name: 'wooden-head-' + who, who, hat: true, draw: () => camel(who) }]);
