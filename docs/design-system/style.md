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

## What stays legible

**The World opens in green daylight.** Keep the [Long Meadow](../sandbox/lands-look.md#1-the-long-meadow) feeling like the first warm morning of a holiday. Let the sky show blue through a wind-shaped opening, with pale straw sunlight on the grass. Turn shadow through leaf green into deep blue-green. Run a broad light patch across the middle hill and break its lower edge with the hedge. Under the oak make one dense shade with a few holes of sky. Let the field glow through those holes. Leave the horizon open. A black roof of branches across the whole view would turn the Meadow into a cave.

Use the land's colour swatches as local paint. Get depth by grouping shadows and losing distant edges. Keep the [five daylight colours](../sandbox/lands-look.md#light-by-day-and-by-night). In the Dim, leave the same shapes in place. Let the horizon go blue, the grass cool to bottle green and the undersides merge. One lamp should reveal the grain of a bank close by and lose it again farther along. Keep night quiet enough to see the fireflies.

| Where the style could confuse play | Our answer |
|---|---|
| Deep framing shadow could make all lands one dark wood | Give the Whitewood tall pale gaps and blue shadow, the Dunes long ochre sweeps and plum shade, the Caverns overlapping stone vaults with local light, the Sunk City vertical teal and brass. Keep each [landmark and mood](../sandbox/lands-look.md). Carry the ink and depth rules across lands. Keep dense corners asymmetrical and outside the route. |
| Dark coats vanish against a trunk. Pale fire vanishes in sun | Keep the dark outer line across light. Where two darks meet, lift the scenery locally or open a gap in the foliage. Keep Wick's round brow and swept gold tongue, Reed's long face and green spire, Tallow's wheel and cream mane, Glim's half mask and blue comet. Test all four against both extremes and against one another, full and at the last flame, with the owner's white marker still visible. |
| A painter might make the head pale to draw the eye | Keep the [mask and fire](README.md#the-players-mask-flame-and-hands). Use the 1.5 px coloured rim and two near-white eyes at least 3 wide by 5 high with 2 px of dark metal around them. Flame comes from behind, leans with speed and shortens to 45% at last health. Keep at least two thirds of its outline clear of gear. Follow [sheet 2](new-heads.md) for brow coverage by area, the hat, low roofs and hands. Ghost eyes go dark. Crumb's wooden head stays unlit. |
| Bright accents, falling sparks and lit brass can mimic a warning | Keep the four [danger colours and shapes](README.md#red-pink-violet-and-orange-in-lands-and-creatures) at full strength above the scenery. Slam red with teeth, Sweep pink with a clock hand, Toll violet with minute marks and a gap, Snare orange with a diamond or thorned band. Ink outside, pale line inside. Ordinary effects get none of those combinations. Keep active shapes at least as large as what hurts, with their true start, end and safe gaps. |
| Mist, a white attack or a reflection could swallow the Tether | Keep a dark backing to the cold thread, a fine bright core and travelling beads from hand to target. Preserve the [dashed selection ring and gold transfer of Light](components/Tether/README.md). Clear the air behind the hook. Let a swing trail die away before it can look like a second thread. Keep weather and foliage out of the reserved cyan. |
| A rich turf edge could conceal the surface or suggest a false platform | Code owns the [Block outline](../sandbox/look.md). Top error ≤0.05 Block, other edges ≤0.12. Keep 2 px of ink outside and a pale mark just inside walkable tops. Continuous and cornered for firm, broken and rounded for loose. No seams within one material. Clip ornament to the real cuts. Keep grass crossing the lip within 0.3 Block. Tall stalks go behind play. Keep the aim frame, staged cracks and slope exact. |
| A near silhouette or detailed wall could hide a dig or a friend | Frame with cropped dark shapes below the playable lip or at the outside of a ceiling. In the open World keep them behind play and anchored to ground that still exists. No screen overlay across the route. Leave gaps around landings. An unreachable distant contour has no pale top and no level run over one Block. |
| A quick flourish could move the target or bury a signal | Preserve the box, contact point and response on the first frame. Confine exaggeration to the visible drawing. A flame goes behind hands, hazards and solid Blocks. A Mob's hit reaction leaves its warning visible. Trim effects first when four friends overlap. |

**Check the finished colours.** Use the [tokens](tokens.json) and the nearest Euclidean distance in OKLab × 100. Check solid pixels (alpha ≥ 0.5) of non-warning art before use and the visible result after scaling, lighting and rounding. Minimum 8 from every danger. Keep Wick at least 12 from Snare. Glim's existing 9.9 from Toll needs a moving overlap check. For warning hues keep to dark (L ≤42), pale (L ≥85) or dull (C ≤8) and the stricter [colour-blind checks](README.md#red-pink-violet-and-orange-in-lands-and-creatures). Exclude the intended signals themselves from the background test. Check the warm pool, its edge and fractional camera positions. One unlit sheet cannot certify a lit scene.

**Before a whole land passes**, use the [land checks](../sandbox/lands-look.md#before-a-land-gets-its-pass) including the four players, two Mobs, lamp, Tether and warnings on light and dark, in grey and with the three colour-vision simulations. Also dig a one-Block hole, leave a pillar and replace a slope. No paint shifts on the neighbouring Blocks. The first style trial answers a smaller question.

## What stays our own

Judge resemblance in two passes. First squint at the whole picture. The hierarchy of ink, flat colour, luminous air and dark framing should be familiar. Then look at what each shape actually depicts. It should belong to this World. If a figure, skyline, arrangement of props or display emblem identifies the reference on its own, redesign that subject. Start the layout from our Block grid and the actions our players need to take.

Keep the [exclusions in the README](README.md#our-own-not-a-copy) exactly. No insect people, pale or horned masks, needles, silk, red cloaks, lace or white eyes in a dark floating shape. Ordinary wasps, ants, beetles and moths can be animals. Keep the players' lit eyes in their grounded metal faces, and use the ember when a Ghost floats. A clock figure can be a baker with a wooden head. The broad bronze hand, the oak rooted in a ram and the garden gate inside a Gulp all have jobs here. Draw those jobs.

**For every image request** describe the subject, staging, light and mark making in plain words. Never name the reference game, its makers or a character from it. Never attach their pictures, crops, tracings or frames. No copying creatures, characters, places, compositions, symbols, HUD shapes or pictures. Use only our own approved construction guides for proportions and parts. Keep official references out of the repository, the painter's inputs and anything published. The links at the top are for looking only.

**Reusable direction for the painter**

> Hand-drawn side view. Pull a dark tapered line around each moving silhouette. Let it gain weight under the form and disappear inside the shadow. Use a broad local fill, a single decisive shadow shape and one restrained light plane. Leave faces and cloth largely unmarked. Keep sharp detail in little groups along ledge undersides and the turns of old branches. Build the distance from overlapping, increasingly soft shapes in coloured mist. Leave a wide pool of luminous air behind the action. Frame it with an uneven dark mass at one side and a smaller echo low on the other. No polished bevels, all-over gloss, repeated outlines around each part or evenly scattered surface noise.
