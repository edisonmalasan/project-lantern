# Step 2, a home: the spec and the tickets

**A draft.** Written 2026-12-24 by the Assistant Producer (AI). The Producer has read it and answered Q10, Q15 and Q16; the Level Designer, the Lead Programmer and the Game Designer have answered theirs. Only Q17 (the Writer) is open, and the Lead Programmer's look at the Reel. No GitHub issue is open yet, so the tickets have letters: **2A** to **2X**.

It holds no new design. Every rule stands in the sheet that is linked. Where sheets disagree or a number is missing, it is [a question](#2-open-questions) with an owner.

**Gate 2 still holds:** nothing of step 2 is joined to the game before step 1 has run in Unity and passed ([the roadmap](roadmap.md#what-could-change-this-order)). Its rules without Unity may be written before.

## 1. What you can do after step 2

The roadmap's sentence: *"Somebody moves in with you, and the first strange night comes."* The step ends when **a Resident lives in a room you built**.

| You can | Where it is written |
|---|---|
| Start in a fresh, larger World, 800 × 240 | [roadmap](roadmap.md#the-steps), [the maker's step 13](places-two.md) |
| See the Bright become the Dim and back: 24 minutes, about 15 and 9. The Dim has harsher Mobs, and those of the dark come up to the street | [world](world.md) §5, [look](look.md#the-bright-and-the-dim), [Mobs in numbers](mob-numbers.md) |
| Take down and build back walls, and shape Blocks with the hammer | [one tool shapes](machines-and-building.md#one-tool-shapes), [build mode](screens-two.md#build-mode-with-everything-new-steps-1-2-5a-7a) |
| Build a room that counts, and ask its door what is missing | [what makes a room count](crafting-and-home.md#what-makes-a-room-count) |
| Hear Crumb knock, dig them out, bring them home. Later Peg | [how they arrive](crafting-and-home.md#somebody-is-knocking-how-they-arrive) |
| Earn coins, sell, swap and buy | [coins](crafting-and-home.md#4-coins), [the shop's screen](screens-and-controls.md#a-residents-shop) |
| Ask "What is this for?" and "What now?" | [the card](screens-two.md#what-is-this-for-step-2-with-crumb-full-in-5a), [the tips](people-and-firsts.md#6-what-to-do-next-crumbs-tips) |
| Paint Blocks and walls | [paint](machines-and-building.md#paint-step-2-coatings-step-5) |
| Be fought by a house, and win by furnishing it: Nobody Home | [the boss](bosses-and-their-weapons.md#nobody-home--stage-1--the-early-surprise--700-health), [its numbers](bosses-and-their-weapons.md#10-the-attacks-of-steps-2-to-4-in-numbers), [its room](boss-rooms.md#nobody-home) |
| Live through the Night of Lost Things and meet Lost Property at its end | [the night](events-and-places.md#the-night-of-lost-things--in-the-smallest-version), [its numbers](mob-numbers.md#step-2-the-night-of-lost-things), [the boss](bosses-and-their-weapons.md#lost-property--stage-3--ends-the-night-of-lost-things--2100-health) |
| Wear the first Armour, the Lamplighter set | [gear](gear-and-growing.md), section 3 |
| Fly to a hook with a tap: the Reel, from Old Hush | [roadmap](roadmap.md), 4.4 |
| Choose from eight more weapons | [weapons by step](weapons-by-step.md#step-2) |

**Not in step 2,** though a sheet may make you think so: weather, the moon dial and the full Event bar (3), great lamps and what makes a Resident happy (3), Dot and the Quests that come anew each Bright (3), brewing, cooking, growing and vaults (3 and 4), coatings (5a), Residents who throw things and the uninvited house (5b).

## 2. Open questions

**First the ones that stop a ticket.** Until one is answered, the ticket leaves that part out and says so.

| # | The question | Stops | Whose |
|---|---|---|---|
| **Q1** | ~~800 × 240 has no numbers.~~ **Answered** by the Level Designer: [the larger World of step 2](first-world-maker.md#11-the-larger-world-of-step-2-800--240), with the places of the Belfry, the crooked house, Crumb, Peg and the flat plot, and checks C25 and C62 to C65. The Game Designer has confirmed chests and flames | – | Answered |
| **Q2** | **Which back walls can a player make?** The hammer takes them down, a room needs them, and Crumb says so. But no recipe, no cost and no Item for one is in a sheet or in `recipes.json`, only wallpaper from step 6. The code knows one wall, stone. What does taking one down give back? **Answered:** stone, timber, brick and glass, made by hand, 4 from 1 Block. A built one gives itself back, a natural one nothing. Glass is a window, and no Mob appears in front of a built one: [back walls](crafting-and-home.md#back-walls-step-2) | The second half of 2C; 2F in play, no longer | Answered |
| **Q3** | **How does the Reel fly?** The only numbers (reach 6, then a hop of 1.5) are in [an old plan](../plan-first-area.md) that was never built. Missing: speed, reach, whether it works on Blocks, street lamps and Mobs or on hooks only. **Answered:** tap to fly, reach 6, 18 a second, then a hop. It takes hold of hooks, lamp posts, planted Street Lamps and Firm Blocks; friends and Mobs as before: [the Reel](world.md#the-reel-step-2). **The Lead Programmer still checks that it can be built** | 2N, no longer | Answered |
| **Q4** | **Two bytes for paint.** [Decision 35](../decisions.md) puts paint and coatings into a later saved format. [ADR 0002](../adr/0002-rules-without-the-engine.md) gives version 2 of the packed Chunk to liquids, which come in step 4. Paint now comes first. Does it take version 2, with liquids after it, or do both get their room at once? **Answered:** paint takes version 2, liquids get version 3 in step 4. One byte for the Block, one for the wall. An old Chunk reads as "no paint". Digging a Block takes its paint, the wall keeps its own. 2K mends the sentence in ADR 0002 and raises `Messages.Version` | 2K, no longer | Answered |
| **Q5** | **Is the hammer free?** The Snipper hammer comes with the axe (6 snipper iron, 4 brass). Before that a hammer of power 1 is named, but no recipe. Does every character simply have one from step 2 on, as with pick and axe? **Answered:** yes, everybody has one from step 2 on, without a recipe. Whoever made the Snipper axe has the Snipper hammer: [tools](crafting-and-home.md#tools) | A line in 2C, no longer | Answered |

**Then those where a sheet promises something whose place comes later.** My proposal is in the last column; without an answer the ticket follows it.

| # | The sheets say | But | Whose | Proposal |
|---|---|---|---|---|
| **Q6** | Nobody Home gives the *Latchkey*, an Accessory | Accessories come in step 3 ([roadmap](roadmap.md), 4.2). [Coverage](coverage-user-list.md) also names it among finds in chests | Game Designer | It works from the bag until step 3. **Answered:** as proposed, in [the boss sheet](bosses-and-their-weapons.md) |
| **Q7** | Lost Property gives the *Luggage Ticket* in step 2 ([boss sheet](bosses-and-their-weapons.md), [table of bosses](more-bosses-and-events.md)) | [Gear](gear-and-growing.md) §7 and [screens](screens-two.md) say step 4 | Game Designer | Step 4. Whoever has won before gets it then. **Answered:** as proposed; whoever has won before gets it with the next win. [Boss sheet](bosses-and-their-weapons.md) and [table of bosses](more-bosses-and-events.md) say so now |
| **Q8** | The stall sells Outfit pieces and the pet *Odd Glove*; Lost Property gives an Outfit piece | Outfits come in step 3 at the earliest, pets in 4. With only The Other Boot on sale, claim tickets have one use | Game Designer | Tickets keep, and the stall says what comes later. Or a few plain pieces come early. **Answered:** tickets keep, and the stall shows the pieces and the pet with a card, "soon" ([the night](mob-numbers.md#step-2-the-night-of-lost-things)). In place of the Outfit piece Lost Property gives 5 tickets, the price of one |
| **Q9** | Crumb sells Rest potions, a dish of the day and seeds; Rest potions are also the reward of Crumb's Quest | Potions begin in step 3, food and growing in 4 | Game Designer | The Rest potion alone comes in step 2. Dish and seeds wait. **Answered:** as proposed; bait waits for step 4 too ([who sells what](crafting-and-home.md#who-sells-what-steps-2-to-4)) |
| **Q10** | Crumb and Peg each have a first Quest | The [roadmap](roadmap.md) (2.3) begins Quests in step 3 with Dot | Producer | **Decided:** build these two as they are, without a Quest system |
| **Q11** | A wish that comes true makes prices 5% lower | Roadmap and coverage put this in step 3. In step 2 neither has a neighbour they like: Dab comes in 4, Click in 5 | Game Designer | Step 3. **Answered:** as proposed ([happy Residents](crafting-and-home.md#happy-residents)) |
| **Q12** | **Who sells the Washing Line?** [Weapons by step](weapons-by-step.md) says Crumb | [Crafting and home](crafting-and-home.md) says Peg, twice | Game Designer | Peg. **Answered:** Peg. [Weapons by step](weapons-by-step.md) is mended |
| **Q13** | Peg sells "a pot of paint" and gives brush, roller and scraper free with the first | Which of the 27 colours? Only Smudge, step 6, is said to have all | Game Designer | The 12 plain ones, white, grey and black. **Answered:** as proposed, 15 colours ([paint](machines-and-building.md#paint-step-2-coatings-step-5)) |
| **Q14** | *Hour hand, Plumb line, Compass Pin* are made in step 2 ([gear](gear-and-growing.md) §4, [recipes](crafting-and-home.md#6-everything-else-you-can-make)) | [Screens](screens-two.md#pocket-instruments-step-4-to-7) and the roadmap ("if there is time") say step 4 | UI Designer, Game Designer | Step 4, all together. Then 2U falls away. **Answered:** as proposed, with the six others of steps 3 and 4 ([gear](gear-and-growing.md) §4). **2U falls away** |
| **Q15** | Seven Firsts belong to step 2 (17 to 23) | How they are counted and shown comes in step 4 | Producer | **Decided:** step 4. Nothing in step 2 has to remember them; a First that can be read from what is saved anyway is given then |

**And those that no ticket waits for, but somebody must decide.**

| # | The question | Whose |
|---|---|---|
| **Q16** | **What happens to a World of step 1?** It has no Dim, no Crumb and no place for the crooked house. [The World maker's sheet](first-world-maker.md) says such Worlds stay as they are. Does time run in them? Does Crumb knock there? May a player still make a new 400 × 120? **Decided by the Producer:** it opens, and its time runs, with the Dim and its Mobs. Crumb, Peg and the crooked house do not come to it. New Worlds are only 800 × 240. Only QA has Worlds of step 1, because nobody plays before the game is finished ([decision 31](../decisions.md)) | Answered |
| **Q17** | **After Old Hush, Crumb's tip points to Neverback,** who comes in step 3. What does Crumb say at the end of step 2? | Writer |
| **Q18** | **Many recipes of stage 2 name no step:** Sewing Table, Stove, Brewing Shelf, Bucket, Jar, Tuning bell, dyes, Chime shot. I left them all out, because their use begins in step 3 or later. **Answered:** right. [A table](crafting-and-home.md#6-everything-else-you-can-make) now gives each of them its step | Answered |
| **Q19** | **One version of the file for the whole step, or one for each ticket?** The clock, back walls, paint, Armour, Residents, prices and the night all add something to the World's or the character's file. **Answered:** one for each ticket that adds to it, its number given when it is merged. With one for the whole step, a World saved between two merges would be refused as damaged | Answered |

## 3. The tickets

**Every one is done only when** Host and Guest see the same with 150 ms and 2% loss, it is still there after closing and loading, somebody else has reviewed it, every new rule has a test and a planted mistake that the test notices, and the time it took is written down. This is the rule of [step 1](roadmap.md#step-1-in-tickets).

**Can its rules start now?**
- **Yes:** on what is in `next-playtest` today.
- **After** a branch or a ticket: that one must be merged first.
- **Part:** begin, and leave out what the question asks.

"Needs" is what must be there before the whole ticket is done. All of them need gate 2 for that.

| # | Ticket | What you can do afterwards | Needs | The part without Unity | Rules now? |
|---|---|---|---|---|---|
| **2A** | The Bright and the Dim | Watch the Dim fall. More Mobs come, and Moth Lamp and Button Thief walk the street. A friend who joins sees the same hour. **While all players lie in beds the clock runs 5 times as fast,** not in an Event or a boss fight | #38, #43, #48, #52 | The World's clock, how daylight changes over 30 seconds, which `MobPlace` the surface is now, `Mob.MayComeIn` in the Dim | **Yes.** Saving and sending it after `feat/saved-finds` and #61. Before 2O, which touches `Light.cs` too |
| **2B** | Coins | Mobs, pots and chests give coins. You see how many you have, and never lose them by falling. The Button Thief takes some | #51, #52 | Step 2 switched on in `Finds`; who gets how much; what a Thief holds | After `feat/saved-finds` |
| **2C** | Back walls and the hammer | Take a wall down and see far away. Put one up again, with X for the other side | #41, #59 | A request for the wall in `BlockRequest` and `BlockHost`, four kinds of wall and their Items, what they cost and give, no Mob in front of a built one (`MobSpawning`), daylight through glass (`Light`), the hammer for characters made before | After #61, which changes `BlockGuess`, `WorldHost` and `WorldGuest` |
| **2D** | Slopes and half-Blocks | Strike a Block round through its shapes | 2C, #26 | The order of shapes and the two short cuts. `Block` and `Placing` know the shapes already | Yes, but [last](#5-what-could-be-wasted-work) |
| **2E** | The first Armour | Wear cage, coat and boots of the Lamplighter. Hits hurt less, and near a lamp you placed a heal costs 2 Light | #45, #47 | The sum for Armour and its floor, three places to wear it, the set, the three recipes | **Part:** the sum, the set and the recipes. The places to wear it after `feat/saved-finds` |
| **2F** | A room that counts | Press E on a door: small pictures show what is there and what is missing. A draught moves your flame towards a gap | #59, 2C | Finding the room from its door, 400 cells at most; what it has; where the gap is; which rooms look again when a Block changes | **Yes** |
| **2G** | Somebody is knocking | Hear Crumb under the start, dig them out, give 1 Light, walk home together. They take a free room, or wait at the first lamp | 2A, 2F, #40, #48 | Who knocks and how loud, waking, the way home, who has which room, back at the next Bright. The place is given from outside until 2V | **Yes** for knocking and waking; rooms after 2F |
| **2H** | Crumb's shop | Sell, swap 3 for 1, buy, and buy back until you leave. Two players may shop at once | 2B, 2G | Every price from one table; what cannot be sold; one shop window for each player | After 2B |
| **2I** | "What is this for?" and "What now?" | Ask Crumb about any thing you hold, and what to do next | 2G, #45 | Both read what is there: `Recipe`, `MobDrops`, `Finds`, prices. What you have not met is only counted | **Yes** |
| **2J** | Peg moves in | Free Peg from behind the fallen door. Buy doors and Timber furniture, carry the bun, hang the door | 2G, 2H | Peg's prices, the two first Quests with the bun that goes cold after 5 minutes | After 2H |
| **2K** | Paint | Brush, roller and scraper, on Blocks and walls. Cards for the colours | 2C, 2J | Two bytes more for each Spot, old Chunks still read; what each tool touches; a pot is 30 Blocks | After 2C |
| **2L** | Nobody Home | Be in the lit house when the Dim falls. Hit the stove, or furnish it. It sits down and is yours, and House furniture can be made | 2A, 2F, #47 | Its attacks and times, what counts as furnished, health for more players, the house as Blocks of yours and as a room | **Yes,** as Old Hush was written |
| **2M** | Old Hush's own three | Bell Pull, Sleepy Bells, Under Glass. He now offers two of his own four | #50, #53, #54 | The three weapons and the new cards | After `feat/weapon-rules-2` and `-3` |
| **2N** | The Reel | Tap a hook and fly to it. Beat Old Hush once to have it, or touch his memory lamp | #40, #50 | Tap or hold; who has it, saved with the character. The flight itself is Unity | **Yes,** once the Lead Programmer has checked the flight |
| **2O** | Porch Light | Send moths, hang the lamp, light up a friend | #49, #52 | The weapon, its lamp as a light, 1 in 10 from a Moth Lamp in the Dim | **Yes** |
| **2P** | Button Mice | Three mice bite, fetch and run along your thread | #54, #52 | Three on one helper key, every 8th bite, fetching | After `feat/weapon-rules-3` |
| **2Q** | The Washing Line | Hang a line between two Blocks. Mobs trip, friends bounce | #49, 2J | Pegs with `CellCast`, who runs into it, one line at a time | **Yes** |
| **2R** | The Night of Lost Things | Bring twins together before they turn cross. The plain bar shows a face, a name and a count | 2A, #40, #50 | When it comes (the second Dim after Old Hush, then [about 1 Dim in 6](world.md#the-moon-dial)), pairs and tickets, what turns cross and calms down, the stall and what it sells. The flat place is given from outside until 2V | **Yes** |
| **2S** | The Other Boot | Kick eight times and wait for the boot. From a Cross Boot or for 10 tickets | 2R, #49 | The weapon with its late blow | **Yes** |
| **2T** | The Lost Postman | Bat its letters back, or carry a dropped one to its door for a gift. Another is a map to a chest. *Returned Post* follows whom it hit | 2R | The Mob; which door or chest a letter names; a shot that turns by a flying Mob's way | **Yes** |
| ~~2U~~ | ~~Three pocket instruments~~ | Moved to step 4 (Q14) | – | – | – |
| **2V** | The larger World | Start in 800 × 240, with Crumb, Peg, the crooked house and the open place in it | #46, 2A | A second `WorldRecipe`, step 13 of the maker, check C25 and the new places in `WorldCheck` | Yes, but [last](#5-what-could-be-wasted-work). First of all measure the walker on the larger ground (check C24) |
| **2W** | Lost Property | At the night's end the heap climbs out, wearing what you did not pair. Feed it, and choose your fight | 2R | Its attacks and times, what it eats and becomes, what it gives | After 2R |
| **2X** | QA plays step 2 | The zip, two copies of the game, the questions of this step's gate | All | – | – |

**That is 22 pieces of work and one of play.** The largest are 2G, 2L and 2R. If one of them takes too long, split it: 2G into waking and moving in, 2L into the fight and the house, 2R into the pairs and the stall.

**If step 2 takes too long, cut in this order,** by the Game Designer: Under Glass, 2P (the mice depend most on what the trial shows), 2T, 2W (the night then ends at dawn, and its stall stays). **What is cut moves to step 3 and is never dropped:** the user asked for many weapons, and five of the eight are left even then. **Never cut** 2A, 2C, 2F or 2G: without them nobody lives in a room you built. Nor 2N: the Reel is our grappling hook, the thing a Terraria player will look for first.

**Looked over as a player** (the Game Designer, 2026-12-24): each ticket gives something to do or to have, except 2B, which is worth little until 2H. So **play 2B and 2H together.** What a chest may hold as "something special" grows with 2O and 2P: they add *Porch Light* and *Button Mice* to [that list](finds.md#something-special).

## 4. The order, for two to four programmers

Four rows of work. Each has files of its own, so two people rarely change the same one.

| Row | In this order | Mostly its own files |
|---|---|---|
| **1. Building** | 2C → 2F → 2K → 2V → 2D | `BlockRequest`, `BlockHost`, `PackedChunk`, `Making/`, new: rooms |
| **2. Living** | 2A → 2B → 2G → 2H → 2I → 2J | `Light`, `MobSpawning`, `Finds`, `Thefts`, new: clock, Residents, prices |
| **3. Fighting** | 2E → 2O → 2M → 2S → 2Q → 2P → 2N | `Weapon`, `WeaponHost`, `Hand`, `Bag`, new: Armour, one file for each weapon |
| **4. Strange things** | 2R → 2L → 2T → 2W | `Mob`, `MobDrops`, new: the night, the two bosses |

- **Four programmers:** one row each.
- **Three:** rows 3 and 4 go to one person, 4 first.
- **Two:** rows 1 and 2 to one, beginning 2A, 2C, 2F, 2G; rows 3 and 4 to the other, beginning 2E, 2R, 2L.
- **What one row waits for in another:** 2G waits for 2F. The end of 2L, where the house becomes a room, waits for 2F too; the fight does not. 2K in play waits for 2J, its rules do not.

**Today, before anything else is merged, three can begin at once:** 2A, 2R and the first part of 2E.

**One ticket belongs to step 1 and comes in between:** the second one of messages, for Mobs, the thread, weapons and Old Hush ([#63](https://github.com/edisonmalasan/project-lantern/issues/63)), after #61. What rows 3 and 4 send stands on it: 2L, 2M, 2O to 2T and 2W. Their rules need not wait.

**What all bosses share is written once.** Whoever does 2L first makes `DangerStrip`, `GroundLine`, who fights and health for more players common to all bosses; 2W uses it. No copies.

**The files everybody touches.** These are where branches will clash:

| File | Who needs it | A rule for it |
|---|---|---|
| `Item.cs`, `Recipe.cs`, `ObjectType.cs` | Nearly all | New lines at the end. **A number counts only once it is in `next-playtest`:** whoever merges second takes the next free ones |
| `Saves.KnownKinds` | All with a new Item, wall or mark | The same: raise it again when merging |
| `SaveFile.cs`, `Saved.cs` | 2A, 2E, 2G, 2H, 2N, 2R | One ticket at a time, in the order they are merged (Q19) |
| `Messages`, `WorldHost`, `WorldGuest` (from #61) | All that is sent | Each ticket brings a file of its own for its messages; these three only pass it on. The numbers of `MessageKind` follow the rule of `Item.cs`, and `Messages.Version` goes up with each such merge |
| `Weapon.cs`, `WeaponHost.cs` | 2M, 2O, 2P, 2Q, 2S, 2T | Row 3 owns them. Row 4 asks row 3 to add *Returned Post* |

The Lead Programmer has checked this section on 2026-12-24.

## 5. What could be wasted work

**If gate 2 fails,** step 1 is changed until it passes. **If #26 shows trouble,** the roadmap says: floors keep steps and only ceilings get slopes; or movement gets its own way to ask where it is solid; or Worlds get smaller.

| Ticket | What would be lost | How much |
|---|---|---|
| **2D** Slopes and half-Blocks | If you cannot walk up slopes, the floor shapes go. Ceilings, platforms and perhaps half-Blocks stay | About half |
| **2V** The larger World | If the Host cannot carry it, every number is worked out again. The steps and checks of the maker stay | The numbers |
| **2N** The Reel | It stands on how the thread feels on Blocks, which nobody has felt yet | Most of the flight |
| **2P** Button Mice | They run over ground that changes. If the Trundler cannot do it well, neither can they | The running |
| **2W** Lost Property | It eats what lies loose and needs a flat field in a dug World. If digging or loose things change, so does it | The eating |

**These five go last in their rows,** as section 4 has it. 2V is last among the rules but **first when step 2 is joined to the game,** because Crumb, Peg, the house and the night need its places. Until then their tests use small drawn Worlds.

**Safe either way:** 2A, 2B, 2C, 2E, 2F, 2H and 2I. They would be needed in any World with Blocks. The rest lies between: rules and numbers stay, and what a trial changes is feel.

## 6. Checked against the user's list

[The Terraria list](../research/terraria-features.md) itself names no steps. So I went by [the line by line list](coverage-user-list.md), which gives every one of its features a step. These are all lines whose step holds a 2:

| Line | Step there | In ticket |
|---|---|---|
| Milestone 1, early survival | 1–3 | 2F, 2G for the first room. *Running Start* and *Second Step* from chests are Accessories: step 3 |
| Eye of Cthulhu: Old Hush and Nobody Home | 0–2 | 2L, 2M, 2N. The uninvited house is step 5 |
| Queen Bee: Lost Property among others | 2, 3, 5b | 2W. The *Luggage Ticket* comes in step 4 (Q7) |
| Four Classes of weapons | 1–8b | Steel 2S · Shot 2M, 2Q, 2T · Spark 2M, 2O · Flock 2M, 2P. All eight are there |
| Armour sets | 2, 5a and later | 2E |
| Ways to move: the Reel | 1, 2 and later | 2N |
| Stations and "What is this for?" | 1, 2 and later | 2I. **No new station in step 2** (Q18) |
| Residents | 2–8b | 2G, 2J |
| Rooms | 2 | 2C, 2F |
| Shaping Blocks | 1, 2 | 2D |
| Furniture in themes | 1, 2 and later | 2J Timber, 2L House |
| Paint | 2, 5a, 6 | 2K |

**What step 2 builds although no line there gives it to step 2:**

| Feature | In ticket | What to mend in the list |
|---|---|---|
| Day and night | 2A | It has no line of its own |
| Coins and shops | 2B, 2H | The same |
| The Night of Lost Things | 2R | No line names it, though it is our first World Event |
| A larger World | 2V | The line on World sizes has 400 × 120 and the Small World, not this one |

QA keeps that list, so these four are for QA.

**The other way round,** the roadmap's rows that begin or grow in step 2 are all in a ticket: 1.1 (2V), 1.2 (2C), 1.3 (2D), 1.9 (2A), 2.1 (2J, 2K), 2.2 (2F), 2.3 (2B, 2G, 2H, 2J), 4.2 (2E), 4.4 (2N), 5.1 (2R).

## 7. What I did not check

- Nothing ran for this draft: no Unity, no rule tests. That a ticket's rules "can start now" comes from reading the code and the branches on 2026-12-24.
- How long a ticket takes. The roadmap says: only once step 1 has real times.
