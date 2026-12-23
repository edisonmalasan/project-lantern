// Paints warnings.png: the four dangers of the Bell on every kind of ground, with the game's own parts at true size (ticket #22).
//   node docs/sandbox/look/warnings.mjs            paints the four rows one after the other, never two at once, and joins them
// In each chamber the left half is under a street lamp and the right half gets no light at all.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { B, W, H, N, clamp, mix, smooth, light, hash, lift, pen, Sheet } from './brush.mjs';
import { readPng, writePng, fromLinear } from '../../design-system/tools/sheet.mjs';
import { DANGERS, FLOOR, KINDS, LEFT, WIDE, chamberAt } from './chambers.mjs';
import { write } from './words.mjs';

const here = dirname(fileURLToPath(import.meta.url)), TALL = 270; // Pixels for each row: 4.5 Blocks.
// Where the picture of each row begins, in Blocks from the top of its map. A Sweep is 3.3 high, so it needs more air.
const TOP = { slam: 1, sweep: 0.4, toll: 1, snare: 1 };
const asked = process.argv.slice(2).find(a => a.startsWith('warnings-'));

function whole() {
  const work = mkdtempSync(join(tmpdir(), 'warnings-')), data = Buffer.alloc(W * H * 4);
  try {
    DANGERS.forEach((danger, n) => { const file = join(work, danger + '.png'); execFileSync(process.execPath, [fileURLToPath(import.meta.url), 'warnings-' + danger, file], { stdio: 'inherit' }); Buffer.from(readPng(file).data).copy(data, n * TALL * W * 4); });
    const plain = join(work, 'plain.png'); writePng(plain, { width: W, height: H, data });
    write(plain, join(here, 'warnings.png'), DANGERS.flatMap((d, r) => KINDS.map(([k], c) => [(LEFT + c * WIDE) * B + 12, r * TALL + TALL - 28, `${d[0].toUpperCase() + d.slice(1)} on ${k}`])));
  } finally { rmSync(work, { recursive: true, force: true }); }
}

// Decided from the first picture: the field of a Sweep hid the ground, and that of the cage hid the friend.
const FIELD = 0.2, CAGE = 1 / 3, RIM = Number(process.env.RIM ?? 0.5);
async function row(danger, file) {
  const { C, deep, edge, ground, pieces, hint, cover, paint, rim, say, shine, token } = await import('./cave.mjs'), { lights } = await import('./lamps.mjs');
  // One lamp over the left half of each chamber. The edges of stone look for it, to know where they may glint.
  const colour = hint('#ffc45c', 0.33), lamps = KINDS.map((_, n) => ({ at: [LEFT + n * WIDE + 1.5, FLOOR - 1.9], reach: 8.6, much: 1.02, colour }));
  lights.length = 0; lights.push(...lamps);
  const way = await import('./way-final.mjs'), { paintBehind } = await import('./behind.mjs'), { layOn } = await import('./living.mjs');
  way.shape(); paintBehind(); way.body();

  // Light: the same as in the cave, but it ends in the middle of the chamber.
  const DARK = [0.012, 0.021, 0.026], PLAIN = [0.0175, 0.0185, 0.0185], INK = C.ink.map(v => v * 0.8), out = new Sheet(), curve = v => v < 0.6 ? v : 0.6 + 0.4 * (1 - Math.exp(-(v - 0.6) / 0.4));
  for (let i = 0; i < N; i++) {
    const x = (i % W + 0.5) / B, y = (Math.floor(i / W) + 0.5) / B, l = lamps[chamberAt(x)], u = x - l.at[0] + 1.5, body = Math.max(ground[i], cover[i]);
    const d = Math.hypot(x - l.at[0], y - l.at[1]) + (ground[i] >= 0.5 ? 5 * edge.far[i] : 0), much = d >= l.reach ? 0 : l.much * (1 - (d / l.reach) ** 2) ** 2 / (1 + (d / (l.reach * 0.42)) ** 2) * smooth(3.1, 2.9, u) * smooth(-0.6, 0, u);
    for (let k = 0; k < 3; k++) {
      const o = i * 3 + k, fall = much * l.colour[k] * mix(2, 3.4, body * (1 - rim[i])), v = paint.rgb[o] * (mix(DARK[k], PLAIN[k], way.silty[i]) * 11 + fall / (1 + 0.35 * rim[i] * fall));
      out.rgb[o] = curve(mix(v, INK[k], deep[i]) + shine.rgb[o]);
    }
  }
  const before = out.rgb.slice(), parts = 'Drawn/dangers';
  /** Lays the danger over the ground in every chamber. friend: whether anybody stands in the cage. */
  const threaten = (out, { field = FIELD, again = true, cage = CAGE, rimmed = RIM, friend = true } = {}) => { const { lay, figure, soft } = layOn(out); KINDS.forEach((_, n) => {
    const left = LEFT + n * WIDE, only = i => { const px = i % W; return px >= left * B && px < (left + WIDE) * B; };
    const put = (part, x, y, more = {}, clear = 1, tint) => lay(parts, part, { x: left + x, y, ...more }, clear, tint, only);
    // The numbers are those of BellLook.Attacks.cs, at the end of the warning, when it is strongest.
    if (danger === 'slam') {
      const at = 3; put('slam-column', at, FLOOR, { });
      // One tooth for each half Block of the real top: level, up a slope, and on the step.
      const run = (x0, y0, x1, y1) => { const long = Math.hypot(x1 - x0, y1 - y0), many = Math.round(long / 0.5), turn = Math.atan2(y1 - y0, x1 - x0) * 180 / Math.PI; for (let k = 0; k < many; k++) { const t = (k + 0.5) / many, x = mix(x0, x1, t); put('slam-tooth', x, mix(y0, y1, t), { sx: (x < at ? -1 : 1) * long / many / 0.5, turn }); } };
      run(0, FLOOR, 4, FLOOR); if (n === 0) { run(4, FLOOR, 5, FLOOR - 1); run(5, FLOOR - 1, 6, FLOOR - 1); } else run(4, FLOOR - 1, 6, FLOOR - 1);
    } else if (danger === 'sweep') {
      const low = FLOOR - 0.1, high = low - 3.2, middle = (low + high) / 2;
      put('flat', WIDE / 2, middle, { sx: WIDE / 0.16, sy: 3.2 / 0.16 }, field, light('#e950b1'));
      // The tops that you can stand on are drawn again over the field: unbroken where the ground is Firm, dotted where it is loose.
      if (again) for (const p of pieces) { const [[ax, ay], [bx, by]] = p; if (p.s.ny > -0.5 || ay > low || Math.max(ax, bx) <= left || Math.min(ax, bx) >= left + WIDE) continue; const firm = ['stone', 'timber', 'built'].includes(p.style); if (!firm && hash(ax * 113, ay * 127, 160) < 0.38) continue; const t = firm ? 1 : 0.62, drop = firm ? 0 : 0.02; pen([[ax, ay + drop], [mix(ax, bx, t), mix(ay, by, t) + drop]], firm ? 3.6 : 2.6); lift((i, a) => { if (only(i)) out.put(i, TOPS, a); }); }
      put('sweep-edge', WIDE / 2, high, { sx: WIDE / 0.4 }); put('sweep-edge', WIDE / 2, low, { sx: WIDE / 0.4, sy: -1 });
      for (const x of [0.95, 3.55]) put('sweep-hand', x, middle);
    } else if (danger === 'toll') {
      const radius = 4.2, cx = 3, cy = FLOOR - 3.4, solid = 315, start = 112.5, along = (radius + 0.25) * solid * Math.PI / 180 / 72;
      for (let k = 0; k < 72; k++) { const a = start + (k + 0.5) * solid / 72, r = a * Math.PI / 180; put(k % 6 === 3 ? 'ring-hour' : 'ring', cx + Math.cos(r) * radius, cy - Math.sin(r) * radius, { turn: -a, sy: along / 0.32 * 1.02 }); }
    } else {
      soft(left + 1.5, FLOOR - 0.88, 1.2, light(token.wick), 0.1); figure('wick', left + 1.5, FLOOR, 1);
      if (friend) reed(out, figure, left + 4.5, rimmed);
      put('snare-mark', 1.5, FLOOR - 0.58, { size: 1.45 });
      put('snare-cage', 4.5, FLOOR - 0.42, {}, a => a * mix(cage, 1, smooth(0.2, 0.4, a))); // Only the field is weaker, not the line round it.
      for (let k = 0; k < 3; k++) put('snare-band', 4.5, FLOOR - 0.42 - 0.3 * (1 - k), { turn: k % 2 ? -13 : 13 });
    }
  }); };
  const was = new Sheet(); was.rgb.set(before); threaten(was, { field: 0.3, again: false, cage: 1, rimmed: 0 });
  threaten(out);
  report(danger, before, out.rgb, ground);
  if (danger === 'sweep') ledge(was.rgb, out.rgb, pieces);
  if (danger === 'snare') { const empty = [new Sheet(), new Sheet()]; empty.forEach(s => s.rgb.set(before)); threaten(empty[0], { cage: 1, friend: false }); threaten(empty[1], { friend: false }); held(was.rgb, empty[0].rgb, out.rgb, empty[1].rgb); }

  const data = Buffer.alloc(W * TALL * 4), y0 = Math.round(TOP[danger] * B);
  for (let y = 0; y < TALL; y++) for (let x = 0; x < W; x++) {
    const i = (y + y0) * W + x, o = (y * W + x) * 4, u = x / B - LEFT, gap = u < 0 || u >= 5 * WIDE || Math.min(u % WIDE, WIDE - u % WIDE) * B < 4 || y < 4 || y >= TALL - 4;
    for (let k = 0; k < 3; k++) data[o + k] = gap ? [6, 9, 14][k] : clamp(Math.round(255 * fromLinear(clamp(out.rgb[i * 3 + k])) + hash(x, y, k) - 0.5), 0, 255); data[o + 3] = 255;
  }
  writePng(file, { width: W, height: TALL, data }); say(danger);
}

const TOPS = light('#dfe9ea'), PALE = light('#cfe6ea'), body = new Float32Array(N);
/** Reed in the cage, with a thin pale line round him, so that a dark coat can be seen on a dark wall. */
function reed(out, figure, x, much) {
  body.fill(0); figure('reed', x, FLOOR, 1, undefined, undefined, body); if (!much) return;
  const wide = 2.2, near = Math.ceil(wide);
  for (let y = 0; y < FLOOR * B + 4; y++) for (let px = Math.floor((x - 1) * B); px < (x + 1) * B; px++) { const i = y * W + px; if (body[i] > 0.6) continue; let most = 0; for (let b = -near; b <= near; b++) for (let a = -near; a <= near; a++) { const j = i + b * W + a; if (j < 0 || body[j] < 0.5) continue; most = Math.max(most, clamp(wide + 0.5 - Math.hypot(a, b))); } if (most > 0) out.put(i, PALE, most * much * (1 - body[i])); }
}
const lightness = (s, i) => 100 * Math.cbrt(0.2126 * s[i * 3] + 0.7152 * s[i * 3 + 1] + 0.0722 * s[i * 3 + 2]);
/** How clearly the top of the block shows inside a Sweep: its line against the field a little above it. */
function ledge(was, now, pieces) {
  KINDS.forEach(([name], n) => { const say = (s, from, to) => { let sum = 0, c = 0; for (let px = Math.round((LEFT + n * WIDE + from) * B); px < (LEFT + n * WIDE + to) * B; px += 3) { const x = px / B, p = pieces.find(([a, b], q) => pieces[q].s.ny < -0.5 && Math.min(a[0], b[0]) <= x && Math.max(a[0], b[0]) > x && a[1] > 1 && a[1] < FLOOR - 1); if (!p) continue; const [[ax, ay], [bx, by]] = p, py = Math.round(mix(ay, by, (x - ax) / (bx - ax)) * B); let top = 0; for (let k = -2; k <= 3; k++) top = Math.max(top, Math.abs(lightness(s, (py + k) * W + px) - lightness(s, (py - 9) * W + px))); sum += top; c++; } return (c ? sum / c : 0).toFixed(0).padStart(4); };
    console.log(`  ledge  ${name.padEnd(11)} lit: was${say(was, 2, 2.9)} now${say(now, 2, 2.9)}   dark: was${say(was, 3.1, 4)} now${say(now, 3.1, 4)}`); });
}
/** How clearly the friend in the cage shows: the cage with them against the same cage without them, lamp and coat apart. */
function held(was, wasEmpty, now, nowEmpty) {
  KINDS.forEach(([name], n) => { const say = (s, e, from, to) => { let sum = 0, c = 0; for (let y = Math.floor((FLOOR - from) * B); y < (FLOOR - to) * B; y++) for (let x = Math.floor((LEFT + n * WIDE + 3.6) * B); x < (LEFT + n * WIDE + 5.4) * B; x++) { const i = y * W + x, d = Math.abs(lightness(s, i) - lightness(e, i)); if (d > 0.5) { sum += d; c++; } } return (c ? sum / c : 0).toFixed(0).padStart(4); };
    console.log(`  friend ${name.padEnd(11)} lamp: was${say(was, wasEmpty, 1.5, 0.82)} now${say(now, nowEmpty, 1.5, 0.82)}   coat: was${say(was, wasEmpty, 0.78, 0)} now${say(now, nowEmpty, 0.78, 0)}`); });
}

/** How far a danger stands out in grey alone from what lies round it: the difference in lightness (0 to 100) of its strongest tenth, for each half, in the air and in the ground. */
function report(danger, before, after, ground) {
  const grey = (s, i) => 100 * Math.cbrt(0.2126 * s[i * 3] + 0.7152 * s[i * 3 + 1] + 0.0722 * s[i * 3 + 2]), all = {};
  for (let i = 0; i < N; i++) { const x = (i % W + 0.5) / B - LEFT, y = Math.floor(i / W) / B - TOP[danger]; if (x < 0 || x >= 30 || y < 0 || y >= 4.5) continue; const d = Math.abs(grey(after, i) - grey(before, i)); if (d < 1) continue; const n = Math.floor(x / WIDE), key = `${n} ${x % WIDE < 3 ? 'lit' : 'dark'} ${ground[i] > 0.5 ? 'ground' : 'air'}`; (all[key] ??= []).push(d); }
  const at = k => { const l = all[k]; if (!l || l.length < 60) return '  - '; l.sort((a, b) => b - a); return l[Math.floor(l.length / 10)].toFixed(0).padStart(4); };
  for (const [n, [name]] of KINDS.entries()) console.log(`  ${danger.padEnd(6)} ${name.padEnd(11)} lit: air ${at(`${n} lit air`)} ground ${at(`${n} lit ground`)}   dark: air ${at(`${n} dark air`)} ground ${at(`${n} dark ground`)}`);
}

if (asked) await row(asked.slice(9), process.argv.at(-1)); else whole();
