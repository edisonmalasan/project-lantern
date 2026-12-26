# Pictures for the first evening in Unity

By the Artist, 2026-12-26, for [the feel World](../sandbox/first-playtest-world.md#key-from-blocktypecs-worldtextcs-and-trap-test-worldsmd). **Nothing here has run in Unity.** Plain coloured Blocks are decided for that evening. These pictures come beside them, one at a time, whenever somebody has an hour.

**In short:** of the 24 things in the World's key, 22 have a finished picture and 2 have none (Pin organ and Trip thread). Nothing new was painted or drawn for this page.

*Drawn* means made by our scripts, *painted* means cut out of a painting. Sizes are the picture's own, in Blocks. A picture may be a little larger than the Spots it stands on.

## Blocks and back walls

All drawn ones are in [look/step-1](../sandbox/look/step-1/README.md) at 80 pixels a Block. A large drawing covers 16 × 16 Blocks and repeats: a Block shows the part that belongs to its place.

| Key | Thing | Picture we have | File | Pixels |
|---|---|---|---|---|
| `d` | Meadow soil | **Painted** earth, repeats. No edge pictures | [earth-cuts.png](art/meadow-cuts/earth-cuts.png), 72.5 pixels a Block | 1160 × 1160 |
| `#` | Stone | Drawn, with edges. A painted one with moss is there too | `ground-stone.png`, `edge-stone.png` · [stone-cuts.png](art/meadow-cuts/stone-cuts.png) | 1280 × 1280 · 1160 × 1160 |
| `h` | Hard stone | Drawn, with edges | `ground-hard.png`, `edge-hard.png` | 1280 × 1280 |
| `s` | Silt | Drawn, with edges | `ground-silt.png`, `edge-silt.png` | 1280 × 1280 |
| `r` | Rubble | Drawn, with edges and 8 loose stones | `ground-rubble.png`, `edge-rubble.png`, `stone-large` in `ground.png` | 1280 × 1280 |
| `w` | House timber | Drawn: one cut piece in 3 looks, and a cap for the top | `built-timber`, `cap-timber` in `ground.png` | 80 × 80 each |
| `v` | Brass ore | Drawn, with edges | `ground-brass.png`, `edge-ore.png` | 1280 × 1280 |
| `i` | Cold iron ore | Drawn, with edges | `ground-cold-iron.png`, `edge-ore.png` | 1280 × 1280 |
| `E` | Frame | Drawn, with edges | `ground-frame.png`, `edge-frame.png` | 1280 × 1280 |
| `-` | Platform | Drawn: left, middle, right, alone | `platform-…` in `ground.png` | 80 × 40 each |
| – | Back wall, built timber | Drawn | `ground-wall-built.png` | 1280 × 1280 |
| – | Back wall, natural | Drawn, with a torn edge. One for all grounds | `ground-wall.png`, `edge-wall.png` | 1280 × 1280 |
| – | Dug cracks, aim frame, crumbs | Drawn | `crack-…` in `ground.png`, `aim-…` and `crumb-…` in `marks.png` | 80 × 80, 192 × 192, 40 × 40 |

**Every edge sheet is 1024 × 452** and has its mask beside it (`edge-stone-mask.png`). Without edges, a large drawing simply stops at the Block's straight side. That is good enough for the first evening.

## Things that stand there

Drawn ones are in `stands.png` (1600 × 2164, 160 pixels a Block). 0,0 is the middle of the foot.

| Key | Thing | Spots | Picture we have | Blocks |
|---|---|---|---|---|
| `T` + `o` | Oak with its hook | 1 × 5, hook in the 6th | **Painted**, the low oak: [oak-wood.png](art/meadow-cuts/oak-wood.png) and 5 leaves from [oak-cuts.png](art/meadow-repaint-1/oak-cuts.png) | about 7.7 × 6.1 |
| `o` | Hook alone | 1 × 1 | Drawn, **already in the game**: `hook` in `Drawn/signs` | 0.9 × 1.2 |
| `S` | Start | 1 × 2 | None needed: it is never seen | – |
| `L` | Lamp, and the lamp at the start | 1 × 1 | **Painted**, passed; drawn too: `lamp` and `lamp-light` | 0.7 × 1.1 |
| `D` | Door | 1 × 2 | Drawn: `door-shut`, `door-open` | 0.6 × 2, 1.1 × 2 |
| `A` | Table | 2 × 1 | Drawn: `table` | 2 × 0.9 |
| `C` | Chair | 1 × 1 | Drawn: `chair` | 0.8 × 1.2 |
| `c` | Chest | 1 × 1 | Drawn: `chest-1` shut, `-2` open, `-3` open and empty | 1.1 × 1.1 |
| `K` | Workbench | 2 × 1 | **Painted**, passed; drawn too: `workbench` | 2 × 1.1 |
| `B` | Bed | 2 × 1 | Drawn: `bed` | 2.1 × 1.1 |
| `P` | Pin organ | see [the numbers](../sandbox/step-3-numbers.md) | **None.** Plain colour is good enough for the first evening | – |
| `t` `:` | Trip thread | see the numbers | **None.** A plain thin line is good enough for the first evening | – |

## Not in the key, but asked for

| Thing | Picture we have | File |
|---|---|---|
| Sky, clouds, hills, hedges, mill | **Painted** parts. The sky is only a run of colours | [meadow-cuts](art/meadow-cuts) |
| Flowers, high grass, hazel, things in the earth | **Painted** parts | [meadow-cuts](art/meadow-cuts) |
| Scrap heap, whole and taken | **Painted**, passed; drawn too | `scrap-heap` in `stands.png` |
| Gulp and Crumb | **Painted**, cut and moving, passed | [gulp-crumb](art/gulp-crumb), [their moves](gulp-crumb-moves.md) |
| Players | Drawn, **already in the game** | `Resources/Figures` |
| Old Hush, the first boss | Drawn, **already in the game** | `Resources/Drawn/bell` |
| Icons for the quick bar | Drawn, 55 of them | `icons.png` in look/step-1, 72 × 72 each |

## The gaps

| Missing | For the first evening |
|---|---|
| Pin organ, its pins and their warning | Plain colour. The warning must still be seen before the pins fly |
| Trip thread, low and high | A thin plain line |
| Edges for Meadow soil | Straight sides. Our painted Meadow gets its edge from a script that Unity does not have |
| Turf on the soil | Plain green on top, or the 4 drawn `grass` tufts in `ground.png`. The painted turf is a script too, and waits for the measurement in Part A |
| Icon for Meadow soil, and for the Hammer | Its short name in words, as [the quick bar](../sandbox/first-world-ui.md) plans anyway |
| The painted hills in a World 200 wide | Plain sky colours. The hills were laid out for a view that moves 600 pixels. Further than that nobody has tried |
