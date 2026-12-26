# Paintings for the first minutes

The [five choices](audition-verdict.md#paint-these-five-next) follow the [opening minutes](../sandbox/first-two-hours.md). The [words for the paintings](first-minutes-words.txt) include the references and revisions. The first run kept only the chosen PNGs. The [new direction](style.md) keeps every repaint, prompt, cut and pivot. The [Hill Ram](test-hill-ram.md) and [Meadow](painted-meadow.md) set the light, ink and brushwork.

**All five original paintings passed under the earlier direction.** Use the new [Gulp](#ordinary-gulp-repaint) and [Crumb](#crumb-repaint) cuts. For assembly, see the [Gulp's guarding post](#1-ordinary-gulp), the [lamp frame](#2-lamp-at-the-start) and [Crumb](#4-crumb) under warm light, the [two Scrap states](#3-scrap-heap) and the [Workbench width](#5-workbench).

## How to read the measurements

The World sizes come from the [Mob](../sandbox/meadow-mobs.md#gulp) and [object](../../game/Assets/Lantern/Rules/ObjectType.cs) rules. A picture can reach beyond its box. The foot is the bottom centre. Draw sizes below are in Blocks. Measure from the top left of a sheet, right and down, with the far edge of a cut excluded. Use [cut and alone](tools/painted.mjs) with six pixels of air. The gap is the shortest clear distance between the edges of occupied pixels at alpha ≥ 0.1. Ignore loose flecks when counting pieces. Check the whole cut with [colours](tools/hill-ram.mjs) before any tint, including the example if present. At alpha ≥ 0.5 every pixel must be at least 8 from each danger colour in OKLab × 100.

The placement checks are stills outside Unity at 77 screen pixels per Block. Check movement, final light and warning shapes again in the game.

## 1. Ordinary Gulp

### Ordinary Gulp repaint

**Art Director PASS for the [nine cuts](art/meadow-repaint-1/gulp-cuts.png)** from [try 1](art/meadow-repaint-1/gulp-1.png), 1536 × 1024, built-in image generator with [these words](art/meadow-repaint-1/gulp-1.txt) and no picture. The [cut script](art/meadow-repaint-1/cut.mjs) writes the [exported boxes and pivots](art/meadow-repaint-1/gulp-cuts.json). All cuts here and below are in source pixels, end excluded. The body, two free eyes and six objects replace the old sheet. The [trial](pictures/meadow-style-day.png) supplies the example.

| Part | Source box | Pivot | Size in the still |
|---|---|---|---|
| Jelly | 58,21–978,334 | 518,334 | 103 × 72 px |
| Eye A | 1146,131–1210,223 | 1178,177 | 5.5 × 8 px |
| Eye B | 1308,132–1376,224 | 1342,178 | 5 × 7 px |
| Flowers | 38,379–452,646 | 245,646 | 0.96 × 0.89 Blocks |
| Gate | 548,361–969,644 | 758.5,644 | 0.90 × 1.015 Blocks |
| Wall | 1064,404–1486,647 | 1275,647 | 0.92 × 0.90 Blocks |
| Hive | 81,687–437,1004 | 259,1004 | 0.93 × 0.94 Blocks |
| Lamp post | 652,680–834,1003 | 743,1003 | 0.65 × 0.99 Blocks |
| Bag | 1001,756–1455,1003 | 1228,1003 | 0.86 × 0.94 Blocks |

At 77 px per Block put the jelly foot on the ground. Thin the pale middle before scaling with `thin` and a multiplier of `0.36 + 0.64 × smooth(0.65, 0.32, G)`, using the cut’s premultiplied linear green. Draw one object in front, 6 px left and 9 up from the foot. For the gate use 5 left and 12 up so both caps clear the skin. Put the eyes at (33,−30) and (39,−23). Mirror the whole placement for the left side. Keep the 1.2 × 1 Block hit box.

All six break the top in silhouette. At full size and quarter size in colour and grey, the uneven caps and diagonal separate the gate from the wall. The tall thick post shows which side guards in both stills. Keep the snail on the short post. The old side must guard until the 0.8 s turn completes. Still to check in motion are cancelled turns, the gate swing, trailing contents, the lamp’s light and the warning on landing.

The source cleared Snare by 9.40, but the warm hive reached 6.74. The script mixes warm pixels (R > G > B) towards their linear luminance by 30% on the hive and 12% on the flowers. The exported cuts clear 11.27 unlit. Using the [oak lighting test](painted-meadow.md#sheet-9-repaint--pass-for-the-cut-leaves), minima over the cuts and seven poses at 16 quarter-pixel offsets were Slam 15.12, Sweep 19.54, Toll 16.91 and Snare 8.86. The poses alone reached 9.20. No pale fringe on black, night sky or bark.

### Original Gulp construction reference

[Sheet, try 3](first-gulp-3.png) · [What it swallowed](../sandbox/creatures-meadow.md#gulp) · **Art Director PASS at `0034da80`.**

**1.2 × 1 Blocks in the World. 400 sheet pixels per Block** on the empty jelly. Its painted width is 536 px or 1.34 Blocks. Keep the bottom centred on the Mob. In the still, stretch its height from 320 to 372 px (0.93 Blocks). Each occupied silhouette rises to 1.005–1.105 Blocks. Keep the extra width out of hit calculations.

The 1536 × 1024 sheet has ten pieces. The narrowest gap is 50 px between the eyes. The smallest outside margin is 34 px. Nearest is Snare at **10.53**, none within 8. The ten loose pixels go away with `alone`. The first snail was too orange. The second example had four post caps. The third has two continuous posts through the jelly.

Top left is the example only. Use the blank jelly at (662,57)–(1198,377) behind **one** garden piece. Give its empty middle 36% opacity, rising smoothly to full at the rim, and lay the garden over it. Do not tint or veil the garden. The separate eyes are at (1321,76)–(1426,179) and (1322,229)–(1428,332). Draw each 0.175 across. Their pupils look different ways.

| Piece | Cut in sheet pixels | Width × height in the still |
|---|---|---|
| Flower bed | (132,464)–(472,650) | 0.96 × 0.89 |
| Garden gate and snail | (573,433)–(934,650) | 0.98 × 0.96 |
| Stone wall | (1036,463)–(1424,650) | 1 × 0.90 |
| Beehive | (134,720)–(472,983) | 0.93 × 0.94 |
| Lamp post | (660,719)–(861,983) | 0.65 × 0.99 |
| Lost thing, a satchel | (1064,752)–(1352,984) | 0.86 × 0.94 |

In the right-facing still put the garden foot 0.115 above the jelly foot and 0.065 left of centre. The gate goes 0.012 right instead. Let the eyes float on the right. Put their bottom centres 0.409 and 0.542 right, 0.444 and 0.306 up. For the gate use (0.458, 0.31) and (0.562, 0.166) to leave the snail visible. Turn the guarded side with the game rule. All six objects break the top line in the still. The sign and loose flotsam are omitted at this size. The Artist still needs to separate the gate leaf for its swing and let the garden follow the hop half a beat late.

The Art Director confirmed the ten cuts, colour, spacing and eye positions. At 77 px per Block on ground C, facing both ways beside the wall variant, the two round caps, continuous posts, diagonal and open triangles read as a gate. The snail stays clear.

**For the moving test** give the guarding post a heavier dark outside edge and rattle that post on a blocked hit. Keep this on the old side through the 0.8 s turn until `GardenGate.GuardsRight` changes. A cancelled turn keeps it in place. Leave the top and bottom clear where hits count. Let the eyes wander independently. Test a full turn and a cancelled turn with hits before and after the switch at game size.

## 2. Lamp at the start

[Sheet, try 2](first-lamp-2.png) · [Lamp and light](../sandbox/look/step-1/list.mjs) · **Art Director PASS at `342dddb1`.**

**1 × 1 Block in the World. 800 sheet pixels per Block.** The bolted foot sits at (482.5,948). The frame draws at 0.72 × 1.08 Blocks, about 56 × 83 screen pixels. The rolled lip and side wheel belong to the oil lamp. The lamp post swallowed by a Gulp has a different shape.

The 1536 × 1024 sheet has two pieces with a 293.95 px gap, 76 px outside margin and no loose pixels. Nearest is Snare at **8.85**, none within 8. Five pixels on the first flame fell inside 8. The second has a paler edge.

Cut the cold frame at (193,84)–(772,948) and the light at (1029,309)–(1265,703). The start lamp is lit. Put the light's bottom centre (1147,703) on the wick at (486.5,485), 4 px right and 463 up from the foot. Draw the light at 76% of the frame scale, about 17 × 29 screen pixels. Only the light moves. In stills at 68%, 76% and 80% with angles −5°, 0° and 5° respectively, the tip stays under the lip. Keep the light separate for the Dim. Check the light it casts when the Artist adds it.

The Art Director confirmed the cuts and flicker. The bolted foot and wheel read as a fixed lamp beside the players. In simulated warm light the brass under the wheel came within 7.33 of Snare.

**When cutting the cold frame only**, before scaling, where R > G > B mix 25% towards the pixel's own luminance in linear RGB. Use `Y = 0.2126 R + 0.7152 G + 0.0722 B` and `0.75 × rgb + 0.25 × Y`. Keep alpha. Light the frame normally and let the flame keep its own light. That passed at 8.80 after rounding to eight bits at 77 px per Block across 16 subpixel positions, 66 Meadow lighting combinations and six poses including the cold lamp. Check again with the final halo and cast light.

## 3. Scrap heap

[Sheet, try 1](first-scrap-1.png) · [What each player finds](../sandbox/first-world-maker.md) · **Art Director PASS at `0fab4468`.**

**1 × 1 Block in the World. 1,032 sheet pixels per Block** at the scale of the grass. Draw the whole heap about 1.30 wide by 0.72 high, inside the 1.3 × 0.9 space in [the picture list](../sandbox/look/step-1/list.mjs). Anchor both states to the same foot.

The 1536 × 1024 sheet has three pieces, a 128.44 px gap and 73 px outside margin. Nearest is Snare at **9.76**, none within 8. Two loose pixels go away with `alone`. Keep the punched hole and the cog centre clear.

| Back to front | Cut in sheet pixels | Draw at 77 px per Block, measured from the foot |
|---|---|---|
| Bent iron | (111,85)–(646,648) | 45 × 55 px, 20 left and 1 up, turn 4° anticlockwise about its bottom centre |
| Dull cog | (850,77)–(1437,647) | 55 × 54 px, 16 right and 2 up, turn 10° clockwise about its bottom centre |
| Trampled grass and nail | (98,741)–(1441,951) | 100 × 16 px, centred, 1 down |

Of three arrangements on ground C this one leaves both bends and the whole hole visible. The teeth and punched end stand above the grass, unlike the [buried pebbles and boot](painted-meadow.md). Once that player takes the Scrap, leave only the same tuft with the bent nail. Keep the full heap for a friend who has yet to take theirs.

The Art Director confirmed the cuts, colour and placement beside Reed. The other two arrangements hid the lower bend. Leave the patch still and the nail dull. Both states stayed at least 10 from the danger colours in 16 subpixel positions under 66 simulated Meadow light combinations. No colour adjustment needed.

## 4. Crumb

### Crumb repaint

**Art Director PASS for the [three cuts](art/meadow-repaint-1/crumb-cuts.png)** from [try 1](art/meadow-repaint-1/crumb-1.png), 1536 × 1024, built-in image generator with [these words](art/meadow-repaint-1/crumb-1.txt) and no picture. [Exported boxes and pivots](art/meadow-repaint-1/crumb-cuts.json) come from the [same script](art/meadow-repaint-1/cut.mjs) as the oak and Gulp.

| Part | Source box | Pivot on source | At 77 px per Block |
|---|---|---|---|
| Body and resting hand | 81,16–592,1012 | 420,1012 | 54 × 103 px. Centre this pivot on the pocket floor. |
| Knocking arm | 876,299–1374,502 | 937,394 | Scale 0.053 on both axes. Put the pin behind the body at its socket (550,641), about 13.74 px right and 38.37 up from the floor pivot. |
| Stale bun | 906,667–1278,905 | 1092,905 | 23 × 17 px. Keep it level in front of the hand. |

The deep cap fold, wooden face with two inset eyes and broad apron read at game size. The lopsided cap and the hand stand out even in the quarter-size silhouette. The dark crescent under the bun separates bread from fingers in grey. No pale fringe on black, night sky or the oak trunk.

**Inside the 77 × 154 px pocket** I turned the arm from −30° to 44° clockwise in one-degree steps. The elbow stayed joined at every angle. At half alpha the widest knock left 3 px on the left and 2 on the right. Show the bun on waking at 44°, its bottom centre 12 px right and 8 below the pin. This leaves 1 px on the right. **Only with the side open** use 0° and put the bun 18 right and 3 up. It reaches 5 px past the wall. Mirror all offsets together to face left.

Nearest on the source was Snare at 10.25. Under the lamp the arm reached 7.49 and bun 7.30. The cut script mixes warm pixels 25% towards their own luminance on those two pieces, leaving the body alone. The export clears Snare by 12.23. Over the cuts, 75 knock angles and both offers under the [oak lighting test](painted-meadow.md#sheet-9-repaint--pass-for-the-cut-leaves) the minima were Slam 14.90, Sweep 19.23, Toll 18.15 and Snare 9.01. The poses sampled at 16 quarter-pixel offsets reached 10.72 at nearest. These are stills. Test the timing of the three knocks, moving light and the opening wall in play.

### Original Crumb construction reference

[Sheet, try 2](first-crumb-2.png) · [Baker](../sandbox/people-and-firsts.md) · [Pocket](../sandbox/first-world-maker.md) · **Art Director PASS at `edb5b35e`.**

**1 × 2 Blocks in the World. 520 sheet pixels per Block.** The folded body is 0.77 wide and 1.33 high. With the knocking hand it reaches 0.96 wide. Start with the pocket centred at the foot (870,862) on the middle figure.

**The Art Director's choice for this Resident.** A round bun shape in smooth honey-brown turned wood. Two dark inset eyes and a brass pivot on the narrow neck. No mouth, glass, lamp, player mask, flame or glow. The low cap slumps to one side over a broad floury apron and two short shoes. The flour is muted oat so that players' eyes and flames come first. Only the stale bun gets a crust and cuts.

The 1536 × 1024 sheet has four pieces, a 135.99 px gap and 48 px outside margin. Nearest is Snare at **8.82**, none within 8. Two loose pixels go away with `alone`. Try 1 had orange wood and lost the resting hand on the middle figure. The second keeps that hand and adds the brass neck joint.

| Piece | Cut in sheet pixels | Use |
|---|---|---|
| Example | (48,169)–(515,862) | Guide only |
| Body | (625,169)–(1027,862) | In front of the moving arm |
| Knocking forearm | (1222,288)–(1456,418) | Put its brass pin (1252,360) at (945,573) on the body, 86% scale |
| Stale bun | (1222,619)–(1438,779) | Draw 0.30 × 0.22 Blocks, over the hand only on waking |

In the 77 × 154 px pocket I tried the forearm at −30°, −12°, 7° and 44° from the painted angle, clockwise positive. At 7° the figure covers 74 × 103 px with two clear pixels left and one right. Keep the [three knocks and pause](../sandbox/crafting-and-home.md#somebody-is-knocking-how-they-arrive) inside that width. At 42° the bun fits with its bottom centre 100 sheet pixels right and 41 down from the elbow. Only once the side is open can Crumb reach out at 13° with the bun 131 right and 4 up. That pose needs another four screen pixels on the right.

The 7° knock and 42° offer both stayed 9.11 from Snare at the closest, rounded to eight bits in daylight and 65 levels of simulated Meadow lamp light at one position. Check again as the hand moves.

The Art Director confirmed the four cuts and the silhouette without the bun. The elbow stayed joined and the figure fitted at every degree from −30° to 44°. Keep the two bun positions above. At fractional screen positions under strong warm light the offered bun reached 6.82 from Snare and the neck joint 7.85.

**Before scaling**, apply the lamp's linear RGB rule to warm pixels (R > G > B), keeping alpha. Mix 15% towards their own luminance on the body and forearm and 25% on the bun. With this adjustment the nearest was 8.54 in the Art Director's check at 77 px per Block across 16 subpixel offsets and 66 lighting combinations, including the knock arc and both bun positions. Leave the source painting as it is.

## 5. Workbench

[Sheet, try 1](first-workbench-1.png) · [Why the side view](audition-verdict.md#paint-these-five-next) · **Art Director PASS at `fc566225`.**

**2 × 1 Blocks in the World. Use 700 sheet pixels horizontally and 670 vertically per Block.** The one connected piece measures 1,398 × 761 px. It draws at 2.00 × 1.14 Blocks, about 154 × 87 screen pixels. Cut (70,149)–(1468,910). Place (769,910) midway under the two Blocks. Both shoes meet the same line. This fits the 2.1 × 1.3 drawing space in [the picture list](../sandbox/look/step-1/list.mjs).

The 1536 × 1024 sheet has a 68 px outside margin and no loose pixels. No cut gap is needed for a single piece. Nearest is Snare at **10.37**, none within 8. The vice and saw stay fixed. Keep the open slot between the jaws and the open spaces above and below the stretcher.

The first trial at a uniform 670 sheet pixels per Block drew about 161 × 87 px. The brass handle slants out on the left. On the right the saw hangs on the front board, teeth down, so the tools from audition picture 61 remain visible from grass level. In my stills on ground C the grip and teeth stayed clear. On the cutout at 16 quarter-pixel offsets, in daylight and at 65 levels of simulated Meadow lamp light, the nearest after eight-bit rounding was Snare at **8.91**.

The Art Director confirmed the cut, colours and even feet. The jaws and handle on one side and the saw grip and teeth on the other distinguish this from a Table in both lights. The independent scan at the original scale reached 8.41 from Snare with the warm lamp at full strength included.

**Use the narrower placement everywhere.** At the original 670 px per Block on both axes, two adjacent benches share six screen columns of their top boards. At 700 horizontally and 670 vertically, both the review and my snapped pair showed zero shared columns at half alpha. This leaves a bench the same size when its neighbour appears. The Art Director measured a minimum of 8.37 at this scale. No colour change needed.

## Flattened by script

By the Artist, 2026-12-26. **The Art Director passed it the same day: pass 2, with the painted Meadow. Nothing here has run in Unity.** Lamp, Scrap heap and Workbench as [style.md](style.md#the-first-five-minutes) asks for them after decision 74: few large shapes, one shadow, one light, no grain and no bevels.

![Before and now, and in the painted Meadow](pictures/flat-objects.png)

- **[flat-objects.mjs](tools/flat-objects.mjs)** draws them at the places of the three paintings, in the paintings' own pixels. Size, foot, names and boxes stay as they were, so nothing changes for whoever uses [objects.png](art/first-world/objects.png).
- **Lamp:** the painting's outline is the mask. Enamel, brass and glass have one shadow each, the glass one glint. The chips are gone. The flame is still the painted one.
- **Scrap heap:** outlines of both metals from the painting. Both bends, the punched hole and the cog's hole are kept. The grass is the painted one in two greens of our [turf](turf.md), darker. The nail stays, and so does the taken state.
- **Workbench:** built from simple shapes at the painting's anchors. One shadow under the board, one edge on the saw. The gap between the jaws is open, and two benches side by side still do not overlap.
- **Colours of dangers,** by the pixels in the file: lamp 15.41, Scrap heap 14.60, Workbench 16.60 from Snare. The limit is 8. The two Meadow views in the picture, by day and in the Dim, come to 9.8.

Again: `node docs/design-system/tools/first-world.mjs objects`, then `… flat` for the picture.
