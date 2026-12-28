# Going home by holding Heal

Game Designer, 2026-12-28. **Build ticket, unplayed.** Revised after the [Game Director's review](review-going-home.md), checked against `next-playtest` at `b1a74316`. **Trial** covers choices the sheets leave open, including the order of checks.

## What you can do afterwards

Stuck in a hole? When you cannot heal, release and hold Heal for **3 seconds**. See a ring fill. Let go early and stay. Finish it out of a fight and stand by your last lamp. Taking ore home this way is fine. Nobody checks for a hole. Your last lamp may be in the cellar. Nobody Home's *Latchkey* takes you to your own bed instead, even after touching a newer lamp.

This answers [Nobody Home, §8 and question 2](ticket-nobody-home.md#8-what-it-gives). The [first evening](first-unity-playtest.md) needs only the lamp. Sources are [the way out](world.md), [falling and the bed](modes-and-together.md#2-falling), [decision 23](../decisions.md), [the controls](screens-and-controls.md) and [the shared button](screens-two.md).

## What is there already

| Use | Where it stops |
|---|---|
| `HealKey`, `WorldGuest.HealCosts`, `Vitals.StartHeal`, `PassLight` | On `feat/unity-world` (`3aed95f6`) `LanternTether.ReadWorldLight` consumes Heal for a friend. World play disables the Bell's `CombatControls`. Read the press once, before either can swallow it |
| `WorldHost.TouchLamps`, `SavedWorld.Lamps.Of(character.Id)` | Walking past counts. Up to 16 different Spots, newest first, **including beds**. No record of sleep. `WorldSession.StepHost` counts nobody lying down |
| `Waking.Place`, `Footing`, `WorldHost.Put`, `WorldGuest.Moved` | Joining, waking and rescue already move a player. `ToLamp` is for the fallen. [Great Lamp travel](step-3-numbers.md#shared-checks) is a separate design with a chosen destination and preload |
| `feat/nobody-gifts` (`81b3bbe1`) | First prize `ItemKind.Latchkey` 155, no effect. A House bed places the ordinary `ObjectKind.Bed` |

## 1. One press, one use

Read **F / Y** on the owner's PC, including the Host's. Choose once on the down edge. Healing, giving Light and Big Spark spend the press even when interrupted. Release before choosing again, also after a refusal, pull or broken thread.

1. Fallen players keep their own rules. A Ghost outside its boss fight holds for **1 s** to ask `ToLamp`. Keep Jump while waiting. Neither uses a key.
2. Holding a friend owns the press. Pass Light to a standing friend as today. No transfer to a Ghost, no spare action if either end cannot give or take. A friend holding **you** gets no Light from your press. You can still heal.
3. Keep the Spark chord. Heal if hurt and able to pay. Check `LightLeft` and the actual cost here, including the Lamplighter discount. Never turn a refused heal into a journey.
4. At full health **or** short of Light, try home. Show the bound button, ring and matching line from §5 immediately. If the Host finds a heal possible (live health, Light and `Armour.HealCosts`), clear the ring, do neither and show `home.heal`. The trip costs nothing and gives no heal, refill or protection. No fall or bundle.

**Trial — stay still.** Start standing (`LifeState.Stands`), seen, in play, free of any thread in either direction, pull, snare, heal, transfer or other move awaiting `Here`. No floor check at the start. Move input, jump, dash, attack (including Spark), use, opening a menu, losing control or releasing early cancels. So does a new thread, even a tap to pull, or the body's centre moving **more than ¼ Block** from its start in any direction. Check displacement against the start, never against the preceding step. Looking around is fine. Cancel on the event even if it ends in the same step.

## 2. Friends, danger and deliveries (Trial)

The Host checks §§1–2 at the press, each tick and just before moving. A failure spends the press. Check both `ThreadOf` and `HoldersOf(ThreadEnd.OnPlayer(player))`.

**Protect a friend's Ghost.** For each Ghost with a standing friend within `Falling.FriendWithin` (**60 Blocks**, centre to centre inclusive), replace only the traveller's current body with the proposed landing body. If that would leave any such Ghost with nobody in range, refuse with `home.ghost`. Use live, seen friends as in `StandingFriendsOf`. Count the traveller if still near after landing. Standing friends may split up freely.

**Slice 4.** Add each check below with the feature it serves. The first evening needs no new dangers or deliveries.

| Stop when | Exact test |
|---|---|
| A boss fights anywhere | `IsAnyFight`, including the house. A sleeping boss is fine. `guest.Fight` records where somebody **fell** |
| The Night of Lost Things is open | [2R](ticket-night-of-lost-things.md) `IsNightRunning`. Warning alone and ordinary Dim are fine. At dawn press anew |
| You were hurt | Under **5 s** since positive damage accepted by either `Hurt` or `BeHit`, by Host clock, as for Great Lamps. Exactly 5 is clear. Remember with live vitals across reconnect. A refused hit adds nothing |
| A Mob threatens you | For each live Mob warning or attacking, call `MobSight.Sees` from its centre to yours with **max(8, mob.Line.AttackFar)** Blocks inclusive. Count `Warns`, `Strikes`, `Slides`, `Hops` with positive `Line.Hit` and `Camel.IsAttack`. Ignore mere pursuit, friendly followers and threats behind stone. A Platform hides nothing |
| You carry somebody or a delivery | Refuse while carrying a Paper Man, [a warm bun](ticket-peg.md#6-the-bun) (also on your Button Mouse), [a delivery letter](ticket-postman.md#3-carry-a-letter-to-its-door) or a lost thing. Put it down, hand it over or let its own rule end it. Never drop, refresh, deliver or duplicate it here. A cold bun, Map letter and Claim tickets travel normally |

Name the load before any generic Night, thread or fight refusal. No Paper Man found in this build. `LetterLaid` alone means nobody is carrying it. Check the bun in the bag now, then its carrier when wired.

## 3. Which home

**Last lamp.** Read this character's list in **this World**, newest first. Try each still valid `LastLamps.Counts` object at its recorded origin, then the World's first lamp, then nearest good ground to that lamp. Share `Waking`'s search. Keep its right, left, then across order and its check down through open air. Never take its final unchecked fallback for a living player.

**Own bed means last slept in**, even before getting a key. Touching another bed changes only the ordinary wake list. **Trial:** tap Interact (E / D-pad up) while standing still overlapping either half of a placed bed to rest there. Use the existing interaction priority after bun and letter, outside build mode. The Host checks the current body against the bed, records its lower left Spot on accepting the rest and lets you get straight up. This is the sleep that counts. No elapsed night, valid Resident room, ownership by the builder or clock vote required. An old bed for springs never counts.

**Key.** [Step 2 Q6](step-2.md) checks `Bag.CountOf(Latchkey) > 0`. Once [3H.1](ticket-accessory-places.md) lands, register it as an [Accessory](gear-and-growing.md#every-place-a-player-has) and use only `Bag.IsWearing`. Two give one effect. Hidden still works. Looks, chest and debt do nothing. Falling and joining always use the ordinary list.

**Trial — landing.** Reuse `Footing.IsGood` for the actual body and require `CarriesAt`. Skip the starting feet Spot and bodies overlapping another standing player or live Mob. For **any** bed require an open standing place immediately beside either end at the bed's row, right first. A bed boxed in on both sides fails even if the body fits over it. Losing a room's chair or back wall changes nothing.

**Preview the real destination.** On Begin try the saved bed first with the key. Missing, blocked or no bed here means ordinary lamp search, skipping the failed bed. Never search for the next oldest *sleep*. Rebuilding a bed at that exact origin counts again on a fresh press. If nowhere fits, refuse. Never dig a landing.

Keep the chosen route (lamp, own bed or fallback), object kind and origin Spot on the Host. Repeat the search each tick and before each move. If that choice or key status changes, or no landing remains, **cancel** with `home.changed`. Never silently switch, even at 2.99 s. A different free standing place by the **same** destination is fine. Going home writes no touch or sleep of its own. Normal contact on later steps still counts.

## 4. Host, Guests and saves (Trial)

**[Allocated by the Producer](../agents/numbers.md).** Request `Home = 205`, Host message `HomeAnswer = 155`, `MovedWhy.Home = 3` (extend the reader), `SaveFile.Version = 22` for 7a. `Messages.Version` is 67 here. The Producer sets it at each wire merge. Keep reasons inside HomeAnswer. No new shared `Refusal` (29 stays free).

- **Ask.** Use ordered requests through `Decide`. One byte action. Begin uses its request number as hold id. Cancel and Held echo that id (int). Rest carries the bed Spot. Take player and stay from the connection and checked header. Use current `Seen`, never a claimed destination, key, cost or duration. Rate limit Begin and Rest. Always admit Cancel and Held for the matching live hold.
- **Answer.** Register before sending for the Host's immediate local reply. One hold per player and stay. Tag HomeAnswer as private reply or friend sign. Private echoes stay and initial request number, then one byte result (preview or arrival by each §3 route, rested, cancelled or specific §5 refusal). For a hit append seconds left rounded up, one byte. Answer even rate refusals here. A second Begin cannot replace the first. Ignore stale replies and repeats. Reject bad tags, actions and trailing bytes before mutation.
- **Friends.** Send the sign variant (player number, lamp / bed / clear) on changes using `SeesHand` and the watcher pattern in `TellHands`. Include friends coming near or joining mid-hold. Show a small lamp or bed over the traveller, lamp for fallback. No coordinates, words or ring for friends. Clear silently on cancellation, leaving view, disconnect or completion.
- **Time.** On acceptance send the preview and start the Host timer. On interruption the PC sends Cancel. At **3.00 s** continuously down send Held once. Release thereafter is fine. Require both Held and 3 s of Host time. Buffer early Held. Remain vulnerable. Process interruptions before finishes. Clear on cancellation, refusal, leave or timeout at **10 s** from Host start. Silence never moves anyone.
- **Finish.** In player number order, recheck the destination, occupancy and Ghost support **after** any earlier move that tick. Clear the hold, answer the owner, then on success `Put` that player once before testing the next. Everybody gets `Moved`. Play one ordinary [`land`](../sounds/first-world.md) per listener in earshot at arrival from that move, suppress a duplicate footfall. Never send a loose Block landing, lamp touch or heal for it.
- **Arrival.** Owner snaps, clears velocity and pull, answers `Here` as today. Keep movement and actions off until `Ground == null || Ground.Has(body)`. Keep drawing and receiving Chunks. Unknown ground is never air. The Host ignores old positions while `SentTo` is set. No glide or traps along the way. No replay for late joiners.
- **Save.** No change for lamps. After version 21, append one World part for sleep, sorted by character Guid, one Spot each, with `PackedRecord` checks. Ask the World saver on change. Reject duplicate ids, bad counts, out-of-World Spots and broken bytes before applying. A gone bed is valid data. Old Worlds start empty. Leave lamp bytes alone. Never save a press, destination in flight or damage timer.

## 5. Every line of text

Local player only. Show the bound button and ring from the first frame. **+** new Trial lines, **Δ** replaces the proposed card when slice 8 ships. Reuse [step 1](words-step-1.md), [step 2](words-step-2.md) and [step 3](words-step-3.md). The text itself stands in [step 2](words-step-2.md#going-home); if the two ever differ, that one counts. Keep normal heal, give, touch and Ghost prompts. Release, own action, disconnect, fall and a normal arrival need no line.

| When / result | Key | Line |
|---|---|---|
| World controls | + `controls.home` | Hold Heal for 3 seconds to go home when you cannot heal. |
| After a minute within 2 Blocks, if eligible | `help.last_lamp` / + `help.home_key` with key | Hold to go to your last lamp / Hold to go home |
| Full health | + `home.full` | Hold 3 seconds to return to your last lamp. |
| Hurt, short of Light | + `home.low` | Too little Light to heal. Hold 3 s for your last lamp. |
| Host finds healing possible | + `home.heal` | Release and press again to heal. |
| Lamp preview | `help.last_lamp_filling` | Going to your last lamp... |
| Ghost would be left alone | + `home.ghost` | Help your friend's Ghost first. |
| Destination changed | + `home.changed` | Your way home changed. Try again. |
| Thread / no landing | + `home.thread` / + `home.blocked` | A thread is holding you here. / No room to stand by a lamp. |
| Timeout, busy or other refusal | + `home.retry` | Stand still and try again. |
| Ground still coming | `refuse.not_arrived` | This part of the World is still coming. |
| Boss / Night | `refuse.boss_awake` / + `home.night` | Not while a boss is awake. / Wait until the Night of Lost Things ends. |
| Hurt / threatened | `map.hit` / + `home.fight` | Something hit you. Wait {number} s. / Get clear of the fight first. |
| Paper Man / warm bun | + `home.paper` / + `home.bun` | Put the Paper Man down first. / Give Peg the bun first. |
| Letter / lost thing | + `home.letter` / + `home.twin` | Deliver the letter first. / Let go of the lost thing first. |
| 7 · Interact / accepted | + `help.rest_here` / + `bed.mine` | Rest here to set your bed. / This is your bed now. |
| Rest no longer possible | + `bed.missing` | You cannot rest here. |
| 8 · Key card | Δ `item.latchkey.card` / + `item.latchkey.more` | Going home takes you to your bed. / If you cannot use it, you return to your last lamp. |
| Key pending, full / short | + `home.key_full` / + `home.key_low` | Hold 3 seconds to go home. / Too little Light to heal. Hold 3 seconds to go home. |
| Bed / fallback preview | + `help.bed_filling` / + `bed.missed` | Going to your bed... / You cannot use your bed. Going to your last lamp... |

Keep the immediate lamp instruction beside the ring. Use the lamp preview as its accessible label. With a key, use the pending line until the actual preview arrives. No sleep or key prompts on the first evening.

## 6. Slices and proofs

Build in this order. Each bold group is one sitting, even where it has several tests. Tests first, Host's own player and remote Guest. Each **Plant** is one compiling change with a visible consequence.

| Slice | Before | What happens | Then | Plant |
|---|---|---|---|---|
| **1 · Lamp search** | A touched two lamps, B none | Remove newest, cover older, block first | Older, first, nearest in turn. Nowhere safe leaves A still. B never uses A's list | Use the unchecked first Spot and entomb A |
| **2 + 3 · Press and clock** | Full, hurt at 0 Light, hurt at 2 near a lamp in Lamplighter, friend held, Ghost | Hold through completion, interruption or broken thread. Repeat after Spark. Release and press again | Home, home, heal, give, Ghost path respectively. Neither thread direction permits home. Only the new press can switch | Start home as the heal finishes |
| Same | A and B eligible | Release at 2.99, hold again for 0.01, then try a fresh 3.00. Test each §1 interruption, pull, ¼ then 0.26 displacement, last-step hit | Exactly ¼ is fine. No time carries over. Host finding enough Light gives only `home.heal` | Keep the old start time so two short holds send A home |
| Same | Ghost, one helper within 60 | Try landing 60 then 60.01 from Ghost. Add a second Ghost | Exactly 60 works. Stranding either refuses. Standing friends alone split freely | Refuse even at exactly 60 |
| **5a + 5b · Request through arrival** | Local and remote Begin, 150 ms round trip, 2% loss | Release at 2.99. Send Held early, twice, without Begin, after Cancel and after rejoin. Delay beyond 10 s | Once when due, never on release. Check immediate local reply, malformed bytes, busy, stale and delayed answers | Let an old Held finish a fresh press |
| Same | Two finish at one lamp | Try two spaces, one space, lamp removed mid-hold, missing Chunk then late join | Separate places or one stays. Removal cancels, fresh press previews older lamp. One snap, unchanged vitals, wait for ground, no replay | Switch to older lamp without asking |
| Same | Two helpers alone near one Ghost | Both finish to distant lamps together | First goes, second stays and sees `home.ghost`. Ghost remains | Check both before either moves so both leave the Ghost |
| **6 · First evening** | After swinging home, touch the first lamp and dig a hole on both PCs | Try F and Y, cancel and finish. Delay ground. Bring a friend into view mid-hold | Immediate ring and reason. Friend sees sign appear and clear silently. One nearby landing sound on success. Movement resumes on ground arrival | Enable movement immediately so the Guest falls through missing ground |
| Same | Both friends at full Light | Hold a friend, press Heal, break the thread and keep Heal down for 3 s. Repeat with room to receive Light | Full Light stays full and nobody leaves. Give still works with room | Start the ring on thread break |
| **4 · Beside each danger or delivery** | Start clear | Apply each §2 check before and during. Test warning/open, warm/cold, 4.99/5 after both damage paths | Refuse only affected players except boss and Night. Correct load named. No delivery, loss or timer reset | Let a Guest escape with the warm bun |
| Same | Short reach at 8, Moth Lamp at 9, Postman at 11 and 12 | Warn or fire at 2.99. Repeat beyond reach, through stone and in pursuit alone | Clear shots interrupt, exceptions pass. Test a Platform too | Let the traveller vanish under fire at 11 by capping reach at 8 |
| **7a + 7b · Rest and remember** | Brush A, rest in B, brush A again, touch 16 lamps | Test both halves and devices, distant forged Rest, old spring bed, two characters and Worlds, reopen, old file and each §4 corruption | Only the sleeper here remembers B. Keep a previous-version file in `SavesTests` | Save one bed for the whole World so the second character inherits B |
| **8 · Latchkey** after 2L-8 | Rest in House bed, touch newer lamp | Remove chair, wall in bed, dig it up, replace it before separate presses. Try hidden, duplicate, spare and removed mid-hold keys. Fall before travel | Bed, lamp, lamp, bed previews and arrivals. Apply §3 for each key state. Fall uses lamp | Apply the key to waking |
| Same | Bed preview showing | Friend removes bed at 2.99 s | Stay, clear both displays, show `home.changed`. Fresh press previews lamp fallback | Send traveller to lamp on the original press |

## Not in this ticket

Great Lamp and Long Thread travel, a destination list, a pause shortcut, speeding up the clock, showing everybody asleep, changing falls, new rewards or building the cargo features. The first evening stops at slice 6.
