# Numbers given out: Items, Mobs, Objects, messages and versions

Split out from [STATE.md](../STATE.md) and checked directly against the C# code on **2026-12-28, 15:08** across `origin/next-playtest` (`9103a643`), `origin/feat/nobody-fetch-sit` (`93fbc0ae`), `origin/feat/nobody-house-won` (`534f62a7`), `origin/feat/paint-strokes` (`4d639f8c`), `origin/feat/thigh-bone` (`d2af2ea0`), `origin/feat/camel-spit` (`751ee148`), `origin/feat/peg-knocks` (`2b26ec2c`), `origin/feat/night-schedule` (`7fd135e9`), `origin/feat/ask-sources` (`76d19006`), `origin/feat/ask-met` (`b1c4dc24`), and `origin/feat/unity-world` (`3aed95f6`). **Where a sheet and code differ, code wins.** Never change an existing saved or sent number; add new ones at the end.

## Next free numbers (take from here; ask the Producer before claiming)

| Kind | File | Highest in `next-playtest` | Kept on open branches / reserved | **Next free** |
|---|---|---|---|---|
| `ItemKind` | `Item.cs` | **153** (`ClaimTicket`) | 146 (`The Other Boot`, 2S), 151 (Cold Nose), 152 (Long Sting), 154–161 (`HouseNail`, `Latchkey`, `HouseDoor`, `HouseTable`, `HouseChair`, `HouseBed`, `HouseChest`, `HouseLamp`, #93 slice 8), 162–166 (Turnip, Cone, Shade and Cave lamp, Good Pick Hand, #91 finds), 167 (Brewing Shelf, `3I.1`) | **168** |
| `MobKind` | `Mob.cs` | **46** (`CrossUmbrella`) | 9 (`Oiler`), 10 (`StiltWheel`), 51 (`ChimeMite`): `3c`, #103. 47–50, 52, 53: the Caverns' six | **54** |
| `ObjectKind` | `ObjectType.cs` | 40 (`Forge3`) | 41–44 (Turnip, Cone, Shade and Cave lamp, #91 finds), 45 (Brewing Shelf, `3I.1`) | **46** |
| Request (`MessageKind`) | `Messages.cs` | **204** (`HideWear`) | 62 (2T), 63 (`Sit`, 2L); 64 is `Welcome`; 205 (going home), 206 (`DropHand`, Ten Drops on a thread, #74), 207 (Hard Head, #91 finds), 208 (Brewing Shelf, `3I.1`) | **209** |
| Host message (`MessageKind`) | `Messages.cs` | **154** (`ThighBone`) | 143–144 (2T), 145 (2S); 155 (`HomeAnswer`, going home), 156–157 (Long Sting), 158 (falling ground, #75 slice 3), 159 (`LitDrops`, #74), 160 (`PondRoll`, #74), 161 (silent feet and Fuse, `3H.2` slice 9) | **162** |
| `HomeResult` | going home (#101) | — | 15 Rested, 16 NoBed, 17 Bed, 18 MissedBed (own bed, Latchkey), 19 a carried letter (`merge/letters`) | **20** |
| `Refusal` | `Refusal.cs` | **28** (`TooFewTickets`) | — | **29** |
| `MobAct` | `MobsThere.cs` | 25 (`Along`) | 26–27 (reserved for Postman 2T) | **28** |
| `MobEnd` | `MobsThere.cs` | 3 (`OutOfReach`) | 4 (reserved for Postman 2T) | **5** |
| `ThreadTo` | `ThreadEnd.cs` | **10** (`LostThing`) | 11 (Long Sting, if needed) | **12** |
| `HitOn` | `WeaponHit.cs` | **6** (`LostThing`) | 7 (Long Sting, if needed) | **8** |
| `HelperMood` | `Helper.cs` | 5 | 6 (`Hides`), 7–9 (`Hauls`, `Holds`, `Climbs`), all Cold Nose | **10** |
| `MovedWhy` | `Life.cs` | 2 (`GotUp`) | 3 (`Home`, going home), 4 (`Pushed`, falling sand) | **5** |
| `HurtOf` | `Life.cs` | **7** (`Cactus`, #81) | — | **8** |
| `Messages.Version` | `Messages.cs` | **82** (the finds of the lands) | on trial: 83 the worn finds and 84 the uncle's last weapons (`merge/finds`), 85 the Brewing Shelf, 86 Crumb and the Great Cave (#102), 87 the Oiler (#103) | **88** |
| `SaveFile.Version` | `SaveFile.cs` | **22** (the own bed, going home, slice 7a) | **They merge in this order:** a file holds nothing of a branch that merges after it with a lower number. 16 is not used. 23 the Small World's Plan (`3a.1` slice 3; with it plan format 3 and maker step 56; step 57 is `3a.2`'s). 24 the Brewing Shelf (`feat/brewing-shelf`, proof 8), 25 Crumb and the Great Cave (#102, slice 1) | **26** |
| `PackedChunk.Version` | `PackedChunk.cs` | 2 (paint) | 3 (reserved for liquids, step 4a) | **3** |
| `Saves.KnownKinds` | `Saves.cs` | 5 | Stays 5 across all active branches until next game with players | **5** |

## Versions

- **`Messages.Version` merge rule:** each merge takes a number higher than the live one, whatever it was given; the only places to change are `Messages.cs` and the one check in `WorldMessagesTests.cs`.

| Format | Current (`next-playtest`) | Open branches / history |
|---|---|---|
| `Messages.Version` | **64** (Peg slice 1, #99) | 56 `feat/crumb-return`, 57 `feat/cactus-pricks` (#81), 59 `feat/conker` (#91); 60 paint strokes (#95), 61 #93 slice 6; open, each to be raised above the live one: 61 (`2R-1`), 62 (#93 s8), 63 (Thigh Bone), 64 (Peg `2J-1`), 65 (Camel Spit). Next free **66** |
| `SaveFile.Version` (World & character) | **15** (`TrapVersion`) | 9 face, 10 rooms, 11 Crumb (`ResidentVersion`), 12 personal chests (`PersonalVersion`), 13 paint (`PaintVersion`), 14 shop (`ShopVersion`), 15 traps (`TrapVersion`); reserved: 16 (`2R-1`), 17 (Peg), 18 (Ask Crumb s2). Next free **19** |
| `PackedChunk.Version` | **2** | 1 base 6-row Chunk, 2 adds Block & wall paint, **3** reserved for liquids |
| `Saves.KnownKinds` | **5** | Shared across all new kinds since the last game with players (`WithHammers = 5` in `SaveFile.cs`) |

**Recipes are numbered too**, by their place in `Recipe.All`, and that number is sent. New ones go at the very end, never in between, and the "never change" test in `RecipeTests` only ever grows. 0–38 up to the Conker, 39–44 the House pieces, 45 Cold Nose, 46 Long Sting. 47–52 the finds of the lands, 53 the Brewing Shelf, 54 the Rest potion at it (`feat/brewing-shelf`). Whoever joins next starts at 55.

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
| 146 | In code | 2S: `The Other Boot` |
| 147–148 | Merged | 3F.1: `Forge3` (147), `ColdIronBar` (148) |
| 149–150 | Merged | Conker (#91, `9103a643`): `Chestnut` (149), `Conker` (150) |

## `MobKind`, `MobAct`, `MobEnd` (`Mob.cs`, `MobsThere.cs`)

| Enum | Range | Status | Entries |
|---|---|---|---|
| `MobKind` | 0–7 | Merged | `None` (0), `Trundler`, `WickSnipper`, `Downpipe`, `SiltDiver`, `MothLamp`, `ButtonThief`, `LostPostman` (7) |
| `MobKind` | 9–10 | Reserved (not in code) | `Oiler` (9), `StiltWheel` (10): `3c`, #103 |
| `MobKind` | 8, 11–26 | Gap | 8 and 11–20 belong to the Mobs with these numbers in [the Mob sheet](../sandbox/mobs.md). Take none of the gap for anything else |
| `MobKind` | 27–32 | Merged | Meadow: `Gulp`, `LuckyGulp`, `HillRam`, `Crowcoat`, `ChimneyMole`, `DandelionOwlet` |
| `MobKind` | 33–38 | Merged | Whitewood: `FrostGulp`, `SevenCoats`, `StillComing`, `NineBreaths`, `UmbrellaBat`, `SummerBeetle` |
| `MobKind` | 39–44 | Merged | Dunes: `SandGulp`, `KindShade`, `NobodysTracks`, `PantomimeCamel`, `LooseEnd`, `FourHump` |
| `MobKind` | 45–46 | Merged | The Night: `CrossBoot`, `CrossUmbrella` |
| `MobKind` | 47–50 | Reserved (not in code) | Caverns: Stone Beard, The Lodger, Scatter Stone, Geode Crab |
| `MobKind` | 51 | Reserved (not in code) | `ChimeMite`: `3c`, #103 |
| `MobKind` | 52–53 | Reserved (not in code) | Caverns: Cave Gulp, Nine Hundred Years |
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
| 200–201 | Merged | `CrossLine` (200, 3C.2), `SwingHand` (201, U10) |
| 202 | Reserved (not in code) | `BuyStall` (2R) |
| 203 | Merged | `CastConker` (203, #91 `9103a643`) |
| 204 | Merged | `HideWear` (3H.1) |

**Messages from the Host (64–199):**

| Range | Status | Messages |
|---|---|---|
| 64–109 | Merged | `Welcome` (64)..`StartsAgain` (109) |
| 110–111 | Gap | Unused in `Messages.cs` |
| 112–136 | Merged | `Helpers` (112)..`Ball` (127), `Ice` (128), `Noose` (129), `Face` (130), `DoorReport` (131), `Marks` (132), `Roller` (133), `Jars` (134), `Counter` (135), `Resident` (136) |
| 137 | Merged | `Advice` (#100 slice 4, Ask Crumb) |
| 138 | Merged | `Personal` (138, Four-Hump chests) |
| 139–141 | Reserved (not in code) | 139 Peg (2J), 140 Paint answer, 141 `Painted` (2K slice 3) |
| 142 | Merged | `LetterTurned` (142, 2T slice 2) |
| 143–145 | 145 in code | 143–144 Postman (2T, on `merge/letters`), 145 `Boot` (2S) |
| 146–150 | Merged | `Trap` (146, 3C.2), `Left` (147, 3S.2 s1), `MobHit` (148, `#69`), `FriendHand` (149, U10), `WorldCue` (150, S5 `#41`) |
| 151–152 | Merged | `NightState` (151), `NightNotice` (152) (2R) |
| 153 | Merged | `Conker` (153, #91 `9103a643`) |
| 154 | Reserved (not in code) | Thigh Bone (#91) |

## `Refusal`, `ThreadTo`, `HurtOf`, `SpiritMove`

| Enum | Range | Status | Entries |
|---|---|---|---|
| `Refusal` (`Refusal.cs`) | 0–26 | Merged | `None` (0)..`WallThere` (21), `NoLight` (22), `ShopShut` (23), `TooFewCoins` (24), `SoldOut` (25), `NotForSale` (26) |
| `ThreadTo` (`ThreadEnd.cs`) | 0–9 | Merged | `Nothing` (0), `Block`, `Object`, `Player`, `Mob`, `Lamp`, `BossPart`, `LooseEnd` (7), `CamelHead` (8), `Helper` (9) |
| `HurtOf` (`Life.cs`) | 1–7 | Merged | `Mob` (1), `Boss` (2), `Bee` (3), `Host` (4), `Ball` (5), `Trap` (6), `Cactus` (7, `#81` merged `42ccffca`) |
| `SpiritMove` (`SpiritMotion.cs`) | 14 + 6 planned | Ready in data | Keep the 14 existing numbers unchanged; the 6 dig-and-place moves sit in `mask-motion-next.json` (`dbcf2185`), added to C# after `Hurt` and before `Gap` |
| `NobodyPart` (`NobodyAttacks.cs`, inside his Boss Parts only) | 1–14 | Merged (`9b1a5f00`, `#93` s5) | `Door` (1), `Set` (2); light, table, chair: glowing 3–5, counted 6–8, tipped 9–11, tipped with the turn 12–14. **15** and up for slice 6 |
