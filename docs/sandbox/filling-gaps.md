# Filling the gaps

Written 2026-12-24 by the Game Designer (AI) for the Producer. **Paper only: nothing here is built or played, and all numbers are first guesses.** Part 1 gives what the [second places sheet](places-two.md) asked for. Part 2 goes through [QA's strict check](coverage-user-list.md) of the user's list, row by row.

I touched no other sheet. Section 13 lists the lines in others that should change. Names are working names; the Writer checks them.

# Part 1: finds for the places

## 1. The six Biome chest weapons

**All of step 7b, stage 7, Midnight Rarity.** Each bends one rule of the game:

| Chest | Weapon | Class | The rule it bends |
|---|---|---|---|
| Glasshouse | **Runner Bean** | Flock | A thread is gone when you let go |
| Frost | **Cold Storage** | Steel | A Mob you beat is gone |
| Salt | **Pinch of Salt** | Shot | An effect runs out |
| Hush | **Thin Air** | Shot | A thread needs something to hold on to |
| Crumble | **Give Way** | Steel | The ground stays where it is |
| Hurry | **In Advance** | Spark | You can only spend Light that you have |

**How strong.** As everywhere: Rarity is no bigger number. A stage 7 weapon does 78 at three a second, so Steel 234 a second, Shot 140, Spark 175 free, Flock 164 by hand and 70 by the helper.

| Weapon | Start | Hit | Rest | Uses a second | Damage | A second | Reach (Blocks) |
|---|---|---|---|---|---|---|---|
| Runner Bean, the vine | 0.30 to grow | stays | – | 2 hits | 35 | 70 | where it grew, and 3 round it |
| its baton | 0 | 0.10 | 0.23 | 3 | 55 | 164 | 1.4 |
| Cold Storage | 0.10 | 0.10 | 0.20 | 2.5 | 94 | 235 | 2.2 |
| Pinch of Salt | 0.06 | flies | 0.44 | 2 | 70 | 140 | 7, a cone |
| Thin Air | 0.10 | flies | 0.40 | 2 | 35 out, 35 home | 140 | 14 |
| Give Way, the blow | 0.16 | 0.12 | 0.32 | 1.7 | 140 | 233 | 2.6 |
| Give Way, the throw | 0.50 to pry, 0.10 | flies | 0.50 | 0.9 | 257 | 233 | 10 |
| In Advance | 0.06 | flies | 0.34 | 2.5 | 70 | 175 | 12 |

The rules for all weapons and the eight tests that every weapon gets are in [first weapons](first-weapons.md#2-rules-for-all-nine). Below stand only the things of their own.

### Runner Bean · Flock · Glasshouse

| | |
|---|---|
| **What it is** | A baton with a bean pod at its end. One helper key for each vine, at most three |
| **Trick** | Hold a thread for at least 0.4 s and let go: **a vine grows where the thread was**, from end to end, and stays 12 s. Hold attack while you let go, and none grows |
| **The vine** | Everybody may take hold of it, **anywhere along it**, as if it were a row of hooks. You can stand on it if it slants by less than 45 degrees. Its thorns hit every Mob that touches it, twice a second |
| **Where it hits** | Within 3 Blocks of the vine, a tendril goes for whatever the baton touched last. One target |
| **Light** | Pass it 1 Light down a thread and it stays 12 s more. If one end is in soil it bears a bean every 10 s, three at most: 1 Light for whoever picks it |
| **Thread** | It is made of threads. The best use is a swing: the vine of your last swing is the ladder for the next |
| **A friend** | A thread between two of you becomes a bridge for the other two |
| **Friend, 150 ms later** | Everybody sees the thread already, so the vine grows for all when the Host says yes. Whoever holds on is moved by their own PC, as on a hook |
| **Blocks** | It grows only through free Spots. A Block placed in it cuts it there; the longer part stays |
| **Sound** | A creak like a new shoe, then small leaves opening, one by one |
| **Look** | Dark green, thin, with pale flowers. **Never cyan**, so nobody takes it for a thread |
| **Own tests** | A thread held 0.39 s gives none, 0.41 s gives one. A fourth vine takes away the oldest. A Block in the middle of a 6 long vine leaves one of 3. Two players on one vine when it goes: both let go and fly on |
| **Version 1** | Vine as a row of hooks, thorns. **Version 2:** tendril, beans |
| **Host decides** | That it grows, how long it stays, every hit of the thorns. The swing itself: the owner |
| **To draw** | Small: a rope of leaves in repeating parts, one flower, one bean |

**Fun if** somebody builds a whole climbing frame in the air and forgets the Mob.

### Cold Storage · Steel · Frost

| | |
|---|---|
| **What it is** | An iceman's hook on a long handle, white with frost |
| **Trick** | **A small Mob you beat stays standing, as ice, for 20 s.** Its drops fall at once. The figure is Firm: stand on it, hang on it, hide behind it. At most three; a fourth melts the first |
| **Then hit it** | It slides off at 12 a second along the ground and off edges, does 94 to each of up to three Mobs in its way, and bursts at the first wall |
| **Something large, or a boss** | Every eighth blow knocks a lump of ice off, 1 Block large, with the same rules. Sending it off costs you a blow, so **alone you gain the place, not damage. A friend who sends it off is pure gain** |
| **Light** | Your lamp's light goes through the ice and doubles: a figure within 3 Blocks of you lights 6 Blocks round itself |
| **Thread** | A figure is a hook. Tap the thread at it, and it slides to you, with whoever stands on it |
| **A friend** | They may push, pull and use every figure. Wet and Cold still make a frozen Mob: this one needs neither |
| **Friend, 150 ms later** | The Mob's last pose turns white when the Host has counted it as beaten. A slide is a shot with a known start, way and speed |
| **Blocks** | The figure is a thing, not a Block: it is not saved, and no Biome counts it. It needs two free Spots; without them it bursts at once. In water it floats |
| **Sound** | A soft crack upwards as it freezes; a long, pleased scrape as it slides; a tray of glasses at the end |
| **Look** | The Mob itself, pale, with a rim of white. The last silly pose counts |
| **Own tests** | Beaten in the same tick by two players: one figure. A figure slides into three Mobs in a row: 94 each, then nothing for a fourth. Leaving the World: no figure in the saved file. A friend on a sliding figure: does not fall through |
| **Version 1** | Figures that stand and slide. **Version 2:** lumps from bosses, light |
| **Host decides** | Beaten, frozen, every hit of the slide. Your blow: you |
| **To draw** | Small: the hook, and one white colour change that works for every Mob |

**Fun if** a friend shouts "mind the postman", and he comes past, standing.

### Pinch of Salt · Shot · Salt

| | |
|---|---|
| **What it is** | A kitchen salt tin with a trigger. Eight grains in a cone, 3 wide at the end; each target is hit once in a use. The first three get all of it, further ones half |
| **Trick** | **Salt keeps.** Whatever is salted keeps every effect it has: the clocks of all seven stand still for 5 s after the last grain (2.5 s for a boss) |
| **How long at most** | Three times as long as the effect would have lasted. Then it ends, salted or not. So Open lasts 9 s on a Mob and 4.5 on a boss |
| **Burning** | Goes on burning while its clock stands |
| **On friends** | A grain does no harm. **Their potions and dishes stand still too,** for 5 s. So somebody will salt the whole team before a boss |
| **Special shots** | Go into the tin like into any Shot weapon: Water first, then Frost, then plain salt on the lot |
| **Light** | Salt on a Pocket Candle's flame, or any flame you stuck somewhere: it burns twice as long |
| **Thread** | Salt your own or a friend's thread: for 10 s no Mob can cut it. A friend may still shake it off, as always |
| **Friend, 150 ms later** | The grains are drawn by each PC from one message (place, direction). A salted thing wears a white crust, so everybody sees that hurrying is not needed |
| **Blocks** | Ice that nobody placed melts to water, one Spot for each use. Nothing else |
| **Sound** | *Tss, tss.* The crust creaks when an effect should have ended and does not |
| **Look** | A dented blue and white tin; the salt is drawn white and square |
| **Own tests** | Open for 3 s, salted every second: over after 9.0 s, not later. Two players salting the same Mob: also 9.0. A potion with 60 s left, salted for 5: 60 left. The three-times rule holds for a potion as well |
| **Version 1** | Effects on Mobs. **Version 2:** friends, thread, flames |
| **Host decides** | The clocks of effects on Mobs. A player's own PC: those on the player |
| **To draw** | Small: the tin, grains, one crust laid over any figure |

**Fun if** two friends argue about who puts the fire on before the salt.

### Thin Air · Shot · Hush

| | |
|---|---|
| **What it is** | A pincushion on a crossbow, with three long hat pins in it |
| **Use** | The pin flies to the Spot you point at, at most 14 away, through every Mob on its way (35), and **stops there, in empty air**. After 1 s it comes home by itself, through every Mob on the way back (35) |
| **Trick** | **A pin that hangs is a hook, for everybody.** Hold attack, or hold a thread on it, and it stays, 8 s at most |
| **Pull it home** | Let go of a pin you hung from, and it comes back at once and hits for 52 instead of 35 |
| **Not endless** | A pin somebody hung from comes home bent. It is straight again when you stand on ground for half a second or hang from any other hook. So three pins are one climb of up to about 18 Blocks, and then you need a floor |
| **Light** | Hang from a pin while you heal, and the heal is a fifth faster: it is very quiet there |
| **Thread** | This weapon is a thread weapon through and through. Two pins make a swing where there is nothing |
| **A friend** | You throw the pins, they swing. With four players nobody touches the ground |
| **Friend, 150 ms later** | Your pin is there for you at once, for friends after the Host's yes. If they reach for it too early, the thread waits for that yes, as with a planted Street Lamp |
| **Blocks** | It stops in front of a Block and hangs there. It needs a free Spot |
| **Sound** | *Pfft*, then nothing at all, for a moment, all round the pin |
| **Look** | Long steel pins with a pearl head. The air round a hanging pin stands still: dust and spray stop there |
| **Own tests** | Three pins hung from without touching ground: no fourth hook. A pin goes while a friend hangs from it: they let go and fly on. A target passed twice: 35 and 35, never three hits |
| **Version 1** | Pin out, pin home, hook for yourself. **Version 2:** for friends, bent pins |
| **Host decides** | Which pins hang. Hits: the one who shot. Swinging: each their own |
| **To draw** | Small: a cushion, a pin, a still circle of dust |

**Fun if** somebody crosses a boss's room, end to end, with nothing in it.

**For the Level Designer:** with this and Quarter Wings a player climbs about 35 Blocks without placing one. No lock of ours hangs on height, so I only say it.

### Give Way · Steel · Crumble

| | |
|---|---|
| **What it is** | A crowbar, taller than you, green with age, its end bent like a question mark |
| **Trick** | Hold attack against the ground for 0.5 s: **a piece of the World, 3 wide and 2 high, comes loose and lies on your bar,** with whoever stands on it. You walk 6 a second, jump 2 and cannot dash |
| **Then attack** | It flies in an arc, up to 10 Blocks, does 257 to all it lands on, and **stays there as ground**, if its six Spots are free. Otherwise the Blocks go into your bag |
| **What does not come loose** | Placed Blocks, a boss's frame, a shell, anything harder than your best pick can dig, anything on which a chest, lamp, door or furniture stands. A dull *clonk*, and nothing happens |
| **Loose ground** | Silt and rubble fall apart in the air: the same damage, spread over 5 Blocks |
| **Light** | Hold Heal with a slab on the bar: 1 Light goes into it, and it lands with a ring that pushes small Mobs 3 Blocks away |
| **Thread** | A slab in the air is a hook. Take hold, and you go where it goes |
| **A friend** | Stands on it, or hangs from it, and is thrown with it. Never hurt by it |
| **Friend, 150 ms later** | The Host takes the six Blocks out in one step and says so. From then on the slab is a thing in your hand; in the air it is a shot with a known way; where it lands the Host puts six Blocks in one step. **Whoever stands on it is moved by their own PC** |
| **In a boss's place** | The Blocks come back after the fight, as all others |
| **Sound** | A root tearing, then stone breathing out. Landing: a cupboard |
| **Look** | You see the layers of the ground on its edge, and one worm that is not pleased. (A clock worm.) |
| **Own tests** | A slab with a chest beside it, on it, and under it. Two players pry at the same Spot in the same tick: one gets it. The owner leaves with a slab on the bar: the Blocks go back to where they were, or, if those Spots are taken, into the owner's bag. Count of all Blocks before and after 100 throws: the same |
| **Version 1** | Slab without passengers, throw, land. **Version 2:** friends on it, hook in the air |
| **Host decides** | Every Block. The damage of the throw: the owner |
| **To draw** | Small: the bar. The slab is drawn from the Blocks themselves |

**Fun if** a friend stands on it and says "Not on the roof. NOT on the—"

**The riskiest of the six:** a friend on a moving piece of ground is the same open question as building on Long Patience. Do not try it before that one is answered.

### In Advance · Spark · Hurry

| | |
|---|---|
| **What it is** | A pocket watch that is always a little early. A tap throws the next second at somebody: a small bright clock hand, straight, 12 Blocks |
| **Big Spark** | Hold Heal and press attack: the whole dial flies, 312 damage, 14 a second, through all Mobs until a Block. Costs 3 Light |
| **Trick** | **You may cast it with Light you do not have.** What is missing is written down as owed, up to 9. Each Big Spark cast on tick does a tenth more than the last, so 312, 343, 374 |
| **Paying** | While you owe, every Light you get pays first. Every 5 s you owe 1 more, but the sum never goes above 12 |
| **While you owe** | You cannot heal, and you are Faint: your light is half as wide. **No other harm, ever.** At a lit lamp or after a fall all is forgiven |
| **Paid back within 10 s** | The watch chimes, and the next Big Spark is free |
| **Thread** | Holding on to a hook while you owe: the 5 s stand still |
| **A friend** | Whoever passes you Light pays for you. "Lend me three" is a sentence this weapon was made for |
| **Friend, 150 ms later** | Like every Spark shot. What you owe is shown on your lamp as small empty beads, so friends can see it |
| **Blocks** | Stops there |
| **Sound** | It ticks a bit too fast. Owing, it ticks faster. Paid: one deep, content *tock* |
| **Look** | A silver watch with its hands always one step ahead of the World's. Beads that are owed are drawn as rings, never in a danger colour |
| **Own tests** | 0 Light, three Big Sparks: owes 9; a fourth is refused. Owing 9, 15 s without a hit: 12, and 12 it stays. A friend passes 3: owes 3 less, on both screens. Long Light potion (2 for a Big Spark): four casts, owes 8 |
| **Version 1** | All of it. It is numbers only, and the cheapest of the six to build |
| **Host decides** | Light, and what is owed. Hits: you |
| **To draw** | Small: a watch, a hand, a dial, a ring in place of a bead |

**Fun if** somebody owes nine, stands at half a flame, and laughs.

### The chests

- **A chest gives its weapon surely**, to each player once in each World. In a further World the same chest gives two Tunings to choose from for it.
- **The key** stays at 1 in 500, certain at the 1,000th (with +50 Luck about 1 in 333). At four Mobs a minute that is a bit under two hours for each key on average, and at most a bit over four (calculated). **The count of misses goes with you** into other Worlds and is shown in the notebook, as with every special thing. If that proves too long for something nobody needs, 1 in 300 and the 600th.

## 2. Six mixes: a sick Mob and a find for each

**Rules for all:** where a sickness lies on ice or salt (150 sick Spots), **every second** of the old Mob appears in its sick form. Same health, same damage, same always-and-often drops, one new move with a warning of its own. The old answer still works. **The find: Chiming, 1 in 25, certain at the 50th,** with Luck. All come with step 6. The Hurry's two only after the Turning Point.

| Mix | The old Mob, and what is new | New warning | Best answer | Its find |
|---|---|---|---|---|
| **Hush on ice** | **Posed Porter** (Frost Porter). His crate stops at the top of its way and hangs there for 6 s as a Firm Block. Then it drops straight down | The crate creaks for 1 s before it drops, and its shadow turns dark | Stand on it. When it creaks, leave | *Small Winter*, furniture: snow hangs in the air 12 wide, day and night, and whoever walks through it leaves a gap in it |
| **Crumble on ice** | **Ice Snapper** (Tin Snapper). It swims under the sheet, and its lamp shows through. It knocks from below, and the sheet is open there | Three knocks under you, 0.8 s | Lead it along, so that it cracks the ice under the others | *Light Step*, an Accessory (safety): cracked ground, weak floors, thin ice and plates of any kind do not notice you while you run |
| **Hurry on ice** | **Skating Thief** (Button Thief) on one skate. It takes from you in passing and makes off in long curves. It cannot stop | The blade sings before it turns towards you, 0.7 s | Put a Block in its curve. Everything it ever took flies out | *One Skate*, to ride: 18 a second on ice, 9 elsewhere, jumps 5. It leaves a strip of ice behind for 3 s |
| **Hush on salt** | **Still Lamp** (Moth Lamp). Its moths stay in the air where they flew, like a mobile, for 8 s. Touch one, and all of them come | The moths turn their heads to you, 0.6 s | Go through the gaps, or sweep them with a swing | *Paper Mobile*, a lamp to hang up: light 10 Blocks wide, and no Moth Lamp comes within sight of it |
| **Crumble on salt** | **Loose Rake** (Salt Rake). Its head comes off, flies up and rakes the ceiling. Salt falls where it raked | Rattle of the loose head 0.7 s, then dust from the roof for 1 s | Get it to rake above itself | *Riddle*, a tool: see below |
| **Hurry on salt** | **Bouncing Cart** (Trundler). It rushes from heap to heap, each jump higher, up to 8 | It squats on its springs, 0.6 s | Go under it, or hold the thread on it and ride along | *Salty*, a pet: a salt cellar on two legs. It hops higher when you are happy (whenever you have full health) |

**The Salt Rake** was only a name until now. Healthy, it is a garden rake that walks on its tines, stage 3, health 70, normal hit 34. It draws a line in the salt towards you (0.6 s), then the ground along that line throws up salt: Slipping for 4 s. Jump the line. Drops salt crystals, and felt 1 in 3. Its own special thing: *Long Teeth*, an Accessory (trade), Ticking, 1 in 10: what you dig falls towards you from 4 Blocks further.

**The Riddle** (a coarse sieve, and yes, it asks). Hold it, use it on silt, rubble, salt or sick dust in your bag: 10 go in, 2 s of shaking, one thing comes out. So a thousand spare silt have a use. It is on nobody's list; leave it out if it is one too many.

| Of 100 times | You get |
|---|---|
| 45 | Coins, a quarter of a Mob's worth of your furthest stage |
| 35 | 1 to 3 ore of a metal you can already melt |
| 12 | 1 gem or 1 silt pearl |
| 7 | 1 fishing bait or 1 seed |
| 1 | 1 golden small animal's worth of coins and a glint: a *Keepsake* or an old coin for the notebook |

Luck counts for the last two. **Placed in a machine** (step 7) it takes from a chute and fills a chest, once every 4 s. It stays far below everything else you can do: ten Blocks dug and riddled take about 5 s, and the coins from it are a quarter of what an hour of mixed play brings in that time (calculated from 310 Mobs' worth an hour).

## 3. Odds of the second roads

The weapons sheet says: *a small Biome has one fixed thing of its own, always, so friends can tell each other where to go.* I keep that. So the first one is sure, and the question is only what the others of its kind hold.

| Rule | |
|---|---|
| **First chest** of a kind that you open in a World | **Surely** the thing in the table. If you own it already: the next in its circle ([undo water](gear-and-growing.md#6-undo-water)) that you do not own, or two Tunings to choose from |
| **Each further one** of that kind in the same World | 1 in 5 for the next in the circle; otherwise an ordinary chest of its layer. With Luck |
| **Not before its step** | A World made earlier gives the thing from the chests that nobody has opened yet |
| **Each player** has their own contents and their own count, as in all chests | |

| Chest | First | Further ones, 1 in 5 | The first road, for comparison |
|---|---|---|---|
| Candle Works | *Oven Mitts* | Rain Hat, Winter Coat … round the circle | 1 in 50 from its Mob |
| Moth Loft | *Rain Hat* | round the circle. **And *Held Breath*, in every Moth Loft: 1 in 8, certain at the 16th** | 1 in 50 |
| Lampcap Cellar | *Chalk Bag* | round the circle | 1 in 50 |
| Great Pipe | *Door Hook* | round the circle | 1 in 50 |
| Salt Galleries | *Butter Dish* | round the circle | 1 in 50 |
| Glass Cave | a Gem Lamp, shape by seed | the next shape | made: 4 gems |
| Bank Vault | *Small Change* | 25 Mobs' worth of coins, surely | sold by Perhaps |
| Hanging Rain | *Drinking Straw* | 20 special shots of one kind, surely | made |
| Fallen Clock Hand | *Plumb Bob* | 2 hour metal, surely | made |
| Tower Tree | *Sapling Popgun* | 10 tree seeds, surely | made |
| Buried Pavilion | *Back Stove* | there is only one | made, or Cue's first shelf |
| Courtyard Fountain | *Duckboards* | 3 water pearls, surely | 1 in 25, Silt Rises trunks |
| Dial Paint Caves | *Night Light* | 3 Light potions, surely | made |

- ***Held Breath* changes:** 1 in 40 meant about one in twenty Worlds, because a Small World has only a few Moth Lofts.
- ***Bent Farthing*** stays 1 in 40 in any ordinary chest, certain at the 80th. A Small World has about 120, so nearly everybody finds one in their first World.
- ***Long Swing, Second Wrist, Third Step*** are fixed things: sure in the first chest of their kind.
- **No whole *Weather House* out of chests:** *Winter Coat* and *Good Match* lie in no first chest. So the long tree still ends with a hunt.

## 4. Materials of the two new places

| Material | Where | Used for | Step |
|---|---|---|---|
| **Rock salt** | Salt Galleries, in the pillars. Hardness 3, so it needs the Bell pick. Cut a pillar, and its roof comes down: do it from outside | Salt lamp, salt crock, rock salt Blocks | 6 |
| **Old cart part** | Old carts and rails in the Salt Galleries | Hanging cart. Crumb swaps it 1 for 1 with a wheel part | 6 |
| **Cap skin** | Giant caps of the Lampcap Green, 2 from each cap cut with an axe. A cap grows again in 2 days of the clock | Cap cushion | 5 |
| **Spray spore** | Lampcap Green, in the Spray: caught with a tap of the thread. Each gives light 3 Blocks wide until then | Spore lamp, Glowing coating | 5 |

**The Lampcap Green stands from step 3, these two materials come in step 5,** because steps 1 to 4 do not grow. Until then it gives lampcaps and glowbuds.

| Thing | Made from | What it does | Step |
|---|---|---|---|
| **Salt lamp** | 6 rock salt, 1 lamp | A lamp (12 Blocks without Mobs). Whoever stands within 6 Blocks is never Wet | 6 |
| **Salt crock** | 4 rock salt, 4 bricks | Put up to 10 dishes in for one Bright: each works **half as long again** | 6 |
| **Rock salt Blocks** → 10 | 2 rock salt, 10 stone | For building: with a lamp behind them they shine softly through | 6 |
| **Hanging cart** | 1 cart, 4 old cart parts | Runs **under** a rail. Its passenger hangs below and can drop off anywhere, or take the thread. As fast as a cart | 6 |
| **Cap cushion** → 4 | 2 cap skins, 2 timber | A Block that bounces you 8 Blocks up, 4 if you hold down | 5 |
| **Spore lamp** | 3 spray spores, 1 glass | Let go of it, and it hangs in the air where it was. Light 6 Blocks wide. It is no hook | 5 |
| **Glowing coating** → 30 | 2 spray spores, 1 thread wax | The machines sheet had no source for it | 5 |

**Lines for `tools/recipes.json`.** I did not edit the file. I added them to a copy in memory and ran the file's own checks: 98 materials, 180 recipes, 0 problems. `--sheets` also wants each name to stand in the crafting sheet or the boss sheet, so the tables above have to go into `crafting-and-home.md` at the same time.

```json
"Rock salt": {"stage": 3, "step": 6, "from": "ground", "where": "Salt Galleries", "pick": 3},
"Old cart part": {"stage": 3, "step": 6, "from": "find", "where": "old carts in the Salt Galleries", "pick": 0},
"Cap skin": {"stage": 2, "step": 5, "from": "plant", "where": "giant caps on the Lampcap Green", "pick": 0},
"Spray spore": {"stage": 2, "step": 5, "from": "plant", "where": "Lampcap Green, in the Spray", "pick": 0}
```

```json
{"make": "Salt lamp", "count": 1, "at": "Workbench", "stage": 3, "needs": {"Rock salt": 6, "Lamp": 1}, "waits": "Salt Galleries"},
{"make": "Salt crock", "count": 1, "at": "Workbench", "stage": 3, "needs": {"Rock salt": 4, "Brick": 4}, "waits": "Salt Galleries"},
{"make": "Rock salt Blocks", "count": 10, "at": "Workbench", "stage": 3, "needs": {"Rock salt": 2, "Stone": 10}, "waits": "Salt Galleries"},
{"make": "Hanging cart", "count": 1, "at": "Clock Bench", "stage": 3, "needs": {"Cart": 1, "Old cart part": 4}, "waits": "Salt Galleries"},
{"make": "Cap cushion", "count": 4, "at": "Workbench", "stage": 2, "needs": {"Cap skin": 2, "Timber": 2}, "waits": "step 5"},
{"make": "Spore lamp", "count": 1, "at": "Workbench", "stage": 2, "needs": {"Spray spore": 3, "Glass": 1}, "waits": "step 5"},
{"make": "Glowing coating", "count": 30, "at": "Workbench", "stage": 2, "needs": {"Spray spore": 2, "Thread wax": 1}, "waits": "step 5"}
```

## 5. What joining costs

Three ways, three prices. "Bars" are of the furthest stage among the parts, and coins follow the price table of the [crafting sheet](crafting-and-home.md#4-coins) for the same stage.

| Where | What it joins | Bars | Coins |
|---|---|---|---|
| **Clock Bench** | Two simple Accessories | **4** | **none** |
| **Tam, by hand,** no bench needed | Two simple Accessories | none | **40 Mobs' worth**, the price of changing a Tuning |
| **Joining Bench** | Everything in a tree, also three or four parts at once, and any two simple ones | **4 for each join** | **10 Mobs' worth for each simple Accessory that is new in this join** |

| Stage | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Tam, two simple ones | 160 | 240 | 360 | 520 | 760 | 1,120 | 1,600 | 2,320 |
| Joining Bench, for each new simple one | 40 | 60 | 90 | 130 | 190 | 280 | 400 | 580 |

- **"New in this join":** All-Weather Shoes are joined from two joined things, so that join costs bars only. A simple part is paid for once in its life.
- **So the whole Good House at stage 8** (seven stoppers and Soft Collar, in five joins): 20 dawn metal and 8 × 580 = 4,640 coins, about a quarter of an hour of play.
- **The bench itself:** you bring Tam 12 timber, 6 cogs and 2 cold iron. No coins.
- Taking apart in undo water gives the bars back, **not the coins.** Otherwise the price would be a loan.
- **The example on the screen** (Street Shoes, blue copper, stage 4) should read *"4 Blue Copper and 260 coins"* at the Joining Bench and *"4 Blue Copper"* at the Clock Bench.

