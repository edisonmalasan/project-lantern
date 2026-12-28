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

As of **2026-12-28, 16:20** on `next-playtest` (`Messages 61`; `rules` `52254173334` green before the last merge). **Merged since 14:18:** `#94` live Crumb (`5adb0730`, closed), `#81` cactus (`42ccffca`, closed), `#91` Conker (`Messages 59`), `3H.1` spec, `#100` `2I` review, `screens-two-night`, `art-bag2-and-npcs`, Night cures & Hammer/Peg words.

**`feat/unity-world` (`3aed95f6`, `Messages 55`) adds wall/Block help, device checks and 36 shell mistakes** (`rules` `52224604763` green; **still never compiled in Unity**; needs merge-in of `9103a643`). See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces, `feel-world-3`, `slope-grass`, 54+ BC7 sheets & both flat bag-icon sheets (`bag-icons-2.md` Art Director PASS) merged; **shell (`3aed95f6`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **61**, World file **15**; `#81`, `#92` & `#94` closed; `#91` Conker merged, Thigh Bone in count; `#93` s6 merged; `#95` s3 merged; `#98` `2R`, `#99` `2J` & `#100` `2I` in work), words, screens, painted Meadow & side-land ground, NPC/boss/trap art briefs & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, final-word screens (`a339562a`), `3H.1` spec (`546f9c0f`), trap names & sounds, `3C.1–2`, `3F.1`/`3F.3`, `3S.1`+`3S.2` s1 & `3f.1` (`517fdefe`, commits say `#86` by mistake) merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` (`9103a643`) | Merged: `#94` live Crumb (closed), `#81` cactus (closed), `#91` Conker, `3H.1` spec, `#100` `2I` review, `screens-two-night`, `art-bag2-and-npcs`, Night cures, Hammer & Peg words | **59**, World **15** | `rules` `52245918830` green | Counts below |
| `feat/peg-knocks` (`2b26ec2c`) | `#99` s1 Peg knocks | **64** (each merge takes a number above the live one); Peg `Save 17` | Green, Producer PASS | Count running: `52251552961` |
| `feat/thigh-bone` (`b620db8b`) | `#91` Thigh Bone, with a new test for its throw | **63** | `rules` `52251532110` running | Somebody else reads the Producer's test, then a new count |
| `feat/ask-sources` (`76d19006`) → `feat/ask-met` (`81926566`) → `feat/ask-card` (`06d385e4`) → `feat/ask-advice` (`a9586a11`) → `feat/ask-places` (`684b41b0`) | `#100` slices 1 to 4 and 4b, each on top of the one before; 4b is by the Producer, so somebody else reviews it | `Save 18` | Green, Producer PASS | `ask-sources` in count (`52253968022`) |
| `feat/residents-wait` (`c1c7e6a2`) → `feat/peg-shop` (`2a90c737`) | `#99` slices 2 and 3, on top of `feat/peg-knocks` | `Save 17` | Green, Producer PASS | Counts |
| `feat/peg-bun` (`5f882488`) | `#99` slice 4, first half: the two buns, chests, saving and leaving. **Left:** asking Crumb, the 300 seconds, handing over, the reward | — | Green (`52256931451`), Producer PASS | Count `peg-bun`; second half on a new branch |
| `feat/night-schedule` (`598bc152`) → `feat/night-twins` (`db9a539b`) | `#98` `2R-1` the schedule and `2R-2` the twins | **61**, `Save 19` | Both green; `2R-1` PASS; `2R-2` PASS, with a test by the Producer (`db9a539b`) that somebody else reads | Counts; merges after Peg and `feat/ask-met` |
| `feat/nobody-house-won` (`534f62a7`) & `feat/camel-spit` (`751ee148`) | Paused WIP: `#93` `2L-7` conversion; `#91` Camel Spit (`65`) | —, **65** | `534f62a7` green (`52236691820`); `751ee148` red (`52240458417`) | Cold pickup (see [briefs.md](agents/briefs.md)) |
| `feat/unity-world` (`3aed95f6`) | Full evening-1 shell (wall/Block help, device checks, 36 mistakes) | **55** | `rules` `52224604763` green | Merge `9103a643` in, then real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready & cold-pickup briefs in [briefs.md](agents/briefs.md).

- **Working now:** Producer. Waiting for 1 GB of free memory: Level Designer (`#99` slice 4, second half), Writer Designer (reviews `feat/ask-places` and `db9a539b` on `feat/night-twins`, then `#100` slice 5).
- **Paused until 2026-12-31, 19:00:** Game Designer, Art Director, Assistant Producer.
- **Paused (9 roles):** Gameplay Programmer, Lead Programmer, Item Programmer, Artist and Animator, UI/UX Designer, Game Director, QA Tester & Marketing paused; Sound Composer paused until `2026-12-30, 03:00` ([cold-pickup briefs](agents/briefs.md#cold-pickup-briefs-for-paused-roles)).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Paused roles:** Gameplay Programmer, Lead Programmer, Item Programmer, Artist and Animator, UI/UX Designer, Game Director, QA Tester and Marketing are paused; Sound Composer is paused until `2026-12-30, 03:00` ([roster.md](agents/roster.md)).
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
