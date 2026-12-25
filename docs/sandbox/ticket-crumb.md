# 2G · Somebody is knocking

One player digs, another gives the Light, and all four can meet the same baker at home. Building a room may come before the rescue or long afterwards. Crumb works at the first lamp in the meantime.

For [step 2](step-2.md), rules first. Based on [how Residents arrive](crafting-and-home.md#somebody-is-knocking-how-they-arrive), [the pocket](first-world-maker.md), [the words](words-step-2.md#somebody-is-knocking), [rooms](ticket-rooms.md) at `c3c1f081` and the door and conversation in `screens-two.md` on `docs/screens-step-2`. **LD** marks decisions by the Level Designer for review. No playtest yet.

## Find them

Read the World's Plan. Only a World with the Crumb find has this rescue. In the larger World both ways round, the seven Blocks you dig are 184 through 190. The climb from feet to feet is **nine**. Here the first lamp is to the left. The middle column stays put when the seed turns the land round.

```text
      395  400  405
192   ...........
191   .Lw..S.....   L first lamp, w waiting place, S start
190   #####|#####   grass
189   #####|#####
188   #####|#####
187   #####|#####   | ground the player has taken out
186   #####|#####
185   #####|#####
184   #####|#####
183   #####c#####   head
182   #####C#####   feet
181   ###########   support
```

| What | Where and when |
|---|---|
| Stopped Crumb | The existing 1 × 2 object at (400,182). It shares space with a player. No hit, collection, falling Block or loss of support may remove or bury the figure. **LD** Keep its two Spots and the single support under it until waking. The rest of the pocket can be dug. |
| First lamp | The Plan's lamp on the start row 3 to 6 columns from the start, here (396,191). Never follow a player's change of waking lamp. |
| Knock | At World clock time 240 s and afterwards while stopped. Within 40 Blocks inclusive, through ground. **LD** For each listener use distance between middles, nearest stopped knocker only, ties by Resident kind. Three soft wooden taps at 0, 0.3 and 0.6 s in each 4 s from 240. Gain 1 at contact down linearly to 0.1 at 40, silent beyond. Use the direction to the figure, straight down at the start. |
| Without sound | Lean the listener's flame on the same beats, show `help.knock` on the first heard. In clear sight show `help.wake_thread`, then `help.wake` while tied. Keep Crumb's wooden head dark and the thread visible by [the style sheet](../design-system/style.md). |

**LD · Waking.** Finding them early works. Use the existing `Hold` and `LetGo` with `ThreadTo.Object`. On both PCs give **only stopped Crumb** a wake interaction. Check both cells from the player's reported body middle, using the usual position check, clear thread line and reach of 6 Blocks. Aim at the nearer visible cell centre, ties to the lower. Keep the bottom Spot as identity even when only the head shows. Bypass the ordinary hook test and top-only aim for this interaction. No swinging, Reel flight or hook attacks (including ThreadSpark). A side opening counts too. Holding here steadies the thread without moving either body. Keep holding for 0.5 s of play to give 1 Light. A tap gives nothing. Release, hit that breaks the hold, healing, falling, leaving, losing sight or range cancels the time. At zero Light show `refuse.no_light` for 1 and require a fresh hold.

Time from Host receipt of the accepted hold, in play seconds. On each Host tick and at completion recheck the same numbered hold, standing player, stopped figure, both cells for sight and range, and Light. One visible cell in range suffices. At receipt of `LetGo` first settle a valid hold that has reached 0.50 s, otherwise cancel it. A new hold starts from zero. **Light counts only at these moments:** if it goes to 0 and comes back between two ticks, the hold goes on, and whoever lets go before the tick hears nothing (Producer, 2026-12-26). In Host order the first valid completion spends exactly 1 Light, ends every hold on this figure, removes the stopped object without a drop, frees its support and starts the awake Resident at the same feet, together. A second completion or repeated request spends nothing. Tell everyone `resident.awake` with the winner and `crumb.wake` once, then `resident.follows` to the rescuer. No later join repeats these.

## Walk home

**LD · All movement here.** Head for the first lamp, even if the rescuer stays below, falls or leaves. Walk beside them if they go home. No escort leash. Use a 1 × 2 body, one step every 0.25 s of play, no collision with players. Never dig, place, swing, use an instant move through rock or change a door to get there.

1. A standing Spot has two cells clear and firm ground or a Platform underfoot. Walk one column either way on level ground or one row up or down. On a step up rise first, on a step down cross first. Each diagonal is one step. Check both cells at every intermediate Spot, but commit and save only the destination when the step finishes. Mid-step saves keep the starting Spot. Platforms can be passed from below. A door is passable to a Resident in either state. Furniture and people leave the way clear.
2. In a shaft climb straight up or down one row at a time if **either side of the lower foot cell is firm**, or there is a Platform at that lower foot cell. Both bodies must fit. A climb may stop against that wall. At the lip a grip at the lower foot cell permits the last rise even if the destination has neither wall nor floor. Require an immediate clear step sideways onto a supported bank. Allow that exit **before** testing for a fall. If saved at the lip, recognise it again by the grip one row below and take the exit first. If both exits close, descend to the grip. Thus in column 400 beside solid banks the feet go 182, 183, …, 190, 191, then across to 397. For a wider shaft use either bank. A bare column in mid-air is no ladder. **For the player** a straight dig can be climbed with Platforms at 184, 187 and 190 after waking, landings at 185, 188 and 191. Crumb needs none.
3. Run one breadth-first search from Crumb per route decision. Every step costs one, including a rise to the lip and, separately, its exit. Visit neighbours in a fixed order, use the same distances for all doors, keep the chosen path and recheck its next step before moving. Replan when invalidated. With no complete way, wait at the last safe footing, the pocket itself if blocked at the outset. If a route breaks mid-climb, hold there while the grip lasts. Retry after ground, object or goal changes, including opening a detour far from Crumb. Never require another wake. If the footing goes, drop to the first clear landing below. A drop that has begun goes past every grip, and it stays a drop when it is saved halfway and opened again. If trapped inside a new solid with no way out or lost below the World, use the fall rule. In step 2 nothing else makes a Resident fall.
4. Aim one column from the lamp towards the start, then one beyond it on the other side. If the lamp was taken, use the start instead. Require standing support even at the start. The unsupported lip itself never counts. If those places fail, take the nearest reachable standing Spot **on the start row**, within 6 columns of the target, ties by lower column. Never count a ledge under the lamp. If none, use the blocked rule. On arrival with no free room show `resident.waits` and `resident.waits.do`. Use `crumb.no_room` here. Never say they reached the lamp while still below it.

## A home for one

**LD · Choosing a room.** Once at the lamp, check existing doors even if nobody has read a card. Look again on changes to rooms, boss places, occupancy or a blocked route, never scan the World every picture. A finished crooked house counts on the same terms. Check both sides of each door, using a point half a Block inside that side for the horizontal position. Use the side actually returned by `RoomCheck.FromDoor`, passing a point on that side to subsequent room checks. Keep one candidate per interior (same `First`), with its reachable doorway and a standing Spot just inside. For two entrances keep the shorter route. Prefer fewest steps from Crumb, then lower door column, row, then left side. Resolve simultaneous choices in ascending Resident kind order. Skip an interior already promised to another Resident, including via its other door. A sealed-off room stays free. Stay at the lamp if none can be reached.

| Moment | Host rule in 2F |
|---|---|
| Set out | Require `SavedWorld.Rooms.IsFreeRoom` at the chosen door and side. All eight checks apply. The intended room alone shows `WaitingResident = Crumb` at either door. On a change of intention call `WorldRooms.AllChanged` and fill `WaitingResident` before comparing watched reports. Send changed cards even if the room itself has not changed. A destination grants no occupancy. |
| Arrive just inside | Check the door still exists and the interior still contains the arrival Spot. Recheck free and call `Assign` with the same side in one Host turn. Only success gives `resident.moved_in`. Both doors show Crumb and the same `MovedInBright` (day + 1). |
| A door goes, a room fails or somebody gets there first | Drop the intention, refresh both cards and choose again from here. If none, return to the lamp. Never call `Assign` on a missing door. |
| A wall goes after moving in | Keep the home and date as 2F does. Show the fault on the door. Do not evict a Resident during repairs. Use `HomeOf` for the room anchor, which need not be a place to stand. |

**LD · Meeting Crumb.** E within 3 Blocks, middle to middle, when both stand and the player is not healing. Offer the conversation at the lamp too. Use `crumb.hello_1` through `crumb.hello_4` without immediate repeats for ordinary greetings. Give 2H the awake and standing flags, position and hit or fall notices. While any customer has the shop open, defer voluntary steps and departures, then recheck. Before setting out for a room, Crumb also waits up to 10 seconds while somebody is within 3 Blocks: [2I, section 10](ticket-ask-crumb.md#10-crumb-waits-for-whoever-reads). Prices, trading and buyback belong to 2H, tips to 2I, Peg and the bun to 2J.

**LD · Falling.** A fall reported by play hides Crumb, cancels talk and intentions and says `resident.fell`. Keep any assigned room. At the first change of World day after the fall, or on loading if that day has already arrived, return once to the nearest clear standing Spot inside that home by distance to its anchor, ties by row then column. Otherwise use the lamp rule without erasing an existing assignment. For this return there is no route to walk. Test clear standing space on the start row directly. If no safe Spot exists, mark return pending and retry on changes without waiting for another Bright. No second Light, rescue or move-in date. A hit on the **player** ends their conversation. A hit on Crumb without a fall does not.

**What can make a Resident fall.** In step 2 [no attack does](review-places-step-2.md#what-can-make-a-resident-fall): no Mob, trap, World Event, player or boss hurts a Resident, nor do the Night's cross things. Shots and blows pass them by. **Only the ground can:** shut inside a new solid Block with no way out, or lost below the World. Keep the code for hits and falls, with an empty list of attacks. In step 5 Residents throw things, and the list fills. Test a fall by the ground, and one reported directly.

**When a boss wakes,** a Resident standing in his place is put home at once, and stays there until the fight is over. That is no fall: no `resident.fell`, no waiting for the Bright. Talk and shop with them end. Choose the Spot as for the return above, so without a home it is the lamp rule. Afterwards they go on as before. **The Resident message says it once,** with a mark of its own, *sent home*, in the update that moves them. A PC must not guess it from the feet, which also jump after a late message. The mark is an event: it is not saved, and whoever joins later does not get it.

## Across PCs and a save

- The Host runs the same rules for its own player. A Guest asks to begin or end a hold by target and request identity. Derive the player from the connection. Ignore stale starts and releases. A Guest never supplies elapsed time, payment, a destination or a room verdict. Use the Resident message for state (**number from the Producer**). No new request, thread target or Item.
- Send the normal Light, thread, object Chunk and watched door updates. Send the Resident kind, state, feet and next step with its start time on change, reliably in order. A Guest draws between them and derives knocks locally from the clock and stopped position, also outside the visible Chunks. Unknown ground cannot authorize a hold. A late join gets the current facts before showing the figure, never both object and walker. One-off lines are events, never replayed from state.
- **LD** Define one appended World save section up front for all five slices. Keep absence, stopped, going to lamp, waiting, going to room, housed, fallen, return pending or legacy restoration pending, last completed foot Spot, intended door and side if any, and day of fall if fallen. Keep occupancy and date only in 2F. Request a save on wake, arrival, move-in, fall, entering either pending state and return. Restore from the last completed step, recheck the ground and rebuild the route. **A drop in progress is the highest bit (0x80) of the act byte, in the file only,** and valid only on the way to the lamp or to a room: feet alone do not tell a drop from a climb beside a wall. No holds, customers or timers of a step survive closing. Both pending states persist across saves. They have no visible body, use the home or lamp for return and the Plan's pocket for restoration, and retry on loading and ground changes. Reject impossible kinds, duplicate figures, out-of-bounds feet or future fall days before applying.
- Older saves without this section use the Plan and existing object. No find means no Crumb. A stopped figure stays stopped. **LD** If a larger legacy World lost the object by digging its support, restore a stopped figure at the nearest clear footing to the pocket, ties by row then column, without overwriting builds. If none, mark legacy restoration pending. Respect any existing 2F home instead of making a second baker.

## Slices and proofs

Write the failing example first. Use small drawn Worlds through the Host and Guest as in the door tests, and round trips through Saves. Each slice includes its join and reopen case.

| Slice | Needs | What to prove |
|---|---|---|
| 2G-1 · Hear | 2A, pocket from 2b or the drawing | 239.99 s silent, 240 first knock. At 40 yes, beyond no. Two listeners on opposite sides, muted cue, only one knocker. Dig below the figure. Old World without the find stays quiet. |
| 2G-2 · Wake | 1, thread and Light | Both cells hidden, release at 0.49, zero Light, disconnect and a Ghost all spend zero. Only the lower cell visible and release at 0.50 succeeds. Re-holding cannot resume an old timer. Two friends finish together, one pays, one figure walks. Rejoin before and after the payment. |
| 2G-3 · Get home | 2 | Both lamp sides, the nine rises, a bank and a bare shaft. Plug row 187 before waking, then during the climb. A sealed ledge two below the lamp never counts. Remove the plug far from Crumb and reach the lamp. Reopen at the unsupported lip and during a diagonal. Remove the lamp. Leave the rescuer behind. |
| 2G-4 · Move in | 3 and 2F | A room built first and one finished later without reading a card. Two doors, two competing Residents, a broken route, a removed door, a repaired wall. Card changes reach both watchers. Reopen on a later day with the original date. |
| 2G-5 · Return | 4 | Hit Crumb with a Mob, a cross boot, a blade and a boss's attack: nothing happens. Close a Block round Crumb: a fall. Wake a boss with Crumb in his place, with and without a room: home or at the lamp, there until the fight is over, no fall; Host and Guest each hear *sent home* once, also when the new Spot is 2 Blocks away. A step that arrives 0.5 s late, and a join after it, raise nothing. Fall just before Bright, save, cross Bright, return once. Try without a room and with a filled anchor. Reopen both pending states, clear one safe place and see just one figure. A pretend busy customer delays a move until the last customer closes. No dependency on the shop implementation. |
