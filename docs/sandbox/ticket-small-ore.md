# Ticket 3b: the ores, the dry basins and the torn walls of the Small World

Written 2026-12-29 by the Writer Designer (AI), for the Producer, the Level Designer and the Lead Programmer. Branch `docs/ticket-small-ore` from `docs/small-city`. **On paper. Nothing here is built or played.**

**In one sentence:** `3b` puts into the ground of [3a.2](ticket-small-ground.md) what players dig for, hollows out the basins that will hold liquids one day, and tears holes into the back walls, so that a World made in step 3 lacks nothing later.

**Sources:** [step 3](step-3.md) (row 3b, section 4), [its places](places-step-3.md#dry-today--3b3-c3334), [its numbers](step-3-numbers.md#ore-light), [places two](places-two.md#steps) (steps 20, 21, 25, 31, 34), [the metal chain](crafting-and-home.md#1-the-chain-stage-by-stage), [the Plan](ticket-small-world.md), [liquids](liquids.md), [torn holes](first-world-maker.md#10-torn-holes-in-the-back-walls), and `LayOres` with its checks in `Rules/Making`.

**It needs** 3a.2 whole: the chambers, the City's row, the side lands and the great places must stand before a vein looks for room.

---

## 1. What it makes, and what it leaves

| `3b` makes | It leaves |
|---|---|
| Brass and cold iron: enough for four players' gear of step 3 | Blocks and Items of metals from the sky and from Mobs |
| Ember ore and silver roots, which no pick of step 3 opens | What ember ore does when it is dug (step 8a), silver that grows (8a) |
| The brass drawn in the Mother Lode's room | Her fight and its rich vein of cold iron (3p) |
| Four basins in the Low Fires, the lake under the second Lampcap Cave, the Cisterns' Tank: **dry,** with steps to climb out | Every liquid. The cave over the lake (3g), the way to the Tank (3a.3) |
| How far each ore glows | Its colour in the picture (Art Director) |
| Torn holes in the back walls of ordinary chambers | The far cave seen through them |
| Blue copper, singing nickel and clock silver | Forges and picks for them |

The tunnels to later doors (row 3b, part 1) are [3a.3's](ticket-small-ground.md#1-what-it-makes-and-what-it-leaves). Sickness and traps (C30) come with 3f and 3C.

---

## 2. Numbers asked for

All **next free at the merge.** I claim none.

| Kind | How many | For |
|---|---|---|
| Maker steps (`Chance`) | 4: cold iron, ember ore, silver roots, the three later metals | Brass keeps 9, as in today's Worlds. Torn holes keep **34**, which their own sheet gave them. One number for each ore, so that a change to one moves no other |
| `BlockKind` | 6: ember ore, silver roots, root soil, blue copper ore, singing nickel ore, clock silver ore | At the end of the enum |
| `ItemKind` | 2: root soil and blue copper ore | What no pick opens yet gives nothing yet, so it needs no Item |
| `Saves.KnownKinds` | one higher in each slice that adds a kind | The failing test says so |

**No** new `SaveFile.Version`, Plan format, message, `Messages.Version` or `LandKind`. The veins are not written into the Plan: they are Blocks, and the checks count Blocks.

---

## 3. The ores

### 3.1 Which, where, how much

Rows and columns are those of the World with the Belfry to the east, before it is turned.

| Ore | Pick | Where | Veins × Blocks | In the World |
|---|---|---|---|---|
| **Brass** | 1 | Stone of the Sunk City (682–1107 × 270–406): **24** veins, the first 3 within 60 columns of the start | 24 × 10–12 | |
| | | Stone of the Caverns, rows 70–292: **48** veins, 12 in each quarter of the columns | 48 × 10–12 | **720–864** |
| The Mother Lode's own | 1 | As drawn | | 24 more |
| **Cold iron** | 3 | Deep under the City, 682–1107 × 70–132: **30** veins | 30 × 8–11 | 240–330 |
| | | The Whitewood's frozen soil and ice, 470–673 × 300–400: **60** veins | 60 × 8–11 | 480–660 |
| **Ember ore** | 7 | Low Fires, rows 8–53 and 65–69: 8, 7, 7, 8 veins in the quarters | 30 × 4–6 | 120–180 |
| **Silver roots** | 7 | Big Green, 1348–1647 × 300–406: 12 pockets of root soil, 7 × 7, with the vein in the middle | 12 × 3 | 36 |

Quarters: 2–499, 500–999, 1000–1499, 1500–1997.

**How these fit the approved numbers.** [C31](places-step-3.md#nooks-and-checks-for-the-maker--3a2ac-3a-3b) asks for 700 of each mined metal. [3F](step-3-numbers.md#3f--one-forge-grows) splits the iron into 234 deep and 466 in the Whitewood. The number of veins is chosen so that **even the smallest veins give more:** 720 brass, 240 and 480 iron. The Lode's 24 are not counted for the 700. Ember and roots are C56 and C44 as approved. The later metals have 72 veins of 10 to 12 each, so 720 to 864: section 7, slice 3.

**What the sheets say differently, and what I chose**

| | |
|---|---|
| Cold iron lies "in hard ground deep in the Caverns". But in the Small World the hard band is at rows 2 to 38, in the Low Fires | It lies in the Caverns, in plain stone. **The ore itself is hard** (pick 3), so it refuses just the same. A beginner digs up to it, sees it and is told to come back. The hard band has none |
| Ember "in 8–55 or 63–69". The Low Fires road has its floor at 56 and is open to 62 | 8–53 and 65–69, inside what is approved: two Blocks of ground stay under and over the road |
| Today's maker keeps cold iron below the hard band (C13) | In Small C13 asks it only of hard stone. Where iron may lie is C31's |

### 3.2 Enough for four, and nothing too early

**Enough.** [The chain](crafting-and-home.md#1-the-chain-stage-by-stage) counts 270 bars, 540 ore, for four players who make everything of one stage: three pieces of Armour, two upgraded weapons, a pick and their part of the forge. The poorest World has 720 of each metal, a third more. What is left over buys a Clock Bench (4 bars) and great lamps (6 each).

**Not too early.**

| | Can a new player take it? | What locks the next step |
|---|---|---|
| Brass | Yes, with the first pick, as today | Forge 2 |
| Blue copper | Only with the Bell pick | Forge 4, which needs the bitten iron of the evil's boss. Nothing uses the ore before |
| Singing nickel, clock silver | No pick of step 3 opens them | Picks 5 and 7, from later bosses |
| Cold iron | No. Bell pick, from Old Hush | Old Hush: his bronze makes both the pick and Forge 3 |
| Ember ore, silver roots | No pick of step 3 opens them. A Popper digs only up to hardness 2 | Step 7 |

A refused dig changes nothing, not the light either.

### 3.3 Where no ore may lie

A vein takes only natural firm ground of its own box: Stone, or in the Whitewood FrozenSoil and Ice. **Never:**

1. inside a place of the Plan, or one Block beside it: footprints, later halls, basins, approaches, nooks;
2. in a road, a drift, a passage, a burrow or a shaft, nor in the **two rows over it and the two rows from its floor down,** nor in one column beside a shaft. So digging ore never opens the road's roof over somebody and never leaves a pit in it. At a road ore begins in the third row: the pick reaches it, and it glows;
3. in the two rows over a chamber, where the hooks hang (as today). In a chamber's side walls and floor it may lie, for that is where one finds it;
4. in a great place, a drawn piece, Peg's cellar, a special room. The Lode's brass is drawn, not strewn;
5. under something that falls: the Spot above an ore Block is not of a kind with `Falls`. Then no vein brings down rubble when it is dug;
6. beside another ore of any kind, so that each vein is one of its own.

Ore is firm and takes the place of firm ground. So S1, S2 and S4 cannot change through it, and they are asked again all the same.

**Ember** besides: 8 Blocks or more from every reserved place and every other ember vein (the larger of the two distances counts). Roads and shafts keep rule 2.

### 3.4 The first veins are found

Counted: with the first three veins anywhere in the City near the start, **470 of 1000 Worlds have none of them within reach of anything one can walk.** The brass "near the start" is there, but nobody sees it.

**So the first three brass veins, and the first three of deep iron, begin at a Spot within 4 Blocks of a road, passage, chamber or shaft.** List all such Spots of the box that are allowed, in rows and then columns, and draw one. In 1000 Worlds the list never had fewer than 1,365 for brass and 1,061 for iron. All other veins try at random as today, up to 200 times.

---

## 4. The basins

**Nothing is filled in step 3.** No liquid, no level in a cell, no Block that stands for one. A basin is air with steps in it. The Plan already knows the kind and the line of each fill, and the version that brings liquids reads them there. A player may build in a dry basin: what they built stays, [as decided](places-two.md#steps).

| | Place | What `3b` cuts |
|---|---|---|
| **Four basins** | (180, 680, 1180, 1680; 20), 40 × 14 | The bowl as [drawn](places-step-3.md#dry-today--3b3-c3334), its landing, its shaft up to the road at 56. **And three open rows over it,** see below |
| **The lake** | (1520,166), 64 × 22 | The two bowls as [drawn](places-step-3.md#the-lake-below-the-second-cave--3b3-now-sixty-of-us-in-4a), the divider of three columns, both shafts from 184 to 190 |
| **The Tank** | (1330,194), 39 × 20 | 1332–1366 × 196–211 empty. Platforms five wide on both sides at 198, 201, 204, 207, 210. A way out at the left: 1330–1335 × 211–213 |

**Two gaps in the sheets, found by walking the drawings.** Both answers are **Trial** until the Level Designer has looked:

- **A basin has a lid.** Its drawing ends at row 33 and "the roof stays open", but the Plan reserves nothing over it, so natural ground lies on the rim and **nobody gets from the bowl to the landing.** Cut rows 34 to 36 over local columns 2 to 39, up to the landing. Then one walks in and out on both sides. No place of the Plan is there.
- **The Tank has no opening.** "Feet 211 into the top of the stair" needs rows 211 and 212 through the wall, and the shell begins at 212. The opening above gives three rows, stays four above the line at 207, and touches only the left end of the shell.

**What nobody can walk to yet.** The lake's shafts end in the floor of the second Lampcap Cave, which is stone until 3g.1. The Tank's approach is 3a.3's. So `3b` checks both from their upper ends, and **S2 does not ask for them until those slices do.** Somebody who digs in finds an empty hall and climbs out by its steps.

Fixed walls are natural ground, not Frame: anyone can dig a hole into a basin, and then it will leak. That is wanted.

---

## 5. Torn holes

As [their sheet](first-world-maker.md#10-torn-holes-in-the-back-walls) says, step 34: sizes, edge, order of draws, "no room is no failure". For Small:

- **Which:** each ordinary chamber, in the Plan's order, whose inside is 20 × 8 or more. Not a Cellar, the Lamplighter's Room, Peg's, a great place, a house or anything the Plan keeps.
- 6 Blocks or more from the mouth of each nook, though the nooks are cut later: the Plan knows them.
- `SkyFrom` stays as 3a.2 sets it, above the highest hole. A hole is not open sky.
- After the chambers are fitted out and rough, before the turn. It is only a missing back wall: a turned hole is a hole.

---

## 6. How it is made

1. **The basins** come with the great places (step 7 of 3a.2), before any chamber. Mark their open rows, too.
2. **The ores** come after loose ground (8) **and after the side lands' ground.** Today they come before it. In Small the snow would then have no iron, for that ground only takes the place of Stone.
3. In this order: brass, deep iron, the Whitewood's iron, ember, roots, later metals. Then torn holes, finds, slopes, turn.
4. **A table, `SmallOres`:** Block, box, ground, veins, size, which quarter, which of them begin at a way. `LayVein` and `Patch` do the work as today. Only the question "may it lie here?" gets the new points of 3.3. A vein without room is `NoRoom` with its name.
5. **`IsAboveAChamber` asks every chamber for every Spot.** Mark those rows in the mask of 3a.2 once instead, and the rows of 3.3 with them. The answers for today's Worlds are the same.
6. **The Lode:** Small reads `v` as brass from now on, in the stamp and in C67 together.

**400 × 120 and 800 × 240 do not change by one Block.** They keep their `LayOres`, their numbers and their place in the order. The six fixed numbers and the one of 100 seeds of [3a.2](ticket-small-ground.md#4-how-todays-worlds-stay-the-same-to-the-block) hold it.

**The same seed gives the same World.** Small's own three fixed numbers change with slices 1, 2, 3, 5 and 6, on purpose. Take the new ones from GitHub, Linux and Windows. Nobody has a Small World until its lands have their ground.

**Older saves:** a World is never made again. A Small World saved by a developer before `3b` has no ore and opens as it is. A file from before a new kind opens; a newer one in an older game says that it is newer.

**Time and memory.** The limits of [3a.2](ticket-small-ground.md#5-size-time-and-who-can-measure-it) hold for both tickets together: 5 s and 300 MB above the baseline. `3b` adds no list as large as the World: a flood runs on a copy of one basin (at most 64 × 22). I expect little, for a vein took 17 tries at most and 2 to 5 on average for the worst of each World. **Measure it all the same:** the job `small` prints the time of ores, basins, holes and their checks each on its own. If together they take more than 0.3 s, look before going on.

### The checks

| | In Small from now on |
|---|---|
| **C07** | 24 brass within 60 columns of the start, and three veins that begin within reach of a way |
| **C13** | Hard stone only in the hard band |
| **C31** (instead of C14) | 700 of each mined metal at its proper place, without the Lode: brass and cold iron from slice 1, blue copper, singing nickel and clock silver from slice 3; the iron at least 234 deep and 466 in the Whitewood. Each on its own: extra in one place excuses nothing in the other |
| **C33** | On a copy: each fill holds at its line. No doorway, road or boss's way is in a fill |
| **C34** | From the bottom of each dry basin one walks out: 3 up, 5 across, no dash and no thread. Platforms do not hold liquid |
| **C44, C56** | 12 veins of 3 roots, each with 40 root soil round it, 8 apart. 30 of ember, in their rows, 8, 7, 7, 8, 8 apart and 8 from what is reserved |
| **C61** | The holes, as in their sheet |
| **C65** | With its brass line, 510 |
| **C66, C67** | As before: the iron takes ground away from the snow, and the Lode has its brass |
| **S3** | A built basin is compared with its drawing, everything else kept with natural ground |
| **S6, new** | **No ore outside its box, and none where 3.3 forbids it.** Asked from the finished Blocks and `WorldPlan.Small`, not from what the maker remembers |

---

## 7. Slices

Each is merged alone. Lists: `tools/rules/breaks/small-ore-N.toml`, with Small's fixed numbers in `does_not_count`. All tests of the ticket together: **at most 10 s in `rules`,** on the two Small Worlds that 3a.2 makes once for all, and on small drawn ones.

### Slice 1: brass and cold iron

The table, the mask, brass, iron, the Lode. C07, C13, C31, C65, C67, S6.

1. *Given* both Small Worlds, *then* there are 720 to 864 brass without the Lode and 24 in it, 240 to 330 iron deep and 480 to 660 in the Whitewood.
2. *Given* a World with 699 brass and 700 iron, *then* C31 fails for brass; the other way round for iron; with 700 each it passes. With 233 deep and 500 in the snow it fails.
3. *Given* a drawn World with one road, one shaft, one chamber and one nook, *when* 200 veins of each size are laid from fixed seeds, *then* no Block lies where 3.3 forbids it, written out in the test row by row: the second row over a road never, the third does occur.
4. *Given* rubble with stone under it, *then* the Spot under the rubble never becomes ore; under snow it may.
5. *Given* a box where only one Spot is within reach of a way, *then* the first vein begins there. With none it is `NoRoom` "a vein of brass at a way".
6. *Given* the real World, *then* brass pick 2 is refused by iron and the Block stays; pick 3 takes it and gives one ore.
7. The Whitewood has iron in FrozenSoil and Ice, none in Snow, and C66 holds with 330.
8. The Lode stands as drawn with its brass, turned or not. The six numbers and the 100 seeds as before.

*Planted mistakes:* the iron is laid before the snow; one row over a road instead of two; the floor of the road may be ore; one column beside a shaft is forgotten; a nook is not asked; rubble over ore is allowed; the first veins go anywhere; the Lode counts for the 700; the two parts of the iron are added up; brass reaches above 292 outside the City; brass goes down to row 42; the quarter is not asked; one quarter gets a vein less.

*Unity later:* nothing new, both Blocks exist.

### Slice 2: ember ore and silver roots

Three Blocks, one Item, `KnownKinds`. C44, C56.

1. *Given* the table of Blocks, *then* ember and roots have hardness 7 and are firm, root soil 1 and gives itself. All three are natural, so sickness can turn them.
2. *Given* Bell pick 3 at each, *then* it is refused and nothing changed. A Popper beside them leaves them.
3. C56: 29 veins fail, 7 in the first quarter fail, two veins 7 apart fail and 8 pass, 7 from a basin fails and 8 passes, a vein at row 54 or 64 fails.
4. C44: a vein with 39 root soil round it fails, with 40 it passes.
5. *Given* a pocket beside the Glass Hall, *then* it keeps one column away. No pocket makes a land: the place stays the Caverns or what it was.
6. There and back through `Saves`, and through a Chunk to a Guest.

*Planted mistakes:* hardness 3; ember gives brass already; only one of the two distances counts; ember may touch a basin; the quarters are 8, 8, 7, 7; the pocket is 6 wide; roots lie at the pocket's edge; the kinds stand in the middle of the enum.

*Unity later:* three looks in the sheet `plain-blocks.json`. Ember needs "do not touch" at a glance, its warning is a glow that breathes.

### Slice 3: the metals of later steps

| | Pick | Where | Veins × Blocks |
|---|---|---|---|
| Blue copper | 3 | 48 in the Caverns, 70–292, by quarters; 24 under the Big Green, 1356–1639 × 300–400 | 72 × 10–12 |
| Singing nickel | 5 | Bottom of the Caverns, 70–132, by quarters | 72 × 10–12 |
| Clock silver | 7 | Low Fires, 8–53, by quarters | 72 × 10–12 |

1. 720 to 864 of each in its place. C31 fails at 699 of any one of the five with the others at 700, and passes with 700 of each.
2. Blue copper can be dug with the Bell pick and gives its ore. No recipe takes it, nobody buys it, and its card ("What is this for?") names no use. The two others are refused.
3. A World with them keeps S6 for all six.

*Planted mistakes:* C31 leaves out one of the three; blue copper counts as cold iron; nickel has hardness 3; clock silver lies in the Caverns; blue copper is for sale.

*Unity later:* three looks, one icon.

### Slice 4: how far they glow

One number for each Block in `BlockType`, read by `LightPicture` and handed to `Light` as its `glowOf`: brass and cold iron 1, ember and roots 3, and 2 for blue copper, nickel and clock silver.

1. The approved [table](step-3-numbers.md#ore-light), each kind alone in the dark: at the source, the last lit, the next.
2. A refused dig leaves the readings; a successful one makes the row 0. Beside a lamp the stronger one alone counts.
3. The border of a land changes nothing. `Light` without a provider is as dark as today. Nothing is sent.
4. **Glow is no lit lamp:** where Mobs may appear, warmth, thieves and rooms are as without it.
5. A Spot of ore that has not come to a Guest's PC does not shine.

*Planted mistakes:* one more or one less; the ore still glows after it is dug; stone glows; dropped ore glows; an ore keeps Mobs away.

**This one shows in today's Worlds too:** their brass will be seen in the dark. Their Blocks do not change.

*Unity later:* the Art Director's colours for ore light, and whether reach 1 is seen at all on a real screen.

### Slice 5: the dry basins

The three drawings as `SideDrawing`s, their cuts, C33, C34, S3.

1. *Given* each drawing, *when* it is flooded to its line with Platforms open, *then* it holds: 324 cells in a basin, 768 and 144 in the lake, apart.
2. *Given* one side missing at the line, or a hole under a step, *then* it leaks and C33 names it. A two-high passage through the divider joins the lake, which holds.
3. *Given* the World, *then* one walks from the road at 56 down each basin's shaft to the bottom and up the other side, and home. With the three open rows closed, C34 names the basin.
4. The lake: from either bowl to both rims and to the upper ends of both shafts. The Tank: from the bottom to (1329,211) and back.
5. The Plan before and after is the same, byte for byte. Turned round, the lake's small bowl is on the left.
6. *Given* the World opened again, *then* the fills are in the Plan and the basins are air.

*Planted mistakes:* the lid stays on; one step is missing; a step is solid; the fill runs one row higher than the wall; the divider is two wide; the lake is not turned; Platforms hold liquid in the flood; the Tank's door is below its line; a basin is filled.

*Unity later:* nothing now. Liquids are a later slice with its own rules, messages and picture.

### Slice 6: torn holes, and the whole measured

Step 34 for Small, C61. Then the job `small` over 200 Worlds, with the times of section 6.

1. *Given* each size from 5 × 3 to 9 × 5, *then* no straight side is longer than 2 and the hole is one piece.
2. *Given* a chamber where only 5 × 3 fits, it gets that; where nothing fits, none, and the World stands.
3. Clear of ledges, hook, sides, floor, ceiling, and 6 from each nook's mouth.
4. With a hole in the highest chamber no daylight comes in, and nobody counts as outdoors there.
5. **200 Worlds:** 95 of 100 attempts with a Plan pass, no `NoRoom` for an ore in any of them, 5 s, 300 MB. Print the fewest and the most of each ore.
6. The three fixed numbers of Small, new.

*Planted mistakes:* a Cellar gets one; a hole at the hook; a straight side of 3; a World fails without room; daylight falls in; ore's `NoRoom` is not printed.

*Unity later:* the [view through a hole](look.md#through-a-hole-in-a-back-wall), which has its own sheet.

---

## 8. Counted on paper

A script outside the repository, the one of [the Sunk City](small-city.md#2-how-it-was-counted): Plans of seeds 1 to 1000, Belfry to the east, with the chambers of 190, 304 and 386, and then all veins by the rules above.

| Of 1000 Worlds | Fewest | On average | Most |
|---|---:|---:|---:|
| Brass, without the Lode | 768 | 792 | 812 |
| Cold iron, deep | 268 | 285 | 305 |
| Cold iron, Whitewood | 536 | 570 | 595 |
| Ember ore | 136 | 150 | 166 |
| Blue copper · nickel · clock silver | 770 · 765 · 767 | 792 | 812 · 816 · 814 |
| Free stone for brass in the City | 37,315 | 38,166 | 38,929 |
| Free ground for the Whitewood's iron | 13,054 | 13,600 | 14,006 |
| Tries for the hardest vein of a World | | | 17 of 200 |

- **No World failed for an ore,** also with all six metals in it. So `3b` costs no attempt. The 1000 Worlds took 1,335 attempts, all lost while the Plan is drawn, before any World is made.
- **Room is no problem anywhere.**

**Veins one can dig from a way,** without a tunnel (a Block of it within 4 of a road, passage, chamber or shaft):

| | Fewest | On average | Most |
|---|---:|---:|---:|
| Brass, of 72 | 6 | 14 | 26 |
| Deep iron, of 30 | 3 | 5 | 10 |
| The Whitewood's iron, of 60 | 11 | 22 | 35 |

The rest is for those who dig, and for *A Nose for It*. The Whitewood is the richest place for iron, as the chain says.

**Today's rule carried over as it is** (64 veins anywhere in stone from row 42 up) would give, on average, 5 veins in the Low Fires, 10 in the underground of lands that are still to come, 7 in the roof, floor or wall of a way, and only 5 in the whole City. In the poorest World 686 ore. So the table is needed.

**The densest iron:** at most 167 of the 1,617 Spots of a land's window, 109 on average. The Whitewood needs 330 that count. I expect C66 to hold, but the script does not see the snow's own stone, ice halls and lakes.

**The drawings,** flooded and walked: as in slice 5, tests 1 to 4.

### What the script cannot know

- **What lies in the way that it does not draw:** rough walls, rubble and silt, ledges and the dips of chamber kinds, burrows, special rooms' own sizes, pieces of the Whitewood that reach below row 400. Each takes a little room; there is more than twenty times the ground that is needed.
- **The real random numbers.** It uses today's way of growing a vein, but steps 57 and those asked for here do not exist yet. Single Worlds will differ, the shares will not.
- **Turned Worlds.** They are mirrored at the end, so the counts are the same; only the real maker shows that the turn forgets nothing.
- **C66, time and memory.**
- **Whether it is fun:** if five veins of deep iron are enough to notice, if brass at a road is seen, if 48 veins in the wide Caverns feel empty. In the City there is about one vein in 2,400 Spots of ground, in the Caverns one in 9,300. Today's larger World has about one in 1,900.

---

## 9. Answered by the Producer, 2026-12-29

1. **Blue copper, singing nickel and clock silver are laid now.** A World is never made again, so the maker of step 3 lays every metal that is mined. C31 counts all five. Blue copper can be dug early with the Bell pick: a riddle in the chest and no shortcut, for Forge 4 needs the bitten iron of a boss.
2. **Clock silver lies in the Low Fires,** rows 8 to 53. This World has no Heartworks ground.
3. **24 of the 72 brass veins lie in the City,** where the first evening is played.
4. **The first three veins of brass and of deep iron start at a way.** Today's Worlds stay as they are.
5. **Trial: three open rows over each basin's rim, and the way out of the Tank,** as in section 4. The Level Designer looks at both from 3 January 2027. The build does not wait. The Plan does not change.
6. **The ore glow is for all Worlds,** today's too. Only their picture changes, not a Block.

The older pages are corrected: C31, C56 and the two drawings in [the places of step 3](places-step-3.md), steps 20 and 31 and C31 in [places two](places-two.md), where the metals lie in [the chain](crafting-and-home.md#1-the-chain-stage-by-stage) and [the World](world.md), and row 3b of [step 3](step-3.md).
