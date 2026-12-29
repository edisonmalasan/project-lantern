# Step-2 bosses and Step-3 traps: silhouettes, parts and warning rules

By the Art Director, 2026-12-28, for [#93](https://github.com/edisonmalasan/project-lantern/issues/93) (Nobody Home), [#74](https://github.com/edisonmalasan/project-lantern/issues/74) (Great-Uncle Gulp) and Step-3 traps (`3C.3–6`), under [decision 74](../decisions.md) and [style.md](style.md). **Art brief only: no painting or script build has started and nothing here has run in Unity.**

**Sources:** [traps.md](traps.md) (Pin organ & Trip thread model), [living-world.md](../sandbox/living-world.md#6-traps), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), [crooked-house.md](../sandbox/crooked-house.md), [creatures-meadow.md](../sandbox/creatures-meadow.md), [boss-fights.md](../sandbox/boss-fights.md), [uncle-weapons.md](../sandbox/uncle-weapons.md), [painted.md](painted.md), and `origin/feat/nobody-furnish` (`8a2da6c1`: `NobodyAttacks.cs`, `NobodySigns.cs`, `NobodyHouse.cs`, `WorldHost.NobodyFurnish.cs`).

**Shared art & signal rules across all three sections:**
- **Decision 74 look ([style.md](style.md)):** tapered dark blue-black outer ink (`#0b111b`), broad quiet matte planes (two main fills + one accent), zero glossy candy spots, zero outside names or reference images in painter prompts.
- **Warning-colour safety (OKLab × 100 ≥ 8):** every non-warning pixel (`alpha >= 0.5`) clears **Slam** (`#f3443b`), **Sweep** (`#e950b1`), **Toll** (`#c390ff`) and **Snare** (`#fe7d1d`) by at least **8** raw and across the 66-level and 132-level World lighting sweeps.
- **Fivefold warning readability:** every boss attack and trap warning announces itself by (1) silhouette/size change, (2) staged mechanical or body motion, (3) direction/zone mark, (4) dark `#0b111b` outer edge + pale inner line (survives greyscale and colour-vision tests), and (5) full-strength danger colour (`painted.md#tint-the-part-keep-the-ink` on painted parts: `0.015..0.055` unlit luminance ramp, `0.115..0.175` pale ridge glint, zero alpha growth, zero spill).
- **BC7 packing:** every sheet side divides by 4, with ≥ 4 px clear padding around every cut and zero clipped non-zero alpha on box edges.

---

## 1. Nobody Home (`#93`, Boss 3)

A 20 × 12 crooked meadow cottage (16 × 8 fight interior, `Boss.Number = 3`, `700` base HP) that behaves like a stray dog in every posture and a real house in every part (**no bird's legs** — it stands on four corner stones with root toes; [creatures-meadow.md](../sandbox/creatures-meadow.md#boss-nobody-home)).

### Silhouette & verified palette

- **Exterior (before waking, on victory, and walking):** crooked timber beams (`#4e3b2d`, L 36.9), pale weathered plaster (`#bfb7a1`, L 78.0, min 16.91 Snare), shaggy overhanging thatch fringe (`#6e6047`, L 49.6) falling over two warm windows (lit during the Dim), one pricked chimney-ear (smokes 180 s before Dim, `NobodyHouse.SmokesBefore`), and a long garden-path tail ending in a small wagging gate (`EMPTY` door sign flips to `COME IN` on victory).
- **Interior (16 × 8 room, fixed camera `S4`):** framed by 100 permanent `Frame` cells (`columns 0–1, 18–19` and roof/floor). Back-wall botanical wallpaper shifts smoothly between two states so players see which victory path is winning: **withering dull grey-umber** (`#4d4742`, L 40.2) as stove HP drops vs **blooming sage buds** (`#5c7c58`, L 55.1) as `CountedLight`, `CountedTable` and `CountedChair` complete.
- **Hooks vs warning lamp:** the two real cyan Tether hooks at `(6, 5)` and `(13, 5)` stay crisp and uncrowded (`Drawn/signs` `hook`). The swinging ceiling warning lamp at `(9, 6)` is scenery only — warm brass/ivory (`#cfc47a`), never cyan, never carrying a Tether ring.

### Exact code states (`origin/feat/nobody-furnish` @ `8a2da6c1`)

| Code state / enum | Visual rule & pivot | Warning / colour check |
|---|---|---|
| **Shutters** (`columns 0–1, 18–19`, rows `0–2`) | Heavy banded oak-and-iron storm shutters (`#5e4633` / `#2d353d`, 2 × 3 Blocks, unplaced `Frame`). Inside shows heavy iron crossbars; outside carries a quiet inward latch mark for friends walking in (`help.home_in`). Never solid black blobs. | Non-warning (`min 28.80` Slam) |
| **`NobodyPart.Door` (`1`)** — stove mouth at `(5, 0)` | Cast-iron stove (`4–5`, rows `0–1`, `#2d353d`) with hinged grated door (`audition-verdict.md` model 64: dark iron bars over warm ember `#d4c37d`, min 16.30 Snare). **Shut:** flat dark iron plate, invulnerable. **Open (`OpenAfterSlam` 1.2 s, `OpenAfterGust` 0.8 s, `OpenAfterCough` 2.5 s, `HeldOpen` +2 s):** door swings wide showing glowing pale-gold firebox + cyan Tether catch ring. | Tether catch uses cyan `thread` (`#63e2ff`), never danger colour |
| **`NobodyPart.Set` (`2`)** — sliding furniture set (`4 × 2`) | Two chairs flanking a heavy table (`c tt c`) anchored together as one rigid 4 × 2 piece (`pivot`: bottom-left of 4 × 2 footprint so `setLeft` maps 1:1). Top surface carries a crisp walkable light edge (carries riders unharmed as a moving Platform). | At rest: non-warning timber (`#5e4633` / `#8f6b50`). During `Gust`: leading front edge takes **Sweep pink (`#e950b1`)** |
| **`NobodyPart.GlowLight` (`3`), `GlowTable` (`4`), `GlowChair` (`5`)** | Driven by `NobodySigns.Glowing` and `Glow` (`0..1` over `NobodySigns.Seconds = 10`). Draws the **exact floor guard zone `S1`** from `Left` to `Right` (`X ± GuardReach` = `±2` Blocks at `Floor`) as a soft matte warm-gold floor light (`#cfc47a`, min 16.74 Snare) plus a rising warm aura behind the active furniture piece. **No ink outline, no warning teeth** — reads cleanly as friendly progress, never a hazard. | Warm gold `#cfc47a` / `#dfd49c` (`≥ 16` from Snare & Slam); never restarts glow on repeated updates |
| **`NobodyPart.CountedLight` (`6`), `CountedTable` (`7`), `CountedChair` (`8`)** | Drives `NobodySigns.Light`, `.Table`, `.Chair`, `.Visible` (`S2`): three small boss-bar signs (lamp, table, chair, matching `step-2-ui.png` shapes at 28 px) appear as soon as the first kind counts; each lights in warm gold when earned and blooms its matching interior wallpaper strip. | Quiet brass-gold on `#111c28` |
| **`NobodyPart.TippedLight` (`9`), `TippedTable` (`10`), `TippedChair` (`11`)** & **`TippedTurnLight` (`12`), `TippedTurnTable` (`13`), `TippedTurnChair` (`14`)** | Unguarded piece knocked over by `Gust`: sprite rotates **75° sideways** in place around its bottom-centre pivot `(X, Floor)` with a brief pale dust puff, staying tipped until `Gust` ends. On `TippedTurn*` (`12–14`), the floor guard light and rising glow **switch off immediately** while tipped and restart cleanly from 0 once stood back upright (`Glow*` resumes). | Zero danger colour |
| **`NobodyMove.Slam` (`0`)** | `1.0 s` warning, `0.15 s` hurt (`40` dmg). Ceiling/walls stretch upward slightly; **Slam red (`#f3443b`)** strip (`0.5` high) with dark `#0b111b` outline, pale inner line and upward teeth across `columns 2–17` floor **and** `0.5` above the top of `Set` (so riding `Set` is visibly warned!). | **Slam red** + fivefold read |
| **`NobodyMove.Gust` (`1`)** | `0.8 s` warning, `10 Blk/s` slide (`1.6 s` full trip or shorter resumed trip, `20` dmg). Ceiling lamp swings hard upwind, thatch bristles, **Sweep pink (`#e950b1`)** directional sweep bar + wind chevrons span the clipped remaining sweep corridor (`columns 2–17`, rows `0–1`), and the leading edge of `Set` takes ink-preserving Sweep pink. | **Sweep pink** + fivefold read |
| **`NobodyMove.Cough` (`2`)** | `0.7 s` warning, three `0.4`-wide soot balls from `(5.5, 0.5)` at `0° / 30° / 60°` (`9 Blk/s`, `5` Blocks far, `20` dmg). Stove door rattles in 4 jerks; **Snare orange (`#fe7d1d`)** 60° muzzle fan preview + dark soot balls ringed in Snare orange with pale inner core and `#0b111b` ink edge. Stove door swings open as the last ball clears (`0.56 s`). | **Snare orange** + fivefold read |
| **`NobodyMove.Fetch` (`3`, below half)** | `0.8 s` warning, `0.3 s` fall (`20` dmg), `2 × 2` strictly inside `columns 8–15` (never before stove): **Slam red (`#f3443b`)** 2 × 2 landing box with downward teeth + dark shadow growing under ceiling. Four distinct props (hen house first, then bench / barrel, then letter box): bench/barrel lose hit-outline tint while glowing/tipped (`S6`). | **Slam red** on drop; neutral timber/iron once landed |
| **Calm (`Sit`, request `63`) & Conversion (`S8`/`S9`)** | Active calm marker: soft pale-blue breath ring over the seated chair (2 s hold; spent seat shows a tiny folded cushion mark so players see it is used). Pending win (`Beaten`, `PartHealth = 1`, `S8`): quiet pale dashed house outline (`#c4d6d4`, matching `step-2-ui` broken outlines) over the 20 × 12 footprint until settled (`PartHealth = 0`, `S9`). | Non-warning pale neutral |

### Nobody Home BC7 part-cut plan (`160 px/Block`)

| Sheet | Size (BC7 ×4) | Method | Parts & pivots |
|---|---|---|---|
| `nobody-house.png` | `1024 × 1024` | Painted (`1536 × 1024` on `#ff00ff`) | Exterior cottage shell, roof thatch fringe, pricked chimney-ear, garden-path tail + wagging gate, `EMPTY` / `COME IN` sign, 2 × 3 oak-iron shutter (inside & outside faces), cast-iron stove body (`2 × 2`, pivot bottom-left `(4, 0)`), hinged stove door shut/open + firebox ember (`1 × 1`, pivot left hinge `(5, 0)`), swinging ceiling lamp (`pivot` top chain hook). |
| `nobody-props.png` | `1024 × 512` | Painted (`1536 × 1024` on `#ff00ff`) | `Set` (4 × 2 bound table + two chairs, pivot bottom-left), four `Fetch` props (`2 × 2`, pivot bottom-centre: `fetch-henhouse`, `fetch-bench`, `fetch-barrel`, `fetch-letterbox`), wallpaper floral bloom/wither overlays (`1 × 1` tileable trim), dust/soot puffs. |
| `house-furniture.png` | `1024 × 512` | Drawn or flattened script (`160 px/Block`, matching `stands.png` & `flat-objects.png`) | Six themed **House furniture** rewards crafted with House nails (`ticket-nobody-home.md` §8): `house-door-shut`, `house-door-open` (`1 × 2`), `house-table` (`2 × 1`), `house-chair` (`1 × 1`), `house-bed` (`2 × 1`), `house-chest-1/-2/-3` (`1 × 1`), `house-lamp` + `house-lamp-light` (`1 × 1`). Crooked cottage timber (`#5e4633` / `#8f6b50`) with forged iron nail-head straps (`#2d353d`) — clearly a set apart from plain Timber furniture while keeping identical footprints and room-check silhouettes. |

---

## 2. Great-Uncle Gulp (`#74`, Meadow Boss)

### Audit: what is already finished and approved (do not repaint or re-spec)

Before adding a single file for `#74`, keep everything already finished and passed in `docs/design-system/`:
- **Ordinary Gulp (`art/gulp-crumb/gulp.png`, `1024 × 704`, 17 parts, 200 px/Block):** **DONE & PASS (`bef34705`, [gulp-crumb-moves.md](gulp-crumb-moves.md)).** Its six swallowed garden pieces, wandering eyes, flattening rule and Slam-red toothed underside (`underInk`/`under`/`underPale`) are finished for the ordinary Mob.
- **Crumb & Crumb's stall (`art/gulp-crumb/crumb.png`, `art/first-world/stall.png`):** **DONE & PASS (`bef34705`, `fc782859`).**
- **Meadow Oak & Meadow landscape (`art/meadow-repaint-1/oak-cuts.png`, `art/meadow-cuts/`):** **DONE & PASS.** (Great-Uncle Gulp's swallowed `AppleTree` is its own distinct `ObjectKind.AppleTree` with top hook and apples, not the Meadow oak.)
- **Great-Uncle Gulp morph architecture (`painted.md#great-uncle-gulp-one-water-many-outlines`, `pictures/gulp-moves.png`):** **SETTLED & PASS (`596be28`).** Code owns the 16-point closed `#0b111b` outline (`no pale rim, no foam`) and all shape morphs (hill, tower `4.5 × 14`, pancake `18 × 3.5`, stretched clap `24 × 2`, ball, three little ones `3 × 2`, wave front `3 × 2` vs flat dull tail `≤ 1` high).

### Only what is still missing for Great-Uncle Gulp (`#74`)

Scale: **`100 px/Block`** for boss body & swallowed village-green props ([painted.md](painted.md#a-what-the-painter-delivers): bosses higher than 6 Blocks use 100 px/Block), **`160 px/Block`** for his four player weapons and `Soft Landing` cushion.

#### A. Pond water filling (`uncle-water.png`, `1024 × 1024` seamless tile, BC7)

- **Role:** unstretched repeating pond-water surface masked inside code's 16-point outline (drawn solid behind swallowed things, and at ~35% alpha in front so objects sit *inside* the water).
- **Palette:** deep translucent pond-green `#2b4d47` (L 39.2, min 35.41 Slam) sinking to `#1a3331` (L 30.0) in quiet dappled caustic pools — zero bright highlights, zero white foam, zero directional gradient so tiling across the `24 × 2` clap or `4.5 × 14` tower shows no seams.

#### B. Swallowed village-green props & garden cap (`uncle-inside.png`, `1024 × 1024` BC7 cut sheet at `100 px/Block`)

Painted in one or two `1536 × 1024` sheets on `#ff00ff`, neutral noon light, flat `style.md` planes, dark `#0b111b` ink:

| Part | Size (Blocks) | Pivot | Role & silhouette rule |
|---|---:|---|---|
| `uncle-cart` | `3.0 × 2.0` | bottom-centre | Weathered wooden hay cart (`#7a5c42`) with spoked wheel; bulges at 75% HP, becomes a 2-high step when pulled out. |
| `uncle-boat` | `4.0 × 1.5` (`ObjectKind.Boat`) | bottom-centre | Muted slate-teal rowing boat (`#637a78`, min 25.24 Slam) with flat gunwale top so it reads cleanly as a Platform/roof against pips when pulled out at 50% HP. |
| `uncle-apple-tree` + `uncle-apple` | `3.5 × 4.5` (`ObjectKind.AppleTree`) + `0.35 × 0.35` | trunk foot / fruit centre | Crooked orchard tree (`#4d7845` leaves, distinct from Meadow oak) carrying a clear upper fork for its cyan hook (`holdsThread: true`) and separate healing apples (dull muted rose-gold `#9e7366` / `#b5995b` — **never Slam red!**). |
| `uncle-cottage` + `uncle-empty-plot` | `5.0 × 4.0` + `8.0 × 5.0` (`ObjectKind.EmptyPlot`) | floor centre | Snug meadow cottage with quiet warm window glow and tiny *Back soon* window note (pulled out at 0 HP). Separate `EmptyPlot` doorstep, stub chimney and *Back soon* signpost on the green before the win. |
| `uncle-cow-sleep` + `uncle-cow-bubble` | `2.4 × 1.8` | centre | Sleeping cream-and-umber meadow cow (`#d9d3c3`, min 21.79 Snare) curled inside a thin translucent air bubble; floats free on defeat. |
| **Garden cap (floating top pieces)** | `eye-big` (`0.9`), `eye-small` (`0.65`), `weathercock` (`1.2 × 1.4`), `duck-1/-2` (`0.7`), `reeds-1/-2` (`1.1`), `duckweed-1/-2` (`1.4`) | base / centre | Ride on outline points. **Weathercock must show a clear rooster + directional arrow** pointing toward the flop direction (never a bare cross, per `painted.md`). Ducks stay level on top in every morph. |
| **Spit pips & pebbles** | `pip` (`0.4`), `pebble` (`0.45`) | centre | Dark seeds/stones; take **Slam red (`#f3443b`)** dark-outlined + pale-cored rim while falling (`0.3 s`). |

- **Great-Uncle Gulp warning-colour rules:**
  - **Flop belly underside, falling pips/pebbles, and ONLY the 3-Block front of the wave (`3 × 2`):** **Slam red (`#f3443b`)** with `#0b111b` outer ink, pale inner line and teeth (`gulp-red-edge.png` standard). The flat wave tail (`≤ 1` high) stays dull dark pond green with **zero danger colour** so players never dodge harmless water.
  - **Pullable bulge (`75% / 50% / 25%`):** shows the protruding stiff prop silhouette plus the cyan Tether target ring (`#63e2ff`) — never a danger hue.

#### C. Great-Uncle Gulp's four weapons & `Soft Landing` cushion (`uncle-weapons.png`, `512 × 512` BC7 drawn by script at `160 px/Block`)

Drawn in the exact flat two-fill dark-ink style of `hand.png`, `step-2-ui.png` and `icons-painted.png` (bag icons `44 × 44` in `56 × 56` cells when added to `icons-painted` / `icons.png`):

| Asset | Parts & pivots | Readability & colour rule |
|---|---|---|
| **`Stay There`** (Shot) | Hand tube (`grip`), pale-green jelly lump shot (`#699978`, `0.45`), flat wall-sticking jelly ring (`OnWall`, radial 2 s clock segments). | Neutral pond green (`min 22.96` Snare) — never cyan Tether or danger hue. |
| **`Ten Drops`** (Spark) | Hand spark cluster + single teardrop (`0.35`, white-tinted core + player-colour rim + `#0b111b` outline) scaled for `Big Spark` (`1.3×`). | Uses each player's own flame token (`wick`/`reed`/`tallow`/`glim`); clear of all four dangers. |
| **`Pond on a Stick`** (Steel) | Wooden handle (`grip` pivot) + **7 distinct morph heads** matching `PondHead` in `BlockType.cs` / `ObjectType.cs`: `Pond` (green lump), `Heavy` (squared stone masonry corner, `45` dmg), `Plank` (long wooden board reaching `3.0` Blocks), `Springy` (coiled brass mattress springs), `Round` (bark wheel that detaches & rolls `6` Blocks), `Sticky` (dripping viscous amber-ochre silt lump), `Shining` (pale-gold lantern core, `6`-Block light). | Every morph head tells its effect by black silhouette alone at 77 px/Block; `Shining` uses `#cfc47a` (≥ 12 from Snare). |
| **`Little Uncle`** (Flock) | Conductor baton + pale-green jelly Helper (`#699978`) wearing a **dark slate bowler hat (`#272f38`) and crisp dark moustache** in all **4 shapes**: `hill` (`1.2 × 1`), `guard` (`1 × 3`, tall chest-puffed stance), `bridge` (`3–6` stretchable flat Platform deck with centred bowler hat & moustache, walkable light top edge), `ball` (`1.5 × 1.5`, rotating bowler hat/moustache). | Bowler hat + moustache tie all four shapes together at one glance in colour and greyscale. |
| **`Soft Landing`** cushion | `3.0 × 0.45` flat matte pond-green jelly pad (`pivot` bottom-centre), dark `#0b111b` outer outline + subtle pale-green top bounce line (`#97bd9a`). | Clearly reads as a safe springy landing pad (`3 s`), zero warning colour. |

---

## 3. Four remaining Step-3 trap families (`3C.3–6`)

See [the four assembled mechanisms, their game-size pictures and timing](traps.md#step-3). The two pale lane guides and the steam arrow have their own light. They carry no danger colour. The small wax highlight and the brass are muted to keep their distance from Snare under a strong lamp.

**Drawn by script at `160 px/Block`** into a BC7-aligned sheet (`traps-step3.png`, `1024 × 512` max, matching [traps.md](traps.md) and `docs/design-system/tools/traps.mjs`). `Pin organ` and `Trip thread` are already finished and passed in `art/first-world/traps.png`.

**Shared Step-3 trap rules (from [traps.md](traps.md) & [living-world.md](../sandbox/living-world.md#6-traps)):**
- **Rest visibility (glint + dark wax):** every trap body is visible before triggering, carries one **small dark-red wax mark (`#6e2829`, OKLab `L 38.0`, `min 28.58` from Slam)**, and flashes the existing self-lit `trap-glint` **every 2 seconds** whenever a player is within **12.5 Blocks** (**20 Blocks** with *Good Eyes*).
- **Base materials:** muted brass (`#b3985b` / `#786238`, min 13.00 Snare), forged dark iron (`#3a4650` / `#222b33`, min 34.47 Slam), pale steel (`#94abb3`), matte steam (`#d2dde0`). All ordinary paint clears **≥ 11 OKLab** across daylight, 1/3 light and lamplight.
- **Disarm / pick-up:** every trap reads as a solid mechanical device a player can hammer up and place cleanly on a Block grid.

### Per-family silhouettes, fivefold warnings & part-cut list

| Trap (`living-world.md`) | Danger colour & timing | Fivefold warning & rest read | Parts (`160 px/Block`, pivot) |
|---|---|---|---|
| **1. `Spring plate`** (Trigger / launch, `0` dmg, throws `8` up or `10` sideways, `1 s` rest) | **Snare orange (`#fe7d1d`)** · `0.5 s` warning ("it clicks") | **Rest:** raised chamfered brass tread plate (`1.0 × 0.35`) over compressed steel coils + dark-red wax side rivet + 2 s `trap-glint` on plate lip. **Warning (0.5 s):** (1) plate cocks down flush onto frame, (2) side latch snaps open in 2 clicks, (3) steel coil stretches bright pale silver underneath, (4) `#0b111b` ink + pale inner chevron shows exact launch direction (up or sideways), (5) **Snare orange** lights the cocked chevron plate face. Launches to `1.4` Block reach (`spring-plate-fires`), then compresses over `1 s` rest. Floor or wall-rotated in code. | `spring-plate-ready`, `spring-plate-warn-1/-2` + `-light`, `spring-plate-fires`, `spring-plate-rest` (`pivot`: bottom-centre of mounting face) |
| **2. `Hour weight`** (Boulder, heavy `68` dmg, `3` wide, falls @ `20`, rolls downhill @ `8` up to `20` Blocks, once; lies there) | **Slam red (`#f3443b`)** · `0.9 s` warning ("the chain rattles") | **Rest:** vertical brass-and-iron clock chain hanging from ceiling to a heavy `3 × 2` dark-iron grandfather-clock weight cylinder with carved band grooves + dark-red wax shackle seal + 2 s `trap-glint` on shackle. **Warning (0.9 s):** (1) shackle pin jerks out in 3 ticks, (2) chain links rattle sideways, (3) weight drops `0.15` Block and trembles, (4) `#0b111b` ink + pale inner line frames the lower impact rim & vertical drop lane, (5) **Slam red** lights the underside impact teeth (and outer rolling rim while rolling @ `8 Blk/s`). Clears immediately to dull dark iron once stopped (`once; it lies there`). | `hour-weight-chain` (1-Block repeatable link), `hour-weight-shackle-ready/-warn-1/-2/-3`, `hour-weight-body`, `hour-weight-warn-rim` (`selfLit` Slam mask, `pivot`: body centre for clean rolling rotation) |
| **3. `Steam valve`** (Geyser, `34` dmg, jet `1 × 6` for `1.5 s`, pushes `6` + Wet, `4 s` rest) | **Sweep pink (`#e950b1`)** · `0.7 s` warning ("it whistles") | **Rest:** squat cast-iron housing (`1 × 1`) with heavy flared brass nozzle, side spoked handwheel (dark-red wax hub), quiet thin mist wisp + 2 s `trap-glint` on nozzle rim. **Warning (0.7 s):** (1) spoked handwheel spins 3 jerky quarter-turns, (2) pressure relief cap pops up & nozzle swells, (3) pale steam cone builds `1` Block out of nozzle, (4) `#0b111b` ink + pale inner chevron core outlines the `1 × 6` corridor, (5) **Sweep pink** tints the whistling nozzle core and active `1 × 6` pushing steam jet (`1.5 s`, animated 3-frame scrolling ribs). During `4 s` rest, wheel stops and faint grey cooling steam fades with zero danger colour. Rotated for floor/wall/ceiling in code. | `steam-valve-body`, `steam-valve-wheel` (`pivot`: hub centre), `steam-valve-warn-1/-2/-3` + `-light`, `steam-jet-1/-2/-3` (`1 × 6` tileable jet frames, `pivot`: nozzle mouth), `steam-wisp` |
| **4. `Popper mine`** (Explosives, heavy `68` dmg, `2.5`-Block radius, clears `3 × 3` ≤ hardness `2`, once; gone) | **Slam red (`#f3443b`)** · `0.9 s` warning ("the fuse") | **Rest:** squat riveted dark-iron dome (`0.9 × 0.65`) half-buried on the floor with a braided upright rope fuse, dark-red wax fuse collar + 2 s `trap-glint` on fuse cap (distinct from bag `popper` by wide bolted flange & ground-set profile). **Warning (0.9 s):** (1) fuse burns visibly shorter in 3 frames toward the dome with travelling spark, (2) riveted dome swells/pulses twice, (3) exact `2.5`-Block lethal circle draws with crisp dark-ink + pale-line ticks, (4) **Slam red** fills the pulsing dome collar and `2.5`-Block blast ring, (5) `1–2` frame burst flash (respecting `style.md` ≤3 flashes/s) + flying iron chips (`3–7` pieces) and smoke fade; mine is gone (`once; gone`). | `popper-mine-ready`, `popper-mine-warn-1/-2/-3` + `-light`, `popper-mine-ring` (or code circle with exact `2.5` radius), `popper-mine-burst-1/-2`, `popper-mine-chip` (`pivot`: bottom-centre of base) |

---

## 4. Verification gates (before merging any sheet built from this brief)

1. **Automated checks:** extend `traps.mjs check` and `hill-ram-check.mjs` so every non-warning cut clears **≥ 8 OKLab × 100** raw, under 66-level daylight/lamplight and under 132-level World light; confirm zero warning-tint spill outside intended parts (`painted.md#tint-the-part-keep-the-ink`).
2. **Greyscale & 1/3-light proofs:** inspect all three groups at game size (`77 px/Block`), 1/3 light, and greyscale beside Wick and Reed — verifying that Nobody Home's warm guard light (`#cfc47a`) never mimics a danger, Great-Uncle Gulp's wave tail stays dull while its 3-Block front pops, and all four Step-3 traps read their warning state by silhouette/motion alone without colour.
3. **Open questions:** none — all silhouettes, warning-colour assignments (`Slam` for impact/blast, `Sweep` for sustained slide/jet, `Snare` for launch/soot fan), pivots and BC7 cut layouts are settled here.
