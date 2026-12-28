# Plain coloured Blocks for the first Unity World

By the Art Director, 2026-12-26, for [the Unity half](../sandbox/unity-side.md) (`U4`) and [the fixed feel World](../sandbox/first-playtest-world.md). Machine-readable data: [plain-blocks.json](plain-blocks.json) (game copy: `game/Assets/Lantern/Resources/PlainBlocks.json`, kept byte-for-byte identical). Checker and renderer: [plain-blocks.mjs](tools/plain-blocks.mjs). **Nothing here has run in Unity.**

## Rules behind the palette

All names match `BlockKind`, `BlockShape`, `WallKind` and `ObjectKind` in `game/Assets/Lantern/Rules/` (`PinOrgan` and `TripThread` are tagged `step-3-traps`). All geometry uses **`rect`, `tri` and `line` primitives only** so Unity's chunk mesh builder can read [plain-blocks.json](plain-blocks.json) directly.

- **Soft and hard ground apart in colour, greyscale and 1/3 light:** `Loose` ground (`Rubble`, `Silt`, digs 2× faster, no Tether) sits at **L 56–59** (`39–41` at 1/3 light) with a **broken** top edge. Normal `Firm` ground (`MeadowSoil`, `Stone`, `HouseTimber`, `Timber`, `Brick`, hardness 1) sits at **L 41–48** (`29–34` at 1/3 light) with an **unbroken** top edge (`MeadowSoil` adds a `0.22` Block grass band only when open to sky, per [turf.md](turf.md)). `HardStone` (hardness 3, refuses Scrap pick) drops to **L 30.9** (`21.5` at 1/3 light), and unbreakable `Frame` to **L 21.6**. Minimum greyscale gaps: **+11.5 L** (`+7.9 L` at 1/3 light) between Soft and Firm, and **+11.5 L** (`+7.9 L` at 1/3 light) between `Stone` and `HardStone`.
- **Bare soil in dug holes:** Where `MeadowSoil` meets open air above without open sky (dug holes with a back wall, or under a Platform, per [turf.md](turf.md)), omit `surfaceBand` and `top` and draw `bareTop` (`#8a6f56`, **+14.8 L** / **+10.3 L** at 1/3 light over soil fill) as a **broken** pale line (`bareTopStyle: "broken"`), plus the normal `ink` top edge. This keeps dug floors legible in shadow and separate from dressed `HouseTimber`.
- **Slopes and half Blocks (`Half`, `RisesRight`, `RisesLeft`, `CeilingRisesRight`, `CeilingRisesLeft`):** Floor slopes carry the Block's `surfaceBand` (if grown), light `top` (or `bareTop`), and `ink` clipped along the diagonal; ceiling slopes carry the darker `bottom` and `ink` along the diagonal. Multiply `ink`, `top` and `bottom` vertical drop by `lines.slopeScale` (`1.414`) on 45° faces so diagonal edges match horizontal line weight. `Half` Blocks (`0..0.5` high) carry top band/edge/`ink` at `y = 0.5`. Slopes and `Half` Blocks omit internal `marks` so nothing pokes outside the cut. **Face-coverage rule (no shining seams):** every Block checks each neighbour's covered interval on the touching face (`covers`); covered intervals draw no `ink`, `top` or `bottom` edge (only a `crack` where two different solid kinds meet).
- **Back walls clearly behind:** Opaque back walls (`Stone` `#272b2f`, `BuiltStone`, `BuiltTimber`, `BuiltBrick`, **L 26–30**) take **no outer `ink` edge**, **no lit top edge**, and lower maximum light (`Full = 0.9` vs. `1.25` for Blocks, following [look.md](../sandbox/look.md#how-bright-a-picture-is-shown)). Neutral charcoal `Stone` (`#272b2f`, −13.0 L behind `Stone` Blocks) stays cool in darkness and warms clearly under lamplight so lit pockets spill warm light out into dark rooms.
- **Platforms, ore, hooks, lamps and objects:** Platforms are a continuous `0.28` beam with bright wood top (`#c7a97e`, L 75.1) and end brackets only. Ore flecks (`BrassOre` +24.7 L, `ColdIronOre` +38.4 L) pop in stone. `Hook` and `Lamp` carry `selfLit: true` cores. Every object reads by silhouette alone: **shut `Door`** fills `0.03..0.97 × 0..2` (its `0.03` ink outline seals flush `0.00..1.00` with no sky sliver) with recessed panels and brass knob; **open `Door`** (`openShapes`) tucks a slim `0.20`-wide wood stile + pale bevel + brass knob on the left under a `0.14` top lintel, leaving `0.34..0.86 × 0..1.86` wide open to walk through by day or in a lit room.
- **Signal safety (OKLab × 100 ≥ 8):** Every hex colour stays at least **8** from all four danger colours (`tokens.json`) and all four players' flames (`tokens.json`, `mask-art.js`), both at full light (**min 8.32**, Lamp flame vs. Wick) and at 1/3 linear light (**min 16.42**, Hook core vs. Reed).

**Order, back to front,** as in [first-world.json](art/first-world/first-world.json) and `ChunkPainter.cs`: back walls, trees (`behind: true`), other objects, Blocks (with edges and grass), players. So the ground lies cleanly over the feet of what stands on it.

## For the programmer

New keys added to [plain-blocks.json](plain-blocks.json) (all `rect`, `tri`, `line` only; existing keys are untouched so current `PlainLook.Read` stays compatible):

1. **Open door — `objects.Door.openShapes`:** Optional shape list in the exact format of `shapes`, backed by the same `ink` outline when `edgeLine` is true. `ChunkPainter.PaintObject` draws `openShapes` when `it.IsOpen` is true and falls back to `shapes` otherwise.
   ```json
   "openShapes": [
     { "kind": "rect", "x": 0.14, "y": 1.86, "w": 0.72, "h": 0.14, "color": "#5c422c" },
     { "kind": "rect", "x": 0.14, "y": 0.00, "w": 0.20, "h": 1.88, "color": "#856242" },
     { "kind": "rect", "x": 0.28, "y": 0.06, "w": 0.06, "h": 1.76, "color": "#9c7858" },
     { "kind": "rect", "x": 0.34, "y": 0.94, "w": 0.10, "h": 0.12, "color": "#c2a35b" }
   ]
   ```
2. **Bare soil pale line — `blocks.<Kind>.bareTop` and `bareTopStyle` (`"broken"` | `"solid"`):** Optional colour and style used when `topStyle` is `"grass"` and the Block meets open air above (`openUp`) without open sky (`above != Sky`). Uses `broken` dash intervals when `bareTopStyle == "broken"`.
   ```json
   "MeadowSoil": { "top": "#8da852", "topStyle": "grass", "bareTop": "#8a6f56", "bareTopStyle": "broken" }
   ```
3. **Slopes and half Blocks — `shapes.<BlockShape>` (`Half`, `RisesRight`, `RisesLeft`, `CeilingRisesRight`, `CeilingRisesLeft`) and `lines.slopeScale`:** Each entry names its `fill` (`rect` or `tri`), its exposed `topFace` or `bottomFace` (`line`), `marks: false`, and `covers` (intervals `[lo, hi]` sealed on each touching side so neighbouring Blocks suppress `ink`, `top` and `bottom` on covered segments, drawing only `crack` if kinds differ). On 45° slopes, clip each strip inside the triangle by dropping/lifting vertically from the diagonal by `width * lines.slopeScale` (`1.414`) for `ink`, `top` and `bottom`.
4. **Slope grass band (`ChunkPainter.cs`):** Scale `surfaceBand` vertical drop on 45° floor slopes by `lines.slopeScale` (`1.414`, so `0.22 × 1.414 = 0.311` Block instead of `0.22`) — i.e., drop `|| band` in `ChunkPainter.Strip` — so sloped turf matches flat grass thickness without a step-down notch at the join.
   ```json
   "RisesRight": {
     "marks": false,
     "fill": { "kind": "tri", "points": [[0.0, 0.0], [1.0, 1.0], [1.0, 0.0]] },
     "topFace": { "kind": "line", "x1": 0.0, "y1": 0.0, "x2": 1.0, "y2": 1.0 },
     "covers": { "bottom": [0.0, 1.0], "right": [0.0, 1.0] }
   }
   ```

## Pictures and self-check

Run `node docs/design-system/tools/plain-blocks.mjs both [world-sheet.md]` from the repo root (defaults to `docs/sandbox/first-playtest-world.md`). `check` verifies the game copy matches byte-for-byte, all **24/24** World marks, C# enum names (`BlockKind`, `BlockShape`, `WallKind`, `ObjectKind`), primitive kinds, OKLab distances and greyscale / 1/3-light gaps. Pictures below were drawn from the updated World (`origin/feat/feel-world-2`, hooks over the way back, high ledge, glowing pocket under the right cellar):

- [Whole 200 × 100 World](pictures/plain-blocks-world.png) (`1600 × 800`, 8 px/Block)
- [Station 2 high ledge and natural slopes](pictures/plain-blocks-ledge.png) (`1920 × 1080`, 14 Blocks high, floor/ceiling slopes, Wick and Reed)
- [Station 4 oaks and 14-Block gap by day](pictures/plain-blocks-oaks.png) (`1920 × 1080`)
- [Station 7 cave before and after the first lamp](pictures/plain-blocks-cave.png) (`1920 × 1080`)
- [Rooms 8a/8b (open and shut doors) and Patio 9](pictures/plain-blocks-rooms.png) (`1920 × 1080`)
- [Station 10 right cellar and glowing pocket below](pictures/plain-blocks-pocket.png) (`1920 × 1080`, exact 8-way `Light.cs` spill)
- [Dug bare soil (`bareTop`) and `Half` Blocks](pictures/plain-blocks-dig.png) (`1920 × 1080`, dug pit in shadow & lamplight, bare soil under Platform, grown & bare `Half` steps, Stone `Half` beside full Stone)

**Cold-eye check at one-third size (640 × 360) and greyscale:** First pass caught two faults: unscaled `top`/`bottom` widths on 45° slopes let the diagonal `ink` swallow the light ramp highlight, and blue-heavy `Stone` back wall (`#1d252c`) stayed cold charcoal even under warm lamplight. Scaling slope `top`/`bottom`/`ink` by `slopeScale` (`1.414`) restored crisp ramps with zero shining seams against adjacent full Blocks; shifting `walls.Stone.fill` to neutral charcoal `#272b2f` let the warm glow from the pocket below spill visibly up the `(169..170, 32..34)` throat into the dark cellar floor. **Verdict on the pocket and ledge:** the glow from below truly pulls — walking the cellar floor at 14-Block camera height shows the warm-lit platform trapdoor, lit stone collar and throat glow right beside the Pin organ, with the pocket's lamp and cyan hook peeking up below; the high ledge with its lamp and overhead hook reads clearly as an unreachable perch waiting for a friend's Tether. Open doors read cleanly against sky and dark lit rooms alike, and bare dug soil's broken pale line holds cleanly in shadow. Real-time Unity lighting and live mesh edits remain untested.
