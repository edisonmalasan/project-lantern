# Turnip Grin and Wooden Head on the Lantern Spirit

Drawn by script, waiting for the Art Director. Nothing here has run in Unity. It is the picture part of slice 1 of the ticket What the worn finds do (3H.2).

At game size: [Standing, with and without](pictures/worn-costumes.png) · [Running, in a fall, as a Ghost](pictures/worn-costumes-moving.png). [Three times as large](pictures/worn-costumes-close.png)

[Sheet](art/first-world/worn-costumes.png) · [Cuts](art/first-world/worn-costumes.json) · [Drawings](tools/worn-costume-parts.mjs) · [Tool](tools/worn-costumes.mjs)

![All four players wear Turnip Grin, and both together](pictures/worn-costumes-close.png)

## What it is

- **Turnip Grin** is a slice of turnip tied on under the eyes, inside the mask's bright edge. A pale grin with two teeth is cut into it, and one leaf hangs at the back temple. Glim's mask is only half a mask, so there the slice is the chin below it.
- **Wooden Head** is the front of a painted camel, up to the brass band. It sits on the brow and looks where its wearer looks. One ear lies back; there is no pair of anything.
- **Together** they do not touch each other.
- Nothing shines, and neither changes the mask, the eyes or the fire. So a player stays the same player.

## How to put them together

- Eight cuts: `turnip-grin-` and `wooden-head-`, each with the name of the **mask** (`wick`, `reed`, `tallow`, `glim`). The fire and its colour do not matter.
- 2 px for one unit of the drawing, as the figures' own parts: `pixelsPerUnit` 200. The hinge is the head's own zero, the collar. The cut moves and turns with the head, and is mirrored with the figure.
- **Order:** fire, body, mask, eyes, `turnip-grin`, `wooden-head`. No cut has paint where an eye can be, in any of its five looks, so it may lie over them.
- **Light:** as the World lights it, but never darker than 0.62, 0.56, 0.46, because the wearer's own fire is right behind it. Without that it looked like a hole in the Dim.
- **As a Ghost** the same cuts at three quarters of their strength (`ghost` in the list), and without the light of the fire, which is out. Beside a Ghost's dark eyes only the ember shines, as before.
- Two masks or two hats worn: only the first place that is not hidden is drawn, as the ticket says.

## The rule for the head

What [the README](README.md) asks, measured on the finished cuts with both on:

| | Rule | Wick | Reed | Tallow | Glim |
|---|---|---|---|---|---|
| Eyes, all looks | all | all | all | all | all |
| Bright edge from the temples down | seen | 95% | 95% | 96% | 93% |
| Width of the hat, in masks | 1.2 at most | 1.18 | 1.19 | 0.93 | 0.91 |
| Height of the hat, in Blocks | 0.25 at most | 0.25 | 0.25 | 0.25 | 0.25 |

What is missing of the edge is the thin string of the leaf. At least two thirds of the fire's outline stay clear for each mask with each of the four fires. A costume changes a player's outline by less than 2%; the nearest two players in costume are 38% apart.

## Which other worn finds should be seen

[Gear and growing](../sandbox/gear-and-growing.md) says that friends see those Accessories "that can be seen", and counts 8 of about 25 for the whole game. **No sheet says which.** This is advice; none of them is drawn.

| Find | Advice | Why |
|---|---|---|
| **Parasol Hat** | **Yes, first** | It is a hat, and friends see its wearer fall slower. It needs the hat's place, so with Wooden Head only one of the two shows. Closed on the brow it can keep the rule; an open one is wider than 1.2 masks, so opening it in a fall needs a decision |
| **Bucket and Spade** | **Yes** | A small bucket at the back of the hip. Nothing else is there, and it says who should dig the sand |
| **One More Coat** | Perhaps, as a fur collar | A whole coat would hide the player's colour and fight with the Armour's coat |
| **Bouncing Boots**, **Thumb Skates** | Not now | Feet are about 5 px at game size, and the Armour's boots are there |
| **Round Eyes** | No | Goggles belong over the eyes, and those stay free. Only the owner sees what it does |
| **Hard Head** | No | The brow belongs to the brow plate and the hats |
| **Soft Landing** | No | Its cushion in the World is the picture |
| **Dirty Fingernails** | No | A hand is one small glowing shape |
| **Shopping List**, **Hold Your Breath**, **Felt Soles**, **Spare Fuse**, **Second Knot** | No | Small, or it shows in what happens |

The Lamplighter's brow plate, coat and boots are Armour and not in this list.

## Left out

| What | Why |
|---|---|
| Brow plate and Wooden Head at once | Both want the brow. See below |
| The leaf swinging late in a run | It is part of the cut. Alone it would be one picture more for each player |
| Next to the Pantomime Camel | That Mob has no picture yet. The hat is a quarter of a Block high |
| Icons | [Fifth](bag-icons-5.md) and [sixth sheet](bag-icons-6.md) |

## To decide

- **Brow plate and hat.** My advice: a visible hat is drawn instead of the brow plate. The plate still protects.
- **Which finds are seen,** from the table above. My advice: Parasol Hat, then Bucket and Spade.

## Checks

`node docs/design-system/tools/worn-costumes.mjs check` (about 15 s, no Unity) says whether sheet, list and pictures are up to date and whether anything is cut off. It measures the rule for the head as above and that mask and hat do not overlap. It keeps all paint at least 8 from the four danger colours in Bright, Dim, lamplight, one-third light and the wearer's own light, and the outlines of the four players at least 25% apart.
