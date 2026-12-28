# Bag icons, second sheet

[Compare at 44 px, 32 px and 32 px in grey](pictures/bag-icons-2-compare.png) · [Sheet](art/first-world/bag-icons-2.png) · [Cell list](art/first-world/bag-icons-2.json)

The sheet has two rows of seven 56 × 56 cells. Each drawing sits in the middle 44 × 44 pixels with six clear pixels on each side. Read the cells by name. The order on the sheet has no bearing on saved item numbers.

| Source | New cells |
| --- | --- |
| [Paint, #95](../sandbox/ticket-paint.md) | `paint-pot`, `brush`, `paint-roller`, `scraper` |
| [Land weapons and their materials, #91](../sandbox/ticket-land-weapons.md) | `thigh-bone`, `camel-spit`, `cold-nose`, `conker`, `long-sting`, `chestnut` |
| [Great-Uncle Gulp, #74](../sandbox/uncle-weapons.md) | `pond-on-a-stick`, `stay-there`, `ten-drops`, `little-uncle` |

Icicle and Snow Roller stay on [the first sheet](art/first-world/icons-painted.json). The [paint swatches](art/first-world/step-2-ui.json) still supply the patterns. Cold Nose, Conker, Long Sting and Chestnut have [names](../sandbox/words-step-2.md) but no saved entries yet in [ItemKind](../../game/Assets/Lantern/Rules/Item.cs). This sheet stands alone until the game takes the new cells.

## Colour the pot

The sample shows Pond. Read `paint-pot.tint` from the cell list. Starting at the top left of the **56 px cell**, replace the colour of the 22 × 13 opaque pixels at (17, 26) with the chosen paint before scaling. The handle, rim and ink stay as drawn. The comparison shows the 15 paints in [paint number order](../sandbox/machines-and-building.md), first 1–12 and then 25–27.

## Check the drawings

Run `node docs/design-system/tools/bag-icons-2.mjs --check` from the project root. It reads the exported pixels, checks the margins and warning colours, compares the five weapon outlines at 32 px and checks every sample in the comparison. Omit `--check` on Windows to redraw the sheet, cell list and comparison.

At 32 px the loop and brass band separate Conker from Chestnut. Long Sting has an open hook. Camel Spit faces sideways and Cold Nose faces forward. Check these shapes and the paint colours again after BC7 compression in Unity.
