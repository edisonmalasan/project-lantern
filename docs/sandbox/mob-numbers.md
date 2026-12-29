# Mobs in numbers

Written 2026-12-24 by the Game Designer (AI), after [QA's check of the user's list](coverage-user-list.md). What a Mob is and why it is fun stands in [the Mobs](mobs.md) and in [more bosses and Events](more-bosses-and-events.md). **This sheet has what a programmer types in.** Paper only: nothing here is built or played, so every number is a first guess.

`python tools/balance.py` checks at every push that health, hits and warnings here fit their stage, and `python tools/recipe_check.py --sheets` that every dropped material exists.

## 1. How to read it

| Size | Health | Drops |
|---|---|---|
| **swarm** | A quarter of the stage's usual Mob. Comes in groups of 4 to 8 | A quarter of the coins; its material 1 time in 4 |
| **small** | Half | Half the coins; always 1 material |
| **usual** | [The stage's number](weapons-and-rarity.md#5-numbers-from-start-to-end) | The stage's coins, 1 to 3 material, the second thing 1 in 3 |
| **large** | Twice as much | Twice the coins, 2 to 4 material, the second thing surely |

- **The hit stays that of the stage, whatever the size.** So a warning always means the same.
- **Speed** in Blocks a second. A player runs 9 and dashes faster, so nobody outruns a player for long.
- **Sees you** in Blocks, with a free line. In the dark it sees your Light from half as far again.
- **Rest** is the time after an attack in which it does nothing: your opening.
- **Odds** of special things are those of [the drops](weapons-and-rarity.md#6-drops): Ticking 1 in 10, Chiming 1 in 25, Striking 1 in 50, Midnight 1 in 100. Mobs of a weather or World Event drop them twice as often. In the tables here the odds are already the doubled ones.
- **Great** (1 in 50): health of the next size up, and its material twice. **Gilded** (1 in 200): the same health, a third faster, runs away at half health, and drops its special thing surely.

## 2. The twenty-six we have, in motion

Health, hits and warnings are in [the Mobs](mobs.md#3-the-first-twenty). Here is what was missing.

| # | Mob | Speed | Attack: how far, how fast | Rest, s | Sees you |
|---|---|---|---|---|---|
| 1 | Trundler | 2 | Rushes 8 at 12 | 1.2; after a wall 2.4 | 10 |
| 2 | Wick Snipper | 4, in hops | Snaps 3 at 14 | 1.0 | 9, a taut thread 14 |
| 3 | Downpipe | 5, in the pipes | Water ball at 6, 12 far, 1 wide | 1.8, half out of the pipe | 12 |
| 4 | Silt Diver | 5, under silt | Bursts up 4 high, 2 wide | 1.5, above the silt | 8, hears digging 15 |
| 5 | Moth Lamp | 1.5, floating | 5 moths, 60 degrees wide, at 6, 9 far | 2.0 | 12, a lamp 20 |
| 6 | Button Thief | 3; runs away at 8 | Grabs within 1.5: 3 of one material or 5 Mobs' worth of coins, never the last of anything | gives up after 12 s and drops it | 10 |
| 7 | Lost Postman | 4 | 3 letters, 30 degrees wide, at 11, 12 far | 1.6 | 12 |
| 8 | Salvage Crane | 2, on water | Magnet 5 far, half a circle in 0.5 s | 1.4 | 10 |
| 9 | Oiler | 3 | An arc 7 far, 2 wide. Trail stays 6 s | 1.8 | 10 |
| 10 | Stilt Wheel | 5 | Stamps 3 far, 2 wide. Tired after three stamps: 4 s | 1.5 | 12 |
| 11 | Tin Snapper | 6, in water | Leaps 5 high, 4 far. On dry floor it flops for 3 s | 2.0 | 8 |
| 12 | Frost Porter | 4, slides | Crate at 9, 8 far, 2 × 2 | 2.0 | 10 |
| 13 | Angry Gardener | 3 | Lunges 4 at 13 | 1.4 | 8, its beds 14 |
| 14 | Kite Warden | 3; kite 7 | The kite dives at 16, then sticks | 2.0, stuck | 16 |
| 15 | Gale Coat | 6, floating | Sweeps 12 at 14, 3 high | 1.8 | 14 |
| 16 | Latecomer | 5, in steps of 2 | Blade 2 far, at your place 1 s ago | 1.4 | 12 |
| 17 | Stand-in | 7 | As far as your own move | 1.6 | 12 |
| 18 | Hush Figure | 5, only outside every Light | Arm 1.5 far | 1.5 | 15 |
| 19 | Humming Top | 7, a tenth more for each wall, 12 at most | Pounces 6 at 14 | 1.6; run down after 8 walls: 5 s | 12 |
| 20 | Furnace Cook | 3 | Pours 5 far, 2 wide, cools in 3 s | 2.4 | 9 |
| 21 | Scaler | 4 on its rope, 12 of rope | Scrapes away 1 Block, hits within 1.5 | 1.6 | 12 below it |
| 22 | Hinge Hound | 3 | Bounds 6 at 14 | 1.4 | 10 |
| 23 | Salt Rake | 4 | A line 8 long, stays 1 s | 1.4 | 9 |
| 24 | Puddle Jack | from puddle to puddle, 12 at most | Jumps 3 high, 2 far | 1.4 | 12 |
| 25 | Loose Laundry | 4, floating | Lifts 6 up at 5, then lets go | 2.0 | 10 |
| 26 | Grit Whirl | 5 | Draws in from 4 around it for 1 s, throws 5 up | 2.0 | 12 |

### How large each is

By the Game Designer, 2026-12-24, for [#48](https://github.com/edisonmalasan/project-lantern/issues/48). First guesses. **The body:** what can be hit and what needs room, in Blocks. The drawing may be a little larger, as yours is: up to 0.2 on each side while it stands or walks. Arms, legs, moths and what hurts do not count.

| # | Mob | Wide | High |
|---|---|---|---|
| 1 | Trundler | 1.6 | 1.2 |
| 2 | Wick Snipper | 1 | 1.6 |
| 3 | Downpipe | 1 | 1 |
| 4 | Silt Diver | 1.2 | 1 |
| 5 | Moth Lamp | 1 | 1.9 |
| 6 | Button Thief | 1 | 1.5 |
| 7 | Lost Postman | 1 | 1.8 |
| 8 | Salvage Crane | 1.8 | 1.6 |
| 9 | Oiler | 1 | 1.6 |
| 10 | Stilt Wheel | 1.6 | 2.8 |
| 11 | Tin Snapper | 1.8 | 0.9 |
| 12 | Frost Porter | 1.2 | 1.9 |
| 13 | Angry Gardener | 1.2 | 1.9 |
| 14 | Kite Warden | 1 | 1.9 |
| 15 | Gale Coat | 1.6 | 1.9 |
| 16 | Latecomer | 1 | 1.9 |
| 17 | Stand-in | 1 | 1.9 |
| 18 | Hush Figure | 1 | 1.8 |
| 19 | Humming Top | 1.2 | 1.4 |
| 20 | Furnace Cook | 1.8 | 1.9 |
| 21 | Scaler | 1 | 1.6 |
| 22 | Hinge Hound | 1.8 | 1.2 |
| 23 | Salt Rake | 1 | 1.6 |
| 24 | Puddle Jack | 1 | 1.2 |
| 25 | Loose Laundry | 1.4 | 1.6 |
| 26 | Grit Whirl | 1.4 | 1.9 |

- **None but the Stilt Wheel is 2 high or more,** so all others follow you through a tunnel 2 high, which is what one swing digs. The Stilt Wheel needs 3.
- **The Downpipe's body** is what looks out of the mouth. While it is in the pipes it has none: it cannot be hit and takes no room.
- **The Downpipe, leaning out, can be hit 2 wide and 1 high, from the wall outwards:** the Spot of the mouth and the one in front of it, because its head is drawn in the second. That counts from the start of its warning to the end of its rest. The room it needs to come out stays 1 × 1, as in the table.
- **The Button Thief, frozen as luggage,** can be hit only in its lower 0.9, as it is drawn. It keeps its room of 1.5, so it can always get up again.
- **The Silt Diver's body is its helmet,** also in the burst: it goes up with it. The teeth round its collar and the spade hands cannot be hit.
- **The Moth Lamp floats 0.1 above the ground,** so with its 1.9 it just fits through a tunnel 2 high.
- **The Kite Warden's kite** is 1.6 × 1.6 besides.
- **Every Mob of section 3,** unless its line says otherwise: swarm 0.7 × 0.7, small 1 × 1, usual 1 × 1.6, large 1.8 × 1.9.

### How far a walking Mob jumps

- **2 up, and across a gap of 2:** two empty columns between two edges, to ground at the same height or lower. **So a ditch 3 wide stops it,** as it stops [the evils](living-world.md#3-spreading-and-cleaning). The Stilt Wheel strides over 4.
- **In an attack that runs along the ground nothing jumps.** A rushing Trundler rolls over a gap of 1, because it is wider than that, and into any wider one. **A step down of 1 it runs down, as it runs up a step of 1,** and goes on; a drop of 2 or more ends the rush with its 2.4 s of rest. That holds for the Hill Ram and all others with the Trundler's rule. So a ditch 1 deep catches nobody ([#68](https://github.com/edisonmalasan/project-lantern/issues/68)). In the deeper one its wheels spin as after a wall: 2.4 s. After that it may hop out, if the ditch is not deeper than 2.

### Where and when a new Mob comes

For every Mob that comes by itself. Those of a World Event follow that Event's own numbers, if it has some.

| Word | Means |
|---|---|
| **Near a player**, **a friend nearby** | Within 32 across and 20 up or down, middle to middle |
| **How many** | A Mob counts for **every** player it is near. A new one comes only if it goes over nobody's number, and nobody ever has more than 12 near |
| **Where** | Off every player's screen with 3 to spare, **and within 24 across and 14 up or down of at least one player.** That is less than "near", so that you meet it, and so that a few steps away do not make room for the next |
| **The screen**, for this and for taking away | The picture of 25 × 14, moved inside the World at its edges as the camera does. Nobody may see a Mob come or go |
| **Room** | Its whole body in free Spots, on ground it can stand on. A floating one needs only the free Spots, a swimmer water, a digger loose ground |
| **How often**, for each player below their number | One every 15 s on the lit surface, 8 s in the Dim or underground, 6 s deep. If no place is found, the next try is 1 s later |
| **Potions and towns** | Calm: half the number (rounded up) and twice the time. Loud: twice the number, still at most 12, and half the time. [A town](living-world.md#a-town-step-5) of 3 Residents: three times the time |
| **Stood still** | For 120 s never more than **2 Blocks** from the place where the count began. Whoever gets further away, by themselves or pushed, begins a new count there. Hitting, digging and building do not end it. It counts for each player alone: a friend who walks about still meets Mobs |

- **From step 2 on nothing new comes in front of a back wall that a player built,** lit or not ([back walls](crafting-and-home.md#back-walls-step-2)). In front of a natural one the table holds.
- **"Stood still" is one rule for two things:** also for [Mobs beaten by traps or helpers](weapons-and-rarity.md#6-drops) that drop only coins. That is when **all** players near the Mob have stood still. With no player near it at all it is coins only too: nobody earns a World's finds while away.
- **Why 8 s:** the hunting times in the weapons sheet count on 4 of one kind a minute. At 8 s about 7 come in a minute, of two or three kinds.

**Which Mob comes** is said by the lists of [the lands](lands.md#which-mobs-come-there).

### The thread on a Mob

By the Game Designer, 2026-12-24, for [#63](https://github.com/edisonmalasan/project-lantern/issues/63). First guesses, not played. It holds for every Mob, unless its own line says otherwise. The parts of bosses have their own rules.

| Question | Answer |
|---|---|
| **Which** | Every Mob that can be hit now, up to 6 away with a free line. **Never:** the Downpipe, also while it leans out, and whatever is rooted. It counts as taking part in the fight if you hold one for 1 s or pull it |
| **Choosing it** | As with a friend: a hook or a Block goes first, unless you point at the Mob with the mouse or right stick (10 degrees). Without that a Mob is taken only if there is nothing else. So a Mob never steals your swing |
| **What it does to you** | You swing from one that floats or flies and is at least 1 wide and 1.5 high: the Moth Lamp, for example. A smaller one, or one on the ground, does not move you |
| **What holding does** | It walks, floats and hops **at half speed.** While it wants to flee it stays where it is. Its attacks stay as they are: a rush is as fast and as far as its warning says. Mini bosses are not slowed |
| **How long** | As long as you like, to 9 away. It also ends when the Mob goes into the ground or into a pipe, or is beaten; and whenever a thread ends otherwise: knockback, falling, healing |
| **Two hold the same one** | Allowed. The slowing does not add up |
| **A tap** | Pulls it straight towards you in 0.3 s: **4 Blocks; a large one (1.6 wide or more) 2;** mini bosses and bosses not at all. It stops at a solid Block and 1.2 before you. Then it falls, if there is nothing under it: into a pit, or onto your ledge |
| **A tap in its warning** | Breaks the warning off, if that warning is 1.0 s or shorter. A longer one goes on while it is pulled |
| **A tap in its attack** | Does nothing |
| **After a pull** | It stands for 0.5 s. **If a warning was broken off, it then begins a new one at once,** without its rest, if it still has somebody to attack |
| **How often** | One pull every 2 s for each Mob, whoever pulls, counted from the start of the pull. A tap that did nothing does not count |

**Nobody can keep a Mob helpless:** pull 0.3, standing 0.5 and a warning of at most 1.0 make 1.8 s, so its attack always begins before the next pull.

- **Silt Diver, and every Mob that digs:** a tap while it sits above the ground after its burst drags it out. It is pulled as usual, and then **lies there for 3 s** and can neither dig nor attack. Further pulls move it but do not begin the 3 s again; only after its next burst can it be dragged out anew. On firm ground it stays helpless after that too, as [its own sheet](#the-silt-diver-the-moth-lamp-and-the-button-thief-in-detail) says. Holding alone does not keep it up: it dives, and the thread ends. (The [Chimney Mole](meadow-mobs.md#chimney-mole) has its own line: its chimney can be taken from above.)
- **Button Thief:** held, it cannot run. Its 12 s go on, so it gives up in the end. A pull does not make it drop anything. Frozen as luggage it can be pulled too, and stays frozen.
- **Wick Snipper:** at the first moment of its snap, every **held** thread that crosses the 3 Blocks of the snap is cut, whatever it holds: hook, Block, friend or Mob. The thread ends at once, and that player's thread takes hold of nothing for 1 s. **Whoever is in the air gets their dash back,** so that nobody is left without an answer. Let go during its warning, and nothing happens. Pulls are too short to be cut.

### Pipe mouths

- **The mouths of one chamber belong together,** three of them, on whichever side wall they stand. Not a distance: a chamber is 20 to 40 wide, so 12 Blocks would cut most groups in two, and a Downpipe with one mouth has no choice to make. The Plan knows the chambers.
- **One Downpipe for each group.** It comes into the pipes through a mouth that is off every screen and not within 12 of a lit lamp, under the rules above. Then it may look out of any free mouth of its group, also beside a lamp.
- **It chooses** the free mouth nearest to the player it is after, if they are within its 12 Blocks, but not the same one twice in a row, unless no other is free. From mouth to mouth it takes the straight distance at 5 a second, 0.5 s at least, and you hear it run.
- **A Block in the Spot of a mouth, or in the one right in front of it, shuts it.** What you can pass through, such as a Platform, does not. This is wanted: whoever builds before a pipe has found an answer to the Downpipe. But while it leans out, nobody can place a Block in either Spot, as with any Mob's body. With one mouth left it always comes out there. With none left it stays in: after 8 s it has lost interest, and after 30 s off every screen it is gone, as any Mob. In the pipes it counts as off the screen.

### The Silt Diver, the Moth Lamp and the Button Thief in detail

By the Game Designer, 2026-12-24, for [#52](https://github.com/edisonmalasan/project-lantern/issues/52). First guesses. A fallen player is no target for any of them, and their Light does not count.

**Silt Diver**

| Question | Answer |
|---|---|
| Swims in | Any loose ground: silt, rubble, later snow. Its whole body must be in it: 2 columns, 1 row |
| Sees | 8, with a free line that begins just above the loose ground over it. If something firm lies on that ground, it sees nothing and only hears |
| Hears digging | 15, through stone too. It swims to the place nearest the last Block dug that it can reach through loose ground, and stays about there for 8 s. Each new Block begins the 8 s again. **Sound goes before sight:** so you can call it away from a friend, or to where you want it |
| Bursts when | Both Spots above it are free, and a player's middle is within 1 across of its own and at most 4 above the ground there, with a free line. Also while it follows a sound |
| The burst | The place is fixed when the bubbles stop. It hurts for 0.3 s, 2 wide and 4 high from the top of the loose ground, each player once. **It is the heavy hit,** 52 in stage 2; it has no other attack. In each column a solid Block ends it, a Platform does not |
| After it | It sits on the loose ground for its rest of 1.5 s, then dives. **On firm ground,** because you dug its bed away or dragged it out, it can neither move nor attack |

**Moth Lamp**

| Question | Answer |
|---|---|
| Moves | Floats to anywhere its body fits, over gaps and up shafts too. Over ground it hangs 0.1 above it |
| What it is after | **The brightest thing,** always in this order: a healing player within 12; else the nearest lit lamp within 20; else the player with the most Light within 12, the nearer one if equal. All with a free line, so a lamp behind a wall does not count. It floats towards that, and stops 2 before a lamp |
| Begins to pour when | A **player** is within 9 with a free line, whatever it is after. It never pours at a lamp alone |
| Where the moths go | To the brightest thing at the moment it pours, not when the warning begins. So a lamp put down during the 0.6 s still helps. They fly straight and do not follow |
| The fan | 5 moths, 15 degrees apart, at 6. Each hurts as a circle 0.4 across. One fan hurts a player once |
| A moth is gone | After 9 Blocks, at a solid Block (a Platform lets it through), at a player it hurts, or at any blow, shot or flame of a player. The shot flies on |

**Button Thief**

| Question | Answer |
|---|---|
| **In your Light** | Within your own circle (4 to 8 Blocks), on the side you face, with a free line. Any player's Light counts, a lamp's does not |
| Freezes | While it is in somebody's Light and **holds nothing.** Lit during its warning, it freezes too and the grab is off. It gets up 0.5 s after the Light has left it. **From the grab until it has given the things up, no Light stops it:** otherwise turning round would end every chase before it began |
| Sneaks | Walks to a player it sees, 10 far as in the table, and begins its warning within 1.5 |
| The grab | At the end of the 0.8 s, if you are still within 1.5. It is its hit, 26 in stage 2. **Who dodges it loses nothing** |
| What it takes | Coins or a material, an even chance if both are possible. **Material:** one kind at random, never a favourite, 3 of it, or fewer so that 1 stays in the bag. **Coins:** 5 times what it drops itself, so 30 in stage 2, but never the last one |
| Nothing to take, or missed | It giggles and runs all the same, for 3 s, and then rests |
| One at a time | While one Thief holds something of yours, no other grabs from you |
| Beaten | **Everything goes straight back to its owner,** into the bag, or to their feet if there is no room. This is "catch it"; the "more" is its own drops |
| Not beaten | After 12 s it gives up. Coins go straight back. The material falls at its feet, for anybody to pick up, if the owner is [near](#where-and-when-a-new-mob-comes); if not, it goes straight back too. In 12 s it can run 96 Blocks, and nobody should have to search for that |
| Taken away, the owner leaves, the World closes | Straight back to the owner |
| After giving up | Rests 10 s, then it may steal again |
| Drops | Coins, 1 to 3 buttons, Button Mice 1 in 10. No second thing |
| The thread | A Thief that is held [cannot run](#the-thread-on-a-mob) |

#### As the Dim falls

On the surface only; underground nothing changes. Seconds are counted from the start of the Dim, on the World's clock.

| When | At most near one player | One comes every | Mobs of the dark |
|---|---|---|---|
| second 0 | 3 | 15 s | no |
| second 10 | 4 | 12.7 s | no |
| second 15 | 4 | 11.5 s | **from now** |
| second 20 | 5 | 10.3 s | yes |
| second 30 | 5 | 8 s | yes |

The time between two shrinks evenly. Whoever is waiting for the next one never waits longer than the time that counts now. **At the first moment of the Bright** all numbers of the lit surface count at once. Nobody disappears: those above 3 stay until they are beaten or left behind, and no new one comes before there are fewer than 3.

**Mobs of the dark** (Moth Lamp and Button Thief) never come on the lit surface: only underground, and on the surface in the Dim or, once there is weather, in a Soot fog. One that is already there when it gets light stays until it is taken away as any other.

## 3. New ones, step by step

### Step 2: the Night of Lost Things

[Where the stall stands and the twins arrive](night-stall.md), including a full plot of five pairs.

The lost things are **not Mobs until they are cross.** Calm ones cannot be hurt: each blow pushes them 3 Blocks. 30 s without their twin, and an umbrella or a boot is cross. Beating it only calms it: it lies still for 2 s, and its 30 s begin again. It rolls its special thing at that moment, once for each thing and night.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Cross Boot** | 2 | 3 | small | 35 | 34 | 0.6 | 1.4 | 5, hops | The heel lifts and the lace whips; kicks 2 far and pushes you 4 | Jump, and hook its lace |
| **Cross Umbrella** | 2 | 3 | small | 35 | 34 | 0.7 | 1.2, stuck in the ground | 4, floating | Shuts with a snap and dives at 12, 9 far | One step aside |

| The calm ones | What they do |
|---|---|
| Glove | Walks on its fingers at 3. Holds on to your coat for 1 s: a third slower |
| Hat | Hops off at 6 when you come within 3 |
| Odd key | Rolls downhill, 7 at most. Hangs on to a thread that touches it |

| The night | Number |
|---|---|
| New pairs | One every 15, 10, 7.5 or 6 s for one to four players, the twins 12 to 30 Blocks apart. At most 5 pairs at once |
| How many | 20 pairs alone, 10 more for each friend: they have all come after 5 minutes. Then a new pair every 10 s, or in the time above if that is shorter |
| A pair counts | When the two touch, or stand within 1 Block for 0.5 s, **and a player brought them together:** a thread or a blow moved one of the two within the last 3 s. Otherwise they walk past each other |
| Carried and let go | It stands still for 8 s and looks round. While it waits it counts as moved by the player, and no longer: the 3 s are not added |
| Tickets | 1 for each player for a pair, 2 when two players brought the twins |
| The Other Boot | From a Cross Boot, 2 in 25, certain at the 25th |
| At the stall | One Outfit piece 5 tickets · The Other Boot 10 · *Odd Glove*, the pet, 15. Open until dawn, also after Lost Property. **In step 2 only The Other Boot is on sale:** Outfit pieces come in step 3, the pet in 4. Both hang there already with a card, "soon", and tickets keep for good |

### Step 3: the Glass Cave and the Sunk Ballroom

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Chime Mite** | 3 | 3 | swarm | 18 | 34 | 0.6 | 1.2 | 5, on walls too | Hangs like a crystal. **Hit one, and it rings: all within 6 leap where the sound was,** 5 far | Ring a crystal with your thread: those within 10 leap that way, and you stand elsewhere |

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Chime Mite | Glass | Gem: 1 in 20, with Luck | none |

- **The Sunk Ballroom** needs the Stand-in, which we build in step 8. **Until then Moth Lamps and Button Thieves live there,** in stage 3 numbers (70 health, 34).

### Step 5: the first strange nights

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Wax Dipper** | 5 | 2 | usual | 40 | 26 | 0.7 | 1.4 | 2 | Candle Works. Lowers its long ladle arm and flicks wax, 7 far: Stuck | A flame near it, and it goes soft: it cannot move for 3 s |
| **Tram Rider** | 5 | 4 | usual | 110 | 42 | 0.7 | 1.6 | 3; in his cart 14 | Old Tramway. Rings his bell and rushes past, 2 high | Jump on: he gets off politely, and the cart is yours |
| **Strongbox Walker** | 5 | 3 | large | 140 | heavy 68 | 0.9 | 2.2 | 2 | Bank Vault. Falls over forwards, 3 far | While it gets up its door is open. Shut, it takes only a quarter |
| **Tin Porter** | 5 | 3 | small | 35 | 34 | 0.6 | 1.6 | 4; runs away at 8 | Wheelhouse. Throws a suitcase 8 far, then runs and comes back with two others | Catch it with the thread before it has told anybody |

**Drip Night.** Stage 2, 60 drops with a wick. 5 at once alone, one new every 5 s: 30 small, 20 middle, 10 large.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Drop, small** | 5 | 2 | swarm | 10 | 26 | 0.5 | 1.0 | 4, hops | Hops on you, 2 far. Leaves 1 Block of wax | One blow of anything |
| **Drop, middle** | 5 | 2 | small | 20 | 26 | 0.6 | 1.2 | 3, hops | Hops 3 far. Leaves 2 Blocks | From above, on the wick: it goes out at once |
| **Drop, large** | 5 | 2 | usual | 40 | 26 | 0.7 | 1.6 | 2, hops | Hops 4 far and spreads 3 wide: Stuck. Leaves 4 Blocks | Step aside, then the wick |

**The size of Great-Uncle Gulp:** 1,050 health with 40 to 80 Blocks of wax lying, a quarter less with fewer, a quarter more with more. At most 200 Blocks of wax lie at once; the oldest melt.

**The Long Dim.** The Mobs of the place keep their own numbers. A fishing line brings up one of these in 1 catch of 5. One at a time for each line.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Sunday Suit** | 5 | 3 | usual | 70 | 34 | 0.7 | 1.4 | 3 | Opens its arms stiffly and slams them shut, 2 far | It cannot bend: one Block down, and it falls over for 2 s |
| **Bath Plug** | 5 | 3 | small | 35 | 34 | 0.8 | 1.8 | 5, on its chain | Its ring takes your foot, and it pulls you into the water at 3 a second | Pull against it with the thread: out it comes, and the pool runs empty for a moment |
| **Wet Blanket** | 5 | 3 | large | 140 | 17 | 0.8 | 2.0 | 2, floating | Lies down on the brightest light within 16. A lamp goes out. A player: Faint and Wet | A lamp as bait. While it lies on it, it sees nothing |

Each Mob beaten moves the hand on by 6 seconds, one of these three by 20. The *Night Badge*: 8% more damage in the Dim, an Accessory (trade).

**Toy March.** Stage 3, 90 soldiers: 40 Riflemen, 20 Lancers, 15 Cooks, 15 Sappers, in rows of 6. The next row comes when 3 of the last are left, or after 20 s.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Flag Bearer** | 5 | 3 | small | 35 | 34 | 0.6 | 1.2 | 5; runs away at 8 | Alone on the surface by day, one in a screen at most. Pokes 2 far with a flag | He has the buttons for the tin drum |
| **Rifleman** | 5 | 3 | small | 35 | 34 | 0.7 | 2.2 | 3 | The whole row fires on one beat: corks, 14 far at 14 | Jump on the beat |
| **Lancer** | 5 | 3 | usual | 70 | 34 | 0.8 | 1.8 | 5 | Rushes 10 at 13, and cannot turn | A ditch 2 wide |
| **Cook** | 5 | 3 | small | 35 | 34 | 0.8 | 2.4 | 3 | Soup in a high arc, 9 far, a puddle 3 wide for 3 s: Burning | Walk in under the arc |
| **Sapper** | 5 | 3 | usual | 70 | 34 | 0.6 | 1.4 | 4 | Leans a ladder against your wall, up to 8 high, in 3 s. Hits with his spade, 2 far | Knock the ladder over: all on it lie for 2 s |

| The drum | Number |
|---|---|
| A beat | 0.75 s. Soldiers step, turn and strike only on it |
| Within 15 Blocks of the cart | They strike on every second beat; further off on every fourth |
| Further than 30 | They hear nothing and walk straight on |
| Your own drumming | One blow on the drum: 10 s to your beat. Then 10 s in which he does not let you |
| Untying the small drummer | From the 45th soldier on: hold the thread on the knot for 3 s |

**Opening Night.** The Critics are the same in all three plays, with the numbers of the play's stage: 2, 6 and 8. Here stage 2.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Cabbage Thrower** | 5 | 2 | small | 20 | 26 | 0.6 | 1.6 | 3 | A cabbage, 12 far at 9. Takes 5 courage | Bat it back: he claps at once |
| **Rattler** | 5 | 2 | usual | 40 | 26 | 0.7 | 2.0 | 4 | Whirls his rattle for 2 s, 4 around him. Takes 3 courage a second within 6 of the puppet | Pull him away by the collar |
| **Cougher** | 5 | 2 | large | 80 | heavy 52 | 0.9 | 2.4 | 2 | A cough like a gust, 5 far. Takes 15 courage and knocks over one prop | From behind. He has to breathe in first |
| **Opera Glass** | 5 | 2 | small | 20 | 13 | 0.5 | 1.2 | 5, floating | Looks at somebody: all others aim there. A thin beam, 10 far | First of all |

| | A Comedy · step 5 | A Tragedy · step 7 | The Grand Opera · step 8 |
|---|---|---|---|
| **Critics in each act,** alone | 10 · 14 · 18 | 14 · 18 · 22 · 26 · 30 | 18 · 22 · 26 · 30 · 34 · 38 · 42 |
| **The puppet's courage** | 100 | 200 | 300 |
| **Courage comes back** | 1 for each Critic sent home, 30 at the end of an act | 1, and 60 | 1, and 90 |
| **A hit on its courage** | as in the table | twice | three times |
| **Claps, about** | 170 | 390 | 830 |

- **Claps:** 2 for a small Critic, 3 for a usual one, 6 for a large one, 40, 60 and 100 for the three stars. Each player has the full number. You begin each evening with 30.
- **Between the acts** 20 s. Each friend brings half as many Critics again, as in all Events.

| Prop | Claps; for its own Class | What it does (stage 2; later as the stage's weapon grows) | Second size, from A Tragedy on |
|---|---|---|---|
| **Trapdoor** (Steel) | 20; 13 | Three fall in, are gone for 5 s and come back with half their health. Every 8 s | Five, every 6 s |
| **Spotlight** (Shot) | 25; 17 | 12 damage a second on one Critic, 14 far. Burning | Two at once |
| **Smoke Pot** (Spark) | 15; 10 | 8 Blocks wide, everybody in it half as fast, for 15 s, every 20 s | 12 wide, 20 s |
| **Cardboard Hero** (Flock) | 10; 7 | 120 health, Critics within 8 throw at him first | 240 health, and he gets up once |

| Cue's shelves, paid in Claps | |
|---|---|
| **First,** after A Comedy | Each of the four props to take home 40 · *Stage Plan* 60 · *Back Stove* 120 · red curtain or footlights 20 |
| **Second,** after A Tragedy | Each prop of the second size 100 · *Costume Trunk* 150 · Stage Outfit 120 |
| **Third,** after The Grand Opera | Each prop of a third size (half as strong again as the second) 250 · *Curtain Rope* 300 · the box seat 200 |

The theatre itself costs 360 coins (60 Mobs' worth of stage 2). **At home a prop is a helper that stays in one place:** one helper key, and the 30% of every helper, so the Spotlight does exactly that and the others help in their own way.

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Wax Dipper | Candle wax | Lamp oil | from step 6 on *Butter Dish*, 1 in 50 |
| Tram Rider | Wheel part | Old rail | *Buffers*, 1 in 25 |
| Strongbox Walker | Cog | Gem | none; five times the coins |
| Tin Porter | Cog | Button | none |
| Drops of Drip Night | Candle wax | Lamp oil | none |
| Sunday Suit | Felt | Homesick worm | *Night Badge*, 1 in 12, certain at the 25th |
| Bath Plug | Lead pipe | Homesick worm | *Night Badge*, the same count |
| Wet Blanket | Felt | Homesick worm | *Night Badge*, the same count |
| Flag Bearer, and the four soldiers | Tin button | Felt | none |
| Critics | none | none | none; they give Claps |

### Step 6: when the water has dropped

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Wreck Lamp** | 6 | 3 | usual | 70 | 34 | 0.7 | 1.6 | 2, floating | Wave's Foot, in the Dim. Shines like a street lamp and drifts away as you come. Then its cage snaps shut, 2 far | A true lamp has a post. Put your own beside it, and it is ashamed and shows itself |
| **Stranded Crew** | 6 | 6 | usual | 250 | 82 | 0.7 | 1.4 | 4, three in step | Wave's Foot, after the Turning Point. Three row on dry land; the oars sweep 3 far | Hit the one who counts, and the others lose the beat for 3 s |
| **Paper Clerk** | 6 | 5 | usual | 160 | 60 | 0.6 | 1.6 | 4 | Locked Library. Throws three forms, 12 far at 12, one after the other | Catch a form with the thread, and he has to file it: 4 s |

**All Aboard.** Stage 6, 100 crew on five ships: 10 Deck Hands, 6 Boarders and 4 Gunners on each. Alone three ships, so 60, and at most 5 at once near you.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Deck Hand** | 6 | 6 | usual | 250 | 82 | 0.6 | 1.4 | 5 | Claps shut like the deck chair it is, 2 far, and holds you for 0.5 s | Hit it while it is folded: it stays so for 3 s |
| **Boarder** | 6 | 6 | small | 125 | 82 | 0.7 | 1.4 | 5, floating down from 12 up | Shuts the umbrella and dives at 14 | The thread on the handle: you have a parachute |
| **Gunner** | 6 | 6 | usual | 250 | heavy 164 | 0.9 | 2.4 | 2 | Fires crockery in an arc, 16 far, 2 around it | Teapots can be batted back |

| All Aboard | Number |
|---|---|
| A ship | Won when its crew is gone and somebody holds the wheel for 3 s. It sails 6 a second. Up to 14 × 8 Blocks |
| **The crockery cannon** | A machine and a placed thing. By hand or by a thread: one shot every 2 s, 0.6 s of start, 20 far, 2 around it, twice the blow of the stage's weapon: 112 in stage 6. It eats 1 brick for 5 shots. Hurts no player and breaks no Block |
| Where it comes from | One stands on the first ship that you win, surely. Mizzen sells more, 60 Mobs' worth: 1,680 coins |

**One new move for each older Mob, after the Turning Point** (step 6). Same health, hit and drops; each has the warning it always had, and the new part another 0.5 s of its own.

| Mob | Its new move |
|---|---|
| Trundler | Two couple together, and the second rushes 0.5 s after the first |
| Wick Snipper | Having cut your thread, it swings on the loose end |
| Downpipe | The ball leaves a puddle for 5 s: Wet |
| Silt Diver | Dives in again at once and comes up a second time |
| Moth Lamp | Its moths turn back once |
| Button Thief | Throws a button behind it: Slipping, 1 Block wide |
| Lost Postman | Registered: the third letter turns towards you |
| Salvage Crane | Drags a crate up from the sea and drops it, 2 × 2 |
| Oiler (**Iron Oiler**) | Its trail stays for 12 s, and its cap must be knocked off before it takes full harm: 2 hits |
| Stilt Wheel | After the stamp a kick to the side, 3 far |
| Strongbox Walker | Lying there, its clasp rattles and the edge of its door glows in a danger colour, **0.6 s**. Then the door flies open, 2 far: no harm of its own, but you are Open for 3 s. Step back, then hit the open door |
| Tin Snapper (**Lamp Snapper**) | Hangs its lamp above the water as a lure; it looks like a find |
| Frost Porter (**Black Ice Porter**) | The crate slides on for 8 Blocks |
| Angry Gardener | Throws a pot: a root ladder grows that blocks the way for 4 s |
| Kite Warden | A second, small kite that comes 1 s later |
| Hush Figure | Two hold hands: both must be in the light |
| Scaler, Hinge Hound | Lets a bucket fall first · Bounds twice |
| Furnace Cook (**Hurried Cook**, in the Hurry) | Pours to both sides |

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Wreck Lamp | Lamp oil | Sea glass | none |
| Stranded Crew | Sea glass | Fishing bait | none |
| Paper Clerk | Paper wing | Stamp | none |
| Deck Hand | Timber | Felt | none |
| Boarder | Felt | Claim ticket | none |
| Gunner | Brick | Cog | none |

### Step 7: high wind, and the Library at night

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Kite Flock** | 7 | 5 | swarm | 40 | 60 | 0.7 | 1.2 | 8, floating | Windy Roofs. Six turn together, and one after the other dives 6 | A gap in a wall: they come through in a row |
| **Magpie Kite** | 7 | 5 | small | 80 | 60 | 0.6 | 1.4 | 9, floating | Windy Roofs. Dives for a dropped find, takes it and pecks who is in the way | It has a string. Whoever holds it gets everything back |
| **Seed Spitter** | 7 | 6 | small | 125 | 82 | 0.6 | 1.6 | rooted | Wild Glasshouse, in the Dim. Five seeds, 40 degrees wide, 10 far at 12 | It turns slowly: walk round it |

**The Locked Library's night shift** (7b, after Late Bloomer). The deep shelves open. In the Bright and in the Dim the same four are at work there, stage 7. They leave **night ink**, a new material ([what it makes](crafting-and-home.md#6-everything-else-you-can-make)).

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Night Clerk** | 7 | 7 | usual | 390 | 100 | 0.6 | 1.4 | 5 | Reads out who you are, then crosses your name off the list with a pen, 4 far | Put your lamp away: he cannot read, and looks for his glasses for 3 s |
| **Runaway Ladder** | 7 | 7 | large | 780 | heavy 200 | 0.9 | 2.2 | 3; rushes at 15 | Rolls along the shelves on its rail, 14 far, and rakes everything | Climb it. It brings you to the top shelf |
| **Loose Pages** | 7 | 7 | swarm | 98 | 100 | 0.6 | 1.2 | 7, floating | Eight pages. When they have gathered into a book, it snaps shut, 3 far | Hit one early, and the book has a gap: stand there |
| **Ink Blot** | 7 | 7 | small | 195 | 50 | 0.7 | 1.8 | 6, along any surface | Runs up you: Faint, and your Light does not fill for 4 s | A lit lamp dries it: half as fast, twice the harm |

| Of night ink | What it does |
|---|---|
| **Ink lamp** | Lights 10 Blocks for you, but Mobs do not see it: they still appear in its light, and your Light round it does not call them. For hunting. It never counts as light for a house |
| **An upgrade without clock silver** | One weapon or piece to stage 7, as with clock silver. So who likes books need not dig |
| **Night shelf** | A shelf whose books put themselves in order |

**Visiting Day** (7b). Stage 7: every visitor has 390 health and hits for 100, whatever it is elsewhere, and the warnings it always has. 120 visitors, so 60 pairs. Alone two pairs at once, two more for each friend. **Taken apart** means 8 Blocks away from each other: then both stand still for 2 s, once in 6 s.

| # | The pair | What they do together | How to take them apart |
|---|---|---|---|
| 1 | Downpipe and Moth Lamp | He holds her up: the moths come from 6 higher | Knock him over, and she sinks |
| 2 | Oiler and Trundler | The cart rushes twice as far on the oil | A Block on the trail |
| 3 | Kite Warden and Button Thief | The thief hangs on the string and grabs from above | Cut the string: both fall |
| 4 | Silt Diver and Angry Gardener | He digs her bed under your feet; there she lunges | Firm ground |
| 5 | Lost Postman and Frost Porter | The letters are in the ice crate: it bursts into three | Dash under the crate and pull the postman |
| 6 | Tin Snapper and Salvage Crane | The crane swings the Snapper on its magnet | Take the magnet with your thread |
| 7 | Wick Snipper and Scaler | She cuts your thread, he scrapes the ledge | Hook his rope: he comes along |
| 8 | Stilt Wheel and Furnace Cook | He pours from up there, in a line | Pull the planted leg |
| 9 | Hinge Hound and Night Clerk | The dog fetches whoever is on the list | Throw it something to fetch: a pot will do |
| 10 | Humming Top and Paper Clerk | The top throws the forms round in a ring | Hold the key of the top |
| 11 | Salt Rake and Wax Dipper | Salt in the wax: the line is Slipping and Stuck in turn | Fire on the line |
| 12 | Latecomer and Hush Figure | He was there a second ago, she never moves: you cannot look at both | Light on her, then walk in a circle round him |

In a Hush World Hinge Hound and Scaler come as guests all the same: it is Visiting Day. **Half an hour:** 1 in 20 from a pair beaten within 3 s of each other, with Luck, certain at the 40th such pair.

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Kite Flock | Paper wing | Long string | none |
| Magpie Kite | Kite cloth | Vane feather | none; and all it ever took |
| Seed Spitter | Seed | Rootfruit | none |
| Night Clerk | Night ink | Stamp | none |
| Runaway Ladder | Night ink | Living wood | none |
| Loose Pages | Night ink | Paper wing | none |
| Ink Blot | Night ink | Glass | none |

Visitors drop what they drop at home, their special thing twice as often.

### Step 8a: the last raids

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Brass Moon** | 8 | 8 | usual | 550 | 120 | 0.7 | 1.6 | 6, round a middle | Star Machine. Leaves its ring and rolls straight through the room, 20 far at 14 | Pull it a ring further in: it runs into the next one |
| **Surveyor** | 8 | 8 | usual | 550 | none | – | – | 4; with its notes 8 | Measures you for 6 s, then makes for the edge of the screen | The notebook: a tap of the thread |
| **Tape Man** | 8 | 8 | small | 275 | 120 | 0.8 | 1.6 | 5, in twos | A tape between the two, 14 long at most: on the next beat it strikes everything on it | Cut it, or swing through: both lie for 3 s |
| **Inspector's Plumb Bob** | 8 | 8 | small | 275 | heavy 240 | 0.9 | 2.0 | 7, floating | Hangs 8 above you, swings out and drops | It stands still first. Then you do not |
| **Folding Rule** | 8 | 8 | usual | 550 | 120 | 0.7 | 1.4 | 3; stretched 18 | Folds up, then shoots out 12 far in one line | Off the line. Unfolded it cannot turn |
| **Stamper** | 8 | 8 | large | 1,100 | 120 | 0.7 | 1.8 | 3 | Behind a shield of forms. Stamps 2 far: your next attack comes 1 s late | From above or behind. Fire eats the forms |

**The Inspection:** 130: 50 Tape Men, 25 Plumb Bobs, 30 Folding Rules, 25 Stampers. Long Division comes at the 100th. The Surveyor: 1 Bright in 4, only one, gone after 90 s.

**The Quarters.** Stage 8, 7 at once near one player. Rules and count: [the Event](more-bosses-and-events.md#the-quarters).

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Pole Guard** | 8 | 8 | usual | 550 | 120 | 0.7 | 1.4 | 4 | Steel. Keeps you off with a pole, 4 far | Inside the pole he is helpless |
| **Cannonball Dancer** | 8 | 8 | large | 1,100 | heavy 240 | 0.9 | 2.0 | 8, on her ball | Steel. Rolls 12 along the ledge | Hit the ball away from under her |
| **Boxer on a spring** | 8 | 8 | small | 275 | 120 | 0.5 | 1.0 | rooted; leaps 6 | Steel. Two quick blows, 2 far | After the second he wobbles |
| **Clay Bird** | 8 | 8 | swarm | 138 | 120 | 0.6 | 1.0 | 12, in an arc | Shot. Flies out in pairs and bursts, 2 around it | Shoot where it will be |
| **Weather Hen** | 8 | 8 | usual | 550 | 120 | 0.8 | 1.8 | rooted, turns | Shot. A gust and a feather, 18 far, always with the wind | From the side the tail points to |
| **Glass Rider** | 8 | 8 | usual | 550 | heavy 240 | 0.9 | 2.0 | 6; rushes at 16 | Shot. Lance down, across from island to island | He shines before he comes. One shot in the glass horse, and he walks |
| **Snuffer** | 8 | 8 | usual | 550 | 60 | 0.8 | 1.6 | 4 | Spark. A little hat on a stick, 3 far: takes 3 Light from you | Give it a flame on the wall to put out |
| **Smoke Ring** | 8 | 8 | small | 275 | 120 | 0.7 | 1.4 | 5, floating | Spark. Lies round you and pulls tight, 4 wide | Up through the middle |
| **Dim Bulb** | 8 | 8 | small | 275 | 120 | 0.6 | 1.2 | 3 | Spark. In your light it glows brighter for 3 s and bursts, 3 around it | Light it, and leave it with its friends |
| **Dog Catcher** | 8 | 8 | usual | 550 | 120 | 0.7 | 1.6 | 5 | Flock. A net, 6 far: a helper is in the bag for 5 s | Beat him: the helper comes out angry, twice as strong for 5 s |
| **Magnet** | 8 | 8 | large | 1,100 | 120 | 0.8 | 1.8 | 2 | Flock. Pulls helpers and you 6 closer, then claps shut | Give it something iron: a trap, a cart, a Block |
| **Brass Nanny** | 8 | 8 | large | 1,100 | 60 | 0.8 | 2.0 | 3 | Flock. Puts the nearest helper to bed for 8 s and sings | Pull off the blanket |

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Brass Moon | Star gear | Brass Moon | none |
| Surveyor | Brass bar | Stamp | none |
| The four Inspectors | Cog | Brass bar | *Tape Measure* from Tape Men, 1 in 25 |
| The twelve of The Quarters | Star gear | Lamp oil | none; quarters come from the bell |

### Step 8b: the great nights

**The Fair Has Come.** Stage 7.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Tin Duck** | 8 | 7 | small | 195 | 100 | 0.6 | 1.4 | 6, five in a row | The row swims past you and pecks, one after the other | Hit it exactly once: it flips over and comes back the other way, into the row |
| **Coconut** | 8 | 7 | swarm | 98 | 100 | 0.5 | 1.0 | 4, rolls | Throws itself, 8 far | Bat it back at the others |
| **Mirror Person, wide, tall or upside down** | 8 | 7 | usual | 390 | 100 | 0.7 | 1.6 | 5 | Wide: rolls 6. Tall: a slap from 5 above. Upside down: walks on the ceiling and drops | A Block shows it its true shape, and it shrinks to small |

| The Fair | Number |
|---|---|
| Points a wave needs, alone | 80 for the first, 10 more for each further one: 220 for the 15th, 2,250 together. Each friend adds half |
| A Mob is worth | swarm 5, small 10, usual 15; Give and Take and Cartwheel 100 |
| A **new** trick | Twice the points. New is what nobody did in the last 20 s |
| The same again | Full, then three quarters, half, and a quarter from the fourth on |
| Tricks that are told apart | From above (5 Blocks or more) · its own weight · a trap or machine · two at once · a friend's thread · off a swing · batted back · each Class · with a Block |
| Give and Take, Cartwheel | Waves 5 and 10 one each; from 13 on both; 15: two of each |

| Shelf | From | You choose one |
|---|---|---|
| Lowest | 500 points | 3 small Luck potions · 100 special shots of one kind · a balloon on your thread (it lifts nothing) · toy furniture |
| Middle | 1,200 | A shooting gallery for your Base with three Tin Ducks · a fair Outfit piece · 1 half an hour · 10 half tickets · the [*Runaway Broom*](gear-and-growing.md#something-to-ride) |
| **Top** | wave 15 | **The Big Bear:** a cuddly bear 6 × 6 Blocks large. Its lap is a bed, and it counts as light, table and chair. Or 1 hour |

After wave 15 it goes on with the 15th for the score, and each further 500 points give one more from the lowest shelf.

**Last Shopping Night.** Stage 7, floors 11 to 20 stage 8 numbers for the hits. 10 goods on the first floor, one more on each: 29 on the 20th. Each friend adds half.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Saucepan** | 8 | 7 | small | 195 | 100 | 0.6 | 1.2 | 6, hops | Claps its lid, 2 far. Hot from floor 11 on: Burning | Hit the lid shut: it cannot see |
| **Pillow** | 8 | 7 | usual | 390 | 50 | 0.8 | 1.8 | 4, floating | Lies on your face: half as fast for 3 s | A blow from below. It bursts, and feathers hide you for 3 s |
| **Rake** | 8 | 7 | usual | 390 | heavy 200 | 0.8 | 2.0 | 5 | Lies flat. Steps up when somebody passes, 2 far | Let a Teddy step on it |
| **Teddy** | 8 | 7 | large | 780 | 100 | 0.8 | 1.8 | 3 | A hug, 2 far: holds you for 1 s. Jump twice | It hugs whatever stands in front: push it a Rake |
| **Shoe, in pairs** | 8 | 7 | swarm | 98 | 100 | 0.5 | 0.8 | 7, hops | Left kicks, then right 0.4 s later | Without the other one it only stands there |
| **Standing Lamp** | 8 | 7 | usual | 390 | 100 | 0.7 | 1.6 | 2 | A beam 12 far that turns slowly for 2 s | Its switch: a tap of the thread |

| Floor | Goods | Floor | Goods |
|---|---|---|---|
| 1 Kitchen | Saucepans | 11 Hot kitchen | Hot Saucepans, Standing Lamps |
| 2 Beds | Pillows | 12 Wedding | Pillows, Shoes |
| 3 Garden | Rakes | **13 Toys, large** | **One Note Less** |
| 4 Toys | Teddies | 14 Hats | All that wear one: every Mob here has a hat, first hit knocks it off |
| 5 Shoes | Shoes in pairs | 15 Winter garden | Rakes, Teddies |
| 6 Lamps | Standing Lamps | 16 Dark lamps | Standing Lamps, no other light |
| **7 Clothes** | **Between the Wings** | 17 Sports shoes | Shoes, half as fast again |
| 8 Camping | Pillows, Saucepans | 18 Returns | What you beat most tonight |
| 9 Nursery | Teddies, Standing Lamps | 19 Stocktaking | All six kinds |
| 10 Hardware | Rakes, Shoes | **20 Office** | **What's Yours** |

| From the shelf, one between two floors, for this night | |
|---|---|
| **Pan** | Stops one blow, whole. Then it has a dent |
| **Mattress** | You bounce 6 up wherever you land hard |
| **Garden hose** | 10 more reach for the thread, and it squirts: Wet |
| **A very good hat** | Mobs take you for a customer until you have hit three times on a floor |
| **Roller skates** | Run 13 a second, stop badly |
| **Alarm clock** | Rings before every heavy hit, 0.5 s earlier than its warning |
| **Tea set** | 3 heals of a fifth of your health, without Light |
| **Rubber boots** | No Slipping, Stuck or Wet |
| **Magnifying glass** | Clean Hits do three quarters more, not half |
| **Shopping basket** | One place more to wear an Accessory from your bag |
| **String of lights** | 2 Light back for every 10 goods sent home |
| **Umbrella** | Fall slowly while you hold jump |

Three of the twelve are offered to each player, never one they have. The *Loyalty Card* (from the roof, once) keeps one for good, and you may change it after every later roof.

| Rewards by floor | |
|---|---|
| 7, 13, 20 | What the three carry, and *Half an hour*: 1, 1 and 2 |
| Every 5th | A piece of furniture of a floor you were on |
| The roof | The *Loyalty Card*; later 1 hour |

**Snowed Under.** Stage 6, 80 figures on sledges, four on each.

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Snow Figure** | 8 | 6 | small | 125 | 82 | 0.6 | 1.4 | uphill 2, level 5, downhill 16 | The sledge rushes; on foot it throws a snowball, 10 far at 12: Cold | The hat. One hit on it, and all is only snow |

On their own feet uphill they do nothing but climb. Beside a fire they melt in 4 s. Every tenth wears a hat that one of you once lost. How it starts and ends: [the Event](more-bosses-and-events.md#snowed-under).

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Mobs of the Fair | Tin button | Half ticket | none |
| Goods of the store | Timber | Felt | none |
| Snow Figure | Ice Block | Button | a lost hat (Outfit), 1 in 25 |

## 4. The ten mini bosses in numbers

Health, looks and ideas: [the list](more-bosses-and-events.md#4-mini-bosses). First attack 1.5 s after it comes, 1 s of rest after each. The three we had before stand [below](#the-three-from-before).

| Boss | Attack | Warning, s | Damage | Size and speed | Open, s |
|---|---|---|---|---|---|
| Quick Study | The move of the last Critic | 0.7 | 26 | As that one, half as large again | 1.4 |
| Quick Study | Treads on its own skin | 0.8 | heavy 52 | Falls forward, 3 far | 2.5 |
| The Heavy | The long note | 0.8 | none | For 4 s it pushes everything away at 8 a second, 10 around him | 0 |
| The Heavy | Breath, and a blow of the fist | 0.9, he breathes in | heavy 164 | 3 far. He can be reached only now | 2.0 |
| The Heavy | Bristles | 0.7 | 82 | Six, 60 degrees wide, at 12 | 1.0 |
| The Diva | Roses | 0.6 | 120 | Five, 12 far, they stick for 4 s; a thorn costs 40 | 1.0 |
| The Diva | Chandelier | 1.0 | heavy 240 | 6 wide, at your place | 1.5 |
| The Diva | High note, without ropes | 0.9 | 120 | A ring 14 wide at 10 a second | 2.0 |
| The Broadside | Rear holes | 0.9 | heavy 164 | One ball, low, at 8, 2 around it | 0.8 |
| The Broadside | Front holes | 0.6 | 82 | Four, high, at 16, 0.2 s apart | 0.8 |
| The Broadside | Tail | 0.8 | heavy 164 | Slaps down, for those who stand on its back | 2.0 |
| Give and Take | Bellow | 0.8 | heavy 200 | Your last blow comes back: up to one stage's blow a small one of 50, up to two 100, over that heavy. A ring 5 around it | 1.6 |
| Give and Take | Forehead | 0.9 | heavy 200 | 4 far, 3 wide | 2.0 |
| Cartwheel | Turns over | 1.0 | heavy 200 | 10 high, 16 far at 9 | 1.5 |
| Cartwheel | The top arm opens | 0.6 | none | One Mob of the Fair, every 5 s, 4 at once at most | 0 |
| Between the Wings | Breathes in | 1.0 | 50 | Draws in from 10, 10 s in another skin | 1.5 |
| Between the Wings | Wings | 0.7 | 100 | Both clap, 4 far | 1.4 |
| Between the Wings | Old skins | 0.6 | 100 | Six, out and back, 10 far at 12 | 1.0 |
| One Note Less | Jumps out | 0.8, the tune | heavy 200 | 6 far, where its hole opens. Each time one note sooner, never under 0.8 s | 2.0 |
| One Note Less | Hops | 0.7 | 100 | Bounces three times, 6 high | 1.2 |
| What's Yours | Feathers | 0.6 | none | Four, at 14. A Block with one jumps at you: 60. Off after 8 s or by a tap | 1.0 |
| What's Yours | Beak | 0.9 | heavy 240 | Shoots forward, 8 far | 1.8 |
| What's Yours | Call | 1.0 | 120 | All that has a feather flies to one spot | 1.5 |
| Long Division | Unfolds | 1.0, the angle | heavy 240 | 24 long, 1 wide, falls along the line it shows | 1.4 |
| Long Division | Folds up | 0.9 | 120 | Who is between two joints. Then it lies still | 2.5 |

| Mini boss | Always, for each player | Its special thing, odds |
|---|---|---|
| Quick Study | 40 Claps | *Quick Change*, 1 in 4, certain at the 8th |
| The Heavy | 60 Claps | *Deep Breath*, 1 in 4, certain at the 8th |
| The Diva | 100 Claps | *Bouquet*, 1 in 4, certain at the 8th |
| The Broadside | 20 Mobs' worth, 6 thunder tin | *Grand Entrance*, 1 in 4, certain at the 8th |
| Give and Take | 20 Mobs' worth, 3 half tickets | *Gold Star* 1 in 8, *Fuse* (Line) 1 in 8, each certain at the 16th |
| Cartwheel | 20 Mobs' worth, 3 half tickets | *Front Seat*, 1 in 8, certain at the 16th |
| Between the Wings | 20 Mobs' worth, an Outfit piece | *Winter Coat*, 1 in 4, certain at the 8th |
| One Note Less | 20 Mobs' worth, 3 tight springs | *Spring Heels*, 1 in 4, certain at the 8th |
| What's Yours | 30 Mobs' worth, 1 half an hour | *Everything Must Go*, 1 in 4, certain at the 8th |
| Long Division | 30 Mobs' worth, 5 dawn metal | *Rule of Thumb*, 1 in 4, certain at the 8th; *Long Drill* and *Long Trowel*, 1 in 5 each, certain at the 10th |

### The three from before

Added on 2026-12-24, first guesses, not played. Looks, ideas and drops: [filling the gaps](filling-gaps.md#three-mini-bosses-with-one-line-each). **The Green Mother** was the Head Gardener until 2026-12-25; [her body and her Event](more-bosses-and-events.md#4-mini-bosses) are new, the numbers are not.

| Boss | Attack | Warning, s | Damage | Size and speed | Open, s |
|---|---|---|---|---|---|
| Night Cart | Rush | 0.6 | 34 | The whole train, 3 high, 14 far at 10 a second | 1.2; after a wall 2.4 |
| Night Cart | Whip | 0.8 | heavy 68 | The last cart swings out, 5 around the bend | 1.6 |
| Green Mother | Sow | 0.7 | none | Three seeds, 8 far. Each is a plant after 2 s | 1.5 |
| Green Mother | Water | 0.8 | none | An arc 8 long: the plants in it strike twice as often for 5 s | 1.5 |
| Green Mother | A plant snaps | 0.6 | 82 | 2 around it | 1.0 |
| Green Mother | A plant reaches | 0.7 | 82 | A tendril 6 long, 1 wide | 1.0 |
| Green Mother | A plant rolls | 0.8 | heavy 164 | 2 high, 10 far at 9 a second, then it is gone | 0 |

- **Night Cart:** each cart you beat makes the rest a tenth faster, so the last one goes at 14. Uncoupled, both halves stay apart for 8 s.
- **Green Mother:** three plants at once, one more for each friend, 250 health each. Pulled out in its first 2 s and thrown, a plant does 112 to it: two blows of the stage.

**The Shrine Guard** has the stage of the place where it sits, so its hits are given as kinds: normal and heavy are [the stage's own](balance.md).

| Its attack | Warning, s | Damage | Size and speed | Open, s |
|---|---|---|---|---|
| Tool: pick | 0.8 | normal | 3 far; digs a pit 3 wide and 2 deep, whole again after the fight | 1.4 |
| Tool: hammer | 0.8 | heavy | 3 wide in front of it; a slope rises there for 5 s | 1.6 |
| Tool: bucket | 0.8 | half of normal | A wave 1 high, 8 far at 8 a second. Wet | 1.4 |
| Shh | 0.6 | none | Pushes you 4 Blocks away | 1.0 |

It uses only the tool of its own figure. Without the tool (3 s, by the thread) it has only Shh.

## 5. What I doubt

1. **About 60 Mobs in this sheet.** Many share a body: three drops, four soldiers, six goods. If time is short, build the first two kinds of each Event and stop there.
2. **Opening Night's courage** is worked out from nothing but the length of an act. It is the first thing to play and change.
3. **The points of the Fair** believe that one player sends home about 15 small Mobs in 36 s. That is a guess.
4. **Holding hits** (Deck Hand, Teddy) take control away for up to a second. With seven at once that may annoy. At most one may hold you in 5 s.
5. **Old Mobs keep their health after the Turning Point** and get only a new move. By then your weapon is three stages further, so they fall in one or two blows. That is meant: you feel how far you came. If the upper World gets dull, give them the numbers of stage 5.
6. **The Night Clerk** asks for your lamp to be put away, in a dark place. Fun or unfair? Try it in grey boxes.
