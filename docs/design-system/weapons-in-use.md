# New weapons in use

Drawn by script. Art Director's verdict below. Nothing here has run in Unity.

At game size: [Cold Nose and The Other Boot](pictures/weapons-in-use-1.png) · [Camel Spit and Long Sting](pictures/weapons-in-use-2.png) · [Ten Drops, Pond on a Stick, Returned Post](pictures/weapons-in-use-3.png) · [Four players at once](pictures/weapons-in-use-busy.png)

[Sheet](art/first-world/weapons-in-use.png) · [Cuts](art/first-world/weapons-in-use.json) · [Drawings](tools/weapon-use-parts.mjs) · [Tool](tools/weapons-in-use.mjs)

![Four players use the new weapons at once, among a kick and two letters that hurt](pictures/weapons-in-use-busy.png)

## What each can do, and where its picture is

The states come from the code on `feat/uncle-weapons-2` and `merge/letters`, and from the weapons' sheets.

| Weapon | States in the rules | Picture |
|---|---|---|
| **Cold Nose** | Runs, leans back, bites, carries a thing, hauls and holds a small Mob, climbs a shaft, sits while its player is a Ghost, hides, comes on the thread | **New:** `nose-…`, 15 cuts. The baton is `hand-baton`, drawn before |
| **The Other Boot** | Kick four ways, or all round on a thread; a shadow that grows with 1 to 8 kicks; the sole falls | **New:** `hand-boot`, `other-boot-…` |
| **Camel Spit** | Glob, Slowed, in the eyes, Big Spark, its ice, spit without being asked | **New:** `hand-camel-spit-1` and `-2`, `spit-…` |
| **Long Sting** | A sweep of 120 degrees, stopped by walls; your mark and a friend's | **New:** `hand-long-sting`, `sting-…` |
| **Ten Drops** | A throw, up to 5 more on a thread, Big Spark, no Light | **New:** `hand-ten-drops` and `-bare`, `drop-…` |
| **Pond on a Stick** | Seven heads; the wheel rolls and leaves the stick empty | **New:** `hand-pond-stick` and `-empty`, `pond-…` |
| **Returned Post** | The letter thrown, the hit, the address | **New:** the bag, `post-card-…`, `post-stamp`. The address was there: `address-mark` and `address-friend` of the [Lost Postman](lost-postman.md). So was the letter that is batted back, `letter-back` |

The boot in [Night of Lost Things](pictures/night-twins.png) is the Mob, not this weapon. They are the same make on purpose. The Mob's kick is red; nothing of the player's is.

## How to put them together

160 px a Block, sRGB, BC7, clamp. `hingeX` and `hingeY` count from the cut's upper left corner. All look right.

- **`held`:** the hinge is the fist. **`ownLight`:** never dimmed. **`tint`:** white, and the game multiplies it with the player's colour, as with [the candle's flames](../sandbox/look/step-1/README.md). `drop-edge`, `drop-big-edge` and `post-card-edge-…` lie behind the cut of the same name.
- **Cold Nose:** hinge on the floor under its middle; `nose-come` and the two `nose-climb` have it in their middle. A run is `nose-run-1` to `-4`, one round for about 1.6 Blocks. `mouths` says for each cut where the thing in its mouth hangs, in Blocks from the hinge. To haul, turn it round and let it walk backwards. The two climbing cuts are for a shaft 1 Block wide, their hinge in its middle. All four paws lie flat on the right wall; turn the cut round for the left one. Going down is the same cuts in the other order.
- Draw **the kick** behind the wearer in every direction, even on the thread. Its hinge is the player's middle and its toe ends at 1.4 Blocks. Keep the red enemy kick above friendly shadows.
- **The shadow** is one end, a stretched middle and the same end turned round, from `Left` to `Right`, with a notch for each kick, 0.42 apart. A friend's is shown at half strength. It lies under danger. The pictures show all shadows at full strength.
- **The sole:** up to four kicks `other-boot-small`, then `other-boot-large`. Stretch it until it is as wide as `Left` to `Right`: 2 + 9/7 Blocks and 5 Blocks are the sizes as drawn. Its lowest edge is `HeightAt`. The shaft fades out above.
- **Camel Spit:** `spit-1` and `-2` in turn. The cone is seven `spit-ray`, 60/7 degrees apart, every other one upside down; cut each off where it meets a Block. `spit-stuck` hangs from the Mob's upper edge; over a large Mob make it larger. `spit-eyes` lies over the eyes while it is Misled. The ice is two ends and middles of half a Block.
- Start **Long Sting** at the weapon fist with the grip underneath the hand. Place the first joint 0.64 Blocks from the fist along the curve, then one link per half Block. Ease the offset from the fist back onto the original sweep over the first two Blocks. The belly lags up to 24 degrees over the first 40 degrees of the sweep. End `sting-tip` on the original 6-Block ray. If a wall stops it, leave the tip out and draw `sting-crack` small at `EndOf`.
- **Ten Drops:** `hand-ten-drops-bare` until the next throw may start. On a thread `drop` at half size circles the fist, one for each of `LitDrops`. Only their player sees them.
- **Pond on a Stick:** a head's hinge lies `pond.head` Blocks in front of the fist (0.6), that of the wheel `pond.wheel` (1.15). Then all end at 2.2 Blocks from the player's middle, and the plank at 3. The wheel is lit evenly, so it can be turned as it rolls. `pond-shining` needs the light of a lamp of 6 Blocks from the game.
- Hang **Returned Post** from the fist behind the wearer, with the envelopes showing beyond the coat. Three cards turn over in flight. `post-stamp` shows for a moment at a hit.

## Left out

| What | Why |
|---|---|
| **Turnip Grin** and **Wooden Head** on the Lantern Spirit | [Their own sheet](worn-costumes.md) |
| Sparks, dust and splashes at a hit | `Sparks.Of` and `low-note-dust` are there |
| A small Mob thrown up by Springy | It is the Mob that moves |
| Icons | [Sheets 2 and 3](bag-icons-2.md) |

## Decided

- **A drop is drawn 0.35 Blocks across.** A soft glow in the player's colour goes out to where it touches, 0.5 Blocks, and has no edge there.
- **Tallow's drops keep their pale rim.** Cream is Tallow's colour.
- **A Cold Nose does not show whose it is,** as no Helper does.

## Open for the play test with four

- Can four players tell their Cold Noses apart, and do they need to? A collar in the player's colour would need a second cut for each pose.

## Checks

`node docs/design-system/tools/weapons-in-use.mjs check` (about 40 s, no Unity) says whether sheet, list and pictures are up to date and whether anything is cut off. It measures what hits: the kick at 1.4 Blocks, both soles, the glob, a drop at 0.35 with its glow ending softly at 0.5, the cone at 5, the sting's last Block, the heads and the wheel. It keeps all paint at least 8 from the four danger colours in Bright, Dim, lamplight and one-third light, the tinted cuts in all four players' colours, and the outlines of whatever is in the hand, in the air, on the stick or over a Mob at least 25% apart, also from the first weapons.

The mask check compares the opaque face pixels of all four players against the same poses empty-handed, facing both ways. Picture 2 shows the start and middle of Long Sting on separate copies of Reed.

## Art Director's verdict before the assembly changes

**MEND the assembly. Keep the 64 cuts.** At 77 px per Block three attachments fail the [player-first rule](style.md). In order, change these in [the pictures](tools/weapons-in-use.mjs) and carry the same order into the game.

1. **The Other Boot, picture 1 and four players.** The middle speed stroke runs straight through both of Wick's eyes. Draw `other-boot-kick` behind its wearer in every direction. Keep the hinge at the player's middle and the toe at 1.4 Blocks. Keep the enemy's red kick above the friendly shadows.
2. **Returned Post, picture 3.** The bag strap crosses Tallow's forward eye. Keep the hinge on the fist and put the bag behind the wearer (`after: true` in `who`). Leave the envelopes showing beyond the coat. For both fixes, compare all four masks against the same pose empty-handed. All eye pixels must survive.
3. **Long Sting, picture 2 and four players.** The haft comes out of Reed's brow and floats over Tallow at the wall. Pass the fist returned by `who` to `whip` for `spots[0]` in place of `at(.45)`. Lay the first joint 0.64 Blocks from that fist along the curve. Draw the grip under the hand. Keep the tip on the original 6-Block ray, or end at the wall. Show the start and middle on separate copies of Reed, one haft per hand.

The four-player still keeps the pink letters and red arc visible through the friendly effects. In grey the turning cards have little tails and the hostile letters have square rims. Cold Nose's crouch, Camel Spit's trailing lobes, the bare Ten Drops stems and all seven Pond heads read in the Dim. The wheel and pond are closest at 25.4%, still clear by the bite out of the pond. Keep the quiet fills, dark joints and small pools of light. Ordinary paint cleared danger by at least 9.68. Four identical Helpers still need a play test before spending cuts on collars.

## Art Director's verdict after the changes

**PASS all three placements** (`dd70916d`). At 77 px per Block in the Dim I can see both of Wick's eyes through the kick and both of Tallow's above the bag. The envelopes still project past the coat. The check compared the four masks in both directions against the empty-handed poses.

Long Sting leaves Reed's lit fist at the start and through the bend. At the wall, Tallow still holds the short length and the small burst marks its end. In [the four-player view](pictures/weapons-in-use-busy.png) I can follow that line from grip to tip in grey without losing the enemy kick underneath. Keep the 0.64 Block first joint, the dark breaks along the links and the warning order. The 64 cuts still clear danger by at least 9.68.
