# Filling the gaps

Written 2026-12-24 by the Game Designer (AI) for the Producer. **Paper only: nothing here is built or played, and all numbers are first guesses.** Part 1 gives what the [second places sheet](places-two.md) asked for. Part 2 goes through [QA's strict check](coverage-user-list.md) of the user's list, row by row.

The other sheets were brought into line with this one afterwards (section 13). Names are working names; the Writer checks them.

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

- **Give Way comes last of the six:** it waits until we know whether players can stand on ground that moves ([decision 46](../decisions.md)). Until then the Crumble chest gives two Tunings and keeps the weapon for you.
- **A chest gives its weapon surely**, to each player once in each World. In a further World the same chest gives two Tunings to choose from for it.
- **The key** is 1 in 300, certain at the 600th ([decision 46](../decisions.md)); with +50 Luck 1 in 200. At four Mobs a minute that is a bit over an hour for each key on average, and at most two and a half (calculated). **The count of misses goes with you** into other Worlds and is shown in the notebook, as with every special thing.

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
| **Not before its step** | If the World lacks the place, or you had opened the chest before the game had the thing: [what an old World lacks](finds.md#what-an-old-world-lacks) |
| **Each player** has their own contents and their own count, as in all chests | |

| Chest | First | Further ones, 1 in 5 | The first road, for comparison |
|---|---|---|---|
| Candle Works | *Oven Mitts* | Newspaper Hat, Winter Coat … round the circle | 1 in 50 from its Mob |
| Moth Loft | *Newspaper Hat* | round the circle. **And *Midair Pause*, in every Moth Loft: 1 in 8, certain at the 16th** | 1 in 50 |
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

- ***Midair Pause* changes:** 1 in 40 meant about one in twenty Worlds, because a Small World has only a few Moth Lofts.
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

The recipes stand in [`tools/recipes.json`](../../tools/recipes.json) and the [crafting sheet](crafting-and-home.md#6-everything-else-you-can-make).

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

# Part 2: the user's list against our sheets

QA wrote the check before the six sheets of the night. I went through every row that said `partly` (69) or `MISSING` (43), and the 7 that cannot be copied, because they were to come back in a form of our own: **119 rows**. The numbers are mine, in QA's order.

- **answered**: a sheet has it. Short names: *screens* = [screens-two](screens-two.md), *gear* = [gear-and-growing](gear-and-growing.md), *bosses* = [more-bosses-and-events](more-bosses-and-events.md), *living* = [living-world](living-world.md), *machines* = [machines-and-building](machines-and-building.md), *people* = [people-and-firsts](people-and-firsts.md), *places* = [places-two](places-two.md). The number is the section.
- **closed here**: something was still open. The rules stand in the section of this sheet that is named.
- **user**: only the user may decide. Section 12.

## 6. Row by row

| # | Row | Result | Where |
|---|---|---|---|
| 1 | How a character looks | closed here | *screens* 5 has lamps, coats, eyes and four flame colours. The other colours, and the shapes you find later: [7](#7-you-and-your-world) |
| 2 | Portrait styles, effects switch | answered | *screens* 1: Lamp, Whole, Plain, Gone; the switches |
| 3 | Mediumcore | answered | *gear* 8, *Empty Hands* |
| 4 | Power menu of Journey | closed here | [7](#7-you-and-your-world): 24 times as fast, wind, number of Mobs, what "nothing hurts me" means |
| 5 | Expert, Master and their rewards | closed here | [8](#8-harder-bosses-all-25): one new rule, second Accessory rule and joined pair for each boss. Walking trophies: *gear* 4 |
| 6 | Legendary, the hidden one | answered | *gear* 8, *Hardest*. The pairs that were missing there: [8](#8-harder-bosses-all-25) |
| 7 | 9 special seeds, menu, mixing | answered | *living* 7, *screens* 5, *bosses* 2 (All Hands) |
| 8 | 38 secret seeds | answered | *living* 7 |
| 9 | Play across consoles, phones, Mac | **user** | Decision 34 |
| 10 | Server without a Host's game | closed here | *screens* 6 has the screens; what it is and when: [7](#7-you-and-your-world). A rented one: user |
| 11 | List of games, address hidden | answered | *screens* 6: friends' games, never an address. A list for strangers: user |
| 12 | Watching | answered | *screens* 6 |
| 13 | Teams, fights outside the ring | answered | *screens* 6; own starting lamps: *living* 7, seed 38 |
| 14 | Biomes by counting Blocks | answered | *living* 1 |
| 15 | Mirrored World | answered | *living* 4, *places* 1 |
| 16 | Main Biomes and mixes | closed here | Salt Galleries, Lampcap Green: *places* 2. What lives and lies in the mixes: [2](#2-six-mixes-a-sick-mob-and-a-find-for-each) and [4](#4-materials-of-the-two-new-places) |
| 17 | Small Biomes | answered | *places* 2: now 19 |
| 18 | Town | answered | *living* 2 |
| 19 | Graveyard | answered | *living* 2, mist recipes in *gear* 7 |
| 20 | Any Biome anywhere | answered | *living* 2 |
| 21 | Spreading and cleaning | answered | *living* 3 |
| 22 | More health wakes things; Light from the sky | closed here | [9](#9-the-world-on-its-own): an uninvited house; falling lights |
| 23 | Breaking evil things, falling stars, evil boss | answered | *bosses* 2: Stopped Hours, Tired Chains |
| 24 | Guard of the Dungeon; Jungle boss | closed here | Glasshouse: *bosses* 2. The guard: [9](#9-the-world-on-its-own), the porter |
| 25 | Altars bless the World with ore; two essences | closed here | [9](#9-the-world-on-its-own): old mains, quick and slow drops |
| 26 | Three machines, ore that spreads, bulbs | closed here | The Works and the buds: *bosses* 2. The ore: [9](#9-the-world-on-its-own) |
| 27 | Late Dungeon, Biome keys, Temple | closed here | *bosses* 2, *places* 6. The six weapons: [1](#1-the-six-biome-chest-weapons) |
| 28 | Cultist, four pillars, last boss | answered | *bosses* 2 and 3: House Rules, The Quarters |
| 29 | Two evil bosses | answered | *bosses* 2: Hold Still, Going Down |
| 30 | Queen Bee | answered | *bosses* 2: Great-Uncle Gulp |
| 31 | Deerclops (not to be copied) | answered | *bosses* 2: Special Delivery, with the *Cold Box* |
| 32 | Wall of Flesh, Class emblems | answered | Long Patience; the chase is Going Down and Once Around; *Class Pins*: *gear* 4 |
| 33 | Queen Slime | answered | *bosses* 2: Once Around and its Swan |
| 34 | Three machine bosses | answered | *bosses* 2: the three Works |
| 35 | Plantera | answered | *bosses* 2: Late Bloomer |
| 36 | Golem | answered | *bosses* 2: All About Me |
| 37 | Duke Fishron | answered | *bosses* 2: The One That Got Away |
| 38 | Empress of Light, by day | answered | *bosses* 2: Shall We?, the Matinee |
| 39 | Lunatic Cultist | answered | *bosses* 2: House Rules |
| 40 | Mini bosses | closed here | Ten: *bosses* 4. The three that had one line each: [8](#8-harder-bosses-all-25) |
| 41 | The joined boss of the secret seed | answered | *bosses* 2: All Hands |
| 42 | Ladder of picks | answered | *gear* 2: ten powers |
| 43 | Pick or drill, adding up speed | answered | *gear* 2, *Cellar set*, *Second Wrist* |
| 44 | Explosives | answered | *gear* 2: three sizes, six tempers |
| 45 | Finding ore; throwing light | answered | *gear* 2 and 5: glow reeds, Finder's potion |
| 46 | Digtoise (not to be copied) | answered | *gear* 2: Clockwork Mole |
| 47 | Thrown axe, tree shooter | answered | *gear* 2 |
| 48 | Mixing liquids, hot ore | closed here | [9](#9-the-world-on-its-own). *Oven Soles* against hot ground: *gear* 4 |
| 49 | Traps of all kinds | answered | *living* 6: 16 |
| 50 | Steel: missing kinds, the best one | answered | *gear* 5 and 7. See the [first question](#11-the-two-questions) |
| 51 | Shot: missing kinds | answered | *gear* 5 |
| 52 | Spark: early lamps, Light potion | answered | *gear* 4 and 5: Gem Lamps, Light potion, *Night Light* |
| 53 | Flock: whips, carried turret, helpers come back | answered | *gear* 5: Lines, Back Stove, the rule for all |
| 54 | Armour: first set, work sets, a key | answered | *gear* 3 |
| 55 | Slots, joining in steps, immunity | answered | *gear* 4; prices: [5](#5-what-joining-costs) |
| 56 | Wings, double jumps, riding, shapes | answered | *gear* 4 |
| 57 | Saved sets with one press | answered | *screens* 2: F1 to F3 |
| 58 | Fighting potions | answered | *gear* 5 |
| 59 | Flasks | answered | *gear* 5 |
| 60 | Placed helpers | answered | *gear* 5: nine and two |
| 61 | Drawer for signs | answered | *screens* 5 |
| 62 | Making beside liquids; saving an ingredient | answered | *gear* 7 and 9 |
| 63 | Tabs in crafting | answered | *screens* 3 |
| 64 | Pool and endless bucket of undo water | answered | *gear* 6 |
| 65 | Swapping, going down, calling walls, late tools | answered | *gear* 6 |
| 66 | Seven upgrades for good | answered | *gear* 6 |
| 67 | Residents' second look; slipping through | answered | *gear* 6, *people* 1 |
| 68 | Same things share a place | answered | *gear*, foundations: up to 99 |
| 69 | Storage that travels | answered | *gear* 7: four vaults; *screens* 2 |
| 70 | Things that lie about go into a chest | answered | *gear* 9: chute, sorting arm |
| 71 | 26 Residents who can defend themselves | closed here | 31: *people*. What a throw does: [10](#10-people-things-and-looks) |
| 72 | Two travelling sellers | closed here | *people* 5. What they have: [10](#10-people-things-and-looks) |
| 73 | Unhappy Residents, dearer prices | closed here | [10](#10-people-things-and-looks): a World setting |
| 74 | Fast travel; pets count; the lamp for everything | closed here | Sill's lamp: decision 39. Pets: [10](#10-people-things-and-looks) |
| 75 | Three house pets | answered | *people* 4 |
| 76 | Eight strange lodgers | answered | *people* 4: eight strays |
| 77 | Rain, blizzard, their Mobs | closed here | *living* 5. Puddle Jack: [9](#9-the-world-on-its-own) |
| 78 | A windy day and its Mobs | closed here | *living* 5. Loose Laundry: [9](#9-the-world-on-its-own) |
| 79 | Thunderstorm | answered | *living* 5 |
| 80 | Sandstorm and its Mob | closed here | *living* 5. Grit Whirl: [9](#9-the-world-on-its-own) |
| 81 | Night of falling stars | closed here | *living* 5. What the lights are for: [9](#9-the-world-on-its-own) |
| 82 | Party, lanterns, more Luck | answered | *people* 3 (Jolly), *gear* 1 (+10 Luck) |
| 83 | Blood Moon | answered | *bosses* 3: The Long Dim |
| 84 | Slime Rain | answered | *bosses* 3: Drip Night |
| 85 | Goblin Army | answered | *bosses* 3: Toy March |
| 86 | Torch God | answered | *bosses* 3: One Lamp Too Many |
| 87 | Old One's Army (not to be copied) | answered | *bosses* 3: Opening Night |
| 88 | Pirates | answered | *bosses* 3: All Aboard |
| 89 | Solar Eclipse | answered | *bosses* 3: Visiting Day |
| 90 | Pumpkin and Frost Moon, Frost Legion | answered | *bosses* 3: The Fair, Last Shopping Night, Snowed Under |
| 91 | Martian Madness | answered | *bosses* 3: The Inspection |
| 92 | Four pillars | answered | *bosses* 3: The Quarters |
| 93 | Halloween, Christmas: bags, one-day trigger | closed here | The four seasons stand. Bags and trigger: [9](#9-the-world-on-its-own) |
| 94 | Shaping Blocks | answered | *machines* 5 |
| 95 | Furniture in many themes | closed here | Small things on bars: *machines* 6. Themes and pieces: [10](#10-people-things-and-looks) |
| 96 | Paint and coatings | answered | *machines* 5 |
| 97 | Rubble maker | answered | *machines* 6: Litter bag |
| 98 | Kite pegs, mud, tall trees, great builder's hand | answered | *machines* 6 |
| 99 | Four wire channels, mass wiring | answered | *machines* 1 |
| 100 | Inputs | answered | *machines* 2: 16 |
| 101 | Outputs, any Block switched, statues | answered | *machines* 3 |
| 102 | Six gates and their lamps | answered | *machines* 3 |
| 103 | Hoiks | answered | *machines* 4: sliding slopes |
| 104 | Fishing: number, liquids, later boxes | closed here | *machines* 8, *gear* 9 (fish for potions). Three boxes: [10](#10-people-things-and-looks) |
| 105 | Growing: when they open, the sickle | answered | *machines* 8 |
| 106 | Golf | answered | *machines* 7, *screens* 4, *people* 3 (Turf) |
| 107 | Kites every day | answered | *machines* 7 |
| 108 | Small animals, golden ones, peace with them | answered | *machines* 8: about 25; *Gentle hands* |
| 109 | Luck | answered | *gear* 1 |
| 110 | Bestiary with prizes | closed here | Pages: *screens* 5. Prizes by per cent: [10](#10-people-things-and-looks) |
| 111 | Boxes that record music, one that is silent | answered | *machines* 6: Tune Jar, Silent Jar |
| 112 | 100 achievements | answered | *people* 8: 100 Firsts |
| 113 | Dungeon Defenders (not to be copied) | answered | Opening Night, and Cue with her props as helpers that stay |
| 114 | Don't Starve (not to be copied) | answered | Special Delivery, *Cold Box*, the seed Hungry Dark |
| 115 | Dead Cells (not to be copied) | answered | *Lead Soles*, *Street Fountain*, *Midair Pause*, weapons of kinds in *gear* 5 |
| 116 | Palworld (not to be copied) | answered | Clockwork Mole, Back Stove, Walking Kettle |
| 117 | Dyes for all, moving ones | closed here | Slots: *gear* 9. The colours: [10](#10-people-things-and-looks) |
| 118 | Own pictures, music and words | closed here | [7](#7-you-and-your-world): packs |
| 119 | Mods | closed here | [7](#7-you-and-your-world): rule packs. Code by others and a public place for it: user |

## 7. You and your World

### How you look: the colours, and what you find later (rows 1, 117)

The flame has four colours and stays so: the UI/UX Designer measured that there is no room for a fifth. **Everything else about you is free,** because it is not light.

| What | When you make a character (step 4) | Later |
|---|---|---|
| **Metal of the mask** | 8: as my flame (default), brass, iron, tin, copper, black enamel, moss green, slate blue | 4 that you find: star brass, clock silver, sea glass, salt |
| **Coat** | The 12 plain colours, [numbers 1 to 12 of the list](machines-and-building.md#the-27-colours), and "like my flame" (standard) | All 27 at Trim's or with dye |
| **What is on top** | The same 12 | The same |
| **Temple stone** | None | 4 cuts, worn in the brow slot |
| **Pattern on the coat** | Plain, stripes, dots, checks | 8 more from Hem |

- **Rule for all:** a colour here is always darker than any flame, so nobody can look like another player's colour ([how much, and the sum](machines-and-building.md#how-dark-a-coat-is-drawn)). **None is a danger colour.**
- **Found shapes, all for Trim to keep:** 8 lamps (diving lamp, theatre lamp, mushroom, tea light in a cup, lighthouse, miner's lamp, bicycle lamp, paper boat with a candle), 8 things on top, 8 coats ([names below](#names-of-the-looks)). Each comes from one place or boss, 1 in 25, certain at the 50th, and is another picture and nothing else. **Two or three come with each step from 5 on.**
- Nothing about looks costs more than an Outfit, and nothing changes the box that can be hit.

#### Where the found metals and glasses come from

By the Game Designer, 2026-12-24. First guesses. **Trim fits them** (step 5): bring the stuff once, and that look is yours for good. Every change that you keep costs 5 Mobs' worth, as with all looks.

| Metal of the mask | Bring Trim | Found | Step |
|---|---|---|---|
| **Sea glass** | 10 sea glass | Wave's Foot | 6 |
| **Salt** | 10 rock salt | Salt Galleries | 6 |
| **Clock silver** | 10 clock silver bars | Heartworks and the Foundry | 8 |
| **Star brass** | 10 star brass | Star Machine, after All About Me | 8 |

| Stone on the brow | Bring Trim | Found | Step |
|---|---|---|---|
| **Round, drop, star, square cut** | 3 gems for each | Glass Cave. Trim cuts them: the same four cuts as the [Gem Lamps](gear-and-growing.md#5-potions-flasks-lines-and-weapons-of-new-kinds) | 5 |

All four finishes follow the coat limit of 0.48. Keep the mask outline, eyes and flame unchanged. Each cut unlocks a small unlit stone at one temple in place of another brow decoration. No glass covers the face. It costs 3 gems per cut, 12 for all four.

#### Names of the looks

By the Writer, 2026-12-24. The names are checked. **Where each is found is a proposal.** "Chest" means any chest that stands there, never one of the six locked Biome chests. A World has only a few chests in some of these places (the Old Tramway, the Salt Galleries), so **from a chest it is 1 in 4, certain at the 4th** ([decision 48](../decisions.md)); from a boss or an Event it stays 1 in 25, certain at the 50th. The count goes with the character.

**Coat and top at the start (12 each):** Butter, Biscuit, Mustard, Pear, Sage, Fern, Mint, Pond, Sky, Kite Blue, Slate, Cocoa. Their colours are in the [colour list](machines-and-building.md#the-27-colours).

| On top | You see | Found | Step |
|---|---|---|---|
| **Tiny Umbrella** | An open umbrella, far too small | Old Tramway, chest | 5a |
| **Tin Key** | A key that turns slowly while you run | Toy March | 5b |
| **Icicles** | Three hang from the rim and clink | Frost Porter | 6 |
| **Quill Pen** | A long feather, with ink at its tip | Locked Library, chest | 6 |
| **Paper Windmill** | It turns with the wind and with your speed | Windy Roofs, chest | 7a |
| **Sleepy Snail** | It looks out when you stand still | Wild Glasshouse, chest | 7b |
| **Small Planets** | Four little balls go round you | Star Machine, chest | 8a |
| **Cuckoo** | It comes out when the Bright begins | Heartworks, chest | 8a |

| Coat | You see | Found | Step |
|---|---|---|---|
| **Ticket Coat** | Sewn from old tram tickets | Old Tramway, chest | 5a |
| **Curtain Cape** | Heavy cloth with a gold cord | Opening Night | 5b |
| **Sail Coat** | Patched sailcloth. It fills when you fall | All Aboard | 6 |
| **Salt Sack** | A sack with holes for the arms | Salt Galleries, chest | 6 |
| **Front Page Coat** | Newsprint. The headline is about you | Stop Press | 7a |
| **Petal Cape** | Big petals, one of them loose | Late Bloomer | 7b |
| **Mirror Coat** | Small dull mirrors. It shows no light of its own | All About Me | 8a |
| **Rivet Coat** | Plates and rivets. It squeaks | The Foundry, chest | 8a |

The 8 lamps had names but no places. A proposal, so that the list is whole:

| Lamp | Found | Step | Lamp | Found | Step |
|---|---|---|---|---|---|
| Mushroom | Lampcap Green, chest | 5a | Lighthouse | Wave's Foot, chest | 6 |
| Paper boat with a candle | Cisterns, chest | 5a | Bicycle lamp | Special Delivery | 6 |
| Theatre lamp | Opening Night | 5b | Tea light in a cup | Wild Glasshouse, chest | 7b |
| Diving lamp | Long Patience | 6 | Miner's lamp | The Foundry, chest | 8a |

| Pattern from Hem | You see | Hem sells it once you have been in |
|---|---|---|
| **Patchwork** | Squares, no two alike | Lamp Streets |
| **Raindrops** | Slanting drops | Sunk Streets |
| **Buttons** | Rows of big buttons | Wheelhouse |
| **Leaves** | Large leaves | Lampcap Green |
| **Windows** | Small windows, some of them lit | Locked Library |
| **Feathers** | Feathers in rows, like tiles | Windy Roofs |
| **Little Keys** | Keys, up and down in turn | Heartworks |
| **Stars** | Points and thin lines | Star Machine |

- A pattern is drawn in a darker shade of the coat's own colour, never a lighter one ([why](machines-and-building.md#how-dark-a-coat-is-drawn)). So it needs no second colour, and can never be a danger colour.
- **24 found shapes are more than "two or three each step".** By this list it is 4 in step 5a, 3 in 5b, 7 in 6, 2 in 7a, 3 in 7b and 5 in 8a. The Artist may move some to a later step.

### Free Build's switches, finished (row 4, step 5a)

| Switch | Now | It was |
|---|---|---|
| **Time** | Stop, 1, 2, 4, 8, **24 times** as fast. The clock, the plants and the weather go with it; Mobs, players and machines do not | up to 8 |
| **Jump to** | Bright, noon, Dim, midnight | – |
| **The air** | Left or right, 0 to 40, and "as it likes" | with the weather |
| **How many Mobs** | A slider: none, ¼, ½, 1, 2, 5, 10 times as often. The most at once goes up to twice, but never over 12 on one screen | four words |
| **Spreading** | Off, usual, four times | on, off |
| **Nothing hurts me** | No health lost, no push from hits, none of the seven effects, air never runs out, Light always full, falls do nothing. **Mobs still see you,** and every warning still shows | one line |
| **Nobody sees me** | Mobs leave you alone until you hit one | – |

**Test:** at 24 times, a day takes 60 seconds, and a plant that needs one day is ripe after 60 seconds. With "nothing hurts me" a boss's hit changes no number and does not move you.

### A server of its own (row 10)

**The Old Lamp Room:** the same game started a second time, without a picture, step 8b ([how](technical-plan.md#11-the-server-program-the-old-lamp-room-step-8b)). It runs one World without a player, on the PC of somebody you know. For free, and only for people who were invited.

- **It is a Host without a player.** All that the Host decides, it decides. The screens are in *screens* 6.
- **Asleep when empty:** nobody inside for 60 seconds, and it saves and stops the World. The first who joins wakes it.
- **At most 4 players,** as everywhere. It needs one PC that stays on. On this PC with 8 GB it can run beside the game only in a Small World, if at all: to be measured.
- **Decided ([61](../decisions.md)):** yes, as the last thing of step 8b, once a trial has shown that it runs. [How it is found, who decides, who is kept out](screens-two.md#decided-how-playing-together-works).

### Packs: own pictures, music and words (row 118, step 8b)

A folder with files and one page of text that says what it is. In the settings you tick packs and put them in order; the upper one wins.

| A pack may change | A pack may never change |
|---|---|
| Pictures of Blocks, furniture, clothes, tools, Mobs' bodies, backgrounds | **The parts that warn, their colour, their sounds** |
| Music, and all sounds but warnings | Where things stand on the display; the size of letters |
| All words, so also a new language | What anything does. The box that can be hit is drawn over the picture if you ask for it |

- **It is only for you.** Friends see their own game. Nothing is sent to anybody.
- A picture must have the size of ours; one that does not fit is skipped, and the list says which.
- A broken pack is switched off, and the game starts with "Everything as made".
- **Built in from the start of 8b:** *Big Shapes* (thicker outlines), *Lamplight* (warmer), *Paper* (as if cut out). Ours, so that people see what a pack can be.
- **Foundation, step 1:** each picture, sound and sentence is asked for by a name, never by a place in the code. We nearly do that already. That is all that steps 1 to 4 need.

### Rule packs (row 119, step 8b)

**Numbers and lists, no programs.** Our recipes, Mobs' health, drops, weapons' numbers, prices and World rules lie in tables. A rule pack changes numbers in them, and may add recipes.

- With it people can make a weapon stronger or quicker, a harder Mob, a new recipe, a World with another beginning.
- **It adds nothing new:** no Item, weapon, Mob or Block, and it changes no stack size. A new thing would need a number to be saved under, a name and a picture, and a rule for what happens to it outside this World. That may come later; it is not promised.
- **One rule pack for each World,** chosen when the World is made. It can be taken out later, and then the World goes on with our numbers. No other one can take its place.
- **It belongs to the World.** The World's card says so in plain words, and a friend sees it before joining and gets the table from the Host. As a table cannot run anything, it cannot harm a PC.
- **No Firsts** in such a World, and its characters stay in it, as with Free Build.
- **Never in a table:** the rules for warnings (0.5 and 0.8 seconds), the danger colours, the 90% limit for one hit.
- **Mods with program code,** and a public place where strangers share them, are another matter: safety, support for years, and what others put in. Section 12.

### How both kinds of packs are built (step 8b)

By the Producer, 2026-12-24 ([decision 61](../decisions.md)). First guesses, nothing tried.

- **When:** after the ending works, before the server of its own.
- **Where:** a folder `Packs` beside the saves; a button in the settings opens it. One folder is one pack, and nothing is read from outside it.
- **The page of text** is `pack.json`: kind (looks or rules), name, who made it, its version, the game's version it was made for, one sentence. Without it the folder is not a pack.
- **Looks:** pictures as PNG, sounds and music as OGG, words as one text file per language. **A file has the name by which the game asks for the thing,** such as `block/cobble.png`. A name we do not have is skipped and listed. The names are written out for makers from the game itself, so the list is never old.
- **Sizes are checked before anything is shown:** a picture must have exactly our width and height. A sound may be at most 10 seconds, music 10 minutes. One pack has at most 5,000 files and 500 MB. What does not fit is skipped, ours is used, and the list says which and why.
- **Rules:** tables as JSON with the same columns as ours, and **only the rows that differ**: a row with a known name changes ours. A new name is allowed only in the table of recipes, and such a recipe uses and makes only things we have. Otherwise it is refused. Each number has a lowest and a highest value, the same check that our own tables pass. One wrong row and the whole pack is refused with the file, the row and the reason: half a set of rules would be worse than none.
- **How a friend gets the rules:** the Host sends the rows that differ, packed, at most 1 MB, before the first piece of the World. The friend's game checks them just as strictly as a file, uses them for this visit only, and forgets them on leaving. *What it costs us:* today our tables are fixed in the code; they must then belong to a World. That is a real rebuild and the first job of this feature. If they are refused, the visit ends before it begins, and the game says why. Next time the Host first sends the pack's fingerprint, and nothing more if the friend's game still holds it in this session.
- **What the game says** when it refuses: [the words of the later steps](words-later.md#5-rule-packs-step-8b).
- **The World's file holds a copy of its rules,** so a World never breaks because a folder was thrown away.

## 8. Harder bosses, all 25

The rule for Hard is *one new rule for each boss*; for Very Hard *in the last third, two attacks at once, with one place that answers both*; for Hardest *one attack of an earlier boss*. This table completes what was missing. **What stood in the boss plan or a sheet is in italics.** **Order** ([decision 46](../decisions.md)): Hard for every boss, from step 7 on. **Very Hard for the thirteen main bosses first** (8a), then for the optional ones, and Hardest for all (8b).

| Boss | Hard: its new rule | Very Hard: the pair, and the one answer | Hardest: borrows |
|---|---|---|---|
| Nobody Home | *The windows show another Biome, and its weather comes in* | Slam and Gust: hang from the ceiling beam | Great-Uncle Gulp: Pips |
| Old Hush | *Its waves come back from the walls* | Slam and Toll: be in the air on a thread, not on the way down | Nobody Home: Gust |
| Great-Uncle Gulp | What you pulled out he swallows again if nobody stands within 4 of it for 20 s | Pour and Pips: hang, or on open ground jump, between two marks | Old Hush: Toll |
| Lost Property | It eats two things at a time and is both | Heap and a burst of splinters: on a hook above it | Old Hush: Sweep |
| Neverback | *Your brakes stay in him, and he throws them.* The boss plan's "it turns round once a lap" falls away: one rule is enough | Lap and Shed: a hole or a signpost, between two marks | *Old Hush: Toll* |
| Hold Still | A plate that has hung for 5 s goes on one step by itself | Plates and Flash: be pulled out of the cone; alone, reel yourself in | Neverback: Shed, and the spines too move only when you do |
| Going Down | Two slabs, one close behind the other | Next Floor and Counterweight: let the weight break the slab, then go down through its hole | Neverback: Pounce |
| The Little Minute | *Makes two shapes at once* | Hand and Rain: on the side where the hand starts, no line falls behind it | *Neverback: Shed* |
| Special Delivery | Sleeps only every second Dim | Puts Something Down and Cold Breath: on top of the crate | The Little Minute: Net |
| Overdue | Borrows from two players at once; alone, two weapons | Stamp and Shelves: climb, and let the mark stand still on a shelf | Special Delivery: Cold Breath |
| Long Patience | *The water rises* | Palm and Steam: one strap further down | *The Little Minute: Rain* |
| Once Around | Animals tire after 10 s, not 15 | Brass Rings and All Aboard: jump through the ring | Long Patience: Shrug |
| Brass Contrary | *The air turns in mid-dive* | Gust and Plates: behind a post, or at the side wall behind it | *Long Patience: Steam* |
| Tall Goodnight | No lamp shelters you from the Hood any more, only one that somebody holds | Wingbeat and Claw: hang from a lamp you hold | Nobody Home: Gust. The stumps slide |
| Follow the Pattern | A hole you punched closes again after 6 beats | Stitch and Running Stitch: stand on the thread it leaves, in a lane without a hole | *One of the last of the three* |
| Stop Press | The plate comes down crooked by itself, lower on the side where most players stand | Edition and Ink Roller: beside a pillar on the high side; only when one stands there | *the same* |
| Wrong Number | One mouth lies: it rings, and its twin is another | Putting You Through and Hold the Line: in front of the mouth without a cord | *the same* |
| Late Bloomer | Grows to the two brightest lights at once | Shoot and Pollen: under the new wood or under a roof | *Wrong Number: Hold the Line* |
| The Two Who Went Up | *They use the weapons you left at home* | Tripwire and Sling: on a hook, close to the one who stands still | *Late Bloomer: Pollen* |
| The One That Got Away | It swims back round your posts, and the line comes off | Leap and Sweep of the tail: let go at the top and stay in the air | Once Around: Brass Rings |
| All About Me | A moon you pulled turns back after 5 s | Look at Me and Temper: go to the second shadow **before** the first moon flies | *The Two: Tripwire* |
| Shall We? | The rehearsal shows only the first half | Waltz and Mirror: the gap on the true side | Follow the Pattern: Stitch, on the beat |
| House Rules | A sign you moved is hung up again after 5 s, somewhere else | His stamp under NO JUMPING and KEEP LEFT: left of the line, on the thread | *All About Me: Look at Me* |
| The Keeper | *A friendly rematch, with both hands free* | Reel In and Hands: hang from a hook, or on a friend who does | *House Rules: NO STANDING* |
| All Hands | Only in its own seed, which already has the harder bosses' moves | – | – |

**For the Programmer:** a pair is a line in the table below: attack, attack, time between their beginnings, place that is safe. The Host never makes one up. **Each of these 24 pairs has to be tried by hand;** if the one answer does not hold, take another pair, not another answer.

### The 24 pairs with their times

Added on 2026-12-24, after all 25 bosses had [their attacks in numbers](bosses-and-their-weapons.md#11-the-attacks-of-steps-5-to-8-in-numbers). **Calculated on paper, none of it played.** `python tools/balance.py` checks that both attacks exist, that the times add up, and that no boss is left out.

- **Second begins after:** 0 to 1 s, or longer if the first warning is longer, but never later than the end of that warning.
- **Hits at:** counted from the beginning of the first. Each attack keeps its own full warning.
- **"Corrected"** says what did not hold before; the line here wins over the table above.
- **A hit protects you for 1 s,** so nobody loses to both halves of a pair within that time.
- **In Gentle,** where a pair comes only through the seed Iron Hour, all times are a third longer, also the one between the two.

| Boss | First | Second | Second begins after, s | Hits at, s | Where both miss you | Why it holds |
|---|---|---|---|---|---|---|
| Nobody Home | Slam | Gust | 0.4 | 1.0 and 1.2 | On a thread, from the ceiling beam | The Slam hurts only on the floor, the furniture is 2 high. You hang at 3 or higher |
| Old Hush | Slam | Toll | 1.0 | 0.7 and 1.9 | On a thread from a hook, in a gap of the rings | **Corrected.** The gap normally points down, into the floor. In this pair the rings leave from where the Bell lies, 2 above the floor, and each ring has a gap to the left and one to the right, level, wherever that side has a hook 5 or more from the Bell. **One such side there always is.** If it is both, everybody stays on their own side. If it is one, whoever stands on the other has at most 10 Blocks past the Bell: 0.88 s with a dash, and the first ring leaves 0.9 s after its warning began. He lies there until the third ring has left. The Slam's wave is 0.5 high and runs below you, also when it comes back. After the Clapper is broken he strikes these rings with his rim |
| Great-Uncle Gulp | Pour | Pips | 0.6 | 1.0 and 1.3 | On a hook of the hall, between two marks. On open ground: a jump, between two marks | The wave is 1 high. Three Blocks are free between two drops, and no mark is laid under a hook. The jump: you are above 1 for 0.54 s, the wave needs 0.48 s to pass below you, and 0.3 s if you move towards it a little |
| Lost Property | Heap | Splinters | 0.6 | 1.0 and 1.3 | On a hook or a roof, 6 or more above the ground | **Corrected.** The Heap is 5 high and the ring reaches 5.5, so the hook must be 8 up: a high lamp or a roof edge. If there is none within 10 Blocks, the pair does not come |
| Neverback | Lap | Shed | 0.9 | 1.2 and 1.6 | In a hole 2 wide or on a signpost, between two marks | He rolls over a hole of 2 and passes below whoever hangs close under a hook 8 up. No mark is laid on a signpost or on a hole of 2 |
| Hold Still | Plates | Flash | 0.3 | 0.6 and 1.8 | Outside the cone, pulled there | Its clock stands still while a friend pulls you. Alone: 7 Blocks of reeling in are 0.2 s of its clock, and it needs 1.8 |
| Going Down | Next Floor | Counterweight | 0.8 | 1.2 and 1.8 | In the hole that the weight has made | The weight meets the slab at 2.4 s, 5 above the floor, and leaves a hole 4 wide. The slab needs until 5.2 s to the ceiling: 2.8 s to go through |
| The Little Minute | Hand | Rain | 0.8 | 1.2 and 1.6 | Behind the hand, on the side where it starts | **Corrected.** Nobody can run behind its tip (36 a second). So go to the side where it starts, at most 14 Blocks in 1.2 s, and jump it as it leaves. Lines fall only where the hand has not been yet |
| Special Delivery | Puts Something Down | Cold Breath | 0.8 | 1.2 and 1.7 | On top of the crate | The crate lands at 1.2 s. Its rope pulls you up in 0.3 s, the cloud leaves his hands at 1.7 s and is 3 high, the crate 5 |
| Overdue | Shelves | Stamp | 0.5 | 1.0 and 1.4 | Above the shelves, one handle beside the mark | The shelves are 6 high, the handles go on above. The mark stands still from 1.0 to 1.4 s: one handle further is 4 Blocks, the mark is 3 wide |
| Long Patience | Palm | Steam | 0.3 | 1.0 and 1.1 | One strap further down | The Palm is 4 high, the next strap 4 lower, and behind a strap no steam ever comes |
| Once Around | All Aboard | Brass Rings | 0.8 | 1.0 and 1.6 | In the air, through the ring | **Corrected.** The first ring took too long to reach riders far from the carousel. Here each rider has their own ring, and it is with them as the poles fall. The poles are 2 high, the ring's middle 3 |
| Brass Contrary | Gust | Plates | 0.5 | 1.0 and 1.2 | Behind a post, on the side away from it, or at the side wall behind it | **Corrected.** Wind and plates could come from two sides. It stands upwind, 4 or more from the side wall, and the plates fly with the wind. So behind a post both miss you, and also at the side wall behind it, where the wind has not begun. One of the two is at most 10 Blocks away, and nobody has to cross a post |
| Tall Goodnight | Wingbeat | Claw | 0.6 | 1.2 and 1.4 | Hanging from a lamp you hold | **Corrected.** The push would have torn you off the thread. Whoever hangs from a lamp they hold is now neither pushed nor hurt. The Claw is 1 high |
| Follow the Pattern | Running Stitch | Stitch | 1.0 | 1.0 and 1.8 | On the new thread, in a free lane | The running needle passes, you jump it (it is 2 high and 2 wide) and land on its thread. The card has shown the free lane for 12 s |
| Stop Press | Edition | Ink Roller | 2.4 | 3.0 and 3.3 | Beside a pillar, on the high side | **Corrected.** The pair comes only when a pillar that a player built stands on the high side as the bells begin. The roller begins late, starts in the middle and runs to the low end. Which side is low is settled when the bells begin, so nobody can turn it round by running. 3 s are 27 Blocks, the hall has 36 |
| Wrong Number | Hold the Line | Putting You Through | 0.6 | 2.0 and 1.5 | In front of a mouth without a cord | An arm comes only out of a mouth that has one. Two have none, one in each half of the row, never side by side, so one is at most 16 Blocks away: 1.8 s of running, of 2.0. The lying mouth of the Hard rule always has a cord |
| Late Bloomer | Shoot | Pollen | 1.0 | 1.0 and 2.0 | Under the new wood or under a roof | The wood leaves the bud 10 above the floor and is 2 thick, but only 6 long after its first second. So who stands further out goes under one of the two stone roofs: at most 14 Blocks, 1.6 s. The dust begins at 2.0 s and is on you at 3.7 s at the earliest. Not under a roof where the brightest lamp is: the thorns reach 4 |
| The Two Who Went Up | Sling | Tripwire | 0.6 | 0.9 and 1.4 | On a hook, close to the one who stands | **Corrected.** The one who stands first goes under a hook, or the pair does not come. The Sling is empty up to 5 from them, the Tripwire is 1 above the floor |
| The One That Got Away | Leap | Sweep of the tail | 0.8 | 1.2 and 2.3 | In the air, let go at the top | **Corrected, by the time.** You let go at 1.9 s, 14 up. The wave passes at 2.3 to 2.5 s and is 2 high; you are then still above 4 |
| All About Me | Look at Me | Temper | 0.2 | 2.0 and 1.0 | In the second shadow | Your moon rattles at 0.2 s and flies at 1.0 s. The next shadow is at most 12 Blocks away, 1.3 s, and the light comes at 2.0 s. It throws only a moon that has such a neighbour |
| Shall We? | Waltz | Mirror | 0.0 | 1.8 and 1.8 | In the gap, on the side of the true picture | **Corrected.** The gap turns 90 degrees in the three beats, so it is started such that all three places lie on the true side. From one to the next is 5 Blocks, 0.6 s |
| House Rules | Sign | Stamp | 1.5 | 2.0 and 2.5 | On a thread, left of the line | **Corrected.** The signs are NO JUMPING and KEEP LEFT. "Over the line" broke the second one. Hanging is not jumping, and the Stamp is 3 high. He too keeps left, so he comes to you |
| The Keeper | Hands | Reel In | 0.6 | 1.2 and 1.4 | On a hook, or on a friend who hangs there | The Hands never hurt somebody who hangs, and nobody on a thread is caught. Three hooks, and a friend is one too. **After the Crank is broken** hooks let go after 4 s, so the pair waits until none is resting, 4 s at most. From the moment it is chosen until its end, 2.7 s after it began, the time of every hook stands still: none lets go and none begins to rest |

**In Hardest a boss borrows one attack, and its answer must be there too.** The borrowed one has its own warning, size and speed, and the damage of the stage of whoever uses it. Most answers need nothing but you, a post, a ledge or a hook. These need something in the room:

| Boss | Borrows | What the room gives for it |
|---|---|---|
| Old Hush | Nobody Home: Gust | Loose crates of the belfry slide, 2 high. Jump them, or stand on one |
| Once Around | Long Patience: Shrug | The animals buck. Hold on to a pole with the thread; whoever falls off loses the saddle, no health |
| Late Bloomer | Wrong Number: Hold the Line | Three closed buds hang low in the hall. Under each, 3 Blocks wide, it is silent |
| The Two Who Went Up | Late Bloomer: Pollen | The three ledges are roofs |
| House Rules | All About Me: Look at Me | Each hanging sign throws a shadow 3 wide, and at least one hangs then |
| Overdue | Special Delivery: Cold Breath | The cloud lies 3 high on the floor. Hang from a drawer |

### What the harder boss gives: a second rule

The first two are in [modes and together](modes-and-together.md#what-it-gives). Nothing here is more damage or more health. A boss without an Accessory gives its rule to the thing that its first win opened.

| Thing | Its second rule | Thing | Its second rule |
|---|---|---|---|
| *Soft Collar* | rings before a heavy hit | *Air Hose* | air for the friend on your thread |
| *Latchkey* | a friend on your thread comes home with you | *Soft Landing* | the cushion is 7 wide and lies 6 s, so all four can jump from it |
| *Luggage Ticket* | the suitcase stays 60 s, and friends may put things in | *Good Catch* | you can fight while you hold the wall |
| *Lens Cap* | stops two things, not one | *Handrail* | the thread also takes a friend beside you |
| *Small Fry* | the fish also brings friends their things | *Cold Box* | 10 more places |
| *Library Card* | two changes in a fight | *Season Ticket* | friends who sit behind you keep their speed too |
| *Tail Feather* | two turns in a dash, if you hold a thread | *Night Cap* | also for friends within 6 Blocks |
| The punched card | 16 lanes | The hand press | prints pictures of two moments that change |
| The pair of telephones | rings when somebody stands at the other end | *Green Thumb* | the vine also holds a friend |
| *Good Knot* | the Light also ends one effect on the friend | *Good Leap* | a friend on your thread glides along |
| *Limelight* | also for Helpers and Residents | *Two Left Feet* | a friend's dash on the beat counts for your three |
| The Night Desk | shows what half an hour is still missing for each thing | *Spare Crank* | also turns the moon dial, one face a day |

### Three mini bosses with one line each

| | **Night Cart** | **Green Mother** | **Shrine Guard** |
|---|---|---|---|
| **Where** | Lamp Streets, Old Tramway, 1 Dim in 6 after Neverback | A walled bed in the Wild Glasshouse, one in each great hall | At every Stopped Shrine |
| **Health** | 670 (stage 3), five carts of 134 | 2,530 (stage 6) | A third of its stage's boss |
| **You see** | Five Trundlers coupled together, one lamp in front, one behind | [New body](more-bosses-and-events.md#4-mini-bosses): a slow animal of moss and root, its back is the bed | The clock figure's older brother, who sits in front of it and reads |
| **Its one idea** | **Each cart you beat makes the rest faster.** So choose: from behind, one by one; or uncouple it in the middle with the thread, and two short slow trains look for each other | **It never hits you. It plants.** What it plants attacks: snapping, reaching, rolling. Pull a plant out in the first 2 s, and it is yours to throw | **It copies the tool in the figure's hand.** Pick: it digs you a pit. Hammer: it raises slopes. Bucket: water. So the fight shows what you will win |
| **Attacks, warning** | *Rush* (leans back, 0.6 s) · *Whip:* the last cart swings out in a bend (couplings clatter, 0.8 s) | *Sow* (shakes the packet, 0.7 s) · *Water* (tips the can, 0.8 s): all plants in the arc hurry | *Tool* (lifts it, 0.8 s) · *Shh* (finger to the lips, 0.6 s): a push of 4 Blocks |
| **Thread** | Uncouple | Pull the plants | Take the tool out of its hand for 3 s |
| **Alone** | The same | Three plants at once, one more for each friend | The same |
| **Drops** | *Coupling* (Accessory, thread): two carts, two rides or two friends stay together until you say so. 1 in 10 | *Green Hat* (Outfit), 1 in 10; 10 living wood, 3 seeds | The shrine's tool, surely, if the figure is not hurt |
| **Cost** | Small: it is five Trundlers | Middle | Small |

## 9. The World on its own

### An uninvited house (row 22, step 5)

*Something comes by itself once you have grown.* If Nobody Home was never beaten, and somebody in the World has at least 120 full health, then **1 Dim in 3 the house comes to you:** it walks in from the edge of the World and sits down on open ground 20 to 60 Blocks from your Base, never on anything placed. Warning: slow steps, and a chimney over the roofs, 60 seconds before. A lit window, the sign EMPTY. Go in, or do not. In the Bright it gets up and looks elsewhere. **Test:** a Base with 200 placed Blocks round it: not one is touched, and with no open ground it does not come.

It could come as early as step 2, because the house is there. But steps 1 to 4 do not grow, so I put it into step 5.

The others that come by themselves, once you are strong enough: Toy March (140 health), Drip Night, The Long Dim, all in *bosses* 3.

### What falls from the sky (rows 22 and 81, step 6)

In the [night of falling lights](living-world.md#5-weather-and-the-sky) about one light falls every 8 seconds within two screens of each player. It lies there until the Bright, then it goes out. In the bag it keeps.

| Use | |
|---|---|
| **Swallow one** (use it) | Your Light is full, at once. No waiting time. At most one a minute |
| **Spare wick** | 10 falling lights, 2 moth thread, at the Clock Bench. **For everybody who has fewer than 15.** So a second character, or a friend who came late, need not find a wick in the World |
| **Bait** | +20 fishing number, only in that night |
| **Falling-light shot** → 50 | 1 light, 1 glass, from stage 6. A shot falls from the sky where you aim: a straight line, 0.4 s later, the same damage, over walls. Not under a roof |

**Rare small animals** in that night: golden ones 1 in 100, not 1 in 400.

### The porter at the Library's door (row 24, step 6)

Until Overdue is beaten, the Locked Library is shut. **There is one way in: the slot for returned books,** half a Block high, so only somebody who has turned into the *Button* or another small shape fits through.

- Inside, after 10 seconds, you hear keys. **The night porter** comes: he cannot be hurt, walks through shelves, 14 a second, and carries a lamp that you see from far away.
- **If he touches you, you stand outside the door.** No harm, nothing lost. On your forehead is a stamp, CLOSED, until the next Dim. Everybody can see it.
- What you can get: the ordinary chests of the first room. Nothing you need, nothing of the deep shelves.
- He is the same porter who later is House Rules. Whoever was thrown out ten times gets a nod from him there.

*For the Level Designer:* one slot in the shell of the Library, and four ordinary chests behind it.

### Old mains (row 25, step 7a)

*Something in the deep that you open, and the whole World gets new ore.* After the Turning Point, **six old mains** stand in the Deep Halls and the Low Fires of a Small World (9 in Medium, 12 in Large): iron wheels as large as a door, rusted shut.

- **To open one:** hold the thread on its rim and swing round it once, or two friends pull at both sides. No tool, no key.
- **Warning first:** it groans for 3 s, then steam, then a wave of 10 Mobs of the place.
- **What it does:** the pressure goes, the rock settles, and **8 new veins** of 6 to 15 Blocks appear in ground that nobody has dug or built on: the 1st and 4th main nests of magnet iron, the 2nd and 5th singing nickel, the 3rd and 6th clock silver ore (until step 8a, singing nickel). Never within 30 Blocks of a Base. Each metal still needs its pick.
- The World gets a line: *"Something moved, far below."* With a sound, in every ear.
- Every third one also brings a Falling Hour.
- **Each gives once** ([decision 46](../decisions.md)). It stays open and drips. The ore that never runs out is the silver that grows, below; every other metal can be had by dipping it down in undo water.

*Magnet iron* came only from Salvage Cranes until now; the nests are a second source. Test: count of placed Blocks before and after: the same.

### Quick drops and slow drops (row 25, step 7a)

After the Turning Point, any Mob beaten in sick ground **below the Under-streets** leaves one more thing, 1 in 8, with Luck: in the Hurry a **quick drop**, in the Hush or the Crumble a **slow drop**. Crumb swaps 2 of one for 1 of the other, so a World with one evil lacks nothing.

| Thing | Made from | What it does |
|---|---|---|
| **Quick lamp** | 1 lamp, 4 quick drops | A lamp. Within 6 Blocks plants grow and pots cook twice as fast |
| **Slow lamp** | 1 lamp, 4 slow drops | A lamp. Small thrown things of Mobs fly half as fast within 6 Blocks of it. Not those of bosses |
| **Even Shoes**, joined into *All-Weather Shoes* | 6 of each, 4 thunder tin | Neither Hurry nor Hush ground changes how you move. Step 8a, like those shoes |
| **Quick temper** for any Popper | 1 quick drop for 3 | It goes off when it touches something |

### Silver that grows (row 26, step 8a)

Once all three Works are beaten, **clock silver ore grows in the root soil of the Wild Glasshouse.** It looks like roots of silver. It is the same ore: the same pick, the same bars.

- Twelve small veins of 3 begin in a Small World. **Each vein turns one Block of root soil beside it into ore every 3 minutes of play,** up to 20, and rests until somebody digs there. Never two veins within 8 Blocks.
- **You can plant it:** one ore Block into root soil, with at least 40 Blocks of root soil round it. So you can have a silver garden at home, about 20 Blocks an hour for each vein.
- Placed Blocks other than root soil are never changed.

### Where liquids meet (row 48, step 6; undo water step 8a)

| Meet | Now | It was |
|---|---|---|
| Water and brass | brass Block, as before | the same |
| Water and wax | wax Block, as before | the same |
| **Brass and wax** | **Candied brass:** a Hard Block, gold-brown, clear like toffee. It drips a little light, 3 Blocks | both gone |
| **Undo water and any other** | **Backwards Glass:** a Firm Block in which you see yourself from behind. Light falls on it and goes on in a straight line | nothing happened |

- **They are still no source of metal.** But as Blocks they have uses: **10 candied brass → 4 oven tiles** (wall and floor for a stove room; dishes made there last a quarter longer), **6 backwards glass → a Standing mirror** (shows your Outfit, and lets you change it), brass and wax Blocks in moulds (*bosses* 2).
- Undo water is not used up when backwards glass forms at its face, and one Spot of it makes at most 4. So it cannot be multiplied.
- **Ember ore** (the Low Fires, step 8a) is our form of ore that bites back: slag with brass inside. Its warning is a glow that breathes. **Dig it, and one full Block of molten brass runs out.** Stand on it, and it burns, unless you wear *Oven Soles*. It gives 2 white slag and 1 brass ore. Pick 7.

### Three Mobs of the weather that were only names

All three come only in their weather, so their special thing drops twice as often as its Rarity says and has a recipe from their own material.

| | **Puddle Jack** · the Spray · step 6 | **Loose Laundry** · air of 10 or more · step 7a | **Grit Whirl** · Salt storm · step 6 |
|---|---|---|---|
| **Stage, health, hit** | 2 · 40 · 26 | 2 · 40 · 26 | 5 · 160 · 60 |
| **You see** | A pair of rubber boots with a puddle in them that has eyes | A shirt off a washing line, sleeves full of air, very polite | A tall turning cloud of salt with a lost hat inside |
| **What it does** | Jumps from puddle to puddle, and comes out of the one nearest to you (ripples and two bubbles, 0.6 s) | Takes you by the hand (sleeve reaches out, 0.7 s), lifts you 6 Blocks and lets go | Draws you in and throws you up 5 Blocks (it narrows and whistles, 0.8 s) |
| **Best answer** | Put a Block or a lamp on the puddle: it needs open ones | Hold on to it with the thread, and it is a kite that carries you | Throw anything in: it takes it, chokes, and sits down |
| **With a friend** | One stands beside a puddle, one waits at the other | One is lifted, the other pulls the sleeve | One in it, one hits: it cannot turn meanwhile |
| **Always, often** | Rubber (3 for a *Puddle boots* recipe); siltweed | Felt; a button | Salt crystal; a gem |
| **Special thing** | *Puddle Boots*, Accessory (moving), Ticking: in the Spray or in shallow water you run a tenth faster. Or 15 of its rubber | *Big Shirt*, Outfit, Chiming: its sleeves fly behind you. Or 15 felt and 5 buttons | *Dust Goggles*, Accessory (light), Chiming: storms, soot and pollen do not shorten your sight: their fog is [a fifth as thick](living-world.md#how-far-you-see-in-a-storm). Or 15 salt crystals, 4 glass |

"Rubber" is the *hose rubber* we have. It gets a second source by this.

### The seasons: bags, and one day more (row 93, step 8b)

- **Season bags.** While one of the four Events runs, every Mob drops a small bag, 1 in 30, with Luck: *a pillow case, a paper cone, a mask box, a parcel*. In it: 1 of the season's 12 looks (8 in 20), one of its decorations (8 in 20), 5 dishes of the season (3 in 20), a joke (1 in 20: 1 coin, wrapped four times). All of it can also be made or bought, so nobody needs a bag: a look at the Sewing Table from 6 felt and 2 dyes, or from Hem for 35 Mobs' worth; a decoration at the Workbench from 10 timber, 2 felt and 1 dye, or from Peg for 10 (60 coins). Only while the season runs; what you have, you keep.
- **The 20 dishes.** Each does **exactly what one of our eight does** ([cooking](crafting-and-home.md#cooking-let-go-when-the-pan-sings)), never more: a season gives no strength. One dish at a time, 10 minutes, two portions, three if the pan sings. You know the five recipes while the season runs; whoever has cooked one keeps it.

| Dish | Made from | Works like |
|---|---|---|
| Pillow Buns | 2 glowbuds, 1 gale poppy | Poppy cake |
| Egg in a Cup | 2 seeds, 1 lampcap | Fish on a stick |
| Green Soup | 2 siltweed, 1 saltwort | Cellar stew |
| Lemon Cake | 3 glowbuds, 1 rootfruit | Street toast |
| Honey Tea | 2 glowbuds, 1 frost mint | Cinder soup |
| Fruit Ice | 1 Ice Block, 2 rootfruit | Mint ice |
| Picnic Pie | 2 rootfruit, 1 food fish, 1 saltwort | Root pie |
| Cloudy Lemon | 2 glowbuds, 1 Ice Block | Street toast |
| Cucumber Bread | 2 glowbuds, 1 siltweed | Fish on a stick |
| Cherry Tart | 1 gale poppy, 2 rootfruit | Poppy cake |
| Toffee Pear | 2 rootfruit, 1 cinderwort | Salt fish. For the first minute your mouth sticks, and you hum instead of calling |
| Nut Loaf | 3 seeds, 1 lampcap | Cellar stew |
| Lampcap Pie | 4 lampcaps, 1 saltwort | Root pie |
| Wrong Cake | 2 lampcaps, 1 gale poppy | Any of the eight, another each time |
| Baked Chestnuts | 2 seeds, 1 cinderwort | Cinder soup |
| Spice Biscuits | 1 glowbud, 1 cinderwort | Street toast. Your footprints smell of it, and small animals come |
| Thick Chocolate | 3 lampcaps, 1 cinderwort | Fish on a stick |
| Baked Pudding | 2 lampcaps, 1 rootfruit | Salt fish |
| Orange Slices | 1 rootfruit, 2 frost mint | Mint ice |
| Leek Soup | 3 siltweed, 1 frost mint | Cellar stew |

- **A season out of its time.** Reach wave 15 of The Fair Has Come, and *Wrong Faces* runs until the next Dim. Reach the 20th floor of Last Shopping Night, and *Warm Windows* does. The Host's switch in the World settings stays.

## 10. People, things and looks

### What a Resident's throw does (row 71, step 5)

| | |
|---|---|
| **When** | A Mob within 8 Blocks, in clear view, and no door that can be reached in 2 s |
| **How often** | Every 3 s. They miss 1 time in 3, on purpose |
| **Harm** | 30% of a weapon of the World's stage, pushed by 2 Blocks. **It never takes the last health,** so nobody can use Residents as a farm |
| **The joke in it** | Bun: the Mob stops for 1 s and eats. Pins: Stuck. Brush: it stays blue. Boot, mud, tin bath: Slipping. Seed: birds round its head. All others: only the push |
| **Two books, for the World** | *How to Hold a Broom* (step 6) and *How to Hold Two Brooms* (7b) make 30% into 40% and then 50%, and 5 hits into 6 and then 7 ([where from](gear-and-growing.md#what-lasts-for-good)) |
| **They themselves** | Fall after 5 hits, and are back at the next Bright. Mobs prefer you if you are nearer |

**Penny's rent:** each Resident with a room pays 1 Mob's worth of the World's stage a day of the clock, a happy one 1½, **at most 30 a day together.** The purse holds three days, so 90. At 30 Residents that is about 75 an hour, a quarter of what you earn yourself (310). Everybody in the World gets the same share.

### Perhaps and Whoever: what they carry (row 72)

**Perhaps** (7b): always *How to Hold Two Brooms* for 40, until this World has read it, and 4 of these 40, by equal chance; with the upgrade *Good Customer* 5. What this World has not had yet comes first. Prices in Mobs' worth. None of it is only to be had here, except the looks.

| Kind | Things | Price |
|---|---|---|
| **Odd weapons and tools** (6) | *Small Change* · a Gem Lamp · *Drinking Straw* · a Come-Back Axe in another colour · Folding Yard · Litter bag | 60 |
| **From far away** (10) | 20 of: ice Blocks, salt, shelf Blocks, roof slate, root soil, tank tile · 10 lampcap soil · 5 gems · 3 water pearls · 10 vane feathers. Only of a Biome that somebody here has been to | 15 to 40 |
| **For the house** (10) | A globe that shows your World · a stuffed Trundler · a clock that goes backwards · a carpet of footprints · a very small door · a bath with feet · an umbrella tree · a window with another view · a record of somebody snoring · a mirror that is a second late | 20 to 60 |
| **To wear, looks only** (8) | A coat with a hundred pockets · a hat with a smaller hat on it · odd socks · a false beard for lamps · ice cream (never melts) · a price label · a moustache for your pet · a sash that says SECOND | 100 |
| **Toys** (6) | A tin fish on a string · soap bubbles · a whistle only friends hear · invisible ink for signs · a rubber duck · *Moon Slice*, [a kite](machines-and-building.md#the-12-kites) | 10 |

**Whoever** (8a): always the first list; from the second the one that belongs to the face of the moon dial.

| Always | Price | With the face | Price |
|---|---|---|---|
| 5 glow reeds, waxed or hopping | 5 | **Lamp:** a lamp that shines round corners | 60 |
| 20 Rope shots | 8 | **Drop:** a bottled echo: throw it, and Mobs go there for 8 s | 10 |
| 2 Spools | 10 | **Gear:** a drill that lasts ten minutes: twice as fast as your best pick, the same power | 25 |
| 5 Poppers, any temper | 12 | **Blank:** boots that make no sound (looks and *Felt Soles* in one) | 80 |
| 2 Rest potions, 1 Light potion | 15 | **True moon** (after the ending): one thing from any chest you never found | 200 |
| A cup of tea: full health and Light, once a day | 0 | | |
| *Slice Bigger Than You*, once for each character ([what it does](gear-and-growing.md#what-lasts-for-good)) | 60 | | |

Ore instead of coins: 3 ore of your furthest metal for 1 Mob's worth.

### Moody Residents: a World setting (row 73, step 6)

Off, as decided: nobody is ever unhappy. **Whoever makes a World may switch it on**, "Residents have moods":

- Each Resident also dislikes one Biome and one neighbour ([the list](people-and-firsts.md#what-each-one-likes-and-what-each-cannot-stand); never somebody's looks, only habits: Peg cannot stand Tam's drum at six in the morning).
- Disliked Biome: 5% dearer. Disliked neighbour within 25 Blocks: 5%. More than three within 25 Blocks: 5% for each further one, 15% at most. **So prices go from 20% off to 25% more.**
- They still sell, stay and do their Quests. One grumpy line in place of a gift.
- A great lamp needs a happy one, as before.

### Pets and great lamps (row 74, step 5)

**Two house pets or strays with a home within 60 Blocks count as one Resident,** for a great lamp and for a town alike, rounded down. A lamp needs at least one real Resident. **Perhaps and Whoever never count.** Test: one Resident and two pets light a lamp; four pets do not.

### Three kinds of drowned box (row 104)

| Box | From | Holds, besides coins and the 1 in 3 special thing | Step |
|---|---|---|---|
| **Tin box** | as it is | 10 to 20 ore up to stage 3, a potion | 4 |
| **Iron box** | Bait of 15 or more, 1 box in 4 | 10 to 20 ore of any stage you can melt, 2 bars of it, 2 potions, special shots | 5 |
| **Captain's box** | After the Turning Point, 1 box in 10 | 15 to 25 ore of stages 6 and 7 that this World has opened, 5 water pearls, **a Biome thing up to Striking, surely** | 6 |

Boxes caught before the Turning Point stay what they are, so hoarding them brings no later metal.

### What a full notebook gives (row 110, from step 4)

Sill hands it over (Crumb until Sill has moved in). The per cent number is the whole notebook, as far as it is built.

| At | You get |
|---|---|
| 10% | A pencil behind your ear (Outfit), and small animals show on your map when they are near |
| 25% | Nibble's second shelf. A lens: the notebook says what a Mob drops before you have beaten it |
| 40% | The *Peep Glass* (rare Mobs near), if you do not have it |
| 50% | Nibble's third shelf. Statues of every Mob you have 100 of, for the wall |
| 70% | One page as a wall picture, whichever you like; again at every further 5% |
| 85% | Fishing number +5, Luck +2, for good |
| 100% | **The great lamp that works anywhere,** and your name in the front of the notebook |

**100% never needs** a friend, a season, a seed, a harder mode or the Matinee: those pages count as extra, over the hundred.

### Colours: dyes for everything (row 117)

- **27 plain dyes,** the same [colours, names and numbers](machines-and-building.md#the-27-colours) as the paints (step 6; the two we have in step 4). Made from thread wax and what gives the colour, 1 and 1 for 2. Two plain dyes make a **two-coloured** one: first colour above, second below.
- **Odd plants:** one appears each day of the clock somewhere on the surface or just below. Hem gives one moving dye for each, **you choose from three.**
- **Twelve moving dyes** (step 7b), each a picture that runs over the cloth. They stand still if "Moving pictures" is off:

| Dye | You see | Dye | You see |
|---|---|---|---|
| Drizzle | drops run down | Clockwork | small wheels turn |
| Candlelight | a warm shine comes and goes | Newsprint | headlines run past, yours too |
| Frost Flowers | ice grows, melts, grows | Moth Hour | pale wings cross |
| Tide | a waterline that goes up and down | Static | grey snow, quietly |
| Star Chart | points and thin lines | Second Hand | a line goes round once a minute |
| Wet Paint | it drips and never arrives | Nothing On | the cloth is see-through, only seams show |

- **Where to use:** coat, brow plate, boots, what is on top, each Accessory you can see, pet, what you ride, **Helpers** (a bar of **soap**: 1 dye and 1 candle wax, held once at the Helper, stays for good), thread end. The thread itself stays cyan.
- **Never red, pink, violet or orange,** and a dye never glows. *Nothing On* does not hide you: your flame is always drawn.

### Furniture in themes (row 95)

**One list of 16 pieces, many themes.** A theme is a material, a way of making edges, and one joke in one piece. The Artist draws the 16 once as shapes; each theme is then a skin with three details of its own.

**The 16:** door · table · chair · bed · chest · lamp · candle · shelf · bench · clock · bath · sink · piano · desk · wardrobe · platform. **All do something:** sit, sleep, store, light, tell the time, wash off an effect (bath and sink end Wet, Stuck and Slipping), play a tune, hold small things, change your Outfit. All count for a room.

| Step | Theme | From | Its joke |
|---|---|---|---|
| 1, 2 | **Timber** (6 pieces so far) | timber | – |
| 2 | **House** | house nail, timber | Every piece has a sign: EMPTY |
| 5 | **Movers'** | Movers' paper, timber | Labels: THIS WAY UP, upside down |
| 5 | **Toy** | tin buttons, timber | Has a key in its back |
| 5 | **Wax** | candle wax; from step 6 also [cast](more-bosses-and-events.md#casting-in-a-mould) | Bends a bit in the middle |
| 5 | **Dance** | marble of the Sunk Ballroom | The chairs bow |
| 5 | **Lampcap** | cap skins, timber | Bounces you off gently |
| 5 | **Pale** | bottled mist, timber | You see through it |
| 6 | **Library** | index card, timber | The chest wants to know your name |
| 6 | **Ice** | ice Blocks, felt | The bed has three blankets |
| 6 | **Salt** | rock salt, timber | The bath is dry |
| 6 | **Ship's** | wet planks, snipper iron | Slides a little when nobody looks |
| 7 | **Living wood** | living wood | Has a leaf that turns to the light |
| 7 | **Roof** | roof slate, vane feathers | The wardrobe has a chimney |
| 8 | **Cog** | cog brass, clock silver | Everything opens by itself, a bit late |
| 8 | **Planet** | star brass | The lamp has seven moons |

**Price of a piece** (Game Designer, 2026-12-24). In one theme every piece costs the same, and some pieces need what makes them work, in every theme:

| Theme | Each piece | Theme | Each piece |
|---|---|---|---|
| House, Movers', Library | 1 of their thing, 6 timber | Salt | 2 rock salt, 6 timber |
| Pale | 1 bottled mist, 6 timber | Ship's | 6 wet planks, 1 snipper iron |
| Toy | 2 tin buttons, 6 timber | Living wood | 4 living wood |
| Wax | 4 candle wax | Roof | 4 roof slates, 1 vane feather |
| Dance | 4 marble | Cog | 4 cog brass, 1 clock silver |
| Lampcap | 2 cap skins, 6 timber | Planet | 4 star brass |
| Ice | 4 Ice Blocks, 1 felt | | |

| Piece | Comes on top, in every theme but Timber | In plain **Timber** |
|---|---|---|
| Door, table, chair, bed, chest, platform | – | the six we have |
| **Shelf, bench** | – | 6 timber |
| **Desk** | – | 10 timber |
| **Wardrobe** | – | 14 timber |
| **Lamp** | 1 lamp | 1 lamp, 4 timber |
| **Candle** | 1 candle wax | 2 candle wax, makes 2 |
| **Clock** | 3 cogs, 1 glass | 8 timber, 3 cogs, 1 glass |
| **Bath** | 2 lead pipes | 10 timber, 2 lead pipes |
| **Sink** | 1 lead pipe | 4 timber, 1 lead pipe |
| **Piano** | 6 springs, 2 felt | 14 timber, 6 springs, 2 felt |

Platforms come four at a time. The ten in **bold** are the new ones, step 5. For the Programmer: one recipe for each theme and one list of what comes on top, not 256 recipes.

#### How large everything is

By the Game Designer, 2026-12-24, first guesses. In Blocks, wide × high, the same in every theme. Those marked ★ are decided in [#59](https://github.com/edisonmalasan/project-lantern/issues/59).

| Size | The 16 pieces | Stations | Other placed things |
|---|---|---|---|
| **1 × 1** | chair ★, chest ★, lamp ★, candle, sink, platform (a Block's shape, not an object) | – | practice dummy ★, dinner bell ★, paper lantern ★, hook ★, every Popper ★, every lamp that is not named below, jar, planter |
| **2 × 1** | table ★, bed ★, bench, shelf, desk, bath | Workbench ★, Sewing Table, Brewing Shelf, Dipping Tray, Joining Bench, Night Desk | notice board |
| **1 × 2** | door ★, clock | Stove | mirror, Games Post |
| **2 × 2** | wardrobe, piano | Forge 2 ★ and all later forges, Clock Bench, hand press | cage for small animals |
| **Larger** | – | – | lamp post ★ 1 × 3, great lamp 2 × 3, stable door 3 × 3, picture of a Biome 3 × 2, group picture 4 × 3, wax statue up to 8 × 8 |

- **All stand on the ground under their whole width,** but: shelf, notice board, mirror and pictures hang on a back wall; a paper lantern hangs from a Block; a hook and a door as in #59.
- **From step 5 on** a lamp, a candle and a jar may also stand on a table, a desk or a shelf.
- **You walk past all of it.** Nothing but a shut door stops you. A drawing may be a little larger than its Spots, as yours is.

**Everything else that can be placed.** I went through all recipes, shops, prizes and finds. What is really 1 × 1 is named too, so a gap shows. **A new thing that can be placed gets its line here,** or a size in its own sheet; what has neither is a fault, not 1 × 1.

| What | 1 × 1 | Larger |
|---|---|---|
| **Machines** | lever, button, all plates and eyes, ticker, float, pin, gates, beads, Gem Keyhole, punched card, plunger, Tune Jar, each end of a trip thread, bell chest | pump 2 × 1 · springboard 2 × 1 · trapdoor 2 × 1, held at its side · wind machine 2 × 2 · **Street Cannon** and crockery cannon 2 × 2 |
| **To travel** | rail of any kind | cart of any kind 2 × 1, on a rail or under it · teleport lamp and home lamp 1 × 2 each · **telephone 2 × 3 each,** a booth you step into |
| **Traps** | pin organ, steam valve, spring plate, spring trap, Hush trap, popper mine, paste flame, glue pot, ticking chest; the cracked shelf and the weak floor are Blocks | soot bellows 2 × 1 · oil barrel 1 × 2 · paint, rubber and coal drum 2 × 2 · bramble wheel 2 × 2 · hour weight and balloon weight 3 × 3 |
| **Statues** | Doorstep Sitter, Nest | Heart and Light 1 × 2 · Mob 2 × 2, small Mobs drawn on a foot, large ones made smaller · clock-hand statue 2 × 6, you can climb it |
| **Placed helpers** | Umbrella Stand, Button Tin, Cake, Sun Pot | Street Fire 2 × 1 · Reading Lamp 1 × 2 · Sharp Wheel 2 × 2 · Street Fountain 3 × 3 · on the wall: Lit Window 2 × 2, Roll Call and Stage Plan 2 × 1 |
| **Vaults, benches** | Cold Box, salt crock | Costume Trunk 2 × 1 · Unmaking basin 2 × 1 · Night shelf 2 × 1 |
| **Cue's stage** | Smoke Pot | Spotlight and Cardboard Hero 1 × 2 · Trapdoor 3 × 1 · footlights 3 × 1 · red curtain 3 × 4 · box seat 2 × 2 · the theatre 6 × 5. A prop of the second or third size takes the same Spots; only its drawing is larger |
| **Games** | tee, buttonhole with its flag | kite peg 1 × 2 · practice target 1 × 2; the running one needs its 8 Spots free besides |
| **On a wall** | wall clock, small bell, COME IN and SALE sign | boss trophy, Mob sign, poster and kite 2 × 2 · notebook page 3 × 2 · gem window 2 × 2 · flag 1 × 2 · curtain and banner 1 × 3 |
| **For looks, on the ground** | music record, ship in a bottle, golf trophy, fireworks, Presto's hat, Lamp for Sharing, *Small Winter* | globe 1 × 2 · steering wheel and anchor 2 × 2 · stuffed Trundler 2 × 2 · umbrella tree 2 × 3 · the Keeper's chair 2 × 3 · numeral of a Falling Hour 2 × 3 |
| **Party furniture** | wobbly chair, cake, balloons | long table 3 × 1 · paper chain between two Spots, as the lanterns on a string |
| **Decorations of the seasons** | Striped Chair, Wind Chime, Carpet Beater, Grinning Lamp, Snowball Lamp, Paper Stars | Feather Bed, Window Box, Pillow Pile, Candle Row 2 × 1 · Garden Spinner, Painted Stranger, Cardboard Friend, Coat in a Coat, Mirror with a Face 1 × 2 · Roof Kite, Glowing Window, Stack of Parcels 2 × 2 · Wall of Masks 3 × 2 · Your Own Washing and Ribbon Line between two Spots, up to 8 apart |

- **A rug** (also the picnic blanket and the carpet of footprints) is 3 × 1 and lies **on the Blocks. It takes no Spot:** furniture may stand on it.
- **Perhaps' other house things** are as large as what they are: the clock that goes backwards as a clock, the late mirror as a mirror, the bath with feet as a bath, the window with another view as a gem window. The very small door is 1 × 1.
- **Not in this table:** what a weapon puts down (Street Lamp, boxes, towers) belongs to that weapon; the great works have a place of their own; Blocks are Blocks.
- **The size is the place it takes.** What a trap throws, and how far, stays as in [the traps in numbers](living-world.md#the-traps-in-numbers).

16 themes of 16 would be 256 pieces. **Two are made first, Toy and Lampcap; the rest is promised only when these two have worked** ([decision 46](../decisions.md)). **First of each theme: door, table, chair, lamp, because these four make a room.** The rest follows when there is time: the shape is there, so each is small.

## 11. The two questions

**(a) All My Yesterdays: only the blow of each weapon.** I agree with the Lead Programmer and the Producer. The weapon plays each weapon's **blow and what happens at the moment it lands** (Burning, Open, a push, a ring). It leaves nothing behind: no planted Street Lamp, no gear that rolls on, no furniture, no slab on a crowbar, no figure of ice. Three reasons: the picture stays readable; the Host keeps no list of six weapons' things for one player; and what stays standing belongs to somebody who carries that weapon. For a weapon whose trick **is** what it leaves (Street Lamp, This Side Up, Give Way), the blow is the large version of its own hit. **So every Steel weapon needs one thing more: "its one blow".** All of them stand in [one table](weapons-and-rarity.md#its-one-blow).

**(b) One Wick and Empty Hands together: no.** One choice, as the second screens sheet has it. With One Wick the character ends when you wake at a lamp or all fall, and a chest keeps all their gear. Empty Hands acts at exactly that moment and drops all gear in a bundle. So there is no case left in which both would do something: the pair would be a name without a rule. Whoever wants the hardest takes One Wick in a World of Hardest.

## 12. For the user alone

Nothing here is a rule. In each case we can finish the Windows game without an answer.

| # | Question | Why only the user | What is there without it |
|---|---|---|---|
| 1 | **Consoles, phones, Mac, and playing between them** (row 9) | Contracts, devices, fees | Windows. Messages are kept free of Windows-only parts, so the way stays open |
| 2 | **A public list of games or servers for strangers** (row 11) | It is public: rules, reports, somebody who looks after it | A list of friends' games, invitations, and servers where a friend is or you have been |
| 3 | **Rented servers** (row 10) | Money | The Old Lamp Room on a friend's PC, step 8b |
| 4 | **A public place for packs and mods, such as Steam's Workshop, and mods with program code** (row 119) | Public, legal (what others upload), and work for years | Packs and rule packs as folders that friends give each other |
| 5 | **Joint things with other games** (rows 31, 46, 87, 113 to 116) | Contracts with their owners | The same uses in things of our own |

## 13. Lines in other sheets that should change

**Done on 2026-12-24.** Every line of the list that stood here is carried out in its sheet, with decisions 45 and 46.

## 14. What comes when, and what it costs to draw

| Step | From this sheet | To draw |
|---|---|---|
| 1 to 4 | Only: pictures, sounds and sentences asked for by name (1); colours of mask metal and coat (4); prizes of the notebook as far as it goes (4) | Very small |
| 5 | An uninvited house, second roads, joining prices, cap skin and spore, six furniture themes, Residents' throws, pets and lamps, iron box, Free Build's switches | Middle: the 16 furniture shapes |
| 6 | Six mixes with their finds, Salt Rake, Riddle, Salt Galleries' things, falling lights, the porter, liquids that meet, Puddle Jack, Grit Whirl, 27 dyes, moods, captain's box, four themes | Middle: six skins on old Mobs, three new Mobs |
| 7 | Six Biome weapons, Hard for all bosses, old mains, quick and slow drops, Loose Laundry, three mini bosses, moving dyes, Perhaps, two themes | Middle: the weapons are small, the Green Mother is not |
| 8 | Silver that grows, ember ore, backwards glass, Whoever, Very Hard's pairs, Hardest, seasons' bags, packs, rule packs, a server of its own, two themes | Small |

## 15. What I doubt

1. **24 pairs and 24 borrowed attacks** exist only as sentences. Each needs an hour of trying. The main bosses come first.
2. **Give Way** and **Runner Bean** put players on things that the Host makes and moves. Give Way waits for the answer to Long Patience's "Blocks on a moving body".
3. **Thin Air** makes hooks out of nothing. In a boss's place whose idea is "there are too few hooks" (Follow the Pattern, Dark Square) it may take away the fight. Then pins last 3 seconds there, for everybody, and the game says so.
4. **Pinch of Salt on friends' potions** before a boss could become a duty. If testers call it a chore, it works on Mobs only.
5. **In Advance** is about 1,030 damage in three seconds at stage 7, a tenth of that boss ([balance](balance.md)). Paid back later, yes. But a boss near its end does not wait for that.
6. **256 pieces of furniture** is the largest number in this sheet. It is only true if the Artist can really work with one shape and a skin. So two themes are tried first.
7. **Names:** the Writer has checked them ([the eighth round](words-and-story.md#found-and-what-i-did)). One was taken: the *Mirror Block* is now **Backwards Glass**. *Cold Storage, Riddle, Static* and *Tide* are plain words that others use for something else, and stay.
