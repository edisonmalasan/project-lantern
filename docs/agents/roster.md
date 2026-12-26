# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 09:18)

Six slots are active right now (5 once the Assistant Producer ends this turn; the Artist just finished Brief 1 on `art/masks-parts` `cb906123` and freed a slot). Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `running` | Merging, routing, watching `merge/shop-counter` full run (`51875728090`) and queued counts (`count/mends`, `count/shop-counter`, Postman, `count-paint-2`); approved all step-3 trial values (`e6ef4cbd`) | Fill freed slot with **Gameplay Programmer** (`3C.1`) once memory > 1 GB |
| **Art Director (+ image worker, 2 slots)** | `codex` | `running` | `art/meadow-repaint-1` ([Brief 5](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow) — first Long Meadow repainting: the 3 `Repaint` sheets) | Next: look at the Artist's finished `art/masks-parts` (`cb906123`) pictures |
| **Game Designer** | `codex_2` | `running` | Mending QA's 5 FAIL slices on `docs/step-3` (with places and numbers merged into it), then open questions of `docs/screens-step-3` (`150e9a5b`) | Re-submit `docs/step-3` to QA |
| **QA Tester** | `antigravity_4` | `running` | Re-checking `docs/places-step-3` (`23327eee`) | Review `docs/step-3` mends and next code branches |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (recording Artist's finished `art/masks-parts` `cb906123`, Brief 5 start, QA move to `antigravity_4`, and trial-value approval) | Sleeps until next handoff / check |

*Note on extra workers:* the three active extra workers (`#93` Nobody Home, `#94` Shop, `#92` Crumb's room) are currently free; the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, extra workers), `codex` / `codex_2` (Lead Programmer, Item Programmer, Level Designer, Art Director, Game Director, Gameplay Programmer, Game Designer, UI/UX Designer), `antigravity_3` (Assistant Producer), `antigravity_4` (QA, Marketing).
- **Spent / empty:** `codex_3` (empty since 07:30; no active role remains on it), `antigravity_2` (spent until **2026-12-31, 03:00**; QA moved to `antigravity_4`).
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Designer thread removed:** per Producer's 2026-12-26 call, Brief 5 painting runs as a delegated task for the image role (one sheet at a time), not as a separate standing thread.

## The queue — all 15 roles and the 3 extra workers

A freed slot goes to **Who comes next** below first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`running`) | Merges, approvals, routing | – | – |
| – | **Art Director (+ image worker)** | `codex` | Working (2 slots) | [First Long Meadow repainting (`art/meadow-repaint-1`)](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow); then review Artist's `art/masks-parts` (`cb906123`) pictures | – | Art Director |
| – | **Game Designer** | `codex_2` | Working (`running`) | Mend QA's 5 FAIL slices on `docs/step-3` (with places & approved numbers `e6ef4cbd`), then answer `docs/screens-step-3` (`150e9a5b`, `:202`) | – | QA, Lead Programmer |
| – | **QA Tester** | `antigravity_4` | Working (`running`) | Re-check `docs/places-step-3` (`23327eee`), then `docs/step-3` mends | – | – |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| **1** | **Gameplay Programmer** | `codex_2` | Free (`feat/postman-2` passed QA; `merge/postman` awaits count) | Step 3 first start `3C.1` (the Pin organ in a test cellar), or `#96` Lost Postman slices 3–5 | Memory > 1 GB (1 slot free once AP ends) | QA |
| **2** | **Item Programmer** | `codex` | Free (`merge/paint-2` `3832e781` joined with `merge/nobody-home`) | Step 3 first start `3F.1` (Forge 3), or `#95` paint slice 3 / 2I / 2J / 2S | Free slot & memory > 1 GB | QA, Lead Programmer |
| **3** | **Lead Programmer** | `codex` | Free (passed `feat/shop-counter` and `docs/step-3` `1a67efde`) | Review Artist's `art/masks-parts` (`cb906123`) parts + C# reader (merge together with C#), `docs/places-step-3` (`23327eee`), `docs/step-3-numbers` (`e6ef4cbd`) and UI proposals (`screens-three.md:202`), plus `#26` and merges | Free slot & memory > 1 GB | QA |
| **4** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words + step 3 sign wording + 92 UI draft keys (`screens-three.md:216`)](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Artist and Animator** | `claudeAgent` | **Done Brief 1** at 2026-12-26 09:17 (`art/masks-parts` `cb906123`, all 4 steps, clean trial merge) | Any mends after Art Director's look at pictures & Lead's parts/C# review; next: cut & assemble the 14 Long Meadow paintings | Art Director picture review & Lead parts/C# review | Art Director (pictures), Lead Programmer (parts) |
| – | **UI/UX Designer** | `codex_2` | **Done Brief 6** at 2026-12-26 09:10 (`docs/screens-step-3` `150e9a5b`; 12 wireframes, 0 faults, 16/16 bad copies caught) | Any mends after Game Designer, Lead Programmer (`screens-three.md:202`) and Writer (`:216`) review | Reviews of `150e9a5b` | Game Designer, Lead Programmer, Writer |
| – | **Sound Composer** | `claudeAgent` | **Merged** at `bb6ddf7d` (files 1–6 in `docs/sounds/`, 12.1 / 15 MB) | Waits for the user's ears on files 1–6 (next: step 3 sounds or game-audio pass once Unity runs) | User's listening verdict | Game Director, user |
| – | **Game Director** | `codex`/`codex_2` | **Free** since 2026-12-26 09:00 (file 6 PASS merged at `bb6ddf7d`) | Next sound review or design verdict when needed | Nothing open right now | – |
| – | **Level Designer** | `codex` | **Mended Brief 3** (`docs/places-step-3` `23327eee` — Game Designer PASS + QA route fixes) | Any mends after QA re-check and Lead Programmer review | QA re-check & Lead review of `23327eee` | QA, Lead Programmer |
| – | **Extra worker 1–3** | `claudeAgent` | Free (`merge/nobody-home` QA PASS; `#94` Shop `70c06079` QA+Lead PASS; `#92` Crumb's room QA PASS) | Next slices (`#93` slice 5 with QA's 2 test notes, `#94` slice 3, `#92` 2G-5) once queue moves | Queue & counts | QA, Lead Programmer |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now); re-check once `docs/step-3` settles | No new unsearched names yet | – |
