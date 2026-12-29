# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Here: what each paused role left behind, and the two briefs of the Sound Composer for `2026-12-30`. Finished briefs are removed. Every brief stands alone, is at most 25 lines, uses no extra helpers, and ends with **a report to the Producer only**.

## Cold-pickup briefs for paused roles

No paused role left anything unfinished on a branch. For all: no Unity, no `dotnet` on this PC, never `git fetch --depth`, no subagents, `[skip ci]` on docs and art, do not merge.

### Paused — Assistant Producer (until `2026-12-31, 19:00`)

- **Left unfinished:** nothing. The Producer keeps [the roster](roster.md), these briefs and [STATE.md](../STATE.md) meanwhile.

### Paused — Level Designer (until `2027-01-03, 12:15`)

- **Left unfinished:** nothing. The worn finds went to the Gameplay Programmer. The next job is in [the roster](roster.md#roles-without-work-right-now--next-real-unblocked-job-no-unity-steps-13-only-decision-76).

### Paused — Sound Composer (until `2026-12-30, 03:00`)

- **Branch & head:** **none** (listening files 1–7 and `docs/sounds/first-world/` clips are merged).
- **Left unfinished:** nothing unfinished on a branch. Ready on `2026-12-30` to start [Brief 3a](#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) and [Brief 3b](#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds). **Report to the Producer only.**

### Paused — QA Tester

- **Branch & head:** **none**.
- **Left unfinished:** nothing unfinished on a branch. Ready on return for independent code reviews and Unity `D1–D2` playtests ([first-unity-playtest.md](../sandbox/first-unity-playtest.md)). **Report to the Producer only.**

### Paused — Marketing

- **Branch & head:** **none**.
- **Left unfinished:** nothing unfinished on a branch; no unsearched Step-2/3 names right now. **Report to the Producer only.**

## 3a. Sound Composer (Next 1, `2026-12-30`): cut Step-3 trap and Forge-3 clips

- **Priority:** Sound Composer Next 1 upon returning `2026-12-30, 03:00` — turns already-approved file 7 (`7-traps.wav`, Game Director PASS) into game-ready clips. *Pin organ*, *Trip thread* and Forge 3 are merged; the clips of the other four traps are cut ahead of their rules. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-3-traps-clips` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md) (format & JSON schema), [the verdict on file 7](../sound-direction.md#the-game-directors-verdict-on-file-7) with the 6 dB proof it asks for below its table, [file 7 measured](../sounds/README.md#7-the-first-six-traps-and-the-forge), `tools/compose_world_sounds.py` (makes the sounds), `tools/first_world_sounds.py` (cuts, lists and checks the clips of the first evening: do it the same way), `docs/sounds/first-world.json`.
- **Build:** cut all 20 approved file-7 sounds, 24 files with the five pins (`pin-organ-*`, `trip-thread-touched`, `spring-plate-*`, `hour-weight-*`, `steam-valve-*`, `popper-mine-*`, `forge-grows`, `iron-bar-done`) into game-level mono 16-bit 22,050 Hz `.wav` clips in `docs/sounds/step-3-traps/` with a machine-checked `docs/sounds/step-3-traps.json` & `docs/sounds/step-3-traps.md`. Also run the `warnings_over` 6 dB trap-act dip proof over Bell music requested there and record the measured numbers.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; do not exceed Git LFS/listening budget; no C# edits.
- **Reviewed by:** Producer (or Game Director).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, byte total and measured marks), then end your turn.

## 3b. Sound Composer (Next 2, `2026-12-30`): Step-2 home, shop and boss sounds

- **Priority:** Sound Composer Next 2 upon returning `2026-12-30` — fills the Step-2 gameplay sound gaps named under [Not here](../sounds/first-world.md#not-here) and in `sound-direction.md`. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-2-home` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md#not-here), [sound-direction.md](../sound-direction.md), [sounds/README.md](../sounds/README.md), [ticket-shop.md](../sandbox/ticket-shop.md), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), `tools/compose_world_sounds.py`.
- **Build:** synthesize & measure `docs/sounds/8-step-2-home.wav` (and add §8 to `docs/sounds/README.md`, keeping the 5 top questions unchanged): doors (open/shut), chest (open/shut), potions (drink), Crumb's buried knock & shop (buy/sell/swap/coin), paint stroke, Nobody Home (shutter slam, Cough, Gust), and `mob-near`. Verify ≥ 7 dB separation from warnings/hurt/Rarity and zero clipping in dense mixes.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; no C# edits; no music yet.
- **Reviewed by:** Producer (or Game Director).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, listening file size and measurements), then end your turn.
