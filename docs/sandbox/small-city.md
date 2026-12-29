# The Sunk City in a Small World: three rows and Peg's cellar

Written 2026-12-29 by the Writer Designer (AI), on paper, for the Producer, the Level Designer and the Lead Programmer. It is for slice 7 of [ticket 3a.2](ticket-small-ground.md), sections 3.3, 8 and 9. Nothing here is built or played.

**The answer: yes, with one change that is needed and two that are small.** The row at 386 is a good first City: near the start, never stuck, quick to meet in. But as the ticket has it, Peg finds no place in about 13 of 100 Worlds.

| | Change | Needed? |
|---|---|---|
| **1** | A chamber of the City's row that is too high for what lies over it is made **lower, down to 8,** instead of skipped | **Yes** |
| **2** | At 304, if the way to the nearest shaft is blocked, try the **shaft on the other side** | Small, one chamber more |
| **3** | Chamber 22 at 386 is at most **24 wide** | Small, keeps the City in the City |

## 1. The drawing

![The City's row at 386, before and after the changes](maker/small-city.svg)

![All rows, from the grass down to road 140](maker/small-city-rows.svg)

Yellow: ordinary chambers with their slot number. Red, broken: skipped. Violet: places of step 3. Green: kept for later halls. Both show seed 7. In a World turned round everything is mirrored.

| Row (floor) | Ordinary chambers in slots 14 to 22 | What is there besides |
|---|---|---|
| **386** | All nine, after change 1 | Flame 1 over it, Peg under it |
| **350, the street** | None: it is a road | Dark Square, Wheelhouse, Sunk Ballroom |
| **304** | 21 and 22, with change 2 also 20 | Pin organ, Stitch Hall. Tower Room below |
| 190 | Not the City: that is the Caverns, which begin under 270 | Old Mine, Great Pipe |

So the City has 11 or 12 ordinary chambers and three great rooms. Today's has 24 chambers. That is fewer to search, but the great rooms are new. Three real rows it is not: the row at 304 is only its eastern corner.

## 2. How it was counted

A script outside the repository draws the Plans of seeds 1 to 1000 (not turned round) with the maker's own random numbers and rules. It gives the same 32 refused attempts for seeds 1 to 100 as the real maker printed on GitHub, and the same 35 sharings and 148 layouts of the Meadow as its tests ask for.

**What is not certain:** the chambers' sizes. Step 57 is not built, so I took its order from the ticket (190, 304, 386; width, then height). Another order changes single Worlds, not the shares.

## 3. Change 1: lower, not skipped

**What happens now.** Flame 1 stands at column 700 in every World, its floor at 398 or 399, and its drift goes to the nearest shaft. That is over slots 14 and 15, the only two for Peg. A chamber there of 11 to 14 high is skipped. And under slot 15 the first way down of the Meadow (columns 771 to 805) can meet the cellar.

| Of 1000 Worlds | By the ticket | With change 1 |
|---|---:|---:|
| All nine chambers | 500 | **1000** |
| Eight | 432 | 0 |
| Seven | 68 | 0 |
| **No place for Peg:** the attempt is thrown away | **129** | **0** |
| Peg can be under 14 only | 131 | 178 |
| under 15 only | 312 | 0 |
| under either | 428 | 822 |

The job `small` asks that 95 of 100 attempts with a Plan pass. By the ticket about 87 would.

**The rule.** Draw width and height as before. While the chamber with one clear row round it touches something reserved, take one row off the top. Still in the way at 8: skip it, as now.

- Under a floor at 399 at most 11 high, under one at 398 at most 10. At least two Blocks of stone stay between.
- No random number moves.
- "Fewer than 6 is `NoRoom`" and "no place for Peg is `NoRoom`" stay, as a guard.

**For slice 7, test 2 becomes:** *given* a drift with its floor at 399 over a chamber drawn 14 high, *then* it is built 11 high; at 398, 10 high; at 395, where 8 does not fit, it is skipped. *Planted mistakes:* it is lowered to 7; it is skipped at once; it is lowered where nothing is in the way.

**Peg's cellar must also be asked about the seed's ways down,** not only about the reserved places: a way down is a `Road` in the Plan, and a check that lets roads pass would cut through the cellar.

## 4. Changes 2 and 3

**2. The other shaft.** Slot 20 at 304 fits, but its way to shaft 900 would cut Stitch Hall. To the east it reaches chamber 21 and through it shaft 1100, with nothing in between. In 300 of 300 Worlds counted this gives 20, 21 and 22 instead of 21 and 22.

**3. Chamber 22.** Its middle is at 1096 and the Dunes begin at 1108. From 25 wide on it reaches into them: a City room with an end of sandstone, where picture and music change inside. At 24 wide it ends at 1107.

## 5. Can one walk it?

I walked 240 of these Worlds on a grid, with change 1 and with Peg under each slot that allows it: jumps of 3 up, **no dash, no thread, no digging.** From the start to the middle of each chamber at 386 and to the foot of Peg's shaft, and back. 4,440 round trips, none failed.

- **With a first weapon:** the rooms are as large as today's, 20 to 40 by 8 to 14. Nothing asks for a later tool. The first pick opens Peg's door of timber.
- **Not in this count:** the ledges, the dips of the chamber kinds, Mobs and the dark. S2 and the check of the kinds ask for the first two in the maker. The rest only play can tell.

Measured in 40 of them:

| From the start | On average | At most |
|---|---:|---:|
| to the farthest chamber of the row | 274 Blocks | 303 |
| to Peg's door | 216 | 242 |

At a run of 9 Blocks a second that is about half a minute. Climbing is slower.

**Peg** is 117 columns or more from the start, three rows of stone above the Dark Square, and behind a shaft that one sees in the chamber's floor.

## 6. Lost a little, but not stuck?

**Not stuck:** three ways down of the Meadow cross the row, at 771 to 805, 845 to 881 and 1012 to 1032. Each goes up to the grass and down to the street. Both ends go on into the Whitewood's and the Dunes' way.

**Lost a little: hardly.** The row is level and has one way through. The only questions are up, down, left or right at three shafts. I would keep that for the first City rooms under the start; the great rooms, the pin organ and the Caverns are for getting lost.

**If play shows that it is dull,** the cheapest cure is to put chambers 16, 18 and 20 three rows lower (feet at 384). The Platforms of all three ways down already lie at 383 and 386, so both levels meet them. Not now.

**Three Lampcap Cellars fit.** In a slot with a way down the shaft would run through the Cellar, so leave those slots out, as in today's World, and Peg's too. With change 1 at least 5 slots are left for the 3.

## 7. Do two friends find each other?

**Yes.** One stands in the row, the other on the street straight below, the worst case with rock between them. Measured every 40 columns in 40 Worlds:

| The way round | Blocks | One runs, at 9 a second |
|---|---:|---:|
| On average | 106 | about 12 s |
| The worst spot of the worst World | 198 | about 22 s |

Both running, half of that. In the row itself they only walk towards each other. The arrows at the edge of the screen say left, right, up or down, and that is enough with one level and three shafts.

I also tried one more shaft down, at 684 or at 903. It saves about 10 Blocks on average. Not worth cutting.

## 8. For the Level Designer, later

- Whether 11 or 12 chambers are enough City, once it is played.
- Whether Peg should also be found on the Belfry's side. Today's World has two slots on each side. Here slot 20 is the only one that could: its cellar must stay clear of the third way down and 100 columns from the start. I left it out, for change 1 already gives Peg a place in every World counted.
