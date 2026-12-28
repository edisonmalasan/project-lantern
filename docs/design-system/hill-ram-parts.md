# The Hill Ram in the painted Meadow

[Game-size comparison](pictures/hill-ram-parts.png) · [One charge in motion](pictures/hill-ram-charge.png) · [Sheet](art/hill-ram/hill-ram.png) · [Cuts](art/hill-ram/hill-ram.json) · [Moves](art/hill-ram/hill-ram-motion.json)

The Hill Ram and Gulp share the [Long Meadow's daytime list](../../game/Assets/Lantern/Rules/MobLists.cs). The ram goes in [pass 2](unity-pictures.md#pass-2) with Gulp. No Mob appears in the first plain evening. These pictures have been checked outside Unity.

![The ten moves beside Wick, with the horn warning off and on in the same pose](pictures/hill-ram-parts.png)

## Which move to play

Read [MobState](../../game/Assets/Lantern/Rules/MobsThere.cs) on each PC. Start at `max(0, Host time − Since)`, including after a late arrival. Change at the next act, even halfway through a move. [Mob](../../game/Assets/Lantern/Rules/Mob.cs), [Temper](../../game/Assets/Lantern/Rules/Temper.cs), [MobAttack](../../game/Assets/Lantern/Rules/MobAttack.cs) and [Rush](../../game/Assets/Lantern/Rules/Rush.cs) own the times and hits.

| MobAct | Move | What the player sees |
|---|---|---|
| Goes (0) | `lies`, `stands`, `walks`, `trots` | A calm hillock, standing breath, a slow step at 0.9 Blocks/s or a trot at the rule speed of 3. Drive the gait by distance travelled. One cycle covers speed × seconds. |
| Stamps (8) | `stamps` | One second to back away. It looks up, lifts a forefoot and stamps. Both horns stay brown. A hit can cut this short. |
| Warns (1) | `warns` | For 0.7 s both horns shine. Two birds rise before the head drops. The front foot scrapes twice and the fringe lifts on the snort. |
| Strikes (2) | `rushes` | Loop the gallop with lit horns until the act changes. At 13 Blocks/s it can cover 10 Blocks. Stop immediately on interruption. The 0.27 s loop is a stride. |
| Rests (3) | `rests` or `stunned` | The red ends immediately. The oak rocks forward. Rest is 1.2 s after the full run, 2.4 after a wall or gap. Two rams meeting also go into rest through `Stun`. |
| MobHit event | `hurt` | Sods fall and the tree leans over 0.32 s. During an attack take only the sod motion from this reaction so the warning and head stay on time. |
| MobEnd.Beaten | `lies` | Reuse the folded hill for the end. Hide immediately for TakenAway or OutOfReach. |

**Two limits of what a Guest knows.** A still `Goes` carries no calm flag. Use `stands` if the PC cannot tell. `Rests` carries neither the cause nor the scheduled end. Use `rests` and hold its last key until the act changes if the PC cannot tell it was stunned. Never infer a hit, red interval or acorn drop from elapsed animation time. `WorldHost.ShakeOak` supplies the actual drops. The three hanging acorns are part of the picture.

The old trial lacked a distinct stamp and ordinary recovery. Both now use the existing pieces. Every ram act above has a picture. The daisy on sheet D is already open, so the proposed opening flower on defeat has no separate frame.

## Reading the files

- Load `PictureSheet.For("hill-ram")` and the separate `Drawn/hill-ram-motion` text. Use `layers[].name` directly inside the sheet. Only the World index adds `hill-ram-` to the names.
- One `SortingGroup` at −30. Draw each move's layers in order from back to front. Repeated names are separate draws. The origin is the ground under the middle of the 2.4 × 2 body, at `(X, Y − 1)`. The oak needs another 1.5 Blocks of room and hurts nobody. Keep the rules' box even when the lowered horn reaches past it.
- Each move has `name`, `seconds`, `loop`, `layers` and `keys`. Wrap time for loops, clamp otherwise. Interpolate the two neighbouring `pose` arrays linearly. Each layer takes three numbers in order, right and down in Blocks, then degrees clockwise. For Unity use `(right, −down)` with rotation `−turn` and local scale `(sx, sy)`. Mirror the whole group for left. The list already supplies the pivots.
- Hold `wings` and `warning` from the earlier key. For the two `bird-sits` layers, zero means perched. Otherwise use `wings[index]` for the first bird and `wings[3 − index]` for the second, where index is the key's wings value.
- Multiply the World's light by each layer's `light`. Apply [tint the part, keep the ink](painted.md#tint-the-part-keep-the-ink) to both draws of `warningPart` with the `danger` token. The [reference player](tools/hill-ram-view.mjs) reads these same files. The Unity motion reader and shader are still to be built.

## Rebuild and check

Run from the repository root.

```text
node docs/design-system/tools/hill-ram-parts.mjs
node docs/design-system/tools/hill-ram-check.mjs
node docs/design-system/tools/hill-ram-picture.mjs moving
node docs/design-system/tools/first-world.mjs list
node docs/design-system/tools/first-world.mjs check
```

The 1024 × 420 sheet at 160 pixels/Block uses the ten [repainted A and B cuts](art/hill-ram-repaint), the [trial's](test-hill-ram.md) four stone leg segments and seven oak and bird pieces from C and D, plus `wing`, `shelf` and `tip` from the [Meadow oak](art/meadow-repaint-1/oak-cuts.png). The older C and D cuts needed the same warm-colour correction as A and B. Their red-over-green-over-blue pixels move 42% toward equal-luminance grey when packing. The original paintings and trial sheet stay unchanged.

**Colour and size checks.** The ordinary sheet clears all four danger colours by 12.31 at source, 8.89 over the Art Director's 66 light combinations and 8.74 over 132 samples of the World's Bright and Dim lighting. The minimum is 8 in OKLab × 100. At 77 pixels/Block the ten sampled poses clear the World lighting check by 9.27. Comparing the warning on and off in 93 renders gave identical alpha and no change outside the visible horns. The moving PNG uses a reduced palette. Use the full-colour sheet for colour checks.

## Art Director verdict (2026-12-28)

**Verdict: ACCEPTED (`PASS`) — no repaint needed.** *(Disclosure: the Art Director directed the repainted source sheets A and B and their cuts in `art/hill-ram-repaint`; the Artist assembled this motion sheet, legs/oak/bird reuse from C/D and Meadow oak, rigging, and horn warning tint. Flagged for Producer review.)*

- **Decision 74 & Meadow cohesion:** At game size ([hill-ram-parts.png](pictures/hill-ram-parts.png)) and large ([hill-ram.png](art/hill-ram/hill-ram.png)), the mossy hillock fleece, carved stone head, gnarled root horns, bench and crown oak sit cleanly beside Wick and the finished painted Gulp in the same matte, dark-inked visual language, with a wholly original silhouette.
- **Horns, Stamp vs Charge & greyscale read:** Both horns hold crisp `#0b111b` outer outlines and spiral grooves inside full-strength Slam red with zero spill onto the grass fringe (`≥ 849` Slam pixels across 93 samples). `Stamp` (head up, brown/dark horns, perched birds) separates cleanly from `Warning` and `Rush` (head lowered, bright Slam horns, two birds bursting above the oak) in Bright, Dim lamplight and 1/3 greyscale. `Calm` reads naturally as a grassy mound before standing.
- **Minor detail accepted for Unity:** On the zoomed-in 160 px/Block sheet, the reused trial C/D stone legs and tiny bench have slightly heavier uniform outlines than the repainted A/B fleece and horn; at 77 px/Block game size under the overhanging moss shadow, that difference disappears cleanly and does not justify a repaint.
- **Automated check:** `node docs/design-system/tools/hill-ram-check.mjs` passes (`12.31` source, `8.89` 66-light, `8.74` 132-light, `9.27` game size, `9.53` ordinary at 77 px/Block; `0` spill). Final motion and lighting remain to be checked in Unity.
