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

White hide and Sacking were the weakest and were drawn again: the hide looked like a beetle, the sacking like a jar. Weakest now is **Sacking**, which can pass for a scroll at 32 px in grey. After BC7 in Unity look again at the steam, the string of the ticket and the Long bone, the thinnest lines here.

## What still has no icon

Compared on 2026-12-28 with [Item.cs](../../game/Assets/Lantern/Rules/Item.cs) on `next-playtest`, `merge/night-whole` and `feat/boot-stall`, against every sheet: the [first 59](../sandbox/look/step-1/icons.json), the [painted 14](art/first-world/icons-painted.json), the [second](art/first-world/bag-icons-2.json), the [House's](art/first-world/house-icons.json) and this one. **51 of 141 things on `next-playtest` have no bag icon.** The eight of `merge/night-whole` all have one.

| Group | Without an icon | Where they are described |
|---|---|---|
| Meadow materials (8) | Jelly, Flower seed, Honey, Moss wool, Root horn, Acorn, Patch cloth, Velvet | [Meadow Mobs](../sandbox/meadow-mobs.md) |
| | Dandelion down (1) | [Dandelion Owlet](../sandbox/meadow-mobs.md#dandelion-owlet) |
| Whitewood and Dunes materials (4) | Fur, Summer gem | [Mobs of the first lands](../sandbox/first-lands-mobs.md) |
| | Cactus, Saltwort | [Side lands, painted](painted-side-lands.md) |
| Worn, from Mobs of the City (3) | Felt Soles, Second Knot, Spare Fuse | [Mobs](../sandbox/mobs.md) |
| Worn, from the Meadow (5) | Bouncing Boots, Hard Head, Turnip Grin, Dirty Fingernails, Round Eyes | [Meadow Mobs](../sandbox/meadow-mobs.md) |
| Worn, from the other lands (7) | One More Coat, Hold Your Breath, Thumb Skates, Bucket and Spade, Shopping List, Parasol Hat, Wooden Head | [Mobs of the first lands](../sandbox/first-lands-mobs.md) |
| Lamplighter Armour (3) | Brow plate, coat, boots | [Armour](../sandbox/gear-and-growing.md#3-armour) |
| Weapons (5) | Porch Light, Button Mice, Bell Pull, Sleepy Bells, Under Glass | [Weapons by step](../sandbox/weapons-by-step.md) |
| Great-Uncle Gulp's (4) | Soft Landing, Reel, Boat, Apple tree | [Boss fights](../sandbox/boss-fights.md#soft-landing-exactly), [words](../sandbox/words-step-2.md) |
| Potion (1) | Rest potion | [Crafting and home](../sandbox/crafting-and-home.md) |
| Land Blocks (6) | Snow, Frozen soil, Ice, Sand, Raw sandstone, Cut sandstone | [Plain Blocks](plain-blocks.md), [side lands](painted-side-lands.md) |
| Back walls (4) | Stone, timber, brick, glass | [Swatches](art/first-world/step-2-ui.json) are there as `wall-stone` and so on. Only a cell under the Item's name is missing |

**Next set, in this order:** the five weapons, the Rest potion, the Reel and the Lamplighter Armour, then the Meadow's materials. A player can hold all of these before most of the side lands.

**No number in the Item table yet, and no icon:** Turnip, Cone, Shade and Cave lamp, Dripstone, Crystal, Leather, Gem and Good Pick Hand ([finds](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds)). The stall's two later goods have neither rules nor a name.
