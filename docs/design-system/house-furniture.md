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

All have feet of roots, forged nails and a small sign without a word: the item cards say *EMPTY*, and the game writes its own words. `house-lamp-light` has its own light (`ownLight` in the list). It never falls on the straw.

A chest somebody made has no `chest-light`. If a House chest should ever be found, the plain light fits its gap.

## Redraw and check

`node docs/design-system/tools/house-furniture.mjs` writes the sheet, the list and the picture. With `check` it only compares: cells and hinges against the plain ones, the 4 px grid and gaps, feet on the floor, nothing cut off, the table's height, and the distance to the four danger colours in full light, a third, lamplight and 132 mixtures of both.
