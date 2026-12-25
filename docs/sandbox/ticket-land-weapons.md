# Ticket 2j. What the lands give

Part of #64, [step 2](step-2.md). Rules first, no Unity. The player can bring a find home, make a weapon or a light, and use it with a friend. The first Line lets you direct a Helper without calling a new one. Numbers for a first playtest.

**Needs** #49 and #54, the Whitewood (#85) and Dunes (#87) drops, their Item and Mob numbers, and the merged lands. Use the old IDs wherever a drop already exists. The Caverns' recipes below are for their materials when 2i lands. They do not hold up the other lands. No new Caverns encounters here.

## One slice at a time

Each numbered section includes the item, how you get it, its use and thread move, Host and Guest messages, late join and tests. Test through the hand, the Host and two Guests as for [the first weapons](first-weapons.md#who-decides-what). Each slice can land green without the next. After the seven, finish the lights and wearables, one land at a time. The first six can start independently once their named ingredients or drops exist. Leave the Line last among weapons.

- The [seven numbers](weapons-by-step.md#step-2) give start, active time, rest and reach. Distances in Blocks, speeds per second. Aim on release for a throw, at the end of start otherwise. The ordinary buffer, interruption, down-hit bounce and [Class moves](first-weapons.md#what-the-thread-does-by-class) hold except where specified here.
- The owner's PC proposes each direct hit, showing it immediately. The Host checks use number, time, reach, cover, target, speed and repeats. Only it spends Light, changes health, counts hits and moves Mobs. The Host owns Helpers, parked weapons and their hits. A player's own PC alone moves them. A direct use earns 1 Light on its first hit only. No extra Light from a splinter, parked weapon, Helper, mark, carry or Big Spark.
- Solid Blocks and shut doors stop a path. Platforms only support rolling or resting balls. Check the swept path between steps. A boss and its linked parts take one hit from a use, separate bodies can each take one. Apply damage before a secondary effect. Nothing sticks to a replacement body. Small for carrying means a pullable ordinary Mob less than 1.6 wide, never a boss, mini boss or Boss Part. Use the usual 3 s protection against a new forced stop.
- The Host relays accepted uses and changes, including owner, use, target or anchor, time and expiry. Others reconstruct motion from the same numbers. On joining send current persistent effects, remaining times and moving bodies with their start and destination. Never replay a hit. Use Host order for simultaneous claims and lower Mob number for equal distances.
- **Fall.** Cancel the hand, any return to the player and any forced movement of a Mob. Released free shots finish. Already applied timed effects expire normally. **Leave, restart or World close.** Cancel that owner's attacks, counters, marks, Helpers, temporary surfaces and effects. Release anything carried where it is. Never save combat state. Keep the Items. Test all three endings with a friend present.
- **Sources.** Icicle from Umbrella Bat, Thigh Bone from the last of Nobody's Tracks, Snow Roller from Still Coming, Camel Spit from Pantomime Camel. Chiming, 1 in 25, guaranteed by 50 per eligible player, with [the same land's finds](finds.md). Keep the existing roll and its misses. No second roll on equipping a weapon. The three crafted weapons are Ticking. Use the usual weapon stack and bag rules.

### 1. Icicle

Steel. Four swings a second for 9. On the fourth damaging swing by the same player on the same body, reset that counter and plant one splinter for 4 s. Count other targets separately. A stump still hits and counts. Reach 1.6 normally, 0.9 for 2 s after breaking, only 1 s if standing on ice or snow at the break. Changing weapon does not regrow it.

**Drive it in.** The next direct weapon hit on the body consumes the oldest live splinter before adding any new one. Add 16 for its maker, 24 for a friend, credited to the striker. No chain from that damage, fire or a Helper. Keep three per body across players, replace oldest. Bosses take both effects. Show the splinter count and the maker's regrowth. A fall resets unfinished counts.

**Thread.** Swing all round at the current reach. Apply the usual Steel speed bonus to 9 only. **Test** four ordinary hits leave a 40-health Mob at 4 with one splinter. Two friends hit a boss together and only the first consumes it. At 4 s it is gone. Compare stump reach at 1 s on snow and on stone.

### 2. Thigh Bone

Steel. Throw from the hand at 16, radius 0.25, turn at 9 or first cover. Return towards the moving hand at 16. At cover on return, loss of owner or 2 s total, vanish. No bag item leaves the player. Allow overlapping throws at the table cadence. Deal 23 once per body per throw across both legs.

**Fetch.** Count damaging hits on small Mobs per thrower across throws. On the third, reset. A living eligible third target catches it and ends that flight. It runs at 8 using its normal walking route to within 1 of the thrower, for up to 2 s. Release for a blocked path, thread pull or loss of the thrower. Only on delivery is it Open for 1.5 s. A lethal or protected third hit simply flies on. Large targets and bosses take 23 and never count. Show the carrier and who it follows. Falling clears unused counts.

**Thread.** A swinging throw sweeps a circle of radius 1.5 at release before flying, sharing the same hit list. Take the Steel speed bonus once at release. **Test** out and back through one Mob is one hit. Two small hits, a boss and a third small hit give one carrier. Dig a gap on its way. No permanent hold or duplicate bone.

### 3. Snow Roller

Shot. One per second. Roll horizontally from the feet at 8, diameter 0.5. Fix the travel budget from the starting surface, 24 on snow and 16 otherwise. After every complete 2 across add 2 to 14 and 0.125 to the diameter, capped at 30 and 1.5. Check the enlarged body fits before growing. No step up. Follow drops of at most 1. At a wall, a deeper gap, no room to grow or end of range, stop on the last support. A player can stand on the top from above for 5 s, never get wedged. Dig the support away and it dissolves.

**Roll again.** One hit per enemy per run, bosses included. At full size take surviving eligible small Mobs along at the front until blocked or the run ends, at most 2 s. No repeated crushing. Any direct weapon hit on a resting ball sends it away from the striker at 8 with current size and a fresh distance budget. Tie goes the way the striker faces. First hit wins. Damage belongs to the maker and the friend helps. Three balls per maker including moving ones, fourth removes oldest and frees passengers. Fall leaves them rolling or resting. Show size, support, passengers and time left. Use Still Coming's one-way step.

**Thread.** Add horizontal player velocity on a fresh shot while tied or within 0.3 s of release. Use the resulting direction, stop immediately at zero. Damage depends only on distance. **Test** at 15.99 across it hits for 28, at 16 for 30 before stopping. A friend can restart it only once in the same instant. No carrying a boss.

### 4. Camel Spit

Spark. A blob of radius 0.2 flies at 15 in the aimed direction with downward acceleration 10. End at the first target, cover or 0.6 s. Deal 11. Slow ordinary movement to two thirds for 2 s, refresh only. Each third hit by the same player on that Mob fixes its aim at the player's position at that hit for 2 s. A warning already given stays true. Do not alter attack speed or range. One misdirection per Mob per 8 s across players. A third during the wait consumes the count. Bosses take damage only. Fall clears unfinished counts.

**Big Spark.** Pay 3 Light at release after 0.30 s, hit for 0.10 s, rest 0.60 s. A 60 degree cone of length 5 hits each visible enemy once for 55. No slow or count. At the far end, shortened by cover, look down up to 3 for ground. Centre one slippery strip there up to 3 across, clipped by gaps and walls, for 4 s. Use the Frost Gulp's surface rules. No ground means no strip. Show the strip and the stale aim point. After 20 s idle in hand, spit once at the closest standing friend, picture only. A new use resets the joke.

**Thread.** With no aim or aim within 20 degrees along a held thread, travel along it at 22. Resolve a hit on the attached enemy, otherwise start the arc or cone at the far end in that direction. Big Spark always casts the cone there. A broken thread ends the travelling cast at its current point. Never hurt a friend. **Test** at 7.99 s and 8 s, two players alternating, a wall in the cone and a severed thread. No duplicate charge.

### 5. Cold Nose

Flock. One key, standard stage 2 baton. The Host sends it after an order, else the nearest visible enemy within 12 of the owner. Run 9, jump 4. Bite within 1 for 13 once per second. After the owner stands within half a Block for 2 s without jumping, hide until moving or biting. Hidden it draws no attention, waits in place and bites within reach for 26 once. Require another 2 s to hide again. Bosses can be bitten, never carried.

**Bring it.** After a bite leaves a small target alive strictly below one quarter, carry it home along a clear route for at most 2 s, then hold for 2 s only on arrival within 1. No biting during transport. Blocked, pulled or defeated releases it. Without a fight fetch one eligible loose stack within 12, including down a shaft up to 20 below and within 12 across. Follow Button Mice ownership, reachability, full bag and retry rules. Never move an item through rock or copy it. Show what the Helper holds. On replacement or fall release items for the owner, on departure for everybody. No pet after either.

**Thread.** Tap the Helper to release its cargo and recall straight to the owner at 18. Stop at cover. One normal bite per crossed enemy, no fetch, concealment bonus or Light on recall. **Test** 10 of 40 stays free, 9 can be carried. Compare a shaft 20 deep with 21. Lose connection with a full bag and one stack in transit.

### 6. Conker

Steel. Hold for one turn every 0.5 s, radius 2.5, first strike after 0.1 s. Once per turn per target, 19. Release launches the nut at 14 for up to 8, radius 0.25. One hit per body on this flight. Stop at cover. Back in hand 1 s after release unless wound. Tap before the first strike gives the throw alone. One nut per player. Changing weapon while held cancels the wind. A fall removes even a parked nut.

**Wind.** Use existing post, hook and tree positions. During the outward flight only, check the swept string from the release point to the nut against their centres, radius 0.25. Choose the first contact in time, nearest release point on a tie. A trunk counts at the first intersected trunk Spot. Never wind through cover. The Host fixes that centre and the incoming angle. The nut circles there clockwise at radius 2.5 for 5 s, ten half-second turns, one 19 hit per visible target per turn. No further winding or Light. Cover shields targets each turn. Free hand for another weapon. Losing the anchor ends it. Show centre, phase and expiry. Boss damage is ordinary.

**Thread.** The held circle and release use the Steel speed bonus, sampled at each start. The player's Tether stays separate. A parked nut keeps base damage. This needs a swept string test and timed anchored attack, no new player rope physics. **Test** fire past two posts, remove the first, then join late. Never a second orbit. At full duration a stationary visible boss takes at most ten parked hits.

### 7. Long Sting

First [Line](gear-and-growing.md#lines-whips-that-mark). **Build last.** It needs shared mark ownership, expiry, transfer, Helper orders and damage across every Helper. Occupies the hand in place of the baton, costs no key and calls no Helper. The held attack repeats. Sweep a 6-long arc from 60 degrees above aim to 60 below in 0.10 s after 0.12 s start, rest 0.28. Mirror for left. Clip each ray at cover. One hit per enemy, order by first contact then distance. Deal 15, 11, 8, then 5 to each further enemy (70%, 50%, 30% rounded half up). The slow stroke gives 30 a second against a 29.4 baton budget.

**Mark.** The last target touched by the outermost 1 of the arc gets the owner's mark for 4 s. A haft hit alone cannot mark. Redirect that owner's Helpers. Add 15% to their hits there, round once after adding bonuses. Keep up to two different Lines' marks on a target, sum capped at 25%. A repeat by the same owner and Line refreshes or moves its mark. Different owners never multiply one another's bonuses. Use newest order for targeting. A boss may be marked. On defeat transfer once to the nearest visible living Mob within 4 for the remaining time, no new damage or timer. No eligible target ends it. A fall ends that owner's marks. Show tip, marked target, owner and expiry, including a transfer.

**Thread.** Tapping a Helper still recalls it. While tied to a Mob, no aim uses the line to that Mob as the middle of the arc. It must still touch the tip to earn a mark. **Test** a 20 hit becomes 23 then 25 with a second +10% mark. Third distinct mark evicts the oldest. Kill at 3.9 s and the next mark lasts 0.1 s. Two friends mark different targets without stealing orders.

## 8. Make and use the finds

Use the Workbench. One item per recipe, stage 2. These rows are for the implementation of 2j. Keep the [recipe data](../../tools/recipes.json) unchanged until the corresponding item exists. Enter missing ingredients as materials from the sources below, with the stage of their Item, and update the materials sheet and recipes together. Crafted alternatives never advance a drop counter.

```json
[
  {"make":"Conker","count":1,"at":"Workbench","stage":2,"needs":{"Chestnut":1,"Brass bar":6,"Thread wax":1}},
  {"make":"Cold Nose","count":1,"at":"Workbench","stage":2,"needs":{"White hide":10,"Claw":2}},
  {"make":"Long Sting","count":1,"at":"Workbench","stage":2,"needs":{"Bone":8,"Striped skin":4}},
  {"make":"Turnip lamp","count":1,"at":"Workbench","stage":2,"needs":{"Turnip lantern":1,"Timber":2,"Lamp oil":1}},
  {"make":"Cone lamp","count":1,"at":"Workbench","stage":2,"needs":{"Fir cone":2,"Ice":3,"Lamp oil":1}},
  {"make":"Shade lamp","count":1,"at":"Workbench","stage":2,"needs":{"Long bone":1,"Sacking":2,"Bandage":2,"Lamp oil":1}},
  {"make":"Cave lamp","count":1,"at":"Workbench","stage":2,"needs":{"Dripstone":3,"Crystal":2,"Lamp oil":1}},
  {"make":"Hard Head","count":1,"at":"Workbench","stage":2,"needs":{"Root horn":1,"Moss wool":4,"Patch cloth":2}},
  {"make":"Thumb Skates","count":1,"at":"Workbench","stage":2,"needs":{"Ice":6,"Fur":4,"Summer gem":1}},
  {"make":"Parasol Hat","count":1,"at":"Workbench","stage":2,"needs":{"Striped skin":4,"Sacking":2,"Bandage":2}},
  {"make":"Good Pick Hand","count":1,"at":"Workbench","stage":2,"needs":{"Leather":2,"Dripstone":6,"Crystal":2}}
]
```

- **Long Meadow.** One Chestnut on 1 in 5 round trees felled at the foot. One Host roll per tree with the cutter's Luck. Never on partial cuts or placed timber. Keep the tree's ordinary drops. Turnip lantern and Patch cloth from Crowcoat, Root horn and Moss wool from Hill Ram. *Hard Head* pushes each small Mob 3 in dash direction once per dash, stopped by cover. No damage.
- **Whitewood.** Fir cone from felling a fir, Ice from the ground, Fur from Seven Coats, Summer gem from calming the Beetle, White hide and Claw from Nine Breaths. *Thumb Skates* give normal grip on ice and strips. **Bucket and Spade** from Sand Gulp doubles the normal Block yield of hand digging loose natural ground, never drops from objects or player-placed Blocks. Mark and check placement to prevent a place-and-dig loop.
- **Singing Dunes.** Bone from Tracks, Striped skin and Long bone from Kind Shade, Sacking from Camel, Bandage from Loose End. *Parasol Hat* prevents heat damage and halves maximum downward speed while holding up in a free fall. No effect on a dash or forced movement.
- **Caverns, when 2i supplies the materials.** Dripstone from Stone Beard or Nine Hundred Years, Crystal from Geode Crab, Leather from Scatter Stone. *Good Pick Hand* counts successful digs. On the tenth legal Block, one stroke finishes it. Never bypass power, reach or protection. Reset at ten or unequip. No new Mob work here. The Sunk City already has the Lamp and Lamplighter set.
- **Lights.** Each is a one-Spot grounded Lamp variant, Quiet, same stack as Lamp, radius 12. Same room light, warmth, spawning, waking and weapon checks. Breaking returns its own item. No added light on the player. Test each beside a room door and a bell pull, including after save and rejoin.
- **Wearing.** Use the existing Ticking drop for each of the four, never a second kind for the crafted copy. Until step 3 checks the Accessory slots, one copy in the bag activates the effect. Two never stack. Losing the last copy ends it. The Host checks the bag for digs, pushes and damage, the owner's PC for grip and fall speed.
- **Test** one short, exact and favourite-only ingredients, a full bag with space freed by spending, and two players taking the last shared ingredient. Check the whole result or no change. Remove and replace the lamp. Dig placed sand twice with Bucket and Spade. No gain.

## Numbers to check

[Balance](balance.md) compares base damage per second including the table's estimated trick share with the Class budget. These figures assume contact. They do not predict how often a player lands a blow.

| Weapon | Calculation | Budget |
|---|---|---|
| Conker | 19 × 2 × 1.10 = 41.8 | Steel 42 |
| Icicle | 9 × 4 × 1.15 = 41.4 | Steel 42 |
| Thigh Bone | 23 × 1.5 × 1.20 = 41.4 | Steel 42 |
| Snow Roller | 14 × 1 × 1.80 = 25.2 | Shot 25.2 |
| Camel Spit | 11 × 2.5 × 1.15 = 31.625 | Spark 31.5 |
| Cold Nose | 13 × 1 = 13 | Helper 12.6 |
| Long Sting | 15 × 2 = 30 | Flock hand 29.4 |

**Watch in play.** A perfect solo Icicle loop adds 16 per four hits, reaching 52 a second before lost reach. A Conker parked for all ten turns can add 190 while you use a second weapon. Measure both against a moving boss before raising damage. A 40-health Sand Gulp takes three 14 hits without its opening. Three Tracks take two hits each. Shade and Camel each start at 80. Loose End starts at 40 and can borrow 10 more. The caravan has no health. A blow is 26, the beak 52. The two Camel warnings must pass independently.

## Acceptance

- [ ] For every weapon try plain, on a thread, against cover, a moving boss with a linked part, and two players with separate equipment. Confirm the exact damage, timers and named edge tests above.
- [ ] Host and Guests at 150 ms round trip and 2% loss agree after a late join, fall, interrupted start, duplicate hit, disconnect and restart. No extra Light, loot, marks, lost stacks or orphaned targets.
- [ ] Open an older character and World, then save and reopen the new items, placed lights and recipe results. Append kinds only. Coordinate shared version numbers at merge.
- [ ] Recipe, finds and balance checks pass. Each slice passes Linux and Windows rules on GitHub and independent QA. Count new and affected older planted mistakes with none missed before merging.
- [ ] Pictures, sounds, controller feel and final tuning wait for Unity. The seven extra card tips are in the [Writer review](review-words-step-2.md). The thread moves above need their own short lines.
