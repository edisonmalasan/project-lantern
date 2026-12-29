// Review stills at 77 px/Block. Use the actual cuts and the original Gulp beside them.
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import { Picture, chain, lay, move, sized, turned } from './painted.mjs';
import { drawn, E, real } from './drawn.mjs';
import { readPng } from './sheet.mjs';
import { light } from './night-twin-view.mjs';
import { background } from './trap-views.mjs';
import { save, spirit } from './side-ground-view.mjs';
import { sheet, figure } from './gulp-crumb.mjs';
import { GulpPuppet } from '../art/gulp-crumb/motion.mjs';
import { bee, flightPose, lucky, wellPose } from '../art/lucky-gulp/motion.mjs';

const B = 77, gulp = sheet('gulp'), compose = (...ms) => ms.reduce(chain);
const name = 'lucky-gulp-and-bees', ink = '#0b111b', cream = '#f3ead2';
const dot = drawn(E(10, 10, 9, 9, ink) + E(10, 10, 6, 6, '#e9dcb8'), 20, 20);
const base = (x, y, scale) => compose(move(x, y), sized(scale / 200));

function solid(w, h, hex) {
  const q = new Picture(w, h), colour = [...real(hex), 1];
  for (let i = 0; i < q.p.length; i += 4) q.p.set(colour, i);
  return q;
}

function painter(view, cuts, dark, scale = B) {
  const part = (name, m, lit = false) => {
    const { q, at } = cuts[name] ?? gulp.parts[name];
    lay(view, q, chain(m, move(-at[0], -at[1])), lit ? {} : { dark });
  };
  function gold(x, foot, motion = 'calm', seconds = 0, options = {}) {
    const p = wellPose(motion, seconds, options), below = 4 * view.w * foot;
    const ground = p.sink ? view.p.slice(below) : null;
    const m = compose(base(x, foot, scale), move(0, p.sink), sized(options.faces ?? 1, 1), turned(p.turn));
    part('gold', chain(m, sized(p.wide, p.high)));
    part('well', chain(m, move(...p.well)));
    const crank = compose(m, move(...p.pin), turned(p.angle));
    part('rope', crank);
    part('pail', chain(crank, move(0, lucky.rope)));
    for (const [i, eye] of p.eyes.entries())
      part(i ? 'eyeB' : 'eyeA', compose(m, move(...eye), sized(.63, .63 * p.eyelid)));
    if (ground) view.p.set(ground, below);
  }
  function insect(x, y, pose, waiting = 0, warning = true) {
    const m = compose(base(x, y, scale), turned(pose.turn), sized(1, pose.flip));
    const shoulder = compose(m, move(...bee.shoulder), sized(warning ? bee.tucked : 1));
    part('hind', chain(shoulder, turned(pose.hind)));
    part('bee', m);
    part('fore', chain(shoulder, turned(pose.fore)));
    if (!warning) return;
    part('sting', m, true);
    for (let i = 0; i < waiting; i++) {
      const arc = (i - (waiting - 1) / 2) * bee.tickStep;
      part('tick', compose(m, turned(arc), move(-bee.tickRadius, 0)), true);
    }
  }
  // All three leave one point. A tick goes away only when its BeeState leaves the waiting group.
  function volley(x, y, seconds) {
    const group = Array.from({ length: bee.count }, (_, i) => {
      const leaves = bee.warning + i * bee.apart, flies = seconds >= leaves;
      return { flies, pose: flightPose({ from: [0, 0], to: [5.8, .25], leaves, flies }, seconds) };
    });
    const waiting = group.filter(g => !g.flies);
    if (waiting.length) insect(x, y, waiting[0].pose, waiting.length);
    for (const { pose, flies } of group) if (flies) insect(x + B * pose.x, y - B * pose.y, pose);
  }
  return { gold, insect, volley, coin: (x, y) => part('coin', base(x, y, scale)) };
}

function ordinary(scene, ate, x, y, dark, after) {
  const body = new GulpPuppet(ate);
  if (after) body.hurt('ahead', .2);
  for (let i = 0; i < Math.round((after ?? .1) * 240); i++) {
    if (body.now.name === 'hurtAhead' && body.since >= body.now.seconds) body.play('calm');
    body.update(1 / 240);
  }
  figure(scene, gulp, body.parts(), x, y, B, dark);
}

export function proof(cuts, make) {
  const page = solid(1600, 1272, ink), labels = [], bands = [], floor = 164;
  const label = (x, y, text, size = 17, colour = '#b9cbd2') => labels.push([x, y, text, size, colour]);
  label(16, 9, 'Lucky Gulp    /    Bees from a hive', 27, cream);
  label(1295, 16, 'Game size     /     77 px per Block');
  label(16, 59, 'Gulp     /     Lucky at rest, in the air and sinking');
  label(526, 59, 'Hive    /    Old dot');
  label(754, 59, 'Warning    /    0.42 s');
  label(978, 59, 'Three launches    /    0.60, 0.80 and 1.00 s     ·     Seen at 1.14 s');
  for (const [i, title] of ['Bright', 'Dim', 'Dim by lamplight', 'Grey at one-third light'].entries()) {
    const dim = i === 1 || i === 2, lamp = i === 2, top = 127 + i * 221;
    const dark = light('meadow', dim, lamp ? .36 : 1, lamp ? 1 : 0);
    const scene = (width, lamps) => background(width, 182, floor, dim, lamp ? lamps : []);
    const well = scene(496, [1, 2.4, 4, 5.6]), old = scene(214, [1.5]);
    const warn = scene(210, [1.4]), live = scene(606, [1, 3, 5, 7]);
    ordinary(well, 'flowers', 74, floor, dark);
    const a = painter(well, cuts, dark);
    a.gold(185, floor);
    a.coin(234, floor - 8);
    a.gold(319, floor - 60, 'air', .11);
    a.gold(432, floor, 'calm', .9, { sinking: 1.15 });
    ordinary(old, 'hive', 76, floor, dark);
    lay(old, dot, compose(move(166, floor - .75 * B), sized(B / 128), move(-10, -10)));
    ordinary(warn, 'hive', 104, floor, dark, .42);
    painter(warn, cuts, dark).volley(104, floor - .75 * B, .42);
    ordinary(live, 'hive', 76, floor, dark, 1.14);
    painter(live, cuts, dark).volley(76, floor - .75 * B, 1.14);
    spirit(live, 'wick', 523, floor, 'idle', dim ? .3 : .075);
    label(16, top - 30, title, 18, cream);
    for (const [panel, x] of [[well, 16], [old, 526], [warn, 754], [live, 978]]) {
      if (i === 3) for (let j = 0; j < panel.p.length; j += 4)
        panel.p.fill((.2126 * panel.p[j] + .7152 * panel.p[j + 1] + .0722 * panel.p[j + 2]) / 3, j, j + 3);
      lay(page, panel, move(x, top));
    }
    bands.push([top, 182]);
  }
  label(16, 991, 'At 200 px per Block    /    Bucket at rest, two points in the turn, then hit', 18, cream);
  label(898, 991, 'Bee    /    Three waiting, two, one, flying left', 18, cream);
  for (const [j, bg] of ['#000000', '#e8e3d7', '#809da0', '#263346'].entries()) {
    const close = solid(207, 228, bg), a = painter(close, cuts, [1, 1, 1], 200);
    if (j === 0) a.gold(108, 187);
    if (j === 1) a.gold(115, 187, 'air', .10);
    if (j === 2) a.gold(107, 187, 'air', .24);
    if (j === 3) a.gold(115, 187, 'hurtAhead', .18, { lost: .5 });
    lay(page, close, move(16 + j * 219, 1028));
  }
  const wing = solid(686, 228, '#253647'), b = painter(wing, cuts, [1, 1, 1], 200);
  for (const [i, count] of [0, 3, 2, 1, 0].entries()) {
    const p = flightPose({ from: [0, 0], to: [i === 4 ? -1 : 1, 0], leaves: .6, flies: !count }, .41 + .025 * i);
    b.insect([60, 177, 317, 457, 620][i], 119, p, count, i !== 0);
  }
  lay(page, wing, move(898, 1028));
  bands.push([1028, 228]);
  if (make) save(page, name, labels);
  const saved = readPng(fileURLToPath(new URL('../pictures/' + name + '.png', import.meta.url))), now = page.bytes();
  assert.deepEqual([saved.width, saved.height], [page.w, page.h]);
  for (const [y, h] of bands) {
    const start = 4 * y * page.w, end = 4 * (y + h) * page.w;
    assert(saved.data.subarray(start, end).equals(now.data.subarray(start, end)), 'Stale proof at ' + y);
  }
}
