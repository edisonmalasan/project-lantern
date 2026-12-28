# Ticket 3a.1: Small World planning pass (`2000 × 600`, saved `Plan`)

Written 2026-12-29 by the Level Designer (AI), for the Producer and Lead Programmer. Branch `docs/ticket-small-world` from `origin/next-playtest`. **On paper for review before building.** Covers **slice `3a.1` only** — the pure planning pass that reserves every named place, road, approach, later hall, basin and nook on rectangles and ways before any Blocks are dug or carved, and saves the finished `Plan`.

**Sources:** [step 3](step-3.md) (row `3a` and section 4), [places of step 3](places-step-3.md), [widths and depths](lands-fit.md), [step 3 numbers](step-3-numbers.md), [lands maker](ticket-lands-maker.md), [great places](ticket-great-places.md), [chamber kinds](ticket-chamber-kinds.md), [reserved table](maker/places.toml), [check_places.py](../../tools/check_places.py), and [places-two.md](places-two.md).

**Scope boundary:** `3a.1` works on rectangles and ways only. It makes no `World`, no Block, no `WorldRecipe.Small` and no call from `WorldMaker.Make`: that is `3a.2`, which carves what is planned here. Later slices (`3a.2`–`3a.4`, `3b`, `3c`, `3d`, `3g`–`3j`, `3A.2`, `3C`, `3p`–`3r`) read the saved Plan and only fill what it reserves. Nothing in [design.md](../design.md), [decisions.md](../decisions.md) or the Worlds of `400 × 120` and `800 × 240` changes.

**Read against the code by an independent reader, 2026-12-29** (`next-playtest` at `Messages.Version` 71). What was mended and why is in section 7.

---

## 1. Numbers asked for before building (all granted)

| Kind | File | Ask for | Why |
|---|---|---|---|
| `SaveFile.Version` | `SaveFile.cs` | **23** (`SmallPlanVersion`), after 21 and 22 have merged | An older game must say "made by a newer game". Without a new version it would call the file damaged and open an older copy |
| Plan format byte | `SaveFile.RestOf` | **3** (0 none, 1 a Plan, 2 a Plan with kinds) | Its own comment asks for another number for another way of writing |
| Maker step | `Chance` | **56**, one number | Only the mirror is drawn here. The highest in use is 55; 40 and 47 are the two layouts' |

No new `ItemKind`, `MobKind`, `ObjectKind`, `MessageKind`, `Refusal` or **`LandKind`**. `LandKind` has no Shore, Library, Orchard, Big Green or Leaf Deep yet, and its numbers are saved, so the bands below are names in the table and nothing else. Each land asks for its number in its own slice.

---

## 2. What there is as data

### 2.1 The fixed table, `Rules/Making/SmallPlaces.cs`

All 151 places of [places.toml](maker/places.toml), west to east, one line each: `Name`, `Kind` (`Road`, `Footprint`, `LaterHall`, `Basin`, `Approach`, `Nook`, `Wick`), `Bounds` (an `Area`), `Side`, and `For` (`for_place` or `within`, else null). The other fields of the sheet (`slice`, `allow_overlap`, `never_overlap`, `connects_to`, `find_group`) are for paper and stay there.

- `Lantern.Rules` has no TOML reader and must not get one. **The sheet is the source, the C# is a copy, and a test holds every line of it to the sheet** (slice 1, test 1), as `PlainBlocks.json` is held to its sheet.
- Whether the fixed places fit each other is `check_places.py`'s to say, both ways round. The C# does not check it again. **Today nothing runs that script on GitHub:** slice 1 adds `check_places.py` and `check_places.py --test` to `rules.yml`.

Beside the table, as constants:

- `Width` 2000, `Height` 600, `Edge` 2, `FlatRow` 420, and the fixed City `(682, 270, 426, 141)`.
- **Eleven bands**, a name and columns: Edge 0–1, Long Shore 2–151, Locked Library 152–271, Bad Orchard 272–461, Whitewood 462–681, Long Meadow 682–1107, Singing Dunes 1108–1347, Big Green 1348–1647, Leaf Deep 1648–1867, Short Shore 1868–1997, Edge 1998–1999.
- **Basins:** what is in the table, and for each `BasinKind` (`Molten`, `Water`) and its fills. A fill is the inside up to and with its top row:

| Basin | Outline | Fills (columns × rows, in the World) |
|---|---|---|
| `basin_1`–`basin_4` | `(180 / 680 / 1180 / 1680, 20, 40, 14)` | x + 2 to x + 37 × 22–30, molten |
| `lampcap_lake` | `(1520, 166, 64, 22)` | 1522–1569 × 168–183 and 1573–1581 × 168–183, water. Between them stands the divider, 1570–1572 |
| `cistern_tank` (a later hall) | `(1330, 194, 39, 20)` | 1332–1366 × 196–207, water |

  All stay dry in step 3. The steps out of them are in the drawings, not in the Plan.

- **The search window of each nook,** first and last column, both for its left foot and the last one less 3 (it is 4 wide): Flames `660–850, 1150–1350, 340–620, 760–960, 1240–1359, 1440–1600, 170–380, 480–660, 740–940, 1040–1200, 1300–1560, 1720–1850`; Rare 1–10 `360–640, 1500–1850, 340–700, 900–1150, 1240–1450, 1700–1850, 300–480, 760–980, 1100–1300, 1440–1650`; Wick 2 `1860–1990` ([places-two](places-two.md#the-rare-finds)).

### 2.2 The finished Plan, `Rules/Making/SmallPlan.cs`

What one seed and attempt give, after mirroring:

- `Mirrored`, `Start`, `Belfry`, `CrumbPocket`, `Crumb`.
- `Places`: every line of the table, with nooks where the search put them, and after them the ways of this seed (2.3) as `Road` and `Approach`.
- `Basins`: name, outline, kind, fills.
- `FootOf(nook)`: its left foot, or its right one if `Mirrored`. It follows from the two, so it is not saved twice.

Seed and attempt are in `WorldPlan` already. `WorldPlan` gets one new field, `SmallPlan Small`, null for every World of today.

### 2.3 What the seed changes

Only this. Everything else is the same in every Small World.

- **The Meadow** from `MeadowLayout.Draw(seed, attempt)`, never its `Mirrored()`. A place that begins at or before the dark wood's first column moves by 485, everything after the wood by 505. The start's columns 400 become **905 if the wood is west, 885 if east**; `Start` is `(885 or 905, 421)`, `CrumbPocket` `(882 or 902, 410, 7, 7)`, `Crumb` nine rows below the start (`y` 412), `Belfry` `(975 or 995, 419, 32, 17)`.
- **Its three shafts** are the `ShaftX` of its `WayDown` parts, moved the same way.
- **Two shafts in each side land** from `SideLayout.Draw(seed, attempt)`: find each land by `Land`, not by its place in the list. The Whitewood goes west and the Dunes east here, so a shaft of a Whitewood with `IsEast`, or of Dunes without it, is first turned round: `800 - shaft - 4`. Then the Whitewood's move by 482 and the Dunes' by 508.
- **Each shaft is 4 wide, from 420 to the street at 350.** If it would cut a stamp (a footprint, later hall or basin; one whole column is kept beside it), its part below 402 stands in the nearest four clear columns outside, on a tie nearer to the start, joined by a drift with its floor at 402, three high. For today's stamps that is the ice hall (then 515 or 561) and the Dark Square (then 771). Lines over it may be crossed: `road_street`, `upper_ice_way`, `upper_dunes_way`.
- **The ways of Flames 1 and 2.** The table has none, for they hang on the seed. From the nook a drift with its floor at 399, three high, leads to the nearest of the seven shafts, on a tie to the west one; the mouth is on that side, whatever the sheet's `approach_side` says. At least four columns of floor lie between nook and shaft.

---

## 3. One attempt

`SmallPlan.Draw(ulong seed, int attempt)` is a static function, as `MeadowLayout.Draw` is. It gives the whole Plan, or null and in one line why not. It keeps nothing between calls. `3a.2` calls it from its own attempt and throws its `NoRoom` for a null (that class is private to `WorldMaker`), so ground and Plan always share one attempt, up to the recipe's 20.

1. **The table,** without its nooks, and the Meadow's places.
2. **The seed's shafts** with their drifts.
3. **The 23 nooks,** in the order Flames 1–12, Rare 1–10, Wick 2. `wick_1` stands already.
   - **Candidates** of a nook on a road (target row 351 or 141) are the Spots of its window **in that same row**: one row lower is the road's floor, higher has no way in. Flames 1 and 2 take their window in rows 395–415. Rare 1 and Rare 2 have a fixed way, so they have their target only.
   - **Order:** Manhattan distance to the target, then the lower row, then the smaller x.
   - **Legal** if the whole 4 × 3
     1. overlaps nothing but its own road or landing: no place, no shaft or drift of the seed, no nook, nor the way of Flame 1 or 2;
     2. is more than 20 from every later hall: `max(dx, dy) > 20`, where dx and dy are the smallest differences of Spots on each axis, 0 where they share one;
     3. keeps its distance to each nook before it and to `wick_1`, between feet, one of the two being enough:

        | Pair | Columns | or rows |
        |---|---|---|
        | two flames | 150 | 80 |
        | two of the rare finds and wicks | 150 | 60 |
        | a flame and one of those | 60 | 40 |
   - **One step back:** if nook *i* has no legal candidate, nook *i − 1* goes on through **all** its remaining candidates until *i* has one. Never further back. Then the attempt is over.
4. **Mirror last:** `Chance(seed, attempt, 56).Range(0, 1) == 0`. Then an area starts at `2000 - x - w`, a Spot at `1999 - x`, west and east change sides, and nothing is drawn or searched afterwards. For tests an internal overload forces either side.

**Does it always fit?** Counted on paper over every pair of side shafts and every Meadow shaft ([the reader's count](#7-what-the-reader-found)): the only thing that can end an attempt is a Whitewood shaft across Rare 1's way, 26 attempts in 100. That attempt is thrown away, and the next attempt draws another Whitewood. Twenty such in a row come less than once in 10¹¹ seeds, and then the player is asked for another seed, as today. Else at most Flames 2, 4 and 5 move, by 14 columns or fewer. **So the step back never happens in a real World.** It is in the approved sheet, and cheap; it is tested on a small made-up table.

---

## 4. What there is already

| File | How `3a.1` uses it |
|---|---|
| `WorldPlan.cs` | One new field, `Small`. Keep the named places in it separate from `WorldPlan.Reserved`. In 3a.2 mark the areas that the old carvers must leave alone in `Reserved` before they run. Check any intended crossings against the named places. `Write` and `Read` stay as they are: their bytes are in saved Worlds and in the check numbers |
| `MeadowLayout.cs`, `SideLayout.cs` | Read only. Steps 40 and 47 stay theirs |
| `Area`, `Spot`, `Chance` | As they are |
| `WorldMaker.cs`, `WorldRecipe.cs` | Not touched, but for one line in `MadeWorld.CheckNumber` (slice 3) |
| [check_places.py](../../tools/check_places.py) | Checks the table on paper, with 17 broken copies. Runs on GitHub from slice 1 on |
| [places_check.py](../../tools/places_check.py) | The older sheet's. Not used here |

---

## 5. Three slices, each merged alone

A full run on GitHub takes about 8 of its 10 minutes. **All tests of this ticket together stay under 10 seconds**; put a class over 5 into `SLOW` in `tools/rules.py`. A list of mistakes goes to `tools/rules/breaks` with each slice.

### Slice 1: the table, and the guard over today's Worlds

**Before anything else, the guard.** Today only the first World is pinned: `MadeWorldTests` has seeds 1, 2 and the highest. **The 800 × 240 World has no fixed number at all** (`LargerWorldTests` only compares one run with itself). Add `TheSameSeedGivesTheSameWorldForEver` for `Larger` with seeds 1, 7 and 42. The numbers come from GitHub: push the test with 0, read what it was, put it in. That commit changes no rule, so the numbers are today's.

Then `SmallPlaces.cs`, `Mirrored` for a place, and the two lines in `rules.yml`.

1. **The table is the sheet.** Read `places.toml` with `Sheets.Read` and a few lines that know `[[place]]`, `key = "text"`, numbers, `true` and lists. All 151, in order: name, kind, bounds, side, for or within. The test fails on a line it cannot read, on a missing key and on fewer than 151. Also width, height, edge, `surface_y` and 20.
2. **The bands** cover 0–1999 without gap or overlap, in the widths of [lands-fit](lands-fit.md), read from its table.
3. **The basins:** each fill lies inside its outline with a wall of two on both sides and below, the lake's two fills do not touch, and no approach of a basin begins below its fill. The fixed rows 30, 183 and 207.
4. **Mirrored:** `(520, 385, 40, 14)` becomes `(1440, 385, 40, 14)`, west becomes east, top stays; the lake's little pool is then left of the large one; twice gives every place back.

*Planted mistakes:* the mirror forgets the width; a Spot is mirrored at 2000 instead of 1999; the side is not turned; the fills are not turned; a fill one row higher; one band one wider and the next one narrower.

### Slice 2: the seed's shafts, the search, the mirror

`SmallPlan.Draw`. The search takes its table and shafts as arguments, so that a test can give it a small one.

1. **The start:** a seed with the wood west has 905 and Belfry 995, one with the wood east 885 and 975, and the pocket 882 or 902. Pick the seeds by looking at `MeadowLayout.Draw`, not by a fixed number.
2. **Shafts:** a Whitewood drawn east gives the same columns as the same land drawn west, turned round. One at 530 goes down at 515, one at 552 at 561, one in the Dark Square's columns at 771. One at 658 goes straight. Flame 1 between a shaft 40 columns west and one 41 east has its way to the west one, and with 41 and 40 to the east one.
3. **Search, on a made-up table:** the target is blocked and both neighbours free: the left one. In a cellar, distance 3 with a lower row before the same distance higher up. A nook on a road never leaves its row.
4. **Edges:** 20 from a later hall is refused and 21 taken, across and up; for the three kinds of pairs 149 / 79, 149 / 59 and 59 / 39 are refused, and 150, 80, 60 and 40 taken, each alone.
5. **One step back:** nook 1's first choice takes the only place of nook 2, its **third** leaves it free: both stand. If only nook 1 could help nook 3, the attempt is over.
6. **No Plan is null with a reason,** and the next attempt of the same seed gives a whole one.
7. **Seeds 1 to 200, both sides forced:** a Plan within 20 attempts; checked by the test's own few lines and not by the planner's: 23 nooks, all inside 2–1997 × 2–597, rule 1 of the search, all 276 pairs of finds, each of Flames 1 and 2 joined to a shaft, each shaft to the street. The two sides are each other's mirror. Drawn by the seed, between 70 and 130 of the 200 are mirrored.
8. **The same for ever:** a check number of the Plan's fields for seeds 1, 2 and 42, taken from GitHub.

*Planted mistakes* (name test 8 in `does_not_count`, or it notices everything): mirrored before the search; `>= 20`; both distances needed instead of one; the flames' distance used for the rare finds; the right neighbour first; the step back tries one candidate only; it goes two back; the seed's shafts are not looked at; a turned Whitewood is not turned back; 485 for all; a drift to the farther shaft; the nook may stand in the road's floor.

### Slice 3: saved and opened again

`SmallPlan.Write` and `Read`, format byte 3 (`Write`, `WriteKinds`, then `Small`), `SaveFile.Version` 23, and in `MadeWorld.CheckNumber` one more part, only if `Small` is not null.

**Why it is saved and not made again from the seed:** the table and the search will change after the first Small Worlds exist, and steps 4 to 8 still ask an old World where its halls, basins and ways are. Drawn again they could lie in somebody's house. It is about 200 places, some 10 kB before squeezing.

1. **There and back:** the Plans of three seeds, both sides, through `Write` and `Read`: every field the same.
2. **Through `Saves`:** one empty World of 2000 × 600 with a Plan (its rows of `Surface` and `LayerBorder` filled by the test), saved, opened, saved again: the same. Its check number is another one without `Small`. Repeat with one chamber of kind `None`, then one with a named kind. Format 3 writes and reads a kind for each chamber even when `WorldPlan.HasKinds` is false. An empty list alone cannot catch a missing byte here.
3. **Worlds of today:** `First` and `Larger` still write format 1 and 2 and have `Small == null` when opened. The files kept in `SavesTests` open. One of version 22 is added to them before the version goes up.
4. **Damaged:** cut off; a kind, side or basin kind that there is not; a place out of the World or 0 wide; a fill outside its basin; more than 1000 places (asked before the memory is taken); fewer or more than 23 nooks; format 3 in a file of version 22; `Small` in a World of another size. Each is `SaveRefusal.Damaged`. Change one field at a time in an otherwise readable file and remake the outer check number as in `SavesTests.AsNumber`. Keep no spare good copy. Check `SaveFile.IsWhole` before opening so that the test reaches the Plan reader. Test a cut file separately.

*Planted mistakes:* the side is not saved; a basin's second fill is lost; format 3 is taken from version 22; each of the questions of test 4 left out, one by one; the check number leaves the Plan out; the check number of today's Worlds gets a byte more (the pins must notice: **no** `does_not_count` for that one, so it goes into a list of its own).

Then two or three lines in CLAUDE.md at `WorldMaker`: what `SmallPlan.Draw` gives and that the sheet is changed first.

---

## 6. Open questions and double-statements resolved

| What the sheets leave open or say twice | Where it appears | Decision for `3a.1` |
|---|---|---|
| `places-step-3.md` tables `21` kept boxes (omitting Dab's Ice Hollow), while `places.toml` has `22` (`ice_hollow` at `(1066, 324)` + `ice_hollow_approach`) | [places-step-3.md](places-step-3.md#keeping-the-next-doors-clear--3a3-3b), [places.toml](maker/places.toml#L4) | Reserve all **`22`** kept boxes including `ice_hollow` and its approach from `shaft_1100` |
| `Great Cave` says rows `141–194` (54 inside) in text vs `90 × 54` in `great-places` vs `530..619 × 139..196` (`90 × 58`) in `places.toml` | [places-step-3.md](places-step-3.md#the-way-home--3a24), [ticket-great-places.md](ticket-great-places.md#the-great-cave), [places.toml](maker/places.toml) | Reserve the full **`90 × 58`** shell `(530, 139, 90, 58)` so outer floor and ceiling stay protected |
| `Popper mine` origin says `(1540, 140)` (`24 × 9` drawing) vs *"Keep three more solid rows below it"* (`1540, 137, 24 × 12` in `places.toml`) | [places-step-3.md](places-step-3.md#five-families-six-devices--3c16), [places.toml](maker/places.toml) | Reserve **`(1540, 137, 24, 12)`** so all three floor rows below row `0` stay whole |
| `WorldMaker.Larger` flips `belfryIsLeft` independently of side lands, whereas `places-step-3.md` fixes Meadow Belfry-right before mirroring the whole World (`2000 - x - w`) | [WorldMaker.Larger.cs](../../game/Assets/Lantern/Rules/Making/WorldMaker.Larger.cs#L51), [places-step-3.md](places-step-3.md#1-where-the-walk-begins--3a-3b-3c) | Build Meadow Belfry-right west-to-east (`Start` `885` or `905` per dark-wood side) and mirror the whole `Plan` once at the end |
| `ticket-lands-places.md` shuffles side-land pieces & draws 2 upper shafts each, while `places-step-3.md` fixes `snowy_approach`, `ice_hall`, `tomb`, and `shared_water` | [ticket-lands-places.md](ticket-lands-places.md), [places-step-3.md](places-step-3.md#carry-the-old-walk-across--3a1) | `3a.1` reads the seed's seven shafts from the two layouts itself (2.3), so that the 23 nooks dodge them; the pieces are carved in `3a.2` |
| `Dry lake` appears both as fixed `lampcap_lake` / `basin_1..4` and as an ordinary Caverns `ChamberKind.DryLake` | [places-step-3.md](places-step-3.md#dry-today--3b3-c3334), [ticket-chamber-kinds.md](ticket-chamber-kinds.md#which-kind-and-neighbours) | `3a.1` reserves all `5` fixed dry basins + `cistern_tank` with outlines and fill lines; random `DryLake` chamber kinds wait for ordinary chamber carving |
| `places-two.md` gives `Roofline` `425..445` windows, whereas `places-step-3.md` shifts surface row `450 -> 420` (cellars `-30` -> `395..415`) | [places-two.md](places-two.md#the-rare-finds), [places-step-3.md](places-step-3.md#nooks-and-checks-for-the-maker--3a2ac-3a-3b) | Use the targets of `places-step-3.md`, the columns of `places-two.md`, rows 395–415 for Flames 1 and 2, and for the others only the row of their road (section 3) |
| `ticket-great-places.md` puts `Ice Hall`, `Tomb`, `Old Mine`, `Great Cave`, `Mother Lode` in random slots, while `places-step-3.md` fixes their coordinates in Small | [ticket-great-places.md](ticket-great-places.md), [places-step-3.md](places-step-3.md) | Use the fixed Small coordinates from `places-step-3.md` / `places.toml` before the final mirror |

---

## 7. What the reader found

**Mended here:**

| What the draft said | Why it could not be built so |
|---|---|
| Slice 3 runs `WorldMaker.Make(seed, WorldRecipe.Small)` without ground | `Make` always makes a whole `World` and lets `WorldCheck` walk it from the start. Without ground every attempt fails. Now `3a.2` calls the Plan |
| Bands with a `LandKind`; "no new number needed" | Five of the lands have none, and those numbers are saved |
| Upper shafts "optional", from the caller | They are all that differs from seed to seed. Without them each World has the same nooks, and the ground of `3a.2` cuts them |
| Candidates by distance, then lower row | The second candidate of 19 nooks would be the floor of their road |
| Flames 1 and 2 with no way in | Nothing in the table leads to them |
| Parity by counts and some bounds | A side or a parent could drift apart unseen. Now every line, and `check_places.py` runs on GitHub |
| Hashes of `Larger` "recorded before" | There were none |
| `NoRoom` reused, `Plan == null` | It is private to `WorldMaker`, and the draft had two loops of attempts |
| Step back to "the next" candidate | One column further hardly ever helps. All remaining ones |
| Seed, attempt, bands, feet and exits saved | They are saved already, or follow from what is |

**How it was counted:** a small script outside the repository, over all 120 orders of the Whitewood and all 42 of the Dunes with every pair of shafts `SideLayout` allows, and every column of the Meadow's shafts with the dark wood on either side. With four columns of floor before Flames 1 and 2: Flame 2 moves 12 to 14 columns, Flame 5 2 to 4, Flame 4 at most 4. The drift to Flame 1 is 38 to 104 columns long. No drift meets a reserved place. It is a count on paper; test 7 of slice 2 asks the real code.

**Answered by the Producer, 2026-12-29:**

1. **A Whitewood shaft across Rare 1's way** (columns 580, 586, 588 or 594, 26 attempts in 100): that attempt is thrown away. No shared landing. The player then never meets a way down just there; nothing else changes.
2. **The drift to Flame 1** may be up to 104 columns long.
3. **Granted:** `SaveFile.Version` 23, plan format 3, maker step 56.

**What building it showed** (slices 1 and 2, `SmallPlaces.cs` and `SmallPlan.cs`):

- **Flame 1 can stand one row lower,** at 399. Where the Meadow's west shaft turns aside at the Dark Square, the drift of that turn has its floor in row 402, and that is the highest row of a tunnel with its floor at 399. The search finds the next row by itself. The paper count did not look at this.
- The search takes the rows and columns of each nook from one window (`SmallPlaces.Windows`): one row high on a road, one Spot for rare 1 and rare 2, 395 to 415 for flames 1 and 2. So it needs no rule of its own for roads.
- A shaft keeps one column to the ways into other places too, not only to the rooms. That is what ends an attempt at rare 1.
- The Belfry and Crumb's pocket are not asked for in the search, for nothing comes near them; the test over 200 seeds checks that.
- The fixed numbers of today's 800 × 240 Worlds are in `TheSameSeedGivesTheSameLargerWorldForEver`, under a name of its own, so that the lists of mistakes can leave out just that one.
- "The step back goes two back" is no planted mistake: it needs more than one changed line. `TheOneBeforeStepsBackAndNoOther` asks for it.

**What building slice 3 showed** (`SmallPlanSavedTests.cs`, agreed by the Producer):

- Its tests take about 12 seconds, for each opens or closes whole files of 2000 × 600.
- "`Small` in a World of another size" is asked with larger Worlds.
- `SmallPlan.Read` also refuses two places with one name, two basins with one name, and a basin that is no place. Whoever looks one up by its name wants the only one.
- The number of nooks, 23, is a number of its own there and not asked of the table: a World keeps the Plan it was made with, also when the table has changed.
