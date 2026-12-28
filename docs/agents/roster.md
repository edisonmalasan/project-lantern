# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5` `world-cues`) are merged on `next-playtest` (`d7a6d5a7`). `feat/unity-world` (`cd558e8a`) holds the compiled shell, `feat/shell-fixes` (count `52215207064` clean) and the Give Light line (`18334aaf`); keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Code review while Lead & QA are paused:** the Producer reviews code directly.
5. **Merged since 09:36 (`d7a6d5a7`):** U2 `grid-mover`, U6 `thread-on-blocks`, U4b `plain-looks`, U5 `world-hand`, U8 `world-bar`, U10 `friend-digs` (`Messages 54`), S5 `world-cues` (`55`), `docs/design-pages-agree` (1 & 2, `#81` birch cut), `docs/words-agree`, `docs/art-ui-verdict` (`art/warning-tint-rule` closed without merge), and `docs/playtest-pages` (`d7a6d5a7`, including `docs/first-evening-plan`).

## All roles — one line each (2026-12-28, 12:00, Asia/Manila)

Five slots active right now (4 once the Assistant Producer ends this turn). Two roles are free; eight roles are paused.

| Role | State | Working on / next ready step-2 or step-3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Code reviews, counts (`shop-take-back` `52218097450`, `crumb-return` `52216621439`, next `nobody-furnish`), merges, routing | Counts & `rules` `52219927778` |
| **Gameplay Programmer** | Working | `3f.1` `feat/orchard-spread` (`4bb74a64`) — next: [Brief 1a (`#94` slice 5)](briefs.md#1a-gameplay-programmer-next-1-94-slice-5-live-crumb-shop-seam), then [Brief 1b (`#93` slice 6)](briefs.md#1b-gameplay-programmer-next-2-93-slice-6-nobody-home-fetch-and-sit) | Producer review & counts |
| **Art Director** | Working | Finished `art-ui-verdict` (`7c337c09`), running next — queue: [Brief 2a (Whitewood & Dunes art brief)](briefs.md#2a-art-director-next-1-step-2-whitewood-and-dunes-art-brief), then [Brief 2b (bosses & traps art brief)](briefs.md#2b-art-director-next-2-step-2-bosses-and-step-3-traps-art-brief) | Producer |
| **Level Designer** | Working | Running (finished `docs/first-evening-plan`, merged in `d7a6d5a7`) — next: **nothing unblocked for steps 2–3** | Producer; running Unity |
| **Assistant Producer** | Ending now (`12:00`) | `docs/state-1228-4` (status pages, merged Unity-half rules, next-two briefs) | Producer |
| **Game Designer** | Free (`11:58`) | Finished `docs/playtest-pages` & `docs/design-pages-agree-2` (merged `d7a6d5a7`) — **nothing unblocked for steps 2–3 now** | Running Unity (decision 76) |
| **Writer Designer** | Free (`11:53`) | Finished `docs/words-agree` (`eea82a9f`, merged) — **nothing unblocked for steps 2–3 now** | New step-2/3 text needs |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | Next on return: [Brief 3a (cut Step-3 trap/Forge clips)](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips), then [Brief 3b (Step-2 home/shop/boss sounds)](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return on `2026-12-30`; user's ears |
| **Game Director** | Paused (~5 days from `2026-12-28`) | Paused | Resume |
| **Lead Programmer** | Paused (since `2026-12-28, 09:39`) | Paused (`wip/shop-take-back` used up in `0f44c897`) | Resume |
| **Artist and Animator** | Paused (since `2026-12-28, 09:39`) | Paused (unfinished work saved on `wip/screens-three-final-words` `b83a0569`) | Resume |
| **Item Programmer** | Paused (since `2026-12-28, 09:32`) | Paused | Resume |
| **UI/UX Designer** | Paused (since `2026-12-28, 09:32`) | Paused | Resume |
| **QA Tester** | Paused | Paused | Resume |
| **Marketing** | Paused | [Brief m: search 3 step-3 trap names](briefs.md#m-marketing-search-three-new-step-3-trap-names-paused) | Resume |

*Unfinished work kept safe:* `wip/screens-three-final-words` (`b83a0569`, Artist). `wip/shop-take-back` (`ca5fb31a`) is used up. Painter paused since `2026-12-28, 09:32`.

## Next two ready jobs for each working or returning role (steps 2 & 3 only)

Full standalone briefs sit in [briefs.md](briefs.md). Every job uses **0 extra helpers**. Where no real unblocked job exists, we say so honestly — no busywork.

| Rank | Role | Next job 1 (ready & waited for) | Next job 2 (ready & waited for) |
|---|---|---|---|
| **1** | **Gameplay Programmer** *(working on `3f.1`)* | **[Brief 1a: `#94` slice 5, live Crumb shop seam](briefs.md#1a-gameplay-programmer-next-1-94-slice-5-live-crumb-shop-seam)** — **closes `#94`** (after `feat/shop-take-back` merges; ~25 min) | **[Brief 1b: `#93` slice 6, Nobody Home Fetch & Sit](briefs.md#1b-gameplay-programmer-next-2-93-slice-6-nobody-home-fetch-and-sit)** (after `feat/nobody-furnish` merges; ~30 min). *Quick closer if waiting on those counts: `#81` cactus pricking (~15 min, **closes `#81`**).* |
| **2** | **Art Director** *(working — `art-ui-verdict` merged)* | **[Brief 2a: Step-2 Whitewood & Dunes art brief](briefs.md#2a-art-director-next-1-step-2-whitewood-and-dunes-art-brief)** (`painted-side-lands.md` — prompts, palettes & cuts for `#81` + first side-land Mobs; ~25 min) | **[Brief 2b: Step-2 bosses & Step-3 traps art brief](briefs.md#2b-art-director-next-2-step-2-bosses-and-step-3-traps-art-brief)** (`painted-bosses-and-traps.md` — Nobody Home `#93`, Great-Uncle Gulp `#74` & remaining 4 trap families `3C.3–6`; ~25 min) |
| **3** | **Sound Composer** *(returns `2026-12-30, 03:00`)* | **[Brief 3a: cut Step-3 trap & Forge-3 game clips](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips)** (`docs/sounds/step-3-traps/` + JSON + rule-1 6 dB trap-act dip proof; ~25 min) | **[Brief 3b: Step-2 home, shop & boss sounds](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds)** (`8-step-2-home.wav` — doors, chest, potions, Crumb knock/shop, paint, Nobody Home & `mob-near`; ~30 min) |
| **4** | **Game Designer** *(free since `11:58`)* | **Nothing now** — `docs/playtest-pages` & `docs/design-pages-agree-2` merged (`d7a6d5a7`); all Step 2 & 3 specs and trial numbers are merged; Step 4 waits on Unity (Decision 76) | **Nothing now** |
| **5** | **Level Designer** *(running)* | **Nothing now** after current work — Step 1 (`FeelWorld`, `first-unity-playtest.md` merged `d7a6d5a7`), Step 2 (`places-two.md`, `crooked-house.md`, `night-stall.md`) and Step 3 (`places-step-3.md`, `places.toml` 151 footprints, `trap-test-worlds.md` `3C.2–6`) are all done; next level work waits for Unity playtests or Step 4 | **Nothing now** |
| **6** | **Writer Designer** *(free since `11:53`)* | **Nothing now** — `docs/words-agree` (`eea82a9f`) merged; all Step 1, Step 2 & Step 3 word tables and shell keys are complete | **Nothing now** |
