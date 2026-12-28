# Step-2 NPCs and Night of Lost Things: dark-night readability, silhouettes and cut plan

By the Art Director, 2026-12-28, for [#98](https://github.com/edisonmalasan/project-lantern/issues/98) (Night of Lost Things), [#96](https://github.com/edisonmalasan/project-lantern/issues/96) (Lost Postman) and [#99](https://github.com/edisonmalasan/project-lantern/issues/99) (Peg), under [decision 74](../decisions.md) and [style.md](style.md). **Art brief only: no painting or script build has started and nothing here has run in Unity.**

**Sources:** [ticket-night-of-lost-things.md](../sandbox/ticket-night-of-lost-things.md), [night-stall.md](../sandbox/night-stall.md), [ticket-postman.md](../sandbox/ticket-postman.md), [ticket-peg.md](../sandbox/ticket-peg.md), [mobs.md](../sandbox/mobs.md#7-lost-postman--stage-3--70-4--34), [people-and-firsts.md](../sandbox/people-and-firsts.md), [painted-first-minutes.md](painted-first-minutes.md#4-crumb), [first-world-sheets.md](first-world-sheets.md), [painted.md](painted.md) and [tokens.json](tokens.json).

---

## 1. First rule: telling things apart in the dark

Every actor in `#98` and `#96` is met in the **Dim** (and Peg is met in a dark cellar behind a fallen door). In Dim light and at one-third greyscale, colour alone fails — **silhouette, posture and crisp pale-on-dark marks must carry every game state before a single word is read:**

1. **Calm vs Cross (before any attack warning):**
   - **Calm twins** stay low, upright or softly floating open (`Umbrella`), with slack laces/edges and **zero danger hue**. When a player releases a carried/pulled twin (`WaitingUntil`, `8 s`), a quiet warm-ivory ground glow (`#dfd49c`, no outline, no teeth) sits beneath its feet while it stands still and looks round — switching off the instant the 8 s end and it walks on.
   - **Cross twins** (`CrossBoot`, `CrossUmbrella`) transform **immediately in silhouette** at 30 s so players read danger in the dark even before an attack winds up: `CrossBoot` rears back on a crooked heel with toe cocked and **stiffly bristling taut lace**; `CrossUmbrella` tilts forward with **ribs bunched half-closed into a pointed spear cone** (open floating dome = calm, tilted spear cone = cross). Neither carries danger red/pink until its actual `0.6 s` / `0.7 s` attack warning begins.
   - **Lost Postman fighting vs following:** while hostile (`KeepsFrom 9..11`), he walks stooped forward gripping a fanned sheaf of envelopes; the moment a player picks up his dropped letter (`MobAct.Follows = 26`), he lowers his bag, clasps both hands politely in front of his coat, tilts his peaked cap forward, and floats a tiny quiet parchment envelope icon above his cap so friends see at once not to hit him.
2. **Matching a pair in the dark (`Stitch` `0..4`):**
   - Every live twin pair (`<= 5` pairs at once) receives one of **five high-contrast geometric stitching marks**, drawn in crisp pale ivory (`#e3dec8`, L 89.9, lit min 14.35 Snare) inside a small dark `#0b111b` stitched patch (`>= 10 × 10` screen px at `77 px/Block`, `22 × 22` cut px at `160 px/Block`) — **never colour-coded alone**, and **kept intact if one mate turns cross**:
     - `0` **Cross-stitch (`×`)** · `1` **Button ring (`○`)** · `2` **Three running dots (`⋯`)** · `3` **Chevron dart (`∧`)** · `4` **Double tack bar (`=`)**
   - Anchor the patch on the broadest calm face of each twin (`Glove` cuff, `Hat` ribbon, `OddKey` bow luggage tag, `Boot` ankle collar, `Umbrella` canopy band). When two calm mates are within `1.0` Block (`CloseSince`, `0.5 s` pairing hold), both turn inward with a gentle ivory stitch pulse before bowing and vanishing.
3. **Warning-colour & safety discipline (all 37 swatches verified OKLab × 100 ≥ 8 raw and lit):**
   - Every non-warning pixel (`alpha >= 0.5`) clears **Slam** (`#f3443b`), **Sweep** (`#e950b1`), **Toll** (`#c390ff`) and **Snare** (`#fe7d1d`) by **≥ 8** raw (brief swatches: `min 12.69`) and across both Meadow and City Bright + Dim + warm lamplight sweeps (`min 9.74`).
   - All painted-Mob attack warnings use **[Tint the part, keep the ink](painted.md#tint-the-part-keep-the-ink)** plus dark `#0b111b` outer outline and pale inner core: **Slam red (`#f3443b`)** for floor/diving blows (`CrossBoot` kick, `CrossUmbrella` dive), **Sweep pink (`#e950b1`)** for room-crossing shots (`Lost Postman` 3-letter fan), and **cold cyan (`#63e2ff`)** strictly for usable player signals (`CrossBoot` pullable lace glint during its 0.6 s warning, batted-back friendly letters, and `Returned Post`'s homing address corner).
   - **Resident & clock-figure head rule:** Peg and the Lost Postman keep turned-wood/brass heads with small dark eyes — **no player mask, no glowing head, no glass lamp head, no flame**, so the four Lantern Spirits always read first in the dark.

---

## 2. The Night of Lost Things (`#98`, Event `2R`)

Plot `30 × 15` (`columns 0–29`, `floorRow 190`, `air 191–204`), stall behind play at `columns 12–17`, `rows 191–196`, counter `ss` at `14–15`, display niche `bb` at `14–15, row 194` ([night-stall.md](../sandbox/night-stall.md)).

### Silhouettes, palettes & warning rules (`160 px/Block`)

| Actor / piece | Size (Blocks) | Silhouette & verified palette (`L`, lit min) | States, dark-night read & warning |
|---|---:|---|---|
| **`Glove`** (calm only, walks @ 3, touch slows 1/3) | `0.9 × 0.9` | Plump five-fingered woollen glove trotting on two lower fingers with turned cuff carrying `Stitch` badge. Cool slate-wool `#7c8a96` (`L 62.6`, `16.67` Toll) + oat cuff `#c7c1ad` (`L 81.0`, `14.26` Snare). | Never turns cross. Quiet horizontal scurry; `8 s` wait turns palm up and looks left/right over `#dfd49c` wait glow. |
| **`Hat`** (calm only, walks @ 2, hops @ 6 within 3) | `0.9 × 0.9` | Slightly dented felt bowler/cloche bouncing on its brim with wide band carrying `Stitch` badge. Muted taupe felt `#6d655e` (`L 51.2`, `20.18` Slam) + warm ribbon `#9c8f7a` (`L 65.6`, `12.59` Snare). | Never turns cross. Crouches/tilts brim before each fleeing hop; sits level on `8 s` wait. |
| **`OddKey`** (calm only, rolls @ 4, catches free thread) | `0.9 × 0.9` | Oversized ornate brass warded key rolling end-over-end with a tiny cloth luggage tag tied to the bow carrying `Stitch` badge. Antique brass `#b3985b` / `#786238` (`L 69.0 / 50.8`, `10.17` Snare). | Never turns cross. Tag stays upright/readable around bow pivot while key turns; subtle cold-steel glint on bow when a free thread passes near. |
| **`Boot` / `CrossBoot`** (`MobKind = 45`, 35 HP, 34 hit) | `0.9 × 0.9` | Chunky laced ankle boot: dark weathered leather `#5c4738` (`L 41.6`, `24.79` Slam) + pale thick sole `#c9c2ad` (`L 81.4`, `14.22` Snare) + ankle collar carrying `Stitch` badge. | **Calm:** upright hop, drooping slack lace. **Cross (30 s):** reared back on heel, toe cocked, pinched tongue crease, stiff bristling lace. **Warn (`0.6 s`, `2 × 1` kick + 4 push):** **Slam red (`#f3443b`)** on sole & toe + toothed dark-ink kick arc ahead + **cyan `#63e2ff` Tether catch glint on taut whipped lace** (pulling trips into `1.4 s` rest). **Calmed (`2 s`):** flat on side, slack lace, zero danger hue. |
| **`Umbrella` / `CrossUmbrella`** (`MobKind = 46`, 35 HP, 34 hit) | `0.9 × 0.9` | Scalloped slate-blue canopy `#416278` (`L 48.0`, `27.43` Toll) + pale trim `#b8c7cc` (`L 82.0`, `14.86` Toll) + wood crook handle, echoing `step-2-ui.png` `event-umbrella`. `Stitch` badge on front canopy gore. | **Calm:** floats **open** (`y = floorRow + 2.5`), swaying gently. **Cross (30 s):** tilts forward **half-closed into a spear cone** aimed at player. **Warn (`0.7 s`, locks aim, dives `12 Blk/s` up to 9 Blocks):** snaps tightly shut into a dart, pulls back `0.2`, **Slam red (`#f3443b`)** ferrule nose + dark-ink / pale-core dive line. **Stuck (`1.2 s`):** buried tip-down, handle trembling. **Calmed (`2 s`):** pops softly open on floor, then floats up. |
| **Night Stall** (behind play, `columns 12–17`, `rows 191–196`) | `6.0 × 6.0` | Quiet dark-timber booth `#42352c` / `#665344` (`L 34.0 / 45.7`, `21.87` Slam) under a scalloped striped cloth awning (`#34475e` & `#cfc8b4`, `14.06` Snare), low counter at `14–15, row 191`, two hanging warm-gold lanterns (`#cfc47a`, `13.03` Snare) lighting the counter, and three framed display niches at row `194` (`bb` middle shows *The Other Boot* on a peg; left/right show dim cloth/glove `shop.soon` placeholders). | **Strictly behind play:** lower contrast than players/twins, zero heavy dark ink slabs over rows `191–192` so crossing twins and players stay 100% legible in front of the counter. Never carries a cyan hook or walkable top edge. |
| **`ClaimTicket` (`153`) & `OtherBoot` (`146`)** | bag `56 × 56` | `ClaimTicket`: stubby notched cloakroom ticket in pale parchment `#dcd5be` (`L 87.2`, `13.88` Snare) with `#0b111b` border and eyelet hole. `OtherBoot`: chunky dark-inked leather kick-boot (`#5c4738` / `#c9c2ad`) with a crisp pale striking sole (also scales up smoothly for `2S`'s falling giant sole shadow, tinted non-danger cool steel/leather, never Slam red!). | Drawn by script in the flat two-fill dark-ink `bag-icons-2.png` style; `OtherBoot` falling sole uses crisp dark `#0b111b` outline + neutral shadow so friends never confuse a teammate's boot drop with a hostile Slam. |

### Night of Lost Things BC7 cut plan (`160 px/Block`)

| Sheet | Size (BC7 ×4) | Method | Parts & pivots |
|---|---|---|---|
| `night-twins.png` | `1024 × 512` | Painted (`1536 × 1024` on `#ff00ff`) | `glove-walk-1/-2`, `glove-wait`; `hat-walk`, `hat-hop`; `odd-key` + separate upright `odd-key-tag`; `boot-calm`, `boot-cross`, `boot-lace-taut` (separate piece for cyan catch glint), `boot-sole-warn` (Slam mask), `boot-calmed`; `umbrella-open`, `umbrella-cross-cone`, `umbrella-shut-dart`, `umbrella-stuck`; plus 5 crisp drawn/cut `stitch-0`..`stitch-4` overlays (`24 × 24`, centre pivot). Ground actors pivot bottom-centre; `umbrella-*` pivots canopy centre. |
| `night-stall.png` | `1024 × 1024` | Painted (`1536 × 1024` on `#ff00ff`) | `stall-back` (`6 × 6`, pivot bottom-centre at `X + 15, floorRow + 1`), `stall-awning` (overlay trim), `stall-lantern-l/-r` + `stall-lantern-glow` (soft warm pool), `stall-niche-boot`, `stall-niche-soon-l/-r`. Zero collision; all drawn behind players and twins. |

---

## 3. The Lost Postman (`#96`, `MobKind = 7`, stage 3, `2T`)

A `1 × 1.8` stooped clock figure (`70` HP, `34` hit) who hurries along reading addresses during the Night of Lost Things (and later Deep Halls), keeping `9–11` Blocks away to throw a `30°` fan of three `0.4`-wide letters ([ticket-postman.md](../sandbox/ticket-postman.md), [mobs.md](../sandbox/mobs.md#7-lost-postman--stage-3--70-4--34)).

### Silhouette, palette & warning rules (`160 px/Block`)

- **Silhouette (distinct from players and from Residents):** visibly stooped forward under a **bulging strapped leather postbag** (`#785c42`, L 49.7, `18.05` Slam), wearing a **tilted peaked postal cap** with tiny brass badge and a **long slate-blue uniform coat** (`#415870` / `#2b3b4d`, L 45.2 / 34.6, `28.26` Sweep) edged in pale collar/cuff trim (`#c7c4b4`, L 81.8, `14.82` Snare) so his outline stays legible against the Dim night sky. Turned-wood clock-figure face (`#a68a68`, L 65.1, `10.19` Snare) with small dark eyes and tiny round wire spectacles — **no player mask, no glow, no flame**.
- **Fighting vs Peaceful (`MobAct.Follows = 26`, `MobAct.Bows = 27`):**
  - **Hostile walk & wind-up (`0.6 s` paper crackle):** stooped forward clutching a sheaf of envelopes; raises throwing arm high behind his ear, envelopes fanning like playing cards; **Sweep pink (`#e950b1`)** tints the fanned cards (`painted.md#tint-the-part-keep-the-ink`) with a crisp dark-outlined / pale-cored 30° directional clock-hand fan cue ahead.
  - **Flying letters (`0.4 × 0.4`):** tilted pale parchment envelopes (`#e4dec9`, L 90.0, `14.30` Snare) ringed in **Sweep pink (`#e950b1`)** + `#0b111b` outer outline while hostile. The instant a player bats one back (`20 Blk/s`, `LetterTurned`), its rim switches cleanly to **cold cyan (`#63e2ff`)** + crisp paper trail so nobody dodges a returned letter!
  - **Dropped letter on ground (`20 s`, press E):** lies lightly tilted on the grass with one lifted fluttering flap and a quiet warm-ivory glint (`#dfd49c`, zero danger colour) so players spot it in the dark.
  - **Following (`MobAct.Follows = 26`):** lowers postbag, clasps both hands politely in front of coat, tilts peaked cap eagerly, and shows a small floating parchment envelope above his cap — unmistakable peaceful silhouette so friends do not hit him!
  - **Bowing (`MobAct.Bows = 27`, `1.5 s`):** sweeps peaked cap off in a deep bow on delivery (`MobEnd.Thanked = 4`).
- **Standalone delivery Door (`2 × 3`, `12–20` Blocks from dropped letter, no house!):** freestanding crooked weathered-timber doorframe (`#6b533e`, L 46.1, `20.89` Slam) with brass mail slot and tiny house-number plaque standing alone on firm grass, framed by a soft **warm-gold objective halo (`#cfc47a`, `13.03` Snare)** and pale-gold keyhole gleam — immediately readable across 12–20 Blocks of night grass without mimicking a cyan hook or a danger colour!
- **`Returned Post` (`145`), `Stamp` (`143`), `MapLetter` (`144`) & `HitMarks` Address (`5 s`):**
  - **Address mark on a hit Mob/boss (`5 s`):** tiny crisp tilted parchment postage tag (`#e4dec9`) with dark-ink wavy postmark lines and a small **cyan (`#63e2ff`)** homing-corner bracket pinned to the target's upper shoulder — reads cleanly in Dim light and tells every player their Shot weapons will turn around corners toward that target.
  - **Bag icons (`56 × 56`, flat two-fill dark-ink `bag-icons-2.png` style):** `stamp` (perforated slate-blue postage stamp with tiny lantern icon), `map-letter` (folded parchment envelope with small folded-corner map mark), `returned-post` (miniature strapped leather postbag with stamped envelope peeking out).

### Lost Postman BC7 cut plan (`160 px/Block`)

| Sheet | Size (BC7 ×4) | Method | Parts & pivots |
|---|---|---|---|
| `lost-postman.png` | `1024 × 512` | Painted (`1536 × 1024` on `#ff00ff`) | `postman-body` (`1.0 × 1.8`, pivot bottom-centre), `postman-bag` (swollen back pack, secondary sway), `postman-cap` (removable for `Bows`), `postman-arm-throw` + `postman-fan-cards` (pivot shoulder socket, Sweep tint mask), `postman-hands-follow` (clasped polite pose), `letter-fly` (`0.4 × 0.4`, centre pivot), `letter-ground` (fluttering dropped letter), `delivery-door` (`2.0 × 3.0` freestanding door + brass mail slot, pivot bottom-centre), `address-mark` (`0.5 × 0.4` shoulder tag, centre pivot). |

---

## 4. Peg (`#99`, `ResidentKind.Peg = 2`, `2J`) and Timber furniture

### Peg (`1 × 2` Blocks, carpenter — same Resident craft family as Crumb)

- **Head & Resident rule ([painted-first-minutes.md](painted-first-minutes.md#4-crumb)):** smooth turned-wood head (`#ad9068`, L 67.0, `9.74` Snare lit) with two dark inset eyes and a small brass neck pivot — **no mouth, no glass/lamp head, no player mask, no flame or glow**.
- **Unmistakable silhouette beside Crumb (columns `395` & `397` at the start lamp):**
  - Crumb is round and broad in a pale oat floury apron with a **lopsided puffy baker's cap**.
  - **Peg** is **leaner and squarer-shouldered** (`0.72 × 1.42` Blocks inside the `1 × 2` cellar pocket) wearing a **flat-topped squared carpenter's cap/block-visor (`#7d694f`, L 53.3, `17.42` Slam) with a pencil tucked behind one ear**, a **dark leather carpenter's tool-apron (`#66503c`, L 44.9, `22.08` Slam)** over a **muted slate-blue workshirt (`#425a6b`, L 45.5, `28.28` Slam)**, and a short **wooden joiner's mallet (`#947652`, L 58.6, `13.06` Snare)** hanging in the apron loop (also their throw weapon).
- **Cellar pocket & quests (`ticket-peg.md`):**
  - **Knocking pocket (`77 × 154 px` at `77 px/Block`):** separate knocking forearm/mallet pivoted at the elbow socket, sweeping `-30°..44°` cleanly inside the `1 × 2` pocket behind the two fallen Timber Blocks with zero wall clip (same measured discipline as Crumb's pocket test).
  - **Bun quest (`ItemKind 137` warm `Bun`, `138` `Cold bun`):** warm `Bun` (`#c7ab6f`, L 75.2, `10.23` Snare) has a light warm crust and tiny rising steam curl; `Cold bun` (`#8f8a7a`, L 63.3, `14.43` Snare) is visibly cooler, duller grey-ochre with zero steam — unmistakable in the quick bar in colour and greyscale. During Peg's 4 s thank-you pause (`quest.bun.done`), Peg holds the bun slightly raised with both hands.
  - **Door quest (`help.door_frame`):** pale chalk mark (`#d8d4c4`, L 86.9, `14.37` Snare) drawn as crisp broken chalk carpenter's brackets framing the empty `1 × 2` doorway in Peg's room — clearly friendly, never cyan hook or danger hue.

### Timber furniture audit & Pass-2 spec (`Door`, `Table`, `Chair`, `Bed`, `Chest`)

- **Already done (do not duplicate in Pass 0 or Pass 1):** Pass 0 (`plain-blocks.json`, including widened flush shut door & open walk-through door) and Pass 1 (`art/first-world/stands.png`, drawn `door-shut`, `door-open`, `table`, `chair`, `bed`, `chest-1/-2/-3` at `160 px/Block`) already exist and pass `first-world.mjs check`.
- **Missing for Pass 2 (`timber-furniture.png`, `1024 × 512` BC7 at `160 px/Block`):** one quiet flat-plane matte set matching `flat-objects.png` (`Workbench`, `Lamp`) and clearly distinct from Nobody Home's crooked dark-oak **House furniture** ([painted-bosses-and-traps.md](painted-bosses-and-traps.md)):
  - **Material language:** joined warm pale pine/ash (`#9e7e58` / `#785c3e`, L 61.4 / 49.6, `10.92` Snare lit) with crisp dark `#0b111b` outer ink, neat **visible round wood-peg joints** (matching Peg's carpenter craft), and zero heavy iron straps (iron straps belong to House furniture).
  - **Pieces & footprints (identical to `stands.png` & `plain-blocks.json`):** `timber-door-shut` (`0.6 × 2.0`, full floor-to-top flush seal), `timber-door-open` (`1.1 × 2.0`, swung open with clear walk-through gap), `timber-table` (`2.0 × 0.9`, pegged trestle planks, crisp walkable top edge, zero tools so it never mimics `Workbench`), `timber-chair` (`0.8 × 1.2`, tall slatted ladder-back), `timber-bed` (`2.1 × 1.1`, low pegged headboard + slate quilt `#4e6c78` + pale pillow `#d6d1be`), `timber-chest-1/-2/-3` (`1.1 × 1.1`, shut / open with gleam / open empty).

### Peg & Timber furniture BC7 cut plan (`160 px/Block`)

| Sheet | Size (BC7 ×4) | Method | Parts & pivots |
|---|---|---|---|
| `peg.png` | `512 × 512` | Painted (`1536 × 1024` on `#ff00ff`) | `peg-body` (`0.72 × 1.42`, pivot bottom-centre), `peg-arm-knock` (elbow pivot, sweeps `-30°..44°` inside `77 × 154 px` pocket), `peg-mallet` (held/thrown prop, grip pivot), `door-chalk-mark` (`1.0 × 2.0` broken chalk doorway brackets, bottom-centre pivot). |
| `timber-furniture.png` | `1024 × 512` | Drawn or flattened script (`160 px/Block`, matching `flat-objects.png`) | `timber-door-shut`, `timber-door-open`, `timber-table`, `timber-chair`, `timber-bed`, `timber-chest-1/-2/-3` (all bottom-centre pivots matching `stands.png`). |
| Step-2 remaining bag icons (script) | `56 × 56` cells | Drawn by script (`bag-icons-2.mjs` style) | 7 remaining Step-2 item icons once added to sheets: `claim-ticket`, `other-boot`, `stamp`, `map-letter`, `returned-post`, `bun`, `cold-bun`. |

---

## 5. Painting order for the Artist (after side-land plants, Gulps and far views)

Once the Whitewood and Singing Dunes plants (`W4`, `D5`), Gulps (`W7`, `D7`) and far views (`W6`, `D6`) are finished, paint this brief's assets in **this exact order**:

1. **`#99` Peg (`peg.png`) — first:** every player meets Peg on the early step-2 loop right after Crumb, and Peg reuses Crumb's proven `1 × 2` knocking-pocket cut and lighting pipeline (`gulp-crumb-moves.md`), so it ships quickly with zero new animation risk.
2. **`#98` Night of Lost Things (`night-twins.png`, then `night-stall.png`) — second:** guaranteed on the 2nd Dim after Old Hush; paint the five twins, `CrossBoot`, `CrossUmbrella` and the five `stitch-0..4` marks first so dark-night calm-vs-cross and pair readability can be verified at game size, Dim lamplight and 1/3 greyscale before building the `6 × 6` behind-play stall.
3. **`#96` Lost Postman (`lost-postman.png`) — third:** walks inside the Night of Lost Things (and later Deep Halls); painting him together with his hostile/returned/dropped letters and freestanding `2 × 3` delivery door finishes the full Night cast in one consistent dark-night pass.
4. **Pass-2 Timber furniture (`timber-furniture.png`) & remaining 7 drawn bag icons — fourth (last):** Pass-1 drawn furniture in `stands.png` already works cleanly in rooms at `160 px/Block`, so upgrading Timber furniture to Pass 2 (`flat-objects.png` finish) and scripting the 7 item icons waits until all live characters and Event actors above are painted.

---

## 6. Verification gates (before merging any sheet built from this brief)

1. **Dark-night proof (`77 px/Block`, Meadow & City Dim + warm lamplight + 1/3 greyscale):** show all five calm twins beside `CrossBoot` and `CrossUmbrella` (with duplicate pairs wearing different `stitch-0..4` badges), the Lost Postman fighting vs following, and Peg standing beside Crumb at the start lamp — verifying calm vs cross, pair matching, and Peg vs Crumb at one glance without colour.
2. **Automated danger-colour & pocket checks:** every non-warning cut clears **≥ 8 OKLab × 100** raw, under 66-level and 132-level World lighting sweeps; warning tints keep ink intact with zero spill (`painted.md#tint-the-part-keep-the-ink`); Peg's `-30°..44°` knock arm clears the `77 × 154 px` pocket with ≥ 1 px margin.
3. **Open questions:** none — dark-night stitch marks, calm-vs-cross silhouettes, warning-token assignments (`Slam` for `CrossBoot`/`CrossUmbrella`, `Sweep` for `Lost Postman`'s letter fan, `thread` cyan for pullable lace/batted letters/homing address), Peg's silhouette against Crumb, and the Artist's painting order are all settled here.
