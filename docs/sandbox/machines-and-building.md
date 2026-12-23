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

- **One thread:** aim at a part, tap the Tether, tap the next.
- **The Spindle** (step 7): drag a box round senders, then one round receivers. It joins them **in order** (first to first, by `y` then `x`) or **one to all**, in the chosen channel, taking a thread from your bag for each. It can also take threads away, and fit or remove switch clips in a box.
- **Showing:** threads are drawn only while you hold a thread tool or wear **Thread spectacles**. Each player may hide each channel. A trap's own body and warning are **always** drawn.

**Tests:** two gates feeding each other change at most 10 times a second; a lever and a shutter joined through 3 pins act in the same tick; through one gate, one tick later; a plain and a knotted thread through one pin do not light each other.

## 2. Inputs

| Input | Lit when | Step |
|---|---|---|
| **Lever** | Changes each time it is used or struck | 5 |
| **Push button** | For 1 second after a use | 5 |
| **Walker plate** | While a player stands on it | 5 |
| **Critter plate** | While a Mob or small animal stands on it | 7 |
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
| **Gem lock** | While its gem is in. The one who put it in, or the Host, takes it out | 7 |
| **Golf cup** | For 2 ticks when a ball drops in | 7 |

**Choice:** plates and eyes never say which player, so no machine can pick on a friend.
