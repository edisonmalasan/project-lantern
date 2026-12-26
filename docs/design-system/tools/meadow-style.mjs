// Run from the root with node docs/design-system/tools/meadow-style.mjs.
// One set of contours is used twice. Nothing here changes the game.
import { fileURLToPath } from 'node:url';
import { join } from 'node:path';
import { writePng } from '../../sandbox/look/step-1/canvas.mjs';
import { drawn, r, real, seeded, soft, under } from './drawn.mjs';
import { Picture, clamp, copy, lay, move, sized, smooth } from './painted.mjs';
import { colours } from './hill-ram.mjs';
import { figures } from '../art/meadow-trial/figures.mjs';
import { ground, surface } from '../art/meadow-trial/ground.mjs';

const W = 1920, H = 1080, base = fileURLToPath(new URL('../', import.meta.url));
const dir = process.argv[2] || join(base, 'pictures');
const bell = (x, y, w, h = w) => Math.exp(-((x / w) ** 2 + (y / h) ** 2));
const lerp = (x, y, m) => x + (y - x) * m;
const across = (q, visit) => {
  for (let y = 0, i = 0; y < q.h; y++) for (let x = 0; x < q.w; x++, i += 4) {
    if (q.p[i + 3]) visit(q.p, i, x, y);
  }
};

// Group the ridge and sails in the haze. Keep the cut edge of the oak.
function landscape() {
  const source = Picture.open(join(base, 'art/meadow-trial/clearing.png'));
  const q = new Picture(W, H);
  lay(q, source, sized(W / source.w, H / source.h));
  const haze = soft(copy(q), 3);
  across(q, (p, i, x, y) => {
    const air = smooth(.095, .41, p[i + 1]) * smooth(1650, 1150, x) * smooth(810, 602, y);
    const hill = bell(x - 457, y - 499, 180, 130);
    const samePlane = 1 - smooth(.03, .12, Math.abs(p[i + 1] - haze.p[i + 1]));
    const blend = Math.max(.78 * air * samePlane, .74 * hill);
    for (let k = 0; k < 3; k++) p[i + k] = lerp(p[i + k], haze.p[i + k], blend);
    p[i + 3] = 1;
  });
  return q;
}

function sky(q, night) {
  const beam = [.12, .085, .024];
  across(q, (p, i, x, y) => {
    const R = p[i], G = p[i + 1], B = p[i + 2], value = .2126 * R + .7152 * G + .0722 * B;
    const opening = bell(x - 874, y - 663, 484, 295);
    const lowerLimb = bell(x - 1160, y - 470, 245, 108) * smooth(.15, .025, value);
    if (!night) {
      const low = smooth(300, 733, y);
      const recess = 1 - bell(x - 870, 0, 287);
      const sun = 1 - .103 * (1 - opening) - .24 * recess * low
        - (.15 + .12 * low) * (1 - smooth(155, 592, x)) * smooth(218, 530, y);
      const near = smooth(.3, .04, value);
      p[i] *= sun * (1 - .20 * near);
      p[i + 1] *= sun * (1 - .08 * near);
      p[i + 2] *= .93 - .17 * recess * low;
      p[i] *= 1 - .19 * recess * low;
      // The part of the valley in shadow takes the colour of the air.
      p[i + 2] += low * .026 * (1 - near);
      return;
    }
    // A blue air colour for the far planes. The more open the sky,
    // the less of the daylight drawing is allowed into the moonlight.
    const blue = smooth(-.045, .17, B - R);
    const above = 1 - smooth(40, 550, y);
    const air = smooth(.09, .86, value);
    const pool = opening * .074 + bell(x - 613, y - 711, 233, 172) * .052;
    const v = value * (.29 - above * .238 - blue * .026) + pool * air;
    p[i] = .003 + v * .104 + R * .021 * (1 - air);
    p[i + 1] = .006 + v * .483 + G * .047 * (1 - air);
    p[i + 2] = .014 + v * .696 + B * .085 + .016 * air * above;
    const behindLamp = bell(x - 1080, y - 716, 209, 138);
    p[i] += behindLamp * .046;
    p[i + 1] += behindLamp * .006;
    p[i + 2] *= 1 - behindLamp * .28;
    p[i + 1] += .03 * bell(x - 661, y - 702, 194, 99);
    p[i + 2] *= 1 - .17 * bell(x - 661, y - 702, 194, 99);
    for (let k = 0; k < 3; k++) p[i + k] += lowerLimb * beam[k] * (.12 + value * 4);
  });
  if (!night) return;
  seeded(2355);
  for (let j = 0; j < 420; j++) {
    const x = Math.floor(r(3, W - 3)), y = Math.floor(r(3, 465)), i = (y * W + x) * 4;
    if (q.p[i + 2] - q.p[i + 1] < .059 || q.p[i + 1] > .066) continue;
    const strength = r(.06, .37) * smooth(465, 222, y), width = r(.54, 1.3);
    for (let dy = -2; dy <= 2; dy++) for (let dx = -2; dx <= 2; dx++) {
      const m = strength * bell(dx, dy, width);
      for (let k = 0; k < 3; k++) q.p[i + (dy * W + dx) * 4 + k] += m;
    }
  }
}

// The falloff here is a lighting study. The real World supplies d and l.
// Use the component and green weighting rules from sandbox/look.md.
const sun = [.86, .86, .80], dim = [.27, .37, .50], bulb = [1.21, .97, .73];
function illuminate(p, i, x, y, night, d) {
  const l = Math.max(0, 1 - Math.hypot(x - 1076, y - 699) / 379);
  const day = night ? dim : sun, none = [.096, .102, .102];
  const field = (k, colour, m) => lerp(none[k], 1.25 * colour[k], m * m);
  const b = field(1, bulb, l) ** 4;
  const share = b / (field(1, day, d) ** 4 + b);
  for (let k = 0; k < 3; k++) {
    p[i + k] *= lerp(field(k, day, d), field(k, bulb, l), share);
  }
}

// Crop the empty sky from the four ground layers to spare memory.
const shelf = 475;
function row(svg) {
  return drawn(svg, W, H - shelf, { y: -shelf });
}
function makeGround() {
  const paths = ground();
  const field = row(paths.plants);
  const soil = row(paths.soil);
  const turf = row(paths.lip);
  // Trim decoration at vertical cuts. Keep the leading two pixels of ink.
  for (const q of [soil, turf]) across(q, (p, i, x, y) => {
    const dy = y + shelf - surface(x);
    const beside = (x < 496 && x >= 471) || (x < 1343 && x >= 1318);
    const beyond = (x >= 498 && x < 522 && y + shelf > 823) || (x >= 1345 && x < 1367 && y + shelf > 747);
    if (q === soil ? dy < 0 : beyond || (beside && dy < -21)) p.fill(0, i, i + 4);
  });
  return { field, soil, turf, front: soft(row(paths.close), 2) };
}
function land(page, layers, night) {
  const ink = real('#0b131c');
  for (const name of ['field', 'soil', 'turf', 'front']) {
    const q = copy(layers[name]);
    across(q, (p, i, x, localY) => {
      const y = localY + shelf, depth = y - surface(x);
      const a = p[i + 3];
      const opening = bell(x, 0, 310) * .36 + smooth(1260, 1500, x) * .54;
      const direct = .93 - opening + .064 * Math.cos((x - y * .76) / 107);
      const d = direct * (night ? .72 : 1);
      if (name === 'front') return;
      illuminate(p, i, x, y, night, d);
      if (night && name !== 'soil') {
        const cool = smooth(98, 316, Math.abs(x - 1076));
        p[i] *= 1 - .61 * cool;
        p[i + 1] *= 1 - .21 * cool;
        p[i + 2] += a * .013 * cool;
      }
      if (name === 'soil') {
        const fromStep = Math.min(Math.hypot(x - 498, Math.max(0, y - 829)),
          Math.hypot(x - 1345, Math.max(0, y - 752)));
        const hole = Math.max(0, 1 - Math.min(depth, fromStep) / 75);
        const bottom = 675 + clamp(x - 190, 0, 154)
          - 77 * (smooth(425, 572, x) + smooth(1271, 1420, x));
        const shade = smooth(15, 234, y - bottom + 23 * Math.cos(x / 68) + 12 * Math.sin(x / 21));
        const bounce = .78 - .53 * hole;
        p[i + 2] += .007 * a;
        p[i + 1] += .0025 * a;
        for (let k = 0; k < 3; k++) {
          p[i + k] = lerp(p[i + k] * bounce, ink[k] * a, .08 + .92 * shade);
        }
      }
      if (name === 'turf') {
        const contact = Math.max(...figures.map(f => bell(x - f.x, depth, f.name === 'gate' ? 49 : 28, 7)));
        const fade = (1 - .37 * contact) * (1 - .33 * smooth(4, 25, depth));
        for (let k = 0; k < 3; k++) p[i + k] *= fade;
      }
    });
    under(page, q, 0, shelf);
  }
}

function actors() {
  return figures.map(f => {
    const large = drawn(f.ink, 480, 432, { x: 240, y: 36, scale: 3 });
    const picture = large.smaller(0, 0, 160, 144, 1 / 3);
    return { ...f, picture, left: f.x - 80, top: 752 - 12 - f.h };
  });
}
function settle(page, group, night) {
  for (const f of group) {
    const q = copy(f.picture);
    if (!f.own) across(q, (p, i, x, y) => {
      illuminate(p, i, f.left + x, f.top + y, night, night ? .94 : 1);
    });
    lay(page, q, move(f.left, f.top));
  }
  // The lit glass, hands and living fire have their own soft falloffs.
  for (const [cx, cy, size, m] of [[1076,698,82,.139], [1076,698,18,.54],
    [874,672,43,.37], [858,716,10,.32], [906,720,10,.32]]) {
    const strength = m * (night ? 1 : .25);
    for (let y = cy - 2 * size; y <= cy + 2 * size; y++) for (let x = cx - 2 * size; x <= cx + 2 * size; x++) {
      const i = (y * W + x) * 4;
      const power = strength * bell(x - cx, y - cy, size);
      const dimInk = smooth(.004, .050, page.p[i + 1]);
      for (let k = 0; k < 3; k++) {
        const light = power * [1, .73, .25][k] * (.13 + .87 * dimInk);
        page.p[i + k] += light * (1 - page.p[i + k]);
      }
    }
  }
}

const painting = landscape(), layers = makeGround(), group = actors();
for (const night of [false, true]) {
  const page = copy(painting);
  sky(page, night);
  land(page, layers, night);
  settle(page, group, night);
  const name = night ? 'night' : 'day', file = join(dir, 'meadow-style-' + name + '.png');
  writePng(file, page.bytes(), 4);
  // Measure the exported bytes including blended edges and blooms.
  const final = Picture.open(file), check = colours(final);
  const wick = new Picture(123, 132);
  lay(wick, final, move(-837, -624));
  const gold = colours(wick);
  console.log(name, 'full frame', check.least.toFixed(2), check.of, 'around Wick', gold.least.toFixed(2), gold.of);
  if (check.bad || gold.least < 12 || !gold.of) throw new Error(name + ' needs another colour check');
}