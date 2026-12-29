# Pictures for the first evening in Unity

By the Artist, 2026-12-26, for [the feel World](../sandbox/first-playtest-world.md#key-from-blocktypecs-worldtextcs-and-trap-test-worldsmd). **Nothing here has run in Unity.** Plain coloured Blocks are decided for that evening. These pictures come beside them, one at a time, whenever somebody has an hour.

**In short:** the World's key with its two back walls names 24 things. **23 have a finished picture,** and the Start needs none. The Pin organ, the Trip thread, and the edges and turf of the soil are drawn since then.

## Which pictures first

**The rule (Art Director): never drawn and painted things in one view.** So [first-world.json](art/first-world/first-world.json) says for every file and part in which `pass` it is taken. Nobody has to choose.

| Pass | What | Files to copy |
|---|---|---|
| 0 | The first evening: plain Blocks, from [plain-blocks.json](plain-blocks.json) | none |
| **1** | **The first pictures: all drawn.** Only Meadow soil is painted, for it has no drawn one, and its drawn edges and turf were made for it. The oak stays plain | 34 |
| 2 | The painted Meadow with oak, moss stone, flowers, hazel, hills, Gulp, Hill Ram, Crowcoat, Dandelion Owlet, Crumb and Crumb's stall, lamp, Workbench, Scrap heap, Forge 3 and 14 bag icons | 21 more |

![Every thing at true size, taken from its file](pictures/first-world-sheets.png)

![What was drawn last, at true size](pictures/first-world-new.png)

**For the programmer:** [first-world.json](art/first-world/first-world.json) is the whole list. [How to read it](#the-list-for-the-programmer) is below. [unity-pictures.md](unity-pictures.md) has the settings of each file: pixels a unit, wrap, compression, sorting order.

*Drawn* means made by our scripts, *painted* means cut out of a painting. Sizes are the picture's own, in Blocks. A picture may be a little larger than the Spots it stands on.

## Blocks and back walls

All drawn ones are in [look/step-1](../sandbox/look/step-1/README.md) at 80 pixels a Block. A large drawing covers 16 × 16 Blocks and repeats: a Block shows the part that belongs to its place.

| Key | Thing | Picture we have | File | Pixels |
|---|---|---|---|---|
| `d` | Meadow soil | **Painted** earth, repeats. Edges and turf drawn: [how they go together](turf.md) | [earth-cuts.png](art/meadow-cuts/earth-cuts.png), 72.5 pixels a Block. `edge-soil.png`, [turf.png](art/first-world/turf.png) | 1160 × 1160 |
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
| – | Pick, axe and hammer in the hand | Drawn. [How they are swung](dig-and-place.md) | `hand-…` in `hand.png` in look/step-1 | 160 a Block |

**Every edge sheet is 1024 × 452** and has its mask beside it (`edge-stone-mask.png`). Without edges, a large drawing simply stops at the Block's straight side. That is good enough for the first evening.

## Things that stand there

Drawn ones are in `stands.png` (1600 × 2520, 160 pixels a Block). 0,0 is the middle of the foot.

| Key | Thing | Spots | Picture we have | Blocks |
|---|---|---|---|---|
| `T` + `o` | Oak with its hook, one that can be felled | 1 × 5, hook in the 6th | **Painted**, pass 2, the low oak: [oak-wood.png](art/meadow-cuts/oak-wood.png) and 5 leaves from [oak-cuts.png](art/meadow-repaint-1/oak-cuts.png) | 8.2 × 6.1, roots 4.4 wide |
| – | Oak of a made World: its hook counts | the hook's Spot | **Painted**, pass 2: `swing-1`, `swing-2` in [oak-swing-wood.png](art/meadow-cuts/oak-swing-wood.png). [Placed by the hook](painted-meadow.md), [picture](pictures/oaks-with-hooks.png) | foot of the trunk 3.7 and 3.8 aside |
| `o` | Hook alone | 1 × 1 | Drawn, **already in the game**: `hook` in `Drawn/signs` | 0.9 × 1.2 |
| `S` | Start | 1 × 2 | None needed: it is never seen | – |
| `L` | Lamp, and the lamp at the start | 1 × 1 | Drawn: `lamp`, `lamp-light`. Painted for pass 2, in [objects.png](art/first-world/objects.png) | 0.7 × 1.1 |
| `D` | Door | 1 × 2 | Drawn: `door-shut`, `door-open` | 0.6 × 2, 1.1 × 2 |
| `A` | Table | 2 × 1 | Drawn: `table` | 2 × 0.9 |
| `C` | Chair | 1 × 1 | Drawn: `chair` | 0.8 × 1.2 |
| `c` | Chest | 1 × 1 | Drawn: `chest-1` shut, `-2` open, `-3` open and empty | 1.1 × 1.1 |
| `K` | Workbench | 2 × 1 | Drawn: `workbench`. Painted for pass 2 | 2 × 1.1 |
| `B` | Bed | 2 × 1 | Drawn: `bed` | 2.1 × 1.1 |
| `P` | Pin organ and its pins | see [the numbers](../sandbox/step-3-numbers.md) | Drawn, with its warning: [traps.png](art/first-world/traps.png), [how the parts go together](traps.md) | 1.4 × 1.5, muzzles and air for the lid with it |
| `t` `:` | Trip thread | see the numbers | Drawn: stake, nail and line in traps.png, level and upright | the line 1 to 16 long |

## Not in the key, but asked for

| Thing | Picture we have | File |
|---|---|---|
| Sky, clouds, hills, hedges, mill | **Painted** parts. The sky is only a run of colours | [meadow-cuts](art/meadow-cuts) |
| Flowers, high grass, hazel, things in the earth | **Painted** parts | [meadow-cuts](art/meadow-cuts) |
| Scrap heap, whole and taken | Drawn: whole `-1`, taken `-2`. Painted for pass 2 | `scrap-heap-1`, `-2` in `stands.png` |
| Forge 2 and Forge 3 | Both drawn in pass 1. [Painted Forge 3](painted-meadow.md#6-forge-3) in pass 2 | 2 × 2 Spots. Use the stove and one matching `-light-1` to `-3` from the same sheet. [Comparison](pictures/forge-3.png) |
| Gulp and Crumb | **Painted**, cut and moving, passed | [gulp-crumb](art/gulp-crumb), [their moves](gulp-crumb-moves.md) |
| Hill Ram | **Painted**, pass 2, 24 parts and ten moves | [sheet](art/hill-ram/hill-ram.png), [how it moves](hill-ram-parts.md) |
| Crowcoat | **Painted**, pass 2, nine parts and nine moves | [sheet](art/crowcoat/crowcoat.png), [how it moves](meadow-mob-moves.md#crowcoat) |
| Dandelion Owlet | **Painted**, pass 2, ten parts and thirteen moves including the day bud | [sheet](art/dandelion-owlet/dandelion-owlet.png), [how it moves](meadow-mob-moves.md#dandelion-owlet) |
| Crumb's stall | **Painted**, pass 2: back, front, roof, lamp and flame. [Put together by the list](pictures/first-world-stall.png) | [stall.png](art/first-world/stall.png), 2.9 wide, 3.3 with its roof |
| Players | Drawn, **already in the game** | `Resources/Figures` |
| Old Hush, the first boss | Drawn, **already in the game** | `Resources/Drawn/bell` |
| Icons for the quick bar | Drawn, 59 of them. **Meadow soil, Hammer, Forge 3 and the cold iron bar are drawn, to be painted** | `icons.png` in look/step-1, 72 × 72 each |
| Bag and quick bar in pass 2 | 14 painted icons. [Full health and the last flame](pictures/audition-icons.png) | [icons-painted.png](art/first-world/icons-painted.png) and [its list](art/first-world/icons-painted.json), 56 × 56 each |
| Step 2 screens | Drawn, pass 1. Eight door checks in two states, the umbrella face, 15 paint patches and four back walls | [step-2-ui.png](art/first-world/step-2-ui.png) and [its list](art/first-world/step-2-ui.json) |

### Step 2 screens

[Contact proof at both sizes](pictures/step-2-ui.png) · [Door card](../sandbox/screens-two.md#what-the-door-tells-you-step-2) · [Text keys](../sandbox/words-step-2.md) · [Import settings](unity-pictures.md#pass-1)

Use the `picture` field in `Drawn/step-2-ui`. Only the World list prefixes these names with `ui-`. Use the whole centred cut. The sheet stores twice the width and height shown at 1920 × 1080. Keep the numbers, words, counts and selection corners on the screen so each PC can update them independently.

| Picture | At 1080p | At 720p | How to choose it |
|---|---|---|---|
| `room-…` | 48 | 32 | Use the two rows below. Append `-missing` for a broken outline when that check fails. Keep the word or measurement below the picture. |
| `event-umbrella` | 78 | 52 | The [Night of Lost Things](../sandbox/screens-two.md#the-plain-event-bar-the-night-of-lost-things-step-2). Use the face alone during the warning. |
| `paint-1` through `paint-12`, then `paint-25`, `paint-26`, `paint-27` | 56 | 37 | Read by saved number. Each pattern sits on the [listed paint colour](../sandbox/machines-and-building.md#the-27-colours). Chalk keeps a clear centre, Ash has two short marks and Soot has a diagonal between two dots. |
| `wall-stone`, `wall-timber`, `wall-brick`, `wall-glass` | 56 | 37 | Built back walls in Z order, [WallKind](../../game/Assets/Lantern/Rules/Block.cs) 4 to 7. |

Follow [RoomReport.PassedCount](../../game/Assets/Lantern/Rules/RoomReport.cs) from left to right. The four columns fit the 632 × 470 card with 138 pixels reserved below for the two hints.

| Row | First | Second | Third | Fourth |
|---|---|---|---|---|
| Top | `door` · HasDoor | `light` · HasLight | `table` · HasTable | `chair` · HasChair |
| Bottom | `walls` · WallsClosed | `back` · BackWallsComplete | `size` · HasGoodSize | `safe` · SafeFromSickness && !InBossPlace |

The roof surrounds a hole. The back wall is solid staggered masonry. The diagonal rule has two arrowheads. The shield keeps its pointed base even when the check mark disappears. The proof shows all sixteen at 32 px on sky, in grey and as one-colour silhouettes.

Rebuild from the repository root. The proof uses Windows for its labels.

```text
node docs/design-system/tools/step-2-ui.mjs
node docs/design-system/tools/step-2-ui-proof.mjs
node docs/design-system/tools/first-world.mjs list
node docs/design-system/tools/first-world.mjs check
```

The check reads the saved PNG and tests the sheet and both screen sizes over `deep` and the top and horizon of the daylight Meadow sky. The closest colour is brick to Snare at 11.32 in OKLab × 100, above the minimum of 8. At 32 px, thresholding alpha at half gives sixteen distinct silhouettes. The closest pair differs across 34.2% of the pixels either covers. This catches duplicate shapes. Judge recognition from the proof and check again after BC7 import.

### The 14 bag icons

The two digits under each icon in the [proof](pictures/audition-icons.png) identify its [original](art/audition-icons/) in `Workshop-icons.zip` at `ab0d492b`. Use the saved `ItemKind` to find the picture. In the Meadow, switch the picture and the displayed name together for 01, 05 and 09. Keep every saved name and number.

| Original | Saved number | ItemKind | Picture in `Drawn/icons-painted` | Meadow name |
|---|---|---|---|---|
| 01 | 7 | StrayHand | `stray-hand` | Hedge Blade |
| 02 | 118 | Icicle | `icicle` | Icicle |
| 05 | 26 | Springbow | `springbow` | Hazel Bow |
| 07 | 112 | SnowRoller | `snow-roller` | Snow Roller |
| 09 | 27 | PocketCandle | `pocket-candle` | Dandelion Clock |
| 13 | 28 | WalkingKettle | `walking-kettle` | Walking Kettle |
| 40 | 48 | Popper | `popper` | Popper |
| 45 | 46 | RopeShot | `rope-shot` | Rope shot |
| 49 | 47 | BellPick | `bell-pick` | Bell pick |
| 57 | 66 | Glowbud | `glowbud` | Glowbud |
| 58 | 14 | Lampcap | `lampcap` | Lampcap |
| 59 | 98 | FrostMint | `frost-mint` | Frost mint |
| 61 | 24 | Workbench | `workbench` | Workbench |
| 62 | 36 | Forge2 | `forge-2` | Forge 2 |

`node docs/design-system/tools/audition-icons.mjs` rebuilds the sheet, list, player proof and [old-vs-new comparison](pictures/bag-icons-compare.png) on Windows. Each of the 14 icons is drawn in code as a flat two-fill dark-ink (`#0b111b`) icon in a 44 × 44 box inside its 56 × 56 cell (keeping the exact sheet size, cell boxes, `ItemKind` mappings and archive originals as silhouette guides, matched to [step-2-ui.png](art/first-world/step-2-ui.png) and [style.md](style.md)). Run `node docs/design-system/tools/first-world.mjs list` and then `node docs/design-system/tools/first-world.mjs check`.

The check compares every pixel on `deep` (`#111c28`) with Slam, Sweep, Toll and Snare, both from the renderer and after reading back the saved transparent PNG. Every icon clears 12 in OKLab × 100 (closest: Workbench to Snare at 12.15; minimum allowed is 8). Check again after BC7 import or a change of scale or backing.

## The gap that is left

**The painted hills in a World 200 wide.** They were laid out for a view that moves 600 pixels. Further than that nobody has tried. Until then: plain sky colours, as in pass 0.

## The list for the programmer

[first-world.json](art/first-world/first-world.json) has 56 pictures, 352 parts and 5 oaks. [first-world.mjs](tools/first-world.mjs) writes it from the sheets, so nobody edits it by hand.

When a sheet has a `motion` file the copy command includes it beside the sheet as `<sheet>-motion.json`, with its own `.meta`. The counts above cover PNGs only.

- **A part:** `name`, `file`, its box (`x`, `y`, `width`, `height`), the point it is placed by (`hingeX`, `hingeY`), `blocksWide` and `blocksHigh`, `layer`, `ownLight`, `compressed`, and `key`, its letter in the World's text. Box and point have the form that `PictureSheet` reads today: from the upper left, the point counted inside the box.
- **`pass`** says when a part or file is taken, `passes` what each means.
- **`sheet`** is the name the game loads a file by (`Drawn/stands`), `picture` the part's name inside that sheet, `note` what is not final.
- **A file:** its size, `pixelsPerUnit`, `repeats` for the large drawings, `inTheGame` for what is in `Resources` already, and `list`, the sheet's own list beside it.
- **Edges:** their 52 pieces are not repeated here. All edge sheets have the same places, so any one of their lists serves all eight and their masks.
- **An oak:** `hook` is the place of its hook, from the foot, in Blocks. Its wood is one picture, then each leaf with its place from the foot in Blocks, its scale, and whether it hangs behind the wood.
- **A thing of several parts** is in `sets`: so far Crumb's stall. Its pieces are in the order of drawing, each with its place from the foot of the thing, in Blocks. `who` is not a part: there stands Crumb, with that move.
- **Layers** go from back to front by number, and `orders` has the sorting order of each. `ownLight` means that darkness does not dim it: flames, aim frames, icons.
- **Compressed** is BC7, in Unity *High Quality*. Every side divides by 4. The estimate is 40.0 MB for pass 1 and 22.4 MB more for pass 2. Uncompressed it would be four times that.
- **Not on the list:** the players. `Resources/Figures` stays uncompressed, as decided.

**Into the game.** The Lead Programmer decided the folders: `Resources/Drawn` for sheets with a list, `Resources/World` for what repeats. One command puts them there, but only when the Lead says so. Nothing is in `game/Assets` yet:

```
node docs/design-system/tools/first-world.mjs copy game/Assets/Lantern/Resources 1
```

The number is the pass; 2 brings the painted Meadow too. It copies pictures, a list for each sheet in the form of `PictureSheet` (for the painted ones too), `first-world.json` into `World`, and writes each `.meta`: BC7, up to 4096 pixels where needed, repeating for what repeats, masks as plain numbers. A `.meta` that is there already stays. **I tried it into an empty folder only; Unity has not read any of it.**

`node docs/design-system/tools/first-world.mjs check` says whether every file is there, every side divides by 4, every box lies in its sheet and is not empty, the list is up to date, and pass 1 has a picture for every letter but the oak's.

## Art Director verdict (2026-12-28, Decision 74)

Visual review of the merged Pass 0 plain Blocks (`plain-blocks.md`, `plain-blocks-*.png`), Pass 1 step-2 UI sheet (`8b5a7f59`: `art/first-world/step-2-ui.png`, `pictures/step-2-ui.png`) and Pass 2 bag icon sheet (`3b711ef4`: `art/first-world/icons-painted.png`, `pictures/audition-icons.png`), measured against [style.md](style.md) (Decision 74) and the first-evening player eye. All automated checks pass (`node docs/design-system/tools/first-world.mjs check` and `node docs/design-system/tools/plain-blocks.mjs check`). Nothing has run in Unity.

| Sheet | Verdict | Decision and reasoning |
|---|---|---|
| **Step-2 UI icons** (`step-2-ui.png`, `8b5a7f59`) | **Keep** | Strongest match to [style.md](style.md#light-movement-and-screens). All 16 room icons (8 full, 8 broken `-missing`) separate cleanly by silhouette alone at 32 px (`>= 34.2%` union difference), on sky and in greyscale. The open scalloped umbrella carries no clock marks; all 15 paint patches read by pattern at 37 px; all four built back walls separate in Z order; closest danger is `11.32` Snare (`wall-brick@37`). **Ruling:** keep uniform crisp dark ink on UI icons `<= 56 px` (tapering blurs under 720p downscale and BC7). Re-check after Unity BC7 import. |
| **Plain coloured Blocks** (`plain-blocks.json`, `plain-blocks-*.png`) | **Keep with named changes** | Ready as-is for the first Unity evening as stand-ins: calm muted palette aligned with [style.md](style.md), Wick and Reed read first in daylight, rooms, cave and glowing pocket, open doors read walkable, slopes read as walkable ramps with zero shining seams, and nothing falsely reads as a danger or a hook (`min 8.32` full light, `16.42` at 1/3 light). Two small stand-in fixes improve first-evening clarity (ranked 1–2 below), plus one low-priority oak-crown clean-up (rank 4). |
| **Bag icons** (`icons-painted.png`, `art/bag-icons-flat`) | **Keep (redrawn flat)** | All 14 audition icons redrawn in code as flat two-fill dark-ink icons (`audition-icons.mjs`), preserving the exact `392 × 112` sheet, 14 `56 × 56` cells and `ItemKind` mappings so nothing in Unity changes. Side-by-side 44 px, 32 px and 32 px greyscale comparison ([bag-icons-compare.png](pictures/bag-icons-compare.png)) against the old miniatures and `step-2-ui.png` confirms all 14 — including the five glossiest (`13`, `40`, `58`, `61`, `62`) — read crisper and cleaner flat than the old miniatures (none kept old). All four players still draw the eye first at full health and last flame ([audition-icons.png](pictures/audition-icons.png)), and every pixel on `#111c28` clears `12.15` (Snare on `workbench`, up from `10.55`). Re-check after Unity BC7 import. |

**Branch `origin/art/warning-tint-rule` (`8a1edfd7`): close without merging.** [painted.md](painted.md#tint-the-part-keep-the-ink) (merged via `art/hill-ram-parts` and verified on Hill Ram, Crowcoat and Dandelion Owlet) already supersedes it with the exact shipped linear HLSL shader thresholds (`0.015..0.055` tint, `0.115..0.175` glint) and `hill-ram-parts.png` supersedes `hill-ram-repaint.png`. Merging `8a1edfd7` would put older thresholds (`0.025..0.105`) into [style.md](style.md); [style.md](style.md#what-stays-legible) now links directly to [painted.md](painted.md#tint-the-part-keep-the-ink) instead.

### Ranked changes (by first-evening need)

1. **Plain Blocks — seal the shut-door sky sliver** (`plain-blocks.json` and `game/Assets/Lantern/Resources/PlainBlocks.json`). On a shut `Door` (`0.14..0.86`), the `0.14` outer margin lets a bright vertical crack of sky show between the door slab and the room wall/back-wall edge (`plain-blocks-rooms.png`, Room 8b right door), making a sealed room look slightly ajar. Widen shut `Door` casing/slab to `0.04..0.96` (or add dark jamb strips to `0.00..1.00`) so shut doors read 100% sealed.
2. **Plain Blocks — match grass-band thickness on 45° slopes and prove bare soil / `Half` visually** (`plain-blocks.md`, `plain-blocks.mjs`, `ChunkPainter.cs`). Multiply slope `surfaceBand` vertical drop by `lines.slopeScale` (`1.414`) so diagonal turf matches flat grass thickness (`0.22`) without a step-down cut-off where a slope meets a flat Block (`plain-blocks-ledge.png`). When regenerating the stills, include one close-up showing a dug `bareTop` floor and a `Half` Block (currently verified by check only).
3. **Bag icons — flatten the 14 audition miniatures to two-fill ink icons in code before final Step 2 ship** (`audition-icons.mjs` / `icons-painted.png`). Start with the five glossiest (`13` Walking Kettle, `40` Popper, `58` Lampcap, `61` Workbench, `62` Forge 2), keep `07` Snow Roller's barrel cool slate-blue and tame its snowball peak slightly. Not blocking for Evening 1 or Pass 2 playtesting.
4. **Plain Blocks — clean up the plain `Tree` crown overlap seam** (`plain-blocks.json`). Remove the faint rectangular overlap / tiny dark wedge near the oak hook in `plain-blocks-oaks.png`. Low priority: Pass 2 replaces plain oaks with the painted oak.

## Questions

None open.

Answered: in pass 1 the soil is the painted earth and the oak stays plain (Producer). A Trip thread glints every 2 seconds until people have played it (Producer). an oak's hook counts, and the trunk stands aside (Producer). The folders are named, and dug ground gets no turf: a PC knows it by the back wall ([turf.md](turf.md)) (Lead Programmer).
