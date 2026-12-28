# Step 3 words (and step 2 additions), rule review of 6b6ae03c & 1b42f68f

Written 2026-12-28 by the Game Designer (AI) for the Writer and Producer. Only what is wrong or newly decided stands here; everything else checked (map pins/limits, Gear/Lead Soles, Brewing Shelf ownership, Dot/wishes/boards, ten road signs, Forge 3, The Other Boot & Cross Boot sources, and the other six weapon `.thread` lines) matches its sheet.

## 1. Wrong or incomplete lines to mend

| File & line | Key | What is wrong | Right rule / value |
|---|---|---|---|
| [words-step-3.md](words-step-3.md) :212 | `item.popper_mine.card` | Says *"tears soft ground open"* — misleads players into thinking Stone or Brass is safe, and clashes with Bad Orchard soft patches | Clears a 3 × 3 of **natural ground up to hardness 2** (includes ordinary Stone, Brass ore, soil, sand, snow, silt, sandstone; spares hard/deep rock of hardness 3+, Frame and placed Blocks — [step-3-numbers.md](step-3-numbers.md#3c--six-devices), `BlockType.cs`) |
| [words-step-3.md](words-step-3.md) :116–121 | §3 Potions | Missing three step-3 potions from `3I.3` (none exist in `words-step-1`, `-2` or `-later`) | Add `item.calm_potion` (1 siltweed + 1 glowbud: half as many Mobs, ×0.5 spawn rate), `item.loud_potion` (1 snipper iron + 1 lampcap: twice as many Mobs, ×2 spawn rate), and — matching `item.steady_potion` — `item.heat_potion` (2 frost mint + 1 rootfruit: Burning hurts half as much) ([step-3-numbers.md](step-3-numbers.md#3i--shelf)) |
| [words-step-3.md](words-step-3.md) :160 | `dot.lamps.do` | Uses retired Biome name *"Lamp Streets"* | The five unlit street lamps (`x 790–870, y 350`) stand in the **Sunk City** ([places-step-3.md](places-step-3.md#signs-and-the-walk-back--3a3-3b-3l-3m)). Change to **Sunk City** (with Producer's nod to align [screens-three.md](screens-three.md#5-one-job-for-the-world)) |
| [words-step-3.md](words-step-3.md) :58 | `map.travel_cancelled` | `Good to know` omits what plays if either Great Lamp is **broken/removed** mid-wait | Map **lamp unlit or broken/gone** to `map.out`, so all 9 call-off cases in `3O.4` ([step-3-numbers.md](step-3-numbers.md#shared-checks)) have one key (`timeout → map.travel_timeout`, `Cancel → map.travel_cancelled`, `>3 Blocks → map.travel_far`, `hit → map.hit`, `Ghost → map.ghost`, `boss → refuse.boss_awake`, `lamp unlit/gone → map.out`, `no footing → map.travel_unsafe`, `disconnect → none`) |
| [words-step-3.md](words-step-3.md) :208 | `item.trip_thread.more` | *"16 Blocks at most"* can be misread as 16 cells total | Ends are 1 to 16 Blocks **apart** (`\|dx\| + \|dy\| ≤ 16`, horizontal or vertical, both end cells included — up to 17 cells across; [step-3-numbers.md](step-3-numbers.md#3c--six-devices)). Clarify *"up to 16 Blocks apart"* or add a `Good to know` note |
| [words-step-3.md](words-step-3.md) :216, :219 | `trap.thread_end`, `help.trap_thread` | `When` excludes Pin organ for now (right for `3C.2`) without stating the `3C.2b` rule | Once `3C.2b` wires thrown things and Tether ends onto Pin organs, include **untied** Pin organs only (a tied Pin organ ignores its front sensor and waits only for its Trip thread) |
| [words-step-3.md](words-step-3.md) :220 | `help.trap_fly` | *"Jump or dash to stop flying"* omits the Tether | Jump, dash **or Tether** ends the 0.5 s sideways flight early ([step-3-numbers.md](step-3-numbers.md#3c--six-devices), `item.spring_plate.more` :209). Optional 7-word polish if it reads better |
| [words-step-3.md](words-step-3.md) :228 | `item.cold_iron_bar` | Describes the ore's locations on the **bar** key | Locations are right (234 deep Caverns, 466 Whitewood, hardness 3), but this key is the smelted bar (`item.brass_bar` describes the metal, not the ore). Optional: say *"Smelted from..."* or reserve the mining line for `cold_iron_ore` |
| [words-step-2.md](words-step-2.md) :725 | `item.thigh_bone.thread` | *"On your thread: it sweeps all round you, then flies."* omits the speed bonus | Also samples Steel speed bonus (`1 + speed/44`, [ticket-land-weapons.md](ticket-land-weapons.md#2-thigh-bone)), matching `icicle.thread` and `other_boot.thread`. Not false; optional polish for consistency |

## 2. Settled rules: when a trap cannot be placed or picked up (`3C.2b` and Writer)

**Who sees a refusal:** only the asking player (never broadcast to friends). A refused place or disarm never spends a trap from the bag, removes a trap or drops an item.

**No new `Refusal` enum values are needed.** Reuse existing `Refusal` codes (`Refusal.cs`) and [step 1 refusal keys](words-step-1.md#8-why-something-does-not-work), adding **four** trap-specific keys for the Writer to word (`refuse.trap_ground`, `refuse.trap_ceiling`, `refuse.thread_shape`, `refuse.trap_busy`; plus optional `refuse.thread_tie` when wiring a Trip thread):

### Placing a trap (checked in order)

| Order | Condition | Wire `Refusal` | Text key |
|---|---|---|---|
| 1 | Ghost or fallen | local PC | Reuse `refuse.ghost` |
| 2 | Target Spot (or either Trip thread end) in unarrived Chunk | local PC | Reuse `refuse.not_arrived` |
| 3 | Bag slot empty / Spot changed first | `NotInTheBag` / `Changed` | Reuse `refuse.no_more` (local) / `refuse.changed` |
| 4 | Target Spot (or chosen Trip thread end) past `Body.Reach` | `TooFar` | Reuse `refuse.too_far` |
| 5 | Protected Spot (World edge, Frame, active Night stall plot, boss place) | `Protected` | Reuse `refuse.protected` (`refuse.protected.stall` during Night) |
| 6 | Spot occupied by solid Block, object or trap (for Hour weight, its 3-wide body; for Trip thread, a solid Block or trap on either end) | `Taken` | Reuse `refuse.taken` |
| 7 | Missing support Block directly beneath a floor-supported trap (Pin organ, Spring plate, Steam valve, Popper mine; **both** ends of a level Trip thread; **lower** end of an upright Trip thread — `WorldTraps.StandsOn`) | `NothingToHoldOn` | **New `refuse.trap_ground`** *(needs a solid Block directly beneath; a side Block or back wall will not hold it)* |
| 8 | Missing solid ceiling Block directly above an Hour weight | `NothingToHoldOn` | **New `refuse.trap_ceiling`** *(needs a solid ceiling Block above)* |
| 9 | Trip thread diagonal, zero-length, or ends > 16 apart (`!TripThread.MayStretch`) | `CannotBePlaced` | **New `refuse.thread_shape`** *(straight across or straight up, ends 1 to 16 Blocks apart)* |
| 10 | Wiring a Trip thread to an empty Spot or non-wireable target (e.g. another Trip thread) | `CannotBePlaced` | Reuse `refuse.cannot_be_placed` (or **new `refuse.thread_tie`** if wiring gets its own prompt) |

### Picking up / disarming a trap with the hammer (`3C.2b`)

Disarming drops the device as a loose Item at the trap's Spot (as `ObjectHost.Decide` does), so a **full bag never refuses disarming** and loses nothing. Digging the support Block with a pick still removes the trap without returning it (`WorldTraps.GroundChanged`).

| Order | Condition | Wire `Refusal` | Text key |
|---|---|---|---|
| 1 | Ghost or fallen | local PC | Reuse `refuse.ghost` |
| 2 | Trap already gone (exploded Popper mine, or friend disarmed first) | `NothingThere` / `Changed` | No words (`NothingThere`) / reuse `refuse.changed` |
| 3 | Past hammer reach | `TooFar` | Reuse `refuse.too_far` |
| 4 | Trap is currently `Warning` or `Firing`, **or** the player's body centre stands inside its danger/sensor side (`Pin organ` 2-cell front sensor; `Steam valve` 6-cell nozzle lane; `Hour weight` 3 columns underneath while hanging; `Spring plate`/`Popper mine` fuse cell while armed). `Resetting` and a spent Hour weight on the floor count as quiet | `NotYet` (active) / `Protected` (danger side) | **New `refuse.trap_busy`** *(one plain line covering both: wait until it stops and approach from the quiet side)* |
