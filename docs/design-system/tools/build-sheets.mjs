// Turns the drawings that are not a Lantern Spirit into pictures for Unity: one sheet for each group, with a list of what lies where.
//   node docs/design-system/tools/build-sheets.mjs [name ...]
// Writes <name>.png and <name>.json into the game's Resources/Drawn, where PictureSheet reads them. Uses Microsoft Edge to draw.
import { writeFileSync, mkdirSync, statSync } from 'node:fs';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { draw, writePng, forGame, arrange } from './sheet.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const Sheets = load(join(home, 'art/sheets.js'));
const out = join(home, '../../game/Assets/Lantern/Resources/Drawn');
mkdirSync(out, { recursive: true });

for (const name of process.argv.length > 2 ? process.argv.slice(2) : Object.keys(Sheets)) {
  const { scale, width, over, parts } = Sheets[name](), sheet = arrange(parts, scale, width);
  writePng(join(out, name + '.png'), forGame(draw(sheet.svg, sheet.width, sheet.height), over));
  writeFileSync(join(out, name + '.json'), JSON.stringify({ name, pixelsPerUnit: scale * 100, width: sheet.width, height: sheet.height, parts: sheet.parts }, null, 1) + '\n');
  console.log(name, sheet.width + ' x ' + sheet.height, sheet.parts.length + ' parts', Math.round(statSync(join(out, name + '.png')).size / 1024) + ' KB');
}
