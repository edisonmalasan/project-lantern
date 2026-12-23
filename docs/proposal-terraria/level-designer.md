# The Level Designer's answer

2026-12-23. On paper only. Sizes are in units (a player is 0.8). Times are guesses. Terraria from memory.

## Can a computer make our world?

Our rooms need exact things: an 8 pit that a jump (7.3) cannot cross but a dash can, hooks within 6 in clear view, a Reel ledge at most 0.5 above its hook.

| Way of making it | Can it promise "every required path can be finished alone"? |
|---|---|
| By hand | Yes, by testing each room |
| Handmade room pieces, shuffled, joined at matching doors | Yes, if every piece and join is tested. It needs several times as many pieces |
| Block by block | Not reliably. It needs a checker that tries every move and proves no lock can be walked round. |

Digging ends the promise wherever it reaches:

- **Locks:** stone all round, never diggable ground.
- **Pits:** a `FallReturn` sits under the floor, and its return place could be dug away. No pits where digging is allowed.
- **Boss arenas:** never diggable.

## The six groups, for rooms

| Group | Gain | Cost or break |
|---|---|---|
| 1 World | Surprise | 1.1 to 1.3 break gaps and locks |
| 2 Building | A home of your own | 2.1 lets players climb past anything |
| 3 Mining, crafting | A reason to search | 3.1, 3.2 make the pickaxe the key |
| 4 Gear | Reasons to return | 4.4 double jumps and wings skip gaps |
| 5 Events, exploring | More use for each room | Events need wide rooms; wiring needs building |
| 6 Multiplayer | Planned already | Changed blocks must be sent |

## What fits the handmade Districts

| # | Verdict | Where and how |
|---|---|---|
| 1.1 to 1.3 | Only in C or D | C: the pit only; no placing or shaping |
| 1.4 layers | **Fits now** | Height is depth: Silt Streets below, Lamp Streets, then the Tower |
| 1.7 biomes | Fits now | Six Districts, plus one-screen pocket rooms inside them |
| 1.9 weather, hazards | Fits later, in part | Gusts on the Roofs, falling weights in the Wheelhouse. No day: the clock is stopped |
| 5.1 events | Fits later | Lamps Out in finished, wide rooms such as the Scrap Yard |
| 5.2 loot | **Fits now** | Hidden alcoves in every District, best behind a later ability |
| 5.3 machines | Levers and plates fit now; player wiring only in D | Wheelhouse wheels, Heartworks ticks, two-player plates |

## One room of option C

```
 0   |DOOR===            stone            |
 -1  |                                 o  |  o  hook in stone
     |sssssssssssssssssssssssssssssssss s |  s  silt, can be cut
 -6  |sssssssssss C sssssssssssssssssss o |  C  chest
     |sssss####ssssssssssssssssssssssssss |  #  stone shelf
 -11 |sssssssssssssssssss K ssssssssssso |  K  keepsake
     |sssssssssssssssssssssssssssssssssss |
 -16 |________L_______ stone ____________|  L  lost lamp
```

- **Size:** 25 wide, 16 deep. Hooks up the right wall, 5 apart (untried).
- **Found:** a chest, a keepsake, a lamp.
- **Two friends:** one digs; the other waits on a shelf, to swing from or to tap and pull the digger up (within 6, clear line).
- **Alone:** cut steps no more than 3 high, or follow the wall hooks. **Holding Heal for 2 seconds returns you to the door**, because silt laid out by a computer can always trap somebody.

**What is wrong with C:**

- Our best thing, moving precisely, hardly happens in soft ground.
- Finds that matter make the pit required. Finds that do not may mean one visit.
- It replaces the Silt Streets' rule, where Skim carries you over silt. Skim then loses its use in area 1.
- The lost lamp must count for nothing, or "nothing required inside" is false.
- Falling silt is hard online. Leave it out at first.

## Options

| Option | Largest risk | Smallest try |
|---|---|---|
| B | Many small extras delay the fights | Three hidden alcoves in the full first area. Do players leave the path? |
| C | A second, weaker game | The room above, plain shapes, one chest, two players, slow connection. About 1 to 3 weeks (guess). Do they go back unasked? |
| D | Gaps, locks and arenas stop working | A generator for one floor with three pits, and a check that fails bad ones |

## Recommendation

**B after the playtest, then try C's one room before area 2.** Put it behind its own door, beside the Silt Streets rather than instead of them. If friends return to it unasked, give it a District's worth of work (about 1 to 3 months, guess).

**Strongest argument against:** the user asked for a world you can dig. One plain room may fail only because it is small, and we would wrongly conclude that digging does not work here.
