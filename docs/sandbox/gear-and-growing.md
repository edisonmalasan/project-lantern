# Gear, and how you grow

Written 2026-12-24 by the Game Designer (AI) after [decision 33](../decisions.md) and [QA's strict check](coverage-user-list.md), sections 4 to 7. It adds to [the weapons sheet](weapons-and-rarity.md) and [the crafting sheet](crafting-and-home.md); where it differs, this one wins, and it says so. **Paper only: nothing here is built or played.** Names are working names, all numbers first guesses.

**How to read it.** "Step" is when we build it. "Stage" is how far the player is. A recipe "10 brass" means bars. Bosses and Events named here are in [more bosses and events](more-bosses-and-events.md).

**What steps 1 to 4 must know already** (foundations, nothing to see):

| Foundation | Step |
|---|---|
| Every roll goes through one function that takes Luck (section 1). Luck is 0 | 1 |
| A pick has a **power** and a **speed**, a Block has a **hardness**: numbers, not kinds of pick (section 2) | 1 |
| A thing in the bag can carry a **list of what was joined into it** (section 4) and a Tuning. Things that are the same in every way (kind, stage, Tuning, colour, list) share one place, up to 99 | 1 |
| Everything that changes you (gear, potion, dish, placed helper) is one kind of entry: *which number, how much, until when, from where* (section 5) | 3 |

## 1. Luck

### The number

**Luck is one whole number for each player, from −20 to +50.** Without anything it is 0. It is the sum of what is in the table below, then cut to those limits.

### The roll

Every chance in the game is written "`a` in `b`" (a Chiming thing is 1 in 25).

```
Roll(a, b, luck):
    if a >= b: yes                         (sure things stay sure, no number is drawn)
    r = a whole number from 0 to 100*b - 1
    yes, if r < a * (100 + luck)
```

So each point of Luck makes a chance one hundredth larger **than it was**: +50 turns 1 in 100 into 3 in 200.

**How many** (1 to 3 of a material, the coins in a pot): draw once. With Luck above 0, `Roll(luck, 100, 0)`: on yes draw again and keep the **higher**. With Luck below 0, the same with `−luck`, and keep the **lower**.

- **The Host rolls,** once for each player, with that player's Luck at that moment. For a Mob: when it is beaten. For a chest: when you first open it.
- **The end of bad luck stays:** at twice the odds a thing is certain, whatever your Luck is.

**Tests**

| Given | `r` below | Chance |
|---|---|---|
| 1 in 10, Luck 0 | 100 of 1,000 | 1 in 10 |
| 1 in 10, Luck 50 | 150 of 1,000 | 3 in 20 |
| 1 in 25, Luck −20 | 80 of 2,500 | 4 in 125 |
| 1 in 1, Luck −20 | not drawn | certain |
| 2 in 3, Luck 50 | 300 of 300 | certain |
| sources worth 95 | – | Luck is 50 |
| 49 misses in a row at 1 in 25, Luck −20 | – | the 50th is certain |

### What it touches, and what not

| Luck changes | Luck never changes |
|---|---|
| Special things and second materials from Mobs | Anything you need to go on: boss pieces, first wins, Quests |
| The special thing in a chest and in a drowned box | The special things you fish up, which stay as listed (their sheet), and how often a drowned box comes |
| Whether something you find already has a Tuning | Damage, Clean Hits, anything in a fight. We have no luck there |
| How many of a material or of coins | What a boss lets you choose |
| Golden small animals, the gardener's extra seed, the saved ingredient (section 9) | When World Events come, how a World is made |
| A trophy, half an hour, the find in a tree | Races, duels, golf |

### What gives it

| Source | Luck | How long | Step |
|---|---|---|---|
| **The right lamp:** a lit lamp of this Biome's own kind within 12 Blocks | +5 | while near | 5 |
| **Doorstep Sitter:** a small stone figure with a pipe, found under 1 felled tree in 60. Put it down facing you as you come home | +5, only one counts | within 40 Blocks | 5 |
| **A beetle on your sleeve:** stand still near a wind-up beetle for 3 seconds, and it climbs on | +10 | 8 minutes | 5 |
| **A celebration** in your Base, for all who were there | +10 | until the next Dim | 5 |
| **A kite in the air** | +5 (their sheet says +1; on this scale it is 5) | while it flies | 7 |
| **Coins in undo water,** see below | up to +20 | runs out slowly | 8 |
| **Luck potion,** three sizes | +10, +20, +30 | 5, 10, 15 minutes | 5 |
| ***Bent Farthing***, an Accessory (chests, 1 in 40) | +5 | worn | 5 |
| ***Glass Marble***, one of the seven upgrades (section 6) | +5 | for good | 8 |
| **Hurting a beetle, a sparrow or a golden animal** | −10 | 8 minutes | 5 |
| **An open umbrella in a room that counts** | −5 | while open | 5 |
| **Breaking a mirror** | −10 | 7 minutes (it was going to be years) | 5 |
| ***Soot Feather***, an Accessory: 8% more damage, and | −15 | worn | 5 |

**Coins in undo water:** throw coins in and they come back to nobody. `L` = +4 for 10 Mobs' worth, +8 for 50, +14 for 250, +20 for 1,000, by the prices of the furthest stage you have reached. It falls by 1 every minute. A new throw counts only if it is more than what is left.

All together would be 95, so nobody needs all. Time runs only while you play, and is saved with the character.

### Shown

**We say it openly.** On the Gear page beside Armour: *Luck +17*. Choose it, and it lists where each part comes from and how long it lasts. The notebook gives both odds: *"1 in 25. With your Luck today, 1 in 21."* (`100 × b ÷ (a × (100 + Luck))`, rounded.) A player who does not want to think about it switches the line off for themselves.

**This changes** the weapons sheet, section 10, "No hidden luck": there is Luck now, and it is not hidden.

## 2. Tools

### Picks: ten powers

**A Block can be dug when the pick's power is at least its hardness.** The four picks we have keep their powers and their locks. The six between them open no new ground; they are faster, so nothing on the way changes.

| Power | Pick | Stage | Made from | Loose | Firm | Opens | Step |
|---|---|---|---|---|---|---|---|
| 1 | **Scrap pick** | 1 | you start with it | 3 | 1.5 | loose 1, firm 1 | 1 |
| 2 | **Brass pick** | 2 | 10 brass, 4 timber | 3.5 | 1.75 | – | 5 |
| 3 | **Bell pick** | 3 | as it is | 4 | 2 | hard: dark granite, cold iron, blue copper | 1 |
| 4 | **Blue pick** | 4 | 10 blue copper, 2 springs | 4.5 | 2.5 | – | 5 |
| 5 | **Scale pick** | 5 | as it is | 5 | 3 | deep: singing nickel | 4 |
| 6 | **Thunder pick** | 6 | 10 thunder tin, 10 magnet iron | 5.5 | 3.5 | – | 7 |
| 7 | **Vane pick** | 7 | as it is | 6 | 4 | hardest: clock silver, slag brick, cog brass | 7 |
| 8 | **Works pick**, fells trees too | 7 | 8 clock silver, 4 pattern cards, 4 type metal, 4 talking wire | 6.5 | 4.5 | – | 8 |
| 9 | **Sun pick** | 8 | 10 medal brass, 8 dawn metal | 7 | 5 | star brass | 8 |
| 10 | **Quarter picks**, four that look different and dig the same | 8 | 8 quarters of one kind, 6 dawn metal | 8 | 6 | – and reach +2 | 8 |

Speeds are Blocks a second, as in the weapons sheet. Ground of the pick's own hardness from 3 up goes at **two thirds of Firm.** Never opened by any pick: boss frames, and star brass before All About Me. (In that fight, the rings count as hardness 7.)

**In the same power, other shapes**

| Tool | Power | What is different | Made from, or where | Step |
|---|---|---|---|---|
| **Mole Mitts** | 6 | A pair of iron gloves. Twice as fast as the pick, **reach 2** instead of 5. For shafts straight ahead | Salvage Crane, 1 in 50, or 60 magnet iron and 10 thunder tin | 7 |
| **Drills**: thunder tin, clock silver, Works | 6, 7, 8 | See below | 12 of the metal, 4 wheel parts, 6 magnet iron | 7, 8, 8 |
| **Long Drill** | 10 | Reach 11, digs a line of 3. It hums like a wasp in a jar | The Long Ruler gives it, 1 in 5, certain at the 10th | 8 |

### Pick or drill

| | Pick, mitts | Drill |
|---|---|---|
| Speed | as in the table | a third faster |
| Reach | 5 | 4 |
| Noise | Mobs within 8 Blocks look | Mobs within a screen look |
| Tuning | yes | no |
| Gains from "swing faster" (blades) | **half of it** | nothing |
| Gains from "dig faster" | all | all |
| Used as a weapon | half of the stage's damage, pushes | a quarter, 5 times a second, holds small Mobs off |

**How speeds add up:** `speed × (100 + sum) ÷ 100`. The sum is Tuning *Snappy* 10, Miner's potion 25, Cellar stew 10, *Second Wrist* 15, Miner's set 15, so 75 at best. **Then cut to 8.5 Blocks a second,** because running is 9 and digging must never overtake it.

**Tests:** Vane pick, sum 75, loose: 6 × 1.75 = 10.5, cut to 8.5. The same in clock silver: 4 × 1.75 × ⅔ = 4.67. Brass pick at dark granite: a *clack*, a spark, no damage to the Block, and the words "needs power 3".

### Wood

| Tool | What it does | Made from | Step |
|---|---|---|---|
| **Axe, Snipper axe, Chain saw** | as they are | – | 1, 7 |
| **Come-Back Axe** | Throw it: 14 Blocks far, it fells every tree on its way, comes back in a curve **and brings the timber**. A friend can catch it and throw it on | 6 snipper iron, 10 blue copper, 1 spring | 5 |
| **Tree seeds** | A felled tree gives 1 or 2. On soil, with 3 × 8 free Spots above, one grows in a day of the clock. One Light down the thread, and it stands there at once | – | 5 |
| **Sapling Popgun** | Shoots tree seeds up to 20 Blocks. Each plants itself where it may, otherwise it drops. Hold: one every 4 Blocks along the ground | 4 lead pipes, 1 spring, 6 timber | 5 |

### Something that digs for you

**The Clockwork Mole** (step 5). A tin mole with spectacles. Put it down, point, and it digs a tunnel 2 high, 20 Blocks long, in that direction (across, down or slanting), at half your pick's speed and power, and at least 1. It pushes everything it digs out behind it into your bag. It stops at placed Blocks, chests, liquids, anything too hard, or when you whistle (tap it with the thread), then it sleeps for 60 seconds. One for each player. Made from 6 cogs, 4 springs, 6 cold iron at the Clock Bench. The sentence "no machine digs" in the events sheet stands for wired machines; this one is a Helper that needs you to point.

### Everything that goes bang

A Popper has a **size** and a **temper.** All of them keep the rules we have: they never break what somebody built, they push players and do not hurt them, the thread lights them.

| Size | Clears | Hardness up to | Made from | Stage | Step |
|---|---|---|---|---|---|
| **Popper** | 3 × 3 | 1 | 3 for 1 lead pipe, 1 lamp oil | 2 | 1 |
| **Big Popper** | 5 × 5 | 3 | 2 for 1 blue copper, 3 lamp oil | 4 | 4 |
| **Great Popper** | 9 × 9, 4 s of fuse | 7 | 1 for 1 thunder tin, 2 cinderwort, 3 lamp oil | 7 | 8 |

| Temper | What it changes | Add to any Popper (Workbench) | Step |
|---|---|---|---|
| **Sticky** | Stays where it hits, on walls, ceilings, Mobs | 1 thread wax | 5 |
| **Bouncy** | Bounces 5 times, each jump two thirds as high | 1 spring for 3 | 5 |
| **Frost** | Clears nothing: turns water in its square to ice, freezes Wet Mobs | 1 Ice Block | 6 |
| **Stuffed** | Clears nothing: **fills** its square with silt, only free Spots, never on somebody | 10 silt | 5 |
| **Thirsty** | Clears nothing: drinks all liquid in its square | 3 felt | 6 |
| **Quiet** | For Mobs only: ground stays whole, damage as usual | 1 felt | 5 |

One temper for each Popper. **Bottle Rocket** (section 5) and the Street Cannon shoot all of them, so "breaks the ground" or "leaves it whole" is chosen by what you load.

### Light and measuring

| Thing | What it does | Made from | Step |
|---|---|---|---|
| **Glow reed** → 6 | Throw it: light 8 Blocks wide for 5 minutes, also under water. Pick it up again | 1 glowbud, 1 glass | 5 |
| **Sticky, bouncy, finding glow reed** | Sticks. Bounces. Ore, chests, pots and spare flames within 10 Blocks glint through the wall while it glows | + 1 thread wax; + 1 spring for 6; + 1 frost mint | 5 |
| **Folding Yard** | While you hold it, the grid of Spots lies over the World, with the width and height from where you pressed | 4 timber, 1 brass | 5 |
| **Your thread measures too** | With the Yard in the bag, the thread shows its length in Blocks | – | 5 |
| **Pocket instruments** | Twelve of them, see section 4, third tree | – | 4 to 7 |

## 3. Armour

### One coat, four cages

Until now each stage had a set for one Class. From now on **a stage has one coat and one pair of boots, and four lamp cages, one for each Class.** The cage decides the rule. So every Class has a set at every stage, and we draw 4 cages and not 4 whole figures. The six sets we have keep their names and rules; the sheet's Class is now the first of four.

**Armour of each piece** (the sum is the table in the weapons sheet):

| Stage | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Cage | 1 | 3 | 6 | 9 | 15 | 21 | 25 | 30 |
| Coat | 2 | 4 | 8 | 12 | 20 | 28 | 35 | 40 |
| Boots | 1 | 3 | 6 | 9 | 15 | 21 | 25 | 30 |
| **All** | 4 | 10 | 20 | 30 | 50 | 70 | 85 | 100 |

### The rules, with all three pieces

**Bold** is what we have already. Nothing here is "more damage" and nothing else.

| Stage, set | Steel | Shot | Spark | Flock |
|---|---|---|---|---|
| **1 Tin Pot** (any Class): the first hit after 20 quiet seconds costs you half, with a loud *bonk* | | | | |
| **2 Lamplighter** (**any**: near a light you placed, a heal costs 2 Light) | After a heal, your next blow lets go a ring of light: half damage, 3 Blocks | A shot that flies through your lamp's light carries a spark on and lights where it lands for 5 s | In your lamp's light every fifth free cast gives 1 Light | In your lamp's light, helpers strike a fifth more often |
| **3 Boiler Suit** | **Your down-hit bounces higher, with a ring of steam that pushes small Mobs** | Stand still for a second and pressure builds: the next shot goes through one Mob more and pushes you back | A Big Spark leaves a cloud of steam for 3 s. Small thrown things get lost in it | A helper you call back whistles, and Mobs near it look at it for 2 s, not at you |
| **4 Kitemaker** | Each hit in the air lifts you by half a Block, three times in a jump | **Shooting in the air holds you up for a moment, once in a jump** | In the air you hang still for as long as a cast takes, once in a jump | Helpers fly at your side as soon as you leave the ground. None stays behind |
| **5 Glassblower** | A Clean Hit leaves a pane of glass behind you for 3 s. It stops one thrown thing | Every fourth shot is a marble. Shoot the marble, and it bursts into five | **Each Big Spark leaves a glass bead. A friend who touches it gets 1 Light** | A helper that is beaten breaks into pieces and stands up again at once, once in 10 s |
| **6 Toymaker** | Ten hits tighten your spring. Then your next dash goes through small Mobs and hits them | Dash, and a tin copy of you stays for 2 s and fires your last shot again | On a thread or in the air, a Big Spark jumps on to a second target | **One more helper key; helpers ride on your thread when you swing** |
| **7 Two Halves** (**any**: tethered to a friend, both have the better Armour; on a hook, the first hit pushes you less) | Hit something from the left and then from the right within 1 s, and the second counts as a Clean Hit | A shot that ends in a wall sends half of itself back to you, through whoever is between | Pass or spend 3 Light, and one comes back 3 s later | When a helper hits, the one furthest from it hits too, for a third |
| **8 The Quarters** | Your fourth blow rings, and within 3 Blocks of what you hit you lose a fifth less | A shot does 1% more for each Block it flew, up to 20 | Full Light turns over: each Light too many becomes a small moon, up to 3, that hits what comes near | Two more helper keys, and all helpers strike together on every second beat |

### What the new pieces are made of

Coats and boots stay as they are, with 10 of the stage's metal each. **Every new cage: 10 of the stage's metal and the material below.** All step 5, 6, 7 or 8, together with the step's other gear.

| Stage | Steel | Shot | Spark | Flock | Step |
|---|---|---|---|---|---|
| 1 | Tin Pot: cage 6 Scrap, coat 10 Scrap and 2 felt, boots 6 Scrap | | | | 5 |
| 2 | 10 snipper iron | 10 lead pipes | 10 candle wax | 10 buttons | 5 |
| 3 | as it is | 10 springs | 40 lamp oil | 10 stamps | 5 |
| 4 | 40 riveted plates | as it is | 10 water pearls | 10 living wood | 5 |
| 5 | 10 magnet iron | 10 long strings | as it is | 10 kite cloth | 6 |
| 6 | 40 tight springs | 10 storm cloth | 10 vane feathers | as it is | 7 |
| 7 | 60 white slag | 10 grease paint | 10 pale springs | 10 pale springs, 2 music boxes | 8 |
| 8 | 6 steel quarters | 6 shot quarters | 6 spark quarters | 6 flock quarters | 8 |

The Quarters' coat: 10 dawn metal, 8 quarters of any kind. Boots: 10 dawn metal, 6 of any kind. Made at the Night Desk.

### Set powers, on a key

From stage 3 a full set has a **power**: one press, the same for all four cages, because it sits in the coat. **Key: C. Controller: press the right stick with a weapon in hand** (with a tool in hand it is build mode). The UI/UX Designer has the last word. A small dial at your health shows when it is ready. None hurts a boss, none stops a boss's hit.

| Set | Power | What it does | Ready again |
|---|---|---|---|
| Boiler Suit | **Let Off Steam** | A ring, 5 Blocks wide: pushes small Mobs, puts out Burning on you and friends | 15 s |
| Kitemaker | **Upwind** | A gust from below lifts you and friends within 4 Blocks by 6 Blocks | 20 s, and only after ground or thread |
| Glassblower | **Cheese Cover** | A bell of glass for 2 s. Small thrown things bounce off it, your own go out | 25 s |
| Toymaker | **Full Spring** | 5 s: run a quarter faster, jump half as high again | 30 s |
| Two Halves | **Half of Me** | A paper half of you stays standing for 5 s and Mobs go for it. Press again, and you are back where it stands, if the way is free of a boss | 30 s |
| The Quarters | **Strike** | A stroke of the bell, 8 Blocks: everything of yours that had to wait is ready at once (dash, weapon tricks, special jumps), not the power itself | 60 s |

Work sets have powers too, below.

### Work sets

Each piece gives a part, all three the rule. Armour is that of the **stage before** yours, and they are upgraded like the others. So you may fight in them, but not well.

| Set | Each piece | All three | Power | Made from | Step |
|---|---|---|---|---|---|
| **Cellar set** (digging) | dig 5% faster | Your circle of light is half as wide again, ore within 8 Blocks glints | **Lamp Up:** for 10 s you see the ground within 15 Blocks as if it were glass | from stage 2: 8 metal and 10 felt; 10 snipper iron; 10 lead pipes | 5 |
| **Pier set** (fishing) | +5 fishing number | Two lines at once | **Quiet Now:** the next bite comes at once | 8 metal and 10 thread wax; 20 siltweed; 10 riveted plates | 5 |
| **Scaffold set** (building) | place 10% faster | Reach +2, and in build mode you do not walk off an edge | **Bring Ladders:** a stair of platforms unfolds in front of you, 8 long, from your bag | 8 metal and 20 timber; 10 rope shot; 10 house nails | 5 |
| **Garden set** (growing, animals) | plants near you grow a tenth faster | A ripe plant you touch is cut and planted again | **Sunny Side:** the row in front of you ripens without Light, once a day | 8 metal and 10 rootfruit; 10 seeds; 4 living wood | 7 |

"8 metal" is the metal of the stage in which you make it.

### Dash by double tap

**A choice, off at first:** *"Dash by tapping twice"*. Two presses of the same direction within 0.25 s dash that way; up and down only in the air. It is the same dash with the same rest. The dash key goes on working, and still dashes where you point.

**Test:** with the choice off, two taps in 0.1 s never dash.

