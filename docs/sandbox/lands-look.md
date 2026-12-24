# How the first five lands look

By the Art Director, 2026-12-24, for [the order of variety](variety.md) (decision 68, [#64](https://github.com/edisonmalasan/project-lantern/issues/64)) and [the table of lands](lands.md), which the user has not answered yet. **Nothing of it is built.** Four of the five are in [one picture](look/lands/four-lands.png), made to judge the direction: by day only, and its creatures and plants are sketches, not parts for the game. The Caverns and every night are still only words, and their colours only calculated. The rules for all lands are in [the design system](../design-system/README.md).

**In short**

| Land | You know it by | Main colours | Its lines are |
|---|---|---|---|
| **The Long Meadow** | High grass, round trees, a mill, white clouds | green, sky blue, warm earth | round and springy |
| **The Whitewood** | Snow on everything, pointed firs, a frozen waterfall | white, pale blue, dark fir green | long slopes, and sharp corners in the ice |
| **The Singing Dunes** | Smooth dunes with one sharp crest, the ribs of a giant | gold, pale turquoise, sandstone | long, low and sweeping |
| **The Caverns** | Dripstone, lakes, old mine props, points of light from gems | grey, chalk, a little moss | hanging and dripping |
| **The Sunk City** | Towers, pipes, a clock, lamps | teal haze, dark stone, brass | upright, straight and round |

Told apart three times over: by the outline of the far view, by the edge you walk on, and by the colour. Take away the colour, and each must still be known.

## What holds for all five

1. **By day a land is bright.** Sky and far view are the lightest part, the ground is of middle brightness, the players' coats are the darkest thing on the picture. Behind the play there are at most three layers, each calmer than the one before it.
2. **The edge you can stand on has two lines:** a dark one outside (`ink`, 2 pixels at game size) and a light one just inside. In front of a bright sky the dark one is seen, in a cave the light one. The ground of the city and the stone that is drawn already keep their pale line; in front of a bright sky they get the dark one too.
3. **What grows does not hide.** Grass, flowers and snow stand at most 0.3 of a Block over the edge. Nothing in the foreground is taller.
4. **Deep ground sinks into the dark tone of its land,** not into the same ink everywhere: warm brown, night blue, dark umber.
5. **Red, pink, violet and orange** only dark, pale or dull ([the three ways](../design-system/README.md#red-pink-violet-and-orange-in-lands-and-creatures)). All colours below keep to it.
6. **The players' outline is not optional.** Some grounds are the very colour of a player: Tallow in front of the pale horizon of the meadow or the dunes (2 apart, under 8 is the same), Glim in front of the meadow's sky (6), Wick in front of sand (5). There the dark line is all that parts them.
7. **Each land has its own sky, by day and by night,** and one large thing far away that shows where you are. The great clock is seen from the city only.

## Light by day and by night

[The formula](look.md#how-bright-a-picture-is-shown) stays. Only the colour of daylight differs from land to land. **I keep the middle number, green, the same everywhere:** it decides where day and lamp meet, so nothing that is tested there changes.

| Daylight (red, green, blue) | In the Bright | In the Dim | It feels |
|---|---|---|---|
| Sunk City | 0.79, 0.86, 0.92 (as now) | 0.30, 0.37, 0.46 (as now) | cool |
| Long Meadow | 0.86, 0.86, 0.80 | 0.27, 0.37, 0.50 | clear sun; blue summer night |
| Whitewood | 0.80, 0.86, 0.92 | 0.27, 0.37, 0.54 | thin winter sun; snow lit by the stars |
| Singing Dunes | 0.92, 0.86, 0.74 | 0.32, 0.37, 0.52 | hot; a cold night after it |
| Caverns | that of the land above, where a shaft lets it in | the same | |

- At a border the three numbers and the skies pass into each other over about one screen, 25 Blocks. The ground does not mix: each Block belongs to one land, and the border is [ragged](lands.md#where-the-lands-lie).
- **"None" for new things:** the brown row for earth, sand, sandstone, wood, plants, fur and all Mobs. The other row for snow, ice, stone, chalk and water.
- **Night is not black above ground.** You see the ground and the outline of every Mob against the sky. Really dark is only below.
- *For the Lead Programmer:* three numbers for each land and time, by the player's column. If one set for the whole World is much simpler, take today's and I put the warmth into the drawings.

## 1. The Long Meadow

**Mood:** the first warm morning of the holidays. At night large, quiet and a little adventurous, not frightening.

| | Colours |
|---|---|
| Sky by day | `#7cc0e8` above to `#f1f4d8` at the horizon; clouds white with a pale blue belly `#d5e6f0` |
| Sky by night | `#17294a` to `#3d5f7c`, many stars; hills `#24435a` |
| Far hills | `#9fce9c`, paler with distance |
| Grass | `#6fae43`, its light line `#cdea8a` |
| Earth | `#7a5a3e`, sinking to `#2a2019` |
| Trees | leaves `#4f8f45`, lit side `#7dbb59`, bark `#6d4f37` |
| Small touches | flowers white, pale blue `#dfe6ff`, pale yellow `#fff3b8`. **No poppies:** strong red small spots are a warning's colour |

- **Ground:** soft steps with round shoulders. Grass hangs over the edge in uneven tufts. In the earth pebbles, roots and now and then an old boot. Second Block: field stone, round stones in moss.
- **Plants:** oak (broad, low crown, one long bare branch that carries a hook), hazel (many thin stems), high grass that bends when somebody walks through it.
- **Seen from far:** the mill on its hill. Its sails turn slowly, and faster before rain.
- **Rain:** thin slanting lines, pale, at most a third as strong as the thread; the green gets deeper, not greyer.
- **Night:** fireflies are small, pale green-yellow and blink. They are the only thing here that shines and is neither a player nor a lamp; they stay behind the play.

**Its creatures** are round, well fed, of wool, straw and feathers. No thorns, no teeth to be seen.

## 2. The Whitewood

**Mood:** quiet, crisp, sparkling. Beautiful before it is dangerous.

| | Colours |
|---|---|
| Sky by day | `#a9c9e2` to a creamy horizon `#fbf1e2`, a low pale sun |
| Sky by night | `#122042` to `#3f6488`; the northern light `#8fe0b8`, slow and soft, only high in the sky |
| Mountains | `#c6d8e6` with white tops; far firs `#86a7c0` |
| Snow | `#f8fbfd`, its shadow `#b5cfe3` |
| Ice | `#5d95b8`, sinking to `#16314a`; cut edges `#d9f0f8` |
| Firs | `#2f5663`, trunk `#4b3a33` |

- **Ground:** snow lies thick and round over every edge and hangs a little over the side, with icicles under it. **Where you slide, there is no snow:** bare ice with a hard straight edge and one long white gleam. So you see it before you step on it. Below: large cut faces of ice, and here and there something asleep in it, as a pale dark shape.
- **Plants:** fir (a slim pointed cone of five branches, each with its snow), a birch with bare twigs, frozen berries in pale yellow.
- **Seen from far:** the frozen waterfall, a pale curtain between two cliffs.
- **Snowfall:** round flakes, slow and in front of everything but players, Mobs and warnings; at most 60 in view. No white-out: a storm takes away the far view, never the edge you stand on.
- **Icicles that fall** are a danger only if a Mob or a trap drops them, and then they get a warning like every other.

**Its creatures** are of fur and ice: a thick, soft outline above, thin quick legs below. White ones need a blue shadow side at least 15 darker than the snow (lightness x 100), or they vanish without meaning to.

## 3. The Singing Dunes

**Mood:** wide, golden, a little grand; old jokes on old stones.

| | Colours |
|---|---|
| Sky by day | `#6fb8c6` to `#fdf0cd`, a white-hot sun |
| Sky by night | `#1b2350` to `#5d6a94`; dunes `#6b6a80` |
| Far dunes | `#ecce8c` |
| Sand | `#e2bb70`, its light line `#fff3cc` |
| Sandstone | `#b98a50`, lower `#8f6b45`, sinking to `#3a2a20` |
| Cactus and palm | `#4f8059`, lit edge `#9cc48b` |
| Bone | `#f3ead2` |

- **Never more orange than this.** Sand is 14 from a Snare's orange, sandstone 12: that is the edge. No sunset in orange or red: evening here is pale peach and dusty blue.
- **Ground:** long smooth slopes with one sharp crest; the side away from the sun is one tone darker. Thin wind lines in the sand. **Loose sand that will fall** has a rough grainy edge and trickles; firm sandstone has flat layers. Second Block: carved sandstone, with small pictures of animals doing silly things.
- **Plants:** a fat cactus with one pale flower, a palm at the water hole, dry thorn bushes that roll.
- **Seen from far:** the ribs of a giant, pale against the sky. Near ones are hooks for the thread.
- **Sandstorm:** the far view fades to `#ecce8c`, and streaks run with the wind. Players, Mobs, warnings and edges stay clear.
- **Below:** burrows with round walls, old tombs with straight ones. Light falls through cracks in thin beams.

**Its creatures** are lean, long-legged and long-necked, or flat and armoured. Many wear something: a cloth, a jar, a bandage.

## 4. The Caverns

**Mood:** curious and deep. They are dark, but they are full of finds, not of ghosts.

| | Colours |
|---|---|
| Stone | `#6b7378`, its light line `#d8dcd6`, sinking to `#12171b` (as drawn and passed) |
| Back wall | `#454d50` |
| Dripstone and chalk | `#cfc7b0` |
| Moss | `#5c7a4a` |
| Water | `#1f4a55`, one pale line on top |
| Mine props | `#7a5f42` |
| Gems | pale green-yellow `#cfe9a8`, deep blue `#2b3f8f`, white; later ones in pale rose and pale lilac |

- **They take on what lies above them.** In the uppermost third roots hang down under the meadow, ice veins under the Whitewood, warm dust and pale sand under the dunes, a pipe or a cog above the city. So you know below ground too where you are.
- **Ground:** the stone that is there. New is what hangs and drips: groups of stalactites, never one alone and never in an even row, because an even row looks like teeth, and teeth mean a Slam.
- **Light:** a player's own, lamps, gems and glowing moss in small spots. The glow of a find is still; what a warning does, it never does: grow, blink or point.
- **Seen through a hole:** a far lake with a beam of daylight, instead of the city's arches.

**Its creatures** are pale, smooth or of stone: large ears, small eyes or none, long feelers. The Old Miner is the one who carries a light, and that is how you see him first.

## 5. The Sunk City

**It stays as it is drawn and passed.** Haze `#4b7a82` to `#8fb6b5`, stone `#34505a`, light line `#cfe6df`, brass `#8a6b3c` and `#c19c5c`, lamplight `#ffe2a6`. "It is all one clock" holds here.

- **New:** where it meets another land. Above it the Belfry sticks out of the grass, with ivy up to its middle. Roots of the meadow have found their way into the uppermost rooms, a little sand or snow lies where a wall is broken.
- Its haze is now what tells it apart: no other land has teal air. The new drawings of the others keep away from it.
- **Its creatures** are things that got up and walk: brass, iron, wood, one yellow round eye with a slit. **This eye belongs to the city alone.**

## The creatures: families that share a body

About 170 Mobs can only be drawn if they share. **A family shares three things: the body's parts, how they are joined, and most of its movements.** What makes it belong to its land is drawn new each time.

**The test for every member of a family:** put it beside its relatives as black shapes. At least a third of its outline must be different, and nobody may have to look at the colour. A body with another colour is not a new Mob.

| Three things change | For example |
|---|---|
| **What it is made of** | jelly, ice, sand, stone; wool, fur, straw, bandage |
| **What it wears or carries on top** | a tuft, a heap of snow, a jar, antlers, a helmet |
| **One move of its own** | slides on, falls apart, drops from the ceiling |

### Eyes: who is dangerous

- **Mobs that attack** have eyes that catch the light and are seen in the dark, in pale yellow or white. How many and what shape belongs to the family. **Small harmless animals** have plain dark eyes and never shine. So in the dark you know what looks at you.
- The table of lands has two exceptions, and they are the point of those Mobs: the Snow Owl, seen by its shadow, and the Dripstone.
- **No Mob has white oval eyes in a dark mask.** That is the players' face. No evil brows, no grins, no lolling tongues.

### The families

The bodies are those of [the table of lands, section 6](lands.md#6-what-is-new-work), with two changes, because one set of parts cannot make both:

- **"Four legs, large" becomes two.** Heavy: Butting Ram, Golden Camel, Mould Hog, Bull Demon. Quick: Dune Jackal, Moon Wolf, Glass Colt, the rider's hare.
- **"Climber" becomes two.** Six legs: Glass Beetle, Honey Ant, and the Funnel Digger, which is an insect and no mole. Four legs and a tail: Tomb Lizard, Spitting Newt. The Curtain Spider with eight legs shares only the movement of the first.

| Family | The shared body | Meadow | Whitewood | Dunes | Caverns |
|---|---|---|---|---|---|
| **Slimes** (Gulps) | A soft heap with a flat foot; hops by squashing | **Gulp:** clear green, round. What it ate lies inside and can be seen | **Frost Gulp:** low and wide, with flat cut sides like a melting ice cube, snow on top; slides | **Sand Gulp:** a small pointed heap that trickles all the time; falls apart and heaps up again | **Cave Gulp:** hangs as a long drop, with lumps of ore in it |
| **Birds** | A body like a pear, two-part wings, neck and head set on | **Lantern Owlet:** almost all head, two great round eyes, tiny feet. **Pocket Magpie:** long tail, a bag | **Snow Owl:** broad, flat, silent wings | **Hungry Vulture:** bare bent neck, collar of feathers, trouser legs | none |
| **Bats** | Two large wings, a body like a nut | none | **Icicle Bat:** folded up it is an icicle, long and pointed | none | **Pebble Bat:** round as a pebble, large ears, comes in flocks. **Crowned Bat:** twice as large, with a bell |
| **Walking undead,** and the Snow Guard | A slim walking figure, about 1.6 Blocks high; loose joints, slow start | **Scarecrow:** arms straight out, straw at every end. **Old Soldier:** grass on the shoulders, bows first | **Snow Guard:** a snowman in a thick coat of clear ice. Two snowballs sit on the family's legs, its arms are bare twigs; when the coat breaks it jumps out, slimmer and quick. Never a person in the ice | **Unwrapped One:** all bandage, one long loose end behind it | **Old Miner:** bent, broad helmet with a lamp, pick |
| **Four legs, heavy** | Strong legs, high shoulders, head low | **Butting Ram:** a ball of wool on short legs, coiled horns that lie flat at the side | *later:* Thaw Mammoth | **Golden Camel:** the same trunk on long legs, chest between two humps | none |
| **Four legs, quick** | Long body, thin legs, deep chest | *later:* **Moon Wolf** | the **hare** of the Snow Hare Rider: long ears, long hind legs | **Dune Jackal:** huge ears, thin as a line | none |
| **Giants** | Shoulders above all, small head, walks on its fists | none | **Drift Ape:** a hill of fur with a dark face, snow on the back | none | *later:* **Boulder Giant** |
| **Rollers** | Walks slowly, shuts to a ball | none | **Rolling Marmot:** fat, with a flat tail | none | **Shell Roller:** a snail |
| **Diggers** | A rounded wedge with broad front paws | **Tunnel Mole:** velvet, pale pink nose | none | none | none |
| **Six legs** | Three parts, thin bent legs, feelers | none | **Glass Beetle:** clear wing covers, a gem on its back | **Funnel Digger:** flat, two long pincers | none |
| **Small people** | A short figure, large hood or hat, face in shadow, hands to be seen | none | the **Rider:** furs, a round hood | **Bandit:** a wide cloth, a rope | *later:* **Hermit Wizard** |

- **Slimes are not drops with a face.** No pointed top, no mouth, no smile: others have made that one famous. Ours is a heap whose two dark eyes swim about inside it, never quite level, and look at what they want to eat.
- **Nobody here has drowned, frozen or burned.** The dead are old and busy; no drawing shows how they died.
- **Undead here are polite, tired or busy,** not cruel: no blood, no grinning skulls. If a skull is seen, it is small and has a hat.
- **How large it may be drawn:** no more than 0.2 of a Block over its body on each side ([numbers of the Mobs](mob-numbers.md)). Horns, ears, tails and wings do not count, as arms and legs do not.
- **New bodies that no family gives** and that must be drawn from nothing: Stone Worm, Snapping Crayfish, Glass Jelly, Dripstone, and **The Lodger**, a chest on many small legs with somebody shy inside. Its chest is teal like every chest, because it is a real one. No teeth, no tongue: a chest that bites belongs to other games.

### What to draw first for the first World

Four slimes, two birds, three undead, then the heavy animals: **each family's first member is drawn and moved to the end before the second is begun.** Only then do we know what sharing really saves. My guess, not measured: a second member costs a third to a half of the first.

## Before a land gets its PASS

1. One picture at game size by day and one by night, with all four players, two of its Mobs and a lamp.
2. The same without colour, and as black shapes: is it known at once beside the other four?
3. All four warnings in front of its brightest and its darkest place, also for the three kinds of colour blindness.
4. The thread and a hook in front of its sky.
5. Nobody names another game first.

## Kept for later: the toads of the Toad Court (step 7)

From the Game Designer, 2026-12-24, agreed. Nothing is drawn yet.

- **Toads, not people with toads' heads:** broad, wet, dignified, short legs, wide mouth, calm golden eyes. You should like them at first sight.
- **Nothing recalls a real people:** no feather crowns, stepped pyramids, carved glyphs, jade masks or war paint, no jaguars or feathered snakes.
- They wear and make lily leaves, reed, wet glaze, spawn beads and pond bronze. Their city is round: bowls within bowls, spouts, canals, terraces like lily pads, in smooth yellow stone. Long Patience comes from the same hands, round and smooth.

## What I am not sure of

- **Thick snow and high grass** hide feet and small Items. If 0.3 of a Block is too much, I cut it to 0.2.
- **Bright lands make the lamps less special.** By day in the meadow nobody needs light. The night and the caves have to keep that feeling.
- **Sky and three calm layers for each land** cost memory. The Lead Programmer should say how many may be loaded at a border, where two lands are seen at once.
