# Pacing check: the first Unity World

Written 2026-12-26 by the Game Director. **Read on paper and in [the pre-change picture](../design-system/pictures/plain-blocks-world.png) (redrawn by the Art Director afterwards with `docs/design-system/tools/plain-blocks.mjs`); nothing has run in Unity yet.** Checks [the 200 × 100 World](first-playtest-world.md) for two players under [the first slice](unity-side.md), [its minimal UI](first-world-ui.md), and [the evening sheet](first-unity-playtest.md).

Source speeds: walk `9` Blocks/s, dash `22` for `0.16` s (`~13` Blocks/s paced), Tether `reach` `6` and `pullSpeed` `18`, Loose dig `3.0`/s, Firm dig `1.5`/s, `Lamp` `130` (`-10` per air step, `Full` `60`).

> **Producer, 2026-12-26:** all four changes at the end are accepted, and so is the new question for the players. They go into the drawing and the game's copy of it together, after `U1` is merged.

## 1. The first ten minutes, minute by minute (pre-change check)

This table records the **before-changes** audit of the first draft (before the four accepted cures in [Applied cell changes](#applied-cell-changes-level-designer-pass-on-the-accepted-proposal) were added to [the drawing](first-playtest-world.md) and `FeelWorld.Text.cs`). For the current evening walkthrough with the Station 2 pull ledge, Cellar 10 entry light, deep pocket and sky-hook return line, see [First evening in the World](first-unity-playtest.md).

Counts assume two players trying things together, not sprinting straight right.

| Min | Where (`x`, `y`) | What the two players do (pre-change draft) | Time |
|---|---|---|---|
| **0:00–0:40** | **1** (`6..25, 51`) | Wake at `S` `(6, 51)` beside `L` `(10, 51)`. Run to `26` (`2.2` s pure walk), test jump, dash, and tapping Tether on each other. | `40` s |
| **0:40–1:25** | **2 & 3** (`26..56, 50..59`) | Walk 1-Block steps (`26..35`), duck under the sloped ceiling (`37..42, 56..57`), cross `-` (`48..51`), climb and drop the 3-tier `-` tower (`53, 56, 59`). *(Now also has the lit pull ledge `(39, 58)` `L` and `(39, 62)` `o`.)* | `45` s |
| **1:25–2:30** | **4** (`57..95, 41..56`) | **First swing** at `(59, 56)` -> `(67, 56)` -> `(75, 56)`, then the `14`-wide chasm (`81, 55` and `88, 55`). A player who falls to `y = 41` climbs `-` on the west wall (`78..80`). | `65` s |
| **2:30–3:30** | **5** (`96..107, 47..51`) | Dig `s` Silt (`3.0`/s), drop `r` Rubble, bounce pick off `h`/`i` at `(104..105, 51)` (`PickTooWeak`), see Tether refuse `s` and `r`. | `60` s |
| **3:30–5:00** | **6** (`109..125, 48..56`) | Climb the `d` hill to `56`, dig down (`1.5`/s) to brass `v` (`117..120, 48..49`), place Blocks or `-` to climb out. | `90` s |
| **5:00–6:30** | **7** (`126..150, 35..50`) | Drop down shaft `127..130` into pitch-black cave (`135..148`, `0` light), place a `Lamp`, swing on `(142, 42)`, mine `v` (`149..150, 36..38`), climb out. | `90` s |
| **6:30–7:20** | **8a, 8b & 9** (`150..187, 50..56`) | Walk `38` Blocks (`4.2` s run) past two timber houses, `c`, `KK`, `BB`, `L`. **In the first slice, doors, chests, crafting, and beds do nothing yet**, so players poke at props or plug `(169, 56)`. | **`30–50` s dead air** |
| **7:20–8:15** | **10** (`168..195, 34..50`) | Drop down shaft `192..195` into Cellar 10 *(pre-change: dark dead box; now lit at `(189, 35)` `L` and opening into the lit deep pocket `169..180 × 22..34`)*. With `3C.2` later, trip `:` (`179`) and dodge 5 pins on `-` (`37, 40`). | `55` s |
| **8:15–9:00** | **Way back** (`195 -> 6`) | Climb shaft `192..195` (`~6` s), then return west *(pre-change: `189`-Block dull walk with zero hooks east of `88`; now has the `12` sky return hooks from `(183, 56)` to `(88, 55)`)*. | **`30` s dull walk (before hooks)** |
| **9:00–10:00** | **Base** (`6..25`) | Back at `S` `(6, 51)`. Build near `L` `(10, 51)` or dig blind into solid `#` (`y = 11..44`) with nothing showing the buried `v` (`y = 22`) or `i` (`y = 5`). | `60` s |

**More than 20 s of nothing new (pre-change findings):**
1. **The return walk (`195 -> 6`, `~25–30` s):** `189` Blocks of flat backtracking after Station 10 hit a wall — **addressed by Change 1** (sky return hooks) and **Change 3** (lit deep pocket).
2. **Stations 8a–9 in slice 1 (`150..187`, `~30–50` s):** Doors, chests, workbench, and bed remain inert in the first slice (`#8a` cannot be entered without digging a `w` wall; players plug `#8b`'s `(169, 56)` gap and move on).

## 2. First swing, and Tether on a friend within five minutes

- **First swing:** Yes, early enough. Station 4 (`59, 56`) sits `53` Blocks from Start (`5.9` s sprint, `~1:25` in natural play), and oak-to-oak spacing (`8` Blocks) feeds cleanly into the `14`-wide gap.
- **Tether on a friend in the first 5 minutes:** **Missing as a map moment.** Nowhere in `x = 2..125` does one player reach a ledge the other cannot jump (`<= 3.5` up) and pull them up (`pullSpeed = 18`, `reach = 6`). Even in Station 4's rescue pit (`78..91`), the climb `-` is on the west wall (`78..80`), `12.2–17.2` Blocks from `(92, 51)` — more than twice Tether's `6`-Block reach — so the east friend cannot pull a fallen partner straight onto the east lip.

## 3. The way back from the far right, and the smallest cure

**Yes, it is dull:** climbing out of `192..195` (`6` s) and crossing `189` Blocks back to Start (`21.0` s pure run, `25–30` s with climbs and the chasm) has zero hooks between `195` and `88` — even the Station 6 tree at `110` lacks a hook.

**Smallest cure:** Add one high sky-hook line (`o`) from the patio `(183, 56)` across the house roofs (`150..175, 56`), Cave 7 sky, and tree `(110, 56)` into Station 4's `(88, 55)` (`Change 1` below). The whole return becomes a continuous high-speed swing line (`maxSpeed = 22`).

## 4. What would make them want to go on after the last place

Right now Station 10 (`168..191 × 35..43`) ends in a dark dead wall at `(168, 35)`. Open a **small lit deep pocket right under its west floor (`169..180 × 24..31`)** (`Change 3` below) with one `Lamp`, one `Hook`, a rich brass vein, and a floor of **`HardStone` and blue `ColdIronOre` (`PickTooWeak`)** underneath. Seeing warm light spill up through the cellar floor pulls both players down, lets them mine one last vein, shows them ore their Scrap pick cannot cut, and ends the tour with *"what breaks the blue ore, and how deep does this go?"*

## 5. One question to ask that the sheets do not ask yet

Neither [the Step 0 sheet](../playtest-sheet.md) nor the original evening sheet asked how two players used each other in the World itself (outside a boss Snare). Added to [the evening sheet](first-unity-playtest.md#later-observation-sheet-for-steps-23-worlds):

> **"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"**

## Applied cell changes (Level Designer pass on the accepted proposal)

All four accepted changes are now applied identically to [the drawing](first-playtest-world.md#1-the-feel-world-200--100-blocks) and `FeelWorld.Text.cs`. Level Designer adjustments for reach and spacing (`Tether reach = 6`, no aim flicker):

1. **Sky-swing return line (`12` `o` across `x = 95..183`):** `(183, 56)`, `(175, 62)`, `(167, 62)`, `(160, 62)`, `(152, 62)`, `(144, 56)`, `(136, 56)`, `(128, 56)`, `(119, 62)`, `(110, 56)`, `(102, 56)`, and `(95, 56)`.
   - *LD adjustment & reason:* Keeps every step `7..9` Blocks apart (the original `183 -> 162 -> 145 -> 129 -> 110` proposal left `17`–`21` Block spans over `#8b`, `#8a`, and Hill `#6`; lowered `144, 136, 128` from `y = 58` to `y = 56` so every flat-ground hook is `5.1 <= 6` from ground, and raised the five hooks over `#8b`, `#8a`, and Hill `#6` to `y = 62` so swings clear the `y = 57` roofs/hill in both directions, keeping `#8b`'s `(169, 56)` fault open and minimum hook spacing `6.08`).
2. **Minute-1 friend pull & swing perch at Station 2 (`x = 39..42`):** `(39, 58)` `L` and `(39, 62)` `o`, with `(40..42, 57)` as a `-` Platform extension (and `(40..41, 56)` open), plus Station 3's lowest Platform moved `2` west to `44..53` (`y = 53`).
   - *Reason:* Gives a `y = 58` lit perch above `(39, 53)` unreachable by jump (`>= 4 > 3.5`) from Station 2 or `(44, 54)`, reachable by Player A from Station 3's upper `-` (`y = 56`/`59`), where Player A standing sensibly on `(40..42, 57)` has clear sight (`CellCast`) through the `-` lip and Tether-pulls Player B cleanly onto `(40..42, 58)` from `(44..45, 54)` (`5.00..5.66 <= 6`).
3. **Deep ore-and-hook pocket under Cellar 10 (`169..180 × 22..34`):** cut `.` in `169..180 × 24..31` and `(169..170, 32..34)`, `-` at `(169..170, 26/29/32/34)` and `(173, 27)`, `L` at `(173, 28)` (`Light.cs` 8-way: `48` glow at `(170, 35)`, `86` at `(174, 24)`), **`o` moved to `(175, 29)`**, `v` at `(178..180, 25..26)`, `h` at `(172..177, 22..23)`, and `i` at `(174..175, 23)`.
   - *LD adjustment & reason:* Lowered `o` by 1 row from `(175, 30)` to `(175, 29)` so players standing on the pocket floor at `(175, 24)` can grab it directly (`5.1 <= 6`, vs `6.1 > 6` at `y = 30`).
4. **Cellar 10 entry light (`x = 189, y = 35`):** `(189, 35)` `L` (`1` cell, as proposed; `30` at `(179, 35)`, `34` at `(172, 35)`).
