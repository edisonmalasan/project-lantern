# Ticket 3a.1: Small World planning pass (`2000 × 600`, versioned `Plan`)

Written 2026-12-29 by the Level Designer (AI), for the Producer and Lead Programmer. Branch `docs/ticket-small-world` from `origin/next-playtest`. **On paper for review before building.** Covers **slice `3a.1` only** — the pure planning pass that reserves every named place, road, approach, later hall, basin and nook on rectangles and ways before any Blocks are dug or carved, and saves the finished `Plan`.

**Sources:** [step 3](step-3.md) (row `3a` and section 4), [places of step 3](places-step-3.md), [widths and depths](lands-fit.md), [step 3 numbers](step-3-numbers.md), [lands maker](ticket-lands-maker.md), [great places](ticket-great-places.md), [chamber kinds](ticket-chamber-kinds.md), [reserved table](maker/places.toml), [check_places.py](../../tools/check_places.py), and [places-two.md](places-two.md).

**Scope boundary:** `3a.1` creates and saves no full-size ground (`2000 × 600` Blocks), no ordinary chambers, no ores, and no furnishings inside reserved rooms. Later slices (`3a.2`–`3a.4`, `3b`, `3c`, `3d`, `3g`, `3h`, `3i`, `3j`, `3A.2`, `3C`, `3p`–`3r`) only read the saved `Plan` and fill what `3a.1` reserved. Nothing in [design.md](../design.md), [decisions.md](../decisions.md), [First](../../game/Assets/Lantern/Rules/Making/WorldRecipe.cs) (`400 × 120`), or [Larger](../../game/Assets/Lantern/Rules/Making/WorldRecipe.cs) (`800 × 240`) changes.

---

## 1. Numbers asked for before building

Check against [numbers.md](../agents/numbers.md). Do not take these numbers until the Producer grants them:

| Kind | File | Ask for | Why |
|---|---|---|---|
| `SaveFile.Version` | `SaveFile.cs` | Next free after `22` (**`23`**, `SmallPlanVersion`), plus `plan == 3` serialization tag in `SaveFile` | Appends Small-World reservations, nook anchors, basin fills and `Mirrored` flag without altering versions `<= 22` |
| Maker `Chance` step | `WorldMaker` / `SmallPlanner` | Next free after `55` (**`56`** and any sub-steps needed) | Keeps `ChanceOf(1..10)`, `13`, `40..55` for `First` and `Larger` untouched |

No new `ItemKind`, `MobKind`, `ObjectKind`, `MessageKind`, or `Refusal` is needed for `3a.1`.

---

## 2. What the `Plan` holds as plain data

Extend `WorldRecipe` / `WorldPlan` (or attach an optional `SmallPlan` record kept `null` for `400 × 120` and `800 × 240` Worlds so today's `WorldPlan.Write` and `MadeWorld.CheckNumber()` stay identical). Coordinates below are **west-to-east before mirroring**, inclusive of lower-left `(X, Y)` with `Width > 0, Height > 0`, within `World` (`2000 × 600`, `Edge = 2`, dry surface `FlatRow = 420`).

### 2.1 Bands, layers, and fixed Meadow anchors

- **World size & mirror flag:** `Width = 2000`, `Height = 600`, `Edge = 2`, `FlatRow = 420`, `bool Mirrored`, `ulong Seed`, `int Attempt`.
- **Eleven column bands** (exact cover of `0..1999`, each with `LandKind` and `Amount` columns; if `Mirrored`, `x' = 2000 - x - w`):
  - `Edge` (`0..1`, `2`), `LongShore` (`2..151`, `150`), `LockedLibrary` (`152..271`, `120`), `BadOrchard` (`272..461`, `190`), `Whitewood` (`462..681`, `220`), `LongMeadow` (`682..1107`, `426`), `SingingDunes` (`1108..1347`, `240`), `BigGreen` (`1348..1647`, `300`), `LeafDeep` (`1648..1867`, `220`), `ShortShore` (`1868..1997`, `130`), `Edge` (`1998..1999`, `2`).
- **Sunk City fixed box:** `(682, 270, 426, 141)` (`682..1107 × 270..410`).
- **Start, Belfry, Crumb:** Belfry-right Meadow fills `693..1096` between `house_oak_west` (`682..692`) and `house_oak_east` (`1097..1107`); `Start` stands at `(885, 421)` or `(905, 421)` depending on which side of the start holds the enlarged 50-wide dark wood, `StartZone` clears above/around it, `Crumb` lies `9` rows below `Start` (`y = 412`) inside `CrumbPocket` (`7 × 7`), and `Belfry` (`32 × 17` at `FlatRow - 1`) lies to the right in the Meadow layout before the final mirror.

### 2.2 Named reservations, roads, later halls, basins, and nooks

Every reserved entry carries plain data: `string Name`, `PlaceKind Kind` (`Road`, `Footprint`, `LaterHall`, `Basin`, `Nook`, `Wick`, `Approach`), `string Slice`, `Area Bounds`, `ApproachSide Side` (`West`, `East`, `Both`, `Top`, `Bottom`, `Surface`, `Sky`, `None`), `bool Mirrored` (`true` for all 151 current places), `string Within` (optional parent name), `string ForPlace` & `string ConnectsTo` (for `Approach`), `string[] AllowOverlap` (symmetric legal pairs). Plus kind-specific plain fields:

1. **Roads & fixed shafts (`16`):**
   - `road_street` `(276, 350, 1588, 7)`
   - `road_upper_caverns_west` `(12, 250, 144, 7)`, `road_upper_caverns_library_drop` `(152, 228, 96, 7)`, `road_upper_caverns_east` `(244, 250, 1744, 7)`
   - `road_lower_caverns` `(12, 140, 1976, 7)`
   - `road_low_fires` `(12, 56, 1976, 7)`
   - Eight main shafts: `shaft_300/500/700/1100/1300/1500/1700` `(x, 56, 4, 301)` and `shaft_900` `(900, 2, 4, 355)`
   - Two upper side ways: `upper_ice_way` `(480, 386, 202, 4)`, `upper_dunes_way` `(1108, 386, 236, 4)`
   - Any seed-chosen Meadow/side upper shafts (`420 -> 350`, 4 wide) passed into the planning pass.
2. **Named footprints (`42`, matching [places.toml](maker/places.toml)):**
   - **3a / 3p / Great places (`5`):** `snowy_approach` `(462, 420, 34, 48)`, `ice_hall` `(520, 385, 40, 14)`, `great_cave` `(530, 139, 90, 58)`, `old_mine` `(710, 139, 90, 12)`, `mother_lode` `(1010, 82, 40, 24)`.
   - **3c Q1 City & Caverns rooms (`5`):** `wheelhouse` `(914, 348, 64, 26)`, `dark_square` `(716, 348, 54, 22)`, `sunk_ballroom` `(1038, 348, 48, 28)`, `glass_cave` `(1150, 248, 40, 20)`, and `great_pipe` `(816, 140, 20, 117)`.
   - **3d & 3j Bad Orchard & Last Bite (`8`):** `bad_orchard_bed` `(310, 332, 80, 8)`, `bad_orchard_soft_1..3` (`12 × 7` at `(306/338/380, 416)`), `bad_orchard_wasp_1..2` (`12 × 6` at `(322/356, 415)`), `good_apples_gallery` `(312, 400, 84, 14)`, `last_bite_hall` `(340, 361, 48, 34)`.
   - **3g Lampcap caves (`2`):** `lampcap_cave_1` `(340, 188, 64, 32)`, `lampcap_cave_2` `(1520, 188, 64, 32)`.
   - **3i, 3q, 3r Leaf Deep (`7`):** `leaf_deep_walk` `(1656, 396, 208, 6)`, `leaf_deep_roof_1..2` (`18 × 23` at `(1664/1752, 402)`), `leaf_deep_cellar_1..2` (`18 × 10` at `(1664/1752, 381)`), `old_rustle` `(1698, 397, 48, 44)`, `wrong_way_up` `(1786, 421, 54, 30)`.
   - **3h Six small lands (`10`):** `house_oak_west` `(682, 420, 11, 24)`, `house_oak_east` `(1097, 420, 11, 24)`, `shared_water_1` `(1294, 417, 27, 24)`, `shared_water_2` `(1321, 417, 27, 24)`, `tucked_in_tomb_steps` `(1313, 421, 16, 3)`, `tucked_in_tomb_stamp` `(1302, 385, 40, 16)`, `stopped_shrine_1` `(422, 248, 28, 16)`, `stopped_shrine_2` `(1380, 138, 28, 16)`, `hanging_rain` `(1902, 138, 40, 26)`, `the_webs` `(620, 248, 40, 20)`.
   - **3C Traps (`5` footprints covering 6 devices):** `trap_pin_organ` `(746, 306, 28, 11)` *(shared with Trip thread)*, `trap_spring_plate` `(958, 250, 24, 14)`, `trap_hour_weight` `(1200, 178, 32, 17)`, `trap_steam_valve` `(946, 350, 20, 8)` *(within `wheelhouse`)*, `trap_popper_mine` `(1540, 137, 24, 12)`.
   - **Wick 1:** `wick_1` `(743, 355, 1, 1)` inside `dark_square`.
3. **Later halls (`22`, kept boxes):** All 21 boxes from [places-step-3.md](places-step-3.md#keeping-the-next-doors-clear--3a3-3b) (`long_shore_sea`, `sea_gate`, `library`, `reading_room` + `front_steps` within `library`, `loading_ramp`, `fairground`, `glass_hall`, `exchange`, `stitch_hall`, `press_hall`, `heartworks_tower_room`, `cistern_tank`, `star_machine`, `windy_rods`, `first/half/third/hour_tower`, `great_clock`, `all_about_me`) plus `ice_hollow` `(1066, 324, 10, 6)`. Stores `Bounds`, `ApproachSide` (`DoorSide`), `Within`, and minimum gap `8` between unrelated boxes.
4. **Basin outlines & dry fill lines (`5` `Basin` + `cistern_tank` fill line):**
   - Plain `BasinSpec`: `string Name`, `Area Outline`, `BasinKind Kind` (`LowFiresMolten`, `LampcapLake`, `CisternWater`), `int FillTopRow` (World `y`, inclusive), `Area[] FillIntervals` (inner dry fill bounds in World coordinates; for `lampcap_lake`, two pools `2..49` and `53..61` relative to `1520` plus divider columns `50..52`), and `Area[] Exits` (`Steps`/stair platform rows kept open).
   - Values before mirroring:
     - `basin_1..4`: `(180/680/1180/1680, 20, 40, 14)`, inner fill columns `+2..+37`, rows `22..30` (`FillTopRow = 30`).
     - `lampcap_lake`: `(1520, 166, 64, 22)`, main bowl `+2..+49`, little pool `+53..+61`, `FillTopRow = 183` (rows `168..183`).
     - `cistern_tank`: `(1330, 194, 39, 20)`, inner `35 × 16` (`+2..+36`, `196..211`), `FillTopRow = 207` (rows `196..207`).
   - All remain air/dry in step 3; the saved outline + `FillTopRow` is what `3b.3` and step 4 water read on a test copy.
5. **Door & basin approaches (`42`, matching [places.toml](maker/places.toml)):** Shafts, stairs, landings, and drifts joining every underground hall, trap, basin, cave, tomb, and `rare_1`/`rare_2` to a `Road` or `Surface` (`y >= 420`).
6. **All `23` nooks (`4 × 3` each):**
   - `Flames 1..12`, `Rare 1..10`, `Wick 2`, each storing: `int Index`, `FindGroup Group` (`Flame` / `Rare` / `Wick`), `Area Bounds` (`4 × 3`), `Spot Anchor` (its standing foot inside `Bounds`, keeping the same relative end when mirrored: `Anchor' = (2000 - Anchor.X - 1, Anchor.Y)`), `ApproachSide Opening` (mouth side toward the adjacent way or alcove), and `Area? Alcove` (3-step elevated alcove if opened directly onto a road).

---

## 3. Order of reservation, one-step-back search, attempt discard, and mirroring

All steps below run **west-to-east first**, inside one attempt of `SmallPlanner`:

1. **Bands & Meadow frame:** Fix `0..1999`, `Edge = 2`, `FlatRow = 420`, `SunkCity`, and draw/receive the seed's Meadow piece order (`Start` at `885` or `905`, `Belfry`, `CrumbPocket`) and mirror draw (`bool shouldMirror`).
2. **Main roads & shafts:** Reserve the `16` road/shaft entries from `places.toml` plus any upper surface shafts (`420 -> 350`) supplied for the seed.
3. **Named footprints & `Wick 1`:** Reserve all `42` footprints (including `3h`, `3C` traps, `3i`, `3j`, `3g`, `3q`, `3r`, `3c`, great places) and `wick_1` `(743, 355)`.
4. **Later halls & basins:** Reserve the `22` kept boxes (checking `>= 8` clearance between unrelated later halls, 4-quarter tower split, and `within` containment `>= 2` inside `library`) and record all basin outlines, fill columns, and dry `FillTopRow`s.
5. **Door & basin approaches:** Reserve all `42` approaches; verify every approach touches its target on its declared `ApproachSide` and reaches a `Road` or `Surface`.
6. **23 nooks (with one step back):** Reserve `Flames 1..12`, `Rare 1..10`, and `Wick 2` in list order from their candidate targets (`places-step-3.md`) and layer/column windows:
   - Candidate Spots inside each nook's search window are ordered by **(a)** Manhattan distance `|x - targetX| + |y - targetY|`, **(b)** smaller `y`, **(c)** smaller unmirrored `x`.
   - A candidate `Bounds` (`4 × 3`, `Anchor = (x, y)`) is legal only if:
     1. Whole `4 × 3` stays inside `(Edge..Width - Edge, Edge..Height - Edge)` (`2..1997`, `2..597`).
     2. Zero illegal overlap with any reservation in steps 1–5 (or upper surface shafts) or earlier nooks (only its own mouth/alcove touches its road/approach).
     3. Against every one of the `22` `later_hall` boxes, `max(dx, dy) > 20` on axis Spot gaps (`0` on an overlapping axis; e.g., `(20, 20)` fails, `(21, 0)` passes).
     4. Against all already-chosen nooks (and `Wick 1`), `C59` holds by absolute anchor differences:
        - Flame vs Flame: `|dx| >= 150 || |dy| >= 80`
        - Rare/Wick vs Rare/Wick: `|dx| >= 150 || |dy| >= 60`
        - Flame vs Rare/Wick: `|dx| >= 60 || |dy| >= 40`
   - **One step back:** If nook `i` finds no legal candidate after scanning its window, step back once to nook `i - 1`, undo choice `i - 1`, and advance `i - 1` to the next unused candidate in `i - 1`'s ordered list, then retry nook `i`.
   - **Throw away a failed attempt whole:** If nook `0` exhausts its candidates (or one step back from nook `i` still leaves no legal placement, or any invariant fails), throw away **the entire attempt** (nothing partial kept) and try `Attempt + 1`.
7. **Mirror last:** Once all 23 nooks and checks pass west-to-east, if `shouldMirror`, mirror every band, `Start`, `Belfry`, `CrumbPocket`, footprint, road, hall, basin (including `FillIntervals` and `Exits`), approach, nook (`x' = 2000 - x - w`), `Anchor` / `Wick 1` (`x' = 2000 - x - 1`), and directional side (`West <-> East`) in one pass, marking `Plan.Mirrored = true`. Never roll or search after mirroring.

---

## 4. What the codebase already has and reuses

| Existing file / tool | What already exists | How `3a.1` reuses it |
|---|---|---|
| `WorldPlan.cs` | `Reserved` (`List<Area>`), `Write`/`Read`, `Start`, `Belfry`, `Surface`, `Seed`, `Attempt` | Keep existing fields unchanged for `First` & `Larger`; attach/append optional Small reservation data |
| `WorldRecipe.cs` | `First` (`400 × 120`), `Larger` (`800 × 240`), `LandArea`, `SunkCity`, `Amount`, `SlotRows` | Add `WorldRecipe.Small` beside `First` and `Larger` cleanly without changing either |
| `WorldMaker.cs` | `Make` retry loop (`Attempts`), `NoRoom`, `ChanceOf(step)`, `Shuffle`, `PickColumn`, `MadeWorld.CheckNumber()` | Reuse `NoRoom` / `Attempt` loop and splitMix64 `Chance`; request new step `56+` |
| `SaveFile.cs` | `RestOf` Plan serializer (`byte plan`: `0/1/2`), `Version = 20` (reserved `21`–`22`) | Append Small Plan bytes gated by new `SaveFile.Version` (ask `23`) / tag `3`; older versions untouched |
| [check_places.py](../../tools/check_places.py) & [places.toml](maker/places.toml) | All 151 places, symmetric `allow_overlap`, 8-gap, 4-quarter towers, approaches, `> 20` nook gap, `C59` pairs, both mirrors, 17 broken-copy tests | Source of truth for table coordinates and edge rules; `3a.1` tests verify parity with `places.toml` directly |
| [places_check.py](../../tools/places_check.py) | Older `places-two.md` rectangle check | Superseded for step 3 by `check_places.py`; kept only for historical reference |

---

## 5. Slices a programmer can merge alone

### Slice 1 (Pure): Plan data, reservation order, 23-nook search, and mirroring

**Input -> Output:** Rectangles, roads/shafts (incl. optional caller/seed upper shafts), and `(seed, attempt)` in -> immutable/deterministic `SmallPlan` out. Zero Block allocation and zero edits to `First` (`400 × 120`) or `Larger` (`800 × 240`).

**Today's World must come out as before — proof:**
- Run `MadeWorldTests.TheSameSeedGivesTheSameWorldForEver` (`First` seeds `1`, `2`, `ulong.MaxValue` -> `1243054331595566905`, `38437081340516575`, `17558033008173960189`).
- Pin `WorldRecipe.Larger` `CheckNumber()` across representative seeds (e.g. `1`, `7`, `42`) against the exact hashes recorded before `3a.1` lands, and assert `Plan.Small == null` for both `First` and `Larger`.

**Tests (Given / When / Then, numbers at edges):**
1. **Band exact cover & mirror invariance:** Given `WorldRecipe.Small` west-first -> When `SmallPlanner.Plan(...)` runs unmirrored and mirrored -> Then 11 bands cover `0..1999` with `Edge = 2`, widths match `lands-fit.md`, and on mirror `x' = 2000 - x - w`, `West <-> East` flips, while applying the mirror twice returns every box and Spot verbatim.
2. **Same seed gives same Plan:** Given `seed = 7`, `attempt = 0` (and seeds `1..20`) -> When planned twice (same and opposite mirror forced) -> Then `CheckNumber()` / serialized Plan bytes match bit-for-bit.
3. **All 151 places reserved in order with legal bounds/gaps:** Given default west-first catalog -> When planned -> Then all `42` footprints (`3h`, `3C` traps, `3i`, `3j`, `3g`, `3q`, `3r`, `3c`, great places), `16` roads/shafts, `22` later halls, `5` dry basins + `cistern_tank` fills, `42` approaches, `23` nooks, and `wick_1` exist inside `[2, 1998) × [2, 598)`, every `allow_overlap` is mutual, unrelated `later_hall` pairs have gap `>= 8` (`7` rejected, `8` accepted), 4 towers sit in `[0..499], [500..999], [1000..1499], [1500..1999]`, and every approach touches its target and reaches a road or `Surface >= 420`.
4. **Basin outlines & fill lines:** Given `basin_1..4`, `lampcap_lake`, `cistern_tank` -> When planned unmirrored and mirrored -> Then outlines match `places-step-3.md`, `FillTopRow` equals `30`, `183`, `207`, `lampcap_lake` preserves both pools (`+2..+49`, `+53..+61`) mirrored cleanly, and no doorway or road lies below fill height.
5. **Nook clearance edge (`> 20`):** Given a candidate nook placed at `dx = 20, dy = 20` from `later_hall` -> When checked -> Then rejected; Given `dx = 21, dy = 0` -> Then accepted.
6. **`C59` pair edges (276 pairs):** Given Flame+Flame at `(149, 79)` -> Rejected, at `(150, 0)` or `(0, 80)` -> Accepted; Rare/Wick+Rare/Wick at `(149, 59)` -> Rejected, at `(150, 0)` or `(0, 60)` -> Accepted; Flame+Rare/Wick at `(59, 39)` -> Rejected, at `(60, 0)` or `(0, 40)` -> Accepted.
7. **Nook candidate order & one-step backtracking:** Given a forced upper shaft covering Flame `i`'s target plus all closer candidates except `(dx=1, dy=2)`, and another pair where nook `i`'s 1st choice breaks nook `i + 1`'s only slot while `i`'s 2nd choice leaves room -> When planned -> Then tie-break follows `(Manhattan, smaller y, smaller unmirrored x)` and nook `i` steps to its 2nd choice so both succeed.
8. **Failed attempt thrown away whole:** Given an artificial constraint (e.g. a blocker filling nook `1`'s entire search window) -> When attempt `0` fails and attempt `1` (or caller retry) succeeds -> Then failed attempt exposes no partial nook list (`Plan == null`) and winning Plan records `Attempt = 1`.
9. **Parity with [places.toml](maker/places.toml):** Read `docs/sandbox/maker/places.toml` via `Sheets.Read` and assert unmirrored west-first bounds and `later_hall` / `footprint` / `basin` counts match.

**Planted mistakes (`small-world-plan.toml`):**
- Mirror without `- w` (`2000 - x`) or mirror Spot without `- 1`.
- Mirror **before** placing nooks / checking `C59` / `later_hall` gaps.
- Off-by-1 in nook clearance (`>= 20` instead of `> 20`) or `C59` using `&&` / `< 149`.
- Skip one-step backtracking (fail attempt immediately without trying `i - 1`'s next choice).
- Keep partial nooks when an attempt throws `NoRoom`.
- Omit `3h`, `3C` traps, or `3i` from reserved footprints, or drop `FillTopRow` from basins.
- Hardcode `420` start height or keep `800`-wide `Belfry`/`CrumbPocket` unshifted.

### Slice 2: Save & reopen the versioned Plan

**What it builds:** `SaveFile` serialization (`SaveFile.Version = 23` and Plan format tag `3` once assigned) writing/reading `SmallPlan` (Seed, Attempt, Mirrored, bands, footprints, later halls, approaches, basins + fill lines, 23 nooks + anchors + Wick 1), keeping `Version <= 22` files compatible.

**Tests (Given / When / Then):**
1. **Round-trip Small Plan (both mirrors):** Given a planned `SavedWorld` (mirrored `false` and `true`) -> When saved via `Saves` and reopened -> Then every `SmallPlan` field, coordinate, `Anchor`, `Mirrored` flag, and basin `FillTopRow` matches identically.
2. **Older saves still open cleanly:** Given a saved World fixture of `SaveFile.Version <= 20` (`First` / `Larger`) -> When opened and resaved -> Then `Opened.Plan` retains `Small == null` and exact pre-existing fields.
3. **Damaged bytes refused:** Given a saved file with out-of-bounds area (`x + width > 1998`), invalid `PlaceKind` / `ApproachSide`, mismatched nook anchor outside bounds, or truncated bytes -> When `Saves.OpenWorld` reads it -> Then `SaveRefusedException(SaveRefusal.Damaged)` is thrown cleanly.

**Planted mistakes:**
- Write `Mirrored = false` or omit flipping/saving basin `FillTopRow`.
- Guard `SmallPlan` read with wrong version boundary (crash on older v15–v22 files).
- Omit range/enum validation on read so corrupt bytes load bad coordinates.

### Slice 3: `WorldMaker` integration for `WorldRecipe.Small` (`Chance` step `56+`)

**What it builds:** Wires `SmallPlanner` into `WorldMaker.Make(seed, WorldRecipe.Small)` using the newly assigned `Chance` step numbers (`56+`), retrying discarded attempts up to `recipe.Attempts` (`20`) and stamping minimal dry ground / `Plan` summary checks (`C26–27`, `C32`, `C59`) with **no** `2000 × 600` chamber/ore carving yet (unless a minimal empty `World(2000, 600)` shell holds only frame & `Plan` until `3a.2`).

**Tests (Given / When / Then):**
1. **Seeds `1..100` in both forced mirrors:** Given `WorldRecipe.Small` across seeds `1..100` (plus forced `Mirrored = false` and `true`) -> When `WorldMaker.Make` runs -> Then all succeed cleanly with zero faults and balanced mirrors.
2. **Today's World untouched:** Given `WorldMaker.Make` on `First` (`1`, `2`, `max`) and `Larger` (`1..20`) -> When run after integration -> Then `CheckNumber()` hashes remain bit-identical.

**Planted mistakes:**
- Reuse an existing `ChanceOf(3..55)` step instead of the new `56+` step.
- Swallow `NoRoom` without clearing the failed `WorldPlan` between attempts.

---

## 6. Open questions and double-statements resolved

| What the sheets leave open or say twice | Where it appears | Decision for `3a.1` |
|---|---|---|
| `places-step-3.md` tables `21` kept boxes (omitting Dab's Ice Hollow), while `places.toml` has `22` (`ice_hollow` at `(1066, 324)` + `ice_hollow_approach`) | [places-step-3.md](places-step-3.md#keeping-the-next-doors-clear--3a3-3b), [places.toml](maker/places.toml#L4) | Reserve all **`22`** kept boxes including `ice_hollow` and its approach from `shaft_1100` |
| `Great Cave` says rows `141–194` (54 inside) in text vs `90 × 54` in `great-places` vs `530..619 × 139..196` (`90 × 58`) in `places.toml` | [places-step-3.md](places-step-3.md#the-way-home--3a24), [ticket-great-places.md](ticket-great-places.md#the-great-cave), [places.toml](maker/places.toml) | Reserve the full **`90 × 58`** shell `(530, 139, 90, 58)` so outer floor and ceiling stay protected |
| `Popper mine` origin says `(1540, 140)` (`24 × 9` drawing) vs *"Keep three more solid rows below it"* (`1540, 137, 24 × 12` in `places.toml`) | [places-step-3.md](places-step-3.md#five-families-six-devices--3c16), [places.toml](maker/places.toml) | Reserve **`(1540, 137, 24, 12)`** so all three floor rows below row `0` stay whole |
| `WorldMaker.Larger` flips `belfryIsLeft` independently of side lands, whereas `places-step-3.md` fixes Meadow Belfry-right before mirroring the whole World (`2000 - x - w`) | [WorldMaker.Larger.cs](../../game/Assets/Lantern/Rules/Making/WorldMaker.Larger.cs#L51), [places-step-3.md](places-step-3.md#1-where-the-walk-begins--3a-3b-3c) | Build Meadow Belfry-right west-to-east (`Start` `885` or `905` per dark-wood side) and mirror the whole `Plan` once at the end |
| `ticket-lands-places.md` shuffles side-land pieces & draws 2 upper shafts each, while `places-step-3.md` fixes `snowy_approach`, `ice_hall`, `tomb`, and `shared_water` | [ticket-lands-places.md](ticket-lands-places.md), [places-step-3.md](places-step-3.md#carry-the-old-walk-across--3a1) | Accept optional upper surface shaft coordinates into `SmallPlanner` during `3a.1` so the 23 nooks dodge them; keep side-piece carving in `3a.2` |
| `Dry lake` appears both as fixed `lampcap_lake` / `basin_1..4` and as an ordinary Caverns `ChamberKind.DryLake` | [places-step-3.md](places-step-3.md#dry-today--3b3-c3334), [ticket-chamber-kinds.md](ticket-chamber-kinds.md#which-kind-and-neighbours) | `3a.1` reserves all `5` fixed dry basins + `cistern_tank` with outlines and fill lines; random `DryLake` chamber kinds wait for ordinary chamber carving |
| `places-two.md` gives `Roofline` `425..445` windows, whereas `places-step-3.md` shifts surface row `450 -> 420` (cellars `-30` -> `395..415`) | [places-two.md](places-two.md#the-rare-finds), [places-step-3.md](places-step-3.md#nooks-and-checks-for-the-maker--3a2ac-3a-3b) | Use translated `places-step-3.md` targets (`395..415`, `290..400`, `110..270`) and search windows |
| `ticket-great-places.md` puts `Ice Hall`, `Tomb`, `Old Mine`, `Great Cave`, `Mother Lode` in random slots, while `places-step-3.md` fixes their coordinates in Small | [ticket-great-places.md](ticket-great-places.md), [places-step-3.md](places-step-3.md) | Use the fixed Small coordinates from `places-step-3.md` / `places.toml` before the final mirror |
