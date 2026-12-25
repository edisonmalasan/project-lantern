# Ticket 2F ([#90](https://github.com/edisonmalasan/project-lantern/issues/90)). Rules: a room that counts

Written 2026-12-25 by the Assistant Producer (AI), reviewed by QA. Part of [step 2](step-2.md), row 1 (Building). **Rules only, engine-free, tests first; nothing of it runs in Unity yet.**

**Sources:** [step 2](step-2.md) (row 2F), [what makes a room count](crafting-and-home.md#what-makes-a-room-count), `docs/sandbox/screens-two.md` "What the door tells you (step 2)" and "Open from the screens of step 2" (on `docs/screens-step-2`, `c1e2abf9`), `docs/sandbox/words-step-2.md` section 4 (on `docs/words-step-2`, `0e65132a`: the Writer's wording wins), and Producer's note on saving `"since Bright {number}"`. Checked against `next-playtest` (`50bbb6a1`, after the side lands merge).

**Needs:** `#59` (merged) and [ticket 2C (#89)](ticket-back-walls.md) (built back walls).

---

## What you can do afterwards

Ask any door in the World whether the space behind it counts as a room. The rules find the room on the side you stand on (or behind the door if you stand outside; or the smaller if neither closes), check all eight requirements (door, light, table, chair, closed walls, built back walls, size 30 to 400 and at least 3 high, safe from sick ground and bosses), name the nearest gap and nearest missing back wall by Spot, and report who lives there and since which Bright. Rooms are re-checked only when a Block, wall or object changes near them, and who lives in which room (and since which Bright) is saved with the World and sent to Guests.

---

## Exact rules and numbers

### 1. The eight checks of a room

| # | Check | Rule | Fails as (Writer's key) |
|---:|---|---|---|
| 1 | **Door** | At least one `ObjectKind.Door` on the room's boundary (counts whether `IsOpen` is `true` or `false`) | `room.no_door` |
| 2 | **Light** | At least one permanent light object inside the room's interior Spots (`Lamp`, `LampPost`, `PaperLantern`, `PearlLamp`; data flag `IsRoomLight` on `ObjectType`, not wild `Lampcap`, not `UnlitLamp`, not temporary `StreetLamp` / `PorchLight`) | `room.no_light` |
| 3 | **Table** | At least one table inside the interior (`ObjectKind.Table`; data flag `IsRoomTable` on `ObjectType`) | `room.no_table` |
| 4 | **Chair** | At least one chair inside the interior (`ObjectKind.Chair`; data flag `IsRoomChair` on `ObjectType`) | `room.no_chair` |
| 5 | **Walls (closed)** | Enclosed 4-connected (orthogonal: left, right, up, down) by boundary Spots: any Block that `CarriesFeet` (`Kind != BlockKind.None && !IsOff`, so solid Blocks **and** Platforms count; switched-off Blocks do **not**) or any Spot of an `ObjectKind.Door` (open or shut). Diagonal corners do not leak | `room.gap` (with `NearestGap`) |
| 6 | **Back walls** | Every interior Spot has a **built** back wall (`WallType.Of(world[spot].Wall).IsBuilt`: `BuiltStone`, `BuiltTimber`, `BuiltBrick` or `BuiltGlass`). Natural walls (`Stone`, `FrozenSoil`, `Sandstone`) count as missing, because Mobs can appear in front of them | `room.no_back` (with `NearestMissingBack`) |
| 7 | **Size** | Interior Spot count is **30 to 400** inclusive, **and** height is **at least 3** (tallest continuous vertical run of interior Spots inside the room ≥ 3) | `room.too_large` (> 400 with no gap), `room.too_small` (< 30), `room.too_low` (< 3 high) |
| 8 | **Safe** | (a) No Block with `Sickness != Sickness.None` (`Hush`, `Crumble`, `Hurry`) within **12** Blocks of any interior Spot (Euclidean distance ≤ 12); (b) no interior Spot (and not the door itself) lies inside a boss's place (`isBossPlace`: `WorldPlan.Belfry`, active/kept boss areas via `BossKeeps`, unbeaten boss frames, `EmptyPlot`) | `room.sick` (with distance in Blocks), `room.boss` |

- **All eight checks still report when something is open (1 to 3):** even if a wall has a gap or the space exceeds 400, the report still counts light, table, chair, back walls, size and safety on the pocket up to the gap (or the first 400 BFS Spots if no gap is found), so players can build in any order.
- **Multi-Spot furniture:** an object inside the room (such as a 2 × 1 `Table` or 1 × 3 `LampPost`) counts if any of its `Spots` lies in the room's interior (its ground stands on the floor boundary, and its own Spots are air inside the room).

### 2. Choosing which side of a door

Normalize `door` to `objects[door].Spot` (the bottom Spot of the 1 × 2 Door); throw `ArgumentException` in `RoomCheck.FromDoor` if no Door stands there.

A door (`ObjectKind.Door`, 1 wide × 2 high at `(dx, dy)` and `(dx, dy + 1)`) has two adjacent sides:
- **Left side:** `(dx - 1, dy)` and `(dx - 1, dy + 1)`
- **Right side:** `(dx + 1, dy)` and `(dx + 1, dy + 1)`

Seed each side's BFS with whichever of `(dx ± 1, dy)` and `(dx ± 1, dy + 1)` are inside the World and not boundary Spots (if none, that side has `Size = 0` and is not closed). Starting from where the player stands (`player.X < dx + 0.5f` → left is the player's side; `>= dx + 0.5f` → right is the player's side):
1. Check the **player's side** first. If it closes (`WallsClosed` and `Size <= 400`), return that side.
2. Otherwise check the **other side** (behind the door). If it closes, return that side.
3. If **neither** side closes, return the **smaller** side (fewer interior Spots in its pocket/BFS). If both have the same `Size` (including both hitting 400 or both 0), return the player's side. A side that is walled up (`Size = 0`) never counts as the smaller one.

A boundary Spot on the World's outer edge (such as `Frame`) closes the room normally; reaching a non-boundary Spot on `x == 0`, `x == Width - 1`, `y == 0`, or `y == Height - 1` is an open leak (`WallsClosed = false`).

### 3. Flood-fill, nearest gap (distinguishing holes from low rooms), and nearest missing back wall

1. **Fast path (initial BFS from the door's side, cap 401 open Spots):**
   - Run 4-connected BFS over non-boundary Spots starting from the chosen side's seed Spot(s).
   - If BFS finishes with `<= 400` interior Spots and reaches no non-boundary Spot on the World's outer edge: **Walls are closed** (`WallsClosed = true`, `TooLarge = false`, `NearestGap = null`).
2. **Finding holes when the room did not close (hit 401 Spots or leaked to the World edge):**
   - Simply closing *every* 1- or 2-Block pinch in the visited set fails in a low (2-high) room or corridor, where every column inside the room is a 2-Block pinch and the first column beside the door would wrongly be reported as the gap. Instead, close only pinches that **border the open outside**:
   - **Expand search:** continue the 4-connected BFS from the door up to a cap of **3,000** open Spots (`Visited`). Let `Frontier` be every Spot in `Visited` that either lies on the World's outer edge (`x == 0`, `x == Width - 1`, `y == 0`, `y == Height - 1`) or has a 4-neighbour open Spot outside `Visited`.
   - **Classify pinches:** a Spot `s` in `Visited` is a **pinch Spot** if it belongs to a 1-Spot or 2-Spot straight opening flanked immediately at both opposite ends by boundary Spots:
     - Vertical 1-pinch: `s = (x, y)` open, `(x, y - 1)` and `(x, y + 1)` boundary.
     - Vertical 2-pinch: `(x, y)` and `(x, y + 1)` both open, `(x, y - 1)` and `(x, y + 2)` boundary.
     - Horizontal 1-pinch: `s = (x, y)` open, `(x - 1, y)` and `(x + 1, y)` boundary.
     - Horizontal 2-pinch: `(x, y)` and `(x + 1, y)` both open, `(x - 1, y)` and `(x + 2, y)` boundary.
   - **Find `OpenOutside`:** starting from every non-pinch Spot in `Frontier` (plus every Spot in `Visited` on the World's outer edge), flood-fill 4-connected through **non-pinch** Spots in `Visited`.
   - **Find `OuterPinches`:** every pinch Spot in `Visited` that has at least one 4-neighbour in `OpenOutside`, together with its partner Spot if it belongs to a 2-Spot pinch (so a 2-Block hole is closed whole even if only one of its two Spots touches `OpenOutside`).
   - **Close `OuterPinches` and re-flood from the door's side (cap 401 Spots):**
     - If the door's side now closes within `<= 400` interior Spots without touching any World-edge open Spot or any Spot in `OpenOutside`:
       - Report **`WallsClosed = false`, `TooLarge = false`**.
       - Evaluate all remaining checks (light, table, chair, back walls, size, height, safe) on this closed pocket!
       - Set **`NearestGap`** to the Spot in `OuterPinches` that is directly 4-adjacent to this closed pocket and has the **smallest BFS distance from the door** (tie-break: lower `y`, then lower `x`).
     - Otherwise (still exceeds 400, reaches `OpenOutside` without crossing `OuterPinches`, or touches the World edge):
       - Report **`WallsClosed = false`, `TooLarge = true`, `NearestGap = null`**.
       - Evaluate all remaining checks on the first **400** Spots of the initial BFS.
3. **Four drawn examples (required as unit tests in Slice 2F-1):**

   Legend: `#` boundary Block, `D` Door (at `x = 0, y = 1..2`), `.` open air, `g` expected `NearestGap`, `h` second hole (further).

   **(a) Low room 2 high and 8 long, open at its far end (`x = 9`):**
   ```
   y=4  . . . . . . . . . . . .
   y=3  # # # # # # # # # # . .
   y=2  D . . . . . . . . g . .   <- x=1..8 are interior pinches; x=9 borders OpenOutside (x>=10)
   y=1  D . . . . . . . . g . .
   y=0  # # # # # # # # # # # #
        0 1 2 3 4 5 6 7 8 9 10
   ```
   - `OpenOutside` is `x >= 10` (non-pinched open air). `OuterPinches` is `{(9, 1), (9, 2)}` only — never `x = 1` beside the door!
   - Result: `WallsClosed = false`, `TooLarge = false`, **`NearestGap = (9, 1)`**, `Size = 16`, `Height = 2` (fails height & size as well as walls).

   **(b) Normal room (10 × 4) with one 1-Block hole in the ceiling at `(5, 5)`:**
   ```
   y=6  . . . . . . . . . . . .
   y=5  # # # # # g # # # # # #   <- g = (5, 5)
   y=4  # . . . . . . . . . . #
   y=3  # . . . . . . . . . . #
   y=2  D . . . . . . . . . . #
   y=1  D . . . . . . . . . . #
   y=0  # # # # # # # # # # # #
        0 1 2 3 4 5 6 7 8 9 10 11
   ```
   - `OpenOutside` is `y >= 6`; `OuterPinches = {(5, 5)}`.
   - Result: `WallsClosed = false`, `TooLarge = false`, **`NearestGap = (5, 5)`**, `Size = 40`, `Height = 4`.

   **(c) The same room with two holes: ceiling `(5, 5)` and right wall `(11, 2)`:**
   ```
   y=6  . . . . . . . . . . . . .
   y=5  # # # # # g # # # # # # .  <- g = (5, 5), BFS dist 8 from (1,1)
   y=4  # . . . . . . . . . . # .
   y=3  # . . . . . . . . . . # .
   y=2  D . . . . . . . . . . h .  <- h = (11, 2), BFS dist 11 from (1,1)
   y=1  D . . . . . . . . . . # .
   y=0  # # # # # # # # # # # # #
        0 1 2 3 4 5 6 7 8 9 10 11 12
   ```
   - `OuterPinches = {(5, 5), (11, 2)}`. Closing both closes the 40-Spot room.
   - Result: `WallsClosed = false`, `TooLarge = false`, **`NearestGap = (5, 5)`** (the nearer hole), `Size = 40`, furniture & back walls counted inside all 40 Spots. Closing `(5, 5)` then moves `NearestGap` to `(11, 2)`.

   **(d) Normal room with no far wall at all (`x = 11, y = 1..4` completely open):**
   ```
   y=6  . . . . . . . . . . . . .
   y=5  # # # # # # # # # # # . .
   y=4  # . . . . . . . . . . . .  <- 4 high open end: no 1- or 2-Block pinch
   y=3  # . . . . . . . . . . . .
   y=2  D . . . . . . . . . . . .
   y=1  D . . . . . . . . . . . .
   y=0  # # # # # # # # # # # # #
        0 1 2 3 4 5 6 7 8 9 10 11 12
   ```
   - The door's side reaches `OpenOutside` without crossing any 1- or 2-Block pinch (`OuterPinches` does not separate the door from `OpenOutside`).
   - Result: `WallsClosed = false`, **`TooLarge = true`**, **`NearestGap = null`**, remaining checks evaluated on the first 400 BFS Spots.

   **Changed while building it (Item Programmer, 2026-12-25):**
   - The cap is 3,000 and not 800: with a hole near the door, the open fills 800 Spots before the far end of a large room is seen, and the room would be called too large. 3,000 is enough for any room whose last corner is within 37 steps of its door, such as 20 × 20. In a longer one with a hole near the door the card says "too large" and names no gap.
   - A narrow hole in the World's outermost row or column is itself the gap; it is not flooded from.
   - A side that is walled up reports `BackWallsComplete = false`.
4. **Nearest missing back wall (`NearestMissingBack`):**
   - Among the room's interior Spots where `!WallType.Of(world[spot].Wall).IsBuilt`, the one with smallest Manhattan distance `|x - dx| + |y - dy|` from the door's bottom Spot `(dx, dy)` (tie-break: lower `y`, then lower `x`). `null` if every interior Spot has a built back wall.
5. **Relative direction (`{way}`):**
   - Offset `(target.X - dx, target.Y - dy)` — horizontal (`to the left` / `to the right`) and vertical (`up` / `down`), formatted by the screen from the `Spot`s returned in the report.

### 4. Residents, rooms, and `"since Bright {number}"`

2F builds the room registry and occupancy storage (`WorldRooms`, on `SavedWorld.Rooms`) so that 2G (Crumb) and 2J (Peg) plug straight in without changing the save format again:

- **`ResidentKind : byte`** (numbers are saved with the World — never renumber; add later Residents at the end):
  - `None = 0`, `Crumb = 1`, `Peg = 2`.
- **What `WorldRooms` stores for each occupied room:**
  - `ResidentKind Resident` (unique — one room per Resident).
  - `Spot Anchor`: Store `Anchor` as an interior Spot (initialized to the room's canonical lowest-`y`, lowest-`x` interior Spot). If a Block is placed on `Anchor` while the room still exists via any tracked boundary door, move `Anchor` to the room's new canonical interior Spot; if a wall splits the room into two closed rooms, keep the Resident in the half containing `Anchor` (or if the dividing wall covered `Anchor` itself, in the half with the lower canonical Spot).
  - `long MovedInDay`: 0-indexed `WorldClock.Day` when the Resident moved in (**must be `>= 0` and `<= clock.Day`** on load).
  - **Display number:** `WorldClock.Day` is 0 on a new World's first Bright, so `"since Bright {number}"` is **`MovedInDay + 1`** (`Day 0` → `Bright 1`, `Day 2` → `Bright 3`).
- **`Assign` preconditions:**
  - `Assign(resident, door, playerX, day)` requires `resident != ResidentKind.None`, `day >= 0`, `report.IsRoom == true` (else `Refusal.NotNeeded`), and no other Resident in the room (else `Refusal.Taken`); if `resident` already occupies another room, it vacates the old room and assigns the new one in the same step.
- **Two doors, broken occupied rooms, and merged occupied rooms:**
  - If a room has two doors and Crumb lives in it, asking **either** door reports `Crumb` and `MovedInBright`, and `Assign` refuses to place a second Resident into the same room (`Refusal.Taken`).
  - When an occupied room is open (`WallsClosed == false`), `ReportFor` matches any Resident whose `Anchor` lies inside the visited pocket (up to `NearestGap` or the 400-Spot cap) so the Resident stays assigned (`room.lives_open` + `room.gap` / `room.no_back`).
  - If breaking a wall merges two occupied rooms, both Residents stay assigned to their anchors, `IsFreeRoom` returns `false`, and `ReportFor` reports the Resident whose `Anchor` is nearest to the door (Manhattan distance, tie-break lower `ResidentKind`).
  - Saving and reloading while an occupied room is broken preserves its Resident, `Anchor`, and `MovedInDay`.
- **Incremental re-checking (`WorldRooms.ChangedAt(Spot)`):**
  - Each tracked room (occupied rooms and any door currently watched by a player) keeps its axis-aligned bounding box expanded by 1 (for walls/doors) and by 12 (for sick ground).
  - When a Block, back wall or object changes at `spot`, only tracked rooms whose expanded box contains `spot` are marked dirty and re-evaluated — never scanning the whole World.

**Changed while building it (Item Programmer, 2026-12-25):**
- `Assign` takes no day: `WorldRooms` knows the World's clock and uses its day. Who is assigned to the room they already have keeps their day.
- `IsFreeRoom` also wants to know where the player stands, or a door between two rooms could not say which it means.
- If a corner of fewer than 30 Spots without a door is cut off with `Anchor` in it, `Anchor` goes to the rest of the room. The corner could never be a room again.
- If the dividing wall covers `Anchor`, a closed half with a door comes before one without; of two alike, the one with the lower canonical Spot.
- While a room is open, all that was looked at to find the hole counts as near it too, not only the 12 Spots round the room: a wall far off can decide whether there is a gap to name.

### 5. What a door report holds (`RoomReport`)

Returned for any door check (and sent over the network to Guests):
- `Spot Door` (the door's lowest Spot)
- `bool HasDoor`, `bool HasLight`, `bool HasTable`, `bool HasChair`
- `bool WallsClosed`, `bool BackWallsComplete`
- `int Size` (interior Spots counted), `int Height` (tallest continuous interior column), `bool TooLarge`
- `bool SafeFromSickness`, `int? SickDistance` (nearest sick Block distance in whole Blocks, rounded away from zero, when `<= 12`), `bool InBossPlace`
- `Spot? NearestGap`, `Spot? NearestMissingBack`
- `ResidentKind Resident`, `long MovedInBright` (`0` if unoccupied, else `MovedInDay + 1`)
- `ResidentKind WaitingResident` (`None` until 2G wires waiting Residents)
- Derived `bool IsRoom`: all 8 checks pass (`HasDoor && HasLight && HasTable && HasChair && WallsClosed && BackWallsComplete && !TooLarge && Size >= 30 && Size <= 400 && Height >= 3 && SafeFromSickness && !InBossPlace`).
- Derived `int PassedCount`: 0 to 8 (one for each of the 8 pictures on the door card).

---

## Game Designer decisions (2026-12-25)

1. **Natural back walls in a room:** Do natural cave walls (`Stone`, `FrozenSoil`, `Sandstone`) count for a room, or only built back walls (since Mobs still spawn in front of natural walls)?
   - **Decided.** **only built back walls** (`WallType.IsBuilt`, including `BuiltGlass`) count.
2. **Height "at least 3 high":** Must every column of the room be 3 high, or at least one continuous vertical span of 3 interior Spots?
   - **Decided.** **tallest continuous vertical span ≥ 3** (so a room with a 2-high doorway alcove or sloped roof still passes, while a 15 × 2 corridor of 30 cells fails with `Height == 2`).
3. **What counts as a table, chair or light in step 2:** Does a `Workbench` count as a table, or a `Bed` as a chair, or a wild `Lampcap` as a light?
   - **Decided.** `Table` only for table; `Chair` only for chair; `Lamp`, `LampPost`, `PaperLantern`, `PearlLamp` for light (all via data flags on `ObjectType` so later furniture sets need no code).
4. **Gap vs "over 400":** How wide can a wall gap be before the room counts as "over 400 / open somewhere far off"?
   - **Decided.** **1-Block or 2-Block** pinches bordering `OpenOutside` whose closing bounds the room within ≤ 400 cells count as gaps (`room.gap`); wider openings (3+ Blocks) or enclosed halls > 400 cells report `room.too_large`.
5. **Sick-ground distance metric:** Euclidean (`dx² + dy² <= 144`) or Chebyshev (`max(|dx|, |dy|) <= 12`)?
   - **Decided.** **Euclidean** (`<= 12` from any interior Spot, matching `LampsKeepOff = 12` and `StationsNear = 16`).
6. **Two-line reason order when a room fails:** Confirm the 8-row priority order from `screens-two.md` / `words-step-2.md`: (1) gap, (2) missing back wall, (3) > 400, (4) < 30, (5) < 3 high, (6) missing door/light/table/chair (combined when 2 or 3 of light/table/chair are missing via `room.no_two` / `room.no_three`), (7) sick ground, (8) boss's place.
   - **Decided.** use that exact order from `words-step-2.md`. When a gap can be located, count the furniture on the inside up to the gap. A chair just outside it cannot help.

---

## Slices (each playable, tested, counted and mergeable alone)

### Slice 2F-1: Room finder (`RoomCheck`, `RoomReport`, `ObjectType` room flags)
Needs 2C-1 (`WallType.IsBuilt`).
- Add `IsRoomLight`, `IsRoomTable`, `IsRoomChair` flags to `ObjectType`.
- Implement `RoomCheck.FromDoor(World, WorldObjects, Spot door, float playerX, Predicate<Spot> isBossPlace)` returning `RoomReport` (with `Resident = None`, `MovedInBright = 0` at this slice) plus the interior Spot set / canonical Spot / boundary doors / chosen side (`bool isRight`).

*Edge tests first:*
- Exact size edges: 29 interior Spots fails (`Size == 29`, `IsRoom == false`); 30 passes (`10 × 3`); 400 passes (`20 × 20`); 401 fails (`TooLarge == true`).
- Exact height edges: `15 × 2` (30 Spots, height 2) fails (`Height == 2`, `IsRoom == false`); `10 × 3` (30 Spots, height 3) passes; room with a 2-high alcove beside a 3-high main space passes.
- Boundary rules: solid Blocks, Platforms, and Doors (both `IsOpen == false` and `IsOpen == true`) close the room; a switched-off Block (`IsOff == true`) does **not** close it; diagonal corner with no shared edge does **not** leak; a boundary Spot on the World's outer edge (`Frame`) closes normally, while a non-boundary Spot on `x == 0`, `x == Width - 1`, `y == 0`, or `y == Height - 1` is an open leak.
- Door normalization & side selection: calling `FromDoor` with the top Spot of a 1 × 2 Door normalizes to its bottom Spot; calling on a non-Door Spot throws `ArgumentException`; player inside a closed room sees that room; player outside sees the closed room behind the door; if both sides close, sees player's side; if one side is completely blocked beside the door (`Size = 0`), picks the other side; if neither closes and both have equal `Size` (including both 400 or both 0), returns the player's side.
- **All four drawn gap examples (above):**
  - (a) Low room 2 × 8 open at far end `x = 9` → `NearestGap == (9, 1)`, `Size == 16`, NOT `(1, 1)` beside the door.
  - (b) Normal room 10 × 4 with one ceiling hole at `(5, 5)` → `NearestGap == (5, 5)`, `Size == 40`.
  - (c) Same room with two holes `(5, 5)` and `(11, 2)` → `NearestGap == (5, 5)`, `Size == 40`, furniture counted inside all 40 Spots; closing `(5, 5)` moves `NearestGap` to `(11, 2)`.
  - (d) Normal room with no far wall at all → `TooLarge == true`, `NearestGap == null`.
- Back walls: all `BuiltStone`/`BuiltTimber`/`BuiltBrick`/`BuiltGlass` (and mixes) pass; one missing Spot or one natural `WallKind.Stone`/`FrozenSoil`/`Sandstone` Spot fails with `NearestMissingBack` at the nearest such Spot; closing that Spot moves `NearestMissingBack` to the next nearest.
- Furniture: missing each of light, table, chair fails individually; all four lights (`Lamp`, `LampPost`, `PaperLantern`, `PearlLamp`) pass; `UnlitLamp` and wild `Lampcap` do not count as a room light; `Workbench` and `Bed` do not count (per Q3).
- Safe edges: sick Block (`Hush`, `Crumble`, `Hurry`) at Euclidean distance 12 fails (`SafeFromSickness == false`, `SickDistance == 12`); at distance 13 passes; interior Spot or door in `isBossPlace` fails (`InBossPlace == true`).

### Slice 2F-2: `WorldRooms` registry, incremental re-check, and World saving (`SaveFile`)
Needs 2F-1.
- Add `ResidentKind` and `WorldRooms` (on `SavedWorld.Rooms`): `Assign`, `Vacate`, `ReportFor(door, playerX)`, `ChangedAt(spot)`, `IsFreeRoom(door)`.
- Store `Anchor` as an interior Spot; handle placing a Block on `Anchor`, splitting an occupied room, merging two occupied rooms, two-door rooms sharing one Resident, and broken occupied rooms (including saving & reloading while broken).
- Save and load `SavedWorld.Rooms` at the end of the World file under the next `SaveFile` version (version 9 if merged next; raise only at merge time per Q19), storing each occupied room's `ResidentKind`, interior `Anchor` Spot, and `MovedInDay` (validated: `Spot` inside World, known non-`None` `ResidentKind`, unique Residents, `0 <= MovedInDay <= clock.Day`).
- Older World save files (versions 1–8) still open cleanly with 0 occupied rooms.

*Edge tests first:*
- `Assign` preconditions: rejects `ResidentKind.None`, `day < 0`, invalid room (`Refusal.NotNeeded`), and room occupied by another Resident (`Refusal.Taken`); re-assigning the same Resident to another valid room vacates the old room and assigns the new one in the same step.
- `MovedInBright`: assigning `Crumb` on `clock.Day == 0` → `MovedInBright == 1`; on `clock.Day == 2` → `MovedInBright == 3`.
- Two doors on the same room: asking either door returns `Crumb` and `MovedInBright`; assigning `Peg` to the second door returns `Refusal.Taken`.
- Anchor & splits: placing a Block directly on `Anchor` moves `Anchor` to the room's new canonical interior Spot; splitting an occupied room with a dividing wall keeps the Resident in the half containing `Anchor` (or the half with the lower canonical Spot if the dividing wall covered `Anchor` itself).
- Broken & merged occupied rooms: breaking a wall in Crumb's room keeps Crumb assigned and reports `WallsClosed == false` + `NearestGap` after `ChangedAt(spot)`; merging two occupied rooms keeps both Residents assigned, returns `IsFreeRoom == false`, and `ReportFor` reports the Resident whose `Anchor` is nearest to the door (tie-break lower `ResidentKind`).
- Incremental re-check: changing a Block 15 Spots away does **not** re-check the room; changing a Block 12 Spots away (sick-ground radius) **does**.
- Round-trip save and load preserves Resident, `Anchor` and `MovedInDay` (including while an occupied room is broken); corrupted file (`MovedInDay > clock.Day`, duplicate Resident, unknown `ResidentKind`, Spot outside World) throws `InvalidDataException` and changes nothing; every older save file in `SavesTests` still opens.

### Slice 2F-3: Online door card (`WorldHost`, `WorldGuest`, `Messages`)
Needs 2F-2.
- Add Guest → Host `MessageKind.WatchDoor` (door `Spot`, or stop watching) and Host → Guest `MessageKind.DoorReport` (the full `RoomReport`). Raise `Messages.Version` by 1 at merge time.
- Each player watches at most one door at a time (a new `WatchDoor` replaces their previous watch); two players watching the same door or two doors of the same room each receive live `DoorReport` updates independently, and one stopping or disconnecting does not affect the other.
- Record the chosen side (`bool isRight`) when `WatchDoor` succeeds so live re-pushes while building do not flip sides if the player steps through the doorway.
- `WorldGuest.WatchDoor` refuses locally when `!IsIn`, `Ground != null && Ground.IsUnknown(spot)`, or no Door stands there; the Host is the sole authority for `RoomReport` (never computed from the Guest's partial Chunks), normalizes top/bottom Door Spots, checks `asked.IsTooFast` (`Refusal.TooFast`) and reach, and drops the watch if the Door is removed (the Guest clears its open report when the Chunk's `Objects` update removes the Door).
- While a player watches a door, any change (`BlockHost`, wall place/break, `ObjectHost`, `WorldRooms`) that dirties that room pushes a fresh `DoorReport` to that player automatically so *"the pictures change while you build"*.
- Boss places passed by `WorldHost` include `WorldPlan.Belfry`, active `BossKeeps`, and `EmptyPlot` spots.
- A late-joining Guest gets the saved `Resident` and `MovedInBright` on their first `WatchDoor`.

*Edge tests first:*
- Host and Guest see the exact same `RoomReport` (all 8 checks, `Size`, `Height`, `NearestGap`, `NearestMissingBack`, `SickDistance`, `Resident`, `MovedInBright`) at 150 ms round-trip and 2% loss.
- Two players watching the same door (and watching two different doors of the same room) both receive live updates independently; one stopping or disconnecting leaves the other watching.
- Stepping through the doorway while building does not flip the watched room's side.
- Guest opens a door card on an incomplete room, then places the missing chair, closes the gap, and fills the last back wall: each edit pushes an updated `DoorReport` until `IsRoom == true` and `PassedCount == 8`.
- `WorldGuest.WatchDoor` refuses locally on `!IsIn`, `Ground.IsUnknown(spot)`, or non-Door Spot; Host normalizes top/bottom Door Spots, enforces reach and `asked.IsTooFast` (`Refusal.TooFast`), and drops the watch when the Door is removed (Guest clears open report when `Objects` removes the Door).
- Guest asks for a door inside the Belfry → `InBossPlace == true`.
- Late-joining Guest (and reconnecting Guest after save/close/reopen) sees the saved `Resident` and `MovedInBright` on their first `WatchDoor`.

---

## Files touched

- `game/Assets/Lantern/Rules/ObjectType.cs` (`IsRoomLight`, `IsRoomTable`, `IsRoomChair`)
- New: `game/Assets/Lantern/Rules/RoomCheck.cs`, `RoomReport.cs`, `WorldRooms.cs` (`ResidentKind`)
- `game/Assets/Lantern/Rules/Saved.cs` (`SavedWorld.Rooms`), `SaveFile.cs` (next World save version)
- `game/Assets/Lantern/Rules/Messages.cs`, `WorldHost.cs`, `WorldGuest.cs`
- Tests in `game/Assets/Lantern/Tests/Rules/` (including a new save-version fixture in `SavesTests`) and planted-mistake list(s) in `tools/rules/breaks/`

## What is not in it

- Crumb knocking, waking, walking home, or moving into a free room on their own (ticket 2G — 2G calls `WorldRooms.Assign` and supplies `WaitingResident`).
- Peg moving in and hanging the door (ticket 2J).
- Resident happiness wishes (4 wishes, 5% discounts) and great lamps (step 3).
- Unity door card UI, beating frame on the gap, flame leaning in a draught, and sound.
