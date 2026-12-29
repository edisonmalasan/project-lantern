# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **The Unity half is assembled but uncompiled:** `feat/unity-world` (`d1bc101b`, `Messages 66`). Keep it off `next-playtest` until Unity compiles it ([decision 77](../decisions.md)).
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.

## All roles — one line each (2026-12-29, 11:55, Asia/Manila)

Working now: Producer, Item Programmer, Gameplay Programmer, UI/UX Designer and one helper of the Producer (the ground of the Small World). "Free" means ready, waiting for memory or a place.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | The counts of `merge/beds`, then its merge | Counts finishing |
| **Gameplay Programmer** | Working | Mends and finishes `feat/first-evening` | A review |
| **Level Designer** | Paused until 2027-01-03, 12:15 | The worn finds went to the Gameplay Programmer | — |
| **Game Designer** | Free | `feat/first-evening` against *The first two hours*: does the evening still flow | It being green |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Free | The field stone in moss, third try, is pushed (`art/field-stone-in-moss`) | The Artist's verdict on it |
| **Writer Designer** | Free | The ticket for the ore is done (`docs/ticket-small-ore`, goes with `feat/small-ground`); proofs 4 to 6 of the Shelf reviewed | Review of `feat/first-evening` when it is green |
| **Lead Programmer** | Free | Slice 4 of `feat/small-ground` reviewed: three checks to mend | `feat/unity-world` up to date with `next-playtest` |
| **Item Programmer** | Working | Proofs 7 and 8 of `feat/brewing-shelf` (`Save 24`) | A review, then proofs 9 and 10 |
| **Artist and Animator** | Free | Verdict on the field stone in moss, then the painter's queue in [later-slices.md](later-slices.md) | A place |
| **UI/UX Designer** | Working | The painted wall in the pictures of the two worn finds (`docs/worn-finds-wall`) | Art Director |
| **Game Director** | Free | A look at *The first two hours* | A place |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* `feat/unity-world` up to date with `next-playtest`.
