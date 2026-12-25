# How we draw Project Lantern

Art direction under [decision 74](../decisions.md), 25 December 2026. Applies to every picture, including effects, icons and screens. **Only the Long Meadow trial may be painted before the user judges it.** Earlier passes still tell us which parts fit and which actions read.

## What to look at

In the [official gallery](https://hollowknightsilksong.com/) follow the edge of the ground in the green grotto. Hundreds of small overlapping marks gather at the lip. Just behind the figure there is a wide area of luminous, nearly unmarked colour. In the [store gallery](https://store.steampowered.com/app/1030300/Hollow_Knight_Silksong/), compare the blue fight, the mist with lamps and the warm interior. The colours and the direction of light change radically. The crispest little shape against the softest large shape still tells you where to look.

I looked at the two trailers on that same store page in sequences of frames. In the Release Trailer around 0:33–0:35 a long stroke, a compact burst and falling fragments read in succession. In the Reveal Trailer around 0:51–0:54 the figure changes its outline in the air while the distant light holds still. Watch the large shapes first, then the few things that move after them. The figures have long quiet surfaces, even in extremely ornate rooms.

**All numbers below are our drawing targets**, chosen for 1920 × 1080, 14 Blocks high, about 77 px per Block. They are not measurements of another game's files. Judge at that size after compositing. Multiply line widths by the export scale when painting larger. At 4× a 2 px line takes 8 source pixels.

## Drawing at game size

| Element | Today | Draw this way |
|---|---|---|
| Outside line | Even dark rims round almost every coloured part | Pull one confident arc along the silhouette. At a roughly 100 px figure use 2–3 px blue-black ink, narrowing to 1–1.5 on a lit turn and swelling to 3–4 under a weight or overlap. Change width once or twice per long arc. No wobbly noise. Keep the player's contour closed. |
| Inside line | Every joint, tuft and bevel has its own rim | Use 1–1.5 px at cuts and folds, starting thick at the pinch and tapering away. Lose the line between lit planes, between leaves inside a group and where an overlap goes into solid shadow. No ink on haze, rays, the outer glow or distant hills. |
| Shape | Round parts with details to tell them apart | Draw the black shape first. Give each figure one dominant mass, one opposing curve or wedge and a telling gap at least 3 px wide. For a small Resident start with head plus hat about 2/5 of the height, body about half, feet the rest. Vary the balance by job. Group tiny limbs into one gesture. Preserve approved sizes. |
| Faces, bodies and weapons | Rounded modelling, trim on each side, many short brush marks | Use two large fills and at most one accent plane per material. Start with 65% local colour, 30% shadow, 5% light. Cut a hard cast shadow under the cap, hand or handle. Allow one soft roll over 10–25 px across a broad curved surface. A blade reads by reach, grip and edge even with its decoration hidden. |
| Highlights | Shiny spots on eyes, cheeks, boards, bolts and every leaf | Choose one light direction for the whole place. Dry cloth, soil and wood get no white glints. On wet glass or metal use one broken 1–2 px stroke along the facing edge. Put its brightest part near a turn. Hide the next two tempting highlights. |
| Texture | Broad brush dabs cover the entire object | Leave at least two thirds of an actor's interior quiet. Put two or three tapered marks where a form bends. On scenery, pack fine scallops, slivers and ink pockets along a broken edge, then let them vanish into one dark mass. At play size grain should change lightness by about 1–2 points. Never stipple the whole picture equally. |
| Decoration | Repeated daisies, regular tufts, polished bands on fittings | Use one local motif in three sizes, in uneven groups. Let a patch run 1–2 Blocks, leave 2–4 open. Concentrate intricate work on a stationary landmark or the underside of a ledge. Leave breathing room behind moving hands, feet and faces. |

**Painter's check.** At full size a joint should disappear into the body where the two meet. At a quarter size the pose, the nearest ledge and the opening behind the figure should remain. If only highlights describe the volume, cover them and draw the shadow again.

## Colour, air and depth

Today much of [the Meadow](pictures/meadow-ground-c.png) sits in parallel, evenly lit bands. Give it a dark, interlocking edge and a luminous middle distance. Leave one broad irregular opening behind the action and let forms overlap the light on either side. The brightest part of the air can be low, off centre or split by a trunk. It belongs to the place and stays there when the player walks away.

Use **L = 100 × OKLab lightness**, **C = 100 × √(a² + b²)** for colour strength. Sample a patch inside a fill, away from its line. These are starting ranges for the **finished daytime Meadow**, excluding signals, glints and emitted light. Other lands carry over the separation of planes. Blur is the approximate width of a softened edge at screen size. Haze shares are a starting mix towards the local air colour in linear light, applied once, reduced if the painting already has mist.

| Plane, back to front | Today | L | C | Edge, haze and detail |
|---|---|---:|---:|---|
| Sky and cloud banks | Bright blue wash and separate white puffs | 72–92 | 3–10 | A coloured opening through a cooler canopy of air. Broad soft banks, 12–24 px transitions. Keep white for signals. |
| 1 · far hills | Very pale, skyline equally legible throughout | 68–83 | 3–7 | 8–14 px soft, 55–70% haze. One overlapping contour per ridge, broken by mist. |
| 2 · middle hills and mill | Sunny slopes, sharply divided sails | 54–70 | 5–10 | 4–7 px soft, 30–45% haze. Group mill and hill. Read one turning cross from its gaps. No windows picked out. |
| 3 · distant trees and hedge | Small crowns individually lit | 40–57 | 5–11 | 2–4 px soft, 15–25% haze. Join bases in shadow. Lose small branches against the air. Let light pool around the feet of this layer. |
| Ground and near oak | Even brown cut face, brightly modelled foliage | 25–45, lit grass 48–67 | 4–10, grass 10–16 | Sharp at contact. Gather darks below the lip. Fade buried detail quickly, down to L 16–24 in deep earth. One broad crown shadow, a few bright leaf tips against it. |
| People, Mobs, objects | Many small bright spots compete | 33–62, light planes 65–79 | 4–12, one small accent up to 16 | Sharp outlines and separated colour masses. A pale patch against dark or a dark patch against pale. Reduce background contrast behind a busy pose. |
| Players | Dark coats, lively fire, polished fittings | coat 18–35, mask ≤48 | cloth 3–10 | Keep identity colours on the rim and fire. Near-white eyes and fire core. Simplify the fittings. No haze. |
| Near framing shapes | Empty corners or an even dark border | 12–22 | 1–5 | One or two cropped silhouettes with no lit interiors. Vary their scale. Keep them at the margins and clear of play. |

For a camera move of 100 px, try 15, 30 and 55 px of apparent travel in the three distant planes, following [the existing camera convention](../sandbox/look.md#the-layers-from-far-to-near). Ground travels 100. Keep the sky still. Separate planes by overlap and value before adding blur. Keep back walls fixed to their Blocks. A far line that looks like a landing needs breaking up, even if it is soft.

## Light, movement and screens

| Element | Today | Change |
|---|---|---|
| Light | Bright paint on each object, much the same from edge to edge | One pool of light several Blocks wide cuts through cooler shadow. Let the far plane catch it first. Put the near forms partly across it. Continue the same light over neighbours. Keep the [game's light calculation](../sandbox/look.md#how-bright-a-picture-is-shown). |
| Glow | Several bright rims compete for attention | Begin with a tiny crisp core, one coloured inner shape and one soft falloff. For a lamp start with a 12–20 px warm inner bloom, then a faint wash out to 0.8–1.2 Blocks. The light that reaches the ground is separate. No glowing outlines around ordinary things. |
| Movement | Hinged pieces can drift at a constant rate | Draw the settled pose, the most compressed pose, full reach and recovery first. Keep the root responsive every frame. Try holding the drawn extremes for 2–4 frames at 60 Hz, crossing in 1–2, with a cuff, coat or leaf following 2–5 frames late. Redraw a fold at reversal if rotating a part breaks the contour. No change to attack or input timing. |
| Effects | A bright stroke often draws the whole path | Use one tapered sweep, thickest near contact, with a negative cut through it. Let 3–7 short chips separate and fall away. Try a 1–2 frame accent and a 6–10 frame tail. Leave the actual warning visible throughout. Keep the [flash and shake limits](README.md#movement). |
| HUD and icons | Shaded miniatures, repeated shiny frames, older lamp portraits | At 44 px inside a 56 px place use one silhouette, two fills, one 1–2 px incision and one accent. Keep holes at least 3 px across. Put count and Rarity outside the identifying shape. Use a small mask portrait, our flames and Light beads. Keep the active row crisp against a quiet dark wash. |
| Menus and cards | Straight rectangular panels and many similar rules | Keep measured layouts and controls. Use one deep field, thin 1 px pale rules that taper into air, and one small ornament at the heading or selected row. Leave at least one line of air between groups. Keep the [type, 20 px minimum and contrast pairs](README.md#the-display-and-menus). Give focus a change of shape as well as light. |

The galleries show the in-play display most clearly. The menu treatment above is our application of the same contrast and spacing to the bag, shop, character maker and text-heavy screens.
