# Open GitHub tickets: what is really left

Checked on **2026-12-29, 07:00** (Manila) against the issues on GitHub, `origin/next-playtest` (`2e0858fb`, `Messages 76`, `Save 20`) and the waiting branches in [STATE.md, section 3](../STATE.md#3-what-waits-to-be-merged). **Rule:** nothing is closed before it has run in Unity, unless its text asks only for rules.

## Step 2: tickets that ask only for rules

| # | Title | Merged | On a branch | Truly left |
|---|---|---|---|---|
| [#93](https://github.com/edisonmalasan/project-lantern/issues/93) | Nobody Home | All eight slices | – | Nothing of this ticket. **Can be closed** |
| [#98](https://github.com/edisonmalasan/project-lantern/issues/98) | The Night of Lost Things | All six slices | – | Nothing of this ticket. **Can be closed** once its last two boxes are ticked |
| [#91](https://github.com/edisonmalasan/project-lantern/issues/91) | What the lands give | The thread moves and all seven weapons | `merge/beds`: the finds of the Meadow, the Whitewood and the Dunes | The finds of the Caverns (*Cave lamp*, *Good Pick Hand*) wait for the Mobs that drop their materials, [section 8](../sandbox/ticket-land-weapons.md#8-make-and-use-the-finds) |
| [#96](https://github.com/edisonmalasan/project-lantern/issues/96) | The Lost Postman | Slices 1 and 2 | `merge/letters`: slices 3 to 6 | Its five counts, after The Other Boot is merged. Then it can be closed |
| [#74](https://github.com/edisonmalasan/project-lantern/issues/74) | Great-Uncle Gulp | The fight, his gifts, saving, the main rules of his four weapons | `feat/uncle-weapons-2`: *Ten Drops* on a thread and its Big Spark, the Springy and Round heads of *Pond on a Stick* | *Little Uncle* as a ball. [His sheet](../sandbox/uncle-weapons.md) keeps that until the other three shapes have been played |

**The Other Boot** (`2S`, [ticket](../sandbox/ticket-boot.md)) has no issue. All five slices are on `merge/boot-2` and wait for their counts. Almost everything else waits behind it.

The words and paper screens of all these are merged. Drawn and merged: the lost things, the Lost Postman, Peg, the House furniture, the land weapons and every bag icon. `art/night-mends` holds three small mends. The two bosses (Great-Uncle Gulp, Nobody Home) have [orders for their pictures](../design-system/painted-bosses-and-traps.md), but are not painted. The view in Unity comes later and belongs to no rules ticket.

## Step 2: tickets that also need Unity

| # | Title | Rules | Truly left |
|---|---|---|---|
| [#101](https://github.com/edisonmalasan/project-lantern/issues/101) | Going home by holding Heal | Slices 1 to 5 merged. 7 (your own bed) and 8 (*Latchkey*) on `merge/beds` | Slice 6, the screens, in Unity. [On paper](../sandbox/screens-going-home.md) they are done |
| [#75](https://github.com/edisonmalasan/project-lantern/issues/75) | Sand and rubble fall | Slices 1 to 3 merged: whole | Slice 4: falling bodies and their picture |
| [#67](https://github.com/edisonmalasan/project-lantern/issues/67) | The Bright and the Dim | Whole; the hour is saved and sent | See the Dim fall, more Mobs come, and a friend who joins sees the same hour |
| [#64](https://github.com/edisonmalasan/project-lantern/issues/64) | Every Biome a land of its own | Whole for today's five lands | A World to play with the Meadow, the City and two more lands with Mobs |
| [#61](https://github.com/edisonmalasan/project-lantern/issues/61) | What Host and Guest tell each other | Whole | The same over the real connection at 150 ms and 2% loss |

## Step 1: everything waits for Unity

**All rules of `#38` to `#60` that need no engine are merged.** `feat/unity-world` (`d1bc101b`, `Messages 66`, `rules` `52282850977` green) holds the shell for the first evening. **It has never been compiled in Unity,** and it is ten versions of the messages behind. The names `U1` to `U10` and `S1` to `S5` are explained in [unity-side.md](../sandbox/unity-side.md); the order of the first days is in [waiting-for-unity.md](waiting-for-unity.md).

Every row needs first: the shell compiles, its PlayMode tests pass, two copies play at 150 ms and 2% loss, and the real time is written down.

| # | Title | In the shell | Then still to prove or build |
|---|---|---|---|
| [#38](https://github.com/edisonmalasan/project-lantern/issues/38) | A World of Blocks you can run and dash in | Movement on Blocks (`S2`, `S3`) | Ten minutes of random running without a snag; under 2 ms for a changed Block; the old tests on flat ground |
| [#39](https://github.com/edisonmalasan/project-lantern/issues/39) | A friend joins late and never falls through | `S1` | Create `World.unity`; the friend stands within 5 s; a dash into ground that has not arrived waits |
| [#40](https://github.com/edisonmalasan/project-lantern/issues/40) | The thread holds Blocks | `S2` | Swing from stone, refused on rubble and silt; the friend sees the right Block; the old Tether tests |
| [#41](https://github.com/edisonmalasan/project-lantern/issues/41) | Dig and place Blocks together | `S4`, `S5` | Two dig and nothing doubles; both agree within 1 s; a person says digging feels instant |
| [#42](https://github.com/edisonmalasan/project-lantern/issues/42) | Leave the World and come back | `S1` | Every Block and character is back; a crash while saving; a damaged file |
| [#43](https://github.com/edisonmalasan/project-lantern/issues/43) | Dark below, lamps above | `S3` | Light through a new hole at once; warnings readable in full darkness; light fits in the same 2 ms |
| [#44](https://github.com/edisonmalasan/project-lantern/issues/44) | Dug Blocks drop, and you carry them | `S4`, without the Bag screen | **Build** the Bag screen. Ten minutes on a bad connection, nothing lost or doubled |
| [#45](https://github.com/edisonmalasan/project-lantern/issues/45), [#46](https://github.com/edisonmalasan/project-lantern/issues/46), [#47](https://github.com/edisonmalasan/project-lantern/issues/47) | Craft and store, a new World from a seed, falling and getting up | – | **Build** the screens for crafting, chests and a new World; falling and the revive in the World; a World made in under 20 s |
| [#48](https://github.com/edisonmalasan/project-lantern/issues/48) to [#56](https://github.com/edisonmalasan/project-lantern/issues/56), [#59](https://github.com/edisonmalasan/project-lantern/issues/59), [#60](https://github.com/edisonmalasan/project-lantern/issues/60) | Mobs, chambers, weapons, Old Hush, names, what stands in the World, the view behind it | – | **Build** their views |
| [#57](https://github.com/edisonmalasan/project-lantern/issues/57) | QA plays the first World with two copies | – | After all of the above |
| [#26](https://github.com/edisonmalasan/project-lantern/issues/26) | Two friends dig over a slow connection | Our own mover instead of colliders ([decision 77](../decisions.md)) | [The measurements](../sandbox/unity-side.md#6-measure-first-in-unity) |
| [#37](https://github.com/edisonmalasan/project-lantern/issues/37) | Step 1, the parent | – | `#38` to `#57` |

## Step 3: no issues yet

| Merged | On a branch | Next |
|---|---|---|
| `3H.1` three Accessory places; `3F.1`, `3F.3` Forge 3; `3C.1`, `3C.2` *Pin organ* and *Trip thread*; `3S.1`, `3S.2` slice 1 for four places; `3f.1` marked stone spreads | `3H.2` what the worn finds do: `feat/worn-finds`, a branch joined from two. `3a.1` slices 1 and 2, the plan of the Small World: `feat/small-plan`, waits for its count. `3a.2` slices 1 and 2, its ground: `feat/small-ground`, in work | `3a.1` slice 3 (the plan is saved), `3a.2` slices 3 to 8 ([ticket](https://github.com/edisonmalasan/project-lantern/blob/docs/ticket-small-ground/docs/sandbox/ticket-small-ground.md)). Then [the order of step 3](../sandbox/step-3.md#4-the-order-for-two-to-four-programmers) |

The commits of `3f.1` say `#86` by mistake.
