// The Hill Ram: from the five paintings to parts that move (test-hill-ram.md, section 3). Plain Node: no browser, no Unity.
//   node docs/design-system/tools/hill-ram.mjs     writes painted/hill-ram.png and .json (the parts) and hill-ram-poses.json (how they lie), and says what it measured
// The pictures for people are made by hill-ram-show.mjs.
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { mkdirSync, writeFileSync } from 'node:fs';
import { sheet } from '../../sandbox/look/step-1/canvas.mjs';
import { Picture, alone, chain, clamp, copy, cut, fromOutline, hexLab, ink, lab, lay, move, sized, smooth, thin, tint, turned, unlab } from './painted.mjs';
import { POSES, ram } from './hill-ram-rig.mjs';
const here = dirname(fileURLToPath(import.meta.url)), docs = join(here, '..'), OUT = join(docs, 'painted');
export const PER = 160, MASTER = 312, K = PER / MASTER; // Pixels for a Block: in the finished parts, in the master.
const AIR = 6;

// ---------------------------------------------------------------- Where each part lies in the master: sheet, its box there, how much smaller, its upper left corner in the master, its joint in the master
const at = (sheet, box, scale, to, joint, more = {}) => ({ sheet, box, scale, to, joint, ...more });
export const PARTS = {
  body: at('a', [44, 73, 896, 650], 0.75, [134, 694], [450, 1000]),
  collar: at('a', [1051, 102, 1464, 637], 0.7, [503, 714], [650, 850]),
  'sod-1': at('a', [312, 758, 613, 916], 0.75, [405, 866], [520, 900]),
  'sod-2': at('a', [900, 749, 1192, 919], 0.75, [570, 868], [680, 905]),
  horn: at('b', [52, 27, 587, 643], 0.531, [577, 514], [735, 880]),
  head: at('b', [763, 95, 1416, 505], 0.55, [548, 789], [735, 880]),
  eye: at('b', [102, 781, 174, 852], 0.556, [779, 846], [799, 866]),
  acorn: at('b', [317, 800, 407, 942], 0.5, [678, 745], [706, 748]),
  fringe: at('b', [556, 675, 942, 958], 0.528, [686, 737], [760, 762]),
  tail: at('b', [1085, 641, 1412, 941], 0.388, [111, 707], [234, 816]),
  'front-upper': at('c', [428, 187, 631, 424], 0.46, [508, 1011], [555, 1035]),
  'back-upper': at('c', [893, 187, 1104, 424], 0.46, [156, 1011], [205, 1035]),
  'front-lower': at('c', [416, 590, 640, 832], 0.46, [503, 1090], [555, 1115]),
  'back-lower': at('c', [892, 592, 1116, 833], 0.46, [153, 1090], [205, 1115]),
  trunk: at('d', [96, 225, 500, 715], 0.78, [267, 377], [352, 715]),
  'leaves-1': at('d', [523, 122, 803, 384], 0.77, [142, 337], [342, 424]),
  'leaves-2': at('d', [923, 168, 1140, 305], 0.76, [370, 303], [450, 395]),
  'leaves-3': at('d', [1259, 164, 1454, 315], 0.73, [500, 410], [512, 486]),
  nest: at('d', [594, 470, 725, 562], 0.78, [428, 455], [478, 520]),
  bench: at('d', [945, 449, 1094, 575], 0.75, [410, 617], [463, 706]),
  daisy: at('d', [1312, 455, 1372, 565], 0.7, [516, 629], [537, 704]),
  'bird-sits': at('d', [600, 765, 700, 825], 0.7, [0, 0], [35, 40]),
  'bird-wings-up': at('d', [927, 745, 1016, 821], 0.7, [0, 0], [35, 38]),
  'bird-wings-down': at('d', [1268, 766, 1359, 838], 0.7, [0, 0], [32, 25])
};
const ACORN = [0.1, 0.015, 0.04]; // Chosen by eye, not from the master: warm ochre. Without the red (a) they turn olive and are lost in the grass; with 3 of it they come too near the orange of a Snare.
const NO_TINT = ['eye', 'bird-sits', 'bird-wings-up', 'bird-wings-down'], AS = { 'sod-1': 'body', 'sod-2': 'body' };
/** Where a part and the master show the same thing, in the master's pixels. Everywhere, if it is not here. */
const SAME = { body: (x, y) => y > 745 && (x < 500 && y < 1040 || x > 330 && x < 570 && y < 1000), collar: (x, y) => x < 760 && y > 850, head: (x, y) => x > 760 && y > 880, horn: (x, y) => y < 790, 'front-upper': (x, y) => y > 1055, 'back-upper': (x, y) => y > 1055, trunk: (x, y) => x > 300 && y > 480 };

/** Cuts all parts, takes outlines away where they would run across the ram, and matches the tint. Gives { name: { picture, joint } } in finished pixels, and what was measured. */
export function make(say = () => {}) {
  const sheets = Object.fromEntries(['a', 'b', 'c', 'd'].map(s => [s, null])), master = cut(join(docs, 'hill-ram-master.png')).smaller(0, 0, Math.round(1024 * K), Math.round(1536 * K), K), done = {}, tints = {}, report = [];
  const ready = (name, q, p) => { const k = p.scale * K, w = Math.ceil(q.w * k), h = Math.ceil(q.h * k), joint = [0, 1].map(i => (p.joint[i] - p.to[i]) * K + AIR * k); return { picture: q.smaller(0, 0, w, h, k), joint, to: p.to, k }; };
  for (const [name, p] of Object.entries(PARTS)) {
    sheets[p.sheet] ??= cut(join(docs, `hill-ram-sheet-${p.sheet}.png`)); const big = alone(sheets[p.sheet], p.box, AIR), X = x => p.to[0] + (x - AIR) * p.scale, Y = y => p.to[1] + (y - AIR) * p.scale, far = fromOutline(big);
    /** Without outline where `open` (of a place in the master) is 1, as painted where it is 0. */
    const bare = (open, from = 1.5, to = 6) => thin(copy(big), (x, y, i) => { const o = open(X(x), Y(y)); return o <= 0 ? 1 : 1 - o * (1 - smooth(from, to, far[i])); });
    const put = (as, q) => { done[as] = ready(as, q, p); };
    const all = () => 1;
    if (name === 'collar') { put('collar', thin(bare(all), (x, y) => smooth(500, 600, X(x) + 0.35 * (Y(y) - 850)) * smooth(716, 800, Y(y) + 0.25 * (X(x) - 600)))); put('collar-back', big); }
    else if (name.startsWith('sod')) { // In its place the earth under it would show as a brown stripe, so that goes too.
      put(name, thin(bare(all), (x, y, i) => { const a = big.p[i * 4 + 3] || 1, c = lab(big.p[i * 4] / a, big.p[i * 4 + 1] / a, big.p[i * 4 + 2] / a); return Y(y) > 915 ? smooth(0.0, -0.03, c[1]) : 1; })); put(name + '-loose', big); }
    else if (name === 'trunk') put(name, thin(bare((x, y) => smooth(668, 700, y) * Math.max(smooth(338, 366, x), smooth(728, 746, y) * smooth(296, 318, x)), 1, 5), (x, y) => 1 - 0.9 * smooth(712, 752, Y(y)) * smooth(300, 340, X(x))));
    else if (name === 'horn') put(name, bare((x, y) => smooth(735, 790, x) * smooth(745, 775, y)));
    else if (name === 'fringe') put(name, thin(bare((x, y) => smooth(800, 762, x + 0.4 * (y - 740))), (x, y) => smooth(694, 735, X(x))));
    else put(name, big);
  }
  // The other horn: the same, further back. Of it only the dark arc at the right may be seen, so whatever lies nearer to the middle of the ring than the near horn does is cut away. Both turn together.
  { const near = done.horn, q = new Picture(near.picture.w + 40, near.picture.h + 40), full = ready('horn', alone(sheets.b, PARTS.horn.box, AIR), PARTS.horn), spot = (x, y) => [x, y].map((v, i) => (v - PARTS.horn.to[i] + AIR * PARTS.horn.scale) * K), [cx, cy] = spot(...RING), reach = new Float32Array(720), c = [0, 0, 0, 0];
    lay(q, full.picture, move(FAR_HORN[0] * K, FAR_HORN[1] * K)); for (let a = 0; a < 720; a++) for (let r = 0; r < 160; r += 0.5) if (near.picture.at(cx + Math.cos(a * Math.PI / 360) * r, cy + Math.sin(a * Math.PI / 360) * r, c)[3] > 0.6) reach[a] = r;
    done['horn-far'] = { ...near, picture: thin(q, (x, y) => { const a = Math.atan2(y - cy, x - cx), r = Math.hypot(x - cx, y - cy); return smooth(-3, -1.5, r - reach[Math.round((a + 2 * Math.PI) * 360 / Math.PI) % 720]) * smooth(0.0, 0.25, Math.cos(a)); }) }; }
  // The tint of each part, against the same place in the master. Outlines do not count.
  for (const [name, q] of Object.entries(done)) {
    const root = name.replace(/-(back|loose|far)$/, m => m === '-back' || m === '-loose' || name === 'horn-far' ? '' : m); if (NO_TINT.includes(root)) { report.push({ name, root }); continue; }
    if (root === 'acorn') tints[root] = { f: ACORN, n: 0, spread: [0, 0] }; if (!tints[root] && !AS[root]) { const mine = [], its = [], { w, h, p } = q.picture; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = (y * w + x) * 4; if (p[i + 3] < 0.99) continue; const mx = q.to[0] * K - AIR * q.k + x, my = q.to[1] * K - AIR * q.k + y, u = Math.round(mx), v = Math.round(my), o = (v * master.w + u) * 4; if (u < 0 || v < 0 || u >= master.w || v >= master.h || master.p[o + 3] < 0.99 || SAME[root] && !SAME[root](mx / K, my / K)) continue; const a = lab(p[i], p[i + 1], p[i + 2]), b = lab(master.p[o], master.p[o + 1], master.p[o + 2]); if (a[0] < 0.33 || b[0] < 0.33) continue; mine.push(a); its.push(b); }
      const mean = l => [0, 1, 2].map(k => l.reduce((s, v) => s + v[k], 0) / l.length), spread = (l, m) => Math.sqrt(l.reduce((s, v) => s + (v[0] - m[0]) ** 2, 0) / l.length), a = mean(mine), b = mean(its); tints[root] = { f: b.map((v, k) => v - a[k]), n: mine.length, spread: [spread(mine, a), spread(its, b)] }; }
    const t = tints[AS[root] ?? root]; tint(q.picture, t.f); report.push({ name, root, t });
  }
  for (const [name, q] of Object.entries(done)) { if (!['eye', 'daisy', 'acorn'].includes(name)) brown(q.picture); ink(q.picture); }
  for (const r of report) Object.assign(r, colours(done[r.name].picture)); say(report); return { parts: done, report, master };
}
export const FAR_HORN = [52, 18], RING = [722, 628]; // In the master's pixels: how far the other horn lies from the near one, and the middle of the ring.
const DANGERS = { slam: hexLab('#f3443b'), sweep: hexLab('#e950b1'), toll: hexLab('#c390ff'), snare: hexLab('#fe7d1d') }, MAGENTA = hexLab('#ff00ff');
export function colours({ w, h, p }) { let least = 1e9, of = '', bad = 0, pink = 1e9; for (let i = 0; i < w * h * 4; i += 4) { const a = p[i + 3]; if (a < 0.5) continue; const l = lab(p[i] / a, p[i + 1] / a, p[i + 2] / a), d = q => 100 * Math.hypot(l[0] - q[0], l[1] - q[1], l[2] - q[2]); pink = Math.min(pink, d(MAGENTA)); let near = false; for (const [n, q] of Object.entries(DANGERS)) { const v = d(q); if (v < least) { least = v; of = n; } if (v < 8) near = true; } if (near) bad++; } return { least, of, bad, pink }; }

/** Thin twigs and root tips keep some magenta of the ground they were painted on. Red there becomes the brown beside it. */
export function brown(q) { for (let i = 0; i < q.w * q.h * 4; i += 4) { const a = q.p[i + 3]; if (!a) continue; const l = lab(q.p[i] / a, q.p[i + 1] / a, q.p[i + 2] / a), most = 0.006 + 0.75 * Math.max(0, l[2]); if (l[1] <= most) continue; const c = unlab([l[0], most, Math.max(l[2], -0.02)]); for (let k = 0; k < 3; k++) q.p[i + k] = clamp(c[k]) * a; } }
export const GLOWS = ['horn-glow', 'horn-hot', 'horn-far-hot'];
/** The glow of the horns while it warns and rushes. Not painted: the game does the same with a light and a colour. */
export function glow(parts, danger = '#f3443b') {
  const c = unlab(hexLab(danger)), n = parts.horn, m = 34, soft = new Picture(n.picture.w + 40 + 2 * m, n.picture.h + 40 + 2 * m); lay(soft, n.picture, move(m, m)); lay(soft, parts['horn-far'].picture, move(m, m)); const { w, h, p } = soft; let a = Float32Array.from({ length: w * h }, (_, i) => p[i * 4 + 3]);
  for (let pass = 0; pass < 3; pass++) for (const [dx, dy] of [[1, 0], [0, 1]]) { const b = new Float32Array(w * h), R = 9; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { let s = 0; for (let r = -R; r <= R; r++) { const X = x + r * dx, Y = y + r * dy; if (X >= 0 && Y >= 0 && X < w && Y < h) s += a[Y * w + X]; } b[y * w + x] = s / (2 * R + 1); } a = b; }
  for (let i = 0; i < w * h; i++) { const v = Math.min(0.85, a[i] * 1.5); for (let k = 0; k < 3; k++) p[i * 4 + k] = c[k] * v; p[i * 4 + 3] = v; }
  const hot = part => { const q = copy(part.picture); for (let i = 0; i < q.p.length; i += 4) { const v = q.p[i + 3]; if (!v) continue; const l = lab(q.p[i] / v, q.p[i + 1] / v, q.p[i + 2] / v)[0], t = smooth(0.25, 0.75, l), v2 = v * 0.5 * smooth(0.2, 0.4, l); for (let k = 0; k < 3; k++) q.p[i + k] = clamp(c[k] * (0.4 + 0.75 * t) + 0.05 * t * t) * v2; q.p[i + 3] = v2; } return q; };
  return { 'horn-glow': { picture: soft, joint: n.joint.map(v => v + m) }, 'horn-hot': { ...n, picture: hot(n) }, 'horn-far-hot': { ...parts['horn-far'], picture: hot(parts['horn-far']) } };
}

/** Lays a list of { name, x, y, turn, sx, light } on a page. x, y: the spot on the ground under its middle, per: pixels for a Block there. flip: it looks to the left. */
export function draw(page, parts, list, { x, y, per, flip = false, light = 1 }) {
  const base = chain(move(x, y), sized(flip ? -per : per, per)), scale = 1 / PER;
  for (const q of list) { const p = parts[q.name]; if (!p) throw new Error('No part ' + q.name); const dim = q.light ?? 1; lay(page, p.picture, chain(chain(chain(chain(base, move(q.x, q.y)), turned(q.turn)), sized(scale * (q.sx ?? 1), scale * (q.sy ?? 1))), move(-p.joint[0], -p.joint[1])), { dark: Array.isArray(light) ? light.map(v => v * dim) : light * dim, much: q.much ?? 1 }); }
}

/** How large the ram is in an attitude, in Blocks from the ground under its middle: left, top, right, bottom of what is solid. only: names of parts to look at. */
export function size(parts, list, only) { const per = 100, page = new Picture(600, 500); draw(page, parts, list.filter(q => !q.name.startsWith('bird') && (!only || only.includes(q.name))), { x: 300, y: 420, per }); let l = 1e9, t = 1e9, r = -1e9, b = -1e9; for (let y = 0; y < page.h; y++) for (let x = 0; x < page.w; x++) if (page.p[(y * page.w + x) * 4 + 3] > 0.5) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } return [l - 300, t - 420, r - 300, b - 420].map(v => v / per); }

if (process.argv[1] && pathToFileURL(process.argv[1]).href === import.meta.url) {
  const say = console.log, two = v => v.toFixed(1), { parts, report } = make(); mkdirSync(OUT, { recursive: true });
  // A little clear air round each part, and nothing more.
  const all = Object.entries(parts).map(([name, { picture: q, joint }]) => { let l = q.w, t = q.h, r = 0, b = 0; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > 0.004) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } l -= 2; t -= 2; const w = r + 2 - l, h = b + 2 - t, c = new Picture(w, h); lay(c, q, move(-l, -t)); return { name: 'ram-' + name, picture: c.bytes(), canvas: { wide: w, high: h }, hinge: [joint[0] - l, joint[1] - t].map(v => +v.toFixed(2)) }; });
  writeFileSync(join(OUT, 'hill-ram.json'), JSON.stringify(sheet(join(OUT, 'hill-ram'), 'hill-ram', PER, all, { wide: 1024 })) + '\n');
  // In the file the glow of the horns is only a number: it is not a picture.
  writeFileSync(join(OUT, 'hill-ram-poses.json'), JSON.stringify({ 'hill-ram': Object.fromEntries(Object.entries(POSES).map(([k, l]) => [k, l.filter(q => !GLOWS.includes(q.name)).map(q => ({ ...q, name: 'ram-' + q.name }))])) }, null, 1) + '\n');
  say('part | L, a, b added | spread of the part, of the master | nearest danger | pixels within 8 | nearest to magenta'); for (const r of report) say([r.name, r.t ? r.t.f.map(v => two(v * 100)).join(' / ') : '-', r.t ? r.t.spread.map(v => two(v * 100)).join(', ') : '-', two(r.least) + ' ' + r.of, r.bad, two(r.pink)].join(' | '));
  for (const k of Object.keys(POSES)) say(k, size(parts, POSES[k].filter(q => !GLOWS.includes(q.name))).map(v => v.toFixed(2)).join(' ')); say('body alone', size(parts, POSES.stands, ['body', 'collar', 'sod-1', 'sod-2', 'head', 'fringe', 'back-lower', 'front-lower']).map(v => v.toFixed(2)).join(' ')); say('horn', size(parts, POSES.stands, ['horn', 'horn-far']).map(v => v.toFixed(2)).join(' ')); say('oak', size(parts, POSES.stands, ['leaves-2']).map(v => v.toFixed(2)).join(' ')); say('hump', size(parts, POSES.stands, ['body']).map(v => v.toFixed(2)).join(' '));
}
