# Waiting for a running Unity

Split out from [STATE.md](../STATE.md) on **2026-12-26**. Everything below is built on paper or in rules/art, and can only be compiled, measured or judged once Unity can run (after the user's Windows memory test [#15](https://github.com/edisonmalasan/project-lantern/issues/15) or Unity Cloud Build Automation). See [first-unity-playtest.md](../sandbox/first-unity-playtest.md) for the full evening plan.

## Day 1 in Unity — before the World scene

1. **First compile & import (`python tools/unity.py`):** compile the never-compiled `feat/mask-figures` PlayMode tests (`SpiritFigureTests.cs`, `SpiritLookTests.cs`), import the 48 new `Resources/Figures/` mask sheets, fix any compile/import errors, and finish Step 0's clean run and zip ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)). Also run `node docs/design-system/tools/check-csharp.mjs` (needs `dotnet`).
2. **The 8 mask checks (`StartScreen` and `Playable`):**
   - (a) Flame flicker while standing, running and turning (host and join).
   - (b) Player names on the player panel over snow and bright sky.
   - (c) Game room: tall flames behind hooks, the Bell and walls; a friend's mask in front of your fire.
   - (d) Under a low ledge and in a low gap: the fire ducks, the figure crouches, nothing pokes through.
   - (e) Your own marker sits just above the fire; the thread leaves the hand and never starts inside a wall.
   - (f) A hit flashes both body and fire.
   - (g) Draw calls and texture memory with two players (28.5 MB for four is calculated; player figures stay uncompressed).
3. **Turf rebuild benchmark (`docs/design-system/unity.md`):** in a 1920 × 1080 development build (not the Editor), measure rebuilding painted-Meadow turf after 100 single digs and 20 nine-Block digs (**fail if worst > 2 ms for 1 Block or > 4 ms for 9**).
4. **Collider & Chunk load trial ([#26](https://github.com/edisonmalasan/project-lantern/issues/26)):** in plain shapes (400 × 120, two players, 150 ms / 2% loss), test `CustomCollider2D` vs `TilemapCollider2D` in turn on slopes/steps/joins, then Host alone with 100 Chunks and 28 walkers (< 16 ms worst frame), then real-seed 800 × 240 vs 2000 × 600 sizing, then four players apart (32 creatures within 40 KB/s per Guest and 120 KB/s total). See [step-3.md §5](../sandbox/step-3.md#5-what-could-be-wasted-work).
5. **Real Steam 2-PC test ([steam-testing.md](../steam-testing.md)):** run `RealSteamTests` and one real two-PC Steam invitation (never run yet); fall back to home-network IP `Join` if Steam blocks the evening.

## Unity half of the World

The Lead does these steps on `feat/unity-world` when the Editor can run. Keep the shell off `next-playtest` until Unity has compiled it. The [shell plan](../sandbox/unity-side.md) lists the files and who writes them.

1. Open `./game` on that branch. Compile Runtime and the PlayMode tests, including FishNet's generated code. Resolve import errors and check for missing references. **Check the spawned Lantern Spirit first.** On the owner and the friend's copy, multiply `BoxCollider2D.size` by `transform.lossyScale` on each axis. Both must give the 0.8 × 0.8 Blocks used by `WorldBody` and `WorldSession`. A mismatch affects every move. Run the existing Step 0 movement, Tether, friend and figure tests with the same settings and tolerances.
2. Run both new `TetherTests` in PlayMode. `WorldGroundAndTheThreadUseBlocksUntilLeaving` checks standing, swinging, digging away the anchor, Down through a Platform and returning to the room. `WorldFriendsSeeTheSameThreadAndCanShakeOffAPull` checks both views and the pulled player's jump. These use a World in memory. The transport still needs step 4.
3. Create `Assets/Lantern/Scenes/World.unity` in the Editor with an orthographic camera tagged MainCamera, `FollowCamera` on that camera, one Audio Listener and `GameSceneStart`. Leave the room, Bell, fall trigger and Block colliders out. Add World to the build scene list, keeping StartScreen first and Playable available. Check the existing Lantern Spirit prefab and FishNet's DefaultPrefabObjects list. Save and commit the scene, its metadata and any required Editor changes together.
4. Start the fixed World from StartScreen and join by address from a second copy. Check the FishNet byte bridge (#61), late join, leave, return and save. Force a last save to fail on the Host and check that retry works. Force a Guest save failure as the Host leaves and check that the Guest sees the failure. On both screens check a friend landing on a ramp and a Platform, ducking under a low ceiling and pulling against a wall. Aim by mouse and stick. Dig away a held Block, place one across the line and move up to ground still arriving. Check the hand and the lit end as the camera moves.
5. Run `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests` and `SpiritFigureTests`. Check the plain Chunk meshes and lighting with the `WorldGround` shader, quick bar, digging, pickups and placing a lamp. Check that the `Thread aim` ring (`signs` sheet, `hook-ring`, order 4) fits the target and stays visible over plain Blocks. Repeat over painted Blocks when they arrive. Take the measurements in section 6 of the shell plan. Decision 77 uses the grid for walking. The collider comparison in the earlier #26 trial is a fallback if the grid fails.
6. On the controller, hold RT and dash with RB and then East. Hold LB and throw the thread with LT. On both screens check the pick and axe up, ahead and down. A quick blow should have a short backswing. Check that a hand stays on the thread while digging, the legs keep running, a placed Block gets one open-hand push, and the tool disappears when work stops.
7. Listen on both PCs. Check the local bar, wrong tool, pickup, digging and placing, thread, footfalls and landing. Try Effects at zero, then turn it back up. Leave and rejoin and check for doubled sounds. Lamp touch, loose trickle and loose landing still need Guest events.

### Later work

- World and Character pickers, the Bag, crafting, hammer, painted ground and the Bright and Dim sky (#67).
- **Runtime views & assets not yet in `Resources/`:**
  - Painted Meadow (`docs/design-system/pictures/meadow-*`, 59.3 MB uncompressed → ~15 MB BC7 with multiple-of-4 sides; load one land's sheets at a time; plant night-cooling via night light, not baked colours; oak wood as one finished picture, leaves as parts).
  - First repainting (`docs/design-system/art/meadow-repaint-1`: oak leaves, ordinary Gulp, Crumb) and painted Gulp/Crumb motion (`gulp-crumb-moves.md`, C# waits on Lead's Guest-data answers).
  - First-World pictures (213 drawn) and Reel flight (`#86`), loose falling bodies (`#75` slice 4), all step 1–2 weapon/Mob/boss/Resident/trap pictures (`CLAUDE.md` *"Its picture is still to be written"*), and `docs/design-system/pictures/game-*` (still show lamp heads until Unity renders them).
  - World & trap sounds (`docs/sounds/` files 1–7 wait for user's ears before moving to `Resources/Audio/`).
- **Art Director lighting checks:** lit pictures in the Dim and with no lamp, warm-lamp check on painted Meadow & Gulp/Crumb, yellow flower 15% desaturation check, and oak join/sway/scrolling in motion.
- **Step 4 tickets:** no step-4 tickets until step 3 has been played in Unity ([decision 76](../decisions.md)).
