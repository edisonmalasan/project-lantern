// What the three ways share before anything is painted: the cave of cave.txt, the colours, and the sheets they paint on.
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { N, clamp, mix, light, blend, Sheet, lift, area } from './brush.mjs';
import { chambers } from './chambers.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../../..'), resources = join(root, 'game/Assets/Lantern/Resources');
export const say = text => console.log(`${process.uptime().toFixed(1).padStart(5)} s  ${text}`);

// ---------------------------------------------------------------- Colours
export const token = Object.fromEntries(JSON.parse(readFileSync(join(root, 'docs/design-system/tokens.json'), 'utf8')).color.tokens.map(t => [t.name, t.value.game]));
export const C = Object.fromEntries(Object.entries(token).filter(([, v]) => v[0] === '#').map(([k, v]) => [k, light(v)]));
export const bright = c => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];
/** Rock is nearly grey. Its blue comes from the dark round it, so that a warm lamp stays warm on it and does not turn green. */
export const grey = (c, t) => { const v = bright(c); return blend(c, [v * 1.12, v * 0.98, v * 0.95], t); };
export const UMBER = light('#5d5548'), UMBER_PALE = light('#8b8373'), UMBER_DARK = light('#2c2a27');
export const EDGE = grey(blend(C.edge, C.steel, 0.3), 0.6), PALE = grey(C.fog, 0.6);
export const STONE = [grey(blend(C.cloth, C.haze, 0.6), 0.45), grey(blend(C.haze, C.mid, 0.75), 0.5)];
/** White light with a hint of its owner's colour: never more than a third, or silt and stone lose their own colours. */
export const hint = (hex, part) => { const c = light(hex), v = bright(c); return c.map(k => mix(1, k / v, Math.min(part, 1 / 3))); };

// ---------------------------------------------------------------- The cave: what each letter is
/** Which picture is asked for: a, b, c, or final, which is the chosen one. OLD: one of the three before it. TEST: chambers, not the cave. */
export const WAY = process.argv.slice(2).find(a => /^(a|b|c|final|warnings-\w+)$/.test(a)) ?? 'final', OLD = /^[abc]$/.test(WAY), TEST = WAY.startsWith('warnings');
/** The three old pictures were painted before there was timber: for them it is still stone. */
export const COLS = 32, ROWS = 18, map = TEST ? chambers(WAY.slice(9)) : readFileSync(join(here, 'cave.txt'), 'utf8').trim().split(/\r?\n/).map(row => OLD ? row.replaceAll('h', '#') : row);
export const letter = (x, y) => map[clamp(y, 0, ROWS - 1)][clamp(x, 0, COLS - 1)];
export const around = [[1, 0], [-1, 0], [0, 1], [0, -1]];
/** stone, timber, silt, rubble, built, or nothing for air. */
export const kind = (x, y) => {
  const c = letter(x, y);
  if (c === 'x') return around.some(([i, j]) => letter(x + i, y + j) === 's') ? 'silt' : 'stone';
  return { '#': 'stone', q: 'stone', v: 'stone', h: 'timber', s: 'silt', d: 'rubble', B: 'built' }[c];
};
export const dug = (x, y) => 'tR'.includes(letter(x, y));
export const each = use => { for (let y = 0; y < ROWS; y++) for (let x = 0; x < COLS; x++) use(x, y, letter(x, y)); };
export const find = c => { let at = [-99, -99]; each((x, y, q) => { if (q === c) at = [x, y]; }); return at; };
/** For a Block cut on a slope: on which side its solid corner lies, as [left or right, up or down]. */
export const slope = (x, y) => letter(x, y) !== 'q' ? null : [[-1, -1], [1, -1], [-1, 1], [1, 1]].find(([i, j]) => [letter(x + i, y), letter(x, y + j)].every(c => c !== 'q' && '#hvxsd'.includes(c)));

// ---------------------------------------------------------------- The true edge
const PAST = 4;
/**
 * Follows the border of the cells that `is` names, with the body on the right hand, as closed rounds of steps one cell long.
 * A slope is one long step. size: how many Blocks a cell is wide.
 */
export function borders(is, { size = 1, cut = slope } = {}) {
  const steps = new Map(), key = (x, y) => x + ',' + y, cols = COLS / size, rows = ROWS / size, past = PAST / size;
  // The ground goes on outside the picture, far enough that its end is never seen.
  const inside = (x, y) => x >= -past && y >= -past && x < cols + past && y < rows + past;
  const covers = (x, y, i, j) => { if (!inside(x, y) || !is(x, y)) return false; const s = cut?.(x, y); return !s || i === s[0] && i !== 0 || j === s[1] && j !== 0; };
  for (let y = -past; y < rows + past; y++) for (let x = -past; x < cols + past; x++) {
    if (!is(x, y)) continue;
    const step = (ax, ay, dx, dy, nx, ny, air) => { const k = key(ax, ay); if (!steps.has(k)) steps.set(k, []); steps.get(k).push({ x: ax * size, y: ay * size, dx: dx * size, dy: dy * size, long: Math.hypot(dx, dy) * size, nx, ny, body: is(x, y), air: air.map(v => Math.floor(v * size)), next: key(ax + dx, ay + dy) }); };
    for (const [nx, ny] of around) if (covers(x, y, nx, ny) && !covers(x + nx, y + ny, -nx, -ny)) step(x + (nx > 0 || ny > 0), y + (nx < 0 || ny > 0), -ny, nx, nx, ny, [x + nx, y + ny]);
    const s = cut?.(x, y);
    if (s) step(x + 0.5 - s[1] / 2, y + 0.5 + s[0] / 2, s[1], -s[0], -s[0] * Math.SQRT1_2, -s[1] * Math.SQRT1_2, [x, y]);
  }
  const rounds = [];
  while (steps.size) {
    const round = [], start = steps.keys().next().value;
    let at = start, before = null;
    do {
      const choices = steps.get(at); let n = 0;
      if (before && choices.length > 1) n = choices.map((s, i) => [turned(before, s), i]).sort((a, b) => b[0] - a[0])[0][1];
      const s = choices.splice(n, 1)[0];
      if (!choices.length) steps.delete(at);
      round.push(s); before = s; at = s.next;
    } while (at !== start);
    rounds.push(round);
  }
  return rounds;
}
/** How far the border turns from one step to the next: 1 is the body's own square corner, -1 a corner of the air, 0.5 the start of a slope. */
export const turned = (a, b) => Math.atan2(a.dx * b.dy - a.dy * b.dx, a.dx * b.dx + a.dy * b.dy) / (Math.PI / 2);

// ---------------------------------------------------------------- What is painted on
export const paint = new Sheet(), shine = new Sheet(); // Paint is seen by the light that falls on it, shine by itself.
/** ground: how much of a pixel is solid. inStone, inBuilt: how much of that is stone or a built wall. deep: 0 at the edge, 1 where the ground is only ink. */
export const ground = new Float32Array(N), inStone = new Float32Array(N), inBuilt = new Float32Array(N), deep = new Float32Array(N);
/** cover: ornaments that stand out of the ground, such as the round stones of rubble. rim: the pale line. */
export const cover = new Float32Array(N), rim = new Float32Array(N);
/** The drawn edge, as short pieces: [from, to] with the step of the true edge it belongs to, and its style. */
export const pieces = [];
/** For each pixel the nearest piece and how far off it is, in Blocks. */
export const edge = { far: new Float32Array(N), who: null };
export const fill = (sheet, loops) => { area(loops); lift((i, a) => { sheet[i] = Math.max(sheet[i], a); }); };
export const wash = (c, a = 1, where) => lift((i, q) => { const w = where ? where[i] : 1; if (w > 0) paint.put(i, c, q * a * w); });
export const glows = (c, a = 1) => lift((i, q) => shine.add(i, c, q * a));
