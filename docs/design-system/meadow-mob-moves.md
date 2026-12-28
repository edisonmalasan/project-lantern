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

## Dandelion Owlet

[Sheet](art/dandelion-owlet/dandelion-owlet.png) · [Cuts](art/dandelion-owlet/dandelion-owlet.json) · [Moves](art/dandelion-owlet/dandelion-owlet-motion.json) · [One swoop in motion](pictures/dandelion-owlet-swoop.png)

![The Owlet beside Wick, the seed loss and the same raised-wing pose without and with the warning](pictures/dandelion-owlet-parts.png)

Use `dandelion-owlet`, Mob 32, body 1 × 0.9, origin (X, Y − 0.45). [OwletMind.Act](../../game/Assets/Lantern/Rules/OwletMind.cs) chooses the act. [Swoop.Of](../../game/Assets/Lantern/Rules/Swoop.cs) supplies the path from the Host's start and aim. The leaves and flying seeds hurt nobody.

| MobAct | Move | Timing and picture |
|---|---|---|
| Sleeps (11) | `sleeps` | Shut eyes and folded leaves. Breathe every 2 s until sight or a hit wakes it. |
| Goes (0) | `circles` | A 0.36 s wingbeat. Follow the circle at 6 Blocks/s. The circle is 5 above the player, 4 to either side and 1 up and down. |
| Warns (1) | `warns` | Stop in the air for 0.7 s. The eyes widen and the wings rise, then sweep back. The root claws and the two eye rims take Slam. |
| Strikes (2) | `strikes`, `trail` | Loop the 0.26 s glide until the curve ends or hits a Block. Follow the aim set at the **end** of Warns, at 14 Blocks/s. Start a pair of seeds at the current World position every 0.12 s. Each pair drifts for 0.48 s from that point. |
| Rests (3) | `rests` or `bumped` | After a clear swoop, flutter for 1.5 s with feet 2 Blocks above the ground. After a collision, sit for 2.5 s with the puff intact. Both clear Slam immediately. |
| Bare (12) | `bare`, `shed` | A hit or gust during Warns cancels the dive. Start the 0.9 s shower at the loss position. The bare body falls and sits for the Host's 2.5 s rest, including descent. |
| Flees (4) | `flees` | Hurry away on foot, cycling every 0.28 s. The six seconds to regrow seeds start at **loss**, leaving 3.5 s on foot after an uninterrupted rest. Return to flight only on the new act. |
| OnWall (10), InJar (24), Along (25) | `sleeps` or `bare` | Hold the first key, with the bare body if it was seedless, until released. Follow the restraint's position. |
| MobHit | `hurt` | Two seeds drift for 0.3 s over the current act. Skip when bare, when the hit starts `shed`, or when beaten. |
| MobEnd.Beaten | `beaten` | Hide the bird. Scatter seeds for 1.6 s at its last position. Skip the puff if seedless. TakenAway and OutOfReach simply hide it. |

**Guest limits.** Rests carries no cause. Use `bumped` when the shared curve hit a Block, otherwise `rests` and hold the last key if necessary. Use the Host's position during descent. Late arrivals can miss a loss position or a trail. Skip already missed bursts. Never restart the six seconds locally.

**Eyes.** On layers marked `grows`, multiply both scales by the linearly interpolated `growth`. Apply the same ink-preserving signal to `warningPart` (claws) and `alsoWarns` (eye). The eye is a round cut of the painted near eye with its pale rim. The dark pupil stays dark. A small patch of the same cream fluff and a flattened eye close each lid in sleep.

**Parts and acts.** The painted `bud` is the one cut without a matching Mob act. Its 2 s sway is a landscape option only. A sleeping Mob still has a head and talons. The two seed cuts serve the trail, hit, loss and defeat. Every Owlet act has a pose. The painted head has no separate hour or bald-patch series. Only `OwletMind.HasSeeds` changes the body, with no hour-based combat state.

## Rebuild and check

Run from the repository root. The Hill Ram tools take the sheet name. Omitting it still builds the ram.

```text
node docs/design-system/tools/hill-ram-parts.mjs crowcoat
node docs/design-system/tools/hill-ram-check.mjs crowcoat
node docs/design-system/tools/hill-ram-picture.mjs crowcoat moving
node docs/design-system/tools/hill-ram-parts.mjs dandelion-owlet
node docs/design-system/tools/hill-ram-check.mjs dandelion-owlet
node docs/design-system/tools/hill-ram-picture.mjs dandelion-owlet moving
node docs/design-system/tools/first-world.mjs list
node docs/design-system/tools/first-world.mjs check
```

The checks cover sheet bounds, padding, names, timings, loop seams, colour and signal coverage. At 77 px/Block the 132 Crowcoat comparisons preserve alpha, keep at least 176 Sweep pixels and change nothing outside the visible fork. Ordinary paint clears the minimum of 8 in OKLab × 100 by daylight and warm lamplight (10.15), across the World's Bright and Dim lights (9.93) and in sampled poses at game size (10.57 under World light). Use the stills for colour checks. The moving PNG uses a reduced palette.

In 72 Owlet comparisons, at least 31 claw pixels reach Slam, both eye rims light up and the tint stays on the moving parts. The ordinary sheet clears 11.15 by day and lamplight and 11.62 across the World's Bright and Dim lights. Sampled poses clear 12.05 under World light. The two parachute seeds have naturally translucent cream filaments. The check allows pale edges only in the top half of those two cuts, rejects pink spill there and keeps the ordinary fringe test everywhere else.

## Art Director verdicts (2026-12-28)

*(Disclosure: the Art Director directed the source paintings and initial cuts for both Crowcoat and Dandelion Owlet; the Artist assembled both packed motion sheets, animations, and tint-preserving warnings. Flagged for Producer review.)*

### Crowcoat — ACCEPTED (`PASS`), no repaint needed

- **Decision 74 & Meadow cohesion:** At game size ([crowcoat-parts.png](pictures/crowcoat-parts.png)) and large ([crowcoat.png](art/crowcoat/crowcoat.png)), the ragged longcoat, woven basket hood with peeking eyes, rake, long hayfork and dark crows sit seamlessly beside Wick, Gulp and Hill Ram under [style.md](style.md) with an unmistakably original night silhouette.
- **Hayfork Sweep warning & pose clarity:** The entire hayfork (shaft, socket and three tines) lights up cleanly in Sweep pink while keeping every dark `#0b111b` outline untouched (`≥ 176` Sweep pixels across 132 comparisons, zero spill) and pops brightly in 1/3 greyscale before dropping dark on `Rest`. `On the pole` (`thing`, five crows perched across the crossbar, no boots) reads immediately as a scarecrow; `Frozen` (`Caught in the light`) locks the tools flat horizontal with zero Sweep pink; `Beaten` collapses the empty coat as the last crow leaves on foot with the turnip.
- **Minor details accepted for Unity:** (1) `Frozen` reuses the fixed-eye basket cut rather than a separate shut-eye lid, which reads fine in motion because the horizontal frozen crossbar and tucked crows carry the stopped state; (2) the perched dark crows sit close in value to the tattered dark coat in Dim light, which is acceptable because shoulder silhouettes and the escaping pair on each health hit (`hurt`) carry the 5 → 3 → 1 bird count without competing with players or the Sweep-pink fork.
- **Automated check:** `node docs/design-system/tools/hill-ram-check.mjs crowcoat` passes (`12.74` source, `10.15` 66-light, `9.93` 132-light, `10.57` game size, `10.52` ordinary at 77 px/Block; `0` spill).

### Dandelion Owlet — ACCEPTED (`PASS`), no repaint needed

- **Decision 74 & Meadow cohesion:** At game size ([dandelion-owlet-parts.png](pictures/dandelion-owlet-parts.png)) and large ([dandelion-owlet.png](art/dandelion-owlet/dandelion-owlet.png)), the fluffy seed-head puff, serrated dandelion-leaf wings, gnarled root claws, spotted bare head and drifting parachute seeds match the painted Meadow's matte brushwork and tapered `#0b111b` ink cleanly, with zero pink fringe on the translucent seed filaments against dark sky.
- **Claws + eye-rim Slam tint & state reads:** `Sleeping` (seamless shut-eye patch, drooped wings on grass), `Circling` (level open wings aloft), `Wings up` (`Warning`, tall upright V-wings, widened eyes, Slam-red claws and eye rims), `Swoop` (`Strike`, angled forward dive + drifting seed trail) and `Blown bare` (`shed` seed shower over the tiny spotted receptacle) all separate clearly by silhouette in Bright, Dim lamplight and 1/3 greyscale.
- **Minor details accepted for Unity:** (1) The Slam-red eye rim is thin (`1–2 px`) at 77 px/Block and the root claws are slender (`≥ 31` Slam pixels across 72 comparisons, zero spill), which is acceptable because the 0.7 s tall V-wing pause and bright red claws carry the swoop warning clearly without thickening the delicate root anatomy; (2) once the seed shower drifts off, `On foot` (`bare`) puts a small olive-green dome over Meadow grass, which is acceptable for a brief harmless fleeing state (`3.5 s`) because its crisp `#0b111b` outline, pale seed-scar dots and running motion keep it readable against the Dim horizon.
- **Automated check:** `node docs/design-system/tools/hill-ram-check.mjs dandelion-owlet` passes (`14.60` source, `11.15` 66-light, `11.62` 132-light, `12.05` game size, `11.39` ordinary at 77 px/Block; `0` spill). Final motion and lighting remain to be checked in Unity.
