# Ticket 2I: "What is this for?" and "What now?"

Written 2026-12-25 by the Writer (AI), for the Producer. **Reviewed and settled 2026-12-28 by the Game Designer (AI) against `origin/next-playtest` (`d773efba`); nothing of it has been compiled or played in Unity yet.** Part of [step 2](step-2.md). Rules only: engine-free, tests first.

**It begins where Crumb is awake and somebody walks up to them.** Finding and waking Crumb are ticket 2G (`#92`, closed), the shop is [2H](ticket-shop.md) (`#94`).

**Reviewed UI/UX additions (2026-12-25, settled 2026-12-28):** the words at Crumb, how many answers there are ([section 7](#7-in-which-order-crumb-speaks)), when the talk may begin and what ends it ([section 9](#9-opening-and-closing)), and that Crumb waits for whoever reads ([section 10](#10-crumb-waits-for-whoever-reads)) are all **kept**.

**Sources:** [how it looks](screens-two.md#ask-crumb-step-2-ticket-2i); [the card](screens-two.md#what-is-this-for-step-2-with-crumb-full-in-5a); [Crumb's tips](people-and-firsts.md#6-what-to-do-next-crumbs-tips); [the words](words-step-2.md#what-is-this-for); [numbers](../agents/numbers.md) (`Advice = 137` confirmed free of conflicts).

**Read against the code:** on 2026-12-25 by the Game Director (AI) (`64c9dac0`), and re-checked on 2026-12-28 by the Game Designer (AI) on `origin/next-playtest` (`d773efba`). **All 13 body `(W)` Writer choices (14 `(W)` lines including the old legend) were reviewed and kept** — none contradict [design.md](../design.md) or [decisions.md](../decisions.md).

**Needs (updated 2026-12-28 against `origin/next-playtest` `d773efba`):**

| For | What | How it stands |
|---|---|---|
| Slice 1 | `Prices` (2H slice 1), `Recipe`, `Gather`, `BlockType`, `MobDrops`, `Finds`, `Bag.ToStartWith`; add `BossPrize.All` | **Merged** (`2H` s1–4 merged; `BossPrize.All` added by Slice 1 or 2) |
| Slice 2 | `SavedCharacter`, `MobBeaten`, `GivePrize`, `BossPrize` | **Merged** |
| Slice 3 | `Prices`, `SavedCharacter.Known`, swap rule (`2H` s1–3), `WorldObjects.ChestsNear` | **Merged** (waits only on Slices 1–2) |
| Slice 4 | `SavedWorld.Rooms` (`2F` `#90`), `WorldBosses`, `WorldHost` | **Merged** (waits only on Slice 2 for `SavedWorld.Been`) |
| Slice 5 | Slice 4, `sentHome` mark in `Resident 136` (`2G` `#92`, `Messages 56`) | **Merged** (`#92` closed; waits only on Slice 4) |
| Slice 6 | Crumb waiting & setting out (`2G` `#92`), open-shop flag (`WorldHost.Shop.cs` `guest.ShopIsOpen`) | **Merged** (can check `ShopIsOpen && ShopWith == who` directly without waiting for `#94` s5) |

**Which slices can start today without waiting for `#98` (2R) or `#99` (2J):**

| Slice | Can start today? | Internal prereq | Needs `#98` (2R) or `#99` (2J)? | Notes for `origin/next-playtest` (`d773efba`) |
|---|---|---|---|---|
| **Slice 1** (`Sources.Of`) | **Yes, right away** | None | **No** | Keep a temporary test allowlist for already-merged `ItemKind` `139–145` (`PaintPot`, `Brush`, `PaintRoller`, `Scraper`, `Stamp`, `MapLetter`, `ReturnedPost`) whose source tickets (`#95` s4, `#96` s3+, `#99`) are still in work; remove each entry as those tickets land. Birch is cut (`#81`, [lands-table.md](lands-table.md#what-grows-in-the-whitewood-and-the-singing-dunes-exactly)) |
| **Slice 2** (`SavedCharacter.Met` + save) | **Yes, right away** | None | **No** | Coordinate `SaveFile.Version` with Producer at merge (next free **`18`** after `#98` 16 and `#99` 17; `Saves.KnownKinds` stays 5) |
| **Slice 3** (`WhatFor.Of` card) | **Yes, after Slices 1–2** | Slices 1, 2 | **No** | Pure rules, no Host or wire changes |
| **Slice 4** (`Advice = 137` + `Been`) | **Yes, after Slice 2** | Slice 2 | **No** | `Advice = 137` is reserved for `2I`; `ResidentKind.Peg = 2` is already in `ResidentState.cs` for the Peg-in-room test. Coordinate `Messages.Version` with Producer at merge (next free **`66`**) |
| **Slice 5** (`CrumbTalk`) | **Yes, after Slice 4** | Slice 4 | **No** | `sentHome` (`2G-5`) is already merged in `WorldHost.Residents.cs` |
| **Slice 6** (`Crumb waits` 10 s) | **Yes, right away** | None | **No** | Works on merged `#92` + `WorldHost.Shop.cs` (`guest.ShopIsOpen`); `#99` Peg reuses this exact rule once merged |

## What you can do afterwards

Choose a thing from your bag, and Crumb tells you what you can make from it, what they would swap for it, what they pay, and where it comes from. Ask "What now?", and Crumb tells you what they have heard. Ask again, and they say it plainly.

## Exact rules: "What is this for?"

### 1. Who works it out

**The player's own PC, alone. Nothing is asked and nothing is sent.** It has all it needs: the bag, the tables of the rules, and what this character knows. So the answer comes at once, also with a slow connection.

### 2. What a character knows

| What | Where | Known when |
|---|---|---|
| An Item | `SavedCharacter.Known`, from 2H | It was in their bag once |
| A Mob | **New: `SavedCharacter.Met`** | They took part in beating one (kept). Seeing it is not enough: the Host would have to say what is on whose screen |
| A boss | **New: `SavedCharacter.Met`** | They got a prize for beating him |

- **Only the Host adds to `Met`:** in `MobBeaten` for everybody in `takingPart`, and in `GivePrize`. Before the character is sent, not after. Both already end with `TellCharacter`, and `Met` goes along in the character. So there is **no new message.**
- A Mob that left only coins counts too.
- **`BossPrize` gets the number of its boss,** `Boss`, and there is one list of all prizes, `BossPrize.All` (today `Hush.Prize` and `Uncle.Prize`). It does not say today whose it is, so `GivePrize` could not know whom to add. A new boss is one more in that list, and `Sources.Of` names no boss by hand. A test holds that no two have the same number.
- It is saved with the character, and never taken back: when two copies meet, the result has what either knew, as with the spare flames. So it belongs in `SavedCharacter.Learn`, not in `TakeOver`.
- **In `MobBeaten` only after `WindUp`:** a Loose End that winds itself up is not beaten yet.
- An older character has met no Mob, and those bosses of whom something is in `Gifts.Given` **or lies on an open card** (`Gifts.Cards`): whoever has won and not chosen yet has no weapon in `Given`. **The Reel does not count:** a memory lamp gives it too.
- A number that this game does not know is kept and passed over. A new Mob must not make a character unreadable.

### 3. What is counted and what is named

**You see the name of what you know. The rest is one number at the bottom:** *And 2 things you do not know yet.* It counts different things, not lines.

| Named, always | Named only if you know it, else counted |
|---|---|
| What you can make **from a thing you have held.** The crafting page shows these recipes already | A Mob, a boss |
| Trees, plants, heaps, pots, chests, the ground (kept): they are no secret, and you walk past them | What a recipe makes, or that a thing can be made, if you have held none of its materials |

**What Crumb would swap for it is neither (kept):** what you do not know there is left out and not counted. Otherwise a card would say "And 31 things", and the swap page counts them itself.

### 4. The card

**At the top** its name and how many you have:

- `for.bag`: in the bag, all places together.
- `for.chest`: in all chests within 16 Blocks of you, together (kept). Those are the chests you may craft from (`WorldObjects.ChestsNear`). Chests have no names yet, so a line for each would say nothing. **Not on the card:** found chests, and chests "not for crafting". `ChestsNear` gives both, so they are left out here: the marked ones as `Crafting` does it, the found ones by `IsOfTheWorld`.
- `for.have`: the sum of both. Without a chest only this line stands there.
- What is worn is not counted.

**Then four rows, always in this order.** A row without an answer stays and says "nothing" or "nobody".

| Row | What stands there | Order |
|---|---|---|
| **You make from it** | What every recipe makes that needs it. For the recipe that makes a weapon stronger: `for.stronger` | As in `Recipe.All`, each thing once |
| **You can swap it for** | Every known material that 2H would give for it: another kind, the same stage or lower | Higher stage first, then by number |
| **Somebody wants it** | What `Prices` says that Crumb pays for one. A Claim ticket: the stall takes it, `for.stall_takes` (`WhatFor.StallTakes`). Nothing: "nobody" | |
| **It comes from** | [Section 5](#5-where-a-thing-comes-from) | As there |

- **"It wakes" is left out in step 2.** Only Great-Uncle Gulp is woken by things, and he takes nearly every material and Block: the line would stand on about 80 cards and give his secret away. The row comes with the first thing that wakes one certain boss.
- **The price** is that of the very thing you chose: a Stray Hand of stage 2 brings 16. For a card you reached by a name it is the price of a new one. A favourite mark changes nothing here.
- **The rules give every name.** The screen shows as many as fit, then *and 4 more*; choosing that shows all (kept).
- **Choose the name of a thing, and its card opens,** also if you have never held it. The same rules hold for it. The name of a Mob opens nothing: the notebook comes later (kept).
- **If no row names anything,** Crumb says `crumb.for_nothing` over the card. What is only counted is not named.
- Crumb does not read the card aloud in step 2 (kept): the drawing has it as an extra, and there are no lines for it.

### 5. Where a thing comes from

One function, `Sources.Of(kind)`, reads the tables that are there. **Nothing is written by hand but what is marked "own line"**, because no table has it. So a new Mob or recipe is on the cards by itself.

In this order, the surest first:

| # | From | Read in | Text |
|---:|---|---|---|
| 1 | Crumb or Peg sells it | `Prices` | `for.crumb_sells`, `for.peg_sells` |
| 1b | The stall of the Night sells it, for tickets | `Stall.Stock` | `for.stall` |
| 1c | **Own lines:** the Claim ticket, for pairs of twins. The bun, warm or cold, which Crumb gives you for Peg | | `for.pairs`, `for.quest_bun` |
| 2 | You make it | `Recipe.All`: what makes it, with the station | `for.made` |
| 3 | A tree, a heap, an old bed | `Gather.All`, also what falls at its foot | the name, `object.*` |
| 4 | It lies or grows there | `Gather.All`, where the object is the thing itself: flat stone, lampcap, glowbud, cactus, frost mint, saltwort, Street Lamp | `for.wild` |
| 5 | The ground | `BlockType`: natural Blocks that give it. A Block that is not natural counts only if nothing else gives the thing (cut sandstone) | `for.dig`, once |
| 6 | A Mob, often | `MobDrops.LinesOf`, which has the chances (`Mob` has not), and `GulpInside`: 1 in 3 or better | `for.often` |
| 7 | A boss | `BossPrize`: material, weapons, first and remembered. **Own line:** `Uncle.Swallows` | `for.beaten` |
| 8 | Pots | `Finds.PotRows` up to `Finds.LastStep`, **and only with a weight above 0 in a column that a place of this game has:** `Finds.Roofline`, `UnderStreets` and those in `Lands`. The special shots in the same way | `for.pots` |
| 9 | Chests | `Finds.ChestRows` up to `Finds.LastStep`, materials and special things of all places, brass bars, special shots. **Own line:** Grumpy Box and Low Note, whose chests only the World's Plan knows | `for.chests` |
| 10 | A Mob, with luck | The same as 6, but rarer than 1 in 3 | `for.rare` |
| 11 | You had it from the start | `Bag.ToStartWith`, what is worn too. The Snipper hammer needs no line: since 2C it is made together with the axe | `for.start` |

- **A Mob stands there once for each thing,** with its best chance. Within a row: by the Mob's number.
- **Own line:** the acorns of the Hill Ram (`OwnOak`), often. The Other Boot of a Cross Boot, with luck (`MobDrops.CalmedBoot`): it comes once in a Night. And the Thigh Bone of Nobody's Tracks, with luck: `LinesOf` leaves it out, because only the third of a pack rolls it (`AddPackReward`). It lies in chests too, so no test for "at least one source" would miss it.
- **Later tickets add their lines:** [2J (`#99`)](ticket-peg.md#11-new-items) what Peg sells and the bun, [2K (`#95`)](ticket-paint.md#5-the-pot-and-the-tools) brush, roller and scraper, [2R (`#98`)](ticket-night-of-lost-things.md) Claim ticket and stall stock, [2T (`#96`)](ticket-postman.md) Lost Postman drops.
- **No birch:** birch is cut from `#81` ([lands-table.md](lands-table.md#what-grows-in-the-whitewood-and-the-singing-dunes-exactly)), so Timber lists only Meadow tree, fir and palm.
- **Left out on purpose (kept):** what falls out of a lost pot in a Gulp or a Loose End, the glass of a Summer Beetle's case, what you take back after building it, and that Crumb swaps for it.
- **Chests and pots name no land (kept).** The Mob beside it says more, and a land you have not seen would be a secret again.
- **A test holds that every Item has at least one source.** Whoever adds an Item and forgets where it comes from hears it there. *(Temporary allowlist until their source slices merge: `PaintPot` 139 and `Brush`/`PaintRoller`/`Scraper` 140–142 wait for `#95` s4; remove them when it lands.)*

## Exact rules: "What now?"

### 6. What Crumb tells

**One line for the whole World:** the first in this table that is not done. Everybody hears the same one, also a friend who has just come.

| # | Line | It is done when | Needs |
|---:|---|---|---|
| 1 | `Room` | Crumb lives in a room (`SavedWorld.Rooms.HomeOf(ResidentKind.Crumb)`). Peg alone is not enough | |
| 2 | `Forge` | A Forge 2 stands anywhere in this World | |
| 3 | `OldHush` | `WorldBosses.WasBeaten(Hush.Number)` | The Belfry is in this World |
| 4 | `RingingWood` | Somebody has been there | The place is in this World |
| 5 | `Sandglass` | Somebody has been there | The place is in this World |
| 6 | `CaveUnderSnow` or `CaveUnderSand`: [the first two hours, slice 1](ticket-first-two-hours.md) | Somebody has been there | The Great Cave is in this World |
| – | `AllTold` | Never. It comes when all others are done | |

- **It looks at what is so now.** If somebody takes the only Forge 2 away, Crumb speaks of brass again. Nothing has to be remembered for lines 1 to 3.
- **"Somebody has been there" (kept):** a player who stands, not a Ghost, was inside the place's area once, also long before Crumb spoke of it. These two have no fight before step 3, so finding them is all there is to do. It is saved with the World: `SavedWorld.Been`.
- **Never send anybody after what is not there.** A line or a rumour whose place this World lacks is passed over. All six places (Belfry, green, wood, hill, crooked house, Great Cave) are given from outside, and may be missing. An older World has no Uncle.
- The two areas to be found: the Ringing Wood's ground beside the frozen fall, 40 × 16, and Old Sandglass's ground in the Dunes, 50 × 20 ([where they lie](ticket-lands-places.md)).
- **The later lines of the sheet are not in the table.** Each comes with its boss. When step 3 is built, lines 4 and 5 go.
- **A Workbench changes nothing.** The crafting page says already that a door, a table and a chair need one.

**Rumours: what lies beside the way**

| Rumour | It is told while |
|---|---|
| `GreatUncleGulp` | His green is in this World, a Forge 2 stands, and he was never beaten here |
| `NobodyHome` | **Trial (Producer, 2026-12-29):** the crooked house is in this World, its chimney has smoked once (from 3 minutes before the first Dim on, and then at any hour), and Nobody Home was never beaten here. After Great-Uncle Gulp's |
| All others | Come with their fights. **Never tell of a fight that is not built** |
| Night of Lost Things | Dot tells it, from step 4a on |

### 7. In which order Crumb speaks

One conversation is from opening Crumb's list to closing it. The player's own PC keeps the place in it; nobody else hears it, and it is not saved.

1. The hint.
2. Asked again: the plain words.
3. Asked again, only for `OldHush`, if this PC has heard of 3 lost fights with him since it came into the World: `now.old_hush.help`. Every PC hears `BossLost` already.
4. Asked again: each open rumour, one at a time.
5. Asked again: from 1.

- **A new conversation begins with the hint.**
- If the line changes in the middle of one, the next answer is the new hint.
- **What comes next:** the first of today's answers that stands after the one heard last, in the order above. If there is none, the hint.

**Every answer says which one it is, and how many there are.** `CrumbTalk` gives three things: the key, `Number` from 1, and `Count`. The screen draws a small ring for each and fills the one you hear. Otherwise nobody would know that asking again brings something else.

- **`Count` is 2,** the hint and the plain words, and 1 more for the help, if it is due, and 1 for each open rumour. So it is never below 2, and in step 2 never above 5.
- **`Number` is the place in the order of that moment,** without those that are not there: without the help the first rumour is number 3.
- Both are worked out when you ask, and stay as they are until you ask again, also if a rumour ends meanwhile.
- Before the first question `Number` is 0, and `Count` says what there is now.
- **"The clock is stopped. We are starting it."** The tips say that Crumb tells this to somebody new. It is `place.first`, and everybody reads it already when they first stand in a World. So Crumb does not repeat it (kept).
- **The switch that turns signposts and tips off** does not touch this (kept): whoever asks wants an answer. It is for the letters, which come with the letter box.

### 8. Who decides, and the one message

The Guests do not know enough: a Forge 2 may stand in a Chunk they never got. So the Host works out the line and the rumours and says them.

- **`Advice` = 137, a message from the Host to everybody** (confirmed free of conflicts in [numbers.md](../agents/numbers.md)): one byte for the line, one byte for how many rumours, and one for each. To whoever comes in, and to all when something of it changes. The Host looks once a second (kept); that is soon enough, and cheap.
- **No request.** Asking changes nothing.
- The numbers of `AdviceLine` and `Rumour` are sent and `AdviceLine` is saved too: never change one, add new ones at the end. **The order in which Crumb tells them is the table's, not the numbers'.**
- `Messages.Version` goes up once: the Producer gives the number at the merge (next free `66` in [numbers.md](../agents/numbers.md)).

### 9. Opening and closing

- **The list opens as the shop does:** you stand, do not heal, are within 3 Blocks of Crumb, middle to middle, and Crumb is awake and stands still. The PC looks for itself, in `WorldGuest.Residents`: `Act` is none of `Stopped`, `Fallen`, `ReturnPending` and `RestorePending`, and there is no `Next` step.
- **Exactly while it would open, the help line says so:** `help.talk`. While it is open, `help.choose` and `help.close` stand there.
- **The list, the answer and the card close** when you close them, when you are more than 5 Blocks away, when a hit takes health from you, when you fall, **when Crumb falls, and when a boss wakes and Crumb is put home** ([2G](ticket-crumb.md#a-home-for-one)). Both every PC knows from the Resident message of 2G. The second has a one-off mark of its own there, **sent home** ([slice 2G-5](ticket-crumb.md#a-home-for-one)). **Never guess it from the feet:** after a late message they jump too, and the list must stay open. Nothing is lost, so nothing is kept and no line says why. Opened again, it is a new conversation.
- **The World goes on,** as in the shop.
- **`Shops.IsBusy` is only for the open shop.** The Host does not know that somebody reads; what it does about it is section 10.
- Only Crumb has these two. Peg has their own.

### 10. Crumb waits for whoever reads

Crumb goes away by themselves only when a room is ready. Without this rule the balloon would close in the middle of a sentence.

**Crumb does not set out while a player is within 3 Blocks, but waits 10 seconds at most.** The Host decides it alone, from where the players are. **No message, and nobody is asked whether they read.**

- **It is only for setting out:** the first step from the place where Crumb waits towards a room. Whoever is on the way goes on, also with a friend beside them. The way from the pocket to the lamp does not wait either, or whoever woke Crumb would hold them up.
- **Who counts:** a player who stands, middle to middle, 3.0 Blocks still counts. A Ghost does not.
- **The 10 seconds** are the Host's clock (`now` in `Tick`), as in 2H. They begin at the first `Tick` in which Crumb would go and somebody is near. They do not begin anew when that player leaves and another comes: in the first `Tick` with nobody near Crumb goes at once.
- **At exactly 10 seconds Crumb goes,** whoever stands there.
- **An open shop comes first and has no limit.** While `Shops.IsBusy`, the 10 seconds do not run; when the last shop closes, they begin from 0.
- **If the room is lost meanwhile,** there is nothing to wait for. A new room begins a new 10 seconds.
- Before the first step the room is looked at again, as 2G says. The door's card says from the beginning that Crumb is coming.
- Falling waits for nobody.
- **One rule for every Resident:** Peg does the same ([2J](ticket-peg.md#3-pegs-room)). Each has their own 10 seconds.

### 11. What is saved

| What | Where |
|---|---|
| `Met`: Mobs and bosses, by their numbers | With the **character** |
| `Been`: which of the two places somebody has found | With the **World** |
| Where you are in a conversation, how many fights were lost, the 10 seconds | Never |

**Both come into the file in slice 2, under one new version of `SaveFile`,** also `Been`, which only slice 4 fills: two formats must never have the same version. The Producer gives the number at the merge. One file of the old version stays in `SavesTests`. An older World: nobody has been anywhere.

### 12. Every line of text

All stand in [the words of step 2](words-step-2.md#what-is-this-for).

| Where | Keys |
|---|---|
| Help line | `help.talk`, `help.choose`, `help.close`: new |
| The list | `ask.what_for`, `ask.what_now` |
| Choosing | `for.choose` |
| Top of the card | `for.have`, `for.bag`, `for.chest` |
| The rows | `for.make`, `for.swap`, `for.wanted`, `for.from`, `for.nothing`, `for.nobody`, `for.more` |
| In a row | `for.crumb_pays`, `for.crumb_pays.one`, `for.stronger`, `for.crumb_sells`, `for.made` with `station.*`, `for.wild`, `for.dig`, `for.often`, `for.beaten`, `for.pots`, `for.chests`, `for.rare`, `for.start` |
| At the bottom | `for.unknown`, `for.unknown.one` |
| Crumb, if nothing is named | `crumb.for_nothing` |
| "What now?" | `now.room`, `now.forge_2`, `now.old_hush`, `now.ringing_wood`, `now.sandglass`, `now.all_told`, each with `.plain`; `now.old_hush.help`; `rumour.great_uncle_gulp`, `rumour.nobody_home` |

`for.wakes` waits for its row.

## Slices

Each can be tested, reviewed and merged alone. **The examples are those of `merge/rooms`,** with back walls, hammer and the Mobs of the first lands. Later Mobs and recipes add names: then the example grows, the rule stays.

### Slice 1: where things come from

`Sources.Of(kind)`: a list of sources in the order of section 5, without asking who knows what. No Host, nothing saved.

**The Lead:** slices 1 and 2 both need one list of what each boss gives (`BossPrize.All`) and the bosses' numbers. Whichever is built first brings them, the other uses them.

| Example | Result, in this order |
|---|---|
| Every known `ItemKind` | at least one source, and none twice |
| Scrap | scrap heap · Trundler, often · pots · chests |
| Button | Button Thief, often · Seven Coats, often · chests |
| Lamp oil | Crumb sells it, 4 · Moth Lamp, often · pots |
| Timber | tree · fir · palm · Still Coming, often · Gulp, with luck |
| Brass bar | made at Forge 2 · chests |
| Door | made at the Workbench · Still Coming, often |
| Popper | made at the Workbench · chests. **No pots:** only those of later places have one |
| Lead pipe | Downpipe, often, **once,** though it drops it twice · chests |
| Bouncing Boots | Lucky Gulp, often · chests · Gulp, with luck |
| Jelly | Gulp, often · Frost Gulp, often · Sand Gulp, often · Great-Uncle Gulp · chests |
| Ice | the ground · Frost Gulp, often · Umbrella Bat, often · chests |
| Thigh Bone | chests · Nobody's Tracks, with luck |
| Flower seed · Honey | Gulp, often (40 of 100) · Gulp, with luck (10 of 100) |
| Lamp | made by hand · pots · chests · from the start |
| Rest potion | Crumb sells it, 30. **No chest:** that row is of step 3 |
| Stone | the ground · Gulp, with luck |
| Sand | the ground, **once,** from two kinds of Block · Sand Gulp, often |
| Cut sandstone | the ground |
| Bell bronze · Boat | Old Hush · Great-Uncle Gulp |
| Low Note | chests |
| Acorn | Hill Ram, often |
| Snipper hammer | made at Forge 2 |
| Hammer | from the start |

### Slice 2: whom you have met

`SavedCharacter.Met`, the two places where the Host adds to it, and both parts of the save, `SavedWorld.Been` still empty.

**The Lead:** a split Pantomime Camel counts once, for everybody on the list of rewards. Add `Met` after `LastHalf` has built that list and before `Takes`.

| Before | What happens | Then |
|---|---|---|
| A and B took part, C stood near | a Trundler is beaten | A and B have met it, C has not |
| Four took part, and D has left the World since | it is beaten | the other three have met it |
| A strikes a Loose End to 0 | it winds itself up | A has not met it; when the pot breaks, yes |
| a Helper beat it, and nobody near had moved | only coins | whoever took part has met it |
| A Summer Beetle opens its case | | all who got something have met it |
| Old Hush is beaten | `GivePrize` for A and B | both have met him, before they choose a card |
| B is a Guest | a Mob is beaten | B's PC knows it from the same message that brings the coins |
| A has met the Gulp | saved, opened, taken to another World | still met |
| One copy knows the Gulp, the other the Hill Ram | the two meet | both |
| An old character with the Doorknocker given | open | has met Old Hush, no Mob |
| An old character with the Reel, and Old Hush's two cards still open | open | has met Old Hush |
| An old character who only has the Reel | open | has met nobody |
| A file with Mob number 200 | open, save | no error, and 200 is still in it |
| The Host's own player beats a Mob | | has met it, as a Guest would |
| Somebody gives A a Doorknocker | | A has not met Old Hush |

### Slice 3: the card

`WhatFor.Of(...)`: a thing, the bag, the chests near, `Known` and `Met` go in; the rows and the number at the bottom come out. No Host.

**The Lead:** leave out the chests of the World while they are still a `WorldObject`, before `ChestsNear` makes a `Chest` of them: a `Chest` no longer knows `IsOfTheWorld`.

| Who asks | About | Then |
|---|---|---|
| knows Button, Felt, Scrap, Timber, Paper wing, Frost mint; met the Button Thief | Button | make: Bed · swap: Paper wing, Scrap, Felt · Crumb: 3 · from: Button Thief, often; chests · **1 unknown** (Seven Coats) |
| the same, and met Seven Coats | Button | both named, nothing unknown |
| knows Brass bar, met nobody | Brass bar | make: Hook, Lamp post, Pearl lamp, Snipper axe, Snipper hammer, a stronger weapon, Bell pick, Dinner bell, Lamplighter brow plate, coat, boots, **in this order;** nothing unknown |
| knows only Scrap, met nobody | Scrap | make: 8 names, from Lamp to Rope shot · swap: nothing · Crumb: 2 · from: scrap heap, pots, chests · 1 unknown |
| comes from there by its name, never held one | Rope shot | nothing · nothing · nobody · made at the Workbench, pots, chests |
| has held neither Thread wax nor Scrap | Rope shot | "made" is not named but counted: 1 unknown |
| beat Old Hush | Bell bronze | make: Bell pick · swap: nothing · nobody · Old Hush |
| got it from a friend | Bell bronze | the same, but no name: 1 unknown |
| got it from a friend | Boat | nothing, nothing, nobody, 1 unknown: `crumb.for_nothing` |
| anybody | Scrap pick | nothing, nothing, nobody, from the start |
| has a Stray Hand of stage 1 · made stage 2 | that one | Crumb: 8 · 16 |
| 12 Buttons in place 9, 5 in place 20, 4 in a chest 16 Blocks away | Button | 21: bag 17, chests 4 |
| the same chest "not for crafting", or 17 Blocks away, or a found one | Button | 17, no line for a chest |
| a favourite pile of Buttons | Button | as without the mark |
| Known grows while the card is open | | the card is worked out anew |
| Host and Guest with the same character and the same place | any thing | the same card |

### Slice 4: which line, and saying it

`Advice` on the Host, the message, and what fills `SavedWorld.Been`. The five places are given by the test; if nothing else is said, all are there.

| The World | Line | Rumours |
|---|---|---|
| **A new player:** Crumb is just awake, nothing is built | `Room` | none |
| **One with a Workbench,** still no room | `Room` | none |
| Peg lives in the only room, Crumb at the lamp | `Room` | none |
| Crumb has a room, no Forge 2 | `Forge` | none |
| Crumb's room has lost a wall, and they still live there | `Forge` | none |
| Crumb has a room, a Forge 2 stands in a Chunk that B never got | `OldHush`, on B's PC too | Great-Uncle Gulp |
| Somebody takes that Forge 2 away | `Forge` | none |
| A Forge 2 stands, no room | `Room` | Great-Uncle Gulp |
| **Old Hush is beaten,** room and Forge 2 are there | `RingingWood` | Great-Uncle Gulp |
| Old Hush is beaten, but nobody ever built a room | `Room` | as the Forge 2 says |
| The same as two lines above, and Great-Uncle Gulp was beaten | `RingingWood` | none, also when he can be fed again |
| Old Hush is beaten, and somebody was in the Ringing Wood on the first day | `Sandglass` | |
| A Ghost floats through the Ringing Wood | still `RingingWood` | |
| Both places found, and the Great Cave too or none is there | `AllTold` | |
| Old Hush is beaten in a World without the wood and the hill | `AllTold` | |
| A Forge 2 stands in a World without Great-Uncle Gulp's green | `OldHush` | none |
| Room and Forge 2 are there, in a World without a Belfry | `RingingWood` | Great-Uncle Gulp |
| Found, saved, opened again | still found | |
| C, a new character, joins | the World's line, with the welcome | the World's |
| Nothing changes for a minute | no message | |
| 150 ms and 2% loss, a Forge 2 is put down | every PC has the new line within 2 seconds | |

### Slice 5: the conversation

On the player's own PC: `CrumbTalk`, which gives the next answer with its number and their count, and says when a talk may begin and when it ends. (`sentHome` from `2G-5` `#92` is merged in `WorldHost.Residents.cs`.)

| Line, rumours, lost fights | Asked five times in one conversation |
|---|---|
| `Room`, none | hint, plain, hint, plain, hint |
| `Forge`, none | the same with its own words |
| `OldHush`, Great-Uncle Gulp, 2 lost | hint, plain, rumour, hint, plain |
| `OldHush`, Great-Uncle Gulp, 3 lost | hint, plain, help, rumour, hint |
| `RingingWood`, none, 3 lost | hint, plain, hint, plain, hint: no help |
| `AllTold`, Great-Uncle Gulp | hint, plain, rumour, hint, plain |
| `OldHush`, Great-Uncle Gulp and Nobody Home, 2 lost | hint, plain, the pond, the house, hint |

| What happens | Then |
|---|---|
| After the hint you close the list and open it again | the hint once more |
| After the hint for `Room` Crumb moves in | the next answer is the hint for `Forge` |
| A asks twice, B asks for the first time | B hears the hint |
| The rumour ends just before it is told | it is passed over |
| You come into the World after 3 lost fights | no help before 3 more: this PC has heard of none |

**Number and count**

| Line, rumours, lost fights | Before asking, then asked five times |
|---|---|
| `Room`, none | 0 of 2 · 1 of 2 · 2 of 2 · 1 of 2 · 2 of 2 · 1 of 2 |
| `OldHush`, Great-Uncle Gulp, 2 lost | 0 of 3 · 1 of 3 · 2 of 3 · 3 of 3, the rumour · 1 of 3 · 2 of 3 |
| `OldHush`, Great-Uncle Gulp, 3 lost | 0 of 4 · 1 of 4 · 2 of 4 · 3 of 4, the help · 4 of 4, the rumour · 1 of 4 |
| `RingingWood`, none, 3 lost | as `Room`: no help, so 2 |

| What happens | Then |
|---|---|
| The rumour ends while you read the plain words, 2 of 3 | still 2 of 3; the next answer is the hint, 1 of 2 |
| A rumour opens while you read the hint, 1 of 2 | still 1 of 2; then the plain words, 2 of 3; then the rumour, 3 of 3 |
| The third fight is lost while you hear the rumour, 3 of 3 | then the hint, 1 of 4 |
| The line changes while you hear 2 of 3 | the new hint, 1 of what there is now |

**Beginning and ending.** Crumb is awake and stands still, if nothing else is said.

| You | May it begin? (`help.talk` is there) |
|---|---|
| stand 3.0 Blocks away · 3.1 | yes · no |
| heal · are a Ghost | no · no |
| Crumb still sleeps · walks · has fallen | no · no · no |

| The balloon or the card is open | Then |
|---|---|
| you are 5.0 Blocks away · 5.1 | open · closed |
| a hit takes health from you · Armour stops all of it | closed · open |
| you fall | closed |
| **Crumb falls,** A and B both read | closed for both, on the Guest's PC too |
| A boss wakes, and Crumb, who stood in his place, is put home 2 Blocks away; A and B read | closed for both, on the Guest's PC too |
| A message comes 0.5 s late, and Crumb's feet jump, but stay within 5 Blocks; no boss woke | open |
| B joins after Crumb was put home | B gets no sent-home event; a talk may begin as always |
| Crumb falls after A heard the plain words; A asks again after the next Bright | the hint, 1 |
| A is hit, B reads too | A's is closed, B's is open |

### Slice 6: Crumb waits

The rule of section 10, on the Host. A test says where Crumb and the players are and that a room is ready; then once with the Resident of 2G, who asks before setting out.

| At second 100 Crumb would go, and | Then |
|---|---|
| nobody is near | goes at 100 |
| A stands 3.0 Blocks away · 3.1 | waits · goes at 100 |
| A stays | still there at 109.9, goes at 110 |
| A leaves at 104 | goes at 104 |
| A stays until 106, B is there from 105 on and stays | goes at 110, not at 115 |
| only a Ghost is near | goes at 100 |
| A's shop is open until 130, and A stays | still there at 139.9, goes at 140 |
| A and B shop, A closes at 120, B at 130, both stay | goes at 140 |
| A reads from 100 on and opens the shop from 105 to 120 | goes at 130 |
| the room loses a wall at 105, another is ready at 107, A stays | goes at 117 |
| Crumb falls at 105 | fallen at 105 |
| Crumb is on the way, and A walks beside them | no stop |
| Crumb has just been woken, and A stands beside them | sets out for the lamp at once |
| the World is closed at 105 and opened again, A is near | 10 seconds from the first `Tick` in which Crumb would go |
| B is a Guest and reads, 150 ms and 2% loss | the same as for the Host's own player, and no message more than without B |

### Mistakes to plant

The rest of this ticket has no such list yet. These belong to what was added on 2026-12-25; a test must notice each.

| Slice | Mistake | Noticed by |
|---|---|---|
| 5 | `Count` leaves out the help | 3 lost fights: 4 |
| 5 | `Number` counts on and does not begin again | the fourth answer of three |
| 5 | `Count` changes while you read | the rumour ends at 2 of 3 |
| 5 | `help.talk` does not look whether Crumb walks | the table of beginning |
| 5 | Crumb's fall closes nothing | A and B both read |
| 6 | No limit of 10 seconds | A stays |
| 6 | The 10 seconds begin anew with each player | B comes at 105 |
| 6 | Below 3 in place of up to 3 | 3.0 Blocks |
| 6 | A Ghost counts | only a Ghost is near |
| 6 | The seconds run while the shop is open | open until 130 |
| 6 | It holds up a Crumb who is already on the way | A walks beside them |

## Not in this ticket

The letter box and Dot's notice board · the notebook · asking about any thing from any list (step 5a) · "It wakes" · lines and rumours of later bosses, which come with them · the screen itself.

## Where the sheets did not agree

| About | They say | Here |
|---|---|---|
| "It wakes" | The first drawing: always there. The newer one: left out until its rules are built | Left out |
| When a rumour is told | The tips: once, then it hangs on the notice board | There is no board yet, so Crumb tells it each time you ask that far |
| `crumb.for_nothing` | *"No idea. But I'd buy it."* But Crumb buys nothing of which all rows are empty | *"No idea. But I'd keep it."* |

## For the Producer

- **2H (`ShopVersion` 14) and 3C.2 (`TrapVersion` 15) are already merged.** Slice 2 appends `Met` (character) and `Been` (World) under the next free `SaveFile.Version` assigned at merge (next free **`18`** in [numbers.md](../agents/numbers.md), after `16` `#98` `2R` and `17` `#99` `2J`; `Saves.KnownKinds` stays `5`).
- **`Advice = 137`** fits cleanly in [numbers.md](../agents/numbers.md); `Messages.Version` bumps by 1 at merge (next free **`66`**).
