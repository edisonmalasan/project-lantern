# Open GitHub tickets — truth against `next-playtest` and the Unity half

Checked on **2026-12-26, 15:35** against GitHub open issues, `origin/next-playtest` (`1c2921e4`), the Unity-half branches (`U1`–`U10`, `feat/unity-world`), and [STATE.md](../STATE.md). **Rule:** nothing is closed before it has run in Unity, unless its text asks only for rules.

## Step 1 & Unity-half tickets (`U1`–`U10` in [unity-side.md](../sandbox/unity-side.md))

None of these can be closed yet: every Step 1 ticket (`#38`–`#44`) requires running in Unity over 150 ms / 2% loss with PlayMode tests and real time logged.

| # | Title | Filled by (`U1`–`U10` & branches) | What still lacks before it can be closed |
|---|---|---|---|
| [#38](https://github.com/edisonmalasan/project-lantern/issues/38) | A World of Blocks you can run and dash in | **U1** (`feat/feel-world` 1–2, merged), **U2** (`feat/grid-mover`, count queued), **U4/U4b** (`feat/chunk-looks`, `feat/plain-looks`), **U9** (`feat/unity-world`) | **S2** (movement in World), **S3** (Chunk meshes), **D1–D2** (compile in Unity, 10-min random run with no snag/pass-through, slopes/steps per decision 77, < 2 ms per Block change, old flat-ground movement PlayMode tests pass, 150 ms / 2% loss co-op, real time logged) |
| [#39](https://github.com/edisonmalasan/project-lantern/issues/39) | A friend joins the World late and never falls through | **U3** (`feat/world-session`, count queued) + merged `ChunkSender`/`ArrivedChunks`/`merge/live-chunks` | **S1** (FishNet byte bridge, start button, World scene), **D1–D2** (late Guest stands in World within 5 s over 150 ms / 2% loss, dashing into unarrived ground waits, fight news not held up, PlayMode tests) |
| [#40](https://github.com/edisonmalasan/project-lantern/issues/40) | The thread holds Blocks | **U6** (`feat/thread-on-blocks`, `rules` running, count not started) | **S2** (`LanternTether` & `ThreadLook` wired to `ThreadHand` & `CellCast.First`), **D1–D2** (swing on stone ceiling, refused on rubble/silt, friend sees right Block, Step 0 hooks & Tether PlayMode tests pass, 150 ms / 2% loss + save/load) |
| [#41](https://github.com/edisonmalasan/project-lantern/issues/41) | Dig and place Blocks together | **U5** (`feat/world-hand`, QA PASS, count not started), **U10** (`feat/friend-digs`, in work) | **S4** (controls & aim frame), **S5** (first-evening sounds), **D1–D2** (no dupe when two dig same Block, cells match within 1 s, placed Block never traps player, thread drops when dug, human says digging feels instant, PlayMode tests) |
| [#42](https://github.com/edisonmalasan/project-lantern/issues/42) | Leave the World and come back to it | **U3** (`feat/world-session` & `Saver`, count queued) | **S1** (scene & FishNet close/rejoin), **D1–D2** (close/load matches every cell & character, mid-save crash keeps World intact, Guest takes character to another World, damaged-file fallback, PlayMode tests) |
| [#43](https://github.com/edisonmalasan/project-lantern/issues/43) | Dark below, lamps above | **U7** (`feat/light-picture`, QA PASS, count not started) | **S3** (`WorldLight` texture upload & ground shader), **D1–D2** (cave lit per sheet, dug hole lets light in at once, circle grows with Light, attack warnings readable in full darkness, light fits inside 2 ms Chunk budget, PlayMode tests) |
| [#44](https://github.com/edisonmalasan/project-lantern/issues/44) | Dug Blocks drop, and you carry them | **U8** (`feat/world-bar`: quick bar & `PickingUp`, mend `rules` running) | **S4** (`WorldBarView` & flying drops), **Bag screen & actions** (close on hit; move, halve, favourite, sort with mouse & controller — not in evening 1), **D1–D2** (10-min bad-connection no-dupe/no-loss, reload, PlayMode tests) |
| [#26](https://github.com/edisonmalasan/project-lantern/issues/26) | Two friends dig in one small World over a slow connection | Measurements moved to **D2** ([unity-side.md §6](../sandbox/unity-side.md#6-measure-first-in-unity)); decision 77 picks `GridMover` over Block colliders | Compiled shell + real 2-PC / 150 ms / 2% loss Unity build measurements |
| [#37](https://github.com/edisonmalasan/project-lantern/issues/37) | Step 1: the first World that can be dug (parent) | Rules & U1 merged; U2–U10 & shell in flight | `#38`–`#57` and QA pass in the running Unity game |
| [#45](https://github.com/edisonmalasan/project-lantern/issues/45), [#46](https://github.com/edisonmalasan/project-lantern/issues/46), [#47](https://github.com/edisonmalasan/project-lantern/issues/47) | Craft & store (`#45`), New World from seed (`#46`), Falling & getting up (`#47`) | **Not filled by U1–U10** (`3F.3` crafting page, World maker & falling rules are merged) | Unity Bag/craft/chest UI (`#45`), New-World UI & < 20 s PC timing (`#46`), falling damage/revive in World (`#47`), plus `#48`–`#60` Unity views |

## Open tickets `#61` to `#97`

### (a) Ready to close now — rules-only and all merged (1 ticket)

Twelve rules-only tickets (`#62`, `#63`, `#66`, `#68`, `#71`, `#72`, `#80`, `#85`, `#87`, `#88`, `#89`, `#90`) were closed on 2026-12-26. One more is now done and ready to close:

| # | Title | Code & break proof on `next-playtest` (`1c2921e4`) | Notes |
|---|---|---|---|
| [#97](https://github.com/edisonmalasan/project-lantern/issues/97) | Rules: Pin organ in a test cellar (step 3, 3C.1) | `PinOrgan.cs`, `WorldTraps.cs`, `pin-organ.toml` (75/75), `trip-thread.toml` (57/57); merged at `913ec819` | Ticket text is rules-only (explicitly leaves Host, maker, wiring, pictures to later slices); **close now** |

### (b) Rules merged, something named still open (7 tickets)

| # | Title | Merged rules on `next-playtest` | What is still open |
|---|---|---|---|
| [#61](https://github.com/edisonmalasan/project-lantern/issues/61) | What Host and Guest tell each other about the World | `WorldHost`, `WorldGuest`, `Messages`, `ChunkSender`, `merge/live-chunks` | Done when names: *"Later, in Unity: the same over FishNet, with 150 ms round trip and 2% loss"* (**S1** + **D2**) |
| [#64](https://github.com/edisonmalasan/project-lantern/issues/64) | Variety as Terraria has it: every Biome a land of its own | Big table, QA count, user yes, lists & rules for 5 lands merged | Done when names: *"the first playable World has the green start, the city and at least two more lands with their own Mobs"* (waits for Unity World) |
| [#67](https://github.com/edisonmalasan/project-lantern/issues/67) | Rules: the Bright and the Dim (step 2, 2A) | `WorldClock`, `SpawnClock`, saved & sent | Done when names: *"in Unity: you see the Dim fall, more Mobs come, and a friend who joins sees the same hour"* (evening 1 stays Bright) |
| [#69](https://github.com/edisonmalasan/project-lantern/issues/69) | The Gulp: hopping, and it is what it ate | Everything except the Host gate (`Hop`, `Gulp`, `LuckyRun`, `WorldHost.Gulps`) | `merge/gulp-gate` (`67938641`, `Messages 53`) has `rules` `51915846778` & recount `51915817141` running; **close once merged** |
| [#74](https://github.com/edisonmalasan/project-lantern/issues/74) | Great-Uncle Gulp: he takes the shape of the hole you dug | Fight, saves, gifts, boat, Soft Landing and all 4 weapons merged | Kept open for 3 small rule pieces (`CLAUDE.md`): Ten Drops (more drops on a thread, Big Spark), Pond on a Stick (Springy & Round heads), Little Uncle (ball-hole still gives a hill) |
| [#75](https://github.com/edisonmalasan/project-lantern/issues/75) | Rules: sand and rubble fall | Slices 1 & 2 (`LooseGround`, `LooseFalls`, `WorldHost.LooseGround`) | Slice 3 (dedicated falling-piece message + body in the way) and Slice 4 (Unity bodies & picture) |
| [#81](https://github.com/edisonmalasan/project-lantern/issues/81) | Rules: the ground of the Whitewood and the Singing Dunes (2a) | Slices 1–3 (`Ice`, `Slide`, `Fir`, `Palm`, `Cactus`, `FrostMint`, `Saltwort`) | Slice 3 names **birch** (absent from `ObjectType.cs`) and **cactus pricking** (not in code yet) |

### (c) In work — slices still unbuilt or unmerged (6 tickets)

| # | Title | Merged so far on `next-playtest` | Still open / in flight |
|---|---|---|---|
| [#91](https://github.com/edisonmalasan/project-lantern/issues/91) | Rules: what the lands give, seven weapons and the finds (2j) | Slice 0 (`ThreadMoves`, `ThreadSpark`), `Icicle`, `ThighBone`, `SnowRoller`, `CamelSpit` | `ColdNose`, `Conker`, `LongSting` and the three land-finds slices |
| [#92](https://github.com/edisonmalasan/project-lantern/issues/92) | Rules: somebody is knocking, Crumb's way home (2G) | `2G-1`..`2G-4` merged (`WorldResidents`, `ResidentWays`) | `2G-5` (falling, boss send-home, returning at Bright — [Brief e](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return)) |
| [#93](https://github.com/edisonmalasan/project-lantern/issues/93) | Rules: Nobody Home, the house that sits down (2L) | `2L-1`..`2L-4` (shutters, stove/Slam, Gust, Cough) merged | `2L-5` (furnishing clocks — [Brief c](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks)), `2L-6` (Fetch & Sit), `2L-7` & `2L-8` (conversion & gifts) |
| [#94](https://github.com/edisonmalasan/project-lantern/issues/94) | Rules: Crumb's shop (2H) | Slices 1 & 2 (`Prices`, shop counter `1b5be021`) merged | Slice 3 (swap — [Brief d](briefs.md#d-extra-worker-shop-94-slice-3-the-swap)), Slice 4 (take back/hits/2 players), Slice 5 (live Crumb) |
| [#95](https://github.com/edisonmalasan/project-lantern/issues/95) | Rules: paint on Blocks and back walls (2K) | Slices 1 & 2 (`Painting`, `paint.toml`, `paint-2.toml`) merged | Slice 3 (Host/Guest stroke messages & refusal rollback), Slice 4 (tools with pot & Peg) |
| [#96](https://github.com/edisonmalasan/project-lantern/issues/96) | Rules: the Lost Postman (2T) | Slices 1 & 2 (`LostPostman`, `WorldHost.Postman`) merged | Slices 3–6 (carry/deliver to door, map letter chest, Returned Post mark, Night odds) |
