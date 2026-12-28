# Ticket 2H: Crumb's shop

Written 2026-12-25 by the Writer (AI), for the Game Designer. **Read by the Producer, who answered the open questions; mended after the UI/UX Designer had drawn it. QA has not finished with it, and nothing of it was played.** Part of [step 2](step-2.md). Rules only: engine-free, tests first, nothing runs in Unity yet.

**It begins where Crumb is there and somebody walks up to them.** Finding, waking and the way home are ticket 2G. "What is this for?" and "What now?" are 2I, Peg's shop and the bun are 2J.

**Sources:** [who sells what](crafting-and-home.md#who-sells-what-steps-2-to-4) and "Crumb's counter, step 2" below it; [the words](words-step-2.md#the-shop); the drawing "Crumb's shop, as step 2 has it" in `screens-two.md` on `docs/screens-step-2` (c1e2abf9). The drawing follows this ticket since dd7f4f98. The code was read on `next-playtest`, 51a58613.

**`tools/balance.json` has no prices.** It holds fights only. All prices stand in `crafting-and-home.md` and, exactly, here.

**(W)** marks what I decided because the sheets say nothing or disagree. The Producer has said yes to those of the rules 1 to 5.

**Needs:** 2B (built: coins, bag, clock, visits). Slices 1 to 4 need nothing of 2G: a test says where the Resident stands. Slice 5 joins the two.

## What you can do afterwards

Walk up to Crumb and open the shop. Buy lamp oil and Rest potions. Sell one thing or a whole pile. Give 3 of one material for 1 of another. Take back what you sold, until a minute after the shop closes. Two friends can do all this at the same moment.

## Exact rules

### 1. What Crumb sells

| Thing | Coins | Limit | Now? |
|---|---:|---|---|
| Lamp oil, 1 | 4 | none | yes |
| Rest potion, 1 | 30 | 5 for each character, World and day | yes |
| Rope shots, 10 | 15 | none | The row comes with version 2 of the Springbow. Until then it is not there |
| Seeds, bait, dish of the day | – | – | Step 4: [slice 6](#slice-6-the-dish-of-the-day-step-4-do-not-build-now) |

- **A day** is `WorldClock.Day` of this World. It begins with the Bright, so new potions come with the Bright.
- The five are counted for the character, not for the connection. Leaving and coming back gives no new ones.
- **One request buys one.** Holding the button asks again, each time after the last answer (W). **A held button never goes on to another row,** in any tab: when the row or the pile is gone, nothing more happens until you let go.
- **Lamp oil is sold now (W).** Q9 in `step-2.md` says that only the Rest potion comes; the price table, the drawing and the words have the oil too. It exists and is needed for lamps.

### 2. What Crumb pays

One table, `Prices`, says for every `ItemKind` what Crumb pays for one, and if nothing, why. The sheet's rule comes first, then what I had to add.

**M** is one Mob's worth: 4, 6 and 9 coins in stages 1, 2 and 3.

| What | Pays for one | In coins, stage 1 / 2 / 3 |
|---|---|---|
| A Mob's or a found material | Half an M, rounded up | 2 / 3 / 5 |
| Ore, bars and plants | A third of an M, rounded up | 2 / 2 / 3 |
| Timber (W) | 1 | A tree gives a whole trunk for one cut |
| Ground | Nothing | |
| A weapon without a recipe. **72 stays until somebody has played it:** it stands in this one table, so it is easy to change | A fifth of 60 M | 48 / 72 / 108 |
| Something worn, without a recipe (W) | 3 M | 12 / 18 / 27 |
| Rest potion | A fifth of 30 | 6 |
| **Whatever has a recipe (W)**, but for candle wax and brass bars, which are materials | Half of what Crumb would pay for all that went into it, rounded down. Never more than a fifth of its price, if it has one: **a fifth is always rounded up** (Door 12: 3, Bed 60: 12) | see below |

**Why the last row:** a fifth of a weapon's price is 48 coins. A Stray Hand takes 8 Scrap, which bring 16. So everybody would forge Stray Hands and sell them. **Making something never earns more than selling what it is made of.** A test holds that for every recipe.

**The whole table, as a test can copy it.** Whoever adds an Item adds its line; a test fails for an Item without one.

| Coins | Items |
|---:|---|
| **108** | ReturnedPost, OtherBoot |
| **72** | StreetLamp, LowNote, GrumpyBox, PorchLight, ButtonMice, SnowRoller |
| **40** | LamplighterCage |
| **25** | LamplighterCoat, LamplighterBoots |
| **18** | SecondKnot, SpareFuse, OneMoreCoat, HoldYourBreath, BucketAndSpade, ShoppingList |
| **17** | WalkingKettle |
| **14** | Springbow |
| **15** | Forge3 (half of its Forge 2 and ten brass bars) |
| **13** | SnipperAxe |
| **12** | FeltSoles, BouncingBoots, TurnipGrin, DirtyFingernails, RoundEyes, Bed, DinnerBell |
| **11** | Forge2 |
| **9** | PocketCandle, NineSkips |
| **8** | StrayHand |
| **7** | PearlLamp |
| **6** | Chest, RestPotion |
| **5** | Workbench, PracticeDummy, LampPost, Stamp, MapLetter |
| **4** | Table, BellPick |
| **3** | SnipperIron, LeadPipe, SiltPearl, PaperWing, Button, ThreadWax, Fur, WhiteHide, Claw, SummerGem, Bandage, ColdIronOre, FrostMint, Saltwort, Door, PaintPot (every colour), ColdIronBar |
| **2** | FlatStone, CandleWax, BedSpring, LampOil, Scrap, Felt, Jelly, FlowerSeed, Honey, MossWool, RootHorn, PatchCloth, TurnipLantern, Velvet, Acorn, DandelionDown, Lampcap, Glowbud, BrassOre, BrassBar, FirCone, Cactus, Chair, PaperLantern |
| **1** | Timber, Lamp |

**On branches that are not merged yet,** by the same rules. Whoever merges second adds the lines (`HardHead`, `ThumbSkates` and `ParasolHat` went out of "Something worn, without a recipe" to the recipe rule with #91):

| Coins | Items |
|---:|---|
| **72** | Icicle, ThighBone |
| **12** | ParasolHat |
| **8** | ShadeLamp, BrewingShelf |
| **7** | HardHead, ThumbSkates |
| **3** | Bone, LongBone, StripedSkin, ConeLamp |
| `Boss` | BellPull, UnderGlass |

**What Crumb does not take,** in this order: the first that is true is the reason.

| Reason | Which | Words |
|---|---|---|
| `Favourite` | That place is marked | `refuse.favourite` |
| `Quest` | Things of a Quest: from 2J on the bun, warm or cold | `refuse.sell_quest` |
| `Boss` | BellBronze, Doorknocker, SleepyBells, PondOnAStick, StayThere, TenDrops, LittleUncle, SoftLanding, Boat, AppleTree, Reel. **Not Jelly:** ordinary Gulps drop it too | `refuse.sell_boss` |
| `Ground` | Stone, Rubble, Silt, HardStone, MeadowSoil, Snow, FrozenSoil, Ice, Sand, Sandstone, CutSandstone | `refuse.sell_ground` |
| `TooLittle` (W) | ScrapPick, Axe, every hammer, Brush, PaintRoller, Scraper, and what comes to less than one coin: Platform, Glass, Brick, Hook, RopeShot, Popper, the four back walls | `refuse.sell_little`, new |

- **Every hammer pays nothing, also the Snipper hammer.** Ticket 2C gives a hammer to a character who has none when their file is opened. If hammers could be sold, everybody could sell one, leave, come back and sell the next.
- **A weapon made stronger** pays half of what the step cost on top: 8 coins for stage 2 (8 brass bars). A found one pays by its own stage. No other stage can be reached in step 2; for a higher one a test must ask for a line here (W).
- A Tuning, a colour and joined parts change nothing (W). None can be bought before step 4.
- **What is worn cannot be sold.** It is not in a place of the bag. Take it off first.

### 3. Selling and taking back

- **Sell one or the whole pile.** The request names the place, the Thing seen there and how many. The Host takes only 1 or all of that place. The drawing also has "half" on a held X: **not in step 2 (W)**, because the price sheet says one or all.
- Thing and coins change in one step on the Host.
- **Whoever has nearly the most coins there can be** gets only what still fits, and the row in "Just sold" says that, not the price. So taking back never costs more than the sale brought.
- **"Just sold" is a list of rows.** A row is a Thing, how many, what Crumb paid for all of it, and a number that only this list uses. Selling more of the same Thing makes its row larger, up to the largest pile of that Thing; then a new row begins (W). Otherwise twelve single buttons would fill the page.
- **Taking back** takes a whole row for exactly what Crumb paid. It needs the coins, and room for all of it: nothing comes back in part. If only some of it would fit, the screen says `refuse.no_room_all`, and `refuse.bag_full` if nothing would. The player's PC sees which from its own bag; the Host's answer is `NoRoom` for both. Try it with a copy: `bag.Copy().Add(row).IsNothing`. `HasRoomFor` asks only whether **one** would fit. A better tool that comes back goes on by itself, as always in `Bag.Add`.
- It comes back as it was, with stage, Tuning, colour and parts. A favourite mark cannot have been there.
- At most 40 rows. When a 41st is needed, the oldest goes for good (W).
- **It is one character's own list.** No friend sees it or can buy from it.
- What was **bought** cannot be given back. It can be sold, for less.
- A swap is in no list and is final.

### 4. The swap

- **Give 3 of one material, get 1 of another.** All three from the one place that was chosen: 2 in one place and 2 in another are not enough.
- **What counts:** Items of `ItemGroup.Material` that are no boss's piece and nothing of a Quest. Timber, stone, glass and bricks are Blocks and do not count (W).
- What you get has the same stage or a lower one, and is another kind. **You must have held it once** ([slice 3](#slice-3-the-swap)).
- No coins.
- The three are taken first. So with exactly 3 in a full bag the freed place takes the new one. If there is still no room, nothing changes.
- A favourite place gives nothing.
- **Held, a swap waits half a second before it repeats,** because it is final.

### 5. Opening, and why it closes

**Opening (W for the numbers):** the player stands, does not heal, and is within 3 Blocks of the Resident, middle to middle. The Resident is awake and stands. It works at the first lamp as well as in a room.

**The World goes on.** Nobody is safer in a shop, and the clock runs.

| What happens | The shop | "Just sold" |
|---|---|---|
| You close it: Back, or another page | closes | kept for 60 seconds |
| A hit takes health from you | closes | kept for 60 seconds |
| A hit takes health from the Resident, or the Resident falls | closes for everybody | kept for 60 seconds, for each |
| A boss wakes and the Resident is put home, out of his place ([2G](ticket-crumb.md#a-home-for-one)) | closes for everybody | kept for 60 seconds, for each |
| You fall | closes | kept for 60 seconds |
| You are more than 5 Blocks away: on foot, pushed or pulled (W) | closes | kept for 60 seconds |
| Your connection breaks, you leave, or the World closes | closes | **gone at once** (W) |

- **A hit is what takes health,** after Armour. One that takes nothing closes nothing. `GiveHealth`, a push and a fall without damage are no hits.
- **The 60 seconds** are the Host's clock (`now` in `Tick`), not the World's, which runs faster while all lie in bed. They begin when the shop closes. A hit while it is shut does not lengthen them.
- **Why also after your own choice:** one slip on Back must not make every sale final. And whoever has a full bag can shut the shop, throw something away and come back.
- **Opening again in time** shows the same list and ends the wait. When it closes again, a new 60 seconds begin.
- After 60.0 seconds the list is gone. At exactly 60 it is still there.
- What was bought, sold or swapped before stays so, whatever closes the shop.

**Crumb does not walk away from a customer (W).** While somebody's shop with Crumb is open, Crumb stands still and does not set out for a new room. 2G asks `Shops.IsBusy(resident)` before each walk. **If Crumb falls, every shop with Crumb closes, also without a hit that hurts.** Crumb is back at the next Bright, and that may be one second later: the lists stay their full 60 seconds, whatever the World's clock does.

### 6. Two at the counter

- Everybody has their own shop, list, coins and five potions. Nothing is shared, so nobody waits and nobody can buy something away from a friend.
- The Host answers one request after the other, in the order they arrive.
- A hit on one player closes only that player's shop. A hit on Crumb closes all.

### 7. Who decides

**The Host decides everything,** also for its own player, who asks in the same way. A Guest's PC shows, asks, and changes nothing before the answer. It reads prices and reasons from the same `Prices`, so a pale row needs no question.

| A Guest asks | With | The Host looks, in this order |
|---|---|---|
| Open | the Resident | too far, nobody there or asleep: `TooFar`. Healing: `NotYet` |
| Buy | the whole `Thing` (a pot will have a colour) | shop shut · the Resident of the open shop sells it now · sold out today · coins · room |
| Sell | place, Thing, how many | shop shut · the Thing is still there and there are so many · Crumb takes it |
| Swap | place, Thing, wanted `ItemKind` | shop shut · the Thing is still there · both may be swapped · 3 are there · room |
| Take back | the row's number, and how many are in it | shop shut · **in their own list** the row is there and as large as they saw, else `Changed` · coins · room |
| Close | nothing | always works, like letting go of a thread |

- **All six are one request, `Shop` = 57,** with a byte for which of the six it is. The numbers of that byte are sent: never change one.
- **Read that byte before the Host asks `IsFree` and `MayBeAskedFallen`** (`WorldHost.Decide`). Today both know only the kind of message. **Close** is free and works for whoever has fallen, like letting go of a thread. The other five cost a press and get `TooFast` from the fallen.
- **It is a request** as in `Messages.WriteRequest`: with stay and number, answered once. Buying twice because a message was slow cannot happen.
- **A fallen player** may only close. The Host's usual answer to the others is `TooFast`, and that stays.
- **Answers:** `Refusal.TooFar`, `NotYet`, `Changed`, `NoRoom` and `CannotBePlaced` are there; do not use the last one here. New: `ShopShut`, `TooFewCoins`, `SoldOut`, `NotForSale`, with the next four free numbers when it is built. `NotForSale` is also the answer to a wrong count when selling and to a swap that cannot be: only a broken or changed game asks that. **A row that is gone, has another size or belongs to somebody else is `Changed`,** with a fresh `Counter`: a slow connection can bring that about. The reason in words comes from `Prices` on the player's own PC.
- **The Host tells that player only:** `Counter` = **135**. It says whether the shop is open, with whom, why it closed, how many potions they bought today, all rows, and while it is shut **how much is left of the 60 seconds.** How much is left, not a time of day: so the PC only counts down. It is sent when the shop opens or closes, after a sale, a purchase or a take-back, when a new day begins while it is open, and after a refused request with `Shop`, because their picture may be old. **That time passes sends nothing:** the PC counts down by itself.
- `Messages.Version` goes up in slice 2, and the Producer gives the number at the merge. **Slice 2 has the whole shape already:** all six numbers of `Shop` with what they carry, and a `Counter` with rows and the seconds left. Until their slice is built, Swap and Take back are answered `NotForSale`, and `Counter` has no rows. If a later slice must change the shape after all, it raises the version again.
- After every change of coins the Host sends the whole character (`TellCharacter`), so that coins and things arrive in one piece. `Counter` goes before `Done`.
- **After a sale call `TakeOwed` first, then `TellCharacter` once.** Otherwise `TellBag` finds room for something owed afterwards, and the character is sent twice. So a place that a sale has freed may be filled at once with something that was owed. Then taking back may find no room. That is right.
- **Never put something bought or swapped into `Owed`.** No room means no.
- A thief who holds coins of theirs: those coins cannot be spent.

### 8. What is saved

| What | Where |
|---|---|
| Coins and bag | As today, with the character |
| How many Rest potions on which day | In the **World**, for each character: `SavedWorld.Shop`. Only the last day of each counts |
| Which kinds they have held once | With the **character**: `SavedCharacter.Known` |
| Open shops, "Just sold", the 60 seconds | **Never.** After a crash or a closed World every sale is final |

- **Both parts come into the file in slice 2, under one new version of `SaveFile`,** also `Known`, which only slice 3 asks. Two formats must never have the same version. The Producer gives the number at the merge. One file of the old version stays in `SavesTests`.
- An older World: nobody has bought anything today. An older character: they know what is in the bag, on them, owed to them, and what bosses gave.
- Coins, bag and `SavedWorld.Shop` are saved in the same moment, so no crash gives a potion back without its coins, or the other way round.

### 9. Every line of text

All from [the words of step 2](words-step-2.md#the-shop), where they stand in full.

| Where | Keys |
|---|---|
| Walking up | `crumb.hello_1` to `crumb.hello_4`; without a room also `crumb.no_room` |
| The list | `ask.shop`. The other three come with 2I and 2J |
| All tabs | `shop.buy`, `shop.sell`, `shop.swap`, `shop.coins`, `shop.coins.one` |
| Buy | `shop.price`, `shop.price.one`, `shop.today`, `shop.bought` |
| Sell | `shop.each`, `shop.sell_one`, `shop.sell_all`, `shop.sold` |
| Taking back | `shop.just_sold`, `shop.just_sold.card`; why not: `refuse.coins`, `refuse.bag_full`, **`refuse.no_room_all`** (new) |
| Swap | `swap.give`, `swap.get`, `swap.line`, `swap.final`, `swap.enough`, `swap.enough.one`, `swap.unknown`, `swap.unknown.one` |
| Why not, buying | `refuse.coins`, `refuse.coins.one`, `refuse.sold_out`, `refuse.sold_out.do`, `refuse.bag_full` |
| Why not, selling | `refuse.favourite`, `refuse.sell_quest`, `refuse.sell_boss`, `refuse.sell_ground`, **`refuse.sell_little`** (new), `refuse.sell_nothing` |
| Why not, swapping | `refuse.swap_three`, `refuse.favourite`, `refuse.bag_full` |
| It closed | `refuse.shop_hit`: a hit on you or on Crumb, or you fell. Too far away: no words, you see it |

**New:** `refuse.sell_little`, *This is worth less than a coin.* And `refuse.no_room_all`, *No room for all 12.*

## Slices

Each can be tested, reviewed and merged alone. In all examples there is nothing on the ground, no thief, and nobody is owed anything, unless it says so.

### Slice 1: prices

`Prices`: what Crumb sells and for how much, what Crumb pays, and the reason if nothing. No Host, no message.

| Example | Result |
|---|---|
| Every known `ItemKind` | has a line: coins above 0, or a reason. Never both |
| Button · Felt · Brass ore · Frost mint · Timber | 3 · 2 · 2 · 3 · 1 |
| Stray Hand, stage 1 · made stage 2 | 8 · 16 |
| Street Lamp · Felt Soles · Second Knot | 72 · 12 · 18 |
| Bell bronze · Jelly | `Boss` · 2 |
| A favourite Bell bronze | `Favourite` |
| Stone · Snipper hammer · Hook | `Ground` · `TooLittle` · `TooLittle` |
| Every recipe | what it makes brings no more than what it needs. Lamp: 2 lamps bring 2, 2 Scrap and 1 oil bring 6 |
| Everything Crumb sells | costs more than Crumb pays for it: oil 4 and 2, potion 30 and 6 |
| Every swap that is allowed | brings less than the 3 that were given |
| Everything in a `BossPrize`, but Jelly | is `Boss` |

### Slice 2: open, buy, sell, close, for one player

The visit (`Counter`) on the Host, the requests Open, Buy, Sell and Close, `SavedWorld.Shop` and `SavedCharacter.Known`, both saved, and the whole shape of the messages. A test gives the Resident's place.

**`Known`** is the set of kinds that have ever been in this character's bag. 2I needs it too.

- **The Host adds to it on every way that tells about a bag:** at the start of `TellBag` **and** of `TellCharacter`, both before the line that returns for the Host's own player. Loot does not come through `TellBag`: `Takes` in `WorldHost.Mobs` lays it into the bag and calls `TellCharacter`.
- Also when a character comes in, once `Settle` has given what was owed.
- It is part of the packed character. When only the bag is sent, the Guest's PC adds from that by itself. So there is no message of its own.
- When two copies of a character meet, the result has what either knew, as with the spare flames.

| You have | You do | Then |
|---|---|---|
| 41 coins | buy a Rest potion | 11 coins, 1 potion, 4 left today |
| 29 coins | buy a Rest potion | `TooFewCoins`, all as before |
| 30 coins, no free place, no started pile of potions | buy one | `NoRoom`, 30 coins |
| 30 coins, no free place, a pile of 98 potions | buy one | 0 coins, 99 potions |
| 300 coins | buy 6 potions | 5 potions, 150 coins; the sixth: `SoldOut` |
| 5 bought, World's time 1439 s | the clock goes to 1440 | `Counter` says 0 bought; the next one works |
| 5 bought | leave, come back, the same day | still `SoldOut` |
| 5 bought | save, open the World again | still `SoldOut` |
| 5 bought in this World | go to another World | 5 more there |
| 41 coins, 12 Buttons | sell 1 | 44 coins, 11 Buttons |
| 41 coins, 12 Buttons | sell all | 77 coins, that place is empty |
| 12 Buttons | ask to sell 5, 0 or 13 | `NotForSale`, all as before |
| 12 Buttons in place 9, and Felt lies there when the Host looks | sell | `Changed`, and the bag is sent again |
| Buttons in place 9 and in 10 | sell all of 9 | those in 10 stay |
| a favourite pile | sell | `NotForSale` |
| the shop is not open | buy | `ShopShut` |
| Crumb is 3.0 away · 3.1 away | open | open · `TooFar` |
| the same request twice | | one sale, one answer |
| a Bed spring held once, then thrown away; saved and opened | | still known |
| an old character with Felt in the bag and Scrap owed | open | knows both |
| a file of the version before | open | opens; nobody has bought anything today |
| the bag is full, a Bed spring is owed | sell a whole pile | the Bed spring lies in the bag, is known, and the character is sent **once** |
| 2,147,483,600 coins | sell 72 worth | 47 coins more: the largest number there is. The row says 47, and taking it back costs 47 |

### Slice 3: the swap

The request Swap. It asks `Known`, which is there and saved since slice 2.

| You have | You do | Then |
|---|---|---|
| 12 Buttons, knows Bed spring | swap 4 times | 0 Buttons, 4 Bed springs. A fifth: `Changed` |
| 2 Buttons | swap | `NotForSale` |
| 2 Buttons in one place, 2 in another | swap | `NotForSale` |
| 3 Buttons, never held a Bed spring | swap for one | `NotForSale`; the screen counts it in `swap.unknown` |
| 3 Felt (stage 1), knows Button (stage 2) | swap for a Button | `NotForSale` |
| 3 Buttons | swap for a Button | `NotForSale` |
| 3 Bell bronze | swap | `NotForSale` |
| 3 Buttons, everything else full, no Bed springs | swap for a Bed spring | works: it lies where the Buttons were |
| 4 Buttons, everything else full, no Bed springs | swap | `NoRoom`, still 4 Buttons |
| 4 Buttons, everything else full, 10 Bed springs | swap | 1 Button, 11 Bed springs |
| any swap | look at the coins and at "Just sold" | nothing changed |
| **the Host's own player** gets their first Felt from a Trundler | sell it, close, open again, swap 3 Scrap for Felt | works |
| **a Guest** the same | the same | works, and their PC showed Felt among what they may choose |

### Slice 4: taking back, hits, and two players

"Just sold", the 60 seconds, all causes that close the shop.

| Before | What happens | Then |
|---|---|---|
| 0 coins, 12 Buttons sold: 36 coins | take the row back | 0 coins, 12 Buttons, no row |
| the same, then 1 oil bought: 32 coins | take back | `TooFewCoins`, the row stays |
| Buttons sold one by one, 12 times | | one row: 12, 36 coins |
| 999 Buttons sold, then 1 more | | two rows: 999 and 1 |
| a stage 2 Stray Hand with a Tuning sold | take back | exactly that Thing, for 16 |
| 12 Buttons sold, bag full since, 995 Buttons in it | take back | `NoRoom`: not 4 of them |
| a row was 12 on their PC and is 13 now | take back 12 | `Changed`, and `Counter` is sent again |
| 1 row | close by choice at second 100, open at 160 | the row is there |
| the same | open at second 160.1 | no row |
| 1 row, the bag is full | close by choice, throw a pile away, open within 60 s, take back | it is in the bag |
| 1 row, a hit at second 100 | open at second 160 | the row is there; at 160.1 it is gone |
| closed by a hit at second 100, another hit at 130 | open at 165 | no row |
| closed by a hit at 100 | they ask to buy at 110 | `ShopShut`, and the `Counter` after it says 50 seconds are left |
| closed by a hit at 100 | nothing is asked until 160 | no `Counter` in between |
| fallen, or no press left | Close | it closes. Buy: `TooFast` |
| hit at 100, opened at 120, hit at 130 | open at 185 | the row is there |
| hit at 100, opened at 120, closed by choice at 130 | open at 185 | the row is there |
| the hit is stopped by Armour or comes while nothing hurts them | | the shop stays open |
| a friend pulls you 5.1 Blocks away, or you walk there | | shut, the row kept for 60 s |
| you fall, and a friend gets you up within 60 s | open | the row is there |
| 1 row | the connection breaks, come back at once | no row; the coins stay |
| A and B both shop, A is hit | | A's is shut, B's is open |
| A and B both shop, Crumb is hit | | both shut, each keeps their own rows |
| A has 1 row, Crumb falls at the World's second 1439 without a hit that hurts | open 1 second later, in the new Bright, at Crumb's side | the row is there, and 5 potions are there again |
| the same, and Crumb is back at once | open 60 seconds after the fall · 60.1 | the row is there · it is gone |
| the row's number was never given out, or the row went as the oldest of 41 | take back | `Changed`, and `Counter` is sent again |
| A and B buy their fifth potion in the same `Tick` | | both get it |
| A sold 12 Buttons | B asks for A's row number | `Changed`: it is not in B's list. If B has a row with that number, it is B's own that counts |
| 40 rows | sell another kind | 40 rows, the oldest is gone |

**One long test:** two players, a slow connection, 2,000 requests by lot among all six and hits between them. After each step: coins + what Crumb would pay for all in the bags changes only by what the rules say; no Thing is there twice or lost; no coins below 0.

### Slice 5: with the real Crumb

After 2G. Its Resident says where they stand and whether they are awake; a hit on them calls the rule above; they ask `IsBusy` before walking. Here only the seam is tested.

| Example | Then |
|---|---|
| Crumb still sleeps | Open: `TooFar` |
| Crumb waits at the first lamp, no room | the shop opens as in a room |
| Crumb's room is ready while A shops | Crumb goes when A closes |
| Crumb falls while A and B shop | both shut, both lists kept for 60 seconds. Open: `TooFar` until Crumb is back |
| Crumb's room loses a wall | nothing changes for the shop |

### Slice 6: the dish of the day (step 4, do not build now)

The table of prices and the drawing say step 4, and there is no dish in the game yet. So that nobody has to guess later:

- **24 coins. One for each character, World and day (W),** counted like the potions.
- **The same dish for everybody in a World,** and another than the day before, as soon as Crumb knows two (W): with the dishes that Crumb knows in a fixed order, it is number (`WorldClock.Day` + `WorldPlan.Seed`, 0 without a Plan) modulo how many there are. No lot and nothing to save but "bought today".
- It goes into the bag like any other thing.

| Example, with 3 dishes and seed 7 | Then |
|---|---|
| Day 0 · 1 · 2 · 3 | dish 1 · 2 · 0 · 1 |
| Buy one, buy another the same day | `SoldOut` |
| A bought one, B asks | B gets one |

Which dishes, and the words for them, come with step 4.

## Not in this ticket

Lower prices for a happy Resident (step 3) · Peg (2J) · the bun (2J) · "What is this for?" (2I) · the stall of the Night of Lost Things, which takes tickets (2R) · the screen itself.

## Where the sheets did not agree

| About | They say | Here |
|---|---|---|
| Lamp oil now? | Q9: no. Table, drawing, words: yes | Yes |
| Selling half a pile | The drawing: yes. The price sheet: one or all | No |
| The dish of the day | The list of Residents has it without a step; the table says step 4 | Step 4 |
| Where the prices are | The order named `tools/balance.json` | `crafting-and-home.md` |
| The Rest potion's stage | `Item.cs`: 1. Its price is that of stage 2 | 30 coins, as the table says |

