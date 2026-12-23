# How Blocks look

Ticket [#22](https://github.com/edisonmalasan/project-lantern/issues/22), map #17. **Work in progress by the Art Director, 2026-12-23.** Still pictures only; nothing here is in the game.

## The one idea all three ways share

**The ground is a dark mass, and the air is what gets lit.** You see ground by its edge: the first Block or so shows its material, and deeper in it sinks into ink. So there is never a wall of repeated squares to look at.

## The test cave

[`look/cave.txt`](look/cave.txt), 32 x 18 Blocks, the same in every picture. One Block is one letter.

| Letter | Meaning |
|---|---|
| `#` | Stone, natural. Firm: the thread holds it |
| `q` | Stone cut on a slope: solid on the side of its two solid neighbours. The World maker puts these at single steps, so what you see is really solid |
| `d` `s` | Rubble, silt. Loose: the thread does not hold |
| `v` | Brass ore in stone |
| `x` | Half dug: a cracked Block. Stone at the left, silt at the right |
| `=` | Timber platform |
| `B` `b` | Built by a player: wall, and back wall |
| `t` | Dug by a player: a tunnel 2 high |
| `.` | Air with a natural back wall behind it |
| `w` | Air with no back wall: you see far down into the city |
| `o` `L` `m` | Hook, street lamp (post on the floor), lampcap |
| `W` `R` | Wick standing, Reed digging |
