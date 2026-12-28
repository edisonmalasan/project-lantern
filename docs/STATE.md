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

As of **2026-12-28, 12:00** on `next-playtest` (`d7a6d5a7`; `rules` `52216693869` green at `08024676`, later docs only). **Merged since 09:36:** U2, U6, U4b, U5, U8, U10 (`Messages 54`), S5 `world-cues` (`55`), `design-pages-agree` (1 & 2, `#81` birch cut), `words-agree`, `art-ui-verdict` & `playtest-pages`.

**`feat/unity-world` (`cd558e8a`) joins today's merges, `feat/shell-fixes` (count `52215207064` clean) and the Give Light line (`18334aaf`)** (`rules` `52218239253` & `figures` `52218239392` green; **still never compiled in Unity**). See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5` `world-cues`), 54 BC7 sheets to copy (`34+20`), plain colours, dig/place & step-2 UI art, shell UI & words merged; **shell (`cd558e8a`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **55**, World file **15**; `#92` `crumb-return` `56`, `#94` slices 3–4 & `#93` slice 5 reviewed and waiting on counts; `#81` birch cut), step-2 words & UI art, painted Meadow, Crumb's stall, Meadow Mob moves & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, redrawn map/delivery screens, reviewed `words-step-3.md` + shelf keys, trap sounds, `3C.1–2`, `3F.1`/`3F.3` & `3S.1`+`3S.2` slice 1 merged; `3f.1` (`feat/orchard-spread`) in work ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`d7a6d5a7`) | Merged: U2, U4b, U5, U6, U8, U10 (`54`), S5 `world-cues` (`55`), `design-pages-agree` (1 & 2), `words-agree`, `art-ui-verdict`, `playtest-pages` | **55**, World **15** | `rules` `52216693869` green (`08024676`) | Next counts (`art/warning-tint-rule` closed without merge; `wip/screens-three-final-words` `b83a0569` saved unfinished) |
| `feat/shop-take-back` (`0f44c897`) | `#94` slices 3 & 4 (swap + take back/60 s); `wip/shop-take-back` used up | no change (`53`) | Producer PASS; `rules` `52219927778` running | `shop` count `52211315128` missed 1 (test added); `shop-take-back` `52218097450` queued |
| `feat/crumb-return` (`eb22d47d`) | `#92` `2G-5` Crumb return & sent-home flag (**closes `#92`**) | **56** | Green `52202512863`, Lead PASS | Count `52216621439` queued |
| `feat/nobody-furnish` (`8a2da6c1`) | `#93` slice 5 Nobody Home furnishing clocks + 2 QA Cough notes | no change (`53`) | Green `52217088120`, Producer PASS | Count not started |
| `feat/unity-world` (`cd558e8a`) | Full evening-1 shell (all merged pieces, `shell-fixes` count `52215207064` clean, Give Light line) | **55** | `rules` `52218239253` & `figures` `52218239392` green | Real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now (5 of 6; 4 once Assistant Producer ends):** Producer (code reviews, counts, merges); Gameplay Programmer (`feat/orchard-spread`, `3f.1`); Art Director (running next); Level Designer (running); Assistant Producer (`docs/state-1228-4`).
- **Free now:** Game Designer (`11:58`, `playtest-pages` & `design-pages-agree-2` merged) & Writer (`11:53`, `words-agree` merged) — no unblocked step-2/3 jobs now.
- **Next ready briefs (Gameplay, 0 helpers):** [`#94` slice 5](agents/briefs.md#1a-gameplay-programmer-next-1-94-slice-5-live-crumb-shop-seam) (closes `#94`), then [`#93` slice 6](agents/briefs.md#1b-gameplay-programmer-next-2-93-slice-6-nobody-home-fetch-and-sit) (`#81` cactus closer noted).
- **Next ready briefs (Art Director, 0 helpers):** [Whitewood & Dunes art brief](agents/briefs.md#2a-art-director-next-1-step-2-whitewood-and-dunes-art-brief), then [bosses & traps art brief](agents/briefs.md#2b-art-director-next-2-step-2-bosses-and-step-3-traps-art-brief).
- **Next ready briefs (Sound Composer on `2026-12-30`, 0 helpers):** [cut trap clips](agents/briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips), then [step-2 home sounds](agents/briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds).
- **Paused (8 roles):** Sound Composer until `2026-12-30, 03:00`; Game Director (~5 days from `2026-12-28`); Lead Programmer & Artist since `09:39`; Item Programmer, UI/UX Designer & painter since `09:32`; QA Tester & Marketing paused.

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Paused roles & painting:** Lead Programmer & Artist paused since `2026-12-28, 09:39`; Item Programmer, UI/UX Designer & painter paused since `09:32` ([painter's queue](agents/later-slices.md#painters-queue--artist-follow-ups)); Game Director paused (~5 days from `2026-12-28`); Sound Composer paused until `2026-12-30, 03:00`; QA Tester & Marketing paused ([roster.md](agents/roster.md)).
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
