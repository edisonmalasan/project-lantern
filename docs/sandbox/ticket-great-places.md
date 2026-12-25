# The great places

Slice 6 of [the places](ticket-lands-places.md#the-slices), and the hall and tomb of [the lands recipe](ticket-lands-maker.md#landmarks-hall-and-tomb). All five are built (#73, `GreatPlace` and check C67), and nobody has played them. The numbers are guesses.

Drawings read as in [the side lands](ticket-side-drawings.md): highest row first, **row 0 is the top floor Block**, a player stands in rows 1 and 2. `tools/rules/side_drawings.py` checks them: a walker without the thread goes from each way in to the others and to every chest and back. It also goes to every lamp stand. New letters: `c` chest, `v` brass ore. **The ways in an example** (the ladder in the mine and in the cave, the shaft of the lode, the cave's two landings) are not part of the drawing: each World has its own. `--code` leaves them out.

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

**Beds of silt stay at least 16.** The deep places leave six chambers less for them, so where fewer than 16 chambers have room, one has two.

**Chests stay 20.** The hall's and the tomb's take the place of 2 in upper chambers.

## The Mother Lode's room

36 x 20 of ordinary stone and cave, in a frame 2 thick: **40 x 24, rows 8 to 31 exactly.** The floor's top Block (row 0 in the drawing) is row 14. The floor is 5 thick, the walls 8, the cave 20 x 9. The pillar in the middle has a hole 2 high at its foot, so both halves can be walked to. A shaft with Platforms is the one door.

```place name=lode w=40 low=-6 doors=13,18 goals=11,1;28,1
############....########################
EEEEEEEEEEEE----EEEEEEEEEEEEEEEEEEEEEEEE
EEEEEEEEEEEE....EEEEEEEEEEEEEEEEEEEEEEEE
EE##########----######################EE
EE##########....######################EE
EE##########....######################EE
EE##########----######################EE
EE##########....#########v############EE
EE##########....#vv####vv#############EE
EE#######v..----...##.........v#######EE
EE########.........##.........vv######EE
EE########.........#v.........########EE
EE######vv..----...v#.........########EE
EE#######v.........##.........v#v#####EE
EE########.........##.........########EE
EE#####v##..----...##.........########EE
EE######vv....................vv######EE
EE#######v....................v#######EE
EE#########v##########################EE
EE####################################EE
EE####################################EE
EE####################################EE
EE####################################EE
EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
```

| | |
|---|---|
| **Replaces** | no chamber: it lies under them |
| **Under which** | a chamber of row 48 that the seed picks: not one of the Old Mine's lift, not the Great Cave. A dry lake there leaves its basin out, as under any way down |
| **The seed chooses** | the chamber, and whether the drawing is mirrored. **The shaft is that chamber's middle 4 columns,** so the column of the room follows: the drawing's columns 12 to 15 (mirrored, 24 to 27) |
| **Ways** | the shaft from the chamber's floor down to the cave's floor, a Platform every 3 rows, as every shaft. Above the drawing it goes straight on |
| **Digging** | **the frame** (`E`) cannot be dug. All inside it can, with every pick, also where the hard band is all round |
| **The maker** | lays no ore, rubble, silt, stream or find inside the frame. The brass shown is the drawing's own |
| **Counts** | 24 brass ore **on top of** the World's brass, so the check of that count leaves out what is inside the frame. No water, no chest, no pot |

## The Old Mine

A gallery 90 wide and 8 high through two neighbouring chambers of row 48, with rails, props and a beam (picture), six ledges, two hooks, crates, 2 heaps, 2 pots, and a lift.

```place name=mine w=90 low=-1 doors=0,1;89,1;20,10
###################....###################################################################
###################----###################################################################
!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
...!.......!.......!.......!.......!.......!.......!.......!.......!.......!.......!......
...!.......!------.----....!......o!.......!--------....o..!.......!.......!....-------...
...!.......!.......!.......!.......!.......!.......!.......!.......!.......!.......!......
...!.......!.......!.......!.......!.......!.......!.......!.......!.......!.......!......
...!..--------.....----....!.......!..--------.....!.......!.......!.......--------!......
...!.......!.......!.......!ww.....!.......!.......!.......!ww.....!.......!.......!......
..............p.............ww..................H...........ww.................p....H.....
##########################################################################################
##########################################################################################
```

| | |
|---|---|
| **Replaces** | the two chambers of row 48 in two neighbouring slots. They have no kind and no ledges of their own |
| **Which slots** | any two neighbours not under the Great Cave and without the Lamplighter's Room |
| **The seed chooses** | the slots, the floor's standing row (48 to 61), whether it is mirrored, and which of the two columns has the lift: of these four together, one where the lift goes through no crate, hook, pot or heap. The two chambers of row 84 stand so that there is always one |
| **Columns** | the gallery starts 3 columns into the left slot and ends 3 before the right one's end |
| **The lift** | straight up under the middle of the row-84 chamber of its column, to that chamber's floor. It is one way more than the crossings, and its column has no crossing between these two rows. Not a column whose row-84 place is the Lamplighter's Room |
| **Ways** | side ways join both ends at the floor. A crossing from above may come down at the middle of either slot (columns 19 to 22 and 67 to 70), which are kept clear |
| **Digging** | nothing is reserved |
| **Counts** | 2 pots and 2 heaps out of the World's. No chest. Its timber (8 crate Blocks) is extra, and so are its Platforms, as all Platforms |

## The Great Cave

**90 wide and 54 high,** two slot columns by both side rows, floor at standing row 48, under the Whitewood or the Dunes. The rule:

1. **A stair of ledges up each side wall:** 6 wide, every 3 rows, shifted 4 columns and back.
2. **A landing** 8 wide at the floor of each neighbour of row 84, so its way ends on something.
3. **A crossing from above** (from row 120) goes on down as a ladder of Platforms to the cave's floor.
4. **Four stone stands** (cut sandstone, one for a lamp each): two on the floor, two on shelves at the top of the two stairs.
5. **A line of hooks** across it, 6 apart, 2 rows under the shelves, and four islands of Platforms to rest on.

One example, with the left neighbour's floor at standing row 89 and the right one's at 85:

```place name=cave w=90 low=-1 doors=0,1;89,1;0,42;89,38;20,57 goals=13,52;76,52;33,3;58,3
###################----###################################################################
###################....###################################################################
...................----...................................................................
..........................................................................................
...........UU................................................................UU...........
------....####.....----.....................................................####....------
...............o.....o.....o.....o.....o.....o.....o.....o.....o.....o....o...............
..........................................................................................
....------.........----.........................................................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----.........................................................------....
--------..................................................................................
......................................-------.............................................
------.............----.............................................................------
..........................................................................................
..................................................................................--------
....------.........----.........................................................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----...........................-------.......................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----.....-------.............................................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----.............................................-------.....------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----.........................................................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
..........................................................................................
..........................................................................................
....------.........----.........................................................------....
..........................................................................................
..........................................................................................
------.............----.............................................................------
................................UUU......................UUU..............................
..........p..............p......UUU......p.......p.......UUU....p........p......p.....p...
##########################################################################################
##########################################################################################
```

| | |
|---|---|
| **Replaces** | four chambers: two slots, rows 48 and 84. They have no kind. It counts as four in C15, so that stays 60 |
| **Which place** | 6: the slot pairs 0-1, 1-2, 2-3 under the west land, or 12-13, 13-14, 14-15 under the east. Not with the Lamplighter's Room among its four |
| **The seed chooses** | the place, and whether the drawing is mirrored. The landings follow the neighbours' floors |
| **Ways** | side ways of both rows at their own floors. No crossing inside it between rows 48 and 84. At the World's edge a side has no neighbour and needs no landing |
| **Digging** | nothing is reserved. The stands are cut sandstone and can be dug like any |
| **Counts** | 8 pots out of the World's. No chest, no pipe mouth, no ore in the open |
