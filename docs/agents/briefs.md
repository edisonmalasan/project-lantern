# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished briefs `2a` (`docs/art-side-lands`) and `m` (`docs/names-step-3`) are removed; `1a` (`feat/shop-live-crumb`) stays until merged. Every brief stands alone, is at most 25 lines, uses **0 extra helpers**, and follows the Producer's rule: **report to the Producer only**.

## 1a. Gameplay Programmer (in work — remove once merged): `#94` slice 5, live Crumb shop seam

- **Priority:** In work on `feat/shop-live-crumb` (`3fa0e981`) — **closes whole ticket `#94`**. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/shop-live-crumb` from `origin/next-playtest` (`503415a4`).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§7 "Who decides", "Slice 5: live Crumb"), [night-stall.md](../sandbox/night-stall.md), `game/Assets/Lantern/Rules/Shops.cs`, `Residents.cs`, [numbers.md](numbers.md).
- **Build:** connect `Shop` to live Crumb (`Resident` room or night-stall position and presence; `TooFar`/`ShopShut` when Crumb walks away, is sent home, or night stall closes; close open counters cleanly when Crumb moves out of reach). Cover Host, Guest, reload and simultaneous move/trade. Add planted mistakes to `shop.toml`.
- **Numbers:** reuse `Shop = 57`, `Counter = 135`, `Resident = 136`, `Messages.Version` 56; for any new number **ask the Producer** (next free `Messages.Version` is **60**).
- **Do not do:** no dish of the day (slice 6, step 4), no Unity/screen code, no changes to `feat/unity-world`.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## 1b. Gameplay or Item Programmer: `#93` slice 6, Nobody Home Fetch and Sit

- **Priority:** Ready once `feat/nobody-furnish` (`8a2da6c1`, count `52225564239`) merges (~30 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/nobody-fetch-sit` from `origin/next-playtest` (after `feat/nobody-furnish` merges).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§6 "Fetch and the chair", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [numbers.md](numbers.md).
- **Build:** tests first, then implement Nobody Home's Fetch cycle and chair `Sit` action (Host-authoritative seat claim, Guest `Sit` request, simultaneous two-player Sit race, knock-off on hit/Gust/leave, Boss Part updates and save/load safety). Add all §6 planted mistakes to the Nobody Home list.
- **Numbers:** use reserved request **`Sit = 63`**, `NobodyPart` **15+**, and `Messages.Version` **58** (after `57` `feat/cactus-pricks`, [numbers.md](numbers.md)).
- **Do not do:** no house conversion / House furniture / Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** Lead Programmer or Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## 2R. Game Designer: ticket spec for `2R` The Night of Lost Things

- **Priority:** Unblocked now (Game Designer is free) — fills the only missing Step-2 rules spec (`2R` has no ticket file or GitHub issue and blocks `2S`, `3T`, `3M`, `3E`), ~25 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/ticket-night-of-lost-things` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [step-2.md](../sandbox/step-2.md) (row `2R`), [events-and-places.md](../sandbox/events-and-places.md), [night-stall.md](../sandbox/night-stall.md), [ticket-boot.md](../sandbox/ticket-boot.md), [words-step-2.md](../sandbox/words-step-2.md), [screens-two.md](../sandbox/screens-two.md), [numbers.md](numbers.md).
- **Build:** write `docs/sandbox/ticket-night-of-lost-things.md` matching `ticket-shop.md` / `ticket-postman.md`: exact rules for starting/ending the Night, twin pair spawning & pairing, calm vs cross transitions, Cross Boot & ticket rewards (matching `ticket-boot.md` §`2S-4`), Host/Guest wire & save fields (propose any needed numbers without claiming them), slice-by-slice build plan, and planted-mistake list.
- **Do not do:** do not edit `docs/design.md`, `docs/STATE.md` or C# code; no step-4 features.
- **Reviewed by:** Producer (and Lead Programmer for Host/wire checks).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit, open questions), then end your turn.

## U1. UI/UX Designer: finish `wip/screens-three-final-words`

- **Priority:** Unblocked now (resumed at `13:20`) — finishes the saved Step-3 wireframe wording sync & PNG re-renders (~20 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/screens-three-final-words` from `origin/wip/screens-three-final-words` (`b83a0569`), updated with `origin/next-playtest` (`503415a4`) (docs/pictures only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (including merged Brewing Shelf keys `925b946f`), [screens-three.md](../sandbox/screens-three.md), `docs/sandbox/look/step-3/*.mjs`, `tools/screens_check.py`.
- **Build:** finish replacing remaining draft strings in `docs/sandbox/screens-three.md` and `docs/sandbox/look/step-3/*.mjs` with final `words-step-3.md` strings, re-render only the affected Step-3 PNGs, confirm box fit at 1280 × 720 and 1920 × 1080, OKLab ≥ 8 vs danger colours, and `tools/screens_check.py` 0 faults.
- **Do not do:** no layout redesigns, no rule changes, no Step-4 screens, no edits to `docs/design.md`.
- **Reviewed by:** Producer (and Game Designer / Writer if needed).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs/pictures only with `[skip ci]`; never `git fetch --depth`; no subagents; no background server left running; push every small step; do not merge; **report to the Producer only** (branch, commit and check results), then end your turn.

## 2b. Art Director (in work): Step-2 bosses and Step-3 traps art brief

- **Priority:** In work — gives Artist & painter approved part-cut & warning specs for `#93`, `#74` and `3C.3–6`. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/art-bosses-traps` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [traps.md](../design-system/traps.md), [living-world.md](../sandbox/living-world.md#6-traps), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), [creatures-meadow.md](../sandbox/creatures-meadow.md), [painted.md](../design-system/painted.md), [style.md](../design-system/style.md).
- **Build:** write `docs/design-system/painted-bosses-and-traps.md` specifying silhouettes, warning-colour rules (OKLab ≥ 8 vs Slam/Sweep/Toll/Snare), pivots and BC7 part-cut lists for Nobody Home (`#93`), Great-Uncle Gulp (`#74`), and the 4 remaining Step-3 trap families (`Spring plate`, `Hour weight`, `Steam valve`, `Popper mine`).
- **Do not do:** no copying into `game/Assets/Lantern/Resources/`, no edits to `docs/design.md`.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and open questions), then end your turn.

## 3a. Sound Composer (Next 1, `2026-12-30`): cut Step-3 trap and Forge-3 clips

- **Priority:** Sound Composer Next 1 upon returning `2026-12-30, 03:00` — turns already-approved file 7 (`7-traps.wav`, Game Director PASS) into game-ready clips for merged `3C.1–2` & `3F.1` (~25 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-3-traps-clips` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md) (format & JSON schema), [sound-direction.md](../sound-direction.md) (file 7 PASS & rule-1 6 dB trap-act dip proof), `tools/compose_world_sounds.py`, `docs/sounds/first-world.json`.
- **Build:** cut all 20 approved file-7 sounds (`pin-organ-*`, `trip-thread-touched`, `spring-plate-*`, `hour-weight-*`, `steam-valve-*`, `popper-mine-*`, `forge-grows`, `iron-bar-done`) into game-level mono 16-bit 22,050 Hz `.wav` clips in `docs/sounds/step-3-traps/` with a machine-checked `docs/sounds/step-3-traps.json` & `docs/sounds/step-3-traps.md`. Also run the `warnings_over` 6 dB trap-act dip proof over Bell music requested at `sound-direction.md:555` and record the measured numbers.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; do not exceed Git LFS/listening budget; no C# edits.
- **Reviewed by:** Producer (or Game Director once resumed).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, byte total and measured marks), then end your turn.

## 3b. Sound Composer (Next 2, `2026-12-30`): Step-2 home, shop and boss sounds

- **Priority:** Sound Composer Next 2 upon returning `2026-12-30` — fills the Step-2 gameplay sound gaps explicitly flagged in `docs/sounds/first-world.md:82` and `sound-direction.md` (~30 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-2-home` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md#not-here), [sound-direction.md](../sound-direction.md), [sounds/README.md](../sounds/README.md), [ticket-shop.md](../sandbox/ticket-shop.md), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), `tools/compose_world_sounds.py`.
- **Build:** synthesize & measure `docs/sounds/8-step-2-home.wav` (and add §8 to `docs/sounds/README.md`, keeping the 5 top questions unchanged): doors (open/shut), chest (open/shut), potions (drink), Crumb's buried knock & shop (buy/sell/swap/coin), paint stroke, Nobody Home (shutter slam, Cough, Gust), and `mob-near`. Verify ≥ 7 dB separation from warnings/hurt/Rarity and zero clipping in dense mixes.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/Audio/` before the user listens; no C# edits; no music yet.
- **Reviewed by:** Producer (or Game Director once resumed).
- **Standing rules:** no Unity, no `dotnet` on this PC; sound/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, listening file size and measurements), then end your turn.
