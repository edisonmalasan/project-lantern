# Places, part two

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the Level Designer for section 2 of [QA's check](coverage-user-list.md) and for what the newer sheets ask of the World. **Nothing is built or tried; numbers are guesses, except that the rectangles of section 1 pass a script.**

## 1. Places for the new bosses and towers

### A Small World, west to east

`x` 0 to 1999 west to east, `y` 0 to 599 bottom to top. Layers: Low Fires 0 to 99, Deep Halls 100 to 279, Under-streets 280 to 419, Roofline 420 to 499, High Spray 500 to 599. Ground in the flat places is at `y` 450: that row is the ground itself, and a player stands in 451. So on the street a place with a shell has `y` 449 (its floor is rows 449 and 450), and an open place or a house has `y` 450.

| Columns | Surface Biome | Below it |
|---|---|---|
| 0–159 | Wave's Foot | – |
| 160–299 | Locked Library | the Library, down to the Deep Halls |
| 300–659 | Frost Yard; Windy Roofs above | Wheelhouse, Candle Works |
| 660–1239 | Lamp Streets; start at 1000; the Great Clock high above | Heartworks, Works halls |
| 1240–1359 | Lampcap Green | Sunk Streets |
| 1360–1599 | Salt Flats | Salt Galleries, Cisterns |
| 1600–1859 | Wild Glasshouse | the Star Machine |
| 1860–1999 | Wave's Foot | – |

The seed may mirror the whole World (`x` becomes `2000 − x − wide`). The **Library half** is Library and Frost Yard; the **Glasshouse half** is Salt Flats, Hanging Rain and Glasshouse.

### The reserved rectangles

Outer size: the boss sheet's inside, plus a shell 2 thick all round, plus any floor to dig. They are reserved **before** caves are cut. `x`, `y` is the lower left Spot.

| Place | For | x | y | Wide | High | Layer | Within | Inside | Soft floor | Reached |
|---|---|---|---|---|---|---|---|---|---|---|
| Shore | The One That Got Away | 4 | 425 | 140 | 50 | Roofline | – | 140×50 open | 0 | walk west; fish from the shore |
| Sea Gate | Long Patience | 1930 | 430 | 34 | 46 | Roofline | – | 30×42 | 0 | walk east |
| Library | the whole tower | 180 | 250 | 80 | 230 | Deep to Roofline | – | shell | 0 | front door at street level, west of the steps; beside it the slot for returned books |
| Reading room | Overdue | 206 | 270 | 28 | 46 | Deep to Under | Library | 24×42 | 0 | down through the Library |
| Front steps | House Rules | 268 | 449 | 44 | 24 | Roofline | – | 40×20 | 0 | street; open until woken |
| Loading ramp | Special Delivery | 330 | 450 | 24 | 10 | Roofline | – | 24×10 open | 0 | street |
| Start | the start | 990 | 450 | 21 | 13 | Roofline | – | 21×13 open | 0 | – |
| Crooked house | Nobody Home | 1040 | 449 | 20 | 12 | Roofline | – | 16×8 | 0 | street, two doors |
| Belfry | Old Hush | 1090 | 449 | 32 | 17 | Roofline | – | 28×13 | 0 | street, two doors |
| Exchange | Wrong Number | 700 | 425 | 40 | 26 | Roofline | – | 36×22 | 0 | stairs down from the street; its roof is the street |
| Fairground | Once Around | 1450 | 449 | 54 | 20 | Roofline | – | 50×16 | 0 | street; open until woken |
| Windy rods | Brass Contrary | 460 | 500 | 44 | 26 | High Spray | – | 40×22 | 0 | up the Windy Roofs |
| Great Clock | The Keeper, All Hands | 978 | 560 | 44 | 28 | High Spray | – | 40×24 | 0 | the lift |
| First tower | Steel | 218 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Half tower | Shot | 718 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Third tower | Spark | 1218 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Hour tower | Flock | 1718 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Candle hall | Great-Uncle Gulp | 560 | 360 | 44 | 30 | Under | – | 40×16 | 10 | tunnel from the Candle Works |
| Dark Square | Tall Goodnight | 720 | 330 | 54 | 22 | Under | – | 50×18 | 0 | tunnel |
| Stitch hall | Follow the Pattern | 860 | 370 | 36 | 24 | Under | – | 32×20 | 0 | stairs under the Lamp Streets |
| Ice hollow | Dab | 1290 | 330 | 10 | 6 | Under | – | 10×6 open | 0 | tunnel from the Sunk Streets; Dab lies in ice in it |
| Ballroom | Shall We? | 1150 | 300 | 48 | 28 | Under | – | 44×24 | 0 | tunnel |
| Glass hall | Late Bloomer | 1640 | 370 | 54 | 48 | Under | – | 50×36 | 8 | down from the Glasshouse |
| Old Road | Neverback | outer half of the Dunes | surface | 72 | 22 | Singing Dunes | – | 60×18 open | 0 | an old road leads to it |
| Tank | The Little Minute | 1400 | 190 | 39 | 20 | Deep | – | 35×16 | 0 | tunnel from the Cisterns |
| Press hall | Stop Press | 660 | 150 | 40 | 24 | Deep | – | 36×14 | 6 | tunnel |
| Tower room | The Two Who Went Up | 980 | 250 | 40 | 26 | Deep | – | 36×22 | 0 | up through the Heartworks |
| Star Machine | the brass globe | 1690 | 150 | 80 | 80 | Deep | – | shell | 0 | door for the ring key, west side |
| Sun room | All About Me | 1706 | 166 | 48 | 48 | Deep | Star Machine | 44×44 | 0 | from the door |

**Check:** `python tools/places_check.py` reads this table: every outer size follows from inside and floor, all are inside the World and their layer, any two are 8 or more apart (so a tunnel fits), a room within another is wholly in it, the four towers stand one in each quarter, and the mirrored World passes too. `python tools/places_check_test.py` shows that each check can fail. **It does not show that the places can be walked to;** that is check C28 below.

**Crumb and Peg** are not in the table: Crumb lies straight under the start, and Peg's cellar hangs under a chamber that the seed picks. Both stand as in [the 800 × 240 World](first-world-maker.md#how-it-grows-into-the-small-world).

### Places that appear later

Not reserved, because they stand where the player or the sickness is.

| Place | When | Rule |
|---|---|---|
| Hold Still's street, 36 × 18 | third Stopped Hour | Needs no placed Block and no Base within 10. Natural Blocks inside step aside for the fight and come back after |
| Going Down's shaft, 24 × 18 | third Tired Chain | The same |
| Lost Property's stall | on the night | as before |
| Drip Night, open ground | the Event | flat open ground; the floor must still be diggable 8 deep |

### How the awkward ones work

- **Towers.** The default rectangles are kept empty by the maker and hold mist. If somebody has built there, or a Base is within 100, the Host takes another free 64 × 44 in the same quarter of the High Spray; if there is none, the tower waits and says why. **Chime rope:** from the tower down to 6 above the ground, a small platform every third row and a hook every 5, so no wings are needed and the test walker can climb it.
- **The porter** walks from the ramp to the far edge, about 1,650 Blocks. As the boss sheet says, he stands still while nobody is near (150 Blocks), so he costs the Host nothing then.
- **Hurry places** (Fairground, Ballroom): the Hurry's patches at the Turning Point start **in these two rectangles first**, unless a Base is within 60; then the boss can be woken there without the sickness.

## 2. The missing Biomes

Already answered elsewhere: counting Blocks, towns, remembrance, Biomes that players make, and spreading ([living World](living-world.md), sections 1 to 3).

### The two halves

The table of section 1 sets the last mirrored rules: the **Locked Library stands on the Frost Yard's side**, and the **Salt Flats and Hanging Rain on the Wild Glasshouse's side**.

### Salt Galleries (step 6)

The Salt Flats go down: under them, in the Under-streets, halls the salt carriers cut.

| | |
|---|---|
| **Counts as** | Salt Flats, by the same 220 salt Blocks |
| **You see** | White halls, salt pillars, rails, hanging sacks |
| **Its rule** | Cut a pillar and its roof of salt falls, with the dust warning. A thread on salt leaves a crumb trail that shows the way you came |
| **Only here** | Rock salt (preserving), old cart parts; its own chest (section 6) |

### Lampcap Green (step 3)

A city park where the lampcaps got out, on the surface between the Lamp Streets and the Salt Flats, 120 wide. It is the **Lampcap ground** Biome that the counting already has (90 lampcap soil). Caps as tall as a house bounce you; in the Spray they let go spores that glow and do no harm. Lampcaps farm here or in any made patch.

### Sick Salt Flats and Frost Yard (with each sickness)

**All natural ground can turn, the same for all three evils** ([the list](living-world.md#creeping)): salt, ice, frost stone, root soil, sand and shell sand as well as stone and silt. So these Biomes can fall sick, and 150 sick Spots mix them as before. Each mix has one old Mob in a sick form and one find:

| Mix | What changes | Sick Mob | Find |
|---|---|---|---|
| Hush on ice | You no longer slide: everything holds still, also your speed | Posed Porter | *Small Winter* |
| Crumble on ice | A sheet cracks 1.5 s after you stand on it, and water below shows | Ice Snapper | *Light Step* |
| Hurry on ice | You slide faster | Skating Thief | *One Skate* |
| Hush on salt | Falling salt hangs in the air for 3 s before it drops | Still Lamp | *Paper Mobile* |
| Crumble on salt | Salt falls without being undercut, after the usual dust | Loose Rake | *Riddle* |
| Hurry on salt | Salt heaps bounce you | Bouncing Cart | *Salty* |

What each does, its warning and its odds: [six mixes](filling-gaps.md#2-six-mixes-a-sick-mob-and-a-find-for-each).

### Four more small Biomes

With the fifteen we have, these give one of our own for each of the fourteen on the list.

| Theirs, by job | Ours | Where, in a Small World | Its rule | Step |
|---|---|---|---|---|
| Sky islands | Drifting Roofs | High Spray, 3 to 5 | as before | 7 |
| Hollow trees | **Tower Tree** (new): a street tree as high as a tower, with rooms inside | Lamp Streets, 2 | Branches are platforms; its wood does not spread sickness | 3 |
| Buried monument | **Buried Pavilion** (new): a bandstand under the salt | Salt Galleries, 1 | Stepped roof; a lever in its middle lets the salt run out and uncovers the door | 6 |
| Desert pool | **Courtyard Fountain** (new): a walled yard with washing lines | Salt Flats, 2 | The only fresh water there; lines are hooks | 6 |
| Hives | Candle Works | Under-streets | as before | 5 |
| Marble halls | Sunk Ballroom | Under-streets | as before | 3 |
| Granite halls | Bank Vault | Deep Halls | as before | 5 |
| Spider nests | Moth Loft | Under-streets | as before | 5 |
| Glowing moss | **Dial Paint Caves** (new): spilled clock paint that shines | Deep Halls, 3 | They give light without lamps; touch it and you glow for 30 s, which some Mobs follow | 5 |
| Sword shrines | Stopped Shrine | any depth | as before | 3 |
| Cabins | Lamplighter's Room | cellars | as before | 1 |
| Meteorites | Fallen Clock Hand | surface | as before | 5 |
| Temple | Star Machine | Deep Halls | as before | 8 |
| The odd shimmer | Hanging Rain | Glasshouse half | as before | 3 |

## 3. What the World maker must do more

The rules of [the first World maker](first-world-maker.md) stay. A new step takes a **new number** (13 on), so it has its own randomness and old steps do not move. It runs where the column "after" says. **A saved World is never made again;** a later version adds only what a boss or Event itself places, the places in its kept rectangles, the water in its dry tanks and pools, and [the finds of a layer that wakes later](finds.md#the-two-layers-that-wake-later).

### Steps

**The rule** (the Producer's, 2026-12-24): **an old World never lacks anything the main road needs.** So the step-3 maker lays all ground, ores and tanks of the finished game, in all five layers. No Mob, plant or material of a later step appears early because its ground is there. A place with a kept rectangle is built when its version arrives, [in an old World too](first-world-maker.md#9-when-a-newer-game-opens-an-older-world). "Older World" below means a Small World made before the row's thing existed.

**#46** (the first World, 400 × 120) makes brass, cold iron and its own few places. **Nothing here changes it now,** and nothing here is asked for yet.

| No. | Laid from game step | Does | After | An older Small World | Differs from #46 |
|---|---|---|---|---|---|
| 13 | 2 | [The recipe for 800 × 240](first-world-maker.md#11-the-larger-world-of-step-2-800--240): the crooked house, a flat plot for Lost Property, Crumb under the start and Peg's cellar. The step's own draw is Peg's slot | 4 | – | new |
| 14 | 3 | Choose the sides (mirror or not) and lay the Biome columns of section 1 | 1 | has them | new |
| 15 | **3 (was: as built)** | **All five layers' ground:** Roofline, Under-streets, Deep Halls, and also the Low Fires (with the Foundry's ground) and the High Spray (the Windy Roofs' buildings), with every Biome's own ground and caves: Frost Yard, Salt Flats and Galleries, Wave's Foot, Wild Glasshouse, Cisterns, Wheelhouse, Heartworks, Lampcap Green | 2 | has all of it; Mobs and plants start when their version comes, and then the High Spray (step 7) and the Low Fires (step 8) get their pots, chests and flame | #46 has two layers and one chalk and stone mix |
| 16 | 3 | Keep **every rectangle of section 1**, filled with the ground or air of its place: no ore, find, tank or small Biome inside; a tunnel cut up to its door | 3 | has them | #46 keeps only the Belfry, the start and the houses, and saves no name for a rectangle |
| 17 | 3 | Small Biomes of step 3, by their counts; **the Great Pipe is one of them** | 5 | keeps what it has; later small Biomes are **only in a new World** | new |
| 18 | 3 | Traps, each only where [its whole size](filling-gaps.md#how-large-everything-is) is free and the way through stays open | 10 | has them; later kinds only in a new World | new |
| 19 | 3 | One starting patch of the World's sickness, 60 or more from the start | 10 | has it | new |
| 20 | 3 | **All ores, each in its Biome and depth:** brass, cold iron, blue copper, singing nickel, **clock silver (in the Low Fires)**; **700 Blocks of each mined metal** (350 bars). Cold iron: a third under the Sunk Streets, two thirds in the Frost Yard, from the start | 8 | has all of it | #46 lays brass (160 to 192) and cold iron (40 to 55) in one hard band |
| 21 | **3 (was: 4)** | **All tanks and pool basins, dry,** written in the Plan with the height to fill; sea water's basins marked | 7 | the water version fills them once; what a player built in one stays | #46 has no water or tanks |
| 22 | 5 | Tramway with its signal box; Stopped Hours or Tired Chains (three to begin with) | 17 | no Tramway; the Hours and Chains come anyway, one a day. The Candle hall's floor is now built with its place | new |
| 23 | **ground 3; places 6** | Salt Galleries, Frost Yard ramp: ground, so step 3. Library shell with **the slot for returned books, half a Block high, and four ordinary chests in the first room behind it**: built with Overdue | 17 | ground is there; the Library is built into its rectangle | new |
| 24 | 7 | Works halls, Glass hall, fairground (all kept rectangles); Drifting Roofs; **old mains**: 6 in a Small World, 9 in Medium, 12 in Large, in the Deep Halls and Low Fires, never within 30 of a kept rectangle | 17 | halls and fairground are built into their rectangles; **Drifting Roofs and old mains only in a new World** | new |
| 25 | **roots 3; places 8** | Star Machine, towers' mist, Great Clock: kept rectangles. **Twelve veins of silver roots**, 3 Blocks each, in the Wild Glasshouse, 8 or more apart, each with 40 Blocks of root soil round it: an ore, so step 3 | 17 | places are built into their rectangles; the roots are there | new |
| 26 | 8 | Special and secret seeds change the recipe **before** step 1 | – | a new World by nature | new |
| 31 | **3 (was: with the Low Fires)** | **Ember ore** ([below](#ember-ore-and-the-twelve-spare-flames)) | 20 | has it | new |
| 32 | 3 | **Spare flames** of a Small World: 12 in the Roofline, Under-streets and Deep Halls; a 13th and a 14th in Worlds made once the High Spray and the Low Fires have their content | 17 | keeps its 12, and gets 13 and 14 with that layer's finds | #46 has 1, in the first World |
| 33 | 3 | **Rare finds, 10, and the second spare wick** ([below](#the-rare-finds)) | 32 | has them | new |
| 34 | 3 | **Torn holes** in the back walls of natural chambers and caves ([the rule](first-world-maker.md#10-torn-holes-in-the-back-walls)) | 33 | keeps the walls it has | after #59 |

**Built with its boss, so never missing:** every place in section 1's rectangle table. **Only in a new World:** small Biomes of steps after 3 (Drifting Roofs, Buried Pavilion, Courtyard Fountain and the others of later steps), the Tramway, old mains. Nothing on the main road is among them. Their fixed things still turn up, in chests you have not opened: [what an old World lacks](finds.md#what-an-old-world-lacks).

**What is made during play** is not the maker's: the stripe of the Turning Point, Hurry patches, new ores after bosses, spare flames at a Falling Hour. Each has its own test.

### Checks

| No. | Game step | Question (yes passes) |
|---|---|---|
| C25 | 2 | Is there a flat open spot of 30 × 14, 40 or more from the start, for the stall? |
| C26 | 3 | Are the Biome columns in the order of section 1, or its mirror? |
| C27 | 3 | Is every reserved rectangle where the table says, and does nothing but its own stamp stand in it? |
| C28 | 3 | From the start, can the **digging** walker reach the door of each boss's kept rectangle and come back, with the pick of that boss's stage, through nothing harder than it digs? |
| C29 | 3 | Is every small Biome there in its count, each with its chest, and reached with a round trip? |
| C30 | 3 | Is no sick Spot within 60 of the start, and no trap within 40 of it? |
| C31 | 3 | Is each ore only in its Biome and depth, at least 700 Blocks of each mined metal (brass, cold iron, blue copper, singing nickel, clock silver)? [Where each lies](ticket-small-ore.md#31-which-where-how-much) |
| C32 | 3 | Does surface travel pass every reserved rectangle: a street over it, or a door on each side? |
| C33 | 3 | With every dry tank and basin filled to its height in the Plan, does each hold its water (no open side below that height), and does no pool stand in a doorway or on the way of C04 and C28? |
| C34 | 3 | Filled the same way, does every pool deeper than 3 have a way out? |
| C35 | 5 | Can Stopped Hours or Tired Chains be reached, three at least? |
| C36 | 6 | Has each half of the World its Biomes, and the Library a front door at street level? |
| C37 | 7 | Is the floor under each boss that wants digging soft as deep as section 1 says? |
| C38 | 7 | Is there ground beside the Wave's Foot shore for posts, 40 wide? |
| C39 | 8 | Has each tower a chime rope unbroken to 6 above the ground? |
| C40 | 8 | Can every main boss be reached **alone**, with no friend, wings or Accessory? |
| C41 | 8 | For each seed pair allowed by section 5 and seeds 1 to 100, do all checks pass within 20 attempts, or is the mix listed as failing? |
| C42 | 6 | Is the slot the only way into the Library before Overdue, and do the four chests stand behind it? |
| C43 | 7 | Does each old main have room for one swing round it, and is there free ground for its 8 veins, 30 or more from the start? |
| C44 | 3 | Has each vein of silver roots its 40 Blocks of root soil? |
| C55 | 4 | Is Dab's ice hollow there, under the Sunk Streets, reached with a round trip? (C45 to C54 are the [seeds'](seeds.md)) |

| C56 | 3 | Are there 30 veins of Ember ore, all in the Low Fires, none within 8 of a reserved rectangle, at least 6 in each quarter of the columns? |
| C57 | 3 | Do flames 1 to 12 stand as the table says, all between y 100 and 499, each reached as it says with nothing that a World of step 3 lacks? Are 13 and 14 there exactly when their layer has its content? |
| C59 | 3 | Do the 10 rare finds and the second wick stand as their table says, each in its nook and its distances? (C58 is the seeds') |
| C60 | 3 | Does the World hold the ground and ore of every row of [the main road's needs](#what-the-main-road-needs-from-an-old-world), in amounts that C31 and the Biome counting accept? |

C36, C37, C39 and C42 are asked when the place is built, in a new or an old World.

### Ember ore, and the twelve spare flames

**Ember ore.** A Small World has **30 veins of 4 to 6** (about 150 Blocks, so about 300 white slag: two players need about 180 for their gear, and Furnace Cooks drop it too). Rows 8 to 53 and 65 to 69 ([ticket 3b](ticket-small-ore.md#31-which-where-how-much)), veins 8 or more apart, at least 6 in each quarter (500 columns). It is laid in every new World from step 3 (step 31), though nobody can dig it before the pick of stage 7: a saved World is never made again.

**Spare flames: 12, and 2 more later** ([the finds sheet](finds.md); 10 can be used). Flames 1 to 12 stand in the Roofline, the Under-streets and the Deep Halls, which every World has from step 3, so no World is ever short: a saved World is never made again. Columns are those of the table in section 1 and mirror with the World.

| No. | Layer | Columns | Rows | Reached, with what step 3 has |
|---|---|---|---|---|
| 1 | Roofline, a cellar under the Lamp Streets | 660–850 | 425–445 | without digging |
| 2 | Roofline, a cellar under the Lamp Streets and Lampcap Green | 1150–1350 | 425–445 | without digging |
| 3 to 6 | Under-streets, one in each | 340–620, 760–960, 1240–1359, 1440–1600 | 290–400 | without digging |
| 7 to 12 | Deep Halls, one in each | 170–380, 480–660, 740–940, 1040–1200, 1300–1560, 1720–1850 | 110–270 | digging with a pick of stage 3 or lower |
| 13 | High Spray, from when it is made | 300–659 | 505–570 | with the thread, from a roof |
| 14 | Low Fires, from when they are made | 200–1800 | 10–90 | digging with that layer's pick |

Flames 13 and 14 are extra: from step 8 on they go into the bag, for undo water.

- Each stands on firm ground in a **nook open on one side to a cave or a street**, so that its light is seen before it is reached.
- Not in a reserved rectangle nor within 20 of one; any two are 150 or more columns, or 80 or more rows, apart.
- **Medium and Large Worlds** get their counts with the rest of their tables, after the measurement in Unity.

### The rare finds

**10 in every Small World** ([how many](finds.md#the-rare-find-how-many)), flames and wicks counted apart: Roofline 2, Under-streets 4, Deep Halls 4. The **second spare wick** (the first is the Dark Square's) is placed with them. Columns mirror with the World.

| No. | Layer | Columns | Rows | Reached, with what step 3 has |
|---|---|---|---|---|
| R1 | Roofline, a cellar under the Frost Yard | 360–640 | 425–445 | without digging |
| R2 | Roofline, a cellar under the Salt Flats and Glasshouse | 1500–1850 | 425–445 | without digging |
| R3 to R6 | Under-streets, one in each | 340–700, 900–1150, 1240–1450, 1700–1850 | 290–400 | without digging |
| R7 to R10 | Deep Halls, one in each | 300–480, 760–980, 1100–1300, 1440–1650 | 110–270 | digging with a pick of stage 3 or lower |
| Wick | Deep Halls, under the Wave's Foot | 1860–1990 | 110–270 | digging with a pick of stage 3 or lower |

- A chest on firm ground in a **nook open on one side**, so that it shines through the gap before it is reached.
- Not in a kept rectangle nor within 20 of one.
- Any two rare finds (the wick too) are **150 or more columns, or 60 or more rows, apart**; from any flame, **60 or more columns, or 40 or more rows**.
- A script of mine placed flames 1 to 12 and then these 11 by these rules, 2,000 times at random, and never got stuck. **It saw only the kept rectangles, not caves;** whether a nook is there to be had is for the maker's own check.

### What the main road needs from an old World

Checked 2026-12-24 from [recipes.json](../../tools/recipes.json): forges 2 to 8, the picks, one weapon upgrade a stage, and what wakes each main boss. **With the table above, nothing is missing.** It holds only as long as each row below is kept.

| Needed | From | An old step-3 World has it because |
|---|---|---|
| Timber, stone, brass, cold iron, blue copper, singing nickel, clock silver ore | ground | steps 15 and 20 |
| Magnet iron (Salvage Crane) | Wave's Foot | its ground, step 15 |
| Cogs, springs (Stilt Wheel) | Wheelhouse | its ground |
| Riveted plate (Tin Snapper), black water | Cisterns, the Tank | ground, dry tanks (step 21) that the water version fills; the Tank is built with its boss |
| Kite cloth, long string (Kite Warden); the Windy rods | Windy Roofs, High Spray | the High Spray's ground, step 15; **today's sheets would not have laid it before step 7** |
| Pale spring (Latecomer) | Heartworks | its ground |
| Tight spring (Humming Top) | the Hurry | patches made during play, at the Turning Point |
| Brass Moons, star gears | Star Machine | built into its rectangle |
| Lamp oil, scrap | pots; Moth Lamps and Trundlers without end | finds, and Mobs of the Roofline |
| The places of the main bosses that come after step 3: the Tank, the Sea Gate, the Windy rods, the three Works halls, the Glass hall, the Tower room, the Star Machine, the Library's front and the Great Clock | made with the World | built into their rectangles |

Nothing on the main road comes from the Low Fires. They are laid because the rule says all ground and ores.

**For the Lead Programmer:** C28, C32 and C41 on 2000 × 600 are slow with a walker that tries every cell. Walk chunk by chunk and stop when the target is met. Measure before promising 20 seconds.

## 4. Heights, now that players climb 17.5

**No lock of ours holds by height.** Since digging and building came in, a height was never a lock ([World](world.md), section 7). I went through what looks high:

| Place | Looks locked by height | What really holds it |
|---|---|---|
| Great Clock | far up in the High Spray | a sealed shell, opened by the lift; the Keeper also waits for The Quarters |
| The towers | in the sky | they do not exist until House Rules |
| Drifting Roofs and their chest | stage 6 | **nothing.** An early builder reaches them and gets Folding Wings early. I suggest: let them. It is a reward for a long climb |
| Locked Library | a tall tower | its walls cannot be dug, its door is shut until Overdue; no window can be climbed into |
| Star Machine | – | the ring key |
| Shelled boss rooms | ledges | a roof |

**Inside fights,** wings and stairs could skip a fight's way up:

| Fight | Risk | Rule |
|---|---|---|
| Follow the Pattern | the thread is meant to be the way to the card | the card is **punched by tugging it with the thread**, however you got up there |
| Long Patience, replayed | the face at y 34 is a flight away | allowed; it is a replay with better gear |
| Brass Contrary, open sky | climb over everything | its frame has a top, as every frame |
| Two Who Went Up, All About Me | wings shorten dodges | allowed: wings fill only on ground or thread |

**Pin Cellar:** its Accessory is crossed by thread. Its roof is 5 above the pins, so there is no room to glide over. Keep it low.

## 5. The five seed pairs

A pair is greyed out only when one of the two changes **cannot happen at all.**

| Pair | Clash? | Why, and what happens |
|---|---|---|
| High Water + Dry City | **No** | Dry City takes away pools; the sea still comes up |
| Long Night + Bright Burns | **Yes** | There is never a Bright. "The sun never comes up" |
| Bare Streets + One Roof | **No** | The roof's own tree is part of the start, not a street tree. It drops seeds, so timber never runs out |
| Dry City + Wax Works | **No** | Dry City empties every pool, wax ones too. Rain, traps and furniture stay wax |
| No Sky + Bright Burns, or + Loud Sky | **No** | There are still 8 Blocks of sky above the ground; both can happen there |

So one new line for the screen, and four pairs the UI/UX Designer can let be.

**Two things these showed:**

- **Bare Streets + One Roof relies on tree seeds** (felled trees drop them, step 5). Seed choices come in step 8, so they will be there.
- **No Sky keeps every place where it is:** the street becomes a gallery, and the high places become hollows in the rock ([seeds](seeds.md#no-sky)).

## 6. Finds: what lies where

**Where, land by land, since 2026-12-25: [all lands in one table](lands-table.md).** The places named here are the city's old Biomes; the numbers hold.

**The sheet that names a thing's source stays right.** Where the [gear sheet](gear-and-growing.md) makes a thing by hand or drops it from a Mob, a chest here is a **second road**, from the thing's own step on. Odds are the Game Designer's.

### One fixed thing in each small Biome's chest

| Rule | |
|---|---|
| **First chest** of a kind that you open in a World | **Surely** the thing in the table below. If you own it already: the next in its circle ([undo water](gear-and-growing.md#6-undo-water)) that you do not own, or two Tunings to choose from |
| **Each further one** of that kind, for a "second road" | 1 in 5, with Luck, for the next in the circle, or what [the odds table](filling-gaps.md#3-odds-of-the-second-roads) names. Otherwise an ordinary chest of its layer |
| **Not before its step** | If the World lacks the place, or you had opened the chest before the game had the thing: [what an old World lacks](finds.md#what-an-old-world-lacks) |
| **Each player** | has their own contents and their own count |

| Small Biome | Its chest | The first one holds | Source |
|---|---|---|---|
| Lamplighter's Room | tin trunk | *Grumpy Box* | weapons |
| Sunk Ballroom | music chest | *Shadow Show* | weapons |
| Old Tramway | signal box locker | *Crossed Threads* | weapons |
| Pin Cellar | pin box | *Second Step* | weapons |
| Drifting Roofs | roof box | *Folding Wings* | weapons |
| Dark Square | a bare hook | a spare wick | World |
| Stopped Shrine | the figure's hand | its tool | World |
| Candle Works | wax-sealed crate | *Oven Mitts* | second road |
| Moth Loft | moth-proof press | *Newspaper Hat*; *Midair Pause* 1 in 8, certain at the 16th | second road; gear |
| Lampcap Cellar | lampcap basket | *Chalk Bag* | second road |
| Glass Cave | crystal case | a Gem Lamp, the shape by seed | second road |
| Bank Vault | deposit box | *Small Change* | second road |
| Great Pipe | grating box | *Door Hook* | second road |
| Hanging Rain | floating hatbox | *Drinking Straw* | second road |
| Fallen Clock Hand | hub box | *Plumb Bob* | second road |
| Tower Tree | knot hole | *Sapling Popgun* | second road |
| Buried Pavilion | bandsman's case | *Back Stove* | second road |
| Courtyard Fountain | peg bag | *Duckboards* | second road |
| Dial Paint Caves | painter's satchel | *Night Light* | second road |
| Salt Galleries | carrier's chest | *Butter Dish* | second road |

### Other chests

What lies beside the thing in this table: [what a pot and a chest hold](finds.md).

| Chest | Holds |
|---|---|
| Any ordinary chest | *Bent Farthing*, 1 in 40, certain at the 80th |
| Under-streets | *Low Note* |
| Deep Halls | *Marble Run* |
| Banded, Wheelhouse and Cisterns | *Long Swing*; in the Deep Halls also *Second Wrist* |
| Hour chest, Heartworks | *Backwards Key* |
| Great Wild Glasshouse hall, in the crown | *Third Step* |

### Locked chests late in the game: six Biome chests

They stand in the Locked Library's deep shelves, which open with Late Bloomer. Each holds **one weapon that is found nowhere else**, Midnight Rarity, stage 7 ([all six](filling-gaps.md#1-the-six-biome-chest-weapons)). It gives it surely, to each player once in each World; a second time, two Tunings for it.

| Chest | Key from any Mob in | Holds |
|---|---|---|
| Glasshouse | the Wild Glasshouse | *Runner Bean* |
| Frost | the Frost Yard | *Cold Storage* |
| Salt | the Salt Flats or Galleries | *Pinch of Salt* |
| Hush | a Hush | *Thin Air* |
| Crumble | a Crumble | *Give Way* |
| Hurry | a Hurry | *In Advance* |

- **The key:** 1 in 300 from each Mob there, certain at the 600th, only after Late Bloomer. Luck counts, and the count of misses goes with you ([decision 46](../decisions.md)).
- As all our keys: yours for good, no bag place, never used up, opens that chest in any World.
- A World has one evil. **For the other evil's key, play in a World that has it,** or in one with Both Troubles. The key then works at home.

## What I doubt

- The layout is paper. Only the rectangles are checked; whether the walker reaches them in a made World is not.
- Reserving later bosses' rectangles in early Worlds costs cave space, about 3% of a Small World.
- The exchange under the street and the two open places on the street may look like holes or lots. The Art Director should see them.
- The six keys are a long hunt, about an hour each; 1 in 300 is a guess.
- Medium and Large Worlds have no rectangle table yet. The same order, spread wider, should work, but nobody has checked.

## For others

- **Game Designer:** the six Biome weapons, the sick Mobs and finds of six mixes, odds of the second roads, Salt Galleries' and Lampcap Green's materials.
- **Game Director:** whether early Folding Wings may stay (section 4).
- **UI/UX Designer:** one new greyed pair, Long Night with Bright Burns.
- **Lead Programmer:** later rectangles reserved from the start; slow checks on a Small World.
- **Writer:** the names of the four new small Biomes and the chests.
- **Art Director:** looks for the four small Biomes, Salt Galleries, Lampcap Green.
