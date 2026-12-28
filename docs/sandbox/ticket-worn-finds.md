# 3H.2 · What the worn finds do

Wear a find, hide its picture and try it with a friend. Start after [3H.1](ticket-accessory-places.md), 2E and 3A.2a–c as [3H](step-3.md) requires.

**Code checked.** On `origin/next-playtest` (b7755b34) and `origin/feat/land-finds` (923e5f24) all twelve below drop and fit. The visible gear list already carries both costumes. Neither branch gives the other ten their use. `feat/land-finds` already covers Hard Head's push, Thumb Skates' grip and Parasol Hat's fall. Reuse them. Leave heat, the limit per kind (3H.3), Lead Soles and Strength out.

## What counts

Use `Bag.IsWearing` on the Host and the last confirmed bag on the owner's PC, including the Host's own player. Hidden or favourite counts. In a bag cell, owed or on the ground counts zero. Two copies give one use. Hiding, a refused exchange, replacing like with like in one exchange or removing one of two leaves every clock running.

Removing the last stops its use immediately. Keep completed digs, damage and speed already gained. On losing the last health or becoming a Ghost keep the places and pictures, clear these finds' clocks, swings and buffered moves, suspend all ten uses. Start fresh on getting up, joining or loading. Save only existing gear and character knowledge. On [going home](ticket-going-home.md) a refusal changes nothing. On arrival clear movement, digging and stillness, keep Coat and Fuse on their original clocks, read the new land and light. Arrival is neither a fall nor a heal.

## Rulings

Read the [finds](finds.md), [gear](gear-and-growing.md), [balance](balance.md), [step 2 words](words-step-2.md) and [step 3 words](words-step-3.md) together. The last column settles their gaps here. New numbers are trials. Distances are in Blocks.

| Find | What the sheets give | Decided here |
|---|---|---|
| Turnip Grin and Wooden Head | [Mask](meadow-mobs.md) and [front half of a camel](first-lands-mobs.md) | Draw one visible mask on the face and one visible hat above it, together if worn. Keep eyes and flame readable. Zero Armour, disguise or change of hit box. |
| Shopping List | Three things of this land still to meet | Show Mob names privately on its Gear card. Take the base land in `LandShown.Now?.Land`, with the caller's half-second `LandShown.Every` refresh and wait for ground. From `MobLists.Real.Of` take Day, Night, Below, InWeather, Rare in printed order, regardless of hour, weather or sickness. Skip repeats and the character's [Met](ticket-ask-crumb.md). Stop at three, show fewer if fewer remain, none before the first land. |
| Dirty Fingernails | A quarter faster. Gear's 75% best leaves these out | Add 25 percentage points (up to 100% total) on Rubble, Silt, Snow, Sand, Packed Sand and both Firm soils, Meadow and Frozen, even placed. Keep hardness, reach and the 8.5 per second cap. Restart an unfinished swing when its rate changes. |
| Bucket and Spade | Twice the loose ground, deferred by [land weapons](ticket-land-weapons.md) | Double only the natural, unplaced, unlent Loose Block's own `Item.Dug` stack in a successful hand dig. Count each Spot once. No bonus on walls, dislodged objects, blasts or a fall. |
| One More Coat | Half after 20 seconds without a hit | Count continuous wear from equip or last health lost to a hit, by Host clock. Halve the final positive damage, round up, after Armour, its floors and cactus limit, including what comes as `HurtFrom.NoArmourHelps` (falling ground, pins), once, last. Keep pins' existing Armour calculation. Only an accepted hurt restarts the clock. |
| Hold Your Breath | Beyond 6 unseen, no warmth for Nine Breaths | Stay grounded within 0.05 of the first centre for 0.5 s; the Host finds out for itself whether they stand (ground, Platform or carried) from the body it sees, with no new field in a message. Moving farther, jumping or being carried resets it. A stationary heal still counts. Omit from Nine Breaths at every distance and ordinary Mob sight beyond 6. Keep hearing, lamp warmth, bosses, committed warnings and contact damage. |
| Felt Soles | [Equipment rules](weapons-and-rarity.md) include landings as well as steps | Silence both for every listener. Keep the separate arrival sound for going home. Leave dash, tools and falling Blocks audible. Skip this player when testing whether a sleeping Owlet wakes by sight. A hit or another player can wake it. Awake sight is unchanged. |
| Spare Fuse | Twice the reach for 5 s after a heal | Check wear when `Vitals` finishes a heal and spends Light (in private `Vitals.Heal`, called via `Tend` or `StartHeal`, normally 3 after 0.8 s, 2 with Lamplighter near a lamp). Refresh to 5 s on the next success. Starting, cancelling, giving Light, food and potions give nothing. Double current Spirit reach for everyone and for the Button Thief's light check. Keep normal obstruction, facing, Light balance, lamps, warmth and spawning. |
| Round Eyes | [Owlet drop](meadow-mobs.md) gives a third farther | Only the owner sees an outline of a dark ordinary Mob (trial: `LightPicture.Darkness` at the Block of its centre is 128 or more of 255) within 4/3 of current Spirit reach, centre to centre, clear sight, on screen. Apply Fuse first. No extra light, map discovery, targeting, camera pull or change to warnings. |
| Bouncing Boots | The Gulp gives them. [Step 2 words](words-step-2.md) gives the jump-before-landing move | Press Jump in the last 0.12 s before landing from at least 5 of free fall to jump 4 high instead of 3.5. Include both boundaries. Require wear from press through landing. One press, one jump. Holding alone never bounces. |
| Second Knot | Half a second when a Hook lets go | On a stuck [Umbrella Bat](first-lands-mobs.md) opening naturally, end the step and all real threads together. Give each wearer still holding a private swing about the old top for 0.50 s. No grace on defeat, support dug away, Hook removal, cut, tap, release or replacement. |

## Merge in order

Write each row's rule tests first. Run the player cases as Host and as Guest. Plant the last column one mistake at a time. Slices 1–8 use existing messages only.

| Slice and judge | Given | When | Then | Mistake to plant |
|---|---|---|---|---|
| 1 · Pictures, each PC | Both costumes and a second mask | Hide first mask, then second | Draw one mask then zero from `WornBy` on both PCs. Hat stays | Hide by kind |
| 2 · List, owner | New character in Sunk City | Host credits Trundler to one of two friends | Both start with Trundler, Wick Snipper, Downpipe. Only the credited player replaces Trundler with Moth Lamp on character sync. All six met gives zero | Read World history or count repeated Night entries |
| 3 · Pick, owner and Host | Pick 1 on loose, soil, ordinary stone | Wear two, add another 10% on loose, try pick 10 there | 3.75, 1.875, 1.5 per second. With 10% get 4.05. Pick 10 caps at 8.5 | Multiply bonuses or treat all Firm alike |
| 4 · Bucket, Host | Two players reach one natural sand Block, winner wears both digging finds | Dig together, then place and dig one again | One loose stack of 2 even with a full bag, then 1. Natural lent gives 0. Remove Bucket before the winning dig and get 1 | Double every drop or omit the lent check |
| 5 · Coat, Host | Fresh wear, 11 damage after Armour, plus 10 raw at 100 Armour on 100 health | Try separately at 19.99 and 20 s, then repeat in protection | Lose 11 or 6 (3 vs 5 on the floor case), then 0. A refused hit at 20 leaves the next 11 worth 6. At 1 health cactus takes 0 | Halve before Armour or charge from the sender's time |
| 6 · Breath, Host | Clear sight at 6 and 6.01, another player at 8 | Wait 0.49 then 0.50 s. Move 0.06 | Visible at both, then only at 6. Pick the visible friend over the hidden nearer player. Nine Breaths ignores even at 2 until movement | Filter after choosing nearest |
| 7 · Boots, owner | Fall 4.99 or 5, Jump 0.12 s before contact | Land on solid ground or a Platform. Repeat at 0.121 or drop through | 3.5 or 4. Expired press and pass-through give no bounce. Removing before landing leaves ordinary Jump | Measure speed or count a held button |
| 8 · Eyes, owner | Spirit reach 6 (and 5) in darkness | Put Mobs at 8 and 8.01 (and 6.66 and 6.68 at reach 5), then wall off the nearer | Only the nearer gets outlined, then neither. Friend sees neither outline | Round range up or brighten the scene |
| 9 · Soles, Host and listeners | Sleeping Owlet, wearer at 2 | Hide Felt Soles, land, then bring an ordinary friend to 14 in sight | No step, landing or wake from wearer. Friend wakes it. Wearer can now be seen | Use visible pictures for sound |
| 10 · Fuse, Host | Wear Eyes too, 9 of 9 Light (`Vitals.MostLight`) | Start heals at 9.2 and 13.2 s (pay 3 at 10 s and 14) | Reach 13.2 then 10.6 (still 10.6 at 18.5). Outline reaches 14.13 after the second heal. At 19 reach and outline return to 5.3 and 7.07. A thief 10 ahead in clear sight loses the light | Start at button down or double twice |
| 11 · Knot, Host grants, owner swings | Bat sticks at 0 with two holders, one wears Knot | Opens at 2, or fits only at 3 | Both threads end at opening. Only wearer swings until 2.50 or 3.50, exclusive. Removing at 2.2 ends the first swing then | Time from sticking or keep the real hook alive |

**Who checks what**

- The owner decides Boots, Eyes and List. Friends see the jump through ordinary movement. Keep the Host checks for cushions.
- In 3 use the same `Digging.SecondsFor` in `WorldHand` and `WorldHost.SwingHand`, taking the slower of two Spots. Only raise the Host's 75% allowance for eligible wear and ground. Still divide the time by 3. Keep pick, reach, seen Block, protection and repeat checks. In 4 check wear in `WorldHost.Dig` and apply the bonus in `BlockHost.DropsOf`. Friends see the swing, changed ground and loose stack.
- In 5 cover both `Hurt` and `BeHit`. Send the reduced hit once. In 6 and 9 filter candidates before choosing or reacquiring, using positions the Host has seen. Friends see ordinary life and Mob changes.

## Where they meet

- **[Falling sand](ticket-lands-maker.md#ticket-2d-rules-sand-and-rubble-fall-q21).** Test 4 again when sand lands. In flight there is no Spot to dig. Settled natural sand gives 2, settled placed sand or sand marked placed over a lent Spot gives 1. A blocked fall spilling an Item gives 1. A stale dig gives nothing.
- **Two moves.** Test Boots with Hat and again with Knot. Measure the highest feet since leaving support. Start over on ground, ledge, water, thread, forced move or teleport. Up with Parasol Hat caps free fall at 10 instead of 20. The same 5 still buys 4. On an 8 drop a jelly cushion wins with 6, never 10. Keep its spent landing. A thread hop spends Jump before Boots. Skates affect grip, Hard Head only the dash. Keep ground and real thread refills, solid ceilings and the 22 speed limit.
- **Other threads.** Knot grants no step, refill, Reel, new hold or combat target. Release, jump, dash, a new hold, blocked line or loss of control ends it immediately. Keep ordinary release speed. Time the 0.3 s Shot allowance from the real end. A Loose End tip tap spins it for 1.5 s. A body hold stays a normal thread. Test both for zero grace. [Long Sting](ticket-land-weapons.md) uses a live Mob thread when aim is absent. A new sweep after opening gets no such aim. A 4 s mark still ends at 4.

## Across the wire and in Unity

**Settled numbers** under [numbers](../agents/numbers.md): for slice 9, Host message 161 (one reliable ordered message for player, silent feet and Fuse expiry in Host seconds, zero until slice 10). For 11, the grant goes in `MessageKind.Thread` at its ending, with optional fixed point and Host expiry for the owner tied to the existing hold number. Ask for a `Messages.Version` at each format change. No request, Item, Mob or save number.

Send the full feet and light state on entry, change and expiry, even with hidden gear. Clear on leaving before player number reuse. Reject bad flags, nonfinite times or points, points outside the World and trailing bytes. Use `LightSource.Spirit` reach in air, `(40 + floor(40 × Light / capacity)) / 10`, before adding the source Spot's strength.

Repeat at 150 ms round trip and 2% loss. Delay wear, repeat a dig and lose the first update. Wait for confirmed gear, retry through reliable delivery, never replay an old sound or grant a second drop. Join 4 s into Fuse and see at most 1 s. Receive Knot 0.15 s late and use at most 0.35. Ignore grants that expired or whose hold the owner already released or replaced. Friends and late joiners see ordinary movement and the ended thread. They cannot attach to the old point. At 19 s on Coat, home leaves 1 s to wait. Falling, becoming a Ghost or rejoining costs all 20. Repeat with Fuse and Knot against the rules above. Plant a clock restarted by a duplicate packet.

**Unity pass after the rules.** Use scripted input on two PCs for actual heights, ceilings, moving off edges, swing release and camera follow or cut on arrival. Flight and collision wait for #26. Check hat and mask layers, quiet feet, the private list, light falloff, cover and readable warnings in darkness. Keep distance, timing, sight and height choices in rules tests.
