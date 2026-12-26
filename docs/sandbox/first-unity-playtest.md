# First Unity playtest: steps 1 to 3

Written 2026-12-26 by the Game Designer (AI) for the first time our World rules run inside Unity. Plain English, usable by a developer new to Unity. [The approved design](../design.md), [the Step 0 playtest guide](../playtest.md) and [STATE.md](../STATE.md) stand untouched.

**What this first evening answers.** Does it feel good to dig through soft earth, swing between oaks and Firm Blocks with the Tether, build a small lit Base before the Dim falls, and come home to it with a friend? We are testing whether digging, building, swinging and coming home make two players lean forward and name what they want to try tomorrow — not whether every bug is gone. Every rule of steps 1 and 2 has passed automated tests without Unity, so this evening is our first honest look at how those rules feel in our hands.

## 1. Before anybody plays

**The most important finding (checked in code, not guessed): no World can be seen in Unity yet.** Today's Unity project runs only Step 0 (the Bell boss room):

- **Scenes (`game/ProjectSettings/EditorBuildSettings.asset`, `game/Assets/Lantern/Scenes/`):** only `StartScreen.unity` and `Playable.unity` exist. There is no World scene.
- **Menu and connection (`game/Assets/Lantern/Runtime/StartScreen.cs`, `GameSession.cs`, `GameSceneStart.cs`):** `StartScreen` offers only Play, Address, Join, Settings and Quit — no New World, Load World or Character picker. `GameSession` always opens `Playable` with `MaxPlayers = 2`, and `GameSceneStart` adds only `PauseMenu`, `RoomBoss` and `GameSound`.
- **Runtime and drawing (`game/Assets/Lantern/Runtime/`):** zero Runtime scripts reference `WorldHost`, `WorldGuest`, `WorldMaker`, `SavedWorld`, `Block`, `Chunk`, `Bag`, `Recipe`, `WorldRooms`, `WorldResidents` or `WorldTraps`. The only four Runtime files importing `Lantern.Rules` are `Figure/SpiritFigure.cs`, `Figure/SpiritPictures.cs`, `Hud/PlayerDisplay.cs` and `Hud/SpiritIdentity.cs` (for player masks). Missing before a World appears on screen: a World scene, a FishNet bridge sending `WorldHost`/`WorldGuest` bytes, a Chunk/Block/back-wall/light/turf renderer with 2D colliders, World input (dig, place, quick bar, Bag, craft, Use) and Runtime views for Mobs, Residents, chests, lamps, stations and traps. All 54 PlayMode tests (`game/Assets/Lantern/Tests/PlayMode/`) test Step 0 only.
- **Resources (`game/Assets/Lantern/Resources/`):** holds only Step 0 prefabs (`BellBoss`, `BossArena`, `TestRoom`, `LanternSpirit`, `LanternNetwork*`), Step 0 audio, Step 0 drawn sheets and the 48 new `Figures/` mask sheets (never compiled or imported in Unity yet). None of the painted Meadow sheets (`docs/design-system/pictures/meadow-*`, `docs/design-system/art/meadow-repaint-1`), first-World pictures or World/trap sounds (`docs/sounds/`) are in `Resources/` yet.

### Ordered checklist before the evening (from [STATE.md](../STATE.md) and [unity.md](../design-system/unity.md))

1. **User (5 min, no Unity):** listen to the 5 short questions in [docs/sounds/README.md](../sounds/README.md) with headphones; free the PC (or confirm Unity Cloud) and push/pull before opening Unity.
2. **Programmer + QA:** run `python tools/unity.py` once to compile the 48 `Figures/` mask sheets and the never-compiled `feat/mask-figures` PlayMode tests (`SpiritFigureTests.cs`, `SpiritLookTests.cs`), fix any compile or import error, and finish Step 0's clean run and zip (`#13`).
3. **QA + Artist (User watching):** run the 8 mask checks from [STATE.md](../STATE.md) in `StartScreen` and `Playable`: (a) flame flicker while standing, running and turning; (b) player names legible over bright sky and snow; (c) tall flames behind hooks, the Bell and walls, with a friend's mask in front of your fire; (d) fire ducks and figure crouches under low ledges with nothing poking through; (e) own marker sits just above the fire and the thread leaves the hand, never inside a wall; (f) hit flash lights body and fire; (g) draw calls and texture memory with 2 players (28.5 MB for four is calculated).
4. **Programmer (development build, 1920 × 1080, not the Editor):** measure painted-Meadow turf rebuild after digging ([unity.md](../design-system/unity.md#to-measure-on-the-first-day-unity-may-run) — 100 single digs, then 20 nine-Block digs; **fail if worst > 2 ms for 1 Block or > 4 ms for 9**), plus `#26`'s 2D collider and Chunk-load check.
5. **Programmer + Artist:** wire the **minimum World slice in Unity** (from `#38` on): a World scene and StartScreen entry (New/Load World), FishNet byte bridge for `WorldHost`/`WorldGuest`, Chunk/Block/back-wall/light drawing and 2D colliders, dig/place/Tether-on-Blocks/quick-bar/Bag/craft/Use input, and readable views for Meadow Mobs, Crumb, chests, lamps, stations and Nobody Home.
6. **QA + User (two PCs):** run the 5-minute `RealSteamTests` check and the two-PC invitation test in [Testing Steam invitations](../steam-testing.md) (no real Steam connection has ever run). If Steam blocks the evening, fall back to home-network IP `Join`.

## 2. The evening in short parts (about 50 to 60 minutes)

Pace follows [the first two hours](first-two-hours.md). Watch without helping; step in only if the game breaks. Keep a prepared mid-World save (Forge 2 and a room built) ready for Part D so the evening never stalls on brass digging.

### Part A — Alone: Dig, swing and set up camp (12–15 min; Bright 1)
- **Do:** Start a new Small World alone. Break Scrap heaps, fell a tree, make a Workbench, dig down when Crumb knocks (minute 4), swing across oaks and Firm Blocks with the Tether, and build a lit room before Dim 1 (minute 15).
- **Good answer:** Digging feels crisp yet slower than running; the Tether catches overhead oaks and Firm Blocks without snagging the floor; the player hears Crumb's knock and starts a Base without asking "what now?".
- **Bad answer → change:** Digging feels sluggish or outruns walking → `Digging.LooseSpeeds` / `FirmSpeeds` (`game/Assets/Lantern/Rules/Digging.cs`). Tether snags the floor or flickers between Blocks → `ThreadAim.RoughlyAbove` / `Choose` (`game/Assets/Lantern/Rules/ThreadAim.cs`) or `TetherSettings` (`game/Assets/Lantern/Runtime/Tether/TetherSettings.cs`). 1-Block tunnels feel like stairs → `docs/sandbox/world.md` §1 (1-unit Block feel). Bright 1 drags → `WorldClock.BrightLasts` (`game/Assets/Lantern/Rules/WorldClock.cs`, shorten first Bright from 15 to 12 min). A normal shelter fails room rules → `RoomCheck.Least` / `LeastHigh` (`game/Assets/Lantern/Rules/RoomCheck.cs`).

### Part B — Alone: First Dim, coming home and going down (12–15 min; Dim 1 → Bright 2)
- **Do:** Survive Dim 1 (Crowcoats, Owlets, Moles), watch Crumb walk home, visit the crooked house's lit window (Nobody Home), then dig into the Sunk City for brass and lampcaps.
- **Good answer:** Dim feels tense and makes the lit Base feel welcoming; attacks are legible in the dark; dropping into the Sunk City feels like a clear shift in light and mood.
- **Bad answer → change:** The Dim feels too empty or overwhelming → `SpawnClock.LitEvery` / `DimEvery` / `DeepEvery` (`game/Assets/Lantern/Rules/SpawnClock.cs`). Caves unreadable or lamps too weak → `Light.DaylightInTheBright` / `DaylightInTheDim` / `Full` (`game/Assets/Lantern/Rules/Light.cs`). Crumb feels sluggish or lost → `ResidentState.StepSeconds` (`game/Assets/Lantern/Rules/ResidentState.cs`). Player falls > 4 times in Dim 1 → stage 1 Mob damage (`docs/sandbox/first-two-hours.md`, `game/Assets/Lantern/Rules/Mob.cs`).

### Part C — With a friend (two PCs): Connect, roam, dig and swing together (12–15 min)
- **Do:** Host invites Guest over Steam ([steam-testing.md](../steam-testing.md); fallback: home-network IP `Join`). Dig side by side, split toward the Whitewood or Dunes edge (21 s run), Tether to each other, pass Light, and — if traps are wired — walk one short Pin organ + Trip thread test World.
- **Good answer:** Joining takes one accept; dug Blocks, placed lamps and moving figures agree on both screens; one player shouts when they hit snow or a trap; both use the Tether on each other without being reminded.
- **Bad answer → change:** Steam invite fails or times out → `GameSession.SteamGiveUpSeconds` / `SteamLobby` (`game/Assets/Lantern/Runtime/GameSession.cs`, `Runtime/Steam/SteamLobby.cs`). Guest digging or pin dodges feel laggy or unfair → `BlockHost.Behind` (`game/Assets/Lantern/Rules/BlockHost.cs`) or `WorldTraps.SlackAlong` / `SlackAcross` (`game/Assets/Lantern/Rules/WorldTraps.cs`). Split-up friend is hard to find → off-screen friend arrow (`game/Assets/Lantern/Runtime/Hud/`, `docs/sandbox/first-two-hours.md`).

### Part D — With a friend: One real fight and coming home (12–15 min)
- **Do:** Craft a stage 2 weapon (or load the prepared mid-World save), wake and fight Great-Uncle Gulp or Old Hush together, revive a Ghost at least once, bring drops home to the Base, and save and reopen the World once.
- **Good answer:** Losing makes them ask for another try; Ghost revive creates real co-op tension; returning to the Base with drops makes them talk about what to build or explore next.
- **Bad answer → change:** Brass digging stalls the evening → Forge 2 bar cost from 8 to 6 (`game/Assets/Lantern/Rules/Recipe.cs`, `docs/sandbox/first-two-hours.md`). Boss feels unfair or too spongy → `UncleHealth.cs`, `BossFight.cs` (`game/Assets/Lantern/Rules/`) or `BellSettings.asset` (`game/Assets/Lantern/Resources/BellSettings.asset`). Ghost revive feels clumsy → `LanternTether.Friend.cs` / `GhostView.cs` (`game/Assets/Lantern/Runtime/`).

## 3. One-page observation sheet (one per evening)

Use beside [the Step 0 sheet](../playtest-sheet.md). Write what players do and say, not interpretations.

```text
Players: ____________  Date: ________  Build zip: __________________  Steam / LAN: ______
[ ] ASKED TO KEEP PLAYING OR NAMED WHAT THEY WANT TO DO TOMORROW (UNPROMPTED)
    Quote: _____________________________________________________________________________

WHAT TO WATCH (tick or tally; record minute of each First)
  Dig & build:  [ ] Dug smoothly   [ ] Placed Blocks/walls without fighting controls   [ ] Built a valid room
  Tether:       [ ] Swung on oaks/Blocks unprompted   [ ] Snagged floor by mistake (tally: ___)
                [ ] Tethered friend / revived Ghost unprompted   [ ] Laughed when Tether went wrong
  Firsts clock (min): Workbench ___ (<=6) | Crumb ___ (<=14) | Tree swing ___ (<=25)
                      Crooked house ___ (Dim 1-2) | City ___ (<=40) | Dim 1 falls: ___ (<=4)
  Longest dull stretch (min): ___ (worry >12)   First "what now?" (min): ___
  Connection / Steam: Invite worked? [ ] Y [ ] N   Visible lag / wrong Block? _______________

FIVE QUESTIONS AFTERWARDS (ask one, wait; never ask "did you like it?" or "was X fun?")
  1. Tell me what happened in your Visit from start to finish.
  2. Which moment stands out most right now?
  3. Was there any point where you were unsure what to do or why something happened?
  4. If you could change one thing about how moving, digging or swinging felt, what would it be?
  5. If we opened this same World again tomorrow, what would you go do first?

VERDICT FOR THIS EVENING
  [ ] CONTINUE: unprompted pull to keep playing or come back tomorrow.
  [ ] CHANGE:   ran cleanly, but flat. Fix first: ______________________________________
  [ ] STOP:     game, save or connection broke. Fix and rerun; do not count this sheet.
```

## 4. What we deliberately do not judge yet

- **Unpainted or placeholder art:** plain or cut World Blocks, Mobs, chests, bag icons and old lamp-head small faces in menus (Lands are being repainted one at a time in the Silksong style; painting accounts are paused).
- **Missing or unmixed World sounds:** only Step 0 Bell-room audio is in `Resources/Audio/`; the new digging, Mob and trap sounds in [docs/sounds/README.md](../sounds/README.md) wait for the user's ear check.
- **Step 4 and unbuilt step 3 slices:** water, swimming, fishing, cooking, crops, the Throat, Locked Library, Tunings, Saved sets, Gentle, `3C.2b` (hammer disarming, thrown things on untied organs, boss traps), the full 2000 × 600 maker (`3a`) and 4-player bandwidth (`3S.2`).
- **Late economy or 4-player scaling:** brass/iron curves past minute 60 and 3–4 player balance wait until `GameSession.MaxPlayers` is raised past `2`.

## 5. Open questions for the Producer

Ordered by what depends on them most. Small choices settled here: four 10–15 min parts with a prepared mid-World save for Part D; keep `docs/playtest-sheet.md` for Step 0 and use section 3 above for the World; track only the six fastest Firsts on the one-page sheet so the observer can watch instead of clocking ten rows.

1. **First Unity milestone (blocks the schedule):** **A.** Run Step 0 (`Playable.unity`) with the new masks, real Steam 2-PC test and the 1-screen turf benchmark on day 1, then run Parts A–D as soon as the thin Meadow + Sunk City World slice (`#38+`) lands; **B.** Hold all playtesting until the full Step 1–2 World Runtime bridge is built. **Recommendation: A** — unblocks mask, Steam and turf risks immediately.
2. **Art bar for the first World slice:** **A.** Wire plain or cut Meadow Blocks first to test digging, light and Tether feel while running the painted-turf benchmark in parallel; **B.** Wait for painted Meadow sheets (`meadow-*`) in `Resources/` before running Parts A–B. **Recommendation: A** — feel comes before paint.
3. **Player count for this first evening:** **A.** Keep `GameSession.MaxPlayers = 2` for this two-PC evening, and raise to `4` for the `#26` / `3S` load pass; **B.** Raise `MaxPlayers` to `4` before this evening. **Recommendation: A** — matches the two-PC setup and keeps risk small.
4. **Steam fallback on the evening:** **A.** If real Steam invitations fail on day 1, log the Steam logs and run Parts C–D over home-network IP `Join` so feel feedback is not lost; **B.** Stop the evening and fix Steam first. **Recommendation: A** — separates feel testing from Steamworks quirks.
