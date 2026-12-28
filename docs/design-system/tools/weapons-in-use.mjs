// The new weapons while they are used: their sheet, its list and the three pictures that show them.
//   node docs/design-system/tools/weapons-in-use.mjs          make all
//   node docs/design-system/tools/weapons-in-use.mjs check    are they up to date; is what hits as large as the rules say; are outlines and danger colours far enough apart
import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import { readFileSync, writeFileSync } from 'node:fs';
import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { Picture, chain, lay, move, sized } from './painted.mjs';
import { minDanger66, nearestDanger } from './painted-light.mjs';
import { readPng, writePng } from './sheet.mjs';
import { background } from './trap-views.mjs';
import { save } from './side-ground-view.mjs';
import { light } from './night-twin-view.mjs';
import { sheetCuts } from './peg-view.mjs';
import { drawn, real } from './drawn.mjs';
import { mouths, pieces } from './weapon-use-parts.mjs';

const load = createRequire(import.meta.url), Mask = load('../art/mask-art.js'), Bell = load('../art/bell-art.js');
const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const file = path('art/first-world/weapons-in-use'), width = 1648, B = 77, BODY = { wick: 1, reed: 1, tallow: 1, glim: 1 };
const action = process.argv[2] ?? 'make', only = process.argv[3]; assert(['make', 'check'].includes(action), 'Use no word, or check');
const TOKENS = JSON.stringify(JSON.parse(readFileSync(path('tokens.json')))), colourOf = who => TOKENS.match(new RegExp(`"name":"${who}","value":\\{"game":"(#[0-9a-f]{6})"`, 'i'))[1];
// How far before the fist a head of the pond has its hinge: so all of them end at their weapon's reach, 2.2 Blocks from the player's middle, and the plank at 3.
const HEAD = .6, WHEEL = 1.15;
const PLAYERS = Object.fromEntries(Object.keys(BODY).map(who => [who, real(colourOf(who))]));
// ---------------------------------------------------------------- The sheet
function build() {
  // Tall ones first, in shelves: every place is on the grid of 4 that BC7 needs.
  const order = pieces.map((p, i) => ({ ...p, i })).sort((a, b) => b.h - a.h || b.w - a.w || a.i - b.i), shelves = []; let bottom = 4;
  for (const p of order) {
    assert(p.w % 4 === 0 && p.h % 4 === 0, p.name + ' is off the grid');
    let s = shelves.find(s => s.h >= p.h && s.x + p.w + 4 <= width); if (!s) { shelves.push(s = { x: 4, y: bottom, h: p.h }); bottom += p.h + 4; }
    Object.assign(p, { x: s.x, y: s.y }); s.x += p.w + 4;
  }
  const height = bottom, data = Buffer.alloc(width * height * 4), parts = [];
  for (const p of order.sort((a, b) => a.i - b.i)) {
    const q = p.draw(p.air).bytes(); assert(q.width === p.w && q.height === p.h, p.name);
    for (let v = 0; v < p.h; v++) q.data.copy(data, ((p.y + v) * width + p.x) * 4, v * p.w * 4, (v + 1) * p.w * 4);
    parts.push({ name: p.name, x: p.x, y: p.y, width: p.w, height: p.h, hingeX: p.hingeX, hingeY: p.hingeY, ownLight: !!p.ownLight, tint: !!p.tint, held: !!p.held });
  }
  return { png: { width, height, data }, list: { name: 'weapons-in-use', pixelsPerUnit: 160, width, height, parts, mouths, pond: { head: HEAD, wheel: WHEEL } } };
}
// A picture of its own process takes the sheet as it lies there: the first one has just made or compared it.
const made = only ? { list: JSON.parse(readFileSync(file + '.json')) } : build();
if (!only && action === 'make') { writePng(file + '.png', made.png); writeFileSync(file + '.json', JSON.stringify(made.list, null, 2) + '\n'); }
if (!only) { assert.deepEqual(JSON.parse(readFileSync(file + '.json')), JSON.parse(JSON.stringify(made.list)), 'Rebuild the list');
assert(readPng(file + '.png').data.equals(made.png.data), 'Rebuild the sheet'); }
const cuts = new Map([...sheetCuts('art/first-world/night-twins'), ...sheetCuts('art/first-world/lost-postman'), ...sheetCuts('../sandbox/look/step-1/hand'), ...sheetCuts('art/first-world/weapons-in-use')]);

const wrong = [], need = (ok, words) => ok || wrong.push(words);

// ---------------------------------------------------------------- What the rules ask
function check() {
  const levels = ['meadow', 'city'].map(land => [false, true].flatMap(dim => Array.from({ length: 66 }, (_, i) => light(land, dim, (i % 11) / 10, Math.floor(i / 11) / 5)))), lows = Array(6).fill(Infinity);
  // The two boots come out of the dark above, the ice and the shadow are laid piece beside piece.
  const joined = /^(other-boot-shadow|spit-ice|spit-splat)/, open = /^other-boot-(small|large)$/;
  for (const p of made.list.parts) {
    const { q } = cuts.get(p.name), at = (x, y) => q.p[(y * q.w + x) * 4 + 3];
    if (!joined.test(p.name)) for (let y = 0; y < q.h; y++) need(at(0, y) < .02 && at(q.w - 1, y) < .02 || open.test(p.name), p.name + ' is cut off at a side');
    if (!open.test(p.name) && p.name !== 'other-boot-shadow-notch') for (let x = 0; x < q.w; x++) need(at(x, 0) < .02, p.name + ' is cut off above');
    const found = p.tint ? Object.values(PLAYERS).map(c => nearestDanger(q, [c])).sort((a, b) => a.best - b.best).slice(0, 1) : p.ownLight ? [nearestDanger(q, [[1, 1, 1]])]
      : [nearestDanger(q, [[1, 1, 1]]), nearestDanger(q, [[1 / 3, 1 / 3, 1 / 3]]), nearestDanger(q, [[1.21, .97, .73]]), minDanger66(q), ...levels.map(l => nearestDanger(q, l))];
    found.forEach((r, i) => { lows[i] = Math.min(lows[i], r.best); need(r.best >= 8, `${p.name} within ${r.best.toFixed(2)} of ${r.of} in light ${i}`); });
  }
  console.log(`${made.list.parts.length} cuts on ${width} x ${made.list.height}. Nearest danger (raw, third, lamp, 66, Meadow 132, City 132): ${lows.map(v => v.toFixed(2)).join(' / ')}`);
  // Sizes: how far the paint goes from the hinge, in Blocks: left, right, up, down.
  const box = name => { const { q, hingeX, hingeY } = cuts.get(name); let l = 1e9, r = -1, t = 1e9, b = -1; for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) if (q.p[(y * q.w + x) * 4 + 3] > .5) { l = Math.min(l, x); r = Math.max(r, x + 1); t = Math.min(t, y); b = Math.max(b, y + 1); } return { l: (hingeX - l) / 160, r: (r - hingeX) / 160, u: (hingeY - t) / 160, d: (b - hingeY) / 160, w: (r - l) / 160, h: (b - t) / 160 }; };
  const near = (v, want, off, words) => { need(Math.abs(v - want) <= off, `${words}: ${v.toFixed(3)} and not ${want}`); return v.toFixed(2); }, atLeast = (v, want, words) => { need(v >= want, `${words}: only ${v.toFixed(3)} of ${want}`); return v.toFixed(2); }, say = [];
  say.push('kick reaches ' + near(box('other-boot-kick').r, 1.4, .025, 'The kick'));
  // The soles, right at the ground.
  for (const [name, n] of [['other-boot-small', 4], ['other-boot-large', 8]]) { const { q } = cuts.get(name), y = q.h - 10; let l = 0, r = q.w - 1; while (q.p[(y * q.w + l) * 4 + 3] < .5) l++; while (q.p[(y * q.w + r) * 4 + 3] < .5) r--; say.push(`${name} ` + near((r + 1 - l) / 160, 2 + 3 * (n - 1) / 7, .04, name)); need(box(name).d === 0 || Math.abs(box(name).d) < .02, name + ' is not on the ground'); }
  say.push('glob ' + atLeast(Math.min(box('spit-1').h, box('spit-2').h), .36, 'The glob'), 'cone ' + near(box('spit-ray').r, 5, .02, 'The cone'));
  say.push('sting ' + near(box('sting-tip').r, 1, .02, 'The sting')); say.push('drop ' + near(box('drop-edge').h, .35, .015, 'A drop'));
  { const { q, hingeX, hingeY } = cuts.get('drop-edge'), at = d => q.p[(Math.round(hingeY - d * 160) * q.w + hingeX) * 4 + 3], soft = [.2, .225, .245, .256].map(at); need(soft.every((v, i) => !i || v < soft[i - 1]) && soft[0] > .1 && soft[2] < .06 && soft[3] < .01, 'The glow of a drop does not end softly at 0.5 Blocks: ' + soft.map(v => v.toFixed(2))); say.push('its glow fades to nothing at 0.5'); }
  for (const p of made.list.parts.filter(p => p.name.startsWith('pond-') && p.name !== 'pond-round')) atLeast(box(p.name).h, 1.12, p.name + ', across its swing');
  say.push('plank ' + near(box('pond-plank').r, 1.75, .06, 'The plank'), 'pond ' + near(box('pond-pond').r, 1.1, .06, 'The pond'), 'wheel ' + near(box('pond-round').h, 1, .06, 'The wheel'), 'letter ' + atLeast(box('post-card-edge-1').w, .5, 'The letter'));
  for (const name of Object.keys(mouths)) if (name !== 'nose-come') { need(Math.abs(box(name).d) <= .02 || /run-[23]/.test(name), name + ' does not stand on the floor'); atLeast(box(name).w, .8, name); }
  for (const i of [1, 2]) need(box('nose-climb-' + i).w <= .98, 'It does not fit into a shaft: ' + box('nose-climb-' + i).w.toFixed(2));
  console.log('Blocks: ' + say.join(' · '));
}

/** Each thing alone as a shape, in its own size, with what it could be taken for. */
function outlines() {
  const groups = {
    'in the hand': ['hand-boot', 'hand-camel-spit-1', 'hand-long-sting', 'hand-ten-drops', 'hand-pond-stick', 'hand-returned-post', 'hand-baton', 'hand-doorknocker', 'hand-pocket-candle', 'hand-springbow-1'],
    'in the air': ['spit-1', 'drop-edge', 'drop-big-edge', 'post-card-edge-1', 'bolt', 'candle-flame-edge-1', 'nine-skips-stone-1', 'letter-fly'].filter(n => cuts.has(n)),
    'heads': ['pond-pond', 'pond-heavy', 'pond-plank', 'pond-springy', 'pond-round', 'pond-sticky', 'pond-shining'], 'over a Mob': ['sting-mark', 'spit-stuck', 'spit-eyes', 'address-mark', 'post-stamp']
  };
  for (const [group, names] of Object.entries(groups)) {
    const masks = names.map(name => { const p = cuts.get(name), q = new Picture(340, 260); lay(q, p.q, move(170 - Math.round(p.width / 2), 130 - Math.round(p.height / 2))); return Uint8Array.from({ length: q.w * q.h }, (_, i) => q.p[i * 4 + 3] >= .5); });
    const fresh = n => made.list.parts.some(p => p.name === n);
    const pairs = masks.flatMap((m, i) => masks.slice(0, i).map((n, j) => { let any = 0, not = 0; m.forEach((v, k) => { any += v | n[k]; not += v ^ n[k]; }); return [100 * not / any, names[j], names[i]]; })).filter(([, a, b]) => fresh(a) || fresh(b)).sort((a, b) => a[0] - b[0]);
    console.log(`Nearest outlines ${group}: ` + pairs.slice(0, 2).map(([d, a, b]) => `${a} and ${b} ${d.toFixed(1)}%`).join(' · '));
    for (const [d, a, b] of pairs) need(d >= (25), `Outlines too alike: ${a} and ${b}, ${d.toFixed(1)}%`);
  }
}

// ---------------------------------------------------------------- The pictures
/** What draws into one row. flat: shapes alone. All places are in Blocks, up from the floor. */
function stage(page, floor, dark, flat, glow) {
  const X = x => x * B, Y = y => floor - y * B, rad = d => d * Math.PI / 180;
  const put = (name, x, y = 0, { turn = 0, left = false, k = 1, kx = k, who, lit = 1 } = {}) => {
    const p = cuts.get(name); assert(p, name); const s = B / 160, c = Math.cos(rad(turn)), z = Math.sin(rad(turn)), day = p.ownLight ? 1 : dark(X(x));
    const m = [c * kx * s * (left ? -1 : 1), z * kx * s, -z * k * s * (left ? -1 : 1), c * k * s, X(x), Y(y)];
    lay(page, p.q, chain(m, move(-p.hingeX, -p.hingeY)), { dark: flat ? 1 : p.tint ? PLAYERS[who] : day, much: lit });
  };
  const both = (name, edge, x, y, who, o = {}) => { put(edge, x, y, { ...o, who }); put(name, x, y, o); };
  /** A player with one of these in hand instead of the blade. turn: of what is held, on the page. Gives the fist, in Blocks. */
  const who = (name, x, { up = 0, pose = 'idle', hold, turn, left = false, after = hold === 'hand-returned-post', kick, sting } = {}) => {
    const k = .8 * B / 100, b = Mask.POSE[pose], h = Mask.handAt(name, b, 1), fist = [x + h[0] * k / B * (left ? -1 : 1), up - h[1] * k / B];
    if (kick !== undefined) put('other-boot-kick', x, up + .8, { turn: kick, left });
    if (sting) whip(fist, x, up + .95, sting.angle, sting.swept, sting.far, left);
    if (hold && after) put(hold, ...fist, { turn: turn ?? 90 - b.weapon, left });
    lay(page, drawn(Mask.spirit({ who: name, pose, scale: k, x: 130, y: 212, glow: flat ? 0 : glow, time: .3, weapon: null, flip: left }), 260, 260), move(Math.round(X(x)) - 130, Math.round(Y(up)) - 212));
    if (hold && !after) put(hold, ...fist, { turn: turn ?? 90 - b.weapon, left });
    return fist;
  };
  const cast = (from, to) => lay(page, drawn(Bell.thread(X(from[0]), Y(from[1]), X(to[0]), Y(to[1]), { time: .3 }), page.w, page.h), move(0, 0));
  const shadow = (x, n, name) => { const w = 2 + 3 * (n - 1) / 7, s = B / 160, mid = w - 2 * 60 / 160; put('other-boot-shadow-middle', x - w / 2 + 60 / 160, -.02, { who: name, kx: mid * 10 }); put('other-boot-shadow-end', x - w / 2, -.02, { who: name }); put('other-boot-shadow-end', x + w / 2, -.02, { who: name, left: true }); for (let i = 0; i < n; i++) put('other-boot-shadow-notch', x + (i - (n - 1) / 2) * .42, -.02, { who: name }); void s; return w; };
  const sole = (x, n, y) => { const w = 2 + 3 * (n - 1) / 7, big = n > 4; put(big ? 'other-boot-large' : 'other-boot-small', x, y, { k: w / (big ? 5 : 2 + 9 / 7) }); };
  const ice = (l, r) => { const n = Math.round((r - l - 1) / .5); for (let i = 0; i < n; i++) put('spit-ice-middle-' + (1 + i % 2), l + .47 + i * .5, -.03); put('spit-ice-end', l, -.03); put('spit-ice-end', r, -.03, { left: true }); };
  /** The whip at one moment. Its tip is on the ray, its belly hangs behind, where the ray has just been. far: where a wall stops it. */
  const whip = (fist, x, y, angle, swept, far = 6, left = false) => {
    const lag = 24 * Math.min(1, swept / 40), at = d => { const a = rad(angle + lag * Math.sin(Math.PI * Math.min(1, d / far))); return [x + Math.cos(a) * d * (left ? -1 : 1), y + Math.sin(a) * d]; };
    // Ease the first links from the fist onto the sweep. Keep the last Block on the original ray.
    const spots = [fist], stop = far >= 6 ? far - 1 : far, distance = (a,b) => Math.hypot(a[0]-b[0],a[1]-b[1]);
    const curve = d => {
      const p = at(d), blend = Math.min(1, d / Math.min(2, stop));
      return [p[0] + (fist[0]-x)*(1-blend), p[1] + (fist[1]-y)*(1-blend)];
    };
    for (let d = 0; d < stop; d += .01) {
      const o = spots.at(-1), want = spots.length === 1 ? .64 : .5;
      if (distance(curve(d), o) < want) continue;
      let lo = d - .01, hi = d;
      for (let j = 0; j < 12; j++) {
        const mid = (lo + hi) / 2;
        if (distance(curve(mid), o) < want) lo = mid; else hi = mid;
      }
      spots.push(curve(hi));
    }
    const way = (a, b) => Math.atan2(-(b[1] - a[1]), (b[0] - a[0]) * (left ? -1 : 1)) * 180 / Math.PI;
    const end = at(far), last = at(stop);
    if (spots.length > 2 && distance(last, spots.at(-1)) < .22) spots.pop();
    spots.push(last);
    if (spots.length > 2) assert(Math.abs(distance(fist, spots[1]) - .64) < .00001, 'Haft separated from first joint');
    for (let i = 1; i < spots.length - 1; i++) put('sting-link', ...spots[i], { turn: way(spots[i], spots[i + 1]), left, kx: Math.hypot(spots[i + 1][0] - spots[i][0], spots[i + 1][1] - spots[i][1]) / .5, k: 1 });
    put('hand-long-sting', ...fist, { turn: way(fist, spots[1]), left, kx: Math.min(1,distance(fist, spots[1])/.64) });
    if (far >= 6) put('sting-tip', ...last, { turn: way(last, end), left, kx: distance(end,last) });
  };
  const pond = (head, x, y, turn = 0) => { const a = rad(-turn), go = d => [x + Math.cos(a) * d, y + Math.sin(a) * d]; put('hand-pond-stick', x, y, { turn }); put('pond-' + head, ...go(head === 'round' ? WHEEL : HEAD), { turn }); };
  const ring = (x, y, n, name, start = 0) => { for (let i = 0; i < n; i++) both('drop', 'drop-edge', x + .5 * Math.cos(rad(start + i * 72)), y + .5 * Math.sin(rad(start + i * 72)), name, { k: .5, turn: -(start + i * 72) - 90 }); };
  return { put, both, who, cast, shadow, sole, ice, whip, ring, pond, thread(name, x, up, to) { const k = .8 * B / 100, o = { who: name, pose: 'swing', scale: k, x: X(x), y: Y(up) }, h = Mask.handIn(o); lay(page, drawn(Bell.thread(...h, X(to[0]), Y(to[1]), { time: .3 }), page.w, page.h), move(0, 0)); who(name, x, { up, pose: 'swing' }); } };
}

const scenes = [
  { name: 'weapons-in-use-1', title: 'New weapons in use  /  Cold Nose and The Other Boot', wide: 43, floor: 410, lamps: [2, 8, 14, 20, 26, 32, 38], paint(s, say) {
    const n = (name, x, o) => s.put(name, x, 0, o);
    s.who('wick', .8, { hold: 'hand-baton' }); n('nose-stand', 2.2); say(2.2, 'Cold Nose');
    ['nose-run-1', 'nose-run-2', 'nose-run-3', 'nose-run-4'].forEach((v, i) => n(v, 3.9 + i * 1.5)); say(6.1, 'Runs');
    n('nose-lean', 10); say(10, 'Leans back'); n('nose-bite', 11.8); n('hat-walk', 12.9); say(12.3, 'Bites');
    n('nose-run-3', 14.8); { const [mx, my] = made.list.mouths['nose-run-3']; s.put('letter-ground', 14.8 + mx + .02, my - .1, { k: .6, turn: 12 }); } say(14.9, 'Brings something');
    n('nose-haul-1', 17.4, { left: true }); n('hat-walk', 16.45); say(17.1, 'Hauls a small Mob'); n('nose-hold', 19.2); n('hat-walk', 20.15); say(19.6, 'Holds it');
    s.put('nose-climb-1', 21.6, 1); s.put('nose-climb-2', 21.6, 2.6); say(21.6, 'Climbs');
    n('nose-sit', 23.1); say(23.1, 'Sits'); n('nose-hide', 24.3); say(24.4, 'Hides');
    s.thread('reed', 27, 0, [25.2, 3]); s.put('nose-come', 25.1, 2.9, { turn: -8 }); say(26.6, 'Comes on the thread');
    s.who('reed', 28.7, { hold: 'hand-boot' }); say(28.8, 'The Other Boot');
    s.shadow(31.5, 1, 'wick'); s.who('wick', 30.1, { pose: 'attack', kick: 0 }); say(30.8, 'A kick, its first shadow');
    s.shadow(35, 4, 'reed'); n('boot-cross', 34.8); s.sole(35, 4, 1.35); say(35, 'Four kicks');
    s.shadow(39.8, 8, 'wick'); s.sole(39.8, 8, 0); say(39.8, 'Eight: the most');
  } },
  { name: 'weapons-in-use-2', title: 'New weapons in use  /  Camel Spit and Long Sting', wide: 40, floor: 510, lamps: [2, 9, 16, 23, 30, 37], paint(s, say) {
    s.who('tallow', .8, { hold: 'hand-camel-spit-1', turn: 0 }); say(1.1, 'Camel Spit');
    s.who('wick', 3, { pose: 'attack', hold: 'hand-camel-spit-2', turn: 0 }); s.put('spit-1', 4.8, 1.3); s.put('spit-2', 5.7, 1.12, { turn: 12 }); s.put('spit-splat', 6.7, .9); say(4.8, 'Spits   /   hits a wall');
    s.put('hat-walk', 8, 0); s.put('spit-stuck', 8, .74); say(8, 'Slowed'); s.put('boot-cross', 9.5, 0); s.put('spit-eyes', 9.5, .5); say(9.6, 'In the eyes');
    s.who('glim', 11.6, { pose: 'attack', hold: 'hand-camel-spit-2', turn: -30 }); for (const i of [-3, -2, -1, 0, 1, 2, 3]) s.put('spit-ray', 11.6, .95, { turn: -30 + i * 8.57, kx: 1, k: i % 2 ? 1 : -1 }); say(13.4, 'Big Spark   /   five Blocks'); s.ice(16.9, 19.7); say(18.3, 'Its ice');
    s.who('reed', 21, { pose: 'attack', sting: { angle: 60, swept: 0 } }); say(21.5, 'Long Sting   /   start');
    s.who('reed', 24.5, { pose: 'attack', sting: { angle: 0, swept: 60 } });
    s.put('boot-cross', 30.1, 0); s.put('sting-crack', 30.5, .95); say(26.6, 'Middle of the sweep');
    s.put('hat-walk', 31.8, 0); s.put('sting-mark', 31.8, 1); say(31.8, 'Your mark'); s.put('hat-walk', 33.3, 0); s.put('sting-mark-friend', 33.3, 1); say(33.3, 'A friend\'s');
    s.who('tallow', 34.8, { pose: 'attack', sting: { angle: 8, swept: 52, far: 3.6 } }); s.put('sting-crack', 38.36, 1.45, { k: .6 }); say(36.6, 'Stopped by a wall');
  } },
  { name: 'weapons-in-use-3', title: 'New weapons in use  /  Ten Drops, Pond on a Stick, Returned Post', wide: 44, floor: 430, lamps: [2, 9, 16, 23, 30, 37, 43], paint(s, say) {
    s.who('glim', .7, { hold: 'hand-ten-drops', turn: -20 }); say(.9, 'Ten Drops'); s.who('tallow', 2.8, { pose: 'attack', hold: 'hand-ten-drops-bare', turn: -6 });
    for (let i = 0; i < 10; i++) { const a = 38 - i * 60 / 9, r = 5.2, q = a * Math.PI / 180; if (1 + Math.sin(q) * r > .3) s.both('drop', 'drop-edge', 2.8 + Math.cos(q) * r, 1 + Math.sin(q) * r, 'tallow', { turn: -a }); } say(5.6, 'One throw, 5 Blocks away');
    ['wick', 'reed', 'tallow', 'glim'].forEach((w, i) => s.both('drop-big', 'drop-big-edge', 10.2, .5 + i * .85, w)); say(10.1, 'Big Spark'); s.put('drop-splash', 11.6, 2); s.put('drop-dry', 11.6, .6); say(11.7, 'Hits   /   no Light');
    { const g = s.who('wick', 13.8, { pose: 'attack', hold: 'hand-ten-drops', turn: -10 }); s.ring(g[0], g[1], 5, 'wick', 20); say(14.1, 'More on a thread'); }
    ['pond', 'heavy', 'plank'].forEach((h, i) => { const x = [16.6, 19.6, 22.6][i], f = s.who(['reed', 'wick', 'glim'][i], x, { pose: 'attack' }); s.pond(h, ...f); say(x + 1, ['Pond', 'Heavy', 'Plank'][i]); });
    ['springy', 'round', 'sticky', 'shining'].forEach((h, i) => { const x = [26.6, 29.6, 32.6, 35.6][i], f = s.who(['tallow', 'reed', 'wick', 'glim'][i], x, { pose: 'attack' }); s.pond(h, ...f); say(x + 1, ['Springy', 'Round', 'Sticky', 'Shining'][i]); });
    { const f = s.who('reed', 29.6, { up: 2.9, pose: 'attack' }); s.put('hand-pond-stick-empty', ...f); s.put('pond-round', 32.6, 3.4); say(31.6, 'The wheel rolls, the stick is empty', 5.2); }
    s.who('tallow', 38.8, { hold: 'hand-returned-post', turn: 0 }); say(39, 'Returned Post'); [0, 1, 2].forEach(i => s.both('post-card-' + (i + 1), 'post-card-edge-' + (i + 1), 40.6 + i * .75, .9 + i * .3, ['tallow', 'glim', 'reed'][i])); s.put('boot-cross', 43.1, 0); s.put('post-stamp', 43.1, 1.3); say(41.8, 'Thrown flat   /   hits');
  } },
  // Four at once, on as much of the World as a screen shows. The danger comes from the postman and the cross boot.
  { name: 'weapons-in-use-busy', title: 'Four players at once', wide: 25, floor: 470, lamps: [4, 13, 21], rows: ['Bright', 'Dim, by lamplight', 'Grey at one-third light'], paint(s) {
    s.shadow(12.6, 5, 'tallow'); s.shadow(18.2, 3, 'glim');
    s.put('boot-kick', 11.6, 0); s.put('hat-walk', 13.6, 0); s.put('sting-mark', 13.6, .95); s.put('spit-stuck', 11.6, .72);
    s.who('tallow', 9.6, { pose: 'attack', kick: 0 });
    s.who('reed', 7.6, { pose: 'attack', sting: { angle: 14, swept: 46 } }); s.put('nose-bite', 14.9, 0, { left: true });
    s.who('wick', 3, { pose: 'attack', hold: 'hand-ten-drops-bare', turn: -8 }); for (let i = 0; i < 10; i++) { const a = 40 - i * 60 / 9, r = 4.2, q = a * Math.PI / 180; if (1 + Math.sin(q) * r > .3) s.both('drop', 'drop-edge', 3 + Math.cos(q) * r, 1 + Math.sin(q) * r, 'wick', { turn: -a }); }
    s.sole(18.2, 3, 2); s.put('hat-walk', 18.2, 0); { const f = s.who('glim', 22.4, { pose: 'attack', left: true }); s.put('hand-pond-stick', ...f, { left: true }); s.put('pond-sticky', f[0] - HEAD, f[1], { left: true }); }
    s.both('post-card-1', 'post-card-edge-1', 16.6, 3.6, 'glim', { left: true }); s.both('post-card-2', 'post-card-edge-2', 15.2, 3.1, 'glim', { left: true }); s.put('spit-1', 15.6, 1.7, { left: true });
    s.put('letter-fly', 12.2, 4.4); s.put('letter-fly', 10.4, 3.7); s.put('nose-hide', 1, 0);
  } }
];

function render(scene, dim, warm, flat, grey, land, labels, top) {
  const w = Math.round(scene.wide * B), h = scene.floor + 50, lamps = warm ? scene.lamps : [scene.wide + 40], page = flat ? new Picture(w, h) : background(w, h, scene.floor, dim, lamps);
  const dark = x => light(land, dim, warm ? .36 : 1, dim ? Math.max(0, 1 - Math.min(...lamps.map(l => Math.abs(x / B - l))) / 7) : 0);
  scene.paint(stage(page, scene.floor, dark, flat, dim ? .3 : .075), (x, words, y) => labels.push([Math.round(x * B), Math.round(top + (y ? scene.floor - y * B - 20 : scene.floor + 17)), words, 15, '#c7d5d8', true]), dim);
  if (grey) for (let j = 0; j < page.p.length; j += 4) page.p.fill((page.p[j] * .2126 + page.p[j + 1] * .7152 + page.p[j + 2] * .0722) / 3, j, j + 3);
  if (flat) { const c = real('#93a5ab'), ink = real('#0b111b'); for (let j = 0; j < page.p.length; j += 4) { const a = page.p[j + 3]; for (let k = 0; k < 3; k++) page.p[j + k] = c[k] * a + ink[k] * (1 - a); page.p[j + 3] = 1; } }
  return page;
}
function proof() {
  const all4 = [['Bright', false, false, false, false, 'meadow'], ['Dim', true, false, false, false, 'meadow'], ['Dim, by lamplight', true, true, false, false, 'city'], ['Grey at one-third light', false, false, false, true, 'city'], ['Outlines alone', false, false, true, false, 'city']], ink = [...real('#0b111b'), 1], head = 60;
  for (const scene of scenes.filter(v => v.name === only)) {
    const rows = all4.filter(v => !scene.rows || scene.rows.includes(v[0])), w = Math.round(scene.wide * B), h = scene.floor + 50, all = new Picture(w, head + rows.length * h), labels = [[20, 10, scene.title, 26, '#f3ead2'], [w - 177, 17, '77 px per Block', 16, '#c7d5d8']];
    for (let i = 0; i < all.p.length; i += 4) all.p.set(ink, i);
    rows.forEach(([title, dim, warm, flat, grey, land], n) => { const y = head + n * h; all.p.set(render(scene, dim, warm, flat, grey, land, labels, y).p, y * w * 4); labels.push([18, y + 9, title, 16, '#ffffff']); });
    if (action === 'make') save(all, scene.name, labels);
    const saved = readPng(path(`pictures/${scene.name}.png`)), expected = all.bytes(); assert.deepEqual([saved.width, saved.height], [w, all.h]);
    // The labels over the ground lie in the picture itself, so only the lowest Block and a half is compared.
    for (let n = 0; n < rows.length; n++) { const a = 4 * w * (head + n * h + scene.floor - 100), b = 4 * w * (head + n * h + scene.floor + 12); need(expected.data.subarray(a, b).equals(saved.data.subarray(a, b)), `Stale picture ${scene.name}, row ${n}`); }
  }
}

// Compare every opaque pixel of the empty-handed mask, including both eyes.
function faces() {
  for (const name of Object.keys(BODY)) for (const left of [true, false]) for (const pose of ['idle', 'attack']) {
    const draw = opts => {
      const page = new Picture(260, 260);
      stage(page, 212, () => [1,1,1], false, .3).who(name, 130 / B, { pose, left, ...opts });
      return page.p;
    };
    const bare = draw({}), mask = drawn(Mask.spirit({who:name, pose, scale:.8*B/100, x:130, y:212, flip:left, only:'mask'}), 260, 260);
    const pixels = [];
    for (let i=0; i<bare.length; i+=4) if (mask.p[i+3] === 1) pixels.push(i);
    assert(pixels.length > 100, 'Missing face on ' + name);
    const cases = pose === 'idle' ? [{hold:'hand-returned-post', turn:0}] :
      [0, -90, 90, 180, -45].map(kick=>({kick})).concat([{sting:{angle:60,swept:0}}, {sting:{angle:0,swept:60}}, {sting:{angle:8,swept:52,far:3.6}}]);
    for (const opts of cases) {
      const other = draw(opts);
      need(pixels.every(i=>bare[i]===other[i] && bare[i+1]===other[i+1] && bare[i+2]===other[i+2]), name+' mask covered by '+JSON.stringify(opts));
    }
  }
  console.log('Compared four masks facing both ways with the same pose empty-handed.');
}

if (only) proof();
else {
  // The pictures take the longest: two at a time, each in its own process.
  const left = scenes.map(v => v.name), run = async () => { while (left.length) { const name = left.shift(), code = await new Promise(done => spawn(process.execPath, [fileURLToPath(import.meta.url), action, name], { stdio: 'inherit' }).on('exit', done)); need(code === 0, 'Picture ' + name); } };
  const pictures = Promise.all([run(), run()]); check(); outlines(); faces(); await pictures;
}
assert(!wrong.length, '\n' + [...new Set(wrong)].join('\n'));
