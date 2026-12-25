# Ticket 2C ([#89](https://github.com/edisonmalasan/project-lantern/issues/89)). Rules: back walls and the hammer

Written 2026-12-25 by the Assistant Producer (AI), reviewed by QA. Part of [step 2](step-2.md), row 1 (Building). **Rules only, engine-free, tests first; nothing of it runs in Unity yet.**

**Sources:** [step 2](step-2.md) (row 2C), [back walls and tools](crafting-and-home.md#back-walls-step-2), `docs/sandbox/screens-two.md` "The four back walls (step 2)" (on `docs/screens-step-2`, `c1e2abf9`), and `docs/sandbox/words-step-2.md` section 4 (on `docs/words-step-2`, `0e65132a`: the Writer's wording wins). Checked against `next-playtest` (`50bbb6a1`, after the side lands merge).

**Needs:** `#41`, `#59`, `#61`, and `WallKind` from `#73`/`#81` — all merged in `next-playtest`. Can start now.

---

## What you can do afterwards

Take down natural or built back walls with a hammer, and put up four kinds of built back wall (stone, timber, brick, glass) with X for the back and Z to choose among the four. Holding use on the back fills a box; if you have no loose walls left, one Block of that kind becomes four walls at that moment. Glass lets daylight in above ground. No Mob appears in front of any built back wall. Everybody starts with a hammer, including characters from older saves, and whoever made the Snipper axe has the Snipper hammer.

---

## Exact rules and numbers

### 1. Back walls as data (`WallKind` and `WallType`)

On `next-playtest` (`50bbb6a1`), `WallKind` (`Block.cs`) already holds:

| Number | `WallKind` | Built? | Gives when taken down | From Block (×4) | Daylight through? | Stops Mobs? |
|---:|---|---|---|---|---|---|
| 0 | `None` | no | – | – | yes | no |
| 1 | `Stone` *(natural)* | no | nothing | – | no | no |
| 2 | `FrozenSoil` *(natural)* | no | nothing | – | no | no |
| 3 | `Sandstone` *(natural)* | no | nothing | – | no | no |
| **4** | **`BuiltStone`** | **yes** | `StoneWall` (1) | `Stone` | no | **yes** |
| **5** | **`BuiltTimber`** | **yes** | `TimberWall` (1) | `Timber` | no | **yes** |
| **6** | **`BuiltBrick`** | **yes** | `BrickWall` (1) | `Brick` | no | **yes** |
| **7** | **`BuiltGlass`** | **yes** | `GlassWall` (1) | `Glass` | **yes** | **yes** |

- **Why separate `WallKind` values instead of a bit in `Block.Marks`:** `Block`'s constructor clears `Marks` to `0` whenever `Kind == BlockKind.None` (`Block.cs:123-128`), which is true of every open Spot in a room. Adding `BuiltStone`..`BuiltGlass` at the end of `WallKind` keeps `Marks` clean, keeps all natural World-maker walls (`1..3`) untouched so no World seed changes, and keeps `PackedChunk` at 6 bytes per Spot.
- Raise `Block.NewestWall` to `WallKind.BuiltGlass`.
- Put all per-wall properties into one table `WallType` (parallel to `BlockType.cs`), so `Light`, `MobSpawning`, `BlockHost`, `BlockGuess`, `WorldHost` and `WorldGuest` read data and never hard-code wall kinds.

### 2. New Items, tools and recipes

Add five new entries at the **end** of `ItemKind` (exact numbers taken at merge time; never renumber existing kinds):

| `ItemKind` | Name | `ItemGroup` | Stage | Stack (`Largest`) | Tool / Wall |
|---|---|---|---|---:|---|
| `Hammer` | Hammer | `Other` | 1 | 99 (`Some`) | `Tool.Hammer`, power **1** |
| `StoneWall` | Stone back wall | `Block` | 1 | 999 (`Many`) | `WallKind.BuiltStone` |
| `TimberWall` | Timber back wall | `Block` | 1 | 999 (`Many`) | `WallKind.BuiltTimber` |
| `BrickWall` | Brick back wall | `Block` | 1 | 999 (`Many`) | `WallKind.BuiltBrick` |
| `GlassWall` | Glass back wall | `Block` | 1 | 999 (`Many`) | `WallKind.BuiltGlass` |

- `SnipperAxe = 44`, `SnipperHammer = 45` (`Tool.Hammer`, power **2**), `Tool.Hammer`, and `WearKind.Hammer = 6` (`WearPlace.cs`) **already exist** in the code.
- **By-hand recipes (`Recipe.cs` and `tools/recipes.json`, stage 1, `Hand`):**
  - 1 `Stone` → 4 `StoneWall`
  - 1 `Timber` → 4 `TimberWall`
  - 1 `Brick` → 4 `BrickWall`
  - 1 `Glass` → 4 `GlassWall`
- **Snipper axe and hammer (`Recipe.cs`, `Forge 2`, stage 2):** `6 SnipperIron, 4 BrassBar` now makes **both** `1 SnipperAxe` and `1 SnipperHammer` (`Recipe.Makes` and `Crafting.AddResults` already support multiple outputs).
- **Everybody has a hammer, free (decision 45):**
  - `Bag.PutOnTheFirstTools()` equips `ScrapPick`, `Axe`, and `Hammer`.
  - **Only when a character from a file older than `KnownKinds` 5 is opened** (`SaveFile.GiveHammer`; the Producer agreed on 2026-12-25). At every opening, whoever puts their Snipper hammer into a chest would get a second one the next time. No player has a file with 5 yet, so nobody is left out; a new character has the hammer from the start. If such a character has no `Tool.Hammer` in `Bag.Gear`, `Bag` slots, or `Owed`, equip `Hammer` in `WearKind.Hammer`; if they have `SnipperAxe` anywhere (`Gear`, `Bag`, or `Owed`) and no `SnipperHammer` anywhere, equip `SnipperHammer` in `WearKind.Hammer` (replacing any worn `Hammer` directly, so a full bag still opens). Keep `Saves.KnownKinds` at the shared `5` (updating `SavesTests`) unless a playtest has shipped since.

### 3. Placing a back wall

- **Z chooses among the four built kinds** (`BuiltStone`, `BuiltTimber`, `BuiltBrick`, `BuiltGlass`). The wall asked for need **not** match the Block in the player's hand.
- **Count available (`WallBag.Available(bag, wall)`):** counts non-favourite loose walls plus `4 ×` non-favourite Blocks of `wall.FromBlock` (for the build strip's `"{number} more"` and the Z card).
- **Where a back wall may be placed (`WallPlacing.MayPlace`):** checked in this order:
  1. `WallType.IsKnown(wall)` and `WallType.Of(wall).IsBuilt`, else `Refusal.CannotBePlaced`.
  2. `player.Reaches(spot)`, else `Refusal.TooFar`.
  3. Inside World, **not** on the World's outer edge (`x == 0 || x == Width - 1 || y == 0 || y == Height - 1`), and **not** wall-protected (boss's kept place `IsKept(spot)` or `EmptyPlot`), else `Refusal.Protected` (`refuse.protected`: *"This has to stay."*).
  4. **No Block in front of it:** `world[spot].Kind == BlockKind.None`, else `Refusal.Taken` (`refuse.wall_block`: *"A Block stands in front of it."*).
     - **Important:** Do **not** pass `Objects.IsProtected(spot)` here. Today `WorldObjects.IsProtected` (`WorldObjects.cs:138-143`) returns `true` for every air Spot holding a door, table, chair, lamp or hook. Ordinary objects never block placing a back wall behind them; only `EmptyPlot` does (use a dedicated `Objects.IsWallProtected(spot)`).
  5. **No back wall already there:** `world[spot].Wall == WallKind.None`, else **`Refusal.WallThere`** (new value at the end of `Refusal`, `refuse.wall_there`: *"Take the old wall down first."*).
  6. **Hold:** beside a Block or another back wall — at least one of the 4 orthogonal neighbours `(x ± 1, y)`, `(x, y ± 1)` inside the World has `Kind != BlockKind.None || Wall != WallKind.None`, else `Refusal.NothingToHoldOn` (`refuse.wall_beside`: *"It needs a Block or a back wall beside it."*).
  7. **Nobody in the way is not checked:** players and Mobs standing at `spot` never block placing a back wall behind them.
- **Loose ground under a wall-backed Hook:** When a back wall is placed at `spot` behind an object with `Hold.Anything`, notify `LooseFalls` for the Spot below the Block underneath it (`Emptied(new Spot(spot.X, spot.Y - 2), clock)`), so undercut `Sand` or `Rubble` that only the Hook held up falls (`WorldObjects.Keeps` stops keeping it once `HasWall(on.Spot)` turns true).
- **Taking from the bag (`WallBag.Take`, on the Host, atomic with changing the World):**
  - Both `WallBag.Available` and `WallBag.Take` skip favourite stacks for loose walls and Blocks alike, consuming non-favourite loose wall stacks (lowest slot first) before non-favourite Block stacks (lowest slot first).
  - If a non-favourite Block is consumed: turn **1** Block into **4** walls — use 1 right away and put **3** loose `wall.Item` into the bag. Check fit on a copy first: if the 3 loose walls do not fit (bag full, no partial stack of `wall.Item`, and the Block stack had `Count > 1` so consuming 1 did not free a slot), refuse with **`Refusal.NoRoom`** (`refuse.wall_bag`: *"Your bag has no room for back walls."*) and change neither bag nor World. If the Block stack had `Count == 1`, freeing that slot makes room for the 3 walls and succeeds.
  - If neither a non-favourite loose wall nor a non-favourite Block is held, refuse with **`Refusal.NotInTheBag`** (`refuse.wall_none`: *"You have nothing to make this wall from."*).
- **Box-fill (`WallPlacing.Box` in the code):** pure helper for dragging a box on the back from `cornerA` to `cornerB`:
  - Clamps to the axis-aligned rectangle `[minX..maxX] × [minY..maxY]` inside the World, keeping only Spots within `player.Reaches(spot)` that are currently empty (`Kind == BlockKind.None && Wall == WallKind.None`) and not wall-protected.
  - Orders them outward from Spots that already have a hold (BFS over the box's candidate Spots, tie-break lower `y`, then lower `x`), so a box touching a wall or Block along one edge fills cleanly in legal order and stops cleanly if materials run out partway. Spots in a floating disconnected box with no hold anywhere are skipped.

### 4. Taking down a back wall with the hammer

- **Where a back wall may be taken down (`WallDigging.MayBreak`):** checked in this order:
  1. `player.Reaches(spot)`, else `Refusal.TooFar`.
  2. Inside World, not on the outer edge, not `IsKept(spot)`, not `EmptyPlot`, and **not the sole hold of a World-maker object or chest** (e.g. a World-maker `Hook` at `spot` with `Hold.Anything` and no solid Block in `Around(spot)`), else `Refusal.Protected`.
  3. **No Block in front of it:** `world[spot].Kind == BlockKind.None`, else `Refusal.Taken` (`refuse.wall_block`).
  4. **A back wall is there:** `world[spot].Wall != WallKind.None`, else `Refusal.NothingThere`.
  5. **Hammer power:** `hammer >= 1`, else `Refusal.PickTooWeak` (everybody has power ≥ 1 once migrated).
  6. **Stale view (on Host):** If `world[spot].Wall != request.SeenWall`, return `Refusal.Changed`, matching `BlockHost.Judge` for digging.
- **Speed (`WallDigging.SecondsFor(hammer)`):**
  - Power 1 (`Hammer`): **3 swings a second** (`1 / 3` s per swing).
  - Power 2 (`SnipperHammer`): **twice as fast — 6 swings a second** (`1 / 6` s per swing).
  - One swing takes a **column 2 high** (`MostWallsInASwing = 2`). Charge `SecondsFor(hammer) / 2` against `guest.Digging` (the shared single-hand action bucket, capped at `SavedUp`), so switching between pick and hammer cannot double break speed.
- **Drops:**
  - If `WallType.Of(before.Wall).IsBuilt`: add **1** of `WallType.Of(before.Wall).Item` to `LooseItems` at `spot`.
  - If natural (`Stone`, `FrozenSoil`, `Sandstone`): drop **nothing**.
- **Objects hanging on the wall drop:**
  - `WorldObjects.LetGo(spot, loose)` (`WorldObjects.cs:269-271`) currently checks only `Beside(spot)` (`Around(spot)`), **not `this[spot]`**.
  - Add `WorldObjects.LetGoWall(spot, loose)` (or include `this[spot]` when a wall is removed): if a player-placed object stands at `spot` (`!it.IsOfTheWorld && it.Chest == null`) and `!IsHeld(it.Type, it.Spot, it.Height)` after the wall is set to `WallKind.None` (today: a `Hook` with `Hold.Anything` and no solid neighbour), remove it and add it to `LooseItems` at `spot`, and send `TellObjects(Chunk.Of(it.Spot))` to Guests.

- **After a boss's fight in open land** (`BossGround`, found while building): the walls go back too, at once and also in a hole that waits. A natural wall, or none, is again as it was. A wall that somebody built in the fight falls as its Item. A built wall from before stays if it is still there; if it was taken down or changed it does not come back, for it is an Item by now. The save file keeps this over a crash.

### 5. Daylight through Glass back wall (`Light.cs`)

- In `Light.Read` (`Light.cs:256`), replace `block.Wall == WallKind.None` with `WallType.Of(block.Wall).LetsDaylightThrough`.
- Above ground (`spot.Y >= skyFrom`): an open Spot with `WallKind.BuiltGlass` generates daylight at full `sky` strength, identical to `WallKind.None`.
- Underground (`spot.Y < skyFrom`): neither `WallKind.None` nor `WallKind.BuiltGlass` generates daylight (taking down a wall or placing glass underground opens a view, never sky).
- `BuiltStone`, `BuiltTimber` and `BuiltBrick` stop daylight just as natural walls do.

### 6. No Mob in front of a built back wall (`MobSpawning.cs`)

- In `MobSpawning.MayComeAt(World world, Body mob, ...)`: check every Spot `(x, y)` inside `world` with `x` from `Floor(mob.X - mob.Width / 2 + Body.Touch)` to `Ceiling(mob.X + mob.Width / 2 - Body.Touch) - 1` and `y` from `Floor(mob.Y - mob.Height / 2 + Body.Touch)` to `Ceiling(mob.Y + mob.Height / 2 - Body.Touch) - 1`. If any such Spot has `WallType.Of(world[spot].Wall).IsBuilt`, return `false`.
- Holds for every built kind (`BuiltStone`, `BuiltTimber`, `BuiltBrick`, `BuiltGlass`), even without a lamp and before a room is closed or furnished.
- Natural walls (`Stone`, `FrozenSoil`, `Sandstone`) do **not** block Mobs.
- Applies to `MayAppear` for walking, hopping, flying, digging, floating Mobs and `PipeMouth` (all funnel through `MayComeAt`).

---

## Game Designer decisions (2026-12-25)

1. **Favourites when placing back walls:** Do `WallBag.Available` and `WallBag.Take` skip favourite stacks for loose walls and Blocks alike?
   - **Decided.** yes — skip favourite stacks for both loose walls and Blocks (matching `Crafting.cs`).
2. **Order of bag slots when consuming loose walls vs Blocks:** Which stack is consumed first if a player holds two non-favourite stacks?
   - **Decided.** lowest slot number first (the same order `Crafting.UseFromBag` uses), non-favourite loose walls before non-favourite Blocks.
3. **Does digging-speed bonus (`faster`, e.g. Miner's potion) speed up the hammer, and can a hammer break a back wall behind a Platform?**
   - **Decided.** no digging-speed bonus on the hammer in step 2 (only power 1 = 3/s, power 2 = 6/s); a Platform is a Block (`Kind == BlockKind.Timber`), so it counts as "a Block stands in front of it" and blocks wall placing/breaking until removed.
4. **Upgrading to `SnipperHammer` when the bag is full:** When crafting the Snipper axe+hammer recipe with a full bag, `Bag.Add` today tries to move the replaced tool (`Hammer`) into the bag and fails if full. Should the free base `Hammer` simply be discarded when replaced by `SnipperHammer`?
   - **Decided.** apply the usual bag rules after spending the ingredients. Keep both displaced tools. If either fails to fit, refuse the whole craft and leave the bag and gear unchanged. Test with two displaced tools and space for only one. Only the older-save upgrade may replace the free hammer in place.

---

## Slices (each playable, tested, counted and mergeable alone)

### Slice 2C-1: `WallKind`, `WallType`, new Items, recipes, hammer migration, `Light` and `MobSpawning`
Needs nothing else (`next-playtest` already has `WallKind` 1..3).
- Add `BuiltStone = 4`, `BuiltTimber = 5`, `BuiltBrick = 6`, `BuiltGlass = 7` and `WallType`.
- Add `Hammer`, `StoneWall`, `TimberWall`, `BrickWall`, `GlassWall` to `ItemKind` and `Item`; keep `Saves.KnownKinds` at shared `5` (updating `SavesTests`) unless a playtest has shipped since.
- Add the four by-hand wall recipes and update `SnipperAxe` recipe to yield both `SnipperAxe` and `SnipperHammer` (in `Recipe.cs` and `tools/recipes.json`).
- Equip `Hammer` in `Bag.PutOnTheFirstTools()`; when a character from a file older than `KnownKinds` 5 is opened, grant `Hammer` if no `Tool.Hammer` exists in `Bag.Gear`, `Bag` slots, or `Owed`, and grant `SnipperHammer` (replacing any worn `Hammer` directly) if `SnipperAxe` exists anywhere (`Gear`, `Bag`, or `Owed`) and no `SnipperHammer` exists anywhere.
- Update `Light.cs` (`BuiltGlass` daylight above `skyFrom`, dark below `skyFrom`) and `MobSpawning.cs` (no Mob overlapping a built wall, using `Body.Touch`).

*Edge tests first:*
- Every `WallKind` (0..7) has a row in `WallType`, round-trips through `PackedChunk` and `SaveFile`, and `WallKind` 8 is rejected as unknown.
- **Older-save migration with a full bag (dedicated test):** an older character save with every bag slot full and no `WearKind.Hammer` opens cleanly and receives `Hammer` in `WearKind.Hammer` without losing any bag item; an older save with every bag slot full and `SnipperAxe` worn (or in `Bag`, or in `Owed`) opens cleanly and receives `SnipperHammer` in `WearKind.Hammer`, replacing any worn `Hammer` directly; a character who already holds a hammer in `Gear`, `Bag`, or `Owed` gets no duplicate.
- `Crafting`: 1 `Stone`/`Timber`/`Brick`/`Glass` makes 4 walls by hand; `Forge 2` Snipper recipe gives both `SnipperAxe` and `SnipperHammer`.
- `Light`: `BuiltGlass` at `y == skyFrom` gives full daylight, at `y == skyFrom - 1` gives 0; `BuiltStone`/`BuiltTimber`/`BuiltBrick` at `y == skyFrom` give 0.
- `MobSpawning`: Mob overlapping 1 cell of `BuiltStone`/`BuiltTimber`/`BuiltBrick`/`BuiltGlass` is refused even with no lamp; overlapping `WallKind.Stone`/`FrozenSoil`/`Sandstone` is allowed; a 2-high Mob with only its top cell in front of a built wall is refused; a 1.0-wide Mob centered at `x = 10.5` beside built walls in columns `9` and `11` (only touching the boundary within `Body.Touch`) is **not** blocked.

### Slice 2C-2: `WallPlacing`, `WallDigging`, `WallBox`, `BlockHost` and `BlockGuess` for walls
Needs 2C-1.
- Add `Refusal.WallThere`; extend `BlockRequest` / `BlockAnswer` (or add `WallRequest` / `WallAnswer` alongside them — keep `BlockGuess` waiting-queue ordering consistent per Spot so front and back requests at the same Spot never overwrite each other; carry `SeenWall` on break requests so stale walls return `Refusal.Changed`).
- Implement `WallPlacing.MayPlace`, `WallDigging.MayBreak`, `WallDigging.SecondsFor`, `WallBag` (skipping favourite stacks for both loose walls and Blocks; loose first, then 1 Block → 4 walls with fit check), `WallBox.Order`.
- Extend `BlockHost` (wall place + wall break + `WorldObjects.LetGoWall` + `Objects.IsWallProtected` + notifying `LooseFalls` when a wall is placed behind a `Hold.Anything` object over undercut loose ground) and `BlockGuess` (local prediction & Host correction for wall place and break).

*Edge tests first:*
- Place wall: succeeds behind air + beside Block; succeeds behind air + beside natural or built wall; succeeds behind a placed Door, Table, Chair, Lamp or Hook; succeeds while a player or Mob stands in the Spot.
- Place wall behind a `Hook` on undercut `Sand`/`Rubble`: triggers `LooseFalls` for `(spot.X, spot.Y - 2)` so the undercut `Sand`/`Rubble` falls instead of staying afloat.
- Place wall refusals: out of reach (`TooFar`), outer World edge (`Protected`), `EmptyPlot` (`Protected`), Block or Platform in front (`Taken`), existing natural or built wall (`WallThere`), no neighbour Block or wall (`NothingToHoldOn`), unknown or natural `WallKind` (`CannotBePlaced`).
- Bag conversion: both `Available` and `Take` skip favourite stacks for loose walls and Blocks alike; consumes lowest-slot loose wall before lowest-slot Block; converts 1 Block → 3 loose walls left in bag; succeeds when bag is full and the Block stack has count 1; refuses with `NoRoom` (changing nothing) when bag is full and Block stack has count 2 and no partial wall stack; refuses with `NotInTheBag` when neither is held.
- Break wall: succeeds on natural wall (0 drops) and on each built wall (1 wall Item dropped in `LooseItems`); refuses behind a Block (`Taken`), on empty wall (`NothingThere`), when `world[spot].Wall != request.SeenWall` (`Changed`), and on edge / boss-kept / sole hold of World-maker `Hook` (`Protected`).
- Wall-hung object drop: player-placed `Hook` held ONLY by a back wall drops when the wall breaks; `Hook` also touching a solid Block beside it stays.
- `WallBox.Order`: 3 × 3 box anchored at one corner orders outward from that corner; skips Spots with Blocks or existing walls; floating box with no neighbour returns empty; out-of-reach Spots excluded.
- `BlockGuess`: predicts wall place/break immediately; Host refusal restores exact prior wall; out-of-order `Hear(spot, truth)` does not overwrite a Spot with an in-flight wall request.

### Slice 2C-3: Online messages (`WorldHost`, `WorldGuest`, `Messages`)
Needs 2C-2.
- Add `MessageKind.PlaceWall` and `MessageKind.BreakWall` (from Guest to Host; raise `Messages.Version` by 1 at merge time).
- `WorldGuest.PlaceWall(Spot, WallKind, Body)` and `WorldGuest.BreakWall(Spot, Body)`:
  - If `Ground != null && Ground.IsUnknown(spot)`, return `Refusal.Protected` without predicting or sending a message.
  - Account for in-flight wall requests (via `Moving` or pending wall counts) so rapid clicks with 1 wall or 1 Block left never predict more walls than the bag holds.
  - Predict via `BlockGuess`, send request, update bag/World on Host's `BlockAnswer` / `Bag` / `Changed` / `Objects`.
- `WorldHost`:
  - A fallen player or Ghost cannot place or break back walls (refused as `Dig`/`Place` are).
  - Check `IsKept(spot)` / `EmptyPlot`, charge `SecondsFor(hammer) / 2` against `guest.Digging` (the shared single-hand action bucket, capped at `SavedUp`), perform bag consumption and `world[spot]` change in one step before any send (so saving at any tick never loses or duplicates a Block or wall), notify `LooseFalls` when placing behind a `Hold.Anything` object, send `TellBag`, `Tell(guest, answer)` + `TellChanged`, and `TellObjects(chunk)` when a wall-hung object drops.
- Joining late: `PackedChunk` already sends `WallKind` in every Chunk, so a late joiner sees every built wall automatically.

*Edge tests first:*
- Host and Guest agree on built walls, broken walls, dropped loose wall Items, and dropped wall-hung Hooks at 150 ms round-trip and 2% loss (and random concurrent front+back edits by two players).
- Unarrived Chunk on Guest (`Ground.IsUnknown(spot)`): both `PlaceWall` and `BreakWall` return `Refusal.Protected` without predicting or sending.
- Rapid clicks on `WorldGuest.PlaceWall` with 1 loose wall (or 1 Block = 4 walls) left never predict more walls than the bag holds.
- Fallen player or Ghost cannot place or break back walls.
- Two players place a wall at the same Spot: first wins and pays; second gets `Refusal.WallThere` and loses nothing from their bag.
- Two players break the same built wall: first drops 1 wall Item; second gets `Refusal.NothingThere` (or `Refusal.Changed` if replaced) and drops nothing (no duplication).
- Rate limit: breaking faster than `SecondsFor(hammer) / 2` (past `SavedUp`) returns `Refusal.TooFast` and leaves the wall intact; Snipper hammer breaks twice as fast as base hammer; alternating pick and hammer shares `guest.Digging` and cannot double break speed.
- Late joiner receives the exact built and broken walls; save, close and reload at any tick preserves every built wall and remaining bag counts with nothing lost or duplicated.

---

## Files touched

- `game/Assets/Lantern/Rules/Block.cs` (`WallKind`, `NewestWall`)
- New: `game/Assets/Lantern/Rules/WallType.cs` (and `WallPlacing.cs` / `WallDigging.cs` / `WallBox.cs`, or alongside `Placing.cs` / `Digging.cs`)
- `game/Assets/Lantern/Rules/Item.cs`, `Recipe.cs`, `Bag.cs`, `SaveFile.cs`, `Refusal.cs`
- `game/Assets/Lantern/Rules/Light.cs`, `MobSpawning.cs`
- `game/Assets/Lantern/Rules/WorldObjects.cs` (`IsWallProtected`, `LetGoWall`)
- `game/Assets/Lantern/Rules/BlockRequest.cs`, `BlockAnswer.cs`, `BlockHost.cs`, `BlockGuess.cs`
- `game/Assets/Lantern/Rules/Messages.cs`, `WorldHost.cs`, `WorldGuest.cs`
- `tools/recipes.json`
- Tests in `game/Assets/Lantern/Tests/Rules/` and planted-mistake list(s) in `tools/rules/breaks/`

## What is not in it

- Shaping Blocks into slopes and halves (ticket 2D).
- Paint and coatings on back walls (ticket 2K).
- Unity rendering (pale front Blocks, slanting lines on missing walls, Z card, build strip, hammer swing animation) and sound.
- Replacing natural walls in `CrookedHouse` after beating Nobody Home (ticket 2L).
