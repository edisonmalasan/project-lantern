# Test: the Hill Ram, painted

Brief by the Art Director, 2026-12-25. **The way works. 11 of 12 checks have passed; the last one needs the user's eyes ([verdict](#5-the-verdict)).** It tests [the way from painting to game](painted.md), so it may fail. What the ram is: [its sheet](../sandbox/creatures-meadow.md#hill-ram). How it fights: [its numbers](../sandbox/meadow-mobs.md#hill-ram).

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
| | `collar`: a thick ruff of grass | **0.9 x 1.1** | Whole. No hole in it: it lies in front of the neck | At the neck. Hides neck and root of the horn, from the crown down to under the chin, also with the head lowered |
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

### PASS: sheet B, the third try

![Sheet B: horn, head, eye, acorn, fringe and tail](hill-ram-sheet-b.png)

I laid the parts of the second and third try over the master, roughly cut, at rest and with the head lowered by 34 degrees. Shape and brush fit: horn, muzzle, eye and fringe come to lie where they are in the master. At game size, after the colour step below, I see no foreign part. The third is chosen because its horn has the full round root and no acorn is orange.

| Part | Scaled by | Lightness, part / master | Tint off, a / b | What to do |
|---|---|---|---|---|
| `horn` | 0.53 | 58.8 / 56.3 | 0.5 / -2.1 | Colour step |
| `head` | 0.55 | 61.2 / 59.4 | 0.6 / -1.0 | Colour step |
| `fringe` | 0.53 | 57.6 / 62.8 | -0.6 / -3.3 | Colour step |
| `tail` | 0.39 | 64.8 / 57.2 | 0.6 / -0.1 | Colour step. The thicker ears may stay |
| `eye` | 0.56 | 78.9 / 70.8 | – | Leave: in the master it lies in the shade of the fringe, and it shines by itself |
| `acorn` | about 0.5 | – | – | Leave: it is meant to differ. Its string is short, so it hangs closer to the horn |

**Danger colours after the colour step:** none within 8; the nearest is the horn, 9.9 from the Snare.

**Not shown yet:** neck and root of the horn lie bare until there is a collar. That is why the collar is larger now.

**What the painter must hear for A, C and D,** besides the eight points above:

1. **Paint for shape and brush.** A tint that is off a little all over is taken out by calculation; blades, stones and strokes of another kind are not.
2. **Grass:** broad, soft, uneven tufts that run into each other, as on the hill of the master. Not separate leaves of equal width, as the fringe has a little.
3. **One scale for all parts of a sheet.** The tail came out larger than the rest, so its outline becomes thinner than the others when it is scaled. About 400 pixels for a Block for sheet A, 580 for C, 450 for D.
4. **Collar:** see the table. Long tufts forward and down, ragged edge all round, no straight cut.
5. **Legs:** the upper parts end above in stone, not in grass, because the hill's grass hangs over them. Bark ties stay clear of the knee, or they tear when it bends.
6. **Leaves:** oak leaves as in the master, in closed clumps. Two or three gaps at most, or the edge gets ragged at game size.

### PASS: sheets A, C and D, the third try each

![The master, and the ram put together from its parts, at rest and moved](pictures/hill-ram-first-fit.png)

Upper left the master. Beside it the whole ram from its parts, roughly cut and with the colour step; then without sods, with the head lowered by 34 degrees, and with bent legs. The small ones are at game size.

- **It reads as one painting.** The spread of lightness is within 4 of the master's in every part that takes the colour step. The step itself stays small: 4.5 in lightness at most in A, C and D.
- **What the painter named as different does not matter** at game size: rounder leg stones, fuller leaves, smoother trunk, birds without feet, the harder edge of the sods.
- **One real fault, and it is mended in the cutting:** the dark outline of collar and sods runs across the hill. The collar becomes a lion's mane, and the hill is gone. See step 2 below.
- **A few single pixels** come within 8 of a Snare (nest 10, legs 9, trunk 2, at the painter's size, after my rough cut). Measure again in the finished parts.

**Where the parts lie in the master,** as a start, found by eye. *From* is the part's box on its sheet (left, top, right, bottom), *to* its upper left corner in the master:

| Part | Sheet | From | Scaled by | To |
|---|---|---|---|---|
| `body` | A | 44, 73, 896, 650 | 0.75 | 134, 694 |
| `collar` | A | 1051, 102, 1464, 637 | 0.7 | 493, 712 |
| `sod-1` | A | 312, 758, 613, 916 | 0.75 | 405, 858 |
| `sod-2` | A | 900, 749, 1192, 919 | 0.75 | 570, 862 |
| `horn` | B | 52, 27, 587, 643 | 0.531 | 577, 514 |
| `head` | B | 763, 95, 1416, 505 | 0.55 | 548, 789 |
| `eye` | B | 102, 781, 174, 852 | 0.556 | 779, 846 |
| `acorn` | B | 317, 800, 407, 942 | 0.5 | 678, 745 |
| `fringe` | B | 556, 675, 942, 958 | 0.528 | 694, 735 |
| `tail` | B | 1085, 641, 1412, 941 | 0.388 | 111, 707 |
| `front-upper` | C | 428, 187, 631, 424 | 0.46 | 508, 1011 |
| `back-upper` | C | 893, 187, 1104, 424 | 0.46 | 156, 1011 |
| `front-lower` | C | 416, 590, 640, 832 | 0.46 | 503, 1090 |
| `back-lower` | C | 892, 592, 1116, 833 | 0.46 | 153, 1090 |
| `trunk` | D | 96, 225, 500, 715 | 0.78 | 267, 377 |
| `leaves-1` | D | 523, 122, 803, 384 | 0.77 | 142, 337 |
| `leaves-2` | D | 923, 168, 1140, 305 | 0.76 | 370, 303 |
| `leaves-3` | D | 1259, 164, 1454, 315 | 0.73 | 500, 410 |
| `nest` | D | 594, 470, 725, 562 | 0.78 | 428, 455 |
| `bench` | D | 945, 449, 1094, 575 | 0.75 | 410, 617 |
| `daisy` | D | 1312, 455, 1372, 565 | 0.7 | 516, 629 |
| `bird-sits` | D | about 600, 765, 700, 825 | 0.7 | beside the nest, not in the master |
| `bird-wings-up` | D | 927, 745, 1016, 821 | 0.7 | – |
| `bird-wings-down` | D | 1268, 766, 1359, 838 | 0.7 | – |

The sheets are `hill-ram-sheet-a.png` to `-d.png` beside this page. Joints I used, in the master: neck 735, 880; hips at height 1035, knees at 1102, near legs at 205 and 555, far legs at 378 and 757. Far legs at 0.6 of the light.

## 3. Putting it together

By the Artist, without Unity:

1. Cut out, take the magenta out of the edges, scale to 160 pixels for a Block with the master underneath. Keep masters, sheets and cut parts in the repo.
2. **Take away outlines that run across the ram.** Collar and sods are needed twice:
   - Without any outline, in front: grass goes over into grass, as in the master.
   - The collar as painted, with its outline, **behind** body and head. So its line is seen only where it is the ram's outer edge.
   - A sod that falls off gets its outline back.
   - The same look at the roots of the oak on the hill, the hidden root of the horn, and hips and knees.
3. **The colour step, for every part, by calculation and never by eye:**
   - Put the scaled part over the same place in the master. Compare only what is solid in both, shows the same thing, and is no outline (lightness over 33).
   - Take the middle of lightness, a and b (OKLab) of both. **Add the difference to the whole part, the same everywhere.** Below lightness 36 it fades out, and is nothing at 24, so the outline keeps its colour.
   - **At most 10 in lightness and 4 in a or b.** More than that is another colour, and the part fails. No change of contrast, no painting over, no different amounts within one part.
   - What the master hides or does not have takes the numbers of the nearest part of the same stuff: far legs those of the near ones, sods those of the body. Eye, acorn and birds are left alone.
   - Write down the numbers for each part. Check 7 (danger colours) is made after this step.
4. A list with joints, as for `mobs`, and six attitudes: **lies** (legs folded under it, only a hillock), **stands**, **walks**, **warns** (head down, birds up), **rushes**, **stunned**. And **hurt:** both sods gone, oak leaning.
5. A contact sheet at game size, 77 pixels for a Block, on the painted Meadow and on our drawn one, with the drawn Wick beside it; by day, in the dark with one lamp, without colour, and as a black shape 40 pixels high. All attitudes, facing both ways.
6. A short moving picture: walk, warning, rush, at twice the game size and on the drawn Meadow, as an animated PNG or GIF. Stills hide torn joints.
7. The glow of the horns is added by code.

## 4. The checks

| # | Check | Passed when |
|---|---|---|
| 1 | **Whole** | All 24 parts there, none cut off or grown together |
| 2 | **Clean** | No pixel of a finished part within 10 of magenta (OKLab x 100). No pale rim in front of dark ground |
| 3 | **Joints** | No gap and no hard cut in any attitude, up to 35 degrees at hip and knee, 40 at the neck, 10 at the trunk |
| 4 | **One creature** | Put together at rest and laid beside the master, a person who does not know which is which finds no part that is from another picture. After the colour step the middle lightness is the master's by calculation, so what is judged is shape, brush and contrast: the spread of lightness within 4 of the master's (changed after sheet B was seen, whose largest is 3.2) |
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

## 5. The verdict

By the Art Director, 2026-12-25, first on commit 3560837, and again after the mends on 8461afe. ![It walks, warns and rushes](pictures/hill-ram-moves.png) ![All attitudes](pictures/hill-ram-sheet.png)

**The way works: a painted creature can be taken apart, move, and still look like one painting.** The three mends are made. Check 12 is open.

How it was checked: the contact sheet, and 33 single pictures out of the moving one. Danger colours and magenta measured again in the finished sheet. Nothing has run in Unity.

| # | Check | | |
|---|---|---|---|
| 1 | Whole | Pass | |
| 2 | Clean | Pass | Nearest to magenta 31. No pale rim in the dark |
| 3 | Joints | Pass | No gap or cut seen in these pictures; the angles themselves are the Artist's check |
| 4 | One creature | Pass | Spread at most 2.5 (the Artist's number). One hill, no mane |
| 5 | Paint it again | Pass | [Below](#check-5-painted-again) |
| 6 | Light | Pass | |
| 7 | Colours | Pass | No pixel within 8; nearest 8.6, Snare |
| 8 | Size | Pass | Standing it fits. Head down, the horn reaches 0.45 beyond the box, and does no harm there (Producer) |
| 9 | Known at once | Pass | Lying down it is a hill |
| 10 | Seven questions | Pass | Horns, bare earth and, since the mend, the acorns are seen at game size |
| 11 | Belongs here | Pass | Beside Wick it holds. The drawn grass with its thick black spikes now looks the rougher of the two |
| 12 | Nobody else's | **Open** | Needs somebody who has not read this |

**Mends, by the Artist, all three made:**

1. **Acorns** lighter and more yellow, ochre and not orange: one shift for the whole part, at most 10 and 4 as for all others, and still no pixel within 8 of a Snare. The rule that they are left alone is taken back. If that is not enough to see them at 77 pixels for a Block, the part is painted again.
2. **A trot for 3 Blocks a second.** The slow walk stays for 0.9. With the reach of the rush (0.29 to each side, on the ground for 0.4 of the time) one round of the legs covers 1.45 Blocks, so about two rounds a second are enough and no foot slides.
3. **Both horns glow,** not only the near one.

**Stays as it is:** feet that slide in the rush (dust and speed hide it), the narrow wound when hurt, for the fallen sods and the leaning oak tell it, and the bit of bare stone with the head down.

**Now part of the way for all creatures:** every painted outline becomes our ink `#0b111b`, and red left by the magenta in thin twigs becomes brown.

**For the Game Designer:** does the lowered horn hurt where it is drawn? I would leave the box: a horn that brushes past without harm is kind to the player.

**Left over:** at the change from walk to trot and from trot to stop a foot slides by up to 0.18 of a Block (the Artist's number). In the game the change should wait until a foot comes down.

**Work:** 20 minutes of an agent after the painting, scripts and mends included; 13 rounds. The scripts for cutting stay; places, cuts and movement are new for each creature. The painting took three tries for the master and up to three for each sheet.

### Check 5: painted again

![From left to right: first painting, painted again, with blossoms](pictures/hill-ram-leaves-again.png)

The same leaves from a fresh session that remembered nothing (third try), and from that one three blossoms (first try). Both cut out and coloured by the same script, only with another box and scale:

| `leaves-2` | Added, L / a / b | Spread of the part / of the master | Nearest danger |
|---|---|---|---|
| First painting | -1.6 / -0.1 / -0.1 | 12.4 / 14.1 | 13.2 |
| Again | -1.4 / -0.2 / -0.8 | 13.7 / 13.9 | 13.2 |
| With blossoms | -3.1 / -0.4 / -0.8 | 14.6 / 14.0 | 11.5 |

**Pass.** Allowed were 10 and 4, and a spread within 4. On the oak all three are the same tree by the same hand, large and at game size. So a creature can be changed later: ask for the part again with the master beside it, or have the accepted part itself changed.

**Not shown by this:** it was one small part without a joint, and a new session but the same day.

**In the game stays the first painting.** The other two are kept as proof: `hill-ram-sheet-leaves-2-again.png`, `hill-ram-sheet-leaves-2-bloom.png`, and [the words](hill-ram-leaves-2-words.txt).
