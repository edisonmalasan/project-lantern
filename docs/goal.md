# The goal: the whole game, with all of Terraria's features

> This is a copy, so that the goal can be found in this folder too. The team works on the branch `next-playtest`, and [its goal.md](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/goal.md) is always the newest.

**To pick this goal up again after it is lost:** read this file, then [the team](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/agents/team.md), [the order of building](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/sandbox/roadmap.md) and the open [tickets](https://github.com/edisonmalasan/project-lantern/issues). Take the first line under "Now" that is not done.

## In the user's own words

Set by the user on 2026-12-23, 23:48, and again in the same words on 2026-12-24, 08:10:

> Okay then continue leading (as you are the Producer/Lead) this game project with the "docs\agents\team.md" and here is the full feature terraria has "docs\research\terraria-features.md" that i want to fully adapt in our game. I also approve in using Unity's cloud if its free and possible. Follow mattpocock workflow (SDD, TDD and more) and ill leave the decisions to you since i trust you. We can also remove the part where it would be tested by my friends. I will be testing it myself if its fully done. For now QA Test agent is enough for testing. Don't make mistakes and mega swarm it. Save this goal in "\docs\goal.md" so that we can retrieve whenever it will be lost

## What that means

1. **Every feature in [the user's Terraria list](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/research/terraria-features.md) gets a place in our game,** in our own form: our names, pictures, sounds, story and maps. [The coverage sheet](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/sandbox/coverage.md) shows where each one is.
2. **From Silksong:** the quality of look and characters, and how they move. Nothing copied.
3. **Online for up to four from the start,** and every step is saved.
4. **The workflow** is Matt Pocock's: spec, tickets, test first, build, review by somebody else. [The team sheet](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/agents/team.md) has the rules.
5. **QA checks every step. No playtest with friends.** The user plays the finished game.
6. **Unity's cloud may be used if it is free.** Nobody enters a payment card.
7. **The Producer decides,** except on money, accounts, legal questions and anything public.

## Done when

| # | Must be true | Now |
|---|---|---|
| 1 | Every line of the user's Terraria list is in a design sheet and in a step of the roadmap | Seven new sheets are in since 2026-12-24. The Game Designer closes what is left (`filling-gaps.md`), then QA checks the whole list again |
| 2 | Every step of the roadmap, 0 to 8, is built, and each of its tickets has tests that pass in Unity | Step 0 written, its last run was cut off. Step 1 has its tickets, and its rules are being written and tested without Unity (#58, #41) |
| 3 | Every ticket was reviewed by a role that did not write it, against the spec and our standards | Every ticket |
| 4 | QA passed every step in the running game: 0 serious faults | Waits for Unity |
| 5 | One zip of the finished game starts and can be played alone and by a Host with Guests | Waits for 2 |
| 6 | The user has played it and says yes | **The user**, at the end |

## Now, in this order

1. **The list against the design:** find what is missing, give it a form and a step.
2. **A place where Unity can run** (below). Without it nothing can be called working.
3. **Step 0:** the full test run on `fix/seen-in-pictures`, then join the new look to the main game ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)) and make the zip.
4. **Step 1:** the first World that can be dug ([#37](https://github.com/edisonmalasan/project-lantern/issues/37)), one ticket after the other.

While Unity cannot run, the team writes rules that can be checked without it, test first, and says "written, not run" about everything else.

## A machine for Unity

The PC went down ten times between 20:33 and 22:29 on 2026-12-23, mostly without Unity running, and again at 00:47 on 2026-12-24 during a long loop of rule tests. Such loops now run on GitHub's machines ([decision 42](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/decisions.md)). Any **one** of these is enough:

1. **This PC, repaired:** its memory tested or replaced ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)), then 24 hours without a crash.
2. **Unity's own cloud, Build Automation:** it runs the tests and makes the Windows build on Unity's machines. The price list seems to give about 200 free Windows minutes a month, enough for two or three full runs. **The user has agreed to it if it is free.** Checked on 2026-12-24: Unity answers that the free share is used up, although we never used it. Most likely the free plan must first be switched on for the account, which only the user can do (cloud.unity.com, Build Automation). If it asks for a card: stop. The steps after that are in [#15](https://github.com/edisonmalasan/project-lantern/issues/15).
3. **Another Windows PC,** borrowed. Unity may run on only one PC at a time for each person.

**GitHub's machines** run the rule tests, which need no Unity, on every push ([decision 42](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/decisions.md)). **They are not used for Unity itself:** Unity's manual does not support activating it that way, and Unity's own workflow file asks for a paid serial number.

**The Game Director's quality bar**, checked in the running game:

1. In a picture 300 pixels wide, you notice two lanterns and a thread first.
2. Somebody new can point to themselves, their friend and the danger within 3 seconds.
3. Every hit, given or taken, is seen and heard at once.
4. A new pair uses the Tether on each other without being told by a person.
5. After a loss you are playing again within 3 seconds, and you know how close you were.

## Rules

- The repository is public. Nothing private in code, sheets, tickets or commits ([decision 44](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/decisions.md)).
- No Unity on this PC before it is safe. Any blue screen or sudden restart starts the 24 hours again.
- Push after every small step: the PC can go down at any moment.
- The PC has 8 GB of memory: a further role starts only while more than 1 GB is free, at most six at the same time, and only one Unity (then at most two roles beside it).
- Nobody says "works" about something that has not run.
- No test is loosened to make it pass.
- **Never cut:** clear warnings, the thread, telling players apart, instant controls, hit sounds, the fast restart, saving.

**Done before this goal:** "Build 2 candidate", see [the status sheet](https://github.com/edisonmalasan/project-lantern/blob/next-playtest/docs/build-2-status.md).
