# Ticket 2j. What the lands give

Part of #64, [step 2](step-2.md). Rules first, no Unity. The player can bring a find home, make a weapon or a light, and use it with a friend. The first Line lets you direct a Helper without calling a new one. Numbers for a first playtest.

**Needs** #49 and #54, the Whitewood (#85) and Dunes (#87) drops, their Item and Mob numbers, and the merged lands. Use the old IDs wherever a drop already exists. Only the Caverns slice waits for 2i. No new encounters here.

## One slice at a time

Suggested order after slice 0. Each slice includes its source, hand, Host, two Guests, late join and [tests](first-weapons.md#who-decides-what).

| Order | Work | Size and dependencies |
|---|---|---|
| 1 | Icicle | Small |
| 2 | Thigh Bone and taking a Mob along | Middle, waits for Tracks |
| 3 | Snow Roller | Middle, brings taking along if first. Use Still Coming's step |
| 4a, 4b | Cold Nose | Bite, hide and recall first. Then carry and fetch |
| 5 | Conker | Middle |
| 6a, 6b | Camel Spit | Camel drop, spit and slow first. Then false aim and Big Spark with Frost Gulp's ice strips |
| 7 | Long Sting | Last, across all Helpers |
| 8 | Finds | One slice per land, lights with their land |

**Slice 0, the thread moves.** A use says how fast its player moved and what their thread was on. The Host allows the speed only if it saw that player on a thread within the last 0.3 s, and never more than 22 a second for damage. Steel: 100% to 150%, rounded once. Shot: the player's speed is added to the shot's. Spark: the use runs along the thread at 22. Flock: a tap on your own Helper calls it at 18. Each weapon brings only what is its own. After slice 0 the slices can start in any order, except where one names another.

**Slice 0 checks (middle).** Extend `Use` with velocity and thread end. Use the Host's thread history at release, including exactly 0.3 s for Shot. Match the claimed end to the current or last released one. On mismatch or nonfinite velocity use the ordinary attack. Clamp the vector to length 22, no extra slack.

| Class | What to try in slice 0 |
|---|---|
| Steel | Live thread only. Multiply by 1 + speed / 44 and round halves up. The Host already accepts hits all round. Draw and aim the full circle in Unity |
| Shot | Add the clamped vector, then cap the resulting speed. Nine Skips uses `SkipStone.Fastest` (14 + 22 gives 28), Springbow 45 |
| Spark | Live thread with no aim or aim within 20° towards its end. Run the ordinary Pocket Candle and Low Note along it. Leave their Big Sparks, Porch Light and Ten Drops unchanged |
| Flock | Append `ThreadTo.Helper` (9), owner and Helper number. Connect Walking Kettle and Button Mice. Planted and hanging Helpers keep their own moves |

**Spark arrival.** Follow the end while tied. Candle hits an attached Mob or Boss Part directly. From a friend it leaps to the nearest visible enemy within 5, from a hook or other fixed end within 3. With none it goes out. Releasing in flight makes the last position a fixed end (Candle leaps within 3). If the original Mob, Boss Part or friend disappears before arrival, the light goes out even after release. Low Note strikes at full strength (26) within 1.5 of the end. Neither hurts a friend or hook. Camel Spit has its own rule in section 4.

**Helper tap.** Release within 0.18 s with a clear line. A longer hold does nothing and never supports a swing. Measure centre to centre, at most 6 on the player's PC. The Host allows `MobBehind` (4) more, accepting 10 and refusing 10.01. Ignore a Helper boiling, flying from a kick, sitting beside a Ghost or already returning from a tap. No further cooldown.

Recall straight to the owner's moving centre. Sweep the Helper's body for ordinary attack damage once per enemy, no bite effects or Light. Stop at owner or first cover and resume ordinary behaviour. A mouse keeps its load and errand. If the owner falls, stop there at once and apply the usual fall rules, including dropping the load for the owner.

**Settled while building slice 0 (Lead Programmer, 2026-12-25).**

- The second flame of the Pocket Candle runs along the thread too, and then it does not stick.
- A light on a thread bats no stone, kicks no Kettle and sets no stuck flame leaping.
- The player's PC alone checks the 20°.

### Rules shared by the seven

- Use the [weapon table](weapons-by-step.md#step-2) for timings, the ordinary buffer, interruption and Steel down-hit bounce. Blocks, seconds and speeds per second. Hand and distances use body centres unless specified. Aim at release for throws, otherwise after start. Sweep between steps against body boxes. Solid Blocks and shut doors stop first, Platforms support feet and balls. Resolve simultaneous uses in Host order, equally near targets by lower number. Timers exclude the end instant.
- The owner's PC moves its player and proposes direct hits. The Host checks use, time, reach, speed, cover, target and repeats. It owns all effects, Helpers and parked attacks. Direct means swings, baton, Line, held and thrown Conker, throws and shots including Nine Skips, Bone, fresh Roller, Pocket Candle and Big Spark. Earn 1 Light on the first damaging hit per use except Big Spark. No Light or direct hit from a restart, wound nut, Helper, fire, splinter, carry or mark.
- One hit per enemy per use unless specified. A boss and linked parts share a target, separate bodies count separately. Use one hit counter rule for all three. Key by player, weapon and body for Icicle and Spit, forgotten with the Mob. Bone counts small hits across bodies per thrower. No timeout or reset on changing weapon. Apply damage before effects. A replacement body inherits nothing.
- **Small** means ordinary `Mob.IsSmall` (width and height each ≤ 2, including Trundler and Still Coming). Exclude bosses, mini bosses and parts. To move one also require `HoldsThread`, `WorldHost.CanBeHeld`, alive, free of Stuck, wall, strike, spin, rebuilding and another carry.

**Taking a Mob along** is one rule for all three, built with the first of them: who takes it, since when, until when. One at a time for each Mob; the first in the Host's order wins. While taken it does not attack or choose its own way. It counts as a stop, so the 3 s protection begins when it is let go. A thread's pull, a blocked way, its defeat, or its taker's fall or leaving ends it.

Only Fetch, Roller passengers and Nose carry through hold ask `MobStops.MayStop`. Record the actual end even on early release, then `MobStops.Free` = 3 s. Hits alone never release. While taken along a Mob cannot become Stuck or be hung on a wall: a hit on the way still does its damage. Slowed, Misled and Hard Head never spend a stop.

- **Fall.** Cancel hand, Bone flights, Line marks, Cold Nose, hit counts and carries. Other free shots finish. Timed effects expire normally. While down gain no counts or carries. Balls roll or rest without passengers and take none while their maker is down. Remove even a wound Conker. **Leave, restart or close.** Clear that player's combat state including surfaces, free cargo in place. Save only Items and placed objects.
- **Messages.** Send owner, use, target, anchor, start, expiry and motion to Guests, including late joins. Include counters, regrowth, splinters, carriers, balls, wound nuts, marks and surfaces. Never replay a hit. One protocol version per slice, coordinated at merge. Append Item, object and recipe numbers only.
- **Sources.** Umbrella Bat → Icicle, last of Nobody's Tracks → Thigh Bone, Still Coming → Snow Roller, Pantomime Camel → Camel Spit. Chiming, 1 in 25, guaranteed by 50 per eligible player. Only the [existing defeat roll](finds.md) changes misses. Picking up, crafting and equipping never roll. Crafted weapons are Ticking. Use ordinary weapon stacks and bags.

### 1. Icicle

Steel. Hit for 9 in a forward half-disc (±90° from aim), full disc on a thread. Clip both at cover. Reach 1.6, stump 0.9. Every fourth damaging hit resets the count. Even a stump breaks again and restarts regrowth. Plant one splinter for 4 s on a survivor, oldest out above three across players.

| At break | Regrow |
|---|---|
| Grounded on `BlockKind.Ice`, `ClearIce`, `Snow` or live strip, even with Skates | 1 s |
| Airborne or other support | 2 s |

Use the support nearest the middle of the feet, left on a tie. The next damaging direct hit spends the oldest live splinter even on a killing blow, before planting. Apply Steel, Open and weak spots to base damage only, then add a flat 16 for its maker or 24 for a friend to the striker's hit. Bosses too. **Test** four plain hits leave 4 of 40. Two friends strike together, one bonus. At 4 s none. Compare a second break at 1 s on stone and snow.

### 2. Thigh Bone

Steel. Fly at 16 from hand, radius 0.25. Turn at 9 or cover. Return at 16 towards the moving hand, catch within 0.25. Vanish at return cover, owner loss or 2 s total. Keep the Item and allow overlapping throws. On a thread first sweep a visible disc of radius 1.5 at release. Sample Steel then. One 23 per enemy across sweep and both legs.

**Fetch.** Every third damaging small hit spends the count, even in the sweep. Resolve simultaneous contacts nearest hand first. Only an eligible walker or hopper (`Walks` or `Hop != null`) catches it and ends the throw. Otherwise fly on. Run at 8 by `MobWalking.Way` for up to 2 s to within 1 of the thrower. Only delivery calls `OpenDoors.TryOpen` with a custom duration. Open for 1.5 s, by the same door as the Doorknocker's: not within 5 s of the last opening, and then the bone is only laid down. Never extend an existing opening. **Test** two small hits, boss, third small in the sweep. No flight after a catch. Dig a gap. Compare delivery 4.99 and 5 s after a knock opened it.

### 3. Snow Roller

Shot. Start at the feet, diameter 0.5, speed 8 horizontally towards aim (vertical uses facing). On a thread add signed horizontal velocity under slice 0, range −30 to +30. The sign sets direction, positive right. Zero rests immediately. In air drop straight at 8 without damage to support at most 1 below, else dissolve. Each run starts with 24 across on `BlockKind.Snow` alone, otherwise 16, using Icicle's support choice.

Every complete 2 across grow by 0.125 and add 2 to 14, caps 1.5 and 30. At each boundary check fit, grow, hit, then stop if out of distance. No step up. Drop at most 1. At a wall, deeper gap or failed fit rest at last support with last fitting size. One hit per enemy per run. At full size take eligible survivors at the leading edge until blocked, run ends or 2 s pass. Release on fall as above.

**Roll again.** Rest as a one-way step for 5 s. Lost support dissolves it. First direct hit sends it away at 8 (tie uses facing), retaining size and damage. Start a new budget on that surface, fresh hit list and growth distance, fresh 5 s at next rest. Restart contact gives no Light, hit count or knock. Maker owns damage and a friend helps. Three balls per maker, fourth removes oldest and frees riders. **Test** 15.99 gives 28, exactly 16 gives 30 then drops riders on stone. Restart twice together, only one run. On snow drop riders mid-roll by falling.

### 4. Camel Spit

This slice brings two lasting effects for Mobs, Slowed and Misled, beside Burning and Stuck, each with its end time in the Mob's message. The puddle is an ice strip with its own duration and a player as its maker; it does not count towards a Frost Gulp's three.

**First slice.** Spark. Radius 0.2 against both cover and bodies, launch at 15 along aim, acceleration 10 down. Stop at first hit or 0.6 s, deal 11. Slowed for 2 s, refresh only. Multiply voluntary walk, flight, climb and hop travel speed by ⅔, with thread hold ⅓. Leave attacks, hop timing and forced motion alone. Bosses take damage only. After 20 s idle in hand spit once at nearest standing friend, picture only. Reset on use.

**Second slice.** Every third ordinary hit spends the count. Misled fixes every new attack's aim for 2 s at the striker's centre at impact, whoever the intended player is. Every Mob mind uses this point. Keep range, timing and warnings already given. Earliest repeat 8 s from application across players.

**Big Spark.** Start 0.30, active 0.10, rest 0.60. Charge `BigSpark.Price` once at release (3 Light, minimum 2 after discounts). Hit each visible centre within 5 and ±30° of aim once for 55, no slow or count. From the central ray's end clipped at cover look down ≤ 3 to first support. Centre a 3-wide Frost Gulp strip there for 4 s, trim at gaps and walls. No support, no strip.

**Thread.** Travel at 22. At the end ordinary spit hits an attached enemy or launches along the thread. Big Spark always casts its cone there. Severing cancels either in transit without effect or refund. **Test** friends alternate at 7.99 and 8 s, cover half the cone, cut a discounted cast. No duplicate charge.

### 5. Cold Nose

**First slice.** Flock, one key, one body. Use the Button Mice baton. No boiling, kicking, gifts or biting off materials.

| Body | Width × height | Run / jump | Sight / leash | StuckAfter / LeftAlone | TrotsBehind / StandsWithin | OrderFar / Guards / OrderLasts |
|---|---|---|---|---|---|---|
| Cold Nose | 0.8 × 0.8 | 9 / 4 | 12 / 15 | 1 / 3 | 1.5 / 2.5 | 10 / 4 / 10 |

| Attack | Start / hit / rest | Reach | Damage |
|---|---|---|---|
| Baton | 0 / 0.10 / 0.23 | 1.4 | 10 |
| Bite | 0.20 / 0.10 / 0.70 | 1 | 13 |

Follow orders, else nearest visible enemy within sight of owner. After owner stays within 0.5 of the starting point for 2 s without jumping, hide in place when free of orders, cargo, attack and recall. Wait for a target in reach. Only the nose shows. Mobs already ignore Helpers. Bite within reach for 26 once. Owner jumping or moving beyond 0.5, a new order, recall or bite ends hiding and resets the wait. Use slice 0 recall, release cargo first. Sweep the 0.8 square (half-width 0.4), deal 13 once per enemy, no carry. Never carry a boss.

**Second slice.** A bite leaving an eligible Mob strictly below ¼ health takes it home at 9 for up to 2 s. Keep both bodies clear of cover. Within 1 of owner hold in place for 2 s even if owner moves. No biting during carry or hold.

Without enemy or order, fetch one loose stack by Button Mice ownership, route, full bag and retry rules within 12 of owner. Also allow a shaft mouth within 12 across at the owner's foot level, stack ≤ 20 below. The mouth needs its lip on the owner's side, so a stack in the far column of a deep pit two wide may stay where it is. Walk to lip, climb straight down and back at 9 in a clear column one Block wide. Suspend leash and stuck timer on that climb. If blocked, drop there for owner alone and resume following. Never pass through rock. Finish a fetch before hiding. An order given while its mouth is still empty is obeyed at once, also on the way down (it climbs out and goes); once it carries the stack, it brings that home first and then obeys. Replacement, recall or fall drops the stack for owner alone, departure for everyone. Replacement or fall removes Cold Nose. **Test** 10 of 40 stays free, 9 can travel. Try 20 deep and 21, a sealed return and disconnect with full bag.

### 6. Conker

Steel. One nut per player, radius 0.25. Held, start at aim after 0.1 s and sweep clockwise continuously around the hand at radius 2.5, one revolution per 0.5 s. This replaces the table's active and rest windows while held. One visible hit for 19 per enemy per turn. Check the line from pivot to contact throughout both held and wound turns. Sample Steel at each turn start and again on release.

**Throw.** Release even before the first turn launches it at 14 for 8, one hit per enemy, stop at cover. Lock the hand for 1 s from release even on early impact, unless it winds. Switching while held cancels. The Tether stays separate.

**Wind.** The Host works out the winding from the use. The player's PC only shows its guess until the Host answers. Sweep the string from release to nut within 0.25 of these centres, including time zero, never through cover.

| Only these ObjectKinds | Pivot |
|---|---|
| Hook, LampPost | Centre of top Spot |
| Tree, Fir, Palm, AppleTree | Each standing trunk row at half height of that row, halfway across the object's width |

First in time, then nearest release, then leftmost, then lowest. Start at the angle from pivot to nut (aim if coincident). Free the hand for other weapons. Ten turns there in 5 s, base 19, no further winding or Light. End if the anchored row goes. **Test** pass two posts, join late, remove first. Cut above the pivot then through it. At most ten wound hits on a boss.

### 7. Long Sting

First [Line](gear-and-growing.md#lines-whips-that-mark). Replaces baton, no key or summon. Repeat while held. Start 0.12, sweep 0.10, rest 0.28. Cast 121 rays of length 6 at equal time intervals including endpoints. Rightward or vertical aim starts 60° anticlockwise of aim, then 1° clockwise per ray. Mirror for left. Clip at cover. Order first contacts by ray then entry distance. Hit each enemy once for 15, 11, 8, then 5 thereafter. On a thread to a Mob with no aim centre the arc on it. Helper taps still recall.

**Mark.** At sweep end mark the last surviving enemy touched at absolute distance 5 to 6, ordered by last tip ray then distance. Even an earlier haft hit allows this. A ray ending at 3.5 cannot mark. Bosses qualify. Keep one mark per owner and Line for 4 s, refresh or move it on another tip hit. Each owner keeps two distinct Lines per target, newest replaces oldest. Two friends can mark the same target independently.

- The bonus applies to walking Helpers, box, bells and Little Uncle alike. Add the owner's percentages only (15% here, cap 25%), round halves up once, then apply Open and ordinary target multipliers. Each Helper follows its newest applicable mark or explicit order. Cancel the displaced instruction. Expiry resumes ordinary targeting, never an old order. Other live marks retain their damage bonus.
- On defeat transfer once to nearest visible living ordinary Mob within 4 centre to centre, no bosses. Keep expiry and priority. With no candidate the mark ends. **Test** 20 becomes 23, with another +10% becomes 25. Open raises 25 to 31. Third Line evicts oldest. A defeat at 3.9 leaves 0.1 s. Order after a mark, then try the reverse.

## 8. Make and use the finds

Add each [recipe](../../tools/recipes.json) with its Item. Update the materials sheet in the same slice, using each ingredient's Item stage and source below.

```json
[
  {"make":"Conker","count":1,"at":"Workbench","stage":2,"needs":{"Chestnut":1,"Brass bar":6,"Thread wax":1}},
  {"make":"Cold Nose","count":1,"at":"Workbench","stage":2,"needs":{"White hide":10,"Claw":2}},
  {"make":"Long Sting","count":1,"at":"Workbench","stage":2,"needs":{"Bone":8,"Striped skin":4}},
  {"make":"Turnip lamp","count":1,"at":"Workbench","stage":1,"needs":{"Turnip lantern":1,"Timber":2,"Lamp oil":1}},
  {"make":"Cone lamp","count":1,"at":"Workbench","stage":2,"needs":{"Fir cone":2,"Ice":3,"Lamp oil":1}},
  {"make":"Shade lamp","count":1,"at":"Workbench","stage":2,"needs":{"Long bone":1,"Sacking":2,"Bandage":2,"Lamp oil":1}},
  {"make":"Cave lamp","count":1,"at":"Workbench","stage":2,"needs":{"Dripstone":3,"Crystal":2,"Lamp oil":1}},
  {"make":"Hard Head","count":1,"at":"Workbench","stage":1,"needs":{"Root horn":1,"Moss wool":4,"Patch cloth":2}},
  {"make":"Thumb Skates","count":1,"at":"Workbench","stage":2,"needs":{"Ice":6,"Fur":4,"Summer gem":1}},
  {"make":"Parasol Hat","count":1,"at":"Workbench","stage":2,"needs":{"Striped skin":4,"Sacking":2,"Bandage":2}},
  {"make":"Good Pick Hand","count":1,"at":"Workbench","stage":2,"needs":{"Leather":2,"Dripstone":6,"Crystal":2}}
]
```

- **Long Meadow.** Hard Head and Turnip lamp are stage 1. For Conker, roll one Chestnut (stage 1) on 1 in 5 round trees (`Tree`) felled at the foot, Host once with cutter's Luck alongside ordinary drops. No partial cuts or placed timber. Turnip lantern and Patch cloth from Crowcoat, Root horn and Moss wool from Hill Ram.
- **Whitewood.** Fir cone from felling a fir, Ice from ground, Fur from Seven Coats, Summer gem from calming the Beetle, White hide and Claw from Nine Breaths. With *Thumb Skates* report ordinary grip (`Slippery.IsUnder` false) on Ice, ClearIce and strips. Wait for Frost Gulp's strip query, extend to ClearIce. Test the flag here, stopping distance in Unity.
- **Singing Dunes.** Bone from Tracks, Striped skin and Long bone from Kind Shade, Sacking from Camel, Bandage from Loose End. *Bucket and Spade* from Sand Gulp doubles only `Item.Dug` in `BlockHost.DropsOf` on hand digs of `Ground.Loose` with `!dug.IsPlaced && !IsLent(spot)`. Fallen natural sand counts. No extra object drops. Dig and replace twice without gain.
- **Caverns after 2i.** Dripstone from Stone Beard or Nine Hundred Years, Crystal from Geode Crab, Leather from Scatter Stone. *Good Pick Hand* counts successful Host Block digs per player. Charge zero to `guest.Digging` on the tenth. Still check rate, power, reach, unchanged Block and protection. Refusal keeps the count. Reset on ten, losing the last bag copy or reconnecting. Keep through tool changes. Sunk City already has Lamp and Lamplighter.

**Wearing.** Reuse the four Ticking drops for crafted copies. Until step 3 use bag presence for these and Bucket and Spade. Favourites count, Owed does not. Never stack. Host checks digs and pushes, owner's PC checks grip and fall speed. Add rule tests for the following inputs now, connect movement in Unity later.

| Effect | Rule |
|---|---|
| Hard Head | Send dash number, start time, centre and facing. Host requires fresh number, standing player with item, ordinary Use time and place checks, ≥ 0.35 s between starts. Reconstruct horizontal sweep of the player's 0.8 square at 22 for 0.16 s, stop at cover. Skip warnings as Wall Jelly does. Push each eligible small Mob touched once per dash, 3 horizontally that way over `MobPush.Lasts` (0.2 s), clip to cover. No damage. Share `WallJelly.PushEvery` (2 s per Mob) |
| Parasol Hat | Holding up during free fall halves maximum downward speed (20 to 10). Exclude dash and forced movement. The part about heat waits for the ticket that brings heat. Until then the hat only slows the fall. Then prevent heat damage. |

**Lights.** Each grounded one-Spot variant is Quiet, Lamp stack, radius 12, `ObjectType.Head = PondHead.Shining`. Same warmth, spawning, waking and weapon checks as Lamp. No light on the player. Break for its own Item. Place, save, rejoin, break and replace. Test as room light beside a door once #90 lands and beside a Bell Pull once #80 supplies it.

**Craft tests.** Try one ingredient short, exact and favourite-only, a full bag with space freed by spending and two players taking the last shared ingredient. Whole result or no change.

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
- [ ] Pictures, sounds, controller feel and final tuning wait for Unity. The seven extra card tips are in the [Writer review](review-words-step-2.md). The thread moves have their lines, `.thread`, in [the words](words-step-2.md#the-seven-weapons).
