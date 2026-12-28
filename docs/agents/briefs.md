# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Holds the next two ready Step-2/3 jobs for each working or returning role that has real unblocked work (Game Designer, Level Designer and Writer Designer have **nothing unblocked** for steps 2–3 right now; Marketing's paused brief `m` stays at the end). Every brief stands alone, is at most 25 lines, uses **0 extra helpers**, and follows the Producer's rule: **report to the Producer only**.

## 1a. Gameplay Programmer (Next 1): `#94` slice 5, live Crumb shop seam

- **Priority:** Gameplay Next 1 — **closes whole ticket `#94`** (~25 min). Starts once `feat/shop-take-back` (`0f44c897`, slices 3+4) merges into `next-playtest`. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/shop-live-crumb` from `origin/next-playtest` (after `feat/shop-take-back` merges).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§7 "Who decides", "Slice 5: live Crumb"), [night-stall.md](../sandbox/night-stall.md), `game/Assets/Lantern/Rules/Shops.cs`, `Residents.cs`, [numbers.md](numbers.md).
- **Build:** tests first, then connect `Shop` to the live Crumb `Resident` (open, buy, sell, swap and take back check Crumb's actual room or night-stall position and live presence; return `TooFar` / `ShopShut` if Crumb walked away, was sent home, or night stall closed; close open counters cleanly when Crumb moves out of reach). Cover Host's own player, Guest, reload and simultaneous move/trade. Add planted mistakes to `shop.toml`.
- **Numbers:** reuse existing shop and Resident numbers (`Shop = 57`, `Counter = 135`, `Resident = 136`); if any new message, refusal or version number is needed, **ask the Producer** (next free `Messages.Version` is **57**).
- **Do not do:** no dish of the day (slice 6, step 4), no Unity/screen code, no changes to `feat/unity-world`.
- **Reviewed by:** Producer (while Lead & QA are paused).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## 1b. Gameplay Programmer (Next 2): `#93` slice 6, Nobody Home Fetch and Sit

- **Priority:** Gameplay Next 2 — advances `#93` right after `feat/nobody-furnish` (`8a2da6c1`, slice 5) merges (~30 min). *(If waiting on `shop-take-back` and `nobody-furnish` counts, `#81` cactus pricking from [lands-table.md](../sandbox/lands-table.md#what-grows-in-the-whitewood-and-the-singing-dunes-exactly) is a ~15-min standalone closer for `#81`.)* **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/nobody-fetch-sit` from `origin/next-playtest` (after `feat/nobody-furnish` merges).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§6 "Fetch and the chair", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [numbers.md](numbers.md).
- **Build:** tests first, then implement Nobody Home's Fetch cycle and chair `Sit` action (Host-authoritative seat claim, Guest `Sit` request, simultaneous two-player Sit race, knock-off on hit/Gust/leave, Boss Part updates and save/load safety). Add all §6 planted mistakes to the Nobody Home list.
- **Numbers:** use reserved request **`Sit = 63`** and `NobodyPart` **15+** ([numbers.md](numbers.md)); **ask the Producer** for the `Messages.Version` bump (next free is **57**, after `feat/crumb-return` `56`).
- **Do not do:** no house conversion / House furniture / Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## 2a. Art Director (Next 1): Step-2 Whitewood and Dunes art brief

- **Priority:** Art Director Next 1 — unblocked now, gives Artist & painter ready art specs for `#81` and Step-2 side lands the moment they resume (~25 min). **Second helper:** **No (0 extra helpers — painting is paused).**
- **Branch & base:** `docs/art-side-lands` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [lands-look.md](../sandbox/lands-look.md), [lands-table.md](../sandbox/lands-table.md), [painted-meadow.md](../design-system/painted-meadow.md), [style.md](../design-system/style.md), [painted.md](../design-system/painted.md), `docs/design-system/plain-blocks.json`.
- **Build:** write `docs/design-system/painted-side-lands.md` matching `painted-meadow.md`'s structure for **Whitewood** (snow, frozen soil, bare ice with clear gleam, fir — sole playable tree per `#81` birch ruling, frost mint, far frozen waterfall) and **Singing Dunes** (sand, packed sand, sandstone, cut sandstone, palm, 1 × 3 cactus, saltwort). Specify exact hex palettes, OKLab ≥ 8 separation vs Slam/Sweep/Toll/Snare (no white-out snow or washed-out sand), 1254 × 1254 / BC7 multiple-of-4 sheet plan, night-lighting rules, and painting prompts for ground + first two Mobs (`FrostGulp`, `SandGulp`).
- **Numbers:** no Item, Mob, Object or message numbers changed.
- **Do not do:** no raster painting, no copying into `game/Assets/Lantern/Resources/`, no edits to `docs/design.md`, no outside names/images in prompts.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and open questions), then end your turn.

## 2b. Art Director (Next 2): Step-2 bosses and Step-3 traps art brief

- **Priority:** Art Director Next 2 — unblocked now, gives Artist & painter approved part-cut & warning specs for `#93`, `#74` and `3C.3–6` (~25 min). **Second helper:** **No (0 extra helpers — painting is paused).**
- **Branch & base:** `docs/art-bosses-traps` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [traps.md](../design-system/traps.md) (Pin organ & Trip thread model), [living-world.md](../sandbox/living-world.md#6-traps), [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md), [creatures-meadow.md](../sandbox/creatures-meadow.md), [painted.md](../design-system/painted.md), [style.md](../design-system/style.md).
- **Build:** write `docs/design-system/painted-bosses-and-traps.md` specifying silhouettes, warning-colour rules (fivefold readability, OKLab ≥ 8 vs Slam/Sweep/Toll/Snare), pivots, and BC7 part-cut lists for: (1) **Nobody Home (`#93`)** (cottage body, shutters, stove mouth, glow/counted/tipped states, House furniture); (2) **Great-Uncle Gulp (`#74`)** (body, garden cap, 4 weapons); and (3) the **4 remaining Step-3 trap families** (`Spring plate`, `Hour weight`, `Steam valve`, `Popper mine`), matching `traps.md`'s 160 px/Block drawn spec and 2 s glint rule.
- **Numbers:** no Item, Mob, Object or message numbers changed.
- **Do not do:** no raster painting, no copying into `game/Assets/Lantern/Resources/`, no edits to `docs/design.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit and open questions), then end your turn.

## 3a. Sound Composer (Next 1, `2026-12-30`): cut Step-3 trap and Forge-3 clips

- **Priority:** Sound Composer Next 1 upon returning `2026-12-30, 03:00` — turns already-approved file 7 (`7-traps.wav`, Game Director PASS) into game-ready clips for merged `3C.1–2` & `3F.1` (~25 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `sound/step-3-traps-clips` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [sounds/first-world.md](../sounds/first-world.md) (format & JSON schema), [sound-direction.md](../sound-direction.md#L530-L559) (file 7 PASS & rule-1 6 dB trap-act dip proof), `tools/compose_world_sounds.py`, `docs/sounds/first-world.json`.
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

## m. Marketing: search three new step-3 trap names (paused)

- **Priority:** Paused — ready the moment Marketing resumes (~10 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/names-step-3` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (traps section), [names-step-2.md](../research/names-step-2.md) (format to match).
- **Build:** search publicly for **Pin organ**, **Hour weight**, and **Popper mine** to check whether any is taken by a game, an item/skill/trap in a known game, or a game/software trademark. Plain everyday words are fine; flag only clear conflicts. Write a short table (`name`, `found`, `link`, `keep or change`) in `docs/research/names-step-3.md`.
- **Do not do:** public web search only; name neither us nor the project; sign up for nothing; do not edit `docs/design.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push with `[skip ci]`; do not merge; **report to the Producer only** (branch, commit and any conflict in 2 lines), then end your turn.
