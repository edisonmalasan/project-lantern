# Notes for later slices, trial rules, and the painter's queue

Split out from [STATE.md](../STATE.md) on **2026-12-26** so `STATE.md` stays short while preserving every open implementation note.

## Notes for later code slices

- **Nobody Home (`#93`, slice 7):** whoever lets the house sit down calls `rooms.AllChanged` and sets `checkWay`.
- **Lost Postman (`#96`, slice 3):** add a test and planted mistake for a batter who leaves while the letter flies back and whose player number somebody else gets.
- **Traps (`3C.2b` — left for later):** disarming with the hammer, thrown things or thread ends that set off an untied organ, and quarter damage against bosses.
- **Traps — for the game's own Unity code:** call `WorldGuest.SweepTraps` in every step and `BeHit` for what it gives, never across a jump by lamp, door or load.
- **Gulp & Crumb motion C# (`gulp-crumb-moves.md`):** before writing C#, Lead answers whether a Guest's PC knows a Gulp's health/max health, that its gate turns or stopped turning, and from which side a hit came (`feat/gulp-gate` is adding gate guarding + `MobHit`). A beaten Gulp's garden lies for 6 s and then sinks for 2 s.
- **World maker (`3a`):** all 151 reserved places live as data in [places.toml](../sandbox/maker/places.toml), checked by `python tools/check_places.py` (`--test` tries 14 broken copies).
- **Traps (`3C.2`–`3C.6`):** [six small test Worlds](../sandbox/trap-test-worlds.md) and the Game Director's four trap trial changes are merged into `living-world.md` and `step-3-numbers.md`.
- **Step 4:** [fifteen open questions](../sandbox/step-4-questions.md) are settled ([decision 76](../decisions.md)); no step-4 tickets before step 3 is played in Unity.
- **Forged messages in tests:** a target on a Mob or Boss Part has one byte more (its part). Always send the valid target length in tests that claim to test another check (seven old places already mended).
- **Pre-15:20 timeout recounts (`STATE.md` history):** confirm completed or recount the 7 pre-2026-12-25 15:20 timeout entries — *"a wedged stone ends"* (`weapons-2`), three of `saves` (*"a damaged copy is never the best"*, *"what cannot be read is no longer whole"*, *"a newer game stops everything"*), *"he starts outside the walls"* (`hush-messages`), *"one's own lock is not another's"* (`folder-windows`), and *"the others hear that it is one"* (`big-spark`).

## Approved trial rules & design notes

- **Step 3 trial values:** all trial values in [step-3-numbers.md](../sandbox/step-3-numbers.md) (through `e6ef4cbd`) and all 16 boss cards + 10 land cards are approved by the Producer as **Trial** until played ([decision 75](../decisions.md)).
- **`3C.2` trap trial rules (Producer-approved):** a player's own PC reports pin hits and the Host checks them (Host sweeps only Mobs); a circuit stands still when no player is within 2 Chunks; a trap breaks with the Block it stands on; a Mob beaten by a trap pays only players who hit it.
- **`3S.2` four conditions (Producer-approved):** what happens to a player always reaches that player; a thread is live when either end is; gifts and prices stay with whoever they belong to; a fighter who left still hears how the fight ended.
- **Word rules:** *Conker* is fine as the plain chestnut name in-game, never in advertising. *"Lamp cage"* is called **brow plate**.

- **Icicle, Camel Spit and cover:** `WorldHost.Weapons.Strike`, `WorldHost.Night.Shoves` and Camel Spit's `FirstInSpit` still test cover against the joined rectangle of a Mob's trail, so an Icicle can hit round a corner the Mob never stood at. The Boot asks about bodies the Mob really had (`feat/boot-mend`); do the same here once that is merged.

## Painter's queue & Artist follow-ups

- **Raster painting queue:** done and merged so far: Crumb's bakery stall (`art/crumbs-stall`), Hill Ram body/head & 24-cut motion (`art/hill-ram-repaint`, `art/hill-ram-parts`), Crowcoat & Dandelion Owlet painted cuts and pass-2 motion (`art/crowcoat`, `art/dandelion-owlet`, `art/meadow-mob-moves`), and Whitewood & Singing Dunes painted ground (`art/side-lands-ground` `4a484638`).
- **Next for the painter, in order** (prompts in [painted-meadow.md](../design-system/painted-meadow.md#paintings-to-order-next-in-order-of-use-once-image-generation-resumes), [painted-side-lands.md](../design-system/painted-side-lands.md), [painted-bosses-and-traps.md](../design-system/painted-bosses-and-traps.md), and [painted-step-2-npcs.md](../design-system/painted-step-2-npcs.md)):
  1. Field stone in moss (Meadow sheet 3 repaint — seen under every foot from minute 0)
  2. Standing Forge 3 (`2 × 2` Blocks), its bag icon, and cold iron bar icon
  3. Side-land plants (`art/side-lands-plants`) & first side-land Mobs (`FrostGulp`, `SandGulp`); later Lucky Gulp and the three bees
- **Bag icons (`audition-verdict.md`, [bag-icons-2.md](../design-system/bag-icons-2.md)):** first 14 flat bag icons (`art/bag-icons-flat` `7bdb8ce9`) and second 14 flat bag icons (`art/bag-icons-2` `6cfa9a89` — `#95`, `#91`, `#74`; Art Director **PASS** `2516d6b5`) are merged; 25 audition models & 25 later items remain.
- **Artist follow-ups:** Step-2 UI icons/swatches (`8b5a7f59`, Art Director **Keep** `7c337c09`), plain-Blocks door/oak (`d26d9e47`), slope grass (`7d390a80`), and Step-3 wireframe wording (`a339562a`) are all merged; next: side-land plants (`art/side-lands-plants`), `3C.3–6` drawn traps (`painted-bosses-and-traps.md`), badges for freely mixed mask/flame looks; `docs/design-system/pictures/game-*` still show lamp heads until Unity runs. (`art/warning-tint-rule` `8a1edfd7` closed without merge.)

- **Settled:** `Met.Has` leaves out numbers this game does not know, like `Met.Mobs`. Whoever took part in calming a cross twin has met it (on `feat/boot-stall`), so that Ask Crumb can name the Cross Boot.
- **Sources on Crumb's card (#98, #99):** the Claim ticket, the stall and both buns have their lines on `feat/boot-stall`. The pot of paint and the three tools get theirs with `#95` slice 4.
