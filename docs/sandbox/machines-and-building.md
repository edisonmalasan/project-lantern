# Machines, building and games in the World

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the Level Designer for sections 9 and 10 of [QA's strict check](coverage-user-list.md). **Nothing here is built, and every number is a guess.** It replaces section 4 of [events and places](events-and-places.md) where they differ. Names are working names. The Game Designer sets recipe amounts.

## 1. Signals

**Our wire is the thread.** A machine is rules on a graph, with no engine physics, so every line here can be a test.

### The pieces

| Thing | Rule |
|---|---|
| **Part** | A thing in a Spot with an output, inputs or both |
| **Pin** | A brass corner for threads. It passes a signal at once |
| **Thread** | Goes **from** one part or pin **to** another, straight, at most 16 long (`dx² + dy² ≤ 256`). Blocks do not stop it. It goes when either end is removed |
| **Channel** | Each thread is one of **four**: plain, knotted, beaded, twisted, told apart by shape, never only by colour |
| **Crossing** | Threads that cross never join. At a pin only threads of the **same channel** join, so one pin can carry all four past each other |
| **Level** | A thread is **lit** or **dark**. An input is lit if **any** thread into it is lit |

A part takes all channels alike. Channels are for telling circuits apart and sharing pins.

### The tick

**20 ticks a second,** on the Host. In each tick, in this order:

1. **Read:** plates and sensors look at the World; presses that arrived since the last tick are taken; timers count one.
2. **Gates:** every gate works from the levels of the **tick before**. So each gate delays by one tick; threads and pins delay nothing.
3. **Act:** receivers, in this order: switched Blocks and shutters, pumps, teleporters, traps, statues, lamps and music. Within a kind: lower `y` first, then lower `x`.

Some receivers **follow** the level (lit means on). Some act on the **rise**, the tick where the input goes from dark to lit.

### Loops and limits

| Limit | Number |
|---|---|
| An output may change | once every 2 ticks (10 times a second), so a loop of gates blinks and never hangs |
| Gates worked out in a tick, whole World | 500 |
| Receivers acting in a tick | 200. The rest wait in the same order for the next tick |
| Parts in one circuit | 200 |
| Parts in a World | 4,000 |

A circuit runs only while all of it is near a player. Asleep, it keeps its levels; waking makes no rise and catches nothing up.

### Laying and seeing

- **One thread:** hold the thread, aim at a part, **use** (left mouse, RT); aim at the next, use. The Tether lays no threads: a lamp is a hook as well, and a tap there would mean two things ([screens](screens-two.md)).
- **The Spindle** (step 7): drag a box round senders, then one round receivers. It joins them **in order** (first to first, by `y` then `x`) or **one to all**, in the chosen channel, taking a thread from your bag for each. It can also take threads away, and fit or remove switch clips in a box.
- **Showing:** threads are drawn only while you hold a thread tool or wear **Thread spectacles**. Each player may hide each channel. A trap's own body and warning are **always** drawn.

**Tests:** two gates feeding each other change at most 10 times a second; a lever and a shutter joined through 3 pins act in the same tick; through one gate, one tick later; a plain and a knotted thread through one pin do not light each other.

## 2. Inputs

| Input | Lit when | Step |
|---|---|---|
| **Lever** | Changes each time it is used or struck | 5 |
| **Push button** | For 1 second after a use | 5 |
| **Walker plate** | While a player stands on it | 5 |
| **Paw plate** | While a Mob or small animal stands on it | 7 |
| **Weight plate** | While anything rests on it: player, Mob, dropped item or Block | 7 |
| **Shot plate** | For half a second after a shot or blade hits it | 7 |
| **Trip thread** | For half a second after a player or Mob crosses it | 5 |
| **Day eye** | In the Bright | 7 |
| **Night eye** | In the Dim | 7 |
| **Watching eye** | While a player is within its reach, set from 3 to 12, with no Block between | 7 |
| **Float** (water, wax, brass) | While its Spot holds that liquid at level 4 or more | 7 |
| **Ticker** | For 2 ticks every ¼, ½, 1, 3 or 5 seconds (5, 10, 20, 60, 100 ticks). With no thread in, it always runs; otherwise only while lit, counting from 0 | 5 |
| **Plunger** (detonator) | For 2 ticks when pushed. Every mine on it goes off after its own warning | 7 |
| **Bell chest** (rigged) | For 1 second when its lid is opened. The World's ticking chests are its trap cousins | 5 |
| **Gem Keyhole** | While its gem is in. The one who put it in, or the Host, takes it out | 7 |
| **Buttonhole** (the golf hole) | For 2 ticks when a ball drops in | 7 |

**Choice:** plates and eyes never say which player, so no machine can pick on a friend.

## 3. Outputs

### Any Block, switched

A **switch clip** goes on any Block, natural or placed. While its input is lit the Block is **off**: see-through, passable, holding no thread, still counting for its [Biome](living-world.md).

- Never on the World's edge, a boss frame, a chest, a furnished Spot or a Block that a chest or lamp stands on.
- It turns solid only when **nobody and nothing stands in the Spot**; until then it waits. It never crushes.
- Loose Blocks resting on it fall, with their usual warning.

The **shutter Block** stays, as the cheap first one (step 5). Clips: step 7.

### The other receivers

| Output | Does | Step |
|---|---|---|
| **Pump** | While lit, moves one full Block of liquid a second from intake to outlet. It stops if the outlet is full | 5 |
| **Teleport lamps** | On the rise, carries the player who worked them to the pair, up to 30 away, as before | 5 |
| **Home lamps** | On the rise, the same over **any distance**, when **both ends stand in a room of a Base**. Not while a boss is awake. **Choice:** a third way to travel far, only between homes | 7 |
| **Traps** (every kind) | On the rise, gives its warning, then fires | 5 |
| **Lamp** | Follows | 5 |
| **Tune Jar** | Follows | 7 |
| **Wind machine** | Follows | 7 |

### Statues (step 7)

On the rise. Found in the World; each can be moved.

| Statue | Gives | Wait | Limit |
|---|---|---|---|
| **Nest** (one per kind of small animal) | 1 animal | 10 s | 6 alive from it |
| **Mob** (one per kind) | 1 Mob | 10 s | 3 alive from it, 10 within 100 Blocks |
| **Heart** | 1 ember healing 20 | 30 s | 1 lying |
| **Light** | 1 mote of 3 Light | 30 s | 1 lying |

A statue's Mob drops its common material only: no special thing, no count towards bad luck's end, no notebook count. So a farm never beats hunting.

### Logic gates (step 7)

A gate counts its **incoming threads**: `n` lit of `k`. With `k` = 0 every gate is dark.

| Gate | Lit when | For two inputs A B: 00, 01, 10, 11 |
|---|---|---|
| **Clasp** (AND) | `n` = `k` | 0 0 0 1 |
| **Fork** (OR) | `n` ≥ 1 | 0 1 1 1 |
| **Slack clasp** (NAND) | `n` < `k` | 1 1 1 0 |
| **Turncoat** (NOR; with one thread, NOT) | `n` = 0 | 1 0 0 0 |
| **Odd one** (XOR) | `n` = 1 | 0 1 1 0 |
| **Twins** (XNOR) | `n` ≠ 1 | 1 0 0 1 |

With three inputs, Odd one is lit for exactly one lit, not for three.

**Beads** (the gate lamps), set on a gate or thread them in as senders:

| Bead | Output |
|---|---|
| **Lit bead** | always lit |
| **Dead bead** | always dark |
| **Flicker bead** | has one input. At each rise it rolls: with chance 1 in 2, 4 or 8 (set by hand) it lights until the input falls |

## 4. Sliding slopes (step 7)

Terraria players found a trick in a fault. Ours is a rule, said out loud, and **nothing ever passes through a Block.**

| Piece | Rule |
|---|---|
| **Polished slope** (polished iron) | Touching it, you slide **downhill**, gaining 40 Blocks a second each second, up to 22 |
| **Polished flat** | Keeps the speed you have |
| **Sprung slope** (a slope with a spring clip) | Touching it, you are carried **along the way it rises**, at 18 a second. A thread into the clip turns it on; with none, it is always on |

- It carries players, Mobs, small animals and dropped items.
- **Jump or dash leaves it** at any moment, keeping the speed.
- If a Block is in the way you stop against it. No damage.
- A wall of sprung slopes, left and right in turn, is a lift. A long polished track is a ride home, or a way to drag a Mob into a trap.
- 22 is the dash's speed, which collision must already bear. **Do not raise it without a trial.**

**Tests:** on a 10-long polished slope from rest, the speed at the end is at most 22; a sprung slope under a ceiling stops you below the ceiling; a jump on it leaves it in that tick.

## 5. Shaping, paint and coatings

### One tool shapes

The **hammer** steps a Block round: full → half (bottom) → slope rising right → rising left → ceiling rising right → rising left → platform (where the material has one) → full. Aim up or down while striking to jump straight to the ceiling or floor slopes. (The Lead Programmer's shapes need **half** added.)

### Paint (step 2), coatings (step 5)

| Tool | Does |
|---|---|
| Brush | One Spot: the Block, or the back wall if no Block |
| Roller | 3 × 3 |
| Scraper | Takes paint and coating off, and returns nothing |

**Colours:** 12 hues, each plain and deep, with white, grey and black: **27**. **None is a danger colour** (red, pink, violet, orange keep to warnings; our hues leave them free).

| Coating | Does |
|---|---|
| **Glowing** | Drawn at full brightness in the dark. **It gives no light**, so Mobs are not kept away |
| **Swapped** | The picture's light and dark swapped |
| **Unseen** | Not drawn. Still solid, still held by the thread |

**Finding unseen Blocks:** within 2 Spots of you they shimmer; your thread's aim outlines the one it would hold; dust and footsteps show on top; the **Finding glass** (worn) shows all on your screen; a **Finding lamp** (placed) shows all within 12 to everybody.

**No warning can be painted away.** Paint and coatings go only on plain Blocks, walls and furniture. Never on traps, machine parts, boss frames, liquids or sick Blocks; and a Block that becomes sick loses its paint. Every warning is drawn **above** paint.

**For the Lead Programmer:** a Spot needs a colour (5 bits) and coating (2 bits), for the Block and again for the wall: two bytes more.

## 6. Decorating (steps 5 and 7)

| Thing | Rule | Step |
|---|---|---|
| **Litter bag** | Places natural bits (stones, weeds, broken boards, bones of clocks) of the Biome you choose. Not solid, one a Spot, taken off by one swing | 5 |
| **Small things on top** | A table, shelf or **bar stack** (placed metal bars) holds one small thing a Spot: bottle, book, pot, candle, cup | 5 |
| **Kite peg** | A post that flies a chosen kite in today's wind. A picture only | 7 |
| **Handful of silt** | Thrown; makes a silt Block where it lands. Not on players, not in another's room | 5 |
| **Tall tonic** | A planted **tree seed** grows twice as high, where 20 Spots above are free | 7 |
| **Tune Jar** | Hold it 3 seconds where a tune plays: it keeps **that** tune, once. Placed and lit, it plays within 20 Blocks. Any tune of the game, a boss's after you beat it | 7 |
| **Silent Jar** | A jar that recorded silence: no music within 20 Blocks | 7 |
| **Master Thimble** (Accessory) | For big builders: reach +4, place twice as fast, see threads and unseen Blocks, pick a colour from the World. Joined from the smaller builder Accessories | 7 |

## 7. Golf and kites (step 7)

### Button golf

| | Rule |
|---|---|
| **The ball** | A brass button. Set it on a **tee** |
| **The stroke** | Your blade is the club. Aim for the angle; hold for strength, up to 1 second. Three clubs: **tapper** (rolls), **driver** (far, low), **lifter** (high) |
| **The ball's path** | Worked out by the Host at 50 steps a second; a bounce keeps half the speed; silt stops it; sprung and polished slopes work on it |
| **Buttonhole and flag** | The ball must arrive slower than 8 to drop |
| **Out** | Into liquid or out of the World: back where you struck, 1 stroke more |
| **Course** | Up to 9 holes, numbered tees and buttonholes; the builder sets each par |
| **Score** | Strokes against par. Each character keeps its best for each course |
| **With friends** | In turns, or all at once; balls do not hit balls. Nobody's thread can touch a ball |
| **Prizes** | From the **greenkeeper** (a Resident; the Writer names them): ball colours at par, flags, an Outfit, a trophy for 9 holes under par. Cosmetic only |

Courses at the World's start: none. It is what players build.

### Kites

| | Rule |
|---|---|
| **Flying** | Hold a kite outdoors with wind 10 or more. Up and down let the string out from 6 to 16. It drifts with the wind; steer it left and right |
| **Gale** | At 25 or more it tugs you along as you walk |
| **Lost** | A kite whose string crosses a Block falls; walk to it |
| **Kinds** | 12, each found or made once, shown in the notebook |
| **Prize** | A flight of 1, 3 and 10 minutes over a World's life each gives a thing from the greenkeeper |
| **Luck** | While it flies, +5 [Luck](gear-and-growing.md#1-luck) for you |

## 8. Fishing, plants and small animals

### The fishing number (step 5)

`F` = 20 + bait (0 to 30) + worn things (0 to 30) + Bite potion 15 + Drop moon 10 + Spray 10 + the Dim 5 − 20 in water under 100 Spots; then kept between 0 and 100. It is shown when you throw.

| `F` changes | How |
|---|---|
| Time between bites | 30 s × 120 ÷ (100 + `F`), so about two a minute at `F` = 20 … 100 |
| The drowned box | every `15 − F ÷ 20` catches, whole numbers |
| Special things | their listed odds, **not** changed: the notebook stays true |

**Test:** `F` = 20 gives 30 s and a box every 14th catch; `F` = 100 gives 18 s and every 10th.

### The wild night (step 5)

This is [The Long Dim](more-bosses-and-events.md#the-long-dim) of the boss sheet, and its rules hold. Added from here: a fishing line brings up **a Mob** in 1 catch of 5, after a 1-second warning (the thread jerks and hums). There are three kinds, only then, with their own finds: **Sunday Suit, Bath Plug** and **Wet Blanket**. They never enter a Base.

### Other liquids

| In | Needs | Catches | Step |
|---|---|---|---|
| Wax | nothing | wax fish, candle things | 6 |
| Molten brass | a **brass-proof wrap** (worn) | brass fish, furnace things | 8 |

### Plants

Every plant still ripens in a day and never withers. A ripe plant is **open** at its own time; open gives two and a seed, closed gives one and no seed.

| Plant | Open | Plant | Open |
|---|---|---|---|
| Glowbud | the Dim | Frost mint | Drop moon |
| Lampcap | always | Rootfruit | the Bright |
| Siltweed | in Spray | Gale poppy | wind 25 or more |
| Saltwort | the last minute before the Dim | Cinderwort | Gear moon |

The **gardener's sickle** (step 7) cuts 3 in a row, plants each again from the harvest, and finds one seed more 1 time in 4.

### Small animals (step 5, more with each step)

| Where | Animals |
|---|---|
| Lamp Streets | lamp sparrow, button snail, tin frog, wind-up beetle, roof cat-mouse |
| Sunk Streets, cellars | silt shrimp, thimble crab, cellar moth, copper woodlouse |
| Cisterns and water | pool crab, spoon newt, glass minnow, drop strider |
| Deep and hot | ember tick, spark fly, slag lizard |
| Roofs and sky | paper finch, weather pigeon, spray midge |
| Glasshouse, Frost, Salt | leaf hopper, frost hare, salt skipper |
| Evils | a still dove (Hush), a flake beetle (Crumble), a spring flea (Hurry) |

- **Caught** by a Tether tap. Kept in a jar or cage, set free in a garden, sold, or used as bait.
- **Cooked:** silt shrimp, pool crab and slag lizard go in the stove with the fish.
- **Golden ones:** 1 in 400 of any kind is gilt, with a glint and a soft chime. Gives a golden jar, or the best bait (+30).
- **Gentle hands** (worn): your swings and shots never hurt a small animal.

## What I doubt

- Sliding at 22 and switch clips both change the ground under a moving player: they need the digging trial's care.
- Home lamps break "two ways to travel far". The Game Director may refuse them.
- Twelve kites, a greenkeeper, three night Mobs and about 25 animals are much art for small joys.
- The fishing numbers are untried.
