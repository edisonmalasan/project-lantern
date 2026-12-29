# 2S · The Other Boot

Kick twice, watch the little shadow grow, then dodge away. The boot comes down where you left the shadow. If the Mob has moved on, you can miss with the biggest boot in the World.

Written 2026-12-26 by the Game Director (AI) for [step 2](step-2.md), row 2S. **Rules only. Tests first.** The Lead reads this before building. Nothing here has been played. **GD** marks first choices where the sheets leave room.

## What goes in

Use [weapon 62](weapons-by-step.md#62-the-other-boot--chiming--steel--stage-3--night-of-lost-things) and [its row of numbers](weapons-by-step.md#step-3). It comes in **step 2** at **stage 3**. The row sits with the other stage 3 numbers. The 100 in it is the estimated percentage added by the trick. It gives no extra damage in play.

| Question | Ruling |
|---|---|
| Does a kick push? | Yes, lightly. **GD** Up to a quarter Block to the side on a small Mob. A succession of kicks should leave the target within reach. The [Steel rule](weapons-and-rarity.md) and the exceptions are in §1 below. |
| What does the fall do? | The falling boot hits for **16 per kick**, at most **128**, once per enemy. No bonus for falling farther. A player takes **zero** from the sole or from landing, as in [Soft Landing](boss-fights.md#soft-landing-exactly). |
| How rare? | **Chiming**, Rarity 3. The [Night's numbers](mob-numbers.md#step-2-the-night-of-lost-things) give **2 in 25**, certain on the **25th** eligible try, or **10 claim tickets** at the stall. |

**Version 1** on the sheet includes the whole weapon for each of one to four players. Each grows their own boot. Save the two extra tricks for later, when friends' hits on the same enemy swell it and two friends under it fly up 5 Blocks. Nobody needs a friend to reach full size.

## What is there already

Read on `next-playtest` at `24cd3f6d` and `merge/lands-2` at `90487e97`. The second has the thread moves, Icicle and Snow Roller. Use the joined rules when they land.

| For | Start with | Watch for |
|---|---|---|
| Kicking | `HandStyle.Swing`, `Hand`, `Blow`, `WeaponHost.Use`, `WorldHost.Use` and `Strike` | One strength so there is no Stray Hand beat. The existing request called `Kick` is for a Kettle. |
| Swinging on a thread | [2j slice 0](ticket-land-weapons.md), `ThreadMoves.Allowed` and `Steel` | Only the direct kick takes the speed. |
| What a direct hit does | `WorldHost.Strike`, `HitMarks`, `SendsOn` | Only a damaging direct hit spends a splinter. Sending a resting ball on pays no Light. |
| A late hit on the Host | `StepRollers`, `RollsInto`, `EnemyOf`, `BodyOf`, `Hurt` | Reuse the sweep and repeat checks. A boot has no roll, passengers or second run. |
| Who sees it | `TellAllRollers` and the ordinary weapon messages | `Used` goes to the others. The owner and a late Guest need the Host's shadow too. |
| Who gets one | `TakingPart.Of`, `Loot.Roll`, `BadLuck`, `WorldHost.Takes` | `MobBeaten` normally removes a Mob. A cross twin must still be there after it calms. |

**Numbers from the Producer.** Item **146** (`OtherBoot`), Host message **145** (`Boot` below), and the versions at merge (`Messages.Version`, `Saves.KnownKinds`, file version if needed). No new request, Mob, Mob act, refusal, counter kind or Block. 62 is a design row only. [2R](night-stall.md) owns the Cross Boot, the tickets, the buy request and the stall.

## 1. The kick

Add one `ItemGroup.Weapon` like the Doorknocker with stage 3, `Rarity.Chiming` and a single power. Use the [ordinary hand](first-weapons.md#2-rules-for-all-nine). A press kicks at once. Holding repeats. Aim in the four Steel directions. Move freely. A press up to 0.15 s early carries into the next kick.

| Start | Hit | Rest | Next kick | Reach from the middle | Damage |
|---|---|---|---|---|---|
| 0 | 0.10 s | 0.24 s | 0.34 s | 1.4 Blocks | 10 |

**GD** Use the Stray Hand's 1 Block width. Sweep the box from the middle in the chosen direction, clipped by solid ground and shut doors. A live thread gives the full circle of radius 1.4, with the same cover check. One direct hit per enemy, one Light on the first hit of the use **that takes health**, one bounce on a down-hit. A dash during the hit or rest leaves it alone. A kick has no start to break off.

**From the Lead.** `WeaponHost` today takes any direction and brings it only to length 1, and it checks a swing by distance alone. So for the Boot the Host and the owner's PC both turn the aim into the same one of four ways by **one shared function**, and the Host checks the cover too.

- The owner's PC proposes the usual hits. The Host checks them against the accepted use. On a live thread, 0, 11 and 22 Blocks a second give 10, 13 and 15 before Open or weak spots. Letting go before the kick loses the bonus. Only Shot gets the 0.3 s after letting go.
- A kick may drive in the oldest Icicle splinter or set off a resting Snow Roller as any direct blow can. Neither the extra damage nor the ball's hits add a kick. A miss still grows the boot.
- **GD** After damage ask the [small Mob rules](ticket-land-weapons.md) and `WallJelly.OrdinaryPush` whether the survivor can move. Clip the allowed trip to 0.25 Block over `MobPush.Lasts` (0.2 s), away from the kicker, facing on a tie. Use `MobPushed`. Share the 2 s per Mob limit (`WallJelly.PushEvery`) across players. **The clock is the one that is there:** `PushedAt` in the Host's `WallJelly`, apart from `HitAt`. *Stay There*, the Boot and later *Hard Head* all ask it and set it, after it is clear that the Mob can be pushed at all; an attempt that moves nothing sets nothing. `OrdinaryPush` is static and knows neither Mob nor time, and `Hit` would put jelly on. Never apply jelly, and never use up `MobStops`. *Under Glass* keeps [its own rule](weapons-by-step.md) of once in 1 s and does not ask this clock. A warning, attack, carry, wall, Stuck, a jar over it, spinning, building itself up again, split or replacement body rules out a push. `OrdinaryPush` does not look at all of these, so ask them first. No stun, no boss movement or bonus for an ordinary push.
- A calm twin follows [2R's own rule](mob-numbers.md#step-2-the-night-of-lost-things) instead. One blow moves it 3 Blocks without damage or Light. A kick that calms a cross one cannot also move it as a calm one.

## 2. Where the shadow waits

**Count uses.** The Host takes the accepted `Blow` once, after `WeaponHost.Use` says yes. The weapon in hand and the blow must both be The Other Boot. Use the sender's player and the ordinary checks for a standing player, bag, place, direction, number and pace. A second copy in the bag gives no second count. A hit report never starts a shadow.

**GD** Time the quiet by the Host's clock at acceptance, including for the Host's own player. A Guest cannot backdate a fall. Before accepting a kick or stepping the World, advance due boots to that instant. Timers exclude the end instant, as in 2j.

**From the Lead, how exactly.** The Host's clock moves only in `Tick`. One function brings all boots up to a time. `Tick` calls it right after the clock has moved, and `Use` before it accepts a kick. The boot leaves at `accepted at + 0.60`, as soon as the clock is **at or past** it. Never take `Blow.Time`: that is what a PC says. If one tick jumps past it, the boot fell at its own time, not at the tick's: at 0.85 s its whole fall is over, swept once.

1. The first kick makes a shadow of size 1. Before **0.60 s** of quiet each further kick adds one, up to 8. **Every** kick replaces the place and starts the wait afresh, even the ninth. No automatic drop at eight.
2. At exactly 0.60 s the boot leaves the ceiling. A kick then starts another shadow. A boot already falling finishes independently. At most one shadow and one falling boot per player, since the fall takes less time than the wait.
3. Letting go needs no message. The boot still drops if you walk away, heal, switch weapons or put the Item away. **GD** Both stages end if you fall, leave, start again or close the World. A friend leaving changes nothing of yours.

**GD · The place.** Start at the middle of the accepted blow and look 1.4 Blocks along its aim, stopping just short of the first solid face or shut door. The end is the toe. Straight up or down keeps the player's column. In a circle use the aimed toe too, even when something behind the player was hit. Keep that point in the World. Never pin it to a Mob.

From there look down up to **4 Blocks** for the first surface that carries feet, including a Platform. On a down kick that met a Platform use its top. That is the landing. Over a deeper gap end the stroke 4 below the toe, clipped at the World's edge, with a floating outline there. This lets you kick at something flying without striking the bottom of a shaft. Use the same surface and cover rules for the shadow and the hit.

## 3. The sole

For **n** counted kicks the full width in Blocks is **2 + 3 × (n − 1) / 7**. **GD** Straight between the two widths on the sheet, without rounding for hits. The damage is **16 × n**. Use one function for the shadow and the stroke.

**GD · Fall in 0.20 s.** On level ground the sole starts 4 Blocks above the landing, or at the underside of a lower ceiling. It descends at constant speed to the landing in that time. A low roof changes the trip, never the damage or the wait. A Platform carries feet from above and makes no ceiling from below.

- Centre the width on the toe. Clip each side to the first wall, shut door or World edge across the toe's row. Within that span shorten the trip to fit the highest floor and lowest ceiling connected to the toe. Use actual faces, including steps and slopes. A side closed off at the toe never gains width on the far side of the wall. If the toe itself becomes solid, cancel, and say so with the number of the use ([section 4](#4-what-everybody-sees)). No clear height means no hit.
- **GD** Recheck when a Block or door in the span changes while waiting, and at release. Tell a changed outline. Once released, never extend it. New cover in the remaining sweep stops it there, digging cannot pull it through a floor. The boot breaks nothing. Leave objects, lamps, back walls and threads alone.
- Sweep the horizontal sole from its last height to the new one including both ends, even if one tick passes the entire fall. Use the portion of each current body in the clear span. An enemy that got out before the sole arrived escapes. No damage just for standing in the shadow. End on contact with the landing. No lingering box.
- Only the Host resolves the sweep. Take hittable Mobs and fighting bosses with their exposed parts. Check `BodyOf` again before damage, and `IsGuarded` from above. Skip hidden bodies, sleeping bosses, Snares, players, Residents and Helpers. Check parts themselves, including linked ones that `WhatHelpersSee` leaves out. Hit the first part met, a weak part before its body on a tie, then lower part number. Keep `EnemyOf` from **before** damage for repeats. One hit across a body and linked parts, one each on separate bodies. No second hit on the same Mob after it changes shape.
- Use `Weapons.Doors.Raised` once then `Hurt` with the owner's number and the centre of the sole at release as its origin. Preserve weak spots, including [Nine Breaths' nostrils](first-lands-mobs.md#nine-breaths), boss rules, `TakingPart` and drops. No push or bounce from this second blow. It is an effect of the earlier use. It gives no Light, drives in no splinter, restarts no Roller and grows no other boot. Refuse a Guest's invented second piece.
- A calm twin touched by the sole follows the same 3 Block rule once, away from the centre, facing on a tie. Keep the twin's identity across a change of mood so one sweep cannot both calm it and send it away.

**Its one blow.** Expose the [Steel replay](weapons-and-rarity.md#its-one-blow) separately. Given a place and damage, strike there immediately at full width. No hand, kick, count, wait, Light or player movement. Use the caller's damage. Test twice at the same moment on separate copies of the same room. One second later nothing of the weapon remains. All My Yesterdays itself comes later.

## 4. What everybody sees

Keep `Use`, `Used`, hits and answers for the kick. **GD** Add one reliable ordered Host message, `Boot`. A complete replacement for one player's state makes joining and catching up the same operation. Send to the owner too. Never ask a Guest about the sole.

| When | What to send |
|---|---|
| Accepted kick, change of outline, release, end or cancellation | Owner, **the number of the owner's last kick that the Host has dealt with,** and which of the two slots are present (waiting, falling). For each present slot send last use number, count, left and right edges, top and landing heights, and release time on the Host's clock. Empty clears both. Combine changes made in one step. |
| Join or fresh view of the World | The same state for each active owner. Clear the previous view first. Never send the list of hits. |
| Between changes | Nothing. Derive height from the release time and duration. Use the existing messages for changes to a Mob, boss, character or bag. |

**Cost, GD.** With a 4 byte owner, 4 bytes for the last kick and a 1 byte mask, each slot adds 4 + 1 + 4 × 4 + 8 = 29 bytes. So 9, 38 or 67 bytes before headers. Four held buttons on flat ground give about 12 updates a second per receiving Guest (about 450 bytes a second of payload). A join needs at most 4 × 67 = 268 bytes of boots. Bound the reader to the two slots. Reject an unknown mask, count outside 1–8, reversed or nonfinite edges, excessive span or invalid time before changing either slot.

The owner can show the kick and a guess at its shadow immediately. Reconcile by use number: **every guess up to the last kick in the message is settled, newer ones stay on top.** Without that number a kick whose shadow was cancelled at once would leave an empty message, and the owner's guess would stay for good. A refusal removes only that guess. A delayed state replaces the last confirmed state, with newer guesses still on top. Draw a fall already in progress at its current height. After its end show nothing, even if the clear is delayed. Discard a departed player's state before reusing their number. Repeated packets cause no hit, push, Light or purchase.

**For the picture later.** From the first kick show the actual span in the owner's colour. Use the growing outline and a notch for each kick so size and count read without sound. A friend's shadow is half strength. Danger warnings stay on top. The sole never claims to hit beyond the outline. No camera shake or pause of the game clock.

## 5. A Cross Boot calms down

Use [the twins](night-stall.md) and [the drop table](mob-numbers.md#step-2-the-night-of-lost-things). The Cross Boot kicks the player 4 Blocks. That number belongs to the Mob alone.

1. On the first defeat of **this twin this Night**, take the participants from `TakingPart.Of` before clearing the fight. Mark this twin's chance spent once, then roll separately for each eligible character still there, including a Ghost who took part. Apply the usual `LeavesCoinsOnly` exclusion. No roll or miss for a bystander, a departure or an excluded reward.
2. Share the rare-night odds with [2T §6](ticket-postman.md). Whichever lands first adds the rule to `Odds`. Ask once for Chiming on a rare night. Use `Loot.Roll`, Luck and `Counter.Mob(OtherBoot)`. A success clears that character's misses. After 24 misses the next eligible chance is certain even in another World. The Postman's counter is separate.
3. A win gives one Boot through `Takes`, into the bag or `Owed` in the same step, and the usual `Got` notice. Send the character even on a miss. Never pay a second ordinary death reward. Let 2R return the same twin to its mate with the same stitching and spent chance. Clear combat participation for that bout.
4. The twin lies still 2 s, then gets another 30 s. Beating it again, a new player joining, matching the pair and dawn all give **no second draw**. The other boot of that pair has its own chance. A different Night brings new twins.

## 6. Ten tickets at the stall

Use [2R's counter](night-stall.md) and its distance, hours and request checks. One bought weapon is the same Thing as the drop. No recipe. Tickets keep from Night to Night. At one ticket each for a pair, ten pairs buy it. With two players bringing each pair, five pairs buy one for each player.

- The Host checks the live stall and the buyer's own balance and bag. Try payment and adding the weapon on copies first, allowing for any place the payment frees. On success take 10, give one and call `BadLuck.Forget(Counter.Mob(OtherBoot))` for the buyer. Tell that character in the same step. No other character's tickets or misses change.
- **Trial (Producer, 2026-12-29): each player can buy one in a Night.** A second try is `SoldOut`, wherever the first has gone, also after leaving and coming back. One that a Cross Boot leaves does not count. In the next Night there is one again. ([Why](first-two-hours.md#3-the-first-night-brings-everything-at-once), [how it is counted](ticket-night-of-lost-things.md))
- At 9, with no room after payment, or from dawn onwards, change nothing. A repeated request spends nothing twice. Two buyers can both have it. Buying the weapon grants no new roll on a spent twin.
- [Crumb's prices](ticket-shop.md) already give **108 coins** for a found stage 3 weapon without a recipe. Test that row here. The sentence below the refusal table saying step 2 cannot reach a higher stage needs this exception for found gear. Crumb never pays in tickets. [Ask Crumb](ticket-ask-crumb.md) must name **both** the stall for 10 and the Cross Boot with luck. Assert each separately, since testing for any source would miss one.

## Saves and older Worlds

The Item uses ordinary bag, chest, loose Item and owed records. The five bytes of a live miss entry (kind, Item, count) already belong to `BadLuck.Pack`. No new save section for 2S. Append the Item, keep old numbers and update `Saves.KnownKinds` under the Producer's version. Open an old World and character with no Boot or misses. A visitor can bring one into a World without a stall and fight there.

The tickets and the twin's spent chance belong to 2R. If a Night resumes, restore that flag with each returning twin. If it ends on close, never restore a spent twin as fresh in the same Night. Save payment, reward and misses together through the usual character and visit rules. Opening a file never resumes a shadow, falling boot, push or pending hit. Test a full bag and 24 misses separately, including reconnecting after the Host saved but before the answer arrived.

## What the numbers buy

**Calculated, GD.** Flat ground, no thread or bonuses, every kick lands on one stationary target. The first kick starts at zero. Time to the floor is `(kicks − 1) × 0.34 + 0.60 + 0.20`. The sole can meet a tall target sooner.

| Kicks | Width | Kicks + sole | At the floor | Damage / s to the floor |
|---|---|---|---|---|
| 1 | 2.00 | 10 + 16 = 26 | 0.80 s | 32.5 |
| 2 | 2.43 | 20 + 32 = 52 | 1.14 s | 45.6 |
| 3 | 2.86 | 30 + 48 = 78 | 1.48 s | 52.7 |
| 6 | 4.14 | 60 + 96 = 156 | 2.50 s | 62.4 |
| 8 | 5.00 | 80 + 128 = 208 | 3.18 s | 65.4 |
| 9 | 5.00 | 90 + 128 = 218 | 3.52 s | 61.9 |

The old estimates of 28 for one and 60 for six used different timing. A [stage 3 Mob](weapons-and-rarity.md#5-numbers-from-start-to-end) with 70 health can fall to three kicks and the boot. A Cross Boot with 35 takes two and the boot, or four direct kicks in 1.02 s. The player has a reason to stop early and dodge.

**Watch repeated attacks.** [Stage 3 Steel](weapons-by-step.md#5-the-numbers) aims for 60 a second, with 54–66 allowed. Holding forever deals only about 29.4 before letting go. Starting again exactly at release every eight kicks can sustain **208 / 2.98 = 69.8** on a stationary target. That is above the band. Keep the sheet's numbers for the first test. Compare the same run on a boss that stays put and a moving Mob. If it dominates, try 0.20 s more recovery **after release only** and measure again. No extra recovery in this ticket.

## Slices and proofs

The whole ticket follows **#49 and 2R**, as in [the plan](step-2.md). The Lead reads first. Start each slice with the failing rule test. Use `WeaponTests`, `WeaponHostTests` and `WorldMessagesTests`, with the thread, Icicle and Roller cases on the joined branch. Prove the Host's own player and a Guest through the same requests.

| Slice | Needs | What must pass |
|---|---|---|
| **2S-1 · Kick** | #49, 2j thread and push rules | Put a Boot in a test bag. Hold through 0.68 s for three kicks. Hit two, earn one Light. Check down bounce, cover, thread speeds, shared push limit, a warning and a boss. One splinter spent, one ball sent on. A slanting aim gives the same way on both PCs. A hit that takes nothing, then a real one in the same kick: one Light, for the second. Boot then *Stay There* and the other way round: at 1.999 s no push, at 2.000 a push. A push that was not possible sets no clock. A new Mob with an old number is pushed. No wall holds a Mob that only the Boot pushed. Stuck, in a jar, spinning, building itself up: none is moved. |
| **2S-2 · Shadow** | 1 | Alone, miss with seven, turn on eight, move on nine. Only the ninth place drops. At 0.599 s extend, at 0.600 s start anew, with the old boot falling beside the new shadow of size 1. All of it again with a clock that begins at 1,000 s. A kick that says it was earlier, or two accepted at one time: only the Host's clock counts. A refused kick extends nothing. A tick that jumps to 0.85 s. A kick cancelled at once, with a newer guess waiting: the first is gone, the newer stays. Refuse duplicate uses and an empty bag. A first kick claiming strength 8 still gives size 1. Join during the overlap and see both slots. |
| **2S-3 · Fall** | 2 | At one and eight, sweep a thin target in one long tick and in ten short ones. Same hit once. Test the gap, a shut door, low ceiling, new cover, a dug floor, linked and separate parts, a split, Open and a weak spot. Test the replay in an empty and occupied room. |
| **2S-4 · From a twin** | 3, 2R twins | Hit a calm one. Calm a cross one twice. Match the pair. Only the first defeat rolls. Two participants with different misses, one absent, one watching. Reopen after 24 misses. Repeat with a full bag and a win owed. |
| **2S-5 · At the stall** | 4, 2R stall, 2H/2I tables | Buy at 9 and 10, twice with the same request and once at dawn. At 20 a second is `SoldOut`, and in the next Night there is one. Check both sources, resale, a full bag, a new visit, a file from before 2S and the saved balance. |

**Mistakes to plant** in the rules checks

| Slice | Change one at a time |
|---|---|
| 1 | Push a warning · give the thread bonus after release · pay Light for each enemy · pay it for a hit that took nothing · the Boot and *Stay There* each have a clock of their own · the push puts jelly on |
| 2 | Count hits instead of uses · let the ninth leave the place unchanged · extend at exactly 0.60 s · count from `Blow.Time` · the fall begins at the tick and not at its own time · the last kick is left out of an empty message |
| 3 | Test only the final height · hit a linked part twice · spend a second splinter with the sole |
| 4 | Renew the chance when the twin gets cross again · share misses with Returned Post · forget the full bag |
| 5 | Deduct before checking room · clear everybody's misses · omit the stall from Crumb's answer |

**One to four, at 150 ms round trip and 2% loss** as in [the weapon tests](first-weapons.md). Delay reliable messages, repeat requests and compare the Host with every Guest after delivery.

| Players | What must pass |
|---|---|
| 1 | Kick, change weapon, walk away. The boot lands at the toe. Close during the wait and reopen. No hit. |
| 2 | One joins halfway down. Both see the same end. The Guest kicks as the Host does. A late refusal on a third use removes neither accepted shadow. |
| 3 | One falls, one disconnects, one keeps kicking. Only the last boot lands. Reuse the vacant number. No old use returns. |
| 4 | Each grows a different size over one boss. Each sole hits once. Repeat on a Cross Boot with 1 health. One calming and one chance per eligible character. Four purchases in one step cost exactly 40 tickets in all. |

## Before building and first play

- **Lead** checks the Host clock at the 0.60 s boundary and the shared push limit with the joined lands code. **Writer:** done on 2026-12-28. Name, card, both sources for Crumb and the two cross twins stand in [the words](words-step-2.md#the-other-boot-and-who-drops-it). No refusal was missing.
- **QA** checks whether a quarter Block keeps a small target in reach, how often latency breaks a held run, and whether starting again at release wins too easily. Record kicks, hits and time separately.
- Leave Unity, sound, art, the two friend tricks and changes to the approved design out of this ticket.
