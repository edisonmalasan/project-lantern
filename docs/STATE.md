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

As of **2026-12-26, 14:40** on `next-playtest` (code as in `913ec819`, documents and pictures newer). **The Unity half of the World is not begun** (no World scene, menu entry, Block renderer or FishNet bridge — [first-unity-playtest.md](sandbox/first-unity-playtest.md)).

**After the tickets now in work, building the Unity half comes before more rules:** [the plan](sandbox/unity-side.md) is approved ([decision 77](decisions.md)); wave 1 is given out: U1 the fixed World (Item Programmer), U2 the grid mover (Lead), U3 the session (Gameplay Programmer). Every Terraria line is mapped in [coverage-user-list.md](sandbox/coverage-user-list.md); open issues `#61`–`#97` are audited in [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all engine-free rules and 213 pictures merged; **nothing has run in Unity yet**.
- **Step 2 (First lands & home):** nearly all rules merged (`Messages.Version` 51, World file 15), plus painted Meadow, Gulp/Crumb motion, wireframes with masks and sounds 1–6.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, screens and trap sounds (file 7) merged ([decision 75](decisions.md)); `3C.1–2` (Pin organ, Trip thread) and `3F.1` (Forge 3) merged; `3S.1–2` in flight.
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and QA | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`913ec819`) | Merged today: Four-Hump, Postman 1–2, Nobody Home 1–4, paint 1–2, Crumb 2G-4, shop 2, masks, wireframes, Gulp/Crumb motion, playtest plan, first World and its screens, Pin organ, Trip thread, Forge 3 | **51**, World **15** | QA PASS, every planted mistake noticed (traps 75 and 57, Forge 3 29) | Nothing: the full rules run of `913ec819`, `51906664575`, is green |
| `merge/live-chunks` (`ae47f317`) | `3S.1` + `3S.2` slice 1: a player holds only the Chunks near them | **52**, World **15** | Full run `51906926090` green, QA PASS | Count `51906930221` (10) |
| `feat/forge-3-recipes` (`28c976cc`) | `3F.3`: the crafting page as plain data for every station | no change | Full run `51906873702` green, QA PASS | Count `51908055443` (15) |
| `merge/gulp-gate` (`a2a35161`) | The Gulp's garden gate guards on the Host + `MobHit` (`#69`), joined with `merge/live-chunks` | **53**, World **15** | Full run `51908796082` green, QA PASS | Count `51908799437` (44), and `merge/live-chunks` first; then close `#69` |

## 4. Working now, and next when a place is free

Accounts and idle timestamps live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now:** Producer; Lead Programmer (U2, `feat/grid-mover`); Gameplay Programmer (U3, `feat/world-session`); Item Programmer (U1, `feat/feel-world`, then U5, `feat/world-hand`); Artist (`art/first-world-sheets-2`); Game Director (pacing of the first World, `docs/first-world-pacing`). The mask thread and slices 2 to 5 of `3S.2` wait until wave 1 is in.
- **Ready for the Unity half:** plain colours ([plain-blocks.json](design-system/plain-blocks.json)) and the list of cut pictures ([first-world-sheets.md](design-system/first-world-sheets.md)).
- **Next when a place and > 1 GB memory are free:** QA (whatever finishes next); Sound Composer (the first evening's sounds as single clips with a list, like the pictures); Assistant Producer (roster and briefs true for the Unity half).
- **First evening's gaps** ([first-world-ui.md §3](sandbox/first-world-ui.md)), settled: a loader for the small World and a public "the Host refused" event come first; friends' names are "Player 2" until a message carries them; Crumb's advice, sleeping in bed and the progress bar of waking come later.
- **Waiting / later:** Rule briefs `b`–`e` wait until after the Unity half unless a place would stay empty. Writer returns **2026-12-27, 13:00** ([Brief h](agents/briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps)).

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
