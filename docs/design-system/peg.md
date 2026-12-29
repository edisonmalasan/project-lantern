# Peg the carpenter

Drawn by script. Art Director's verdict below. Nothing here has run in Unity.

[At game size](pictures/peg.png) · [Sheet](art/first-world/peg.png) · [Cuts and poses](art/first-world/peg.json) · [Drawings](tools/peg-parts.mjs) · [Assembly](tools/peg-view.mjs) · [Ticket #99](../sandbox/ticket-peg.md) · [Screens](../sandbox/screens-two.md#peg-and-the-two-first-quests-step-2-ticket-2j)

![Peg in the cellar, on the way, at the lamp, at work, with the bun and in the room, beside Wick, Reed and Crumb](pictures/peg.png)

**Who Peg is.** A wooden figure, unpainted, so every joint shows: pins at the elbows, a hinge at the jaw, a face glued from two halves. The cap is a box. Peg was hanging a door when the clock stopped, and still holds one stile of it. That board is what Peg knocks on, and Peg carries it home.

## Where the rules win over the plan

| [The plan](painted-step-2-npcs.md#4-peg-99-residentkindpeg--2-2j-and-timber-furniture) or the order | [The rules](../sandbox/ticket-peg.md) | So |
|---|---|---|
| Peg knocks in a pocket 1 × 2, right behind the door | [The cellar](../sandbox/first-world-maker.md#pegs-cellar) is 10 × 6 inside, with five empty columns between the door and Peg. No wall is in reach | Peg knocks on the board. The whole stroke still fits into 1 × 2 |
| A fallen door | Two ordinary Timber Blocks that can be dug | No drawing of its own. In the picture they stand nearer to Peg than in the World |
| A mark on the empty doorway | The mark is there from the moment Peg moves in, with the door still hanging, until the Quest is done | It is drawn to fit round the shut door too |
| A door for Peg's room | Any `Door` does | The [ordinary one](../sandbox/look/step-1/stands.json), `door-shut` and `door-open` |
| Peg sits down | No rule knows sitting. Peg stands on one Spot of the room, wherever the Chair is | Peg sits on a small stool of their own, on that very Spot. It is only a picture: nobody can use, take or stand on it |
| A mallet to throw | No rule | It is a tool |

The pencil is left out, as [the Art Director asked](verdict-lost-postman.md#for-peg). The cap is darker than in the plan, because it ran together with the face in grey.

## From a snapshot to a picture

Put the root at `ResidentState.FeetAt(now)`. Mirror the assembled figure for left. The sheet is 512 × 512 at 160 px per Block, sRGB, BC7, bilinear, clamp, full rectangles. [PictureSheet](../../game/Assets/Lantern/Runtime/Figure/PictureSheet.cs) reads the rectangles and hinges; the other fields are for the animator.

| When | Poses |
|---|---|
| `Stopped` | `stopped`. Each knock is `raise`, then `knock`. The mallet meets the board at 0, 0.3 and 0.6 s of every 4 from second 240 of the World's clock: the beats of `ResidentListener`. Raise it in the 0.12 s before each |
| `PegWoke` | `wake` for 0.9 s, as Crumb's. The face gets its light back (`awake`) |
| `ToLamp`, `ToRoom` | `walk` and `pass` in turn, one of each for a step of 0.25 s. A step straight up: `climb` and `reach` in turn. A step down: `drop` |
| Peg's own way to the lamp | No move at all. Nobody sees Peg go; at the lamp Peg stands in `stand` from the first picture |
| `Waiting`, `Housed` | `stand` |
| A line of Peg's is shown | `talk` and `stand` in turn, 0.8 s each |
| Peg's shop is open on this PC | `lift` and `tap` in turn, a tap each 0.6 s. Peg is making a stool |
| `QuestDone` for the bun | `take` for 0.3 s, then `bun` until the 4 seconds are over. It works on the way, by the lamp and in the room |
| `Housed`, nobody within 3 Blocks for 10 s | `sit`, and now and then `look` for 1 s. Peg gets up at the first step or line, or when a player is within 3 Blocks. **These two numbers are mine**, for the picture alone |
| `Fallen`, `ReturnPending` | Draw nobody |

- **The board** is part of the poses until Peg has a room. In `Housed` leave it out: it has become the stool.
- **The bun** is held in both hands, close to the chest, with the head bent over it. Crumb holds it out at arm's length on one palm. A cold bun Peg never takes, so there is no cold one here.
- **`door-chalk-mark`**: its hinge is the middle of the marked door's floor. Draw it behind the players and over the door. It takes World light. Take it away with the Quest.
- `drop`, `reach` and `look` are on the sheet's list but not in the picture above.

## Putting the pieces together

Offsets are pixels of the sheet, right and down from the middle of the feet; angles are clockwise and absolute. For Unity an anchor's local offset is `(u - hingeX, hingeY - v) / 160`. `x` moves the whole figure, `up` lifts the body.

1. Turn the body by `lean` about its hinge, which lies 44 above the floor. `neck`, `near`, `far` and `loop` move with it.
2. An arm is `peg-upper` at the shoulder with the first angle, and `peg-fore` at its `elbow` with the second. The palm is at `hand`.
3. The mallet: `['far', angle]` puts its hinge in that hand. `loop` hangs it from the belt: `peg-loop` at `loop`, turned by −14, and the mallet's hinge 40 left of `loop` and 37 below. Three numbers are its place and angle.
4. Back to front: board, mallet and cords at the belt, far leg, near leg, far arm, body, a board on the shoulder (angle below −50), head, stool in the hand, near arm. The far arm holds the mallet from behind. With the bun the far arm and then the bun come after the head. Sitting: stool and far leg first, near leg after the body, far arm after the head.
5. Far arm and far leg get 0.8 of the light. The stopped head gets 0.62.
6. A stool in the hand is upside down and turns about its `seat`.

## Checked

`node docs/design-system/tools/peg.mjs check`, from the root. `make` draws everything anew, `picture` only the proof.

| | Must be | Is |
|---|---|---|
| Peg's outline and that of Crumb, the Postman or a Lantern Spirit, at 77 px per Block | 25% apart | 36.4%, Peg knocking and Crumb |
| The knock, to each side of the middle | under 38.5 px | 36 px |
| Air between the head of the mallet and the apron | 2 px | 2.6 px, waking |
| Distance to a danger colour (OKLab × 100), in full light, a third, lamplight, 66 and twice 132 mixed lights | 8 | 9.51 |

It also checks that the sheet, its list and the picture are up to date, that nothing is cut off, that all 17 poses stand on the floor and face both ways, that `knock` and `tap` meet what they hit, and that the raised mallet is well clear of it.

**Weakest:** the stool under the mallet, four small sticks at game size. And in the Dim without a lamp the shirt and the apron run together; the cap, the face and the mallet tell Peg there.

## Art Director's verdict

**PASS. Keep all 12 cuts.** At 77 px per Block the square cap, tapered wooden face and mallet identify Peg in the cellar, even in one-third grey. The nearest outline is still 36.4% away from Crumb's. The Postman's projecting peak and heavy bag give him a different balance. The unlit wood and broad shadow sit well beside [Crumb at the stall](pictures/meadow-together-day.png). The four Spirits keep the brightest eyes.

Keep the shirt and apron together in shadow. The smallest gap from mallet head to apron is 2.6 px, enough to see the tool lift. I read the upturned stool as a piece of joinery at the tap and recognise it when Peg sits down. That is enough for a shop gesture. The bun tells a better story than another facial expression could. Crumb offers it at full reach and Peg folds both arms round it.

The knock stays inside the 77 px opening with 2.5 px to spare on the tighter side. The chalk brackets survive over the door and round the empty space. Nearest ordinary paint to danger was 9.51 against the minimum of 8. In play, listen for all three knocks against the board.
