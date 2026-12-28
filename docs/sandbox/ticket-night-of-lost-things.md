# 2R · The Night of Lost Things

You do not fight the night; you reunite it. Gloves, hats, odd keys, boots and umbrellas wander onto the grass from both sides of a lost-property stall, each looking the wrong way. Bring mates together with your thread or a gentle knock to earn Claim tickets; leave a boot or an umbrella apart for thirty seconds and it turns cross until you calm it down.

Written 2026-12-28 by the Game Designer (AI) for [step 2](step-2.md), row `2R`, from `origin/next-playtest` (`b378e887`). **Rules only, no Unity, tests first.** Nothing here has been built or played in Unity. **Decided here** marks small rules or numbers filled in where the existing sheets left room; none contradict [design.md](../design.md) or [decisions.md](../decisions.md).

**Sources (and which wins):** [events-and-places.md](events-and-places.md#the-night-of-lost-things--in-the-smallest-version), [night-stall.md](night-stall.md), [mob-numbers.md](mob-numbers.md#step-2-the-night-of-lost-things), [world.md](world.md#the-moon-dial), [step-2.md](step-2.md), [step-3.md](step-3.md) (Q2, Q6), [ticket-boot.md](ticket-boot.md) (§5–§6), [ticket-postman.md](ticket-postman.md) (§6), [words-step-2.md](words-step-2.md#the-night-of-lost-things-on-the-plain-bar), [screens-two.md](screens-two.md#the-plain-event-bar-the-night-of-lost-things-step-2). Where those sheets left a gap, this ticket wins.

**Four later tickets wait on this one:** [2S](ticket-boot.md) (Cross Boot drop & stall purchase), [2T](ticket-postman.md) slice 6 (Lost Postman in the Night), plus Step 3's **3T** (Hem arrives after the first Night, [decision 75](../decisions.md)), **3M** (Dot's *Lost and found* quest offered on the Bright before a Night, Q6), and **3E** (full Event bar & *Returned Post* at the stall).

## What is there already

Checked on `origin/next-playtest` (`b378e887`):

| For | Start with | Watch for |
|---|---|---|
| Day, Bright, Dim, beds | `WorldClock` (`BrightLasts = 900`, `DimLasts = 540`, `DayLasts = 1440`, `Speed(players, lying, eventOrBoss)`) | Pass `eventOrBoss = true` from the 60 s warning through dawn so beds cannot skip or rush the Night |
| Old Hush beaten | `WorldBosses.WasBeaten(Hush.Number)` and `BeatenOn(Hush.Number)` | Needs to know whether Old Hush fell in Bright or Dim so the 2nd Dim after the win is exact; see §1 |
| Stall plot | `WorldMaker.StallPlotIn(part, recipe.FlatRow)` (30 wide × 15 tall: floor row `190`, air `191..204`) | Must also accept an injected `Area?` from outside for tests and Worlds without a `Plan`. Step-1 Worlds with no plot never start a Night |
| Plot protection | `BlockHost` (`isProtected`), `WorldObjects.IsProtected`, `WallPlacing` / `WallDigging`, `ObjectHost` | Protect the entire `30 × 15` plot (`X..X+29`, `floorRow..floorRow+14`) only while the Night is open, never during the 60 s warning |
| Threads on targets | `WorldHost.Threads.cs`, `ThreadHand.cs`, `ThreadAim.cs`, `ThreadEnd.cs` | Calm twins are not Mobs; add a dedicated `ThreadTo` kind so holding carries and tapping pulls without Mob fight cooldowns |
| Cross twins & drops | `MobsThere`, `Mob`, `TakingPart.Of`, `Loot.Roll`, `BadLuck`, `Odds`, `WorldHost.Takes` | Beating a cross twin **calms** it instead of removing the pair; never pay ordinary `MobBeaten` coins or remove the twin |
| Rare-night odds | `Odds.OfSpecial(Rarity)` | Add `rareNight` option (shared with `2S` §5 and `2T` §6: doubles `A` and halves `SureAt`, so Chiming is `2 in 25`, certain at `25th`) |
| Shop counter checks | `WorldHost.Shop.cs` (`CounterReach = 3`, `LeaveCounter = 5`) | Stall uses Claim tickets (Item in bag), not coins, and has no Resident; keep its purchase path separate from Crumb's coin shop |
| World & character saves | `SaveFile.cs` (Version 15), `SavedWorld` in `Saved.cs`, `PackedBag` | Append a World night section at the next `SaveFile.Version`; Claim tickets save inside ordinary `Bag` / `Owed` stacks |

## Numbers (given out by the Producer, 2026-12-28)

Reserved in [numbers.md](../agents/numbers.md). Each slice that changes a message or a file takes the **next free version when it merges**; ask the Producer then.

| Kind | File | Needed | Number | Purpose |
|---|---|---|---|---|
| `ItemKind` | `Item.cs` | 1 | `153` (`ClaimTicket`) | Stackable event currency (max stack 999, stage 3, `ItemGroup.Material`, `Rarity.Ticking`). *(`OtherBoot` is already reserved at `146` for `2S`.)* |
| `MobKind` | `Mob.cs` | 2 | `45` (`CrossBoot`), `46` (`CrossUmbrella`) | The two cross-twin Mob kinds |
| `ThreadTo` | `ThreadEnd.cs` | 1 | `10` (`LostThing`) | Holding (carry) or tapping (pull) a calm twin by its twin id |
| `Refusal` | `Refusal.cs` | 2 | `27` (`StallProtected`), `28` (`TooFewTickets`) | Digging or building inside the plot while the Night runs (`refuse.protected.stall`); too few Claim tickets at the stall |
| Request (`MessageKind`) | `Messages.cs` | 1 | `202` (`BuyStall`) | Buy one stocked item at the stall counter with Claim tickets |
| Host message (`MessageKind`) | `Messages.cs` | 2 | `151` (`NightState`), `152` (`NightNotice`) | `NightState`: full/delta Night & calm-twin state (plus cross-twin pair/stitch map). `NightNotice`: warning, blocked reason, first cross, dawn end |
| `Messages.Version` | `Messages.cs` | +1 at each merge that changes a message | next free then (`57` to `59` are taken) | Wire format bump |
| `SaveFile.Version` | `SaveFile.cs` | +1 at each merge that changes the file | `16` (`NightVersion`) for 2R-1 | Appends World Night schedule & mid-Night snapshot to `SavedWorld` |
| `Saves.KnownKinds` | `Saves.cs` | 0 | Stays `5` | Shared across active branches until next game with players |
| `ObjectKind` / `MobAct` / `MobEnd` / `HurtOf` | — | 0 | — | Stall is not a `WorldObject` ([night-stall.md](night-stall.md)); cross twins reuse existing Mob acts and `HurtOf.Mob` |

*(Note for when `2R` lands: in `tools/recipes.json`, `Claim ticket` currently has `"step": 4`; update it to `"step": 2`, as `2T` did for `Stamp`.)*

---

## 1. When it starts, how the plot is checked, and how it ends

### Schedule and Bright roll

1. **Prerequisite:** Old Hush (`Hush.Number`) has been beaten in this World (`WorldBosses.WasBeaten(Hush.Number)`), and the World has a stall plot (from its `Plan` or injected for tests). No World without a plot ever starts a Night.
2. **Guaranteed first Night (decided here):** counts Dims that **begin** after Old Hush's first win. The 1st Dim that begins after the win is quiet; the **2nd Dim** that begins after the win is the guaranteed first Night of Lost Things.
   - If Old Hush first falls during Bright of `Day d`: Dim of `Day d` is the 1st Dim after, so the guaranteed first Night is scheduled for `Day d + 1`.
   - If Old Hush first falls during Dim of `Day d`: Dim of `Day d + 1` is the 1st Dim after, so the guaranteed first Night is scheduled for `Day d + 2`.
   - Store `FirstNightDay` (or `Pending = true` once reached) so reloading cannot lose or shift the guaranteed first Night.
3. **Later Nights:** after the first Night has opened once, at the start of every eligible Bright (`Day >= LastNightDay + 3`, enforcing the **at most once in three days** rule of [events-and-places.md](events-and-places.md#rules-for-all-of-them)), the Host draws once with its seeded `Chance`: **1 in 6** ([world.md](world.md#the-moon-dial), step-2 average before the moon dial).
   - **Saved at Bright (decision 75, Q6):** the draw happens once at Bright start and is saved as `TonightRolledDay` + `TonightHasNight`. Reloading mid-Bright never re-rolls, and Step 3's `3M` (Dot's *Lost and found* quest) can read `WillRunTonight` at Bright directly.
   - If `NightPending` is true (a promised or rolled Night was held because of a blocked plot or active boss fight), tonight is automatically scheduled without re-rolling.
4. **Boss-fight exclusion (decided here):** if any boss has `BossPhase.Fighting` at the 60 s warning (`IntoDay >= BrightLasts - 60`), skip the warning; if any boss is still fighting when Dim begins, do not open — set `NightPending = true` so the Night waits for the next eligible Dim. Never start a Night while a boss fights, and never cancel an already-open Night if a player wakes a boss elsewhere during it (the Night finishes at dawn as usual).
5. **Beds and offline time:** the clock advances only while somebody plays. From the 60 s warning until dawn, `WorldClock.Speed(..., eventOrBoss: true)` keeps clock speed at `1×` (**decided here**) so lying in beds cannot skip the warning or shorten the Night.

### Two checks on the plot (`night-stall.md`)

Plot rectangle: columns `X..X+29`, floor row `floorRow` (`190` in 800 × 240), air rows `floorRow+1..floorRow+14` (`30 × 14`). Stall rectangle inside it: columns `X+12..X+17`, rows `floorRow+1..floorRow+6`.

Check in this exact order and return the **first** failure:

| Order | Failure | Condition | Words key |
|---|---|---|---|
| 1 | `WaitFloor` | Any of the 30 floor cells `(X..X+29, floorRow)` is missing, loose (`!Block.HoldsThread`) or not `BlockShape.Full` | `night.wait_floor` |
| 2 | `WaitAir` | Any of the `30 × 14` air cells `(X..X+29, floorRow+1..floorRow+14)` contains a non-empty Block or any standing `WorldObject` (planted lamps and boxes included) | `night.wait_air` |
| 3 | `WaitBuilt` | Any Spot outside the plot with a player placement (`Block.IsPlaced`, a built back wall `WallType.Of(wall).IsBuilt`, or a player-placed `WorldObject` — i.e., `!IsOfTheWorld`) has shortest Spot-centre Euclidean distance `<= 10.0` to any Spot of the stall rectangle `(X+12..X+17, floorRow+1..floorRow+6)` | `night.wait_built` |

- Natural trees, pots and World-maker finds outside the plot are **not** player placements. Distance to a Base does not matter (`night-stall.md`).
- **Look 1 (at `BrightLasts - 60` s, 60 s before Dim):**
  - If clear: move to phase `Warning` and broadcast `NightNotice(Warning)` (clock face shows umbrella; clients show warning). Players may still dig and build in the plot.
  - If blocked: broadcast `NightNotice(BlockedAtWarning, reason)` so players have 60 s to mend it.
- **Look 2 (at Dim start, `IsDim` becomes true):** only this look decides.
  - If clear (and no boss fights): **open the Night!** Move to phase `Open`, reserve columns `X..X+29`, rows `floorRow..floorRow+14`, record `LastNightDay = clock.Day`, clear `NightPending`, set `PeakPlayers = Clamp(standingAndConnectedPlayers, 1, 4)`, spawn Pair 1 immediately at slot `A`, and broadcast `NightState` + `NightNotice(Opened)`.
  - If blocked: broadcast `NightNotice(BlockedAtDim, reason)`, leave all builds untouched, set `NightPending = true`, and stay `None` until the next eligible Dim. No hidden pair timer or tickets while waiting.

### Plot protection and dawn

- **While `Phase == Open`:** any `Dig`, `Place`, `PlaceWall`, `BreakWall`, or object placement/take targeting any Spot in `(X..X+29, floorRow..floorRow+14)` is refused with `Refusal.StallProtected` (`refuse.protected.stall`), leaving bag and World unchanged. One column outside (`X - 1` or `X + 30`) works normally.
- **At dawn (`!clock.IsDim` after `Phase == Open`):**
  - Stop arrivals, remove all live calm and cross twins without touching any Blocks or paying any drops, close the stall and free the plot reservation immediately.
  - Set `FirstNightDone = true` (seam for `3T` Hem).
  - Keep all earned Claim tickets intact.
  - Broadcast `NightState(None)` + `NightNotice(Dawn, pairsScored)` so clients show `night.dawn` / `night.dawn.one` / `night.dawn.none` for 5 s.
  - **In step 2, Lost Property does not spawn** (waits for `4a`).

---

## 2. Twin spawning, five slots, wandering and cap

Follow [night-stall.md](night-stall.md#one-plot-five-pairs) exactly:

- **Five arrival slot pairs** (relative to plot left `X`, rows `floorRow+1..floorRow+2`, each footprint `2 × 2`):
  - `A`: `8–9` and `20–21` (12 apart)
  - `B`: `6–7` and `22–23` (16 apart)
  - `C`: `4–5` and `24–25` (20 apart)
  - `D`: `2–3` and `26–27` (24 apart)
  - `E`: `0–1` and `28–29` (28 apart)
  - Columns `10–11` and `18–19` are never spawn slots so a carried twin can wait beside the counter (`12–17`).
- **Slot selection:** try `A` at opening, then `B, C, D, E, A` in order. Test both `2 × 2` footprints together against all connected standing players and all live twins (calm, calmed, or cross). If either overlaps, try the next letter. Advance the cycle from the letter **actually used**.
- **Spawning:** both mates spawn on the floor (`y = floorRow + 1 + height / 2`), horizontally centred in their 2-column span (`X + col + 1.0`), facing inward (left mate faces right `+1`, right mate faces left `-1`).
- **Five kinds & mix (decided here):** `Glove`, `Hat`, `OddKey`, `Boot`, `Umbrella`. Pick each pair's kind uniformly from the Host's seeded `Chance`, rejecting a third consecutive identical kind; if the first two pairs of a Night are neither `Boot` nor `Umbrella`, draw the third pair from `{Boot, Umbrella}` so players meet the cross mechanic every Night.
- **Visible stitching mark (`night-stall.md`):** assign each live pair an unused stitching pattern `0..4` (5 distinct patterns for the 5 max live pairs). Both mates share the pattern and keep it if one turns cross, so two pairs of the same kind (e.g., two Boot pairs) are always distinguishable without relying on colour alone.
- **Cap & held arrival:** at most **5 unresolved pairs** live at once (including cross and resting twins). If 5 are live or no letter fits, hold **at most 1** arrival (never burst two at once, never spawn one twin alone, never spawn outside the plot). As soon as space opens and a letter fits, spawn that held pair and start the next interval from **actual arrival time**.
- **Party scaling (`PeakPlayers`):** update `PeakPlayers = max(PeakPlayers, clamp(connectedPlayers, 1, 4))` whenever someone joins during the Night; it never falls if someone leaves.

| `PeakPlayers` | Goal (pairs) | Interval before goal's last pair | Goal's last pair arrives at | Interval after |
|---|---|---|---|---|
| 1 | 20 | 15 s | 4:45 | 10 s |
| 2 | 30 | 10 s | 4:50 | 10 s |
| 3 | 40 | 7.5 s | 4:53 | 7.5 s |
| 4 | 50 | 6 s | 4:54 | 6 s |

*(Note: "before goal's last pair" means `PairsSpawned < Goal`; once `PairsSpawned >= Goal`, use the right-hand interval so extra pairs keep arriving until dawn and `night.pairs_all` can climb.)*

### Calm twin movement (`mob-numbers.md`, decided here where missing)

All calm twins have body size `0.9 × 0.9` (**decided here**) and stay strictly inside `X + 0.45 .. X + 29.55` on the floor (`y = floorRow + 1.45`, except calm Umbrella which floats at `y = floorRow + 2.5`, **decided here**). At either plot edge they reverse direction inward.

| Kind | Calm behaviour | Special quirk | Can turn cross? |
|---|---|---|---|
| **Glove** | Walks at `3` Blocks/s | Touching a standing player slows that player by 1/3 for `1 s` (refreshes on contact; no damage; ignored by Ghosts and by the player currently carrying it — **decided here**) | No |
| **Hat** | Walks at `2` Blocks/s (**decided here**) | When any standing player comes within `3` Blocks, hops away from the nearest player at `6` Blocks/s (clamped to plot edges) | No |
| **Odd key** | Rolls at `4` Blocks/s (**decided here**, up to `7` if pushed/sloped) | Attaches automatically to a free player thread that touches it, or when aimed directly (`mob-numbers.md`) | No |
| **Boot** | Walks/hops at `3` Blocks/s (**decided here**) | Turns into **Cross Boot** after `30 s` unresolved | Yes |
| **Umbrella** | Floats at `3` Blocks/s at `1.5` above floor (**decided here**) | Turns into **Cross Umbrella** after `30 s` unresolved | Yes |

---

## 3. Moving twins, pairing and Claim tickets

### Moving a calm twin

1. **Player blow (`mob-numbers.md`, `ticket-boot.md` §1 & §3):**
   - Calm twins cannot take damage, give **0 Light**, spend no Icicle splinter, and never start or extend a `TakingPart` entry.
   - Any accepted player weapon hit (or `OtherBoot` falling sole) on a calm twin shoves it **3 Blocks** horizontally away from the attacker's middle (attacker's facing on exact tie), clamped to `X + 0.45 .. X + 29.55`, over `0.2 s` (**decided here**, same pace as `MobPush.Lasts`, swept for mate contact along the shove).
   - Sets `LastMovedBy = player` and `MovedUntil = clock + 3.0`, and clears any `WaitingUntil` (a shove wakes a waiting twin).
   - A blow that **calms a cross twin** does **not** also shove it 3 Blocks as a calm twin (`ticket-boot.md` §1).
2. **Thread carry and pull (`ThreadTo.LostThing` — decided here):**
   - Holding Tether on a calm twin within `threadTuning.Reach + MobBehind` attaches the player's thread (`ThreadEnd.OnLostThing(twinId)`). Only one player may hold a given twin at a time; a second player's hold on an already-held twin gets `Refusal.NotYet` (**decided here**).
   - While held, the twin follows the holder smoothly inside `X..X+29` (clamped at plot edges, tethered within `reach = 6`, moving at up to `12` Blocks/s toward the holder's hand; **decided here**). If the holder moves farther than `reach * breakStretch` (`9` Blocks) from the plot edge, falls, leaves, or lets go, the hold ends.
   - Tapping Tether on a calm twin pulls it straight toward the tapper at `18` Blocks/s for up to `0.5 s` (stopping within `1.2` Blocks or at the plot edges, swept for mate contact).
   - **Waiting after carry/pull (`night-stall.md`):** the moment a carry or pull ends (including on holder fall/leave), the twin stands still and looks round for **`8 s`** (`WaitingUntil = clock + 8.0`, `LastMovedBy = holder`). While waiting it counts as moved by `holder`. **When the 8 s end, it walks on and stops counting at once — no 3 s are added** (`night-stall.md`).
   - A twin held by a player counts as actively moved by that player (`ActiveMover = holder`).

### Pairing and scoring (`night-stall.md`)

- **Who can pair:** only two twins with the same `PairId`, and only when **both are calm** (a calmed twin resting for 2 s counts as calm; a cross twin cannot pair until calmed — **decided here**).
- **Brought by a player:** at least one of the two mates is currently held, waiting (`clock < WaitingUntil`), or recently shoved (`clock < MovedUntil`). If neither qualifies, they walk past each other and their 30 s timers keep running.
- **Contact & 0.5 s hold:**
  - **Instant contact:** if the swept move of either twin during a tick overlaps the mate's `0.9 × 0.9` body (including being carried or pulled right across the mate at the counter), they pair at once.
  - **Close hold:** otherwise, whenever centre distance `<= 1.0` Block and "brought by a player" is true, start/advance `CloseSince`. At `0.5` continuous seconds (`clock - CloseSince >= 0.5`), they pair.
  - **Finish-in-progress grace (`night-stall.md`):** if `CloseSince` was already running (both within `1.0` Block) when a waiting 8 s or blow 3 s expired, keep advancing `CloseSince` as long as they stay within `1.0` Block so they still score at `0.5` s.
- **Scoring in one Host step:**
  1. Remove both twins once (ending any threads on them cleanly).
  2. Increment `PairsScored` by 1.
  3. **Tickets:** check whether the two mates had **two different players** as their active/recent movers (e.g., Player A brought/held/waiting/shoved mate 0 and Player B brought/held/waiting/shoved mate 1 within their active windows). If yes, award **2 Claim tickets** to every connected player in the World; otherwise award **1 Claim ticket** to every connected player in the World (`night-stall.md`).
  4. Deliver via `WorldHost.Takes` (into Bag, or `Owed` if bag is full) and send `Got` / character update in the same step.
  5. Raise Host event `PairScored(pairsScored, goal, movers)` for `3M` (Dot's quest) and `3E`.

---

## 4. Cross Boot, Cross Umbrella and calming

After **30 s** of unresolved play time (`CrossAt = clock + 30.0`, ticking only while calm and not in 2 s post-calm rest), a **Boot** or **Umbrella** twin turns **cross**. (Gloves, Hats and Odd keys never turn cross. If a player is holding the twin when 30 s expires, end that thread first.)

- On the first cross transition of a Night, set `CrossSeenThisNight = true` and send `NightNotice(FirstCross)` so clients show `night.cross` once that Night (`words-step-2.md:565`).
- A cross twin enters `MobsThere` as a real hittable Mob (`MobKind.CrossBoot` or `MobKind.CrossUmbrella`), keeping its `PairId`, twin index (`0`/`1`), `Stitch` (`0..4`), and `ChanceSpent` flag, and staying inside the plot (`X..X+29`, `floorRow+1..floorRow+14`). It does **not** count toward normal `MobSpawning` caps.

| Mob | Stage | Size | Health | Hit | Warning | Rest | Speed | Attack | Best answer |
|---|---|---|---|---|---|---|---|---|---|
| **Cross Boot** | 3 | `0.9 × 0.9` (small) | 35 | 34 | `0.6 s` | `1.4 s` | 5 (hops) | Targets nearest standing player in plot (within 12 Blocks, **decided here**). Heel lifts & lace whips: kicks **2 Blocks** ahead (`2.0 × 1.0` hit box) and pushes the player **4 Blocks** horizontally away (`mob-numbers.md`, `ticket-boot.md` §5) | Jump, or pull its lace during its `0.6 s` warning (`ThreadTo.Mob`) to trip it into its `1.4 s` rest with no hit (**decided here**) |
| **Cross Umbrella** | 3 | `0.9 × 0.9` (small) | 35 | 34 | `0.7 s` | `1.2 s` (stuck in ground) | 4 (floating) | Locks target position at end of warning, snaps shut, and dives straight at **12** Blocks/s for up to **9** Blocks (stopping at floor or plot edge), then sticks in the ground for `1.2 s` | Step aside |

### Calming on 0 health (`mob-numbers.md`, `ticket-boot.md` §5)

When a cross twin's health drops to 0:

1. **Do not** run ordinary `MobBeaten` removal or coin drops; never destroy the pair.
2. Take participants from `TakingPart.Of(mobId)` **before** clearing fight participation.
3. **First-defeat drop roll (once per twin per Night):** if `!twin.ChanceSpent`:
   - Set `twin.ChanceSpent = true` immediately.
   - If `CrossBoot` (and once `2S` registers `ItemKind.OtherBoot`): for each eligible participant still connected (including Ghosts who took part, skipping `LeavesCoinsOnly`), roll `Loot.Roll` with `Odds.OfSpecial(Rarity.Chiming, rareNight: true)` (`2 in 25`, certain at 25th), player Luck, and `Counter.Mob(ItemKind.OtherBoot)`. Deliver wins via `Takes` (bag or `Owed`) and send character state even on a miss (to persist incremented misses).
   - Expose a Host callback/hook (`CrossBootCalmed(participants)`) so `2R-4` can be built and tested before `2S` merges!
4. Clear combat participation (`TakingPart`), remove the Mob entry from `MobsThere`, and return the **same twin** to calm state at its floor spot (for Umbrella, lowered to float height after rest) with `CalmedUntil = clock + 2.0` (lies still for 2 s, invulnerable, cannot be shoved by the calming blow).
5. When the 2 s end, its fresh **30 s** cross countdown starts (`CrossAt = clock + 30.0`). Beating it a second time in the same Night calms it again with **no second drop roll**. Its mate has its own independent `ChanceSpent` flag.

---

## 5. The stall counter and ticket shop

Follow [night-stall.md](night-stall.md#one-plot-five-pairs), [mob-numbers.md](mob-numbers.md#step-2-the-night-of-lost-things) and [ticket-boot.md](ticket-boot.md#6-ten-tickets-at-the-stall):

- **Counter position:** centre `(X + 15.0, floorRow + 1.5)` (`ss`, columns `14–15`, row `floorRow+1`). Open only while `Phase == Open` (from Dim start until dawn).
- **Reach & eligibility (decided here, matching `WorldHost.Shop.cs`):** a standing player (not Ghost, not healing) within `CounterReach = 3` Blocks of the counter centre may send `BuyStall(itemKind, requestNumber)`. No persistent "shop open" server lock is needed (**decided here**): clients show the stall page locally within `3` Blocks and close it past `5` Blocks or at dawn, while the Host validates every `BuyStall` request atomically!
- **Stock table (data-driven for `2S`, `3T`, `3E`):**

| Slot | Item | Price (tickets) | Step 2 status |
|---|---|---|---|
| Left | Outfit piece | 5 | `shop.soon` (`Refusal.NotForSale`, unlocked in step 3 `3T`) |
| Middle (`bb`) | *The Other Boot* (`146`) | 10 | **On sale** once `2S` adds Item `146` (before `2S`, `2R-5` tests the engine with a test stock entry) |
| Right | *Odd Glove* (pet) | 15 | `shop.soon` (`Refusal.NotForSale`, unlocked in step 4) |

*(Step 3 `3E` adds *Returned Post* at 15 tickets to the same table without changing the wire format.)*

- **Purchase rule (atomic on copies, matching `ticket-boot.md` §6):**
  1. Verify `Phase == Open`, standing player, within `CounterReach` (`+ BlockHost.Behind` slack for Host-seen lag), not healing, not `TooFast`, not duplicate `requestNumber`, and item is currently on sale in the stall stock (else `Refusal.ShopShut`, `TooFar`, `NotYet`, `NotForSale`).
  2. Count `ItemKind.ClaimTicket` across the buyer's `Bag`. If `< price`, refuse (`Refusal.TooFewTickets`; bag unchanged).
  3. On a **copy** of the buyer's `Bag`, deduct `price` Claim tickets first (allowing a cleared stack to free a slot!), then add `1` of the bought item. If adding fails, refuse with `Refusal.BagFull` and change nothing.
  4. Commit the copy, clear `BadLuck.Forget(Counter.Mob(boughtItem))` for that buyer alone if the item uses a Mob bad-luck counter (e.g., `OtherBoot`), and send updated character state + `Answer(Refusal.None)` in the same step.
  5. Two players may buy in the same Host step; each pays from their own bag. A repeated request spends nothing twice.
- **Crumb's shop (`Prices.cs`, decided here):** `ClaimTicket` cannot be sold or swapped at Crumb's shop (`NotForSale` / unsellable event currency, matching `ticket-boot.md` §6: *"Crumb never pays in tickets"*).

---

## 6. Host, Guests, late join and saves

| Responsibility | Owner |
|---|---|
| Bright roll, warning, two plot checks, plot reservation, dawn cleanup | **Host only** |
| Twin spawns, slots, stitching, movement, carry/pull, 8 s wait, pairing, tickets | **Host only** |
| Cross Boot & Cross Umbrella AI, attacks, calming, `ChanceSpent`, `OtherBoot` rolls | **Host only** (each PC still checks whether a Cross Boot kick or Umbrella dive hit its own player, same as every Mob) |
| Stall stock & ticket purchases | **Host only** |
| Direction text (`night.start_left` / `_right` / `_here`, `night.no_stall_*`) and 100-Block bar collapse | **Each PC** from its own position relative to counter `X + 15.0` ([night-stall.md](night-stall.md), [screens-two.md](screens-two.md#the-plain-event-bar-the-night-of-lost-things-step-2)) |

### Wire messages

1. **`NightState` (Host → Guests, reliable ordered):**
   - Sent on: Night open, any pair spawn/score/calm/cross/carry/release, dawn end, and on **join** (full snapshot replacing any prior local state). Between discrete changes, send compact twin positions at the same cadence as Mobs (at most 10 twins, only to Guests within `100` Blocks or on state change — **decided here**).
   - Fields: `Phase` (`None`/`Warning`/`Open`), `Plot` (`X`, `FloorRow`, `Width`, `Height`), `PairsScored` (ushort), `Goal` (ushort), `CrossSeen` (bool), `OpenedAt` (double, Host clock — a late joiner still sees the start line for 10 s from then on, as the sheets say), list of live twins (`<= 10`: `TwinId`, `PairId`, `Kind`, `Stitch`, `X`, `Y`, `Facing`, `Mood` [Calm/Calmed/Cross], `MobId` if Cross, `HeldBy` [0 if none], `WaitingUntil`, `CalmedUntil`).
   - Bound reader strictly: reject `> 10` twins, invalid `Stitch > 4`, invalid `Kind`, or non-finite coordinates before mutating Guest state.
2. **`NightNotice` (Host → Guests, reliable ordered):**
   - One-shot events (never replayed to late joiners): `Warning`, `BlockedAtWarning(WaitReason)`, `BlockedAtDim(WaitReason)`, `Opened`, `FirstCross`, `Dawn(PairsScored)`.
3. **Late join & disconnect:**
   - A Guest joining mid-Night receives `NightState` (seeing exact stall plot, pair count, goal, all calm twins, and stitching on cross twins), updates `PeakPlayers` upward if the party grew, and never receives stale `Warning`/`Opened`/`FirstCross` notices.
   - If a player holding a twin disconnects or falls, the Host ends their thread and starts the twin's `8 s` wait cleanly.

### Save file (`SaveFile.Version` 16 and on)

Appended at the end of `SaveFile.RestOf(SavedWorld)` (older files `< 16` open cleanly with `FirstNightDone = false`, no scheduled/active Night):

- `FirstNightDone` (bool — seam for `3T` Hem)
- `FirstNightDay` (nullable `long` — tracks the guaranteed 2nd Dim after Old Hush's first win)
- `LastNightDay` (nullable `long` — enforces 3-day cooldown)
- `TonightRolledDay` (`long`) + `TonightHasNight` (bool — persists Bright draw for `3M` and reloads)
- `NightPending` (bool — holds a promised Night delayed by blocked plot or boss fight)
- `IsOpen` (bool) — if `true`, saves the active Night so closing and reopening mid-Night resumes cleanly:
  - `PairsScored`, `PeakPlayers`, `NextSlotLetter` (`0..4`), `NextPairIn` (seconds remaining until next arrival), `HasHeldArrival` (bool), `CrossSeen` (bool), `PairsSpawned` (ushort)
  - Live twins (`<= 10`): `TwinId`, `PairId`, `Kind`, `Stitch`, `X`, `Y`, `Facing`, `Mood` (Calm/Calmed/Cross), `TimerLeft` (remaining 30 s cross countdown or 2 s calm rest), `ChanceSpent` (bool).
  - **On load:** active player carries (`HeldBy`), blow shove timers (`MovedUntil`), and `CloseSince` reset to none; cross twins respawn in `MobsThere` idle (never mid-attack) with their saved `ChanceSpent` intact (`ticket-boot.md` §Saves). Never restore a spent twin as fresh in the same Night.

---

## 7. Slices, build order and planted mistakes

**No open ticket blocks `2R` from starting.** Every slice is designed for **under an hour** by one programmer, tests first, Host + Guest at 150 ms round trip and 2% loss.

**Online and saved from the first slice (Producer):** each slice sends and saves its own part, with a late joiner and a reopened World in its tests. 2R-1 brings `NightNotice`, the phase, plot and goal of `NightState`, and the schedule in the file; 2R-2 and 2R-3 the twins, who holds them and the pair count; 2R-4 mood, `MobId` and `ChanceSpent`; 2R-5 `BuyStall`. 2R-6 adds no message of its own: it proves the whole Night together and gives the other tickets their seams.

| Slice | Needs | Scope (under 1 hr) | What must pass |
|---|---|---|---|
| **2R-1 · Schedule, plot & dawn** | `WorldClock`, `WorldBosses`, `BlockHost` (all merged) | Guaranteed 2nd Dim after Old Hush (both Bright & Dim wins), 1-in-6 Bright roll, 3-day cooldown, boss-fight hold, beds `1×`, two plot checks (`WaitFloor`/`WaitAir`/`WaitBuilt` at 10 vs 11, Base at 21 OK), `StallProtected` reservation during Night, dawn cleanup & `FirstNightDone` | Break 1 floor cell before warning → warning says `WaitFloor`; mend before Dim → opens. Break between warning and Dim → holds `NightPending`. Dig/place/wall inside plot during Night → `StallProtected`, bag untouched; 1 col outside succeeds; after dawn inside succeeds. Old World without plot never starts. |
| **2R-2 · Spawning, slots & wandering** | `2R-1` | 5 slots `A..E` mirrored & unmirrored, 2×2 occupancy check, stitching `0..4` unique per live pair, 5-pair cap + 1 held arrival (no burst), `PeakPlayers` 1–4 table & intervals, calm wandering + Glove slow / Hat hop / Odd key roll inside plot | Mirror plot: all 10 footprints fit, stall in `12..17`, separations 12–28. Stand on right `A` → both spawn at `B`. Fill all 5 pairs, pass 2 intervals, clear 2 pairs → only 1 spawns immediately. Goal's last pair arrives at 4:45 / 4:50 / 4:53 / 4:54 for 1–4 players. Joining mid-Night raises `PeakPlayers`; leaving never lowers it. |
| **2R-3 · Moving, pairing & tickets** | `2R-2` | Blow shove 3 Blocks (0 damage, 0 Light, 3 s window), `ThreadTo.LostThing` carry & pull + 8 s wait (no +3 s after 8 s), instant overlap + 0.5 s within 1 Block (with finish-in-progress grace), `ItemKind.ClaimTicket`, 1 ticket each / 2 tickets for two-player pair, bag full → `Owed`, `PairScored` event | Untouched pair `A` meets at 2 s and walks past (0 tickets). Shove 1 → scores up to 3.0 s, not at 3.1 s. Carry & drop → waits 8 s; mate wanders in at 7 s (scores), at 9 s (walks past); carry mate in at 9 s (scores). Within 1 Block at 7.8 s → finishes 0.5 s at 8.3 s and scores. Carry across mate at counter → scores once. Two different movers → 2 tickets to every connected player. |
| **2R-4 · Cross twins & calming** | `2R-3` | 30 s cross timer (Boots & Umbrellas only), `CrossBoot` (35 HP, 34 hit, 0.6 s warn, 2-Block kick + 4-Block push, lace-pull trip) & `CrossUmbrella` (35 HP, 34 hit, 0.7 s warn, 12-speed 9-Block dive, 1.2 s stuck), calming to 2 s rest + fresh 30 s, `ChanceSpent` once per twin per Night, `Odds.OfSpecial(..., rareNight: true)` hook for `2S`, `FirstCross` notice | Glove/Hat/Key never turn cross after 60 s. Boot/Umbrella turn cross at 30 s keeping `Stitch`. Pull Boot during 0.6 s warn → tripped to rest, 0 damage. Calming blow does not shove calm twin 3 Blocks. Defeat same Boot twice → `CrossBootCalmed` fires only on first defeat; mate still has its own chance. Dawn removes cross twins without drops. |
| **2R-5 · Stall counter & ticket shop** | `2R-1`, `2R-3` | Counter reach 3, `BuyStall`, atomic copy-bag deduction (freed ticket stack makes room), `shop.soon` slots (`NotForSale`), `BadLuck.Forget` hook on purchase, `ClaimTicket` unsellable at Crumb's shop | Buy at 9 tickets → refused, bag unchanged. Buy at 10 with 1 full bag where the 10-ticket stack frees the slot → succeeds. Duplicate request → charged once. Buy at dawn → `ShopShut`. Two buyers in one step → both succeed, 20 tickets deducted. Attempt to sell `ClaimTicket` to Crumb → refused. |
| **2R-6 · The whole Night together & seams** | `2R-1`..`2R-5` | A whole Night with 1–4 players, late join & reconnect in the middle, close & reopen in the middle (`ChanceSpent` & `PairsScored` kept), a forged `NightState` refused, Host seams (`IsNightRunning`, `StallPlot`, `FirstNightDone`, `WillRunTonight`) for `2S`, `2T`, `3T`, `3M`, `3E` | 1–4 players at 150 ms / 2% loss: late joiner sees exact plot, pairs, stitching on cross twins and goal, no stale `Opened`/`FirstCross` notice. Close & reopen mid-Night with a spent Boot and 7 pairs → resumes at 7 pairs with Boot still spent (`ChanceSpent = true`), no duplicate roll. Older Version 15 World opens cleanly. |

### Mistakes to plant (verify each is caught by a test)

| Slice | Plant one at a time |
|---|---|
| **2R-1** | Trigger first Night on the 1st Dim after Old Hush instead of the 2nd · re-roll `TonightHasNight` on reload · check distance to the plot edge instead of the stall rectangle · treat a World-maker tree outside the plot as a player placement · protect the plot during the 60 s warning (blocking repair) · let beds run at 5× during the Night |
| **2R-2** | Allow two live Boot pairs to share one stitching mark · spawn two held pairs in a burst when two pairs clear together · lower `PeakPlayers` when a friend leaves · spawn only one twin when the second footprint is occupied · let a twin wander past `X + 29` |
| **2R-3** | Score an untouched pair that walks past each other · add 3 s after the 8 s wait ends · cancel a 0.5 s pairing already in progress when the 8 s wait expires · pay Light or damage a calm twin on a weapon hit · pay 2 tickets when the same player moved both mates · drop tickets on a full bag instead of putting them in `Owed` |
| **2R-4** | Turn a Glove cross at 30 s · delete the pair on 0 HP like an ordinary Mob · reset `ChanceSpent` when a calmed Boot gets cross again · shove the Boot 3 Blocks as calm on the same blow that calmed it · count cross twins against normal `MobSpawning` caps |
| **2R-5** | Deduct tickets before checking bag room · reject a purchase when freeing the 10-ticket stack would have opened a slot · clear every player's `BadLuck` misses instead of only the buyer's · allow buying after dawn · allow selling `ClaimTicket` to Crumb |
| **2R-6** | Replay `FirstCross` or `Opened` to a late joiner · drop `ChanceSpent` when reloading mid-Night · accept a forged `NightState` with 11 twins or `Stitch = 5` · fail to open a Version 15 World file |

---

## Not in this ticket

- Unity visuals, stall art, stitching sprites, sound playback and HUD widgets (plain bar layout lives in [screens-two.md](screens-two.md#the-plain-event-bar-the-night-of-lost-things-step-2)).
- *The Other Boot* weapon itself (`2S`, Item `146`) and *The Lost Postman* (`2T` slice 6) — `2R` provides their hooks.
- *Lost Property* boss fight and *Odd Glove* pet (step `4a`/`4b`), Hem and Outfit pieces (step 3 `3T`), Dot's *Lost and found* quest (`3M`), full Event bar and *Returned Post* at the stall (`3E`), and leaving an odd glove on a lit lamp to summon a Night manually (`events-and-places.md` — waits for step 3/4 once `Odd glove` exists from `Lost Property`).

## Settled by the Producer, 2026-12-28

| # | Question | Decision |
|---|---|---|
| 1 | The numbers | As in the table above. `BuyStall` is a request of its own (202): the coin shop keeps `Shop` (57) |
| 2 | Claim tickets at Crumb's shop | Cannot be sold (`NotForSale`) |
| 3 | Who gets the tickets of a pair | Every connected player in the World |
| 4 | Too few tickets | A refusal of its own, `TooFewTickets` (`refuse.tickets`): the general line for refusals would otherwise speak of coins |
| 5 | A built back wall inside the plot | Does not hold the Night back: it harms nothing. This ticket wins over `night-stall.md` |
| 6 | `WaitBuilt` | Only what lies under the plot or over its air can be 10 Blocks or less from the stall. Measure the test of 10 against 11 up or down |
| 7 | A twin that a friend holds | The Host answers `NotYet`; the player's own PC shows `refuse.twin_held` from `HeldBy` |
| 8 | Selling a Claim ticket | `Prices` gets a `NoSale` reason of its own, for `refuse.sell_ticket` |
| 9 | A boss holds the Night back | A fourth reason, `WaitBoss`, checked last, in the same notices (`night.wait_boss`). Without it the promised Night would just not come |
| 10 | "Here" in the texts | `night.start_here` within 3 Blocks of the counter, `night.no_stall_here` inside the plot |

## Read as a player would meet it: MEND

2026-12-28, by the Writer in the Game Director's place ([brief D1](../agents/briefs.md)). Nothing played. **The rules above are unchanged; these are proposals.** The idea holds: two things that belong together, and you help. Five findings, the most important first. **Only finding 4 touches 2R-1.**

### The numbers

**How they were reckoned:** the arrivals from the table above. The rest from a small sum of one Night on a line, 40 Nights each: running at 9, thread 6 long, a player who needs 1.5 or 3 s to choose. No heights, no missed throws, no hits taken, so a real player is slower.

| Players | Pairs that come before dawn | Goal, for each player | Tickets for each: one mover / always two | The tenth ticket, at the earliest |
|---|---|---|---|---|
| 1 | 45 | 20 | 45 / – | 2:15 |
| 2 | 54 | 15 | 54 / 108 | 1:30, or 0:40 with double tickets |
| 3 | 72 | 13 | 72 / 144 | 1:07, or 0:30 |
| 4 | 90 | 12 or 13 | 90 / 180 | 0:54, or 0:24 |

- **How many can one player make?** Nearly all 45 if they choose in 1.5 s, about 36 if they need 3 s and only tap. A pair takes 3 to 4 s at the quicker pace. The wait for the next one is the limit, not the player.
- **Is 20 alone as fair as 50 for four?** As a goal, yes: all are in reach soon after their last pair comes, near 5:00. In tickets, no: four who swing together get up to four times as many each. **In step 2 that harms nobody,** for only one thing is on sale. Look at it again before 3T sells Outfit pieces for 5.
- **How many Nights until the boot?** One, alone and with four, and every friend has their own tickets for it. Whoever ends a Night with 9 waits about 8 days of the clock on average for the next, 3.2 hours of play: three days of rest, then 1 in 6.

### 1. It turns cross without a sign, even in your hand

**Where:** section 4. Slices 2R-2 (the state) and 2R-4.

**A new player does not understand cross before it can hurt.** A calm boot becomes a cross one in one step. `night.cross` comes in that same moment, and the first kick may follow after 0.6 s, for 34 of 100. Both mates come together, so both turn together. The clock also runs while you hold one: at 30 s the thread is torn from whoever is just doing it right. If nobody helps, five pairs stand there after one minute, and in 78 of 100 Nights at least four things are cross at once.

**Smallest cure, one rule and three numbers:**
- Send `CrossAt` with each twin, so that the picture can show the last 8 s (it stamps, it shuts and opens).
- The 30 s stand still while it is held or waits.
- After turning it does not attack for 2 s: time to read the line.
- At most two pairs of boots and umbrellas at once; otherwise draw another kind. And say that cross twins ask `AttackTurns`, as every Mob does.

### 2. Alone, the grass is empty most of the time

**Where:** section 2, the interval. Slice 2R-2.

One pair every 15 s, solved in about 4: **alone nothing at all is on the plot for about 6 of the 9 minutes,** with four still for about 3. And with one pair there is nothing to match: the stitches, the whole idea, mean something only when two pairs are there. It also needs one press: hold one still, and its mate walks into it.

**Smallest cure:** whenever fewer than two pairs are on the plot, the next comes after 5 s at the latest. The table stays as it is for a full plot, so a slow player gets no more than now. In the same sum, together with the two pairs of finding 1, one player then makes about 60 to 100 pairs and the empty time falls to between 0 and 2.5 minutes. **Settle the Outfit prices only after this.** The test times in 2R-2 ("the goal's last pair at 4:45") then hold for a player who never clears the plot below two.

### 3. Whoever comes late never sees them calm

**Where:** the warning, and `CrossAt`. Words, screens and slice 2R-2. Not 2R-1: the plot is already sent with the warning.

The warning is an umbrella and no word. Which side the stall is on stands there only when the Night begins. The plot can lie nearly 200 Blocks from the start, over 20 s of running on flat ground, and longer from a cellar. In 40 of 100 Nights the first pair can turn cross, at 0:30. So a new player may walk up to two angry boots and take it for an ordinary fight.

**Smallest cure:** say the side with the warning (two new lines, left and right), and let the 30 s run only while a standing player is within 25 Blocks of the plot.

### 4. A boss that falls a moment too late costs the whole Night — **changes 2R-1**

**Where:** section 1, look 2 and `WaitBoss`.

The Dim looks once. If a boss still fights at that moment, the promised Night is gone until the next Dim, 24 minutes of play away, even if he falls 10 s later. That is the worst reward for winning.

**Smallest cure:** if `WaitBoss` is the only reason, go on looking until 3:00 into the Dim, and open as soon as no boss fights. At least 6 minutes are left, and the goal's last pair comes after 5. The three reasons of the plot stay as they are: one look. `night.wait_boss.do`, *The Night waits for another Dim.*, may then be said only after 3:00.

This can be a small change after 2R-1 is merged. It needs no new message and no new byte in the file.

### 5. After ten pairs there is nothing left to want

**Where:** section 3, scoring. Slice 2R-3, and the picture.

The boot is paid after 2 to 3 minutes. The goal, "All 20 pairs", gives a line and nothing else, and then 4 minutes are left. In step 4 Lost Property will be the answer: it wears what you did not pair. Until then the best moment of the Night passes without a sound.

**Smallest cure:** a moment, no new prize. At the goal the stall's bell rings once, and everything calm on the plot stops and bows for 1 s. `PairScored(pairsScored, goal, movers)` already says when.

### What is good and should stay

A thing you put down waits 8 s. Friends get the same ticket, and two together get two. Nothing is lost by not coming. A Night that cannot open says why. The plot holds at most five pairs, so whoever does nothing is never buried.
