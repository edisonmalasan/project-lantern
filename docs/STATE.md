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

As of **2026-12-28, 13:20** on `next-playtest` (`503415a4`; `rules` `52227862869` green). **Merged since 12:00:** `feat/crumb-return` (`#92` closed, `Messages 56`, `52226286830` green), `feat/shop-take-back` (`#94` slices 3–4, `52218097450` clean), `art/plain-door-and-oak`, `art/bag-icons-flat`, `docs/art-side-lands` (brief 2a), `docs/names-step-3` (all 3 trap names stay).

**`feat/unity-world` (`3aed95f6`, `Messages 55`) adds wall/Block help, device checks and 36 shell mistakes** (`rules` `52224604763` green; **still never compiled in Unity**; needs merge-in of `503415a4`). See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), 54 BC7 sheets (`34+20`), sealed plain Door & flat bag icons merged; **shell (`3aed95f6`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **56**, World file **15**; `#92` **closed**; `#94` slice 5 & `#81` cactus pricks in work; `#93` slice 5 in count), step-2 words/UI art, Whitewood/Dunes art brief, painted Meadow, stall, Meadow Mob moves & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, trap names cleared, redrawn screens, reviewed `words-step-3.md` + shelf keys, trap sounds, `3C.1–2`, `3F.1`/`3F.3` & `3S.1`+`3S.2` slice 1 merged; `3f.1` (`feat/orchard-spread`) in count ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`503415a4`) | Merged: `#92` closed (`56`), `#94` slices 3–4, `art/plain-door-and-oak`, `art/bag-icons-flat`, `art-side-lands`, `names-step-3` | **56**, World **15** | `rules` `52227862869` green | Three counts finishing; `wip/screens-three-final-words` (`b83a0569`) kept safe |
| `feat/orchard-spread` (`3b7a8067`), `feat/nobody-furnish` (`8a2da6c1`), `feat/feel-world-3` (`5cc3fa3c`) | `3f.1` spread (55); `#93` slice 5 clocks; first-World solo/2-window fixes | no change | Green (`52217088120`, `52226171576`), Producer PASS | Counts running/queued: `52226100821`, `52225564239`, `52227862584` |
| `feat/slope-grass` (`0ca7c51f`) | Plain-Block slope grass band fix (#2 of `art-ui-verdict`) | no change | `rules` `52227484788` green | Review & merge |
| `feat/shop-live-crumb` (`3fa0e981`) & `feat/cactus-pricks` (`38e2eb37`) | `#94` slice 5 (closes `#94`); `#81` cactus pricks (`HurtOf 7`, closes `#81`) | **56** (shop), **57** (cactus) | In work (test-first runs red) | Finish, green run, review, counts |
| `feat/unity-world` (`3aed95f6`) | Full evening-1 shell (wall/Block help, device checks, 36 mistakes) | **55** | `rules` `52224604763` green | Merge `503415a4` in, then real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now (active per thread list; cap is 6):** Producer (counts, merges, reviews); Gameplay (`feat/shop-live-crumb`); Level Designer (`feat/slope-grass`, `feat/cactus-pricks`); Art Director (brief 2b); Assistant Producer (`docs/state-1228-5`); Lead, Item, Artist & UI/UX resumed at `13:20`.
- **Free now:** Game Designer (`11:58`, ready for [Brief 2R: Night of Lost Things ticket](agents/briefs.md#2r-game-designer-ticket-spec-for-2r-the-night-of-lost-things)); Writer (`12:52`, `docs/names-step-3` merged — nothing unblocked for steps 1–3).
- **Next ready briefs (code & UI, 0 helpers):** [`#93` slice 6](agents/briefs.md#1b-gameplay-or-item-programmer-93-slice-6-nobody-home-fetch-and-sit) (`Messages 58`); [`wip/screens-three-final-words`](agents/briefs.md#u1-uiux-designer-finish-wipscreens-three-final-words).
- **Next ready briefs (Sound on `2026-12-30`, 0 helpers):** [trap clips](agents/briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips), then [step-2 home sounds](agents/briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds).
- **Paused (4 roles):** Sound Composer until `2026-12-30, 03:00`; Game Director (~5 days from `2026-12-28`); QA Tester & Marketing paused.

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Paused roles:** Game Director paused (~5 days from `2026-12-28`); Sound Composer paused until `2026-12-30, 03:00`; QA Tester & Marketing paused ([roster.md](agents/roster.md)).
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
