# Places, part two

Map [#17](https://github.com/edisonmalasan/project-lantern/issues/17). Written 2026-12-24 by the Level Designer for section 2 of [QA's check](coverage-user-list.md) and for what the newer sheets ask of the World. **Nothing is built or tried; numbers are guesses, except that the rectangles of section 1 pass a script.**

## 1. Places for the new bosses and towers

### A Small World, west to east

`x` 0 to 1999 west to east, `y` 0 to 599 bottom to top. Layers: Low Fires 0 to 99, Deep Halls 100 to 279, Under-streets 280 to 419, Roofline 420 to 499, High Spray 500 to 599. Ground in the flat places is at `y` 450.

| Columns | Surface Biome | Below it |
|---|---|---|
| 0–159 | Wave's Foot | – |
| 160–299 | Locked Library | the Library, down to the Deep Halls |
| 300–659 | Frost Yard; Windy Roofs above | Wheelhouse, Candle Works |
| 660–1239 | Lamp Streets; start at 1000; the Great Clock high above | Heartworks, Works halls |
| 1240–1359 | Lampcap Green | Sunk Streets |
| 1360–1599 | Salt Flats | Salt Galleries, Cisterns |
| 1600–1859 | Wild Glasshouse | the Star Machine |
| 1860–1999 | Wave's Foot | – |

The seed may mirror the whole World (`x` becomes `2000 − x − wide`). The **Library half** is Library and Frost Yard; the **Glasshouse half** is Salt Flats, Hanging Rain and Glasshouse.

### The reserved rectangles

Outer size: the boss sheet's inside, plus a shell 2 thick all round, plus any floor to dig. They are reserved **before** caves are cut. `x`, `y` is the lower left Spot.

| Place | For | x | y | Wide | High | Layer | Within | Inside | Soft floor | Reached |
|---|---|---|---|---|---|---|---|---|---|---|
| Shore | The One That Got Away | 4 | 425 | 140 | 50 | Roofline | – | 140×50 open | 0 | walk west; fish from the shore |
| Sea Gate | Long Patience | 1930 | 430 | 34 | 46 | Roofline | – | 30×42 | 0 | walk east |
| Library | the whole tower | 180 | 250 | 80 | 230 | Deep to Roofline | – | shell | 0 | front door at street level, west of the steps |
| Reading room | Overdue | 206 | 270 | 28 | 46 | Deep to Under | Library | 24×42 | 0 | down through the Library |
| Front steps | House Rules | 268 | 448 | 44 | 24 | Roofline | – | 40×20 | 0 | street; open until woken |
| Loading ramp | Special Delivery | 330 | 448 | 24 | 10 | Roofline | – | 24×10 open | 0 | street |
| Start | the start | 990 | 448 | 21 | 13 | Roofline | – | 21×13 open | 0 | – |
| Crooked house | Nobody Home | 1040 | 448 | 20 | 12 | Roofline | – | 16×8 | 0 | street, two doors |
| Belfry | Old Hush | 1090 | 449 | 32 | 17 | Roofline | – | 28×13 | 0 | street, two doors |
| Exchange | Wrong Number | 700 | 424 | 40 | 26 | Roofline | – | 36×22 | 0 | stairs down from the street; its roof is the street |
| Fairground | Once Around | 1450 | 448 | 54 | 20 | Roofline | – | 50×16 | 0 | street; open until woken |
| Windy rods | Brass Contrary | 460 | 500 | 44 | 26 | High Spray | – | 40×22 | 0 | up the Windy Roofs |
| Great Clock | The Keeper, All Hands | 978 | 560 | 44 | 28 | High Spray | – | 40×24 | 0 | the lift |
| First tower | Steel | 218 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Half tower | Shot | 718 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Third tower | Spark | 1218 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Hour tower | Flock | 1718 | 520 | 64 | 44 | High Spray | – | 60×40 | 0 | its chime rope |
| Candle hall | The Big Drip | 560 | 360 | 44 | 30 | Under | – | 40×16 | 10 | tunnel from the Candle Works |
| Dark Square | Tall Goodnight | 720 | 330 | 54 | 22 | Under | – | 50×18 | 0 | tunnel |
| Stitch hall | Cross Stitch | 860 | 370 | 36 | 24 | Under | – | 32×20 | 0 | stairs under the Lamp Streets |
| Ballroom | Shall We? | 1150 | 300 | 48 | 28 | Under | – | 44×24 | 0 | tunnel |
| Glass hall | Late Bloomer | 1640 | 370 | 54 | 48 | Under | – | 50×36 | 8 | down from the Glasshouse |
| Wheel pit | Neverback | 500 | 200 | 34 | 20 | Deep | – | 30×16 | 0 | tunnel from the Wheelhouse |
| Tank | The Little Minute | 1400 | 190 | 39 | 20 | Deep | – | 35×16 | 0 | tunnel from the Cisterns |
| Press hall | Stop Press | 660 | 150 | 40 | 24 | Deep | – | 36×14 | 6 | tunnel |
| Tower room | The Two Who Went Up | 980 | 250 | 40 | 26 | Deep | – | 36×22 | 0 | up through the Heartworks |
| Star Machine | the brass globe | 1690 | 150 | 80 | 80 | Deep | – | shell | 0 | door for the ring key, west side |
| Sun room | All About Me | 1706 | 166 | 48 | 48 | Deep | Star Machine | 44×44 | 0 | from the door |

**Check:** `python tools/places_check.py` reads this table: every outer size follows from inside and floor, all are inside the World and their layer, any two are 8 or more apart (so a tunnel fits), a room within another is wholly in it, the four towers stand one in each quarter, and the mirrored World passes too. `python tools/places_check_test.py` shows that each check can fail. **It does not show that the places can be walked to;** that is check C28 below.

### Places that appear later

Not reserved, because they stand where the player or the sickness is.

| Place | When | Rule |
|---|---|---|
| Hold Still's street, 36 × 18 | third Stopped Hour | Needs no placed Block and no Base within 10. Natural Blocks inside step aside for the fight and come back after |
| Going Down's shaft, 24 × 18 | third Tired Chain | The same |
| Lost Property's stall | on the night | as before |
| Drip Night, open ground | the Event | flat open ground; the floor must still be diggable 8 deep |

### How the awkward ones work

- **Towers.** The default rectangles are kept empty by the maker and hold mist. If somebody has built there, or a Base is within 100, the Host takes another free 64 × 44 in the same quarter of the High Spray; if there is none, the tower waits and says why. **Chime rope:** hooks every 5 Blocks from the tower down to 6 above the ground, so no wings are needed.
- **The porter** walks from the ramp to the far edge, about 1,650 Blocks. As the boss sheet says, he stands still while nobody is near (150 Blocks), so he costs the Host nothing then.
- **Hurry places** (Fairground, Ballroom): the Hurry's patches at the Turning Point start **in these two rectangles first**, unless a Base is within 60; then the boss can be woken there without the sickness.
