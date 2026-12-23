# The current goal: Build 2 runs, and friends can play it

Set again on 2026-12-23, 22:45, by the Producer, because the user asked for it. The goal before it, "Build 2 candidate" (written and reviewed, not run), is **done**: all eight lines have proof in [the status sheet](build-2-status.md).

**Finish the new look on a machine that does not crash, join it to the main game, and give the user one zip that friends can play.** After that, build step 1 of the sandbox: the first World that can be dug ([#37](https://github.com/edisonmalasan/project-lantern/issues/37)).

**Where we are going:** a sandbox with all of Terraria's features, large and small, with many awesome weapons and their Rarity, and the quality of look and movement of Silksong. All of it our own. See [design.md](design.md) and [the order of building](sandbox/roadmap.md).

## Done when

| # | Must be true | Who | Now |
|---|---|---|---|
| 1 | There is a machine for Unity that does not crash (see below) | **The user** | Open |
| 2 | All tests pass on the final commit of `fix/seen-in-pictures` | Lead Programmer | Written and reviewed. The full run was cut off by a crash |
| 3 | The new look is on the main game, with a tag on the commit before it ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)) | Producer | Waits for 2 |
| 4 | The zip is made from that commit. It starts, and a Host and a Guest can join each other | Lead Programmer | Waits for 3 |
| 5 | The user has played it for about 30 minutes with sound, following [next-build.md](next-build.md), and says yes or no | **The user** | Waits for 4 |
| 6 | One win and one loss from the finished zip, on two PCs ([#12](https://github.com/edisonmalasan/project-lantern/issues/12)) | **The user**, with a friend | Waits for 4 |

**On paper while line 1 is open**, one job at a time: the Guest's gliding in the online tests ([#36](https://github.com/edisonmalasan/project-lantern/issues/36)), then its review by QA. No new features: nothing piles up that has not run.

## A machine for Unity

The PC went down ten times between 20:33 and 22:29 on 2026-12-23, mostly without Unity running. Any **one** of these is enough:

1. **This PC, repaired:** its memory tested or replaced ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)), then 24 hours without a crash.
2. **Unity's own cloud, Build Automation:** it runs the tests and makes the Windows build on Unity's machines. The price list seems to give about 200 free Windows minutes a month, enough for two or three full runs. The user has to agree, because our code goes to Unity, and has to sign in. Not known until we look: whether a free account gets those minutes without a payment card, whether Git LFS works, and whether there is a time limit.
3. **Another Windows PC,** borrowed. Unity may run on only one PC at a time for each person.

**Not used:** GitHub's machines with the free Unity licence. Unity's manual does not support activating it that way, and Unity's own workflow file asks for a paid serial number.

**The Game Director's quality bar**, checked in the running game:

1. In a picture 300 pixels wide, you notice two lanterns and a thread first.
2. Somebody new can point to themselves, their friend and the danger within 3 seconds.
3. Every hit, given or taken, is seen and heard at once.
4. A new pair uses the Tether on each other without being told by a person.
5. After a loss you are playing again within 3 seconds, and you know how close you were.

## Rules

- No Unity on this PC before it is safe. Any blue screen or sudden restart starts the 24 hours again.
- Push after every small step: the PC can go down at any moment.
- Nobody says "works" about something that has not run. A failed test goes back to its owner before the next full run.
- After any change to the game, the checks are run again.
- The user decides on `design.md`, money, accounts and anything public. The Producer approves the team's work.
- **Never cut:** clear warnings, the thread, telling players apart, instant controls, hit sounds, the fast restart.
