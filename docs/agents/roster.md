# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 16:05)

| Role | On | Then |
|---|---|---|
| Producer | Merging, approvals | |
| Lead Programmer | #85: Still Coming and Nine Breaths through their counts, then the Summer Beetle, whose numbers are written | The rest of #85. Questions S3 and S4 of the sound plan, and the one on the thread and the hand in a wall (`new-heads.md` on `art/masks-verdict-2`: a stretched hand reaches up to 0.31 Blocks beyond the box), between two pieces of work |
| Gameplay Programmer | #74's last four branches; sand that floats after its plant is gone (#73, #75) | **2C, back walls and the hammer** (below) |
| Item Programmer | #84, the Button Mice: its count | #86, the Reel. Then *Bell Pull* and *Under Glass*, the missing two thirds of #80 |
| QA Tester | Reviews | |

**For the programmers, open and blocked by nothing:** of the home nobody has begun back walls and the hammer (2C) or a room that counts (2F), and all of Crumb, the shop, Peg and paint wait for those two. "Somebody moves in with you" is half of what step 2 promises. Neither has a ticket on GitHub yet.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Artist and Animator | **[Sheet 2 of the new heads](briefs.md#2-artist-and-animator-sheet-2-of-the-new-heads) is drawn, and two poses came back:** swing and run, where a hand is hidden. **Can start,** a small piece: [what to do](briefs.md#the-two-poses-that-came-back). The parts for Unity come after the PASS | – | Art Director |
| 3 | Sound Composer | **The plan is written** (`sound/steps-1-2`, 290ee651). Next, part 2 of [the brief, the first sounds](briefs.md#3-sound-composer-the-sound-plan-of-steps-1-and-2-and-the-first-sounds): digging and placing, five of the six Rarities (Quiet is silent), picking up, crafting | The Producer's go | Game Director, on paper. **Only the user can hear them** |
| 4 | UI/UX Designer | Making a character with 4 masks and 4 flame shapes; then the screens of step 2: the door, Crumb's shop, paint ([brief](briefs.md#4-uiux-designer-making-a-character-with-masks-then-the-screens-of-step-2)) | – (decision 73) | Artist, Writer |
| 5 | Designer | [The 11 paintings of the Long Meadow](briefs.md#5-designer-the-paintings-of-the-long-meadow), the far view first, one at a time | – ([decision 72](../decisions.md)) | Art Director |
| 6 | Writer Designer | [The words of step 2](briefs.md#6-writer-designer-the-words-of-step-2), with a new name for the "lamp cage" | – | Game Designer |
| 7 | Game Designer | [The tickets of 2h and 2j, and the balance of stage 2](briefs.md#7-game-designer-the-tickets-of-2h-and-2j-and-the-balance-of-stage-2). Also question S5 of the sound plan: do the four small bosses fight in step 2? | – | QA, Lead Programmer |
| 8 | Level Designer | [A look at what was built, and the crooked house before and after](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after). The three places first asked for here are built already, on `feat/lands-in` | – | Game Designer |
| 9 | Art Director | Verdict on sheet 2 given (`art/masks-verdict-2`, 44c44f3b): all but two poses pass. Next: those two again, then each painting. Then which of the Designer's 64 items fit the look: they are in the Designer's own worktree, folder `art-audition/inventory`, in no branch | 2 for the poses, 5 for the paintings | – |
| 10 | Game Director | **Can start.** Reads the sound plan (`docs/sound-direction.md` on `sound/steps-1-2`, from "The sounds of steps 1 and 2" on) against its five ideas, and answers S1 and S2 at its end; a word on which boss changes the World (the user decides) | – | – |
| 11 | Marketing | Nothing to do. Next: the names of step 2 when the Writer has them | 6 | – |

The Game Designer went before the Level Designer: 2h is the next work for a programmer in the lands, and the Level Designer's was smaller than thought.
