# How a painted creature becomes game art

By the Art Director, 2026-12-25, for [decision 69](../decisions.md). **The first try works,** and a part can be painted again later: [the Hill Ram](test-hill-ram.md). What a whole land needs: [the Long Meadow](painted-meadow.md).

**My recommendation: mixed.** Creatures, bosses and far views painted. Players, warnings, signs and the display stay drawn as code. Ground and furniture stay for now. **Only if the Hill Ram passes its test.** If it fails, creatures are drawn as code from the same new ideas.

## (a) What the painter delivers

One picture of the whole creature is not enough: it cannot move. For each creature:

| | Rule |
|---|---|
| **1. The master** | The whole creature from the side, facing **right**, standing at rest, nothing cut off. It decides how everything looks |
| **2. The parts** | Every part that moves alone, apart from all others, with a gap of at least 40 pixels. Turned as in the master |
| **Joints** | The hidden end of a part is painted too, as a round end that reaches past the joint by half the part's width. Where something lies over the body, **the body underneath is finished** |
| **Clear ground** | Real transparency if the tool gives it. Otherwise flat magenta `#ff00ff`, with no shadow, glow or floor. Nothing in the creature may be magenta, so what is left of it can be found by a script |
| **Light** | From the upper left and in front, soft, neutral daylight. No light from below or behind, no shadow of one part on another, no shadow on the ground |
| **Turning** | A part that turns far (leg, horn) gets weak shading, or its light turns with it. A creature that turns round is mirrored, so its light changes sides. With soft light I expect nobody to notice; the test shows it |
| **Outline** | Dark `#0b111b` all round, uneven like a brush, 3 to 5 pixels in the finished file. Inner lines thinner. Never a pale line or a glow outside |
| **Size** | One unit is one Block is 100 in the drawings. **The finished file has 160 pixels for a Block,** like our other Mobs, because a 2560 screen shows 103. Painted at least twice as large. Bosses higher than 6 Blocks: 100 pixels for a Block |
| **Brightness** | As it should look at noon. The game makes it dark by itself. What shines (eyes, windows) is a part of its own |
| **Never painted** | The danger: glowing horns, teeth, waves. That is code, so that every warning keeps its exact colour and size |

**Then our side:** cut out, clean the edge, scale, lay on a sheet with its list (`PictureSheet`), set the joints, write the attitudes, check. `poses.json` already does this for six Mobs, with 1 to 6 parts each.

**What stiff parts cannot do well:** jelly, water and cloth. They need more than turning:

- **Gulp:** the whole drop is squashed by code; what it swallowed is a part inside that lags behind. Should work.
- **Coats and bandages:** three to five overlapping strips that swing, as the players' coats do.
- **Great-Uncle Gulp:** neither one painting that bends nor one for each shape. [How, and what we try first](#great-uncle-gulp-one-water-many-outlines).

### Tint the part, keep the ink

For a warning on any painted Mob, give the signal to the moving part that carries it. The [Hill Ram](hill-ram-parts.md) draws its horn twice. Both copies take the signal. Its face, fringe, grass and acorns keep their own paint and cover the horn wherever they are in front.

Use the part's **unlit** colour to separate ink from the lighter planes. In this fragment calculation `tex` is the straight RGBA sample in linear light, `M` is [the World's multiplier](../sandbox/look.md#how-bright-a-picture-is-shown) including any shade on a far limb, and `danger` is the linear RGB of the signal from [tokens.json](tokens.json). Set `warning` to 1 on the signalling part during the warning and attack, otherwise 0.

```hlsl
float y = dot(tex.rgb, float3(0.2126, 0.7152, 0.0722));
float paint = warning * smoothstep(0.015, 0.055, y);
float glint = 0.42 * smoothstep(0.115, 0.175, y);
float3 signal = lerp(danger, float3(1, 1, 1), glint);
return float4(lerp(tex.rgb * M, signal, paint), tex.a);
```

The dark strokes stay in the World's light. The middle plane shows the exact signal, and only the painted highlight goes pale. Alpha never grows. Use ordinary sprite compositing, with no blur or extra silhouette. For premultiplied input, divide RGB by nonzero alpha first and multiply the result by alpha once. [The reference calculation](tools/painted-light.mjs) does this for the preview.

Check each new part in its own light range. Compare the same pose with the signal off and on, at game size, by day and lamplight. Require identical coverage and no change outside the visible part. Test ordinary paint against all four dangers at distance 8 in OKLab × 100, including the unsignalled part. Check in grey that the motion still gives warning.

## (b) How it stays the same creature

1. **The master is law.** It goes along with every request as a picture, not as words. No part is asked for without it.
2. **As few pictures as possible.** Parts that touch each other come on one sheet, in one go.
3. **Far legs and the second horn are the near ones,** made darker by code. What is not painted twice cannot differ.
4. **We set size and place.** An image tool does not keep exact measures. Each part is scaled to fit the master laid underneath.
5. **Hurt and beaten** are pieces that fall off or lie on top, not a second painting of the whole.
6. **What does not match is painted again alone,** at most three times. After that the part is made simpler or drawn by us.
7. **One sheet of samples for each land** (its earth, leaf, stone, wood, eye) comes first and goes along with each request, so that its creatures belong together.

**Honest:** points 1 to 4 are how I would do it. Whether the tool obeys well enough is exactly what we do not know.

## (c) What is drawn already

The list of the first World has 216 names now.

| What | Names | Beside paintings |
|---|---|---|
| **The four players** | – | **Stay code.** The two paintings from the user's art audition show nearly the same figures: dark outline, flat dark coat, living flame. Flame height, health, weapons and every attitude depend on the code. They get finer brush texture at most |
| **Warnings, attacks, thread, hooks** | – | **Never painted.** They must be exact and plain, and louder than all else |
| **Weapons in the hand, small signs, display** | 38 and the display | **Stay code.** They must match the players and be read at once |
| **Icons** | 55 | Stay. Small and clear beats painted |
| **Ground, edges, pieces** | 47 | **To be tried:** surface painted, shape by code ([the list](painted-meadow.md)). They must join themselves without a seam in every direction, which image tools do badly. Then perhaps more brush texture by code |
| **What stands in the World** | 46 | Stay for the first World. A few large ones (tree, forge) may be painted later if they look poor beside creatures |
| **The six Mobs of the city** | 30 | **To be painted again, last.** They work and can be played as they are. The Meadow first |
| **The Bell** | – | Stays until the first painted boss is in. Then compare |
| **Far views** | – | **Best use of painting,** new lands first: they hardly move and have no joints. Only their left and right ends must meet |

**The danger of mixing** is that creatures look pasted onto the ground. What holds them together: the same dark outline, the same light from the upper left, the same grey values, and the game's own light over everything. The test looks for it.

## (d) The price

| | Painted | Drawn as code | Mixed |
|---|---|---|---|
| **How it looks** | Richest: fur, bark, leaves | Clear, but flatter. The user has just called my sketches plain; I think that was more the ideas than the paint | Rich where one looks, clear where one must |
| **For one Mob** | A master and about 4 sheets, about 20 parts to cut and check | One script, any number of parts, no cutting | As painted |
| **A change later** | Paint again, cut again, check again | Change a number | Depends on the thing |
| **Made again from nothing** | No: the same words give another picture. **Masters and cut parts must be kept in the repo** | Always | Partly |
| **What is thrown away** | Nearly all of 216 names, and the players | The four concept pictures | The six city Mobs, later |
| **Risk** | The same creature looks different; moving parts tear | A little dull | The join between both |

- **How long:** I do not know, and will not guess. The Hill Ram counts the tries and the hands' work for one Mob. Multiply that by the list before anybody promises a date.
- **Fewer, better creatures** is the likely price. With about 20 parts each instead of 5, a land will not get all its creatures at once.
- **Steam** asks us to state AI-made pictures in the game, and shows it on the store page ([what we found](../research/concept-competitors-and-name.md)). That concerns what is drawn already as well. How far such pictures can be protected as ours is not checked. Both are for the user to know before many are made.

**The more important half is not the paint.** Of the seven questions, six are about the idea, the outline and how it moves. A strange creature drawn as code beats an ordinary one painted. So the new sheets of the Game Designer count in either case.

## Can the PC carry it? (the Lead Programmer, 2026-12-25; on paper, nothing measured)

**About 20 stiff parts for each creature: nothing against it, on three conditions.**

- **Memory:** painted sheets are compressed (BC7), about 1 MB for each kind if its parts fit on 1024 x 1024; uncompressed, as our sheets are now, it is 4 MB. Kinds count, not Mobs: 30 of one kind share a sheet. Only the lands nearby are loaded. The Art Director looks at a compressed sheet, because soft edges can suffer.
- **Drawing:** 30 Mobs with 20 parts are 600 sprites, which is not many. One sheet for each kind and one sorting group for each Mob.
- **Moving them** costs more than drawing. Mobs off the screen are not moved, far ones may be simpler. **Measure 30 Mobs in a built game on the weakest PC before many are painted.**

**Great-Uncle Gulp's skin that bends: reasonable,** a ticket of its own. A flat grid of about 12 x 6 fields with the painting on it, pulled by 8 to 12 points that our code moves, as the cloaks swing now. To try first: whether our 2D light falls on it as on a sprite. The skin is only a picture; what hurts and what can be hit stays a plain shape that the Host knows, and the drawing must cover it.

## Great-Uncle Gulp: one water, many outlines

By the Art Director, 2026-12-25, for [his fight](../sandbox/boss-fights.md): hill, tower, pancake, ball, three little ones. **Not tried yet. It takes the place of the grid that bends,** above: a painting 14 wide, squeezed into a tower 3 wide, shows smeared brush strokes. One painting for each shape would jump from one to the next, and the way between them, the pouring, is the best part.

**The same rule as for the ground: code decides the shape, painting gives the surface.**

| From back to front | |
|---|---|
| **Water behind** | One painted filling, dull dark green, that is never stretched: he moves through it like a window. Cut out by his outline |
| **What he has swallowed** | Cart, boat, tree, cottage, cow in her bubble: each a painting of its own and stiff. Each hangs on a spring, slides late, and is pushed back by the outline. What is too large for the tower sticks out of it, as the fight wants |
| **Water in front** | The same filling, thin, so that they lie *in* him |
| **His skin** | The outline: a soft closed line through about 16 points, dark, by code. No pale rim, no foam |
| **What floats on top** | Duckweed, reeds, ducks, the weathercock, his two eyes: small stiff paintings that ride on points of the outline |

- **A shape is only a list of 16 places.** Pouring goes from one list to the next, and wobbling is each point on its spring. The three little ones are three small outlines.
- **The box stays a box.** The picture always covers it, so hill, tower and pancake have blunt corners. **A ball cannot cover the corners of its box:** there the box must fit inside the ball, about 0.7 of its width, or empty air hurts. That is for the Lead Programmer.
- **About 4 paintings:** his master, the water, the swallowed things, what floats on top.

**What we try first costs no painting and no Unity:** a short moving picture by the Artist, plain colours, five grey boxes inside. Hill, pour, tower, pour, pancake. If he looks heavy and wet that way, he will as a painting too. If he looks like a bag, we have lost no paintings. After that: the water painting in the same picture, and only then the question whether our light in Unity falls on such a shape.

### The first moving try

![Hill, pour, tower, pour, pancake](pictures/gulp-moves.png)

By the Artist, 596be28; [with his box](pictures/gulp-moves-box.png). My verdict, from 24 single pictures: **the way works. He is heavy, and he is wet as long as he moves.**

- **The tower is half a sock,** as the Artist says. Water sinks, so when he is painted: the weight hangs low, a slow bulge runs down him, and what he has swallowed pushes his skin out from inside before it breaks through.
- **He stays rooted in the hole.** Better than climbing out of it: one sees why he has this shape, and he is corked in.
- **The heap over the hole and the lost water** are fine. Nobody counts it.
- **The wave:** cottage and tree may ride on it like flotsam, never behind its tail. What hurts is only its front, 3 long. **So only the front gets the danger's colour, and the rest is a flat, dull tail,** or people jump away from water that does nothing.
- **The box** may shrink before the picture and grow after it, and leans with the tower. No box in empty air at any moment.
- **The weathercock** was a stick here and looks like a cross on a grave. It needs its cock and its arrow, also in tests.

**Settled since by the Game Designer** ([the numbers](../sandbox/boss-fights.md#7-his-numbers)). To do in the drawing before he is painted, and for `measure` in `tools/gulp-moves.mjs` to check:

| | What hurts or can be hit | The picture |
|---|---|---|
| Tower | 4 x 13 | 4.5 x 14 or more, as drawn |
| Pancake | 16 x 3 | 18 x 3.5 or more, as drawn |
| Heap over the hole, while he sets | As wide as the hole + 2, at least 5, and 2 high. It carries the bulge. As three little ones: three heaps, each 3 x 2 | Must cover that: 5 x 2 and 9 x 2 in the moving test. **Not measured yet** |
| Wave, front | 3 long, 1 high | About 2 high, so it covers it. Only here the danger's colour |
| Wave, tail | Nothing | **At most 1 high,** flat and dull. It was drawn higher: to be changed. Cottage and tree still ride on it |
| Pancake after its clap | 24 x 2 for 2 s, then he draws back | New shape: he stretches 8 to **one** side, that of the nearest player. He gets thinner as he gets longer, and his skin shows what lies in him |

**Open:** toppling, the ball, the three little ones. Nothing more is made of him until the user has decided about the painted look.
