# Briefs: what each idle role is sent when its line comes up

Kept by the **Assistant Producer**, together with [the queue](roster.md). Each brief is ready to send as it stands, with the common part below. Listed in the order of "Who comes next" in [STATE.md](../STATE.md). When a brief's work is merged, it is deleted here.

## The common part, for everybody

- Read `CLAUDE.md`, [STATE.md](../STATE.md) and the files your brief names. Use the words of `GLOSSARY.md`.
- Work in your own worktree, on the named branch from `origin/next-playtest`. Never in somebody else's.
- **Push after every small step.** Sheets and pictures only: `[skip ci]` in the message.
- **No Unity, no `dotnet`, no helpers of your own.** One heavy script at a time: the PC has 8 GB, and others are working.
- The repository is public: nothing private in it, no names of people, no keys.
- `docs/design.md` and [the decisions](../decisions.md) stand. Something missing or in conflict: write it down as a question with an owner, take the smallest sensible way, and go on.
- You do not merge. At the end tell the Producer and the Assistant Producer: branch, commit, what is left open. Then end your turn, so that the next role can start.

## 1. Artist and Animator: the four masks in motion and parts

**Status (2026-12-26, 08:49):** **In progress** on `art/masks-parts`.

**Branch:** `art/masks-parts` (rebase or reset from `origin/next-playtest`; the old branch at `1637b4b9` has no commits of its own). **Reviewed by:** Art Director (pictures), Lead Programmer (exported parts).

**Read:** [style.md](../design-system/style.md) (especially [the reuse verdict](../design-system/style.md#verdict-on-existing-art)), [new-heads.md](../design-system/new-heads.md#sheet-2-verdict), [pictures/meadow-style.md](../design-system/pictures/meadow-style.md), and the art scripts in `docs/design-system/`.

**Visual direction is settled and merged:** [decision 74](../decisions.md) and the Long Meadow trial (`pictures/meadow-style-day.png`, `-night.png`) are the look for the whole game. Apply the **Script** rules of `style.md` and the trial verdict's refinements as you go: livelier varied outer ink on figures, a clearer clock mask for Wick, a broad bronze blade that does not read like a carrot, drop metal bevels, unite fire tongues around one core with a heavier dark side on the flame, give coat folds one joined dark and hands one light plane, simplify Ghost smoke, and quiet heavy HUD borders.

**What to make** (paths start in `docs/design-system/`; push each step separately):

1. **Show motion first.** Use `art/mask-art.js`, `art/lantern-art.js`, `art/lantern-motion.js` and `tools/moving.mjs` for `pictures/heads-moves.png` at 77 px/Block, scale 0.8. Run into a swing and release, facing both ways. Keep the open hand clear of the blade and the raised fist clear of the mask. Show Reed passing under 2, 1.5 and 1 Block, fire ducking fast and rising slowly, Glim crossing a Toll, a hit, the last flame, and a Ghost reviving eyes last. Get the Art Director's look before cutting parts.
2. **Export all four.** In `art/lantern-rig.js` and `tools/build-parts.mjs`, replace the lamp parts with separate tongues and outlines, mask, five eye pairs, three hand shapes, and the Ghost's smoke and ember. Run `node tools/build-parts.mjs wick reed tallow glim`. Check each PNG, JSON, `motion.json` and new `.meta` files in `game/Assets/Lantern/Resources/Figures`. Record sheet sizes and peak simultaneous parts for the Lead. Show four tongues and the cheaper three without sparks or glow; show `Hand`, `Heart` and the ember. Only if solid ground cuts the line from body centre to hand does the drawn thread start where that line leaves the box.
3. **Health and signs.** Update `art/hud.js` and `playerHud` in `art/world-art.js`. Run `node tools/build-hud.mjs` for `Resources/Hud`. Keep the `lamp-*` and `lamp-out-*` names and the five cradles. Show all four badges alive and as Ghosts at 84 × 112 in `pictures/hud.png`. In `docs/sandbox/look/step-1/show.mjs` check the upright mask and flame as one shape at 24 px inside `friend-arrow`.
4. **Replace the old drawings.** Follow [the component and picture list](../design-system/new-heads.md#after-that-everything-that-still-shows-a-lamp-head). Update `art/stage.js` and the affected `components/*/preview.html` and `README.md` files. Run `node tools/build.mjs` then `node tools/build-pictures.mjs` (including `four.png`). Leave `game-*`, `look.mjs`, `check-csharp.mjs` and C# to the Lead when Unity can read the new parts.

**Done when** the moving picture and rebuilt drawings pass at game size, `node tools/check-colours.mjs` passes, `new-heads.md` records the commands, counts, eye sizes (at least 5 × 3), roof clearances, hand visibility through the swing and nearest danger colours (Wick to Snare at least 12), and the branch is handed off to the Art Director and Lead Programmer.

## 2. Game Designer: the spec and tickets of step 3

**Status (2026-12-26, 08:56):** **Lead Programmer PASS, QA FAIL on 5 slices** at `1a67efde` (Boiler Suit, coloured light, map, three City rooms, Tuning bell — Game Designer is mending them now; first starts `3C.1` and `3F.1` can be tested as they are). Kept here until merged.

**Branch:** `docs/step-3`. **Reviewed by:** Lead Programmer (can each ticket be built, and in what order?), QA (can each line be tested?).

**Read:** [step-2.md](../sandbox/step-2.md) (match its exact structure), [roadmap.md](../sandbox/roadmap.md) (step 3: *"A full Small World, 2000 × 600, with a map, better metal and the first evil"*), [lands.md](../sandbox/lands.md) (Bad Orchard, Lampcaps, *Leaf Deep*, Wheelhouse), [bosses-and-their-weapons.md](../sandbox/bosses-and-their-weapons.md) (**The Last Bite**, Tall Goodnight, Neverback, Wrong Way Up, Old Rustle, plus the four step-2 mini bosses that get their fights from step 3), [living-world.md](../sandbox/living-world.md), [gear-and-growing.md](../sandbox/gear-and-growing.md) (Accessories, cold iron, spare wicks, 4th slot, potions), [mob-numbers.md](../sandbox/mob-numbers.md), [coverage-user-list.md](../sandbox/coverage-user-list.md), and [terraria-features.md](../research/terraria-features.md) (present in the repo).

**What to make:** `docs/sandbox/step-3.md`, built just like `step-2.md`, holding no unapproved new design (every rule linked to its sheet):

1. **What you can do after step 3** — ending when *"four friends can each go their own way"* in a 2000 × 600 Small World, plus an explicit **Not in step 3** list.
2. **Open questions** — anything the sheets leave ambiguous or in conflict, each with an owner and a smallest sensible default.
3. **The tickets** — split into lands/bosses and World/life/gear, each with: what you can do afterwards, `Needs`, the rules-without-Unity part, whether rules can start now, and a clear cut order if step 3 runs long (noting our own land *Leaf Deep* is optional for the main road). Include: 2000 × 600 Small World, Bad Orchard + spreading, Lampcaps, *Leaf Deep*, Sunk City Wheelhouse, cold iron & Forge 3, **The Last Bite**, Tall Goodnight, Neverback, the map, Accessories, potions, Dot & Quests, happiness & great lamps, five traps, moon dial & full Event bar, spare wicks & 4th slot, four players in four places, and step 3 weapons/Armour/furniture.
4. **The order** for two to four programmers (non-clashing rows and shared-file rules) and **what could be wasted work** if step 1/2 playtests or `#26` change movement or Host load.
5. **Checked against the user's list** — every line of `coverage-user-list.md` / `terraria-features.md` that belongs to step 3 mapped to a ticket, and any step-3 feature missing a line flagged for QA.

**Done when** `docs/sandbox/step-3.md` has every section above, every link resolves, no step-3 row of `roadmap.md` or `coverage-user-list.md` is missed, and the branch is pushed for the Lead Programmer and QA to review.

### Then: mend the plan of step 3 after the Lead's FAIL

**Status (2026-12-26, 08:49):** **Lead Programmer PASS** at `1a67efde` — waiting for QA testability review.

**Branch:** `docs/step-3`, from its tip (3ec5fe36 or later: the Producer has changed section 2). **Reviewed by:** Lead Programmer (only the difference), then QA (whether every ticket can be tested). The line numbers are those of 3ec5fe36, `docs/sandbox/step-3.md`.

**Blocks the merge:**

1. **A circle** (lines 68, 71, 73, 93, 132–135): the Orchard, Lampcaps and Leaf Deep wait for all of 3D, and 3D.6 waits for those lands. Put 3D.1–5 first, then each land's weather with its land.
2. **3H before its own need** (lines 90, 97, 132–134): 3H.1 stands apart; what depends on 3A.2 comes after it.
3. **One chest given out twice** (lines 90, 106): 3A.5 and the 3Q that belongs to it are one branch, with one owner for each chest.
4. **3A.2 is too large** (line 90): the Dark Square with its wick is one slice; the rare finds and the check that twelve flames can be reached are others.

**In the same go:**

5. The four first starts are right. Say with them: 3S.1 is a test only, with a Host and three Guests; 3f.1 is on marked stone, 3F.1 with the forge and materials there are, 3C.1 in a test cellar; 3f.1 and 3C.1 have rules files of their own, and calls in the Host are queued.
6. Shared files (lines 142–146): add `Prices` and `PricesTests` beside `Item`; the common clock, `WorldHost.Tick`, and the tests of saves and messages.
7. Branch names in words: `3f` and `3F` differ only in the case, and Windows takes them for one.
8. What is measured (lines 154–157): 32 KB/s of Chunks for each Guest inside the 40 KB/s while loading (`technical-plan.md:56`); reversed digs side by side, and agreement one second after the last dig (`technical-plan.md:134`); a person's verdict on whether digging feels instant; both kinds of collider in the same run (`technical-plan.md:28`). Four separate 5 × 5 areas do not fit into 400 × 120: use made-up areas or a larger test World. Times for saving and loading are written down, with no limit made up.

## 3. Level Designer: the places of step 3

**Status (2026-12-26, 08:56):** **Done, unmerged** on `docs/places-step-3` (`5784c265`, with the Producer's two answers on `53292b1b`, only `docs/sandbox/places-step-3.md`). **In review** by Game Designer, QA, and Lead Programmer. Kept here until merged.

**Branch:** `docs/places-step-3`. **Reviewed by:** Game Designer, Lead Programmer.

**Read:** [lands-fit.md](../sandbox/lands-fit.md) (already settled the 2000 × 600 Small World layout: widths, depth bands, ground at row 420, dry basins for Low Fires — build on it, do not redo it), [lands.md](../sandbox/lands.md) (Bad Orchard, Lampcaps, *Leaf Deep*), [boss-rooms.md](../sandbox/boss-rooms.md), [boss-fights.md](../sandbox/boss-fights.md), [bosses-and-their-weapons.md](../sandbox/bosses-and-their-weapons.md), [ticket-lands-places.md](../sandbox/ticket-lands-places.md), [crooked-house.md](../sandbox/crooked-house.md), and [roadmap.md](../sandbox/roadmap.md) (step 3).

**What to make:** `docs/sandbox/places-step-3.md` (with ASCII drawings, exact column/row tables, and World-maker checks exact enough to become rule tests, as in `ticket-lands-places.md` and `crooked-house.md`):

1. **The 2000 × 600 Small World layout** — exact column bands (including mirroring), ground at row 420, underground/Caverns/Low Fires transitions, dry basins reserved for step 6 molten rock, and the Sunk City **Wheelhouse** placement under the Meadow.
2. **Bad Orchard (190 columns, evil 1)** — surface orchard layout, soft ground pockets, wasp holes, **The Last Bite**'s apple hall (about 44 × 30, entry shaft, safe fighting ledges, hooks), spreading buffer distance from the Meadow and Whitewood, and shrines/orbs.
3. **Lampcaps (in Caverns, rows 70–299)** — glowing mushroom caverns, bouncing cap spacing and ceiling clearances, natural caves vs player-planted surface caps, and connections to the Caverns road.
4. **Leaf Deep (220 columns, our own land)** — deep-leaf surface hollows, protruding roofs/chimneys/treetops, underground leaf tunnels and cellars, **Old Rustle**'s open leaf floor (≥ 40 columns), and **Wrong Way Up**'s arena (about 54 × 30) plus the tree room left behind after the win.
5. **Step 3 world places & checks** — five trap layouts (how each is spotted and avoided), shrines and signposts, **Tall Goodnight** and **Neverback**'s fighting spaces where not already fixed, and a Python-verified check of all drawings/clearances (no `dotnet`, no Unity).

**Done when** every drawing is checked by script, every choice has exact measurements ready for tests, and every open question names an owner.

## 4. Sound Composer: Mob strikes and player moves

**Status (2026-12-26, 09:00):** **Game Director PASS on all 16 sounds** on `sound/steps-1-2-part-2` (`fe054818` `[skip ci]`, `docs/sound-direction.md`, verdict on file 6; listening files 12.1 of 15 MB; nothing in the game). Keep levels, lamp and all takes. **Open for Sound Composer before the user listens:** pull `fe054818` first, then add a blind landing comparison with and without hurt at game levels (in place of the weight question); keep thread direction and run fatigue. **Game-audio implementation notes for later:** lower Mob strikes alone 6 dB over 10 ms, hold to 200 ms from a friend's half-volume hurt, restore over 50 ms (tested 540/540); on interrupted `heal`, fade the rise in 10 ms and play the final note only on success; make `tether-friend` softer with the next change to the game's own sounds; `mob-near` is not made yet. Kept here until merged.

**Branch:** `sound/steps-1-2-part-2` (from `origin/next-playtest`; files 1–5 including the mended Wick Snipper, Moth Lamp, `downpipe-runs`, and 3 Button Thief giggles are already merged in `docs/sounds/`). **Reviewed by:** Game Director (on what can be measured). **Only the user can hear them.**

**Read:** [sound-direction.md](../sound-direction.md) (especially the second verdict and "Next for the Sound Composer"), [docs/sounds/README.md](../sounds/README.md), [ticket-postman.md](../sandbox/ticket-postman.md) ("For the Sound Composer"), and `tools/compose_world_sounds.py`.

**The 6th listening file (decided by the Producer, 2026-12-26):** the limit for `docs/sounds/` goes from 10 to 15 MB. Leave files 1–5 as they are; make `6-player-and-strikes.wav` at 22050 Hz, mono, like files 3 and 4.

**What to make** (plain waves and noise by our own code, fixed seeds, dry files — room space is added by the game later; write drafts to `audio-drafts/`, **nothing** in `Resources/Audio` or `GameSound.cs` yet):

1. **Shared Mob strikes (`mob-<material>-strike`):** `cloth`, `wood`, `metal`, `jelly`, `stone`, `ice`, so every warning is followed by its blow. Check that each pairs cleanly after its warning without masking boss warnings.
2. **Player and friend core moves** (heard more than anything but digging — must never tire): `tether-hold`, `tether-let-go`, `heal`, `jump`, `land`, `dash`, `lamp-touched` (the single tick when lighting a dead street lamp, kept distinct from the other three ticks per mend 5).
3. **Optional small add-ons while here:** `place-brick` slightly lower if it stays ≥ 7 dB from placed stone and ore (Director note 6), and the three Lost Postman sounds (`letter-batted`, `postman-bow`, `map-read`) if they fit cleanly in the listening file. Leave `tether-friend` loudness (-22 to -24 LUFS) as a note for the next `Resources/Audio` update.

**Check yourself:** length, peak, loudness (LUFS), no clipping, no clicks at ends, dB separation matrix against warnings/digging/Rarities, and boss-warning clearance. Update `docs/sounds/README.md` with the second-by-second guide, numbers, and short questions for the user's ears.

**Done when** the script reproduces identical files, all measurements pass the Director's aims, the listening file and `docs/sounds/README.md` are pushed, and the branch is handed to the Game Director.

## 5. Art Director and Designer: first repainting of the Long Meadow

**Branch:** `art/meadow-repaint-1` (from `origin/next-playtest`, where `pictures/meadow-style-day.png` and `-night.png` are merged). **Reviewed by:** Art Director (judges every sheet against `style.md`).

**Decided by the Producer, 2026-12-26:** begin with the three **Repaint** sheets alone. The Art Director moves to `codex` when the turn comes. The old Designer thread is gone; the painting is a delegated task for the image role, one sheet at a time, with this brief in full.

**Read:** [style.md](../design-system/style.md) (especially [Verdict on existing art](../design-system/style.md#verdict-on-existing-art) and [What stays our own](../design-system/style.md#what-stays-our-own)), [pictures/meadow-style.md](../design-system/pictures/meadow-style.md), [painted-meadow.md](../design-system/painted-meadow.md), and [painted-first-minutes.md](../design-system/painted-first-minutes.md).

**Direction and refinements to carry in from the trial verdict (`STATE.md`):**
- Follow the approved Long Meadow trial (`meadow-style-day.png`, `-night.png`) and the reusable painter direction in `style.md`.
- Apply all five trial refinements: **more shadow under Crumb's bun**, **heavier dark side on flames**, **livelier varied ink lines on figures** (matching the oak's line energy), **clearer clock mask on Wick**, and **a broad bronze blade that does not look like a carrot**.
- Never name the reference game or attach external pictures in prompts; keep every original file, cut coordinate, pivot and prompt in git (LFS for PNGs).

**What to repaint first (the three Long Meadow / first-minutes sheets marked `Repaint` in `style.md`):**
1. **Meadow sheet 9 — Oak leaves:** interlocking shadow masses, unequal cut sky holes, fine leaf edges grouped only where light enters (replaces the stacked glossy cushions).
2. **Opening sheet 1 — Ordinary Gulp:** uneven jelly skin with pooled dark underside and one short reflection, two small wandering dark eyes, six separate contents breaking the top with the guarded side legible.
3. **Opening sheet 4 — Crumb:** broad overlapping shapes with a deep fold under the oat cap, wooden head, pin, eyes, apron, shoes, separate knocking arm and bun (with stronger shadow under the bun). Repeat the pocket and warm-light danger-colour tests.

*(The ten Meadow and three opening sheets marked **Script** stay for code/Artist work so no painter time is spent on scriptable colour/contrast passes; Art Director confirms the final order before painting begins.)*

**Done when** each repainted sheet passes the Art Director's full-size, quarter-size, greyscale, silhouette, and OKLab danger-colour checks (≥ 8 from every danger, warm-lamp lit check included) and verdicts + cuts are recorded in `painted-meadow.md` / `painted-first-minutes.md`.

## 6. UI/UX Designer: the screens of step 3

**Status (2026-12-26, 08:56):** **In progress** on `docs/screens-step-3`.

**Branch:** `docs/screens-step-3` (checked: no step-3 screens branch exists; `screens-two.md` covers step 2 and high-level future placeholders, not step 3's exact screens). **Reviewed by:** Game Designer (rules match), Writer Designer (wording when back).

**Prerequisite for the Producer before sending:** none left. The thread is on `codex_2`, and Q3, Q4, Q6 and Q10 are decided as recommended (`docs/step-3` `3ec5fe36`, §2).

**Read:** [screens-two.md](../sandbox/screens-two.md) (especially sections 1, 2, 3, 7 — build on it, do not repeat what is already settled), `docs/sandbox/step-3.md` (currently on `origin/docs/step-3` `1a67efde`, once merged — especially §2 Q3/Q4/Q6/Q10 and the Accessories/map/potions/Quests tickets), [roadmap.md](../sandbox/roadmap.md) (step 3), [gear-and-growing.md](../sandbox/gear-and-growing.md) (Accessories, potions, spare wicks), [living-world.md](../sandbox/living-world.md) (Dot, Quests, happiness, great lamps), [world.md](../sandbox/world.md) (map, moon dial), and [words-step-2.md](../sandbox/words-step-2.md).

**What to make:** add the step 3 screen sketches and exact keyboard + controller rules to `docs/sandbox/screens-two.md` (or a linked `docs/sandbox/screens-three.md` if `screens-two.md` is getting long), keeping all rules of `screens-two.md` (≥ 27 px text, never colour alone, four-corner focus frame, `python tools/screens_check.py` = 0 faults):

1. **The full-screen World map (step 3):** not sketched anywhere yet. Show fog of war (unexplored vs explored), zoom/pan on mouse + controller, player/friend/boss/lamp/shrine/chest marks, owner pins on the map (per `step-3.md` Q3: full map and owner pins in step 3, shared light during Visits, 5 s after a hit before lamp travel; minimap and Long Thread wait for step 4), and how it fits 1920 × 1080 and 1280 × 720 without hiding a hit that closes it.
2. **Accessories as step 3 ships them:** trim the 3-leaf Gear view in `screens-two.md` to what exists in step 3 (**3 Accessory slots growing to 4 after *The Last Bite* — a spare wick gives Light only, flagged by the Game Designer**; Armour, tools — without step 4–8b saved sets, dyes, vanity, or Class Pins), including swap, duplicate refusal, and reading effects.
3. **Potions and active effects (step 3):** quick-drink / buff key, the active effects strip (icons, remaining time, cancel on keyboard and controller; per `step-3.md` Q4: two 5-minute timed potions, refresh same, warn and replace oldest on third), potion-wait timer, and what shows when no potion is in the bag.
4. **Dot and Quests (step 3):** Dot's daily/repeatable Quest offer screen (per `step-3.md` Q6: feasible jobs only, no expiry, next Night saved at Bright), active Quest card/reminder (separate from Crumb and Peg's step 2 one-offs), completion/reward panel, and refusal when a Quest is already active or bag is full. Also note Resident happiness and great-lamp status where it appears on a Resident's shop/door screen.

**Check:** run `python tools/screens_check.py` — 0 faults, no clashing keys. List every new quoted UI string at the end for the Writer.

**Done when** all four step 3 screen groups have sketches, controller + keyboard flows, edge/refusal states, 0 `screens_check.py` faults, and a clean list of new strings for the Writer.

## 7. Marketing: step 3 name search (asleep for now)

**Status:** **no real work right now — leave Marketing asleep.** Checked all sheets added or changed since [names-step-2.md](../research/names-step-2.md) (`ca16ac4e`):
- *The Other Boot*, *Returned Post*, *Nobody Home* and *Stamp* are already searched and cleared in [names-checked.md](../sandbox/names-checked.md).
- *House nail*, *Latchkey* and *Map letter* are plain English nouns (explicitly noted as plain words in `words-step-2.md`).

Wake Marketing only after **Brief 2 (`docs/step-3` `1a67efde`, once merged)** or **Brief 8 (Writer)** introduces new non-plain names not already in `names-checked.md`.

## 8. Writer Designer: remaining step 2 words

**Available:** **2026-12-27, 13:00** (when `claudeAgent_2` resets). **Branch:** `docs/words-step-2-rest`. **Reviewed by:** Game Designer / Producer.

**Read:** [words-step-2.md](../sandbox/words-step-2.md) (especially sections 4, 5, 7), [ticket-boot.md](../sandbox/ticket-boot.md) ("Before building and first play"), [ticket-postman.md](../sandbox/ticket-postman.md) ("Every line of text"), [night-stall.md](../sandbox/night-stall.md), and [ticket-land-weapons.md](../sandbox/ticket-land-weapons.md) (merged thread moves).

**What to make** (update `docs/sandbox/words-step-2.md`, keeping the 60-character limit and no button names):

1. **The Other Boot (2S, `ticket-boot.md`):** currently missing from `words-step-2.md`. Write `item.other_boot` (name, `.card`, `.trick`, `.more`), Crumb's "What is this for?" source lines (the stall for 10 tickets and the Cross Boot with luck), and any missing stall-purchase refusal lines.
2. **Lost Postman review (2T, `ticket-postman.md`):** review and polish `help.letter_bat` (*"Hit a letter back"*) and `letter.friend` (*"Do not hit the Postman."*), which UI/UX supplied and the Producer took provisionally on 2026-12-26; verify all ten Postman help/notice/refusal lines fit the 676 / 560 px help-line width.
3. **Night of Lost Things check (2R, `night-stall.md`):** check the blocked-stall lines already in `words-step-2.md` (`night.no_stall_left/right`, `night.wait_floor/air/built`, `refuse.protected.stall`) against final `night-stall.md`, and add any missing line for stall goods/tickets.
4. **Seven land weapons' `.thread` lines (`#91`):** replace the temporary `.more` placeholder notes in section 5 of `words-step-2.md` with exact `.thread` lines matching the merged thread moves in `ticket-land-weapons.md`.
5. **Step 3 sign wording (`docs/places-step-3` `53292b1b`):** once `places-step-3.md` is merged, write the sign wording owned by the Writer there.

**Done when** `ticket-boot.md`, `ticket-postman.md`, `night-stall.md` and `#91` have zero missing or provisional keys in `words-step-2.md`, and any new non-plain names (if any) are flagged for Marketing.
