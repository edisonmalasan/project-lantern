# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **The Unity half is assembled but uncompiled:** `feat/unity-world` (`d1bc101b`, `Messages 66`). Keep it off `next-playtest` until Unity compiles it ([decision 77](../decisions.md)).
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.

## All roles — one line each (2026-12-29, 06:15, Asia/Manila)

Working now: Producer, Writer Designer and three helpers of the Producer (the ground of the Small World, reviews, the first two hours). Most other roles are paused; see the table.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | The counts of the letters, then their merge | Counts finishing |
| **Gameplay Programmer** | Paused | `3a.2` slice 3 is written and pushed (`feat/small-ground`); a helper goes on | Review |
| **Level Designer** | Paused until 2027-01-03, 12:15 | The worn finds went to the Gameplay Programmer | — |
| **Game Designer** | Paused | *The first two hours* against what has been built (`docs/first-two-hours-2`); a helper does it | Review of `feat/worn-finds` |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Paused | A first try of the field stone in moss (`art/field-stone-in-moss`): the stones are still too evenly spread. Then the sheet of the two worn finds (`docs/screens-worn-finds`) | The Artist's mends, then *Parasol Hat* and *Bucket and Spade* |
| **Writer Designer** | Working | Joins the worn finds and the uncle's last weapons on top of the beds (`merge/finds`) | What its reader asks |
| **Lead Programmer** | Paused | Everything is pushed: the reviews of `merge/beds` and `feat/worn-finds`, the Brewing Shelf's ticket | `feat/unity-world` up to date with `next-playtest` |
| **Item Programmer** | Paused | `3a.2` slices 1 and 2 done, slice 3 begun (`feat/small-ground`); the Gameplay Programmer goes on | Its time and memory, then a review |
| **Artist and Animator** | Paused | Three mends, *Parasol Hat* and *Bucket and Spade* are drawn and passed | Art Director |
| **UI/UX Designer** | Paused | The pictures of *Shopping List* and *Round Eyes* are drawn (`docs/screens-worn-finds`); the Writer Designer writes the page | A free place |
| **Game Director** | Paused | Going home passed their second look, on paper | A free place |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|
| **Level Designer** (from 2027-01-03) | Look at the Sunk City's third row of chambers at 386, and where Peg's cellar fits under it: only slots 14 and 15 do. Best before `3a.2` slice 7 is built | [Ticket 3a.2](https://github.com/edisonmalasan/project-lantern/blob/docs/ticket-small-ground/docs/sandbox/ticket-small-ground.md), sections 8 and 9 |

*Next code pickup for a free programmer:* `3a.1` slice 3, the plan of the Small World is saved, once slices 1 and 2 are merged.
