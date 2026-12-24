# Balance: how hard you hit, and how long a boss takes

Written 2026-12-24 by the Game Designer (AI), as asked by the Producer. **Everything here is calculated, nothing is played.** The numbers fit together; whether they feel right, only a player can say.

The tables are made by a script. Change a number in [balance.json](../../tools/balance.json), then:

```powershell
python tools/balance.py --write   # calculates the tables below again
python tools/balance.py           # says what is wrong: a fight too short or too long, or a sheet with another number
```

**The short version**

- **Alone, with the usual gear, a boss takes 2 to 4 minutes.** Somebody still learning it needs 3½ to 7.
- **With the strongest gear there is, no boss ends in under a minute,** with one to four players. None takes over eight, not even in Hardest with the usual gear.
- For that, 23 bosses and 11 mini bosses got other numbers, Flock and Spark were held back, and Shot got a little more.

## 1. What the calculation believes

These are guesses, and the first four carry everything else.

| Guess | Number |
|---|---|
| Blows that you could make in a minute | 180 (3 a second). A slow weapon makes fewer and hits 2.5 times as hard |
| Part of them that hits a boss | Steel 16%, Shot 27%, Spark 21%, a Flock baton 12%, helpers 27%. The 16% come from our Bell estimate, the others were chosen so that the Classes are equal |
| Somebody still learning | 60% of that |
| Clean Hits in a minute | 4 in the normal build, 7.5 in the best. A slow weapon lands 60% as many |
| Quiet moments of 2 s in a minute, for the Waiting Tuning | 7.5 |
| Heals in a minute, which cost Spark its Light | 3 |
| Part of the time a boss is Open | 30%, when somebody in the group sees to it |
| Weapon | Always the one of the boss's stage. Once Around comes early in stage 6, so there it is a weapon of stage 5 |

**Normal build:** Biting on the weapon and a Strong Hand potion from stage 3, a Class Pin from stage 6, and for Flock the two helper keys you find.

**Best build:** the strongest choice the places allow, found by trying all: one Tuning, two Fight potions, one set, one flask, two Lines, all Accessories and placed helpers.

**Luck adds nothing.** It never changes damage, a Clean Hit or anything else in a fight.

**Not counted:** Chime shots, traps, sets that only push or protect, and most weapons' own tricks. With them a very good group is faster than shown.

## 2. Damage a second against a boss

In each cell: no bonus · normal build · **best build**.

<!-- damage -->
| Stage | Weapon | Steel | Shot | Spark | Flock |
|---|---|---|---|---|---|
| 1 | 10 | 5.1 · 5.1 · **5.4** | 5.1 · 5.1 · **5.2** | 6.6 · 6.6 · **6.8** | 5.2 · 5.2 · **5.4** |
| 2 | 14 | 7.2 · 7.2 · **8.6** | 7.1 · 7.1 · **7.9** | 9.3 · 9.3 · **10.7** | 7.3 · 7.3 · **9.1** |
| 3 | 20 | 10.3 · 11.9 · **17.5** | 10.1 · 11.7 · **14.6** | 13.2 · 15.3 · **18** | 10.4 · 12.6 · **20.3** |
| 4 | 28 | 14.4 · 16.7 · **24.4** | 14.2 · 16.4 · **20.5** | 18.5 · 21.5 · **25.6** | 14.5 · 17.6 · **28.4** |
| 5 | 40 | 20.5 · 23.8 · **34.9** | 20.2 · 23.5 · **29.2** | 26.4 · 30.7 · **36.8** | 20.7 · 26.3 · **42.4** |
| 6 | 56 | 28.7 · 35.6 · **55.4** | 28.3 · 35.1 · **49.4** | 37 · 45.9 · **58.8** | 29 · 39.4 · **66.3** |
| 7 | 78 | 40 · 49.6 · **83.7** | 39.5 · 48.9 · **68.9** | 51.6 · 63.9 · **81.8** | 40.4 · 54.8 · **97.1** |
| 8 | 110 | 56 · 70 · **118** | 56 · 69 · **99** | 73 · 90 · **117** | 57 · 77 · **137** |
<!-- /damage -->

**What makes the best build.** How much weaker you are without that one thing:

<!-- parts -->
| Class, stage 8 | Best against no bonus | What you lose without it, in % |
|---|---|---|
| Steel | 2.09 times | Two Halves 11, Good Ear 9, Lamp Fire 9, Quick Feet 7, Class Pin 6, Soot Feather 6, Biting 6, Sharp Wheel 5, Biting on two Accessories 5 |
| Shot | 1.77 times | Quick Feet 8, The Quarters 7, Snappy 6, Class Pin 6, Soot Feather 6, Strong Hand 6, Button Tin 4, Biting on two Accessories 4 |
| Spark | 1.61 times | Snappy 7, Class Pin 6, Soot Feather 6, Strong Hand 6, Biting on two Accessories 5, Long Light 4, Lamplighter 3, Long Wick 1 |
| Flock | 2.40 times | Two Halves 10, Skipping Rope 9, Rust 7, Washing Cord 6, Class Pin 5, Soot Feather 5, Biting 5, Strong Hand 5, Roll Call 5, Helper key you find 5, Second helper key you find 5, Company 5, Biting on two Accessories 4, Sharp Wheel 2 |
<!-- /parts -->

**A slow Steel weapon** against a quick one of the same stage. Its Clean Hits are larger:

<!-- slow -->
| Stage | Normal build | Best build |
|---|---|---|
| 2 | 3% | 8% |
| 5 | 3% | 6% |
| 8 | 3% | 11% |
<!-- /slow -->

## 3. The 25 bosses

Minutes. Main bosses in bold. "Health now" is for one player in Normal.

<!-- bosses -->
| Boss | Stage | Health before | Health now | Normal build, 1 · 2 · 3 · 4 players | Best build, 1 · 2 · 3 · 4 players | Still learning, alone | Normal build alone, Hardest |
|---|---|---|---|---|---|---|---|
| Nobody Home | 1 | 450 | 700 | 2.1 · 1.4 · 1.4 · 1.4 | 1.7 · 1.1 · 1.1 · 1.1 | 3.5 | 3.2 |
| **Old Hush** | 2 | – | 1,050 | 2.3 · 1.5 · 1.5 · 1.5 | 1.6 · 1.0 · 1.0 · 1.0 | 3.8 | 3.4 |
| Great-Uncle Gulp | 2 | 900 | 1,050 | 2.3 · 1.5 · 1.5 · 1.5 | 1.6 · 1.0 · 1.0 · 1.0 | 3.8 | 3.4 |
| Lost Property | 3 | 1,600 | 2,100 | 2.7 · 1.8 · 1.8 · 1.8 | 1.7 · 1.1 · 1.1 · 1.1 | 4.5 | 4.1 |
| **Neverback** | 3 | 1,600 | 2,100 | 2.7 · 1.8 · 1.8 · 1.8 | 1.7 · 1.1 · 1.1 · 1.1 | 4.5 | 4.1 |
| Hold Still | 3 | 1,600 | 2,100 | 2.7 · 1.8 · 1.8 · 1.8 | 1.7 · 1.1 · 1.1 · 1.1 | 4.5 | 4.1 |
| Going Down | 3 | 1,600 | 2,100 | 2.7 · 1.8 · 1.8 · 1.8 | 1.7 · 1.1 · 1.1 · 1.1 | 4.5 | 4.1 |
| Tall Goodnight | 3 | 5,900 | 2,100 | 2.7 · 1.8 · 1.8 · 1.8 | 1.7 · 1.1 · 1.1 · 1.1 | 4.5 | 4.1 |
| **The Little Minute** | 4 | 2,500 | 3,200 | 3.0 · 2.0 · 2.0 · 2.0 | 1.9 · 1.2 · 1.2 · 1.2 | 4.9 | 4.4 |
| Special Delivery | 4 | 3,500 | 4,000 | 3.7 · 2.5 · 2.5 · 2.5 | 2.3 · 1.5 · 1.5 · 1.5 | 6.2 | 5.5 |
| Overdue | 5 | 3,800 | 4,900 | 3.1 · 2.1 · 2.1 · 2.1 | 1.9 · 1.2 · 1.2 · 1.2 | 5.2 | 4.7 |
| **Long Patience** | 5 | 3,800 | 4,900 | 3.1 · 2.1 · 2.1 · 2.1 | 1.9 · 1.2 · 1.2 · 1.2 | 5.2 | 4.7 |
| Once Around | 6 | – | 5,000 | 3.2 · 2.1 · 2.1 · 2.1 | 2.0 · 1.3 · 1.3 · 1.3 | 5.3 | 4.8 |
| **Brass Contrary** | 6 | 5,900 | 7,600 | 3.2 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.4 | 4.9 |
| **Follow the Pattern** | 6 | 5,900 | 7,600 | 3.2 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.4 | 4.9 |
| **Stop Press** | 6 | 5,900 | 7,600 | 3.2 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.4 | 4.9 |
| **Wrong Number** | 6 | 5,900 | 7,600 | 3.2 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.4 | 4.9 |
| **Late Bloomer** | 7 | 8,600 | 11,000 | 3.4 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.6 | 5.1 |
| **The Two Who Went Up** | 7 | 8,600 | 11,000 | 3.4 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.6 | 5.1 |
| The One That Got Away | 8 | 12,500 | 22,000 | 3.2 · 2.1 · 2.1 · 2.1 | 1.8 · 1.1 · 1.1 · 1.1 | 5.3 | 4.8 |
| Shall We? | 8 | 11,000 | 15,000 | 3.3 · 2.2 · 2.2 · 2.2 | 1.8 · 1.2 · 1.2 · 1.2 | 5.4 | 4.9 |
| **All About Me** | 8 | 13,000 | 15,500 | 3.4 · 2.2 · 2.2 · 2.2 | 1.9 · 1.2 · 1.2 · 1.2 | 5.6 | 5.1 |
| **House Rules** | 8 | 14,000 | 16,500 | 3.6 · 2.4 · 2.4 · 2.4 | 2.0 · 1.3 · 1.3 · 1.3 | 6.0 | 5.4 |
| **The Keeper** | 8 | 15,400 | 18,500 | 4.0 · 2.7 · 2.7 · 2.7 | 2.3 · 1.4 · 1.4 · 1.4 | 6.7 | 6.0 |
| All Hands | 8 | 24,000 | 19,500 | 4.2 · 2.8 · 2.8 · 2.8 | 2.4 · 1.5 · 1.5 · 1.5 | 7.1 | 6.4 |
<!-- /bosses -->

- **Two, three and four players take the same time** as each other: a boss has 1⅓, 2 and 2⅔ times the health.
- **Other modes:** Gentle three quarters of these times, Hard the same, Very Hard a quarter more, Hardest half as much again.
- **The One That Got Away** can be hooked from stage 6 on. Then it takes about twice as long as here: six minutes, and ten for somebody still learning. That is the price of having its things early. The table counts the line as taut for half of the fight.
- **Old Hush:** without the Clapper, which has health of its own.

## 4. Mini bosses and Mobs

Mini bosses do not grow with friends. The Shrine Guard always has a third of its stage's boss.

<!-- mini -->
| Mini boss | Stage | Health before | Health now | Normal build, alone |
|---|---|---|---|---|
| The Hedgehog | 1 | – | 230 | 42 s |
| The Ringing Wood | 2 | – | 350 | 45 s |
| Old Sandglass | 2 | – | 350 | 45 s |
| The Mother Lode | 3 | – | 700 | 54 s |
| Night Cart | 3 | 530 | 670 | 52 s |
| Quick Study | 2 | – | 350 | 45 s |
| The Heavy | 6 | 1,700 | 2,200 | 56 s |
| The Broadside | 6 | 2,000 | 2,500 | 64 s |
| Green Mother | 6 | 1,970 | 2,530 | 65 s |
| Give and Take | 7 | 2,900 | 3,650 | 67 s |
| Cartwheel | 7 | 2,900 | 3,650 | 67 s |
| Between the Wings | 7 | 2,900 | 3,650 | 67 s |
| One Note Less | 7 | 2,900 | 3,650 | 67 s |
| The Diva | 8 | 5,000 | 6,100 | 80 s |
| What's Yours | 8 | 5,100 | 6,200 | 81 s |
| Long Division | 8 | 5,000 | 6,100 | 80 s |
<!-- /mini -->

**Hits until an ordinary Mob is beaten:**

<!-- mobs -->
| Stage | Health | Steel | Shot | Spark | Flock's baton | Steel, best build |
|---|---|---|---|---|---|---|
| 1 | 30 | 3 | 5 | 4 | 5 | 3 |
| 2 | 40 | 3 | 5 | 4 | 5 | 3 |
| 3 | 70 | 4 | 6 | 5 | 5 | 3 |
| 4 | 110 | 4 | 7 | 6 | 6 | 4 |
| 5 | 160 | 4 | 7 | 6 | 6 | 4 |
| 6 | 250 | 5 | 8 | 6 | 7 | 4 |
| 7 | 390 | 5 | 9 | 7 | 8 | 4 |
| 8 | 550 | 5 | 9 | 7 | 8 | 4 |
<!-- /mobs -->

So bonuses save one hit at most. That is right: gear should shorten a boss, not make Mobs disappear.

## 5. What I changed, and why

| Changed | Before | Now | Why |
|---|---|---|---|
| **Health for a group** | A third more for each friend: 1, 1⅓, 1⅔, 2 | 1, 1⅓, 2, 2⅔ | Four players needed only half the time of one. Two players stay as in today's Bell |
| **Bosses from stage 3 on** | 1,600 to 15,400 | 2,100 to 18,500 for the main ones | The old times were calculated without any bonus |
| **Nobody Home, Great-Uncle Gulp** | 450, 900 | 700, 1,050 | Over in under a minute for a group |
| **The One That Got Away** | 12,500 | 22,000 | Its taut line counts double, and that had not been counted |
| **All Hands** | 24,000 | 19,500 | Somebody still learning needed over eight minutes |
| **11 mini bosses** | A third of the old numbers | About a third of the new ones | Same rule as before |
| **Helper keys** | Each adds a whole helper | Each adds a tenth of one, shared by all | Six keys made Flock four times as strong as Steel |
| **Marks of two Lines** | Up to 65% together | At most 25% together. Tape Measure up to 25%, Fuse 20% | The same |
| **Helpers that strike faster** | Lamplighter a fifth, Two Halves a third, Skipping Rope 8% each | A tenth, a fifth, 4% each | The same |
| **Big Spark** | As long as 1.7 free casts, its hit gives 1 Light | As long as 2.5, gives none. Never costs less than 2 | Spark was 60% stronger than the others from the first evening. Now it is about 30%, and pays with the Light that would heal it |
| **Quick Feet, Button Tin** | Nothing for a shooter's damage | Shoot a tenth faster; every tenth hit is a Clean Hit | Shot had the weakest best build |
| **Open** | Only the Doorknocker had to wait 5 s | Whatever gives *Open*, 5 s. A boss's own weak point is not meant | The Rust flask could have held a boss Open for ever |
| **Bonuses** | Not said | Added, never multiplied | Everybody can work it out |

**My doubt about four bonuses of 8%:** they stay. With the small ones they make 38%, and that is counted in all times above. A limit is not needed.

## 6. What the script watches

1. No boss under one minute in the best build, with 1 to 4 players.
2. No boss over eight minutes: normal build in Very Hard with each Class, and somebody still learning in Normal.
3. In both builds the strongest Class has at most one and a half times the damage of the weakest.
4. A main boss never has less health than the one before it.
5. A mini boss has about a third of the health of its stage's boss.
6. Every sheet says the same health, weapon damage and time as the table.

[balance_test.py](../../tools/balance_test.py) breaks each of them once and looks whether it is noticed. GitHub runs both on every push.

## 7. What I doubt

1. **Flock is still the strongest with everything on,** about 40% above Shot, and it is the safest Class as well. If that shows in play, helpers go from 30% to 25%.
2. **The 16% come from one boss, the Bell, and from a calculation.** If players really land 25%, every boss is a third shorter. Measure it as soon as somebody can play, and change that one number first.
3. **Many bosses of one stage have the same health.** Their ideas make them feel longer or shorter, for example when nobody can reach the boss for a while. That is not in here.
4. **Just over a minute for the best group** is short for The Keeper, the last boss. Such a group has done everything there is, so I let it be.
5. **Boss health in today's game** (60 and 80 in Build 2) is on the old scale and does not change.
