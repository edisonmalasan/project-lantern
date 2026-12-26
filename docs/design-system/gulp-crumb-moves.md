# The painted Gulp and Crumb in motion

By the Artist, 2026-12-26. Not yet judged by the Art Director, and nothing here has run in Unity. No painting was changed: the parts are cut by script from [the repaints](painted-first-minutes.md).

**Films:** [the Gulp, 36 s](pictures/gulp-painted.mp4) and [Crumb, 25 s](pictures/crumb-painted.mp4). The name of each move stands below the picture. The plain stage, the grey player and Crumb's lamp and room are stand-ins.

![Each move of the Gulp](pictures/gulp-moves-painted.png)

![Each move of Crumb](pictures/crumb-moves-painted.png)

## What the game needs

| File | What it is |
|---|---|
| [gulp.png](art/gulp-crumb/gulp.png), [gulp.json](art/gulp-crumb/gulp.json) | 15 parts, 1024 × 712, in the form of the players' parts: box, hinge, 200 pixels for a Block |
| [crumb.png](art/gulp-crumb/crumb.png), [crumb.json](art/gulp-crumb/crumb.json) | 6 parts, 512 × 332, and in `rig` the places where they join |
| [moves.json](art/gulp-crumb/moves.json) | All keys, times, places and feel numbers of both. Blocks, seconds, degrees clockwise, for a figure that looks to the right |
| [motion.mjs](art/gulp-crumb/motion.mjs) | Where those numbers are written, and two small puppets that play them. To be carried over to C# |

Both sheets have sides that are multiples of 4, for BC7. A part is only moved, turned and sized, never slanted.

- **Between two keys:** 3t² − 2t³. A new move takes 0.05 s (Gulp) or 0.08 s (Crumb) to take over.
- **`share`:** the time of `air` and `leap` is the share of the flight, because a flight over a step takes longer (`Hop.Seconds`).
- **`stays`:** the last pose is held.

## The Gulp

Order, back to front: `glow`, `jelly`, `rim`, `pale`, eyes, what it ate, `under`. `glow`, `rim`, `pale` and `under` are white: the game gives the first two and the last the danger's red.

| Move | Seconds | When | From the rules |
|---|---|---|---|
| `calm` | 1.8, round | It is calm, or waits | |
| `air` | the flight | `MobAct.Hops`, `Flees` | `Hop.Seconds`, 0.5 on flat ground |
| `ground` | 0.3 | Between two hops | `HopShape.Ground` |
| `warning` | 0.6 | `Warns` | `Mob.Warning` |
| `leap` | the flight, 0.7 | `Strikes` | `LeapShape` |
| `rest` | 1.2 | `Rests` | `Mob.Rest` |
| `hurtAhead`, `hurtBehind`, `hurtAbove` | 0.4 | A hit that counts, by its side | |
| `blocked` | 0.25 | A hit on the guarded side | `GardenGate.Stops` |
| `held` | 0.5, round | On a thread, `OnWall`, `InJar`, `Along` | |
| `beaten` | 0.22 | Beaten. What it ate falls to the ground and stays | |

- **The warning** shows the whole edge in red, with a pale line inside it that beats, and the Gulp goes flat. So colour is not the only sign.
- **The leap** has no red on the way up. From the highest point on its underside is red with teeth, until it has landed: it hurts only then. I took the red of the Slam, because it comes from above.
- **Hits stay visible:** each makes it 10% lower and 6% wider for good.
- **What it ate** follows on a spring, half a beat late.
- **Eyes** (`eyes` in the data): each wanders by itself when calm, both go to the front when it is cross, they circle in the rest, and the shy one looks back.

| What it ate | What is special |
|---|---|
| Flower bed | Pollen when it is hit |
| Garden gate | Three pieces: `short`, `leaf`, `post`. The tall post with the heavy edge stands on the guarded side. In a turn the leaf shuts against it in 0.35 s, and the post stays until the rule has changed sides at 0.8 s. Then it goes over in 0.12 s and opens in 0.22 s. If the turn is cancelled it opens where it was. Beaten, the leaf swings on |
| Stone wall | The same moves; it leaps 3 Blocks and pushes 4 |
| Beehive | At each hit it shakes for 0.6 s, then a bee every 0.2 s |
| Lamp post | Shines 4 Blocks, and the light goes with it |
| Lost thing | Shy: only `air`, `ground`, `hurt…`, `held` and `beaten`, with the eyes `back` |

## Crumb

Order, back to front: `arm`, `shoeA`, `shoeB`, `body`, `head`, `bun`.

| Move | Seconds | When | From the rules |
|---|---|---|---|
| `stopped` | 4, round | Stopped, before the knocking begins | |
| `knock` | 4, round | Stopped. The hand meets the wall at 0, 0.3 and 0.6 s | [ticket-crumb.md](../sandbox/ticket-crumb.md) |
| `wake` | 0.9 | `BakerWoke`. The wood gets its light back | |
| `offerInPocket` | 0.5, stays | The cell beside Crumb's body is still solid. The arm hangs at 44° | |
| `offer` | 0.5, stays | That cell is free. The arm is level, the bun reaches 5 pixels past the edge of Crumb's Block | |
| `stand` | 2.4, round | Waiting, housed | |
| `talk` | 1.6, round | A line of Crumb's is shown | |
| `walk` | 0.25, round | A step to the side, also a diagonal one | `ResidentState.StepSeconds` |
| `climb` | 0.5, round | A step straight up: half a round for each | the same |
| `drop` | 0.25, stays | A step down | the same |
| `arrive` | 0.3 | The last step is done | |
| `turn` | 0.16 | Looks the other way; mirror the figure in the middle | |

- **The arm in the pocket:** −30° to 44°, never more. Outside it is free.
- **Shoes** go by the way Crumb has gone and not by the clock, so none slides while it stands on the ground.
- **No lantern.** `rig.hand` names the place in the resting hand, if a rule ever gives Crumb one.
- Stopped, only the head is darker (`darkWood` 0.5).

## Checked

`node tools/gulp-crumb.mjs check`, from this folder:

- The times above that come from a rule are read from the C# files and compared, and the reach of the lamp too.
- Put together at rest, Crumb and the gate are the paintings again, but for the gate's heavier edge.
- In the pocket Crumb stays within one Block: at most 37.0 pixels to the left and 38.0 to the right of 38.5, also while knocking.
- A shoe on the ground slides 0 Blocks.
- Every round closes. The edge glows only in the warning, the underside only on the way down.
- Nearest to a danger's colour: Gulp 11.3, Crumb 13.4. The limit is 8.

**Not checked:** how it looks in Unity, with several at once, and at 60 pictures a second.

## Which hand holds a player's thread?

For the Lead Programmer, who asked for nothing to be changed: nothing was. [thread-hand.mjs](tools/thread-hand.mjs) measures how much of the thread lies over the mask for 13 directions of the hook, in units of 50 to a Block.

![Four choices, for five directions of the hook](pictures/thread-hand.png)

| Choice | Worst, Wick | Worst, Reed |
|---|---|---|
| Today: the free hand, held out ahead | 42, whenever the hook is behind | 38 |
| The hand with the blade | 47, when the hook is above | 62 |
| The free arm points at the hook | 13 | 21 |
| **The same, and the thread is drawn behind the mask** | **0** | **0** |

**I recommend the last.** While a player holds on to something, turn the upper arm to 10° before the direction of the hook and the forearm to 8° past it, instead of the fixed 96° and 120°, and draw the thread before the mask. The thread then also begins on its way to the hook. A drawn-behind thread alone would not do: it would seem to end at the edge of the mask. *Lead Programmer decides.*

## Still to be painted

In this order, once images can be made again:

1. Crumb's stall (first in the list, decided).
2. The three bees of the hive: one bee, seen from the side, wings apart. In the film they are dots.
3. The Lucky Gulp with its wishing well: golden, 0.7 × 0.6 Blocks. The moves here fit it.

## Open questions

- **How does a Guest's PC know that the gate is turning?** `GardenGate` keeps the time to itself, and I found nobody else who reads it. The picture needs when the turn began, or that it was cancelled, and which side is guarded. *Lead Programmer.*
- **Which side was hit, and was it blocked?** The three `hurt…` and `blocked` need it on every PC. If it is not told, `hurtAhead` for all is good enough, but `blocked` must be told apart. *Lead Programmer.*
- **Is the Slam's red right for the leap?** *Art Director.*
- **Does the grass grow over what is left behind,** and how long does it lie there? [The look](../sandbox/creatures-meadow.md#gulp) says "a while". No move is made for it. *Art Director.*
