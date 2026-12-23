# Build 2: status and proof

Kept by the Assistant Producer for [the goal](goal.md). Checked on 2026-12-23 at commit `c0839de` on `next-playtest`. **That is not the final commit, so every check is repeated at the end.**

- **Open** means there is no proof yet.
- **Nothing here has run in Unity.** "Pass" means passed by reading only.
- Every commit has the same author name in Git, so who made and who reviewed each piece comes from the Producer.

## The goal, line by line

| # | Must be true | Now | Proof so far |
|---|---|---|---|
| 1 | All eight pieces on `next-playtest` | **Open** | Pieces 2, 3 and 6 are there. Pieces 1, 4 and 8 are there in part. 5 and 7 are not |
| 2 | A fresh clone passes `tools/check.py` | **Open** | The script does not exist on `next-playtest` yet |
| 3 | Every piece reviewed by another role, new online messages read line by line | **Open** | See the next two tables |
| 4 | QA read the final commit, 0 serious bugs | **Open** | No final commit yet |
| 5 | Art Director passed every picture, danger colours checked | **Open** | No verdict on the pictures in the game's files |
| 6 | Every changed rule has a test | **Open** | 26 of 38 rules covered, 6 partly, 6 not. The Gameplay Programmer has five of the six, the Lead Programmer the click test |
| 7 | Old zip opens, fingerprint written down, `first-playable` unchanged | **Proven for `1544175`** | See below |
| 8 | `next-build.md` is exact and the Lead Programmer agrees | **Open** | Written. The Lead Programmer has not agreed yet |

**Line 7.** The zip is `game/Builds/ProjectLantern-2026-12-23-226fa4a.zip`, 41,580,099 bytes.

- SHA-256, worked out again by the Assistant Producer: `648518919026ef2c74512933374aef73e96370e7323ba6c2f2068303c427e2b8`
- It opens without errors: checked by the Producer.
- `git diff 226fa4a 1544175 -- game tools` shows nothing. Repeat this if `first-playable` moves.

## The eight pieces

| # | Piece | Commit on `next-playtest` | Made by | Reviewed by, verdict | Tests written |
|---|---|---|---|---|---|
| 1 | First drawn figures | `011227d` | Artist | Producer: returned with one fault, the arrow over the revive bar. Fixed in `b305cbc`: pass | `SpiritFigureTests`, `SpiritLookTests`, `GhostTests`, `ReviveTests`, `TetherTests` |
| | The Ghost, and a friend sees a heal | `b305cbc` | Artist | QA: one fault, a backwards dash, fixed in `fce99ff`. `healShown` is **open** | `SpiritFigureTests`, `GhostTests` |
| | Redrawn characters, Host gold and Guest green | `fce99ff`, `0e62620`, `2ed7507` | Artist | Gameplay Programmer: pass, and it compiled in a trial merge. Art Director and the user's yes: **open** | `SpiritLookTests`, `SpiritFigureTests` |
| | The Bell, its warnings and the room | **Open** | Artist | **Open** | **Open** |
| 2 | Early attack and dash still count | `846b44d` | Gameplay Programmer | Lead Programmer: returned with one fault, jump and dash before landing. Fixed in `33cf3a8`: pass | `CombatControlsTests`, `MovementTests` |
| | Jump and dash together | `33cf3a8` | Gameplay Programmer | Lead Programmer: pass. QA then found faults, fixed in the next row | `MovementTests` |
| | Fixes after QA | `931b492`, `542817e` | Gameplay Programmer | Producer: pass | `MovementTests`, `CombatControlsTests` |
| 3 | One swing hurts the Bell or the Clapper | `3d432ac` | Gameplay Programmer | Producer: pass. Game Designer: pass (`6eb11c6`) | `BellArenaTests`, `BellFightTests`, `BellSoloTests` |
| 4 | Camera shake with an off switch | `3d432ac`, `97e7112` | Gameplay Programmer, Lead Programmer | Producer: pass | `BellShakeTests`, `CameraTests`, `GameOptionsTests` |
| | Sparks, dust, jolt of the Bell | **Open** | Artist | **Open** | **Open** |
| 5 | Health display, boss bar, prompts | **Open:** written in `f56b6ba`, not merged | UI/UX | **Open:** waiting for the Lead Programmer | **Open** |
| 6 | Pause menu, controls, settings | `97e7112`, `388d682` | Lead Programmer | Producer: pass, with one open fault: Controls page too wide for a 4:3 window | `MenuTests`, `GameOptionsTests` |
| 7 | Music and ten sounds | **Open** | Sound Composer | **Open** | **Open** |
| 8 | Facts after a loss | `3d432ac` | Gameplay Programmer | Producer: pass | `BellLossTests`, `BellSnareTests`, `FriendTetherSupportTests` |
| | The line on screen | **Open:** written in `f56b6ba`, not merged | UI/UX | **Open:** waiting for the Lead Programmer | **Open** |

**Extra fix:** a Guest's heal asked for just before a hit, `bb25d9e`. Made by the Gameplay Programmer. Producer: pass. Test: `HurtAndHealTests`.

## What is new between the two PCs

| What | Commit | Read line by line |
|---|---|---|
| New message `ShowLoss` | `3d432ac` | Producer: pass on the commit |
| `StartHealOnHost` and `ShowHurt` each send one more number | `bb25d9e` | Producer: pass on the commit |
| `SpareOnOwnersScreen` removed | `3d432ac` | Producer: pass on the commit |
| New shared value `healShown`, so a friend sees a heal | `b305cbc` | **Open:** the Gameplay Programmer is reading it |

## Every changed rule since `226fa4a`, and its test

All tests are **written, not run**.

| Rule | Test |
|---|---|
| **Controls** | |
| An attack pressed up to 0.15 s early still swings; much earlier does not | `CombatControlsTests.APressJustBeforeTheBladeIsReadySwingsAndAMuchEarlierOneDoesNot` |
| A second early press does not lose the first | `CombatControlsTests.ASecondEarlyPressDoesNotLoseTheOneMadeDuringTheHitPause` |
| The newest early press chooses the direction | **None** |
| An early down swing becomes a forward swing after landing | **None** |
| A dash pressed up to 0.12 s early still happens | `MovementTests.ADashPressedALittleEarlyHappensAsSoonAsItCan` |
| Jump and dash together both happen, above a Slam's wave | `MovementTests.JumpAndDashPressedTogetherOnTheGroundBothHappen`, `...JustBeforeLandingBothHappen`, `ADashPressedRightAfterAJumpAlsoClearsAWave` |
| An early dash is dropped by a heal or when other code takes control | `CombatControlsTests.AnEarlyDashIsForgottenWhenAHealStarts`, `...WhenOtherCodeTakesControl` |
| An early dash is dropped by a restart | `RestartTests.ButtonsPressedDuringTheFadeDoNothingWhenControlComesBack` (an older test) |
| A heal also drops an early jump | **None** |
| **Healing** | |
| A heal asked for just before the Host's hit never starts, and the next one works | `HurtAndHealTests.AHealAskedForJustBeforeTheHostHurtsThemNeverStartsAndTheNextOneWorks` |
| A friend sees a heal, and sees it stop | `SpiritFigureTests.AFriendSeesAHealAndSeesItStopWhenAHitCancelsIt` |
| **One swing** | |
| Touching both hurts only the Clapper and gives one Light | `BellArenaTests.OneSwingHurtsTheClapperOrTheBellAndTheHostCountsOnlyOne` |
| Touching the Bell first, then the Clapper, hurts only the Bell | **Partly:** the same test checks the Host's count, not a swing that really touches both in turn |
| The swing that breaks the Clapper does not hurt the Bell | `BellArenaTests.TheSwingThatBreaksTheClapperDoesNotHurtTheBell`, `BellFightTests` |
| The swing that starts the fight hurts nothing (built in a new way) | `BellArenaTests.TheSwingThatStartsTheFightDoesNotHurtTheBell` |
| **After a loss** | |
| Every PC is told once how close it was | `BellLossTests.BothAreToldHowCloseItWas...` |
| Snare frees come first, then revivals, then Light | `BellLossTests`: frees before the rest, revival before Light |
| Freeing by Tether, and passed Light, are counted | `BellSnareTests.ATapOnTheHeldPlayerFreesThemAtOnce`, `FriendTetherSupportTests` |
| The count starts again with each fight | `BellLossTests.BothAreToldHowCloseItWas...` |
| Beating the boss with the last breath is no loss | `BellLossTests.BeatingTheBossWithTheLastBreathIsNoLoss` |
| A loss alone, during the Clapper's pause, or when the last standing player leaves | **None** |
| **Camera shake** | |
| Only a Slam landing, the Clapper breaking and the final blow shake it | `BellShakeTests.OnlyASlamLandingTheClapperBreakingAndTheFinalBlowShake` |
| It stays in the room, ends, and a weak shake does not lengthen a strong one | `CameraTests.AShakeMovesTheViewNeverLeavesTheRoomAndEnds` |
| The off switch works | `CameraTests.APlayerCanTurnTheShakeOff` |
| Somebody who joins after a landing sees no late shake | **None** |
| **Menus and settings** | |
| Settings are kept, stay between 0 and 10, and tell the game once | `GameOptionsTests` (4 tests) |
| Controls and Settings work with a controller; B goes back one step | `MenuTests.ControllerAloneCanReadTheControlsAndChangeSettingsWhilePaused` |
| Settings open from the start screen, and an invitation closes them | `MenuTests.SettingsOpenFromTheStartScreenAndAnInvitationClosesThem` |
| Invite shows only to a Host whose copy can use Steam | **Partly:** `MenuTests` covers with and without Steam, not a copy that has Steam while it is closed |
| Clicking the left or right half changes a setting | **None** |
| **The look** | |
| Each player is drawn, moves and swings the same on both screens | `SpiritFigureTests` (4 tests) |
| A hit holds the whole figure still | `SpiritFigureTests.AHitHoldsTheWholeFigureStillWhileTheLanternSpiritMovesOn` |
| A hit turns every part of the figure white | **Partly:** older tests count flashes, none looks at the figure |
| The Host is gold and the Guest green on both screens, also as Ghosts. An arrow marks your own | `SpiritLookTests`, `GhostTests`, `SpiritFigureTests` |
| After a swing, a dash or a run the other way turns the figure round | **Partly:** `SpiritFigureTests.ADashRightAfterASwingFacesTheWayItDashes` covers the dash, not the run |
| The revive bar is above the arrow | `ReviveTests` |
| The thread joins at the flame | **Partly:** `TetherTests` checks the start on a hook, not the end on a friend |
| **The zip** | |
| `PLAY-ME.txt` uses the same controls list as the menu | **Partly:** no automatic test. The Assistant Producer ran that part of `tools/build.py` by itself: all 13 rows came out |
