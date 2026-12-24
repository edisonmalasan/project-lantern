# Test: the Hill Ram, painted

Brief by the Art Director, 2026-12-25. **The master has its PASS; the parts come next.** It tests [the way from painting to game](painted.md), so it may fail. What the ram is: [its sheet](../sandbox/creatures-meadow.md#hill-ram). How it fights: [its numbers](../sandbox/meadow-mobs.md#hill-ram).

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

### PASS: the third try

![The master of the Hill Ram](hill-ram-master.png)

Three tries were made. **The third is the master:** it has the quietest grass, the horn stands free, the bare earth is easy to find, and as a black shape 40 pixels high it is hill, tree and horn. In the first the horn is lost in the outline. The second is nearly the same as the third, but louder, with two acorns.

**312 pixels of the master are one Block.** With that, measured:

| | Asked | Master |
|---|---|---|
| Rear grass to muzzle | 2.4 | 2.4, which sets the scale |
| Hump / tip of the horn, over the ground | 2 | 1.6 / 2.2 |
| Top of the oak, over the ground | 3.5 | **2.9** |

**The oak stays as small as painted.** It looks right on the hump, and a taller one would take the eye from the horn.

What is wrong in it, and whether it matters:

- **The acorns are too orange.** About 150 pixels of the picture are within 8 of a Snare's colour: half of them in the acorns, some in the daisy's middle, the rest along edges and thin twigs, where I take it to be magenta mixed in. Mended in the parts, below.
- **The eye is less hidden than asked.** Does not matter: `fringe` is a part of its own and we hang it lower.
- **The far horn grows into the near one.** Does not matter: it is not painted again, we lay it ourselves.
- **The magenta is uneven,** up to 12 from pure (OKLab x 100). Does not matter for cutting out, if the script allows for it.

## 2. The parts

Four sheets, each at least 1536 x 1024, magenta ground, **the master goes along with every request.** Same brush, light and colours as the master. Each part whole, also where another part hides it in the master. At least 40 pixels between parts, no writing.

The sizes are those of the master.

| Sheet | Part | Size, Blocks | Painted where it is hidden | Joint, moves |
|---|---|---|---|---|
| **A. Body** | `body` | 2 x 1.25 | All of it: under collar, sods and tree roots. **Bare earth where the sods lie** | Middle; heaves with its breath |
| | `sod-1`, `sod-2` | 0.6 x 0.35 each | Earth on the underside | Fall off when hurt |
| | `collar`: a thick ruff of grass | 0.7 x 1 | Whole | At the neck, hides that joint |
| **B. Head** | `head`: stone and moss, without horn and fringe, dark hollow for the eye | 0.8 x 0.7 | Temple under the horn, neck 0.3 longer | Neck; nods, lowers |
| | `eye` | 0.12 | – | Shines by itself |
| | `fringe` | 0.6 x 0.45 | Whole | At the brow; swings |
| | `horn`, without acorns | 0.9 x 1 | Its thick root 0.15 longer, where it goes into the grass | Temple |
| | `acorn` with a short stalk | 0.13 x 0.22 | – | Swings, falls |
| | `tail` | 0.4 x 0.37 | Root 0.15 longer | Swings |
| **C. Legs** | `front-upper`, `back-upper` | 0.35 x 0.4 each | Round ends at hip and knee | Hip |
| | `front-lower`, `back-lower` | 0.33 x 0.35 each | Round end at the knee | Knee |
| **D. Oak** | `trunk` with roots and bare branches | 0.9 x 1.1 | Roots 0.2 deeper into the hill; branches run on under the leaves | At the root; leans |
| | `leaves-1`, the large clump on the left | 0.7 x 0.7 | Whole, a bit of twig | On the branch; sways |
| | `leaves-2` on top, `leaves-3` on the right | 0.5 x 0.3, 0.45 x 0.35 | Whole, a bit of twig each | On the branch; sway |
| | `nest` with eggs, `bench` | 0.3 x 0.2, 0.33 x 0.28 | – | With the trunk; on the hump |
| | `daisy` | 0.13 x 0.22 | – | On the hump; opens at the end |
| | `bird-sits`, `bird-wings-up`, `bird-wings-down` | 0.2 each | Whole. Brown and cream, dark eye | Two fly up as the first sign |

24 pictures. In the master the near legs are the first and the third from the left, the far ones the second and the fourth. Far legs and the far horn are the same ones, darker. The oak may overlap the body only with its roots.

**What the painter must hear besides:**

1. **Paint each part as large as its sheet allows,** at least twice the master's size where there is room, all parts of one sheet at the same scale. We make them smaller. But **do not add detail** because there is room: as many blades, stones and strokes as in the master.
2. **Every part turned as in the master:** the head level, the horn with its curl open and thick end below, the legs upright.
3. **The horn is one closed piece of twisted root. The hole in the curl is see-through:** magenta shows in it. The same between the branches of the oak.
4. **The acorns dull ochre brown,** like the horn but a little lighter. Not orange, no bright shine. **The daisy's middle pale yellow,** not orange either.
5. **The eye pale yellow** with a round dark pupil, a whole circle, no lid and no brow. It is laid into the hollow of the head.
6. **The body is a hill without anything on it:** no head, legs, tail, tree, bench or daisy, and no holes or shadows where they were. Turf and earth run on there. The torn place at the rear is the master's.
7. **The dark outline goes round every part,** also round hidden ends. Where it would show at a joint we take it away.
8. **No shadow of one part on another.** The master has some under the fringe and under the grass at the legs; leave them out.

**Order:** sheet B first. Horn, head and fringe are the hardest to match; if they fail, A, C and D need not be painted.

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
| 1 | **Whole** | All 24 parts there, none cut off or grown together |
| 2 | **Clean** | No pixel of a finished part within 10 of magenta (OKLab x 100). No pale rim in front of dark ground |
| 3 | **Joints** | No gap and no hard cut in any attitude, up to 35 degrees at hip and knee, 40 at the neck, 10 at the trunk |
| 4 | **One creature** | Put together at rest and laid beside the master, a person who does not know which is which finds no part that is from another picture. Middle lightness of each part within 5 of the same place in the master |
| 5 | **Paint it again** | One part, `leaves-2`, is asked for once more on another day, and still fits by check 4. This is the cheapest test of all later changes |
| 6 | **Light** | Mirrored and with turned legs, nothing looks lit from the wrong side at game size |
| 7 | **Colours** | No pixel within 8 of a danger colour |
| 8 | **Size** | Within the sizes above by 0.1 of a Block; body at most 0.2 over its box of 2.4 x 2 on each side; the horn's tip is exactly there |
| 9 | **Known at once** | As a black shape 40 pixels high: hill, tree, horn. Lying down it is taken for a hill |
| 10 | **Seven questions** | All seven yes; horns, bare earth and acorns seen at game size |
| 11 | **Belongs here** | Beside the drawn Wick and on the drawn ground it does not look pasted on |
| 12 | **Nobody else's** | Somebody who has not read this names no other game or film first |

**The rule for stopping:** at most three tries for the master and three for each sheet. Write down every try and how long the work by hand took: that number is half of what the test is for.

- **All pass:** the Meadow is painted this way.
- **3, 4 or 5 fail:** painted parts do not work with this tool. Paintings stay as models, and creatures are drawn as code from them.
- **Only 11 fails:** the ground and the creature must come closer. I decide which of them moves.
- **9, 10 or 12 fail:** the design is at fault, not the way. Change the master and go on.
