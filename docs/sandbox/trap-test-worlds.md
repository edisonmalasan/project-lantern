# Small test worlds for the traps (3C.2 to 3C.6)

Written 2026-12-26 by the Level Designer, for [3C](step-3.md#the-world-life-and-gear) and [3C · Six devices](step-3-numbers.md#3c--six-devices). Every drawing is at most **24 × 12 Blocks**, using the marks of [the step 3 places](places-step-3.md):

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

---

## 3C.3 · Spring plate (`24 × 12`)

Marks: `p` raised brass Spring plate.

```text spring_test 24x12
   11  ........................
   10  ........................
    9  ........................
    8  ........................
    7  ........................
    6  .....-----...-----......
    5  ........................
    4  ........................
    3  .-------........-------.
    2  ........................
    1  ...........p............
    0  ########################
```

- **Where the trap stands:** `p` at `(11, 1)` on `#` floor `0`. Trigger: feet on `(11, 1)`, thrown object touching `(11, 1)`, or the **end** of a Tether within `0.5` of `(11, 1)` (not a thread that only passes through). Quiet hammer position: `(10, 1)` (or `(12, 1)`).
- **Where player and Mob walk:**
  - *Player:* start at `(8, 1)` walking right at `9` Blocks/s onto `(11, 1)` at `t = 0.00 s`. For the sideways test, turn the plate right, stand on `(11, 1)` until `0.50 s`, and test both a full `0.5 s` flight (`x = 21`) and pressing Jump, Dash or Tether at `t = 0.75 s` to end sideways flight early.
  - *Mob:* place a small Mob (`Mob.IsSmall`, e.g. Sand Gulp) at `(14, 1)` walking left onto `(11, 1)` at `t = 0.00 s`.
- **What happens at each second:**
  - `t = 0.00 s`: Plate contact starts the `0.50 s` click warning (`spring-plate-warning`).
  - `t = 0.50 s`: Launches once (`spring-plate-throws`) any body still touching `(11, 1)` (a miss still consumes the launch and starts reset).
    - *Upward:* speed `32` Blocks/s, gravity `64` Blocks/s², terminal fall `20` Blocks/s -> peaks `+8` (`feet = 9`, head cell `10`, clear of `10..11`) at `t = 1.00 s`. A small Mob lies stunned for `1.0 s` where it lands.
    - *Sideways:* fixed height `y = 1` at `20` Blocks/s for `0.50 s` (`0.50..1.00 s`, landing `10` Blocks right at `(21, 1)`), clipping at first solid; Jump, Dash or Tether ends the `0.5 s` sideways flight early.
  - `t = 1.50 s`: `1.0 s` reset completes (`0.50 + 1.00`); entering on the exact step at `1.50 s` does not count, next entry triggers again.
- **The escape:** During the `0.50 s` click, walk or jump off `(11, 1)` (only bodies still touching at `0.50 s` are thrown). To cross without triggering, jump over `(11, 1)` or climb `row 3` (`1..7`, `16..22`) -> `row 6` (`5..9`, `13..17`).

---

## 3C.4 · Hour weight (`24 × 12`)

Marks: `H` 3 × 3 Hour weight, `|` chain link.

```text weight_test 24x12
   11  ...|....................
   10  ..HHH...................
    9  ..HHH...................
    8  ..HHH...................
    7  ........................
    6  .......------------.....
    5  ........................
    4  ..................##....
    3  #####........-----##....
    2  #########.........##-...
    1  #############.....##....
    0  ########################
```

- **Where the trap stands:** `H` spans `2..4` horizontally and `8..10` vertically (`|` at `(3, 11)`). Trigger: enter `cols 2..4` above floor `3` and below row `8`, thrown object touching, or the **end** of a Tether within `0.5` of that zone (not a passing thread). Quiet hammer position: `(1, 8)` or `(5, 8)` beside the raised weight, or either side once spent.
- **Where player and Mob walk:**
  - *Player:* start on floor `3` at `(0, 4)`, walk right at `9` Blocks/s into `(2, 4)` at `t = 0.00 s`.
  - *Mob:* place a Trundler (`1 × 1.8`, speed `3` Blocks/s) at `(0, 4)` walking right into `(2, 4)` at `t = 0.00 s`.
- **What happens at each second:**
  - `t = 0.00 s`: Entry starts the `0.90 s` chain rattle (`hour-weight-warning`).
  - `t = 0.90 s`: `HHH` falls `4` rows (`8 -> 4`) at `20` Blocks/s (`hour-weight-falls`), ignoring Platforms.
  - `t = 1.10 s`: `HHH` lands on floor `3` (`cols 2..4`) and rolls right at **`8` Blocks/s** (`hour-weight-lands`, `hour-weight-rolls`).
  - `t = 1.475 s`, `1.975 s`, `2.475 s`: Trailing edge clears `col 4`, `col 8`, and `col 12`, dropping `1` row at `20` Blocks/s each time while continuing right at `8` Blocks/s.
  - `t = 2.725 s` (`1.10 + 13/8`): `HHH` stops against `##` (`cols 18..19`, `13` horizontal Blocks `<= 20`-Block limit) in `cols 15..17` on floor `0` (`hour-weight-wall`) and remains there spent. (On a copy without `##`, it stops by itself `20` Blocks past landing at `x = 22`, `t = 3.60 s`).
  - *Damage:* `68` (capped at `60%` max HP = `60` at `100` HP) to a player, `80` to a Mob, at most once per body across drop and roll.
- **The escape:** During the `0.90 s` rattle, step left to `(0, 4)`, jump up `3` onto `row 6` Platform (`7..18`, `feet = 7`), or run right at `9` Blocks/s (faster than the `8` Blocks/s roll) across `row 3` (`13..17`), over `##` (`18..19`), and down via `(20, 2)` `-` to floor `0`.

---

## 3C.5 · Steam valve (`20 × 8`)

Marks: `v` brass nozzle, `:` 6-cell steam belt when live.

```text steam_test 20x8
    7  ....................
    6  ....................
    5  ....................
    4  ....................
    3  ....----------......
    2  ....................
    1  .....v::::::........
    0  ####################
```

- **Where the trap stands:** Nozzle `v` at `(5, 1)` on `#` floor `0`, blowing right across `6..11` on `row 1`. Trigger: entering `cols 6..11` on `row 1`, thrown object touching, or the **end** of a Tether within `0.5` of `cols 6..11, row 1` (not a passing thread). Quiet hammer position: `(4, 1)`.
- **Where player and Mob walk:**
  - *Player:* start at `(14, 1)` walking left at `9` Blocks/s into `(11, 1)` at `t = 0.00 s` (or approach from `(3, 1)` over `v` into `(6, 1)`).
  - *Mob:* place a Trundler (`1 × 1.8`, speed `3` Blocks/s) at `(13, 1)` walking left into `(11, 1)` at `t = 0.00 s`.
- **What happens at each second:**
  - `t = 0.00 s`: Entry starts the `0.70 s` whistle (`steam-valve-warning`).
  - `t = 0.70 s` to `2.20 s`: Steam jet is active for `1.50 s` (`steam-valve-jet`) across `6..11, row 1`. First contact per body (including late entry during `0.70..2.20 s`) deals `34` damage to a player (`30` to a Mob), applies **Wet** for `8 s` (no water cells), and pushes `6` Blocks right at `20` Blocks/s (`0.30 s`, stopping at `x <= 17` or first solid).
  - `t = 2.20 s`: Jet ends (`steam-valve-ends`); `4.0 s` reset begins.
  - `t = 6.20 s`: Ready (`0.70 + 1.50 + 4.00`); entering on the exact step at `6.20 s` does not count, next entry triggers again.
- **The escape:** During the `0.70 s` whistle, jump up `3` onto `row 3` Platform (`4..13`, `feet = 4`), jump left over `v` to `(4, 1)`, or run right past `11`. Crossing on `row 3` (`4..13`) clears the jet cleanly.

---

## 3C.6 · Popper mine (`24 × 11`)

Marks: `m` fuse above natural ground (hardness `<= 2`).

```text mine_test 24x11
   10  ........................
    9  ........................
    8  ........................
    7  ........................
    6  ........................
    5  ....----------------....
    4  ........................
    3  ...........m............
    2  ########################
    1  ########################
    0  ########################
```

- **Where the trap stands:** Mine `m` at `(11, 3)` on `3` solid rows of natural stone (`rows 0..2`, hardness `<= 2`). Trigger: feet on `(11, 3)`, thrown object touching `(11, 3)`, or the **end** of a Tether within `0.5` of `(11, 3)` (not a passing thread). Quiet hammer position: `(10, 3)` or `(12, 3)`.
- **Where player and Mob walk:**
  - *Player:* start at `(7, 3)` walking right at `9` Blocks/s onto `(11, 3)` at `t = 0.00 s`. Also test standing at `(9, 3)` (`x = 9.0` -> `2.5` Blocks from fuse centre `(11.5, 3.5)`, outside the `3 × 3` dig but still inside the `2.5` hit radius) vs `(8, 3)` (`x <= 8.9` -> `>= 2.6` away, safe).
  - *Mob:* place a Trundler (`1 × 1.8`, speed `3` Blocks/s) at `(14, 3)` walking left onto `(11, 3)` at `t = 0.00 s`.
- **What happens at each second:**
  - `t = 0.00 s`: Contact at `(11, 3)` starts the `0.90 s` fuse (`popper-mine-warning`).
  - `t = 0.90 s`: Explodes once (`popper-mine-bang`), mine is gone:
    - Deals `68` damage (capped at `60%` max HP = `60` at `100` HP) to any player and `80` to any Mob whose nearest point is within radius `2.5` (boundary included) of fuse centre `(11.5, 3.5)`.
    - Clears eligible natural ground (hardness `<= 2`) in the separate `3 × 3` square `cols 10..12, rows 2..4` (removing `(10, 2), (11, 2), (12, 2)` and leaving `rows 0..1` solid underneath; placed Blocks, hard Blocks `> 2`, and frames stay intact).
- **The escape:** During the `0.90 s` fuse, step left to `(8, 3)`, run right to `(14, 3)` (both outside radius `2.5`), or jump up `3` onto `row 5` Platform (`4..19`, `feet = 6`, distance `2.5` at `x = 11.5`? Wait: `row 5` `feet = 6` -> `6.0 - 3.5 = 2.5`, so `(4..8, 6)` or `(15..19, 6)` on `row 5` is strictly `> 2.5` away!). Afterward, walk across or climb out of the `1`-deep hole in `cols 10..12` (`row 2`).
