# Plain coloured Blocks for the first Unity World

By the Art Director, 2026-12-26, for [the Unity half](../sandbox/unity-side.md) (`U4`) and [the fixed feel World](../sandbox/first-playtest-world.md). Machine-readable data: [plain-blocks.json](plain-blocks.json). Checker and renderer: [plain-blocks.mjs](tools/plain-blocks.mjs). **Nothing here has run in Unity.**

## Rules behind the palette

All names match `BlockKind`, `BlockShape`, `WallKind` and `ObjectKind` in `game/Assets/Lantern/Rules/` (`PinOrgan` and `TripThread` are tagged `step-3-traps`). All geometry uses **`rect`, `tri` and `line` primitives only** so Unity's chunk mesh builder can read [plain-blocks.json](plain-blocks.json) directly.

- **Soft and hard ground apart in colour, greyscale and 1/3 light:** `Loose` ground (`Rubble`, `Silt`, digs 2× faster, no Tether) sits at **L 56–59** (`39–41` at 1/3 light) with a **broken** top edge. Normal `Firm` ground (`MeadowSoil`, `Stone`, `HouseTimber`, `Timber`, `Brick`, hardness 1) sits at **L 41–48** (`29–34` at 1/3 light) with an **unbroken** top edge (`MeadowSoil` adds a `0.22` Block grass band when open to air). `HardStone` (hardness 3, refuses Scrap pick) drops to **L 30.9** (`21.5` at 1/3 light), and unbreakable `Frame` to **L 21.6**. Minimum greyscale gaps: **+11.5 L** (`+7.9 L` at 1/3 light) between Soft and Firm, and **+11.5 L** (`+7.9 L` at 1/3 light) between `Stone` and `HardStone`.
- **Back walls clearly behind:** Opaque back walls (`Stone`, `BuiltStone`, `BuiltTimber`, `BuiltBrick`, **L 26–30**) take **no outer `ink` edge**, **no lit top edge**, and lower maximum light (`Full = 0.9` vs. `1.25` for Blocks, following [look.md](../sandbox/look.md#how-bright-a-picture-is-shown)). Built walls carry faint low-contrast plank/course seams so rooms read as indoors without competing with dark player coats.
- **Edges where solid meets air:** Every solid Block draws a `2 px` `ink` (`#0b111b`) outline only on faces touching air, a lighter top edge only when open above, and a darker underside edge only when open below. Neighbours of the same kind merge cleanly; two different kinds meet at a subtle dark crack. Deep solid ground sinks smoothly toward `#080c14` past one Block in.
- **Platforms clearly to stand on:** One thin beam (`0.28` Block at the top of the cell, open air below) with the brightest wood top edge (`#c7a97e`, L 75.1), continuous across neighbouring Platforms with brackets and vertical ink caps only at open ends.
- **Ore seen in stone:** Crisp polygonal flecks (`BrassOre` **+24.7 L** warm brass in stone; `ColdIronOre` **+38.4 L** cool steel in hard stone) stay legible at 1/3 light and glint faintly in unlit caves.
- **Hooks and lamps found at once:** Both carry `selfLit: true` cores (`Hook` cyan diamond `#63e2ff` / `#b5efff`; `Lamp` bolted oil lantern with `#cfc47a` flame triangle) and soft local bloom so players locate them immediately in dark caves and by day.
- **Objects read without words:** `Door` (tall 1 × 2 panelled slab + brass knob), `Lamp` (bolted oil lantern + glowing flame), `Chest` (low teal box + overhanging lid + brass clasp), `Table` (clean 2 × 1 board + straight legs), `Chair` (tall backrest + low seat), `Workbench` (heavy 2 × 1 bench + stretcher + left vice + hanging steel saw), `Bed` (tall headboard + pale pillow + muted slate blanket), `Tree` (broad asymmetrical oak crown + bare hook limb).
- **Signal safety (OKLab × 100 ≥ 8):** Every hex colour in [plain-blocks.json](plain-blocks.json) stays at least **8** from all four danger colours (`tokens.json`) **and** all four players' flames (`tokens.json` and `mask-art.js`), both at full light (**min 8.32**, Lamp flame `#cfc47a` vs. Wick) and at 1/3 linear light (**min 16.42**, Hook core `#b5efff` vs. Reed). Restraint in saturation keeps the plain look calm and grounded per [style.md](style.md), never toy-like.

**Order, back to front,** as in [first-world.json](art/first-world/first-world.json): back walls, trees, other objects, Blocks, players. So the ground lies over the feet of what stands on it, and nothing jumps when the pictures come. The sheet's pictures below still draw objects over the ground.

## Pictures and self-check

Run `node docs/design-system/tools/plain-blocks.mjs both` from the repo root. `check` verifies all **24/24** marks of [first-playtest-world.md](../sandbox/first-playtest-world.md), C# enum names, primitive kinds, all OKLab distances and greyscale / 1/3-light gaps.

- [Whole 200 × 100 World](pictures/plain-blocks-world.png) (`1600 × 800`, 8 px/Block)
- [Oaks and 14-Block gap by day](pictures/plain-blocks-oaks.png) (`1920 × 1080`, 14 Blocks high, Wick and Reed)
- [Cave before and after the first lamp](pictures/plain-blocks-cave.png) (`1920 × 1080`, split unlit vs. lit chamber, Wick and Reed)
- [The two rooms and the patio](pictures/plain-blocks-rooms.png) (`1920 × 1080`, Room 8a edge, Room 8b ceiling gap and Patio 9, Wick and Reed)

**Cold-eye check at one-third size (640 × 360) and greyscale:** The first render exposed four faults — pyramidal pine-like tree crowns, blocky per-cell light/depth steps in the cave and soil, repeated middle brackets on multi-Block Platforms, and hard SVG glow bubbles around Wick and Reed in the dark. All four were fixed before this commit (broad asymmetrical oak crowns, bilinear per-pixel lighting and smooth Euclidean depth sink matching Unity's light texture, continuous Platform beams, `glow: 0` on dark-cave figures, and Reed stepped clear of the patio furniture). At one-third size in colour and greyscale, both players draw the eye first, hooks and lamps read at once, the unlit vs. lit cave shows clear BrassOre emergence, and every room and patio object tells itself apart without text. Real-time Unity lighting and live mesh edits remain untested.
