# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 09:29)

Six slots are active right now (5 once the Assistant Producer ends this turn; the Art Director + image worker just finished Brief 5 on `art/meadow-repaint-1` `79e694d4` and freed 2 slots). Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `running` | Merging, routing, watching `merge/shop-counter` (full run `51876617864` green, awaiting `count/shop-counter`) and queued counts (Postman, `count-paint-2`, `count/mends`) | Fill freed slot with **QA** (`docs/step-3` `8d76d941`) or **Item Programmer** (`3F.1`) once memory > 1 GB |
| **Gameplay Programmer** | `claudeAgent` (Sonnet) | `running` | `feat/pin-organ` (step 3 first start `3C.1`, the Pin organ in a test cellar) | Hand off `3C.1` for QA review |
| **Lead Programmer** | `codex` | `running` | Buildability check of `docs/step-3` (`8d76d941`), then C# reader for the masks (`feat/mask-figures`) | Merge `feat/mask-figures` together with `art/masks-parts` |
| **Artist and Animator** | `claudeAgent` | `running` | One small mend on `art/masks-parts` (Reed's hand under a ceiling; drawn art + parts/motion already passed) | Next: cut and assemble the painted Long Meadow (including the 3 repainted sheets in `art/meadow-repaint-1` `79e694d4`) |
| **Game Designer** | `codex` | `running` | Three final points on `docs/step-3` (`df0698da` → `8d76d941`), then open questions of `docs/screens-step-3` (`150e9a5b`) | Hand off `docs/step-3` for QA re-check |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (recording Art Director's Brief 5 PASS `79e694d4`, masks drawn-art PASS, `codex_2` empty, and current active slots) | Sleeps until next handoff / check |

*Note on extra workers:* the three active extra workers (`#93` Nobody Home, `#94` Shop, `#92` Crumb's room) are currently free; the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, Gameplay Programmer on Sonnet, extra workers), `codex` (Lead Programmer, Item Programmer, Level Designer, Art Director, Game Designer), `antigravity_3` (Assistant Producer), `antigravity_4` (QA, Marketing).
- **Spent / empty:** `codex_3` (empty since 07:30), `codex_2` (empty since **2026-12-26, 09:16** — Game Designer moved to `codex`, Gameplay Programmer to `claudeAgent` Sonnet; move UI/UX Designer off `codex_2` before next turn), `antigravity_2` (spent until **2026-12-31, 03:00** — QA moved to `antigravity_4`).
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Designer thread removed:** per Producer's 2026-12-26 call, Brief 5 painting ran as a delegated image-worker task (one sheet at a time), not as a separate standing thread.

## The queue — all 15 roles and the 3 extra workers

A freed slot goes to **Who comes next** below first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`running`) | Merges, approvals, routing | – | – |
| – | **Gameplay Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | `feat/pin-organ` (`3C.1`, Pin organ in a test cellar) | – | QA |
| – | **Lead Programmer** | `codex` | Working (`running`) | `docs/step-3` (`8d76d941`) buildability review, then `feat/mask-figures` (C# for masks) | – | QA |
| – | **Artist and Animator** | `claudeAgent` | Working (`running`) | Small mend on `art/masks-parts` (Reed's hand under a ceiling; drawn art & parts/motion passed); next: cut & assemble painted Long Meadow | – | Art Director, Lead Programmer |
| – | **Game Designer** | `codex` | Working (`running`) | Three final points on `docs/step-3` (`8d76d941`), then `docs/screens-step-3` (`150e9a5b`, `:202`) | – | QA, Lead Programmer |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| **1** | **QA Tester** | `antigravity_4` | Free | Read `docs/step-3` (`8d76d941`, tickets + places + numbers in one) | Memory > 1 GB (1 slot free once AP ends) | – |
| **2** | **Item Programmer** | `codex` | Free (`merge/paint-2` joined; `merge/shop-counter` green) | Step 3 first start `3F.1` (Forge 3), or `#95` paint slice 3 / 2I / 2J / 2S | Free slot & memory > 1 GB | QA, Lead Programmer |
| **3** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words + step 3 sign wording + 92 UI draft keys (`screens-three.md:216`)](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Art Director** | `codex` | **Done Brief 5 + masks review** at 2026-12-26 09:28 (`art/meadow-repaint-1` `79e694d4` all 3 sheets PASS; `art/masks-parts` `cb906123` drawn art PASS) | Next art review (Reed-hand mend if needed, assembled Meadow, or next land repainting) | Nothing blocking right now | – |
| – | **UI/UX Designer** | `codex_2` (empty) | **Done Brief 6** at 2026-12-26 09:10 (`docs/screens-step-3` `150e9a5b`; 12 wireframes, 0 faults, 16/16 bad copies caught) | Any mends after Game Designer, Lead Programmer (`screens-three.md:202`) and Writer (`:216`) review | Move off `codex_2`; reviews of `150e9a5b` | Game Designer, Lead Programmer, Writer |
| – | **Sound Composer** | `claudeAgent` | **Merged** at `bb6ddf7d` (files 1–6 in `docs/sounds/`, 12.1 / 15 MB) | Waits for the user's ears on files 1–6 (next: step 3 sounds or game-audio pass once Unity runs) | User's listening verdict | Game Director, user |
| – | **Game Director** | `codex` | **Free** since 2026-12-26 09:00 (file 6 PASS merged at `bb6ddf7d`) | Next sound review or design verdict when needed | Nothing open right now | – |
| – | **Level Designer** | `codex` | **Mended Brief 3** (`docs/places-step-3` `23327eee` — Game Designer PASS + QA route fixes) | Any mends after QA re-check and Lead Programmer review | QA re-check & Lead review of `23327eee` | QA, Lead Programmer |
| – | **Extra worker 1–3** | `claudeAgent` | Free (`merge/nobody-home` QA PASS; `#94` Shop `70c06079` QA+Lead PASS; `#92` Crumb's room QA PASS) | Next slices (`#93` slice 5 with QA's 2 test notes, `#94` slice 3, `#92` 2G-5) once queue moves | Queue & counts | QA, Lead Programmer |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now); re-check once `docs/step-3` settles | No new unsearched names yet | – |
