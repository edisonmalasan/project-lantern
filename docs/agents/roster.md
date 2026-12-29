# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **The Unity half is assembled but uncompiled:** `feat/unity-world` (`8eb956d6`, `Messages 78`). Keep it off `next-playtest` until Unity compiles it ([decision 77](../decisions.md)).
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.

## All roles — one line each (2026-12-29, 14:20, Asia/Manila)

Working now: Producer, Writer Designer and four helpers of the Producer (the ores, `3b`, on `feat/small-ore`; the Oiler, slice 1 of #103, on `feat/oiler`; the Chime Mite, slice 4 of #103, on `feat/chime-mite`; the side-land Gulps). "Free" means ready, waiting for memory or a place.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | The counts of `merge/finds`, then its merge | Counts finishing |
| **Gameplay Programmer** | Paused | Slices 1 to 3 of [#102](https://github.com/edisonmalasan/project-lantern/issues/102) are pushed (`feat/first-two-hours` `632b5857`); a helper mends one test and reviews | — |
| **Level Designer** | Paused until 2027-01-03, 12:15 | The worn finds went to the Gameplay Programmer | — |
| **Game Designer** | Paused | Nothing unfinished | A look at the ticket for the Wheelhouse |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Paused | Nothing unfinished | The two side-land Gulps, to judge |
| **Writer Designer** | Working | Review of slices 7 to 9 of `feat/small-ground` and its mends | Review of the Oiler |
| **Lead Programmer** | Paused | `trial/finds` and `trial/small` are pushed and green | Review of the join on `trial/small` |
| **Item Programmer** | Paused | The Brewing Shelf is finished and green (`938aa507`); its count runs | What the count finds |
| **Artist and Animator** | Paused | Nothing unfinished | *Lucky Gulp* and the three bees |
| **UI/UX Designer** | Paused | The parts of the snow and sand Gulps are painted (`art/painted-side-gulps`); a helper cuts them | — |
| **Game Director** | Paused | Their look at *The first two hours* is merged | The next thing that can be played |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* see the table.
