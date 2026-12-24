# The first fight: detailed design

Status: working draft by the lead agent, 2026-12-23. It fills in details the approved [design](design.md) leaves open, for the first playable test only. Every number is a starting value in a data file and is expected to change after playing. Terms are defined in [GLOSSARY.md](../GLOSSARY.md).

## What the fight must prove

1. Moving and hitting feel good alone.
2. The Tether creates moments that two friends talk about.
3. Losing makes players want another try.

A practised pair should win in 2 to 4 minutes. A new pair should lose several times first.

## Player

| Thing | Start value |
|---|---|
| Health | 5 points. Normal hits cost 1, the heaviest costs 2 |
| After being hit | 1 second in which nothing can hurt the player, plus a small knockback |
| Blade | 1 damage, about 3 swings a second: forward, up, and down while in the air |
| Down hit | Bounces the player up a little, so they can stay above an enemy |
| Hit pause | 0.05 seconds, only on the screen of the player who hit. It never slows the network or the other player |
| Light | Holds 9. Each hit gives 1. The Host counts it |
| Heal | Costs 3 Light, takes 0.8 seconds almost standing still, restores 1 health. Being hit cancels it and the Light is kept |

**Who decides a hit:** the attacker's PC reports "I swung and touched this target". The Host checks that the target exists, can be hurt, is within a generous distance, and that this swing has not already counted. The Host then decides damage and Light. The attacker sees the flash at once and does not wait for the Host.

**Being hit:** the player's own PC decides whether an attack touched them, because they must be able to trust their own dodge. It reports the hit, and the Host applies it once per attack. This follows [ADR 0001](adr/0001-players-own-their-movement.md): players are invited friends, so fairness to the eye matters more than preventing cheating.

## Tether

| Thing | Start value |
|---|---|
| Reach | About 7 player heights |
| Aim | Controller stick or mouse, with gentle help towards the closest valid target |
| Targets | Glowing hooks, a friend, a Ghost, and the boss's exposed weak point |
| Hold | Swing or hang. Releasing keeps momentum |
| Tap on a friend | One quick pull towards you |
| Break | Either player at any time by pressing jump or dash, or automatically when stretched past 1.5 times its reach |
| After breaking | That friend cannot be attached again for 0.5 seconds, so nobody can be held against their will |

The pull never damages a friend and never pushes anyone faster than the capped speed.

## Arena

One wide room, slightly larger than one screen, with a solid floor, two small ledges and three hooks: left, centre and right. There are no pits, so a failed swing costs time rather than a life.

## The boss: working name "the Bell"

A heavy hanging shape as tall as four players. It slides along a rail in the ceiling and slams down. It has one Boss Part, its **Clapper**, hanging underneath. Plain shapes only.

| | Alone | Two players |
|---|---|---|
| Health | 60 | 80 |
| Clapper health, separate | 15 | 20 |

### Attacks

Every attack has a warning with both a shape change and a colour change, so colour is never the only signal.

| Attack | Warning | What happens | How to avoid it |
|---|---|---|---|
| **Slam** | Rises and shakes, 0.7 s | Drops on the target's position, then sends a low wave both ways | Move away, then jump the wave |
| **Sweep** | Tilts to one side, 0.6 s | Swings across the lower half of the room | Dash through it, or swing on a hook |
| **Toll** | Glows from inside, 0.9 s | Three expanding rings, each with a gap | Stand in the gap, or dash through |
| **Snare** (two players only) | A mark appears over one player, 1.0 s | That player is held for up to 4 s and then takes 2 damage | The friend pulls them free with the Tether, or hits the snare 3 times |

Rules:

- The same attack never comes three times in a row. (In the World: except a Toll at somebody in a doorway.)
- Snare never happens while either player is a Ghost, and never twice within 20 seconds.
- After each Slam the boss is stuck in the floor for 1.2 seconds. This is the main chance to attack.
- The attack target alternates between living players, so one player is not picked on.

### Breaking the Clapper

While it is attached, Toll can happen. When it breaks:

- Everyone sees a one-second pause in the fight and a clear change in the boss's shape.
- Toll is gone. Sweep becomes 20% faster. In the World there are [two exceptions](sandbox/bosses-and-their-weapons.md#10-the-attacks-of-steps-2-to-4-in-numbers): somebody in a doorway, and Very Hard. What that changes in the code stands there too.
- The inside of the boss is exposed as a **weak point** after each Slam.
- The rest of the Bell can still be hurt for normal damage at any time. It has no armour.

### One swing hurts the Clapper or the Bell (for the playtest build)

Written and merged (`3d432ac`), but not run yet: its tests wait until Unity may be used. Before this rule, one swing usually hurt both, so the Clapper broke by itself. Now breaking it is a choice.

**The rule:** the Bell and its Clapper count as one enemy. One swing hurts only one of them: the first it touches, or the Clapper if it touches both at the same moment. That choice holds for the whole swing.

While the Clapper is on, this means:

| Swing | Hurts the Clapper | Hurts the Bell |
|---|---|---|
| Forward, Bell stuck in the floor | Standing close, within about 2 units of its middle | From the tip of the blade, about 2 to 2.8 units away, or after a small hop |
| Up, Bell hanging | From under its middle | From under its edge |
| Down | Only low down, near the floor | From on top. Either one bounces you |

- **Opening hit:** as now. Hitting the hanging Clapper starts the fight at full health, and that swing hurts nothing else.
- **Breaking swing:** the swing that breaks the Clapper does not also hurt the Bell. After that only the Bell can be touched.
- **Light:** a swing gives at most 1 Light from the Bell and Clapper together. Doubled damage still gives 1. The Snare is a separate thing and works as now.
- **Weak point:** unchanged. While a friend holds it open, the other player's swing does 2 to the Bell and the holder's does 1. It opens only after the Clapper is gone, so the Clapper never takes double damage.
- **Who decides:** the attacker's PC picks which one was hit, flashes only that one and reports it. For each swing the Host accepts only the first of the two.

**Health stays at 60 and 80, and the Clapper at 15 and 20, for the playtest.** Change one thing, then time every win. These estimates come from a rough simulation that ignores falls and healing:

| Practised | Before | Clapper first | Clapper ignored |
|---|---|---|---|
| Two players | 75 s | 90 s | 110 s |
| Alone | 125 s | 155 s | 160 s |

A pair is still likely to finish under the 2 minute goal. Watch two side effects: less Light before the Clapper breaks, and a longer fight for a new player alone.

### Combo for two

After the Clapper breaks, one player can attach the Tether to the weak point and pull it open for 2 seconds. Hits from the **other** player do double damage during that time. Alone, the weak point opens by itself for 1 second after each Slam. It gives no bonus then, so a solo player loses nothing by ignoring it.

### Agreement between screens

The Host chooses every attack and sends its type, target and start time once. Each PC then plays the same timed pattern. Boss health, the Clapper, the snare and defeat change only on the Host.

## Falling and getting up

| Thing | Start value |
|---|---|
| Ghost movement | Floats slowly in any direction, cannot be hurt |
| Ghost help | One small shove that knocks away a ring or a Slam's wave, every 6 seconds. (It cannot loosen a snare: Snare never happens while anyone is a Ghost.) |
| Revive | A living friend stands next to the Ghost for 2.5 seconds, or 1.5 seconds while tethered. Being hit resets it |
| After revival | 2 health, and 2 seconds in which nothing can hurt them |
| Everyone down | Short fade, then players, health, Light and boss reset. Back in control within 3 seconds |
| Player leaves during the fight | Boss keeps its current health. If only a Ghost is left, the fight restarts |

## Helping through the Tether

- Holding heal while tethered to a friend gives them 3 Light over 0.8 seconds. The Host moves it in one step, so none is lost or created.
- Tapping pull on a Ghost brings it towards you, so it can be revived somewhere safer.

## What to watch when friends play

- Do they use the Tether without being told a second time?
- Do they laugh when it goes wrong, or get annoyed with each other?
- Does the snared player shout for help?
- After losing, how long before someone says "again"?
