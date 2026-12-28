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

## Rebuild and check

From the root, run `node docs/design-system/tools/night-twins.mjs make` to redraw the sheet, list and picture. Use `picture` for the picture alone and `check` to compare without writing.

The check reads the saved pixels, names, hinges and anchors. It tests the grid, clear edges, half-opacity bounds, floor contact, bright fringes and distance from each danger colour. The light tests cover raw, one-third, lamp, the 66 mixtures and two 132-level sweeps. The City uses [Brightness.Of](../../game/Assets/Lantern/Rules/Brightness.cs), the current game light. The Meadow uses the [planned sky colours](../sandbox/lands-look.md) with the same lamp calculation. The comparison at 77 px per Block uses simple backgrounds to isolate those lights. Check again after BC7 in Unity.
