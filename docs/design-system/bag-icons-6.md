# Bag icons, sixth sheet

What was still missing: two plants of the Dunes, the worn things of the side lands, their six Blocks and the four back walls. Drawn by script, waiting for the Art Director.

![Nineteen icons in the bag, in colour, in grey and at 32 px](pictures/bag-icons-6.png)

[Sheet](art/first-world/bag-icons-6.png), three rows of 56 px cells with the drawing in the middle 44, as on [the fifth sheet](bag-icons-5.md); the last five places are empty · [Cells](art/first-world/bag-icons-6.json) · [Tool](tools/bag-icons-6.mjs). Read the cells by name.

| From | Cells | Known by |
|---|---|---|
| [Dunes, painted](painted-side-lands.md) | `cactus`, `saltwort` | As in [the World](pictures/dunes-plants.png): ribs, dark spines and the pale flower, cut off below. A low fan of leaves with salt on them |
| [Whitewood](../sandbox/first-lands-mobs.md) | `one-more-coat` | A hood of fur over three hems, one below the other |
| | `hold-your-breath` | A scarf, and one small cloud that got out |
| | `thumb-skates` | Two small skates with broad blades and a strap each |
| [Dunes](../sandbox/first-lands-mobs.md) | `bucket-and-spade` | A sandcastle on it, sand in it |
| | `shopping-list` | Three small pictures, one ticked |
| | `parasol-hat` | The stripes of the Kind Shade's wing, with a cord for the chin |
| | `wooden-head` | A camel of wood with a tired eye. The jaw hangs loose |
| Blocks | `snow`, `frozen-soil`, `ice`, `sand`, `sandstone`, `cut-sandstone` | A loose piece of the ground, as Stone, Silt and Meadow soil have it. The colours are those of [the painted lands](painted-side-lands.md) |
| [Back walls](pictures/step-2-ui.png) | `stone-wall`, `timber-wall`, `brick-wall`, `glass-wall` | The swatches of the build strip, made smaller by the tool and not drawn again |

**Block or back wall:** a loose piece goes in front, a framed square goes behind. The square is the same picture as in the build strip.

## Redraw and check

`node docs/design-system/tools/bag-icons-6.mjs` writes the sheet, the list and the picture. With `--check` it only compares. If a swatch changes in [step-2-ui](art/first-world/step-2-ui.json), run it again.

| At 32 px, or in the bag | Must be | Is |
|---|---|---|
| Outlines of any two new icons | 25% apart | 27.5%, One More Coat and Saltwort |
| A new icon and any of the 133 older ones | 20% apart | 20.3%, One More Coat and Rest potion |
| Two back walls, in grey | 10% apart | 10.1%, Brick and Timber |
| A back wall and what is nearly as square, in grey | 10% apart | 13.7%, Timber wall and Button |
| Distance to a danger colour (OKLab × 100) | 8 | 11.28, Brick wall to Snare |

The walls have a rule of their own because all four are the same square: their outlines cannot differ, so the picture in the frame must. The number is the mean difference in grey over the whole place, 100% being black against white.

Raw sandstone, Snow and Wooden Head were the weakest and were drawn again: the stone looked like planks, the snow like a rain cloud and the camel like a horse. Thumb Skates were drawn again on 2026-12-29 with broad blades, because the thin ones ran together at 32 px in grey. Weakest now is **Parasol Hat**, which is an umbrella until one sees the cord. After BC7 in Unity look again at the cactus's spines.

## What still has no icon

**Nothing that is in the Item table.** Compared on 2026-12-28 with [Item.cs](../../game/Assets/Lantern/Rules/Item.cs): all 141 things on `next-playtest` have one, and all 150 on `merge/boot` and `merge/peg-door`. The sheets are the [first 59](../sandbox/look/step-1/icons.json), the [painted 14](art/first-world/icons-painted.json), the [second](art/first-world/bag-icons-2.json), the [House's](art/first-world/house-icons.json), the [third](art/first-world/bag-icons-3.json), the [fourth](art/first-world/bag-icons-4.json), the [fifth](art/first-world/bag-icons-5.json) and this one. Where two have the same cell, the later one counts.

**No number in the Item table yet, and no icon:** Dripstone, Crystal, Leather, Gem and Good Pick Hand ([finds](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds)). The four lamps of the lands have [a sheet of their own](land-lamps.md). The stall's two later goods have neither rules nor a name.
