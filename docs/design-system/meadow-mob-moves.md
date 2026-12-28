# The Long Meadow at night

[MobLists](../../game/Assets/Lantern/Rules/MobLists.cs) puts these Mobs in the Long Meadow at night in [step 2](../sandbox/lands.md). They are stage 1 in [Mob](../../game/Assets/Lantern/Rules/Mob.cs). They join the painted Meadow in pass 2. Their pictures have only been tried outside Unity.

Use the [Hill Ram's layer and key format](hill-ram-parts.md#reading-the-files), at 160 pixels per Block. Use the sheet name for `PictureSheet.For` and load `Drawn/<sheet>-motion` separately. Mirror the whole group for left. Use the lower middle of the body for the origin, even in midair. The group sorts at −30. The movement of that point belongs to the Host. The examples below supply sample paths.

Start each act at `max(0, Host time − Since)` from [MobState](../../game/Assets/Lantern/Rules/MobsThere.cs). Clamp a finished move or wrap a loop until the next act. Switch immediately, even halfway through a key. Only Warns and Strikes carry a [warning](painted.md#tint-the-part-keep-the-ink). A hit, release, interruption or late arrival follows the actual act and time. Never infer damage from a drawn tip or an animation timer.

## Crowcoat

[Sheet](art/crowcoat/crowcoat.png) · [Cuts](art/crowcoat/crowcoat.json) · [Moves](art/crowcoat/crowcoat-motion.json) · [A cancelled warning followed by a completed swing](pictures/crowcoat-swing.png)

![The Crowcoat beside Wick, with a greyscale comparison and the same swing with the warning off and on](pictures/crowcoat-parts.png)

Use `crowcoat`, Mob 30, body 1 × 1.8, origin (X, Y − 0.9). [CoatMind](../../game/Assets/Lantern/Rules/CoatMind.cs) controls the stops and [Swing](../../game/Assets/Lantern/Rules/Swing.cs) locks the side when the warning begins.

| MobAct | Move | Timing and picture |
|---|---|---|
| Thing (9) | `thing` | Five tucked birds on the crossbar, no boots. Hold on the pole until it climbs down. Daybreak returns here immediately. |
| Goes (0) | `stands`, `walks` | Use the standing shuffle when stationary, including the third coat waiting its turn. Drive a walking cycle by 1.6 Blocks of travel, 0.32 s at 5 Blocks/s. Both boots are left boots. |
| Frozen (5) | `frozen` | One eye peeks out. Everything else holds still. Light cancels a warning immediately. A swing already in Danger can finish. Follow the Host's act. |
| Warns (1) | `warns` | 0.8 s. Rustling crows, lifted fork and Sweep on `hayfork` alone. Keep the warning even if the coat becomes third. |
| Strikes (2) | `strikes` | 0.2 s. The fork sweeps down through the two Blocks beyond the body's leading edge. Hold the original side through the swing. The rules cover that whole rectangle for the full interval. |
| Rests (3) | `rests` | 1.5 s. The fork goes dark immediately and the basket rocks back into place. |
| OnWall (10), InJar (24), Along (25) | `frozen` | Hold the unlit pose at the supplied position until release. The weapon supplies the restraint. |
| MobHit | `hurt` | Play the departing pair over the current pose for 0.5 s when a health threshold is crossed. Leave an ongoing attack on time. |
| MobEnd.Beaten | `beaten` | Over 1.4 s the empty coat falls, the basket rolls and the last bird leaves on foot with the turnip. Hide immediately for TakenAway or OutOfReach. |

Read optional `minHealth` on a layer **after** indexing the pose. Skip the draw if Health is lower. The proposed thresholds of 21 and 11 show five, three and one birds for the [three-hit read](../sandbox/creatures-meadow.md#crowcoat). They do not change the rules. A late arrival uses current Health directly.

**Parts and acts.** All eight painted cuts have a use. The flying and lantern-carrying birds belong to hit and defeat events. The painting has no separate pole or shut-eye bird. The ninth cut comes from the rake handle, and five lowered heads suggest sleep. The sleeve and eyes are fixed in their paintings, so the fork lifts from the shoulder and one bird peeks out when frozen. No Crowcoat act lacks a pose.

## Rebuild and check

Run from the repository root. The Hill Ram tools take the sheet name. Omitting it still builds the ram.

```text
node docs/design-system/tools/hill-ram-parts.mjs crowcoat
node docs/design-system/tools/hill-ram-check.mjs crowcoat
node docs/design-system/tools/hill-ram-picture.mjs crowcoat moving
node docs/design-system/tools/first-world.mjs list
node docs/design-system/tools/first-world.mjs check
```

The checks cover sheet bounds, padding, names, timings, loop seams, colour and signal coverage. At 77 px/Block the 132 Crowcoat comparisons preserve alpha, keep at least 176 Sweep pixels and change nothing outside the visible fork. Ordinary paint clears the minimum of 8 in OKLab × 100 by daylight and warm lamplight (10.15), across the World's Bright and Dim lights (9.93) and in sampled poses at game size (10.57 under World light). Use the stills for colour checks. The moving PNG uses a reduced palette.
