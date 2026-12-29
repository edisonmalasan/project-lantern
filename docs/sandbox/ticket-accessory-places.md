# Ticket 3H.1: The three Accessory places

Written 2026-12-28 by the Game Designer (AI), for the Producer. Part of [step 3](step-3.md), row `3H`, slice `1`. **Rules only: engine-free, tests first, nothing compiled or run in Unity yet.**

**It stands alone.** A programmer can build and merge every slice below on `origin/next-playtest` (`6ba2daea`) with no waiting on other step-3 tickets. Slices `3H.2`–`3H.5` (effects of the remaining finds, the moving-kind limit, Lead Soles, Strength readout) and `3J` (opening place 4 after The Last Bite) build on top of this without changing its format.

**Sources:** [step 3](step-3.md) (row `3H`, `3J`, `Q10`); [Every place a player has](gear-and-growing.md#every-place-a-player-has) and [Slots: three to seven](gear-and-growing.md#slots-three-to-seven); [step 3 numbers](step-3-numbers.md#which-tests-need-numbers); [Gear and Accessories screens](screens-three.md#2-gear-and-accessories); [step 3 words](words-step-3.md#2-gear) and [later words](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a); [numbers](../agents/numbers.md). Code read on `origin/next-playtest` (`6ba2daea`): `WearPlace.cs`, `Bag.cs`, `PackedBag.cs`, `Item.cs`, `SaveFile.cs`, `Saved.cs`, `WorldHost.Worn.cs`, `WorldGuest.Worn.cs`, `WorldHost.Cushions.cs`, `WorldGuest.Cushions.cs`, `ParasolHat.cs`.

**(GD)** marks small rules settled here because no earlier page decided them; none contradict [design.md](../design.md) or [decisions.md](../decisions.md).

## What you can do afterwards

Wear up to three Accessories at once (starting with `Felt Soles` and every wearable find from steps 1 and 2), swap one with a full bag, take one off when there is room, and hide an Accessory's picture from yourself and your friends without losing its effect. Step-2 characters keep working finds like `Soft Landing` and `Parasol Hat` active on their first opening, and places 4 to 7 are ready in the rules for later bosses without rebuilding anything.

## Numbers needed (proposed — Producer assigns before coding)

Checked against [numbers.md](../agents/numbers.md) (`6ba2daea`). **Do not claim in code until the Producer confirms them:**

| Kind | File | Needed | Suggested next free | Purpose |
|---|---|---|---|---|
| `WearKind` | `WearPlace.cs` | 1 | `7` (`Accessory`) | Saved & sent wear-place kind for Accessory places `0..6` |
| Request (`MessageKind`) | `Messages.cs` | 1 | `204` (`HideWear`) | Toggle visibility of one open Accessory place (`WearPlace` + `bool`) |
| `Refusal` | `Refusal.cs` | 0 | — | Reuses `NoRoom`, `Changed` and `NotInTheBag` (the third-of-one-kind refusal arrives in `3H.3`) |
| Host message (`MessageKind`) | `Messages.cs` | 0 | — | Reuses `Worn` (`114`) unchanged (sends `null` while hidden) and `Character` (`PackedBag` v4) |
| `PackedBag.Version` | `PackedBag.cs` | +1 | `4` | Adds `accessoryPlaces` (1 byte) and `hiddenMask` (1 byte); triggers one-time migration from versions `1..3` |
| `SaveFile.Version` | `SaveFile.cs` | +1 at merge | `18` (after `#98` 16, `#99` 17) | Ensures older games report *"newer than your game"* instead of *"damaged"* when opening a `PackedBag` v4 character |
| `Messages.Version` | `Messages.cs` | +1 at merge | `66` | Wire format bump for `HideWear` and `PackedBag` v4 |
| `Saves.KnownKinds` | `Saves.cs` | 0 | Stays `5` | No new `ItemKind` added in `3H.1` |

---

## Exact rules

### 1. Places 1 to 3, and the rule for places 4 to 7

- Add `WearKind.Accessory = 7` to `WearPlace.cs`. Place numbers are 0-based in code (`0` to `6`) and shown as `1` to `7` on screen.
- **`Bag` owns how many Accessory places this character has opened:**
  - `public const int DefaultAccessoryPlaces = 3, MostAccessoryPlaces = 7;`
  - `public int AccessoryPlaces { get; private set; } = DefaultAccessoryPlaces;`
  - `public bool IsOpen(WearPlace where)` returns `where.Number == 0` for `Cage..Hammer`, and `where.Number >= 0 && where.Number < AccessoryPlaces` for `WearKind.Accessory` (`false` for `None` or unknown kinds).
  - `internal void OpenAccessoryPlaces(int upTo)` raises `AccessoryPlaces` monotonically up to `Math.Min(upTo, MostAccessoryPlaces)` and bumps `Bag.Version` when it grows. It never shrinks.
- **Why nothing has to be rebuilt for places 4 to 7:** `WearPlace.Fits(Thing)` checks static kind & range (`Number == 0` for `Cage..Hammer`, `0 <= Number < MostAccessoryPlaces` for `Accessory`), while `Bag.IsOpen(where)` enforces this character's unlocked count. So:
  - `3J` (The Last Bite) calls `OpenAccessoryPlaces(4)`, step 6 calls `(5)`, step 7 calls `(6)`, step 8 calls `(7)` — with zero changes to `WearKind`, `PackedBag`, `Wear`, `TakeOff`, `HideWear`, or `Worn`.
  - A closed place (`Number >= AccessoryPlaces`) refuses `Wear`, `TakeOff` and `HideWear`.
  - Because `WearPlace.Fits` allows `0..6`, `WorldGuest.HearOfWorn` accepts a visiting friend wearing Accessories in places 4–7 even when the local player only has 3 places open **(GD)**.
- **What counts as an Accessory in `Item.cs` (`Item.Worn == WearKind.Accessory`):** all 16 existing step-1 and step-2 wearable finds (the *Latchkey*, 155, is the 17th since [going home](ticket-going-home.md), slice 8): `FeltSoles` (55), `SecondKnot` (56), `SpareFuse` (57), `BouncingBoots` (65), `HardHead` (70), `TurnipGrin` (73), `DirtyFingernails` (75), `SoftLanding` (77), `RoundEyes` (101), `OneMoreCoat` (111), `HoldYourBreath` (115), `ThumbSkates` (117), `BucketAndSpade` (120), `ShoppingList` (122), `ParasolHat` (131), `WoodenHead` (135).
  - `Reel` (88) stays `WearKind.None` (works without a place in steps 2–3; gets its own `Reel` place in step 5a). Paint tools (`Brush`, `PaintRoller`, `Scraper`) stay `WearKind.None`.

### 2. First opening: migrating finds that worked from the bag

In step 2, `SoftLanding` (`WorldHost.Cushions.cs`) and `ParasolHat` (`ParasolHat.cs`) worked from the bag (`bag.CountOf(...) > 0`). In step 3, Accessories work **only when worn** (`Bag.IsWearing(ItemKind)`), retiring `card.from_bag` ([screens-three.md](screens-three.md#picking-a-place)).

**Migration rule on first opening (GD):** so no existing character loses an effect they already had when updated to step 3:

1. Runs **only** when `PackedBag.Read` opens an older bag (`version < 4`, before Accessory places existed). Never runs on `version >= 4`, so taking an Accessory off and saving keeps it in the bag on reopen.
2. Fills up to `DefaultAccessoryPlaces` (`3`) free places (`Accessory 0, 1, 2`) from bag places `1..47` in two passes, skipping any `ItemKind` already placed in an Accessory place:
   - **Pass 1 (finds with active step-2 rules first):** `ItemKind.SoftLanding`, `ItemKind.ParasolHat`, `ItemKind.ThumbSkates` in bag-place order `1..47`.
   - **Pass 2 (any remaining free Accessory place):** any other item with `Item.Of(kind).Worn == WearKind.Accessory` in bag-place order `1..47`.
3. For each migrated item, decrement that bag stack by 1 (if its count was 1, empty the bag place and clear its favourite mark; if count > 1, leave the remaining copies in the bag) and put 1 copy into the next free Accessory place.
4. **Effect checks switched to worn:**
   - Add `public bool IsWearing(ItemKind kind)` on `Bag`: true if any worn `Thing` in `Gear` has `thing.Kind == kind` or recursively contains `kind` in `thing.Parts` **(GD, ready for joined Accessories in step 5a)**.
   - Switch `WorldHost.Cushions.cs` (`SoftLanding`), `WorldGuest.Cushions.cs` (`LandsOnACushion` local guard), and `ParasolHat.cs` (`ParasolHat`) from `bag.CountOf(...) > 0` to `bag.IsWearing(...)`.
   - Update `SavedCharacter.Has(ItemKind)` (`Saved.cs`) to check `Bag.CountOf(kind) > 0 || Bag.IsWearing(kind) || Owed...` so `BossGifts.Offer` and `Settle` never treat a worn boss Accessory as missing **(GD)**.
   - Keep `Bag.CountOf(ItemKind)` counting bag places `1..47` only so crafting, selling, sorting and Ask Crumb's `for.bag` never spend or count worn Accessories.

### 3. Wearing, swapping, taking off, and two of the same kind

- **Putting on from the bag (`Wear(place, seen, wanted)`):**
  - If `wanted` is omitted (`null`) for an Accessory: pick the **first empty open** Accessory place (`0..AccessoryPlaces-1`). If all open Accessory places are full, **refuse** (`Refusal.NoRoom`) and change nothing — the Host never guesses which worn Accessory to displace; the UI opens `gear.swap_one` and sends an explicit `WearPlace` once the player picks **(GD)**.
  - If `wanted` is explicit (`WearPlace(WearKind.Accessory, n)`): `Bag.IsOpen(wanted)` must be true (else `Refusal.Changed`).
  - **Two of the same kind (both meanings, settled per [step 3](step-3.md) row `3H` and [screens-three.md](screens-three.md#game-designer-decisions-and-writer-check)):**
    - **Two of the same Accessory *name* (`ItemKind`, e.g., two `Felt Soles`):** **legal** in two different open places (`Accessory 0` and `Accessory 1`), subject to the category limit in `3H.3` (*"Matching names alone are legal"*). Wearing two copies never doubles an effect: `Bag.IsWearing(ItemKind)` returns a `bool`, and numeric bonuses from two copies count once, the larger ([gear-and-growing.md](gear-and-growing.md#joining-in-several-steps)). Trying to wear the **exact same `Thing`** into the **same** place `wanted` that already holds it still refuses with `Refusal.Changed` (as `Bag.MayWear` already does); swapping a different stage or Tuning of the same `ItemKind` into that place is allowed.
    - **Two of the same Accessory *kind* (category: `moving`, `thread`, `light`, `safety`, `finding`, `trade`):** up to **two** of one kind are allowed ([gear-and-growing.md](gear-and-growing.md#slots-three-to-seven)). Rejecting a **third** of one kind (`gear.swap_kind`) and conflicting button presses (`gear.press_taken`) stay in **`3H.3`** as planned; `Bag.MayWear(place, seen, where)` is the single gate `3H.3` extends without changing `WearPlace`, `PackedBag`, `Wear`, `TakeOff` or `HideWear`.
    - *(During the one-time step-2 → step-3 first-open migration in §2, duplicate `ItemKind`s in the bag are still skipped so migration never wastes a free place on a second copy of the same find.)*
  - **Swapping with a full bag:**
    - If `stacks[place].Count == 1`: the incoming Accessory moves to `wanted` and the outgoing worn Accessory lands **directly in the freed bag place `place`** (favourite cleared). **Succeeds even when all 47 bag places are full.**
    - If `stacks[place].Count > 1`: `place` is not freed, so the outgoing Accessory must fit elsewhere in the bag via `Lay`; if the bag is full, refuse with **`Refusal.NoRoom`** and change nothing.
  - A favourite item in the bag **may** be worn (a favourite only blocks sort, store, sell and throw away: [gear-and-growing.md](gear-and-growing.md#every-place-a-player-has)).
- **Taking off (`TakeOff(where, seen)`):**
  - Must match `Bag.IsOpen(where)` and `Worn(where) == seen` (else `Refusal.Changed`).
  - Uses `Lay(new Stack(seen, 1))` into bag places `1..47`. **If the bag is full** (no empty place and no stack of the exact same `Thing` with room), refuse with **`Refusal.NoRoom`** (`refuse.bag_full`) and leave the Accessory worn.

### 4. Falling, leaving, and throwing away

- **Falling and Ghosts:** worn Accessories stay worn when you fall, float as a Ghost, or wake at your last lamp (gear is never dropped on fall, [design.md](../design.md#playing-together)).
- **Changing gear while fallen or in a boss fight:** `Wear`, `TakeOff` and `HideWear` are all allowed at any time, including as a Ghost and during a boss fight ([gear-and-growing.md](gear-and-growing.md#every-place-a-player-has) rule 7; `Wear` and `TakeOff` are already in `WorldHost.MayBeAskedFallen`, add `HideWear` alongside them).
- **Leaving, rejoining, another World:** worn Accessories, their hidden flags, and `AccessoryPlaces` belong to `SavedCharacter` (`Bag`), so they survive leaving, rejoining, closing and taking the character into any other World.
- **Throwing away, crafting, selling, sorting:** worn Accessories live in `Bag.Gear`, outside `stacks[1..47]`. `Bag.Take`, `LooseItems.Throw`, `Bag.Sort`, `Crafting`, and `WorldHost.Shop` never touch them — a player must take an Accessory off into the bag first.

### 5. What friends see, and hiding an Accessory's picture

- **Per-place hidden flag (GD):** `Bag` stores a 1-byte bitmask `hiddenAccessories` (bit `i` = `Accessory i` is hidden; `0` = all shown by default).
  - `public bool IsHidden(WearPlace where)` — true iff `where.Kind == WearKind.Accessory && IsOpen(where) && (hiddenAccessories & (1 << where.Number)) != 0`.
  - `public bool SetHidden(WearPlace where, bool hidden)` — allowed only for an open `WearKind.Accessory` place (never Armour, tools, or closed places); returns `false` if invalid or unchanged, else updates the bit and bumps `Bag.Version`.
  - **Tied to the place, not the item (GD):** matches [gear-and-growing.md](gear-and-growing.md#every-place-a-player-has) rule 1 (*"A place is a kind, a number and four yes or no: open, in a set, can be hidden, may have a colour"*). Swapping or taking off an Accessory in a hidden place keeps that place's hidden flag.
- **Hiding never changes gameplay:** `Bag.IsWearing(kind)` ignores `IsHidden`. A hidden `Soft Landing` still leaves cushions and a hidden `Parasol Hat` still slows falls. Hiding never hides a mask, eyes, flame, Armour, tools, or move effects ([screens-three.md](screens-three.md#from-the-bag)).
- **What everybody sees (`WorldHost.Worn.cs`):**
  - `Visible(Bag, WearPlace)` returns `bag.IsHidden(where) ? null : bag.Worn(where)`.
  - `TellWorn` computes `now = Visible(bag, where)` and skips when `(guest.WornTold.TryGetValue(where, out Thing told) ? told : null) == now`, so `WornTold` holds only visible items and joining with an already-hidden Accessory sends **nothing** for that place. `TellWornTo` keeps reading `WornTold` and sends `AboutWorn(player, where, piece.Value)` using existing `MessageKind.Worn` (`114`) with **no wire change**.
  - When a player hides a filled Accessory place, the Host sends `AboutWorn(player, where, null)` to everybody (removing the drawing on both the owner's figure and every friend's screen); when they unhide it, the Host sends `AboutWorn(player, where, thing)` to everybody.
  - Friends' PCs never receive hidden Accessories over the wire. The owner's Gear UI (Worn, Looks and Strength tabs) reads `character.Bag.Worn(where)` and `character.Bag.IsHidden(where)` directly from `SavedCharacter.Bag`.

---

## Who decides and what is sent

**The Host decides every change**, for its own player and every Guest alike.

| Message | Direction | What is in it |
|---|---|---|
| `Wear` (`39`, existing) | Guest → Host | `byte bagPlace`, `Thing seen`, `WearPlace where`. Host checks `IsOpen`, `Fits`, `Worn(where) != seen`, and bag room; answers `None`, `NoRoom`, or `Changed` |
| `TakeOff` (`40`, existing) | Guest → Host | `WearPlace where`, `Thing seen`. Host checks `IsOpen`, matches `seen`, and bag room; answers `None`, `NoRoom`, or `Changed` |
| **`HideWear` (needed, proposed `204`)** | Guest → Host | `WearPlace where`, `bool hidden` (`ReadYesOrNo`). Allowed while fallen/Ghost (`MayBeAskedFallen`). Host checks `where.Kind == WearKind.Accessory && IsOpen(where)` and changes the bit; answers `None` or `Changed` |
| `Worn` (`114`, existing) | Host → all | `int player`, `WearPlace where`, `Thing? visible` (`null` if empty or hidden). Sent on join (`TellWornTo`) and whenever a player's visible worn map changes (`TellWorn`) |
| `Character` (existing) | Host → owner | Full `SavedCharacter` containing `PackedBag` v4 (bag stacks, all worn gear including hidden ones, `AccessoryPlaces`, and `hiddenMask`) |

- **Reject forged packets cleanly:** `HideWear` with non-Accessory `WearKind`, closed `Number`, or invalid bool byte fails safely; `Wear` with `Number >= AccessoryPlaces` fails with `Refusal.Changed`; `Worn` with `Number >= MostAccessoryPlaces` or non-fitting `Thing` throws `InvalidDataException` in `HearOfWorn`.
- **Guest local helper (`WorldGuest.Worn.cs`):** add `HideWear(WearPlace where, bool hidden, Body player)` (recording `new Moving { Worn = where }` so `IsMoving(where)` guards the toggle until the Host answers) and update `Wear(int bagPlace, Body player, WearPlace? wanted = null)` to resolve `wanted == null` to the first free open Accessory place (`character.Bag.FirstFreeAccessory()`) before sending (returning `Refusal.NoRoom` locally if all open places are full, and checking `IsOpen(where)`).

## What is saved

- **`PackedBag` version `4`** (inside `SavedCharacter` — never in `SavedWorld`):
  - Writes `Mark ('B')`, `Version (4)`, bag stacks (as v3), `byte AccessoryPlaces` (`3..7`), `byte HiddenAccessories` (bits `0..AccessoryPlaces-1` only), worn `Gear` (as v3), and 4-byte `CheckNumber`.
  - **Strict validation on `Read`:** reject `AccessoryPlaces < DefaultAccessoryPlaces` or `> MostAccessoryPlaces`; reject any hidden bit set at or above `AccessoryPlaces` (including bit 7); reject any worn Accessory at `Number >= AccessoryPlaces`. Two copies of the same `ItemKind` in different open Accessory places are valid.
  - **Migration from versions `1..3`:** sets `AccessoryPlaces = 3`, `HiddenAccessories = 0`, then runs §2's two-pass auto-equip (`SoftLanding`/`ParasolHat`/`ThumbSkates` first, then other Accessories, up to 3 distinct `ItemKind`s).
- **`SaveFile.Version`:** bump to next free (`18` proposed) when `PackedBag` v4 lands so older games see `IsNewer = true` instead of reporting damage. Keep a version-15/17 character fixture in `SavesTests` with `SoftLanding` and `ParasolHat` in the bag to prove migration.
- **`SavedCharacter.Learn(other)` (`Saved.cs`):** calls `Bag.OpenAccessoryPlaces(other.Bag.AccessoryPlaces)` so an unlocked 4th–7th place is never lost when merging character copies (same rule as spare flames and `Known`).

## Every line of text

No new wording keys are needed in `3H.1` beyond what already stands in [words-step-3.md](words-step-3.md#2-gear) and [words-later.md](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a): `gear.worn`, `gear.looks`, `gear.strength`, `gear.accessories`, `gear.fits`, `gear.fits_none`, `gear.swap_one`, `gear.closed`, `gear.closed_boss`, `looks.seen`, `looks.as_worn`, `looks.nothing`, `refuse.bag_full`, `item.felt_soles`, `item.thumb_skates`.

---

## Slices

Each slice can be built, tested, reviewed and merged alone on `origin/next-playtest` (`6ba2daea`). Start every slice with failing rule tests.

### Slice 1: `WearKind.Accessory`, places 1–7 and `Bag` rules

Add `WearKind.Accessory = 7`, `Bag.AccessoryPlaces` (`3..7`), `Bag.IsOpen`, `Bag.OpenAccessoryPlaces`, `Bag.IsWearing`, `Bag.FirstFreeAccessory`, `Item.Worn` for all 16 existing wearable finds, and `SavedCharacter.Has` wearing check. No save or wire changes yet.

| Before | What happens | Then |
|---|---|---|
| New `Bag`, `FeltSoles` in place 10 | `Wear(10, FeltSoles)` (`wanted = null`) | `FeltSoles` in `Accessory 0`, place 10 empty |
| `FeltSoles` in `Accessory 0`, `SecondKnot` in 11, `SpareFuse` in 12 | `Wear` each with `wanted = null` | `Accessory 0, 1, 2` filled in order |
| `Accessory 0..2` filled, `BouncingBoots` in 13 | `Wear(13, BouncingBoots)` (`wanted = null`) | Returns false; nothing changes |
| All 47 bag places full, `BouncingBoots` (count 1) in 13, `FeltSoles` in `Accessory 0` | `Wear(13, BouncingBoots, Accessory 0)` | Succeeds: `BouncingBoots` in `Accessory 0`, `FeltSoles` in place 13 |
| All 47 bag places full, `BouncingBoots` (count 2) in 13, `FeltSoles` in `Accessory 0` | `Wear(13, BouncingBoots, Accessory 0)` | Returns false; nothing changes |
| `FeltSoles` in `Accessory 0`, second `FeltSoles` in place 14 | `Wear(14, FeltSoles, Accessory 1)` | Succeeds: both `Accessory 0` and `Accessory 1` hold `FeltSoles`; `IsWearing(FeltSoles)` is `true` (counts once) |
| `FeltSoles` (stage 1) in `Accessory 0`, identical `FeltSoles` (stage 1) in 14 | `Wear(14, stage1, Accessory 0)` | Refused (`Changed`); no no-op swap |
| `FeltSoles` (stage 1) in `Accessory 0`, `FeltSoles` (stage 2) in 14 | `Wear(14, stage2, Accessory 0)` | Succeeds: swaps stage 2 into `Accessory 0`, stage 1 into place 14 |
| `AccessoryPlaces == 3`, `FeltSoles` in 10 | `Wear(10, FeltSoles, Accessory 3)` | Refused (`Changed`); closed place stays empty |
| `OpenAccessoryPlaces(4)` called | `Wear(10, FeltSoles, Accessory 3)` | Succeeds; `Accessory 4` still refused; `OpenAccessoryPlaces(2)` does not shrink back |
| Full bag, `FeltSoles` in `Accessory 0` | `TakeOff(Accessory 0, FeltSoles)` | Returns false (`NoRoom`); `FeltSoles` stays worn |
| Free place in bag, `FeltSoles` in `Accessory 0` | `TakeOff(Accessory 0, FeltSoles)` | `FeltSoles` moves to bag, `Accessory 0` empty |
| Favourite `FeltSoles` in place 10 | `Wear(10, FeltSoles)` | Succeeds; cannot be thrown with `Bag.Take` while worn |
| `SoftLanding` worn in `Accessory 0`, 0 in bag | `character.Has(SoftLanding)` and `Bag.CountOf(SoftLanding)` | `Has` is `true`, `CountOf` is `0` |
| Joined `Thing` in `Accessory 0` with `FeltSoles` in `Parts` | `Bag.IsWearing(FeltSoles)` | Returns `true` |

### Slice 2: Hidden flags, `PackedBag` v4 and step-2 migration

Add `hiddenAccessories` bitmask (`IsHidden`, `SetHidden`), `PackedBag` version 4, `SaveFile.Version` bump, `SavedCharacter.Learn` monotonic `AccessoryPlaces`, and one-time migration from `PackedBag` versions `1..3`.

| Before | What happens | Then |
|---|---|---|
| `Accessory 0` open (`FeltSoles` worn) | `SetHidden(Accessory 0, true)` | `IsHidden(Accessory 0)` is `true`, `IsWearing(FeltSoles)` still `true` |
| `Accessory 0` hidden | Swap `FeltSoles` for `SecondKnot`, then `TakeOff` | `Accessory 0` stays hidden |
| `Accessory 3` closed (or `WearKind.Coat` / `Pick`) | `SetHidden(where, true)` | Returns `false`; unchanged |
| Bag with `AccessoryPlaces = 4`, `Accessory 0` hidden, `Accessory 3` filled | `Pack` (v4) and `Unpack` | Exact round trip (`AccessoryPlaces == 4`, `IsHidden(0) == true`, `Worn(3)` intact) |
| Corrupted v4 bytes: `AccessoryPlaces = 2` or `8`, hidden bit 3 set when `AccessoryPlaces = 3`, or worn Accessory at closed `Accessory 3` | `PackedBag.Read` | Throws `InvalidDataException` |
| Valid v4 bytes with two `FeltSoles` in `Accessory 0` and `Accessory 1` | `PackedBag.Read` | Opens cleanly with both worn |
| Step-2 character (`PackedBag` v3) with `FeltSoles` (place 10), `SoftLanding` (place 20), `ParasolHat` (place 25), `SecondKnot` (place 30) | Open character | `Accessory 0 = SoftLanding`, `1 = ParasolHat`, `2 = FeltSoles`; `SecondKnot` stays in place 30 (step-2 active finds migrated first!) |
| Step-2 character (`PackedBag` v3) with two `SoftLanding` stacked (count 2) in place 20 | Open character | `Accessory 0 = SoftLanding`, place 20 keeps count 1 |
| Migrated character takes `SoftLanding` off, saves (now v4), reopens | Open v4 character | `SoftLanding` stays in the bag (migration runs only on `< 4`) |
| Character copy A (`AccessoryPlaces = 3`), copy B (`AccessoryPlaces = 4`) | `A.Learn(B)` | `A.Bag.AccessoryPlaces == 4` |
| Older `SaveFile` character fixture (v15) | Open in `SavesTests` | Opens cleanly and migrates bag Accessories |

### Slice 3: Switch step-2 bag effects to worn

Switch `WorldHost.Cushions.cs` (`SoftLanding`), `WorldGuest.Cushions.cs` (local guard before placing a cushion), and `ParasolHat.cs` (`ParasolHat`) from `bag.CountOf(...) > 0` to `bag.IsWearing(...)`.

| Before | What happens | Then |
|---|---|---|
| Player has `SoftLanding` only in bag (not worn) | Lands from 8 Blocks (`LandsOnACushion` / `LandSoft`) | Guest does not place a local cushion; direct `LandSoft` request refused (`NotInTheBag`); no cushion created |
| Player wears `SoftLanding` in `Accessory 0` (shown or hidden) | Lands from 8 Blocks (`LandSoft`) | Accepted; cushion appears for all players |
| Player has `ParasolHat` only in bag (not worn) | `ParasolHat.FallLimit(..., up: true)` | Returns `usual` (no slow fall) |
| Player wears `ParasolHat` in `Accessory 1` (shown or hidden) | `ParasolHat.FallLimit(..., up: true)` | Returns `usual / 2` |
| Older step-2 character with `SoftLanding` and `ParasolHat` in bag | First open (v3 → v4 migration), then test both | Both work immediately without re-equipping |

### Slice 4: Host, Guests, `HideWear` and visible `Worn`

Add `HideWear` request (in `MayBeAskedFallen`), enforce `IsOpen` in `WorldHost.Wear` / `TakeOff` and `WorldGuest.Wear`, filter hidden places to `null` in `WorldHost.TellWorn` / `TellWornTo`, and prove 1–4 players at 150 ms / 2% loss.

| Before | What happens | Then |
|---|---|---|
| Host A and Guest B in World; A wears `FeltSoles` in `Accessory 0` | `Wear` accepted | Both A and B see `FeltSoles` in `WornBy(A)[Accessory 0]` |
| A sends `HideWear(Accessory 0, true)` | Accepted | `WornBy(A)` has no `Accessory 0` on A or B; A's `Bag.Worn(Accessory 0)` is still `FeltSoles` and `IsWearing(FeltSoles)` is `true` |
| C joins while A's `Accessory 0` is hidden and `Accessory 1` (`SecondKnot`) is shown | `TellWornTo(C)` | C receives `Accessory 1` only; never receives hidden `Accessory 0` (nor a `null` packet for it) |
| A joins a fresh World already wearing a hidden `FeltSoles` in `Accessory 0` | Join completes | No `Worn` packet is sent for `Accessory 0`; `WornBy(A)` has no `Accessory 0` |
| A sends `HideWear(Accessory 0, false)` | Accepted | A, B and C all receive `FeltSoles` on `Worn` (`114`) |
| Guest B is fallen (Ghost) or a boss fights | B sends `Wear`, `HideWear`, `TakeOff` | All accepted; worn Accessories never dropped on fall |
| Visiting Guest B has `AccessoryPlaces = 4` with `FeltSoles` in `Accessory 3`; Host A has 3 places | B joins A's World | A's `HearOfWorn` accepts `Accessory 3` cleanly; A still cannot wear in A's own `Accessory 3` |
| B sends `Wear` for `FeltSoles` into closed `Accessory 3` (while `AccessoryPlaces == 3`) | Host judges | Answers `Refusal.Changed`; bag and `WornBy(B)` unchanged |
| B leaves, joins another World, and reconnects at 150 ms / 2% loss | Full round trip | Worn Accessories, hidden flags and `AccessoryPlaces` match on every PC |

### Mistakes to plant (verify a test catches each)

| Slice | Plant one at a time |
|---|---|
| **1** | Reject two `FeltSoles` in `Accessory 0` and `Accessory 1` · let `Wear` with `wanted = null` overwrite `Accessory 0` when all 3 are full · reject swapping a stack of 1 when all 47 bag places are full · allow swapping a stack of 2 when the bag is full · allow wearing in closed `Accessory 3` · omit worn Accessories from `SavedCharacter.Has` · count worn Accessories inside `Bag.CountOf` |
| **2** | Re-run step-2 migration when opening a v4 bag (re-equipping a taken-off Accessory) · migrate `FeltSoles` ahead of `SoftLanding` when a step-2 character has 4 finds · migrate two copies of `SoftLanding` into both `Accessory 0` and `Accessory 1` · turn off `IsWearing` when `IsHidden` is true · allow `SetHidden` on `WearKind.Coat` or closed `Accessory 3` · accept a corrupted v4 bag with a hidden bit above `AccessoryPlaces` · drop `AccessoryPlaces = 4` during `SavedCharacter.Learn` |
| **3** | Keep `ParasolHat` or `SoftLanding` checking `bag.CountOf` instead of `bag.IsWearing` · place a local cushion in `WorldGuest.LandsOnACushion` when `SoftLanding` is only in the bag · disable `SoftLanding` when its Accessory place is hidden |
| **4** | Send hidden Accessories (or a `Worn(null)` packet on join) to a late joiner or on initial `TellWorn` · forget to send `Worn(null)` when hiding an already-visible Accessory · block `HideWear` for a Ghost · reject a visitor's `Accessory 3` in `WorldGuest.HearOfWorn` · accept `Wear` into closed `Accessory 3` on the Host |

---

## Not in this ticket

- Gameplay effects of the other step-1/2 wearable finds (`Felt Soles`, `Second Knot`, `Spare Fuse`, `Bouncing Boots`, `Hard Head`, `Turnip Grin`, `Dirty Fingernails`, `Round Eyes`, `One More Coat`, `Hold Your Breath`, `Thumb Skates` wiring, `Bucket and Spade`, `Shopping List`, `Wooden Head`): **`3H.2`**.
- Accessory category limits (at most two `moving`, conflicting move-press bindings): **`3H.3`**.
- `Lead Soles`: **`3H.4`**.
- Strength tab calculation and Unity Gear UI: **`3H.5`** / Unity shell.
- Earning Accessory place 4 and bag places 41–48 from The Last Bite: **`3J`**.
- Armour looks places and *Last thrown away*: **`3K`**.
- Accessory looks places, saved sets, dyes, and joining Accessories: **step 4 / 5a** ([decision 76](../decisions.md)).
