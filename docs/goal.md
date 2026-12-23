# The current goal: Build 2 candidate

Set on 2026-12-23 by the Producer, with the Game Director, Lead Programmer and QA. The eight pieces are in [the team plan](team-plan.md), section 3.

**Finish writing and reviewing the improved first fight, ready for its first run. Then stop adding code until it has run.**

"Candidate" means written, reviewed and **not run**. The PC crashes, so running it is the next goal.

## Done when

Each line needs proof in `docs/build-2-status.md`: who checked, which commit, what the result was. All proof is for **one final commit** on `next-playtest`. Any later change to the game means the checks are run again.

| # | Must be true | Proof |
|---|---|---|
| 1 | All eight pieces are on `next-playtest` and pushed | Commit for each |
| 2 | A fresh clone passes `tools/check.py`: the code compiles with 0 errors, no asset or reference is missing, no ID is used twice, every image and sound is a real file, no file is over 50 MB | Its saved output |
| 3 | Every piece passed a review by a role that did not make it. New online messages were read line by line, because the compiler cannot check them | Reviewer and verdict |
| 4 | QA read the final commit. **0 serious bugs.** Smaller ones are listed. What only a running game can show is marked "not proven" | QA's list |
| 5 | The Art Director passed every picture in the game's files. No player, hook or thread uses a danger colour | Verdict and colour check |
| 6 | Every changed rule has a test, marked "written, not run" | List of tests |
| 7 | The old zip opens and its fingerprint is written down. `first-playable` has no change in `game/` or `tools/` since `226fa4a` | Fingerprint and comparison |
| 8 | `docs/next-build.md` says exactly what to run, try and decide next | The Lead Programmer agrees with it |

**A serious bug** crashes or hangs the game, stops friends joining or leaving, traps a player, makes two screens disagree about health, Light, the Tether or the boss, hides a warning or an attack, or breaks a rule in `first-fight.md`.

## The next goal: run it

**Stopped again on 2026-12-23, 20:33:** five crashes in 25 minutes, four of them without Unity ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)).

**Started on 2026-12-23, about 16:30.** The plan was to wait until the PC is repaired, or its memory tests are clean, **and** it has then gone 24 hours without a crash. The user then wrote that the PC is safe and to use Unity again.

1. Fresh import, small groups of tests, the full run, a build. Check the crash log after each step.
2. The user plays for about 30 minutes, following docs/next-build.md, with sound, on keyboard and controller, and says yes or no to the look.
3. One win and one loss from the finished zip on a second PC.

Any blue screen stops everything and starts the 24 hours again. A failed test goes back to its owner before the full run.

**The Game Director's quality bar**, checked in the running game:

1. In a picture 300 pixels wide, you notice two lanterns and a thread first.
2. Somebody new can point to themselves, their friend and the danger within 3 seconds.
3. Every hit, given or taken, is seen and heard at once.
4. A new pair uses the Tether on each other without being told by a person.
5. After a loss you are playing again within 3 seconds, and you know how close you were.

## Rules

- No Unity before the PC is safe.
- Nothing from the "later" list: spear, hammer, outfits, crafting, saves, new rooms, three or four players.
- The user decides on `design.md`, money and anything public.
- Push after every step. Nobody says "works" about something that has not run.
- Two rounds of fixes for each piece at most. Then the Game Director cuts, in this order: music, extra sparks and background detail, the settings page except volume and shake.
- **Never cut:** clear warnings, the thread, telling players apart, instant controls, hit sounds, the fast restart.
