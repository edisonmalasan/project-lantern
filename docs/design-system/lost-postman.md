# Lost Postman

[At game size](pictures/lost-postman.png) · [Sheet](art/first-world/lost-postman.png) · [Cuts and poses](art/first-world/lost-postman.json) · [Assembly](tools/postman-view.mjs) · [Ticket #96](../sandbox/ticket-postman.md) · [Screens](../sandbox/screens-two.md#the-lost-postman-step-2-ticket-2t)

## From a snapshot to a picture

The [Mob](../../game/Assets/Lantern/Rules/Mob.cs) is kind 7, 1 × 1.8 Blocks. Put his feet at `(X, Y - 0.9)` and mirror the assembled figure for left. His cap, bag and gestures can extend past his body. The wooden face takes World light. The little arched door on a letter matches the sign on the destination.

Read the 1024 × 512 sheet at 160 px per Block, sRGB, BC7, bilinear, clamp, full rectangles. [PictureSheet](../../game/Assets/Lantern/Runtime/Figure/PictureSheet.cs) reads the rectangles and hinges. The other fields are for the animator. The picture uses 77 px per Block. Each column shows a separate moment.

The throw and return use the rules in this art branch at `b510885f`. For delivery I checked the ticket against `LostLetter.cs` and `WorldHost.LostLetter.cs` on `feat/postman-night` at `923127ad`. The two address tags follow the screen plan. The sheet and poses live in docs until the game view takes them up.

## Throwing

| Act | Picture |
|---|---|
| Goes | At speed 4 alternate `step` and `pass` each half Block. He leans into the load, holding three letters. Turn with his facing even when backing away. |
| Warns | [StartThrow](../../game/Assets/Lantern/Rules/LostPostman.cs) begins at 9–11 Blocks. Show `warn` with the fan behind his ear for 0.6 s. Tint only `postman-fan-cards` with [Sweep, keeping the ink](painted.md#tint-the-part-keep-the-ink). Draw three `postman-needle` cues along the aim, starting 130 source pixels from his centre. Clear them when Warns ends. |
| Strikes | Snap to `release` with an empty hand. Use `LostPostman.Letters` once per throw from the sent `FromX,Y` and `AimX,Y`. The fan flies independently of his hand. |
| Rests | Use `rest` for the 1.6 s recovery. Bring the next sheaf out when he starts walking again. |

[MothFan](../../game/Assets/Lantern/Rules/MothFan.cs) numbers the shots 0, 1, 2 at −15°, 0°, +15° about the aim in World coordinates. Reverse the sign for a page with Y down. Each flies at 11 Blocks/s for up to 12 Blocks with a 0.4 Block body. Centre `letter-fly` on each flying shot. Keep the gaps open. The example aims 15° uphill and shows 3.2 Blocks of travel. On flat ground the bottom letter can land early.

On [PredictLetter](../../game/Assets/Lantern/Rules/WorldGuest.Postman.cs) respond to the local swing immediately. Reconcile by throw and shot on `LetterTurned`. For `Turned`, replace the pink rim with `letter-back` and put `letter-trail` behind it, the long stroke above the short one. It travels back towards the sender at 20 Blocks/s. For `Down` clear the shot. For `Refused` clear the prediction. Only the Host can put a letter on the ground.

## Delivery

- **Lies.** Rest `letter-ground` seal up at `(At.X + 0.5, At.Y)`. Keep the lifted flap still, as on the take screen. No flight trail. The time is 20 s, reach 2 Blocks. Show the prompt from `LetterToTake`.
- **Door.** While the letter lies or is carried, put `delivery-door` at `(Door.X + 1, Door.Y)` behind the actors. Centre `door-halo` at its `halo` anchor scaled 3.25 times. This temporary mark covers a 2 × 3 area 12–20 Blocks from the drop. It has no collision or opening animation.
- **Carried.** Put `letter-hand` at the carrier's free hand, seal out. Keep the weapon usable. If both hands are busy keep the seal by the cuff. Read `Carrier` and `Until` from the letter, including after a late join. The 45 s, seal and door can outlast him at dawn.
- **Follows (26).** Drop the fan at once. Play `lower` for 0.15 s, then alternate `follow` and `close` by distance at speed 8. The satchel drops, the hands clasp and a half-sized sealed letter appears above his cap. Settle in `wait` when stopped. The Host can also stop him short of a blocked path.
- **Stamping.** A visual beat while he stands within 2 Blocks of the carrier in Follows. Once every 2 s lift his foot and stamp for 0.25 s (`ready`), tap the stamp into his open palm for 0.15 s (`stamp`), then clasp his hands. Stop on movement, loss or delivery. There is no Postman ready act. The carrier delivers by overlapping the door, even when he is far behind.
- **Bows (27).** On delivery, if present, he takes off the cap (`doff`, first 0.3 s), bends low (`bow`, next 0.4 s) and holds until the Host removes him with `Thanked` after 1.5 s. For other removals simply take him out of the picture. On `Lost` remove the signs and follow his current act. Use `LetterEnded` for the outcome. A clock reaching zero or a missing Mob cannot tell it.

**Returned Post.** Put `address-mark` (pale, two strokes) or `address-friend` (dark, one) above the hit body, clear of the health bar and behind warnings. Show yours first, track each owner's 5 s separately and clear on expiry or removal. The cyan corner marks the address. Only the shot shows if it turns.

## Posing and checks

Offsets use source pixels from the upper left of each cut. For Unity the local offset of an anchor is `(u - hingeX, hingeY - v) / 160`. Angles in `poses` are clockwise on the page. Draw in this order.

1. Place two copies of `postman-leg` at the two `feet` pairs relative to the root. Turn the coat about `hip` by `lean`. Move its anchor points with it.
2. Offset the bag from `strap` by the first two `bag` values and rotate by the third. Stretch the 80 px strap between those points when lowered. Draw the open palm at `far` for a stamp, then the coat and head.
3. Place the cap at `cap` on the head, or at the `doff` offset from the hand. Mount clasped hands or the throwing arm at `shoulder`. Hold the cards or stamp at `hand` under the grip. Use the listed absolute angles so the stamp stays upright. For `peace` place the small envelope at (−19, −318) from the root at 55% scale.

Run `node docs/design-system/tools/lost-postman.mjs check` from the root. Use `make` to regenerate everything or `picture` for the proof alone. The check compares sheet pixels, JSON and four proof rows, verifies packing, edges, both facings, floor and stamp contact, the gaps between letters and Sweep coverage. Ordinary cuts clear the four danger colours in raw, one-third, lamp, 66-level and both 132-level City and Meadow tests. Check the compressed sheet and the timing in play when the view is ready.
