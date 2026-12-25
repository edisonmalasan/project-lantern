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

## 2. Artist and Animator: sheet 2 of the new heads

**Branch:** `art/masks-sheet-2`. **Reviewed by** the Art Director. The user's yes is not waited for ([decision 73](../decisions.md)).

**Goal:** one or more sheets that prove the four masks and flames in every situation of the game, before any part for Unity is changed.

**Read:** [new-heads.md](../design-system/new-heads.md), above all "Sheet 2"; [the rules for mask, flame and hands](../design-system/README.md#the-players-mask-flame-and-hands); sheet 1, `docs/design-system/pictures/heads-1.png`.

**Start from:** `art/mask-art.js` (its `POSE` knows only `idle`; the others are in `POSES` of `lantern-art.js`) and `tools/heads-sheet.mjs`. Make a second script beside it, so that sheet 1 can still be drawn.

**On the sheet,** at game size (77 pixels a Block, figure at 0.8), the hard ones also twice as large:
1. The other poses of `POSES`, and the new one: bent forward in a gap 1 Block high.
2. The flame at five, three and one flames of health; ducking under a roof 2 and 1.5 Blocks high.
3. The four Ghosts, floating and half revived.
4. "Fierce" eyes that differ clearly from eyes at rest.
5. Two masks with each other's flame.
6. One brow plate in its three widths on the four masks, and one hat.

**Measured in the finished picture, and written into `new-heads.md`:** distance to the four danger colours (at least 12 for Wick's flame to a Snare), eye size, the hand's distance from the middle of the body in the leaning poses, heights.

**Not now:** parts for Unity, `Resources/Figures`, the health display, the C# side, the old pictures with lamp heads. They come after the Art Director's PASS and are a brief of their own.

**Done when** the pictures are in `docs/design-system/pictures/heads-2*.png`, one command draws them again, and `new-heads.md` says what was measured and where a rule was not met.

### The two poses that came back

The sheet is drawn; the Art Director returned two poses and passed the rest. **Go on from `art/masks-verdict-2`** (44c44f3b), which has your sheet and the verdict, "Sheet 2 verdict" in `new-heads.md`. Push to `art/masks-sheet-2`.

1. **Swing, first.** The raised fist is hidden behind the mask on all four. Try `arms[0] = [112, 126]` in the mask pose. The eyes stay clear.
2. **Run.** The open hand needs an outline of its own, above the blade and apart from the other fist. Try `arms[0] = [-88, -60]`.

Both are suggestions: judge by eye at game size. Leave the shared lamp poses alone. Draw `heads-2-poses.png` again, the other two pictures only if they change, and update the hand measurements. Then back to the Art Director.

## 3. Sound Composer: the sound plan of steps 1 and 2, and the first sounds

**Branch:** `sound/steps-1-2`. **Reviewed by** the Game Director, on the plan and on what can be measured. **Nobody of us can hear:** no sound is called good before the user has listened. So make that easy (below).

**Read:** [sound-direction.md](../sound-direction.md), whose five ideas stay; `tools/compose_audio.py`; the Rarities in [weapons-and-rarity.md](../sandbox/weapons-and-rarity.md) section 3; the "Sound" rows in [first-weapons.md](../sandbox/first-weapons.md); [step-2.md](../sandbox/step-2.md) section 1; what each land sounds like in [lands-table.md](../sandbox/lands-table.md); the knock in [crafting-and-home.md](../sandbox/crafting-and-home.md#somebody-is-knocking-how-they-arrive).

**First the plan,** a new part of `sound-direction.md`, one table: every sound of steps 1 and 2, its file name, what it must tell the player, who hears it (you, friends near, all), how loud beside the others, and which come first. Weapons, Mobs, Great-Uncle Gulp, the lands' music and the night are in the plan, not in the first sounds.

**Then the first sounds, in this order:**
1. **Digging,** three each so that it does not rattle: a blow and the Block breaking. Not one set for each kind but by what it is made of: stone (also hard stone, sandstone), ore, timber, brick, soil (also frozen), loose (rubble, silt, sand, snow), glass and ice. The kinds are in `BlockKind`; snow, ice and sand are on `feat/lands-in`. A refused dig sounds different.
2. **Placing** for the same groups.
3. **Rarities.** There are six; Quiet is silent, so five sounds. Thin and glassy, never like Old Hush's Toll.
4. **Picking up** (heard hundreds of times: short, soft, never tiring), **crafting,** and a refusal.

**Rules:** plain waves and noise by our own code, no samples. Every warning of a boss must still be told apart over it. Seeds are fixed, so the same command makes the same file.

**Where they go:** the script writes them to `audio-drafts/` (Git ignores it). **Not into `Resources/Audio` and not into `GameSound.cs` yet:** that needs Unity to be tested. For the user, put **one listening file for each of the four groups** into `docs/sounds/`, with a page that says second by second what is heard; together under 10 MB (`.wav` goes to Git LFS).

**Check yourself, since nobody hears:** length, peak and loudness of each file, no clipping, no click at start or end, and that the groups differ (where their energy lies, as numbers in the page). The script needs `numpy`, which the PC's Python does not have: put it in a virtual environment outside the repository.

**Done when** the plan covers every line of steps 1 and 2, the four listening files are pushed, and the questions for the user's ears are written at the end of the page.

## 4. UI/UX Designer: making a character with masks, then the screens of step 2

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

## 5. Designer: the paintings of the Long Meadow

**Branch:** `art/meadow-paintings`. **Reviewed by** the Art Director, **one painting at a time:** push one, say so, and begin the next while they look.

**Goal:** the 11 paintings of the Long Meadow that are still missing. Three of the 14 are done: the master picture, the earth and the edge of grass.

**Read:** [painted-meadow.md](../design-system/painted-meadow.md) (the list, sizes and pass rules), `docs/design-system/meadow-words.txt` (the words that worked), [decision 72](../decisions.md): **painted earth, drawn grass.**

**In this order:**
1. **The far view:** clouds, far hills, middle hills with meadow, trees and hedges from afar, the mill with its sails apart.
2. **The oak:** the wood in pieces, with one long bare branch for the hook; then about six clumps of leaves.
3. **Flowers and high grass** (white, pale blue, pale yellow), **hazel and bushes** (stems apart from leaves).
4. **Field stone in moss,** 16 × 16 Blocks, made like the earth. Then the small things in the earth.

**Rules for every one:**
- `hill-ram-master.png` and `meadow-master.png` go along with every request. Soft light from the upper left. No writing, people or frame.
- **No red, pink, violet or bright orange:** those are the colours of danger. Nothing comes nearer to them than 8, measured as the sheet says.
- What is far is paler and quieter, without dark outlines.
- What must be cut out stands on flat magenta `#ff00ff`, at least 40 pixels apart.
- **At most three tries for each.** Then take the best and write down what is wrong with it.

**Not now:** other lands, Mobs, items, anything in Unity's folders. Your 64 items of the audition are in no branch we use; the Art Director looks at them later (line 9 of the queue).

**Done when** each painting is in Git LFS beside the first three, with its words in `meadow-words.txt`, its measured distance to the danger colours in the sheet, and the Art Director's PASS.

## 6. Writer Designer: the words of step 2

**Branch:** `docs/words-step-2`. **Reviewed by** the Game Designer. New names go to Marketing afterwards.

**Goal:** a new sheet, `docs/sandbox/words-step-2.md`, with every word a player reads in step 2, so that nobody who builds has to invent one.

**Read:** [words-step-1.md](../sandbox/words-step-1.md) (its form and its rules hold: a key for each text, 60 characters at most, no button names), [step-2.md](../sandbox/step-2.md), `GLOSSARY.md`, [people-and-firsts.md](../sandbox/people-and-firsts.md), [names-checked.md](../sandbox/names-checked.md). What exists in the code is `ItemKind`, `MobKind` and `ObjectKind` on `feat/lands-in`; read them there, for more is on that branch than on `next-playtest`.

**What is there already, do not write it twice:** the signposts, Crumb's tips and rumours, the Gear page ([words-later.md](../sandbox/words-later.md)).

**In this order, one push for each:**
1. **Items:** name, card and, where it has one, trick and thread, for all Items since the Gulp: what the Meadow, the Whitewood and the Dunes give, Great-Uncle Gulp's gifts, the *Lamplighter's* set, the Rest potion, the weapons of 2M, 2O and 2P, the four back walls.
2. **A new name for the "lamp cage".** Heads are masks now, and the piece is a plate on the brow. Propose one with a reason. List every place that says the old one: `Item.cs`, `RecipeTests`, `tools/recipes.json` and the sheets. **Change the sheets only;** the Item Programmer changes code and recipes in one step, because a check compares them.
3. **Mobs, plants and things in the World,** as in step 1.
4. **Crumb and Peg:** the shop with its refusals, "What is this for?", what is missing in a room, and the two first Quests, [Hand on the bun and Hang the door](../sandbox/crafting-and-home.md).
5. **The seven weapons of the lands** (2j) and the rest of the Dunes and Caverns, whose names are on paper only.

**Done when** no Item, Mob or object of `feat/lands-in` lacks its words, a list at the end says which names nobody has searched yet, and a second list says what the sheets left open.

## 7. Game Designer: the tickets of 2h and 2j, and the balance of stage 2

**Branch:** `docs/dunes-and-weapons`. **Reviewed by** QA (can each line be tested?) and the Lead Programmer (can it be built, and in which order?).

**Goal:** two tickets that a programmer can build without asking you.

**Read:** the numbers in [first-lands-mobs.md](../sandbox/first-lands-mobs.md#the-singing-dunes) and [weapons-by-step.md](../sandbox/weapons-by-step.md#step-2) ("The seven of the lands"). For the form, [#85](https://github.com/edisonmalasan/project-lantern/issues/85) for Mobs and [#84](https://github.com/edisonmalasan/project-lantern/issues/84) for a weapon.

1. **2h, the six of the Dunes.** Sheets first: what "exactly" is for Seven Coats and the Summer Beetle, for each of the six, with tests at the edges of each number. Then the ticket, in slices, each with what it needs. Take over what #85 builds (another shape from a share of health on, parts that count double or not at all); do not describe it anew. The Four-Hump gives a chest and cannot be hurt: say how it fits the lists and `AttackTurns`.
2. **2j, seven weapons.** "Exactly" for *Conker, Icicle, Thigh Bone, Snow Roller, Camel Spit, Cold Nose, Long Sting*, as for the Sleepy Bells: who decides, what the other PC sees, what happens at a fall, on leaving, on a boss. **Conker winds round posts and hooks, and Long Sting is the first Line:** say which of the two needs new rules, and put it last.
3. **One light and one thing to wear for each land.** Several things to wear are named in the drops; the lights are not. Say which they are, and give the materials without a use a recipe. The list is under "What I doubt" in `first-lands-mobs.md`. Recipes go into `tools/recipes.json` only in ticket 2j itself, but write them so that they can be copied.
4. **The balance of stage 2:** the seven weapons against their Class, and the six Mobs against 40 health and a hit of 26. Add to `tools/balance.json` what is missing, then run `python tools/balance.py` and `python tools/balance_test.py`.

**Not in it:** new creatures or weapons, the Caverns (2i).

**Done when** both tickets are written as text in `docs/sandbox/ticket-dunes.md` and `ticket-land-weapons.md`, the balance runs without a fault, and both reviewers have said yes. Then open them on GitHub.

## 8. Level Designer: a look at what was built, and the crooked house before and after

**Branch:** `docs/places-step-2`. **Reviewed by** the Game Designer.

**What the queue first asked for is built already,** on `feat/lands-in`: the crooked house stands in every World (`MeadowDrawings.CrookedHouse`, 20 × 12, two hooks), Crumb's pocket lies under the start, and the stall's plot is the open place of the Night. Do not draw them again.

**What is really left:**
1. **Say yes or no to what was decided without you.** [ticket-lands-places.md](../sandbox/ticket-lands-places.md) has three notes "Level Designer, object if you see it otherwise" (slices 1, 4, and 2 with 3). The newer text is on `feat/lands-in`. Answer under each, with a reason if it is a no.
2. **The crooked house, twice, for ticket 2L:** in the fight (where stove, table and chairs stand and how far a Gust pushes them) and **after the win,** when it is the player's. Then it must count as a room as it stands: walls, a door, a light, a table and a chair, by [the rules of a room](../sandbox/crafting-and-home.md#what-makes-a-room-count). Today both doors are open gaps 3 high: say what closes them, and when.
3. **Crumb's way home** (2G): from a pocket 1 wide and 2 high, 7 Blocks down, to the start and to a first room. Which shaft can they climb, what if the player dug straight down, where do they wait?
4. **The Night of Lost Things** (2R) on the stall's plot: where the stall stands, and where twins may appear so that finding both is a short walk and not a search. Use the numbers of [the night](../sandbox/mob-numbers.md#step-2-the-night-of-lost-things).

**Read besides:** [boss-rooms.md](../sandbox/boss-rooms.md#nobody-home), [first-world-maker.md](../sandbox/first-world-maker.md) section 11, [bosses-and-their-weapons.md](../sandbox/bosses-and-their-weapons.md) section 10.

**Form:** rooms drawn as text in the sheets, as in `boss-rooms.md`, each with a table of what stands where. No World can be made here, for that needs `dotnet`.

**Done when** 2 to 4 are exact enough to become tests, and each open question has an owner.

## Artist and Animator — after sheet 2

Work on `art/masks-parts` after [sheet 2](../design-system/new-heads.md#sheet-2-verdict) is merged. Paths below start in `docs/design-system/`. Push each step separately. The Art Director reviews the pictures and the Lead Programmer reviews the exported parts.

1. **Show motion first.** Use `art/mask-art.js`, `art/lantern-art.js`, `art/lantern-motion.js` and `tools/moving.mjs` for a short `pictures/heads-moves.png` at 77 pixels per Block, scale 0.8. Run into a swing and release, facing both ways. Keep the open hand clear of the blade and the raised fist clear of the mask. Show Reed passing under 2, 1.5 and 1 Block, fire ducking fast and rising slowly, Glim crossing a Toll, a hit, the last flame and a Ghost reviving eyes last. Get the Art Director's look before cutting parts.
2. **Export all four.** In `art/lantern-rig.js` and `tools/build-parts.mjs` replace the lamp parts with separate tongues and outlines, mask, five eye pairs, three hand shapes and the Ghost's smoke and ember. Run `node tools/build-parts.mjs wick reed tallow glim`. Check each PNG and JSON, `motion.json` and new `.meta` files in `game/Assets/Lantern/Resources/Figures`. Record sheet sizes and peak simultaneous parts for the Lead. Show four tongues and the cheaper three without sparks or glow. Show `Hand`, `Heart` and the ember. Only if solid ground cuts the line from body centre to hand does the drawn thread start where that line leaves the box.
3. **Health and signs.** Update `art/hud.js` and `playerHud` in `art/world-art.js`. Run `node tools/build-hud.mjs` for `Resources/Hud`. Keep the `lamp-*` and `lamp-out-*` names and the five cradles. Show all four badges alive and as Ghosts at 84 × 112 in `pictures/hud.png`. In `docs/sandbox/look/step-1/show.mjs` check the upright mask and flame as one shape at 24 pixels inside `friend-arrow`.
4. **Replace the old drawings.** Follow [the component and picture list](../design-system/new-heads.md#after-that-everything-that-still-shows-a-lamp-head). Update `art/stage.js` and the affected `components/*/preview.html` and `README.md` files. Run `node tools/build.mjs` then `node tools/build-pictures.mjs`. Include `four.png` in the rebuild. Leave `game-*`, `look.mjs`, `check-csharp.mjs` and C# to the Lead when the game can read the new parts.

**Done when** the moving picture and rebuilt drawings pass at game size, `node tools/check-colours.mjs` passes and `new-heads.md` records the commands, counts, eye sizes (at least 5 × 3), roof clearances, hand visibility through the swing and nearest danger colours (Wick to Snare at least 12). Hand off the branch for the Lead's comparison before the new parts replace the old ones in play.
