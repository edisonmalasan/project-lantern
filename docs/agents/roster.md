# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 09:01)

Six roles are active right now (5 once the Assistant Producer ends this turn; the Game Director just finished reviewing `sound/steps-1-2-part-2` at `fe054818` and is free). Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `running` | Merging, routing, watching `merge/paint-2` full run (`51873502702`) and queued counts (Postman's join, `count-paint-2`, `shop`) | Fill freed slot from **Who comes next** below once memory > 1 GB; route Sound Composer's small blind-landing addition on `sound/steps-1-2-part-2` (`fe054818`) |
| **Artist and Animator** | `claudeAgent` | `running` | `art/masks-parts` ([Brief 1](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) — four masks in motion and exported parts under `style.md`) | Hand off motion picture to Art Director, exported parts to Lead Programmer |
| **UI/UX Designer** | `codex_2` | `running` | `docs/screens-step-3` ([Brief 6](briefs.md#6-uiux-designer-the-screens-of-step-3) — map, Accessories, potions, Dot & Quests) | Hand off for Game Designer and Writer review |
| **Game Designer** | `codex_2` | `running` | Mending QA's 5 FAIL slices on `docs/step-3` (Boiler Suit, coloured light, map, three City rooms, Tuning bell), answering `docs/places-step-3` (`5784c265`), then `docs/step-3-numbers` | Re-submit `docs/step-3` to QA |
| **QA Tester** | `antigravity_2` | `running` | Reading `docs/places-step-3` (`5784c265`); gave FAIL on 5 slices of `docs/step-3` (`1a67efde`) | Re-check mended `docs/step-3`, plus next code branches |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (recording Game Director's PASS on `sound/steps-1-2-part-2` `fe054818`) | Sleeps until next handoff / check |

*Note on extra workers:* the three active extra workers (`#93` Nobody Home, `#94` Shop, `#92` Crumb's room) are currently free; the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, extra workers), `codex` / `codex_2` (Lead Programmer, Item Programmer, Level Designer, Art Director, Game Director, Gameplay Programmer, Game Designer, UI/UX Designer), `antigravity_2` (QA), `antigravity_3` (Assistant Producer), `antigravity_4` (Marketing).
- **Empty (`codex_3`, out of credits since 07:30):** no active role remains on `codex_3`.
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Designer thread removed:** per Producer's 2026-12-26 call, Brief 5 painting runs as a delegated task for the image role (one sheet at a time), not as a separate standing thread.

## The queue — all 15 roles and the 3 extra workers

A freed slot goes to **Who comes next** below first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`running`) | Merges, approvals, routing | – | – |
| – | **Artist and Animator** | `claudeAgent` | Working (`running`) | [Four masks in motion and exported parts (`art/masks-parts`)](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) | – | Art Director (pictures), Lead Programmer (parts) |
| – | **UI/UX Designer** | `codex_2` | Working (`running`) | [Screens of step 3 (`docs/screens-step-3`)](briefs.md#6-uiux-designer-the-screens-of-step-3) | – | Game Designer, Writer (when back) |
| – | **Game Designer** | `codex_2` | Working (`running`) | Mend QA's 5 FAIL slices on `docs/step-3`, answer `docs/places-step-3` (`5784c265`), then `docs/step-3-numbers` | – | QA, Lead Programmer |
| – | **QA Tester** | `antigravity_2` | Working (`running`) | Review `docs/places-step-3` (`5784c265`); re-check `docs/step-3` mends | – | – |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| **1** | **Gameplay Programmer** | `codex_2` | Free (`feat/postman-2` passed QA; `merge/postman` awaits count) | Step 3 first start `3C.1` (the Pin organ in a test cellar), or `#96` Lost Postman slices 3–5 | Free slot & memory > 1 GB | QA |
| **2** | **Item Programmer** | `codex` | Free (`merge/paint-2` `3832e781` full run `51873502702` going) | Step 3 first start `3F.1` (Forge 3), or `#95` paint slice 3 / 2I / 2J / 2S | Free slot & memory > 1 GB | QA, Lead Programmer |
| **3** | **Art Director (+ image worker)** | `codex` | Idle since 2026-12-25 19:10 | [First Long Meadow repainting: the 3 `Repaint` sheets (oak leaves, Ordinary Gulp, Crumb) + trial refinements](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow) | Delegate image worker per sheet; free slot & memory > 1 GB | Art Director (judges each piece) |
| **4** | **Sound Composer** | `claudeAgent` | **Game Director PASS** on all 16 sounds (`sound/steps-1-2-part-2` `fe054818`) | Small pre-listening update on `sound/steps-1-2-part-2` (pull `fe054818` first): add a blind landing comparison with and without hurt at game levels (in place of the weight question); keep thread direction and run fatigue. Then waits for the user's ears | Free slot & memory > 1 GB | User (by ear) |
| **5** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words (`help.letter_bat`, `letter.friend`, `ticket-boot.md`, `night-stall.md` check, `#91` `.thread` lines) + step 3 sign wording](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Game Director** | `codex`/`codex_2` | **Free** at 2026-12-26 09:00 (**PASS** on all 16 sounds of file 6, `sound/steps-1-2-part-2` `fe054818`) | Next sound review or design verdict when needed | Nothing open right now | – |
| – | **Level Designer** | `codex` | **Done Brief 3** at 2026-12-26 08:48 (`docs/places-step-3` `5784c265` with Producer's 2 answers) | Any mends after Game Designer, QA and Lead Programmer review | Reviews of `5784c265` | Game Designer, QA, Lead Programmer |
| – | **Lead Programmer** | `codex` | Free (passed `feat/shop-counter` and `docs/step-3` `1a67efde`) | Review `docs/places-step-3` (`5784c265`), then merges (Postman, paint slice 2, shop) | Free slot & memory > 1 GB | QA |
| – | **Extra worker 1–3** | `claudeAgent` | Free (`merge/nobody-home` QA PASS; `#94` Shop `70c06079` QA+Lead PASS; `#92` Crumb's room QA PASS) | Next slices (`#93` slice 5 with QA's 2 test notes, `#94` slice 3, `#92` 2G-5) once queue moves | Queue & counts | QA, Lead Programmer |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now); re-check once `docs/step-3` settles | No new unsearched names yet | – |
