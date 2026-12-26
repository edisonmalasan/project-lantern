# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 08:49)

Three roles are active right now (2 once the Assistant Producer ends this turn): the Artist is working on `art/masks-parts`, and the Level Designer just finished Brief 3 (`docs/places-step-3` `53292b1b`). Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `running` | Merging, routing, watching queued counts (Postman's join, `paint-2`, `shop`), settling 3 small questions on `docs/places-step-3` (`53292b1b`) | Fill freed slots from **Who comes next** below once memory > 1 GB; route `docs/step-3` (`1a67efde`) to QA and `docs/places-step-3` (`53292b1b`) to Game Designer and Lead |
| **Artist and Animator** | `claudeAgent` | `running` | `art/masks-parts` ([Brief 1](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) — four masks in motion and exported parts under `style.md`) | Hand off motion picture to Art Director, exported parts to Lead Programmer |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (recording Level Designer's Brief 3 `53292b1b`, Lead's PASS on `docs/step-3`, and Artist starting) | Sleeps until next handoff / check |

*Note on extra workers:* the three active extra workers (`#93` Nobody Home, `#94` Shop, `#92` Crumb's room) are currently free; the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, extra workers), `codex` (Lead Programmer, Item Programmer, Level Designer, Art Director), `codex_2` (Gameplay Programmer, Game Designer, UI/UX Designer), `antigravity_2` (QA), `antigravity_3` (Assistant Producer), `antigravity_4` (Marketing).
- **Empty (`codex_3`, out of credits since 07:30):** **Game Director** — move to `codex` or `codex_2` before starting.
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Designer thread removed:** per Producer's 2026-12-26 call, Brief 5 painting runs as a delegated task for the image role (one sheet at a time), not as a separate standing thread.

## The queue — all 15 roles and the 3 extra workers

A freed slot goes to **Who comes next** below first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`running`) | Merges, approvals (3 small questions in `docs/places-step-3` `53292b1b`), routing | – | – |
| – | **Artist and Animator** | `claudeAgent` | Working (`running`) | [Four masks in motion and exported parts (`art/masks-parts`)](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) | – | Art Director (pictures), Lead Programmer (parts) |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| **1** | **Sound Composer** | `claudeAgent` | **Idle since 2026-12-25 23:03** (no account block) | [`mob-<material>-strike` and core player/friend moves (`6-player-and-strikes.wav`, cap raised to 15 MB)](briefs.md#4-sound-composer-mob-strikes-and-player-moves) | Memory > 1 GB | Game Director (measurable), user (by ear) |
| **2** | **UI/UX Designer** | `codex_2` | Idle since 2026-12-26 07:27 | [Screens of step 3: full map, Accessories (slot 4 from *The Last Bite*, wick = Light only), potions, Dot & Quests](briefs.md#6-uiux-designer-the-screens-of-step-3) | Memory > 1 GB (moved to `codex_2`; answers in `docs/step-3` `1a67efde`, §2) | Game Designer, Writer (when back) |
| **3** | **QA Tester** | `antigravity_2` | Free since 2026-12-26 08:07 (passed Crumb's room, Cough, paint slice 2, Postman slice 2, shop counter) | Testability review of `docs/step-3` (`1a67efde`, Lead PASS), plus any next code branch | Memory > 1 GB | – |
| **4** | **Art Director (+ image worker)** | `codex` | Idle since 2026-12-25 19:10 | [First Long Meadow repainting: the 3 `Repaint` sheets (oak leaves, Ordinary Gulp, Crumb) + trial refinements](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow) | Delegate image worker per sheet; memory > 1 GB | Art Director (judges each piece) |
| **5** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words (`help.letter_bat`, `letter.friend`, `ticket-boot.md`, `night-stall.md` check, `#91` `.thread` lines) + step 3 sign wording](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Level Designer** | `codex` | **Done Brief 3** at 2026-12-26 08:48 (`docs/places-step-3` `53292b1b`, `docs/sandbox/places-step-3.md`) | Any mends after Game Designer and Lead Programmer review | Game Designer & Lead review (`53292b1b`), 3 Producer calls | Game Designer, Lead Programmer |
| – | **Game Designer** | `codex_2` | Free (`docs/step-3` `1a67efde` has **Lead PASS**, waits for QA) | Review `docs/places-step-3` (`53292b1b`) + answer its open design questions; then step 3 fight/Mob/reward number sheets | Memory > 1 GB | Lead Programmer, QA |
| – | **Lead Programmer** | `codex` | Free (passed `feat/shop-counter` and `docs/step-3` `1a67efde`) | Review `docs/places-step-3` (`53292b1b`), then merges (Postman, paint slice 2, shop) | Non-code queue first & memory > 1 GB | QA |
| – | **Gameplay Programmer** | `codex_2` | Free since 2026-12-26 07:56 (`feat/postman-2` `4e72052f` passed QA, awaiting count) | `#96` Lost Postman slices 3–5 (QA's slice-3 note on batter disconnect/slot reuse), or step 3 first start `3C.1` (Pin organ in a test cellar) | Non-code queue first & memory > 1 GB | QA |
| – | **Item Programmer** | `codex` | Free since 2026-12-26 07:36 (`feat/paint-2` `7d214ba0` passed QA, awaiting `paint-2` count) | `#95` paint slice 3, 2I/2J/2S, or step 3 first start `3F.1` (Forge 3) once non-code queue moves | Non-code queue first & memory > 1 GB | QA, Lead Programmer |
| – | **Extra worker 1–3** | `claudeAgent` | Free (`#93` Cough `75713616`, `#94` Shop `70c06079`, `#92` Crumb's room `88ce7fc4` all passed QA) | Next slices (`#93` slice 5 with QA's 2 test notes, `#94` slice 3, `#92` 2G-5) once non-code queue moves | Non-code queue first & counts | QA, Lead Programmer |
| – | **Game Director** | `codex_3` | Idle since 2026-12-26 01:04 | Review Sound Composer's `6-player-and-strikes.wav` (Brief 4) or settle design questions | Move off `codex_3`; waits for Brief 4 | – |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now); re-check once `docs/step-3` settles | No new unsearched names yet | – |
