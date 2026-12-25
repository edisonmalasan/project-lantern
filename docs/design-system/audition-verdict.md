# Wick's workshop, the 64 pictures

**Keep 14 for the bag, study 25, leave 25.** Numbers are the two digits on each PNG in `art-audition/inventory/Workshop-icons.zip` on `art/audition-inventory` at `ab0d492b`. The [collection sheet](https://github.com/edisonmalasan/project-lantern/blob/ab0d492b/art-audition/inventory/Item-collection.png) shows the order. Take the individual pictures. Leave the workshop's player preview, frames, names, Rarity and effects behind.

## 1. Usable now

**For the Artist.** Use these as still icons in the bag and quick bar. A picture seen from above, such as the Workbench, needs a separate side view in the World. Keep the [four dark masks, lit eyes and living flames](README.md#the-players-mask-flame-and-hands) in every player preview. No lamp or glass head. None of these 14 goes on a player's head.

**Do this first to all 14.** Keep the 384 × 384 originals. For the icon, shrink the whole square to 44 × 44 in a 56 × 56 place, with the transparent margin intact. In linear RGB, mix each colour 30% towards its own luminance, then multiply by 0.65. Keep alpha unchanged. The Artist can do both in one line with `0.65 * (0.70 * rgb + 0.30 * Y)`, where `Y = 0.2126 R + 0.7152 G + 0.0722 B`. Put it on `deep` (#111c28). Keep it still, with no halo. The frame shows selection and Rarity.

I tried the whole row under Wick, Reed, Tallow and Glim at 77 pixels per Block, at full health and the last flame. My eye went to the masks and fire first. The white snowball came closest to competing. Keep its blue barrel in view.

**How to read the numbers.** Nearest of Slam, Sweep, Toll and Snare in OKLab × 100, minimum **8**. Left is the original PNG at half opacity or more. Right is every pixel of the finished icon on the panel, rounded to 8 bits. I used [Picture.smaller and lab](tools/painted.mjs) and the [game colours](tokens.json). All 14 finished pictures pass. Check again after any change of size, backing or light. These are stills outside Unity.

| No. | Use for | Original → finished | What to keep clear at that size |
|---|---|---|---|
| 01 | Step 2 · Hedge Blade | Snare 4.43 → Snare 13.15 | Keep the acorn pommel and the cuts in the oak leaf. |
| 02 | Step 2 · Icicle | Toll 8.03 → Toll 14.31 | Use the whole spike in the bag. The break and regrowth belong in the hand. |
| 05 | Step 2 · Hazel Bow | Snare 5.45 → Snare 14.21 | Leave the gap between the bent wood and string clear of the shot count. |
| 07 | Step 2 · Snow Roller | Snare 6.86 → Toll 13.83 | Keep the snow seated in the muzzle so it reads as a launcher. |
| 09 | Step 2 · Dandelion Clock | Snare 4.68 → Snare 12.04 | Keep the crooked stem under the round seed head. No drifting sparks in the bag. |
| 13 | Step 1 · Walking Kettle | Snare 4.20 → Snare 11.65 | Keep both boots apart. Save the whistle and steam for the Helper in play. |
| 40 | Step 1 · Popper | Snare 2.04 → Snare 11.69 | The spark is printed on the icon. In the World the fuse stays cold until the thread lights it. |
| 45 | Step 1 · Rope shot | Snare 3.63 → Snare 12.55 | Keep the loop above the tips. For the little corner on a Shot weapon try one shaft and the loop, then test that size separately. |
| 49 | Step 1 · Bell pick | Snare 5.52 → Snare 12.67 | The hanging bell tells it from the Scrap pick. Leave air under the head. |
| 57 | Step 1 · Glowbud | Snare 1.07 → Snare 11.40 | Keep the drooping flower. Opening beside a lamp needs another pose in play. |
| 58 | Step 1 · Lampcap | Snare 1.38 → Snare 10.94 | Keep both blue caps and the pale gills. Give the plant its light in the World. |
| 59 | Step 2 · Frost mint | Snare 11.30 → Toll 15.52 | Keep the three serrated leaves and the white frost edge. |
| 61 | Step 1 · Workbench | Snare 4.57 → Snare 11.92 | Keep the vice projecting beyond the top so the bench differs from a Table. |
| 62 | Step 1 · Forge 2 | Snare 0.62 → Snare 10.54 | Keep the low stone arch and bent flue. Use the game's stage number. |

Names follow [step 1](../sandbox/words-step-1.md), [the first lands](../sandbox/lands.md#4-the-weapons) and [the words of step 2](https://github.com/edisonmalasan/project-lantern/blob/bfa1c8ca201a793ceb302886e3c0dc065662e859/docs/sandbox/words-step-2.md). The Meadow uses 01, 05 and 09 for the rules still called Stray Hand, Springbow and Pocket Candle. Change each picture and its displayed name together. Keep the saved Item numbers.

## 2. A model only

| No. | Study this |
|---|---|
| 04 · Twelve at Once | The exposed dial makes the pivot of a clock hand clear even in a tiny square. Borrow that idea for the Stray Hand, keeping its broad bronze blade. |
| 11 · Weather Jar | The dark cloud shows how to keep something legible through two bright glass edges. For Under Glass the captured Mob needs that clear middle. |
| 17–28 · Four sets of armour | A gauge, kite, crystal or key ties three separate pieces together at a glance. Give the Lamplighter's brow plate, coat and boots one shared badge. Fit it to the [approved plate](new-heads.md) and keep both eyes and the fire clear. |
| 33–39 · Bottles | The feather, house and boot let you tell the doses apart without reading the liquid's colour. Give the Rest potion its own outline. The sun on 33 promises Light instead of health. |
| 46–48 · Other shots | Bells, drops and forks change the tips while the shafts stay alike. That is a better way to recognise ammunition than a coloured border, especially beside the count. |
| 64 · Stove | The dark door bars stand out against the fire. In Nobody Home a separate hinged door can tremble before the Cough and hang open when the stove is weak. |

## 3. Leave

| No. | Why |
|---|---|
| 03, 06, 08, 10, 12, 14–16 · Other weapons | None belongs to the opening loadout or the seven new land weapons of step 2. A fish or a flower on the cover alone is a poor guide to what a weapon does. |
| 29–32 · Wings | Flight comes later. These wide, bright pairs would change how we recognise the four players in the air. |
| 41–44 · Food | None shows Crumb's bun. A slice of iced cake would send the player looking for the wrong thing. |
| 50–56 · Tools and accessories | These are later upgrades with their own uses. Keep the early Axe and picks simple enough that players can see what they gain later. |
| 60 · Water pearl | The shell promises a sea find. The early Silt pearl comes from a Silt Diver. |
| 63 · Brewing Shelf | Brewing starts in step 3. Finding or buying a Rest potion comes first. |

## Paint these five next

In order for the Designer, following [the opening minutes](../sandbox/first-two-hours.md) and [the starting ground](../sandbox/first-world-maker.md).

1. **[Gulp](../sandbox/creatures-meadow.md#gulp).** Paint the clear jelly and its contents separately so a player can spot the gate or hive before choosing how to hit it.
2. **Lamp at the start.** A squat, fixed frame with light kept separate gives four moving flames a home they can find again in the Dim.
3. **Scrap heap.** A bent strip and a dull cog sticking through the grass tell a new player what to gather among all the harmless stones.
4. **[Crumb](../sandbox/people-and-firsts.md).** A floury baker folded into a one-Block-wide pocket makes those first knocks worth digging towards and gives the rescue a face.
5. **Workbench in side view.** Carry the vice and saw from 61 down to grass level so the first thing friends build together is easy to recognise and use.
