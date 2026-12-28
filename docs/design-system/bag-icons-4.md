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

**Jelly** has a dark foot, one pale cut and a wobble stroke on each side. The two open curls and daisy distinguish **Moss wool** from Felt at 32 px in grey. After BC7 in Unity check the centres of the curls, the apple core and the moths.

## What still has no icon

The list is kept on the page of [the sixth sheet](bag-icons-6.md#what-still-has-no-icon).
