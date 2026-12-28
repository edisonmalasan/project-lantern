# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished briefs (`U2`, `A1`, `A2`, `P1`, `P2`, `G1`, `W1`, `D1`) are removed. Holds ready Step-1–3 briefs for free roles and next code pickups, exact cold-pickup handoffs for every paused role (all 8), and Sound Composer's two briefs for `2026-12-30`. Every brief stands alone, is at most 25 lines, uses 0 extra helpers, and follows the Producer's rule: **report to the Producer only**.

## P3. Next free programmer: Accessory places `3H.1` (`HideWear` 204)

- **Priority:** Standalone Step-3 rules slice once Step-2 code pickups are covered, ~35 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** new branch `feat/accessory-places` from `origin/next-playtest` (`9103a643`).
- **Sources:** [ticket-accessory-places.md](../sandbox/ticket-accessory-places.md), [numbers.md](numbers.md) (Request `HideWear = 204`; take next free `Messages.Version` & `SaveFile.Version` at merge).
- **Build:** implement `3H.1` per `ticket-accessory-places.md` (three Accessory places, show/hide via `HideWear = 204`, same-kind duplicate rule, save/load, tests and planted mistakes), verify `--fits` and `.meta` files, and turn `rules.yml` green on Linux & Windows.
- **Do not do:** no Unity UI, no Step-4 slots, no edits to `docs/design.md` or `words-step-3.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run ID and breaks list), then end your turn.

## Cold-pickup briefs for paused roles

Every paused role is listed below with its exact branch, head commit, and unfinished work so another worker can pick it up cold. All standing rules apply (no Unity, no `dotnet`, never `git fetch --depth`, no subagents, `[skip ci]` on docs/art, do not merge, **report to the Producer only**).

### Paused — Lead Programmer

- **Branch & head:** `origin/feat/nobody-house-won` at `534f62a7` (`#93` `2L-7` house conversion, branched off `feat/nobody-fetch-sit` `93fbc0ae`; `rules` `52236691820` green). Also owns keeping `origin/feat/unity-world` (`3aed95f6`, `Messages 55`, green `52224604763`) synced with `origin/next-playtest` (`9103a643`, `Messages 59`).
- **Left unfinished:** verify/complete `2L-7` planted mistakes, merge `origin/next-playtest` once `feat/nobody-fetch-sit` (`93fbc0ae`) lands, pass Linux & Windows `rules`, and hand off for review + count; then build `2L-8` (`Items 154–161`, closing `#93`). See [Brief P2](#p2-next-free-programmer-finish-nobody-home-2l-7-and-2l-8-93-featnobody-house-won). **Report to the Producer only.**

### Paused — Item Programmer

- **Branch & head:** `origin/feat/camel-spit` at `751ee148` (`#91` Camel Spit, `Messages 65`; `rules` `52240458417` red). *(Earlier branch `origin/feat/thigh-bone` `d2af2ea0` is already finished, Producer PASS, and queued in count `52244521437`.)*
- **Left unfinished:** 4 code commits + 1 test commit (`a2aa6ba3`..`751ee148`) are pushed, but `rules` `52240458417` failed; fix the failure, merge `origin/next-playtest` (`9103a643`), finish remaining Camel Spit slices/planted mistakes per `ticket-land-weapons.md`, pass Linux & Windows `rules`, and hand off. See [Brief P1](#p1-next-free-programmer-finish-camel-spit-91-featcamel-spit). **Report to the Producer only.**

### Next free place: Writer Designer, two mends of the Lost Postman's Night (#96, slice 6)

Branch `feat/postman-night` from `ba651cbe`. The Lead Programmer's review, failing test first for each:

1. **Someone fallen or idle takes a turn through somebody else.** `WorldHost.NightPostman.cs:35-49` asks of the chosen player only `Seen` and `MayMeet`; `NightPostman.cs:41-49` takes the columns round that player, but `MobSpawning.cs:141-148` accepts any active player within 24 by 14. Repro: `WorldNightPostmanTests.cs:367-375` with `Opens(165, 205)` and the lethal hit still at 59.5: the first player is down, the second 87 Blocks from the stall, and he appears near the second on the first one's turn. Every screen stays a veto, but the chosen player must stand, be active and be near enough to that Spot themself. Test that nobody comes, then bring the second player into range and check the look one second later.
2. **A burn that kills him on the first Bright step pays the Night's odds and destroys a carried letter.** The clock moves before `Tick` (`WorldSession.Host.cs:111-115`), and letters and fires run before `StepNight` (`WorldHost.cs:488-507`, `WorldHost.Burning.cs:71-98`, `WorldHost.Mobs.cs:59-71,191-192`, `WorldHost.LostLetter.cs:151-157`). He must go before any damage of that step. Test: 1 health and a burn due then, 24 misses and the highest roll, a friend carrying: `TakenAway`, no roll for a win, the delivery still alive. `WorldPostmanCarryTests.cs:834-845` has a burning follower ready.
3. **The missing test for `KeepsMobsOut`:** move the filter of candidates out of the spawn path into a method of its own that the path uses, and give it two Spots as in `WorldNobodyHomeTests.cs:380-388`, 12 inside and -3 outside. Both pass before `Comes(1, 9)`, only the outer one during the fight.

One planted mistake for each, in `postman-night.toml`.

### Artist and Animator

- **In work:** `art/lost-things`: the five lost things, their stitch marks, the cross boot and umbrella ([plan](../design-system/painted-step-2-npcs.md), #98). Then the Lost Postman (#96) and Peg (#99) from the same plan.
- **After those:** things that stand in the World without a picture of their own: boat, apple tree, dinner bell, practice dummy, lamp post, empty plot, signpost, memory lamp. The traps of step 3 are drawn and passed.

### Paused — UI/UX Designer

- **Branch & head:** **none** (`docs/screens-three-final-words` `a339562a` and `docs/screens-two-night` `6ba2daea` are merged; old `origin/wip/screens-three-final-words` `b83a0569` is superseded and can be ignored).
- **Left unfinished:** nothing unfinished on a branch. Next UI work (`first-world-shell-ui.md` live 720p checks, Bag screen `#45`) waits for a running Unity. **Report to the Producer only.**

### Paused — Game Director

- **Branch & head:** **none** (`docs/review-night-pacing` `ec3ac943` is merged and its five cures were folded in `fb427527`).
- **Left unfinished:** nothing unfinished on a branch. Ready on return for future Step-3/Unity playtest or pacing reviews. **Report to the Producer only.**

### Paused — Sound Composer (until `2026-12-30, 03:00`)

- **Branch & head:** **none** (listening files 1–7 and `docs/sounds/first-world/` clips are merged).
- **Left unfinished:** nothing unfinished on a branch. Ready on `2026-12-30` to start [Brief 3a](#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) and [Brief 3b](#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds). **Report to the Producer only.**

### Paused — QA Tester

- **Branch & head:** **none**.
- **Left unfinished:** nothing unfinished on a branch. Ready on return for independent code reviews and Unity `D1–D2` playtests ([first-unity-playtest.md](../sandbox/first-unity-playtest.md)). **Report to the Producer only.**

### Paused — Marketing

- **Branch & head:** **none** (`docs/names-step-3` was completed by the Writer and merged `7be5a42e`).
- **Left unfinished:** nothing unfinished on a branch; no unsearched Step-2/3 names right now. **Report to the Producer only.**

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
