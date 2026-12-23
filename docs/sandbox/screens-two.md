# Screens, second sheet: everything that is new on the screen

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the UI/UX Designer (AI), after [the goal](../goal.md), decisions 30 to 37 and [QA's strict check](coverage-user-list.md). It goes on from [screens and controls](screens-and-controls.md). **Where the two differ, this one wins, and it says so.** On paper: nothing here is built or tried, and every number is a first guess.

Sizes are for a screen of 1920 by 1080. "Step" is a step of [the roadmap](roadmap.md). Names follow [our words](words-and-story.md); new screen words are for the Writer to check.

**The short version**

- **Letters grow.** Never smaller than 27, which is 18 on a screen of 1280 by 720. The first sheet said 24; that was too small.
- One bar at the top is shared by bosses, World Events and golf. They never need it at the same time.
- **Two keys now fit everything you hold:** Z (LB and RB) is "the next kind", X in build mode is "the other side". So threads, paint, clubs and special shots need no keys of their own.
- In a screen, one button opens **a list of all you can do with a thing**. So nothing has to be remembered.
- Section 7 is the only key table. A small program checks it: no key does two things in one situation. It found six clashes, four of them in my own first sheet.

**Rules for every screen**

| Rule | How |
|---|---|
| Letters | 27 at least, body 30, titles 36. The "125%" and "150%" settings come on top |
| A right-hand screen | 960 wide. Room for about 64 letters in a row and 28 rows. Every sketch below keeps to that |
| Never by colour only | Everything has a shape, a number or a word as well |
| One chosen thing | It always has a frame with four corners. So arrows or a stick alone are enough |
| Nothing is hidden | What you cannot do is shown, with the reason in words |
| The game goes on | A hit closes the screen, and nothing is lost ([first sheet](screens-and-controls.md#sorting-safely-while-the-game-goes-on)) |

## 1. The display

```
+--------------------------------------------------------------------------------+
| (lamp) Wick  (~)          (clock) The Wrong Drum   37 of 90      .-----------. |
| [5 flames 100/100, Light] [=======>--------------] wave -        | small map | |
| (dial)(p)(p)(p)(p)(p)       a line of help for this Event        '-----------' |
| [friend: lamp, 5 flames ]                                  6 min  Drop   > 12  |
| [friend                 ]                                  84 deep  +210  9/s  |
| [friend                 ]                                  Head count 3        |
| (Wick) wants to come                                                           |
|                                 (the game)                                     |
|                                                                                |
| Reed: found a door!                                            Luck +10: beetle|
|                          Slope, rising right . Front . 84      + 12 Stone      |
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
| Friends, up to three rows | 48 | 240 | 364 | 448 | 1 |
| A friend's question | 48 | 456 | 364 | 532 | 4 |
| Typed lines | 48 | 850 | 598 | 1000 | 4 |
| Quick bar and potion count | 48 | 1014 | 598 | 1070 | 1 |
| The bar: boss, Event or golf | 540 | 24 | 1380 | 102 | 1 |
| One line under the bar | 540 | 110 | 1380 | 150 | 3 |
| Build strip | 610 | 950 | 1310 | 1006 | 1 |
| Help line, or whom you watch | 610 | 1014 | 1310 | 1070 | 1 |
| Small map | 1632 | 48 | 1872 | 198 | 4 |
| Pocket instruments, up to four lines | 1552 | 206 | 1872 | 350 | 4 |
| Picked-up things | 1500 | 850 | 1872 | 1006 | 1 |
<!-- /places -->

Friends move down by 40, whether anything runs above them or not, so they never jump.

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
| **A number** | Night of Lost Things, Drip Night, The Wrong Drum, Visiting Day, The Inspection, Snowed Under | "37 of 90" |
| **A number or something else** | All Aboard | "60 of 100 crew", and five small ships, whole or taken |
| **Time** | Falling Hour, High Tide, One Lamp Too Many | "4:10 left" |
| **Time, and what you lose** | The Movers | "2:30 to the Bright", and "3 things carried out" |
| **A clock you push** | The Long Dim | The face itself is the World's clock. Each Mob beaten moves the hand |
| **Things in a row** | The Parade, Lights Out, Almost Midnight | One small picture each: floats, lamps, great lamps. Done, now, still to come: full, ringed, empty |
| **Waves** | The Fair Has Come, Last Shopping Night (floors) | "Wave 7 of 15", "Floor 12 of 20", and your points |
| **Acts** | Opening Night | "Act 2 of 5", the puppet's courage as the bar, and "Claps 140" |
| **A tower** | The Quarters | "64 of 100", and under it always the tower's way: "From arm's length: counts double" |

**One Lamp Too Many** is for one player. Friends see only the name in that player's row.

*For the Producer:* the Night of Lost Things comes in step 2, but the roadmap has the bar in step 3. I suggest the plain form (face, name, count) with that first Event.

### The dial of your set power (step 5b)

- It hangs under your lamp and is there only while you wear a full set with a power.
- **Running:** a ring that fills, with the seconds in it: "12". **Ready:** the ring is full, a small bell stands in it, and it rings once, softly. So it is told by shape, number and sound.
- *Half of Me*, which you press twice, shows two paper halves while the second press is open.
- Pressed too early: the dial shakes, nothing else.

### What runs on you: up to eight, and three

**Two kinds, two places,** so nobody has to sort them in a fight.

| | Harmful | Good |
|---|---|---|
| **What** | The seven lasting effects, three at most | Potions, dish, flask, Luck, what you touched or sit beside |
| **Where** | In your health display, beside your name | In a row under it |
| **Look** | White picture on a dark **disc** | White picture on a dark **square with cut corners** |
| **Time** | A ring that runs out | The edge runs out. In the last 10 seconds it blinks twice a second and shows the seconds |

- **Eight at most: those that end first.** A ninth is a small "+3" on the last. All are on the Gear page.
- **In a boss fight** only those stay that end within a minute.
- **What has no end** (a Street Fire near you, a beetle's Luck) is not in the row. It has a small house in the list on the Gear page.
- The picture is the **shelf's shape first** (a fist for Fight, a hammer for Work, a clover for Luck, a plate, a drop for the flask), with the potion's own sign inside. So you see "one Fight potion ends" without knowing them all.
- Switch: "Good things: all, only those about to end, none."

### Luck (step 5b)

- **It is not on the display all the time.** When it changes, one line says so among the picked-up things: "Luck +10: a beetle", "Luck +0: the beetle has gone". Good Luck has a clover, bad Luck an umbrella.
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
- They go when a boss wakes and stay in an Event. A friend's instruments within 40 Blocks show in your free lines, with their lamp in front.

### What runs out while you move (steps 4 to 8)

Air, wings, a flying ride, a shape and a held breath all end, and you must feel when. **They never stand at the edge of the screen:** you look at yourself then.

- **Air** is eight bubbles round you, as the liquids sheet says.
- **All others:** one thin white arc beside you, 60 long. It shortens from the top. At the last quarter it gets a notch and ticks. Only one arc at a time, for what you are using now.

### Four ways to see yourself (step 4)

The user's list has four portrait styles. **Ours change how you see your own health**, with the same place and the same truth in each. Friends' rows follow.

```
  LAMP (the standard)     WHOLE                PLAIN               GONE
  .--.  Wick              .--.   Wick          Wick                (nothing, until
  |oo|  ) ) ) ) (         /##\  ) ) ) ) (      Health  84 / 100     you are hurt or
  '--'  o o o  o o o      /  \  o o o  o o o   Light    6 /   9     hold Heal, then
                                                                    LAMP for 3 s)
```

| Style | What it is | For whom |
|---|---|---|
| **Lamp** | Your lamp with its flame and eyes, five flames, beads. As today | Everybody |
| **Whole** | Your small figure from the side, in what you wear. It ducks, shivers and drips with you | Those who love their Outfit |
| **Plain** | No picture. Two lines with large numbers and two bars with five and three notches | Those who find pictures tiring, and small screens |
| **Gone** | Empty. It comes when you are hurt, below two flames, or while you hold Heal | Those who want only the World. Your own flame still sinks in your lamp, so the truth is never gone |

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
| Way of showing yourself | **Lamp**, Whole, Plain, Gone |

"Quiet picture", one switch on top, sets shake off, flashes none, sparks half, background still. It is asked once, at the first start, together with the size of letters: *"Is this easy to read?"*

