# Test: the Hill Ram, painted

Brief by the Art Director, 2026-12-25. **Not started: the Producer hands it over.** It tests [the way from painting to game](painted.md), so it may fail. What the ram is: [its sheet](../sandbox/creatures-meadow.md#hill-ram). How it fights: [its numbers](../sandbox/meadow-mobs.md#hill-ram).

**The question:** can a painted creature be taken apart, move, and still look like one painting?

## 1. The master

One picture, upright, at least 1024 x 1536 pixels, about 300 pixels for a Block. The text for the painter:

> A small hill that has stood up and turned out to be a ram. Seen exactly from the side, facing right, standing still on four legs. Whole figure, nothing cut off, much empty space round it.
> The body is a low, broad hillock of turf and earth, not an animal's back: uneven, long grass hanging over the sides. **At the rear, on the left, the turf is torn off and shows bare brown earth with broken roots and small stones.** This patch is large and easy to see.
> The head is low, a rough grey field stone with moss, a blunt stone muzzle. Long grass falls over it like a fringe; behind it, half hidden, one round calm pale yellow eye. No eyebrow, no angry look.
> One great horn at the near side, a thick snail of twisted old roots, hard and heavy, with three acorns hanging from it. The other horn is just seen behind it.
> Four short legs of stacked field stones tied with bark. A tail of a few long grass stalks.
> On the back grows a small old oak, bent by the wind to the left, with three separate clumps of leaves and bare branch between them, and a nest where the trunk forks. Beside the trunk stands a tiny wooden bench. One single daisy.
> Hand painted, quiet areas between the details, soft neutral daylight from the upper left. An uneven dark blue-black outline all round, never a pale line, no glow. No red, pink, violet or bright orange. Dull and natural greens and browns.
> Flat pure magenta background, no ground, no shadow, no writing.

**Size in Blocks:** body with head and legs 2.4 wide and 2 high; the oak 1.5 more. Horn, tail and twigs may stick out a little.

**Stop here for my PASS.** No parts before that.

## 2. The parts

Four sheets, each at least 1536 x 1024, magenta ground, **the master goes along with every request.** Same brush, light and colours as the master. Each part whole, also where another part hides it in the master. At least 40 pixels between parts, no writing.

| Sheet | Part | Size, Blocks | Painted where it is hidden | Joint, moves |
|---|---|---|---|---|
| **A. Body** | `body` | 2.1 x 1.3 | All of it: under collar, sods and tree roots. **Bare earth where the sods lie** | Middle; heaves with its breath |
| | `sod-1`, `sod-2` | 0.6 x 0.35 each | Earth on the underside | Fall off when hurt |
| | `collar`: a thick ruff of grass | 0.7 x 1 | Whole | At the neck, hides that joint |
| **B. Head** | `head`: stone, without horn and fringe, dark hollow for the eye | 0.8 x 0.7 | Temple under the horn, neck 0.3 longer | Neck; nods, lowers |
| | `eye` | 0.14 | – | Shines by itself |
| | `fringe` | 0.6 x 0.45 | Whole | At the brow; swings |
| | `horn`, without acorns | 1 x 1 | Whole snail | Temple |
| | `acorn` with a short stalk | 0.14 x 0.2 | – | Swings, falls |
| | `tail` | 0.5 x 0.4 | Root 0.15 longer | Swings |
| **C. Legs** | `front-upper`, `front-lower`, `back-upper`, `back-lower` | 0.35 x 0.5 each | Round ends at hip, knee and ankle | Hip and knee |
| **D. Oak** | `trunk` with roots and bare branches | 1.2 x 1.3 | Roots 0.2 deeper into the hill | At the root; leans |
| | `leaves-1`, `-2`, `-3` | 0.7 x 0.5 each | Whole, a bit of twig each | On the branch; sway |
| | `nest`, `bench` | 0.35 x 0.2 each | – | With the trunk |
| | `bird-sits`, `bird-wings-up`, `bird-wings-down` | 0.2 each | Whole. Brown and cream, dark eye | Two fly up as the first sign |

23 pictures. Far legs and the far horn are the same ones, darker. The oak may overlap the body only with its roots.

## 3. Putting it together

By the Artist, without Unity:

1. Cut out, take the magenta out of the edges, scale to 160 pixels for a Block with the master underneath. Keep masters, sheets and cut parts in the repo.
2. A list with joints, as for `mobs`, and six attitudes: **lies** (legs folded under it, only a hillock), **stands**, **walks**, **warns** (head down, birds up), **rushes**, **stunned**. And **hurt:** both sods gone, oak leaning.
3. A contact sheet at game size, 77 pixels for a Block, on the painted Meadow and on our drawn one, with the drawn Wick beside it; by day, in the dark with one lamp, without colour, and as a black shape 40 pixels high. All attitudes, facing both ways.
4. A short moving picture: walk, warning, rush. Stills hide torn joints.
5. The glow of the horns is added by code.

## 4. The checks

| # | Check | Passed when |
|---|---|---|
| 1 | **Whole** | All 23 parts there, none cut off or grown together |
| 2 | **Clean** | No pixel of a finished part within 10 of magenta (OKLab x 100). No pale rim in front of dark ground |
| 3 | **Joints** | No gap and no hard cut in any attitude, up to 35 degrees at hip and knee, 40 at the neck, 10 at the trunk |
| 4 | **One creature** | Put together at rest and laid beside the master, a person who does not know which is which finds no part that is from another picture. Middle lightness of each part within 5 of the same place in the master |
| 5 | **Paint it again** | One part, `leaves-2`, is asked for once more on another day, and still fits by check 4. This is the cheapest test of all later changes |
| 6 | **Light** | Mirrored and with turned legs, nothing looks lit from the wrong side at game size |
| 7 | **Colours** | No pixel within 8 of a danger colour |
| 8 | **Size** | Within the sizes above by 0.1 of a Block; body at most 0.2 over its box on each side |
| 9 | **Known at once** | As a black shape 40 pixels high: hill, tree, horn. Lying down it is taken for a hill |
| 10 | **Seven questions** | All seven yes; horns, bare earth and acorns seen at game size |
| 11 | **Belongs here** | Beside the drawn Wick and on the drawn ground it does not look pasted on |
| 12 | **Nobody else's** | Somebody who has not read this names no other game or film first |

**The rule for stopping:** at most three tries for the master and three for each sheet. Write down every try and how long the work by hand took: that number is half of what the test is for.

- **All pass:** the Meadow is painted this way.
- **3, 4 or 5 fail:** painted parts do not work with this tool. Paintings stay as models, and creatures are drawn as code from them.
- **Only 11 fails:** the ground and the creature must come closer. I decide which of them moves.
- **9, 10 or 12 fail:** the design is at fault, not the way. Change the master and go on.
