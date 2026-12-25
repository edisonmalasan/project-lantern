# 2L · Nobody Home

You go into a lit house in the evening, and the door shuts. Hit its stove, or move in. When it sits down, it is yours.

Written 2026-12-25 by the Game Director (AI) for [step 2](step-2.md), row 2L. Revised 2026-12-26 after the Lead's reading; the revision was checked against `merge/four-hump` by a reviewer: buildable. **Rules only, tests first.** Nothing here has been played. **GD** marks decisions made here for the first test.

**Sources.** Use [the crooked house](crooked-house.md) for the room, clocks and house after the win, [the numbers](bosses-and-their-weapons.md#10-the-attacks-of-steps-2-to-4-in-numbers) for attacks, [Fetch and the chair](boss-fights-meadow.md#nobody-home-what-was-missing) for the second half, [the idea](bosses-and-their-weapons.md#nobody-home--stage-1--the-early-surprise--700-health) for the two ways to win and [the pair of hooks](boss-rooms.md#nobody-home) for the ceiling.

The ten points from [the screens](screens-two.md#nobody-home-the-fight-and-the-house-step-2-ticket-2l) are marked **S1** to **S10**.

**Columns and rows** follow the crooked house. For the reserved rectangle with lower left (X, Y), column x is X + x and row y is Y + 2 + y. Row 0 is 191 in today's larger World. Count from the left in both Worlds.

## What is there already

Checked against `origin/merge/camel-2` at `569ab5c1`, including rooms and back walls.

| For | Use | Note |
|---|---|---|
| Begin, who fights, lost, left, joined | `BossFight` | Its place: the body's middle in columns 2–17, rows 0–7 |
| Health for one to four, first attack, rests | `Boss.HealthFor`, `Boss.FirstAttack`, `Rest`, `RestBelowHalf`, `Margin`; `BossFight.Grown` | No copies |
| Not three times the same, everybody in turn | `BossTurns` | `HushChooser` shows how |
| An attack that every PC plays by itself | `BossStrike`, `DangerStrip`; orders as in `HushOrders` and `UncleOrders` | Test each with `Strikes.WhatHurtsWasWarnedAndWhatIsWarnedHurts` |
| Telling everybody | `WorldHost.SetBoss`, `BossAttacks`, `SetBossParts`, `SeeBossPart`, `BossLost` | Add request **63** for `Sit`. Use the existing Boss messages for the answers everybody needs. |
| The stove door on a thread | `SeeBossPart(..., holdsThread: true)`, `HoldersOf(ThreadEnd.OnBossPart(...))` | As Great-Uncle Gulp's bulge |
| Soot | `MothFan` with a `FanShape` | Porch Light moths let it through. [A small thrown thing](weapons-and-rarity.md#hits) excludes every boss attack. |
| The shutters | `BossFightsOn` once per gap, then unplaced `Frame` Blocks | `BossGround.Remember` accumulates Spots. Preserve the back walls and tell the owning Chunks about removed objects. |
| Waking after a loss | `WorldHost.StartAgain(players, lamp)` | Lamp: the nearest lit one to the house |
| What lasts | `WorldBosses`: `IsBeaten`, `IsStillToLeave`, `HasLeft` | "Won, but the house is not turned yet" is just `IsStillToLeave` |
| Gifts | `BossPrize`, `WorldHost.GivePrize` | Trap: see slice 8 |
| The house | `SavedWorld.Plan.Reserved`, `Plan.Finds`, `MeadowDrawings.CrookedHouse` | `WorldMaker.MeadowPlaces` stamps the house into a reserved rectangle. `Plan.Houses` lists cottages. |

`UncleSlurp` shows how a PC lets a boss move its own player, `LittleUncle` how it stands on something that is no Block.

**Producer allocation.** `Sit` is request **63**. The Producer supplies the boss and Item numbers and the message and file versions at merge. Reuse the Host's message numbers and existing furniture `ObjectKind`s.

## 1. The door shuts

| Rule | Number | Source |
|---|---|---|
| Which house | The unique matching reservation in the saved Plan, also when mirrored. A World without one has no fight. | [Meadow](ticket-meadow.md), `WorldMaker.MeadowPlaces.cs` 47–48, 66–81 |
| It lives | From the start of the Dim to its end, until it is beaten. Chimney smoke in the last 180 s of the Bright, a lit window in the Dim: every PC works both out from the clock and `BossState` | boss-fights-meadow.md |
| It wakes | A standing player with their middle from 4 to 16. If they are in there when the Dim begins, then at that moment | crooked-house.md; step-2.md |
| After a lost or left fight | It wakes at any hour. **GD:** this is saved, as one byte in the house's own part of `WorldBosses` | modes-and-together.md, Trying a boss again |
| A fight goes on into the Bright | **GD:** yes, until it ends | – |
| Nobody inside for 3 s | It is whole again and the shutters open. That can only be by leaving the game | 3 s as Old Hush, **GD** |
| All fallen | Lost. After 3 s all wake at the nearest lit lamp to the house. It is whole, and what players put there stays | `BossFight.AgainAfterLoss`; modes-and-together.md |

**Find it once on opening.** From `Plan.Reserved` take a 20 × 12 rectangle with `FindKind.Hook` in the saved `Plan.Finds` at offsets (6,7) and (13,7) from its bottom left. Those are (6,5) and (13,5) in the fight. The 16 × 8 inside starts at origin + (2,2). Use neither `Houses` nor another draw from the seed.

- Before conversion, including a pending win, check only the 100 permanent `=` cells of the drawing for Frame. Ignore gaps, shutters, contents, walls and extra hooks. A new `WorldHost` already calls `GroundGoesBackNow` before anybody enters.
- After `HasLeft` (`WasBeaten` and no longer `IsStillToLeave`), skip every live building check and never stamp again. The saved hook finds still identify the location even if the player removed the roof.
- **GD** With no Plan, no match or an ambiguous match, leave the World alone. Guessing could build over somebody's home.

**The shutters are real Blocks.** Use columns 0–1 and 18–19, rows 0–2. Do the following in Host order.

1. Before `SetBoss` says Fighting, clear the two openings as below, then call `BossFightsOn` for each 2 × 3 gap. The same `BossGround` remembers all 12 cleared Spots. **GD** Clear before remembering so that a returned Block cannot also come back on a loss. Start the fight in this same step. The first warning comes 1.5 s later.
2. Each PC moves its own player out of the doorway to the nearest clear floor inside. The Host waits for each gap to be clear of bodies before filling that gap. Write full `Frame` with the Spot's current `Wall` and no placed mark. Call `Changed` for each. **GD** A shutter is temporary ground. A placed mark would make it drop on restoration.
3. **GD** Include both gaps in `IsKept` throughout this fight, starting with the closing step, even while waiting for a body. That guards digging, placing, Platforms, both wall actions and whole object footprints. `BossKeeps` only applies outside a fight and `BossFills` still permits Platforms. On loss or leaving hold the gaps until their ground is back, then release. On a win keep the whole footprint through conversion (slice 7).
4. **From outside:** a PC whose own standing player walks against a shutter while the house fights moves them to column 2 or 17, or the nearest clear floor from there. Walking, not only touching: nobody is pulled in who just stands beside it. Then they are in the fight (`BossNews.Joined`).
5. **From inside** nothing leads out. The Host refuses the *Long Thread* and going home while somebody is in the fight, if they exist by then.
6. **GD · No new Mob comes inside** while it fights. One that is in there stays and can be beaten.
7. **S3 · A line for whoever is outside:** `help.home_in` shows on a PC whose own standing player is outside, on the floor within 3 Blocks before a shutter, while the house fights. It is gone with the first step inside. Nothing is sent.
8. **S4 · The view** stands still and shows the whole house for whoever is in the fight, the same in a mirrored World. A PC works it out from `BossState.Place`, never from its player. It follows again when the fight is over.
9. **GD · Blocks:** furniture and Platforms may be put down in the fight. A solid Block is refused inside (`BossFills` with the whole inside). A Slam breaks placed Blocks and Platforms that stand there: they fall as things. Furniture never breaks.

**Clearing a place, also for slice 7.** Use the removal steps of `WorldHost.MakeRoom` (274–295) only on obstructions. Capture the object's lowest left Spot **before** removal. Return each placed Block through `Item.Dug`, preserving its wall with `Dug()`. A displaced chest spills each nonempty stack once, empties and closes, then falls as its original Thing. Use `LooseItems` throughout. Process a wide object once. Skip any object that already fell through loss of support. Tell changed ground and loose Items. Call `ObjectsChanged(Chunk.Of(it.Spot))` for each affected owning Chunk after removal, including across a Chunk edge. `MakeRoom` normally relies on the replacement object's update. A shutter is a Block and gives no such update. **GD** Leave returns on clear floor inside so a closing shutter cannot bury them.

**Mistakes to plant** · wake at column 3 · fill over a body · mark the shutter as placed · clear its wall · omit the second gap · notify only the touched Chunk · pay chest contents twice · allow a Platform while closing · search `Houses` · compare the gap to blank air · check Frame after conversion · miss the Dim starting with somebody inside · show the entry line while quiet · follow a jump.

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
| The set | 4 wide, 2 high, a full trip of 16 Blocks at 10 a second takes 1.6 s. A resumed trip is shorter (§5). | crooked-house.md |
| Its left edge | 0 to 16, or 16 to 0 | crooked-house.md |
| Which way | First to the right, then always from where it stands, so it never jumps over | crooked-house.md; the turns **GD** |

- `BossStrike` warns the union of the set's remaining positions clipped to columns 2–17, rows 0–1. Hurting is the piece of the moving set inside 2–17.
- **Hit from the side:** 20, and that PC carries its own player along with the front until the set stops, always wholly inside the room. A jump ends it. No second hit, no crushing.
- **On top:** the set carries them unharmed, as a Platform that moves. Each PC works out its place from the order and the Host's clock.
- At rest, and while the house is calm, it hurts nobody.

**Plant:** a rider is hurt · the carried body ends in the wall · the second Gust goes to the right again.

## 4. The Cough

Warning 0.7 s; three soot balls, 60 degrees wide, 5 Blocks far, 9 a second, 20 once each (the numbers).

- **GD:** they leave from (5.5, 0.5) at 0, 30 and 60 degrees above the floor, to the right, each 0.4 across as a Moth Lamp's moths. So they reach column 10 at most.
- Every PC makes one `MothFan` per Cough from the order, aimed at 30 degrees. It stops at Blocks and shutters and passes through furniture. Use `Hurts` for the player's one hit. Keep the same `HurtBy.Boss(boss, attack.Number)` with part 0 for all three balls, so the Host's `HurtBefore` also counts one hit per player per Cough.
- **Producer ruling.** Skip `MothFan.Stops` for soot. Porch Light moths let boss attacks through. Leave `IsSmallAndThrown` and the cleanup in `WorldHost.PorchLight` unchanged. A forged `StopShot` naming the boss fails before `Swarms.Stop`, spends nothing and sends no `ShotStopped`.
- The door opens as the last one is gone, 0.56 s after the first left.

**Plant** the swarm stops soot · a forged refusal spends a moth · the balls fly 9 far · two balls hurt one player · the stove opens in the warning.

## 5. Furnishing: three clocks, one after another

The rules are [those five](crooked-house.md#when-the-door-shuts). Exactly:

| Rule | Number |
|---|---|
| What counts | Use the `ObjectType` flags `IsRoomLight`, `IsRoomTable`, `IsRoomChair` of #90, so that fight and room never differ. A fetched bench is a chair, a barrel a table. All of the thing stands inside. |
| Whose turn | The one that has stood longest of a kind that has not counted. Those from before the fight come first, in the order lamp, table, chair, then from the left (**GD**) |
| Its clock | 10 s, from 0 when its turn begins, also if it has stood for minutes |
| It counts | A third of the **full** health, rounded up, once for its kind: 234, 311, 467, 622 |
| All three have counted | The house is won, whatever health is left |
| Gone, or fallen because its ground went | The turn goes on to the next, from 0 |

**What a Gust tips.** Check when the moving front reaches the middle c of a thing. At the start of a slide let L be the set's actual left edge. The front starts at L + 4 going right or L going left. Time to contact is (c − L − 4) / 10 s going right or (L − c) / 10 going left. At the first departure from either end check things already under the set at time 0. A lamp in column 8 (c = 8.5) tips at 0.45 s from the left end.

**GD · Resuming a slide.** Keep the direction and the actual left edge L at the interruption. The next Gust warns only the remaining sweep for 0.8 s, then moves at 10 until L is 16 or 0. Check only centres strictly ahead of the stopped front. A guard behind it must never have to guard twice. Resolve contact at the stop instant before freezing. Interrupting during the warning or at the very instant the slide starts (t ≤ 0) counts as interrupting the warning: resolve no contact and leave the whole remaining trip, so that what stands under the set at time 0 is never checked twice (Producer, 2026-12-26). Reverse only after arriving at the end.

- In that moment somebody must have their feet within 2 Blocks of the middle of its lower edge, straight, height included. A Ghost counts, with the lower edge of its body.
- Nobody there: it lies until the Gust ends, and if it was its turn, its 10 s begin again then. It keeps its turn. What has counted stays counted.
- **GD: at most three things are watched,** for each kind that has not counted the one that has stood longest. All others only rattle in the picture.

**S1 · The light on the floor is the rule.** Under the thing whose turn it is, on the floor it stands on, exactly 2 Blocks to each side of its middle. Picture and Host read the same number, and neither has one of its own. That holds for a player's thing and a fetched one.

**S2 · Three signs on the bar,** lamp, table, chair, from the moment the first kind has counted. They read the Boss Parts for what has counted, so whoever joins late sees them at once.

**What a Guest hears:** a Boss Part for the thing that glows, for each kind that has counted, and for each that lies. Kinds of parts are the house's own numbers. No clock is sent: the glow says enough, and the Host decides. Each PC fills the glow from the moment it hears of that part, and does not begin again when the list comes anew with the same part in it. For whoever joins in the middle it then fills too late: that is only the picture.

**Alone:** lamp 8, table 9–10, chair 11: from column 9 or 10 one player guards all.

**Plant** three clocks together · a tipped thing loses its turn · a resumed guard uses the original end · guard the same lamp twice · after a friend joins all three count but leave health · light 2.5 wide · signs too early · the glow starts again on every update.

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

- **Producer · `Sit`, request 63.** E or D-pad up sends the usual request header and position, this fight's `BossState.Since`, the seat's lowest left Spot and a byte (0 for an actual chair, otherwise the fetched bench's Boss Part number). **GD** Include the fight start so an old request cannot spend the next fight's turn. Keep `Since` fixed while Fighting. `UseDoor` takes a Spot and open/shut flag only. A bench exists only in the fight.
- Add **only** `Sit` to `MayBeAskedFallen` here. Use the sender, stay, request number and ordinary rate checks. Require this current Fighting start, `BossFight.IsIn`, player inside, `LifeState.Stands` or `Ghost`, never `Waits`. Reject `IsFarFromThere`. Check `Body.Reach` (5) from `asked.There` to at least one Spot of the seat. Use the current object or fetched list, even when the bench has no hit box. Require a real `IsRoomChair` or the exact live bench, wholly inside, landed and upright. No fallback from a stale part to whatever now stands there.
- **GD** A seat spends its floor Spot for this fight, even after replacement. Otherwise lifting and replacing a chair would renew it. The first valid request in Host order spends both player and Spot together. Refuse an already used player or seat and a second request during the calm. Use the normal answer and refusals, leave both turns intact on refusal. Moving, jumping or taking a hit ends sitting without refunding a turn.
- The house holds its breath for 2 s, once for each player and once for each seat in a fight. It works from the first moment. Standing up early leaves the calm running.
- **S7 · Who sat where.** Send the calm through `BossAttacks` with the sitter in `Target` and the Spot and bench number in `Details`. It replaces the current order. The next rest follows the calm. No new Host message number.
- **GD** Keep one harmless Boss Part per spent seat at its Spot. A late Guest gets parts but no running attack. For these markers only, carry the sitter's signed player number alongside the markers in the existing house `BossParts` payload, one Int32 per marker in list order. `BossPart.Number` remains a unique part byte. Send the same list on join. Distinguish the current calm marker by kind until the calm ends so a joiner knows to wait. No hit box. Clear the list only at fight end.
- **S7** Show `help.sit` only when the above tests allow it. Suppress it at all seats for a spent player, at a spent seat for everybody, and everywhere during calm. A Ghost sees the same choices. Outside a fight a chair keeps its normal prompt.
- **GD** Cap calms at four to fit the party. Door, set, three furnishing signs (each glowing, tipped or counted as appropriate), two fetched things and four calms use at most 11 of 16 parts.

**When calm or tilt interrupts**

- **GD** End the previous order on the Host and every PC immediately. Cancel its warning, unlanded Fetch, soot, remaining hits, carry and pending stove extension. Release the old stove hold. A tilt opens the stove for its own time. A calm shuts it. A later valid interrupt replaces the earlier one and ends any active calm marker, keeping the seat spent. This keeps one order active. In a tie settle a win first.
- **GD** Treat a cut Gust as ended for furniture. Stand tipped things upright immediately. The tipped thing with the turn restarts its 10 s then and keeps its place. A fresh glow part tells the PCs to restart the glow. Other clocks and earned shares stand. No waiting for a cancelled attack to finish.
- **GD** Stop the sliding set at its actual edge, publish that position in its resting part and carry nobody farther. Give the next Gust its actual start and direction in the order. The front itself tells which centres it has passed (§5), so no extra list is needed.
- Keep spent seats and players through either interruption. Discard the cancelled order's local fan and hit records. Ignore late reports for that cancelled order even if `KeepDangers` remembers it. No soot enters the swarm's stopped list. Leave stops for other creatures alone.

**S5 and S6 for one player alone, on paper.** The Stray Hand does about 30 a second.

| Question | Answer |
|---|---|
| Can they reach and guard it? | Yes. The nearest thing has its middle at 9, so from column 7 to 11 it is guarded, and from 7 the blade still reaches the stove. A lamp of their own in column 8 allows the same today |
| Is Fetch still a danger? | Only in columns 8–15. Beside the stove it cannot hit. Cough, Slam and Gust still do, so that is fair |
| Does S6 take a choice away? | Hardly. Hitting a bench out gives 3 s, 5 with a thread: 90 to 150 damage. Letting it stand gives 234. Losing it by a wrong swing was only bad luck |
| Does it win by itself? | No. Bench and barrel give 468, more than the last 350, but 20 s and two or three Fetches are needed. In that time the stove alone falls to about the same |
| **What S6 would break** | With bench and barrel first, both glow at once for somebody with an empty bag, and "throw it back" never happens. **So the hen house comes first:** it never glows, the first blow throws it out, and the tilt is seen |

**Plant** accept a stale bench · let a Ghost use a door · clear spent seats on tilt · leave a tipped lamp down · restart the set at an end · accept a cancelled Cough hit · accept the same sitter twice · count the letter box as a table · let a shadow reach column 7 · throw out the glowing bench · fetch a bench first · offer a spent chair to a late joiner.

## 7. It sits down, and it is yours

Won when its health is 0 or all three kinds have counted. Both ways lead to the same house: [the drawing, the 104 Timber Blocks, two doors, 128 back walls](crooked-house.md#when-it-sits-down-for-good). `HouseTimber` is the World maker's; here it is ordinary `Timber`.

**GD · Review 7 and 8 separately.** Test the conversion with a prepared pending win in 7. Wire the actual payout at the win in 8. Land both together so a playable World can never save an unpaid win.

1. On the first successful `BossFight.Beat()` only, take the current participants, mark `WorldBosses.IsBeaten`, give the prize once (§8), reserve the whole footprint with `BossKeeps`, then `SetBoss` with `Beaten` and `PartHealth` 1. Ask for a save. Do all of this in one Host step. No second path for simultaneous furnishing and damage.
2. Wait for this boss's `BossGround.IsWhole` (or no ground outstanding) and for clear bodies at doors and lintels. Keep the exits open after the shutters come down. Protect the whole footprint, including the gaps, until step 3. **S8** Every PC draws the pale outline from `BossState.Place`, Beaten and `PartHealth` 1. Show `home.wait` to whoever is in it.
3. **In one Host step** clear obstructions as below, replace the frame and four lintel Spots with 104 Timber Blocks, fit the two ordinary doors and complete the 128 back walls. Keep every built wall. Use BuiltTimber for missing or natural walls. Preserve the hooks. Supply missing furniture. Call `HasLeft`, release `BossKeeps`, tell changed ground and owning object Chunks, then refresh door reports. Last, `SetBoss` with `PartHealth` 0.
**Clearing the interior (step 3). GD** Clear only what prevents the drawing or the full 16 × 8 interior. `RoomCheck.IsOpen` excludes every `CarriesFeet` cell and every Door, so return interior Platforms too, even if no Slam broke them. Return obstructing player Blocks and doors once using slice 1. Keep furniture in place where supported. Return anything that loses support once, including a chest and its contents if needed. Never take a second copy from a bag. Move loose returns clear of the new structure.
**Furnishing (step 3).** Supply only missing real kinds in table, lamp, chair order. Use the drawn place, else first free fit from the left in 3–16, else drop that piece. No Fetch prop counts. Keep both inside doorsteps clear of new furniture.

On reopening with `IsStillToLeave`, reserve the footprint before accepting edits and start at step 2 with `PartHealth` 1. Never pay again. Once `HasLeft` ran, publish 0 and change nothing there.

**S9 · The house is yours.** In `Beaten`, `PartHealth` 1 means pending and 0 means converted. `IsOnlyHurtSince` distinguishes zero from nonzero, so `SetBoss` tells the change immediately. Use `home.yours` only when a PC sees 1 become 0 in `Beaten`, after the ground and objects. Its first snapshot on joining or opening gives no line.

**Order matters.** Put down doors only after the shutters are gone. Otherwise `BossGround` can remove them.

**In a healthy Meadow with room for the furniture**, both doors, open or shut, report the same free room, 128 Spots, height 8 and eight checks passed. If there is no floor for a missing piece or sickness is too near, report that honestly as [the house sheet](crooked-house.md#when-it-sits-down-for-good) requires. Offer the finished room to [Crumb](ticket-crumb.md).

**Plant** leave a Platform inside · replace a built wall · allow building before conversion · pay on reopening · write the house again over a player's changes · replace an existing chair · show `home.yours` on join · leave the outline after conversion.

## 8. What it gives

| What | Number | Source |
|---|---|---|
| House nails, for each who took part | **GD: 12.** A piece takes 1 nail and 6 timber, so two of each of the six pieces we have. In step 2 the fight comes only once in a World, so it must be enough | crafting-and-home.md: 1 nail, 6 timber |
| The *Latchkey* | Each character's first win, once in their life | bosses-and-their-weapons.md |
| House furniture | Six pieces at the workbench: door, table, chair, bed, chest, lamp. They do and count what the Timber ones do | filling-gaps.md, Furniture in themes |

- On the win call `GivePrize` once with the connected participants (`BossFight.IsIn`, Ghosts included). In `BossPrize.GiveTo` bypass `BossGifts.Offer` and settlement entirely when `Weapons.Count == 0`. The bonus material is zero. Still run the usual `First`, `Remembered` and `Material` paths. The first win gives the Latchkey first, then 12 nails. A later World gives just 12 nails. Nonempty offers keep their rules. Leave any earlier cards and their order untouched.
- **S10 · GD** Record whether either grant left any remainder for `Owed` while `Receives` adds it, including part of a stack. Combine those results once per recipient. A previous debt alone means nothing. `TellCharacter` skips the Host's own player, so it cannot announce this.
- **GD** On the existing `MessageKind.Boss` for this house's Beaten state with `PartHealth` 1, append a recipient-specific yes/no after the state. Send each player their own copy through `guest.Send`, including `JoinHere`. Update the reader in `HearOfBosses` together with the writer. True only on that live win for a recipient newly owed something. False on every snapshot, join and reopen. Read `quest.reward_owed` once on that transition. No saved notice, no extra Host number and no second notice at conversion or collection.
- **Producer · House furniture.** Six themed ItemKinds map in `ObjectType.Of(ItemKind)` to Door, Table, Chair, Bed, Chest and Lamp. The default lookup matches only the ordinary Item. Use the existing dimensions, supports, room flags, behaviour and `ObjectKind` of each. Place with the actual Thing. Keep `WorldObject.Thing` through `PackedObjects`, taking down and dropping, or a House chair comes back as a plain chair. The two doors supplied by the win are ordinary.
- **The Latchkey's effect** is its own small slice: hold Heal for 3 s to go to your own bed. In the code there is no going home by holding Heal and no "bed slept in last" yet. Until there is, it is given and does nothing: then its text must not promise it.

**Plant** call `Offer` with an empty list · skip `First` with the cards · give 20 nails · skip Ghosts · pay a late joiner · give a second Latchkey · flag old debt · miss the Host's notice · turn a House piece into plain Timber on loading.

## Host, Guests and saves

| Question | Answer |
|---|---|
| **The Host decides** | Waking, what comes next, who is meant, the stove's health, whose turn it is, what tips, what counts, the win, the house |
| **Each PC, for its own player** | Whether they are hit, carried, drawn or let in; standing on the set. It sees that from the order and the Host's clock |
| **A Guest who joins in the middle** | Gets `BossState`, the parts (open door, glow, what counted, what lies, what was fetched, who sat where) and the shutters with the Chunk. Not the attack that runs: as with every boss, the next one is their first. **So the set needs its place:** a Boss Part, told when it comes to rest (**GD**). They stand outside, and walk in |
| **A lost connection** | They stay counted in the fight; back with the same number, they walk in again |
| **Saved** | Won or not, on which day, whether the house was turned, whether it was met before. The shutters' ground |
| **Not saved** | The fight, health, clocks, fetched things, used seats and sitters. An interrupted fight opens with full health and clear gaps. A pending win follows §7. |
| **Old Worlds** | No house, nothing changes. The new byte is missing in files of before: then it was never met |
| **Which house** | Match the saved reservation and hook finds as in §1. Check the permanent Frame only until conversion. No new seed draw. |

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
| Outside, before a shutter | `help.home_in` | Whoever stands there |
| Step 2, as long as a body is in the way | `home.wait` | Whose body it is |
| Step 3 | `home.yours` | Everybody, once. Not on joining or opening |
| Nails or *Latchkey* had no room | `quest.reward_owed` | Whose bag it is |
| Things | `item.house_nail`, `item.latchkey`, `item.house_door`, `_table`, `_chair`, `_bed`, `_chest`, `_lamp`, each with `.card` | |
| The chair, the notebook | `help.sit`, `mob.nobody_home` | |

## Slices and proofs

Write the failing example first. Each slice has its Host and Guest, a join and a reopening.

| Slice | Needs | What to prove |
|---|---|---|
| **2L-1 · Find the house** | 2b, clock | Open saved Worlds both ways round without drawing the seed. Match the two saved hooks, the 100 fixed Frame Spots and origin + (2,2). Ignore furniture, extra hooks and pending or crashed shutters. No Plan, no house or a decoy rectangle missing a hook gives no fight. A converted house with the entire frame rebuilt stays won. |
| **2L-1 · The door shuts** | Same | Middle at 3.9 outside the wake range, at 4 inside. Repeat at the other end. Enter in the Bright, let the Dim begin with somebody in column 9. After losing, retry by day even after reopening. Hold one gap occupied. Close only the clear gap and refuse rebuilding either gap with a Block, wall, Platform or overlapping object. After clearing, all 12 shutter Spots stop threads and shots. |
| **2L-1 · What comes back** | Same | Put a full chest across a Chunk boundary touching a gap, and a built wall behind a placed Block in the other gap. A Guest watching the chest's owning Chunk sees it leave. Check one chest, every stack and the Block once. Lose or crash with both shutters closed and reopen twice. Both gaps clear, same walls, no Frame drop, no copied contents. |
| **2L-1 · Outside** | Same | Walk against either shutter to enter. Standing beside one leaves the player outside. **S3** The line shows at 3.0 Blocks, disappears at 3.1, inside or while quiet. **S4** One fixed view shows the whole house from columns 2 and 17, floor and hooks. |
| **2L-2 · Stove and Slam** | 1 | Health for one to four, joining at half. Door shut: no damage, no Light. Hold to the end: 2 s more, once. A thousand choices keep all rules of the order. Slam: floor and set hurt, a jump and a thread do not. A placed Platform breaks |
| **2L-3 · Gust** | 2 | Left edge at 0, 0.8 and 1.6 s, both ways. Jump, ride, be carried to the wall, jump free. Four players, one hit each. Host and Guest see the set at the same place |
| **2L-4 · Cough** | 2 | Column 11 is safe. Beside the stove all three pass through a fresh swarm. Each player takes one hit of 20 before Armour per Cough, even with repeated reports. All three stops remain. A later Cough can hit again. |
| **2L-4 · Refused stop** | Same | Forge `StopShot` for the live boss attack with ball indices 0, 1 and 2. Repeat one. All refused, no stop broadcast, all three moths left. A genuine Mob fan can still spend one. |
| **2L-5 · Furnishing** | 3, #90 | All [checks for the fight](crooked-house.md#checks-for-the-fight). Feet at 2.0 guard, at 2.1 do not. A Ghost guards. A lamp in column 8 tips 0.45 s into the slide. **S1** The light ends where guarding ends, for a lamp, table and barrel. **S2** No sign before the first has counted. A late Guest sees the same signs. |
| **2L-5 · Guard on resuming** | Same | Rightward from L = 3, the front starts at 7 and meets c = 8.5 after 0.15 s of travel. Leftward from L = 10 it also takes 0.15 s. Never guard a passed centre again on the same trip. |
| **2L-6 · Fetch** | 4, 5 | Only below half. Hen house first. Bench and barrel can win with an empty bag. Third thing comes, keep the one with the turn. **S5** A thousand Fetches across all columns stay in 8–15, left columns at least 4 apart even with the first at 11. **S6** Blow and shot pass through the glowing bench, no Light, its 10 s continue. Hit out the hen house once for a 3 s tilt and opening. |
| **2L-6 · Sit 63** | Same | Each of Host and Guest tries a chair and a live bench at 5 and just beyond. A participating Ghost may sit but still cannot open a door. Refuse an outsider, Waits, a tipped seat, an old fight, a vanished bench and a wrong part without spending a turn. Race two requests for one seat. One succeeds. Repeat the winning request. |
| **2L-6 · Who sat** | Same | **S7** Both PCs learn the sitter and Spot. Join during calm and after it. Afterward only the unused player at another upright seat gets the prompt. Replace the chair on the same Spot, reconnect, then tilt. No renewed turn. Lose and retry to clear both limits. |
| **2L-6 · Interrupt** | Same | Try calm and tilt during a warning, moving Gust, Cough and falling Fetch. No leftover hit, push, soot or falling prop. Stop just after an unguarded lamp tips at 9 s on its clock. It stands at once, keeps its turn and needs 10 fresh seconds. A guarded clock continues. Join at the stopped edge and compare the next warning, guard and endpoint on both PCs. |
| **2L-7 · Yours** | 6, #89, #90 | Test both routes to Beaten and [the room proofs](crooked-house.md#when-it-sits-down-for-good), with the award wired in 8. Leave a Platform inside, a chair on it, a built wall and supported furniture elsewhere. Return the Platform and displaced chair once. Keep the wall and supported pieces. From either door count 128 Spots, 8 high. |
| **2L-7 · Pending** | Same | Crash with the win saved and shutters still up. Separately let the shutters clear, stand under a lintel and try to rebuild either gap while conversion waits. Save and reopen. Finish once. **S8** The outline lasts through the wait on both layouts. Only the body in the way gets `home.wait`. **S9** A Guest present for 1 → 0 sees `home.yours` once after ground and objects. The first state alone never triggers it. Replace the roof and doors, reopen twice. Keep the edits. |
| **2L-8 · Gifts** | 7 | Beat by either route and both on one step. Exactly 12 nails, one first Latchkey, Old Hush's open pair unchanged. A participating Ghost gets theirs. A late arrival gets none. Reopen a pending win, no second payment. Win in another World with the same character, 12 more nails only. A normal armed boss still offers cards. |
| **2L-8 · Owed** | Same | **S10** Test Host full and Guest free, then swap. Test both gifts owed, only some nails owed and unrelated old debt with room now. Only a newly owed recipient sees one line. No repeat on conversion, collection, join or reopen. |
| **2L-8 · Six recipes** | Same | Craft all six House pieces, place, save and reopen. Check kind and original Thing on the Guest and after taking down or dropping each. Test the door, eight room checks, bed, lamp and chest contents. Ordinary Timber pieces still return as ordinary. |

**Review slices 7 and 8 separately and merge together.** Rooms and back walls are present on the reference branch. Run the paired win tests for both victory routes before either slice reaches players.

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
| 6 | Sounds for Fetch, the flying out, the tilt and the held breath: the [list](../sound-direction.md) has none | Sound Composer | – |
| 7 | The set and the glow need a look at the warning colours, also inside a small room | Art Director | – |
| 8 | To try first in play: 30 s alone, whether the stove alone is too slow, the Slam on the set, 3 a second in the tilt, 12 nails, whether one player can guard through a Gust without taking its 20, whether standing beside the stove is too safe in a Fetch | whoever plays first | – |
