# Two worn finds · what only their wearer sees

**The *Shopping List* names up to three Mobs that you have not met in this land.** It says so on its own card on the Gear page and nowhere else. ***Round Eyes* draw a pale line round Mobs that stand in the dark,** a third farther than your own light reaches. Friends see neither.

Drawn by the UI/UX Designer, written down by the Writer Designer, for slices 2 and 8 of [What the worn finds do](https://github.com/edisonmalasan/project-lantern/blob/d8c823a6/docs/sandbox/ticket-worn-finds.md) (3H.2). On paper: nothing here has run in Unity. **The Art Director has not judged it yet.**

## 1. The *Shopping List*

| [Three names · keyboard](look/worn-finds/list-bright-1280.png) | [Later, in the Dim · controller · 150%](look/worn-finds/list-dim-1280.png) |
|---|---|
| ![Gear, Worn. The Shopping List is chosen. Its card says: Still to meet in this land: Trundler, Wick Snipper, Downpipe.](look/worn-finds/list-bright-1280.png) | ![The same card with the largest text. Trundler is gone, Moth Lamp has come up from below.](look/worn-finds/list-dim-1280.png) |

- **Where:** choose the List among the Accessories under Worn. The names stand below its description. There is no notice, no arrow and no sign in the World.
- **Which:** the first three that are left, in the land's own order: by day, by night, below, in weather, the rare one. The hour and the weather now do not matter. A Mob that stands in two lists is named once.
- **"Met" means that you helped to beat it.** The name goes when the Host has told your character so, and the next one moves up. If the card is open, it changes there without a sound. A friend who was not in that fight keeps the name.
- **The land is the one that your picture shows.** Look at it again every half second (`LandShown.Every`), also while the card is open. An evil that lies over a land adds no names.
- Hidden or shown, the List works. In a bag cell its card has only the description.

### Four cards

[![At the upper left only the description. At the upper right Nobody's Tracks, Pantomime Camel and Loose End. At the lower left only Silt Diver. At the lower right: You have met everybody here. They remember you.](look/worn-finds/cards-1280.png)](look/worn-finds/cards-1280.png)

`WorldGuest.StillToMeet` gives an empty list for several reasons. **The card must tell them apart,** and the rules say which it is: ask `WorldGuest.ShoppingSays` with the same `LandShown`.

| `ShoppingSays` | What is true | Below the description |
|---|---|---|
| `Nothing` | The List is not worn, or you have fallen | Nothing |
| `NotKnownYet` | The land is not known yet | Nothing. The names come when enough ground has arrived |
| `NoListHere` | The land has no Mobs of its own in the rules yet. Today that is **the Caverns** and the open sky | Nothing, never "met everybody" |
| `Names` | One to three are left | `shopping.here` and the names from `StillToMeet` |
| `MetEverybody` | Nobody is left | `shopping.none` |

### A friend, and danger

| [What Reed sees meanwhile](look/worn-finds/list-friend-1280.png) | [A Mob warns while Gear is open · 125%](look/worn-finds/list-warning-1280.png) |
|---|---|
| ![Reed's whole screen. Wick has the usual small open bag over the head, and no names.](look/worn-finds/list-friend-1280.png) | ![A Trundler warns on the left. The Gear page's edge towards the World is gold.](look/worn-finds/list-warning-1280.png) |

The World goes on beside the page. The warning keeps its colour and stays in view on the left half. The edge of the page lights up gold, because [a Mob is within 10 Blocks](screens-and-controls.md). The card does not change: here only Button Thief and Silt Diver are left.

## 2. *Round Eyes*

| [The wearer](look/worn-finds/eyes-dim-1280.png) | [A friend beside them, at the same moment](look/worn-finds/eyes-friend-1280.png) |
|---|---|
| ![Wick's screen. Six dark Mobs have a pale line round them. The Wick Snipper close to Wick stands in the light and has none.](look/worn-finds/eyes-dim-1280.png) | ![Reed's screen. The same seven Mobs without a line.](look/worn-finds/eyes-friend-1280.png) |

Ask `WorldGuest.Outlines` for each Mob in every picture, after `LightPicture.Update`. It says yes when all of this is true:

- **You wear them and stand.** Hidden counts. A Ghost sees no lines.
- **The Mob is dark:** the Block at its middle has a `Darkness` of 128 or more of 255.
- **It is near enough:** from middle to middle at most 4/3 of your light's reach. That is 5⅓ Blocks without Light and 10⅔ with full Light, twice as far while a *Spare Fuse* burns.
- **Nothing stands between** the two middles: no Block, no shut door. And its middle is on your screen.

What hides stays hidden: a buried Silt Diver, a trail of footprints, a Crowcoat that hangs there as a thing, the flag of a Sand Gulp.

**The line changes nothing else.** The Mob gets no brighter, the camera does not move, and it is no help in aiming.

### Where the line begins

[![The same walk twice, the Trundler a few pixels further on. Above, the Trundler's middle is in the last light Block: no line. Below, it is in the first dark one: a line.](look/worn-finds/eyes-bright-1280.png)](look/worn-finds/eyes-bright-1280.png)

One Block decides, the one at the Mob's middle. So a Mob that is half in the light gets its whole line, or none, and it changes in one step. Do not fade it: the fade would promise a rule that is not there.

**Under the open sky there is never a line, not even in the Dim.** Outdoors `Darkness` is 0 at any hour, because the picture darkens the day by itself. *Round Eyes* are for caves, chambers and houses. **The walk in these pictures therefore has a closed back wall,** and the sky in its arches is only painted on it. If the arches were open or glass, daylight would come in and these Mobs would have no line.

### The line and the warning

- **The line follows the outside of the whole Mob** in the pose it has now. No lines inside: not round a wheel's hub, not where a limb begins.
- **A warning is left as it is.** The line stops where the red begins. Every red pixel of the warning is the same on both screens above; the check compares them.
- **In a crowd** each Mob has its own line, and the one in front covers the one behind.

[![The wearer's picture four times: in grey, then as people see it who lack red, green or blue.](look/worn-finds/sight-1280.png)](look/worn-finds/sight-1280.png)

From above: grey, then sight without red, without green and without blue. The line stands out from its dark edge at least 12 to 1 everywhere. It is at least 13 from every danger colour, where the check asks for 10, and in colour at least 8.3 from players and threads, where it asks for 8. **In grey it is as light as some of them,** and there only the shape tells: the line goes round a Mob, a thread is straight, a player has a flame.

## 3. Drawing sizes

At 1920 × 1080. Multiply by ⅔ at 1280 × 720. `s` is the text size: 1, 1.25 or 1.5. The Gear page itself is as in [step 3](screens-three.md#2-gear-and-accessories).

| Piece | Size and place |
|---|---|
| Card | Begins at x 1000, y 542, 880 wide. The line above the keys is at y 966. All below is counted from the card's corner |
| Sign and name | Sign at (45, 50). Name from x 99, baseline 65, size `38s`, 744 wide |
| Description | From x 17, baseline 124, size `29s`, `34s` from line to line |
| Heading, or `shopping.none` | In bold. 31 below the place of the next description line, 17 with larger text |
| Names | From x 56, size `29s`, 802 wide, a small gold diamond at x 29. One name to a line, 43 or `34s` apart, whichever is more |
| Line round a Mob | 3 wide in `#c3d8c0`, then 2 of `#0b111b` outside it. Both lie outside the drawing, and stop 3 above the ground |

At 150%, with two lines of description, the third name ends 28 above the line over the keys. So there is no room for one line more. **Measure a translated name as a whole line,** and shorten the description before the names.

## 4. What Unity needs later

- **Mouse:** a click on the List chooses it and shows the card. **Keyboard:** arrows, then Enter. **Controller:** left stick or D-pad, then A. The keys at the bottom follow the device that was used last. Nothing on the card itself can be chosen, and moving about must not close it.
- **One `LandShown` for each PC,** the same as for picture, sky and music. Go on calling `Look` while Gear is open.
- **Read the names again** when the Host sends the character, when the land changes, and when something is put on or taken off.
- **One outline for the whole Mob.** A Mob is made of several cuts: draw them together first, then the line round their outer edge. A line round each cut would show the seams. It lies in the layer that shines by itself, or the dark swallows it.
- **The warning's red goes over the line,** never under it.
- **Nothing to press for *Round Eyes*,** on any device, and no sound.
- **To look at on two PCs:** a Mob that walks to and fro over the edge of the light; ten outlined Mobs at once, and what they cost; whether a player finds out by themselves where the names come from.

## 5. Words

All are in [the words of step 2](words-step-2.md#things-to-wear-and-to-use); no new key is needed: `item.shopping_list`, `shopping.here`, `shopping.none`, the Mobs' own `mob.` names, and `item.round_eyes` for its card. *Round Eyes* write nothing on the screen.

**Paper checks,** from the root of the repository: `node docs/sandbox/look/worn-finds/check.mjs` compares the colours, the warning and where lines may be. `node docs/sandbox/look/worn-finds/make.mjs --check` measures the texts at all three sizes; without `--check` it draws the pictures again.
