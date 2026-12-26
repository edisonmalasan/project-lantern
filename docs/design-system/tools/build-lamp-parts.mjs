// The first figures, with a lamp for a head, which the game shows until its code can read the masks (build-parts.mjs). Goes with them.
//   node docs/design-system/tools/build-lamp-parts.mjs [name ...]
// Writes <name>.png and <name>.json, and every move with its timing to motion.json, into the game's Resources/Figures.
// Uses Microsoft Edge to draw, which every Windows PC has.
import { writeFileSync, mkdirSync, mkdtempSync, rmSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dirname, join } from 'node:path';
import { tmpdir } from 'node:os';

const home = join(dirname(fileURLToPath(import.meta.url)), '..');
const load = createRequire(import.meta.url);
const Bell = load(join(home, 'art/bell-art.js')), Art = load(join(home, 'art/lantern-art.js')), Rig = load(join(home, 'art/lantern-rig.js')), Motion = load(join(home, 'art/lantern-motion.js'));
const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const SCALE = 2;    // Pixels for one unit of the drawing: 200 for one unit in Unity.
const WIDTH = 1024; // Unity likes sides that are powers of two.
const GAP = 6;      // Clear pixels round each part, so neighbours never bleed into each other.

const out = join(home, '../../game/Assets/Lantern/Resources/Figures');
mkdirSync(out, { recursive: true });

// Unity mixes light the way it really adds up, and a web page does not, so a faint glow would come out far too bright.
// This is the strength that looks the same over the dark of the city. SpiritFigure does the same with the whole glow.
const NIGHT = 0.12;
const inUnity = strength => ((NIGHT + (1 - NIGHT) * strength) ** 2.2 - NIGHT ** 2.2) / (1 - NIGHT ** 2.2);
/** A round glow, at full strength in its middle, that looks right when the game shows it at this strength. */
function halo(name, radius, colour, strength) {
  const at = r => inUnity(strength * (r < 0.35 ? 1 - 0.58 * r / 0.35 : 0.42 * (1 - r) / 0.65)) / inUnity(strength);
  const stops = Array.from({ length: 21 }, (_, i) => `<stop offset="${i / 20}" stop-color="${colour}" stop-opacity="${at(i / 20).toFixed(4)}"/>`);
  return { name, art: `<defs><radialGradient id="${name}">${stops.join('')}</radialGradient></defs><circle r="${radius}" fill="url(#${name})"/>`, box: [-radius - 1, -radius - 1, radius * 2 + 2, radius * 2 + 2] };
}

const names = process.argv.length > 2 ? process.argv.slice(2) : ['wick', 'reed'];

// Every key is written out in full, so Unity only has to blend between two of them. Lists are flat: Unity's JSON reader has no lists of lists.
const moves = Object.entries(Motion.CLIPS).map(([name, clip]) => ({
  name, loop: !!clip.loop, steady: name === 'run', seconds: clip.length,
  keys: clip.keys.map(key => {
    const q = { ...Art.POSES[clip.base], ...key }, f = { ...Art.POSES[clip.base].flame, ...(key.flame || {}) }, three = l => [l[0], l[1], l[2] || 0];
    return { time: key.t, lean: q.lean, head: q.head, lift: q.lift || 0, crouch: q.crouch || 0, legs: q.legs.flatMap(three), arms: q.arms.flatMap(l => [l[0], l[1]]), armed: q.weapon !== null, weapon: q.weapon ?? 0, flameHeight: f.h, flameTilt: f.tilt, eyes: Rig.EYES.indexOf(f.eyes) };
  })
}));
// The figure must stay on the box that can be hit. In the air its feet are drawn up a little, never more.
const high = moves.find(move => move.keys.some(key => key.lift > 10));
if (high) throw new Error(`${high.name} is drawn too far above the box that can be hit`);
writeFileSync(join(out, 'motion.json'), JSON.stringify({ moves, feel: Motion.FEEL }, null, 1) + '\n');
const work = mkdtempSync(join(tmpdir(), 'lantern-parts-'));
try {
  for (const who of names) {
    // The blade's swing belongs to its owner: it has their colour. Its hinge is the middle of the body.
    const slash = { name: 'slash', art: Bell.blade(Art.WHO[who].colour, 1), box: [0, -68, 172, 132] };
    const drawn = [...Rig.parts(who), ...Rig.ghostParts(who, inUnity)].filter(q => q.name !== 'glow' && q.name !== 'haze');
    const cells = [...drawn, halo('glow', 92, Art.WHO[who].colour, 0.34), halo('haze', 78, Art.PALE, 0.2), slash].map(q => ({ ...q, w: Math.ceil(q.box[2] * SCALE), h: Math.ceil(q.box[3] * SCALE) })).sort((a, b) => b.h - a.h);
    let x = GAP, y = GAP, row = 0;
    for (const c of cells) {
      if (x + c.w + GAP > WIDTH) { x = GAP; y += row + GAP; row = 0; }
      Object.assign(c, { x, y }); x += c.w + GAP; row = Math.max(row, c.h);
    }
    const height = 2 ** Math.ceil(Math.log2(y + row + GAP));
    const art = cells.map(c => `<svg x="${c.x}" y="${c.y}" width="${c.w}" height="${c.h}" viewBox="${c.box[0]} ${c.box[1]} ${c.w / SCALE} ${c.h / SCALE}">${c.art}</svg>`).join('');
    const page = join(work, who + '.html'), png = join(out, who + '.png');
    writeFileSync(page, `<!doctype html><body style="margin:0;overflow:hidden"><svg xmlns="http://www.w3.org/2000/svg" width="${WIDTH}" height="${height}" style="display:block">${art}</svg></body>`);
    execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', `--window-size=${WIDTH},${height}`, '--default-background-color=00000000', `--screenshot=${png}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 60000 });
    const head = readFileSync(png);
    if (head.readUInt32BE(16) !== WIDTH || head.readUInt32BE(20) !== height) throw new Error(who + '.png has the wrong size');
    // hinge: where the part turns, in pixels from its own top left corner.
    const parts = cells.map(c => ({ name: c.name, x: c.x, y: c.y, width: c.w, height: c.h, hingeX: -c.box[0] * SCALE, hingeY: -c.box[1] * SCALE }));
    writeFileSync(join(out, who + '.json'), JSON.stringify({ name: who, pixelsPerUnit: SCALE * 100, width: WIDTH, height, rig: Rig.rig(who), parts }, null, 1) + '\n');
    console.log(who, WIDTH + ' x ' + height, parts.length + ' parts');
  }
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
