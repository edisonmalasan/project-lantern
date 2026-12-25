# The World maker for the first World: the exact spec

Ticket [#46](https://github.com/edisonmalasan/project-lantern/issues/46), for tests without Unity ([#58](https://github.com/edisonmalasan/project-lantern/issues/58)). Written 2026-12-23 by the Level Designer. Built as rules on `feat/world-maker`; **the changes of section 8 are not in that code yet.** Numbers are chosen, not played: change them here and in the tests together. The test Worlds of section 5 were run through a throwaway walker; the full maker has never run.

It follows [the World](world.md). Where this sheet differs, this one wins for the first World, and the difference is said in a line starting **Choice:**.

## 0. Words and coordinates

- `x` 0 to 399, left to right. `y` 0 to 119, **bottom to top**. A cell is one Block. Outside the World counts as solid.
- **Recipe:** every size, count and limit, as data. The first World is one recipe; the test Worlds use a smaller one. Nothing is written into the code as 400 or 120.
- **Plan:** what the maker notes besides the cells and saves with them: `surface[x]`, the reserved rectangles, the chambers, and the finds with their places.
- **Whole numbers only.** No decimals, no engine randomness, no order taken from a hash table.

| Letter | Cell | Solid | Thread holds | Scrap pick digs |
|---|---|---|---|---|
| `.` | air | no | no | – |
| `-` | platform (stand on, jump up through) | no | no | yes |
| `#` | stone | yes | yes | yes |
| `t` | timber wall | yes | yes | yes |
| `v` | brass ore | yes | yes | yes |
| `r` | rubble (falls when undercut) | yes | no | yes |
| `s` | silt | yes | no | yes |
| `W` | stone holding the buried Street Lamp | yes | yes | yes |
| `h` | hard stone | yes | yes | no |
| `i` | cold iron ore | yes | yes | no |
| `=` | boss frame | yes | yes | never |
| `E` | edge of the World | yes | yes | never |

Objects stand in an air cell and are never solid: `S` start, `L` lit lamp, `o` fixed hook (the thread holds it), `c` chest, `F` spare flame, `p` pot, `T` tree trunk, `H` Scrap heap, `B` old bed, `f` flat stone, `m` lampcap, `g` glowbud, `P` drain pipe mouth.

## 1. The steps, in order

**The seed** is a 64-bit number. Spaces at both ends of typed text are cut off first. Text then made only of digits is that number (too large: treated as text); any other text is its FNV-1a 64-bit hash of the UTF-8 bytes. No text: the game picks a number and shows it.

**Randomness:** SplitMix64. Each step of each attempt has its own stream, so a changed step does not shift the others. Its first state is `seed XOR (attempt × 0x100000001B3) XOR (step × 0x9E3779B97F4A7C15)`, wrapping at 64 bits. `range(a, b)` = `a + next() mod (b − a + 1)`, both ends included. Attempt counts from 0.

| Step | Does | Takes | Gives | Later steps may not |
|---|---|---|---|---|
| 1 Surface | Heights of the ground | recipe | `surface[x]` | change a height |
| 2 Ground | Fills edge, stone, hard band; air above the surface; layer border | surface | every cell | change the edge; raise hard ground above y 14 |
| 3 Reserve | Places Belfry, start, houses, two small rooms | surface | reserved rectangles | cut or fill inside one, except where this sheet says |
| 4 Chambers | Cuts the 14 chambers with their ledges and hooks | rectangles | chambers | fill their air or move a ledge |
| 5 Ways | Cuts tunnels, shafts and 3 entrances | chambers | connected space | fill their air or remove their platforms |
| 6 Roughen | Notches chamber side walls | the World | rougher walls | add a solid cell |
| 7 Stamp | Builds Belfry, houses, rooms inside their rectangles | rectangles | handmade places | change them |
| 8 Loose | Rubble patches, silt beds, stream beds | the World | loose ground | leave rubble without support |
| 9 Ores | Brass and cold iron veins | the World | ore | put ore in a reserved rectangle |
| 10 Finds | Every object of section 2 | the World | finds | put two objects in one cell |
| 11 Slopes | Marks slope shapes (a mark, not a new material) | the World | marks | change any cell |
| 34 Holes (after #59, [section 10](#10-torn-holes-in-the-back-walls)) | Takes the back wall out of one torn hole in each large chamber | chambers, ledges, hooks | wall cells | – (it runs last, before the checks) |
| 12 Check | All checks of section 3 | World and Plan | pass or fail | change anything |

**Choice:** no water step and no buried Residents in the first World. [world.md](world.md) section 10 leaves both out.

## 2. Every number

"5 to 7" means the seed chooses, both included.

### Ground

| Thing | Number |
|---|---|
| Size | 400 × 120 |
| Edge `E` | columns 0, 1, 398, 399 and rows 0, 1 |
| `surface[x]` (y of the top ground cell) | 76 to 86 |
| Step between neighbouring columns | at most 2 |
| Start zone | x 180 to 219 is flat at 80 |
| Belfry zone | flat at 80 from 4 columns left of it to 4 right of it |
| House | flat at 80 under each house and 2 columns each side |
| Mob stretches | 4 more flat stretches, each 12 to 20 long (shorter than drawn, never under 12, if the drawn length fits nowhere), any one height, wholly more than 40 from x 200, outside reserved rectangles |
| Layer border, Roofline at and above it | 67 to 73 for each column, at most 1 step between neighbours |
| Hard band `h` | from y 2 up to 10 to 14 for each column |
| Back wall | every cell with y ≤ `surface[x]`, and inside handmade places. After #59: except the [torn holes](#10-torn-holes-in-the-back-walls) |

Fill the fixed flats first, then walk left and right from them, keeping each step within 2 and able to reach the next flat.

**Choice:** surface steps are at most 2, not the 3 of world.md, so a player walks and hops everywhere with room to spare.

### Reserved places

| Place | Outer size | Where |
|---|---|---|
| **Belfry** | 32 × 17, x `bx` to `bx+31`, y 79 to 95 | Left or right of the start (seed). Its nearer side wall is 60 to 110 columns from x 200 |
| **Start** | x 196 to 206 | `S` at x 200, y 81. `L` 3 to 6 columns to the side away from the Belfry, y 81 |
| **Houses** | 8 to 12 wide × 6, y 80 to 85 | 5 to 7 of them, on the surface, at least 4 columns from each other, the Belfry, the start and the World's edge |
| **Lampcap Cellar** | 26 × 10, inside 24 × 8 | Takes one upper chamber slot |
| **Lamplighter's Room** | 12 × 8, inside 10 × 6 | Takes one lower chamber slot, not the same column as the Cellar. Neither takes a column that holds an entrance |

**The Belfry, cell by cell.** Frame `=` two thick: rows 79 and 80 (floor), rows 94 and 95 (roof), columns `bx`, `bx+1`, `bx+30`, `bx+31`. Inside: x `bx+2` to `bx+29` (28 wide), y 81 to 93 (13 high). **Doors:** the side walls are open in rows 81 to 83. From the inner left column `a = bx+2`: platforms in row 83 at `a+4..a+7` and `a+20..a+23`; hooks `o` at (`a+5`, 86), (`a+13`, 86), (`a+22`, 86) ([boss rooms](boss-rooms.md): the two side hooks came down one row). The Bell hangs from the top, as in today's arena, and is not a Block. It copies today's `BossArena` to the nearest whole cell.

**A house:** walls and roof of timber `t`, one thick; floor is the ground; a doorway 2 high (rows 81, 82) in both side walls; no door.

### Chambers

| Thing | Number |
|---|---|
| Columns of slots | 8, slot `k` covers x `8+48k` to `55+48k` |
| Rows of slots | lower: inside fits y 18 to 38. Upper: inside fits y 46 to 64. So the tunnel in rows 41 to 43 cuts no floor or ceiling |
| Chambers | **14** (16 slots less the two small rooms) |
| Inside size | 20 to 40 wide, 8 to 14 high |
| Margin | inside stays at least 3 columns from its slot's sides |
| Ceiling | the 2 rows above the inside are stone `#` (a way may pass through) |
| Ledges | platforms 5 to 8 wide, standing height `y0+3`, `y0+6`, `y0+9` while 2 cells stay free above; `y0` is the floor's standing row |
| Ledges per height | 2 if the chamber is 28 wide or more, else 1 |
| Ledge placing | overlaps, or is within 4 columns of, a ledge one height down (the first height: anywhere) |
| Ledges at walls | 7 of 8 of the lowest ledges touch a side wall, so that a pipe mouth can be reached from them. A ledge that fits nowhere at its drawn length is made shorter |
| Hooks | a chamber 30 wide or more has 1 hook `o` at its middle column, row `y0+5`, moved up a row while it is inside a ledge |

### Ways

Two shapes only. **Tunnel:** 3 high. **Shaft:** 4 wide, with a full platform row at its top and every third row below.

| Way | How |
|---|---|
| Side by side (7 in each row) | From A's right wall a tunnel at A's floor to the middle column of the gap, a shaft from the lower floor to the higher, a tunnel at B's floor to B |
| Near entrance | The entrance 15 to 40 columns from x 200 has **no platform at its top**: an open hole with a glowbud at its lip and a pot on the first platform down. The other two keep theirs, level with the ground |
| Upper to lower | In 4 to 6 of the 8 slot columns: a shaft from the upper chamber's floor at its middle down to row 41, a tunnel in rows 41 to 43 to the lower chamber's middle, a shaft down into it |
| Entrances | 3 shafts from the surface into upper chambers: one 15 to 40 columns from x 200 on the side away from the Belfry, one into slot column 1 and one into column 6, each at least 4 columns from any reserved rectangle. Where the shaft is not above its chamber, a tunnel at the chamber's floor joins them |

Small rooms are joined by the same ways as a chamber. A way never cuts a reserved rectangle except through its own small room's side walls.

### Roughen and loose ground

| Thing | Number |
|---|---|
| Roughen | each stone cell in a side wall of a chamber becomes air with chance 1 in 4, if the cell below it stays solid |
| Rubble `r` | 20 to 30 patches of 3 to 8 cells, in chamber walls and floors and under the surface; every rubble cell has a solid cell below |
| Silt beds `s` | in 4 to 6 lower chambers, 10 to 14 wide, 3 deep, replacing floor |
| Stream beds | in 3 to 5 lower chambers, 6 to 10 wide, on the floor, holding the flat stones |

### Ores

| Ore | Veins | Cells a vein | Total | Where |
|---|---|---|---|---|
| Brass `v` | 16 | 10 to 12 | 160 to 192 | stone at y 15 and higher; at least 3 veins wholly within 60 columns of x 200 |
| Cold iron `i` | 5 | 8 to 11 | 40 to 55 | inside the hard band |

A vein is one piece: each cell touches another by a side.

### Finds

| Object | Count | Where |
|---|---|---|
| `T` trees | 40 to 46 trees, each 4 to 7 cells | surface, 4 or more columns apart, 3 or more from the start and lamp, never in a reserved rectangle or over a shaft |
| `H` Scrap heaps | 30 to 36 | surface and house floors |
| `g` glowbuds | 16 to 20 | surface; at least 4 within 12 columns of the start lamp; 1 in the column beside the near entrance |
| `B` old beds | 8 to 10 | house floors, at most 2 in a house |
| `m` lampcaps | 28 to 34 | floor and ledges of the Lampcap Cellar |
| `f` flat stones | 30 to 36 | stream beds |
| `p` pots | 130 to 145 | first up to 2 in each house (as many as fit), 1 on the highest platform of the near entrance, 2 or more in each open chamber; the rest on floors and ledges of chambers and tunnels |
| `c` chests | **8** | 2 with a fixed thing and 6 ordinary: see "The eight chests" below |
| `F` spare flame | **1** | a lower chamber, 80 or more columns from x 200 |
| `W` Street Lamp | **1** | a stone cell 3 to 10 below the surface, 40 to 100 columns from x 200. Each player takes their own from it |
| `P` pipe mouths | 12 to 18 | 3 in each of 4 to 6 chambers (fewer chambers than drawn if they do not fit, never under 4), in an air cell touching a side wall |
| `L` lit lamps | **2** | start, and the Lamplighter's Room |

Every object but `T` above its base, `W` and `P` rests on a solid cell or a platform. A pipe mouth sticks out of its wall.

**The eight chests** ([why](finds.md)), placed in this order, each on an air Spot on a floor or a ledge:

| No. | Where |
|---|---|
| 1 | The Lamplighter's Room: Grumpy Box |
| 2 | A lower chamber: Low Note |
| 3 | The upper chamber that the near entrance leads into |
| 4, 5 | Two other upper chambers |
| 6, 7 | Two other lower chambers |
| 8 | A house: the nearest to the start that the distance rule allows |

Each chamber holds one chest at most. **Any two chests are 30 or more columns or rows apart**, as before. If a chest's own place has no allowed Spot, it goes to any open chamber without a chest, or any house; only if there is none is it a failed attempt. Eight fit easily: the World is 400 wide.

**Choice:** [world.md](world.md) says "one of each find". The crafting sheet's recipes need the amounts above, so they win.

### Slopes

A **ceiling slope** marks the solid cell `(x, y)`, for `d` = +1 or −1, when all are true: it is `#`, `h`, `r`, `s`, `v` or `i` outside reserved rectangles; `(x, y−1)`, `(x+d, y)`, `(x+2d, y)`, `(x+d, y−1)` are not solid; `(x+d, y+1)`, `(x, y+1)`, `(x−d, y)` are solid; `(x−d, y−1)` is not solid. All marks are decided from the World as it was before this step. **Floor slopes** are the same upside down, and the recipe has them **off** until the trial [#26](https://github.com/edisonmalasan/project-lantern/issues/26) shows movement can walk them.

## 3. The checks

### The walker

A test player on the grid. It is more careful than a real one: it asks less than players can do (jump 3.5, gap 7.3, with a dash 11.7, thread 6).

**Where it can be:** `(x, y)` is a **standing cell** when `(x, y)` and `(x, y+1)` are not solid, and `(x, y−1)` is solid or a platform.

**A path** from `(x, y)` to `(xt, yt)` at height `H` is: up column `x` from `y` to `H`, along row `H` to `xt`, down column `xt` to `yt`. It is **clear** when every cell on it, and the cell above each, is not solid.

| Move | Allowed when |
|---|---|
| **Jump** (also walking and falling) | `\|xt−x\|` ≤ 5, `yt−y` ≤ 3 (any depth down), and a clear path for some `H` from `max(y, yt)` to `y+3` |
| **Dash jump** | `\|xt−x\|` is 6 to 9, `yt` ≤ `y`, and a clear path for some `H` from `y` to `y+3` |
| **Thread** | An anchor `(ax, ay)`: a hook, or a cell the thread holds with a non-solid cell below it. `ay` ≥ `y+2`; `(ax−x)² + (ay−y)²` ≤ 36; column `x` from `y` to `ay−1` and row `ay−1` from `x` to `ax` are not solid. Then any `(xt, yt)` with `\|xt−ax\|` ≤ 5, `yt` ≤ `min(ay−1, y+3)` and a clear path for some `H` from `max(y, yt)` to `ay−2` |

There is no damage from falling in the walker or in the first World.

**Dig mode** adds these, with the Scrap pick. A cell is *openable* if it is not solid or the Scrap pick digs it. After each, the walker falls straight down to the first standing cell.

| Dig move | Cells that must be openable |
|---|---|
| One column over, `d` = ±1, same row | `(x+d, y)`, `(x+d, y+1)` |
| One over and one up | `(x+d, y+1)`, `(x+d, y+2)`, `(x, y+2)` |
| One over and one down | `(x+d, y−1)`, `(x+d, y)`, `(x+d, y+1)` |
| Straight down | `(x, y−1)`, which must be solid and diggable |

It never builds, never throws Poppers and never uses a friend.

**Reaching an object** at `(ox, oy)`: the walker stands at `(x, y)` with `|x−ox|` ≤ 1 and `oy−y` 0 or 1. For `W`, within 1 in every direction. For a tree, its lowest cell.

**Round trip** to a place: from `S` to it **and** from it back to `S`. Compute once each: all cells reachable from `S`, and all cells that can reach `S`.

### The checks, one question each

"Full" checks need the Plan and run only on full Worlds. "Both" also run on the test Worlds of section 5.

| # | On | Question (yes passes) |
|---|---|---|
| C01 | both | Are the edge columns and rows `E`, and is `E` nowhere else? |
| C02 | both | Is there exactly one `S`, standing, with a lit lamp 3 to 6 columns away on its row? |
| C03 | both | Is the count of every find within its range in section 2? |
| C04 | both | **From the start to the Belfry's inside floor and back without digging** (and, on a full World, through both doors)? |
| C05 | both | Is every find except `W` a round trip **without digging**? |
| C06 | both | Is `W` a round trip digging? |
| C07 | both | Is there at least the recipe's brass near the start? Full: **24 cells or more within 60 columns of x 200** |
| C08 | both | Has every rubble cell a solid cell below it? |
| C09 | both | From every cell the digging walker can reach from `S`, can it dig its way back to `S`? |
| C10 | full | Is every `surface[x]` 76 to 86, with no step over 2? |
| C11 | full | Are x 180 to 219 flat at 80, with no solid cell in rows 81 to 95 there? |
| C12 | full | Is the Belfry exactly its drawing, cell for cell, with its nearer wall 60 to 110 columns from x 200? |
| C13 | full | Is hard stone or cold iron only at y ≤ 14? |
| C14 | full | Brass 160 to 192 cells and cold iron 40 to 55? |
| C15 | full | Are there 14 chambers, each 20 to 40 by 8 to 14, in its slot? |
| C16 | full | Is every chamber floor and every ledge a round trip without digging? Not asked of the four islands in the middle of the Great Cave: they catch who falls off its hooks |
| C17 | full | Is every cell in the 2 rows above a chamber either stone or part of a way? |
| C18 | full | Within 40 columns of x 200, reached without digging: 24 or more tree cells, 6 or more Scrap heaps, 4 or more glowbuds? |
| C19 | full | Is there an entrance 15 to 40 columns from x 200? |
| C20 | full | Room for Mobs: 4 flat stretches of 12 or more beyond 40 columns, 4 or more silt beds of 10 × 3, 12 or more pipe mouths in 4 or more chambers? |
| C21 | full | Is a cell slope-marked exactly when the slope rule says so? |
| C22 | full | Do two runs with the same seed give the same bytes, cells and Plan? |
| C23 | full | For seeds 1 to 100, does the maker succeed within 20 attempts? |
| C24 | full | Does one World take under 20 seconds on this PC? |

## 4. When a check fails

| | |
|---|---|
| **What** | Throw the whole World away. Add 1 to the attempt number. Run steps 1 to 12 again with the same seed |
| **A step cannot place something** | (no room for a house, a find, a vein, after 200 tries) The same: a failed attempt |
| **Give up** | After attempt 19 (20 attempts) |
| **The player sees** | "This seed could not make a World. Try another one." The New World screen stays, with their choices kept and the seed text selected. Nothing is saved |
| **While making** | "Making your World…" and a moving bar. Back cancels and saves nothing |
| **The record** | The log gets the seed, the attempt and the number of every failed check |

**Choice:** world.md says to repair a spot first. A repair is more code, harder to test and can break another check, and a small World is made in far under 20 seconds (a guess). So: a new attempt only.

**A health test:** over seeds 1 to 1000, at least 950 pass at attempt 0. If not, a number here is wrong; do not raise the limit of 20.

**The maker never runs on an old World:** a World is saved as its cells and Plan, with the maker's version number. What a newer game does add is in [section 9](#9-when-a-newer-game-opens-an-older-world).

## 5. The first test data

A **test recipe**, 40 × 18: edge columns 0 and 39 and row 0; finds `T` 2 trees, `H` 1, `g` 1, `p` 2, `m` 1, `c` 1, `W` 1; near the start means within 12 columns and needs 4 brass; the Belfry's inside floor is the standing cell (24, 8). It runs C01 to C09. The top line is y = 17, the bottom y = 0.

### Good: passes every check

```
E......................................E
E......................................E
E......................................E
E......................................E
E....................========..........E
E....................=......=..........E
E..........o.........=......=..........E
E..T.................=......=..........E
E..T.............................T.....E
E..T.H...S...L..g................T..p..E
E###########---########################E
E###########..vvvv#####################E
E###########...########################E
E###........---...............####rr###E
E#W#..........................ssss#####E
E###.p..m........c............ssss#####E
E##################hhhhhh#####ssss#####E
EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
```

### Broken A: the Belfry's doors are stone (must fail C04)

```
E......................................E
E......................................E
E......................................E
E......................................E
E....................========..........E
E....................=......=..........E
E..........o.........=......=..........E
E..T.................=......=..........E
E..T.................#......#....T.....E
E..T.H...S...L..g....#......#....T..p..E
E###########---########################E
E###########..vvvv#####################E
E###########...########################E
E###........---...............####rr###E
E#W#..........................ssss#####E
E###.p..m........c............ssss#####E
E##################hhhhhh#####ssss#####E
EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
```

C05 fails too, for the tree and pot beyond the walls.

### Broken B: the chest is sealed in hard stone (must fail C05)

```
E......................................E
E......................................E
E......................................E
E......................................E
E....................========..........E
E....................=......=..........E
E..........o.........=......=..........E
E..T.................=......=..........E
E..T.............................T.....E
E..T.H...S...L..g................T..p..E
E###########---########################E
E###########..vvvv#####################E
E###########...########################E
E###........---.hhh...........####rr###E
E#W#............h.h...........ssss#####E
E###.p..m.......hch...........ssss#####E
E##################hhhhhh#####ssss#####E
EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
```

### Slopes: two tiny cases

Outside a drawing counts as solid. In the first nothing is marked: a notch one wide stays square. In the second exactly one cell is marked, the one shown as `^` in the answer.

```
#######
###.###
.......
```

```
########
#####...
........
```

```
########
####^...
........
```

## 6. What must stay possible

| Later | How this spec leaves room |
|---|---|
| Small, Medium, Large | Sizes, layer tops, slot grid and every count are the recipe. Counts grow with area (world.md section 8) |
| Five layers, more biomes | The recipe lists layers and biomes; each biome is its own list of chambers, ground and finds |
| The Hush or the Crumble | A step between 10 and 11 that turns one patch, chosen by the recipe. The first World's recipe has none |
| Special and secret seeds | Each is a change to the recipe (water level, share of Firm ground, start depth), picked by name before step 1. Secret words are matched against the typed text before it is hashed. Checks C04 to C06 and C09 stay on |
| Water, Residents, weather | New steps with their own numbers, so their randomness does not move the old steps |
| A better maker | The version number goes up; saved Worlds are never remade ([section 9](#9-when-a-newer-game-opens-an-older-world)) |

### Enough for four players

By the Game Designer, 2026-12-24, after the Gameplay Programmer's count over 100 Worlds ([#51](https://github.com/edisonmalasan/project-lantern/issues/51)). Calculated from [the recipes](crafting-and-home.md#every-recipe); not played.

**The rule:** the poorest World holds half as much again as two friends need to make everything once, and a quarter more than four need. Or there is more of it without end.

| Material | Two need | Four need | At least, for two · four | Poorest of 100 Worlds | Enough? |
|---|---|---|---|---|---|
| Lampcap | 26 | 52 | 39 · 65 | 28 | **Not by itself. They grow again,** below |
| Flat stone | 18 | 36 | 27 · 45 | 30 for all together | **Not for four. From now on for each player once:** 30 each, and each needs 9 |
| Bed spring | 6 | 12 | 9 · 15 | 8 beds, for each player once: 16 for two, 32 for four | Yes. Each needs 3 and finds 8 |
| Lamp oil | 28 | 32 | 42 · 40 | 43 | Yes, and Moth Lamps drop it without end |
| Timber | 105 | 141 | 158 · 177 | 206 | Yes |
| Brass ore | 80 | 168 | 120 · 210 | 170, and the bars of the chests, about 45 for two and 90 for four | Yes: 215 and 260 |
| Silt, stone | 20 each | 40 each | 30 · 50 | 120 and more | Yes |

- **What four need:** everybody makes the four weapons, upgrades two and has a bed and a chair of their own. The brass counts an axe for each of the four. The forge, the lamps and most of the room are shared.
- **Lampcaps are counted as if no pot gave candle wax.** With the wax of the pots two need about 8 and four about 16.

**What grows comes back.** Each time the World has been played for one minute, one lampcap and one glowbud that were picked grow again.

- **Where:** at one of the Spots where the maker set that kind, by lot among those that are empty and still have ground below. Never anywhere else, so there are never more than at the beginning. If somebody has built on all of them, none grows.
- **An empty Cellar is full again after about half an hour.** Somebody who has wasted everything waits 4 minutes for the 4 lampcaps of another Pocket Candle if pots gave them the wax, and 13 minutes if not.
- **It does not matter** how many play, or whether anybody looks. The minute need not be saved: it begins anew when the World is opened.
- **Later:** a larger World gives back a thirtieth of what it was made with in each minute, at least one, for every wild plant. In the Spray lampcaps twice as many. Trees come back from seeds, in step 5. No Mob drops lampcaps: it is not needed.

**What lies there is for each player once:** Scrap heaps, old beds and now flat stones, 1 from each. A friend can never take the last one away.

**The World maker does not change.** Its test over many seeds gets one more question, for seeds 1 to 100: does the poorest World hold 177 timber, 160 brass ore, 8 beds, 30 flat stones and 28 lampcaps?

## 7. Not mine, so here is my assumption

| Question | Whose | Assumed |
|---|---|---|
| Timber from one trunk cell | Game Designer | 1 |
| Scrap from one heap, and for each player or shared | Game Designer | 4, each player once: [confirmed](finds.md#4-the-other-finds) |
| Do trees, glowbuds, lampcaps and heaps come back? | Game Designer | [Decided](#enough-for-four-players): lampcaps and glowbuds grow again, trees do not in step 1, heaps, beds and flat stones are for each player once. The maker does not care |
| What a pot or a chest holds | Game Designer | [finds](finds.md), rolled when opened |
| Room each Mob needs (C20) | Mob numbers | As in section 3 |
| Fall damage | Game Designer | None, in no World and no mode |
| Do slopes and single steps move well? | #26 | Ceiling slopes on, floor slopes off |
| Do the Bell's numbers fit the frame in Blocks? | Lead Programmer | Yes: same size as today's room |
| Does the walker find 400 × 120 fast enough? | Lead Programmer | Yes, if it only looks 11 columns to each side |

## 8. Round 2: what changes in the code

Added 2026-12-24, after the maker was written and 1,000 seeds were made. **The author's guesses are all accepted**, with one change (spaces in a seed). No World was drawn for this round: the drawing tool needs .NET, which was not to run on this PC. It is judged from the code and the reports.

| # | Change | Where |
|---|---|---|
| 1 | `Chest` 5 → **8** | `WorldRecipe.Finds`; the case `(FindKind.Chest, 5, 5)` in the finds tests |
| 2 | Chests placed in the order of "The eight chests", one in a chamber at most, with the fall back | `StrewChests`. New tests: one under the near entrance, one in a house, 3 upper and 3 lower chambers besides the Room |
| 3 | Pots: up to 2 in each house first (as many as fit, no failed attempt), then 1 on the highest platform of the near entrance, then 2 in each open chamber, then the rest over chambers and tunnels, **no longer houses** | `StrewFinds`. The test that says where a pot may lie gets that platform |
| 4 | The near entrance has no top platform | `CutShaft` for `plan.Entrances[0]` only. The other shafts keep theirs |
| 5 | 1 glowbud in the column beside the near entrance (either side), of the 16 to 20 | `StrewSurface` |
| 6 | Trim spaces from both ends of typed seed text | `Seed.FromText` |
| 7 | The expected number of `TheSameSeedGivesTheSameWorldForEver` changes | No World has been saved, so the maker's version number need not rise |

**Unchanged:** every check. C03 reads the recipe, and the three drawn Worlds keep 1 chest each. The 30 between chests stays.

**For the pot sheet:** today's code puts about 3 of 100 pots on the Roofline (only the houses lie above the layer border, 67 to 73). The sheet guessed a fifth. With change 3 it is **10 to 14 pots, about a tenth**.

## 9. When a newer game opens an older World

Added 2026-12-24. The Producer's rule: **an old World never lacks anything the main road needs.** Nothing here is built, and **none of it is asked of #46 yet.** It starts with Small Worlds from step 3; the 400 × 120 and 800 × 240 Worlds of steps 1 and 2 stay as they are and never reach the ending (**my assumption**).

**What each step lays, and what an older World gets:** [the steps table](places-two.md#steps).

### The order, once, on the Host, before anyone is in

1. Keep a copy of the save as it was.
2. **Places:** for each place of this version whose kept rectangle is not yet built: pack what players put there (below), then build the place into the rectangle, and its soft floor. Nothing outside the rectangle changes. A tower first takes another free 64 × 44, as [before](places-two.md#how-the-awkward-ones-work); only if there is none does it use its own rectangle this way, so it never waits for ever.
3. **Water** (from the version that has it): fill the dry tanks and pools that the Plan lists. Water goes only into empty cells; what a player built there stays.
4. **Finds of a layer that wakes** (High Spray from step 7, Low Fires from step 8): pots, chests and flame 13 or 14, by [the finds sheet's rules](finds.md#the-two-layers-that-wake-later), in free Spots on natural ground. No ground is changed. ([Decision 64](../decisions.md).)
5. Mark each as done in the Plan, so it happens once. Save.

### Where players' things go

**Moving crates beside the start lamp.** A crate has no size limit, cannot be broken while it holds anything, never disappears, and anyone of the World may open it, as anyone could open the chest or break the Block before. It goes when it is empty.

| What was in the rectangle | Goes |
|---|---|
| A chest a player placed | one crate for each chest, holding exactly its contents and the chest, labelled with the name of the character who placed it (the game must note that when a chest is placed) |
| Placed Blocks, walls, furniture, machine parts, lamps, things lying on the ground | one more crate for the place |
| Ground nobody placed | nowhere: the place replaces it. No ore or find is ever in a kept rectangle |
| A player standing there, or who logged out there | stands at the start |
| A player's wake lamp there | that player wakes at the start lamp, and is told |
| A Resident's room there | the Resident looks for another, as when a wall is broken |
| A machine or wire cut by the border | the part outside stays |

**If the player is not there,** nothing differs: the crate waits at the start lamp with their name on it. A character's own bag is never in a World and is not touched.

### What the game says

Shown when a newer game first opens the World, and kept on the World's card in the list:

- For each place built: "New here: **The Sea Gate**", then once: "What stood there is in crates at the start lamp." (Only if there was something.)
- If it lacks optional places: "This World is older than some places: **the Tramway, the Buried Pavilion.** You find them only in a new World. What they hold turns up in other chests. Nothing you need is missing here." The names are those whose first version is later than the World's maker version.

The keys: [the words of the later steps](words-later.md#1-an-older-world-in-a-newer-game-step-3). Making a new World is always free. Nothing is asked before the old one opens.

### What the save must hold, beyond today

The maker's version number; a name and "built or not" for each kept rectangle; each dry tank's fill height; which layers' finds are laid; who placed each chest. #46's Plan keeps a list of reserved rectangles without names, and I found no version number in it.

### Test questions

| No. | Passes when |
|---|---|
| O1 | A World saved by the version before, with a house and a filled chest inside a kept rectangle, opens: the place stands, and the crates hold exactly what was there |
| O2 | Opening it a second time changes nothing |
| O3 | The same with its owner not connected |
| O4 | A player saved inside the rectangle stands at the start |
| O5 | No cell outside the kept rectangles differs, except water in dry tanks and pools, and the new pots, chests and flame of a layer that woke |
| O6 | None of those finds stands within 12 Blocks of a placed Block or thing, or of a Base, or in a kept rectangle; opening again adds none |

## 10. Torn holes in the back walls

Added 2026-12-24 ([decision 65](../decisions.md), [the view](look.md#through-a-hole-in-a-back-wall)). **To be built after [#59](https://github.com/edisonmalasan/project-lantern/issues/59); not asked of #46.** Numbers are chosen, not seen.

**A hole is only missing back wall.** No Block, ledge, hook or find moves, and nothing about where a player can go changes. The far cave behind it is the picture's business.

### Step 34

- **When:** after step 11, before the checks. A number in a step's name picks its row of random numbers, so 34 moves nothing else in a World.
- **For whom:** the 14 large chambers, in the order the Plan lists them. Not the Lampcap Cellar, the Lamplighter's Room, the houses or the Belfry.
- **The chamber:** its inside is `W` wide and `H` high, lower left cell `(x0, y0)`; `y0` is the floor's standing row.

For each chamber:

1. Draw `w` = range(5, 9), then `h` = range(3, 5).
2. A box of `w` × `h` with lower left `(x, y)` is **allowed** when all hold:
   - 2 columns or more from each side of the inside: `x0+2 ≤ x` and `x+w-1 ≤ x0+W-3`;
   - at least 2 above the floor and 1 below the ceiling: `y0+2 ≤ y` and `y+h-1 ≤ y0+H-2`;
   - no cell of the box is a ledge's platform cell;
   - no cell of the box is the hook's cell or one of the 8 round it.
3. List the allowed boxes, by `y` and then `x`. Take number range(0, count - 1).
4. **No room:** make `w` one smaller and try again; at `w` = 5 make `h` one smaller and start from the drawn `w` again. If not even 5 × 3 fits, this chamber has no hole. **That is not a failed attempt:** a World never fails over a picture.
5. **The torn edge** ([below](#the-torn-edge)). It can be made for every box from 5 × 3 to 9 × 5, so it never fails and never asks for another box.

The draws are taken in this order, chamber by chamber: `w`, `h`, the box, then the edge's.

### The torn edge

**No straight side of a hole, seen from the hole, is longer than 2 Blocks,** on any of its four sides (the Art Director: longer shows the grid).

The hole is built **column by column**, each column one unbroken run of cells without back wall. There is no wall left inside. For a column, `top` is how many cells of the box stay walled above it, `bottom` how many below. So it opens rows `y + bottom` to `y + h - 1 - top`.

1. **The two end columns.** Draw range(0, 1) for the left one, then for the right one, whatever `h` is.
   - `h` 3 or 4: `top` 1, `bottom` 1 (the draw is not used).
   - `h` 5: draw 0 gives `top` 2, `bottom` 1; draw 1 gives `top` 1, `bottom` 2.
2. **`top` of the other columns,** from the second to the one before last. For each draw range(0, 1), **always, used or not,** and then:
   - if the two columns to its left have the same `top`, take the other number (1 minus theirs);
   - else, in the last but one column only, if the draw equals the right end column's `top` and the left neighbour has that too, take 1 minus the draw;
   - else take the draw.
3. **`bottom` of the other columns:** the same, with `bottom`.

So no three columns in a row have the same `top` or the same `bottom`, which keeps level sides at 2. An end column is 1 or 2 cells high, which keeps the upright ends at 2. Neighbouring columns always share a row, so the hole is one piece; its 4 corners are always walled; and it is exactly `w` wide and `h` high.

**Tried** with a small script, **every possible draw for all 15 sizes, 261,888 holes:** the longest straight side was 2 in every size, none was in two pieces, none had a corner open or was smaller than its box.

| Box | 5 × 3 | 9 × 3 | 5 × 4 | 9 × 4 | 5 × 5 | 9 × 5 |
|---|---|---|---|---|---|---|
| Different shapes | 16 | 729 | 16 | 729 | 98 | 4,580 |
| Cells without wall | 7 to 9 | 15 to 19 | 12 to 14 | 24 to 28 | 15 to 17 | 29 to 35 |

So 5 × 3 stays the smallest size.

I tried the placing 20,000 times on made-up chambers, with ledges laid roughly as the maker lays them: about 1 in 11 had to shrink, none was left without a hole. **The maker itself has not run it.**

### What light and the rest must know

- A missing back wall is **not open sky**. `Light` (read, not changed) lets daylight be born in any open Spot with no back wall at or above `skyFrom`, and `skyFrom` is **0** if nobody says otherwise: every hole would pour daylight into its cave. **Whoever makes the `Light` for a World must pass `skyFrom`,** and it must be above the highest hole: the lowest `surface[x]` of the World, plus 1. In the first World that is 77 or more; the highest chamber ends near row 64.
- The same for anything later that asks "outdoors?" (weather, wind, where Mobs appear): a missing back wall alone never means outdoors.
- A hole lights nothing and counts for nothing: no Biome, no room, no rule for Mobs.
- The darkness is drawn over walls, Blocks and things, not over the view in a hole.

### Check

| No. | On | Question (yes passes) |
|---|---|---|
| C61 | full | In each large chamber with a hole: is the smallest box round its inside cells without back wall 5 to 9 wide and 3 to 5 high, clear of the sides, floor, ceiling, ledges and hook as in step 34? Is each of its columns one unbroken run, are the cells one piece with the box's 4 corners walled, and is **no straight side longer than 2 Blocks** (for each of the four directions: no 3 open cells in a line that all have wall on that same side)? And has a chamber without a hole truly no room for 5 × 3? |

The number that `TheSameSeedGivesTheSameWorldForEver` expects changes, because walls are bytes of the World. No World drawn in section 5 has a large chamber.

### Later Worlds

- **Natural chambers and caves** under the ground, in every Biome: the same rule, one hole for each whose open part is 20 wide and 8 high or more. In a Small World **the step-3 maker cuts them,** since a World is never made again.
- **Not** in the Locked Library, in any boss's kept rectangle, in a small Biome's built room, in a house, or in the High Spray (it has sky, not back walls). An arena's warnings stand against calm wall.
- A hole keeps **6 Blocks or more** from the gap of a spare flame's or rare find's nook: both shine faintly, and only one should mean "come here".
- Other Biomes show the same far cave until somebody draws them their own.

## 11. The larger World of step 2: 800 × 240

**Changed by [#72](ticket-meadow.md) (the middle) and [the lands recipe](ticket-lands-maker.md) (the sides, Peg's slot, Cellars, entrances): where they differ from this section, they win.**

Added 2026-12-24 by the Level Designer for [step 2](step-2.md) (Q1). **Nothing is built, made or played;** every number is a choice on paper. **Everything in sections 0 to 3 and 10 holds, with the numbers below in place of theirs.** It is a second recipe for the same maker, not a second maker. The first recipe stays, for the tests and for the Worlds that have it.

**Who gets it:** every new World from step 2. A World of step 1 opens as before, gets the Dim, and has none of these places (the Producer).

### How it grows into the Small World

Places are given from **the start's column (400)** and **the flat ground row (190)**. In the [Small World](places-two.md#a-small-world-west-to-east) the start is at 1000 and the ground at 450, so **Small = here + 600 columns, + 260 rows.** The Small World of step 3 adds columns at both ends, layers below and above, and places; the streets, the Belfry, the crooked house, Crumb and Peg stand by the same rules. A saved 800 × 240 World is never made larger.

| Thing | 400 × 120 | **800 × 240** | Small, step 3 |
|---|---|---|---|
| Edge `E` | 2 | 2: columns 0, 1, 798, 799, rows 0, 1 | 2 |
| `surface[x]`, the flat row | 76 to 86, 80 | **186 to 196, 190** | 450 |
| Layer border, Roofline at and above | 67 to 73 | **157 to 163** | 420 |
| Hard band `h`, from y 2 up to | 10 to 14 | **30 to 38** | its Deep Halls |
| Start zone, flat | 180 to 219 | **380 to 419** | |

The rows below the hard band and under the lowest chambers are solid ground: ore, and room for what step 3 puts there.

### The places

**The seed picks a side,** as in step 3 of the first World: the Belfry and the crooked house stand on it, the plot for the stall and the near entrance on the other. The columns below are for the Belfry **to the right**. For the left, a place at column `x`, `w` wide, stands at `800 − x − w`. The start and Crumb do not move.

| Place | Columns | Rows | From the start |
|---|---|---|---|
| **Start** | 394 to 406 | 190 to 205 | `S` at (400, 191), the lamp 3 to 6 to the other side |
| **Crumb's pocket** | 397 to 403 | 180 to 186 | straight under `S` |
| **Crooked house** | 440 to 459 | 189 to 200 | 40 |
| **Belfry** | 490 to 521 | 189 to 205 | 90 |
| **Plot for the stall** | 311 to 340 | 190 floor, 191 to 204 air | 60, on the other side |
| **Peg's cellar** | [below](#pegs-cellar) | 143 to 150 | 145 or more |
| **Houses** | 8 to 12 wide | 190 to 195 | **10 to 14 of them** |

Flat at 190: the start zone, 4 columns round the Belfry and the crooked house, 2 round each house and the plot. The crooked house and the Belfry are 30 columns apart.

**The Belfry** is as drawn in section 2.

**The crooked house,** 20 × 12, is Nobody Home's [room](boss-rooms.md#nobody-home): inside 16 × 8, a frame 2 thick, a door 3 high in each side wall, two hooks. Bottom line is row 189. The stove, the table and the chairs belong to the fight, not to the maker. After the win the game turns the frame into timber.

```nobody-home
====================
====================
==................==
==................==
==....o......o....==
==................==
==................==
....................
....................
....................
====================
====================
```

**Crumb** (`C`, an object) is at (400, 182), in a pocket **1 wide and 2 high** (rows 182, 183). Everything round it is natural ground: the first pick digs straight down to them, 7 Blocks. No cave, way, ore or rubble comes into the reserved rectangle.

#### Peg's cellar

Under one of the chambers of the highest row, 12 × 8 outer, inside 10 × 6, rows 144 to 149 inside. Walls of natural stone; **the door that fell** is 2 cells of timber in one side wall. Peg (`Q`) stands on its floor, row 144. This is the drawing with the door on the left; the other is its mirror.

```peg
############
#..........#
#..........#
#..........#
#..........#
t..........#
t.....Q....#
############
```

- **Which chamber:** step 13 draws one of slot columns 3, 4, 11, 12, 13 whose top-row slot holds no Lampcap Cellar. There are three Cellars, so two are always left.
- **The shaft:** let `m` be that chamber's middle column. A shaft in columns `m−1` to `m+2`, from the chamber's floor down to row 144, platforms as in every shaft. If `m` ≤ the slot's first column + 23, the cellar is **right** of the shaft, outer columns `m+3` to `m+14`, door in column `m+3`. Else **left**, outer columns `m−13` to `m−2`, door in column `m−2`. Both lie inside the slot.
- No way from the upper row to the next one down is cut in this slot column.
- Peg is 38 rows and 145 columns or more from Crumb, so the two knocks are never heard at once.

### Chambers and ways

| Thing | Number |
|---|---|
| Slot columns | **16** of 48, slot `k` covers `16+48k` to `63+48k` |
| Rows of slots, inside fits | **four:** 48 to 68, 84 to 104, 120 to 140, 156 to 174 |
| Special rooms | **3 Lampcap Cellars** in the upper two rows, **1 Lamplighter's Room** in the lower two. None in a slot column with an entrance |
| Chambers | **60** (64 slots less 4), sizes, ledges, hooks as in section 2 |
| Side by side | 15 ways in each row |
| Row to row | between each pair of neighbouring rows, in **6 to 10** slot columns, as "Upper to lower"; the tunnel's floor is 5 rows under the upper row: **151, 115, 79** |
| Entrances | **5**, into the top row: one 15 to 40 from the start on the side away from the Belfry, and into slot columns 1, 5, 10 and 14 |

**The way down stays short at first:** an entrance falls 16 to 34 rows to the first floor, as in the first World.

### Loose ground, ores and finds

| Thing | 400 × 120 | **800 × 240** |
|---|---|---|
| Mob stretches | 4 | **8** |
| Rubble patches | 20 to 30 | **80 to 120** |
| Silt beds, in chambers of the lower two rows | 4 to 6 | **16 to 24** |
| Stream beds, the same rows | 3 to 5 | **12 to 20** |
| Brass veins (10 to 12 each), at y 42 and higher | 16 | **64**, 640 to 768 Blocks; 3 or more within 60 of the start |
| Cold iron veins (8 to 11), in the hard band | 5 | **20**, 160 to 220 Blocks |
| `T` trees | 40 to 46 | **80 to 92** |
| `H` Scrap heaps | 30 to 36 | **60 to 72** |
| `g` glowbuds | 16 to 20 | **32 to 40**, 4 at the lamp, 1 at the near entrance |
| `B` old beds | 8 to 10 | **16 to 20** |
| `m` lampcaps | 28 to 34, one Cellar | **28 to 34 in each of three** |
| `f` flat stones | 30 to 36 | **90 to 110** |
| `p` pots | 130 to 145 | **520 to 580**, strewn in the same order |
| `c` chests | 8 | **20:** 2 with a fixed thing, 18 ordinary |
| `F` spare flames | 1 | **2**, in the lower two rows, 150 or more columns apart |
| `W` Street Lamp | 1 | 1 |
| `P` pipe mouths | 12 to 18 | **48 to 72**, 3 in each of 16 to 24 chambers |
| `L` lit lamps | 2 | 2 |

**The twenty chests,** in this order: 1 the Lamplighter's Room (*Grumpy Box*); 2 a chamber of the lower two rows (*Low Note*); 3 the chamber under the near entrance; 4 to 11 chambers of the upper two rows; 12 to 19 of the lower two; 20 the nearest house. The 30 between chests and "one in a chamber" stay. **Confirmed by the Game Designer:** 20 chests, 2 flames, and the bars of the ordinary row in [finds](finds.md). 20 chests in 192,000 Blocks is the usual 1 in 10,000.

### When the new things are made

Step 3 reserves the crooked house, the pocket and the plot with the Belfry; step 7 stamps them; step 10 sets `C`. **Step 13** (its own row of random numbers) runs after step 4 and before step 5: it picks Peg's slot, stamps the cellar, cuts its shaft and sets `Q`. Step 34 makes a hole in all 60 chambers, and `skyFrom` is the lowest `surface[x]` plus 1.

### Checks

C01 to C24 and C61 are asked with this recipe's numbers (C07 stays 24 brass within 60; C13 is y ≤ 38; C14 leaves out the brass of the Mother Lode; C15 is 60 chambers, where the Great Cave counts as four and the Old Mine as two; C20 is 8 stretches, 16 beds, 48 mouths in 16 chambers). New:

| No. | Question (yes passes) |
|---|---|
| C25 | Is the plot where the table says, 30 wide, flat at 190, with rows 191 to 204 empty: no Block, object, tree or shaft? |
| C62 | Are the Belfry and the crooked house on the same side, at their columns, cell for cell as drawn? From the start, **without digging**, can the walker pass both doors of each and come back? |
| C63 | Is there exactly one `C`, at (400, 182), in its 1 × 2 pocket? **Without digging the walker cannot reach them; digging, they can, and get back to the start** |
| C64 | Is there exactly one `Q`, in a cellar as drawn? Without digging, can the walker stand outside the door and come back, and **not** reach Peg? Digging, can they reach Peg and come back? |
| C65 | Does the World hold, for four players: 510 brass ore, 177 tree cells, 65 lampcaps, 6 beds, 30 flat stones? |
| C66 | Is every land that land, wherever somebody stands more than 32 columns from the next one, with a tenth more Blocks than it needs? [Slice 2b-5](ticket-lands-maker.md#the-slices) |
| C67 | Does it have one ice hall, one tomb, one Great Cave, one Old Mine and one room of the Mother Lode, each [as drawn](ticket-great-places.md), but for the ways into them? |

"Reach" is section 3's: standing at most one column away, in the row or the one below.

**Over many seeds:** 1 to 100 all succeed within 20 attempts; of 1 to 1000, 950 or more pass at attempt 0. So **no World a player is given lacks Crumb, Peg, the house, the Belfry or the plot, or hides one out of reach:** a World that would is thrown away. What players build afterwards is not the maker's.

### Enough for four players

By [the rule](#enough-for-four-players), with step 2's one large new need, **brass for Armour:** the [Lamplighter set](crafting-and-home.md) is 30 bars, 60 ore, for each player.

| Material | Two need | Four need | At least, two · four | The poorest possible World | Enough? |
|---|---|---|---|---|---|
| Brass ore | 80 + 120 = 200 | 168 + 240 = 408 | 300 · 510 | 640 | Yes, and chests hold bars |
| Timber | 105 | 141 | 158 · 177 | 320 (80 trees of 4) | Yes, for doors and chairs on top |
| Lampcap | 26 | 52 | 39 · 65 | 84 | Yes, and they grow again |
| Bed spring, beds for each player once | 3 each | 3 each | | 6 beds (8 after Great-Uncle Gulp) | Yes |
| Flat stone, for each player once | 9 each | 9 each | | 90 | Yes |
| Silt | 20 | 40 | 30 · 50 | over 400 | Yes |

The other things step 2's recipes ask (silt pearls, paper wings, snipper iron, lamp oil) come from Mobs without end. **Coins cannot leave anybody stuck** ([why](crafting-and-home.md#who-sells-what-steps-2-to-4)). **Back walls** take 1 Block for 4: a room 10 × 5 is 13 stone. **What grows again:** a larger World gives back a thirtieth of its plants each minute (section 6), here 2 or 3 lampcaps.

### What the code needs, and what I doubt

- **The recipe** gets: the rows of slots as a list (today two, "upper" and "lower"), the Belfry's distance fixed at 90, several Cellars, and the new places. Entrance slots, counts and rows are in it already.
- **New:** the crooked house's drawing, the pocket, the cellar with its shaft, two finds (`C`, `Q`), the plot, and checks C25 and C62 to C65.
- **The Host has 8 GB.** 192,000 Blocks are little; the **walker** is the doubt, four times the ground of today's and several ways through it. Time C24 before promising 20 seconds.
- **Not made or drawn:** no seed has run. Whether 60 chambers feel full or samey, and whether 30 solid rows at the bottom feel like a floor, needs eyes.
- **A test of my own** tried every side and every cellar slot for overlaps, on paper only: none.
