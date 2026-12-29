# First-evening minimal World UI contract

For [the first Unity playtest](first-unity-playtest.md) and [the small test Worlds](first-playtest-world.md) (up to **2 players**; **evening 1 runs over LAN / `127.0.0.1` only**, Steam invitations and boss **Old Hush** wait for later slices). Extracts only the minimal UI from [the second sheet](screens-two.md), [step 1 words](words-step-1.md), and [step 2 words](words-step-2.md) so `unity-side.md` and Unity programmers can stop after **any** stage below and still have a playable build.

Out of scope for the first evening: World map, Gear/Accessories slots, timed potions, Quests, paint/dyes, golf, Notebook, chat/four words.

## 1. Today's Runtime screens (`game/Assets/Lantern/Runtime/`)

Only four Runtime scripts currently touch `Lantern.Rules` (`Figure/SpiritFigure.cs`, `Figure/SpiritPictures.cs`, `Hud/PlayerDisplay.cs`, `Hud/SpiritIdentity.cs`).

| File | Keep / Extend / New | First-evening change |
|---|---|---|
| `PauseMenu.cs` | **Adapted on `feat/unity-world`** | `Escape` / `Start`: `Resume`, `Controls`, `Settings`, Host `Save and leave` (`Leave without saving` on retry) / Guest `Leave`. `Invite` stays hidden in `Play your World` (`!IsWorld`). |
| `Hud/BossBar.cs` | **Stay as is** | Re-feed `HealthShare` and `Hint` from `WorldGuest.Bosses` (`Hush.Number = 1`) instead of `BellBoss`/`BellLook` when in the dug World. Uses `Hud/boss-frame`. |
| `Hud/LossLine.cs` | **Stay as is** | Uses `HudText.AfterLoss(FightLoss)` (map `WorldGuest.BossLost` -> `BossLoss`). |
| `Hud/PromptLine.cs` | **Stay as is** | Bottom centre (`610, 1014` .. `1310, 1070`), `56` high. Feed `[Key] Words` strings from `PromptChooser`. |
| `StartScreen.cs` | **Extend** | Keep `Play`, `Address`, `Join`, `Cancel`, `Settings`, `Quit`. Add Character + World picker and simple 1-step Face picker on `Play` (Stage 5). |
| `Combat/CombatHud.cs` | **Extend** | Keep `1920 x 1080` scaling (`HudParts.ScaleIn`). Re-wire `PlayerDisplay` from `WorldGuest.Lives` / `FaceOf`; add quick bar, friend arrow, pickup/refusal lines, Bag, Craft, Chest, Door card, Crumb stub. |
| `Hud/SpiritIdentity.cs` & `SpiritLook.cs` | **Extend** | Stop hardcoding `IsWick`; read `WorldGuest.FaceOf(int player)` (`Face`) and `SavedCharacter.Name` (own PC). |
| `Hud/PromptChooser.cs` & `Prompt.cs` | **Extend** | Keep fight prompts and add Stage 1–3 World hints (`help.dig`, `help.place`, `help.bag`, `help.open_chest`, `help.use_station`, `help.door`, `help.talk`, `help.wake`). Use the [lamp return prompts](screens-going-home.md) for a fresh hold of Heal. |
| New minimal widgets | **New** | Quick bar (`Bag[1..7]`), Off-screen Friend Arrow (`EdgeMarks`), 1-line Refusal toast, Shared Slot Grid (Bag + Chest), Craft list, Door Room Card, Crumb talk/shop stub, World & Face pickers. |

## 2. Build order (stop after any stage and play)

All screen boxes are on a `1920 x 1080` surface (`1 Block = 77 px`). Text sizes and refusal strings match [words-step-1.md](words-step-1.md) and [words-step-2.md](words-step-2.md).

### Stage 1: Walk in the small World at all

Playable goal: Walk, jump, dash, tether/swing, light lamps, see yourself and 1 friend, hear dim/bright, and pause/leave.

| Element & Box (`1920x1080`) | Rules class, fields & numbers | `Resources/Hud/` assets | Bindings (KB / Controller) | Plain placeholder OK? |
|---|---|---|---|---|
| **Own & Friend Player Displays** (`48,48..494,176` own; `48,240..412,448` friend at `0.75x`) | `WorldGuest.Lives` -> `LifeNow` (`Health`, `Most`, `LightLeft` / `Light`, `State`, `HealsAt`, `Rescue`); `WorldGuest.FaceOf(player)` -> `Face` (`Mask`, `Flame`, `Colour`); `Vitals.MostLight = 9`, `Vitals.HealCosts = 3`; `CharacterFinds.Health` | `flame-{who}`, `flame-out-{who}`, `lamp-{who}`, `lamp-out-{who}`, `sign-{who}`, `bead`, `bead-out`, `bead-third`, `bead-third-out` (`who` = `wick/reed/tallow/glim`) | Heal hold `F` / `Y`; Tether `Right mouse` or `L` / `LT` | Existing `PlayerDisplay.cs` + `SpiritIdentity.cs` fallback shapes in `HudPictures.cs` already work. |
| **Off-screen Friend Arrow** (screen edge, `72` disc, keep `12` clear of visible HUD boxes) | `EdgeMarks.Place(picture, you, friends, pings, freeAreas)` -> `FriendArrow` (`X`, `Y`, `Degrees`, `Blocks`, `Droops`, `IsEmber`, `Box`) & `FriendThere` (`IsGhost`, `Health <= 2` flames droops). Wait `0.3 s` before showing. | `sign-{who}` inside disc (Ghost: out mask + ember) | *Later (`#45+`):* Ping tap `G` / `RS + tap LS press` (not in `feat/unity-world` yet). | **Yes**: `sign-*` circle + plain triangle pointer + 2 `Text` lines (`Name`, `"{Blocks} Blocks"`). |
| **Help Line** (`610,1014..1310,1070`) | `PromptChooser` using `WorldGuest.Lives`, `Bag`, nearby `WorldObjects` | `HudParts` solid backing + key cap rect | Dynamic via `LastDevice.Kind` | Start with `PromptLine.cs`. Let longer instructions wrap upwards when adding the lamp return. |
| **Bright / Dim Sky & Clock** (world tint, no HUD clock needed) | `WorldClock` (`BrightLasts = 900`, `DimLasts = 540`, `ChangeLasts = 30`, `Day`, `IntoDay`, `IsDim`, `Dimness`, `Daylight`) | None | — | **Yes**: plain sky colour lerp by `Dimness` (`0..1`); no clock widget. |

### Stage 2: Dig, place and carry

Playable goal: Cut trees/heaps, dig dirt/stone/ore, build Blocks & back walls, pick up drops, organize Bag, eat/use potions.

| Element & Box (`1920x1080`) | Rules class, fields & numbers | `Resources/Hud/` / placeholder | Bindings (KB / Controller) | Plain placeholder OK? |
|---|---|---|---|---|
| **Quick Bar** (`48,1014..598,1070`) | `Bag` on local `SavedCharacter`: `Places = 48`, `QuickPlaces = 8`. Slot `0` is `Bag.ToolPlace` (worn tools via `Bag.Worn(Tool)`/`PowerOf(Tool)`); slots `1..7` hold held Weapons/Blocks (`Bag[1..7]`). Track `Bag.Version` & `WorldGuest.IsMoving(place)`. | None | `1..8`, Mouse wheel / `DP left`, `DP right`; swap `Q` / `tap LB`; Use `Left mouse` or `H` / `RT`; tool auto-selects when digging. | **Yes**: 8 bordered squares with short item `Name` + `Stack.Count` + `[*]`. |
| **Aim Frame** (`WorldAimView`) & **Later Build Strip** | Active `WorldHand` (`BlockShape.Full`, `Refusal` checks via `Digging.MayDig`, `Placing.MayPlace`, `WallPlacing.MayPlace`, `WallDigging.MayBreak`, `WallBag.Take`; requests via `WorldGuest`). Shape/wall strip waits for later slices. | None | Aim `Mouse` / `Right stick`; Use `Left mouse` or `H` / `RT`. *(Later strip `B`/`X`/`Z` is unbuilt in `feat/unity-world`.)* | **Yes**: plain 1×1 / 2×1 `Hand aim` outline in world. |
| **Refusal & Pickup Lines** (`540,110..1380,150` refusal; `1500,850..1872,1006` pickups) | `Refusal` enum returned synchronously & via `HostRefused` (`TooFar`, `Protected`, `PickTooWeak`, `Taken`, `NothingToHoldOn`, `SomebodyThere`, `NoRoom`, `WallThere`, `NoLight`, `ShopShut`, `TooFewCoins`, `SoldOut`, `NotForSale`); pickups via `WorldGuest.Found` (`Loot`: `Coins`, `Things`) & `PickingUp`. | None | Auto-pickup via `PickingUp` (`WorldGuest.PickUp`). *(Later potions `R` / `DP down` are unbuilt in `feat/unity-world`.)* | **Yes**: fading plain text rows (`refuse.*`, `+ {count} {item}`). |
| **Bag Screen** *(Later `#45`, unbuilt in `feat/unity-world`)* | `Bag` (`[1..47]`, `Bag.IsFavourite(place)`, `Item.Of(kind)` -> `Name`, `Group`, `Largest` = 999 or 99), `SavedCharacter.Coins`, `WorldGuest.MoveInBag`, `Mark`, `SortBag`, `Throw`, `UseUp`, `Wear`, `TakeOff`. Ask "are you sure?" on Throw (no trash slot in step 1–2). | None | *Later (`#45`, not in `feat/unity-world`):* Toggle `Tab` / `tap View`; Move `Enter` / `A`; Half `Right mouse` / `hold X`; Fav `F` / `Y`->list; Sort button; Close `Esc`/`Tab`/`B`. | **Yes**: `1` Tools/Quick row + `5x8` grid (`8..47`), bordered rects, item name + count, 3-line text card below (`Name`, `Stage`, tooltip), plain `[Sort]` button. |

### Stage 3. Craft, chest, room and the way home

Craft at the Workbench or Forge 2, stow loot in Chests, check rooms for Crumb and Peg, rescue and trade with Crumb, and return to a lamp from a hole.

| Element & Box (`1920x1080`) | Rules class, fields & numbers | Bindings (KB / Controller) | Plain placeholder OK? |
|---|---|---|---|
| **Craft Page** (replaces/tabs beside Bag when `Tab` open) | `Recipe.All` (`Number`, `Station`, `Stage`, `UpgradesTo`, `Needs`, `Makes`); `Crafting.Check(recipe, bag, chests, stations)` -> `CraftAnswer` (`Yes`, `Station`, `Missing`, `NoRoom`, `WrongThing`, `Times`); `WorldObjects.StationsNear` & `ChestsNear` (`Near = 16`); `WorldGuest.Make`, `Upgrade`, `IsMaking`. | Switch tab `Z/X` / `LT/RT`; Make 1 `Enter` / `A`; Up/Down `LS/DP`. | **Yes**: simple scrollable recipe list (`Name`, `make N` or `no X` in grey) + right pane with `Needs` (`have of need`) + `[Make 1]`. Skip tabs, search box, favourites, Upgrade preview until needed. |
| **Chest View** (left of Bag, or full Chest+Bag) | `Chest` (`Places = 40`, `[0..39]`, `Version`), `WorldGuest.OpenChest` (world chests `IsOfTheWorld`), `ChestAt(spot)`, `MoveInChest`, `SendToOtherSide`, `UseWholeChest` (`ChestWish`: `AddToWhatIsHere`, `PutAllIn`, `TakeAll`, `Sort`), `IsMoving(chest, place)`. | Interact `E` / `tap DP up`; Quick-send `Ctrl+Click` / `tap X`; Half `Right click` / `hold X`. | **Yes**: `5x8` slot grid + 4 plain text buttons (`Add`, `Put all`, `Take all`, `Sort`). |
| **Door Room Card** (`1240,370..1872,840`, non-modal while building) | `WorldGuest.WatchDoor`, `StopWatching`, `IsDoorWatched`, `DoorSays` -> `RoomReport` (`PassedCount`/8, `HasDoor`, `HasLight`, `HasTable`, `HasChair`, `WallsClosed`, `BackWallsComplete`, `Size`, `Height`, `TooLarge`, `SickDistance`, `InBossPlace`, `NearestGap`, `NearestMissingBack`, `Resident`, `MovedInBright`, `WaitingResident`, `IsRoom`; `RoomCheck.Least = 30`, `Most = 400`, `LeastHigh = 3`, `SickNear = 12`). | Toggle `E` / `tap DP up` at `ObjectKind.Door`. Auto-closes >`4` Blocks away, on hit, or boss wake. | **Yes**: dark panel, heading (`"Not a room yet  6 of 8"` / `"Crumb lives here"`), 8 text pills (`Door: yes/missing`, `Walls: yes/open!`, ...), 2 `room.*` lines, pulsing world rect at `NearestGap`/`NearestMissingBack`. |
| **Crumb Rescue, Balloon & Shop** (balloon over Crumb, then 2-pane shop) | Knock/Wake: `ResidentKnock` (`First`), `WorldGuest.Residents` -> `ResidentState` (`Kind`, `Act`, `Feet`), `WakeAim`, `WakeNeedsLight`, `BakerWoke`, `BakerFollows`, `BakerWaits`, `BakerMovedIn`. Shop: `WorldGuest.Counter` -> `ShopNow` (`IsOpen`, `With`, `Why` -> `ShopClosed`, `PotionsToday`, `Rows` -> `SoldRow`), `OpenShop`, `Buy`, `Sell`, `Swap`, `TakeBack`, `CloseShop`, `Prices.Sold` (`LampOil` 4, `RestPotion` 30 `perDay: 5`), `Prices` buy table (`Paid`, `NoSale`), `Refusal.ShopShut`, `TooFewCoins`, `SoldOut`, `NotForSale`. | Wake: Tether `Right mouse`/`L` / `LT` on stopped Crumb + Heal `F`/`Y` (`1` Light); Talk `E` / `tap DP up`; Buy/Sell/Take back `Enter`/`A`; Tab `Z/X`/`LT/RT`; Close `Esc`/`Tab`/`B`. | **Yes**: simple balloon panel with `[Shop]` + cycling `"What now?"` stub (no `"What is this for?"` chain yet); Shop shows `Prices.Sold` + `Counter.Rows` (`ShopNow.MostRows = 40`, `KeptSeconds = 60`) + Bag grid on `[Sell]`. *(See §3 gaps for `CrumbTalk` advice.)* |
| **[Going home](screens-going-home.md)** | `WorldGuest.HealCosts`, current health and Light, the Host’s `HomeAnswer` and `Moved`. | Hold Heal for 3 seconds on a fresh press (F / Y) when unable to heal. | Use the ring, bound button, one help line and a small lamp over a travelling friend. |
| **Bed** (world object only) | `ObjectKind.Bed` (2 × 1) counts in the ordinary `LastLamps` wake list on touch. | No press needed for the wake list. | The [deliberate Rest prompt](screens-going-home.md#4-rest-then-the-latchkey) waits for slice 7. |

### Stage 4: Old Hush boss and coming home

Playable goal: Fight Old Hush as 1–2 players, get hit, heal, become a Ghost & revive or respawn at last lamp, claim prize/Memory Lamp, save cleanly.

| Element & Box (`1920x1080`) | Rules class, fields & numbers | `Resources/Hud/` / placeholder | Bindings (KB / Controller) | Plain placeholder OK? |
|---|---|---|---|---|
| **Old Hush Boss Bar & Loss Line** (`540,24..1380,102`; loss `540,110..1380,150`) | `WorldGuest.Bosses[Hush.Number]` -> `BossState` (`Phase`, `Players`, `Health`, `PartHealth`); `Hush.HealthFor(players)` (`1050 * {3,4,6,8}/3`), `Hush.ClapperFor(players)`; `WorldGuest.BossLost` -> `BossLoss` (`HitsLeft`, `HealthShareLeft`, `Deed`, `Count`, `Helper`, `Helped`); `WorldGuest.Snares` / `Snared` / `SnareOver`. | `boss-frame` | Attack Clapper `Left mouse`/`J` / `X`; Pull Snare `Right mouse` / `LT`. | **Yes**: `BossBar.cs` + `LossLine.cs` as is (hide boss bar when `Phase != Fighting`, show `HitTheClapper` / `BellSilenced`). |
| **Ghost, Revive & Memory Lamp** (world overlay + `PromptLine`) | `LifeNow.State == LifeState.Ghost` (`Vitals.GetsUpWith = 2`, `HealParts = 5`, `HealTakes = 0.8s`); `WorldGuest.ToLamp` (after `Falling.MaySkipAfter` or Ghost holding Heal `1 s`), `WorldGuest.Shove`, `PassLight`, `ChooseCard` (`SavedCharacter.Gifts.Cards`), `ObjectKind.MemoryLamp` -> `Hush.Prize`. | `sign-{who}` (Ghost outline on arrow) | Shove `Left mouse` / `X`; To lamp `Space` / `A` or hold `F` / `Y`. | **Yes**: `SpiritFigure` Ghost look + `PromptLine` (`help.revive`, `help.shove`, `help.last_lamp_filling`); plain 2-card choice modal (`BossGifts.Cards`) if `ChooseCard` is used. |
| **Save State Indicator** (corner / `PauseMenu`) | `Saver` (`Ask()`, `Continue()`, `Finish()`, `ChunksLeft`), `Saving` (`IsOver`, `Wrong`, `VisitsSaved`). Guest saves only after `MessageKind.VisitSaved`. | None | Auto on interval & `Leave`. | **Yes**: 1 text line `"Saving..."` / `"Saved"` (or error notice on `Saving.Wrong`). |

### Stage 5: New/Load World and the face

Playable goal: Make or reopen a persisted character (`Mask`, `Flame`, `Colour`, `Name`) and World (`Saves`, `WorldMaker`), join via LAN IP or Steam, and swap Worlds cleanly.

| Element (inside `StartScreen`) | Rules class, fields & numbers | Bindings (KB / Controller) | Plain placeholder OK? |
|---|---|---|---|
| **Character Picker & Face Maker** | `Saves.ListCharacters()` -> `SaveInfo` (`Id`, `Name`, `SecondsPlayed`, `SavedAt`, `Refusal`), `Saves.OpenCharacter(id)`; `SavedCharacter` (`Face`, `Name` validated by `Saved.IsName` <= `32`), `Face` (`MaskShape` `0..3`, `FlameShape` `0..3`, `FlameColour` `0..3`). | Up/Down choose row; Left/Right `< Mask >`, `< Flame >`, `< Colour >`, `< Suggested Name >`; `Enter`/`A` Done. | **Yes**: 4 `< >` selector rows + live `SpiritFigure` (`Show(Face)`) + `Quit`/`Back`. No Coat, Eyes, Pattern or Mode cards in Step 1. |
| **World Picker & New World** | `Saves.ListWorlds()` -> `SaveInfo` (`Width`, `Height`, `SecondsPlayed`, `SavedAt`, `Refusal` -> `SaveRefusal`: `Damaged`, `NewerGame`, `OpenElsewhere`), `Saves.OpenWorld(id)`, `WorldRecipe.First` (`400x120`) / `WorldRecipe.Larger` (`800x240`), `WorldMaker.Make(seed, recipe)` -> `MadeWorld` -> `new SavedWorld(...)`, `Saves.Save`. | Up/Down select World or `[+ New World]`; `Enter`/`A` Play. Format: `"{h} hours"`, `"today/yesterday/{n} days ago"`, `Small` (`Width <= 2000`). | **Yes**: vertical list of `SaveInfo` rows + simple `Name` field + preset toggle (`First 400x120` / `Larger 800x240` / test presets) + `Play`. Disabled `[Play]` with reason line in row if `Refusal != null`. |
| **Join Game (`StartScreen`)** | Existing `AddressField` + `Join` -> `GameSession` sends `WorldGuest.Join()` (packs selected `SavedCharacter`). Read `WorldGuest.Refused` (`JoinRefusal`: `OtherVersion`, `AlreadyHere`, `CharacterUnreadable`). | Existing `StartScreen.cs` focus/cancel flow. | **Yes**: keep `Address` + `Join` + Steam invite as is, picking Character first. |

## 3. What the rules do not offer yet (gaps on `next-playtest`)

The UI programmer must stub these or ask the Lead/Producer before wiring them:

1. **Ask Crumb (`"What now?"` / `CrumbTalk`):** `WorldGuest.Shop` (`Counter`, `Buy`, `Sell`, `TakeBack`) is present, but `next-playtest` has no `CrumbTalk` advice count/index/rules, 10 s Resident pause while talking, or `"friend has Crumb open"` sync flag for the balloon.
2. **Sleeping in Bed (`WorldClock.Speed` `lying` count):** `WorldClock.Speed(players, lying, eventOrBoss)` (`5x` speed) and `LastLamps.Counts(Bed)` exist, but there is no `MessageKind`, `WorldGuest` method, or synced `lying` count for getting into/out of a `Bed` or showing `"1 of 2 in bed"`.
3. **Player character names across the network (`WorldGuest`):** `WorldGuest.Lives` and `WorldGuest.FaceOf(int player)` are keyed only by `int player`. Neither `LifeNow`, `WorldGuest`, nor `EdgeMarks.FriendThere` exposes other players' `SavedCharacter.Name` strings (so `SpiritIdentity` / `PlayerDisplay` / Friend Arrows cannot show chosen character names for friends yet without an extra sync message or falling back to `"Wick"`/`"Reed"`/`Player 2`).
4. **Same-colour collision notification:** `WorldGuest.FaceOf(player)` documents that a Guest gets a free `FlameColour` if taken, without changing `SavedCharacter.Face`, but Rules do not emit which player caused the clash or trigger the `"Reed has this colour too"` notice.
5. **Async `Refusal` feedback event on `WorldGuest`:** Synchronous `WorldGuest` calls return `Refusal`, whereas Host rejections arriving via `MessageKind.Done` / `BlockAnswer` only clear `moving`/`watched` inside `HearAnswer`/`HearDoorAnswer` and raise **no public event** for the HUD refusal line.
6. **Bag & Character read access cleanly from `WorldGuest`:** `WorldGuest` holds `character` privately; the HUD must hold its own `SavedCharacter` reference passed to the constructor (there is no `WorldGuest.Bag` or `WorldGuest.Coins` getter).
7. **Playtest World presets (`WorldRecipe`):** [first-playtest-world.md](first-playtest-world.md) asks for a `200 x 100` Feel World and a Part D prepared save, while `WorldRecipe` only provides `First` (`400 x 120`) and `Larger` (`800 x 240`, unpopulated surface/Part D state). Also `WorldRecipe` does not yet expose `Difficulty` or `Sick ground` selectors.
8. **Direction strings & Boss metadata:** `RoomReport` gives raw `Spot? NearestGap` / `NearestMissingBack` (no helper computing `"{dx} to the left, {dy} up"`), and `WorldGuest.Bosses` (`BossState`) identifies bosses by `int Boss` (`Hush.Number = 1`) with no boss name or `"Hit the Clapper"` / `"Bell silenced"` strings in Rules.
9. **Respawn / Last-lamp hold progress:** `Vitals.Since` (`LifeNow.Since`) marks fall time and `WorldGuest.ToLamp` triggers the move, but Rules do not expose the `Falling.MaySkipAfter` duration/progress bar or preview which `LastLamps` coordinate wakes the player.
