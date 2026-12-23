# The World maker for the first World: the exact spec

Ticket [#46](https://github.com/edisonmalasan/project-lantern/issues/46), for tests without Unity ([#58](https://github.com/edisonmalasan/project-lantern/issues/58)). Written 2026-12-23 by the Level Designer. **Nothing here is built.** Numbers are chosen, not played: change them here and in the tests together. The test Worlds of section 5 were run through a throwaway walker; the full maker has never run.

It follows [the World](world.md). Where this sheet differs, this one wins for the first World, and the difference is said in a line starting **Choice:**.

## 0. Words and coordinates

- `x` 0 to 399, left to right. `y` 0 to 119, **bottom to top**. A cell is one Block. Outside the World counts as solid.
- **Recipe:** every size, count and limit, as data. The first World is one recipe; the test Worlds use a smaller one. Nothing is written into the code as 400 or 120.
- **Plan:** what the maker notes besides the cells and saves with them: `surface[x]`, the reserved rectangles, the chambers, and the finds with their places.
- **Whole numbers only.** No decimals, no engine randomness, no order taken from a hash table.

| Letter | Cell | Solid | Thread holds | Scrap pick digs |
|---|---|---|---|---|
| `.` | air | no | no | – |
| `-` | platform (stand on, jump up through) | no | no | yes |
| `#` | stone | yes | yes | yes |
| `t` | timber wall | yes | yes | yes |
| `v` | brass ore | yes | yes | yes |
| `r` | rubble (falls when undercut) | yes | no | yes |
| `s` | silt | yes | no | yes |
| `W` | stone holding the buried Street Lamp | yes | yes | yes |
| `h` | hard stone | yes | yes | no |
| `i` | cold iron ore | yes | yes | no |
| `=` | boss frame | yes | yes | never |
| `E` | edge of the World | yes | yes | never |

Objects stand in an air cell and are never solid: `S` start, `L` lit lamp, `o` fixed hook (the thread holds it), `c` chest, `F` spare flame, `p` pot, `T` tree trunk, `H` Scrap heap, `B` old bed, `f` flat stone, `m` lampcap, `g` glowbud, `P` drain pipe mouth.

## 1. The steps, in order

**The seed** is a 64-bit number. Typed text made only of digits is that number (too large: treated as text); any other text is its FNV-1a 64-bit hash of the UTF-8 bytes. No text: the game picks a number and shows it.

**Randomness:** SplitMix64. Each step of each attempt has its own stream, so a changed step does not shift the others. Its first state is `seed XOR (attempt × 0x100000001B3) XOR (step × 0x9E3779B97F4A7C15)`, wrapping at 64 bits. `range(a, b)` = `a + next() mod (b − a + 1)`, both ends included. Attempt counts from 0.

| Step | Does | Takes | Gives | Later steps may not |
|---|---|---|---|---|
| 1 Surface | Heights of the ground | recipe | `surface[x]` | change a height |
| 2 Ground | Fills edge, stone, hard band; air above the surface; layer border | surface | every cell | change the edge; raise hard ground above y 14 |
| 3 Reserve | Places Belfry, start, houses, two small rooms | surface | reserved rectangles | cut or fill inside one, except where this sheet says |
| 4 Chambers | Cuts the 14 chambers with their ledges and hooks | rectangles | chambers | fill their air or move a ledge |
| 5 Ways | Cuts tunnels, shafts and 3 entrances | chambers | connected space | fill their air or remove their platforms |
| 6 Roughen | Notches chamber side walls | the World | rougher walls | add a solid cell |
| 7 Stamp | Builds Belfry, houses, rooms inside their rectangles | rectangles | handmade places | change them |
| 8 Loose | Rubble patches, silt beds, stream beds | the World | loose ground | leave rubble without support |
| 9 Ores | Brass and cold iron veins | the World | ore | put ore in a reserved rectangle |
| 10 Finds | Every object of section 2 | the World | finds | put two objects in one cell |
| 11 Slopes | Marks slope shapes (a mark, not a new material) | the World | marks | change any cell |
| 12 Check | All checks of section 3 | World and Plan | pass or fail | change anything |

**Choice:** no water step and no buried Residents in the first World. [world.md](world.md) section 10 leaves both out.
