// Paints the test cave of cave.txt, to find out how Blocks can look (ticket #22). Plain Node: no browser, no Unity.
//   node docs/sandbox/look/paint.mjs            writes way-a-final.png beside this file, the chosen look. With a, b or c: the three it was chosen from
//   node docs/sandbox/look/paint.mjs --measure  also says how far the drawn edge strays from the true one, and looks for the colours of dangers
// The light, the back wall, the house and who lives here are the same in each picture. Only the ground differs: way-final.mjs, way-a.mjs, way-b.mjs, way-c.mjs.
import { join } from 'node:path';
import { B, W, H, N, clamp, mix, smooth, light, hash, Sheet, lift, area, pen } from './brush.mjs';
import { writePng, fromLinear, toLinear } from '../../design-system/tools/sheet.mjs';
import { C, OLD, WAY, cover, deep, ground, here, paint, rim, say, shine, token } from './cave.mjs';
import { HOOK, REED, WICK, lightAt, shineLamps } from './lamps.mjs';
import { open, paintBehind } from './behind.mjs';
import { layOn, partOf } from './living.mjs';
import { lampcaps, oreGlints, platform, streetLamp } from './made.mjs';

const FINAL = !OLD, file = FINAL ? 'way-a-final.png' : `way-${WAY}.png`;
const way = await import(`./way-${WAY}.mjs`);

way.shape();
shineLamps();
paintBehind();
way.body();
platform(); streetLamp(); lampcaps(); oreGlints();
say('platform and lamps');

// ---------------------------------------------------------------- Light falls on the paint
// Where no lamp shines everything is a little blue-green. Silt is brown, and that would make it green, so on silt the dark has no colour.
const DARK = [0.012, 0.021, 0.026], PLAIN = [0.0175, 0.0185, 0.0185], out = new Sheet(), l = [0, 0, 0], INK = C.ink.map(v => v * 0.8);
for (let i = 0; i < N; i++) {
  lightAt(i % W, Math.floor(i / W), l);
  const body = Math.max(ground[i], cover[i]), misty = (1 - body) * (1 - 0.6 * smooth(0.47, 0.53, open[i]));
  for (let k = 0; k < 3; k++) {
    const o = i * 3 + k, fall = l[k] * mix(2, 3.4, body * (1 - rim[i])), v = paint.rgb[o] * ((way.silty ? mix(DARK[k], PLAIN[k], way.silty[i]) : DARK[k]) * 11 + fall / (1 + 0.35 * rim[i] * fall));
    out.rgb[o] = mix(v, INK[k], deep[i]) + shine.rgb[o] + misty * l[k] * 0.016;
  }
}
say('lit');

// ---------------------------------------------------------------- Those who live here: they carry their own light, so they are laid on last
const { lay, figure, soft } = layOn(out);
{
  const chain = partOf('Drawn/room', 'hanging-chain'), top = way.ceiling ?? 2, end = HOOK[1] - 0.5; // The ceiling over the hook is two Blocks from the top of the picture.
  for (let y = end; y > top - 0.1; y -= chain.height / 100) lay('Drawn/room', 'hanging-chain', { x: HOOK[0], y: y - chain.height / 100 }, 1, [1.4, 1.4, 1.4]);
  soft(...HOOK, 1.1, C.thread, 0.16); lay('Drawn/signs', 'hook', { x: HOOK[0], y: HOOK[1], size: 0.62 });
}
soft(WICK[0], WICK[1] - 0.88, 1.5, light(token.wick), 0.12); figure('wick', ...WICK, 1);
soft(REED[0], REED[1] - 0.95, 1, light(token.reed), 0.07); figure('reed', ...REED, 1, 'attack', 0.05);
lay('Figures/body-reed-reed', 'slash', { x: REED[0], y: REED[1] - 0.45, size: 0.92 }, 0.8);
lay('Drawn/signs', 'sliver', { x: REED[0] + 1.43, y: REED[1] - 0.72, turn: -150 }, 0.9); lay('Drawn/signs', 'sliver', { x: REED[0] + 1.38, y: REED[1] - 0.25, turn: 160 }, 0.9);

/** The Block you aim at: the exact cell, square even where the drawn edge is round. Not thread blue, which means "hold here". */
function aim(x, y) {
  const box = g => [[x - g, y - g], [x + 1 + g, y - g], [x + 1 + g, y + 1 + g], [x - g, y + 1 + g]], put = (c, much) => lift((i, a) => out.put(i, c, a * much));
  if (!FINAL) { area([box(0)]); lift((i, a) => { for (let k = 0; k < 3; k++) out.rgb[i * 3 + k] = out.rgb[i * 3 + k] * (1 + 0.1 * a) + 0.012 * a * C.paper[k]; }); }
  const line = g => { const b = box(g); return [...b, b[0]]; };
  pen(line((FINAL ? 2.5 : 3) / B), FINAL ? 3 : 2); put(C.abyss, FINAL ? 1 : 0.85); pen(line(0), 2); put(C.paper, 0.55);
  if (way.halves) for (const [i, j, u, v] of [[0.5, 0, 0, 0.13], [0.5, 1, 0, -0.13], [0, 0.5, 0.13, 0], [1, 0.5, -0.13, 0]]) { pen([[x + i, y + j], [x + i + u, y + j + v]], 2); put(C.paper, 0.6); } // It is four half Blocks.
  for (const [cx, cy, i, j] of [[x, y, 1, 1], [x + 1, y, -1, 1], [x + 1, y + 1, -1, -1], [x, y + 1, 1, -1]]) { pen([[cx + i * 0.22, cy], [cx, cy], [cx, cy + j * 0.22]], 3.4); put(C.paper, 0.95); }
}
aim(22, 7); aim(29, 11);

// ---------------------------------------------------------------- To the screen
const data = Buffer.alloc(N * 4), LINEAR8 = Array.from({ length: 256 }, (_, i) => toLinear(i / 255));
for (let i = 0; i < N; i++) { for (let k = 0; k < 3; k++) { const v = out.rgb[i * 3 + k]; data[i * 4 + k] = clamp(Math.round(255 * fromLinear(v < 0.6 ? v : 0.6 + 0.4 * (1 - Math.exp(-(v - 0.6) / 0.4))) + (hash(i % W, Math.floor(i / W), k) - 0.5)), 0, 255); } data[i * 4 + 3] = 255; }
writePng(join(here, file), { width: W, height: H, data });
say(`${file}, ${Math.round(process.memoryUsage().rss / 1048576)} MB of memory`);

if (process.argv.includes('--measure')) (await import('./measure.mjs')).measure(data, LINEAR8, way);
