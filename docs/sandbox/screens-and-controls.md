# Screens and controls: bag, quick bar, crafting and building

Ticket [#24](https://github.com/edisonmalasan/project-lantern/issues/24), map #17. Written 2026-12-23 by the UI/UX Designer, after [design.md](../design.md), [the weapons sheet](weapons-and-rarity.md) and [the World sheet](world.md). On paper: **nothing here is built or tried, and every new number is a guess.** Sizes are for a screen of 1920 by 1080.

**The short version**

- **What is in your hand decides what the main button does.** Weapon: it hits. Tool: it digs. Block: it places. No separate dig and place buttons.
- **The right mouse button stays the Tether, always.** So you can hang from a thread and dig, place or fight with the left button.
- **A controller has two hands at once:** X always hits with your weapon, the right trigger always uses what you hold.
- The game never stops online, so a screen covers only half the view, folds away when you are hit, and can never lose an item.
- Most trips to the bag are not needed at all: one button puts things into nearby chests, crafting takes from them.

## 1. Buttons

**Bold** is new or changed. Everything else is as it is today.

| What | Keyboard and mouse | Controller (Xbox names) |
|---|---|---|
| Move | A and D, or arrows | Left stick |
| Jump; drop through a platform | Space; S and Space | A; stick down and A |
| Dash | Left Shift, K | RB, B |
| Tether | Right mouse, L | LT |
| Aim | Mouse | Right stick |
| **Use what is in your hand**: hit, dig, place, throw | Left mouse, **H** | **RT** |
| **Attack with your weapon**, whatever is in your hand | J, **mouse side button** | X |
| A weapon's trick | Hold the button you attack with | The same |
| Heal; pass Light to a tethered friend | Hold F | Hold Y |
| **Big cast**, with a Flame weapon | **Hold F and press attack** | **Hold Y and press RT** |
| **Swap** between your last weapon and your last tool or Block | **Q** | **Tap LB** |
| **Quick bar** | **1 to 8, or mouse wheel** | **D-pad left and right; hold LB for a ring of eight, right stick picks** |
| **Open, talk, doors, switches** | **E** | **D-pad up** |
| **Put things into nearby chests** | **Hold E** | **Hold D-pad up** |
| **Potion**: tap for the best healing one, hold for all your marked ones | **R** | **D-pad down** |
| **Build mode** | **B** | **Press the right stick**, with a tool or Block in hand |
| **Bag** (with gear and crafting) | **Tab** | **View** |
| **Map** | **M** | **Hold View** |
| Menu | Escape | Menu (Start) |

A Ghost's attack and use buttons both shove, as today. A Ghost cannot dig or place.

### What changes for people who know today's game

| Change | Why |
|---|---|
| RT is no longer a dash. RB and B still are | Digging, placing and shooting need a button you can hold **while the right thumb aims**. Only a trigger can do that. Dashing needs no aim |
| LB is no longer the Tether. LT still is | Two buttons did one job, and a fast swap is needed more |
| The D-pad no longer moves you | It is the only place left for the quick bar. For those who need it, "D-pad moves" is a ready-made layout in the settings |
| Left mouse uses the hand, not only the blade | With a weapon in hand nothing is different |

### Is the right mouse button still right for the Tether?

**Yes.** Three reasons:

1. "Right button places" is natural only where the left button always digs. Here the hand decides, so placing already has the best button.
2. Hanging from a thread while you dig or place is the heart of the design. That needs both at once: right held, left working.
3. Everything we have tuned, and everyone who has learned it, uses it there.

### Three seconds, hand by hand

You swing over a gap, put a Block under you, land and hit a Mob.

| Time | Keyboard and mouse | Controller |
|---|---|---|
| 0.0 | Left hand on A, D. Right mouse held: you swing. A Block is in your hand | LT held: you swing. A Block is in your hand |
| 0.8 | Point below you, left click: placed | Right stick down, pull RT: placed |
| 1.2 | Let go of right mouse, land on it | Let go of LT, land on it |
| 1.6 | **Q**: weapon in hand | Nothing to do |
| 1.8 | Point, left click: hit | **X**: hit. The Block is still in your hand |
| 2.4 | Q, left click: next Block | RT: next Block |

A mouse with a side button skips both presses of Q. Swapping is instant and also works in the air, on a thread and during a dash.

**If somebody presses the wrong thing:** a Block is never placed inside a player or a Mob, and a tool in the hand still hits, at half damage. So a slip costs a moment, not the fight.

**To prove it:** after ten minutes of practice, a player does the row above in under 3 seconds in 8 of 10 tries, on both devices. If not, this section is wrong.

### Aiming a single Block

A thin frame always shows **exactly which Block will change before you press**. A full frame with corners: it works. A broken frame with a small cross: too far, or your pick is too weak.

- **Mouse:** the Block under the pointer. If the pointer is on nothing useful, the frame helps itself to the nearest sensible one in that direction. So nobody has to switch the help on or off.
- **Controller, quick way:** push the right stick. The frame goes to the first useful Block that way: when digging, one that opens a way 2 high; when placing, a free place that touches something, such as the next piece of a floor.
- **Controller, exact way:** press the right stick for build mode. The frame stays where it is, **the D-pad moves it one Block at a time**, and the right stick glides it. Your left stick still walks.

Reach is 5 Blocks from you, the same on both devices.

### Build mode

For houses, not for fights. Walking, jumping, the Tether, healing and X work as always. Attacking leaves it. On a controller the D-pad moves the frame here, so potions and opening things wait until you leave.

| In build mode | Keyboard and mouse | Controller |
|---|---|---|
| One Block | Tap use | Tap RT |
| **A line on your thread:** the thread stretches from the first Block to the frame, let go and it fills | Hold use and move | Hold RT and move |
| Shape: full, half, slope, platform | Z | RB while the LB ring is open |
| Work on the front, or on the back walls | X | X while the LB ring is open |
| Take the Block under the frame into your hand, if you have some | C or middle mouse | A while the LB ring is open |

The line shows pale outlines and "14 of 60" before you let go. Too few Blocks: it fills as far as they last. Cancel with the Tether button. Outside build mode, holding use simply keeps placing.

### Two clashes in the other sheets, and what I suggest

1. **Big casts had no button.** The weapons sheet gives Flame weapons a trick on hold *and* a big cast. Suggestion: Heal is "the Light button". Alone it heals, with a friend on your thread it gives, with attack it casts. One button for everything that spends Light. *Danger:* somebody who heals in panic while hitting casts instead. To be tried; for the Game Designer.
2. **"Hold Heal for 3 seconds to return to your last lamp"** (World sheet) would also happen to somebody who goes on holding after a heal. Suggestion: it counts only from a new press, when no heal can start, with no friend on your thread, and a ring fills round you for the 3 seconds. The menu has "Return to my last lamp" too.

**Holding to repeat:** where a weapon's trick is not "hold", holding attack repeats it, so nobody has to hammer a button.

## 2. What is on the screen

```
+--------------------------------------------------------------------------------+
| [you: lamp, name        ]        The Bell                        .-----------. |
| [5 flames, Light, armour]   <============------>                 | small map | |
| [friend: lamp, 5 flames ]                                        '-----------' |
| [friend                 ]                                                      |
| [friend                 ]                                                      |
|                                                                                |
|                                                                                |
| <) Reed 84                      (the game)                                     |
|                                                                                |
|                                                                                |
|                                                                                |
|                                                                 + 12 Stone     |
|                                                                 + 1 Lampcap    |
|[1][2][3][4][5][6][7][8] (p)     [Q] Your weapon                                |
+--------------------------------------------------------------------------------+
```

| Always | Where (pixels from left, top) | Notes |
|---|---|---|
| Your health and Light | 48 to 494, 48 to 176 | **Still five flames, each a fifth of your health**, whether that is 100 or 300. A normal hit costs one flame at every stage, so the picture always means the same. The number stands beside it. Light grows to 15 beads in groups of three |
| Friends | 48 to 364, 200 to 408 | Two players: as today. Three or four: one short row each, with lamp, name and flames |
| Quick bar and potion count | 48 to 598, 1014 to 1070 | Eight places. The one in your hand is raised and has a bright rim. In a boss's place this strip lies over the floor |

| Only when needed | When | Gone when |
|---|---|---|
| The frame on a Block | A tool or Block is in your hand | A weapon is in your hand |
| Help line, bottom middle | As today | As today |
| Boss bar | A boss is awake | It ends |
| Small map, top right | You explore | A boss is awake, or you switch it off |
| Picked-up things, right | You pick something up. Same things add up; four lines at most | 2 seconds later. During a boss fight they wait until it ends |
| Arrow to a friend, screen edge | They are out of view. Shows their lamp, name and how far | They are in view |
| A Mob's small health bar | It was hurt | 3 seconds later |
| Numbers for damage | Your own hits only. Can be switched off | At once |

**How it stays readable with four players**

1. Drawing order, front to back: **boss and Mob warnings**, you, friends, your shots, friends' shots at half strength, Blocks. Nothing on the display is placed where a warning starts: the floor, the middle and both walls stay free.
2. By my sums nothing above overlaps, boss bar included. The longest help line starts at 610, right of the quick bar.
3. In a boss fight the small map and picked-up things go away by themselves.
4. The display never uses red, pink, violet or orange. Not for low health, not for "cannot".
5. Friends get no numbers, no bars over their heads and no names while they are in view: their lamp says who they are.

**To check with a picture before building:** the busiest moment we allow (4 players, 32 shots, 16 helpers, one Toll) in grey only. If somebody cannot point at the warning at once, helpers get fewer.

## 3. The screens

### Sorting safely while the game goes on

| Rule | Why |
|---|---|
| Every screen in the World **covers only the right half**. The view slides so that you stand in the middle of the free half, as far as the World's edge allows | You see what comes |
| With keyboard and mouse you can still walk, jump and dash. With a controller the left stick is needed for the screen, but **one press of B closes everything** and never also dashes | You can always get away |
| **A hit closes the screen** (can be switched off) | Nobody dies behind a list |
| A Mob within 10 Blocks: the screen's edge lights up and a soft tick sounds | Warning before the hit, for eyes and ears |
| Friends see a small open bag over your lamp | They know to look after you |
| **An item you move stays in its place until you put it down.** "Picked up" is only a mark | A hit, a lost connection or a crash can never lose it |
| Two friends in one chest: the Host decides each move. Too late means "Already taken", and nothing changes | No doubles, no losses |
| In a boss fight the bag opens, but gear cannot be changed | As the weapons sheet says |

**Alone** (nobody connected): the World may stand still while a screen is open. That is a comfort for later and a question for the Lead Programmer, because our pause menu does not stop the game today.

### Bag

```
+------------------------- right half of the screen -----------+
|  < [ BAG ]   Gear    Craft    Notebook >          Coins 1240 |
|--------------------------------------------------------------|
|  In the quick bar                                            |
|  [Tools][Hand ][Bow  ][Stone][Wood ][Lamp ][     ][     ]    |
|--------------------------------------------------------------|
|  All   Weapons   Blocks   Materials   Potions   Other        |
|  [*Can][Stone][Stone][Brass][Silt ][Cap  ][Oil  ][Rope ]     |
|  [     ][    ][     ][     ][     ][     ][     ][     ]     |
|  [     ][    ][     ][     ][     ][     ][     ][     ]     |
|  [     ][    ][     ][     ][     ][     ][     ][     ]     |
|  [     ][    ][     ][     ][     ][     ][     ][     ]     |
|--------------------------------------------------------------|
|  [Sort]   [Into nearby chests]   [Throw away]                |
|--------------------------------------------------------------|
|  the card of the chosen item (see below)                     |
+--------------------------------------------------------------+
```

- 8 across and 5 down, plus the 8 of the quick bar. Coins take no place. Blocks and materials stack to 999.
- **Place 1 is always your tools.** Pick, axe and hammer are worn, like gear, and the right one comes out for what you point at. So three tools cost one place, and nobody asks "where is my axe?".
- `*` is a favourite: it is never sorted, stored, sold, used for crafting or thrown away.
- Moving things: click or A picks up, click or A puts down. Right click or X takes half. Shift and click, or RT, sends it to the other side (chest, gear or bag). F or Y marks a favourite. LB and RB turn the pages.

### Gear

```
+--------------------------------------------------------------+
|  <  Bag   [ GEAR ]   Craft    Notebook >         Set 1  2  3 |
|--------------------------------------------------------------|
|   Worn         Seen            (o)           Tools           |
|  [Cage ]      [Cage ]         /|#|\         [Pick  ]         |
|  [Coat ]      [Coat ]          |#|          [Axe   ]         |
|  [Boots]      [     ]          / \          [Hammer]         |
|                              you, turning                    |
|  Accessories  [     ][     ][     ][ - ][ - ]                |
|--------------------------------------------------------------|
|  Armour 20: a hit of 34 costs you 28                         |
|  Lamplighter 2 of 3: near your own light a heal costs 2      |
+--------------------------------------------------------------+
```

"Seen" is the Outfit row: empty means you see what you wear. Armour is explained with a real hit, not only a number. The three saved sets change all of it at once.

### Crafting

```
+--------------------------------------------------------------+
|  <  Bag    Gear   [ CRAFT ]   Notebook >                     |
|--------------------------------------------------------------|
|  Search [ lamp_______ ]     [x] Only what I can make now     |
|  At: Workbench              [x] Take from 3 chests nearby    |
|--------------------------------------------------------------|
|  > Lamp             make 4  |  LAMP                          |
|    Lamp post        make 1  |  Light for 12 Blocks around.   |
|    Hanging lamp     no wax  |  Your thread holds it.         |
|    Pocket Candle    no wax  |                                |
|                             |  Scrap    12 of 2   bag        |
|                             |  Lamp oil  4 of 1   chest      |
|                             |  You have 6 already            |
|                             |                                |
|                             |  [Make 1]  hold: make more     |
+--------------------------------------------------------------+
```

- It says **what is missing in words** ("no wax"), not only by turning grey.
- **"What can this become?"** on any item in the bag opens this page with every recipe that uses it. That is the search for controllers: no typing needed.
- A recipe shows up once you have held one of its materials. Recipes for another station are listed too, with the station's name.
- Chests within 16 Blocks count. A chest can be marked "not for crafting".
- The Host takes the materials and gives the result in one step. If a friend was faster, nothing is taken and it says so.

### Chest

```
+--------------------------------------------------------------+
|  STONE AND BRICKS  (rename)        [sign: Stone]             |
|  [Stone][Stone][Brick][Slate][     ][     ][     ][     ]    |
|  [     ][     ][     ][     ][     ][     ][     ][     ]    |
|  [     ][     ][     ][     ][     ][     ][     ][     ]    |
|  [     ][     ][     ][     ][     ][     ][     ][     ]    |
|--------------------------------------------------------------|
|  [Add to what is here] [Put all in] [Take all] [Sort]        |
|--------------------------------------------------------------|
|  Your bag                                                    |
|  [*Can][Stone][Brass][Silt ][Cap  ][Oil  ][     ][     ]     |
+--------------------------------------------------------------+
```

A name and a sign are shown on the chest in the World, so friends find things without opening it. A chest that was found, not built, shows "Yours only: each friend finds their own".

### An item's card

```
   o---------o---------o
   |  LOW NOTE         |     Frame: 2 notches (its Rarity by shape)
   |  Rarity 2 of 6: Ticking
   |  Flame weapon, stage 2
   o                   o
   |  Hits for 26      |     more than your Stray Hand (10)
   |  1.2 a second     |     slower than your Stray Hand (3)
   |                   |
   |  Trick: the note goes through solid ground.
   |  Thread: full strength at the other end.
   |  Modifier: Long, reaches 10% further
   o---------o---------o
```

- **Rarity is shown four times:** frame shape, "2 of 6", its name, and only then colour.
- Comparing uses the words "more" and "less" with an arrow, never green and red.
- **On the ground:** its light and sound as the weapons sheet says, and its name when you stand within 2 Blocks. The card itself opens in the bag, or with E while you stand there. Never in a boss fight.
- **A boss's gift** is two such cards side by side. They wait in your bag until you choose, even for days, so nobody has to choose in a hurry.

### Map

```
+--------------------------------------------------------------------------------+
|  THE ROOFLINE                                    [Lamps] [Friends] [Pins]      |
|          ______          ___                                                   |
|  ....___/  L   \___Base_/   \____ (Reed)___.........                           |
|  ....#####  #######  ####  #########  #####.........        dots: not seen yet |
|  ....####  ######### (you)  #######  ######.........        L  lit lamp        |
|  ....#####   C  ####  #######   L   #######.........        C  chest           |
|  ................................................           B  boss's place    |
|  Move: drag or stick     Zoom: wheel or LT and RT     Pin: click or A          |
+--------------------------------------------------------------------------------+
```

It fills the whole screen, because you cannot read half a map. It closes when you are hit. You see what anybody in your group has lit while you played together. A pin is seen by all. Later: choose a great lamp here to travel.

### A Resident's shop

```
+--------------------------------------------------------------+
|  (face)  "Mind the third step."                              |
|          [Shop]   [Change a Modifier]   [Quest]   [Bye]      |
|--------------------------------------------------------------|
|  They sell                    |  You sell                    |
|  > Washday            220     |  Silt pearl   x3    45 each  |
|    Rope, 10            15     |  Brass        x41    2 each  |
|    Potion of rest      30     |  [Sell all marked "to sell"] |
|-------------------------------+------------------------------|
|  the card of the chosen thing |  You have 1240 coins         |
|  Price 220: happy, 10% less   |  [Buy]                       |
+--------------------------------------------------------------+
```

The price says why it is so. "20 coins short" is written out. What you sold can be bought back for the same price until you leave. Every player has their own window, so nobody queues.

### Choosing a character and a World

```
   PLAY, then:  1. WHO ARE YOU?                 2. WHERE TO?
 +---------------------------------+   +-------------------------------------+
 | (lamp) Wick                     |   | > Crooked Chimney       Small       |
 |  Health 140   Light 9   12 h    |   |   Normal   9 h   last played today  |
 | (lamp) Moss                     |   |   Beaten: Old Hush, Neverback       |
 |  Health 100   Light 9   1 h     |   |   Lamps lit: 14                     |
 | [ + New character ]             |   |   Salt Row              Medium      |
 +---------------------------------+   | [ + New World ]                     |
                                       | [Play]  [Play and invite]           |
   JOIN: only step 1, then you go      +-------------------------------------+
   to your friend.
```

- Somebody who played before presses A twice: the last character and the last World are already chosen.
- New character: lamp shape, flame colour, name. If a friend in the World looks the same, the later one picks a free look for this visit.
- New World: name, size, difficulty, seed. Each choice has one sentence on what it changes.
- Deleting: hold for 2 seconds, and it stays in "Recently deleted" for 30 days.
- A World that a friend is playing right now says so, and cannot be started twice.

## 4. Comfort in the first version

"First version" is the smallest one that deserves the name (design.md). Section 6 says what comes even earlier.

| Comfort | How it works here |
|---|---|
| The right tool | Place 1 takes pick, axe or hammer by itself |
| The right Block to dig or place | The frame helps (section 1) |
| Replace | A Block in the hand, used on another Block, swaps the two if your pick can cut it |
| Same Block again | When a stack runs out, the next one of the same kind moves into its place |
| Into nearby chests | Hold E, anywhere within 16 Blocks of your chests. Only things a chest already has. A line per thing flies to its chest, so you see where it went |
| Sorting | By kind, then stage, then name. Always the same order, so you learn it |
| Favourites | Safe from everything (see Bag) |
| Crafting from chests | On from the start |
| Recipe search | By name, by "can make now", and by material |
| Picking up | Things fly to you. A full bag says "Bag full" once, and they stay on the ground |
| Marked potions | Hold R drinks all of them |

## 5. Readable by everybody

| Need | Rule |
|---|---|
| Text size | Never smaller than 24, body 28. A setting makes all text 125% or 150%; lists then show fewer rows, never smaller ones |
| Contrast | Light words on a dark plate, everywhere. A setting makes plates solid |
| Colour is never the only sign | Rarity by shape and number, players by lamp and name, "can" and "cannot" by frame and words, lost health by a cracked flame |
| Sound is never the only sign, either | Each important sound has something to see |
| Hold or press once | A choice for each: Tether, heal, dig and place, the ring, build mode. With "press once" for the Tether, a tap can no longer mean "pull my friend", so pulling gets its own button |
| Every button can be changed | Two for each action, on both devices. A clash is shown and can be swapped. Confirm, back and the menu can never be lost. "Back to standard" is always there |
| Ready-made layouts | Standard, D-pad moves, left-handed |
| Help lines show **your** buttons | Today they have fixed names (`Prompt.cs`) and `Controls.txt` is written by hand. Both must read the real bindings before buttons can be changed |
| No mouse needed | Every screen works with arrows or stick alone, and there is always one clearly chosen thing |
| Camera shake, flashes | As today: shake can be switched off, never more than three flashes a second |

## 6. The first playable step

Two friends dig, place and fight in 400 × 120 Blocks.

| Order | In | Only this much |
|---|---|---|
| 1 | Hand and buttons | Use, attack, swap, bar, as in section 1. Tools as place 1 |
| 2 | The frame on a Block | Mouse, controller's quick way **and** exact way: without it a controller cannot build |
| 3 | Quick bar, picked-up lines, five flames with a number | As sketched |
| 4 | Bag | Move, halve, favourite, sort. Closes on a hit, nothing gets lost |
| 5 | Chest | Shared, with "Add to what is here" and hold E |
| 6 | Crafting | One list, "can make now", takes from chests |
| 7 | Item card | Rarity frame, number, trick, thread. The boss's choice of two |
| 8 | Arrow to a friend | They will lose each other |
| 9 | Character and World chooser | Two plain lists with New, Play, Invite |
| 10 | **The line on your thread** | Last, but in: the gate asks whether people use the thread while building |

| May wait | Until |
|---|---|
| Changing buttons, text size, press once | The step after. It must come before anybody outside our friends plays. The buttons are stored as data from the start |
| Typing in the search | There are more than about 30 recipes |
| Map and small map | Worlds bigger than 400 × 120. Until then the arrow is enough |
| Gear page, Outfits, saved sets | The first Armour |
| Shop, Notebook | The first Resident; the first Mobs worth collecting |
| Shapes, back walls, chest names and signs | The first house for a Resident |
| Big cast | Pocket Candle's 3-Light cast. It is the third weapon, so soon |
| LB ring | People ask for it. D-pad left and right work first |

**What to watch when friends play:** Do they place a Block when they meant to hit? Do they look for "place" on the right button? How often does a hit close the bag, and are they glad or angry? Does anybody open the bag who did not need to?

## For others

- **Producer, to decide:** RT, LB and the D-pad get new jobs (section 1). Eight places in the quick bar, tools worn instead of carried.
- **Game Designer:** Heal with attack as the big cast. Holding repeats, where hold is not the trick. Reach of 5 Blocks.
- **Level Designer:** the 3-second return, as changed above.
- **Lead Programmer (#21):** items never leave their place while being moved; crafting and chests decided by the Host in one step; an attack with the weapon while a Block is in the hand; stopping the World when alone.
- **Art Director (#22):** the frame on a Block must show on every ground without a danger colour. Six Rarity frames at 56 pixels.
- **Writer (#23):** quick bar, bag, hand, build mode, "the Light button", and every sentence on the screens above.

Is it ours? The rules here (a bar, a bag, a cursor that helps) are shared by many games. The layout is our own: half a screen on the right, eight by five, tools worn, two hands on a controller, lines laid with the thread.
