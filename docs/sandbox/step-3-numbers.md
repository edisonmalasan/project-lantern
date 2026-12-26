# Step 3 numbers for review

## Which tests need numbers

Read with [the tickets](step-3.md) at 1a67efde and decision 75. **Kept** means already specified. **Trial** means my proposed value for the Producer, including any new tie or boundary rule. In a mixed table the source column is kept and the proposed column is trial. All distances in Blocks, speeds per second, times in seconds unless marked. These are rule tests. Play and #26 measurements still matter.

| Slice | What to put in a test before it can pass | Where to start |
|---|---|---|
| 3C.1–3 | Sensor, pin spacing, hits per burst, reset, line ends, launch arc and small Mob landing | [Traps](living-world.md#the-traps-in-numbers) plus the trials below |
| 3F.1–3 | Cost, station left behind, ore count, pick and yield | [Chain](crafting-and-home.md#1-the-chain-stage-by-stage) |
| 3f.1–4 | Range metric, chance, collision of two choices, protection, bell cost, time and reach | [Creeping](living-world.md#3-spreading-and-cleaning), Q9 |
| 3a–b, 3c.1, 3d.2–4, 3g.2–3, 3h, 3i.2–3, 3C.4–6 | Widths, clearances, clock, wear, weather, cap arc, six room tricks, leaf speeds, remaining trap marks | Level Designer’s places-step-3.md through 29a6f36c on docs/places-step-3. Use its local coordinates throughout. #26 still owns performance |
| 3c.2–4, 3e, 3g.4, 3h, 3i.4 | Each spawn condition and weight, size, health, warning, hit, movement, recovery, thread and yield | [City](mob-numbers.md) and [land creatures](creatures-other-lands.md) |
| 3G.1–4, 3K.5, 3I, 3O | Set hit and bounce, cloth and land costs, lamp radius, instruments, mixes and travel | [Recipes](crafting-and-home.md), Q3–4. Fill missing costs below |
| 3j.1–6, 3J.1–3 | Fruit count and rolls, wake, arena, hit windows, floor loss, retry, iron and permanent gift | Q11 and the worm below |
| 3k–p | Wake, return, drops. Keep all existing movement and damage rows | [Boss rules](boss-fights.md) and the four regional fight sheets |
| 3q.1–3, 3r.1–4 | Wake, health per part, attacks, lift, latch, loss, replay and prizes | Leaf Deep drawing and trials below |
| 3Q with 3A.5, 3P | Ten land sources and cards, sixteen boss cards, prices, duplicates and eligibility | Q5. **A boss cannot drop a weapon until its card is approved.** Test the move in isolation first |

**Kept elsewhere.** No new balance number needed for 3S.1 (four connections), 3A.1–4 (C57, C59 and two +3 wicks, cap 15), 3B, 3D–E, 3H, 3K.1–4, 3L–N, 3R, 3S.2–4, 3T or 3X. Use each ticket’s own boundary pair and linked table, including Q7’s uninterrupted 5 and Q12’s round up once. All slices inherit section 3’s simultaneous requests, late join, full bag, loss, crash and older save checks. Never add a missing region to an old World.

## First reviews and their follow-ups

### 3C · Six devices

**Kept** from [the trap table](living-world.md#the-traps-in-numbers), Q8 and the placement trials. Use the swept marks there, mirrored with the room. An entry by two bodies on the same tick is one activation. A Ghost or small animal cannot start one. Machines reset from the last active instant. No saved-up crossings. An idle machine needs a fresh entry. Disarming uses one ordinary hammer action on the quiet side and returns one device, including a spent weight. An exploded mine returns none.

| Slice | Kept on its first ground, player / Mob damage | Trial and comparison |
|---|---|---|
| 1 Pin organ | Two cells ahead unless wired. Red key 0.6, five pins, 12 at 16, one high, 26 / 21, reset 2 | Fire at 0.60, 0.70, 0.80, 0.90, 1.00. At speed 16 the gap is 1.6, less than a standing body’s height. Pins start on the muzzle edge, stop on first body or solid, ignore Platforms. One damaging hit per target per burst. Clear lane ends at 1.75, ready at 3.75 |
| 2 Trip thread | Between ends up to 16 inclusive, test length 3. No damage, reset 1 | A crossing includes an endpoint. Signal one tied device once even for a fast sweep. Consume the signal during the organ’s reset. Cross at 0, 1, 3.75 with exits between. Expect two warnings |
| 3 Spring plate | Plate contact, click 0.5, up 8 or across 10, no hit, reset 2. Mob.IsSmall lies 1 on landing | At firing take only bodies still touching. Up uses the cap’s 32 launch, gravity 64, terminal fall 20. Across use 20 for 0.5 at fixed height, then fall. Clip at first solid, no crush. Launch once at 0.5, ready at 2.5, even on a miss |
| 4 Hour weight | Under its three columns. Rattle 0.9, 68 / 80, drop 20 and roll 10 once | One hit per body across both legs as for one Pin burst. First roll at 1.1, stop at x 24 after 13 horizontal Blocks, t = 2.4 on the drawing |
| 5 Steam valve | Enter the six cells ahead. Warn 0.7, live 1.5, 34 / 30, reset 4. Wet 8 as in [effects](weapons-and-rarity.md) | First contact per body, including late entry. Push 6 at the plate’s 20, clip at a solid. Ready 6.2. No water cell |
| 6 Popper mine | Plate contact, fuse 0.9, radius 2.5, 68 / 80 once | From centre of fuse cell to nearest point on body, boundary included. Centre the separate 3 × 3 dig there. Dig natural hardness ≤2 only. A target at 2.5 takes the hit even outside the dig |

**Trial.** Compare with the existing one second of protection. One trap hit per target per activation even after protection ends. Apply ordinary mitigation, then cap combined damage at floor(0.60 × maximum health), so 68 becomes at most 60 at 100. Boss damage rounds down after the table’s quarter, e.g. 80 → 20, once per boss in 2 across all traps. Hold a thirteenth moving device in trigger order, tie by Spot in row then column order, and start its full warning when a place frees. Save the phase, elapsed play time and already hit bodies. A join or load never replays a launch.

### 3F · One forge grows

**Kept** from [the metal chain and stations](crafting-and-home.md). At an existing Forge 2 spend exactly 10 Old Hush bell bronze and 10 brass bars to make that station Forge 3. Keep its footprint and every Forge 2 recipe. No loose station, green bronze or bitten iron. Two intents at level 2 give one change and one charge. Try 9 of either, even with 10 of the wrong bronze.

Bell pick 3 takes cold iron ore, pick 2 fails. Smelt 2 for 1 at Forge 3 as for brass at Forge 2. One bar costs two mined Blocks, the suit’s 30 cost 60. Of about 700 ore in Small use **trial** 234 deep and 466 in the Whitewood, nearest even split to the chain’s one third and two thirds. Check station lookup on either side of the upgrade. Keep the next forge’s 10 bitten iron and 10 cold iron bars out of this payment.

### 3f · Crumble

**Kept** from [Creeping](living-world.md#3-spreading-and-cleaning). One independent 1 in 40 per sick Spot per 30 of World play. Test at 29.99 and 30, including an unloaded Chunk and a reload. No offline time, Luck or later stripe. Eligible natural ground is stone, cobble, silt, salt, salt crust, ice, frost stone, root soil, sand, shell sand, timber beams and brass ore. Exclude placed Blocks, back walls, furniture, water, vines, Base and Spots within 12 of a lit lamp. Neither a lamp nor a trench cures existing sickness.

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

Use the Host’s existing owned check and personal loot handling, including overflow. With no eligible repeat row pay just the fixed amount. Refill one empty stump per Bright up to six, lowest row then unmirrored x, at least 40 from every build. If blocked, check again next Bright. Two bites tremble, third saves the wake. Before a first win, losing leaves two bites credited. After a win fruit still pays but only the memory lamp can wake the boss again.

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

**Trial for 3P.** Use BossGifts.Offer once per participant with the approved set. Two unowned cards without replacement, one if only one remains. Settle a previous choice by the existing rule. With all four owned use the merged MaterialInstead = 8 until Tunings exist, so a repeat worm win then pays 16 iron. An empty **unapproved** list never triggers that substitute. Keep incomplete fights out of ordinary play. Use the existing 1 in 10 trophy roll, guaranteed by win 20, separately from the choice.
