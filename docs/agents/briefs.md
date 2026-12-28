# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/queued briefs (`1a`, `1b`, `2R`, `U1`, `2b`) are removed. Holds one ready, unblocked Step-1–3 brief for each of the five idle roles (no Unity, 0 helpers, decision 76: no step-4 tickets), plus Sound Composer's two briefs for `2026-12-30`. Every brief stands alone, is at most 25 lines, and follows the Producer's rule: **report to the Producer only**.

## U2. UI/UX Designer: sync `screens-two.md` with `2R` Night of Lost Things

- **Priority:** Unblocked now (free `14:17`), ~20 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/screens-two-night` from `origin/next-playtest` (`6cfa9a89`, docs/pictures only, `[skip ci]`).
- **Sources:** [screens-two.md](../sandbox/screens-two.md#the-plain-event-bar-the-night-of-lost-things-step-2) (`L141–169`), [ticket-night-of-lost-things.md](../sandbox/ticket-night-of-lost-things.md) (`L294–307`), [words-step-2.md](../sandbox/words-step-2.md) (16 new `2R` keys merged in `e52ecc89`), [night-stall.md](../sandbox/night-stall.md).
- **Build:** update `docs/sandbox/screens-two.md` (`L141–169`) so the Step-2 plain Event bar & Night Stall layout binds every settled `2R` (`#98`) notice and refusal — including `WaitBoss` (`night.wait_boss`), `night.start_here`/`night.start_left`, `night.pairs_reached`/`night.pairs_all`, `shop.tickets_own(.one)`, `refuse.tickets`, `refuse.stall_gone`, `refuse.sell_ticket`, `refuse.twin_held`, `shop.soon`, `item.claim_ticket`, `for.stall_takes`, `for.pairs`, `night.wait_floor`/`night.wait_built`, `refuse.protected.stall`. Verify line lengths at 1280 × 720 & 1920 × 1080 and `tools/screens_check.py` (if applicable) passes.
- **Do not do:** no Step-3/4 screens, no edits to `docs/design.md` or `words-step-2.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs/pictures only with `[skip ci]`; never `git fetch --depth`; no subagents; no background server left running; push every small step; do not merge; **report to the Producer only** (branch, commit and check results), then end your turn.

## A1. Art Director: review `bag-icons-2.md` and write Step-2 NPC/Event art brief

- **Priority:** Unblocked now (free `14:02`), ~25 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/art-bag2-and-npcs` from `origin/next-playtest` (`6cfa9a89`, docs only, `[skip ci]`).
- **Sources:** [bag-icons-2.md](../design-system/bag-icons-2.md) (`L1–23`, `pictures/bag-icons-2-compare.png`, `art/first-world/bag-icons-2.png`), [step-2.md](../sandbox/step-2.md) (`L104, 111, 113`), [ticket-postman.md](../sandbox/ticket-postman.md), [ticket-night-of-lost-things.md](../sandbox/ticket-night-of-lost-things.md), [ticket-peg.md](../sandbox/ticket-peg.md), [style.md](../design-system/style.md), [painted.md](../design-system/painted.md).
- **Build:** (1) inspect `bag-icons-2-compare.png` & `bag-icons-2.png` (14 icons for `#95`, `#91`, `#74`) at 44 px, 32 px & greyscale against `style.md` (OKLab ≥ 8 vs danger tokens) and append an Art Director verdict (PASS or ranked mends) to `docs/design-system/bag-icons-2.md`; (2) write `docs/design-system/painted-step-2-npcs.md` giving silhouettes, palettes, warning-colour rules & BC7 cut lists for `#96` Lost Postman (Postman + flying letter), `#98` Night of Lost Things (Cross Boot, Cross Umbrella, calm twin pairs, Night Stall) and `#99` Peg (character + Timber furniture).
- **Do not do:** no raster painting, no copying into `game/Assets/Lantern/Resources/`, no edits to `docs/design.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and verdict), then end your turn.

## G1. Game Designer: review `2I` Ask Crumb ticket

- **Priority:** Unblocked now (free `13:30`) — clears the last unreviewed Step-2 ticket spec so `2I` can open as a GitHub issue (~20 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/review-ask-crumb` from `origin/next-playtest` (`6cfa9a89`, docs only, `[skip ci]`).
- **Sources:** [ticket-ask-crumb.md](../sandbox/ticket-ask-crumb.md) (`L3, 7, 13`, 14 `(W)` Writer choices), [step-2.md](../sandbox/step-2.md), [ticket-night-of-lost-things.md](../sandbox/ticket-night-of-lost-things.md), [ticket-peg.md](../sandbox/ticket-peg.md), [lands-table.md](../sandbox/lands-table.md) (`#81` birch cut), [numbers.md](numbers.md) (`Advice = 137`, `Messages.Version` next free `65`).
- **Build:** review all 14 `(W)` rules and the UI/UX additions in `docs/sandbox/ticket-ask-crumb.md`, decide each (keep or change), update stale "Needs" table rows (slices of `2F`/`2G`/`2H` are now merged, `2R` is `#98`, `2J` is `#99`, birch is cut from `#81`), confirm `Advice = 137` fits cleanly, and remove *"Not reviewed yet"* once settled.
- **Do not do:** do not edit `docs/design.md`, `docs/STATE.md` or start Step-4 tickets (decision 76).
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and decisions), then end your turn.

## W1. Writer Designer: Hammer shape words for `2D`

- **Priority:** Unblocked now (free `13:37`) — closes the last open Step-2 wording row (`words-step-2.md:830`) now that `2D` (`BlockShape`) is merged (~10 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/words-hammer-shapes` from `origin/next-playtest` (`6cfa9a89`, docs only, `[skip ci]`).
- **Sources:** [words-step-2.md](../sandbox/words-step-2.md) (`L32, 830`), [words-step-1.md](../sandbox/words-step-1.md) (`L545`), `game/Assets/Lantern/Rules/Block.cs` (`L65–95`, `BlockShape` values).
- **Build:** add the final Step-2 `item.hammer.card` text and concise player-facing shape names/help lines for every `BlockShape` in `Block.cs:65–95` (Full, Half, floor slopes, ceiling slopes, Platform) in `docs/sandbox/words-step-2.md`, check width fit, and remove `Hammer shapes | 2D` from `## 7. What is still open`.
- **Do not do:** no Step-4 words, no edits to `docs/design.md` or C# code.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and keys added), then end your turn.

## D1. Game Director: review `2R` Night of Lost Things

- **Priority:** Unblocked now (free `13:27`) — `2J` (`ticket-peg.md:413`) and `2I` (`ticket-ask-crumb.md:11`) had Game Director reviews; newly merged `2R` (`#98`) has not (~20 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/review-night-pacing` from `origin/next-playtest` (`6cfa9a89`, docs only, `[skip ci]`).
- **Sources:** [ticket-night-of-lost-things.md](../sandbox/ticket-night-of-lost-things.md) (`L5–9, 122, 294–307`), [events-and-places.md](../sandbox/events-and-places.md), [night-stall.md](../sandbox/night-stall.md), [words-step-2.md](../sandbox/words-step-2.md) (`2R` keys).
- **Build:** review `docs/sandbox/ticket-night-of-lost-things.md` for pacing, readability and multiplayer feel: calm-vs-cross warning clarity, 1-player vs 4-player pair targets & ticket fairness, dead air or sudden overwhelm, and boss-vs-Night handoff (`WaitBoss`). Append a short PASS or ranked MEND section to the ticket (do not reopen settled Producer decisions at `L294–307` unless you find a real player-facing fault).
- **Do not do:** no Step-4 features, no edits to `docs/design.md` or C# code.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and verdict), then end your turn.

## 3a. Sound Composer (Next 1, `2026-12-30`): cut Step-3 trap and Forge-3 clips

- **Priority:** Sound Composer Next 1 upon returning `2026-12-30, 03:00` — turns already-approved file 7 (`7-traps.wav`, Game Director PASS) into game-ready clips for merged `3C.1–2` & `3F.1` (~25 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-3-traps-clips` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md) (format & JSON schema), [sound-direction.md](../sound-direction.md) (file 7 PASS & rule-1 6 dB trap-act dip proof), `tools/compose_world_sounds.py`, `docs/sounds/first-world.json`.
- **Build:** cut all 20 approved file-7 sounds (`pin-organ-*`, `trip-thread-touched`, `spring-plate-*`, `hour-weight-*`, `steam-valve-*`, `popper-mine-*`, `forge-grows`, `iron-bar-done`) into game-level mono 16-bit 22,050 Hz `.wav` clips in `docs/sounds/step-3-traps/` with a machine-checked `docs/sounds/step-3-traps.json` & `docs/sounds/step-3-traps.md`. Also run the `warnings_over` 6 dB trap-act dip proof over Bell music requested at `sound-direction.md:555` and record the measured numbers.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; do not exceed Git LFS/listening budget; no C# edits.
- **Reviewed by:** Producer (or Game Director).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, byte total and measured marks), then end your turn.

## 3b. Sound Composer (Next 2, `2026-12-30`): Step-2 home, shop and boss sounds

- **Priority:** Sound Composer Next 2 upon returning `2026-12-30` — fills the Step-2 gameplay sound gaps explicitly flagged in `docs/sounds/first-world.md:82` and `sound-direction.md` (~30 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-2-home` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md#not-here), [sound-direction.md](../sound-direction.md), [sounds/README.md](../sounds/README.md), [ticket-shop.md](../sandbox/ticket-shop.md), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), `tools/compose_world_sounds.py`.
- **Build:** synthesize & measure `docs/sounds/8-step-2-home.wav` (and add §8 to `docs/sounds/README.md`, keeping the 5 top questions unchanged): doors (open/shut), chest (open/shut), potions (drink), Crumb's buried knock & shop (buy/sell/swap/coin), paint stroke, Nobody Home (shutter slam, Cough, Gust), and `mob-near`. Verify ≥ 7 dB separation from warnings/hurt/Rarity and zero clipping in dense mixes.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; no C# edits; no music yet.
- **Reviewed by:** Producer (or Game Director).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, listening file size and measurements), then end your turn.
