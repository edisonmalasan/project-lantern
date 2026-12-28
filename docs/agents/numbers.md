# Numbers given out: Items, Mobs, Objects, messages and versions

Split out from [STATE.md](../STATE.md) and checked directly against the C# code on **2026-12-28, 09:36** across `origin/next-playtest` (`29003345`), `origin/feat/friend-digs` (`952de02e`), `origin/feat/world-cues` (`77c198f3`), `origin/feat/crumb-return` (`eb22d47d`), `origin/feat/shop-swap` (`4a301cb9`), `origin/feat/shop-take-back` (`93f0029a`), and `origin/feat/unity-world` (`bde28584`). U2–U8, U4b (`feat/plain-looks`), `feat/shell-fixes`, `feat/shop-swap` and `feat/shop-take-back` add no new enum or message numbers. **Where a sheet and code differ, code wins.** Never change an existing saved or sent number; add new ones at the end.

## Next free numbers (take from here; ask the Producer before claiming)

| Kind | File | Highest in `next-playtest` | Kept on open branches / reserved | **Next free** |
|---|---|---|---|---|
| `ItemKind` | `Item.cs` | 148 (`ColdIronBar`) | 137–138 (2J res.), 146 (`The Other Boot`, 2S res.) | **149** |
| `MobKind` | `Mob.cs` | 44 (`FourHump`) | — | **45** |
| `ObjectKind` | `ObjectType.cs` | 40 (`Forge3`) | — | **41** |
| Request (`MessageKind`) | `Messages.cs` | 200 (`CrossLine`) | 59 (2J), 60 (2K), 62 (2T), 63 (`Sit`, 2L); 64 is `Welcome`; **201** (`SwingHand` in code on `feat/friend-digs` `952de02e`, `feat/world-cues` `77c198f3` & `feat/unity-world` `bde28584`) | **202** |
| Host message (`MessageKind`) | `Messages.cs` | **148** (`MobHit`, merged `f309c523`) | 137 (2I), 139 (2J), 140–141 (2K), 143–144 (2T), 145 (2S); **149** (`FriendHand`, `feat/friend-digs`+); **150** (`WorldCue`, in code on `feat/world-cues` `77c198f3` & `feat/unity-world` `bde28584`) | **151** |
| `Refusal` | `Refusal.cs` | 26 (`NotForSale`) | — | **27** |
| `MobAct` | `MobsThere.cs` | 25 (`Along`) | 26–27 (reserved for Postman 2T) | **28** |
| `MobEnd` | `MobsThere.cs` | 3 (`OutOfReach`) | 4 (reserved for Postman 2T) | **5** |
| `ThreadTo` | `ThreadEnd.cs` | 9 (`Helper`) | — | **10** |
| `HurtOf` | `Life.cs` | 6 (`Trap`) | — | **7** |
| `Messages.Version` | `Messages.cs` | **53** (`merge/gulp-gate` merged) | **54** (`feat/friend-digs` `952de02e`), **55** (`feat/world-cues` `77c198f3` & `feat/unity-world` `bde28584`), **56** (in code on `feat/crumb-return` `eb22d47d`, `#92` sent-home flag in `Resident`, no new message) | **57** |
| `SaveFile.Version` | `SaveFile.cs` | **15** (`TrapVersion`) | — | **16** |
| `PackedChunk.Version` | `PackedChunk.cs` | 2 (paint) | 3 (reserved for liquids, step 4a) | **3** |
| `Saves.KnownKinds` | `Saves.cs` | 5 | Stays 5 across all active branches until next game with players | **5** |

## Versions

| Format | Current (`next-playtest`) | Open branches / history |
|---|---|---|
| `Messages.Version` | **53** (`merge/gulp-gate` merged) | Merge order: **54** `feat/friend-digs` (`952de02e`) → **55** `feat/world-cues` (`77c198f3`) → **56** `feat/crumb-return` (`eb22d47d`, sent-home flag in `Resident` 136, no new message). Bump by 1 on every merge that changes a message |
| `SaveFile.Version` (World & character) | **15** (`TrapVersion`) | 9 face, 10 rooms, 11 Crumb (`ResidentVersion`), 12 personal chests (`PersonalVersion`), 13 paint (`PaintVersion`), 14 shop (`ShopVersion`), 15 traps (`TrapVersion`) |
| `PackedChunk.Version` | **2** | 1 base 6-row Chunk, 2 adds Block & wall paint, **3** reserved for liquids |
| `Saves.KnownKinds` | **5** | Shared across all new kinds since the last game with players (`WithHammers = 5` in `SaveFile.cs`) |

## `ItemKind` (`game/Assets/Lantern/Rules/Item.cs`)

| Range | Status | Items |
|---|---|---|
| 0–61 | Merged | `None` (0), step 1 Blocks/ores/materials/stations/tools/furniture/weapons (`Stone`..`Doorknocker`) |
| 62–66 | Merged | Gulp: `Jelly`, `FlowerSeed`, `Honey`, `BouncingBoots`, `Glowbud` |
| 67 | Merged | `MeadowSoil` |
| 68–76 | Merged | Meadow Mobs & acorns: `MossWool`, `RootHorn`, `HardHead`, `PatchCloth`, `TurnipLantern`, `TurnipGrin`, `Velvet`, `DirtyFingernails`, `Acorn` |
| 77–83 | Merged | Great-Uncle Gulp: `SoftLanding`, `PondOnAStick`, `StayThere`, `TenDrops`, `LittleUncle`, `Boat`, `AppleTree` |
| 84–89 | Merged | `LamplighterCoat`, `LamplighterBoots`, `RestPotion`, `SleepyBells`, `Reel` (flag only), `Hammer` |
| 90–99 | Merged | Whitewood & Dunes ground/plants: `Snow`, `FrozenSoil`, `Ice`, `Sand`, `Sandstone`, `CutSandstone`, `FirCone`, `Cactus`, `FrostMint`, `Saltwort` |
| 100–101 | Merged | Owlet: `DandelionDown`, `RoundEyes` |
| 102–109 | Gap | Comment in `Item.cs`: *"102 to 109 are given out as well"* (unused in enum; do not reuse) |
| 110–118 | Merged | Whitewood Mobs & weapons: `Fur`, `OneMoreCoat`, `SnowRoller`, `WhiteHide`, `Claw`, `HoldYourBreath`, `SummerGem`, `ThumbSkates`, `Icicle` |
| 119 | Gap | Comment in `Item.cs`: *"119 is given out as well"* (unused in enum; do not reuse) |
| 120–122 | Merged | Dunes Mobs: `BucketAndSpade`, `Bandage`, `ShoppingList` |
| 123–126 | Merged | Built back walls (#89): `StoneWall`, `TimberWall`, `BrickWall`, `GlassWall` |
| 127–131 | Merged | Dunes Mobs: `Bone`, `ThighBone`, `StripedSkin`, `LongBone`, `ParasolHat` |
| 132–133 | Merged | Old Hush (#80): `BellPull`, `UnderGlass` |
| 134–136 | Merged | Pantomime Camel: `Sacking`, `WoodenHead`, `CamelSpit` |
| 137–138 | Reserved (not in code) | 2J Peg: `Bun` (137), `Cold bun` (138) |
| 139–142 | Merged | Paint (2K): `PaintPot` (139), `Brush` (140), `PaintRoller` (141), `Scraper` (142) |
| 143–145 | Merged | Lost Postman (2T): `Stamp` (143), `MapLetter` (144), `ReturnedPost` (145) |
| 146 | Reserved (not in code) | 2S: `The Other Boot` |
| 147–148 | Merged | 3F.1: `Forge3` (147), `ColdIronBar` (148) |

## `MobKind`, `MobAct`, `MobEnd` (`Mob.cs`, `MobsThere.cs`)

| Enum | Range | Status | Entries |
|---|---|---|---|
| `MobKind` | 0–7 | Merged | `None` (0), `Trundler`, `WickSnipper`, `Downpipe`, `SiltDiver`, `MothLamp`, `ButtonThief`, `LostPostman` (7) |
| `MobKind` | 8–26 | Gap | Unused historical gap (do not reuse) |
| `MobKind` | 27–32 | Merged | Meadow: `Gulp`, `LuckyGulp`, `HillRam`, `Crowcoat`, `ChimneyMole`, `DandelionOwlet` |
| `MobKind` | 33–38 | Merged | Whitewood: `FrostGulp`, `SevenCoats`, `StillComing`, `NineBreaths`, `UmbrellaBat`, `SummerBeetle` |
| `MobKind` | 39–44 | Merged | Dunes: `SandGulp`, `KindShade`, `NobodysTracks`, `PantomimeCamel`, `LooseEnd`, `FourHump` |
| `MobAct` | 0–25 | Merged | `Goes`..`Bare` (0–12), `Flag`..`WoundPot` (13–16), `Slides`/`Flies`/`Drops` (17–19), `Noose`..`Blind` (20–23), `InJar` (24), `Along` (25) |
| `MobAct` | 26–27 | Reserved (not in code) | Lost Postman (2T) |
| `MobEnd` | 1–3 | Merged | `Beaten` (1), `TakenAway` (2), `OutOfReach` (3) |
| `MobEnd` | 4 | Reserved (not in code) | Lost Postman (2T) |

## `ObjectKind` (`ObjectType.cs`)

| Range | Status | Objects |
|---|---|---|
| 0–27 | Merged | `None` (0), step 1 objects & furniture (`Start`..`Popper`), `Crumb` (27) |
| 28–29 | Merged | Great-Uncle Gulp: `Boat` (28), `AppleTree` (29) |
| 30–33 | Merged | Meadow places & Peg: `EmptyPlot` (30), `UnlitLamp` (31), `Signpost` (32), `Peg` (33) |
| 34–38 | Merged | Side-land plants: `Fir` (34), `Palm` (35), `Cactus` (36), `FrostMint` (37), `Saltwort` (38) |
| 39–40 | Merged | `MemoryLamp` (39), `Forge3` (40) |

## `MessageKind` (`Messages.cs`)

**Requests from a Guest (1–63, then 200+; 64 is Host's `Welcome`):**

| Range | Status | Requests |
|---|---|---|
| 1–51 | Merged | `Hello` (1), `ChunkAgain` (2), `Dig`..`TakeShape` (3–51) |
| 52–58 | Merged | `PlaceWall` (52), `BreakWall` (53), `WatchDoor` (54), `StopWatching` (55), `EscapeNoose` (56), `Shop` (57), `UsePersonal` (58) |
| 59–60 | Reserved (not in code) | 59 Peg (2J), 60 `Paint` (2K slice 3) |
| 61 | Merged | `ReturnLetter` (61, 2T slice 2) |
| 62–63 | Reserved (not in code) | 62 Postman (2T slice 3+), 63 `Sit` (2L slice 6) |
| 200 | Merged | `CrossLine` (200, 3C.2) |
| 201 | On `feat/friend-digs`+ | `SwingHand` (201, U10; in code on `952de02e`, `77c198f3`, `bde28584`) |

**Messages from the Host (64–199):**

| Range | Status | Messages |
|---|---|---|
| 64–109 | Merged | `Welcome` (64)..`StartsAgain` (109) |
| 110–111 | Gap | Unused in `Messages.cs` |
| 112–136 | Merged | `Helpers` (112)..`Ball` (127), `Ice` (128), `Noose` (129), `Face` (130), `DoorReport` (131), `Marks` (132), `Roller` (133), `Jars` (134), `Counter` (135), `Resident` (136) |
| 137 | Reserved (not in code) | `Advice` (2I Ask Crumb) |
| 138 | Merged | `Personal` (138, Four-Hump chests) |
| 139–141 | Reserved (not in code) | 139 Peg (2J), 140 Paint answer, 141 `Painted` (2K slice 3) |
| 142 | Merged | `LetterTurned` (142, 2T slice 2) |
| 143–145 | Reserved (not in code) | 143–144 Postman (2T slice 3+), 145 `Boot` (2S) |
| 146–148 | Merged | `Trap` (146, 3C.2), `Left` (147, 3S.2 slice 1), `MobHit` (148, `#69` merged `f309c523`) |
| 149 | On `feat/friend-digs`+ | `FriendHand` (149, U10; in code on `952de02e`, `77c198f3`, `bde28584`) |
| 150 | On `feat/world-cues`+ | `WorldCue` (150, S5 `#41`; in code on `77c198f3` & `bde28584`) |

## `Refusal`, `ThreadTo`, `HurtOf`, `SpiritMove`

| Enum | Range | Status | Entries |
|---|---|---|---|
| `Refusal` (`Refusal.cs`) | 0–26 | Merged | `None` (0)..`WallThere` (21), `NoLight` (22), `ShopShut` (23), `TooFewCoins` (24), `SoldOut` (25), `NotForSale` (26) |
| `ThreadTo` (`ThreadEnd.cs`) | 0–9 | Merged | `Nothing` (0), `Block`, `Object`, `Player`, `Mob`, `Lamp`, `BossPart`, `LooseEnd` (7), `CamelHead` (8), `Helper` (9) |
| `HurtOf` (`Life.cs`) | 1–6 | Merged | `Mob` (1), `Boss` (2), `Bee` (3), `Host` (4), `Ball` (5), `Trap` (6) |
| `SpiritMove` (`SpiritMotion.cs`) | 14 + 6 planned | Ready in data | Keep the 14 existing numbers unchanged; the 6 dig-and-place moves sit in `mask-motion-next.json` (`dbcf2185`), added to C# after `Hurt` and before `Gap` |
