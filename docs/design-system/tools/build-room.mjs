// Turns the Bell's room into pictures for Unity: the layers behind the fight, the solid parts, a hook and its chain.
//   node docs/design-system/tools/build-room.mjs <folder>
// Writes a PNG for each and room.json, which says how big each is, where it goes and how far it follows the camera.
import { writeFileSync, mkdirSync, mkdtempSync, rmSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { execFileSync } from 'node:child_process';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dirname, join, resolve } from 'node:path';
import { tmpdir } from 'node:os';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const A = load(join(home, 'art/lantern-art.js')), W = load(join(home, 'art/world-art.js'));
const EDGE = process.env.EDGE || 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
if (!process.argv[2]) { console.log('Say where to write: node docs/design-system/tools/build-room.mjs <folder>'); process.exit(1); }
const out = resolve(process.argv[2]);
mkdirSync(out, { recursive: true });

// The room of BossArena.prefab, in hundredths of a unit: 30 wide, from 1 under the floor to 13 over it.
const [l, t, r, b] = [-1500, -1300, 1500, 100], ROOM = [l, t, r - l, b - t];
const q = W.layers(l, t, r, b, true);
const chainLink = 9 * 1.45 * 2; // Two links, after which the chain repeats.

// order: from back to front. follow: 1 stays with the camera, as if endlessly far away; 0 stays in the room.
const pictures = [
  { name: 'far', box: ROOM, sharp: 50, follow: 0.9, order: -60, solid: true, art: q.defs + q.far },
  { name: 'city', box: ROOM, sharp: 64, follow: 0.7, order: -50, art: q.defs + q.city },
  { name: 'mid', box: ROOM, sharp: 64, follow: 0.45, order: -40, art: q.defs + q.mid },
  { name: 'beams', box: ROOM, sharp: 25, follow: 0.3, order: -35, art: q.defs + q.beams },
  { name: 'near', box: ROOM, sharp: 100, follow: 0.15, order: -30, art: q.defs + q.near },
  { name: 'solid', box: ROOM, sharp: 100, follow: 0, order: 1, art: W.rail(l, r, -1200) + W.ledge(-800, -260, 400, 40) + W.ledge(800, -260, 400, 40) + W.wall(-1400, t, 0, 100, -1) + W.wall(1400, t, 0, 100, 1) + W.floor(l, r, 0, 100) },
  { name: 'chain', box: [-8, 0, 16, chainLink], sharp: 200, follow: 0, order: -12, art: W.chain(0, 0, chainLink * 3, 9, A.C.ink).replace('<g', `<g transform="translate(0 ${-chainLink})"`) },
  { name: 'hook', box: [-40, -70, 80, 112], sharp: 200, follow: 0, order: -10, art: W.hook(0, 0, { bare: true }) }
];

const work = mkdtempSync(join(tmpdir(), 'lantern-room-'));
try {
  for (const c of pictures) {
    c.width = Math.round(c.box[2] * c.sharp / 100); c.height = Math.round(c.box[3] * c.sharp / 100);
    const page = join(work, c.name + '.html'), png = join(out, c.name + '.png');
    writeFileSync(page, `<!doctype html><body style="margin:0;overflow:hidden"><svg xmlns="http://www.w3.org/2000/svg" width="${c.width}" height="${c.height}" viewBox="${c.box.join(' ')}" preserveAspectRatio="none" style="display:block">${c.art}</svg></body>`);
    execFileSync(EDGE, ['--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', `--user-data-dir=${join(work, 'edge')}`, '--force-device-scale-factor=1', `--window-size=${Math.max(c.width, 500)},${Math.max(c.height, 200)}`, ...(c.solid ? [] : ['--default-background-color=00000000']), `--screenshot=${png}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 90000 });
    const head = readFileSync(png);
    c.pageWidth = head.readUInt32BE(16); c.pageHeight = head.readUInt32BE(20);
    console.log(c.name.padEnd(6), `${c.width} x ${c.height}`, Math.round(head.length / 1024) + ' KB');
  }
  // x, y: the picture's middle in the room, in units, up is positive.
  writeFileSync(join(out, 'room.json'), JSON.stringify({ pictures: pictures.map(c => ({ name: c.name, width: c.width, height: c.height, pageWidth: c.pageWidth, pageHeight: c.pageHeight, pixelsPerUnit: c.sharp, x: (c.box[0] + c.box[2] / 2) / 100, y: -(c.box[1] + c.box[3] / 2) / 100, order: c.order, follow: c.follow })) }, null, 1) + '\n');
} finally { rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); }
