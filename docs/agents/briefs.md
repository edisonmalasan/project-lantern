# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/merged briefs and in-work `feat/crumb-return` (`#92` `2G-5`) are removed. Full briefs for the **top four ranked free-role jobs** sit first (step 2 & 3 only, decision 76: no step-4 tickets), followed by extra-worker briefs `b` & `c` and Marketing's blocked brief `m`. Every brief stands alone, is at most 25 lines, and states whether it needs a second helper (memory is ~1.1 GB free).

## 1. Item Programmer: `#94` slice 3, Crumb's shop swap

- **Priority:** Rank 1 — unblocked now (`codex`), moves `#94` toward closing a whole step-2 ticket (~25 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/shop-swap` from `origin/next-playtest` (`merge/shop-counter` slices 1–2 are merged there at `19b8a2c1`).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§4 "The swap", §7 "Who decides", "Slice 3: the swap"), [later-slices.md](later-slices.md), [numbers.md](numbers.md).
- **Build:** tests first, then implement the Swap action of `Shop` (3 of one non-boss, non-Quest `ItemGroup.Material` from one bag slot → 1 of another same-or-lower-stage material in `SavedCharacter.Known`; take 3 first so a full bag fits; no coins or "Just sold" row; cover Host's own player and Guest). Also apply **both slice-3 notes in `later-slices.md`**: (1) a sale asks again who stands there (today only opening does), and (2) reuse `Bag.Holds`, do not write it a second time. Add planted mistakes to the shop list.
- **Numbers:** reuse merged shop message numbers (`Shop = 57`, `Counter = 135`, `Messages.Version` 53, World file 15, `KnownKinds` 5); if any new message, refusal or version number is needed, **ask the Producer** (next free `Messages.Version` is **57**).
- **Do not do:** no Take back / 60 s close timers (slice 4), no live Crumb seam (slice 5), no dish of the day (slice 6, step 4), no Unity/screen code.
- **Reviewed by:** Lead Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## 2. Art Director: review audition icons and paint Field stone in moss

- **Priority:** Rank 2 — unblocked now (`antigravity_3`), ~10 min review + ~25 min paint. **Second helper:** **No (0 helpers)** for the review part; **Yes (1 `codex` painter helper)** for Field stone — run only the review if free RAM is near 1 GB.
- **Branch & base:** `art/field-stone-repaint` from `origin/next-playtest` (art/docs only, `[skip ci]`).
- **Sources:** merged `art/audition-bag-icons` (`3b711ef4`: `docs/design-system/pictures/audition-icons.png`, `art/first-world/icons-painted.png`), unmerged `origin/art/warning-tint-rule` (`8a1edfd7`), [painted-meadow.md](../design-system/painted-meadow.md#2-field-stone-in-moss-repaint-of-meadow-sheet-3--seen-under-every-foot-from-minute-0), [style.md](../design-system/style.md), [painted.md](../design-system/painted.md#tint-the-part-keep-the-ink), `docs/design-system/tools/meadow-ground.mjs`.
- **Build:**
  1. **Visual sign-off (0 helpers):** inspect merged `audition-icons.png` & `icons-painted.png` under Wick/Reed/Tallow/Glim at full health & last flame (OKLab ≥ 8 on `#111c28`) and report PASS or mends; also say whether `art/warning-tint-rule` (`8a1edfd7`) should merge or close.
  2. **Field stone in moss (Meadow sheet 3 repaint — 1 `codex` helper, only if > 1 GB RAM free):** generate the 1254 × 1254 seamless rock-in-moss filling (at most 3 tries), close with `meadow-ground.mjs` (`94` px overlap, `1160 × 1160` BC7 sides-by-4), verify seams across 3 repeats and 66 light levels (OKLab ≥ 8), and record verdict + files in `docs/design-system/painted-meadow.md`.
- **Numbers:** no Item, message or version numbers touched.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/`, do not edit `docs/design.md`, no outside names/images in prompts.
- **Reviewed by:** Producer (and Artist for `first-world.json` pass-2 wiring).
- **Standing rules:** no Unity, no `dotnet` on this PC; art/docs only with `[skip ci]`; never `git fetch --depth`; push every small step; do not merge; report branch, commit and verdict to Producer and Assistant Producer, then end your turn.

## 3. Artist and Animator: step-2 UI pictures for `screens-two.md`

- **Priority:** Rank 3 — unblocked now (`codex_2`), closes the remaining step-2 UI art for `#90` (rooms) and `#95` (paint), ~25 min. **Second helper:** **No (0 extra helpers; scripted art only).**
- **Branch & base:** `art/step-2-ui-icons` from `origin/next-playtest` (art/docs only, `[skip ci]`).
- **Sources:** [screens-two.md](../sandbox/screens-two.md) ("What the door tells you", "Making a character", "Paint" / "For others": 8 door-card icons, umbrella face, 15 paint colour patches, 4 built-wall swatches), [machines-and-building.md](../sandbox/machines-and-building.md#paint-step-2-coatings-step-5), [first-world-sheets.md](../design-system/first-world-sheets.md), [unity-pictures.md](../design-system/unity-pictures.md), `docs/design-system/tools/first-world.mjs`.
- **Build:** draw by script in the approved flat-plane dark-ink style (OKLab ≥ 8 vs Slam/Sweep/Toll/Snare on `deep` `#111c28` and sky): (1) the 8 door-card room check icons (`#90`), (2) the umbrella face badge, (3) the 15 step-2 paint colour patches (`#95`), and (4) the 4 built back-wall swatches (stone, timber, brick, glass). Pack into a BC7-ready multiple-of-4 sheet (`docs/design-system/art/first-world/step-2-ui.png` + list JSON), register in `first-world.json` (`ownLight: true`, `signs 6`) and `unity-pictures.md`, render one contact proof, and pass `node docs/design-system/tools/first-world.mjs check`.
- **Numbers:** no Item, message or version numbers changed.
- **Do not do:** no raster painting, no copying into `game/Assets/Lantern/Resources/`, no Step-3/4 UI art, no `docs/design.md` edits.
- **Reviewed by:** Art Director (visual & colour check), UI/UX Designer (card fit), Lead Programmer (`first-world.json`).
- **Standing rules:** no Unity, no `dotnet` on this PC; art/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and check counts to Producer and Assistant Producer, then end your turn.

## 4. UI/UX Designer: sync step-3 wireframes with final `words-step-3.md`

- **Priority:** Rank 4 — unblocked now (`codex`), removes draft wording from Step-3 screen pictures after `words-step-3.md` & mends (`655437aa`) merged, ~20 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/screens-three-final-words` from `origin/next-playtest` (docs/pictures only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (39 reworded keys, 4 dropped keys, 3 potions, 5 trap-placement refusal lines, Sunk City), [screens-three.md](../sandbox/screens-three.md), `docs/sandbox/look/step-3/*.mjs`, `tools/screens_check.py`.
- **Build:** replace the draft text strings in `docs/sandbox/screens-three.md` (and remove the 4 dropped draft keys `map.pin_full_personal`, `map.pin_full_world`, `drink.wait.one`, `shelf.wrong` where superseded) and in `docs/sandbox/look/step-3/*.mjs` with the exact approved strings from `words-step-3.md`; re-render only the affected Step-3 PNGs so no screen picture shows stale draft copy; verify every text fits its box (≤ 60 chars, no clipping at 1280 × 720 and 1920 × 1080), OKLab ≥ 8 vs danger colours, and `tools/screens_check.py` passes with 0 faults.
- **Numbers:** no Item, message or version numbers changed.
- **Do not do:** no layout redesigns, no rule changes, no Step-4 screens, no edits to `words-step-3.md` or `docs/design.md`.
- **Reviewed by:** Game Designer, Writer Designer (or Producer).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs/pictures only with `[skip ci]`; never `git fetch --depth`; no subagents; no background server left running; push every small step; do not merge; report branch, commit and check results to Producer and Assistant Producer, then end your turn.

## b. Extra worker: 3f.1, Orchard spreading rules (round one)

- **Order:** Rank 5 (~30 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** Lead Programmer, Item Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## c. Extra worker (Nobody Home): `#93` slice 5, furnishing clocks

- **Order:** Rank 6 (~30 min). **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [later-slices.md](later-slices.md).
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `later-slices.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages ([numbers.md](numbers.md)); for any new `Messages.Version` or part kind number, **ask the Producer** (next free `Messages.Version` is **57**).
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** Lead Programmer, Item Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## m. Marketing: search three new step-3 trap names (blocked by account)

- **Priority:** **Blocked by account (`antigravity_4` switched off; ready to send the moment user restores or switches account per `goal.md` rule 7)**, ~10 min. **Second helper:** **No (0 extra helpers).**
- **Branch & base:** `docs/names-step-3` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (traps section), [names-step-2.md](../research/names-step-2.md) (format to match).
- **Build:** search publicly for **Pin organ**, **Hour weight**, and **Popper mine** to check whether any is taken by a game, an item/skill/trap in a known game, or a game/software trademark. Plain everyday words are fine; flag only clear conflicts. Write a short table (`name`, `found`, `link`, `keep or change`) in `docs/research/names-step-3.md`.
- **Do not do:** public web search only; name neither us nor the project; sign up for nothing; do not edit `docs/design.md`.
- **Reviewed by:** Producer, Writer Designer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push with `[skip ci]`; do not merge; report branch, commit and any conflict in 2 lines to Producer and Assistant Producer, then end your turn.
