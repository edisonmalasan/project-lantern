# Waiting for a running Unity

Split out from [STATE.md](../STATE.md) and updated on **2026-12-28, 15:08**. Everything below is built on paper, in rules or in art/sound, and can only be compiled, measured or judged once Unity can run (after the user's Windows memory test [#15](https://github.com/edisonmalasan/project-lantern/issues/15) or Unity Cloud Build Automation). See [first-unity-playtest.md](../sandbox/first-unity-playtest.md) and [unity-side.md](../sandbox/unity-side.md).

## Day 1 in Unity — before the World scene

1. **First compile & import (`python tools/unity.py`):** compile the never-compiled `feat/mask-figures` PlayMode tests (`SpiritFigureTests.cs`, `SpiritLookTests.cs`), import the 48 `Resources/Figures/` mask sheets, fix any compile/import errors, and finish Step 0's clean run and zip ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)). Run `node docs/design-system/tools/check-csharp.mjs` (needs `dotnet`).
2. **The 8 mask checks (`StartScreen` and `Playable`):**
   - (a) Flame flicker while standing, running and turning (host and join).
   - (b) Player names on the player panel over snow and bright sky.
   - (c) Game room: tall flames behind hooks, the Bell and walls; a friend's mask in front of your fire.
   - (d) Under a low ledge and in a low gap: the fire ducks, the figure crouches, nothing pokes through.
   - (e) Your own marker sits just above the fire; the thread leaves the hand and never starts inside a wall.
   - (f) A hit flashes both body and fire.
   - (g) Draw calls and texture memory with two players (28.5 MB for four is calculated; player figures stay uncompressed).
3. **Turf rebuild benchmark (`docs/design-system/unity.md`):** in a 1920 × 1080 development build (not the Editor), measure rebuilding painted-Meadow turf after 100 single digs and 20 nine-Block digs (**fail if worst > 2 ms for 1 Block or > 4 ms for 9**).
4. **Real Steam 2-PC test ([steam-testing.md](../steam-testing.md)):** run `RealSteamTests` and one real two-PC Steam invitation (never run yet); fall back to home-network IP `Join` if Steam blocks the evening.

## Assembled Unity shell (`feat/unity-world`, Messages 78, Save 21)

**Keep the shell off `next-playtest` until Unity compiles it.** On 2026-12-29, merge `597c0a27` brought `next-playtest` through `978df0fb` into `d1bc101b`. [Full Rules passed on Linux and Windows](https://github.com/edisonmalasan/project-lantern/actions/runs/52446415677). The metadata check passed for 1,273 files. The stall refusal and its PlayMode test followed in `da6e87af`. Unity still needs to compile and run them.

### What the first evening uses

- **Start a fresh fixed World to see the revised route.** `WorldSessionView.Open` calls `FeelWorld.New` only when there is no World in the save folder. An existing save keeps its terrain. Check the grass slopes on the way up, the Lamp below the cellar and the high Hooks on the way home. Leave, reopen the same World and check that digging and building survived.
- **Use the same build on both PCs.** `WorldPost` carries the session's bytes unchanged. `WorldSession` gives the Host the whole `SavedWorld`. Try a copy of a Save 18 World and character, leave and reopen. Check visits, bags and Lamps on both PCs. The shared readers handle the Night schedule, accessory places and chests named by map letters.
- **Walk, swing, dig and place on both screens.** `GridMover` reads the new slopes. `WorldGuest` already applies `BlockGuess` when ground changes or a Chunk arrives. Try building while a friend's dig is on its way. Check that the ground, grass edge and light agree after both answers. `ChunkPainter` uses the merged plain colours and slope edges. `WorldLight` still uses Bright daylight.

### What the shell still does not show

The [first evening](../sandbox/first-unity-playtest.md) ends after saving and reopening. These checks need later screens or controls.

- **Night of Lost Things.** The fixed World has no Plan and the session supplies no stall plot. Use a generated World with a plot for the Night notices, twins, pulls, glove slowdown, score, bell, stall and Claim ticket purchases. These still need Unity work. The bar can already explain a refused dig or build with “Not while the stall is here.” Check this with `WorldControlsTests`.
- **Town and letters.** The fixed World has no Resident finds. Leave Crumb's advice places empty. Crumb and Peg, cards, rumours, shops, the bun quest, Resident events, the Lost Postman, taking a letter and the private arrow and mark for a named chest still need views.
- **Bag and home.** The quick bar reads names from `Item.Of`. There is no screen for extra accessory places or hiding worn gear. Heal and passing Light still use their existing controls. Holding Heal to go home needs the input, progress ring, refusal and arrival checks. Beds have no sleep control.
- **Ground and objects.** `ObjectType.Of` maps House items to the existing Door, Table, Chair, Bed, Chest and Lamp. Check their ordinary shapes and the Lamp sound when those items are available. Loose ground has sounds but still needs a moving picture between breaking away and landing. Painting and scraping need controls.
- **Combat.** The Other Boot's shadow and fall, Long Sting sweeps and marks, helper reactions to jumping, the Thigh Bone, Conker, boss prizes and Nobody Home's doorway, moving furniture, Gust, Cough, Fetch, Sit and signs still need Unity work.

### What was checked by reading the code

Checked the shell against the merged Rules. `WorldHost` can still open the save without an explicit stall plot. `WorldSessionView` calls `See` with the player's body and leaves the optional jump flag false. `Waking` keeps the shell's first Lamp check alongside the new home landing rules.

| Shell code | Calls and callbacks checked |
|---|---|
| Session, post and menus | Folders, saves, character and World creation, Host and Guest entry, `IPost.Send`, connection changes, `Heard`, `Step`, `See`, `Moved`, saving and leaving |
| Movement and Tether | Body size, ground arrival, grid travel and push-out, thread aim, hold, drop, friend pulls, healing and passing Light |
| Controls, help, figure and sound | Hand input and pictures, gear, quick places, pickups, refusals, hints, faces, Lamp and loose-ground events |
| View, meshes and light | Chunk arrival and removal, plain shapes and corners, player and Lamp sources, picture bounds, changed rectangle and colour cells |

This was a source review. Unity still has to resolve overloads and assembly references, import assets and shaders, generate FishNet code and run the PlayMode tests. The scene, two-PC behaviour and frame and memory budgets remain unchecked.

### First compile and play checks on `feat/unity-world`

1. **Compile & check spawned Spirit:** open `./game` on `feat/unity-world`, compile Runtime and PlayMode tests (including FishNet codegen), fix import/reference errors. On owner and friend copies, confirm `BoxCollider2D.size * transform.lossyScale` equals **0.8 × 0.8 Blocks** (`WorldBody`/`WorldSession`); run all existing Step 0 movement, Tether, friend and figure tests unchanged.
2. **Run new `TetherTests` in PlayMode:** `WorldGroundAndTheThreadUseBlocksUntilLeaving` (standing, swinging, digging anchor away, Down through Platform, returning to room) and `WorldFriendsSeeTheSameThreadAndCanShakeOffAPull` (both views, pulled jump).
3. **Create `Assets/Lantern/Scenes/World.unity`:** orthographic camera tagged `MainCamera` with `FollowCamera`, one `AudioListener`, and `GameSceneStart` (no room, Bell, fall trigger or Block colliders). Add `World` to Build Settings (keeping `StartScreen` first and `Playable` available), verify Lantern Spirit prefab & FishNet `DefaultPrefabObjects`, and commit scene + `.meta` together.
4. **Two-PC StartScreen & FishNet session checks (`S1`, `U3`, `#61`):** start the fixed World and join by address; test late join (< 5 s over 150 ms / 2% loss), leave, return and save; force a Host last-save failure (verify retry) and a Guest save failure on Host leave (verify Guest sees failure). Re-measure `Saver` Chunk copy time (`0.6 ms` without Unity). On both screens verify friend landing on ramp/Platform, ducking under low ceiling, pulling against wall, mouse/stick aim, digging held Block, placing across line, moving up to unarrived ground, and hand/lit end as camera moves.
   - Hold back the Host's local player during entry. Cancel, force a save failure and keep retry visible past the eight-second startup deadline. Restore disk access and let an automatic save succeed while the player is still missing. Check that Cancel replaces retry, the discard button disappears and Cancel returns to Start. Record whether loading would wait indefinitely without a click. The original deadline has already passed.
5. **Run all new PlayMode suites & measure (`S3`, `S4`, `#26`, `unity-side.md §6`):** run `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests` and `SpiritFigureTests`. Check plain Chunk meshes & lighting with the `WorldGround` shader (lit pictures read light in their shader — no dark screen overlay), quick bar, digging, pickups, placing a lamp, and `Thread aim` ring (`signs` sheet, `hook-ring`, order 4). Measure: dev build memory **< 1 GB**, 1 dug Block (mesh + light) **< 2 ms**, no frame **> 16 ms** (collider trial `#26` is fallback only if `GridMover` fails).
6. **Controller & dig/place animation checks (`U5`, `U8`, `U10`, `S4`):** on controller hold RT + dash (RB, East), hold LB + Tether (LT). On both screens check pick & axe up/ahead/down, short backswing on quick blows, hand staying on thread while digging, legs running, one open-hand push on placed Block, tool clearing when work stops, quieter aim frame (`0.75` / `0.5`), `"Your bag is full."` on `NoRoom`, and human check that **digging feels instant**.
7. **Two-PC audio checks (`S5`, `feat/world-cues`, `docs/sounds/first-world.md`):** listen on both PCs for local bar, wrong tool, pickup, dig/place, thread, footfalls, landing, snuffed-lamp puff, and Bell fight music staying silent; toggle Effects to zero and back; leave/rejoin for doubled sounds. Only the player touching a new lamp hears it; undercut loose ground and listen from both sides (warning from lowest Block, impact from final resting place; supporting before fall stays silent; saving forces a single landing impact; out of range / late join stays silent).
   - **PlayMode tests added, still unrun.** Run `OnlyThePlayerAtTheNewLampHearsItAndLooseGroundSoundsAtBothEnds` and `LooseGroundFadesFromTheCentreOfTheSpotAndTheLampIsPrivate` in `WorldSoundTests`. They check which clips are requested, their positions and the mix. Listen on both PCs to check actual playback.
8. **First-World cut art & pacing (`unity-pictures.md`, `first-world-pacing.md`):** import the **54 BC7 sheets to copy** (34 in pass 1 and 20 in pass 2 per `first-world-sheets.md` after `step-2-ui.png` merged; 55 total with `Drawn/signs`) and click one `Drawn` & one `World` file to verify `.meta` settings and import time on 8 GB; ask the evening-1 co-op pacing question (*"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"*).

### Two windows and first help (`feat/shell-first-evening`)

The Runtime and PlayMode changes have not been compiled in Unity. Run `WorldSessionViewTests` and `WorldControlsTests`, then check the following in a build.

- Start two copies on one PC. Host in one and join in the other using `127.0.0.1`, `localhost` and `::1` in turn. Check that both players can move, keep different bags and get the right bag back after leaving and rejoining. The local Guest uses `FirstEvening-second`. Close the Host and host from the former Guest window. It should open the original `FirstEvening` World and character. Check a remote join still uses that character. A third local copy may show the existing refusal.
- Aim the pick at diggable ground, gain a thing in the bag and select a Block. Check the three lines, one at a time, above the bar at 720p. Switch devices during a line. Dig and place should show Left mouse, RT or R2. Choosing should show 1 to 8 or D-pad left or right. Finish each action or wait four visible seconds. Repeat the actions and check no line repeats. Pause, try a refused action and check that help gives way, including during a full-bag notice.

## Later Unity views & checks (after evening 1)

- **Parasol Hat, open or folded:** all PCs know who shows the hat (`WorldGuest.WornBy`), but not when it slows a fall. The motion a player's own PC sends needs one bit, "falls slowly now", set when `WorldGuest.FallLimit` really holds; the hat opens by it on every screen ([worn-costumes.md](../design-system/worn-costumes.md)).
- **Not in evening 1's thin slice:** World & Character pickers, Bag/crafting/chest UI (`#45`), new-World seed screen & < 20 s PC check (`#46`), falling damage & revive (`#47`), Bright/Dim sky & hour sync (`#67`), loose falling bodies (`#75` slice 4), Reel flight (`#86`), and Unity views for Mobs, weapons, Old Hush, Residents, traps and parallax (`#48`–`#60`).
- **Painted Meadow, side lands & Art Director lighting checks:** painted Meadow (`62.8 MB` needed → ~16 MB BC7; load one land at a time; plant night-cooling via night light; oak wood whole + leaves as parts), painted Whitewood & Singing Dunes ground + carved ruin stones (`4a484638`), Crumb's stall (players/Mobs pass in front), Hill Ram 24 cuts + warning tint, Crowcoat & Dandelion Owlet cuts, Gulp/Crumb motion (`gulp-crumb-moves.md`), `bag-icons-2.png` (14 flat icons, Art Director PASS `2516d6b5` — re-check small silhouettes & 15 tinted paint pots after BC7 compression), `docs/design-system/pictures/game-*` (lamp heads until Unity renders them), lit pictures in the Dim & with no lamp, warm-lamp check, yellow flower 15% desaturation check, and oak join/sway/scrolling in motion.
- **Audio & Step 4 gate:** `docs/sounds/` listening files 1–7 wait for the user's ears before moving to `Resources/Audio/`; no Step 4 tickets until Step 3 has been played in Unity ([decision 76](../decisions.md)).
