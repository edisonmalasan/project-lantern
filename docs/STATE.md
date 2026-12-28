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

As of **2026-12-29, 02:55** on `next-playtest` (`Messages 71`, `Save 20`; the rules run on each merge). **Merged since 28 December, 18:25:** all of Peg but the talk (`#99`), painting whole (`#95`), Nobody Home's won house, the accessory places, the whole Night of Lost Things (`#98`), the House furniture and its icons, Wick's new tones in the Unity pictures, the ticket and screens for going home (`#101`).

**`feat/unity-world` (`3aed95f6`, `Messages 55`) adds wall/Block help, device checks and 36 shell mistakes** (`rules` `52224604763` green; **still never compiled in Unity**; needs merge-in of `9103a643`). See [unity-side.md](sandbox/unity-side.md) & [tickets.md](agents/tickets.md).

- **Step 0 (The fight):** built (`StartScreen`, `Playable`, Old Hush); last Unity run cut off by crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)); 48 mask sheets + C# merged, never compiled.
- **Step 1 (The first World, [#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** all rules-only Unity-half pieces, `feel-world-3`, `slope-grass`, 54+ BC7 sheets & both flat bag-icon sheets (`bag-icons-2.md` Art Director PASS) merged; **shell (`3aed95f6`) uncompiled in Unity**.
- **Step 2 (First lands & home):** rules (`Messages` **70**, World file **20**; `#81`, `#92` & `#94` closed; `#91` Conker merged, Thigh Bone merged; `#93` s6 merged; `#95` s3 merged; `#98` `2R`, `#99` `2J` & `#100` `2I` in work), words, screens, painted Meadow & side-land ground, NPC/boss/trap art briefs & sounds 1–6 merged.
- **Step 3 (Small World, 2000 × 600):** spec, places, numbers, final-word screens (`a339562a`), `3H.1` spec (`546f9c0f`), trap names & sounds, `3C.1–2`, `3F.1`/`3F.3`, `3S.1`+`3S.2` s1 & `3f.1` (`517fdefe`, commits say `#86` by mistake) merged ([decision 75](decisions.md)).
- **Step 4 (4a Water, 4b Other evil):** 15 open questions settled ([decision 76](decisions.md)); **no tickets before step 3 is played in Unity**.
- **Step 5 (5a Our city, 5b Wild nights):** designed on paper ([roadmap.md](sandbox/roadmap.md)); not built.
- **Step 6 (The Turning Point):** designed on paper; World-changing boss question open for the user.
- **Step 7 (7a Machines, 7b Green & stone):** designed on paper; not built.
- **Step 8 (8a Midnight, 8b After midnight):** designed on paper; not built.

## 3. What waits to be merged

| Branch | What | Versions | Tests and review | What it still waits for |
|---|---|---|---|---|
| `next-playtest` | Merged last: the door in Peg's room, the painter's tools and Peg's pots (`#95` slice 4, `#99` slices 5 and 6) | **71**, `Save 20` | `rules` `52351599242` green; all planted mistakes noticed | The merges below, in this order |
| `merge/sand` | The same with the falling sand that everybody sees (`#75` slice 3); `MovedWhy.Pushed` is 4 | **72** | `rules` `52345289511` green; PASS | Its count (`falling-news`, `52351616780`) runs: five of eight parts done, one missed ("one in another column stops the picture"), being mended by its author |
| `merge/home` | The same with going home, slices 1 to 5 (`#101`) | **73** | `rules` `52345383407` green; PASS | Its count `going-home` (`52345011382`) is done: all noticed; one that changed nothing is out of the list (`5c68b18d`). Waits only for the sand |
| `merge/weapons` | The same with Camel Spit, Cold Nose and Long Sting (`#91`). The Item Programmer joins them | 74, 75, 76 | `rules` `52350279101` green at `11d5bed5`, `52357625883` at `e4522f43`; PASS | `cold-nose` all noticed. `camel-spit` missed one; its test is mended (`e4522f43`) and it is noticed now (`52357714592`). `cold-nose-fetch` (`52354645300`) running, two missed so far, "allow the twenty first Block" and "fetch down a shaft thirteen away": their test is mended (`9062c269`, `rules` `52362812100`), both noticed now (`52362938955`). `long-sting` (`52360932213`) running. Then `weapons-together` |
| `merge/boot-2` (`2c96488b`) | The same with The Other Boot, `2S-1` to `2S-5`, and all its mends | **77** | `rules` `52362850594` green; `boot-shadow` all noticed | PASS, also for the last mend (a finished Skip-Stone stays finished). Then the counts `boot-mend`, `boot-fall`, `boot-twin`, `boot-stall` |
| `fix/cover-by-real-bodies` (`266212c8`) | Hits past cover: *Icicle*, *Camel Spit*, *Thigh Bone* and *Low Note* look only at places where the Mob really was. By the Item Programmer, on top of The Boot | the same | `rules` `52363350556` green; PASS | Its count (`52364615208`) |
| `merge/letters` (`f2a387b7`) | `#96` slices 3 to 6 on top of The Boot, by the Writer Designer, with a test for every place where they meet. Takes the place of the two rows of the Postman below | **78**, `Save 21` | `rules` `52366813929` green; the mends of its review are in, the reviewer looks at them | A second look at the mends, then the counts `postman-carry`, `postman-map`, `returned-post`, `postman-night`, `letters-meet` |
| `feat/postman-carry` (`e8e559e0`) | `#96` slice 3, a letter is carried to its door, and slice 4, the letter that is a map. By the Writer Designer, on top of `feat/boot-stall`. Request 62, messages 143 and 144 | next number, `Save 21` (after the Accessory places' 20) | Green (`52313001801`), Producer PASS for both | The counts `postman-carry` (72) and `postman-map` (32) |
| `feat/land-finds` (`5260c441`) | `#91` the finds of the lands: slice A, the Turnip lamp and *Hard Head*; slice B, the Cone and Shade lamps, *Thumb Skates* and *Parasol Hat*. By the Level Designer, on top of The Other Boot | next | Green (`52355682563`), PASS | The Other Boot, then its count (`land-finds`, 38 mistakes) |
| `feat/returned-post` (`0cb23b13`) | `#96` slice 5, *Returned Post*: shots that find an address. By the Writer Designer, on top of `feat/postman-carry`. The Marks message (132) is longer | next | Green (`52345910187`), PASS. `merge/postman-boot` (`201007c8`, `rules` `52349499756` green) is the same joined with The Other Boot: take that one, with the Boot's mend on top | The letters first, then its count (58 mistakes) |
| `feat/postman-night` (`923127ad`) | `#96` slice 6, the last: the Lost Postman comes in the Night. On top of `merge/postman-boot` | none of its own | Green (`52353284495`); PASS | The letters, then its count (36 mistakes) |
| `feat/uncle-weapons-2` (`a85a1b6a`) | `#74` Ten Drops on a thread and its Big Spark, the Springy and Round heads of Pond on a Stick. By the Item Programmer, on top of `merge/weapons` | next | Green (`52364304971`); the five faults of its review and a sixth are mended, PASS | PASS. The counts `lit-drops`, `big-drops`, `pond-heads`. When it meets the letters: a Postman thrown up by the spring (`sprung`) must be let go before his bow |
| `feat/own-bed` (`9e929be0`) | `#101` slice 7, a bed of one's own; on top of `feat/going-home-2` | next (Save 22) | Green (`52315192734`), PASS | Going home and the map letter first, then its count (24 mistakes) |
| `feat/latchkey` (`a912954e`) | `#101` slice 8, the *Latchkey* takes you to your own bed. `merge/peg-door-own-bed` (`3167bc59`) is the same without it, joined with all up to The Other Boot | next | Green (`52345982713`), PASS | Your own bed first, then its count (27 mistakes) |
| `feat/unity-world` (`d1bc101b`) | Full evening-1 shell, up to date with `45eccc78` | 66 | `rules` `52282850977` green | A real Unity compile (never merge uncompiled) |
| `feat/small-plan` (`a3929b46`) | `3a.1` slices 1 and 2: the plan of the Small World, on paper only; no game calls it yet. By a helper | none; `Save 23` with slice 3 | Green (`52366181655`); the Level Designer reviews next | That review, then the count `small-plan` (74) |

## 4. Working now, and next when a place is free

Live states, paused dates and next ready jobs live in [roster.md](agents/roster.md); ready & cold-pickup briefs in [briefs.md](agents/briefs.md).

- **Working now:** see [roster.md](agents/roster.md).
- **In work, not in the table yet:** `#96` slice 6, he comes in the Night (`feat/postman-night`), `#91` the finds of the lands (`feat/land-finds`).
- **Paused until 2026-12-31, 19:00:** Assistant Producer.
- **Free, waiting for a place:** Lead Programmer, Artist, Game Director, Game Designer, UI/UX Designer.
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
