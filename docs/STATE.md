# State: the goal, and where we are

**Lost the thread? Read this file first.** Then [the team](agents/team.md), and the ticket of the line you take up. The full checklist for "done" is in [goal.md](goal.md), the order of building in [the roadmap](sandbox/roadmap.md).

## The goal, in the user's own words

Set on 2026-12-24, 17:33:

> Continue leading the team and working on this project (as you are the Producer/Lead) this game project with the "docs\agents\team.md" and here is the full feature terraria has "docs\research\terraria-features.md" that i want to fully adapt in our game. Follow mattpocock workflow (SDD, TDD and more) and ill leave the decisions to you since i trust you. I think its better also to have docs/STATE.md where we can save the current state. I also want you to Save this goal in STATE.md to retrieve whenever it will be lost.

It carries on the goal of 2026-12-23. What that one added still holds: QA tests, not the user's friends; the user plays the finished game; Unity's cloud may be used if it is free. Its words are in [goal.md](goal.md).

## Where we are

As of **2026-12-24, 23:35**. The branch everybody works from is `next-playtest`.

- **Step 0, the fight:** built. Its last full run in Unity was cut off by a crash ([#13](https://github.com/edisonmalasan/project-lantern/issues/13)).
- **Step 1, the first World ([#37](https://github.com/edisonmalasan/project-lantern/issues/37)):** its rules are written and tested without Unity, one ticket after the other. **Nothing of step 1 has run in Unity yet.**
- **Steps 2 to 8:** designed, not built. Every line of the user's Terraria list has its place, or is a question for the user ([line by line](sandbox/coverage-user-list.md)).

### Rules that are done and merged

Digging and placing (#41), drops and the bag (#44), saving, visits and the lock (#42), light (#43), joining late (#39), crafting (#45), the World maker (#46), the view behind the World (#60), finds and Rarity (#51), the first three Mobs (#48), the thread on Blocks (#40), chests, stations, lamps and doors (#59), the first three weapons (#49), three more Mobs (#52), Old Hush among Blocks (#50), finding each other (#55), three more weapons (#53), saving finds, coins and gifts (#51), what Host and Guest tell each other about the World, its Mobs and the thread (#61, most of #63), enough for four players (#62), one table with a line for each Block (#65), which land a place belongs to (#66; `KnownKinds` 3, `Messages.Version` 4), falling and getting up in a dug World (#47; the World's file is now version 5), the Bright and the Dim (#67; at nightfall its Mobs come little by little; its hour is saved and sent after #61, and the reader must refuse a time so large that it overflows). All 213 pictures of the first World are drawn and passed.

### In work

| Ticket | Who | Branch | State |
|---|---|---|---|
| #54 Grumpy Box, Doorknocker | Extra worker, weapons | `feat/weapon-rules-3` | QA passed the mends at cd08dc7 (`fix/box-notes`), and with them the slope test of #53. Rules green (51579806982). List 51579806938 was cut off after 90 minutes, but its own 20 entries (`box-notes`) were all noticed. Left: "not where another box is" in `weapons-3` (82 of 83), next-playtest into it, green rules, and the list `folder-windows` once more. `KnownKinds` 3 is used here and by #66, which is merged: they may share it only if nobody has played a build with 3 before the second one is merged; otherwise this one takes 4. Its red Windows part is only the old limit of 180 seconds in `tools/break_rules.py`; it is 480 in next-playtest, so merge that in and count again. |
| #56 Walking Kettle | Extra worker, weapons | `feat/kettle-rules` | After the mend of #54 |
| [#69](https://github.com/edisonmalasan/project-lantern/issues/69) the Gulp: hopping, and what it ate | Gameplay Programmer | – | The first creature of the Long Meadow, rules only. Then [#70](https://github.com/edisonmalasan/project-lantern/issues/70) Hill Ram, Crowcoat, Chimney Mole and [#71](https://github.com/edisonmalasan/project-lantern/issues/71) flying Mobs with the Dandelion Owlet, both after #68 |
| #63 what is left of it: Old Hush, then weapons between the PCs | Lead Programmer | `feat/hush-messages` | The World, Mobs and the thread are merged. Old Hush: QA passed 1ae9bb8; since then only next-playtest merged in and one swap (d3d017d), `Messages.Version` 5. Wait for the Lead Programmer's word: rules on the merged state and the full list are running |
| #68 attacks that any Mob can use | Extra worker, Mobs | `feat/mob-attacks` | After that; then the ways of moving hop, fly and climb |

### In work, and first in line: variety as Terraria has it

**The user's order of 2026-12-24:** no more one dark theme for everything. Every Biome is a land of its own with its own Mobs, boss and weapons. [The order, and who does what](sandbox/variety.md). The Game Designer leads. **The big table is drafted** ([19 lands, 172 Mobs, 27 bosses, every kind of weapon](sandbox/lands.md)) and was shown to the user on 2026-12-24 at 19:52 as [a page of pictures](concepts/lands/lands.html) (quick sketches by the Producer, not the look). **The user said yes to the lands on 2026-12-25, 00:07, and no to the creatures: too plain.** They also want all of Terraria's lands, and new ones it does not have. [What that means, and the seven questions every creature must pass](sandbox/creatures.md) (decision 69). **The lands are complete on paper: 25 large, 15 small, 9 mixed** ([lands.md](sandbox/lands.md), decision 70); about 240 Mobs and 33 bosses. [The Meadow's creatures are written anew](sandbox/creatures-meadow.md): 11 Mobs, a mini boss, three bosses, with what the painter must change. **All other lands have theirs too:** [Whitewood](sandbox/creatures-whitewood.md), [Dunes](sandbox/creatures-dunes.md), [Caverns](sandbox/creatures-caverns.md) in full, [the rest](sandbox/creatures-other-lands.md) shorter until their turn comes. 238 Mobs, 22 mini bosses, 33 bosses; 28 Mobs are things that come alive, no more ([the rule](sandbox/creatures.md#never-one-theme-again)). **[QA's count](sandbox/count-lands.md): every land, boss job and weapon kind of the user's list is there, but it comes back** for the Hollow Fig without an entry, two echoes of Terraria (Lady Stone-Eye, the Keeper's shape), a few lands with too few kinds, clashing names, and gaps (Event mini bosses, weapons of our own lands, weather, fishing and herbs for each land). The Game Designer mends that, brings the roadmap and step 2 into line and gives the first World's snow and desert creatures their numbers. [Four painted pictures](concepts/creatures/README.md) (meadow, Great-Uncle Gulp, Whitewood, Dunes) were shown to the user on 2026-12-25 from about 00:25 on. [The Art Director's verdict](concepts/creatures/verdict.md): of 14 creatures 2 stay, 8 change, 4 are out as painted. **Running: [one test creature](design-system/test-hill-ram.md),** the Hill Ram, its [master picture](design-system/hill-ram-master.png) has the Art Director's PASS; so have all four sheets of parts ([first fit](design-system/pictures/hill-ram-first-fit.png)). The Artist now puts it together and makes it walk, warn and rush; then the Art Director judges it by 12 points. If it fails, creatures are drawn as code from the paintings ([why, and what it costs](design-system/painted.md)). **Open: do they go far enough, and shall the game itself look painted like that?** The old line of bosses, the roadmap and step 2 change now. Drafts: [how the first five lands look](sandbox/lands-look.md), [the meadow's first Mobs](sandbox/meadow-mobs.md), and [one picture of four lands side by side](sandbox/look/lands/four-lands.png) (Art Director's PASS; shown to the user on 2026-12-24 at about 20:55). The Writer's names are in; most names are not searched yet, one round of that comes with the new creatures. **Nobody draws a creature for the game before the user has seen the proof;** the ways of moving (hop, fly, climb) may be built now. Nobody works from the older lists. Rules that every land needs (digging, saving, messages, falling, light, day and night) go on as planned.

**Two tickets that every land needs, whatever the user answers:** one table with a line for each Block (#65) and which land a place belongs to (#66). Both are merged. Then the Long Meadow alone, all the way, before the snow and the desert.

### In work: the new head and hands

**The user approved them** on 2026-12-24: a dark metal mask with a living flame behind it, and simple glowing hands ([new heads](concepts/heads/README.md), number 1). The Art Director's rules are in ([README](design-system/README.md#the-players-mask-flame-and-hands), [what must be drawn again](design-system/new-heads.md)). [Sheet 1](design-system/pictures/heads-1.png), the four standing, has the Art Director's PASS and was shown to the user on 2026-12-24 at 20:03. **Sheet 2 (moves, Ghosts) waits for their yes.** The three missing built back walls are drawn and in. To pass on after that yes: UI/UX Designer, making a character offers 4 masks and 4 flame shapes, chosen freely, instead of lamps and glasses (`sandbox/screens-two.md`); Game Designer and Writer, a new name for the "lamp cage" in Armour, and a new form for found lamps, glasses and metals (`sandbox/filling-gaps.md`).

### Next, in this order

1. QA's notes on #50 and #55 are merged, and Old Hush's full list ran with nothing missed (51571202224).
2. The Long Meadow: its first Mobs (#69, #70, #71), then its ground, plants and finds.
3. **Step 2, rules only,** when the tickets above are taken: [the draft of its spec and tickets](sandbox/step-2.md). Open: only the Writer's Q17, which stops nothing. The GitHub tickets are opened one by one, when somebody can take them.
4. **As soon as Unity can run:** step 0's full run and zip (#13), then joining step 1 to the game, ticket by ticket, from #38 on. The Art Director then needs pictures lit, in the Dim and with no lamp.

## What only the user can do

Unity needs a place to run. Any one of these:

1. **The Windows memory test** ([#15](https://github.com/edisonmalasan/project-lantern/issues/15)), then 24 hours without a crash. Say so before starting it, so that all work is pushed first.
2. **Unity's free cloud:** cloud.unity.com, Build Automation, switch on the free plan. If it asks for a card: stop. **2026-12-24, 18:47:** the plan is on (200 Windows minutes a month). The user was asked to create the project "Project Lantern" there; the Producer does the rest from the command line. Unity still answered "free limit reached", perhaps only because no project exists.

Until then: **no Unity and no `dotnet` on this PC.** All rule tests run on GitHub.

## Keeping this file true

- The Producer changes it with every merge, and when a ticket starts or a decision moves the order. Only what is so now: the past is in the tickets and in Git.
- A branch is merged when the rules are green, somebody who did not write it has passed it, and its lists of planted mistakes are counted with nothing missed.
- **A job that counts planted mistakes is cut off after 90 minutes,** and GitHub then calls it "cancelled", not "failed": such a list is not counted. A push that merges next-playtest brings many lists at once, so push that merge with [skip ci] and start only the lists you need by hand (`breaks.yml -f list=<name>`).
- **GitHub answers us 5000 times an hour, all of us together.** A command that waits for a run asks every 3 minutes, not faster, and only one waits for each run. A log is read once, into a file. At "API rate limit exceeded", wait for the reset; `git` still works.
- The repository is public: nothing private in here.
