# The great places

Slice 6 of [the places](ticket-lands-places.md#the-slices), and the hall and tomb of [the lands recipe](ticket-lands-maker.md#landmarks-hall-and-tomb). Paper only: nothing was built or played. My numbers are guesses.

Drawings read as in [the side lands](ticket-side-drawings.md): highest row first, **row 0 is the top floor Block**, a player stands in rows 1 and 2. `tools/rules/side_drawings.py` checks them: a walker without the thread goes from each way in to the others and to every chest and back. New letter: `c` chest.

## The ice hall, 40 x 14

Shell of ice, 2 thick; inside 36 x 10. A door 3 high in each side wall, four ledges, the chest on the high ledge at one end, 2 pots, icicles 2 long, and something very large frozen in the back wall (picture).

```place name=hall w=40 low=-1 doors=0,1;39,1
IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII
IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII
II...I.....I...I........I...I.....I...II
II...I.....I...I........I...I.....I...II
II.................!!.................II
II.c..............!!!...............p.II
II--------........!!!!........--------II
II...............!!!!!................II
II...............!!!!!!...............II
........-------..!!!!!!..-------........
.................!!!!!!.................
............p...........................
IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII
IIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIIII
```

| | |
|---|---|
| **Replaces** | one Whitewood chamber of row 156. It has no kind, and its neighbours draw as if it had none |
| **Which slot** | one of the Whitewood's slots **with no way down and with a neighbour on both sides:** not the slot at the World's edge. At least one is always left |
| **The seed chooses** | the slot, the floor's standing row (156 to 165), its column (the margins leave 3 places), and whether it is mirrored |
| **Ways** | the side ways cut in through the doors, as into a chamber. A way down to row 120 may go through the floor, in the middle 4 columns (inside columns 16 to 19 of 36), which the drawing keeps clear |
| **Digging** | nothing is reserved: it is ice, and ice is dug. The maker itself lays no ore, rubble, bed, stream or niche in it |
| **Counts** | its chest is one of the 20 ordinary ones, its 2 pots are of the World's pots. Its ice counts for the Whitewood |

## The tomb, 24 x 10, and its burrow

**The burrow is the way past it:** a passage 40 wide and 3 high across the slot, at the floor's height, that the side ways join. The tomb stands over one side of it. From the burrow a stairwell of two Platforms leads up to the one door. So nobody has to dig, and the way through the land does not go through a grave.

```place name=tomb w=40 low=-1 doors=0,1;39,1
uuuuuuuuuuuuuuuuUUUUUUUUUUUUUUUUUUUUUUUU
uuuuuuuuuuuuuuuuUUUUUUUUUUUUUUUUUUUUUUUU
uuuuuuuuuuuuuuuuUU...!..!........!....UU
uuuuuuuuuuuuuuuuUU...!..!........!....UU
uuuuuuuuuuuuuuuuUU...!..!........!....UU
uuuuuuuuuuuu..........................UU
uuuuuuuuuuuu...............!!!!.......UU
uuuuuuuuuuuu........p.....UUUUUU..p.c.UU
uuuuuuuuuuuu----UUUUUUUUUUUUUUUUUUUUUUUU
uuuuuuuuuuuu....UUUUUUUUUUUUUUUUUUUUUUUU
uuuuuuuuuuuu....uuuuuuuuuuuuuuuuuuuuuuuu
............----........................
........................................
........................................
uuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu
uuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu
```

| | |
|---|---|
| **Replaces** | one Dunes chamber of row 156, with no kind, as above |
| **Which slot** | any of the Dunes' four **with no way down** |
| **The seed chooses** | the slot, the burrow's standing row (156 to 161), its column, and whether it is mirrored |
| **Ways** | the side ways join the burrow's two ends, the burrow being the chamber for them; a side with no neighbour is a dead end. A way down to row 120 goes through the burrow's floor in its middle 4 columns (18 to 21) |
| **Digging** | nothing is reserved. No sand in or round it, so nothing can fall shut |
| **Counts** | its chest is one of the 20, its 2 pots are of the World's pots. Cut sandstone counts for no land; it takes about 240 Blocks from a window that has thousands |

**Chests stay 20.** The hall's and the tomb's take the place of 2 in upper chambers.
