# 2T · The Lost Postman

He throws letters. Bat them back, or carry one to its door and he thanks you. Another letter is a map to a chest. His bag, *Returned Post*, writes an address, and every shot finds it.

Written 2026-12-25 by the Game Director (AI), for the Lead to read before it is built. For [step 2](step-2.md), row 2T. **Rules only, no engine, tests first.** Nothing is built or played. **GD** marks what no sheet said and I settled here; those are first guesses.

**The sheets, and which one wins:** [what he is](mobs.md#7-lost-postman--stage-3--70-4--34); [his numbers](mob-numbers.md#2-the-twenty-six-we-have-in-motion); [Returned Post](weapons-and-rarity.md) and [its numbers](weapons-by-step.md#step-3); [the night](night-stall.md). Where they left a gap, this ticket wins.

## In short

- **Two ways to deal with him, both good.** Two batted letters beat him. One letter carried about 15 Blocks makes him leave as a friend, with one stamp more.
- **The door is a marked place on the ground,** made for that one letter. It is no object and is never saved.
- **The map letter carries no place in itself.** When you read it, the Host names the nearest chest that you have not opened. So a letter works in every World.
- **A shot that turns is chosen once,** when it is thrown, and says so in its `Blow`. All shots at one target share one search for the way: one for each shot would be far too slow.

## What is there already

Checked against `next-playtest` at cc152142 (Camel 42, Crumb 43, World file 11), `merge/four-hump` at 736539b8 (44, World file 12) and `feat/paint` at 3a984466 (45, World file 13). The versions for 2T come at its merge.

| For | Use | Note |
|---|---|---|
| The three letters | `FanShape`, `MothFan` | 0.4 across, so [Porch Light](weapons-by-step.md#porch-light-exactly) moths stop them without a new line |
| Keeping his distance | `KeepsFrom`, `KeepsTo`, `MobWalking.Keep` | As Seven Coats |
| Which letter of which throw | `WorldHost.PorchLight.cs`, `StopShot` and `IsSmallAndThrown` | `stoppedShots` takes the whole throw (`HurtBy.Mob(mob, state)`, Part 0) and a separate shot number, 0 to 2 |
| A letter taken out by a blow | `MothFan.Clear` | **Trap:** only tests call it. No message says yet that a blow took a moth |
| Who gets drops, and what | `TakingPart`, `MobDrops.Roll`, `BadLuck` | Twice the odds in a rare night is in no code yet: section 6 |
| Good ground for the door | `Footing` | |
| Using something up | `WorldGuest.UseUp`, `UsedUp.Is`, `WorldHost.UseUp` | Keep request `UseUp` (43). Only the Rest potion goes through `Drink` |
| Who has opened which chest | `WorldFinds.HasOpened`, `WorldHost.Gathering.cs` | Look for `ObjectKind.Chest` with `WorldObject.IsOfTheWorld`. Four-Hump's personal chests have their own keys and no place in this search |
| The arrow to the chest | `EdgeMarks` | As for a ping |
| Whom a shot follows | `Blow.Aims`, `AttackKind.Follows` | So far only for Ten Drops: `AsFarAsPossible` throws the aims of all others away |
| An address on a body | `MarksOn` in `HitMarks.cs` and `MessageKind.Marks` (132), already merged | Add the list to `Messages.WriteMarks` and `ReadMarks` together |
| The way of a flying Mob | `FreeWay` | **Not as it is:** see section 5 |

**From outside until [2R](step-2.md) is built:** whether the night runs, and the area of its plot.

**Numbers given out by the Producer.** The letter that is carried is no Item.

| What | Numbers | In order |
|---|---|---|
| Items | 143, 144, 145 | Stamp, `MapLetter`, Returned Post |
| Requests | 61, 62 | `ReturnLetter`, `TakeLetter` |
| Messages from the Host | 142, 143, 144 | `LetterTurned`, `LostLetter`, `ChestNamed` |
| `MobAct` | 26, 27 | Follows, Bows |
| `MobEnd` | 4 | Thanked |

His `MobKind` is 7, from the sheet. He needs no new `Refusal`. Keep the Camel's `MobForm` in `Messages.ReadMob`. Raise its act limit from `Along` (25) as the acts come in, and the end limit in `WorldGuest.Mobs.cs` from `OutOfReach` (3) to `Thanked` (4). Test the numbers. Raise `Messages.Version` when the messages change. Add the Items to row 5 of `SavesTests`. As [STATE](../STATE.md) says, all additions since the last game with players share `Saves.KnownKinds` 5. The names in slice 4 change the World file.

## 1. Who he is

| Rule | Number | Source |
|---|---|---|
| Stage, health, hit | 3, 70, 34 | mobs.md |
| Body | 1 × 1.8, walks | mob-numbers.md |
| Speed, sight | 4, 12 | the same |
| Warning, rest | 0.6 s, 1.6 s | the same |
| Letters | 3, over 30 degrees, at 11, 12 far | the same |
| One letter | 0.4 across | GD, as a moth |
| Keeps away | 9 to 11 Blocks | **GD** |
| Drops | 9 coins, 1–3 stamps, a letter 1 in 3, *Returned Post* | mobs.md; mob-numbers.md |

- **Why 9 to 11 (worked out):** the letters open like a fan. A player is 1.8 high. Between the middle and the upper letter there are 2.0 Blocks at a distance of 9, but only 1.7 at 8. Nearer than about 8.4, "jump between them" cannot be done.
- **On flat ground the lowest letter lands about 3 Blocks before him.** That is no fault. It is the one you may pick up.
- One throw hurts a player once, as with every fan.
- A player who comes nearer than 9 makes him back off, but at 4 against your 9. So a friend can walk up to him, as the sheet wants.

**Plant:** he throws at a distance of 5 · all three letters hurt the same player.

## 2. Bat a letter back

| Rule | Number |
|---|---|
| What turns a letter | A swing of Steel or a baton that touches it. **GD:** a shot, a flame or a note only takes it down |
| Where it goes | Straight to him, at 20 a second. It knows the sender |
| What it does | **GD:** half of his full health, 35. So two beat him |
| A Block between | The letter ends there |
| Light, coins | **GD:** no Light for a batted letter. It counts as a hit: whoever batted takes part |

**The help line teaches it:** `help.letter_bat` with the swing button, from his warning (0.6 s) and while a letter flies your way, until your first letter that went back this night. Only with Steel or a baton ready, never for a Ghost. A letter that lies within reach comes first.

**Who decides:** as everywhere, the PC of whoever swings says that it met the letter. It turns the letter at once in its own picture and sends `ReturnLetter`: which throw, which use, and one bit for each of the three letters it met. **A shot, flame or note that takes one down sends the same;** the Host sees from the use which of the two it was. For that `MothFan.Clear` says which letters, not only how many.

1. The Host works out from the throw where that letter is at that time. The use must be one that counted, still in its hit time, and reach there, with `WeaponHost.Beyond` to spare.
2. **One decision for each letter of each throw, in one place on the Host:** turned, taken down, stopped by a moth, it has hurt somebody, or it was laid on the ground. The first that comes counts; everything later gets a no.
   - **So a hit has to say which letter it was.** For a Mob, `HurtBy.Mob` in `Life.cs` gives Part 0 or 1 today, and 1 means a heavy hit. For his fan alone Parts 2, 3 and 4 mean shots 0, 1 and 2, each with the usual 34. In `WorldHost.Life.cs`, `BeHit` adds the full `by` to `HurtBefore` today. For his fan count `by.Whole` there so a throw hurts a player once. Keep the Part for `DamageOf` and the decision about that letter. A moth still stops the shot by its number as above.
   - **The throw closes 0.5 s after its last letter has ended its way** by the Host's clock (GD). Then one that is still free is laid down ([section 3](#3-carry-a-letter-to-its-door)), and no later report turns, stops or takes down any of them.
   - **A hit whose own time is before the decision still hurts,** as far back as every hit may be (`HurtsBehind`). It changes nothing about the letter.
3. The Host flies it back to where he **is** when it arrives, says `LetterTurned` to the others (which throw, which letter, turned or only taken down, by whom), and takes the health through the same code as every hit. A letter that comes back when he is gone does nothing.
4. If the Host says no, the letter is simply gone on that PC. No line.
5. **A shut door stops letters too,** as it stops every other shot: his own three, and one on its way back. One that stops there ends its way there, and may be laid down at that door.

- **Only swings can send a letter back, each letter once.** One swing may turn two at once.
- A friend whom the letter had already hit on their own PC stays hit. That is fair on both sides, as with moths.

**Plant:** one letter is turned by two players and hurts him twice · the turned letter goes through a wall · it hurts a player · the second letter of a throw hurts the same player again · one is batted after it was laid down · the letter that hit is taken for the heavy hit.

## 3. Carry a letter to its door

**What the player sees:** a letter lies on the ground, and somewhere near a small door stands all alone, with no house. Take the letter, and he stops throwing and runs after you, hopeful. Walk into the door. He bows, leaves a gift and goes.

| Rule | Number |
|---|---|
| When a letter lies there | **GD:** after a throw, if none of his lies or is carried. When the throw closes: the lowest letter that nobody turned, took down, stopped or was hurt by. It lies on the nearest good ground under where it ended |
| How long | 20 s, then he may lose another. **GD:** at most three in all |
| To take it | E beside it, within 2 Blocks. Not a Ghost. One letter for each player. **What E does first:** hand Peg the bun, then take the letter, then talk or open. The help line shows exactly that; a second press does the next. Not in build mode |
| Its door | 2 wide, 3 high, on firm flat ground, **12 to 20 Blocks** from the letter |
| Which place | By chance among those he could walk to himself from the letter. Not in the stall's plot, not where an object stands |
| No such place | No letter lies there this time; he goes on fighting |
| To hand it in | The carrier's body is in the door. No button; the Host sees it |
| Time | 45 s |

**While somebody carries it**

- He attacks nobody. He follows at 8, no nearer than 2, with the act *Follows*.
- **Nothing that fights by itself attacks him:** Helpers, moths, bells, boxes, fire that leaps. Today that is asked of the Mob's line (`IsLeftAlone`, in `WhatHelpersSee`). Here it depends on his letter being carried, and not on his act: in a jar, on a wall or in the mouth of a *Cold Nose* he has another one, and the peace holds there too (`IsAtPeace`). Without this your own Kettle breaks the peace. *The Other Boot*'s big boot falls by itself too: it passes him and hits the others, while a kick at him ends the peace. *Long Sting*'s mark does not jump to him.
- A player who hits him ends it: he snatches the letter back and fights. No other letter comes from him. Beaten, he drops as usual.
- The carrier may dash, swing, fight and be hit. The letter is no Item, takes no place in the bag and cannot be thrown.
- **Friends are told not to hit him:** `letter.friend` for 5 s, when a friend first sees him follow, also after a late join. It goes at once when he stops.
- **After dawn** he is gone, and the letter counts on. The Host keeps the carrier, the door and the time apart from the Mob, so that they outlive him. Handed in then, there is the gift, once, and no bow. A letter that nobody carries goes at dawn.
- **The letter goes back to him** when the carrier falls or leaves, the time is over, or the door's ground is dug or built on. Then he fights on, and may lose another.

**The gift, in one step on the Host, the moment the carrier is in the door:**

1. The carrier and everybody within 20 Blocks of the door (`Finds.PotReach`), a Ghost too, get what he drops, **each with one stamp more**. It counts for the bad luck of *Returned Post* like a win. **The odds are those of the hour in which the letter was thrown:** a letter of the Night has the Night's 2 in 25, certain at the 25th, also when it is handed in after dawn. The count of misses is the same one.
2. If he is still there, he bows for 1.5 s where he stands, cannot be hit, and is gone (`MobEnd.Thanked`). Whether he has kept up does not matter.
3. The Host raises an event with the carrier: the achievement *Right Address* and Dot's Quest will want it.

**What the PCs hear:** `LostLetter` for him: where it lies or who carries it, where the door is, until when; or that there is none, **and then how it ended:** handed in, or lost. A PC never guesses that from the clock or the bow. It goes to all who know this Mob, always to the carrier, and to whoever comes near him or the door later. Whoever gets the gift hears *handed in* in the same step, even if they never saw him. Whoever joins afterwards hears nothing of it.

**As built (slice 3):** the 12 to 20 Blocks count from middle to middle. He looks for the way no further than every walking Mob does. A letter falls with the ground under it, and is lost under a Block that is put on it. Loose ground that comes down on it lifts it on top, as every loose thing. Whoever carries one stays here: going home says `home.letter`, also after the morning. His bow takes him off a wall, out of the mouth of a *Cold Nose* and out of a jar, which breaks. No wall takes him while he bows, even with fresh jelly of *Stay There* on him. Whoever gets the gift counts as having met him. His own `Beaten` drops keep the odds of any hour until slice 6.

**Plant:** the door stands behind a wall that nobody can pass · the Kettle bites him while he follows · a carrier who falls keeps the letter · friends 20 Blocks away get nothing · the gift comes again when the carrier walks into the door a second time · at dawn the carried letter goes with him · a lost letter is thanked for.

## 4. The letter that is a map

| Rule | Number |
|---|---|
| To read it | Use it up, as a potion. No wait |
| It names | The nearest chest that the World maker set and this character has not opened, in a straight line from the reader. One with a fixed thing counts too |
| How many | One named chest for each character in each World |
| Until | They open that chest, in whatever way they found it |
| Shown | To this player alone: an arrow at the edge, a mark at the chest |

1. **Nothing is used up for nothing.** Is a chest named already, or is none left, the Host says `NotNeeded` and the letter stays. The PC knows which of the two it is, for it knows whether one is named, and picks the line: `refuse.letter_named` or `refuse.letter_none`.
2. Reading and naming are one step. The name is told with `ChestNamed`, also when the character comes in, and with nothing once the chest is open.
3. It names and does not open: a wall, a Mob or a long way down still lies between.
4. A friend who reads a letter gets the nearest one **they** have not opened. That may be the same, and each has their own contents anyway.

Clear that character's name on a successful `OpenChest` in `WorldHost.Gathering.cs`. Opening a Four-Hump chest with `UsePersonal` (58) leaves it alone, even at the same Spot.

**Where it is saved.** Keep the character and Spot in `SavedWorld`. Leave the shared `PackedRecord` version of `WorldFinds.Pack` alone. Append a part for the names at the end of `SaveFile.RestOf`, under the version given at the merge. Keep Residents (11) before personal chests (12). Paint (13) changes the Chunks and bosses' ground. Its branch alone lacks the personal chests. Older files have no names. A Spot without a chest of the World is damage.

**As built (slice 4):** SaveFile version 21, the last part of a World. The distance counts from where the Host sees the reader to the middle of the chest; of two as far away it is the lower one, then the left one. `ChestNamed` also says whether the letter was read just now, so that `letter.named` shows only then.

**Worth (worked out from [the finds](finds.md)):** a chest is about 10 Mobs. One letter in 3, so he is worth about 3 Mobs more to somebody who goes and looks. The World of step 2 has 20 chests, so letters run dry. Then they are for selling, and for the next World.

**Plant:** a second letter takes the place of the first name · the name points at a friend's chest that a player put down · the chest was opened and the arrow stays.

## 5. Returned Post

| Start | Rest | A second | Damage | Reach | Speed | Falls |
|---|---|---|---|---|---|---|
| 0.06 | 0.34 | 2.5 | 14 | 18 | 20 | 0 |

An ordinary shot, `HandStyle.Shoot`. New is only the address.

### The address

- **The first hit writes it on that body for 5 s. Each further hit writes it again,** from the start. Only hits of a *Returned Post* write.
- Mobs, bosses and Boss Parts can have one. **GD: one for each player.** A hit on another body moves it there.
- It is a fourth list in `HitMarks`: player and until when. So it is told, forgotten when the body is gone, and known to whoever joins, without anything new.

### Which shots turn

| Turn | Do not |
|---|---|
| Every straight shot of the class Shot: *Returned Post*, *Springbow*, *Stay There* | Flames, moths and notes; the stone of *Nine Skips*; *Snow Roller*; *Ten Drops*, which have their own aim |

- **Everybody's shots turn.** Your own address first; without one, that of a friend whose target has the shortest way from you.
- **How long a way is, at the throw:** if a shot could fly straight from the thrower to the middle of the target, that straight line. Else the steps of [the search](#one-search-for-all-shots).
- **Chosen once, at the throw,** by the thrower's PC, as `Aims` of the `Blow` with one entry. A shot already in the air when the address is written flies on straight.
- No way of 24 Blocks or less: no aim, an ordinary shot.

### How it flies

1. 0.1 s straight on as aimed. So a shot over the shoulder leaves over the shoulder, and then thinks again.
2. If nothing stands between it and the middle of its target: straight there. Else to the middle of the next Spot on the way; if even that is not free, first to the middle of its own. "Nothing between" is always asked for the shot with its width, so it cuts no corner.
3. **Where the search has no step for it,** more than 24 steps away or shut in, it flies on as it flies, until one of the two in point 2 is true again.
4. **Every step is swept through the World as it is now,** also while the search is up to 0.1 s old. A Block that has just come ends it, as every shot, and so does a door that has just shut.
5. Its speed stays what it was at the start. While it follows, it does not fall. **At the start** means with what the thread gave: a *Springbow* leaves at 28, and at up to 45 from a thread. The ordinary end of a shot (`Shot.Gone`) does not count while it follows, only point 7.
6. It hits only whom it follows, and passes the others.
7. **It is gone after 24 Blocks truly flown, the first 0.1 s included.** So a *Returned Post* thrown away from a target 24 far does not reach it: at 20 a second it has a way of 26. That is right; a target 20 far it reaches. A faster shot loses more in its first 0.1 s.
8. **If the target is gone first, the shot is over at once and hits nobody** (GD). It could hit only the one it follows, and a paper that flies on and passes everybody looks like a fault.

### One search for all shots

`FreeWay.Towards` looks at up to 2,665 Spots and gives **one** step. Four players may have 32 shots in the air at 20 to 28 Spots a second. That would be 640 searches or more each second, over a million Spots.

**So search once from the target outwards,** 24 steps in four directions: at most about 1,200 Spots, each with its number of steps. Every shot at that target reads its next Spot there. Search again when the target is in another Spot or a Block in the area changed, at most 10 times a second. One class of its own, for this and for whatever turns later. A solid Block of any shape and a shut door are closed; a Platform is open.

**As built (slice 5):** `ShotWays` is the search and picks the aim, `Shot.Follow.cs` flies, `HitMarks.Write` keeps the address. Not in the text above, settled here:

- The Host keeps an address 1 s longer than it counts, for a use that is still on its way. Every question looks at `Until`.
- Whoever has an own address on a body that their PC sees follows that one or nobody: a friend's does not step in when the way is too long.
- The Boss Part that belongs to a boss loses its address when it breaks.
- If the next Spot has been closed since the search, the shot flies into that Block.
- It is over after 4 s at the latest: a thread can take almost all of its speed.
- It passes a letter, a stuck flame and a ball of the Snow Roller too: the Host refuses such a hit.
- A Gulp's gate, a weak back and the push of *Stay There* still go by where and which way the shot was thrown, also when it came from behind. That is easy to understand, and the Host can check it. **Question for the first playtest:** does that feel wrong to anybody?

### What the Host asks

- **At the use:** the aim stays only if the weapon's shot can turn and that body has an address at that time, anybody's. Otherwise the aim goes, and it is an ordinary shot. Never refuse the use for it. **Then the thrower hears it too:** today `Used` goes only to the others. When the Host took the aim away, it sends `Used` to the thrower as well, and their PC flies that shot from the throw on as an ordinary one. Or theirs would follow, and the Host judge a straight one.
- **At the hit** a shot with an aim is judged as what follows. The target must be the one named. Take the smaller of 24 and its speed **at the start** times the time since, with the spare that `Follows` has today. Use the length of (`SpeedX`, `SpeedY`) from `new ShotPath(blow, power)`. That includes the thread's movement and the cap at `Power.Fastest`. Damage as always, by its own strength.
- **On other PCs** each flies the same `Blow` towards the target as it sees it. Only the thrower's PC says that it hit.

**Plant:** any hit writes an address, not only that of *Returned Post* · the address stays on the number of a Mob that is gone · the aim of a flame is kept · a hit on somebody other than the one named counts · the shot cuts the corner through a Block · the first 0.1 s is not counted in the 24 · the thrower does not hear that the aim is gone · a shot goes through a Block that came after the last search.

## 6. When he comes

Only in the Night of Lost Things, until step 3 gives him the Deep Halls. So he is in **no** list of `MobLists`.

| Rule | Number (all GD) |
|---|---|
| The first | 60 s after the stall has opened. **Trial (Producer, 2026-12-29): in a World's first Night 180 s,** so that the pairs are learned first |
| The next | 45 s after the last one was gone |
| At once | 1, also with four players |
| The last | Not in the last 60 s of the Dim |
| To whom | A player who stands on the surface within 48 Blocks of the stall, each in turn |
| Where | On the surface, by the rules every Mob appears by (`MobSpawning.MayComeAt`): off the screen, 12 from lit lamps. Not in the plot. He does not count among the Mobs near a player |
| At dawn | He walks off and is gone; a letter that is carried still counts [until its time is over](#3-carry-a-letter-to-its-door) |

- **So about six a night,** and about five in the first (worked out: the Dim lasts 540 s, and one encounter about 25).
- *Returned Post* **2 in 25, certain at the 25th**, in such a night. That is twice what its Rarity says, by [the rule for rare nights](mob-numbers.md#1-how-to-read-it). Make it one rule in `Odds`, asked with "is this a rare night". The Cross Boot wants the same. In step 3, in the Deep Halls, it is 1 in 25 and certain at the 50th, with the same count of misses.
- His letters do not move the twins, and he cannot score a pair.

**Plant:** two are there at once · the odds stay doubled by day · he appears in the plot.

**As built (slice 6):** `NightPostman` has the numbers and the places, `WorldHost.NightPostman.cs` brings him. Not in the text above, settled here:

- "He does not count" goes both ways: he takes no place among the Mobs near a player, and he comes however many are there.
- He appears on the topmost ground of a column, as the player's lamps, screen and built walls allow, and any such Spot is as likely as another.
- Nobody whose turn it is can meet him (no free Spot, too far, fallen, stood still for 2 minutes): the next one gets him. They must be able to meet him themself, at that very Spot: a friend who can does not count for them, but every friend's screen keeps him off. If nobody can, the Host looks again every second.
- In the World that was opened again in the middle of the Night, he comes 60 s after it was opened, in the first Night 180 s, as nobody knows how long the stall has stood there.
- At dawn he is gone at once (`MobEnd.TakenAway`), at the start of the first step of the Bright: no fire can still beat him, and a carried letter counts on. Walking off is the picture's.
- A house that fights lets him in no more than any other Mob (`WorldHost.LeftByTheHouse`).
- The doubled odds go by the Night at the moment he is beaten, and for a letter handed in by the Night at its throw. They are his alone: every other Mob keeps its odds in the Night.

## Host, Guests and saves

| Question | Answer |
|---|---|
| **The Host decides** | Him, his throws, what a returned letter does, where letter and door are, the gift, the named chest, the address |
| **Each PC, for its own player** | Whether a letter hurts them; whether their swing met one; whom their shot follows, and that it hit |
| **A Guest who joins in the middle** | Hears of him, of his letter, of all addresses, and of their own named chest. A throw that is in the air they do not see, as with every Mob |
| **A lost connection** | A carried letter goes back to him. The named chest stays |
| **Saved** | Named chests, and what is in bags. **Not:** he, his letters, doors, addresses |
| **Old Worlds** | The map letter works there too. Without a stall there is no night, so he does not come |

| Players | What to test |
|---|---|
| 1 | Both ways, from the first throw to the drops |
| 2 | One is meant, the other walks up. Both swing at one letter at 150 ms and 2% loss: it turns once. One writes the address, the other hits round a corner with a *Springbow* |
| 3 | One carries, one falls, one stands 21 Blocks from the door |
| 4 | 32 shots follow one target through a house while Blocks are dug: at most 10 searches a second |

## Every line of text

Written on 2026-12-25; the text itself stands only in [the words of step 2](words-step-2.md#the-lost-postman). Three names are new: `item.map_letter` was `item.letter`, so that nobody takes it for the letter with the door; `refuse.letter_named` and `refuse.letter_none` were `letter.one_first` and `letter.none_left`, as every line for a refusal is a `refuse.` key.

| Key | It says | When |
|---|---|---|
| `mob.lost_postman` | His name | As for every Mob |
| `item.stamp`, `item.map_letter`, `item.returned_post`, each with `.card`; the last also `.trick` and `.more` | The card of the map letter: read it, and it marks a chest near you | In the bag |
| `help.letter_bat` | Hit a letter back | From his warning on, until your first that went back this night |
| `letter.friend` | Do not hit him | A friend first sees him follow a carrier, 5 s |
| `help.letter_take` | Take it, and that its door is near | Near one that lies there, every time: one line does for both |
| `help.letter_door` | Bring it to its door | While you carry it, for the first 5 s |
| `letter.thanks` | He thanks you | Handed in; all who get the gift |
| `letter.back` | He has it back | Time over, its door is gone, or somebody hit him. For the carrier |
| `help.letter_read` | Read it | With the map letter in the hand |
| `letter.named` | A chest is named; follow the mark | 5 s |
| `refuse.letter_named` | Find that chest first | `NotNeeded`, and one is named |
| `refuse.letter_none` | No chest here is left for you. Try another World | `NotNeeded`, and none is named |

**The screens are drawn:** [six pictures and their rules](screens-two.md#the-lost-postman-step-2-ticket-2t). The Producer accepted all seven proposals there on 2026-12-26. Two belong to the display and not to the rules: the edge of the screen gets places of its own for the door, Peg and the named chest (friends first, then the door, Peg, the chest, then the newest pings), and one row can show the letter and the bun side by side. **For the Art Director:** the lone door, the address on a Mob, the letter that lies there beside the three that fly. None in a danger colour, except the letters in flight. **For the Sound Composer:** a letter batted, the bow, the map read. [There already:](../sound-direction.md) his warning, `returned-post-throw`, `-turns`.

## Slices and proofs

Write the failing example first. Each slice has its Host and Guest and a join; slice 4 also a reopening.

| Slice | Needs | What to prove |
|---|---|---|
| **2T-1 · He throws** | – | His line equals the sheets. At 9 a player 1.8 high fits between two letters, at 8 not. He keeps 9 to 11. Three letters meet one player: 34, not 102. A moth of the *Porch Light* stops one |
| **2T-2 · Bat it back** | 1 | One: 35 left. Two: beaten, drops for whoever batted. Two players, one letter: once. A wall between: nothing. A shot takes it down only. A forged request, for a letter that is elsewhere: no. One letter has hit A, and B bats another of the same throw: both count. One is laid down, and a bat for it comes 0.6 s late: no. A hit that comes after the letter was turned, but was before it: 34, and the letter stays turned |
| **2T-3 · To its door** | 1 | A thousand grounds: the door is always 12 to 20 away, on firm flat ground, and he can walk there. Island of 5 Blocks: no letter. All ways to lose the letter. Kettle, bells and box leave him alone, and attack again once he fights. Gift at 20 Blocks yes, at 21 no, once. Bag full: owed. Handed in after dawn with 24 misses: *Returned Post* comes. Dawn while it is carried: he goes, the door and the time stay, the gift comes once; a join in between hears of them. Dawn while it lies there: gone. Handed in and lost reach every PC as what they are |
| **2T-4 · The map** | – | Nearest unopened chest, also through rock. A nearer personal chest is skipped. Opening it leaves the name alone. One is named: refused, the letter is there. None left: the same. Open it without following: the name goes. Close and reopen the World: the name is there. A file of the version before opens without one |
| **2T-5 · Returned Post** | `HitMarks` and the thread moves (merged) | Address at 4.9 s yes, at 5.1 s no. Thrown away from the target, round two corners: it hits. Way of 24 yes, 25 straight on. Thrown away from a target at 20: hits; at 24: gone after 24. A straight slanting way of 20 with 28 steps: it follows. Target gone in flight: the shot is over, nobody is hit. A Block put into its way between two searches: it ends there. A friend's *Springbow* turns, a flame does not. The Host drops a forged aim, and the shot flies straight. It goes on the thrower's PC too. A *Springbow* from a fast thread, at 45: follows, and its hit counts. Four players, 32 shots at one target: at most 10 searches a second for it |
| **2T-6 · In the night** | 1 to 3, 2R | First at 60 s, in a World's first Night at 180 s, next 45 s after the last. Never two. None in the last 60 s. 25 without the bag: the 25th gives it. A Dim without the night: nobody |

**The lands' weapons are merged. Slices 1 to 5 can begin as their rows allow. Slice 6 still needs 2R.** Row 3 owns `Weapon.cs` and `WeaponHost.cs`, so slice 5 goes to it.

**Two tables change with slice 1:** in `tools/recipes.json` the Stamp has step 4 and gets step 2, as he comes in step 2. No recipe of step 2 takes a stamp, so his card must not promise one. And [Crumb's prices](ticket-shop.md) need the stamp and the map letter.

## Not in this ticket

- The picture, the sounds and everything in Unity.
- The Night itself, the stall and the twins (2R).
- *Right Address* and its letter box (step 4), Dot's Quest (step 3), the kite *Lost Letter*, his new move after the Turning Point.
- Letters to doors that players built. A pretty thought for later: he brings the letter to **your** house.

## Still open

| # | Question | Who | What I would do |
|---|---|---|---|
| 1 (settled: yes, 15 tickets, from step 3 on) | *Returned Post* comes from luck alone, at about six Postmen a night and one night in six Dims. The Other Boot can also be bought for 10 tickets. Shall the bag hang there too? | Producer | Yes, for 15 tickets, from step 3 on, beside the Outfit piece. In step 2 leave it |
| 2 | He is stage 3: 34 a hit against 100 health. Too hard for the first night? | whoever plays first | Leave it. He warns for 0.6 s and there is one of him |
| 3 | Is 35 for a batted letter right, when the bat is easy? | whoever plays first | If he falls too fast, a third: three letters |
| 4 | Does everybody see that the letter may be carried? | whoever plays first | If not, he points at it once after his first throw |
| 5 | Do all shots passing other Mobs feel wrong? | whoever plays first | Then a shot hits the first body it meets |
