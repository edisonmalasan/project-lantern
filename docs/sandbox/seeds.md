# Seeds: the open lines

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the Level Designer for [QA's fourth check](coverage-user-list.md). It adds numbers to [the seeds](living-world.md#7-seeds-step-8); where the two differ, this one wins. **Nothing is built or played, and every number is a guess,** except that the rectangles pass `tools/places_check.py`. All of it is step 8b, on a Small World.

## 1. The special seeds

Harmless Walk and Midnight Sharp were finished already.

### Both Troubles

| What | Number |
|---|---|
| Starting patches | two, each 40 × 30 Spots: the Hush in the cold half, the Crumble in the green half, 150 to 400 columns from the start. (An ordinary World's one patch is also 40 × 30) |
| Waking things | three or more Stopped Hours **and** three or more Tired Chains, each in its own half |
| Turning Point | the evil stripe in each half is that half's own evil; the Hurry's stripe is then a third, 100 columns or more from both |
| Bosses | Hold Still and Going Down are both there. The first win of either counts for the line; the other is optional |
| Check C45 | a patch in its own half each, and three of each waking thing within reach |

### Wax Works

| Turns to wax | Stays as it is |
|---|---|
| Every water pool that the maker fills | the sea, the Cisterns, water in boss places (their fish and fights need it) |
| Spray: it looks like falling wax and leaves no Block. Open ground outdoors is tacky while it lasts: run 20% slower, long falls are soft. **Not in a boss's place, and not within 40 Blocks of a boss that is awake:** the answers to its attacks are measured with a full run | lampcaps and fishing still gain as in Spray |
| Traps look like wax, also those you build. Those that harm do three quarters of their number, to you and to Mobs, and leave whoever they hit **Stuck** for 2 s ([in numbers](#wax-traps-in-numbers)) | warnings, sounds and the danger-colour glint |
| Furniture the maker sets is the Candle Works' kind (looks only) | Mobs, bosses, brass pools |

**Check C46:** no water outside the three exceptions; no wax pool touches molten brass, which would flare it away.

#### Wax traps in numbers

Checked by the Game Designer on 2026-12-24 against [the traps](living-world.md#the-traps-in-numbers). Calculated, not played. **It fits, with three rules more.**

| | As usual | Wax Works |
|---|---|---|
| Small, normal, heavy hit in stage 3 | 17, 34, 68 | 13, 26, 51 |
| A heavy one, of your full health | 49% | 36% |
| Worst case: Oil barrel and Burning, which burns twice as well on wax | 49% + 10% | 36% + 20%, still under the cap of 60% |

- **Stuck comes once for each setting-off,** from its first touch. A cloud, a jet or a puddle does not renew it. A Steam valve pushes you first, and you stick where you land.
- **You always get out:** two presses of jump, or a pull on the thread. The second after a hit in which nothing hurts you covers half of it.
- **The Glue pot** is Stuck already: it keeps its 3 s and takes three quarters like the rest. A trap that harms nobody (Trip thread, Spring plate, Cracked shelf) leaves nobody Stuck.
- **For Mobs** Stuck counts as being stopped, so [decision 51](../decisions.md) holds: not again for 3 s. A boss is not Stuck.

### Iron Hour

| What | Times |
|---|---|
| Harm from Mobs, mini bosses and bosses | **× 1.25**, but a normal hit never more than **45%** of full health (the cap of 90% for any hit stays) |
| Traps | × 1 (their cap of 60% stays) |
| Health of Mobs and bosses | **× 1**, so every time in [balance](balance.md) stays true |
| Luck | **+10** for everybody in the World |
| One move from Very Hard | in the last third, each boss uses its [Very Hard pair](filling-gaps.md#8-harder-bosses-all-25). In a Very Hard or Hardest World it has it already: nothing extra |

| Mode | Normal hit | Heavy hit |
|---|---|---|
| Gentle | 12.5% | 25% |
| Normal, Hard | 25% (four mistakes) | 50% (two) |
| Very Hard | 37.5% (three) | 75% |
| Hardest | 45% (three; without the cap 50%, two) | 75% |

**Checked by the Game Designer on 2026-12-24.** × 1.25 fits: it takes one mistake away in Normal, Hard and Very Hard (five become four, four become three) and two in Gentle (ten become eight), and no boss lasts longer. **Two corrections:**

- **The cap of 45%** is new. It changes only Hardest, where two normal hits would have been the end, one of them often from a Mob you did not see.
- **In Gentle, warnings last a third longer, so the pair needs that too:** both warnings and the time between them × 4/3. Otherwise [the 24 pairs](filling-gaps.md#the-24-pairs-with-their-times) do not fit.

The percentages are for gear of the same stage. What costs a part of your health (Burning) stays as it is; what costs a number (a Mob's hit, the light of All About Me) goes × 1.25.

### Birthday City

| What | Number |
|---|---|
| Paper lanterns | one on the street every 8 columns (about 230), two in each party room. They give light and **do not** keep Mobs away |
| Cake hats | one on every player and Resident; a look, taken off in the mirror |
| Residents on the first day | **six**: Crumb, Peg, Dot, Hem, Pling, Bob, each in a room of **Party Street**, 80 × 8, west of the start. Dab stays in the ice |
| Parade | the great key lies in the start box. You still build the road |
| Effect to know | with five or more Residents near, no ordinary Mob appears, so the start is calm. Hunting begins a screen further out |
| Check C47 | six rooms that count, six Residents |

### Hungry Dark

| What | Number |
|---|---|
| Where Light drains | where no lit lamp is within 12 Blocks, except outdoors in the Bright |
| How fast | **1 Light every 20 s**: a full 9 lasts 3 minutes, a full 15 lasts 5 |
| At 0 | 1% of full health each second, never the last of it |
| A dish | **5 Light at once**, and for its 10 minutes the drain is 1 every **40 s** |
| Under a lamp | 1 Light back every 4 s |
| Paused | in a fight with an awake boss, and as a Ghost. So no boss time changes |
| Start box | 5 lamps, 3 Street toast |

### Upside Clock

Only the start moves. The World is not turned over: layers, places, ores and bosses stay where they are.

| What | Number |
|---|---|
| You start | in the **Start Cellar**, 120 × 30, in the Low Fires, under column 1000 |
| In the cellar | a lit lamp, 24 tree Spots, 6 Scrap heaps, 4 glowbuds, 24 brass, and Crumb knocking below |
| Mobs | within 80 of the start lamp only those of the Long Meadow |
| The way up | the **Long Stair**, 4 wide, a platform every third row, from the cellar to the street. No pick needed |
| Why | a Scrap pick opens nothing hard, so the way cannot be left to digging |
| Order of the game | unchanged. The sky is last because it was always last, and now also furthest |
| Check C48 | from the start to the Belfry and back without digging |

### One Roof

| What | Number |
|---|---|
| The roof | 16 wide, 3 thick, in the High Islands sky layer west of the Great Clock, in 40 × 20 of free air |
| On it | a lit lamp, 8 Spots of soil with one grown tree, a rain tank of 40 water (30 are enough to fish), the box |
| In the box | 5 tree seeds, 20 platforms, 3 lamps, 10 bait |
| Never run out | a felled tree gives 1 or 2 seeds |
| **The way to every ore** | a ladder of platforms, every third row, from the roof down to 6 above the street. Below it the World is an ordinary one |
| Crumb | knocks at the foot of the ladder |
| Check C49 | tree, soil, tank and box are there; the round trip to the street works without digging |

In **Midnight Sharp** the roof stands in the Start Cellar instead, with nothing else in it, and the Long Stair leads up.

### The rectangles of the seeds

A *place* keeps 8 from every boss place; a *way* only must not cut into one.

| Seed | Place | x | y | Wide | High | Kind | Inside |
|---|---|---|---|---|---|---|---|
| Birthday City | Party Street | 900 | 450 | 80 | 8 | place | – |
| Upside Clock | Start Cellar | 950 | 40 | 120 | 30 | place | – |
| Upside Clock | Long Stair | 1064 | 70 | 4 | 378 | way | – |
| One Roof | Sky roof | 860 | 530 | 40 | 20 | place | – |
| One Roof | Roof ladder | 878 | 456 | 4 | 74 | way | – |
| Midnight Sharp | Low roof | 960 | 45 | 40 | 20 | place | Start Cellar |

### One correction

**Dry City** empties pools, but keeps water in the Cisterns and in boss places, or The Little Minute could not be fought.

## 2. Seeds that change the World's shape

The maker's steps and checks are numbered in [places, part two](places-two.md#3-what-the-world-maker-must-do-more). New ones here: steps 28 to 30, checks C45 on.

| Step | Does | After |
|---|---|---|
| 28 | Reserve the rectangles of the chosen seeds (section 1 above) | 16 |
| 29 | **Reshape:** Only Roofs takes rock away; No Sky puts rock in | 6 |
| 30 | **Turn:** Already Turned | 19 |

Whatever the seed, **C28 stays: from the start to every main boss's door and back, alone.**

### Already Turned

| What | Number |
|---|---|
| Step 30 | lay the [great stripe](living-world.md#3-spreading-and-cleaning) (40 wide, 250 to 450 from the start) and the Hurry's patches; take away the sea water that carries its mark; open what the Turning Point opens in the ground |
| Stronger Mobs | **only inside the two stripes,** until Long Patience is beaten. Elsewhere Mobs are as in any new World. A new player is not met by stage 6 at the door |
| Locks | stay. Forge 6, the fifth slot and the rest still come from Long Patience; new ores lie there, but the pick for them does not exist yet |
| Long Patience | still there and still to be beaten; winning it does not turn the World a second time |
| Boss places | get no sick Spot and keep their water (their water carries no sea mark) |
| Checks | **C30** changes: the stripes are allowed, 250 or more from the start. **C50** new: stripes there, sea gone, boss places untouched |

### No Sky

The old sheet said "ground line at y = top − 8". **The street stays where it is,** so that no place has to move.

| What | Number |
|---|---|
| The street | becomes a gallery 24 high, y 450 to 473, with everything on it |
| Above it | step 29 fills stone from y 474 to 591. The new ground is at y 592, with 8 rows of sky |
| High places | Brass Contrary's roofs, the Great Clock, the towers, High Islands: hollows in the rock, at their own places |
| Shafts | 5 wide, a platform every third row: one under each tower, one to Brass Contrary (the High Islands' slate lines its hollow), the lift's to the Great Clock, one to the new ground 100 columns from the start |
| Weather | the gallery is indoors. Rain, wind and falling lights happen on the new ground only |
| Spare flame 13 | in the High Islands' hollow |
| Checks | C10, C11 stay (the street is the same). **C39** stays, through the shaft. **C51** new: between y 474 and 591 there is no air outside places and shafts |

**This replaces** what [places, part two](places-two.md#5-the-five-seed-pairs) said about hollows with their tops at the ground.

### Only Roofs

| What | Number |
|---|---|
| Kept | each chamber with a ceiling 3 thick and a floor 2 thick; each way with a floor 2 thick; each reserved place with 3 of stone round it; pools with walls 3 thick; the street, 6 thick |
| Gone | all other rock between y 100 and 449, and its back walls |
| The net | the Low Fires, y 0 to 99, stay whole |
| Back up | from the Low Fires, a ladder of platforms to the street every 100 columns. And holding Heal takes you to your lamp, as always |
| Ways to places | every door gets a bridge, 2 thick, to the nearest way |
| Ores | the same amounts, put into what is kept |
| Spare flames 3 to 12 | each keeps its nook: a floor 2 thick and a way to it, like a chamber |
| Checks | C08 and C14 stay. **C52** new: every door and chamber floor a round trip without digging, and a way back up from every 100 columns of the Low Fires |

### Springy

| What | Number |
|---|---|
| A landing after **6 Blocks** or more of fall | you bounce to half the height fallen, at most 12 |
| Again | each bounce half of the last; under 3 you stand |
| Stop it | hold down as you land |
| Not | in a fight with an awake boss, and never for Mobs or things |
| World maker | **nothing differs,** and no check changes. The test walker does not use bounces, so it asks less than you can do |

### Far Homes

See section 3. **C02** changes (one start and four home lamps); **C53** is new.

### Two Libraries

Secret seed 12. The second tower stands as far from the east edge as the first from the west.

| Seed | Place | x | y | Wide | High | Kind | Inside |
|---|---|---|---|---|---|---|---|
| Two Libraries | Second Library | 1740 | 250 | 80 | 230 | place | – |

| What | Number |
|---|---|
| Surface | columns 1720 to 1859 are Locked Library; the Big Green keeps 1600 to 1719 |
| Inside | the same as the first, **without** the Reading room and the front steps: Overdue and House Rules are met once, at the first |
| Front door | street level, on its west side, towards the start |
| Before Overdue | its own return slot with four ordinary chests behind it, as in the first (C42 for both) |
| Mirrored World | it mirrors with everything else |
| Checks | **C58** new: from the start to the second Library's front door and back, alone |

## 3. Teams with Far Homes

**The World is made before the Teams are chosen.** So step 28 always makes **four homes,** and Teams take them.

### The four homes

| Seed | Place | x | y | Wide | High | Kind | Inside |
|---|---|---|---|---|---|---|---|
| Far Homes | Home 1 | 370 | 450 | 21 | 13 | place | – |
| Far Homes | Home 2 | 770 | 450 | 21 | 13 | place | – |
| Far Homes | Home 3 | 1170 | 450 | 21 | 13 | place | – |
| Far Homes | Home 4 | 1570 | 450 | 21 | 13 | place | – |

- **Smallest distance between two homes: 360 columns,** middle to middle. The table has 400. The maker may move a home by up to 20 to find flat ground.
- The ordinary start at 1000 stays. Everybody wakes there until a second Team exists.

| Teams | Homes taken (Key, Hat, Boot, Teacup in this order) | Nearest two |
|---|---|---|
| 2 | 1 and 4 | 1,200 |
| 3 | 1, 3 and 4 | 400 |
| 4 | 1, 2, 3, 4 | 400 |

### What a home must have near it

| Thing | Number |
|---|---|
| The spot | 21 × 13, flat at the street, a lit lamp, a box |
| Its land | the 81 columns round it are laid as **Long Meadow**, also in the Whitewood or the Singing Dunes |
| Within 40 columns, without digging | 24 tree Spots, 6 Scrap heaps, 4 glowbuds |
| Within 60 | 24 brass |
| Entrance to below | 15 to 40 columns away |
| Kept away | no trap within 40, no sick Spot within 60 |
| Knock | the Residents who knock stay at the ordinary start |

**Shared:** Residents, bosses and their places, what has been beaten. **Each Team's own:** its lamp, its arrows and pins.

### When it does not fit

The maker tries 20 attempts. Then it says:

> *"These do not make a World together: there is no room for the **Hat's** home. Try another number, or leave out Far Homes."*

- **On the first World (400 wide)** Far Homes is greyed out: *"Needs a Small World or larger."*
- **Far Homes clashes** with One Roof, Upside Clock and Midnight Sharp (*"They begin in different places"*). With No Sky and Only Roofs it joins: the homes are on the street.
- **Check C53:** four homes 360 or more apart, each passes C07, C18, C19 and C30 measured from itself, and from each the round trip to the Belfry works.

**For the Lead Programmer:** which lamp is whose changes when somebody changes Team: you wake at your Team's home, or at a lit lamp or bed that you touched later, as always.

## 4. Statues (step 7a)

The maker sets **44 in a Small World**, in its **step 27** (after the small lands and traps). What each gives: [machines](machines-and-building.md#statues-step-7). They do nothing until wired, so they are safe to find.

| Statue | How many | Where | Which |
|---|---|---|---|
| **Nest** | 12 | houses, cellars, small lands, near where that animal lives | 12 different animals, chosen by the seed |
| **Mob** | 16 | chambers of the Mob's own land and depth | 16 different ordinary Mobs, at least one of each land that has one |
| **Heart** | 8 | 4 in the Sunk City and upper caves, 4 in the Caverns | – |
| **Light** | 8 | the same | – |

- Its [whole size](filling-gaps.md#how-large-everything-is) free (Heart and Light 1 × 2, Mob statues 2 × 2), on solid floor, **30 or more apart,** none within 40 of the start, none in a reserved rectangle.
- A statue can be picked up and carried home. So what is found is all there is in that World.
- **Check C54:** 12, 16, 8 and 8, each reached with a round trip.

**In a World made before step 7a** there are none, because a World is never made again. There Click sells Heart and Light statues for 40 M each and Nibble sells nests for 10 M ([decision 50](../decisions.md)), never more than the table above has: [prices and limits](crafting-and-home.md#who-sells-what-steps-5-to-8). Click also sells **Mob statues** for 40 M each, 16 at most, but only of an ordinary Mob whose page in your notebook is full ([decision 52](../decisions.md)).

## What the maker cannot do yet

Read in `feat/world-maker` at `b3704c2`. It makes the first World; all of this is for later, so **nothing needs to change now.** When seeds come (step 8b), the recipe and the plan need:

| Needed | For |
|---|---|
| Several starts or homes (today one `StartColumn` and one start flat) | Far Homes, Upside Clock, One Roof |
| A list of seeds that change the recipe before step 1 | all |
| A choice of what a pool is filled with | Wax Works |
| Sickness, and two patches | Both Troubles, Already Turned |
| Steps 27 to 30, after the steps they name | statues, seed places, reshaping, turning |
| A ladder of platforms as a way of its own | Long Stair, Roof ladder, No Sky, Only Roofs, chime ropes |
| The checks. I saw the walker and no checks yet | C01 on |

**One thing to keep in mind now:** hooks alone do not help the test walker climb. It lands only on something to stand on, so every made way up needs a platform at least every third row.

## What I doubt

- **Only Roofs** may be far harder than it reads; bridges and ladders are guesses that only a made World can test.
- **No Sky** adds 118 rows of rock. It may make a World that is slow to make and to walk.
- **Hungry Dark:** 3 minutes of Light may be too tight for the first evening, or nothing once everybody carries lamps.
- **Iron Hour** leaves health alone, so it may feel hard but not different. The pairs are what is different, and those come only in the last third.
- **Far Homes** lays four strips of Long Meadow into other lands. It will look patched unless the edges are drawn well.
- The rectangles are checked; **no seed's World has been made or walked.**

## For others

- **Gameplay Programmer:** the table above.
- **Writer:** done on 2026-12-24. The names Party Street, Start Cellar and Long Stair stay ([ninth round](words-and-story.md#found-and-what-i-did)); two sentences in quotes are plainer.
