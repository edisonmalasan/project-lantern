# The pictures of the first World: the list

Written 2026-12-24 by the Designer (AI) for [step 1](../../roadmap.md#step-1-in-tickets). **Nothing here is in the game yet.** What is drawn so far: all of group (a). The look was decided in [How Blocks look](../../look.md); sizes in Spots are those of [#59](https://github.com/edisonmalasan/project-lantern/issues/59). What is drawn may be a little larger than its Spots.

**Change [list.mjs](list.mjs), not the tables here.** `node docs/sandbox/look/step-1/list.mjs` writes them again, and `--check` says what is not drawn yet or has the wrong size.

<!-- count -->
| Group | Names | Pictures with all frames |
|---|---|---|
| (a) Large drawings | 13 | 13 |
| (a) Edge sheets | 9 | 468 |
| (a) Single pieces of ground | 26 | 64 |
| (b) What stands in the World | 48 | 82 |
| (c) Icons | 59 | 59 |
| (d) Six Mobs | 30 | 54 |
| (f) Weapons and tools in the hand | 33 | 50 |
| (g) Small signs | 6 | 14 |
| **All** | **224** | **804** |
<!-- /count -->

An edge sheet counts as one name and 52 small pictures, because one script makes all of them. So the four groups are about 150 different drawings. The look sheet guessed 68, without items, icons, Mobs and furniture.

## How they reach the game

- **Files:** PNGs in this folder, made by scripts, so that everything can be made again. Later somebody copies them to `game/Assets`, and Unity makes its own files beside them.
- **Sheets:** all but the large drawings lie together on sheets, `ground.png`, `marks.png`, `stands.png`, `icons.png`, `mobs.png` and one for each edge, each with a list `.json`. **That list has the form the game already reads** (`PictureSheet`, `Resources/Drawn`): name, place, size, and the point 0,0. A name with frames gets `-1`, `-2` and so on.
- **Pixels for one Block:** ground **80**, things and Mobs **160**. The camera shows 77 at 1920 x 1080, 103 at 2560 x 1440. The pictures so far had 60, which would be a little soft, so I draw the three finished drawings again at 80.
- **0,0**, the point a picture is placed by: *foot* is the middle of its lowest line, on the ground; *top* the middle of its upper line, where it hangs; *wall* the middle of the side at the wall; *corner* its lower left corner; *middle* its middle.
- **Two layers.** *Lit* gets darker with the World. *Own light* is laid over it at full strength, also in the dark: flames, eyes, aim frames, and all that warns of danger. So one lamp is `lamp`, and lit it is `lamp` with `lamp-light` on it.
- **How bright** a file is shown: [look.md, How bright a picture is shown](../../look.md#how-bright-a-picture-is-shown), the only place with the numbers. It starts from the pixel in the file. `scene.mjs` paints by it, and `node check-light.mjs` tests its example. The sheets painted before 24 December, 15:00, used other numbers. An Item on the ground is the same picture as in the bag.
- **Glows are not in the list:** a soft round light is one picture for all, which the game has.

## The scripts

| Script | Makes |
|---|---|
| [ground.mjs](ground.mjs) | The large drawings: `node docs/sandbox/look/step-1/ground.mjs`, or with names for only some |
| [edges.mjs](edges.mjs) | The edge sheets with their masks |
| [check-light.mjs](check-light.mjs) | Tests how scenes show a picture against look.md, and how much of each file turns white at a lamp |
| [pieces.mjs](pieces.mjs) | The single pieces: sheets `ground` and `marks`, and `stones.json` |
| [things.mjs](things.mjs) | How every single thing is painted: two tones, hair-thin lights, one uneven dark line round the whole |
| [stands.mjs](stands.mjs) | What stands in the World: sheet `stands`. The street, plants and houses are in [street.mjs](street.mjs) |
| [show.mjs](show.mjs) | The contact sheets, with [scene.mjs](scene.mjs), which puts the pictures together as the game will |
| [check.mjs](check.mjs) | Says whether the large drawings join themselves, and how large all files are |
| [small.mjs](small.mjs) | The small signs: sheet `small` |
| [canvas.mjs](canvas.mjs) | The paper and pens all of them use |

## (a) Ground

### The large drawings

Each lies fixed in the World and repeats. A Block shows the part that belongs to its place, so two neighbours are one body.

<!-- drawings -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `ground-stone` | Stone: boulders and broken masonry | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80 |
| `ground-silt` | Silt: long soft layers | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80 |
| `ground-rubble` | Rubble: small stones and grit. The large stones lie on top, one by one | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | New as a drawing |
| `ground-hard` | Hard stone: tall, closed, without joints. Not darker stone, another shape | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #46 | New look |
| `ground-brass` | Brass ore: bent scraps, packed | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #51 | Looks like today's vein. Repeats every 8 Blocks, so it is there twice each way |
| `ground-cold-iron` | Cold iron ore: straight needles, pale and dull | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #46 | New look. Told from brass by shape. Repeats every 8 |
| `ground-frame` | Old wall, which nobody can dig: large cut stones with iron clamps | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #50 | New look. Not in the brief, but the Belfry and the World's edge are made of it. Repeats every 8 |
| `ground-timber` | Natural timber: the crushed beams of a sunk house | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | Chosen look, drawn again at 80. The first World has none: its houses show `built-timber` |
| `ground-wall` | Natural back wall: folds, no joints, no pale line | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 | New as a drawing |
| `ground-wall-built` | Built back wall: plain boards that lie flat, darker and softer than the Blocks in front | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #38 #46 | For houses, the two small rooms and the Belfry. Repeats every 8. Its edges are straight, so it has no edge sheet |
| `ground-wall-stone` | Built back wall of stone: large smooth slabs, cool and quiet | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #59 | Repeats every 8. Its joints lie on the grid, so one Block alone looks finished. No edge sheet |
| `ground-wall-brick` | Built back wall of brick: small bricks in half-steps, nearly one tone | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #59 | As above. The smallest pattern of the four |
| `ground-wall-glass` | Built back wall of glass, a window: seen through, a thin lead frame for each Block, two tall panes | 16 x 16 | 1280 x 1280 | corner | 1 | lit | #59 | As above. Keep how clear each pixel is: see *How the window takes light* |
<!-- /drawings -->

![All of group (a) put together](ground-group.png)

![The four back walls that players build](walls.png)

### How the window takes light

A proposal for the Lead Programmer; tried only in the sheet above. `ground-wall-glass` is the one large drawing with clear pixels: about 0.1 in a pane, 0.9 to 1 in the lead.

1. Draw the view behind the World first, as through a torn hole: light in the World does not change it.
2. Lay the picture over it by its own clearness. Its colour takes light like every back wall (0.9), so without a lamp the lead and the shine go dark by themselves and nothing glows.
3. No soft shadow of the ground on the view, only on the lead and the tint.
4. For the rules of light, a Spot with this wall is a Spot without a wall: where the city is seen, daylight comes in there. For a room it is a wall.
5. Beside a torn hole the glass counts as a wall, so the torn edge belongs to its natural neighbour. The glass itself is never torn.

**Where two kinds meet,** the harder lies over the softer with a ragged edge, and a dark crack runs between them. From soft to hard: rubble, silt, timber, stone, brass ore, hard stone, cold iron ore, old wall.

![Natural timber beside silt, stone and what players build from it, lit and with no lamp near](timber-group.png)

**Natural timber** is not in the first World. A side of it is the ends of beams: straight, one of them standing back, and at some looks a single splinter. Never a row of points, which is the sign of a Slam. Built timber has pegs and even joints.

### The edges

**One Block is cut into four quarters.** Each quarter looks at three neighbours and is one of five things: outer corner, inner corner, side edge, level edge, or nothing, in the middle. That is 4 quarters x 4 cases, each in 3 looks, and 4 slopes: 52 pieces. Every piece is there twice, at the same place on two sheets: **`edge-stone-mask`** (white is ground: the large drawing shows through it) and **`edge-stone`**, the lines on it (pale line, chips, crumbs, which may stick out).

- So one large drawing works with any edge, and ore is only one more ground with an edge of its own.
- Tops stay within 0.05 of what is solid, sides within 0.12, as decided.
- **How the game puts them together:** one mesh for each Chunk with a small shader, not the Tilemap ([the Lead Programmer's answer](https://github.com/edisonmalasan/project-lantern/issues/38#issuecomment-8022055740), not tried yet). It asks for these:
  - A quarter is 40 x 40 pixels in the middle of a piece of 80 x 80. A slope is a whole Block, 80 x 80 in the middle of 120 x 120.
  - Where the ground goes on, the mask stays full for 2 pixels past the quarter. Only towards air may it stick out further.
  - 2 clear pixels between pieces at least. The clear pixels round a line have the line's colour.
  - All large drawings are 1280 x 1280. A half Block is the two lower quarters.
- Names: `tl`, `tr`, `bl`, `br` is the quarter (top left and so on), then the case (`outer` corner, `inner` corner, `side`, `level`), then the look 1 to 3: `tl-outer-1`. A slope has the name of the corner that is solid: `slope-bl`.
- Dark towards the inside, and shadow on the back wall, are not pictures. They come from how far a Block is from air, which the rules of light know.

<!-- edges -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `edge-stone` | Edge of stone: cornered, chips, unbroken pale line on tops | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-silt` | Edge of silt: round, crumbs, broken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-rubble` | Edge of rubble: round stones stick out, broken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-hard` | Edge of hard: straight, long facets, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-ore` | Edge of ore: the dark socket round any ore, unbroken pale line on tops | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-frame` | Edge of frame: dead straight, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #50 |  |
| `edge-wall` | Edge of wall: torn edge of the back wall, no pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-timber` | Edge of timber: straight, ends of beams stand back in steps, a splinter here and there, unbroken pale line | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
| `edge-soil` | Edge of soil: of the painted Meadow: a little round, dark line, crumbs and a thin root here and there, broken pale line on tops. Turf lies over it: `art/first-world/turf` | 1 x 1 | 80 x 80 | middle | 52 | lit | #38 #41 |  |
<!-- /edges -->

![Tops, slopes, steps and holes of each kind](edges.png)

**How a quarter finds its picture,** tried in [scene.mjs](scene.mjs), which made the sheet above from nothing but these files:

1. **It asks its three neighbours twice.** Once *against air*: is anything solid there? Once *against softer ground*: is something there that is as hard as this kind, or harder? (The order is above, under the large drawings.)
2. If both answers are the same, one drawing is enough: this kind, cut by the mask of that case.
3. If they differ, softer ground lies beside it. Then first the **softer** drawing, cut by the mask of the case *against air*, and on it **this** kind, cut by the mask of the case *against softer ground*. Without the first, small holes show between the two.
4. **Lines** only for the case *against air*. So no pale line runs between two kinds.
5. **The dark crack between two kinds is in the mask:** red (and green) says how much is ground, blue says the same without a dark rim. Where red is full and blue is not, darken the drawing by 0.8. Around ore the rim is broad: that is its socket. Whoever needs only the mask reads red.
6. **Beside a slope there is no inner corner:** if the neighbour at the side, or above or below, is a slope, use nothing there.
7. The torn edge of the back wall works the same way, where a wall Block meets one without a wall.
8. All nine sheets have the same places, so one list serves them all. Keep it so.
9. All lines are drawn after all ground.
10. The shadow on the back wall is how much ground lies round a place, blurred about a Block wide. Taking the distance to the nearest ground instead gives rays like a star.
11. Which of the three looks: by the place of the Block, never by chance, so that all PCs show the same.

### Single pieces

Those drawn at 160 pixels for a Block lie on the sheet `marks`, the others on `ground`. **For everything with 0,0 at the *corner*, that is the lower left corner of its Block**, also for a cap or a platform, which fill only the upper part of it.

**`stones.json`** says where the large stones of rubble lie in 16 x 16 Blocks: `x` and `y` of the middle in Blocks from the upper left of the drawing, y down, `r` how large, `picture` which of the eight. A stone is shown as long as all Blocks it lies on are rubble (0.06 may stick out at the sides).

<!-- pieces -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `built-stone` | Stone, built: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `built-timber` | Timber, built: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 | Also the walls of houses that stood there already |
| `built-hard` | Hard stone, built: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 |  |
| `built-brick` | Brick, built: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 #51 | Its kind of Block comes with #59 |
| `built-glass` | Glass, seen through, built: one cut piece, straight joints | 1 x 1 | 80 x 80 | corner | 3 | lit | #41 #51 | Its kind of Block comes with #59 |
| `cap-stone` | Stone: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 1 | lit | #41 |  |
| `cap-timber` | Timber: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 1 | lit | #41 |  |
| `cap-hard` | Hard stone: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 1 | lit | #41 |  |
| `cap-brick` | Brick: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 1 | lit | #41 |  |
| `cap-glass` | Glass, seen through: the pale cap on its top | 1 x 0.2 | 80 x 16 | corner | 1 | lit | #41 |  |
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
| `crumb` | Pieces that fly off: 1 to 3 stone, 4 to 6 splinters, 7 to 9 soft | 0.25 x 0.25 | 40 x 40 | middle | 9 | lit | #41 | Pale, so that the game can tint them: ore and glass use the first three |
| `trickle` | Dust under loose ground that is about to fall | 0.6 x 0.8 | 96 x 128 | top | 3 | lit | #41 |  |
| `glint` | Star on ore | 0.6 x 0.6 | 96 x 96 | middle | 1 | own light | #38 | The game turns it on and off |
| `grass` | Tufts on tops | 0.6 x 0.4 | 48 x 32 | foot | 4 | lit | #38 |  |
| `root` | Roots and threads that hang from ceilings | 0.4 x 0.8 | 32 x 64 | top | 3 | lit | #38 |  |
| `pebble` | Fallen crumbs on floors | 0.3 x 0.2 | 24 x 16 | foot | 3 | lit | #38 |  |
<!-- /pieces -->

The far city behind holes is there already (`Resources/Room`).

## (b) What stands in the World

- **All drawn.** [stands-group.png](stands-group.png) and [street-group.png](street-group.png) show them lit and with no lamp near, [three.png](three.png) three of them large, [sight.png](sight.png) what must be found quickly, for colour-blind eyes.
- **Teal is for the chest alone,** no stronger than now: it is the one thing a player should find first.
- **A picture whose name ends in `-light` lies over the plain one** at the same place and shines by itself. It holds only what shines, so the plain picture stays under it.
- **In the dark they have no colour of their own,** like silt and timber: the plain dark, not the blue-green one, or wood turns green.
- **A lamp that is out looks out,** also when another lamp shines on it.

<!-- stands -->
| Name | Shows | Spots | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|---|
| `chest` | Chest: shut, open, open and empty | 1 x 1 | 1.1 x 1.1 | 176 x 176 | foot | 3 | lit | #45 #51 #59 |  |
| `chest-light` | What shines out of its gap | 1 x 1 | 1.4 x 1.1 | 224 x 176 | foot | 1 | own light | #51 | Only on a found chest that you have not opened yet. Each player sees their own |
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
| `old-bed` | Old bed, its springs out: whole, and taken | 1 x 1 | 1.2 x 0.9 | 192 x 144 | foot | 2 | lit | #46 #51 #59 |  |
| `lampcap` | Lampcap, three shapes | 1 x 1 | 0.9 x 1 | 144 x 160 | foot | 3 | lit | #46 #59 |  |
| `lampcap-light` | Their light | 1 x 1 | 0.9 x 1 | 144 x 160 | foot | 3 | own light | #43 |  |
| `glowbud` | Glowbud: shut, open | 1 x 1 | 0.6 x 0.8 | 96 x 128 | foot | 2 | lit | #46 #59 |  |
| `flat-stone` | Flat stones in a dry stream | 1 x 1 | 0.9 x 0.3 | 144 x 48 | foot | 2 | lit | #46 #59 |  |
| `pipe-mouth` | Mouth of a drain pipe, out of the wall at the left | 1 x 1 | 1 x 1 | 160 x 160 | wall | 1 | lit | #46 #48 #59 |  |
| `buried-lamp` | The Street Lamp in its stone: the stone | 1 x 1 | 1 x 1 | 160 x 160 | corner | 1 | lit | #46 #53 |  |
| `buried-lamp-light` | Its lit head behind the cracks | 1 x 1 | 1 x 1 | 160 x 160 | corner | 1 | own light | #46 #53 |  |
| `house-window` | Window on the back wall of a house | - | 1.2 x 1.4 | 192 x 224 | middle | 1 | lit | #46 | A picture only: nothing to stand on |
| `house-window-light` | Somebody left the light on | - | 1.2 x 1.4 | 192 x 224 | middle | 1 | own light | #46 |  |
| `house-door-frame` | Frame round the open doorway, 2 high | - | 1.2 x 2.2 | 192 x 352 | foot | 1 | lit | #46 | A picture only |
| `house-eaves` | Eaves that hang under the edge of the roof: left end, middle, right end | - | 1 x 0.5 | 160 x 80 | top | 3 | lit | #46 | A picture only. The top of the roof stays exactly true |
| `practice-dummy` | Practice dummy: at rest, hit | 1 x 1 | 0.9 x 1.3 | 144 x 208 | foot | 2 | lit | #45 #59 |  |
| `dinner-bell` | Dinner bell on its stand: at rest, ringing | 1 x 1 | 0.8 x 1.1 | 128 x 176 | foot | 2 | lit | #45 #59 | Flat triangle, so nobody takes it for the boss |
| `popper` | Popper, standing | 1 x 1 | 0.6 x 0.7 | 96 x 112 | foot | 1 | lit | #51 #59 |  |
| `popper-light` | Popper, lit: its fuse grows shorter | 1 x 1 | 0.6 x 0.9 | 96 x 144 | foot | 3 | own light | #51 |  |
| `sign-quiet` | QUIET, PLEASE. The plate at the Belfry's door, without letters | - | 1.6 x 0.9 | 256 x 144 | middle | 1 | lit | #50 | The game writes the text, for other languages |
| `forge-3` | Forge 3: the same stove, grown. A bell of bronze stands on its head as the melting pot, in a yoke of brass | 2 x 2 | 2.1 x 2.2 | 336 x 352 | foot | 1 | lit | #95 | Drawn, to be painted |
| `forge-3-light` | Its fire, paler and hotter | 2 x 2 | 2.1 x 2.2 | 336 x 352 | foot | 3 | own light | #95 | Drawn, to be painted |
<!-- /stands -->

`Start` is never seen. The Belfry itself is the arena we have, with the old wall round it.

## (c) Icons

Each is **72 x 72 pixels**, shown at 36: exactly the free circle of the [Rarity frames](../rarities.png). **All drawn:** [icons-group.png](icons-group.png). Script: [icons.mjs](icons.mjs). In the bag they are shown as they are in the file; lying on the ground the game lights them like everything *lit*. They are drawn anew and larger in their parts, not made smaller from the pictures above. The same icon lies on the ground as a dropped thing, 0.5 of a Block large, so there are no other pictures for that.

<!-- icons -->
| Name | In the code | Ticket | Name | In the code | Ticket |
|---|---|---|---|---|---|
| `stone` | Stone = 1 | #44 | `door` | Door = 31 | #44 |
| `rubble` | Rubble = 2 | #44 | `table` | Table = 32 | #44 |
| `silt` | Silt = 3 | #44 | `chair` | Chair = 33 | #44 |
| `timber` | Timber = 4 | #44 | `bed` | Bed = 34 | #44 |
| `brass-ore` | BrassOre = 5 | #44 | `practice-dummy` | PracticeDummy = 35 | #44 |
| `lamp` | Lamp = 6 | #44 | `forge-2` | Forge2 = 36 | #44 |
| `stray-hand` | StrayHand = 7 | #44 | `brass-bar` | BrassBar = 37 | #44 |
| `hard-stone` | HardStone = 8 | #44 | `glass` | Glass = 38 | #44 |
| `cold-iron-ore` | ColdIronOre = 9 | #44 | `brick` | Brick = 39 | #44 |
| `flat-stone` | FlatStone = 10 | #44 | `hook` | Hook = 40 | #44 |
| `candle-wax` | CandleWax = 11 | #44 | `lamp-post` | LampPost = 41 | #44 |
| `bed-spring` | BedSpring = 12 | #44 | `paper-lantern` | PaperLantern = 42 | #44 |
| `lamp-oil` | LampOil = 13 | #44 | `pearl-lamp` | PearlLamp = 43 | #44 |
| `lampcap` | Lampcap = 14 | #44 | `snipper-axe` | SnipperAxe = 44 | #44 |
| `scrap` | Scrap = 15 | #44 | `snipper-hammer` | SnipperHammer = 45 | #44 |
| `snipper-iron` | SnipperIron = 16 | #44 | `rope-shot` | RopeShot = 46 | #44 |
| `lead-pipe` | LeadPipe = 17 | #44 | `bell-pick` | BellPick = 47 | #44 |
| `silt-pearl` | SiltPearl = 18 | #44 | `popper` | Popper = 48 | #44 |
| `paper-wing` | PaperWing = 19 | #44 | `dinner-bell` | DinnerBell = 49 | #44 |
| `button` | Button = 20 | #44 | `scrap-pick` | ScrapPick = 50 | #44 |
| `felt` | Felt = 21 | #44 | `axe` | Axe = 51 | #44 |
| `thread-wax` | ThreadWax = 22 | #44 | `street-lamp` | StreetLamp, no number yet | #44 #53 |
| `bell-bronze` | BellBronze = 23 | #44 | `low-note` | LowNote, no number yet | #44 #53 |
| `workbench` | Workbench = 24 | #44 | `grumpy-box` | GrumpyBox, no number yet | #44 #54 |
| `platform` | Platform = 25 | #44 | `doorknocker` | Doorknocker, no number yet | #44 #54 |
| `springbow` | Springbow = 26 | #44 | `meadow-soil` | MeadowSoil = 67 | #95 |
| `pocket-candle` | PocketCandle = 27 | #44 | `hammer` | Hammer = 89 | #95 |
| `walking-kettle` | WalkingKettle = 28 | #44 | `forge-3` | Forge3 = 147 | #95 |
| `nine-skips` | NineSkips = 29 | #44 | `cold-iron-bar` | ColdIronBar = 148 | #95 |
| `chest` | Chest = 30 | #44 | | | |
<!-- /icons -->

**Named in [the words of step 1](../../words-step-1.md), but no Item yet,** so not drawn: Glowbud, Siltweed, Seed, Keepsake, Clapper leather, Hammer.

## (d) The six Mobs of step 1

Parts that the game turns and moves, like the Lantern Spirits, instead of whole pictures for each moment. The contact sheets, [mobs-group.png](mobs-group.png) for the first three (PASS) and [mobs-52.png](mobs-52.png) for the second three (PASS; after it the Moth Lamp was made a tenth smaller, so that it fits through a tunnel 2 high), show all poses put together, and [poses.json](poses.json) says how each part lies in them: x and y in Blocks, y down, from the ground under the middle of the Mob (for the Downpipe from the middle of its pipe, where the wall ends), and `turn` in degrees, clockwise. Parts further down the list lie in front. All look to the right. A Lantern Spirit is 1.2 (Wick) to 1.5 Blocks (Reed) high in our pictures. No sheet gives sizes for these three, so these are mine: Trundler 1.7 x 1.3, Wick Snipper 0.9 x 1.7, Downpipe 1 x 1 at the head. `node check-mobs.mjs` tests that no Mob is drawn more than 0.2 beyond its body in [mob-numbers.md](../../mob-numbers.md), while it stands or walks. The Silt Diver and the Downpipe hide then, so they are measured at rest.

<!-- mobs -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `trundler-body` | Trundler: the cart, with its handles as arms | 1.7 x 1.1 | 272 x 176 | middle | 1 | lit | #48 |  |
| `trundler-wheel` | Wheel with felt | 0.6 x 0.6 | 96 x 96 | middle | 1 | lit | #48 | Two of them; the game turns them |
| `trundler-lamp` | Its lamp eye: usual, narrow (warning, attack), swirl (stunned), half shut (rest) | 0.5 x 0.5 | 80 x 80 | middle | 4 | own light | #48 |  |
| `trundler-danger` | The front that will hurt: red, three long bent teeth on a bar | 0.9 x 1.1 | 144 x 176 | middle | 1 | own light | #48 | It lies on the cart and behind its lamp |
| `snipper-blade` | Wick Snipper: one blade, with its point down. The other is its mirror picture | 0.5 x 1.4 | 80 x 224 | rivet hole | 1 | lit | #48 | 0,0 is the hole of the rivet, 0.4 from the top: the game turns it there |
| `snipper-rivet` | The rivet, with its eye: usual, narrow, half shut | 0.4 x 0.4 | 64 x 64 | middle | 3 | own light | #48 |  |
| `snipper-grip` | Handle ring | 0.5 x 0.6 | 80 x 96 | middle | 1 | lit | #48 |  |
| `snipper-danger` | The cutting edge that will hurt: pink, one long smooth clock hand, point forward | 0.3 x 1 | 48 x 160 | round end | 1 | own light | #48 | 0,0 is its round end, 0.12 from the top. It lies along the blade that cuts |
| `downpipe-head` | Downpipe: the elbow with its mouth: usual, swollen (warning), spitting, dripping (rest) | 1 x 1 | 160 x 160 | middle | 4 | lit | #48 |  |
| `downpipe-eye` | Its lamp eye: usual, narrow, half shut | 0.4 x 0.4 | 64 x 64 | middle | 3 | own light | #48 |  |
| `downpipe-neck` | One piece of its neck, and the last one, which comes out of the dark | 0.6 x 0.5 | 96 x 80 | middle | 2 | lit | #48 | The first is repeated as far as it leans out, the last is there once, at the wall |
| `downpipe-danger` | The rim that will hurt: violet, closed, with short minute marks | 0.7 x 0.7 | 112 x 112 | middle | 1 | own light | #48 |  |
| `water-ball` | The ball it spits: violet closed rim with minute marks, dark violet inside | 1 x 1 | 160 x 160 | middle | 2 | own light | #48 |  |
| `water-splash` | The ball breaks | 1.4 x 0.8 | 224 x 128 | foot | 3 | lit | #48 | 0,0 lies on what it hit |
| `diver-helmet` | Silt Diver: its round brass helmet | 1.2 x 1.2 | 192 x 192 | middle | 1 | lit | #52 |  |
| `diver-hand` | One spade hand, its edge down. The other is its mirror picture | 0.5 x 0.9 | 80 x 144 | round end | 1 | lit | #52 | 0,0 is the shoulder, 0.12 from the top |
| `diver-eye` | Its front window with the eye: usual, narrow, half shut | 0.5 x 0.5 | 80 x 80 | middle | 3 | own light | #52 |  |
| `diver-bubble` | Bubbles that break through the silt | 0.6 x 0.4 | 96 x 64 | foot | 3 | lit | #52 |  |
| `diver-danger` | The spot where it bursts up: red, five teeth out of the ground, as wide as it hurts | 2.2 x 1.1 | 352 x 176 | foot | 1 | own light | #52 | In the attack it rises with the Diver, round its collar |
| `moth-body` | Moth Lamp: its long coat | 0.7 x 1.7 | 112 x 272 | foot | 1 | lit | #52 | It floats 0.1 over the ground, its shoes hang |
| `moth-shade` | Its fringed lampshade | 1.2 x 0.8 | 192 x 128 | middle | 1 | lit | #52 |  |
| `moth-shade-light` | The eye under its shade: usual, narrow, half shut | 0.4 x 0.4 | 64 x 64 | middle | 3 | own light | #52 |  |
| `moth` | One paper moth, two beats of its wings | 0.4 x 0.4 | 64 x 64 | middle | 2 | lit | #52 |  |
| `moth-danger` | The same in the fan: in a closed violet rim with minute marks | 0.5 x 0.5 | 80 x 80 | middle | 2 | own light | #52 |  |
| `thief-body` | Button Thief: a hunched sack, sewn shut with buttons, its neck like a hood | 1.2 x 1.2 | 192 x 192 | middle | 1 | lit | #52 |  |
| `thief-leg` | One spindle leg, its knee bent, with its shoe | 0.5 x 0.8 | 80 x 128 | round end | 1 | lit | #52 |  |
| `thief-arm` | Its arm, with long fingers | 0.3 x 0.8 | 48 x 128 | round end | 1 | lit | #52 |  |
| `thief-eye` | Its button eyes: usual, narrow, shut | 0.6 x 0.4 | 96 x 64 | middle | 3 | own light | #52 |  |
| `thief-luggage` | Frozen in your Light, pretending to be luggage | 1.2 x 1 | 192 x 160 | foot | 1 | lit | #52 |  |
| `thief-danger` | The hand that will grab: pink, a bent clock hand | 0.4 x 0.9 | 64 x 144 | round end | 1 | own light | #52 | It lies along the arm, 0.4 from the shoulder |
<!-- /mobs -->

<!-- poses -->
| Mob | Usual | Warning | Attack | Rest |
|---|---|---|---|---|
| Trundler | rolls | leans back 25 degrees and shakes, 0.6 s | tips forward, lamp narrow, 8 Blocks | pants, 1.2 s; on its back wheel after a wall, 2.4 s |
| Wick Snipper | stands on its points and hops | opens wide, 0.5 s | snaps forward shut, 3 Blocks | stuck in the ground by one point, 1.0 s |
| Downpipe | only an eye in the pipe's mouth | comes out and swells, 0.7 s | spits | hangs half out and drips, 1.8 s |
| Silt Diver | swims under silt: only a line of bubbles | the bubbles stop, 0.8 s; the spot shakes | bursts up, the teeth round its collar | sits on the silt, 1.5 s |
| Moth Lamp | drifts, moths round its shade | tilts its shade, 0.6 s | pours out moths in a fan | its shade is empty, its eye half shut, 2.0 s |
| Button Thief | sneaks | giggles and lifts its arm, 0.8 s | grabs | runs; in your Light it is luggage |
<!-- /poses -->

**Danger colours follow the boss,** so that a player learns them once. The Art Director made it a rule for all later Mobs too. **The shape must say it, not the colour:** with one kind of colour blindness (tritan) red and pink look nearly the same, and pink and orange as well.

| Danger | Colour | Shape | Here |
|---|---|---|---|
| Runs along the ground, or falls | red | teeth | Trundler |
| A body or a blade crosses the air | pink | a clock hand that points the way | Wick Snipper |
| Let go from a point, and flies on its own | violet | minute marks. No gap in the rim: on a Toll a gap means "go through here" | the Downpipe's ball |
| Holds you | orange | diamond, thorns | none of these three |

- All keep the dark edge and the pale line, in own light. They show only from the start of the warning to the end of the attack, never at rest or stunned.
- Eyes have the colour of the Bell's eyes, small, with a hard edge and no wide glow. Never cyan or a danger colour.
- The contact sheet also shows all three attacking side by side, unlit, at 77 pixels a Block: in colour, in grey, and as somebody with tritan sees them.

## (e) The view behind the World

By [look.md, The view behind](../../look.md#the-view-behind), for #60. `node view.mjs` paints all of it and writes [view.json](view.json): how much each layer follows, how wide and high it is, how many pixels a Block has, and `below`, how many Blocks of the picture lie under the height of the street. `node check-view.mjs` measures the seams, level edges, lightness and reserved colours. The sheets: [view-day.png](view-day.png), the Bright, and [view-dim.png](view-dim.png), the Dim, on one whole screen; [view-clock.png](view-clock.png), the clock behind a platform, high up; [view-cave.png](view-cave.png), the far cave through two torn holes.

In the Dim the clock's face keeps 0.36 of its light, as look.md says; `node check-view.mjs 1` shows what fails at full light.

| Picture | Shows | State |
|---|---|---|
| `view-sky` | A colour run, dark above | PASS |
| `view-mist` | A soft strip, clear above, full below. The game lays it four times: 4.5, 4, 3.5 and 1.9 above the street, with a strength of 0.5, 0.45, 0.5 and 0.6 | PASS |
| `view-city-far` | Thin pale towers | PASS |
| `view-city` | Towers in groups, with low gaps between them for the clock and the wave | PASS |
| `view-city-lights` | Its lit windows, alone. Never dimmed | PASS |
| `view-roofs` | Houses close by: gables, steep roofs, turrets, chimneys | PASS |
| `view-clock-tower`, `view-clock-hands`, `view-wave` | The great clock and the standing wave. The hands turn round the middle of the face, 7.5 above the street; `parts` in view.json says where each hand's own turning point is | PASS |
| `view-cave-far`, `view-cave-near` | Older halls under the city, seen through holes: slim pillars through the whole height, pointed arches at uneven heights, some broken. They join themselves sideways and up and down, and are laid from row 40 | PASS |

## (f) Weapons and tools in the hand

For #41, #49, #51, #53, #54 and #56. The sheet is `hand`; seen in use: [hand-group.png](hand-group.png). **All its names PASS.** The last to come was `kettle-eyes`, two pale dots that shine by themselves, so that you find your Kettle in the dark. The game always shows them with it, also while it whistles.

- **How a held thing lies:** as today's blade: it points to the right, 0,0 is the hand, the edge that hits first is below. The game puts it where the blade is now, and the figures' moves turn it. What stays upright (candle, door knocker) is only moved, not turned.
- **`holds.json`** says how each thing is carried while nobody strikes, and which parts belong to it. The angles count as `weapon` does in `lantern-motion.js`: 0 down, 90 ahead, 180 up. Today's 58 would push the long ones into the ground.
- **Length comes from the reach** in [first-weapons.md](../../first-weapons.md), measured from the body; the hand is about 0.4 before it. A Stray Hand is 1.15 long from the hand, a Street Lamp 2.35. What is seen is never longer than what hits.
- **How bright:** what is held, thrown or shot by a player is shown as its file is, wherever it is, because whoever holds it shines on it. What stands in the World by itself (planted Street Lamp, Grumpy Box, Walking Kettle, dust) takes the light of its place, as all other things do.
- **Flames** are two pictures: behind, `...-edge`, white, which the game multiplies with the player's colour; before it the pale flame. So no flame ever gets a danger's colour.
- **The Street Lamp's lamp** hangs by its ring and swings late. Planted, its bent end is 2.8 high; the glowing hook that all hooks have goes at 2.6.
- **The Grumpy Box** stands before its spring and fist. While its tune plays the game turns the crank and shakes the box.

<!-- hand -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `hand-scrap-pick` | Scrap pick | 1.1 x 1 | 176 x 160 | hand | 1 | lit | #41 | 0,0 is 0.24 from the left, 0.5 from the top |
| `hand-bell-pick` | Bell pick | 1.1 x 1 | 176 x 160 | hand | 1 | lit | #41 #51 | 0,0 is 0.24 from the left, 0.5 from the top |
| `hand-axe` | Axe | 1.2 x 0.7 | 192 x 112 | hand | 1 | lit | #41 | 0,0 is 0.24 from the left, 0.24 from the top |
| `hand-snipper-axe` | Snipper axe | 1.2 x 0.9 | 192 x 144 | hand | 1 | lit | #51 | 0,0 is 0.24 from the left, 0.4 from the top |
| `hand-snipper-hammer` | Snipper hammer | 1.1 x 0.8 | 176 x 128 | hand | 1 | lit | #51 | 0,0 is 0.24 from the left, 0.4 from the top |
| `hand-stray-hand` | Stray Hand: the hand of a large clock | 1.55 x 0.4 | 248 x 64 | hand | 1 | lit | #49 | 0,0 is 0.34 from the left, 0.2 from the top |
| `stray-hand-outline` | The pale outline on the third hit | 1.55 x 0.4 | 248 x 64 | hand | 1 | own light | #49 | 0,0 is 0.34 from the left, 0.2 from the top |
| `hand-springbow` | Springbow: loose, then after each of its three clicks | 1.05 x 1.1 | 168 x 176 | hand | 4 | lit | #49 | 0,0 is 0.33 from the left, 0.55 from the top |
| `bolt` | Its bolt | 0.7 x 0.25 | 112 x 40 | middle | 1 | lit | #49 | Points to the right. Also stuck in a Block for 3 s |
| `bolt-rope` | Rope shot | 0.8 x 0.6 | 128 x 96 | middle | 1 | lit | #49 #51 |  |
| `hand-pocket-candle` | Pocket Candle, without its flame | 0.7 x 0.5 | 112 x 80 | hand | 1 | lit | #49 | 0,0 is 0.14 from the left, 0.34 from the top. Stays upright |
| `candle-flame` | Its flame: on the candle, in the air, on a Block | 0.3 x 0.45 | 48 x 72 | foot | 3 | own light | #49 |  |
| `candle-flame-edge` | Its edge | 0.3 x 0.45 | 48 x 72 | foot | 3 | own light | #49 | Lies behind its pale one, in the player's colour: the game multiplies |
| `candle-big` | Its Big Spark, as big as you are | 1.2 x 1.5 | 192 x 240 | middle | 2 | own light | #49 |  |
| `candle-big-edge` | Its edge | 1.2 x 1.5 | 192 x 240 | middle | 2 | own light | #49 | Lies behind its pale one, in the player's colour: the game multiplies |
| `hand-street-lamp` | Street Lamp: the post, also as it stands in the ground | 3.1 x 0.7 | 496 x 112 | hand | 1 | lit | #53 | 0,0 is 0.65 from the left, 0.2 from the top. Planted: turned a quarter to the left, its foot 0.1 in the ground |
| `hand-street-lamp-head` | Its lamp, which hangs from the bent end and swings late | 0.5 x 0.65 | 80 x 104 | top | 1 | lit | #53 | 0,0 is the ring it hangs by, 0.06 from the top |
| `hand-street-lamp-light` | The light in it | 0.5 x 0.65 | 80 x 104 | top | 1 | own light | #53 |  |
| `nine-skips-stone` | Nine Skips: the stone, with 0, 1, 2 and 3 rings | 0.55 x 0.4 | 88 x 64 | middle | 4 | lit | #53 | One ring more after skip 3, 6 and 9; the number stands beside it |
| `hand-low-note` | Low Note: tuning fork | 1.45 x 0.4 | 232 x 64 | hand | 1 | lit | #53 | 0,0 is 0.3 from the left, 0.2 from the top |
| `low-note-dust` | Dust that jumps along its line | 0.5 x 0.45 | 80 x 72 | foot | 3 | lit | #53 |  |
| `hand-baton` | The baton of Flock | 0.95 x 0.2 | 152 x 32 | hand | 1 | lit | #54 | 0,0 is 0.16 from the left, 0.1 from the top |
| `grumpy-box-stand` | Grumpy Box: waits, open, sulks | 1.1 x 1.5 | 176 x 240 | foot | 3 | lit | #54 | Its lid is 1 high: that is where you stand |
| `grumpy-box-crank` | Its crank: it turns while the tune plays | 0.4 x 0.4 | 64 x 64 | middle | 1 | lit | #54 | On its right side, 0.45 high |
| `grumpy-box-fist` | Its fist, to the right | 0.6 x 0.6 | 96 x 96 | wrist | 1 | lit | #54 | 0,0 is the wrist, 0.08 from the left. Fist and spring lie behind the box |
| `grumpy-box-spring` | One piece of its spring | 0.3 x 0.3 | 48 x 48 | middle | 1 | lit | #54 | Repeated; pressed together or pulled apart by its length |
| `hand-doorknocker` | Doorknocker: the face, on the fist | 0.45 x 0.6 | 72 x 96 | hand | 1 | lit | #54 | 0,0 is 0.12 from the left, 0.32 from the top. Stays upright |
| `hand-doorknocker-ring` | Its ring: hangs, and flies forward with each knock | 0.5 x 0.55 | 80 x 88 | top | 1 | lit | #54 | 0,0 is its joint in the mouth, 0.07 from the top |
| `door-of-light` | The door it opens in its target | 0.5 x 1 | 80 x 160 | middle | 1 | own light | #54 |  |
| `kettle` | Walking Kettle: usual, whistling | 1 x 1 | 160 x 160 | middle | 2 | lit | #56 |  |
| `kettle-leg` | One leg | 0.3 x 0.45 | 48 x 72 | top | 1 | lit | #56 | 0,0 is the hip, 0.05 from the top |
| `kettle-eyes` | Its two eyes, pale and round, so that you find your Helper in the dark | 0.5 x 0.4 | 80 x 64 | middle | 1 | own light | #56 | On the kettle, with the same 0,0 and the same turn |
| `hand-hammer` | Hammer | 1.1 x 0.8 | 176 x 128 | hand | 1 | lit | #95 | 0,0 is 0.24 from the left, 0.4 from the top |
<!-- /hand -->

## (g) Small signs

![Every small sign where it is used, with no lamp near, without colour, and twice as large](small-group.png)

Made by [small.mjs](small.mjs), sheet `small`. All shine by themselves, so that they are the same in the dark.

- **The shape says it, never the colour alone.** The third row of the picture has no colour.
- **Pings have five pictures, not four:** a short press says "Here" and needs one too. A round sign on a line as straight as a plumb line, whose small point stands on what is meant. Not the pin of a phone's map. In a boss fight the game draws it half as large, and always behind warnings.
- **Marks of the Rarities** are their frames with fewer and deeper parts, because here they are only 23 pixels wide: two gaps and nothing in the middle, three gaps round a dot, a cog, a star, and a ring with a mark on top. Still has none.
- **The arrow** has room for the friend's lamp from the health display, 0.3 high. The game turns the arrow, never the lamp.

<!-- signs -->
| Name | Shows | Drawn, Blocks | Pixels | 0,0 | Frames | Layer | Ticket | Note |
|---|---|---|---|---|---|---|---|---|
| `sign-burning` | Burning: a flame with two tongues | 0.5 x 0.5 | 80 x 80 | middle | 1 | own light | #49 | White on a dark disc, shown 36 wide in the health display. The ring that runs out is the game's, in the free rim |
| `sign-open` | Open: a small open door | 0.5 x 0.5 | 80 x 80 | middle | 1 | own light | #54 | White on a dark disc, shown 36 wide in the health display. The ring that runs out is the game's, in the free rim |
| `thread-on-mob` | Where the thread holds a Mob: a knot of it | 0.5 x 0.5 | 80 x 80 | middle | 1 | own light | #48 | In the thread's own colour. It turns with the thread, which comes from the left |
| `ping` | Ping: here (a short press), Come, Wait, Help, Look | 0.7 x 0.8 | 112 x 128 | foot | 5 | own light | #55 | 0,0 is its tip, on the thing meant. The game writes the word beside it, with the lamp of whoever pings |
| `friend-arrow` | Arrow to a friend, at the edge of the screen | 0.7 x 0.7 | 112 x 112 | middle | 1 | own light | #55 | Points to the right; the game turns it and lays the friend's lamp, upright, in its middle |
| `rarity-mark` | On a dropped thing, where the frame is too small: Ticking, Chiming, Striking, Midnight, Thirteenth | 0.3 x 0.3 | 48 x 48 | middle | 5 | own light | #51 | Still has none: it just lies there |
<!-- /signs -->

## Not in this list

Old Hush, both Lantern Spirits, hooks, thread and the display are in the game. Tallow and Glim, the other two of the four lamps, are drawn in the design system but have no parts in the game yet.

## Answered

1. **Lead Programmer:** quarters, mask and shader suit. What they ask for stands under *The edges*.
2. **Producer:** walls of houses that stood there already become a kind of their own, "house timber". It gives Timber and behaves as natural ground, and shows `built-timber`.
3. **Producer:** Brick and Glass are drawn now; their kinds of Block come with #59.
4. **Producer:** one chest, found or made. The light in its gap is only on a found one that you have not opened yet, and each player sees their own.
5. **Art Director:** the danger colours of the three Mobs, as they stand above. Fewer caps and crumbs, a built back wall, and dressing for houses. A fixed hook high in a chamber hangs on `hanging-chain` from `Drawn/room`, which the game has.

## Open

**Art Director:** all 213 names of step 1 have their PASS. The three built back walls of stone, brick and glass (#59) are new, in [walls.png](walls.png), and wait for theirs. The last ones are in [again.png](again.png) and [timber-group.png](timber-group.png). They were judged as still pictures; none has been seen in the running game yet.

**Next:** nothing. Every name on the list is drawn; what comes back is drawn again.
