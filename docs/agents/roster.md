# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), `feel-world-3` (`2170700c`), and `slope-grass` (`7d390a80`) are merged on `next-playtest` (`6cfa9a89`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 13:20 (`6cfa9a89`):** `screens-three-final-words` (`a339562a`), `art-bosses-traps` (`3ddddaf6`), `ticket-night-of-lost-things` (`2820b7e8`), `words-night` (`e52ecc89`), `feel-world-3` (`2170700c`), `slope-grass` (`7d390a80`), `#93` slice 5 (`9b1a5f00`), painted side-land ground (`4a484638`), `feat/orchard-spread` (`3f.1`, `517fdefe`; commits say `#86` by mistake), and 14 bag icons (`bag-icons-2.md`, `6cfa9a89`).

## All roles — one line each (2026-12-28, 14:18, Asia/Manila)

Three slots active right now (2 once the Assistant Producer ends this turn). Six roles are free; six roles are paused.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`shop-live-crumb` `52234753731`, `cactus-pricks` `52236624457`, `conker` `52237378860`; next `nobody-fetch-sit`, `paint-strokes`), merges, reviews | Counts finishing |
| **Item Programmer** | Working | `#91` Thigh Bone (`feat/thigh-bone` `d2af2ea0`, `rules` `52238098815` running) | Producer review & count |
| **Assistant Producer** | Ending now (`14:18`) | `docs/state-1228-6` (status pages, `#95`/`#96` slice audit, idle-role jobs) | Producer |
| **Gameplay Programmer** | Free (`14:18`) | `#99` Peg `2J-1` (`feat/peg-knocks` `6119d06f`, latest run `52237784880` red — finish & turn green) | Producer review & count |
| **UI/UX Designer** | Free (`14:17`) | **[Brief U2: sync `screens-two.md:141–169` with `2R` (`#98`) & 16 new keys](briefs.md#u2-uiux-designer-sync-screens-twomd-with-2r-night-of-lost-things)** | Producer |
| **Art Director** | Free (`14:02`) | **[Brief A1: review `bag-icons-2.md` (`6cfa9a89`) + `#96`/`#98`/`#99` art brief](briefs.md#a1-art-director-review-bag-icons-2md-and-write-step-2-npcevent-art-brief)** | Producer |
| **Writer Designer** | Free (`13:37`) | **[Brief W1: Hammer shape words (`BlockShape` `2D`) at `words-step-2.md:32, 830`](briefs.md#w1-writer-designer-hammer-shape-words-for-2d)** | Producer |
| **Game Designer** | Free (`13:30`) | **[Brief G1: review `ticket-ask-crumb.md:3, 7, 13` (`2I`, 14 `(W)` rules)](briefs.md#g1-game-designer-review-2i-ask-crumb-ticket)** | Producer |
| **Game Director** | Free (`13:27`) | **[Brief D1: pacing/readability review of `ticket-night-of-lost-things.md` (`2R`, `#98`)](briefs.md#d1-game-director-review-2r-night-of-lost-things)** | Producer |
| **Level Designer** | Paused (until `~14:37` today) | `#98` `2R-1` (`feat/night-schedule`, not yet pushed) | Resume `~14:37` |
| **Lead Programmer** | Paused (since `14:07`) | `#93` `2L-7` (`feat/nobody-house-won` `534f62a7`, green `52236691820`), then `2L-8` | Resume |
| **Artist and Animator** | Paused (since `14:07`) | Side-land plants (`art/side-lands-plants`, not yet pushed; finished `bag-icons-2` `6cfa9a89`) | Resume |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | Next on return: [Brief 3a (Step-3 trap/Forge clips)](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips), then [Brief 3b (Step-2 home/shop/boss sounds)](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | Paused | Resume |
| **Marketing** | Paused | Paused | Resume |

## Idle roles — one real unblocked job each (no Unity, steps 1–3 only, decision 76)

Every job below waits for nobody, needs no Unity, uses **0 extra helpers**, and has a ready brief in [briefs.md](briefs.md).

| Role | One real unblocked job | Exact source line in our pages |
|---|---|---|
| **UI/UX Designer** *(free `14:17`)* | Update the `2R` Night of Lost Things Event bar & Night Stall section in `screens-two.md` with the settled `WaitBoss` notice and all **16 new `2R` keys** merged in `words-step-2.md` (`e52ecc89`, all 16 missing from `screens-two.md`) — [Brief U2](briefs.md#u2-uiux-designer-sync-screens-twomd-with-2r-night-of-lost-things) | `docs/sandbox/screens-two.md:141–169` vs `docs/sandbox/ticket-night-of-lost-things.md:294–307` & `docs/sandbox/words-step-2.md` (`e52ecc89`) |
| **Art Director** *(free `14:02`)* | Visual review & verdict on the newly merged 14 bag icons (`bag-icons-2.md`, `6cfa9a89`, no Art Director verdict yet) + Step-2 art-direction brief for `#96` Lost Postman, `#98` Night of Lost Things & `#99` Peg — [Brief A1](briefs.md#a1-art-director-review-bag-icons-2md-and-write-step-2-npcevent-art-brief) | `docs/design-system/bag-icons-2.md:1–23`; `docs/sandbox/step-2.md:104, 111, 113` |
| **Game Designer** *(free `13:30`)* | Review `2I` Ask Crumb (`ticket-ask-crumb.md`, still marked *"Not reviewed yet"* with 14 `(W)` Writer-decided rules left for Game Designer) and update it against `#98`/`#99`/`#81` birch ruling so `2I` can become a ticket — [Brief G1](briefs.md#g1-game-designer-review-2i-ask-crumb-ticket) | `docs/sandbox/ticket-ask-crumb.md:3, 7, 13` (14 `(W)` lines: `:41, 59, 61, 68, 83, 84, 86`…) |
| **Writer Designer** *(free `13:37`)* | Write the Hammer card update & `BlockShape` shape words for merged `2D` (`Block.cs:65–95`), closing the last open Step-2 row in `words-step-2.md` — [Brief W1](briefs.md#w1-writer-designer-hammer-shape-words-for-2d) | `docs/sandbox/words-step-2.md:32, 830` (`Hammer shapes | 2D`) |
| **Game Director** *(free `13:27`)* | Pacing, readability & multiplayer fairness review of newly merged `2R` (`#98`) Night of Lost Things (calm-vs-cross rhythm, solo vs 4-player pairing, stall-vs-boss handoff — `2J` & `2I` had Game Director reviews, `2R` has none yet) — [Brief D1](briefs.md#d1-game-director-review-2r-night-of-lost-things) | `docs/sandbox/ticket-night-of-lost-things.md:5–9, 122, 294–307` |
