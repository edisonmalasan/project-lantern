// What style.md ("The 14 Meadow paintings") asks a script to change on each painted sheet, done to the cut pieces by cut.mjs. The paintings themselves stay as they are.
// L is the lightness of OKLab, 0 to 1. at: where the upper left corner of the piece lies on the painting.
import { Picture, clamp, copy, lab, smooth, unlab } from '../../tools/painted.mjs';
import { soft } from '../../tools/drawn.mjs';

/** Gives every pixel another colour. to(L, a, b, x, y, i) → [L, a, b], x and y on the painting. */
function each(q, at, to) {
  for (let y = 0, i = 0; y < q.h; y++) for (let x = 0; x < q.w; x++, i += 4) {
    const A = q.p[i + 3]; if (A < .004) continue;
    const c = unlab(to(...lab(q.p[i] / A, q.p[i + 1] / A, q.p[i + 2] / A), x + at[0], y + at[1], i));
    for (let k = 0; k < 3; k++) q.p[i + k] = clamp(c[k]) * A;
  }
}
const blurred = (q, R) => { const s = soft(copy(q), R); return i => { const A = s.p[i + 3] || 1; return lab(s.p[i] / A, s.p[i + 1] / A, s.p[i + 2] / A)[0]; }; };
/** Mixes linear colours towards their own light. */
export function duller(q, much, only = () => true) {
  for (let i = 0; i < q.p.length; i += 4) { if (!only(q.p[i], q.p[i + 1], q.p[i + 2])) continue; const y = .2126 * q.p[i] + .7152 * q.p[i + 1] + .0722 * q.p[i + 2]; for (let k = 0; k < 3; k++) q.p[i + k] += much * (y - q.p[i + k]); }
}

// ---------------------------------------------------------------- Oak wood: grain and inner seams nearly gone, cool bark, dark under the crotch; the straight inked ends run out, so that pieces join.
const ENDS = {
  // A neck is cut clean at 69. The piece above ends at 323, which is 95 on the neck, and is solid down to 300, which is 72.
  roots: [['top', 79, 71, 67]], plain: [['top', 79, 71, 67], ['bottom', 321, 300, 323]], knotted: [['top', 79, 71, 67], ['bottom', 321, 300, 323]], fork: [['top', 84], ['bottom', 321, 300, 323]],
  left: [['right', 624, 585, 632]], right: [['left', 884, 924, 876]], hook: [['right', 1420, 1372, 1430]]
};
function wood(q, name, at) {
  const { w, h, p } = q;
  // The row or column just inside the inked end is drawn on to the end, then it fades between the two other numbers.
  for (const [side, line, from, to] of ENDS[name]) {
    const across = side === 'left' || side === 'right', n = line ? Math.round(line - at[across ? 0 : 1]) : -1;
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      const v = across ? x : y, i = (y * w + x) * 4; if (side === 'top' || side === 'left' ? v < n : v > n) { const j = (across ? y * w + n : n * w + x) * 4, A = p[j + 3] ? Math.min(1, p[i + 3] / p[j + 3]) : 0; for (let k = 0; k < 4; k++) p[i + k] = p[j + k] * A; }
      if (from !== undefined) { const m = smooth(to, from, v + at[across ? 0 : 1]); if (m < 1) for (let k = 0; k < 4; k++) p[i + k] *= m; }
    }
  }
  const wide = blurred(q, 7);
  each(q, at, (L, a, b, x, y, i) => {
    if (L < .27) return [L * .95, a, b];
    const s = wide(i), crotch = name === 'fork' ? .13 * Math.exp(-(((x - 1300) / 62) ** 2) - ((y - 190) / 62) ** 2) : 0, v = clamp(.345 + (s - .44) * .62 + (L - s) * .4 - crotch, .19, .58);
    return [v, -.016, clamp((v - .30) * .14, -.004, .032)];
  });
}

// ---------------------------------------------------------------- Flowers: one pale mass and a middle. No shine, no lines between the petals.
const HEADS = { white: [195, 178, 62, 16, 16], whiteTurned: [442, 118, 74], blue: [680, 185, 64, 16, 16], blueTurned: [904, 131, 70, 17, 9, -30], yellow: [1151, 190, 64, 16, 16], yellowTurned: [1392, 133, 68, 16, 9, -30] };
function flowers(q, name, at) {
  const H = HEADS[name], { w, h, p } = q;
  if (H) {
    const [cx, cy, R, rx = 0, ry = 0, turn = 0] = H, t = turn * Math.PI / 180, petals = [0, 0, 0]; let many = 0;
    const middle = (x, y) => { if (!rx) return false; const u = x - cx, v = y - cy; return Math.hypot((u * Math.cos(t) + v * Math.sin(t)) / rx, (v * Math.cos(t) - u * Math.sin(t)) / ry) < 1; };
    const inside = i => { const x = i / 4 % w, y = Math.floor(i / 4 / w); for (const [u, v] of [[5, 0], [-5, 0], [0, 5], [0, -5], [4, 4], [-4, 4], [4, -4], [-4, -4]]) { const X = x + u, Y = y + v; if (X < 0 || Y < 0 || X >= w || Y >= h || p[(Y * w + X) * 4 + 3] < .5) return false; } return true; };
    const inner = new Uint8Array(w * h); for (let i = 0; i < w * h; i++) inner[i] = inside(i * 4) ? 1 : 0;
    each(q, at, (L, a, b, x, y) => { if (Math.hypot(x - cx, y - cy) < R && !middle(x, y) && L > .82 && a > -.05) { petals[0] += L; petals[1] += a; petals[2] += b; many++; } return [L, a, b]; });
    const one = petals.map(v => v / many);
    each(q, at, (L, a, b, x, y, i) => {
      if (Math.hypot(x - cx, y - cy) > R) return [L, a, b]; if (middle(x, y)) return [.68 + (L - .68) * .3, a * .8, b * .8];
      const green = a < -.03 && L < .8 || L < .7 && name === 'whiteTurned' && y > cy + 14; if (green || !inner[i / 4]) return [L, a, b];
      const shade = .035 * smooth(-R * .2, R, y - cy + (x - cx) * .5); return [one[0] - .015 - shade, one[1], one[2]];
    });
  }
  // The Art Director's lamp test: 15% of its colour out of the yellow one. The turned one goes along, or the two would no longer match.
  if (name.startsWith('yellow')) duller(q, .15);
}

// ---------------------------------------------------------------- Hazel: a crown is one dark shape and one broken light one; stems quiet.
function hazel(q, name, at) {
  const near = blurred(q, 2), { w, h } = q;
  each(q, at, (L, a, b, x, y, i) => {
    if (name.startsWith('stems')) return L < .28 ? [L, a, b] : [.30 + (L - .4) * .45, -.012, .012];
    if (L < .25) return [L, a, b]; const u = (x - at[0]) / w, v = (y - at[1]) / h, lit = smooth(.52, .68, near(i) + .30 * (.42 - v) + .16 * (.45 - u)), dark = .315 + (L - .5) * .13;
    return [dark + (.515 - dark) * lit, -.038 - .016 * lit, .010 + .052 * lit];
  });
}

// ---------------------------------------------------------------- The view. Little contrast inside a layer; haze, softness and the sweep of light come when the layers are put together.
const clouds = (q, name, at) => {
  each(q, at, L => { const v = L > .88 ? .88 + (L - .88) * .55 : L; return [v, -.004 - .012 * (1 - smooth(.8, .95, L)), .022 * smooth(.84, .97, L) - .02 * smooth(.92, .78, L)]; });
  for (let y = 0, i = 0; y < q.h; y++) for (let x = 0; x < q.w; x++, i += 4) { const m = smooth(.95, .45, y / q.h) ** 1.6; for (let k = 0; k < 4; k++) q.p[i + k] *= m; }
};
const calmer = (mean, left, a, b) => (q, name, at) => { let s = 0, m = 0; each(q, at, (L, A, B) => { s += L; m++; return [L, A, B]; }); s /= m; each(q, at, (L, A, B) => [mean + (L - s) * left, A * a, B * b]); };
const mill = (q, name, at) => each(q, at, L => [.50 + (L - .85) * .34, -.034, .004]);

const MOSS = [-.013, -.007], stony = (q, i) => smooth(...MOSS, lab(q.p[i], q.p[i + 1], q.p[i + 2])[1]); // Moss lies at -0.020 from green to red, stone at -0.001.
/** Closes the stones at all four sides. Fading one end into the other would melt two stones into one, so the join winds through the moss between them. much: how many pixels the ends lie over each other. */
export function joined(q, much, match) {
  const turned = q => { const t = new Picture(q.h, q.w); for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) for (let k = 0; k < 4; k++) t.p[(x * q.h + y) * 4 + k] = q.p[(y * q.w + x) * 4 + k]; return t; };
  /** Lays the right end over the left one. round: the join must end where it began. */
  const side = (q, round) => {
    const w = q.w - much, h = q.h, near = soft(copy(q), 5), cost = new Float32Array(much * h);
    for (let y = 0; y < h; y++) for (let x = 0; x < much; x++) {
      const a = (y * q.w + x) * 4, b = a + w * 4;
      const price = match ? match(q.p, near.p, a, b)
        : stony(near, a) + stony(near, b) + 3 * Math.abs(near.p[a + 1] - near.p[b + 1]);
      cost[y * much + x] = .02 + price + (x < 4 || x > much - 5 ? 9 : 0);
    }
    let best = [1e9]; for (let from = round ? 4 : -1; from < (round ? much - 4 : 0); from += 3) {
      let row = Float32Array.from({ length: much }, (_, x) => from < 0 || x === from ? cost[x] : 1e9); const way = new Int8Array(much * h);
      for (let y = 1; y < h; y++) { const next = new Float32Array(much); for (let x = 0; x < much; x++) { let m = 1e9; for (let d = -1; d <= 1; d++) if (row[x + d] < m) { m = row[x + d]; way[y * much + x] = d; } next[x] = m + cost[y * much + x]; } row = next; }
      let end = from; if (from < 0) for (let x = end = 0; x < much; x++) if (row[x] < row[end]) end = x; if (row[end] < best[0]) best = [row[end], end, way]; }
    const to = new Picture(w, h); let [, x, way] = best; for (let y = h - 1; y >= 0; y--) { for (let u = 0; u < w; u++) { const m = u < much ? smooth(x - 3, x + 3, u) : 1, a = (y * q.w + u) * 4, o = (y * w + u) * 4; for (let k = 0; k < 4; k++) to.p[o + k] = m === 1 ? q.p[a + k] : q.p[a + k] * m + q.p[a + w * 4 + k] * (1 - m); } x += way[y * much + x]; }
    return to;
  };
  return turned(side(turned(side(q, false)), true));
}
/** After closing: the stones are told from the moss by their hue. Each gets a flat cool face with its painted planes, and a dark crevice round it, heavier underneath. The moss lies dark between them. */
export function stone(q) {
  const pad = 16, W = q.w + 2 * pad, big = new Picture(W, q.h + 2 * pad); // It repeats, so it is worked on with its own other end round it.
  for (let y = 0; y < big.h; y++) for (let x = 0; x < W; x++) { const o = ((y - pad + q.h) % q.h * q.w + (x - pad + q.w) % q.w) * 4; for (let k = 0; k < 4; k++) big.p[(y * W + x) * 4 + k] = q.p[o + k]; }
  const near = soft(copy(big), 2), face = new Float32Array(W * big.h), at = (x, y) => face[clamp(y, 0, big.h - 1) * W + clamp(x, 0, W - 1)];
  for (let i = 0; i < face.length; i++) { face[i] = stony(near, i * 4); }
  const fine = blurred(big, 3); each(big, [0, 0], (L, a, b, x, y, i) => {
    const s = face[i / 4], m = fine(i); let ring = 0; for (const [u, v, k] of [[0, -4, 1], [2, -3, 1], [-2, -3, 1], [2, 0, .9], [-2, 0, .8], [0, 2, .7], [0, -7, .55]]) ring = Math.max(ring, k * at(x + u, y + v)); ring *= 1 - s;
    const grey = .45 + (m - .50) * 1.7 + (L - m) * 1.5, mossy = .315 + (m - .47) * 1.1 + (L - m) * 1.3, v = grey * s + (mossy + (.17 - mossy) * ring) * (1 - s);
    return [clamp(v, .15, .56), -.006 * s + a * .62 * (1 - s) * (1 - .8 * ring), -.004 * s + (b * .55 * (1 - ring) - .012 * ring) * (1 - s)];
  });
  for (let y = 0; y < q.h; y++) q.p.set(big.p.subarray(((y + pad) * W + pad) * 4, ((y + pad) * W + pad + q.w) * 4), y * q.w * 4);
}
/** After closing: quieter strokes. */
export function earth(q) { const wide = blurred(q, 9); each(q, [0, 0], (L, a, b, x, y, i) => { const s = wide(i); return [.43 + (s - .458) * .7 + (L - s) * .5, a * .85, b * .85]; }); }

export const RECOLOUR = { wood, flowers, hazel, buried: () => {}, clouds, far: calmer(.80, .45, .75, .8), middle: calmer(.655, .4, .75, .75), hedges: calmer(.49, .55, .8, .7), mill };
