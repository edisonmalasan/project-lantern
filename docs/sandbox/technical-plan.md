# How the World of Blocks is built

Ticket [#21](https://github.com/edisonmalasan/project-lantern/issues/21), map #17. Written 2026-12-23 by the Lead Programmer (AI). **Nothing here is built.** Each number says where it comes from: **known** (our own code or documentation), **worked out** (a sum), or **guess**. The guesses are tested by [#26](https://github.com/edisonmalasan/project-lantern/issues/26), which comes before any real code.

## In short

- **The Host owns every Block.** Your own PC shows your dig at once and corrects it if the Host says no.
- **The World is plain numbers in memory.** Unity gets colliders and pictures only for the parts near players.
- **Storing and sending the World is not the danger.** The dangers are colliders at dash speed, many liquids at once, and 8 GB of memory while we develop.
- **Most of today's game stays.** Movement, blade, Tether, Ghosts, sound and menus are the foundation. Four places must change first (section 7).

## 1. The World in memory

One Block is 1 unit ([the World](world.md)). A cell takes **6 bytes**: Block 2, back wall 2, shape and small marks 1, liquid kind and level 1. Cells are grouped in **chunks of 32 × 32**, a little wider than the screen (25 × 14).

| World | Cells | Memory | Chunks |
|---|---|---|---|
| First step, 400 × 120 | 48,000 | 0.3 MB | 52 |
| Small, 2000 × 600 | 1.2 million | 7 MB | 1,197 |
| Medium, 3500 × 900 | 3.15 million | 19 MB | 3,190 |
| Large, 5000 × 1200 | 6 million | 36 MB | 5,966 |

(Worked out.) Things that hold more than a number (chests, doors, signs, machines) are a separate list, found by their cell. Each kind of Block has a fixed number that is never used again for another kind, so old Worlds keep loading.

## 2. Solid ground and pictures

- **Only near players.** About 5 × 5 chunks round each player exist in Unity. The Host needs them round **every** player, because it moves the Mobs: at most 100 chunks for four players, far fewer when they stay together.
- **Colliders:** solid cells are joined into large boxes, one [CustomCollider2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/customcollider2d/setcustomshapes) for each chunk, on the `Ground` layer. Unity's documentation says it reuses shapes that have not changed. The other choice, Unity's [Tilemap Collider](https://docs.unity.com/en-us/engine/6000.6/manual/unity2d/tilemaps/tilemap-collider-2d/reference), is less work for us but gives less control. #26 measures both.
- **Pictures:** one Unity Tilemap for each chunk, plus one for back walls. Edges and corners are chosen from the neighbours, never saved or sent.
- **Slopes:** `LanternMovement` treats any slope steeper than 30 degrees as a wall, so a slope of one Block up for one across would stop you today (known). Slopes come after the first step, and the movement code needs a real change for them.

## 3. Digging and placing online

1. You swing. **Your PC removes the Block at once**, with dust and sound.
2. It asks the Host: which cell, which tool, request number.
3. The Host checks: in reach, tool strong enough, not too fast, cell not already changed, not a protected frame, nobody standing where a Block goes.
4. **Yes:** the Host tells everyone near. **No:** it sends you the true cell, and yours comes back.
5. **The dropped item exists only after the Host's yes.** So nothing can be copied by lag.

| Question | Answer |
|---|---|
| Two friends dig the same Block | The first to reach the Host gets it |
| You stand on a Block that the Host refuses | You fall. It should be rare; #26 counts how often |
| A Block appears where you stand | You are pushed to the nearest space, on your own PC |
| Loose ground falls, evil spreads, a Slam breaks floor | Only the Host decides. Others see the changed cells |
| Doors | Open at once on your PC, like digging |
| Bag, chests, crafting | The Host decides each one in a single step. An item shows as "moving" until then and never leaves its place |

**How much is sent.** Four players digging fast change about 36 cells a second: under 1 KB a second (worked out). Each change is sent as it happens and never held back, so that none overtakes its Chunk (#39); FishNet packs what goes out in the same tick.

## 4. Joining and moving about

- A joining Guest gets the list of things near them, then the nearest chunks first. Further chunks follow as they move.
- **A trial on a made-up cave:** a chunk packed to about 200 bytes, 271 at most, from 6,144. A built-up Base will be larger, so I plan with 1,500 (guess).
- So the first area is 5 to 40 KB, and the whole first World 10 to 80 KB.
- Chunks are sent **at most 32 KB a second** for each Guest. FishNet's reliable messages arrive in order (known), so one big lump would hold up the news of a fight behind it.
- A chunk and its later changes travel the same way and in order, so a change can never arrive before its chunk.
- **The ground may not have arrived yet:** you are held still at the edge until it has. You never fall through.

## 5. Light, liquids and other living things

**Light is never sent.** Each PC works it out from the Blocks and lamps it knows, for the screen and a border of 16 cells (about 2,600 cells), and lays it over the picture as one small, soft image. The Host uses the same sum to know where it is dark enough for Mobs. A few real Unity lights stay for players and big moments.

**Liquids:** I accept the proposal in [liquids](liquids.md), with three changes:

1. The worst case it allows, 500 cells ten times a second, is about 15 KB a second for **each** Guest (worked out). Too much for a home upload with three Guests. So the Host still flows ten times a second but tells Guests **five** times, only for what is near them, at most 8 KB a second each. A flood then looks slower far away, and ends up the same.
2. **The Host counts air**, because half a second does not matter in 24. **Your own PC notices a burn** and tells the Host, as with attacks today.
3. The sea mark for the great draining is the best idea in it. It costs almost nothing.

**Shots** are sent once, and each PC draws the flight. **Hits** on Mobs and bosses are bundled ten times a second. **Mobs** follow the Host; only those near a player are awake.

**Stopping the World when alone** is possible and wanted, but only when no one is connected. It must let go at once when a friend joins.

### Four players in four places

Four friends far apart cost the Host four times as much: about 28 awake Mobs, four lots of liquid and 100 chunks of colliders. **I do not promise this yet.** #26 has only two players, so I add one row to it: the Host carries 100 chunks and 28 plain walking boxes, without friends. The limit of 500 awake liquid cells is for the whole World, not for each player, so a flood in four places runs slower.

### What the sheet on modes and friends asks

| Asked | Answer |
|---|---|
| Who decides a hit in a duel | As the sheet says: the one who was hit. Today's boss attacks already work that way |
| Last lamp, and the bundle you drop | In the **character's** file, with the World's own number, because the bundle must come home from any World |
| Put the arena back as it was when a boss fight began | Cheap: a frame is a few chunks. The Host copies them at the start and sends the difference back. The copy lives in memory only: after a crash, the World is the one last saved |
| A Ghost floats through ground | Easy: it ignores `Ground` but not frames, so frames need their own layer |
| The Long Thread to a far friend | The same waiting as joining: you arrive when the ground has |
| The Host's room check for Residents | Only when a Block near that room changes, at most 400 cells |

## 6. Saving

This extends the [saving plan](../plan-saves.md) and keeps its safe way of swapping files.

- `world.json` keeps progress. **A second file, `blocks.bin`,** holds all chunks, packed.
- We save **the whole World, not only the changes to the seed**. If we improve the World maker later, old Worlds must not change.
- Size: from under 1 MB (Small, from the trial) to perhaps 10 MB (Large, built up; guess).
- When: at the moments in the saving plan, and every 5 minutes outside a fight. The Host copies the numbers, then packs and writes them beside the game, so it does not stutter.
- Both files carry the same save number. If they do not match, the game takes the last pair that does.
- **Changes the saving plan:** World files are megabytes now, so a chosen friend gets a new copy at the end of a session, not after every save.

## 7. What stays, changes and goes

| Today | What happens |
|---|---|
| Movement, blade, health, Ghosts, sound, menus, figures, lobby | **Stay** |
| The Tether | **Changes.** A hook is found by a number today. A Block needs to be found by its cell, on the Host and the friend's PC too. If it is dug away, the thread lets go |
| Movement's check for walls | **Changes.** It looks at 8 hits at most and expects simple boxes. Must be proven against joined colliders |
| `RoomBounds`, camera | **Changes.** The World's edge takes the room's place |
| The Bell | **Mostly stays.** Its arena becomes a frame set into the World. New: a Slam breaks placed Blocks |
| `FallReturn`, `TestRoom` | **Go** from the game, stay for tests |
| The network tests | **Change first.** They run a Host and a Guest in one program, sharing one physics space. Two Worlds would lie on top of each other there, and each player would bump into both. Each side needs its own [physics scene](https://docs.unity3d.com/ScriptReference/SceneManagement.LocalPhysicsMode.html). Physics is asked in only four places in our code (known), so this is a small change if done now |

The last row matters most. Without it, none of our online tests can check digging.

## 8. Limits

| Thing | Limit |
|---|---|
| Time to change a chunk (collider, picture, light) | 2 ms on this PC |
| Sent to one Guest, normal play | 10 KB a second; 40 while the ground loads |
| Host's upload with three Guests | 120 KB a second at worst |
| Memory of one running game | 1 GB. An empty start screen took 0.55 GB today (known, development build) |
| Making a Small World | 20 seconds |

**8 GB is enough to play, and tight to develop.** Making today's build left 58 MB free at the lowest moment (known). A second Editor will never fit. Large Worlds are tested in a built game, not in the Editor.

## 9. What #26 must measure

Throwaway code, plain shapes, 400 × 120, two players, 150 ms round trip, 2% of messages lost.

| Question | Good if |
|---|---|
| Do you catch on joined ground, or pass through it, when running, dashing at 22 a second and swinging? | Never in 10 minutes of random moves |
| How long does one dug Block take? | Under 2 ms, and no frame over 16 ms because of it |
| Do both screens agree? | Every cell the same 1 second after the last dig |
| How often is a dig taken back? | Under 1 in 100 with two players side by side |
| Does digging **feel** instant? | A person says so. No test can |
| Joining late | Standing in the right World within 5 seconds |
| Save, close, load | Every cell the same |
| Does the thread hold a Block, and let go when a friend digs it? | On both screens |
| The Host alone, with 100 chunks and 28 walking boxes | Under 16 ms for a frame |

**If the first row fails** with both kinds of collider, movement asks the numbers directly instead of Unity's physics. That is more work, but it always works.

## 10. Order of work

1. #26, the trial. Its code is thrown away.
2. The tests' two physics scenes, and the Tether on cells.
3. The World in memory, chunks, digging and placing online, saving: together, never one player first.
4. The World maker for 400 × 120, light, the Belfry.
5. Items, bag and chests.
6. Mobs that walk on changing ground. **A Helper finding its way over dug ground is the hardest single thing in the first step.** I would build the Walking Kettle last of its eight weapons.
7. Liquids, after the first step.

**For the Producer to decide:** whether the Host deciding every Block becomes a decision record of its own (0002 is taken by [the rules without Unity](../adr/0002-rules-without-the-engine.md)). I recommend yes, once #26 has passed.
