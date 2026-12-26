# Small test worlds for the traps (3C.2 to 3C.6)

Written 2026-12-26 by the Level Designer, for [3C](step-3.md#3c) and [3C · Six devices](step-3-numbers.md#3c--six-devices). Every drawing is at most **24 × 12 Blocks**, using the marks of [the step 3 places](places-step-3.md):

- `.` air
- `#` solid natural stone (hard enough to stop pins unless noted)
- `-` Platform (passable upwards, ignored by pins)
- `P` Pin organ
- `t` Trip thread endpoint (in a door frame seen edge on)
- `:` Trip thread line (or steam belt for the Steam valve)

Row `0` is the bottom floor row unless a drawing opens lower; a standing body has its feet at `row + 1` (e.g. `y = 1` on floor `0`). Every timing assumes Host play time ticks and the approved trial values in [step-3-numbers.md](step-3-numbers.md#3c--six-devices).

---

## 3C.2 · Trip thread across a door, tied to a Pin organ, and the organ alone

### 1. Trip thread tied to a Pin organ (`24 × 11`)

```text pins_thread 24x11
   10  ........................
    9  ........................
    8  ........................
    7  ........................
    6  .......---------........
    5  ........................
    4  ...........t............
    3  .....------:------......
    2  ...........:............
    1  ....P......t............
    0  ########################
```

- **Where the traps stand:**
  - Pin organ `P` at `(4, 1)`, firing right. Muzzle edge is `x = 5`. Pins fly right along row `1` (`y` in `[1, 2)`) for `12` Blocks at speed `16` Blocks/s, stopping at `x = 17` (cells `5..16`). While tied to the Trip thread, only the thread triggers `P` (entering `(5, 1)` or `(6, 1)` does not).
  - Trip thread endpoints `t` at `(11, 1)` and `(11, 4)`, joined vertically by `:` at `(11, 2)` and `(11, 3)` (segment along `x = 11.5`, `y = 1.5..4.5`, length `3` Blocks, spanning rows `1..4` inclusive). Tied to `P` at `(4, 1)`.
  - Escape / crossing Platforms `-` on row `3` at `5..10` and `12..17` (feet at row `4`, which crosses `t` at `(11, 4)`), and on row `6` at `7..15` (feet at row `7`, clear above `t`).
- **Where player and Mob walk:**
  - *Player:* start on floor `0` at `(18, 1)` (outside pin range), walk left at `9` Blocks/s across `x = 11.5` at `t = 0.00 s` (or walk from `(10, 4)` across `(11, 4)` on row `3`'s Platform). Also test swinging or dashing across `x = 11.5` (owner's PC sweeps its path and tells the Host); teleporting by lamp/door/load is no path and trips nothing.
  - *Mob:* place a Trundler (`1 × 1.8`, speed `3` Blocks/s) at `(14, 1)` walking left across `x = 11.5` at `t = 0.00 s` (swept by the Host).
- **What happens at each second:**
  - `t = 0.00 s`: Crossing `x = 11.5` (heights `1..4` inclusive) sets off the Trip thread once. The thread starts its `1.0 s` reset and signals `P`, which begins its `0.60 s` red-key warning (`pin-organ-warning`).
  - `t = 0.60, 0.70, 0.80, 0.90, 1.00 s`: Five pins fire right from `x = 5` at speed `16` Blocks/s (`1.6` Blocks apart).
  - `t ≈ 0.96 s` (Mob test, walking left at `3` Blocks/s): Pin 1 meets the Mob near `x = 10.7` and stops, dealing `21` damage once for the burst (subsequent pins hitting the same target deal `0` extra damage).
  - `t = 1.00 s`: Trip thread finishes its `1.0 s` reset. If the player exited right and crosses `x = 11.5` again at `t = 1.00 s`, the thread fires and resets for `1.0 s`, but `P` consumes/ignores the signal because `P` is still firing/cooling (no extra pins).
  - `t = 1.75 s`: Last unobstructed pin stops at `x = 17` (`1.00 + 12/16`). `P` begins its `2.0 s` reset (`pin-organ-rests`).
  - `t = 3.75 s`: `P` becomes ready. Entering in the exact step at `3.75 s` does not count; crossing after an exit on the next step (e.g. `t = 3.80 s`) starts a second `0.60 s` warning. For crossings at `0`, `1.00`, and `3.80` with exits between, expect **two** organ warnings total.
- **The escape:**
  - *Avoid the thread:* climb row `0` -> row `3` Platform (`5..10` or `12..17`) -> jump up `3` onto row `6` Platform (`7..15`, feet row `7`) and cross `x = 11.5` above `(11, 4)`.
  - *Dodge after triggering:* during the `0.60 s` warning, either jump up `3` onto row `3` Platform (`5..10` or `12..17`, clear of row `1` pins) or run right past `x = 17` (at `9` Blocks/s from `x = 11.5` a player passes `x = 17` by `t = 0.62 s`, before Pin 1 reaches `x = 17` at `1.35 s`).

### 2. The Pin organ alone (untied, `24 × 11`)

Use the same `24 × 11` room with `t` and `:` removed from column `11` (replace `(11, 3)` with `-`, leaving row `3` as `.....-------------......`).

- **Where the trap stands:** Untied `P` at `(4, 1)` senses its **two cells ahead**: `(5, 1)` and `(6, 1)`.
- **Where player and Mob walk:** Player walks left from `(10, 1)` into `(6, 1)` at `t = 0.00 s`; or Mob walks left from `(8, 1)` into `(6, 1)` at `t = 0.00 s`.
- **What happens at each second:** `0.60 s` warning -> pins at `0.60, 0.70, 0.80, 0.90, 1.00 s` through `5..16` -> last pin stops at `x = 17` at `1.75 s` -> `2.0 s` reset completes at `3.75 s` (staying inside `(5, 1)`–`(6, 1)` or re-entering on the step at `3.75 s` does not fire again; exit and re-enter after `3.75 s` for a second burst). One damaging hit per target per burst (`26` capped at `60%` max HP for a player, `21` for a Mob).
- **The escape:** Jump onto row `3` Platform (`5..17`) or run right past `x = 17` before Pin 1 arrives at `1.35 s`.

### 3. Twelve devices moving and a thirteenth waiting (`24 × 12`)

```text pins_cap 24x12
   11  ########################
   10  #.......ttttttttttttt..#
    9  #.......ttttttttttttt..#
    8  #----------------------#
    7  #P.....................#
    6  #P......------........P#
    5  #P....................P#
    4  #P....................P#
    3  #P......------........P#
    2  #P....................P#
    1  #P....................P#
    0  ########################
```

- **Where the traps stand:**
  - `13` Pin organs inside one `25 × 14` screen: `7` on the left wall `(1, 1)..(1, 7)` firing right `12` Blocks (`x = 2..14`), and `6` on the right wall `(22, 1)..(22, 6)` firing left `12` Blocks (`x = 10..22`).
  - `13` vertical Trip threads on row `8`'s Platform (`-` across `1..22`), endpoints `t` at `(x, 9)` and `(x, 10)` for `x = 8..20` (`1` Block tall, length `≤ 16`). Tie threads `8..14` left-to-right to `(1, 1)..(1, 7)` and threads `15..20` to `(22, 1)..(22, 6)`.
- **Where player and Mob walk:**
  - *Player:* stand on row `8` Platform at `(7, 9)` (safely above all pin lanes `1..7`), run right at `9` Blocks/s across `x = 8.5..20.5`.
  - *Mob:* optional Trundler on floor `0` at `(15, 1)` walking left through the lower pin lanes (`1`).
- **What happens at each second:**
  - `t = 0.00 s` through `1.22 s`: Player crosses threads `8..19` (`12` crossings at `9` Blocks/s, `1/9 ≈ 0.111 s` apart). Organs `1..12` all start within `1.22 s`, before Organ `1` finishes its `1.75 s` active flight (`0.60` warn + `0.40` fire + `0.75` flight). All `12` motion slots on screen are now full.
  - `t = 1.33 s`: Player crosses thread `20`, triggering Organ `13` (`(22, 6)`). Because `12` devices are already active (`1.33 < 1.75`), Organ `13` **waits** without starting its warning.
  - `t = 1.75 s`: Organ `1`'s fifth pin stops at `x = 14`, freeing one slot. Organ `13` immediately starts its full `0.60 s` warning (`1.75..2.35 s`), fires `5` pins (`2.35..2.75 s`), and its last pin stops at `x = 10` at `3.50 s`.
  - *Simultaneous-tick tie test:* Have two players (or a second trigger) cross threads `19` and `20` on the same Host tick when `11` devices are already active. Tie breaks by Spot in **row then column order** (lower row first, then smaller column): `(22, 5)` enters slot `12` and `(22, 6)` waits until `1.75 s`.
- **The escape:**
  - Walking on row `8`'s Platform (`1..22`, feet row `9`) keeps the player completely above all `13` pin lanes. If starting on floor `0`, climb the step Platforms at `(7..12, 3)` -> `(7..12, 6)` -> row `8` (`(1..22, 8)`).
