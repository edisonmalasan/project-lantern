# The living World

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the Level Designer, for decisions 30 to 34 and [QA's strict check](coverage-user-list.md). **Nothing here is built, and every number is a guess.** It adds to [the World](world.md) and [the World maker](first-world-maker.md); where it differs, this one wins. "Step" means a step of [the roadmap](roadmap.md). Machines, wires and building have a later sheet.

## 1. Biomes by counting Blocks

**Replaced by [Which land a place is](lands.md#which-land-a-place-is).** What follows is the old counting, kept for its history.

**Step 1 builds the counting** (a foundation, decision 33). Each Biome's own Blocks arrive with the Biome.

### The window

| Thing | Rule |
|---|---|
| Window | **49 wide × 33 high**, centred on the player's Spot: 24 to each side, 16 up and down. Spots outside the World count nothing |
| What counts | The kind of **the Block in the Spot**, natural or placed. Back walls, liquids, objects and furniture do not. A platform does not |
| Switched off | A Block that a machine has made see-through and passable **still counts** |
| Sick Blocks | A turned Block keeps its kind and gains a **sickness** (Hush, Crumble or Hurry). It counts for both |
| When | Every half second for each player. Each PC counts for its own screen and sound; the Host counts for Mobs and fishing |

**For the Lead Programmer:** a Spot needs two marks now, **off** (1 bit) and **sickness** (none, Hush, Crumble, Hurry: 2 bits). The shape needs 3, so all fit in the one byte beside the Block.

### Which Blocks, and how many

| Order | Biome | Blocks that count | Needed | Blocks arrive |
|---|---|---|---|---|
| 1 | Star Machine | star brass | 170 | step 8 |
| 2 | Locked Library | shelf Block | 180 | step 6 |
| 3 | Heartworks | cog brass | 210 | step 8 |
| 4 | Foundry | slag brick | 230 | step 8 |
| 5 | Lampcap ground | lampcap soil | 90 | step 3 |
| 6 | Cisterns | tank tile | 190 | step 4 |
| 7 | Wheelhouse | pipe brick | 190 | step 3 |
| 8 | Windy Roofs | roof slate | 150 | step 7 |
| 9 | Wild Glasshouse | root soil, living wood | 200 | step 7 |
| 10 | Frost Yard | ice, frost stone | 240 | step 6 |
| 11 | Salt Flats | salt, salt crust | 220 | step 6 |
| 12 | Wave's Foot | shell sand, wet plank | 180 | step 6 |
| 13 | Sunk Streets | silt, sunk brick | 180 | **step 1** (silt) |
| 14 | Lamp Streets | cobble | 180 | step 3 |

**When none reaches its number,** the layer of the player's Spot decides: High Spray → open sky; Roofline → **Lamp Streets**; Under-streets → **Sunk Streets**; Deep Halls → plain Deep Halls; Low Fires → plain Low Fires. So the first World needs no new Blocks.

**When two or more reach theirs:** the highest `count / needed` wins (compare as `countA × neededB` against `countB × neededA`, whole numbers). A tie: the lower Order.

**No flicker:** the Biome you are in stays while its count is at least `needed × 9 / 10` (rounded down) and no other Biome that reaches its full number has a higher ratio.

### The evils, on top

Count the Spots of each sickness in the same window. **150 or more** puts that evil on top of the Biome: a sick Frost Yard is both (a mixed Biome, with its own Mobs and fish). If two reach 150, the larger count wins; a tie: Hurry, then Crumble, then Hush. It leaves below 135.

### What changes at once

| Changes | How |
|---|---|
| Music and background | Cross-fade in 1 second |
| Water colour | At once, for the water on your screen |
| Mobs | What can appear **from now**. Those already there stay |
| Fishing | The table of the Biome at your **float**, counted by the Host round the float |
| Weather you feel | The storms of section 5 follow your Biome |

A Biome never changes movement: silt slows and ice slides because of the Block you stand on.

### Tests

| Given | Answer |
|---|---|
| Under-streets, plain stone all round | Sunk Streets |
| Roofline, 179 silt in the window | Lamp Streets |
| Roofline, 180 silt | Sunk Streets |
| Then silt falls to 162 | still Sunk Streets |
| Then 161 | Lamp Streets |
| 200 silt and 200 tank tile | Sunk Streets (200/180 beats 200/190) |
| 190 silt and 210 tank tile | Cisterns (210/190 beats 190/180) |
| 180 silt, all switched off | Sunk Streets |
| 150 Hush ice and 90 clean ice | Frost Yard with the Hush |

## 2. Places that players make

### A town (step 5)

| | |
|---|---|
| **Counts** | Residents with a room whose door is within 60 Blocks of you, left or right and up or down. A housed pet counts as half, rounded down in total |
| 3 or more | Ordinary Mobs appear a third as often. The town tune. Twice as many small animals |
| 5 or more | No ordinary Mobs appear |
| Never stops | World Events, bosses, a Dinner bell, a Loud potion's doubling |

It goes by rooms, not by the Block window, and counts on top of any land.

### A place of remembrance (step 5)

We left gravestones out so that nobody's Base fills with them. So:

- **A World setting, "Remembrance"**, off unless the maker of the World turns it on. The Host may change it.
- On: falling leaves a small **memorial lamp** where you fell. Never in a Base or a boss place (then at the nearest Spot outside). Anybody takes it away with one swing; nothing is lost with it.
- Players can also **craft** memorial lamps (Workbench, 4 stone and 1 lamp), with the setting on or off. Both kinds count, and so does the *Lantern for the late*. Each is a lamp like any other.
- **6 or more in the Block window:** a low **mist**. Mobs of the Dim appear by day, and a Clock Bench there shows **mist recipes** (items: Game Designer). Below 5, it lifts.
- The mist never covers a warning.

### Any Biome, anywhere (with each Biome)

*(Using the current lands in [lands.md](lands.md#which-land-a-place-is).)* Put down enough of its Blocks in any layer and it **is** that land: its music, Mobs, fish and weather. It gives **no** chests, ore, boss place or find that is made with the World. A boss that needs a land accepts a made one if its place also has 40 × 20 open.

## 3. Spreading and cleaning

### The great stripe (step 6)

At the Turning Point, two slanting bands turn at once: one **Hurry**, one of the World's own evil, **one in each half** (section 4).

| Thing | Rule |
|---|---|
| Width | World width ÷ 50, so 40 in a Small World |
| Shape | From the surface to the bottom of the Caverns, moving 1 Spot outwards for every 2 down |
| Where it starts | 250 to 450 columns from the start (Small; larger Worlds in proportion), from the seed |
| Leaves alone | **Every Block a player placed**, inside or outside a Base; Spots within 12 of a lit lamp; rooms of a Base; boss places |
| Warning | The sky shows two slanting lights for 60 seconds, and the map draws where they will fall |

### Creeping

Every 30 seconds of play, each sick Spot has a chance to turn **one** healthy Spot within 3 (across, down or slanting) that its evil can turn. Loaded or not makes no difference; the Host does it for the whole World, a few chunks at a time.

| When | Chance |
|---|---|
| Before the Turning Point | 1 in 40 |
| After it | 1 in 10 |
| After [Late Bloomer](more-bosses-and-events.md) is beaten | 1 in 20 (**halved**) |
| Nobody playing | none |

**A placed Block is never turned,** wherever it stands, and the Crumble never makes one give way. Every Spot carries the mark "placed by a player".

**What stops it:** a lit lamp's 12, a Base, a gap of **3 or more** empty Spots, or a wall of placed Blocks **3 or more** thick. **Choice:** 3, where world.md says a 4 wide trench or a brass wall.

**What turns:** natural ground is the same for all three.

| | Hush | Crumble | Hurry |
|---|---|---|---|
| Stone, cobble, silt, salt and salt crust, ice, frost stone, root soil, sand, shell sand | yes | yes | yes |
| Vines | yes | – | – |
| Water, natural or poured (not wax, brass or undo water) | yes | – | – |
| Timber beams, brass ore | – | yes | yes |

Never back walls, never furniture, never a placed Block. **Water is no Block:** a Spot of it stays sick while water stands in it, and you move a third slower there. If it runs off, the sickness is gone. Water in a Base or within 12 of a lit lamp never turns, as everything there.

### Ways to clean

| Way | What it does | Step |
|---|---|---|
| Lamps, trenches, tuning bell | As in world.md | 3, 6 |
| **Clearing chalk** (thrown) | Cleans a 5 × 5 patch. Bought by the handful | 6 |
| **Hand bellows** (held) | A puff 12 long, 3 wide, that cleans, or with another bottle turns ground Hush, Crumble or Hurry. Uses bottles | 6 |
| **Bottles** | One holds 10 puffs. *Clearing bottle* (step 6), *sick bottle* with your World's own evil (6), *Hurry bottle* (7): [recipes](crafting-and-home.md#6-everything-else-you-can-make), later also from Bellow. Sick ground made on purpose is never within 12 of a lit lamp or in anybody's Base | 6, 7 |
| **Wind organ** (after the Keeper) | A jet 30 long, 9 wide, that reshapes **lands**: with a land's cartridge it turns stone, soil and their kin into that land's Blocks. Never a placed room, boss place or ore. It is made at the Clock Bench from the hand bellows and the Keeper's steel. **A cartridge:** an empty one, filled with 40 Blocks of the land from your bag; it lasts for 20 jets | 8 |

**Tests:** a sick Spot beside healthy stone and a lamp 12 away: never turns. A 3-wide gap: never crosses. With the chance set to 1 in 1, one tick turns exactly one Spot for each sick Spot that has one in reach.

## 4. The World's two halves (steps 3 and 6, with each land)

The seed picks which side of the start is the **cold half**. The other is the **green half** (exact Small World bands: [places-step-3.md](places-step-3.md#1-where-the-walk-begins--3a-3b-3c)).

| Cold half | Green half | Both or the middle |
|---|---|---|
| Whitewood | Big Green | Two Shores (Long Shore and Short Shore), one at each edge |
| Locked Library, near that edge | Singing Dunes, between Meadow and Big Green | Long Meadow and Sunk City, middle |
| Cisterns, mostly | Toad Court (Star Machine), deep under Big Green | Wheelhouse, Heartworks, Caverns |
| Bank Vault, Dark Square | Hanging Rain, Moth Loft | High Islands and Low Fires, all the way across |
| The Library's boss | Big Green bosses | Great Pipe, Lamplighter's Rooms, everything else |

**Test on any full World:** every land in the first two columns has its whole region on its own side of the start.

## 5. Weather and the sky

**Where, land by land, since 2026-12-25: [all lands in one table](lands-table.md).** The places named here are the city's old Biomes; the numbers hold.

### The wind, always there

One whole number, **−40 to +40**; positive blows to the right. The Host picks a new aim every 5 minutes and moves 1 step every 2 seconds. You see it in flags, smoke, falling spray and a small vane on the screen.

| Strength | Name | Does |
|---|---|---|
| 0 to 9 | Calm | Nothing |
| 10 to 24 | Breezy | Pictures, kites, seeds drift |
| 25 to 40 | **Gale** | Outdoors and in the air, pushes you at strength ÷ 16 units a second (at most 2.5). A swing with it is longer |

Never pushes indoors (a back wall behind you) or below ground. The number: step 3. The push: step 7.

**The push, in numbers** (Game Designer, 2026-12-24, first guesses). In Blocks a second, on top of your own speed, in the air only:

| Weather | Wind | Push |
|---|---|---|
| Gale | 25 to 40 | strength ÷ 16: 1.6 to 2.5 |
| Blizzard, in the Whitewood | at least 30, blowing the way it already blows | 1.9 to 2.5 |
| Sandstorm (old Salt storm), in the Singing Dunes | 25 to 40 | strength ÷ 8: 3.1 to 5. You run 9, so you can always come home against it |

- **On a thread** it does not push you. Instead, your swing's top speed grows by the push while you swing with the wind, and nothing is lost against it. Let go, and the ordinary push carries you: in a flight of 1 second you come 3 to 5 Blocks further in a Gale, up to 10 in a Sandstorm.
- **Before step 7** a Blizzard and a Sandstorm have everything but the push.
- **A held thread, a wall you hold and ground under you** always win against it.

### The rest

A day is one round of the clock, 24 minutes. Weather is the Host's, the same for all; what you see of it follows your land.

| Weather | When | How long | Changes | Seen before it hurts | Step |
|---|---|---|---|---|---|
| **Spray** (rain) | 1 day in 4 | 4 to 8 min | Lampcaps grow twice as fast, better fishing, **Puddle Jack** appears | Darkening sky, first drops 30 s ahead. It does not hurt | 3 (Puddle Jack 6) |
| **Blizzard** | Spray, seen from the Whitewood | as the Spray | [You see 8 Blocks](#how-far-you-see-in-a-storm), the wind there is at least 30, twice the Frost Porters | Howl and white edge, 30 s | 6 |
| **Thunderstorm** | A Spray while the wind is 25 or more. 1 Spray in 4 raises it to 30 | as the Spray | Dark sky, lightning, Residents and pets **go indoors** (they still sell at the door) | See below | 6 |
| **Sandstorm** | Wind 25 or more, the Singing Dunes, the Bright | until the wind drops | [You see 7 Blocks](#how-far-you-see-in-a-storm), twice the push of a Gale, **Grit Whirl** appears | A white wall on the horizon, 20 s | 6 |
| **Soot fog** | 1 day in 8, never with a Spray or a Gale | 5 to 8 min | Sunk City (and open caves beneath the Meadow). [You see 8 Blocks](#how-far-you-see-in-a-storm). **Every lit lamp makes a clear hole 8 Blocks round it.** Twice the Moth Lamps | The lamps get a grey ring, and far roofs vanish, 30 s | 6 |
| **Night of falling lights** | 1 Dim in 12 | 5 min | Small lights fall outdoors and can be picked up ([four uses](filling-gaps.md#what-falls-from-the-sky-rows-22-and-81-step-6)); rare small animals | A rising whistle and a white ring where each lands, 1.5 s | 6 |

**Lightning:** every 6 to 14 seconds, near one player outdoors, on the highest solid Spot of a column within 20. **1.2 seconds before:** a crackle, your flame leans, and a violet ring and thin line mark the Spot. It takes a quarter of full health within 1.5, never the last of it, breaks nothing and never falls in a Base. A **lamp post** takes every strike within 12: a lightning rod you can build. A falling light takes a tenth, on the same terms.

### How far you see in a storm

By the Game Designer, 2026-12-24, first guesses. **The number is the distance from your own middle, in every direction, at which the fog is full.** The 2 Blocks before it are the soft edge; nearer than that all is clear. A [screen](world.md#what-a-screen-is-in-blocks) reaches 12.5 to each side and 7 up and down, so a storm takes the sides of the picture and leaves you above and below.

| Weather | Clear up to | Fog full at | Hidden at each side |
|---|---|---|---|
| Blizzard | 6 | **8** | 4.5 Blocks |
| Soot fog | 6 | **8** | 4.5 Blocks |
| Sandstorm | 5 | **7** | 5.5 Blocks |

**Drawn above the fog, in all three and up to the edge of the screen:**

1. **Every warning,** with the whole outline of the Mob that gives it, from its first moment.
2. **Everything that will hurt or hurts now:** shots, lines on the ground, traps' danger colour, the ring of a lightning.
3. **Your friends' lamps,** and the arrow to a friend who is off the screen.
4. **Hooks and other targets in reach of your thread** (6 Blocks).

- **So these stay fair,** though they reach further than you see: Downpipe's water ball (12), Moth Lamp's moths (9), Frost Porter's crate (8, and 8 more after the Turning Point) and Salt Rake's line (8). You see the Mob the moment it begins, and its attack all the way.
- **What the fog does hide:** ground, holes, finds, and Mobs that are not attacking, their eyes too.
- **Each player has their own fog,** round their own middle. The Host counts nothing with it: Mobs see as far as ever.
- **Soot fog's holes** are clear for everybody: 8 Blocks round a lit lamp, the last 2 of them soft. A lamp that you carry or wear makes none.
- ***Dust Goggles*** thin the fog, in all three and in pollen, to **a fifth of its strength** everywhere: you see to the edge of the screen through a light haze. For the wearer only. No Accessory shows more than the screen.
- In a boss place there is no fog, whatever the weather.

## 6. Traps

**The rule for every trap:** (1) its body can be seen before it is set off, with a small danger-colour part that glints even in the dark; (2) at least **0.5 s** and a sound of its own between setting off and harm; (3) never kills from full health; (4) can be picked up and built with.

| On the list | Ours | Seen first by | Where | Step |
|---|---|---|---|---|
| Dart | **Pin organ** | Holes in the wall, a red key | Any cellar | 3 |
| Boulder | **Hour weight** | Its chain | Caverns | 3 |
| Geyser | **Steam valve** | A brass nozzle, wisps | Wheelhouse | 3 |
| Trigger | **Trip thread**, **Spring plate** | The thread; raised brass | Anywhere | 3 |
| Explosives | **Popper mine** | A fuse sticking out | Caverns; from step 8 on also the Low Fires | 3 |
| Bouncing boulder | **Rubber drum** | Stripes, it wobbles | Heartworks | 8 |
| Life boulder | **Paste flame**: looks like a spare flame, rolls | It does not flicker | Caverns | 5 |
| Upside boulder | **Balloon weight**: falls **up** | A taut rope to the floor | Toad Court (Star Machine) | 8 |
| Rainbow boulder | **Paint drum**: leaves colours that hurt for 3 s | Drips | Sunk Ballroom | 5 |
| Magma boulder | **Coal drum**: leaves a burning trail | Glow and smoke | Low Fires | 8 |
| Dung boulder | **Glue pot**: slows, barely hurts | A sticky ring under it | Candle Works | 5 |
| Rolling cactus | **Bramble wheel** | Thorns shiver | Big Green | 7 |
| Gas | **Soot bellows** | Black dust at its mouth | Sunk City | 5 |
| TNT barrel | **Oil barrel**: a hit or a spark sets it off, 3 s | The label flame | Wheelhouse | 5 |
| Cracked brick | **Cracked shelf**: breaks under you after 0.5 s | The crack, falling dust | Locked Library | 6 |
| Rigged chest | **Ticking chest**: 1 s of ticking after the lid; step away | A thin red thread at the hinge. A friend can hold it shut with the Tether | Any, 1 chest in 30 | 5 |

### The traps in numbers

Added on 2026-12-24 by the Game Designer (AI). First guesses, not played. `python tools/balance.py` checks each line against its stage.

| Trap | Stage | To you | To Mobs | Warning, s | How far, how fast | What else it does | Again after |
|---|---|---|---|---|---|---|---|
| **Pin organ** | 2 | 26 | 21 | 0.6, the key turns | 5 pins, 12 far at 16, a stripe 1 high | – | 2 s |
| **Hour weight** | 3 | heavy 68 | 80 | 0.9, the chain rattles | 3 wide, falls at 20, then rolls downhill at 8, up to 20 past its landing or until a wall | Breaks no Block | once; it lies there |
| **Steam valve** | 3 | 34 | 30 | 0.7, it whistles | A jet 1 wide, 6 long, for 1.5 s | Pushes you 6 Blocks along the jet; Wet | 4 s |
| **Trip thread** | 3 | none | none | none of its own | Ends up to 16 apart (`\|dx\| + \|dy\| ≤ 16`, horizontal or vertical, both ends included — up to 17 cells across) | Sets off what it is tied to, and that gives its own warning | 1 s |
| **Spring plate** | 3 | none | none | 0.5, it clicks | Throws 8 up, or 10 to the side (jump, dash or Tether ends the 0.5 s sideways flight early) | Small Mobs lie for 1 s where they land | 1 s |
| **Popper mine** | 3 | heavy 68 | 80 | 0.9, the fuse | 2.5 around it | Clears 3 × 3 of natural ground up to hardness 2 | once; gone |
| **Paste flame** | 4 | 42 | 56 | 0.7, it stops burning | Rolls towards you, 12 far at 7 | Bursts at the first thing it touches | once; gone |
| **Paint drum** | 3 | 34 | 40 | 0.7, the lid pops | Rolls 16 at 8 | Its paint is in the danger colours and costs 10 a second for 3 s | once; it lies there empty |
| **Glue pot** | 2 | 13 | 7 | 0.6, it gurgles | Rolls 10 at 5, a puddle 4 wide for 6 s | Stuck | once; it lies there |
| **Soot bellows** | 2 | 13 each second in it | 7 | 0.8, it breathes in | A cloud 4 around it, for 3 s | Faint. Mobs in it lose you for 4 s | 8 s |
| **Oil barrel** | 3 | heavy 68 | 100 | 3.0, the label burns | 4 around it | Burning. Clears natural ground up to hardness 2, 3 around it. Sets off the next barrel after 0.5 s | once; gone |
| **Ticking chest** | 3 | heavy 68 | 60 | 1.0, it ticks | 3 around it | What lies in it is never hurt. Held shut with the thread for 1 s: nothing happens at all | once; then a plain chest |
| **Cracked shelf** | 5 | none | none | 0.5, it cracks | The Block under you and its neighbours, 3 wide | You fall. It is whole again when nobody stands in it | 8 s |
| **Bramble wheel** | 4 | 42 | 42 | 0.8, the thorns shiver | Rolls 20 at 9, faster downhill, 14 at most | Three hits of any weapon break it | once; it lies there |
| **Rubber drum** | 7 | 100 | 156 | 0.7, it wobbles | Bounces 5 high at 9, eight times | Hit it, and it flies the way you hit | once; it lies there |
| **Coal drum** | 7 | 100 | 156 | 0.8, it hisses | Rolls 16 at 9 | A trail that is Burning, for 5 s | once; it goes out and lies there |
| **Balloon weight** | 8 | heavy 240 | 440 | 0.9, the rope snaps | 3 wide, falls **up** at 14 | Hold on, and it takes you along. It is slower with you: 8 | once; it hangs under the ceiling |

- **Stage** is that of the place where the World sets it first. Deeper, the same trap has the hit of that place's stage: small, normal or heavy as here.
- **Never from full health to nothing:** all that one setting-off does to one player together stops at **60% of their full health**, in every mode. After it the usual second in which nothing hurts you begins.
- **Set off by** a player, a Mob, a thing that is thrown, or — for Spring plate, Hour weight, Steam valve and Popper mine — the **end** of a Tether within 0.5 of a Block of their mark (not a thread that only passes through); the Trip thread is the one that a swinging line sets off too. A Ghost and a small animal set off nothing.
- **For Mobs** the number grows with the furthest stage the World has reached, so an old trap in your wall stays useful (**not built: 21 for now**, in `3C.2b`). Bosses take a quarter of it, and the same boss at most once in 2 s from all traps together (also `3C.2b`). A Mob beaten by a trap counts as nobody's hit, so it pays **only those players who hit it themselves** (**trial**).
- **One you built** hurts friends and you as a natural one does. It never hurts a Resident, a house pet or what is placed.
- **Picked up** with the hammer from the side that does not hurt, or once it has gone off. *Once* means: a natural one is then a thing for your bag, except where it says gone. Machine traps (those with seconds in the last column) go on by themselves.
- **At most 12** loaded organs may warn or fire at once across all loaded circuits in the World (`Resetting` holds no place). The next waits until a place frees (**trial**; **watch:** with four players in four places one player's traps can make another's wait).
- **Good Eyes** shows them within 20 Blocks, those off the picture as a glint [on its edge](world.md#what-a-screen-is-in-blocks); without it the glint reaches 12.5.

**Built trial rules (`3C.2`, Pin organ and Trip thread) — trial, to be judged by playing** (exact numbers in [step-3-numbers.md](step-3-numbers.md#3c--six-devices)):

- **Tied circuits:** one Trip thread can fire one or more tied Pin organs under one shared activation id, so one crossing hurts any player or Mob at most once across the whole group; tied organs do not watch ahead of themselves. Digging away the Block beneath an organ, beneath the lower end of an upright thread, or beneath either end of a level thread removes the trap (without dropping an item yet); removing a thread unties its organs so they watch ahead of themselves again.
- **Active only near players:** a thread with its tied organs (or an untied organ with its pin lane) runs and ticks only while all of it is within loaded ground near some player, freezing in place when nobody is near and resuming where it left off.
- **Dodging and hits:** players judge their own pin hits on their own screen, while the Host judges Mobs directly. A pin claimed by one player stops for other players, and a pin that stops at a Mob hits nobody behind it; however, because player claims arrive from the player's PC, a Mob standing behind a player can be hit on the Host before the player's claim arrives (**trial**). Pins pass harmlessly through a player who cannot be hurt right now or who is inside Great-Uncle Gulp.
- **Mob rewards:** a trap counts as nobody's hit, so a Mob beaten by a trap pays only those players who hit it themselves, and a resting Kind Shade takes no double wake-up hit (**trial**).
- **Later (`3C.2b`):** disarming with the hammer, thrown things and Tether ends setting off an untied organ, Mob trap damage growing with the furthest World stage (**not built: 21 for now**), and quarter damage against bosses.

**Test:** a player with 100 health and no Armour, in stage 1 things, walks into each of the seventeen at full health and is still standing, also with two barrels side by side.

## 7. Seeds (step 8)

They replace the list in [events-and-places.md](events-and-places.md) section 5. **Their exact numbers, and the seeds that change the World's shape: [seeds](seeds.md).** A seed changes the recipe or one World rule; the maker's checks run on every mix, and a mix that fails 20 attempts says so.

### The nine special seeds

Chosen from the New World list.

**Both Troubles**
The Hush starts in one half and the Crumble in the other.
Both evils' finds, in one World.

**Wax Works**
Pools, rain and traps are wax; candle people's furniture everywhere.
Sticky, slow and full of soft landings.

**Iron Hour**
Mobs and bosses hit harder and each boss gains one move from Very Hard.
Better finds. A seed for players who have finished.

**Birthday City**
Lanterns everywhere, cake hats, Residents arrive on the first day.
Gentle and silly: the Parade can start at once.

**Hungry Dark**
Outside lamp light your own Light drains, and empty it costs health.
Food matters: a meal slows the drain.

**Harmless Walk**
The sign at the start says there are no traps. There are five times as many.
Every one still warns.

**Upside Clock**
You start in the Low Fires.
The sky is the last place you reach.

**One Roof**
You start on one small roof in the High Islands sky layer with a lamp, a tree and a box.
Everything else is far below or must be grown and fished.

**Midnight Sharp** (joins them all)
All eight above at once, with One Roof set in the Low Fires.
Its own last boss: **All Hands**, the first three main bosses woken together (Game Designer).

### The 38 secret seeds

Each is words found on a plaque in some World. Once found, it is in the list and **may be mixed** with any other and with a special seed.

| # | Name | The one change |
|---|---|---|
| 1 | High Water | sea level up to the surface |
| 2 | Long Night | the clock stays in the Dim |
| 3 | Loose Ceilings | chamber ceilings are rubble |
| 4 | Raining Upwards | everywhere you jump half as high again and fall at 8 at most ([numbers](world.md#hanging-rain-in-numbers)) |
| 5 | Every Lost Thing | the lost-property stall comes every Dim |
| 6 | Everybody Home | the early Residents are there at the start |
| 7 | Already Turned | the World begins after the Turning Point |
| 8 | Sick City | every turnable Spot starts with the World's evil, but 60 round the start |
| 9 | Turned Too Tight | the same with the Hurry |
| 10 | Spotless | no starting patch of evil |
| 11 | Restless Ground | creeping chances × 4 |
| 12 | Two Libraries | a Locked Library near each edge |
| 13 | No Sky | ground line at y = top − 8 |
| 14 | Only Roofs | rock between chambers is air |
| 15 | Wet Cellars | every chamber floor holds water 3 deep |
| 16 | Dry City | no water pools |
| 17 | Brass Cellars | pools below the Sunk City are molten brass |
| 18 | Rich Seams | ore veins × 2 |
| 19 | No Shears | Wick Snippers never appear |
| 20 | Full Pockets | chests × 2 |
| 21 | Pottery | pots × 3 |
| 22 | Orchard Streets | trees × 3 |
| 23 | Bare Streets | no trees; timber only from beams |
| 24 | Crowded | Mob caps + 3 |
| 25 | Nobody Out | no ordinary Mobs |
| 26 | Golden Day | Gilded Mobs 1 in 20 |
| 27 | Big Ones | every ordinary Mob is a Great one |
| 28 | Hooks Everywhere | fixed hooks × 5 |
| 29 | Frozen Street | surface ground is ice |
| 30 | Springy | a long fall bounces you |
| 31 | Never Still | wind never below 25 |
| 32 | Always Spraying | Spray without end |
| 33 | Loud Sky | every Spray is a thunderstorm |
| 34 | Unseen City | natural Blocks are drawn only inside your Light |
| 35 | Wet Paint | every natural Block has a random paint |
| 36 | Little Flame | your Light reaches half as far |
| 37 | Bright Burns | in the Bright, outdoors, you lose 2% of health a second without a hat or shade, never the last of it |
| 38 | Far Homes | each Team starts at its own lamp, far apart |

**Built last in step 8,** because they are costly: 13 No Sky, 14 Only Roofs, 38 Far Homes and the special seed One Roof.

**Who wins in a mix:** 8, 9, 10 and Both Troubles' patches: only one of 8, 9, 10. 15 or 16, not both. 22 or 23. With 25, seeds 24, 26 and 27 do nothing. 13, 14, Upside Clock and One Roof: only one. The New World list greys out what cannot join and says why.

## What I doubt

- **13, 14, One Roof and 38** are not small: each needs its own start and its own checks.
- Block counts are untried: a made land may be too cheap, a natural one may not reach its number.
- Creeping over a Large World may cost the Host too much; it may have to creep only in chunks seen.
- Puddle Jack, Grit Whirl and All Hands are only names here.
