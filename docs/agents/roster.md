# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 08:10)

Two roles are active right now (1 once the Assistant Producer ends this turn); the three extra workers and all programmers finished their current slices and are free. Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `running` | Merging, routing, watching `feat/shop-counter` full run (`51868027702`) and the queued counts (`count/crumb-room`, `count/cough`, `paint-2`, `count/postman-2`), settling Q1–Q12 of `docs/step-3` (`9455eb2f`) | Fill freed slots from **Who comes next** below once memory > 1 GB |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (recording Game Designer's `docs/step-3` `9455eb2f`, QA's five passes, and the Brief 6 UI slot-4 fix) | Sleeps until next handoff / check |

*Note on extra workers:* the three active extra workers (`#93` Nobody Home, `#94` Shop, `#92` Crumb's room) are currently free; the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, extra workers), `codex` (Lead Programmer, Item Programmer, Level Designer), `codex_2` (Gameplay Programmer, Game Designer), `antigravity_2` (QA), `antigravity_3` (Assistant Producer), `antigravity_4` (Marketing).
- **Empty (`codex_3`, out of credits since 07:30):** **Art Director**, **Game Director**, **UI/UX Designer** — move each to `codex` or `codex_2` before starting.
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Designer thread removed:** per Producer's 2026-12-26 call, Brief 5 painting runs as a delegated task for the image role (one sheet at a time), not as a separate standing thread.

## The queue — all 15 roles and the 3 extra workers

A freed slot goes to **Who comes next** below first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`running`) | Merges, approvals (including Q1–Q12 in `docs/step-3` `9455eb2f`), routing | – | – |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| **1** | **Level Designer** | `codex` | **Idle since 2026-12-25 23:02** (needs less memory; first up at > 1 GB) | [Places of step 3: Bad Orchard, Lampcaps, Leaf Deep, World 2000 × 600 (`docs/places-step-3`)](briefs.md#3-level-designer-the-places-of-step-3) | Memory > 1 GB | Game Designer, Lead Programmer |
| **2** | **Artist and Animator** | `claudeAgent` | **Idle since 2026-12-25 18:07** (no account block) | [Four masks in motion and exported parts (`art/masks-parts`)](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) under [style.md](../design-system/style.md) (trial look is settled and merged) | Memory > 1 GB | Art Director (pictures), Lead Programmer (parts) |
| **3** | **Sound Composer** | `claudeAgent` | **Idle since 2026-12-25 23:03** (no account block) | [`mob-<material>-strike` and core player/friend moves (`6-player-and-strikes.wav`, cap raised to 15 MB)](briefs.md#4-sound-composer-mob-strikes-and-player-moves) | Memory > 1 GB | Game Director (measurable), user (by ear) |
| **4** | **Art Director (+ image worker)** | `codex_3` | Idle since 2026-12-25 19:10 | [First Long Meadow repainting: the 3 `Repaint` sheets (oak leaves, Ordinary Gulp, Crumb) + trial refinements](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow) | Move Art Director to `codex`; delegate image worker per sheet; memory > 1 GB | Art Director (judges each piece) |
| **5** | **UI/UX Designer** | `codex_3` | Idle since 2026-12-26 07:27 | [Screens of step 3: full map, Accessories (slot 4 from *The Last Bite*, wick = Light only), potions, Dot & Quests](briefs.md#6-uiux-designer-the-screens-of-step-3) | Move off `codex_3`; Producer answers on Q3/Q4/Q6/Q10 of `docs/step-3`; memory > 1 GB | Game Designer, Writer (when back) |
| **6** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words (`help.letter_bat`, `letter.friend`, `ticket-boot.md`, `night-stall.md` check, `#91` `.thread` lines)](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Game Designer** | `codex_2` | **Done Brief 2** at 2026-12-26 08:09 (`docs/step-3` `9455eb2f`, `docs/sandbox/step-3.md`) | Follow-up fight, Mob and reward number sheets for step 3 slices once Q1–Q12 and reviews return | Producer answers on Q1–Q12 (§2), Lead order review, QA testability review | Lead Programmer, QA |
| – | **QA Tester** | `antigravity_2` | Free since 2026-12-26 08:07 (passed Crumb's room, Cough, paint slice 2, Postman slice 2, shop counter) | Testability review of `docs/step-3` (`9455eb2f`), plus any next code branch | Memory > 1 GB | – |
| – | **Lead Programmer** | `codex` | Free since 2026-12-26 07:35 | Shape review of `feat/shop-counter` (`70c06079`, run `51868027702`), order review of `docs/step-3` (`9455eb2f`), merges (`merge/paint` + shop + postman) | Non-code queue first & memory > 1 GB | QA |
| – | **Gameplay Programmer** | `codex_2` | Free since 2026-12-26 07:56 (`feat/postman-2` `4e72052f` passed QA, awaiting `count/postman-2`) | `#96` Lost Postman slices 3–5 (include QA's slice-3 note on batter disconnect/slot reuse) once non-code queue moves | Non-code queue first & memory > 1 GB | QA |
| – | **Item Programmer** | `codex` | Free since 2026-12-26 07:36 (`feat/paint-2` `7d214ba0` passed QA, awaiting `paint-2` count) | `#95` paint slice 3, 2I Ask Crumb, 2J Peg, or 2S Other Boot once non-code queue moves | Non-code queue first & memory > 1 GB | QA, Lead Programmer |
| – | **Extra worker 1–3** | `claudeAgent` | Free (`#93` Cough `75713616`, `#94` Shop `70c06079`, `#92` Crumb's room `88ce7fc4` all passed QA) | Next slices (`#93` slice 5 with QA's 2 test notes, `#94` slice 3, `#92` 2G-5) once non-code queue moves | Non-code queue first & counts | QA, Lead Programmer |
| – | **Game Director** | `codex_3` | Idle since 2026-12-26 01:04 | Review Sound Composer's `6-player-and-strikes.wav` (Brief 4) or settle design questions | Move off `codex_3`; waits for Brief 4 | – |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now); re-check once `docs/step-3` settles | No new unsearched names yet | – |
