# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/merged briefs (`a`, `f`, `g`, `i`, `j`) are deleted. Full briefs for the **top three ranked free-role jobs** sit first; briefs `b`–`e` wait until after the Unity shell unless a place would stay empty. Every brief stands alone and is at most 25 lines.

## 1. UI/UX Designer: evening-1 shell UI contract for S1 and S4

- **Priority:** Rank 1 — unblocked now (`codex`), directly supports S1 (Gameplay) and S4 (Item) in work today (~20 min).
- **Branch & base:** `docs/first-world-shell-ui` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [unity-side.md](../sandbox/unity-side.md) (§1 thinnest slice, §5 S1 & S4), [first-world-ui.md](../sandbox/first-world-ui.md), [words-step-1.md](../sandbox/words-step-1.md) (§8 refusals, §11–12 menus/save/join), [dig-and-place.md](../design-system/dig-and-place.md) (aim frame), [screens-and-controls.md](../sandbox/screens-and-controls.md), and `origin/feat/world-bar` (`QuickPlace.cs`, `PickingUp.cs`) / `origin/feat/world-hand` (`WorldHand.cs`) / `origin/feat/world-session` (`WorldSession.cs`).
- **Build:** write a crisp 1-page `docs/sandbox/first-world-shell-ui.md` giving S1 and S4 the exact evening-1 layout and string-key contract (1920 × 1080):
  1. **S1 (`StartScreen` & session notices):** exact placement, label and focus order for the single new World button on `StartScreen`, the Guest joining/arriving status line, and the `Leave` / `Leave anyway` notice when `WorldSession.Leave()` returns `false` (`SaveWrong`), mapped to exact `words-step-1.md` keys (`save.failed`, `join.*`, `end.*`, `pause.leave*`).
  2. **S4 (`WorldBarView` & `WorldAimView`):** exact 8-slot quick-bar geometry (`48,1014..598,1070`), slot spacing, active/pending (`IsMoving`)/empty/swap states for `QuickPlace`, item-count formatting, `"Your bag is full."` (`refuse.bag_full`) on `PickingUp.NoRoom`, and a complete table mapping every `Refusal` and `ThreadHold` value S4 can see to its exact `words-step-1.md` key (with the 5 s repeat cooldown rule).
- **Numbers:** no Item, message or version numbers changed; if any missing text key is needed, flag it for Writer (`2026-12-27 13:00`) and **ask the Producer**.
- **Do not do:** no Bag/Craft/Chest/Door/Crumb/Step-3 screens, no new wireframes, no edits to `game/Assets/` or `docs/design.md`.
- **Reviewed by:** Gameplay Programmer (S1), Item Programmer (S4), Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open items to Producer and Assistant Producer, then end your turn.

## 2. Game Designer: rule review of merged `docs/map-and-delivery-redesign`

- **Priority:** Rank 2 — unblocked now (`antigravity_3`, free since `10:58`), ~15 min.
- **Branch & base:** `docs/map-redesign-review` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** merged commit `b61500a4` (`3f0a0d96`: [screens-three.md](../sandbox/screens-three.md) and the 5 redrawn PNGs `docs/sandbox/look/postman/carried-1920.png`, `docs/sandbox/look/step-3/{map-1920,pins-1280,lamp-1280,travel-1280}.png`), [step-3.md](../sandbox/step-3.md) (§2 Q3, Q6; §3 `3B`, `3O`), [ticket-postman.md](../sandbox/ticket-postman.md), [places-step-3.md](../sandbox/places-step-3.md).
- **Build:** inspect the 5 redrawn PNGs and the `screens-three.md` diff from `b61500a4` against Step 3 and Postman rules — check fog-of-war / hatch secrecy (no hidden boss or chest contents leaked), Great Lamp travel 5 s hit cooldown and lamp reach, owner pins & absent owners, land geography on `map-1920.png`, and the Sunk City delivery HUD (`carried-1920.png`) against `ticket-postman.md`. Record a short dated verdict (PASS or exact rule mends) under `## Game Designer decisions and Writer check` in `docs/sandbox/screens-three.md`, and flag any text-key change needed before Writer returns on `2026-12-27 13:00`.
- **Numbers:** no Item, message or version numbers changed; for any new rule decision, **ask the Producer**.
- **Do not do:** do not redraw PNGs, do not change `step-3.md` decisions or `docs/design.md`, no Step 4 tickets.
- **Reviewed by:** Producer, UI/UX Designer (and Art Director for visual pass when free).
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and verdict to Producer and Assistant Producer, then end your turn.

## 3. Artist and Animator: 14 approved audition bag and quick-bar icons

- **Priority:** Rank 3 — unblocked once current Artist turn ends (~25 min; Hill Ram motion still waits on Art Director's red-horn pass).
- **Branch & base:** `art/audition-bag-icons` from `origin/next-playtest` (art/docs only, `[skip ci]`).
- **Sources:** [audition-verdict.md](../design-system/audition-verdict.md) (§1 "Usable now": exact 14 icon numbers `01, 02, 05, 07, 09, 13, 40, 45, 49, 57, 58, 59, 61, 62`, exact linear-RGB formula `0.65 * (0.70 * rgb + 0.30 * Y)` with alpha intact, `44 × 44` inside `56 × 56` on transparent backing, OKLab ≥ 8 vs Slam/Sweep/Toll/Snare on `deep` `#111c28`), `origin/art/audition-inventory` (`ab0d492b`: `art-audition/inventory/Workshop-icons.zip`), [first-world-sheets.md](../design-system/first-world-sheets.md), [unity-pictures.md](../design-system/unity-pictures.md), `docs/design-system/tools/first-world.mjs`.
- **Build:** extract the 14 approved 384 × 384 originals from `ab0d492b` (keep originals untouched), run the Art Director's exact resize and linear-RGB darkening step, pack all 14 into a multiple-of-4 BC7-ready pass-2 sheet (`docs/design-system/art/first-world/icons-painted.png` + list JSON), register it in `first-world.json` (pass 2, `ownLight: true`, `signs 6`) and `unity-pictures.md`, verify OKLab ≥ 8 on `deep` `#111c28` for every pixel, make one contact-sheet proof picture under Wick/Reed/Tallow/Glim, and run `node docs/design-system/tools/first-world.mjs check`.
- **Numbers:** keep all existing `ItemKind` numbers and names (`audition-verdict.md` note on 01/05/09); if any name clashes, **ask the Producer**.
- **Do not do:** do not touch the 25 "model only" or 25 "leave" audition PNGs; do not copy into `game/Assets/Lantern/Resources/`; no new raster paintings; no `docs/design.md` edits.
- **Reviewed by:** Art Director (visual & colour check), Lead Programmer (`first-world.json` list).
- **Standing rules:** no Unity, no `dotnet` on this PC; art/docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and check results to Producer and Assistant Producer, then end your turn.

## b. Extra worker: 3f.1, Orchard spreading rules (round one)

- **Order:** Rank 4 — **after the Unity shell unless a place would stay empty** (~30 min).
- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## e. Extra worker (Crumb's room): #92, 2G-5 Return

- **Order:** Rank 5 — **after the Unity shell unless a place would stay empty** (~25 min; closes `#92`).
- **Branch & base:** `feat/crumb-return` from `origin/next-playtest` (`2G-4` is merged there).
- **Sources:** [ticket-crumb.md](../sandbox/ticket-crumb.md) ("A home for one" — Falling, What can make a Resident fall, When a boss wakes; "Across PCs and a save"; "Slices and proofs" row `2G-5 · Return`), [later-slices.md](later-slices.md).
- **Build:** tests first, then implement attack immunity (empty attack list), ground-only falls (trapped in solid / below World), boss-wake *sent home* event (no fall, no Bright wait; Host and Guest hear *sent home* once, never on late join or delayed step), Bright return + persisted pending return/legacy restoration across saves, and a pretend-busy customer delaying moves. Also apply the **2G-5 note in `later-slices.md`**: a Resident walking in a doorway when shutters close must be sent home first. Add planted mistakes for `2G-5`.
- **Numbers:** reuse `2G`'s Resident message and World save section ([numbers.md](numbers.md)); for any new message flag, version or Item number, **ask the Producer**.
- **Do not do:** no dependency on the shop implementation (`2H` slice 5 connects `Shops.IsBusy`), no step-5 Resident combat, no Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## d. Extra worker (Shop): #94 slice 3, the swap

- **Order:** Rank 6 — **after the Unity shell unless a place would stay empty** (~25 min).
- **Branch & base:** `feat/shop-swap` from `origin/next-playtest` (`merge/shop-counter` slice 2 is merged there).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§4 "The swap", §7 "Who decides", "Slice 3: the swap"), [later-slices.md](later-slices.md), [numbers.md](numbers.md).
- **Build:** tests first, then implement the Swap action of `Shop` (3 of one non-boss, non-Quest `ItemGroup.Material` from one bag slot → 1 of another same-or-lower-stage material in `SavedCharacter.Known`; take 3 first so a full bag fits; no coins or "Just sold" row; cover Host's own player and Guest). Also apply **both slice-3 notes in `later-slices.md`**: (1) a sale asks again who stands there (today only opening does), and (2) reuse `Bag.Holds`, do not write it a second time. Add planted mistakes to the shop list.
- **Numbers:** reuse the existing merged shop message numbers (`Shop = 57`, `Counter = 135`, `Messages.Version` 53, World file 15, `KnownKinds` 5); if any new message, refusal or version number is needed, **ask the Producer**.
- **Do not do:** no Take back / 60 s close timers (slice 4), no live Crumb seam (slice 5), no dish of the day (slice 6, step 4), no screen/Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## c. Extra worker (Nobody Home): #93 slice 5, furnishing clocks

- **Order:** Rank 7 — **after the Unity shell unless a place would stay empty** (~30 min).
- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [later-slices.md](later-slices.md).
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `later-slices.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages ([numbers.md](numbers.md)); for any new `Messages.Version` or part kind number, **ask the Producer**.
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## h. Writer Designer: remaining words, 113 step-3 lines, and four traps

- **Available:** **2026-12-27, 13:00** (`claudeAgent_2` reset). **Branch & base:** `docs/words-step-2-3` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [words-step-2.md](../sandbox/words-step-2.md) (§4, §5, §7), [ticket-boot.md](../sandbox/ticket-boot.md) ("Before building and first play"), [ticket-postman.md](../sandbox/ticket-postman.md) ("Every line of text"), [night-stall.md](../sandbox/night-stall.md), [ticket-land-weapons.md](../sandbox/ticket-land-weapons.md), [places-step-3.md](../sandbox/places-step-3.md) (sign wording), [screens-three.md](../sandbox/screens-three.md#lines-for-the-writer) (**113 draft keys**), and the **four changed traps** (merged into `living-world.md` & `step-3-numbers.md` on `next-playtest`).
- **Build:** add `ticket-boot.md` (`item.other_boot` + Crumb source lines), polish `help.letter_bat` & `letter.friend`, verify `night-stall.md` lines, write `#91` `.thread` lines, write step-3 sign wording, review all **113** draft keys in `screens-three.md` (folding in any Game Designer review changes from Brief 2), and update/add trap help & card wording for the four changed traps (≤ 60 chars, no button names; flag any new non-plain names for Marketing). Replace `"Waiting for ground · {number} s"` (`map.wait_lamp`); UI/UX offers *"Finding a safe spot"*, *"Looking ahead"* and *"Lighting the way"*.
- **Numbers:** no Item, message or version numbers touched; if any key needs one, **ask the Producer**.
- **Do not do:** do not change rules, `screens-three.md` layouts, `docs/design.md`, or code files.
- **Reviewed by:** Game Designer, Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open items to Producer and Assistant Producer, then end your turn.
