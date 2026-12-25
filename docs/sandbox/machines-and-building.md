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

#### What a machine's thread is

By the Game Designer, 2026-12-24. First guesses, not played.

| | |
|---|---|
| **The thing** | **Machine thread:** thin brass wire, waxed. It is a thing in your bag and has nothing to do with the Tether |
| **Made** | Clock Bench, step 5: 1 brass bar and 1 thread wax make 20. Click sells 20 for 2 Mobs' worth |
| **Costs** | **1 for each line, however long** (up to 16). So a tidy machine is not dearer than a crowded one |
| **The four channels** | **Are not four things.** There is one machine thread. You choose plain, knotted, beaded or twisted as you lay it, and may change a line's channel later for nothing |
| **Back** | Whoever takes a line away gets its 1 back. If a part or pin goes, all its lines fall there as things. Nothing is lost |
| **The Spindle, with too few** | It lays in its order as far as they go, and says how many are missing |
| **In the World's own machines** | The same thread: take a line away and it is yours |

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
| **Push slope** (a slope with a spring clip) | Touching it, you are carried **along the way it rises**, at 18 a second. A thread into the clip turns it on; with none, it is always on |

- It carries players, Mobs, small animals and dropped items.
- **Jump or dash leaves it** at any moment, keeping the speed.
- If a Block is in the way you stop against it. No damage.
- A wall of push slopes, left and right in turn, is a lift. A long polished track is a ride home, or a way to drag a Mob into a trap.
- 22 is the dash's speed, which collision must already bear. **Do not raise it without a trial.**

**Tests:** on a 10-long polished slope from rest, the speed at the end is at most 22; a push slope under a ceiling stops you below the ceiling; a jump on it leaves it in that tick.

## 5. Shaping, paint and coatings

### One tool shapes

The **hammer** steps a Block round: full → half (bottom) → slope rising right → rising left → ceiling rising right → rising left → platform (where the material has one) → full. Aim up or down while striking to jump straight to the ceiling or floor slopes. (The Lead Programmer's shapes need **half** added.)

### Paint (step 2), coatings (step 5)

| Tool | Does |
|---|---|
| Brush | One Spot: the Block, or the back wall if no Block |
| Roller | 3 × 3 |
| Scraper | Takes paint and coating off, and returns nothing |

**What Peg sells from step 2:** 15 colours, the 12 plain ones (1 to 12) with Chalk, Ash and Soot. Brush, roller and scraper come free with the first pot. The 12 deep ones are Smudge's, from step 6.

**Colours:** 12 hues, each plain and deep, with white, grey and black: **27**. **None is a danger colour** (red, pink, violet, orange keep to warnings; our hues leave them free).

#### The 27 colours

Named and measured by the Writer on 2026-12-24, looked at by the Artist the same day: one changed, Chalk ([why](#how-dark-a-coat-is-drawn)). One list for paint, for plain dyes, for the coat and for what is on top. **The 12 plain ones are the colours a new character may choose from.** The number is what a Spot, a coat or a dye saves (0 means none): never change one. The key is `colour.` and the name in small letters, such as `colour.old_brass`.

| No. | Name | You see | Kind | Colour | Red, green, blue | Danger | Worst sight | Where |
|---|---|---|---|---|---|---|---|---|
| 1 | **Butter** | pale yellow | Plain | `#cfbd7c` | 207, 189, 124 | 15 (Snare) | 8 (Toll) | **B** |
| 2 | **Biscuit** | light brown | Plain | `#bfa27c` | 191, 162, 124 | 13 (Snare) | 5 (Toll) | **B** |
| 3 | **Mustard** | dark yellow | Plain | `#b39530` | 179, 149, 48 | 13 (Snare) | 1 (Snare) | **B** |
| 4 | **Pear** | yellow-green | Plain | `#b1c55c` | 177, 197, 92 | 19 (Snare) | 6 (Snare) | **B** |
| 5 | **Sage** | soft grey-green | Plain | `#74a375` | 116, 163, 117 | 22 (Snare) | 7 (Slam) | **B** |
| 6 | **Fern** | fresh green | Plain | `#3f9460` | 63, 148, 96 | 27 (Snare) | 7 (Snare) | **B** |
| 7 | **Mint** | pale grey-green | Plain | `#9cbdad` | 156, 189, 173 | 20 (Toll) | 8 (Toll) | A |
| 8 | **Pond** | blue-green | Plain | `#3c8e8a` | 60, 142, 138 | 26 (Toll) | 8 (Sweep) | A |
| 9 | **Sky** | light blue | Plain | `#84b9d1` | 132, 185, 209 | 16 (Toll) | 8 (Sweep) | A |
| 10 | **Kite Blue** | clear blue | Plain | `#3c94c5` | 60, 148, 197 | 19 (Toll) | 8 (Sweep) | A |
| 11 | **Slate** | grey-blue | Plain | `#728287` | 114, 130, 135 | 22 (Toll) | 8 (Sweep) | A |
| 12 | **Cocoa** | warm brown | Plain | `#8b6a4b` | 139, 106, 75 | 19 (Slam) | 2 (Slam) | **B** |
| 13 | **Honey** | old gold | Deep of Butter | `#877817` | 135, 120, 23 | 21 (Snare) | 5 (Slam) | **B** |
| 14 | **Rope** | grey-brown | Deep of Biscuit | `#685c46` | 104, 92, 70 | 25 (Slam) | 7 (Slam) | **B** |
| 15 | **Old Brass** | dark yellow-brown | Deep of Mustard | `#665010` | 102, 80, 16 | 27 (Slam) | 11 (Slam) | A |
| 16 | **Olive** | dark yellow-green | Deep of Pear | `#5f6a14` | 95, 106, 20 | 28 (Slam) | 4 (Slam) | **B** |
| 17 | **Forest** | dark leaf green | Deep of Sage | `#3d5e17` | 61, 94, 23 | 33 (Slam) | 8 (Slam) | A |
| 18 | **Bottle Green** | very dark green | Deep of Fern | `#1a5535` | 26, 85, 53 | 36 (Slam) | 11 (Slam) | A |
| 19 | **Duck Green** | dark blue-green | Deep of Mint | `#2c7575` | 44, 117, 117 | 30 (Toll) | 8 (Slam) | A |
| 20 | **Lagoon** | very dark blue-green | Deep of Pond | `#105a5c` | 16, 90, 92 | 35 (Slam) | 12 (Slam) | A |
| 21 | **Harbour** | dark grey-blue | Deep of Sky | `#2f6480` | 47, 100, 128 | 31 (Toll) | 10 (Sweep) | A |
| 22 | **Night Blue** | very dark blue | Deep of Kite Blue | `#22426e` | 34, 66, 110 | 37 (Sweep) | 19 (Sweep) | A |
| 23 | **Storm** | dark grey with blue | Deep of Slate | `#434f63` | 67, 79, 99 | 32 (Slam) | 15 (Slam) | A |
| 24 | **Coffee** | very dark brown | Deep of Cocoa | `#4b3524` | 75, 53, 36 | 34 (Slam) | 20 (Slam) | A |
| 25 | **Chalk** | white | – | `#d1cdc3` | 209, 205, 195 | 20 (Toll) | 12 (Toll) | A, but not on a thread's end |
| 26 | **Ash** | grey | – | `#a1a6a6` | 161, 166, 166 | 17 (Toll) | 5 (Toll) | **B** |
| 27 | **Soot** | black | – | `#23272b` | 35, 39, 43 | 43 (Slam) | 27 (Slam) | A |

- **Danger** is how far the nearest danger colour is for most eyes, and which one. **Worst sight** is the same for the three kinds of colour blindness, the worst of them. Measured as in [`check-colours.mjs`](../design-system/tools/check-colours.mjs), against its four danger colours. There, less than 8 counts as the same colour.
- **For most eyes all 27 are clear of every danger:** the nearest is 13 away. Any two of the 27 are at least 6 apart.
- **A: anywhere** that paint or dye may go.
- **B: in its bright form only on things that stand still.** For some colour-blind players these 11 look like a danger's colour, and a small thing that moves is read by its colour first. So as paint: Blocks, walls, furniture. **As a dye** it is drawn [in its dark shade](#how-dark-a-coat-is-drawn), which is clear of every danger, and may go on everything but a thread's end. There it says: *"Too close to a warning for this."* Carts, kites and balls that are painted, not dyed, take only A.
- **No warning trusts its colour alone:** each has a dark edge, a pale line and its own shape, and is drawn above paint.
- **Shades count too.** Light and shadow change a colour. The Artist checks finished pictures, not only this table.
- **A coat is always drawn darker than any flame** ([decision 62](../decisions.md)). The colour in this table is the one for Blocks; a coat has [its own shade of it](#how-dark-a-coat-is-drawn).
- **The two dyes of step 4** (a proposal): the *Dye* made with siltweed is **Fern**, the *Dark green dye* made with patina is **Bottle Green**.

#### How dark a coat is drawn

By the Artist, 2026-12-24. **On paper and in one picture, not yet in the game.** Every colour beside every flame, in a dark cave and in daylight: [coats.png](look/coats.png). The script [coats.py](look/coats.py) paints it and measures everything below. The figures in it are plain stand-ins, and its daylight is a guess.

**The rule:** `drawn = 0.10 + 0.44 × L`, never above **0.48**, where L is the lightness of the colour in OKLab, from 0 (black) to 1 (white).

- **It is the same for all four flames.** The darkest flame, the blue one, has L 0.61, so every coat is at least **0.13 darker than any flame**. A coat also keeps its shade when you are lent another flame for a visit.
- **"Darker than your own flame" alone is not enough.** The flames differ too much: gold 0.87, green 0.75, white 0.95, blue 0.61. Even at 0.35 under your own flame, a Kite Blue coat beside a gold or white flame is the blue friend's colour to some colour-blind eyes (3 apart; less than 8 counts as the same).
- **Hue stays, and colour fades with the light:** multiply red, green and blue, **as amounts of light (linear), not as the 0 to 255 numbers,** by `(drawn ÷ L)³`. That is the same cloth in less light. No other sum is needed, and no colour can come out broken.
- **All 27 go through it, not only the light ones.** If only the light ones were cut off at 0.48, Chalk and Ash would be the same coat, and the 12 you start with would all be equally light. This way light stays lighter than dark. The two coats most alike are Olive and Forest, 3 apart.
- **The result is the lightest tone of the cloth.** Its middle tone is 0.74 of that lightness and its shadow 0.48. A pattern uses the darker tones only, and a moving dye never goes above 0.48.
- **The line at the collar and the hem keeps the flame's colour,** as in today's drawings. The sheet shows it thicker and at full strength; today the hem has it thin and at about half. With dyed coats I would draw it as in the sheet. No dye, pattern or found coat may cover it. In the picture this line and the lamp tell friends apart, because the coat no longer does.
- **What is on top of the lamp follows the same rule and gets the same shade.** It sits right above the flame, so it never glows and has no line in another flame's colour. The found ones too, such as the four Small Planets.
- **Pale lamp metals** (white enamel, sea glass, salt, clock silver) go through the same rule.

| Measured over all 27 coats | Smallest distance | Least allowed |
|---|---|---|
| To any flame, for all four kinds of sight | 19 (Chalk and blue) | 8 |
| To any danger, for all four kinds of sight | 8.3 (Pear and Slam) | 8 |
| To the thread, for all four kinds of sight | 38 | 8 |
| Two flames to each other | 10 (gold and green) | 8 |

**So as a coat, every one of the 27 is clear of the dangers,** also the 11 marked B. **So everything you dye has this same shade** (brow plate, boots, Accessories, pet, ride, Helpers), and any of the 27 may go there. **Only a thread's end keeps the bright colour,** because it must be seen in the dark: there B and Chalk stay forbidden ([decision 62](../decisions.md)).

**Chalk was `#cbd4d8`.** For one kind of colour blindness it was 5 from the thread's cyan, which always means "you can use this"; now it is 8, a slightly warmer white. A white cannot get to 10, which is what we ask of players and dangers, without turning cream like Butter. So Chalk stays off a thread's end. The other 26 stay: Sky is the next closest to the thread, at 9.5.

**What I doubt**

- **Far away, flame and coat run together.** With the same coat on both, gold and green can come as close as 4 in a rough sum. There the glow and the shape of the lamp must tell friends apart. Look at this in the running game.
- **The deep colours are nearly black in a cave:** Old Brass, Olive, Forest and Coffee are hard to tell apart there. In daylight they are fine.
- **Today's four coats do not pass this rule.** Their lightest tone lies between 0.55 and 0.68. Reed's is 6 from the blue flame and Tallow's 7 from the green one, each for one kind of colour blindness. It is only the top third of the coat. Making it darker changes finished figures, so that is for the Art Director. Until then "like my flame" stays as it is drawn.

#### What gives each colour

By the Game Designer, 2026-12-24. **A plain dye:** 1 thread wax and 1 of the thing in the table, makes 2. **A deep one is its plain one, made dark:** 2 plain dyes and 1 oil, makes 2. So a player learns 15 things and one rule. **Paint:** 1 dye and 2 silt fill a pot for 30 Blocks. All from step 6; Fern and Bottle Green from step 4.

| Plain | From | Deep, with oil | | Plain | From | Deep, with oil |
|---|---|---|---|---|---|---|
| Butter | Glowbud | Honey | | Pond | Sea glass | Lagoon |
| Biscuit | Timber | Rope | | Sky | Ice Block | Harbour |
| Mustard | Lamp oil | Old Brass | | Kite Blue | Blue copper ore | Night Blue |
| Pear | Seed | Olive | | Slate | Stone | Storm |
| Sage | Saltwort | Forest | | Cocoa | Brick | Coffee |
| Fern | Siltweed | Bottle Green; in the Crumble also from patina | | Chalk | Rock salt | – |
| Mint | Frost mint | Duck Green | | Ash | Rubble | – |
| | | | | Soot | Oil | – |

| Coating | Does |
|---|---|
| **Glowing** | Drawn at full brightness in the dark. **It gives no light**, so Mobs are not kept away |
| **Swapped** | The picture's light and dark swapped. A warning is never swapped |
| **Unseen** | Not drawn. Still solid, still held by the thread |

**Finding unseen Blocks:** within 2 Spots of you they shimmer; your thread's aim outlines the one it would hold; dust and footsteps show on top; the **Finding glass** (worn) shows all on your screen; a **Finding lamp** (placed) shows all within 12 to everybody.

**What they cost,** each coating for 30 Blocks: *Glowing* 2 spray spores and 1 thread wax · *Swapped* 1 oil and 2 spray spores, the dark and the pale (both Workbench, step 5) · *Unseen* 1 bottled mist and 2 silt pearls (Clock Bench in the mist). From step 6 Smudge sells all three, 30 for 4 Mobs' worth. The *Finding lamp*: 5 bottled mist, 1 lamp, 2 blue copper, at the Clock Bench in the mist.

**No warning can be painted away.** Paint and coatings go only on plain Blocks, walls and furniture. Never on traps, machine parts, boss frames, liquids or sick Blocks; and a Block that becomes sick loses its paint. Every warning is drawn **above** paint.

**For the Lead Programmer:** a Spot needs a colour (5 bits) and coating (2 bits), for the Block and again for the wall: two bytes more.

## 6. Decorating (steps 5 and 7)

| Thing | Rule | Step |
|---|---|---|
| **Litter bag** | Places natural bits (stones, weeds, broken boards, bones of clocks) of the Biome you choose. Not solid, one a Spot, taken off by one swing. From Perhaps, 60 Mobs' worth | 7b |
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
| **The ball's path** | Worked out by the Host at 50 steps a second; a bounce keeps half the speed; silt stops it; push and polished slopes work on it |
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

#### The 12 kites

Names by the Writer, 2026-12-24, checked. Odds and prices by the Game Designer, first guesses: with Luck, and the count goes with the character.

| Kite | You see | From |
|---|---|---|
| **Brown Paper** | The first kite of everybody: paper, string, a bow in its tail | Turf |
| **Tea Towel** | Checked, and still a little wet | Turf |
| **Big Button** | Round, with four holes. It hums | Turf, after a round of button golf |
| **Long Ribbon** | Almost only tail | Turf, once you have flown three others |
| **Long Sock** | One sock, very long. The other is missing | Loose Laundry, 1 in 20, certain at the 40th |
| **Flying Trousers** | They walk on the wind | Loose Laundry, the same, once you have the *Long Sock* |
| **Paper Goose** | It flaps, and honks once at the top | Shoo, 10 Mobs' worth |
| **Flat Teapot** | A teapot, seen from the side. Steam for a tail | Auntie, 10 Mobs' worth (step 8b) |
| **Lost Letter** | An envelope. The stamp says "Return" | Lost Postman, 1 in 25, certain at the 50th |
| **Broken Umbrella** | Inside out, and better so | Kite Warden, 1 in 25, certain at the 50th |
| **Moon Slice** | A thin moon that shines a little | Perhaps, 10 Mobs' worth, one of [the 40 things](filling-gaps.md#perhaps-and-whoever-what-they-carry-row-72) |
| **Little House** | A house with one lit window | Nobody Home, 1 in 4, certain at the 4th |

- Any kite but *Moon Slice* can be painted, with the [colours marked A](#the-27-colours).
- **From Mobs and the boss they come from step 7a on,** when kites can be flown. Nobody Home can be called again with 5 lamp oil, so an old World misses nothing.
- The *Roof Kite* of the Kite Weeks is a decoration and does not count among the twelve.

## 8. Fishing, plants and small animals

**Where, land by land, since 2026-12-25: [all lands in one table](lands-table.md).** The places named here are the city's old Biomes; the numbers hold.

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
| Molten brass | a **brass-proof wrap** (an Accessory, kind thread: your thread does not burn in brass and white slag) | brass fish, furnace things | 8 |

### What bites where

By the Game Designer, 2026-12-24, first guesses. The Cisterns have [their own table](crafting-and-home.md#fishing-your-thread-is-the-line); from step 5 on their 8 siltweed are 1 ink eel. As there, the drowned box and Bob's odd fish come besides. **M** is one Mob's worth of coins in the stage you have reached; the number after each water is its step.

| Of 100 catches | Sunk Streets, any other water · 5 | Lampcap pools · 5 | Wave's Foot, the sea · 6 | Frost Yard, through the ice · 6 | Wild Glasshouse · 7 |
|---|---|---|---|---|---|
| 45 | 1 food fish | 1 food fish | 1 food fish | 1 food fish | 1 food fish |
| 15 | 2 food fish | 2 food fish | 3 food fish | 2 food fish | 2 food fish |
| 12 | 2 siltweed | 2 lampcaps | 2 sea glass | 2 frost mint | 2 rootfruit |
| 9 | 3 fishing bait | 2 spray spores | 2 shells | 2 Ice Blocks | 2 seeds of any plant |
| 8 | 1 moon bream | 1 lamp carp | 1 moon bream | 1 ink eel | 1 lamp carp |
| 6 | Boot with 1 M | Boot with 1 M | Bottle with a letter: a map to a chest | Boot with 1 M, frozen | Boot with 1 M, a plant in it |
| 4 | 1 keepsake | 2 cap skins | 1 water pearl | 1 keepsake | 2 living wood |
| 1 | A piece of House furniture | A piece of Lampcap furniture | A piece of Ship's furniture | A piece of Ice furniture | A piece of Living wood furniture |

| Of 100 catches | Wax · 6 | Molten brass · 8 |
|---|---|---|
| 45 | 1 wax fish: 1 food fish, or 3 candle wax | 1 brass fish: 2 food fish for Cinder soup, or 6 brass bars |
| 20 | 4 candle wax | 4 white slag |
| 15 | 2 lamp oil | 2 cinderwort |
| 10 | 3 candles, lit | 4 clock silver ore |
| 6 | Boot with 1 M, stuck | Boot with 2 M, hot |
| 3 | 5 Wax shots | 2 thunder tin |
| 1 | A piece of Wax furniture | 1 star gear |

| Bait | In `F` | Else |
|---|---|---|
| Fishing bait | +10 | Food fish from the boot and from the line of 12 |
| A small animal | +15 | Golden: +30 |
| **Homesick worm** | +20 | You choose the table: any here whose step this World has reached, in any water. In wax and brass it does not swim |
| **Fish crumbs,** thrown | +10 for all who fish within 20 of the spot, 3 minutes | On top of bait, twice at most. That is our bucket of chum |

`F` still ends at 100. Bait is used up by a catch, not by a miss.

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
- **A jar** (2 glass) holds one, takes one Spot, and stands on a table or shelf. **A cage** (2 cold iron, 4 timber, both at the Workbench) holds three of any kind, takes 2 × 2, stands or hangs from a ceiling, and they move about and make their sounds. Open either, and they are free. Nibble sells a jar for 1 Mob's worth and a cage for 4.
- **Cooked:** silt shrimp, pool crab and slag lizard go in the stove with the fish.
- **Golden ones:** 1 in 400 of any kind is gilt, with a glint and a soft chime. Gives a golden jar, or the best bait (+30).
- **Gentle hands** (worn): your swings and shots never hurt a small animal.

## 9. What it all costs, and where it is from

By the Game Designer, 2026-12-24. **Amounts stand in [the crafting sheet](crafting-and-home.md#6-everything-else-you-can-make)** and in `tools/recipes.json`, which the machine checks; prices in [who sells what](crafting-and-home.md#who-sells-what-steps-5-to-8). Here only where to look, and what has no recipe.

| Thing | Where from |
|---|---|
| Lever, **walker plate** (there: pressure plate), shutter Block, ticker, trip thread, pin, pump, teleport lamps, Clasp, Turncoat, wind machine | Recipes we had |
| Machine thread, push button, bell chest, Thread spectacles, handful of silt, cage for a small animal, Swapped coating, Finding lamp | New recipes, step 5 |
| Paw, weight and shot plate, the three eyes, float, plunger, Gem Keyhole, switch clips, home lamps, Fork, Slack clasp, Odd one, Twins, three beads, The Spindle, Tune Jar, polished and push slopes, Tall tonic, gardener's sickle, clubs, balls, tees, buttonholes | New recipes, step 7. **All at the Clock Bench,** if they do something when touched |
| **Silent Jar** | A Tune Jar held for 3 s where no music plays |
| **Polished flat** | The hammer turns a polished slope into it. One Block, two shapes |
| **Trapped versions** (popper mine on a plunger and so on) | The trap, dug up whole |
| Litter bag, scraper, brush, roller | The first from Perhaps, step 7b; the other three from Peg with the first pot, free |
| **Gentle hands** | Nibble. An Accessory, kind trade |
| **Master Thimble** | [Joined in three steps](gear-and-growing.md#joining-in-several-steps) |
| Statues | Found only, or in Worlds older than step 7a from Click and Nibble. [How many lie in a World](seeds.md#4-statues-step-7a), [prices and limits](crafting-and-home.md#who-sells-what-steps-5-to-8) |

A gate costs the same whichever it is, so nobody builds a worse machine to save metal.

## What I doubt

- Sliding at 22 and switch clips both change the ground under a moving player: they need the digging trial's care.
- Home lamps break "two ways to travel far". The Game Director may refuse them.
- Twelve kites, a greenkeeper, three night Mobs and about 25 animals are much art for small joys.
- The fishing numbers are untried.
