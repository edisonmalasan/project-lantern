# Setting and Name Options

Research date: **2026-12-23**. Live Steam store stats (review counts, percent positive, release dates, and US prices) were read on **2026-12-23** via Steam's `IStoreBrowseService/GetItems` and `storesearch` / `appdetails` public endpoints. Web, storefront, and domain checks were performed on **2026-12-23**.

> **Status:** These are options for the developer to choose from, not decisions. All scores, recommendations, and creative fits are explicitly marked as **judgement**. Every verifiable claim is linked; gaps are marked under **What Could Not Be Verified**.

---

## Executive Summary (Judgement)

The current *Project Lantern* setting (small lantern spirits in a drowned clockwork city with dark silhouettes and glowing accents) sits directly beside *Hollow Knight*, *Hollow Knight: Silksong*, *Ori and the Will of the Wisps*, *Well Dweller*, *The Ninth Lantern*, and *Tetherlight*, while *Lanternbound*, *Tetherlight*, and *Wickbound* are taken ([competitor report](concept-competitors-and-name.md)).

To break cleanly away from that crowded visual lane while keeping **every rule in [docs/design.md](../design.md)** intact—4-player online co-op, the physical **Tether**, breaking **Boss Parts** to craft Blade/Spear/Hammer and movement abilities, **Ghost** revives, shared **Base**, seasonal events, and solo-developer **AI-generated jointed cut-out** art—this report proposes **6 distinct settings**, checks Steam crowdedness for each, scores them, recommends a **Top 2** (with honest counterarguments), screens **name candidates for the Top 3**, and maps **exact [GLOSSARY.md](../../GLOSSARY.md) changes**.

**Recommended Top 2 (Judgement):**
1. **Option 1: Retro-Pulp EVA Space Salvagers (23/25)** — Best match for solo-dev jointed cut-out art (rigid modular suits), instant physical Tether logic (EVA umbilical), loud voice-chat slapstick, and almost zero 2D co-op competition on Steam.
2. **Option 2: Miniature Kitchen Brigade (22/25)** — Highest Steam capsule color pop, universal 4-player co-op slapstick appeal, natural Halloween/Christmas events, and wide-open 2D boss-action space (though it carries genre-confusion risk with *Overcooked!*).

---

## 1. Six Setting Options & Steam Crowdedness Checks

All six settings preserve the approved mechanics in [docs/design.md](../design.md): fast 2D precision combat with Blade / Spear / Hammer, breaking Boss Parts into weapons and movement tools, Tether swing/pull/rescue, solo or up to 4-player Host-run co-op, Ghost revives, a shared Base built by players, and offline-capable Halloween & Christmas Seasonal Events.

---

### Option 1: Retro-Pulp EVA Space Salvagers ("Cosmic Junkyard")

* **One-sentence hook:** Up to four chunky retro-astronauts clipped to the same EVA umbilical cable raid haunted orbital wrecks, ripping laser cutters and thrusters off rogue mining rigs to weld into new gear.
* **Who the players are:** Scrappy 1970s-style space salvage divers in bulky bubble helmets, patched pressure suits, and oversized magnetic boots.
* **Why physically joined by a Tether:** It is a standard **EVA umbilical safety line**—clipped between crewmates, hull anchor clamps, and exposed winch-hooks so nobody drifts off into deep orbit when a hull breaches.
* **What bosses are & why breaking parts makes sense:** Derelict industrial colossi—rogue asteroid-eater drills, mutated bio-reactors, and haywire salvage cranes. Snapping off a **Plasma Scalpel** (blade), **Hydraulic Thruster-Lance** (spear), or **Mag-Crusher Fist** (hammer) and bolting it straight onto your suit arm is literal field salvage.
* **What replaces Light:** **Charge** — hitting enemy power cells harvests electric Charge, spent to spot-weld suit cracks (heal) or jump-start a teammate down the umbilical cable.
* **What a Ghost is:** **Signal Echo (or Distress Hologram)** — when a diver's suit cracks, their bright cyan visor-hologram hovers by their beacon, able to yank cables and bounce hazards until a friend reboots their suit.
* **What the Base is:** **The Salvage Barge** — a cramped, cozy orbital tugboat where each player builds and decorates a docked cargo bay.
* **Palette & shape language (small store image):** Safety tangerine orange, bright cobalt space-void, hazard yellow stripes, and crisp ceramic white. Round bubble helmets with bright visor reflections and heavy rectangular boots read clearly even at 120 px wide—nothing like dark-silhouette bug caves.
* **Why it suits simple jointed cut-out animation:** Hard-surface EVA suit parts (dome helmet, backpack torso, segmented forearms, hinged boots, bolted-on tool arms) are rigid plates that rotate cleanly around 2D joints with zero flowing hair, capes, or tricky organic anatomy for AI generation to drift on.
* **10-second trailer moment:** An asteroid-drill boss charges a sweep; Player 1 clips a Tether to an overhead gantry, reels in two screaming teammates dangling over an airlock abyss, and swings the third directly into the boss's spinning drill-head to snap it off mid-swing.
* **Halloween & Christmas events:**
  * *Halloween:* **"Ghost Freighter"** — haunted derelict filled with jack-o'-lantern warning beacons, skeletal space-suits, and a cursed Pumpkin-Reactor boss.
  * *Christmas:* **"Orbital Toy-Drops"** — cargo pods spilled across frozen ice-comets, candy-cane hazard poles, and an Abominable Snow-Mech boss in a giant knitted sweater.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `"tether" astronaut OR space 2d platformer steam`, `space salvage co-op steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [spaceBOUND](https://store.steampowered.com/app/653190/) | Sep 1, 2017 | $4.99 | 15 (73%) | 2D puzzle-platformer with two astronauts bound by an oxygen tether. Very tiny footprint; puzzle-only, no boss combat or crafting. |
| [Tether](https://store.steampowered.com/app/2371280/) | Jul 18, 2023 | $1.99 | 12 (91%) | Solo 2D pixel-art drone tethered to space-station checkpoints; dark pixel aesthetic, no 4-player co-op or boss-part crafting. |
| [Lovers in a Dangerous Spacetime](https://store.steampowered.com/app/252110/) | Sep 9, 2015 | $14.99 | 3,383 (93%) | Bright 4-player co-op space survival, but you pilot a single shared spaceship rather than 2D precision platforming. |
| [Hardspace: Shipbreaker](https://store.steampowered.com/app/1161580/) | May 24, 2022 | $34.99 | 19,652 (89%) | First-person 3D solo ship-dismantling sim; proves strong Steam interest in orbital salvage aesthetics without competing in 2D co-op action. |

*(Also checked: [Astro Tanto](https://store.steampowered.com/app/3186260/), TBA, 0 reviews—upcoming physics space co-op with a tether.)*

**Crowdedness verdict (Judgement):** **Low crowding.** Almost empty in 2D co-op action-platformers; strong proven demand for both space salvage and bright 4-player co-op chaos.

---

### Option 2: Miniature Kitchen Brigade ("Butcher's-Twine Chefs")

* **One-sentence hook:** Four four-inch-tall cooks tied together by butcher's twine scale a towering manor kitchen, carving up runaway roast beasts and cast-iron monsters to forge better knives and utensils.
* **Who the players are:** Tiny porcelain-and-copper kitchen knights wearing oversized chef toques, potholder capes, and belt-buckles made from measuring spoons.
* **Why physically joined by a Tether:** It is **butcher's twine** looped around their waists by the head chef so nobody gets swept down the sink drain, blown off a vent hood, or dropped into a boiling stockpot.
* **What bosses are & why breaking parts makes sense:** Feral banquet monstrosities and enchanted cookware—a Cast-Iron King Crab, a Sourdough Colossus, a Clattering Whisk-Hydra. Breaking off a **Carving-Fork** (spear), **Cleaver Shard** (blade), or **Tenderizer Mallet** (hammer) gives instant, readable weapons.
* **What replaces Light:** **Heat** (or **Sizzle**) — landing hits builds culinary Heat in your pan-pack, spent to baste/patch yourself (heal) or pipe warmth down the twine to a freezing or downed friend.
* **What a Ghost is:** **Steam Wisp** — a curling plume of aromatic soup steam wearing a tiny chef's toque above their dropped ladle until a partner reels them onto a warm plate (revive).
* **What the Base is:** **The Hearth Kitchen** — a cozy miniature prep-station tucked inside a warm brick fireplace alcove where each player builds a station (spice rack, copper forge, pastry bench).
* **Palette & shape language (small store image):** Burnished copper orange, terracotta tile, cream porcelain, vibrant chili red, and fresh parsley green. Tall white chef hats against warm copper and red read across any Steam thumbnail.
* **Why it suits simple jointed cut-out animation:** Rigid utensils, pot lids, aprons, wooden spoons, and round chef hats layer cleanly as 2D cut-out puppets with bold illustrated cookbook outlines (like *Cuphead* meets *Overcooked!*). Boss food/cookware shapes stay chunky and modular.
* **10-second trailer moment:** All four tiny chefs dangle like linked sausages from one Tether hooked onto a spinning stand-mixer whisk above a sizzling skillet, swinging in rhythm to whack a giant Lobster Boss's claw right as it snaps at them.
* **Halloween & Christmas events:**
  * *Halloween:* **"Haunted Candy Pantry"** — caramel swamps, jack-o'-lantern spice jars, and a Melted-Taffy Witch boss.
  * *Christmas:* **"Feast of the Gingerbread Keep"** — frosting snowdrifts, peppermint columns, and a towering Gingerbread Knight boss.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `tiny chef cooking kitchen platformer combat boss steam`, `"Overcooked! 2" OR "Magical Delicacy" OR "Let Him Cook" steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [Overcooked! 2](https://store.steampowered.com/app/728880/) | Aug 7, 2018 | $24.99 | 63,292 (90%) | Top-down 4-player online co-op kitchen slapstick; massive audience proof, though it is a time-management cooking sim, not combat platforming. |
| [PlateUp!](https://store.steampowered.com/app/1599600/) | Aug 4, 2022 | $19.99 | 19,610 (94%) | 4-player online co-op restaurant roguelite; top-down order management, zero platforming or boss fights. |
| [Magical Delicacy](https://store.steampowered.com/app/2231190/) | Jul 16, 2024 | $24.99 | 247 (77%) | 2D pixel-art cooking metroidvania, but single-player, cozy, and focused on deliveries rather than boss-part combat. |
| [Let Him Cook](https://store.steampowered.com/app/2570710/) | Jun 19, 2024 | $6.99 | 32 (96%) | Top-down bullet-hell roguelite fighting food bosses; solo, tiny footprint, not a 2D co-op platformer. |

*(Also checked: [Salt & Soul: Pocket Chef's Adventure](https://store.steampowered.com/app/4299260/), Coming Soon, 0 reviews—upcoming solo platformer as a tiny salt shaker in a shadowy human kitchen.)*

**Crowdedness verdict (Judgement):** **Low crowding in 2D action-platforming**, high brand recognition in 4-player co-op kitchens (*Overcooked! 2*, *PlateUp!*), creating a marketing opportunity alongside genre-confusion risk.

---

### Option 3: Patchwork Tailor's Attic ("Needle & Felt")

* **One-sentence hook:** Four hand-stitched plush knights tied by one red binding thread climb a sprawling tailor's attic, snipping needles, shears, and brass weights off feral craft monsters to mend themselves.
* **Who the players are:** Patchwork felt dolls and button-eyed squires armored in brass thimbles, pin-shields, and knitted scarves.
* **Why physically joined by a Tether:** They share **one continuous red binding thread** knotted between their button-hearts so nobody unravels alone or gets lost behind towering dressmaker drawers.
* **What bosses are & why breaking parts makes sense:** Rogue sewing-table monstrosities and feral stuffed beasts—a Pincushion Boar, a Shear-Jawed Spider-Crank, a Weighted Brass-Iron Golem. Breaking parts literally yields **Tailor-Shear Blades** (blade), **Darning Needles** (spear), and **Lead Spools / Iron Weights** (hammer).
* **What replaces Light:** **Gold Thread** — hitting enemies pulls loose shimmering thread, spent to darn your own tears (heal) or stitch a fallen friend back together.
* **What a Ghost is:** **Chalk Pattern** — a flat dressmaker's paper-pattern cutout fluttering beside their dropped button, able to tug thread and distract foes until stitched whole.
* **What the Base is:** **The Tailor's Workbench** — a sunlit oak sewing desk with spool towers, dye-vat stations, and pincushion beds built by each player.
* **Palette & shape language (small store image):** Unbleached cream linen, cherry-red embroidery thread, mustard felt, walnut wood, and bright steel needle glints. Tactile stitched silhouettes pop against warm wood backgrounds.
* **Why it suits simple jointed cut-out animation:** Characters *are* literally flat layered felt/fabric cut-outs held together by brass-brad joints! Even slight texture differences between AI-generated sprites look intentional—like mismatched fabric scraps.
* **10-second trailer moment:** One doll plunges off a giant mahogany shelf, yanking the red thread tight; three friends brace behind a brass pin, sling-shot the falling player upward like a bowstring, and all four land in sync to snip a Pincushion Boar's spines clean off.
* **Halloween & Christmas events:**
  * *Halloween:* **"Attic Scarecrow & Moth Night"** — haunted rag-costumes, pumpkin pincushions, and a Moth-King boss.
  * *Christmas:* **"Stocking-Stuffer Eve"** — red velvet ribbons, felt nutcracker guards, and a rogue Tin-Soldier Toymaker boss.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `yarn stitched doll plush platformer co-op steam`, `plush OR stitched OR puppet 2d action platformer steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [Unravel Two](https://store.steampowered.com/app/1225570/) | Jun 4, 2020 | $19.99 | 7,738 (78%) | Direct aesthetic and mechanic neighbor: 2D co-op red-yarn dolls tethered together, though 2-player local-only puzzle platforming without boss crafting. |
| [It Takes Two](https://store.steampowered.com/app/1426210/) | Mar 25, 2021 | $39.99 | 225,259 (95%) | Iconic co-op workshop adventure starring two small stitched/wooden dolls; sets enormous mental comparison in co-op players' minds. |
| [Sackboy™: A Big Adventure](https://store.steampowered.com/app/1599660/) | Oct 27, 2022 | $59.99 | 2,974 (82%) | 4-player online/local co-op stitched-plush platformer in 3D craft worlds. |
| [Once Upon A Puppet](https://store.steampowered.com/app/1904880/) | Apr 23, 2025 | $24.99 | 110 (82%) | 2.5D solo puppet-string platformer; small footprint but shares string/tailoring visuals. |

**Crowdedness verdict (Judgement):** **Moderately to heavily crowded in player association.** While no 4-player online 2D boss-crafting game sits here, *Unravel Two* and *It Takes Two* already own "tethered yarn/doll co-op" in the public imagination.

---

### Option 4: Sunlit Sky-Riggers & Cloud-Whale Hunters ("Floating Archipelago")

* **One-sentence hook:** Four sky-ship riggers roped together on one safety harness swing beneath drifting cloud-islands, harpooning armored sky-leviathans to forge rigging blades and grapple-lances.
* **Who the players are:** Agile high-altitude deckhands in bright canvas flight jackets, brass wind-goggles, and weighted climbing boots.
* **Why physically joined by a Tether:** It is a **rigging lifeline**—real tall-ship and mountaineering safety discipline so nobody drops into the bottomless cloud sea when rigging snaps or gale-winds hit.
* **What bosses are & why breaking parts makes sense:** Barnacle-armored Cloud-Whales, Storm-Mantas, and rogue floating-galleon figureheads. Breaking off **Swordfish Rostrums** (spear), **Gale-Fins** (blade), and **Cast-Iron Anchor Flukes** (hammer) feels classic and heroic.
* **What replaces Light:** **Gale** (or **Wind-Charge**) — aggressive hits charge your brass storm-flask, spent to catch your breath/mend (heal) or fire a boost gust along the lifeline.
* **What a Ghost is:** **Kite-Echo** — an untethered wind-spirit streaming the fallen rigger's signal pennant until reeled onto solid deck planks.
* **What the Base is:** **The Drydock Airship** — a wooden mother-hull anchored to a sunny spire where each crewmate builds a loft, workshop, or lookout crows-nest.
* **Palette & shape language (small store image):** Daylight cerulean sky, bright cumulus white, terracotta sail-red, and verdigris brass. Crisp triangular sails and bold pirate-aviator hats pop cleanly against bright sky gradients.
* **Why it suits simple jointed cut-out animation:** Tunics, boots, brass packs, and wooden/brass weapons pivot cleanly as cut-outs; only wind-scarves need simple 2-frame swap loops, though flying monsters and billowing sails add moderate AI prompt complexity.
* **10-second trailer moment:** A sky-whale rolls mid-air; three riggers swing beneath its belly like trapeze artists on one lifeline while the fourth fires up along the taut rope to shatter its dorsal fin with an anchor hammer.
* **Halloween & Christmas events:**
  * *Halloween:* **"Fog-Fleet Night"** — ghostly lantern-free fog banks, skeleton corsairs, and a Flying Dutchman Gale-Kraken boss.
  * *Christmas:* **"Aurora Sky-Sleigh"** — frosted cloud-reefs, ringing brass sleigh-bells, and an Ice-Narwhal Leviathan boss.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `skyship airship sky pirate 2d platformer co-op steam`, `"Lost Skies" OR "Merchant of the Skies" OR "Black Skylands" OR "Aloft" steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [Owlboy](https://store.steampowered.com/app/115800/) | Nov 1, 2016 | $19.99 | 3,776 (85%) | Acclaimed 2D sky-island action-adventure, though solo and pixel-art. |
| [Aloft](https://store.steampowered.com/app/1660080/) | Jan 15, 2025 | $24.99 | 3,138 (82%) | Co-op floating-island skyship survival in 3D. |
| [Black Skylands](https://store.steampowered.com/app/1143810/) | Aug 15, 2023 | $19.99 | 2,893 (82%) | Top-down solo sky-pirate action-adventure with airships. |
| [Lost Skies](https://store.steampowered.com/app/1931180/) | Sep 17, 2025 | $24.99 | 2,502 (62%) | 3D co-op skyship survival featuring grappling-hook island swinging. |

**Crowdedness verdict (Judgement):** **Moderate crowding.** Not in 2D co-op platforming specifically, but "skyships + floating islands + grappling hooks" is a familiar Steam theme with recent 2025 co-op launches (*Aloft*, *Lost Skies*).

---

### Option 5: Kintsugi Porcelain Guardians ("Shattered Tea-Kiln")

* **One-sentence hook:** Four cracked porcelain temple guardians bound by a strand of molten gold climb a sun-bleached ceramic kiln, breaking glazed beasts apart to fuse new shards onto themselves.
* **Who the players are:** Agile animated figurines of ivory china painted with cobalt ink—teapot knights, porcelain cranes, and kiln-fired samurai dolls.
* **Why physically joined by a Tether:** It is a **molten gold kintsugi filament** linking cracked guardians together so shattered teammates don't scatter down the kiln vents and can share mending gold.
* **What bosses are & why breaking parts makes sense:** Giant cracked kiln-monsters, jade-glazed lions, and corrupted ceramic dragons. Chipping off **Porcelain Crescent Shards** (blade), **Bamboo-Kiln Pikes** (spear), and **Stoneware Tea-Mallets** (hammer) and gluing them on with gold is visually unmistakable.
* **What replaces Light:** **Gold Lacquer** — striking enemies sprays liquid gold you collect to seal your own cracks (heal) or pour down the Tether to repair an ally.
* **What a Ghost is:** **Floating Shard-Halo** — a spinning ring of hovering porcelain fragments and cobalt dust that can still chime/ping switches and pull gold threads until reassembled.
* **What the Base is:** **The Tea-Kiln Courtyard** — a bright sunlit bamboo terrace with a roaring brick kiln where each player builds a pavilion or glaze-workbench.
* **Palette & shape language (small store image):** Crisp ivory white, deep cobalt blue brush-patterns, gleaming metallic gold seams, and fresh jade green. High-contrast white-and-cobalt silhouettes stand out sharply against almost every dark Steam capsule.
* **Why it suits simple jointed cut-out animation:** Glazed porcelain limbs are literally rigid ceramic doll segments—ball-jointed shoulders and knees look completely natural in 2D cut-out rigs without needing soft cloth or muscle deformation, though keeping cobalt brushstroke patterns consistent across AI outputs takes careful style prompting.
* **10-second trailer moment:** A giant porcelain lion slams the floor; two players crack into Ghost shard-halos while the third catches the fourth mid-air on a taut gold filament, swings them through the lion's tail, and showers gold down the line to snap both teammates back into whole figurines.
* **Halloween & Christmas events:**
  * *Halloween:* **"Kiln of Masks"** — painted ceramic Oni/pumpkin figurines, paper lantern charms (kept minor/festive), and a Jack-o'-Teapot boss.
  * *Christmas:* **"Winter Glaze Solstice"** — snow-dusted bonsai, porcelain nutcracker guards, and a Frost-Celadon Dragon boss.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `porcelain OR ceramic OR kintsugi OR teacup game steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [Cuphead](https://store.steampowered.com/app/268910/) | Sep 29, 2017 | $19.99 | 202,923 (96%) | 2-player local co-op 2D boss-rush starring ceramic cup characters, though in 1930s rubber-hose cartoon style rather than kintsugi porcelain. |
| [Bō: Path of the Teal Lotus](https://store.steampowered.com/app/1614440/) | Jul 17, 2024 | $19.99 | 1,466 (82%) | Single-player 2D East Asian folklore acrobatics metroidvania; closest genre neighbor visually, though dark folklore rather than bright white/cobalt porcelain. |
| [Teacup](https://store.steampowered.com/app/1444300/) | Sep 23, 2021 | $9.99 | 816 (96%) | Cozy single-player frog narrative adventure about hosting a tea party; zero combat. |
| [Kintsugi](https://store.steampowered.com/app/4395600/) | Mar 30, 2026 | Free | 128 (98%) | Short ~10-minute solo student 2D kintsugi platformer; tiny scope, no co-op or bosses. |

**Crowdedness verdict (Judgement):** **Low crowding.** Visually distinct from *Hollow Knight*, *Silksong*, and *Bō*, though *Cuphead* owns "2D ceramic boss co-op" broadly at a tonal level.

---

### Option 6: Volcanic Jungle Megafauna Hunters ("Amber & Bone")

* **One-sentence hook:** Four prehistoric trackers bound by a braided sinew hunting cord hunt colossal armored dinosaurs across sunlit amber canyons, snapping off horns and fangs to forge weapons on the spot.
* **Who the players are:** Agile stone-age / amber-punk hunters in painted bone masks, feather-trimmed pelts, and carved fossil armor.
* **Why physically joined by a Tether:** It is a **braided hunting bola / climbing cord**—linking the hunting pack so one tracker can anchor the team while others grapple onto towering beasts or haul friends out of tar pits.
* **What bosses are & why breaking parts makes sense:** Armored ankylosaurs, amber-crusted raptors, and magma-backed triceratops. Literally breaking **Obsidian Fang-Blades** (blade), **Raptor Rib-Pikes** (spear), and **Amber Skull-Mauls** (hammer) off living megafauna is classic *Monster Hunter* fantasy in 2D.
* **What replaces Light:** **Amber Sap** — violent strikes shatter golden resin crystals from monsters, spent to cauterize wounds (heal) or coat the hunting cord to revive allies.
* **What a Ghost is:** **Totem Spirit** — a glowing bone-mask spirit hovering over a fallen hunter's planted spear until a packmate pulls them back into their body.
* **What the Base is:** **The Cliffside Camp** — a sunlit volcanic ledge with bone-trophies, campfire smithies, and carved totems built by each hunter.
* **Palette & shape language (small store image):** Bright turquoise jungle ferns, stark bone-white skulls, glowing molten amber-gold, and volcanic obsidian black. High-contrast warm gold/white against vibrant teal reads fast at thumbnail scale.
* **Why it suits simple jointed cut-out animation:** Bone masks and armor plates stay crisp, though organic dinosaur limbs, scales, muscles, and fur pelts are noticeably harder to keep consistent across AI image prompts and look stiffer in simple 2D cut-out rigs than astronauts or felt dolls.
* **10-second trailer moment:** Two hunters wrap their Tether around a charging Triceratops's horn to anchor it like a rodeo rope while the other two swing off a jungle canopy branch and drop an Amber Skull-Maul squarely onto its brow-plate, shattering it loose.
* **Halloween & Christmas events:**
  * *Halloween:* **"Tar-Pit Night"** — glowing bone-lanterns, skeletal fossil dinosaurs, and a Zombie T-Rex boss.
  * *Christmas:* **"Ice-Age Solstice"** — woolly mammoths, frosted fern glaciers, and a Crystal-Tusk Mammoth boss.

#### Steam Crowdedness Check (Read 2026-12-23)

Generic searches used: `prehistoric OR dinosaur OR fossil 2d action platformer OR metroidvania steam`.

| Game | Released | US Price | Reviews (% Pos) | Overlap & Gap vs. Our Pitch |
|---|---|---|---|---|
| [Monster Hunter: World](https://store.steampowered.com/app/582010/) | Aug 8, 2018 | $29.99 | 320,539 (89%) | 3D 4-player online co-op benchmark for breaking monster parts to craft weapons; massive demand proof, different perspective/price. |
| [Dinoblade](https://store.steampowered.com/app/3440070/) | Jul 23, 2026 | $19.99 | 2,773 (90%) | 3D solo action RPG fighting dinosaurs with giant swords; shows 2026 appetite for stylized dino weapon combat. |
| [Primal Planet](https://store.steampowered.com/app/2350270/) | Jul 28, 2025 | $19.99 | 692 (88%) | 2D pixel-art dinosaur metroidvania with local co-op; solo/local-only, pixel art rather than online 4-player tether action. |
| [DragoDino](https://store.steampowered.com/app/561510/) | Jun 20, 2017 | $11.99 | 13 (76%) | 2D cartoon dinosaur action platformer with local co-op; tiny footprint. |

*(Also checked: [Prehistoric Dude](https://store.steampowered.com/app/1373740/), $0.99, 19 reviews, 78%.)*

**Crowdedness verdict (Judgement):** **Low crowding in 2D online co-op**, with strong adjacent validation from *Dinoblade* and *Monster Hunter*.

---

## 2. Scoring & Top-2 Recommendation (Judgement)

Each option is scored **1 to 5** (5 = strongest) across the five requested criteria. These scores reflect **judgement** grounded in the Steam data above and the solo-developer constraints in [docs/design.md](../design.md).

| Setting Option | Distinct Look | Fit with Tether | Funny Co-op Moments | Art Workload (1 Dev) | Crowding (5 = Open) | Total (/25) |
|---|---|---|---|---|---|---|
| **1. Retro-Pulp EVA Space Salvagers** | 4 | 5 | 5 | 5 | 4 | **23** |
| **2. Miniature Kitchen Brigade** | 5 | 4 | 5 | 4 | 4 | **22** |
| **3. Patchwork Tailor's Attic** | 4 | 5 | 4 | 5 | 2 | **20** |
| **4. Sunlit Sky-Riggers** | 4 | 5 | 4 | 3 | 3 | **19** |
| **5. Kintsugi Porcelain Guardians** | 5 | 3 | 3 | 4 | 4 | **19** |
| **6. Amber & Bone Hunters** | 4 | 4 | 4 | 3 | 4 | **19** |

### Recommended Top 2 (Judgement)

1. **First pick: Retro-Pulp EVA Space Salvagers (23/25)** — Strongest overall fit for a solo developer using AI jointed cut-outs. Hard-surface EVA suits, boxy rigs, and bolted-on salvage tools tolerate AI style variance far better than organic creatures, while the EVA umbilical cable makes the Tether immediately legible without a single word of tutorial text.
2. **Second pick: Miniature Kitchen Brigade (22/25)** — Strongest Steam thumbnail contrast and natural 4-player voice-chat comedy. Bright copper, porcelain, and oversized chef hats look wildly distinct from *Hollow Knight* / *Ori*, and seasonal events write themselves.

### Honest Arguments Against Each Top-2 Choice (Judgement)

* **Strongest case against Retro-Pulp EVA Space Salvagers:**
  * **Platforming expectations clash with "space":** Players seeing astronauts in trailers often assume zero-G floating and ranged twin-stick shooting rather than grounded 2D gravity platforming with Blade, Spear, and Hammer.
  * **Visual fatigue risk if levels look too metallic:** Corridors inside derelict hulls can easily turn grey and industrial unless the developer enforces vibrant retro-NASA orange, yellow, and alien-coral accents in every biome.
  * **Sillier holiday fit:** Halloween and Christmas props feel noticeably more "theme-park" on an orbital salvage barge than in a cozy domestic setting.
* **Strongest case against Miniature Kitchen Brigade:**
  * **Genre confusion in Steam browsing:** *Overcooked! 2* (63k reviews) and *PlateUp!* (19k reviews) have trained Steam shoppers to glance at tiny cartoon cooks and immediately assume "timed order-fulfillment party sim," potentially driving away precision action-platformer fans before they watch the trailer.
  * **Lower "badass" weapon fantasy:** Crafting a Carrot-Lance or Cleaver-Blade is charming and funny, but some action-platformer players prefer cool, empowering gear over food puns.
  * **AI texture consistency:** Melted cheese, boiling broth, and organic food monsters require tighter art direction than rigid spacesuits so AI images don't slip between glossy 3D food and flat cartoon lines.

---

## 3. Name Checks for Top 3 Settings

> **Legal disclaimer:** This is a preliminary marketplace, domain, and web-search check performed on **2026-12-23**. **This is not legal clearance** and is not a substitute for an official trademark search in USPTO, EUIPO, WIPO, or national registries or advice from a trademark attorney.

Each candidate for the **Top 3 settings** was checked across:
1. **Steam** (`storesearch` API on **2026-12-23**)
2. **itch.io** (web search `site:itch.io` / game search on **2026-12-23**)
3. **App stores** (Google Play & Apple App Store via web search on **2026-12-23**)
4. **Web domains** (`.com` DNS A/NS lookup via `Resolve-DnsName` + web search on **2026-12-23**)
5. **Obvious trademark / commercial conflicts** (web search on **2026-12-23**)

Any name with an exact game, app, domain, or commercial conflict was **dropped and replaced** until each setting had **at least 2 names with no exact match found**.

### Top-3 Setting A: Retro-Pulp EVA Space Salvagers (3 Survivors)

| Name | Status | Steam | itch.io | App Stores | `.com` DNS & Web | Obvious Trademark / Conflicts |
|---|---|---|---|---|---|---|
| **Tethercrew** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Tethercrew)) | 0 hits found | 0 hits found | `tethercrew.com`: no DNS record | No exact match found (only distant neighbors like *Tethr* and *The Crew*). |
| **Hardline Salvage** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Hardline%20Salvage)) | 0 hits found | 0 hits found | `hardlinesalvage.com`: no DNS record | No exact match found (*Battlefield Hardline* merely has a salvage-yard campaign mission). |
| **Scrapcord** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Scrapcord)) | 0 hits found | 0 hits found | `scrapcord.com`: no DNS record | No exact game, store, or trademark match found (informal slang for a Discord server / macramé scrap cord). |

### Top-3 Setting B: Miniature Kitchen Brigade (3 Survivors, 3 Dropped)

| Name | Status | Steam | itch.io | App Stores | `.com` DNS & Web | Reason / Findings |
|---|---|---|---|---|---|---|
| ~~Twinebound~~ | **Dropped** | 0 hits | Text-tool overlap (*Twine*) | 0 hits | `twinebound.com`: **Active A record** | Commercial product *TwineBound* at [twinebound.com](https://twinebound.com/) + *Twinebound Lantern* item in *Bellwright*. |
| ~~Pantry Knights~~ | **Dropped** | 0 hits | 0 hits | 0 hits | `pantryknights.com`: **Active A record** | Active domain + multiple US campus food-pantry charity organizations using the exact name. |
| ~~Simmerbound~~ | **Dropped** | 0 hits | 0 hits | 0 hits | `simmerbound.com`: **Active A record** | Active `.com` domain; replaced with **Griddlebound**. |
| **Skilletbound** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Skilletbound)) | 0 hits found | 0 hits found | `skilletbound.com`: no DNS record | No exact match found. |
| **Griddlebound** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Griddlebound)) | 0 hits found | 0 hits found | `griddlebound.com`: no DNS record | No exact match found (neighbors *Gridbound* and *Grindbound* exist on Steam). |
| **Kettleknights** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Kettleknights)) | 0 hits found | 0 hits found | `kettleknights.com`: no DNS record | No exact game, app, or domain match found (an unrelated kettlebell fitness podcast/brand uses the name). |

### Top-3 Setting C: Patchwork Tailor's Attic (3 Survivors, 7 Dropped)

| Name | Status | Steam | itch.io | App Stores | `.com` DNS & Web | Reason / Findings |
|---|---|---|---|---|---|---|
| ~~Stitchbound~~ | **Dropped** | 0 hits | 0 hits | **Taken** (Google Play) | `stitchbound.com`: **Active A record** | Existing button/thread puzzle game *Stitchbound* on Google Play. |
| ~~Spoolbound~~ | **Dropped** | 0 hits | 0 hits | **Taken** (App Store) | `spoolbound.com`: **Active A record** | Active indie PC sim dev blog ([spoolbound.com](https://spoolbound.com/)) by Deadpan Labs LLC + *Spoolbound Worlds* on iOS. |
| ~~Pinbound~~ | **Dropped** | 0 hits | **Taken** (*PinBound*) | **Taken** (Google Play) | `pinbound.com`: **Active A record** | Used by DiceNook on itch.io and MATIANBO on Google Play. |
| ~~Needleline~~ | **Dropped** | 0 hits | 0 hits | 0 hits | `needleline.com`: **Active A record** | Active `.com` domain; dropped to avoid collision. |
| ~~Seamripper~~ | **Dropped** | 0 hits | *SeamRip Studio* tool | 0 hits | `seamripper.com`: **Active A record** | Active `.com` domain + itch.io texture tool + modding tool. |
| ~~Buttonbound~~ | **Dropped** | 0 hits | 0 hits | **Taken** (Google Play) | `buttonbound.com`: no DNS | *Button Bound* puzzle game exists on Google Play. |
| ~~Quiltbound~~ | **Dropped** | 0 hits | 0 hits | 0 hits | `quiltbound.com`: **Active A record** | Active quilting community & membership brand at [quiltbound.com](https://quiltbound.com/). |
| **Bobbinbound** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Bobbinbound)) | 0 hits found | 0 hits found | `bobbinbound.com`: no DNS record | No exact match found. |
| **Darnbound** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Darnbound)) | 0 hits found | 0 hits found | `darnbound.com`: no DNS record | No exact match found. |
| **Thimbleguard** | **Survives** | 0 exact hits ([Steam search](https://store.steampowered.com/search/?term=Thimbleguard)) | 0 hits found | 0 hits found | `thimbleguard.com`: no DNS record | No exact game title, store, or domain match found (note: *Small Saga* uses "the Thimbleguard" as an in-game faction name, and physical finger guards share the phrase). |

---

## 4. Exact GLOSSARY.md Changes for the Top-2 Settings

In [GLOSSARY.md](../../GLOSSARY.md), the **game rules stay 100% identical**—only player-facing nouns and flavor definitions change. Terms not listed below (**Host**, **Guest**, **World**, **Boss Part**, **Resident**, **Quest**, **Live Copy**, **Seasonal Event**) remain **unchanged**.

### Changes for Top Pick 1: Retro-Pulp EVA Space Salvagers

| Current Term in `GLOSSARY.md` | Change Type | Proposed Replacement / Update | Rules Unchanged? |
|---|---|---|---|
| **Lantern Spirit** | **Rename term + definition** | **Scrap Diver** — *"The kind of explorer every player character is: a retro-suited space salvage diver."* (_Avoid_: Hero, bug, spirit, avatar) | Yes—playable character entity only. |
| **Light** | **Rename term + definition** | **Charge** — *"What a **Scrap Diver** gains by hitting enemies and spends to heal, or passes to a friend through the **Tether**."* (_Avoid_: Mana, energy, light, oxygen) | Yes—same hit-to-fill, spend-to-heal, and share resource. |
| **Tether** | **Keep term; update definition** | **Tether** — *"A physical EVA umbilical cable from a player to a friend, an anchor clamp, or certain enemies, used to swing, pull or rescue."* (_Avoid_: Silk, rope, web, light thread) | Yes—same swing/pull/rescue mechanic. |
| **Ghost** | **Keep term (or rename to Signal)** | Keep **Ghost** (recommended to minimize code/doc churn), updating flavor if desired, or rename to **Signal**: *"A fallen player hovering as a suit hologram who can still help the group and can be revived."* | Yes—same helper/revive state. |
| **Base** | **Keep term; optional flavor tweak** | Keep **Base** (recommended): *"The shared home salvage barge in a **World**, made of bays built by the players."* (_Avoid_: Town, house) | Yes—same shared room-building hub. |

### Changes for Top Pick 2: Miniature Kitchen Brigade

| Current Term in `GLOSSARY.md` | Change Type | Proposed Replacement / Update | Rules Unchanged? |
|---|---|---|---|
| **Lantern Spirit** | **Rename term + definition** | **Pocket Chef** — *"The kind of fighter every player character is: a tiny armored cook."* (_Avoid_: Hero, bug, spirit, avatar) | Yes—playable character entity only. |
| **Light** | **Rename term + definition** | **Heat** — *"What a **Pocket Chef** gains by hitting enemies and spends to heal, or passes to a friend through the **Tether**."* (_Avoid_: Mana, energy, light, spice) | Yes—same hit-to-fill, spend-to-heal, and share resource. |
| **Tether** | **Keep term; update definition** | **Tether** — *"A braided butcher's-twine cord from a player to a friend, a pot-hook, or certain enemies, used to swing, pull or rescue."* (_Avoid_: Silk, web, beam, light thread) | Yes—same swing/pull/rescue mechanic. |
| **Ghost** | **Keep term (or rename to Steam Wisp)** | Keep **Ghost** (recommended to minimize code/doc churn), or rename to **Steam Wisp**: *"A fallen player floating as an aromatic steam curl who can still help the group and can be revived."* | Yes—same helper/revive state. |
| **Base** | **Keep term; optional flavor tweak** | Keep **Base** (recommended): *"The shared hearth kitchen in a **World**, made of rooms built by the players."* (_Avoid_: Town, house) | Yes—same shared room-building hub. |

---

## What Could Not Be Verified

* **Official trademark databases:** Direct searches inside USPTO TSDR, EUIPO eSearch, and WIPO Global Brand Database were not run; trademark checks reflect web-search reach only.
* **Console storefronts & private store APIs:** Nintendo eShop, PlayStation Store, Xbox Store, Apple App Store API, and Google Play API were not queried directly; mobile/console checks relied on web search indexing.
* **Domain registrar WHOIS records:** `.com` availability checks used live DNS (`Resolve-DnsName` for A and NS records); a domain returning no DNS record can still be registered and parked without nameservers, or held on `.net` / `.io` / `.gg` / `.games`.
* **Unpublished or stealth projects:** Unannounced games not yet indexed on Steam, itch.io, or search engines cannot be ruled out.
