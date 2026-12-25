# 2K · Paint

Brush, roller, scraper and 15 colours, on Blocks and on back walls. Paint is a picture and changes nothing else.

Written 2026-12-25 by the Game Director (AI), for the Lead to read before it is built. For [step 2](step-2.md), row 2K. **Rules only, no engine, tests first.** Nothing is built or played. **GD** marks what no sheet said and I settled here; those are first guesses.

**The sheets, and which one wins:** [paint and the 27 colours](machines-and-building.md#paint-step-2-coatings-step-5) for what each tool does; [the paint card](screens-two.md#paint-step-2-coatings-5a) and [build mode](screens-two.md#build-mode-with-everything-new-steps-1-2-5a-7a) for hands and screen; [Peg's ticket](ticket-peg.md#slice-6-the-pot-in-the-shop) for pot and price; [the words](words-step-2.md#back-walls-and-paint). Where they left a gap or disagree, this ticket wins.

## In short

- **Two bytes more for each Spot,** one for the Block, one for the wall behind it. Where nothing is painted they squeeze to about 20 bytes for a whole Chunk.
- **One message for a whole stroke,** whatever the tool: a small window of Spots with one bit for each, at most 39 bytes. Never one message for each Spot.
- **The scraper is the same message** with colour 0. It costs nothing and gives nothing back.

## What is there already

Read on `next-playtest` at 137103bb; back walls and rooms on `merge/rooms`, which is not merged yet.

| For | Use | Note |
|---|---|---|
| What is at a Spot | `Block`: 6 bytes, and `Dug`, `Placed`, `Turned`, `Switched`, `Shaped`, `Walled` | Each has to say what becomes of the paint: [section 2](#2-what-becomes-of-it) |
| A packed Chunk | `PackedChunk`, version 1 | Refuses every other version |
| One Block in a message | `Messages.Write` and `ReadBlock` | In `Dig`, `BlockAnswer` and `Changed` |
| One Block in a World file | `WorldBosses.WriteGrounds` and `ReadGrounds` | **A second place that writes Blocks by hand.** Easy to forget |
| The check number of a made World | `MadeWorld.CheckNumber` | Writes kind, wall, shape and marks by itself, so no number in `MadeWorldTests` changes. Leave it so |
| Guessing on a Guest's PC | `BlockGuess` | Knows one Spot for each request. Paint has many: [section 6](#6-on-the-players-own-pc) |
| Telling a changed Block | `WorldHost.TellChanged` | **Not for paint:** it also wakes loose ground and the cards of rooms |
| Light | `Light.ReadWhatChanged` | Reads a changed Chunk again, finds nothing different, works nothing out. No change needed |
| A pot with a colour | `Thing.Colour`, one byte, saved and sent already | **Item 139 is made once:** by slice 2 here, or by [2J slice 5](ticket-peg.md#slice-5-the-door) if that is first |
| What has no room in the bag | `Owed` | For the three tools |

**From the Producer:** Items 140 Brush, 141 the paint Roller (`PaintRoller` in code: the Snow Roller has the short name), 142 Scraper. Request 60 `Paint`; from the Host 140 its answer, 141 `Painted`. `Messages.Version`, the version of `SaveFile` and `Saves.KnownKinds` are given at the merge.

## 1. What paint is

| Rule | Number | Source |
|---|---|---|
| Colours in the list | 27, numbers 1 to 27; 0 is none | [the 27 colours](machines-and-building.md#the-27-colours) |
| Of them in step 2 | 15: 1 to 12, 25, 26, 27 | the same |
| For each Spot | 1 byte for the Block, 1 for the back wall: bits 0 to 4 the colour, 5 and 6 the coating, 7 free | [paint](machines-and-building.md#paint-step-2-coatings-step-5); which bit is which: GD |
| Coating and free bit in step 2 | always 0; anything else is refused when read | GD |
| Read from a file or a message | all of 0 to 27, also the 12 that nobody sells yet | GD, so step 6 changes nothing here |

- **Only a picture.** It changes no digging, drop, thread, light, land, room, Mob or price. Painted Glass lets the same daylight through; painted ice is as slippery.
- **Nothing has no paint:** air has none in front, no back wall has none behind. `Block`'s constructor sees to that, as it does for shape and marks.
- **Paint counts in `Block.Equals`.** `World[spot] = ...` does nothing if both are equal, so without it no stroke would ever be kept.

### What takes paint

| | Takes it | Does not |
|---|---|---|
| Block | every kind and shape a player can dig or place, natural ground too | `Frame`, a sick Block; later traps and machine parts |
| Back wall | all, natural ones too, **if one can see it** | one behind a Block that fills its Spot and lets no light through |

- **Seen past the Block (GD):** a wall behind a Platform, a slope, a half Block, Glass or a Block that is switched off takes paint. So a wall can be painted when the shelves are up, and no paint goes where nobody sees it. (Putting a wall *up* there stays refused, as [2C](ticket-back-walls.md) says.)
- Whether a kind takes paint is one column in the table of `BlockType`, not a list in the painter.
- **Never:** the World's edge, a boss's kept place (`IsKept`), an `EmptyPlot`. **And no Spot that is lent to a boss fight** (`IsLent`), until its ground is back (GD). So no paint is lost when it goes back, and nobody pays for that.
- `WorldObjects.IsProtected` does not count, as in 2C: under a chest and behind a door one may paint.
- **Furniture not yet.** A brush on a table paints the wall behind it. See [question 1](#still-open).

## 2. What becomes of it

| What happens | The Block's paint | The wall's paint |
|---|---|---|
| Dug, blown up, broken by a Mob | gone; the thing that drops is plain | stays |
| A Block is placed | none | stays |
| A wall is taken down or put up | stays | none; the thing that drops is plain |
| Turned by an evil | gone, and healing does not bring it back | stays |
| Switched off and on; another shape (2D) | stays | stays |
| Loose ground falls | **goes with it** (GD) | each wall keeps its own |
| A boss's ground goes back | as it was when he woke | as it was |

**The trap in falling ground:** `LooseFalls` puts the piece down with `block.Walled(world[spot].Wall)`. As `Walled` gives a new wall without paint, the wall at the landing would lose its colour. Falling needs a way of its own: this Block, in front of what is there, wall and wall paint together.

## 3. The three tools

| | Brush | Roller | Scraper |
|---|---|---|---|
| Spots | 1 | 3 × 3 | 1 (GD) |
| Paint | 1 for each Spot that changes | the same, so up to 9 | none, and gives none back |
| Needs | itself, a pot | itself, a pot | itself |

- **Reach 5,** as for every Block (`Body.Reaches`, from the middle of a player to the middle of the Spot). Of a roller's 9 only those in reach.
- **One stroke keeps to one side** (GD). In build mode X says which: front or back. Outside it the first Spot decides: the Block there, or the wall if there is none. So a roller along a wall never colours the floor.
- **Hold use to draw.** In build mode you see the stroke first, with *"9 of 12"*, and it is laid when you let go; Swap cancels it. Outside build mode it is laid as you go. Both as for Blocks.
- **The scraper takes one Spot.** To mend a slip of the roller, roll the right colour over it; the scraper is for going back to bare. Whether 3 × 3 is better: [question 2](#still-open).
- **The same colour again costs nothing** and changes nothing.
- **When:** whenever a Block could be placed, by the same rules: on a thread too, never when fallen.
- **Where they come from:** [section 5](#5-the-pot-and-the-tools).

## 4. One stroke, one message

**The window:** its lowest left Spot, width and height from 1 to 11, one bit for each Spot, row by row from below, from the left. Reach 5 makes a circle at most 11 wide with at most 81 Spots, so 16 bytes of bits are always enough.

| Message | Who | What is in it | Bytes |
|---|---|---|---:|
| **Paint** | Guest to Host | the 15 bytes of every request; window; side; colour, 0 to scrape | 24 for one Spot, 25 for a roller, **39 at most** |
| **The answer** | Host to that Guest | number; `Refusal`; the open pot's rest of that colour. **Only with `None`:** one bit for each Spot asked: has it this colour now? Behind it the whole `Block` of each Spot that has not | 7 for a no; 8 to 23 for a yes; more only where the PC guessed wrong |
| **Painted** | Host to all others who have the Chunk | window with a bit for each Spot that **changed**; side; colour | 11 for a roller, 25 at most |

- **Why not `Changed` for each Spot:** it takes 13 bytes each. Nine are 117 instead of 11, a full stroke 1,053 instead of 25.
- **`Painted` says only the colour, never the Block.** All of it goes the same ordered way, so the Block there is the one the Host painted.
- **At the edge of a Chunk** a Guest gets only the bits of Chunks that were sent to them (`HasSent`). The rest comes with its Chunk.
- **Never through `TellChanged`:** no loose ground and no room has to look again.
- **While you hold use outside build mode,** the PC collects for 0.1 s and sends one window. It sends at once when a Spot collected is about to leave reach or the window would grow over 11, always with the place where all of them were in reach. So never more than **10 a second in steady drawing** (GD).
- **The Host counts it as a press** (`PressesASecond`, 15 a second with 1.5 s saved up), not as one of the 45 quick ones.
- **Every stroke gets this answer, also one that comes too fast or from a fallen player.** Today `WorldHost.Decide` turns such a press into the general `Done`, and the PC would keep its wrong paint. `Paint` says no itself there, as Blocks and blows do.
- **A no carries no Block.** The PC goes back to the ground it last heard of ([section 6](#6-on-the-players-own-pc)). So a no is small however large the stroke was, and tells nothing of a place the Guest may not know.

### What the Host does

In this order, all in one step:

1. Fallen, or too fast: `TooFast`. All else that stops `Place` for a player stops this too.
2. No scraper in the bag for colour 0, no brush or roller for any other: `NotInTheBag`. **The message does not say which tool,** the Host looks. The paint itself is looked at in point 6.
3. One of the Spots lies in a Chunk that was not sent to this Guest (`HasSent`): `Changed` for the whole stroke. An honest PC asks that only when the World was just shown anew. **Only for Guests:** for the Host's own player `Guest.Has` is always false, and nothing was ever sent.
4. Too far from where the Host sees them (`BlockHost.Behind`): `TooFar`.
5. Each Spot by itself, from below and from the left: in reach, takes paint on that side, has another colour. What fails is left out; nothing else fails with it. **If nothing is left because every Spot is kept or lent: `Protected`.** A Guest's PC may not know of such a place, and has its line from this answer.
6. For each that is left, one from the pot. **When the paint is used up, the rest is left out.** Is there none at all, `NotInTheBag`.
7. Paint, bag and open pot change. Then the bag if a pot was opened, the answer, and `Painted` to the others.

| What is there | What comes out |
|---|---|
| Every Spot has the colour already, with or without paint | `None`, all bits set, nothing paid |
| Paint for 3 of 9 | `None`, the first 3 bits set, the rest of the pot 0 |
| No pot, rest 0 | `NotInTheBag`, nothing changes |
| Only pots marked as favourites, rest 0 | The same, and the bag is untouched. The PC knows its own bag and says `refuse.favourite` without asking |
| Only favourites, rest 4, a stroke of 9 | 4 are painted, then the rest is 0 |
| Scraping | Needs no paint and gives none |

- An unknown colour, a side that is neither, a window without a bit or larger than 11, bits set beyond its end, a bit for a Spot outside the World: the message is refused as damaged, as every other. That is looked at while it is read (`ReadWish`), before its number counts.
- A colour that nobody sells yet is only a pot that nobody has: `NotInTheBag`.

## 5. The pot and the tools

| Rule | Number | Source |
|---|---|---|
| One pot | 30 Spots | [the paint card](screens-two.md#paint-step-2-coatings-5a) |
| Price, pile, what Crumb pays | 12, 99, 3 | [2J](ticket-peg.md#11-new-items) |
| Rest of an open pot | 0 to 29 for each of the 27 colours | GD |
| Under a patch on the card | 30 × the pots of it in the bag, and the rest | GD |

- **The open pot is no thing.** At the first Spot a pot leaves the bag, and its rest is a number of the character, like their coins. So a half-used pot takes no place and no pile splits. It cannot be given away, lost or sold: 29 Spots at most, less than 12 coins.
- One with rest 0 is the same as none. Pots marked as favourites are not opened, as 2C does it with Blocks; if there are only such, the line is `refuse.favourite`.
- **Brush, roller and scraper come free with the first pot.** (GD, how:) whenever a pot comes from Peg's shop, from the reward for the door, or is picked up from the ground, whichever of the three is neither in the bag nor in `Owed` comes with it. **So whoever loses the brush gets another with the next pot,** and nobody has to ask how.
- No room for the tools: `Owed`, in the same step. The pot itself follows the rules of the shop.
- The three are Items with a pile of 1. They cost nothing, and Crumb takes none (`NotForSale`), as with the hammer.
- **On the screen the tools that came with a pot are one line** with up to three small pictures, so that the reward for the door still fits in its four lines (from [the screens](screens-two.md#paint-step-2-coatings-5a)).
- **The card:** "how many" is what the PC knows, less what is still on its way. Z goes through the last six colours used that you still have. Which ones is only in the memory of that PC, not in a file (GD).

## 6. On the player's own PC

The PC paints at once, by the same rules, and sends. **It never shows more paint than there is:** what is on its way counts as used.

`BlockGuess` today lets nothing in at a Spot while a request for it is on its way, because the answer will say the truth. Here the answer mostly says only "yes". So `BlockGuess` changes (from the Lead):

1. **It keeps the Host's ground apart from its own guesses,** for each Spot that a request is waiting for. `Changed`, `Painted` and every answer go into the Host's ground at once and in the order they come.
2. **What the player sees is the Host's ground with all waiting requests done again on top, in the order they were asked:** `Dig`, `Place`, `BreakWall`, `PlaceWall` and `Paint` in one list. Each is done only where it still can be: a stroke colours only what takes paint now. So nothing flickers, and nothing comes back: paint makes no Block and no wall.
3. **The answer to a stroke:** it leaves the list. With `None`: bit set, the Spot has that colour in the Host's ground, **if something is there that takes it;** not set, the `Block` that came with it goes in. With any other `Refusal` the Host's ground stays as it is. Then point 2 again.

| Example at 150 ms and 2% loss | What must come out |
|---|---|
| Place a Block and paint it before the answer | It stays painted all the way |
| The Host refuses that Block | Air, no paint, nothing taken from the pot |
| Paint a wall, then take it down, both unanswered | No wall. The answer to the stroke does not bring it back |
| Paint, then dig, then the stroke is refused | Air: the no does not undo the dig |
| Paint, dig, place another Block there, then the answer to the stroke | The new Block, bare |
| Scrape a wall that a friend has just taken down | No wall. "Has colour 0" is no reason to put one there |
| 20 strokes in one second | Those that are `TooFast` are gone from the PC's picture too |
| Paint, then dig the same Spot | Air. The answer to the stroke puts nothing back |
| A friend digs the Block while your stroke is on its way | Air on both; what you did not paint you did not pay for |
| Two paint one Spot at once, in two colours | The one the Host hears last. Both paid |
| The same in one colour | The second pays nothing, and their bit is set |

## 7. What it costs

Measured with `zlib` at its fastest on made-up Chunks, as a stand-in for the game's own squeezer: 20 Chunks of earth with caves for each row, the mean. **To be measured again in slice 1 with a real World.**

| A Chunk, 32 × 32 | Bytes before | With paint | More |
|---|---:|---:|---:|
| Nothing painted | 382 | 402 | **20** |
| A house 14 × 8, frame and walls each in one colour | 382 | 437 | 54 |
| Everything, both sides, one colour each | 382 | 404 | 21 |
| Everything, both sides, a chequered pattern | 382 | 448 | 66 |
| A picture in 4 colours without any order | 382 | 1,025 | 643 |
| The worst: 15 colours without any order, both sides | 382 | 2,373 | 1,990 |

| What | How much |
|---|---|
| World file of 800 × 240 without paint: 200 Chunks | about 4 KB more |
| The same World in memory: 192,000 Spots at 8 bytes and not 6 | 1.54 MB and not 1.15 |
| A friend comes in: 25 Chunks at 32 KB a second | 500 bytes more, 0.02 s. In a base full of pictures, 4 worst Chunks: 0.25 s |
| `Dig`, `BlockAnswer`, `Changed` | 2 bytes more each |
| Four draw with the roller without a stop | Each sends about 250 bytes a second and hears about 330 from the three others. The line for Chunks alone has 32,000 |
| Saving | Only touched Chunks are packed again, at most 4 for one stroke |

- **One larger number:** a Chunk that cannot be squeezed at all is now about 8,200 bytes, not 6,200. That is about what `ChunkSender.MostSaved` holds (8,192). It still goes out, as a room full of chests does; mend the comment there and look at the test that counts bytes in a second.
- **Not worth it:** leaving the two bytes out where nothing is painted. It saves 20 bytes and makes two ways to write.

## 8. Saves and old Worlds

| Question | Answer |
|---|---|
| **The packed Chunk** | Version 2: the six rows of version 1, then a row of the Blocks' paint, then one of the walls'. Always written as 2 |
| **An old Chunk** | Version 1 is read as "no paint". Any other is refused as today. **Liquids are version 3** ([Q4](step-2.md)) |
| **A World file** | A new version of `SaveFile`. **It has to be:** an older game would take a Chunk of version 2 for damage and open an older copy, instead of saying "made by a newer game" |
| **A boss's ground in the file** | 8 bytes for each Block from that version on, 6 before |
| **An old World, opened and saved again** | Is written as version 2 all through. `SaveFile` today remembers a Chunk as it was read (`Packed.Remember`), so an untouched one would stay version 1: remember only those that were read as version 2. Test both ways of saving: the whole file, and only what changed |
| **The character** | 27 bytes behind the coins, the rest of each open pot. In the character's file, in what the World keeps of each visitor, and in what the Host sends. They go with the bag. Older files: all 0. More than 29 is damage. **All 27 are there from slice 1 on, in all three places, though they stay 0 until slice 2:** one version of the file cannot get more fields later |
| **An old World opens** | Without paint, everything else the same. One file of the version before stays in `SavesTests` |
| **The same moment** | Paint, bag and open pot are saved together, or a crash would give paint for nothing |
| **Not saved** | A stroke that is drawn and not laid; the last six colours |

**The sentence in [ADR 0002](../adr/0002-rules-without-the-engine.md)** changes together with the code of slice 1, not before, as it says what is. Now: *"A packed Chunk has six bytes for each Block: kind 2, wall 2, shape 1, marks 1. ... Liquids will be version 2, with version 1 still read as 'no liquid'."* Then:

> A packed Chunk has eight bytes for each Spot (version 2): kind 2, wall 2, shape 1, marks 1, the paint of the Block 1, the paint of the wall 1. Version 1 has only the first six and is read as "no paint". Four of the eight mark bits are free, and a new one needs no new format, only the next number in `Saves.KnownKinds` (below). In a paint byte five bits are the colour, two are kept for coatings, one is free. Liquids will be version 3, with versions 1 and 2 still read as "no liquid".

The comments at `Block` ("Six bytes"), `World` and `PackedChunk` say the same and change too.

## 9. Host, Guests, four at once

| Question | Answer |
|---|---|
| **The Host decides** | Which Spots changed and what it cost, for its own player in the same way |
| **Each PC** | Draws the stroke before it is laid, for its own player only |
| **A Guest who joins in the middle** | Gets all paint with the Chunks, and the rest of their pots with their character. Of a friend's stroke that is not laid they see nothing, as nobody does |
| **A lost connection** | What the Host heard is painted and paid for. The rest is neither |

| Players | What to test |
|---|---|
| 1 | The Host alone: pot, rest, reopen |
| 2 | All of the table in section 6. One paints a wall while the other puts up the Block before it |
| 3 | One without the second of two Chunks watches a stroke across both |
| 4 | All roll over the same 9 Spots, each in a colour of their own, for 60 s at 150 ms and 2% loss, while Blocks are dug and placed there. Then all five Worlds (each PC's and the reopened one) are equal, and pots opened × 30 less the rests is what the Host charged |

## 10. How it looks

**A first direction for the Art Director, tried by nobody.** By [decision 74](../decisions.md) and [the style sheet](../design-system/style.md): few and muted.

- **Paint colours the material, it does not cover it.** Lines, edge, grain and shadow of the Block stay. Stone in Fern is still stone, and ice still looks slippery. Never a flat fill.
- **Ground may have a colour strength of 4 to 10** in the style sheet. Four of the 15 are stronger as they stand: Pear 13.3, Mustard 12.1, Fern 11.5, Kite Blue 11.1. On Blocks they come down to 10 (GD). The patch on the card keeps the colour of the list.
- **A painted back wall is darker and duller than the same paint on a Block,** so that nobody jumps at a wall.
- **Danger:** no red, pink, violet or orange, and no way to mix one. Warnings are drawn above paint. The finished colours are checked again, in light and in the dark: 8 from every danger ([how](../design-system/style.md)). For some colour-blind eyes 7 of the 15 are nearer than that already in the list; it allows them because Blocks and walls stand still.
- **Grass, moss and flowers** on painted soil: I would leave them as they are.
- **Sound:** `paint-1` and `paint-2`, once for a stroke, not for each Spot; the scraper [uses `paint-1`](../sound-direction.md). Others hear it near by.

## Every line of text

All `paint.*`, `refuse.paint` and `item.paint_pot*` stand in [the words of step 2](words-step-2.md#back-walls-and-paint), the 15 names in [the list](machines-and-building.md#the-27-colours). **The PC finds the reason itself,** for the one Spot under the frame:

| Why not | Line |
|---|---|
| Nothing there to paint; too far | none, only the broken frame |
| `Frame` | `refuse.protected.wall` |
| Edge, a boss's place, ground of a fight | `refuse.protected` |
| Sick, and later machines and traps | `refuse.paint` |
| The same colour | none |
| A wall behind a Block that hides it | `refuse.wall_block` for one Spot; a box or a roller leaves such Spots out without a word |
| None of that colour; none at all | `paint.none_of`; `paint.none` |

**From the Writer (2026-12-25), in the same table:**

| For | Key | Good to know |
|---|---|---|
| The three tools | `item.brush`, `item.paint_roller`, `item.scraper`, each with `.card` | **Paint roller,** never only "Roller", wherever a thing is named: the Snow Roller is a weapon. On the card of colours, `paint.roller` stays "Roller" |
| Where they come from | `for.paint_pot`, *A pot of paint, if you have none* | Not "with your first pot": a lost one comes with the next. [The test for "What is this for?"](ticket-ask-crumb.md) wants a source for every Item, and no table names one for these three. So each needs its **own line** there, in 2K-4 |
| First hints, each once | `help.paint_bag`, then `help.paint`, then `help.paint_colour` | The tools come to lie behind the quick bar (`Bag.Lay`), so the first one points at the bag. It waits while the brush is still in `Owed` |
| No danger colours | `paint.danger`, once on the card | It names the four, as none of them is to be seen there |
| "9 of 12" | `craft.have_of` | From step 1 |

## Slices and proofs

Write the failing example first.

| Slice | Needs | What to prove |
|---|---|---|
| **2K-1 · Two bytes** | #89 merged | The whole table of [section 2](#2-what-becomes-of-it). Paint 27 is read, 28 and any coating are not. A Chunk of version 1 opens bare, one of 2 comes back equal, one of 3 is refused. File of the version before: World and character open. Save it untouched, whole and only what changed: every Chunk is version 2. The 27 rests come back from the character's file, from a visitor in the World and from the Host's message. Files, ground and messages have their whole new shape. A fight broken off by a crash over a painted floor: the floor comes back painted. No number in `MadeWorldTests` changes. A real World without paint grows by less than 40 bytes a Chunk |
| **2K-2 · The rules** | 1 | What takes paint, by a table over every `BlockKind`, `WallKind` and shape. Distance 5.0 yes, 5.01 no. Roller on a floor's edge: 6 walls, no floor. One pot and 31 Spots: 30, the lowest row first. 30 of the same colour: nothing taken. Scraper with no pot. A favourite stays shut |
| **2K-3 · Host and Guests** | 2 | The tables of sections 6 and 9. A stroke of 81 Spots is one request and one `Painted`. No loose ground and no room looks again after a stroke. A forged window, colour or side is refused. 16 presses in a second after the saved ones: `TooFast` in the stroke's own answer, and the Guest's picture is right again. A stroke across two Chunks, one of them not sent: `Changed`, nothing is painted on either side, and not one byte of what is there. The same stroke by the Host's own player: painted. Join, leave and come back with 17 left in a pot |
| **2K-4 · Pot and tools** | 2; [2J](ticket-peg.md#slices) 3, and 5 for the reward for the door | First pot from the shop, from the door, from the ground: three tools, once. Full bag: tools owed, later in the bag. Brush thrown away, next pot: a brush, no second roller. Brush, roller and scraper each say `for.paint_pot` as where they come from. Crumb takes no tool. With 2J slice 6 together |

**Plant** (for `tools/rules/breaks`), at least these:

| Slice | Mistakes |
|---|---|
| 1 | Paint left out of `Equals` · the wall's paint read as the Block's · `Dug` takes the wall's paint too · falling sand wipes the wall where it lands · `ReadGrounds` without paint · version 1 no longer read · a Chunk read as version 1 is remembered as saved |
| 2 | Paying for the same colour · the roller pays 9 always · a Spot behind a full Block takes paint · pot opened at rest 1, not 0 · the scraper gives one back |
| 3 | The answer's bits shifted by one row · `Painted` goes to whoever has only one of the Chunks, uncut · a waiting stroke is not laid over the Host's word · the painter hears their own `Painted` · the rest of the pot is not told · a stroke too fast gets the general `Done` · the answer paints air · a no throws away a later dig |
| 4 | The tools at every pot · no room, and the tools are gone · a pot of colour 13 is sold |

**1 to 3 do not wait for Peg.** Until the pot can be bought, tests put it into the bag.

## Not in this ticket

- The card, the frame, the drawing and the sounds in Unity.
- Coatings (5a), the 12 deep colours and mixing at the Workbench (6), *Paint Thumb* (6), dyes and coats (4).
- Furniture, doors, carts.
- Taking back a stroke that is laid. Nothing in the game has that; the colour before can be painted again.

## Still open

Question 4 is settled by the Writer, 1 and 6 by the Producer (2026-12-25): furniture takes paint with the coatings in 5a; the numbers stand under "What is there already".

| # | Question | Who | What I would do |
|---|---|---|---|
| 1 (settled) | [The sheet](machines-and-building.md#paint-step-2-coatings-step-5) lets paint go on furniture too, step 2 says Blocks and walls. When? | Producer | With the coatings in 5a. A `Thing` has a colour already, so it needs no new bytes for a Spot |
| 2 | Scraper: one Spot, or 3 × 3? | whoever plays first | One. If going back to bare is a chore: 3 × 3 |
| 3 | The look in section 10: strength at most 10, dull walls, plants left alone | Art Director | A picture of one room in six of the colours, by day and by lamp light |
| 4 (settled) | The missing lines | Writer | They stand in [the words](words-step-2.md#back-walls-and-paint) |
| 5 | Three tools are three places in the bag. Too many? | UI/UX, after the first play | Leave it: each is picked by its number in the quick bar, and nobody has to carry them |
| 6 (settled) | Numbers for Items, messages and versions | Producer | At the merge |
