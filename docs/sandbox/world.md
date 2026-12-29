# The World: how it is made and how we move in it

Ticket [#20](https://github.com/edisonmalasan/project-lantern/issues/20), map #17. Written 2026-12-23 by the Level Designer. On paper: **nothing here has been tried, and every new number is a guess.** All names are working names. It follows decision 15: a sandbox with all the features of Terraria, in our own form.

Movement numbers are today's: a player's hit box is 0.8 by 0.8 and the figure is drawn about 1.3 tall; jump 3.5 up; a jump crosses 7.3 and a jump with a dash 11.7 at the very best; the Tether reaches 6; the screen shows about 25 by 14.

## 1. The block

**One block is 1 unit.** A player is a little smaller than a block and is drawn a block and a third tall.

| Why | With 1 unit |
|---|---|
| Movement reads in blocks | Jump: 3 blocks and a bit to spare. Dash gap: 8 comfortably. Thread: 6 |
| Digging is quick | One swing cuts a column 2 high. At 3 swings a second, soft ground opens at 3 blocks a second |
| Tunnels | The hit box fits a gap 1 high; the drawing needs 2, which is what one swing cuts |
| Cost | A screen holds about 350 blocks, a quarter of what half-unit blocks would need |
| What exists | Our handmade rooms are already on whole units. Thin ledges become platforms |

Stone takes 2 swings at first. Better picks cut faster and 3 high. Digging must stay slower than running (9), or nobody runs.

**Second choice: half a unit**, dug 2 by 2. Caves and buildings look finer and slopes matter less. But it means four times the blocks to draw, save and send, on an 8 GB computer. Choose it only if a trial shows 1-unit caves look like stairs.

**To try first:** dig, run and swing for ten minutes in a plain 1-unit cave, two players.

### What a screen is, in Blocks

By the Game Designer, 2026-12-24. **25 wide and 14 high:** from your own middle 12.5 to each side, 7 up and 7 down (`cameraSize` 7 on a 16 : 9 picture).

- **"Within a screen" in any rule** means this rectangle round the player, not what a monitor shows. So a wider monitor gives nobody more, and the camera standing still at the edge of a room changes nothing. It counts for the drill's noise, the *Ore Whistle* and the 12 Mobs on one screen. (The limit of 12 traps in motion counts across all loaded circuits in the World, not one screen: [the traps in numbers](living-world.md#the-traps-in-numbers).)
- **What is shown through walls further out than the picture reaches** (*Finder's potion* and *Good Eyes*, 20 Blocks) shows as a small glint on the edge of the screen, in its direction. The 8 nearest at most.
- **A weapon's flight or a Mob's eyes** may reach further than 12.5: those are not sight. But no Mob attacks from outside the screen ([rules for every Mob](mobs.md#the-warning)).
- **How far you see in a storm** is always less than this: [the storms](living-world.md#how-far-you-see-in-a-storm).

### What this asks of the Tether

**The thread holds any Firm Block** (stone, timber, brass) in reach and in clear view, plus hooks and lamp posts that players place. Hard and deep ground (dark granite, cold iron and below) is Firm too. It does not hold loose ground (rubble, silt, snow) or polished iron. So a ceiling's material tells you at a glance whether you can swing.

**Which Block it takes** (by the Game Designer for [#40](https://github.com/edisonmalasan/project-lantern/issues/40), 2026-12-24; first guesses, not played). The choice works as it does for hooks today: 40 degrees of help with the mouse or right stick, 80 without, and the nearer one counts for more. Besides:

- **Platforms** let the thread through, upwards and downwards, and hold none themselves. Shots fly through them too.
- **Loose ground beside stone:** aim at the rubble and the thread takes the stone. It refuses only when nothing that holds is within the help, and then it names the reason of the Block nearest to your aim.
- **It does not flicker:** another Block must be better by 0.08 of today's score, as with hooks. That is about 3 degrees of exact aim, or 1 Block of distance.
- **A hook or lamp post wins over a Block,** unless the Block is better by more than 0.25, about 10 degrees of exact aim. Somebody put it there for a reason. A friend you point at beats both.
- **Without mouse or right stick it never takes the floor.** For Blocks, steering flat, downwards or not at all counts as forwards and up at 45 degrees. The thread's end must be at least 1 Block above your middle and never on a Block's top side. Otherwise a runner would catch the ground in front of them. With the mouse or right stick every side of every Block is allowed.

### The Reel (step 2)

By the Game Designer, 2026-12-24, for ticket 2N. First guesses, not played. The Lead Programmer has checked, by reading and calculating, that it can be built. It takes the place of the one in [the old plan](../first-area-rules.md#the-reel).

**A tap flies you to it, holding swings.** The button, the aim and the choice stay as they are.

| You tap (let go within 0.18 s) | With the Reel |
|---|---|
| A hook, a lamp post, a planted Street Lamp | You fly to it, then hop up |
| The side of a Firm Block | You fly to it, then hop up. **Aim at the top Block of a wall and you land on it** |
| The underside of a Firm Block | You fly until the thread is 1.5 long, then drop. Hold again to hang there |
| The floor (only with mouse or right stick) | You fly there and land |
| A friend, a Ghost, a Mob, one of your Helpers | The same as without the Reel |

- **Slopes and half Blocks:** what you can stand on is floor, also a slope and the top of a half Block. A slope of a ceiling is underside.
- **Reach 6,** as the thread. **Speed 18,** so 0.33 s for the whole way. After 0.5 s it ends, wherever you are.
- **The hop:** it sets your upward speed to 13 a second and never adds to the speed of the flight; sideways at most 8. Your air dash is back.
- **Over the edge:** after the side of a Block, the hop carries you gently over the edge, 3 a second towards it once your feet are above it, unless you hold away. So you land on the top Block without touching the stick.
- **Ends early:** jump gives the hop at once, dash a dash. A hit, a friend's pull, falling, the pause menu or the target going away end it without a hop. A corner in the way does not: you slide along it, also when you fly straight up under an edge.
- **Not while** healing, fallen or snared.
- **No hovering and no endless climbing:** only one flight to a Block until you have landed, or taken a hook, a lamp post or a Street Lamp. The same hook, lamp post or Street Lamp not twice in a row, until you have landed or taken something else. **Taken** means flown to or held to swing; holding on to a Block, a friend or a Mob frees nothing. So swinging from the hook you last flew to frees a Block, but not that hook. **A flight that ended early is used up all the same.** Hook, Block, hook, Block near one hook is allowed: whoever has a hook can stay up by swinging anyway. Holding to swing is always allowed, as without the Reel. So a high wall without a hook still needs a landing on the way, and digging shafts keeps its use.
- **It costs nothing,** takes no slot and is yours for good, in every World.
- **You get it** from Old Hush: at every win, everybody who took part and has not got it. Or by touching [his memory lamp](bosses-and-their-weapons.md#old-hush-among-blocks) in a World where he is beaten.
- **Your own PC moves you,** as in a swing, and tells the Host only what you hold.
- **If hands tap by mistake too often,** or climbing walls makes digging shafts pointless, **take the Blocks away first** and keep hooks, lamp posts and Street Lamps.

## 2. Sizes and layers

| World | Blocks, wide by deep | Running straight across | For |
|---|---|---|---|
| Small | 2000 × 600 | under 4 minutes | 1 or 2 players |
| Medium | 3500 × 900 | about 6½ minutes | 2 to 4 |
| Large | 5000 × 1200 | about 9 minutes | 4 |

You travel far in two ways only: between burning [great lamps](crafting-and-home.md#great-lamps), and by [the Long Thread](modes-and-together.md#the-long-thread) to a friend. An ordinary lit lamp is where you wake after falling, not a way to travel. The Host holds the World and sends each Guest the parts near them.

| Layer, top down (Small) | Deep | What it is |
|---|---|---|
| High Islands & Black Above (old High Spray) | 100 | Open sky and cloud islands. You fall more slowly: 12 Blocks a second at most in place of 20 ([where](#falling-in-the-high-spray)) |
| Surface (old Roofline) | 80 | The surface: Long Meadow and its neighbouring lands |
| Underground & Sunk City (old Under-streets) | 140 | Cellars, burrows and the Sunk City under the Meadow |
| The Caverns (old Deep Halls) | 180 | Great caverns, old works, the best swinging |
| The Low Fires | 100 | Heat, molten rock, the oldest machines |

## 3. Biomes

**Replaced by [the 25 lands](lands.md) and [Small World places](places-step-3.md#1-where-the-walk-begins--3a-3b-3c) (decisions 68–71).** The old city Biome tables below are kept for their history; current land names are used in all active rules.

Danger runs from 0 (safe) to 4.

### The six Districts, now biomes

| Biome, layer | You see | To movement or the Tether | Only here | Danger |
|---|---|---|---|---|
| **Lamp Streets**, Roofline (start) | Narrow houses, bent lamps | Nothing moves: learn the thread | Scrap, lamp oil | 0 to 1 |
| **Sunk Streets**, Under-streets | Sunk houses, weed | Silt slows and lowers your jump; Skim crosses it | Keepsakes, silt pearls | 2 |
| **Wheelhouse**, Deep Halls | Water wheels, pipes | Hooks ride on wheels you strike | Cogs, wheel parts for machines, blue copper | 2 |
| **Cisterns**, Deep Halls | Vaulted tanks, black water | Deep water; Skim carries a dash over it | Water pearls, blue copper, the best fishing | 2 |
| **Windy Roofs**, High Spray and high Roofline | Steep roofs, vanes | Gusts; a held thread holds you | Vane feathers | 3 |
| **Heartworks**, Deep Halls, centre | Huge toothed wheels | Ledges step on each tick | Clock silver | 3 |

### New biomes

| Biome, layer | You see | To movement or the Tether | Only here | Danger |
|---|---|---|---|---|
| **Wave's Foot**, both world edges | Wrecks, the wave's foot | Wet planks; a tide pool to fish | Shells, sea glass | 1 |
| **Wild Glasshouse**, Roofline and below | Burst glasshouses, huge roots | Vines you climb; thorns snag the thread | Seeds, living wood | 3 |
| **Frost Yard**, Roofline and below, opposite the Glasshouse | Frosted warehouses | Ice: you slide and keep speed | Frost mint, Ice Blocks, most of the cold iron | 2 |
| **Salt Flats**, Roofline | White flats, drying racks | Salt heaps fall when undercut | Salt crystal, buried carts | 2 |
| **Locked Library**, one edge, down to the Deep | A tower of shelves, sunk | Walls cannot be dug until its boss falls; hooks are rungs | Plans for rare gear | 3 |
| **The Star Machine**, deep in the Glasshouse | A brass globe of rings | Rings turn and carry you | Star gears | 4 |
| **The Foundry**, bottom | Forges, molten brass | Brass burns; heat updraughts lift you | Cinderwort; clock silver too | 4 |

### Small biomes

| Small biome | You see | To movement or the Tether | Only here | Danger |
|---|---|---|---|---|
| Lampcap Cellar | Glowing fungus | Caps bounce you | Lampcaps, which grow in farms | 1 |
| Glass Cave | Coloured crystal | A thread on crystal chimes and swings faster | Gems | 2 |
| Moth Loft | Pale moth thread | It slows you; the blade cuts it | Moth thread | 2 |
| Candle Works | Vats of wax | Wax is sticky and breaks a fall | Candle wax | 1 |
| Old Tramway | Rails in tunnels | A cart to ride; hook its cable | Carts, old rails | 1 |
| Sunk Ballroom | Marble, chandeliers | Chandeliers swing with you | Dance furniture, a wearable | 2 |
| Bank Vault | Polished iron, mirror bright | Slick walls: no thread | Coins | 3 |
| Pin Cellar | Floors of pins | Cross by thread | An Accessory, on the far side | 3 |
| Dark Square | Dead lamps in rows | Your light is short | A spare wick | 3 |
| Fallen Clock Hand | A giant clock hand in a crater | Its length is a climbing beam | Hour metal: upgrades without bars, a statue | 3 |
| Hanging Rain | Drops hanging in the air | You jump higher and fall slowly ([numbers](#hanging-rain-in-numbers)) | Undo water, which unmakes a crafted thing (from step 8; the place itself stands from step 3) | 1 |
| Drifting Roofs (High Spray) | Roofs held on spray | Long swings between them | Roof box: a movement item | 2 |
| Lamplighter's Room | A small furnished cellar | None | A chest and a lamp | 0 |
| Stopped Shrine | A clock figure holding a tool | None | That tool, if you wake the figure | 2 |
| Great Pipe | A hollow pipe to walk inside | A long drop, hooks down its side | A chest at the bottom | 2 |

#### Hanging Rain in numbers

By the Game Designer, 2026-12-24. Worked out from today's movement, not played. The secret seed [*Raining Upwards*](living-world.md#the-38-secret-seeds) uses the same.

| | Ordinary | Hanging Rain |
|---|---|---|
| **Gravity** | 1 | **two thirds** |
| **Fastest fall** | 20 Blocks a second | **8** |
| Speed at take-off | 19.4 | the same |
| So a full jump is | 3.5 Blocks high | **5.25** |
| Up, then down again to the same floor | 0.36 s + 0.28 s | 0.54 s + 0.72 s: twice as long in the air |

- **Only the first two lines are new numbers;** the rest follows from them.
- **As ever:** running, the dash, wings, paper steps, everything on a thread, and every Mob, shot and dropped thing.
- **Where:** while your middle is among the hanging drops. Outside, the ordinary numbers are back at once.
- **No gap may need the 5.25** but one inside the Hanging Rain.
- **The secret seed:** the whole World, but **not in a boss's place, nor within 40 Blocks of a boss that is awake:** the answers to its attacks are timed with an ordinary jump. The same rule as in [Wax Works](seeds.md#wax-works).

**Undo water** (step 8) uses the same two numbers, not those of the High Islands and Black Above (old High Spray):

- **While you are in it, and for 3 s after you have left it:** gravity two thirds, fastest fall 8.
- **Touching it again** starts the 3 s again; they never add up.
- **Not in a boss's place,** for the same reason as the seed.

#### Falling in the High Spray

By the Game Designer, 2026-12-24. Not the Hanging Rain's numbers: there you should float, here you should have time to throw a thread.

| | Ordinary | High Islands & Black Above |
|---|---|---|
| **Gravity, and so every jump** | 1; 3.5 Blocks high | the same |
| **Fastest fall** | 20 Blocks a second | **12** |
| Falling through the whole layer, 100 Blocks | about 5 s | about 8.5 s |

- **Only under open sky:** no back wall behind you. In rooms, in the towers, in the Great Clock and in every boss place the ordinary numbers count, so no fight there changes.
- For players only. Glider and wings sink more slowly than this anyway and keep their numbers.

## 4. Hush, Crumble and Hurry

The evil is the order that stopped the city, leaking. **A new World gets one of two,** picked by you or by the seed: the Hush or the Crumble.

| | **The Hush** | **The Hurry** (its opposite) |
|---|---|---|
| Looks | Pale, colourless, dust hanging still | Bright, humming, springs uncoiling |
| Does | Your jump and fall are slowed; still figures wake as you pass | Ground bounces you; everything moves a quarter faster |
| Only here | Hush glass | Tight springs |
| Spreads into | Natural ground, vines, water | Natural ground, timber beams, brass ore |

### The Crumble, the other evil

Where the Hush holds everything still, **the Crumble lets go of everything.** The city's metal is ageing all the lost time at once.

| | **The Crumble** |
|---|---|
| Looks | Dark blue-green crust, wet shine, flakes falling; it creaks and pings. Green is Reed's colour too: the Art Director must keep them apart |
| Rule | A Firm Block turned green **gives way** 1.5 seconds after you hang from or stand on it, with a crack you hear. It grows back after 8 seconds |
| Danger | The fall, not the blow. Keep moving, or bring your own footing |
| Spreads into | Natural ground, timber beams, brass ore |
| Only here | Green bronze (makes tuning bells and the Glassblower brow plate, as Hush glass does) and patina: a dye, and a trap floor you can build |
| Mobs | 21 Scaler and 22 Hinge Hound ([Mobs](mobs.md#the-crumble-pair)) |

It never gives way within 12 blocks of a lit lamp, never takes the frame of a boss place, and hooks and lamp posts you placed hold. The three ways of stopping it are the Hush's, below, and the Hurry pushes it back too.

The World starts with one patch of its evil. The Hurry appears after the great turning point (a mid-game boss), and the two push each other back where they meet.

**Friends stop it** three ways: a **lit lamp** keeps a circle of 12 Blocks clean; a **trench** 3 Blocks wide or a wall of placed Blocks 3 thick blocks it ([Creeping](living-world.md#creeping)); a **tuning bell**, carried and struck, cleans a patch. Two friends who strike two bells at once clean far more. **It spreads only while somebody is playing**, and never into a Base.

## 5. Time, weather and traps

**The clock starts, but never arrives.** The great hand creeps towards midnight, and at one minute before, the Keeper drags it back. That loop is our day, about 24 minutes, and the hand in the sky shows it.

| Time | Length | What changes |
|---|---|---|
| **The Bright** | about 15 minutes | Lamps bright, gentler Mobs |
| **The Dim** | about 9 minutes | Lamps dim, harsher Mobs, rarer finds |

The final ending lets midnight strike.

**How it changes** ([#67](https://github.com/edisonmalasan/project-lantern/issues/67), Game Designer, 2026-12-24, not played):

- **The change takes 30 seconds and lies at the start of the new part:** the first 30 seconds of the Dim get dark, the first 30 of the Bright get light. It is even, and daylight reaches from 10 to 3 Blocks one Block at a time.
- **On the surface, Mobs come little by little** as it gets dark, and all at once by the rules of day when the Bright begins ([in numbers](mob-numbers.md#as-the-dim-falls)).
- **A new World begins at the start of a Bright, already light.** So does an old World without a clock when it is first opened.
- **While all players lie in beds, only the World's clock runs 5 times as fast.** Darkness and the numbers of Mobs follow the hour, so there the change takes 6 seconds. How often a Mob comes, healing, potions and every other timer keep their pace.

### The moon dial

A painted disc on the Great Clock moves one notch each time the Keeper drags the hand back, so one round is four days (about 96 minutes). You see it in the sky. It changes odds, never what you own.

| Face | What it favours |
|---|---|
| Lamp | A calm night |
| Drop | Spray on 1 day in 2, rare fish, the only time a High Tide comes |
| Gear | Pumps and drills a quarter faster; ore within 8 Blocks glints through the wall |
| Blank | Rare Mobs twice as often; the Night of Lost Things in 1 Dim of 3 |

After the ending, a fifth face sometimes shows a true moon: the rarest night, when the Borrowed Moon can be found.

**In numbers** (Game Designer, 2026-12-24, first guesses):

| What | On its face | On the other three | So on average |
|---|---|---|---|
| **Spray** | 1 day in 2 | 1 in 6 | 1 day in 4, as [the weather](living-world.md#5-weather-and-the-sky) says |
| **Night of Lost Things** | 1 Dim in 3 | 1 in 8 | about 1 Dim in 6 |

- **Before the dial comes (step 3)** the averages count.
- **Gear:** a drill stays under [the cap on digging](gear-and-growing.md#pick-or-drill). Carts, tickers and everything else on a thread keep their time, so that no machine somebody built falls out of step.
- The glint is the one of the *Finder's potion*, only nearer. With both, the potion's 20 Blocks count, and its glints on the [edge of the screen](#what-a-screen-is-in-blocks).
- One World Event in a Dim: on the Blank *The Long Dim* is rolled first, then the Night of Lost Things.

### Ice

**You slide and keep your speed.** These are the first numbers for [#81](https://github.com/edisonmalasan/project-lantern/issues/81), still to be tried in play.

- Ice in any land, clear ice and a Frost Gulp's strip are slippery. Snow gives you a hold. What counts is the ground under your middle, or the nearest ground under your feet if you hang over an edge. In the air nothing changes. With Thumb Skates you turn as on grass.
- **A player** has **25 %** of the usual speeding up and **6 %** of the usual slowing down. At a run of 9 Blocks a second, you reach that speed in 0.4 s and turn round in 0.8 s. Let go and you slide for about 1.4 s and 6 Blocks.
- Come off a thread or out of a dash faster than a run and keep pushing the same way. You keep that speed until the ice ends.
- **A Mob on its feet** walks as usual. When it stops on ice it slides on for **1** Block, stopping short of an edge or at a wall.
- **A rush** has [its own rule](first-lands-mobs.md#the-whitewood). If it runs its full distance and ends on ice as warned, it slides another 4 Blocks in 1 s. Only the first 2 can hurt, and nobody is hit twice. Ice that appears after the warning adds no danger.

### Loose ground

**Salt and rubble fall** when undercut; silt and snow hold their shape. A trickle of dust warns for half a second. Falling ground hurts (never the last of your health) and **does not bury you**: it pushes you out to the nearest space. Nothing falls inside a Base.

| Weather | What it does |
|---|---|
| Spray | Water falls from the wave: pools fill, lampcaps grow |
| Gale | Pushes you in the air, and lengthens a swing with the wind |
| Soot fog | You see 8 Blocks; lamps make holes in it ([numbers](living-world.md#how-far-you-see-in-a-storm)) |
| Falling Hour | Now and then a clock piece drops from the sky and leaves a Fallen Clock Hand |

| Trap | Warning | Tether answer |
|---|---|---|
| Hour weight (drops and rolls) | Chain creaks, dust | Swing up out of its way |
| Pin organ (darts) | Keys click down | Pull your friend back |
| Steam valve | Whistle | Cross above it |
| Trip thread | A visible line | Do not touch; Reel past |
| Spring plate | Raised brass | Throws you, or your friend, on purpose |

No trap kills from full health. Players can pick up a trap and place it again.

## 6. How the computer makes a World

One seed number decides everything. **Only the Host makes the World**, so two computers never have to get the same sums.

1. **Lay the ground line.** Gentle hills, never a step over 3 blocks, a flat stretch of 40 at the middle.
2. **Band the layers**, with wavy borders.
3. **Place lands** left to right ([exact bands](places-step-3.md#1-where-the-walk-begins--3a-3b-3c)): Two Shores (Long Shore and Short Shore) at both edges, the Locked Library near one, Whitewood and Singing Dunes on opposite sides of the Long Meadow in the middle, Sunk City and Heartworks below the Meadow, Big Green beyond the Dunes.
4. **Cut chambers for swinging**, not noise alone: 20 to 40 wide, 8 to 14 high, with a ceiling of firm stone. Inside: floors and ledges at most 3 apart upwards, gaps of 4 (jump), 8 (dash) or 16 with hooks (thread).
5. **Join them** with tunnels at least 3 high and shafts with a ledge every 3 or a sound overhang every 5.
6. **Roughen** walls with noise, never into the space steps 4 and 5 cleared.
7. **Stamp handmade rooms:** boss places, ruins with treasure, Lamplighter's Rooms. Those that must stay whole get a shell that cannot be dug. Boss places are reserved before step 4, so no cave is cut in half.
8. **Lay ores** by depth: deeper is better. Where each one lies is below.
9. **Fill water** as still pools. How they flow: [liquids](liquids.md).
10. **Scatter finds** to the quota in section 8. Then **cut slopes** (below).
11. **Set the start** and a lit lamp on the flat stretch. **Bury the Residents who knock:** Crumb about 8 blocks under the start, not beside the lamp, and no two Residents within 80 blocks of each other. **Dab** lies in a block of ice in the cold ground under the Sunk City (step 4). The first playable step leaves the Residents out.
12. **Check** (below). A failed check repairs the spot; a failed repair makes that region again.

### Slopes

Single steps look like stairs, so the World maker takes the corner off them, in natural ground only.

- **Where:** a surface that changes by exactly one Block. The last Block of the higher side becomes a one-across, one-down slope. The same, mirrored, on ceilings.
- **Stays square:** a drop of two or more (a wall or a gap's lip, so jumps are as they look), a ledge one Block wide, a single spike or notch, handmade rooms, boss frames, and the walls of a water tank.
- Cutting only ever opens space, so no path gets narrower. The thread holds a sloped Firm Block like any other. A slope keeps its shape until it is dug or hammered.
- **Ceilings always. Floors only if the trial [#26](https://github.com/edisonmalasan/project-lantern/issues/26) shows you can walk and dash up them.**

### Where the ores are

From [the crafting sheet](crafting-and-home.md), which says what each one makes.

| Ore | Where |
|---|---|
| Brass | Firm ground of the surface and the Sunk City |
| Cold iron | Hard ground deep under the Sunk City (Caverns). Most of it in the hard ground of the Whitewood |
| Blue copper | Hard ground of the Wheelhouse, Cisterns and under the Big Green |
| Singing nickel | Deep ground, at the bottom of the Caverns |
| Clock silver | The Low Fires ([where every metal lies in a Small World](ticket-small-ore.md#31-which-where-how-much)) |

Scrap lies in heaps in the Long Meadow and Sunk City. Thunder tin and dawn metal are not dug: they are melted from tight springs and star gears.

### The checks

A test walker moves over the finished blocks using **comfortable** moves (up 3, across 4, or 8 with a dash, thread 6), not the best possible ones. It must:

- reach every boss place and every shelled room **from the start and back**, digging only ground the first pick can cut;
- find a way out of every shell, and out of every pool deeper than 3;
- find no shell that walls in the start.

**What this can promise:** the main places can be reached. It cannot promise that players will not trap themselves by digging and building. For that: **hold Heal for 3 seconds, out of a fight, to return to your last lamp.** Nothing is lost. It counts only from a new press, when no heal can start and no friend is on your thread ([screens](screens-and-controls.md), section 1).

**Every required path can still be finished alone.** No door needs two players.

## 7. Locks, when players can dig

A height or a gap is no longer a lock, because you can dig or build past it. Locks are now:

| Lock | Opened by |
|---|---|
| Hard ground | A better pick, from a boss's material |
| Sealed brass shell | The boss that holds it |
| Deep water, silt, shutters | Skim, Tailwind: shortcuts and treasure, not the only way |

The Reel, Skim and Tailwind stay joys that save time and reach treasure.

### Locked chests

Two kinds. A locked chest cannot be broken or dug out.

| Lock | Where | The key, from whom | Inside, besides the usual |
|---|---|---|---|
| **Banded chest** (stage 4) | Wheelhouse and Cisterns | **Click** hands it over when you first meet, after Neverback | Long Swing |
| **Hour chest** (stage 7) | Heartworks | **Dot** has a letter for you with it inside, after Brass Contrary | Backwards Key |

**A key is never lost and never a chore:** it is yours for good, takes no bag place, is never used up, and opens every chest of its kind in any World. Each player gets their own contents. A friend who joins later gets theirs from the same Resident.

## 8. Reward per minute

The rule: **never a screen with nothing that glints.** An explorer passes about 3000 blocks in a minute (a guess).

| About every | You find | World quota |
|---|---|---|
| Screen | A pot, plant or ore glint | 2 per 350 blocks |
| 1 minute | An ore vein, 6 to 15 blocks | 1 per 3000 |
| 3 minutes | A chest | 1 per 10,000 (about 120 in a Small World) |
| 5 minutes | A small land or handmade room | 1 per 15,000 |
| 15 minutes | A spare flame, a spare wick, a rare weapon or a movement item | 1 per 45,000. **Spare wicks: two in a Small World,** one of them in the Dark Square. [How many of each](finds.md#the-rare-find-how-many) |
| 30 to 60 minutes | A boss place | By hand |

Each player gets their own chest contents. What rarity a find has is the Game Designer's (#19).

## 9. Bosses in a World you can dig

Preparing the ground is part of the fun. Hiding in it must not win.

1. **Each boss has a place**, stamped in by hand, with a frame that cannot be dug. Sizes and how each is set into a World: [boss places](events-and-places.md#3-boss-places).
2. **Preparing counts:** hook posts, lamps and furniture stay. Platforms help until an attack finds them.
3. **Walls do not last:** any Block a player placed breaks when a boss's body touches it in an attack, platforms too.
4. **Each boss has one attack that passes through blocks**, shown clearly first.
5. **Its weak point asks for movement**, never just standing and hitting.
6. **Leave, and it resets:** the fight ends and the boss heals. In a place with walls: when nobody has stood in its frame for 3 seconds. In the open: 40 Blocks away.
7. **A boss woken elsewhere** needs open space of 40 by 20, or the summon refuses and says why.

**The Bell:** it hangs in a Belfry on the surface, about 28 wide and 13 high inside, like today's arena. Platforms built before the fight help you reach its Clapper: that is allowed. A wall in front of the Sweep shatters. A Slam breaks the floor you laid, down to the hall's own. The Toll passes through everything, so you dash through its gap. A trench does not save you: nobody can dig the hall's floor, and it heals if nobody stands in its frame. [All of it in numbers](bosses-and-their-weapons.md#old-hush-among-blocks).

## 10. The first playable step

| Thing | Value |
|---|---|
| Size | 400 × 120 blocks (45 seconds across) |
| Layers | Surface (top 50), underground cellars (bottom 70). **Unlit caves and cellars count as dark,** so dark-only Mobs live there |
| Land | Sunk City (older sheets split it into Lamp Streets above and Sunk Streets below) |
| One of each find | Brass ore, pot, chest, spare flame, Lampcap Cellar, Lamplighter's Room |
| Also | A few old drain pipes in cellar walls, for the Downpipe. Bed springs in old beds in empty houses, and flat stones in dry stream beds in the Sunk City |
| Boss place | One Belfry with the Bell (built) |

It leaves out spreading, time, weather, traps, water and Residents. Crumb's knock under the start comes in the step after it. Spare wicks belong to stage 3, so there is none here. Until there is water, the Silt Diver drops a second silt pearl instead of an air potion.

### A slice of it, 52 × 22 blocks

```
....................................................
..........................................o.........
..=====.............................................
..=...=......................########...............
..=...=....S.L.......p.......#......#...............
################.....###########....#####....#######
################.....###########....#####....#######
###########......................########....#######
########.............................###.....#######
######.............o...........................#####
#####...........................................####
#####....c.............................vvv......####
########.......####........####.......vvvv.....#####
###############ddd#........#######################ss
###############ddd#........######################sss
################dd#........#sssssssssss##########sss
#########.......................sssssssssss.....ssss
########...F....................ssssssssssssssssssss
########.......................sssssssssssssssssssss
########ppp.....########sssssssssssssssssssssss..sss
################ssssssssssssssssssssssssssssssssssss
ssssssssssssssssssssssssssssssssssssssssssssssssssss
```

`#` stone (firm), `d` rubble and `s` silt (loose: no thread), `=` the Belfry's frame (drawn small here; the real one is about 28 by 13), `.` air, `S` start, `L` lamp, `o` hook, `c` chest, `F` spare flame, `p` pot, `v` brass ore.

It is a sketch of what step 4 should cut: two chambers with ceilings to swing from, a shaft down, and ground to dig. It has not been walked by a checker.

## For others

- **Game Designer (#19):** pick speeds, block hardness, what the thread holds.
- **Lead Programmer:** block data, sending it to Guests, and whether 400 × 120 and then 2000 × 600 fit 8 GB.
- **Art Director:** 1-unit blocks, and each land's look. Ground you can hold must look different from loose ground.
- **Writer:** every name here, done on 2026-12-23 ([our words](words-and-story.md)).
- **Level Designer next (#29):** the creatures.
