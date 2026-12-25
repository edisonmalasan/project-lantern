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
