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

As of **2026-12-26, 15:55** on `next-playtest` (`71c58a3e`; last full `rules` run `51915750818` was at `1c2921e4`, before `gulp-gate`). **The Unity half is underway** ([unity-side.md](sandbox/unity-side.md), [decision 77](decisions.md)): U1, plain colours, 49 BC7 sheets + `unity-pictures.md`, dig/place art + `mask-motion-next.json`, Hill Ram, Crumb's stall, pacing & sound clips merged.

**U2–U10 & U4b are built as rules; `feat/unity-world` (`1eaa4b5b`) joins U1–U8 with U9 & S2 (uncompiled), and S1/S3/S4/S5 are in work.** Settled: lit pictures read light in their shader (no dark overlay, `#43`); players/Mobs pass in front of Crumb's stall. See [coverage-user-list.md](sandbox/coverage-user-list.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** rules, U1 fixed World, 49 BC7 cut sheets, plain colours, dig/place art and single sound clips merged; **U2–U10 & Unity shell S1–S5 in flight, nothing compiled in Unity yet**.
- **Step 2 (First lands & home):** nearly all rules merged (`Messages.Version` 53 with Gulp gate `#69` closed, World file 15), plus painted Meadow, Crumb's stall, Hill Ram body/head, Gulp/Crumb motion, flattened three, wireframes with masks and sounds 1–6.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, screens (incl. redrawn map/delivery), trap sounds, `3C.1–2` (`#97` closed), `3F.1`/`3F.3` and `3S.1`+`3S.2` slice 1 merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and QA | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`71c58a3e`) | Merged since 15:35: `gulp-gate` (`#69` closed), Crumb's stall, Hill Ram, `first-world-sheets-3` (49 sheets, `unity-pictures.md`), `map-and-delivery-redesign` | **53**, World **15** | `gulp-gate` green & counted (`51915817141`) | Full `rules` run after `f309c523`; design/art review of `map-and-delivery-redesign` |
| `feat/grid-mover` (`a439a5c1`), `feat/world-session` (`dc58ab7d`), `feat/chunk-looks` (`bea418c5`) | U2 grid mover, U3 session & saver, U4 Chunk views/looks | no change | Green, QA PASS | Running/queued `breaks`: `51915750791`, `51912714523`, `51915754501` |
| `feat/world-hand` (`fd272f49`), `feat/thread-on-blocks` (`900cd8ab`), `feat/light-picture` (`0d381061`), `feat/world-bar` (`fdb5878a`) | U5 hand (41), U6 thread (30), U7 light (50), U8 quick bar & pickup (22) | no change | All green (`U6` `51915694739`, `U8` `51915981913`), QA PASS | Counts in order: `world-hand`, `thread-hand`, `light-picture`, `world-bar` |
| `feat/friend-digs` (`73a009e5`) | U10 friend sees dig & place + `SwingHand`/`FriendHand` (`#41`) | **54**, World **15** | Full run `51916888679` green, QA PASS | Count `friend-digs` (25) after U8 |
| `feat/plain-looks` (`78067842`) | U4b open doors, slopes, half Blocks, bare soil (with `art/plain-blocks-2`) | no change | Full run `51917220896` green | QA verdict, then count (31 new mistakes) after U10 |
| `feat/unity-world` (`1eaa4b5b`) & `feat/world-controls` (`acf0ebfe`) | Join of U1–U8 + U9 & S2 (`unity-world`, `51917258198` green at `9e8756e3`, QA PASS); S4 in work (`world-controls`) | **53** / **54** | `9e8756e3` green, QA PASS; S1/S3/S4/S5 in work | S1, S3, S4, S5, U4b/U10 join, real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Accounts, idle timestamps and ranked next jobs live in [roster.md](agents/roster.md); ready briefs in [briefs.md](agents/briefs.md).

- **Working now (6 of 6; 5 once Assistant Producer ends):** Producer; Gameplay Programmer (S1, then S3); Item Programmer (S4 `feat/world-controls`, then S5); Art Director (Crowcoat, then Ram's red horn, then Dandelion Owlet); Artist and Animator (`running` per `t3_thread_list`); Assistant Producer (`docs/state-1555`).
- **Free now (code/QA):** Lead Programmer (finished `1eaa4b5b`; ready to join S1/S3/S4/S5), QA Tester (finished `15:54`; ready for S4/S1/S3).
- **Top 3 free-role briefs:** UI/UX ([Brief 1](agents/briefs.md#1-uiux-designer-evening-1-shell-ui-contract-for-s1-and-s4)), Game Designer ([Brief 2](agents/briefs.md#2-game-designer-rule-review-of-merged-docsmap-and-delivery-redesign)), Artist next ([Brief 3](agents/briefs.md#3-artist-and-animator-14-approved-audition-bag-and-quick-bar-icons)).
- **Waiting / later:** Extra-worker briefs `b`–`e` wait after the Unity shell unless a slot stays empty. Writer returns **2026-12-27, 13:00** ([Brief h](agents/briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps)).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Painting credits:** nothing to do. The `codex` accounts answer again since 2026-12-26, about 15:00, and the painter works through [the queue](agents/later-slices.md#painters-queue--artist-follow-ups).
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
