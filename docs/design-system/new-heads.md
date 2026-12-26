# New heads and hands: what has to be drawn again

For the Artist, by the Art Director, 2026-12-24. The rules are in [README.md](README.md#the-players-mask-flame-and-hands). The approved sketch is number 1 in [mask-or-hair.html](../concepts/heads/mask-or-hair.html), its code in `docs/concepts/heads/source/`.

**Order:** the Producer approved sheet 1 under [decision 73](../decisions.md). [Sheet 2 passed](#sheet-2-verdict). [The motion](#the-four-in-motion), [the parts for Unity](#the-parts), [the health display](#health-and-signs) and the design system's own pages are drawn and [passed by the Art Director](#the-four-in-motion). They wait for the Lead Programmer.

## Sheet 1: the four, standing

**PASS by the Art Director, 2026-12-24.** [Sheet 1](pictures/heads-1.png), branch `art/masks-sheet-1`, 65e6e77. What follows is the brief it was drawn from.

One picture of 1920 x 1080. All at game size: 77 pixels for a Block, the figure at 0.8.

1. **Black shapes:** the four with flame at full health; the four at the last flame; the four masks alone without flame.
2. **In colour on six grounds:** dark cave, the city, green land by day (bright sky, grass), white snow, yellow sand, open blue sky. All four on each.
3. **Twice as large:** the four in the cave and on snow, for eyes, edge and hands.

### What is right in the sketch, keep it

I looked at it at game size on all six grounds. The players are seen on every one, the eyes hold, and the four black shapes differ at once. The dark coats and the outline do that on snow and sand, the fire does it in the cave.

### What has to become better

| | Now | Wanted |
|---|---|---|
| All flames | Even, smooth locks, like combed hair | Fire: unequal tongues, some torn off, no lock beside its twin. From nine, six and five pieces to **four tongues at most** |
| Wick | Golden spikes standing up | Lower and wilder at the sides, one high tongue, leaning back. Tips brown-gold: today the way from gold to brown comes as near as 10 to a Snare's orange; 12 is the least |
| Glim | Blue, swept back in even spikes | One long tail that thins out and breaks up, the two short ones clearly smaller |
| Reed | Two locks hang down beside the mask like braids | Fire does not hang. Let them blow back, or leave them out |
| Tallow | An even star with points all round | A mane: longer above and behind, short under the chin, never the same length twice |
| Masks of Wick and Tallow | At game size nearly the same dark face | Wick's smooth and round, Tallow's clearly wider, with three or four large notches |
| Marks inside the masks | Fine lines that blur | At most three, larger |
| The loose thread in the hand | White, gone in front of snow and sky | With its dark edge |
| Glow round the figure | A smudge on snow | A quarter as strong by day |

## Sheet 2, after the user's look

- The other nine poses, and a new one: **bent forward in a gap 1 Block high.**
- The flame at five, three and one flames of health; ducking under a roof 2 Blocks and 1.5 Blocks high.
- The four Ghosts: floating, and half revived.
- Eyes at rest are a little stern already, so "fierce" must be clearly another shape. The hand's distance from the middle of the body, measured in the leaning poses (standing: 0.44).
- Two masks with each other's flame, to prove that they can be chosen freely.
- One brow plate in its three widths on the four masks, and one hat, to prove the rule about what is worn. More are not drawn now.

### Sheet 2 is drawn, 2026-12-25

Three pictures, 1920 x 1080. One command draws them again and prints every number below, in about two minutes: `node docs/design-system/tools/heads-sheet-2.mjs` (add `poses`, `states`, `twice` or `numbers` for one part). Sheet 1 still comes out byte for byte the same.

- `pictures/heads-2-poses.png`: the nine other poses and the gap of 1 Block, all four, game size.
- `pictures/heads-2-states.png`: 5, 3 and 1 flames; roofs of 2 and 1.5 Blocks; Ghosts and half revived, in the cave and on snow; changed flames; the plate; the hat; every mask with every flame as a black shape.
- `pictures/heads-2-twice.png`: attack, gap and Ghosts twice as large, and the five pairs of eyes.

**Measured**

| What | Result |
|---|---|
| Nearest to a danger's colour, fire and mask, all three pictures | Wick to a Snare **12.1** (at least 12). Reed 13.3, Tallow 13.1, both to a Snare. Glim **9.9** to a Toll, as in sheet 1 (10.0). To Slam and Sweep nobody comes nearer than 17.8 |
| Eyes at game size, high x wide in pixels, the smaller eye | At rest 8 x 3, fierce 6 x 5, wide 9 x 5, soft 6 x 5, hurt 6 x 4. At least 5 x 3 everywhere |
| Highest point at 5, 3 and 1 flames, in Blocks | Wick 1.49, 1.36, 1.23; Reed 1.89, 1.69, 1.48; Tallow 1.13, 1.08, 1.01; Glim 1.29, 1.21, 1.12 |
| Roof of 2 Blocks | Nobody ducks |
| Roof of 1.5 Blocks | Only Wick (1.49 to 1.47) and Reed (1.89 to 1.47) duck, and both fit without being cut off |
| Gap of 1 Block: mask, fire | Wick 0.69, 0.84; Reed 0.90, 0.99; Tallow 0.60, 0.73; Glim 0.69, 0.88. All fit |
| Hat | 0.23 to 0.24 Blocks high; 87 to 100% of the fire's outline stays (at least two thirds) |
| Brow plate | Hides 19 to 26% of the mask, nothing of the fire |

**The tip of the foremost hand, forward from the middle of the body, in Blocks** (the hit box reaches 0.4)

| | Standing | Attack | Gap | If an arm were stretched straight forward: running, dashing or in the gap |
|---|---|---|---|---|
| Wick | 0.36 | 0.53 | 0.57 | 0.54, 0.67, 0.67 |
| Reed | 0.37 | 0.55 | 0.61 | 0.56, 0.71, 0.71 |
| Tallow | 0.36 | 0.52 | 0.54 | 0.53, 0.64, 0.64 |
| Glim | 0.37 | 0.54 | 0.58 | 0.55, 0.68, 0.68 |

**How it is made** (`art/mask-art.js`)
- **Wind** (`flow`): the tongues turn towards a direction, the tip most, the root not at all. Fire that is blown back goes over the head, never under the chin.
- **Ducking** (`under`): shorter and leaning back at the same time, and only as far as it must.
- **Eyes:** at rest a tall drop; fierce low and cut off aslant towards the nose; hurt the other way round; soft half closed; wide round.
- **A Ghost's smoke** has a darker breath under it. Pale smoke alone was gone in front of snow.

**Where a rule was not met, or only just**
- **The plate** is at one height on all masks, because they share the brow and the temples. Its ends at the temples reach below the upper third of every mask, and on Reed's long mask the whole plate lies below it. By area it stays under a third everywhere. Question for the Art Director: is the rule meant by area?
- **The hat** alone is 1.16 masks wide. With its feather it is 1.31, over the 1.2. Question for the Art Director: does what hangs at the temple count?
- **Glim's 9.9 to a Toll** is unchanged from sheet 1. The rule of 12 names only Wick and the Snare.
- **Your own thread begins at the hand**, and that can be outside the hit box, up to 0.21 Blocks when bent forward (Reed) and 0.31 with an arm stretched forward, so perhaps inside a wall. **Answered by the Lead Programmer, 2026-12-25:** the thread's picture begins at the hand as long as nothing solid lies between the middle of the body and the hand. Otherwise it begins where that line leaves the hit box. This is the picture only, the same for your own and your friends' figures. The rules keep measuring from the middle of the body.
- Everything here stands still. How the fire ducks, trails and comes up again is only seen when it moves.

## Sheet 2 verdict

**PASS for sheet 2**, Art Director, 2026-12-25, `9646344a`. I checked the two [revised poses](pictures/heads-2-poses.png) at game size on all four players and repeated the hand count. In Swing I can see where the Tether starts beside the face. Even Tallow's wide mask leaves the fist clear. In Run a strip of coat or air separates the open hand from the blade. Keep the Artist's angles below. My first suggestions exposed more of the hands but still left the outlines touching.

**Scope.** This passes the still drawings. Motion and Unity remain untested. The Lead Programmer settled the wall case above. Use `Hand` for the start of your own thread, `Heart` where a friend's thread takes hold and the ember for a Ghost.

### First look, since resolved

**RETURN for two poses**, Art Director, 2026-12-25, `8b947c9c`. I looked at the poses and [states](pictures/heads-2-states.png) at game size, then checked the [details](pictures/heads-2-twice.png). The [hand rule](README.md#the-players-mask-flame-and-hands) says the hand must stay visible. Fix the swing first.

1. **Swing.** The mask hides the raised hand. The only clear grip is the one on the blade. Move the raised fist clear of the face on all four figures so I can point to where the Tether begins. Keep the eyes clear. Try `arms[0] = [112, 126]` in the sheet's swing pose.
2. **Run.** The open hand disappears into the blade and the other fist. Give it a separate outline above the blade. Try `arms[0] = [-88, -60]` in the sheet's run pose.

**How I checked.** I drew each pose twice at its place on the sheet, leaving out just the back hand the second time. I counted pixels where any RGB channel changed by at least 16 out of 255. The count helps locate a hidden hand. Judge the result by eye.

| Pose | Wick | Reed | Tallow | Glim |
|---|---:|---:|---:|---:|
| Swing as drawn | 0 | 0 | 7 | 0 |
| Swing with the suggested angles | 85 | 58 | 54 | 54 |
| Run as drawn | 16 | 14 | 9 | 9 |
| Run with the suggested angles | 88 | 59 | 66 | 61 |

I tried the angles in memory only. The Artist chooses the final ones. **For the next look**, draw the poses again at game size and update the hand measurements. Leave the shared lamp poses alone. No need to redo the other two pictures if they are unchanged.

**The rest passes as still drawings.** All four masks and both eyes stay clear in the one-Block gap, even Reed with the fire at 0.99 Blocks. The fierce eyes slope inwards and read differently from the tall drops at rest. I can tell the four flames apart at the last flame and on other masks. The smoke holds on snow. Halfway back, the Ghost has fire again and the eyes are still dark.

**Answers for the Artist**

- **Brow plate.** Measure the third by area covered, with the band on the brow. Reed's high point makes a horizontal cut misleading. The 19–26% here passes. Keep both eyes, their dark surround and the bright outline from the temples down clear.
- **Hat.** Count the crown and brim against 1.2 mask widths. A thin feather fixed at one temple may reach past that. Count it when checking how much fire remains visible. Even Tallow keeps 87%, above two thirds.
- **Glim.** Keep the blue. The minimum of 12 applies to Wick's gold against the Snare's orange. Glim's 9.9 against the Toll passes here. Check the blue tail crossing a violet Toll in motion before settling the parts.

### Swing and run drawn again, 2026-12-25

Only the back arm of these two poses changed, in `POSE` of `art/mask-art.js`. The lamp poses are untouched, and the other two pictures come out byte for byte the same.

- **Swing:** `arms[0] = [96, 120]`. The raised fist is in the open beside the face. With the suggested `[112, 126]` it still touched Tallow's mask.
- **Run:** `arms[0] = [-90, -94]`. The open hand trails above the blade, and coat or air shows between the two. With the suggested `[-88, -60]` it still touched the blade on Wick, Tallow and Glim.

Pixels of the back hand that are seen, counted as in the verdict but on plain ground. `heads-sheet-2.mjs numbers` now counts both hands in all poses.

| Pose | Wick | Reed | Tallow | Glim |
|---|---:|---:|---:|---:|
| Swing | 84 | 88 | 80 | 87 |
| Run | 87 | 92 | 73 | 69 |

In all other poses the back hand shows at least 57 pixels, except in Heal (32 to 46), where the two hands lie together. The front hand shows at least 74 everywhere.

Tip of the back hand from the middle of the body, forward / up, in Blocks (behind is negative):

| Pose | Wick | Reed | Tallow | Glim |
|---|---:|---:|---:|---:|
| Swing | 0.21 / 1.17 | 0.19 / 1.29 | 0.23 / 1.06 | 0.21 / 1.19 |
| Run | -0.33 / 0.61 | -0.31 / 0.74 | -0.34 / 0.49 | -0.32 / 0.63 |

Both stay within the 0.4 of the hit box to the side. In the swing the hand is above the box, which ends at 0.8 over the feet; the figure itself is lifted by 0.48 there. Wick's fire is 12.3 from a Snare in this picture.

## The four in motion

Drawn on 2026-12-26 by the Artist, branch `art/masks-parts`. **Passed by the Art Director as drawn; see the verdict below.** Nothing of it has run in Unity.

- [heads-moves.png](pictures/heads-moves.png): the film, 8 seconds round and round, 1920 x 1080, at the size and the speeds of the game. A browser plays it; most picture viewers show only its first picture.
- [heads-moves-strip.png](pictures/heads-moves-strip.png): 48 moments out of it, side by side.
- `node docs/design-system/tools/heads-moves.mjs film` draws it again in about 2 minutes; `room` says in a second whether a fire is cut off by the edge of its panel; `strip`, `look` and `measure` are explained at the top of the script.

**What it shows:** Wick, Glim, Tallow and Reed run into a jump, a swing and the release, two to the right and two to the left. Reed runs under roofs of 2, 1.5 and 1 Block and back. All four take two hits, stand and jump at the last flame, and heal twice. Glim passes two Tolls close to the edge of the gap. Tallow, a Ghost, is brought back by Wick, the eyes last.

**The new ink** ([style.md](style.md#verdict-on-existing-art), "Script")

| | What changed in `art/mask-art.js` |
|---|---|
| Outer line | Thin above and in front, swelling below and behind (`inked`) |
| Fire | Each tongue has a dark side below or behind and a light one; one pale core lies over all of them, so that nobody sees where they meet |
| Masks | No bevel: one light plane on the brow, one dark round the eyes. The four outlines, eyes and colours are the same. Wick's three hour marks are broad wedges that grow out of the rim |
| Coat | The back half of every panel lies in one joined dark. One light plane in front, one trim |
| Hands | One light plane |
| Blade | As long as before, 74.6 from the fist, but broad all the way, with a straight back and a tip cut aslant, in dull bronze |
| Ghost | Two flat layers of smoke instead of soft ones. The ember is the same |

**How the fire moves.** A tongue is a drawing on a hinge. It is turned and stretched but never bent, so Unity can do the same with one picture. Three drawings of each tongue take turns, 9 a second. Each tongue follows the wind at its own pace. All numbers stand in one place, `FIRE_FEEL` in `art/mask-motion.js`, and all poses in `clipsFor` there.

| Measured in the film | Result |
|---|---|
| Eyes, high x wide in pixels, the smallest in any picture | At rest 7 x 3, fierce 5 x 5, wide 8 x 5, soft 5 x 5, hurt 5 x 4 |
| Hands, pixels that are seen, without the first 0.08 seconds of a move | The hand that holds the thread at least 86 through the whole swing, the open hand at least 85 in the run. Least of all in a heal, 35, where both hands lie together |
| Ducking | Down in 0.07 seconds at most, up again in 0.55 |
| Room between fire and roof | 0.26 Blocks under 2, 0.02 under 1.5, just touching under 1 |
| Nearest to a danger's colour | Wick 12.4 from a Snare. Glim 9.8 from a Toll. Reed 16.5 and Tallow 13.1 at the nearest |

**One pose of sheet 2 changed:** in Hurt the open hand was behind the mask, seen with 0 to 12 pixels. It now flies out to the back (`arms[0] = [-64, -96]`).

**Verdict of the Art Director, 2026-12-26: PASS** for the poses, parts, signs and badges as drawn, in cb906123.

- **Keep:** the wide blade with its slanted cut, Wick's strong hour wedges, the simpler badges, every fifth mark on the boss bar. Three tongues still say who it is.
- **Glim and the Toll:** the black edge and the ice-pale core keep the two apart, even where the ends overlap (pictures at 1.53 to 1.60 and 3.70 to 3.77 s).
- **The thread** can be followed to the free hand across the fire (Reed, 5.13 s). It stays behind the mask.
- **The fire** keeps its 9 changes a second for the playtest.

**Still open, not passed:**

1. Flicker in real time. The Art Director saw the strip, single pictures out of the file and its timing, not the film playing. (Glim stays apart from the Toll at both passes: PASS, pictures 44 to 49 and 110 to 115. The panel that cut off the fire in the high jump is higher now.)
2. Everything in Unity, and Glim beside a live Toll.
3. The text of the display: names vanish on a bright sky. The Lead Programmer makes the plate of the player panel 88% solid (see Health and signs). Its contrast must be checked in the game, on snow and on a bright sky.
4. The old figure with a lamp at the left of step 1's `small-group.png` is replaced separately.

## The parts

Made on 2026-12-26, for the Lead Programmer. **Nothing of it has run in Unity.** The game's own code still reads `wick`, `reed` and `motion.json`, so those are untouched and the new files lie beside them.

- [masks-parts.png](pictures/masks-parts.png): the players put together again out of the finished files. Above, four tongues beside the cheaper three without sparks or glow; below, the Ghost with its ember, and where a thread begins.
- `node docs/design-system/tools/build-parts.mjs wick reed tallow glim` makes the files in 4 seconds, without a browser. It stops if a drawing is cut off at the side of its box, or if a move is drawn more than 10 above the box that can be hit.
- `node docs/design-system/tools/masks-parts.mjs check` puts 44 poses together out of the files and compares them with the drawings, and reads the moves back out of their file. `... picture` draws the picture.

| File in `Resources/Figures` | Size | Parts |
|---|---|---|
| `body-<mask>-<colour>`: coat, legs, arms, blade, its swing | 512 x 488 to 576 | 15 |
| `face-<mask>-<colour>`: mask, 5 pairs of eyes, 3 hands, the Ghost's mask, eyes, ember, smoke and haze | 512 x 632 to 664 | 19 |
| `fire-<shape>-<colour>`: 4 tongues (Glim 3), each in 3 drawings, line and fill apart; core, spark, steam, glow | 1024 x 724 to 800 | 29 (Glim 23) |
| `mask-motion.json`: 14 moves for all, `gaps` with one for each mask, `feel` (coat) and `fire` (every number of the fire) | | |

**Why three files for one player:** mask, shape of the flame and colour are chosen freely (#88). `build-parts.mjs all` makes all 48. Only the 12 of the four players themselves are here until the game can use the others.

| At once on the screen | Pictures |
|---|---|
| A player with everything | 35 with the blade in hand, and 2 sparks: 37 (Glim 35). A new spark comes every 0.28 s and lives 0.5 s, so there are never 3 today |
| On a weak PC: three tongues, no sparks, no glow | 30 |
| A Ghost being revived | 22 (Glim 20) |

`SpiritRig.Most` is 26 today. The Lead Programmer allows 38, for all three places for sparks, and the blade's swing apart from that. The four players need 28.5 MB of picture memory together, uncompressed and with the smaller copies (worked out, not measured).

**How it goes together** is `place`, `placeGhost`, `points` and `threadFrom` in `art/mask-rig.js`, and `MaskPuppet` in `art/mask-motion.js`. What is not obvious:

- A tongue lies flat to the right of its root, so Unity's own turning and stretching is enough. `outlines` in the fire's file are its corners, for finding out whether it fits under a roof (`topOf`).
- `Hand` is where your own thread begins. `Heart` is where a friend's holds you. For a Ghost both are its ember. If the hand is in something solid, or something solid lies between the middle of the box and the hand, the thread begins where that line leaves the box. Test the hand itself too: steps of 4 along the line can miss its tip.
- The strengths of `glow` and `haze` in `place` are those of a web page. Unity needs `inUnity` of them (`build-parts.mjs`). Smoke, steam and the blade's swing are already right.

| Checked | Result |
|---|---|
| Put together, against the drawings, 44 poses | No spot of 3 x 3 pixels differs by more than 60 of 255; the mean is at most 4.3, all of it at the edges |
| 2460 poses out of `mask-motion.json` | At most 0.0005 away |
| Where a thread begins, 5 cases | Right. The Lead Programmer found the one where only the tip of the hand is in rock |
| `check-colours.mjs` | Passes |

**PASS by the Lead Programmer, 2026-12-26,** for the files and the moves (cb906123), with that one fix. Unity's import and the live checks are open.

1. Three textures for each player stay, kept by the name of the file, with the order of the parts as it is. Nothing is joined while the game runs.
2. **Leave the old files and tools where they are:** `wick`, `reed`, `motion.json`, `build-lamp-parts.mjs`, `art/lantern-rig.js`. The Lead Programmer takes them away together with the new C#, once the comparison is replaced and everything that reads them is checked, also `docs/sandbox/look/living.mjs`. `art/lantern-motion.js` stays for good: `MaskPuppet` uses it.
3. The `.meta` files are written by the tool, in the form of the old ones, with numbers made from the names. Unity has not opened them yet.

## Health and signs

[hud.png](pictures/hud.png): the display as `PlayerDisplay.cs` lays it out, all badges at 84 x 112 on dark and on snow, and large. `node docs/design-system/tools/build-hud.mjs` makes the files, `hud-show.mjs` the picture. Neither needs a browser.

- **Badges** keep their names: `lamp-<who>` and `lamp-out-<who>`, now for all four. Mask, fire and collar in a quiet dark window. The outer pale line and the row of rivets are gone; one line in the player's colour is left. A Ghost's mask is empty and its fire is steam.
- **Health flames** keep the five cradles. `flame-<who>` has the colour of the player's fire, so Wick's is yellow and no longer orange.
- **Boss bar:** every fifth mark only, and a thinner edge.
- **New: `sign-<who>`,** mask and fire as one filled shape for the arrow to a friend, the map and the sign over a head. Tried inside `friend-arrow` at 24 pixels in [small-group.png](../sandbox/look/step-1/small-group.png), lit, dark and without colour: the four can be told apart by their shape alone.

**The game shows these badges as soon as this branch is merged,** while its figures still have lamps for heads. It is merged together with the C# that reads the new parts (Lead Programmer).

**The plate behind the display** (`HudParts.Backing`, 65% solid) lets so much bright sky through that a name on it is hard to read. Decided by the Lead Programmer: 224 of 255 (88%) for the player panel only, everything else that uses `Backing` stays. Worked out for the name on white: 4.9 to 1; 85% would give only 4.25. To be checked in the game on snow and on a bright sky.

## After that: everything that still shows a lamp head

Done on 2026-12-26 except for what only the game can show. In a scene use `Mask.spirit`, `floating` (a Ghost), `handIn` and `heartIn` of `art/mask-art.js`, and `MaskPuppet` for movement. `node docs/design-system/tools/build.mjs` makes the pages, `build-pictures.mjs` the pictures (one browser at a time, about a minute).

| What | Where |
|---|---|
| Heads, flame, hands, arms, Ghost | Replaced by `art/mask-art.js`. The old ones stay in `art/lantern-art.js` only for `build-lamp-parts.mjs`, `look.mjs` and `check-csharp.mjs`, and go with them |
| Parts for Unity: tongues, mask, eyes, hands, embers instead of glass, front, hood and loose | Done: `art/mask-rig.js`, `tools/build-parts.mjs`, `Resources/Figures` |
| Movement: four tongues that follow late, sparks, ducking | Done: `art/mask-motion.js`. The C# side (`SpiritMotion.cs`, `SpiritRig.cs`, `SpiritFigure.cs`) is the Lead Programmer's, and `check-csharp.mjs` must agree again |
| Where your own thread begins: a new point `Hand`. `Heart` stays, for a friend's thread | Drawn: `points` in `art/mask-rig.js`. `SpiritFigure` and `LanternTether` follow, by the Lead Programmer. `SpiritRig.Most` (26 pictures) must go up |
| Health display: the badge with the head, lit and as a Ghost | Done |
| Arrow to a friend, sign on the map, sign over the head | Drawn: `sign-<who>` |
| Components and their texts | Done. Prompt had no player in it |
| Pictures | `pictures/`: `spirits`, `four`, `fight`, `ghost`, `snare`, `snare-mark`, `slam`, `sweep`, `sweep-warning`, `toll`, `weak-point` and `hud` are done. All `game-*` with a player in them follow when the game shows the masks |
| Contact sheets of step 1 with a player for size | Only when one is made again anyway |

**Not yours, passed to others through the Producer:** the screen for making a character still offers 8 lamps, 3 kinds of glass and white enamel (`docs/sandbox/screens-two.md`); Armour still speaks of a *brow plate* by its old name (`weapons-and-rarity.md`); found lamps, glasses and metals (`filling-gaps.md`).

## Left over from step 1

Three built back walls without a picture: stone, brick, glass. Between sheets, while somebody else looks at something.
