# Ticket 2J: Peg moves in

Written 2026-12-25 by the Writer (AI), for the Producer. **Not reviewed yet, and nothing of it was played.** Part of [step 2](step-2.md). Rules only: engine-free, tests first, nothing runs in Unity yet.

**It adds only what is Peg's.** Knocking, waking, walking and rooms are [2G](ticket-crumb.md), the shop is [2H](ticket-shop.md), the talk is [2I](ticket-ask-crumb.md). Where nothing is said here, Peg does what Crumb does there.

**Sources:** [who comes](crafting-and-home.md#who-comes-and-when), [prices](crafting-and-home.md#who-sells-what-steps-2-to-4) and [first Quests](crafting-and-home.md#quests-steps-2-to-4); [Peg's cellar](first-world-maker.md#pegs-cellar); [the words](words-step-2.md#the-two-first-quests); Peg's shop at the end of [Crumb's shop](screens-two.md#crumbs-shop-as-step-2-has-it); [rooms](ticket-rooms.md). The code was read on `next-playtest` 5c129920 and `feat/crumb` 3701db6a (2G in work).

**Q1 to Q8 are open.** The Game Director answers them [below](#open-for-the-game-director). So that the slices can be read and tested, the rules are written with my suggestion, and each such place says which question it hangs on. **(W)** marks small things of mine that no sheet says.

## What you can do afterwards

Hear a second knock deep under the City. Dig through the door that fell, give 1 Light, and Peg goes home. Buy a door, a table, a chair. Carry Crumb's bun to Peg before it is cold, and hang Peg's door. Everybody who plays along is paid.

## Exact rules

### 1. Peg is found

| What | Number | From |
|---|---|---|
| Where | On the floor of the cellar, row 144, 100 columns or more from the start | [the cellar](first-world-maker.md#pegs-cellar), [the lands recipe](ticket-lands-maker.md#what-else-changes-in-section-11) |
| The door that fell | 2 Timber Blocks in one side wall. They are ordinary Blocks: dug, they give Timber | the same; it is built already |
| The knock | From 240 s of the World's clock, within 40 Blocks, as Crumb's | [2G](ticket-crumb.md#find-them) |
| Waking | Hold the thread 0.5 s, 1 Light | 2G |

- **Only the nearest stopped Resident knocks** for each listener. The two are 100 columns apart, so nobody ever hears both.
- **The stopped figure is protected as Crumb's is:** its two Spots and the ground under it. The rest of the cellar can be dug.
- **Peg does not wait for Crumb.** Whoever finds Peg first wakes Peg first.
- They say `peg.wake`. Everybody reads `resident.awake`, the rescuer `resident.follows`.
- **An older World has no Peg** ([Q16 in step 2](step-2.md)): no knock, no bun, no door. A World whose Plan has a Peg and whose file is from before this ticket: they are where the object stands.

### 2. The way home

As in 2G: to the first lamp, one step in 0.25 s, with nobody beside them if need be.

- **It is long:** 47 rows up and 100 columns or more, so at least 25 seconds, and more with every bend.
- **This has to be proved.** The World maker checks that a *player* comes to Peg's door and back. A player jumps, a Resident does not: they step one row, or climb at a wall. Nobody has checked that a way without a jump leads from the cellar to the lamp. [Slice 1](#slice-1-peg-knocks-wakes-and-walks) begins with that test. **If it fails, stop and tell the Producer:** then the maker or the walking must change, and that is not Peg's.
- With the door still shut and no other hole Peg waits in the cellar and tries again when something is dug (2G).

**Two at one lamp.** 2G gives two waiting places: one column from the lamp towards the start, then one on the other side. **A place where another Resident waits is taken.** With the lamp at 396 and the start at 400 the first to come stands at 397, the second at 395.

### 3. Peg's room

As in 2G and 2F. One room for each. `ResidentKind.Peg` = 2 is there already.

- **If one room is free and both wait,** the first in the order of `ResidentKind` gets it: Crumb. Whoever has set out for a room keeps it.
- **Peg waits for whoever reads, as Crumb does:** at most 10 seconds before setting out, while a player who stands is within 3 Blocks. The rule of [2I, section 10](ticket-ask-crumb.md#10-crumb-waits-for-whoever-reads) is **one rule for every Resident.** Each has their own 10 seconds.
- Falling, the ground, and being put home when a boss wakes: as in 2G.

### 4. Talking to Peg

Opening, distances and closing are those of [2I, section 9](ticket-ask-crumb.md#9-opening-and-closing). The greetings are `peg.hello_1` to `peg.hello_4`, never the same twice in a row, and `peg.no_room` at the lamp.

| Peg's list | When |
|---|---|
| `ask.shop` | Always |
| `ask.door` | From waking until the door hangs |

- "What is this for?" and "What now?" stay Crumb's.
- **Two Residents in reach (W):** the nearer one is meant, and of two equally near the first in `ResidentKind`. With a warm bun in your bag it is Peg.
- With a warm bun the press at Peg hands it over (`help.bun` stands in the place of `help.talk`). The next press opens the list. A cold one opens the list, and Peg says `quest.bun.cold_peg`.

### 5. Peg's shop

The page of 2H with one tab, Buy. No limit for a day.

| Thing | Item | Stage | Coins | How it is counted |
|---|---|---:|---:|---|
| Door | `Door` | 1 | 12 | 3 M |
| Table | `Table` | 1 | 40 | 10 M |
| Chair | `Chair` | 1 | 40 | 10 M |
| Chest (Q6) | `Chest` | 1 | 40 | 10 M |
| Bed (Q6) | `Bed` | 2 | 60 | 10 M |
| Pot of paint (Q7) | new | – | 12 | 2 M. [Slice 6](#slice-6-the-pot-in-the-shop) |

One M is 4 coins at stage 1 and 6 at stage 2. A thing with a stage goes by its own; a pot has none and goes by the step in which Peg comes ([which stage counts](crafting-and-home.md#who-sells-what-steps-2-to-4)).

- **These are the Items that the Workbench makes.** Nothing new to draw, name or put down. The Washing Line is [not in step 2](step-2.md).
- **Nobody earns by it:** Crumb pays 3 for a door, 4 for a table, 2 for a chair, 6 for a chest, 12 for a bed.
- **Peg buys nothing.** Sell, Swap and Take back at Peg are `NotForSale`. The screen says `refuse.peg_buys_nothing`.
- **"Just sold" belongs to Crumb.** Opening Peg's shop neither shows nor stops it: its 60 seconds run on. Only opening *Crumb's* shop in time brings it back. So `Counter` gives the seconds left also while Peg's shop is open.
- A player has one shop open at a time. Opening the other's closes the first, as when they close it themselves.
- A hit on Peg, or Peg's fall, closes the shops with Peg only.

**What 2H should have from the beginning,** as it is not built yet:

1. `Prices` says **who** sells a thing. Buy looks only at what the Resident of the open shop sells.
2. **Buy names a `Thing`, not an `ItemKind`:** a pot has a colour. Otherwise the message changes again in slice 6.

### 6. The bun

*Crumb was handing somebody a bun when the clock stopped.*

| Step | Rule |
|---|---|
| It is there to ask for | When Crumb is awake and Peg is awake, until Peg has it: `ask.bun` in Crumb's list |
| You take it | Within 3 Blocks of Crumb, as for the shop. One Item, **Bun**, comes into your bag. No room: `NoRoom`, and nothing begins |
| It is warm | For **300 seconds** ([the Quest](crafting-and-home.md#quests-steps-2-to-4)). At exactly 300.0 it is still warm |
| It is cold | The same Item in the same place becomes **Cold bun** |
| You hand it over | Within 3 Blocks of Peg, middle to middle, both awake and standing, you do not heal. The bun is gone, the Quest is done |
| Peg is on the way (W) | They take it there too, and walk on. They also take it at the lamp and in their room |

**The rules in between hang on Q2:**

- **One bun for the whole World.** While it is warm, Crumb gives no second one. Whoever asks and has it hears `quest.bun.where`, anybody else `quest.bun.out`.
- **Anybody may carry it.** You can throw it to a friend like any other thing, and the 300 seconds go with it. A Button Mouse may carry it too.
- **A chest does not take it,** warm or cold: `refuse.bun_chest`. It would be forgotten there.
- **After it is cold, Crumb gives a new one** to whoever asks, with `quest.bun.cold`. In the same step the old one is gone, wherever it is: in a bag, on the ground, on a mouse. So there are never two.
- **It never leaves the World.** When its carrier leaves or their connection breaks, it is taken from the bag, and Crumb has a new one at once. When the World is closed, the same. Whoever comes in with a bun in the bag, after a crash, loses it on entering.
- It cannot be sold, swapped, worn or used up, and has a pile of 1. It is no material, so a Button Thief does not take it, and it does not fall with you ([modes](modes-and-together.md#what-you-lose-and-how-it-comes-back)).
- **The 300 seconds are the Host's clock** (`now` in `Tick`), as the 60 in 2H, not the World's, which runs faster while all lie in bed (Q3).

**When it is done:** Peg says `quest.bun.done`, all others read `quest.bun.all`. Crumb says `quest.bun.thanks` once, the next time you talk to them. Every player gets [the reward](#8-the-reward).

### 7. The door

*Peg was hanging a door. It hung them.*

**The sheet says:** any door stands in the frame that Peg marks in Peg's own room. **But a room without a door is no room,** so Peg never moves in where a door is still missing. Which frame does Peg mark? That is Q5. Written here with my suggestion:

| Step | Rule |
|---|---|
| Peg marks the frame | When they have moved in: **the Spot of the door through which they came.** On every PC a chalk mark shows there, and near it `help.door_frame` |
| What to do | Take that door down and hang one. The same one, one from Peg's shop, one you made: **any door** |
| Done | When a player puts a `Door` on the marked Spot, after it was marked |

- Peg says `quest.door.ask` at the first talk in their room, `quest.door.where` when asked again. At the lamp the answer to `ask.door` is `peg.no_room`.
- **Nobody has to ask first.** Whoever hangs the door without having heard of it has done it.
- **While the door is off,** the room is open. Peg stays, as 2F says for a room in repair.
- **Peg moves to another room:** the mark goes there. If the wall over or under the frame is gone, a door does not hold there (`Refusal` as always), and the mark waits until it is mended.
- A door that already stands there, or that is only opened and shut, does not count.
- Peg says `quest.door.done`, all others read `quest.door.all`. Everybody gets the reward.

### 8. The reward

| Quest | Things | Coins |
|---|---|---:|
| Hand on the bun | 2 Rest potions | 60 |
| Hang the door | 3 pots of paint (Q4: which colours) | 60 |

- **60 coins are 10 M.** Coins have no stage, so one M counts by the step in which the Resident comes: 6 in step 2.
- **Who gets it (Q1):** every player who is in the World at that moment, the fallen too. Each gets all of it, and reads `quest.reward` for each thing and `quest.reward_coins`. Each Quest is done once in a World, for good. Whoever comes later gets nothing.
- **No room in the bag:** what does not fit goes into `Owed` in the same step, and comes when there is room. Nothing is lost.
- The two potions do not count for the five that Crumb sells you in a day.
- `TellCharacter` once for each, after things and coins.

### 9. Who decides, and what is sent

**The Host decides all of it,** for its own player in the same way.

| Message | Who | What is in it |
|---|---|---|
| `Resident` = 136 | Host to all | As in 2G, now for Peg too |
| `Shop`, `Counter` | as in 2H | The Resident is in it already |
| **A Quest request** (number from the Producer) | Guest to Host | One byte: 1 take the bun, 2 hand it over. Never change these numbers |
| **The Quests' state** (number from the Producer) | Host to all | The bun: not yet, to be had, out and warm with the seconds left, out and cold, done. The door: not yet, marked with its Spot, done |

- **The request** is answered once, as every one. In this order: healing `NotYet` · too far, asleep or gone `TooFar` · the bun is out, cold in the meantime, or done `Changed`, and the state is sent again · no room `NoRoom`. A fallen player gets `TooFast`. No new `Refusal`.
- **The state** goes out when something of it changes, and to whoever comes in, with the welcome. **Seconds left, not a time of day:** the PC counts down by itself. Nothing is sent because time passes.
- **Who did it** goes with the change to "done", so that all others can read the name. Whoever comes in later gets no such line.
- **A Guest who joins in the middle** has: Peg where they are, with the step they are taking; the bun and its seconds; the mark; what is done. No line of the past is repeated.
- Hanging the door needs no request of its own: `ObjectHost` hears of every door that is put down.
- `Messages.Version` goes up once, in slice 1, with the whole shape of both. The Producer gives the number.

### 10. What is saved

| What | Where |
|---|---|
| Peg: act, last step, door, day of the fall | In the World, in the part of the Residents from 2G |
| Whether each Quest is done | In the **World** |
| Coins, potions, pots, what is owed | With the character, as today |
| The bun, its seconds, the mark, the 10 seconds | **Never.** The mark follows from Peg's room |

- **Both parts come into the file in slice 1, under one new version of `SaveFile`** (number from the Producer), and one file of the version before stays in `SavesTests`. "Done" and the reward are saved in the same moment.
- **`feat/crumb` writes only Crumb:** `WorldResidents` has one field, its first byte is read as yes or no, and `ResidentState.Read` refuses every other kind. **If that byte is read as "how many" and the records as a list before 2G is merged, Peg needs no change there.** Otherwise slice 1 changes it under its own version.
- An older World with a Peg: neither Quest is done.

### 11. New Items

**All numbers from the Producer.** Raise `Saves.KnownKinds` as the failing test says.

| Item | Group | Pile | Crumb pays | "It comes from" (2I) |
|---|---|---:|---|---|
| Bun | not a material | 1 | `Quest` | Crumb, own line: `for.quest_bun` |
| Cold bun | the same | 1 | `Quest` | the same |
| Pot of paint, with one of 15 colours (Q7) | not a material | 99 | 3, a fifth of 12 | Peg sells it: `for.peg_sells` |

Door, table, chair, chest and bed get `for.peg_sells` on their cards too. 2I's test for "every Item has a source" would fail without these lines.

### 12. Every line of text

All stand in [the words of step 2](words-step-2.md#somebody-is-knocking).

| Where | Keys |
|---|---|
| Found and at home | `help.knock`, `help.wake_thread`, `help.wake`, all `resident.*`, all `peg.*` |
| The list | `ask.shop`, `ask.door`; at Crumb `ask.bun` |
| Peg's shop | `shop.buy`, `shop.coins`, `shop.price`, `shop.bought`, `refuse.coins`, `refuse.bag_full`, `refuse.shop_hit`, `refuse.peg_buys_nothing` |
| The bun | all `quest.bun*`, `item.bun*`, `help.bun`, `refuse.sell_quest` |
| The door | all `quest.door*`, `help.door_frame` |
| The reward | `quest.reward`, `quest.reward_coins` |
| **New,** in [Peg's own table](words-step-2.md#peg-moves-in) | `quest.bun.out`, `quest.bun.all`, `quest.door.all`, `refuse.bun_chest`, `for.peg_sells`, `for.quest_bun` |

## Slices

Each can be tested, reviewed and merged alone.

| Slice | Needs |
|---|---|
| 1 | 2G-1 to 2G-3 |
| 2 | 1, 2G-4 and 2G-5; for the 10 seconds slice 6 of 2I |
| 3 | 1; slices 1, 2 and 4 of 2H |
| 4 | 1 |
| 5 | 2, and the pot as an Item |
| 6 | 3, and 2K |

### Slice 1: Peg knocks, wakes and walks

Residents as a list, the protected figure, the version of file and messages with the whole shape of both Quests.

**First of all,** for seeds 1 to 100 of `WorldRecipe.Larger`: take out the two Timber Blocks, let Peg walk, and they stand at the lamp. Say how many steps the longest way has.

| Before | What happens | Then |
|---|---|---|
| World's clock 239.9 · 240 | A stands 10 from the cellar | silent · the first knock |
| A is 40.0 · 40.1 from Peg | | heard · silent |
| A at the start, B at the cellar | | A hears Crumb, B hears Peg |
| Peg sleeps | dig the ground under them, or put sand over them | nothing moves; the dig is refused |
| Peg sleeps, the door is whole | the thread through a hole in the ceiling, 0.5 s | awake, 1 Light less. Peg waits in the cellar |
| the same | take out the door | Peg goes |
| Crumb still sleeps | wake Peg | works; Peg waits at the lamp |
| Crumb waits at 397 | Peg comes | Peg stands at 395 |
| Crumb has a room | Peg comes | Peg stands at 397 |
| Peg is on the way | save, open | goes on from the last whole step |
| Peg is on the way | B joins | sees Peg where they are, and no line of the waking |
| two hold the thread on Peg | both finish in the same `Tick` | one pays, one Peg |
| a file of 2G with Crumb housed and Peg's object | open | Crumb at home, Peg stopped |
| a World without a Peg in its Plan | open | no Peg, no error |
| a file with two Pegs, or a Peg outside the World | open | refused as damaged |

### Slice 2: a room for each

| Before | What happens | Then |
|---|---|---|
| both wait, one room | it is ready | Crumb goes, Peg waits |
| both wait, two rooms | both are ready in the same `Tick` | each has one, never the same |
| one room with two doors | both wait | one Resident in it |
| Peg has set out | Crumb wakes | Peg keeps the room |
| a room is ready, A stands 3.0 from Peg | | Peg goes after 10 s |
| the same, A goes after 4 s | | Peg goes at once |
| A beside Crumb, B beside Peg, two rooms | A goes away | Crumb goes; Peg waits their own 10 seconds |
| A has Peg's shop open for 30 s | | Peg goes 10 s after it is shut, if A still stands there |
| a Ghost beside Peg | | does not count |
| Peg's room loses a wall | | Peg stays |

### Slice 3: Peg's shop

| You have | You do | Then |
|---|---|---|
| 12 coins | buy a door | 0 coins, 1 door |
| 11 coins | buy a door | `TooFewCoins` |
| 100 coins | table, chair | 20 coins |
| 60 coins | a bed | 0 coins |
| Peg's shop open | buy a Rest potion | `NotForSale` |
| Crumb's shop open | buy a door | `NotForSale` |
| Peg's shop open, 12 Buttons | sell, swap, take back | `NotForSale`, all as before |
| 12 Buttons sold at Crumb, shut at second 100 | open Peg's at 110, Crumb's at 160 | the row is there |
| the same | Crumb's at 160.1 | no row |
| Crumb's shop open | open Peg's | Crumb's is shut, its 60 s begin; Peg's is open |
| A at Peg, B at Crumb | Peg is hit | A's is shut, B's is open |
| four players at Peg | all buy a door in one `Tick` | four doors, 48 coins less in all |
| every row of Peg's | sell it to Crumb | brings less than it cost |

### Slice 4: the bun

| Before | What happens | Then |
|---|---|---|
| Crumb awake, Peg sleeps | look at Crumb's list | no `ask.bun`; the request: `Changed` |
| Peg awake, Crumb sleeps | | no bun |
| both awake | A asks | A has the bun; all PCs: 300 s left |
| the same, A's bag is full | A asks | `NoRoom`, Crumb still has it |
| A has it | A and B ask | `Changed`: A hears `quest.bun.where`, B `quest.bun.out` |
| A and B ask in the same `Tick` | | one of them has it |
| taken at second 100 | hand it over at 400 · 400.1 | done · `Changed`, it is cold |
| A is 3.0 · 3.1 from Peg | hand it over | done · `TooFar` |
| Peg walks home from the cellar | A hands it over there | done, and Peg walks on |
| A throws it to B at second 200 | B hands it over at 390 | done |
| it lies on the ground | it goes cold | a cold bun lies there |
| B has the cold one | A asks Crumb | A has a warm one, B none |
| a mouse carries it, it is cold | A asks | the mouse has nothing, A has a warm one |
| A has it | put it in a chest, sell it, swap it | none of it works |
| A has it | A falls and goes to the lamp | A has it still, the time runs |
| A has it | A's connection breaks | the bun is gone, Crumb has one at once |
| A has it | the Host saves, crashes, opens; A comes in | A has none, Crumb has one |
| all lie in bed, the World runs faster | 60 s of the Host's clock pass | 240 s left |
| three players, one is a Ghost | done | each has 2 Rest potions and 60 coins more |
| B's bag is full | done | 60 coins; the potions are in `Owed`, and come when a place is free |
| D comes a second later | | has nothing of it, and no line; the Quest is done |
| done, saved, opened | ask Crumb | no `ask.bun` any more |
| Peg falls while A carries it | | the time runs on |
| 150 ms and 2% loss, 299.9 s on the Host | hand it over | done if it reaches the Host in time, else cold. Never both |

### Slice 5: the door

| Before | What happens | Then |
|---|---|---|
| Peg waits at the lamp | | no mark |
| Peg moves in through the left door | | the mark is on it, on every PC |
| marked | open and shut it | nothing |
| marked | take it down, hang the same one | done |
| marked | hang a door elsewhere | nothing |
| the crooked house, two doors | hang the other one | nothing: only the marked one counts |
| the door is off | save, open, hang one | done |
| the door is off, a Block over the frame is gone | hang one | refused; after mending it works |
| Peg moves to another room | | the mark is there |
| B joins while it is marked | | B sees the mark |
| A takes it down, B hangs one | | both have the whole reward |
| four players, a slow connection, two hang it at once | | done once, each paid once |
| done | take the door down again | nothing more; no mark |

**One long test over slices 3 to 5:** two players, a slow connection, 2,000 requests by lot among all of Peg's and Crumb's, with throwing, leaving and coming back. After each step there is at most one bun in the World, no Quest is paid twice, and coins and things change only by what the rules say.

### Slice 6: the pot in the shop

Together with 2K, **because nothing sells before it can be used.** 12 coins, 15 colours (1 to 12 with Chalk, Ash and Soot, [the list](machines-and-building.md#the-27-colours)). A colour that Peg does not sell is `NotForSale`. That brush, roller and scraper come free with the first pot is 2K's. Pots from the door's reward count as the first pot too.

## Not in this ticket

Painting (2K) · the Washing Line (later) · the list of great works and the Quest for the Tiny Builders ([later](crafting-and-home.md#who-comes-and-when)) · lower prices for a happy Resident (step 3) · House furniture (2L) · a list of Quests on the screen (step 3, with Dot) · how the chalk mark and the bun look.

## Open, for the Game Director

| | The question | Why it is open | My suggestion, as written above |
|---|---|---|---|
| **Q1** | Who gets the reward? | [The home sheet](crafting-and-home.md#quests-steps-2-to-4): every player who helped. [The Glossary](../../GLOSSARY.md): every player present. Helping cannot be measured with one bun | Everybody who is in the World |
| **Q2** | May there be several buns, and may it be handed on, put in a chest, taken out of the World? | No sheet says it | One for the World, may be thrown, not in a chest, never leaves the World |
| **Q3** | Which clock counts the 5 minutes, and are they enough or too many? **When both wait at the first lamp, Crumb and Peg stand 2 Blocks apart, and the Quest takes three seconds** | The sheet gives only the 5 minutes. Peg says "Nobody ever got here hot before" | The Host's clock. Leave it easy the first time: whoever runs to Peg in the City has the run |
| **Q4** | Which 3 colours are the pots of the reward? | The sheet says only "3 pots of paint" | Three different ones of the 12 plain, by lot, for each player their own |
| **Q5** | Which frame does Peg mark? | A room must have a door before Peg moves in, so no frame is empty | The door they came in by: take it down, hang one. *Or* a second opening that you must break into a wall: more to do, but not every room has such a wall, and it can let Mobs in |
| **Q6** | Which furniture, and does a bed cost 40 or 60? | The screen: "Timber furniture 40 each". The price sheet: 40, 60 or 90 by its stage, and a bed is stage 2. No sheet lists the pieces that Peg has | Table, chair and chest 40, bed 60 |
| **Q7** | Does the pot of paint come with Peg or with 2K? | Row 2J names doors and furniture, the sheets name paint as well, and the reward needs it | The Item with slice 5, the shop's row with 2K |
| **Q8** | Does Peg take the bun on the way home? | "Carry it to Peg" | Yes: it is the only time that the Quest is a run |

**For the Producer:** numbers for three Items, one request, one message, `Messages.Version` and the `SaveFile`; the two points for 2H ([section 5](#5-pegs-shop)) and the one for `feat/crumb` ([section 10](#10-what-is-saved)) cost little now and more later.
