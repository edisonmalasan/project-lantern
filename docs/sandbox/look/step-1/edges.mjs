// The edges of the ground: for each kind a sheet of lines and a sheet of masks, 48 quarters and 4 slopes at the same places.
//   node docs/sandbox/look/step-1/edges.mjs              all of them
//   node docs/sandbox/look/step-1/edges.mjs stone silt   only these
// Everything is drawn as the upper left quarter and turned over for the other three. Each edge ends at the same height at both ends, so any look fits any other.
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { statSync, writeFileSync } from 'node:fs';
import { clamp, mix, blend, curve, hash, light } from '../brush.mjs';
import { C, EDGE as WHITE_EDGE, PALE, STONE, UMBER_DARK, UMBER_PALE, say } from '../cave.mjs';
import { Canvas, sheet } from './canvas.mjs';
import { pebble } from './ground.mjs';
import { CASES, GROUND as B, LOOKS, QUARTERS, SLOPES, edges, here } from './list.mjs';

const OVER = 2 / B, INK = C.abyss.map(v => v * 0.8), EDGE = WHITE_EDGE.map(v => v * 0.62), SPLINTER = light('#605a4b'), EARTH_PALE = light('#b08a63').map(v => v * 0.5), EARTH = light('#4d3524').map(v => v * 0.5), ROOT = light('#93705a').map(v => v * 0.5);
// top, side: how far the edge may wander inwards. rest: where it stands at its ends on a side. corner: how much of a corner is gone. fill: how much of an inner corner is filled. soft: round, not chipped.
// line: how thick the pale line on tops is. crack: how broad the dark rim is where it lies on softer ground.
const KIND = {
  stone: { top: 0.03, side: 0.075, rest: 0.02, corner: 0.11, fill: 0.07, line: 0.058, crack: 0.04 },
  silt: { top: 0.04, side: 0.09, rest: 0.035, corner: 0.27, fill: 0.16, soft: true, crack: 0.03 },
  rubble: { top: 0.05, side: 0.09, rest: 0.06, corner: 0.2, fill: 0.05, soft: true, crack: 0.03 },
  hard: { top: 0.012, side: 0.045, rest: 0.012, corner: 0.07, fill: 0, long: true, line: 0.05, crack: 0.045 },
  ore: { top: 0.03, side: 0.07, rest: 0.02, corner: 0.12, fill: 0.05, line: 0.058, crack: 0.085 },
  frame: { top: 0, side: 0, rest: 0, corner: 0.025, fill: 0, line: 0.05, crack: 0.04 },
  wall: { rest: 0.24, soft: true, crack: 0 }, // Nobody stands on it, so it need not be exact: see torn().
  timber: { top: 0.022, side: 0.08, rest: 0.02, corner: 0.05, fill: 0, beam: true, line: 0.055, crack: 0.04 },
  soil: { top: 0.03, side: 0.085, rest: 0.02, corner: 0.12, fill: 0.1, soft: true, crack: 0.03 } // New ones go to the end: the place in this list is the seed of a kind's chances.
};
/** An edge from 0 to long: how far inwards it lies along the way. It rests at both ends. */
function wander(kind, long, rest, most, h) {
  const k = KIND[kind], all = [[0, rest]];
  if (k.beam) { // Beams lie on each other. Those at both ends reach out to where the edge rests, and one between them stands back. Square steps.
    const from = long * (0.2 + 0.22 * h(1)), to = long * (0.62 + 0.2 * h(2)), d = rest + most * (0.35 + 0.65 * h(3)); all.push([from, rest + 0.01 * h(4)], [from + 0.01, d], [to - 0.01, d + 0.014 * (h(5) - 0.5)], [to, rest + 0.01 * h(6)]);
  } else if (k.long) { // One long facet, and one short step back.
    const a = long * (0.25 + 0.5 * h(1)), way = h(2) > 0.5, d = rest + most * h(3); all.push(...(way ? [[a, d], [a + 0.04, rest]] : [[a, rest], [a + 0.04, d]]));
  } else { const many = Math.max(2, Math.round(long * (k.soft ? 6 : 10))); for (let n = 1; n < many; n++) all.push([long * (n + 0.6 * (h(n) - 0.5)) / many, rest + most * (k.soft ? h(n + 20) : h(n + 20) ** 1.6)]); }
  all.push([long, rest]); return k.soft ? curve(all, 5) : all;
}
/**
 * The torn edge of the back wall. It always lies on the wall's side of the grid, 0.06 to 0.33 deep, so a hole only gets larger, and every corner is round.
 * Only one look in three is torn, never a row of small dents: that would be teeth.
 */
function torn(what, h, look) {
  const r = KIND.wall.rest, // Look 1 is nearly straight, look 2 one broad swell, look 3 one long slanted tear.
    run = q => look === 1 ? curve([[0, r], [0.25, r + 0.03 * (q(1) - 0.4)], [0.5, r]], 8) : look === 2 ? curve([[0, r], [0.13, r + 0.05], [0.27 + 0.05 * q(1), r + 0.085], [0.42, r + 0.03], [0.5, r]], 6) : [...curve([[0, r], [0.12, r - 0.03], [0.24 + 0.08 * q(1), 0.09 + 0.05 * q(2)]], 6), ...curve([[0.3 + 0.08 * q(1), r + 0.05], [0.42, r + 0.02], [0.5, r]], 6)], arc = (x, y, far) => Array.from({ length: 9 }, (_, n) => { const a = n / 8 * Math.PI / 2; return [x + far * Math.cos(a), y + far * Math.sin(a)]; });
  if (what === 'level') return run(h); if (what === 'side') return run(h).map(([t, d]) => [d, 0.5 - t]);
  if (what === 'outer') return arc(0.5, 0.5, 0.5 - r).map(([x, y]) => [1 - x, y]).map(([x, y]) => [x, 1 - y]);
  if (what === 'inner') return arc(0, 0, r).reverse();
  const s = Math.SQRT1_2; return curve(Array.from({ length: 6 }, (_, n) => [n / 5 * Math.SQRT2, n % 5 ? 0.04 + 0.2 * h(n) : 0]), 6).map(([t, d]) => [t * s - d * s, t * s + d * s]);
}
/** The edge of one piece as a line, with the ground on its right hand, in the frame of the upper left quarter. */
function border(kind, what, h, look) {
  if (kind === 'wall') return torn(what, h, look);
  const k = KIND[kind];
  if (what === 'level') return wander(kind, 0.5, 0, k.top, h).map(([t, d]) => [t, d]);
  if (what === 'side') return wander(kind, 0.5, k.rest, k.side, h).map(([t, d]) => [d, 0.5 - t]);
  if (what === 'outer') {
    const c = k.corner * (0.8 + 0.4 * h(50)), e = k.corner * (0.8 + 0.4 * h(51)), up = wander(kind, 0.5, k.rest, k.side, h).map(([t, d]) => [d, 0.5 - t]).filter(([, y]) => y > e + 0.03), on = wander(kind, 0.5, 0, k.top, q => h(q + 60)).filter(([x]) => x > c + 0.03);
    const turn = k.soft ? Array.from({ length: 7 }, (_, n) => { const a = n / 6 * Math.PI / 2; return [k.rest + c * (1 - Math.cos(a)), e * (1 - Math.sin(a))]; }) : k.corner < 0.05 ? [[k.rest, c], [c, 0]] : [[k.rest, e], [k.rest + c * (0.3 + 0.2 * h(52)), e * (0.35 + 0.2 * h(53))], [c, 0]];
    return [...up, ...turn, ...on];
  }
  if (what === 'slope') { // From the upper left to the lower right; the ground lies below.
    const s = Math.SQRT1_2; return wander(kind, Math.SQRT2, 0, k.top * 0.8, h).map(([t, d]) => [t * s - d * s, t * s + d * s]);
  }
  return Array.from({ length: 6 }, (_, n) => { const t = n / 5, q = 1 - t; return [-k.fill * q * q, -k.fill * t * t]; }); // Inner corner.
}
const hold = (points, t) => { const s = t * (points.length - 1), i = Math.min(points.length - 2, Math.floor(s)); return [mix(points[i][0], points[i + 1][0], s - i), mix(points[i][1], points[i + 1][1], s - i)]; };
/** The same line with more points, about one for each 0.05 of a Block, so that it can be cut and thickened evenly. */
const dense = pts => pts.flatMap((p, i) => { if (i === pts.length - 1) return [p]; const q = pts[i + 1], n = Math.max(1, Math.round(Math.hypot(q[0] - p[0], q[1] - p[1]) / 0.03)); return Array.from({ length: n }, (_, k) => [mix(p[0], q[0], k / n), mix(p[1], q[1], k / n)]); });

function piece(kind, name) {
  const whole = name.startsWith('slope'), [q, what, look = 1] = whole ? [name.slice(6), 'slope'] : name.split('-'), k = KIND[kind], n = Object.keys(KIND).indexOf(kind) * 100 + (whole ? 60 + SLOPES.indexOf(name) : (QUARTERS.indexOf(q) * 4 + CASES.indexOf(what)) * 3 + +look), h = v => hash(kind === 'timber' ? n * 37.7 : n, v, 660); // Timber: or its left and right sides come out as mirror pictures.
  // A slope is drawn with its ground at the lower left, a quarter with its air at the upper left.
  const flipX = whole ? q[1] === 'r' : q[1] === 'r', flipY = whole ? q[0] === 't' : q[0] === 'b', size = whole ? 120 : 80, x0 = whole ? 0.25 : flipX ? -0.25 : 0.25, y0 = whole ? 0.25 : flipY ? -0.25 : 0.25;
  const to = ([x, y]) => [flipX ? 1 - x : x, flipY ? 1 - y : y], all = pts => pts.map(to), high = !flipY; // high: this edge looks up.
  const paper = new Canvas(size, size, B, { x: x0, y: y0 }), mask = new Canvas(size, size, B, { x: x0, y: y0 }), firm = new Canvas(size, size, B, { x: x0, y: y0 }), line = border(kind, what, h, +look), WHITE = [1, 1, 1];
  const [first, last] = [line[0], line[line.length - 1]], O = OVER, box = (l, t, r, b) => [[l, t], [r, t], [r, b], [l, b]];
  const body = { level: [[-O, first[1]], ...line, [0.5 + O, last[1]], [0.5 + O, 0.5 + O], [-O, 0.5 + O]], side: [[first[0], 0.5 + O], ...line, [last[0], -O], [0.5 + O, -O], [0.5 + O, 0.5 + O]], outer: [[first[0], 0.5 + O], ...line, [0.5 + O, last[1]], [0.5 + O, 0.5 + O]],
    inner: k.fill ? [[-k.fill, O], ...line, [O, -k.fill], [O, -O], [0.5 + O, -O], [0.5 + O, 0.5 + O], [-O, 0.5 + O], [-O, O]] : [[-O, 0], [0, 0], [0, -O], [0.5 + O, -O], [0.5 + O, 0.5 + O], [-O, 0.5 + O]], slope: [[-O, -O], ...line, [1 + O, 1 + O], [-O, 1 + O]] }[what];
  if (kind === 'wall' && what === 'inner') body.splice(0, body.length, [-O, KIND.wall.rest], ...line, [KIND.wall.rest, -O], [0.5 + O, -O], [0.5 + O, 0.5 + O], [-O, 0.5 + O]);
  mask.lay(mask.area(all(body)), WHITE); firm.lay(firm.area(all(body)), WHITE);
  // Where the ground goes on, lines end exactly where the quarter ends; towards air they may stick out.
  const inside = paper.area(all(what === 'level' ? box(0, -0.25, 0.5, 0.5) : what === 'side' ? box(-0.25, 0, 0.5, 0.5) : what === 'outer' ? box(-0.25, -0.25, 0.5, 0.5) : box(-0.25, -0.25, 1.25, 1.25))), on = paper.area(all(body));
  const fine = dense(line), lay = (stamp, c, a = 1) => paper.lay(stamp, c, a, inside), looksUp = (a, b) => { const dx = b[0] - a[0], dy = b[1] - a[1]; return dx > Math.abs(dy) * 0.45; };
  const level = fine.filter((p, i) => looksUp(fine[Math.max(0, i - 1)], fine[Math.min(fine.length - 1, i + 1)])), inwards = (p, d) => what === 'level' ? [p[0], p[1] + d] : what === 'side' ? [p[0] + d, p[1]] : what === 'slope' ? [p[0] - d * 0.7, p[1] + d * 0.7] : [p[0] + d * 0.7, p[1] + d * 0.7];
  // The dark rim towards softer ground. The ore's is its whole socket.
  if (k.crack) firm.cut(firm.line(all(fine), k.crack * 2));

  if (kind === 'ore' && what !== 'inner') paper.lay(paper.line(all(fine), t => 0.17 + 0.03 * Math.sin(t * 9 + n)), INK, 0.9, on);
  if (kind === 'stone' || kind === 'ore' || kind === 'hard') {
    // Short strokes from the edge inwards, slanting on stone, along the columns on hard stone.
    if (what !== 'inner' && kind !== 'ore') for (let i = 0; i < line.length; i++) { if (h(100 + i) < 0.62) continue; const p = hold(fine, h(120 + i)), long = 0.05 + 0.16 * h(140 + i) ** 2, a = inwards(p, 0.03), b = kind === 'hard' ? [a[0], a[1] + (what === 'side' ? 0 : long)] : inwards([p[0] + 0.03, p[1]], 0.03 + long); lay(paper.line(all([a, b]), t => 0.022 * (1 - t)), EDGE, 0.24); }
    // Sides and ceilings: a short faint glint now and then, never through a corner.
    if (what === 'side' && h(160) > 0.35 || what === 'level' && !high && h(160) > 0.6) { const a = 0.08 + 0.2 * h(161), b = a + 0.3 + 0.3 * h(162), part = fine.slice(Math.floor(a * fine.length), Math.ceil(b * fine.length)); if (part.length > 2) lay(paper.line(all(part), t => 0.034 * Math.sin(Math.PI * t) ** 0.6), EDGE, 0.4); }
  }
  if (k.line && high && what !== 'side') { // The pale line: unbroken on tops, and it runs out where the edge turns down.
    if (what === 'inner') { if (k.fill) lay(paper.line(all(fine.slice(0, 5)), t => k.line * (1 - t)), EDGE); }
    else if (what === 'outer') { const from = Math.max(0, fine.findIndex(p => p[1] < 0.075)), run = fine.slice(from); lay(paper.line(all(run), t => k.line * Math.min(1, 0.25 + t * 5)), EDGE); }
    else lay(paper.line(all(what === 'level' ? [[-0.1, 0], ...fine, [0.6, 0]] : fine), k.line), EDGE);
  }
  if (kind === 'timber' && what !== 'inner') {
    // Grain: thin dark lines that run in from the end of a beam, always level. Under a top they lie along it.
    for (let i = 0; i < 5; i++) { if (h(100 + i) < 0.4) continue; const p = hold(fine, 0.08 + 0.84 * h(120 + i)), long = 0.07 + 0.2 * h(140 + i) ** 1.5, y = p[1] + (what === 'side' ? 0 : 0.06 + 0.09 * h(130 + i)), x = p[0] + (what === 'side' ? 0.012 : 0); paper.lay(paper.line(all([[x, y], [x + long, y + 0.012 * (h(150 + i) - 0.5)]]), t => 0.02 * (1 - t) + 0.004), INK, 0.6, on); }
    // At one look in three a single splinter sticks out of a side. Never two: a row of points is the sign of a Slam.
    if (what === 'side' && look === (flipX ? '3' : '2')) { const p = hold(fine, 0.35 + 0.3 * h(160)), tip = p[0] - 0.055 - 0.035 * h(161), body = [[p[0] + 0.03, p[1] - 0.022], [tip, p[1] + 0.016 * (h(162) - 0.5)], [p[0] + 0.03, p[1] + 0.022]]; paper.lay(paper.line(all([...body, body[0]]), 0.02), INK, 0.85).lay(paper.area(all(body)), SPLINTER); }
  }
  if (kind === 'hard' && what === 'outer') lay(paper.line(all(fine.slice(0, 6)), 0.02), EDGE, 0.35);
  if (kind === 'silt') { // Only what one stands on has the pale line. Round a corner it ends at once.
    const level = what === 'outer' ? fine.slice(fine.findIndex(p => p[1] < 0.17)) : fine;
    if (high && what !== 'side' && what !== 'inner') for (let i = 0, at = 0.02 + 0.06 * h(1); at < 0.98 && i < 9; i++) { const long = (whole ? 0.06 : 0.14) + 0.16 * h(170 + i), part = level.slice(Math.floor(at * level.length), Math.ceil(Math.min(0.99, at + long) * level.length)); if (part.length > 1) lay(paper.line(all(part.map(p => inwards(p, 0.022))), t => 0.042 * Math.sin(Math.PI * clamp(t, 0.06, 0.94)) ** 0.4), UMBER_PALE, 0.9); at += long + 0.05 + 0.1 * h(180 + i); }
    else if (what !== 'inner') for (let i = 0; i < (whole ? 9 : 4); i++) { if (h(190 + i) < (what === 'side' ? 0.6 : 0.25)) continue; const p = inwards(hold(fine, 0.1 + 0.8 * h(200 + i)), -0.015 - 0.055 * h(210 + i)), r = 0.012 + 0.024 * h(220 + i) ** 2; paper.lay(paper.dot(...to(p), r + 0.008), INK, 0.6).lay(paper.dot(...to(p), r), blend(UMBER_DARK, UMBER_PALE, 0.2 + 0.7 * h(230 + i))); }
  }
  if (kind === 'soil') { // The painted earth has its own dark line outside and a pale one on what one stands on. Where turf lies, it covers both.
    if (what !== 'inner') lay(paper.line(all(what === 'level' ? [[-0.1, line[0][1]], ...fine, [0.6, last[1]]] : fine), t => 0.04), INK, 0.85);
    const level = what === 'outer' ? fine.slice(fine.findIndex(p => p[1] < 0.1)) : fine;
    if (high && what !== 'side' && what !== 'inner') for (let i = 0, at = 0.02 + 0.05 * h(1); at < 0.98 && i < 9; i++) { const long = (whole ? 0.1 : 0.2) + 0.2 * h(170 + i), part = level.slice(Math.floor(at * level.length), Math.ceil(Math.min(0.99, at + long) * level.length)); if (part.length > 1) lay(paper.line(all(part.map(p => inwards(p, 0.036))), t => 0.034 * Math.sin(Math.PI * clamp(t, 0.06, 0.94)) ** 0.4), EARTH_PALE, 0.85); at += long + 0.04 + 0.08 * h(180 + i); }
    // A few crumbs, and at one look in three a thin root that looks out of a side or a ceiling. Only one: a row of points is the sign of a Slam.
    if (what !== 'inner' && (what === 'side' || !high)) { for (let i = 0; i < 2; i++) { if (h(190 + i) < 0.5) continue; const p = inwards(hold(fine, 0.15 + 0.7 * h(200 + i)), -0.01 - 0.03 * h(210 + i)), r = 0.012 + 0.016 * h(220 + i); paper.lay(paper.dot(...to(p), r + 0.009), INK, 0.7).lay(paper.dot(...to(p), r), EARTH); }
      if (look === '2' && what !== 'outer') { const p = hold(fine, 0.4 + 0.2 * h(160)), out = 0.09 + 0.05 * h(161), a = inwards(p, 0.03), c = inwards(p, -out); c[what === 'side' ? 1 : 0] += (what === 'side' && flipY ? -1 : 1) * 0.05; const root = curve([a, inwards(p, -out * 0.4), c], 5); paper.lay(paper.line(all(root), t => 0.04 * (1 - 0.6 * t)), INK, 0.8).lay(paper.line(all(root), t => 0.02 * (1 - 0.7 * t) + 0.004), ROOT); } }
  }
  if (kind === 'rubble' && what !== 'inner') {
    // One or two large stones that belong to the body, and small ones between them. All reach the true top, so that nobody floats.
    const total = whole ? Math.SQRT2 : what === 'outer' ? 0.95 : 0.5, many = whole ? 8 : what === 'outer' ? 6 : 3 + Math.round(h(240) - 0.2), large = Math.floor(h(241) * 3), wide = Array.from({ length: many }, (_, i) => (i + large) % 3 === 0 ? 2.1 + 0.9 * h(250 + i) : 0.45 + 0.6 * h(250 + i) ** 1.5), sum = wide.reduce((a, b) => a + b); let at = 0;
    const stones = wide.map((w, i) => { const r = Math.min(0.185, w / sum * total / 2 * 1.06), t = (at + w / 2) / sum; at += w; const [x, y] = to(inwards(hold(fine, t), r * 0.88 - 0.035 + (what === 'level' ? 0.01 : 0.03) * h(260 + i))); return { x, y, r, n: Math.floor(h(270 + i) * 8) }; });
    for (const s of stones.sort((a, b) => a.r - b.r)) { pebble(paper, s); if (high && what !== 'side' && s.r > 0.05) paper.lay(paper.line(Array.from({ length: 7 }, (_, i) => { const a = -Math.PI * (0.22 + 0.56 * i / 6); return [s.x + Math.cos(a) * s.r * 0.8, s.y + Math.sin(a) * s.r * 0.78]; }), t => 0.036 * Math.sin(Math.PI * clamp(t, 0.08, 0.92))), UMBER_PALE, 0.85); mask.lay(mask.dot(s.x, s.y, s.r * 0.8), WHITE); }
  }
  if (kind === 'wall') { // A thin dark line, a little shadow, and now and then a crack that runs on. Never a pale lip: that would say "stand here".
    // The shadow stays in its own quarter, or it is laid twice where two meet, which looks like stitches.
    const own = whole ? on : { ...on, a: on.a.map((a, i) => { const u = i % on.w + on.x - inside.x, v = Math.floor(i / on.w) + on.y - inside.y, x = (i % on.w + on.x + 0.5 - paper.ox) / B, y = (Math.floor(i / on.w) + on.y + 0.5 - paper.oy) / B; return u < 0 || v < 0 || u >= inside.w || v >= inside.h || (flipX ? x < 0.5 : x > 0.5) || (flipY ? y < 0.5 : y > 0.5) ? 0 : a * inside.a[v * inside.w + u]; }) };
    for (const [wide, much] of [[0.3, 0.1], [0.2, 0.12], [0.1, 0.14]]) paper.lay(paper.line(all(fine), wide), INK, much, own); paper.lay(paper.line(all(fine), 0.03), INK, 0.6, own);
    if (look === '2' && (what === 'level' || what === 'side')) { const p = hold(fine, 0.35 + 0.2 * h(7)), q = [inwards(p, 0.07), inwards([p[0] + 0.03, p[1] + 0.02], 0.15), inwards(p, 0.24)]; paper.lay(paper.line(all([p, ...q]), t => 0.03 * (1 - t) + 0.004), INK, 0.55, own); }
  }
  // To pixels. Red and green: how much is ground. Blue: the same without the dark rim.
  const data = Buffer.alloc(size * size * 4); for (let i = 0; i < size * size; i++) { data[i * 4] = data[i * 4 + 1] = Math.round(255 * mask.a[i]); data[i * 4 + 2] = Math.round(255 * Math.min(mask.a[i], k.crack ? firm.a[i] : 1)); data[i * 4 + 3] = 255; }
  // 0,0 is the middle of its Block, the same for all pieces.
  const hinge = [(0.5 + x0) * B, (0.5 + y0) * B]; return { name, canvas: paper, mask: { width: size, height: size, data }, hinge };
}
export function draw(kind) {
  const names = [...QUARTERS.flatMap(q => CASES.flatMap(c => Array.from({ length: LOOKS }, (_, k) => `${q}-${c}-${k + 1}`))), ...SLOPES], all = names.map(n => piece(kind, n)), file = join(here, 'edge-' + kind);
  writeFileSync(file + '.json', JSON.stringify(sheet(file, 'edge-' + kind, B, all)) + '\n'); sheet(file + '-mask', '', B, all.map(p => ({ ...p, picture: p.mask })), { solid: true });
  say(`edge-${kind}: ${((statSync(file + '.png').size + statSync(file + '-mask.png').size) / 1024).toFixed(0)} KB`);
}
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) { const asked = process.argv.slice(2); for (const e of edges) { const kind = e.name.slice(5); if (!asked.length || asked.includes(kind)) draw(kind); } }
