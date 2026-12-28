# Nobody Home's gifts

[Timber and House side by side](pictures/house-furniture.png) · [House sheet](art/first-world/house-furniture.png) · [Cuts and feet](art/first-world/house-furniture.json)

The left piece in each pair is the ordinary one. The right piece has the crooked ridge of the cottage and broad iron straps held by square nails. The chair and lamp carry the same little window as the open door. The quilt picks up the two leaves of the wallpaper. Compare the pairs at 77 pixels per Block in Bright, Dim with lamps and one-third grey.

## In the World

Every House piece has an **EMPTY** sign, as on its [item card](../sandbox/words-step-2.md). Even the chest with goods keeps it. Read the raised lid and the goods inside to tell the two open chests apart.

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

## In the bag

[Compare at 44 px, 32 px and 32 px in grey](pictures/house-icons.png) · [Icon sheet](art/first-world/house-icons.png) · [Cell list](art/first-world/house-icons.json)

Read by name as for [the second bag sheet](bag-icons-2.md). Each of the eight 56 × 56 cells holds a 44 × 44 drawing with six clear pixels on each side. The smaller drawings keep the arched windows, straps and square nails. The lettering stays on the World pieces. The nail shows its square head and nicked shank. The Latchkey is a worn brass key with an open bow and two teeth. Its [first-win card](../sandbox/words-step-2.md) promises no travel.

| ItemKind | Saved number | Cell |
|---|---|---|
| HouseNail | 154 | `house-nail` |
| Latchkey | 155 | `latchkey` |
| HouseDoor | 156 | `house-door` |
| HouseTable | 157 | `house-table` |
| HouseChair | 158 | `house-chair` |
| HouseBed | 159 | `house-bed` |
| HouseChest | 160 | `house-chest` |
| HouseLamp | 161 | `house-lamp` |

## Check the pictures

Run both from the root. Use `make` in place of `check` to draw and pack the sheet and remake the comparison. Use `picture` for the comparison alone.

```powershell
node docs/design-system/tools/house-furniture.mjs check
node docs/design-system/tools/house-icons.mjs check
```

Both checks read the saved pixels, cell lists and comparisons. They test the packing, clear margins and distance to the four warning colours at full light, one third, lamplight and the two lighting sweeps (66 and 132 levels). These are scripted proofs before Unity compression.

The furniture check compares the nine solid outlines' bounds at half opacity with the ordinary pieces and checks the feet, chest front, lamp window and Wick. The bag check looks for duplicate names on the other three sheets, compares all eight silhouettes at 32 px and checks the 30 samples in the picture. The closest pair is the lamp and door. Their outlines differ across 29.7% of their combined area.
