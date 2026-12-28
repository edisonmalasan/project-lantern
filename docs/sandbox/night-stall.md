# 2R · Where to find the twins

Stand at the counter and look both ways. The first pair is six Blocks to either side. Even the farthest two start on the same stretch of grass. They come to the players, and a player who turns back towards the stall meets the other twin. Left alone they walk past each other, each looking the wrong way. That is the joke, and the players' work.

Use [the Event](events-and-places.md#the-night-of-lost-things--in-the-smallest-version), [the numbers](mob-numbers.md#step-2-the-night-of-lost-things) and [the words](words-step-2.md#the-night-of-lost-things-on-the-plain-bar). [Step 2](step-2.md) ends at dawn. Lost Property waits until 4a. **LD** marks the Level Designer's choices for tests. No playtest yet. The Game Director's [six changes](review-places-step-2.md#the-night-of-lost-things) are in. **When pairs arrive and when the 30 s run was changed on 2026-12-28:** [ticket 2R](ticket-night-of-lost-things.md#2-twin-spawning-five-slots-wandering-and-cap) wins over the table and the checks below.

## The ground already there

Use the same plot as C25. Draw the [Meadow layout](ticket-meadow.md#the-layout) with the Plan's seed and attempt, mirror if the Belfry is west of the start, take the StallPlot piece and leave two columns at each end. Use the resulting 30 columns in **this** World. No fixed side or column. Call the leftmost X. Floor row 190, air 191–204 inclusive.

**LD · Look before opening.** Require all 30 floor cells level, firm and full and the 30 × 14 clear of Blocks and standing objects. Keep the [clearance](events-and-places.md#how-a-place-gets-into-a-world) from the stall itself. Measure the shortest straight distance between Spot centres, from any Spot of the stall rectangle to any player placement (including built back walls). At 10 or less, wait. **How near a Base is does not matter:** stall and twins never leave the plot, and no World Event harms a Base. The maker's trees and finds outside the plot are not player placements.

**Look twice.** First when the 60 s warning comes. If blocked, give the reason at once, so that there is time to mend it. Look again when the Dim begins, and only this look decides. If blocked then, give the reason again, leave the builds, hold the promised Night for the next eligible Dim and begin there with its warning. The reason is the first that is true: broken floor, occupied air, placement too near ([the lines](words-step-2.md#the-night-of-lost-things-on-the-plain-bar)). No hidden pair timer or tickets while waiting. A passing player delays only an arrival under their feet.

**The plot is reserved while the Night runs,** from the opening until the stall goes at dawn: columns 0–29, rows 190–204. Nobody digs or builds there. The Host says no as for any reserved place (`refuse.protected.stall`). Between the warning and the opening everybody may still dig and build, or nobody could mend it. So the ground under the twins never changes, and they need no rule for lost footing.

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

1. The Host tries A as the stall opens, then B, C, D, E, A in order. Start both twins on the floor centred in their spans, facing inwards. Leave the four columns 10–11 and 18–19 out of the draw so one can wait on either side. Test the two footprints together against bodies and other things already there. Try the next letter if either fails. **LD** Give both mates the same visible stitching pattern, distinct from every other live pair even when two pairs are boots. Keep the mark on a cross twin. Colour alone cannot identify a mate. Advance from the letter actually used.
2. At most five unresolved pairs, including cross and resting twins. If full or no letter fits, hold **one** arrival. Try again when space opens. Never send one twin alone, catch up in a burst or spawn in the neighbouring pieces. Start the next interval at actual arrival. The table says how long it is. Use the largest party so far this Night for both columns.
3. Turn wandering things inward at the outer edges. Keep each whole body inside the plot. A 3-Block shove stops there too. **A carried thing waits 8 s after release:** it stands still and looks round. Then it walks on.
4. Only mates score, and **only if a player brought them together:** a thread or a blow moved one of the two within the last 3 s. A waiting thing counts as moved. Otherwise they walk past each other, nobody gets a ticket, and their 30 s run on. Check for contact along the move, including when pulled past one another. Otherwise require at most 1 Block between centres for 0.5 continuous seconds. Remove the pair once. Everyone gets one ticket, two each for two players bringing them together. A boot or umbrella turns cross after 30 s apart. Beating it calms it for 2 s before a fresh 30 s, without making a new pair. Follow the attack and drop rules in the numbers sheet.
5. A Guest sees the same stall, pair identities, positions, moods and count, including on joining late. Choose `night.start_left` or `night.start_right` from **that player's** side of the counter for 10 s. At the counter omit the direction (`night.start_here`, and `night.no_stall_here` for the reason). Use the plain bar's distance rule from `screens-two.md` on `docs/screens-step-2`. Dawn ends arrivals, removes the stall and twins without changing Blocks, frees the plot and leaves earned tickets intact.

| Players | Goal, pairs | A pair every | The goal's last pair comes after | Then a pair every |
|---|---|---|---|---|
| 1 | 20 | 15 s | 4:45 | 10 s |
| 2 | 30 | 10 s | 4:50 | 10 s |
| 3 | 40 | 7.5 s | 4:53 | 7.5 s |
| 4 | 50 | 6 s | 4:54 | 6 s |

These times hold only while a place is free. Five pairs are all that came in 75, 50, 37.5 or 30 s. So four players keep up only if a pair is on the plot for 30 s or less on average. **To try first in play:** whether five are enough for four players, and whether 8 s of waiting are right.

**When a waiting thing stops counting** (Game Director): with the end of its 8 s, when it walks on. No 3 s are added. So everybody can see it: what stands still for you counts, what walks off does not. The 3 s are for blows and for a thing just let go. A twin you are bringing counts by itself, so nobody who comes a moment late loses the pair. If the two were already within 1 Block when the time ran out, the 0.5 s are finished and they count.

## Checks for the programmer

- Mirror the plot. The stall occupies the same middle six. All ten footprints fit at once. The five separations are unchanged and all lie in 12–30. No twin starts more than 14 Blocks from the middle. At 9 Blocks/s even E to E is about 3.1 s at running speed before turns or chasing, and 6.2 s there and back: inside the 8 s.
- Try placement at distances 10 and 11. A Base 21 Blocks away, such as the finished crooked house, changes nothing. Nobody loses a build.
- Remove one floor cell before the warning: the reason comes with the warning. Repair it before the Dim: the Night opens. Break it between the two: it waits, and says why.
- While the Night runs, dig a floor cell, place a Block and a lamp in the plot, from both PCs: all refused, and nothing leaves the bag. One column outside it works. After dawn it works inside too.
- For 1 to 4 players, with every pair brought together at once, the goal's last pair comes at the time in the table.
- Touch nothing. Both gloves of A meet after 2 s, walk past, and nobody gets a ticket. Push one: they count up to 3 s later, and not after that.
- Carry one and let go: it stands for 8 s. Bring its twin within that time and they count. Let its twin wander into it by itself: at 7 s they count, at 9 s they walk past. Carry the twin to it at 9 s: they count.
- Stand on just the right A. Both come at B. Occupy all five, let two intervals pass and clear two pairs together. Only one arrives immediately. Carry a boot across its mate at the counter. One pair scores on both PCs.
- Join from the opposite side, reach the goal, leave, then reach dawn with a cross pair. No sixth pair, falling goal, duplicate drop or boss.
