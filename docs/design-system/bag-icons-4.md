# Bag icons, fourth sheet

The Rest potion, five weapons, what Great-Uncle Gulp and Old Hush give, and the first materials of the Meadow. Drawn by script, waiting for the Art Director.

![Sixteen icons in the bag, in colour, in grey and at 32 px](pictures/bag-icons-4.png)

[Sheet](art/first-world/bag-icons-4.png), two rows of eight 56 px cells with the drawing in the middle 44, as on [the third sheet](bag-icons-3.md) · [Cells](art/first-world/bag-icons-4.json) · [Tool](tools/bag-icons-4.mjs). Read the cells by name.

| From | Cells | Known by |
|---|---|---|
| [Crafting and home](../sandbox/crafting-and-home.md) | `rest-potion` | The flask and the mark of the [Brewing Shelf](../sandbox/look/step-3/potions.mjs). Pale green, so that it is no danger |
| [Weapons by step](../sandbox/weapons-by-step.md) | `porch-light` | The [Moth Lamp's](../sandbox/look/step-1/mobs-52.png) fringed shade, with two of its paper moths |
| | `button-mice` | Three heads out of the Button Thief's sack |
| | `bell-pull` | A tassel on a pale cord, from a brass plate |
| | `sleepy-bells` | Three under the ceiling, eyes shut |
| | `under-glass` | A jar that a cross little Gulp lifts off its board |
| [Great-Uncle Gulp](../sandbox/boss-fights.md#soft-landing-exactly) | `soft-landing` | A flat green cushion with its pale line. The arrow says that it throws you up |
| | `boat` | Grey-green, pale edge, one oar |
| | `apple-tree` | Crooked, with the fork that the thread takes. Its apples are gone, so one core lies beside it |
| [Old Hush](../sandbox/world.md#the-reel-step-2) | `reel` | A brass spool, its pale thread running off |
| [Gulp](../sandbox/meadow-mobs.md#gulp) | `jelly`, `flower-seed`, `honey` | A lump that wobbles and has no eyes. A striped seed with its daisy. A dripping piece of comb |
| [Hill Ram](../sandbox/meadow-mobs.md#hill-ram) | `moss-wool`, `root-horn`, `acorn` | A green tuft, all curls, with a daisy. Two roots twisted into a [horn](pictures/hill-ram-moves.png), one with a leaf. An acorn with its cap |

Boat, apple tree, jar, bells and mice have no picture in the game yet. They follow their descriptions and the [concept picture](../concepts/creatures/great-uncle-gulp.jpg); whoever draws them for the World should look here.

## Redraw and check

`node docs/design-system/tools/bag-icons-4.mjs` writes the sheet, the list and the picture. With `--check` it only compares:

| At 32 px, or in the bag | Must be | Is |
|---|---|---|
| Outlines of any two new icons | 25% apart | 31.2%, Jelly and Button Mice |
| A new icon and any of the 101 older ones | 20% apart | 21.8%, Moss wool and Felt |
| Distance to a danger colour (OKLab × 100) | 8 | 11.63, Honey to Snare |

Moss wool and Root horn were the weakest and were drawn again. Moss wool then passed for a leaf in grey, so it was drawn once more with the [fifth sheet](bag-icons-5.md): curls, no points. Weakest now is the **Apple tree**, whose core is tiny. The core and the moths are the smallest shapes; look at them again after BC7 in Unity.

## What still has no icon

The list is kept on the page of [the fifth sheet](bag-icons-5.md#what-still-has-no-icon).
