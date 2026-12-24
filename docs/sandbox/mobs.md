# Mobs: who lives in the dark, and what they carry

Ticket [#29](https://github.com/edisonmalasan/project-lantern/issues/29), map #17. Written 2026-12-23 by the Level Designer. On paper: **nothing here is built or tried, and new numbers are guesses.** Names are working names. Places follow [the World](world.md). Health, damage and drop odds follow [the weapons sheet](weapons-and-rarity.md), sections 5 and 6, unchanged.

**The idea:** a Mob here is a small machine or a stopped person still doing its old job. You are in the way. So each one can be read, and most can be tricked.

## 1. Rules for every Mob

### The warning

- Every attack has **three signs: its outline changes, it makes its own sound, and at least 0.5 seconds pass** (0.8 for a heavy hit).
- The part that will hurt glows in a danger colour. A heavy hit glows **and** shakes. Colour is never the only sign.
- The glow is a light of its own: **darkness never hides it.**
- No Mob attacks from outside the screen of the player it attacks.
- Touching a Mob does not hurt. Only attacks do.

### Ground that was dug or walled

| Mob moves by | On dug or built ground |
|---|---|
| Walking | Steps up 1, jumps 2 up and [2 across](mob-numbers.md#how-far-a-walking-mob-jumps), drops any height. It stops at a gap it cannot jump |
| Flying | Goes round. It waits if there is no way |
| Digging | Through loose ground only, and you see the bubbling or dust |

- **No Mob breaks a placed Block** unless its entry says so. Some World Events do, with a warning.
- A Mob with no way to you for 8 seconds loses interest and goes back to its job. Walls are a fair answer to Mobs, unlike bosses.
- A Mob stuck in a pit can be beaten there, and drops as usual. One left off every screen for 30 seconds is taken away.

### How many, and when

| Where | At once, near one player | Note |
|---|---|---|
| Surface, lit | up to 3 | |
| Surface in the Dim, or underground | up to 5 | |
| Deep, or a World Event | up to 7 | |

- Each friend nearby adds 2, up to 12 on one screen. **At most 3 attack at once;** the rest circle and wait.
- They appear **only off every player's screen**, with 3 blocks to spare.
- **Never within 12 blocks of a lit lamp, and never in a Base** that has a light, except in a World Event that attacks it.
- Where you have stood still for 2 minutes, nothing new comes.

[What "near" is, how far off and how often they come, and what counts as standing still](mob-numbers.md#where-and-when-a-new-mob-comes). [How large each is](mob-numbers.md#how-large-each-is).

### Darkness

- In the Dim and in unlit caves: more Mobs, other kinds, and better finds.
- A Mob outside your Light shows as **two small lamps for eyes**, or its own glow, before you can see its shape.
- Some are changed by light itself (6, 18). Your Light is a tool against them.

### Shared fairly

Everybody who took part gets their own drop. Each player has their own count towards the special thing.

## 2. Who lives where

Numbers are those below. Words are others: [Mobs in numbers](mob-numbers.md) has them step by step. How fast each moves, how far it reaches and how long it rests is there too. "After" means after the Turning Point, when every Mob of an earlier stage also gets one new move.

| Biome (Layer) | Bright | Dark or Dim | World Event | After |
|---|---|---|---|---|
| Lamp Streets (Roofline) | 1, 2, 3; in the Spray 24, in much wind 25 | 5, 6 (also in unlit cellars by day) | Night of Lost Things: 7. Cart Race: 1 | Hurry patches |
| Sunk Streets (Under-streets) | 4, 3 | 4, 5, 6 | Silt Rises | 18 |
| Wheelhouse (Deep Halls) | 9, 10 | 9, 2 | Night Shift | Iron Oiler |
| Cisterns (Deep Halls) | 11 | 11, 3 | Flood | Lamp Snapper |
| Windy Roofs (High Spray) | 14 | 14, kite flocks | Gale: 15 | 15 |
| Heartworks (Deep Halls) | 16, 17 | 16, 17 | Skipped Tick | Quicker ticks |
| Wave's Foot (Roofline) | 8 | Wreck Lamps | Low Tide | Stranded crews |
| Wild Glasshouse | 13 | 13, Seed Spitters | Big Bloom | 19 |
| Frost Yard | 12 | 12, 6 | Hard Frost | Black ice Porter; on sick ice every second 12, 11 or 6 in its sick form |
| Salt Flats and Galleries | 1, 23 | 5 | Salt Storm: 26 | 15; on sick salt every second 5, 23 or 1 in its sick form |
| Locked Library | Paper Clerks | 16 | Late Fees | 17 |
| The Star Machine | Brass Moons | Brass Moons | Stars in Line | 16 |
| Foundry (Low Fires) | 20 | 20 | Boil-Over | Hurried Cook |

**Layers without a Biome:** plain Roofline 1, 2, 5; plain Under-streets 3, 4; plain Deep Halls 7, 9; Low Fires 20; open High Spray 14.

| Small biome | Who | Small biome | Who |
|---|---|---|---|
| Lampcap Cellar | 6 | Bank Vault | Strongbox Walkers |
| Glass Cave | Chime Mites | Pin Cellar | 2 |
| Moth Loft | 5 | Dark Square | 18 |
| Candle Works | Wax Dippers | Fallen Clock Hand | 10 |
| Old Tramway | 7, Tram Riders | Hanging Rain | none |
| Sunk Ballroom | 17 | Drifting Roofs | 14 |
| Lamplighter's Room | none | Stopped Shrine | its keeper (a mini boss) |
| Great Pipe | 3 | | |

**The evils:** 18 lives in the Hush, 21 and 22 in the Crumble, 19 in the Hurry. There, other Mobs move slower or faster with the ground.

## 3. The first twenty

★ marks the six for the first playable step. Health is for the stage, with hits to beat from a same-stage weapon. Damage is before armour.

### ★ 1. Trundler · stage 1 · 30 (3 hits) · 20

- **Look:** a squat handcart with a lamp in front and felt on its wheels.
- **Moves and attacks:** rolls on patrol, leans back with a creak (0.6 s), rushes 8 blocks, then pants.
- **Answer:** jump it, then hit. Dash through works too.
- **Its own idea:** **it cannot stop.** Rushing into a wall leaves it stunned for twice as long; a ditch you dug catches it with wheels spinning.
- **With a friend:** it rushes one, the other hits.
- **Special:** Felt Soles (worn on its wheels).

### ★ 2. Wick Snipper · stage 2 · 40 (3) · 26

- **Look:** a pair of tailor's shears walking on their points.
- **Moves and attacks:** hops in short steps. Opens wide with a rasp (0.5 s), then snaps forward.
- **Answer:** down-hit from above; dash past while it is open.
- **Its own idea:** **it hunts your thread, not you.** It springs at a taut thread and cuts it, so swinging near one needs timing.
- **With a friend:** it cuts the thread between you. One swings as bait, the other strikes its back.
- **Special:** Second Knot (tied to its handle).

### ★ 3. Downpipe · stage 2 · 40 (3) · 26

- **Look:** a crooked drain pipe with one lamp eye in its elbow.
- **Moves and attacks:** travels only through pipes and walls you can see into ([which mouths belong together](mob-numbers.md#pipe-mouths)). Pokes out, gurgles (0.7 s), spits a slow ball of water.
- **Answer:** dash under the ball; strike while it is out.
- **Its own idea:** **plug its holes with your Blocks** and it must come out of the one you left, where you are waiting.
- **With a friend:** one plugs, one waits.
- **Special:** Spare Fuse (a coil round its neck).

### ★ 4. Silt Diver · stage 2 · 40 (3) · 26, heavy 52

- **Look:** a round brass diving helmet with two spade hands.
- **Moves and attacks:** swims under silt, showing a line of bubbles. The bubbles stop (0.8 s), then it bursts up.
- **Answer:** step off the spot, or hang from a Firm Block above it.
- **Its own idea:** **it follows the sound of digging,** even when it sees you. Dig to call it where you want it.
- **With a friend:** one digs as bait; the other hooks its helmet with the thread as it surfaces and drags it out.
- **Special:** Lamplighter lamp cage (its helmet).

### ★ 5. Moth Lamp · stage 2, dark · 40 (3) · 26

- **Look:** a tall thin figure under a fringed lampshade, with paper moths round it.
- **Moves and attacks:** drifts slowly. Tilts its shade with a rustle (0.6 s) and pours out moths in a fan.
- **Answer:** dash through the fan; a swing clears moths.
- **Its own idea:** **the moths go to the brightest thing.** Put down a lamp and they leave you; heal, and they come to you.
- **With a friend:** whoever has more Light draws them, so trade places.
- **Special:** Porch Light (the lamp it carries under its shade).

### ★ 6. Button Thief · stage 2, dark · 40 (3) · 26

- **Look:** a hunched sack on spindle legs, sewn shut with big buttons.
- **Moves and attacks:** sneaks up behind, grabs a few coins or a material from your bag (it giggles and lifts its arm, 0.8 s), and runs.
- **Answer:** turn round; chase with dash; catch it with the thread.
- **Its own idea:** **a coward that keeps everything.** Catch it and you get your things back and more. In your Light it freezes, pretending to be luggage, as long as it has stolen nothing.
- **With a friend:** one lights it, one grabs.
- **Special:** Button Mice (peeping from the sack).

### 7. Lost Postman · stage 3 · 70 (4) · 34

- **Look:** a stooped clock figure with a swollen bag and a peaked cap.
- **Moves and attacks:** hurries along, reading addresses. Winds his arm with a paper crackle (0.6 s), throws three letters like cards.
- **Answer:** jump between them; hit a letter to send it back.
- **Its own idea:** **carry one of his dropped letters to its door** (a marked spot nearby) and he thanks you and leaves a gift instead of fighting.
- **With a friend:** he addresses one of you; the other can walk up.
- **Special:** Returned Post (in his bag).

### 8. Salvage Crane · stage 2 · 40 (3) · 26

- **Look:** a little crane on a raft with a magnet on a line.
- **Moves and attacks:** swings the magnet like a flail after a winch whine (0.6 s).
- **Answer:** jump the low swing; run in under the high one.
- **Its own idea:** **its magnet is a hook.** Swing from it and it cannot pull back; it also fishes fallen items out of water, and you can rob it.
- **With a friend:** one hangs on the magnet, tipping the crane.
- **Special:** Ear Trumpet (its foghorn, small).

### 9. Oiler · stage 3 · 70 (4) · 34

- **Look:** an oil can with a long neck on three wheels.
- **Moves and attacks:** leaves slick trails. Tips back with a glug (0.6 s) and squirts an arc.
- **Answer:** stay off the floor; swing over.
- **Its own idea:** **its oil works for anyone.** You slide faster on it, other Mobs fall over, and a Spark weapon sets the trail alight.
- **With a friend:** one leads it in circles, one lights the ring.
- **Special:** Boiler Suit boots (its wheel guards).

### 10. Stilt Wheel · stage 3 · 70 (4) · 34, heavy 68

- **Look:** a toothed wheel on two long legs, with a crank on its back.
- **Moves and attacks:** strides over gaps. Raises a leg with a ratchet clatter (0.8 s) and stamps.
- **Answer:** dash away; hit the planted leg.
- **Its own idea:** **you can ride it.** Hold its crank with the thread when it is tired and climb on; it strides 8 gaps until it shakes you off.
- **With a friend:** one rides and steers, one fights from the ground.
- **Special:** Folding Wheel: turn its key, and a small Stilt Wheel of your own unfolds to ride.

### 11. Tin Snapper · stage 4 · 110 (4) · 42

- **Look:** a long jaw of riveted plate, like a stove door with fins.
- **Moves and attacks:** lurks in water, its lamp showing. Ripples gather (0.7 s), then it leaps in an arc and bites.
- **Answer:** dash past; strike at the top of the leap.
- **Its own idea:** **hook it in the air and land it.** On dry floor it flops, helpless, and takes double.
- **With a friend:** one stands as bait at the edge, one hooks.
- **Special:** Kitemaker boots (worn as fin covers).

### 12. Frost Porter · stage 3 · 70 (4) · 34

- **Look:** a porter in a frozen greatcoat with a crate of ice on his back.
- **Moves and attacks:** slides on ice. Heaves the crate with a groan (0.8 s) and throws it.
- **Answer:** dash under it.
- **Its own idea:** **the crate stays as a Firm Block for 10 seconds:** a step, a shield or something to hang from. Make him throw it where you want one.
- **With a friend:** one baits the throw, one climbs.
- **Special:** Porter's Grips: on ice you stop when you let go, and still keep your speed while you run.

### 13. Angry Gardener · stage 4 · 110 (4) · 42

- **Look:** a gardener's frame with shears, a watering arm and a flowerpot head.
- **Moves and attacks:** tends its beds. Snips twice in the air (0.6 s), then lunges.
- **Answer:** jump back, then up-hit its head.
- **Its own idea:** **it attacks anything that steps on its beds, Mobs too.** Lead them across. What it waters grows into a ladder of roots.
- **With a friend:** one treads the beds, one strikes its back.
- **Special:** Living Coat, a piece without a set: out of a fight, standing still on soil slowly heals you, up to half your health.

### 14. Kite Warden · stage 5 · 160 (4) · 60

- **Look:** a thin figure with a spool for a body, flying a great kite of patched cloth.
- **Moves and attacks:** hides behind posts. The kite folds with a snap (0.7 s) and dives.
- **Answer:** sidestep; hit the kite when it sticks.
- **Its own idea:** **the kite is a moving hook.** Swing from it up to the Warden; cut the string and both fall.
- **With a friend:** one holds the kite down, one crosses.
- **Special:** Kite Family (folded on its back).

### 15. Gale Coat · stage 6, only in a Gale · 250 (5) · 82, heavy 164

- **Look:** an empty greatcoat filled by the wind, with a weather vane through its collar.
- **Moves and attacks:** blows about in loops. Balloons with a roar (0.8 s) and sweeps through.
- **Answer:** hang on a hook and let it pass under.
- **Its own idea:** **take away its wind.** Behind a wall you built, it sags to the floor.
- **With a friend:** one tethers its sleeve, the other hits.
- **Special:** Storm Rooster (the vane itself). It can also be made from this Mob's cloth.

### 16. Latecomer · stage 7 · 390 (5) · 100

- **Look:** a clock figure with a pale outline that lags behind it.
- **Moves and attacks:** steps with each tick. The outline draws back (0.6 s), then both strike.
- **Answer:** its blow lands **where you were one second ago.** Keep moving.
- **Its own idea:** **make it hit itself:** walk a circle so your old place is where it now stands.
- **With a friend:** it chases one person's past; the other is safe to strike.
- **Special:** One Second Late (its dark blade).

### 17. Stand-in · stage 7 · 390 (5) · 100

- **Look:** a faceless stage dummy on a wheeled stand, in a patched cape.
- **Moves and attacks:** bows, then repeats **your last three moves** against you, each after its pose (0.6 s).
- **Answer:** think about what you do; a move you make is one it learns.
- **Its own idea:** **show it something silly:** heal, or swing at air, and it copies that and leaves itself open.
- **With a friend:** it copies the last to hit it, so take turns.
- **Special:** Your Double (the dummy itself bows to you).

### 18. Hush Figure · stage 2 to 5 · stage health · stage damage, heavy

- **Look:** a pale townsperson stopped in mid-step, covered in Hush dust.
- **Moves and attacks:** **moves only outside every player's Light.** In the dark, its joints click as it closes; an arm rises (0.8 s).
- **Answer:** keep your Light on it; hit it while still.
- **Its own idea:** beaten under a lit lamp, it wakes, says one line and walks to your Base as a visitor.
- **With a friend:** one watches it while the other digs.
- **Special:** Stopped Button: stand still for a second and Mobs take you for one of the stopped people.

### 19. Humming Top · stage 6 · 250 (5) · 82

- **Look:** the governor of a great clock that is gone: a steel spindle on one point, three arms with brass balls that rise as it turns, a key low on the spindle ([its body](creatures-other-lands.md#the-humming-top)).
- **Moves and attacks:** bounces off walls, turning faster; a rising whirr (0.6 s) before each pounce.
- **Answer:** dash under; wait for the spin to tire.
- **Its own idea:** **hold its key with the thread** to slow it. Once it has run down, it is harmless and plays a tune that fills Light.
- **With a friend:** one bounces it, one catches the key.
- **Special:** Toymaker coat (with the hole for the key).

### 20. Furnace Cook · stage 7 · 390 (5) · 100, heavy 200

- **Look:** a furnace on bowed legs carrying a long ladle.
- **Moves and attacks:** lifts the ladle with a hiss (0.8 s) and pours molten brass.
- **Answer:** swing over; hit the open furnace door after a pour.
- **Its own idea:** **spilled brass cools into Firm Blocks.** Make it pour you a bridge or a wall.
- **With a friend:** one stands where the bridge should end.
- **Special:** Two Halves lamp cage (its furnace grate).

### The Crumble pair

Only in a World whose evil is the Crumble. Stage 2 to 5, with that stage's health and damage.

**21. Scaler.** A window cleaner on a fraying rope, with a long scraper.
- **Moves and attacks:** lets itself down from above. Raises the scraper with a squeal (0.8 s) and scrapes away **the Block you hang from**.
- **Answer:** change hooks; up-hit it.
- **Its own idea:** **its rope is Firm:** swing from it and you drag it down with you.
- **With a friend:** one hangs as bait, one cuts its rope.
- **Drops:** green bronze; often a patina pot.
- **Special:** Loose Button: while you fall, Mobs lose you.

**22. Hinge Hound.** A heavy dog made of rusted hinges.
- **Moves and attacks:** creeps, creaking. Its ears clank flat (0.6 s), then it bounds.
- **Answer:** jump over; strike its back while it gathers itself.
- **Its own idea:** **it is too heavy for green ground.** Make it pounce onto a weak floor and it goes through.
- **With a friend:** one lures, one waits below.
- **Drops:** green bronze; often a stiff hinge (trapdoor Blocks).
- **Special:** Squeaky Pup, a small hinge dog that follows you and clanks its ears before a weak floor.

**Green bronze, not bell bronze:** bell bronze is Old Hush's own, and opens the next metal. From a stage 2 Mob it would let you walk past the boss. Green bronze does what Hush glass does: tuning bells and the Glassblower lamp cage.

### The Salt Rake and three Mobs of the weather

Stage, health and damage are those of the first table in [the weapons sheet](weapons-and-rarity.md#5-numbers-from-start-to-end). 24 to 26 come only in their weather, so their special thing drops twice as often as its Rarity says and has a recipe. The whole of each: [the World on its own](filling-gaps.md#three-mobs-of-the-weather-that-were-only-names).

| # | Mob | When, where · step | Stage, health, hit | Its one idea | Warning | Best answer |
|---|---|---|---|---|---|---|
| 23 | **Salt Rake** | Salt Flats · 6 | 3 · 70 · 34 | Draws a line in the salt, and the ground along it throws up salt: Slipping | The line, 0.6 s | Jump the line |
| 24 | **Puddle Jack** | the Spray · 6 | 2 · 40 · 26 | Jumps out of the puddle nearest to you | Ripples and two bubbles, 0.6 s | Put a Block or a lamp on the puddle |
| 25 | **Loose Laundry** | air of 10 or more · 7a | 2 · 40 · 26 | Lifts you 6 Blocks by the hand and lets go | The sleeve reaches out, 0.7 s | Hold on to it with the thread: a kite |
| 26 | **Grit Whirl** | Salt storm · 6 | 5 · 160 · 60 | Draws you in and throws you up 5 Blocks | It narrows and whistles, 0.8 s | Throw anything in, and it chokes |

### Six sick forms

On sick ice or sick salt every second one of the old Mob appears like this: same health, same damage, same drops, one new move. All in step 6 ([warnings, answers and finds](filling-gaps.md#2-six-mixes-a-sick-mob-and-a-find-for-each)).

| Ground | Hush | Crumble | Hurry |
|---|---|---|---|
| **Ice** | Posed Porter (12): his crate hangs in the air for 6 s | Ice Snapper (11): knocks from under the sheet | Skating Thief (6): cannot stop |
| **Salt** | Still Lamp (5): its moths stay in the air for 8 s | Loose Rake (23): rakes the ceiling | Bouncing Cart (1): from heap to heap, higher each time |

## 4. Rare ones, mini bosses and the fun ones

| Kind | What it is |
|---|---|
| **Gilded** versions | 1 in 200 of any Mob: brighter, faster, runs more, drops its special thing **surely** |
| **Great** versions | 1 in 50: bigger, one extra move, double materials |
| Mini boss: Night Cart | A Trundler train of five, 670 health. Each cart beaten makes the rest faster; uncouple it with the thread |
| Mini boss: Green Mother | A slow animal of moss and root, 2,530 health, whose back is a garden bed. It comes on [Visiting Day](more-bosses-and-events.md#4-mini-bosses). It never hits you: what it plants does |
| Mini boss: Shrine Guard | A third of its stage's boss. It copies the tool in the figure's hand; beaten without hurting the figure, it gives that tool ([all three](filling-gaps.md#three-mini-bosses-with-one-line-each)) |
| Thief | 6, and the Magpie Kite that steals a dropped find |
| Cowards | 6, and the Tin Porter, who runs to friends for help |
| Fight each other | 13 against all; Hush and Hurry Mobs on their border |
| Ride | 10; a wheeled Trundler once stunned; the Crane's raft |
| Lead into a trap | 1 into pits, 4 by sound, 5 by light, 7 to his door |
| Harmless, to catch | Lamp Sparrows, Button Snails, a tin frog that points to chests |

## 5. Drops

Odds are the weapons sheet's: Ticking 1 in 10 (certain at 20), Chiming 1 in 25 (50), Striking 1 in 50 (100), Midnight 1 in 100 (200). Always: coins and 1 to 3 of the material. Often: 1 in 3 of the second thing. **Agreed by the Game Designer on 2026-12-23,** with changes to 10, 13, 15 and 18. The rules for each item are in [the weapons sheet](weapons-and-rarity.md), sections 4 and 6.

| # | Mob | Material: its use | Second thing | Special thing, rarity |
|---|---|---|---|---|
| 1 | Trundler ★ | Scrap: first weapons, lamps | Felt: beds, rugs, Outfits | Felt Soles, Ticking |
| 2 | Wick Snipper ★ | Snipper iron: better axe and hammer, Lamplighter boots | Thread wax: dyes, Rope shots | Second Knot, Ticking |
| 3 | Downpipe ★ | Lead pipe: lamp posts, pumps, Boiler Suit coat | Water shot: from step 4 on. Until then a second lead pipe | Spare Fuse, Ticking |
| 4 | Silt Diver ★ | Silt pearl: Lamplighter lamp cage, pearl lamps | Air potion: for water. Until there is any, a second silt pearl | Lamplighter lamp cage, Ticking |
| 5 | Moth Lamp ★ | Paper wing: paper lanterns, two coats | Lamp oil: lamps, waking a beaten boss again | Porch Light, Ticking |
| 6 | Button Thief ★ | Button: beds, Toymaker lamp cage | Its stolen coins | Button Mice, Ticking |
| 7 | Lost Postman | Stamp: Kitemaker lamp cage, notice boards, the Games Post | A letter: a map to a chest | Returned Post, Chiming |
| 8 | Salvage Crane | Magnet iron: a magnet that pulls drops to you, Steady potion, the drill | Fishing bait | Ear Trumpet, Ticking |
| 9 | Oiler | Oil: Boiler Suit boots, pumps | Slick shot | Boiler Suit boots, Chiming |
| 10 | Stilt Wheel | Cog: machines, Boiler Suit lamp cage, the drowned watch | Spring: tickers, spring traps | Folding Wheel (something to ride), Striking |
| 11 | Tin Snapper | Riveted plate: see-through tank Blocks, the drowned watch | Food fish | Kitemaker boots, Chiming |
| 12 | Frost Porter | Cold iron ore: the stage 3 metal, once your forge can melt it | Ice Blocks: Frost shots, Mint ice | Porter's Grips (Accessory), Ticking |
| 13 | Angry Gardener | Living wood: furniture | Seeds | Living Coat (Armour without a set), Chiming |
| 14 | Kite Warden | Kite cloth: the Glider, Glassblower boots, the kite | Long string: rope Blocks, the kite | Kite Family, Chiming |
| 15 | Gale Coat | Storm cloth: wind machines, Storm Rooster | Bottled gust | Storm Rooster, Striking, **1 in 25, certain at 50**, or made from 30 storm cloth and 10 vane feathers |
| 16 | Latecomer | Pale spring: Two Halves coat, the Carried Flame | Time potion | One Second Late, Midnight |
| 17 | Stand-in | Grease paint: Two Halves boots, the Stage Outfit | A mask to wear | Your Double, Midnight |
| 18 | Hush Figure | Hush glass: tuning bells, Glassblower lamp cage | Hush dust: Hush traps | Stopped Button (Accessory), Ticking |
| 19 | Humming Top | Tight spring: thunder tin, springboards, Toymaker coat | Music box: Singing Tower | Toymaker coat, Chiming |
| 20 | Furnace Cook | White slag: white slag Blocks, Two Halves lamp cage | Heat potion | Two Halves lamp cage, Striking |
| 21 | Scaler | Green bronze: tuning bells, Glassblower lamp cage | Patina pot: a dye, weak floors to build | Loose Button (Accessory), Ticking |
| 22 | Hinge Hound | Green bronze: tuning bells, Glassblower lamp cage | Stiff hinge: trapdoors | Squeaky Pup (a pet), Chiming |
| 23 | Salt Rake | Salt crystal: Salt fish | Felt: beds, rugs, Outfits | Long Teeth (Accessory, trade), Ticking |
| 24 | Puddle Jack | Hose rubber: Air Hose, Puddle Boots | Siltweed: potions | Puddle Boots (Accessory, moving), Ticking |
| 25 | Loose Laundry | Felt: beds, rugs, Outfits | Button: beds, Toymaker lamp cage | Big Shirt (Outfit), Chiming |
| 26 | Grit Whirl | Salt crystal: Salt fish | Gem: House of Candles, Gem Lamps | Dust Goggles (Accessory, light), Chiming |

**After the Turning Point,** any Mob beaten in sick ground below the Under-streets leaves one thing more, 1 in 8: a **quick drop** in the Hurry, a **slow drop** in the Hush or the Crumble (step 7a).

**"Its stolen coins"** are what it took from you, and they [come back surely](mob-numbers.md#the-silt-diver-the-moth-lamp-and-the-button-thief-in-detail), not 1 in 3. Besides them the Button Thief has no second thing.

**Armour:** every piece can also be made at a bench, so nobody waits for luck. Mobs drop five of the eighteen pieces as a shortcut (4, 9, 11, 19, 20).

**Weapons the sheet gives to Mobs, all placed:** Returned Post, Porch Light, Button Mice, Kite Family, Storm Rooster, One Second Late, Your Double.

**Six Mobs carry one thing more,** 1 in 50 each: [those that stop an effect](gear-and-growing.md#who-carries-the-things-that-stop-an-effect).

**A rule for new Mobs that come only in some weather or World Event:** their special thing drops twice as often as its Rarity says, and has a recipe from their own material.

## 6. What to try early, and what is dear

**Try first, in plain shapes, two players:**

1. **Walking on dug ground.** Trundlers and Snippers on a cave that changes as you dig, the same on both screens.
2. **The thread on a Mob:** hooking, dragging and cutting. None of this exists today.
3. **Three attackers in the dark:** can both players still read every warning?

| Cost (guess) | Mobs | Why |
|---|---|---|
| Small | 1, 3, 6, 8, 9, 12, 18 | Few parts, simple moves |
| Medium | 2, 4, 5, 7, 11, 13, 19, 20 | A new behaviour or material change |
| Large | 10 (riding), 14 (a moving hook), 15 (wind), 16, 17 (they copy players) | New code that must agree online. 17 is the dearest: cut its copying to one move first |

**Art:** about 8 to 15 picture parts each, 160 to 300 for the twenty (guess). Shared wheels, lamps and keys across Mobs would lower it.

**The first playable step** needs only 1 to 6, in that order. Trundler is already designed in full.
