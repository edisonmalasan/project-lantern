# Bag icons, fifth sheet

The Lamplighter Armour, the rest of the Meadow's materials, what is worn from the City and the Meadow, and two materials of the Whitewood. Drawn by script, waiting for the Art Director.

![Sixteen icons in the bag, in colour, in grey and at 32 px](pictures/bag-icons-5.png)

[Sheet](art/first-world/bag-icons-5.png), two rows of eight 56 px cells with the drawing in the middle 44, as on [the fourth sheet](bag-icons-4.md) · [Cells](art/first-world/bag-icons-5.json) · [Tool](tools/bag-icons-5.mjs). Read the cells by name.

| From | Cells | Known by |
|---|---|---|
| [Lamplighter Armour](../sandbox/gear-and-growing.md#3-armour) | `lamplighter-cage`, `lamplighter-coat`, `lamplighter-boots` | One badge on all three, a flame on brass. The brow plate is bent. The coat's one sleeve is still up at the lamp. A pair of boots |
| [Crowcoat](../sandbox/meadow-mobs.md#crowcoat) | `patch-cloth`, `turnip-grin` | A torn piece with two patches. A turnip to tie on, with the mouth that the Turnip lantern lacks |
| [Chimney Mole](../sandbox/meadow-mobs.md#chimney-mole) | `velvet`, `dirty-fingernails` | Dark cloth over a nail, in shining folds. A glove with the Mole's claws, earth under them |
| [Dandelion Owlet](../sandbox/meadow-mobs.md#dandelion-owlet) | `dandelion-down`, `round-eyes` | Three [seeds](pictures/dandelion-owlet.png) in the air. Goggles with its down round the glasses |
| [Gulp](../sandbox/meadow-mobs.md#gulp) | `bouncing-boots` | One boot in the air, on a sole of jelly |
| [Hill Ram](../sandbox/meadow-mobs.md#hill-ram) | `hard-head` | A helmet of its stone with the [horn](pictures/hill-ram-moves.png) on |
| [Mobs of the City](../sandbox/mobs.md) | `felt-soles`, `second-knot`, `spare-fuse` | Two stitched soles. The Snipper's handle and a cord tied twice. A coil, its end up |
| [Mobs of the first lands](../sandbox/first-lands-mobs.md) | `fur`, `summer-gem` | A thick tail, pale at the end. A cut stone that gives off warmth |

`lamplighter-cage` is the brow plate: the cell has the name of its `ItemKind`, as all cells do, and no player reads it.

## Redraw and check

`node docs/design-system/tools/bag-icons-5.mjs` writes the sheet, the list and the picture. With `--check` it only compares:

| At 32 px, or in the bag | Must be | Is |
|---|---|---|
| Outlines of any two new icons | 25% apart | 25.1%, Hard Head and Patch cloth |
| A new icon and any of the 117 older ones | 20% apart | 22.3%, Hard Head and Felt |
| Distance to a danger colour (OKLab × 100) | 8 | 12.40, Summer gem to Snare |

Velvet, Fur and Hard Head were the weakest and were drawn again: the velvet was a skirt, the fur a caterpillar and the cap a pair of headphones. Weakest now are **Patch cloth**, whose patches run together at 32 px in grey, and **Second Knot**, whose small first knot is hard to see. After BC7 in Unity look again at the hairs of the down and round the goggles.

## What still has no icon

Compared on 2026-12-28 with [Item.cs](../../game/Assets/Lantern/Rules/Item.cs) on `next-playtest`, against every sheet: the [first 59](../sandbox/look/step-1/icons.json), the [painted 14](art/first-world/icons-painted.json), the [second](art/first-world/bag-icons-2.json), the [House's](art/first-world/house-icons.json), the [third](art/first-world/bag-icons-3.json), the [fourth](art/first-world/bag-icons-4.json) and this one. **19 of 141 things have no bag icon.**

| Group | Without an icon | Where they are described |
|---|---|---|
| Dunes materials (2) | Cactus, Saltwort | [Side lands, painted](painted-side-lands.md) |
| Worn, from the other lands (7) | One More Coat, Hold Your Breath, Thumb Skates, Bucket and Spade, Shopping List, Parasol Hat, Wooden Head | [Mobs of the first lands](../sandbox/first-lands-mobs.md) |
| Land Blocks (6) | Snow, Frozen soil, Ice, Sand, Raw sandstone, Cut sandstone | [Plain Blocks](plain-blocks.md), [side lands](painted-side-lands.md) |
| Back walls (4) | Stone, timber, brick, glass | [Swatches](art/first-world/step-2-ui.json) are there as `wall-stone` and so on. Only a cell under the Item's name is missing |

**Next set, in this order:** the seven worn things, Cactus and Saltwort, then the six land Blocks. That is 15. The four back walls need no new drawing, only their cells.

**No number in the Item table yet, and no icon:** Turnip, Cone, Shade and Cave lamp, Dripstone, Crystal, Leather, Gem and Good Pick Hand ([finds](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds)). The stall's two later goods have neither rules nor a name.
