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

As of **2026-12-28, 09:02** on `next-playtest` (`19b8a2c1`; `rules` `52195003277` green at `3ed0898e`). **Merged since 08:33:** 18 shell words (`c7afa484`), map & Postman redraws (`45365124`, `23baf5c3`), step-3 word review & mends (`dd83c859`, `655437aa`), Crowcoat & Owlet moves (`19b8a2c1`, 33+20 sheets).

**`feat/unity-world` (`1127a53a`) joins U1–U10, U4b, U2 fix `e0354af0`, S1–S5, `feat/shell-fixes` (`a80b831a`), `feat/world-cues` (`55fa9a94`) & `next-playtest` through `19b8a2c1`** (Lead wiring the 3 sounds now; **uncompiled in Unity**). See [unity-side.md](sandbox/unity-side.md), [coverage-user-list.md](sandbox/coverage-user-list.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** rules, U1, U3, U4, 53 BC7 sheets to copy (33+20), plain colours, dig/place art, shell UI & words merged; **U2 fix, U4b, U5–U8, U10, `world-cues`, `shell-fixes` & shell uncompiled**.
- **Step 2 (First lands & home):** rules (`Messages` 53, World file 15; `#92` `feat/crumb-return` in work, res. `56`), step-2 words, painted Meadow, Crumb's stall, Hill Ram/Crowcoat/Owlet/Gulp/Crumb moves & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, redrawn map/delivery screens, reviewed `words-step-3.md`, trap sounds, `3C.1–2`, `3F.1`/`3F.3` & `3S.1`+`3S.2` slice 1 merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and QA | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`19b8a2c1`) | Merged: U3, U4, 18 shell words, map/Postman mends, step-3 word review & mends, Crowcoat/Owlet moves, 14 bag icons, `first-world-shell-ui` | **53**, World **15** | `rules` `52195003277` green (`3ed0898e`); later commits docs/art | Art Director visual check of 14 icons; next counts finishing |
| `feat/world-hand` (`fd272f49`), `feat/light-picture` (`0d381061`), `feat/thread-on-blocks` (`900cd8ab`) | U5 hand (41), U7 light (50), U6 thread (30) | no change | Green, QA PASS | Counts running/queued: `52193958388`, `52193962551`, `52194009354` |
| `feat/grid-mover` (`e0354af0`), `feat/world-bar` (`fdb5878a`), `feat/friend-digs` (`73a009e5`), `feat/plain-looks` (`78067842`) | U2 fix, U8 bar (22), U10 friend digs (25), U4b plain looks (31) | **54** (U10) | All green (`e0354af0` `52194161931`); U8/U10 QA PASS | Counts in order: `grid-mover`, `world-bar`, `friend-digs`, `plain-looks` |
| `feat/world-cues` (`55fa9a94`) & `feat/shell-fixes` (`a80b831a`) | S5 `#41` Guest cues (`WorldCue 150`, 27 mistakes); 13 shell UI fixes | **55** (`world-cues`) | Green (`52195788269`, `52196682323`), Lead PASS (+ UI/UX on shell) | Counts after `plain-looks`: `world-cues`, then `shell-fixes` |
| `feat/crumb-return` (in work) | `#92` `2G-5` Crumb return & sent-home flag (closes `#92`) | **56** (res.) | In work (Gameplay Programmer) | Finish, green run, independent review, count (merge order: 54→55→56) |
| `feat/unity-world` (`1127a53a`) | Full evening-1 shell (U1–U10, U4b, U2 fix, S1–S5, `shell-fixes`, `world-cues`, `19b8a2c1`) | **55** | `52195370995` green (`583fb2b9`); Lead connecting 3 sounds | Full `rules` run on tip, then real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Accounts, idle times, memory/helper needs and ranked next jobs live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now (4 of 6; 3 once Assistant Producer ends; ~1.1 GB RAM free):** Producer (`claudeAgent_2`); Lead Programmer (`feat/unity-world` `1127a53a`, connecting 3 sounds); Gameplay Programmer (`feat/crumb-return`, `#92` `2G-5`, res. `56`); Assistant Producer (`docs/state-1228-2`).
- **Top idle-role briefs (1–2):** Item Programmer ([Brief 1](agents/briefs.md#1-item-programmer-94-slice-3-crumbs-shop-swap), 0 helpers), Art Director ([Brief 2](agents/briefs.md#2-art-director-review-audition-icons-and-paint-field-stone-in-moss), 0 helpers for review / 1 `codex` helper to paint).
- **Top idle-role briefs (3–4):** Artist ([Brief 3](agents/briefs.md#3-artist-and-animator-step-2-ui-pictures-for-screens-twomd), 0 helpers), UI/UX ([Brief 4](agents/briefs.md#4-uiux-designer-sync-step-3-wireframes-with-final-words-step-3md), 0 helpers).
- **Blocked / paused:** QA Tester & Marketing (`antigravity_4` off — user decision, §5 #6); Sound Composer (`claudeAgent` out until `2026-12-30, 03:00`). Extra-worker briefs `b` (`3f.1`) & `c` (`#93` slice 5) wait in [briefs.md](agents/briefs.md).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Painting credits:** nothing to do. The `codex` accounts answer again since 2026-12-26, about 15:00, and the painter works through [the queue](agents/later-slices.md#painters-queue--artist-follow-ups).
4. **Approve deleting ~310 old branches:** merged and finished `count/*`/`check/*` branches on GitHub await your yes; nothing is deleted before then.
5. **Story answers before step 5:** which boss changes the World (*Long Patience* in `design.md` vs recommended *Long Herd* in newer sheets), and great wave only far out at the Shores ([story-lands.md](sandbox/story-lands.md)).
6. **QA Tester and Marketing account:** `antigravity_4` is switched off for this project, so neither role can start; turn it back on or choose another account for both ([goal.md](goal.md), rule 7).

## 6. Rules for working and merging

- **No Unity and no `dotnet` on this PC** ([decision 56](decisions.md)): run all rule tests on GitHub (`gh workflow run rules.yml --ref <branch> -f only=WorldTests`, ~2 min). Never use `git fetch --depth`.
- **Slots & memory:** at most 6 roles active at once; nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`). Non-code roles go first when they have real unblocked work; no busywork.
- **Order of a merge:** (1) rules green on Linux & Windows; (2) independent QA PASS; (3) mutation counts by hand, at most 3 at a time (`breaks.yml -f list=<name>`, push merge-ins with `[skip ci]`; `Folder.cs` also runs `folder-windows`); (4) merge; (5) `python tools/break_rules.py --fits`; (6) full rules run of merged branch.
- **Count cutoff rule:** a count cut off at 180 min is "cancelled", not counted; counts before 2026-12-25 15:20 that timed out prove nothing ([7 old entries in later-slices.md](agents/later-slices.md#notes-for-later-code-slices)).
- **GitHub API (5000/hr shared):** wait loops poll at most every 3 minutes, one watcher per run; read each log once into a file. At rate limit, wait (`git` still works).
- **Unity's first-day list:** see [waiting-for-unity.md](agents/waiting-for-unity.md) and [first-unity-playtest.md](sandbox/first-unity-playtest.md) (compile/import 48 mask sheets & PlayMode tests, 8 mask checks, turf benchmark ≤ 2 ms / 4 ms, `#26` colliders & load, real Steam 2-PC test).
- **Public repository ([decision 44](decisions.md)):** nothing private in code, docs, tickets or commits. The Producer updates this file on merges, starts and order changes; history stays in tickets and Git.
