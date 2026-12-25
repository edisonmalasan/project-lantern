# Paintings for the first minutes

The [five choices](audition-verdict.md#paint-these-five-next) follow the [opening minutes](../sandbox/first-two-hours.md). The [words for the paintings](first-minutes-words.txt) include the references and revisions. Only the chosen PNG of each goes into Git LFS. The [Hill Ram](test-hill-ram.md) and [Meadow](painted-meadow.md) set the light, ink and brushwork.

## How to read the measurements

The World sizes come from the [Mob](../sandbox/meadow-mobs.md#gulp) and [object](../../game/Assets/Lantern/Rules/ObjectType.cs) rules. A picture can reach beyond its box. The foot is the bottom centre. Draw sizes below are in Blocks. Measure from the top left of a sheet, right and down, with the far edge of a cut excluded. Use [cut and alone](tools/painted.mjs) with six pixels of air. The gap is the shortest clear distance between the edges of occupied pixels at alpha ≥ 0.1. Ignore loose flecks when counting pieces. Check the whole cut with [colours](tools/hill-ram.mjs) before any tint, including the example if present. At alpha ≥ 0.5 every pixel must be at least 8 from each danger colour in OKLab × 100.

The placement checks are stills outside Unity at 77 screen pixels per Block. Check movement, final light and warning shapes again in the game.

## 1. Ordinary Gulp

[Sheet, try 3](first-gulp-3.png) · [What it swallowed](../sandbox/creatures-meadow.md#gulp) · **Art Director review pending.**

**1.2 × 1 Blocks in the World. 400 sheet pixels per Block** on the empty jelly. Its painted width is 536 px or 1.34 Blocks. Keep the bottom centred on the Mob. In the still, stretch its height from 320 to 372 px (0.93 Blocks). Each occupied silhouette rises to 1.005–1.105 Blocks. Keep the extra width out of hit calculations.

The 1536 × 1024 sheet has ten pieces. The narrowest gap is 50 px between the eyes. The smallest outside margin is 34 px. Nearest is Snare at **10.53**, none within 8. The ten loose pixels go away with `alone`. The first snail was too orange. The second example had four post caps. The third has two continuous posts through the jelly.

Top left is the example only. Use the blank jelly at (662,57)–(1198,377) behind **one** garden piece. Give its empty middle 36% opacity, rising smoothly to full at the rim, and lay the garden over it. Do not tint or veil the garden. The separate eyes are at (1321,76)–(1426,179) and (1322,229)–(1428,332). Draw each 0.175 across. Their pupils look different ways.

| Piece | Cut in sheet pixels | Width × height in the still |
|---|---|---|
| Flower bed | (132,464)–(472,650) | 0.96 × 0.89 |
| Garden gate and snail | (573,433)–(934,650) | 0.98 × 0.96 |
| Stone wall | (1036,463)–(1424,650) | 1 × 0.90 |
| Beehive | (134,720)–(472,983) | 0.93 × 0.94 |
| Lamp post | (660,719)–(861,983) | 0.65 × 0.99 |
| Lost thing, a satchel | (1064,752)–(1352,984) | 0.86 × 0.94 |

In the right-facing still put the garden foot 0.115 above the jelly foot and 0.065 left of centre. The gate goes 0.012 right instead. Let the eyes float on the right. Put their bottom centres 0.409 and 0.542 right, 0.444 and 0.306 up. For the gate use (0.458, 0.31) and (0.562, 0.166) to leave the snail visible. Turn the guarded side with the game rule. All six objects break the top line in the still. The sign and loose flotsam are omitted at this size. The Artist still needs to separate the gate leaf for its swing and let the garden follow the hop half a beat late.
