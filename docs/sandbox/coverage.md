# Terraria Feature Coverage Audit

Ticket [#31](https://github.com/edisonmalasan/project-lantern/issues/31) (child of map [#17](https://github.com/edisonmalasan/project-lantern/issues/17)). Written 2026-12-23 by the QA Tester.

**What was checked:** every numbered feature (`1.1`–`6.2` and `4.9`) in [docs/proposal-terraria/brief.md](../proposal-terraria/brief.md), every item in [docs/research/terraria-fighting.md](../research/terraria-fighting.md) (121 items), and every item in [docs/research/terraria-world-and-life.md](../research/terraria-world-and-life.md) (80 items) against our current design sheets: [docs/design.md](../design.md), [docs/sandbox/world.md](world.md), [docs/sandbox/weapons-and-rarity.md](weapons-and-rarity.md), [docs/sandbox/mobs.md](mobs.md), [docs/decisions.md](../decisions.md), [GLOSSARY.md](../../GLOSSARY.md), and the open sub-tickets of `#17` (`#21`–`#26`, `#30`).

**How items are judged:**
- Bosses, events, and single weapons are counted by their **idea**, not by Terraria's names.
- Tiny items that belong together are joined into one row, with none dropped.
- **Different on purpose** is marked `covered` (or `left out on purpose` when a sheet states the cut and reason). **Forgotten** is marked `MISSING`.
- Boss (`#30`) and screen/control (`#24`) sheets are still being written, so items owned by them are marked `planned (#30)` / `planned (#24)`.

**Statuses:** `covered` · `partly` (only a 1-line headline or half-specified) · `planned (#n)` · `left out on purpose` · `MISSING`

---

## 1. Full Feature Coverage Table

| Feature (joined where small) | Source | Status | Where covered, our form, or what is missing |
|---|---|---|---|
| **World & Terrain** | | | |
| Procedural world generation & world seeds | Brief `1.1`; World `§1` | `covered` | `design.md` (The World); `world.md` §6 (Host generates from 1 seed in 12 passes + reachability walker). Tech details in `#21`. |
| World sizes (Small, Medium, Large) | Brief `1.1`; World `§1` | `covered` | `world.md` §2 (`2000×600`, `3500×900`, `5000×1200` 1-unit Blocks; first step `400×120` in §10). Memory check in `#21`, `#26`. |
| Evil biome choice at world creation | Brief `1.1`; World `§1` | `partly` | `design.md` (The World) promises "a choice of evil", but `world.md` §4 only defines one evil (**The Hush**; Overwind is the mid-game opposite). See Section 3 contradiction #4. |
| Special & secret world seeds | Brief `1.1`; World `§1`; Fighting `§7` | `partly` | `design.md` (The World) mentions "special seeds", but no seed list, combinable seed menu, or secret-seed rules exist yet. |
| Depth layers (5 vertical bands) | Brief `1.4`; World `§1` | `covered` | `world.md` §2: Crest, Roofline, Under-streets, Undercroft, Mainspring Deep (plus low-gravity fall in Crest). |
| Sky structures, locked labyrinth & sealed late fortress (Floating Islands, Dungeon, Temple) | Brief `1.7`; World `§1` | `covered` | `world.md` §3: Drifting Roofs (Crest), Sealed Archive (locked until its boss falls), The Orrery (deep in Glasshouse), plus handmade shelled rooms (§6). |
| Digging, mining, chopping trees, placing blocks & back walls | Brief `1.2`; World `§2` | `covered` | `design.md` (The World); `world.md` §1, §6; `weapons-and-rarity.md` §5 (Picks & ground). Tree-felling/replanting rules not yet detailed (only Living Wood & seeds mentioned in `mobs.md` §5). |
| Block Swap, tile reach & placement speed | World `§2` | `planned (#24)` | `design.md` commits to day-one building comfort; exact Block Swap, base tile reach, and reach/speed accessories need to be locked in `#24` + Game Designer. |
| Hammering slopes, half-blocks, platforms, ropes, doors | Brief `1.3`; World `§2` | `partly` | `design.md` (The World, Tether) covers slopes, half-blocks, platforms, doors, and Tether-as-rope/line-fill. Exact hammering rules, one-way platform drop-through, and door-opening mob rules not yet written (`#24` / `#21`). |
| Falling gravity blocks (Sand, Silt, Cracked Bricks) & suffocation | World `§2` | `partly` | `world.md` §3 (Salt Pans: "Salt heaps fall when undercut"). Falling-block damage, suffocation, and crumbling dungeon floors not yet specified. |
| Moving coloured tile light, personal light & light sources | Brief `1.5`; World `§3` | `partly` | `design.md` (The World: circle grows with Light; coloured glow; darkness never hides warnings); `mobs.md` §1 (mob eyes glow). Rendering modes/performance & light engine are in `#21` & `#22`. |
| Four liquids (flow, mixing, drowning/breath meter, buckets, Bottomless Buckets, pumps) | Brief `1.6`; World `§3` | `partly` | `design.md` names 4 liquids (water, molten brass, wax, still water) + drowning/buckets/pumps; `world.md` §3 gives Still Pocket (unmakes crafted items = Shimmer decraft). No flow/mix table, breath meter, Bottomless Buckets, or pump spec yet (`#17` Not yet specified; no ticket). |
| Shimmer transmutation (decrafting + item/NPC/enemy swaps) | World `§3`; Fighting `§2.3`, `§3` | `partly` | `world.md` §3 (Still Pocket: still water unmakes a crafted thing). Item/NPC/mob transmutations and Shimmer permanent stat boosters are **missing**. |
| 13 main Biomes & 15 small biomes / treasure spots | Brief `1.7`; World `§4` | `covered` | `design.md` (The World); `world.md` §3 (6 District biomes + 7 new biomes + 15 small biomes, each with a movement/Tether rule and unique find). |
| Spreading Evil & Hallow + cleaning tools | Brief `1.8`; World `§4` | `covered` | `design.md` (The World); `world.md` §4 (The Hush & The Overwind; spread only while playing, never into a Base; stopped by lit lamps, 4-block trenches/brass walls, and tuning bells — stronger with two friends). Exact spread rates & conversion shape still open (`#17` Not yet specified). |
| Day/night cycle & moon phases | Brief `1.9`; World `§4` | `partly` | `world.md` §5: 24-min clock loop (**Lit** 15 min, **Guttering** 9 min, clock hand dragged back). Moon-phase-style cycle affecting shops/spawns/fishing is **missing**. |
| Weather events & meteors (Rain, Blizzard, Sandstorm, Wind, Thunderstorm, Meteors) | Brief `1.9`; World `§4`; Fighting `§6` | `covered` | `world.md` §5: Spray, Gale, Soot fog, Falling hour (drops a clock piece leaving a Fallen Hand crater); `mobs.md` §2 adds Cold snap, Salt storm, Flood. Exact lightning hazard & weather-trigger rules not yet written. |
| Underground traps (darts, boulders, explosives, spikes, salvageable) | Brief `1.9`; World `§4`; Fighting `§1.5` | `covered` | `world.md` §5: 5 warned, salvageable traps (Hour weight, Pin organ, Steam valve, Trip thread, Spring plate; none kills from full HP). Wired boss/arena trap damage caps still open (`#17` Not yet specified). |
| **Building, Townspeople & Machines** | | | |
| Free base building, furniture sets, paint & coatings | Brief `2.1`; World `§6` | `partly` | `design.md` (Base: build freely anywhere, furniture, decoration, paint); `mobs.md` §5 & `world.md` §3 name a few furniture drops. No furniture-set list, paint/coating mechanics (Illuminant/Echo), or crafting rules yet (`#17` Not yet specified). |
| Housing rules (size, safe walls, door, light, table, chair, query tool) | Brief `2.2`; World `§6` | `partly` | `design.md` (Base: walls, door, light, table, chair, enough space). Exact tile limits, evil-score checks, and housing assignment UI not yet specified (`#17` Not yet specified; UI in `#24`). |
| Townspeople / Residents (roster, triggers, shops, healing, reforging, quests, self-defense) | Brief `2.3`; World `§6` | `partly` | `design.md` (Rescued clock figures sell, heal, change Modifiers, give Quests); `weapons-and-rarity.md` §4 names **The Tuner**; `mobs.md` #18 rescues a Hush Figure. Full Resident roster, shop lists, healing fees, Quest list, and self-defense not yet written (`#17` Not yet specified; names in `#23`). |
| Resident Happiness, price scaling & fast-travel Pylons | Brief `2.4`; World `§6` | `partly` | `design.md` (Base: Residents like Biomes & neighbours, happy ones sell cheaper and light a **great lamp** for travel). Exact price multipliers, pylon count/rules, and combat-lock rules not yet specified (`#17` Not yet specified). |
| Money & coins (denominations, slots, auto-compacting, bank spending, Coin Portals) | World `§6`; Fighting `§4` | `partly` | `design.md` & `weapons-and-rarity.md` §6 use coins for drops, shops, and reforging. Denominations, dedicated coin slots, auto-compacting, bank spending, and rare Coin Portals are **missing** (`#24` for slots, Game Designer for economy). |
| Wiring & machines (wires, switches, plates, timers, actuators, teleporters, logic gates, wired chest/extractor automation) | Brief `5.3`; World `§8` | `partly` | `design.md` (Tether-as-wire + Machines row names switches, plates, timers, pumps, traps, teleporters, logic gates, toggling Blocks). No concrete wiring spec (crossing colours, delays, network sync, hopper chests) yet (`#17` Not yet specified). |
| **Mining, Crafting & Life** | | | |
| Tool tiers (pickaxes, axes, hammers, drills, chainsaws, pickaxe power vs speed) | Brief `3.1`; World `§2` | `partly` | `design.md` (3.1) names all 5 tool kinds; `weapons-and-rarity.md` §5 defines 4 pickaxe stages (stages 1, 3, 5, 7) with speeds, cut heights, and hard-ground gates. Axes, hammers, drills, and chainsaws have no stat tables yet. |
| Ore & material tiers + crafting station tiers | Brief `3.2`, `3.3`; World `§5` | `partly` | `design.md` (3.2, 3.3); `world.md` §3 & `mobs.md` §5 name several ores/materials (Scrap, Brass, Cold iron, Spring steel, Deep ore). Complete 8-stage ore table, alternate-ore rule, and full crafting-station ladder are not yet written. |
| Broad crafting tree, recipe lookup (Guide) & crafting from nearby chests | Brief `3.4`; World `§5` | `planned (#24)` | `design.md` (3.4 + Comfort: bench shows what a material can become, crafting from nearby chests, recipe search in first version). Screen/UI flow is in `#24`; actual recipe lists still need a sheet. |
| Herbs, herb farming, potions & food buffs | Brief `3.5`; World `§7`; Fighting `§3` | `partly` | `design.md` (3.5: grow, brew and cook for a bonus; going without never hurts — no forced hunger, left out on purpose); `mobs.md` §5 drops Air/Time/Heat potions, food fish, seeds. **Missing:** potion/food buff list, durations, healing-potion cooldown vs Light healing, and herb-growth rules (`#17` Not yet specified). |
| Fishing, bait, crates & daily fishing quests | Brief `3.6`; World `§7`, `§9` | `partly` | `design.md` (3.6: own finds + second way to unlucky drops); `world.md` §3 names Cisterns & Tide Flats; `weapons-and-rarity.md` #6 (`Undertow`) is fished; `mobs.md` #8 drops bait. No fishing mechanic, crate table, or quest system yet (`#17` Not yet specified). |
| Critters, Pets & Light Pets | Brief `5.4`; World `§7` | `partly` | `design.md` (5.4); `mobs.md` §4 names 3 harmless critters (Lamp Sparrows, Button Snails, chest-pointing tin frog). Catching tool, cages, dedicated Pet/Light Pet slots, and Pet list are **missing** (`#17` Not yet specified; slots in `#24`). |
| Movement gear (hooks, extra jumps, boots, dashes, wings, mounts, minecarts & rails) | Brief `4.4`; World `§7` | `partly` | `design.md` (4.4: Reel, Skim, Tailwind + extra jumps, boots, dashes, wings, rideable creatures, carts & rails); `world.md` §3 (`Old Tramway`); `weapons-and-rarity.md` #37 (`Kite Family` glide), #4 (`Runaway Gear` ride); `mobs.md` §4 (3 rideable Mobs). **Missing:** dedicated Hook/Mount/Minecart equipment slots (`#24`), Boots/Wings/Double-jump accessory designs, and rail physics. |
| **Weapons, Classes, Ammo & Rarity** | | | |
| Four swappable Classes (Melee, Ranged, Magic, Summon) | Brief `4.1`; Fighting `§1` | `covered` | `weapons-and-rarity.md` §1: **Forge**, **Flight**, **Flame**, **Flock** — gear-driven, freely mixable, balanced DPS (~16), each with a class Tether move. |
| Melee weapon behaviours (sword, thrust, spear, beam/aura, spread, lance/speed-scaled, shield-reflect, echo) | Brief `4.9`; Fighting `§1.1`, `§1.7` | `covered` | `weapons-and-rarity.md` §2 (10 Forge weapons: beat-blade, planted lamppost-hook, 3-hit knocker, rideable gear, crescendo pendulum, wave-puller, projectile-reflecting door, lightning spear, past-echo blade, 12-mark clock sweep). **Left out on purpose** (§8): falling-star sword, flail, yoyo, returning boomerang. |
| Ranged weapon behaviours (bow, crossbow, bounce, homing, mortar, liquid-hose, paired cannons, tide-wrap) | Brief `4.9`; Fighting `§1.2`, `§1.7` | `partly` | `weapons-and-rarity.md` §2 (10 Flight weapons cover wind-up crossbow, skipping stone, tripwire, rolling marble, homing letters, delayed mortar, liquid hose, Tether-strung bow, paired hand-cannons, orbiting moon). Classic rapid-fire gun/shotgun/sniper-zoom and consumable thrown weapons (shurikens/spiky balls) are not represented yet. |
| Ammunition (`loads`), ammo slots, stat stacking, conservation & endless ammo | Fighting `§1.6` | `partly` | `weapons-and-rarity.md` §1 says plain Flight shots are free and crafted *loads* (rope, chime, frost; plus water/slick in `mobs.md`) add an effect and are consumed. **Missing:** load stat/effect list, ammo slots/priority (`#24`), recipes, conservation bonuses, and endless-load upgrades. |
| Magic weapon behaviours (wands, wall-piercer, swarm, traps, beam, weather, rewind, arena-buff; mana vs Light) | Brief `4.9`; Fighting `§1.3`, `§1.7` | `covered` | `weapons-and-rarity.md` §1–2 (10 Flame weapons; free small casts build Light, big casts spend shared healing Light — `decisions.md` #17, with fallback to own bar if weak players die). Cursor-steered missile and lifesteal weapon ideas are **missing**. |
| Summon weapon behaviours (mobile minions, stationary sentries, active whip/baton targeting) | Brief `4.9`; Fighting `§1.4`, `§1.7` | `partly` | `weapons-and-rarity.md` §1–2 (10 Flock weapons: mobile helpers like Kettle/Mice/Minnows/Kites/Works Crew/Understudy, stationary sentries like Rude Box/Night Watchman/Choir, up to 4 keys, plus baton & Orchestra). **Missing:** whip-style tag damage/crit buff rules on the baton, and minion auto-resummon on respawn. |
| Odd & classless weapons (explosives/bombs/dynamite, placeable cannons, tool damage) | Fighting `§1.5` | `partly` | Picks deal half weapon damage (`weapons-and-rarity.md` §5) and traps exist (`world.md` §5). **Missing:** digging/combat explosives (bombs/dynamite) and placeable artillery (cannons/land mines). |
| Rarity system (tiers, colour + shape + sound, drop flair, lava safety) | Brief `4.9`; Fighting `§2.1` | `covered` | `weapons-and-rarity.md` §3: 6 tiers (**Still, Ticking, Chiming, Striking, Midnight, Thirteenth**), colourblind-safe frames/notches + distinct chime/stroke sounds + shared world alert from Striking up; governs *trick complexity*, never raw DPS; old favourites can be *raised* to current stage (`decisions.md` #17). (Lava-destruction rule not specified.) |
| Weapon, Accessory & Tool Modifiers + Reforging (cost, safety lock) | Brief `4.3`; Fighting `§2.2`, `§2.3`, `§8` | `partly` | `weapons-and-rarity.md` §4: 12 all-positive weapon **Tunings** (bad modifiers **left out on purpose**); **The Tuner** shows 3 choices for a flat stage coin cost (eliminates click-past-best risk). **Missing:** Modifiers for **Accessories** and **Tools/Picks** (see Section 3 contradiction #6). |
| **Armour, Accessories, Buffs, Combat Math & Upgrades** | | | |
| Armour (3 slots, set bonuses, class helmets, vanity Outfits, dyes, 3 Loadouts) | Brief `4.2`; Fighting `§3`, `§8` | `covered` | `design.md` (4.2); `weapons-and-rarity.md` §4: 3 pieces (lamp cage, coat, boots), hyperbolic formula `hit × 100 / (100 + armour)`, 5%/10% damage floor, rule-changing Set Bonuses (6 example sets), free Outfit/dye slots, 3 saved Loadouts (outside fights). Sharing favorited gear across Loadouts (`1.4.5.7`) not yet noted (`#24`). |
| Accessories (slot progression, visibility toggles, combining) | Brief `4.2`; Fighting `§3` | `partly` | `weapons-and-rarity.md` §4: 3 starting slots -> 5 max (4th from boss, 5th at Turning Point), 5 kinds (max 2 per kind), combine two accessories **once** (endless Tinkerer chains **left out on purpose**). Visibility toggles belong in `#24`. |
| Buffs & Debuffs (cap, DoT stacking, slow/burn/shred, curing, difficulty scaling) | Fighting `§3` | `MISSING` | Only scattered terrain/weapon mentions (silt slows, brass burns, oil slips). No buff/debuff framework (slots, stacking, DoT, visual states, Resident curing, immunity gear, harder-mode duration scaling). |
| Critical hits, random damage variance (±15%) & floating damage numbers | Fighting `§3` | `MISSING` | No mention of critical strike chance/multipliers, hit-to-hit damage variance, or floating damage/crit numbers anywhere in the design sheets. |
| Knockback, knockback immunity, Armor Penetration & Damage Reduction | Fighting `§3` | `partly` | `weapons-and-rarity.md` has Heavy/Stubborn tunings, boss knockback immunity, and `Two Halves` push reduction. **Missing:** knockback-immunity Accessory/shield rule, Armor Penetration mechanic, and multiplicative Damage Reduction separate from Armour. |
| Player invincibility frames (cooldown groups, dodge/parry extensions) & enemy piercing i-frames (Global/Static/Local) | Fighting `§3` | `MISSING` | Not written in any sandbox sheet. Crucial before multi-hit weapons (`Window Maker`), 4 Flock helpers, and 4 co-op players hit the same boss. |
| Permanent character & world upgrades (Health, Light/Mana, accessory slots, Shimmer boosters, Resident combat books) | Brief `4.5`; Fighting `§3` | `partly` | `design.md` (4.5) & `weapons-and-rarity.md` §4–5 cover Spare Flames (HP 100→300), Spare Wicks (Light 9→15), and +2 accessory slots. **Missing:** Spare Wicks in `world.md` §8 quota, Still-water permanent stat boosters, and world-wide Resident combat upgrades. |
| **Mobs, Spawning, Drops & Mastery** | | | |
| Mob movement/AI archetypes & readable warnings | Fighting `§4` | `covered` | `mobs.md` §1, §3: 20 Mobs (6 for step 1) covering walkers, flyers, loose-ground diggers, pipe-ambushers, thieves, mimickers, riders, light-reactive statues; 0.5 s / 0.8 s multi-sign warnings; no contact damage (**left out on purpose** in §1). |
| Spawn rules (off-screen, cap, Base/lamp safety, AFK limit, biome/layer/time/weather) | Fighting `§4` | `covered` | `mobs.md` §1–2: off-screen +3 blocks, 3–7 per player (max 12, max 3 attacking at once), never within 12 blocks of a lit lamp or lit Base, 2-min AFK spawn/loot cutoff, biome/layer/Lit-vs-Guttering/event tables. |
| Player spawn-rate controls (Water/Peace/Shadow Candles, Battle/Calming Potions, Sunflowers) | Fighting `§4` | `MISSING` | Only lit lamps & Bases suppress spawns. No item/potion/lamp to **increase** spawns for farming, override Base safety for farms, or reduce cave spawns without lighting. |
| Rare Mobs, mini-bosses & rare-creature detector | Fighting `§4` | `covered` | `mobs.md` §4: Gilded (1/200, guaranteed special drop), Winding (1/50, extra move + 2× mats), 3 mini-bosses (Night Cart, Head Gardener, Shrine Keeper); `weapons-and-rarity.md` §4 (`Ear Trumpet` ticks near Striking+). |
| Drop tables, bad-luck protection (pity), Luck & Bestiary (creature notebook) | Brief `5.4`; Fighting `§4`; World `§9` | `partly` | `weapons-and-rarity.md` §6 & `mobs.md` §5 define 3-slot drops + **guaranteed pity at 2× odds** (tracked per character in the creature notebook). **Missing:** Bestiary unlock thresholds/rewards (e.g., Universal Pylon), global Heart/Light-orb drops, and whether a hidden Luck stat exists. |
| Enemy Banners (mastery buff + trophy for beating many of one Mob) | Fighting `§4`; World `§10` | `MISSING` | No kill-milestone reward or damage/defense buff for defeating many of one Mob (only boss trophies at 1/10 in `weapons-and-rarity.md` §6). |
| Expert Mob coin pickup ("Revenge" minimap recovery) | Fighting `§4` | `MISSING` | Not designed (note `design.md` drops *materials* on solo death rather than coins). |
| **Bosses, Events, Turning Point & Ending** | | | |
| Full boss progression line, distinct boss archetypes, summon items & environmental triggers | Brief `4.6`; Fighting `§5` | `planned (#30)` | `design.md` (4.6), `plan-bosses.md` (6 main + 2 optional), `world.md` §9 (anti-digging rules, 40×20 open space for off-site summons, 40-block reset), `weapons-and-rarity.md` §5–6 (7–8 boss slots, 10 of 28 boss weapons). `#30` is adapting all bosses to the diggable World, adding optional/event bosses, summon rules, and the missing 18 boss weapons. |
| Boss rewards: Treasure Bags / per-player loot, boss-choice weapons, Boss Parts, harder-mode AI & Relics | Brief `4.6`, `6.2`; Fighting `§5` | `planned (#30)` | `weapons-and-rarity.md` §6 gives every participant a 2-weapon choice, armour mats, shared stage unlock, and 1/10 trophy (pity at 20). `#30` will reconcile Boss Parts (`design.md` vs `weapons-and-rarity.md`), harder-mode boss rules/rewards, and Master-style relics/pets. |
| World Events, Invasions, Wave Events, Seasonal Events & Peaceful celebrations | Brief `5.1`; Fighting `§6` | `partly` | `design.md` (Events) covers World Events (Base attacks, strange nights, storms) and Seasonal Events (themed bosses); `mobs.md` §2 names 13 biome/world events. **No spec** for triggers, kill quotas, progress bars, wave-defense/score events, Torch-God dodge trials, or Party/Lantern Night celebrations (`#17` Not yet specified; event bosses in `#30`). |
| Mid-game World transformation (Hardmode -> Turning Point) | Brief `4.7`; Fighting `§6`; World `§4` | `partly` | `design.md` (The World changes) & `world.md` §4: beating Long Patience drops water, wakes The Overwind, unlocks deeper areas, harder Mobs (with 1 new move each in `mobs.md` §2), ores, and bosses. Exact world-conversion geometry & altar/ore-unlocking rules not yet written (`#17` Not yet specified; stage contradiction in Section 3 #1). |
| Climax, Ending & Credits sequence + post-ending play | Fighting `§6` | `planned (#30)` | `world.md` §5 ("midnight strikes"); `plan-bosses.md` (The Keeper -> ending + harder versions); `weapons-and-rarity.md` #20 (post-ending rarest night). Endgame gauntlet (Pillar equivalent) and Credits vignettes are open for `#30` & `#23`. |
| **Loot, Achievements, Modes, Death & Multiplayer** | | | |
| World loot: chests by biome, pots, crates, shrines, orbs/hearts, locked vaults & keys | Brief `5.2`; World `§9` | `partly` | `world.md` §8 & `weapons-and-rarity.md` §6 set quotas and per-player chest/pot/room/locked-chest contents; `design.md` mentions "things to break open" & "locked vaults". **Missing:** orb/heart-smashing 3-break boss trigger, key types (reusable vs consumed, biome keys), and crate tables. |
| Achievements | Brief `5.4`; World `§9` | `partly` | Mentioned in `design.md` (5.4). No achievement list or progression-compass design yet. |
| World difficulty modes (Journey/free research, Gentle, Normal, Expert, Master) | Brief `4.8`; Fighting `§7`; World `§10` | `partly` | `design.md` (4.8) lists 5 modes (free builder with item research, gentle, normal, 2 harder with rule changes). **No spec** for Research/Duplication/Power Menu sliders or exact harder-mode multipliers/exclusives (`#17` Not yet specified). |
| Death penalty, respawn timers, Ghost revival, spectating & Tombstones | Fighting `§7` | `partly` | `design.md` (Falling): Ghost revive with friends; solo drops recoverable materials (never gear — Mediumcore/Hardcore gear loss **left out on purpose** by Principle #6). **Missing:** co-op wipe penalty, respawn timers / Jump-to-skip, Tombstones/Graveyard trigger (`Snuffed Square` exists in `world.md`), and optional harder character modes. |
| Separate character & world saves, moving between worlds, Live Copy & Dedicated Servers | Brief `6.1`; World `§10` | `partly` | `design.md` (Who owns what: separate saves, Guest power-lowering cap, chosen-friend Live Copy, Journey isolation); `plan-saves.md` (draft). Separate server program is listed under `design.md` "Still open"; technical save plan is in `#21`. |
| Multiplayer Co-op, boss scaling, own loot, opt-in PvP, Teams & team synergies | Brief `6.2`; Fighting `§7` | `partly` | `design.md` (Playing together) & `weapons-and-rarity.md` §5–6 cover up to 4 players, +1/3 boss HP per extra player, per-player boss/mob/chest loot, opt-in duels & teams, and Tether co-op moves. **Missing:** PvP combat rules (i-frames, no crits/homing, Capture-the-Gem), Team HUD indicators, Wormhole-style teammate teleport, and shared info/aura rules (`#17` Not yet specified). |
| **Small Comforts & UI/Controls** | | | |
| Smart Cursor, Auto Select, Quick Stack, Sort, Favorites, 9,999 stacks, Crafting from chests, Recipe search | World `§2`, `§5`, `§10`; Fighting `§8` | `planned (#24)` | `design.md` commits all core inventory/building comforts to the first version. Exact layouts, hotkeys, stack limits, and controller mapping are in `#24`. |
| Autoswing / global Autofire, Quick Heal/Mana/Buff/Mount/Grapple, Hotbar swap-queue, Smart Doors, Autopause | Fighting `§8`; World `§10` | `planned (#24)` | Controls and keyboard+controller button sharing belong to `#24`. Note: **Autofire toggle**, **Quick Buff/Heal**, **Hotbar swap-queue**, and **Smart Doors** are not yet mentioned in `design.md` and should be explicitly added in `#24`. |
| Boss health bar (with numbers), Health/Light HUD styles, Event progress bar, Controller Lock-On | Fighting `§8`; World `§10` | `planned (#24)` | Boss bar exists in the Bell build; numeric toggle, event bars, HUD styles, and controller Lock-On belong in `#24`. |
| Minimap (portrait/overlay/full-screen), fog-of-war, boss/friend/death icons & **Map Pings** | World `§7`; Fighting `§8` | `MISSING` | **Not mentioned anywhere** in `design.md`, `world.md`, or open tickets. Essential for navigating a `2000×600`+ diggable World and co-op coordination. |
| Practice Target Dummy, DPS Meter & Informational Accessories (depth, time, speed, radar) | World `§7`; Fighting `§8` | `MISSING` | Only `Ear Trumpet` (rare-find ticker) exists in `weapons-and-rarity.md` §4. No Target Dummy, no DPS Meter, no inventory-active info HUD readouts, and no `/bossdamage` co-op summary. |
| Portable personal storage (Piggy Bank / Safe / Void Bag overflow & auto-buffing) | World `§6`, `§10`; Fighting `§8` | `partly` | `design.md` (Who owns what) gives each player *"a small chest of their own"* carried between Worlds. Summonable mid-cave access and Void-Bag-style overflow/auto-buffing are not yet designed (`#24` + Game Designer). |

---

## 2. Priority List of Gaps & Owners (Most Important First)

Items already being written in `#30` (bosses & remaining 18 boss weapons), `#24` (screens/controls/HUD), `#23` (names), `#22` (block art), `#21` (technical engine/netcode/saves), and `#26` (digging prototype) are not repeated below unless a specific feature needs adding to them.

1. **Core combat rules missing from `weapons-and-rarity.md` — Game Designer (and Lead Programmer for i-frames):**
   - **Invincibility frames:** player hit immunity, separate hazard cooldown groups (so standing on a trap/molten brass cannot cheese a boss), and enemy piercing i-frames (local/static per player so 4 friends and 16 Flock helpers never eat each other's hits).
   - **Critical hits & random damage variance:** decide whether hits have crit chance/multipliers and slight variance (and if so, bold crit numbers in `#24`), or explicitly record them as left out on purpose.
   - **Lasting status effects (Buffs & Debuffs):** a real system for burning, slowing, slipping, defense-shred, DoT stacking, visual indicators (colourblind-safe, never mimicking boss warnings), immunity Accessories, and Resident curing.
   - **Knockback immunity, Armor Penetration & Damage Reduction:** how players earn knockback immunity and whether percentage DR or armor shred exist beside Armour.
2. **Flight Ammunition (`loads`) & Accessory/Tool Modifiers — Game Designer (with UI/UX `#24`):**
   - Design the actual `load` table (effects, stat changes, recipes, ammo slots, conservation/endless upgrades) instead of one sentence in `weapons-and-rarity.md`.
   - Decide Accessory and Tool Modifiers (or explicitly limit Tunings to weapons and update `design.md` / `GLOSSARY.md`).
   - Decide on digging/combat explosives (bombs/dynamite) and cursor-steered/lifesteal weapon ideas.
3. **Map, Minimap & Map Pings — UI/UX Designer (add to `#24`) + Lead Programmer (add to `#21`):**
   - Completely absent from all sheets. Needs fog-of-war saving per character, portrait/overlay/full-screen modes, boss/friend/death/great-lamp icons, **click-to-ping** for friends, and click-to-travel between great lamps / teammates.
4. **Potions, Food, Herbs & Permanent Upgrades — Game Designer + Level Designer (new ticket under `#17`):**
   - Specify potion & food buffs, durations, healing-potion cooldown vs Light healing, herb growing/blooming, Still-water (Shimmer) permanent stat boosters, Resident combat-upgrade books, and put **Spare Wicks** into `world.md` §8's World find quota.
5. **Mob Mastery Reward (Banners), Spawn Controls & Bestiary — Game Designer + Level Designer:**
   - Add a Banner-equivalent kill-milestone trophy/buff for beating many of one Mob (and decide if a hidden Luck stat exists).
   - Add player spawn-control tools (increase spawns for farming, override Base/lamp safety for farm arenas, calm caves without spamming lamps).
   - Specify Bestiary unlock thresholds & rewards, plus global Heart/Light-orb drops.
6. **Practice Dummy, DPS Meter & Information Accessories — Game Designer + UI/UX Designer (add to `#24`):**
   - Add a placeable Practice Dummy, a DPS Meter (plus `/bossdamage` co-op summary), and inventory-active informational Accessories (clock hand, depth, speed, nearby chest/rare Mob detector).
7. **Unwritten Sandbox Pillars already listed under `#17` "Not yet specified" — need dedicated tickets under `#17`:**
   - **Liquids** (flow, 4-liquid mixing table, breath/drowning, buckets, Bottomless Buckets, pumps, netcode) — *Game Designer + Lead Programmer*.
   - **Base, Housing, Residents, Happiness, Great Lamps (Pylons), Furniture, Paint & Coins** — *Game Designer + Level Designer + Writer*.
   - **Machines & Wiring** (thread-wire colours, switches, plates, timers, actuators, teleporters, logic gates, wired chest hoppers) — *Game Designer + Lead Programmer*.
   - **World Events, Invasions, Wave Events & Peaceful Celebrations** — *Level Designer + Game Designer* (coordinate event bosses with `#30`).
   - **Fishing, Crates, Critters, Pets, Light Pets, Mounts, Rails & Achievements** — *Game Designer + Level Designer*.
   - **Difficulty Modes (5 modes + Journey/Research Power Menu), Special/Secret Seeds, Co-op Wipe/Death Rules, PvP Rules & Team Synergies (Wormhole teleport, shared info, tank shield)** — *Game Designer + Lead Programmer*.
   - **Ores & Crafting Stations** (full 8-stage ore table, Turning Point world-conversion geometry, station progression, orb/heart 3-break triggers, key types) — *Game Designer + Level Designer*.
8. **Comfort Checklist for `#24` — UI/UX Designer:**
   - Make sure `#24` explicitly covers: global **Autofire**, **Block Swap**, **Quick Heal/Buff/Mount/Grapple**, **Hotbar swap-queue**, **Smart Doors**, **Boss Health Bar numbers**, **Controller Lock-On**, **Minion auto-resummon on respawn**, **Jump-to-skip respawn** outside fights, **shared favorited gear across Loadouts**, and **Void-Bag-style overflow/auto-buffing**.

---

## 3. Contradictions Between Our Own Sheets

Every item below is a direct conflict between `docs/design.md`, `docs/sandbox/world.md`, `docs/sandbox/weapons-and-rarity.md`, `docs/sandbox/mobs.md`, and `GLOSSARY.md`.

1. **When the Turning Point happens (`design.md` vs `weapons-and-rarity.md`):**
   - `design.md` (The World -> The World changes): *"The Turning Point is **beating Long Patience**."* (`plan-bosses.md` agrees: Long Patience is boss 4.)
   - `weapons-and-rarity.md` §5 (stage table): puts **"The World changes"** **between Stage 4 (The Little Minute) and Stage 5 (Long Patience)** — making The Little Minute trigger the Turning Point instead of Long Patience.
   - *Resolve:* Game Designer (`#30`) + Game Director (`design.md`).

2. **Six main bosses or seven? Is *The Two Who Went Up* main or optional? (`design.md` vs `weapons-and-rarity.md`):**
   - `design.md` (Bosses, pointing to `plan-bosses.md` & `decisions.md` #1): **six** main bosses, with *Tall Goodnight* and ***The Two Who Went Up*** as optional cuttable bosses.
   - `weapons-and-rarity.md` §2 (#30), §5, §6: treats ***The Two Who Went Up*** as the mandatory Stage 7 main boss (**seven** main bosses, 28 boss-weapon slots; weapon #30 requires a piece from *"all seven main bosses"*).
   - *Resolve:* Game Designer (`#30`).

3. **Liquids: wax vs honey/oil/mud (`design.md` & `world.md` vs `weapons-and-rarity.md`):**
   - `design.md` (Liquids 1.6) & `world.md` §3 (Chandlery): our four liquids are **water, molten brass, wax, and still water**.
   - `weapons-and-rarity.md` §2 (#17 *Pump Main*): *"it shoots whatever you stand in. Water pushes, **oil** makes things slip, **mud** makes them slow, **honey** makes them stick."* There is no liquid honey, oil pool, or mud liquid in `world.md` or `design.md`.
   - *Resolve:* Game Designer (align *Pump Main* with our actual liquids).

4. **Choice of Evil (`design.md` vs `world.md`):**
   - `design.md` (The World -> Making it 1.1): promises *"a choice of evil"*.
   - `world.md` §4 (Hush and Overwind): defines **only one** starting evil (*The Hush*); *The Overwind* is its mid-game opposite (Hallow equivalent). There is no second evil to choose at world creation.
   - *Resolve:* Level Designer + Game Director (either add a second evil or remove "choice of evil" from `design.md`).

5. **Does the Tether hold Dark Granite? (`world.md` vs `weapons-and-rarity.md`):**
   - `world.md` §3 (Small biomes -> Bank Vault): *"Dark granite, iron doors | **Slick walls: no thread**."*
   - `weapons-and-rarity.md` §5 (Picks and ground): defines *Hard* ground as *"dark granite, cold iron"* and states *"What the thread holds: firm and **hard** blocks, hooks and lamp posts."* (It also omits whether the Tether holds *Deep* ground.)
   - *Resolve:* Level Designer + Game Designer (make Bank Vault walls a distinct slick block, or exclude dark granite from Tetherable hard blocks, and state the rule for Deep ground).

6. **Modifiers ("Tunings"): all items vs weapons only, and odds-shown RNG vs pick-1-of-3 (`design.md` & `GLOSSARY.md` vs `weapons-and-rarity.md`):**
   - `design.md` (Modifiers 4.3): *"**An item** can carry a small random change. A Resident can change it for coins, **with the odds shown**."* `GLOSSARY.md` also defines **Modifier** for *"one copy of an item"*.
   - `weapons-and-rarity.md` §4 (Tunings): restricts Modifiers to **weapons only** (no Accessories or Tools) and replaces odds-shown RNG with **picking 1 of 3 shown tunings** for a flat price.
   - *Resolve:* Game Designer + Game Director.

7. **Boss Parts omitted from Boss Loot (`design.md` & `GLOSSARY.md` vs `weapons-and-rarity.md`):**
   - `design.md` (Bosses) & `GLOSSARY.md` (**Boss Part**): bosses have breakable Boss Parts that drop their own crafting material / extra reward.
   - `weapons-and-rarity.md` §6 ("A boss always gives"): lists 4 boss rewards (weapon choice, armour material, next-stage opener, trophy) and **never mentions Boss Parts**.
   - *Resolve:* Game Designer (`#30`).

8. **First playable step (`400×120`) Mobs require features `world.md` §10 explicitly excludes (`world.md` vs `mobs.md`):**
   - `world.md` §10 ("The first playable step") has only Lamp Streets, Silt Streets, Lampcap Cellar, and Lamplighter's Room, and explicitly states: *"It leaves out spreading, **time**, weather, traps and **water**."*
   - `mobs.md` §2–3 & §5 marks six first-step Mobs (`★`), three of which conflict with `world.md` §10:
     - **★5 Shade Bearer** only appears in `Lamp Streets (Dark or Guttering)`, `Salt Pans`, and `Moth Loft` — without `time` (Guttering), it has **no surface spawn place** in the first step.
     - **★3 Downpipe** *"travels only through pipes and walls you can see into"* and drops `Lead pipe` and `Water load`, while `world.md` §10 has no pipes and leaves out **water**.
     - **★4 Silt Diver** drops `Air potion` (for drowning), while `world.md` §10 leaves out **water**.
   - *Resolve:* Level Designer (adjust first-step mob spawn spots/drops or add basic water/dark pockets to step 1 in `#25`).

9. **Difficulty mode count (`brief.md` vs `design.md`):**
   - `brief.md` (`4.8`): 4 modes (Journey, Classic, Expert, Master).
   - `design.md` (Difficulty 4.8): **5** modes (free/research, gentle, normal, and two harder ones) — fine if intentional, but unbacked by numbers in `weapons-and-rarity.md` §5.
   - *Resolve:* Game Director + Game Designer (confirm 4 vs 5 modes and define them).

10. **Spare Wicks missing from World find quota (`design.md` vs `world.md`):**
    - `design.md` (Growing 4.5): *"Hidden spare flames give health for good, and **spare wicks** give room for Light."*
    - `world.md` §8 (Reward per minute): places `spare flame` (`1 per 45,000`), but **omits spare wicks** (only one *"rare wick"* appears in Snuffed Square, §3).
    - *Resolve:* Level Designer (`world.md` §8).

11. **Hold-Heal-to-Recall collides with Healing (`world.md` vs `design.md` / `weapons-and-rarity.md`):**
    - `world.md` §6: *"hold Heal for 3 seconds, out of a fight, to return to your last lamp."*
    - `design.md` / `weapons-and-rarity.md` / existing game: pressing Heal spends Light to heal — holding Heal while injured out of a fight conflicts with healing unless separated.
    - *Resolve:* UI/UX Designer (`#24`) + Level Designer.

12. **`GLOSSARY.md` avoided words used in sandbox sheets (`GLOSSARY.md` vs `weapons-and-rarity.md`, `world.md`, `mobs.md`):**
    - `GLOSSARY.md` forbids: *reforge* (use **Modifier**), *charm* (use **Accessory**), *enemy / monster* (use **Mob**).
    - `weapons-and-rarity.md` uses *"Tunings"* and *"Reforging"* (§4) and *"enemy / monster"* throughout; `world.md` (§3 Pin Cellar) and `mobs.md` (§3 Mob 10) use *"charm"*.
    - *Resolve:* Writer (`#23`) when finalizing vocabulary across all sheets.
