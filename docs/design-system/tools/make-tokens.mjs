// Writes tokens.json. Edit the lists here, run `node docs/design-system/tools/build.mjs`, and commit both.
import { writeFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const colours = [
  // Players: one each, and nothing else in the game may use them.
  ['wick', '#ffcf5c', 'Wick, the first Lantern Spirit: their flame, cloak, blade edge and health. Also Light, the resource. Text on abyss or deep.'],
  ['reed', '#53c88f', 'Reed, the second Lantern Spirit: flame, cloak, blade edge and health. Never for "correct" or "go".'],
  ['tallow', '#f7f1d0', 'Tallow, the third Lantern Spirit: flame, cloak, blade edge and health.'],
  ['glim', '#4b78fc', 'Glim, the fourth Lantern Spirit: flame, cloak, blade edge and health. Bluer and darker than thread, so the two never mix.'],
  // Dangers: one for each kind of attack. A danger also has its own shape.
  ['danger-slam', '#f3443b', 'Anything that falls or runs along the floor: Slam, its wave and its warning. Always with teeth. Also the boss health bar.'],
  ['danger-sweep', '#e950b1', 'Anything that crosses the room: Sweep and its warning. Always with clock hands pointing the way it goes.'],
  ['danger-toll', '#c390ff', 'Anything that spreads from a point: Toll rings. Always with minute marks and a gap.'],
  ['danger-snare', '#fe7d1d', 'Anything that holds a player: the Snare and its mark. Always a diamond or a thorned band.'],
  // Help: cold light means "you can use this".
  ['thread', '#63e2ff', 'Cold light, which always means "you can use this": hooks, the Tether, an open weak point, the focus mark in menus.'],
  ['thread-core', '#e9fcff', 'The bright middle of cold light: the core of a thread, a hook or the weak point.'],
  ['light', '{wick}', 'Light, the resource: beads in the display, and the Tether while Light is passed along it.'],
  // Ink: what the world and the characters are cut from.
  ['abyss', '#080c14', 'The darkest colour. Menu ground, the edges of the view, foreground shapes. Ground for paper and mist text.'],
  ['ink', '#0b111b', 'Limbs, lamp frames, floors, ledges, chains and every outline. Anything solid enough to stand on.'],
  ['deep', '#111c28', 'Panels over the game and menu cards. Ground for paper and mist text.'],
  ['cloth', '#1c2a38', 'Quiet detail cut into ink: floor joints and rivets. Never carries meaning.'],
  // Haze: the lit water-air behind play. The further away, the lighter.
  ['haze', '#203a44', 'The darkest haze a character may stand in front of. Every player and danger colour is at least 3 to 1 against it.'],
  ['mid', '#2f5560', 'Gears and towers in the middle distance; inlays in the floor.'],
  ['far', '#4b7a82', 'The far city and the great clock face.'],
  ['fog', '#8fb6b5', 'Light shafts, dust and the mist between layers. Used at 10 to 45 per cent.'],
  ['edge', '#7fa9ae', 'The thin lit top edge of everything you can stand on, and the frame lines of the display.'],
  // Words.
  ['paper', '#efe8d8', 'Main text on abyss or deep.'],
  ['mist', '#9fb8bd', 'Second text on abyss or deep: hints, labels, numbers that matter less.'],
  // Metal.
  ['bronze-dark', '#3d3020', 'Shadow side of the Bell and of brass fittings.'],
  ['bronze', '#8a6b3c', 'The Bell\'s metal, the Clapper and weapon fittings.'],
  ['bronze-light', '#c19c5c', 'Lit side of bronze. Duller than wick, so metal is never read as a player.'],
  ['verdigris', '#3f7f78', 'Old copper stains where water has run. Shows the Bell has hung here for a long time.'],
  ['steel', '#d9e6e8', 'Blades and other weapons. The brightest hard thing in the picture.'],
  ['steel-dark', '#6f8a94', 'Shadow side of steel, and the Bell\'s cracks while its weak point is shut.']
];
const style = (name, fontSize, lineHeight, fontWeight) => ({ name, fontSize, lineHeight, fontWeight });
const tokens = {
  name: 'Project Lantern', version: 1,
  color: { themes: [{ id: 'game', name: 'In the game' }], tokens: colours.map(([name, value, usage]) => ({ name, value: { game: value }, usage })) },
  type: {
    fonts: [],
    families: { display: '"Texturina", "Palatino Linotype", Georgia, serif', body: '"Alegreya Sans", "Segoe UI", Verdana, sans-serif' },
    groups: [
      { name: 'Names and menus', family: 'display', styles: [style('title', '88px', '96px', 500), style('heading', '48px', '58px', 500), style('boss-name', '36px', '44px', 500), style('menu-item', '34px', '46px', 500)] },
      { name: 'Reading', family: 'body', styles: [style('prompt', '30px', '38px', 500), style('body', '24px', '34px', 400), style('label', '22px', '28px', 500), style('small', '20px', '26px', 500)] }
    ]
  },
  spacing: { tokens: [['space-1', '4px', 'Between a mark and its line.'], ['space-2', '8px', 'Between a key cap and its words.'], ['space-3', '16px', 'Inside a prompt; between rows of the display.'], ['space-4', '24px', 'Between menu items.'], ['space-5', '32px', 'The display\'s distance from the edge of a 1080p screen. Panel padding.'], ['space-6', '64px', 'Between a heading and what follows it.']].map(([name, value, usage]) => ({ name, value, usage })) },
  radius: { tokens: [['radius-plate', '2px', 'Panels and plates. Corners are cut or nearly square, like stamped metal.'], ['radius-cap', '7px', 'Key caps in prompts.'], ['radius-lamp', '999px', 'Only for lamps, beads and player badges.']].map(([name, value, usage]) => ({ name, value, usage })) }
};
writeFileSync(fileURLToPath(new URL('../tokens.json', import.meta.url)), JSON.stringify(tokens, null, 2) + '\n');
