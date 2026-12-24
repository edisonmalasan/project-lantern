# Project Lantern: the boss rooms, compared with the attacks

Made on 2026-12-24 by the Level Designer (AI). It compares every boss room with the [attacks in numbers](bosses-and-their-weapons.md#11-the-attacks-of-steps-5-to-8-in-numbers) (sections 10 and 11) and the [24 pairs](filling-gaps.md#the-24-pairs-with-their-times). **Calculated on paper, none of it played.** Where this sheet and [boss places](events-and-places.md#3-boss-places) differ about what stands inside a room, this sheet wins.

`python tools/rooms_check.py` checks what can be calculated: things inside the room, no hook in a wall, sketches that match their tables, and, where the answer is to hang, a hook at most 10 Blocks from every floor place and reached in time. `python tools/rooms_check_test.py` shows that broken rooms are caught.

## How to read a room

- **Columns** count from the inside's left edge, **rows** from the floor, both from 0. Row 0 is the first row of air. A platform in row 2 has its top 3 above the floor.
- **Hook** is a fixed hook. **Platform** can be jumped through from below. **Solid** cannot. **Prop** belongs to the boss and can move.
- In a sketch: `o` hook, `-` platform, `=` solid, `c` prop, `.` air.

## What holds in every room

- **A hook in row 5 is 5.5 above the floor.** A thread of 6 reaches it from the floor up to 3 Blocks to the side, and from a jump nearly 6.
- **"Hang 3 or more above the floor" needs the Reel.** A thread keeps the length it had when it caught. Tap the hook (the Reel flies you to it), then hold: the thread is 1.5 long and your feet are about 3.6 up. Without the Reel you hang that high only if you caught the hook from almost straight below it. Only Nobody Home and Old Hush are fought without the Reel, and neither needs the height.
- **Time to hang** is calculated as: run at 9 until the hook is in reach of a jump, 0.36 s up, 0.33 s of flight with the Reel.

## The rooms

### Old Hush

**Inside:** 28 × 13 · **Hang:** yes, in 1.9 s, without the Reel

**Ticket #50, step 1. In the World:** the inside's left edge is `a = bx+2`, its floor row is y 81 ([first World maker](first-world-maker.md), "The Belfry"). So a hook at column 5, row 5 is at (`a+5`, 86).

**Changed:** the two side hooks come down one row, from y 87 to y 86. At 87 they hung 6.5 above the floor, against the rule of 5 or 6, and could not be caught at all from the floor. The maker's `BelfryDrawing` needs the same one change.

**Doors:** both side walls stay open in rows 0 to 2. **The Bell** hangs in the middle, its lower edge 5 up, and slides along to where it strikes. It is not a Block.

| Attack or pair | What the room has to give | Does it? |
|---|---|---|
| Slam (warns 0.7 s) | Somewhere to run from under it, and room to jump its wave (0.5 high) | Yes. 28 wide; you run 6 Blocks in the warning |
| Sweep (0.6 s) | Nothing: you dash through it | Yes. It reaches 3.15 up, so a platform (top 3) does not save you, as today |
| Toll (0.9 s) | Room to meet each ring in its gap | Yes. Every inside place is within 16 of the middle; the rings go 18 |
| Snare (1.0 s) | A friend within a thread's reach, or within a blade's | Yes. Open floor |
| Very Hard: Slam and Toll | On a hook before the rings, 1.9 s | Yes: from any floor place in 0.6 s at most. Whether a swinging player stays in a gap of 45° must be tried by hand |
| Hardest: Gust, borrowed | Loose crates, 2 high, to jump or stand on | Yes: two, at columns 9–10 and 17–18. Only in Hardest |
| Clapper, weak point | A jump and an up swing; a hook within 6 of the stuck Bell | Yes, built today |

| Thing | Columns | Rows |
|---|---|---|
| Hook | 5 | 5 |
| Hook | 13 | 5 |
| Hook | 22 | 5 |
| Platform | 4–7 | 2 |
| Platform | 20–23 | 2 |
| Prop | 9–10 | 0–1 |
| Prop | 17–18 | 0–1 |

```room
............................
............................
............................
............................
............................
............................
............................
.....o.......o........o.....
............................
............................
....----............----....
.........cc......cc.........
.........cc......cc.........
```
