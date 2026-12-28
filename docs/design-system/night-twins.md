# Night of Lost Things

[At game size](pictures/night-twins.png) · [Sheet](art/first-world/night-twins.png) · [Cuts, pivots and anchors](art/first-world/night-twins.json) · [Art brief](painted-step-2-npcs.md) · [Rules for #98](../sandbox/ticket-night-of-lost-things.md)

## Placing a twin

Read the 1024 × 512 sheet at 160 px per Block, sRGB, BC7, bilinear, clamp, full rectangles. The list uses [PictureSheet](../../game/Assets/Lantern/Runtime/Figure/PictureSheet.cs) coordinates. Each hinge and anchor is in pixels from the top left **of its own cut**. For an anchor `[u,v]` the local offset in Unity is `(u - hingeX, hingeY - v) / 160`. Turn the offset with the picture. Draw facing right and mirror about the root for left.

A [NightTwin](../../game/Assets/Lantern/Rules/WorldNight.cs) has a 0.9 × 0.9 Block body, 144 × 144 source pixels inside the 160 square. Ground pieces meet the floor at their bottom-centre hinge `(80,152)`, placed at `(X,Y - 0.45)`. A standing centre is at floor row + 1.45. An open umbrella's centre is at floor row + 2.5. For a canopy pivot, place the cut so its local `(80,80)` coincides with the sent centre before the sway. On the floor its hook touches the same baseline as a boot.

## Calm

| LostThingKind | Cuts | Movement |
|---|---|---|
| 1 Glove | `glove-walk-1`, `glove-walk-2`, `glove-wait` | Alternate the two longest fingers each half Block at speed 3. Turn palm up to wait and rock gently on the cuff. |
| 2 Hat | `hat-walk`, `hat-hop` | Level brim at speed 2 or waiting. At speed 6 use the compressed tilt to launch each hop away from a nearby player. |
| 3 OddKey | `odd-key`, `odd-key-tag`, `odd-key-glint` | Roll end over end at speed 4. Place the tag's hinge at `bow` after turning the key about `roll`. Keep the tag upright. The small steel glint sits at `glint` when the local player aims a free thread. |
| 4 Boot | `boot-calm` | Rock forward on the pale tread with a short hop at speed 3. The loop hangs loose. |
| 5 Umbrella | `umbrella-open` | Float at speed 3. Rock the open canopy a few degrees either way about its centre. |

The [movement rules](../../game/Assets/Lantern/Rules/WorldNight.Pairs.cs) move a held, pulled or shoved twin horizontally. Take its centre from the snapshot. Hops, rolls and sway are visual. Stop them when held or waiting. The rules offer `ThreadEnd.OnLostThing` for all five. No separate automatic snag or speed-7 roll for the key appears in the merged rules.

After a carry or pull, while `WaitingUntil` is ahead of the Host clock, put `wait-glow` behind the feet at the floor directly below the twin. Its warm ivory has its own light. The twin looks round for up to 8 s. A shove can end this early. Clear the glow as soon as the wait ends. A floating umbrella keeps its height.

**Last eight seconds.** Only for a calm Boot or Umbrella, use `left = CrossAt - Host time`. While `CrossAt > 0` and `0 < left ≤ 8`, replace normal motion with a beat each second. Take the fraction of `8 - left` as the beat. Lift the flat boot 14 screen pixels at 77 px per Block over 0.2 s, stamp down in 0.1 s and spring from 80% height back to full in 0.2 s. Keep the loose lace. Snap the umbrella upright into `umbrella-shut-dart` with an untinted nose for the first 0.2 s, then open upright. Place the open hinge 23 source pixels above the sent centre. Keep the stitch upright and steady. A paused timer sends zero. Stop both gestures immediately and take the phase from the new deadline on resuming.

## Matching the pair

Read `NightTwin.Stitch` from the [Night snapshot](../../game/Assets/Lantern/Rules/WorldNight.cs). At the cut's `stitch` anchor place the centre of the matching 24 px cut. Use the tag's anchor for the key. Keep the badge upright through turns and mirrors, on top of the cloth, even on a cross mate. The backing spans 22 source pixels, just over 10 at play size.

| Stitch | Cut | Ivory thread |
|---|---|---|
| 0 | `stitch-0` | Cross |
| 1 | `stitch-1` | Button ring |
| 2 | `stitch-2` | Three running dots |
| 3 | `stitch-3` | Chevron |
| 4 | `stitch-4` | Double bar |

Use `PairId` to find the mate. [StepPairs](../../game/Assets/Lantern/Rules/WorldNight.Pairs.cs) can resolve a brought pair immediately on overlap, or after 0.5 s within 1 Block horizontally. Two untouched mates can simply pass. Only the Host knows `CloseSince` and every mover. A Guest can turn mates inward and pulse the stitches gently towards ivory when a carry or wait is visible in range. Let the snapshot remove them immediately on a match. The one-second bow belongs to the remaining free calm twins when the score reaches the goal.

## When one turns cross

Only a Boot or Umbrella can turn. Its 30 s can pause. Follow `Mood`, then draw the [Mob](../../game/Assets/Lantern/Rules/Mob.cs) with that `MobId` once, keeping the twin's mark. [StepCross](../../game/Assets/Lantern/Rules/WorldHost.CrossTwins.cs) gives it 2 s without a warning. Show the changed shape immediately. Both have 35 health and hit for 34.

| Act | CrossBoot (45) | CrossUmbrella (46) |
|---|---|---|
| Goes, Hops | Put `boot-cross` and `boot-sole-warn` at the same foot. Attach `boot-lace-taut` at `lace`. The toe is up and the lace sticks out. | Tilt `umbrella-cross-cone` forwards, narrow end first. It floats at speed 4. |
| Warns | For 0.6 s tint the toe and sole, show `boot-kick` behind them and place `boot-lace-glint` at the taut lace's `glint`. A pull on the Mob trips it straight into Rests. | For 0.7 s use `umbrella-shut-dart`, with `umbrella-nose-warn` attached at `nose`. Point its tip along the provisional aim. Pull the drawing back 0.2 Block, leaving the start of the warning in place. |
| Strikes | Hold the kick for 0.2 s, without the cyan glint. A hit can push 4 Blocks. | Snap to the sent line. Use `CrossUmbrella.At` at 12 Blocks/s for up to 9 Blocks. End the line at the received aim, even on a short dive. |
| Rests | Remove the warning and glint. Rock back on the heel for 1.4 s. | Remove the warning and drop tip first. Use `umbrella-stuck` with a trembling handle for the 1.2 s rest. A dive can end above the floor. Follow the sent descent. |
| TwinMood.Calmed | After defeat show `boot-calmed` lying flat for 2 s. | Show `umbrella-open` on the floor for 2 s. The Host then restores the floating height. |

**Warning layers.** Use [Tint the part, keep the ink](painted.md#tint-the-part-keep-the-ink) with Slam `#f3443b` on the sole and ferrule only in Warns and Strikes. Otherwise those cuts use ordinary light. The two area warnings already carry Slam and their own light. Keep the stitches above the body and independent of the tint. The cyan signal belongs only to the pullable lace during Warns.

- **Kick.** Align the hinge of `boot-kick` to the bottom middle of the Mob and mirror with its facing. The 320 × 160 painted area follows [CrossBoot.Kick](../../game/Assets/Lantern/Rules/CrossTwins.cs) exactly. Its transparent margin is outside the box.
- **Aiming.** For Warns, extend the bearing from `X,Y` through the first `AimX,Y` to the floor, plot boundary or range as in `CrossUmbrella.End`. Draw a pale, unfilled outline with spaced hollow arrows. Only the tip carries Slam. Remove the preview as soon as Warns ends, including on cancellation.
- **Dive.** The Host aims again at release. Only in Strikes, fill the lane from the sent `FromX,Y` to the new `AimX,Y` and repeat `umbrella-dive` along it about once a Block. Both outlines join the two axis-aligned 0.9 × 0.9 endpoint squares, including every swept corner. The [picture code](tools/night-twin-view.mjs) shows the target crossing from right to left. The solid lane still starts at release when the umbrella has travelled a quarter of the way.

`PictureSheet` reads the rectangles and hinges. The extra anchor pairs, `signal` and `ownLight` in the same list are for the view that assembles them. The picture demonstrates placement before game integration.

## Rebuild and check

From the root, run `node docs/design-system/tools/night-twins.mjs make` to redraw the sheet, list and picture. Use `picture` for the picture alone and `check` to compare without writing.

The check reads the saved pixels, names, hinges and anchors. It tests the grid, clear edges, half-opacity bounds, floor contact, bright fringes and distance from each danger colour. The light tests cover raw, one-third, lamp, the 66 mixtures and two 132-level sweeps. The City uses [Brightness.Of](../../game/Assets/Lantern/Rules/Brightness.cs), the current game light. The Meadow uses the [planned sky colours](../sandbox/lands-look.md) with the same lamp calculation. The comparison at 77 px per Block uses simple backgrounds to isolate those lights. Check again after BC7 in Unity.

The bottom strip shows all five stitches on each kind in Dim. The check also tests each anchor in both directions, shifts the five marks over 16 fractions of a screen pixel and compares their ivory shapes. For attacks it checks that the tint keeps the ink and coverage, that the heel meets the floor and that both warnings cover the areas defined in the rules.
