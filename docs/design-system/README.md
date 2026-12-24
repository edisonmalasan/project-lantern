> **For review, 23 December 2026.** The drawings here show a new look that the user has not approved yet. On the branch `chore/project-design` the game shows it too, so that it can be judged while playing. It must not reach `first-playable` or `main` before the user says yes.

> **New heads and hands, 24 December 2026.** The user approved a dark metal mask with a living flame behind it, and simple glowing hands: [new heads](../concepts/heads/README.md), number 1. The drawings here still show the old lamp heads until the Art Director and the Artist have redrawn them.

Lantern Spirits are small people in dark metal masks with a living flame burning behind them, in a clockwork city that has drowned. The picture is dark shapes in front of lit haze, with a few glowing things that matter. It should feel lonely, quick and precise, and warm only where the players are.

## Five rules

1. **Light means something.** If a thing glows, it is a player, a danger, or something you can use. Everything else is ink or haze.
2. **Dark in front of light.** Play happens in front of haze that is lighter than any character. Limbs, floors and outlines are `ink`. The nearer a layer, the darker it is.
3. **Outline first, colour second.** Every character, attack and button must be clear as a black shape. Then it gets its colour.
4. **The flame is the face.** Mood, health and speed are shown by the flame behind the mask and the two bright eyes in it. No mouths, no text over heads.
5. **It is all one clock, in the clockwork city only.** Since 24 December 2026 every other land has its own shapes, colours and mood ([variety](../sandbox/variety.md)); the Art Director is rewriting this page for it. In the city, weapons are clock hands and a pendulum, rings are minute marks, hours are flames, the first boss is a bell. When something new is needed, look for it in a clock tower first.

## Our own, not a copy

The aim is the feel of *Hollow Knight: Silksong*: quick, exact, hand-drawn, dark and a little sad. Its things stay out of our game: no insects, pale horned masks, needles, silk, red cloaks or lace. If a drawing would make someone name that game before ours, change it. So the blade is a broad bronze clock hand, never thin, silver or with an eye, and coats have clean cut hems, never torn points.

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

- Give every coloured shape an `ink` outline. The haze can come close to a colour's brightness; the outline keeps them apart.
- Every danger also has a dark edge and a pale line. The room can be as bright as a danger's own colour, so the colour alone is not enough.
- A danger changes shape as well as colour. The colours are checked for the three kinds of colour blindness, but no player should need them.
- A new place in the city changes only the haze: its hue and how light it is. Ink, players, dangers and cold light stay the same everywhere.

## Sizes

One unit in Unity is 100 in the drawings. The camera shows 24.9 by 14 units.

| Thing | Size in units |
|---|---|
| Lantern Spirit, drawn | about 1.3 tall (Reed 1.4, Tallow 1) |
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

- **Answer at once.** The first frame after a button is already the move. Weight comes afterwards, in the cloak and the lamp.
- **Warn, strike, rest.** The Bell slows down and grows before it strikes. The strike is the fastest thing in the fight. Then it stays long enough to be hit.
- **Loose things follow.** Cloak, lamp ring, flame, Clapper and chain are springs. They trail, swing past and settle.
- **Show without lying.** Squash, sway, dust and shake never change what can be hit.
- Shake the camera only for a Slam, a broken Clapper and a beaten boss: 0.16 units, gone in 0.28 seconds. It needs a setting to turn it down.
- At most three bright flashes a second.

## The room, back to front

1. Haze, lightest at head height
2. The far city and the great clock face, slightly blurred
3. Gears, chains and near towers, with mist between each layer
4. The dark window frame the fight stands in, and shafts of light
5. Warnings
6. Floor, ledges, hooks, the Bell, the players, and what hurts
7. Foreground: only below the floor's top edge or above the rail, so it never hides a player or a danger

Anything you can stand on has a lit top edge in `edge`. If it has none, you cannot stand on it.

## The display and menus

- **Display** (`display`, Texturina): names, titles and menu lines. **Body** (`body`, Alegreya Sans): everything that is read. Both are free under the SIL Open Font License.
- Sizes are for a 1080p screen and grow with it. Nothing is smaller than 20 pixels.
- No boxes round menu lines. A small flame lights beside the chosen one.
- Panels have nearly square corners and thin `edge` lines, like stamped metal. Only lamps, beads and badges are round.
- Your own Lantern Spirit always has the small white mark over it. It is what tells you apart from a friend with the same character.
- Write short, plain lines that start with the verb. Use the words of `GLOSSARY.md`.

## Where it comes from

Everything is drawn and animated as code by Claude; no picture was bought or copied. Steam asks developers to declare art made with AI, so declare it. These drawings are the plan for the game's look. The Lantern Spirits are being brought into Unity first; everything else in the game is still plain shapes. `unity.md` says how it is done and what is left.
