**Old plan, from before the game became a sandbox** ([decision 15](decisions.md)). [design.md](design.md) wins wherever they differ. Good ideas here may be used again.

# The first area, small version: the rooms

Written 2026-12-23 by the Level Designer. Paper only: nothing is built until the friends' playtest says yes. The rules and numbers are the Game Designer's, in `first-area-rules.md`. All sizes are in units (a Lantern Spirit is 0.8 by 0.8). Capitalised words are in [GLOSSARY.md](../GLOSSARY.md). Nothing here has been tried in Unity.

It is the Lamp Streets, in plain shapes: 8 rooms, one enemy (the Trundler), Scrap, the bench, Lunge and the Reel. Nothing is saved.

## 1. How it fits together

```
                 [8 Shaft]
                     |  (straight up, needs the Reel)
[1 Wake]-[2 Long Step]-[3 Base]-[4 Scrap Yard]-[5 Hook Hall]-[6 Checkpoint]  . doorway .  [7 The Bell]
 x 0-25     25-62        62-87       87-137          137-187         187-212                 285.5-314.5
```

- **Coordinates:** x goes right, y goes up, and the top of the main floor is **y = 0**. A player standing on it has their middle at y 0.4.
- **One scene, one strip.** Rooms 1 to 6 and 8 are one piece of ground. Room 7 is `BossArena.prefab`, unchanged, set far to the right with its middle at x 300.
- **Where to put it in the scene:** every point here, moved by x −12 and y −1. Today's two start places then drop players into Wake, so the network prefab and its tests stay as they are. The arena moves with it.
- **Camera:** one `RoomBounds` for the whole strip, from (−1, −8) to (213, 26), and the arena keeps its own. One per room would make the camera jump half a screen or more at every edge. The room edges above are still needed by the rules (which room a Trundler and a player are in).
- **Ground layer:** every solid box below. Lamps, bench, piles, doorway, hooks and the Trundler are not solid.
- **Hook numbers:** 11 and 12 over the pit, 13 and 14 for the Reel hooks. The arena already uses 1, 2 and 3.

### All solid boxes

x and y are the bottom left corner. The arena's own boxes are not listed.

| Thing | x | y | Wide | High |
|---|---|---|---|---|
| End wall left | -1 | -8 | 1 | 24 |
| Floor A | 0 | -8 | 20 | 8 |
| Floor B | 24 | -8 | 16 | 8 |
| Floor C | 48 | -8 | 115 | 8 |
| Floor D | 179 | -8 | 33 | 8 |
| End wall right | 212 | -8 | 1 | 24 |
| Wake block | 16 | 0 | 3 | 3 |
| Yard scrap wall (breakable) | 111 | 0 | 1 | 20 |
| Hall ledge | 139 | 2.5 | 4 | 0.5 |
| Shaft ledge 1 | 81 | 6.5 | 6 | 0.5 |
| Shaft ledge 2 | 72 | 13.5 | 7 | 0.5 |

### Falling

Each pit has its own `FallReturn`: a trigger 2 high with its **top at y −6**.

| Pit | Trigger: x, y, wide, high | Return places (x, y) |
|---|---|---|
| Wake, x 20 to 24 | 20, −8, 4, 2 | (19, 0.4) and (25, 0.4) |
| Long Step, x 40 to 48 | 40, −8, 8, 2 | (39, 0.4) and (49, 0.4) |
| Hook Hall, x 163 to 179 | 163, −8, 16, 2 | (162, 0.4) and (180, 0.4) |

**The known small fault** (on a friend's screen, an instant move under 5 units looks like a dash): **no FallReturn here does it**, because every return is at least 6 units up. It would happen with a shallower pit, so keep every trigger's top 6 below its floor. A Ghost who stands up at a lamp is handled by the rules: it goes out and lights again there, never drawn moving.

### What was checked, and how

I copied the movement and swing code into a small script and let it try every timing. It finds the best possible play, so a person will do worse.

| Move | Allows | These rooms ask at most |
|---|---|---|
| Jump up | 3.5 | 3 |
| Run and jump across | 7.3 | 4 |
| Jump and dash across | 11.7 | 8 (a plain jump cannot). Dash can be pressed in a window of about 0.4 s |
| Tether (reach 6) | The 16 pit, crossed in both directions, with dash or without | 16, two hooks |
| Reel (reach 6) | A hook 7.1 above your middle, from a jump | 7.1 |

The Reel was checked by distances only, since it has no code yet.

## 2. The rooms

In the side views, one column is 1 unit across and one row is 1 unit up. `#` floor or wall, `=` block, ledge or scrap wall, `~` FallReturn, `P` start, `S` Scrap pile, `L` lamp, `B` bench, `T` Trundler, `o` hook, `@` Reel hook, `s` shutter and end lamp, `D` doorway. The row shows the unit above the number.

### 1 Wake (x 0 to 25, 25 × 14)

**Purpose:** a safe place to learn to run and jump.

```
  7 |
  6 |
  5 |
  4 |
  3 |
  2 |                ===
  1 |                ===
  0 |          P   P ===
 -1 |####################    #
 -2 |####################    #
 -3 |####################    #
 -4 |####################    #
 -5 |####################    #
 -6 |####################    #
 -7 |####################~~~~#
     0         10        20
```

- **Boxes:** floor to x 20 and from 24, a block at x 16 to 19 that is 3 high, a wall at the left end.
- **In:** the start, x 10 and 14. **Out:** right.
- **Asks:** a full jump up 3 (of 3.5), then across 4 (of 7.3).
- **Alone / two:** the same. A friend who is stuck can be pulled up onto the block.
- **Can be skipped:** nothing.

### 2 Long Step (x 25 to 62, 37 × 14)

**Purpose:** the first dash.

```
  7 |
  6 |
  5 |
  4 |
  3 |
  2 |
  1 |
  0 |                              S
 -1 |###############        ##############
 -2 |###############        ##############
 -3 |###############        ##############
 -4 |###############        ##############
 -5 |###############        ##############
 -6 |###############        ##############
 -7 |###############~~~~~~~~##############
     25        35        45        55
```

- **Boxes:** floor with an 8 pit at x 40 to 48. Scrap pile 1 at x 55.
- **In:** left. **Out:** right.
- **Asks:** jump, then dash, across 8. A plain jump reaches 7.3, so it always falls short.
- **Alone:** jump and dash. **Two:** the one across can tap the other once they have jumped to within 6.
- **Can be skipped:** the pile. Nothing else.

### 3 Base (x 62 to 87, 25 × 14)

**Purpose:** home. Craft here, and see the way up long before you can take it.

```
  9 |
  8 |
  7 |                  @
  6 |                   ======
  5 |
  4 |
  3 |
  2 |
  1 |
  0 |    L      B
 -1 |#########################
 -2 |#########################
 -3 |#########################
 -4 |#########################
 -5 |#########################
 -6 |#########################
 -7 |#########################
     62        72        82
```

- **Things:** a lamp at x 66, the bench at x 73, Reel hook A at (80, 7.5) with its ledge above. No Trundler.
- **After a restart:** one player on each side of the lamp, at x 65 and 67.
- **In and out:** left and right. **Up:** to the Shaft.
- **Asks:** nothing. The Reel hook and ledge are in view from the floor, and dark.
- **Alone / two:** the same. Both can use the bench at once.
- **Can be skipped:** the bench, the first time. The lamp lights as you walk past.

### 4 Scrap Yard (x 87 to 137, 50 × 14)

**Purpose:** the first fight, and the first thing to cut down.

```
  7 |                        =
  6 |                        =
  5 |                        =
  4 |                        =
  3 |                        =
  2 |                        =
  1 |                        =
  0 |     S         T        =               T      S
 -1 |##################################################
 -2 |##################################################
 -3 |##################################################
 -4 |##################################################
 -5 |##################################################
 -6 |##################################################
 -7 |##################################################
     87        97        107       117       127
```

- **Boxes:** flat floor. The scrap wall at x 111 to 112, 20 high (3 hits, then gone).
- **Things:** pile 2 at x 92, Trundler 1 at x 102, Trundler 2 at x 127, pile 3 at x 134.
- **In:** left. **Out:** right, through the wall.
- **Trundlers:** floors of 24 and 25 (at least 14 asked). Each is 15 from where you come in (at least 9). The wall stops them seeing the same spot.
- **Alone:** jump over, hit while it is tired. **Two:** it rushes one and the other hits it.
- **Can be skipped:** both Trundlers, by jumping over them. The wall cannot.

### 5 Hook Hall (x 137 to 187, 50 × 14)

**Purpose:** swinging.

```
  7 |
  6 |
  5 |                             o       o
  4 |
  3 |   S
  2 |  ====
  1 |
  0 |            T
 -1 |##########################                ########
 -2 |##########################                ########
 -3 |##########################                ########
 -4 |##########################                ########
 -5 |##########################                ########
 -6 |##########################                ########
 -7 |##########################~~~~~~~~~~~~~~~~########
     137       147       157       167       177
```

- **Boxes:** floor to x 163, a 16 pit, floor from 179. A ledge 3 up at x 139 to 143.
- **Things:** pile 4 on the ledge, Trundler 3 at x 149, hooks at (166.5, 5) and (174, 5). The hooks sit as in today's test room, which has an automated test.
- **In:** left. **Out:** right. The way back is used after the Bell.
- **Trundler:** floor of 26. It starts 12 from where you come in. It never goes more than 11 from its place, so its furthest rush ends at x 160, 3 short of the pit.
- **Alone:** hold, swing, let go, and catch the second hook. **Two:** the same. A friend cannot be pulled from the near side (16 is more than 6), only once they have flown to within 6.
- **Can be skipped:** the pile and the Trundler. A skilled player can cross with one hook, which is fine.

### 6 Checkpoint (x 187 to 212, 25 × 14)

**Purpose:** a breath, and the way in to the Bell.

```
  7 |
  6 |
  5 |
  4 |
  3 |
  2 |
  1 |
  0 |       L         D
 -1 |#########################
 -2 |#########################
 -3 |#########################
 -4 |#########################
 -5 |#########################
 -6 |#########################
 -7 |#########################
     187       197       207
```

- **Boxes:** flat floor, a wall at the right end.
- **Things:** a lamp at x 194 and the doorway at x 204 (press Up).
- **After a restart:** one player on each side of the lamp, at x 193 and 195.
- **In and out:** left. The doorway goes to room 7.
- **Asks:** nothing. No Trundler.
- **Alone / two:** the same. When the Clapper is first hit, anybody elsewhere is moved in.
- **Can be skipped:** nothing.

### 7 The Bell (x 285.5 to 314.5)

**Purpose:** the boss. It is the built arena, not changed, so no side view here.

- **Arrive:** on the floor at x 289 and 291 (the arena's −11 and −9).
- **Way out:** the same doorway, a separate thing placed at x 287.5, shut during the fight. Every move through it is far more than 5.
- **Alone / two:** as the fight is today, except that the Bell waits for the Clapper after a loss.
- **Can be skipped:** nothing. The Reel comes from here.

### 8 Shaft (above the Base, x 62 to 87, up to y 16)

**Purpose:** use the Reel, and finish.

```
 16 |
 15 |
 14 |            s     @
 13 |          =======
 12 |
 11 |
 10 |
  9 |
  8 |
  7 |                  @
  6 |                   ======
  5 |
  4 |
  3 |
  2 |
  1 |
  0 |    L      B
 -1 |#########################
 -2 |#########################
 -3 |#########################
 -4 |#########################
 -5 |#########################
 -6 |#########################
 -7 |#########################
     62        72        82
```

| Thing | Where |
|---|---|
| Reel hook A (13) | (80, 7.5) |
| Ledge 1 | x 81 to 87, top at y 7 |
| Reel hook B (14) | (80, 14.5) |
| Ledge 2 | x 72 to 79, top at y 14 |
| End lamp, in a shutter | x 74, on ledge 2. The shutter is a cover 2 wide and 3 high; the lamp cannot be hit while it is shut |

- **Asks:** at each hook, jump and then Reel. Standing, the hook is 7.1 from your middle, and the Reel reaches 6. From a jump it is 3.6.
- **Fits the Reel's rules:** each ledge is 0.5 under its hook and 1 to the side. Nothing is in the lane, and there is more than 2.5 free above.
- **The lock does not rely on height.** The end lamp is inside a shutter that opens only when somebody Reels to hook B, and a Reel hook is dark without the Reel. Friends who climb up some other way find it shut.
- **Alone:** Reel twice, hit the lamp. **Two:** each makes their own Reel. A friend without it can be pulled up from a jump.
- **Can be skipped:** nothing. No Trundler: the lamp room below stays safe.

## 3. The whole walk

1. Wake, Long Step (3 Scrap), Base (see the hook, the ledge and the bench).
2. Scrap Yard. With piles 1 to 3 you have 9, or 11 after both Trundlers.
3. Back to the Base, craft Lunge (6), and go out again. The Trundlers are back after 5 seconds, if nobody is within 14 of their place.
4. Hook Hall, Checkpoint, the Bell.
5. Walk back: Hook Hall pit the other way, Scrap Yard, Base. Craft the Reel, climb, light the lamp.

The walk back is about 135 units, about 15 seconds of running without fights.

## 4. For the Lead Programmer

- A new scene for the area. The current game scene and its tests stay as they are.
- Room edges (section 1) are not camera edges. A Ghost stays inside its room by these edges, not by `RoomBounds`, and no higher than y 8. The Base and the Shaft count as one room for the rules.
- New things: lamp, bench, pile, breakable wall, doorway, shutter, Reel hook, Trundler.
- `FightDirector`'s restart must put players at the last lamp.
