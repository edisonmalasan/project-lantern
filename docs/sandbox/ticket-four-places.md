# Four players in four places (3S.1 and 3S.2)

[The ticket](step-3.md#3-the-tickets), [#26](https://github.com/edisonmalasan/project-lantern/issues/26) and [#62](https://github.com/edisonmalasan/project-lantern/issues/62). 3S.1 and slice 1 of 3S.2 are built. **Slices 2 to 5 are a plan: no code yet.**

## 3S.1: what the Host does today

The tests are `WorldFourPlacesTests` (rules only): the Host's own player and three Guests, their 5 x 5 Chunks side by side, over lines with 150 ms there and back and 2% lost.

| | Today |
|---|---|
| Four players, each changes a Block in their own place | **Good.** Each Guest gets their own answer and their own Stone, and nothing of the three others |
| Leaving while a change is on its way (their own, or somebody else's) | **Good.** Back again, they have what the Host has |
| A change while the Chunks are still on their way to who came back | **Good.** It comes after its Chunk, or inside it |
| Walking away from a place they were in once | **Bad.** They hear of every change there for as long as they stay in the World |

Nothing here says anything about load.

## 3S.2: the plan

### The rule

A Chunk is **live** for a Guest while it is within 2 Chunks of theirs, as in `ChunkSender`. Only what is in a live Chunk is sent. Having been sent it once gives nothing. The Host's own player needs no line and hears everything, as now.

One question for the whole Host: `Guest.Has(chunk)`. Before slice 1 it meant "was ever sent"; now it means "is live".

### What goes to whom today

Line numbers are those of `merge/shop-counter` at `f12662e7`, in `Rules/WorldHost*.cs`.

**By the Chunk, live ones only since slice 1.**

| Message | What | Where |
|---|---|---|
| `Changed` | Blocks, their paint, shutters that are Blocks | `WorldHost.cs:1286` |
| `Objects` | Placed things, doors, chests | `WorldHost.cs:1269` |
| `Loose` | Things on the ground | `WorldHost.cs:1163` |

**By distance or by what they know already.** Mobs: `Mob`, `MobsMoved`, `MobGone` (`Mobs.cs:190, 217, 253`), told within 32 across and 20 up, taken back 4 further. With their Mob: `Rolled` (`Balls.cs:31`), `Noose` (`Camel.cs:316`). `Coin` (`Gulps.cs:153`) is told when near and never taken back, and `Bee` (`Gulps.cs:42, 66`) likewise while they know its Mob. `Personal` and `DoorReport` go to the one player. All these stay; coins and bees are taken back with their Chunk.

**To everybody, and becomes local** (there is no light message: light comes from Blocks, objects and `Lamps`).

| Message | Where |
|---|---|
| `Lamps` (planted lamps) | `Weapons.cs:491` |
| `Boxes`, `Tune`, `Punch` | `Weapons.cs:499, 220, 557, 562` |
| `Flames`, `FlameLeaps`, `BossFires` | `Weapons.cs:505`, `Burning.cs:126, 160` |
| `Uncles` (Little Uncle), `Jars` | `Uncles.cs:73`, `UnderGlass.cs:177` |
| `PorchLights`, `MothsFly` | `PorchLight.cs:140, 162` |
| `Helpers`, `Bells` | `Helpers.cs:110`, `Bells.cs:36` |
| `Ball`, `Ice`, `Roller` | `Balls.cs:54, 71, 79`, `Ice.cs:31, 44, 52`, `Roller.cs:35, 175, 192` |
| `Marks`, `Opened` | `Marks.cs:36`, `Weapons.cs:585` |
| `LetterTurned`, `ShotStopped` | `Postman.cs:76`, `PorchLight.cs:60`, `Life.cs:82` |
| `Used`, `BrokenOff`, `Turned` (another's weapon) | `Weapons.cs:107, 137, 169` |
| `LandedSoft`, `Shoved` | `Cushions.cs:22`, `Falling.cs:85` |
| `Resident` | `Residents.cs:42, 285, 346` |
| `Thread`, `Pulled`, `PullOver` | `Threads.cs:365, 228, 301` |

**To everybody, and goes to those who fight it or have its place live.** `Boss` (state and health, `Bosses.cs:361`), `BossAttack` (89), `BossPartGone` (166), `Snared` (186), `SnareOver` (196), `BossLost` (211), `BossAttackOver` (313), `BossParts` (`BossParts.cs:121`).

**Goes to whoever knows the Mob:** `MobHit` (148, `feat/gulp-gate`), as the Mob's other messages.

**Stays for everybody**, for it is about the players and not about a place: `Life` and `LifeGone` (`Life.cs:279, 263`), `Face` (`Faces.cs:27`), `Worn` (`Worn.cs:48`), `StartsAgain` and `Moved` (`Falling.cs:55, 225`). The clock and Events have no message yet; when they get one it is for everybody.

**With 3C.2:** `Trap` (`WorldHost.Traps.cs`, `TellTraps`) goes to everybody there, and becomes local by the Chunk of its thread or organ.

### How a Guest forgets

One new message from the Host, **`Left`**: these Chunks are no longer yours. The Host says it, not the Guest's own reckoning: the line keeps its order, so whatever the Host sends afterwards comes after it, and the two can never disagree about what is kept up to date.

On hearing it the Guest's `ArrivedChunks` forgets those Chunks, so they are unknown ground again (held still in it, nothing dug or placed there), and their objects go. Everything else is taken back with the messages that exist: the Host sends the "gone" form of each loose thing, ball, strip of ice, roller, coin, mark and trap there. The lists (`Lamps`, `Boxes`, `Flames` and so on) are sent to each Guest with only what is live for them, so the next list replaces the old.

### What a returning Guest gets

The same as a fresh join at that place: the Chunks again, nearest first and as they are now, with their objects and loose things, then everything that stands in them, and the Mobs by distance. Nothing of what happened meanwhile, and no boss attack that had begun already. The `TellAll*` calls of joining (`WorldHost.cs:298` and `564`) become "tell what is in this Chunk".

### Slices

Each one leaves the game whole: a kind that is not filtered yet goes to everybody as now.

| # | Built | Tested by |
|---|---|---|
| 1 | `Left`, forgetting, and `IsLive` for Blocks, objects and loose things | The "Bad" test above turns round. Back equals a fresh joiner beside them. A change while away, a dig and a change on the way as a Chunk is left, waking at a far lamp, pacing on the edge |
| 2 | Everything that stands: lamps, boxes, flames, Little Uncles, jars, porch lights and moths, Helpers, bells, marks, balls, ice, rollers, coins, bees, traps | For each kind: far away hears nothing, walking in gets it, walking out is told it is gone, and it equals what a fresh joiner gets |
| 3 | What happens once: weapon pictures, punches, tunes, leaps, letters, shoves | Near hears it once, far hears nothing |
| 4 | Bosses, Residents, threads | Great-Uncle Gulp and Nobody Home: far hears nothing, walking into a fight gets it, a fighter keeps the health |
| 5 | The guard | Four places with everything running: all that reaches a far Guest is on the "stays for everybody" list. It fails when somebody adds a message to everybody |

The guard can begin in slice 1 with a longer list that shrinks in each slice.

### What it costs the Host

For each Guest, a set of up to about 30 Chunks. At each step one look at which Chunk they are in; only when that changes, at most 25 are compared and what entered is told. A change costs one look in each set, as now. The list messages are put together for each Guest and not once, only when their list changes, as `Helpers` is today. Far changes are no longer sent; on the other hand, walking one Chunk on sends up to 5 Chunks again, within the 32 KB a second that there is. **Not measured.**

Later, if measuring asks for it: keep `World.VersionOf` of each Chunk that was left, and answer an unchanged one with "as before" in place of the Chunk. It needs a second new message.

### Where it meets 3C.2 (`feat/trip-thread`)

| Place | What |
|---|---|
| `Messages.cs` | 3C.2 takes `Trap` 146, `CrossLine` 200 and version 50. `Left` is 147 and version 52 (51 is kept free for another branch) |
| `WorldHost.cs`, `JoinHere` and `LetIn` | Both add `TellAllTraps`. It becomes part of "tell what is in this Chunk" |
| `WorldHost.cs`, `Tick` | They add `StepTraps`. The live Chunks are worked out before the Chunks are sent, elsewhere in `Tick` |
| `WorldHost.Traps.cs` | `TellTraps` keeps one record of what **everybody** was told; it needs one for each Guest. `IsNearSomebody` can ask `IsLive`. `CrossLine` asks `guest.Has`, which then means live: that is right |
| `ChunkSender.cs` | They make `Around` internal. Slice 1 added `Leave` |

**Best order:** merge 3C.2, then build 3S.2 on it. Slice 1 alone could also run beside it: it touches few shared lines.

### Slice 1, built

- The Host's message `Left` (147, `Messages.Version` 52). `ChunkSender.Leave` says which Chunks, `ArrivedChunks.Forget` drops them.
- A Chunk is left only 8 Blocks further than it is sent, so pacing on an edge sends nothing.
- What lies loose in a left Chunk is taken back, and comes again with it.
- Always theirs, wherever they are: whatever happens to the player themselves, and what they owe or are owed (`Personal`).
- Tests: `WorldLiveChunksTests` and `InFourPlacesWhoHasLeftAPlaceHearsNothingOfItAnyLonger`. Planted mistakes: `tools/rules/breaks/live-chunks.toml`.

What it saves, counted by a test (a Guest 160 Blocks away who was there once; 20 Blocks, 5 lamps and 5 loose things change):

| To that Guest | Before | Now |
|---|---|---|
| Messages | 30 | 0 |
| Bytes | 575 | 0 |

The price is paid on coming back: 25 Chunks, 3,166 bytes in a World of plain stone. A built-up Base packs larger.

3B's map must not undo this: what a Guest has seen is kept as a picture, and never makes a Chunk live. Nor may the clock.
