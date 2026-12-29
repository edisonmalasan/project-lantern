# What Unity must know about each picture

By the Artist, 2026-12-26, for the Lead Programmer and the Gameplay Programmer (S3). It goes with [first-world-sheets.md](first-world-sheets.md), which says what each picture is. **Nothing here has run in Unity.**

**In short: nobody clicks through any files.** One command copies the pictures and writes a `.meta` beside each, with all settings in it. Unity reads those by itself:

```text
node docs/design-system/tools/first-world.mjs copy game/Assets/Lantern/Resources 1
```

There is no importer in `game/Assets/Lantern/Editor` (only the build script), and none is needed. Points, cuts and layers are no import settings here: the game reads them from the lists while it runs.

## The same for every picture

| Setting | Value | Where it is said |
|---|---|---|
| Texture type | Default, not Sprite. `PictureSheet` cuts it while the game runs, so the Sprite Editor stays shut | `.meta` |
| Filter | Bilinear, with mipmaps, bias −0.5 | `.meta` |
| Compression | High Quality, which is BC7 on Windows | `.meta` |
| Read/Write | Off | `.meta` |
| Size not a power of two | Stays as it is | `.meta` |
| Pixels a unit | In the tables below. One Block is 1 unit | the list beside each sheet |
| Pivot | A point of its own for every part: `hingeX / width`, `1 - hingeY / height` | the list, read by `PictureSheet` |
| Mesh type | Full Rect | `PictureSheet` |
| Sorting order | In the tables below | `orders` in `first-world.json` |

These are the settings of `Drawn/signs.png`, which the game has already. The players in `Resources/Figures` stay uncompressed.

## Pass 1

*Max size* must not be smaller than the picture, or Unity shrinks it and every cut is wrong. *Plain numbers* means sRGB off.

<!-- pass 1: written by tools/first-world.mjs list -->
| File | Pixels | Pixels a unit | Cut | Wrap | Colour | Max size | Layer and sorting order | Light |
|---|---|---|---|---|---|---|---|---|
| `World/ground-stone`, `World/ground-hard`, `World/ground-silt`, `World/ground-rubble`, `World/ground-brass`, `World/ground-cold-iron`, `World/ground-frame` | 1280 × 1280 | 80 | not cut: repeats every 16 Blocks | Repeat | sRGB | 2048 | ground -60 | lit |
| `World/earth-cuts` | 1160 × 1160 | 72.5 | not cut: repeats every 16 Blocks | Repeat | sRGB | 2048 | ground -60 | lit |
| `World/ground-wall`, `World/ground-wall-built` | 1280 × 1280 | 80 | not cut: repeats every 16 Blocks | Repeat | sRGB | 2048 | back wall -100 | lit |
| `Drawn/ground` | 512 × 500 | 80 | by its list, 48 pictures | Clamp | sRGB | 2048 | ground -60, ground edge -50 | lit |
| `Drawn/marks` | 800 × 328 | 160 | by its list, 16 pictures | Clamp | sRGB | 2048 | on the ground -40, signs 6 | both, see `ownLight` |
| `Drawn/hand` | 1024 × 1148 | 160 | by its list, 50 pictures | Clamp | sRGB | 2048 | players 5 | own light |
| `Drawn/stands` | 1600 × 2520 | 160 | by its list, 82 pictures | Clamp | sRGB | 4096 | objects -70, signs 6 | both, see `ownLight` |
| `Drawn/icons` | 600 × 596 | 72 | by its list, 59 pictures | Clamp | sRGB | 2048 | signs 6 | own light |
| `Drawn/step-2-ui` | 896 × 576 | 112 | by its list, 36 pictures | Clamp | sRGB | 2048 | signs 6 | own light |
| `Drawn/traps` | 1100 × 1120 | 160 | by its list, 34 pictures | Clamp | sRGB | 2048 | objects -70, on the ground -40, mobs -30 | both, see `ownLight` |
| `Drawn/turf` | 512 × 312 | 80 | by its list, 16 pictures | Clamp | sRGB | 2048 | ground edge -50 | lit |
| `Drawn/edge-stone`, `Drawn/edge-hard`, `Drawn/edge-silt`, `Drawn/edge-rubble`, `Drawn/edge-ore`, `Drawn/edge-frame`, `Drawn/edge-soil` | 1024 × 452 | 80 | by its list, 52 pictures | Clamp | sRGB | 2048 | ground edge -50 | lit |
| `Drawn/edge-stone-mask`, `Drawn/edge-hard-mask`, `Drawn/edge-silt-mask`, `Drawn/edge-rubble-mask`, `Drawn/edge-ore-mask`, `Drawn/edge-frame-mask`, `Drawn/edge-soil-mask` | 1024 × 452 | 80 | at the places of its edge sheet | Clamp | plain numbers | 2048 | ground edge -50 | lit |
| `Drawn/edge-wall` | 1024 × 452 | 80 | by its list, 52 pictures | Clamp | sRGB | 2048 | back wall edge -90 | lit |
| `Drawn/edge-wall-mask` | 1024 × 452 | 80 | at the places of its edge sheet | Clamp | plain numbers | 2048 | back wall edge -90 | lit |
<!-- end -->

### Step 2 screen pictures

The [door card, umbrella, paints and walls](first-world-sheets.md#step-2-screens) use the drawn sheet `Drawn/step-2-ui` in pass 1. Keep it for step 2 on the canvas. Each box has a centre pivot and two source pixels per reference screen pixel. Set the canvas sizes to 48, 78, 56 and 56 respectively before applying the screen scale. Every part has `ownLight` and sorts with signs at 6.

## Pass 2

<!-- pass 2: written by tools/first-world.mjs list -->
| File | Pixels | Pixels a unit | Cut | Wrap | Colour | Max size | Layer and sorting order | Light |
|---|---|---|---|---|---|---|---|---|
| `World/stone-cuts` | 1160 × 1160 | 72.5 | not cut: repeats every 16 Blocks | Repeat | sRGB | 2048 | ground -60 | lit |
| `Drawn/objects` | 1088 × 216 | 160 | by its list, 5 pictures | Clamp | sRGB | 2048 | objects -70 | both, see `ownLight` |
| `Drawn/forge-3-painted` | 696 × 728 | 160 | by its list, 4 pictures | Clamp | sRGB | 2048 | objects -70 | both, see `ownLight` |
| `Drawn/icons-painted` | 392 × 112 | 56 | by its list, 14 pictures | Clamp | sRGB | 2048 | signs 6 | own light |
| `Drawn/stall` | 1136 × 352 | 160 | by its list, 5 pictures | Clamp | sRGB | 2048 | objects -70 | both, see `ownLight` |
| `Drawn/oak-wood` | 2696 × 760 | 77 | by its list, 3 pictures | Clamp | sRGB | 4096 | plants and trees -80 | lit |
| `Drawn/oak-swing-wood` | 1596 × 772 | 77 | by its list, 2 pictures | Clamp | sRGB | 2048 | plants and trees -80 | lit |
| `Drawn/oak-cuts` | 1576 × 1108 | 77 | by its list, 6 pictures | Clamp | sRGB | 2048 | plants and trees -80 | lit |
| `Drawn/clouds-cuts` | 1520 × 836 | 77 | by its list, 5 pictures | Clamp | sRGB | 2048 | clouds -140 | the day only |
| `Drawn/far-cuts` | 1448 × 692 | 77 | by its list, 4 pictures | Clamp | sRGB | 2048 | far hills -130 | the day only |
| `Drawn/middle-cuts` | 1488 × 724 | 77 | by its list, 4 pictures | Clamp | sRGB | 2048 | middle hills -120 | the day only |
| `Drawn/mill-cuts` | 1168 × 680 | 77 | by its list, 2 pictures | Clamp | sRGB | 2048 | middle hills -120 | the day only |
| `Drawn/hedges-cuts` | 1496 × 768 | 77 | by its list, 8 pictures | Clamp | sRGB | 2048 | hedges -110 | the day only |
| `Drawn/flowers-cuts` | 1288 × 928 | 77 | by its list, 12 pictures | Clamp | sRGB | 2048 | plants and trees -80 | lit |
| `Drawn/hazel-cuts` | 1512 × 704 | 77 | by its list, 8 pictures | Clamp | sRGB | 2048 | plants and trees -80 | lit |
| `Drawn/buried-cuts` | 1472 × 552 | 77 | by its list, 12 pictures | Clamp | sRGB | 2048 | ground -60 | lit |
| `Drawn/gulp` | 1024 × 704 | 200 | by its list, 17 pictures | Clamp | sRGB | 2048 | mobs -30 | lit |
| `Drawn/crumb` | 512 × 192 | 200 | by its list, 6 pictures | Clamp | sRGB | 2048 | mobs -30 | lit |
| `Drawn/hill-ram` | 1024 × 420 | 160 | by its list, 24 pictures | Clamp | sRGB | 2048 | mobs -30 | lit |
| `Drawn/crowcoat` | 1024 × 312 | 160 | by its list, 9 pictures | Clamp | sRGB | 2048 | mobs -30 | lit |
| `Drawn/dandelion-owlet` | 1024 × 152 | 160 | by its list, 10 pictures | Clamp | sRGB | 2048 | mobs -30 | lit |
<!-- end -->

### Forge 3

In pass 2 take the stove and its fire together from `Drawn/forge-3-painted`. In the World list use `painted-forge-3`, then one of `painted-forge-3-light-1` through `-3` at the same foot. Keep the existing three-frame timing. Only the light has `ownLight`. The [comparison](pictures/forge-3.png) shows both passes. The icon stays on the drawn sheet.

### Bag and quick bar

In pass 2, use `Drawn/icons-painted` for [these 14 Items](first-world-sheets.md#the-14-bag-icons). The World list uses the prefix `painted-icon-` and the sheet uses the same picture names as the saved Items, such as `stray-hand`. Leave other Items and the pictures in the hand and World as they are.

Show the whole 56 × 56 cell at 1:1 on `deep` (`#111c28`). Its 44 × 44 picture already has six clear pixels on every side. The pivot is (28, 28). Keep it still and undimmed (`ownLight`, signs 6). The frame shows selection and Rarity.

## The large grounds and their edges

- **Grounds and back walls** in `World` are no sprites. A Block shows the part that belongs to its place: `uv = place in the World / 16`. So the picture runs on over a Chunk's border.
- `earth-cuts` and `stone-cuts` have 72.5 pixels a unit. `PictureSheet` reads whole numbers only, but it never reads these two. With `uv = place / 16` nobody needs the number.
- **A mask** has no list. Its pieces lie at the same places as on the sheet of the same name without `-mask`. What red and blue mean: [the edges](../sandbox/look/step-1/README.md#the-edges).

## Which lies over which

`orders` in [first-world.json](art/first-world/first-world.json) has one number for each of `layers`. **This is my proposal; the Lead decides.** I kept to what the game has today:

- The players' fire is at −20, the thread at 4, the players at 5. These three stay. **All of the World is behind the fire,** so no Mob or thing hides a flame.
- The layers of the World are 10 apart. A thing of several parts counts up from its layer's number, in the order of drawing: the lamp −70, its light −69. **A Mob is one group** (`SortingGroup`), so its parts count among themselves.
- **Icons** in the quick bar and the bag are part of the screen (a canvas), not of the World, so their number counts only where one floats in the World.
- The aim frame is at 6: over the players, under the white of a hit (7) and the black of a fall (8).
- A Chunk's own four lists go from back to front in the same order: back walls, trees, other objects, Blocks.
- **Crumb's stall** is one thing on the layer of objects, and Crumb stands between its back and its front. `sets` in the list says how: −70 for the back, then up to −64 for the flame. So Mobs and players walk past in front of it.

## Light

- **lit:** the picture takes the light of its place, by [the rule in look.md](../sandbox/look.md#how-bright-a-picture-is-shown). That is the World's shader, and one material for all of it. A dark picture laid over everything would dim the flames too.
- **the day only:** clouds, hills and hedges are the view. They take the colour of the hour, but no lamp lights them and the dark of a cave is not laid over them.
- **own light:** drawn as it is in the file, with the ordinary sprite material. `ownLight` says so for each part: flames, aim frame, icons.

The [Hill Ram](hill-ram-parts.md) is lit as a Mob. When it warns or strikes, apply [tint the part, keep the ink](painted.md#tint-the-part-keep-the-ink) to both draws of `horn`. Leave `ownLight` false on the sheet. Pass 2 copies its `motion` file to `Drawn/hill-ram-motion.json` beside the cuts. The motion reader and warning shader still need wiring in Unity.

The [Crowcoat](meadow-mob-moves.md#crowcoat) uses the same settings. Pass 2 copies `Drawn/crowcoat-motion.json`. Only the moving `hayfork` takes Sweep.

The [Dandelion Owlet](meadow-mob-moves.md#dandelion-owlet) uses `Drawn/dandelion-owlet-motion.json` in pass 2. Apply Slam to `claws` and both draws of `eye` during warning and swoop. The dark centres of the eyes keep their ink.

## Checked, and not checked

`node docs/design-system/tools/first-world.mjs check` compares the tables with the list, and makes sure that the orders go from back to front, that every setting can be written, and that no number (`guid`) is there twice or belongs to another file of the game.

**Only Unity can show** that it takes the `.meta` files as they are, how long the first import takes on 8 GB, and the real use of graphics memory. The first thing to look at there: click one file of `Drawn` and one of `World`, and compare them with the table.
