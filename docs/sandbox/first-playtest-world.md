# First Unity playtest World (200 × 100 feel World and Part D save)

Written 2026-12-26 by the Level Designer, for [the first Unity playtest](first-unity-playtest.md) and [#38](https://github.com/edisonmalasan/project-lantern/issues/38). **Paper and rule values only:** nothing here has run in Unity yet. Uses the names of [GLOSSARY.md](../../GLOSSARY.md).

## Source numbers used (not guesses)

| Thing | Numbers | Source file |
|---|---|---|
| Movement & camera | `runSpeed` 9, `groundAcceleration` 90, `groundDeceleration` 110, `jumpHeight` 3.5, `timeToApex` 0.36, `jumpReleaseMultiplier` 0.45, `fallGravityMultiplier` 1.7, `maxFallSpeed` 20, `coyoteTime` 0.1, `jumpBufferTime` 0.12, `dashSpeed` 22, `dashTime` 0.16, `dashCooldown` 0.35, `dashLiftHeight` 0.6, `cameraSize` 7 | `game/Assets/Lantern/Settings/Movement.asset` |
| Simulated jump (`jump_tuner.py`, 50 Hz) | Apex 3.50 Blocks at 0.360 s, flat airtime 0.660 s, tap hop 1.01 Blocks (29%), flat gap reach ~5.9 Blocks (plus 0.8 body width -> ~6.7 clear, ~7.3 with coyote); jump + dash max 11.7 (`docs/sandbox/world.md`; 12.5 even adding 0.8 — Station 4's 14-Block gap exceeds both) | `platformer/scripts/jump_tuner.py`, `game/Assets/Lantern/Rules/Body.cs` |
| Tether | `reach` 6, `aimHelpDegrees` 40, `looseAimDegrees` 80, `nearnessWeight` 0.5, `Stickiness` 0.08, `minLength` 1.5, `breakStretch` 1.5, `maxSpeed` 22, `releaseJumpSpeed` 13, `tapTime` 0.18, `pullSpeed` 18, `lightPassAmount` 3 in `0.8` s | `game/Assets/Lantern/Settings/Tether.asset`, `game/Assets/Lantern/Rules/ThreadHold.cs` |
| Digging & Blocks | `Body.Reach` 5; `Silt`/`Rubble` (`Ground.Loose`, hardness 1, 3.0 Blocks/s with Scrap pick); `MeadowSoil`/`Stone`/`Timber`/`BrassOre` (`Ground.Firm`, hardness 1, 1.5 Blocks/s); `HardStone`/`ColdIronOre` (`Ground.Firm`, hardness 3, refuses pick 1); `Frame` (`Ground.Shell`, never dug) | `game/Assets/Lantern/Rules/Body.cs`, `Digging.cs`, `BlockType.cs` |
| Slopes | Natural single-step corners cut where 2+ open Spots lie beside (`cutFloors` optional on floors, always on ceilings); `Body.IsIn` treats sloped Blocks as full in rules | `game/Assets/Lantern/Rules/Making/Slopes.cs` |
| Light | `Full` 60, `Air` 10 per step, `Solid` 50 per step, `DaylightInTheBright` 10 (`110` sky), `DaylightInTheDim` 3; `Lamp` shines `12` (`130` at Spot) | `game/Assets/Lantern/Rules/Light.cs`, `ObjectType.cs` |
| Rooms | `Least` 30, `Most` 400, `LeastHigh` 3, `SickNear` 12; needs `Door`, `IsRoomLight`, `IsRoomTable`, `IsRoomChair`, closed 4-connected boundary (`CarriesFeet` or `Door`), and `IsBuilt` back wall on every interior Spot | `game/Assets/Lantern/Rules/RoomCheck.cs`, `ObjectType.cs` |
| Traps (3C.2) | Trip thread length 3 (`y = 35..38`), reset 1 s; Pin organ red key 0.6 s, 5 pins (`0.60..1.00` s) flying 12 at 16, 26 player / 21 Mob damage, reset 2 s from last pin stop (`3.75` s ready) | `docs/sandbox/step-3-numbers.md` |

---

## 1. The feel World (`200 × 100` Blocks)

Origin `(0, 0)` is lower-left; row `99` is printed first and row `0` last. `x = 0..199`, `y = 0..99`. Surface ground is `y = 50` (player feet at `y = 51`).

- **Back walls:** every Spot with `y <= 50` starts with a natural back wall (`Stone` everywhere: the code has no back wall of soil), **except** inside the swing-gap pit (`78..91 × 41..50`) which has open sky behind it. Both `#8a` (`151..160 × 51..55`) and `#8b` (`165..174 × 51..55`) interiors start with **`BuiltTimber`** back walls so `#8b` has **exactly one fault**.

```text feel_world 200x100
99  EE....................................................................................................................................................................................................EE
98  EE....................................................................................................................................................................................................EE
97  EE....................................................................................................................................................................................................EE
96  EE....................................................................................................................................................................................................EE
95  EE....................................................................................................................................................................................................EE
94  EE....................................................................................................................................................................................................EE
93  EE....................................................................................................................................................................................................EE
92  EE....................................................................................................................................................................................................EE
91  EE....................................................................................................................................................................................................EE
90  EE....................................................................................................................................................................................................EE
89  EE....................................................................................................................................................................................................EE
88  EE....................................................................................................................................................................................................EE
87  EE....................................................................................................................................................................................................EE
86  EE....................................................................................................................................................................................................EE
85  EE....................................................................................................................................................................................................EE
84  EE....................................................................................................................................................................................................EE
83  EE....................................................................................................................................................................................................EE
82  EE....................................................................................................................................................................................................EE
81  EE....................................................................................................................................................................................................EE
80  EE....................................................................................................................................................................................................EE
79  EE....................................................................................................................................................................................................EE
78  EE....................................................................................................................................................................................................EE
77  EE....................................................................................................................................................................................................EE
76  EE....................................................................................................................................................................................................EE
75  EE....................................................................................................................................................................................................EE
74  EE....................................................................................................................................................................................................EE
73  EE....................................................................................................................................................................................................EE
72  EE....................................................................................................................................................................................................EE
71  EE....................................................................................................................................................................................................EE
70  EE....................................................................................................................................................................................................EE
69  EE....................................................................................................................................................................................................EE
68  EE....................................................................................................................................................................................................EE
67  EE....................................................................................................................................................................................................EE
66  EE....................................................................................................................................................................................................EE
65  EE....................................................................................................................................................................................................EE
64  EE....................................................................................................................................................................................................EE
63  EE....................................................................................................................................................................................................EE
62  EE....................................................................................................................................................................................................EE
61  EE....................................................................................................................................................................................................EE
60  EE....................................................................................................................................................................................................EE
59  EE..............................................----..................................................................................................................................................EE
58  EE....................................................................................................................................................................................................EE
57  EE...................................######...........................................................................................................................................................EE
56  EE....................................####.....------......o.......o.......o..........................................dd..............................wwwwwwwwwwww..wwwww.wwwwww......................EE
55  EE.........................................................T.......T.......T.....o......o.....................T......dddd.............................w..........w..w..........w......................EE
54  EE.........................................................T.......T.......T..................................T.....dddddd............................w..........w..w..........w......................EE
53  EE............................dd..............--------.....T.......T.......T..................................T...dddddddddd..........................w..........w..w..........w......................EE
52  EE....S.....................dddddd.....##..................T.......T.......T..................................T..dddddddddddd.........................D..........D..D..........D......................EE
51  EE....S...L...............dddddddddd.######................T.......T.......T......................ss.r..ii....T.dddddddddddddd........................D.L.AA.C...D..D.L.AA.C...D.c.KK.BB.L............EE
50  EEdddddddddddddddddddddddddddddddddddddddddddddd----dddddddddddddddddddddddddd..............dddddsssrrrhhhhdddddddddddddddddddd----dddddddddddddddddddwwwwwwwwwwwwddwwwwwwwwwwwwdddddddddddddddd----ddEE
49  EEdddddddddddddddddddddddddddddddddddddddddddddd....dddddddddddddddddddddddddd---...........dddddsssrrrhhhhddddddddddvvvvdddddd....ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd....ddEE
48  EEdddddddddddddddddddddddddddddddddddddddddddddd....dddddddddddddddddddddddddd..............dddddsssrrrhhhhddddddddddvvvvdddddd----ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd----ddEE
47  EEdddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd..............dddddsssrrrhhhhdddddddddddddddddddd....ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd....ddEE
46  EEdddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd---...........dddddsssrrrhhhhdddddddddddddddddddd----ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd----ddEE
45  EEdddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd..............ddddddddddddddddddddddddddddddddddd....ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd....ddEE
44  EE############################################################################..............###################################....#####################################............................##EE
43  EE############################################################################----..........###################################----####..............###################........................----##EE
42  EE############################################################################..............###################################....####.......o......###################............................##EE
41  EE############################################################################..............###################################....####..............###################............................##EE
40  EE#############################################################################################################################----####..............###################.......---------........----##EE
39  EE#############################################################################################################################....####..............###################............................##EE
38  EE#############################################################################################################################......................vv#################...........t................##EE
37  EE#############################################################################################################################----..................vv#################.....------:------......----##EE
36  EE#############################################################################################################################......................vv#################...........:................##EE
35  EE#############################################################################################################################......................###################....P......t................##EE
34  EE####################################################################################################################################################################################################EE
33  EE####################################################################################################################################################################################################EE
32  EE####################################################################################################################################################################################################EE
31  EE####################################################################################################################################################################################################EE
30  EE####################################################################################################################################################################################################EE
29  EE####################################################################################################################################################################################################EE
28  EE####################################################################################################################################################################################################EE
27  EE####################################################################################################################################################################################################EE
26  EE####################################################################################################################################################################################################EE
25  EE####################################################################################################################################################################################################EE
24  EE##################vvv################################vvv#########################################################vvv################################################################################EE
23  EE##################vvv################################vvv#########################################################vvv################################################################################EE
22  EE##################vvv################################vvv#########################################################vvv################################################################################EE
21  EE####################################################################################################################################################################################################EE
20  EE####################################################################################################################################################################################################EE
19  EE####################################################################################################################################################################################################EE
18  EE####################################################################################################################################################################################################EE
17  EE####################################################################################################################################################################################################EE
16  EE####################################################################################################################################################################################################EE
15  EE####################################################################################################################################################################################################EE
14  EE####################################################################################################################################################################################################EE
13  EE####################################################################################################################################################################################################EE
12  EE####################################################################################################################################################################################################EE
11  EE####################################################################################################################################################################################################EE
10  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
09  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
08  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
07  EEhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
06  EEhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
05  EEhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhiiihhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
04  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
03  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
02  EEhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhEE
01  EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
00  EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
```

### Key (from `BlockType.cs`, `WorldText.cs`, and `trap-test-worlds.md`)

| Mark | Meaning | Rules |
|---|---|---|
| `.` | Air (`BlockKind.None`) | Non-solid, lets light through |
| `E` | Frame (`BlockKind.Frame`) | World edge, `Ground.Shell`, never dug |
| `#` | Stone (`BlockKind.Stone`) | `Ground.Firm`, hardness 1, holds Tether |
| `d` | Meadow soil (`BlockKind.MeadowSoil`) | `Ground.Firm`, hardness 1, holds Tether |
| `r` | Rubble (`BlockKind.Rubble`) | `Ground.Loose`, hardness 1, falls when undercut, no Tether |
| `s` | Silt (`BlockKind.Silt`) | `Ground.Loose`, hardness 1, no Tether |
| `h` | Hard stone (`BlockKind.HardStone`) | `Ground.Firm`, hardness 3 (needs Bell pick) |
| `v` | Brass ore (`BlockKind.BrassOre`) | `Ground.Firm`, hardness 1 |
| `i` | Cold iron ore (`BlockKind.ColdIronOre`) | `Ground.Firm`, hardness 3 (needs Bell pick) |
| `w` | House timber (`BlockKind.HouseTimber`) | `Ground.Firm`, hardness 1, gives `Timber` |
| `-` | Platform (`BlockShape.Platform`) | Passable upwards, drop through with Down |
| `S` | Start (`ObjectKind.Start`, 1 × 2) | `(6, 51..52)`, `L` lit lamp at `(10, 51)` |
| `L` | Lamp (`ObjectKind.Lamp`, 1 × 1) | Shines `12` (`IsRoomLight`) |
| `o` | Hook (`ObjectKind.Hook`, 1 × 1) | Holds Tether, non-solid |
| `T` | Tree (`ObjectKind.Tree`, 1 × 5) | Non-solid, felled with axe for `Timber` |
| `D` | Door (`ObjectKind.Door`, 1 × 2) | Opens/closes (`RoomCheck` boundary) |
| `A` | Table (`ObjectKind.Table`, 2 × 1) | `IsRoomTable` (distinct from `T` Tree) |
| `C` | Chair (`ObjectKind.Chair`, 1 × 1) | `IsRoomChair` |
| `c` | Chest (`ObjectKind.Chest`, 1 × 1) | World storage, 40 places |
| `K` | Workbench (`ObjectKind.Workbench`, 2 × 1) | Station (distinct from `W` in `WorldText.cs`) |
| `B` | Bed (`ObjectKind.Bed`, 2 × 1) | Sets wake spot; speeds clock `5×` when all lie down |
| `P`, `t`, `:` | Pin organ (`P`), Trip thread (`t`, `:`) | `3C.2` trap cellar |

### Stations from left to right

| # | Columns (`x`) | What is there | What it tests (1 line) | What "feels wrong" looks like |
|---:|---|---|---|---|
| **1** | `2..25` | Flat `d` at `y = 50`, `S` at `(6, 51)`, `L` at `(10, 51)` | Full run speed (`9` Blocks/s), accel (`90`), decel (`110`), camera follow (`cameraSize = 7`) | Spirit feels sluggish to start, slides after stopping, or camera lags/jitters |
| **2** | `26..43` | 2-wide steps up/down (`26..35`, `y = 51..53`), stepped stone mound (`37..42`, `y = 51..52`) under ceiling overhang (`37..42`, `y = 56..57`) | Walking up/down 1-Block steps without jumping, ceiling slopes (`Slopes.ShapeAt`) and floor slopes (`cutFloors`) | Spirit snags on 1-high steps or gets stuck under the sloped ceiling overhang |
| **3** | `45..56` | Ground-level `-` over pit `48..51` (`y = 48..50`), plus 3-tier `-` tower (`y = 53, 56, 59`) | Jumping up `3` (`jumpHeight = 3.5`) and dropping down through one-way Platforms (`#38`) | Jump clips the ceiling platform, or dropping through catches the next `-` by mistake |
| **4** | `57..95` | Three oak trees (`59, 67, 75`, `o` at `y = 56`, `8` apart), then `14`-wide gap (`78..91`) with `o` at `(81, 55)` and `(88, 55)` and left return pit (`y = 40..50`, `-` at `43, 46, 49`) | Continuous oak-to-oak Tether swings (`reach = 6`, `Stickiness = 0.08`) and a `14`-Block swing-only gap (`> 11.7` jump+dash) with safe climb back to `(77, 51)` | Aim flickers between hooks and trunks, snags floor, or falling into the pit traps the player |
| **5** | `96..107` | Loose `s` (`97..99`) and falling `r` (`100..102`) beside `h` (`103..106`) and `i` (`104..105, 51`) | Digging speed (`3.0` Loose vs `1.5` Firm), falling `Rubble` (`LooseGround`), Tether refusing `Loose`, and `Refusal.PickTooWeak` on hardness `3` | Digging outruns walking (`9`), `r` hangs in midair when undercut, or hard stone gives no clear refusal |
| **6** | `109..125` | `T` tree (`110`), stepped `d` hill (`112..125`, up to `y = 56`) with `v` brass ore (`117..120, 48..49`) | Felling a tree, digging a shaft down `Body.Reach = 5`, mining brass, and placing Blocks/Platforms to climb out | Tree/ore blocks fail to drop items, shaft digging hits wrong Spot, or climbing back out snags |
| **7** | `126..150` | Shaft `127..130` (`-` at `37, 40, 43, 46, 48, 50`) bending into dark chamber `135..148 × 35..43`, `o` at `(142, 42)`, `v` at `(149..150, 36..38)` | Darkness (`0` light before placing a lamp), first `Lamp` lighting (`130` beside it, 10 less with each Block, `Full` is 60: a lamp in the middle, about `x = 141`, lights both ends; one at the shaft leaves the far side dark), and Tether on `Firm` stone vs `o` in the dark | Cave leaks daylight (`> 0`), lamp fails to light the walls/ore, or stone corners block Tether line of sight |
| **8a** | `150..161` | Closed `10 × 5` room (`50` Spots, `w`, `D` at `150, 161`, `L`, `AA`, `C`, built timber back wall) | Valid `RoomCheck` (`WallsClosed`, `BackWallsComplete`, `Size = 50`, `Height = 5`) and Door `E` report | Door `E` reports a false missing wall/furniture, or Mobs spawn inside the built back wall |
| **8b** | `164..175` | Same `10 × 5` room (`w`, built timber back wall, `D`, `L`, `AA`, `C`) with **1 missing ceiling Block at `(169, 56)`** | Single-fault `RoomCheck` (`WallsClosed = false`, `NearestGap = (169, 56)`) and live repair by placing `1` Block. **Ask at the right door (175, 51):** the left one tells of the open space between the two rooms, `(163, 56)`, because that side is the smaller one; once `(169, 56)` is filled both say it is a room | Draught/missing spot isn't clear to the player, or placing `(169, 56)` fails to flip the room to valid |
| **9** | `176..187` | Lit patio (`y = 50`) with `c` `(177, 51)`, `KK` `(179..180, 51)`, `BB` `(182..183, 51)`, `L` `(185, 51)` | Opening Chest, crafting at Workbench (`By hand` / `Workbench`), setting wake point at Bed/Lamp, and saving/reloading | Craft fails with materials in bag, wake spot reverts to `(6, 51)`, or Chest/placed edits vanish on reload |
| **10** | `168..195` | Cellar `168..191 × 34..44` entered via shaft `192..195`; `P` at `(172, 35)`, `t` at `(179, 35)` & `(179, 38)`, `:` at `36..37`, `-` at `37` & `40` | `3C.2` Trip thread (`1 s` reset) firing Pin organ (`0.60 s` warning, `5` pins across `173..184`, `2 s` reset) with `y = 37` and `y = 40` escapes | Pin warning isn't visible/readable before pins fire, crossing `:` high at `40` still triggers, or Host/Guest disagree on hit |

**Python check (from scratch, parsing this page):** verified `100` lines × `200` columns, key-only characters, `Slopes.IsCorner` on `#2`, `walk_reachable` confirming **every** standable spot (pits, shafts, caves, rooms) climbs back to surface by jumps `<= 3` with zero tools and `14`-wide gap stays swing-only (`dist <= 6.0`, `14 > 11.7`/`12.5`), `Light` (`0` before a lamp; `>= 60` within 7 Blocks of it after), `RoomCheck` (`#8a` = `50` Spots closed, `#8b` = `1`-gap fault turning `50` Spots closed when `(169, 56)` is filled), and trap cellar round trip. *(If useful for later hand-drawn test Worlds, this `~200`-line check script can be promoted to `tools/` later.)*

---

## 2. The prepared World for Part D (one real fight and coming home)

Prepared mid-World save on the `800 × 240` step-2 recipe (`WorldRecipe.Larger`, Belfry right, Start at `x = 400, y = 191`), checked against [the first two hours](first-two-hours.md) and [tools/recipes.json](../../tools/recipes.json).

- **Day & hour:** **Bright 3, minute 48** (`WorldClock.Time = 2880` s, `Day = 2`, `IntoDay = 0` s, full `15` minutes of Bright ahead; matches `first-two-hours.md`: *44–54, Bright 3 from 48, Great-Uncle Gulp*).
- **Forge:** **Forge 2** (`20 stone, 8 Scrap, 3 lamp oil`, stage `1` at Workbench). *(Forge 3 waits for `10 bell bronze` from Old Hush.)*
- **Base (`x = 395..445` near Start `400`):**
  1. **Converted Crooked House** (`16 × 8` = `128` interior Spots, `2` Doors, built timber back wall, `Lamp`, `Table`, `Chair`) — beaten in Dim 1 (`Nobody Home`), **Crumb** lives here.
  2. **Player-built workshop room** (`12 × 5` = `60` interior Spots, `Door`, built back wall, `Lamp`, `Table`, `Chair`, `Bed` from `10 timber, 2 felt, 6 buttons`, `Workbench`, `Forge 2`, `3` player `Chests` within `16` Blocks holding `40 Stone`, `40 Timber`, `16 Brass ore`, `12 Scrap`, `6 Lamp oil`, `6 Snipper iron`) — **Peg** lives here.
- **Residents living in the Base:** **Crumb** (found under Start at minute 4) and **Peg** (found in Under-streets around minute 39). *(No Dot, Pling, Dab or Hem — those arrive in steps 3–4.)*
- **Host (Wick) carries and wears:**
  - *Tools:* Scrap pick (power `1`), Snipper axe & hammer (`6 snipper iron, 4 brass bars` at Forge 2).
  - *Armour:* none (or craft `Lamplighter boots` at Forge 2 for `10 brass bars, 10 snipper iron`); `100` max health (`0` spare flames spent so boss hits match stage 2 numbers).
  - *Weapons:* **Stray Hand** (starting, Steel 1), **Springbow** (`10 Scrap, 2 bed springs, 4 timber`, Shot 1), **Pocket Candle** (`3 candle wax, 4 lampcaps, 2 Scrap`, Spark 1), plus **12 brass bars** (enough to upgrade one weapon to stage 2 = `8 brass bars` at Forge 2 right before leaving, with `4` left for hooks).
  - *Supplies & coins:* `2` **Rest potions** (bought from Crumb at `30` coins each; no Brewing Shelf in step 2), `10` **Lamps**, `20` **Platforms**, `30` **MeadowSoil**, `120` coins, plus `3` throwable items to wake Great-Uncle Gulp (`1 Lampcap`, `1 Glowbud`, `1 Silt`).
- **Guest (Reed) carries and wears:**
  - *Tools:* Scrap pick (power `1`), starting axe, step-2 free Hammer.
  - *Armour:* none; `100` max health.
  - *Weapons:* **Stray Hand** (Steel 1), **Nine Skips** (`9 flat stones`, Shot 1), **Walking Kettle** (`14 Scrap, 1 bed spring, 2 lamp oil`, Flock 1), `20` **Rope shots** (`1 thread wax, 2 Scrap` per 10, Stage 2), plus **10 brass bars** (enough for one stage-2 weapon upgrade = `8 brass bars` at Forge 2).
  - *Supplies & coins:* `2` **Rest potions** (from Crumb), `10` **Lamps**, `20` **Platforms**, `30` **Stone**, `120` coins.
- **Boss & wake distance:**
  - **Primary fight — Great-Uncle Gulp (`1,050` solo / `1,400` 2-player health):** Pond green in the west Meadow (`x = 260..319`, empty cottage plot `260..267`, unlit lamp `269`, dry pond `271..284`, digging green `286..310`). **Walk from Start (`400`) to pond edge (`284`): `116` Blocks (`~12.9 s` at `9` Blocks/s).** Woken by throwing the `3` distinct materials (`Lampcap`, `Glowbud`, `Silt`) into the pond on Bright 3; **do not** throw weapons, tools or worn gear (he spits them back).
  - **Alternative if Belfry is wired first — Old Hush (`Belfry` at `x = 490..521`):** **Walk from Start (`400`) to west door (`490`): `90` Blocks (`10.0 s` at `9` Blocks/s).** Woken by jumping and hitting the Clapper.

*(Verified: nothing in Part D requires Bell bronze, The Reel, Cold iron, Brewing Shelf, or step 3 items.)*

---

## 3. Two people in the feel World

1. **Swing-only gap (`#4`, `x = 78..91`):** If one player falls into the return pit (`y = 40..50`) while the friend reaches `(92, 51)`, the standing friend taps their Tether (`<= 0.18 s`, `pullSpeed = 18`) to pull them straight onto the east lip instead of climbing the 3-tier pit. Players can also swing directly off each other mid-gap.
2. **Dark cave (`#7`, `x = 135..148`):** Before placing the first `Lamp`, one player carries light or fires Pocket Candle while the other mines brass `v` (`149..150`); holding Tether + Heal passes `3` Light in `0.8 s` (`Tether.asset`).
3. **One-fault room (`#8b`, `x = 164..175`):** One player checks the report of the right Door from inside (`RoomCheck.FromDoor` inspects the player's side) while the friend plugs `(169, 56)` from outside so both watch the room flip to valid at once.
4. **Trap cellar (`#10`, `x = 168..195`):** One triggers the Trip thread at `(179, 35..38)` while the friend sees the `0.60 s` red-key warning on `P` (`172, 35`) and pulls them onto `y = 37` Platforms — or revives them as a **Ghost** if hit repeatedly.

---

## 4. Open questions and small decisions settled

- **Small decisions settled (LD):**
  1. Kept the feel World at exactly `200 × 100` (`y = 50` surface) so all 10 stations sit on one readable horizon with full room above for swings and below for the dark cave, deep strata, and `24 × 11` trap cellar.
  2. Put the swing-gap return Platforms on the **left wall only** (`x = 78..81`), so falling in never soft-locks anyone and also never lets a walker bypass the `14`-wide swing gap through the pit.
  3. Used `A` for `Table` and `K` for `Workbench` in the grid key so they do not collide with `T` (`Tree`) or `W` (`StreetLamp` in `WorldText.cs`).
- **Settled by the Producer, 2026-12-26:** 1. **Old Hush first,** since the Bell of step 0 already runs in Unity; Great-Uncle Gulp after it. 2. **Yes,** the check becomes a tool together with the loader for this World.
- **The questions were:**
  1. **Which boss does Part D wire first — Great-Uncle Gulp or Old Hush?** *Recommendation:* **Old Hush** if reusing `BellBoss` from Step 0 speeds up the thin World slice (`#38`), or **Great-Uncle Gulp** if `UncleMould` is wired first; the Part D list supports both at `90` and `116` Blocks from Start.
  2. **Should the scratch check script (`~200` lines) become a `tools/feel_world_check.py` check later?** *Recommendation:* **Yes, once `#38` adds a loader for the fixed feel World**, so `WorldText` and `RoomCheck` edits never drift from this sheet.
