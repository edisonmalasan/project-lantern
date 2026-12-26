# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/merged briefs (`a`, `f`, `g`) are deleted. Only work that does **not** wait for `docs/sandbox/unity-side.md` is listed here; briefs `b`–`e` wait until after the Unity half unless a place would stay empty. Every brief stands alone and is at most 25 lines.

## i. UI/UX Designer: first-evening minimal World UI contract

- **Priority:** unblocked now (brings the first playable World nearer; runs on `antigravity_5`, sparing `claudeAgent`).
- **Branch & base:** `docs/first-world-ui` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [first-unity-playtest.md](../sandbox/first-unity-playtest.md) (§1 "Before anybody plays", §2 Parts A–D, §5), [screens-two.md](../sandbox/screens-two.md) (§1–§4, §7, "Making a character", "What the door tells you", "Ask Crumb"), `game/Assets/Lantern/Resources/Hud/` (`sign-*.png`, `lamp-*.png`), [STATE.md](../STATE.md).
- **Build:** write a crisp 1–2 page `docs/sandbox/first-world-ui.md` extracting **only** the minimal screens, HUD elements, keys/controller bindings, refusal lines and existing `Resources/Hud/` asset names needed for the first Unity evening: `StartScreen` New/Load World + simple Character face picker (mask/flame/colour), World HUD (health/Light, quick bar, off-screen friend arrow), Bag, Workbench craft, Chest, Door room card, Crumb talk/shop stub, and Pause menu — so `unity-side.md` and Unity programmers do not hunt through 2,000 lines of `screens-two.md`.
- **Numbers:** no Item, message or version numbers changed; if a new text key or binding is needed, **ask the Producer**.
- **Do not do:** no new screen rules, no step 3/4 screens (map, Accessories, potions, Quests, dyes), no new wireframes, no edits to `screens-two.md` or `game/Assets/`.
- **Reviewed by:** Producer, Lead Programmer (feeds straight into `unity-side.md`).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open items to Producer and Assistant Producer, then end your turn.

## j. Artist and Animator: BC7-ready first-evening sheets and SwingOwn fix

- **Priority:** unblocked now (brings the first playable World nearer; does not wait for `unity-side.md`).
- **Branch & base:** `art/first-world-sheets` from `origin/next-playtest` (art/docs only, `[skip ci]`).
- **Sources:** [first-unity-playtest.md](../sandbox/first-unity-playtest.md) (§1, §5 decision 2), [STATE.md](../STATE.md) (masks note on `SwingOwn` & mixed badges; Lead's BC7 multiple-of-4 answer under "The painted Meadow is put together"), [painted-meadow.md](../design-system/painted-meadow.md), [painted-first-minutes.md](../design-system/painted-first-minutes.md), [unity.md](../design-system/unity.md), `docs/design-system/art/meadow-cuts/`, `docs/design-system/art/meadow-repaint-1/`.
- **Build:** (1) pad/verify every cut sheet needed for the first evening (Meadow ground/turf/sky/oaks, start lamp, Scrap heap, Workbench, repainted Gulp & Crumb) to **multiple-of-4 pixel dimensions** for BC7 compression (keep player figures uncompressed) and write one clean pivot/layer manifest JSON in `docs/design-system/art/first-world/` ready to drop into `Resources/` once `unity-side.md` names the folder layout; (2) fix the `SwingOwn` painted scene where the friend's thread runs back across the mask (`STATE.md`).
- **Numbers:** no Item, message or version numbers touched; if any asset name or size clashes, **ask the Producer**.
- **Do not do:** do not copy sheets into `game/Assets/Lantern/Resources/` before `unity-side.md` settles paths; do not run `game-*` pictures or `check-csharp.mjs` (wait for Unity/`dotnet`); no new raster paintings.
- **Reviewed by:** Art Director (cuts, BC7 padding & `SwingOwn`), Lead Programmer (manifest).
- **Standing rules:** no Unity, no `dotnet` on this PC; art/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and counts to Producer and Assistant Producer, then end your turn.

## b. Extra worker: 3f.1, Orchard spreading rules (round one)

- **Order:** **after the Unity half unless a place would stay empty.**
- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## c. Extra worker (Nobody Home): #93 slice 5, furnishing clocks

- **Order:** **after the Unity half unless a place would stay empty.**
- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there at Messages 48, World file 13).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [STATE.md](../STATE.md) ("For later slices").
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `STATE.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages; for any new `Messages.Version` or part kind number, **ask the Producer**.
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## d. Extra worker (Shop): #94 slice 3, the swap

- **Order:** **after the Unity half unless a place would stay empty.**
- **Branch & base:** `feat/shop-swap` from `origin/merge/shop-counter` (`f12662e7`, Messages 49, World file 14).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§4 "The swap", §7 "Who decides", "Slice 3: the swap"), [STATE.md](../STATE.md) ("Joined and waiting", "For later slices").
- **Build:** tests first, then implement the Swap action of `Shop` (3 of one non-boss, non-Quest `ItemGroup.Material` from one bag slot → 1 of another same-or-lower-stage material in `SavedCharacter.Known`; take 3 first so a full bag fits; no coins or "Just sold" row; cover Host's own player and Guest). Also apply **both slice-3 notes in `STATE.md`**: (1) a sale asks again who stands there (today only opening does), and (2) reuse `Bag.Holds`, do not write it a second time. Add planted mistakes to the shop list.
- **Numbers:** `Messages.Version` 49, World file 14, `KnownKinds` 5 (`STATE.md`); reuse the existing shop message numbers already on `merge/shop-counter`, and if any new message, refusal or version number is needed, **ask the Producer**.
- **Do not do:** no Take back / 60 s close timers (slice 4), no live Crumb seam (slice 5), no dish of the day (slice 6, step 4), no screen/Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## e. Extra worker (Crumb's room): #92, 2G-5 Return

- **Order:** **after the Unity half unless a place would stay empty.**
- **Branch & base:** `feat/crumb-return` from `origin/next-playtest` (`2G-4` is now merged there at `975cafe2`, Messages 48, World file 13).
- **Sources:** [ticket-crumb.md](../sandbox/ticket-crumb.md) ("A home for one" — Falling, What can make a Resident fall, When a boss wakes; "Across PCs and a save"; "Slices and proofs" row `2G-5 · Return`), [STATE.md](../STATE.md) ("For later slices").
- **Build:** tests first, then implement attack immunity (empty attack list), ground-only falls (trapped in solid / below World), boss-wake *sent home* event (no fall, no Bright wait; Host and Guest hear *sent home* once, never on late join or delayed step), Bright return + persisted pending return/legacy restoration across saves, and a pretend-busy customer delaying moves. Also apply **`STATE.md`'s 2G-5 note**: a Resident walking in a doorway when shutters close must be sent home first. Add planted mistakes for `2G-5`.
- **Numbers:** reuse `2G`'s Resident message and World save section; for any new message flag, version or Item number, **ask the Producer**.
- **Do not do:** no dependency on the shop implementation (`2H` slice 5 connects `Shops.IsBusy`), no step-5 Resident combat, no Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## h. Writer Designer: remaining words, 113 step-3 lines, and four traps

- **Available:** **2026-12-27, 13:00** (`claudeAgent_2` reset). **Branch & base:** `docs/words-step-2-3` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [words-step-2.md](../sandbox/words-step-2.md) (§4, §5, §7), [ticket-boot.md](../sandbox/ticket-boot.md) ("Before building and first play"), [ticket-postman.md](../sandbox/ticket-postman.md) ("Every line of text"), [night-stall.md](../sandbox/night-stall.md), [ticket-land-weapons.md](../sandbox/ticket-land-weapons.md), [places-step-3.md](../sandbox/places-step-3.md) (sign wording), [screens-three.md](../sandbox/screens-three.md#lines-for-the-writer) (**113 draft keys**), and the **four changed traps** (merged into `living-world.md` & `step-3-numbers.md` on `next-playtest`: Hour weight rolls at 8 up to 20 Blocks; Spring plate 1 s reset & jump/dash/Tether ends sideways flight; Spring plate/Hour weight/Steam valve/Popper mine tripped only by a Tether end within 0.5 Block while Trip thread trips on a swinging line; trap glint 12.5 Blocks / 20 with Good Eyes).
- **Build:** add `ticket-boot.md` (`item.other_boot` + Crumb source lines), polish `help.letter_bat` & `letter.friend`, verify `night-stall.md` lines, write `#91` `.thread` lines, write step-3 sign wording, review all **113** draft keys in `screens-three.md`, and update/add trap help & card wording for the four changed traps (≤ 60 chars, no button names; flag any new non-plain names for Marketing). **New:** replace `"Waiting for ground · {number} s"` (`map.wait_lamp`); the UI/UX Designer offers *"Finding a safe spot"*, *"Looking ahead"* and *"Lighting the way"*.
- **Numbers:** no Item, message or version numbers touched; if any key needs one, **ask the Producer**.
- **Do not do:** do not change rules, `screens-three.md` layouts, or code files.
- **Reviewed by:** Game Designer, Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open items to Producer and Assistant Producer, then end your turn.
