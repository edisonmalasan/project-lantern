# Review: the crooked house and the Night's stall

Game Director, in the Game Designer's place. Read as a player would meet them: [crooked-house.md](crooked-house.md) (2L) and [night-stall.md](night-stall.md) (2R), at 147f48f4. All on paper, nothing tried. One thing was counted with a script, and it says so.

| Sheet | Verdict |
|---|---|
| **Crooked house** | **PASS with three changes** (H1 to H3). Drawing, Gust and finished home stay as they are |
| **Night's stall** | **Change before building** (N1 to N4). Place, picture and pairs stay as they are |
| **Residents falling** | Settled for step 2, [below](#what-can-make-a-resident-fall) |

## The crooked house

**The first half minute works.** A lit window at dusk, the door shuts, the floor slides, and you can ride the furniture. The best moment is "I put a chair in it, and it stopped". What follows protects that moment.

| | Now | Change |
|---|---|---|
| **H1** | The three clocks of 10 s run together. Lamp, table and chair put down at once win after 10 s: the player sees one attack, no *Fetch*, and nothing learned. The fight's own sheet says three quick clicks are no win | **The clocks run one after another.** Only one thing at a time wins the house over: the one that has stood longest and has not counted yet. The next begins when it is done. So never under 30 s, and a Gust comes in between. If the thing whose clock runs tips, its 10 s begin again. The thing being won over shows it by a warm glow |
| **H2** | Nothing says what happens to a friend who is outside when the shutters close | **A friend can always come in, nobody can go out.** Walking against a shutter from outside puts them on the nearest clear floor inside. The shutters first close when somebody is 2 Blocks inside the door, so nobody is caught in it |
| **H3** | The house looks for an arrangement that fits all three kinds, and refuses furniture in the fight that would spoil it | **Leave that out.** What the players put down stays. Each missing kind goes to its drawn place, else to the first free floor from the left, else it lies there as a thing to pick up. Nothing is refused in the fight |

With H3 a room can in rare cases lack one piece of furniture. The door says which, and the piece lies on the floor.

**The LD points:**

| Point | |
|---|---|
| One sliding set, safe on top, 20 once at the side, carries you along | **Right** |
| Guard within 2 Blocks, a Ghost counts too | **Right.** It gives a fallen friend something to do |
| What tips stays in its place, and what is earned stays earned | **Right** |
| Never close on a body, a pending win is saved, one payment | **Right** |
| Both ways of winning give the same house, with two real doors and built back walls | **Right** |
| Keep the players' own furniture, never stamp over later edits | **Right** |
| Search for an arrangement | **Out**, see H3 |

## The Night of Lost Things

**The idea is clear at a look:** two gloves with the same stitching, looking for each other. It is good with friends, because a pair brought by two pays double. But as written it plays itself, and in some Worlds it never comes.

| | Now | Change |
|---|---|---|
| **N1** | A Base must be 40 Blocks from the stall. The house you win from Nobody Home becomes a Base as soon as Crumb lives there. **In about 1 World in 5 it stands nearer than that** (counted: 1,562 drawn Meadow layouts, 20%; the nearest is 21 Blocks away). There the Night never comes again, and the player can neither foresee nor mend it | **Drop the 40 here.** The 10 Blocks to anything players placed are enough: stall and twins never leave the plot, and no World Event harms a Base. The line `night.wait_home` is then not needed |
| **N2** | One pair every 15 s is at most 36 in a Dim of 9 minutes. The goal is 40 for three and 50 for four: **out of reach** | **The pairs come faster with more players:** every 15, 10, 7.5 or 6 s for one to four. Then the goal's pairs have come after 5 minutes for every number of players. After the goal, every 10 s or that time, whichever is shorter |
| **N3** | Twins start facing each other. Gloves 12 apart at speed 3 meet after 2 s, and everybody gets a ticket for nothing | **A pair counts only if a player brought it together:** a thread or a blow moved one of the two within the last 3 s. Otherwise they walk past each other, each looking the wrong way. That is also the joke |
| **N4** | A thing you carried stays for 2 s. Alone, the far pair is over 3 s of running apart: the first has gone before you bring the second | **8 s.** While it waits it stands still and looks round. For N3, a waiting thing counts as moved by the player |

**Two smaller ones:**

- **N5. Say early why it cannot open.** Check when the 60 s warning comes, and give the reason then, so that there is time to mend it. Check again when the Dim begins.
- **N6. Leave out the care for twins without ground.** While the Night runs, nobody digs or builds in the plot; the Host says no as for any reserved place. Then no twin needs new footing, a pause or a place out of danger. The rules for turning round at a hole go too.

**The LD points:**

| Point | |
|---|---|
| Look before opening: 30 floor cells, 30 × 14 clear, 10 Blocks to what players placed | **Right.** Only the 40 goes (N1) |
| Hold the Night for the next Dim, no loss | **Right** |
| The stall is only a picture | **Right** |
| Never one twin alone, at most five pairs, no burst to catch up | **Right.** With four players look first at whether five are enough; that is a number |
| The same stitching on both, not colour alone | **Right**, and needed for players who see colours differently |
| A carried thing waits 2 s | **8 s** (N4) |

**The Writer's lines** say what is wrong and how to mend it: good. `night.wait_floor`, `night.wait_air` and `night.wait_built` stay. On `next-playtest` the merge put some `refuse.tickets` and `shop.soon` rows inside the table of the waiting reasons; please move them back.

## What can make a Resident fall

**In step 2, no attack does.** No Mob, no trap, no World Event, no player and no boss hurts a Resident.

- **Only the ground can:** shut inside a new solid Block with no way out, or lost below the World. Then the rule of [Crumb's sheet](ticket-crumb.md) holds, and they are back at the next Bright.
- **When a boss wakes,** a Resident standing in his place is put home, and stays there until the fight is over.
- **Why not bosses and cross things,** as the Producer would have it: the World Events already promise [never to hurt a Resident](events-and-places.md). A Resident cannot fight back or run before step 5. And a shop shut for up to a day, because somebody walked past at the wrong moment, is a loss nobody saw coming.
- **In step 5** both come together: they throw things, and they can fall. Keep the code for falling; only the list of attacks is empty until then.

## The pillars

| Pillar | |
|---|---|
| Moving is the joy | Riding the Gust, running between twins: yes |
| Try the thread first | Stove door, hooks, carrying twins: yes |
| Built for friends, finished alone | The house yes, with H2. The Night only with N2 and N4 |
| Gear never plays for you | The Night only with N3 |
| Your time is safe | The house yes. The Night only with N1 |
| Preparing helps, hiding does not win; content is ours | Yes, both. The house only with H1 |

## Answers after the changes were written in

| Question | Settled |
|---|---|
| Do the 3 s of a pair run after the 8 s of waiting? | **No.** It ends when the thing walks on ([why](night-stall.md)) |
| 234 for each thing in the house, or a third? | **A third of its full health, rounded up,** so that three things win with any number of players |
| What the review left open | The Writer's seven readings are right. A memory fight may keep its 40 Blocks to a Base because it can look for another place; the stall has only one |

The changed parts are read again: **PASS, both sheets.**

## Who does what

- **Level Designer:** H1 to H3 and N1 to N6 into the two sheets, then they may be built without another review.
- **Lead Programmer:** H1 also changes the line of Nobody Home in [the attacks in numbers](bosses-and-their-weapons.md); N1 to N4 change the Night in [the Event](events-and-places.md) and [the numbers](mob-numbers.md).
- **Writer:** `night.wait_home` goes; one short line for N6 if the general refusal does not fit.
- **To try first in play:** H1 (is 30 s too long alone?), N4 (8 s) and five pairs with four players.
