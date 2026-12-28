# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/merged briefs (`a`, `f`, `g`, `h`, `i`, `j`, old `2`, old `3`) are deleted; old `1` (UI/UX) is in work now. Full briefs for the **top four ranked idle-role jobs** sit first; extra-worker briefs `b`, `e`, `d`, `c` follow. Every brief stands alone and is at most 25 lines.

## 1. Item Programmer: independent review of U4b `feat/plain-looks` (`78067842`)

- **Priority:** Rank 1 — next for Item Programmer after `feat/shell-fixes` (or Lead Programmer if free first); unblocks U4b's 31-mistake count while QA Tester (`antigravity_4`) is off (~15 min).
- **Branch to review:** `origin/feat/plain-looks` at `78067842` (written by Gameplay Programmer; full `rules` run `51917220896` green). Do not push code edits unless asked; report verdict only.
- **Sources:** `git diff origin/next-playtest...origin/feat/plain-looks`, [plain-blocks.md](../design-system/plain-blocks.md) (on `feat/plain-looks` / `art/plain-blocks-2`), [turf.md](../design-system/turf.md), [unity-side.md](../sandbox/unity-side.md) (U4), `tools/rules/breaks/` (the 31 new planted mistakes).
- **Check:**
  1. Spec & code parity: open doors (`openShapes`), bare-soil pale line (`bareTop`/`bareTopStyle`), slopes & half Blocks (`Half`, `RisesRight`, `RisesLeft`, `CeilingRisesRight`, `CeilingRisesLeft`), covered faces, and `Resources/PlainBlocks.json` parity test.
  2. Edge cases & test strength: check the 31 new planted mistakes fit cleanly, no weakened assertions, no stray `UnityEngine` references in `Lantern.Rules`, and clean `ChunkPainter` / `PlainLook` separation.
  3. Merge safety: confirm whether any `ChunkPainter` / `PlainLook` contract change affects S3 (`WorldView`/`ChunkMesh`) on `feat/unity-world` (`583fb2b9`).
- **Numbers:** no Item, message or version numbers touched.
- **Do not do:** do not edit `feat/plain-looks`, do not run Unity or `dotnet`, do not start GitHub counts.
- **Report to:** Producer, Gameplay Programmer, Lead Programmer (PASS or exact file:line findings), then take [Brief b](#b-extra-worker-3f1-orchard-spreading-rules-round-one) or [Brief e](#e-extra-worker-crumbs-room-92-2g-5-return) if Producer sends it.
- **Standing rules:** no Unity, no `dotnet` on this PC; never `git fetch --depth`; no subagents; end your turn after reporting.

## 2. Art Director: review audition icons and paint Field stone in moss

- **Priority:** Rank 2 — unblocked now (`antigravity_3`, free since `12-26 16:24`; `codex` raster painting works again; ~25 min).
- **Branch & base:** `art/field-stone-repaint` from `origin/next-playtest` (art/docs only, `[skip ci]`).
- **Sources:** `origin/art/audition-bag-icons` at `3a130850` (finished by Artist: 392 × 112 BC7 sheet, 52 files / 293 parts, `first-world.mjs check` green, proof `docs/design-system/pictures/audition-icons.png`), [painted-meadow.md](../design-system/painted-meadow.md#2-field-stone-in-moss-repaint-of-meadow-sheet-3--seen-under-every-foot-from-minute-0) (ready prompt & 94 px wrap rule), [style.md](../design-system/style.md), [painted.md](../design-system/painted.md#tint-the-part-keep-the-ink), `docs/design-system/tools/meadow-ground.mjs`.
- **Build:**
  1. **Visual review of `art/audition-bag-icons` (`3a130850`):** inspect the 14 icons (`44 × 44` in `56 × 56`) and `audition-icons.png` under Wick/Reed/Tallow/Glim at full health & last flame, confirm OKLab ≥ 8 on `#111c28` and report PASS or mends. Also confirm whether unmerged `art/warning-tint-rule` (`8a1edfd7`) should be merged or folded in.
  2. **Field stone in moss (Meadow sheet 3 repaint):** generate the 1254 × 1254 seamless rock-in-moss filling (at most 3 tries, using `codex`), close with `meadow-ground.mjs` (`94` px overlap, `1160 × 1160` BC7 sides-by-4), check seams across 3 repeats and all 66 daylight + warm-lamplight danger distances (OKLab ≥ 8), and record verdict + files in `docs/design-system/painted-meadow.md`.
- **Numbers:** no Item, message or version numbers touched.
- **Do not do:** do not copy into `game/Assets/Lantern/Resources/`, do not edit `docs/design.md`, no outside names/images in prompts.
- **Reviewed by:** Producer (and Artist for `first-world.json` pass-2 wiring).
- **Standing rules:** no Unity, no `dotnet` on this PC; art/docs only with `[skip ci]`; never `git fetch --depth`; push every small step; do not merge; report branch, commit and verdict to Producer and Assistant Producer, then end your turn.

## 3. Game Designer: rule review of merged `docs/words-step-2-3`

- **Priority:** Rank 3 — unblocked now (`antigravity_3`, free since `08:23`), ~15 min. Writer's brief named Game Designer as reviewer before UI/UX redraws draft pictures.
- **Branch & base:** `docs/words-2-3-review` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** merged commits `1b42f68f` & `6b6ae03c` (`6819935c`: [words-step-2.md](../sandbox/words-step-2.md), [words-step-3.md](../sandbox/words-step-3.md)), [step-3.md](../sandbox/step-3.md), [step-3-numbers.md](../sandbox/step-3-numbers.md), [screens-three.md](../sandbox/screens-three.md), [ticket-boot.md](../sandbox/ticket-boot.md), [ticket-postman.md](../sandbox/ticket-postman.md), [night-stall.md](../sandbox/night-stall.md), [places-step-3.md](../sandbox/places-step-3.md), and the 4 changed traps in [living-world.md](../sandbox/living-world.md).
- **Build:** check every added step-2 and step-3 key against the rules: (1) confirm the 4 dropped draft keys (`map.pin_full_personal`, `map.pin_full_world`, `drink.wait.one`, `shelf.wrong`) map cleanly with zero lost rules; (2) verify trap help/cards match the 4 changed trap numbers (Hour weight 8 Blocks/s up to 20, Spring plate 1 s reset & early exit, Tether-end 0.5 Block vs swinging Trip thread, glint 12.5 / 20); (3) check the 10 signs, `#91` `.thread` lines, `ticket-boot.md` & `night-stall.md` accuracy; (4) record a short dated verdict (PASS or exact mends) at the bottom of `docs/sandbox/words-step-3.md`.
- **Numbers:** no Item, message or version numbers changed; for any rule change, **ask the Producer**.
- **Do not do:** do not rewrite Writer's voice where rules match, do not edit `docs/design.md`, no Step 4 tickets.
- **Reviewed by:** Producer, Writer Designer, UI/UX Designer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and verdict to Producer and Assistant Producer, then end your turn.

## 4. Marketing: search three new step-3 trap names

- **Priority:** Rank 4 — **blocked by account (`antigravity_4` switched off; ready to send the moment user restores or switches account per `goal.md` rule 7)**, ~10 min.
- **Branch & base:** `docs/names-step-3` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [words-step-3.md](../sandbox/words-step-3.md) (traps section), [names-step-2.md](../research/names-step-2.md) (format to match).
- **Build:** search publicly for the three new non-plain trap names flagged by the Writer — **Pin organ**, **Hour weight**, and **Popper mine** — to check whether any is taken by a game, an item/skill/trap in a known game, or a game/software trademark. Plain everyday words are fine; flag only clear conflicts. Write a short table (`name`, `found`, `link`, `keep or change`) in `docs/research/names-step-3.md`.
- **Numbers:** none.
- **Do not do:** public web search only; name neither us nor the project; sign up for nothing; do not edit `docs/design.md`.
- **Reviewed by:** Producer, Writer Designer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push with `[skip ci]`; do not merge; report branch, commit and any conflict in 2 lines to Producer and Assistant Producer, then end your turn.

## b. Extra worker: 3f.1, Orchard spreading rules (round one)

- **Order:** Rank 5 — **after U4b review unless a place would stay empty** (~30 min).
- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** Lead Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## e. Extra worker (Crumb's room): #92, 2G-5 Return

- **Order:** Rank 6 — **after U4b review unless a place would stay empty** (~25 min; closes `#92`).
- **Branch & base:** `feat/crumb-return` from `origin/next-playtest` (`2G-4` is merged there).
- **Sources:** [ticket-crumb.md](../sandbox/ticket-crumb.md) ("A home for one" — Falling, What can make a Resident fall, When a boss wakes; "Across PCs and a save"; "Slices and proofs" row `2G-5 · Return`), [later-slices.md](later-slices.md).
- **Build:** tests first, then implement attack immunity (empty attack list), ground-only falls (trapped in solid / below World), boss-wake *sent home* event (no fall, no Bright wait; Host and Guest hear *sent home* once, never on late join or delayed step), Bright return + persisted pending return/legacy restoration across saves, and a pretend-busy customer delaying moves. Also apply the **2G-5 note in `later-slices.md`**: a Resident walking in a doorway when shutters close must be sent home first. Add planted mistakes for `2G-5`.
- **Numbers:** reuse `2G`'s Resident message and World save section ([numbers.md](numbers.md)); for any new message flag, version or Item number, **ask the Producer**.
- **Do not do:** no dependency on the shop implementation (`2H` slice 5 connects `Shops.IsBusy`), no step-5 Resident combat, no Unity code.
- **Reviewed by:** Lead Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## d. Extra worker (Shop): #94 slice 3, the swap

- **Order:** Rank 7 — **after U4b review unless a place would stay empty** (~25 min).
- **Branch & base:** `feat/shop-swap` from `origin/next-playtest` (`merge/shop-counter` slice 2 is merged there).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§4 "The swap", §7 "Who decides", "Slice 3: the swap"), [later-slices.md](later-slices.md), [numbers.md](numbers.md).
- **Build:** tests first, then implement the Swap action of `Shop` (3 of one non-boss, non-Quest `ItemGroup.Material` from one bag slot → 1 of another same-or-lower-stage material in `SavedCharacter.Known`; take 3 first so a full bag fits; no coins or "Just sold" row; cover Host's own player and Guest). Also apply **both slice-3 notes in `later-slices.md`**: (1) a sale asks again who stands there (today only opening does), and (2) reuse `Bag.Holds`, do not write it a second time. Add planted mistakes to the shop list.
- **Numbers:** reuse the existing merged shop message numbers (`Shop = 57`, `Counter = 135`, `Messages.Version` 53, World file 15, `KnownKinds` 5); if any new message, refusal or version number is needed, **ask the Producer**.
- **Do not do:** no Take back / 60 s close timers (slice 4), no live Crumb seam (slice 5), no dish of the day (slice 6, step 4), no screen/Unity code.
- **Reviewed by:** Lead Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## c. Extra worker (Nobody Home): #93 slice 5, furnishing clocks

- **Order:** Rank 8 — **after U4b review unless a place would stay empty** (~30 min).
- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [later-slices.md](later-slices.md).
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `later-slices.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages ([numbers.md](numbers.md)); for any new `Messages.Version` or part kind number, **ask the Producer**.
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** Lead Programmer or Gameplay Programmer (while QA Tester is blocked).
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.
