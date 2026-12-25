# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

## Working now (2026-12-25, 15:50)

| Role | On |
|---|---|
| Producer | Merging, approvals, this queue |
| Lead Programmer | #85: Nine Breaths and Seven Coats through their counts, then climbing and the Summer Beetle |
| Gameplay Programmer | #74's last count; sand that floats after its plant is gone, on `feat/lands-in` (#73, #81) |
| Item Programmer | #84, the Button Mice: its count |
| QA Tester | Reviews |

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Takes over this sheet. Reads the running counts, closes tickets that are merged, brings [team.md](team.md) and [step-2.md](../sandbox/step-2.md) up to date | – | Producer |
| 2 | Artist and Animator | [Sheet 2 of the new heads](../design-system/new-heads.md#sheet-2-after-the-users-look): nine poses, health, Ghosts, two masks with changed flames | – ([decision 73](../decisions.md)) | Art Director |
| 3 | Sound Composer | The sound plan of steps 1 and 2, then the first sounds: digging and placing for each kind of Block, the five Rarities, picking up, crafting | – | Game Director |
| 4 | UI/UX Designer | Making a character with 4 masks and 4 flame shapes instead of lamps and glasses; then the screens of step 2: the door that shows what a room is missing, Crumb's shop, paint | – (decision 73) | Artist, Writer |
| 5 | Designer | The 11 paintings of the Long Meadow, the far view first, one at a time | – ([decision 72](../decisions.md)) | Art Director |
| 6 | Writer Designer | The words of step 2: the new Items, Mobs and plants with their cards, Crumb's shop, the first two Quests, a new name for the "lamp cage" | – | Game Designer |
| 7 | Level Designer | The places of step 2 that nobody has drawn: the crooked house of Nobody Home as Blocks, Crumb's cellar, the open place of the Night of Lost Things | – | Game Designer |
| 8 | Game Designer | The tickets of 2h (the Dunes' six) and 2j (seven weapons), exact enough to build; the balance of stage 2 in `balance.json` | – | QA, Lead Programmer |
| 9 | Art Director | The verdict on sheet 2 and on each painting; which of the Designer's 64 items fit the look | 2, 5 | – |
| 10 | Game Director | Listens to the first sounds; a word on which boss changes the World | 3 | – |
| 11 | Marketing | Nothing to do. Next: the names of step 2 when the Writer has them (6) | 6 | – |
