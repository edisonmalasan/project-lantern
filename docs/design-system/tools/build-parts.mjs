// Turns the players with their masks into transparent pictures of their parts, for Unity, with a list of where each part lies.
//   node docs/design-system/tools/build-parts.mjs [wick reed tallow glim]   each mask with its own fire and colour (all four if none is named)
//   node docs/design-system/tools/build-parts.mjs all                       every mask and every fire in every colour: 48 sheets
// Writes body-<mask>-<colour>, face-<mask>-<colour> and fire-<shape>-<colour>, each a .png and a .json, and mask-motion.json, into the game's
// Resources/Figures. Draws by itself, needs no browser. What the parts are and where each goes: art/mask-rig.js. How they move: art/mask-motion.js.
import { writeFileSync, mkdirSync, existsSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { createHash } from 'node:crypto';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { arrange, forGame, writePng } from './sheet.mjs';
import { drawn } from './drawn.mjs';
import { Picture } from './painted.mjs';

const home = join(dirname(fileURLToPath(import.meta.url)), '..'), load = createRequire(import.meta.url);
const Bell = load(join(home, 'art/bell-art.js')), Art = load(join(home, 'art/lantern-art.js')), Mask = load(join(home, 'art/mask-art.js')), Rig = load(join(home, 'art/mask-rig.js')), Motion = load(join(home, 'art/lantern-motion.js')), Moves = load(join(home, 'art/mask-motion.js')), Dig = load(join(home, 'art/dig-motion.js'));
export const SCALE = 2; // Pixels for one unit of the drawing: 200 for one unit in Unity.
const GAP = 6;          // Clear pixels round each part, so neighbours never bleed into each other.
const WIDTH = { body: 512, face: 512, fire: 1024 };
export const FIGURES = join(home, '../../game/Assets/Lantern/Resources/Figures');

// Unity mixes light the way it really adds up, and a web page does not, so a faint glow would come out far too bright.
// This is the strength that looks the same over the dark of the city.
const NIGHT = 0.12;
export const inUnity = strength => ((NIGHT + (1 - NIGHT) * strength) ** 2.2 - NIGHT ** 2.2) / (1 - NIGHT ** 2.2);
/** A round glow, at full strength in its middle, that looks right when the game shows it at this strength. */
function halo(name, radius, colour, strength) {
  const at = r => inUnity(strength * (r < 0.35 ? 1 - 0.58 * r / 0.35 : 0.42 * (1 - r) / 0.65)) / inUnity(strength), stops = Array.from({ length: 21 }, (_, i) => `<stop offset="${i / 20}" stop-color="${colour}" stop-opacity="${at(i / 20).toFixed(4)}"/>`);
  return { name, art: `<radialGradient id="${name}">${stops.join('')}</radialGradient><circle cx="0" cy="0" r="${radius}" fill="url(#${name})"/>`, box: [-radius - 1, -radius - 1, radius * 2 + 2, radius * 2 + 2] };
}

/** Draws the parts one by one onto a sheet: gives its picture and the list Unity reads. */
function sheet(cells, width) {
  const { height, parts } = arrange(cells, SCALE, width, GAP), all = new Picture(width, height), bad = [];
  for (const c of cells) {
    const q = parts.find(p => p.name === c.name), one = drawn(c.art, q.width, q.height, { x: q.hingeX, y: q.hingeY, scale: SCALE });
    // What one can see through is made as strong as real light needs it: what the web page's mixing shows, Unity then shows too.
    if (/^(smoke|steam|slash)/.test(c.name)) { const before = one.bytes().data, after = forGame({ data: Buffer.from(before) }).data; for (let i = 0; i < one.p.length; i += 4) if (before[i + 3]) for (let k = 0; k < 4; k++) one.p[i + k] *= after[i + 3] / before[i + 3]; }
    const rim = (from, step, many) => { for (let i = 0; i < many; i++) if (one.p[(from + i * step) * 4 + 3] > 0.02) return true; return false; }, last = q.width * (q.height - 1);
    const cut = Object.entries({ top: rim(0, 1, q.width), bottom: rim(last, 1, q.width), left: rim(0, q.width, q.height), right: rim(q.width - 1, q.width, q.height) }).filter(([, v]) => v).map(([k]) => k); if (cut.length) bad.push(`${c.name} (${cut.join(', ')})`);
    for (let y = 0; y < q.height; y++) all.p.set(one.p.subarray(y * q.width * 4, (y + 1) * q.width * 4), ((q.y + y) * width + q.x) * 4);
  }
  if (bad.length) throw new Error('Cut off at a side, so its box in mask-rig.js is too small: ' + bad.join('; '));
  return { width, height, parts, picture: all.bytes() };
}

const round = v => Math.round(v * 1000) / 1000;
/** Unity's reader knows no lists in lists: points are written x, y, x, y. */
const flat = points => points.flat().map(round);
/** Everything of one sheet but its picture. */
function about(kind, shape) {
  if (kind !== 'fire') return { rig: Rig.rig(shape) };
  return { tongues: Rig.flames(shape).map((t, i) => ({ fromX: t.from[0], fromY: t.from[1], turn: round(t.turn), long: round(Mask.leaning(Mask.FIRE[shape][i], i, 1).full), spread: Mask.SPREAD[i], beats: Moves.FIRE_FEEL.beats[i], loose: Moves.FIRE_FEEL.loose[i], tip: flat([Mask.FIRE[shape][i].spine.at(-1)]), outlines: t.points.map(p => ({ points: flat(p) })) })) };
}
const cellsOf = {
  body: (mask, hue) => [...Rig.body(mask, hue), { name: 'slash', art: Bell.blade(Art.WHO[hue].colour, 1), box: [-14, -68, 186, 132] }],
  face: (mask, hue) => [...Rig.face(mask, hue), halo('haze', 78, Art.PALE, 0.2)],
  fire: (shape, hue) => [...Rig.fire(shape, hue), halo('glow', 92, Art.WHO[hue].colour, 0.34)]
};

const POSES = Moves.POSES, three = l => [l[0], l[1], l[2] || 0];
/** One move with every key written out in full, as Unity reads it. */
export const move = (name, clip) => ({
  name, loop: !!clip.loop, steady: clip.steady ?? name === 'run', seconds: clip.length,
  keys: clip.keys.map(key => {
    const q = { ...POSES[clip.base], ...key }, armed = q.weapon !== null && q.weapon !== undefined;
    return { time: key.t, lean: q.lean, head: q.head, lift: q.lift || 0, crouch: q.crouch || 0, legs: q.legs.flatMap(three), arms: q.arms.flatMap(l => [l[0], l[1]]), armed, weapon: armed ? q.weapon : 0, hands: q.hands.map(h => Rig.HANDS.indexOf(h)), turned: [0, 1].map(i => q.turn?.[i] != null), turn: [0, 1].map(i => q.turn?.[i] ?? 0), eyes: Rig.EYES.indexOf(q.eyes ?? 'open'), fire: { ...POSES[clip.base].flame, ...(key.flame || {}) }.h };
  }).map(k => Object.fromEntries(Object.entries(k).map(([n, v]) => [n, n === 'time' ? v : typeof v === 'number' ? round(v) : Array.isArray(v) && typeof v[0] === 'number' ? v.map(round) : v])))
});
/** Whether the game has the six moves for digging and placing yet. They come in by art/mask-motion-next.json (dig-and-place.md), and from then on they are written with the others. */
export const digs = () => /"name": "digUp"/.test(readFileSync(join(FIGURES, 'mask-motion.json'), 'utf8'));
/** The moves with every key written out in full, so Unity only has to blend between two of them. */
export function motion(withDigs = digs()) {
  const each = Object.fromEntries(Rig.FOUR.map(who => [who, Moves.clipsFor(who)]));
  const moves = [...Object.entries(each.wick).filter(([n]) => n !== 'gap'), ...(withDigs ? Object.entries(Dig.CLIPS) : [])].map(([n, c]) => move(n, c));
  const high = moves.find(m => m.keys.some(k => k.lift > 10)); if (high) throw new Error(`${high.name} is drawn too far above the box that can be hit`);
  const wrong = [...moves].flatMap(m => m.keys.map(k => [m.name, k])).find(([, k]) => k.eyes < 0 || k.hands.some(h => h < 0)); if (wrong) throw new Error(`${wrong[0]} has eyes or a hand that is not on the sheet`);
  return { eyes: Rig.EYES, hands: Rig.HANDS, gapStrips: Mask.POSE.bent.strips, moves, gaps: Rig.FOUR.map(who => ({ mask: who, move: move('gap', each[who].gap) })), feel: Motion.FEEL, fire: Moves.FIRE_FEEL };
}

/** Unity's own file beside each new one, in the same form as the old figures have. The number comes from the name, so it never changes. */
function meta(file) {
  if (existsSync(file + '.meta')) return; const guid = createHash('md5').update('project-lantern/' + file.split(/[\\/]/).pop()).digest('hex');
  writeFileSync(file + '.meta', file.endsWith('.json') ? `fileFormatVersion: 2\nguid: ${guid}\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n` : PICTURE(guid));
}
const PICTURE = guid => `fileFormatVersion: 2
guid: ${guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 1
    enableMipMap: 1
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  isReadable: 0
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: -0.5
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  alphaUsage: 1
  alphaIsTransparency: 1
  textureType: 0
  textureShape: 1
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
`;

if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  const named = process.argv.slice(2), all = named[0] === 'all', masks = all || !named.length ? Rig.FOUR : named, wrong = masks.find(m => !Rig.FOUR.includes(m)); if (wrong) throw new Error(`There is no mask called ${wrong}: ${Rig.FOUR.join(', ')}, or all`);
  mkdirSync(FIGURES, { recursive: true });
  const save = (name, text) => { const file = join(FIGURES, name); writeFileSync(file, text); meta(file); };
  save('mask-motion.json', JSON.stringify(motion(), null, 1) + '\n');
  for (const mask of masks) for (const hue of all ? Rig.FOUR : [mask]) for (const kind of ['body', 'face', 'fire']) {
    const name = `${kind}-${mask}-${hue}`, { width, height, parts, picture } = sheet(cellsOf[kind](mask, hue), WIDTH[kind]), png = join(FIGURES, name + '.png');
    writePng(png, picture); meta(png); save(name + '.json', JSON.stringify({ name, pixelsPerUnit: SCALE * 100, width, height, ...about(kind, mask), parts }, null, 1) + '\n'); console.log(name, width + ' x ' + height, parts.length + ' parts');
  }
}
