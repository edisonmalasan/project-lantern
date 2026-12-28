# The lamps of the lands

Four lamps made from what the lands give, [finds, section 8](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds). Drawn by script, waiting for the Art Director.

![Each lamp out and lit beside the plain and the House lamp, at 77 px a Block and larger](pictures/land-lamps.png)

[Sheet](art/first-world/land-lamps.png), 480 × 368, 160 px a Block · [Cells and hinges](art/first-world/land-lamps.json), in the form `PictureSheet` reads · [Drawings](tools/land-lamp-parts.mjs)

Every cell has the size and the foot of the plain `lamp` in [stands.json](../sandbox/look/step-1/stands.json): one Spot, no number of its own.

| Lamp | Cells | Made of | Known by its outline |
|---|---|---|---|
| Turnip | `turnip-lamp`, `turnip-lamp-light` | Turnip lantern, Timber | A turnip hanging from an arm, open below |
| Cone | `cone-lamp`, `cone-lamp-light` | Fir cones, Ice | Scales that stand out, on a waist of ice. The second cone lies beside it |
| Shade | `shade-lamp`, `shade-lamp-light` | Long bone, Sacking, Bandage | A wide torn shade on a thin bone. One end of the bandage flies |
| Cave | `cave-lamp`, `cave-lamp-light` | Dripstone, Crystal | A dripping bowl with crystals round a candle |

The `-light` cells go over the lamp when it is lit. They have their own light (`ownLight` in the list), as warm as the plain lamp's.

**The turnip has no face.** Two holes in the dark are how a Mob outside your Light looks, and a mask belongs to a player. So a sprig of three leaves is cut into it.

## The bag icons

![Four icons beside the plain and the House lamp, in colour, in grey and at 32 px](pictures/land-lamp-icons.png)

[Sheet](art/first-world/land-lamp-icons.png), one row of four 56 px cells with the drawing in the middle 44, as on [the sixth sheet](bag-icons-6.md) · [Cells](art/first-world/land-lamp-icons.json) · `turnip-lamp`, `cone-lamp`, `shade-lamp`, `cave-lamp`

They are lit, with fewer and larger parts than in the World. The cone's icon leaves out the second cone, which looked like a clover leaf.

## Redraw and check

`node docs/design-system/tools/land-lamps.mjs` writes the sheet, the list and the picture; with `check` it only compares. `node docs/design-system/tools/land-lamp-icons.mjs` does the same for the icons, with `--check`.

| | Must be | Is |
|---|---|---|
| Outlines of the six lamps in the World, at 77 px a Block | 25% apart | 30.7%, Turnip and House |
| Distance of a lamp to a danger colour (OKLab × 100), in full light, a third and lamplight | 11 | 12.01, Shade to Snare |
| The same in 132 mixed lights | 8 | 10.49, Cone to Snare |
| Outlines of two of the four icons, at 32 px | 25% apart | 28.8%, Shade and Cone |
| One of them and any of the 152 older ones | 20% apart | 24.7%, Cave lamp and Paper lantern |
| Distance of an icon to a danger colour, in the bag | 8 | 12.10, Turnip lamp to Snare |

They also check the cells and feet against the plain lamp, the 4 px grid, that every lamp stands on the floor and that nothing is cut off.

Weakest is the **Cone lamp**: unlit, in grey and small, its scales run together, and its icon can look like a flower. The ice foot and the pointed top tell it.
