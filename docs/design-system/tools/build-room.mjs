// Turns the layers behind the Bell's room into pictures for Unity, one file each in Resources/Room, where RoomLook finds
// them by name. What is solid, and the hooks, are on sheets: see art/sheets.js.
//   node docs/design-system/tools/build-room.mjs [name ...]
// Uses Microsoft Edge to draw. It takes about a minute.
import { writeFileSync, mkdirSync, existsSync, readFileSync, statSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { draw, writePng, forGame } from './sheet.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const W = load(join(home, 'art/world-art.js')), resources = join(home, '../../game/Assets/Lantern/Resources'), out = join(resources, 'Room');
mkdirSync(out, { recursive: true });

// The room of BossArena.prefab, in hundredths of a unit: 30 wide, from 1 under the floor to 13 over it.
const [l, t, r, b] = [-1500, -1300, 1500, 100], q = W.layers(l, t, r, b, true);
// The softer a layer is, the fewer pixels it needs. Both sides divide by four, so that Unity can pack them.
const pictures = [['far', 1500, 700], ['city', 1920, 896], ['mid', 1920, 896], ['beams', 720, 336], ['near', 3000, 1400]];

let memory = 0;
for (const [name, width, height] of pictures) {
  // Packed (BC7) it takes one byte for each pixel, and a third more for its smaller copies.
  memory += width * height * 4 / 3;
  if (process.argv.length > 2 && !process.argv.includes(name)) continue;
  const file = join(out, name + '.png');
  writePng(file, forGame(draw(`<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" viewBox="${l} ${t} ${r - l} ${b - t}" preserveAspectRatio="none" style="display:block">${q.defs}${q[name]}</svg>`, width, height)));
  // The settings of the other drawings, but packed. The id comes from the name, so it stays the same.
  if (!existsSync(file + '.meta'))
    writeFileSync(file + '.meta', readFileSync(join(resources, 'Drawn/signs.png.meta'), 'utf8').replace(/guid: \w+/, 'guid: ' + createHash('md5').update('lantern-room-' + name).digest('hex')).replaceAll('maxTextureSize: 2048', 'maxTextureSize: 4096').replace('textureCompression: 0', 'textureCompression: 2'));
  console.log(name.padEnd(6), `${width} x ${height}`, Math.round(statSync(file).size / 1024) + ' KB on disk');
}
console.log(`About ${(memory / 1048576).toFixed(1)} MB of graphics memory for all of them.`);
