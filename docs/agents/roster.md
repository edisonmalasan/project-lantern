# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **The Unity half is assembled but uncompiled:** `feat/unity-world` (`d1bc101b`, `Messages 66`). Keep it off `next-playtest` until Unity compiles it ([decision 77](../decisions.md)).
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.

## All roles — one line each (2026-12-29, 06:15, Asia/Manila)

Working now: Producer, Item Programmer, Gameplay Programmer, Lead Programmer, Art Director and one helper of the Producer (joining what waits behind the letters, `merge/beds`). That is six, the most at one time.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | The counts of The Boot, then its merge | Counts finishing |
| **Gameplay Programmer** | Working | Finishes the worn finds, slices 1 to 5, and joins them with 6 to 11 (`feat/worn-finds`) | Review |
| **Level Designer** | Paused until 2027-01-03, 12:15 | The worn finds went to the Gameplay Programmer | — |
| **Game Designer** | Free | Read The Boot: one double Light found | Review of `feat/worn-finds` |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Free | Judged Peg (passed), the things in the World, the weapons in use and the two costumes | The Artist's mends, then *Parasol Hat* and *Bucket and Spade* |
| **Writer Designer** | Working | Brings the pages of open tickets and briefs up to date (`docs/pages-december-29`) | What its reader asks |
| **Lead Programmer** | Free | Reviewed the joins of `merge/beds`: sound, three planted mistakes to mend | `feat/unity-world` up to date with `next-playtest` |
| **Item Programmer** | Working | The ground of the Small World, `3a.2` slices 1 and 2 (`feat/small-ground`) | Its time and memory, then a review |
| **Artist and Animator** | Working | Three mends for the Art Director, then *Parasol Hat* and *Bucket and Spade* on the body (`art/night-mends`) | Art Director |
| **UI/UX Designer** | Free | The [going-home screens](../sandbox/screens-going-home.md) are done and merged | A free place |
| **Game Director** | Free | Going home passed their second look, on paper | A free place |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|
| **Art Director** | Second look at the three mends the Artist has pushed: one continuous grin, the apple tree's shadows and light, and what the weapons in use hid of the masks and the fist | `art/night-mends` (`a6c5b3c9`), against the verdicts at the end of [worn-costumes.md](../design-system/worn-costumes.md), [world-things.md](../design-system/world-things.md) and [weapons-in-use.md](../design-system/weapons-in-use.md) |
| **UI/UX Designer** | Draw on paper the two worn finds that only their wearer sees, and that no screen sheet has: the names on the card of the *Shopping List*, and the outline that *Round Eyes* gives to Mobs in the dark | [Ticket 3H.2](https://github.com/edisonmalasan/project-lantern/blob/docs/ticket-worn-finds/docs/sandbox/ticket-worn-finds.md), its rulings; [the words](../sandbox/words-step-2.md#things-to-wear-and-to-use); outline not in a danger's, a player's or a thread's colour |
| **Game Designer** | Write the build ticket for `3I.1`, the Brewing Shelf: one batch, saved with the World, finished for 1 Light. No code or ticket exists, and it needs no other step 3 slice | [Row 3I and section 4](../sandbox/step-3.md#4-the-order-for-two-to-four-programmers), [numbers](../sandbox/step-3-numbers.md#3i--shelf), [the Shelf on the screen](../sandbox/screens-three.md#brewing-on-the-shelf) |
| **Game Director** | Read *The first two hours* against what has been built since: it says nothing of the Lost Postman, going home, the bed of one's own or the worn finds. Our first playtest is measured against that page. A review with cures; the Game Designer mends | [first-two-hours.md](../sandbox/first-two-hours.md) (of 2026-12-25), [ticket-postman.md](../sandbox/ticket-postman.md), [ticket-going-home.md](../sandbox/ticket-going-home.md) |
| **Level Designer** (from 2027-01-03) | Look at the Sunk City's third row of chambers at 386, and where Peg's cellar fits under it: only slots 14 and 15 do. Best before `3a.2` slice 7 is built | [Ticket 3a.2](https://github.com/edisonmalasan/project-lantern/blob/docs/ticket-small-ground/docs/sandbox/ticket-small-ground.md), sections 8 and 9 |

*Next code pickup for a free programmer:* `3a.1` slice 3, the plan of the Small World is saved, once slices 1 and 2 are merged.
