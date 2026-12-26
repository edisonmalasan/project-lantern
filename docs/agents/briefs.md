# Briefs: ready to send in queue order

Kept by the **Assistant Producer** with [roster.md](roster.md). Finished/merged briefs are deleted. Each brief below stands alone and is at most 25 lines.

## a. Lead Programmer: 3S.1, four-connections test (round one)

- **Branch & base:** `feat/four-places-test` (lowercase words) from `origin/merge/shop-counter` (`f12662e7`).
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3S`, §4 "Start without any step 2 branch" & Round 1), [step-3-numbers.md](../sandbox/step-3-numbers.md) ("Which tests need numbers", "Shared checks" `3S.2–3`), [technical-plan.md](../sandbox/technical-plan.md#four-players-in-four-places), [STATE.md](../STATE.md).
- **Build (test only):** add rule tests with one Host and three Guests in separate places on existing ground; each changes a different Block. Run at 150 ms round trip and 2% loss in both orders, leave/rejoin, and compare all four views after rejoining. Start with a failing test and confirm planted/broken assertions fail.
- **Numbers:** keep `merge/shop-counter`'s `Messages.Version` 49 and World file 14; if any new Item, message or version number is needed, **ask the Producer**.
- **Do not do:** no new runtime code, no `3S.2` live neighbourhood filter, no `#26` load/scale claim, no edits to shop/paint/Crumb files.
- **Reviewed by:** QA Tester.
- **Standing rules:** no Unity, no `dotnet` on this PC; run rule tests on GitHub (`gh workflow run rules.yml --ref <branch> -f only=<Filter>`); never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## b. Extra worker: 3f.1, Orchard spreading rules (round one)

- **Branch & base:** `feat/orchard-spread` (lowercase words — never `3f`, which clashes with `3F` on Windows) from `origin/next-playtest`.
- **Sources:** [step-3.md](../sandbox/step-3.md) (§3 row `3f`, §4 Round 1 & "One writer at a time"), [step-3-numbers.md](../sandbox/step-3-numbers.md#3f--crumble), [living-world.md](../sandbox/living-world.md#3-spreading-and-cleaning), `game/Assets/Lantern/Rules/Block.cs`, `BlockType.cs`, [STATE.md](../STATE.md).
- **Build:** put Crumble spreading in its own standalone rules file + tests (tests first). Advance marked natural ground one 30 s tick (29.99 vs 30.00): 1 in 40 per sick Spot using seed + saved tick number, snapshot in row-then-column order, pick one unclaimed eligible natural neighbour within Chebyshev 1–3 (no second generation same tick). Cover every eligible and never-turn `BlockKind` (bare and `IsPlaced`), Base, lit lamp 12 vs 13, and 2- vs 3-Block wall/gap. Add a breaks list for counting.
- **Numbers:** no Item, message or save version changed in this standalone file; for any new number when wiring later, **ask the Producer**.
- **Do not do:** do not touch `WorldHost.Tick`, `SaveFile`, `Messages`, `Block.cs` or `feat/forge-3`; no offline ticks, no Tuning bell (`3f.3–4`), no Luck or Turning Point stripe.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## c. Extra worker (Nobody Home): #93 slice 5, furnishing clocks

- **Branch & base:** `feat/nobody-furnish` from `origin/next-playtest` (`#93` slices 1–4 are merged there at Messages 48, World file 13).
- **Sources:** [ticket-nobody-home.md](../sandbox/ticket-nobody-home.md) (§5 "Furnishing: three clocks, one after another", "Host, Guests and saves"), [crooked-house.md](../sandbox/crooked-house.md#when-the-door-shuts), [STATE.md](../STATE.md) ("For later slices").
- **Build:** tests first, then implement the three sequential 10 s furnishing clocks (`IsRoomLight`, `IsRoomTable`, `IsRoomChair` from `#90`), Gust tipping and resumed-slide checks, 2-Block floor guard light (`S1`), bar signs (`S2`), Boss Parts for glow/counted/tipped (no glow restart on repeated updates), and all §5 planted mistakes. Also fold in **QA's two Cough test notes from `STATE.md`**: `WorldNobodyCoughTests.cs:97` (let a moment pass before the repeated stop so it reaches the Host) and `:34` (wait until every PC has the Cough).
- **Numbers:** reuse existing Boss Part messages; for any new `Messages.Version` or part kind number, **ask the Producer**.
- **Do not do:** no Fetch or chair/Sit (slice 6), no house conversion/House furniture/Latchkey (slices 7–8), no Unity/screen code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## d. Extra worker (Shop): #94 slice 3, the swap

- **Branch & base:** `feat/shop-swap` from `origin/merge/shop-counter` (`f12662e7`, Messages 49, World file 14).
- **Sources:** [ticket-shop.md](../sandbox/ticket-shop.md) (§4 "The swap", §7 "Who decides", "Slice 3: the swap"), [STATE.md](../STATE.md) ("Joined and waiting", "For later slices").
- **Build:** tests first, then implement the Swap action of `Shop` (3 of one non-boss, non-Quest `ItemGroup.Material` from one bag slot → 1 of another same-or-lower-stage material in `SavedCharacter.Known`; take 3 first so a full bag fits; no coins or "Just sold" row; cover Host's own player and Guest). Also apply **both slice-3 notes in `STATE.md`**: (1) a sale asks again who stands there (today only opening does), and (2) reuse `Bag.Holds`, do not write it a second time. Add planted mistakes to the shop list.
- **Numbers:** `Messages.Version` 49, World file 14, `KnownKinds` 5 (`STATE.md`); reuse the existing shop message numbers already on `merge/shop-counter`, and if any new message, refusal or version number is needed, **ask the Producer**.
- **Do not do:** no Take back / 60 s close timers (slice 4), no live Crumb seam (slice 5), no dish of the day (slice 6, step 4), no screen/Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## e. Extra worker (Crumb's room): #92, 2G-5 Return

- **Branch & base:** `feat/crumb-return` from `origin/merge/crumb-room-2` (`a89a6bc7`, Messages 48, World file 13 — ask the Producer if basing on `merge/shop-counter` instead).
- **Sources:** [ticket-crumb.md](../sandbox/ticket-crumb.md) ("A home for one" — Falling, What can make a Resident fall, When a boss wakes; "Across PCs and a save"; "Slices and proofs" row `2G-5 · Return`), [STATE.md](../STATE.md) ("For later slices").
- **Build:** tests first, then implement attack immunity (empty attack list), ground-only falls (trapped in solid / below World), boss-wake *sent home* event (no fall, no Bright wait; Host and Guest hear *sent home* once, never on late join or delayed step), Bright return + persisted pending return/legacy restoration across saves, and a pretend-busy customer delaying moves. Also apply **`STATE.md`'s 2G-5 note**: a Resident walking in a doorway when shutters close must be sent home first. Add planted mistakes for `2G-5`.
- **Numbers:** reuse `2G`'s Resident message and World save section; for any new message flag, version or Item number, **ask the Producer**.
- **Do not do:** no dependency on the shop implementation (`2H` slice 5 connects `Shops.IsBusy`), no step-5 Resident combat, no Unity code.
- **Reviewed by:** QA Tester, Lead Programmer.
- **Standing rules:** no Unity, no `dotnet` on this PC; run tests on GitHub with `-f only=<Filter>`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit, run id and open items to Producer and Assistant Producer, then end your turn.

## f. Game Designer: step 4 spec scope and open questions

- **Branch & base:** `docs/step-4-questions` from `origin/next-playtest` (docs only, `[skip ci]`).
- **Sources:** [roadmap.md](../sandbox/roadmap.md) ("The steps" rows `4a Water` & `4b The other evil`, "What comes beside the lands", "Where each feature begins"), [liquids.md](../sandbox/liquids.md) (§1–§5), [step-3.md](../sandbox/step-3.md) (§1 "Not in step 3" & structure), [lands.md](../sandbox/lands.md), [bosses-and-their-weapons.md](../sandbox/bosses-and-their-weapons.md), [crafting-and-home.md](../sandbox/crafting-and-home.md), [gear-and-growing.md](../sandbox/gear-and-growing.md), [living-world.md](../sandbox/living-world.md).
- **Build:** write `docs/sandbox/step-4-questions.md` stating what of step 4 (`4a` flowing water, Two Shores, Big Green, Cisterns, swimming/air/fishing/crops/Skim, Lost Property, Carried Queen, Sixty of Us; `4b` Throat, Locked Library, Lost Coat, blue copper, Forge 4, Tunings, saved sets, dyes, notebook, Gentle/Steady Hand) can already be written as a rules spec vs what waits for step 3 / `#26`. Put the **open questions first**, each with a concise recommendation for the Producer's decision.
- **Numbers:** keep all proposed liquid/boss/item numbers marked as paper trials; for any new Item, message or version number, **ask the Producer**.
- **Do not do:** do not write the full step 4 ticket tables or unapproved boss/weapon cards before the Producer decides the open questions; do not alter `design.md` or decision 75; run docs link check.
- **Reviewed by:** Producer (decisions first), then Lead Programmer and QA Tester.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]` (no `-f only` needed); never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open questions to Producer and Assistant Producer, then end your turn.

## g. UI/UX Designer: masks in step 2 and 3 wireframes

- **Branch & base:** `docs/wireframes-masks` from `origin/next-playtest` (docs/pictures only, `[skip ci]`).
- **Sources:** [screens-two.md](../sandbox/screens-two.md#the-face-how-the-game-shows-who-somebody-is), [screens-three.md](../sandbox/screens-three.md#checking-the-drawings), `docs/sandbox/look/wire.mjs` (line 32 `player`), `docs/sandbox/look/step-3/screen.mjs` (lines 25–33 `face`), `play.mjs` (`figure`), merged masks in `docs/design-system/art/mask-art.js` and `game/Assets/Lantern/Resources/Hud/` (`sign-*.png`, `lamp-*.png`).
- **Pictures still showing lamp heads (35 referenced, 37 PNGs on disk):**
  - Step 2 (`screens-two.md`, 20 via `wire.mjs`): `look/ask-crumb/` (`balloon-1280`, `balloon-1920`, `card-1920`), `look/home/` (`door-shuts-1920`, `fetch-1920`, `moving-in-1280`, `outside-1280`, `won-1920`), `look/peg/` (`bun-friend-1280`, `bun-given-1920`, `bun-taken-1920`, `door-1280`, `door-told-1920`, `shop-1920`; check extra `bun-taken-1280`, `shop-1280`), `look/postman/` (`address-1280`, `bat-1920`, `carried-1920`, `chest-1920`, `dropped-1280`, `friend-1280`).
  - Step 3 (`screens-three.md`, all 15 via `step-3/screen.mjs` & `play.mjs`): `map-1920`, `lamp-1280`, `travel-1280`, `swap-1920`, `looks-1280`, `effects-1920`, `third-1280`, `shelf-1280`, `shelf-take-1280`, `letter-1920`, `shop-1280`, `offer-1280`, `active-1920`, `reminder-1280`, `reward-1280`.
- **Build:** update the shared badge/face/figure helpers to the merged masks, regenerate all 35 wireframes, verify `python tools/screens_check.py` = 0 faults and OKLab × 100 ≥ 8 from danger (greyscale text).
- **Numbers:** no Item, message or version numbers touched; if any text/key changes, **ask the Producer**.
- **Do not do:** do not touch `game/Assets/`, `docs/design-system/pictures/game-*`, or screen rules/copy; leave no browser/server running.
- **Reviewed by:** Art Director (mask match & danger distance), Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs/pictures only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and checks to Producer and Assistant Producer, then end your turn.

## h. Writer Designer: remaining words, 113 step-3 lines, and four traps

- **Available:** **2026-12-27, 13:00** (`claudeAgent_2` reset). **Branch & base:** `docs/words-step-2-3` from `origin/next-playtest` (`[skip ci]`).
- **Sources:** [words-step-2.md](../sandbox/words-step-2.md) (§4, §5, §7), [ticket-boot.md](../sandbox/ticket-boot.md) ("Before building and first play"), [ticket-postman.md](../sandbox/ticket-postman.md) ("Every line of text"), [night-stall.md](../sandbox/night-stall.md), [ticket-land-weapons.md](../sandbox/ticket-land-weapons.md), [places-step-3.md](../sandbox/places-step-3.md) (sign wording), [screens-three.md](../sandbox/screens-three.md#lines-for-the-writer) (**113 draft keys**), and the **four changed traps** (`origin/docs/maker-inputs` `0d5602c6`, once merged into `living-world.md` & `step-3-numbers.md`: Hour weight rolls at 8 up to 20 Blocks; Spring plate 1 s reset & jump/dash/Tether ends sideways flight; Spring plate/Hour weight/Steam valve/Popper mine tripped only by a Tether end within 0.5 Block while Trip thread trips on a swinging line; trap glint 12.5 Blocks / 20 with Good Eyes).
- **Build:** add `ticket-boot.md` (`item.other_boot` + Crumb source lines), polish `help.letter_bat` & `letter.friend`, verify `night-stall.md` lines, write `#91` `.thread` lines, write step-3 sign wording, review all **113** draft keys in `screens-three.md`, and update/add trap help & card wording for the four changed traps (≤ 60 chars, no button names; flag any new non-plain names for Marketing).
- **Numbers:** no Item, message or version numbers touched; if any key needs one, **ask the Producer**.
- **Do not do:** do not change rules, `screens-three.md` layouts, or code files.
- **Reviewed by:** Game Designer, Producer.
- **Standing rules:** no Unity, no `dotnet` on this PC; docs only with `[skip ci]`; never `git fetch --depth`; no subagents; push every small step; do not merge; report branch, commit and open items to Producer and Assistant Producer, then end your turn.
