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

As of **2026-12-29, 13:05** on `next-playtest` (`Messages 82`, `Save 22`; the rules run on each merge). **Merged since 28 December, 18:25:** the falling sand (`#75`), going home (`#101` slices 1 to 5), Camel Spit, Cold Nose and Long Sting (`#91`), all of Peg but the talk (`#99`), painting whole (`#95`), Nobody Home's won house, the accessory places, the whole Night of Lost Things (`#98`), The Other Boot (`#93`), all of the Lost Postman (`#96`), your own bed and the *Latchkey* (`#101`), the finds of the lands (`#91`), the House furniture and its icons, Wick's new tones in the Unity pictures, the ticket and screens for going home (`#101`).

**`feat/unity-world` (`8eb956d6`, `Messages 78`, `Save 21`) is up to date with `next-playtest`** (`rules` `52446415677` green; **still never compiled in Unity**). What the shell does not show yet is listed in `waiting-for-unity.md` on that branch. See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces, `feel-world-3`, `slope-grass`, 54+ BC7 sheets & both flat bag-icon sheets (`bag-icons-2.md` Art Director PASS) merged; **shell (`8eb956d6`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **82**, World file **22**; what is left of each ticket is in [tickets.md](agents/tickets.md), what waits to be merged in section 3), words, screens, painted Meadow & side-land ground, NPC/boss/trap art briefs & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, final-word screens (`a339562a`), `3H.1` spec (`546f9c0f`), trap names & sounds, `3C.1–2`, `3F.1`/`3F.3`, `3S.1`+`3S.2` s1 & `3f.1` (`517fdefe`, commits say `#86` by mistake) merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` | Merged last: your own bed, the *Latchkey*, the finds of the lands (`2dc12646`) | **82**, `Save 22` | `rules` `52448565952` green (joined, before the push); all planted mistakes noticed, one after a mend | The merges below, in this order |
| `merge/finds` (`3fb5b67f`) | The worn finds (`3H.2`) and the uncle's last weapons (`#74`: Ten Drops on a thread and its Big Spark, the Springy and Round heads) joined; four faults where they meet, mended. By the Writer Designer. The Lead Programmer joins it with `next-playtest` on `trial/finds`, then the saved plan of the Small World on `trial/small` | 83, 84, `Save 22` | Green (`52409172929`), and joined on `trial/finds` (`96996990`, `52453779498`), with a fault mended there: a friend's batted stone took effects of your own next weapon; PASS | The counts `worn-finds-a`, `worn-finds-b`, `lit-drops`, `big-drops`, `pond-heads`, `finds-meet` |
| `feat/brewing-shelf` (`938aa507`) | `3I.1` the Brewing Shelf, all ten proofs, joined with `next-playtest` (Messages 82) | 85, `Save 24` | Green (`52460184722`); PASS (Writer Designer, the last two mends read by the Producer) | Its count (`52461482431`); goes in after `feat/small-saved` ([how they join](agents/later-slices.md)) |
| `trial/evening` (`be3dff24`) | `feat/first-evening` joined with `next-playtest`: five small changes so the first evening is neither crowded nor empty (Trial) | 83 | PASS (Lead Programmer); one planted mistake was not noticed, a check that did nothing, mended | Its full run `52461572763` and the end of the count |
| `feat/first-two-hours` (`42509286`) | Slices 1 to 3 of #102: Crumb and the Great Cave, a hint about the rings, the price on the ore card. On `feat/first-evening` | 86, `Save 25` | Green (`52460030750`); PASS (a helper, their mends read by the Producer) | Everything above, for its `Save 25` needs 23 and 24; its count |
| `feat/unity-world` (`8eb956d6`) | The first evening in Unity, up to date with `next-playtest` | 78, `Save 21` | `rules` `52446415677` green | A real Unity compile (never merge uncompiled) |
| `feat/small-ground` (`b60a543d`) | `3a.2` the ground of the Small World: slices 1 to 7 done (roads, burrows, Meadow, snow and sand, great places, chambers, the Sunk City with Peg, the finds), now 8. By a helper, on top of `feat/small-saved`. Holds the ticket for `3b` too | the same | Green (`52452032286`, seeds 51-100 `52451703556`): 1.65 s and 167 MB at the worst, all of 1007 seeds make a World; slices 1 to 4 PASS, four checks of 5 and 6 being made stricter (Lead Programmer) | Review of those and of slice 7; slices 8 and 9, the counts |
| `feat/small-saved` (`ab4644e3`) | `3a.1` slice 3: the plan of the Small World is saved. On `merge/beds` and `feat/small-plan` | `Save 23` | Green (`52406485390`); PASS | The merges above it, the counts `small-saved`, `small-saved-pins`, `object-files`, `visits` |
| `feat/small-plan` (`a3929b46`) | `3a.1` slices 1 and 2: the plan of the Small World, on paper only; no game calls it yet. By a helper | none; `Save 23` with slice 3 | Green (`52366181655`); PASS (Lead Programmer); its count is clean (`52398412633`) | Goes in with `feat/small-saved` |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready & cold-pickup briefs in [briefs.md](agents/briefs.md).

- **Working now:** see [roster.md](agents/roster.md).
- **Paused until 2026-12-31, 19:00:** Assistant Producer.
- **Free, waiting for a place:** see [roster.md](agents/roster.md), with the next job for each.
- **Paused:** QA Tester and Marketing; Sound Composer until `2026-12-30, 03:00` ([cold-pickup briefs](agents/briefs.md#cold-pickup-briefs-for-paused-roles)).

## 5. What only the user can do

1. **Give Unity a place to run:** either the Windows memory test ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)) + 24 hours crash-free (say before starting so all work is pushed), or Unity's free cloud (`cloud.unity.com` Build Automation — free plan is on, create project *"Project Lantern"*; stop if asked for a card).
   **The thirteenth blue screen** came on 2026-12-26 at about 12:22 (code 0x0A, like the twelfth), with no Unity and no tests running. Nothing was lost. There is still no memory test.
2. **Listen to the sounds:** answer the 5 short questions at the top of [docs/sounds/README.md](sounds/README.md) (files 1–7 merged; none in `Resources/Audio` yet).
3. **Paused roles:** QA Tester and Marketing ([roster.md](agents/roster.md)).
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
