# Ticket drafts: the World maker makes the five lands (Q20), and falling sand (Q21)

By the Level Designer (AI), 2026-12-25, for the Producer. **Paper only:** no seed has run, every number is a choice or a guess. Two tickets, **2b** and **2d** of [step 2](step-2.md).

**[#72](ticket-meadow.md) needs only slice 2b-1 below,** from its slice 2 on. Its slice 1 needs nothing.

## Ticket 2b. Rules: the World maker makes the lands side by side

**What to build:** the 800 × 240 recipe: [section 11](first-world-maker.md#11-the-larger-world-of-step-2-800--240), with [#72](ticket-meadow.md) in the middle and the Whitewood and the Singing Dunes at the sides ([where they lie](lands.md#where-the-lands-lie)). Rules only (`Lantern.Rules`).

**Needs:** 2a (the Blocks), [#66](https://github.com/edisonmalasan/project-lantern/issues/66) (the counting). Slice 2b-1 needs neither, only the meadow soil Block.

**Not in it:** sky, music, Mobs, water, what the hall and the tomb do in a fight.

### The map

Side `L` is columns 2 to 207, side `R` is 592 to 797. **The seed draws which is the Whitewood,** apart from the draw that mirrors the Meadow. The slot columns of section 11 fit the lands exactly: 0 to 3 are `L`, 4 to 11 the middle, 12 to 15 `R`.

| Chamber row (inside) | Slots 0–3 | Slots 4–11 | Slots 12–15 |
|---|---|---|---|
| 156–174 | side land, 4 | Sunk City, 8 | side land, 4 |
| 120–140 | side land, 4 | Sunk City, 8 | side land, 4 |
| 84–104 | Caverns, 4 | Sunk City, 8 | Caverns, 4 |
| 48–68 | Caverns, 4 | Caverns, 8 | Caverns, 4 |

64 places, less 3 Lampcap Cellars and 1 Lamplighter's Room: 60 chambers, as before. [The lands](lands.md#where-the-lands-lie) say 16 chambers for the City; its fixed place (rows 80 to 176) holds 24, and this follows the rectangle. The chambers are built the same either way. **Game Designer: object if row 84 should count as Caverns** (then the rectangle ends at row 112).

| Area | Ground | Rows |
|---|---|---|
| Long Meadow | meadow soil ([#72](ticket-meadow.md)) | surface down to 177 |
| Sunk City and Caverns | stone, as today | below |
| Whitewood | **snow** 3 to 6 deep on **frozen soil,** ice in patches; wall of its own | surface down to about 112 |
| Singing Dunes | **sand** 2 to 8 deep on **raw sandstone;** wall of its own | surface down to about 112 |

- **4 in 5** natural Blocks of an area count for its land ([which count](lands.md#which-land-a-place-is)); the rest is stone and ore.
- The side surfaces stay in 186 to 196, no step over 2, and are at 190 in columns 200 to 215 and 584 to 599.
- **Rubble patches, silt and stream beds, pipe mouths:** only in City and Cavern ground. The 48 to 72 pipe mouths are 3 in each of 16 to 20 City chambers.
- **Brass, cold iron, pots, heaps and flat stones:** the whole width, as before. **Timber:** the Meadow alone holds section 11's 177 tree cells; firs come on top.

### Where two lands meet

A line that starts at column 208 or 592 and **wanders up to 8 columns to each side, by 1 at most from one row to the next.** The same under the side lands, between rows 108 and 116, against the Caverns.

- The line changes **only the kind of natural ground,** never a shape, a cell of air or anything handmade. **A piece of #72 wins** over it (the pond may reach column 591).
- Trees of both lands may stand up to 16 columns past column 208 or 592.

### Landmarks, hall and tomb

Each is drawn once and mirrored with its side. Columns are for `L`; for `R`, a place at `x`, `w` wide, stands at `800 − x − w`.

| Thing | Size | Where | What it is |
|---|---|---|---|
| **Frozen waterfall** | 20 wide, 16 above the ground, ice | Whitewood surface, columns 60 to 79 | A cliff with a passage 3 high behind it, so nobody needs to climb or dig to reach the edge |
| **Ribs of a giant** | 24 wide, 14 high, five arches | Dunes surface, columns 60 to 83 | You walk between them; a hook under two arches. Bone Block if 2a has one, else raw sandstone |
| **Ice hall** | 40 × 14 outside, shell of 2, ice | one of the 4 Whitewood chambers of row 156, instead of it | two doors, one ordinary chest |
| **Tomb** | 24 × 10, cut sandstone, shell of 2 | one of the 4 Dunes chambers of row 156, instead of it; a burrow leads to it | one door, one ordinary chest |

Their two chests are two of the 18 ordinary ones, not extra.

### What else changes in section 11

- **Peg's slot** is drawn from 4, 5, 10, 11 (3, 12 and 13 are side land now). Then Peg is 100 columns or more from Crumb, above [the 80](world.md#6-how-the-computer-makes-a-world).
- **Lampcap Cellars:** all three in City places of the two upper rows.
- **Entrances:** five. The near one, west and east as #72 says, and slot columns 1 and 14.

### The slices

**2b-1. The size and the areas** (small; #72 waits for this one only). The recipe 800 × 240: rows of slots as a list, areas with their columns and ground, the Belfry, the start, Crumb's pocket and the reserved rectangles. The sides are plain stone for now, at row 190. Sets `World.LowestGround` (the lowest row of the surface, basins too) and the fixed places: Sunk City columns 208 to 591, rows 80 to 176, and the Belfry.
*True of seeds 1 to 100:* 800 × 240; Belfry, start and `C` where section 11 says; the middle area is free for #72 to fill; both values are set and survive saving and opening.

**2b-2. Chambers and City.** Section 11 in the middle: chambers, ways, Cellars, Peg, crooked house, finds.
*True of every World:* checks C01 to C25 and C61 to C65 with this recipe's numbers; C15 is 60 chambers.

**How 2b-2 is cut** (Producer): **a.** the four rows of chambers, the three Cellars, the Lamplighter's Room, all ways and the five ways down; **b.** Peg's cellar; **c.** loose ground and ores; **d.** the finds; **e.** the checks. Decided in a: the first World and this one use the same code, with the rows of slots as a list. The three ways down of the Meadow run through its burrows into the City; a floor of Platforms lies in them where a burrow comes by. The entrances in slot columns 1 and 14 stand anywhere in their column until 2b-3 gives the sides their surface. The Lamplighter's Room may be under any land, in the lower two rows. In c: no silt and no stream bed lies over a way that comes up through a floor, no rubble touches a way (so no fall ever shuts one), and the Meadow's own stone holds no ore and no rubble. In d: one of the 20 chests is in a den, in place of one in an upper chamber; glowbuds grow in the Meadow only, as its herb; heaps lie across the whole width; pots stand in the burrows and dens too; the chest of the chamber under the near way down goes elsewhere where the den's chest is too near to all of that chamber; the Street Lamp may be in the Meadow's soil; the beds are the 6 of the three cottages. In e: the corners are cut off the ceilings, and the maker throws away every larger World that fails one of C01 to C25 or C62 to C65. C61 is about the holes in the back walls (step 34), which no World has yet; it comes with them. Of trees only the timber is counted, and a step in the ground may be 3, as at a bank and the pond.

**2b-3. The two side lands.** Ground, surface, walls, trees, plants, chambers cut in their ground, the ragged line.
*True of every World:* 4 in 5 as above; no line steps sideways by more than 1 a row or strays over 8; no side chamber has a loose ceiling (the thread holds it); from the start the walker reaches both World edges and comes back **without digging;** **no Block that falls rests on air.**

**How 2b-3 is cut** (Producer): **a.** the ground, still level: snow on frozen soil with patches of ice, sand on raw sandstone, patches of stone in both, a wall of its own behind each, and the ragged lines against the Meadow, the City and the Caverns; **b.** the pieces that stand on it ([slices 2 and 3 of the places](ticket-lands-places.md)), with trees and plants once #81 has them; **c.** roads and ways down (slice 4 there). Decided in a: it is the last step before the finds and changes only the kind of a Block, so nothing that was cut or drawn before moves. On the grass the line is at column 208 and 592 exactly, and wanders below. What stands on the Meadow's grass keeps the soil under it, and a handmade place keeps its stone. **At a way there is sandstone where sand would lie,** so no fall ever shuts one, and no sand lies over air. A chamber's roof may be stone, frozen soil, ice or sandstone, never ore, snow or sand.

**2b-4. Hall and tomb.** (The waterfall and the ribs are drawn pieces now, see [the places of the lands](ticket-lands-places.md); the fixed columns above no longer hold.)
*True of every World:* each stands once, whole, overlapping nothing; from the start both are a round trip **with digging,** their doors passable without.

**2b-5. The lands are lands.** The check the maker runs on itself.
*True of every World:* at every standing Spot of the surface and of side chambers that lies **more than 32 columns inside a land** (and not in a fixed place), `LandTable.Real.At` says that land, and a tenth more counting Blocks than the land needs are in its window: **330** (within 24 columns of the World's end 300; the Meadow below ground: 220 meadow soil).

**Decided while building it** (Producer): this is check **C66,** which the maker asks of every larger World, in the sides from the road's row up and in the Meadow from its burrows up. The first guess was 400 Blocks, but at the ends of the World half the window lies outside it. So there, within 24 columns of the end, just the 300 will do: seed 42 has 319 in its last columns. Elsewhere, over seeds 1 to 40, the fewest were 344 of the 300 needed in a side land, and 348 of 200 in the Meadow's burrows. A tenth is what one land must be ahead of another before the picture changes, so a little digging never ends a land.

**Over many seeds,** with all slices in: 1 to 100 all succeed within 20 attempts; of 1 to 1,000, 950 or more at attempt 0. **One whole World under 20 seconds on the development PC;** the side lands under 3 of them (guess). GitHub logs every time and fails only over 60.

## Ticket 2d. Rules: sand and rubble fall (Q21)

Q21 was the Lead Programmer's; the Producer asked me. **Lead Programmer: the messages and saving are a proposal, change them.** It keeps [loose ground](world.md#loose-ground): rubble falls when undercut, as sand does; silt, snow and sandstone hold.

### The rule

| | |
|---|---|
| **What falls** | Sand and rubble (salt when it comes): one mark in the line of `BlockType`. Placed or natural |
| **When** | Only when a Spot **becomes empty:** dug, broken, or a Platform taken. The Host looks at the one Spot above. Nothing is ever scanned, and a World does not move on opening |
| **What holds it** | Any Block or Platform below. A Block that **an object stands on or hangs from** stays, and so does a protected Spot (and a Base, when there are Bases) |
| **How** | **Straight down only.** No sliding to the side, so no avalanche: one dig brings down one column. The falling Block keeps no slope |
| **Warning** | Dust, 0.5 s |
| **Speed** | Gathers to 16 Blocks a second (guess) |
| **How much** | One column moves as **one piece, 16 Blocks at most;** the rest follows 0.5 s later. **32 pieces** in the air in the whole World; more wait in turn |
| **Landing** | On the first thing that holds. An object counts as ground, nothing is broken by it. Loose items there move up on top |
| **In the way** | A player in the column is pushed to the nearest space and loses up to 10 health once per piece, leaving at least 1. **Lift a Mob onto the landed column** without damage. Keep its horizontal position if the whole body fits. Under a low roof use the nearest clear space it fits in, left on a tie. If trapped, leave the obstructing Blocks as loose items instead. Never bury it or award a kill. Test a pair of Mobs under one piece, a low roof and a sealed pocket, including when saving |

**The World while it falls:** the Blocks leave their Spots when the piece starts and are written at the bottom when it lands. **A save never holds one in the air:** the Host lands them all before it copies the World.

**What a Guest gets:** the usual `Changed` for each Spot emptied and filled (8 of sand: 16 messages), and **one new message** for the picture: column, lowest row, how many, kind, landing row. Their PC draws the dust and the fall. A Guest who joins during a fall sees the hole and then the sand. `Messages.Version` goes up.

**Cost for four players (worked out, not measured):** each dug Spot is one look upwards. Four players dig some 8 Blocks a second; under the deepest made sand (8) that is at most 64 Blocks a second moved and about 130 `Changed`. If the Host cannot carry it, [step 2's fallback](step-2.md) holds: only the column right over a dig, one at a time.

**Decided with slice 2** (Producer, 2026-12-25):

- **A pipe mouth is empty** for what falls. What lands in it shuts the pipe, as a placed Block does.
- **Put over a hole, it falls too,** as in Terraria.
- **An object taken away lets fall what lay on it:** a pot that breaks, a chest you pick up, a Street Lamp, a Grumpy Box.
- **It lands where it comes to:** if somebody digs or builds under it meanwhile, that counts. Nobody can put a Block, an object, a Street Lamp or a Grumpy Box into its room while it falls. If something gets there all the same, the Blocks that have no room lie on top as things.
- **A boss's ground holds still,** while he sleeps and while he fights. What falls onto it from outside in a fight is a thing afterwards.
- **A save lands also what still waits,** so no sand hangs in a World that is opened again.

### Sand and the ways you need

- **A made World has no falling Block on air,** anywhere.
- **None inside a reserved place,** and none as floor, wall or ceiling of a shaft, entrance or way between chambers. So the ways a player needs never hang on sand, and the walker does not have to know about falling.
- Whatever a fall closes later, sand or rubble, **the first pick opens.** No fall can shut anybody in for good.

### Slices

1. **Where it lands** (pure): World and Spot in, pieces out. *Tests:* a column of 3; a gap; 20 is 16 and then 4; a chest above holds it; silt and snow stay; nothing at the side moves.
2. **The Host's turns:** warning, speed, the queue of 32, the save. *Tests:* no Block is made or lost over 10,000 random digs; a save during a fall opens with all of them.
3. **Messages:** a Guest's World equals the Host's after the falls, also when joining in the middle.
4. **Bodies and picture** (Unity): hurt, push, dust.

**True of every made World** (seeds 1 to 100): the three lines of "Sand and the ways you need"; no sand in the Meadow or the City.

**Order with 2b:** slices 1 to 3 need only 2a's sand. Build them any time before 2b-3 reaches players.

## What I doubt

- Side lands 206 wide with a landmark may feel small. No one has walked them.
- Straight-down sand makes thin standing walls of it beside a dig. If that looks wrong, sliding is a later rule and a much dearer one.
- 2a must name the Blocks exactly once: **the meadow soil of #72's slice 2 and the grass of 2a are the same Block.** Whoever comes first adds it.
