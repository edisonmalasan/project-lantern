// Every picture that step 1 needs. This is the only list: the scripts that draw take their names and sizes from it.
//   node docs/sandbox/look/step-1/list.mjs            writes the tables into README.md
//   node docs/sandbox/look/step-1/list.mjs --check    also says which pictures are not drawn yet, or have the wrong size
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dirname, join } from 'node:path';

export const here = dirname(fileURLToPath(import.meta.url));
/** Pixels for one Block. The game shows 77 at 1920 x 1080, so ground fits one to one and things stay sharp up to 4K. */
export const GROUND = 80, THING = 160, ICON = 72;

// Where the picture's own 0,0 is, the point the game places it by.
const RIVET = 'rivet hole', HUB = 'round end', FOOT = 'foot', HANG = 'top', MIDDLE = 'middle', WALL = 'wall', CORNER = 'corner';
/** name, what it shows, width and height in Blocks as drawn, its 0,0, how many frames, tickets, a word on it. own: shines by itself, darkness does not dim it. */
const p = (name, shows, w, h, at, tickets, { frames = 1, own = false, per = THING, note = '' } = {}) => ({ name, shows, w, h, at, tickets, frames, own, per, note });

// ---------------------------------------------------------------- (a) Ground
const G = { per: GROUND }, whole = (name, shows, size, tickets, note) => p('ground-' + name, shows, size, size, CORNER, tickets, { per: GROUND, note });
export const drawings = [
  whole('stone', 'Stone: boulders and broken masonry', 16, '38', 'Chosen look, drawn again at 80'),
  whole('silt', 'Silt: long soft layers', 16, '38', 'Chosen look, drawn again at 80'),
  whole('rubble', 'Rubble: small stones and grit. The large stones lie on top, one by one', 16, '38', 'New as a drawing'),
  whole('hard', 'Hard stone: tall, closed, without joints. Not darker stone, another shape', 16, '38, 46', 'New look'),
  whole('brass', 'Brass ore: bent scraps, packed', 16, '38, 51', 'Looks like today\'s vein. Repeats every 8 Blocks, so it is there twice each way'),
  whole('cold-iron', 'Cold iron ore: straight needles, pale and dull', 16, '38, 46', 'New look. Told from brass by shape. Repeats every 8'),
  whole('frame', 'Old wall, which nobody can dig: large cut stones with iron clamps', 16, '38, 50', 'New look. Not in the brief, but the Belfry and the World\'s edge are made of it. Repeats every 8'),
  whole('timber', 'Natural timber: the crushed beams of a sunk house', 16, '38', 'Chosen look, drawn again at 80. The first World has none: its houses show `built-timber`'),
  whole('wall', 'Natural back wall: folds, no joints, no pale line', 16, '38', 'New as a drawing'),
  whole('wall-built', 'Built back wall: plain boards that lie flat, darker and softer than the Blocks in front', 16, '38, 46', 'For houses, the two small rooms and the Belfry. Repeats every 8. Its edges are straight, so it has no edge sheet'),
  whole('wall-stone', 'Built back wall of stone: large smooth slabs, cool and quiet', 16, '59', 'Repeats every 8. Its joints lie on the grid, so one Block alone looks finished. No edge sheet'),
  whole('wall-brick', 'Built back wall of brick: small bricks in half-steps, nearly one tone', 16, '59', 'As above. The smallest pattern of the four'),
  whole('wall-glass', 'Built back wall of glass, a window: seen through, a thin lead frame for each Block, two tall panes', 16, '59', 'As above. Keep how clear each pixel is: see *How the window takes light*')
];
const EDGES = [['stone', 'cornered, chips, unbroken pale line on tops'], ['silt', 'round, crumbs, broken pale line'], ['rubble', 'round stones stick out, broken pale line'],
  ['hard', 'straight, long facets, unbroken pale line'], ['ore', 'the dark socket round any ore, unbroken pale line on tops'], ['frame', 'dead straight, unbroken pale line'], ['wall', 'torn edge of the back wall, no pale line'],
  ['timber', 'straight, ends of beams stand back in steps, a splinter here and there, unbroken pale line'],
  ['soil', 'of the painted Meadow: a little round, dark line, crumbs and a thin root here and there, broken pale line on tops. Turf lies over it: `art/first-world/turf`']];
/** One edge sheet: 4 quarters of a Block x 4 cases x 3 looks, and 4 slopes. The rules of the Lead Programmer for them are in the README. */
export const QUARTERS = ['tl', 'tr', 'bl', 'br'], CASES = ['outer', 'inner', 'side', 'level'], LOOKS = 3, SLOPES = ['slope-tl', 'slope-tr', 'slope-bl', 'slope-br'];
export const edgeNames = [...QUARTERS.flatMap(q => CASES.flatMap(c => [1, 2, 3].map(k => `${q}-${c}-${k}`))), ...SLOPES], EDGE_PIECES = edgeNames.length;
export const edges = EDGES.map(([name, shows]) => p('edge-' + name, `Edge of ${name === 'ore' ? 'ore' : name}: ${shows}`, 1, 1, MIDDLE, name === 'frame' ? '38, 50' : '38, 41', { ...G, frames: EDGE_PIECES }));
const BUILT = [['stone', 'Stone'], ['timber', 'Timber'], ['hard', 'Hard stone'], ['brick', 'Brick'], ['glass', 'Glass, seen through']];
export const pieces = [
  ...BUILT.map(([k, n]) => p('built-' + k, `${n}, built: one cut piece, straight joints`, 1, 1, CORNER, k === 'brick' || k === 'glass' ? '41, 51' : '41', { ...G, frames: 3, note: k === 'timber' ? 'Also the walls of houses that stood there already' : k === 'brick' || k === 'glass' ? 'Its kind of Block comes with #59' : '' })),
  ...BUILT.map(([k, n]) => p('cap-' + k, `${n}: the pale cap on its top`, 1, 0.2, CORNER, '41', G)),
  ...['left', 'middle', 'right', 'single'].map(k => p('platform-' + k, `Platform, ${k === 'single' ? 'alone' : k}`, 1, 0.5, CORNER, '38, 41', G)),
  p('stone-large', 'Rubble: large round stones, at fixed places in the World', 0.9, 0.9, MIDDLE, '38, 41', { ...G, frames: 8, note: 'With a list of places for 16 x 16 Blocks. A stone is there as long as all its Blocks are' }),
  p('crack-firm', 'Half dug, three stages, on stone, timber, ore and built', 1, 1, CORNER, '41', { ...G, frames: 3 }),
  p('crack-loose', 'Half dug, three stages, on silt and rubble', 1, 1, CORNER, '41', { ...G, frames: 3 }),
  p('aim', 'The Block you aim at', 1.2, 1.2, MIDDLE, '41', { own: true }),
  p('aim-far', 'Out of reach: corners only', 1.2, 1.2, MIDDLE, '41', { own: true }),
  p('aim-no', 'Refused: the frame is broken in two', 1.2, 1.2, MIDDLE, '41', { own: true }),
  p('crumb', 'Pieces that fly off: 1 to 3 stone, 4 to 6 splinters, 7 to 9 soft', 0.25, 0.25, MIDDLE, '41', { frames: 9, note: 'Pale, so that the game can tint them: ore and glass use the first three' }),
  p('trickle', 'Dust under loose ground that is about to fall', 0.6, 0.8, HANG, '41', { frames: 3 }),
  p('glint', 'Star on ore', 0.6, 0.6, MIDDLE, '38', { own: true, note: 'The game turns it on and off' }),
  p('grass', 'Tufts on tops', 0.6, 0.4, FOOT, '38', { ...G, frames: 4 }),
  p('root', 'Roots and threads that hang from ceilings', 0.4, 0.8, HANG, '38', { ...G, frames: 3 }),
  p('pebble', 'Fallen crumbs on floors', 0.3, 0.2, FOOT, '38', { ...G, frames: 3 })
];

// ---------------------------------------------------------------- (b) What stands in the World. Spots: the size decided in #59
const s = (name, shows, spots, w, h, at, tickets, more = {}) => ({ ...p(name, shows, w, h, at, tickets, more), spots });
export const stands = [
  s('chest', 'Chest: shut, open, open and empty', '1 x 1', 1.1, 1.1, FOOT, '45, 51, 59', { frames: 3 }),
  s('chest-light', 'What shines out of its gap', '1 x 1', 1.4, 1.1, FOOT, '51', { own: true, note: 'Only on a found chest that you have not opened yet. Each player sees their own' }),
  s('workbench', 'Workbench, with vice and saw', '2 x 1', 2.1, 1.3, FOOT, '45, 59'),
  s('forge-2', 'Forge 2: a stove with a chimney and a melting pot', '2 x 2', 2.1, 2.2, FOOT, '45, 51, 59'),
  s('forge-2-light', 'Its fire', '2 x 2', 2.1, 2.2, FOOT, '45, 51', { own: true, frames: 3, note: 'Pale gold, never orange' }),
  s('table', 'Table', '2 x 1', 2, 0.9, FOOT, '45, 59'),
  s('chair', 'Chair', '1 x 1', 0.8, 1.2, FOOT, '45, 59'),
  s('bed', 'Bed with a patched blanket', '2 x 1', 2.1, 1.1, FOOT, '45, 47, 59'),
  s('door-shut', 'Door, shut: seen from its edge, with a little depth', '1 x 2', 0.6, 2, FOOT, '45, 59'),
  s('door-open', 'Door, open: its face', '1 x 2', 1.1, 2, FOOT, '45, 59'),
  s('lamp', 'Lamp, out', '1 x 1', 0.7, 1.1, FOOT, '43, 45, 59'),
  s('lamp-light', 'Lamp, lit', '1 x 1', 0.7, 1.1, FOOT, '43', { own: true }),
  s('lamp-mine', 'The sign that you wake at this lamp or bed', '-', 0.5, 0.5, MIDDLE, '47', { own: true }),
  s('lamp-post', 'Lamp post, out, with its hook', '1 x 3', 1, 3.1, FOOT, '43, 45, 59'),
  s('lamp-post-light', 'Lamp post, lit', '1 x 3', 1, 3.1, FOOT, '43', { own: true }),
  s('paper-lantern', 'Paper lantern, out', '1 x 1', 0.8, 1, HANG, '43, 45, 59'),
  s('paper-lantern-light', 'Paper lantern, lit', '1 x 1', 0.8, 1, HANG, '43', { own: true }),
  s('pearl-lamp', 'Pearl lamp, out: a glass shell on a brass foot', '1 x 1', 0.8, 1.1, FOOT, '43, 45, 59'),
  s('pearl-lamp-light', 'Pearl lamp, lit', '1 x 1', 0.8, 1.1, FOOT, '43', { own: true }),
  s('hook-arm', 'What holds a hook a player placed: from above, from the side, from the back wall', '1 x 1', 1, 1, MIDDLE, '40, 59', { frames: 3, note: 'The hook itself is there: `Drawn/signs`, `hook`' }),
  s('pot', 'Pot, three shapes', '1 x 1', 0.8, 0.9, FOOT, '51, 59', { frames: 3 }),
  s('shard', 'Pieces of a broken pot', '-', 0.3, 0.3, MIDDLE, '51', { frames: 4 }),
  s('spare-flame', 'Spare flame, in a little bowl', '1 x 1', 0.7, 0.9, FOOT, '51, 59', { own: true, frames: 4 }),
  s('spare-flame-taken', 'The same as a pale outline, once you have it', '1 x 1', 0.7, 0.9, FOOT, '51', { own: true }),
  s('tree-foot', 'Street tree: foot with an iron grate', '1 x 1', 1.6, 1, FOOT, '46, 59'),
  s('tree-trunk', 'Trunk, one Block of it', '1 x 1', 1, 1, FOOT, '46, 59', { frames: 3 }),
  s('tree-branch', 'Branches, to the left. Turned for the right', '-', 1.4, 0.9, MIDDLE, '46', { frames: 2 }),
  s('tree-crown', 'Bare crown, with a few last leaves', '1 x 1', 3, 2, FOOT, '46, 59', { frames: 2 }),
  s('scrap-heap', 'Scrap heap: whole, and taken', '1 x 1', 1.3, 0.9, FOOT, '46, 51, 59', { frames: 2 }),
  s('old-bed', 'Old bed, its springs out: whole, and taken', '1 x 1', 1.2, 0.9, FOOT, '46, 51, 59', { frames: 2 }),
  s('lampcap', 'Lampcap, three shapes', '1 x 1', 0.9, 1, FOOT, '46, 59', { frames: 3 }),
  s('lampcap-light', 'Their light', '1 x 1', 0.9, 1, FOOT, '43', { own: true, frames: 3 }),
  s('glowbud', 'Glowbud: shut, open', '1 x 1', 0.6, 0.8, FOOT, '46, 59', { frames: 2 }),
  s('flat-stone', 'Flat stones in a dry stream', '1 x 1', 0.9, 0.3, FOOT, '46, 59', { frames: 2 }),
  s('pipe-mouth', 'Mouth of a drain pipe, out of the wall at the left', '1 x 1', 1, 1, WALL, '46, 48, 59'),
  s('buried-lamp', 'The Street Lamp in its stone: the stone', '1 x 1', 1, 1, CORNER, '46, 53'), s('buried-lamp-light', 'Its lit head behind the cracks', '1 x 1', 1, 1, CORNER, '46, 53', { own: true }),
  s('house-window', 'Window on the back wall of a house', '-', 1.2, 1.4, MIDDLE, '46', { note: 'A picture only: nothing to stand on' }), s('house-window-light', 'Somebody left the light on', '-', 1.2, 1.4, MIDDLE, '46', { own: true }),
  s('house-door-frame', 'Frame round the open doorway, 2 high', '-', 1.2, 2.2, FOOT, '46', { note: 'A picture only' }), s('house-eaves', 'Eaves that hang under the edge of the roof: left end, middle, right end', '-', 1, 0.5, HANG, '46', { frames: 3, note: 'A picture only. The top of the roof stays exactly true' }),
  s('practice-dummy', 'Practice dummy: at rest, hit', '1 x 1', 0.9, 1.3, FOOT, '45, 59', { frames: 2 }),
  s('dinner-bell', 'Dinner bell on its stand: at rest, ringing', '1 x 1', 0.8, 1.1, FOOT, '45, 59', { frames: 2, note: 'Flat triangle, so nobody takes it for the boss' }),
  s('popper', 'Popper, standing', '1 x 1', 0.6, 0.7, FOOT, '51, 59'),
  s('popper-light', 'Popper, lit: its fuse grows shorter', '1 x 1', 0.6, 0.9, FOOT, '51', { own: true, frames: 3 }),
  s('sign-quiet', 'QUIET, PLEASE. The plate at the Belfry\'s door, without letters', '-', 1.6, 0.9, MIDDLE, '50', { note: 'The game writes the text, for other languages' }),
  // Of later steps. New ones go to the end: the place in this list is the seed of a thing's chances.
  s('forge-3', 'Forge 3: the same stove, grown. A bell of bronze stands on its head as the melting pot, in a yoke of brass', '2 x 2', 2.1, 2.2, FOOT, '95', { note: 'Drawn, to be painted' }),
  s('forge-3-light', 'Its fire, paler and hotter', '2 x 2', 2.1, 2.2, FOOT, '95', { own: true, frames: 3, note: 'Drawn, to be painted' })
];

// ---------------------------------------------------------------- (c) Icons. In the order of ItemKind, then what is found
const ITEMS = `Stone, Rubble, Silt, Timber, BrassOre, Lamp, StrayHand, HardStone, ColdIronOre, FlatStone, CandleWax, BedSpring, LampOil, Lampcap, Scrap, SnipperIron, LeadPipe, SiltPearl, PaperWing, Button, Felt, ThreadWax, BellBronze,
Workbench, Platform, Springbow, PocketCandle, WalkingKettle, NineSkips, Chest, Door, Table, Chair, Bed, PracticeDummy, Forge2, BrassBar, Glass, Brick, Hook, LampPost, PaperLantern, PearlLamp, SnipperAxe, SnipperHammer, RopeShot, BellPick, Popper, DinnerBell, ScrapPick, Axe`.split(/,\s*/);
/** Later ones, with their number in ItemKind. */
const LATER = { MeadowSoil: 67, Hammer: 89, Forge3: 147, ColdIronBar: 148 };
const WEAPONS = { StreetLamp: '53', LowNote: '53', GrumpyBox: '54', Doorknocker: '54' };
const dashed = name => name.replace(/([a-z])([A-Z0-9])/g, '$1-$2').toLowerCase();
export const icons = [...ITEMS.map((n, i) => ({ name: dashed(n), code: `${n} = ${i + 1}`, tickets: '44' })), ...Object.entries(WEAPONS).map(([n, t]) => ({ name: dashed(n), code: `${n}, no number yet`, tickets: '44, ' + t })), ...Object.entries(LATER).map(([n, i]) => ({ name: dashed(n), code: `${n} = ${i}`, tickets: '95' }))];

// ---------------------------------------------------------------- (d) Mobs: parts that the game turns, as it does for Lantern Spirits
const m = (name, shows, w, h, tickets, { at = MIDDLE, ...more } = {}) => p(name, shows, w, h, at, tickets, more);
export const mobs = [
  m('trundler-body', 'Trundler: the cart, with its handles as arms', 1.7, 1.1, '48'), m('trundler-wheel', 'Wheel with felt', 0.6, 0.6, '48', { note: 'Two of them; the game turns them' }),
  m('trundler-lamp', 'Its lamp eye: usual, narrow (warning, attack), swirl (stunned), half shut (rest)', 0.5, 0.5, '48', { own: true, frames: 4 }),
  m('trundler-danger', 'The front that will hurt: red, three long bent teeth on a bar', 0.9, 1.1, '48', { own: true, note: 'It lies on the cart and behind its lamp' }),
  m('snipper-blade', 'Wick Snipper: one blade, with its point down. The other is its mirror picture', 0.5, 1.4, '48', { at: RIVET, note: '0,0 is the hole of the rivet, 0.4 from the top: the game turns it there' }), m('snipper-rivet', 'The rivet, with its eye: usual, narrow, half shut', 0.4, 0.4, '48', { own: true, frames: 3 }),
  m('snipper-grip', 'Handle ring', 0.5, 0.6, '48'), m('snipper-danger', 'The cutting edge that will hurt: pink, one long smooth clock hand, point forward', 0.3, 1, '48', { own: true, at: HUB, note: '0,0 is its round end, 0.12 from the top. It lies along the blade that cuts' }),
  m('downpipe-head', 'Downpipe: the elbow with its mouth: usual, swollen (warning), spitting, dripping (rest)', 1, 1, '48', { frames: 4 }), m('downpipe-eye', 'Its lamp eye: usual, narrow, half shut', 0.4, 0.4, '48', { own: true, frames: 3 }),
  m('downpipe-neck', 'One piece of its neck, and the last one, which comes out of the dark', 0.6, 0.5, '48', { frames: 2, note: 'The first is repeated as far as it leans out, the last is there once, at the wall' }), m('downpipe-danger', 'The rim that will hurt: violet, closed, with short minute marks', 0.7, 0.7, '48', { own: true }),
  m('water-ball', 'The ball it spits: violet closed rim with minute marks, dark violet inside', 1, 1, '48', { own: true, frames: 2 }), m('water-splash', 'The ball breaks', 1.4, 0.8, '48', { at: FOOT, frames: 3, note: '0,0 lies on what it hit' }),
  m('diver-helmet', 'Silt Diver: its round brass helmet', 1.2, 1.2, '52'), m('diver-hand', 'One spade hand, its edge down. The other is its mirror picture', 0.5, 0.9, '52', { at: HUB, note: '0,0 is the shoulder, 0.12 from the top' }), m('diver-eye', 'Its front window with the eye: usual, narrow, half shut', 0.5, 0.5, '52', { own: true, frames: 3 }),
  m('diver-bubble', 'Bubbles that break through the silt', 0.6, 0.4, '52', { at: FOOT, frames: 3 }), m('diver-danger', 'The spot where it bursts up: red, five teeth out of the ground, as wide as it hurts', 2.2, 1.1, '52', { own: true, at: FOOT, note: 'In the attack it rises with the Diver, round its collar' }),
  m('moth-body', 'Moth Lamp: its long coat', 0.7, 1.7, '52', { at: FOOT, note: 'It floats 0.1 over the ground, its shoes hang' }), m('moth-shade', 'Its fringed lampshade', 1.2, 0.8, '52'), m('moth-shade-light', 'The eye under its shade: usual, narrow, half shut', 0.4, 0.4, '52', { own: true, frames: 3 }),
  m('moth', 'One paper moth, two beats of its wings', 0.4, 0.4, '52', { frames: 2 }), m('moth-danger', 'The same in the fan: in a closed violet rim with minute marks', 0.5, 0.5, '52', { own: true, frames: 2 }),
  m('thief-body', 'Button Thief: a hunched sack, sewn shut with buttons, its neck like a hood', 1.2, 1.2, '52'), m('thief-leg', 'One spindle leg, its knee bent, with its shoe', 0.5, 0.8, '52', { at: HUB }), m('thief-arm', 'Its arm, with long fingers', 0.3, 0.8, '52', { at: HUB }), m('thief-eye', 'Its button eyes: usual, narrow, shut', 0.6, 0.4, '52', { own: true, frames: 3 }),
  m('thief-luggage', 'Frozen in your Light, pretending to be luggage', 1.2, 1, '52', { at: FOOT }), m('thief-danger', 'The hand that will grab: pink, a bent clock hand', 0.4, 0.9, '52', { own: true, at: HUB, note: 'It lies along the arm, 0.4 from the shoulder' })
];
export const POSES = [['Trundler', 'rolls', 'leans back 25 degrees and shakes, 0.6 s', 'tips forward, lamp narrow, 8 Blocks', 'pants, 1.2 s; on its back wheel after a wall, 2.4 s'],
  ['Wick Snipper', 'stands on its points and hops', 'opens wide, 0.5 s', 'snaps forward shut, 3 Blocks', 'stuck in the ground by one point, 1.0 s'],
  ['Downpipe', 'only an eye in the pipe\'s mouth', 'comes out and swells, 0.7 s', 'spits', 'hangs half out and drips, 1.8 s'],
  ['Silt Diver', 'swims under silt: only a line of bubbles', 'the bubbles stop, 0.8 s; the spot shakes', 'bursts up, the teeth round its collar', 'sits on the silt, 1.5 s'],
  ['Moth Lamp', 'drifts, moths round its shade', 'tilts its shade, 0.6 s', 'pours out moths in a fan', 'its shade is empty, its eye half shut, 2.0 s'],
  ['Button Thief', 'sneaks', 'giggles and lifts its arm, 0.8 s', 'grabs', 'runs; in your Light it is luggage']];

// ---------------------------------------------------------------- Later, after the four groups. Sizes are a first guess: they are settled when their turn comes
const l = (name, shows, w, h, tickets, more) => p(name, shows, w, h, MIDDLE, tickets, more), own = true;
/** Held things lie as today's blade does: they point to the right, 0,0 is the hand, the edge that hits first is below. grip: how far the hand is from the left and the upper side. upright: the game never turns it with the arm. */
const h = (name, shows, w, high, grip, tickets, { note = '', ...more } = {}) => ({ ...p(name, shows, w, high, 'hand', tickets, { ...more, note: `0,0 is ${grip[0]} from the left, ${grip[1]} from the top${note && '. ' + note}` }), grip }), UP = 'Stays upright', FLAME_NOTE = 'Lies behind its pale one, in the player\'s colour: the game multiplies';
export const hand = [
  h('hand-scrap-pick', 'Scrap pick', 1.1, 1, [0.24, 0.5], '41'), h('hand-bell-pick', 'Bell pick', 1.1, 1, [0.24, 0.5], '41, 51'), h('hand-axe', 'Axe', 1.2, 0.7, [0.24, 0.24], '41'), h('hand-snipper-axe', 'Snipper axe', 1.2, 0.9, [0.24, 0.4], '51'), h('hand-snipper-hammer', 'Snipper hammer', 1.1, 0.8, [0.24, 0.4], '51'),
  h('hand-stray-hand', 'Stray Hand: the hand of a large clock', 1.55, 0.4, [0.34, 0.2], '49'), h('stray-hand-outline', 'The pale outline on the third hit', 1.55, 0.4, [0.34, 0.2], '49', { own }),
  h('hand-springbow', 'Springbow: loose, then after each of its three clicks', 1.05, 1.1, [0.33, 0.55], '49', { frames: 4 }), l('bolt', 'Its bolt', 0.7, 0.25, '49', { note: 'Points to the right. Also stuck in a Block for 3 s' }), l('bolt-rope', 'Rope shot', 0.8, 0.6, '49, 51'),
  h('hand-pocket-candle', 'Pocket Candle, without its flame', 0.7, 0.5, [0.14, 0.34], '49', { note: UP }), p('candle-flame', 'Its flame: on the candle, in the air, on a Block', 0.3, 0.45, FOOT, '49', { own, frames: 3 }), p('candle-flame-edge', 'Its edge', 0.3, 0.45, FOOT, '49', { own, frames: 3, note: FLAME_NOTE }),
  l('candle-big', 'Its Big Spark, as big as you are', 1.2, 1.5, '49', { own, frames: 2 }), l('candle-big-edge', 'Its edge', 1.2, 1.5, '49', { own, frames: 2, note: FLAME_NOTE }),
  h('hand-street-lamp', 'Street Lamp: the post, also as it stands in the ground', 3.1, 0.7, [0.65, 0.2], '53', { note: 'Planted: turned a quarter to the left, its foot 0.1 in the ground' }), p('hand-street-lamp-head', 'Its lamp, which hangs from the bent end and swings late', 0.5, 0.65, HANG, '53', { note: '0,0 is the ring it hangs by, 0.06 from the top' }), p('hand-street-lamp-light', 'The light in it', 0.5, 0.65, HANG, '53', { own }),
  l('nine-skips-stone', 'Nine Skips: the stone, with 0, 1, 2 and 3 rings', 0.55, 0.4, '53', { frames: 4, note: 'One ring more after skip 3, 6 and 9; the number stands beside it' }), h('hand-low-note', 'Low Note: tuning fork', 1.45, 0.4, [0.3, 0.2], '53'), p('low-note-dust', 'Dust that jumps along its line', 0.5, 0.45, FOOT, '53', { frames: 3 }),
  h('hand-baton', 'The baton of Flock', 0.95, 0.2, [0.16, 0.1], '54'), p('grumpy-box-stand', 'Grumpy Box: waits, open, sulks', 1.1, 1.5, FOOT, '54', { frames: 3, note: 'Its lid is 1 high: that is where you stand' }), l('grumpy-box-crank', 'Its crank: it turns while the tune plays', 0.4, 0.4, '54', { note: 'On its right side, 0.45 high' }), p('grumpy-box-fist', 'Its fist, to the right', 0.6, 0.6, 'wrist', '54', { note: '0,0 is the wrist, 0.08 from the left. Fist and spring lie behind the box' }), l('grumpy-box-spring', 'One piece of its spring', 0.3, 0.3, '54', { note: 'Repeated; pressed together or pulled apart by its length' }),
  h('hand-doorknocker', 'Doorknocker: the face, on the fist', 0.45, 0.6, [0.12, 0.32], '54', { note: UP }), p('hand-doorknocker-ring', 'Its ring: hangs, and flies forward with each knock', 0.5, 0.55, HANG, '54', { note: '0,0 is its joint in the mouth, 0.07 from the top' }), l('door-of-light', 'The door it opens in its target', 0.5, 1, '54', { own }),
  l('kettle', 'Walking Kettle: usual, whistling', 1, 1, '56', { frames: 2 }), p('kettle-leg', 'One leg', 0.3, 0.45, HANG, '56', { note: '0,0 is the hip, 0.05 from the top' }),
  l('kettle-eyes', 'Its two eyes, pale and round, so that you find your Helper in the dark', 0.5, 0.4, '56', { own, note: 'On the kettle, with the same 0,0 and the same turn' }),
  h('hand-hammer', 'Hammer', 1.1, 0.8, [0.24, 0.4], '95')
];
const DISC = 'White on a dark disc, shown 36 wide in the health display. The ring that runs out is the game\'s, in the free rim';
export const signs = [
  l('sign-burning', 'Burning: a flame with two tongues', 0.5, 0.5, '49', { own, note: DISC }), l('sign-open', 'Open: a small open door', 0.5, 0.5, '54', { own, note: DISC }), l('thread-on-mob', 'Where the thread holds a Mob: a knot of it', 0.5, 0.5, '48', { own, note: 'In the thread\'s own colour. It turns with the thread, which comes from the left' }),
  p('ping', 'Ping: here (a short press), Come, Wait, Help, Look', 0.7, 0.8, FOOT, '55', { own, frames: 5, note: '0,0 is its tip, on the thing meant. The game writes the word beside it, with the lamp of whoever pings' }), l('friend-arrow', 'Arrow to a friend, at the edge of the screen', 0.7, 0.7, '55', { own, note: 'Points to the right; the game turns it and lays the friend\'s lamp, upright, in its middle' }), l('rarity-mark', 'On a dropped thing, where the frame is too small: Ticking, Chiming, Striking, Midnight, Thirteenth', 0.3, 0.3, '51', { own, frames: 5, note: 'Still has none: it just lies there' })
];

// ---------------------------------------------------------------- To the README
const many = list => list.reduce((n, q) => n + (q.frames ?? 1), 0), px = (q, v) => q.name.startsWith('edge-') ? 80 : Math.round(v * q.per / 4) * 4;
const row = q => `| \`${q.name}\` | ${q.shows} | ${q.spots ? q.spots + ' | ' : ''}${q.w} x ${q.h} | ${px(q, q.w)} x ${px(q, q.h)} | ${q.at} | ${q.frames} | ${q.own ? 'own light' : 'lit'} | ${q.tickets.split(', ').map(t => '#' + t).join(' ')} | ${q.note} |`;
const table = (list, spots) => [`| Name | Shows | ${spots ? 'Spots | ' : ''}Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |`, `|---|---|${spots ? '---|' : ''}---|---|---|---|---|---|---|`, ...list.map(row)].join('\n');
export const tables = () => ({
  count: ['| Group | Names | Pictures with all frames |', '|---|---|---|', ...[['(a) Large drawings', drawings], ['(a) Edge sheets', edges], ['(a) Single pieces of ground', pieces], ['(b) What stands in the World', stands], ['(c) Icons', icons], ['(d) Six Mobs', mobs], ['(f) Weapons and tools in the hand', hand], ['(g) Small signs', signs]].map(([n, l]) => `| ${n} | ${l.length} | ${many(l)} |`), `| **All** | **${[drawings, edges, pieces, stands, icons, mobs, hand, signs].reduce((n, l) => n + l.length, 0)}** | **${[drawings, edges, pieces, stands, icons, mobs, hand, signs].reduce((n, l) => n + many(l), 0)}** |`].join('\n'),
  drawings: table(drawings), edges: table(edges), pieces: table(pieces), stands: table(stands, true), mobs: table(mobs), hand: table(hand), signs: table(signs),
  icons: ['| Name | In the code | Ticket | Name | In the code | Ticket |', '|---|---|---|---|---|---|', ...Array.from({ length: Math.ceil(icons.length / 2) }, (_, i) => [icons[i], icons[i + Math.ceil(icons.length / 2)]].map(q => q ? `| \`${q.name}\` | ${q.code} | ${q.tickets.split(', ').map(t => '#' + t).join(' ')} ` : '| | | ').join('') + '|')].join('\n'),
  poses: ['| Mob | Usual | Warning | Attack | Rest |', '|---|---|---|---|---|', ...POSES.map(q => `| ${q.join(' | ')} |`)].join('\n')
});

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const file = join(here, 'README.md'); let text = readFileSync(file, 'utf8').replaceAll('\r\n', '\n');
  for (const [name, body] of Object.entries(tables())) {
    const found = new RegExp(`(<!-- ${name} -->\n)[^]*?(<!-- /${name} -->)`); if (!found.test(text)) throw new Error('README.md has no place for ' + name);
    text = text.replace(found, (_, a, b) => a + body + '\n' + b);
  }
  writeFileSync(file, text);
  const all = [...drawings, ...edges, ...pieces, ...stands, ...icons, ...mobs, ...hand, ...signs], twice = all.map(q => q.name).filter((n, i, l) => icons.every(k => k.name !== n) && l.indexOf(n) !== i);
  if (twice.length) throw new Error('Twice in the list: ' + twice);
  console.log(`${all.length} names, written into README.md`);
  if (process.argv.includes('--check')) {
    // A drawing is a file of its own; everything else lies on a sheet with a list, as in the game's Resources/Drawn.
    const missing = drawings.filter(q => !existsSync(join(here, q.name + '.png'))).map(q => q.name), wrong = [];
    for (const [sheet, list] of [['ground', pieces.filter(q => q.per === GROUND)], ['marks', pieces.filter(q => q.per !== GROUND)], ['stands', stands], ['icons', icons], ['mobs', mobs], ['hand', hand], ['small', signs], ...edges.map(q => [q.name, [q]])]) {
      const at = join(here, sheet + '.json'), parts = existsSync(at) ? JSON.parse(readFileSync(at, 'utf8')).parts : [];
      for (const q of list) for (let k = 0; k < (q.frames ?? 1); k++) {
        const name = sheet.startsWith('edge-') ? edgeNames[k] : (q.frames ?? 1) > 1 ? `${q.name}-${k + 1}` : q.name, part = parts.find(r => r.name === name);
        if (!part) missing.push(`${sheet}/${name}`); else if (q.per && !sheet.startsWith('edge') && (part.width !== px(q, q.w) || part.height !== px(q, q.h))) wrong.push(`${sheet}/${name} is ${part.width} x ${part.height}`);
      }
    }
    console.log(`${missing.length} of the groups not drawn yet${missing.length ? ': ' + missing.slice(0, 12).join(', ') + (missing.length > 12 ? ' ...' : '') : ''}`); if (wrong.length) { console.log('Wrong size: ' + wrong.join(', ')); process.exitCode = 1; }
  }
}
