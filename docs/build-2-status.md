# Build 2: status and proof

Kept by the Assistant Producer for [the goal](goal.md). Checked on 2026-12-23 at commit `01c7417` on `next-playtest`. **That is not the final commit, so every check is repeated at the end.**

- **Open** means there is no proof yet.
- **Nothing here has run in Unity.** For reviews, "pass" means passed by reading only.
- Every commit has the same author name in Git, so who made and who reviewed each piece comes from the Producer.

## The goal, line by line

| # | Must be true | Now | Proof so far |
|---|---|---|---|
| 1 | All eight pieces on `next-playtest` | **Open** | Pieces 2, 3, 6 and 7 are there. Pieces 1, 4 and 8 are there in part. 5 is not |
| 2 | A fresh clone passes `tools/check.py` | **Open** | A fresh clone passed at `f3b2de9`. The script has passed its review. A fresh clone of the final commit must pass too. See below |
| 3 | Every piece reviewed by another role, new online messages read line by line | **Open** | See the next two tables |
| 4 | QA read the final commit, 0 serious bugs | **Open** | No final commit yet |
| 5 | Art Director passed every picture, danger colours checked | **Open** | No verdict on the pictures in the game's files |
| 6 | Every changed rule has a test | **Open** | 39 of 46 rules covered, 7 partly, none without a test |
| 7 | Old zip opens, fingerprint written down, `first-playable` unchanged | **Proven for `1544175`** | See below |
| 8 | `next-build.md` is exact and the Lead Programmer agrees | **Open** | The Lead Programmer's corrections are in. Their yes to the final sheet is open |

**Line 2.** The Lead Programmer ran `tools/check.py` in a fresh GitHub clone at `f3b2de9`, with a `game/Library` borrowed from another copy: all 7 checks passed, exit 0. Without a Library, three checks say NOT CHECKED and it ends with exit 1, as it should. It also passed in working copies at `b59ecd9` (Producer) and `086bb43` (Assistant Producer).

- **Review of the script by the Assistant Producer: pass at `6e640af`.** `c2372c8` was returned with one fault: a file cut in half or filled with zeros could pass. It now reads pictures and sounds to the end and refuses zeros in text files.
- **How that was tried:** every tracked file was damaged in memory in several ways. Every damaged picture was caught, and so was every cut sound and every text file with zeros. No good file was refused.
- **What it still cannot see:** a text file cut short without zeros, unless another check trips over it, and zeros inside a sound. Git shows both as a change, so its first line must not say `WITH UNCOMMITTED CHANGES`. Damage to a sound that was already committed stays hidden.
- It passed again at `01c7417` in a working copy: 132 code files with 0 errors, 541 references, 63 binary and 500 text files.
- The rest does what line 2 asks. "ID" means the GUID in each `.meta` file.
- It lists 9 load paths it cannot check. The four for drawn pictures were checked by hand: the files are there. `SoundFileTests` covers the two for sound.
- All 44 pictures were also read to the end by hand at `086bb43`: none is damaged.
- `tools/check_test.py` broke 33 things one at a time, and all 33 were caught: run by the Lead Programmer.

**Line 7.** The zip is `game/Builds/ProjectLantern-2026-12-23-226fa4a.zip`, 41,580,099 bytes.

- SHA-256, worked out again by the Assistant Producer: `648518919026ef2c74512933374aef73e96370e7323ba6c2f2068303c427e2b8`
- It opens without errors: checked by the Producer.
- `git diff 226fa4a 1544175 -- game tools` shows nothing. Repeat this if `first-playable` moves.

## The eight pieces

| # | Piece | Commit on `next-playtest` | Made by | Reviewed by, verdict | Tests written |
|---|---|---|---|---|---|
| 1 | First drawn figures | `011227d` | Artist | Producer: returned with one fault, the arrow over the revive bar. Fixed in `b305cbc`: pass | `SpiritFigureTests`, `SpiritLookTests`, `GhostTests`, `ReviveTests`, `TetherTests` |
| | The Ghost, and a friend sees a heal | `b305cbc` | Artist | QA: one fault, a backwards dash, fixed in `fce99ff`. Gameplay Programmer: pass on `healShown` | `SpiritFigureTests`, `GhostTests` |
| | Redrawn characters, Host gold and Guest green | `fce99ff`, `0e62620`, `2ed7507` | Artist | Gameplay Programmer: pass, and it compiled in a trial merge. Art Director and the user's yes: **open** | `SpiritLookTests`, `SpiritFigureTests` |
| | The Bell, its warnings and the room | **Open:** the Bell is drawn in `1735932`, not merged | Artist | Gameplay Programmer: returned the Bell with three drawing faults, none serious, round 1 of 2 | **Open** |
| 2 | Early attack and dash still count | `846b44d` | Gameplay Programmer | Lead Programmer: returned with one fault, jump and dash before landing. Fixed in `33cf3a8`: pass | `CombatControlsTests`, `MovementTests` |
| | Jump and dash together | `33cf3a8` | Gameplay Programmer | Lead Programmer: pass. QA then found faults, fixed in the next row | `MovementTests` |
| | Fixes after QA | `931b492`, `542817e` | Gameplay Programmer | Producer: pass | `MovementTests`, `CombatControlsTests` |
| 3 | One swing hurts the Bell or the Clapper | `3d432ac` | Gameplay Programmer | Producer: pass. Game Designer: pass (`6eb11c6`) | `BellSwingTests`, `BellArenaTests`, `BellFightTests`, `BellSoloTests` |
| 4 | Camera shake with an off switch | `3d432ac`, `97e7112` | Gameplay Programmer, Lead Programmer | Producer: pass | `BellShakeTests`, `CameraTests`, `GameOptionsTests` |
| | Sparks, dust, jolt of the Bell | **Open** | Artist | **Open** | **Open** |
| 5 | Health display, boss bar, prompts | **Open:** written in `f56b6ba` and `7896fc2`, not merged | UI/UX | Lead Programmer: returned with one fault, 4:3 windows. Fixed in `7896fc2`. Producer and Lead Programmer: pass. Waits for the drawn Bell | **Open** |
| 6 | Pause menu, controls, settings | `97e7112`, `388d682` | Lead Programmer | Producer: pass, with one fault, the Controls page in a 4:3 window. Fixed in the next row | `MenuTests`, `GameOptionsTests` |
| | Menus that fit any window | `c2372c8`, `6e640af` | Lead Programmer | Producer: pass. Gameplay Programmer: pass on the tests | `MenuTests` |
| 7 | Music and ten sounds | `88d569a`, `6214ed5` | Sound Composer | QA: pass both times, 0 serious. One small fault: a loop in `GameSoundTests` that could wait forever. The Sound Composer will fix it | `GameSoundTests`, `SoundFileTests`, `PlayerSoundTests`, `TetherSoundTests` |
| 8 | Facts after a loss | `3d432ac` | Gameplay Programmer | Producer: pass | `BellLossTests`, `BellSnareTests`, `FriendTetherSupportTests` |
| | The line on screen | **Open:** written in `f56b6ba` and `7896fc2`, not merged | UI/UX | Lead Programmer: returned with one fault, 4:3 windows. Fixed in `7896fc2`. Producer and Lead Programmer: pass. Waits for the drawn Bell | **Open** |

**Extra fix:** a Guest's heal asked for just before a hit, `bb25d9e`. Made by the Gameplay Programmer. Producer: pass. Test: `HurtAndHealTests`.

**Extra fix:** a hit the Host refuses still cancels the heal, `2f597ab`. Made by the Gameplay Programmer. Producer: pass, read line by line. Test: `HurtAndHealTests`.

**Tests only:** `1c7114e` and `0a0d4d9`, by the Gameplay Programmer. Assistant Producer: pass, by reading them against the game's code and numbers.

- All 11 tests check the rule in their name. Ten of them would fail if that rule broke.
- One note, not a fault: `SomebodyWhoJoinsAfterASlamHasLandedSeesNoLateShake` would probably still pass if the time limit in `BellShake` were removed. The Bell seems to reach a newcomer before their camera has a player to follow, so nothing could shake yet. What the player sees is right either way.

## What is new between the two PCs

| What | Commit | Read line by line |
|---|---|---|
| New message `ShowLoss` | `3d432ac` | Producer: pass on the commit |
| `StartHealOnHost` and `ShowHurt` each send one more number | `bb25d9e` | Producer: pass on the commit |
| `SpareOnOwnersScreen` removed | `3d432ac` | Producer: pass on the commit |
| New shared value `healShown`, so a friend sees a heal | `b305cbc` | Gameplay Programmer: pass |

## Every changed rule since `226fa4a`, and its test

All tests are **written, not run**, except the last one.

| Rule | Test |
|---|---|
| **Controls** | |
| An attack pressed up to 0.15 s early still swings; much earlier does not | `CombatControlsTests.APressJustBeforeTheBladeIsReadySwingsAndAMuchEarlierOneDoesNot` |
| A second early press does not lose the first | `CombatControlsTests.ASecondEarlyPressDoesNotLoseTheOneMadeDuringTheHitPause` |
| The newest early press chooses the direction | `CombatControlsTests.TheNewestOfTwoEarlyPressesChoosesTheDirection` |
| An early down swing becomes a forward swing after landing | `CombatControlsTests.AnEarlyDownSwingSwingsForwardIfThePlayerHasLandedMeanwhile` |
| A dash pressed up to 0.12 s early still happens | `MovementTests.ADashPressedALittleEarlyHappensAsSoonAsItCan` |
| Jump and dash together both happen, above a Slam's wave | `MovementTests.JumpAndDashPressedTogetherOnTheGroundBothHappen`, `...JustBeforeLandingBothHappen`, `ADashPressedRightAfterAJumpAlsoClearsAWave` |
| An early dash is dropped by a heal or when other code takes control | `CombatControlsTests.AnEarlyDashIsForgottenWhenAHealStarts`, `...WhenOtherCodeTakesControl` |
| An early dash is dropped by a restart | `RestartTests.ButtonsPressedDuringTheFadeDoNothingWhenControlComesBack` (an older test) |
| A heal also drops an early jump | `CombatControlsTests.AnEarlyJumpIsForgottenWhenAHealStarts` |
| **Healing** | |
| A heal asked for just before the Host's hit never starts, and the next one works | `HurtAndHealTests.AHealAskedForJustBeforeTheHostHurtsThemNeverStartsAndTheNextOneWorks` |
| A hit the Host refuses still cancels the heal on both sides | `HurtAndHealTests.AHitThatNoLongerCountsStillCancelsTheHealOnBothSides` |
| A friend sees a heal, and sees it stop | `SpiritFigureTests.AFriendSeesAHealAndSeesItStopWhenAHitCancelsIt` |
| **One swing** | |
| Touching both hurts only the Clapper and gives one Light | `BellArenaTests.OneSwingHurtsTheClapperOrTheBellAndTheHostCountsOnlyOne` |
| Touching one first and the other later hurts only the first | `BellSwingTests.ASwingThatMeetsTheOtherOneLaterHurtsOnlyTheFirst` |
| The swing that breaks the Clapper does not hurt the Bell | `BellArenaTests.TheSwingThatBreaksTheClapperDoesNotHurtTheBell`, `BellFightTests` |
| The swing that starts the fight hurts nothing (built in a new way) | `BellArenaTests.TheSwingThatStartsTheFightDoesNotHurtTheBell` |
| **After a loss** | |
| Every PC is told once how close it was | `BellLossTests.BothAreToldHowCloseItWas...` |
| Snare frees come first, then revivals, then Light | `BellLossTests`: frees before the rest, revival before Light |
| Freeing by Tether, and passed Light, are counted | `BellSnareTests.ATapOnTheHeldPlayerFreesThemAtOnce`, `FriendTetherSupportTests` |
| The count starts again with each fight | `BellLossTests.BothAreToldHowCloseItWas...` |
| Beating the boss with the last breath is no loss | `BellLossTests.BeatingTheBossWithTheLastBreathIsNoLoss` |
| A loss alone, during the Clapper's pause, or when the last standing player leaves | `BellLossTests.ALonePlayerIsTold...`, `FallingDuringTheClappersPause...`, `WhenTheLastOneStandingLeaves...` |
| **Camera shake** | |
| Only a Slam landing, the Clapper breaking and the final blow shake it | `BellShakeTests.OnlyASlamLandingTheClapperBreakingAndTheFinalBlowShake` |
| It stays in the room, ends, and a weak shake does not lengthen a strong one | `CameraTests.AShakeMovesTheViewNeverLeavesTheRoomAndEnds` |
| The off switch works | `CameraTests.APlayerCanTurnTheShakeOff` |
| Somebody who joins after a landing sees no late shake | **Partly:** `BellShakeTests.SomebodyWhoJoinsAfterASlamHasLandedSeesNoLateShake` checks what they see, but probably not the time limit itself |
| **Menus and settings** | |
| Settings are kept, stay between 0 and 10, and tell the game once | `GameOptionsTests` (4 tests) |
| Controls and Settings work with a controller; B goes back one step | `MenuTests.ControllerAloneCanReadTheControlsAndChangeSettingsWhilePaused` |
| Settings open from the start screen, and an invitation closes them | `MenuTests.SettingsOpenFromTheStartScreenAndAnInvitationClosesThem` |
| Invite shows only to a Host whose copy can use Steam | **Partly:** `MenuTests` covers with and without Steam, not a copy that has Steam while it is closed |
| Every menu fits a window of any shape | **Partly:** `MenuTests.EveryMenuFitsInAWindowOfAnyShape` measures the boxes, not whether the words fit in them |
| Clicking the left or right half changes a setting | `MenuTests.ClickingTheLeftOrRightHalfOfASettingChangesIt` |
| **Sound** | |
| Each attack, hit and revival is heard once, on both screens | `GameSoundTests.EachAttackIsHeardOnceOnBothScreens`, `PlayerSoundTests` (4 tests) |
| A cut attack, a beaten Bell and a lost fight fall quiet | `GameSoundTests.AnAttackCutShortNeverLands`, `AnAttackStillGoingOnAGuestIsNotHeard...`, `TheBellFallsQuietWhenNobodyStands` |
| The music follows the fight, and its layers play in step | `GameSoundTests.TheMusicFollowsTheFightAndFallsSilentAroundTheHour`, `TheLayersPlayInStep` |
| Music and Effects levels work at once | `GameSoundTests.BothVolumesObeyTheSettingsAtOnce` |
| Only the friend hears a thread take hold, once | `TetherSoundTests.OnlyTheFriendHearsTheThreadTakeHoldAndOnce` |
| Music plays on the start screen | **Partly:** `SoundFileTests` checks that the file exists, not that it plays |
| **The look** | |
| Each player is drawn, moves and swings the same on both screens | `SpiritFigureTests` (4 tests) |
| A hit holds the whole figure still | `SpiritFigureTests.AHitHoldsTheWholeFigureStillWhileTheLanternSpiritMovesOn` |
| A hit turns every part of the figure white | **Partly:** older tests count flashes, none looks at the figure |
| The Host is gold and the Guest green on both screens, also as Ghosts. An arrow marks your own | `SpiritLookTests`, `GhostTests`, `SpiritFigureTests` |
| After a swing, a dash or a run the other way turns the figure round | **Partly:** `SpiritFigureTests.ADashRightAfterASwingFacesTheWayItDashes` covers the dash, not the run |
| The revive bar is above the arrow | `ReviveTests` |
| The thread joins at the flame | **Partly:** `TetherTests` checks the start on a hook, not the end on a friend |
| **The zip** | |
| `PLAY-ME.txt` uses the same controls list as the menu | `tools/check.py`, the `playme` check. This one has run: 13 controls |
