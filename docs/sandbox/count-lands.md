# Count of the lands and creatures against Terraria's list

Independent QA audit on `origin/next-playtest` (`249cb45`), 2026-12-25. Checked against [terraria-features.md](../research/terraria-features.md) (sections 2, 3, 5, 8, 10), [variety.md](variety.md) and [creatures.md](creatures.md). Sheets checked: [lands.md](lands.md), [creatures-meadow.md](creatures-meadow.md), [creatures-whitewood.md](creatures-whitewood.md), [creatures-dunes.md](creatures-dunes.md), [creatures-caverns.md](creatures-caverns.md), [creatures-other-lands.md](creatures-other-lands.md), plus [more-bosses-and-events.md](more-bosses-and-events.md) and [meadow-mobs.md](meadow-mobs.md) where referenced.

**Verdict: RETURN** — the breadth is there (all Terraria biomes, 18 boss jobs, 22 weapon kinds, 0 dead links), but there is one undesigned mini boss, broken rules under *Never one theme again*, a Marble Cave Medusa clone, six Mob/weapon name collisions, and gaps in land counting, post-Turning-Point Mobs and Event mini bosses.

---

## 1. Lands (section 2, plus ties to sections 8 & 10)

**Covered (numbers):** 5/5 vertical layers · 15/15 Terraria primary biomes (16 rows including Sunk City; 19 counting Whitewood, Dunes, Big Green above/below) · 6/6 original large lands (`The Leaf Deep`, `The Picnic`, `The Loose Fen`, `The Loud Range`, `The Lost Coat`, `The Lightning Fields`) · 9/9 mixed lands (Terraria's 6 + 3 Big Green mixes) · 15/15 small lands (all 14 + Ash Forest) · 2/2 player-made (`A Town of Ours`, `Old Bones`) + artificial counted lands.

**Missing or only named:**

1. **Counting / fixed-place rules missing for 6 large and 10 small lands** (`lands.md`, *Which land a place is*): the table lists counting Blocks only for 5 small lands (`Honeypot Nest`, `White Stage`, `Black Steps`, `Star Crater`, `Old Bones`) and 6 large ones. Our 6 own large lands (claimed buildable by players except `Loose Fen`) and the other 10 small lands (`House Oak`, `Tucked-In Tomb`, `Shared Water`, `Glow Rugs`, `Stopped Shrine`, `Somebody's Cabin`, `Hanging Rain`, `A Town of Ours`, `Cinder Grove`, plus `Low Fires` / `High Islands` / `Black Above` exact row triggers) have no counting Blocks, thresholds or fixed-place entries yet.
2. **Big Green mini boss missing / contradictory:** `lands.md` names **The Hollow Fig** (`lands.md:337`) and `creatures-other-lands.md:458` counts it as a living mini boss, but **it has no description anywhere** (no body, move, or drop). Meanwhile `lands.md:599` moves **The Head Gardener** to the Big Green. Pick one and write its entry.
3. **No post-Turning-Point Mobs in our 6 own large lands:** `variety.md` requires new Mobs after the Turning Point in each land. Each of our 6 own lands has only 6 Mobs (`day` × 2, `night` × 2, `below` × 1, `rare` × 1) and 0 `after` Mobs (relevant for pre-Turning-Point lands `Leaf Deep`, `Lost Coat`, `Picnic`).
4. **Sections 8 & 10 not yet mapped to the 25 lands:** Event mini bosses are only summarised in one sentence (`lands.md:599`); weather is only listed for the first 4 lands (section 7); small animals, 7 alchemy herbs, fishing tables, biome chests and Resident happiness/pylons are not yet assigned across the new lands.

---

## 2. Bosses (section 3 & Event mini bosses)

**Covered (numbers):** 18/18 Terraria boss jobs · 14 extra bosses (8 ours + 6 own-land bosses) · 1/1 hidden seed boss (`All Hands`) = **33 bosses** · clockwork/spooks: **4 of 33** (`Old Hush`, `Stop Press`, `Wrong Number`, `Follow the Pattern`, meeting "at most four") · 10/10 Event mini-boss jobs (`more-bosses-and-events.md`) · 22 land mini bosses listed (21 designed + `The Hollow Fig` undesigned; `The Shrine Guard` omitted from the 22-item tally).

**What is missing or too alike:**

1. **Event mini bosses not updated for `variety.md` / `creatures.md`:** 8 of the 10 (`The Spare Part`, `The Upright`, `Test Your Strength`, `The Big Wheel`, `The Grand Wardrobe`, `Out of His Box`, `The Manageress`, `The Long Ruler`) are still city/theatre/shop/school-thing themes and have not been held against the seven questions.
2. **Pairs too alike in kind, movement or arena:**
   - **Rolling:** `Neverback` (rolling road), `The Hedgehog` (rolling thorn wheel), `Everything Sticks` (rolling lodestone) — plus `Lost Property` ("walks, rolls") and Event mini boss `The Big Wheel`.
   - **Walking landscape/buildings on a giant:** `Slow Winter` (mountain carrying buildings/lake), `The Ringing Wood` (walking wood with hut), `Long Patience` (stone giant with gardens/market on arms), `Wrong Way Up` (walking oak with cellar in roots). Four huge walking-architecture figures.
   - **Shifting cluster forming animals/shapes:** `Sixty of Us` (60 lights forming shapes), `The Shape of a Beast` (7 stars forming animals), `Put Together Wrong` (bones reassembling into animals).
   - **Light/shadow reveal:** `Tall Goodnight`, `Under the Weather` (solid only in lamp light), `All About Me` (burns what it sees). Distinct arenas, overlapping core trick.
   - **Tilting floor / water:** `Off It Goes` (tilted picnic blanket) and `The Yoke` (tipping ponds).
   - **Out of His Box** (Event mini boss: crank box skipping notes before jumping) overlaps heavily with `Grumpy Box` (weapon).

---

## 3. Mobs: independent kind count vs `creatures-other-lands.md#kinds-by-land`

**Totals:** Table arithmetic in `creatures-other-lands.md` is exact: **238 Mobs** (`41+13+27+16+7+20+11+10+13+5+3+23+10+11+28`). Every land has ≥ 6 Mobs and meets or beats Terraria's behaviour count.

**Creatures I classified differently (counted before reading the Game Designer's table):**

| Land | Creature | Table's kind | My kind | Why |
|---|---|---|---|---|
| Long Meadow | `Dandelion Owlet` | bird | plant/fungus | Seed head, toothed leaf wings, root legs — wholly plant |
| Long Meadow | `Cutlery Magpie` | bird | thing come alive | Twigs, forks, spoons, sugar tong — no bird inside |
| Long Meadow | `Potted Guard` | thing come alive | plant/fungus | Marching sunflowers and roots wearing old pots |
| Long Meadow | `Moon Wolf` | beast | magical being | A hole cut out of the night sky with stars in it |
| Long Meadow | `The Mower` | undead | magical / thing | Scythe of moonlight putting on cut hay |
| Long Meadow | `Hill Ram` | beast | elemental / plant | Turf, earth, roots and field stones (flagged arguable) |
| Whitewood | `Icicle Bat` | beast | elemental | Paper-thin ice over ribs; umbrella icicle |
| Whitewood | `Summer Beetle` | insect | thing / insect | Walking glass/ice case on twig legs with a bee inside |
| Singing Dunes | `Small Town` | beast | insect, spider | Literally a scorpion (arachnid) |
| Singing Dunes | `Nobody's Tracks` | beast | elemental / magical | Paw prints of sand with nobody inside |
| Singing Dunes | `Loose End` | undead | beast | Bandage round nothing, driven by a living lizard |
| Caverns | `The Lodger` | beast | thing / people | Walking chest in slippers with unspecified lodger |
| Caverns | `Go Away` | people | thing / people | Standing door with six locks (hermit unseen) |
| Two Shores | `Small Island` | beast | fish, sea creature | Giant four-flippered sea turtle |
| Hurry | `Shy Wish` | beast | magical being | Three lights under a veil on glass stalks, no head |
| Lampcaps | `Old Cap` | giant | plant/fungus | Giant mushroom |
| High Islands | `Kite and Warden` | people | thing come alive | "The kite is the guard, and it has taken its warden along" |
| Black Above | `Comet Dog` | beast | elemental / elsewhere | A lump of dirty ice with a tail |
| Leaf Deep | `The Sweeper` | giant | plant / thing | Tall bent figure of brushwood |
| Leaf Deep | `Walking Larder` | thing come alive | beast (or thing) | Driven by a hundred dormice in a wheel |
| Small lands | `Sand Butler` | elemental | thing come alive | Poured from a mould (brings small-land things from 6 to 7) |

**Rules of *Never one theme again* (`creatures.md`) that break:**

1. **Rule 2 — "at least five different kinds out of [the 14 non-thing kinds] in every large land":**
   - **Broken even on the Game Designer's own table** in **4 non-exempt large lands**: **The Toad Court** (4 non-thing kinds: `people 3, beast 1, insect 1, elemental 1`; `thing` is not in the 14), **The Black Above** (4), **The Leaf Deep** (4), **The Loose Fen** (4). **The Loud Range** only hits 5 by splitting two invisible musical phenomena (`The Long Rest`, `The Tune in Your Head`) into `elemental` and `magical`.
   - **Also broken under my count** in **The Two Shores** (4, once the sea turtle is a sea creature) and **The Lampcaps** (4, if `Old Cap` is fungus).
2. **Rule 2 — "living creatures of flesh, leaf or shell in the majority":**
   - **Broken on the Game Designer's own table** in **The Black Above** (`3/6 = 50%`, not a majority; **2/6** under my count once `Comet Dog` is dirty ice).
   - **Broken under my count** in **The Hurry** (`4/8` without `Shy Wish`), **The High Islands** (`5/10` if `Kite and Warden` is a thing), **The Long Meadow** (`5/11` if `Hill Ram`, `Moon Wolf`, `Cutlery Magpie` aren't flesh/leaf/shell; `6/11` with `Hill Ram`), and borderline in **The Locked Library** (`6/12` if wax `Candle Wizard` isn't flesh).
3. **Rule 5 — "Mini bosses and bosses: at least two in three are living creatures" (37/55 needed):**
   - **Fails under a consistent definition.** The Game Designer's 38/55 (1 above the bar) counts **7 doubtful/invalid entries as living**: `Great-Uncle Gulp` (slime — excluded by the Game Designer's own definition on line 449!), `Nobody Home` (house), `Mother Lode` (vein of gold), `The Shape of a Beast` (7 stars), `Under the Weather` (mist/elemental), `Long Patience` (stone), and `The Hollow Fig` (not designed). Excluding those drops living bosses/mini-bosses to **31–33 of 55 (< 37)**.
4. **Rule 1 — "Things come alive ≤ 1/6 of all Mobs (39), ≤ 2 per land":** per-land cap holds; overall total is 28 (table) or 31–32 (my count) without machines, **42–43** if Sunk City's 11 machines count alongside things.
5. **Rule 4 — "≥ 2 Mobs to fear/be in awe of, ≤ 2 mainly a joke":** Long Meadow and our 6 own large lands have no fear/awe vs joke breakdown yet (Meadow has no pre-Turning-Point Mob that is scary/awe-inspiring).

---

## 4. Weapons (section 5)

**Covered (numbers):** **22/22** Terraria weapon kinds present (+ Heavy/tools, Thrown, Songs/other), **every kind ≥ 3** (lowest: 3; highest: 16 whips, 11 minions). Special shots: 7 new + old.

**What is wrong or missing:**

1. **Zero weapons for our 6 own large lands** in `lands.md` section 4 (only their 6 mini-boss drops exist in section 1).
2. **Weapons referencing creatures/names that no longer exist or do not live there:**
   - `*White Fox*` (Whitewood minion, `lands.md:629`) — Whitewood has no fox.
   - `*Porcupine*` (Dunes dart, `lands.md:619`) — Dunes has no porcupine.
   - `*Fire Newt*` (Low Fires minion, `lands.md:629`) — old `Salamander` became frosty `Always Cold`; the newt is `Glass Newt` in Caverns.
   - `*Parasol*` (Shores turret, `lands.md:630`) — named after old `Parasol Jelly`, now `Standing Rain`.
   - `*Snap Pot*` (Big Green turret, `lands.md:630`) — echoes old `Snap Lily`, now `Second Taste`.
   - `*Marlin*` (Shores sword, `lands.md:607`) — no marlin Mob (minor).
3. **Six exact Mob/weapon name collisions:** `Real Firefly` (Low Fires Mob & flame thrower), `Button Boys` (Lampcaps Mob & minion), `Floor Tongue` (Throat Mob & whip), `Whispering Threads` (Lampcaps Mob & Wrong Number weapon), `Familiar Wings` (Big Green Mob & old Raw Nerve weapon), `Hanger-On` (Shores Mob) vs `Hangers-On` (All About Me weapon).
4. **19 renamed-boss weapons still on old city themes** (`lands.md:713-718`: e.g. `Ten Wicks`, `Flash Pan`, `Negative`, `Rivet Gun`, `Lift Boy`, `Barrel Organ`, `Wooden Herd`) are only flagged as "need new bodies/names". Also `Overdue`'s removed weapons in `bosses-and-their-weapons.md` are not explicitly retired/reassigned in section 5.

---

## 5. Ten random creatures against the seven questions + known-work echoes

**How picked:** All 277 unique named creatures (238 Mobs + 6 own-land mini bosses + 33 bosses) extracted from `lands.md`, sorted alphabetically, sampled with Python `random.Random(20261225).sample(all_creatures, 10)`.

| # | Creature (where) | Fails | Strict verdict |
|---|---|---|---|
| 1 | **Spout Snake** (Toad Court, short table) | Q3, Q4, Q5, Q6 | **FAIL** — plain water snake outline; no visual cue on body for weak/hurts; no idle gesture |
| 2 | **Echo** (Hurry, short table) | Q2, Q3, Q4, Q5, Q6 | **FAIL** — "bright line round nothing" has no Hurry material, no own silhouette, overlaps with `Follower` |
| 3 | **Moon Snail** (Hurry, short table) | Q2, Q3, Q5, Q6 | **FAIL** — moon shell feels Black Above, not Hurry; overlaps with `Snail Street` & `Moon Wolf` waning; thin detail |
| 4 | **Hush-Hush** (Library, short table) | Q3, Q5, Q6 | **FAIL (close)** — 5th moth in the game (`Moth Lamp`, `Familiar Wings`, `Moon Moth`, `Hole Moth`); needs full entry |
| 5 | **Pearl Mother** (Bad Orchard, short table) | Q2, Q6 | **FAIL (close)** — pearls belong visually to Shores, not Bad Orchard; needs idle body motion |
| 6 | **Humming Top** (Sunk City, `mobs.md`) | Q1, Q4, Q5, Q7 | **FAIL** — plain wind-up tin top; no visual fight cue or hurt/beaten changes; omitted from city rewrite note |
| 7 | **Dropped Stitch** (Lost Coat boss) | Q5, Q6, boss Entrance | **FAIL (needs full boss sheet)** — strong Q1–Q4 & Q7 + co-op, but missing 3rd detail layer, idle motion, and Entrance |
| 8 | **Sea Raiders** (Two Shores, short table) | Q1, Q2, Q6 | **FAIL** — lampshade/door/stove/cushions have zero Shores material; reverts to the rejected household-thing theme |
| 9 | **Mist Dog** (Old Bones small land) | Q1, Q3, Q4, Q5, Q7 | **FAIL** — invisible except collar and lead; only a two-line utility seed |
| 10 | **After the Flash** (Lightning Fields boss) | Q5, Q6, boss Entrance | **FAIL (needs full boss sheet)** — great Q1–Q4 & Q7 + co-op, missing 3rd detail layer, idle motion, and Entrance |

*Result: **0/10** pass all seven questions today. Note that 7 came from intentionally short summary tables, but `Echo`, `Sea Raiders`, `Humming Top` and `Mist Dog` have real Q1–Q3 design faults beyond brevity.*

### Echoes of known games or films

- **High risk (too close to Terraria itself or an unmistakable single IP):**
  - **`Lady Stone-Eye`** (White Stage / Marble Cave: turns you to stone with her gaze, defeated with a mirror) → **Terraria's Medusa** (same biome — Marble Cave — and same mechanic!).
  - **`The Keeper`** (two giant hands and a face behind the world) → **Terraria's Moon Lord** (and *Smash Bros.* Master/Crazy Hand) — filling Moon Lord's exact job with a hands+face silhouette invites direct comparison.
  - **`Gulp`** (name + slime with objects visible inside) → **Spyro** (boss Gulp), **Terraria** slimes with items inside, **D&D** Gelatinous Cube.
  - **`The Lodger`** (walking chest on little legs) → **Discworld** (The Luggage) / **Dark Souls & Terraria** Mimics.
  - **`Chorus`** (white statues that move only when nobody looks) → **Doctor Who** (Weeping Angels).
- **Medium/notable echoes (worth checking visually when drawn):**
  - **`Potted Guard`** (sunflower in helmet) & **`Five in a Pod`** (shooting pea pod) → *Plants vs. Zombies*.
  - **`The Picnic`** (shrunk on a giant picnic blanket) → *Grounded* / *It Takes Two* / *Pikmin*.
  - **`The Lost Coat`** & **`Dropped Stitch`** (tweed, zips, buttons, knitted bull) → *Yoshi's Woolly World* / *Kirby's Epic Yarn* / *Unravel*.
  - **`Small Island`** (ancient turtle carrying an island with tree & spring) → *Avatar: The Last Airbender* (Lion Turtle) / *Pokémon* (Torterra) / *NeverEnding Story*.
  - **`Long Patience`** (mossy stone giant with gardens on knees) → *Castle in the Sky* (Laputa) / *Shadow of the Colossus*.
  - **`Wall Picture`** (painted figure moving along tomb walls) → *Zelda: A Link Between Worlds*.
  - **`Signed Skin`** (demon with contracts written on skin) → *Cuphead*.
  - **`Behind the Paper`** (turning book pages flips the room) → *Paper Mario* / *It Takes Two*.
  - **`Dry Well`** (giant sand funnel monster) → *Star Wars* (Sarlacc) / *Terraria* Antlion.
  - **`Nobody Home`** (living running cottage) → *Howl's Moving Castle* / *Monster House*.
  - **`The Big Finish`** (one-man-band giant) → Pixar's *One Man Band*.
  - **`Everybody's Bones`** (mouse on cat on dog on horse) → *Town Musicians of Bremen* (folk tale, fine if intended).

---

## 6. Cross-sheet mismatches, dead links, old names left

- **Dead links:** **0** across all 8 checked sheets (all file paths and `#anchors` resolve).
- **Names in one sheet and not the other:**
  - `The Hollow Fig`: in `lands.md:337` and `creatures-other-lands.md:458`, **absent** from `creatures-other-lands.md#the-big-green` (while `lands.md:599` puts `The Head Gardener` in Big Green).
  - `The Shrine Guard`: in `lands.md:171, 599`, **absent** from `creatures-other-lands.md:458`'s mini-boss table.
  - 6 Sunk City Mobs (`Lost Postman`, `Salvage Crane`, `Oiler`, `Stilt Wheel`, `Humming Top`, `Latecomer`): counted in `lands.md:534-535` and `creatures-other-lands.md:437`, omitted from the Sunk City rewrite note (`creatures-other-lands.md:409`).
- **Duplicate / colliding names:**
  - `Odd Glove`: rare Mob in `The Lost Coat` (`lands.md:137`) **and** pet in `mob-numbers.md:239`.
  - `Windfall`: Bad Orchard Mob (`lands.md:363`, `creatures-other-lands.md:127`) reuses the retired evil name `The Windfall` (`lands.md:246`, retired because of Zelda & Steam!).
  - `Standing Rain` (Two Shores Mob) vs `The Hanging Rain` (Aether small land) — very close.
  - Plus the 6 Mob/weapon collisions listed in section 4.
- **Old names / superseded details left in the new sheets:**
  - `lands.md:252` lists `Toad Idol -> Toad Spout` as a Mob rename, but `Toad Spout` is a Turret weapon (`lands.md:630`), not a Toad Court Mob.
  - `meadow-mobs.md:17` still has a `Shared body` column (`lands.md:767` dropped shared bodies), and `meadow-mobs.md:20` still says Crowcoat *"Swings its pole 2 far"* (contradicting `creatures-meadow.md:72` *"no pole for a leg"* and `meadow-mobs.md:107` *"hayfork"*).
  - `more-bosses-and-events.md` and `events-and-places.md` still carry the pre-`lands.md` boss names (`Overdue`, `The Big Drip`, `Hold Still`, `Going Down`, `Special Delivery`, `Once Around`, `The Little Minute`, `Brass Contrary`, `The Two Who Went Up`) — expected until updated, flagged so nothing falls through.

---

## Second verdict (2026-12-25, on `origin/next-playtest` `b3c05bc`)

Checked only the findings from the first verdict above, plus the new creatures, bosses, mini bosses and [lands-table.md](lands-table.md) added in `a5843a2` and `9046afb`.

**Verdict: PASS (with three minor notes).** Every blocking finding from round 1 is fixed; 0 dead links across `lands.md`, `lands-table.md`, `creatures-other-lands.md`, `more-bosses-and-events.md` and `meadow-mobs.md`; table arithmetic is exact (**244 Mobs**).

### What was checked

1. **The Hollow Fig:** **Fixed.** Full mini-boss entry added in [creatures-other-lands.md](creatures-other-lands.md#the-big-green) (living strangler fig, plant, drops *Fig Glove*). `The Head Gardener` became **The Green Mother** (living moss-and-root animal) on Visiting Day ([more-bosses-and-events.md](more-bosses-and-events.md#4-mini-bosses)). `The Shrine Guard` is now counted in the 23 land mini bosses.
2. **Medusa and Moon Lord echoes:** **Fixed.**
   - `Lady Stone-Eye` is gone, replaced by **Hard to Please** (wingless white theatre birds clapping bone breast-plates in the White Stage) — original, zero Medusa echo.
   - **The Keeper** is redesigned from "two hands and a face behind the World" to one small person stretched and wound three times round all the lands like string round a parcel, face pressed inward — zero Moon Lord echo.
3. **Clashing names and sheet mismatches:** **All round-1 collisions fixed.** All 6 Mob/weapon collisions (`Mostly Claw`, `Hearsay`, `Old Friend`, *Firefly Belly*, *Cap on Cap*, *Long Lick*), `Odd Glove` (`Five Fingers`), `Windfall` (`Fit to Burst`), `Standing Rain` (`Evening Grass`), the 6 weapons naming non-existent creatures (*Cold Nose*, *Dry Thistle*, *Little Slag*, *Trampoline Jelly*, *Third Taste*, *Wet Edge*, plus *Puffer*), `Toad Idol`, `meadow-mobs.md` (`Kind` column and Crowcoat's `hayfork`) and the 6 unbuilt Sunk City Mobs are all resolved.
   - **Minor (new collisions introduced):** **`Long String`** is now three different items — Kite Warden crafting material (`crafting-and-home.md:809`), `Legs from Above` Accessory (`creatures-other-lands.md:349`), and the Loud Range bow/first-chest weapon (`lands.md:677`, `lands-table.md:100`). Also **`Iron Sand`** is both a Lightning Fields Block (`lands.md:922`) and gun (`lands.md:674`), and **`Bog Oak`** is both a Loose Fen material (`lands-table.md:64`) and heavy weapon (`lands.md:679`).
4. **Kinds by land (Rule 1 & Rule 2):** **Fixed.**
   - All 4 previously failing non-exempt large lands now pass Rule 2 (≥ 5 non-thing kinds) on both the table and my own count: **The Toad Court** (`Window Fish`, 5 kinds, 6/7 living), **The Black Above** (`Somebody Else's Tree` + living `Comet Dog`, 5 kinds, **4/6 living** — now a clear majority under both counts), **The Leaf Deep** (`Walking Larder` dormouse + `Three Hundred Feet` + `Full Antlers`, 6 kinds, 7/8 living), **The Loose Fen** (`Left and Right` twin snakes, 5 kinds, 6/6 living).
   - **The Hurry** (`Same Again` crystal insect) now has 5 non-thing kinds and 6/8 living on the table (5/8 without `Shy Wish`, counting `Soap Gulp` as slime per `creatures.md`).
   - Things come alive dropped from 28 to **24 of 244** (**35** with Sunk City's 11 machines), well below the 1/6 cap (40).
   - Unchanged borderlines (accepted): `Loud Range` splits two invisible musical phenomena (`The Long Rest` elemental, `The Tune in Your Head` magical) for its 5th kind; `Small Island` (beast) and `Old Cap` (giant) are explicitly reasoned in `creatures-other-lands.md:484`.
5. **The 38 of 56 living bosses under my own definition:**
   - The 4 rewritten entries (**The Mother Lode**, **The Tuner**, **Everything Sticks**, **The Big Finish**) plus **The Hollow Fig** are all clearly living now, and `Nobody Home`, `Under the Weather` and `The Shape of a Beast` were rightly moved out of the living column.
   - Under my own strict "flesh, leaf or shell" definition, **5 of the Game Designer's 38 remain doubtful** on the 56 land bosses/mini bosses: `Slow Winter` ("a mountain that is moving house"), `Long Patience` ("stone guardian" in `lands.md:570`), `Shall We?` ("a bird of light" with mirror feathers), `Smoke Break` (demon of smoke), and `Great-Uncle Gulp` (slime — now explicitly included in `creatures-other-lands.md:470`). That gives **33 of 56** strictly flesh/leaf/shell, or **35 of 56** counting slime and demon (< 38 on the 56 alone).
   - **Counting all 67 with the 11 newly living Event mini bosses** (every one of the 11 is unambiguously a living creature of flesh, feather, shell or moss): **49 of 67 (73.1%)** on the table, **46 of 67 (68.7%, passes 2/3)** with slime and demon, or **44 of 67 (65.7%, 1 short of 45)** strictly excluding slime and demon.
   - **Minor:** `Sixty of Us` is "a shoal of glowing fish" in `lands.md:604` (living) but still reads "Sixty small lights" in `creatures-other-lands.md:216`; align the wording there.
6. **The four weak creatures:** **All 4 fixed and pass Q1–Q7** — **Same Again** (was `Echo`, reed-thin Hurry crystal insect showing your last move upside down), **Sea Raiders** (amphibious ray-like surf thieves with seaweed water bladders, zero household furniture), **The Humming Top** (centrifugal clock governor whose rising brass balls show its reach), and **Moss Hound** (was `Mist Dog`, rising green graveyard mound with ground-listening ears).
7. **Gaps closed:**
   - **Event mini bosses:** all 11 rewritten as living creatures (`more-bosses-and-events.md#4-mini-bosses`); also removes the `Out of His Box` / `Grumpy Box` and `The Big Wheel` rolling overlaps.
   - **Our 6 own large lands:** 18 new weapons added (`lands.md:658-681`), 6 post-Turning-Point (`after`) Mobs added across the 3 pre-Turning-Point lands (`Leaf Deep`, `Picnic`, `Lost Coat`), fear/awe vs joke table added (`lands.md:164-171`), and counting Blocks / fixed-place rules added for all 6 large lands, all 10 remaining small lands, and `Low Fires` / `High Islands` / `Black Above` row triggers (`lands.md:897-940`).
   - **[lands-table.md](lands-table.md):** covers weather (rain + gale), 8 herbs, 20+ land fish, 42+ small animals, and first-chests + 6 locked biome chests across all 25 lands, with 0 dead links. Resident happiness and travel lamps by land remain explicitly open for step 5a (`lands-table.md:133`).
8. **New creatures/bosses — known game or film check:** **None makes me name another game or film first.** In addition, rewriting `The Big Finish` (body percussion, no carried instruments) and `Everything Sticks` (lodestone-blooded mole instead of rolling ball) removed earlier echoes. Mild shared tropes only (not clones): `Three Hundred Feet` (sound-hunting under leaves), `Full Antlers` (ancient stag, distinguished by crow-filled antlers revealing thread hooks), `Only a Sparrow` (giant scale on the Picnic blanket), and `The Green Mother` (garden-backed beast, distinguished by sowing/watering/pull-out-plant play).

