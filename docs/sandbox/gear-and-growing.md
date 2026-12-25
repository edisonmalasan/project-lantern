# Gear, and how you grow

Written 2026-12-24 by the Game Designer (AI) after [decision 33](../decisions.md) and [QA's strict check](coverage-user-list.md), sections 4 to 7. It adds to [the weapons sheet](weapons-and-rarity.md) and [the crafting sheet](crafting-and-home.md); where it differs, this one wins, and it says so. **Paper only: nothing here is built or played.** Names are working names, all numbers first guesses.

**How to read it.** "Step" is when we build it. "Stage" is how far the player is. A recipe "10 brass" means bars. Bosses and Events named here are in [more bosses and events](more-bosses-and-events.md).

**What steps 1 to 4 must know already** (foundations, nothing to see):

| Foundation | Step |
|---|---|
| Every roll goes through one function that takes Luck (section 1). Luck is 0 | 1 |
| A pick has a **power** and a **speed**, a Block has a **hardness**: numbers, not kinds of pick (section 2) | 1 |
| A thing in the bag can carry a **list of what was joined into it** (section 4) and a Tuning. Things that are the same in every way (kind, stage, Tuning, colour, list) share one place, up to 99 (Blocks, materials and special shots: 999) | 1 |
| Everything that changes you (gear, potion, dish, placed helper) is one kind of entry: *which number, how much, until when, from where* (section 5) | 3 |

## Every place a player has

By the Game Designer, 2026-12-25, at the user's wish: *"there are different slots of item that a character can wear not just those 3"*. Compared with [every slot Terraria has](../research/terraria-features.md). **This is the only list of places.** Where another sheet gives another number, this one wins. First guesses, not played.

**"Set"** means: belongs to a [saved set](screens-two.md#saved-sets-step-4), so F1 to F3 change it.

| Place | How many | Opens | What goes in | Set | Friends see it |
|---|---|---|---|---|---|
| **Brow plate, coat, boots** | 3 | step 2, open from the start | Armour. Only these give Armour and the bonus of a full set | yes | yes, unless something stands in the looks place |
| **Looks of the three** | 3 | step 3, from the start | Any Armour or Outfit piece. Shown instead, and does nothing else | yes | yes. You can also show nothing there, but never hide your lamp's shape or your flame's colour |
| **Accessories** | 3, up to 7 | step 3: three from the start. The others [by bosses](#slots-three-to-seven) | Accessories, at most two of a kind | yes | those that can be seen; each can be hidden and still works |
| **Looks of the Accessories** | 3, up to 7 | step 4. One beside each Accessory place, and it opens together with it | Any Accessory, and the things that are only for looks. **It does nothing there** and does not count as one of its kind | yes | yes, that is what it is for |
| **Special shots** | 4 | with the first special shot, Rope ([version 2 of the first weapons](first-weapons.md)) | Special shots, up to 999 in each, and the Shot Box | yes, which kinds | only in the shot |
| **Colours** | 1 for each place you can see, 1 for the end of your thread, 1 for all your Helpers | step 4 two colours, step 6 all | A dye. It is used up | yes, for whatever is in the set | yes |
| **Tools** | 3 | step 1, from the start | One pick, one axe, one hammer | no | the one in your hand |
| **Pet** | 1 | step 4, from the start | A pet, or a prop that follows | no | yes, can be hidden |
| **Small light** | 1 | step 5a, from the start | [A small light](#a-small-light-beside-the-pet) | no | yes, can be hidden; it still shines |
| **To ride** | 1 | step 5a, from the start | Something to ride, or a shape to change into. Key V | no | yes |
| **Cart** | 1 | step 5a, from the start | [Your cart](#your-own-cart) | no | yes |
| **Reel** | 1 | step 5a, with your own Reel from Old Hush | [Another Reel](#other-reels). Empty: Old Hush's own | no | yes, in how you fly |
| **Quick bar** | 8 | step 1 | Anything. Place 1 is always the tools | no | what is in your hand |
| **Bag** | 40, then 48, then 56 | step 1. A row of 8 more with the 4th Accessory place (step 3) and with the 5th (step 6) | Anything | no | no |
| **Last thrown away** | 1 | step 3 | See below | no | no |
| **Your four vaults** | 4 × 40 | [steps 4, 6, 6 and 7b](#four-vaults-that-travel-with-you) | Anything | no | no |

**What takes no place at all:** coins (one number, any amount, never lost by falling), pocket instruments you want to show (they work from the bag, three at a time), keys, the Tether, the Reel of your own, Skim, Tailwind, the [upgrades for good](#seven-upgrades-for-good), what you have eaten or drunk ([the five shelves](#how-many-at-once) are not places, you cannot take anything out again).

**Rules for all of them:**

1. **A place is a kind, a number and four yes or no:** open, in a set, can be hidden, may have a colour. A thing says into which kinds of place it fits. No place needs code of its own beyond that.
2. **One thing is in one place.** The same pair of boots cannot be worn and shown as a look; then the looks place is simply empty.
3. **What you wear or take along works only in its own place,** never from the bag. Only pocket instruments, The Good Watch, and special shots that move up are used from the bag.
4. **"Wear" in the list** puts it into the first free place that does something; "Wear for looks" is the second line. If only one place fits, it swaps at once. If several fit and none is free, as with Accessories, it asks which one to swap, and never just refuses.
5. **A closed place takes nothing,** neither a real one nor its looks place.
6. **An Accessory can be worn in all three sets:** "Wear in every set" in its list puts it into the same place of each. A set that already has two of its kind is left as it is, and named. A favourite mark means only: never sort, store, sell or throw away.
7. **A single piece may be put on or taken off at any time,** also in a boss's fight and as a Ghost. Only changing a whole [saved set](screens-two.md#saved-sets-step-4) has to wait. Tools may be taken off too. With a full bag, taking off says no and changes nothing; swapping always works.
8. **All of it belongs to the character** and goes with them into any World. *Empty Hands* drops everything in this table except the vaults, coins and what takes no place.

**Special shots, in order.** You shoot from the first of the four that is not empty. When it runs out, more of the same kind move up from the bag; if there are none, the next place takes over; after the last come plain shots, which are free. **Z** with a Shot weapon in your hand goes on to the next of the four, then to plain shots, then round again. So the best shots can be kept for the boss.

**Last thrown away.** What you throw away on the bag's page lies in this one place until you throw away the next thing: then it is gone for good. One press brings it back. So from step 3 on the bag asks no question any more ("Throw this away for good?" is for steps 1 and 2), and a slip of the finger costs nothing. It is saved with the character. A favourite still cannot be thrown away. What you throw to the ground with T outside the bag is something else: it lies there for anybody.

**Where things of your own lie:** the four vaults are the only storage that belongs to a **player**. Every chest belongs to the **World** and is open to all, also the one you made.

### A small light beside the pet

Terraria has a place for a second companion that gives light. Until now some of our pets carried one. **Now pets give no light, and a small light is a thing of its own.** So nobody has to choose between the one they love and the one they need.

- **It shines 6 Blocks,** half of a lamp. It is not a lit lamp: Mobs appear as before, no room counts by it, it is not the right lamp and not *Lamplighter's*.
- **When a boss wakes, its picture goes into your own lamp and only the light stays.** So it never covers a warning.
- It never dies, never fights and never talks. A joke at most.

| Small light | What it does | From | Step |
|---|---|---|---|
| **Pilot Light** | A flame in a thimble. Walks a step ahead of you, and stops where the ground does | Locked chests of the Deep Halls, 1 in 10 | 5a |
| **Nervous Bulb** | Hangs over you on nothing. When something hits you it goes out, looks embarrassed, and screws itself in again after 3 s | Click, 40 Mobs' worth | 5a |
| **Lost Firefly** | **Goes where you ping,** lights that place for 10 s and comes back. It shines into the next hole before you jump | Lampcaps in the Dim: one that flies in circles. Tap it with the thread; surely one a night | 6 |
| **Tea Tray Moon** | Shines 8 Blocks, and puts a thin cold ring under every Mob near enough to see | The Keeper, 1 in 4, certain at the 8th | 8a |

More come with the lands, one for a land at most. No sheet for them now.

### Your own cart

- **Sit down anywhere on a rail** (E) and the cart from your place unfolds under you. Get off, and it folds up again. So you never carry one about and never look for the one you left.
- **An empty place gives a hand trolley:** 12 a second, you pump, it squeaks. So a friend without a cart can always come along.
- [Every cart](#carts-and-rails) fits: Cart, Padded Cart, Hanging Cart, Express Cart. The Grease Book makes all of them as fast as the last, the trolley too.
- **A cart can still be set down on a rail** as an object of the World. That one stands there for everybody, and is the one that runs by itself, by wire or as part of a train.
- V is for riding, not for the cart. Sitting down on a rail folds up what you ride.

### Other Reels

**Your own Reel from Old Hush stays yours, costs nothing and takes no place** ([how it flies](world.md#the-reel-step-2)). This place holds another one that is used in its stead. Terraria has 27 hooks; most of them differ in reach and speed only. Ours has eight, and each **flies in another way.**

- **What never changes:** the button, the aim, the choice, how far the thread goes (6) and everything about holding and swinging. A Reel changes only the tap.
- **No way and no fight needs one.** Boss rooms are measured with Old Hush's.
- Who has not got Old Hush's Reel yet cannot fill the place.
- Your own PC moves you, as before. The Host needs to know nothing new.

| Reel | How it flies | From | Step |
|---|---|---|---|
| **Old Hush's** | 18 a second, a hop of 13 | Old Hush, everybody, the first win | 2 |
| **Hasty Reel** | 26 a second, but a hop of only 8: quick along, bad over the top | Click, 60 Mobs' worth | 5a |
| **Springy Reel** | 14 a second, a hop of 17: slow there, high up | Bob's 12th Quest | 5a |
| **Breadcrumb Reel** | As Old Hush's. Leaves three small lights along the way for 10 s, which your friends see too | Dot, 40 Mobs' worth | 5a |
| **Dangling Reel** | At the end you stay hanging, up to 2 s, and hop when you press jump. Both hands are free: you can hit, not heal | Overdue, 1 in 4, certain at the 8th | 6 |
| **Rude Reel** | Tap an ordinary Mob and **you fly to it** and hop off its head. It is pushed down and is not hurt. A boss is not a Mob | Once Around, 1 in 4, certain at the 8th | 7a |
| **Two-Hop Reel** | **Two** flights to a Block before you must land, not one. Never twice to the same Block | Crosswind, 1 in 4, certain at the 8th | 7a |
| **Halfway Reel** | Tap a friend, and you both fly and meet in the middle. The friend can shake it off, as always | Tam, 60 Mobs' worth, once you have pulled a friend 25 times | 7b |

**Test:** each of them from the same ledge to the same hook; the Hasty one stops at the wall, not in it. Two-Hop Reel: a third tap in the air does nothing. Rude: the Mob is gone when you arrive, then you let go without a hop.

### What lasts for good

Terraria has 13 things for the character and 3 for the World. Ours:

| Terraria | Ours | Where |
|---|---|---|
| Life Crystal | **Spare flame:** health +20, 100 to 300 | [finds](finds.md#the-spare-flame) |
| Life Fruit | the same spare flame: the later ones lie in the lands that open after the Turning Point | there |
| Mana Crystal | **Spare wick:** Light +3, 9 to 15 | [finds](finds.md) |
| Demon Heart | The 4th to 7th Accessory place, by bosses | [below](#slots-three-to-seven) |
| Vital Crystal, Aegis Fruit, Arcane Crystal, Ambrosia, Gummy Worm, Galaxy Pearl | Second Ember, Pearl Button, Long Wick, Sugar Root, Glass Snail, Glass Marble | [section 6](#seven-upgrades-for-good) |
| Peddler's Satchel (the World) | Good Customer. For each player, not for the World | there |
| Minecart Upgrade Kit | Grease Book | [carts](#carts-and-rails) |
| Torch God's Favor | The Lamps' Favour | [One Lamp Too Many](more-bosses-and-events.md) |
| Artisan Loaf | **new: Slice Bigger Than You.** Real bread, and it is. Eat it once, and benches and forges count for you from twice as far | Whoever, 60 Mobs' worth, step 8a |
| Advanced Combat Techniques, two books (the World) | **new: *How to Hold a Broom*** and ***How to Hold Two Brooms*.** Read one, and every Resident of this World has read it: [their throws](filling-gaps.md#what-a-residents-throw-does-row-71-step-5) hurt more, and they stand one hit longer. Each once for each World | The first from Overdue, surely, at the first win in a World, step 6. The second from Perhaps, 40 Mobs' worth, step 7b |

**All other kinds have their match too:** healing and Light potions, [potions and dishes](#how-many-at-once), flasks, special shots, things to throw, [Poppers](#everything-that-goes-bang), what [wakes a boss](bosses-and-their-weapons.md), and [boxes](finds.md) of every sort.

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
| **The right lamp:** a lit lamp of this Biome's own kind within 12 Blocks ([which one](#the-right-lamp-for-each-biome)) | +5 | while near | 5 |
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
| ***Soot Feather***, an Accessory: 8% more damage, and | −15 | worn | 7 |

**Coins in undo water:** throw coins in and they come back to nobody. `L` = +4 for 10 Mobs' worth, +8 for 50, +14 for 250, +20 for 1,000, by the prices of the furthest stage you have reached. It falls by 1 every minute. A new throw counts only if it is more than what is left.

All together would be 95, so nobody needs all. Time runs only while you play, and is saved with the character.

### Shown

**We say it openly.** On the Gear page beside Armour: *Luck +17*. Choose it, and it lists where each part comes from and how long it lasts. The notebook gives both odds: *"1 in 25. With your Luck today, 1 in 21."* (`100 × b ÷ (a × (100 + Luck))`, rounded.) A player who does not want to think about it switches the line off for themselves.

**This changes** the weapons sheet, section 10, "No hidden luck": there is Luck now, and it is not hidden.

### The right lamp for each Biome

By the Game Designer, 2026-12-24. **The rule: a lamp made of the place.** Which Biome you are in, the [Block window](living-world.md#1-biomes-by-counting-blocks) says.

| Biome | Its lamp | Step |
|---|---|---|
| Lamp Streets, plain Roofline | Lamp post | 1 |
| Sunk Streets, plain Under-streets | Pearl lamp | 1 |
| Open sky of the High Spray | Paper lantern | 1 |
| Lampcap ground | Spore lamp | 5 |
| Wheelhouse, plain Deep Halls | **Pipe lamp** (1 lamp, 1 lead pipe, 2 oil) | 5 |
| Cisterns | **Cistern lamp** (1 lamp, 2 riveted plates) | 5 |
| Wave's Foot | Shell and sea glass lamp | 6 |
| Salt Flats, Salt Galleries | Salt lamp | 6 |
| Frost Yard · Locked Library | The lamp of Ice furniture · of Library furniture | 6 |
| Hush, Crumble | **Trouble lamp** (1 lamp, 4 Hush glass or 4 green bronze) | 6 |
| Hurry | Quick lamp | 7 |
| Wild Glasshouse · Windy Roofs | The lamp of Living wood furniture · of Roof furniture | 7 |
| Foundry, plain Low Fires | **Foundry lamp** (1 lamp, 2 white slag) | 8 |
| Heartworks · Star Machine | The lamp of Cog furniture · of Planet furniture | 8 |

- **On sick ground** the lamp of the sickness and the lamp of the Biome are both right.
- Only one counts, however many burn. A lamp that is out, or that a machine has switched off, does not.
- **For the Artist:** four new lamps. Of the six furniture themes named here, **the lamp is drawn first**, also if the rest of the theme never comes.

## 2. Tools

### Picks: ten powers

**A Block can be dug when the pick's power is at least its hardness.** The four picks we have keep their powers and their locks. The six between them open no new ground; they are faster, so nothing on the way changes.

| Power | Pick | Stage | Made from | Loose | Firm | Opens | Step |
|---|---|---|---|---|---|---|---|
| 1 | **Scrap pick** | 1 | you start with it | 3 | 1.5 | loose 1, firm 1 | 1 |
| 2 | **Brass pick** | 2 | 10 brass, 4 timber | 3.5 | 1.75 | – | 5 |
| 3 | **Bell pick** | 3 | as it is | 4 | 2 | hard: dark granite, cold iron, blue copper | 1 |
| 4 | **Blue pick** | 4 | 10 blue copper, 2 springs | 4.5 | 2.5 | – | 5 |
| 5 | **Bone pick** | 5 | as it is | 5 | 3 | deep: singing nickel | 4 |
| 6 | **Thunder pick** | 6 | 10 thunder tin, 10 magnet iron | 5.5 | 3.5 | – | 7 |
| 7 | **Machine pick** | 7 | as it is | 6 | 4 | hardest: clock silver, slag brick, cog brass | 7 |
| 8 | **Works pick**, fells trees too | 7 | 8 clock silver, 4 pattern cards, 4 type metal, 4 talking wire | 6.5 | 4.5 | – | 8 |
| 9 | **Sun pick** | 8 | 10 medal brass, 8 dawn metal | 7 | 5 | star brass | 8 |
| 10 | **Quarter picks**, four that look different and dig the same | 8 | 8 quarters of one kind, 6 dawn metal | 8 | 6 | – and reach +2 | 8 |

Speeds are Blocks a second, as in the weapons sheet. Ground of hardness 3 or more goes at **two thirds of Firm** while the pick's power is not above that hardness; a stronger pick digs it at the full Firm speed ([decision 41](../decisions.md)). Never opened by any pick: boss frames, and star brass before All About Me. (In that fight, the rings count as hardness 7.)

**In the same power, other shapes**

| Tool | Power | What is different | Made from, or where | Step |
|---|---|---|---|---|
| **Big Spoon** | 1 | Loose ground three at a time ([exactly](lands-table.md#the-big-spoon-exactly)) | 6 cactus, 8 raw sandstone, 2 timber | 2 |
| **Shovel Gloves** | 6 | A pair of iron gloves. Twice as fast as the pick, **reach 2** instead of 5. For shafts straight ahead | Salvage Crane, 1 in 50, or 60 magnet iron and 10 thunder tin | 7 |
| **Drills**: thunder tin, clock silver, Works | 6, 7, 8 | See below | 12 of the metal, 4 wheel parts, 6 magnet iron. The Works drill: 12 clock silver, 4 of each Works part, 6 magnet iron | 7, 8, 8 |
| **Long Drill** | 10 | Reach 11, digs a line of 3. It hums like a wasp in a jar | Long Division gives it, 1 in 5, certain at the 10th | 8 |
| **Long Trowel** | – | The same for building: held, it places the Block beside it in your bag up to 11 away, and up to 3 in a row at once. **11 is 11:** no Accessory, potion or Armour adds to it or to the Long Drill | Long Division, a roll of its own: 1 in 5, certain at the 10th | 8 |

### Pick or drill

| | Pick, mitts | Drill |
|---|---|---|
| Speed | as in the table | a third faster |
| Reach | 5 | 4 |
| Noise | Mobs within 8 Blocks look | Mobs within [a screen](world.md#what-a-screen-is-in-blocks) look |
| Tuning | yes | no |
| Gains from "swing faster" (blades) | **half of it** | nothing |
| Gains from "dig faster" | all | all |
| Used as a weapon | half of the stage's damage, pushes | a quarter, 5 times a second, holds small Mobs off |

**How speeds add up:** `speed × (100 + sum) ÷ 100`. The sum is Tuning *Snappy* 10, Miner's potion 25, Cellar stew 10, *Second Wrist* 15, Cellar set 15, so 75 at best. **Then cut to 8.5 Blocks a second,** because running is 9 and digging must never overtake it.

**Tests:** Machine pick, sum 75, loose: 6 × 1.75 = 10.5, cut to 8.5. The same in clock silver: 4 × 1.75 × ⅔ = 4.67. Brass pick at dark granite: a *clack*, a spark, no damage to the Block, and the words "needs power 3".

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
| **Long Popper** | A tunnel 3 high, 12 long | 5 | 2 for 1 thunder tin, 1 tight spring, 3 lamp oil. Oops sells it after Late Bloomer, 2 Mobs' worth each | 7 | 7 |

| Temper | What it changes | Add to any Popper (Workbench) | Step |
|---|---|---|---|
| **Waxed** | Stays where it hits, on walls, ceilings, Mobs | 1 thread wax | 5 |
| **Hopping** | Bounces 5 times, each jump two thirds as high | 1 spring for 3 | 5 |
| **Frost** | Clears nothing: turns water in its square to ice, freezes Wet Mobs | 1 Ice Block | 6 |
| **Stuffed** | Clears nothing: **fills** its square with silt, only free Spots, never on somebody | 10 silt | 5 |
| **Thirsty** | Clears nothing: drinks all liquid in its square | 3 felt | 6 |
| **Quiet** | For Mobs only: ground stays whole, damage as usual | 1 felt | 5 |

**The Long Popper is thrown, not put down.** It flies 14 Blocks at most, sticks where it hits, and 1.5 s later goes off **the way it was flying**, turned to the nearest of eight directions. Each Block it clears must be soft enough: at the first that is too hard, a placed Block, a chest or liquid, the tunnel ends. Whoever stands in the tunnel is pushed along it, 12 a second, and not hurt. Mobs in it are hit like by a Big Popper. *Hopping* and *Waxed* do nothing for it; the other tempers fill, freeze or drink the same 3 × 12.

One temper for each Popper. **Bottle Rocket** (section 5) and the Street Cannon shoot all of them, so "breaks the ground" or "leaves it whole" is chosen by what you load.

### Light and measuring

| Thing | What it does | Made from | Step |
|---|---|---|---|
| **Glow reed** → 6 | Throw it: light 8 Blocks wide for 5 minutes, also under water. Pick it up again | 1 glowbud, 1 glass | 5 |
| **Waxed, hopping, finding glow reed** | Sticks. Bounces. Ore, chests, pots and spare flames within 10 Blocks glint through the wall while it glows | + 1 thread wax; + 1 spring for 6; + 1 gem for 6 | 5 |
| **Folding Yard** | While you hold it, the grid of Spots lies over the World, with the width and height from where you pressed | 4 timber, 1 brass | 5 |
| **Your thread measures too** | With the Yard in the bag, the thread shows its length in Blocks | – | 5 |
| **Pocket instruments** | Twelve of them, see section 4, third tree | – | 4 to 7 |

## 3. Armour

### One coat, four brow plates

Until now each stage had a set for one Class. From now on **a stage has one coat and one pair of boots, and four brow plates, one for each Class.** The brow plate decides the rule. So every Class has a set at every stage, and we draw 4 brow plates and not 4 whole figures. The six sets we have keep their names and rules; the sheet's Class is now the first of four.

**Armour of each piece** (the sum is the table in the weapons sheet):

| Stage | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Brow plate | 1 | 3 | 6 | 9 | 15 | 21 | 25 | 30 |
| Coat | 2 | 4 | 8 | 12 | 20 | 28 | 35 | 40 |
| Boots | 1 | 3 | 6 | 9 | 15 | 21 | 25 | 30 |
| **All** | 4 | 10 | 20 | 30 | 50 | 70 | 85 | 100 |

### The rules, with all three pieces

**Bold** is what we have already. Nothing here is "more damage" and nothing else.

| Stage, set | Steel | Shot | Spark | Flock |
|---|---|---|---|---|
| **1 Tin Pot** (any Class): the first hit after 20 quiet seconds costs you half, with a loud *bonk* | | | | |
| **2 Lamplighter** (**any**: near a light you placed, a heal costs 2 Light) | After a heal, your next blow lets go a ring of light: half damage, 3 Blocks | A shot that flies through your lamp's light carries a spark on and lights where it lands for 5 s | In your lamp's light every fifth free cast gives 1 Light | In your lamp's light, helpers strike a tenth more often |
| **3 Boiler Suit** | **Your down-hit bounces higher, with a ring of steam that pushes small Mobs** | Stand still for a second and pressure builds: the next shot goes through one Mob more and pushes you back | A Big Spark leaves a cloud of steam for 3 s. Small thrown things get lost in it | A helper you call back whistles, and Mobs near it look at it for 2 s, not at you |
| **4 Kitemaker** | Each hit in the air lifts you by half a Block, three times in a jump | **Shooting in the air holds you up for a moment, once in a jump** | In the air you hang still for as long as a cast takes, once in a jump | Helpers fly at your side as soon as you leave the ground. None stays behind |
| **5 Glassblower** | A Clean Hit leaves a pane of glass behind you for 3 s. It stops one thrown thing | Every fourth shot is a marble. Shoot the marble, and it bursts into five | **Each Big Spark leaves a glass bead. A friend who touches it gets 1 Light** | A helper that is beaten breaks into pieces and stands up again at once, once in 10 s |
| **6 Toymaker** | Ten hits tighten your spring. Then your next dash goes through small Mobs and hits them | Dash, and a tin copy of you stays for 2 s and fires your last shot again | On a thread or in the air, a Big Spark jumps on to a second target | **One more helper key; helpers ride on your thread when you swing** |
| **7 Two Halves** (**any**: tethered to a friend, both have the better Armour; on a hook, the first hit pushes you less) | Hit something from the left and then from the right within 1 s, and the second counts as a Clean Hit | A shot that ends in a wall sends half of itself back to you, through whoever is between | Pass or spend 3 Light, and one comes back 3 s later | When a helper hits, the one furthest from it hits too, for a fifth |
| **8 The Quarters** | Your fourth blow rings, and within 3 Blocks of what you hit you lose a fifth less | A shot does 1% more for each Block it flew, up to 20 | Full Light turns over: each Light too many becomes a small moon, up to 3, that hits what comes near | Two more helper keys, and all helpers strike together on every second beat |

### What the new pieces are made of

Coats and boots stay as they are, with 10 of the stage's metal each. **Every new brow plate: 10 of the stage's metal and the material below.**

| Stage | Steel | Shot | Spark | Flock | Step |
|---|---|---|---|---|---|
| 1 | Tin Pot: brow plate 6 Scrap, coat 10 Scrap and 2 felt, boots 6 Scrap | | | | 5 |
| 2 | 10 snipper iron | 10 lead pipes | 10 candle wax | 10 buttons | 5 |
| 3 | as it is | 10 springs | 40 lamp oil | 10 stamps | 5 |
| 4 | 40 riveted plates | as it is | 10 water pearls | 10 wheel parts | 5 |
| 5 | 10 magnet iron | 10 long strings | as it is | 10 kite cloth | 7 |
| 6 | 40 tight springs | 10 storm cloth | 10 vane feathers | as it is | 7 |
| 7 | 60 white slag | 10 grease paint | 10 pale springs | 10 pale springs, 2 music boxes | 8 |
| 8 | 6 steel quarters | 6 shot quarters | 6 spark quarters | 6 flock quarters | 8 |

The Quarters' coat: 10 dawn metal, 8 quarters of any kind. Boots: 10 dawn metal, 6 of any kind. Made at the Night Desk.

### Set powers, on a key

From stage 3 a full set has a **power**: one press, the same for all four brow plates, because it sits in the coat. **Key: C. Controller: press the right stick with a weapon in hand** (with a tool in hand it is build mode). The UI/UX Designer has the last word. A small dial at your health shows when it is ready. None hurts a boss, none stops a boss's hit.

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
| **Cellar set** (digging) | dig 5% faster | Your circle of light is half as wide again, ore within 8 Blocks glints | **Lamp Up:** for 10 s you see the ground on your whole screen as if it were glass | from stage 2: 8 metal and 10 felt; 10 snipper iron; 10 lead pipes | 5 |
| **Pier set** (fishing) | +5 fishing number | Two lines at once | **Quiet Now:** the next bite comes at once | 8 metal and 10 thread wax; 20 siltweed; 10 riveted plates | 5 |
| **Scaffold set** (building) | place 10% faster | Reach +2, and in build mode you do not walk off an edge | **Bring Ladders:** a stair of platforms unfolds in front of you, 8 long, from your bag | 8 metal and 20 timber; 10 Rope shots; 10 buttons | 5 |
| **Garden set** (growing, animals) | plants near you grow a tenth faster | A ripe plant you touch is cut and planted again | **Sunny Side:** the row in front of you ripens without Light, once a day | 8 metal and 10 rootfruit; 10 seeds; 4 living wood | 7 |

"8 metal" is the metal of the stage in which you make it.

### Dash by double tap

**A choice, off at first:** *"Dash by tapping twice"*. Two presses of the same direction within 0.25 s dash that way; up and down only in the air. It is the same dash with the same rest. The dash key goes on working, and still dashes where you point.

**Test:** with the choice off, two taps in 0.1 s never dash.

## 4. Accessories, riding, carts

### Slots: three to seven

| Slot | Opens with | Step |
|---|---|---|
| 1 to 3 | from the start | 3 |
| 4 | **The evil's boss** (The Last Bite or The Raw Nerve) | 3 |
| 5 | **The Long Herd**, with the Turning Point | 6 |
| 6 | **Late Bloomer** | 7 |
| 7 | **The Keeper** | 8 |

- **In a Hard World** the 6th opens already with the first of the three Works, **in Very Hard** the 7th with House Rules. So harder play is rewarded earlier, and nobody is shut out.
- **At most two of one kind** stays. Kinds: moving, thread, light, safety, finding, and new **trade** (for a Class or a kind of work).
- A joined Accessory counts once, as the kind of its first part.

### Joining in several steps

**The rule "only once" ends.** The Clock Bench joins two simple Accessories for bars, without coins; Tam does the same for coins, without a bench. **Tam's Joining Bench** (step 5; 12 timber, 6 cogs, 2 cold iron, sold by Tam) joins anything with anything **that stands in a tree below**, up to four steps, and any two simple ones that are not in a tree.

- A joined thing does **all** that its parts did. The same number from two parts counts once, the larger.
- **What a join costs.** "Bars" and coins are those of the furthest stage among the parts:

| Where | What it joins | Bars | Coins |
|---|---|---|---|
| **Clock Bench** | Two simple Accessories | 4 | none |
| **Tam, by hand** | Two simple Accessories | none | 40 Mobs' worth: 160, 240, 360, 520, 760, 1,120, 1,600, 2,320 from stage 1 to 8 |
| **Joining Bench** | Everything in a tree, three or four parts at once too, and any two simple ones | 4 for each join | 10 Mobs' worth for each simple Accessory that is new in this join: 40, 60, 90, 130, 190, 280, 400, 580 |

- **Two Tunings, one place:** the first thing's Tuning counts, so you choose by which one you put in first. The other's comes back when they are taken apart.
- Undo water takes the last join apart: the parts and the bars come back, **not the coins.**
- For the Programmer: a thing with a list of parts. No joined thing has code of its own, except the last of each tree.

**The tree of moving: Anywhere Shoes**

| Step | Name | From | New in it |
|---|---|---|---|
| 1 | **Street Shoes** | *Running Start* + *Porter's Grips* | Run at 12 also on ice |
| 1 | **Rain Shoes** | *Duckboards* (you walk on water and wax for 4 s, then you sink slowly) + *Oven Soles* (hot Blocks do nothing, and molten brass burns only after 2 s) | – |
| 2 | **All-Weather Shoes** | Street Shoes + Rain Shoes | Running, you never sink in |
| 3 | **Anywhere Shoes** | All-Weather Shoes + *Second Step* | Your paper steps last 6 s, and your running speed counts on them |

**The tree of staying alive: Good House.** Until now nothing made anybody immune to all seven effects, for good reason. Now it is the end of a long search.

| Step | Name | From | New in it |
|---|---|---|---|
| 0 | seven small things, each against one effect | *Oven Mitts* (Burning), *Newspaper Hat* (Wet), *Winter Coat* (Cold), *Butter Dish* (Stuck), *Chalk Bag* (Slipping), *Good Match* (Faint), *Door Hook* (Open) | That effect does nothing to you |
| 1 | **Rainy Day** | Newspaper Hat + Winter Coat | – |
| 1 | **Kitchen Drawer** | Oven Mitts + Butter Dish | – |
| 1 | **Front Door** | Good Match + Door Hook + Chalk Bag | – |
| 2 | **Weather House** | Rainy Day + Kitchen Drawer + Front Door | All seven. **From a boss, half as long instead of nothing** |
| 3 | **Good House** | Weather House + *Soft Collar* | A heavy hit pushes you half as far, and after it you give friends within 4 Blocks your protection for 3 s |

**The tree of knowing: The Good Watch.** Its parts are pocket instruments, which take no slot. Up to three can be shown; a joined one counts as one. So whoever builds the tree sees everything.

| Trio | Instruments | Joined |
|---|---|---|
| When | *Hour hand* (time), *Moon Glass* (the dial's face), *Small Vane* (wind, weather) | **Almanac** |
| Where | *Plumb line* (depth), *Compass Pin* (left and right of the start), *Ribbon gauge* (speed) | **Street Plan** |
| Who | *Chalk Marks* (this Mob, beaten), *Head Count* (Mobs near), *Peep Glass* (a rare Mob or golden animal near) | **Guest List** |
| What | *Float Bell* (fishing number), *Damage Dial* (damage a second), *Ore Whistle* (the best ore within [a screen](world.md#what-a-screen-is-in-blocks)) | **Toolbox Lid** |

**Where the twelve come from:** eleven are made at the Workbench, two metals and one small thing each, so you can have most of them long before the tree ([recipes](crafting-and-home.md#6-everything-else-you-can-make)): the first nine in step 4, together with the lines that show them (*Hour hand, Plumb line, Compass Pin, Ribbon gauge, Chalk Marks, Moon Glass, Small Vane, Head Count, Damage Dial*), *Float Bell* 5, *Ore Whistle* 6. The *Peep Glass* is the notebook's prize for 40%.

| Step | Name | From | New in it |
|---|---|---|---|
| 1 | the four above | each its three | – |
| 2 | **The Good Watch** | all four + *Latchkey* | Press it: home to your bed. No slot, and you can press it from the bag |
| 3 | **The Everywhere Watch** | dip The Good Watch in undo water after The Keeper | A dial to choose from: your bed, the start, both shores of the Wave's Foot, the edge of the Low Fires, the last place where you fell |

**The tree of building: Master Thimble** (step 7, by the Game Designer, 2026-12-24)

| Step | Name | From | New in it |
|---|---|---|---|
| 0 | *Long Sleeve* | Clock Bench, step 6: 6 singing nickel, 6 felt, 4 springs | Dig and place 2 Blocks further |
| 0 | *Quick Thimble* | Clock Bench, step 6: 6 singing nickel, 6 cogs, 4 buttons | Place half as fast again |
| 0 | *Thread spectacles* · *Finding glass* | Clock Bench, step 5 · in the mist, step 5 | You see threads · you see unseen Blocks |
| 0 | *Paint Thumb* | Smudge, 40 Mobs' worth | Your brush takes the colour of the Block you point at |
| 1 | **Long Thimble** | *Long Sleeve* + *Quick Thimble* | – |
| 1 | **Both Glasses** | *Thread spectacles* + *Finding glass* | – |
| 2 | **Master Thimble** | Long Thimble + Both Glasses + *Paint Thumb* | Reach +4 in place of +2, and placing is twice as fast |

All of it is of the kind trade. *Second Wrist* is not in it: digging stays under its [cap](#pick-or-drill).

You reach only what you have been to, never while a boss is awake or something has just hit you, and it takes 3 s. That is a fourth way to travel, on purpose at the very end.

### New simple Accessories

Those that the trees need, and one for every job that nobody did yet.

| Accessory | Kind | What it does | From | Step |
|---|---|---|---|---|
| *Duckboards* | moving | above | Silt Rises trunks, 1 in 25 | 5 |
| *Oven Soles* | moving | above | Furnace Cook, 1 in 25 | 8 |
| *Oven Mitts, Newspaper Hat, Butter Dish, Chalk Bag, Good Match, Door Hook* | safety | above | The Mob that gives you the effect, 1 in 50 ([which one](#who-carries-the-things-that-stop-an-effect)). *Winter Coat*: Between the Wings, or Frost Porter 1 in 100 | 6, 7 |
| *Class Pins*, four | trade | 8% more damage with your Class, and its Tether move is ready a third sooner | Long Patience: each player chooses one. The others by undo water | 6 |
| *Full Row* | trade | All four Pins joined: 8% for whatever you hold | Joining Bench | 8 |
| *Second Wrist* | trade | Dig and place 15% faster | Locked chests of the Deep Halls | 5 |
| *Night Light* | light | Drinks a Light potion by itself when you want a Big Spark and have too little | 3 Light potions, 4 singing nickel | 6 |
| *Third Step* | moving | A second paper step in the same jump, 1.5 high | Late Bloomer's hall, in the crown | 7 |
| **Paper Stairs** | moving | *Second Step* + *Third Step* joined: 2.5, then 1.5 | Joining Bench | 7 |
| *Midair Pause* | moving | Hold down and jump in the air: you hang still, up to 1.5 s | Every Moth Loft, 1 in 8, certain at the 16th | 7 |
| *Bent Farthing, Soot Feather* | finding | section 1 | – | 5, 7 |
| *Tackle Tin, Float Cap* | trade | Fishing number +8, +7. Joined: +15 | Bob's 4th Quest, Bob's 8th | 5 |
| *Gentle hands* | trade | Your swings and shots never hurt a small animal | Nibble, once your notebook has 10 kinds of them, 40 Mobs' worth | 5 |
| *Long Sleeve, Quick Thimble, Thread spectacles, Finding glass, Paint Thumb* | trade | in the tree of building, above | there | 5, 6 |
| *Spirit Level* | moving | Walk or run off an edge, and a platform 3 wide stays under you for 1 s. It counts as ground: a full jump, and the dash is ready again. Hold down to fall through. Once, until you touch real ground or a thread | [The Inspection](more-bosses-and-events.md#the-inspection), 1 in 4, certain at the 8th | 8 |
| *Brass-proof wrap* | thread | Your thread does not burn: you can fish in molten brass | 20 white slag, 6 felt, 2 clock silver; Bob | 8 |

#### Who carries the things that stop an effect

By the Game Designer, 2026-12-24. **Beside** the Mob's own special thing and rolled by itself: 1 in 50, with Luck, certain at the 100th. Each count goes with you. The small Biomes' chests are the second road.

| Thing | Stops | Mob | Why this one |
|---|---|---|---|
| *Oven Mitts* | Burning | Cook of the Toy March | Its soup burns. A march has 15 of them, and a tin drum calls one whenever you like |
| *Newspaper Hat* | Wet | Downpipe, after the Turning Point | Its new move leaves a puddle |
| *Butter Dish* | Stuck | Wax Dipper | Its wax |
| *Chalk Bag* | Slipping | Salt Rake | The line it draws |
| *Good Match* | Faint | Ink Blot | It drinks your flame |
| *Door Hook* | Open | Strongbox Walker, after the Turning Point | Its new move: when its door flies open, so does yours |

### Wings

[Decision 26](../decisions.md) stands: **no wings that lift you for ever.** But lift for a moment is a kind of its own, so it comes, and the thread pays for it.

| Wings | Climb, at most | Then | From | Step |
|---|---|---|---|---|
| **Kite Wings** | 4 Blocks | like the Glider: sink 3 a second, forward 11 | Glider + 10 storm cloth + 10 tight springs | 7 |
| **Works Wings** | 7 | the same, forward 12 | 10 clock silver, 4 of each Works part | 8 |
| **Moth Wings** | 7, and you may stop in the middle and go on | the same | Shall We?, 1 in 10, certain at the 20th | 8 |
| **Quarter Wings** | 10 | the same, forward 13 | 10 quarters of any kind, 8 dawn metal | 8 |

- **Press:** hold jump in the air. First the climb, 8 Blocks a second, then the glide.
- **They fill only on ground (after 1 second) or on a thread (at once).** So with wings a thread is worth more than before.
- **Kind:** moving. Never with Glider or Folding Wings, which use the same press.
- **Not in reach of a sum:** Paper Stairs and wings may be worn together. The highest anybody gets from standing ground is 3.5 (jump) + 2.5 + 1.5 + 10 = 17.5 Blocks. **No place may count on 17 Blocks being out of reach once step 8 is there.**
- Endless flying exists: "Fly" in Free Build.

### Something to ride

One place, key V. Carts have [their own](#your-own-cart). Blade yes, healing on foot, folded away when a boss wakes (except where a boss is made for it: Once Around). **Dismount with the thread, and you keep the speed.** One for every job first:

| To ride | Job | What it does | From | Step |
|---|---|---|---|---|
| **Folding Wheel** | first, ground | as it is | Stilt Wheel | 5 |
| **Bath on Feet** | bottom of water | Walks 7 a second along the bottom, up steps of 1 Block, jumps 3.5. Air inside for as long as you sit in it | Your own bath gets feet: 1 bath, 6 riveted plates, 4 springs, at the Clock Bench | 5 |
| **Tin Hare** | jumping | Three jumps one after the other, each higher: 4, 6, 9 Blocks. Miss the beat, and begin again | Cart Race, 1 in 10 | 5 |
| **Milk Float** | for all four | Slow (7 a second), four seats, a lamp in front, and it clinks | Peg, a great work | 5 |
| **Paddle Duck** | on water | 16 a second on water and wax, dives for 3 s, then pops up 5 Blocks into the air | Bob's 20th Quest | 6 |
| **Runaway Broom** | fast, ground | 18 a second, sweeps small things up into your bag, turns badly | The Fair, one of the prizes of the middle shelf: 1,200 points | 8 |
| **Carousel Swan** | gliding | Runs 12, glides up to 40 Blocks at 14 ([numbers](more-bosses-and-events.md#once-around--stage-6-early--optional--5000-health--step-7--cost-middle)) | Once Around | 7 |
| **Newspaper Heron** | flying | 4 s up and down as you like, 10 a second, then it glides: sinks 3 a second. Full again after 1 s on the ground | Folded from 20 paper wings, 8 kite cloth, 4 stamps, at the Sewing Table | 7 |
| **Paper Airship** | flying, late | 12 s, 10 a second, two seats. Fills on the ground in 3 s | The Inspection, 1 in 20 | 8 |
| **The Burrower** | digging | A drill car: 4 high, 6 Blocks a second through all up to hardness 8, everything goes into your bag. Loud. Not in Bases, not in boss places | Works pick, 10 thunder tin, 6 talking wire, 8 dawn metal | 8 |
| **Six walking trophies** | to show off | Look like a small boss (the camera on three legs, the lift, the carousel, the piano, the bud, the little sun), ride like the Folding Wheel | That boss in Very Hard, surely | 8 |

### Changing shape

Uses the slot and key of riding. You **are** it. No weapon, no heal, warnings and harm as always; a hit that costs you a flame turns you back.

| Shape | Size | What it can | From | Step |
|---|---|---|---|---|
| **Button** | 0.4 | Rolls: 9 on the flat, up to 20 downhill, bounces, **fits through gaps half a Block high** | Button Thief, 1 in 100 | 5 |
| **Minnow** | 0.4 | Swims 14 a second, breathes water, flops on land | The Little Minute, instead of its trophy, 1 in 10 | 6 |
| **Paper Moth** | 0.4 | Flutters: 5 a second, up too, for 6 s, then it must sit down, on a wall if need be | Moth Lamp in the Dim, 1 in 200 | 7 |

You turn back only where there is room for you (one free Spot); if there is none, a soft *no*. A half-high gap never leads to anything that you need.

### Carts and rails

| Thing | What it does | Step |
|---|---|---|
| **Cart** | As it is: 18 a second. Two can be hooked by the thread | 5 |
| **Padded Cart** | Pushes Mobs off the rails and hits them with your weapon's damage. 1 cart, 6 felt, 4 springs; or Click, 25 Mobs' worth | 5 |
| **Express Cart** | 22 a second. 1 cart, 10 thunder tin | 7 |
| **Grease Book** | Read once: every cart you sit in is as fast as an Express Cart, for good. Click sells it after the three Works, 60 Mobs' worth: 1,680 coins | 7 |
| **Rails** | plain; **turn-back** (sends you back); **station** (stops, press to go on); **push** (pushes to full speed); **switch** (by wire, or lean with up and down). For two: 2 plain rails and **1 spring** (turn-back), **1 cog** (station), **2 springs and 1 cold iron** (push). A switch: 2 plain rails, 2 cogs, 1 cold iron. All at the Clock Bench; Click sells them too ([prices](crafting-and-home.md#who-sells-what-steps-5-to-8)) | 5, switch 7 |
| **Off the end** | You fly on as you came, cart and all, and land on the next rail if one is there, up to 12 Blocks | 5 |

## 5. Potions, flasks, Lines, and weapons of new kinds

### How many at once

"Two potions" was too few for all that comes now, and "as many as you like" is a wall of small pictures. So **five shelves:**

| Shelf | How many work at once | What stands on it |
|---|---|---|
| **Fight** | 2 | marked F below |
| **Work** | 2 | marked W below |
| **Luck** | 1 | the Luck potion |
| **Dish** | 1 | the dishes, as they are |
| **Flask** | 1 | the flasks |

A third Fight potion pushes out the older one, and the game says so first. Healing potions, Light potions and those that work at once stand on no shelf. Falling ends none. A World setting, "Full Shelves", allows 4 and 4. At most **8 small pictures** are shown, those that end first; the rest is on the Gear page.

### Potions

Those we have: Steady, Heat, Taut are **F**. Miner's, Glow, Air, Calm, Loud, Bite are **W**. Time and Rest stand on no shelf. All new ones: 2 glass, gives 2, lasts 5 minutes, unless it says otherwise.

| Potion | Shelf | What it does | Made from | Step |
|---|---|---|---|---|
| **Thick Coat** | F | Armour + 5 + a tenth of yours | 2 lampcaps, 1 riveted plate | 5 |
| **Full Lamp** | F | Full health a fifth larger. When it ends you lose only what is above | 3 lampcaps, 1 silt pearl | 5 |
| **Strong Hand** | F | 8% more damage | 2 siltweed, 1 spring | 5 |
| **Good Ear** | F | A Clean Hit does three quarters more, not half | 1 glowbud, 1 cog | 5 |
| **Slow Embers** | F | After 5 s without being hurt: 1% health every 2 s, up to half | 3 glowbuds, 1 water pearl | 5 |
| **Quick Feet** | F | Run, swing (blades) and shoot (Shot) a tenth faster | 2 glowbuds, 1 spring | 5 |
| **Prickly** | F | Whoever touches you gets half of what it did | 2 snipper iron, 1 button | 5 |
| **Company** | F | One more helper key | 1 music box, 2 lampcaps | 5 |
| **Long Light** | F | Big Sparks cost 2 instead of 3, and never less. Heals still 3 | 2 gale poppies, 1 lamp oil | 7 |
| **Thin Smoke** | F | Mobs see you half as far | 1 patina or Hush dust, 2 siltweed | 5 |
| **Finder's** | W | Chests, pots, ore and spare flames within 20 Blocks glint through walls; those off the picture as a glint [on its edge](world.md#what-a-screen-is-in-blocks) | 2 glowbuds, 1 gem | 5 |
| **Good Eyes** | W | Traps and their triggers show a bright edge within 20 Blocks | 1 glowbud, 1 moth thread | 5 |
| **Builder's** | W | Place a quarter faster, reach +1 | 1 lampcap, 1 brick, 1 thread wax | 5 |
| **Feather** | W | Fall half as fast; hold down to fall as usual | 1 paper wing, 1 gale poppy | 7 |
| **Dry Socks** | W | Walk on water and wax | 1 water pearl, 1 siltweed | 5 |
| **Box Tide** | W | Drowned boxes come a third sooner | 1 riveted plate, 1 fishing bait, 1 siltweed | 6 |
| **Upside** | W | **You fall up.** Down and jump on solid ground turns it round and back. Lasts 2 minutes | 1 undo water, 2 gale poppies | 8 |
| **Light potion** | – | 4 Light at once, then none for 45 s | 2 glowbuds, 1 lamp oil | 5 |
| **Rest potion, strong** | – | 40% instead of 30, same wait. From stage 6 | 2 rootfruit, 1 gale poppy | 7 |
| **Home potion** | – | To your bed, after 1 s. Not while a boss is awake | 1 lampcap, 1 stamp | 5 |
| **Anywhere potion** | – | To a random safe place of this World. Nobody knows | 1 stamp, 1 patina or Hush dust | 5 |
| **Luck potion,** small, middle, large | Luck | +10 for 5 min, +20 for 10, +30 for 15 | 1 water pearl and 1 glowbud; + 1 gem; + 1 golden animal | 5 |

**Test:** five shelves full at once: nothing pushes out anything from another shelf. Time potion doubles the rest time of all four others once, not twice.

### Flasks, for Steel and Flock

Shot has special shots, Spark has Light. **A flask coats your blade, your baton and your Line** for 20 minutes: **every third hit** has the effect (one of the seven we have). Falling does not end it. Bench: the **Dipping Tray** (Workbench: 6 glass, 6 cold iron, 1 bucket; step 5). All from 2 glass and give 2.

| Flask | Effect | Made from |
|---|---|---|
| **Lamp Fire** | Burning | 2 lamp oil, 1 glowbud |
| **Deep Frost** (step 6) | Cold | 1 Ice Block, 1 frost mint |
| **Hot Wax** | Stuck | 3 candle wax |
| **Slippery** | Slipping | 1 oil |
| **Rust** | Open | 2 patina, or 2 Hush dust |
| **Puddle** | Wet | 1 lead pipe, 1 siltweed |
| **Jingle** | Mobs drop a fifth more coins | 2 buttons, 1 claim ticket |
| **Paper Snow** | A cloud of small paper bits. Everybody should have it once | 1 paper wing, 1 felt |

### Lines: whips that mark

A **Line** is a Flock weapon in place of the baton: something long and soft that hits everything in a flat arc, 5 to 9 Blocks long. **Whatever its tip touched last is marked for 4 seconds:** all your helpers go there, and **each helper's hit on it does more.** You may change between two Lines, and **two different marks may be on one target**, no more, and together they give at most 25%. What the Fuse gives back counts as its mark.

**Numbers:** a Line uses the baton share (70% of the Class damage per second, so Long Sting hits twice for 15 in stage 2), at 0.12 s start, 0.10 hit, 0.28 rest. The second target gets 70%, the third 50%, each further one 30%. "+15%" below means of the helper's own hit.

| # | Line | Stage | Mark | Its trick | From | Step |
|---|---|---|---|---|---|---|
| 1 | **Washing Cord** | 2 | +15% | None. The first one, wet, and it cracks nicely | 2 moth thread, 4 timber | 5 |
| 2 | **Skipping Rope** | 3 | +10% | Swing on the beat, and helpers strike 4% faster with each, up to 3 times | Cart Race, 1 in 10 | 5 |
| 3 | **String of Lamps** | 3 | +10% | The marked one shines, even through walls, and is Burning | 6 paper lanterns, 8 cold iron | 5 |
| 4 | **Bell Rope** | 4 | +12% | Every helper's hit on it rings: the nearest other Mob gets a third of it | Old Hush in Hard, or 10 bell bronze, 6 blue copper | 5 |
| 5 | **Float and Line** | 5 | +15% | The tip pulls small Mobs to your nearest helper | Bob's 10th Quest | 6 |
| 6 | **Kite Tail** | 5 | +12% | In the air it is twice as long. A marked small Mob floats up 2 Blocks | Kite Warden, 1 in 25 | 7 |
| 7 | **Cold Chain** | 6 | +15% | Cold; on a Wet one, frozen | Special Delivery | 6 |
| 8 | **Tape Measure** | 7 | +5% to +25% | The further away the tip hit, the higher the mark | Tape Men, 1 in 25 | 8 |
| 9 | **Fuse** | 7 | – | The mark burns down for 4 s and gives back 20% of all that helpers did in that time, in one *bang* | Give and Take | 8 |
| 10 | **Talking Cord** | 7 | +15% | Marks two at once; helpers' hits on one also count, for half, on the other | Wrong Number | 7 |
| 11 | **Curtain Rope** | 8 | +20% | Every tenth blow drops a curtain: marked Mobs do not see you for 2 s | Cue's last shelf | 8 |
| 12 | **The Long Hand** | 8 | +25% | Goes right round you like the hand of a clock, and helpers strike as it passes | 10 flock quarters, 6 dawn metal | 8 |
| 13 | **Long Sting** | 2 | +15% | 6 long, in an arc over your head, so it also hits what stands behind a Mob. The tip leaves its sting in: when the marked one falls, the mark jumps to the next Mob within 4 | 8 bones, 4 striped skin | 2 |

**A boss** can be marked like everybody else. **Test:** 3 helpers with 20 damage on a target with marks +15% and +10%: each hit 25. A third Line pushes out the older mark.

**Also for Flock, a rule for all:** when you get up or wake at a lamp, **your helpers are there again by themselves**, as they were set.

### Weapons of kinds that we left out

The weapons sheet left some out because others have them. The kind comes; the thing is ours. Each gets its full section in its step. Damage by Class and stage, as always; [the numbers](weapons-by-step.md#5-the-numbers) stand with all the others.

| Kind | Ours | Class, stage | What you see, and its trick | From | Step |
|---|---|---|---|---|---|
| Ball on a chain | **Plumb Bob** | Steel, 3 | A builder's lead on a cord. Hold, and it goes round you; let go, and it flies. **If the cord meets a hook or a post, it goes round that instead**, for 5 s | 8 cold iron, 3 lead pipes, 1 thread wax | 5 |
| Yo-yo | **Buzz Button** | Steel, 2 | The old toy: a button on two threads. It hums at the place you point to, at most 7 Blocks away, for 4 s. Pull on the beat, and it hums on without end | 12 buttons, 2 moth thread | 5 |
| Comes back to you | **Coat Hanger** | Steel, 2 | Thrown, returns. Catch it **in the air**, and the next throw has two. Up to four | Lost Property, or 10 Scrap, 10 felt | 5 |
| Short stabbing blade | **Letter Opener** | Steel, 1 | Quick stabs in eight directions. **The only blade you can use while a thread pulls you**, and it opens the bag of the Mob: a second material 1 in 5 | Dot's third Quest | 5 |
| Repeater | **Coffee Grinder** | Shot, 5 | Turn the handle: the longer you hold, the faster, up to 9 a second, and the wider. Let go, and it goes on for a second by itself | 8 singing nickel, 6 cogs, 6 timber | 6 |
| Flame thrower | **Stove Pipe** | Shot, 6 | A broad warm flame, 7 Blocks, Burning. **It eats lamp oil:** 1 for 5 s | 10 thunder tin, 10 lead pipes, 4 oil | 7 |
| Shoots money | **Small Change** | Shot, 4 | Shoots coins. The dearer the coin (you set it: 1, 5, 25 Mobs' worth for 100 shots), the harder: 90, 110, 130% | Sold by a travelling seller | 5 |
| Rockets | **Bottle Rocket** | Shot, 4 | Shoots any Popper, with its temper. A quiet one leaves the ground whole | 8 blue copper, 6 glass, 2 Big Poppers | 5 |
| Darts | **Drinking Straw** | Shot, 1 | Shoots seeds, any; nearly without sound. **Special shots last twice as long in it** | 1 lead pipe, 4 siltweed | 5 |
| Gem staves | **Gem Lamps,** four | Spark, 2 and 3 | A lamp glass with a gem. Round: flies straight and far. Drop: bounces twice. Star: goes through three. Square: slow and large | 8 brass or cold iron, 4 gems, 1 glass | 5 |
| A turret on your back | **Back Stove** | Flock, 3 | A little stove on your back that puffs fire at whoever comes near. **Put it down, and it stays as a stove:** wider, stronger, and you are quicker without it | Shelf one of Cue, or 10 cold iron, 1 Stove | 5 |

**The best of them, made with "an hour",** are in section 7.

### The nine placed helpers

Furniture that helps. **Two kinds: those that work while you are near** (within 25 Blocks, the same one counts once) and **those you touch** (E, lasts 10 minutes, falling does not end it). They need no shelf. They work in a boss's place if you had put them there before, and break like any Block.

| # | Thing | Kind | What it does | Made from | Step |
|---|---|---|---|---|---|
| 1 | **Street Fire** | near | 1% health every 4 s. Not within 5 s after a hit | 6 timber, 2 Scrap, 1 lamp oil | 5 |
| 2 | **Lit Window** (hangs) | near | A heal gives a tenth more | 4 glass, 1 lamp, 4 glowbuds | 5 |
| 3 | **Umbrella Stand** | near | 5% more Armour, at least 2 | 4 cold iron, 1 claim ticket | 5 |
| 4 | **Sharp Wheel** | touch | Steel and Lines: every tenth hit counts as a Clean Hit | 20 stone, 4 cold iron | 5 |
| 5 | **Button Tin** | touch | 1 special shot in 5 is not used up, and every tenth shot that hits counts as a Clean Hit | 10 buttons, 4 cold iron | 5 |
| 6 | **Reading Lamp** | touch | Every third Big Spark costs 1 Light less, but never less than 2 | 4 blue copper, 2 gems, 1 lamp | 5 |
| 7 | **Roll Call** (a board with hooks) | touch | One more helper key | 8 timber, 4 cogs, 2 stamps | 5 |
| 8 | **Stage Plan** | touch | One more thing that stays in one place (box, tower, stove, prop) | Cue, first shelf | 5 |
| 9 | **Street Fountain** | near (3 Blocks) | Stand in it: 3% health a second, until you are full. Then dry for you until the next Bright | 40 stone, 8 water pearls, 10 blue copper | 5 |
| + | **Cake** | touch | 2 minutes: run and dig a fifth faster. 12 slices | 6 glowbuds, 4 lampcaps, 1 silt pearl | 5 |
| + | **Sun Pot** | near | A quarter fewer Mobs, and you run 5% faster | 1 planter, 3 glowbuds | 5 |

**Helper keys, all in one place:** 1 at the start, 1 found in stage 3, 1 in stage 5, and + 1 or + 2 (set), + 1 (Company), + 1 (Roll Call). **Cut to 6 for each player**, and to 8 in On the Hour. **Each further helper adds a tenth of one helper's strength to all together**, shared evenly: more hands, a little more strength ([balance](balance.md)). The weapons sheet planned four. Four players with six each is 24 helpers for the Host: measure that before step 7, and lower the cut if it is too much.

## 6. Undo water

It hangs in the air like a mirror, and **what it touches goes back.** Taking a thing apart stands in the [liquids sheet](liquids.md). Everything here happens only after a yes: hold the thing in your hand, touch the water, read what will come of it, hold E. Nothing changes by falling in. All of it step 8, unless a line says otherwise.

### Swapping round

**One for one, in a circle.** Whoever has the first gets the second, and so on, and after the last the first again. No loss, as often as you like, and the Tuning stays. So a double find is never useless.

| Circle | In this order |
|---|---|
| Buttons | Stopped Button → Loose Button (Pling does that too) |
| Class Pins | Steel → Shot → Spark → Flock |
| Against effects | Oven Mitts → Newspaper Hat → Winter Coat → Butter Dish → Chalk Bag → Good Match → Door Hook |
| Luck | Bent Farthing → Soot Feather |
| Instruments | the three of each trio |
| Gem Lamps | round → drop → star → square |
| Quarters | steel → shot → spark → flock |
| Evil boss pieces | silver plate → lift cable |
| Finds of one small Biome, of one Rarity | in the order of the notebook |

**Never in a circle:** boss weapons, keys, quest things, anything made with an hour.

### Down, not up

One bar of a metal becomes one bar of the metal **before** it (dawn metal → clock silver → thunder tin → …→ brass → Scrap). Never up: the lock of each stage stays shut.

### Walls that call

A back wall dipped in undo water (10 at a time) becomes an **old wall**: the same picture, a little paler. **In front of it Mobs may appear, even in a room, even near a lamp,** by the rules of the Biome that counts there. For hunting grounds. A room with one does not count for Residents, and its door says why. **Libraries' and Works' own walls** can be taken so and built up at home, with the Mobs that belong to them.

### Seven upgrades for good

**You dip something you could have used, and use what comes out.** Each once for each character. The Gear page shows seven small empty rings from the first one on.

| # | Dip this | Get this | For good |
|---|---|---|---|
| 1 | a spare flame | **Second Ember** | A heal goes a tenth faster |
| 2 | a spare wick | **Long Wick** | Every twelfth hit gives 1 Light more |
| 3 | 5 water pearls | **Pearl Button** | Armour + 4 |
| 4 | a golden root (1 rootfruit in 50, with Luck) | **Sugar Root** | Dig and place 5% faster (inside the sum of section 2, and its cut) |
| 5 | a golden snail | **Glass Snail** | Fishing number + 3 |
| 6 | 7 gems | **Glass Marble** | Luck + 5 |
| 7 | an index card | **Good Customer** | A travelling seller brings you one more thing to choose from |

If you did not know and used up all your spare flames: a World makes one new spare flame at each Falling Hour, once your health is full. So nobody can lock themselves out.

### Residents, visitors, animals

- A Resident who steps in comes out in **the other coat:** the same person, another look, and the same lines ([decision 43](../decisions.md)). No other change. Again, and they are back.
- With the **Splash Can** (2 glass, 4 brass, 1 undo water, never used up) you do it from 8 Blocks away. It works on visitors, pets and statues too, and on friends: they get wet and laugh.
- A small animal becomes a **glass animal**, to put on a shelf. It is alive, it just does not need anything any more.

### Slipping through Blocks

Stand in undo water, touch no thread, **hold down for one second**, and you go back to before the ground was there: you sink **straight down through Blocks**, 12 a second, until there is a free place at least 2 high, and then you stand in it.

| Rule | |
|---|---|
| Not through | boss frames, unopened shells, liquids, the bottom of the World. If one comes first, you turn round and are back in the pool |
| Hurt | Nothing hurts you while you slip, and you cannot do anything |
| Never | while a boss is awake or something hit you within 5 s |
| Online | Your own PC works out the end **before** you start, and asks the Host for it: one request, one answer, no moving through walls step by step. Friends see you go like a drop |
| Digging meanwhile | If the end is no longer free when you arrive, you go on to the next free place |

**Test:** pool, 30 Blocks of stone, a cave 2 high: you stand in the cave after 2.5 s. With a cave 1 high above it: you pass it.

### After The Keeper

| Dip | Get |
|---|---|
| Never-empty bucket (water) | **Never-empty bucket of undo water** (new: the liquids sheet said never. After the ending it spoils nothing) |
| *Change Places* (Spark) | **Without Asking:** it goes to any free Spot you see, and costs nothing for 3 s after a Clean Hit |
| Wind organ | **Wind organ without cartridges** ([living World](living-world.md)) |
| The Good Watch | **The Everywhere Watch**, section 4 |
| Any Quarter pick | the same with reach +4 |

## 7. Vaults, mist, benches, an hour

### Four vaults that travel with you

Each holds 40, belongs to your character and is the same in every World. Nobody else can open them.

| Vault | From | How you reach it | Its own trick | Step |
|---|---|---|---|---|
| **Luggage Ticket** | Lost Property | From the bag, anywhere. A small suitcase comes flying and stands beside you for 30 s | The bundle you lost comes here | 4 |
| **Cold Box** | Special Delivery | Put it down, at home | Fish, food, plants and animals in it stay fresh: they count as nearby for cooking, 40 Blocks | 6 |
| **Costume Trunk** | Cue's second shelf | Put it down | Holds whole saved sets. Change into one from it with one press | 7 |
| **Bag without a Bottom** | the evil's boss (Hold Still or Going Down), 10 of its pieces, 10 blue copper | From the bag | **What no longer fits into your bag goes in here** (switch it off if you like). **Potions, flasks, special shots and instruments work out of it** | 6 |

None opens while a boss is awake, except the Bag for its potions. **New:** using things out of a vault was left out before; it is allowed now, but only for this one, so that there is one place to look.

### Mist recipes

In the mist of a place of remembrance ([living World](living-world.md), section 2) a Clock Bench shows these too. All step 5, if not said otherwise.

| Thing | Made from | What it is |
|---|---|---|
| **Bottled mist** → 5 | 1 glass, standing in it | The material for the rest |
| **Unseen coating** → 30 | 1 bottled mist, 2 silt pearls | The machines sheet needs a source for it |
| **Finding glass** | 5 bottled mist, 4 glass, 4 blue copper | Shows unseen Blocks |
| **Old photograph** | 1 bottled mist, 1 paper wing | A picture of who stands before it, a bit wrong |
| **Pale furniture** (each) | 1 bottled mist, 6 timber | You see through it a little |
| **Soot Feather** | 5 bottled mist, 1 vane feather | −15 Luck, 8% more damage (step 7) |
| **Stopped pocket watch** | 1 bottled mist, 3 cogs | The Long Dim, for half the price |
| **Lantern for the late** | 3 bottled mist, 1 lamp | Memorial lamp that shows the name and the last joke of whoever fell |

### Benches after the six

"Six stations, and that is all" was right for the first Worlds. Later there are four more, and none of them does anything that one of the six did.

| Bench | From | For | Step |
|---|---|---|---|
| **Dipping Tray** | made | Flasks | 5 |
| **Joining Bench** | Tam | Joining in several steps | 5 |
| **Hand press** | Stop Press | Posters, pictures, Shaped Blocks | 7 |
| **Night Desk** | House Rules, 10 black enamel, 20 timber | Everything from quarters and hours | 8 |

**Beside a liquid:** some things are made at a Workbench or Clock Bench with that liquid within 3 Blocks, and it is not used up: water (**planters**, with 2 silt in place of the rubble), wax (**candles**, 4 from 1), molten brass (**brass Blocks**, half the ore). Step 6, brass 8.

### The Night Desk

Each win at a tower gives about 15 quarters of its kind. All of step 8.

**Two halves are an hour** (changed on 2026-12-24): this sheet asked for four, the [boss sheet](more-bosses-and-events.md#visiting-day) for two. The word itself says two. So a weapon with 2 hours needs 4 halves; one Visiting Day gives about 3 (calculated: 60 pairs, 1 in 20, if you get every one).

| Thing | Costs |
|---|---|
| Quarterstaff, Half a Chance, Third Wish, Full House | 10 quarters of its Class, 6 dawn metal |
| The Long Hand (Line) | 10 flock quarters, 6 dawn metal |
| The Quarters: brow plate | 6 of its Class, 10 dawn metal |
| The Quarters: coat, boots | 8 and 6 of any kind, 10 dawn metal each |
| Quarter pick (four looks) | 8 of one kind, 6 dawn metal |
| Quarter Wings | 10 of any kind, 8 dawn metal |
| **A whole hour** | 2 half an hour, by hand; or here 1 half an hour and 2 quarters of different kinds |
| A weapon of the four below | see there |

**Everything for one Class** (weapon, set, pick, wings) costs 48 quarters: a bit more than three towers' worth if you swap in undo water, so after the first round everybody has the best part of a set.

### Made with an hour

**An hour is a whole one that somebody missed.** Every thing with an hour in it is made of weapons you have loved: they go in, with their stage and all, and **undo water gives them back.**

| Weapon | Class | Made from | What it does |
|---|---|---|---|
| **All My Yesterdays** | Steel | 2 hours, any 6 Steel weapons from 6 stages, 10 dawn metal | Each blow is **the blow of one of the weapons you put in**, in turn, grown large and made of light, with what happens as it lands, and they overtake each other. Nothing stays behind (["its one blow"](weapons-and-rarity.md#its-one-blow)). The order is the order in which you put them in. So no two are alike |
| **Second Post** | Shot | 2 hours, any 4 Shot weapons, all 8 kinds of special shot (10 each), 10 dawn metal | Shoots small parcels. Each flies like one of the four and opens as one of the eight. The address is always right: a parcel that misses comes round again, once |
| **Long Exposure** | Spark | 2 hours, any 4 Spark weapons, 10 gems, 10 dawn metal | Hold: for 3 s your way, your thread and your dashes stay in the air as a line of light. Let go, and all that touches the line is hit, in the order in which you drew it. Each Light more makes it a second longer |
| **Family Reunion** | Flock | 2 hours, any 4 Flock weapons, 1 cake, 10 dawn metal | All four kinds of helper at once, on **one** helper key each. Every 30 s they all come together for a photograph: *flash*, and what was in the picture has done its last quick move for 5 s |

**One before each, stage 7,** so that the hour does not only count at the end. Made at Forge 7, so before the Night Desk stands: 1 hour, 10 clock silver, and one weapon that you have upgraded to stage 7:

| Weapon | Class | From | What it does |
|---|---|---|---|
| **Good Old Blade** | Steel | Stray Hand | The third on the beat flies off as a copy, 12 Blocks far |
| **Same Old Bow** | Shot | Springbow | A full shot leaves a second one on its way, which starts when the first has hit |
| **Everlasting Candle** | Spark | Pocket Candle | Its flames on the walls never go out, up to 12, and all jump at once |
| **The Kettle's Mother** | Flock | Walking Kettle | A large kettle. Each hit pours a small one, up to four |

So the four weapons with which everybody began on the first evening are there again at the end.

## 8. Two ways to play that we had left out

### Empty Hands

*Everything falls when you fall.* A choice when a **character** is made, beside One Wick, never later. Step 7.

| | |
|---|---|
| **What falls** | Everything in the bag, in the quick bar and worn, also in a boss fight. **Not:** coins, keys, Quest things, pieces of bosses, vaults, the seven upgrades, spare flames, what is in your chests |
| **Where** | In one bundle, at your last safe ground, in a boss's place at its door. It stays there for ever, does not come home by itself, and only you may open it, or whom you allow. The map shows it |
| **What you have then** | At your lamp stands a box with **loan things**: Scrap pick, Stray Hand, 2 lamps, 5 platforms. They vanish when you take up your bundle. So you never need the gear to fetch the gear |
| **Several bundles** | All stay. The map shows each with its day |
| **If a friend gets you up** | Nothing falls |
| **A lost connection, a crash** | Never counts |
| **Prize** | A small ring round the name, like One Wick's, with a bag in it |

**Test:** fall with 40 things in two Worlds one after the other: two bundles, nothing double, nothing lost, also after closing the game between the two.

### Hardest

*The hidden difficulty above Very Hard.* A mode of the World. Step 8.

- **How it opens:** nobody is told. Make a new World with the seed **Iron Hour** and choose Very Hard: the hand on the dial goes on by one more minute, and there it is. Once seen, it is always in the list.
- **Rules:** all of Very Hard, and:

| | |
|---|---|
| **A normal hit costs** | Two flames, a heavy one three. One hit never takes more than 90%, as always |
| **Boss health** | Half as much again |
| **What one boss knows, the next has learned** | In the last third, each boss uses **one attack of the boss before it** in the line, in its own body, with that attack's own warning. Before that, two joined attacks from half of its health on |
| **Mobs** | 1 in 8 is a Great one. At most 5 attack at once |
| **Reviving** | Once for each player in a fight, and the Ghost must stay close for a second longer |
| **Lamps** | Keep Mobs away from 8 Blocks, not 12 |
| **Odds** | As in Very Hard. It gives nothing that makes you stronger |
| **Prize** | The boss's trophy in black, and a clock on your save with the hand at midnight |

- **Not changed later:** a Hardest World may be set down to Very Hard, never up again.
- **Fair:** every pair "boss and borrowed attack" is chosen and tried by hand, one move answers both. If a pair cannot be made fair, the boss borrows from the one before that.

**Who borrows what,** for all 24 bosses that take part: [harder bosses, all 25](filling-gaps.md#8-harder-bosses-all-25).

## 9. Small gaps, closed

| Gap | Rule | Step |
|---|---|---|
| Saved sets with one press | F1, F2, F3; on a controller hold LB and D-pad ([keys](screens-two.md)). Outside a fight | 4 |
| A sign for every 100 beaten | A drawer in the notebook. Take as many as you have earned, at 50 more each time another one. Nothing lies in the bag until you ask | 4 |
| Brewing saves something | At a **Brewing Shelf with a lamp and a chair** beside it: each ingredient is saved 1 in 3 (with Luck) | 5 |
| Chute and sorting arm | Chute: 4 lead pipes, 1 cog. Draws in what lies within 2 Blocks above its mouth and puts it into the chest below. Sorting arm: 2 cogs, 2 springs, 2 cold iron | 5 |
| Tabs in crafting | the same six as in the bag | 5 |
| Colours for all | A colour for every place that can be seen ([the table](#every-place-a-player-has)), thread end (never its cyan), helpers. **Twelve moving dyes** (7b) from odd plants: 1 plant a day somewhere in the World ([the list](filling-gaps.md#colours-dyes-for-everything-row-117)) | 6 |
| Ingredients from fish | Three: moon bream (Finder's), ink eel (Thin Smoke), lamp carp (Light). Each stands for one ingredient of that potion | 5 |
| Mending a Tuning by mistake | You always see the old one beside the three new ones, and must choose | 4, as it is |

## 10. What comes when

**Steps 1 to 4 hardly grow:** only the four foundations at the top of this sheet, the places marked 1 to 4 in [the table](#every-place-a-player-has), three saved-set keys and the sign drawer (step 4). **So `tools/recipes.json` needs nothing from this sheet yet.**

| Step | New from this sheet |
|---|---|
| 3 | 4th Accessory place with a row more in the bag · Last thrown away |
| 4 | Pet · looks of the Accessories |
| 5 | Places for a small light, to ride, a cart and a Reel, three Reels, two small lights · Luck and most of its sources · Brass and Blue pick · Come-Back Axe, tree seeds, Sapling Popgun, Clockwork Mole · four tempers, glow reeds, Folding Yard · Tin Pot, brow plates of stages 2 to 4, set power, Cellar, Pier and Scaffold set · Joining Bench, first trios · Tin Hare, Milk Float, Button, carts · the shelves, 16 potions, Luck potion, flasks · 4 Lines · 9 weapons of new kinds · all placed helpers · mist |
| 6 | Class Pins, 5th slot, first effect-stoppers · Paddle Duck, Minnow · Frost and Thirsty Popper · Coffee Grinder, 2 Lines · Cold Box, Bag without a Bottom · colours · second row more in the bag · Dangling Reel, Lost Firefly, *How to Hold a Broom* |
| 7a | Rude Reel, Two-Hop Reel · Thunder pick, first drill, Shovel Gloves · brow plates of stages 5 and 6 · Stove Pipe, 2 Lines · Kite Wings · Hand press |
| 7b | Halfway Reel, *How to Hold Two Brooms* · 6th slot, Paper Stairs, Midair Pause · Swan, Heron, Paper Moth · Garden set · Costume Trunk · Empty Hands |
| 8a | Slice Bigger Than You, Tea Tray Moon · Works, Sun and Quarter picks · Great Popper · brow plates of stage 7, The Quarters · trees of moving and staying alive to their ends · Night Desk, everything with an hour, 4 Lines · the seven upgrades, swapping, slipping |
| 8b | 7th slot, Quarter Wings, Everywhere Watch, Burrower, Airship, walking trophies · after The Keeper · Hardest |

**Step 5 is large now:** much of it is small and only numbers, but it is a lot. If it is too long, move first the Pier and Scaffold sets, the Milk Float and the weapons Drinking Straw, Buzz Button, Small Change to 6.

**In `tools/recipes.json` since 2026-12-24:** every recipe of this sheet with amounts of its own. Not in it: joined Accessories (Joining Bench), what is only found, won or sold, and the seven upgrades.

**New materials:** tree seed (5), bottled mist (5), golden root and golden snail (golden finds, 5), three fish (5). Quarters, half an hour, hour, medal brass, star brass, Works parts are in the boss sheet's list. **Checked with a small script, which reads the steps in `tools/recipes.json`:** no recipe here asks for a material that is built in a later step than the thing itself.

## 11. What changes in other sheets

I have not touched them.

| Sheet | Change |
|---|---|
| [weapons](weapons-and-rarity.md) | Section 4: joining more than once; 5 slots become 7; brow plates for each Class; immune to effects at the end of a tree. Section 10: Luck exists. "Left out": the kinds in section 5 here |
| [crafting](crafting-and-home.md) | Two potions become five shelves; six stations and four more; swapping is no longer only Crumb's |
| [liquids](liquids.md) | A never-empty bucket of undo water, after The Keeper |
| [machines](machines-and-building.md) | A kite gives +5 Luck, not +1. The wild night is one Event, The Long Dim ([decision 39](../decisions.md)): its own rule (you move the hand), with the fishing chance from there (1 catch in 5, 1 second of warning) and the three kinds |
| [screens](screens-and-controls.md) | Key C, F1 to F3, seven slots, five shelves, Luck line, seven rings |
| [modes](modes-and-together.md) | Empty Hands, Hardest |

## 12. What it costs to draw

One "small" is a thing in the bag with one picture; "middle" has moves of its own; "large" is a figure or a machine.

| Things | How many | Each | Together |
|---|---|---|---|
| Picks, drills, axes and other tools | 17 | small, held in the hand | small |
| Poppers | 2 new sizes, 6 tempers as bands of cloth | small | very small |
| Brow plates | 24 new | small: only the brow plate changes | **middle** |
| Coats and boots | Tin Pot, The Quarters, 4 work sets | large, they move with the figure | **large** |
| Set powers | 6 and 4 | small effects | middle |
| Accessories | about 25, of which 8 are seen on the figure | small | middle |
| Wings | 4 | middle, they unfold | middle |
| To ride | 6 new, and 6 trophies (from boss drawings) | large | **large, the dearest here** |
| Shapes | 3 | small | small |
| Potions, flasks, dishes | about 30 | one bottle in 6 shapes and safe colours | small |
| Lines | 12 | middle: one way to draw a moving rope, 12 skins | middle |
| Weapons of new kinds and with an hour | 11 kinds (Gem Lamps in 4 glasses) and 8 | middle | **large** |
| Placed helpers | 11 | small, with one small move | middle |
| Vaults, benches | 6 | small | small |

**Cheapest joy:** Tin Pot, Coat Hanger, Cake, Paper Snow, the Button. **Do without first:** Milk Float, Paper Airship, walking trophies, three of the Gem Lamps, two of the Quarter picks' looks.

## 13. What I doubt

1. **Helpers.** Six keys, two marks, a set that makes them strike together: Flock could become the strongest and the least readable Class. Everything about helpers needs a measured trial.
2. **Wings and the thread.** I made the thread fill the wings at once. If people still stop swinging once they have wings, Quarter Wings go down to 7.
3. **17.5 Blocks of height** changes which places are out of reach. The Level Designer should know before step 8.
4. **Upside** (you fall up) turns the whole movement round: camera, thread, slopes. It is one potion, and it may cost as much as a boss. A cheap answer: only in seed 4, "Raining Upwards".
5. **All My Yesterdays** plays only blows ([decision 46](../decisions.md)). So each weapon's blow must be written so that something else can call it. That is one line for each Steel weapon, from the first on.
6. **Four bonuses of 8%** (Pins, Strong Hand, Soot Feather, Biting) and two small ones make 38% together. This is counted now: they are added, never multiplied, and the bosses from stage 3 on got more health ([balance](balance.md)).
7. **Slipping through Blocks** breaks "nothing passes through a Block". I made it one request to the Host with a known end, so it is a journey and not a movement.
8. **Trust:** nobody has checked these names against other games. Good Ear, Company and Strong Hand are plain on purpose.

