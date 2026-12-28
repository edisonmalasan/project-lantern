# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Full briefs for the **top four ranked free-role jobs** sit first (step 2 & 3 only, decision 76: no step-4 tickets), followed by extra-worker brief `b` and Marketing's blocked brief `m`. Every brief stands alone, is at most 25 lines, states second-helper RAM cost, and follows the Producer's rule: **report to the Producer only**.

## 1. Gameplay Programmer: `#93` slice 5, Nobody Home furnishing clocks

- **Priority:** Rank 1 — unblocked now (`codex_3`, takes over from stopped Item Programmer), advances `#93` with zero clash against Lead's `feat/shop-take-back`, ~30 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [later-slices.md](later-slices.md), [numbers.md](numbers.md).
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `later-slices.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages ([numbers.md](numbers.md)); if any new `Messages.Version` or part kind number is needed, **ask the Producer** (next free `Messages.Version` is **57**).
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** Lead Programmer (Producer will start the reviewer).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## 2. Art Director: visual review of merged bag and step-2 UI icons

- **Priority:** Rank 2 — unblocked now (`antigravity_3`), closes visual sign-off on the Artist's two merged UI sheets while raster painting waits for `codex`, ~15 min. **Second helper:** **No (0 extra helpers — do not start the painter while `codex` is out of credits).**
- **Branch & base:** `docs/art-ui-verdict` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** merged `art/audition-bag-icons` (`3b711ef4`: `docs/design-system/pictures/audition-icons.png`, `art/first-world/icons-painted.png`), merged `art/step-2-ui-icons` (`8b5a7f59`: `docs/design-system/pictures/step-2-ui.png`, `art/first-world/step-2-ui.png`), unmerged `origin/art/warning-tint-rule` (`8a1edfd7`), [first-world-sheets.md](../design-system/first-world-sheets.md), [style.md](../design-system/style.md).
- **Build:**
  1. Visually inspect the 14 painted bag icons (`audition-icons.png`, `icons-painted.png`) under Wick/Reed/Tallow/Glim at full health & last flame (OKLab ≥ 8 on `#111c28`, Silhouette & Silksong ink consistency).
  2. Visually inspect the 36 drawn step-2 UI cuts (`step-2-ui.png`, `art/first-world/step-2-ui.png`: 8 room checks full/broken, umbrella face, 15 patterned paints, 4 built back walls) at 720p & 32 px.
  3. Record PASS or concrete mends in `docs/design-system/first-world-sheets.md` (and say whether `origin/art/warning-tint-rule` `8a1edfd7` should merge or close).
- **Numbers:** no Item, message or version numbers touched.
- **Do not do:** no raster painting (`codex` is out of credits), no copying into `game/Assets/Lantern/Resources/`, no edits to `docs/design.md`.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit and verdict), then end your turn.

## 3. Game Designer: reconcile outdated Biome and Hem design pages

- **Priority:** Rank 3 — unblocked now (`antigravity_3`), stops programmers and writers reading retired Biomes and pre-Decision-75 Hem timing, ~25 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/reconcile-biomes-hem` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [variety.md](../sandbox/variety.md), [lands.md](../sandbox/lands.md), [step-3.md](../sandbox/step-3.md) (Decision 75 Q2), [decisions.md](../decisions.md), `game/Assets/Lantern/Rules/ObjectType.cs`, and the audit list in [roster.md](roster.md#pages-contradicting-what-is-built-or-decided-audited-0936-not-mended-here).
- **Build:** update the live design pages that contradict `variety.md`/`lands.md` and Decision 75:
  1. `docs/sandbox/living-world.md` (`L35–42, 50, 68–76, 163–164, 192–193, 206, 208`), `docs/sandbox/gear-and-growing.md` (`L207–218`), `docs/sandbox/roadmap.md` (`L137, 154`), `docs/sandbox/seeds.md` (`L100, 213, 247, 307`), and `docs/sandbox/world.md` (`L98–99, 111, 284, 311, 316, 388`): replace retired `Lamp Streets`, `Sunk Streets`, `Frost Yard`, `Salt Flats`, `Wild Glasshouse` with the live land names (or add a clear superseded banner where a page is an older pre-variety plan).
  2. `docs/sandbox/crafting-and-home.md` (`L210, 305, 788–813, 881, 903`): align Hem's arrival & stock with Decision 75 Q2 (step 3 after first Night of Lost Things for moth thread, dyes in step 4) and update the retired Biome names in the material table.
  3. Give a one-line ruling for `#81`: keep **birch** (to add in `ObjectType.cs`) or drop it from `#81`.
- **Numbers:** no Item, Mob, Object or message numbers changed.
- **Do not do:** do not edit `docs/design.md`, `docs/decisions.md`, `docs/STATE.md` or step-4 tickets; keep all anchors intact.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit, birch ruling), then end your turn.

## 4. Game Director: reconcile playtest, pacing and sound-status pages

- **Priority:** Rank 4 — unblocked now (`antigravity_6`, separate account), brings playtest, pacing and sound status in line with Decision 31, `feat/feel-world-2` and `feat/unity-world`, ~20 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/reconcile-playtest-sounds` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [goal.md](../goal.md), [decisions.md](../decisions.md) (Decision 31), [first-playtest-world.md](../sandbox/first-playtest-world.md), [first-world-pacing.md](../sandbox/first-world-pacing.md), [sounds/first-world.md](../sounds/first-world.md), [playtest.md](../playtest.md), [playtest-sheet.md](../playtest-sheet.md), `origin/feat/unity-world` (`bde28584`).
- **Build:**
  1. `docs/playtest.md` (`L3, 36, 59–66`) & `docs/playtest-sheet.md` (`L5, 57`): mark them clearly as the Step-0 boss playtest and align the gate with Decision 31 & `goal.md` (QA tests, not three pairs of friends; user plays the finished game; point evening-1 World sessions to `first-unity-playtest.md`).
  2. `docs/sandbox/first-world-pacing.md` (`L14, 17, 25–26`): update the minute-by-minute table and dead-air summary so they reflect the 4 merged `feat/feel-world-2` changes (sky-swing return line, minute-1 perch, deep pocket under Cellar 10, Cellar 10 entry light).
  3. `docs/sounds/first-world.md` (`L64–79`): update *"What the code cannot tell yet"* and *"Not here"* to match what is now built on `feat/friend-digs`, `feat/world-cues` and `feat/unity-world` (`bde28584`, `WorldSound` wired; uncompiled in Unity).
- **Do not do:** do not edit `docs/design.md`, `docs/sandbox/first-unity-playtest.md` (Level Designer is rewriting it), audio files or C# code; keep all anchors intact.
- **Reviewed by:** Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; verify all links; push every small step; do not merge; **report to the Producer only** (branch, commit, open items), then end your turn.

## b. Extra / Gameplay Programmer (next): 3f.1, Orchard spreading rules (round one)

- **Order:** After Brief 1 (and after `#94` slice 5 once Lead finishes slice 4), ~30 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** Lead Programmer (Producer will start the reviewer).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; **report to the Producer only** (branch, commit, run id and open items), then end your turn.

## m. Marketing: search three new step-3 trap names (blocked by account)

- **Priority:** **Blocked by account (`antigravity_4` switched off; ready the moment user restores or switches account per `goal.md` rule 7)**, ~10 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/names-step-3` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (traps section), [names-step-2.md](../research/names-step-2.md) (format to match).
- **Build:** search publicly for **Pin organ**, **Hour weight**, and **Popper mine** to check whether any is taken by a game, an item/skill/trap in a known game, or a game/software trademark. Plain everyday words are fine; flag only clear conflicts. Write a short table (`name`, `found`, `link`, `keep or change`) in `docs/research/names-step-3.md`.
- **Do not do:** public web search only; name neither us nor the project; sign up for nothing; do not edit `docs/design.md`.
- **Reviewed by:** Producer (and Writer Designer when started by Producer).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push with `[skip ci]`; do not merge; **report to the Producer only** (branch, commit and any conflict in 2 lines), then end your turn.
