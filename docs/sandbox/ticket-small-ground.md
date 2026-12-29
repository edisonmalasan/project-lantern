# Ticket 3a.2: the ground of the Small World (`2000 × 600`)

Written 2026-12-29 by the Writer Designer (AI), for the Producer, the Level Designer and the Lead Programmer. Branch `docs/ticket-small-ground` from `origin/feat/small-plan` (`a3929b46`). Section 5.4 now includes the first plain walks. The finished World is still to be measured and played.

**In one sentence:** [3a.1](ticket-small-world.md) says where everything will be, `3a.2` turns that Plan into Blocks with today's World maker, so that somebody can walk from the start to both ends, down to the bottom and home again.

**Sources:** [step 3](step-3.md) (row 3a, sections 4 and 5), [the places of step 3](places-step-3.md), [widths and depths](lands-fit.md), [the numbers of step 3](step-3-numbers.md), [the lands maker](ticket-lands-maker.md), [the chamber kinds](ticket-chamber-kinds.md), [the great places](ticket-great-places.md), and the code in `Rules/Making` as it is on that branch.

**It needs** 3a.1 slice 3 (the Plan in `WorldPlan.Small`, saved) before its own slice 3. Slices 1 and 2 can begin at once.

---

## 1. What it makes, and what it leaves

| `3a.2` makes | It leaves |
|---|---|
| The World of 2000 × 600: its edge, all ground up to row 420, open air above the surface except for the frame and what the maker builds | **3a.3:** the ways from a road to the doors of later halls, the walk past each and back with the right pick |
| The four roads, the eight shafts that join them, the dip under the Library | **3a.4:** the same seed opened again from a file, a Guest who joins, the sizes on real Worlds |
| The Long Meadow with all that stands in it, Crumb, the Belfry, the crooked house, the seed's seven shafts | **3b:** all ores, including the brass in the Mother Lode, the basins and the Tank, torn walls |
| The Whitewood and the Dunes: ground, drawn pieces, plants, the two ways at row 386, the ice hall and the tomb | **3A.2:** the 23 nooks and what lies in them |
| The Great Cave, the Old Mine, the Mother Lode | **3c, 3d, 3g, 3h, 3i, 3C:** their rooms, ground and traps |
| The shaft and landing in the Big Green (1600–1603) | The nook at the end of it |
| Ordinary chambers with their kinds, ledges, hooks and side passages; the finds of today | More finds than today's World has |
| Turning the finished World round | |

**What is reserved for a later slice keeps its natural ground or open air,** except where the Plan explicitly lets a road or another built place through. Check the part below the surface against its own land. A future tower in the sky stays air. The street crosses the Wheelhouse, the Dark Square, the Ballroom and the steam valve; the upper Caverns road the first shrine, the Webs, the Glass Cave, the Great Pipe and the spring plate; the lower one the Great Pipe, the second shrine, the Hanging Rain and the popper mine (and the Great Cave and the Old Mine, which are built here). Without the road through them nobody could walk. Each later slice puts its room round that road.

**Nobody is offered a Small World yet.** `Larger` stays what a new World is, until the lands that are plain stone here have their ground.

---

## 2. Numbers asked for

| Kind | Ask for | Why |
|---|---|---|
| Maker step (`Chance`) | **57**, one number | How wide and high each ordinary chamber is. Every other step has its number already: a step that today's World has too keeps it, as `WorldMaker.Larger.cs` says |

**No** new `SaveFile.Version` (23 of 3a.1 has the Plan), message, `Messages.Version`, `LandKind`, `BlockKind`, `ObjectKind` or `FindKind`.

---

## 3. How it is made: today's maker, not a second one

### 3.1 One attempt

`WorldMaker.Make(seed, WorldRecipe.Small)` is the same loop as today, up to 20 attempts.

1. **The Plan first.** Inside the attempt's `try`, before constructing `WorldMaker`, ask for `SmallPlan.Draw(seed, attempt, isMirrored: false, out why)` once. Null is `NoRoom` with that reason. Today the constructor makes the World at once. A rejected Plan should cost no World.
2. **West to east,** as if the Belfry were always to the right. Share the decision from step 56 with `SmallPlan.Draw` and keep the answer for step 4. A forced side overrides only this decision. Use the same attempt for the layouts, the ground and the Plan.
3. **The steps** of 3.3.
4. **Turn the World and its Plan round,** if the seed says so (3.4).
5. **Ask the checks** (section 6), of the World as the player gets it. A failure throws the whole attempt away. Nothing is patched.

After 20 attempts there is no World, and the player is asked for another seed, as today. An error of ours in one attempt is written down in `Faults` and the next attempt follows, as today; the runs over many seeds fail over it.

### 3.2 What binds today's steps to 800 × 240, and how it is loosened

I read every step. Most need nothing but other columns and rows.

| Today | Change |
|---|---|
| Meadow steps read their columns from `MeadowLayout.Parts`, their rows from `recipe.FlatRow` | None, if they get **the layout already moved.** `SmallLayouts` (new, small) moves each part by 485 or 505 and makes the dark wood 50 wide. `SmallPlan` has those numbers as constants: it uses the same function from then on, so that they stand once |
| `DeadTreeFrom = 10` and `PlantDarkWood` count for a wood 30 wide | They count from the part's own width: `(width − 10) / 2`. For 30 that is 10, as today |
| Side steps read `SideLayout`, and `recipe.Areas` for the ground | The layouts are turned to Whitewood west, Dunes east and moved by 482 and 508. Find each band by its columns. `LaySideLands` takes the first and last areas today, which in Small would be the two Shores. Move the planting ranges as well |
| `MeadowLayout.Mirrored` and the side layouts turn round in a World 800 wide | Not used here: the whole World is turned (3.4) |
| `StartColumn`, `StartFlat`, `CrumbPocket`, `Crumb` are fixed in the recipe | In Small the start is at 885 or 905. **The recipe is made for this Plan:** `WorldRecipe.SmallFor(plan)`, and `WorldCheck` gets the same one |
| `ChooseFixedPlaces` draws the Belfry's side | Small takes start, Belfry, pocket and Crumb from the Plan, and draws only the lamp's 3 to 6 columns, with the same step 3 |
| Chambers fill 16 × 4 places and are joined to their neighbours, row to row | **New code,** the only larger piece: 3.3, step 9. It uses `Cut`, `CutTunnel`, `CutShaft`, `LayPlatform`, `ChooseKinds`, `AddLedgesOf`, `AddHook` and `FitOutChambers` with Small's rows and missing slots. `KindsAt` needs the land at the chamber centre. `ChamberAt` can return null where a slot was skipped |
| `ChooseGreatPlaces` looks for a place | Small says where: `new GreatPlace(kind, left, floor, …)`; use `AddGreatPlace` for the insides and ledges. Stamp after laying the side lands, as in `RunLargerSteps`. For Small only, read `v` as stone in both stamping and C67 until 3b, following answer 6 |
| `IsReserved` asks every place for every Spot | A mask, one bit for each Spot, filled when something is reserved. The answers are the same. With 151 places and 1.2 million Spots it would otherwise be up to 180 million questions a pass |
| `LayPlatform` looks through all finds for each Spot | A set of the hooks' Spots |

The two last rows also make today's Worlds a little faster and may not change them by one Block.

### 3.3 The steps, in order

Numbers in brackets are the steps' rows of random numbers.

1. Reserve the named places, Belfry, start and pocket in the mask against incidental cuts. Let each step build its own place and the crossings the Plan allows. Keep the named rectangles in `Small` separate from the list used to find Peg's cellar. Keep mask and list in step on later reservations.
2. The surface: 420 everywhere, then the Meadow's hills (42) and the side pieces' own ground.
3. Fill the ground (2): stone, the edge, back walls. Then the Meadow's soil from 407 up (today's 177 + 230).
4. The Meadow: Belfry, green, house, cottages, mill, pond (43), stone patches (41), burrows with feet in 411–413 (45), leaving at least two Blocks over every tunnel and den up to the actual surface in each column, Crumb, start and lamp (3), plants (44).
5. **The four roads,** from the Plan: floor at 350, 250, 140 and 56, six clear above. The upper Caverns road dips to 228 between 152 and 247.
6. **The shafts:** the eight from road to road, the one at 900 on down to floor 2, the two of the dip, the Big Green's with its landing at 399, and the seed's seven with their drifts. Read the named bounds, including both parts of any turn. Reserve the two Flame approaches until 3A.2 at the actual floor of each nook, one row below its foot. Flame 1 at 399 has its floor at 398. All shafts are 4 wide with `CutShaft`, a Platform every third row counted from the lower floor, beginning anew at each road.
7. The ways at 386 under the side lands, then the great places at their fixed columns: ice hall 520, tomb 1302, Great Cave 530, Old Mine 710 with its lift to 250, Mother Lode 1010 with its shaft to 140 (54, 55 only for what they draw besides their place). The `GreatPlace` constructor takes feet at 387 for both side stamps, 141 for Cave and Mine, 89 for Lode. Check `Whole` against each reservation, including the Lode drawing's low row of −6. Check the lift and shaft against the drawings before stamping.
8. An unlit lamp stand (`FindKind.UnlitLamp`) at each stair foot outside the four named rooms.
9. **Ordinary chambers** (57): for each of the floors 190 and 304, slot by slot from the west: 20 to 40 wide, 8 to 14 high, centred in 48 columns beginning at 16 + 48 s. Passage to the nearest shaft along its floor, three high; if a chamber of the same floor lies on the way, the passage ends there, for that one goes on. At 304, if that passage is blocked, try the one to the next shaft on the other side. **Skipped,** without a new draw, if chamber or passage would cut anything reserved that is no road, or leaves less than one column to it. A chamber crossed by a shaft needs no passage. Check that a chain of chambers really reaches its shaft. A skipped neighbour cannot carry anyone there. One free slot at 190 is the Lamplighter's Room (46).

   **The City's row at 386** comes after them. Draw slots 14 to 22 from the same step 57. **Chamber 22 is at most 24 wide,** so that it ends at 1107, where the Dunes begin. **A chamber that is too high is made lower, not skipped:** while it with one clear row round it touches something reserved, take one row off the top, down to 8; only if 8 does not fit is it skipped. No random number moves. Why: [the Sunk City of a Small World](small-city.md). Leave a clear Spot beside each non-road reservation, including the actual Flame approaches. Join successive surviving chambers across the gaps, first and last to the side ways at 386. Keep a way through at every Meadow shaft. Fewer than 6 surviving chambers is `NoRoom` even if all their ways work. Six still need the following checks.

   Choose Peg first (13) from the chambers actually present in 14 and 15. Check the 12 × 8 cellar at 373–380, its connecting shaft, the reserved places, the seed's ways down (they are `Road` in the Plan) and the 100 columns from the start before choosing. Use the sole legal candidate if there is one. With neither, give `NoRoom` for Peg. `DigPegsCellar` today dereferences a missing chamber. Three other slots without a way down get Lampcap Cellars (46). Check the actual special room sizes with their walls before cutting. Then kinds (51), ledges (4), what is in them (52). A chamber has the kinds of the land that its middle is in. If it reaches over that land's border, the land's own snow, ice and sand lie only in the columns of the land; the rest of its floor is as in plain stone.
10. Rough walls (6), loose ground (8). None over a road, a shaft or a way of the Plan: nothing may fall into the way home.
11. The side lands' ground (48, 49), their pieces, niches (53) and plants (50).
12. Finds (10), slopes, `SkyFrom` as today, `LowestGround` **420** (the sheet's; today's maker takes the lowest dry ground, which a pond moves), the fixed places City and Belfry.

**"Floor" is the Block one stands on, in every sheet of step 3 and here.** Feet are one row higher. `Chamber.Floor`, `CutTunnel` and `CutShaft` mean the row of the **feet.** So a chamber "at floor 190" has `Floor` 191, and a road "at 350" is cut from 351 to 356. This is the likeliest mistake in the whole ticket; slice 3 has a test for it.

**What the bands get** in this slice:

| Band | Ground |
|---|---|
| Whitewood, Meadow, Dunes | As today, their own ground down to a wavy line at 293 to 300, so that from 300 up all of it is theirs |
| Shore, Library, Orchard, Big Green, Leaf Deep, Short Shore | Level at 420, plain stone. **They have no Blocks of their own yet** |
| All below | Stone. The hard band as today, up to a wavy line at 30 to 38: below every road |

### 3.4 Turning round

One function for the World and the Plan, called last.

- A Spot at `x` goes to `1999 − x`, an area to `2000 − x − w`. The shapes that rise to the right and to the left change places, on floors and on ceilings. Paint and marks go with their Block.
- In the Plan: `Surface`, `LayerBorder`, every area and Spot, chambers with their ledges, ways and all of `Small`. Turn the City and `StartFlat` in the recipe used by `WorldCheck` too. Preserve the canonical order of the parts of each great place. `GreatPlace.Of` assumes the first part starts at the left, which fails for the mirrored unequal halves of Mine and Cave. For Small reconstruct from the named box, drawing and side. Slot `s` becomes `40 − s`: the 41 slots lie evenly between 16 and 1983.
- **A thing wider than one Block is named by its left foot.** It goes to `2000 − x − w` with the width from `ObjectType`; today that is only the empty plot, 8 wide.
- **The Belfry is not turned.** `HushHall` and the check of the drawing read it from its left wall, its middle hook stands in column 15 of 32 and not in the middle, and in today's Worlds with the Belfry to the left it stands unturned too. So its hook goes back to its column after the turn. The crooked house is the same both ways round.

It swaps in place, a row at a time, so that there is never a second World in memory.

---

## 4. How today's Worlds stay the same to the Block

- Six fixed numbers hold them already: three seeds of 400 × 120 (`TheSameSeedGivesTheSameWorldForEver`), three of 800 × 240 (`TheSameSeedGivesTheSameLargerWorldForEver`). They are made from every Block and the whole Plan. **No slice of this ticket may change one of the six.** If one changes, the slice is wrong, not the number.
- Three seeds do not go through every branch. Slice 1 and slice 2, which touch shared code, therefore also compare **100 seeds of `Larger` once:** add a mode to `tools/world.py` that prints one number out of the numbers of seeds 1 to 100, in seed order. Run the identical measuring code against `a3929b46` and each new revision on GitHub. Today `--check` alone does not provide this comparison. The report names both. It is no test that stays: it would cost 30 seconds in every run.
- Small gets fixed numbers of its own at the end of slice 8, not before: until then each slice changes it on purpose. Nobody has a Small World until then.

---

## 5. Size, time, and who can measure it

### 5.1 In memory

| | Size | Known from |
|---|---|---|
| The World, 1.2 million Spots of 8 bytes | 9.6 MB | the code. `technical-plan.md` still says 6 bytes and 7 MB, from before paint |
| Chunks | 63 × 19 = 1,197 | the code |
| The walker, while a World is checked | about 100 to 150 MB for a moment, nearly all for the walk that digs | estimate from its lists |

These are estimates. The walker also keeps a reverse link for each move, and its lists can grow by doubling. Measure the peak including those lists and any failed attempts. The limit is [1 GB for the whole game](step-3.md).

### 5.2 On the wire

**Joining sends a neighbourhood.** They get the World's facts (its size, two rows, two fixed places: under 60 bytes), then only the 5 × 5 Chunks round them, and then what comes into view, at most 32,000 bytes a second. The Plan is never sent. Made ground packs to about 211 bytes a Chunk (200 Chunks of `Larger`: 42,236 bytes, measured on GitHub), giving an estimate of **5 to 6 kB for 25 Chunks**. Measure actual bytes and time to stand separately in 3a.4. What a Guest is sent on a long walk is 3S.2's.

### 5.3 On the disk

| | Estimate | |
|---|---|---|
| Blocks | 0.25 to 0.3 MB | 1,197 Chunks at 211 bytes |
| Plan and objects | 0.05 to 0.1 MB | |
| Saving while one plays | 10 pictures of 128 Chunks, 0.6 ms each on this PC without Unity | writing goes on another thread already |
| Opening | not known | measured in slice 8: see slice 9 |

### 5.4 Time to make one

Measured in the green run 52366181655 on GitHub: a World of 400 × 120 takes 21 ms (built for speed), one of 800 × 240 with a test's own checks 0.25 to 0.33 s (built for testing, four at once). By the number of Spots a Small World is 6.25 of the larger one: **0.5 to 2 s on GitHub, if nothing grows faster than the World.** Section 3.2 takes out the two things that do.

| Question | GitHub | Only Unity on the 8 GB PC |
|---|---|---|
| Time to make one World in a Release build | **5 s** from the first attempt to the checked World, including retries. Report save and open separately | 20 s for creation |
| Peak memory while making one | **300 MB** above the warmed worker's baseline, including the World and checks | 1 GB for the whole game |
| Bytes in a file and for a Guest | Yes, exactly | |
| How many attempts | Yes, exactly | |
| Frames, light, drawing, how the walk feels | No | Yes |

Measure in an isolated Release process on GitHub, one World at a time per worker. Warm the code before measuring. Record the baseline, peak resident bytes, elapsed time and attempts per seed and side. Use the largest result, not the mean. Recheck any breach alone to separate machine contention from a slow seed. In slice 1 report the plain walker's numbers separately. Those are a baseline, not proof that a finished World fits. If digging dominates, try the Chunk walk in [places-two](places-two.md), retaining the return and trap checks.

---

#### First measurement, slice 1, plain walks without the surface

[GitHub run 52400179350](https://github.com/edisonmalasan/project-lantern/actions/runs/52400179350), commit `9c54d4b0`, Release, 2000 × 600. The tool cut the four roads, the Library dip and the eight shafts in stone. The walker started on the street. Seeds 1 to 100 both ways gave 200 checked Worlds from 200 Plans in 264 attempts. Both walks returned from every road end and the bottom. Neither found a trap.

| What was measured | Largest result | Seed and side |
|---|---:|---|
| Plan, ground and walker setup | 102.34 ms | 2, turned |
| Walk without digging | 179.08 ms | 20, unturned |
| Walk with digging | 516.65 ms | 40, turned |
| Total including checks and retries | 730.13 ms | 32, turned |
| Warmed resident bytes | 142,245,888 | 86, unturned |
| Peak resident bytes | 294,957,056 | 18, turned |
| Increase over the same worker's baseline | 154,456,064 bytes | 55, unturned |
| Packed ground Chunks | 123,373 bytes | 1, unturned |

Each row has its own maximum. The ground bytes exclude the Plan, objects and file overhead. The job took 6 min 42 s, so section 6.2 now applies. Seeds 1 to 50 run on a push. Before merging, run `gh workflow run rules.yml --ref feat/small-ground -F remaining_small=true` for seeds 51 to 100.

## 6. The checks

### 6.1 In the maker, for every World a player gets

Use `WorldCheck` plus `WorldCheck.Small.cs`. Dispatch to Small before the existing `Areas.Length > 0` branch, also in `WorldMaker.RunSteps`. In slice 3 skip the layout-dependent setup of the larger checks. Use the moved layout from slice 4.

- Keep C01, C02, C04, C05, C08, C09, C10 to C13, C16, C17, C18, C20, C21, C25, C62, C63, C66 and C67 as their subjects arrive. `PartOf` must read the moved layout from slice 4. For C66 test the three built lands only. C67 must check the transformed great drawings, including their finds. Do not let an entire road in `plan.Ways` excuse every mismatch through a room.
- **Not asked of Small until 3b:** C07 and C14 (ores). C06, C19 and C64 (the Street Lamp, the near entrance, Peg) begin with slice 7.
- C03 and C15 count what this recipe says; C65 counts brass and is asked without that line until 3b.

New:

| | What it asks |
|---|---|
| **S1 The way home on foot** | With a walker that **only walks and jumps** (3 up, 5 across; no dash, no thread, no digging), from the start: down one of the Meadow's shafts to the street, along each of the four roads to both ends, up and down each of the eight shafts, to the bottom at 900, to the landing of Rare 2 by the street. And back. Check each named segment in both directions with the rest of the network blocked. One walk from the start can take a different shaft and hide a missing Platform. Use the restricted `Walker` gait and test a gap that only a dash can cross. Whoever has just begun can do all of it |
| **S2 Every place** | With the walker of today (dash and thread, no digging), there and back: the surface from column 2 to 1997, each of the seven shafts, both ways at 386, each door of the five great places, each ordinary chamber, Peg's door. By digging: Crumb and Peg. Ask for Peg and the City row only from slice 7 |
| **S3 Nothing was cut** | Keep each unbuilt reservation as in section 1. Compare only against the intended overlaps, never every `Way` the maker happened to cut |
| **S5 The burrows keep their roof** | In each column of the Meadow a burrow is one hole, three high or a den's five, feet in 411 to 413, with two whole Blocks over it up to the real ground (from slice 4) |
| **S4 The ways are clear** | Each road is six clear above its floor from end to end, but for Platforms of a shaft; nothing loose lies over a way, also not above a gap |

**Producer decision for S4.** Keep the Great Cave and Old Mine drawings where the lower road crosses them. Test the low route both ways and check the drawn steps and timber directly in both orientations. Keep six clear rows everywhere else on the four roads.

**The targets come from `WorldPlan.Small`, not from a list in the check.** So a new place is asked for by itself.

### 6.2 Over many seeds

The `rules` run has about 2 of its 10 minutes left (7 min 55 s in the run above). So:

- **In `rules`,** at most **15 seconds** for this whole ticket: one Small World of each side, made once for all test classes that look at it, and the rules' own tests on small drawn Worlds.
- **A job of its own, `small`,** beside `rules` and `windows` in `rules.yml`, with its own 10 minutes. It runs `python3 tools/world.py --small 1 100`: 100 seeds, each with **both sides forced,** 200 Worlds, built for speed, one on each processor. It fails if a seed gives none, if the maker has an error, if fewer than 95% of attempts **that had a Plan** pass (divide accepted Worlds by attempts with a Plan, including retries, and print each rejection reason), or if a limit of 5.4 is broken. It prints attempts, times, memory and bytes. Estimate: 1 to 2 minutes with four processors. If it is ever over 5, it takes 50 seeds, and the other 50 by hand before a merge.
- It is part of the same workflow, so the run is only green when it is. Nothing is hidden in a run that nobody looks at.

---

## 7. Slices

Each is merged alone. Lists of mistakes go to `tools/rules/breaks/small-ground-N.toml`. From slice 8 on, the fixed numbers of Small go into `does_not_count`.

### Slice 1: the same Worlds, faster, and the measuring

The mask for `IsReserved`, the set of hooks for `LayPlatform`, `--small` in `tools/world.py` and the job `small`. Until slice 3 the job measures a plain World of 2000 × 600 with the four roads and eight shafts cut by the tool: time and memory of today's walker on it, with and without digging. **This is the first real number of the ticket; it goes to the Producer before slice 3 begins.**

1. *Given* places that overlap, lie at the edge and reach out of the World, *when* every Spot of a small World is asked, *then* mask and list answer alike.
2. *Given* a hook and a Platform laid across it, *then* the hook stays.
3. The six numbers of section 4 and the one of 100 seeds are as before.

*Planted mistakes:* the mask forgets a place's last column; its top row; a place reserved after the first question is not in it; the Platform takes the hook's Spot.

### Slice 2: the layouts, moved

`SmallLayouts.Of(seed, attempt, plan)`: Meadow and side layouts in columns of the World, turned round if the World is. `SmallPlan` uses the same moves. The dark wood counts from its width. `WorldRecipe.SmallFor(plan)`. No Blocks yet.

1. *Given* seeds 1 to 200, *then* the Meadow's parts cover 693–1096 without gap or overlap, the wood is 50 wide and every other part as wide as today.
2. The snow's parts cover 496–681 and the sand's 1108–1293, each with the same end towards the Meadow as in the World of 800.
3. The shafts of the layouts are those of `SmallPlan`, for all 200.
4. *Given* a wood 30 wide, *then* the dead tree and each tree stand where they stand today; 50 wide, the dead tree is in the middle again.
5. Turned round, a part at `x` is at `2000 − x − w`, and its shaft at `1996 − x`.
6. The six numbers and the 100 seeds as before.

*Planted mistakes:* 485 for a part behind the wood; a Whitewood drawn east is not turned; the wood stays 30; the dead tree stays at 10; the shaft is turned like a Spot; the recipe keeps the start at 885.

### Slice 3: the bones

`WorldRecipe.Small`, the third branch in `RunSteps`, the Plan before the World, steps 1, 3, 5 and 6 without the seed's shafts, the turn, S1, S3 and S4. The surface is level stone, with a start on it. For S1 use the Big Green shaft in place of a Meadow shaft until slice 4.

1. **Floor and feet:** *given* the road at 350, *then* 350 is solid, 351 to 356 are air and 357 is solid, at three columns away from any shaft. The same for the other three, with their numbers written out in the test.
2. *Given* a seed whose first attempt has no Plan, *when* it is made, *then* the reason is in `Failures`, the World comes from a later attempt, and no World was made for the first.
3. S1 on both sides. *Given* one Platform taken out of shaft 1100 between 250 and 350, *then* S1 names that shaft; the same for one Block put into a road, for one road ending a column early, and for the landing at 399.
4. The shaft at 900 ends on floor 2, and rows 0 and 1 are frame everywhere.
5. S3: *given* one Block taken out of the Stitch hall, or out of a basin, *then* it is named; the street through the Wheelhouse is not.
6. S4: *given* silt over the street, *then* it is named.
7. **The turn,** on a small drawn World with each of the seven shapes, paint, marks, a hook and a plot 8 wide: written out by hand what comes out; twice gives the first back. Then for one real seed: Block by Block, the World with the side forced one way is the other one turned.

*Planted mistakes:* a road cut one row too low; `CutShaft` given the floor instead of the feet; Platforms counted from above; no landing at 399; the dip is left out; S1 may use the dash; S1 does not ask for the way back; S3 forgets the basins; the turn forgets ceilings' shapes; the plot is turned like a Spot; the World is made before the Plan.

### Slice 4: the Meadow comes across

Steps 2 to 4, the seven shafts with their drifts, Crumb, Belfry, fixed places. C02, C04, C10 to C13, C62 and C63 begin to count. Ask C16 and C17 once chambers exist and C18 to C20 once the finds exist.

1. *Given* one seed with the wood west and one with it east, each on both sides, *then* start, pocket, Crumb and Belfry are where the Plan says, and C62 and C63 pass.
2. **Nothing was lost:** *given* the same seed and attempt in 800 and in Small, *then* both Meadows have as many cottages, trees of the green, dens with a chest, signposts and plots.
3. The Belfry is as drawn on both sides, with its middle hook in column 15, and `HushHall` finds its walls and its memory lamp's place free.
4. A shaft that turns at 402 can be walked down and up, with a landing at both turns. The seed is found by looking for one, not fixed.
5. The two border signs stand at 693 and 1096; between them and the next land are the eleven columns of each House Oak, level.
6. Standing at 409 one is in the City, at 411 in the Meadow; under the City at 269 in the Caverns.
7. *Given* any finished World, *then* each column of a burrow is one hole with its feet in 411 to 413 and at least two whole Blocks over it up to the ground there, in a ditch too. **S5** asks it of every World; only the shafts, the stairs from the banks and Crumb's pocket are open.

As built: C05 and C25 are asked from here on too, for the beds, pots, chest and stall plot stand already. Only the 13 columns round the start are reserved and not its whole green, or no tree would grow there. The near shaft is an open hole, as in every World. How many trees stand on the green may differ by one on each side of the start: how far they stand apart is drawn from one end of the Meadow to the other. The stretches for Mobs come with slice 5, since they are counted over all three lands.

*Planted mistakes:* the hills keep today's rows; the burrow runs through the pocket; the hook is turned; the drift has its floor at 401; a sign stays in its old column; the City begins at 271.

### Slice 5: snow and sand

Steps 7 (the ways at 386, ice hall, tomb) and 11. C66.

1. *Given* both sides, *then* C66 holds in both lands from the street up, with 330 Blocks, and in the Meadow's burrows with 220.
2. The drawn pieces stand as drawn, turned or not, in every order that ten seeds give.
3. From each side shaft one walks along 386 through the hall or past the tomb to the Meadow's side and back.
4. *(Moved to slice 6, test 8: all niches but the one under the frozen fall are in the floors of ordinary chambers.)*
5. In 462–495 and 1294–1347 the ground is that of the land and level, and no plant stands in a place of the Plan.

As built: what a later slice keeps for itself has the ground of its land, not stone, and S3 knows that ground: its kinds, its wall, snow and sand only as deep as they lie, and either land within eight columns of a border. The ways at 386 are roads for S1 and S4. C67 asks for every Block of the hall and the tomb, also where the way goes through. The seed says which way round the hall stands (54); the tomb is always as drawn. How many patches of stone and ice a side land has is as in the World of 800, though it is half as large again. The shaft and the steps of the tomb's pillow door are for a later slice.

*Planted mistakes:* the land's ground ends at 340; snow lies under a drawn piece; the way at 386 stops at the hall's wall; plants ignore the reserved places; the sand is laid west.

### Slice 6: the great places and the chambers at 190 and 304

Steps 7 (the rest), 8, 9 without the City's row, and 10. C67, S2.

1. **Which slots are free** (section 8). Test ordinary chambers before replacing any with a special room. Check the bounding boxes first and the passages separately. For each slot refused, name the blocking reservation.
2. *Given* a drawn Plan with one place that a chamber would touch, one that its passage would touch, and one beside it with a column between: skipped, skipped, built. And the next slot is not drawn anew.
3. A chamber whose passage meets another one ends there, and S2 passes for both.
4. The Mine's lift is climbed from 141 to 251, the Lode's shaft from its floor to 141, and the lower road goes through the Great Cave by its low way.
5. No two neighbours of the same kind, as today; City kinds only where the middle is in 682–1107 and 270–410.
6. Rubble and silt over no way, on 10 seeds.
7. A lamp stand at each stair foot, none of them lit.
8. Clear ice (53): 4 to 6 niches with the one under the frozen fall, none in a hall kept for later.
9. At 304, *given* a passage to the nearest shaft that is blocked and one to the other side that is free, *then* the chamber is built with that one; with both blocked it is skipped.

*Planted mistakes:* a place may be touched; only the chamber is asked and not its passage; the passage goes to the farther shaft; a skipped slot takes no numbers, so that all others change; the chamber is not centred; the lift ends at 250; rubble is laid over a shaft; the stands are lit; a niche lies in a kept hall; at 304 only the nearest shaft is tried.

As built: `SmallChambers` says where the chambers are and which place is in the way, before a Block is cut. A passage needs a free row over and under it; at its ends are a chamber and a shaft. The seed says which way round the Great Cave and the Old Mine stand (55), the Mother Lode stands as its shaft needs it, its brass is stone until 3b. A stand is in the shaft's own four columns, 20 in all, also at the foot of the Mine's lift and in the Lode; two parts of one shaft have one foot. A shaft through a chamber keeps its own Platforms, so ledges end beside it. The Whitewood has only five chambers at 304 (slots 9 to 13): any of them may have a second niche. The Lamplighter's Room comes with slice 7. Beds of flat stones are placed (8), the stones come with the finds.

*(A skipped slot takes its two numbers all the same: then a place that moves by a slice of its own does not change every chamber after it.)*

### Slice 7: the City's third row, Peg and the finds

The rest of steps 9 and 12: the row at 386, Peg's cellar, the Lampcap Cellars, the Lamplighter's Room, the finds in today's numbers. C03, C05, C06, C15, C19, C64 and C65 (without its brass) begin to count.

1. *Given* 10 seeds, *then* 6 to 9 of the slots 14 to 22 are built at 386, and one walks from the Whitewood's way at 386 through each run of them to a Meadow shaft and home again.
2. *Given* a drift with its floor at 399 over a chamber drawn 14 high, *then* it is built 11 high; at 398, 10 high; at 395, where 8 does not fit, it is skipped. Chamber 22 drawn 40 wide is built 24 wide.
3. *Given* slot 14 cut and 15 legal, *then* Peg is under 15. Repeat with only 14 legal. With both free, 20 seeds give both. With six chambers but neither candidate, the attempt fails specifically for Peg. Check the distance and C64, to the door without digging and to Peg only by digging.
4. *Given* a drawn row in which only 5 can stand, *then* the attempt is over with its reason; with 6 it is not.
5. Three Lampcap Cellars, none over Peg; one Lamplighter's Room, at 190, with its chest and its lit lamp.
6. Match the counts for `Larger` in its recipe. Incidental finds stay out of reserved places and roads. Check required finds in the stamps and unlit stands at stair feet separately.

As built: `SmallChambers.InTheCity` lowers or skips one chamber, and `DrawCity` draws the row. No place of the Plan may touch Peg's cellar or its shaft, a way down neither. The side of the cellar is the one with more room, as in the World of 800; the other side is not tried. The Cellars and the Room are chosen among the chambers that stand, in slots with no way down, and take the place of one. Nothing is strewn on a road or in a shaft of the Plan but one pot, on the highest Platform of the near way down: it shows the way. Heaps lie across the whole surface, also in the lands without ground of their own. A land's snow, ice and sand end at its border in a chamber too. **A dry lake** could dip away under a lowest ledge, so that nobody jumped up to it (C16, about 1 Plan in 250). In a Small World the dip is narrower there. S2 asks for both doors of each chamber of the City. C65 asks for no brass before 3b.

*Planted mistakes:* the row begins at slot 15; its chambers are not joined to each other; Peg stays under 14 though it was skipped; a chamber is lowered to 7; it is skipped at once; it is lowered where nothing is in the way; chamber 22 reaches into the Dunes; Peg's cellar is not asked about the ways down; a Cellar may be Peg's slot; 5 are enough; the Room is drawn at 304; finds ignore the reserved places.

### Slice 8: who reads the old columns, and the fixed numbers

Four places outside the maker know only a World 800 wide. In a Small one they find nothing today, without an error:

| Where | What it would do | Then |
|---|---|---|
| `AdvicePlaces.Of` (`Advice.cs`) | Crumb never names the Ringing Wood or Old Sandglass | reads `SmallLayouts` |
| `FindStallPlot` (`WorldHost.Night.cs`) | the Night of Lost Things has no stall | the same |
| `Water` (`FourHump.cs`) | Four-Hump does not avoid the basin of Old Sandglass | the same |
| `isFirstWorld` (`WorldHost.Gathering.cs`) | nothing: it asks for the first World | stays |

1. *Given* one Small World of each side, *then* each of the three gives the area where the Blocks of that thing are, asked from the Blocks and not from the layout.
2. In a World of 800 the three answers are as today, for 20 seeds.
3. `new SavedWorld(…)` with a Small World works, Crumb waits in their pocket, and the World packed, opened and packed again has the same bytes. **Time and bytes of it are printed.** (Whole files are 3a.4's.)
4. **The fixed numbers of Small** for three seeds, among them one of each side; made on GitHub twice, on Linux and Windows.

*Planted mistakes:* the width of `Larger` is asked in one of the three; the layout is not turned; the row stays 191.

As built: all three ask `SmallLayouts.In(world, plan)`, which gives the drawn lands in the columns of the World and its level row, in a World of 800 too. The basin of Old Sandglass lies three rows under the surface of 420, so Four-Hump looks for ground down to `SkyFrom`, the lowest dry ground. In a World of 800 both are the same row. The fixed numbers are in `SmallReadersTests`.

Then a few lines in CLAUDE.md beside `WorldMaker`: that Small is made west to east and turned last, that a floor in the sheets is a Block, and how `world.py --small` is run.

### Slice 9: the times

As built, measured on GitHub (runs 52456813084 and 52454632386, both green):

| What | Largest |
|---|---:|
| Making and checking one, seeds 1 to 50, both sides | 1.85 s |
| The same, seeds 51 to 100 | 2.76 s |
| Memory for it, above the warmed worker | 147.6 MB |
| Packed ground Chunks | 148,520 bytes |
| Its whole file | 210,100 bytes |
| Saving and opening it | 12 ms and 28 ms |

All 200 Worlds came from their first Plan. Of seeds 1 to 1000, 7 of 1007 Plans are drawn again: 5 for the firs, 1 for Frost Mint, 1 for the Lampcap Cellars.

**The rule tests.** The classes of Small Worlds take about 65 seconds, about 16 in each of the four parts. They share one World of each side in each part. The job `rules` had grown by far more: where a part has more than 2000 tests, NUnit's adapter runs every test there is and leaves the others out of its answer. One part always did, and the new classes brought a second one over that number. `tools/rules.py` now lifts the limit. The job takes 4 min 16 s, after 5 min 42 s with slice 6 and up to 8 min 9 s before the mend, with the same number of tests.

---

## 8. Counted on paper

With a small script over the 151 places, outside the repository.

- **Ordinary chambers.** Check the rectangle of open air from the first row of feet. Leave one clear Spot to a non-road reservation, also at the corners. These are the candidates **before** testing passages, for the fixed table with no special rooms. They are upper bounds, not counts to require after cutting.

| Floor | Fits at 40 × 14 | Also fits at 20 × 8 |
|---|---|---|
| 190 | 0–5, 9, 13, 15, 18–23, 26, 29, 30, 33, 34, 38–40 | 6, 8, 14, 17, 28, 37 |
| 304 | 0–2, 5–13, 20–40 | none |

At 190, even a 20-wide room at slot 10 ends at 529 against the Great Cave at 530. A 40-wide one at 8 begins at 404 against Lampcap Cave 1 ending at 403. At 17 it begins at 836 against the Great Pipe ending at 835. For passages, try 15 at 190 across the Mine lift, 38 at 190 across the Star Machine and 0 at 304 across the Library. All must be skipped.

- **Without a row of its own the Sunk City would lose nearly all of its chambers.** Its columns are slots 14 to 22. At 304, slots 14 to 19 are obstructed by the pin organ's ways and Stitch Hall. Slot 20 fits, but its passage to shaft 900 runs into Stitch Hall, so it goes east, through 21 to shaft 1100. So 20, 21 and 22 remain there. Today the City has 24.
- **Peg's cellar is in none of the sheets of step 3:** not in `places.toml`, not in `places-step-3.md`. [places-two](places-two.md) says that it hangs under a chamber that the seed picks, as today, and at 304 there are hardly any left.
- **The City row at 386.** Test all nine against the actual Plan, including the drifts. A chamber in slot 22 centred at 1096 reaches into the Dunes from 25 wide on, so it is at most 24 wide. Lowered instead of skipped, all nine stand in each of 1000 Worlds [counted on paper](small-city.md), and Peg has a place in each; skipped, 129 of them had none. Peg at 373–380 needs a chamber in 14 or 15, at least 100 columns from the start, clear of the Wheelhouse, the Ballroom and the seed's ways down. Count surviving chambers and legal Peg sites separately.

**Where the sheets differ from each other or from the Plan as built:**

| | |
|---|---|
| Shafts at the Dark Square and the Ballroom turn at 382 in one line of [the places](places-step-3.md), at 402 in another | 402, as `SmallPlan` does |
| The Meadow's border signs move "to the new border" (682 and 1107), where the House Oaks stand | They stand in the first column inside the oaks, 693 and 1096. The Meadow's soil goes to 682 and 1107 |
| High Islands and Black Above: "ground and reservations only" | No sheet draws any ground there, and the Plan reserves none. Rows 475 to 599 are air |

---

## 9. Answered by the Producer, 2026-12-29

1. **The Sunk City gets a third row of ordinary chambers, at 386:** today's top row, carried across. It is drawn and counted in [small-city.md](small-city.md), whose three changes win over the first text of this ticket: too high a chamber is made lower, at 304 the other shaft is tried, chamber 22 is at most 24 wide.
2. **Peg's cellar hangs under that row,** the three Lampcap Cellars are in it, the Lamplighter's Room is at 190.
3. **The lands not built yet stay level stone.** The rules call that surface the Long Meadow. No Small World is offered to players until those lands have their ground.
4. **As many finds as in the World of 800 × 240** for now.
5. **The lamp stands at the stair feet are unlit.** Players light their own way home.
6. **No ore before 3b.**

Also agreed: maker step 57, the Belfry is not turned, shafts turn at 402, the border signs stand just inside the House Oaks.

The Lead Programmer set the GitHub limits in 5.4. Report the first measurements in slice 1 before building slice 3.
