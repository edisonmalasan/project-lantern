// Sheet 2 of the players' new heads (new-heads.md): every situation of the game. Plain Node: no browser, no Unity.
//   node docs/design-system/tools/heads-sheet-2.mjs                  all three pictures, one after another, and what it measured
//   node docs/design-system/tools/heads-sheet-2.mjs poses|states|twice|numbers     only one of them
// Game size is 77 pixels for a Block, the figure at 0.8. "twice" is twice as large.
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { rmSync } from 'node:fs';
import { Page, colour } from './raster.mjs';
import { readPng } from './sheet.mjs';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { write } from '../../sandbox/look/words.mjs';
import { BLOCK, DANGERS, FOUR, GROUND, SIZE, lab, land, mix, noise, real } from './heads-grounds.mjs';
const here = dirname(fileURLToPath(import.meta.url)), Mask = createRequire(import.meta.url)('../art/mask-art.js'), { C, group } = createRequire(import.meta.url)('../art/lantern-art.js');
const W = 1920, H = 1080, UNIT = 125, DAY = 0.075, DARK = 0.3, LIGHT = '#efe8d8', INKY = '#26353f', NAME = { wick: 'Wick', reed: 'Reed', tallow: 'Tallow', glim: 'Glim' }; // UNIT: one Block in the units of the drawing.

/** One picture. Fire, body and mask are drawn one after another, so that rock can hide the fire but never the face. */
function sheet(name) {
  const page = new Page(W, H).cover(() => colour(C.abyss)), words = [], trace = Object.fromEntries(FOUR.map(w => [w, new Float32Array(W * H)])), over = new Float32Array(W * H);
  const cut = who => { for (let i = 0; i < W * H; i++) if (over[i]) { trace[who][i] *= 1 - over[i]; over[i] = 0; } };
  const s = {
    page, say: (x, y, text, light, size = 14) => words.push([Math.round(x), Math.round(y), text, size, light ? LIGHT : INKY]),
    ground(kind, box, k = 1) { const [, , w, h] = box; if (kind === 'cave' && k > 1) { const small = real('cave', Math.ceil(w / k), Math.ceil(h / k)); page.cover((x, y) => small((x + 0.5) / k - 0.5, (y + 0.5) / k - 0.5), box); } else page.cover(kind === 'cave' || kind === 'city' ? real(kind, w, h) : land(kind, w, h, k), box); },
    /** roof: how many Blocks above the feet solid rock begins; the fire goes no further, and behind is where the rock is drawn before body and face. */
    figure(who, x, y, { k = 1, box, roof, ...o } = {}) {
      const at = { x, y, scale: SIZE * k }, all = { who, ...o, roof: roof && roof * UNIT }, top = roof ? y - roof * BLOCK * k : box[1], clear = [box[0], Math.max(box[1], Math.ceil(top)), box[2], box[1] + box[3] - Math.max(box[1], Math.ceil(top))];
      page.draw(Mask.player({ ...all, only: 'flame' }), { ...at, box: clear, trace: trace[who] }); page.draw(Mask.player({ ...all, only: 'body' }), { ...at, box, trace: over }); cut(who); page.draw(Mask.player({ ...all, only: 'mask' }), { ...at, box, trace: trace[who] });
    },
    ghost(who, x, y, { k = 1, box, ...o } = {}) { page.draw(Mask.ghost({ who, ...o }), { x, y, scale: SIZE * k, box, trace: trace[who] }); },
    rock(x0, y0, w, h, k = 1) { x0 = Math.round(x0); y0 = Math.round(y0); w = Math.round(w); h = Math.round(h); page.cover((x, y) => { const e = Math.min(x, y, w - 1 - x, h - 1 - y), c = mix([66, 60, 66], [38, 35, 42], noise((x0 + x) / 15 / k, (y0 + y) / 9 / k) * 0.8); return e < 2 * k ? colour(C.ink) : e < 3.5 * k ? [104, 96, 98] : c; }, [x0, y0, w, h]); },
    done() {
      const picture = page.picture(), out = join(here, `../pictures/heads-2-${name}.png`), plain = out.replace('.png', '-plain.png');
      for (const who of FOUR) { const least = Object.fromEntries(Object.keys(DANGERS).map(d => [d, [1e9, 0, 0]])); let any = 0; for (let i = 0; i < W * H; i++) { if (trace[who][i] < 0.6) continue; any++; const c = lab(...picture.data.subarray(i * 4, i * 4 + 3)); for (const d in DANGERS) { const f = 100 * Math.hypot(...c.map((v, k) => v - DANGERS[d][k])); if (f < least[d][0]) least[d] = [f, i % W, Math.floor(i / W)]; } } if (any) console.log(`${name.padEnd(7)}${who.padEnd(7)} nearest to a danger's colour: ` + Object.entries(least).map(([d, [f, x, y]]) => `${d} ${f.toFixed(1)} (${x}, ${y})`).join(', ')); }
      writePng(plain, picture, 1); write(plain, out, words); rmSync(plain); writePng(out, readPng(out), 7); console.log(`pictures/heads-2-${name}.png`);
    }
  }; return s;
}

const POSES = [['run', 'Run'], ['jump', 'Jump'], ['fall', 'Fall'], ['dash', 'Dash'], ['attack', 'Attack'], ['downhit', 'Down-hit'], ['swing', 'Swing'], ['heal', 'Heal'], ['hurt', 'Hurt'], ['bent', 'Gap of 1 Block']];
const draw = {
  /** The ten other poses of all four, at game size. */
  poses() {
    const s = sheet('poses'), wide = W / POSES.length, high = H / 4; FOUR.forEach((who, n) => {
      const kind = ['cave', 'green', 'sand', 'snow'][n], box = [0, n * high, W, high], floor = (n + 1) * high - GROUND * BLOCK, dark = kind === 'cave'; s.ground(kind, box);
      POSES.forEach(([pose, name], i) => { const x = wide * (i + 0.52); if (pose === 'bent') s.rock(wide * i + 4, box[1] + 24, wide - 8, floor - BLOCK - box[1] - 24); if (!n || i === 0) s.say(wide * i + 12, box[1] + 5, n ? NAME[who] : name, dark); s.figure(who, x + (pose === 'dash' || pose === 'bent' ? 12 : pose === 'hurt' ? 14 : 0), floor, { pose, box, glow: dark ? DARK : DAY, roof: pose === 'bent' ? 1 : undefined }); });
    }); s.done();
  },
  /** Health, low roofs, Ghosts, changed flames, what is worn: at game size. */
  states() {
    const s = sheet('states'), rows = [0, 214, 440, 650, 872, H], box = n => [0, rows[n], W, rows[n + 1] - rows[n]], floor = n => rows[n + 1] - GROUND * BLOCK;
    s.ground('green', box(0)); FOUR.forEach((who, i) => [[1, '5 flames'], [0.725, '3'], [0.45, '1']].forEach(([h, name], k) => { const x = W / 12 * (i * 3 + k + 0.55); s.figure(who, x, floor(0), { h, box: box(0), glow: DAY }); s.say(x - 60, rows[0] + 5, name, false); }));
    s.ground('cave', box(1)); [[2, '2 Blocks high'], [1.5, '1.5 Blocks high']].forEach(([roof, name], k) => { const x0 = k * W / 2; s.rock(x0 + 6, rows[1], W / 2 - 12, floor(1) - roof * BLOCK - rows[1]); s.say(x0 + 16, rows[1] + 5, name, true); FOUR.forEach((who, i) => s.figure(who, x0 + W / 8 * (i + 0.55), floor(1), { roof, box: box(1), glow: DARK })); });
    for (const [kind, x0] of [['cave', 0], ['snow', W / 2]]) s.ground(kind, [x0, rows[2], W / 2, rows[3] - rows[2]]); [0, 1].forEach(k => FOUR.forEach((who, i) => [0, 0.5].forEach((revive, j) => { const x = k * W / 2 + W / 16 * (i * 2 + j + 0.55), b = [k * W / 2, rows[2], W / 2, rows[3] - rows[2]]; s.ghost(who, x, rows[2] + 122 + (i % 2) * 10, { revive, box: b }); if (!i) s.say(x - 48, rows[2] + 5, ['Ghost', 'Half revived'][j], !k); })));
    s.ground('sand', box(3)); const third = W / 3; [['wick', 'glim'], ['glim', 'wick'], ['reed', 'tallow'], ['tallow', 'reed']].forEach(([who, flame], i) => { const x = third / 4 * (i + 0.55); s.figure(who, x, floor(3), { flame, box: box(3), glow: DAY }); s.say(x - 70, rows[3] + 5, `${NAME[who]}, flame of ${NAME[flame]}`, false, 11); });
    ['plate', 'hat'].forEach((worn, k) => FOUR.forEach((who, i) => { const x = third * (k + 1) + third / 4 * (i + 0.55); s.figure(who, x, floor(3), { worn, box: box(3), glow: DAY }); if (!i) s.say(x - 70, rows[3] + 5, ['One brow plate, three widths', 'One hat'][k], false); }));
    s.page.cover(() => colour('#dfe5e6'), box(4)); s.say(12, rows[4] + 5, 'Every mask with every flame', false); FOUR.forEach((who, i) => FOUR.forEach((flame, j) => s.page.draw(Mask.player({ who, flame, glow: 0 }), { x: W / 16 * (i * 4 + j + 0.5), y: H - 10, scale: SIZE, flat: C.ink, box: box(4) }))); s.done();
  },
  /** The hard ones, twice as large. */
  twice() {
    const s = sheet('twice'), rows = [0, 322, 560, 818, H], box = n => [0, rows[n], W, rows[n + 1] - rows[n]], floor = n => rows[n + 1] - GROUND * BLOCK * 2;
    s.ground('green', box(0), 2); s.say(12, 5, 'Attack', false); FOUR.forEach((who, i) => s.figure(who, W / 4 * (i + 0.5), floor(0), { k: 2, pose: 'attack', box: box(0), glow: DAY }));
    s.ground('cave', box(1), 2); s.rock(0, rows[1], W, floor(1) - BLOCK * 2 - rows[1], 2); s.say(12, rows[1] + 5, 'A gap 1 Block high', true); FOUR.forEach((who, i) => s.figure(who, W / 4 * (i + 0.55), floor(1), { k: 2, pose: 'bent', roof: 1, box: box(1), glow: DARK }));
    s.ground('cave', box(2), 2); FOUR.forEach((who, i) => [0, 0.5].forEach((revive, j) => { const x = W / 8 * (i * 2 + j + 0.55); s.ghost(who, x, rows[2] + 156, { k: 2, revive, box: box(2) }); if (!i) s.say(x - 118, rows[2] + 5, ['Ghost', 'Half revived'][j], true); }));
    s.page.cover(() => colour('#56636d'), box(3)); ['open', 'fierce', 'wide', 'soft', 'hurt'].forEach((eyes, j) => { s.say(W / 5 * j + 12, rows[3] + 5, ['At rest', 'Fierce', 'Wide', 'Soft', 'Hurt'][j], true); FOUR.forEach((who, i) => { s.page.draw(Mask.mask(who, eyes), { x: W / 5 * (j + [0.2, 0.62, 0.26, 0.76][i]), y: rows[3] + [100, 118, 226, 236][i], scale: SIZE * 2 }); s.page.draw(Mask.mask(who, eyes), { x: W / 5 * (j + [0.4, 0.8, 0.5, 0.94][i]), y: rows[3] + [100, 118, 226, 236][i], scale: SIZE }); }); }); s.done();
  },
  /** What can be measured without a sheet. */
  numbers() {
    const N = 460, X = 230, Y = 400, cover = (svg, k = 1) => { const t = new Float32Array(N * N); new Page(N, N).draw(svg, { x: X, y: Y, scale: SIZE * k, trace: t }); return t; }, top = t => { for (let i = 0; i < N * N; i++) if (t[i] > 0.5) return (Y - Math.floor(i / N) - 1.2) / BLOCK; return 0; }, f = (v, d = 2) => v.toFixed(d);
    // Eyes at game size: how many pixels are nearly white.
    for (const eyes of ['open', 'fierce', 'wide', 'soft', 'hurt']) console.log(`eyes ${eyes.padEnd(7)}` + FOUR.map(who => { const q = new Page(200, 200).draw(Mask.mask(who, eyes), { x: 100, y: 120, scale: SIZE }).picture().data, size = [[94, 102], [102, 110]].map(([a, b]) => { const rows = new Set(), cols = new Map(); for (let y = 104; y < 117; y++) for (let x = a; x < b; x++) { const i = (y * 200 + x) * 4; if (lab(...q.subarray(i, i + 3))[0] > 0.85) { rows.add(y); cols.set(y, (cols.get(y) ?? 0) + 1); } } return `${rows.size} x ${Math.max(0, ...cols.values())}`; }); return `${who} ${size.join(' and ')}`; }).join(', ') + '  (high x wide, left and right)');
    // Heights in Blocks above the feet, without sparks. Under a roof: what the rule gives.
    for (const who of FOUR) { const fire = o => top(cover(Mask.player({ who, glow: 0, only: 'flame', sparks: false, ...o }))), face = o => top(cover(Mask.player({ who, only: 'mask', ...o }))); console.log(`${who.padEnd(7)}mask ${f(face({}))}, fire at 5, 3, 1 flames ${[1, 0.725, 0.45].map(h => f(fire({ h }))).join(', ')}; under a roof of 2: ${f(fire({ roof: 2 * UNIT }))}, of 1.5: ${f(fire({ roof: 1.5 * UNIT }))}; bent: mask ${f(face({ pose: 'bent' }))}, fire ${f(fire({ pose: 'bent', roof: UNIT }))}; all poses, fire from the lifted feet's ground: ${POSES.map(([p]) => `${p} ${f(fire({ pose: p }))}`).join(', ')}`); }
    // Hands: forward and up from the middle of the body, in Blocks. The hit box is 0.8 wide and 0.8 high from the feet.
    for (const who of FOUR) console.log(`${who.padEnd(7)}tip of the back and front hand from the middle, forward / up: ` + ['idle', ...POSES.map(p => p[0])].map(p => { const q = Mask.handsOf(who, p); return `${p} ${q.hands.map(h => h.map(v => f(v / UNIT)).join('/')).join(' ')}${p === 'idle' ? '' : `, stretched ${f((Math.abs(q.shoulder[0]) + Mask.REACH + 5) / UNIT)}`}`; }).join('; '));
    // Is a hand seen? Each pose is drawn twice, the second time without that hand: how many pixels of game size change by 16 of 255 or more.
    for (const which of [0, 1]) for (const who of FOUR) console.log(`${who.padEnd(7)}pixels of the ${which ? 'front' : 'back'} hand that are seen: ` + ['idle', ...POSES.map(p => p[0])].map(pose => {
      const w = 230, h = 270, ground = who === 'wick' ? () => [24, 34, 40] : land({ reed: 'green', tallow: 'sand', glim: 'snow' }[who], w, h), shot = without => { const own = { ...Mask.HAND }; let calls = 0; if (without) for (const k in own) Mask.HAND[k] = t => calls++ === which ? '' : own[k](t); const svg = Mask.player({ who, pose, glow: who === 'wick' ? DARK : DAY, roof: pose === 'bent' ? UNIT : undefined }); Object.assign(Mask.HAND, own); return new Page(w, h).cover(ground).draw(svg, { x: 115, y: h - GROUND * BLOCK, scale: SIZE }).picture().data; };
      const a = shot(false), b = shot(true); let seen = 0; for (let i = 0; i < a.length; i += 4) if ([0, 1, 2].some(k => Math.abs(a[i + k] - b[i + k]) >= 16)) seen++; return `${pose} ${seen}`; }).join(', '));
    // Worn: how much of the mask a plate hides, and how much of the fire's outline a hat leaves.
    for (const who of FOUR) { const face = cover(Mask.player({ who, only: 'mask' }), 2), part = worn => { const place = Mask.player({ who, only: 'mask' }).match(/^<g transform="([^"]*)"/)[1], t = cover(group(worn === 'plate' ? Mask.browPlate(who) : Mask.hat(who), place), 2); return t; }, plate = part('plate'), hat = part('hat'), fire = cover(Mask.player({ who, only: 'flame', glow: 0, sparks: false }), 2), body = cover(Mask.player({ who, only: 'body' }), 2); let m = 0, hid = 0, edge = 0, seen = 0, seenPlate = 0, w = [N, 0], wh = [N, 0], hh = [N, 0];
      for (let y = 1; y < N - 1; y++) for (let x = 1; x < N - 1; x++) { const i = y * N + x; if (face[i] > 0.5) { m++; if (plate[i] > 0.5) hid++; w = [Math.min(w[0], x), Math.max(w[1], x)]; } if (hat[i] > 0.5) { wh = [Math.min(wh[0], x), Math.max(wh[1], x)]; hh = [Math.min(hh[0], y), Math.max(hh[1], y)]; } if (fire[i] > 0.5 && face[i] < 0.5 && body[i] < 0.5 && [1, -1, N, -N].some(d => fire[i + d] < 0.5)) { edge++; if (hat[i] < 0.5) seen++; if (plate[i] < 0.5) seenPlate++; } }
      console.log(`${who.padEnd(7)}the plate hides ${f(hid / m * 100, 0)}% of the mask; with the hat ${f(seen / edge * 100, 0)}% of the fire's outline is left, with the plate ${f(seenPlate / edge * 100, 0)}%; the hat with its feather is ${f((wh[1] - wh[0]) / (w[1] - w[0]))} masks wide and ${f((hh[1] - hh[0]) / BLOCK / 2)} Blocks high`); }
  }
};
const which = process.argv[2]; for (const name of which ? [which] : ['poses', 'states', 'twice', 'numbers']) draw[name]();
