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

As of **2026-12-28, 18:25** on `next-playtest` (`Messages 65`, `Save 18`; the rules run on each merge). **Merged since 14:18:** `#94` live Crumb (`5adb0730`, closed), `#81` cactus (`42ccffca`, closed), `#91` Conker (`Messages 59`), `3H.1` spec, `#100` `2I` review, `screens-two-night`, `art-bag2-and-npcs`, Night cures & Hammer/Peg words.

**`feat/unity-world` (`3aed95f6`, `Messages 55`) adds wall/Block help, device checks and 36 shell mistakes** (`rules` `52224604763` green; **still never compiled in Unity**; needs merge-in of `9103a643`). See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces, `feel-world-3`, `slope-grass`, 54+ BC7 sheets & both flat bag-icon sheets (`bag-icons-2.md` Art Director PASS) merged; **shell (`3aed95f6`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **65**, World file **18**; `#81`, `#92` & `#94` closed; `#91` Conker merged, Thigh Bone merged; `#93` s6 merged; `#95` s3 merged; `#98` `2R`, `#99` `2J` & `#100` `2I` in work), words, screens, painted Meadow & side-land ground, NPC/boss/trap art briefs & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, final-word screens (`a339562a`), `3H.1` spec (`546f9c0f`), trap names & sounds, `3C.1–2`, `3F.1`/`3F.3`, `3S.1`+`3S.2` s1 & `3f.1` (`517fdefe`, commits say `#86` by mistake) merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` | Merged since: the ask card, Peg's bun to carry, "What now?" and its places, the conversation with Crumb (`#100` is closed), the Night's schedule and twins (`#98` `2R-1`, `2R-2`), four painted step-3 traps | **67**, World **17**, `Save 19` | `rules` `52289837344` running for the Night | The merges below |
| `feat/peg-bun-quest` (`9fb988d9`) | `#99` slice 4, second half, by the Level Designer: asking Crumb, the 300 seconds, handing over, the reward | — | Green (`52280939661`), Producer PASS | Its count (26 mistakes, `52288423325` running) |
| `feat/night-pairs` (`78e243d9`) → `feat/night-cross` (`040f4bb8`) → `feat/night-stall` (`d09c5c24`) → `feat/night-whole` (`c7a4fc4c`) | `#98` `2R-3` pairs and tickets, `2R-4` cross twins, `2R-5` the ticket shop, `2R-6` the whole Night together | **61**, `Save 19` | All green; `2R-1`, `2R-3`, `2R-4`, `2R-5` and `2R-6` PASS; `2R-2` PASS, with a test by the Producer that the Writer Designer read | Counts; merges after Peg and `feat/ask-met` |
| `feat/nobody-house-won` (`a4c304b5`) → `feat/nobody-gifts` (`81b3bbe1`) | `#93` `2L-7` the won house; `2L-8` the gifts, by the Lead Programmer. They land together | —, then **66** or later | Both green (`52276195692`, `52280335804`), Producer PASS | Their counts (39 and 34 mistakes) |
| `feat/cold-nose` (`1ba2b2bc`) | `#91` Cold Nose, first slice, by the Item Programmer | next number | Green (`52288429659`), Producer PASS | Its count (30 mistakes) |
| `feat/boot-shadow` | `2S-1` and `2S-2`, The Other Boot, by the Writer Designer | next number | In work | Rules, review, count |
| `feat/camel-spit` (`e2356d0d`) | `#91` Camel Spit, by the Item Programmer | **66** or later | Green (`52278352150`), Producer PASS | Its count (47 mistakes) |
| `feat/accessory-places` (`18fa1801`) | `3H.1` the Accessory places, by the Gameplay Programmer | next number, `Save 20` | Green (`52282383473`), Producer PASS | Its count (51 mistakes) |
| `feat/peg-door` | `#99` slice 5, the door in Peg's room, by the Level Designer | — | In work | Rules, review, count |
| `docs/ticket-going-home` (`9c5c10ed`) | The ticket for going home and the Latchkey, by the Game Designer. Numbers: request 205, answer 155, `MovedWhy` 3, `Save 21` | — | The Game Director reads it | Their word, then the Producer's |
| `feat/unity-world` (`3aed95f6`) | Full evening-1 shell (wall/Block help, device checks, 36 mistakes) | **55** | `rules` `52224604763` green | Merge `9103a643` in, then real Unity compile (never merge uncompiled) |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready & cold-pickup briefs in [briefs.md](agents/briefs.md).

- **Working now (6 of 6):** Producer; Lead Programmer (brings `feat/unity-world` up to date); Writer Designer (`2S` The Other Boot); Level Designer (`#99` slice 5); Game Director (reads the going-home ticket); Artist and Animator (Wick's tones, then the House furniture and its icons).
- **Waiting for a free place:** Item Programmer, Gameplay Programmer, Game Designer, Art Director, UI/UX Designer.
- **Paused until 2026-12-31, 19:00:** Assistant Producer.
- **Paused:** Lead Programmer, Gameplay Programmer, Item Programmer, Artist, Art Director, Game Director, Game Designer, UI/UX Designer, QA Tester and Marketing; Sound Composer until `2026-12-30, 03:00` ([cold-pickup briefs](agents/briefs.md#cold-pickup-briefs-for-paused-roles)).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Paused roles:** Lead Programmer, Gameplay Programmer, Item Programmer, Artist, Art Director, Game Director, Game Designer, UI/UX Designer, QA Tester and Marketing ([roster.md](agents/roster.md)).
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
