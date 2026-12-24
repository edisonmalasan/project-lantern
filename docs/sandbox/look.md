# How Blocks look

Ticket [#22](https://github.com/edisonmalasan/project-lantern/issues/22), map #17. **Decided by the Art Director, 2026-12-23.** Still pictures only; nothing here is in the game. **The chosen look: [way-a-final.png](look/way-a-final.png)**, passed at `ee4735b`. The Rarity frames passed too: [rarities.png](look/rarities.png). So did the [warnings on every ground](look/warnings.png), at `48da242`.

## The one idea all three ways share

**The ground is a dark mass, and the air is what gets lit.** You see ground by its edge: the first Block or so shows its material, and deeper in it sinks into ink. So there is never a wall of repeated squares to look at.

## The choice: way A, with the stonework of way B inside it

Judged on 2026-12-23 from the pictures at `affedb0`: [A](look/way-a.png), [B](look/way-b.png), [C](look/way-c.png) and [the pieces of C](look/way-c-pieces.png).

| | A: one soft body, drawn edge | B: large shapes, half-size Blocks | C: edge pieces that join |
|---|---|---|---|
| Beautiful in the dark | **Best.** Reads as a torn cave | Best stone, but the ceiling is a staircase | Close to A until you see that every stone bed is 1 Block high |
| Firm or loose at a glance | **Best:** flat slabs, round stones, wavy silt | Weak: rubble and silt both look like stone | Good, but rubble repeats like beads |
| Where can I stand | Clear | Clear | Clear |
| Drawings for one new natural kind | **1** (guess) | 1 (guess) | 30 to 38 (counted) |
| Drawings for twenty kinds | **About 20** | About 20 | 600 or more |
| Work when a Block is dug | Most: new edge for about 3 x 3 Blocks | Little | Least: 4 pieces |
| World to keep and send | 1 x | 4 x | 1 x |

**Why A.** It is the only one that hides the grid and still tells the truth: tops lie within 0.04 of a Block from what is really solid, sides within 0.09. It costs one drawing for a new kind, and we need more than twenty. B's masonry is better than A's plain slabs, and moving it into A costs nothing extra.

**What could change this.** A does the most work each time a Block is dug, and nobody has measured that in Unity. Trial #26 should time it. If it is too slow, use C's joining pieces for the *edge* only and keep A's large drawings inside. The look stays nearly the same.

**A Block of 1 unit is right.** At that size a cave does not look like stairs, as long as single steps are cut into slopes. Half-size Blocks looked worse, not better, and make four times as many to keep and send. If #26 shows that slopes cannot be walked, floors keep plain steps (the test cave has one, and it looks good) and only ceilings get slopes.

## The rules

### Edges

1. **Neighbours of one kind are one body.** No line between two Blocks of the same kind, ever.
2. **Tops tell the exact truth:** at most 0.05 of a Block from what is solid. Sides, ceilings and corners: at most 0.12.
3. **Only tops you can stand on get the pale line:** unbroken on Firm ground, broken on loose. Ceilings and sides get short glints. A full line there traces the grid.
4. **Firm is cornered, loose is round.** Firm: straight edges, sharp chips, corners cut short. Loose: corners of 0.28 or rounder, and crumbs hanging from it. This must also be readable in grey, because the thread depends on it.
5. **Single steps in natural ground are cut into slopes** by the World maker, and what looks sloped is solid as a slope.
6. **Two kinds meet at a dark crack,** and the harder one lies over the softer.
7. **Every stone has a fixed place in the World.** Digging one Block never moves a stone in another. A stone that lies across several Blocks falls out when one of them goes, and smaller ones show behind it.

### Inside the ground

- The first Block from the air shows the material. From there to about 2.5 Blocks deep it sinks into ink `#080c14`.
- Each kind has one large drawing that repeats every 16 x 16 Blocks. Shapes in it are 1 to 3 Blocks large and never line up with the grid.
- **Ore is the exception:** a tight cluster in a dark socket, with at most one glint for each Block. It stays visible up to 4 Blocks into the dark, so it always says "dig here".

### Back walls

- Always darker and softer than the ground in front of them: no pale line, no glints, no hard black joints. If you could stand on it, it must not look like this.
- A torn hole in a back wall shows the city or a far cave. That is our depth: use one in every large chamber.
- A back wall takes more lamp light than the ground does. The lit air is the subject of the picture.

### A cut, a crack, an aimed Block

| What | How it looks |
|---|---|
| Dug by a player | The normal edge of that kind, plus shallow scoops in loose ground. Fresh crumbs fall for half a second. No lasting scar |
| Half dug | Three stages of pale cracks **across the material as it is**. No panel or tint behind them |
| Aimed Block | Thin pale frame `#efe8d8` with heavier corners and a dark line outside it, exactly on the Block. Nothing inside it changes. Out of reach: only the corners, at half strength |
| Loose ground about to fall | A trickle of dust under it for half a second. Never a danger colour |

### What a player built

Natural ground is a soft mass. **What a player built is neat, and there the grid may show:** each Block is one cut piece with a cap, straight joints and no chips, grass or rounding. You see at once what is home and what is cave. Slopes and half-Blocks are the same pieces, cut.

### Light and colour

- Ground has little colour of its own. Stone leans to blue, silt to brown, rubble to grey. Each kind must differ from the others in **shape** as well.
- Street lamps are warm white. A player's own lamp tints the ground by at most a quarter, so Reed's green light does not turn silt green. On **brown ground** (silt, timber) use 7% for that tint, and give the unlit dark almost no blue: the dark turned silt green more than Reed did.
- Lit ground is never warmer or brighter than a Lantern Spirit standing on it.
- Unlit ground is ink, never pure black. Hooks, ore, lampcaps and dangers are seen without a lamp.
- The Verdigris is dark blue-green `#1f5a55` or darker, with a wet white shine and flaking edges. Reed is bright and clean, `#53c88f`. Never the same lightness.
- Red, pink, violet and orange belong to dangers, on every kind of ground. The colour check covers each new drawing. In the three pictures: 0 pixels.

### How bright a picture is shown

**This is the only place that says it.** By the Art Director, 2026-12-24. For every picture in the layer *lit*. The words "painted colour" are not used any more: all starts from the pixel in the file.

**On the screen = file x M,** for red, green and blue each, as amounts of light (linear), cut off at 1. The game already works in linear light, so its shader reads the file that way by itself.

**First two colours,** each with a red, a green and a blue:

- `day = None + (Full x Day - None) x d x d`
- `lamp = None + (Full x Lamp - None) x l x l`

**Then M, one blend of the two whole colours,** weighed by their green:

- `w = lamp.green^4 / (day.green^4 + lamp.green^4)`
- `M = day + (lamp - day) x w`

So the stronger light wins, softly. (My first rule took the larger number for red, green and blue separately. Where a lamp and the day met, that took red from one and blue from the other, and all turned pink. The Artist found it and this cure.)

| What it is | Full |
|---|---|
| Ground, and what a player built of Blocks | 1.25 |
| Things and Mobs | 1.25 |
| Back walls | 0.9 |

| | Red | Green | Blue |
|---|---|---|---|
| Day, in the Bright | 0.79 | 0.86 | 0.92 |
| Day, in the Dim | 0.30 | 0.37 | 0.46 |
| Lamp | 1.21 | 0.97 | 0.73 |
| None, for all that is not brown | 0.066 | 0.116 | 0.143 |
| None, for brown things: silt, brass, timber, platforms, the boards of a house, all furniture and plants, all Mobs, Items on the ground | 0.096 | 0.102 | 0.102 |

- **d and l are how strong day and lamp light are at that place, 0 to 1,** smooth from Spot to Spot. `l` is what `Light` gives for the lamps alone, divided by `Light.Full`. `d` is what it gives for daylight alone, divided by what it gives under the open sky: 60 in the Bright, 40 in the Dim. So `d` is 1 under the open sky at any time, and the Dim is not counted twice.
- **They must be two numbers.** `Light` as it is gives only the stronger of both, and then nobody can tell cool day from warm lamp. Two of them, one without lamps and one with daylight 0, would do it. How it is built is the Lead Programmer's choice.
- **Every lamp and every player's light has the one Lamp colour** for now. A player's own colour is only in the soft glow round them.
- **After that, and not part of M:** the soft shadow of the ground on a back wall (down to x 0.26 right at the ground), and the ground sinking into ink from half a Block inside. That ink is the same in any light.
- **M is 1 for what shines by itself** (layer *own light*), for Lantern Spirits, **for what a Lantern Spirit holds, throws or shoots,** and for warnings: shown as in the file, also in the dark. What has been put down takes the light of its place again: a planted Street Lamp's post, the Grumpy Box, the Walking Kettle, dust. The view behind has its own three numbers for the Dim, [below](#the-bright-and-the-dim).

**One example to test against.** `look/step-1/ground-stone.png`, the pixel 400 from the left and 300 from the top, both counted from 0. In the file it is 75, 90, 97. As ground, not sunk into ink:

| Light | On the screen, 0 to 255 |
|---|---|
| Lamp, full (l = 1, d = 0) | 92, 99, 93 |
| Lamp, half (l = 0.5, d = 0) | 48, 56, 56 |
| Open sky in the Bright (d = 1, l = 0) | 75, 93, 104 |
| Open sky in the Dim (d = 1, l = 0) | 45, 61, 74 |
| Nothing | 15, 28, 35 |
| Lamp and open sky together, in the Bright (d = 1, l = 1) | 86, 97, 97 |
| Half lamp and open sky together, in the Dim (d = 1, l = 0.5) | 46, 60, 69 |

A test may be off by 1. If the picture is repainted, work the example out again.

**The sheets I passed were painted with other numbers. This formula counts.** They had light that fell off right beside each lamp: up to about 1.8 times the file at the lamp, less further away. What no light reaches is the same here as there. Seen by me on the test street, in the Bright and in the Dim, with a street lamp; the PASSes stand. Checked by the Artist against the files. Not yet seen in the game.

### Warnings on every ground

1. Dangers are drawn over ground, over back walls and **over the darkness**. A dark cave never dims one.
2. A danger that passes through Blocks is as strong inside the ground as in the air.
3. A warning along the ground follows the real tops: steps, slopes and holes.
4. Each keeps its own shape, dark edge and pale line. No ground may use a danger's shape: no rows of teeth, no diamonds, no open rings. So broken wood ends in a few long, uneven splinters, never a zigzag.
5. Glints of ore and falling dust stop inside a warned area.
6. A new kind of ground passes only when all four dangers are clear on it under the brightest lamp, in grey and in red-green colour blindness.

**Tested on 2026-12-23** at `ac51b0f` and again at `48da242`, on five kinds of ground, lit and unlit, in colour, in grey and in simulated red-green colour blindness (two kinds). Only the strongest moment of each warning was painted.

| Danger | Verdict |
|---|---|
| Slam | Clear everywhere, by its teeth and its edge lines |
| Toll | Clear everywhere |
| Snare, the mark | Clear everywhere |
| Sweep | Clear everywhere, by its edges and hands. Changed: its field ends at 0.20 instead of 0.30, and the pale line of the tops is drawn over it, at full strength, lit or not |
| Snare, the cage | Clear everywhere. Changed: its brown field is at one third, and the held player gets a pale outline: `#cfe6ea`, 2.2 px at 60 px for a Block, at half strength |

So two more rules:

7. **The field of a danger never hides where you can stand.** The pale line of the tops is drawn over the field.
8. **A danger never hides the player inside it.** Head, body and lamp stay readable, also unlit.

**What the game cannot do yet** (for whoever builds dangers among Blocks): teeth and waves are placed at one height, a Toll is drawn only above the floor, and the Slam's column ends at one floor height. The changes to the Sweep and the cage are only in the picture so far. The outline round the held player does not exist in the game and is new work.

## What a new kind of ground really costs

Measured by drawing timber: **1 drawing, 4 rounds of correction,** about 45 lines of script for separate things lying on each other (beams), about 10 for a pattern (silt). Plan 3 to 4 rounds for each kind. A drawing is 960 x 960 pixels, about 0.9 MB of graphics memory, so twenty kinds take about 18 MB (calculated, not measured).

**The repeat of 16 Blocks** cannot be seen in the cave. It can in a straight, evenly lit tunnel of 128 Blocks, in stone and timber. Players see at most two repeats on one screen, so we start with one drawing for each kind. If playtesters notice it, stone gets a second one.

## The frames of the six Rarities

56 x 56 pixels, with a free circle of 36 in the middle for the thing itself (Midnight: 35). **The outline tells the Rarity; the colour only agrees.** All lie on ink `#0b111b`. Picture: [rarities.png](look/rarities.png), passed at `ac51b0f`.

| # | Name | Outline | Rim | Inside |
|---|---|---|---|---|
| 1 | Still | Plain circle, 3 px | `#66737a` | Ink |
| 2 | Ticking | Circle, 2 notches: top and bottom, 10 px wide, 5.5 deep | `#5f9c8c` | Ink |
| 3 | Chiming | Circle, 3 notches of the same size: top, lower left, lower right | `#94774d` | Ink |
| 4 | Striking | Gear with 8 square teeth, 4.8 px high, line 3 px | `#c9d6da` | Ink |
| 5 | Midnight | Star with 12 sharp points | `#2f4fa8`, outer line `#c9d6da` | Dark blue, 5 white stars |
| 6 | Thirteenth | Ring 46 px across, 3.5 px below the middle, with a small thirteenth mark above it | `#f4f7f8`, 4 px | Black, with a soft white light round the ring |

All six can be told apart at true size in grey, also in a full bag. 0 pixels in a danger's colour. **Test with real players:** Still, Ticking and Chiming are the most alike, because only the notches tell them apart, and they are the most common.

Light stays a filled gold diamond. The rule "no diamonds" is for ground; the Snare's sign is a large, open, orange one.

## How many parts the first World needs

400 x 120 Blocks, Lamp Streets and Sunk Streets. **Guesses,** resting on the counts for A. Mobs, items, icons and furniture are not in it.

| Part | Count | Shared with later Biomes |
|---|---|---|
| Large drawings: stone, silt, timber | 3 | Stone and timber |
| Single stones for rubble | 8 | All |
| Edges, crumbs, crack between kinds, grass, roots | 14 | All, recoloured |
| Cracks (3 stages), aim frame | 4 | All |
| Brass ore: 3 scraps, socket, 2 splinters, glint | 7 | Socket, splinters and glint |
| Built stone, timber and brass: Block, cap, back wall | 9 | All |
| Platform | 3 | All |
| Natural back walls and torn edge | 4 | Half |
| Far cave behind holes below ground. The city must be set out anew: [the view behind](#the-view-behind), 11 pictures in all | 2 | Yes |
| Street lamp, lampcaps, pot, chest, drain pipe, spare flame, spare wick | 14 | Most |
| **Total** | **about 68** | **about 50** |

A later Biome then needs about 15 to 25 new parts: 1 or 2 large drawings, an ore, a back wall, a far view and its own props.

## The view behind

By the Art Director, 2026-12-24. **On paper and in one test picture; nothing here is in the game.** The picture: [view-behind.png](look/view-behind.png): the street in the Bright, the west end in the Dim, high up, and a hole in a cave wall. Its shapes are stand-ins, the Artist draws the real ones. [view-behind.mjs](look/view-behind.mjs) holds the list of layers, and paints and measures all that is said here.

**The idea:** above the ground you always see the same three things: the city, the one great clock, and behind them the wave that stands still. Below the ground there is no city, only older arches going down.

### The layers, from far to near

**Follows** says how much a layer goes along with the camera, as in `RoomLook`: 1 stays with it, as if endlessly far away; 0 stays in the World. It counts sideways and up and down. *G* is the height of the street, 80 in the first World. **"Seen from the street" means: with the camera's middle at G + 5.** At any other height each layer has moved by its share.

| Layer | Shows | Follows | Its place, seen from the street | Comes again after |
|---|---|---|---|---|
| `sky` | Dark above, pale at the horizon | 1 | Fills the screen | – |
| `wave` | The standing wave: dark water, a curling lip, thin foam that hangs down | 0.97 | Its crest 9.5 above G | 60 Blocks |
| `clock-tower`, `clock-hands` | The great clock on its tower. **Only one** | Its own rule, below | Its middle 7.5 above G | Never |
| `city-far` | Thin pale towers | 0.85 | Tops 3 to 8 above G | 40 |
| `city`, `city-lights` | Towers with windows; the lit windows are a picture of their own | 0.7 | Tops 2 to 7 above G | 48 |
| `roofs` | Steep roofs and chimneys, close by | 0.45 | Tops 1.5 to 4 above G | 64 |
| Ground and back wall | | 0 | | |

- **`mist`,** one soft strip, lies before `city-far`, before `city` and before and over `roofs`, and moves with the layer behind which it stands. So it is palest just where the players are, and the foot of a tower is never seen.
- **The clock's own rule:** it stands `6 x (camera - middle) / (half the World's width)` Blocks to the other side of the screen's middle. *Middle* is the middle of the World's width, which is also where players start. Should a World ever start elsewhere, its start column counts instead, and the clock never goes further out than 6. At the west end it is on the right, at the east end on the left, at the start in the middle. So in a World of any width it is always on the screen, and always points the way home. Up and down it follows by 0.95.
- **The hands are pictures of their own.** In step 1 they stand at one minute to midnight. When time comes, they turn, and the moon dial gets its place on the clock.
- Each PC does this for its own camera. Nothing is sent.

### How it repeats without a seam

- A layer is drawn so that its right end runs on in its left end. What reaches over one end is drawn at the other end too.
- **Every layer is wider than a 16 : 9 screen** (25 Blocks), so nothing is seen twice at once. No screen shows more than that ([decision 66](../decisions.md)): a wider one gets dark bars. The cave is only seen through holes, which are much narrower than its 32. Sky and mist are stretched to any width. The same towers come back after 160 Blocks of walking, the roofs after 116, `city-far` after 267, and never all together. That is enough for 400 Blocks, and for 2,000, where each Biome brings a view of its own.
- In Unity: one flat shape for each layer, two repeats wide, the picture set to repeat sideways, and moved on by a whole repeat when it runs out. Two pictures laid side by side can show a hair-thin line.

**Today's five pictures were made for one room.** Measured, as the step from the right end to the left end, beside the steps between neighbours inside the picture (0 to 255):

| Picture | At the seam | Inside, on average | Can it be used |
|---|---|---|---|
| `far` | 1.7 | 2.3 | No seam, but every repeat would bring a second clock |
| `city` | **5.5** | 1.0 | **A seam:** a tower is cut in two. Cut to columns 16 to 1892, between two towers, it repeats. Good enough as a stand-in while programming |
| `mid` | 3.0 | 0.6 | No. It is the inside of a hall |
| `beams` | 0.0 | 0.1 | Only inside a hall |
| `near` | **8.6** | 1.5 | No. It is the hall's window |

**They stay as they are, for the Belfry.** There they must be **cut off at the inside of the frame**, 28 x 13. The room's camera never sees past its walls today, but in the World you walk up to it from outside, and its hall would hang in the sky.

### Above and below

- The first World ends at 120, so the camera gets to 113, 33 above the street. Going up, the roofs sink out of the picture first, then the city, until its tops are at the lower edge of the screen. **The wave and the clock stay.** So nothing more is needed above the city, and the High Spray (from step 7) works with the same layers. Near the real Great Clock the far one fades out.
- **The World's height decides city or cave,** not the camera: **the city begins at the row where daylight may come in,** one above the lowest ground surface of that World (`skyFrom` in the rules of light). Six rows lower and below it is the far cave, and between them one fades into the other. If the lowest surface is 76: city from 77, cave up to 71. One row for both, so a hole that shows the whole city also lets in its light. (Changed on 2026-12-24 with the Lead Programmer; before it was 72 and 66.)

### The Bright and the Dim

**The same pictures, in less light.** The Dim multiplies each layer, as amounts of light (linear), by 0.27 red, 0.32 green and 0.42 blue. `city-lights` are not dimmed, so the windows seem to come on. **The clock's face keeps 0.36 of its light in all three colours,** and over its last 0.4 Blocks before the rim (2.9 to 3.3 from its middle) it goes over into the tower's three numbers. At full light it looked like a moon stuck on the sky and was brighter than the pale line on tops. Its hands are dimmed like the tower. No second set of pictures, no memory. The change takes 30 seconds. **Step 1 has no time, so there it is always the Bright.** Weather later uses the same three numbers and the strength of `mist`.

| Lightness (0 to 1), without players and ground | Darkest | Middle | Lightest |
|---|---|---|---|
| Street, Bright | 0.36 | 0.46 | 0.71, the clock |
| Street, Dim | 0.25 | 0.32 | 0.57 |
| Far cave | 0.31 | 0.41 | 0.47 |

Ground is ink, 0.18, and the pale line on tops 0.91. **So the view is always lighter than the ground and darker than its lit edge.**

How strongly day lights what stands in front of the view: [How bright a picture is shown](#how-bright-a-picture-is-shown). The pale line must stay at least 0.15 lighter than the view right behind it.

### Through a hole in a back wall

- **You see the far cave:** two layers of old arches, `cave-far` (follows 0.85) and `cave-near` (0.6), with mist between them. **Tall slim pillars run through the whole height of the picture,** so it repeats up and down as well, every 16 Blocks, for any depth. Pointed arches span from pillar to pillar at uneven heights, some broken off, some gaps left open; the openings are at least three times as high as wide. (My first rule, arches pointed above and below that grow out of each other, came out as a net of fish scales.) They are placed from row G / 2, 40 in the first World.
- No clock, no windows, no wave. A lit window down there would look like somebody to visit.
- **The hole shines by itself, faintly,** also where no lamp is lit. It is not a light: it lights no ground and no wall and does not count for Mobs or for the rules of light. So the darkness is laid over ground, back walls and things, but not over the view. A Mob in front of a hole is seen as a dark shape, and that is welcome.
- **The first World has no such holes yet:** its maker puts a back wall in every cell below the street, and nobody can take one down before step 2. My wish to the Level Designer: **one torn hole in each of the 14 large chambers,** 5 to 9 wide and 3 to 5 high, at least 2 above the floor, not behind a ledge or a hook. Without them the far cave need not be drawn for step 1.
- A window in a house shows only its own painted light, not the view.

### Never taken for ground, a danger or a hook

1. **No level edge longer than 1 Block.** Towers end in points, roofs are steep, arches are pointed, the wave has foam only where it is steep. In the test picture the longest is 0.8 Blocks. My first wave had an even pale crest, 2.4 Blocks level, and looked like a path.
2. **Nothing in it is ink, and nothing has the pale line.** Those two mean ground.
3. **Always a little soft:** blurred by at least 2 pixels at 1920 x 1080. What you can touch is sharp.
4. **No red, pink, violet or orange, no cyan, no diamonds, no teeth, no open rings.** The clock is the one round thing. It is never drawn over the players, and it does not turn like a Toll. The nearest reserved colour in the test picture is the thread's, 13 away; less than 8 counts as the same.
5. **Lights are pale gold, smaller than a player's lamp,** and never closer than 2 above the street.
6. Nothing in it moves by itself, except the clock's hands and, later, thin mist. What moves is alive.
7. No layer lies **in front of** the players in the World. The dark drapes of the Bell's room stay there.

### What must be drawn

Sizes repeat exactly and divide by four, so they can be packed.

| Picture | Blocks | Pixels | Graphics memory | Work |
|---|---|---|---|---|
| `sky` | screen | 4 x 512 | 0.01 MB | New, a colour run |
| `wave` | 60 x 20 | 1440 x 480 | 0.88 MB | **New drawing** |
| `clock-tower` | 10 x 16 | 640 x 1024 | 0.83 MB | The clock's face exists; its tower is new |
| `clock-hands` | 2 x 8 | 128 x 512 | 0.08 MB | Cut from the face |
| `city-far` | 40 x 9 | 1920 x 432 | 1.05 MB | Today's towers, set out anew |
| `city` | 48 x 11 | 3072 x 704 | 2.75 MB | Today's towers, set out anew, without windows that are lit |
| `city-lights` | 48 x 11 | 1536 x 352 | 0.69 MB | The lit windows alone |
| `roofs` | 64 x 6 | 4096 x 384 | 2.00 MB | **New drawing** |
| `mist` | screen x 8 | 4 x 256 | 0.01 MB | New, a colour run |
| `cave-far` | 32 x 16 | 1536 x 768 | 1.50 MB | **New drawing**, repeats both ways |
| `cave-near` | 32 x 16 | 2048 x 1024 | 2.67 MB | **New drawing**, repeats both ways |
| **All** | | | **12.5 MB** | 11 pictures, 4 of them really new |

- **Memory is worked out, not measured:** packed as BC7, one byte for each pixel and a third more for the smaller copies. The Bell's room takes 11.4 MB today, so both together are **23.8 MB**. That is small beside the 1 GB we allow the game, so nothing has to be loaded and thrown away while walking.
- **What may cost more is drawing,** because the layers cover the screen several times over. Nobody has measured that on this PC. If it is too slow, leave out `mist` before `city-far` first, then `city-far`.
- **A later Biome** brings its own `city` and `roofs`, or its own two cave pictures: about 5 MB. Sky, wave and clock stay the same everywhere.

**In this order:** the sky, `city`, `roofs` and `mist` make a street. Then the clock and the wave. The cave last, once holes are decided.

## The test cave

[`look/cave.txt`](look/cave.txt), 32 x 18 Blocks, the same in every picture. One Block is one letter.

| Letter | Meaning |
|---|---|
| `#` | Stone, natural. Firm: the thread holds it |
| `q` | Stone cut on a slope: solid on the side of its two solid neighbours. The World maker puts these at single steps, so what you see is really solid |
| `h` | Timber: the crushed beams of a sunk house. Firm: the thread holds it. The older pictures A, B and C show stone here |
| `d` `s` | Rubble, silt. Loose: the thread does not hold |
| `v` | Brass ore in stone |
| `x` | Half dug: a cracked Block. Stone at the left, silt at the right |
| `=` | Timber platform |
| `B` `b` | Built by a player: wall, and back wall |
| `t` | Dug by a player: a tunnel 2 high |
| `.` | Air with a natural back wall behind it |
| `w` | Air with no back wall: you see far down into the city |
| `o` `L` `m` | Hook, street lamp (post on the floor), lampcap |
| `W` `R` | Wick standing, Reed digging |
