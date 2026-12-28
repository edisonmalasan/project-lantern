# Nobody Home's gifts

[Timber and House side by side](pictures/house-furniture.png) · [House sheet](art/first-world/house-furniture.png) · [Cuts and feet](art/first-world/house-furniture.json)

The left piece in each pair is the ordinary one. The right piece has the crooked ridge of the cottage and broad iron straps held by square nails. The chair and lamp carry the same little window as the open door. The quilt picks up the two leaves of the wallpaper. Compare the pairs at 77 pixels per Block in Bright, Dim with lamps and one-third grey.

## In the World

Choose the finish from `WorldObject.Thing`. Use the ordinary `ObjectKind` for the footprint, support and room checks. The [two doors left by the fight](../sandbox/ticket-nobody-home.md#8-what-it-gives) are ordinary doors. The House door is the crafted one.

| ItemKind | Spots | Picture in `house-furniture` |
|---|---|---|
| HouseDoor | 1 × 2 | `house-door-shut` seen edge on, `house-door-open` swung towards us |
| HouseTable | 2 × 1 | `house-table` |
| HouseChair | 1 × 1 | `house-chair` |
| HouseBed | 2 × 1 | `house-bed` |
| HouseChest | 1 × 1 | `house-chest-1` shut, `-2` open with goods, `-3` open and empty |
| HouseLamp | 1 × 1 | Always draw `house-lamp`. When lit, add `house-lamp-light` at the same foot, by its own light. |

Read the full rectangles and hinges from the top left, as for [stands](../sandbox/look/step-1/stands.json). Use 160 px per Block, sRGB, bilinear, clamp and BC7. Each cut includes four extra clear pixels per edge. Place its hinge at the middle of the supporting face, with the ordinary furniture on the objects layer. Only the lamp window has `ownLight`. The sheet stands alone until the game takes these rewards.

## Check the pictures

Run `node docs/design-system/tools/house-furniture.mjs check` from the root. Use `make` to draw and pack the sheet and remake the comparison. Use `picture` for the comparison alone.

The check reads the saved sheet, all ten rectangles and the comparison. It compares the nine solid outlines' bounds at half opacity with the ordinary pieces and checks the feet, chest front and lamp window. It also tests the two lighting sweeps (66 and 132 levels), the four warning colours and Wick in the saved picture. These are scripted proofs before Unity compression.
