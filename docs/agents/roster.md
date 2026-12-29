# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **The Unity half is assembled but uncompiled:** `feat/unity-world` (`8eb956d6`, `Messages 78`). Keep it off `next-playtest` until Unity compiles it ([decision 77](../decisions.md)).
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.

## All roles — one line each (2026-12-29, 11:55, Asia/Manila)

Working now: Producer and one helper of the Producer (the ground of the Small World). "Free" means ready, waiting for memory or a place.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | `trial/beds` (`merge/beds` joined with the letters), its counts, then its merge | Counts finishing |
| **Gameplay Programmer** | Free | `feat/first-evening` is mended and green | Proofs 9 and 10 of the Brewing Shelf, with the Item Programmer first in line |
| **Level Designer** | Paused until 2027-01-03, 12:15 | The worn finds went to the Gameplay Programmer | — |
| **Game Designer** | Free | `feat/first-evening` against *The first two hours*: does the evening still flow | It being green |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Free | The third Forge passed and is merged | The next painting to judge |
| **Writer Designer** | Free | Review of proofs 7 and 8 of the Brewing Shelf; then a small ticket from the [five trials of the Game Director](../sandbox/first-two-hours.md) | A place |
| **Lead Programmer** | Free | A second look at `feat/first-evening`; then the mends of slice 4 and slices 5 and 6 of `feat/small-ground` | Memory |
| **Item Programmer** | Free | Proofs 7 and 8 of `feat/brewing-shelf` are green | Their review, then proofs 9 and 10 (`Messages 85`) |
| **Artist and Animator** | Free | The third Forge is painted (`art/painted-forge-3`) | The next open item of the painter's queue in [later-slices.md](later-slices.md) |
| **UI/UX Designer** | Free | The pictures of the two worn finds are done and merged | The next screen that changes |
| **Game Director** | Free | Their look at *The first two hours* is merged | The next thing that can be played |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* see the table.
