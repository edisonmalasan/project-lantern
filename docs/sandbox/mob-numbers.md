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

## 3. New ones, step by step

### Step 2: the Night of Lost Things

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
| New pairs | One every 15 s, the twins 12 to 30 Blocks apart. At most 5 pairs at once |
| How many | 20 pairs alone, 10 more for each friend, and then a new pair every 10 s |
| A pair counts | When the two touch, or stand within 1 Block for 0.5 s |
| Tickets | 1 for each player for a pair, 2 when two players brought the twins |
| The Other Boot | From a Cross Boot, 2 in 25, certain at the 25th |
| At the stall | One Outfit piece 5 tickets · The Other Boot 10 · *Odd Glove*, the pet, 15. Open until dawn, also after Lost Property |

### Step 3: the Glass Cave and the Sunk Ballroom

| Mob | Step | Stage | Size | Health | Hit | Warning, s | Rest, s | Speed | Its attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|---|
| **Chime Mite** | 3 | 3 | swarm | 18 | 34 | 0.6 | 1.2 | 5, on walls too | Hangs like a crystal. **Hit one, and it rings: all within 6 leap where the sound was,** 5 far | Ring a crystal with your thread: they leap there, and you stand elsewhere |

| Mob | Always | Second thing | Special thing, odds |
|---|---|---|---|
| Chime Mite | Glass | Gem: 1 in 20, with Luck | none |

- **The Sunk Ballroom** needs the Stand-in, which we build in step 8. **Until then Moth Lamps and Button Thieves live there,** in stage 3 numbers (70 health, 34).
