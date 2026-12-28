# House furniture

What Nobody Home gives, [ticket §8](../sandbox/ticket-nobody-home.md#8-what-it-gives). Drawn by script, waiting for the Art Director.

![Plain left, House right, at 77 px a Block](pictures/house-furniture.png)

[Sheet](art/first-world/house-furniture.png), 1024 × 512, 160 px a Block · [Cells and hinges](art/first-world/house-furniture.json), in the form `PictureSheet` reads · [Drawings](tools/house-parts.mjs)

## The six pieces

Every cell has the size and the foot of the plain one in [stands.json](../sandbox/look/step-1/stands.json), so a House piece goes into the same Spots without a number of its own.

| Piece | Cells | Known by |
|---|---|---|
| Door | `house-door-shut`, `house-door-open` | Straw over the lintel, bowed boards, a round window that looks sleepy. Shut, it fills its doorway from floor to lintel |
| Table | `house-table` | A haunch, a tail. The top is flat, at the plain table's height |
| Chair | `house-chair` | Two posts like ears. One has dropped |
| Bed | `house-bed` | The cottage's front as its head, the wallpaper's flowers, shut, on the quilt |
| Chest | `house-chest-1` shut, `-2` open, `-3` open and empty | A thatched lid. Its lock is where the plain one's is |
| Lamp | `house-lamp`, and over it `house-lamp-light` when lit | A cottage as a lantern, its window lit |

All six pieces have feet of roots, forged nails and the [same dark sign](verdict-house-and-lamps.md) reading **EMPTY**. At 77 px a Block the board measures about 35 × 12 px, with 6 px capitals. Both door views and all three chests keep the sign. Look for the tilted roll above the lock to tell a full chest in Dim. The bag icons carry no lettering.

`house-lamp-light` has its own light (`ownLight` in the list). It never falls on the straw.

A chest somebody made has no `chest-light`. If a House chest should ever be found, the plain light fits its gap.

## The eight bag icons

![In the bag, in colour, in grey and at 32 px](pictures/house-icons.png)

[Sheet](art/first-world/house-icons.png), two rows of four 56 px cells with the drawing in the middle 44, as on [the second sheet](bag-icons-2.md) · [Cells](art/first-world/house-icons.json) · `house-door`, `house-table`, `house-chair`, `house-bed`, `house-chest`, `house-lamp`, `house-nail`, `latchkey`

The House nail is one forged nail with a wisp of the roof tied round it. The Latchkey's bow is the front of a house with its window open. It says house and key, and nothing about going home or a bed: that comes in a later slice. The door's icon was drawn again on 2026-12-28: frame, round window and knob first, so that it reads as a door at 32 px. Its sign is left out there.

## Redraw and check

`node docs/design-system/tools/house-furniture.mjs` writes the sheet, the list and the picture. With `check` it only compares: cells and hinges against the plain ones, the 4 px grid and gaps, feet on the floor, nothing cut off, the table's height, and the distance to the four danger colours in full light, a third, lamplight and 132 mixtures of both.

`node docs/design-system/tools/house-icons.mjs` does the same for the icons, `--check` without writing: clear margins, no name used twice, every two outlines at least 25% apart at 32 px, and the distance to the danger colours on the bag's ground.

After BC7 in Unity look again at the signs' strings and the bars of the lamp's window, the thinnest lines here.
