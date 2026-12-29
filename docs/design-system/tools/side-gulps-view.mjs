// The comparison is drawn from the exported cuts, at 77 pixels per Block.
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import { GULP, GulpPuppet } from '../art/gulp-crumb/motion.mjs';
import { sidePose } from '../art/side-gulps/motion.mjs';
import { Picture, copy, lay, move, sized, turned, chain, smooth } from './painted.mjs';
import { real, mix } from './drawn.mjs';
import { readPng } from './sheet.mjs';
import { dangers, signal, nearestDanger } from './painted-light.mjs';
import { save, stamp, spirit } from './side-ground-view.mjs';
import { light as meadow } from './night-twin-view.mjs';

const file = n => fileURLToPath(new URL('../' + n, import.meta.url));
const S = 77, ink = real('#0b111b'), white = '#f3ead2', grey = '#adc3ce';
const lands = {
  green: ['Long Meadow', 'earth', '#bcd585', ['#588099', '#c4d3cc'], ['#111d34', '#364255']],
  frost: ['Whitewood', 'snow', '#e6eff5', ['#94b7d4', '#e5e2d5'], ['#122042', '#3a5e82']],
  sand: ['Singing Dunes', 'sand', '#e6dba9', ['#67adc0', '#ede4c8'], ['#1b2350', '#57648c']],
};
const kinds = Object.keys(lands), compose = (...m) => m.reduce(chain);
const warning = p => p.danger || p.part === 'pale' || p.part === 'underPale';

// The old masks are white. Put their flats between the two ramps, and leave
// the fine inner line at full strength for the glint. The ink is a separate cut.
function signals(parts) {
  const result = {};
  for (const key of ['rim', 'glow', 'pale', 'under', 'underPale']) {
    const src = copy(parts[key].q), pale = key.toLowerCase().includes('pale');
    for (let i = 0; i < src.p.length; i += 4)
      src.p.fill(src.p[i + 3] * (pale ? 1 : .08), i, i + 3);
    const lit = signal(src, [1, 1, 1], dangers.slam);
    for (let i = 3; i < lit.p.length; i += 4) assert.equal(lit.p[i], src.p[i]);
    result[key] = { src, lit };
  }
  return result;
}

function frame(kind, move, time, options = {}) {
  const g = new GulpPuppet('flowers', { faces: options.faces ?? 1 });
  g.play(move, { seconds: move === 'leap' ? (kind === 'frost' ? .6 : .7) : undefined });
  for (let i = 0; i < Math.floor(time * 120); i++) g.update(1 / 120);
  g.update(Math.max(0, time - g.since));
  g.since = time;
  return sidePose(kind, g, options);
}

// A small pale catch in the dark eye at night. Stay inside its moving alpha.
function nightEye(q, at, dark) {
  const eye = copy(q), pale = real('#fff2bf');
  for (let y = 0; y < q.h; y++) for (let x = 0; x < q.w; x++) {
    const i = 4 * (y * q.w + x);
    const m = smooth(.64, .38, dark[1]) * smooth(2.4, 1, Math.hypot(x + 1 - at[0], y + 2 - at[1]));
    for (let k = 0; k < 3; k++) eye.p[i + k] = q.p[i + k] * dark[k] * (1 - m) + m * q.p[i + 3] * pale[k];
  }
  return eye;
}

function draw(page, actor, masks, pose, x, y, dark, scale = S, mode = 'lit') {
  const root = compose(move(x, y), sized(pose.faces, 1), turned(pose.turn));
  for (const p of pose.list) {
    if (mode === 'mask' && !warning(p)) continue;
    const { q, at, per } = actor[p.part];
    const m = compose(root, move(p.x * scale, -p.y * scale), turned(p.turn),
      sized(p.wide * scale / per, p.high * scale / per), move(-at[0], -at[1]));
    if (p.wide * p.high === 0) continue;
    const catchLight = p.part.startsWith('eye') && dark[1] > 0 && dark[1] < .64;
    const image = warning(p) ? masks[p.part][mode === 'lit' ? 'lit' : 'src'] : catchLight ? nightEye(q, at, dark) : q;
    lay(page, image, m, { much: p.much, dark: warning(p) || catchLight ? 1 : dark });
  }
}

function check(actors, masks, light) {
  for (const lean of [-1, 0, 1]) {
    const pose = frame('frost', 'warning', .45, { lean, faces: lean || 1 });
    const skater = pose.list.find(p => p.part === 'skater');
    assert.equal((skater.turn + pose.turn) * pose.faces, lean * 30);
  }
  const towers = pose => pose.list.filter(p => p.part.startsWith('tower-')).length;
  for (let returns = 0; returns <= 5; returns++)
    assert.equal(towers(frame('sand', 'calm', 0, { returns, build: .8 })), Math.max(0, 4 - returns));
  assert.equal(towers(frame('sand', 'beaten', .5, { returns: 4 })), 4);
  assert.deepEqual(frame('sand', 'warning', .4, { sand: 'flag' }).list.map(p => p.part), ['flag']);
  for (const kind of ['frost', 'sand']) {
    const actor = actors[kind];
    // Every authored key still uses the green Gulp's transforms and sockets.
    let keys = 0;
    for (const move of GULP.moves) for (const { time } of move.keys) {
      const g = new GulpPuppet('flowers');
      g.play(move.name);
      g.update(time);
      const original = g.parts(), side = sidePose(kind, g, { falling: time >= .5 });
      const shared = pose => pose.list.filter(p => ['jelly', 'eyeA', 'eyeB', 'rim', 'glow', 'pale'].includes(p.part));
      assert.deepEqual(shared(side), shared(original));
      assert.equal(side.turn, original.turn);
      keys++;
    }
    const tests = [
      ['calm', .1, {}, ''], ['warning', .45, { lean: 1 }, 'rim'],
      ['leap', .17, {}, ''], ['leap', .48, { falling: true }, 'under'],
      ['rest', .02, {}, ''], ['hurtAbove', .14, {}, ''], ['beaten', .4, {}, ''],
    ];
    if (kind === 'frost') tests.push(
      ['warning', .3, { faces: -1, lean: -1 }, 'rim'], ['warning', .3, { lean: 0 }, 'rim'],
      ['ground', .05, { slide: 1.99, lean: 1 }, 'under'], ['ground', .3, { slide: 2, lean: 1 }, ''],
      ['ground', .05, { slide: 0, lean: 0 }, '']);
    else tests.push(['warning', .3, { sand: 'flag' }, ''], ['warning', .3, { build: .4, returns: 1 }, '']);
    let count = 0, closest = 100;
    for (const [move, time, options, expected] of tests) {
      const pose = frame(kind, move, time, options);
      assert.equal(pose.list.find(p => ['rim', 'under'].includes(p.part))?.part ?? '', expected);
      for (const dark of [light(kind, false, 1, 0), light(kind, true, 1, 0), light(kind, true, .36, 1)]) {
        const [plain, lit, mask] = ['plain', 'lit', 'mask'].map(mode => {
          const page = new Picture(184, 152);
          draw(page, actor, masks, pose, 92, 134, dark, S, mode);
          if (mode === 'plain') closest = Math.min(closest, nearestDanger(page, [[1, 1, 1]]).best);
          return page.p;
        });
        let changed = 0;
        for (let i = 0; i < lit.length; i += 4) {
          assert.equal(plain[i + 3], lit[i + 3]);
          if (lit[i] === plain[i] && lit[i + 1] === plain[i + 1] && lit[i + 2] === plain[i + 2]) continue;
          assert(mask[i + 3] > 0, 'Colour outside ' + kind + ' ' + move);
          changed++;
        }
        assert.equal(changed > 0, !!expected);
        count++;
      }
    }
    console.log(kind, keys, 'shared keys,', count, 'renders, zero warning spill or alpha change, minimum without signal', closest.toFixed(2));
    assert(closest >= 8);
  }
}

function scene(kind, width, h, floor, tile, dim, lamp, light) {
  const page = new Picture(width, h), sky = lands[kind][dim ? 4 : 3].map(real);
  const lip = real(lands[kind][2]), sample = [], bulb = 115;
  const lit = (x, y, ground = false) => light(kind, dim, lamp ? .36 : 1,
    lamp ? Math.max(0, 1 - Math.hypot(x - bulb, y - floor + 63) / 420) : 0, ground);
  for (let y = 0; y < h; y++) {
    const air = mix(...sky, smooth(0, floor, y));
    for (let x = 0; x < width; x++) {
      const i = 4 * (y * width + x), d = y - floor;
      if (d < 0) {
        const r = Math.hypot(x - bulb, d + 63), glow = lamp ? .23 * (Math.exp(-r*r/490) + .3*smooth(88, 0, r)) : 0;
        page.p.set([air[0] + glow, air[1] + .76 * glow, air[2] + .4 * glow, 1], i);
      } else {
        const u = ((x + 100.5) % (16 * S)) * tile.w / (16 * S);
        tile.at(Math.min(tile.w - .5, Math.max(.5, u)), (y + 132) * tile.h / (16 * S), sample);
        const bevel = kind === 'frost' ? 10 + 3 * Math.sin(x / 23) + 2 * Math.cos(x / 8)
          : 7 + 3 * Math.sin(.13 * x) + 2 * Math.sin(.43 * x);
        const c = d < 3 ? ink : d < bevel ? lip : sample, dark = lit(x, y, true);
        for (let k = 0; k < 3; k++) page.p[i + k] = c[k] * dark[k];
        page.p[i + 3] = 1;
      }
    }
  }
  if (kind === 'green') for (let x = 0; x < width; x += S) for (const half of ['tl', 'tr'])
    stamp(page, 'turf-' + half + '-level-' + (1 + x / S % 4), x + S / 2, floor + S / 2, lit(x, floor));
  if (lamp) {
    stamp(page, 'painted-lamp', bulb, floor, lit(bulb, floor - 63));
    stamp(page, 'painted-lamp-light', bulb, floor);
  }
  return { page, lit };
}

const solid = (w, h, colour) => {
  const q = new Picture(w, h), c = [...colour, 1];
  for (let i = 0; i < q.p.length; i += 4) q.p.set(c, i);
  return q;
};

export function proof(actors, sideLight, saveIt) {
  const light = (kind, ...args) => kind === 'green' ? meadow('meadow', ...args) : sideLight(kind, ...args);
  const masks = signals(actors.green);
  check(actors, masks, light);
  const width = 552, height = 184, floor = 146, gap = 16, span = 3 * width + 2 * gap;
  const page = solid(span + 2 * gap, 1680, ink), labels = [], rows = [];
  const label = (x, y, title, size = 18, colour = grey, centre = false) => labels.push([x, y, title, size, colour, centre]);
  label(16, 12, 'Three Gulps', 29, white);
  label(305, 20, 'Wick     /     At rest     /     Warning     /     Falling', 19);
  label(1500, 20, '77 px per Block', 19);
  const tiles = {};
  for (const [i, kind] of kinds.entries()) {
    const [name, tile] = lands[kind];
    tiles[kind] = Picture.open(file('art/' + ['meadow', 'whitewood', 'dunes'][i] + '-cuts/' + tile + '-cuts.png'));
    label(gap + i * (width + gap), 62, name + '     /     ' + ['Gulp', 'Frost Gulp', 'Sand Gulp'][i], 21, white);
  }
  const plot = (panel, kind, x, y, dark, move, time, opts, scale) =>
    draw(panel, actors[kind], masks, frame(kind, move, time, opts), x, y, dark, scale);
  const lights = ['Bright', 'Dim', 'Dim by lamplight', 'Grey at one third light'];
  for (const [i, title] of lights.entries()) {
    const y = 128 + i * (height + 40), dim = i === 1 || i === 2, lamp = i === 2;
    label(gap, y - 30, title);
    rows.push([y, height]);
    for (const [j, kind] of kinds.entries()) {
      const { page: panel, lit } = scene(kind, width, height, floor, tiles[kind], dim, lamp, light);
      spirit(panel, 'wick', lamp ? 40 : 59, floor, 'idle', dim ? .30 : .075);
      const opts = { lean: lamp ? 0 : 1 };
      const idle = lamp ? 203 : 176, tell = lamp ? 337 : 317;
      plot(panel, kind, idle, floor, lit(idle, floor - 42), 'calm', .09, {});
      plot(panel, kind, tell, floor, lit(tell, floor - 42), 'warning', .45, opts);
      plot(panel, kind, 475, floor - 28, lit(475, floor - 70), 'leap', .49, { ...opts, falling: true });
      if (i === 3) for (let p = 0; p < panel.p.length; p += 4)
        panel.p.fill((.2126 * panel.p[p] + .7152 * panel.p[p + 1] + .0722 * panel.p[p + 2]) / 3, p, p + 3);
      lay(page, panel, move(gap + j * (width + gap), y));
    }
  }

  const details = {
    frost: [
      ['Slide left', 'warning', .45, { lean: -1, faces: -1 }],
      ['Soft', 'warning', .45, { lean: 0 }],
      ['Slide right', 'warning', .45, { lean: 1 }],
      ['Sliding at 1 Block', 'ground', .14, { slide: 1, lean: 1 }],
      ['Sliding at 3 Blocks', 'ground', .3, { slide: 3, lean: 1 }],
      ['Cracked pond', 'hurtAhead', .19, {}],
      ['Bow', 'beaten', .5, {}],
    ],
    sand: [
      ['Collapse', 'calm', .1, { sand: 'heap' }],
      ['Moving flag', 'calm', .1, { sand: 'flag' }],
      ...[.16, .40, .64, .80].map(build => [build.toFixed(2) + ' s', 'calm', .1, { build, returns: 1 }]),
      ['Last castle', 'beaten', .5, {}],
    ],
  };
  for (const [i, kind] of ['frost', 'sand'].entries()) {
    const y = 1028 + i * 183;
    const { page: panel, lit } = scene(kind, span, 146, 120, tiles[kind], false, false, light);
    for (const [j, [caption, action, time, opts]] of details[kind].entries()) {
      const x = Math.round((j + .5) * span / 7);
      label(x + gap, y - 30, caption, 18, white, true);
      plot(panel, kind, x, 120, lit(x, 80), action, time, opts);
    }
    lay(page, panel, move(gap, y));
    rows.push([y, 146]);
  }
  label(gap, 1371, 'At 160 px per Block     /     Painted size and silhouette', 20, white);
  for (const [j, kind] of kinds.entries()) {
    const panel = solid(width, 256, real('#dfdfcf'));
    plot(panel, kind, 149, 238, [1, 1, 1], 'calm', .09, {}, 160);
    const profile = new Picture(260, 256);
    plot(profile, kind, 147, 238, [0, 0, 0], 'calm', .09, {}, 160);
    for (let i = 3; i < profile.p.length; i += 4) {
      const x = (i - 3) / 4 % profile.w, y = Math.floor(i / (4 * profile.w));
      if (!x || !y || x === profile.w - 1 || y === profile.h - 1) assert(!profile.p[i], kind + ' clipped');
    }
    for (let i = 3; i < profile.p.length; i += 4) if (profile.p[i] > .2) profile.p[i] = 1;
    lay(panel, profile, move(285, 0));
    const nearest = nearestDanger(panel, [[1, 1, 1]]);
    console.log(kind, 'on ivory', nearest.of, nearest.best.toFixed(2));
    assert(nearest.best >= 8);
    lay(page, panel, move(gap + j * (width + gap), 1408));
  }
  rows.push([1408, 256]);
  if (saveIt) save(page, 'side-gulps', labels);
  const saved = readPng(file('pictures/side-gulps.png')), now = page.bytes();
  assert.deepEqual([saved.width, saved.height], [page.w, page.h]);
  for (const [y, h] of rows) {
    const a = 4 * page.w * y, b = 4 * page.w * (y + h);
    assert(saved.data.subarray(a, b).equals(now.data.subarray(a, b)), 'Stale panel at ' + y);
  }
}
