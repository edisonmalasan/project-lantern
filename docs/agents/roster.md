# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.
6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) holds a ready-to-send brief for every idle role in queue order.

## Working now (2026-12-26, 07:40)

Six active slots are currently filled (5 once the Assistant Producer ends this turn). Memory hovers around 1 GB; nobody new starts below it.

| Role | Account | State (T3) | On | Next |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | `waiting` (5 GH/mem waits, 3 extra workers) | Merging, routing, watching `next-playtest` (`bbeee3ca`, run `51865410064`), `merge/paint` count (`51863482335`, queued), `count/gust` (`51863866115`, queued), `feat/postman` count (`51865414280`, queued) | Fill freed slots from **Who comes next** below (not more code) once memory > 1 GB |
| **Assistant Producer** | `antigravity_3` | `running` (ending now) | `docs/queue-2` (this roster, briefs, and independent check of all 19 run numbers in `STATE.md`) | Sleeps until next check / handoff |
| **Gameplay Programmer** | `codex_2` | `running` | `feat/postman-2` (`#96`, Lost Postman slice 2 — bat it back, Messages 48) | Rest of `#96` slices 2–5 |
| **Extra worker 1 (Nobody Home)** | `claudeAgent` (Sonnet) | `running` | `feat/nobody-home` (`#93`, slice 4 Cough — fixing Cough test setup; slices 1–3 passed QA, `count/gust` `51863866115` queued) | Slices 4–8 of `#93` |
| **Extra worker 2 (Shop)** | `claudeAgent` (Sonnet) | `waiting` (GH run `51865142429`) | `feat/shop-counter` (`#94`, 2H slice 2 — open, buy, sell, close; Messages 47, World file 14) | Finish 2H-2, QA review |
| **Extra worker 3 (Crumb's room)** | `claudeAgent` (Sonnet) | `running` (full GH run going) | `feat/crumb-room` (`#92`, 2G-4 — pushed mends at `c35fccd0` for Lead's 4 faults and QA's merge-room FAIL; 45 Crumb tests green) | QA re-check of `41971999..c35fccd0`, `crumb-room` count, then 2G-5 |

*Note on older extra workers:* the two earlier extra workers (weapons, Mobs) remain out until 2026-12-30, 03:00 and are not running.

## Accounts and blockers

- **Working accounts:** `claudeAgent` (Producer, Artist, Sound Composer, 3 extra workers), `codex` (Lead Programmer, Item Programmer, Level Designer), `codex_2` (Gameplay Programmer, Game Designer), `antigravity_2` (QA), `antigravity_3` (Assistant Producer), `antigravity_4` (Marketing).
- **Empty (`codex_3`, out of credits since 07:30):** **Art Director**, **Game Director**, **UI/UX Designer** — move each to `codex` or `codex_2` before starting.
- **Paused (`claudeAgent_2`):** **Writer Designer** — back **2026-12-27, 13:00**.
- **Missing T3 thread:** **Designer** (`768da47e` returns `thread_not_found`) — launch a new thread on `codex`/`codex_2` (or `claudeAgent`) before starting Brief 5.

## The queue — all 15 roles (+ Designer) and the 3 extra workers

A freed slot goes to **Who comes next** (#1 to #8 below) first, not to more code. Timestamps are Asia/Manila (UTC+8) from T3's thread list.

| # | Role | Account | Status & idle since | Next real work | Blocked by | Reviewed by |
|---|---|---|---|---|---|---|
| – | **Producer** | `claudeAgent` | Working (`waiting`) | Merges, approvals, routing | – | – |
| – | **Assistant Producer** | `antigravity_3` | Ending turn now | Queue, briefs, independent run checks | – | Producer |
| – | **Gameplay Programmer** | `codex_2` | Working (`running`) | `feat/postman-2` (`#96`, Lost Postman slice 2) | – | QA |
| – | **Extra worker 1–3** | `claudeAgent` | Working (3 active) | `#93` Nobody Home (`feat/nobody-home`), `#94` Shop (`feat/shop-counter`), `#92` Crumb's room (`feat/crumb-room`) | – | QA, Lead Programmer |
| **1** | **QA Tester** | `antigravity_2` | Idle since 2026-12-26 07:29 | Review `feat/paint-2` (`4c8d0127`, only `8af968ff..4c8d0127`), then re-check `feat/crumb-room` mends (`c35fccd0`) | Memory > 1 GB & free slot | – |
| **2** | **Artist and Animator** | `claudeAgent` | **Idle since 2026-12-25 18:07** (no account block) | [Four masks in motion and exported parts (`art/masks-parts`)](briefs.md#1-artist-and-animator-the-four-masks-in-motion-and-parts) under [style.md](../design-system/style.md) (trial look is settled and merged) | Slot & memory > 1 GB | Art Director (pictures), Lead Programmer (parts) |
| **3** | **Game Designer** | `codex_2` | **Idle since 2026-12-25 21:34** (no account block) | [Step 3 spec and tickets (`docs/sandbox/step-3.md`)](briefs.md#2-game-designer-the-spec-and-tickets-of-step-3) | Slot & memory > 1 GB | Lead Programmer, QA |
| **4** | **Level Designer** | `codex` | **Idle since 2026-12-25 23:02** (no account block) | [Places of step 3: Bad Orchard, Lampcaps, Leaf Deep, World 2000 × 600](briefs.md#3-level-designer-the-places-of-step-3) | Slot & memory > 1 GB | Game Designer, Lead Programmer |
| **5** | **Sound Composer** | `claudeAgent` | **Idle since 2026-12-25 23:03** (no account block) | [`mob-<material>-strike` and core player/friend moves (`tether-hold`, `tether-let-go`, `heal`, `jump`, `land`, `dash`, `lamp-touched`)](briefs.md#4-sound-composer-mob-strikes-and-player-moves) | Slot & memory > 1 GB (and Producer call on the 10 MB listening-file cap) | Game Director (measurable), user (by ear) |
| **6** | **Art Director + Designer** | `codex_3` / **missing thread** | Art Director idle since 2026-12-25 19:10; Designer thread gone | [First Long Meadow repainting per `style.md` reuse table + trial refinements](briefs.md#5-art-director-and-designer-first-repainting-of-the-long-meadow) | Move Art Director off `codex_3`; launch new Designer thread; slot & memory > 1 GB | Art Director (judges each piece) |
| **7** | **UI/UX Designer** | `codex_3` | Idle since 2026-12-26 07:27 | [Screens of step 3: full map, Accessories, potions, Dot & Quests](briefs.md#6-uiux-designer-the-screens-of-step-3) | Move off `codex_3`; slot & memory > 1 GB | Game Designer, Writer (when back) |
| **8** | **Writer Designer** | `claudeAgent_2` | Paused since 2026-12-25 22:40 | [Step 2 remaining words (`help.letter_bat`, `letter.friend`, `ticket-boot.md`, `night-stall.md` check, `#91` `.thread` lines)](briefs.md#8-writer-designer-remaining-step-2-words) | `claudeAgent_2` resets **2026-12-27, 13:00** | Game Designer / Producer |
| – | **Lead Programmer** | `codex` | Free since 2026-12-26 07:35 | Code reviews (`feat/shop-counter`, `feat/postman-2`, step 3 specs), merges (`merge/paint` + shop + postman), or next step 2 code after queue #1–#7 move | Non-code queue first | QA |
| – | **Item Programmer** | `codex` | Free since 2026-12-26 07:36 | Next step 2 items/rules (e.g. `#95` paint slice 3, 2I Ask Crumb, 2J Peg, 2S Other Boot) once non-code queue moves | Non-code queue first | QA, Lead Programmer |
| – | **Game Director** | `codex_3` | Idle since 2026-12-26 01:04 | Review Sound Composer's next listening file (Brief 4) or settle design questions | Move off `codex_3`; waits for Brief 4 | – |
| – | **Marketing** | `antigravity_4` | **Asleep** since 2026-12-25 22:14 | [Nothing new to search since `names-step-2.md`](briefs.md#7-marketing-step-3-name-search-asleep-for-now) — stays asleep until step 3 introduces new names | No new unsearched names | – |
