# Notes for later slices, trial rules, and the painter's queue

Only what is still open. Checked against the code on **2026-12-29**. Settled notes are removed; Git has them.

## Notes for later code slices

- **Worn finds, two small things with their join:** *Round Eyes* stay as they are: nothing under the open sky, also in the Dim (Producer); add a test for the open sky. `StillToMeet` gives the same empty list for "no list here", "not known yet" and "met everybody"; let the rules say which one it is, so no screen has to work it out.
- **Digging two Spots (`feat/worn-finds`, small):** in `WorldHand.CheckDiggingRate` leave a `Second` out when its Block is already gone; a friend who digs it just before a bag packet costs one swing. Test: two Silt high, dig 0.18 s, `Set` the upper one empty, send a bag change, dig 0.12 s: the lower one is gone. Do it with the join of the worn finds.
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

- **Next for the painter, in order** (prompts in [painted-meadow.md](../design-system/painted-meadow.md#paintings-to-order-next-in-order-of-use-once-image-generation-resumes), [painted-side-lands.md](../design-system/painted-side-lands.md), [painted-bosses-and-traps.md](../design-system/painted-bosses-and-traps.md), and [painted-step-2-npcs.md](../design-system/painted-step-2-npcs.md)):
  1. Field stone in moss (Meadow sheet 3 again: it lies under every foot from minute 0)
  2. Forge 3 as it stands (`2 × 2` Blocks). It is drawn, not painted
  3. The first side-land Mobs (`FrostGulp`, `SandGulp`); later Lucky Gulp and the three bees
- **Artist:** three mends are on `art/night-mends`, then *Parasol Hat* and *Bucket and Spade* on the body ([how](../design-system/worn-costumes.md)). Later: badges for freely mixed masks and flames; `docs/design-system/pictures/game-*` still show lamp heads until Unity runs.
