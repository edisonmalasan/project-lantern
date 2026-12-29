# Things that stand in the World

Drawn by script. Art Director's verdict below. Nothing here has run in Unity.

[At game size](pictures/world-things.png) · [Sheet](art/first-world/world-things.png) · [Cuts and places](art/first-world/world-things.json) · [Drawings](tools/world-thing-parts.mjs) · [Tool](tools/world-things.mjs)

![The boat, the apple tree, the empty plot, two signposts and the memory lamp beside the Lantern Spirits](pictures/world-things.png)

## What had a picture already

| Thing | Where |
|---|---|
| Practice dummy: still, struck | [`stands`](../sandbox/look/step-1/stands.json), `practice-dummy-1`, `-2` |
| Dinner bell: still, rung | `stands`, `dinner-bell-1`, `-2` |
| Lamp post: out, lit | `stands`, `lamp-post` and `lamp-post-light` over it |
| Built back walls of stone, brick and glass | [`ground-wall-stone`, `-brick`, `-glass`](../sandbox/look/step-1/README.md) ([picture](../sandbox/look/step-1/walls.png)) |

Not drawn again. The dummy, the bell and the lamp post stand at the right end of the picture to compare.

## What is new

160 px a Block, sRGB, BC7, clamp. Every hinge is on the floor, in the middle of the piece or of its post. `objects` in the list says where each cut stands: columns from the object's lowest left Spot. Draw all of them behind players.

| Object | In the rules | The picture |
|---|---|---|
| **Boat** | 5 × 3. A Platform on top, open below. No other state | Upside down on its own four oars, still in their rowlocks. The pale keel is the Platform: level over all 5 Blocks, at exactly 3. Between the inner oars 2.3 Blocks are free, 1.6 high |
| **Apple tree** | 1 × 7, nothing solid. The thread holds in its top Spot | The game's own hook hangs at `hook`, 6.5 above the foot, in a window in the crown. The limewashed trunk tells it from the oaks. The crown reaches 2.4 Blocks to each side and is only a picture |
| **Apple** | Four, 1 and 3 columns from the trunk. Each heals 10 | `apples` says where each hangs during the 0.4 s of the flight; then they lie on the grass. After the fight there are none. Pale gold and never red |
| **Empty plot** | 8 × 5, nothing solid. One object, and no state | `plot-footing` four times, every other one turned round, then the doorstep in column 1, the note in 2 and the chimney in 6, as [the plan](../sandbox/ticket-meadow.md) has them. Boots wait on the step and the kettle still hangs in the hearth. No smoke: nobody is at home |
| **Signpost** | 1 × 2, one at each border. It has no state and does not say which land it means | `signpost-whitewood` with a fir, snow and icicles; `signpost-dunes` with two hills, bleached, in sand. Both point left. Turn one round when its land lies to the right |
| **Memory lamp** | 1 × 1, always lit, 12 Blocks. It gives the Reel | Old Hush himself, as small as a lamp: crown, shut lids, crack and split lip. Where his Clapper hung there is a flame. `memory-lamp-light` lies over it and is never dimmed. `memory-lamp-reel` leans on its foot until this player has the Reel (`SavedCharacter.HasReel`), so each PC draws its own |

- **No letters.** The words of the note and the signs are the game's (`plot.note`, `sign.to_whitewood`, `sign.to_dunes`), for other languages.
- **"Taken"** has no picture for the plot: when the cottage comes back, the object goes.
- **The flare** of the memory lamp for waking Old Hush with lamp oil is not in the rules yet, so it is not drawn.
- **The boat and the tree inside Great-Uncle Gulp** are part of his own sheet ([plan](painted-bosses-and-traps.md)), which has other sizes: 4 × 1.5 and 3.5 × 4.5. These are the ones that lie outside.

## Decided by the Producer

- **The doorstep always stays on the left,** also where the piece of the Meadow was turned round.
- **The Reel on the memory lamp stays.** Each player sees their own, until they have it.
- **Which land a signpost means** is worked out from the land on its far side if the Guest's PC knows it. Otherwise the Host sends it. That is for whoever puts it into Unity, and holds for the words as well.

## Checks

`node docs/design-system/tools/world-things.mjs check` (about 20 s, no Unity) says whether sheet, list and picture are up to date, whether everything stands on the floor and nothing is cut off, whether the boat is level at 3 Blocks with room below, and whether the hook is where the rules have it with 0.4 Blocks of air round it. It keeps all paint at least 8 from the four danger colours in Bright, Dim, lamplight and one-third light (nearest: 10.03) and the outlines of the small things at least 25% apart (nearest: the two signposts, 28.9%).

The apple crown shares a single lower shadow. Only three upper-left sprays catch the two lightest greens, with three pale tips apiece. The leaf changes preserve the original silhouette and 0.46 Blocks of clearance around the hook.

## Art Director's verdict before the leaf change

**MEND the apple crown only.** In Bright and lamplight every clump gets its own spray of yellow leaves. The band across the fork catches my eye before the apples. Beside [the Meadow oak](pictures/meadow-together-day.png) it looks like a wreath. Use [the near oak's light](style.md) here too.

In `crown` in [the drawing](tools/world-thing-parts.mjs), keep the silhouette and join the lower clumps in one shadow. Coordinates below are in the 800 × 1240 tree cut, from the upper left.

1. Below y = 340, keep only the two dark greens. Carry the deepest green up through the bottom third of that mass. Keep the four fruit stalks and the apples as drawn.
2. Gather the two lighter greens into three sprays on the upper left, around (180, 300), (260, 125) and (340, 90). Limit the palest tips to three per spray, 10–14 px long at game size. Leave the right side in half light. Keep the hook at (400, 200) with at least 64 source px clear of leaves all round. Current clearance is 0.46 Blocks.

**Keep both signs.** Even facing the same way the low icicles and rounded snow cap differ from the sloping board and loose tail. In grey I can find the fir and the two dunes. Their 28.9% outline difference is sufficient. Keep the level 5-Block keel and the open passage between the oars. The abandoned boots, cold kettle and little Reel reward a closer look. The memory lamp's flame stays distinct from the older post light. Nearest paint to danger was 10.03. Repeat the check after the leaf change.

## Art Director's verdict after the leaf change

**PASS the apple crown** (`93594c06`). At 77 px per Block the three small sprays catch the light from the left. The dark mass over the fork gives all four pale apples a clean edge, even in one-third grey. In the Dim the hook is the first thing I see through the opening. The leaves clear its centre by 0.46 Blocks at the original height of 6.5 Blocks. The nearest paint to danger remains 10.03. Keep the rest of the sheet.

## Next for the Artist

**Field stone in moss, Long Meadow sheet 3.** Take the first job in [the painter's queue](../agents/later-slices.md#painters-queue--artist-follow-ups). A player sees this ground from the opening walk and exposes more with every dig. In [the current cut](art/meadow-cuts/stone-cuts.png) the stones are nearly all the same size and each has its own ring of moss. The spacing shows across a bank long before a player reaches the later forges.

Use the [existing painting direction](painted-meadow.md#2-field-stone-in-moss-repaint-of-meadow-sheet-3--seen-under-every-foot-from-minute-0). Make one opaque 1254 × 1254 px square. Keep the [94 px overlap](art/meadow-repaint-1/cut.mjs) on both axes for a 1160 × 1160 px repeat covering 16 × 16 Blocks. Group two to four angular slate faces together, roughly 30–90 px across at 77 px per Block. Let them share a dark underside. Put olive moss in the joints and leave the faces quiet.

Keep the old cut for comparison. Show a 3 × 3 repeat and the same bank before and after beside the existing turf, earth and roots in Bright, Dim and one-third grey. Check the joins, a single exposed Block, the walking edge and the usual minimum distance of 8 from danger after lighting.
