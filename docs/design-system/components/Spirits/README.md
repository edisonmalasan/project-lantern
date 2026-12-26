The four Lantern Spirits. Each wears a dark metal mask with a living fire behind it.

| Name | Outline | Token |
|---|---|---|
| Wick | Round mask, wild fire with one high tongue | `wick` |
| Reed | Narrow mask with two points, one tall spire of fire | `reed` |
| Tallow | Wide mask cut like a cog, a ragged mane | `tallow` |
| Glim | Half a mask that runs out in a tip, fire streaming back | `glim` |

- All four have the same hit box: 0.8 by 0.8 units, with the feet on its lower edge. Mask and fire above it cannot be hit.
- The outline tells them apart first and the colour second. Check a new one as a black shape before colouring it.
- The height of the fire shows health and its lean shows speed. The eyes show what is happening. There is no mouth.
- The coat is five panels with clean hems, one joined dark behind and one light plane in front.
- Mask, shape of the fire and colour can be mixed freely: `flame` and `hue` in `Lantern.Mask.spirit`.
- The names are working names.
- **Call:** `Lantern.Spirit(element, { who, move, weapon })`.
