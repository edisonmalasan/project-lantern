# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 17:35)

| Role | On | Then |
|---|---|---|
| Producer | Merging, approvals, pending design and art decisions | |
| Gameplay Programmer | [#87](https://github.com/edisonmalasan/project-lantern/issues/87), the creatures of the Singing Dunes (`feat/sand-gulp`, Sand Gulp; `check/gulp-older` queued, 51762222281). #74's rules are merged (`Messages.Version` 28; three small weapon pieces kept on #74) | The rest of #87, or **2C, back walls and the hammer** (drafted in [ticket-back-walls.md](../sandbox/ticket-back-walls.md)) |
| Designer | [The 11 paintings of the Long Meadow](briefs.md#5-designer-the-paintings-of-the-long-meadow) (`art/meadow-paintings`; **9 of 11 PASSED**: first seven through `4b91670c`, plus 6 flowers/grass `a7f25c07` and 7 hazel `614f5c44`) | Last 2 sheets (3 field stone, 5 small things) |

*Sleeping while GitHub counts:* **Lead Programmer** (#85: Still Coming merged as `Messages.Version` 30; Nine Breaths counting on `51760242916`; Summer Beetle green & QA PASS, waits to be counted; questions S3 and S4 of the sound plan open) and **Item Programmer** (#84 Button Mice merged as `Messages.Version` 29 and closed; #86 the Reel queued on `51760239082`; then *Bell Pull* and *Under Glass*, the missing two thirds of #80, and renaming "lamp cage" to "brow plate" once `docs/words-step-2` is merged). *Paused on API limit (17:13):* **Game Designer**.

**Memory check (17:22):** 659 MB free of 7598 MB (below the 1 GB floor), so nobody new starts until memory rises above 1 GB.

**For the programmers, open and blocked by nothing:** of the home nobody has begun back walls and the hammer (2C, [draft](../sandbox/ticket-back-walls.md)) or a room that counts (2F, [draft](../sandbox/ticket-rooms.md)), and all of Crumb, the shop, Peg and paint wait for those two. "Somebody moves in with you" is half of what step 2 promises. QA reads both ticket drafts before they are opened on GitHub.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Artist and Animator | **Sheet 2 PASSED and merged** (`366c91f2`). **Can start:** [after sheet 2](briefs.md#artist-and-animator--after-sheet-2) (`art/masks-parts`, motion proof first), and **review** UI/UX's `docs/screens-step-2` (`b10d0f56`: masks, room for pictures). *Integration note from Art Director (9 of 11 Meadow):* under bright lamp light a yellow flower drops to 7.79 from Snare — mix 15% toward its own luminance before lighting (8.35) and recheck in the final scene | – | Art Director (pictures), Lead Programmer (parts) |
| 3 | Sound Composer | **Sound plan PASSED and merged** (`3bdb920f`), with five mends and four cuts (`docs/sound-direction.md`). **Can start:** part 2 of [the brief, the first sounds](briefs.md#3-sound-composer-the-sound-plan-of-steps-1-and-2-and-the-first-sounds) — digging, placing and picking up can begin now; each mend comes before the sounds it names | – | Game Director, on paper. **Only the user can hear them** |
| 4 | UI/UX Designer | **Brief 4 is done** (`docs/screens-step-2`, `b10d0f56`, 0 faults in `screens_check.py`). Producer decided yes to all five design points. **Can start (small):** put the Writer's sentences from `docs/words-step-2` (`0e65132a`, section 4: three RETURN on shop, door card and back walls) into `screens-two.md`. Still waits on Artist review (masks, room for pictures) | Artist (review) | Artist, Writer |
| 5 | Designer | **Working now** on [the 11 paintings of the Long Meadow](briefs.md#5-designer-the-paintings-of-the-long-meadow) (`art/meadow-paintings`; **9 of 11 PASSED**: through `4b91670c` + flowers `a7f25c07` + hazel `614f5c44`; continuing last 2 sheets, 3 and 5). Audition on `art/audition-inventory` (`ab0d492b`) | – ([decision 72](../decisions.md)) | Art Director |
| 6 | Writer Designer | **Brief 6 is done** (`docs/words-step-2`, `0e65132a`, all five parts + review of `docs/screens-step-2` sentences). Waits for Game Designer review | Game Designer | Game Designer |
| 7 | Game Designer | [The tickets of 2h and 2j, and the balance of stage 2](briefs.md#7-game-designer-the-tickets-of-2h-and-2j-and-the-balance-of-stage-2) *(paused on API limit at 17:13)*. Also open: review `docs/words-step-2` (`0e65132a`); answer small questions in [2C](../sandbox/ticket-back-walls.md) and [2F](../sandbox/ticket-rooms.md); question S5 of the sound plan; four small questions from `docs/screens-step-2` and found lamp metals/glasses in `filling-gaps.md`; if the user picks the Long Herd, why the sea drops (with Writer) | API limit | QA, Lead Programmer |
| 8 | Level Designer | **Can start:** [a look at what was built, and the crooked house before and after](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after). The three places first asked for here are built already, on `feat/lands-in` | – | Game Designer |
| 9 | Art Director | Sheet 2 **PASS** merged (`366c91f2`), and **PASS** on 9 of 11 Meadow paintings (through `4b91670c` + flowers `a7f25c07` + hazel `614f5c44`). **Can start:** review the Designer's 64 audition items (`art/audition-inventory`, `ab0d492b`), then the last 2 Meadow paintings and the Artist's motion proof (`art/masks-parts`) | – (audition ready; last 2 paintings on 5, motion proof on 2) | – |
| 10 | Game Director | Sound plan **PASS** merged (`3bdb920f`, five mends; Long Herd / Long Patience question written for the user). **Nothing in hand** — sleeps until the first sounds or another design question comes up | 3 (first sounds) | – |
| 11 | Marketing | **Can start:** check the new names from `docs/words-step-2` (`0e65132a`, section 6) | – | – |

The Game Designer went before the Level Designer: 2h is the next work for a programmer in the lands, and the Level Designer's was smaller than thought.
