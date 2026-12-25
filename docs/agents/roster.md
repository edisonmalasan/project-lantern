# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 17:55)

| Role | On | Then |
|---|---|---|
| Producer | Merging, approvals, stacking Summer Beetle on Nine Breaths (`merge/breaths`, QA PASS, waiting on rules run `51765208990`). Side lands (`#73` closed, `#81`) and all 14 Long Meadow paintings are merged | Start the post-18:00 order as slots and memory allow |
| Gameplay Programmer | [#87](https://github.com/edisonmalasan/project-lantern/issues/87), Singing Dunes (Loose End, then joining Sand Gulp with the merged lands) | Rest of `#87`, or [#89](https://github.com/edisonmalasan/project-lantern/issues/89) (2C) |
| Art Director | Reviewing the Designer's 64 audition items (`art/audition-inventory`, `ab0d492b`) and choosing what to paint next | Artist's motion proof (`art/masks-parts`) |
| Marketing | Checking the new step 2 names (`docs/words-step-2`, `0e65132a`, section 6) | Sleeps until next batch of names |

**After 18:00 (when the other Claude account resets), start in this order** (each brief checked after the lands merge):
1. **Lead Programmer** (`#85`: Summer Beetle + `ClearIce` thawing now that the lands are merged, Frost Gulp, Umbrella Bat; S3 & S4 of sound plan)
2. **Item Programmer** (`#86` the Reel merge → `#80` *Bell Pull*, *Under Glass* and Old Hush's new cards → brow-plate rename from `docs/words-step-2` → [#89](https://github.com/edisonmalasan/project-lantern/issues/89) 2C)
3. **Artist and Animator** ([masks' parts first, then `docs/screens-step-2` review and putting the 14 merged Long Meadow paintings together](briefs.md#artist-and-animator--after-sheet-2))
4. **Game Designer** ([2j seven weapons + remaining 2h "exactly" + stage 2 balance + `docs/words-step-2` review + 10 small questions on #89/#90 + S5](briefs.md#7-game-designer-the-ticket-of-2j-remaining-exactly-of-2h-and-the-balance-of-stage-2))
5. **Sound Composer** ([part 2, the first sounds, following the five mends and four cuts](briefs.md#3-sound-composer-the-first-sounds-of-steps-1-and-2))
6. **Level Designer** ([look at merged `ticket-lands-places.md`, crooked house before/after, Crumb's way home, Night of Lost Things](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after))

**For the programmers, open and blocked by nothing:** the two home tickets are QA-reviewed and open on GitHub — **[#89](https://github.com/edisonmalasan/project-lantern/issues/89)** (2C, back walls and the hammer, [spec](../sandbox/ticket-back-walls.md), can start now) and **[#90](https://github.com/edisonmalasan/project-lantern/issues/90)** (2F, a room that counts, [spec](../sandbox/ticket-rooms.md), after `#89`). Crumb, the shop, Peg and paint all wait for those two.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Artist and Animator | **Sheet 2 PASSED and merged** (`366c91f2`). **After 18:00 (#3):** [masks' parts first (`art/masks-parts`, motion proof first), then review `docs/screens-step-2` (`c1e2abf9`), then assemble the 14 merged Long Meadow paintings](briefs.md#artist-and-animator--after-sheet-2) (smooth middle oak join; 15% luminance mix on front yellow flower) | 18:00 limit | Art Director (pictures), Lead Programmer (parts) |
| 3 | Sound Composer | **Sound plan PASSED and merged** (`3bdb920f`, five mends, four cuts). **After 18:00 (#5):** [part 2, the first sounds](briefs.md#3-sound-composer-the-first-sounds-of-steps-1-and-2) — digging, placing and picking up now; each mend before the sounds it names | 18:00 limit | Game Director, on paper. **Only the user can hear them** |
| 4 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Producer said yes to all five design points. Waits only for the Artist's look at the masks and room for pictures | Artist (review) | Artist |
| 5 | Designer | **All 14 Long Meadow paintings PASSED and merged.** Sleeps until the Art Director picks what to paint next from the audition (`art/audition-inventory`, `ab0d492b`) | Art Director | Art Director |
| 6 | Writer Designer | **Brief 6 is done** (`docs/words-step-2`, `0e65132a`, all five parts). Waits for Game Designer review and merge | Game Designer | Game Designer |
| 7 | Game Designer | **After 18:00 (#4):** [2j seven weapons, remaining 2h "exactly", stage 2 balance, `docs/words-step-2` review, S5, and the 10 small questions on #89 and #90](briefs.md#7-game-designer-the-ticket-of-2j-remaining-exactly-of-2h-and-the-balance-of-stage-2) | 18:00 limit | QA, Lead Programmer |
| 8 | Level Designer | **After 18:00 (#6):** [a look at what was merged in `next-playtest`, and the crooked house before and after](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after) | 18:00 limit | Game Designer |
| 9 | Art Director | **Working now:** reviewing the Designer's 64 audition items (`art/audition-inventory`, `ab0d492b`) and choosing what to paint next. Sheet 2 and all 14 Meadow paintings are merged | – | – |
| 10 | Game Director | Sound plan **PASS** merged (`3bdb920f`). **Nothing in hand** — sleeps until the first sounds or another design question comes up | 3 (first sounds) | – |
| 11 | Marketing | **Working now:** checking the new names of step 2 (`docs/words-step-2`, `0e65132a`, section 6) | – | – |

The Game Designer went before the Level Designer: 2h is the next work for a programmer in the lands, and the Level Designer's was smaller than thought.
