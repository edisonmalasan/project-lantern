# First World · Start, Pause and the quick bar

**Inspection only. Nothing has run in Unity.** [1907edf7](https://github.com/edisonmalasan/project-lantern/tree/1907edf7c3be3424ded38e36d86dc94f4274958c/game/Assets/Lantern) · [Fixed World, two players](unity-side.md) · #39, #42, #41, #44. Paths start in `Runtime/` unless marked otherwise. **Before** = **before the first Unity evening**. **Later** can wait. † = missing from [the words, §§8, 11–12](words-step-1.md), proposed for Producer and Writer review.

## S1 · Enter, get an answer, leave safely

[1920 × 1080](first-world-ui.md), top left origin. Buttons 440 × 64, x 740, gap 20, type 32. Arrows, stick or D-pad wrap vertically. Four corners mark focus. Enter/A or click chooses. Esc/B backs out.

- **Start** · Play (`menu.play`, first) → Host address → Join a friend (`menu.join`) → **Play World** († `menu.play_world`, y 582.4–646.4) → Settings → Quit. Enter in address joins. Keep Play for the fight.
- **Busy** · Disable the first three. Replace the last three with Cancel (`menu.cancel`, y 666.4–730.4), sole focus. Cancel or Esc/B calls `Leave(false)`. Status at x 360–1560, y 750.4–878.4. Host `load.loading`. Guest `join.joining` until admitted, then `join.arriving` from `WorldSessionState.Loading` until `WorldSessionView.Playing` (ground and own player ready).
- **Return** · Keep the address. Focus it for bad input, Join for other join failures, Play World for failed World start. Cause + action on separate lines at x 360–1560, y 834.4–962.4 until next attempt.

| Result from `GameSession.LastEnd` | Words |
|---|---|
| `BadAddress`, `CouldNotJoin`, `GameFull` | `join.bad_address`, `join.no_answer`, `join.full`, each + its `.do`. `{number}` = `GameSession.MaxPlayers` (2 including Host). |
| `OtherVersion`, `AlreadyHere`, `CharacterUnreadable` | † `join.version` + † `join.version.do` (check both versions), † `join.already_here` + † `join.already_here.do` (close duplicate visit), † `join.unreadable` + † `join.unreadable.do` (check character file). No evidence for `join.newer` versus `join.older`. |
| `CouldNotHost`, `SaveInUse`, `CannotOpenWorld` | `host.failed` + `host.failed.do`. Locked file `load.in_use` or `load.character_in_use` + `load.in_use.do`. Newer file `load.world_newer` or `load.character_newer` + `load.newer.do`. All copies damaged `load.none_good` + `load.none_good.do`. Unknown file or I/O error † `load.failed` + † `load.failed.do`. |
| `HostLeft`, `ConnectionLost`, `SaveFailed` | `end.host_left` with known name (Guest lacks it, use † `end.host_closed`), `end.lost`. Use `end.host_left.do` or `end.lost.do` only for a confirmed save. Final failure wins, `save.failed` + † `save.ended.do` “Some changes may be lost.” No retry after close. |
| `None`, `Left` | Clear. Steam belongs to the fight. |

**World Pause** · Esc/Start → Resume (first) → Controls → Settings → Save and leave (`pause.leave`, Host) or Leave (`pause.leave_guest`, Guest). Reserve five rows from y 227.2, step 84. Hide and skip row five normally. Keep the live-game hint above the notice (x 360–1560, y 724.8–852.8).

**If the Host cannot save** · `WorldSession.Leave(false)` returns false with `SaveWrong`. Stay connected. Show `save.failed` + † `save.retry_leave.do` “Check your disk space and try saving again.” Focus Save and leave at y 479.2. Enter/A retries `Leave(false)`. Only a fresh choice of **Leave without saving** († `pause.leave_anyway`, y 563.2) calls `Leave(true)`. It tries again and may close on failure (`Rules/WorldSession.Host.cs:115–126`). Esc/B resumes. Reserve `save.failed.do` for automatic retries.

## S4 · What the player holds and why an action failed

- **[Bar](screens-and-controls.md)** · (48,1014)–(598,1070). Eight 56 × 56 squares at x = 48 + 70i, gap 14, inner 52, last right edge 594. `WorldHand.Bar()` gives `QuickPlace` index 0 (worn tool) and bag indices 1–7. Plain item mark above stack `Count` (1–999), star for `IsFavourite`, slot number alone if empty. `IsChosen` raises the corners and brightens the rim even if empty. `IsMoving` dashes the inner edge until answered. Keep the reported count. Selected full name × count at (48,966)–(594,1006), hidden if empty.
- **Choose** · 1–8 select directly. Wheel or D-pad left/right wrap through empties. Q/tap LB switches last weapon ↔ last occupied nonweapon, fallback first weapon or tool. No weapon means no change. No stacks move. Mouse/right stick [aims](../design-system/dig-and-place.md#aim-frame) on the owner's `Target` and `Second` only. Hide absent frames. Use the held item with left mouse, H or RT.
- **Feedback** · Pickups (1500,850)–(1872,1006), four 39-high rows. Sum confirmed gains by kind with `pickup.line` “+ {number} {item}”. Refusal (540,110)–(1380,150). Both last 2 s. A new reason shows at once. Repeat the same reason only after 5 s from display. Frame and sound on every attempt. `PickingUp.Step` gives `NoRoom` once until space frees after reservations. Show `refuse.bag_full` **“Your bag is full.”** once.

| `Rules/Refusal.cs:7–56` | Words or deliberate silence |
|---|---|
| `None`, `NothingThere`, `AlreadyAnswered`, `NotYet`, `TooFast` | Silent. The last two are timing guards. |
| `TooFar`, `Protected` | `refuse.too_far`, `refuse.protected`. Prefer `refuse.protected.wall` for Frame, `refuse.protected.under` for support, `refuse.first_lamp` for that lamp, `refuse.not_arrived` for missing ground. |
| `PickTooWeak`, `Taken`, `NothingToHoldOn` | `refuse.pick_too_weak` with required `{number}`, `refuse.taken`, `refuse.nothing_to_hold_on`. If tool or power is uncertain use † `refuse.tool_weak` “You need a stronger tool.” |
| `SomebodyThere`, `CannotBePlaced`, `Changed` | `refuse.somebody_there`, `refuse.cannot_be_placed`, `refuse.changed` |
| `NotEmpty`, `NotInTheBag`, `NoRoom`, `WallThere` | `refuse.chest_not_empty`, `refuse.no_more`, `refuse.bag_full`, [step 2](words-step-2.md) `refuse.wall_there` |
| `HoldsNoThread`, `TakenAlready`, `HasEnough` | † `refuse.thread_hold` “Your thread cannot hold here.”, † `refuse.taken_already` “You already took yours.”, † `refuse.flame_limit` “You have all the spare flames you can use.” |
| `NoLight`, `NotNeeded`, `CannotBeUsedUp` | Outside this slice. `refuse.no_light` with required `{number}`, `refuse.health_full` only for healing at full health. No generic step 1 use-up line. |
| `ShopShut`, `TooFewCoins`, `SoldOut`, `NotForSale` | Outside S4. No bar text. |
| **`ThreadRefusal`** in `Rules/ThreadHold.cs:4–39` | `ThreadHold` itself gives Spot, side and position on success. `None`, `NothingThere`, `AlreadyAnswered` silent. `Loose` → `refuse.thread_loose`, `TooFar` → `refuse.too_far`, `DoesNotHold` → † `refuse.thread_hold`, `Covered` → † `refuse.thread_covered` “Something blocks your thread.” |

## Where the build differs

| When | File and line at 1907edf7 | Risk to the player → change |
|---|---|---|
| Before | `PauseMenu.cs:35–45,105–126`, `MenuUi.cs:12–13,33–42,45–58` | Adding a row shifts the menu up 42 px. Leave ends at y 585.2 and Leave without saving now starts at 563.2. A second click in the **22 px overlap** can lose unsaved changes. Reserve the row and require a fresh choice. |
| Before | `GameSession.cs:232–238,467–474,569–576`, `PauseMenu.cs:118–137`, `MenuPage.cs:61–67` | Identical errors raise no change. Window close can hide failure behind Settings or Controls. On each failure close subpages and refocus retry. On successful save clear `RetrySave`, notice and fifth row (`Rules/WorldSession.cs:236–243`). |
| Before | `UiText.cs:8–19,52`, `GameSession.cs:518–530` | “Leave” hides the Host's save. Bind `UiText` to the role labels and separate retry and final failure lines above. Keep final failure ahead of departure. |
| Before | `GameSession.cs:270–274,569–576`, `WorldSessionView.cs:247–256` | Guest window close bypasses the final notice. Finish Guest leave before quitting. Keep Start visible on `SaveFailed`. |
| Before | `StartScreen.cs:44–69,86–104`, `GameSession.cs:251–259,304–342,374–387`, `PauseMenu.cs:92–95` | Changing scenes loses Cancel and arrival status. Drive a persistent status and Cancel row from `GameSession`. Read `Rules/WorldSession.Guest.cs:54–65` and `WorldSessionView.cs:25`. |
| Before | `StartScreen.cs:72–81,94–104`, `UiText.cs:8–19,44–57`, `WorldSessionView.cs:80–89` | Idle focuses Play. Retrying can launch the fight. Restore focus by last action, bind `menu.join` and give each refusal its own cause and remedy. |
| Before | `MenuUi.cs:93–104,125–139`, `MenuPage.cs:45–57`, `Resources/Controls.txt:3–14`, `WorldControls.cs:192–214` | Focus relies on colour. Add corners. Help wrongly assigns D-pad to movement, RT to dash and LB to tether. Replace fight help in World with the bar and use bindings above, left stick to move, RB to dash, LT to tether. Raise type from 26 to 27. |
| Before | `Hud/WorldBarView.cs:22–42,54–65`, `Hud/HudParts.cs:44–51,84–96` | At 1280 × 720, 14 → 9⅓ px and 22 → 14⅔ px. Replace three cramped lines with mark and count. Use [type ≥27](screens-two.md) (18 at 720), keep text inside the backing and mark pending by shape. |
| Before | `WorldControls.cs:71–77,114–121,140–148`, `Hud/WorldBarView.cs:69–96`, `Rules/PickingUp.cs:45–73` | Repeated refusals restart the timer. Pause or another line can swallow “Your bag is full.” Hold it until visible. Gate repeat text separately from sound. Replace inline English with the keys above. |
| Before | `WorldControls.cs:140–147`, `Hud/WorldBarView.cs:79–95`, `Rules/WorldGuest.cs:449–456,499–504`, `Rules/Gather.cs:94` | A late reply can quote hardness at a new cursor position. Keep original Spot and tool locally or use neutral words. An axe can also give `PickTooWeak`. Split known protection causes. Replace blanket placement text with the table. |
| Before | `Tether/LanternTether.World.cs:174–176`, `WorldSound.cs:122–135`, `Rules/WorldHost.Threads.cs:100–107` | Local failures get sound alone. Host failures can say “You cannot place this.” Route `WorldThreadStepped` refusals to text once. Use `HoldsNoThread` when detail was lost. |
| Before | `Rules/WorldHand.cs:211–225,237–251,347–351,417`, `WorldControls.cs:72–75` | Blocked stick placement can give no answer. Retain a rejected candidate for feedback only if no legal Spot wins. Check `Ground.IsUnknown` before calling ground protected. |
| Before | `WorldControls.cs:217–235`, `PauseMenu.cs:96–103,140–150` | Held RT can dig on Resume. Require release before rearming the separate Use action. |
| Later | `WorldSessionView.cs:70–89`, `GameSession.cs:251–259`, `Rules/WorldSession.cs:99–113` | Generic errors hide recovery options. Retain file kind and cause. Report restored backups with `load.world_spare` or `load.character_spare` + `load.spare.do` and saved time. Show `save.saving`, `save.saved` or failure. |
| Later | `Hud/WorldBarView.cs:73–77,93–94`, `Rules/WorldHost.Gathering.cs:44–61` | Last pickup hides earlier kinds. Sum into four rows. Give personal limits their own lines instead of blaming a friend or placement. |
| Later | `Hud/WorldAimView.cs:22–25,61–76` | Equal outlines obscure the primary Spot. Use `aim` at 0.75 on Target, 0.5 on Second, `aim-far` at 1 (already faint) for TooFar, `aim-no` at 0.75 otherwise. |

**First live check** · At 720p, refuse a join and retry with A. Trigger a full bag under Pause. Fail two Host saves, including window close from Settings. Retry, reopen and check both bags.
