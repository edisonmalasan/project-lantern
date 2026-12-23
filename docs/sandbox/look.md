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
| Far cave behind holes below ground; the city exists | 2 | Yes |
| Street lamp, lampcaps, pot, chest, drain pipe, spare flame, spare wick | 14 | Most |
| **Total** | **about 68** | **about 50** |

A later Biome then needs about 15 to 25 new parts: 1 or 2 large drawings, an ore, a back wall, a far view and its own props.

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
