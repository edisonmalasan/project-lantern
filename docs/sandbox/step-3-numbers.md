# Step 3 numbers for review

**Approved for trial by the Producer, 2026-12-26.** This covers the values through e6ef4cbd, including substitutes before Tunings, all ten [land cards](#3q-and-3a5--land-cards) and all sixteen [boss cards](#3p--the-four-sets). Q5 is satisfied for those 26. Keep **Trial** until played. **QA additions** below identify new test boundaries supplied after that approval.

## Which tests need numbers

Read with [the tickets](step-3.md) and [the drawings](places-step-3.md) and decision 75. **Kept** means already specified. **Trial** means a value to try in play, including any new tie or boundary rule. In a mixed table the source column is kept and the proposed column is trial. All distances in Blocks, speeds per second, times in seconds unless marked. These are rule tests. Play and #26 measurements still matter.

| Slice | What to put in a test before it can pass | Where to start |
|---|---|---|
| 3C.1–3 | Sensor, pin spacing, hits per burst, reset, line ends, launch arc and small Mob landing | [Traps](living-world.md#the-traps-in-numbers) plus the trials below |
| 3F.1–3 | Cost, station left behind, ore count, pick and yield | [Chain](crafting-and-home.md#1-the-chain-stage-by-stage) |
| 3f.1–4 | Range metric, chance, collision of two choices, protection, bell cost, time and reach | [Creeping](living-world.md#3-spreading-and-cleaning), Q9 |
| 3b.2, 3B.1–4, 3c.1/3–5 | Glow, discovery and pin limits, hook and box timings | [Ore light](#ore-light), [map](#map-tests), [City rooms](#city-rooms) |
| 3A.4, 3E.4, 3G.4, 3I.4, 3O.3–4, 3S.2–3, 3k, 3r | Eligibility, distances, timing, visibility and repeat attempts | [Shared checks](#shared-checks) |
| 3a–b, 3c.1, 3d.2–4, 3g.2–3, 3h, 3i.2–3, 3C.4–6 | Widths, clearances, clock, wear, weather, cap arc, six room tricks, leaf speeds, remaining trap marks | [Level Designer’s drawings](places-step-3.md). Use its local coordinates throughout. #26 still owns performance |
| 3c.2–4, 3e, 3g.4, 3h, 3i.4 | Each spawn condition and weight, size, health, warning, hit, movement, recovery, thread and yield | [City](mob-numbers.md) and [land creatures](creatures-other-lands.md) |
| 3G.1–4, 3K.5, 3I, 3O | Set hit and bounce, cloth and land costs, lamp radius, instruments, mixes and travel | [Recipes](crafting-and-home.md), Q3–4. Fill missing costs below |
| 3j.1–6, 3J.1–3 | Fruit count and rolls, wake, arena, hit windows, floor loss, retry, iron and permanent gift | Q11 and the worm below |
| 3k–p | Wake, return, drops. Keep all existing movement and damage rows | [Boss rules](boss-fights.md) and the four regional fight sheets |
| 3q.1–3, 3r.1–4 | Wake, health per part, attacks, lift, latch, loss, replay and prizes | Leaf Deep drawing and trials below |
| 3Q with 3A.5, 3P | Ten land sources and cards, sixteen boss cards, prices, duplicates and eligibility | Q5. **A boss cannot drop a weapon until its card is approved.** Test the move in isolation first |

**Kept elsewhere.** Use the tickets’ own checks for 3S.1 (four connections), 3A.1–3 (C57, C59 and two +3 wicks, cap 15), 3D, 3H, 3K.1–4, 3L–N, 3R, 3T and 3X. All slices inherit section 3’s applicable network and save checks. Never add a missing region to an old World.

## First reviews and their follow-ups

### Ore light

**3b.2 · QA additions.** Use the existing Light constructor’s glowOf reach in Blocks. In open air a glowing Block of reach r starts at 10 × (r + 1) and loses 10 a cardinal step. Compare with LightSource.Lampcap at 3. Test each kind alone with zero daylight, no other source and an open horizontal row. Read Light[spot] on the next update.

| Reach | At source, last lit, next | Kinds |
|---|---|---|
| 1 | 20, 10, 0 | Brass, cold iron |
| 2 | 30, 10, 0 | Blue copper, singing nickel, clock silver, magnet iron |
| 3 | 40, 10, 0 | Ember ore and silver roots |
| 0 | 0 everywhere | Other ore, ordinary stone, dropped ore and bars |

Keep each ore’s pick requirement. A refused dig leaves the readings unchanged. A successful dig leaves zero across that row. Where another source reaches it, compare with that source alone. A land boundary changes no ore strength. Retain the no-glow test for Light without a provider. Never send brightness over the network.

**Art Director · 3b.2.** Assign ore and land colours under [the approved light rule](../design.md#the-world). Compare both sides of a boundary before and after mining in the picture. Colour belongs to drawing. Rules compare brightness only.

### Map tests

**3B · QA additions.** Use the [full map](screens-and-controls.md) and Q3. **3S.2 delivers the live neighbourhood filter and fresh state on coming back before 3B.** Sharing discovered map data does not subscribe a Guest to remote Chunks.

| Slice | Boundary to try |
|---|---|
| 1 Discovery | From a standing player’s body centre to each Spot centre within 12 inclusive, the reach of a lamp. Reveal only where Light[spot] > 0. Test lit at 12, lit beyond, dark inside. Use the union for everyone present at that instant. A “discovered” bit alone cannot draw land the PC does not hold: save and send a bounded picture of what was just seen plus its changes for land outside the PC’s held Chunks — one map kind for each Spot, one byte, so at most 1.2 MB for each character in a 2000 × 600 World before packing into runs; after join only newly seen Spots are sent. Save seen history per character and World. On join, own history and all pins go out after the standing ground, then only what is newly shared |
| 2 Pins | 8 per owner in a World, 32 total including absent owners, four full personal allowances. Key by owner id and Spot. A pin request for that same pair updates the existing pin in place even at either limit. Both counts stay unchanged. Only an explicit removal frees a place. Refuse number 9 or 33 without replacing anything. Removing one frees both places. Host receipt order for the last place. Pins never uncover ground |
| 3 Projection | Use one square per Spot, origin lower left, marker at centre. Draw held Chunks directly, and draw unheld seen land from the bounded seen-picture plus its changes. At default zoom one Block is one map pixel. Use a 1920 × 1080 reference surface as in [the HUD](screens-two.md). Scale pointer and drawing together. Unseen neighbours never reveal contents |
| 4 Zoom and select | Four steps, 2, 1, ½, ¼ Blocks per reference pixel. Coarsest fits a 2000-wide World in 1000 pixels. At that step aggregate only seen cells in each 2 × 2, show no unseen icons. Zoom one step about cursor, clamp pan at World edges. Select the nearest visible marker within 12 reference pixels inclusive, tie by stable id. Otherwise use the Spot under the pointer, flooring each coordinate. Test 12 vs 13, a hit closing the map and the last valid Spot in either mirror |

### Shared checks

**QA additions** for the rest of [the tickets](step-3.md#3-the-tickets).

- **3A.4 Shrine.** Use the [two hands](places-step-3.md#six-small-lands--3h-3a34) like personal chests. Eligible means a standing character who uses that intact figure’s hand in ordinary Use reach, wakes it and has no saved claim for that shrine in this World. No grant by proximity, bowing, watching or joining. Save claims **for good by World, shrine and character**; write down whatever is still to be handed over (for example, when a bag is full) **in the same step as the claim decision** so a crash never loses or doubles it. Simultaneous distinct characters each get one. Reopening after a save gives no second tool. If the [Shrine Guard](filling-gaps.md#three-mini-bosses-with-one-line-each) is active, require its defeat with the figure unharmed: **Hand and Guard use the same saved claim entry**. Loot that runs out or disappears is never proof that somebody got it. No Guard fight required before its step.
- **3E.4 Event bar.** Project the Event’s World anchor into the current gameplay camera rectangle before HUD overlays. An anchor on any edge is in view. Outside by any amount shows the arrow while the full bar is visible. Measure straight from the local player’s centre to the anchor. At offsets (60,80) show the full bar. At (60,81) show the face alone, no arrow or words. Use the [ordinary countdown](screens-two.md#the-event-bar-step-3) before the Event.
- **3G.4 Instruments.** Include the pocket rule for these two only. Toggle each in the bag, one line per kind even with duplicates. No equipment place. Removing the last copy removes its line. Moon Glass shows the dial face, Small Vane the direction, magnitude and local weather, including calm at 0. Update with 3D. Hide both in a boss fight and restore afterwards. Keep them visible during Events. Joined instruments and sharing lines with friends wait for the later set.
- **3I.4 Potion warning.** Display only. Show which effect the third would replace before Use, no second confirmation or Host round trip. The Host applies Q4 once against the live effects at acceptance. An effect expiring on that tick goes first. For equal start times replace the earlier Host acceptance. A repeated kind refreshes instead.
- **3O.3–4 Great lamps.** Origin within 3 of a standing player, body centre to lit lamp centre inclusive, like warmth. No charge time, cost or cooldown beyond the [damage wait](#3g-3i-3k-and-3o--what-the-materials-buy). Select another known lit lamp. Allow one pending transfer per traveller at a time; refuse a second request until the first finishes or is called off. The Host issues a transfer id tied to this Visit and this transfer and starts a temporary destination Chunk preload **for that traveller only**. **While waiting** (for UI/UX): close the map back to live play at the origin lamp (never a black screen) with a small non-blocking waiting cue naming the destination and Cancel key while keeping health and warnings visible; the traveller remains live and vulnerable at the origin lamp and may move, jump, dash, attack, heal or press Cancel (or step past 3 Blocks of the origin lamp) to call it off. **Maximum wait (Trial):** the Host waits at most **10 s** (twice #26’s 5 s join target; test ready at 9.99 s vs timeout at 10.00 s). Once destination Chunks arrive, the traveller’s PC sends a `"ready"` answer tied to this Visit and this transfer id. On a matching live `"ready"`, the Host rechecks origin range, standing/not Ghost, both lamps, boss, damage wait and landing footing, and **reserves the landing place in one atomic step** (nearest safe standing Spot at the lamp’s foot height within 3 columns, tie left; support, body clearance, no hazard or occupant) so two travellers cannot claim the same space, then finishes or calls it off. **When called off** (timeout, Cancel, leaving origin range, a hit before Host departure, becoming a Ghost, boss wake, lamp gone/unlit, no safe footing, or leaving/disconnecting): the Host ends the transfer and **clears the temporary destination interest immediately** (also when somebody leaves), leaves the traveller in place at the origin lamp with no extra cooldown (damage keeps its normal 5 s wait), and sends a cancel notice with the transfer id and short reason so the PC clears the waiting cue and shows a brief non-blocking notice; a fresh Use is required to try again. **Late answers** (wrong Visit, finished/cancelled/timed-out transfer id) are ignored.
- **3S.2–3 Four places.** Sizes fit on paper, but there is no measured pass yet; standing ground is sent first, and all Unity runs wait until the user allows Unity (see [section 5 of step-3.md](step-3.md#5-what-could-be-wasted-work) for the full order: #26’s two collider runs, 100 Chunks with 28 walkers, real-seed metrics, and holding 32 creatures within 40 KB/s per Guest and 120 KB/s in all with three Guests far apart and a late join). **3S.2 implements the live 5 × 5 Chunk neighbourhood filter (radius 2, as in ChunkSender) and fresh state on coming back, before 3B.** Across an overlap each Guest sees the shared change once. After separation no new remote Chunk, Mob, placed object or update goes outside that Guest’s live neighbourhood. **Having been sent a Chunk once gives no right to later changes**; a cached Chunk grants no subscription, and on return the Guest receives fresh state matching a fresh join. A requested lamp transfer may preload its destination Chunks **for that traveller only**, tied to that Visit and transfer, and ends that temporary interest on completion, cancellation, timeout or the traveller leaving. For the map, own history and all pins go out after the standing ground, then only newly shared updates as a bounded seen-picture plus its changes for unheld land; pins, discovery and friend marks never subscribe a Guest to remote Chunks or carry remote actors or chest contents. Count each player who has stood in this fight once by BossFight, even if later down. A distant shopper, digger and explorer add zero. On the worm verify 2,100 alone, 2,800 when a second enters, same remaining fraction via BossFight.Grown. Leaving or rejoining adds no second share. Mini bosses keep fixed health.
- **3k and 3r Memories.** Use the [landmark costs and return rules](#3kr--what-starts-a-fight-and-what-stays) at the lamps marked on the drawings. Two simultaneous requests, one fight and one payment. Check refusal, loss, retry, victory and reopen for each. Never pay a first gift twice.

### City rooms

**3c · QA additions.** Use the [clock ledge](places-step-3.md#wheelhouse--3c12) for 3c.1 and the [four rooms](places-step-3.md#four-rooms-along-the-way--3c-3a2a) for all coordinates. Keep ordinary Use reach and chest ownership.

- **3c.3.** A crystal attachment chimes once. Chime Mites within **10** of it hear it, those on the ceiling too (**Trial**, Producer, 2026-12-29). A mite that is hit is heard within 6. For the duration of that attachment multiply ordinary swing acceleration by 1.25, keeping the same speed cap. Compare equal input on a plain hook. Release restores ordinary acceleration. Keep the Gem Lamp reserved until its step.
- **3c.4.** Each chandelier is a Tether hook, driven by Host play-time ticks. On first attachment move it horizontally from rest by 2 × sin(2πt/4) Blocks. In successive seconds test offsets 0, +2, 0, −2, 0, mirrored with the room. A second rider shares the phase. On last release return linearly to rest in 1. A new attachment during return completes that return before a fresh cycle. No hit or solid body. **Send the moving hook’s current phase (and return progress if returning) on join** so a late join sees the exact offset.
- **Music box.** Use toggles the shared Ballroom music on or off immediately, initially off. Two requests naming the same old state toggle once. **Drive elapsed play time from the Host’s tick and save both the toggle state and the phase of the music.** Play only inside, resuming the World’s saved phase on entry and sending it on join. A second Use stops and resets the phase to zero. Test the state with sound off. No prize from the switch.
- **3c.5.** The grating box opens immediately on ordinary chest Use, once per character in this World. Save the claim for good by World, chest and character, and write any undelivered item (such as on a full bag) in the same step as the decision; loot that runs out is no proof that somebody got it. No cooldown, moving grate or refilling. Use ordinary contents for the [later finds](finds.md) until their steps, including Shadow Show in the separate music chest at 4 and Door Hook in the grating box at 6. Never grant a second roll on load.

### 3C · Six devices

**Kept** from [the trap table](living-world.md#the-traps-in-numbers), Q8 and the placement trials. Use the swept marks there, mirrored with the room. An entry by two bodies on the same tick is one activation. A Ghost or small animal cannot start one. Machines reset from the last active instant. No saved-up crossings. An idle machine needs a fresh entry; entering in the very step in which a device becomes ready does not count. Disarming uses one ordinary hammer action on the quiet side and returns one device, including a spent weight. An exploded mine returns none. For Spring plate, Hour weight, Steam valve and Popper mine, only the **end** of a Tether within 0.5 of a Block of their mark sets them off, not a thread that only passes through; the Trip thread is the one that a swinging line sets off. Without Good Eyes the glint of a trap is seen from 12.5 Blocks (20 with it).

| Slice | Kept on its first ground, player / Mob damage | Trial and comparison |
|---|---|---|
| 1 Pin organ | Two cells ahead unless wired. Red key 0.6, five pins, 12 at 16, one high, 26 / 21, reset 2 | Built (`feat/pin-organ`, `dba71dee`), Producer-approved trial readings: fire at 0.60, 0.70, 0.80, 0.90, 1.00. At speed 16 the gap is 1.6, less than a standing body’s height. Pins start on the muzzle edge, stop on the first solid or Mob (of two Mobs equally near, stop at the first), ignore Platforms and fly through small animals. Because players judge their own hits on their own PC while the Host judges Mobs directly, a claimed pin stops for other players, while a Mob standing behind a player can still be hit on the Host before the player's claim arrives (**trial**). A thrown thing or a thread’s end sets the organ off, but no pin stops at it. One damaging hit per target per burst; the 60% cap is for players only, so a Mob takes 21 (**not built: stage scaling is in `3C.2b`**). The 2 s reset runs from the moment the last pin stops (clear lane ends at 1.75, ready at 3.75). Entering in the very step in which the organ becomes ready does not count |
| 2 Trip thread | Ends 1 to 16 apart (`\|dx\| + \|dy\| ≤ 16`, horizontal or vertical, both ends included — up to 17 cells across), test length 3. No damage, reset 1 | A crossing includes an endpoint. Crossing ownership (stands before 3C.2): the owner’s PC sweeps its own walked, dashed or swung path and tells the Host “I crossed line N, from here to there”. The Host checks that the line is armed, loaded and near the player’s last known positions, then sets it off once. A jump by lamp, door or load is no path and trips nothing. Mobs are swept by the Host. Signal all tied devices under one shared activation id even for a fast sweep; consume the signal during an organ’s warning, firing, reset or wait. Cross at 0, 1, 3.75 with exits between; expect two warnings |
| 3 Spring plate | Plate contact, click 0.5, up 8 or across 10, no hit, reset 1. Mob.IsSmall lies 1 on landing | At firing take only bodies still touching. Up uses the cap’s 32 launch, gravity 64, terminal fall 20. Across use 20 for 0.5 at fixed height, then fall; jump, dash or Tether ends that 0.5 s sideways flight early. Clip at first solid, no crush. Launch once at 0.5, ready at 1.5, even on a miss |
| 4 Hour weight | Under its three columns. Rattle 0.9, 68 / 80, drop 20 and roll 8 (at most 20 past landing) once | One hit per body across both legs as for one Pin burst. First roll at 1.1, stop at x 24 after 13 horizontal Blocks, t = 2.725 on the drawing |
| 5 Steam valve | Enter the six cells ahead. Warn 0.7, live 1.5, 34 / 30, reset 4. Wet 8 as in [effects](weapons-and-rarity.md) | First contact per body, including late entry. Push 6 at the plate’s 20, clip at a solid. Ready 6.2. No water cell |
| 6 Popper mine | Plate contact, fuse 0.9, radius 2.5, 68 / 80 once | From centre of fuse cell to nearest point on body, boundary included. Centre the separate 3 × 3 dig there. Dig natural hardness ≤2 only. A target at 2.5 takes the hit even outside the dig |

**Trial.** Compare with the existing one second of protection. One trap hit per target per activation even after protection ends. Apply ordinary mitigation, then cap combined damage at floor(0.60 × maximum health) **for players only** (so 68 becomes at most 60 at 100); Mobs take their full table damage (such as 21 from a pin). Boss damage rounds down after the table’s quarter, e.g. 80 → 20, once per boss in 2 across all traps. Hold a thirteenth moving device in trigger order, tie by Spot in row then column order, and start its full warning when a place frees. Each time a trap goes off it gets an activation id: one per Trip thread, shared by all its tied organs (or one per untied organ). Save per device: activation id, phase (warning, active, reset), elapsed play time (driven by the Host’s tick), next shot, spent or not, who was already hit, and the waiting order for device 13. Live shots come back at the progress they had. Characters are named by character id, also after a reconnect; Mobs and other passing targets that are gone after a load are dropped. Somebody joining or loading never makes a muzzle fire again or replays a launch.

**Built in 3C.2 (`origin/feat/trip-thread`, `8af3ffba`) — trial, to be judged by playing.** Numbers and readings a player notices as now built (matching [living-world.md](living-world.md#the-traps-in-numbers)):

- **Trip thread stretch and reset:** strictly horizontal or vertical along Spot centres (both endpoint cells included), ends 1 to 16 Blocks apart (`|dx| + |dy| ≤ 16`, so up to 17 cells across; never diagonal or zero-length). Ready again 1 s after firing; entering in the very step it finishes resetting does not count. A player's PC sweeps their path and reports crossings; the Host rejects crossings while fallen/Ghost, before the thread's Chunk has arrived, or if either end of the move is further than `BlockHost.Behind` from where the Host saw them.
- **Tied organs and simultaneous crossings:** one Trip thread may tie to one or more Pin organs and hands them one shared activation id, so one crossing hurts each player or Mob at most once across all organs tied to that thread. A tied organ never watches the 2 cells ahead of its own muzzle; signals arriving while it is warning, firing, resetting or queued are consumed. Threads crossed by players (since the last step) and Mobs in the same Host step are gathered together and their organs queue in row then column order (`Y`, then `X`), regardless of arrival order.
- **2-Chunk circuit freeze:** a circuit (a Trip thread with all its tied organs, or an untied organ with its full 12-Block pin lane) runs and ticks only while every part of it is within 2 Chunks (`ChunkSender.Around`) of some player. Out of range it freezes in place; when somebody returns, pins resume where they stopped.
- **12 moving organs across loaded circuits:** at most 12 loaded organs are in `Warning` or `Firing` at once (`Resetting` holds no place). A 13th waits in the saved queue; an out-of-range queued organ stays queued without blocking loaded organs behind it. **Watch:** with four players in four places, one player's traps can make another's wait.
- **PC-claimed pin hits for players:** players judge their own pin hits on their own PC, while the Host judges Mobs directly (**trial**). A pin dodged on the player's own screen does not hit; a claimed pin stops and hits no other player (first claim to reach the Host wins), and a pin that stops at a Mob hits nobody behind it, while a Mob standing behind a player can be hit on the Host before the player's claim arrives. A pin flies past a player in their 1 s post-hit protection or currently inside Great-Uncle Gulp. Host accepts a claim up to 3 s late or 0.1 s ahead of the Host clock, within 1 Block along the lane and 0.5 Block across, and not past a wall or Mob stop (`+ 0.01`). Armour and the 60% cap apply once.
- **Mobs and trap kills:** Mobs are swept and hit on the Host alone (stage-scaled Mob damage is **not built: 21 for now**, in `3C.2b`). A trap counts as nobody's hit: **a Mob beaten by a trap pays only those players who hit it themselves** (no drops if only the trap hit it; **trial**), a resting Kind Shade takes no double wake-up hit, and a Four-Hump still takes 0.
- **Support Block removed:** digging the Block directly beneath a Pin organ, beneath the lower end of a vertical Trip thread, or beneath either end of a horizontal Trip thread removes the trap for everybody (no item drop yet). Removing a Trip thread unties its Pin organs so they watch the 2 cells ahead of themselves again.
- **Save recovery:** traps and their waiting queue save with the World (`World` file 15, `Messages` 50). A damaged organ state opens as a fresh idle organ so the World still opens.
- **Later (`3C.2b`):** disarming with the hammer (returning the device item), thrown things and Tether ends setting off an untied Pin organ, Mob trap damage growing with the furthest World stage (**not built: 21 for now**), and quarter damage (with the once-in-2-s cap) against bosses.

### 3F · One forge grows

**Kept** from [the metal chain and stations](crafting-and-home.md). At an existing Forge 2 spend exactly 10 Old Hush bell bronze and 10 brass bars to make that station Forge 3. Keep its footprint and every Forge 2 recipe. No loose station, green bronze or bitten iron. Two intents at level 2 give one change and one charge. Try 9 of either, even with 10 of the wrong bronze.

Bell pick 3 takes cold iron ore, pick 2 fails. Smelt 2 for 1 at Forge 3 as for brass at Forge 2. One bar costs two mined Blocks, the suit’s 30 cost 60. Of the [minimum 700 cold iron ore](places-step-3.md#nooks-and-checks-for-the-maker--3a2ac-3a-3b) in Small use **trial** 234 deep and 466 in the Whitewood, nearest even split to the chain’s one third and two thirds. Extra ore does not excuse a shortfall in either allocation. Check station lookup on either side of the upgrade. Keep the next forge’s 10 bitten iron and 10 cold iron bars out of this payment.

### 3f · Crumble

**Kept** from [Creeping](living-world.md#3-spreading-and-cleaning). One independent 1 in 40 per sick Spot per 30 of World play, driven by the Host’s tick. Test at 29.99 and 30, including an unloaded Chunk and a reload. Save both the spread tick number and the spread remainder with the World. No offline time, Luck or later stripe.

**Ground for 3d.1 and 3f.** For initial marks and spread use these natural `BlockKind` values from [Block.cs](../../game/Assets/Lantern/Rules/Block.cs) and [BlockType.cs](../../game/Assets/Lantern/Rules/BlockType.cs) at `d1dc4500`.

- **Now** include `Stone`, `Rubble`, `Silt`, `BrassOre`, `HardStone`, `ColdIronOre`, `MeadowSoil`, `Snow`, `FrozenSoil`, `Ice`, `Sand`, `Sandstone` and `PackedSand`.
- **When built** also include natural root soil, Lampcap soil, silver root ore and Ember ore. Count only solid ground, never a growing plant. Use the current kind wherever a drawing uses a different name for existing ground.
- **Never** turn `None`, `Frame`, `Timber`, `HouseTimber`, `Brick`, `Glass`, `CutSandstone` or `ClearIce`. Exclude water, plants, back walls and furniture. Reject even eligible kinds if `IsPlaced`, in a Base or within 12 of a lit lamp. Test every kind on bare ground and with the placed mark. Neither a lamp nor a trench cures existing sickness.

**Trial.** Snapshot the World at each boundary. Use seed and saved tick number, roll in row then column order. From each success draw uniformly among still unclaimed eligible neighbours at max(|dx|,|dy|) 1–3, at most 48. Reserve one or skip if none. Apply together, then recount. A wall or empty gap two thick leaves the far bank at 3, three thick puts it at 4. Force all rolls with two sources sharing one neighbour, then with two choices. Expect one then two changes and no spread from either new Spot. Use centre distances for lamp protection, 12 inclusive, 13 outside.

**Kept** Q9. Workbench, 4 green bronze from one Good Apple plus 4 brass bars per reusable Tuning bell. Clean within 3 of the ringer immediately. Two different players at most 6 apart ringing at most 0.5 apart clean within 6 of **each** strike. **Trial** use the Host’s time and body centres at strike, Euclidean to Spot centres, no line test. Match the oldest still unmatched other strike, tie by player number. Consume both matches. Apply the union once, clearing only sickness. No moving the first circle by walking. Test exactly 3, 6 and 0.5 and just beyond each, a solo double tap and a third friend. Process rings before a simultaneous spread snapshot. Keep the World tick and remainder on save, clear unpaired strikes when the Visit ends.

## 3j and 3J · The Last Bite

### Before the fall

**Kept.** Six Good Apples in Small, first three reachable. Use the [fruit prizes](more-bosses-and-events.md#what-lies-in-a-stopped-hour-and-under-a-tired-chain) with Q11. **Trial** one ordinary Use at the fruit consumes it, never a stray hit. As at a pot, pay each standing player within 20 of its centre once, measured at acceptance. Two requests at the same fruit take it once. Order distinct requests by Host receipt, reject further bites while a wake or fight is pending. A bite advances the World once regardless of the number paid. Record each character’s first fruit in this World.

| Which bite | Kept amount or weight | Trial under Q11 |
|---|---|---|
| Every | 4 green bronze, 2 patina, 10 M | 90 coins at stage 3. Three bites alone supply three bell shares |
| Personal first | One early weapon | Equal draw among missing Conker, Nine Skips, Pocket Candle, Walking Kettle. With all four, equal draw from the same four so the first still gives one to share |
| Later | Weights 25 weapon, 10 Loose Button, 20 shots, 20 oils, 15 Thin Smoke, 10 parts | Remove unavailable rows before drawing, equivalent to rolling again. For shots choose equally among available Chime, Splinter, Wax and give 20 of one. Oils give 3 lamp oil + 5 oil. Parts give 4 cogs + 2 springs. Smoke gives 2 potions |
| Repeat substitute | Owned Button gives 10 M extra. All four weapons give two Tunings to choose from | Skip a row if even its substitute is unavailable. With only weapon and oils the odds are 25/45 and 20/45. Never substitute a boss drop |

Use the Host’s existing owned check and personal loot handling, including overflow. With no eligible repeat row pay just the fixed amount. Use [Good Apple regrowth](places-step-3.md#good-apple-regrowth). Two bites tremble, third saves the wake. Before a first win, losing leaves two bites credited. After a win fruit still pays but only the memory lamp can wake the boss again.

### In the apple at (340,361)

**Trial** using the [stage 3 peer](balance.md) Neverback and [shared timing](boss-fights.md). Health 2,100 / 2,800 / 4,200 / 5,600 for one through four, using BossFight’s count and participation. Thirds like Neverback. First warning starts on entry at feet x [2,46), y [2,32), including the lower exit. First impact at 1.5. No attack during an empty hall. If all standing fighters leave, cancel the current damaging move and restart its warning on return before abandonment. Never reset health by stepping out.

**Trial geometry.** Feet levels 22, 12, 2 in that order. At rest centre the worm at x 24 with belly on the current level. Use one damageable rectangle 8, 12, then 16 wide, always 4 high. Growth adds the width of one heavy strike per fall. Credit a hit once across all rings. No contact hit outside the marked attacks. Alternate Mouth, Pips, Plunge, repeat from Mouth on a new floor. Rest at centre 1 after each, 0.8 below half. Return to centre harmlessly at the start of rest. Start each warning facing the nearest standing fighter to the mouth’s starting centre, tie by player number, left on an exact vertical. Lock that choice and show the whole footprint.

| Move | Trial | Comparison and escape |
|---|---|---|
| Mouth | First warning 1.5, later 0.6. Teeth extend 5 from the facing edge in the bottom 3 for 0.2. Hit 34 | Old Doors. Step behind it or drop. The two outer ledges stay out of reach |
| Pips | Rattle 1.0, then three black pips one wide travel horizontally from that edge at heights 0.5, 2.5 and 4.5 over the belly, speed 16 for at most 12. Hit 17 once for the volley | Pin organ speed and reach, light hit. First solid stops each. Jump to the gap or change tier |
| Plunge | Shadow 1.0. Mark four columns starting at floor(target x) − 2, clamped to start 7–37. Drop a four-high head at 20 from six above the level to belly height. Hit 68 on the descent only | Old Counterweight, 0.3 travel. Fixed five-wide side refuges stay clear |
| Eat | On reaching 2/3 then 1/3, cancel the current move. Show crumbs across all remaining f cells of the current floor for 1.2, remove just that row together, lower the worm by 10 in 0.5. No hit from eating or that fall | Old Next Floor warning and Counterweight speed. Stand on a side ledge or catch a rib hook. Even the bottom floor survives |

**Trial.** Cap a crossing hit at the next third, discard excess, allow no damage during Eat. Never queue two falls. At 1,401 solo, a hit of 100 leaves 1,400 and starts Eat once. After landing give the ordinary rest. A Tether held on the mouth for the last 0.5 of Mouth’s warning binds it shut. Cancel the hit, Open for 1.5 in place of rest, as long as the opening warning. One holder suffices, no stacking. A Ghost can help with the same hold under the usual Ghost rules. Break that tie on Eat, defeat or exit. Fixed rib hooks remain. A build can shorten a strike, never extend a warning. Ignore Platforms for strikes. No attack digs built ground.

**Kept from the drawing.** Last fighter down cancels attacks and restores floors immediately, retry after 3. Empty for 10 abandons and restores. On interrupted combat restore both rows on load. A saved wake before entry waits indefinitely. On the last hit commit victory, stop damage, spin the cocoon and let the moth fly up the stalk over 2, then restore both Platforms. They catch the next downward crossing. A saved victory loads restored. Keep a memory lamp at the entrance, 5 lamp oil a retry even after a memory loss. No reversal of the World win.

### What comes home

**Kept.** Use [participation](weapons-and-rarity.md#6-drops), including a qualifying Ghost. By [the forge chain](crafting-and-home.md), each qualifying character gets 25 bitten iron on their first win, then 8. One solo win covers Forge 4’s 10, a pick’s 12 and three upgrades. The same first claim unlocks Accessory place 4 and bag places 41–48 together, quick bar 8 unchanged. Save the character’s claim with the loot and the World win. A spectator arriving afterwards gets neither, can qualify on a memory win and earns the same first claim. Carry all 56 places between Worlds. Never award place 5 here.

**Trial for 3P.** Use BossGifts.Offer once per participant with the approved set. Two unowned cards without replacement, one if only one remains. Settle a previous choice by the existing rule. With all four owned use the merged MaterialInstead = 8 until Tunings exist, so a repeat worm win then pays 16 iron. For Neverback use eight extra teeth, for the owl eight extra tins and for the oak eight extra copper leaves. An empty **unapproved** list never triggers that substitute. Keep incomplete fights out of ordinary play. Use the existing 1 in 10 trophy roll, guaranteed by win 20, separately from the choice.

## 3Q and 3A.5 · Land cards

**Kept** from [the weapon tables](weapons-by-step.md), [2j](ticket-land-weapons.md), [the shop](ticket-shop.md) and [the land list](lands.md). This key covers 3P too. All stage 3. Read **start / active / rest**, then **damage**, then **reach**. A dash in the middle means launch once after start. Count it as zero active time. Cycle = start + active + rest. Hit one target once per use unless specified. No new push unless given. Apply shared Class, special shot, Light, Helper strength, stop immunity and boss rules. A boss takes +25% on a hit that would move or stop it instead. No friendly hit or movement without riding voluntarily.

| Class | Kept Tether move on every card | Trial baseline when a card gives no exception |
|---|---|---|
| Steel | Full circle and speed bonus to ×1.5 at 22 | One hit per target through the arc. Compare Falling Short, 14 per 0.34 |
| Shot | Add swing velocity once on release | Straight at 16 as for Lap Runner, capped at 38 with swing. First solid or target ends flight. A child shot inherits no second bonus. One special shot per use, on primary hit only |
| Spark | Along the thread at 22, 2j arrival and release rules | Free tap flies straight at 16, earns Light as usual. Hold 0.30 for the paid move, use the tap’s recovery, pay once on release via BigSpark.Price. No charge or effect on invalid placement |
| Flock | Recall the owner’s Helper at 18 | One key, use the ordinary baton, orders and return rules. Use the timing on the card for Helper attacks. Seek a visible ordered target then nearest within 12, ties by Mob number. No extra keys from a picture of a group |

**Trial limits.** Use the usual 8 shots, 6 Helpers and 1 large placement per owner. Check space for an entire burst before spending. A pair of gates is one placement. New placement retires the old one safely. Temporary marks belong to the owner and target. End them on target defeat, owner leaving or changing weapon. Release riders without damage when support goes. No extra projectiles or effects on late join. Count hit intervals from the previous successful hit. Damage comparisons below are raw before bonuses.

**Kept chest rule** from [the fixed finds](places-two.md#one-fixed-thing-in-each-small-biomes-chest). **Remember the first find by character and kind of chest, across different chests** (in this World) — for example, both upturned cap chests share one first-find record, and multiple deep Caverns chests share one for Marble Run. Save the claim and write whatever is still to be handed over in the same step as the decision; **loot that runs out is no proof that somebody got it**. First guaranteed, later 1 in 5 with Luck, ordinary contents otherwise. If already owned use the next missing approved thing in the same circle, then a choice of two Tunings. **Trial** while neither exists give ordinary contents plus the fixed weapon’s resale value once on that successful roll. Never give an unapproved item. No retroactive refill. Use the first ordinary deep Caverns chest for Marble Run, the apple with a door, upturned cap and handled heap for the next three. Keep all four distinct.

**Prices.** Reference 60 M = 540 coins. All found weapons including 3P sell for 108. Six **trial** Workbench crafts each take 8 + 4 land materials, twelve pieces against Conker’s eight ingredients. At 5 coins per Mob material the recipe pays floor(60/2) = 30. Use the actual ingredient prices if lower. No shop stock implied. One craft gives one weapon.

| Weapon · Class · rarity | Source | Card and comparison | Trick and Tether test |
|---|---|---|---|
| Marble Run · Shot · Chiming | Caverns | Kept 0.12/–/0.88, 24, 40. At 24 downhill reaches 72 | Start 8, +2 damage per full Block descended to +48. Trial +1 speed per descent up to 20. Three live, each ends on third distinct Mob, 6 s or range. Hold to swing, release tangentially at most 20. A friend batting uphill retains the count, age and remaining range |
| Bad Apple · Shot · Chiming | Orchard | 0.12/–/0.88, 24, 14 as Marble Run on level ground | Hold after start for +12 per full 0.5, auto-throw at 2 for 72. Swing speed changes travel only. Charge in hand, never in a bag |
| Spore Puffer · Shot · Chiming | Lampcaps | 0.12/–/0.88, 24, 7 as half an apple throw | On impact or expiry puff radius 2 for 1. Each entrant once, no separate direct hit. Lift a free small Mob 3 in 1, stop at roof then release under MobStops. Aim from a swing to shift the cloud |
| Copper Edge · Steel · Chiming | Leaf Deep | 0.10/0.10/0.30, 20, 2.5. At 40/s near Falling Short’s 41 | Count one leaf per landed swing within 2 of the first impact, otherwise restart there. Tenth makes a 4 × 3 temporary heap on clear support for 10. Use leaf motion and sight. A full circle still adds one |
| Full of Worms · Shot · Chiming | 8 pips + 4 mould silk | 0.12/–/0.88, 24, 12. Up to 40 on one foe | Burst at impact or range. Two worms start at the last clear point, one each way on ground at 8 for 1, 8 each on first contact. Stop at a wall or gap. Swing affects the shell only |
| Cider Spray · Shot · Ticking | 8 vinegar + 4 pips | 0.05/–/0.20, 7, 6. Four pulses give 28 vs one marble’s 24 | Wet for 8. First direct Spark hit by anyone consumes the coat for +12 once, half a marble. Refresh without stacking. Test a friend firing down a thread |
| Fruit Flies · Flock · Chiming | 8 mould silk + 4 vinegar | 0.1/0.1/0.8, 12, contact within 1. One swarm peaks at twice Local Train’s 12 | Fly at 12. Add one fly worth +3 after each 3 landed attacks, cap four extras. Clear extras after 4 without a hit. Recall all as one |
| Cap on Cap · Flock · Chiming | 8 spores + 4 lampcap threads | 0.1/0.2/0.7, 18, 1.5 as Lift Boy | Walk 6. While a target is above within 1.5 horizontally, grow one step every 0.5, up to three steps of 2. Top hits, friends stand on it. Clip under roofs. Fold on recall or loss of target |
| Two Burrs · Shot · Ticking | 8 burrs + 4 copper leaves | 0.05/–/0.45, 16, 14. Pair 32 vs Rivet Gun’s 25/s before burst | First hit marks for 4. Later throws turn towards that centre each tick at release speed. No refresh, wall piercing or new target on loss. Test a swinging throw round a clear corner |
| Smoulder · Spark · Chiming | 8 smoked honey + 4 copper leaves | 0.04/–/0.42, 19, 7 like One-Way Gate | Hold for 2 Light to lay at the endpoint on natural ground. Follow its top in aim direction at 6 for 12, stop at a gap or wall. First enemy above within 3 triggers one rising hit of 38, twice tap. Test the same placement from a fixed thread end |

**Trial crafts** use Mob drops below. A lampcap thread is a land material distinct from moth thread. A missing supply holds only its recipe. Keep House of Candles and Singing Tower in reserve under Q5.

## 3P · The four sets

Apply the 3Q key and the 3j gift test to each boss. **All names and additions are approved for trial.** The first eight keep the corresponding [timings and damage](weapons-by-step.md). The last eight use those as comparisons. Use the order printed within a set. Add each approved set to live prizes only with its completed fight and playable cards.

### Neverback

| Card | Kept numbers | Trial limits and friend test |
|---|---|---|
| Great Shell · Steel · Striking | Runaway Gear 0.2/0.2/0.6, 52 at 2.2, then roll 12 at 10. Contact 10 per 0.5. Ride at 14 for 4, return in 2 | One shell. First rider starts ride time. Carry up to two, tow by thread. Eat only natural loose ground two high, leave builds and frames. At a wall turn upward when ridden, otherwise end. Release on jump, blocked roof or return. Movement bonus on first blow only |
| Lap Runner · Shot · Striking | 0.3/–/0.7, 24, 16 along floor, wall and ceiling, 60 maximum per lap. Two live | Follow the starting direction around the boundary, cross gaps ≤2. End on larger gap or range. Once per target per lap. Return past launch after a full circuit within 60 counts one lap. Catch within 1.5, nearest first, tie by number. Next throw by catcher retains laps, 24/30/36/42/48 capped. A miss ends the streak. Swing bonus on approach to ground only |
| One-Way Gate · Spark · Chiming | 0.04/–/0.42, 19 at 7. Hold 2 Light, height ≤4, duration 20, two gates. Click 6 then +2 to 40, same target once per 1. Boss pays 40 once and breaks it | From clear endpoint draw upright to ceiling at most 4, minimum 1. Aim decides allowed crossing. Small Mobs bounce back on reverse contact, first allowed crossing clicks. Friends cross either way at 14. Third gate replaces oldest. Boss contact uses 40 alone |
| Local Train · Flock · Chiming | 0.1/0.1/0.46, 12. Replay owner path 0.8 behind, carriage per key, +0.2 delay each. Idle loop width 2 | One friend per carriage, jump to leave. Pause riders at obstructions. No teleport across missing path on join, wait for history. At rest circle once per 2. Recall returns the whole train and releases riders |

### The Last Bite

| Trial name · Class · rarity | Kept body of the move | Trial limits and friend test |
|---|---|---|
| Paring Knife · Steel · Striking | Falling Short 0.04/0.08/0.22, 14 at 1.8. Eight chips, then 1.35. Dash recalls for 14 each, four per target maximum | One chip at first hit per swing, shrink only on eighth. Return to dash start at 22 along clear paths. After 4 seconds per chip return harmlessly. A thread circle still loses one |
| Black Pips · Shot · Striking | Rivet Gun 0.02/–/0.18, 5 at 14. Tenth pip on one foe adds 20 and Open for 2 | Count per shooter, consume ten together. A pip in the shooter’s placed Block gives a fixed hook for 4 like a chip’s life, one at a time. A friend can swing. Digging it ends the tie |
| Soft Spot · Spark · Chiming | Weak Spot 0.04/–/0.42, 20 at 7. Hold 2 Light for a temporary hole 3 wide, up to 4 deep, within 10 for 2 | Centre on the touched top cell, descend each column through contiguous natural diggable ground within pick power. Stop before frame, builds, home or boss floor. Reject if no hole or no clear lift out. Reserve cells and exit, pay no drops, restore on expiry, owner loss or reload, lift trapped bodies to the lip. Friends can drop through a thread cast |
| Inch Worm · Flock · Chiming | Lift Boy 0.1/0.2/0.7, 18, width 1.5, rise 8, round trip 1.6. Chirp 0.3 before leaving, carry two | Fix base at order point on ground within 12. Travel each leg at 10. One hit per target per leg subject to the 1 s attack cycle. Reverse early under a roof. Recall releases both riders |

### Tall Goodnight

Q5 adds these to the owl’s [existing prizes](boss-fights-meadow.md). Leave the lighthouse beam at the Shores.

| Card | Trial numbers and comparison | What to try together |
|---|---|---|
| Quiet Wing · Steel · Chiming | 0.10/0.10/0.30, 20 at 2.5 like Copper Edge | First aerial hit holds downward speed to 3 for 1, once before landing. Drop to cancel. Hit while swinging to arm the glide on release, same expiry |
| Mouse Bell · Shot · Striking | 0.12/–/0.88, 24 at 14 like Bad Apple | Ring on first impact for 2, revealing only that target through darkness. A friend’s next direct hit or your next airborne shot ends it for +12, one charge per target |
| Wick Trimmer · Spark · Chiming | 0.04/–/0.42, 19 at 7 like Gate. Hold 2 Light | Leave a pale circle radius 5 like one owl lamp for 4. Each enemy entering takes 19 once. First friendly thread through it flashes for another 19 within it and ends it. No land protection |
| Little Hood · Flock · Striking | 0.1/0.1/0.8, 18 at 1.5 like Inch Worm | Perch on owner. On order fly at 12 up to 12, then home. After 2 perched intercept the next small hostile projectile within 1 instead of attacking. Never erase a boss attack. Recall clears perch time |

### Wrong Way Up

| Card | Trial numbers and comparison | What to try together |
|---|---|---|
| Forked Root · Steel · Striking | 0.1/0.1/0.3, 20 at 2.5 like Copper Edge | Third downward hit in a row springs the wielder 4 up, half a cap jump. A missed or level swing clears the count. A swinging hit queues the spring only until that swing ends |
| Acorn Stairs · Shot · Chiming | 0.12/–/0.88, 24 at 14 like Bad Apple | On hitting a wall grow a two-wide Platform beside the impact for 4. Three at once, oldest goes first. Need clear standing space. Friends can land. Swing trades aim for reach in time, never extra distance |
| Stove Door · Spark · Striking | 0.04/–/0.42, 19 at 7 like Gate. Hold 2 Light | Leave a door facing aim for 4, as long as the cellar latch. First friendly crossing sends one puff 6 ahead at 16, 38 to each target once. The caster can cross too. A thread cast chooses the far end |
| Boots and All · Flock · Chiming | 0.1/0.2/0.7, 18 at 1.5 like Inch Worm | Walk at 6. Every third landing blow leaves a leaf pad 3 wide for 4. Next downward landing launches one rider 4, then pad goes. Tie by player number. Recall folds it before the Helper moves |

**Test for each set.** With a full bag and two friends, force the same pair for both. A choice changes only its owner’s claim. Rejoin with an open choice. Exhaust four distinct wins, then test the substitute. Check 108 resale and no boss stock or crafting shortcut.

## 3c, 3d, 3e, 3g and 3i · Creatures and weather

**Kept** from [land draws](lands.md#which-mobs-come-there), [Mob numbers](mob-numbers.md) and [the bodies](creatures-other-lands.md). Count at spawn, below first. Keep ordinary screen, lamp, darkness, sight and capacity checks. Rare replaces a draw at 1 in 100 with Luck, twice on Blank, one near each player. A bad fit loses the try. Next try after 1. Use the existing evil overlay at 150 marks. On Meadow or Caverns use the Orchard list alone, on Whitewood choose evenly between both lists before rolling rare. No after-Turning Point creatures.

**Trial shares** follow the City’s weighted lists. Each row sums to 100 before rare rolls. For underground Lampcaps let the surface creatures join the below list at half their surface pair’s combined weight. Otherwise a World with no planted patch would see only Hearsay.

| Land | Bright surface | Dim surface | Below at either hour | Rare |
|---|---|---|---|---|
| Bad Orchard | Fit 40, Wasp 30, Hunter 30 | Wool 50, Gulp 50 | Sleeper 50, Hunter 25, Gulp 25 | Pumpkin by day |
| Lampcaps | Boys 60, Cheeks 40 | Beetle 60, Bat 40 | Hearsay 50, current surface pair 30/20 | Star Nose below |
| Leaf Deep | Carp 50, Burr 50 | Sweeper 50, Fox 50 | Larder 60, Carp 40 | Green Leaf on surface |

**City.** Wheelhouse below 50 Oiler / 50 Stilt Wheel, Glass Cave 100 Chime Mite, Ballroom 50 Moth Lamp / 50 Button Thief, as the paired rooms above. Keep [moves, warnings and drops](mobs.md) and [Glass Cave stats](mob-numbers.md). Oiler and Stilt Wheel 70, 34, heavy stamp 68, rests 1.8 and 1.5, third stamp 4. Oil and cogs 1–3 each kill respectively. Oiler’s boots 1 in 25, Stilt Wheel’s spring 1 in 3. Glass group 4–8, each 18 health, 34 hit, ring radius 6, leap 5. Ballroom both 70 and 34. No Stand-in.

**Trial key for all new Mob tables.** S = small, 35 health, 1 × 1, 5 coins and 1 material. U = usual, 70, 1 × 1.8, 9 coins and 1–3. L = large, 140, 2 × 2, 18 coins and 2–4. As in Mob numbers, roll amounts uniformly, second named material one piece at 1 in 3 for U, certain for L. Apply usual participation, trap and unattended rules. A rare guide has no kill payout. No additional special roll unless named.

Use the Oiler’s walk 3, sight 10 and the Stilt Wheel’s rest 1.5 unless changed. Fly or swim at 6, twice walking. Follow the family’s ordinary collision, pull and hold. **Bite** means warn 0.6 like Chime Mite, then strike 2 forward across body height for 0.2 like Doors. **Rush** means warn 0.9 like the weight then travel at 10 for 6 or to a wall. **Spit** means warn 0.6 then one straight shot 12 at 16 like a pin. Face and lock nearest visible standing target on warning, tie by player number. Start within reach, count the first intersecting hit per target only. No touch damage otherwise. Hit 34, light 17, heavy 68 after at least 0.9. A weak part takes double as for rebuilding sand. Use the normal stop and release rules. Trial effects use the same limits for a Guest. No terrain or loot duplication from temporary objects.

### 3e · Bad Orchard

| Mob | Trial move, counter and thread | Drops |
|---|---|---|
| Fit to Burst L | Rush heavy, roll another 3 harmlessly. Count double ordinary wear on soft ground. On a fall of 2 or a pull during roll, belly weak for 2. Each damaging blow shrinks width by 0.1 to 1 and adds 0.5 walk speed to 6 | vinegar, pips |
| Wool Gatherer U | Hang within 6 above a target. Warn 0.6, descend at 6 up to 6, light hit and detach a player’s Tether on contact. Tap its hanging line to drop it, Open 2. Touch fallen wool to hide from Orchard Mob targeting for 4 or until attacking | mould silk, pips |
| Cider Wasp S | Fly a radius 2 circle every 2 until within Rush range. Rush. Lower half weak. Drip a 2-wide slippery strip at warning for 4 like Camel Spit. Below half fly directly. Pull interrupts circling | vinegar |
| House Hunter U | Rush through natural soft cells only, one high, never builds or protected cells. Last unit opposite teeth weak. Pull that end to reverse before warning. After three hits leave the apple and walk at 6. Roll a loose fallen weather apple against it to restore the shell, no heal | pips, vinegar |
| Rotten Gulp U | Use Sand Gulp’s leap with 34. At 35 or below split into two 1 × 1 halves 2 apart, one health pool and one drop. Worm starts left, swaps after each hit. Worm half weak. A hit there or a pull there cancels the other half’s next leap | pips, mould silk |
| Hollow Sleeper U | Approach someone still within 0.5 for 1. Warn 1, lie across 2 for 2, hit once. A friend’s pull removes it. Burning or a lit lamp within 3 makes the whole body weak. Motion during warning lets the sleeper miss | mould silk, vinegar |
| Prize Pumpkin | Like Four-Hump, harmless. Require an 8-long clear level approach with a root scale at its far end. Pull moves it 2 at 4. A damaging blow or wall bump ends the try. Deliver whole for 5 M each within 20, half a fruit’s money. Consume once | 45 coins on delivery only |

### 3g · Lampcaps

| Mob | Trial move, counter and thread | Drops |
|---|---|---|
| Button Boys U | One group for the limit. Ten caps share health, height 3. Bite with stick reaching 3. Lose one cap per hit and 0.2 height to minimum 1. Base 0.5 weak. A pull there scatters them for 2, no attack. Last lone cap flees at 6 | spores, lampcap threads |
| Full Cheeks U | Rooted. Within 3 swell for the written 1.5, weak then. Puff radius 3 for 1, light hit, lift 4 as half a cap bounce, Slowed 2. Tether to an anchor to resist lift | spores, lampcap threads |
| Garden Beetle U | Bite. Lower half weak. Three lit caps, lose one on hit or thread tap. A tap gives one lampcap and draws pursuit at 6 for 4. Empty, stand still 4, relight visually only. At most three harvests per beetle | lampcap threads, spores |
| Gill Bat S | Rush, light hit and hold 1. Friend pull releases. Back half weak. Every 3 flown grow a temporary two-wide Platform after 1 for 6, every 2 below half. Three live like Acorn Stairs. No permanent collision on death | lampcap threads |
| Hearsay U | Lay a 4-long wall strand. On contact warn 0.6 then trip the marked length, light hit and hold 1. Alert all within 12 to that contact for 3. Tap a far end to alert there instead. Cut its root with a blow to silence it for 4 | lampcap threads, spores |
| Star Nose | Harmless like Summer Beetle. With a lit carried lamp and no attack within 6 for 3, run 6 at speed 6 along clear ground, dig in place 2 without removing Blocks. A hit ends it unpaid | 2 spores and 2 threads to each follower within 6 once |

### 3i · Leaf Deep

| Mob | Trial move, counter and thread | Drops |
|---|---|---|
| Leaf Carp U | In leaves only. Warn 0.6, leap 6 in 1, peak 3, hit once. Lose one of six folds per leap or hit. At zero retreat harmlessly for 2 then leave unpaid. A pull cancels a leap before takeoff | copper leaves, burr |
| Peeping Burr U | Closed takes half. Within 3 opens for 1, weak, then Bite. Hold the thread on its lip to keep it open another 1, once per Bite | burr, copper leaf |
| The Sweeper L | Warn 1, sweep 6 ahead, light hit. Suppress surface support there for 3, pile a three-wide step 2 high at the far end for 3. Pull the brush during warning to cancel. No Block edits | copper leaves, smoked honey |
| Smoke Fox U | Rush. At gale strength (absolute wind ≥25) expose the ember for the written 3 after a Rush, weak and immobile. A pull on the ember exposes it even in calm. Once per Rush | smoked honey, copper leaf |
| Walking Larder L | Spit in order. Slippery patch 3 wide for 4, Stuck 1, harmless sweet restores 5 health once, Burning per ordinary fire. Harmful projectiles hit light. Pull to skip one spit during warning. After four walk at 6 and Bite | smoked honey, burr |
| The Last Green Leaf | Harmless. Require one tree within 12. Drift there at 3, a held thread pauses it for at most 2. Hang one personal find for the written minute, then go | 2 copper leaves and 2 burrs per visitor once, like Star Nose |

**Round 5 queue:** queue 3i.4’s drops (copper leaves, smoked honey and burrs) before the playable check of the Amber lamp and Leaf chair (3G.3) and the Leaf Deep crafted weapons (Two Burrs, Smoulder), as with the Leaf Deep chest.

**Local weather trials** against [the weather rows](lands-table.md) and 3D. Ordinary Spray halves the soft wait from 1 to 0.5 by accumulated wear, doubles cap glow from radius 3 to 6 and halves leaf sink from 3 to 1.5. Use the separate gale column at absolute wind ≥25, rain or shine. Test ±24 and ±25 with and without Spray. Leaf storm supports at rest and limits sight to 8. Every 6 of an Orchard gale outdoors, one apple per exposed player. Mark the column under their centre for 1 then drop from 8 above at 20, hit 17 once, stop at first support. Roll the fruit with a tap at 4 for 2 then expire. No indoor rain, new liquid, Good Apple or repeat loot.

## 3h · Twelve neighbours

**Trial** using the six [small lands](lands.md#the-small-lands-inside-the-others) and the Level Designer’s rectangles. Each pair 50/50 in each valid list like the Ballroom. One of each live per rectangle, subject to normal limits. Keep the preceding key, including 34 normal and 17 light, with these exceptions. In the Meadow oak and Dunes tomb and springs use the host land’s step 2 U (40, 6 coins, normal 26, light 13) or S (20, 3 coins). Use one primary drop only. No gate, truce or reward depends on a spawned creature.

| Place and test | First | Second |
|---|---|---|
| House Oak. Carry up or down at 4 like swimming from the instant the body centre enters sap. Leave velocities alone outside it. Reverse at Bright and Dim | Year Ring U, timber. Rush. Start with four rings like four stage hits. Each blow removes one and shortens next Rush by 1. Tap to reverse the next roll | Walking Step S, timber. A Platform until ridden 1, then glide 3 toward the trunk centre at 3 and stop. Tether pauses it. No hit. No fixed landing lost |
| Tomb. Use the drawn two states A/B once per accepted lever press. No sand through a body | Sand Butler U, sand. Bite. One per intact mould. Pour again 4 after defeat. Only first pays per mould, ordinary hammer removes mould. Pull spills it, Open 1 | The Lid U, rubble. Walk at 2. Bite. Reject hits from the facing side, back weak. Tap to turn it for 1. Never seals a passage |
| Shared Water. During Bright suppress targeting across both rectangles. First deliberate damaging attack inside marks the attacker until exit, fall or Dim. Only that player loses truce, including across the join. Never enable friendly damage | Long Drink U, timber. Bend for 1 then Bite down to the feet within 4. Tap the neck to keep it low and weak for 1 | Mirage U, sand. At the first clear three-wide patch beside a spring. Warn 0.9 on entry, fold for 1, light hit and hold only whoever remains. Pull frees. No loss of control during peace |
| Shrine. Halve downward displacement while the centre is inside the ray, including a falling object. Split at the boundary, never halve again next tick. Keep the old tool | Kneeler U, stone. At 3 bows for 1. Down continuously for 0.5 before it ends gives that player 4 to pass, otherwise Bite. **Send Down pressed and let go (or held, with a cancel) explicitly as input from the owner’s PC to the Host** — a position alone does not show half a second of holding; the Host counts continuous hold time on its tick and cancels on release, cancel, move away, fall or leave. Tether draws bow without granting passage | Dust Dancer S, glass. Fly in the ray, visible and damageable only inside it. Rush with light hit confined to the lit segment. Pull out to cancel |
| Hanging Rain. Ordinary Platform crossing on the marked drops, no pool exchange | Still Drop S, glass. An extra step. On landing wait 1 then swim 4 horizontally at 4, carrying rider. Tether holds it still. Harmless | Backwards Bird U, glass. Spit light flying backwards. After 1 reverse feather to origin at 16 and undo its actual health damage on return, up to prior health, never revive. No return hit. Pull intercepts feather and restores immediately |
| Webs. Entering a flower W holds for 1. Re-enter only after leaving. Plain mesh passes. Tether holds at W until cut with one strike | Lace Maker U, lampcap threads. Bite at reach 3. After rest spin one 4-wide line for 4 with flowers at both ends. Centre body weak. Cut either end to release all | Grey Parcel U. Tap to shake, Use to unwrap. Draw once on appearance, keep through saves. Equal weights for growl (Bite, drops thread wax), rattle (one ordinary pot roll), voice (release an actually waiting eligible Resident). Omit voice when none. Never clone a Resident or consume the fixed bundle |

**Trial boundaries.** Compare 0.49 and 0.50 on bow, 0.99 and 1 on a moving step. A truce breaker’s Helper attributes the hit to its owner. Cancel a warning if peace returns before it lands. Movement clips at first solid as for the clock ledge. If a once-only parcel’s Resident is already free, show an empty wrapping and remove it without another reward.

## 3k–r · What starts a fight and what stays

**Kept.** Keep every attack in the regional sheets. Main fights scale like the worm, mini bosses have fixed health as in [the balance rules](weapons-and-rarity.md#5-numbers-from-start-to-end). Use existing loss and participation rules. **Trial** where silent, a first wake checks a standing player only, retries after loss cost nothing on that first fight. Use the usual 3 s after all fall, 10 s empty to abandon, 40 radius at an open landmark. Memory attempts on a beaten main boss cost 5 lamp oil each. A memory loss never takes a permanent win away.

| Fight | Kept and trial wake boundary | Reward comparison and return |
|---|---|---|
| 3k [Tall Goodnight](boss-fights-meadow.md), 2,100 | Fifth lamp in Dim. All five in Bright wait until Dim. No second fight that night after a win | Night Cap once, halves dark Mob sight. Trial 1 snuff tin each win. Safe lit wood stays. On a later Dim use memory lamp, overlay the five lights only during combat |
| 3l [Neverback](boss-fights-dunes.md), 2,100 | Trial step onto the last two columns of the 60-wide road opposite the entrance cleft. Mirror once | Keep the road. Trial 3 catch teeth per participant for one later Good Catch, no early Accessory. Put approved Great Shell in the first pair if missing, never a second free copy. Memory lamp by that end |
| 3m [Hedgehog](creatures-meadow.md), 230 | Cross the white gate. Later close it on another day | Hedge Seed grows one 1 × 3 hedge in 2. Keep the flowering gate open on victory |
| 3n [Ringing Wood](creatures-whitewood.md), 350 | Enter beneath the 12-wide wood. Later ring the hatch | First Frost, freeze a step for 3 when water exists. Keep the hut, protect its occupants on replay |
| 3o [Old Sandglass](creatures-dunes.md), 350 | Enter within 12 of the waist as for Turns Over. Later Use the lower bowl | Turned Glass, radius 6 for 5, half the fight’s range. Trial use the same fall limit, only loose things and loose Blocks. Both bowls remain |
| 3p [Mother Lode](creatures-caverns.md), 700 | Pick hits the marked vein. Later hit the pulse left on the frame | A Nose for It shows ore within 10 for 1 per pick strike. Trial first rich vein 12 cold iron ore, six bars as for one great lamp. Use up to 12 natural stone cells of the final trail. No second ore on reset, no replacement of builds |
| 3q Old Rustle, 700 | Hold the bench with the thread for 1 within the drawn bed. Later repeat | Trial Bench Peg, a portable seat like Hedge Seed. One at a time, 3-wide Platform in clear air on the leaf surface, returns on pickup or support loss. No room credit |
| 3r Wrong Way Up, 2,100 | Use the lit cellar handle on the ground at local 26 before the oak gets up. Later use the memory lamp outside the home | Keep the room. Trial 4 copper leaves, 4 burrs and 4 smoked honey per participant, twelve pieces as in one land craft, split across three materials. No required progression |

**3m–q trial.** Use the [Hedge Seed](creatures-meadow.md) odds on each mini boss’s own special, independently per participant, 1 in 4 guaranteed on the eighth eligible win without one. Reset that counter only on award. Always pay 5 M (20 / 30 / 30 / 45 / 45 coins in order), half a fruit by stage. No main boss choice or oil fee. Retry a victory only from the next Bright, one wake per action. Keep the sleeping landmark and the win flag through repeats. Refuse before waking if restoration would overwrite a build or trap a body. No payout on abandonment. Crumb’s tip names the action in the middle column after Old Hush and only once that fight and reward are live.

### 3q · The blanket

**Trial.** Use the 48-wide bed and intact surface at 421. First warning after the ordinary 1.5 start delay. Cycle lift, antler, rake, bench, with ordinary boss rest. A move hurts each target once. All three exposed parts share one health bar and take ordinary damage only while up. No contact damage otherwise. A dig invalidating a column removes that column’s attack and support. Skip a wholly invalid footprint. If all three are lost, expose the bench at the viewing tunnel roof, x 21–26 for 3 each cycle, so the fight can still end.

| Move | Trial compared with the drawing and the worm |
|---|---|
| Lift | Warn 1, rise 3 in 0.5, hold 0.5, lower in 0.5. At top shake riders sideways 2 away from centre over the hold, left on tie. No damage. Tether to firm ground resists. Clip at walls |
| Antler | Mark x 6–8 for 1, thrust up 4 in 0.2 at Plunge speed, heavy 68. Remain exposed 2. Sidestep or dive |
| Rake | Mark x 30–40 for 0.6. Hand five wide, three high. Start at 36–40 and sweep left 6 at 10, hit 34. Stay exposed 2. Jump or dive |
| Bench | Mark x 21–26 for 1, rise 2 in 0.5. Exposed 3, no hit. Holding its thread continuously for the first 1 extends exposure to 4 once, like the oak latch |

Return each exposed part harmlessly at end of exposure. On win or loss lower the bed as in the drawing, free Tethers, restore no dug leaves. Leave a visible grip at the tunnel roof if the seat above is gone.

### 3r · Boots, points, cellar

**Trial.** Two equal halves of the worm’s health, then the climb. Whole fight stays inside the 54 × 30 drawing. Attack only at floor level. Use ordinary first delay and rests. Each warning locks nearest standing fighter, ties by player number. One hit per player per attack. No hit through the protected room. No attack during the climb.

1. Two boots each take a quarter of total health, width 4, height 3. Start at x 10–13 and 40–43. Alternate intact boots. Mark a four-wide patch centred on target feet, round left, clamp to 0–50. Warn 1, land from 4 up at 20 for 68 like Plunge. Stay exposed 2. A held thread during the final 0.5 extends that window by 1. Break each separately, no spill. Skip a broken boot.
2. Bare points share the remaining half. Alternate left and right, starting left. Warn a 12-long stripe for 0.6, rush a two-wide point across it at 16, height 2 for 34. Centre stripe on the marked player, clamp left edge to 0–42. Jump the point. Expose it for 1.5 at the far end. A hook held on the trailing branch gives the same extra 1. If a home blocks either attack, clip before it and expose at the last clear position.
3. At zero stop hits and stand the oak over local 26–27. No victory yet. Use the drawing’s outside climb and top shelf. Last thread release at the handle leaves 4. Use at 28 or 29 for 2 uninterrupted. Starting exactly 2 after release succeeds, later fails. A partner may hold throughout. Falling interrupts Use only. An abandoned climb resets combat.
4. Commit the win once on completion. Turn over in 2 like the moth’s exit, with no rotating collider. Settle the drawn home once, renew rooms, test both exits and reopen. On repeat leave occupants, doors, builds and inventory untouched. Use the exterior ledges on both sides. If neither climb works, refuse the memory before taking oil.

## 3G, 3I, 3K and 3O · What the materials buy

**Kept** unless marked trial, from [the recipe book](crafting-and-home.md), [Armour](gear-and-growing.md#3-armour) and 2j. One output unless a row says otherwise. A refused craft spends nothing. Test one short, correct amount and two simultaneous crafts from one share. Use the shop’s half ingredient resale rule, round down per output.

| Slice and station | Ingredients | Test against the earlier rule |
|---|---|---|
| 3G.1 Forge 3 | Each piece 10 cold iron bars. Add 10 cogs for brow plate, 10 lead pipes for coat, 40 oil for boots | 30 bars total. Trial full worn Steel set gives upward speed 18 instead of 13 on a down-hit (unobstructed rise about 3.00 Blocks vs 1.56, speed squared divided by twice RiseGravity with jump height 3.5 and apex time 0.36), radius 2.5 steam once at impact, push free small Mobs 2 away, no second hit. **QA addition** every successful down-hit can trigger again at the weapon’s next legal attack, no extra cooldown. One ring per attack even on two targets. Test centres at 2.5 and just beyond. Push radially, clip at first solid. Use the 5-wide Let Off Steam size only. A displayed coat has no effect. Alternate plates and the active move wait |
| 3G.2 Workbench | Sewing Table costs 10 timber, 4 snipper iron, 2 thread wax | No Hem stock needed for the table itself |
| 3G.2 and 3K.5 Sewing Table | Rug, curtain or flag each 3 felt + 2 moth thread. Outfit piece 6 felt + 1 odd glove | The three decorations together take 6 thread, two 5-packs at 30 before wishes. Keep Hem’s separate second sleeve at 6 felt + 1 thread wax |
| 3G.4 Workbench | Moon Glass 2 cold iron + 2 glass. Small Vane 2 cold iron + 1 paper wing + 1 spring | Read the saved dial and signed wind, no new rolls. Four bars together cost eight ore |
| 3O Workbench | Great lamp 3 keepsakes, 10 glass, 6 cold iron | One per land. At each end one happy Resident or two housed within 60, test 61 too. Free travel, reject during a boss fight or less than 5 after damage (test at exactly 5); follow [3O.3–4 Great lamps](#shared-checks) for traveller-only preload, Visit/transfer-tied ready answer, atomic landing reservation, 10 s max wait, live waiting cue and cleanup on cancel or leave. Pets later |

### 3G.3 · Workbench variants

**Trial** one lamp and one chair per land below, including a variant for each small land. The City already has Lamp. Add one lamp oil to each light row as for Cave lamp. For a chair add 6 timber as for House furniture. One output. Use the ordinary Chair’s footprint, facing and room credit. Lamp stays a grounded one-Spot Quiet variant, radius 12 with the same warmth, spawn and sickness checks as 2j. These are looks, never new protection radii.

| Land | Light and cost before oil | Chair and cost before timber |
|---|---|---|
| Wheelhouse | Dial lamp, 2 cogs + 3 glass | Wheel chair, 1 cog |
| Bad Orchard | Pip lamp, 3 pips + 2 mould silk | Barrel chair, 1 mould silk |
| Lampcaps | Gill lamp, 3 spores + 2 lampcap threads | Cap chair, 1 lampcap |
| Leaf Deep | Amber lamp, 3 copper leaves + 2 smoked honey | Leaf chair, 1 burr |
| House Oak | Bracket lamp, 3 timber + 2 glass | Ring chair, 1 extra timber |
| Tucked-In Tomb | Bedside lamp, 3 sand + 2 glass | Stone chair, 1 rubble |
| Shared Water | Palm lamp, 3 sand + 2 timber | Palm chair, 1 sand |
| Stopped Shrine | Sun lamp, 3 glass + 2 stone | Sun chair, 1 glass |
| Hanging Rain | Drop lamp, 3 glass + 2 silt | Drop chair, 1 silt |
| Webs | Lace lamp, 3 lampcap threads + 2 thread wax | Lace chair, 1 thread wax |

**Order:** Round 3 may build the recipe rules for all listed variants, including Amber lamp and Leaf chair. The playable check of the Amber lamp and Leaf chair moves to Round 5, after 3i.4 brings copper leaves, smoked honey and burrs (queue those drops before the recipes, as for the Leaf Deep chest).

### 3I · Shelf

**Kept** Workbench cost 6 glass, 4 lead pipes, 2 brass bars. Two glass per batch in addition to the pair below, two potions in 60 or spend 1 Light to finish once. Completion replaces the ingredients with the two finished potions. Q4 limits timed potions to two for 300 each. Refresh the same effect. Warn before replacing the oldest different one. Rest heals by the existing rule with a 60 wait, outside those two.

**3I.1 · Shelf ownership.** The Shelf holds one batch. Save its exact ingredients and remaining play time with the World, or the finished doses still inside. Refuse new ingredients until empty. Leaving has no effect. Save after 20 s and reopen a day later with 40 s left. At zero finish once, even if a Light request arrives on the same tick. Charge nothing for an already finished batch.

Any player in Use reach can collect finished doses. The Host handles requests in receipt order. Transfer only what fits and leave the rest on the Shelf. With two empty bags and simultaneous requests the first gets both and the second gets none. Test zero and one free dose of capacity, then reload and collect the remainder. Breaking a brewing Shelf drops the original ingredients including both glass. Breaking a finished one drops only the uncollected potions. Resolve a break and collection in Host order so nothing drops twice.

| Batch | Pair | Comparison |
|---|---|---|
| Rest | 2 lampcaps + 1 glowbud | Same as bottled Rest |
| Miner’s | 2 siltweed + 1 snipper iron | ×1.25 dig rate, same pick power |
| Glow | 3 glowbuds + 1 lamp oil | ×2 personal light reach |
| Calm / Loud | 1 siltweed + 1 glowbud / 1 snipper iron + 1 lampcap | ×0.5 / ×2 ordinary attempt rate. Trial multiply together to 1. Keep the cap |
| Steady | 2 saltwort + 1 magnet iron | Half ordinary push distance |
| Heat | 2 frost mint + 1 rootfruit | Half Burning damage. No early liquid |

**Trial wrong mixture.** Two glass and two different valid brewing ingredients, one of each with no listed match, give two Wrong potions on the same timer. Roll equally among high voice, lamp hiccups and footprints per use for the existing 60. Cosmetic only. Refuse missing materials, a known but unavailable recipe or an occupied Shelf. Keep later ingredients, water and unsupported effects out of the list.

## Approval and play

Q5 still gates any future weapon outside these sets. Keep a blocked reward out of ordinary play with its fight. The first play checks are a solo worm fall and retry, a Guest at the latch, an occupied oak on repeat, collecting the six craft pairs without crossing into a later land, and prices under all four wishes. These numbers make no claim about frame time, memory or how a fight feels.
