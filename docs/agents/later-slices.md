# Notes for later slices, trial rules, and the painter's queue

Only what is still open. Checked against the code on **2026-12-29**. Settled notes are removed; Git has them.

## Notes for later code slices

- **Joining the Brewing Shelf with the saved plan of the Small World** (`feat/brewing-shelf` `59d57aea`, `feat/small-saved` `ab4644e3`). In `SaveFile.cs`: `SmallPlanVersion = 23` in place of the placeholder, `ShelfVersion = 24` stays the newest, the Plan's writer and reader come in beside the Shelf's (way 3 only from 23, the Shelf only from 24). Tests of the newest file ask for 24; on the Small World's side also `SavesTests.cs` 317 and `SmallPlanSavedTests.cs` 92 (`(24, 3)`). Old fixtures keep their numbers. The planted mistakes in `object-files.toml` and `visits.toml` aim at `Version = ShelfVersion`.

- **Sand Gulp and the spring (`WorldHost.Sand.cs`, `RunsApart`):** add `|| IsSprung(mob)` beside `taken.ContainsKey(mob)`, with a test on a Gulp of 60,000 health. Today no second blow is weak enough to reach it.
- **Traps (`3C.2b`):** disarming with the hammer, thrown things or thread ends that set off an untied organ, damage to Mobs that grows with the World, and quarter damage against bosses.
- **A beaten Gulp, for its picture ([gulp-crumb-moves.md](../design-system/gulp-crumb-moves.md)):** its garden lies for 6 s and then sinks for 2 s. All that the page asked of the rules is merged.
- **Little Uncle as a ball (`#74`):** a hole for a ball gives a little hill until [the other three shapes have been played](../sandbox/uncle-weapons.md).
- **Finds of the Caverns (`#91`):** *Cave lamp* and *Good Pick Hand* come with the Mobs that drop Dripstone, Crystal and Leather ([section 8](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds)).
- **Forged messages in tests:** a target on a Mob or Boss Part has one byte more (its part). Always send the valid target length in tests that claim to test another check.
- **Old counts that timed out:** seven entries were cut off before 2026-12-25, 15:20, and no later count of them was found. Count them again, or show that somebody did: *"a wedged stone ends"* (`weapons-2`), three of `saves` (*"a damaged copy is never the best"*, *"what cannot be read is no longer whole"*, *"a newer game stops everything"*), *"he starts outside the walls"* (`hush-messages`), *"one's own lock is not another's"* (`folder-windows`), and *"the others hear that it is one"* (`big-spark`).

## Approved trial rules & design notes

- **Step 3 trial values:** all trial values in [step-3-numbers.md](../sandbox/step-3-numbers.md) and all 16 boss cards + 10 land cards are approved by the Producer as **Trial** until played ([decision 75](../decisions.md)).
- **`3C.2` trap trial rules (Producer-approved):** a player's own PC reports pin hits and the Host checks them (Host sweeps only Mobs); a circuit stands still when no player is within 2 Chunks; a trap breaks with the Block it stands on; a Mob beaten by a trap pays only players who hit it.
- **`3S.2` four conditions (Producer-approved), for its next slices:** what happens to a player always reaches that player; a thread is live when either end is; gifts and prices stay with whoever they belong to; a fighter who left still hears how the fight ended.
- **Word rules:** *Conker* is fine as the plain chestnut name in-game, never in advertising. *"Lamp cage"* is called **brow plate**.

## Painter's queue & Artist follow-ups

- **Ready for art review.** [Lucky Gulp and the three bees](../design-system/gulp-crumb-moves.md#lucky-gulp-and-the-three-bees). Check the bucket in flight and the countdown beside the hive in the [comparison with Wick](../design-system/pictures/lucky-gulp-and-bees.png).
- **Also painted.** Frost Gulp and Sand Gulp on `art/painted-side-gulps` (`01af66a7`). Check the skater’s lean and the moving flag in `docs/design-system/pictures/side-gulps.png` on that branch.
- **Passed.** ~~Field stone in moss~~ and ~~Forge 3~~ in the [Meadow](../design-system/painted-meadow.md), ~~the three night mends~~ and ~~[Parasol Hat and Bucket and Spade](../design-system/worn-costumes.md)~~.
- **Painting briefs.** [Meadow](../design-system/painted-meadow.md), [side lands](../design-system/painted-side-lands.md), [bosses and traps](../design-system/painted-bosses-and-traps.md) and [Residents](../design-system/painted-step-2-npcs.md).
- **Later for the Artist.** Badges for freely mixed masks and flames. The `docs/design-system/pictures/game-*` views still show lamp heads until Unity runs.
