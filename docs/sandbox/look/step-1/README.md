# The pictures of the first World: the list

Written 2026-12-24 by the Designer (AI) for [step 1](../../roadmap.md#step-1-in-tickets). **Nothing here is drawn or in the game yet.** The look was decided in [How Blocks look](../../look.md); sizes in Spots are those of [#59](https://github.com/edisonmalasan/project-lantern/issues/59). What is drawn may be a little larger than its Spots.

**Change [list.mjs](list.mjs), not the tables here.** `node docs/sandbox/look/step-1/list.mjs` writes them again, and `--check` says what is not drawn yet or has the wrong size.

<!-- count -->
| Group | Names | Pictures with all frames |
|---|---|---|
| (a) Large drawings | 9 | 9 |
| (a) Edge sheets | 8 | 416 |
| (a) Single pieces of ground | 26 | 83 |
| (b) What stands in the World | 41 | 71 |
| (c) Icons | 55 | 55 |
| (d) Three Mobs | 14 | 27 |
| **All** | **153** | **661** |
<!-- /count -->

An edge sheet counts as one name and 52 small pictures, because one script makes all eight. So there are about 150 different drawings. The look sheet guessed 68, without items, icons, Mobs and furniture.

## How they reach the game

- **Files:** PNGs in this folder, made by scripts, so that everything can be made again. Later somebody copies them to `game/Assets`, and Unity makes its own files beside them.
- **Sheets:** all but the large drawings lie together on sheets, `ground.png`, `marks.png`, `stands.png`, `icons.png`, `mobs.png` and one for each edge, each with a list `.json`. **That list has the form the game already reads** (`PictureSheet`, `Resources/Drawn`): name, place, size, and the point 0,0. A name with frames gets `-1`, `-2` and so on.
- **Pixels for one Block:** ground **80**, things and Mobs **160**. The camera shows 77 at 1920 x 1080, 103 at 2560 x 1440. The pictures so far had 60, which would be a little soft, so I draw the three finished drawings again at 80.
- **0,0**, the point a picture is placed by: *foot* is the middle of its lowest line, on the ground; *top* the middle of its upper line, where it hangs; *wall* the middle of the side at the wall; *corner* its lower left corner; *middle* its middle.
- **Two layers.** *Lit* gets darker with the World. *Own light* is laid over it at full strength, also in the dark: flames, eyes, aim frames, and all that warns of danger. So one lamp is `lamp`, and lit it is `lamp` with `lamp-light` on it.
- **Glows are not in the list:** a soft round light is one picture for all, which the game has.

## (a) Ground

### The large drawings

Each lies fixed in the World and repeats. A Block shows the part that belongs to its place, so two neighbours are one body.

<!-- drawings -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `ground-stone` | Stone: boulders and broken masonry | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80 |
| `ground-timber` | Timber: crushed beams | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80 |
| `ground-silt` | Silt: long soft layers | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80 |
| `ground-rubble` | Rubble: small stones and grit. The large stones lie on top, one by one | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | New as a drawing |
| `ground-hard` | Hard stone: tall, closed, without joints. Not darker stone, another shape | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #46 | New look |
| `ground-brass` | Brass ore: bent scraps, packed | 8 x 8 | 640 x 640 | corner | 1 | lit | #38 #51 | Looks like today's vein |
| `ground-cold-iron` | Cold iron ore: straight needles, pale and dull | 8 x 8 | 640 x 640 | corner | 1 | lit | #38 #46 | New look. Told from brass by shape |
| `ground-frame` | Old wall, which nobody can dig: large cut stones with iron clamps | 8 x 8 | 640 x 640 | corner | 1 | lit | #38 #50 | New look. Not in the brief, but the Belfry and the World's edge are made of it |
| `ground-wall` | Natural back wall: folds, no joints, no pale line | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | New as a drawing |
<!-- /drawings -->

### The edges

**One Block is cut into four quarters.** Each quarter looks at three neighbours and is one of five things: outer corner, inner corner, side edge, level edge, or nothing, in the middle. That is 4 quarters x 4 cases, each in 3 looks, and 4 slopes: 52 pieces. Every piece is there twice: **a mask** (how much of it is ground; the large drawing shows through it) and **the lines** on it (pale line, chips, crumbs, which may stick out).

- So one large drawing works with any edge, and ore is only one more ground with an edge of its own.
- Tops stay within 0.05 of what is solid, sides within 0.12, as decided.
- It fits a Unity Tilemap with half-Block cells and a small shader. **This is a proposal to the Lead Programmer.** The other way is one mesh for each Chunk; the same pictures work for it.
- Dark towards the inside, and shadow on the back wall, are not pictures. They come from how far a Block is from air, which the rules of light know.

<!-- edges -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `edge-stone` | Edge of stone: cornered, chips, unbroken pale line on tops | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-timber` | Edge of timber: cornered, splinters, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-silt` | Edge of silt: round, crumbs, broken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-rubble` | Edge of rubble: round stones stick out, broken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-hard` | Edge of hard: straight, long facets, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-ore` | Edge of ore: the dark socket round any ore, no pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-frame` | Edge of frame: dead straight, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #50 |  |
| `edge-wall` | Edge of wall: torn edge of the back wall, no pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
<!-- /edges -->

### Single pieces

Those drawn at 160 pixels for a Block lie on the sheet `marks`, the others on `ground`.

<!-- pieces -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `built-stone` | Stone that a player placed: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `built-timber` | Timber that a player placed: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `built-hard` | Hard stone that a player placed: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `built-brick` | Brick that a player placed: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 #51 |  |
| `built-glass` | Glass, seen through that a player placed: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 #51 |  |
| `cap-stone` | Stone: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 3 | lit | #41 |  |
| `cap-timber` | Timber: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 3 | lit | #41 |  |
| `cap-hard` | Hard stone: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 3 | lit | #41 |  |
| `cap-brick` | Brick: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 3 | lit | #41 |  |
| `cap-glass` | Glass, seen through: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 3 | lit | #41 |  |
| `platform-left` | Platform, left | 1 x 0.5 | 80 x 40 | corner | 1 | lit | #38 #41 |  |
| `platform-middle` | Platform, middle | 1 x 0.5 | 80 x 40 | corner | 1 | lit | #38 #41 |  |
| `platform-right` | Platform, right | 1 x 0.5 | 80 x 40 | corner | 1 | lit | #38 #41 |  |
| `platform-single` | Platform, alone | 1 x 0.5 | 80 x 40 | corner | 1 | lit | #38 #41 |  |
| `stone-large` | Rubble: large round stones, at fixed places in the World | 0.9 x 0.9 | 72 x 72 | middle | 8 | lit | #38 #41 | With a list of places for 16 x 16 Blocks. A stone is there as long as all its Blocks are |
| `crack-firm` | Half dug, three stages, on stone, timber, ore and built | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `crack-loose` | Half dug, three stages, on silt and rubble | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `aim` | The Block you aim at | 1.2 x 1.2 | 192 x 192 | middle | 1 | own light | #41 |  |
| `aim-far` | Out of reach: corners only | 1.2 x 1.2 | 192 x 192 | middle | 1 | own light | #41 |  |
| `aim-no` | Refused: the frame is broken in two | 1.2 x 1.2 | 192 x 192 | middle | 1 | own light | #41 |  |
| `crumb` | Pieces that fly off: stone, timber, silt, brass, cold iron, glass | 0.25 x 0.25 | 40 x 40 | middle | 18 | lit | #41 | 3 of each |
| `trickle` | Dust under loose ground that is about to fall | 0.6 x 0.8 | 96 x 128 | top | 3 | lit | #41 |  |
| `glint` | Star on ore | 0.6 x 0.6 | 96 x 96 | middle | 1 | own light | #38 | The game turns it on and off |
| `grass` | Tufts on tops | 0.6 x 0.4 | 48 x 32 | foot | 4 | lit | #38 |  |
| `root` | Roots and threads that hang from ceilings | 0.4 x 0.8 | 32 x 64 | top | 3 | lit | #38 |  |
| `pebble` | Fallen crumbs on floors | 0.3 x 0.2 | 24 x 16 | foot | 3 | lit | #38 |  |
<!-- /pieces -->

The far city behind holes is there already (`Resources/Room`).

## (b) What stands in the World

<!-- stands -->
| Name | Shows | Spots | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|---|
| `chest` | Chest: shut, open, open and empty | 1 x 1 | 1.1 x 1.1 | 176 x 176 | foot | 3 | lit | #45 #51 #59 |  |
| `chest-light` | What shines out of its gap before you have opened it | 1 x 1 | 1.4 x 1.1 | 224 x 176 | foot | 1 | own light | #51 |  |
| `workbench` | Workbench, with vice and saw | 2 x 1 | 2.1 x 1.3 | 336 x 208 | foot | 1 | lit | #45 #59 |  |
| `forge-2` | Forge 2: a stove with a chimney and a melting pot | 2 x 2 | 2.1 x 2.2 | 336 x 352 | foot | 1 | lit | #45 #51 #59 |  |
| `forge-2-light` | Its fire | 2 x 2 | 2.1 x 2.2 | 336 x 352 | foot | 3 | own light | #45 #51 | Pale gold, never orange |
| `table` | Table | 2 x 1 | 2 x 0.9 | 320 x 144 | foot | 1 | lit | #45 #59 |  |
| `chair` | Chair | 1 x 1 | 0.8 x 1.2 | 128 x 192 | foot | 1 | lit | #45 #59 |  |
| `bed` | Bed with a patched blanket | 2 x 1 | 2.1 x 1.1 | 336 x 176 | foot | 1 | lit | #45 #47 #59 |  |
| `door-shut` | Door, shut: seen from its edge, with a little depth | 1 x 2 | 0.6 x 2 | 96 x 320 | foot | 1 | lit | #45 #59 |  |
| `door-open` | Door, open: its face | 1 x 2 | 1.1 x 2 | 176 x 320 | foot | 1 | lit | #45 #59 |  |
| `lamp` | Lamp, out | 1 x 1 | 0.7 x 1.1 | 112 x 176 | foot | 1 | lit | #43 #45 #59 |  |
| `lamp-light` | Lamp, lit | 1 x 1 | 0.7 x 1.1 | 112 x 176 | foot | 1 | own light | #43 |  |
| `lamp-mine` | The sign that you wake at this lamp or bed | - | 0.5 x 0.5 | 80 x 80 | middle | 1 | own light | #47 |  |
| `lamp-post` | Lamp post, out, with its hook | 1 x 3 | 1 x 3.1 | 160 x 496 | foot | 1 | lit | #43 #45 #59 |  |
| `lamp-post-light` | Lamp post, lit | 1 x 3 | 1 x 3.1 | 160 x 496 | foot | 1 | own light | #43 |  |
| `paper-lantern` | Paper lantern, out | 1 x 1 | 0.8 x 1 | 128 x 160 | top | 1 | lit | #43 #45 #59 |  |
| `paper-lantern-light` | Paper lantern, lit | 1 x 1 | 0.8 x 1 | 128 x 160 | top | 1 | own light | #43 |  |
| `pearl-lamp` | Pearl lamp, out: a glass shell on a brass foot | 1 x 1 | 0.8 x 1.1 | 128 x 176 | foot | 1 | lit | #43 #45 #59 |  |
| `pearl-lamp-light` | Pearl lamp, lit | 1 x 1 | 0.8 x 1.1 | 128 x 176 | foot | 1 | own light | #43 |  |
| `hook-arm` | What holds a hook a player placed: from above, from the side, from the back wall | 1 x 1 | 1 x 1 | 160 x 160 | middle | 3 | lit | #40 #59 | The hook itself is there: `Drawn/signs`, `hook` |
| `pot` | Pot, three shapes | 1 x 1 | 0.8 x 0.9 | 128 x 144 | foot | 3 | lit | #51 #59 |  |
| `shard` | Pieces of a broken pot | - | 0.3 x 0.3 | 48 x 48 | middle | 4 | lit | #51 |  |
| `spare-flame` | Spare flame, in a little bowl | 1 x 1 | 0.7 x 0.9 | 112 x 144 | foot | 4 | own light | #51 #59 |  |
| `spare-flame-taken` | The same as a pale outline, once you have it | 1 x 1 | 0.7 x 0.9 | 112 x 144 | foot | 1 | own light | #51 |  |
| `tree-foot` | Street tree: foot with an iron grate | 1 x 1 | 1.6 x 1 | 256 x 160 | foot | 1 | lit | #46 #59 |  |
| `tree-trunk` | Trunk, one Block of it | 1 x 1 | 1 x 1 | 160 x 160 | foot | 3 | lit | #46 #59 |  |
| `tree-branch` | Branches, to the left. Turned for the right | - | 1.4 x 0.9 | 224 x 144 | middle | 2 | lit | #46 |  |
| `tree-crown` | Bare crown, with a few last leaves | 1 x 1 | 3 x 2 | 480 x 320 | foot | 2 | lit | #46 #59 |  |
| `scrap-heap` | Scrap heap: whole, and taken | 1 x 1 | 1.3 x 0.9 | 208 x 144 | foot | 2 | lit | #46 #51 #59 |  |
| `old-bed` | Old bed, its springs out: whole, and taken | 1 x 1 | 1.5 x 0.9 | 240 x 144 | foot | 2 | lit | #46 #51 #59 |  |
| `lampcap` | Lampcap, three shapes | 1 x 1 | 0.9 x 1 | 144 x 160 | foot | 3 | lit | #46 #59 |  |
| `lampcap-light` | Their light | 1 x 1 | 0.9 x 1 | 144 x 160 | foot | 3 | own light | #43 |  |
| `glowbud` | Glowbud: shut, open | 1 x 1 | 0.6 x 0.8 | 96 x 128 | foot | 2 | lit | #46 #59 |  |
| `flat-stone` | Flat stones in a dry stream | 1 x 1 | 0.9 x 0.3 | 144 x 48 | foot | 2 | lit | #46 #59 |  |
| `pipe-mouth` | Mouth of a drain pipe, out of the wall at the left | 1 x 1 | 1 x 1 | 160 x 160 | wall | 1 | lit | #46 #48 #59 |  |
| `buried-lamp` | The Street Lamp in its stone: a lit head behind cracks | 1 x 1 | 1 x 1 | 160 x 160 | corner | 1 | own light | #46 #53 |  |
| `practice-dummy` | Practice dummy: at rest, hit | 1 x 1 | 0.9 x 1.3 | 144 x 208 | foot | 2 | lit | #45 #59 |  |
| `dinner-bell` | Dinner bell on its stand: at rest, ringing | 1 x 1 | 0.8 x 1.1 | 128 x 176 | foot | 2 | lit | #45 #59 | Flat triangle, so nobody takes it for the boss |
| `popper` | Popper, standing | 1 x 1 | 0.6 x 0.7 | 96 x 112 | foot | 1 | lit | #51 #59 |  |
| `popper-light` | Popper, lit: its fuse grows shorter | 1 x 1 | 0.6 x 0.9 | 96 x 144 | foot | 3 | own light | #51 |  |
| `sign-quiet` | QUIET, PLEASE. The plate at the Belfry's door, without letters | - | 1.6 x 0.9 | 256 x 144 | middle | 1 | lit | #50 | The game writes the text, for other languages |
<!-- /stands -->

`Start` is never seen. The Belfry itself is the arena we have, with the old wall round it.

## (c) Icons

Each is **72 x 72 pixels**, shown at 36: exactly the free circle of the [Rarity frames](../rarities.png). They are drawn anew and larger in their parts, not made smaller from the pictures above. The same icon lies on the ground as a dropped thing, 0.5 of a Block large, so there are no other pictures for that.

<!-- icons -->
| Name | In the code | Ticket | Name | In the code | Ticket |
|---|---|---|---|---|---|
| `stone` | Stone = 1 | #44 | `nine-skips` | NineSkips = 29 | #44 |
| `rubble` | Rubble = 2 | #44 | `chest` | Chest = 30 | #44 |
| `silt` | Silt = 3 | #44 | `door` | Door = 31 | #44 |
| `timber` | Timber = 4 | #44 | `table` | Table = 32 | #44 |
| `brass-ore` | BrassOre = 5 | #44 | `chair` | Chair = 33 | #44 |
| `lamp` | Lamp = 6 | #44 | `bed` | Bed = 34 | #44 |
| `stray-hand` | StrayHand = 7 | #44 | `practice-dummy` | PracticeDummy = 35 | #44 |
| `hard-stone` | HardStone = 8 | #44 | `forge-2` | Forge2 = 36 | #44 |
| `cold-iron-ore` | ColdIronOre = 9 | #44 | `brass-bar` | BrassBar = 37 | #44 |
| `flat-stone` | FlatStone = 10 | #44 | `glass` | Glass = 38 | #44 |
| `candle-wax` | CandleWax = 11 | #44 | `brick` | Brick = 39 | #44 |
| `bed-spring` | BedSpring = 12 | #44 | `hook` | Hook = 40 | #44 |
| `lamp-oil` | LampOil = 13 | #44 | `lamp-post` | LampPost = 41 | #44 |
| `lampcap` | Lampcap = 14 | #44 | `paper-lantern` | PaperLantern = 42 | #44 |
| `scrap` | Scrap = 15 | #44 | `pearl-lamp` | PearlLamp = 43 | #44 |
| `snipper-iron` | SnipperIron = 16 | #44 | `snipper-axe` | SnipperAxe = 44 | #44 |
| `lead-pipe` | LeadPipe = 17 | #44 | `snipper-hammer` | SnipperHammer = 45 | #44 |
| `silt-pearl` | SiltPearl = 18 | #44 | `rope-shot` | RopeShot = 46 | #44 |
| `paper-wing` | PaperWing = 19 | #44 | `bell-pick` | BellPick = 47 | #44 |
| `button` | Button = 20 | #44 | `popper` | Popper = 48 | #44 |
| `felt` | Felt = 21 | #44 | `dinner-bell` | DinnerBell = 49 | #44 |
| `thread-wax` | ThreadWax = 22 | #44 | `scrap-pick` | ScrapPick = 50 | #44 |
| `bell-bronze` | BellBronze = 23 | #44 | `axe` | Axe = 51 | #44 |
| `workbench` | Workbench = 24 | #44 | `street-lamp` | StreetLamp, no number yet | #44 #53 |
| `platform` | Platform = 25 | #44 | `low-note` | LowNote, no number yet | #44 #53 |
| `springbow` | Springbow = 26 | #44 | `grumpy-box` | GrumpyBox, no number yet | #44 #54 |
| `pocket-candle` | PocketCandle = 27 | #44 | `doorknocker` | Doorknocker, no number yet | #44 #54 |
| `walking-kettle` | WalkingKettle = 28 | #44 | | | |
<!-- /icons -->

**Named in [the words of step 1](../../words-step-1.md), but no Item yet,** so not drawn: Glowbud, Siltweed, Seed, Keepsake, Clapper leather, Hammer.

## (d) The first three Mobs

Parts that the game turns and moves, like the Lantern Spirits, instead of whole pictures for each moment. The contact sheet shows all twelve poses put together, and a file `poses.json` says how each part lies in them. A Lantern Spirit is 1.2 (Wick) to 1.5 Blocks (Reed) high in our pictures. No sheet gives sizes for these three, so these are mine: Trundler 1.7 x 1.3, Wick Snipper 0.9 x 1.7, Downpipe 1 x 1 at the head.

<!-- mobs -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `trundler-body` | Trundler: the cart, with its handles as arms | 1.7 x 1.1 | 272 x 176 | middle | 1 | lit | #48 |  |
| `trundler-wheel` | Wheel with felt | 0.6 x 0.6 | 96 x 96 | middle | 1 | lit | #48 | Two of them; the game turns them |
| `trundler-lamp` | Its lamp eye: usual, narrow (warning, attack), swirl (stunned), half shut (rest) | 0.5 x 0.5 | 80 x 80 | middle | 4 | own light | #48 |  |
| `trundler-danger` | The front that will hurt: a red plate with teeth | 0.6 x 1.1 | 96 x 176 | middle | 1 | own light | #48 |  |
| `snipper-blade` | Wick Snipper: one blade with its foot. The other is this one turned round | 0.5 x 1.4 | 80 x 224 | middle | 1 | lit | #48 |  |
| `snipper-rivet` | The rivet, with its eye: usual, narrow, half shut | 0.4 x 0.4 | 64 x 64 | middle | 3 | own light | #48 |  |
| `snipper-grip` | Handle ring | 0.5 x 0.6 | 80 x 96 | middle | 1 | lit | #48 |  |
| `snipper-danger` | The cutting edge that will hurt | 0.3 x 1 | 48 x 160 | middle | 1 | own light | #48 |  |
| `downpipe-head` | Downpipe: the elbow with its mouth: usual, swollen (warning), spitting, dripping (rest) | 1 x 1 | 160 x 160 | middle | 4 | lit | #48 |  |
| `downpipe-eye` | Its lamp eye: usual, narrow, half shut | 0.4 x 0.4 | 64 x 64 | middle | 3 | own light | #48 |  |
| `downpipe-neck` | One piece of its neck | 0.6 x 0.5 | 96 x 80 | middle | 1 | lit | #48 | Repeated as far as it leans out |
| `downpipe-danger` | The rim that will hurt | 0.7 x 0.7 | 112 x 112 | middle | 1 | own light | #48 |  |
| `water-ball` | The ball it spits | 1 x 1 | 160 x 160 | middle | 2 | own light | #48 |  |
| `water-splash` | The ball breaks | 1.4 x 0.8 | 224 x 128 | middle | 3 | lit | #48 |  |
<!-- /mobs -->

<!-- poses -->
| Mob | Usual | Warning | Attack | Rest |
|---|---|---|---|---|
| Trundler | rolls | leans back 25 degrees and shakes, 0.6 s | tips forward, lamp narrow, 8 Blocks | pants, 1.2 s; on its back wheel after a wall, 2.4 s |
| Wick Snipper | stands on its points and hops | opens wide, 0.5 s | snaps forward shut, 3 Blocks | stuck in the ground by one point, 1.0 s |
| Downpipe | only an eye in the pipe's mouth | comes out and swells, 0.7 s | spits | hangs half out and drips, 1.8 s |
<!-- /poses -->

**Danger colours follow the boss,** so that a player learns them once: what runs along the ground is red with teeth (Trundler, as a Slam's wave), what crosses the air is pink (Wick Snipper, as a Sweep), what comes from one point is violet (the Downpipe's ball, as a Toll). *A proposal to the Art Director.*

## Needed in step 1, but not in this job

| What | Ticket | About how many |
|---|---|---|
| Nine weapons and the baton in the hand, with what flies out of them, and the four they put down | #49 #53 #54 #56 | 30 |
| Pick, axe and their better ones in the hand | #41 #51 | 5 |
| Silt Diver, Moth Lamp, Button Thief | #52 | 20 |
| Small signs: Burning, Open, the thread on a Mob, ping, arrow to a friend | #48 #49 #55 | 10 |

Old Hush, both Lantern Spirits, hooks, thread and the display are in the game. Tallow and Glim, the other two of the four lamps, are drawn in the design system but have no parts in the game yet.

## Questions

1. **Lead Programmer:** do quarters, mask and shader suit you (see *The edges*)?
2. **Producer:** a house of the World maker is made of the same `Timber` as crushed beams underground, so its walls would look like a heap of beams. Could the maker mark those Blocks as *placed*? Then they look built, and nothing else changes. But marked Blocks are also safe from spreading evil and from a Popper: is that wanted?
3. **Producer:** Brick and Glass are Items that place Blocks, but have no `BlockKind` yet. I draw them all the same.
4. **Producer:** may a chest that was found look like one that a player made? I draw one chest, with a light in its gap until you have opened it.
5. **Art Director:** the danger colours of the three Mobs, and Hard stone, Cold iron and Old wall, which nobody has seen yet. They come first in group (a).
