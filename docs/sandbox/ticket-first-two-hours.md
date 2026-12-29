# Ticket: five trials for the first two hours

Written 2026-12-29 by the Writer Designer (AI), checked by reading against `next-playtest` at `f6ef6a76`. The five are the Game Director's, from [the first two hours](first-two-hours.md#game-director--what-would-i-do-for-another-five-minutes). The Producer accepted all of them as **Trial**: each may go again after the first playtest. Slices 1 to 3 and the question about the hook in slice 5 are built in the rules (2026-12-29); nothing is in the game or played yet.

## What you can do afterwards

When Crumb has nothing left to tell, they send you to one real place, on the right side of the World. Once Old Hush has beaten you alone before, the next lonely loss in which a ring hit you brings one line at his door that says what to look for. The card of your first Brass ore says how much of it a better weapon takes.

| Slice | What | Who can build it now | Sent | Saved |
|---|---|---|---|---|
| 1 | Crumb sends you to the Great Cave | Rules | two new numbers in `Advice` | one more place in `SavedWorld.Been` |
| 2 | The gaps in the rings | Rules | nothing | nothing |
| 3 | The price on the Brass ore card | Rules | nothing | nothing |
| 4 | A bead of Light on the waking thread | waits for Unity | nothing new | nothing |
| 5 | From hook to hook on the White Stair | waits for Unity | nothing new | nothing |

The slices do not need each other. Each can be merged alone. Write each test first and see it fail.

## The words

They stand in the word sheets, and those count.

| Key | Text | Length | Sheet |
|---|---|---:|---|
| `now.all_told.snow` | *"Take four lamps. Look for the Great Cave under the snow."* | 56 of 70 | [step 2](words-step-2.md#what-now) |
| `now.all_told.sand` | *"Take four lamps. Look for the Great Cave under the sand."* | 56 of 70 | the same |
| `hush.rings` | Watch for the gaps in the rings. | 32 of 60 | [step 1](words-step-1.md#the-belfry-what-old-hushs-place-says) |
| `block.brass_ore.upgrade` | One weapon upgrade takes {bars} bars. That's {ore} ore. | 52 of 60 | [step 1](words-step-1.md#1-blocks) |
| `help.reel_stair` | Tap from hook to hook | 5 of 7 words | [step 2](words-step-2.md#things-in-the-world) |

## Slice 1: Crumb sends you to the Great Cave

**Only Crumb's second answer changes, and only when all is told.** The first stays `now.all_told`. Open rumours still come after it.

- **Which land:** the Plan says it. The [Great Cave](ticket-great-places.md#the-great-cave) is the four chambers of the kind `ChamberKind.GreatCave`. Their land is the side land on their half of the World: `SideLayout.Draw(seed, attempt)` gives the west land first, then the east one. The two halves never share the cave, for it lies only under a side land.
- **`AdvicePlaces` gets two more facts:** the cave's area, or null, and whether it lies under the Dunes. The area is the box round its four chambers, 90 wide.
- **Two new lines at the end of `AdviceLine`:** `CaveUnderSnow = 7` and `CaveUnderSand = 8`. In the table of [Ask Crumb](ticket-ask-crumb.md#6-what-crumb-tells) they come after `Sandglass` and before `AllTold`. A World has at most one of them. Both say `now.all_told` first, then their own line. `CrumbTalk` needs no new code.
- **It is done once somebody has been there,** as with the Ringing Wood: a standing player's middle was in the area once, also long before Crumb spoke of it. Then Crumb says `now.all_told.plain` again. (My choice: "look for" is wrong for a cave that you know.)
- **Never send anybody after what is not there.** No Plan, the first World, an older Plan without chamber kinds, a Small World: no cave line. The Small World gets its own when Crumb's lines for step 3 are built.
- **Four lamps is advice, not a condition.** Nobody counts lamps, and nothing is paid for the fourth.

**Saved:** 7 or 8 in `SavedWorld.Been`, which is there already. An older game refuses that number, so `SaveFile.Version` goes up by one: then it says "made by a newer game", not "damaged". The bytes of older files are read as before. **Sent:** the line is one byte, as today; `Messages.Version` goes up by one. The Producer's numbers: **Save 25 and Messages 86, or the next free at the merge** (24 and 85 are the Brewing Shelf's).

All is told in these examples (Crumb has a room, a Forge 2 stands, Old Hush is beaten, wood and hill are found, Great-Uncle Gulp is beaten), if nothing else is said.

| Given | When | Then |
|---|---|---|
| Whitewood in the west, cave in the west | ask twice | `now.all_told`, `now.all_told.snow` |
| Whitewood in the west, cave in the east | ask twice | `now.all_told`, `now.all_told.sand` |
| Whitewood in the east, cave in the west | ask twice | `now.all_told`, `now.all_told.sand` |
| Whitewood in the east, cave in the east | ask twice | `now.all_told`, `now.all_told.snow` |
| Seeds 1 to 40 of the larger World | make them | each has one cave, its area is 90 wide and holds all four stone stands, and every one of the four rows above occurs |
| The hill is not found yet | ask | `now.sandglass`, nothing of the cave |
| Great-Uncle Gulp was never beaten | ask three times | hint, cave, `rumour.great_uncle_gulp`; `Count` is 3 |
| Somebody stood in the cave at minute 40 | all is told at 90 | `now.all_told`, `now.all_told.plain` |
| Somebody walks into it while another reads the cave line | the reader asks again | the hint, for the line has changed |
| A Ghost floats through it | | not found |
| A middle on the area's last column and row; one column outside | | found; not found |
| Found, saved, opened again | ask twice | `now.all_told`, `now.all_told.plain` |
| A file of today's version with wood and hill found | open, save, open | both still found, no error |
| A file of the new version with place 9 | open | refused as damaged |
| The first World, or a Plan without kinds, or none | ask twice | `now.all_told`, `now.all_told.plain` |
| Host, Guest, and a Guest who joins late at 150 ms and 2% loss | | the same line within 2 seconds |

**Mistakes to plant:** snow and sand swapped · the west land is always the Whitewood · the cave is always in the west · the cave comes before the hill · found only by a Ghost, or also by one · the area is that of the first chamber only · the find is not saved · the place is looked for in another seed · a World without kinds still has a cave · the file keeps its old version number.

**Also:** both lines need their keys in `SAYS` of `tools/words_check.py` (`AdviceLine`), and `CLAUDE.md` names the new lines under "What now?".

## Slice 2: the gaps in the rings

**Once in a visit: at your first loss alone to Old Hush, from the second one on, in which a ring hurt you.** Your own PC works it out from what it hears already. Nothing is asked, sent or saved.

| Word | Means |
|---|---|
| **A try** | From the moment his `BossState` becomes `Fighting` until `BossLost`. A fight that he heals from, because nobody stayed, is no loss and counts for nothing |
| **Alone** | `BossState.Players` was never above 1 in that try |
| **Your loss** | He hurt **your** player in that try: `WasHurt` by `HurtOf.Boss` with his number and more than 0 damage. So a friend's lonely fight, which every PC hears of too, is not yours |
| **A ring** | That hit's `Which` is the number of an attack whose `Move` is `HushMove.Toll`. **Remember the number when `BossAttacks` says it:** when the Host's answer to a hit comes, he may already do something else, and `Attacks` has forgotten it |
| **This visit** | Since this PC came into the World, as with Crumb's help |

- `WorldGuest` gives one yes or no, `ShowsRings`. The screen shows `hush.rings` under `hush.retry` at the door while it is yes.
- **Yes** from the `BossLost` of that loss, **no** again when the next fight begins, also a friend's. After that it is never yes again in this visit.
- **Every loss of yours alone counts towards "the second one on",** with a ring or without. Only the try just lost says whether a ring hurt you. So a second loss to a Slam and a third to a ring shows it at the third.
- **Nothing waits for it.** The wait after a loss, the lamp at the door and the first hit on the Clapper stay as they are.
- `BossLost` always comes after the hit that felled you. A new `BossState` may come before it, so do not clear a try at `Lost`, only when the next begins.

| Given, alone if nothing else is said | When | Then |
|---|---|---|
| One loss, a ring hurt you | at the door | nothing |
| Two losses, a ring hurt you in the second | | the line |
| Two losses, a ring only in the first | | nothing |
| Two losses, only Slam and Sweep hurt you | | nothing |
| The second to a Slam alone, the third with a ring | after each | nothing, then the line |
| Four losses without a ring, the fifth with one | | the line at the fifth |
| In the second a ring hurt you early, a Slam felled you | | the line |
| A ring touched you, and the Host says 0 damage | second loss | nothing |
| The ring's hit is answered after his next Slam has begun | second loss | the line |
| A loss, then a fight you walked out of, then a loss with a ring | | the line |
| The first loss with a friend, the second alone | | nothing: it is your first alone |
| A friend joined in the middle of your second | both fall | nothing, and it is no loss alone |
| A friend loses twice alone while you dig | | nothing on your PC, the line on theirs |
| The line stands there | you hit the Clapper | it goes |
| The line came at the second loss; a third, with a ring | | nothing |
| The line came at the third; a fourth, with a ring | | nothing |
| The line came; leave the World and come back; two more losses, a ring in the second | | the line again: a new visit |
| Leave the World and come back after one loss | one more loss, with a ring | nothing |
| Two losses to Great-Uncle Gulp | | nothing |
| You are the Host's own player, or a Guest at 150 ms and 2% loss | second loss with a ring | the line in both |

**Mistakes to plant:** already after the first loss · only at the second loss and never later · at every loss with a ring from the second on · only losses with a ring count towards the second · at the second loss also without a ring · any attack counts as a ring · the attack is looked up when the answer comes · a hit without damage counts · a ring of the try before counts · a friend's loss counts as yours · a fight for two counts as alone · a fight that he healed from counts · any boss counts · it stays when the next fight begins.

## Slice 3: the price on the Brass ore card

**While a weapon in your bag can still be made better with brass, the card of Brass ore has a second line,** under `block.brass_ore.card`: *One weapon upgrade takes 8 bars. That's 16 ore.*

- **Never write 8 or 16 anywhere.** Bars are what the recipe with `UpgradesTo` 2 needs of Brass bars. Ore is what the recipe for that many Brass bars needs, rounded up to whole batches.
- One function of the rules gives both numbers or nothing, from the bag alone: `Crafting.UpgradeInOre(bag)`. The player's own PC asks it when it draws the card. A Guest needs no answer from the Host.
- **A weapon that can still be made better** is one in any place of the bag, a favourite too, of a stage below 2: the rule of `CanUpgrade`. A weapon in a chest or on the ground does not count.
- The line is the same with 0 ore and with 200, and says nothing of how many you have. The crafting page counts that.
- It says the price of **one** weapon, also if you have two. It stands on the card wherever you open it, far from a forge too: that is the reason for it.
- It stands only on Brass ore, not on the bar, and not on Crumb's card of "What is this for?".

| Given | Then |
|---|---|
| A Stray Hand of stage 1, 1 Brass ore | 8 bars, 16 ore |
| The same with 40 ore and 8 bars | 8 bars, 16 ore |
| A Stray Hand of stage 2, a Springbow of stage 1 | 8 bars, 16 ore |
| Every weapon in the bag is of stage 2 or higher | no line |
| No weapon in the bag, one of stage 1 in a chest beside you | no line |
| The one weapon of stage 1 is a favourite, in the last place | 8 bars, 16 ore |
| You make your last weapon better while the card is open | the line goes |
| Another price in the tables of the test: 7 bars, 3 ore for 2 bars | 7 bars, 12 ore: 4 batches |
| The real tables | the numbers agree with [the recipe sheet](../../tools/recipes.json) |
| Host and Guest with the same bag | the same |

So that the case with other numbers can be tested, the sum itself takes the two recipes, and `UpgradeInOre` gives it the real ones.

**Mistakes to plant:** the ore is as many as the bars · rounded down · only the first weapon in the bag is looked at · a weapon of stage 2 still counts · any thing of stage 1 counts, such as a lamp · favourites are left out · the price of the Forge 3 or another recipe with brass.

## Slice 4: a bead of Light on the waking thread (waits for Unity)

**The rules have nothing to add and nothing new to send.** What the picture needs is there, on every PC that has the ground there:

| The picture needs | It is in |
|---|---|
| Who holds a waking thread, and on whom | `WorldGuest.Threads`: an end with `IsWake`. For the holder too it begins when the Host has said yes, not at the press |
| How long the bead takes | 0.50 seconds from then. The Host counts from the same moment, and its yes and its end are late by about as much, so the bead arrives as the figure wakes |
| Who has paid | `BakerWoke` or `PegWoke`, with the player's number |
| That the holder has no Light | `WakeNeedsLight`, on their PC only: no bead |

- **Only `BakerWoke` or `PegWoke` lights the face,** never a bead that has arrived. A bead that is early waits at the end of the thread.
- **The threads end before that event is heard.** The Host ends all threads on the figure, tells the Light, and only then says who woke them, all in one step. So hear out all messages of a picture before you take a bead away. If the event names its player, that bead goes into the face; every other bead goes out.
- A thread that ends without the event has cost nothing: its bead runs back, and no Light leaves the flame.
- Somebody who joins in the middle sees a bead that starts late. That is all right.

**When Unity builds it:** given two friends who hold at the same moment, when the figure wakes, then on both screens two beads travelled, one went into the face, and it was that of the one whose Light fell by 1.

## Slice 5: from hook to hook on the White Stair (waits for Unity)

**Nothing is sent.** The player's own PC knows all of it:

| Needed | It is in |
|---|---|
| Whether they have the Reel | `SavedCharacter.HasReel` |
| What they aim at before a press | `ThreadHand.Aimed`, an end on an object |
| Whether that is the bottom hook of the White Stair | Still to be written, one small question to `WorldObjects`, below |

- A Guest's PC has no Plan, so it knows the hook by its neighbours: **a hook of the World maker's with four more above it, each 2 columns further to the same side and 5 rows higher, and none that far below it on the other side.** Among all the drawings of our sheets only [the White Stair](ticket-side-drawings.md#white-stair-36) has two hooks that lie so. The hooks in the made chambers are not drawn, so the test must look at whole Worlds.
- **Hooks that players put up never count.** If the ground above has not arrived, the answer is no, and it is asked again.
- Show `help.reel_stair` in place of `help.reel` while that hook is aimed at and they stand. Once, remembered as the other first-time help lines are. It ends at the press.

| Given | Then |
|---|---|
| Seeds 1 to 40 of the larger World, both mirrored and not | exactly one hook in each World, the lowest of the White Stair's seven |
| The second hook from below; the bottom one without the Reel | no line |
| The same pattern built by a player | no line |
| Bottom hook aimed at a second time | no line |

**Mistakes to plant:** only one side is looked at · two hooks are enough and the second one counts too · players' hooks count · the Reel is not asked for.

## What I decided, and what I doubt

The Producer has agreed to 1, 3 and 4 and changed 2.

1. **The cave line ends once somebody has been in the cave** (slice 1). It costs a new file version. Without it Crumb would send you to look for a cave you know.
2. **The rings: the first loss alone with a ring, from the second on, once in a visit** (slice 2). The Producer decided this on 2026-12-29. The Director wrote "the second loss", and then whoever loses that one to a Slam would never get the line.
3. **The price stays until your last weapon is better** (slice 3), not only until the first is. The Director wants 32 ore set aside for two weapons.
4. **A Forge 2 needs no brass** (20 stone, 8 scrap, 3 lamp oil), so 16 ore is the whole brass for the first upgrade. If that recipe ever takes brass, the line is too low.
