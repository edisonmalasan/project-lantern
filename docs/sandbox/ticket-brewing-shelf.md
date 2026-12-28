# 3I.1 · The Brewing Shelf

Game Designer · 2026-12-29 · Build ticket, unplayed. Checked against `next-playtest` at `63b8c090`. [Step 3, row 3I and section 4](step-3.md) allows this to start alone in a small test World. The [Shelf numbers](step-3-numbers.md#3i--shelf) stand. **Trial** marks choices made here.

## What you can do afterwards

Build a Shelf, start two Rest potions and go exploring. Leave a friend to finish them with their Light or let the minute run out. Take one if only one fits. The other stays there for anyone, even after closing and reopening the World.

Only Rest in this ticket. Reuse the existing bottle, its 30% heal and the separate 60 s wait after drinking. Brewing starts no healing wait. Wrong mixtures, other pairs, timed effects, marking and replacement belong to 3I.2–4.

## 1. Build and place it

| Where | Pay once | Get |
|---|---|---|
| Workbench | 6 glass, 4 lead pipes, 2 brass bars | 1 Brewing Shelf in the bag |
| That Shelf, empty | 2 glass, 2 lampcaps, 1 glowbud | After 60 s of play or payment of 1 Light, 2 Rest potions **on the Shelf** |

Both recipes are stage 2 in [the table](../../tools/recipes.json). Append both to `Recipe.All` in that order after everything already merged. Pin the entire numbered list in `RecipeTests`. Cold Nose stays 45 and Long Sting 46. The Shelf uses ordinary `Crafting.Make`. Mark the Rest row as a batch. Include it in source and ingredient lookups (`Sources` and `WhatFor`). Keep it off the ordinary `CraftPage` and reject it in ordinary Check, Make and Upgrade, even beside a Shelf. A forged Make must never give instant bottles.

The [station](crafting-and-home.md#six-stations) is [2 × 1](filling-gaps.md#how-large-everything-is), like the Workbench. Trial · use the Workbench's Item group, stack of 99, station and ground rules. Both cells need support carrying feet. Walk through it. Either half selects the same `WorldObject` at its lower left, even across a Chunk edge. This is separate from the later wall shelf. No chest slots, owner lock, thread point or personal loot.

**Price and stage.** Crumb pays 8 for the Shelf by the [shop rule](ticket-shop.md), half of 6 × 0 + 4 × 3 + 2 × 2. Keep `RestPotion` at Item stage 1, stack 99. Test the brewing stage separately. Crumb still sells one for 30 and pays 6.

**Producer ruling · one named exception.** In `PricesTests.MakingNeverEarnsMoreThanSellingWhatItIsMadeOf` single out exactly the Rest batch at the Brewing Shelf. Assert it occurs once, costs the listed materials worth 6, requires 60 s or 1 Light and yields two worth 12. Keep the original check on every other recipe. No general exemption for brewing.

Test the cheapest way to buy the whole batch across **all** sellers together. Read `Prices.Sold` for every Resident and all on-sale `Stall.Stock` entries. Include new sellers, best legal discounts and bundle sizes as they arrive. If all ingredients are sold, buying 2 glass, 2 lampcaps and 1 glowbud must cost **at least the proceeds of both Rest**. Count a ticket-only offer as zero coins for this lower bound. Flag any failure to the Producer with the prices. Today none of the three is offered. Crumb cannot swap materials for glass either. Exercise the guard with mixed test sellers at 2, 2 and 4 coins per unit (12 passes), then offer a glowbud for 3 elsewhere (11 fails).

## 2. One batch for the World

The Host completes requests in receipt order, including those from its own player. Advance due batches first. A Shelf is in exactly one row.

| State | What it keeps | Allowed action and result |
|---|---|---|
| Empty | Nothing | Start one Rest batch. Move all five ingredients in together. Start at 60 s. |
| Brewing | Recipe, exact stacks paid and remaining seconds | At zero or on successful Finish replace all inputs with two bottles once. Refuse another Start with `shelf.busy`. |
| Ready | 1 or 2 finished bottles only | Take as many as fit. At zero return to Empty. Refuse Start with `shelf.take_first` until then. |

- **Start.** Recheck the Shelf and recipe before touching a stack. Follow the payment order in `Crafting`. Work backwards through the requesting player's bag, skipping favourites, then backwards through each eligible chest. Take from player-placed chests within 16 Blocks of the player as seen by the Host, nearest centre first, ties by Y then X. Test range to any chest cell. Filter `ChestsNear` to placed ones, then `Crafting.Usable` for duplicates, gone or excluded chests. Keep this order even when another player has a chest open. `PlacedChestsNear` alone gives no spending order. A found chest never pays. Reuse the copy and check in `Crafting.Try`, retain the actual Things and counts spent, and skip `AddResults` for this path. Missing even one leaves all stores untouched. A full bag can start a batch.
- **Finish (Trial).** Any standing player in reach can pay, including a friend with no ingredients. Check the same batch is still brewing, then spend exactly 1 of the requester's current Light and finish in one Host action. Use `GiveLight(player, -1)` on success and the usual life update. A pending heal rechecks its own cost at completion. No free cast, shared payment or automatic Take. With 0 Light return `NoLight` and let time run. A second Finish or one at exactly zero seconds returns `Changed` and costs nothing. A Take before completion or after emptying also returns `Changed`. Never interpret it as Take.
- **Take.** Pass the waiting stack to the requester's `Bag.Add`. Keep its returned remainder on the Shelf. Zero fit gives `NoRoom`. Leave no debt, chest deposit or loose overflow. Update the bag and learned kinds as on ordinary crafting. Recheck capacity on each request, including the second friend's.
- **Break (Trial).** Weapon hits leave a station alone. The tool breaks it through `WorldHand.Deed.TakeBack` and `ObjectHost`. Digging away either support also brings it down through `WorldObjects.LetGo`. Use one `WorldObjects.Fall` path for both. At its foot drop the Shelf Item once plus the remaining contents from the row above. Empty gives only the Shelf. Never return Light. Detach the batch before removal, cancel its timer and send the Object and loose Item changes. Today `Fall` returns only one `Drop`. Account for every extra stack, including on support loss across a Chunk seam. Reading a Guest snapshot, unloading a Chunk or saving a World must never spill it.

## 3. Time and the file

Use elapsed play seconds from `WorldHost.Tick`. Trial · count while anyone plays anywhere in the World, even while the maker is gone, fallen or a Ghost, or nobody watches the Chunk. Track active batches on the Host, including those loaded from disk. A sleeping Chunk needs neither a picture nor a separate clock. No progress with no players, while simulation is paused or between sessions. Opening a page in live play does not pause brewing. Bed speed, Bright and Dim and the PC date do nothing here.

`WorldSession.StartHost` calls Tick before joining. Establish the time at opening and again on resuming play, so a large first clock reading cannot finish a saved batch. A repeated or earlier tick adds zero. On a long step finish once before any action, break or save at that time. Advance only once per interval.

**Save with the Object.** `WorldObjects.WriteAll` and `ReadAll` use `PackedObjects`, also used for Chunk delivery. Add a bounded Shelf record only on a placed Brewing Shelf. Use a state byte, then no payload for Empty, the numbered Rest recipe, exact paid stacks and finite double seconds in (0, 60] for Brewing, or the finished Rest stack for Ready. Keep neither maker nor payer. Save the remainder at the snapshot, never a clock deadline. Keep the check number and read the old Object format (version 1 here). Old Worlds contain no Shelves. No map changes or character conversion.

Read a genuine earlier World fixture, open and resave it. Reject a wrong state, wrong recipe, extra or missing ingredients, more than five input stacks, illegal Thing, negative, zero or nonfinite time, time over 60, wrong output, 0 or 3 bottles, short or trailing data. Reject bad records before replacing anything. A save at the boundary holds finished doses. Keep the existing recovery from the previous good file.

## 4. Friends and the page

Trial · keep one reliable ordered Shelf request with the usual stay, request number and position, then lower-left Spot, Shelf state number, action and, for Start only, recipe number. Reuse `WorldHost.Decide` for complete reading, stay, rising request numbers and press limits. Reject unknown tags, bad lengths and trailing data before acting. Register pending **before** sending, as the Host's own reply can be immediate.

- Give each placed Shelf a fresh Host number, unique within this play session. Renew on each Start. Keep it through completion and all Takes until the next Start. Two friends can split a batch and a break after the last Take still drops the empty Shelf. A delayed request cannot spend on the next batch or a replacement at the same Spot. Append the seen number to `TakeObject` only for a Shelf. Reject a stale break before `ObjectHost.Decide`. No request specifies a duration, payer, chest, yield or quantity.
- Check standing, current Shelf and number, then Use reach for every action. As for `MayUseChest`, refuse `IsFarFromThere` (over 3 Blocks from the Host sample) and require the reported centre within `Body.Reach`, 5 inclusive, of either cell centre. Also check the player's latest Host position is still within 5. Knowing a Chunk or being within crafting range grants no Use. A fallen player or Ghost cannot operate it. Close on leaving reach, falling, removal or lost ground. Closing a page or leaving never rolls back a completed action.
- Call `WorldObjects.Changed` on a state or count change. Send the whole Shelf state and number with the lower-left Chunk's Objects to its viewers, including on join and return. Reissue session numbers on load. A page looks up the Shelf again after `WorldObjects.Replace`. Use `TellObjects` for affected chest Chunks too. One update per changed Chunk, none per countdown tick. Send bag and Light changes to the usual recipients and finish with numbered `Done`. Use the live interest filter when 3S.2 lands. Reuse `Changed` for stale state, missing inputs or an unavailable recipe. Return `NoLight`, `NoRoom` and `TooFar` for their specific refusals. Read the confirmed state for the busy or ready reason. A distant friend gets no private bag details. On return replace stale state before enabling Use.
- At 150 ms round trip and 2% loss let reliable delivery retry. Show the last confirmed state with the pending action disabled. Estimate the countdown locally, round positive seconds up, and wait at zero for confirmation. Never predict payment, bottles, a drop or another action. A repeated request is ignored. A duplicate reply must not clear a newer pending press. Lost connection clears pending work. Rejoin from fresh state without resending. A held button never pays and then takes.

Follow [both pictures](screens-three.md#brewing-on-the-shelf) and [the words](words-step-3.md#3-potions-and-the-brewing-shelf). E or tap D-pad up opens. A travel cancellation consumes that press. Click, Enter or A chooses the focused action. Esc or B closes. Use `shelf.title`, `shelf.recipes` and `item.rest_potion`. For now show only Rest in place of the drawings' Miner's example. Trial · select the Rest row to start, showing `craft.have_of` for each cost. Keep the [notebook](crafting-and-home.md#brewing-try-things) separate.

Show `shelf.left`, `shelf.finish` and `shelf.break_brew` while brewing. Then `shelf.waiting` out of 2, `shelf.anyone` above `shelf.take` and `shelf.break_done.one` or `shelf.break_done`. Show `refuse.no_light` with 1, `refuse.bag_full`, `refuse.too_far` or `refuse.changed` as appropriate. Keep health and warnings visible.

## 5. Slices and proofs

Write each failing case first. Plant each mistake separately. Keep work in Rules until the Unity checks. Build 1–2 first. Use rule fixtures for 3–7 before exposing batch actions. Connect the file and both ends of the wire in 8–10. Run the shared cases once as Host and once as Guest.

| Slice | Given, when, then | Mistake to plant | Later in Unity |
|---|---|---|---|
| 1 · Tables | Compare both rows to the sheet. Make the Shelf with exactly 6/4/2, then one pipe short. Get one Shelf or no change. Check old recipe numbers, stage, sources, prices and the 12/11 test above. Direct Make of Rest fails. | Insert before Long Sting. Permit immediate bottles. Look only at Crumb's prices. | Workbench card, cost and icon |
| 2 · Object | Place across a Chunk seam with either support missing, then both present. Fail twice then find the same empty Shelf from both ends. A second placement over it spends nothing. Empty take-back returns one Item. | Check only left support or store two Shelves. | Aim at either half, walk through |
| 3 · Payment | Favourite pair in bag, one loose lampcap, other inputs split across two chests. At 16 use the eligible chest. Repeat with a full bag and all inputs in that chest. At 16.01, found or excluded, leave everything unchanged. Race two Starts on one Shelf and two Shelves sharing one supply. Only one succeeds. | Spend the favourite or take glass before checking glowbud. | Counts and disabled rows |
| 4 · Clock | Start two Shelves 10 s apart. Leave the Chunk. At 59.99 both brew. At 60 only the first has two. Jump to 1000, both have two. Separately leave at 20 s. With nobody playing for a day, 40 s still remain. | Tick only visible Shelves or advance on first load. | Progress strip, sleeping and return |
| 5 · Finish | Two friends with 1 each finish at 59.99. First has 0, second 1. Reverse order. At 60 both keep 1. On a fresh batch a player at 0 leaves it brewing, a friend at 1 finishes it. Neither gets bottles until Take. | Charge before testing expiry or charge the maker. | Focus, flame and refusal |
| 6 · Take | All other places full, Rest pile 99, 98 or 97. Take 0, 1 or 2. Two empty bags racing get 2 and 0. One free dose then a friend gets 1 each. | Clear all after a partial Take. | One bottle left, full bag |
| 7 · Break | A weapon hit changes nothing. Take back or dig under either end at 59.99 and 60. Check `Shelf + 2/2/1` versus `Shelf + 2 Rest`. Taking one or both first leaves one bottle or none to drop. Break first and Take fails. Tick again, no extra drops. | Run the timer after removal or spill twice. | Tool versus weapon, loose stacks |
| 8 · File | Save after 20 s. Reopen tomorrow at Host clock 1000 with 40 left. Save after taking one. Another friend reloads and takes the last. Test old and corrupt files above, including a bad time with a valid check number. | Save the end time or restore two after taking one. | Quit and reopen at both stages |
| 9 · Requests | Test all three actions as Host and Guest at 5 (yes) and 5.01 (no), as Ghost (no) and after walking out before acceptance (no). Delay a Finish through break and replacement, duplicate Start and Take, send a previous stay and malformed bytes. No second spend, grant or changed replacement. | Trust the Spot alone or subscribe after sending. | Keyboard and controller, close mid-request |
| 10 · Delivery | Four players at 150 ms and 2% loss. Drop the first request, update and answer in separate runs. Maker leaves, two race, fourth arrives late. All see the same remainder. Reenter after a distant break. | Send only to the maker or use stale Chunk contents. | 1280 × 720 and 1920 × 1080, delayed replies, warnings |

**Queue with the Producer.** Follow [section 4](step-3.md) for shared edits. Keep the feature in its own files. Gear queues tables, World queues Tick, save and network changes. [Numbers needed](../agents/numbers.md) · one ItemKind, one ObjectKind, two appended recipes, one Guest request and the changed Object, message and save versions, each **next free at the merge**. Reuse Objects, Done and the existing refusal numbers. Follow the shared `Saves.KnownKinds` policy. Keep old peer refusal and the previous file tests. No numbers claimed.
