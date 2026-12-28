# Pictures for the six Step 3 traps

The Art Director passed the [Pin organ and Trip thread](tools/traps.mjs) on the first sheet and [all four later traps on review](verdict-traps-step3.md). The pictures use the [Step 3 rules](../sandbox/step-3-numbers.md) and the first sheet also follows [the sounds](../sounds/7-traps.wav). All six are drawn by script outside Unity.

![Both traps at true size](pictures/traps.png)

The first two traps are in [traps.png](art/first-world/traps.png) at 160 pixels a Block, with their list in [traps.json](art/first-world/traps.json) in the form `PictureSheet` reads.

## Pin organ

A little street organ whose pipes lie on their side. It faces right; for left it is mirrored. Its place is the middle of its foot, and the muzzles end at the edge of its Spot, where the pins begin.

**The warning is told five times, and only once by colour:**

1. The lid goes up on its bellows: the organ grows by a third.
2. The key turns, in five jerks.
3. Five tips come out of the pipes and say which way they will fly.
4. The key gets a dark edge and a pale line inside.
5. The key turns bright red.

In the dark, key and tips shine by themselves. The third row of the picture is without any colour.

| Seconds since it was set off | Body | Key |
|---|---|---|
| Before | `pin-organ-ready` | `pin-organ-key`, level |
| 0.00, 0.12, 0.24, 0.36, 0.48 | `pin-organ-warning-1` to `-5`, with `…-light` over it | `pin-organ-key-turns`. At each of these moments 72 degrees more, within 0.05 s: the five clicks of the sound |
| 0.60, 0.70, 0.80, 0.90, 1.00 | `pin-organ-fires-1` to `-5`: so many have left. `…-light` over the first four | Stands still, still bright, until 1.05 |
| Then, until it rests | `pin-organ-rests-0` | `pin-organ-key`, level |
| 0.15 s after the rest begins, then every 0.34 s | `pin-organ-rests-1` to `-4`: so many are back | The same |
| At the snap, 0.09 s before it is ready | `pin-organ-ready` | The same |

- **Where the key sits:** 0.16 to the left of the middle and 0.47 up. Mirrored with the organ.
- **A pin:** `pin`. Its 0,0 is the tip, so it goes exactly where `TrapSeen.PinAt` says. **It lies behind its own organ,** so that it comes out of the pipe, and over everything else but players.
- **How high each pin flies:** 0.78, 0.65, 0.52, 0.39 and 0.26 above the floor, the first pin highest. This is for the eye only. By the rules a pin hits the whole height of its Block, so each of these lies inside what hurts.
- **At rest,** `trap-glint` flashes on its key every 2 seconds, so that it is seen in the dark. As for the thread below: within 12.5 Blocks, with Good Eyes within 20.
- **While it waits its turn** (at most 12 move at once) it looks as at rest.

## Trip thread

Old twisted string between two little posts. **It is nothing like a player's thread:** thin, dull, knotted and dead straight, and it has no light of its own. A player's thread is thick, blue-white, and shines.

| Part | Where |
|---|---|
| `trip-thread-stake` | At both ends of a level thread, and at the lower end of an upright one. 0,0 is the eye, in the middle of its Spot; the foot stands on the floor |
| `trip-thread-nail` | At the upper end of an upright one |
| `trip-thread-line-1`, `-2` | One Block of string, from the middle of one Spot to the middle of the next. Take the two in turn. Upright: a quarter turn. So 1 to 16 pieces |
| `trip-thread-loose` | Hangs from both eyes for the second after somebody touched it. The string is gone then |
| `trap-glint` | A flash that runs along the thread from one end to the other, every 2 seconds, taking half a second. By its own light |

- **The glint shows** when the player is within 12.5 Blocks, with Good Eyes within 20.
- **Tied again:** in the last 0.15 s before it is ready the string grows back from both ends.
- The dot of dark red wax in each eye is the small warning colour that [every trap has](../sandbox/living-world.md#6-traps).

## Step 3

[Sheet](art/first-world/traps-step3.png) and [cuts](art/first-world/traps-step3.json), 160 px per Block. Use the full rectangles with their hinges from the top left, bilinear, BC7, no mipmaps. The four clear pixels inside each edge travel with the cut. Read by name as the packer can move a cut. The [drawing order and times](tools/trap-moves.mjs) use source pixels, right and down, degrees clockwise. Rotate the whole stack about the mount. Negative time means ready. The [rules](../sandbox/step-3-numbers.md) give the trigger, motion and hits.

Ordinary cuts take the light of the World. Draw `ownLight` cuts once at their own light. They already have their ink. Each ready stack gives a position for the old `trap-glint` on the first sheet. Show it there only on the two-second flash, within 12.5 Blocks (20 with Good Eyes). The dark red wax stays visible between flashes. The pictures catch that flash.

### 3C.3 Spring plate

[Floor and wall at game size](pictures/spring-plate.png). Mount at the middle of the supporting face. Up is zero degrees. The two latches open at 0 and 0.25 s as the tread sinks. Put the matching lit chevron on top. Both chevrons use pale steel (`#94abb3`) and dark ink to show the launch direction. The plate causes no damage, so it carries no danger colour.

At 0.50 s the chevron disappears and the spring reaches 1.4 Blocks. Take only bodies still touching then, even if the plate would reach somebody else on the way out. Up 8 or across 10, no hit. Compress the fired spring to half height over 0.25 s, then the returning spring over 0.75 s. Ready at 1.50 even on a miss.

### 3C.4 Hour weight

[Three ticks, release, fall, roll and stop](pictures/hour-weight.png). Mirror a 240 × 160 px quarter about the centre of the hanging drum. The iron fills all 3 × 2 Blocks, with the bevel inside the corner shoes. The shackle and lower link occupy the third row of the 3 × 3 mark. Repeat the upper link once per Block to the ceiling. At 0, 0.30 and 0.60 s pull the pin one notch, shaking the links and letting out 0.15 Block in all. Take up the slack from 0.72 to 0.88 s. Run the two pale lines from the lower corners to the landing, three Blocks apart.

Supply `x,y` as Block offsets of the body centre right and down from the hanging centre and `gap` in Blocks from its lower face to the floor. At 0.90 s leave the open shackle on the upper chain and follow that centre exactly, keeping the lit teeth. In the [test room](../sandbox/trap-test-worlds.md) the weight drops at 20. At release the centre is still at (0, 0) with 4 Blocks below. At 1.00 s it is at (0, 2) with 2 below.

On landing remove the lane, reflect the teeth across the top and light both sides. Turn the hand with signed travel at one radian per Block so the dial rolls without swinging the corners outside the body. The roll at 8 ends at a wall or after at most 20 Blocks. Remove every lit piece on that tick. The spent weight stays put.

### 3C.5 Steam valve

[Whistle, live jet and cooling wisp](pictures/steam-valve.png). Mount at the middle of the back face, one Block behind the mouth. Rotate the whole stack for a wall or ceiling. The picture shows the full reach sideways and three views of the wheel as the whistle builds.

At the whistle, draw the lane immediately. Turn the wheel 90° at each third of the 0.70 s warning. Lift the little side cap with the bell and grow the pale cone to one Block. For all three turns place the metal at local y = −160 px and the matching `-light` at −186 px before rotation. This keeps the pink inside the lane and the nozzle clear.

At 0.70 s replace the guides and cone with twelve half-Block repeats of the same jet frame, starting at the mouth (−160 px). Cycle 1, 2, 3 at 12 frames/s. Each rib moves a third of its spacing. The outer ink edges mark a single Block across. A first touch anywhere in the six cells during the live 1.50 s pushes 6 and gives Wet for 8 s.

At 2.20 s remove the entire jet and the lit mouth. Hold the wheel still as the cooling wisp fades for 4 s. Ready at 6.20 s.

### 3C.6 Popper mine

[The fuse, hit circle, burst and hole](pictures/popper-mine.png). Mount at floor centre. Draw the dome with its bolted flange and put the ready fuse on the collar. On contact, use the three shortening fuses with their matching lit spark and collar at 0, 0.30 and 0.60 s. As the dome swells twice, move the fuse and spark together with the collar.

Keep the warning circle fixed throughout the fuse. Its centre is the **centre of the fuse cell**, 80 source pixels above the floor. Draw the outer ink edge at 400 px (2.5 Blocks), the pale and Slam lines inside it and 24 inward ticks. Draw over the ground too. The hit includes the boundary, measured to the nearest point of a body. The separate 3 × 3 dig only removes natural Blocks of hardness 2 or less. In the picture that takes a single course out of the floor.

At 0.90 s remove the mine and **keep the full circle for the hit frame**, 192.5 px in radius at game size. Fan seven copies of `popper-mine-burst-1` around the centre. On the very next tick (55/60 s), clear the ring and replace the red burst with pale steel `popper-mine-burst-2`. Each cut lasts one frame at 60 Hz. This is one flash. Throw five chips and fade the smoke over 0.60 s. Nothing remains to pick up.

## Make them again

All four pictures use the shared [hands and blade](art/mask-art.js) and [coat colours](art/lantern-art.js). The proof script measures Wick against Snare after scaling and saving each picture.

**The Unity copies have the four tones too** (under `game/Assets/Lantern/Resources`). `build-parts.mjs all` and `build-hud.mjs` in [tools](tools) drew these 21 again. In the names below, `*` stands for each of `wick`, `reed`, `tallow` and `glim`.

| PNGs | What changed |
|---|---|
| `Figures/body-*-*.png` (16) | All share the guard on the blade. The four `body-*-wick` sheets also carry Wick's cloth, limbs and forearm. |
| `Figures/face-*-wick.png` (4) | The open, pinching and gripping hands share a sheet with the mask. |
| `Hud/lamp-wick.png` (1) | The lit portrait shows the edge of the cape. |

[Before and after beside Reed](pictures/wick-tones-unity.png), put together from the PNGs at 77 px per Block. Wick's nearest solid pixel to Snare is 12.36 on these sheets (was 9.04) and 12.24 at game size (was 9.95). Not yet seen in Unity.

`node docs/design-system/tools/traps-step3.mjs make` packs Step 3, checks it and draws the proofs. Use `picture` to read the saved sheet without writing it. The combined `traps.mjs check` compares every Step 3 cut and hinge with a fresh drawing. It checks the casting at game size, the release centre, the mine's hit frame, the nozzle clearance and both players in the four saved pictures. It also checks gutters and colours under full, third, lamp, 66 mixed and 132 World lights.

`node docs/design-system/tools/traps.mjs` draws the sheet, `… check` looks at every part, `… picture` makes the picture above. `check` says: every part is whole, and none that is no warning comes nearer than 11.9 to the colour of a danger. The limit is 8.

## Questions

None open. The glint stays at every 2 seconds until people have played it (Producer).
