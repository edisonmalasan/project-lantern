# What the Whitewood and Singing Dunes need as paintings

By the Art Director, 2026-12-28, for [#81](https://github.com/edisonmalasan/project-lantern/issues/81) and Step-2 side lands, under [decision 74](../decisions.md) and [style.md](style.md). Structure follows [painted-meadow.md](painted-meadow.md) and [painted.md](painted.md). [Ground pictures and measurements](#6-the-ground-at-game-size) are ready for art review. Nothing here has run in Unity.

**Sources:** [lands-look.md](../sandbox/lands-look.md) (mood, landmarks and daylight multipliers), [lands-table.md](../sandbox/lands-table.md#what-grows-in-the-whitewood-and-the-singing-dunes-exactly) (exact plants, cactus prick box and `#81` birch ruling), [creatures-whitewood.md](../sandbox/creatures-whitewood.md#frost-gulp), [creatures-dunes.md](../sandbox/creatures-dunes.md#sand-gulp), `game/Assets/Lantern/Rules/BlockType.cs`, `WallType.cs`, `ObjectType.cs`, and [plain-blocks.json](plain-blocks.json).

**The rule behind both lists:** code owns every Block's cut, edge line, slope, crack, aim frame, sky gradient, weather streaks and lighting; painting supplies calm repeating surfaces (16 × 16 Block squares), scenery landmarks, plants and multi-part Mobs. Every sheet side divides by 4 for Unity BC7 compression. Every non-warning pixel at `alpha >= 0.5` clears **Slam** (`#f3443b`), **Sweep** (`#e950b1`), **Toll** (`#c390ff`) and **Snare** (`#fe7d1d`) by **at least 8 in OKLab × 100**, both raw and under each land's Bright/Dim daylight and warm lamplight (66-level and 132-level World light sweeps).

---

## 1. The Whitewood (west of the Long Meadow)

**Mood:** quiet, crisp, sparkling — beautiful before it is dangerous. Known at one glance in greyscale by **long rounded snow slopes, razor-straight ice ledges, slim pointed fir cones, and a vertical frozen waterfall curtain** between two far cliffs.

**Tree ruling ([#81](https://github.com/edisonmalasan/project-lantern/issues/81), 2026-12-28):** **`Fir`** (`ObjectKind.Fir`, 6–12 Blocks tall, standing on `Snow` or `FrozenSoil`) is Whitewood's **sole playable tree**. Bare birches and frozen berries have no `ObjectKind` or drop and appear only in distant background layers if drawn at all.

### Whitewood hex palette & OKLab safety

All swatches below were measured against `tokens.json` dangers both unlit (`raw`) and across all Bright (`0.80, 0.86, 0.92`) + Dim (`0.27, 0.37, 0.54`) + warm lamplight (`1.21, 0.97, 0.73`) multipliers (`lit`, `Full = 1.25` for Blocks/objects, `0.90` for back walls, `1.0` for sky/far planes). Minimum allowed is **8**.

| Role / C# kind | Hex | OKLab L | Raw min | Lit min | Rule |
|---|---|---:|---:|---:|---|
| Sky day top → horizon | `#94b7d4` → `#e5e2d5` | 76.4 → 91.2 | 14.41 (Toll) | 14.10 (Toll) | Cool winter opening; never clipped `#ffffff` so Tallow's flame and white signals read first |
| Sky night top → horizon | `#122042` → `#3a5e82` | 25.2 → 47.1 | 30.33 (Sweep) | 30.80 (Sweep) | Deep starry blue; ground and Mob silhouettes remain readable above ground |
| Northern light (high sky only) | `#76c4a4` | 76.1 | 23.80 (Toll) | 22.36 (Snare) | Slow soft ribbons confined to top quarter of night sky; never behind hooks or players |
| Far mountains / far firs | `#b7cbd9` / `#7a9ab3` | 83.1 / 67.1 | 16.32 (Toll) | 15.28 (Toll) | 55–70% haze, zero dark ink outlines |
| Far frozen waterfall | `#cce0eb` | 89.5 | 21.62 (Toll) | 15.21 (Toll) | Vertical pale curtain framed by `#7a9ab3` cliff shoulders on plane 2 |
| `BlockKind.Snow` (`n`, Loose) | `#cad9e4` | 87.7 | 20.26 (Toll) | 14.74 (Toll) | **No white-out:** fill capped below L 88; broken top edge `#e6eff5` (L 94.7, lit 13.16), blue underside shadow `#90adc4` (L 73.4, −14.3 L), deep sink `#1c3047` (L 30.4) |
| `BlockKind.FrozenSoil` (`z`, Firm) | `#556573` | 49.9 | 27.70 (Sweep) | 24.62 (Slam) | **−37.8 L** darker than `Snow` so Soft vs Firm reads immediately in greyscale; solid top `#7d909e` (L 64.3, lit 17.14), underside `#374450` (L 38.0) |
| `BlockKind.Ice` (`I`, Firm, slippery) | `#578cad` | 61.6 | 19.78 (Toll) | 18.53 (Toll) | **No snow cap where you slide:** hard straight top edge + long diagonal white-blue gleam `#d4ebf4` (L 92.6, +31.0 L over fill, lit 13.77); sinks to `#16314a` |
| `BlockKind.ClearIce` (`j`, Shell) | `#88bdd4` | 76.9 | 16.24 (Toll) | 16.13 (Toll) | Translucent glassy cut panes (`letsLightThrough: true`), crisp thin diagonal gleam, dark `#0b111b` outer edge |
| `WallKind.FrozenSoil` | `#293440` | 32.0 | 39.75 (Slam) | 40.22 (Slam) | **−17.9 L** behind `FrozenSoil`; no ink outline, no lit top, `Full = 0.90` |
| `ObjectKind.Fir` (needles / lit / trunk) | `#2f5663` / `#4d7b85` / `#4b3a33` | 43.0 / 55.4 / 36.5 | 25.73 (Toll) | 24.44 (Toll) | Deep cool blue-spruce mass with snow-loaded upper boughs (`#cad9e4` / `#90adc4`) |
| `ObjectKind.FrostMint` (leaf / frost rim) | `#4c8882` / `#b6d5d6` | 58.4 / 85.1 | 20.30 (Toll) | 16.83 (Toll) | Three serrated teal leaves with pale frosted tooth edge; matches bag icon `frost-mint` |

**White-out and player readability guards:**
- Keep `Snow` fill at or below **L 88** (`#cad9e4`) and snow overhangs capped at **0.3 Block** (`lands-look.md`).
- Players keep their closed `#0b111b` outer ink line everywhere over snow and sky; in full Whitewood daylight, player ambient glow drops to **25%** (`README.md#the-players-mask-flame-and-hands`) so it never reads as grey dirt on bright snow.
- Pale Whitewood Mobs (including `FrostGulp`) must carry a cool blue underside shadow at least **15 L darker** than `Snow` (≤ L 72, e.g. `#7e9fb8` or deeper) plus a closed `#0b111b` outer outline so they never melt into drifts.
- Blizzard/snowfall uses at most 60 slow flakes in view, behind players/Mobs/warnings; storms fade distant planes only and **never** obscure the walking edge, `Ice` gleam or hooks.

### Whitewood sheet plan (BC7 multiple-of-4)

| # | Asset / C# name | Source & export | PPU | Packing & code role |
|---|---|---|---:|---|
| W1 | `Snow` (`n`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` (`16 × 16` Blocks) | 72.5 | Seamless 4-way wrap; code draws rounded snow edge, broken pale top and hanging icicles (≤ 0.3 Block) |
| W2 | `FrozenSoil` (`z`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` | 72.5 | Seamless 4-way wrap; darker cool pass also serves `WallKind.FrozenSoil` |
| W3 | `Ice` (`I`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` | 72.5 | Angular planes around L 53–71, thin blue stress cracks and glints below L 72. Code draws the straight top and `#d4ebf4` gleam to mark the slippery edge. |
| W4 | `Fir` (`ObjectKind.Fir`) | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet `<= 1024 × 1024` | 160 | Separate trunk segments, stump, and 5 stacked pointed snow-laden bough tiers so code builds 6–12 Block firs and drops 1–2 cones when felled at the foot |
| W5 | [Frost mint](#frost-mint-and-the-whitewood-scenery) (`ObjectKind.FrostMint`) & surface props | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet `1016 × 916` | 160 | 3 serrated frost-mint clumps (1 × 1), 2 snow boulders, 3 pebbles, 3 roots and 3 bare birches on plane 3 |
| W6 | Far frozen waterfall & winter ridges | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet | 80 | Plane 1 mountains, plane 2 cliff-framed frozen waterfall curtain, plane 3 far fir band |
| W7 | **`FrostGulp`** (Mob, day) | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet `<= 1024 × 512` | 160 | Multi-part cut sheet using the `gulp-crumb` / `hill-ram` motion pipeline (parts listed with prompt below) |

---

## 2. The Singing Dunes (east of the Long Meadow)

**Mood:** wide, golden, a little grand; old jokes on old stones. Known at one glance in greyscale by **long smooth sweeping dunes with one sharp shadow crest, tall pale giant ribs against the sky, upright 1 × 3 cacti, palms at water holes, and flat-layered sandstone**.

### Singing Dunes hex palette & OKLab safety

All swatches below were measured against `tokens.json` dangers both unlit (`raw`) and across all Bright (`0.92, 0.86, 0.74`) + Dim (`0.32, 0.37, 0.52`) + warm lamplight (`1.21, 0.97, 0.73`) multipliers (`lit`). Minimum allowed is **8**.

| Role / C# kind | Hex | OKLab L | Raw min | Lit min | Rule |
|---|---|---:|---:|---:|---|
| Sky day top → horizon | `#67adc0` → `#ede4c8` | 70.8 → 91.9 | 17.89 (Toll) | 15.12 (Snare) | Pale turquoise heat sky to warm cream horizon; **never orange or red sunset** (dusk shifts through pale peach-cream into dusty blue) |
| Sky night top → horizon | `#1b2350` → `#57648c` | 27.7 → 50.9 | 25.96 (Sweep) | 25.91 (Sweep) | Cold desert night after hot day; dark cool ridges keep pale bone/sand silhouettes readable |
| Far dunes (plane 1–2) | `#d4bd88` | 80.5 | 15.35 (Snare) | 11.49 (Snare) | Long sweeping ridges with one crisp shadowed lee face; no ink outlines |
| `BlockKind.Sand` (`a`, Loose, falls) | `#c4ab72` | 75.0 | 13.03 (Snare) | 10.89 (Snare) | **Never more orange than this:** warm ochre-buff, broken grainy top `#e6dba9` (L 88.8, lit 13.18), lee shadow `#947c4f` (L 59.8) |
| `BlockKind.PackedSand` (`A`, Loose, holds) | `#a88e5d` | 65.9 | 14.47 (Snare) | 10.04 (Snare) | **−9.1 L** darker than falling `Sand` with subtle horizontal wind-packed bands; broken top `#cab382` (L 77.5, lit 11.16) |
| `BlockKind.Sandstone` (`u`, Firm) | `#80664a` | 52.9 | 20.96 (Slam) | 16.88 (Slam) | **−13.0 L** darker than `PackedSand` and **−22.1 L** darker than `Sand`; solid top `#a38968` (L 64.6, lit 10.61), flat sedimentary courses, sinks to `#32241c` |
| `BlockKind.CutSandstone` (`U`, Firm, dressed) | `#947b5c` | 59.9 | 18.39 (Slam) | 12.96 (Snare) | Plain weathered stone with a solid top `#b89f7d` (L 71.6, lit 11.30). A ruin wall can carry a separate carving. |
| `WallKind.Sandstone` | `#3b2c22` | 30.7 | 38.44 (Slam) | 38.50 (Slam) | **−22.2 L** behind `Sandstone`; cool-umber underground vaults, no ink outline, `Full = 0.90` |
| `ObjectKind.Cactus` & `Palm` fronds (base / lit) | `#4a7854` / `#87b07b` | 52.9 / 71.3 | 20.15 (Snare) | 19.01 (Snare) | Calm sage-desert green; cactus gets one tiny pale-cream flower (`#dfd7c0`, never red/orange) |
| `ObjectKind.Palm` trunk | `#6e543d` | 46.7 | 24.78 (Slam) | 20.37 (Slam) | Segmented ringed bark with broad underside shadow |
| `ObjectKind.Saltwort` (leaves / crystal) | `#6e8f7c` / `#dcd8c8` | 61.9 / 88.1 | 22.67 (Toll) | 15.35 (Snare) | Dusty blue-sage succulent tufts crusted with matte pale salt beads |
| Giant ribs (far landmark & near hooks) | `#dfd7c0` | 87.9 | 22.15 (Snare) | 14.23 (Snare) | Weathered pale bone curving out of dunes; near ribs stay behind play and carry cyan hooks cleanly |

**Anti-washout & Snare-safety guards:**
- Because Singing Dunes Bright daylight multiplies red by `0.92` and warm lamplight multiplies red by `1.21`, **every yellow-ochre surface drifts sharply toward Snare orange when lit**. Keep raw sand/sandstone fills desaturated (OKLab `C ≤ 8`) and never paint warm orange shadows — push shadow planes toward cool grey-umber (`#6e5a44` / `#32241c`).
- Loose falling `Sand` (`a`, broken grainy top + fine falling trickle) must always stay clearly lighter (**+9.1 L** over `PackedSand`, **+22.1 L** over `Sandstone`) so players spot unstable sand before digging or using the Big Spoon.
- **Cactus (`ObjectKind.Cactus`, 1 × 3 Blocks):** prick box is `0.6 × 2.5` (`lands-table.md`), smaller than the drawn 1 × 3 sprite so a full jump clears it unhurt. Draw spines as short dark `#0b111b` ticks only along the outer edge — never glowing, never orange/red, never mimicking a Snare or Slam tooth.

### Singing Dunes sheet plan (BC7 multiple-of-4)

| # | Asset / C# name | Source & export | PPU | Packing & code role |
|---|---|---|---:|---|
| D1 | `Sand` (`a`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` (`16 × 16` Blocks) | 72.5 | Seamless 4-way wrap; subtle wind ripples; code draws broken grainy top & falling trickle |
| D2 | `PackedSand` (`A`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` | 72.5 | Seamless 4-way wrap; deeper warm-ochre horizontal compacted layers (holds overhead, Big Spoon digs 3-wide) |
| D3 | `Sandstone` (`u`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` | 72.5 | Seamless 4-way wrap; flat stratified sedimentary beds; darker pass serves `WallKind.Sandstone` |
| D4 | `CutSandstone` (`U`) filling | Paint `1254 × 1254` square → tile `1160 × 1160` | 72.5 | Four-way wrap. Plain courses 1–1.3 Blocks high, matte bevels up to L 78. |
| D4 | Carved stones | Cut three stones from the first D4 into [one sheet](art/dunes-cuts/carvings-cuts.png) `512 × 512` | 160 | Place an occasional animal on a ruin wall. Each stone fits within one course. |
| D5 | `Palm`, `Cactus` (1 × 3) & `Saltwort` | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet `<= 1024 × 1024` | 160 | `Palm` (6–9 tall: curved ringed trunk pieces + swaying frond crown), `Cactus` (base, mid, top segments for Spot-by-Spot 1 × 3 regrowth + one pale cream blossom), `Saltwort` (1 × 1 salt-crusted succulent clump), dry thorn bush (prop only) |
| D6 | Far dunes & giant ribs | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet | 80 | Plane 1–2 sweeping sharp-crested dunes, giant curved bone ribs against sky (far silhouette + near rib arches carrying hooks) |
| D7 | **`SandGulp`** (Mob, day) | Paint `1536 × 1024` on `#ff00ff` → BC7 cut sheet `<= 1024 × 512` | 160 | Multi-part cut sheet using the `gulp-crumb` / `hill-ram` motion pipeline (parts listed with prompt below) |

---

## 3. Night-lighting rules (both lands)

1. **Exact daylight & darkness rows (`lands-look.md`):**
   - **Whitewood:** Bright `(0.80, 0.86, 0.92)`, Dim `(0.27, 0.37, 0.54)`. Cool `None` row `(0.066, 0.116, 0.143)` for `Snow`, `Ice`, `ClearIce`, `FrozenSoil`, `WallKind.FrozenSoil`; warm `None` row `(0.096, 0.102, 0.102)` for `Fir`, `FrostMint` and all Mobs.
   - **Singing Dunes:** Bright `(0.92, 0.86, 0.74)`, Dim `(0.32, 0.37, 0.52)`. Warm `None` row `(0.096, 0.102, 0.102)` for all sand, sandstone, back walls, plants and Mobs; cool `None` row only for water pools and salt crystals.
   - Green stays `0.86` (Bright) and `0.37` (Dim) everywhere so day/lamp handoff math is identical across lands. Borders cross-fade daylight and skies over ~25 Blocks while Blocks stay unmixed on a ragged border.
2. **Above ground vs underground:** Night is **never black** above ground — distant ridges, snow/dune crests and Mob outlines stay readable against the night sky (`#122042 → #3a5e82` in Whitewood, `#1b2350 → #57648c` in Dunes). True darkness begins only in roofed caves and underground vaults.
3. **Lamps and warnings at night:**
   - Warm lamplight (`1.21, 0.97, 0.73`) on Whitewood snow must cool slightly toward pale ivory rather than yellow-orange; run the full 66-level and 132-level World light danger checks (`>= 8` OKLab) on every exported sheet before passing.
   - On painted Mobs (`FrostGulp`, `SandGulp`), all attacks use **[Tint the part, keep the ink](painted.md#tint-the-part-keep-the-ink)** (`0.015..0.055` unlit luminance ramp into the danger token, `0.115..0.175` ridge glint, zero alpha growth, zero spill). The underside lights on descent. A hard [Frost Gulp slide](#7-frost-gulp-and-sand-gulp) keeps the teeth red for its first 2 Blocks or until it stops, whichever comes first.

---

## 4. Ready-to-run painting prompts (do not start until Producer unlocks painter)

All prompts below follow [style.md](style.md#what-stays-our-own): **no outside game, studio or character names, and no outside reference images attached.** Keep every non-warning pixel at `alpha >= 0.5` at least 8 from Slam, Sweep, Toll and Snare in OKLab × 100 (also under warm lamplight).

### W1–W3. Whitewood ground fillings (`1254 × 1254` seamless squares, no magenta)

- **W1 · `Snow` (`n`):**
  > Hand-drawn 2D side-view tileable packed snow texture filling the entire 1254 x 1254 square from edge to edge, no borders, no sky, no magenta, no text. Quiet matte winter snowdrifts seen straight from the side in cool pale blue-grey `#cad9e4` with broad soft shadow hollows of muted slate-blue `#90adc4` and a few crisp compressed drift seams. Keep overall brightness even across the whole square (never pure white `#ffffff`, no bright corners, no conspicuous landmark or repeating diagonal stripe). Soft neutral light from above-left. Broad flat painterly planes, quiet interior, no airbrushed gloss, no sparkles, no red, pink, violet or orange.

- **W2 · `FrozenSoil` (`z`):**
  > Hand-drawn 2D side-view tileable frozen earth texture filling the entire 1254 x 1254 square from edge to edge, no borders, no sky, no magenta, no text. Hard frost-bound winter soil seen straight from the side in cool dark slate-grey `#556573` with broad flat clods, subtle dark blue-grey `#374450` frost crevices and sparse hairline pale rime seams `#7d909e`. Even overall brightness across the whole square (no gradient, no dark corners, no conspicuous pebbles or landmarks). Soft neutral light from above-left. Broad quiet planes, minimal interior noise, no gloss, no red, pink, violet or orange.

- **W3 · `Ice` (`I`):**
  > Paint one seamless, tileable 1254 x 1254 square texture of the fractured interior of HARD SOLID BLUE GLACIER ICE, seen straight on in cross section for a side-view hand-painted 2D game. Fill the entire image with a single massive sheet of ice. Use crisp, graphic, straight-edged flat planes like fractured blue glass. Show irregular interlocking angular facets about 80 to 160 pixels across, some long and some squat, with abrupt steps in value along clean sharp edges. Give them varied orientations, including steep nearly vertical faces. Some internal planes overlap in translucent jagged slivers. Calm, flat, matte interiors, very little grain. Blue midtone #578cad, distinct shaded facets #356383, lighter facets #8ab9d0, OKLab L 48 to 76. Even the brightest glints are muted blue below L 80. Across these planes add a few thin, very distinct dull dark-blue #2c516b stress cracks, each a sharply kinked tapering hairline 2 to 4 pixels wide and 90 to 200 pixels long, a few with a tiny fork. Scatter them sparsely at different angles. Keep most facets unmarked. Keep the scale and average brightness even everywhere including the corners and centre. Match left and right edges and match top and bottom edges exactly for seamless tiling. No darkening at the edges, no focal point, no radial clusters, starbursts, diamonds, regular triangles, grid or outlines around every facet. No waves, ripples, water surface, mist, blur, soft streaks, bright slashes, white, sparkles, snow, scenery, figures, red, pink, orange, violet, border or text.

### W5. Frost mint and surface props

[The painting prompt](whitewood-words.txt#L36) puts three clumps at the top left, the rocks and roots below them and three bare birches on the right. [First painting](whitewood-frost-mint.png), 1536 × 1024, from text alone.

### D1–D4. Singing Dunes ground fillings (`1254 × 1254` seamless squares, no magenta)

- **D1 · `Sand` (`a`):**
  > Hand-drawn 2D side-view tileable dry desert sand texture filling the entire 1254 x 1254 square from edge to edge, no borders, no sky, no magenta, no text. Loose wind-drifted sand seen straight from the side in calm muted ochre-buff `#c4ab72` with gentle undulating horizontal wind-ripple bands of shaded ochre `#947c4f` and a few subtle pale cream-sand crests `#d9ca96` (keep saturation restrained, never orange). Even overall brightness across the whole square (no gradient, no dark corners, no stones or conspicuous landmarks). Soft neutral light from above-left. Broad quiet matte planes, minimal grain noise, no gloss, no red, pink, violet or bright orange.

- **D2 · `PackedSand` (`A`):**
  > Hand-drawn 2D side-view tileable compacted desert sand texture filling the entire 1254 x 1254 square from edge to edge, no borders, no sky, no magenta, no text. Firm wind-packed sand seen straight from the side in muted warm-tan `#a88e5d` with clear flat compacted horizontal strata and quiet umber shadow seams `#7d6640` (distinctly darker and firmer than loose sand, never orange). Even overall brightness across the whole square (no gradient, no dark corners, no landmarks). Soft neutral light from above-left. Broad flat matte planes, no gloss, no red, pink, violet or bright orange.

- **D3 · `Sandstone` (`u`):**
  > Hand-drawn 2D side-view tileable natural desert sandstone texture filling the entire 1254 x 1254 square from edge to edge, no borders, no sky, no magenta, no text. Stratified sedimentary desert rock seen straight from the side in quiet warm umber-sandstone `#80664a` with broad flat horizontal rock beds, crisp dark umber-ink bedding cracks `#32241c` and subdued sunlit upper ledges `#a38968` (never bright orange). Even overall brightness across the whole square (no gradient, no dark corners, no conspicuous landmark). Soft neutral light from above-left. Broad quiet stone faces with sharp cracks clustered along the horizontal beds, no gloss, no red, pink, violet or bright orange.

- **D4 · `CutSandstone` (`U`):**
  > Make one seamless, tileable 1254 x 1254 square painting of plain weathered dressed sandstone masonry for a side-view 2D game. A flat wall filling the entire square edge to edge, orthographic and viewed square on. Exactly fourteen horizontal courses of stone from top to bottom, each course about 89 pixels high, roughly six to eight stones across each row. The stones are low, long rectangles of varying width with softly chipped edges. Keep the courses straight and level, stagger the vertical joints irregularly. Opposite edges of the square continue into each other exactly, in both directions. Thin recessed dark umber mortar lines. Muted buff-umber sandstone faces #947b5c with subtle flat brush planes, quiet cool shadows and very narrow worn matte upper bevels #ad9678 below OKLab lightness 78. Restrained hand-painted detail, occasional small pits. Diffuse neutral light from above left, overall brightness even at centre and edges. No highlights, gloss, white ridges, deep shadows or heavy embossing. No animals, carvings, symbols, inscriptions, cracks spanning multiple stones, scenery, moss, border, text or magenta. No red, pink, violet or bright orange. Plain stone throughout.

### W7. `FrostGulp` (Whitewood day Mob — `1536 × 1024` on flat `#ff00ff`)

Parts separated by `>= 50 px`, facing right, at 160 px/Block final export (`creatures-whitewood.md#frost-gulp`): `jelly` (low flat milky-ice dome with cool blue underside shadow `>= 15 L` darker than snow, no smiling face or pointed slime tip), `eyes` (two small dark swimming eyes), `pond` (frozen oval skating pond inside the jelly with subtle concentric skate rings), `skater` (tiny thumb-sized bundled winter figure in dark coat & scarf leaning forward on skates — tilts toward the slide direction in code!), `tree` (crooked bare winter bank tree sticking cleanly out the top of the jelly), `cracks` (two small ice-crack overlays for hurt state), and `puddle` (flattened beaten ice puddle).

> Hand-drawn 2D side-view game sprite sheet on a flat pure magenta (#ff00ff) background, 1536 x 1024, seven cleanly separated pieces at least 55 pixels apart, facing right, no text, no ground shadow. Parts for a strange winter jelly creature that swallowed a frozen skating pond (no cartoon smile, no pointed teardrop tip, no white oval eyes).
> Top left: a low, wide, softly flattened dome of milky translucent pale-ice jelly (`#b4ccd9`) with a bold cool slate-blue pooled shadow along its lower half (`#6f92ad`, clearly darker than snow) and one short crisp pale highlight arc near the top left; empty inside with no face.
> Top centre: a small oval frozen ice pond seen slightly tilted (`#7fb0c9` with faint pale concentric skate scratch lines) that sits inside the jelly.
> Top right: a crooked gnarled bare winter tree (`#4b3a33` dark bark, two twisted leafless branches with tiny patches of snow `#cad9e4`) that sticks up out of the top of the jelly.
> Bottom row, left to right: a tiny thumb-sized bundled figure on ice skates leaning forward in a dark teal winter coat and muted scarf (simple dark silhouette with no bright face); two tiny separate round dark wandering eyes; two small jagged dark-blue ice-crack overlays; and a flat beaten ice puddle resting low on the ground.
> Tapered dark blue-black outer ink outline (`#0b111b`), heavier along undersides and tapering cleanly inside; broad quiet matte planes, single decisive shadow shape per piece, no glossy candy shine, no busy stippling, no red, pink, violet or bright orange.

### D7. `SandGulp` (Singing Dunes day Mob — `1536 × 1024` on flat `#ff00ff`)

Parts separated by `>= 50 px`, facing right, at 160 px/Block final export (`creatures-dunes.md#sand-gulp`): `jelly` (low translucent wet-sand dome with dark umber underside shadow, no smiling face or pointed tip), `eyes` (two small dark swimming eyes), `castle-base` (crenellated wet-sand wall & central keep inside the dome), `tower-1` and `tower-2` (separate removable sandcastle battlements/towers so each rebuild comes back with one fewer tower), `flag` (tiny weathered pale-teal pennant on a twig sticking out the top — travels through sand before resurfacing!), `spade-bucket` (tiny wooden bucket and spade neatly side by side for the idle/beaten joke), and `sand-heap` (dry fallen sand mound for collapse/beaten state).

> Hand-drawn 2D side-view game sprite sheet on a flat pure magenta (#ff00ff) background, 1536 x 1024, eight cleanly separated pieces at least 55 pixels apart, facing right, no text, no ground shadow. Parts for a strange desert jelly creature made of wet sand in clear jelly that swallowed a sandcastle (no cartoon smile, no pointed teardrop tip, no white oval eyes, no pyramids or real-world glyphs).
> Top left: a low, wide, softly flattened dome of clear wet-sand jelly in calm muted ochre (`#b89e68`) with a pooled umber underside shadow (`#6f5838`) and one crisp short pale-cream top-left reflection arc; empty inside with no face.
> Top centre: a stout wet-sandcastle central keep and battlement wall (`#a38754` lit, `#6c5534` shadow) with clean squared crenels and a tiny arched doorway.
> Top right: two separate narrow crenellated sandcastle side towers (slightly different heights, so they can be removed one by one as the creature weakens).
> Bottom row, left to right: a small crooked twig topped with a tiny muted slate-teal cloth flag (`#4d7b85`, clear of danger hues) that sticks up out of the castle; two tiny separate round dark wandering eyes; a miniature wooden sand bucket and tiny wooden spade resting neatly side by side; and a low crumbled dry-sand mound (`#c4ab72` with `#947c4f` lee shadow) for when it falls apart.
> Tapered dark blue-black outer ink outline (`#0b111b`), heavier along undersides and tapering cleanly inside; broad quiet matte planes, single decisive shadow shape per piece, no glossy candy shine, no busy stippling, no red, pink, violet or bright orange.

---

## 5. Pass criteria (before any side-land sheet enters Pass 2)

1. **Both lands verified at game size (`77 px/Block`) by day and by night**, with Wick, Reed, Tallow, Glim, a lamp, a hook, the Tether and the land's Gulp — plus greyscale and black-silhouette checks confirming Whitewood vs Singing Dunes vs Long Meadow read apart at one glance without colour.
2. **Danger-colour sweeps:** every non-warning pixel (`alpha >= 0.5`) clears **8** in OKLab × 100 across source, 66-level daylight + warm lamplight, and 132-level Bright/Dim World lighting; `FrostGulp` and `SandGulp` underside Slam warnings follow [painted.md](painted.md#tint-the-part-keep-the-ink) with zero spill.
3. **Whitewood & Dunes specific checks:** bare `Ice` gleams unmistakably beside `Snow` in colour and greyscale; `Sand` (falls), `PackedSand` (holds) and `Sandstone` (Firm) keep their stepped value gaps at 1/3 light; `Fir` is Whitewood's only cuttable tree; `Cactus` reads 1 × 3 with calm dark-ink spines (never warning-coloured).

## 6. The ground at game size

The pictures compare the fillings with the finished Meadow earth and turf, all four Lantern Spirits, a lamp, a hook and a Tether. They show Bright, Dim with a lamp, one third light in greyscale and the walking edge alone. The edge, depth shade and gleam belong to the scene. Each ground tile repeats at 1160 × 1160 px across 16 × 16 Blocks, 72.5 px per unit, fixed to the World. [Compare the Gulps on their ground](#7-frost-gulp-and-sand-gulp).

### Whitewood

[![Snow over frozen soil, bare ice and Meadow turf, 77 px per Block](pictures/whitewood-ground.png)](pictures/whitewood-ground.png)

[![Each Whitewood cut repeated three times across and down](pictures/whitewood-repeat.png)](pictures/whitewood-repeat.png)

Snow and frozen soil keep their first paintings. Snow tops out at L 87.61. Its hollows stay pale above the branching frost in the soil.

The [first ice painting](whitewood-ice.png) made stars at the joins. The [second](whitewood-ice-2.png) looked like rippling water in grey. The [third](whitewood-words.txt) has sharp changes of plane and five tapered stress cracks. In the 3 × 3 repeat the corners stay even. At 77 px per Block in one-third greyscale, the forked crack beneath Tallow cuts across two flat faces. The ice reads as solid even away from the bright surface gleam.

The cutter now uses 0.8× contrast around L 61.6, preserves the dark cores of the cracks and softens highlights above L 70. The same third painting now averages L 61.61. The first and 99th percentiles are L 53.05 and 70.51, a span of 17.46. The darkest crack reaches L 44.72 and the lightest sliver stops at L 71.31.

| Painting | Cut | Mean L | Full | ⅓ | Lamp | 66 | 132 | Wrap x / y |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| [W1 Snow](whitewood-snow.png) | [Snow](art/whitewood-cuts/snow-cuts.png) | 86.59 | 15.98 | 20.87 | 18.19 | 14.76 | 14.34 | 0.031 / 0.047 |
| [W2 Frozen soil](whitewood-frozen-soil.png) | [Frozen soil](art/whitewood-cuts/frozen-soil-cuts.png) | 49.86 | 18.21 | 30.56 | 20.02 | 16.09 | 17.10 | 0.108 / 0.154 |
| [W3 Ice](whitewood-ice-3.png) | [Ice](art/whitewood-cuts/ice-cuts.png) | 61.61 | 15.37 | 29.00 | 17.49 | 14.93 | 14.74 | 0.069 / 0.106 |

### Singing Dunes

[![Meadow turf, windblown sand, packed sand, bare beds and cut stone, 77 px per Block](pictures/dunes-ground.png)](pictures/dunes-ground.png)

[![Each Dunes cut repeated three times across and down](pictures/dunes-repeat.png)](pictures/dunes-repeat.png)

The two sands and bedrock keep their first paintings. The wind lifts long ripples on loose sand. Packed sand has flatter, darker bands. The bedrock splits along sharp ledges. The [second D4 painting](dunes-words.txt) gives Tallow a step of plain dressed stone. The 14 courses measure 1.13–1.19 Blocks between mortar joints. The brightest bevel reaches L 75.30.

| Painting | Cut | Mean L | Full | ⅓ | Lamp | 66 | 132 | Wrap x / y |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| [D1 Sand](dunes-sand.png) | [Sand](art/dunes-cuts/sand-cuts.png) | 75.29 | 12.77 | 18.82 | 10.31 | 10.02 | 9.98 | 0.120 / 0.142 |
| [D2 Packed sand](dunes-packed-sand.png) | [Packed sand](art/dunes-cuts/packed-sand-cuts.png) | 65.89 | 12.77 | 23.12 | 10.31 | 10.04 | 9.57 | 0.152 / 0.259 |
| [D3 Sandstone](dunes-sandstone.png) | [Sandstone](art/dunes-cuts/sandstone-cuts.png) | 52.68 | 12.99 | 21.94 | 10.55 | 10.16 | 9.97 | 0.253 / 0.412 |
| [D4 Cut sandstone](dunes-cut-sandstone-2.png) | [Cut sandstone](art/dunes-cuts/cut-sandstone-cuts.png) | 59.85 | 13.36 | 22.69 | 10.82 | 10.54 | 10.29 | 0.221 / 0.141 |
| [D4 First painting](dunes-cut-sandstone.png) | [Carved stones](art/dunes-cuts/carvings-cuts.png) | — | 12.92 | 21.65 | 10.51 | 10.02 | 9.86 | — |

At one third of linear light, mean L falls to 52.20 for falling sand, 45.69 for packed sand and 36.53 for rock. The cuts limit red in the warm planes and keep C at or below 7.71. Packed sand came closest to Snare under World lighting, at 9.57.

#### Three stones for ruin walls

[The cutter](tools/dunes-carvings.mjs) follows the mortar around the sleeping lizard, the bird wearing a bucket and the mouse carrying a pot in the first D4. It gives them the same sandstone colour and matte finish as the new wall. The bottom of the [game-size picture](pictures/dunes-ground.png) shows the three cuts at full size and on a wall. The sheet peaks at L 77.52. The closest colour to a danger under the 132 back-wall lights (Full 0.9) is 10.45 from Snare.

Use the [boxes and pivots](art/dunes-cuts/carvings-cuts.json) at 160 px per Block. Both count pixels from the top left of the sheet, with right and bottom edges excluded. Centre a carving on the face of an occasional wide stone and give it the light of the wall behind it. Leave the repeating material plain.

| Part | Size in pixels | Size in Blocks |
|---|---:|---:|
| `lizard` | 494 × 157 | 3.09 × 0.98 |
| `bucket-bird` | 433 × 156 | 2.71 × 0.98 |
| `pot-mouse` | 329 × 157 | 2.06 × 0.98 |

#### The plants, cut and put together

[![Firs of 6, 8, 12, 10 and 7 Blocks and a stump, by day and in the Dim](pictures/whitewood-plants.png)](pictures/whitewood-plants.png)

[![Palms of 6, 9 and 7 Blocks, cacti, saltwort, a thornbush and a stump, by day and in the Dim](pictures/dunes-plants.png)](pictures/dunes-plants.png)

W4 and D5 are cut from [the fir](whitewood-fir.png) and [the Dunes' plants](dunes-plants.png) into [one sheet](art/whitewood-cuts/plants-cuts.png) of 1024 × 1024 and [one](art/dunes-cuts/plants-cuts.png) of 1024 × 928, at 160 px per Block. The lists beside them ([fir](art/whitewood-cuts/plants-cuts.json), [Dunes](art/dunes-cuts/plants-cuts.json)) give the box and pivot of each part, and under `trees` every height with its parts from back to front. The game only has to draw them.

- **Fir, 6 to 12 Blocks:** a trunk, skirts of boughs and the tip. The skirts come again, mirrored and in other sizes. From 7 Blocks on a second trunk without roots stands behind the boughs.
- **Palm, 6 to 9 Blocks:** the trunk is cut along the ragged lips of its rings. From 8 Blocks on its middle comes twice.
- **Cactus, 1 to 3 Blocks.** Only the mature plant has a flower. It uses foot, middle and top. The blunt ribbed end (`cactus-one`) stands alone or on the foot at two Blocks. All three keep the full width into the sand. The cutter checks the packed pivots at 77 and 160 px per Block. Every row that can prick covers all 46 or 96 central pixels at half opacity or more, up to 1, 2 or 2.5 Blocks respectively.
- **Saltwort, the thornbush and both stumps** are single parts.

| Sheet | Full | ⅓ | Lamp | 66 | 132 |
|---|---:|---:|---:|---:|---:|
| Fir | 11.65 | 18.62 | 10.46 | 10.11 | 9.98 |
| Dunes | 12.91 | 17.46 | 10.24 | 9.76 | 9.82 |

Run `node docs/design-system/tools/side-plants.mjs whitewood` or `dunes` to check them, with `make` to cut them again, or `view` for the picture alone. [The Gulp comparison](pictures/side-gulps.png) uses the same ground.

#### Frost mint and the Whitewood scenery

[![Three frost mint clumps beside Wick, Reed and Glim in the Bright, in the Dim by a lamp and in one-third greyscale. The cuts and bag icon are below.](pictures/whitewood-frost-mint.png)](pictures/whitewood-frost-mint.png)

W5 uses [one transparent sheet](art/whitewood-cuts/frost-mint-cuts.png) and [14 boxes and pivots](art/whitewood-cuts/frost-mint-cuts.json), at 160 px per Block. The picture above shows each clump at 77 px per Block on snow or frozen soil. Look for three pointed leaves with a pale frost edge inside the ink, as on the bag icon.

- **Only the mint can be picked.** Draw one of `mint-1`, `mint-2` and `mint-3` for a single `ObjectKind.FrostMint`. Put its stem pivot at the bottom centre of its Spot. The leaning clump has its pivot left of centre. All three fit inside that Spot. Choose by World position so both PCs show the same plant when it grows back.
- **On a pick**, [Gather](../../game/Assets/Lantern/Rules/Gather.cs) gives one frost mint for one press. Hide the entire clump when the object goes. Show it again when [Regrowth](../../game/Assets/Lantern/Rules/Regrowth.cs) puts one there.
- **Scenery only.** Set a boulder's foot just inside the snow. Pin roots by their upper ends and pebbles by their centres inside frozen soil. Clip them to the ground as it is dug. Put the three birches on plane 3 with the sky haze. They have no collision, chop or drop.

| Sheet | Full | ⅓ | Lamp | 66 | 132 |
|---|---:|---:|---:|---:|---:|
| W5, all 14 cuts | 11.56 | 18.71 | 13.76 | 10.93 | 10.81 |

The closest danger was Toll. Two extra 132-light sweeps over the whole sheet gave 10.81 with the cool ground light and 12.49 at plane 3 brightness. The cutter uses the green channel against magenta to keep the narrow birch twigs. No pink or pale fringe remained.

Run `node docs/design-system/tools/side-plants.mjs frost-mint` to check the exported files. Append `make` to cut and draw again or `view` to rebuild [the picture](tools/frost-mint-view.mjs) alone.

#### Art Director verdict on W4, W5 and D5, 28 December

[![The same plants and players in Bright, Dim with a lamp and one-third grey, at 77 px per Block](pictures/side-plants.png)](pictures/side-plants.png)

| Sheet | Verdict | At game size |
|---|---|---|
| W5 · Frost mint and scenery | **PASS** | I can find all three clumps at a glance. Even the leaning one below Reed's hook has three separate leaves on a stem. The frost follows the teeth inside the ink. Only the hook has a bright centre and a ring. The leaves stay distinct in grey, with no glow or warning shape. The boulders are blunt, the birches fade into the sky and the buried roots stay below the walking edge. |
| W4 · Fir | **PASS** | The pointed crown and snow shelves identify the tree in grey. The shadow below each shelf keeps the snow separate from the ground. Wick's face and flame still lead. |
| D5 · Palm, saltwort and dry bush | **PASS** | The warm brown trunk stands clear of the sand without pulling attention from Glim. The low fan of thick saltwort leaves reads apart from the bare twigs of the dry bush in all three rows. Keep the bush behind play. |
| D5 · Cactus | **MEND the cuts** | The three-Block plant reads as prickly. Dark pairs of needles break the outline without a warning colour. On both shorter plants the flower narrows the outline well inside the area that hurts. |

**Cactus fix.** [Cactus.Overlaps](../../game/Assets/Lantern/Rules/Cactus.cs) reaches 2.5 Blocks up a mature plant and the full height of either shorter plant. At 77 px per Block the central 0.6 Block covers 46 pixel centres. At 21 px below the top of the one- and two-Block plants, only 23 of those 46 are solid. A player coming down beside the flower can be hit in clear air. The middle of each plant covers all 46. The bottom row tapers to 39 on all three.

Keep the mature top and blossom. For the two regrowth heights, cut a blunt ribbed end from the existing middle, with a pair of dark side needles near the top. Carry the full width down into the sand on all three. Leave the rules alone. Check every row of the prick box at the packed pivot, including the foot, before accepting the cuts.

Run `node docs/design-system/tools/side-plants.mjs frost-mint compare` for [the comparison](tools/side-plants-view.mjs) and the coverage count at alpha ≥ 0.5. All three packed sheets reproduced the light checks above with zero pink pixels detected. The nearest danger in the finished comparison was Toll at 9.64. These are stills. Moving light and jumping past regrowth remain untested. See the separate [Gulp checks](#7-frost-gulp-and-sand-gulp).

### Reading the measurements

Run `node docs/design-system/tools/side-ground.mjs whitewood` and `node docs/design-system/tools/side-ground.mjs dunes` to check the exported files. Append `make` to recut the original paintings and rebuild the pictures, or `view` for the pictures alone. [The cutter](tools/side-ground.mjs) distributes the colour difference over eight samples at each end and centres the field on its swatch. On D4 it drops two duplicate rows of mortar and moves the join to the middle of a course. [The comparison](tools/side-ground-view.mjs) uses unmirrored repeats reduced fivefold for the contact sheet.

The five light columns give the closest pixel to any of the four dangers in OKLab × 100. The minimum allowed is 8. Full is the exported colour. The next two use a third of linear light and the warm lamp. The last two test the 66 daylight and lamp combinations and the 132 Bright and Dim combinations from [the World lighting rule](../sandbox/look.md) with the land colours above.

Wrap gives the mean absolute change in L across each join. The check compares it with neighbouring pixels inside the picture. It also checks one pixel in from each end. In the first test a dark hairline ran through the ice because resizing counted clear space outside the painting. Correcting that coverage before joining the edges removed the line.

### Art Director verdict (2026-12-28, on `36121ce7`)

**Overall read:** Beside the finished Meadow earth and turf, both lands sit cleanly in the same quiet matte hand-painted language under [decision 74](../decisions.md) and [style.md](style.md). Snow, frozen soil and bare ice — and loose sand, packed sand and sandstone — step cleanly apart at game size, in Dim lamplight and at one third light in greyscale. All four Lantern Spirits, the lamp and the cyan Tether read first everywhere, and every tile clears all four danger colours by at least `9.57` (OKLab × 100) across the 132-light World sweep (visual Mob-warning proof still waits for `FrostGulp` and `SandGulp`). Five tiles pass; **W3** and **D4** need repaints for repeat and scale.

| Tile | Verdict | Exact reason |
|---|---|---|
| **W1 · `Snow`** | **PASS** | Calm matte snow below white-out (`L 86.59`, max `87.61`), seamless in 3 × 3 (`wrap 0.031 / 0.047`), and Wick's dark outline and flame read first over it in Bright, Dim and greyscale. |
| **W2 · `FrozenSoil`** | **PASS** | Clear −36.7 L drop below snow (`L 49.86`) with quiet interlocking clods and delicate frost seams that flow across tile edges cleanly and sit naturally at game size under snow, ice and depth shade. |
| **W3 · `Ice`** | **REPAINT** | In 3 × 3 the few oversized facets, dark edge pinch and razor-bright diagonal white slashes (`max L 92.52`) stamp an unmistakable 3 × 3 diamond-and-starburst grid; repaint with smaller, quieter angular facets at varied angles, no dark corner pinch, and gentler internal reflections (staying below `L 80` so code's top gleam leads). |
| **D1 · `Sand`** | **PASS** | Soft matte wind ripples (`L 75.29`, `C ≤ 7.71`) stay clearly lighter and looser than packed sand and sandstone at full and one third light (`52.20` vs `45.69` / `36.53`), with smooth unseamed flow in 3 × 3 and `≥ 9.98` from Snare. |
| **D2 · `PackedSand`** | **PASS** | Even, flat compacted horizontal bands (`L 65.89`) separate cleanly from loose sand above and sandstone below in colour and greyscale, with zero visible grid or landmarks across 3 × 3 and `≥ 9.57` from Snare. |
| **D3 · `Sandstone`** | **PASS** | Weighty matte sedimentary rock beds (`L 52.68`) with crisp dark horizontal cracks read unmistakably as Firm rock beside both sands in colour and greyscale (`36.53` at ⅓ light), with horizontal beds flowing cleanly across joins at game size. |
| **D4 · `CutSandstone`** | **REPAINT** | In 3 × 3 the three baked-in animals repeat as rigid wallpaper (nine identical lizards, bucket-birds and pot-mice) and at game size the carved bird is taller than Tallow on overly large 2-Block courses with bright embossed bevels (`max L 91.28`); repaint D4 as plain weathered dressed sandstone in smaller matte courses (~1–1.3 Blocks tall, bevels ≤ `L 78`) with no animals in the repeating tile, and move the carved animal jokes to a separate sparse prop/decal sheet placed sparingly on ruin walls (like `meadow-in-earth.png`). |

### Art Director verdict — repaints & carvings (2026-12-28, on `d9d49721`)

Only **W3**, **D4** and the new **carved stones** sheet were re-judged; **W1**, **W2**, **D1**, **D2** and **D3** remain **PASS** unchanged.

| Asset | Verdict | Exact reason |
|---|---|---|
| **W3 · `Ice`** (`whitewood-ice-2.png`) | **REPAINT** (try 3) | The second painting swung too soft: with a flat value span (`mean L 61.61`, `max L 68.51`), hazy diagonal brush strokes, no hard facet edges and no cracks, it reads in 3 × 3 and in one-third greyscale as rippling water or mist rather than solid ice (risking confusion with step-4 water). Repaint between try 1 and try 2: keep try 2's seamless smaller scale and no dark corner pinch, but restore crisp flat-edged angular fracture planes (`~L 48–76` contrast across planes, still keeping glints below `L 80` so code's top gleam leads) and a few thin, dull dark-blue stress cracks at varied angles so it reads immediately as hard solid ice without repeating as a starburst grid. |
| **D4 · `CutSandstone`** (`dunes-cut-sandstone-2.png`) | **PASS** | Fourteen calm matte weathered courses (`1.13–1.19` Blocks tall, `max L 75.30`, `C ≤ 6.53`, `wrap 0.221 / 0.141`, `≥ 10.29` from Snare across 132 World lights) read cleanly at game size under Tallow and tile smoothly in 3 × 3 with zero wallpaper landmarks. |
| **Carved stones** (`art/dunes-cuts/carvings-cuts.png`) | **PASS** | The sleeping lizard, bucket-bird and pot-mouse sit cleanly at `0.98` Block height (`max L 77.52`, `≥ 9.86` Snare across 132 World lights and `10.45` on back walls), matching the new matte sandstone and reading as quiet rare discoveries on ruin walls rather than repeating wallpaper. |

### Art Director verdict — W3 try 3 (2026-12-28, on `0ea08265`)

| Asset | Verdict | Exact reason & cutter target (no fourth painting) |
|---|---|---|
| **W3 · `Ice`** (`whitewood-ice-3.png`) | **PASS with cutter calming** | Try 3 reads unmistakably as hard solid glacial ice with clean joins (`wrap 0.122 / 0.143`) and readable stress cracks in one-third greyscale, never water. However, the cutter's `1.27×` contrast stretch makes the 3 × 3 repeat (`p1–p99` span `27.72 L`, `max L 77.30`) louder than snow (`4.11 L`) and frozen soil (`10.70 L`) and slightly cut-paper-like. Do **not** repaint; calm this painting in `side-ground.mjs` (replacing the `1.27×` stretch around `0.616` with ~`0.78–0.85×` and softly rolling off highlights above `L 70`) to hit: **mean `L 61.6 ± 0.2`**, **1st–99th percentile planes `L 52.5–54.0` to `L 69.5–71.0`** (total span **`16–18.5 L`**, roughly one-third calmer), **lightest slivers `max L ≤ 72.0`**, **dark stress cracks `min L ≤ 48.0`** (so cracks stay crisp in one-third greyscale), all five OKLab danger columns **`≥ 8`**, and wrap **`≤ 0.15`**. No further Art Director review needed once those numbers pass and the Producer checks the picture. |

## 7. Frost Gulp and Sand Gulp

[Compare all three Gulps beside Wick](pictures/side-gulps.png). The first four rows show rest, the warning and the fall at 77 px per Block in Bright, Dim, lamplight and one-third grey. The next two show the slide and the first rebuild. The last row pairs each painting with its silhouette at 160 px per Block.

| Mob | Painting and prompt | Nine cuts and their pivots |
|---|---|---|
| W7 · Frost Gulp | [Pond, skater and tree](art/side-gulps/frost-gulp-1.png) · [prompt](art/side-gulps/frost-gulp-1.txt) | [Sheet](art/side-gulps/frost-gulp-cuts.png) · [pivots](art/side-gulps/frost-gulp-cuts.json) |
| D7 · Sand Gulp | [Castle, flag and tools](art/side-gulps/sand-gulp-1.png) · [prompt](art/side-gulps/sand-gulp-1.txt) | [Sheet](art/side-gulps/sand-gulp-cuts.png) · [pivots](art/side-gulps/sand-gulp-cuts.json) |

### What the player sees

I followed [style.md](style.md) and [variety.md](../sandbox/variety.md) where the prompts left a choice. A low cluster of flowers, a crooked fork and a row of square towers with daylight under the pennant give the three Gulps different outlines. The fork bends away from the skater so the scarf, head and boots stay clear against the ice. A dark blue foot separates ice from snow. A band of wet brown sand separates the castle from loose sand. In the Dim, a small pale fleck catches the light inside each dark eye.

- **[Frost Gulp](../sandbox/first-lands-mobs.md#frost-gulp).** The skater circles the pond. During the 0.6 s warning, `FrostGulp.LeansTo(warns)` sets the lean for the whole attack. I chose 30° left or right, upright for soft. The leap takes 0.6 s on level ground. The red teeth show on the way down. For `MobAct.Slides` they stay through the first 2 Blocks after landing, at most. Clear them at 2, or sooner on stopping. A soft landing ends the danger at once. The skater hops over cracks when hurt and bows on the puddle when beaten.
- **[Sand Gulp](../sandbox/first-lands-mobs.md#sand-gulp).** The warning takes 0.6 s and the level leap takes 0.7 s. When the castle runs apart the heap stays where it fell. Only the flag moves during `MobAct.Flag`. Start the rebuild immediately if the flag has nowhere to go. In `MobAct.BuildsUp` the keep rises first, followed by the remaining towers over 0.8 s in all. Both acts clear the attack. The [Host](../../game/Assets/Lantern/Rules/WorldHost.Sand.cs) decides when they start.
- **Five towers.** I counted the keep as one and used each loose tower twice at different heights. Leave off one side tower per return, down to the keep. Beaten, it leaves the complete castle with its bucket and spade. The [pose code](art/side-gulps/motion.mjs) takes a cosmetic return count. [MobState](../../game/Assets/Lantern/Rules/MobsThere.cs) has no such count. A player joining late may see more towers if the picture counts only rebuilds seen locally. The number never decides a hit.

### Fit and checks

Both paintings use the [Meadow sheet](art/gulp-crumb/gulp.png) as their guide. The [cutter](tools/side-gulps.mjs) fits the paint between the old lobes and foot, retaining the jelly and eye alpha and pivots at 160 px per Block. Each jelly measures 217 × 153 px with its foot at (108.616, 151.208) from the upper left. The body in the rules stays 1.2 × 1 Block. The new parts use the flower spring, with the skater turning at the boot and the flag at the foot of the twig. Some gaps in the returned paintings are smaller than the requested 50 px. Separate boxes isolate the parts, including the two eyes. Each 544 × 256 sheet leaves 8 px between cuts.

| Closest danger, OKLab × 100 | Unlit | 66 daylight and lamp mixes | 132 World mixes | Underside L |
|---|---:|---:|---:|---:|
| Frost Gulp | 11.77 | 8.80 | 9.15 | 56.7–57.6 |
| Sand Gulp | 12.91 | 9.76 | 9.66 | 51.3–52.9 |

Snare came closest in each sweep. The limit is 8. I reduced warm colour strength on the Sand Gulp by 32% in linear light. Both Mobs take the warm `None` row, even on snow. The 132 mixes also pass with translucent paint at full strength. No bright fringe showed at the outer edge. The underside sample spans the middle half of each jelly at 89% of its height. The brightest part of that sample is 29 L below the snow tile’s mean of 86.59 for Frost and 22 L below the sand tile’s mean of 75.29 for Sand.

The [comparison](tools/side-gulps-view.mjs) checks all 53 keys of the 12 [Meadow moves](art/gulp-crumb/motion.mjs) for each Mob. The shared rim and underside masks take Slam red, with the pale line inside and the dark ink kept separate. The fall follows the actual leap, including one cut short by a wall. Across 36 Frost and 27 Sand renders, switching the signal on changed no alpha and no pixel outside the masks. With the signal off the nearest danger measured 9.40 and 10.11 respectively.

Run `node docs/design-system/tools/side-gulps.mjs check` to verify the saved sheets, pivots, colours, poses and picture rows. Use `make` on Windows to rebuild them or `view` to redraw the comparison alone. These are stills. Unity import, BC7 compression and movement in play remain untested.
