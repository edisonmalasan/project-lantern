# The painted Gulp and Crumb in motion

By the Artist, 2026-12-26. **Art Director verdict below (2026-12-26): PASS for Crumb; PASS for Gulp with two small data/part adjustments (`flatter` by lost-health share, and an ink + pale line on `under`).** Both are in, and so is the end of what lies there; checked again at `bef34705`: **PASS for both, without conditions.** Nothing here has run in Unity. No painting was changed: the parts are cut by script from [the repaints](painted-first-minutes.md).

**Films:** [the Gulp, 45 s](pictures/gulp-painted.mp4) and [Crumb, 25 s](pictures/crumb-painted.mp4). The name of each move stands below the picture. The plain stage, the grey player and Crumb's lamp and room are stand-ins.

![Each move of the Gulp](pictures/gulp-moves-painted.png)

![Each move of Crumb](pictures/crumb-moves-painted.png)

## What the game needs

| File | What it is |
|---|---|
| [gulp.png](art/gulp-crumb/gulp.png), [gulp.json](art/gulp-crumb/gulp.json) | 17 parts, 1024 × 704, in the form of the players' parts: box, hinge, 200 pixels for a Block. A hinge may lie outside its box |
| [crumb.png](art/gulp-crumb/crumb.png), [crumb.json](art/gulp-crumb/crumb.json) | 6 parts, 512 × 192, and in `rig` the places where they join |
| [moves.json](art/gulp-crumb/moves.json) | All keys, times, places and feel numbers of both. Blocks, seconds, degrees clockwise, for a figure that looks to the right |
| [motion.mjs](art/gulp-crumb/motion.mjs) | Where those numbers are written, and two small puppets that play them. To be carried over to C# |

Both sheets have sides that are multiples of 4, for BC7. A part is only moved, turned and sized, never slanted.

- **Between two keys:** 3t² − 2t³. A new move takes 0.05 s (Gulp) or 0.08 s (Crumb) to take over.
- **`share`:** the time of `air` and `leap` is the share of the flight, because a flight over a step takes longer (`Hop.Seconds`).
- **`stays`:** the last pose is held.

## The Gulp

Order, back to front: `glow`, `jelly`, `rim`, `pale`, eyes, what it ate, `underInk`, `under`, `underPale`. `glow`, `rim` and `under` are white and get the danger's red from the game. `pale` and `underPale` are the light lines in the red, `underInk` is the dark round it and keeps its own colour.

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
- **The leap** has no red on the way up. From the highest point on its underside is red with teeth, until it has landed: it hurts only then. It is the red of the Slam, because it comes from above. A dark outline and a pale line inside hold it [on bright grass, dark grass, snow and at night, and in grey](pictures/gulp-red-edge.png).
- **Hits stay visible:** it gets lower and wider for good with the share of its health that is lost, `1 - health / most`: at most 28% lower and 18% wider (`flatter`).
- **What it leaves behind** lies there for 6 s (`beatenHold`), then sinks 0.25 of a Block in 2 s (`beatenFade`) and is clear over the last 1.2 s. Draw nothing of it below the line of the ground. Meanwhile five blades of grass spring up over its foot, drawn by code on each PC. A lamp post's light is out after 1.5 s (`lampFade`).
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
- With all its health lost the Gulp would still be 0.72 of its height. The stone one after 4 hits is at 0.78, far above its own warning.
- What it leaves behind has no light after 1.5 s, lies still until 6 s and is gone at 8 s.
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

**I recommend the last.** While a player holds on to something, turn the upper arm to 10° before the direction of the hook and the forearm to 8° past it, instead of the fixed 96° and 120°, and draw the thread before the mask. The thread then also begins on its way to the hook. A drawn-behind thread alone would not do: it would seem to end at the edge of the mask. **Decided by the Lead Programmer: this one.** It gets a branch of its own.

**SwingOwn with the new arm** ([swing-own.mjs](tools/swing-own.mjs)). It is drawn from the drawings with the game's layers, not by the game's code.

![The scene, the same moment close by with both arms, and one whole swing](pictures/swing-own.png)

- **Only the arm has to change.** By the code the thread already lies behind the player: `ThreadLook` has order 4, the body with the mask 5, the fire -20. So no new layer is needed.
- **The arm in one line:** upper arm at the hook's direction less 10°, forearm at the direction plus 8°. The direction is seen from the shoulder, in the figure's own way of counting: 0 down, 90 ahead, 180 up, 270 behind. The other arm and all else stay as in `swing`.
- **How much of the thread the player hides,** in units of the drawing, worst of 13 directions, today and new: Wick 41 and 2, Reed 38 and 14, Glim 47 and 0, Tallow 54 and 11. 15 units are 0.12 of a Block. Reed's 14 are with the hook straight above, where the hand itself is behind the mask. `node docs/design-system/tools/swing-own.mjs check` counts it again.
- **Still to see in the running game:** how the arm goes over to the other side when the player turns round in a swing, and the arm on a thread that pulls a friend.
- The `game-swing-…` pictures still show the lamp heads. They need `dotnet` and wait.

## Lucky Gulp and the three bees

Painted on 2026-12-29. **For art review.** The earlier verdict below covers the original Gulp and Crumb. [Crumb’s stall](pictures/first-world-stall.png) has since passed separately.

![An ordinary Gulp beside Lucky Gulp, the old bee dot beside the new warning and three bees flying towards Wick in Bright, Dim, lamplight and grey](pictures/lucky-gulp-and-bees.png)

The first four rows are at 77 px per Block. The last strip shows the crank, the wing joints and the countdown at 200 px per Block. The old film above still uses dots.

[Painted cuts](art/lucky-gulp/lucky-gulp.png) · [PictureSheet list](art/lucky-gulp/lucky-gulp.json) · [Motion numbers](art/lucky-gulp/moves.json) · [Pose calculations](art/lucky-gulp/motion.mjs) · [Meadow rules](../sandbox/meadow-mobs.md)

The companion sheet has ten cuts at 200 px per Block. It measures 408 × 192 px with at least 4 px between rectangles. Hinges count from the upper left of each cut. Offsets in this companion file are in sheet pixels, right and down, with clockwise turns. Keep the original Gulp’s moves and two eye cuts.

### The wishing well

- **At rest** place the foot at `(MobState.X, MobState.Y − 0.3)`. Mirror the whole figure for left. The gold jelly measures 140 × 120 px at rest, or 0.7 × 0.6 Blocks. Its curled roof breaks the outline even in grey. Draw `gold`, `well`, `rope`, `pail`, then `eyeA` and `eyeB` at 63%. The well keeps its shape as the jelly narrows. The rope turns on the brass crank, 25 px left and 48 px above the well’s pivot. Its free end meets the top of the handle.
- **When it sees a player** `LuckyRun` goes from `Waits` to `Hops` for 12 s. Use `calm`, then the Gulp’s `air` over each actual `Hop.Seconds` (0.4 s on level ground), with `ground` compressed to 0.1 s. The pail hangs 25° back and turns once per flight. A hit swings it back another 68° at mid-recoil. Keep the hop clock running through the hit. Apply the usual lost-health flattening. Lucky Gulp has no attack or warning.
- **At each take-off** the Host may leave a coin, at most 24. Draw `coin` centred on each entry in `WorldGuest.Coins` until the Host removes it. A coin lasts at most 60 s. The animation never adds one.
- **When it escapes** clip the whole figure at the ground as it drops 140 sheet pixels over the 3 s of `Sinks`. It can still be struck. Remove it on `Gone`. The proof shows 1.15 s into the sink. **For the programmers** — `LuckyRun.Phase` is on the Host. I found no dedicated sink act or start time for it in `MobState`. The two PCs need a shared start before they can time that pose together.

### The hive

Only an ordinary Gulp carrying `Swallowed.Beehive` releases bees. One painted side view supplies all three. Draw `hind`, `bee`, `fore` at the centre given by `BeeState.At(when)`. The two hinges meet 4 px right and 9 px above the centre. The wings beat 11 times a second, the hindwing a little later. Turn the bee towards `To` from `From`, keeping the wings uppermost for leftward flight.

- **Waiting.** A surviving hit produces three entries in `WorldGuest.Bees`. At their common `From`, show one bee with a `sting` ring and a pale `tick` on the back for each still waiting. Count each group of three from the same hit separately. The hive shakes. Follow the supplied aim until launch. The number of dots falls as bees leave at 0.6, 0.8 and 1.0 s. Use `Flies` to change pictures even if the message comes late.
- **Flying.** Each released bee carries its own ring, without dots. Its direction is fixed at launch. It goes 8 Blocks per second for up to 8 Blocks and can sting only the player who struck the hive. Keep the Host’s bee numbers even if the Gulp dies. Remove each bee on `BeeOver`, including when a flame drives it off.
- **For review.** I used the [Sweep convention for straight shots](painted-step-2-npcs.md) for the ring and clock hand. The hand points along the flight. The dark edge, pale inner line and three counting dots remain visible in grey. The ring covers the 0.4-Block hurt diameter. Draw `sting` and `tick` at full strength above the bee and below players and standable tops. The bee takes World light. Tuck its wings to 68% inside the ring so the tips never break the outline.

### Checks

From the root, `node docs/design-system/tools/lucky-gulp.mjs make` cuts the two paintings and rebuilds the picture. `node docs/design-system/tools/lucky-gulp.mjs check` compares the saved sheet, list, motion data and picture bands, checks the timings against the rules, and tests the hinges, flight, wing clearance and ring all the way round.

The eight non-warning cuts have zero pale fringe on black. Their closest colour to a warning was the coin against Snare. The minimum OKLab distance × 100 was **11.27** unlit, **8.72** over 66 lamp mixes, and **8.29** in both the Meadow and City sweeps of 132 lights each. The lower limit is 8. These are script checks and stills. A moving view in Unity remains to be seen.

## Open questions

- **The gate, answered by the Lead Programmer, not built yet:** today no PC is told that it turns. Asked for: which side it guards, and the time it began to turn (0: it stands still; back to 0 with the same side: cancelled). For the picture, `turning` is the time now less that time, and `guards` the side.
- **Hits, answered by the Lead Programmer, not built yet:** today only whoever swung hears of a block, and nobody hears a side. Asked for: a message `MobHit` with left, right, above or below, and whether it was blocked. Left and right become `hurtAhead` or `hurtBehind` by where the Gulp looks; for a hit from below take `hurtAbove`. Its health and most health are known on every PC that knows the Gulp, so `flatter` works everywhere.
- **Is the Slam's red right for the leap?** *Decided below: yes, with an ink outline and thin pale inner line on `under`.*
- **Does the grass grow over what is left behind,** and how long does it lie there? [The look](../sandbox/creatures-meadow.md#gulp) says "a while". *Decided below: hold 6 s, sink and fade over 2 s with 3–5 procedural turf blades; no new sprite needed.*

## Art Director verdict (2026-12-26)

Judged on `art/gulp-crumb-moves` (`b2471158`) across both sheets ([gulp.png](art/gulp-crumb/gulp.png), [crumb.png](art/gulp-crumb/crumb.png)), both pose rows ([gulp-moves-painted.png](pictures/gulp-moves-painted.png), [crumb-moves-painted.png](pictures/crumb-moves-painted.png)) and both films ([gulp-painted.mp4](pictures/gulp-painted.mp4), [crumb-painted.mp4](pictures/crumb-painted.mp4)), including high-rate frame checks on the warning/leap, gate turn, cancelled turn, night lamp post and pocket knocks. **Not tested in Unity:** 60 Hz playback, multiple Gulps at once, real-time lighting and in-game collisions.

- **Crumb in motion — PASS.** All 12 moves read cleanly and match the rules. The 6-part `512 × 332` sheet is BC7-ready (multiples of 4) and clears Snare by 13.44 (0 pixels below 8). Inside the 1-Block pocket, knocks hit on `0, 0.3, 0.6 s` without clipping (`−30°` to `44°`, max 38.0 of 38.5 px), `offerInPocket` stays cleanly inside, and `offer` levels out only once the side opens. Dark unlit wood wakes smoothly into lit wood; walk steps show zero foot slide; `climb`, `drop`, `arrive`, `turn` (0.16 s) and mouthless `talk` (head + hand) all read at a glance.
- **Gulp in motion — PASS, subject to two small updates before C# export.** The 15-part `1024 × 712` sheet is BC7-ready and clears Snare by 11.29 (0 pixels below 8). All six swallowed objects stay unmistakable in every move and trail half a beat late on the spring. The three-part gate passes: the tall post's heavier outer edge marks the guarded side, rattles cleanly on `blocked`, holds the old side throughout the `0.8 s` turn while the leaf shuts, crosses only at `0.8 s`, and reopens cleanly on a cancelled turn; the beaten gate swings naturally on the grass. Eyes read clearly across calm, cross, dizzy rest, hurt, held and shy states, and the lamp post's 4-Block light moves cleanly at night.

### Decisions on the Artist's three questions

1. **Slam red with downward teeth on the leap underside:** **yes, keep it.** Keeping the way up completely clear of red and lighting the underside with Slam red and downward teeth only from the peak through landing matches [README.md](README.md#colours-and-what-they-mean) and [meadow-mobs.md](../sandbox/meadow-mobs.md#gulp). **One required polish on `under`:** add a thin dark `ink` outer outline around the teeth and a 1 px pale inner line along the red bar (matching `warning` and [README.md](README.md#red-pink-violet-and-orange-in-lands-and-creatures)) so the active hurt edge holds against bright meadow grass, snow and greyscale.
2. **Permanent hit flattening (`10% lower, 6% wider` per hit):** **too much on the 50-HP stone wall, and unsafe without a clamp.** At 4 hits (`0.60` height), the stone-wall Gulp at rest already approaches the `0.52` warning pancake and collapses to `0.28` during warning; many smaller hits or chip ticks can drive height to zero or negative. **Required change in `motion.mjs` / `moves.json`:** drive permanent flattening from the **share of health lost** (`lost = clamp(1 - health / maxHealth, 0, 1)`), capped at **28% lower and 18% wider** (`flat = 1 - 0.28 * lost`, `broad = 1 + 0.18 * lost`). Ordinary 30-HP Gulps after 2 hits sit at 19% lower / 12% wider (nearly unchanged); 50-HP stone-wall Gulps after 4 hits sit at 22% lower / 14% wider and never flatten into a warning lookalike or invert.
3. **Grass growing over what is left behind:** **hold for 6 seconds, then sink and grow over for 2 seconds** (8 s total from burst to gone; fade a beaten lamp post's light out over the first **1.5 s** so dead Gulps never act as lasting lamps). **Drawn by code/VFX on each PC, no new sprite frames needed:** sink the prop 0.25 Block clipped cleanly at the ground line, fade opacity over the last 1.2 s, and spring up 3–5 small procedural turf blades across its foot before settling back. Store `beatenHold: 6`, `beatenFade: 2`, `lampFade: 1.5` in `GULP.feel` / `moves.json`.

No full re-render of the 36 s film is needed after those two small updates — rerun `check` and update the `gulp.png` / `gulp-moves-painted.png` strip so the `under` edge and 4-hit stone-wall height are recorded cleanly.

*(On `thread-hand.png`: from an art standpoint, option 4 — pointing the free arm toward the hook with the thread drawn behind the mask, 0 overlap — is cleanest; leaving final choice to the Lead Programmer.)*
