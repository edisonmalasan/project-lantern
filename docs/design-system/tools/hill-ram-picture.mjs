// node docs/design-system/tools/hill-ram-picture.mjs
// A contact sheet at 77 px/Block. Only the two comparisons at bottom right are enlarged.
import { createRequire } from 'node:module';
import { readFileSync, unlinkSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { write } from '../../sandbox/look/words.mjs';
import { Picture, copy, lay, move, chain, sized } from './painted.mjs';
import { drawn, mix, real } from './drawn.mjs';
import { part } from './meadow-together.mjs';
import { writePng } from './sheet.mjs';
import { readMob, daylight, lamp } from './hill-ram-view.mjs';
const id = process.argv.slice(2).find(a => a !== 'moving') ?? 'hill-ram';
const { at, show } = readMob(id);
import { moving } from './moving.mjs';

const path = name => fileURLToPath(new URL('../' + name, import.meta.url));
const W = 1800, H = id === 'hill-ram' ? 402 : 336, S = 77, floor = H - 83, page = new Picture(W, 3 * H), words = [];
const Mask = createRequire(import.meta.url)('../art/mask-art.js');
const wick = drawn(Mask.player({ who: 'wick', pose: 'idle', glow: .075 }),
  240, 240, { x: 120, y: 200, scale: S * .8 / 100 });
const soil = Picture.open(path('art/meadow-cuts/earth-cuts.png'));
const turf = Picture.open(path('art/first-world/turf.png'));
const caps = JSON.parse(readFileSync(path('art/first-world/turf.json'))).parts;

function meadow(w, night = false, extra = 0) {
  const height = H + extra, ground = floor + extra, row = new Picture(w, height);
  const top = real(night ? '#14243a' : '#89bdd7'), low = real(night ? '#41586b' : '#eee7bd');
  for (let y = 0; y < height; y++) {
    const c = [...mix(top, low, y / height), 1];
    for (let x = 0; x < w; x++) row.p.set(c, (y * w + x) * 4);
  }
  const hill = (group, name, tall, base) => {
    const p = part(group, name), q = new Picture(p.w, p.h);
    lay(q, p.q, move(-p.l, -p.t));
    lay(row, q, chain(move(0, ground - tall + base), sized(w / p.w, tall / p.h)),
      { dark: night ? [.1, .16, .31] : 1, much: .57 });
  };
  hill('far', 'far1', 213, 28);
  hill('middle', 'middle3', 151, 24);
  const dark = night ? [.36, .31, .24] : 1;
  for (let x = 0; x < w; x += soil.w) lay(row, soil, move(x, ground), { dark });
  for (let i = 0; i * S < w; i++) for (const side of ['tl', 'tr']) {
    const p = caps.find(p => p.name === 'turf-' + side + '-level-' + (1 + i % 4));
    const q = new Picture(p.width, p.height);
    lay(q, turf, move(-p.x, -p.y));
    lay(row, q, chain(move(i * S + S / 2, ground + S / 2), chain(sized(S / 80), move(-p.hingeX, -p.hingeY))), { dark });
  }
  return row;
}

function caption(x, y, text) { words.push([x, y + H - 43, text, 17, '#f6eedc', true]); }
function row(y, poses, light, night = false) {
  const view = meadow(W, night);
  poses.forEach(([name, time, label, flip, health, up = 0], i) => {
    const x = id === 'hill-ram' ? 140 + i * 276 : 144 + i * 330;
    if (name === 'hurt' && id === 'crowcoat') show(view, at('stands', time, health), { x, y: floor, light, flip });
    if (name === 'bare') show(view, at('shed', time), { x, y: floor - 1.05 * S, light });
    if (name === 'strikes' && id === 'dandelion-owlet')
      show(view, at('trail', .22), { x: x - S, y: floor - up * S - 21, light });
    show(view, at(name, time, health ?? Infinity), { x, y: floor - up * S, light, flip });
    caption(x, y, label);
  });
  lay(view, wick, [-1, 0, 0, 1, W - 68 + 120, floor - 200]);
  lay(page, view, move(0, y));
  caption(W - 74, y, 'Wick');
}

if (id === 'dandelion-owlet') {
  row(0, [
    ['bud', .4, 'Day bud  ·  art only'], ['sleeps', 0, 'Sleeping'], ['circles', .06, 'Circling', false, null, 1.1],
    ['warns', .49, 'Wings up  ·  0.49 s', false, null, 1.1], ['strikes', .06, 'Swoop', false, null, .58]
  ], daylight);
  row(H, [
    ['warns', .34, 'Warning  ·  0.34 s', true, null, 1.22], ['rests', .12, 'Out of breath', false, null, 2],
    ['bumped', .14, 'After a bump'], ['bare', .44, 'Blown bare'], ['flees', .08, 'On foot']
  ], lamp, true);
} else if (id === 'crowcoat') {
  row(0, [
    ['thing', 0, 'On the pole'], ['stands', .45, 'Five crows'], ['walks', .16, 'Three crows', false, 20],
    ['frozen', 0, 'Caught in the light'], ['beaten', .88, 'Beaten']
  ], daylight);
  row(H, [
    ['warns', .16, 'Rustle  ·  0.16 s'], ['warns', .76, 'Fork up  ·  0.76 s'],
    ['strikes', .08, 'Swing  ·  0.08 s'], ['rests', .15, 'One left', false, 10], ['hurt', .35, 'A pair escapes', false, 20]
  ], lamp, true);
} else {
  row(0, [
    ['lies', 0, 'Calm'], ['stands', .5, 'Standing'], ['walks', .39, 'Walk'],
    ['trots', .07, 'Trot'], ['warns', .45, 'Warning  ·  0.45 s'], ['rushes', .07, 'Rush  ·  daylight']
  ], daylight);
  row(H, [
    ['stamps', .5, 'Stamp  ·  0.50 s'], ['warns', .24, 'Birds rise  ·  0.24 s'],
    ['warns', .52, 'Second scrape'], ['rushes', .18, 'Rush  ·  lamplight', true],
    ['stunned', .12, 'Stunned', true], ['hurt', .29, 'Sods falling', true]
  ], lamp, true);
}

const comparison = id === 'dandelion-owlet'
  ? { grey: [['warns', .45], ['strikes', .08], ['bumped', .3]], move: 'warns', t: .45, x: 248, y: 267, per: 150 }
  : id === 'crowcoat'
  ? { grey: [['warns', .7], ['strikes', .08], ['rests', .15]], move: 'strikes', t: .08, x: 53, y: 255, per: 134 }
  : { grey: [['warns', .46], ['rushes', .05], ['rests', .7]], move: 'rushes', t: .09, x: 38, y: 394, per: 208 };
const greyWidth = id === 'crowcoat' ? 990 : 844;
const grey = meadow(greyWidth);
for (const [i, [name, time]] of comparison.grey.entries()) {
  const x = id === 'crowcoat' ? 116 + i * 330 : [135, 419, 706][i];
  const label = ['Warning', id === 'hill-ram' ? 'Rush' : 'Strike', 'Rest'][i];
  show(grey, at(name, time), { x, y: floor - (id === 'dandelion-owlet' && i < 2 ? 70 : 0), light: [1/3, 1/3, 1/3] });
  caption(x, H * 2, label + '  ·  ⅓ light');
}
for (let i = 0; i < grey.p.length; i += 4) {
  const p = grey.p;
  p[i] = p[i + 1] = p[i + 2] = .2126 * p[i] + .7152 * p[i + 1] + .0722 * p[i + 2];
}
lay(page, grey, move(0, H * 2));
for (const hot of [false, true]) {
  const panel = new Picture((W - greyWidth) / 2, H), x = greyWidth + (hot ? panel.w : 0);
  const bg = [...real('#58717a'), 1];
  for (let i = 0; i < panel.p.length; i += 4) panel.p.set(bg, i);
  show(panel, at(comparison.move, comparison.t).map(q => ({ ...q, hot: hot && q.hot })),
    { x: comparison.x, y: comparison.y, per: comparison.per, light: lamp });
  lay(page, panel, move(x, H * 2));
  caption(x + panel.w / 2, 2 * H, hot ? 'Same pose, warning on' : 'Detail in lamplight, warning off');
}

const out = path('pictures/' + id + '-parts.png'), raw = out + '.raw.png';
const png = page.bytes();
for (let y = H - 52; y < page.h; y += H) {
  for (let i = y * W * 4; i < (y + 52) * W * 4; i += 4) png.data.set([22, 33, 43, 255], i);
}
writePng(raw, png);
try { write(raw, out, words); } finally { unlinkSync(raw); }

// Only the demonstration supplies positions. Keep the indexed animation separate from the colour proof.
function sequence(file, blocks, length, night, frame, extra = 0) {
  const wide = blocks * S, high = H - 54 + extra, rate = 30, background = meadow(wide, night, extra);
  const shoot = i => {
    const scene = copy(background);
    frame(scene, i / rate);
    const { data } = scene.bytes(), rgb = Buffer.alloc(wide * high * 3);
    for (let j = 0; j < wide * high; j++) for (let c = 0; c < 3; c++) rgb[3*j + c] = data[4*j + c];
    return rgb;
  };
  console.log(moving(path('pictures/' + file + '.png'),
    { wide, high, rate, many: Math.ceil(length * rate), shoot, still: true, rest: 1 }));
}

if (process.argv.includes('moving')) {
  if (id === 'dandelion-owlet') {
    // Swoop.Passes, 0.01 s midpoint steps for an unobstructed example 4 aside and 3.35 above.
    const extra = 182, ground = floor + extra, start = .4, dive = start + .7;
    const path = [0], share = u => Math.min(.05, .14 / Math.hypot(8, 4 * 3.35 * (2*u - 1)));
    while (path.at(-1) < 1) {
      const u = path.at(-1);
      path.push(Math.min(1, u + share(u + share(u) / 2)));
    }
    const end = dive + (path.length - 1) / 100;
    const here = t => {
      const u = path[Math.min(path.length - 1, Math.max(0, Math.floor(100 * (t - dive) + 1e-9)))];
      const height = .2 + 3.35 * (2*u - 1)**2;
      return { x: (2 + u * 8) * S, y: ground - Math.max(t > end ? 2 : 0, height - 6 * Math.max(0, t - end)) * S, light: lamp };
    };
    sequence('dandelion-owlet-swoop', 12, end + 1.5, true, (scene, t) => {
      const parts = t < start ? at('circles', t) : t < dive ? at('warns', t - start)
        : t < end ? at('strikes', t - dive) : at('rests', t - end);
      for (let birth = dive; birth < end && birth <= t; birth += .12)
        if (t - birth < .48) show(scene, at('trail', t - birth), here(birth));
      show(scene, parts, here(t));
    }, extra);
  } else if (id === 'crowcoat') {
    sequence('crowcoat-swing', 10, 4.2, true, (scene, t) => {
      const walk = Math.min(.64, t) + Math.max(0, Math.min(.32, t - 1.3));
      const parts = t < .64 ? at('walks', t) : t < 1 ? at('warns', t - .64) :
        t < 1.3 ? at('frozen', 0) : t < 1.62 ? at('walks', t - 1.3) :
        t < 2.42 ? at('warns', t - 1.62) : t < 2.62 ? at('strikes', t - 2.42) : at('rests', t - 2.62);
      show(scene, parts, { x: (1.6 + 5 * walk) * S, y: floor, light: lamp });
    });
  } else {
    const start = .5, warn = start + 1, charge = warn + .7, stop = charge + 10 / 13;
    sequence('hill-ram-charge', 14, stop + 1.2, false, (scene, t) => {
      const parts = t < start ? at('lies', t) : t < warn ? at('stamps', t - start)
        : t < charge ? at('warns', t - warn) : t < stop ? at('rushes', t - charge) : at('rests', t - stop);
      const x = (2 + Math.min(10, Math.max(0, (t - charge) * 13))) * S;
      show(scene, parts, { x, y: floor, light: daylight });
    });
  }
}
