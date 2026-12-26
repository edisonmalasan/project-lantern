# Meadow soil: its edges and its turf

By the Artist, 2026-12-26. **Drawn by scripts, over the painted earth. Nothing here has run in Unity. Art Director: PASS.** With these two sheets Unity needs no script for the Meadow's ground.

![Soil by day and in the Dim](pictures/soil-and-turf.png)

| Sheet | What it is | Made by |
|---|---|---|
| [edge-soil.png](../sandbox/look/step-1/edge-soil.png) with [edge-soil-mask.png](../sandbox/look/step-1/edge-soil-mask.png) | The edge of the earth, like the eight other edge sheets: the same 52 pieces at the same places. It cuts [the painted earth](art/meadow-cuts/earth-cuts.png) | [edges.mjs](../sandbox/look/step-1/edges.mjs) `soil` |
| [turf.png](art/first-world/turf.png), its list [turf.json](art/first-world/turf.json) | 16 pieces of turf that lie over it, 80 pixels a Block | [turf.mjs](tools/turf.mjs) |

**How the ground goes together** is told for all kinds in [the edges](../sandbox/look/step-1/README.md#the-edges). Soil lies over rubble and silt and under all that is harder.

## The turf

Its pieces follow the quarters of the edge sheets. 0,0 is the middle of the Block, as there. **Turf is drawn after all edges,** in the layer `ground edge`, so behind the players.

| Upper quarter of the Block | Piece |
|---|---|
| Left, with ground beside it | `turf-tl-level-1` to `-4` |
| Left, with nothing beside it | `turf-tl-outer-1` to `-3`: a tuft curls over the side |
| Right | The same with `tr` |
| A slope that goes up to the left, or to the right | `turf-slope-bl`, `turf-slope-br`: one piece for the whole Block |

- **Which look:** by the place of the Block, never by chance, so that all PCs show the same.
- **How high:** 0.2 of a Block at most, on slopes 0.22. The rule allows 0.3. The line one walks on is the pale line in the middle.
- **Where, in one sentence:** turf lies on a Block of Meadow soil if the Spot above it holds no Block **and has no back wall** (`WallKind.None`).
- **Nothing else is needed:** the Block, the Spot above, and its back wall. The ground of a made World has a stone wall behind it, its top row too, and digging leaves that wall. So caves and dug holes stay bare, with the soil's own broken pale line. The Lead Programmer read this from the rules code; nobody has seen it on a screen.
- **Two places where a dug hole still gets turf:** where somebody hammered the back wall away, which is fine, and where the ground never had one. In [the feel World](../sandbox/first-playtest-world.md) that is all above `y = 50`, so the hill at `112..125`.

## Make them again

`node docs/sandbox/look/step-1/edges.mjs soil` and `node docs/design-system/tools/turf.mjs`. `turf.mjs check` looks whether every join is closed and how high the grass reaches. `turf.mjs picture` makes the picture above from the sheets alone and measures it: the nearest to the colour of a danger is 15.2, by lamplight. The limit is 8.

## Questions

None open. Whether turf grows where somebody dug: no, by the back wall (Lead Programmer).
