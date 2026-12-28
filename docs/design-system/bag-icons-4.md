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
| [Hill Ram](../sandbox/meadow-mobs.md#hill-ram) | `moss-wool`, `root-horn`, `acorn` | Green locks with a daisy. Two roots twisted into a [horn](pictures/hill-ram-moves.png), one with a leaf. An acorn with its cap |

Boat, apple tree, jar, bells and mice have no picture in the game yet. They follow their descriptions and the [concept picture](../concepts/creatures/great-uncle-gulp.jpg); whoever draws them for the World should look here.

## Redraw and check

`node docs/design-system/tools/bag-icons-4.mjs` writes the sheet, the list and the picture. With `--check` it only compares:

| At 32 px, or in the bag | Must be | Is |
|---|---|---|
| Outlines of any two new icons | 25% apart | 25.3%, Moss wool and Honey |
| A new icon and any of the 101 older ones | 20% apart | 21.2%, Moss wool and Lampcap |
| Distance to a danger colour (OKLab × 100) | 8 | 11.63, Honey to Snare |

Moss wool and Root horn were the weakest and were drawn again: the wool looked like a cabbage, the horn like a shrimp. Weakest now is still **Moss wool**: at 32 px in grey it can pass for a leaf. The apple core and the moths are the smallest shapes; look at them again after BC7 in Unity.

## What still has no icon

Compared on 2026-12-28 with [Item.cs](../../game/Assets/Lantern/Rules/Item.cs) on `next-playtest`, against every sheet: the [first 59](../sandbox/look/step-1/icons.json), the [painted 14](art/first-world/icons-painted.json), the [second](art/first-world/bag-icons-2.json), the [House's](art/first-world/house-icons.json), the [third](art/first-world/bag-icons-3.json) and this one. **35 of 141 things have no bag icon.**

| Group | Without an icon | Where they are described |
|---|---|---|
| Meadow materials (2) | Patch cloth, Velvet | [Meadow Mobs](../sandbox/meadow-mobs.md) |
| | Dandelion down (1) | [Dandelion Owlet](../sandbox/meadow-mobs.md#dandelion-owlet) |
| Whitewood and Dunes materials (4) | Fur, Summer gem | [Mobs of the first lands](../sandbox/first-lands-mobs.md) |
| | Cactus, Saltwort | [Side lands, painted](painted-side-lands.md) |
| Worn, from Mobs of the City (3) | Felt Soles, Second Knot, Spare Fuse | [Mobs](../sandbox/mobs.md) |
| Worn, from the Meadow (5) | Bouncing Boots, Hard Head, Turnip Grin, Dirty Fingernails, Round Eyes | [Meadow Mobs](../sandbox/meadow-mobs.md) |
| Worn, from the other lands (7) | One More Coat, Hold Your Breath, Thumb Skates, Bucket and Spade, Shopping List, Parasol Hat, Wooden Head | [Mobs of the first lands](../sandbox/first-lands-mobs.md) |
| Lamplighter Armour (3) | Brow plate, coat, boots | [Armour](../sandbox/gear-and-growing.md#3-armour) |
| Land Blocks (6) | Snow, Frozen soil, Ice, Sand, Raw sandstone, Cut sandstone | [Plain Blocks](plain-blocks.md), [side lands](painted-side-lands.md) |
| Back walls (4) | Stone, timber, brick, glass | [Swatches](art/first-world/step-2-ui.json) are there as `wall-stone` and so on. Only a cell under the Item's name is missing |

**Next set, in this order:** the Lamplighter Armour (3), Patch cloth, Velvet and Dandelion down, the eight worn things of the City and the Meadow, then Fur and Summer gem. That is 16. The four back walls need no new drawing, only their cells.

**No number in the Item table yet, and no icon:** Turnip, Cone, Shade and Cave lamp, Dripstone, Crystal, Leather, Gem and Good Pick Hand ([finds](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds)). The stall's two later goods have neither rules nor a name.
