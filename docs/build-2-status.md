# Build 2: status and proof

Kept by the Assistant Producer for [the goal](goal.md) and for issue #13.

- **It has run.** On 2026-12-23, from 18:20 to 18:57, all tests ran in Unity at `b4627e8`: 478 tests, 477 passed, 0 failed, 1 skipped on purpose (real Steam). The PC did not crash. Merged into `next-playtest` as `23254a8`.
- **Checked again by the Assistant Producer in the result file:** every test named in the table of rules below is in it and passed.
- **Not shown by it:** the game's looks (the run had no graphics), its sound and feel, a build, and real Steam.
- Reviews from before the run were made by reading only. Every commit has the same author name in Git, so who made and who reviewed each piece comes from the Producer.

## Steps 1 and 2: which tickets are merged, and what each still waits for

Looked through on 2026-12-25, 20:00, for #38 to #91. **"Merged" means the rules without Unity.** Nothing of it has run in the game, so nearly every ticket stays open for the same reason: its Unity part. That is said here once and not in thirty comments.

| Ticket | Rules | What is left |
|---|---|---|
| [#38](https://github.com/edisonmalasan/project-lantern/issues/38) run and dash in a World of Blocks | merged | Joining it to the game. **The first one when Unity can run;** all others of step 1 follow it |
| #39 joining late, #40 the thread on Blocks, #41 digging, #42 saving, #43 light, #44 the bag, #45 crafting, #46 a World from a seed, #47 falling | merged | Unity |
| #48 and #52 the first six Mobs, #50 Old Hush, #49, #53, #54, #56 the first weapons and the Kettle | merged | Unity |
| #51 finds, #55 find each other, #59 things in the World, #60 the view behind, #62 enough for four | merged | Unity |
| #61, #63 what Host and Guest tell each other | merged | Unity: a real connection |
| #66 lands, #67 the Bright and the Dim, #68 attacks for any Mob, #69 the Gulp | merged | Unity |
| #71 the Dandelion Owlet | merged on 2026-12-25, 15:45 | Unity |
| #72, #81 the Meadow and side-land Blocks/plants | merged (`50bbb6a1`, with #73 closed) | Unity (ice sliding, pictures, sounds) |
| #74 Great-Uncle Gulp | his fight, his gifts and all four weapons are merged (`Messages.Version` 28) | Three small weapon pieces listed on #74 and Unity |
| #75 falling sand and rubble | slices 1 and 2 merged | Slice 3, the message for the picture. Then Unity |
| **#80 Old Hush's three weapons** | **only the *Sleepy Bells* are merged; *Bell Pull* in work (`feat/bell-pull`)** | ***Under Glass* and the new cards he offers.** The ticket stays open |
| #85 the Whitewood's Mobs | Seven Coats, Still Coming (`v30`), Nine Breaths (`v31`) and Summer Beetle (`v32`) merged; clear-ice thawing counted (`count/ice` `51769976561`: 9 of 9 noticed) | Frost Gulp (`count/frost` `51775102082` queued) and Umbrella Bat (`feat/whitewood-bat-groups`, rules green). Then Unity |
| #86 the Reel | **merged and closed** (`b8567501`, `Messages.Version` 33, with `feat/brow-plate` `a0cf8226`) | Unity (flight and pictures) |
| #87 the Singing Dunes' Mobs | in work: Sand Gulp and Loose End (`check/loose-end-all` `51772137995` running); Nobody's Tracks (`check/tracks-two` `51779767338`: **2 of 2 noticed**, `check/tracks-all` queued); Kind Shade (`feat/kind-shade` `0db12976`, **QA PASS** pending `51781237408`, `check/kind-shade-all` `7cce83be` ready with 74 breaks); Pantomime Camel in work | Finish counts and remaining Dunes Mobs. Then Unity |
| [#88](https://github.com/edisonmalasan/project-lantern/issues/88) faces saved and sent (step 1) | in work (`feat/faces`) | Review, count and merge. Then Unity |
| [#89](https://github.com/edisonmalasan/project-lantern/issues/89) back walls and the hammer (2C) | counted (`feat/back-walls` `51771422096`: **29 of 29 noticed**; `check/walls-older` `51771448520`: **7 of 7 noticed**; `feat/back-walls-2` `51777410660` queued) | Finish `feat/back-walls-2` count and merge ([spec](sandbox/ticket-back-walls.md)). Then Unity |
| [#90](https://github.com/edisonmalasan/project-lantern/issues/90) a room that counts (2F) | in work (`feat/rooms-2` `918f6c2d`: **QA PASS**; `feat/rooms-3` `c3c1f081`: rules green, awaiting review) | Review slice 3, count and merge ([spec](sandbox/ticket-rooms.md)). Then Unity |
| [#91](https://github.com/edisonmalasan/project-lantern/issues/91) what the lands give, seven weapons and finds (2j) | in work (slice 0 `feat/thread-moves` fix running `51781420066`; `feat/icicle` running `51781447744`) | Finish slices, review, count and merge ([spec](sandbox/ticket-land-weapons.md)). Then Unity |
| #36, #57 | – | Unity only |

**Closed on 2026-12-25,** because they are for rules only and say themselves that Unity is no part of them: #70 (Hill Ram, Crowcoat, Chimney Mole), #73 (five lands side by side, `50bbb6a1`), #77 (Rest potion), #78 (Porch Light), #79 (Big Spark), #82 (Burning), #83 (taking from the World), #84 (Button Mice, `93f5f04f`), #86 (the Reel, `b8567501`). **Their pictures, sounds and keys are still to be made** and have no ticket of their own; they are to be opened when the Unity work is cut into tickets.

## The first run in Unity

By the Lead Programmer on the branch `test/first-run`, from 16:24. Every test class ran on its own first, then all of them together.

**Three faults in the game, found and fixed.** None would have stopped a player:

| Fault | What it was | Fixed in |
|---|---|---|
| Sparks and the thread | They used pictures that had gone with their scene. A player could not meet it, but 13 of 16 menu tests failed on it | `cfda2f5` |
| Your own landing raised no dust | The fall speed was forgotten one step before the landing was seen. Picture only | `63a7aae` |
| A friend's landing raised no dust in 13 of 120 | On a bad connection, when their last move was lost. Since the fix, 120 of 120 on both screens. Picture only | `0b987fb` |

**Faults in tests, not in the game:** some looked too early, or before the players' places had arrived. Fixed in `edcdd74`, `76997ff`, `c454009`, `167a859`, `8f91b55`, `cf374c2` and `b4627e8`. The menu tests also clean up better after a failure (`f6038f7`, `00148c0`, `18e880f`).

**A fresh clone of `next-playtest`** at `037f947` passed `tools/check.py`: all 7 checks, exit 0, 153 code files with 0 errors, 602 references, 97 binary and 602 text files. The game in it is the same as at `b4627e8`. Made by the Assistant Producer after the run.

**Still open for issue #13:**

- A review of every repair by somebody who did not make it, which also checks that no test was made easier to pass.
- QA and the Lead Programmer read everything that changed since `436032b`.
- A build, played by a Host and a Guest, with screenshots for the Art Director.

## The goal, line by line

This is the proof for `436032b`, the candidate **before** it ran. It is kept as it was.

| # | Must be true | Now | Proof so far |
|---|---|---|---|
| 1 | All eight pieces on `next-playtest` | **Met** | All there and pushed at `436032b`. See the table of pieces |
| 2 | A fresh clone passes `tools/check.py` | **Met** | A new clone from GitHub at `436032b`: all 7 checks passed, exit 0. The whole output is in [build-2-check.txt](build-2-check.txt) |
| 3 | Every piece reviewed by another role, new online messages read line by line | **Met** | See the next two tables. The Lead Programmer passed `436032b` as a whole |
| 4 | QA read the final commit, 0 serious bugs | **Met** | **QA: 0 serious bugs at `436032b`.** QA read the whole game at `2f571da`, then every difference up to `413048a`, `bc02613` and `436032b`. The Lead Programmer: also 0 serious at `436032b`. Smaller faults and what only a run can show are listed below |
| 5 | Art Director passed every picture, danger colours checked | **Met** | All 14 game pictures and the colours pass, the new Ghost too. See below |
| 6 | Every changed rule has a test | **Met** | 65 of 75 rules covered, 10 partly, none without a test. Partly counts if this sheet says what is left and `next-build.md` has a hand check or a run for it (Producer) |
| 7 | Old zip opens, fingerprint written down, `first-playable` unchanged | **Met** | Repeated on 2026-12-23 for `first-playable` at `1544175`. See below |
| 8 | `next-build.md` is exact and the Lead Programmer agrees | **Met** | The Lead Programmer agrees to the sheet at `436032b`, and again at `de4a1d1` with its last two lines. Since then only the note on who has checked the Districts changed |

**Line 2.** The proof is the fresh clone of `436032b`, made by the Assistant Producer with a `game/Library` borrowed from another copy: 153 code files with 0 errors, 589 references, 97 binary and 580 text files. In the same clone `check-colours.mjs` passed with 118 parts, and `check-csharp.mjs` found no difference over 0.1. Earlier, the Lead Programmer ran `tools/check.py` in a fresh GitHub clone at `f3b2de9`, with a `game/Library` borrowed from another copy: all 7 checks passed, exit 0. Without a Library, three checks say NOT CHECKED and it ends with exit 1, as it should. It also passed in working copies at `b59ecd9` (Producer) and `086bb43` (Assistant Producer).

- **Review of the script by the Assistant Producer: pass at `6e640af`.** `c2372c8` was returned with one fault: a file cut in half or filled with zeros could pass. It now reads pictures and sounds to the end and refuses zeros in text files.
- **How that was tried:** every tracked file was damaged in memory in several ways. Every damaged picture was caught, and so was every cut sound and every text file with zeros. No good file was refused.
- **What it still cannot see:** a text file cut short without zeros, unless another check trips over it, and zeros inside a sound. Git shows both as a change, so its first line must not say `WITH UNCOMMITTED CHANGES`. Damage to a sound that was already committed stays hidden.
- It passed again in working copies at `4c7bb38` (Producer), `4e70027`, `2f571da`, `3c66dd9`, `413048a`, `bc02613` and `c55986d` (Assistant Producer). At `c55986d`: 153 code files with 0 errors, 589 references, 96 binary and 580 text files.
- The rest does what line 2 asks. "ID" means the GUID in each `.meta` file.
- It lists 14 load paths it cannot check, because their names are put together while playing. `SoundFileTests` covers the two for sound.
- All 44 pictures were also read to the end by hand at `086bb43`: none is damaged.
- `tools/check_test.py` broke 33 things one at a time, and all 33 were caught: run by the Lead Programmer.

**Line 5.** The Art Director's verdicts, as told by the Producer:

- **Pass:** `game-bell`, `slam`, `sweep`, `toll`, `weak-point`, `bell-ends`, `what-hurts`, `game-snare`, `game-snare-near`, both `game-swing` pictures, `hud`, `four`, and Wick's new colours, at `2f571da`.
- **Pass at `bc02613`:** all 13 game pictures with the room, sparks, thread and new fall, `game-what-hurts`, `flame-wick` and `lamp-wick`. The first fall was returned, because the coat panels swung up like planks. It was redrawn in `3d0457e`.
- **The Ghost** was returned, because it nearly disappeared in the new room. It is brighter since `3ab10b6`, and `game-ghost.png` passes.
- **Colour check:** `check-colours.mjs` now reads the painted pixels. All 100 parts passed at `2f571da`, run by the Producer and by the Assistant Producer, and all 118 at `413048a`, run by the Assistant Producer. The Art Director's own check of the pixels also passes. The check also says that for some colour-blind players only shape and edge tell parts of the characters from a danger, for example 56% of a flame. The Art Director accepts this for this build, with a rule: **no new danger may rely on colour alone**. Wick's lamp was too near the Snare's orange, and has new colours since `32cc029`.
- **The Art Director's own pixel check** at `bc02613`: 0.0% danger colours on every part that is not an attack. The closest is Wick's lamp in the health display, at 8.9, where 8 is the limit.
- **What this cannot show:** the pictures come from the game's drawing code outside Unity. The Art Director wants real screenshots from the first run.

**The Ghost's mist** is the one thing drawn stronger in the last game commit, so the Lead Programmer and QA checked that it hides no danger. The Lead Programmer's first reason used a wrong number (0.2 strong). The Producer read the pixels, and the Lead Programmer judged it again:

- The mist is solid (0.99) in its middle, half strong at a fifth of the way out, 0 at the edge. More than half solid: about 0.26 wide and 0.34 high.
- **Pass, by calculation.** A Ghost cannot sink into the floor, so the middle of the mist stays above a Slam's wave and covers at most 0.34 of its strength. Of the stretch of a Toll ring behind a Ghost, about a tenth is more than half hidden, for about 0.1 seconds. A standing friend hides more.
- **Check this again** if a Ghost may ever sink into the floor, if the mist is made larger, stronger or lower, or if a new danger is as small as 0.3 units.

**Line 7.** The zip is `game/Builds/ProjectLantern-2026-12-23-226fa4a.zip`, 41,580,099 bytes.

- SHA-256, worked out again by the Assistant Producer: `648518919026ef2c74512933374aef73e96370e7323ba6c2f2068303c427e2b8`
- It opens without errors, and all 214 files in it read whole: checked by the Producer, and again by the Assistant Producer.
- `git diff 226fa4a origin/first-playable -- game tools` shows nothing, with `first-playable` at `1544175`. Repeat this if it moves.

## The eight pieces

| # | Piece | Commit on `next-playtest` | Made by | Reviewed by, verdict | Tests written |
|---|---|---|---|---|---|
| 1 | First drawn figures | `011227d` | Artist | Producer: returned with one fault, the arrow over the revive bar. Fixed in `b305cbc`: pass | `SpiritFigureTests`, `SpiritLookTests`, `GhostTests`, `ReviveTests`, `TetherTests` |
| | The Ghost, and a friend sees a heal | `b305cbc` | Artist | QA: one fault, a backwards dash, fixed in `fce99ff`. Gameplay Programmer: pass on `healShown` | `SpiritFigureTests`, `GhostTests` |
| | Redrawn characters, Host gold and Guest green | `fce99ff`, `0e62620`, `2ed7507` | Artist | Gameplay Programmer: pass, and it compiled in a trial merge. Art Director: Wick's lamp returned, too near the Snare's orange. New colours in `32cc029`: pass. The fall in `game-moves` returned; new one in `3d0457e`: pass. The look: the user left the decision to the Producer on 2026-12-23, who accepted it for this candidate. Whether it joins `first-playable` is now the Producer's decision | `SpiritLookTests`, `SpiritFigureTests` |
| | The Bell and its warnings | `1735932`, `62a759e`, `074952a` | Artist | Gameplay Programmer: returned with three drawing faults, fixed in `62a759e`: pass in round 2. Art Director: pass | `BellAttackTests`, `BellArenaTests`, `BellClapperTests`, `PictureSheetTests` |
| | The room | `dc34386` | Artist | Producer, Lead Programmer and Art Director: pass | `BellRoomShapeTests` |
| 2 | Early attack and dash still count | `846b44d` | Gameplay Programmer | Lead Programmer: returned with one fault, jump and dash before landing. Fixed in `33cf3a8`: pass | `CombatControlsTests`, `MovementTests` |
| | Jump and dash together | `33cf3a8` | Gameplay Programmer | Lead Programmer: pass. QA then found faults, fixed in the next row | `MovementTests` |
| | Fixes after QA | `931b492`, `542817e` | Gameplay Programmer | Producer: pass | `MovementTests`, `CombatControlsTests` |
| 3 | One swing hurts the Bell or the Clapper | `3d432ac` | Gameplay Programmer | Producer: pass. Game Designer: pass (`6eb11c6`) | `BellSwingTests`, `BellArenaTests`, `BellFightTests`, `BellSoloTests` |
| 4 | Camera shake with an off switch | `3d432ac`, `97e7112` | Gameplay Programmer, Lead Programmer | Producer: pass | `BellShakeTests`, `CameraTests`, `GameOptionsTests` |
| | Jolt of the Bell when hit | `1735932` | Artist | As the Bell above | `BellArenaTests` |
| | Sparks, dust and thread | `88f5e96`, `b26bc4c` | Artist | Producer: pass on the code. Assistant Producer: pass on the tests. Lead Programmer and Art Director: pass | `SparksTests`, `SpiritFigureTests`, `GameSoundTests` |
| | A Ghost that is easier to see | `3ab10b6` | Artist | Producer, Lead Programmer and Art Director: pass. Assistant Producer: pass on the test | `SpiritFigureTests` |
| 5 | Health display, boss bar, prompts | `a5d2100`, `7b6795d`, `7896fc2` | UI/UX | Lead Programmer: returned with one fault, 4:3 windows. Fixed in `7896fc2`: pass. Producer: pass | `HudTests`, `PromptTests`, `CombatViewTests` |
| | Their 13 pictures | `d8c37a8` | Artist | Art Director: pass. UI/UX: pass on places and text at `4c7bb38` | `HudTests` checks places, not pictures |
| | Beads of Light in groups that each pay for a heal | `fc39eca` | UI/UX | Producer: pass | `HudTests` |
| 6 | Pause menu, controls, settings | `97e7112`, `388d682` | Lead Programmer | Producer: pass, with one fault, the Controls page in a 4:3 window. Fixed in the next row | `MenuTests`, `GameOptionsTests` |
| | Menus that fit any window | `c2372c8`, `6e640af` | Lead Programmer | Producer: pass. Gameplay Programmer: pass on the tests | `MenuTests` |
| 7 | Music and ten sounds | `88d569a`, `6214ed5` | Sound Composer | QA: pass both times, 0 serious | `GameSoundTests`, `SoundFileTests`, `PlayerSoundTests`, `TetherSoundTests` |
| | Old hit sounds removed, and the loop that could wait forever | `95dd31b` | Sound Composer | Producer: pass | `GameSoundTests` |
| | Old win sound removed | `c51a4ce` | Sound Composer | Producer: pass | `GameSoundTests` |
| 8 | Facts after a loss | `3d432ac` | Gameplay Programmer | Producer: pass | `BellLossTests`, `BellSnareTests`, `FriendTetherSupportTests` |
| | The line on screen | `f56b6ba`, `7896fc2` | UI/UX | As the health display above | `LossLineTests` |

**Extra fix:** a Guest's heal asked for just before a hit, `bb25d9e`. Made by the Gameplay Programmer. Producer: pass. Test: `HurtAndHealTests`.

**Extra fix:** a hit the Host refuses still cancels the heal, `2f597ab`. Made by the Gameplay Programmer. Producer: pass, read line by line. Test: `HurtAndHealTests`.

**Tests only:** `1c7114e` and `0a0d4d9`, by the Gameplay Programmer. Assistant Producer: pass, by reading them against the game's code and numbers.

- All 11 tests check the rule in their name. Ten of them would fail if that rule broke.
- One note, not a fault: `SomebodyWhoJoinsAfterASlamHasLandedSeesNoLateShake` would probably still pass if the time limit in `BellShake` were removed. The Bell seems to reach a newcomer before their camera has a player to follow, so nothing could shake yet. What the player sees is right either way.

**Extra fix:** a Toll ring is drawn down to the floor and up to the walls, wherever it hurts, `8670c6d` and `bb43bdd`. Made by the Gameplay Programmer. Lead Programmer and Assistant Producer: pass, both also worked out the places with the game's numbers.

**Tests only:** four new tests in `a51494b`, by the Gameplay Programmer. Assistant Producer: pass. `ATollsRingsAreDrawnWhereverTheyHurt` was returned once, because an incomplete fix could pass, and corrected in `bb43bdd`.

**Extra fixes:** three small faults from QA's first read, `0fcbce0`: the fade over the pause menu, presses waiting behind the menu, and a running camera shake. Made by the Gameplay Programmer. Producer: pass on the code. Assistant Producer: pass on the code and its three tests. Each test would fail without its fix.

**Tests of the room, sparks and thread:** read by the Assistant Producer.

- `BellRoomShapeTests`: pass. The sizes of the pictures and boxes were worked out by hand and fit.
- `SparksTests`: pass. It was returned once, because the thread's line had no width of its own. Corrected in `5a5bf03`.

**Last tests:** `5a5bf03`, by the Producer. Assistant Producer:

- **Pass:** the sparks of a hit, the sparks of a clink, the falling coat, the thread's width, and the comments in `LossLine.cs`.
- **Returned once:** `ALandingAndADashRaiseDustOnBothScreensAndRunningDoesNot` could not tell the dust of a dash from its lines of light. Corrected in `bc02613`: pass.

**Two small faults found by QA**, fixed by the Producer in `bc02613`: without its pictures the thread could not be seen, and a dash into a left wall drew its lines on the wrong side. Assistant Producer: pass on the code. The first is tested in `PictureSheetTests`. The second is picture only and has no test.

**One small fault found by the Lead Programmer**, fixed by the Producer in `c55986d`: dust, dash lines and the glow round a friend are now always behind a Slam's wave. Assistant Producer and Lead Programmer: pass on the code. Picture only, no test.

**The Ghost's test**, changed in `3ab10b6`. Assistant Producer: pass. It still sees the ember grow on both screens during a revive. By the Lead Programmer's sums, both are large enough at the same time for about 0.4 seconds or more. It does not check that a Ghost is bright.

## What is new between the two PCs

| What | Commit | Read line by line |
|---|---|---|
| New message `ShowLoss` | `3d432ac` | Producer: pass on the commit |
| `StartHealOnHost` and `ShowHurt` each send one more number | `bb25d9e` | Producer: pass on the commit |
| `SpareOnOwnersScreen` removed | `3d432ac` | Producer: pass on the commit |
| New shared value `healShown`, so a friend sees a heal | `b305cbc` | Gameplay Programmer: pass |
| `CountHitOnHost` counts the Bell and its Clapper as one enemy | `3d432ac` | Producer: pass on the commit |
| A refused hit still cancels the heal, in `CountAttackOnHost` | `2f597ab` | Producer: pass |

No message or shared value has changed after `2f571da` (searched by the Producer at `413048a`).

QA also read every changed message and shared value line by line at `2f571da`, those above and `ShowOnOtherScreens` and `StopHealOnHost`: all fine.

## Smaller faults, known and not fixed

None of these is serious.

| Fault | What it does | Found by |
|---|---|---|
| `BellLook.LateUpdate` | A Guest who joins just after the Clapper broke, or after a win, sees the shards or lights again. Picture only | Lead Programmer |
| `GameSound.cs:210` | Looks through every networked object in each frame and makes a little garbage | Lead Programmer |
| `BellBoss.Defeated` | Only a test uses it now | Lead Programmer |
| `PictureSheet` | A `.json` that is there but damaged would still stop the drawing. `tools/check.py` finds such a file before a build | Gameplay Programmer |
| A late swing | It can flash a slash on a Ghost for 0.16 seconds. Picture only | QA |
| A friend pulled level | They look like they dash, on the holder's screen. Picture only | QA |
| Stepping off a ledge while holding a Ghost | It shows the swing pose. Picture only | QA |
| A hit on the Snare | The whole box turns white and hides the friend for a moment. Picture only | Art Director |
| The dash pose | A friend may see it for a few frames when somebody lets go of a fast, level swing | Gameplay Programmer |
| Sparks | If a Lantern Spirit were switched off without being removed, its sparks would stay on screen. Nothing in the game does that | QA |
| A large Toll ring | In a window wider than 2.5 to 1 it can show up to 0.6 units outside the walls. Looks only | QA |
| The Ghost's mist | Its bright middle may look like a solid patch instead of mist when it moves over a wave or a ring. Look at it in the build | QA |
| A friend's landing on a bad connection | In 13 of 120 they seem to glide down the last half unit, for up to half a second. They now raise dust, but the glide is still there. It comes from how a friend's place is smoothed. Look at it again after the playtest | Lead Programmer |
| A short instant move | On the friend's screen, one under 5 units looks like a dash. Only `FallReturn` makes such moves, and the Bell's room has none. Fix it before the first room with a gap | Lead Programmer |
| The Clapper breaking | In 5 of 40 the Guest hears that it broke one network tick before they hear of the pause after it | Lead Programmer |
| Dust, two rare cases | A jump pressed up to 0.12 s before landing: no dust on your own screen. A dash pressed just before landing: two puffs in one place. Picture only | Gameplay Programmer |
| Dust | A small step down, over about 0.05 units, already raises a little. Picture only | Gameplay Programmer |
| Steam messages | Those in `SteamLobby.cs:25-31` and `SteamService.cs:18-21` are not in `UiText.cs` with the other words | UI/UX Designer |
| The words after a loss | A Slam's spikes can be behind their second line | UI/UX Designer |
| The friend's display | It can cover the crown of a Bell raised at the far left | UI/UX Designer |

**For later:** real fonts, Texturina and Alegreya Sans. `hud.png` painted again with yellow flames.

## Not proven yet

**Proven by the run:** Unity imports and compiles the game, and every test passes, also those on a bad connection and `FriendTetherRandomTests`.

QA's list of what tests cannot show. It needs eyes, ears or a build:

- **The picture:** the shader, the picture sheets, what is drawn over what (the floor behind a Slam's wave), and Wick's new lamp colours.
- **Speed and memory:** five see-through layers fill the screen behind the room. The pictures need about 14 MB of graphics memory: calculated, not measured. If a weak laptop stutters, leave out the layer `beams` first (Lead Programmer).
- **The sound:** loudness, clipping, whether the four layers of music sound right together, the volume settings by ear, and music on the start screen.
- **The feel, on keyboard and controller:** early attacks and dashes, jump and dash over a wave, the shake and its off switch, the pause on a hit, the Tether on a slow connection.
- **Window shapes** (4:3, narrow, very wide, 1080p): whether the words fit and can be read in the displays, the boss bar, the words after a loss, the lines of help and the Controls page.
- **The zip:** starting it on a PC without Unity, a real Host and Guest on one home network with only `PLAY-ME.txt` to help, and playing again within 3 seconds after a loss.
- **Invite:** that it stays hidden while Steam is closed. This needs a build with Steam. `RealSteamTests` is not part of the full run either: it is started by hand with Steam open.
- **The room** (QA, `413048a`): the moss on the floor over a stuck Bell or a Slam's teeth, whether the city layers move smoothly, and whether the black covers a window of any shape.

## Every changed rule since `226fa4a`, and its test

**All tests named here passed at `b4627e8`.** Of 75 rules, 65 are covered and 10 partly.

Eight of the ten rules marked **Partly** have a hand check in `next-build.md`. The Producer accepts the other two for goal line 6: when Invite shows needs a Steam build, and of a late shake only the time limit is untested, not what the player sees.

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
| Switching it off ends a running shake for good | `CameraTests.TurningTheShakeOffStopsOneThatIsRunningForGood` |
| Somebody who joins after a landing sees no late shake | **Partly:** `BellShakeTests.SomebodyWhoJoinsAfterASlamHasLandedSeesNoLateShake` checks what they see, but probably not the time limit itself |
| **Menus and settings** | |
| Settings are kept, stay between 0 and 10, and tell the game once | `GameOptionsTests` (4 tests) |
| Controls and Settings work with a controller; B goes back one step | `MenuTests.ControllerAloneCanReadTheControlsAndChangeSettingsWhilePaused` |
| Settings open from the start screen, and an invitation closes them | `MenuTests.SettingsOpenFromTheStartScreenAndAnInvitationClosesThem` |
| Invite shows only to a Host whose copy can use Steam | **Partly:** `MenuTests` covers with and without Steam, not a copy that has Steam while it is closed |
| Every menu fits a window of any shape | **Partly:** `MenuTests.EveryMenuFitsInAWindowOfAnyShape` measures the boxes, not whether the words fit in them |
| The pause menu is in front of the fade after a loss, and the room stays black behind it | `MenuTests.ThePauseMenuIsInFrontOfTheFadeAfterALossAndTheRoomStaysBlackBehindIt` |
| A jump, dash or attack still waiting is forgotten when the pause menu opens | `CombatControlsTests.AWaitingPressIsForgottenWhenThePauseMenuOpens` |
| Clicking the left or right half changes a setting | `MenuTests.ClickingTheLeftOrRightHalfOfASettingChangesIt` |
| **Sound** | |
| Each attack, hit and revival is heard once, on both screens | `GameSoundTests.EachAttackIsHeardOnceOnBothScreens`, `PlayerSoundTests` (4 tests) |
| A cut attack, a beaten Bell and a lost fight fall quiet | `GameSoundTests.AnAttackCutShortNeverLands`, `AnAttackStillGoingOnAGuestIsNotHeard...`, `TheBellFallsQuietWhenNobodyStands` |
| The music follows the fight, and its layers play in step | `GameSoundTests.TheMusicFollowsTheFightAndFallsSilentAroundTheHour`, `TheLayersPlayInStep` |
| Music and Effects levels work at once | `GameSoundTests.BothVolumesObeyTheSettingsAtOnce`. Since `c51a4ce`, only `GameSound` plays any sound |
| Only the friend hears a thread take hold, once | `TetherSoundTests.OnlyTheFriendHearsTheThreadTakeHoldAndOnce` |
| A swing on something shielded is heard as one clink, by whoever swung | `GameSoundTests.AClinkIsHeardOnceByWhoeverSwung` |
| Music plays on the start screen | **Partly:** `SoundFileTests` checks that the file exists, not that it plays |
| **Displays and help** | |
| Your own display comes first and largest. Names and colours are the same on both screens | `HudTests.YourOwnDisplayIsFirstAndLargest...`, `CombatViewTests` |
| A fallen player's lamp is dark on both screens | `HudTests.AFallenPlayersLampIsDarkOnBothScreens` |
| The boss bar lasts as long as the fight | `HudTests.TheBossBarLastsAsLongAsTheFight` |
| The bar, the displays and the words after a loss do not cover each other in any window | **Partly:** `HudTests.TheBossBarAndTheDisplaysFit...` tries five shapes, none narrow, and not the line of help |
| The beads of Light stand in groups that each pay for a heal, inside the display | `HudTests.BeadsStandInGroupsThatEachPayForAHealAndStayInsideTheDisplay` |
| Nothing is drawn while paused or after leaving | `HudTests.NothingIsDrawnWhilePausedOrAfterLeaving` |
| The displays make no garbage while nothing changes | `HudTests.AFrameInWhichNothingChangesMakesNoGarbage` |
| Each line of help comes when needed and goes for good once done | `PromptTests` (7 tests) |
| Help names the buttons of the device used last, and they are the real ones | `PromptTests.TheButtonsAreThoseOfTheDeviceUsedLast`, `EveryButtonNamedIsReallyBoundToThat` |
| The words after a loss say how close it was and who helped | `LossLineTests.HowCloseItWas`, `WhatThePlayersDidForEachOther` |
| Both players read the same, until a real hit or some seconds clear it | `LossLineTests` (3 tests) |
| **The look** | |
| What hurts is never drawn smaller than it is | `BellAttackTests.WhileTheBellHurtsItIsDrawnAsLargeAsWhatHurts`, `ASlamsWavesAreDrawnAsLargeAsWhatHurts`, `ATollsRingsAreDrawnWhereverTheyHurt` |
| The floor a Slam will sweep is shown at full height at once | `BellAttackTests.TheFloorASlamWillSweepIsShownAtFullHeightFromTheFirstMoment` |
| A hit jolts the picture of the Bell, not what can be hit | `BellArenaTests.AHitJoltsThePictureOfTheBellAndNotWhatCanBeHit` |
| A missing picture becomes a plain shape and stops nothing | `PictureSheetTests` (3 tests) |
| A swing on a thread does not look like a dash to a friend | `TetherCombatTests.ASwingOnATetherDoesNotLookLikeADashToAFriend` |
| Each player is drawn, moves and swings the same on both screens | `SpiritFigureTests` (4 tests) |
| A hit holds the whole figure still | `SpiritFigureTests.AHitHoldsTheWholeFigureStillWhileTheLanternSpiritMovesOn` |
| A hit turns every part of the figure white | **Partly:** older tests count flashes, none looks at the figure |
| The Host is gold and the Guest green on both screens, also as Ghosts. An arrow marks your own | `SpiritLookTests`, `GhostTests`, `SpiritFigureTests` |
| After a swing, a dash or a run the other way turns the figure round | **Partly:** `SpiritFigureTests.ADashRightAfterASwingFacesTheWayItDashes` covers the dash, not the run |
| A Ghost is bright enough to be found at a glance | **Partly:** the Art Director passed its picture, and `SpiritFigureTests.AFallenLanternSpiritTurnsIntoAGhostAndBackOnBothScreens` checks that it is drawn, not how bright it is |
| The revive bar is above the arrow | `ReviveTests` |
| The thread joins at the flame | **Partly:** `TetherTests` checks the start on a hook, not the end on a friend |
| Everything solid in the room is covered by a picture, behind the players | `BellRoomShapeTests.EverySolidBoxOfTheBellsRoomIsCoveredByAPictureAndItsPlainShapeIsHidden` |
| The city fills the view at both ends of the room and moves with the camera | `BellRoomShapeTests.TheCityBehindFillsTheViewAtBothEndsOfTheRoomAndFollowsTheCamera` |
| Sparks show where a blade lands, on the attacker's screen only, and grey ones where it bounces off | `SpiritFigureTests.AHitThatCountsMakesSparksWhereItLandedOnTheAttackersScreenOnly`, `GameSoundTests.AClinkIsHeardOnceByWhoeverSwung`, `SparksTests` |
| A dash raises dust and leaves lines of light behind it | `SpiritFigureTests.ALandingAndADashRaiseDustOnBothScreensAndRunningDoesNot`, `SparksTests.ADashLeavesItsLinesBehindItAndNotInFront` |
| The drawn thread reaches from end to end and goes with the line | `SparksTests.TheDrawnThreadReachesFromOneEndToTheOtherAndGoesWithTheLine` |
| The chosen hook or friend gets a turning ring | **Partly:** `TetherTests` and `FriendTetherTests` check which one is chosen, not the ring |
| A landing raises dust on both screens, and running does not | `SpiritFigureTests.ALandingAndADashRaiseDustOnBothScreensAndRunningDoesNot` |
| A falling coat never lifts past the body | `SpiritFigureTests.AFallingCoatNeverLiftsPastTheBody` |
| **The zip** | |
| `PLAY-ME.txt` uses the same controls list as the menu | `tools/check.py`, the `playme` check. It lists 13 controls |
