# 2L · Nobody Home

You go into a lit house in the evening, and the door shuts. Hit its stove, or move in. When it sits down, it is yours.

Written 2026-12-25 by the Game Director (AI), for the Lead to read before it is built. For [step 2](step-2.md), row 2L. **Rules only, no engine, tests first.** Nothing is built or played. **GD** marks what no sheet said and I settled here; those are first guesses.

**The sheets, and which one wins:** [the crooked house](crooked-house.md) for the room, the clocks and the house afterwards; [the numbers](bosses-and-their-weapons.md#10-the-attacks-of-steps-2-to-4-in-numbers); [Fetch and the chair](boss-fights-meadow.md#nobody-home-what-was-missing); [the idea](bosses-and-their-weapons.md#nobody-home--stage-1--the-early-surprise--700-health); [the pair of hooks](boss-rooms.md#nobody-home). [Mob numbers](mob-numbers.md) has none of its own.

**The screens** are drawn: [Nobody Home: the fight and the house](screens-two.md#nobody-home-the-fight-and-the-house-step-2-ticket-2l). Its ten points are in here, marked **S1** to **S10**.

**Columns and rows** are those of the crooked house: column x is X + x, row y is 191 + y in the larger World. X is the house's leftmost column.

## What is there already

Read on `next-playtest` at 5c129920.

| For | Use | Note |
|---|---|---|
| Begin, who fights, lost, left, joined | `BossFight` | Its place: the body's middle in columns 2–17, rows 0–7 |
| Health for one to four, first attack, rests | `Boss.HealthFor`, `Boss.FirstAttack`, `Rest`, `RestBelowHalf`, `Margin`; `BossFight.Grown` | No copies |
| Not three times the same, everybody in turn | `BossTurns` | `HushChooser` shows how |
| An attack that every PC plays by itself | `BossStrike`, `DangerStrip`; orders as in `HushOrders` and `UncleOrders` | Test each with `Strikes.WhatHurtsWasWarnedAndWhatIsWarnedHurts` |
| Telling everybody | `WorldHost.SetBoss`, `BossAttacks`, `SetBossParts`, `SeeBossPart`, `BossLost` | The messages exist. No new request is needed |
| The stove door on a thread | `SeeBossPart(..., holdsThread: true)`, `HoldersOf(ThreadEnd.OnBossPart(...))` | As Great-Uncle Gulp's bulge |
| Soot | `MothFan` with a `FanShape` | A Porch Light's swarm then stops soot too |
| The shutters | `WorldHost.BossFightsOn` with the two gaps, then `Frame` Blocks in them | See slice 1. They go by themselves, also after a crash |
| Waking after a loss | `WorldHost.StartAgain(players, lamp)` | Lamp: the nearest lit one to the house |
| What lasts | `WorldBosses`: `IsBeaten`, `IsStillToLeave`, `HasLeft` | "Won, but the house is not turned yet" is just `IsStillToLeave` |
| Gifts | `BossPrize`, `WorldHost.GivePrize` | Trap: see slice 8 |
| The house | `MeadowDrawings.CrookedHouse`, `WorldMaker.CrookedHouseIn` | Internal; the Plan does not name the house by itself |

**Not on `next-playtest` yet:** built back walls (#89) and rooms (#90). Only slices 7 and 8 wait for them. `UncleSlurp` shows how a PC lets a boss move its own player, `LittleUncle` how it stands on something that is no Block.

**From the Producer:** the boss's number, all Items, any new object, message version and World file version. This ticket takes none.

## 1. The door shuts

| Rule | Number | Source |
|---|---|---|
| Which house | The one of this World, both ways round. A World without one has no fight | [ticket-meadow.md](ticket-meadow.md) |
| It lives | From the start of the Dim to its end, until it is beaten. Chimney smoke in the last 180 s of the Bright, a lit window in the Dim: every PC works both out from the clock and `BossState` | boss-fights-meadow.md |
| It wakes | A standing player with their middle from 4 to 16. If they are in there when the Dim begins, then at that moment | crooked-house.md; step-2.md |
| After a lost or left fight | It wakes at any hour. **GD:** this is saved, as one byte in the house's own part of `WorldBosses` | modes-and-together.md, Trying a boss again |
| A fight goes on into the Bright | **GD:** yes, until it ends | – |
| Nobody inside for 3 s | It is whole again and the shutters open. That can only be by leaving the game | 3 s as Old Hush, **GD** |
| All fallen | Lost. After 3 s all wake at the nearest lit lamp to the house. It is whole, and what players put there stays | `BossFight.AgainAfterLoss`; modes-and-together.md |

**The shutters are real Blocks.** Remember columns 0–1 and 18–19, rows 0–2 with `BossFightsOn`, then write `Frame` there. So threads, shots, Mobs and Ghosts stop at them without a rule of their own, a Guest who comes late gets them with the Chunk, and `BossGround` takes them away after every fight and after a crash.

1. The fight begins at once; the first warning comes 1.5 s later as always.
2. Each PC whose own player stands in a gap moves them to the nearest clear floor inside. The Host fills a gap when no body is in it, and not before.
3. What players had put in a gap lies there as a thing, as `WorldHost.MakeRoom` does it.
4. **From outside:** a PC whose own standing player walks against a shutter while the house fights moves them to column 2 or 17, or the nearest clear floor from there. Walking, not only touching: nobody is pulled in who just stands beside it. Then they are in the fight (`BossNews.Joined`).
5. **From inside** nothing leads out. The Host refuses the *Long Thread* and going home while somebody is in the fight, if they exist by then.
6. **GD · No new Mob comes inside** while it fights. One that is in there stays and can be beaten.
7. **S3 · A line for whoever is outside:** `help.home_in` shows on a PC whose own standing player is outside, on the floor within 3 Blocks before a shutter, while the house fights. It is gone with the first step inside. Nothing is sent.
8. **S4 · The view** stands still and shows the whole house for whoever is in the fight, the same in a mirrored World. A PC works it out from `BossState.Place`, never from its player. It follows again when the fight is over.
9. **GD · Blocks:** furniture and Platforms may be put down in the fight. A solid Block is refused inside (`BossFills` with the whole inside). A Slam breaks placed Blocks and Platforms that stand there: they fall as things. Furniture never breaks.

**Plant:** it wakes with the middle at 3 · it fills a gap with a body in it · the Dim that begins with somebody inside does not count · the line stands there while the house is quiet · the view follows a jump.

## 2. The stove, its health and the Slam

| Rule | Number | Source |
|---|---|---|
| Health | 700, 933, 1,400, 1,866 for one to four | balance.md; `Boss.HealthFor` |
| Joined late | The same share of the larger health; never less | `BossFight.Grown` |
| What can be hit | The little door, 1 × 1 at (5,0), only while it is open. **GD:** shut, a blow does nothing and gives no Light | crooked-house.md |
| Open after an attack | Slam 1.2 s, Gust 0.8, Cough 2.5, Fetch 1.0; each once, after the attack | the numbers |
| Held with a thread | 2 s more, once for each opening, however many hold it. Somebody must hold when the time runs out, and it shuts when the last lets go | the numbers; **GD** for "once" |
| Then | Rest 1 s, below half 0.8 s. The rest begins when the door is shut | `Boss` |

- **The door is a Boss Part only while it is open.** Set it, see it with `holdsThread`, take it away again: all threads on it end by themselves, and a Guest who joins sees it from the list. Take the next part number for each opening. The boss himself has no box, so one swing hurts once.
- **What comes next (GD where no sheet says it):** any of Slam, Gust and Cough, and Fetch below half. Never a Slam after a Slam, never the same three times. After three attacks without a Gust comes a Gust. Below half, after two without Fetch comes Fetch; if both are due, the Gust first.

**Slam:** warning 1.0 s, 40 (heavy), hurts for 0.15 s, once each.

- It hurts columns 2–17 from the floor to 0.5 above it, less `Boss.Margin` (**GD** for 0.5).
- **GD: also 0.5 above the sliding set, wherever it stands.** Otherwise its top is the one place where neither Slam nor Gust reaches you, and the fight is won by standing on a table. The answer stays the sheet's: be in the air, by a jump or a thread.

**Plant:** the shut door can be hit · two holders give 4 s · the Slam spares whoever stands on the set.

## 3. The Gust

| Rule | Number | Source |
|---|---|---|
| Warning, damage | 0.8 s, 20 once each | the numbers |
| The set | 4 wide, 2 high, 16 Blocks at 10 a second, so 1.6 s | crooked-house.md |
| Its left edge | 0 to 16, or 16 to 0 | crooked-house.md |
| Which way | First to the right, then always from where it stands, so it never jumps over | crooked-house.md; the turns **GD** |

- `BossStrike`: warned is columns 2–17, rows 0–1. Hurting is the piece of the moving set inside 2–17.
- **Hit from the side:** 20, and that PC carries its own player along with the front until the set stops, always wholly inside the room. A jump ends it. No second hit, no crushing.
- **On top:** the set carries them unharmed, as a Platform that moves. Each PC works out its place from the order and the Host's clock.
- At rest, and while the house is calm, it hurts nobody.

**Plant:** a rider is hurt · the carried body ends in the wall · the second Gust goes to the right again.

## 4. The Cough

Warning 0.7 s; three soot balls, 60 degrees wide, 5 Blocks far, 9 a second, 20 once each (the numbers).

- **GD:** they leave from (5.5, 0.5) at 0, 30 and 60 degrees above the floor, to the right, each 0.4 across as a Moth Lamp's moths. So they reach column 10 at most.
- Every PC makes its own `MothFan` from the order. It stops at Blocks and at the shutters, not at furniture.
- The door opens as the last one is gone, 0.56 s after the first left.

**Plant:** they fly 9 far · a player is hurt by two of the three · the door opens already in the warning.

## 5. Furnishing: three clocks, one after another

The rules are [those five](crooked-house.md#when-the-door-shuts). Exactly:

| Rule | Number |
|---|---|
| What counts | A light, a table, a chair: the flags `IsRoomLight`, `IsRoomTable`, `IsRoomChair` of #90, so that fight and room never differ. Until #90 is in, `Lamp`, `LampPost`, `PearlLamp`, `PaperLantern`, `Table`, `Chair`. A fetched bench is a chair, a barrel a table. All of the thing stands inside |
| Whose turn | The one that has stood longest of a kind that has not counted. Those from before the fight come first, in the order lamp, table, chair, then from the left (**GD**) |
| Its clock | 10 s, from 0 when its turn begins, also if it has stood for minutes |
| It counts | A third of the **full** health, rounded up, once for its kind: 234, 311, 467, 622 |
| All three have counted | The house is won, whatever health is left |
| Gone, or fallen because its ground went | The turn goes on to the next, from 0 |

**What a Gust tips.** The front meets a thing when it reaches the middle of it. To the right that is (c − 4) / 10 s after the slide begins, to the left (16 − c) / 10, never before 0: for a lamp in column 8 (c = 8.5) 0.45 s.

- In that moment somebody must have their feet within 2 Blocks of the middle of its lower edge, straight, height included. A Ghost counts, with the lower edge of its body.
- Nobody there: it lies until the Gust ends, and if it was its turn, its 10 s begin again then. It keeps its turn. What has counted stays counted.
- **GD: at most three things are watched,** for each kind that has not counted the one that has stood longest. All others only rattle in the picture.

**S1 · The light on the floor is the rule.** Under the thing whose turn it is, on the floor it stands on, exactly 2 Blocks to each side of its middle. Picture and Host read the same number, and neither has one of its own. That holds for a player's thing and a fetched one.

**S2 · Three signs on the bar,** lamp, table, chair, from the moment the first kind has counted. They read the Boss Parts for what has counted, so whoever joins late sees them at once.

**What a Guest hears:** a Boss Part for the thing that glows, for each kind that has counted, and for each that lies. Kinds of parts are the house's own numbers. No clock is sent: the glow says enough, and the Host decides. Each PC fills the glow from the moment it hears of that part, and does not begin again when the list comes anew with the same part in it. For whoever joins in the middle it then fills too late: that is only the picture.

**Alone:** lamp 8, table 9–10, chair 11: from column 9 or 10 one player guards all.

**Plant:** the three clocks run together · a tipped thing loses its turn · after a friend joined, three things leave some health and the fight goes on · the light on the floor is 2.5 wide · the signs show before anything has counted · the glow begins again whenever another part changes.

## 6. Below half: Fetch and the chair

**Fetch**

| Rule | Number | Source |
|---|---|---|
| Warning, damage | 0.8 s, 20 | the numbers |
| Falls in | 0.3 s, as Great-Uncle Gulp's pips | `Uncle.PipFalls`, **GD** |
| How many | One; two with three or four players in the fight | boss-fights-meadow.md |
| Where | 2 × 2 under the ceiling, at the column of the player who is meant. **S5: all of it in columns 8–15,** so its left column is 8 to 14, and nothing lands before the stove. If a thing stands there, the nearest free floor in 8–15, else in front of it | crooked-house.md; screens |
| Two at once | The second at the next player, but the left columns 4 or more apart, so that a way is left. **GD:** if the first is at 11, no second fits: then the first goes to 10 or 12, whichever is nearer to its player, at a tie 10 | crooked-house.md |
| What | **GD: first the hen house, once.** Then the bench if no chair has counted, else the barrel if no table has. Then letter box and hen house in turn: these two count for nothing. Two at once are the next two of this row | boss-fights-meadow.md; order **GD** |
| At most | **GD:** two stand at once. When a new one comes, the older one that has not the turn flies out by itself | – |

- **S6 · The thing that has the turn cannot be hit.** While a fetched thing glows, and in the moment it lies tipped, the Host gives it no body (`SeeBossPart` with null): blows and shots go through it, it does not move, and there is no Light for it. All other fetched things can be hit.
- **Hit one of those, and it flies out of the door:** any blow or shot, once. The order running then is over, the room tilts for 3 s and the stove is open for these 3 s, 2 more with a thread.
- **GD · The tilt** draws every standing player to the right at 3 a second, less than a third of their speed, and hurts nobody. No furniture tips in it: whoever plays well is not punished.
- A bench or barrel that still waits for its turn, or has had it, is gone when it is hit out; what it had earned stays.
- Fetched things are Boss Parts, no objects: nobody can pick them up, and they are gone when the fight ends.

**The chair**

- E on a standing chair or a bench, within reach, also as a Ghost. **GD:** a use of an object as any other; whether today's request can say it, the Lead decides.
- The house holds its breath for 2 s: once for each player and once for each chair in a fight. It works from the first moment, not only below half.
- **GD:** the calm is an order of its own. The order before is over with it on every PC: nothing warns, slides, falls or hurts. After it comes the rest. The set stops where it is; the next Gust takes it on the same way to its end. The clocks go on: it is the players' best moment.
- Sitting ends by moving, jumping or being hit.
- **S7 · "Sit down" shows only while it can still calm the house.** The order for the calm names the player and the chair, by its Spot. For whoever joins later the Host also keeps a Boss Part for each calm, with the same two. During the fight a PC shows `help.sit` only if its player is in none of them and that chair is in none. Outside the fight a chair says it as always.
- **GD:** at most four calms in a fight, so that the parts always fit: door, set, three kinds, two fetched, four calms are 11 of 16.

**S5 and S6 for one player alone, on paper.** The Stray Hand does about 30 a second.

| Question | Answer |
|---|---|
| Can they reach and guard it? | Yes. The nearest thing has its middle at 9, so from column 7 to 11 it is guarded, and from 7 the blade still reaches the stove. A lamp of their own in column 8 allows the same today |
| Is Fetch still a danger? | Only in columns 8–15. Beside the stove it cannot hit. Cough, Slam and Gust still do, so that is fair |
| Does S6 take a choice away? | Hardly. Hitting a bench out gives 3 s, 5 with a thread: 90 to 150 damage. Letting it stand gives 234. Losing it by a wrong swing was only bad luck |
| Does it win by itself? | No. Bench and barrel give 468, more than the last 350, but 20 s and two or three Fetches are needed. In that time the stove alone falls to about the same |
| **What S6 would break** | With bench and barrel first, both glow at once for somebody with an empty bag, and "throw it back" never happens. **So the hen house comes first:** it never glows, the first blow throws it out, and the tilt is seen |

**Plant:** a second sitting of the same player calms again · the letter box counts as a table · the tilt tips the lamp · a shadow lies in column 7 · a blow throws out the glowing bench · the first Fetch brings the bench · "Sit down" shows at a chair that has done its work.

## 7. It sits down, and it is yours

Won when its health is 0 or all three kinds have counted. Both ways lead to the same house: [the drawing, the 104 Timber Blocks, two doors, 128 back walls](crooked-house.md#when-it-sits-down-for-good). `HouseTimber` is the World maker's; here it is ordinary `Timber`.

1. **In one step on the Host:** `BossFight.Beat`, `WorldBosses.IsBeaten`, `GivePrize`, `SetBoss` with `Beaten` and `PartHealth` 1, and ask for a save. Now it is won, whatever happens.
2. Then wait until `BossGround` has taken the shutters away and nobody's body is where a Block, a door or a lintel comes. Until then the house is reserved and its exits are open (`BossKeeps` with the whole house). **S8:** until step 3 every PC draws a pale outline where the doors and lintels come. It knows both from `BossState`: the place, and `Beaten` with `PartHealth` 1. If its own player's body is in it, it shows `home.wait`. Nothing extra is sent.
3. **In one step:** write the Blocks, doors and back walls, put each missing piece down, call `HasLeft`, and end the reservation (`BossKeeps` with nothing). Tell the rooms. Last of all `SetBoss` again, the same but with `PartHealth` 0.
4. Missing lamp, table or chair: its drawn place, else the first free floor from the left in columns 3–16, else a thing on the floor. The players' own things stay where they are.
5. An opened World with `IsStillToLeave` begins at 2, with `PartHealth` 1. With `HasLeft` nothing is ever written there again, and `PartHealth` is 0.

**S9 · What tells a Guest's PC that it has sat down: `BossState`, which is sent anyway. No new message.** The house has no Boss Part of the kind that `PartHealth` is for, so in `Beaten` that number means: 1, it still has to sit down; 0, it sits. `SetBoss` tells a change between none and some at once (`IsOnlyHurtSince`), and tells it to whoever joins. A PC shows `home.yours` only when it **hears 1 become 0**. The first state after joining or opening is no change, so it shows nothing. The Blocks go before it in the same step, so the house stands when the line comes.

**Order matters:** if the doors are written before the shutters are back, `BossGround` later takes them out again.

**What a room says then:** 128 Spots, 8 high, eight of eight, free. Crumb may move in ([2G](ticket-crumb.md)).

**Plant:** the prize comes twice when saved between 1 and 3 · the house is written again on opening and covers what players built · a missing chair replaces the player's own · whoever joins afterwards reads `home.yours` · the outline stays after the house sits.

## 8. What it gives

| What | Number | Source |
|---|---|---|
| House nails, for each who took part | **GD: 12.** A piece takes 1 nail and 6 timber, so two of each of the six pieces we have. In step 2 the fight comes only once in a World, so it must be enough | crafting-and-home.md: 1 nail, 6 timber |
| The *Latchkey* | Each character's first win, once in their life | bosses-and-their-weapons.md |
| House furniture | Six pieces at the workbench: door, table, chair, bed, chest, lamp. They do and count what the Timber ones do | filling-gaps.md, Furniture in themes |

- **The trap:** `BossPrize` always calls `BossGifts.Offer`. With no weapon on offer that gives everybody 8 more of the material, and it settles the cards still open from another boss, so a player loses their choice. An empty list must offer nothing: no 8, no cards touched, with a test for each. Do not write "4" to make it add up.
- **S10 · A full bag:** what has no room goes into `Owed`, as always, and the player reads `quest.reward_owed`, the line for a Quest's reward. Once for each win, not once for each nail.
- **The Latchkey's effect** is its own small slice: hold Heal for 3 s to go to your own bed. In the code there is no going home by holding Heal and no "bed slept in last" yet. Until there is, it is given and does nothing: then its text must not promise it.

**Plant:** a Ghost gets nothing · whoever joined after the win gets nails · the second win of a character in another World gives a second Latchkey · with a full bag no line comes.

## Host, Guests and saves

| Question | Answer |
|---|---|
| **The Host decides** | Waking, what comes next, who is meant, the stove's health, whose turn it is, what tips, what counts, the win, the house |
| **Each PC, for its own player** | Whether they are hit, carried, drawn or let in; standing on the set. It sees that from the order and the Host's clock |
| **A Guest who joins in the middle** | Gets `BossState`, the parts (open door, glow, what counted, what lies, what was fetched, who sat where) and the shutters with the Chunk. Not the attack that runs: as with every boss, the next one is their first. **So the set needs its place:** a Boss Part, told when it comes to rest (**GD**). They stand outside, and walk in |
| **A lost connection** | They stay counted in the fight; back with the same number, they walk in again |
| **Saved** | Won or not, on which day, whether the house was turned, whether it was met before. The shutters' ground |
| **Not saved** | The fight, its health, clocks, fetched things. An opened World has a whole house and open doors |
| **Old Worlds** | No house, nothing changes. The new byte is missing in files of before: then it was never met |
| **Which house** | Find it by the World's Plan, once when the World opens, and check it against the drawing. If a later game draws the Meadow anew from the seed, an older World's house must still be found: test it with a saved one |

| Players | Health | A share | Fetch | What to test |
|---|---|---|---|---|
| 1 | 700 | 234 | 1 | Falls: lost at once. All three guarded from one place |
| 2 | 933 | 311 | 1 | One guards, one holds the door. A Ghost guards |
| 3 | 1,400 | 467 | 2 | One comes in after the first thing has counted |
| 4 | 1,866 | 622 | 2 | All in the air in a Slam: two on hooks, two on them. Four sit down once each |

## Every line of text

All stand in [the words of step 2](words-step-2.md#nobody-home).

| Where | Keys | For whom |
|---|---|---|
| The door shuts | `home.name`, `home.start` | Whoever is in the fight, also who joins later |
| A kind has counted | `home.likes_light`, `home.likes_table`, `home.likes_chair` | All in the fight. From the Boss Part that says so |
| A Gust tips the thing whose turn it is | `home.tipped`, once in a fight. Counting that stops for any other reason has no line: you see it | All in the fight |
| Refused | `refuse.home`; a shutter `refuse.protected.wall` | Who asked |
| Lost | `home.again`; from a quarter on also `home.lost.quarter`, `.half`, `.most` | All in the fight |
| Won, step 1 of section 7 | `home.won` | Everybody |
| Outside, before a shutter | `help.home_in` (with the Writer) | Whoever stands there |
| Step 2, as long as a body is in the way | `home.wait` | Whose body it is |
| Step 3 | `home.yours` | Everybody, once. Not on joining or opening |
| Nails or *Latchkey* had no room | `quest.reward_owed` | Whose bag it is |
| Things | `item.house_nail`, `item.latchkey`, `item.house_door`, `_table`, `_chair`, `_bed`, `_chest`, `_lamp`, each with `.card` | |
| The chair, the notebook | `help.sit`, `mob.nobody_home` | |

## Slices and proofs

Write the failing example first. Each slice has its Host and Guest, a join and a reopening.

| Slice | Needs | What to prove |
|---|---|---|
| **2L-1 · The door shuts** | the World of 2b, the clock | Middle at 3.9 no, 4 yes, at both doors. In the Bright no; after a loss yes, also after reopening. Dim begins with somebody in column 9. A body in a gap: filled only when they are gone. A friend walks in from both sides; one who only stands there stays out. A thread and a shot stop at the shutter. Crash in the fight: no shutter after opening. Mirrored World. **S3:** the line at 3.0 Blocks, not at 3.1, not inside, not when the house is quiet. **S4:** the view is the same with the player in column 2 and 17, on the floor and on a hook, and holds all of columns 2–17, rows 0–7 |
| **2L-2 · Stove and Slam** | 1 | Health for one to four, joining at half. Door shut: no damage, no Light. Hold to the end: 2 s more, once. A thousand choices keep all rules of the order. Slam: floor and set hurt, a jump and a thread do not. A placed Platform breaks |
| **2L-3 · Gust** | 2 | Left edge at 0, 0.8 and 1.6 s, both ways. Jump, ride, be carried to the wall, jump free. Four players, one hit each. Host and Guest see the set at the same place |
| **2L-4 · Cough** | 2 | Column 11 is safe. Beside the stove one hit, not three. A swarm of moths stops one ball |
| **2L-5 · Furnishing** | 3 | All [checks for the fight](crooked-house.md#checks-for-the-fight). Feet at 2.0 guard, at 2.1 do not. A Ghost guards. A lamp in column 8 tips 0.45 s into the slide. **S1:** the light's ends are just where guarding ends, for a lamp, a table and a barrel. **S2:** no sign before the first has counted; then a Guest who joins sees the same ones as the others |
| **2L-6 · Fetch and chair** | 5 | Not at half, but below it. Bench and barrel win for somebody with an empty bag. Hit out: 3 s open, tilt, nothing tips. The calm in the warning, in the slide and in the fall ends each of them on both PCs. Third thing comes, one with the turn stays. **S5:** a thousand Fetches with players in every column: always within 8–15, two always 4 apart, also with the first at 11. **S6:** blow and shot at the glowing bench: still there, no Light, its 10 s go on, the shot flies on; at the hen house: out. The first is the hen house. **S7:** after a calm the line is gone for that player at every chair and for all at that chair, also for a Guest who joins then; a second player at a second chair still has it |
| **2L-7 · Yours** | 5, #89, #90 | Both ways to win give the same house. All [proofs of the room](crooked-house.md#when-it-sits-down-for-good). Close the World between the win and the house, and reopen it. Build something in it, reopen: untouched. Somebody stands in the doorway. **S8:** outline from the win to step 3, both ways round; only whose body is in it reads `home.wait`. **S9:** a Guest sees 1 become 0 once, after the Blocks; who joins before it reads the line, who joins after it or opens the World does not |
| **2L-8 · Gifts** | 7 | 12 nails, not 20. Old Hush's two cards still lie open afterwards. Full bag: owed, and **S10** the line once. A Ghost gets theirs. The six recipes; House door, lamp, table and chair make a room |

**1 to 6 can be built now,** beside #89 and #90. Slice 5 takes over their flags when they are merged.

## Not in this ticket

- The picture, the sounds and everything in Unity.
- Its pair for Very Hard, the kite *Little House*, the trophy, achievements.
- The house that comes to you by itself (step 5).
- Fighting it again.

## Still open

| # | Question | Who | What I would do |
|---|---|---|---|
| 1 | Bosses are fought again through a lamp in their place, for 5 lamp oil. Here the place is somebody's home by then. Where does its memory lamp stand? | Level Designer, later | On the path before the house. Not in step 2; hence 12 nails |
| 2 | Going home with held Heal and the own bed: which ticket builds it? | Producer | With beds; until then the *Latchkey* waits |
| 3 | House furniture: objects of its own, or a skin on the Timber ones? 16 pieces in many themes will come | Lead | A skin, if it can be said once for all themes |
| 4 | May the request for using an object also say "sit"? | Lead | Yes, no new request |
| 5 | Lines for waking and sitting down, *Latchkey*, House nail, six pieces, "not while the house fights" | Writer | **Written:** [below](#every-line-of-text) |
| 6 | Sounds for Fetch, the flying out, the tilt and the held breath: the [list](../sound-direction.md) has none | Sound Composer | – |
| 7 | The set and the glow need a look at the warning colours, also inside a small room | Art Director | – |
| 8 | To try first in play: 30 s alone, whether the stove alone is too slow, the Slam on the set, 3 a second in the tilt, 12 nails, whether one player can guard through a Gust without taking its 20, whether standing beside the stove is too safe in a Fetch | whoever plays first | – |
