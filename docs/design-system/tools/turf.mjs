// The turf that lies on Meadow soil, as finished pieces: half a Block each, over the edge sheet edge-soil. Plain Node: no Unity, no browser.
//   node docs/design-system/tools/turf.mjs            art/first-world/turf.png and .json
//   node docs/design-system/tools/turf.mjs check      nothing reaches too high, the band is closed at every join, no piece comes near the colour of a danger
//   node docs/design-system/tools/turf.mjs picture    pictures/soil-and-turf.png: put together from the sheets by the rules, on the painted earth
// How they go together: docs/design-system/turf.md. The greens are those of the passed Meadow (meadow-together.mjs, turf).
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { clamp, hash, light, mix } from '../../sandbox/look/brush.mjs';
import { Canvas, LIFT, sheet } from '../../sandbox/look/step-1/canvas.mjs';

const base = join(dirname(fileURLToPath(import.meta.url)), '..'), to = join(base, 'art/first-world'), say = console.log, PER = 80, HIGHEST = 0.3;
const c = h => light(h).map(v => v / LIFT), DARK = c('#112024'), HANG = ['#395328', '#38562e', '#29422a', '#4a652b'].map(c), TIP = ['#65872d', '#85a33f', '#58772e'].map(c), UP_DARK = c('#18261c'), UP = ['#a2bc50', '#759a34', '#619238'].map(c), LINE = c('#d5e78b');
const pick = (all, v) => all[Math.min(all.length - 1, Math.floor(v * all.length))];
/** A blade that stands on x, y (long > 0: up, < 0: it hangs) and leans over. */
function blade(p, x, y, w, long, lean, colour) { const m = [x + lean * 0.35, y - long * 0.6]; p.lay(p.area([[x - w, y], [m[0] - w * 0.8, m[1]], [x + lean, y - long], [m[0] + w * 0.8, m[1]], [x + w, y]]), colour); }
/**
 * from, to: which part of the ground's upper side this piece covers. at(x): how low the ground lies there. left, right: the ground ends there, and grass curls over it.
 * Coordinates are those of its Block, 0 to 1, y down, as on the edge sheets.
 */
function turf(p, seed, { from, end, at = () => 0, left = false, right = false }) {
  const long = end - from, h = (i, k) => hash(seed * 31 + i, k, 881), wave = x => 0.6 + 0.3 * Math.sin((x + seed * 1.7) * 7.3) + 0.12 * Math.sin((x + seed) * 19), inside = x => clamp(x, from + (left ? 0.02 : 0), end - (right ? 0.02 : 0));
  // A closed band first, so that no earth looks through where two pieces meet. It is as deep at each of its ends.
  const steps = 14, X = k => mix(from - (left ? 0 : 0.03), end + (right ? 0 : 0.03), k / steps), low = x => { const t = clamp((x - from) / long), calm = Math.min(1, Math.min(left ? 1 : t, right ? 1 : 1 - t) * 6); return mix(0.1, 0.07 + 0.075 * wave(x), calm); };
  const band = more => [...Array.from({ length: steps + 1 }, (_, k) => [X(k), at(clamp(X(k), 0, 1)) + (X(k) < 0 || X(k) > 1 ? 0 : 0) - 0.012]), ...Array.from({ length: steps + 1 }, (_, k) => [X(steps - k), at(clamp(X(steps - k), 0, 1)) + low(X(steps - k)) + more])]; p.lay(p.area(band(0.03)), DARK).lay(p.area(band(-0.01)), HANG[0]);
  // What hangs: dark, then green, then the lit upper part.
  const many = Math.round(long / 0.034), place = (i, k) => from + (i + 0.5 + 0.7 * (h(i, k) - 0.5)) * long / many;
  for (const [k, w, much, colours, y0] of [[0, 0.036, 1.18, [DARK], 0.03], [1, 0.026, 0.98, HANG, 0.02], [2, 0.019, 0.56, TIP, 0.01]]) for (let i = 0; i < many; i++) { const x = inside(place(i, k)), l = (0.075 + 0.27 * wave(x) ** 1.5 * (0.55 + 0.45 * h(i, k + 10))) * much, lean = 0.05 * (h(i, k + 20) - 0.5) + (left && x < from + 0.1 ? -0.03 : 0) + (right && x > end - 0.1 ? 0.03 : 0); blade(p, x, at(x) + y0, w * (0.7 + 0.5 * h(i, k + 30)), -l, lean, pick(colours, h(i, k + 40))); }
  // Over a corner one tuft curls and hangs down the side.
  for (const [is, x, s] of [[left, from, -1], [right, end, 1]]) if (is) for (const [d, l, out, w, col] of [[0.05, 0.26, 0.055, 0.04, DARK], [0.03, 0.2, 0.05, 0.036, DARK], [0.05, 0.22, 0.045, 0.026, HANG[1]], [0.03, 0.155, 0.045, 0.024, HANG[3]], [0.05, 0.13, 0.03, 0.017, TIP[1]], [0.025, 0.085, 0.036, 0.016, TIP[0]]]) p.lay(p.area([[x - s * (d + w), at(x) - 0.015], [x + s * out * 0.55, at(x) + 0.005], [x + s * out, at(x) + l * 0.5], [x + s * (out - 0.012), at(x) + l], [x + s * (out - w), at(x) + l * 0.55], [x - s * d, at(x) + 0.05]]), col);
  // The line one stands on, light and a little broken, and the grass above it.
  const run = Array.from({ length: 13 }, (_, k) => { const x = mix(from - (left ? -0.015 : 0.01), end + (right ? -0.015 : 0.01), k / 12); return [x, at(clamp(x, 0, 1)) + 0.012]; });
  const count = Math.round(long / 0.026), spot = (i, k) => inside(from + (i + h(i, k)) * long / count), tall = (x, v) => (0.075 + 0.15 * wave(x + 0.4) * v) * (left && x < from + 0.07 || right && x > end - 0.07 ? 0.7 : 1);
  for (let i = 0; i < count; i++) { const x = spot(i, 50), l = tall(x, h(i, 51)) + 0.022; blade(p, x, at(x) + 0.03, 0.021, Math.min(HIGHEST - 0.02, l), l * 0.7 * (h(i, 52) - 0.45), UP_DARK); }
  p.lay(p.line(run, 0.03), LINE, 0.55);
  for (let i = 0; i < count; i++) { const x = spot(i, 60), l = tall(x, h(i, 61)); blade(p, x, at(x) + 0.03, 0.014, Math.min(HIGHEST - 0.03, l), l * 0.75 * (h(i, 62) - 0.45), pick(UP, h(i, 63))); }
}
const flat = { w: 0.9, h: 0.9, x: 0.2, y: 0.4 }, half = (n, from) => ({ ...flat, x: 0.2 - from, hinge: [0.5, 0.5] }), whole = { w: 1.4, h: 1.9, x: 0.2, y: 0.4 };
const LIST = [
  ...[1, 2, 3, 4].map(n => [`turf-tl-level-${n}`, half(n, 0), p => turf(p, n, { from: 0, end: 0.5 })]), ...[1, 2, 3, 4].map(n => [`turf-tr-level-${n}`, half(n, 0.5), p => turf(p, n + 4, { from: 0.5, end: 1 })]),
  ...[1, 2, 3].map(n => [`turf-tl-outer-${n}`, half(n, 0), p => turf(p, n + 8, { from: 0.02, end: 0.5, left: true })]), ...[1, 2, 3].map(n => [`turf-tr-outer-${n}`, half(n, 0.5), p => turf(p, n + 11, { from: 0.5, end: 0.98, right: true })]),
  ['turf-slope-bl', whole, p => turf(p, 15, { from: 0, end: 1, at: x => x })], ['turf-slope-br', whole, p => turf(p, 16, { from: 0, end: 1, at: x => 1 - x })]
];
const canvas = ([, q, draw]) => { const p = new Canvas(Math.round(q.w * PER / 4) * 4, Math.round(q.h * PER / 4) * 4, PER, q); draw(p); return p; };
function make() { const l = sheet(join(to, 'turf'), 'turf', PER, LIST.map(v => ({ name: v[0], canvas: canvas(v), hinge: [(0.5 + v[1].x) * PER, (0.5 + v[1].y) * PER].map(Math.round) })), { wide: 512, gap: 4 }); writeFileSync(join(to, 'turf.json'), JSON.stringify(l) + '\n'); say(`turf.png ${l.width} x ${l.height}, ${l.parts.length} parts`); }
async function check() {
  const { Picture } = await import('./painted.mjs'), { colours } = await import('./hill-ram.mjs'), l = JSON.parse(readFileSync(join(to, 'turf.json'), 'utf8')), s = Picture.open(join(to, 'turf.png')); let bad = l.width % 4 || l.height % 4 ? 1 : 0;
  for (const q of l.parts) { const p = new Picture(q.width, q.height); let rim = 0, high = 0, open = 0; const slope = q.name.includes('slope'), [, side, kind] = q.name.split('-'), from = slope ? 0 : side === 'tl' ? 0 : 0.5, end = slope || side === 'tr' ? 1 : 0.5, X = u => Math.round(q.hingeX + (u - 0.5) * PER), top = u => q.hingeY - 0.5 * PER + (q.name.endsWith('bl') ? u : q.name.endsWith('br') ? 1 - u : 0) * PER;
    for (let y = 0; y < q.height; y++) { p.p.set(s.p.subarray(((q.y + y) * s.w + q.x) * 4, ((q.y + y) * s.w + q.x + q.width) * 4), y * q.width * 4); for (let x = 0; x < q.width; x++) { const a = p.p[(y * q.width + x) * 4 + 3]; if (a < 0.1) continue; if (!x || !y || x === q.width - 1 || y === q.height - 1) rim++; const u = clamp((x + 0.5 - q.hingeX) / PER + 0.5); high = Math.max(high, (top(u) - y) / PER); } }
    // Every column that is ground has turf from its surface to 0.06 below it.
    const a = kind === 'outer' && side === 'tl' ? 0.05 : from, b = kind === 'outer' && side === 'tr' ? 0.95 : end; for (let x = X(a); x < X(b); x++) for (let d = 1; d < 5; d++) if (p.p[(Math.round(top((x + 0.5 - q.hingeX) / PER + 0.5)) + d) * q.width * 4 + x * 4 + 3] < 0.95) open++;
    const n = colours(p), wrong = rim || high > HIGHEST + 0.01 && !slope || open || n.least < 8; if (wrong) bad++; say(wrong ? 'BAD' : 'ok ', q.name.padEnd(18), `${q.width} x ${q.height}`, `highest ${high.toFixed(2)}`, `nearest to a danger ${n.least.toFixed(1)} (${n.of})`, rim ? rim + ' at the rim' : '', open ? open + ' open' : ''); }
  if (bad) process.exitCode = 1; say(bad ? bad + ' wrong' : `all ok: closed at every join, never more than ${HIGHEST} above the line one walks on`);
}
/** Lays the turf on the soil (letter e) of a Scene of step 1, by the rules in turf.md. bare: where somebody dug. */
export function lay(s, text, slopes = [], bare = () => false) {
  const wide = text[0].length, solid = (x, y) => /[a-z#]/.test(text[y]?.[Math.max(0, Math.min(wide - 1, x))] ?? '#'), put = (name, x, y) => s.piece('../../../design-system/art/first-world/turf', name, x + 0.5, y + 0.5, { brown: true });
  text.forEach((r, y) => [...r].forEach((k, x) => {
    if (k !== 'e' || bare(x, y) || Array.from({ length: y }, (_, j) => text[j][x]).some(q => q !== '~')) return; const cut = slopes.find(q => q[0] === x && q[1] === y), look = (n, most) => 1 + Math.floor(most * hash(x * 2 + n, y, 672)); if (cut) { put('turf-slope-' + cut[2], x, y); return; }
    for (const [n, q, dx] of [[0, 'tl', -1], [1, 'tr', 1]]) { const beside = solid(x + dx, y); put(`turf-${q}-${beside ? 'level' : 'outer'}-${look(n, beside ? 4 : 3)}`, x, y); }
  }));
}
/** Puts a piece of ground together from the sheets, by the rules in turf.md. */
async function picture() {
  const { Scene, lamp } = await import('../../sandbox/look/step-1/scene.mjs'), { writePng, screen } = await import('../../sandbox/look/step-1/canvas.mjs'), { write } = await import('../../sandbox/look/words.mjs'), { Picture } = await import('./painted.mjs'), B = 80;
  const rows = ['~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~~~~~~~~~~~~', '~~~~~~~~~~~eeeee~~~~~~~~~', 'eee~~~~~e~eeeeeee~~e~~eee', 'eeee...eeeeeee...eee##eee', 'eeee.eeee..eee.eeee##eeee', 'eeeeeeeee.eeeeeeeeeeeeeee'], slopes = [[3, 3, 'bl'], [7, 3, 'br'], [10, 2, 'br'], [16, 2, 'bl']];
  // Slopes are ground too: the letter stands in the map.
  const map = rows.map(r => [...r]); for (const [x, y] of slopes) map[y][x] = 'e'; map[4][4] = map[4][5] = map[4][6] = map[5][4] = '~'; const text = map.map(r => r.join(''));
  const one = (day, lamps, view) => { const s = new Scene(text, { day, lamps, slopes, view }); lay(s, text, slopes, (x, y) => x >= 4 && x <= 6 && y > 3); return s; };
  const sky = (a, b) => { const [p, q] = [light(a), light(b)]; return (x, y, o) => { const t = clamp(y / 6); for (let k = 0; k < 3; k++) o[k] = mix(p[k], q[k], t); }; }, day = one('bright', [], sky('#8cc0d0', '#e6ecca')), dim = one('dim', [lamp(12.5, 1.5, 11)], sky('#1b3e5e', '#3d7490')), wide = day.wide, high = day.high * 2, all = new Float32Array(wide * high * 3); all.set(day.rgb, 0); all.set(dim.rgb, day.rgb.length);
  const raw = join(process.env.TEMP ?? '/tmp', 'soil.png'); writePng(raw, screen(all, wide, high), 1); const q = Picture.open(raw).smaller(0, 0, 1924, 1078, 77 / B), n = (await import('./hill-ram.mjs')).colours(q); say(`the whole picture, by day and by lamplight: nearest to a danger ${n.least.toFixed(1)} (${n.of})`); (await import('./sheet.mjs')).writePng(raw, q.bytes());
  const out = join(base, 'pictures/soil-and-turf.png'); write(raw, out, [[16, 14, 'Meadow soil by day: painted earth, cut by edge-soil, with turf over it. What was dug at the left stays bare.', 17, '#1b2a30'], [16, 553, 'In the Dim, with a lamp', 17, '#f3ead2'], [16, 1046, 'True size, 77 pixels for a Block. Put together from the sheets alone, by the rules of turf.md. Made outside Unity.', 15, '#f3ead2']]); say(out);
}
const main = process.argv[1] && fileURLToPath(import.meta.url).toLowerCase() === resolve(process.argv[1]).toLowerCase(), what = process.argv[2]; if (!main); else if (!what) make(); else if (what === 'check') await check(); else if (what === 'picture') await picture(); else say('nothing, check or picture');
