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
| Spray: it looks like falling wax and leaves no Block. Open ground outdoors is tacky while it lasts: run 20% slower, long falls are soft | lampcaps and fishing still gain as in Spray |
| Traps look like wax. Those that harm do three quarters of their number and leave you **Stuck** for 2 s | warnings, sounds and the danger-colour glint |
| Furniture the maker sets is the Candle Works' kind (looks only) | Mobs, bosses, brass pools |

**Check C46:** no water outside the three exceptions; no wax pool touches molten brass, which would flare it away.

### Iron Hour

| What | Times |
|---|---|
| Harm from Mobs, mini bosses and bosses | **× 1.25** (the cap of 90% of full health stays) |
| Traps | × 1 (their cap of 60% stays) |
| Health of Mobs and bosses | **× 1**, so every time in [balance](balance.md) stays true |
| Luck | **+10** for everybody in the World |
| One move from Very Hard | in the last third, each boss uses its [Very Hard pair](filling-gaps.md#8-harder-bosses-all-25). In a Very Hard or Hardest World it has it already: nothing extra |

| Mode | Normal hit | Heavy hit |
|---|---|---|
| Gentle | 12.5% | 25% |
| Normal, Hard | 25% (four mistakes) | 50% (two) |
| Very Hard | 37.5% (three) | 75% |

### Birthday City

| What | Number |
|---|---|
| Paper lanterns | one on the street every 8 columns (about 230), two in each party room. They give light and **do not** keep Mobs away |
| Party hats | one on every player and Resident; a look, taken off in the mirror |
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
| Mobs | within 80 of the start lamp only those of the Lamp Streets |
| The way up | the **Long Stair**, 4 wide, a platform every third row, from the cellar to the street. No pick needed |
| Why | a Scrap pick opens nothing hard, so the way cannot be left to digging |
| Order of the game | unchanged. The sky is last because it was always last, and now also furthest |
| Check C48 | from the start to the Belfry and back without digging |

### One Roof

| What | Number |
|---|---|
| The roof | 16 wide, 3 thick, in the High Spray west of the Great Clock, in 40 × 20 of free air |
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
| Birthday City | Party Street | 900 | 449 | 80 | 8 | place | – |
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
| High places | Brass Contrary's roofs, the Great Clock, the towers, Drifting Roofs: hollows in the rock, at their own places |
| Shafts | 5 wide, a platform every third row: one under each tower, one to Brass Contrary (the Windy Roofs' slate lines its hollow), the lift's to the Great Clock, one to the new ground 100 columns from the start |
| Weather | the gallery is indoors. Rain, wind and falling lights happen on the new ground only |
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
