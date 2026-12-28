# Waiting for a running Unity

Split out from [STATE.md](../STATE.md) and updated on **2026-12-28, 08:26**. Everything below is built on paper, in rules or in art/sound, and can only be compiled, measured or judged once Unity can run (after the user's Windows memory test [#15](https://github.com/edisonmalasan/project-lantern/issues/15) or Unity Cloud Build Automation). See [first-unity-playtest.md](../sandbox/first-unity-playtest.md) and [unity-side.md](../sandbox/unity-side.md).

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

## Assembled Unity shell (`feat/unity-world` at `1907edf7`, `U1`–`U10` & `S1`–`S5`)

`feat/unity-world` (`1907edf7`) joins U1, U3–U8 (pre-fix U2), U9, U10 and S1–S5 (`rules` `51920414273` green at `0b6f375e`, QA passed source; Lead is joining U4b & U2 fix `e0354af0`). **Keep the shell off `next-playtest` until Unity compiles it.** On Unity Day 1, the Lead runs these seven steps from `feat/unity-world`:

1. **Compile & check spawned Spirit:** open `./game` on `feat/unity-world`, compile Runtime and PlayMode tests (including FishNet codegen), fix import/reference errors. On owner and friend copies, confirm `BoxCollider2D.size * transform.lossyScale` equals **0.8 × 0.8 Blocks** (`WorldBody`/`WorldSession`); run all existing Step 0 movement, Tether, friend and figure tests unchanged.
2. **Run new `TetherTests` in PlayMode:** `WorldGroundAndTheThreadUseBlocksUntilLeaving` (standing, swinging, digging anchor away, Down through Platform, returning to room) and `WorldFriendsSeeTheSameThreadAndCanShakeOffAPull` (both views, pulled jump).
3. **Create `Assets/Lantern/Scenes/World.unity`:** orthographic camera tagged `MainCamera` with `FollowCamera`, one `AudioListener`, and `GameSceneStart` (no room, Bell, fall trigger or Block colliders). Add `World` to Build Settings (keeping `StartScreen` first and `Playable` available), verify Lantern Spirit prefab & FishNet `DefaultPrefabObjects`, and commit scene + `.meta` together.
4. **Two-PC StartScreen & FishNet session checks (`S1`, `U3`, `#61`):** start the fixed World and join by address; test late join (< 5 s over 150 ms / 2% loss), leave, return and save; force a Host last-save failure (verify retry) and a Guest save failure on Host leave (verify Guest sees failure). Re-measure `Saver` Chunk copy time (`0.6 ms` without Unity). On both screens verify friend landing on ramp/Platform, ducking under low ceiling, pulling against wall, mouse/stick aim, digging held Block, placing across line, moving up to unarrived ground, and hand/lit end as camera moves.
5. **Run all new PlayMode suites & measure (`S3`, `S4`, `#26`, `unity-side.md §6`):** run `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests` and `SpiritFigureTests`. Check plain Chunk meshes & lighting with the `WorldGround` shader (lit pictures read light in their shader — no dark screen overlay), quick bar, digging, pickups, placing a lamp, and `Thread aim` ring (`signs` sheet, `hook-ring`, order 4). Measure: dev build memory **< 1 GB**, 1 dug Block (mesh + light) **< 2 ms**, no frame **> 16 ms** (collider trial `#26` is fallback only if `GridMover` fails).
6. **Controller & dig/place animation checks (`U5`, `U8`, `U10`, `S4`):** on controller hold RT + dash (RB, East), hold LB + Tether (LT). On both screens check pick & axe up/ahead/down, short backswing on quick blows, hand staying on thread while digging, legs running, one open-hand push on placed Block, tool clearing when work stops, quieter aim frame (`0.75` / `0.5`), `"Your bag is full."` on `NoRoom`, and human check that **digging feels instant**.
7. **Two-PC audio checks (`S5`, `docs/sounds/first-world.md`):** listen on both PCs for local bar, wrong tool, pickup, dig/place, thread, footfalls, landing, snuffed-lamp puff, and Bell fight music staying silent; toggle Effects to zero and back; leave/rejoin for doubled sounds. **Still needs Guest events:** lamp touch, loose trickle and loose landing.
8. **First-World cut art & pacing (`unity-pictures.md`, `first-world-pacing.md`):** import the 49 BC7 cut sheets (`first-world.mjs copy`, calculated 38 MB pass 1 + 21 MB pass 2) and click one `Drawn` & one `World` file to verify `.meta` settings and import time on 8 GB; ask the evening-1 co-op pacing question (*"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"*).

## Later Unity views & checks (after evening 1)

- **Not in evening 1's thin slice:** World & Character pickers, Bag/crafting/chest UI (`#45`), new-World seed screen & < 20 s PC check (`#46`), falling damage & revive (`#47`), Bright/Dim sky & hour sync (`#67`), loose falling bodies (`#75` slice 4), Reel flight (`#86`), and Unity views for Mobs, weapons, Old Hush, Residents, traps and parallax (`#48`–`#60`).
- **Painted Meadow & Art Director lighting checks:** painted Meadow (`62.8 MB` needed → ~16 MB BC7; load one land at a time; plant night-cooling via night light; oak wood whole + leaves as parts), Crumb's stall (players/Mobs pass in front), Hill Ram 24 cuts + warning tint, Crowcoat & Dandelion Owlet cuts, Gulp/Crumb motion (`gulp-crumb-moves.md`), `docs/design-system/pictures/game-*` (lamp heads until Unity renders them), lit pictures in the Dim & with no lamp, warm-lamp check, yellow flower 15% desaturation check, and oak join/sway/scrolling in motion.
- **Audio & Step 4 gate:** `docs/sounds/` listening files 1–7 wait for the user's ears before moving to `Resources/Audio/`; no Step 4 tickets until Step 3 has been played in Unity ([decision 76](../decisions.md)).
