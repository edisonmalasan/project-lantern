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

## Unity half of the World (not begun yet)

Checked in code on 2026-12-26: today's Unity project runs only Step 0 (`StartScreen.unity` and `Playable.unity`). Zero Runtime scripts reference `WorldHost`, `WorldGuest`, `WorldMaker`, `SavedWorld`, `Block`, `Chunk`, `Bag`, `Recipe`, `WorldRooms`, `WorldResidents` or `WorldTraps`. The Lead writes `docs/sandbox/unity-side.md` after `3S.2` slice 1 to split this into engine-free testable pieces and a thin Unity shell:

- **World scene & StartScreen entry** (New/Load World, Character face picker, `#38`+).
- **FishNet byte bridge** carrying `WorldHost`/`WorldGuest` messages (closes `#61` Unity criterion).
- **World rendering & input:** Chunk/Block/back-wall/paint/light/turf drawing with 2D colliders; dig, place, hammer, Tether-on-Blocks, quick bar, Bag, craft, Use, and Bright/Dim sky (`#67`).
- **Runtime views & assets not yet in `Resources/`:**
  - Painted Meadow (`docs/design-system/pictures/meadow-*`, 59.3 MB uncompressed → ~15 MB BC7 with multiple-of-4 sides; load one land's sheets at a time; plant night-cooling via night light, not baked colours; oak wood as one finished picture, leaves as parts).
  - First repainting (`docs/design-system/art/meadow-repaint-1`: oak leaves, ordinary Gulp, Crumb) and painted Gulp/Crumb motion (`gulp-crumb-moves.md`, C# waits on Lead's Guest-data answers).
  - First-World pictures (213 drawn) and Reel flight (`#86`), loose falling bodies (`#75` slice 4), all step 1–2 weapon/Mob/boss/Resident/trap pictures (`CLAUDE.md` *"Its picture is still to be written"*), and `docs/design-system/pictures/game-*` (still show lamp heads until Unity renders them).
  - World & trap sounds (`docs/sounds/` files 1–7 wait for user's ears before moving to `Resources/Audio/`).
- **Art Director lighting checks:** lit pictures in the Dim and with no lamp, warm-lamp check on painted Meadow & Gulp/Crumb, yellow flower 15% desaturation check, and oak join/sway/scrolling in motion.
- **Step 4 tickets:** no step-4 tickets until step 3 has been played in Unity ([decision 76](../decisions.md)).
