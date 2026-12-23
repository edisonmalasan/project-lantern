// Makes the pictures of the display on screen for Unity: one file for each in Resources/Hud, where HudPictures finds it by name.
//   node docs/design-system/tools/build-hud.mjs
// Uses Microsoft Edge to draw, once for all of them.
import { writeFileSync, mkdirSync, existsSync, readFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { draw, writePng, forGame, arrange } from './sheet.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const pictures = load(join(home, 'art/hud.js'))(), resources = join(home, '../../game/Assets/Lantern/Resources'), out = join(resources, 'Hud');
mkdirSync(out, { recursive: true });

const sheet = arrange(pictures.map(({ name, size: [w, h], scale, art }) => ({ name, box: [-w * scale / 2, -h * scale / 2, w * scale, h * scale], art: `<g transform="scale(${scale})">${art}</g>` })), 1, 1720);
const all = draw(sheet.svg, sheet.width, sheet.height);
for (const { name, x, y, width, height } of sheet.parts) {
  const data = new Uint8Array(width * height * 4);
  for (let row = 0; row < height; row++) data.set(all.data.subarray(((y + row) * all.width + x) * 4, ((y + row) * all.width + x + width) * 4), row * width * 4);
  const file = join(out, name + '.png');
  // Behind the display is a dark plate.
  writePng(file, forGame({ width, height, data }, 0.16));
  // Read as one sprite, with the settings of the other drawings. The id comes from the name, so it stays the same.
  if (!existsSync(file + '.meta'))
    writeFileSync(file + '.meta', readFileSync(join(resources, 'Drawn/signs.png.meta'), 'utf8').replace(/guid: \w+/, 'guid: ' + createHash('md5').update('lantern-hud-' + name).digest('hex')).replace('  textureType: 0', '  spriteMode: 1\n  spriteExtrude: 1\n  spriteMeshType: 0\n  alignment: 0\n  spritePivot: {x: 0.5, y: 0.5}\n  spritePixelsToUnits: 100\n  textureType: 8'));
  console.log(name.padEnd(15), `${width} x ${height}`);
}
