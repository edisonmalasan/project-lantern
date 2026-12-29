# Bag icons, third sheet

What a player meets first in step 2, and what the land weapons and lights are made of. Drawn by script, waiting for the Art Director.

![Sixteen icons in the bag, in colour, in grey and at 32 px](pictures/bag-icons-3.png)

[Sheet](art/first-world/bag-icons-3.png), two rows of eight 56 px cells with the drawing in the middle 44, as on [the second sheet](bag-icons-2.md) · [Cells](art/first-world/bag-icons-3.json) · [Tool](tools/bag-icons-3.mjs). Read the cells by name.

| From | Cells | Known by |
|---|---|---|
| [The Night of Lost Things](../sandbox/ticket-night-of-lost-things.md) | `claim-ticket` | A notched stub on a string, with two mittens that belong together |
| [The Other Boot](../sandbox/ticket-boot.md) | `other-boot` | Pale thick sole, one long loose lace |
| [Peg's bun](../sandbox/ticket-peg.md#6-the-bun) | `bun`, `cold-bun` | Warm: high, round, three wisps of steam. Cold: flat, fallen in, cracked, no steam |
| [The Lost Postman](../sandbox/ticket-postman.md) | `stamp`, `map-letter`, `returned-post` | A bitten edge and a lantern. A map standing out of its envelope. The Postman's bag with a letter in it |
| [Cold Nose](../sandbox/ticket-land-weapons.md#5-cold-nose) | `white-hide`, `claw` | Nine Breaths' nostrils down the back |
| [Long Sting](../sandbox/ticket-land-weapons.md#7-long-sting) | `bone`, `striped-skin` | Broken and hollow, where the Thigh Bone is whole. Cut like an awning |
| [The lands' lights](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds) | `turnip-lantern`, `fir-cone`, `long-bone`, `sacking`, `bandage` | The turnip has eyes and no mouth: *Turnip Grin* is a thing of its own |

The Conker's materials were drawn before (Chestnut, Brass bar, Thread wax). The other four land weapons are drops and have no recipe.

`other-boot` waits for `ItemKind.OtherBoot` (146) on `feat/boot-stall`.

## Redraw and check

`node docs/design-system/tools/bag-icons-3.mjs` writes the sheet, the list and the picture. With `--check` it only compares:

| At 32 px, or in the bag | Must be | Is |
|---|---|---|
| Outlines of any two new icons | 25% apart | 26.4%, Stamp and The Other Boot |
| Warm and cold bun, outline alone | 25% apart | 40.0% |
| A new icon and any of the 85 older ones | 20% apart | 20.3%, Stamp and House door |
| Distance to a danger colour (OKLab × 100) | 8 | 12.44, Bun to Snare |

The older icons get 20% because they come as near as 13% to each other (Stone and Button). Such pairs share a rough round or square and differ inside it.

Compare **Sacking** in grey with the [Shopping List](pictures/bag-icons-6.png). The folded corner and three deep tears in the wide fringe distinguish the cloth from the narrow scroll. At 32 px their outlines differ across 44.3% of the combined area. After BC7 in Unity look again at the fringe, the steam, the ticket string and the Long bone.

## What still has no icon

The list is kept on the page of [the sixth sheet](bag-icons-6.md#what-still-has-no-icon).
