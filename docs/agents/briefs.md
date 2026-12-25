# Briefs: what a role is sent when its line comes up

Kept by the **Assistant Producer**, together with [the queue](roster.md). Each brief can be sent as it stands, with the common part. A brief goes out once; when the work is merged, it is deleted here.

## The common part, for everybody

- Read `CLAUDE.md`, [STATE.md](../STATE.md) and the files your brief names. Use the words of `GLOSSARY.md`.
- Work in your own worktree, on the named branch from `origin/next-playtest`. Never in somebody else's.
- **Push after every small step.** Sheets and pictures only: `[skip ci]` in the message.
- **No Unity, no `dotnet`, no helpers of your own.** One heavy script at a time: the PC has 8 GB, and others are working.
- The repository is public: nothing private in it, no names of people, no keys.
- `docs/design.md` and [the decisions](../decisions.md) stand. Something missing or in conflict: write it down as a question with an owner, take the smallest sensible way, and go on.
- You do not merge. At the end tell the Producer and the Assistant Producer: branch, commit, what is left open. Then end your turn, so that the next role can start.

## Artist and Animator — after sheet 2

**Status (21:46):** paused until 23:00 (5-hour limit; Producer wakes). **First on waking:** review the masks of `docs/screens-step-2` (`c1e2abf9`).

**Visual direction ([decision 74](../decisions.md)):** read [style.md](../design-system/style.md) before drawing or exporting anything. **The Long Meadow trial (`art/meadow-style-trial`, `873ee2f1`) is approved as the direction** (`0a40f5d4`, with the Art Director's three tweaks; the user may still say otherwise). Paint/work one land at a time, the Long Meadow first. Under [the reuse verdict](../design-system/style.md#verdict-on-existing-art), masks' parts and the HUD are **Script** changes (vary outer ink, drop metal bevels, unite fire tongues around one core, give coat folds one joined dark and hands one light plane, simplify smoke, quiet heavy HUD borders).

Work on `art/masks-parts` after [sheet 2](../design-system/new-heads.md#sheet-2-verdict) is merged (`366c91f2`) and the user approves the trial look. Paths below start in `docs/design-system/`. Push each step separately. The Art Director reviews the pictures and the Lead Programmer reviews the exported parts.

1. **Show motion first.** Use `art/mask-art.js`, `art/lantern-art.js`, `art/lantern-motion.js` and `tools/moving.mjs` for a short `pictures/heads-moves.png` at 77 pixels per Block, scale 0.8. Run into a swing and release, facing both ways. Keep the open hand clear of the blade and the raised fist clear of the mask. Show Reed passing under 2, 1.5 and 1 Block, fire ducking fast and rising slowly, Glim crossing a Toll, a hit, the last flame and a Ghost reviving eyes last. Get the Art Director's look before cutting parts.
2. **Export all four.** In `art/lantern-rig.js` and `tools/build-parts.mjs` replace the lamp parts with separate tongues and outlines, mask, five eye pairs, three hand shapes and the Ghost's smoke and ember. Run `node tools/build-parts.mjs wick reed tallow glim`. Check each PNG and JSON, `motion.json` and new `.meta` files in `game/Assets/Lantern/Resources/Figures`. Record sheet sizes and peak simultaneous parts for the Lead. Show four tongues and the cheaper three without sparks or glow. Show `Hand`, `Heart` and the ember. Only if solid ground cuts the line from body centre to hand does the drawn thread start where that line leaves the box.
3. **Health and signs.** Update `art/hud.js` and `playerHud` in `art/world-art.js`. Run `node tools/build-hud.mjs` for `Resources/Hud`. Keep the `lamp-*` and `lamp-out-*` names and the five cradles. Show all four badges alive and as Ghosts at 84 × 112 in `pictures/hud.png`. In `docs/sandbox/look/step-1/show.mjs` check the upright mask and flame as one shape at 24 pixels inside `friend-arrow`.
4. **Replace the old drawings.** Follow [the component and picture list](../design-system/new-heads.md#after-that-everything-that-still-shows-a-lamp-head). Update `art/stage.js` and the affected `components/*/preview.html` and `README.md` files. Run `node tools/build.mjs` then `node tools/build-pictures.mjs`. Include `four.png` in the rebuild. Leave `game-*`, `look.mjs`, `check-csharp.mjs` and C# to the Lead when the game can read the new parts.

**Done when** the moving picture and rebuilt drawings pass at game size, `node tools/check-colours.mjs` passes and `new-heads.md` records the commands, counts, eye sizes (at least 5 × 3), roof clearances, hand visibility through the swing and nearest danger colours (Wick to Snare at least 12). Hand off the branch for the Lead's comparison before the new parts replace the old ones in play.

### After the masks' parts (in this order)

1. **Review `docs/screens-step-2` (`c1e2abf9`):** check the character-making masks and room for pictures (door icons, umbrella, 15 colour patches, 4 back walls). Wireframes got **Stays** in [style.md](../design-system/style.md), so this review does not wait for the trial verdict.
2. **Painted Long Meadow and opening five (only after the user approves the trial look):** all 14 Meadow paintings ([painted-meadow.md](../design-system/painted-meadow.md)) and all 5 opening paintings (`88532db7`, [painted-first-minutes.md](../design-system/painted-first-minutes.md)) are merged as layout/cut references, **not** as the final style. Follow [the reuse table in style.md](../design-system/style.md#verdict-on-existing-art): 2 Meadow sheets (master, oak leaves) and 2 opening sheets (Ordinary Gulp, Crumb) need **Repaint**; the rest are changed by **Script** (preserving measured cuts, pivots, the 154 × 87 px Workbench fit, Crumb's tucked bun offer, the Gulp's turn guard check, and the warm-lamp danger-colour checks).

## 3. Sound Composer: the first sounds of steps 1 and 2

**Status (20:55):** paused until 23:00 (5-hour limit; Producer wakes). **Next on waking:** make a new file 5 (`docs/sounds/5-mobs.wav`) on `sound/steps-1-2` following the Game Director's review. Files 1–4, the two mends (`e9a5a6ba`), and the updated plan tables (`af7b56de`) are pushed and wait for the user's ears; nothing is in the game.

**Branch:** `sound/steps-1-2`. **Reviewed by** the Game Director, on what can be measured. **Nobody of us can hear:** no sound is called good before the user has listened. So make that easy (below).

**Part 1 (the plan) is merged (`3bdb920f`) with the Game Director's PASS and five mends.** Start at part 2 below. Read "The Game Director's verdict" in [sound-direction.md](../sound-direction.md) first: digging, placing and picking up can begin now; each mend comes before the sounds it names (especially mend 4 for Rarities 5 and 6: short, dry strokes, not a bell that rings on; skip `place-refused`, `wall-down`, `wall-up`, `paint-scrape`; and keep footsteps to three groups).

**Read:** [sound-direction.md](../sound-direction.md) (including the verdict and five mends), `tools/compose_audio.py`, the Rarities in [weapons-and-rarity.md](../sandbox/weapons-and-rarity.md) section 3, [step-2.md](../sandbox/step-2.md) section 1, and `BlockKind` in `game/Assets/Lantern/Rules/Block.cs` (all land Blocks — snow, frozen soil, ice, sand, sandstone, cut sandstone, clear ice — are now merged in `next-playtest`).

**The first sounds, in this order:**
1. **Digging,** three each so that it does not rattle: a blow and the Block breaking. Not one set for each kind but by what it is made of: stone (also hard stone, sandstone, cut sandstone), ore, timber, brick, soil (also meadow soil, frozen soil), loose (rubble, silt, sand, snow), glass and ice (also clear ice). A refused dig (`dig-refused`) sounds different.
2. **Placing** for the same groups (skip `place-refused` — plays `refused`).
3. **Rarities.** There are six; Quiet is silent, so five sounds. Thin and glassy, never like Old Hush's Toll; Rarities 5 and 6 are short, dry strokes per mend 4.
4. **Picking up** (heard hundreds of times: short, soft, never tiring), **crafting,** and a refusal (`refused`).

**Rules:** plain waves and noise by our own code, no samples. Every warning of a boss must still be told apart over it. Seeds are fixed, so the same command makes the same file.

**Where they go:** the script writes them to `audio-drafts/` (Git ignores it). **Not into `Resources/Audio` and not into `GameSound.cs` yet:** that needs Unity to be tested. For the user, put **one listening file for each of the four groups** into `docs/sounds/`, with a page that says second by second what is heard; together under 10 MB (`.wav` goes to Git LFS).

**Check yourself, since nobody hears:** length, peak and loudness of each file, no clipping, no click at start or end, and that the groups differ (where their energy lies, as numbers in the page). The script needs `numpy`, which the PC's Python does not have: put it in a virtual environment outside the repository.

**Done when** the four listening files are pushed, the five mends affecting them are honoured, and the questions for the user's ears are written at the end of the page.

## 4. UI/UX Designer: making a character with masks, then the screens of step 2

**Status:** done on `docs/screens-step-2` (`c1e2abf9`, with the Writer's sentences put in and 0 faults in `screens_check.py`). Producer decided yes to all five design points. Waits only for the Artist's review of the masks (at 23:00), then merge.

**Branch:** `docs/screens-step-2`. **Reviewed by** the Artist (masks, room for pictures) and the Writer (every sentence). Sheets only, no code.

**Read:** [screens-two.md](../sandbox/screens-two.md): "Making a character", "Build mode", "Paint", "What is this for?", section 7; [screens-and-controls.md](../sandbox/screens-and-controls.md): "A Resident's shop", "Choosing a character and a World"; [the rules for mask and flame](../design-system/README.md#the-players-mask-flame-and-hands); [decision 73](../decisions.md).

**Part 1, push it alone: making a character.** 4 masks and 4 flame shapes, chosen freely, instead of 8 lamps, 6 candle shapes, 8 lamp metals and 3 glasses. Settled: four flame **colours,** two players in one World never have the same one; the height of body and coat belongs to the mask.
- Go through every row of the old table and say what becomes of it. Eyes must stay nearly white and 5 pixels high; "on top" must keep to "What is worn on the head".
- Say which rows step 1 has and which step 4. Work out the number of different figures anew.
- Everything else that shows a **lamp as a sign for a player** follows: friends' rows, the arrow, the lists of characters, "Wick wants to come". Found metals and glasses in `filling-gaps.md` (rows "Lamp metal", "Glass of the lamp") are the Game Designer's: list them as a question.

**Part 2: the screens of step 2,** each as a sketch in the style of the sheet, with keyboard and controller, and what stands there when something is missing:
1. **The door** ([what a room needs](../sandbox/crafting-and-home.md#what-makes-a-room-count)): E shows small pictures of what is there and what is missing. There is no sketch yet. Show also: a gap somewhere, too small, too large, sick ground near, somebody lives here already.
2. **Crumb's shop.** The sketch shows things that come later: Tunings, "happy, 10% less", potions other than the Rest potion, the Washing Line. Draw it as step 2 has it ([who sells what](../sandbox/crafting-and-home.md#who-sells-what-steps-2-to-4)), with swap 3 for 1, buy back until you leave, and too few coins.
3. **Paint** without coatings (5a), and with **Peg's 15 colours** ([paint](../sandbox/machines-and-building.md#paint-step-2-coatings-step-5)): what do the other 12 patches show?
4. **The four back walls** in build mode ([back walls](../sandbox/crafting-and-home.md#back-walls-step-2)).
5. **The plain Event bar** of the Night of Lost Things: face, name, count.

**Check:** `python tools/screens_check.py` after every change of the key table: 0 faults. No key gets a second meaning in the same situation.

**Done when** no screen of steps 1 and 2 speaks of a lamp as somebody's head, and each of the five has a sketch and its rules.

## 8. Level Designer: a look at what was built, and the crooked house before and after

**Status (21:46):** **done on `docs/places-step-2` (`147f48f4`)** — `ticket-crumb.md` (2G, includes Lead's review; use `147f48f4` for implementation), `crooked-house.md` (2L, `311f97c9`), `night-stall.md` (2R, `f9dbcc53`), and three yes answers in `ticket-lands-places.md` (`b1edfcd0`). Python drawing checks passed (128 enclosed Spots, 5 twin pairs 12–28 apart, valid shafts across all 120 Whitewood & 42 Dunes arrangements, mirrored too). Open: Game Designer owns Resident fall triggers and LD review; Writer owns blocked stall lines. Ready for review and merge.

**Branch:** `docs/places-step-2`. **Reviewed by** the Game Designer.

**What the queue first asked for is built and merged in `next-playtest` (`50bbb6a1`):** the crooked house stands in every World (`MeadowDrawings.CrookedHouse`, 20 × 12, two hooks), Crumb's pocket lies under the start, and the stall's plot is the open place of the Night. Do not draw them again.

**What is really left:**
1. **Say yes or no to what was decided without you.** [ticket-lands-places.md](../sandbox/ticket-lands-places.md) (now merged in `next-playtest`) has three notes "Level Designer, object if you see it otherwise" (slices 1, 4, and 2 with 3). Answer under each, with a reason if it is a no.
2. **The crooked house, twice, for ticket 2L:** in the fight (where stove, table and chairs stand and how far a Gust pushes them) and **after the win,** when it is the player's. Then it must count as a room as it stands: walls, a door, a light, a table and a chair, by [the rules of a room](../sandbox/crafting-and-home.md#what-makes-a-room-count). Today both doors are open gaps 3 high: say what closes them, and when.
3. **Crumb's way home** (2G): from a pocket 1 wide and 2 high, 7 Blocks down, to the start and to a first room. Which shaft can they climb, what if the player dug straight down, where do they wait?
4. **The Night of Lost Things** (2R) on the stall's plot: where the stall stands, and where twins may appear so that finding both is a short walk and not a search. Use the numbers of [the night](../sandbox/mob-numbers.md#step-2-the-night-of-lost-things).

**Read besides:** [boss-rooms.md](../sandbox/boss-rooms.md#nobody-home), [first-world-maker.md](../sandbox/first-world-maker.md) section 11, [bosses-and-their-weapons.md](../sandbox/bosses-and-their-weapons.md) section 10.

**Form:** rooms drawn as text in the sheets, as in `boss-rooms.md`, each with a table of what stands where. No World can be made here, for that needs `dotnet`.

**Done when** 2 to 4 are exact enough to become tests, and each open question has an owner.
