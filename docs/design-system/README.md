> **For review, 23 December 2026.** The drawings here show a new look that the user has not approved yet. On the branch `chore/project-design` the game shows it too, so that it can be judged while playing. It must not reach `first-playable` or `main` before the user says yes.

> **New heads and hands, 24 December 2026.** The user approved a dark metal mask with a living flame behind it, and simple glowing hands: [new heads](../concepts/heads/README.md), number 1. All drawings here show them since 26 December. The game itself still shows the old lamp heads (and so do the pictures `game-*`) until its code reads the new parts: [new heads](new-heads.md#the-parts).

Lantern Spirits are small people in dark metal masks with a living flame burning behind them. They cross a World of many lands: some bright, funny or pretty, some dark. The picture is quick and precise, drawn by hand with clear dark outlines, and the players' flames are its warmest point.

## Five rules

1. **Light means something.** If a thing shines by itself, it is a player, a danger, something you can use, or a lamp. Sun, snow and sand may be bright, but they do not shine.
2. **The players stand out from every ground.** In dark places by their light, in bright ones by their dark coat and the `ink` outline round the whole figure. Whatever lies behind the play is calmer than what stands in it: fewer lines, closer tones.
3. **Outline first, colour second.** Every character, creature, attack and button must be clear as a black shape. Then it gets its colour.
4. **The flame shows life, the eyes show mood.** Its height is health, its lean is speed. No mouths, no text over heads.
5. **Every land is its own.** Somebody who sees one picture knows which land it is: by its shapes first, then by its colours and light ([variety](../sandbox/variety.md)). "It is all one clock" holds for the clockwork city only: there weapons are clock hands and a pendulum, rings are minute marks, and the first boss is a bell.

## Our own, not a copy

**The user's order of 2026-12-25 ([decision 74](../decisions.md)): everything we draw has the visual style of *Hollow Knight: Silksong*.** Follow [the style sheet](style.md) for line, shapes, shading, colour, depth, light, movement and screens. The subjects are our own. Each land keeps its mood. Only the Meadow trial goes to the user before any other repaint.

**What stays out:** people that are insects, pale or horned masks, needles, silk, red cloaks, lace, white eyes in a dark floating shape. Ordinary wasps, ants, beetles and moths may live in our lands, as animals and never as knights. From *Terraria* we take the amount of variety, never a creature, name or picture.

If the subject itself would make someone name another game or a cartoon before ours, change it. The blade is a broad bronze clock hand, never thin, silver or with an eye, and coats have clean cut hems, never torn points. Follow [what stays our own](style.md#what-stays-our-own) when writing an image request.

## The players: mask, flame and hands

Approved by the user on 2026-12-24 ([the drawings](../concepts/heads/README.md)): the dark mask made of clock parts, the living flame behind it, four of each, and simple glowing hands without fingers. What follows is how we draw them. The rest of the figure stays: coats, weapons, the four colours, the poses, the hit box.

| | Mask | Flame | Highest point at rest and full health, above the feet | Of that, flame above the mask |
|---|---|---|---|---|
| **Wick** | Round brow with hour marks | Wild, swept back, one tongue higher than the others | 1.5 | 0.52 |
| **Reed** | Long and narrow, a point above and below | One tall spire, a smaller one beside it | 1.9 | 0.65 |
| **Tallow** | A notched wheel, wider than high | A mane all round, short and broad | 1.15 | 0.3 |
| **Glim** | Half a mask that sweeps back | One long comet tail to the back, two short tongues; the lowest shows between mask and coat | 1.3, and 0.8 back from the middle | 0.31 |

**Every mask must go with every flame.** When making a character both are chosen freely. So all flames grow from the same three points behind the mask (the middle of the brow and the two temples), and the height of body and coat belongs to the mask. The four above are the ones we show. Heights are in Blocks, measured in sheet 1 (standing, full health, without sparks: they do not count and may be cut off by a roof).

**The mask**
- Dark metal, lightness 0.48 at most in OKLab, like the coats. Never pale. One bright edge in the player's colour, 1.5 pixels at game size.
- Never horned: seen as a black shape without its flame, nothing stands up in a pair, and no point is longer than a quarter of the mask. Reed's has one point in the middle, Glim's one short tip that points straight back. The fire keeps to it too: no two points left and right of the middle, also at the last flame.
- At game size only the outline, the edge and the eyes are left. So the four differ in outline, and at most three marks lie inside, none of them near the eyes.
- **The eyes** are the brightest thing in the mask: nearly white, at least 5 pixels high and 3 wide at game size, with dark metal of at least 2 pixels all round. They sit at the same place in the mask in every pose and are never stretched with the flame.

**The flame**
- **It is fire, not hair.** It comes from behind the whole mask, not from a parting. Tongues differ in length and width, no two run side by side, and the tips tear off as sparks. Golden spikes that stand up like hair, or blue ones combed back like quills, make people name other games and cartoons.
- White-hot at the mask, then the player's colour, then a deeper tone at the tips. Wick's stays gold at the tips too, brown-gold and never orange: at least 12 from a Snare (OKLab x 100), measured in the finished picture.
- **Tallow's flame** is warm cream with a deeper wax tone at its tips, never cold white. What can be used is cold blue-white and has a ring or a thread. The mane always moves and always has eyes in it.
- **Health is its height:** at full health all of it, at the last flame 45%, straight between. It never gets so small that its outline stops saying who it is. Being hit makes it duck for a moment.
- One `ink` outline round all tongues together, 1 to 1.5 pixels at game size. In front of snow and sky it is what holds the fire together. The soft glow round the figure is for dark places: in full daylight it goes down to a quarter, because on snow it looks like dirt.

**The hands**
- One small pointed shape, in the player's colour, with an `ink` outline, on a slim dark arm that turns to fire. Three shapes are enough: open, holding, and pinching the thread. No fingers and no glove.
- The hand is drawn over the coat and over the weapon's grip, so it is always seen. The thread has its dark edge everywhere, also as the small loose end in a hand: without it, it vanishes in front of snow.
- **Your own thread begins at the hand** (`Hand`). A friend's thread takes hold of you at the chest, as today (`Heart`). A Ghost's begins at its ember.

**What the flame may cover**
- **Nothing that matters.** It is drawn behind Blocks, Mobs, bosses, warnings, attacks, hooks, signs, and behind the masks, hands and weapons of all players. In front of it are only the back walls and what is behind them. It never counts as something that can be hit.
- **Low roofs:** the flame ducks. It shortens to the free height above the mask, down to 45% of its length, and leans back. It ducks fast and comes up slowly. Only solid Blocks are a roof, a Platform is not. What is still too long disappears behind the rock. A doorway of 2 Blocks fits everybody at full height.
- **A gap 1 Block high** is lower than some of the figures, as it was with the lamp heads. There the figure bends forward with its face in front and the flame trails flat behind it, so that mask and eyes are always seen. This is a pose of its own.
- **The top of the screen** may cut off flame and sparks. It is no reason to move the camera.
- The white arrow of your own figure stands still, just above the full height of your flame. It does not ride up and down with it. Under a low roof it is drawn over the rock.

**The Ghost: the mask with its fire out**
- The mask stays as dark as before and keeps its edge, now pale and thin. **Its eyes are dark.** One ember in the player's colour burns behind it and shines faintly through both holes. White eyes in a dark floating shape belong to another game.
- Pale smoke rises where the flame was, in the same outline and half as high, see-through. So friends still know who it is. Below, smoke trails where the coat was. No arms, no weapon, no legs.
- While a friend revives it, the ember grows, the flame burns up from the mask outwards, and the eyes light last.

**What is worn on the head**
- **Always seen, whatever is worn:** the outline of the mask from the temples down, both eyes, the bright edge, and at least two thirds of the flame's outline.
- **Armour is a brow plate:** a band across the forehead with, at most, a plate on each cheek. One drawing for each set, in three widths, because all masks share three points: the middle of the brow and the two temples. It covers at most the upper third of the mask.
- **An Outfit's hat** sits on the brow in front of the fire, at most as wide as the mask and a fifth more, at most 0.25 Blocks high. The fire burns round and above it. What hangs or swings (feather, ribbon, paper boat) is fixed at one temple.
- Nothing on the head goes up in a pair, is pale all over, covers the face or shines by itself. A dye may colour the metal, by the coats' rule. White enamel is therefore not one of the metals.
- Flame colour and flame outline are never changed by anything that is worn.

**What moves by itself in the game, for a weak PC**
- At most **four tongues** for each player, each a dark outline picture and a coloured one: 8 pictures, cut close, with little empty space round them. **It must still look right with three:** the fourth is the first tongue to go if a weak PC needs it, after the sparks and the glow. They turn and stretch at the root and follow late, as the lamp and the ring do today. All outlines lie behind all coloured ones, so the tongues become one fire.
- At most **four sparks** alive for each player, and none below two fifths of health. Mask 1, brow plate 1, eyes 1 of five, hands 2, each 1 of three.
- One picture sheet and one material for each player, no separate light for each tongue, and nothing is redrawn while playing. The Lead Programmer agreed to these numbers on 2026-12-24; nothing is measured yet.

## Colours and what they mean

| Group | Tokens | Rule |
|---|---|---|
| Players | `wick` `reed` `tallow` `glim` | One each: flame, cloak, edge of the swing, health. Today two can play, so `wick` and `reed` come first |
| Dangers | `danger-slam` `danger-sweep` `danger-toll` `danger-snare` | One for each kind of attack, also for later bosses |
| You can use this | `thread` `thread-core` | Hooks, the Tether, an open weak point, the focus mark in menus |
| Light | `light` | The resource: beads, and the Tether while passing Light |
| World | `ink`, `haze`, `mid`, `far`, `fog`, `edge` | Never carry a message, except that `edge` marks what you can stand on |
| Metal | `bronze`, `steel`, `verdigris` and their shades | Bosses, weapons and fittings |
| Words | `paper`, `mist` on `abyss` or `deep` | Never set words straight on the haze |

- Keep the `ink` silhouette around players and readable game objects. Inside a form and in distant scenery follow [the line rules](style.md#drawing-at-game-size).
- Every danger also has a dark edge and a pale line. The room can be as bright as a danger's own colour, so the colour alone is not enough.
- A danger changes shape as well as colour. The colours are checked for the three kinds of colour blindness, but no player should need them.
- Ink, players, dangers and cold light stay the same in every land. In the city a new place changes only the haze: its hue and how light it is.

### Red, pink, violet and orange in lands and creatures

Every land may use every hue. What belongs to warnings alone is the **strong, middle-bright** red, pink, violet and orange, and all shining in those hues. Everything else takes one of three ways:

| Way | Rule for the finished picture (OKLab) | For example |
|---|---|---|
| **Dark** | Lightness 0.42 or less, as strong as you like | wine-red leaves, a deep violet beetle, dark blood, embers under a crust |
| **Pale** | Lightness 0.85 or more | cherry blossom, peach sand at evening, a shell, pale lilac crystal |
| **Dull** | Colour strength (chroma) 0.08 or less, any lightness | clay, rust, heather, brick, dried meat |

- Dark and pale are at least 10 from every danger colour, also for the three kinds of colour blindness (under 8 counts as the same). Dull is at least 8 for ordinary eyes only, so a dull thing must never have the shape of a warning.
- **Four things that only warnings have, in every land:** they shine by themselves in full strength, day and night; they have an `ink` edge with a pale line inside it; they have their own shape (teeth, clock hand, rim with minute marks, diamond or thorned band); and they lie over everything except players and the pale tops you can stand on. No plant, crystal, creature or weather has two of the four.
- **A creature** may be red, pink, violet or orange all over in one of the three ways. What it hurts you with is drawn as a warning when it hurts.
- **Lava and fire** are pale yellow in the middle with a dark red crust. Between the two there is only a thin line of orange, 2 pixels at most.
- Every land is checked before it is passed: all four warnings in front of its brightest and its darkest place, also without colour.

## Sizes

One unit in Unity is 100 in the drawings. The camera shows 24.9 by 14 units.

| Thing | Size in units |
|---|---|
| Lantern Spirit, drawn | mask and body about 1 to 1.25; with the flame [see above](#the-players-mask-flame-and-hands) |
| Lantern Spirit, hit box | 0.8 by 0.8. Its middle is the character's position in Unity, so the feet are 0.4 below it |
| Swing | 1.6 long, 1 wide |
| Bell | 2.4 by 3.2, crown 0.6 above |
| Clapper | 0.8 by 0.9 |
| Slam wave | 0.6 by 0.5 |
| Toll ring | 0.5 thick, gap of 45 degrees |
| Snare | 1.2 by 1.2 |
| Hook | 0.45, with a glow about twice as wide |

What can hurt is drawn as big as its hit box. The game may hurt a little less than that, as it does for the Bell, so a near miss is a miss. It may never hurt more. What only decorates may stick out, but must not look sharp or bright.

## Movement

- **Answer at once.** The first frame after a button is already the move. Weight comes afterwards, in the coat and the flame.
- **Warn, strike, rest.** The Bell slows down and grows before it strikes. The strike is the fastest thing in the fight. Then it stays long enough to be hit.
- **Loose things follow.** Coat, flame, Clapper and chain are springs. They trail, swing past and settle.
- **Show without lying.** Squash, sway, dust and shake never change what can be hit.
- Shake the camera only for a Slam, a broken Clapper and a beaten boss: 0.16 units, gone in 0.28 seconds. It needs a setting to turn it down.
- At most three bright flashes a second.

## The Bell's hall, back to front

1. Haze, lightest at head height
2. The far city and the great clock face, slightly blurred
3. Gears, chains and near towers, with mist between each layer
4. The dark window frame the fight stands in, and shafts of light
5. Warnings
6. Floor, ledges, hooks, the Bell, the players, and what hurts
7. Foreground: only below the floor's top edge or above the rail, so it never hides a player or a danger

Anything you can stand on has a lit top edge in `edge`. If it has none, you cannot stand on it.

## The display and menus

[Wick's workshop, all 64 pictures](audition-verdict.md) lists the 14 icons the Artist can use now, how to keep them clear of danger colours and what to paint next for the Long Meadow.

[Bag icons, third sheet](bag-icons-3.md): 16 icons for the first things of step 2. [Fourth sheet](bag-icons-4.md): the Rest potion, five weapons, the bosses' gifts and the Meadow's first materials. [Fifth sheet](bag-icons-5.md): the Lamplighter Armour, worn things and more materials. [Sixth sheet](bag-icons-6.md): the last worn things, the Blocks of the side lands and the back walls. With it every thing in the bag has an icon. [The lamps of the lands](land-lamps.md): Turnip, Cone, Shade and Cave lamp, as they stand in the World and as icons.

[Peg the carpenter](peg.md): knocking in the cellar, on the way home, at work, with the bun and sitting, and the chalk mark on the door.

[Things that stand in the World](world-things.md): the boat, the apple tree, the empty plot, the signposts and the memory lamp.

[New weapons in use](weapons-in-use.md): Cold Nose, The Other Boot, Camel Spit, Long Sting, Ten Drops, the seven heads of Pond on a Stick and Returned Post, at the size at which they hit.

[Turnip Grin and Wooden Head](worn-costumes.md) on the Lantern Spirit, for all four masks, and which other worn finds should be seen.

- **Display** (`display`, Texturina): names, titles and menu lines. **Body** (`body`, Alegreya Sans): everything that is read. Both are free under the SIL Open Font License.
- Sizes are for a 1080p screen and grow with it. Nothing is smaller than 20 pixels.
- No boxes round menu lines. A small flame lights beside the chosen one.
- Panels have nearly square corners and thin `edge` lines, like stamped metal. Only lamps, beads and badges are round.
- Your own Lantern Spirit always has the small white mark over it. It is what tells you apart from a friend with the same character.
- Write short, plain lines that start with the verb. Use the words of `GLOSSARY.md`.

## Where it comes from

Everything is drawn and animated as code by Claude; no picture was bought or copied. Steam asks developers to declare art made with AI, so declare it. These drawings are the plan for the game's look. The Lantern Spirits are being brought into Unity first; everything else in the game is still plain shapes. `unity.md` says how it is done and what is left.
