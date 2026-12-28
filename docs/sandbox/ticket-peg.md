# Ticket 2J: Peg moves in

Written 2026-12-25 by the Writer (AI), for the Producer. **The Game Director has settled its eight questions; nothing of it was played.** Part of [step 2](step-2.md). Rules only: engine-free, tests first, nothing runs in Unity yet.

**It adds only what is Peg's.** Knocking, waking, walking and rooms are [2G](ticket-crumb.md), the shop is [2H](ticket-shop.md), the talk is [2I](ticket-ask-crumb.md). Where nothing is said here, Peg does what Crumb does there.

**Sources:** [who comes](crafting-and-home.md#who-comes-and-when), [prices](crafting-and-home.md#who-sells-what-steps-2-to-4) and [first Quests](crafting-and-home.md#quests-steps-2-to-4); [Peg's cellar](first-world-maker.md#pegs-cellar); [the words](words-step-2.md#the-two-first-quests); Peg's shop at the end of [Crumb's shop](screens-two.md#crumbs-shop-as-step-2-has-it); [rooms](ticket-rooms.md).

Checked against `next-playtest` at cc152142 (Camel 42, Crumb 43, World file 11), `merge/four-hump` at 736539b8 (44, World file 12) and `feat/paint` at 3a984466 (45, World file 13). Crumb's knock, waking and walk to the lamp (2G-1 to 2G-3) are merged.

**Q1 to Q8** are [settled below](#settled-by-the-game-director), and the rules are written with the answers. **(W)** marks small things of mine that no sheet says.

## What you can do afterwards

Take a warm bun from Crumb and run. Hear a second knock deep under the City. Dig through the door that fell, give 1 Light, hand over the bun, and Peg goes home. Buy a door, a table, a chair, and hang Peg's door. Everybody who plays along is paid.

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
- **An older World has no Peg** ([Q16 in step 2](step-2.md)): no knock, no bun, no door, and no `ask.bun` in Crumb's list. A World whose Plan has a Peg and whose file is from before this ticket: they are where the object stands.

### 2. The way home

As in 2G: to the first lamp, one step in 0.25 s, with nobody beside them if need be.

- **It is long:** 47 rows up and 100 columns or more, so at least 25 seconds, and more with every bend.
- **This has to be proved.** The World maker checks that a *player* comes to Peg's door and back. A player jumps, a Resident does not: they step one row, or climb at a wall. Nobody has checked that a way without a jump leads from the cellar to the lamp. [Slice 1](#slice-1-peg-knocks-wakes-and-walks) begins with that test. **If it fails, stop and tell the Producer:** then the maker or the walking must change, and that is not Peg's.
- With the door still shut and no other hole Peg waits in the cellar and tries again when something is dug (2G).

**The proof was made on 2026-12-28 and failed:** in only 25 of 100 Worlds can Peg walk the whole way (the longest is 981 steps, about 4 minutes). The maker promises a way for players, who jump. **The Producer's answer: the Worlds and the walking stay as they are, and Peg knows a way of their own.** Not played yet.

| | The rule, for Peg on the first way to the lamp only |
|---|---|
| A whole way to the lamp | Peg walks it, as above |
| No whole way, and Peg cannot leave the cellar | Peg waits in the cellar, as above. Being unseen changes nothing |
| No whole way, but Peg can leave the cellar | Peg walks to the footing they can reach that is nearest to the lamp (columns and rows added, then fewer steps, then the left one) and waits there |
| Waiting there, and nobody in the World, standing or a Ghost, within 40 Blocks for 10 seconds together | Peg stands at their waiting place by the lamp. If no place is free there, Peg stays and tries again |
| A whole way opens while Peg waits | Peg walks it |

- It is one move on the Host, told like any other step, with no line of text and no flight across the screen. Nobody sees Peg go. Somebody at the lamp sees Peg arrive.
- The 10 seconds are not saved. A World with nobody in it does not count them.
- **So that nobody searches the cellar with a warm bun:** while Peg waits by the first lamp or lives in a room, Crumb says so with the bun (`quest.bun.lamp`, `quest.bun.home`; slice 4) in the place where Crumb names the side while Peg sleeps. On the way there is no such line. From the Game Designer's review.
- The bun can be handed over before and after it, and its time runs on. While Peg thanks somebody they do not go.

**Two at one lamp.** 2G gives two waiting places: one column from the lamp towards the start, then one on the other side. **A place where another Resident waits is taken.** With the lamp at 396 and the start at 400 the first to come stands at 397, the second at 395.

### 3. Peg's room

As in 2G and 2F. One room for each. `ResidentKind.Peg` = 2 is there already.

- **If one room is free and both wait,** the first in the order of `ResidentKind` gets it: Crumb. Whoever has set out for a room keeps it.
- **Peg waits for whoever reads, as Crumb does:** at most 10 seconds before setting out, while a player who stands is within 3 Blocks. The rule of [2I, section 10](ticket-ask-crumb.md#10-crumb-waits-for-whoever-reads) is **one rule for every Resident.** Each has their own 10 seconds.
- Falling, the ground, and being put home when a boss wakes: as in 2G.

### 4. Talking to Peg

Opening, distances and closing are those of [2I, section 9](ticket-ask-crumb.md#9-opening-and-closing). The greetings are `peg.hello_1` to `peg.hello_4`, never the same twice in a row, and `peg.no_room` at the lamp. If Peg came to the lamp [their own way](#2-the-way-home), the first talk after it begins with `peg.own_way` instead, once, to whoever talks first. The Host remembers it only while the World is open; it is not saved.

| Peg's list | When |
|---|---|
| `ask.shop` | Always |
| `ask.door` | From waking until the door hangs. In their room the first press takes the door down ([section 7](#7-the-door)) |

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
| Chest | `Chest` | 1 | 40 | 10 M |
| Bed | `Bed` | 2 | 60 | 10 M |
| Pot of paint | 139 | – | 12 | 2 M. [Slice 6](#slice-6-the-pot-in-the-shop) |

One M is 4 coins at stage 1 and 6 at stage 2. A thing with a stage goes by its own; a pot has none and goes by the step in which Peg comes ([which stage counts](crafting-and-home.md#who-sells-what-steps-2-to-4)).

- **These are the Items that the Workbench makes.** Nothing new to draw, name or put down. The Washing Line is [not in step 2](step-2.md).
- **Nobody earns by it:** Crumb pays 3 for a door, 4 for a table, 2 for a chair, 6 for a chest, 12 for a bed.
- **Peg buys nothing.** Sell, Swap and Take back at Peg are `NotForSale`. That Peg only sells stands at the foot of the page, always: `shop.peg_only_sells`.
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
| It is there to ask for | **Trial (Producer, 2026-12-29): once Crumb has a room** (`SavedWorld.Rooms.HomeOf`), until Peg has it, **also while Peg still sleeps:** `ask.bun` in Crumb's list. Before that the stage is `NotYet` and the request gets `Changed`. Whoever wakes Peg first has lost nothing. Only in a World with a Peg. [Why](first-two-hours.md#2-the-bun-sent-you-into-the-city-before-the-first-dim) |
| Where to | While Peg has not been woken, Crumb adds on which side of the first lamp Peg is and that it is far down, behind a door that fell. Left or right by Peg's column, in a mirrored World too: `quest.bun.left`, `quest.bun.right`. The number is how far Peg's feet are below the first lamp, rounded to tens: 47 is said as 50. The Host says both, in the Quests' state: a Guest's PC does not know the first lamp. As long as Peg sleeps, the line comes each time you ask, also with a new bun |
| You take it | Within 3 Blocks of Crumb, as for the shop. One Item, **Bun**, comes into **the first free place of the quick bar** (places 1 to 7), so that you can throw it. Only if all are taken, into the bag. The same for whoever picks it up. (`Bag.Lay` puts only weapons and Blocks into the quick bar today, so the bun needs a line there.) No room at all: `NoRoom`, and nothing begins |
| Peg still sleeps | Wake them first (2G). The press after that hands it over, if it is still warm |
| It is warm | For **300 seconds** ([the Quest](crafting-and-home.md#quests-steps-2-to-4)). At exactly 300.0 it is still warm |
| It is cold | The same Item in the same place becomes **Cold bun** |
| You hand it over | Within 3 Blocks of Peg, middle to middle, both awake and standing, you do not heal. The bun is gone, the Quest is done |
| Peg is on the way (W) | They take it there too. They also take it at the lamp and in their room |
| Peg thanks you | They finish the step they are in and **stand still for 4 seconds,** then walk on. In these 4 seconds they set out for no room either; the 10 seconds of [section 3](#3-pegs-room) begin after them (W). A fall, and being put home when a boss wakes, do not wait |

**The rules in between:**

- **One bun for the whole World.** While somebody carries it warm, Crumb gives no second one. Whoever asks and has it hears `quest.bun.where`, anybody else `quest.bun.out`. What a Button Mouse carries, its player carries.
- **If nobody carries it, Crumb gives a new one** with a new 300 seconds, also while the old one is warm, and says `quest.bun.where`. The old one is gone in the same step. If the new one has no room, the old one stays.
- **Anybody may carry it.** You can throw it to a friend like any other thing, and the 300 seconds go with it. A Button Mouse may carry it too.
- **A chest does not take it,** warm or cold: `refuse.bun_chest`. It would be forgotten there.
- **After it is cold, Crumb gives a new one** to whoever asks, with `quest.bun.cold`. In the same step the old one is gone, wherever it is: in a bag, on the ground, on a mouse. So there are never two.
- **It never leaves the World.** When its carrier leaves or their connection breaks, it is taken from the bag, and Crumb has a new one at once. When the World is closed, the same. Whoever comes in with a bun in the bag, after a crash, loses it on entering: take it out **after** the visit and the character are brought together, or an old copy brings it back.
- It cannot be sold, swapped, worn or used up, and has a pile of 1. It is no material, so a Button Thief does not take it, and it does not fall with you ([modes](modes-and-together.md#what-you-lose-and-how-it-comes-back)).
- **The 300 seconds are the Host's clock** (`now` in `Tick`), as the 60 in 2H, not the World's, which runs faster while all lie in bed.
- **Everybody can see who carries it:** the Host says so, or that it lies on the ground ([section 9](#9-who-decides-and-what-is-sent)).

**When it is done:** Peg says `quest.bun.done`, all others read `quest.bun.all`. Crumb says `quest.bun.thanks` once, the next time you talk to them. Every player gets [the reward](#8-the-reward).

- **From QA on 2H slice 1.** The bun is the first Item that Crumb refuses with `NoSale.Quest`. It must not be swapped either: `Prices.IsSwapped` refuses only `NoSale.Boss` today, so ask there for `NoSale.None`. Test it.

### 7. The door

*Peg was hanging a door. It hung them.*

**The sheet says:** any door stands in the frame that Peg marks in Peg's own room. **But a room without a door is no room,** so Peg never moves in where a door is still missing. So Peg takes one down:

| Step | Rule |
|---|---|
| Peg marks the frame | When they have moved in: **the Spot of the door through which they came.** The Host notes it when Peg is given the room, and saves it ([section 10](#10-what-is-saved)). On every PC a chalk mark shows there. `help.door_frame` stands in the help line **only while no door is in the frame** and you are within reach of it |
| Peg takes it down | When a player asks about the door (`ask.door`) while Peg is in the room. It lies as a thing on the floor at the frame, on Peg's side. Never by itself, and never while nobody asked |
| What to do | Hang one. The same one, one from Peg's shop, one you made: **any door** |
| Done | When a player puts a `Door` on the marked Spot, after it was marked |

- Peg says `quest.door.ask` as they take it down, `quest.door.where` when asked again.
- **In one step on the Host:** the door goes and the thing is there, as when a player takes a door down. If the marked door is off already, only the line comes.
- At the lamp the answer to `ask.door` is `peg.no_room`.
- **Nobody has to ask first.** Whoever takes the marked door down and hangs one without having heard of it has done it.
- **While the door is off,** the room is open. Peg stays, as 2F says for a room in repair.
- **The mark stays through repairs and falls,** also when its door is off and another door still leads into the room. When the Quest is done, it is gone.
- **Peg moves to another room:** the mark goes there. If the wall over or under the frame is gone, a door does not hold there (`Refusal` as always), and the mark waits until it is mended.
- A door that already stands there, or that is only opened and shut, does not count.
- Peg says `quest.door.done`, all others read `quest.door.all`. Everybody gets the reward.

### 8. The reward

| Quest | From | Things | Coins |
|---|---|---|---:|
| Hand on the bun | Crumb, whose Quest it is | 2 Rest potions | 60 |
| Hang the door | Peg | 3 pots of paint: three different ones of the 12 plain colours, by lot, for each player their own. Luck changes nothing | 60 |

- **60 coins are 10 M.** Coins have no stage, so one M counts by the step in which the Resident comes: 6 in step 2.
- **Who gets it:** every player who is in the World at that moment, the fallen too. Each gets all of it. Each Quest is done once in a World, for good. Whoever comes later gets nothing.
- **No room in the bag:** what does not fit goes into `Owed` in the same step, and comes when there is room. Nothing is lost.
- **What you read,** three lines: `quest.reward` (*From Crumb*), then `pickup.line` (*+ 2 Rest potion*), then `quest.reward_coins` (*+ 60 coins*). The three pots are **one** line, *+ 3 Pot of paint*, with their three colours as patches.
- **If something of it went into `Owed`,** `quest.reward_owed` stands under them. When it comes, the usual `pickup.line` says so.
- The two potions do not count for the five that Crumb sells you in a day.
- `TellCharacter` once for each, after things and coins.

### 9. Who decides, and what is sent

**The Host decides all of it,** for its own player in the same way.

| Message | Who | What is in it |
|---|---|---|
| `Resident` = 136 | Host to all | As in 2G, now for Peg too |
| `Shop` = 57, `Counter` = 135 | as in 2H | Use the Resident in 2H's messages |
| **A Quest request** = 59 | Guest to Host | One byte: 1 take the bun, 2 hand it over, 3 ask about the door in Peg's room. Never change these numbers |
| **The Quests' state** = 139 | Host to all | The bun: not yet, to be had, out and warm with the seconds left, out and cold, done. **While it is out: which player carries it, or that it lies on the ground.** As long as Peg sleeps, also on which side they are and how deep. The door: not yet, marked with its Spot, done. **With a change to "done", for each player what they got:** the colours of the three pots, and whether something went into `Owed` |

- **The request** is answered once, as every one. In this order: healing `NotYet` · too far, asleep or gone `TooFar` · somebody carries the warm bun, it is cold when handed over, or the Quest is done, or 3 while Peg is not in their room: `Changed`, and the state is sent again · no room `NoRoom`. A fallen player gets `TooFast`. No new `Refusal`.
- **The state** goes out when something of it changes, and to whoever comes in, **after `ComesToLife`** and not in the welcome itself: only then does the PC know the players, and can check that the carrier is one of them. **Seconds left, not a time of day:** the PC counts down by itself. Nothing is sent because time passes.
- **Who carries it** is sent again only when that changes: taken, thrown, picked up, or fetched by a mouse. Not at every step of the way.
- **What you got** is in your own copy only. Whoever comes in later gets none. The colours are said even if all three pots are in `Owed`: no PC could work them out, for the lot is the Host's.
- **Who did it** goes with the change to "done", so that all others can read the name. Whoever comes in later gets no such line.
- **A Guest who joins in the middle** has: Peg where they are, with the step they are taking; the bun, its seconds and who carries it; the mark; what is done. No line of the past is repeated.
- Hanging the door needs no request of its own. In `WorldHost.UseObject`, check the marked Spot after `ObjectHost.Decide` accepts a placement.
- `Messages.Version` goes up once, in slice 1, with the whole shape of both. The Producer gives the number.

### 10. What is saved

| What | Where |
|---|---|
| Peg's act and last completed step | In `SavedWorld.Residents`. `ResidentState.Write` keeps the drop in progress, the door and side for `ToRoom`, the day for `Fallen`. Only the network copy has the next step and its start time |
| Whether each Quest is done | In the **World**, in a new part for the Quests |
| The Spot of the marked door | In the same part, from slice 1 on: set when Peg is given a room, replaced with a new room, gone when the Quest is done. It cannot be worked out later: 2F saves only the room's anchor and day, and a Resident's door is saved only on the way |
| Coins, potions, pots, what is owed | With the character, as today |
| The bun, its seconds, who carries it, the 10 seconds, the 4 seconds | **Never** |

- **Slice 1 adds Peg to the existing Residents and appends the Quests under one new version of `SaveFile`.** In `SaveFile.RestOf` keep Residents (11) before personal chests (12). Paint (13) changes the Chunks and bosses' ground. Its branch alone lacks the personal chests. Append the Quests after all existing World data. The Producer gives the version. Keep a file of the preceding version in `SavesTests`. Save "done" and the reward together.
- **Take the bun out of every disk copy,** warm or cold, including loose Items, mouse loads, visits and characters. Keep it in network copies. Strip it again after `Visits.Enter` reconciles the character with the saved visit. A saved visit can replace what was in the bag.
- **`WorldResidents.All` is already sorted by kind.** `Pack` writes the count. Keep the duplicate check in `Open`. In `ResidentState.Read` accept and return either Crumb or Peg in both file and message reads. The reader currently checks for Crumb and also creates Crumb on return.
- **Read both older formats.** Before version 11, `WorldResidents.From` builds from the Plan and objects. From 11 until 2J, `WorldResidents.Open` reads Crumb's saved state. Keep it and add Peg from `FindKind.Peg` and the stopped object. Pass the file version to distinguish an old list from a damaged new one. Check Peg against the World as `Open` checks Crumb. Use `From` for new Worlds too.
- An older World with a Peg: neither Quest is done.

### 11. New Items

**Numbers from the Producer.** Bun **137**, Cold bun **138**, Pot of paint **139** (made once by slice 5 here or by [2K slice 2](ticket-paint.md#slices-and-proofs), whichever is first). Add the Items to row 5 of `SavesTests`. As [STATE](../STATE.md) says, all additions since the last game with players share `Saves.KnownKinds` 5. A full pot has its colour in `Thing.Colour`. The 27 amounts in `SavedCharacter.PaintPots` are for open pots. Keep those amounts through visits when removing the bun from disk copies.

| Item | Group | Pile | Crumb pays | "It comes from" (2I) |
|---|---|---:|---|---|
| Bun | not a material | 1 | `Quest` | Crumb, own line: `for.quest_bun` |
| Cold bun | the same | 1 | `Quest` | the same |
| Pot of paint, with one of 15 colours | not a material | 99 | 3, a fifth of 12 | Peg sells it: `for.peg_sells` |

Door, table, chair, chest and bed get `for.peg_sells` on their cards too. 2I's test for "every Item has a source" would fail without these lines.

### 12. Every line of text

All stand in [the words of step 2](words-step-2.md#somebody-is-knocking).

| Where | Keys |
|---|---|
| Found and at home | `help.knock`, `help.wake_thread`, `help.wake`, all `resident.*`, all `peg.*` |
| The list | `ask.shop`, `ask.door`; at Crumb `ask.bun` |
| Peg's shop | `shop.buy`, `shop.coins`, `shop.price`, `shop.bought`, `refuse.coins`, `refuse.bag_full`, `refuse.shop_hit`, `shop.peg_only_sells` |
| The bun | all `quest.bun*`, `item.bun*`, `help.bun`, `refuse.sell_quest` |
| The door | all `quest.door*`, `help.door_frame` |
| The reward | `quest.reward`, `pickup.line` (step 1), `quest.reward_coins`, `quest.reward_owed` |
| **New,** in [Peg's own table](words-step-2.md#peg-moves-in) | `quest.bun.left`, `quest.bun.right`, `quest.bun.out`, `quest.bun.all`, `quest.door.all`, `refuse.bun_chest`, `for.peg_sells`, `for.quest_bun`, `quest.reward_owed`, `shop.peg_only_sells` |

### 13. What the screens added

The UI/UX Designer drew [the screens](screens-two.md#peg-and-the-two-first-quests-step-2-ticket-2j) and found ten places where this ticket did not work. The Producer accepted all ten; they stand in the rules above. **No new message number:** only what 139 holds has grown.

| # | Point | Rule | Slice |
|---:|---|---|---|
| 1 | Who carries the bun, or that it lies there | [9](#9-who-decides-and-what-is-sent) | Its place in the message: 1. Filled: 4 |
| 2 | Nobody carries it: a new one, and the old one goes | [6](#6-the-bun) | 4 |
| 3 | Into the quick bar first | 6 | 4 |
| 4 | Peg stands still for 4 seconds | 6 | 4 |
| 5 | `help.door_frame` only at an empty frame | [7](#7-the-door) | 5 |
| 6 | The reward in three lines, three pots in one | [8](#8-the-reward) | 4 the potions, 5 the pots |
| 7 | The Host says which colours | 9 | Its place in the message: 1. Filled: 5 |
| 8 | `quest.reward_owed` | 8 | Its place in the message: 1. Filled: 4, and 5 for the pots |
| 9 | The bun's reward is from Crumb | 8 | 4 |
| 10 | Peg only sells: always at the foot of the page | [5](#5-pegs-shop) | 3 |

## Slices

Each can be tested, reviewed and merged alone.

| Slice | Needs |
|---|---|
| 1 | 2G-1 to 2G-3 (merged) |
| 2 | 1, 2G-4 and 2G-5; for the 10 seconds slice 6 of 2I |
| 3 | 1; slices 1, 2 and 4 of 2H |
| 4 | 1 |
| 5 | 2, and the pot as an Item |
| 6 | 3 and 5, together with 2K-4 |

### Slice 1: Peg knocks, wakes and walks

Use the existing list of Residents, protect the figure and give the file and messages the whole shape of both Quests.

**First of all,** for seeds 1 to 100 of `WorldRecipe.Larger`: take out the two Timber Blocks, let Peg walk, and they stand at the lamp. Say how many steps the longest way has. **Done, and it failed in 75 of 100:** [the answer](#2-the-way-home). The test that must be green now, for the same 100 seeds: with the two Blocks out, Peg can leave the cellar, and either walks to the lamp or has a place to wait and a free place by the lamp.

Use `ResidentWays` and `ResidentWays.ByLamp` from Peg's feet for that test. `WorldCheck.WayToPeg` checks the player's way. Once the test passes, extend these parts of 2G.

- `FindKind.Peg` (18), `ObjectKind.Peg` (33) and `ResidentKind.Peg` (2) exist. `ResidentListener.Listen` already picks the nearest stopped Resident. Include Peg in the protection in `WorldHost.Melt` too.
- Keep `ThreadTo.Object`, `ThreadEnd.Waking` and `Refusal.NoLight` (22). In `WorldGuest.Residents.cs` extend `WakeAim`, `WakeEnd` and the baker's notices to distinguish the two Residents. In `WorldHost.Threads.cs` extend `MayHold` and `Hold`. In `WorldHost.Residents.cs` check the figure at those feet in `MayWake` and wake that kind in `TendWakeThreads`. Keep `EndThreadsOn(ThreadEnd.OnObject(feet))` for that figure alone.
- `WalkHome` currently has one `wayHome` and one `checkWay`. Keep each Resident's steps and need to check again separately. Exclude the other Resident's waiting place when `WayToLamp` asks `ByLamp` where to stand. Keep `TellResidents` for the join and send the Quests after `ComesToLife`.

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
| A holds Crumb, B and C hold Peg | B's 0.5 s are over | Peg wakes; C's thread is gone, **A's stays,** and wakes Crumb |
| B carries the bun (set by hand) | D joins | D gets the lives first, then the Quests' state, and takes B as the carrier |
| a room with two doors is given to Peg | save, open | the same door is noted |
| a file before 11 with Peg's find and figure | open | Peg stopped |
| a file of 11 with Crumb walking and Peg's object | open | Crumb keeps the completed step and any drop, Peg stopped |
| a file of 12 with a personal chest and Peg's object | open | the chest survives, Peg stopped |
| the last version before 2J with Crumb housed and Peg's object | open | Crumb at home, Peg stopped |
| a World without a Peg in its Plan | open | no Peg, no error |
| a file with two Pegs, or a Peg outside the World | open | refused as damaged |
| the Quests' state with a carrier, with one that lies there, with three colours, with something owed | pack it, read it | the same. A carrier who is not in the World, or a colour that is not one of the 12: refused as damaged |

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
| nothing to sell, coins or none | open Peg's page | `shop.peg_only_sells` is there from the beginning, and no request was refused |
| every row of Peg's | sell it to Crumb | brings less than it cost |

### Slice 4: the bun

| Before | What happens | Then |
|---|---|---|
| Crumb awake, at the lamp or on the way to a room, Peg asleep or awake | A asks | `Changed`, no bun. When Crumb has moved in, all PCs hear that it is there |
| Crumb awake with a room, Peg sleeps | A asks | A has the bun, and Crumb says the side and 50 Blocks; the same on a Guest's PC and in a mirrored World |
| A has it, taken 200 s ago, Peg sleeps | A wakes Peg and hands it over | done, 1 Light less; Peg walks after 4 s |
| the same, 300.1 s ago | | Peg is awake, the bun is cold |
| a World without a Peg | look at Crumb's list | no `ask.bun`; the request: `Changed` |
| Peg awake, Crumb sleeps | | no bun |
| both awake, Crumb with a room | A asks | A has the bun; all PCs: 300 s left |
| the same, A's bag is full | A asks | `NoRoom`, Crumb still has it |
| A has it | A and B ask | `Changed`: A hears `quest.bun.where`, B `quest.bun.out` |
| A and B ask in the same `Tick` | | one of them has it |
| A's quick bar has a free place 5 | A takes the bun | it lies in place 5, and what A holds in the hand is the same |
| places 1 to 7 are taken | A takes the bun | it lies in the first free place of the bag |
| A's cold bun lies in place 3, all else is full | A asks | the warm one lies in place 3 |
| A throws it, B has a free place 2 | B picks it up | it lies in B's place 2 |
| A has it | | all PCs: A carries it. A walks for a minute: nothing is sent |
| the same | A throws it, B picks it up | all PCs: it lies there, then B carries it |
| A's mouse carries it | B asks | all PCs: A carries it. B hears `quest.bun.out` |
| it lies there warm, 100 s left | B asks | B has a new one with 300 s, the old one is gone, B hears `quest.bun.where` |
| the same, B's bag is full | B asks | `NoRoom`, the old one lies there still with 100 s |
| the same | A picks it up and B asks in the same `Tick` | one bun in the World, in the order in which the Host reads them |
| A has it | D joins | D's PC knows that A carries it, and the seconds |
| taken at second 100 | hand it over at 400 · 400.1 | done · `Changed`, it is cold |
| A is 3.0 · 3.1 from Peg | hand it over | done · `TooFar` |
| Peg walks home, a step begun | A hands it over there | done; Peg finishes that step, takes none for 4.0 s, then walks on |
| the same | B joins 2 s later | sees Peg stand, and go on at the same time as everybody |
| the same | save and open within the 4 s | Peg walks: the 4 s are not saved |
| Peg waits at the lamp, a room is ready, A stands there | A hands it over | Peg sets out 14 s later; if A goes away, after 4 s |
| Peg thanks A | the ground under Peg goes | Peg falls to the next footing at once |
| A throws it to B at second 200 | B hands it over at 390 | done |
| it lies on the ground | it goes cold | a cold bun lies there |
| B has the cold one | A asks Crumb | A has a warm one, B none |
| a mouse carries it, it is cold | A asks | the mouse has nothing, A has a warm one |
| A has it | put it in a chest, sell it, swap it | none of it works |
| A has it | A falls and goes to the lamp | A has it still, the time runs |
| A has it | A's connection breaks | the bun is gone, Crumb has one at once |
| A has it | the Host saves, crashes, opens; A comes in | A has none, Crumb has one |
| it lies on the ground · a mouse carries it, each time warm and cold | save, open | it is nowhere; whoever asks Crumb gets one, and there is one |
| A has it, and only the visit or only the character was saved with it by an older copy | A comes in | A has none |
| all lie in bed, the World runs faster | 60 s of the Host's clock pass | 240 s left |
| three players, one is a Ghost | done | each has 2 Rest potions and 60 coins more |
| B's bag is full | done | 60 coins; the potions are in `Owed`, and come when a place is free. B's PC is told that something is owed, A's that nothing is |
| B's pile has 98 potions, all else is full | done | 99 potions, 1 in `Owed`, and B's PC is told |
| done | | each PC: from Crumb, 2 Rest potions, 60 coins |
| D comes a second later | | has nothing of it, and no line; the Quest is done |
| done, saved, opened | ask Crumb | no `ask.bun` any more |
| Peg falls while A carries it | | the time runs on |
| 150 ms and 2% loss, 299.9 s on the Host | hand it over | done if it reaches the Host in time, else cold. Never both |

### Slice 5: the door

| Before | What happens | Then |
|---|---|---|
| Peg waits at the lamp | | no mark |
| Peg moves in through the left door | | the mark is on it, on every PC |
| marked, nobody asked | an hour passes | the door hangs, and `help.door_frame` is never there |
| the door is off | A stands within reach of the frame · hangs one | `help.door_frame` is there, also without a door in the bag · it is gone |
| marked | A asks about the door | it lies at the frame as one thing; the room is open, Peg stays |
| the same | A and B ask in the same `Tick` | one door lies there, never two |
| Peg waits at the lamp | ask, also with a request 3 | `peg.no_room`; `Changed` |
| marked | open and shut it | nothing |
| marked | take it down, hang the same one | done |
| marked | hang a door elsewhere | nothing |
| the crooked house, two doors | hang the other one | nothing: only the marked one counts |
| the door is off | save, open, hang one | done |
| a room with two doors, the marked one is off | save, open | the mark is where it was; hanging a door at the other place does nothing, at the mark it is done |
| the door is off, a Block over the frame is gone | hang one | refused; after mending it works |
| Peg moves to another room | | the mark is there |
| B joins while it is marked | | B sees the mark |
| A takes it down, B hangs one | | both have the whole reward |
| done, a slow connection | | A's and B's PCs each know their own three colours, the same as the pots in their bags, and one line for the three |
| done, A's bag is full | | A's PC knows the three colours and that they are owed. When a place is free they come in these colours |
| done | D joins | D is told no colours |
| four players, a slow connection, two hang it at once | | done once, each paid once |
| done | take the door down again | nothing more; no mark |

**One long test over slices 3 to 5:** two players, a slow connection, 2,000 requests by lot among all of Peg's and Crumb's, with throwing, leaving and coming back. After each step there is at most one bun in the World, no Quest is paid twice, and coins and things change only by what the rules say.

### Slice 6: the pot in the shop

Together with [2K-4](ticket-paint.md#slices-and-proofs), **because nothing sells before it can be used.** 12 coins, 15 colours (1 to 12 with Chalk, Ash and Soot, [the list](machines-and-building.md#the-27-colours)). A colour that Peg does not sell is `NotForSale`. That brush, roller and scraper come free with the first pot is 2K's. Pots from the door's reward count as the first pot too.

## Not in this ticket

Painting (2K) · the Washing Line (later) · the list of great works and the Quest for the Tiny Builders ([later](crafting-and-home.md#who-comes-and-when)) · lower prices for a happy Resident (step 3) · House furniture (2L) · a list of Quests on the screen (step 3, with Dot) · how the chalk mark and the bun look.

## Settled by the Game Director

2026-12-25, read as a player would meet it; nothing played. None of it goes against [the design](../design.md). The rules above are written with these answers.

| | The question | Answer | Why |
|---|---|---|---|
| **Q1** | Who gets the reward? | **Everybody who is in the World,** the fallen too, all of it | The Glossary says "every player present". Nobody has to stand in the right place while a friend runs |
| **Q2** | One bun or several? | **One, as suggested:** it may be thrown, goes into no chest, never leaves the World | Throwing it from friend to friend is the fun of it with four |
| **Q3** | The clock, and is it too easy? | The Host's clock and 5 minutes: yes. **But the bun is there also while Peg still sleeps,** at first from the moment Crumb was awake; **Trial (Producer, 2026-12-29): once Crumb has a room.** Crumb says on which side Peg is. | See below. This is the one real change |
| **Q4** | Which pots? | **As suggested:** three different ones of the 12 plain, by lot, for each player their own. Luck changes nothing | Friends have something to swap |
| **Q5** | Which frame? | **The door they came in by. When you ask Peg about the door, Peg takes it down,** and it lies there for you. Then the frame is empty | See below |
| **Q6** | Which furniture? | **As suggested:** table, chair and chest 40, bed 60 | It follows the price sheet; more pieces come later |
| **Q7** | When does the pot come? | **As suggested:** the Item with slice 5, the shop's row with 2K | Nothing is sold before it can be used |
| **Q8** | On the way home? | **As suggested:** yes | Whoever stands there with a warm bun should never hear "not now" |

**Q3, why.** As it was, the bun came only when both were awake. Then both stand at the lamp or live side by side, and a run against the clock takes three seconds. That is a present, no Quest, and "Nobody ever got here hot before" would be a joke at the player's cost. Now the way leads **down:** into the City, through the fallen door, wake Peg, hand it over while it steams. The first bun will often go cold, for you do not know the way yet. The second one is the run, and that is just what Crumb says: "Run this time." It also tells you that there is a Peg, before any knock does. Whoever wakes Peg first still has the easy way. It costs nobody anything: no time limit, and a new bun at once.

**Q5, why.** Taking down a door that you have just hung, only to hang it again, is a chore. When the carpenter lifts it off its hinges and looks at you, it is a scene, and one act is left for you. It happens only when a player who stands there asks, so nobody comes home to an open house. A second opening is out: not every room has the wall for it.

**To look at in play:** does anybody find the way with the first bun, and is it annoying or funny when it goes cold? If annoying, 7 minutes before anything else.

**For the Producer.** Assign `Messages.Version` and the `SaveFile` version at the merge. The [two points for 2H](#5-pegs-shop) still apply. Item 139 is shared by 2J-5 and 2K-2. Whichever comes first adds it.
