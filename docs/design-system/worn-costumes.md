# Turnip Grin and Wooden Head on the Lantern Spirit

Drawn by script. Art Director's verdict below. Nothing here has run in Unity. It is the picture part of slice 1 of the ticket What the worn finds do (3H.2).

At game size: [Standing, with and without](pictures/worn-costumes.png) · [Running, in a fall, as a Ghost](pictures/worn-costumes-moving.png). [Three times as large](pictures/worn-costumes-close.png)

[Sheet](art/first-world/worn-costumes.png) · [Cuts](art/first-world/worn-costumes.json) · [Drawings](tools/worn-costume-parts.mjs) · [Tool](tools/worn-costumes.mjs)

![All four players wear Turnip Grin, and both together](pictures/worn-costumes-close.png)

## What it is

- **Turnip Grin** is a slice of turnip tied on under the eyes, inside the mask's bright edge. Wick and Reed have a single nick in a pale crescent, 9 and 8 px across at game size. The tips rise 2 px and the bend is 2 px thick. Tallow and Glim keep the two opposing teeth. One leaf hangs at the back temple. Glim's mask is only half a mask, so there the slice is the chin below it.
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

[Gear and growing](../sandbox/gear-and-growing.md) says that friends see those Accessories "that can be seen", and counts 8 of about 25 for the whole game. None of the following is drawn on the body yet.

| Find | Advice | Why |
|---|---|---|
| **Parasol Hat** | **Yes, first** | Shares the hat's place with Wooden Head. Its open canopy shows a slow fall |
| **Bucket and Spade** | **Yes** | A small bucket at the back of the hip. Nothing else is there, and it says who should dig the sand |
| **One More Coat** | Not now | A whole coat would hide the player's colour and fight with the Armour's coat |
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

## Decisions

- **Brow plate and hat.** A visible hat hides the plate. The plate still protects. Show it again when no hat shows.
- **Which finds are seen.** Parasol Hat first, then Bucket and Spade. Leave One More Coat off the figure for now.

## Checks

`node docs/design-system/tools/worn-costumes.mjs check` (about 15 s, no Unity) says whether sheet, list and pictures are up to date and whether anything is cut off. It measures the rule for the head as above and that mask and hat do not overlap. It keeps all paint at least 8 from the four danger colours in Bright, Dim, lamplight, one-third light and the wearer's own light, and the outlines of the four players at least 25% apart.

## Art Director's verdict before the grin change

**MEND Turnip Grin on Wick and Reed only.** At 77 px per Block I find the leaf first. Wick's grin shrinks to a pale chip and Reed's reads as a T in the Dim. The two opposing tooth cuts are clear at triple size. At game size they break up the curve.

In [the face drawing](tools/worn-costume-parts.mjs), keep the leaf, skin, eye clearance and inset. On these two masks alone draw one continuous pale crescent, centred under the eyes, 9 px across on Wick and 8 on Reed at game size. Lift the ends 2 px above the middle. Keep 2 px of pale flesh through the bend and cut one 1 px nick into the top edge off centre. Keep the eyes the brightest marks. Check the curve in the running and falling rows at one-third grey.

**Keep Wooden Head on all four.** Reed's is short in the muzzle but the swept ear and projecting wooden nose survive. At 1.19 mask widths and 30% brow coverage it has little room to grow. The brass edge, dark wood and single ear keep it distinct from a second flame. The four players remain easy to pick out with both pieces on, even as Ghosts. All eye looks clear, at least 87% of every tested fire outline remains and the closest pair of dressed players is 37.9% apart. Ordinary paint came within 8.17 of danger. Recheck the new cuts under both 132-level light sweeps.

## Next two finds

Use [the bag drawings](tools/bag-icons-6.mjs) for the shapes and colours. Sizes below are screen pixels at 77 px per Block. Use the same ink and light as the other worn cuts. Mirror with the wearer. Follow [the visible places](../sandbox/ticket-accessory-places.md) on both PCs. Hiding a picture leaves its effect intact.

1. **Parasol Hat.** Use the first visible hat place, shared with Wooden Head. Pin a folded teal and ivory fan, 18 × 12 px including its brass button, to the middle of the brow. Turn it with the head. Only while the visible Parasol is slowing a feet-first free fall with Up held, spread the ribs from that pin over 0.10 s to a shallow 58 × 18 px scalloped canopy. The extra width is allowed only during that fall. Keep the centre behind the flame, with two lobes visible on each side. Keep eyes, rim and at least two thirds of the flame outline clear, including at low health. Fold immediately on release, landing, dash, forced travel or a Tether swing. A Ghost wears it folded.
2. **Bucket and Spade.** Hang the handle from the back hip, under the arm, with half the pail outside the coat. A tapered teal pail 14 × 12 px, pale rim 2 px deep, with a wooden T grip rising 6 px above it and leaning back 20°. Keep both in one cut. Swing about the handle up to 12° behind a running step and settle on landing. Leave the digging hand, boots and thread clear. Show it on the trailing side of the Ghost at the same height below the collar, at three quarters strength.
