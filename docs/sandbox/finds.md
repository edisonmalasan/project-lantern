# What a pot and a chest hold

By the Game Designer, 2026-12-24, for [#51](https://github.com/edisonmalasan/project-lantern/issues/51). It closes the first gap of [round 6](coverage-user-list.md). **All numbers are first guesses; nobody has played them.** `python tools/finds_check.py` reads the tables between the hidden marks, adds them up and fails if they no longer fit the sheets below.

It follows what was decided: own contents for each player and "1 in 3, sure in every fifth chest" ([drops](weapons-and-rarity.md#6-drops)), Luck ([the roll](gear-and-growing.md#1-luck)), **about 1 Mob's worth for a pot and 10 for a chest** ([coins](crafting-and-home.md#4-coins)), looks 1 in 4 and certain at the 4th ([decision 48](../decisions.md)).

**M** is the coins of one Mob of a place's stage: 4, 6, 9, 13, 19, 28, 40, 58 for stages 1 to 8.

## 1. The stage of a place

A find has the stage of the place where it stands, not of the player. So a chest under the start is as good as it always was, and going deeper pays.

<!-- places -->
| Place | Stage | Column in the pot table |
|---|---|---|
| Roofline: Lamp Streets, Lampcap Green | 1 | Roofline |
| Under-streets: Sunk Streets | 2 | Under-streets |
| Deep Halls: plain, Wheelhouse | 3 | Deep |
| Frost Yard, Salt Flats, Salt Galleries, Wave's Foot | 3 | Deep |
| Cisterns, Wild Glasshouse | 4 | Deep |
| Bottom of the Deep Halls, Locked Library | 5 | Deep |
| High Spray: Windy Roofs, Drifting Roofs | 5 | High and low |
| Heartworks, Low Fires, Foundry | 7 | High and low |
| Star Machine | 8 | High and low |
<!-- /places -->

A small Biome has the stage of the place round it.

### The places of the lands, step 2

By the Game Designer, 2026-12-25. First guesses, not played. **They are rows like those above,** in a table of their own only so that a test can hold each to the code in its own time.

<!-- land places -->
| Place | Stage | Column in the pot table | Material: one of these, 3 to 5 | Ticking | Chiming |
|---|---|---|---|---|---|
| Long Meadow | 1 | Roofline | Jelly · moss wool · patch cloth · dandelion down · velvet | *Bouncing Boots* · *Hard Head* · *Round Eyes* · *Dirty Fingernails* | *Turnip Grin* |
| Whitewood | 2 | Under-streets | Jelly · fur · white hide · ice | *Thumb Skates* | *One More Coat* · *Snow Roller* · *Hold Your Breath* · *Icicle* |
| Singing Dunes | 2 | Under-streets | Jelly · striped skin · bone · sacking · bandage | *Bucket and Spade* · *Parasol Hat* · *Shopping List* | *Thigh Bone* · *Wooden Head* · *Camel Spit* |
| Caverns, in the World of step 2 | 2 | Under-streets | Jelly · dripstone · crystal | *Good Pick Hand* · *One Real Pebble* · *Bookends* | *Miner's Bird* · *Wait For It* |
<!-- /land places -->

- **Which place a find has:** the land of its Spot, by [the counting of the lands](lands.md#which-land-a-place-is), when a pot is broken or a chest is opened for the first time by that player. So houses, dens, the ice hall and the tomb have the land they stand in. An evil on top changes nothing here.
- **Sunk City:** as before, Roofline at or above the lowest dry ground, Under-streets below it. The Worlds of older saves are Sunk City everywhere, so nothing changes in them.
- **A land without a row** counts as the Under-streets.
- **Only what this version has:** a material or a special thing counts from the day its Mob is in the game. If a row has no material yet, take that of the Under-streets; if it has no special thing, [rule 3](#something-special) holds: 6 bars.
- **Left out on purpose:** the timber of Still Coming and the plain stone of Scatter Stone, because you have plenty; what the rare Mobs give; and *Nine Skips*, which stays in the Sunk City.
- **The chest of Four-Hump and of the Lodger** is an ordinary one of the land where it opens.

## 2. A pot

**Who gets something:** whoever breaks it, and every friend within 20 Blocks, each with a roll of their own. Broken is broken: a World never makes a pot again.

**What comes out:**

1. **Coins, always, from step 2 on.** In step 1 there are no coins ([crafting](crafting-and-home.md)).
2. **One of these, always.** A row counts from its step on. Its chance is its weight in the column, divided by the sum of the weights that count.

<!-- pot coins -->
| Stage | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Least | 1 | 1 | 2 | 3 | 4 | 6 | 8 | 12 |
| Most | 2 | 3 | 4 | 6 | 9 | 14 | 20 | 29 |
<!-- /pot coins -->

So a fifth to a half of M.

<!-- pots -->
| One of these | Least | Most | Step | Roofline | Under-streets | Deep | High and low |
|---|---|---|---|---|---|---|---|
| Lamp oil | 1 | 2 | 1 | 30 | 30 | 20 | 20 |
| Candle wax | 1 | 2 | 1 | 15 | 15 | 10 | 10 |
| Scrap | 1 | 3 | 1 | 25 | 16 | 0 | 0 |
| Lamp | 1 | 1 | 1 | 10 | 10 | 15 | 15 |
| Special shots | 2 | 4 | 1 | 5 | 9 | 25 | 25 |
| Light | 2 | 3 | 1 | 15 | 20 | 20 | 20 |
| Popper | 1 | 1 | 1 | 0 | 0 | 10 | 10 |
<!-- /pots -->

- **Light** goes into your lamp at once. If your Light is already full when the pot breaks, you get 1 to 2 lamp oil instead.
- **Special shots:** one kind, each with an equal chance, of all whose ["from stage"](weapons-and-rarity.md#special-shots) is at most the place's stage (at least 2) and that this step has. **In step 1 that is Rope alone.**
- **Never something special,** never a potion, never a key.

## 3. An ordinary chest

**It is rolled when you first open it,** once for each character in each World, and saved. What you do not take waits for you there. A friend who comes a year later rolls their own.

**In this order.** Each line is rolled by itself, so several can come together.

<!-- chests -->
| Slot | Thing | Least | Most | Chance | Step |
|---|---|---|---|---|---|
| 1 | Coins | 3 M | 5 M | always | 2 |
| 2 | Metal | 2 | 3 | always | 2 |
| 2 | Metal in the first World | 1 | 2 | always | 1 |
| 3 | Material | 3 | 5 | always | 1 |
| 4 | Special shots | 10 | 15 | weight 13 | 1 |
| 4 | Popper | 2 | 4 | weight 22 | 1 |
| 4 | Lamp | 3 | 5 | weight 23 | 1 |
| 4 | Hook | 2 | 4 | weight 22 | 1 |
| 4 | Paper lantern | 2 | 3 | weight 20 | 1 |
| 4 | Rest potion | 1 | 1 | weight 20 | 3 |
| 4 | Another potion | 1 | 1 | weight 15 | 3 |
| 5 | Something special | 1 | 1 | 1 in 3, sure at the 5th | 1 |
| 6 | The look of this place | 1 | 1 | 1 in 4, sure at the 4th | 5 |
| 7 | *Bent Farthing* | 1 | 1 | 1 in 40, sure at the 80th | 5 |
<!-- /chests -->

| Word | Means |
|---|---|
| **M** | Of the place's stage. So 12 to 20 coins on the Roofline, 27 to 45 in the Deep Halls, 174 to 290 in the Star Machine |
| **Metal** | Bars of the place's stage, but **never of a stage whose forge does not stand in this World yet:** then of the furthest one that does. In stages 1 and 2 always brass bars, also before Forge 2. **A World of the first size (400 × 120) has its own row in place of the other,** in every step: it has many chests for its size |
| **Material** | The [first material](mobs.md) of one Mob that lives in this place, by day or in the Dim. Each such Mob has an equal chance. Only Mobs that this step has |
| **Another potion** | One that can be brewed with materials of this stage or lower, each with an equal chance. Never a Luck potion |
| **Popper** | From stage 4 on it is a Big Popper |
| **The look of this place** | Only where [the list](filling-gaps.md#names-of-the-looks) names one, and from its own step on. If you have it, this line is skipped |

**Material in step 1,** worked out from that rule:

| Place | One of these, 3 to 5 of it |
|---|---|
| Roofline | Scrap · snipper iron · lead pipe · paper wing · button |
| Under-streets | Silt pearl · lead pipe · paper wing · button |

### Something special

1. **Rarity:** 7 in 10 Ticking, 3 in 10 Chiming. No Luck in this draw.
2. **Which:** the special thing of a Mob that lives in this place, of that Rarity, which you do **not** have. On the Roofline and in the Under-streets *Nine Skips* counts too. Each has an equal chance. Weapon, Accessory, Armour piece or pet, from its own step on.
3. **None left?** The other Rarity. **Still none?** From step 4 two Tunings to choose from; before that 6 bars, as in slot 2, and in the first World 2.
4. Your count of bad luck at the Mob itself ends when you own the thing, whoever gave it.

**In step 1 there is one thing on this list: *Nine Skips*,** Ticking, a second road beside making it. Whoever has it gets the 2 brass bars. With 6 ordinary chests everybody who opens them finds it, at the latest in the fifth.

**For the programmer: two counts are not "twice the odds".** "Sure at the 5th" and "sure at the 4th" are rules of their own: after 4 (or 3) misses do not roll, it is yes. Only *Bent Farthing* fits `Rolls.Happens` with its misses as it is. **Which chests count:** ordinary ones only, and the count goes with the character.

## 4. The other finds

| Find | Holds | Step |
|---|---|---|
| **A chest with a fixed thing,** in step 1 the two with *Grumpy Box* and *Low Note* | The fixed thing, surely, and one roll of slot 4. Nothing else, and it does not count for "sure at the 5th". If you own the thing already, in step 1: slots 1 to 4 | 1 |
| **The first ordinary chest you open in the Under-streets** of a World from step 3 on; **in the Deep Halls** | *Low Note*; *Marble Run*, on top of its slots, if you do not own it | 3 |
| **A small Biome's chest** | [Its fixed thing](places-two.md#one-fixed-thing-in-each-small-biomes-chest), or what that sheet gives you if you own it, and slots 1 to 4. A further one of its kind: 1 in 5 for [the second road](filling-gaps.md#3-odds-of-the-second-roads) with slots 1 to 4, otherwise an ordinary chest | with its place |
| **Banded chest, Hour chest** (locked) | Its fixed thing, and slots 1 to 4 twice | with its place |
| **Biome chests** (locked) | [The weapon alone](filling-gaps.md#1-the-six-biome-chest-weapons) | with the chests |
| **Ticking chest** | An ordinary chest | with its place |
| **A chest from an Event** (Silt Rises, Low Tide) | An ordinary chest of its place, slots 1 to 4 | with the Event |
| **The rare find** | A chest that shines through its gap. Slots 1 to 4, and surely something special: 6 in 10 Chiming, 4 in 10 Striking | with the Small World |
| **Scrap heap** | 4 Scrap, surely, for each player once | 1 |
| **Old bed** | 1 bed spring, surely, for each player once | 1 |
| **Flat stone** | 1 flat stone, surely, for each player once | 1 |
| **Street Lamp** in the stone | The weapon, for each player once | 1 |
| **Spare flame** | See below | 1 |
| **Spare wick** | Light +3 for good. Two in a Small World, so 9 becomes 15 | with the Small World |

**The first World has 8 chests, 6 of them ordinary.** They stand closer than elsewhere, because a small World is searched closely, and hold fewer bars. So the [maker's sheet](first-world-maker.md) says too.

**The World of step 2 (800 × 240) has 20 chests, 18 of them ordinary,** with the ordinary row of metal: 36 to 54 brass bars for each player who opens them all.

### The spare flame

| | |
|---|---|
| **Gives** | Full health +20 for good, and your health is full. At once: it takes no place in the bag |
| **For whom** | Each character takes it once. It stands there for the others and is a pale outline for you |
| **How many you can use** | 10, from 100 to 300. That is the health of [stage 8](weapons-and-rarity.md#5-numbers-from-start-to-end) |
| **Beyond 300** | From step 8 on a further one goes into your bag, for [undo water](gear-and-growing.md#seven-upgrades-for-good). Before that it stays where it is |
| **In the first World** | 1, surely, in a lower chamber: 120 health, as stage 2 expects |
| **In the World of step 2** (800 × 240) | 2: 140 health, as stage 3 and Lost Property expect |
| **In a Small World** | **12 from step 3 on,** all in the layers and places that exist then and reached with that step's tools, because a World is never made again: Roofline 2, Under-streets 4, Deep Halls 6. That is 2 more than anybody needs. [Where each stands](places-two.md#ember-ore-and-the-twelve-spare-flames) is the Level Designer's |
| **On top, later** | 1 in the High Spray (from step 7), 1 in the Low Fires (from step 8): 14 together. Nobody needs them for health; they are for undo water. [An older World gets them too](#the-two-layers-that-wake-later), when that layer gets its finds. More of them: [make a new one](gear-and-growing.md#seven-upgrades-for-good) at a Falling Hour once your health is full |
| **Luck** | Never touches it |

### The rare find: how many

**Every Small World has 10, counted apart from the flames and the wicks.** All 10 stand in the three layers of step 3 (Roofline, Under-streets, Deep Halls), for the same reason as the 12 flames: a World is never made again. A World with five layers may have more in the other two, but never needs to. The number is a first guess, not played; the Level Designer agrees with it.

| | Rare finds | Wicks | Flames | Together | One in about |
|---|---|---|---|---|---|
| World of step 3 (all five layers, about 1,200,000 Blocks) | 10 | 2 | 12 | 24 | 50,000 Blocks |
| Any Small World from step 8 on (as large) | 10 | 2 | 14 | 26 | 46,000 Blocks |

Both are about what the "15 minutes" row in [Reward per minute](world.md#8-reward-per-minute) says. A World of step 3 has the ground of all five layers ([why](places-two.md#steps)), but in the High Spray and the Low Fires no finds yet: whoever climbs or digs there early finds ground and ore. [They come later](#the-two-layers-that-wake-later).

### What an old World lacks

By the Game Designer, 2026-12-24, first guesses. Places of a later step that are not on the main road stand [only in a new World](places-two.md#steps), and some things come from nowhere else. **So a World that lacks the place gives the thing from other chests.** The list, in this order:

| Thing | Its own place | From step |
|---|---|---|
| *Crossed Threads* | Old Tramway, signal box | 5a |
| *Buffers* | Old Tramway, from its Tram Riders | 5a |
| *Second Step* | Pin Cellar | 6 |
| *Butter Dish* | Candle Works, from its Wax Dippers; the carrier's chest of the Salt Galleries | 6 |
| *Door Hook* | Bank Vault, from its Strongbox Walkers; the grating box of a Great Pipe. Every Small World has a Great Pipe (step 3), so this is for those who opened its box before step 6 | 6 |
| *Folding Wings* | Drifting Roofs, roof box | 7a |
| *Midair Pause* | Moth Loft | 7b |
| The looks *Tiny Umbrella*, then *Ticket Coat* | Old Tramway, chests | 5a |

| Rule | |
|---|---|
| **What is on your list** | Each thing above that you do not own and that this game version has, if this World has **none** of its places, or if you had opened its chest here before the game had the thing |
| **Where** | In any ordinary chest of a place of **stage 3 or more** that **you** open for the first time. What friends have opened does not matter, because each player has their own contents. Also in every chest from an Event |
| **How likely** | **1 in 3, with Luck, certain at the 3rd.** After 2 misses do not roll, it is yes. The count goes with the character |
| **What you get** | The topmost thing of your list, **on top of** all that the chest holds anyway. Then the count begins again |
| **If no chest is left** | The [drowned box](crafting-and-home.md#fishing-your-thread-is-the-line) counts the list too, in any water, and Events bring new chests. So it never runs dry |
| **When your list is empty** | Nothing more happens. A new World, with all its places, has no list at all |

- **How long it takes:** 2.1 chests for each thing on average (calculated), so about 19 for all nine and at most 27. The High Spray and the Low Fires alone bring about 40 (below).
- **Everything else in those places' chests has a first road** in every World: made, sold, or from a Mob that lives elsewhere ([the odds table](filling-gaps.md#3-odds-of-the-second-roads)). It needs no rule.
- **Moth thread** comes only from the Moth Loft, and rugs, two potions and two weapons need it. So **Hem sells it** from step 3 on, in every World ([prices](crafting-and-home.md#who-sells-what-steps-2-to-4)).
- **Tests:** a World without a Tramway, chests of stage 3 opened one after the other with the worst rolls: *Crossed Threads* in the 3rd, *Buffers* in the 6th. The same in a World with a Tramway: never. A chest that a friend has emptied still counts for you.

### The two layers that wake later

The ground of the High Spray and the Low Fires lies in every Small World from step 3 on, without finds. **The version that brings a layer's life lays its finds too, once, also in an old World:** the High Spray in step 7, the Low Fires in step 8.

| Rule | |
|---|---|
| **What** | Pots and ordinary chests, as close together as in a new World of that version (chests 1 in 10,000 Blocks, so about 20 in each of the two layers), and the layer's spare flame, no. 13 or 14 |
| **Where** | Only in free Spots, on firm natural ground that is there already. **No ground is changed for it** |
| **Never** | Within 12 Blocks of a Block or thing that a player has placed, or of a Base. In a kept rectangle |
| **A tunnel somebody dug** | Counts as a cave. The save knows what was **placed**, but not what was **dug**, so "only where nobody has changed the ground" cannot be asked. It does no harm: something new simply lies in an old tunnel |
| **If there is no room** | That find is left out, and nothing takes its place elsewhere |
| **When** | With the other work on an older World, on the Host, before anyone is in. Marked as done, so it never happens twice |

## 5. What Luck changes

| Luck changes | Luck does not change |
|---|---|
| **How many:** every "least to most" in pots and chests, coins too | **Which** row of "one of these" comes, and which kind, Mob or Rarity |
| Something special (1 in 3), the look (1 in 4), *Bent Farthing* (1 in 40), the second road (1 in 5), what an old World lacks (1 in 3) | Fixed things, "sure at the …", spare flames, wicks, heaps, beds, flat stones |

Luck begins in step 5. **In step 1 it is always 0.**

## 6. What it is worth

To compare unlike things I count: a coin of the stage as it is · a material ½ M · a bar, ore or plant ⅓ M (both are what Crumb pays) · a special shot ¼ M · Light ¼ M · a lamp 0.4 M · a Popper ⅓ M · a hook ¼ M · a paper lantern ½ M · a potion 5 M.

<!-- worth -->
| Find | Step 1, without coins | From step 3 on | Wanted |
|---|---|---|---|
| Pot, on average | 0.7 M | 1.0 M | 1 M |
| Ordinary chest, on average, without slots 5 to 7 | 3.9 M | 9.2 M | 10 M |
<!-- /worth -->

## 7. Step 1: what two players carry home

The first World has 130 to 145 pots, here 137, and 8 chests. About a tenth of the pots stand on the Roofline, in the houses (counted by the Level Designer). **Apart:** each pot is broken with nobody near, so one roll. **Together:** always within 20 Blocks, so two rolls. The truth lies between. Chests give both players their own.

<!-- step 1 -->
| Thing | Two friends who make everything need | Pots, apart | Pots, together | Chests |
|---|---|---|---|---|
| Lamp oil | 28 | 62 | 123 | 0 |
| Candle wax | 6 | 31 | 62 | 0 |
| Scrap | 100 | 46 | 93 | 0 |
| Lamp | 30 | 14 | 27 | 15 |
| Brass bar | 40 | 0 | 0 | 23 |
| Special shots | – | 35 | 71 | 26 |
| Popper | – | 0 | 0 | 11 |
| Hook | – | 0 | 0 | 11 |
| Paper lantern | – | 0 | 0 | 8 |
| Light | – | 67 | 134 | 0 |
<!-- /step 1 -->

What this shows (minutes are guesses, resting on [the gathering table](crafting-and-home.md#is-there-enough-and-how-long-does-it-take)):

- **The 80 minutes hold.** Two friends need 28 lamp oil. That is about 62 pots alone or 31 together, so not half of the World's pots. On the way these pots and all chests also give about 20 lamps, 20 Scrap and 23 of the 40 brass bars. That takes about 8 of the 38 minutes of gathering away, so about 4 for two friends. Three more chests to look for take that time again: **about 80 minutes.**
- **Emptying the whole World** means about 75 pots more than they need: about 6 minutes for two. So **about 85 minutes.**
- **Nothing runs short, and little is given away:** nearly half the bars still have to be dug, and most of the Scrap comes from Trundlers and heaps (30 to 36 heaps, 4 each, for both players).
- **Rope shots:** 60 to 100 for two, as the Producer wishes. The checker holds them there.

## 8. For others

| Who | What |
|---|---|
| Level Designer | 12 spare flames in the three layers of step 3, and 2 more later. [Rare finds](#the-rare-find-how-many): 10 in every Small World, all in the same three layers. 8 chests in the first World, 6 of them ordinary. |
| Programmer | The tables between the marks can be read as they are. Three counts of bad luck for each character: "special, 5th", "look, 4th" for each place, and "old World, 3rd". A World must know which places it has, and which finds of a later layer are laid |
| UI | The pale outline of a spare flame that you have taken |

