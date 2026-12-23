**Accepted by the Producer for the user on 2026-12-23** ([decision 1](decisions.md)). The Game Director approved this line on 2026-12-23, with five changes now included. Paper only: nothing here is in the current build.

**Since 2026-12-23 the World can be dug.** What that changes for each boss, four more optional bosses and all boss weapons are in [bosses and their weapons](sandbox/bosses-and-their-weapons.md). Where the two disagree, that sheet wins. Looks, stories and attacks here still hold.

# The bosses: different kinds, one after another

Written 2026-12-23 by the Game Designer. Names and story reasons are the Writer's, and arenas are the Level Designer's. Every size and time is a guess until somebody plays it. Capitalised words are in [GLOSSARY.md](../GLOSSARY.md).

**The idea:** every boss is a different kind of body, so each fight needs a new way of moving. Beating one gives you something new and visibly moves the city on. There are no bells after the first.

## 1. The line at a glance

| # | Boss | Kind | Area | A win gives | Its Boss Part gives | Harder version, later |
|---|---|---|---|---|---|---|
| 1 | **Old Hush** (the Bell) | Hangs and falls | 1 Belfry Quarter | The **Reel**: tap a hook and fly to it | Outfit | Its waves come back from the walls |
| 2 | **Neverback** | Runs and climbs | 2 Pump Works | The **spear** | Spear upgrade | Once a lap, it turns round |
| 3 | **The Little Minute** | A swarm of sixty | 2 Pump Works | **Skim**: a dash carries you across water, and over silt | Outfit | Makes two shapes at once |
| 4 | **Long Patience** | A giant you climb | 2, its end | The **hammer** | Hammer upgrade | The water rises during the fight |
| 5 | **Brass Contrary** | Flies | 3 The Tower | **Tailwind**: dash upwards too | Outfit | The wind turns in mid-dive |
| 6 | **The Keeper** | Fast, your own size | 3, the top | The ending | Blade upgrade | A friendly rematch, with both hands free |
| A | **Tall Goodnight** (only if time allows) | Hunts you through rooms | 2 | 1 more health | Outfit | You have no lamp to hide behind |
| B | **The Two Who Went Up** (only if time allows) | A pair, joined by a thread | 3 | Room for 3 more Light | Thread pattern | They relight each other once |

**Where you choose:**

- **The way to a boss never needs what that boss gives,** and no required way passes through an optional boss's rooms.
- **Bosses 2 and 3 can be fought in either order.** Both can be reached with only the Reel. You need both wins to reach boss 4.
- **A and B are built only if time allows, and are never required.** You wake them yourself. A comes when you relight every hidden street lamp in area 2. B comes when you craft a Spare Flame and hang it on the empty hook in the Tower.
- **Harder versions** open after the ending. Each changes one rule, as well as its numbers, and gives a new material.

## 2. How the World moves on

The map is the same in every World. Each win changes it in the same way, and only ever adds routes.

| Beaten | What you see | What opens |
|---|---|---|
| Old Hush | The hour strikes. Far lamps light up | Reel hooks, and the way to area 2 |
| Neverback | The pumps turn, and pipes shake awake | The lift to the sea gate |
| The Little Minute | Its fish swim in the fountains. Every stopped clock ticks, but does not move on | With Skim, the flooded hall before the lift |
| **Long Patience** | It locks the gate and sits down for good. **The water drops across the whole city** | The Tower, and old streets under area 1 with tougher enemies |
| Brass Contrary | The wind is back: flags, smoke and hanging signs move. It does not push players any harder than before | With Tailwind, the wind shutters on the way to the Keeper |
| The Keeper | Midnight strikes, the wave breaks, and the clock runs | Harder versions |
| Tall Goodnight | It hangs up its pole. The hidden lamps stay lit | Nothing |
| The Two Who Went Up | Two new flames burn in the Tower window | Nothing |

Long Patience is the big turn in the middle, when even places you know become new.

## 3. Rules for every boss

- **Fair warnings:** a change of shape and a sound before anything hurts, never colour alone.
- **Nothing needs a friend.** If an attack only makes sense with two, it does not happen when you are alone.
- **1 to 4 players:** health rises slightly for each player. Attacks take turns choosing a target. Three and four players need the larger online job in the [team plan](team-plan.md) first.
- **Boss Parts are optional.** One swing hurts the part or the boss, never both. You can always fight again for a part you missed.

## 4. What each would cost

Today's boss code is written for the Bell alone. Before any second boss, one **medium** job splits it into "any boss" and "the Bell". All of them can then share timed attacks, warnings, Boss Parts, the restart, camera shake, the boss bar and the line after a loss.

| Boss | Also reuses | New | Size |
|---|---|---|---|
| Old Hush | – | Built, not yet played by hand | Done |
| **Neverback: build second** | Weak point held by the Tether, Slam's landing | A path round floor, walls and ceiling | Medium |
| The Little Minute | The Tether between players, rings | Sixty fish drawn as shapes, a shoal that parts round a thread, and water for Skim | Medium |
| Long Patience | Weak point, hooks, safe falling | A three-screen body, one moving arm, being thrown off, four players at different heights | **Large** |
| Brass Contrary | Hooks that move | Wind that pushes players, free flight | Medium |
| The Keeper | Snare, Sweep | Quick close fighting, the ending | Medium to large |
| Tall Goodnight | Snare | Following players between rooms, lamps that go out | Medium to large |
| The Two Who Went Up | The players' own figure and moves, Snare | Two bodies that work together | Medium |

**Why Neverback second:** it is one body with one Boss Part, so it is the smallest step from the Bell, yet it plays nothing like it. It proves we can make a different kind of boss before we risk a hard one.

**Two tests before the real work:**

- **Long Patience:** climb a plain-shape version online, with a still body and one moving arm, **before anyone draws it or builds its area.** If the moving arm feels bad online, the still body becomes the real design.
- **The Little Minute:** the Lead Programmer checks whether a shoal can part round a thread online at a fair cost. If not, use the simpler pin on its card.

**What to cut, in order:**

1. **Tall Goodnight: the cheapest cut.** No route, ability or weapon depends on it, and it saves the most work of the two optional ones. The hidden street lamps stay as small rewards.
2. The Two Who Went Up. Nothing depends on it either, but keep it longer: a lost pair joined by a thread is the idea of the whole game.
3. Brass Contrary, if a main boss has to go. Tailwind would move to Long Patience, and the hammer would be found in the Tower. That leaves five main bosses, still inside the approved "5 to 6".

## 5. The cards

### 1. Old Hush (the Bell)

**Silhouette:** a heavy bell as tall as four players, its Clapper bound in cloth. **Moves:** hangs from a rail, slides and falls. Built; the full rules are in [first-fight.md](first-fight.md).

- **Attacks:** Slam, Sweep, Toll, Snare. **Boss Part:** the Clapper.
- **Tether:** hold its inside open while a friend hits.
- **Teaches:** read a warning, then use the opening. Neverback asks you to do that to something that moves.
- **Friends will say:** "You left me in the Snare!"
- **Originality:** a real hanging bell. *Silksong* has a Bell Beast and a Bell Eater, so our store pages should say "Old Hush" and never lead with bells.

### 2. Neverback

**Silhouette:** a long, low brass beast with a toothed wheel for shoulders and spines that all lean one way.
**Moves:** runs round the room: floor, wall, ceiling, wall. It can only ever go one way.
**Arena:** 1.2 screens wide, a closed box, with three hooks clear of its path.
**Story:** it drives the pumps, and was told to let nothing slip backwards.

| Attack | Warning | Answer |
|---|---|---|
| **Lap:** a full run round the room | Its spines click upright one by one | Jump it, or hang from a hook as it passes |
| **Shed:** drops spines from the ceiling | It rattles, and marks show on the floor | Stand between the marks |
| **Pounce:** stops above a player and drops | Its legs let go one at a time | Move away, then hit it |

- **Boss Part:** the Catch, a hook-shaped tooth that stops it slipping. Once broken, it runs faster, but some laps end with it sliding down the wall, stunned.
- **Tether:** when it stops on the ceiling, hold the thread on its Catch to pull it down, stunned.
- **Team:** one stands below as bait, the other pulls. **Alone:** it stops above you, so you are both.
- **Teaches:** grabbing something that moves.
- **Friends will say:** "You pulled it down on top of me!"
- **Originality:** the one-way run is the whole fight. *Terraria*'s Destroyer is also a long machine, but it is a digging worm. Ours has legs and never digs or splits.

### 3. The Little Minute

**Silhouette:** sixty wind-up fish that move as one and are never the same shape for long.
**Moves:** swims through the air above ankle-deep water. The fish are its health: as it is hurt, fish drop out.
**Arena:** 1.4 screens wide, with two low ledges and three hooks. Each hook is at most 5 units from a ledge or the floor, because a thread reaches 6, and every attack takes the shoal through at least one of those gaps.
**Story:** they are the sixty seconds left before midnight, told not to pass.

| Attack | Warning | Answer |
|---|---|---|
| **Hand:** a long clock hand sweeps round | The fish line up and tick three times | Jump it, or swing over |
| **Wheel:** rolls along the floor | They circle on the spot, faster and faster | Go through the gap in its rim |
| **Net:** closes round one player | A thin ring forms, with a gap | Dash through the gap |
| **Rain:** leaps up and falls in lines | Ripples show where each line will land | Stand between the ripples |

- **Boss Part:** the Key, carried by one bright fish deep inside the shoal, where the blade cannot reach. Once broken, the whole shoal winds down now and then and drops for a moment.
- **Tether:** stretch a thread across its path, from you to a friend or from you to a hook. The shoal parts round the thread and hangs still for a moment, its Key fish bare in the gap. Cut the halves to win sooner, or the Key fish to break the Key.
- **Team:** two make the thread, and whoever is free cuts. With only two of you, the friend you hold can still swing. A friend can also cut a hole in the Net. **Alone:** hang from a hook so that the shoal swims through your thread, then let go and cut. The gap stays open for a moment after you do, and the Net's gap is wider.
- **Fair limits:** a thread reaches 6 units, which is why the arena keeps its hooks low. The shoal parts once per attack, so holding a thread all day gains nothing.
- **If that costs too much:** hold the thread on the Key fish to pin it, and the shape falls apart while you do. This is close to the Bell's trick, so it is only the fallback.
- **Teaches:** the thread itself is a tool, not only what it is tied to.
- **Friends will say:** "Hold still, they're coming through us!"
- **Originality:** no boss we found is a crowd that draws clock shapes. *Terraria*'s Duke Fishron is one large fish monster.

### 4. Long Patience

**Silhouette:** an old deep-sea diving suit three screens tall, waist-deep in water, one arm holding the sea gate shut.
**Moves:** it never walks, because it must not let go. It leans, and its free arm reaches for you. Its body is the room.
**Arena:** 1.2 screens wide and 3 tall: a zigzag climb with hooks, and a wide ledge every half screen to catch you. Falling costs height, not health.
**Story:** the gate jammed, so it was told to hold it by hand. It can only rest once the pumps (boss 2) and the seconds (boss 3) are running.

| Attack | Warning | Answer |
|---|---|---|
| **Palm:** presses flat at your height | Its shadow covers you and the arm creaks | Climb or drop a ledge |
| **Steam:** jets from its side valves | The valves rattle, then whistle | Wait behind a strap |
| **Shrug:** throws off everybody standing | Its shoulders sink slowly | Hold the thread on a rivet, or on a friend who is holding one |

- **Boss Part:** the Air Hose on its chest. Once broken, one side has no more steam, but Palms come faster.
- **Tether:** climb with it, hold on with it, and pull open the latch of its face window. Three visits to the window win the fight.
- **Team:** one holds the latch open while the others hit. Friends pull up anyone who fell. **Alone:** the latch stays open for a few seconds after you pull it.
- **Teaches:** holding on while everything moves.
- **Friends will say:** "I was hanging off you, over nothing!"
- **Originality:** you climb a worker who is busy and cannot leave. *Silksong*'s Fourth Chorus is also huge, so ours is seen from the side and never becomes a giant face with two hands. *BioShock*'s Big Daddy is also a diving suit, and *Shadow of the Colossus* is also about climbing giants: compare pictures with both before drawing.

### 5. Brass Contrary

**Silhouette:** a brass weather-vane cockerel on an iron rod, with a tail as flat as a sail.
**Moves:** flies in straight lines and turns only when the wind turns.
**Arena:** 1.5 screens wide, solid side walls, three posts to shelter behind, four hooks and no pits.
**Story:** it was told to hold the wind away from the wave.

| Attack | Warning | Answer |
|---|---|---|
| **Gust:** wind pushes everybody one way | Its tail swings, and ribbons in the room lift | Shelter behind a post, or hold a hook |
| **Dive:** a straight line across the room | It locks its beak and stops flapping | Step off the line |
| **Plates:** throws tail plates into the walls | Its tail fans out with a rattle | Dodge. The plates then become hooks for a while |

- **Boss Part:** the Tail. Once broken, it steers badly and sometimes sticks in a wall after a Dive.
- **Tether:** hold its rod after a Dive and it carries you. Your weight makes it fly low.
- **Team:** one hangs on like a kite string, the others hit. **Alone:** your weight tires it, and it lands for a moment.
- **Teaches:** letting an enemy carry you. The Keeper moves on a line too.
- **Friends will say:** "I was flying it like a kite!"
- **Originality:** the wind and the ride are the fight. We found no weather vane or cockerel boss in the three games.

### 6. The Keeper

**Silhouette:** a stooped figure your own size in a work coat, one arm stretched back to a mainspring that fills the wall.
**Moves:** quick and close, swinging on the spring's steel ribbon much as you swing on the Tether.
**Arena:** 1.2 screens, a round clock face, with two ledges and two hooks the hands cannot reach.
**Story:** nobody ordered them to hold the mainspring. They chose to, alone.

| Attack | Warning | Answer |
|---|---|---|
| **Three Turns:** three quick blows with a winding crank | One click before each blow | Dodge on the clicks, then hit |
| **Reel In:** the ribbon catches one player | A straight line shows first | Step aside. Anyone on a thread cannot be caught |
| **Hands:** the clock's two giant hands sweep the room | Two loud ticks, and their path shows | Hang from a hook, or jump |
| **Once More:** its last attacks play again | Everything stops for a second, and their outlines appear | Remember them, and stand elsewhere |

- **Boss Part:** the Crank. Once broken, there are no more Three Turns, but the Hands come faster.
- **Tether:** being joined to a friend or a hook protects you. At the end nobody strikes: you hold out the thread, and they take it.
- **Team:** they go for whoever stands alone, so stay joined. **Alone:** hooks protect you just as well. At the end, the lamps you relit across the city lend their light to your thread. This works with no Residents rescued. Any you did rescue take hold of it too.
- **Teaches:** nothing new. It asks for everything you know.
- **Friends will say:** "We didn't beat them. We helped."
- **Originality:** you win by helping. To stay clear of *Hollow Knight* and *Silksong*: no needle or thin sword, no white silk, no mask, and never drawn as a prisoner in chains.

### A. Tall Goodnight (optional)

**Silhouette:** very tall and thin, in a coat to the floor, with a pole longer than itself and a cone on the end.
**Moves:** walks slowly and never stops. It follows you from room to room.
**Arena:** four dark rooms in a loop, each with one street lamp, one high ledge and two hooks.
**Story:** it puts out the lamps at dawn, and was told to wait for one. The lamps you relit look like morning. It is not cruel, only early.

| Attack | Warning | Answer |
|---|---|---|
| **Cone:** drops over one player and holds them | A round shadow closes in on the floor | Step out. If caught, a friend knocks it off |
| **Reach:** the pole sweeps along the floor | A long scrape, and the pole tilts | Jump |
| **Big Breath:** blows out the lamp and pushes you back | Its coat swells | Stand behind something solid |

- **Boss Part:** the Cone. Once broken, it can no longer trap anybody.
- **Tether:** light a street lamp to stun it. A lamp you hold with the thread cannot be blown out.
- **Team:** one guards the lamp, the others hit. **Alone:** it never uses the Cone to hold you, and a lamp stays lit for a few seconds without you.
- **Teaches:** protecting a place while something hunts you.
- **Friends will say:** "It's in the doorway. Don't move."
- **Originality:** it hunts lamps, and you are one. We found no lamp-snuffer in the three games. *Hollow Knight*'s Nosk also uses the dark, so ours never copies the player's shape.

### B. The Two Who Went Up (optional)

**Silhouette:** two Lantern Spirits like you, unlit and grey, joined by a frayed thread.
**Moves:** they run, jump and dash as you do, and never let go of each other.
**Arena:** 1.2 screens, with three staggered ledges and three hooks for crossing over their thread.
**Story:** they climbed to help the Keeper and ran out of Light. They are not dead.

| Attack | Warning | Answer |
|---|---|---|
| **Tripwire:** their thread pulls tight and sweeps the room | It hums and stops sagging | Jump it, or cross from a hook |
| **Sling:** one swings the other round | They lean apart | Get in close, or far away |
| **Catch:** a thread pulls one of you between them | A thin line points at you | Dash. A friend can pull you back |

- **Boss Part:** the Knot in the middle of their thread. Once broken, the Tripwire is shorter.
- **Tether:** hold one of them away from the other, and both slow down.
- **Team:** split them up. **Alone:** only one attacks at a time, and there is no Catch.
- **Teaches:** what your own thread looks like from the other side.
- **Friends will say:** "They fight just like us." You win by relighting them with your thread.
- **Originality:** the thread between them is the danger, and the win is a rescue. *Silksong* has two pairs of dancers, so these two never dance or mirror each other.

## 6. How originality was checked

Every boss was compared with boss lists for [Hollow Knight](https://holdtoreset.com/hollow-knight-boss-list), [Silksong](https://game-checklists.com/silksong/all-bosses.html) ([second list](https://www.pcgamesn.com/hollow-knight-silksong/bosses)) and [Terraria](https://terraria.wiki.gg/wiki/Bosses). No boss there has one of our names. **The limits:** the Hollow Knight list misses some bosses, we compared descriptions and not pictures, and Fourth Chorus, Nosk and the final bosses are partly from memory. Before any boss is drawn, the Art Director should compare pictures with these three games, and with *BioShock*'s Big Daddy, *Shadow of the Colossus* and *Cuphead*. None of those last three has been checked yet.

## 7. Changes to design.md (made on 2026-12-23, see the [decision log](decisions.md))

These come on top of the list in the [team plan](team-plan.md), section 5.

| Row in design.md | Now | Proposed |
|---|---|---|
| Play, World | "Fully handmade, and the same layout in every World. Terrain cannot be dug" | Add: "Beating a boss changes the city in the same way in every World, and only adds routes" |
| Play, Progression | "Bosses give materials. Players craft movement abilities from them, and those abilities open new areas" | "Each main boss before the last gives the material for a new movement ability or a new weapon. Abilities and changes to the city open new areas; weapons never do" |
| Play, Replay value | "Harder boss versions with new parts, different weapon builds, Seasonal Events" | Add: "Harder versions open after the ending, and each changes one rule" |
| Playing together, Bosses | "Slightly more health per player, plus attacks that test teamwork. Nearby players are pulled in, and others can teleport from a checkpoint before the fight" | Add in front: "Every boss is a different kind of body and movement. Some are optional and woken by the players" |
| Seasonal Events | "Each adds a themed boss, recipes and decorations" | "Each adds a themed version of an existing boss, recipes and decorations" (this saves building a ninth boss) |
| Build order, step 3 | "three areas, 5 to 6 bosses, three weapons" | "three areas, 5 to 6 main bosses, up to 2 optional ones if time allows, three weapons" |
| Main risks, Size | "That is optimistic for a first Unity project." | Add: "Bosses of different kinds add more work, so optional bosses are cut first" |

The Writer still has to change the boss table in the story draft: the Pump, the Weights, the Pendulum and the Calendar give way to this line.
