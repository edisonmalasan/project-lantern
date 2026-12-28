# Waiting for a running Unity

Split out from [STATE.md](../STATE.md) and updated on **2026-12-26, 15:35**. Everything below is built on paper, in rules or in art/sound, and can only be compiled, measured or judged once Unity can run (after the user's Windows memory test [#15](https://github.com/edisonmalasan/project-lantern/issues/15) or Unity Cloud Build Automation). See [first-unity-playtest.md](../sandbox/first-unity-playtest.md) and [unity-side.md](../sandbox/unity-side.md).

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

## First evening in the World (`U1`–`U10`, `feat/unity-world`, art & sound branches)

The Lead does these steps on `feat/unity-world` when the Editor can run. Keep the shell off `next-playtest` until Unity has compiled it. The [shell plan](../sandbox/unity-side.md) lists the files and who writes them.

1. Open `./game` on that branch. Compile Runtime and the PlayMode tests, including FishNet's generated code. Resolve import errors and check for missing references. **Check the spawned Lantern Spirit first.** On the owner and the friend's copy, multiply `BoxCollider2D.size` by `transform.lossyScale` on each axis. Both must give the 0.8 × 0.8 Blocks used by `WorldBody` and `WorldSession`. A mismatch affects every move. Run the existing Step 0 movement, Tether, friend and figure tests with the same settings and tolerances.
2. Run both new `TetherTests` in PlayMode. `WorldGroundAndTheThreadUseBlocksUntilLeaving` checks standing, swinging, digging away the anchor, Down through a Platform and returning to the room. `WorldFriendsSeeTheSameThreadAndCanShakeOffAPull` checks both views and the pulled player's jump. These use a World in memory. The transport still needs step 4.
3. Create `Assets/Lantern/Scenes/World.unity` in the Editor with an orthographic camera tagged MainCamera, `FollowCamera` on that camera, one Audio Listener and `GameSceneStart`. Leave the room, Bell, fall trigger and Block colliders out. Add World to the build scene list, keeping StartScreen first and Playable available. Check the existing Lantern Spirit prefab and FishNet's DefaultPrefabObjects list. Save and commit the scene, its metadata and any required Editor changes together.
4. Start the fixed World from StartScreen and join by address from a second copy. Check the FishNet byte bridge (#61), late join, leave, return and save. Force a last save to fail on the Host and check that retry works. Force a Guest save failure as the Host leaves and check that the Guest sees the failure. On both screens check a friend landing on a ramp and a Platform, ducking under a low ceiling and pulling against a wall. Aim by mouse and stick. Dig away a held Block, place one across the line and move up to ground still arriving. Check the hand and the lit end as the camera moves.
5. Run `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests` and `SpiritFigureTests`. Check the plain Chunk meshes and lighting with the `WorldGround` shader, quick bar, digging, pickups and placing a lamp. Check that the `Thread aim` ring (`signs` sheet, `hook-ring`, order 4) fits the target and stays visible over plain Blocks. Repeat over painted Blocks when they arrive. Take the measurements in section 6 of the shell plan. Decision 77 uses the grid for walking. The collider comparison in the earlier #26 trial is a fallback if the grid fails.
6. On the controller, hold RT and dash with RB and then East. Hold LB and throw the thread with LT. On both screens check the pick and axe up, ahead and down. A quick blow should have a short backswing. Check that a hand stays on the thread while digging, the legs keep running, a placed Block gets one open-hand push, and the tool disappears when work stops.
7. Listen on both PCs. Check the local bar, wrong tool, pickup, digging and placing, thread, footfalls and landing. Try Effects at zero, then turn it back up. Leave and rejoin and check for doubled sounds. Lamp touch, loose trickle and loose landing still need Guest events.

### Measurements and checks for the first evening

- **Compile, boot & measure first (`unity-side.md §6`, D1–D2, `#26`):**
  - Open project and compile `feat/unity-world` (`S1`–`S5`, `U9`); never mix two `NetworkManager`s; keep Step 0's room, Bell, combat input and Bell fight music off in the World.
  - Development build standing in the World stays **under 1 GB memory**.
  - One dug Block (mesh rebuild + light update) stays **under 2 ms**, no frame over **16 ms** (Unity runs rules slower than GitHub `.NET`).
  - Four-PC / 100-Chunk / 28-walker & 32-creature bandwidth check (`#26`, [step-3.md §5](../sandbox/step-3.md#5-what-could-be-wasted-work)) after evening 1.
- **Movement, colliders & Tether (`U2`, `U6`, `U9`, `S2` — `GridMover`, `ThreadHand`):**
  - Confirm `LanternMovement` on `GridMover` (slopes lift, 1-Block square steps stop, `dropThrough` on Platforms, `PushedOut` when a Block is placed on a player) with **zero Step 0 flat-ground regression**.
  - Confirm `LanternTether` uses `CellCast.First` when choosing an anchor (a Block placed across an existing thread leaves it tied) and `SpiritFigure` uses `GridMover.IsFree` / `StandsOn` (friends never look airborne).
  - Check `ThreadHand` aim indicator (`Aimed`), refusal feedback (`RefusedAt`), release speed preservation, and tap-free release when an anchor Block is dug away.
- **Session, saving & FishNet (`U3`, `S1` — `WorldSession`, `Saver`):**
  - Re-measure `Saver` per-frame Chunk copy time in Unity (`Saver.cs`: `0.6 ms` without Unity on the dev PC).
  - Guest joins over real FishNet within **5 seconds** (150 ms / 2% loss), stays held still until `Playing` / `StartsAt` / `Me.Moved`, and rejoins with bag intact; verify `SaveWrong` UI when Host cannot save.
- **Plain Blocks, Chunks & light (`U4`, `U4b`, `U7`, `S3` — `ChunkPainter`, `ChunkViews`, `LightPicture`, `art/plain-blocks-2`):**
  - Render each Chunk's four lists back-to-front across all Chunks (walls → trees → other objects → Blocks, so ground lies over feet; 16-bit mesh indices). Verify open doors, bare-soil pale line, slopes and half Blocks (`feat/plain-looks`).
  - Verify the `WorldGround` shader smooths `Cells` (day, lamp, ground depth) to match `Brightness.Of` and blends deep ground towards ink; time Unity's texture uploads (`LightPicture`: `8,142` cells first frame, `15` cells per dig, `380` cells running in 24 × 14 view).
- **Hand, quick bar, pickups & friend animations (`U5`, `U8`, `U10`, `S4` — `WorldHand`, `PickingUp`, `dig-and-place.md`):**
  - Human check that **digging feels instant**; verify quieter aim frame (`0.75` opacity, `0.5` second Block — quieter than player flames), cracks & crumbs, `"Your bag is full."` on `NoRoom`, flying drops, and the six new `SpiritMove` dig/cut/push animations on a friend with `WornBy` tool.
- **First-World cut art, pacing & sounds (`first-world-sheets.md`, `first-world-pacing.md`, `docs/sounds/first-world.md`, `S5`):**
  - Copy and import the 49 BC7 sheets (`first-world.json`: 33 in pass 1, calculated **39 MB**, and 16 in pass 2, **21 MB**, unmeasured in Unity; every side divides by 4). `first-world.mjs copy` writes every `.meta`; what each must say is in [unity-pictures.md](../design-system/unity-pictures.md).
  - Ask the co-op pacing question during evening 1 (*"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"*).
  - The 81 clips in `Resources/Audio/World` still need a listening test. Please verify loudness, snuffed-lamp puff, and silence of Bell fight music in S5.

## Later Unity views & checks (after evening 1)

- **Not in evening 1's thin slice:** Bag/crafting/chest UI (`#45`), new-World seed screen & < 20 s PC check (`#46`), falling damage & revive (`#47`), Bright/Dim sky & hour sync (`#67`), loose falling bodies (`#75` slice 4), Reel flight (`#86`), and Unity views for Mobs, weapons, Old Hush, Residents, traps and parallax (`#48`–`#60`).
- **Painted Meadow & Art Director lighting checks:** painted Meadow (`59.3 MB` uncompressed → ~15 MB BC7; load one land at a time; plant night-cooling via night light; oak wood whole + leaves as parts), first repainting (`meadow-repaint-1`: oak leaves, ordinary Gulp, Crumb) and painted Gulp/Crumb motion (`gulp-crumb-moves.md`), `docs/design-system/pictures/game-*` (lamp heads until Unity renders them), lit pictures in the Dim & with no lamp, warm-lamp check, yellow flower 15% desaturation check, and oak join/sway/scrolling in motion.
- **Audio & Step 4 gate:** `docs/sounds/` listening files 1–7 wait for the user's ears before moving to `Resources/Audio/`; no Step 4 tickets until Step 3 has been played in Unity ([decision 76](../decisions.md)).
