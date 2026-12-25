# Ticket 2F. Rules: a room that counts

Draft by the Assistant Producer (AI), 2026-12-25, for QA review before opening on GitHub. Part of [step 2](step-2.md), row 1 (Building). **Rules only, engine-free, tests first; nothing of it runs in Unity yet.**

**Sources:** [step 2](step-2.md) (row 2F), [what makes a room count](crafting-and-home.md#what-makes-a-room-count), `docs/sandbox/screens-two.md` "What the door tells you (step 2)" and "Open from the screens of step 2" (on `docs/screens-step-2`, `b10d0f56`), `docs/sandbox/words-step-2.md` section 4 (on `docs/words-step-2`, `0e65132a`: the Writer's wording wins), and Producer's note on saving `"since Bright {number}"`. Checked against the code on `origin/merge/lands` (`d2344d3e`).

**Needs:** [ticket 2C](ticket-back-walls.md) (built back walls).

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

A door (`ObjectKind.Door`, 1 wide × 2 high at `(dx, dy)` and `(dx, dy + 1)`) has two adjacent sides:
- **Left side:** `(dx - 1, dy)` and `(dx - 1, dy + 1)`
- **Right side:** `(dx + 1, dy)` and `(dx + 1, dy + 1)`

Starting from where the player stands (`player.X < dx + 0.5f` → left is the player's side; `>= dx + 0.5f` → right is the player's side):
1. Check the **player's side** first. If it closes (`WallsClosed` and `Size <= 400`), return that side.
2. Otherwise check the **other side** (behind the door). If it closes, return that side.
3. If **neither** side closes, return the **smaller** side (fewer interior Spots in its pocket/BFS; if tied, pick the player's side). If a side has both Spots beside the door blocked by solid Blocks/doors, that side has 0 interior Spots (cannot be entered; try the other side first).

### 3. Flood-fill, nearest gap, and nearest missing back wall

- **Flood-fill:** 4-connected BFS starting from the non-boundary Spot(s) immediately beside the door on the chosen side, stopping once **401** interior Spots are reached or the BFS runs out of Spots or touches the World's outer edge (`x == 0`, `x == Width - 1`, `y == 0`, `y == Height - 1`).
- **Closed vs Gap vs Too large:**
  - If BFS finishes with `<= 400` Spots and never touches the World's outer edge: **Walls are closed** (`WallsClosed = true`, `NearestGap = null`, `TooLarge = false`).
  - If BFS reaches 401 Spots or touches the World's outer edge: the space is **not closed**. To tell *"Something is open"* (`room.gap`) from *"More than 400 inside, or open somewhere far off"* (`room.too_large`):
    - Search visited Spots (in BFS order from the door, tie-break lower `y`, then lower `x`) for a **1-Block or 2-Block pinch** — a 1-Spot or 2-Spot straight opening flanked on both opposite ends by boundary Spots (boundary directly above and below for a side-wall gap; boundary directly left and right for a floor/ceiling gap) such that treating those 1–2 Spots as blocked makes the door's side close within `<= 400` interior Spots without touching the World edge.
    - If found: `WallsClosed = false`, `TooLarge = false`, **`NearestGap`** is the nearest Spot of that pinch to the door (for the beating frame, the draught direction, and `{way}`), and the room's interior for the remaining checks is the closed pocket up to that gap!
    - If no 1–2 Block pinch closes the space within 400 Spots (e.g., a hall of 450 cells or a whole wall missing): `WallsClosed = false`, `TooLarge = true`, `NearestGap = null`, and the remaining checks inspect the first 400 visited Spots.
- **Nearest missing back wall (`NearestMissingBack`):** among the room's interior Spots where `!WallType.Of(world[spot].Wall).IsBuilt`, the one with smallest Manhattan distance `|x - dx| + |y - dy|` from the door's bottom Spot `(dx, dy)` (tie-break: lower `y`, then lower `x`). `null` if every interior Spot has a built back wall.
- **Relative direction (`{way}`):** offset `(target.X - door.X, target.Y - door.Y)` — horizontal (`to the left` / `to the right`) and vertical (`up` / `down`), as formatted by the screen from the `Spot`s returned in the report.

### 4. Residents, rooms, and `"since Bright {number}"`

2F builds the room registry and occupancy storage (`WorldRooms`, on `SavedWorld.Rooms`) so that 2G (Crumb) and 2J (Peg) plug straight in without changing the save format again:

- **`ResidentKind : byte`** (numbers are saved with the World — never renumber; add later Residents at the end):
  - `None = 0`, `Crumb = 1`, `Peg = 2`.
- **What `WorldRooms` stores for each occupied room:**
  - `ResidentKind Resident` (unique — one room per Resident).
  - `Spot Anchor` (a Spot inside the room, or its door `Spot` — using the door `Spot` or lowest-left interior Spot, see below).
  - `long MovedInDay` (0-indexed `WorldClock.Day` when the Resident moved in; **must be `>= 0` and `<= clock.Day`** on load).
  - **Display number:** `WorldClock.Day` is 0 on a new World's first Bright, so `"since Bright {number}"` is **`MovedInDay + 1`** (`Day 0` → `Bright 1`, `Day 2` → `Bright 3`).
- **One Resident per room, even with two doors:**
  - Identify a closed room by its **canonical interior Spot** (the lowest `y`, then lowest `x`, interior Spot) and its set of boundary door Spots.
  - If a room has two doors and Crumb lives in it, asking **either** door reports `Crumb` and `MovedInBright`, and `WorldRooms.Assign` refuses to place a second Resident into the same room (`Refusal.Taken`).
  - If a wall is broken in an occupied room: the Resident **stays** assigned to that room (`room.lives_open`: *"{resident} stays. But something is open."* followed by `room.gap` / `room.no_back`), and `RoomReport` still reports the gap so the player can mend it.
  - If an occupied room is split by a wall into two closed rooms: the Resident stays in the half containing their saved `Anchor` Spot, and the other half becomes free.
- **Incremental re-checking (`WorldRooms.ChangedAt(Spot)`):**
  - Each tracked room (occupied rooms and any door currently watched by a player) keeps its axis-aligned bounding box expanded by 1 (for walls/doors) and by 12 (for sick ground).
  - When a Block, back wall or object changes at `spot`, only tracked rooms whose expanded box contains `spot` are marked dirty and re-evaluated — never scanning the whole World.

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

## Questions for the Game Designer (with smallest sensible answers to build on)

1. **Natural back walls in a room:** Do natural cave walls (`Stone`, `FrozenSoil`, `Sandstone`) count for a room, or only built back walls (since Mobs still spawn in front of natural walls)?
   - *Build on meanwhile:* **only built back walls** (`WallType.IsBuilt`, including `BuiltGlass`) count.
2. **Height "at least 3 high":** Must every column of the room be 3 high, or at least one continuous vertical span of 3 interior Spots?
   - *Build on meanwhile:* **tallest continuous vertical span ≥ 3** (so a room with a 2-high doorway alcove or sloped roof still passes, while a 15 × 2 corridor of 30 cells fails with `Height == 2`).
3. **What counts as a table, chair or light in step 2:** Does a `Workbench` count as a table, or a `Bed` as a chair, or a wild `Lampcap` as a light?
   - *Build on meanwhile:* `Table` only for table; `Chair` only for chair; `Lamp`, `LampPost`, `PaperLantern`, `PearlLamp` for light (all via data flags on `ObjectType` so later furniture sets need no code).
4. **Gap vs "over 400":** How wide can a wall gap be before the room counts as "over 400 / open somewhere far off"?
   - *Build on meanwhile:* a **1-Block or 2-Block** pinch flanked by boundary Spots on opposite sides whose blocking closes the room within ≤ 400 cells counts as a gap (`room.gap`); larger openings or enclosed halls > 400 cells report `room.too_large`.
5. **Sick-ground distance metric:** Euclidean (`dx² + dy² <= 144`) or Chebyshev (`max(|dx|, |dy|) <= 12`)?
   - *Build on meanwhile:* **Euclidean** (`<= 12` from any interior Spot, matching `LampsKeepOff = 12` and `StationsNear = 16`).
6. **Two-line reason order when a room fails:** Confirm the 8-row priority order from `screens-two.md` / `words-step-2.md`: (1) gap, (2) missing back wall, (3) > 400, (4) < 30, (5) < 3 high, (6) missing door/light/table/chair (combined when 2 or 3 of light/table/chair are missing via `room.no_two` / `room.no_three`), (7) sick ground, (8) boss's place.
   - *Build on meanwhile:* use that exact order from `words-step-2.md`.

---

## Slices (each playable, tested, counted and mergeable alone)

### Slice 2F-1: Room finder (`RoomCheck`, `RoomReport`, `ObjectType` room flags)
Needs 2C-1 (`WallType.IsBuilt`).
- Add `IsRoomLight`, `IsRoomTable`, `IsRoomChair` flags to `ObjectType`.
- Implement `RoomCheck.FromDoor(World, WorldObjects, Spot door, float playerX, Predicate<Spot> isBossPlace)` returning `RoomReport` (with `Resident = None`, `MovedInBright = 0` at this slice) plus the interior Spot set / canonical Spot / boundary doors.

*Edge tests first:*
- Exact size edges: 29 interior Spots fails (`Size == 29`, `IsRoom == false`); 30 passes (`10 × 3`); 400 passes (`20 × 20`); 401 fails (`TooLarge == true`).
- Exact height edges: `15 × 2` (30 Spots, height 2) fails (`Height == 2`, `IsRoom == false`); `10 × 3` (30 Spots, height 3) passes; room with a 2-high alcove beside a 3-high main space passes.
- Boundary rules: solid Blocks, Platforms, and Doors (both `IsOpen == false` and `IsOpen == true`) close the room; a switched-off Block (`IsOff == true`) does **not** close it; diagonal corner with no shared edge does **not** leak.
- Door side selection: player inside a closed room sees that room; player standing outside sees the closed room behind the door; if both sides are closed, sees the side they stand on; if neither closes, sees the smaller side.
- Gaps vs too large: 1-Block hole in left wall → `WallsClosed == false`, `TooLarge == false`, `NearestGap` equals that exact Spot, and furniture/back-wall counts still reflect the pocket up to the gap; 2-Block doorway without a door → `NearestGap` finds it; two gaps → returns the nearer one; huge 450-cell enclosed hall → `TooLarge == true`, `NearestGap == null`.
- Back walls: all `BuiltStone`/`BuiltTimber`/`BuiltBrick`/`BuiltGlass` (and mixes) pass; one missing Spot or one natural `WallKind.Stone`/`FrozenSoil`/`Sandstone` Spot fails with `NearestMissingBack` at the nearest such Spot; closing that Spot moves `NearestMissingBack` to the next nearest.
- Furniture: missing each of light, table, chair fails individually; all four lights (`Lamp`, `LampPost`, `PaperLantern`, `PearlLamp`) pass; `UnlitLamp` and wild `Lampcap` do not count as a room light; `Workbench` and `Bed` do not count (per Q3).
- Safe edges: sick Block (`Hush`, `Crumble`, `Hurry`) at Euclidean distance 12 fails (`SafeFromSickness == false`, `SickDistance == 12`); at distance 13 passes; interior Spot or door in `isBossPlace` fails (`InBossPlace == true`).

### Slice 2F-2: `WorldRooms` registry, incremental re-check, and World saving (`SaveFile`)
Needs 2F-1.
- Add `ResidentKind` and `WorldRooms` (on `SavedWorld.Rooms`): `Assign`, `Vacate`, `ReportFor(door, playerX)`, `ChangedAt(spot)`, `IsFreeRoom(door)`.
- Handle two-door rooms (canonical interior Spot shares one Resident, refuses a second), broken occupied rooms (Resident stays, `WallsClosed == false` reported), and split rooms (Resident stays in the half holding their anchor Spot).
- Save and load `SavedWorld.Rooms` at the end of the World file under the next `SaveFile` version (version 9 if merged next; raise only at merge time per Q19), storing each occupied room's `ResidentKind`, anchor `Spot`, and `MovedInDay` (validated: `Spot` inside World, known non-`None` `ResidentKind`, unique Residents, `0 <= MovedInDay <= clock.Day`).
- Older World save files (versions 1–8) still open cleanly with 0 occupied rooms.

*Edge tests first:*
- Assign `Crumb` on `clock.Day == 0` → `MovedInBright == 1`; on `clock.Day == 2` → `MovedInBright == 3`.
- Two doors on the same room: asking either door returns `Crumb` and `MovedInBright`; assigning `Peg` to the second door is refused.
- Breaking a wall in Crumb's room keeps Crumb assigned and flags `WallsClosed == false` + `NearestGap` after `ChangedAt(spot)` without scanning unrelated rooms.
- Changing a Block 15 Spots away from a room does **not** trigger a re-check; changing a Block 12 Spots away (sick-ground radius) **does**.
- Round-trip save and load preserves Resident, anchor Spot and `MovedInDay`; corrupted file (`MovedInDay > clock.Day`, duplicate Resident, unknown `ResidentKind`, Spot outside World) throws `InvalidDataException` and changes nothing; every older save file in `SavesTests` still opens.

### Slice 2F-3: Online door card (`WorldHost`, `WorldGuest`, `Messages`)
Needs 2F-2.
- Add Guest → Host `MessageKind.WatchDoor` (door `Spot`, or `null`/stop watching when player closes the card or walks > 4 Blocks away) and Host → Guest `MessageKind.DoorReport` (the full `RoomReport`). Raise `Messages.Version` by 1 at merge time.
- On `WatchDoor`: Host verifies a Door stands at `spot` (refuses with `Refusal.NothingThere` if gone, `Refusal.TooFar` if beyond reach — note: checking a door works up to `Body.Reach`, and closing when > 4 Blocks from both door and room is driven by the Guest sending stop-watch or Host dropping the watch if the door is removed).
- While a Guest is watching a door, any change (`BlockHost`, wall place/break, `ObjectHost`, `WorldRooms`) that dirties that room pushes a fresh `DoorReport` to that Guest automatically so *"the pictures change while you build"*.
- Boss places passed by `WorldHost` include `WorldPlan.Belfry`, active `BossKeeps`, and `EmptyPlot` spots.

*Edge tests first:*
- Host and Guest see the exact same `RoomReport` (all 8 checks, `Size`, `Height`, `NearestGap`, `NearestMissingBack`, `SickDistance`, `Resident`, `MovedInBright`) at 150 ms round-trip and 2% loss.
- Guest opens a door card on an incomplete room, then places the missing chair, closes the gap, and fills the last back wall: each edit pushes an updated `DoorReport` until `IsRoom == true` and `PassedCount == 8`.
- Guest asks for a door inside the Belfry → `InBossPlace == true`; asks for a Spot with no door → refused cleanly without crashing.
- Guest disconnects or door is removed → Host cleans up the watch and sends no stale reports.
- Save, close, reopen and reconnect: Guest asks the door and still sees `Crumb` and the saved `MovedInBright`.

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
