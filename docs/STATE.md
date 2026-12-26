# State: the goal, and where we are

**Lost the thread? Read this file first.** Then [the team](agents/team.md), [the roster](agents/roster.md) and [the briefs](agents/briefs.md). Full checklist: [goal.md](goal.md); build order: [roadmap.md](sandbox/roadmap.md); numbers: [numbers.md](agents/numbers.md); Unity list: [waiting-for-unity.md](agents/waiting-for-unity.md); later-slice notes: [later-slices.md](agents/later-slices.md).

## 1. The user's goal and orders

**Goal, verbatim (2026-12-24, 17:33)** — carries on 2026-12-23 in [goal.md](goal.md) (QA tests, not friends; user plays the finished game; free Unity cloud allowed):

> Continue leading the team and working on this project (as you are the Producer/Lead) this game project with the "docs\agents\team.md" and here is the full feature terraria has "docs\research\terraria-features.md" that i want to fully adapt in our game.
> Follow mattpocock workflow (SDD, TDD and more) and ill leave the decisions to you since i trust you. I think its better also to have docs/STATE.md where we can save the current state. I also want you to Save this goal in STATE.md to retrieve whenever it will be lost.

**Standing goal, verbatim (2026-12-26, 07:30; first given 2026-12-25, 17:00):**

> Continue leading this project with Assistant Producer and the team in docs/agents/team.md (following docs/STATE.md, docs/goal.md, and Matt Pocock's SDD/TDD/code-review flow).
> Keep the whole roster moving, not just programmers and QA:
> - Check all roles every cycle and keep our safe RAM cap (up to 6 active roles while >1 GB RAM is free) filled with real unblocked work—no busywork.
> - Rotate in idle roles (Art, Art Director, UI/UX, Sound, Writer, Game/Level Designer, Designer) on upcoming assets, audio, UI, writing, and next-step specs. You have my approval to unblock any pending art/design decisions.
> - Delegate tickets instead of coding them yourself when a specialist is free; have Assistant Producer track idle roles and checks.

What it means day to day:
- Whole roster in motion (not only programmers and QA), up to 6 active roles while > 1 GB memory is free, real work only, no busywork.
- Producer decides, unblocks, delegates to free specialists and merges; Assistant Producer keeps [roster.md](agents/roster.md) and checks proofs. **Pending decisions on art and design are approved for the Producer to settle.**

**User's standing orders:**
- **2026-12-24 — Variety, no gloomy single theme:** every Biome is a land of its own with its own Mobs, boss, weapons, colours and mood ([decision 68](decisions.md), [variety.md](sandbox/variety.md)).
- **2026-12-24 — Masks and hands:** dark metal mask with a living flame behind it and simple glowing hands ([decisions 67, 73](decisions.md), [new heads](concepts/heads/README.md)).
- **2026-12-25, 00:07 — Lands & creatures:** lands approved; creatures far less plain, all Terraria lands plus six of our own ([decisions 69, 70](decisions.md), [creatures.md](sandbox/creatures.md)).
- **2026-12-25 — All of Terraria's slots:** not only three Armour places; every player slot settled in [gear-and-growing.md](sandbox/gear-and-growing.md#every-place-a-player-has) against [terraria-features.md](research/terraria-features.md).
- **2026-12-25, 18:28 — Silksong style (verbatim):** *"Remember that all designs should be same visual design with Silk Song"* ([decision 74](decisions.md), [style.md](design-system/style.md), trial approved 2026-12-26).

## Where we are

As of **2026-12-26, 15:35** on `next-playtest` (`1c2921e4`; full `rules` run `51915750818` in progress). **The Unity half of the World is now underway** ([unity-side.md](sandbox/unity-side.md), [decision 77](decisions.md)): U1 (`feat/feel-world` + `-2`), plain Block colours, first-World sheets, dig-and-place art, pacing check and first-evening sound clips are merged.

**Wave 1–3 rules (U2–U8) are built; U4b and U10 are in work, and the Unity shell (`feat/unity-world`, U9 + S1–S5) stays off `next-playtest` until Unity compiles it.** Every Terraria line is mapped in [coverage-user-list.md](sandbox/coverage-user-list.md); open issues are audited in [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** rules, U1 fixed World, 48 BC7 cut sheets, plain colours, dig/place art and single sound clips merged; **U2–U10 & Unity shell in flight, nothing compiled in Unity yet**.
- **Step 2 (First lands & home):** nearly all rules merged (`Messages.Version` 52, World file 15), plus painted Meadow, Gulp/Crumb motion, flattened lamp/Workbench/Scrap heap, wireframes with masks and sounds 1–6.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, screens and trap sounds merged ([decision 75](decisions.md)); `3C.1–2` (traps), `3F.1`/`3F.3` (Forge 3 & crafting page) and `3S.1`+`3S.2` slice 1 (live Chunks) merged.
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and QA | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`1c2921e4`) | Merged since 14:40: live Chunks, `3F.3` crafting page, U1 (`feel-world` 1–2), plain Blocks, first-World sheets 1–2 & flattened three, dig-and-place art, first-evening sound clips, pacing | **52**, World **15** | Merged joins green, QA PASS | Full `rules` run `51915750818` (in progress) |
| `merge/gulp-gate` (`67938641`) | Gulp's garden gate guards on Host + `MobHit` (`#69`) | **53**, World **15** | QA PASS; `rules` `51915846778` running | Recount `51915817141` (`count/gulp-gate-3`); then merge & close `#69` |
| `feat/grid-mover` (`a439a5c1`), `feat/world-session` (`dc58ab7d`), `feat/chunk-looks` (`bea418c5`) | U2 grid mover, U3 session & saver, U4 Chunk views/looks | no change | Green, QA PASS | Queued `breaks`: `51915750791`, `51912714523`, `51915754501` |
| `feat/world-hand` (`fd272f49`), `feat/thread-on-blocks` (`900cd8ab`), `feat/light-picture` (`0d381061`) | U5 hand, U6 thread on Blocks, U7 light picture | no change | QA PASS; U5 & U7 green, U6 `51915694739` running | U6 `rules` green, then counts (not started) |
| `feat/world-bar` (`fdb5878a`) | U8 quick bar & picking up (`#44`) | no change | Mend pushed; `rules` `51915981913` running | Green run, QA re-check, count |
| `feat/plain-looks` (`cde052c6`) | U4b open doors, slopes, half Blocks, bare soil (includes `art/plain-blocks-2` `a60439c6`) | no change | In work (Gameplay Programmer) | Finish, green run, QA PASS, count |
| `feat/friend-digs` (`da80242c`) | U10 friend sees dig & place + 6 `SpiritMove`s (`#41`) | **53** (res. **54**) | In work (Item Programmer, TDD tests first) | Code (`Version 54`, req `201`, msg `149`), green run, QA PASS, count |
| `feat/unity-world` (`2d1e1cc2`) | Join of U1–U8 + U9 & Unity shell S1–S5 (`unity-side.md §8`) | **53** | In work (Lead Programmer; shell files assigned) | S1–S5, U9, U4b/U10 join, real Unity compile (never merge uncompiled) |
| `docs/map-and-delivery-redesign` (`3f0a0d96`) | Redrawn Sunk City delivery, World map & Great Lamp travel screens | docs only | Pushed by UI/UX (`screens-three.md` + 5 PNGs) | Review and merge |

## 4. Working now, and next when a place is free

Accounts and idle timestamps live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now (6 of 6; 5 once Assistant Producer ends):** Producer (`waiting` on GitHub); Lead Programmer (`feat/unity-world`: join, U9, S2); Gameplay Programmer (`feat/plain-looks` U4b, then S1 & S3); Item Programmer (`feat/friend-digs` U10, then S4 & S5); Art Director (Crumb's stall via `codex` painter); Assistant Producer (`docs/state-unity-half`).
- **Next when a place and > 1 GB memory are free:** QA Tester (re-check U8 `feat/world-bar`, then U4b, U10 and shell reviews); Artist (cut Crumb's stall once Art Director passes it); Game Designer / Art Director (review `docs/map-and-delivery-redesign`).
- **Waiting / later:** Rule briefs `b`–`e` wait until after the Unity half unless a slot would stay empty. Writer returns **2026-12-27, 13:00** ([Brief h](agents/briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps)).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Refill painting credits:** all three `codex` accounts are empty since 2026-12-26 09:28; only `codex` can paint new raster sheets ([painter's queue](agents/later-slices.md#painters-queue--artist-follow-ups)).
4. **Approve deleting ~310 old branches:** merged and finished `count/*`/`check/*` branches on GitHub await your yes; nothing is deleted before then.
5. **Story answers before step 5:** which boss changes the World (*Long Patience* in `design.md` vs recommended *Long Herd* in newer sheets), and great wave only far out at the Shores ([story-lands.md](sandbox/story-lands.md)).

## 6. Rules for working and merging

- **No Unity and no `dotnet` on this PC** ([decision 56](decisions.md)): run all rule tests on GitHub (`gh workflow run rules.yml --ref <branch> -f only=WorldTests`, ~2 min). Never use `git fetch --depth`.
- **Slots & memory:** at most 6 roles active at once; nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`). Non-code roles go first when they have real unblocked work; no busywork.
- **Order of a merge:** (1) rules green on Linux & Windows; (2) independent QA PASS; (3) mutation counts by hand, at most 3 at a time (`breaks.yml -f list=<name>`, push merge-ins with `[skip ci]`; `Folder.cs` also runs `folder-windows`); (4) merge; (5) `python tools/break_rules.py --fits`; (6) full rules run of merged branch.
- **Count cutoff rule:** a count cut off at 180 min is "cancelled", not counted; counts before 2026-12-25 15:20 that timed out prove nothing ([7 old entries in later-slices.md](agents/later-slices.md#notes-for-later-code-slices)).
- **GitHub API (5000/hr shared):** wait loops poll at most every 3 minutes, one watcher per run; read each log once into a file. At rate limit, wait (`git` still works).
- **Unity's first-day list:** see [waiting-for-unity.md](agents/waiting-for-unity.md) and [first-unity-playtest.md](sandbox/first-unity-playtest.md) (compile/import 48 mask sheets & PlayMode tests, 8 mask checks, turf benchmark ≤ 2 ms / 4 ms, `#26` colliders & load, real Steam 2-PC test).
- **Public repository ([decision 44](decisions.md)):** nothing private in code, docs, tickets or commits. The Producer updates this file on merges, starts and order changes; history stays in tickets and Git.
