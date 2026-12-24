// The Sunk City for the picture of the lands: the real pictures of step 1, with the Trundler as drawn. No player.
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Scene, lamp } from '../step-1/scene.mjs';
import { behind } from '../step-1/view.mjs';
import { screen, writePng } from '../step-1/canvas.mjs';
import { light } from '../brush.mjs';
const here = dirname(fileURLToPath(import.meta.url)), poses = JSON.parse(readFileSync(join(here, '../step-1/poses.json'), 'utf8'));
/** 18 x 10 Blocks, 80 pixels each. The street is at row 7, the step on the right at row 5. */
export function city(file) {
  const F = 7, air = '~'.repeat(18), rows = [...Array(5).fill(air), '~'.repeat(14) + '####', '~'.repeat(13) + '#####', ...Array(3).fill('#'.repeat(18))];
  const s = new Scene(rows, { inside: 3, view: behind([200, 82], { wide: 18, high: 10 }), day: 'bright', lamps: [lamp(10.4, 4.4)] }), put = (n, x, y, more) => s.piece('stands', n, x, y, { brown: true, ...more });
  put('lamp-post', 10.4, F); put('lamp-post-light', 10.4, F, { own: true }); s.soft(10.4, 4.45, 1.9, light('#ffe6b8'), 0.14); s.lay('Drawn/signs', 'hook', { x: 10.8, y: 5.5, size: 0.62 });
  ['left', 'middle', 'right'].forEach((n, k) => s.piece('ground', 'platform-' + n, 1 + k, 4, { brown: true }));
  put('scrap-heap-1', 1.7, F); put('chest-1', 15.9, 5); [[1, 3.6, F], [2, 9, F], [3, 14.7, 5]].forEach(([n, x, y]) => s.piece('ground', 'grass-' + n, x, y, { brown: true }));
  for (const p of poses.trundler.usual) s.piece('mobs', p.name, 7.6 - p.x, F + p.y, { turn: -p.turn, sx: -(p.sx ?? 1), brown: true, own: /lamp|rivet|eye|light/.test(p.name) });
  writePng(file, screen(s.rgb, s.wide, s.high));
}
