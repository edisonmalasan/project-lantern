# Step 4, Water and the other evil: scope and open questions

Written 2026-12-26 by the Game Designer (AI) from `origin/next-playtest` (`43a1d98c`), for [the roadmap](roadmap.md) (`4a Water`, `4b The other evil`) and Gate 3. **Paper only; all numbers are trials, and no ticket tables or unapproved weapon cards are written yet.** [The approved design](../design.md) and [decision 75](../decisions.md) stand.

**The evening step 4 makes possible.** One friend breaks into a flooded Cistern tank while another holds a thread from above to feed them air, then the two of you skim across the Two Shores, fish side by side on a pier you built, and dig the sixtieth fish free in the Lampcaps' lake. Back home you smelt blue copper at Forge 4, swing Light along a row of planted herbs so they jump up together, tune your favourite blade with Pling, and snap into a saved outfit and gear set before night falls. Even a newer friend playing with a Steady Hand (or in a Gentle World) can now march with the group through a second evil, the Throat, and ring the Locked Library's door to beat Put Together Wrong — finishing the smallest complete game that deserves the name.

## Decided by the Producer (2026-12-26)

**A for Q2, Q3, Q4, Q5, Q6, Q7, Q8, Q10, Q12, Q13 and Q15.** The other four are kept smaller, because step 4 is late, large and unplayed:

- **Q1: C.** The Lost Coat waits for `5b` and Medium Worlds. A Small World has one land of our own, and that is the Leaf Deep.
- **Q9: B.** Eight Tunings first, through the one shared table. The other twelve follow in `5a` when somebody has played the eight.
- **Q11: A, without the seven more pocket instruments and the sharing of their lines.** They go to `5a`.
- **Q14: A, without the two Great Works.** They go to `5a`.

Dab's Ice hollow lies at `(1066, 324)`, reserved from now on. All numbers stay trials. No tickets are written before step 3 has been played once in Unity: what we learn there will change them.

## 1. Open questions (decide with one letter each)

Ordered by how much else depends on the answer. Any new Item, message or save version number will be requested from the Producer when slices are written.

### Q1 · Small World optional land (`Lost Coat` in `4b` vs `Leaf Deep` in `3`)
- **Docs say:** [Roadmap](roadmap.md#the-steps) and [decision 70](../decisions.md) give a Small World (`2000 × 600`) **one** of our own six lands (`Leaf Deep` in 3, `Lost Coat` in `4b`). [Places of step 3](places-step-3.md#1-where-the-walk-begins--3a-3b-3c) already gave the 220-column slot (`1648–1867`) to `Leaf Deep`. [The lands](lands.md#which-lands-one-world-holds) lets the player ask for a seed with a chosen land.
- **Choices:** **A.** Share the one 220-column optional-land slot in Small Worlds — new seeds pick `Leaf Deep` or `Lost Coat` (choosable on New World; old step 3 Worlds keep `Leaf Deep`). **B.** Put both in every Small World by widening to `2220 × 600`. **C.** Defer `Lost Coat` (`Dropped Stitch`, `Both Sides of the Zip`) to `5b` / Medium Worlds so `4b` stays focused on Gate 3.
- **Recommendation:** **A** (or **C** if `4b` must stay tight; never **B**, which invalidates `places.toml` and `#26` sizing).
- **Cost to build:** A is small for the maker (reuses the 220-column slot) plus medium for `Lost Coat`'s two-state cloth patches and two bosses; B is large (re-checks every coordinate); C saves a whole land and two bosses now.

### Q2 · Choice of evil and `The Throat` (`4b`) vs the old `Hush` rules
- **Docs say:** [Roadmap](roadmap.md#the-steps) puts **The Throat** (`The Raw Nerve`, Sore Teeth, tooth/sinew/pale jelly) in `4b` as the second evil beside the Bad Orchard. Older [crafting](crafting-and-home.md#the-two-kinds-of-sick-ground) and [living World](living-world.md#3-spreading-and-cleaning) still call the second evil **the Hush** (`Hush glass`, `Stopped Button`) and say Hush spreads into water and vines.
- **Choices:** **A.** `The Throat` **is** the second evil in `4b`: uses the second saved `Sickness` bit, twitches underfoot when you run, spreads on the same natural ground list as Crumble (`3f`, leaving water alone in `4b`), drops `bitten iron` from The Raw Nerve, and yields its Tuning-bell material (`pale jelly` or `Hush glass` equivalent) and `Stopped Button` in Sore Teeth. **B.** Also spread Throat/Hush into water and vines in `4b`, slowing swimmers by a third. **C.** Defer the New World evil selector to `5a` and keep `The Throat` as a test-seed toggle only.
- **Recommendation:** **A.** Keeps water physics decoupled from spreading in `4b` and delivers the user's choice of evil for Gate 3.
- **Cost to build:** A is small–medium (reuses `3f`'s spread engine and `3j`'s 3-trigger wake); B is medium–large (adds per-cell liquid sickness and sync); C delays a Gate 3 requirement.

### Q3 · Water flow scope in `4a` (and air down the thread vs buckets)
- **Docs say:** [Liquids](liquids.md#4-cost-online-a-proposal-for-the-lead-programmer-21) and [technical plan](technical-plan.md#5-light-liquids-and-other-living-things) cap awake liquid cells at **500 world-wide** (Host ticks 10/s, sends to Guests 5/s inside their `5 × 5` neighbourhood, ≤8 KB/s each; Host counts air). [Liquids §5](liquids.md#5-what-comes-when) puts water flow, swimming, air, drips and `Skim` in `4a`, and buckets/pumps/pipes/air-thread in `5a`, while §2 & §5 ("Try first") treat **passing air down the thread** as the signature co-op test of water.
- **Choices:** **A.** Build water flow (500-cell cap, 5/s Guest stream), wading/swimming, Host-counted air (24 s, 5%/s out of air), drips, `Skim`, **and air down the thread** in `4a`; keep buckets, pumps and pipes in `5a`. **B.** Leave air down the thread for `5a` too. **C.** Also bring the plain water **Bucket** forward into `4a` so players can build 30-Block fishing ponds early.
- **Recommendation:** **A.** Passing air down the thread is our game's own water twist and costs very little on top of `WorldHost.Threads`.
- **Cost to build:** A is large overall (first liquid engine), with air-thread adding only a small slice; B saves very little; C adds scoop/pour conservation and flood abuse tests before `#26` measures water.

### Q4 · Where `Sixty of Us`, `Bob` and the `Cisterns` live (`4a`)
- **Docs say:** [Bosses](bosses-and-their-weapons.md#how-the-evils-and-the-machines-are-woken) and [places of step 3](places-step-3.md#the-lake-below-the-second-cave--3b3-now-sixty-of-us-in-4a) put **Sixty of Us** in `lampcap_lake` (`1520, 166`, already reserved with the 60th fish's 3-column stone wall). Meanwhile [places.toml](maker/places.toml) still reserves `cistern_tank` (`1330, 194`, `step 4`) and `long_shore_sea` (`4, 395`, `step 4`), and [crafting](crafting-and-home.md#who-comes-and-when) puts **Bob** on a Cisterns pier liking Wave's Foot (Two Shores).
- **Choices:** **A.** Keep **Sixty of Us** in `lampcap_lake` (`1520, 166`), flood `cistern_tank` (`1330, 194`) as the Cisterns exploration/fishing hall (Tin Snappers, Banded chest, Dot's `Bring it dry` quest), and place **Bob** on the `long_shore_sea` (`4, 395`) pier (matching his preferred land, Two Shores). **B.** Keep Bob inside `cistern_tank` instead of at the Shore. **C.** Move Sixty of Us back into `cistern_tank` and leave `lampcap_lake` as a plain fishing lake.
- **Recommendation:** **A.** Zero `places.toml` churn, keeps the drawn 60th-fish puzzle in `lampcap_lake`, and introduces players to Bob right on the surface Shore.
- **Cost to build:** A and B are small (all three basins are already reserved in `places.toml`); C requires redrawing `cistern_tank` and discarding `lampcap_lake`'s divider work.

### Q5 · `The Locked Library` (`4b`) and `Put Together Wrong` vs `Overdue`
- **Docs say:** [Roadmap](roadmap.md#the-steps) and [bosses](bosses-and-their-weapons.md#1-the-line) put **The Locked Library** and **Put Together Wrong** (main stage 4 boss: drops `wired bone` for `Forge 5` and `Bone pick`, unlocks digging Library walls, retires `Overdue`) in **`4b`**. However, `places.toml` marks `library` (`160, 238`, `80 × 230`) as `step 6`, `Sill` arrives in step 6, and `Put Together Wrong` has no attack sheet yet (only `Overdue` does).
- **Choices:** **A.** Open `library` (`160, 238`) in `4b` with undiggable walls until **Put Together Wrong** (woken at the front door in the Dim) is beaten; write its new skeleton-boss attack sheet and four-Class weapon cards for `4b` (retiring `Overdue` permanently, keeping the 6 locked Biome chests sealed until `7b` and `Sill` in `6`). **B.** Reuse `Overdue`'s written room/Stamp/Shelves/Reading Aloud fight in `4b` under the name `Put Together Wrong`. **C.** Keep `library` sealed until `5b` and end Gate 3 after `The Raw Nerve` (moving `Bone pick` and `Put Together Wrong` out of `4b`).
- **Recommendation:** **A.** Keeps `roadmap.md`'s Gate 3 progression intact and avoids the high cost of simulating every player weapon in `Overdue`'s Reading Aloud.
- **Cost to build:** A is medium–large (Library interior, wall-dig lock, one main boss + 4 cards); B is large (AI playback of arbitrary player weapons); C trims `4b` substantially but leaves `4b` short of its listed main boss.

### Q6 · `The Carried Queen` (`4a`) and `Honeypot Nest` honey (surface vs liquid)
- **Docs say:** [Roadmap](roadmap.md#the-steps) and [lands](lands.md#the-small-lands-inside-the-others) put **Big Green**, **Honeypot Nest** (*"Honey holds you, and heals you while it does"*), and **The Carried Queen** (optional stage 4 boss, `Sticky End` + 3 weapons) in **`4a`**. Yet [liquids](liquids.md#5-what-comes-when) puts liquid wax in **step 6**, not `4a`, and The Carried Queen has no attack sheet yet.
- **Choices:** **A.** Build Honeypot Nest honey in `4a` as a **non-flowing sticky Block/coating** (slows movement and heals slowly while standing on/in it, no second flowing liquid yet), and write The Carried Queen's attack sheet + 4 cards for `4a`. **B.** Build flowing liquid wax/honey early in `4a` (including `water + wax` mixing). **C.** Keep `Big Green` (vines, thorns, Mobs, blue copper) in `4a`, and defer `Honeypot Nest` and `The Carried Queen` to `4b` or `6`.
- **Recommendation:** **A.** Protects `4a`'s water engine from a second liquid while keeping Big Green's optional boss and Honeypot Nest playable.
- **Cost to build:** A is medium (one boss + one sticky-heal ground rule); B is large (second flowing liquid + mixing rules two steps early); C cuts one optional boss from `4a`.

### Q7 · `Lost Property` (`4a` boss) — five reactions or three first?
- **Docs say:** [Roadmap](roadmap.md#the-steps) puts **Lost Property** (stage 3 optional boss, ends Night of Lost Things, rewards `Luggage Ticket` + Outfit piece) in **`4a`**. [Bosses §4](bosses-and-their-weapons.md#lost-property--stage-3--ends-the-night-of-lost-things--2100-health) lists **five** loose-item reactions (umbrellas, boots, silt/rubble, glass, soft cloth/felt), while §7 notes *"start with three"*.
- **Choices:** **A.** Ship all **five** written reactions in `4a` (umbrellas float/drop, boots stamp, silt/rubble slows + mud, glass rings + splinters, soft items sleep 3 s). **B.** Ship **three** first (umbrellas/boots + silt/rubble + glass) and add soft-sleep in `5b`. **C.** Move Lost Property to `4b` (keeping `4a` focused on water, fishing, Two Shores, Big Green and Sixty of Us).
- **Recommendation:** **A.** All five read existing `LooseItems` categories and are tiny data-driven branches once the eat loop exists; `Luggage Ticket` is needed before `Bundle on fall` (Q11).
- **Cost to build:** A is medium; B saves ~1 small slice; C delays `Luggage Ticket` and `Bundle on fall` to `4b`.

### Q8 · `Long Swing`, Banded chests (`Click` is in `5a`) and `Shadow Show`
- **Docs say:** [Weapons by step](weapons-by-step.md#3-the-table) puts **Long Swing** (stage 4 Steel, Banded chest in Wheelhouse/Cisterns) and **Shadow Show** (stage 4 Spark, Sunk Ballroom music chest) in step 4. [The World §7](world.md#locked-chests) locks Banded chests behind a key from **Click**, who does not arrive until **`5a`** ([people](people-and-firsts.md#who-comes-in-which-step)). Meanwhile [lands-table](lands-table.md#3-the-chests) lists `Shadow Show` in the Hurry chest (step 6), whereas [places of step 3](places-step-3.md#four-rooms-along-the-way--3c-3a2a) already reserved `Shadow Show` in the Sunk Ballroom music chest for step 4.
- **Choices:** **A.** Keep `Long Swing` in `4a` in an **unlocked** Cisterns Banded chest (or opened by a Banded Key dropped by Cisterns Tin Snappers until Click arrives in `5a`), and keep `Shadow Show` in the Sunk Ballroom music chest in `4a`/`4b` (matching `places-step-3.md`). **B.** Defer `Long Swing` and Banded chests to `5a` with Click, and substitute a Two Shores / Big Green land weapon in `4a`. **C.** Hand out Click's Banded Key as a temporary Dot quest reward in `4a`.
- **Recommendation:** **A** (specifically unlocked Cisterns Banded chest in `4a`, adding Click's lock only in `5a` when Click exists, or a Tin Snapper Banded Key drop if locked chests must be tested in step 4).
- **Cost to build:** A is small (uses chests already in `places-step-3.md`); B removes a written step 4 Steel weapon; C adds throwaway quest wiring.

### Q9 · `Tunings` (`4b`, Pling) — all 20 via one modifier table, or a starter 8?
- **Docs say:** [Weapons and rarity §4](weapons-and-rarity.md#tunings) defines **20 Tunings** (12 weapon, 4 Accessory, 4 pick), sold 3-choice by **Pling** (Belfry, after Old Hush), rolled on 1 in 3 finds, and offered as a 2-choice boss repeat reward once all 4 boss weapons are owned (replacing step 3's `MaterialInstead = 8`). §9 notes *"If something has to go, cut Tunings first."*
- **Choices:** **A.** Build all **20 Tunings** in `4b` through the shared modifier/event hooks (no per-weapon code), Pling's 3-choice shop, 1-in-3 find roll, and switch boss repeats from `MaterialInstead = 8` to 2-Tuning choice. **B.** Ship a starter **8** (`Snappy, Long, Biting, Glowing` on weapons; `Sturdy, Striding` on Accessories; `Snappy, Long` on picks) in `4b` and add the remaining 12 in `5a`. **C.** Keep `MaterialInstead = 8` on boss repeats until Tunings pass playtest.
- **Recommendation:** **A** (all 20 are generic combat/bag/dig rules rather than per-weapon overrides, so a single modifier table keeps testing bounded; fall back to **B** if `4b` runs long).
- **Cost to build:** A is medium (modifier hooks in `WeaponHost`, `Armour`, `Bag`, `Pick` + `SaveFile` Tuning id); B is small–medium.

### Q10 · `Saved sets`, `Accessory looks` and `Dyes` (`4b`)
- **Docs say:** [Roadmap](roadmap.md#what-comes-beside-the-lands) puts **saved sets, dyes and lamp colours** in `4a, 4b`; [gear and growing](gear-and-growing.md#every-place-a-player-has) puts **Accessory looks** (matching slots 1–4) and **two plain dyes** (`Dye`, `Dark green dye` at Sewing Table; Hem sells plain dyes) in step 4, reserving all 27 dyes and coatings for step 6 (Smudge).
- **Choices:** **A.** Build **3 saved sets** (F1–F3 outside boss fights, referencing bag items without copying), **Accessory looks places (1–4)**, and the **first 2 plain dyes** (rules store dye id only; Art Director owns tinting; lamp shape and flame colour stay unhidden) in `4b`, leaving the other 25 dyes and coatings for step 6. **B.** Build saved sets and Accessory looks in `4b`, pushing all dyes to step 6 with Smudge. **C.** Ship Hem's full 15-colour plain-dye set in `4b`.
- **Recommendation:** **A.** Fulfills Gate 3's design promise cleanly without pulling step 6's dye/coating catalogue forward.
- **Cost to build:** A is medium (`Bag`/character save + 2 dye recipes); B saves ~1 small slice; C adds 13+ items/recipes before step 6.

### Q11 · `Long Thread` to a friend, `Bundle on fall`, `Small map` and `Pocket instruments` (`4a/4b`)
- **Docs say:** [Step 3 Q3](step-3.md#2-the-questions-and-what-was-decided) deferred **Small map** and **Long Thread** (free from any lit lamp once/min, `Spool` from anywhere, friend approves via hold G / LS, 30 s free boss-door call) to step 4. [Roadmap](roadmap.md#where-each-feature-begins) puts **Bundle on fall** (25% of materials outside boss fights, returns to `Luggage Ticket` chest after 24 min of play) in step 4, and puts **9 pocket instruments** (plus 40-Block friend sharing) in step 4 *"if there is time"*.
- **Choices:** **A.** Include **Long Thread** (reusing `3O`'s preload/ready/cancel protocol) and **Bundle on fall** (paired with `Lost Property`'s `Luggage Ticket`) in `4a/4b`, keep **Small map** as a UI toggle over `3B`, and mark the **7 extra pocket instruments** beyond step 3's `Moon Glass` & `Small Vane` (and 40-Block sharing) as cuttable-first. **B.** Require all 9 pocket instruments and 40-Block sharing for Gate 3. **C.** Defer `Bundle on fall` to `5a` (keep zero-drop falling through Gate 3).
- **Recommendation:** **A.** Long Thread is a core Gate 3 co-op feature and directly reuses `3O`; Bundle on fall belongs with `Luggage Ticket` and `Gentle` (which drops nothing).
- **Cost to build:** A is medium (reuses `3O` transfer and `Owed`/personal chest); B adds 7 extra HUD feeds; C drops a listed Gate 3 item.

### Q12 · `Notebook`, `Firsts 1–42`, `3 small animals`, `Odd Glove` pet and `100-kill visitors` (`4b`)
- **Docs say:** [Modes §6](modes-and-together.md#6-what-comes-when) puts the **Notebook** (Mob pages, odds at 10, +10% trade bonus at 25, wall sign at 100), **Firsts 1–42** (7 signposts), **1 pet (`Odd Glove`)**, and **3 small animals** (`Lamp Sparrow`, `Button Snail`, `tin frog`, caught by thread tap into `Jar`) in the Smallest Version (`4b`). [Weapons §10](weapons-and-rarity.md#beating-many-of-one-mob) also gives a wandering Base **visitor** at 100 kills, while **Nibble** arrives in `5a` and **Sill** (notebook prizes) in `6`.
- **Choices:** **A.** Ship **Notebook** (1/10/25/100 wall signs, no Sill prizes yet), **Firsts 1–42** (7 signposts), **3 starter small animals + Jar**, and **`Odd Glove` pet** in `4b`; defer **100-kill Base visitors** and the other 39+ small animals to `5a` (with Nibble and Towns). **B.** Include 100-kill wandering Mob visitors (walk/greet only) in `4b`. **C.** Defer small animals and `Odd Glove` to `5a`, shipping only Notebook + Firsts in `4b`.
- **Recommendation:** **A.** Matches Gate 3 cleanly without writing Base-housing AI for every Mob kind in `4b`.
- **Cost to build:** A is medium (Host counters + 1 jar + 1 cosmetic pet); B is large (per-Mob friendly AI in Bases); C trims Gate 3.

### Q13 · `Growing`, `Cooking` (`Stove` + dishes) and `Fishing` (`4a`) — starter scope
- **Docs say:** [Crafting §5](crafting-and-home.md#5-growing-cooking-brewing-and-fishing) lists **8 herbs** (1-day growth, wishes for double yield, 1 Light down thread once/day), **8 dishes** at the Stove (pan-sing hold/release for 3 vs 2 portions; +5% max health + 10 min effect), and **Fishing** (thread in ≥30 water Blocks, nibble/pull + friend anchor, Cisterns + land fish tables, Tin Drowned Box, Bob's odd fish). [Roadmap](roadmap.md#where-each-feature-begins) says *"growing and three dishes"* in step 4.
- **Choices:** **A.** In `4a`, ship **Growing** for all **6 herbs available through step 4** (`glowbud, lampcap, siltweed, saltwort, frost mint, rootfruit`; `gale poppy` and `cinderwort` wait for `5b`/`6`), **Cooking** with the **5 dishes** whose ingredients exist in `4a` (`Street toast`, `Fish on a stick`, `Cellar stew`, `Mint ice`, `Root pie`; `Salt fish`, `Poppy cake` and `Cinder soup` wait for Salt Flats / `5b` / `6`), and **Fishing** (≥30 water Blocks, Cisterns + Two Shores + Big Green + step 2–3 land fish, Tin Drowned Box, Bob's daily odd fish, Dot's `Friday's fish` & `Bring it dry`). **B.** Limit Cooking to the **3 starter dishes** (`Street toast`, `Fish on a stick`, `Cellar stew`) and Fishing to Cisterns + Two Shores only. **C.** Add all 8 dishes right away (leaving 3 uncraftable until Salt Flats / `5b` / `6`).
- **Recommendation:** **A.** Every recipe shown is craftable in `4a`, and players can fish in every flooded land they visit.
- **Cost to build:** A is medium (one shared crop timer, one Stove timing rule, one fishing table engine); B saves ~1 small slice; C violates Q4's no-dead-recipe rule.

### Q14 · `Gentle`, `Steady Hand`, `Glow Rugs` and the `Two Great Works` (`4b`)
- **Docs say:** [Roadmap](roadmap.md#what-comes-beside-the-lands) puts **Gentle** (+33% warnings, ≤2 attackers, 1 solo boss self-revive, half-flame hits, 75% boss health, no fall bundle) and **Steady Hand** (private half-damage toggle in Gentle/Normal) in `4b` (Gate 3). [Lands](lands.md#the-small-lands-inside-the-others) puts **Glow Rugs** (3+ Caverns moss caves, 30 s glow disguise) in step 4, and [crafting](crafting-and-home.md#the-first-two-great-works-step-5a) originally put **the first two great works** (`Fountain` and `Row of street lamps`, 5 parts × 100 M each) in step 4.
- **Choices:** **A.** Keep **Gentle & Steady Hand** required in `4b`, include **Glow Rugs** (3 Caverns caves, 30 s colour tag) in `4b`, and mark **the two Great Works** as cuttable-first if `4b` runs long. **B.** Require both Great Works in `4b` as Gate 3's coin sink. **C.** Defer both `Glow Rugs` and the Great Works to `5a`.
- **Recommendation:** **A.** Gentle and Steady Hand are essential to Gate 3's co-op promise; Great Works are great polish but never block progression.
- **Cost to build:** A is small–medium for Gentle/Steady Hand + Glow Rugs, plus medium if Great Works stay in.

### Q15 · Dab's Ice hollow (`10 × 6`) under the City (`682–1107`) and `4a`/`4b` Resident split
- **Docs say:** [places.toml](maker/places.toml) dropped Dab's old Ice hollow (`1290, 330`) because the City moved to `682–1107` and `1290` touched `shaft_1300`. Step 4 adds **Bob** (`4a`), **Dab** (mender in Ice hollow; sells `Air` potion, likes Cisterns), and **Pling** (Belfry after Old Hush; Tunings, likes Wheelhouse). [People and Firsts](people-and-firsts.md#what-each-one-likes-and-what-each-cannot-stand) still uses old city Biome names (`Wave's Foot`, `Cisterns`, `Wheelhouse`) for wishes.
- **Verified with `python tools/check_places.py` (0 faults on both mirrors):**
  - **Candidate 1 (proposed): `(1066, 324)`** (`x = 1066..1075, y = 324..329`, `10 × 6`) with east approach `x = 1076..1100, y = 324..327` to `shaft_1100`. Sits inside the City (`682–1107, 270–410`), **24 Blocks west of `shaft_1100`** (inside Dab's 40-Block knock range), **18 Blocks clear** below `sunk_ballroom`, **30+ Blocks** from `heartworks_tower_room`, **7 Blocks above** the `y = 304..317` ordinary chamber band, **57 Chebyshev** from nearest nook `rare_4`, and >150 Blocks from Crumb, Dot and Pling. Passes `check_places.py` with **0 faults** as either `footprint` or `later_hall`.
  - **Candidate 2:** `(876, 324)` (`x = 876..885, y = 324..329`) with east approach to `shaft_900` (0 faults, 14 Blocks clear of `shaft_900` and `trap_pin_organ_way_east`, 22 Chebyshev from `flame_4`).
- **Choices:** **A.** Place Dab's Ice hollow at **`(1066, 324)`** with approach to `shaft_1100`; ship **Bob + Dab** in `4a` (so Dab's `Air` potion arrives with water) and **Pling** in `4b` (with Tunings); map `Wave's Foot` → **Two Shores** and keep `Cisterns` and `Wheelhouse` as City halls for wishes. **B.** Place Dab's Ice hollow at `(876, 324)` with approach to `shaft_900`. **C.** Keep all three Residents (`Bob, Dab, Pling`) in `4b`.
- **Recommendation:** **A.** Maximum clearances on both mirrors, inside knock range of `shaft_1100`, and Dab's `Air` potion arrives right when players start diving.
- **Cost to build:** A is small (zero conflict in `places.toml`, reuses step 2–3 Resident rescue and shop seams).

**Settled alongside this sheet (`9ecd9fc2`, #64):** Compared `origin/docs/design-step-2b` (`9ecd9fc2`) against [ticket-land-weapons.md](ticket-land-weapons.md#one-slice-at-a-time) and the rules code ([ThreadSpark.cs](../../game/Assets/Lantern/Rules/ThreadSpark.cs), [WeaponHost.Threads.cs](../../game/Assets/Lantern/Rules/WeaponHost.Threads.cs), [ThreadSparkTests.cs](../../game/Assets/Lantern/Tests/Rules/ThreadSparkTests.cs)). **It is still right** — and more accurate than the previous wording, because `WeaponHost.EndOf` returns `null` when the original Mob, Boss Part or friend disappears **even after release** (`ThreadSpark.cs:40`), and Candle hits an attached Mob or Boss Part directly. Committed separately on this branch (`66484882`). *(Implementation note: on the Host, `HitAlong` keeps `FromFriend` = 5 validation slack for a released friend thread in case a hit message arrives after `LetGo`; the PC rule is `FromHook` = 3.)*

## 2. What can be specced now vs what waits for step 3 or `#26`

| Area | Can write the rules spec now (once Q1–Q15 are decided) | Waits for step 3 or `#26` before building or promising feel/scale |
|---|---|---|
| **`4a` Water & movement** | Cellular water flow (`0–8` levels, 500 awake cap, Host 10/s, Guest 5/s neighbourhood stream, dry 1/8 film, no pressure), `Water` ending `Burning` & applying `Wet`, Host-counted air (24 s, 5%/s drowning), air down the thread, drips warning, `Skim` dash rules | **`#26` Unity physics & 4-player load pass:** swimming stroke/drag feel, `Skim` dash feel, vine climb/thorn snag feel, and proving 500 awake water cells + 5/s Guest updates fit inside `10 KB/s` normal play and `120 KB/s` Host upload alongside 32 creatures. **`3S.2`:** live `5 × 5` Chunk neighbourhood filter for liquid updates |
| **`4a` Fishing, crops, cooking & potions** | 30-Block pool flood-count, bite/pull/friend-anchor rules, Cisterns + land fish tables, Tin Drowned Box, `Bob` & `Dab` shops/quests, `Air` & `Bite` potions, `Water` & `Chime` shots, planter/soil 1-day growth, herb wishes, Light-down-thread once/day, Stove pan-sing hold/release, starter dishes | **`3I` (Brewing Shelf & potion effects)** for `Air`/`Bite` potions; **`3N` (wishes)** and **`3L`/`3M` (Dot's board)** for `Bob`/`Dab` wishes and `Friday's fish` / `Bring it dry`; **`3a`/`3b.3`** filled basins for real-World fishing tests |
| **`4a` Lands & bosses** | `Two Shores`, `Big Green`, `Cisterns`, `Honeypot Nest` (under Q6), `Sixty of Us`, `The Carried Queen`, `Lost Property` + `Luggage Ticket`, and the 6 written `4a` weapons (`Whatever Shape`, `Long Way Round`, `Window Maker`, `Floor Fish`, `Long Swing`, `Shadow Show`) | **`3a`/`places.toml`** filled basins (`long_shore_sea`, `cistern_tank`, `lampcap_lake`) and `dabs_ice_hollow` (`1066, 324`); **`2R`/`3E`** (Night of Lost Things) for `Lost Property`; **new attack & weapon-card sheets** for `The Carried Queen` and `Sixty of Us` / `Lost Property` (Q5 boss-card approval gate) |
| **`4b` Evil, Library, metal & optional land** | `Forge 4` (`10 bitten iron + 10 cold iron`), `blue copper` smelting, `Kitemaker` Armour, `Bone pick` (power 5), `Big Popper`; `The Throat` spread + Sore Teeth + `The Raw Nerve`; `Locked Library` wall lock + `Put Together Wrong`; `Lost Coat` (if Q1=A); `Glow Rugs` | **`3F` (Forge 3)**, **`3f` (Crumble spread)**, **`3j` (Good Apples / 4th slot)**, **`3a` planning pass** (`library` at `160, 238`, 220-col optional slot); **new attack & weapon-card sheets** for `The Raw Nerve`, `Put Together Wrong`, and (if Q1=A) `Dropped Stitch` & `Both Sides of the Zip` |
| **`4b` Gear, Tunings, modes & co-op** | `Pling` + `Tunings` modifier table (1-in-3 roll, 3-choice shop, boss-repeat switch), `Saved sets` (F1–F3), `Accessory looks (1–4)`, first 2 dyes, `Gentle` & `Steady Hand` combat rules, `Long Thread` (free lamp / `Spool` / boss-door call), `Bundle on fall`, `Notebook` (1/10/25/100), `Firsts 1–42`, 3 small animals + `Jar`, `Odd Glove` pet | **`3H`/`3J`/`3K` (Gear, 4th slot, Looks)** for saved sets, Accessory looks and dyes; **`3B`/`3O` (Map & Great Lamp travel)** for `Long Thread` preload/ready/cancel and `Small map`; **`4a` `Lost Property`** (`Luggage Ticket`) for `Bundle on fall`; **Unity Gate 3 zip playtest** (waits until user allows Unity) |

## 3. Shape of the slices (five lines each; no ticket tables yet)

1. **`4a` Water engine, swimming, air and `Skim`:**
   - Pure-rules water simulation in its own files: 0–8 cell levels, 500-cell world cap, 10/s Host ticks, 5/s `5 × 5` Guest diffs, dry 1/8 film cleanup, no U-bend pressure, saved with `World` Chunks.
   - Wading/swimming movement rules, Host-counted air (24 s, 5%/s drowning), air down a friend's thread, `Water` ending `Burning` & applying `Wet`, and `Skim` dash across water tops.
   - Each slice tested Host + Guest at 150 ms / 2% loss with tank-breach agreement, late join, disconnect mid-flood and save/reload (keeping the 500-cell awake queue deterministic).
   - Shared-file touchpoints: `Chunk`/liquid byte in `SaveFile`, `WorldHost.Tick`, `WorldHost.Threads`, `3S.2` neighbourhood stream.
   - Water flow rules and air rules can start in parallel on small test tanks as soon as `3S.2` lands; Unity swim/Skim feel and bandwidth checks wait for `#26`.

2. **`4a` Fishing, growing, cooking and `4a` Residents (`Bob`, `Dab`):**
   - Fishing rules: ≥30 connected water Blocks, nibble/pull + friend anchor, Cisterns + land fish tables, Tin Drowned Box pity roll, `Bob` at `long_shore_sea` with daily odd fish and `Dot` water quests.
   - Growing and cooking rules: planters/soil, 1-day clock growth, herb wishes for double yield, 1 Light down thread once/day, Stove pan-sing hold/release, and starter dishes (+5% max health + 10 min).
   - `Dab` rescued from `(1066, 324)` with coin healing, effect-clearing and `Air`/`Bite` potion stock, plus `Water`/`Chime` shots.
   - Shared-file touchpoints: `WorldClock`, `SaveFile` (crops/quests/Drowned Box pity), `Bag`/`Recipe`/`Prices`, `WorldHost.UsedUp`.
   - Crop growth, Stove timing and fishing table rolls need nothing from `#26` and can be built as pure rules right after `3I` and `3L`.

3. **`4a` Water lands (`Two Shores`, `Big Green`, `Cisterns`) and `4a` bosses (`Sixty of Us`, `The Carried Queen`, `Lost Property`):**
   - Fill reserved `long_shore_sea`, `cistern_tank` and `lampcap_lake` with water; add `Two Shores` tide/Mobs, `Cisterns` Tin Snappers/Banded chest, and `Big Green` vines/thorns/Honeypot Nest/Mobs.
   - One slice per attack, wake, reward and memory/repeat for `Sixty of Us` (60th fish dig-through + `Skim` + 4 cards), `The Carried Queen` (4 cards), and `Lost Property` (end of Night of Lost Things + `Luggage Ticket` + Outfit).
   - Add `Long Swing` and `Shadow Show` (each weapon its own playable slice with thread move and 2-player check).
   - Shared-file touchpoints: `WorldMaker` (fills reserved basins only, never moving `3a`'s Plan), `BossFight`, `Loot`/`BossGifts`, `LooseItems` (Lost Property eating).
   - Boss attacks and `4a` weapon rules can start on drawn test arenas once cards are approved; basin filling waits on `3a`/`3b.3` and `4a` water.

4. **`4b` Second evil (`The Throat`), `Locked Library`, `Blue copper` / `Forge 4`, and `4b` bosses (`The Raw Nerve`, `Put Together Wrong`, optional `Lost Coat`):**
   - `Forge 4` (`10 bitten iron + 10 cold iron`), `blue copper` smelting, `Kitemaker` Armour, `Bone pick` (power 5) and `Big Popper` (5 × 5, hardness 3).
   - `The Throat` spread (reusing `3f`), Sore Teeth wake/regrowth (reusing `3j`), and `The Raw Nerve` (dropping `bitten iron`, 4th slot if first evil boss, 4 cards).
   - `Locked Library` (`160, 238`) undiggable wall lock + `Put Together Wrong` (drops `wired bone`, unlocks Library walls, 4 cards), plus `Glow Rugs` (3 Caverns caves) and (if Q1=A) `Lost Coat` in the 220-column slot.
   - Shared-file touchpoints: `WorldMaker` (evil selector, optional-land selector, Library fill), `SaveFile`, `BlockType`, `BossFight`, `Recipe`.
   - `Forge 4`, `blue copper`, `Kitemaker` and `The Throat` spread rules can start as soon as `3F` and `3f` merge; boss fights wait only for their approved attack/card sheets.

5. **`4b` `Pling`, `Tunings`, `Saved sets`, `Accessory looks` and `Dyes`:**
   - Shared modifier hook for `Tunings` across weapons, Accessories and picks (1-in-3 find roll, Pling's 3-choice shop in the Belfry after Old Hush, and 2-Tuning boss repeat choice).
   - Three `Saved sets` (F1–F3 outside boss fights, referencing bag items without copying, handling missing items cleanly) and `Accessory looks (1–4)`.
   - First 2 plain dyes (`Dye`, `Dark green dye`) stored as dye ids on gear/thread end; rules test no Strength change and no hidden mask/flame.
   - Shared-file touchpoints: `Bag`/`PackedBag`/`SaveFile` (character format version), `WeaponHost`, `Armour`, `Prices`, `Shop`.
   - All three can be specced and built as pure rules directly after `3H`, `3J` and `3K` — zero `#26` or water dependency.

6. **`4b` `Gentle`, `Steady Hand`, `Long Thread`, `Bundle on fall`, `Notebook`, `Firsts 1–42` and Gate 3:**
   - `Gentle` World mode (+33% warnings, ≤2 attackers, 1 solo boss self-revive, half-flame hits, 75% boss health, no fall bundle, Host mode-switch outside fights/Events) and private `Steady Hand` half-damage toggle.
   - `Long Thread` to a friend (reusing `3O`'s preload/ready/cancel protocol, 1/min free from lit lamp, `Spool`, 15 s friend consent, 30 s free boss-door call) and `Bundle on fall` (25% materials, safe footing, 24 min play return to `Luggage Ticket` chest).
   - `Notebook` (Host kill counters, 1/10/25/+10%/100 wall sign), `Firsts 1–42` (7 signposts), 3 starter small animals + `Jar`, `Odd Glove` pet, `Small map` toggle, and optional cuttable Great Works / extra pocket instruments.
   - Shared-file touchpoints: `WorldHost`, `SavedCharacter`, `BossFight`, `AttackTurns`, `Messages`, `3O` transfer helper.
   - `Gentle`/`Steady Hand` and `Notebook`/`Firsts` need nothing from `4a` water and can start right after step 3 rules; Gate 3 ends only when QA plays the built zip with two and four copies.
