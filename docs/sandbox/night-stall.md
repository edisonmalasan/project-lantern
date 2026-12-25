# 2R · Where to find the twins

Stand at the counter and look both ways. The first pair is six Blocks to either side. Even the farthest two start on the same stretch of grass. They come to the players, and a player who turns back towards the stall meets the other twin.

Use [the Event](events-and-places.md#the-night-of-lost-things--in-the-smallest-version), [the numbers](mob-numbers.md#step-2-the-night-of-lost-things) and [the words](words-step-2.md#the-night-of-lost-things-on-the-plain-bar). [Step 2](step-2.md) ends at dawn. Lost Property waits until 4a. **LD** marks the Level Designer's choices for tests. No playtest yet.

## The ground already there

Use the same plot as C25. Draw the [Meadow layout](ticket-meadow.md#the-layout) with the Plan's seed and attempt, mirror if the Belfry is west of the start, take the StallPlot piece and leave two columns at each end. Use the resulting 30 columns in **this** World. No fixed side or column. Call the leftmost X. Floor row 190, air 191–204 inclusive.

**LD · Look before opening.** Require all 30 floor cells level, firm and full and the 30 × 14 clear of Blocks and standing objects. Keep the [clearances](events-and-places.md#how-a-place-gets-into-a-world) from the stall itself. Measure the shortest straight distance between Spot centres, from any Spot of the stall rectangle to any player placement (including built back walls) or any inside Spot of a Base. At 10 or less from a placement or under 40 from a Base, wait. Count inhabited rooms under repair too. The maker's trees and finds outside the plot are not player placements.

If blocked, leave the builds, hold the promised Night for the next eligible Dim and check again then. Give the reason (broken floor, occupied air, placement too near or Base too near, in that order). **Writer** owns the missing lines. No hidden pair timer or tickets while waiting. A passing player delays only an arrival under their feet.

## One plot, five pairs

**LD · Looking from the front.** The letters are possible arrivals, shown together to check the fullest night. A matching letter marks the two footprints of **one** pair. Each footprint reserves 2 × 2, never two things in one square. Blank upper rows 197–204 omitted.

```text
      000000000011111111112222222222
      012345678901234567890123456789
196   ............______............
195   ............|....|............
194   ............|.bb.|............
193   ............|....|............
192   EEDDCCBBAA..|....|..AABBCCDDEE
191   EEDDCCBBAA..|.ss.|..AABBCCDDEE
190   ##############################
```

| Mark | Columns from X | Rows | Rule |
|---|---|---|---|
| # | 0–29 | 190 | One continuous walk across the plot in both directions. |
| Stall | 12–17 | 191–196 | All behind play, including posts and awning. No solid, Platform, hook or back wall. No cut in the ground. |
| ss | 14–15 | 191 | Use at either half of the counter. Twins can meet here. The stall never catches a blow or the thread. |
| bb | 14–15 | 194 | The Other Boot, 10 tickets. On either side the two later goods with `shop.soon`. Leave the approach, laces and attack warnings clear by [the style sheet](../design-system/style.md). |
| A | 8–9 and 20–21 | 191–192 | 12 apart |
| B | 6–7 and 22–23 | 191–192 | 16 apart |
| C | 4–5 and 24–25 | 191–192 | 20 apart |
| D | 2–3 and 26–27 | 191–192 | 24 apart |
| E | 0–1 and 28–29 | 191–192 | 28 apart |

**LD · How they arrive**

1. The Host tries A as the stall opens, then B, C, D, E, A in order. Start both twins on the floor centred in their spans, facing inwards. Leave the four columns 10–11 and 18–19 out of the draw so one can wait on either side. Test the two footprints together against current ground, objects, bodies and other things already there. Require a continuous floor and two clear rows between them. Try the next letter if either fails. **LD** Give both mates the same visible stitching pattern, distinct from every other live pair even when two pairs are boots. Keep the mark on a cross twin. Colour alone cannot identify a mate. Advance from the letter actually used.
2. At most five unresolved pairs, including cross and resting twins. If full or no letter fits, hold **one** arrival. Try again when space opens. Never send one twin alone, catch up in a burst or spawn in the neighbouring pieces. Start the next interval at actual arrival. Every 15 s up to the goal, every 10 s afterwards. The goal starts at 20 alone, 30, 40 or 50 with friends. Use the largest party so far this Night.
3. Turn wandering things inward at the outer edges. Keep each whole body inside the plot and turn before a newly dug hole or wall. A 3-Block shove stops at the first obstruction. Leave a carried thing still for 2 s after release **(LD)**. If an edit takes the ground out from under one, settle at the nearest clear footprint on the original floor, ties towards the stall then left. With none, hold that twin out of danger until one clears, keeping its identity. Pause that pair's separation clock while displaced. Never buy a second chance at its drop by moving it.
4. Only mates score. Check for contact along the move, including when pulled past one another. Otherwise require at most 1 Block between centres for 0.5 continuous seconds. Remove the pair once. Everyone gets one ticket, two each for two players bringing them together. A boot or umbrella turns cross after 30 s apart. Beating it calms it for 2 s before a fresh 30 s, without making a new pair. Follow the attack and drop rules in the numbers sheet.
5. A Guest sees the same stall, pair identities, positions, moods and count, including on joining late. Choose `night.start_left` or `night.start_right` from **that player's** side of the counter for 10 s. At the counter omit the direction. Use the plain bar's distance rule from `screens-two.md` on `docs/screens-step-2`. Dawn ends arrivals, removes the stall and twins without changing Blocks, and leaves earned tickets intact.

## Checks for the programmer

- Mirror the plot. The stall occupies the same middle six. All ten footprints fit at once. The five separations are unchanged and all lie in 12–30. No twin starts more than 14 Blocks from the middle. At 9 Blocks/s even E to E is about 3.1 s at running speed before turns or chasing.
- Try placement at distances 10 and 11, Base at 39 and 40. Remove one floor cell before opening, then repair it. Nobody loses a build.
- Block just the right A. Both come at B. Occupy all five, let two intervals pass and clear two pairs together. Only one arrives immediately. Carry a boot across its mate at the counter. One pair scores on both PCs.
- Join from the opposite side, reach the goal, leave, then reach dawn with a cross pair. No sixth pair, falling goal, duplicate drop or boss.
