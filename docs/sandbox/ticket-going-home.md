# Going home by holding Heal

Game Designer, 2026-12-28. **Build ticket, unplayed.** Checked the rules on `next-playtest` at `4eab65ef`. **Trial** covers every choice below that the linked sheets leave open, including the numbers, words marked + and order of checks.

## What you can do afterwards

Stuck in a hole? When you can no longer heal, release and hold Heal for **3 seconds**. See a ring fill. Let go early and stay. Finish it out of a fight and stand by your last lamp, with everything you had. Nobody Home's *Latchkey* takes you to your own bed instead, even after touching a newer lamp.

This answers [Nobody Home, §8 and question 2](ticket-nobody-home.md#8-what-it-gives). The [first evening](first-unity-playtest.md) needs only the lamp. Sources are [the way out](world.md), [falling and the bed](modes-and-together.md#2-falling), [decision 23](../decisions.md), [the controls](screens-and-controls.md) and [the shared button](screens-two.md).

## What is there already

| Use | Where it stops |
|---|---|
| `HealKey`, `WorldGuest.HealCosts`, `Vitals.StartHeal`, `PassLight` | On `feat/unity-world` (`3aed95f6`) `LanternTether.ReadWorldLight` consumes Heal for a friend. World play disables the Bell's `CombatControls`. Read the press once, before either can swallow it |
| `WorldHost.TouchLamps`, `SavedWorld.Lamps.Of(character.Id)` | Walking past counts. Up to 16 different Spots, newest first, **including beds**. No record of sleep. `WorldSession.StepHost` counts nobody lying down |
| `Waking.Place`, `Footing`, `WorldHost.Put`, `WorldGuest.Moved` | Joining, waking and rescue already move a player. `ToLamp` is for the fallen. [Great Lamp travel](step-3-numbers.md#shared-checks) is a separate design with a chosen destination and preload |
| `feat/nobody-gifts` (`81b3bbe1`) | First prize `ItemKind.Latchkey` 155, no effect. A House bed places the ordinary `ObjectKind.Bed` |

## 1. One press, one use

Read **F / Y** on the owner's PC, including the Host's. Choose once on the down edge. No repeat until up, including after a refusal, pull, broken thread, heal finishing or Big Spark spending the press.

1. Fallen players keep their own rules. A Ghost outside its boss fight holds for **1 s** to ask `ToLamp`. Keep Jump while waiting. Neither uses a key.
2. Holding a friend owns the press. Pass Light to a standing friend as today. No transfer to a Ghost, no spare action if either end cannot give or take. A friend holding **you** gets no Light from your press. You can still heal.
3. Heal if hurt and able to pay. Check `LightLeft` and the actual cost here, including the Lamplighter discount, then let the Host check live health and `Armour.HealCosts`. Never turn a refused heal into a journey. Keep the Spark chord.
4. At full health **or** short of Light, try home. No Light required. No healing, refill, protection, fall, bundle or charge for the trip.

**Trial — stay still.** Start standing (`LifeState.Stands`), seen, in play, free of any thread in either direction, pull, snare, heal, transfer or other move awaiting `Here`. No floor check at the start. Move input, jump, dash, attack (including Spark), use, opening a menu, losing control or releasing early cancels. So does a new thread, even a tap to pull, or the body's centre moving **more than ¼ Block** from its start in any direction. Check displacement against the start, never against the preceding step. Looking around is fine. Cancel on the event even if it ends in the same step.

## 2. Out of a fight (Trial)

The Host checks §§1–2 at the press, each tick and just before moving. First failure wins. A failure spends the press. Check both `ThreadOf` and `HoldersOf(ThreadEnd.OnPlayer(player))`. Reject a home request if a heal can start, even if the PC thought otherwise.

| Stop when | Exact test |
|---|---|
| A boss fights anywhere | `IsAnyFight`, including the house. A sleeping boss is fine. `guest.Fight` records where somebody **fell** |
| The Night of Lost Things is open | [2R](ticket-night-of-lost-things.md) `IsNightRunning` on `feat/night-cross`. Warning alone and ordinary Dim are fine. At dawn press anew |
| You were hurt | Under **5 s** since positive damage accepted by either `Hurt` or `BeHit`, by Host clock, as for Great Lamps. Exactly 5 is clear. Remember with live vitals across reconnect. A refused hit adds nothing |
| A Mob threatens you | `MobsThere` has a live Mob in `Warns`, `Strikes`, `Slides` or `Kicks` with `MobSight.Sees` from its centre to yours within **8** inclusive. Mere pursuit, a friendly follower or a Mob behind stone cannot strand a digger. There is no common target id in `MobState` |
| You carry somebody or a delivery | Refuse while carrying a Paper Man, [a warm bun](ticket-peg.md#6-the-bun) (also on your Button Mouse), [a delivery letter](ticket-postman.md#3-carry-a-letter-to-its-door) or a lost thing. Put it down, hand it over or let its own rule end it. Never drop, refresh, deliver or duplicate it here. A cold bun, Map letter and Claim tickets travel normally |

Test each carry as its ticket lands. No Paper Man found in this build. `LetterLaid` alone means nobody is carrying it. Check the bun in the bag now, then its carrier when wired. The Night and thread checks already cover a held twin. The small World need not wait for any of them.

## 3. Which home

**Last lamp.** Read this character's list in **this World**, newest first. Try each still valid `LastLamps.Counts` object at its recorded origin, then the World's first lamp, then nearest good ground to that lamp. Share `Waking`'s search. Keep its right, left, then across order and its check down through open air. Never take its final unchecked fallback for a living player.

**Own bed means last slept in**, even before getting a key. Touching another bed changes only the ordinary wake list. **Trial:** tap Interact (E / D-pad up) while standing still overlapping either half of a placed bed to rest there. Use the existing interaction priority after bun and letter, outside build mode. The Host checks the current body against the bed, records its lower left Spot on accepting the rest and lets you get straight up. This is the sleep that counts. No elapsed night, valid Resident room, ownership by the builder or clock vote required. An old bed for springs never counts.

**Key.** [Step 2 Q6](step-2.md) checks `Bag.CountOf(Latchkey) > 0`. Once [3H.1](ticket-accessory-places.md) lands, register it as an [Accessory](gear-and-growing.md#every-place-a-player-has) and use only `Bag.IsWearing`. Two give one effect. Hidden still works. Looks, chest and debt do nothing. Cancel if key status changes during the hold. Falling and joining always use the ordinary list.

**Trial — landing.** Reuse `Footing.IsGood` for the actual body and require `CarriesAt`. Skip the starting feet Spot and bodies overlapping another standing player or live Mob. For **any** bed require an open standing place immediately beside either end at the bed's row, right first. A bed boxed in on both sides fails even if the body fits over it. Losing a room's chair or back wall changes nothing.

With the key try the saved bed first. Missing, blocked or no bed here means ordinary lamp search, skipping the failed bed. Never search for the next oldest *sleep*. As with lamps, rebuilding a bed at that exact origin counts again. Resolve two finishes on the same tick in player number order, putting each before testing the next. If nowhere fits, stay put. Never dig a landing. Going home writes no touch or sleep of its own. Normal contact on later steps still counts.

## 4. Host, Guests and saves (Trial)

- Use the existing ordered requests through `Decide`. **Home** carries a byte action. **Begin** uses its request number as the hold id. **Cancel** and **Held** echo that id (int). **Rest** carries the bed Spot. The normal header supplies the stay, number and position. Use the connection and current `Seen`, never a claimed destination, player, key, cost or duration. Rate limit Begin and Rest. Let Cancel and Held through even when out of presses, only for the matching live hold.
- Register before sending (the Host's own `WorldGuest` can hear back immediately). One hold per player and stay. **HomeAnswer**, owner only, echoes stay and initiating request number, one byte result (preview lamp/bed, arrived lamp/bed/fallback, rested, cancelled or a §5 refusal) and for a hit one byte seconds left rounded up. Route even a rate refusal here. A second Begin cannot replace the first. Ignore stale replies and repeats. Reject malformed actions and trailing bytes before mutation.
- Fill the local ring from the press. The Host previews lamp or bed and starts its own timer. On interruption send Cancel. At **3.00 s** continuously down send Held once. Release thereafter is fine. **Both** Held and 3 s of Host time are required. Buffer an early Held until then. Stay vulnerable. Process interruptions before finishes, repeat the landing search at departure. Clear on cancellation, refusal, leave or timeout at **10 s** from Host start. No move on silence.
- Success clears the hold, then `Put` once with a new `MovedWhy.Home` (extend the reader). Everybody gets `Moved`. The owner snaps, clears velocity and pull, answers `Here` as today and keeps movement and actions off until `Ground == null || Ground.Has(body)`. Keep drawing and receiving Chunks. Unknown ground is never air. The Host ignores old positions while `SentTo` is set. No glide or traps along the way. A late join sees ordinary current positions, never a past trip.
- Lamp only needs **no save change**. For sleep append one World part to `SaveFile`, sorted by character Guid, one Spot each, with the usual `PackedRecord` checks. Ask the World saver after a change. Reject duplicate ids, bad counts, out-of-World Spots and broken bytes before applying. A gone bed is valid data. Old Worlds start empty. Leave the lamp bytes alone. Never save a press, destination in flight or damage timer.

**Needed from the Producer, unclaimed** ([numbers](../agents/numbers.md)): one request, one Host message, one appended move reason and the next `Messages.Version` at each wire change. One `SaveFile.Version` for sleep only. No new Item or shared Refusal.

## 5. Every line of text

Only the owner sees the ring and one line. Show the bound button beside a prompt. **+** means Trial text for the Writer. Otherwise reuse [step 1](words-step-1.md), [step 2](words-step-2.md) and [step 3](words-step-3.md). Keep ordinary healing, passing, touching and Ghost prompts unchanged.

| When / result | Key | Line |
|---|---|---|
| World controls | + `controls.home` | Hold Heal for 3 seconds to go home when you cannot heal. |
| After a minute within 2 Blocks, if eligible | `help.last_lamp` / + `help.home_key` when the key works | Hold to go to your last lamp / Hold to go home |
| Ring, after the Host names the destination | `help.last_lamp_filling` / + `help.bed_filling` | Going to your last lamp... / Going to your bed... |
| Bed available / Rest accepted | + `help.rest_here` / + `bed.mine` | Rest here / This is your bed now. |
| Key card, only once usable | `item.latchkey.card` | Hold heal for 3 seconds, and you are at your own bed. |
| Arrived by lamp because the key found no usable bed | + `bed.missed` | No bed to come back to. You went to your lamp. |
| Boss / Night | `refuse.boss_awake` / + `home.night` | Not while a boss is awake. / Wait until the Night of Lost Things ends. |
| Hurt / threatened | `map.hit` / + `home.fight` | Something hit you. Wait {number} s. / Get clear of the fight first. |
| Carrying / thread attached | + `home.carry` / + `home.thread` | Finish carrying that first. / A thread is holding you here. |
| No landing / Rest no longer possible | + `home.blocked` / + `bed.missing` | No room to stand by a lamp. / You cannot rest here. |
| Timeout, busy or other refusal | + `home.retry` | Stand still and try again. |
| Ground still coming | `refuse.not_arrived` | This part of the World is still coming. |

On release, own action, loss of connection or fall clear quietly. A normal arrival needs no line. Send the owner the final result **before** `Moved`, even if the destination changed. No lamp coordinates in the preview.

## 6. Slices and proofs

One sitting apiece. Tests first, including the Host's own player and a remote Guest. Each **Plant** is a separate compiling change that must fail a named case in that row.

| Slice · needs | Before | What happens | Then | Plant |
|---|---|---|---|---|
| 1 · Lamp search, now | A touched two lamps, B none | Remove the newest, cover the other, block the first | Try older, first, nearest in turn. No valid ground leaves A still. B has no use of A's list | Return the unchecked first Spot |
| 2 · Press, now | Full, hurt at 0 Light, hurt at 2 near a lamp in Lamplighter, friend held, Ghost | Hold through heal or broken thread, then release and press again | Home, home, heal, give, Ghost path respectively. Only the new press can switch | Poll held instead of the edge |
| 3 · Host clock, now | Eligible A and B | Release A at 2.99. B finishes at 3.00. Repeat with a pull, ¼ then 0.26 displacement or hit on the last step | Only completed, uninterrupted holds count. Exactly ¼ is fine. Test each action in §1 | Sum time across releases |
| 4 · Fight and load, after 3 | Start clear | Turn on each §2 gate separately before and during. Test warning/open, stone/air at 8, 4.99/5 after both damage paths, warm/cold | Check each player separately except for boss and Night. No delivery, item loss or new timer | Miss Guest damage or count a blocked warning |
| 5a · Requests, after 2–4 and message allocation | Local and remote Begin | Send Held early, twice, without Begin, after Cancel and after rejoin. Delay one beyond 10 s | Accept once when due. Check synchronous reply, malformed bytes, busy and stale answers | Ignore the echoed id |
| 5b · Arrival, after 1 and 5a | Same lamp, 150 ms round trip and 2% loss | Both finish. Repeat with one space, a lamp removed mid-hold and a late join | Distinct places or one stays. Older lamp on removal. One snap per success, unchanged vitals, no replay | Omit the occupancy check |
| 6 · First evening, after 5b and World shell | Touch a lamp, dig in elsewhere on both PCs | Try F and Y, cancel, finish with a Chunk missing, then receive it | Give Light still works. Ring clears, movement resumes on ground arrival | Enable movement immediately |
| 7a · Bed record, file allocation | Record A for one of two characters | Save, reopen, try another World, an old file and each damaged record in §4 | Only that character here remembers A. Keep a previous-version file in `SavesTests` | Share A across characters |
| 7b · Rest, after 5a and 7a | Brush A, sleep in B, touch 16 lamps | Send a distant Rest, try an old bed, reopen | B alone remembered. Test both halves and both devices | Infer sleep from touches |
| 8 · Key, after 6, 7b and 2L-8 | Sleep in a House bed then touch a lamp | Remove chair, wall in bed, dig it up, replace it. Try hidden, duplicate, spare and removed mid-hold keys. Fall before travelling | Bed, lamp, lamp, bed. Apply §3 for each key state. Fall still uses lamp | Use the newest touch or apply key to Wake |

## Not in this ticket

Great Lamp and Long Thread travel, a pause-menu shortcut, speeding up the clock or showing everybody asleep, changing falls, new rewards, and building any of the cargo features. The first evening stops at slice 6. The key card waits for slice 8.
