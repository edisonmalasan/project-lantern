# Two worn finds · what only their wearer sees

**The *Shopping List* names up to three Mobs that you have not met in this land.** It says so on its own card on the Gear page and nowhere else. ***Round Eyes* draw a pale line round Mobs that stand in the dark,** a third farther than your own light reaches. Friends see neither.

Drawn by the UI/UX Designer, written down by the Writer Designer, for slices 2 and 8 of [What the worn finds do](https://github.com/edisonmalasan/project-lantern/blob/d8c823a6/docs/sandbox/ticket-worn-finds.md) (3H.2). On paper: nothing here has run in Unity. **[Art Director’s verdict](#6-art-directors-verdict) · MEND the wall behind Round Eyes.**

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

`WorldGuest.StillToMeet` gives an empty list for several reasons. Ask [`WorldGuest.ShoppingSays`](https://github.com/edisonmalasan/project-lantern/blob/3fb5b67f0c9f1d0086c03e2e1e16e3ec00dc034f/game/Assets/Lantern/Rules/WorldGuest.Worn.cs#L31) with the same `LandShown` to tell them apart. This call arrived after the original ticket.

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

The World goes on beside the page. The camera slides to keep the player in the middle of the free half, as far as the World's edge allows. When [a Mob comes within 10 Blocks](screens-and-controls.md#sorting-safely-while-the-game-goes-on), the page edge lights up gold and a soft tick sounds. Here the Trundler warns on the left while Button Thief and Silt Diver stay on the card. A hit closes Gear before the picture of the blow. The names go with the page.

**To try at the World's edge.** Let a Mob approach from behind the page while the camera has no room to slide. If Gear would cover an attack warning aimed at the player, I recommend closing it as the warning begins. Wait for the player to release any button already held, as on a hit. Leave Gear shut until the player opens it again.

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
- **Leave the warning clear.** The drawings keep the line and its dark edge 4 pixels from the warning at 1280 × 720. All 778 red pixels of the Trundler's teeth match on both screens above.
- **In a crowd** each Mob has its own line, and the one in front covers the one behind.

[![The wearer's picture four times: in grey, then as people see it who lack red, green or blue.](look/worn-finds/sight-1280.png)](look/worn-finds/sight-1280.png)

The four strips show the same fight in grey, then simulated protanopia, deuteranopia and tritanopia. The two solid colours of the outline have at least 12∶1 contrast. In OKLab × 100 the pale line stays at least 13 from all four danger colours and, in the colour views, at least 8.3 from players and threads.

**In grey the line and the thread are almost equally bright.** The line hugs the Mob without a glow or pulse. The thread has beads and leads to a ring. The Trundler's teeth jut out into a glow. Test all three crossing in motion before signing off.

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

At 150%, **Pantomime Camel** was the widest of the 24 names measured in Segoe UI. It took 360 of 802 pixels, or about 240 of 535 at 1280 × 720. A third more still fits. With two lines of description, the third name's baseline sits 28 pixels above the rule over the keys at 1920 × 1080. Measure each translated name whole. If another line is needed, ask the Writer for a shorter description and keep the names intact.

## 4. What Unity needs later

- **Open Gear.** Press Tab, then click Gear or press Page Down. On a controller tap View, then RB. Gear opens on Worn.
- **Read the List on focus.** Point at its place or move there with the arrows, left stick or D-pad. The names are plain text. A click, Enter or A opens [what fits in that place](screens-three.md#picking-a-place), replacing the card. Escape or B goes back one choice, then closes Gear. That press cannot dash. Show keys for the last device used.
- **One `LandShown` for each PC,** the same as for picture, sky and music. Go on calling `Look` while Gear is open.
- **Read the names again** when the Host sends the character, when the land changes, and when something is put on or taken off.
- **Use the current light.** Pass each standing player's `WorldGuest.Shining` result to `LightPicture.Update`. Use the same view and Host time for [`Outlines`](https://github.com/edisonmalasan/project-lantern/blob/3fb5b67f0c9f1d0086c03e2e1e16e3ec00dc034f/game/Assets/Lantern/Rules/WornFinds.cs#L105). Drop a line as soon as that call returns false. The stills illustrate those answers by hand.
- **One outline for the whole Mob.** A Mob is made of several cuts: draw them together first, then the line round their outer edge. A line round each cut would show the seams. It lies in the layer that shines by itself, or the dark swallows it.
- **The warning's red goes over the line,** never under it.
- **Nothing to press for *Round Eyes*,** on any device, and no sound.
- **To look at on two PCs:** a Mob that walks to and fro over the edge of the light; ten outlined Mobs at once, and what they cost; whether a player finds out by themselves where the names come from.

## 5. Words

All are in [the words of step 2](words-step-2.md#things-to-wear-and-to-use); no new key is needed: `item.shopping_list`, `shopping.here`, `shopping.none`, the Mobs' own `mob.` names, and `item.round_eyes` for its card. *Round Eyes* write nothing on the screen.

**Paper checks,** from the root of the repository: `node docs/sandbox/look/worn-finds/check.mjs` compares the colours, the warning and where lines may be. `node docs/sandbox/look/worn-finds/make.mjs --check` measures the texts at all three sizes; without `--check` it draws the pictures again.

## 6. Art Director’s verdict

**MEND the wall alone.** In the [Dim](look/worn-finds/eyes-dim-1280.png) I see a window. The clock disappears behind the right arch, the bridge continues across the three openings and a streak of light crosses the middle pane. In [Bright](look/worn-finds/eyes-bright-1280.png) I recognise the same street lamps as [outside](look/worn-finds/list-bright-1280.png). That teaches the wrong rule. Under open sky *Round Eyes* do nothing, even in the Dim.

In [the drawing of the walk](look/worn-finds/arcade.mjs), fill each arch with solid masonry. Carry two staggered mortar courses through a flat painted sky. Let a chip in the paint expose the same stone as the sill. Keep the same painted clouds in both lights. Take out the window bars, reflections and distant street. Keep the arch stones, lamp, hook and fight in place. Draw the Bright pair, both Dim views and the sight strips again. At 1280 × 720, cover the caption and check that the masonry still shows through the sky in both lights.

**PASS the line in the stills.** In [grey](look/worn-finds/sight-1280.png) the closest player or thread colour is only 0.11 away. Shape carries it. I can follow the pale edge round the three overlapping Mobs on the left. The Tether runs straight between beads to a ring. The players have lit masks and flames. Keep the line steady and unbroken round the visible silhouette, with no glow. The closest colour view measures 8.39 against the required 8.

Of seven Mobs, six have a line for Wick. The Snipper in the light has none. [Reed](look/worn-finds/eyes-friend-1280.png) sees none of the six lines. The Trundler’s three teeth project clear of the outline in all four sight strips. All 778 warning pixels match between the two views. Keep the 4 px gap. In play, swing the beaded thread across the warning and the outlined crowd in grey. The stills show those shapes apart.

**PASS the Shopping List.** At [150% on the controller](look/worn-finds/list-dim-1280.png), the description takes two lines and *Moth Lamp* clears the rule above the keys. The [four cards](look/worn-finds/cards-1280.png) keep *Pantomime Camel* on one line and distinguish a blank card from meeting everybody. The text checks passed at 100%, 125% and 150% at both 1280 × 720 and 1920 × 1080.
