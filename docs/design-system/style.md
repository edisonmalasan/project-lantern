# How we draw Project Lantern

Art direction under [decision 74](../decisions.md), 25 December 2026. Applies to every picture, including effects, icons and screens. **The Long Meadow trial is the direction** (the Producer, 25 December 2026, 21:40, with the changes named in [STATE.md](../STATE.md); the user may still say otherwise). Paint one land at a time, the Long Meadow first. Earlier passes still tell us which parts fit and which actions read.

[Drawing](#drawing-at-game-size) · [Colour and depth](#colour-air-and-depth) · [Light, movement and screens](#light-movement-and-screens) · [Readability](#what-stays-legible) · [Originality](#what-stays-our-own) · [Reuse decisions](#verdict-on-existing-art) · [Designer’s trial](#trial-for-the-designer)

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
| A painted Mob's warning could turn into a flat coloured blob | **Tint the part, keep the ink.** When a painted weapon, horn, claw or beak lights up in a danger colour (Slam, Sweep, Toll or Snare), tint **only that part's lit planes** inside its **own cut-out silhouette** — leave dark ink outlines untouched (linear luminance `Y ≤ 0.025`, blending smoothly across `0.025..0.105`) and never bleed flat warning colour over neighbouring grass, cloth, fur or skin. Keep the warning part clearly layered against adjacent overlap (e.g. a brow fringe stays un-tinted over a horn root). Non-warning parts must still clear every danger by ≥ 8 in OKLab × 100. |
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

## Verdict on existing art

This replaces the old **style** passes. Keep the original files, prompts, cut coordinates, pivots, timing and measurement records. Retest any changed drawing. **Stays** keeps the indicated work in its stated role. **Script** means change the source drawing, colours or assembly in code, then export again. **Repaint** means the shape or the distribution of detail needs an artist. These are decisions about reuse, not orders to begin.

### The 14 Meadow paintings

Numbers follow [the original list and ground C](painted-meadow.md). Two need new painting, including the master. Ten can be changed by script. Two stay in their existing roles.

| No. and sheet | Verdict | Least work that gets there |
|---|---|---|
| 1 · Master | Repaint | The trial below becomes the guide if approved. The old even light and glossy crowns would teach the next painter the wrong thing. No separate new master. |
| 2 · Earth | Script | Keep the closed tile. Compress the brush contrast, shade under the turf in joined hollows and let the cut face darken faster. |
| 3 · Field stone in moss | Script | Keep the 94 px wrap. Group darks across several stones and suppress the diagonal grain with broad patches of shade. Check three repeats again. |
| 4 · Grass edge | Stays | Comparison sample only. Ground C already uses drawn grass. Change that generator to group blades into broad tapering fans, with ink pockets beneath. No new edge sheet. |
| 5 · Small things in the earth | Stays | The muted pieces are already quiet at their buried scale. Keep the partly hidden sole, sparse placement and the depth tint of the surrounding earth. |
| 6 · Flowers and high grass | Script | Remove petal shine and internal rims. Use a single pale petal mass and a centre. Keep the stalk pivots, thin the groups and repeat the yellow-flower lamp test. |
| 7 · Hazel | Script | Retain forked fans and crown silhouettes. Fill each crown from its alpha with one dark and one broken lit shape. Lose individual glossy leaves at this scale. |
| 8 · Oak wood | Script | Preserve the long bare limb and twisted fork. Mask out interior seams and most grain. Draw a deep crotch shadow and a few tapering bark cuts along the bend. |
| 9 · Oak leaves | Repaint | The current stacked cushions of individually lit leaves repeat at every join. Draw interlocking shadow masses, cut sky holes of unequal size and group fine leaf edges only where light enters. |
| 10 · Clouds | Script | Join banks, soften lower edges into the sky, keep the windward sweep and reduce the brightest white. |
| 11 · Far hills | Script | Keep profiles and offsets. Lose parts of the skyline in the new haze and lower the contrast inside each ridge. |
| 12 · Middle hills | Script | Keep the plateau and overlaps. Replace the patchwork of equally sunny slopes with one sweep of light crossing the joins. |
| 13 · Far trees and hedges | Script | Merge bases, vary the height of gaps and use one dark plane with a lighter mist at its foot. |
| 14 · Mill | Script | Keep separate sails, pivot and clearance. Recolour as a subdued pair of shapes on plane 2. Soften after rotating. |

### The first five minutes

Keep the [measured placements](painted-first-minutes.md). Two repaints and three changes by script. The lamp and bench need work before they meet the new rule too.

| Sheet | Verdict | Least work that gets there |
|---|---|---|
| 1 · Ordinary Gulp | Repaint | A tint leaves the shiny tube round the jelly, pearl eyes and six miniature polished props. Draw one uneven skin with a pooled dark underside and one short reflection. Two small wandering dark eyes. Keep the six contents separate, breaking the top, with the guarded side legible. |
| 2 · Lamp at the start | Script | Keep the bolted silhouette and separate flame. Use the frame as a mask for enamel, brass and one glass shadow. Remove scattered chips, keep one glint and the warm-pixel correction. The fire supplies the light. |
| 3 · Scrap heap | Script | Reuse the three cuts. Flatten both metals, lose the bevel on each tooth and darken the trampled grass. Keep both bends, the cog hole and the gathered state per player. |
| 4 · Crumb | Repaint | The many round highlights on cap, cheek and apron describe a polished doll. Redraw in broad overlapping shapes with a deep fold under the cap. Preserve wooden head, pin, eyes, apron, shoes and separate knocking arm and bun. Repeat the pocket and warm-light tests. |
| 5 · Workbench | Script | Rebuild the board, braces, saw and vice as simple filled paths using the measured anchors. Drop the wood grain and bevels. Use one shadow under the board and one blade edge. Keep the jaw opening and 154 × 87 px placement. A colour filter alone fails here. |

### Figures, fights, icons and screens

| Existing work | Verdict | Keep and change |
|---|---|---|
| [Hill Ram](test-hill-ram.md), master and motion | Stays | Construction and motion reference only. Preserve the hill, spiral, tree, exposed earth, leg timing, pivots and two horn warnings. Retire the old master as a paint reference. |
| Ram A and B | Repaint | Merge grass streaks into hanging masses with a few cut tips. Group the stone face into planes and turn the many bright root strands into one dark spiral with a broken inner line. Keep the eye and acorn positions. |
| Ram C and D | Script | Simplify the small stone legs and bindings. Use the new oak crown shapes at miniature scale, retaining the branch sockets, nest and bird. The alternate leaves remain process tests. |
| [Heads, sheet 1](pictures/heads-1.png) | Script | Keep four outlines, combinations, eyes and colours. Vary outer ink, drop metal bevels, unite fire tongues around one core. No new head design. |
| [Heads, sheet 2](new-heads.md), hands, Ghost and gear | Script | Preserve passed poses, readable grips, brow coverage and flame clearance. Give coat folds one joined dark and hands one light plane. Simplify smoke, keep the ember. Regenerate all states from the same parts. |
| Earlier lamp heads, kitchen, space and face explorations | Stays | Archive only. Replace every live lamp portrait and old figure in a regenerated scene with the approved mask and flame. Do not convert a glass head by tinting it. |
| [Step 1 Mobs](../sandbox/look/step-1/mobs-group.png) and [second group](../sandbox/look/step-1/mobs-52.png) | Script | Trundler, Wick Snipper, Downpipe, Silt Diver, Moth Lamp and Button Thief keep their silhouettes, actions and sockets. Group metal highlights and cloth folds. Taper limbs and remove circles drawn round every joint. |
| [Painted creature studies](../concepts/creatures/verdict.md) and early land stand-ins | Repaint | Keep the earlier subject decisions, including rejected designs. Use the accepted ideas when their turn comes. No whole scene is a sprite. The ordinary Gulp and ram above replace their studies. |
| Bell, Clapper and hall | Script | Preserve the readable swing, gaps, lettering space, dark architecture and depth. Simplify the body panels. Break equal bands of light and let the side arches sink together. |
| Great-Uncle Gulp | Stays | Keep [the plain motion study](painted.md) for shape and timing only. His final surface and swallowed objects still need their first production art. Other bosses that exist only on paper start under this sheet. |
| Warnings, hit shapes, aim marks, Tether and hooks | Stays | Preserve exact shapes, colours, times, rings and safe openings. Test over the revised art. |
| [Hand weapons](../sandbox/look/step-1/hand-group.png), Helpers and effects | Script | Keep grips, joint positions and range. Use broad flat silhouettes and one sharp edge. Taper sweeps and break up dust. Draw the Meadow weapon variants from their own silhouettes. |
| [Step 1 ground](../sandbox/look/step-1/ground-group.png), walls, buildings, stations and finds | Script | Keep masks, joins, materials and shape rules. Group the busy rock cuts and reduce repeated rivets and highlights. The specific opening objects above take precedence. |
| [City](../sandbox/look/step-1/view-day.png), caves and [early land views](../sandbox/look/lands/four-lands.png) | Script | Keep silhouettes, landmarks and camera rules. Give each plane its own edge softness, light opening and shadow groups. Preserve the four-land picture as a layout comparison. |
| [Step 1 icons](../sandbox/look/step-1/icons-group.png), Rarity, conditions and pings | Script | Retain shape distinctions, counts, directions and Rarity marks. Simplify fills at actual slot size and remove the shiny backing. |
| [Workshop audition](audition-verdict.md) | Script | Keep the 14 mappings and use their outer shapes as guides for new two-fill icons in code. Preserve the loop, pick bell and other identifying holes. The old colour correction alone no longer passes. The 25 models and 25 set aside stay out of play. |
| [Fight display](pictures/hud.png), boss bar, prompts, menus and cover | Script | Keep type, contrast, safe areas, health flames, Light beads, control hints and focus behaviour. Replace lamp portraits, quiet heavy borders and limit ornaments to one per group. |
| [Bag, shop, crafting, character maker, room check, building, paint, notebook, multiplayer and Event sketches](../sandbox/screens-two.md) | Stays | Keep information, navigation and measured layouts as plans. Apply the new screen treatment when drawing them. No reason to repaint a wireframe. |

Work in source files. Rebuild derived atlases, comparison pictures and previews from them when needed. Keep old evidence with its date. Nothing here calls for painting over an export or changing a saved Item, a box or a rule.

## Trial for the Designer

**One view of the Long Meadow, twice at 1920 × 1080.** Paint a single scene split into layers for this test. Deliver `pictures/meadow-style-day.png` and `pictures/meadow-style-night.png` in this folder, without titles, text, borders or interface. Keep the working layers and the exact words used. No production sheets, other repaint or additional scene. The Producer gives the go-ahead for this trial.

**The moment.** Crumb is up and offering a bun. Wick has stopped between the baker and a calm garden-gate Gulp. The snail has nearly reached the top of the post. The oak shelters the right side of the clearing. In the distance the mill is just visible through a break in the hedge. No fight, other actors or decorative lights.

### Lay out the view first

Lock this camera for both pictures. Use 77 px per Block. All positions are in screen pixels from the upper left, positive down. The foot is the bottom centre. Use these marks for the rough drawing, then check the final composite against them. Draw the people at play size even if empty sky looks tempting.

| Part | Place and size | What must read |
|---|---|---|
| Ground | From (0,675) to (190,675), slope down to (344,829), flat to (498,829), step up to (498,752), flat to (1345,752), step up to (1345,675), flat to the right edge | A two-Block slope, a shallow hollow and two one-Block steps. Keep a clean top under every foot. Short turf, broken roots and a few shadowed stones. |
| Gate Gulp | Foot (652,752), about 103 wide and 83 high | Face right. Two dark eyes low on the right, one light catch. Two continuous posts through the top and visible air in the diagonal brace. Weight the right post. Keep the snail small. |
| Wick | Foot (883,752), full height about 115 | Turn towards the bun. Round dark clock mask with hour marks, two lit eyes, separate small glowing hands, short dark coat, unequal swept gold tongues behind the brow. Rest the broad bronze blade low, clear of the lamp. Keep the [passed proportions](pictures/heads-1.png). |
| Start lamp | Foot (1076,752), 56 × 83 | Fixed to the ground. Bolted foot, low blue-green reservoir, little wheel, one pale 17 × 29 flame on the wick below the rolled lip. Lit in both views. |
| Crumb | Foot (1192,752), about 103 high | Face left. Slumped oat cap, wooden ball head, dark pin eyes, brass neck joint, teal cuff, floury apron and short feet. Offer one small scored bun towards Wick. Leave air between bun and lamp. |
| Oak | Root near (1580,675). Crown begins near y = 90, partly cropped at right | Broad, low and crooked. A long bare limb reaches left above the baker. Cut two or three sky holes of very different sizes. Keep the trunk away from the figures. No hook or dangling light in this test. |
| View | Mill near x = 460 on the middle hill. Open the air between x = 540 and 1280, especially at head height | Sky, far hills, middle hill with mill, nearer hedge. Keep the brightest opening behind Wick. Put the darkest clusters under the oak and low on the left. Leave space above the field. |

Use the [Meadow](painted-meadow.md) and [opening sheets](painted-first-minutes.md) to locate pivots and recognise our subjects. Take the line and shading from **this** sheet. Make an original placement sketch if the painter needs a guide. Do not feed the old glossy group portraits back as the look to match.

### Words for this one painting

Use the [reusable direction](#what-stays-our-own) with the layout and the following passage. The two exports share the **same drawing**. Relight the layers for night, keeping every outline, pose, mill angle and blade of grass in register.

> A wide side-on playable clearing on the first warm morning of the holidays. Fresh grass in slanting sunlight, cool green shade, a blue sky opening to pale straw at the horizon. Through three overlapping veils of summer air, a little four-sailed windmill on a shoulder of land. A broad old oak on the high bank at right, its crown a strong cut shape pierced with sky. Bank the leaf detail along its lower edge. Underfoot, light grazes a narrow grassy lip and gives way quickly to rich dark earth. Keep the small standing figures sharply legible and leave quiet light between them. A low garden gate suspended in a clear green creature on the left, a little traveller in a short coat and round dark metal mask with hour marks and living gold fire behind it in the centre, a bolted oil lamp and a wooden clockwork baker offering a bun at right. Keep the figures small, the land generous, the outlines lively, the faces simple and the hands distinct.
>
> For night, keep the view open and blue with distant muted stars. Let the hill shoulders and the oak's sky holes remain visible. One fixed oil lamp spills warm light across the turf, cuff and lower branches. Let the light fall away across the slope. Keep the little traveller's fire visibly gold and their eyes crisp. Hold the gate against a lighter patch of blue-green air. The scene feels safe and a little adventurous.

### Review and stop

1. **Designer** sends both full-size files and the source notes to the Art Director. Include how the day and night layers were aligned. Keep any measuring overlays out of the pictures.
2. **Art Director** compares them at full size, at 480 × 270 and in grey. First glance finds Wick. Second finds the bun and the gate. At full size check that the eye can follow the whole ground through the hollow, that both feet meet it, and that the painter has held back the shine on the wood and leaves. Compare the silhouettes in both states. Check danger distances in the finished colours, especially the lamp, bun, bark and gold tips. Report anything the static pair cannot prove.
3. **Producer** shows the same pair to the **user** before any other painting is redone. Ask whether this is the look to carry through the game. A review pass on the pair alone releases no further work. If the look misses, revise this pair first.
