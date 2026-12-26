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

## 3Q and 3A.5 · Land cards

**Kept** from [the weapon tables](weapons-by-step.md), [2j](ticket-land-weapons.md), [the shop](ticket-shop.md) and [the land list](lands.md). This key covers 3P too. All stage 3. Read **start / active / rest**, then **damage**, then **reach**. A dash in the middle means launch once after start. Cycle = start + active + rest. Hit one target once per use unless specified. No new push unless given. Apply shared Class, special shot, Light, Helper strength, stop immunity and boss rules. A boss takes +25% on a hit that would move or stop it instead. No friendly hit or movement without riding voluntarily.

| Class | Kept Tether move on every card | Trial baseline when a card gives no exception |
|---|---|---|
| Steel | Full circle and speed bonus to ×1.5 at 22 | One hit per target through the arc. Compare Falling Short, 14 per 0.34 |
| Shot | Add swing velocity once on release | Straight at 16 as for Lap Runner, capped at 38 with swing. First solid or target ends flight. A child shot inherits no second bonus. One special shot per use, on primary hit only |
| Spark | Along the thread at 22, 2j arrival and release rules | Free tap flies straight at 16, earns Light as usual. Hold 0.30 for the paid move, pay once on release via BigSpark.Price. No charge or effect on invalid placement |
| Flock | Recall the owner’s Helper at 18 | One key, use the ordinary baton, orders and return rules. Use the timing on the card for Helper attacks. Seek a visible ordered target then nearest within 12, ties by Mob number. No extra keys from a picture of a group |

**Trial limits.** Use the usual 8 shots, 6 Helpers and 1 large placement per owner. Check space for an entire burst before spending. A pair of gates is one placement. New placement retires the old one safely. Temporary marks belong to the owner and target. End them on target defeat, owner leaving or changing weapon. Release riders without damage when support goes. No extra projectiles or effects on late join. Count hit intervals from the previous successful hit. Damage comparisons below are raw before bonuses.

**Kept chest rule** from [the fixed finds](places-two.md#one-fixed-thing-in-each-small-biomes-chest). Count separately per character, kind and World. First guaranteed, later 1 in 5 with Luck, ordinary contents otherwise. If already owned use the next missing approved thing in the same circle, then a choice of two Tunings. **Trial** while neither exists give ordinary contents plus the fixed weapon’s resale value once on that successful roll. Never give an unapproved item. No retroactive refill. Use the first ordinary deep Caverns chest for Marble Run, the apple with a door, upturned cap and handled heap for the next three. Keep all four distinct.

**Prices.** Reference 60 M = 540 coins. All found weapons including 3P sell for 108. Six **trial** Workbench crafts each take 8 + 4 land materials, as many pieces as Conker’s brass plus another six. At 5 coins per Mob material the recipe pays floor(60/2) = 30. Use the actual ingredient prices if lower. No shop stock implied. One craft gives one weapon.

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

Apply the 3Q key and the 3j gift test to each boss. **All names and additions are trials for approval.** The first eight keep the corresponding [timings and damage](weapons-by-step.md). The last eight use those as comparisons. Use the order printed within a set. Trial test values never add a weapon to a live prize table.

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
| Paring Knife · Steel · Striking | Falling Short 0.04/0.08/0.22, 14 at 1.8. Eight chips, then 1.35. Dash recalls for 14 each, four per target maximum | One chip at first hit per swing, shrink only on eighth. Return to dash start at 22 along clear paths. After 4 per chip return harmlessly. A thread circle still loses one |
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
