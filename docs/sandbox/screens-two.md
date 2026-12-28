# Screens, second sheet: everything that is new on the screen

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the UI/UX Designer (AI), after [the goal](../goal.md), decisions 30 to 37 and [QA's strict check](coverage-user-list.md). It goes on from [screens and controls](screens-and-controls.md). **Where the two differ, this one wins, and it says so.** On paper: nothing here is built or tried, and every number is a first guess.

Sizes are for a screen of 1920 by 1080. A wider screen shows the same picture with dark bars at its sides ([decision 66](../decisions.md)). "Step" is a step of [the roadmap](roadmap.md). Names follow [our words](words-and-story.md); new screen words are for the Writer to check.

**[Step 3 in play](screens-three.md)** gives the exact screens for that step. Where the sketches here look further ahead, follow that sheet for step 3. Section 7 below still owns the buttons.

**The short version**

- **Letters grow.** Never smaller than 27, which is 18 on a screen of 1280 by 720. The first sheet said 24; that was too small.
- One bar at the top is shared by bosses, World Events and golf. They never need it at the same time.
- **Two keys now fit everything you hold:** Z (LB and RB) is "the next kind", X in build mode is "the other side". So threads, paint, clubs and special shots need no keys of their own.
- In a screen, one button opens **a list of all you can do with a thing**. So nothing has to be remembered.
- Section 7 is the only key table. A small program checks that no key does two things in one situation. While filling it in I found nine clashes in the sheets, five of them at least partly my own; all are answered there.

**Rules for every screen**

| Rule | How |
|---|---|
| Letters | 27 at least, body 30, titles 36. The "125%" and "150%" settings come on top |
| A right-hand screen | 960 wide. Room for about 64 letters in a row and 28 rows. Every sketch below keeps to that. Measured at 27: the longest row is 753 wide in Arial and 829 in the broad Verdana, and there is room for 880. At 125% the tabs take two rows |
| Never by colour only | Everything has a shape, a number or a word as well |
| One chosen thing | It always has a frame with four corners. So arrows or a stick alone are enough |
| Nothing is hidden | What you cannot do is shown, with the reason in words |
| The game goes on | A hit closes the screen, and nothing is lost ([first sheet](screens-and-controls.md#sorting-safely-while-the-game-goes-on)) |

## 1. The display

```
+--------------------------------------------------------------------------------+
| (face) Wick  (~)          (clock) Toy March        37 of 90      .-----------. |
| [5 flames 100/100, Light] [=======>--------------] wave -        | small map | |
| (dial)(p)(p)(p)(p)(p)       a line of help for this Event        '-----------' |
| [friend: face, 5 flames ]                                  6 min  Drop   > 12  |
| [friend                 ]                                  84 deep  +210  9/s  |
| [friend                 ]                                  Head count 3        |
| (Wick) wants to come                                                           |
|                                 (the game)                                     |
|                                                                                |
| Reed: found a door!      Slope, up to the right · Front        Luck +10: beetle|
|                                Reach 5 · 84 more               + 12 Stone      |
|[1][2][3][4][5][6][7][8] (p)     [Z] Next shape                                 |
+--------------------------------------------------------------------------------+
```

### Every place on the screen

It replaces the places in section 2 of the first sheet. Checked by a program: none of them overlap.

<!-- places -->
| What | Left | Top | Right | Bottom | Step |
|---|---|---|---|---|---|
| Your health, Light, name, harmful effects | 48 | 48 | 494 | 176 | 1 |
| Dial of your set power | 48 | 182 | 96 | 230 | 5b |
| Good things that run, up to 8 | 108 | 188 | 438 | 224 | 3 |
| Friends, up to three rows, with a sign beside each | 48 | 240 | 412 | 448 | 1 |
| A friend's question | 48 | 456 | 364 | 532 | 4 |
| Typed lines | 48 | 850 | 598 | 1000 | 4 |
| Quick bar and potion count | 48 | 1014 | 598 | 1070 | 1 |
| The bar: boss, Event or golf | 540 | 24 | 1380 | 102 | 1 |
| One line under the bar | 540 | 110 | 1380 | 150 | 2 |
| Build strip | 610 | 950 | 1310 | 1006 | 1 |
| Help line, or whom you watch | 610 | 1014 | 1310 | 1070 | 1 |
| Small map | 1632 | 48 | 1872 | 198 | 4 |
| Pocket instruments, up to four lines | 1552 | 206 | 1872 | 350 | 4 |
| Card of a door | 1240 | 370 | 1872 | 840 | 2 |
| Picked-up things | 1500 | 850 | 1872 | 1006 | 1 |
<!-- /places -->

Friends move down by 40, whether anything runs above them or not, so they never jump.

### Arrows to friends, and pings at the edge (step 1)

For [#55](https://github.com/edisonmalasan/project-lantern/issues/55). An arrow is a disc of 72 with the friend's [face](#the-face-how-the-game-shows-who-somebody-is) in it, a point on its rim, and two lines of words: the name, and "84 Blocks". A ping looks the same but has a double ring, and its word stands where the name stands.

```
 left edge            right edge              top edge        bottom edge

 .--.                              .--.         .^^.             Reed
<|oo| Reed                 Reed    |oo|>        |oo|          84 Blocks
 '--' 84 Blocks       84 Blocks    '--'         '--'             .--.
                                                Reed             |oo|
                                             84 Blocks           'vv'
```

| Question | Decided |
|---|---|
| **When** | It shows when no part of the friend is in the picture, and goes when any part is. *The screen, not the rule,* waits 0.3 seconds before it shows one, so nothing flickers at the edge |
| **Where** | Draw a line from your Spirit to theirs. Where it leaves the picture is the place; then move the disc's middle inward until it is 60 from every edge. At the top and bottom it also stays 144 from the left and right edge, for its words. If you are not in the picture yourself, the line starts at the picture's middle |
| **Where it points** | From you to your friend. Sliding aside never turns it |
| **How far** | A straight line, middle to middle, to the nearest whole Block |
| **Its box** | Left and right edge: 36 up and down, 36 outward, 288 inward. Top and bottom edge: 120 to each side, 36 outward, 112 inward. A longer name is cut with "..." |
| **What it keeps free** | Every place of the table above that **shows at this moment**, with 12 between it and the box. Empty friends' rows count as free |
| **Sliding** | Along the edge, the shorter way; both the same: right or down. If an edge is full, on round the nearest corner |
| **Several one way** | Each keeps its own, in their order, spread about their true places. Middles are at least **96** apart at the left and right edge, and **252** at the top and bottom, where the words lie side by side. Exactly the same direction: the order of the friends' rows |
| **Too full** | Friends are placed first, then pings, the newest first. A ping without room is left out, a friend never |
| **Low, and a Ghost** | When it droops: [the Game Designer's rules](modes-and-together.md#arrows-and-pings-in-detail), two flames or fewer. A Ghost's is the mask with its fire out and one ember, and does not droop |
| **During a boss** | The same size: letters never go below 27. Only a ping's ring *in* the picture is half as big, for whoever is in the boss's place |

**There is room for all.** Three friends and four pings are seven marks. Beside everything step 1 can show at once, 15 fit; beside everything of step 4, bar, map and typed lines together, still 8. Reckoned, not seen.

**The picture is 14 Blocks high, so one Block is 1080 / 14 = 77 pixels, both ways.** It is then 24.9 Blocks wide; the "25" elsewhere is rounded. On a squarer window the picture is less wide in Blocks, and our 1920 wide surface gets higher than 1080. So the rule is given the picture's size, in Blocks and in pixels, and each place counts from the edge it belongs to.

**What a ping names,** also in the dark, is in [the Game Designer's rules](modes-and-together.md#arrows-and-pings-in-detail). With the right stick and nothing that way it says "Here" on the last Spot that is whole inside the picture, so you see your own ring. A ping that follows a Mob out of the picture goes to the edge like any other.

### The Event bar (step 3)

**It is the boss bar's place and size**, because an Event never runs beside a boss. When the Event ends in one (Drip Night, Night of Lost Things), the clock face turns into the boss's bar.

```
   .--.   THE FAIR HAS COME                       Wave 7 of 15
  ( /  )  [=====================>--------------]  310 of 400
   '--'   The same trick again: worth half                     >
```

- **The clock face**, 78 across, is always the same: twelve hours are the whole Event. An hour lights with a short stroke. So a glance is enough in every Event.
- **The name**, and one count in words and numbers. With waves: "Wave 7 of 15", and the bar is this wave.
- **The line under it** is one help sentence, for the first 10 seconds and when something changes.
- **The arrow** at the end of the bar points to the Event if it is not in view.
- **A minute before**, only the face stands there, empty, with "in 48 s". The sky warns you as well, so the bar is never the only sign.
- Further than 100 Blocks away you see only the face, without words.
- **A mini boss inside an Event** has a wider health bar over its own body and an arrow when out of view. There is no second bar at the top.

| Kind | Events | The count says |
|---|---|---|
| **A number** | Night of Lost Things, Drip Night, Toy March, Visiting Day, The Inspection, Snowed Under | "37 of 90" |
| **A number or something else** | All Aboard | "60 of 100 crew", and five small ships, whole or taken |
| **Time** | Falling Hour, High Tide, One Lamp Too Many | "4:10 left" |
| **Time, and what you lose** | The Movers | "2:30 to the Bright", and "3 things carried out" |
| **A clock you push** | The Long Dim | The face itself is the World's clock. Each Mob beaten moves the hand |
| **Things in a row** | The Parade, Lights Out, Almost Midnight | One small picture each: floats, lamps, great lamps. Done, now, still to come: full, ringed, empty |
| **Waves** | The Fair Has Come, Last Shopping Night (floors) | "Wave 7 of 15", "Floor 12 of 20", and your points |
| **Acts** | Opening Night | "Act 2 of 5", the puppet's courage as the bar, and "Claps 140" |
| **A tower** | The Quarters | "64 of 100", and under it always the tower's way: "From arm's length: counts double" |

**One Lamp Too Many** is for one player. Friends see only the name in that player's row.

The Night of Lost Things comes in step 2, before this bar. It has the plain form, next.

### The plain Event bar: the Night of Lost Things (step 2)

Follow [ticket 2R, including the ten decisions](ticket-night-of-lost-things.md#settled-by-the-producer-2026-12-28), [the plot](night-stall.md) and [the Writer's lines](words-step-2.md#the-night-of-lost-things-on-the-plain-bar). A friend joins at twelve pairs and looks to the right.

```
   .--.   The Night of Lost Things
  ( () )  12 of 30 pairs                         Tickets 14
   '--'
          Bring twins together. The stall stands to the right.
```

The open umbrella and `night.lost_things` sit in the boss bar's place. No clock, filling bar, arrow or button. Read the shared count on the left from `NightState` and `night.tickets` on the right from **your own Bag**. The tickets keep from Night to Night.

**A minute before the Dim**

On `Warning` show the umbrella and, for 10 seconds below it, `night.warn_left` or `night.warn_right` towards the counter, at any distance and also for whoever joins in that minute. Within 3 Blocks of the counter show just the umbrella. A glove walks past and a ticket drifts down. The plot stays open for repairs. On `BlockedAtWarning` use the bar and the line below for these three lines together for 10 seconds. At the Dim the Host checks again. Only this check decides. On `BlockedAtDim` show the current reason for 10 seconds, then clear it. The Night waits for a later Dim.

```
   The stall to the right cannot open like this.
   Something is built too near, above or below.
   Take it away: 10 deep below, 16 high above.
```

Each PC picks `night.no_stall_here` **inside the 30 × 15 plot**, otherwise `night.no_stall_left` or `night.no_stall_right` towards the counter. Below it show the Host's **first** failure and its `.do` line. Keep the order even if the player can see two problems.

| Host reason | Second and third lines |
|---|---|
| 1. `WaitFloor` | `night.wait_floor` and `night.wait_floor.do` for gaps, loose ground or a floor that is not full |
| 2. `WaitAir` | `night.wait_air` and `night.wait_air.do` for a Block or object in the 14 rows above. A built back wall inside the plot is fine |
| 3. `WaitBuilt` | `night.wait_built` and `night.wait_built.do` as drawn above. Check a player's work outside the plot against the stall itself, above or below. 10 Blocks holds it up, 11 clears it |
| 4. `WaitBoss` | `night.wait_boss` and `night.wait_boss.do`. “A boss is awake.” / “The Night waits for another Dim.” This can happen at either check |

**From opening to dawn**

| When | What each player sees |
|---|---|
| `Opened` | For 10 seconds under the bar, `night.start_here` **within 3 Blocks of the counter**, otherwise `night.start_left` or `night.start_right` towards it. Pick the side on this PC, also in a mirrored World |
| Joining late | Draw the current snapshot at once, including the matching stitches on both twins, even a cross one. Give the new arrival their own 10 seconds of directions. Never replay old notices or restart a friend's line |
| A pair scores | One short beat of the umbrella, no flash. Compare `PairsScored` with `Goal`. Below it use `night.pairs` (“19 of 20 pairs”), exactly there `night.pairs_reached` (“All 20 pairs”), beyond it `night.pairs_all` (“All 20 pairs, and 3 more”). Pass only the **extra** count as `{number}`. Pairs keep coming until dawn |
| Friends come or go | The goal rises with the largest party so far, 20, 30, 40 or 50. A new goal can turn “All 20 pairs” into “20 of 30 pairs”. Leaving never lowers it |
| Tickets arrive | Every connected player gets one, or two when different players moved the two mates. Use the Host's Bag update. A reward in `Owed` shows `quest.reward_owed` with the pickup and counts towards spending only once in the Bag |
| `FirstCross` | `night.cross`, “It is cross. Beat it, and it calms down.” Once per Night for 10 seconds. If a newcomer still has directions, put this below them until each expires |
| Over 100 Blocks from the counter | Collapse the bar to the umbrella. Timed notices, including directions, still have their own line. At 100 or nearer restore the current figures |
| A boss fight | Fighters keep the boss bar and its help. Put a timed Night notice below both, including a blocked notice. A boss woken after opening leaves the Night running for everyone. Restore the current Night bar after the fight if still open |
| `Dawn` | Clear the stall, twins, bar and old hints. For 5 seconds use `night.dawn.none` at zero, `night.dawn.one` at one or `night.dawn` with the **total** (“Everything wanders home. 23 pairs.”) |

**While playing**, show `refuse.twin_held` (“A friend is holding this one.”) in the help line when aiming the thread at a twin whose `HeldBy` names a friend. Check that same twin on a `NotYet` answer. For a dig, build, wall or object change on the reserved plot, `StallProtected` gives `refuse.protected.stall` (“Not while the stall is here.”). The reservation lasts only from opening to dawn.

**The Night's stall**

Tap E or D-pad up at either half of the counter, standing within 3 Blocks and free to act. Show `shop.stall` beside that binding. The right half opens directly. Move the umbrella, title, pair count and any live hint into the header so the page never cuts the bar in two. The balance replaces “Tickets 9”. Each friend shops independently while play continues.

```
+--------------------------------------------------------------+
|  The stall                              You have 9 tickets   |
|  (umbrella) The Night of Lost Things          12 of 30 pairs |
|--------------------------------------------------------------|
|        (coat)            [ boot ]             (glove)        |
|         soon          The Other Boot            soon         |
|                         10 tickets                           |
|                                                              |
|                        1 ticket short                        |
|                                                    [B] Close |
+--------------------------------------------------------------+
```

- **Top.** `shop.stall` and `shop.tickets_own`, or `shop.tickets_own.one` for “You have 1 ticket”. Count Claim tickets across your Bag. There are no coin, Sell or Swap tabs.
- **Middle.** Frame `item.other_boot` when [the Boot](ticket-boot.md#6-ten-tickets-at-the-stall) is on sale. Keep its `shop.tickets` price of 10 visible. The pale Outfit piece and Odd Glove have only `shop.soon` under their pictures. Skip them when moving focus. They have no button or price, even on `NotForSale`.
- **Buy.** Click, Enter or A on `shop.buy` sends one `BuyStall`. Keep the button pressed until the Host answers. Update from the buyer's Bag only, even when all four press together. A repeated request never spends again.
- **In place of Buy.** Once they have bought it in this Night (`WorldGuest.IsSoldOut`), `refuse.sold_out` alone, before all that follows (Trial (Producer, 2026-12-29)). Leave out `refuse.sold_out.do`: at the stall there is nothing new in the next Bright. Else at 0–8 tickets use `refuse.tickets` with the shortfall, at 9 use `refuse.tickets.one` as drawn (`TooFewTickets`). At 10 or more allow for the place payment can free. Only if the Boot still cannot fit show `refuse.bag_full`. Every refusal leaves the tickets in place.
- **Out of reach.** Above 3 through 5 Blocks keep the page with `refuse.too_far` in place of Buy. Restore the action on return. While healing or waiting out a press (`NotYet`, `TooFast`), keep Buy inactive. Never repeat the press on recovery.
- **Close.** Escape, Tab, E or B (`help.close`), a hit or fall as at [Crumb's shop](#crumbs-shop-as-step-2-has-it) (`refuse.shop_hit`), going past 5 Blocks, or dawn. If dawn beats an outstanding purchase (`ShopShut`), put `refuse.stall_gone` in the help line after closing, “Dawn came first. You keep your tickets.” The dawn total stays at the top.

**At Crumb's.** The Bag card uses `item.claim_ticket` and `item.claim_ticket.card`. Sell and Swap show `refuse.sell_ticket` (“Keep these. The stall takes them.”) in place of the action, even for a single ticket. Never offer tickets in return. On [What is this for?](#ask-crumb-step-2-ticket-2i) show `for.stall_takes` in row 3 and `for.pairs` in row 4. Both have answers, so omit `crumb.for_nothing`.

**Fit at 1920 × 1080 and 1280 × 720.** Checked Segoe UI, Arial and Verdana at 27 and 18 pixels. The longest notice, `night.start_right`, takes at most 683 of 816 and 455 of 544. The two counts fit side by side even with five digits each. Allow 24 pixels between them, 16 on the smaller screen. If words outgrow the row, move the right-hand count to the next line, also in the stall header.

With a third more width for words, break the directions between sentences and `night.wait_built.do` after the comma. Grow the notice down by 36 pixels per extra line (24 at 720), keeping the bar in place. Allow two lines for the Boot in each 276-wide slot, two for the Claim ticket card across 880, and two for each answer in Crumb's 580-wide column. Keep the price and action on separate rows. The help line can grow upwards to two lines.

### The Lost Postman (step 2, ticket 2T)

[Ticket 2T](ticket-postman.md) and [the Writer's lines](words-step-2.md#the-lost-postman). **A door on the paper means carry it. A folded map means find a chest. A label tied to a body means shots can turn to it.** The six wireframes leave out ordinary parts of the display. The figures and land stand in for the Artist's. The two lines marked **(T)** were proposals and are now [among the words](words-step-2.md#the-lost-postman).

| What you see | What you can do |
|---|---|
| ![Wick bats the middle letter back](look/postman/bat-1920.png) | **Swing.** The top letter is still coming. The middle one has turned pale and its two strokes trail behind it the other way. The lowest has already landed. *“Hit a letter back”* (T) appears as he winds up. |
| ![A dropped letter with a door 16 Blocks to the right](look/postman/dropped-1280.png) | **Take it.** Within 2 Blocks, *“Take it. Its door is near”* (`help.letter_take`). Tap E or D-pad up. Look above the letter before deciding. The ring runs out in 20 seconds. |
| ![Wick carries the letter with 43 seconds left](look/postman/carried-1920.png) | **Run.** *“Bring the letter to its door”* (`help.letter_door`) for the first 5 seconds. Follow the seal at the edge. Walk into the lone door, even if he is far behind. No second press. |
| ![Reed carries it, seen by one of three friends](look/postman/friend-1280.png) | **Let him follow.** Reed has the seal by their name. The door bears the same mark. *“Do not hit him. A friend has his letter.”* (`letter.friend`, T) One blow takes the letter from Reed and ends the chance of another from him. |
| ![The folded map between Reed and a ping](look/postman/chest-1920.png) | **Read the map letter.** The chest is 84 Blocks away. Reed's face and the two rings of a ping can point the same way. Only the reader sees the fold and clasp. |
| ![A marked chest, a shot turning over a wall and two addresses](look/postman/address-1280.png) | **Fire Returned Post.** Your address has two strokes, a friend's one. The dots trace the flight for this drawing only. At the far left the chest has come into view. Its mark has moved from the edge to the lid. |

**Batting and carrying**

- Show the swing button from the first warning, while a letter can still come your way. With Steel or a baton in hand, left mouse or H, RT on a controller. With one ready as your weapon, J or Mouse side 1, X on a controller. Show just the binding in use. A shot, flame or note can knock a letter down and gets no swing prompt. A Ghost gets neither prompt.
- The dropped letter lies still, seal up, with no streaks. In reach, give the distance **from the letter to the door**, 12 to 20 Blocks. Once the Host says who took it, remove the prompt on every PC. If two press together, only the carrier starts a clock. A full bag makes no difference. The carrier can keep fighting and cannot throw the letter.
- The carrier sees the distance **from their Spirit to the door**. Both distances are straight lines to the middle, rounded as for [a friend's arrow](#arrows-to-friends-and-pings-at-the-edge-step-1). As soon as the door is in view its own seal takes over. The arch stands on the ground, 2 Blocks wide and 3 high. It has no room card.
- Use [the bun's ring](#peg-and-the-two-first-quests-step-2-ticket-2j) again. It starts full at 45, with whole seconds rounded up at the lower right. Friends who know of the delivery see the ring alone beside the carrier's row and the envelope on the carrier. They see the door in the World and keep their own edge free. A late arrival reads the Host's time left. Nobody starts a fresh 45.
- Success clears seal, ring and arrow together. He bows for 1.5 seconds. The carrier and everyone within 20 Blocks of the door, including a Ghost, read `letter.thanks` for 5 seconds. Show each player's own drops at the lower right, including the extra stamp in the count. The pair count stays put.
- A hit **on him**, time up or a ruined doorway clears the signs and gives the carrier `letter.back`. A hit on the carrier changes nothing unless they fall. Falling or leaving gives the letter back too. At dawn a carried letter keeps its remaining time.

**The map letter**

In hand, `help.letter_read`, *“Read the map”*. Use the hand button (left mouse or H, RT). The potion shortcut still heals. On `ChestNamed` after reading, show `letter.named` for 5 seconds. On joining again, just restore the mark. The edge arrow gives a bearing through rock. It promises no clear way. In view, put the fold above the named Spot even in the dark, without lighting the chest or showing its contents.

Opening it yourself clears the mark however you got there. A friend opening the same chest keeps yours in place. On `NotNeeded` the map letter stays. Use the help line for `refuse.letter_named` if you have a mark, `refuse.letter_none` otherwise. Keep the first mark.

**The address**

The first hit with *Returned Post* ties a small label to the body hit, including a Boss Part. Put it above that body, clear of the health bar and behind attack warnings. A pale tag with two lines is yours. A dark one with one line belongs to a friend. One tag per body, yours on top if shared. Read each owner's expiry separately. A further hit with the bag renews or moves only that player's address. After 5 seconds or when the body goes, remove their mark. Someone joining sees the labels still in force.

The label shows who has written. Only the shot shows which address it chose. A straight Shot starts as aimed for 0.1 seconds, then turns to your address or, without one, the friend's with the shortest way. A way longer than 24 Blocks leaves it straight. A shot already flying keeps its choice even if the label moves. Give no promise of a turn to a flame, a note, a moth or a shot with its own special flight.

**What the ticket still needed, with my proposals** (the Producer accepted all seven on 2026-12-26; they stand in [the ticket](ticket-postman.md))

1. **The card teaches batting after you may have needed it.** Add `help.letter_bat` (T) with the swing button during the 0.6 second warning and flight, until your first successful return that night. When both actions are possible the dropped letter in reach wins the help line. Its 20 seconds keep running.
2. **A friend can undo the delivery with one swing.** Add `letter.friend` (T) for 5 seconds when a friend first sees him following, including on a late join. Clear it at once when he stops. Put this and the three short messages (`letter.thanks`, `letter.back`, `letter.named`) under the bar. Give the warning first place, then the result, then the map, then the night's ordinary help. Resume only lines still true and in time.
3. **The door and chest cannot both be pings.** `EdgeMarks` takes only friends and pings. Give it places for the door, Peg and the named chest on this PC, with the same boxes, sliding and 0.3 second wait. Place friends first, then the timed door, Peg, the chest and finally pings, newest first. Leave out the oldest pings first when full. Check all three friends, all three destinations and four pings along one edge.
4. **The bun and letter can belong to the same player.** Give their row two 42-wide signs side by side, letter first. Reserve 48 more to the right for the second only while it shows. At the lower right keep both times on one line, even with a half screen open. Show “Just sold” above as usual. If drops overflow the four lines, keep `quest.reward_owed` visible for a full bag and show remaining drops in the next free lines.
5. **“None” in `LostLetter` gives no reason.** A distant carrier cannot tell a win from a broken door by watching him bow. Add the outcome to the end of the delivery and tell the former carrier and everyone who saw it. Tell each recipient of the gift in the same step, even if they never saw him. Show thanks once, never from guessing at the clock.
6. **At dawn he can go before his letter does.** Keep the carried letter, doorway and deadline on the Host until the delivery ends, even after he leaves. Send that state to arrivals near the door too. Clear a loose letter at dawn. Honour the gift once after dawn, without a bow if he has gone.
7. **One tap can ask for two things.** Within 2 Blocks let taking the letter win over talking or opening a door, after handing Peg the bun. Show exactly what the tap will do. A second press can do the other thing. In build mode leave the strip alone until the player leaves build mode.

**Fit.** Run `node docs/sandbox/look/postman/make.mjs` to draw the six and check the lines. At 1920 × 1080 the type is 27, at 1280 × 720 it is 18. The eight lines from the Writer and both proposals take one line in Segoe UI, Arial and Verdana, allowing a third more width for translation. The final type and a fight with four players still need a look in play.

### The dial of your set power (step 5b)

- It hangs under your face and is there only while you wear a full set with a power.
- **Running:** a ring that fills, with the seconds in it: "12". **Ready:** the ring is full, a small bell stands in it, and it rings once, softly. So it is told by shape, number and sound.
- *Half of Me*, which you press twice, shows two paper halves while the second press is open.
- Pressed too early: the dial shakes, nothing else.

### What runs on you: up to eight, and three

**Two kinds, two places,** so nobody has to sort them in a fight. [Step 3](screens-three.md#3-potions-and-effects) starts with two timed potions and no shelves.

| | Harmful | Good |
|---|---|---|
| **What** | The seven lasting effects, three at most | Potions, dish, flask, Luck, what you touched or sit beside |
| **Where** | In your health display, beside your name | In a row under it |
| **Look** | White picture on a dark **disc** | White picture on a dark **square with cut corners** |
| **Time** | A ring that runs out | The edge runs out. In the last 10 seconds it blinks twice a second and shows the seconds |

- **Eight at most: those that end first.** A ninth is a small "+3" on the last. All are on the Gear page.
- **In a boss fight** only those stay that end within a minute.
- **What has no end** (a Street Fire near you, a beetle's Luck) is not in the row. It has a small house in the list on the Gear page.
- The picture is the **shelf's shape first** (a fist for Fight, a hammer for Work, a beetle for Luck, a plate, a drop for the flask), with the potion's own sign inside. So you see "one Fight potion ends" without knowing them all.
- Switch: "Good things: all, only those about to end, none."

### Luck (step 5b)

- **It is not on the display all the time.** When it changes, one line says so among the picked-up things: "Luck +10: a beetle", "Luck +0: the beetle has gone". Good Luck has a beetle, bad Luck an open umbrella.
- **The Gear page has the whole sum** (section 2). The notebook shows both odds.
- "Show my Luck beside the instruments" is a switch, off at first. "Never show Luck" is another, and then no line and no odds appear.

### Pocket instruments (step 4 to 7)

The first sheet allowed three lines. A joined watch shows twelve instruments, so:

- **Up to four lines, up to three values in a line.** A simple instrument takes a line for itself, with its name. A joined one puts its three in one line, each with a small picture in front.

| Line | Shows |
|---|---|
| Almanac | hand: "6 min" · dial face: "Drop" · vane: "> 12" (an arrow for the way, never only minus) |
| Street Plan | plumb line: "84 deep" · pin: "210 right" · ribbon: "9 a second" |
| Guest List | tally: "Trundler 41" · heads: "3 near" · glass: "rare: left" |
| Toolbox Lid | float: "40" · dial: "55 a second" · whistle: "brass" |

- **Which ones show** is chosen in the bag, by the list on each instrument. The Good Watch has one switch for each of its four lines.
- They go when a boss wakes and stay in an Event. A friend's instruments within 40 Blocks show in your free lines, with their face in front.

### What runs out while you move (steps 4 to 8)

Air, wings, a flying ride, a shape and a held breath all end, and you must feel when. **They never stand at the edge of the screen:** you look at yourself then.

- **Air** is eight bubbles round you, as the liquids sheet says.
- **All others:** one thin white arc beside you, 60 long. It shortens from the top. At the last quarter it gets a notch and ticks. Only one arc at a time, for what you are using now.

### Four ways to see yourself (step 4)

The user's list has four portrait styles. **Ours change how you see your own health**, with the same place and the same truth in each. Friends' rows follow.

```
  FACE (the standard)     WHOLE                PLAIN            GONE
  .--.  Wick              .--.   Wick          Wick             (nothing, until
  |oo|  ) ) ) ) (         /##\  ) ) ) ) (      Health  84 / 100  you are hurt or
  '--'  o o o  o o o      /  \  o o o  o o o   Light    6 /   9  hold Heal, then
                                                                 FACE for 3 s)
```

| Style | What it is | For whom |
|---|---|---|
| **Face** | Your mask with its flame and eyes, five flames, beads | Everybody |
| **Whole** | Your small figure from the side, in what you wear. It ducks, shivers and drips with you | Those who love their Outfit |
| **Plain** | No picture. Two lines with large numbers and two bars with five and three notches | Those who find pictures tiring, and small screens |
| **Gone** | Empty. It comes when you are hurt, below two flames, or while you hold Heal | Those who want only the World. Your own flame still sinks behind your mask, so the truth is never gone |

### Switches for what moves and shines (step 4)

**Settings, "What I see".** Each player for themselves. **A warning is on no list here: nothing can switch one off or fade it.**

| Switch | Choices (**standard**) |
|---|---|
| Camera shake | off to **full**, in ten steps. As today |
| Flashes | **all** (three a second at most), soft, none. None: a flash becomes a slow ring |
| Sparks and dust | **all**, half, none |
| Friends' shots and Helpers | full, **half**, faint |
| Weather in front of you | **all**, thin. Storms still push as strongly |
| Moving background | **on**, still |
| Moving pictures in the bag and on cards (Midnight's stars, moving dyes, runs of light) | **on**, still. This is our form of the list's "Inventory Effects" |
| Numbers for damage | all, **mine**, Clean Hits, none |
| Good things that run | **all**, about to end, none |
| Help lines | **on**, only new ones, off |
| Way of showing yourself | **Face**, Whole, Plain, Gone |

"Quiet picture", one switch on top, sets shake off, flashes none, sparks half, background still. It is asked once, at the first start, together with the size of letters: *"Is this easy to read?"*


## 2. Bag and gear

### One list for everything a thing can do

The bag now holds things you can join, dip, colour, show, drink from afar and hand over. A button for each would be ten buttons. So **Y (keyboard: Q) opens the list of the chosen thing**, and only what is possible now is in it, the most used first.

```
  +----------------------------+
  | Duckboards                 |
  | > Wear                     |
  |   Wear for looks           |
  |   What is this for?        |
  |   Favourite                |
  |   Colour                   |
  |   Put into a vault       > |
  |   Hand to Reed             |
  |   Throw away               |
  +----------------------------+
```

**Wear** comes first and does the next right thing:

| Case | What happens |
|---|---|
| It fits one place (brow plate, coat, boots, pet, Reel ...) | It goes there at once. What was there comes into the bag, into the place that has just become free, so a full bag never matters |
| An Accessory, and a place is free | Into the first free one |
| An Accessory, and none is free, or two of its kind are worn | The Gear page opens with the question *"Swap which one?"*, and only those that may go can be chosen. B leaves all as it was |
| Special shots, tools, and all that goes with you (pet, light, ride, cart, Reel) | The same line with the word that fits: **Load**, **Use this one**, **Take along** |

**Wear for looks** (step 3 for brow plate, coat and boots, step 4 for Accessories) stands under it, and only if the thing can be seen on you. A thing that is only for looks has this line alone, at the top. **For a worn thing** the list begins with **Take off**; for a loaded shot with **Unload**, for what goes with you with **Put away**. All words with their keys: [the words of the later steps](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a).

**This changes the first sheet:** X now sends a thing to the other side (hold X: half of it), and RT is free for turning tabs. Favourite moves into the list. With a mouse, sending is **Ctrl** and click. It was Shift and click, but Shift also dashes, and you can dash while the bag is open.

### The bag

```
+--------------------------------------------------------------+
| < [ BAG ]   Gear    Craft    Notebook >          Coins 1240  |
|--------------------------------------------------------------|
| In the quick bar                                             |
| [Tools][Hand ][Bow  ][Stone][Wood ][Lamp ][     ][     ]     |
|--------------------------------------------------------------|
| [All]  Weapons   Blocks   Materials   Potions   Other        |
| [*Can][Stone][Stone][Brass][Silt ][Cap  ][Oil  ][Rope ]      |
| [     ][     ][     ][     ][     ][     ][     ][     ]     |
| [     ][     ][     ][     ][     ][     ][     ][     ]     |
| [     ][     ][     ][     ][     ][     ][     ][     ]     |
| [     ][     ][     ][     ][     ][     ][     ][     ]     |
|--------------------------------------------------------------|
| Vaults  (Ticket) open   (Bottomless) 12 of 40                |
|         (Cold Box) at home   (Trunk) at home                 |
|--------------------------------------------------------------|
| [Sort]  [Into nearby chests]       Thrown away [Cap  12]     |
| the card of the chosen thing                                 |
+--------------------------------------------------------------+
```

- **Asked first:** nothing. It opens on what you looked at last.
- Things that are the same in every way share a place: Blocks, materials and special shots up to 999, all else up to 99. The corner shows the number, and a set's 1, 2 or 3.
- **With a controller:** left stick or D-pad chooses, A picks up and puts down, X sends across, Y opens the list, LB and RB turn pages, LT and RT turn tabs, B closes.

**Room:** with all 56 places (7 rows) and both lines of vaults, about 250 high is left for the card, six lines. That is enough; an eighth row would not be.

**Thrown away (step 3).** One place at the right end of the bottom row, so it is never beside something you press often. Its rim is dashed, also when it is empty. With something in it, its card says *"Gone when you throw away the next thing."*

- **Bring it back at once:** after throwing away, the frame stays on the place that is now empty, and its card says *"Thrown away: Cap, 12"* and under it *"Press again to get it back."* **A (or a click) there, and it is back.** This needs no new button: A on an empty place did nothing before. It ends when the frame moves on.
- **Bring it back later:** choose the place itself and press A or click. It goes into the first free place of the bag. If there is none it stays, and the card says so.
- **Putting something down on it throws it away,** also with the mouse. A favourite is refused, as always.
- Nothing asks "are you sure?" any more. In steps 1 and 2 the question stays, because the place is not there yet.

### Gear, in three leaves (step 3, grows to 8b)

Everything on one page would be a wall. So Gear has three tabs, turned like all tabs: **Worn, Looks, Strength.** The page always opens on Worn. **Three are enough;** a fourth is not needed.

```
+--------------------------------------------------------------+
| <  Bag   [ GEAR ]   Craft    Notebook >       Set [1] 2  3   |
|          [Worn]   Looks   Strength                           |
|--------------------------------------------------------------|
| Armour              Tools                                    |
| [Brow][Coat][Boot]  [Pick][Axe ][Hamr]          (o)          |
|                                                /|#|\         |
| With you                                        |#|          |
| [Glov][Bulb][Whel][Padd][Hush]                  / \          |
|  pet   light ride  cart  Reel                                |
| Shots, used from left to right                               |
| [Rope 34][Frost 8][     ][     ]                             |
| Accessories: 5 of 7                                          |
| [Sole][Wtch][Pin ][Rain][    ][ -- ][ -- ]                   |
|  move  find  trade safe  free  later later                   |
|--------------------------------------------------------------|
| Boiler Suit 3 of 3: down-hits bounce higher, with steam      |
| Power [C]: Let Off Steam, every 15 s                         |
|--------------------------------------------------------------|
| the card of the chosen place, or what fits into it           |
+--------------------------------------------------------------+
```

**Every place there is, with its rules,** stands in one table: [the gear sheet](gear-and-growing.md#every-place-a-player-has). This page only draws it.

- **It fits.** Four rows of places, never more than seven across, 56 wide in steps of 84: 588 of the 880 there are, and the figure beside them. With letters of 27 about 380 of the height is left for the card and what fits.
- **With a controller:** the places stand in straight rows, so up, down, left and right always go where you expect. The figure cannot be chosen. One more up from Armour are the sets.
- **Places appear when they can first be used.** Until then their row closes up; no grey row of promises. Only Accessories show closed places, because you can earn those.
- **The four shots:** the one in use has the bright rim; Z goes on. The number stands in the corner.
- **An empty Reel place shows Old Hush's own,** pale, because that is what you fly with. An empty Cart place shows the hand trolley in the same way. Neither can be taken out.

**Changing something without going back to the bag**

Press A (or click) on a place, and where the card stood you see **what fits there from your bag**, two rows of eight, and the card of the chosen one compared with what you wear.

```
|--------------------------------------------------------------|
| Fits here:  [Take off][Tin ][Lamp][Hill]                     |
| LAMPLIGHTER COAT        Armour 4, that is 2 more             |
|                         with it: 3 of 3                      |
```

A puts it on, B goes back. Nothing fits: *"Nothing in your bag fits here."* X on a place takes the thing off at once.

**What there is in each step**

| Step | Gear page |
|---|---|
| **1** | One leaf without tabs: Tools |
| With Rope, the first special shot ([version 2 of the Springbow](first-weapons.md)) | The Shots row. Not shown before |
| **2** | The same leaf, with **Armour** above, the line of the set, and "Armour 7: a hit of 34 costs you 32" |
| **3** | [Three Accessories, then four from The Last Bite](screens-three.md#2-gear-and-accessories). Looks for Armour and Accessory visibility. Strength takes the Armour line |
| **4** | Pet, looks of the Accessories, two colours, the three sets |
| **5a** | Light, ride, cart, Reel |
| **6 and later** | More Accessories, all colours |

**Step 2, as it is built first** ([#76](https://github.com/edisonmalasan/project-lantern/issues/76)):

```
+--------------------------------------------------------------+
| <  Bag   [ GEAR ]   Craft >                                  |
|--------------------------------------------------------------|
| Armour              Tools                                    |
| [Brow][Coat][    ]  [Pick][Axe ][Hamr]          (o)          |
|                                                /|#|\         |
|                                                 |#|          |
|                                                 / \          |
|--------------------------------------------------------------|
| Armour 7: a hit of 34 costs you 32                           |
| Lamplighter 2 of 3. With all three: near a light you         |
| placed, a heal costs 2 Light                                 |
|--------------------------------------------------------------|
| the card of the chosen place, or what fits into it           |
+--------------------------------------------------------------+
```

**Seven slots**

- A closed slot is a flat line, not an empty place. Its card says *"Opens after a boss further on"*. The boss's name appears once you have met it.
- **The kind stands under each slot, as a picture and a word.** With two of a kind worn, a third asks: *"You wear two of this kind already. Swap which one?"*, with the two side by side. It never just refuses.
- A joined Accessory shows its number of parts, "x4". Its card lists all it does, one line each.
- Two that use the same press (Glider and wings) ask in the same way.

**Looks**

**The same places at the same spots as on Worn, but each shows what is *seen*.** So nothing scrolls, and when you turn the tab the frame stays on your coat. Tools and Shots are not seen on you; in their room stand your thread's end and your Helpers.

```
|          Worn   [Looks]   Strength                           |
|--------------------------------------------------------------|
| Armour              Of yours                                 |
| [Hat ][Coat][ -- ]  [Hook][Help]             (you, large,    |
|   2    = 6                  9                   turning)     |
| With you                                                     |
| [Glov][Bulb][Whel][Padd]                                     |
|  pet   light ride  cart                                      |
| Accessories                                                  |
| [Scrf][Wtch][ -- ][Rain][    ][ -- ][ -- ]                   |
|   27   =            =                                        |
|--------------------------------------------------------------|
| BROW    you wear: Boiler plate                               |
| > Seen     Cake hat                            [Change]      |
|   Colour   2 Biscuit                           [Change]      |
|                              [How friends see you, small]    |
```

- **Marks on a place:** `=` you see the thing you wear · a flat line, nothing is seen · a thing without a mark is only for looks. The number is its colour. All three also stand in words below.
- **Seen** has three answers. [Change] shows them where the card stood: first *What you wear*, then *Nothing*, then everything in your bag that can be shown there.
  - *Nothing* leaves the looks thing where it is, only hidden.
  - *What you wear* puts it back into the bag. If the bag is full it says so, and nothing changes.
- A pet and a light have only two answers: their own name and *Nothing*. A ride and a cart are always seen.
- **What cannot be hidden:** the outline of your mask, your eyes, your flame and its colour, because they say who you are; and whatever carries you, while it carries you (wings, paper steps), because friends must see why you fly.
- **Colour:** choose the thing, then the pot. Each pot has a name, a number and a small pattern, and you try it on before one is used up. There are no pots in red, pink, violet or orange, and the thread itself keeps its own cold colour: only its end piece can be dyed.
- A looks place opens together with its Accessory place and does nothing but look.

**Strength**

```
|          Worn   Looks   [Strength]                           |
|--------------------------------------------------------------|
|  Armour 42    a hit of 34 costs you 24                       |
|  Luck  +15    see what it is made of                      >  |
|  Helper keys  2 of 3                                         |
|--------------------------------------------------------------|
|  Fight   [Coat  4:10] [Ear   1:52]                           |
|  Work    [Miner 3:00] [ free     ]                           |
|  Luck    [ free     ]                                        |
|  Dish    [Mint  7:20]                                        |
|  Flask   [Rust 14:00]                                        |
|  Near    (Street Fire) (right lamp)                          |
|--------------------------------------------------------------|
|  ( ) ( ) (*) ( ) ( ) ( ) ( )    Pearl Button: Armour +4      |
```

- **Armour is explained with a real hit**, the last one you took.
- **Luck** opens to its list: *"Right lamp +5, while near. Beetle +10, 3:12 left. Together 15."* At the limits it says "50 is the most".
- **Five shelves from step 5.** A third Fight potion asks before you drink it. In step 3 [the warning](screens-three.md#3-potions-and-effects) comes before losing **either** timed potion, even in a fight.
- **Seven rings** appear with the first one you fill. Empty ones have a small hint of shape, no words, until you have touched undo water once.

### Saved sets (step 4)

**Three sets, one press each: F1, F2, F3.** On a controller hold LB and press the D-pad left, up or right. (The gear sheet says hold View and D-pad; but holding View opens the map.) Your figure turns once, a small 1, 2 or 3 shows, done in half a second.

Not while a boss is awake, nor within 5 seconds of a hit; the *Library Card* allows one change in a boss's fight. Then it says "Not yet. Something has just hit you.", as elsewhere.

**A set holds:** brow plate, coat, boots, Accessories, the kinds in the four places for special shots, and looks and colours of all these. **Not:** tools, pet, small light, what you ride, cart, Reel.

**"Wear in every set"** is a line in the list of a worn thing (Y or Q). It writes the thing into the same place of all three sets, and its corner shows **"all"** instead of 1, 2 or 3. If another set wears it already in another place, it stays there. If another set has two of its kind already, that set is left as it is and named: *"Set 2 has two of this kind already."*

- **It is not the favourite mark.** A favourite means "never sort, store, sell or throw away this", and people mark their best things in the bag long before they wear them. With one mark for both, the next change of set would leave such a thing on, and nobody would know why.
- **It is no new rule for the program:** three sets that name the same thing already work (first row below). Wear something else there in one set, and only that set changes.

**What happens when a thing is in two sets**

A set is a list of *which* things, never a copy and never a place of its own.

| Case | What happens |
|---|---|
| The same boots in set 1 and set 2 | You change, and they stay on. That is the normal case, not a special one |
| You upgrade, tune, dye or join it | **Every set that named it now names the new one.** A joined one takes the slot of its first part. The slot of the other part becomes free |
| You take a joined one apart | The sets name its first part again. The others wait in the bag |
| You have two that are the same in every way | Either will do |
| Sold, thrown, handed over, in a chest | The slot shows a pale outline and "Not with you". The rest of the set still goes on |
| It is in a chest or vault nearby | The list says where: "In the chest STONE". One press fetches it |
| It lies in the Costume Trunk with set 3 | See below |
| More Accessories in the set than open slots | The last ones stay in the bag |
| You sell something a set needs | It asks once: "Set 2 uses this. Sell?" |

**The Costume Trunk** (step 7b) holds whole sets as things. So a thing can lie in it only once. If boots belong to set 1 on you and set 3 in the Trunk, they stay on you, and set 3 fetches them when you change. The Trunk's screen shows such a place with "worn now".

**Tests for the Programmer:** change 1, 2, 1 with the same boots in both: worn all the time, one pair in all. Upgrade them in set 1, change to 2: the upgraded ones. Sell them: both sets show "Not with you". Change sets with a full bag: nothing falls to the ground, because each thing takes the place of the one that comes out. "Wear in every set", then 1, 2, 3: worn all the time.

*Quick Change*, the prize of Quick Study, swaps only your looks: **F4**, or LB and D-pad down.

### Four vaults (steps 4, 6, 7b)

One screen for all four: the chest's screen, with 40 places, its own picture at the top and one line for its trick.

```
+--------------------------------------------------------------+
| BAG WITHOUT A BOTTOM            12 of 40      yours only     |
| [x] What does not fit in my bag goes here                    |
| [x] Drink, load and read from here                           |
|--------------------------------------------------------------|
| [Rest ][Glow ][Rope ][Chalk][     ][     ][     ][     ]     |
| [     ][     ][     ][     ][     ][     ][     ][     ]     |
| (three more rows)                                            |
|--------------------------------------------------------------|
| [Add to what is here] [Put all in] [Take all] [Sort]         |
| Your bag                                                     |
| [*Can][Stone][Brass][Silt ][Cap  ][Oil  ][     ][     ]      |
+--------------------------------------------------------------+
```

| Vault | Opened | Its line |
|---|---|---|
| **Luggage Ticket** | In the bag, anywhere | "Your lost bundle comes here" |
| **Cold Box** | E, beside it | "Stays fresh. Counts for cooking within 40 Blocks" |
| **Costume Trunk** | E, beside it | "Whole sets: choose one to change into" |
| **Bag without a Bottom** | In the bag, anywhere | The two switches above |

- All four stand in one row in the bag, so you see what you own, also from far away ("at home").
- While a boss is awake they are shut, with that word. What the Bag without a Bottom gives by itself goes on working.
- Things in vaults count in searches: "What is this for?" and crafting know where each thing lies.

## 3. Crafting

### The page (tabs and favourites step 5a; list and search step 1)

```
+--------------------------------------------------------------+
| <  Bag    Gear   [ CRAFT ]   Notebook >                      |
| [*] [All]  Weapons  Blocks  Materials  Potions  Other        |
|--------------------------------------------------------------|
| Search [ lamp_______ ]       [x] Only what I can make now    |
| At: Workbench, beside water  [x] From chests: 3, vaults: 1   |
|--------------------------------------------------------------|
| >*Lamp            make 4   |  LAMP                           |
|   Lamp post       make 1   |  Light for 12 Blocks around.    |
|   Hanging lamp    no wax   |  Your thread holds it.          |
|   Pocket Candle   no wax   |                                 |
|   Planter         make 2   |  Scrap     12 of 2   bag        |
|   ----------------------   |  Lamp oil   4 of 1   chest      |
|   Elsewhere:               |                                 |
|   Glow potion     Shelf    |  You have 6 already             |
|                            |  Goes into: 4 things         >  |
|                            |                                 |
|                            |  [Make 1]   hold: make more     |
+--------------------------------------------------------------+
```

- **Asked first:** nothing. It opens on "All", with what you can make now at the top.
- **Six tabs, the same as in the bag**, and a star before them for your favourites. A favourite recipe also stands at the top of its own tab. Make it one through the list (Y or Q).
- **The search needs no typing.** With a controller you go up to the field and press A: Steam's keyboard opens if there is one. The other way is to start from the thing: "What is this for?".
- **What stands near counts for the page:** the bench, and water, wax, brass or mist beside it. A recipe that needs more says it in words: "needs water within 3 Blocks".
- **From chests and vaults:** all within 16 Blocks (Cold Box for food: 40). Where each part would come from stands behind it. Your bag is used last if "Use my chests first" is on. A chest marked "not for crafting" and every favourite is left alone.
- The Host takes everything and gives the result in one step. For the **Brewing Shelf** (step 3), batches stay on the Shelf, save with the World and wait for whoever takes them: see [the third sheet](screens-three.md#brewing-on-the-shelf). If a friend was faster: "Somebody took the wax. Nothing is lost."
- **Controller:** LT and RT turn tabs, left stick the recipes, right stick the text on the right, A makes, hold A makes more, Y the list.

### Joining in several steps (step 5b)

The Joining Bench and the Clock Bench open the same page with another tab: **Join**. It shows a tree lying on its side, because that fits 28 rows and an arrow key.

```
| [*] [All]  Weapons  Blocks  Materials  Potions  Other [JOIN] |
|--------------------------------------------------------------|
|  ANYWHERE SHOES                         step 3    2 of 5     |
|  +- All-Weather Shoes                   step 2               |
|  |  +- Street Shoes                     step 1    [Join]     |
|  |  |  +- Running Start                 you wear it          |
|  |  |  +- Porter's Grips                chest STONE          |
|  |  +- Rain Shoes                       step 1               |
|  |     +- Duckboards                    Silt Rises, 1 in 25  |
|  |     +- Oven Soles                    not known yet        |
|  +- Second Step                         Pin Cellar           |
|--------------------------------------------------------------|
|  Street Shoes: run at 12, also on ice.                       |
|  Costs 4 Blue Copper and 260 coins.                          |
|  The Tuning of the first one stays: Striding                 |
```

- Every row says **where the part is, or where it comes from**, if you know it. So the tree is also a list of wishes.
- Only the join you can do now has a button. What you wear may be joined without taking it off; sets follow by themselves (section 2).
- **Before you say yes** it names what is new and what stops counting, such as the second Tuning.
- **Which Tuning counts:** the first thing's, so you choose by which one you put in first. The other's comes back when they are taken apart.
- **At the Clock Bench** the line reads *"Costs 4 Blue Copper."* and there are no coins in it. At Tam's: *"Costs 520 coins."* and no bars.

### Undo water (step 8a)

You hold a thing and touch the water. A small card asks. **Nothing ever happens by falling in.**

```
+--------------------------------------------------------------+
|  UNDO WATER                      in your hand: Newspaper Hat |
|--------------------------------------------------------------|
|  > Swap        Oven Mitts > [Newspaper Hat] > Winter Coat .. |
|                you get: Winter Coat. The Tuning stays        |
|    Take apart  4 felt, 1 glass come back                     |
|--------------------------------------------------------------|
|  Hold [E] to do it                         another way: Q    |
+--------------------------------------------------------------+
```

- **A circle is written as a line** with your thing in the middle and the next one behind it. So you can count how often you must dip.
- If a thing can become only one thing, the card has one line.
- What must never be lost is named: "The hour comes back too."
- Things that are part of a set say so, as when selling.

### Crumb's shop, as step 2 has it

[Who sells what](crafting-and-home.md#who-sells-what-steps-2-to-4). The [first sketch](screens-and-controls.md#a-residents-shop) shows later things: Tunings, "happy, 10% less", the Washing Line.

**E on Crumb** opens [the balloon with its list](#ask-crumb-step-2-ticket-2i). "Shop" is its first line. It works the same wherever Crumb is, also at the first lamp without a room.

**It follows [ticket 2H](ticket-shop.md),** which has taken over the five changes I asked for.

**Shop: three tabs, one job each.** LT and RT (Z and X) turn them.

```
+--------------------------------------------------------------+
| (Crumb)  [Buy]   Sell    Swap             You have 41 coins  |
|--------------------------------------------------------------|
|   Lamp oil                4   |  BUTTON, 12                  |
|   Rest potion            30   |  (its card)                  |
|                               |                              |
| Just sold            1-6 of 14|  3 coins each, 36 for all    |
| > Button, 12             36   |  Same price, until a minute  |
|   Paper wing              3   |  after the shop closes.      |
|   Stray Hand             16   |                              |
|   Felt, 40               80   |  [Buy]   36 coins            |
|   Lead pipe, 4           12   |                              |
|   Fur                     3   |                              |
+--------------------------------------------------------------+
```

- **What Crumb sells** in step 2 is lamp oil and the Rest potion, nothing else. Rope shots get their row with [version 2 of the Springbow](first-weapons.md); seeds, bait and the dish of the day in step 4.
- **A buys one.** Held, it buys the next after each answer. The coins change when the Host has answered, never before.
- On the Rest potion the right side says *"4 of 5 are still here for you today"*.

**"Just sold", under what Crumb sells**

- **One row for each thing you sold,** the newest on top. Selling more of the same makes its row larger, so twelve single Buttons are one row. The part is not there while it is empty.
- **A takes back the whole row** for exactly what Crumb paid, never a part of it. One press, one row: holding A does not go on to the next.
- **Up to 40 rows, six in view.** The frame going down moves the list. LB and RB (Page Up, Page Down) go on by six, the right stick or the wheel scrolls. *"1-6 of 14"* stands there only when there are more than six. At the 41st the oldest goes for good.
- **If it cannot be done, the row stays,** pale with a broken rim, and the reason stands in place of [Buy]:

| | In place of [Buy] | What helps |
|---|---|---|
| Too few coins | *"12 coins short"* | Sell something else; the row waits |
| No room for all of it | *"No room for all 12."* | Sell something else, a whole pile, or close, throw something away and come back within the minute |
| Both | The coins first, as the Host looks | |

```
+--------------------------------------------------------------+
| (Crumb)   Buy   [Sell]   Swap             You have 41 coins  |
|--------------------------------------------------------------|
| [Tool][Hand][Bow ][~St~][~Ha~][Lamp][    ][    ]             |
|--------------------------------------------------------------|
| [~*C~][~St~][Butn][Wing][Bras][~Be~][Oil ][Felt]             |
| [    ][    ][    ][    ][    ][    ][    ][    ]             |
| [    ][    ][    ][    ][    ][    ][    ][    ]             |
| [    ][    ][    ][    ][    ][    ][    ][    ]             |
| [    ][    ][    ][    ][    ][    ][    ][    ]             |
|--------------------------------------------------------------|
| BUTTON, 12         3 coins each, 36 for all                  |
| [Sell 1]           [X] Sell all 12                           |
| (its card)                                                   |
+--------------------------------------------------------------+
```

- **It is your bag as you know it,** with the quick bar on top, because things there can be sold too; only the tools in place 1 cannot. The tabs for weapons, Blocks and so on are left out: LT and RT turn the shop here.
- **One, or all.** **A sells one,** and held it goes on, one after each answer. **X sells the pile at once,** and holding X does the same: there is no "half" here. Mouse: click sells one, Ctrl and click the pile, the right button nothing.
- **What Crumb does not take is pale with a broken rim** (drawn `~`), so it is never told by colour alone. You can still choose it. Then the reason stands where the two buttons were:

```
+--------------------------------------------------------------+
| BELL BRONZE, 3                                               |
| This is a piece of a boss. Keep it.                          |
| (its card)                                                   |
+--------------------------------------------------------------+
```

The first that is true, in this order:

| Why not | The line |
|---|---|
| A favourite | *"This is a favourite. Take the mark off first."* |
| A thing of a Quest | *"Somebody is waiting for this."* |
| A piece of a boss, his weapons too | *"This is a piece of a boss. Keep it."* |
| Ground: stone, soil, sand, snow, ice | *"Crumb has enough ground already."* |
| Less than a coin: first tools, every hammer, hook, Platform, glass, brick, back walls | *"This is worth less than a coin."* |

- **Nothing asks "are you sure?",** because it can be taken back.

```
+--------------------------------------------------------------+
| (Crumb)   Buy    Sell   [Swap]            You have 41 coins  |
|--------------------------------------------------------------|
| You give 3 of                 |  You get 1 of                |
| > Button            12        |    Felt               2      |
|   Button             2        |  > Bed spring         0      |
|   Paper wing         5        |    Scrap             31      |
|   Lead pipe          4        |    Silt pearl         1      |
|   Felt               2        |  And 5 you do not know yet.  |
|--------------------------------------------------------------|
| 3 × Button for 1 × Bed spring                                |
| [Swap]     enough for 4 times                                |
| A swap cannot be taken back.                                 |
| (the card of what you get)                                   |
+--------------------------------------------------------------+
```

- **First what you give,** then A or right to the other side, then what you get. Left goes back to the first side. **B always closes,** here as in every screen.
- **Left is one row for each place in your bag,** not for each kind, because all three must come from one place. So Button can stand there twice. A place with fewer than 3 is pale: *"It takes 3 from one pile."* A favourite is pale too, with its own line. Boss's pieces, Blocks and things of a Quest are not in the list.
- **Right are materials of the same stage or lower that you have held once,** without the one you give. Under them, always in view, the others are only counted: *"And 5 you do not know yet."* If you know none, that line stands alone and there is no [Swap].
- **A swaps once.** Held, it waits half a second and then goes on, because a swap is final; the "times" count down. No room: *"Your bag is full."* in place of [Swap].

**A held button never leaves its row.** When the pile is gone, or the row, nothing more happens until you let go. So nobody sells or swaps the next thing by holding too long.

**When the shop shuts**

It shuts when you close it, when a hit takes health from you or from Crumb, when one of you falls, and when you are more than 5 Blocks away, pushed or on foot. The setting "a hit closes the screen" does not change that. At a hit or a fall the help line says for 5 seconds *"The shop closed, because somebody was hit."*

If "Just sold" has rows, one line stays at the lower right, lowest among the picked-up things:

```
   + 12 Stone
   Just sold  (ring) 42
```

- **The ring runs empty and the number counts the seconds down from 60.** So it is a shape and a number, never colour alone. It does not blink and makes no sound: you are in a fight.
- **For you only,** and only if there is something to take back.
- **Open the shop again in time,** and it is on the tab where you were, with the same rows; the line goes. A hit while it is shut does not begin the 60 seconds anew; closing it again does.
- At 0 the line goes without a word. It stays when Crumb falls: the next Bright may be a second away.
- **A button that was down when the shop shut does nothing until you press it again.** Otherwise A would jump and X strike.

**With a controller, all of it**

| | Controller | Keyboard and mouse |
|---|---|---|
| Open | Tap D-pad up at Crumb, A on "Shop" | E, Enter or click |
| Buy · Sell · Swap | LT, RT | Z, X |
| Choose a row or a place | Left stick, D-pad | Arrows, mouse |
| Buy one, take a row back, sell one, swap once | A | Enter, click |
| Sell the pile | X | Ctrl and Enter, Ctrl and click |
| Swap: to the other side and back | Right or A, left | Right or Enter, left; or point at it |
| Go on by six rows; scroll | LB, RB; right stick | Page Up, Page Down; wheel |
| Close | B, once, from anywhere | Escape, Tab, E |

**With four players**

- Everybody has their own window on their own screen, their own rows, 60 seconds and five potions. Nobody waits, and nobody sees or buys what a friend sold.
- **A hit on one shuts one shop. A hit on Crumb shuts all four,** and each sees the line and their own seconds.
- Over the head of whoever shops is the small open bag, as over anybody in a screen, so the others know whom to look after.
- Each shop covers the right half of its own screen only. Crumb stands still while anybody shops.

**What stands there when something is missing**

| | |
|---|---|
| Too few coins | The price stays readable, and in place of [Buy]: *"12 coins short"* |
| No Rest potion left today | *"No more for you today."*, and under it *"There are new ones in the next Bright."* If the Bright comes while you look, [Buy] is back |
| Your bag is full | *"Your bag is full."* Nothing is paid |
| Nothing to sell, nothing to swap | *"You have nothing that Crumb would take."* · *"It takes 3 from one pile."* |
| The Host has not answered yet | The button stays pressed in, and nothing else can be bought, sold or swapped so long |
| The Host says it has changed | The list is drawn anew, without words; nothing was paid |

**Peg's shop** is the same page with fewer things on it: [Peg](#peg-and-the-two-first-quests-step-2-ticket-2j).

**What is not there before step 3:** a price that says why it is lower. In step 2 every price is the plain one.

### Ask Crumb (step 2, ticket 2I)

The rules are in [ticket 2I](ticket-ask-crumb.md), the words in [the words of step 2](words-step-2.md#what-you-can-ask). **Wireframes, not paintings:** figures, land and letters stand in for the real ones. Of the look they show only what [decision 74](../decisions.md) asks of a screen: one deep field, thin dark lines, a pale rule that fades out, one small mark on the chosen row.

| | |
|---|---|
| ![The balloon at 1920 × 1080](look/ask-crumb/balloon-1920.png) | 1920 × 1080, keyboard, with the longest line Crumb has: 69 letters |
| ![The balloon at 1280 × 720](look/ask-crumb/balloon-1280.png) | The same at 1280 × 720, controller. Everything is two thirds as large, the letters 20 |
| ![The card at 1920 × 1080](look/ask-crumb/card-1920.png) | "What is this for?", for a Button |

`node docs/sandbox/look/ask-crumb/make.mjs` draws and measures them.

**Asking**

| | Keyboard and mouse | Controller |
|---|---|---|
| Begin, within 3 Blocks of Crumb | E | Tap D-pad up |
| Choose a line | Up, Down, or point at it | Left stick or D-pad |
| Ask it; ask it again | Enter or click | A |
| Close, from anywhere | Escape, Tab or E | B |

- **One balloon, with what Crumb says on top and what you can ask below.** It opens with one of Crumb's greetings. The answer takes the greeting's place, and the frame stays on "What now?", so pressing again is asking again.
- **One press, one answer.** Holding goes on to nothing. The words are there at once and stay until you ask or close; no clock takes them away.
- **The small rings on the row** say how many answers there are, and the full one which you hear. Without them nobody would know that asking again brings something else.
- The errand's line stands there only while there is one.
- **If Crumb stands at a lamp,** E is the lamp's as long as touching it would do something, then Crumb's. The help line names which.

**The balloon**

- 684 wide, letters 30, lines of 38. The rows are 46 high.
- **Two lines are enough for every line of Crumb's,** also a third longer in Segoe UI and Arial. In the broad Verdana and a third longer it can be three. Then the upper edge goes up; **the rows never move** under your finger. The real typeface has still to be measured.
- Its middle is over Crumb, its lower edge 90 above the cap, so that the open bag over a friend beside Crumb stays in view. It keeps clear of the friends' rows, the bar and the screen's edge. With no room above, it stands beside Crumb, on the side away from you.
- **It stays still on the screen while you read.** Only its tail follows Crumb.
- Warnings of attacks are drawn over it, as over everything.

**"What is this for?"**

- The balloon goes, and the right half opens: your bag on top, the card of the thing in the frame below. Moving the frame changes the card at once, because this PC works it out alone.
- **A goes into the card,** to the first underlined name; from there the arrows go from name to name. A on a name opens its card, with "Back" as its first line. A Mob's name is not underlined: it opens nothing.
- Each row has room for two lines of names, *It comes from* for four. Then *"and 4 more"*: choose it, and the whole card takes the place of the bag, with "Back" on top.
- *"No idea. But I'd keep it."* stands under the thing's name, over the four rows.
- What you wear is not in the bag; take it off to ask. The tools in place 1 are pale for the same reason. An empty place shows no card.
- **B closes everything.** Talking to Crumb again begins anew.

**It closes** when you close it, when you are more than 5 Blocks away, when a hit takes health from you, and when you or Crumb falls. Without a word, and nothing runs on: nothing can be lost here. A button that was down does nothing until you press it again. **The game never waits:** with the keyboard you can go on walking with A and D.

**Up to four at once**

- Everybody has their own balloon on their own screen and is at their own place in the talk. Nobody waits, and nothing is sent for it.
- You see that a friend is asking by the small open bag over their head, not what they hear.
- Crumb turns to nobody. A hit on one closes only theirs.

**Decided on 2026-12-25 and in the ticket:** `help.talk`, `help.choose` and `help.close` for the help line; `CrumbTalk` gives the rings their number and count; Crumb does not set out while a player is within 3 Blocks, 10 seconds at most.

### Peg and the two first Quests (step 2, ticket 2J)

The rules are in [ticket 2J](ticket-peg.md), the words in [the words of step 2](words-step-2.md#the-two-first-quests). Wireframes again: figures, land and letters are stand-ins. `node docs/sandbox/look/peg/make.mjs` draws and measures them. **(T)** marks what the ticket did not have when this was drawn. All ten are listed at the end, all are accepted, and [the ticket has them now](ticket-peg.md#13-what-the-screens-added).

**There is no list of Quests, no title and no counter on the screen.** What shows is one small bun with a ring, and only while a bun is warm.

| | |
|---|---|
| ![You take the bun](look/peg/bun-taken-1920.png) | **You take the bun.** 1920 × 1080, keyboard, with the longest words. [The same at 1280 × 720](look/peg/bun-taken-1280.png), controller |
| ![A friend carries it](look/peg/bun-friend-1280.png) | **A friend carries it:** the bun stands beside Reed's row |
| ![You hand it over](look/peg/bun-given-1920.png) | **You hand it over** |
| ![The empty frame](look/peg/door-1280.png) | **The empty frame,** with a door in your hand |
| ![A friend hung the door](look/peg/door-told-1920.png) | **A friend hung the door,** somewhere else in the World |
| ![Peg's shop](look/peg/shop-1920.png) | **Peg's shop.** [At 1280 × 720](look/peg/shop-1280.png) |

**Words alone**

The answers to "Carry the bun to Peg" and "Where does your door go?", and all that is said when you hand something over, **stand in the balloon without the list.** There is nothing to choose, so it is no screen: with a controller too you can run, jump and fight at once, and no button has to close it.

- 684 wide like [the balloon with the list](#ask-crumb-step-2-ticket-2i), at the same place, and gone in the same cases. It also goes by itself after 10 seconds. E beside the Resident opens the list again.
- **Four lines at most:** two sentences of two lines each. That holds in Segoe UI, Arial and Verdana, also a third longer.
- Only whoever pressed sees it.

**The bun**

| When | Whoever carries it sees | The friends see (T) |
|---|---|---|
| Warm | At the lower right, lowest of the picked-up things: the bun, a ring that runs empty, and *4:12*. In the last minute only seconds: *42* | The bun with its ring beside the carrier's row, without a number |
| Thrown, or lying there | Nothing more at the lower right; whoever catches it has the line | Beside nobody's row. The bun itself steams in the World, less and less |
| Cold | The bun cracked and without a ring, and *"Cold bun"*, for 5 seconds | The cracked bun for 5 seconds |
| Handed over | Peg's words and the reward | *"Reed brought Peg the bun."* in the line under the bar, and the reward |

- **It does not blink and makes no alarm.** The ring is a shape, the time a number, so colour alone says nothing.
- "Just sold" stands above it, if both run.
- **While a screen covers the right half, both lines stand at the lower right of the left half.** Otherwise the bun would go cold behind your bag.
- **It comes into the first free place of the quick bar (T),** and your weapon stays in your hand. To throw it to a friend: choose that place, then T, or LB and X.

**Where Peg is**

- **Peg sleeps:** Crumb says it once, in the balloon. Afterwards the same sentence stands on the bun's card in the bag, under *"For Peg. It stays warm for 5 minutes."* So nobody has to run back to hear it again. No arrow: looking for Peg is the Quest, and the knocking helps near by.
- **Peg is awake:** as long as you carry a warm bun, an arrow at the edge points to Peg, as [to a friend](#arrows-to-friends-and-pings-at-the-edge-step-1), with name and distance. Only you see it, and only while Peg is out of view.
- **Within 3 Blocks:** *"Hand over the bun"* in the help line. E, or a tap of D-pad up. It goes before the lamp and before the shop.

**The door**

- **On the screen there is nothing at all.** The chalk mark in the World is the whole sign, a broken pale line round the frame, so that it is no danger and no thread.
- *"Hang the door here"* stands in the help line **only while the frame is empty (T)** and you are within reach of it. If you have no door in your hand it stays all the same, with the picture of a door in place of the button.
- **With a door in your hand the frame of the thing you place jumps to the mark** as soon as it is within one Block of it. So a controller finds the right Spot, too.
- Placing it is placing as always: left mouse, or RT.
- It is done: Peg's words, for whoever hung it and is within 5 Blocks. All others read *"Wick hung Peg's door."*

**The reward**

Three lines among the picked-up things, for 5 seconds: *"From Crumb"*, *"+ 2 Rest potion"*, *"+ 60 coins"*. For the door *"From Peg"*, *"+ 3 Pot of paint"* with the three colours as patches, *"+ 60 coins"* (T).

**Peg's shop, where it differs from [Crumb's](#crumbs-shop-as-step-2-has-it)**

- **No tabs, for there is only one page.** LT and RT, Z and X do nothing. Peg's name stands on top.
- **Five rows:** Door 12, Table 40, Chair 40, Chest 40, Bed 60. The pot of paint comes as the sixth together with painting; A on it opens the 15 colours, "Back" is their first line.
- On the right the thing's card, *"You have 2"* and the button. No "Just sold", no limit for a day.
- **At the foot, always: *"Peg only sells. Crumb takes everything."*** There is no other place where somebody could try to sell.
- If your 60 seconds at Crumb still run, their line runs on beside the page.
- Buying, holding, too few coins, a full bag, a hit, walking away: as at Crumb's.

**With four players**

One bun, one bar for each: whoever carries it has the number, the other three the small bun beside that friend's row. Everybody has their own shop and their own words. The reward comes to all four at the same moment.

**What did not work in the ticket, and what I proposed** (all ten accepted by the Producer)

1. **Friends cannot see who has the bun.** The Quests' state says "out and warm", not with whom, and no PC is told what is in a friend's bag. *Proposal:* the state also says who carries it, or that it lies on the ground. It is sent again only when that changes.
2. **"Somebody is running with it already" is wrong when it lies on the ground.** It may lie in a hole for 5 minutes, and Crumb gives no other. *Proposal:* if nobody carries it, neither a player nor a mouse, Crumb gives a new one, and the old one goes in the same step, as with a cold one.
3. **The bun comes into the bag, not to the hand.** What is no weapon and no Block lands behind the quick bar (`Bag.Lay`), so throwing it from friend to friend begins with opening the bag. *Proposal:* it takes the first free place of the quick bar.
4. **Peg walks on while they thank you.** At 4 Blocks a second they are 5 Blocks away before anybody has read two lines, and the balloon closes. *Proposal:* Peg stands still for 4 seconds after taking the bun, then walks on.
5. **`help.door_frame` is there too early.** The mark comes when Peg moves in, while the door still hangs: "Hang the door here" before a door. *Proposal:* only while the frame is empty.
6. **The reward does not fit as it is worded.** "From Peg: Pot of paint, Kite Blue, 1" needs two lines at the lower right, three pots and the coins seven, and there is room for four. *Proposal:* one new line, "From {resident}" (it is `quest.reward` now), then the usual `pickup.line`; three pots are one line with three patches.
7. **The PC does not know which three colours it got,** least of all if they are in `Owed`. *Proposal:* the Host says to each player what they got, with the change to "done".
8. **With a full bag you read of a reward that is not there.** There is no sentence for `Owed`. *Proposal:* `quest.reward_owed`, now "Bag full. It waits.", under the lines.
9. **The ticket does not say from whom the bun's reward is.** Drawn: from Crumb, whose Quest it is.
10. **`refuse.peg_buys_nothing`, now `shop.peg_only_sells`, has no moment,** because Peg's page has nothing to sell with. Drawn as a line that is always there; its "when" in the words should say so.

### Nobody Home: the fight and the house (step 2, ticket 2L)

The rules are in [ticket 2L](ticket-nobody-home.md), the words in [the words of step 2](words-step-2.md#nobody-home). Wireframes: figures, house and land are stand-ins, the places and sizes count. `node docs/sandbox/look/home/make.mjs` draws and measures them. **(T) marks what the ticket does not have yet;** the list is at the end.

| | |
|---|---|
| ![The door shuts](look/home/door-shuts-1920.png) | **The door shuts.** The bar and one line. 1920 × 1080 |
| ![Moving in](look/home/moving-in-1280.png) | **Moving in.** The lamp has counted, the table has its turn, Wick guards it. A Gust runs, and Glim rides on it. 1280 × 720, controller |
| ![Fetch](look/home/fetch-1920.png) | **Below half.** Wick holds the stove open for Reed, and the next thing falls in |
| ![From outside](look/home/outside-1280.png) | **You come late** |
| ![It wants to sit down](look/home/won-1920.png) | **Won,** and Wick stands where the door will be |

**The view (T)**

**It holds still while you are in the fight, and shows the whole house.** A Block is 77 high and wide on the screen. The inside then lies from 424 to 1658 and from 223 to 840, and there every display stands beside it, above it or below it:

- health, bar and line lie over the roof, the friends over the left wall, quick bar and help line under the floor;
- both doors, both hooks and the stove are always in view, so every warning is too.

It slides there in 0.5 seconds when the door shuts, and follows you again when the fight is over. In a mirrored World it is the same view. If you open your bag it slides as always. On a squarer window the walls go out of the picture first, never the inside.

**What stands on the screen**

| When | What you see |
|---|---|
| **Before** | Nothing. The smoke and the lit window are in the World |
| **The door shuts** | The bar with *"Nobody Home"*, and *"The sign says EMPTY. It would rather not be."* for 10 seconds. A friend who comes in later reads it too |
| **You put something down** | Nothing on the display. The thing whose turn it is glows |
| **A kind has counted** | The bar goes down by its share in one move. *"A light. The house likes that."* for 5 seconds. **From now on three small signs stand at the right end of the bar (T):** lamp, table, chair. What has counted is full, the others are thin and broken outlines |
| **It tips** | Its glow is out. The first time: *"It fell over. Next time, stand beside it."* for 5 seconds |
| **Everybody has fallen** | With the fade, as today: *"Nobody Home was half won."* and under it *"The house still has a light on. Go in to try again."* They stay for 4 seconds where you wake |
| **Won** | The bar goes. *"Somebody lives here now."* for 5 seconds |
| **It has sat down** | *"The house is yours. Its door says if anything is missing."* for 5 seconds, never before the line above has had its time |

- **The signs come only after the first thing has counted.** Before that they would give away the best surprise of the fight. Afterwards they answer the one question left: what else? They also show a friend who joins how far it is.
- Every line fits in one row in Segoe UI, Arial and Verdana. In a language a third longer the last one takes two; it then grows downwards over the roof, when nothing fights any more.
- There is no clock and no number. A new line takes the place of an old one at once, except for the two after winning.

**The glow says two things (T)**

- **Whose turn it is, and how long still.** It begins as a rim and fills up from below. Full means: it counts. Each PC begins when it hears of the glow; nothing more is sent.
- **Where to stand.** Its light lies on the floor for exactly 2 Blocks to each side of the thing's middle, with a small upright at both ends. Whoever has their feet in it guards the thing. So the rule needs no words.
- Pale, like the lit window, never golden or orange: gold is Wick, orange is a warning. It has no `ink` edge, which belongs to warnings. The Art Director has the last word on it.

**The stove.** Shut, it is dark and still. Open, it is pale inside and has the bright rim of a hook: *here a thread holds.* When only a moment is left the little door trembles.

**The chair.** *"Sit down"*, E or a tap of D-pad up. **In the fight the line shows only while sitting still calms the house (T):** not for whoever has had their turn, and not at a chair that has done its work. A Ghost has it too.

**From outside.** Whoever stands within 3 Blocks before a shutter while the house fights reads *"Walk on, the door lets you in"* (`help.home_in`), in the place of the help line, without a button. They have no bar yet: it comes with the first step inside.

**It wants to sit down.** A pale broken outline shows where doors and lintels will be (T), for everybody, as long as somebody is in the way. Whoever stands in it reads *"Make room. The house wants to sit down."*

**Refused.** *"Not while the house fights."* and *"Nobody can dig these walls."* stand in the place of the help line, once, and again after 5 seconds, as all refusals.

**What it gives.** *"+ 12 House nail"* and, the first time, *"+ 1 Latchkey"* at the lower right, with what waited there during the fight. The house's own door card, workbench and Crumb's moving in are as everywhere: nothing new.

**Four players.** The view and the bar are the same for all in the fight. Three rows of friends still lie on the wall. Guarding needs one of them, anyone, so nobody is named.

**What does not work as the ticket is written, and what I propose**

1. **Nothing says where to stand.** "Within 2 Blocks" decides the fight, and the only hint is one line after it has gone wrong. *Proposal:* the light on the floor is as wide as the rule. The Host's rule stays; only its picture is bound to the number.
2. **Nobody learns that there are three things.** The bar goes down by a third, but a blow does that too. *Proposal:* the three signs, from the parts that are told anyway.
3. **A friend outside sees only a shut house.** That a shutter lets in whoever walks against it is not to be guessed, and digging says "Nobody can dig these walls." *Proposal:* a new line, `help.home_in`, now "Walk on, the door lets you in".
4. **The view is not settled.** If it follows the player, one door is out of the picture, and the friends' rows can lie over the room. *Proposal:* the view above.
5. **Fetch falls where you stand to hit the stove.** Columns 6 and 7 are the only free place before its door. A bench there takes the blows meant for the stove, and the first one throws it out. *Proposal:* columns 8 to 15. Two things 4 apart still fit.
6. **One wrong swing throws out the thing you are guarding.** A fetched bench that has the turn goes at any blow. *Proposal:* while it glows, a blow does nothing to it. The Game Designer may want it otherwise: then it must at least look different.
7. **"Sit down" stands there and does nothing.** Both limits, once for each player and once for each chair, are the Host's, and the ticket tells them to nobody. *Proposal:* the order for the calm names the player and the chair; every PC remembers them until the fight ends.
8. **"Make room" does not say where.** *Proposal:* the outline. A PC knows the house's place and that it is won, so it can also see by itself whether its own player is in the way.
9. **By what does a Guest's PC learn that the house has sat down?** `home.yours` is for everybody, once, not on opening, but the ticket names no message for that moment. The Lead should say which one carries it.
10. **With a full bag** the nails are owed, and no line says so. *Proposal:* the same line as for a Quest's reward, `quest.reward_owed`, "Bag full. It waits." It takes one line at the lower right in all three fonts, also a third longer.

### "What is this for?" (step 2 with Crumb, full in 5a)

How it is in step 2: [Ask Crumb](#ask-crumb-step-2-ticket-2i), with four rows and Crumb's words. The drawing here shows step 5a.

One card for every thing in the game, from any list, also from a chest or the notebook.

```
+--------------------------------------------------------------+
|  COG                        you have 6: bag 2, chest PARTS 4 |
|--------------------------------------------------------------|
|  You make from it    Clock Bench, Lever, Ticker, Pin organ   |
|                      Boiler Suit brow, Toymaker boots  + 8   |
|  It swaps into       nothing                                 |
|  Somebody wants it   Click buys it: 4 coins each             |
|  It wakes            nothing                                 |
|  It comes from       Stilt Wheel, often                      |
|                      Wheelhouse, in the Night Shift          |
|--------------------------------------------------------------|
|  And 3 things you do not know yet                            |
+--------------------------------------------------------------+
```

- **Five questions, always in this order.** A row without an answer stays and says "nothing", so you learn that you may sell it.
- Choose any name in it, and its own card opens, with "Back" as its first line. B or Escape closes everything, as everywhere.
- **It never spoils:** what you have not met is only counted.
- Crumb says the same aloud, one at a time, for those who like people better than lists.

## 4. Building

### Build mode with everything new (steps 1, 2, 5a, 7a)

**Two keys do all of it.** They mean the same whatever is in your hand.

| In your hand | **Z** (LB and RB): the next kind | Hold it: the choice card | **X** (LB and X), in build mode: the other side |
|---|---|---|---|
| Block, hammer | Full Block → Half Block → Slope, up to the right → Slope, up to the left → Ceiling, up to the right → Ceiling, up to the left → Platform where the material allows it | Pictures in that order, with the chosen name and its card below | Front or back wall |
| Thread tool, Spindle | Channel: plain, knotted, beaded, twisted | The four, each with an eye to hide it | Lay or take away (Spindle also: one to all) |
| Switch clips | – | – | Fit or take off |
| **A back wall** (after X, step 2) | Stone, timber, brick, glass | [The four, with how many](#the-four-back-walls-step-2) | Back to the Block |
| Brush, paint roller | Your last six colours that you still have | [The colours](#paint-step-2-coatings-5a): 15 in step 2, all 27 and three coatings later | Block or back wall |
| Scraper | Nothing in step 2. From 5a: colour, coating, both | – | Block or back wall |
| Litter bag | The next bit of this Biome | Biomes and bits | – |
| Golf club (no build mode needed) | Tapper, driver, lifter | The three with their arc | – |
| A Shot weapon | The next of your four places for special shots, then plain shots | The four, plain shots, and what else lies in the bag, with numbers | – |
| *Small Change*, *Bottle Rocket* | Coin, Popper | The same | – |

The key says "kind" on its help line, for instance "[Z] Next colour".

- **The hammer.** Use [the shape names](words-step-2.md#the-shapes-of-a-block) in button order, `shape.full`, `shape.half`, `shape.rises_right`, `shape.rises_left`, `shape.ceiling_right`, `shape.ceiling_left`, then `block.platform`. Hold Z or hold LB and RB together for the pictures. Give the selected name its own line and its `.card` up to two lines. The first hint on the front is `help.hammer`. After that, show `help.shape` beside Z or LB + RB.
- **The build strip** above the help line reads *“Slope, up to the right · Front · Reach 5 · 84 more”*. Use `shape.rises_right`, `build.front`, `build.reach` with the current reach and `build.more` with the available count. While drawing, replace just the last part with “14 of 84”.
- **Taking** (middle mouse or Ctrl; LB and A) takes **what is under the frame into your hand, with its shape, colour or channel.** On a painted Block with the brush in hand it takes the colour.
- **Cancel a line, box or stroke with Swap** (Q, or a tap of LB). The first sheet said the Tether button. That cannot work: you may be hanging on that very thread while you draw.
- **C stays the set power, in build mode too,** because the Scaffold set's ladders are wanted exactly there. It was "take a Block" in the first sheet.

**When the strip needs two lines**, keep the shape and side together, then the reach and count. Drop the middle separator at the break. Centre both lines.

```
   Ceiling, up to the right · Front
         Reach 5 · 9999 more
```

Allow 12 pixels at each end at 1920 × 1080, 8 at 1280 × 720. That leaves 676 and 450 whole pixels for words. The longest example fits on one line in Segoe UI and Arial at 27 and 18. In Verdana it needs 722 and 482 pixels, rounded up. Split as shown, the longer line takes 408 and 272, leaving room for a third more.

Keep the lower edge still and add 36 pixels above (24 at 720). If the help line also wraps, move the whole strip up by the same amount again. Keep both boxes clear of edge arrows.

**The same small house, both ways**

| | Keyboard and mouse | Controller |
|---|---|---|
| Open it | B | Press the right stick |
| Floor of 12 | Left button held, move, let go | RT held, D-pad or right stick, let go |
| Slope for the roof | Z, Z, then click | LB held, RB, RB, let go; RT |
| Back wall | X, then draw | LB held, X, let go; then RT |
| Paint it | Number of the brush, hold Z, choose, draw | LB held, right stick on the brush; LB and RB held, right stick chooses; RT |
| Leave | B, or just attack | Press the right stick, or X |

### The four back walls (step 2)

[The rules](crafting-and-home.md#back-walls-step-2) are the Game Designer's. This is how it looks and feels.

**X with a Block, a back wall or the hammer in your hand, in build mode, goes to the back, and X again to the front.** A Block that has a back wall of its kind (stone, timber, brick, glass) starts with that one, any other with the one you used last.

**Z goes to the next of the four, holding Z shows them:**

```
   +----------------------------------------------+
   |  BACK WALL                                   |
   |  [Stone ]   [Timber]   [Brick ]   [Glass ]   |
   |     59         24         8         none     |
   |  Glass: daylight comes through               |
   +----------------------------------------------+
```

- **The number is what you can still put up:** loose back walls, and four for each Block of that kind in your bag. So nobody has to reckon or to make them first. The Block becomes four at the moment you need the first.
- A kind you have nothing of is pale, with "none" under it. Z leaves it out.
- **The build strip** reads *“Glass back wall · Back · Reach 5 · 32 more”* (`wall.glass`, `build.back`, `build.reach`, `build.more`). Use the same break after the side.

**While you work on the back**

- Blocks in front go pale, **for you only,** so you see what is behind them. Mobs, warnings and friends stay as they are.
- **Spots without a back wall have thin slanting lines,** within your reach. So a hole in the room is seen at once.
- The frame shows the wall before you put it up; with glass, what you will see through it.
- **One Spot:** tap. **Many:** hold use and move. On the back this draws **a box** instead of a line, because a wall is an area: *"40 of 59"*. Spots with a Block or a wall in them are left out by themselves. Swap (Q, or a tap of LB) cancels.
- **Taking down:** the hammer, and X. Two Spots at a stroke, both framed. In front of a natural wall the help line says *"This wall gives nothing back"*

| Why not | What you see: a broken frame, and the words |
|---|---|
| A Block stands there | *"A Block stands in front of it."* |
| Another back wall is there | *"Take the old wall down first."* With the picture of the hammer |
| Nothing beside it | *"It needs a Block or a back wall beside it."* |
| None left | *"You have nothing to make this wall from."* The box fills as far as it lasts |
| The bag is full, and a Block would have to become four | *"Your bag has no room for back walls."* |
| A boss's place, the World's edge | The line of the front: *"This has to stay."* |
| Too far | Nothing but the frame, which stops at your reach |

**The words come once, and again after 5 seconds or for another reason,** as for all refusals. They stand in the place of the help line, 700 wide. The longest takes 486 in Arial, 648 when another language needs a third more. In broad letters that can be 749: then it takes two lines, and the build strip above makes room while it stands.

**Both ways, a room 10 wide and 5 high from stone**

| | Keyboard and mouse | Controller |
|---|---|---|
| To the back | B, then X | Press the right stick; LB held, X |
| Glass for the window | Z, Z, Z | LB held, RB three times |
| Fill | Left button held, move across, let go | RT held, right stick or D-pad, let go |
| Leave | B | Press the right stick |

### What the door tells you (step 2)

[What a room needs](crafting-and-home.md#what-makes-a-room-count). **Press E at a door** (controller: a tap of D-pad up), and a card with eight small pictures appears at the right edge. It is no screen: you go on walking, building and fighting, and **the pictures change while you build.**

```
   +----------------------------------------------+
   |  Not a room yet                      6 of 8  |
   |  [Door ]   [Light]   [Table]   [:Chair:]     |
   |   yes       yes       yes       missing      |
   |  [Walls]   [Back ]   [Size ]   [Safe ]       |
   |   open!     yes       48        yes          |
   |                                              |
   |  Something is open: 6 to the left, 3 up.     |
   |  A chair is missing. Any kind will do.       |
   +----------------------------------------------+
```

- **What is there** is a full picture with "yes". **What is missing** is a broken outline with a word. Never by colour alone.
- **Under the pictures stand at most two sentences,** the first two that apply, in the order of the table. More would be a list of chores. "Left" is always the side, never what remains.
- **Room for the words:** the card is 632 by 470. Pictures of 48 and lines of 32 leave 138 under them: four lines, so each of the two sentences may take two. The longest is 635 wide in Arial, 956 in broad letters and a third longer; two lines hold 1168.
- **The gap is shown in the World too:** a frame beats slowly round the open Spot, for you only, and your flame leans that way. If it is out of view, the sentence is enough.
- **Which room?** The one you stand in. If you stand outside, the one behind the door. If neither side closes, the smaller.
- **It goes** with E again, when you are more than 4 Blocks away from both the door and the room, when you are hit, and when a boss wakes. No button inside it, nothing to choose.
- **In build mode** the controller's D-pad moves the frame, so open the card first. It stays while you build.
- If "doors open by themselves" is off: tap E opens the door, hold E shows the card.

| # | What is wrong | Picture | Sentence |
|---|---|---|---|
| 1 | A gap in Blocks | Walls: *open!* | *"Something is open: 6 to the left, 3 up."* |
| 2 | A back wall is missing | Back: *open!* | *"A back wall is missing: 2 to the right, 1 up."* The nearest one; the next when it is closed |
| 3 | More than 400 inside, and no gap found | Size: *over 400* | *"More than 400 inside, or open somewhere far off."* |
| 4 | Fewer than 30 inside | Size: *22* | *"Too small: 22 inside. It needs 30."* |
| 5 | Lower than 3 | Size: *2 high* | *"Too low. It needs 3 Blocks up to the ceiling."* |
| 6 | Light, table or chair | that one: *missing* | *"A chair is missing. Any kind will do."* Two missing: *"Two things are missing: Light, Chair."* All three: *"Still missing: a light, a table and a chair."* |
| 7 | Sick ground within 12 Blocks | Safe: *too near* | *"Sick ground is only 7 Blocks away. It needs 12."* Only in a World that has an evil |
| 8 | A boss's place | Safe: *no* | *"This place belongs to a boss. Nobody moves in here."* |

While something is open (1 to 3) the other pictures still count what stands between you and the gap, so building in any order pays.

**When all eight are there**

```
   +----------------------------------------------+
   |  (face) Crumb lives here             8 of 8  |
   |  since Bright 3                              |
   |                                              |
   |  One Resident for each room.                 |
   +----------------------------------------------+
```

| | The card says |
|---|---|
| **Free, and somebody waits** | *"A room! Crumb is coming."* |
| **Free, nobody waits** | *"A room, and it is free."*, and under it *"Listen for a knock."* |
| **Somebody lives here** | Their face and name, as above. The eight pictures are left out |
| **Somebody lives here, and a wall is gone** | Name and pictures, and two sentences: *"Crumb stays. But something is open."*, then *"Something is open: 6 to the left."* |

From step 3 on, the marks of [the four wishes](crafting-and-home.md#happy-residents) stand under the name.

### The thread view (step 5a)

**While a thread tool is in your hand, the World steps back:** Blocks at half strength, no weather, machine parts and threads on top. Warnings stay in front, as always. The rest of the time no thread is drawn, unless you wear the Thread spectacles.

**Four channels, four shapes.** Seen from as far as the camera goes, and in grey:

```
   plain     ----------------->-----------------     a smooth line
   knotted   ----#------#------>----#------#----     a knot every Block
   beaded    -o-o-o-o-o-o-o-o->o-o-o-o-o-o-o-o-      beads, close together
   twisted   /\/\/\/\/\/\/\/\/\>/\/\/\/\/\/\/\/\      two strands round each other

   dark      ----------------->-----------------     thin
   lit       =======*=========>========*========     twice as thick, and small
                                                     lights run along it
```

- **All four in the same pale colour.** So nobody asks "which one is green". The Art Director may add a tint, never instead.
- The arrow in the middle shows from where to where.
- **A line under a chosen part** says what it feels: *"Odd one: 2 of 3 lit, so it is dark."* That sentence is the best help there is for building with gates.
- **Hiding a channel** is for your own eyes only. The build strip then says "Twisted hidden", so nobody thinks it is broken.
- A part with more than 150 of its circuit's 200 parts says how many are left; at the World's 4,000 likewise.

**Laying one thread:** aim at a part, use; aim at the next, use. A pale line follows your frame and turns into a broken one with a cross when it is too long (16) or the part takes no more.

**Not the Tether** (decided, and the machines sheet says the same). Everywhere else the hand decides what the main button does, and the Tether is only for holding and swinging; a lamp is both a hook and a part of a machine, so a tap there would mean two things.

### The Spindle's boxes (step 7a)

```
      box 1: senders               box 2: receivers
     .- - - - - - - .             [===============]
     | 1 (eye)      |             [ 1 #    2 #    ]
     | 2 (lever)    |  ----->     [ 3 #    4 #    ]
     | 3 (plate)    |             [               ]
     '- - - - - - - '             [===============]

   In order: 1 to 1, 2 to 2, 3 to 3.  Number 4 stays without.
   12 of 40 threads.      [Z] Plain    [X] One to all    let go: lay
```

1. Hold use and drag the first box round the senders. Its edge is **broken**.
2. Drag the second round the receivers. Its edge is **double**. Now the numbers stand on every part, and pale threads show what will come.
3. The build strip names the way: *in order* or *one to all*. X changes between lay, one to all, and take away. (For the Spindle that is "the other side".)
4. Use again: done. Swap: nothing happened.

With **clips**, one box is enough. Blocks that may not have one get a small cross. **Controller:** the D-pad moves the corner one Block at a time while RT is held, the right stick glides it.

### Paint (step 2, coatings 5a)

The rules are in [ticket 2K](ticket-paint.md), which wins where the two differ; the words in [the words of step 2](words-step-2.md#back-walls-and-paint).

**In step 2 there are 15 colours,** those that Peg sells:

```
   +----------------------------------------------+
   |  PAINT                 brush . front         |
   |   1    2    3    4    5    6                 |
   |  [~~] [//] [..] [##] [||] [oo]               |
   |   30   --   --   12   --   --                |
   |   7    8    9    10   11   12                |
   |  [vv] [==] [::] [xx] [++] [^^]               |
   |   --   --   --   --   --   60                |
   |   25 Chalk    26 Ash      27 Soot            |
   |  [  ]  --    [''] 30     [%%]  --            |
   |                                              |
   |  4 Pear: enough for 12 Blocks                |
   +----------------------------------------------+
```

- **The twelve deep patches are not there.** Not pale and not locked: nobody could say what opens them before Smudge comes in step 6. Their row appears when you have seen the first deep colour, and **no number changes then,** which is why Chalk is 25 from the first day. The row of coatings comes in the same way in 5a.
- **Under each patch: for how many Blocks or walls you have paint.** A pot is 30, and what is left in an open one counts too. An open pot is no longer in your bag, so this is the only place that shows it. "--" is a colour you have no pot of; it can be looked at but not taken, and the line says *"3 Mustard: Peg sells it, 12 coins."*
- **Z goes through the last six colours you used and still have.** With only one pot nothing happens.
- **At the foot, the first time it is open:** *"Only danger is red, pink, violet or orange."*
- **The head says the side only in build mode.** Outside it there is none to choose.

**The three tools**

| | One press | Uses |
|---|---|---|
| **Paintbrush** | One Spot | 1 for each Spot that changes |
| **Paint roller** | 3 × 3, as far as you reach | The same, so 9 at most |
| **Scraper** | **One Spot** | Nothing, and gives nothing back |

- **They come with a pot,** whichever of the three you do not have. There is no other way to get one. **Among the picked-up things they share one line, three small pictures without words:** the reward for the door has three lines already, and there is room for four. If they had no room in the bag, the line about the full bag stands there instead. *"What is this for?"* says *"A pot of paint, if you have none"*. In a list the name is always *Paint roller*; only the card's head says *Roller*.
- **One stroke keeps to one side.** In build mode X says which. Outside it the first Spot decides, until you let go: the Block there, or the wall if there is none. So rolling a wall never colours the floor.
- **Before you press,** what will change already shows its new colour, for you only. With the roller these are all of the nine that take it; the others stay as they are.
- **In build mode** you draw first, a line in front and a box at the back as with Blocks, and it says *"9 of 12"*. It is laid when you let go; Swap cancels it. **Outside build mode** it is laid as you go, without a number.
- The same colour again costs nothing and does nothing, without a word.
- **Furniture takes no paint yet** (5a). With a table before it, the brush paints the wall behind, and the colour shown there says so.

| Why not | What you see: a broken frame, and the words |
|---|---|
| None of this colour | *"No Pear. Peg sells it."* A stroke goes as far as the paint lasts |
| No paint at all | *"No paint. Peg sells it."* |
| Only pots marked as favourites | *"This is a favourite. Take the mark off first."* |
| Walls and floors nobody can dig | *"Nobody can dig these walls."* |
| A boss's place, ground of a fight, the World's edge | *"This has to stay."* |
| Sick ground; later machines and traps | *"Paint does not hold here."* |
| A back wall behind a full Block | *"A Block stands in front of it."* Not in the ticket's table yet, see below |
| Nothing there, or too far | Only the frame |

**The first hints,** each once, in the help line: *"Your paintbrush is in your bag"* with the button of the bag; *"Hold to paint"* when brush or roller is first in your hand; *"Choose a colour"* with Z, once you have two.

**One thing does not fit yet.** At the back the Blocks in front go pale, so you see walls behind them that the ticket does not let you paint: only a wall that can be seen past its Block takes paint. *Proposal:* the rule stays. A box leaves these Spots out, as it does for back walls, and a single one says *"A Block stands in front of it."*, the sentence of the back walls (`refuse.wall_block`). Then the ticket's table of lines needs one row more.

**From step 6, with coatings from 5a:**

```
   +--------------------- hold Z ---------------------+
   |        1    2    3    4    5    6    7   ...  12 |
   | plain [~~] [//] [..] [##] [||] [oo] [vv]  ... [ ]|
   | deep  [~~] [//] [..] [##] [||] [oo] [vv]  ... [ ]|
   |        25 Chalk    26 Ash     27 Soot            |
   | coat  [Glowing]   [Swapped]    [Unseen]  [none]  |
   |                                                  |
   |  7 deep: Duck Green     you have used: 3, 7, 26  |
   +--------------------------------------------------+
```

- **Each colour has a number, a name and a small pattern in its patch.** Two friends can say "twelve deep" and mean the same, whatever they see.
- There is no red, pink, violet or orange, now or later.
- **Unseen Blocks** in build mode always have a thin broken outline for whoever holds a brush or scraper. Otherwise nobody could ever take the coating off.

### The Folding Yard (step 5a)

Hold it: a fine grid lies over the World, every tenth line stronger, numbered from where you stand. Hold use and drag: *"14 wide, 6 high, 84 Blocks. You have 120 Stone."* For a room it also says *"Inside 60: enough for a Resident."* It draws nothing and costs nothing. Let go, and the frame stays until you press again, so you can build into it with something else in your hand.

### Golf (step 7a)

```
        HOLE 3 of 9      Par 4      Stroke 2              ( the bar's place )
        Wick -1     Reed +2     Tallow, their turn

                                            .  '  '
                        12              . '
                     9  o  3   <- power  '
        (ball) ------   6          the clock hand runs round once a second,
                                   let go to strike
```

- **One stroke:** club in your hand, stand at the ball. Aim with the mouse or the right stick; a dotted line shows the first 4 Blocks, no more. **Hold use:** the hand runs from 6 round to 12 in one second and stops there. **Let go:** strike. Swap: put it down again.
- The camera follows the ball and comes back. Moving your feet brings it back at once.
- **The score card** opens at every tee and buttonhole with E: holes across, players down, a ring round a stroke under par, a square round one over. A shape, not a colour.
- Taking turns: whose turn it is stands in words, and their face is raised. After 30 seconds the next may go first.
- **Setting up a course:** use a tee, and its card asks for the course's name, hole and par, with plus and minus. No typing needed: it suggests *"Course at the Lamp Post"*.
- A boss or Event takes the bar's place at once. The game of golf waits.

### Signs, boxes, posters

- **A sign's text:** at most 4 lines of 24 letters. With a controller Steam's keyboard opens. Without one there are 40 ready words with pictures ("Potions", "Do not dig", "Mind the drop") which can be put together.
- **What friends typed can be switched off** in the settings: signs, chat and names of chests then show their picture only.
- **Tune Jar:** holding it shows the name of the tune and a ring for 3 seconds: "Keeping: Sunk Streets".

## 5. Before the game, and the notebook

These screens have no World behind them, so they use the whole width. Somebody who has played before still needs only two presses: the last character and the last World are already chosen.

### Making a character (step 1: mask, flame, colour; step 4: the rest)

Written anew on 2026-12-25 for [the masks and flames](../design-system/README.md#the-players-mask-flame-and-hands) ([decision 73](../decisions.md)). **Nobody wears a lamp on their shoulders any more:** you are a dark mask with a living fire behind it.

**Step 1**

```
+--------------------------------------------------------------------------------+
|  WHO ARE YOU?                                            [ Surprise me ]       |
|--------------------------------------------------------------------------------|
|  > Mask       <  2 of 4  Long       >    |                                     |
|    Flame      <  4 of 4  Comet      >    |          (you, large,               |
|    Colour     <  2 of 4  Green      >    |           running, jumping,         |
|                                          |           swinging in turn)         |
|    Name       < Moss                >    |                                     |
|                                          |                                     |
|                                          |   (as small as in   (as a plain     |
|    Only for looks. Hits and jumps are    |    the game)         dark shape)    |
|    the same for everybody.               |                                     |
|--------------------------------------------------------------------------------|
|  [ Done ]                                                      [ Back ]        |
+--------------------------------------------------------------------------------+
```

**Step 4**

```
+--------------------------------------------------------------------------------+
|  WHO ARE YOU?                                            [ Surprise me ]       |
|--------------------------------------------------------------------------------|
|  > Mask         <  2 of 4  Long       >  |                                     |
|    Flame        <  4 of 4  Comet      >  |          (you, large,               |
|    Colour       <  2 of 4  Green      >  |           running, jumping,         |
|    Eyes         <  1 of 4  Drops      >  |           swinging in turn)         |
|    On the brow  <  3 of 8  Ribbon     >  |                                     |
|    Metal        <  1 of 8  As my flame>  |                                     |
|    Coat         <  4 of 8  Raincoat   >  |   (as small as in   (as a plain     |
|    Its colour   < 13 of 13 As my flame>  |    the game)         dark shape)    |
|    Pattern      <  1 of 4  Plain      >  |                                     |
|    Your notes   <  1 of 6  (plays)    >  |                                     |
|    Name         < Moss                >  |                                     |
|                                          |   You can change all but how you    |
|    How you play < Ordinary            >  |   play later, at a mirror.          |
|--------------------------------------------------------------------------------|
|  [ Done ]                                                      [ Back ]        |
+--------------------------------------------------------------------------------+
```

- **It opens with somebody already made by chance,** with a name. So "Done" works at once, and nobody stands in front of an empty page.
- **Asked first:** the mask, because it also decides how tall you look. "Surprise me" draws all rows anew except a name you typed yourself.
- **Mask and flame are chosen freely:** each of the 4 masks goes with each of the 4 flames.
- **Keyboard:** up and down choose the row, left and right the kind, Enter on "Done". **Mouse:** click the two arrows. **Controller:** stick or D-pad, and A.
- **The name needs no typing:** left and right go through the names we suggest. Enter or A opens it for typing, with Steam's keyboard on a controller. If there is none, the suggested names are the way.
- The three pictures show what others will really see: you large, you at true size, you as a dark shape. **Once in each round the large one stands there at the last flame,** so you know what "hurt" will look like on you.
- The game never asks for he or she. Every text uses your name.

| If something is missing | What stands there |
|---|---|
| No name | "Done" is grey, and beside the row: *"Type a name first, or take this one."* A new suggestion stands in the row |
| A name you already use | *"You already have a character with this name."* It may stay |
| No character yet | [Play] opens this page at once, with *"You have no character yet. Make one. It takes a minute."* under the title. "Back" goes to the start screen |

**What may be chosen**

| What | The choices | Step | Why these |
|---|---|---|---|
| **Mask** (4) | *Round* (Wick) · *Long* (Reed) · *Wheel* (Tallow) · *Half* (Glim) | 1 | Four outlines you can tell apart in black. Body and coat have the height that belongs to the mask. **The box that can be hit is the same for all** |
| **Flame** (4) | *Wild* (Wick) · *Spire* (Reed) · *Mane* (Tallow) · *Comet* (Glim) | 1 | How high it burns is your health, so each shrinks to 45% |
| **Colour** (4) | Gold · green · candle white · blue | 1 | Of fire, hands and the edge of the mask. There is no room for a fifth, see below |
| **Name** | up to 16 letters | 1 | |
| **Eyes** (4) | *Drops* (today) · *Round* · *Tall* · *Odd*, one large and one small | 4 | **Only at rest.** All are nearly white, at least 5 pixels high and 3 wide, at the same place. When you strike, are hurt, heal or are startled, everybody has the same four shapes as now, because eyes tell a friend how you are |
| **On the brow** (8) | Nothing · *at one temple:* feather, ribbon, pennant, paper boat, button · *on the brow, in front of the fire:* thimble, weathercock | 4 | The two on the brow keep to the hat's size: 1.2 masks wide, 0.25 Blocks high. The others hang and swing from one temple, never in a pair |
| **Metal of the mask** (8) | As my flame (standard, today's drawing) · brass · iron · tin · copper · black enamel · moss green · slate blue | 4 | All as dark as a coat (0.48 at most). The bright edge stays in your flame's colour |
| **Coat** (8) | Cloak (today) · short jacket · apron · raincoat · dungarees · shawl · postman's coat · patched blanket | 4 | Each is cut for four heights |
| **Its colour** (13) | 12 plain ones of the paint list, and "As my flame" (standard) | 4 | Everything that is not your light is free ([why](filling-gaps.md#how-you-look-the-colours-and-what-you-find-later-rows-1-117)). What is on the brow takes the same colour; change it alone at the mirror |
| **Pattern** (4) | Plain · stripes · dots · checks | 4 | On the coat. 8 more from Hem |
| **Your notes** (6) | Six short tunes of three notes | 4 | They sound with your ping, so friends know you by ear |

**How many different ones**

| | Sum | Figures |
|---|---|---|
| **Step 1** | 4 masks × 4 flames × 4 colours | **64**, 16 of them different as a black shape |
| **Step 4,** what you see from far | × 4 eyes × 8 on the brow × 8 coats | **16,384** |
| **Step 4,** all | × 8 metals × 13 coat colours × 4 patterns | about **6.8 million** |

Step 1 needs nothing new drawn. Step 4 needs 3 pairs of eyes, 7 things for the brow and 7 coats.

**What became of every old row**

| Old row | Now |
|---|---|
| Lamp (8) | **Mask (4).** The four new lamps (box, jar, paper, shade) are gone |
| Flame (4 colours) | **Colour (4),** the same four |
| Its shape (6: candle, leaf, round, curl, crown, restless) | **Flame (4),** as drawn |
| Eyes (8) | **4, only at rest.** Gone: *lines* (lower than 5 pixels), *half moons* (now everybody's "soft" eyes while healing), *rings, like glasses* (a dark middle, and a Ghost has dark eyes), *wide* (everybody's startled eyes). *Dots* became Round, *squares* became Tall |
| On top (8) | **On the brow (8).** Gone: the *ring* and the *knob* of a lamp; for them thimble and button. The *bow* is a ribbon at one temple, because two loops on top would be a pair of horns |
| Coat (8) | The same |
| Lamp metal (8) | **Metal of the mask (8).** White enamel is gone: a mask is never pale. New: "As my flame" |
| Glass (3) | **Gone.** There is no glass, and nothing worn may change the flame |
| Colours, Pattern, Your notes, Name | The same |

**With Armour or a hat on:** a brow plate or a hat takes the place of the thimble and the weathercock. What hangs at the temple stays, also with a plate; a hat with something of its own at the temple hides it. Shown or hidden is chosen in Gear, [Looks](#gear-in-three-leaves-step-3-grows-to-8b).

**Why only four flame colours.** I measured 11 more with the usual sums for the three kinds of colour blindness (Machado's tables, distance in OKLab × 100). Between today's four the smallest distance is 10. Ten of the eleven fall below that beside a danger, the thread or another flame: lime 2 beside gold, grass green 1 beside a Slam's red, silver 6 beside green, ice blue 2 beside the thread. The last, a dark blue, is only a darker Glim. **So four players have four colours, and more variety comes from shapes.**

- **No two in one World have the same colour.** If a friend already has yours, you read *"Reed has this colour too. Take another for now."* with the free ones; one is chosen already. Your own character does not change. The same mask and flame as a friend are allowed: the colour and the name tell you apart.

### The face: how the game shows who somebody is

**A player's sign is their face: their mask with its flame, as one filled shape in their colour,** with the two eyes left open. It stands everywhere a lamp stood before: your own display, friends' rows, the arrow at the edge, pings, the map, "Wick wants to come", the lists of characters and of games, and golf.

- **It is never alone:** the name stands beside it, wherever there is room for one. On the map the name comes when you choose it.
- **It shows how they are, by shape:** the flame has the height of their health, as on the figure. A Ghost's is the mask with its fire out, dark eyes and one ember.
- **Clear at 24 pixels,** the smallest place it has (on the map). There only outline and eyes are left, which is enough: 16 outlines in 4 colours.
- What somebody wears is not on it, so it never changes under a hat. Only *Whole* (the way of showing yourself, step 4) shows Outfits.
- In the lists of step 1 the flame is always full: health is not saved yet.

**Questions, each with what I took meanwhile**

| For | Question | Taken |
|---|---|---|
| **Artist** | Do *Round* and *Odd* differ enough from the "wide" eyes at game size? | Yes. If not, *Odd* goes first |
| **Artist** | 7 coats, each cut for four heights, are up to 28 drawings. All in step 4? | All listed. If it is too much: raincoat, dungarees and patched blanket in step 4, the others with Hem |
| **Artist** | The filled face at 24 pixels for all 16, also at the last flame | One drawing for each, no simpler second one |
| **Game Designer** | [Found metals](filling-gaps.md#where-the-found-metals-and-glasses-come-from): star brass, clock silver, sea glass, salt | They stay as metals of the mask, darkened by the coats' rule |
| **Game Designer** | Found glasses (four gem cuts): there is no glass any more. What does Trim cut from 3 gems? | A small cut stone at one temple, "On the brow". It does not shine |
| **Game Designer** | The 8 found lamps, and Trim "changes your lamp shape" ([people](people-and-firsts.md)) | Found *things for the brow* in the same places. No found masks: the four outlines say who you are |
| **Game Designer** | The found things on top: *Small Planets* go round you, *Icicles* hang in a row, a *Cuckoo* sits high | They keep to the hat's size or hang at one temple. The Artist says which cannot |
| **Game Designer, Writer** | Armour's piece for the head (`LamplighterCage` in the code) | Decided: it is the **brow plate** |
| **Lead Programmer** | Mask, flame shape and colour are neither saved with a character nor sent to friends yet | Three small numbers with the character, one more each for the rows of step 4, new kinds only at the end |
| **Writer** | Mask names and flame names above; "On the brow", "Metal", "Its colour" | Used as they stand. `lamp.*` and `who.lamp` go; `flame.*` stays for the colours |

### Choosing a character and a World in step 1

For [#55](https://github.com/edisonmalasan/project-lantern/issues/55). The [first sheet](screens-and-controls.md#choosing-a-character-and-a-world) shows both lists as they will be. **What is not saved yet is left out of the row,** never shown as 0 or "--": health, Light, mode, bosses, lamps.

```
+--------------------------------------------------------------------------------+
|  WHERE TO?                                                                     |
|--------------------------------------------------------------------------------|
|  > Crooked Chimney                                                    Small    |
|    9 hours, last played today                                                  |
|    Salt Row                                                           Small    |
|    less than an hour, last played 3 days ago                                   |
|    Lamp End                                                           Small    |
|    This World is already open in another game.                                 |
|(?) This World is newer than your game.                                         |
|    Update the game. Nothing was changed.                                       |
|(?) This file is damaged, and no good copy is left.                             |
|    We kept the file.                                                           |
|    [ + New World ]                                                             |
+--------------------------------------------------------------------------------+
```

| Question | Decided |
|---|---|
| **Order** | What can be opened, last played first. Below it: open elsewhere, then newer, then damaged, each last played first. Where that is the same or not known: by name, then by the file's own number, so the order is always the same |
| **Chosen already** | The first that can be opened. If there is none: "New World" or "New character" |
| **What cannot be opened** | It can be reached with arrows or stick, but [Play] is grey. The reason stands in the row, not only after a press |
| **No name to read** | **The reason stands where the name would be,** what to do is under it, and "?" stands in the picture's place. A "?" alone as a name would say nothing |
| **While the list is open** | Rows never change places under your finger. Pressing [Play] looks again. If it cannot be opened now, the row says why and stays where it is |
| **Hours** | Whole hours, rounded down. The rule gives the number, the screen the words: 0 "less than an hour", 1 "one hour", from 2 "{number} hours" |
| **When** | By the calendar of this PC, not by 24 hours: today, yesterday, then "2 days ago" and so on. A date in the future counts as today |
| **Size** | From the width: up to 2000 Blocks Small, up to 3500 Medium, wider Large. So the first Worlds of 400 and 800 are Small |

### How you play: four cards with a plain warning

```
+--------------------------------------------------------------------------------+
|  HOW DO YOU WANT TO PLAY?          This one thing can never be changed later.  |
|--------------------------------------------------------------------------------|
| > ORDINARY          | EMPTY HANDS       | ONE WICK          | FREE BUILD       |
|  You fall, you get  | You fall, and all | You fall alone,   | Build and play   |
|  up at a lamp.      | you carry falls.  | and this charac-  | about. Copy what |
|                     | You can fetch it. | ter is gone.      | you have learned.|
|  Lost: a quarter of | Lost: nothing for | Lost: this char-  | Lost: nothing.   |
|  your materials,    | good, if you go   | acter, for good.  | Only in Free     |
|  until you fetch    | back for it.      | Their things stay | Build Worlds.    |
|  them.              |                   | in a chest.       | No Firsts.       |
|  [ Choose ]         | [ Hold 2 seconds ]| [ Hold 2 seconds ]| [ Choose ]       |
+--------------------------------------------------------------------------------+
```

- **Each says what is lost, in the same place.** One Wick also says: *"Friends can still get you up. A crash or a lost connection never counts."*
- The two hard ones want two seconds of holding. The mark is a small ring round the name, and the word beside it wherever it matters: *"Moss, One Wick"*.
- Only the ways that are built are shown: Free Build in step 5a, Empty Hands in 7b, One Wick in 8a. Before that the question is not asked at all.
- One choice only: nobody is both (Producer, 2026-12-24).

### Making a World (step 1, grows to 8b)

```
+--------------------------------------------------------------------------------+
|  WHERE TO?   A NEW WORLD                                                       |
|--------------------------------------------------------------------------------|
|  > Name         [ Crooked Chimney ]  (new) |  NORMAL                           |
|    Size         < Small          >         |  A hit costs a flame. Learn the   |
|    Sick ground  < Let it choose  >         |  warnings, and you win.           |
|    Difficulty   < Normal         >         |                                   |
|    Seed         [ by chance ]    (new)     |  The Host can change this later,  |
|                                            |  whenever no boss is awake.       |
|    World settings      all as usual    >   |                                   |
|    Special and secret seeds   none     >   |                                   |
|--------------------------------------------------------------------------------|
|  [ Make this World ]     about 20 seconds                       [ Back ]       |
+--------------------------------------------------------------------------------+
```

| Choice | What it says |
|---|---|
| **Small** | 2000 × 600. "About 4 minutes from end to end, running. For one or two" |
| **Medium** (step 6) | 3500 × 900. "About 6 minutes. For three or four" |
| **Large** (step 8b) | 5000 × 1200. "About 9 minutes. Long journeys" |
| **Let it choose** | "The Hush or the Crumble. You will find out" |
| **The Hush** | "Things go pale and stop" |
| **The Crumble** (step 6) | "Metal gives way under you" |
| **Difficulty** | Five, in the words of the first sheet. *Hardest* only for those who have seen it |

**World settings** (step 5a). Each is one line with a tick and one sentence, and at the end "All as usual".

| Setting | Usual | It says | Later? |
|---|---|---|---|
| **Quiet World** | off | "World Events come only when you start them" | yes |
| **Remembrance** | off | "Where somebody fell, a small lamp stays" | yes |
| **Full Shelves** | off | "Four Fight and four Work potions at once, not two" | yes |
| **Short Way** | off | "The Keeper wakes earlier. For those who know the way" | until The Keeper |
| **Old Year stays** | off | "The winter guest lives with you all year" | yes |
| **Teams may fight outside the ring** | off | See section 6 | yes |
| **Residents have moods** (step 6) | off | "Residents can dislike a place or a neighbour. Then they charge more" | yes |
| **Everything is open** | off | Free Build only: "Copy everything at once, learn nothing" | no |

### Special and secret seeds (step 8b)

```
+--------------------------------------------------------------------------------+
|  SPECIAL (one)                        |  SECRET (as many as you like)  6 of 38 |
|---------------------------------------+----------------------------------------|
|  ( ) none                             |  [ ] High Water                        |
|  ( ) Both Troubles                    |  [x] Raining Upwards                   |
|  ( ) Wax Works                        |  [x] Wet Cellars                       |
|  (o) Iron Hour                        |   -  Dry City        not with          |
|  ( ) Birthday City                    |                      Wet Cellars       |
|  ( ) Hungry Dark                      |  [ ] Bare Streets                      |
|  ( ) Harmless Walk                    |  [ ] Springy                           |
|  ( ) Upside Clock                     |                                        |
|  ( ) One Roof                         |  32 more are written on plaques,       |
|   -  Midnight Sharp   finish first    |  in some World or other.               |
|---------------------------------------+----------------------------------------|
|  IRON HOUR + 2    All hits are harder. You fall slower. Cellars hold water.    |
|  [ Use this mix ]        [ By chance ]        [ None ]            [ Back ]     |
+--------------------------------------------------------------------------------+
```

- **Left one, right many.** The line at the bottom always says in plain words what the whole mix does: one short sentence for each.
- **What cannot join is a dash instead of a box, with the reason beside it.** It is never only paler. Choose it all the same, and it asks: *"Take Wet Cellars out and Dry City in?"*
- What you have not found is only counted. When you read a plaque in a World: *"Written down. You can use it for a new World."* No typing. Typing the words works as well.
- **If a mix fails** after 20 tries: *"These do not make a World together. Try another number, or leave one out: Wet Cellars was in the way most often."*
- The World's card later lists its seeds, with "Copy this seed" for a friend.

**What cannot join, and what the screen says**

| Pair or group | It says |
|---|---|
| Sick City, Turned Too Tight, Spotless: one of them | "The ground can be only one of these" |
| Spotless with Both Troubles | "One wants no sick ground, the other both kinds" |
| Wet Cellars with Dry City | "Wet or dry" |
| Long Night with Bright Burns | "The sun never comes up" |
| Orchard Streets with Bare Streets | "Many trees or none" |
| No Sky, Only Roofs, Upside Clock, One Roof: one of them | "They begin in different places" |
| Crowded, Golden Day, Big Ones with Nobody Out | "There would be nobody to change" |
| No Sky or Only Roofs with Midnight Sharp | "Midnight Sharp already begins somewhere of its own" |
| Far Homes with One Roof, Upside Clock or Midnight Sharp | "They begin in different places" |
| Far Homes in a World of 400 wide | "Needs a Small World or larger" |
| Far Homes with fewer than two Teams | "Needs two Teams. Choose them after you start" (allowed) |

**Decided by the Level Designer** ([places, part two](places-two.md#5-the-five-seed-pairs)): of five more pairs only one cannot join, and it is in the table. High Water with Dry City, Bare Streets with One Roof, Dry City with Wax Works, and No Sky with Bright Burns or Loud Sky **may all be ticked together.**

### The notebook (step 4, grows)

```
+--------------------------------------------------------------+
| <  Craft   [ NOTEBOOK ]   Bag >                  all  41%    |
| [Next]  Mobs  Bosses  Animals  Places  People  Things  Firsts|
|--------------------------------------------------------------|
|  Mobs 14 of 48        [ ] Only what is missing here          |
|  [Trundler][Snipper ][Downpipe][  ?    ][Moth L. ][  ?    ]  |
|  [ 100 *  ][  31    ][  12    ][       ][   4    ][       ]  |
|--------------------------------------------------------------|
|  TRUNDLER                    100 beaten                      |
|  "He asked me the way. I had no idea either."                |
|  Scrap: always.  Felt: 1 in 3                                |
|  Felt Soles: 1 in 10.  With your Luck today: 2 in 17         |
|  You know its trade: a tenth more damage                     |
|  Its sign: you may take 1            [Take one]              |
+--------------------------------------------------------------+
```

**Eight tabs, everything that can be collected.** Each says "so many of so many", and the whole notebook one per cent number.

| Tab | In it |
|---|---|
| **Next** | One signpost, one tip of Crumb's, your Quests, your bundles. It is what opens first |
| **Mobs** | All Mobs, their counts and **the sign drawer** |
| **Bosses** | Bosses, mini bosses, World Events with the best score, trophies |
| **Animals** | Small animals, golden ones apart, fish, pets, house pets, strays |
| **Places** | Biomes, small Biomes, courses and their par, shrines. A finished Biome gives its wall picture |
| **People** | Residents with both looks, visitors |
| **Things** | Weapons, Accessories, Outfits, colours, kites, tunes, dishes, potions: one row each kind, by Rarity |
| **Firsts** | One hundred stamps, ten to a row |

- **What is missing is a "?" in its true outline**, never a gap, and its card has half a sentence of help. "Only what is missing here" shows what this Biome still has for you.
- **The sign drawer** (step 4): for every 50 more beaten after the first 100 you may take one sign, whenever you want. Nothing lies in the bag until you ask. "Take" with a full bag says so and takes nothing.
- One in 50 at Luck 15 is 1 in 43: the page works it out, and a player who has Luck switched off sees only the first number.

### Two small pages

**Free Build's switches** (step 5a) are a fifth page of the bag, "World", after the notebook. Left the World's switches (time up to 24 times as fast, a jump to Bright, noon, Dim or midnight, wind, weather, dial, how many Mobs from none to 10 times, difficulty, spreading off, usual or four times), right your own (nothing hurts me, nobody sees me, fly, reach, dig at once). Every one is a row with a name, a value and left and right; those the Host has not allowed you say "Ask Wick". With **Fly** on, hold jump to rise and hold down to sink; wings and paper steps rest meanwhile, so no key is shared.

**Packs** (open: the Lead Programmer decides whether and when) would be a page in the settings: a list with a tick for each pack, moved up and down, "what it changes: pictures, sound, words" and a picture before and after. Two rules from my side: **a pack can never change a warning, a danger's colour or the display's places**, and at the top always stands "Everything as made". Mods that change rules are another matter: then the World's card must say so, and a friend must read it before joining.

## 6. Together

### Watching a friend (step 5a; for One Wick 8a)

**Nobody who fell normally ever has to watch:** you are back in 3 seconds, or you are a Ghost and can help. Watching is for three people:

| Who | How they come to it |
|---|---|
| A character with One Wick whose story has ended | After the memorial lamp: *"Moss's story ends here, 14 days. [Watch the others] [New character] [Leave]"* |
| Somebody who only wants to look | "Come and look" instead of "Play", when joining |
| Somebody whose part of a game is over (golf, a little game, a fight of Teams) | By itself, and it ends by itself |

```
+--------------------------------------------------------------------------------+
| [Reed: face, 5 flames   ]        (the boss's or Event's bar)     .-----------. |
| [Tallow                 ]                                        | small map | |
|                                                                  '-----------' |
|                                                                                |
|                         (the World, as Reed sees it)                           |
|                                                                                |
| Reed: are you still there?                                                     |
|                                                                                |
|                          WATCHING REED     1 of 2                              |
|           [A] [D] another friend    hold [E] Play again  [Esc] Leave           |
+--------------------------------------------------------------------------------+
```

- **You see what your friend sees:** their place, their darkness, nothing more. No bag, no aim, no map of yours beyond theirs.
- **You can** go from friend to friend, look around a little (half a screen; it comes back when you let go), ping, use the four words and gestures, type, open the map. A watcher's ping has an eye beside the face. The Host can switch watchers' pings off.
- **You cannot** touch anything, and you count for nothing: no boss gets more health because of you.
- Friends see a small eye with a number under their row, so nobody is watched without knowing.
- If your friend travels or falls, the picture fades and follows. If they leave, it goes to the next.

### Teams outside the ring (step 5a)

**Decided (21) and not changed: nobody can be hurt by a friend without saying yes first.** So this is a yes from everybody, seen by everybody, and it can be taken back.

```
+--------------------------------------------------------------+
|  TOGETHER               Host: Wick            3 of 4 here    |
|--------------------------------------------------------------|
|              Team              Fight other Teams?            |
|  Wick        [Key     ]        yes                           |
|  Reed        [Key     ]        yes                           |
|  Tallow      [Hat     ]        not yet                       |
|  (free)                                          [Invite]    |
|--------------------------------------------------------------|
|  Your Team   < Key >                                         |
|  Fight other Teams outside the ring?   [ Hold for yes ]      |
|                                                              |
|  If a friend brings you down, you drop nothing.              |
|  Bases, beds and boss fights stay peaceful.                  |
+--------------------------------------------------------------+
```

It is the page "Together" in the pause menu.

- **Four Teams with four things: Key, Hat, Boot, Teacup.** White pictures, never colours, because the colour is already the person. The picture stands beside the name, on the arrow, on the map, and small on the back of the coat.
- Everybody starts in the same Team, so nothing changes for people who never open this page.
- **It begins** when all in two Teams have said yes: *"In 10 seconds Key and Hat may fight."* **It ends** at once for everybody when one says no, but not within 5 seconds of a hit.
- Your Team's arrows, faces and pins are seen by your Team only, while it runs. Otherwise by all, as always.
- The rules of a duel hold (who was hit has the last word, 5 to 25 for a hit, nothing is lost).
- The setting must be on in that World (section 5). *Far Homes* gives each Team its own lamp.
- Accepted by the Producer on 2026-12-24, because everybody says yes first.

### Finding a game: friends and servers (friends step 4, servers step 8b)

"Join" on the start screen. Three tabs. **No tab, no message and no waiting screen ever shows an IP address**, not yours and not theirs.

```
+--------------------------------------------------------------------------------+
|  JOIN       [ FRIENDS ]     Servers     Same network           as: Moss (face) |
|--------------------------------------------------------------------------------|
|  > Reed        Crooked Chimney      Normal      2 of 4     good     [Join]     |
|    Tallow      Salt Row             Hard        4 of 4     --       full       |
|    Ember       Free Build World     Free Build  1 of 4     good     [Join]     |
|    Glim        (playing alone, not open)                                       |
|--------------------------------------------------------------------------------|
|  CROOKED CHIMNEY    Medium, 31 hours, the Hush. Beaten: Old Hush, Neverback    |
|  With: Reed, Wick.   Your character may join. Nobody there has your colour.    |
|  [ Join ]    [ Come and look ]                                    [ Back ]     |
+--------------------------------------------------------------------------------+
```

- **What stops you is said before you press:** full, another version, One Wick needs the Host's yes, a Free Build World needs a Free Build character ("Make a copy of Moss?").
- **The connection in words and bars:** good, slow, poor. Never only a number.
- "Ask" is not built at first ([why](#decided-how-playing-together-works), 5).
- **The Host decides who sees their game**, in "Together": *Friends may join* (standard) · *Only whom I invite* · *Nobody*. The World's name can be hidden: then only "Reed is playing".

```
|  JOIN         Friends     [ SERVERS ]     Same network         as: Moss (face) |
|--------------------------------------------------------------------------------|
|  > * The Old Lamp Room      kept by Reed       Normal   1 of 4  good  [Join]   |
|      Tuesday World          kept by Tallow     Hard     asleep        [Join]   |
|      Ember's Cellar         kept by Ember      not found: ask Ember            |
|  Asked at the door, the first time:  its words [ lamp - otter - kettle ]       |
```

- **[Join] wakes a sleeping server.** One that does not answer is "not found": its PC is off or asleep, or it was started again and has a new number ([why](technical-plan.md#11-the-server-program-the-old-lamp-room-step-8b)).
- **Servers are only those you know:** where you have been, where you were invited, or where a friend is now. A star keeps one at the top.
- **Three words are the key at the door.** They can be said aloud, and the owner can change them at any time. The words are shown as dots with an eye to open them, for people who stream.
- **There is no list of strangers' servers.** The design says "invited friends". Whether that ever changes is a question for the user, because it is public.

"Same network" lists games in your house by name. The typed address of today stays there, for tests and people without Steam, **shown as dots**, with an eye to open it. *For the Lead Programmer:* today the start screen shows the last typed address in plain letters again (`StartScreen.cs:33`).

"Hide what others could misuse" in the settings hides words, codes, names of Worlds and typed text at once, for streaming.

### What a server of its own needs on the screen (step 8b)

A World that runs without its Host's game has nobody sitting in front of it. So the screens must say who decides.

| Where | What |
|---|---|
| **For everybody who plays** | "Together" says *Server: The Old Lamp Room, kept by Reed* where the Host's name stood. When all have left: "asleep". Before a stop: *"The server rests in 60 seconds. Everything is saved."* The sign for "saved" is a small lamp in a drawer |
| **For the keeper, in the game** | A page "Server" beside "Together": who is here, who may join, who may help. World settings, difficulty. [Save now] [Restart] [Put to sleep]. Copies of the World with day and size, and [Go back to this one] with 2 seconds of holding |
| **For helpers** | The same page with only what the keeper ticked: restart, let in, send away |
| **On the server's own machine** | One plain window of text: name, the three words, players, last save, memory. No picture of the game. Its log writes names, never addresses, unless the keeper asks for them there |
| **Host's questions** | One Wick's yes, the Turning Point, Seasons, Free Build's switches: the keeper answers; if the keeper is not there, the helper who has been there longest; if nobody, the World setting |

**Sending somebody away** (every Host, from step 4): choose the name, "Send away" or "Send away and do not let in again". It names people, never addresses.

### Decided: how playing together works

By the Producer, 2026-12-24 ([decision 61](../decisions.md)), from Valve's documentation and our own code. **Nothing here has run with a real Steam connection.** Where it says *to prove*, the first real connection must show it ([#11](https://github.com/edisonmalasan/project-lantern/issues/11)).

| # | Question | Answer |
|---|---|---|
| 1 | Do watchers take one of the four places? | **Yes.** A place more for watchers only if [#26](https://github.com/edisonmalasan/project-lantern/issues/26) shows room |
| 2 | Can a watcher see the ground around another player? | **Yes.** The Host sends a watcher the Chunks around whom they watch, as if they stood there. Going to another friend shows the picture only when the ground there has come |
| 3 | What may friends read before they join? | World's name, size, mode, hours, bosses beaten, who is there, places left, version, rule pack. It stands in the lobby's data, which Steam gives to friends who are not in it. **The Host can hide the World's name;** then only what may stop you is written there: places, version, mode, whether a character with One Wick or a Free Build character is needed, and that there is a rule pack |
| 4 | Can "good, slow, poor" be known before joining? | **Yes.** The Host writes Steam's own mark of where they are in the network into the lobby's data, and the friend's game works out the time from it without sending anything. Good: under 80 ms there and back. Slow: under 160. Poor: above. Not known yet: "--". *To prove* |
| 5 | "Ask" and "Friends may ask" | **Not built at first.** Friends write to each other in Steam, and the Host invites. The two words leave the screens until somebody misses them |
| 6 | Does Steam keep addresses from each other? | **Only if we say so.** Steam's relay hides them, but Steam may also try a direct way between two PCs, and for that they tell each other their addresses. **So the game switches the direct way off** (`k_ESteamNetworkingConfig_P2P_Transport_ICE_Enable` = 0, "do not share any IP addresses with peer") before it opens or joins anything. It may cost a little time on the way. *To prove.* On the same network without Steam the PCs do know each other's address; the screen shows it as dots |
| 7 | Will there be a server program? | **Yes, as the last thing of step 8b: The Old Lamp Room.** It is the same game, started a second time without a picture: [the plan](technical-plan.md#11-the-server-program-the-old-lamp-room-step-8b). Bosses, Mobs and the network need Unity, and today our Host always has a player; both must be tried first. If it cannot be made to run beside a game on an ordinary PC, it is left out, and nothing else depends on it |
| 8 | Three words that lead to a server: who keeps that list? | **Nobody. The three words are the key, not the address.** A server is found through a friend who is on it, by an invitation, on the same network, or because you were there before: your game remembers its number, and that works **also when the keeper is not playing**, until the server program is started again (*to prove*). Then a friend who is on it or the keeper's game has the new one. A keeper can make the number stay with a token from Valve. The three words are asked at the door the first time. "Add a server" on the screen becomes "Its words", asked when you join |
| 9 | Who is "the Host" where nobody sits? | The keeper: on the server's own PC known by a secret in their folder, elsewhere by their Steam account. If they are not there, the helper who has been there longest. If nobody is there, the World's settings |
| 10 | A server at a player's home has a private address | Its log and its screen never show it. The direct way (6) is switched off in the server too. **Not certain:** Valve has a lookup from a server's number to its address. *To prove* that it does not answer for ours; if it does, the keeper must be told before starting one |
| 11 | Which machines? | Windows only ([decision 34](../decisions.md)) |
| 12 | How are people kept out for good? | By Steam account, kept in the World's file and shown by name. The Host can let them in again from the same list. Without Steam there is no sure sign of who somebody is; there, sending away lasts until the game is closed, and the game says so |

**The words for all this,** with their keys: [the words of the later steps](words-later.md#2-the-way-to-a-friends-game-step-4), sections 2 to 5.

**A server of its own in Steam's eyes:** Steam has a separate way in for servers that belong to no player, also without a registration of the keeper's. What it can and cannot do, with sources: [the plan](technical-plan.md#11-the-server-program-the-old-lamp-room-step-8b). It needs our game's own place on Steam, which is the user's step.

**For the Producer or the user:** a public list of servers (for strangers, sending people away is not enough); whether a rented server is ever offered (money).

## 7. Every button, in one table

**It replaces the table in section 1 of [the first sheet](screens-and-controls.md#1-buttons).** Everything old and new is in it. The present fight keeps its buttons until the first World that can be dug (decision 18).

### How to read it

**One situation at a time.** The game always knows which one you are in, and the help line shows it.

| Letter | You are |
|---|---|
| **W** | In the World with a weapon in hand |
| **T** | With a tool, a Block or any other thing in hand |
| **B** | In build mode |
| **L** | Drawing: a line, a box or a stroke is held |
| **V** | Riding, or in another shape |
| **G** | A Ghost |
| **C** | Holding the choice card open |
| **N** | Holding the four words open |
| **S** | In a screen: bag, chest, crafting, a card |
| **M** | On the map |
| **O** | Typing |
| **X** | Watching a friend |

- "tap" counts when you let go within a quarter of a second, "hold" after it. Without a word before it, a key acts at once.
- **"Ring"** is LB held down on a controller. The keyboard needs no ring.
- "air", "platform", "ground" and "undo water" say where your feet are. The same key may do something else there, because you see the difference.
- "down" is S, the down arrow or the left stick held down. "DP" is the D-pad, "RS" and "LS" are the sticks.
- A choice that is **off at first** is marked "(off)".

<!-- keys -->
| What | Keyboard and mouse | Controller | In | Step |
|---|---|---|---|---|
| Move; float; lean; up and down for swings and a kite's string | W, A, S, D, Up, Down, Left, Right | LS | W T B L V G C N | 1 |
| Jump; a stroke in water; a ride's jump or climb | Space | A | W T B L V C N | 1 |
| Paper step; go on holding: wings, glider; with Fly on: rise | air Space | air A | W T B | 6 |
| Drop through a platform | platform hold down | platform hold stick down | W T B V | 1 |
| Turn round while *Upside* works | ground down+Space | ground down+A | W T B | 8b |
| *Midair Pause*: hang still | air down+Space | air down+A | W T B | 7b |
| Slip through Blocks, 1 second | undo water hold down | undo water hold down | W T | 8a |
| Dash | Left Shift, K | RB, B | W T B V C N | 1 |
| *Lead Soles*: drop like a stone | air down+Left Shift, air down+K | air down+RB, air down+B | W T B | 3 |
| Dash by tapping twice (off) | twice A, twice D | twice LS | W T B | 5a |
| Tether: hold to swing, tap a friend to pull | Right mouse, L | LT | W T B L V | 1 |
| Pull a friend, only with "press once" for the Tether (off) | Y, Mouse side 2 | Ring+B | W T B | 4 |
| Aim | Mouse | RS | W T B L V | 1 |
| Use what is in your hand; hold for its trick, a line, a stroke | Left mouse, H | RT | W T B V | 1 |
| Finish the line, box or stroke | let go Left mouse, let go H | let go RT | L | 1 |
| Cancel the line, box or stroke | Q | tap LB | L | 1 |
| A Ghost's shove | Left mouse, H, J, Mouse side 1 | RT, X | G | 1 |
| Attack with your weapon; hold for its trick. Ends build mode | J, Mouse side 1 | X | W T B V | 1 |
| Heal, give Light. New press when nothing can be healed, 3 seconds: to your last lamp | hold F | hold Y | W T B | 1 |
| A Ghost outside a boss fight: to your lamp, 1 second | hold F | hold Y | G | 1 |
| Big Spark, with a Spark weapon | F+Left mouse, F+J | Y+RT, Y+X | W | 1 |
| **Set power**, with a weapon in hand | C | press RS, Ring+Y | W | 5b |
| **Set power**, otherwise | C | Ring+Y | T B V | 5b |
| Build mode, on and off | B | press RS | T B | 1 |
| Swap: last weapon, last tool or Block | Q | tap LB | W T B V | 1 |
| Quick bar | 1 to 8, Wheel | DP left, DP right, Ring+RS | W T V | 1 |
| Quick bar in build mode | 1 to 8, Wheel | Ring+RS | B | 1 |
| Open, talk, touch, get in, read | tap E | tap DP up | W T V | 1 |
| What the thing before you asks to be held for; otherwise: into nearby chests | hold E | hold DP up | W T V | 1 |
| Open, touch, into chests, in build mode | tap E, hold E | - leave build mode first | B | 1 |
| Potion: tap for healing, hold for marked timed potions from step 3 | tap R, hold R | tap DP down, hold DP down | W T V | 2 |
| Potion in build mode | tap R, hold R | - leave build mode first | B | 2 |
| **Next kind** of what is in your hand | tap Z | Ring+tap RB | W T B | 1 |
| **Choice card** of all its kinds | hold Z | Ring+hold RB | W T B | 2 |
| Choose on the card, let go to take | Mouse, Wheel | RS, DP | C | 2 |
| Show or hide this channel | X | X | C | 5a |
| **The other side**: back wall, take away | X | Ring+X | B | 2 |
| Take what is under the frame | Middle mouse, Left Ctrl | Ring+A | B | 1 |
| Move the frame one Block | - the mouse does it | DP | B | 1 |
| Ride, get off; change shape and back | V | Ring+A | W T V | 5a |
| Throw or hand over, hold for all | tap T, hold T | Ring+tap X, Ring+hold X | W T | 1 |
| **Saved set 1, 2, 3** | F1, F2, F3 | Ring+DP left, Ring+DP up, Ring+DP right | W T B V | 4 |
| *Quick Change*: your other looks | F4 | Ring+DP down | W T B V | 5b |
| Ping, where you point | tap G | RS+tap press LS | W T B V G X | 1 |
| Four words, and "Yes" to a friend's question | hold G | hold press LS | W T B V G X | 1 |
| Choose a word, let go to say it | Mouse | RS | N | 1 |
| Turn over: words, gestures | Q | LB | N | 5a |
| Type a line | Enter | - from the four words | W T B V G X | 4 |
| Type a line, from the four words | Enter | Y | N | 4 |
| Bag, with Gear, Craft and Notebook | Tab | tap View | W T B V | 1 |
| Map | M | hold View | W T B V G X S | 3 |
| Menu, with Settings and Together | Escape | Start | W T B L V G C N X | 0 |
| Full screen or window | Alt+Enter | - in the settings | W T B L V G C N S M O X | 0 |
| Screen: walk, jump and dash meanwhile | A, D, Space, Left Shift | - B closes it first | S | 1 |
| Screen: choose | Mouse, Up, Down, Left, Right | LS, DP | S | 1 |
| Screen: pick up, put down, press | Left mouse, Enter | A | S | 1 |
| Screen: send to the other side | Ctrl+Left mouse, Ctrl+Enter | tap X | S | 1 |
| Screen: half of it to the other side; with the mouse: pick up half | Right mouse | hold X | S | 1 |
| Screen: **the list of all you can do** | Q | Y | S | 1 |
| Screen: favourite | F | - in the list | S | 1 |
| Screen: into place 1 to 8 of the quick bar | 1 to 8 | - in the list | S | 1 |
| Screen: throw away | T | - in the list | S | 1 |
| Screen: next page | Page Up, Page Down | LB, RB | S | 1 |
| Screen: next tab on this page | Z, X | LT, RT | S | 1 |
| Screen: scroll | Wheel | RS | S | 1 |
| Screen: saved sets | F1, F2, F3 | - on the Gear page | S | 4 |
| Screen: close | Escape, Tab, E | B, tap View, Start | S | 1 |
| Map: move it | W, A, S, D, Up, Down, Left, Right, hold Left mouse | LS | M | 3 |
| Map: put in or take out your pin, travel at a Great Lamp | tap Left mouse, Enter | A | M | 3 |
| Map: next mark at the same place | Space | press RS | M | 3 |
| Map: smaller, larger | Wheel, Q, E | LT, RT | M | 3 |
| Map: previous or next friend | Page Up, Page Down | LB, RB | M | 3 |
| Map: throw a Long Thread to them | T | X | M | 4 |
| Map: "always yes" for them | F | Y | M | 4 |
| Map: choose marks to show, restore all | 1, 2, 3, 4, 5, 6, 7 | DP | M | 3 |
| Map: close | M, Escape, Tab | B, tap View, Start | M | 3 |
| Typing | all letters | - Steam's keyboard | O | 4 |
| Typing: done; leave | Enter, Escape | - Steam's keyboard | O | 4 |
| Watching: another friend | A, D | LB, RB | X | 5a |
| Watching: look around | Mouse | RS | X | 5a |
| Watching: back to the friend | Space | A | X | 5a |
| Watching: play again, if you may | hold E | hold X | X | 5a |
<!-- /keys -->

### The proof

`python tools/screens_check.py` reads this table and fails if

1. one key has two jobs in one situation (tap and hold of a key may differ, nothing else);
2. something has neither a way with the keyboard nor one with a controller, or a "-" without a reason;
3. two places on the display (section 1) overlap;
4. a sketch is wider or longer than its screen has room for at letters of 27.

**Result on 2026-12-26** with the full map in step 3. 82 jobs, 566 buttons in 12 situations, 15 places, 41 sketches: **0 faults.** A longer combination always wins over its last key: LB and A rides and does not jump, Alt and Enter does not open the typing line.

`python tools/screens_check_test.py` breaks each of these in a copy, 16 ways, and checks that it is found.

**What the program cannot see: one key, one job, but a job that depends on what is there.** I went through these by hand.

| Key | Depends on | Why it is safe |
|---|---|---|
| **Hold E** | The nearest thing with a held question (undo water, a plunger, a World's "yes"). Only when there is none: into chests | The help line names it before you press. Without this rule, dipping a thing beside your chests would also have tidied your bag |
| **Tap E** on a door | It opens by itself when you walk in, so E shows the pictures of what the room needs | With "doors open by themselves" off, tap opens, hold shows |
| **Z** in build mode | Front: the shape. Back: which of the four walls | The build strip names it, and the card shows only those |
| **A and X** in a shop | On Sell, A sells one and X the pile, held or not. In the bag A picks up, X sends, and holding X sends half | Both buttons stand written beside the price, and "Just sold" gives everything back |
| **Hold F** | Can heal: heals. Friend on the thread: gives. Neither, new press, 3 seconds: to your lamp | A ring round you for 3 seconds, let go and nothing happened. *One danger stays:* somebody with full health who wants to give, just as the thread breaks. The new press answers it |
| **Hold G** | A question waits: the first word reads "Yes" | The word itself changes |
| **Jump, held in the air** | Paper step first, then wings or glider | One after the other, in one press. With *Paper Stairs* the first two presses are steps |
| **Tether, tapped** | On a friend, a small animal, a Mob's thing | You see which one glows |
| **Z** on a Shot weapon | The special shot | Weapons of other Classes have no kinds, so nothing happens |

### Clashes I found, and what I changed

| # | Clash | Where | Now |
|---|---|---|---|
| 1 | Shift and click sends a thing, and Shift dashes while the bag is open | My first sheet | Ctrl and click |
| 2 | Cancel a line with the Tether, while you hang on it | My first sheet | Swap cancels |
| 3 | C takes a Block in build mode, and is the set power | My first sheet and the gear sheet | Ctrl or middle mouse takes; C is always the power |
| 4 | Arrows choose in a screen and also walk | My first sheet | In a screen the arrows choose, A and D walk |
| 5 | Hold View and D-pad for saved sets; holding View opens the map | The gear sheet | Hold LB and D-pad |
| 6 | Set power on the right stick only with a weapon in hand; with a tool there was none | The gear sheet | LB and Y works always |
| 7 | *Upside*: "press jump twice on the ground". The second press is already in the air, where it is a paper step | The gear sheet | Down and jump, on solid ground |
| 8 | Hold E at undo water also puts things into chests | The gear sheet and mine | The thing before you comes first |
| 9 | A tap of the Tether laid a thread, and a lamp is a hook as well | The machines sheet, changed since | Use lays it |

**If somebody runs out of fingers:** LB and RB and the right stick together (the choice card) is the hardest grip in the game. It is only for choosing among many, never in a fight, and the setting "press once" makes LB stay open.

### Ready-made layouts

An exchange of two whole groups of buttons makes no new clash. Whatever is more than an exchange needs a table of its own for the program.

| Layout | What changes |
|---|---|
| **Standard** | The table |
| **D-pad moves** | D-pad and left stick change places everywhere. The stick then turns the quick bar, opens, drinks and moves the frame |
| **Left-handed mouse** | Left and right mouse change places; W A S D become I J K L, and the keys around them move along: each keeps its place under the same finger, mirrored. *This is more than an exchange, and not checked yet* |
| **One hand** (later) | "Press once" for all that is held, and the ring stays open. To be tried with somebody who needs it |

## 8. When what comes

| Step | From this sheet |
|---|---|
| 1 | Letters of 27; the places; the key table; the list on Y and Q; next kind; four masks, four flames, four colours; "nobody has two colours"; plain World chooser |
| 2 | **Armour on the Gear page**, "Wear", the card of a door, Crumb's and Peg's shop, the plain Event bar, the four back walls, paint card with 15 colours, "What is this for?" with Crumb, back walls with X, the bun with its ring, [the Postman's letters and addresses](#the-lost-postman-step-2-ticket-2t) |
| 3 | [Full World map and pins](screens-three.md#1-world-map), Event bar, Accessories, Looks and Strength, "Wear for looks", Thrown away, [potions and effects](screens-three.md#3-potions-and-effects), [Dot and the shared job](screens-three.md#4-dot-her-last-letter-and-the-shop), wishes and Great Lamps |
| 4 | Small map, Long Thread, four ways to see yourself, switches, saved sets, first vault, instruments, notebook with the sign drawer, all of making a character, friends' games |
| 5a | Tabs and favourites in crafting, thread view, Folding Yard, watching, Teams, Free Build, World settings |
| 5b | Set power and dial, Luck, five shelves, joining, *Quick Change* |
| 6 | Medium Worlds, choice of sick ground, colours for all, two vaults |
| 7a, 7b | Spindle, golf, clips; Empty Hands, Costume Trunk, slots 6 |
| 8a, 8b | Undo water, seven rings, One Wick, slot 7; seeds, Large Worlds |

**Already wrong in today's code,** for the next time somebody is in there: names on the display are 24 high, and friends' names 30 at three quarters, so 22 (`PlayerDisplay.cs:18-19`); key caps in the help line are 24 (`PromptLine.cs:10`). All should be 27 or more.

## 9. What I doubt

1. **Too much on Y.** A list is easy to find and slow to use. If people open it for the same thing again and again, that thing gets its own button.
2. **Eight pictures of good things** are many to tell apart at 36. The shelf's shape helps; I would try five.
3. **Seven slots, three leaves, five shelves:** Gear is the heaviest screen of the game. It should open slowly over the steps, and it does, but nobody has seen it whole. Since 2026-12-25 Worn and Looks have the same places at the same spots, which should help most.
4. **The set power on a stick press** will go off by accident. None of the powers hurts, so it costs at most 60 seconds of waiting. If it annoys, only LB and Y stays.
5. **Four flame colours are few** for people who want to look like nobody else. The measurement leaves no more room, unless the dangers change.
6. **Teams outside the ring** may bring quarrels into a peaceful game. I would build it last of step 5a.
7. **Nothing here was tried on a screen of 1280 by 720.** Before step 1 is drawn: one picture of the bag at that size, in grey.

## For others

- **Producer:** changes 5 to 9 above touch other sheets. No list of strangers' servers without the user.
- **Lead Programmer:** the twelve questions in section 6; the typed address in plain letters; watching.
- **Game Director:** Teams outside the ring with a yes from everybody.
- **Game Designer:** One Wick and Empty Hands together? Change 6, 7, 8. **"Spring" in the gear sheet:** the recipes know a *bed spring*, a *tight spring* and a *pale spring*, but no plain one. Without the right name "What is this for?" cannot answer.
- **Level Designer:** both answered: use lays threads, and one of the five seed pairs cannot join.
- **Artist and Art Director:** what a character may choose in step 4 (its questions stand there); the face at 24; four channels, four Teams' pictures, five shelf shapes, all white and clear at 36.
- **Writer, for step 1 (#55):** three lines for hours, `played.less` "less than an hour", `played.one` "one hour", `played.many` "{number} hours", used by `who.line` and `where.line` in place of "{hours} hours"; a `who.line` without health and Light; `load.character_in_use` "This character is already open in another game."; `friend.arrow` in two lines, the name and "{number} Blocks", with a `.one`.
- **Open from the screens of step 2,** each with what I took meanwhile:
  - *Game Designer:* do Sell and Swap need a stack of 3 of *one* kind? Taken: yes. May a swap be taken back? Taken: no, only sales. Is "Just sold" kept for a minute after a hit? Taken: yes. *Now decided in [ticket 2H](ticket-shop.md): kept for a minute however the shop closes.*
  - *Game Designer:* a room with a gap: is what stands inside still counted? Taken: yes, up to the gap.
  - *Writer:* all sentences of these five screens are now those of `words-step-2.md`; its keys are the ones to use.
  - *Gameplay Programmer (2C):* on the back, holding use fills a **box**, not a line, and Z chooses among four walls, so the wall that is asked for need not be the Block in the hand. The Host takes loose walls first, then one Block for four.
  - *Gameplay Programmer (2F):* the card needs, for each door: the eight answers, the nearest gap and the nearest missing back wall with their Spots, the size inside, who lives there and since which Bright.
  - *Artist:* eight pictures for the door, whole and as a broken outline; the umbrella in the clock face; 15 patches with patterns; four walls at 56.
- **Writer:** every sentence in quotes; the 27 names of paints; the names of the switches; *Face, Whole, Plain, Gone*; *Next, Strength, Looks*.
- **Sound Designer:** six tunes of three notes, the dial's bell, an hour of the Event bar.
- **QA:** the program and its test go into the usual checks. The table below says where each of your rows is answered.

| Row in QA's check | Here |
|---|---|
| Portrait styles, effects switch, screen shake | 1, "Four ways", "Switches" |
| Event bar on the display | 1 |
| Seeds menu, mixing | 5 |
| Making a character, colours | 5; colours for all in 2 |
| Watching; Teams in the open World; list of games without IP addresses; server | 6 |
| Tabs in crafting, recipe look-up | 3 |
| Saved sets and set power on a key | 2 and 7 |
| Drawer for signs, notebook pages | 5 |
| Mass wiring, thread switch, paint | 4 |
| Four vaults, seven slots, Luck | 2 |
| Tune Jars | 4, last lines |
| Resource packs, mods; Free Build's switches | 5, end |

**Is it ours?** Tabs, saved sets, seeds that mix and lists of friends belong to many games. The clock face for every Event, "next kind and other side" for whatever you hold, channels told apart as kinds of thread, Teams by lost things and three words for a server are our own. No layout was taken from another game.
