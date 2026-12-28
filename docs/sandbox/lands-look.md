# How the first five lands look

By the Art Director, 2026-12-24, for [the order of variety](variety.md) (decision 68, [#64](https://github.com/edisonmalasan/project-lantern/issues/64)) and [the table of lands](lands.md), approved by the user on 2026-12-25 with [the picture of four lands](look/lands/four-lands.png). **Its creatures were not: too plain** ([the order](creatures.md), decision 69). **Nothing of it is built.** The picture shows four of the five, by day only, and its plants are sketches, not parts for the game. The Caverns and every night are still only words, and their colours only calculated. The rules for all lands are in [the design system](../design-system/README.md).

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

**Its creatures** are half countryside and half somebody's belongings: turf, roots, garden gates, old coats ([their sheet](creatures-meadow.md)). No teeth to be seen.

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
- **Plants:** fir (a slim pointed cone of five branches, each with its snow — Whitewood's only playable tree); bare-twigged birches and pale-yellow frozen berries are background art only (birch cut from [#81](https://github.com/edisonmalasan/project-lantern/issues/81), see [lands-table.md](lands-table.md#what-grows-in-the-whitewood-and-the-singing-dunes-exactly)).
- **Seen from far:** the frozen waterfall, a pale curtain between two cliffs.
- **Snowfall:** round flakes, slow and in front of everything but players, Mobs and warnings; at most 60 in view. No white-out: a storm takes away the far view, never the edge you stand on.
- **Icicles that fall** are a danger only if a Mob or a trap drops them, and then they get a warning like every other.

**Its creatures** are built of snow, ice, firs and what the cold has kept. Their own sheet is still to come. White ones need a blue shadow side at least 15 darker than the snow (lightness x 100), or they vanish without meaning to.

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

**Its creatures** are built of what was buried and dug up again: ruins, cloth, bone, glass, sand. Their own sheet is still to come.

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

**Its creatures** are of stone that has had time: dripstone, ore, gems, old mine props. Their own sheet is still to come. The Old Miner is the one who carries a light, and that is how you see him first.

## 5. The Sunk City

**It stays as it is drawn and passed.** Haze `#4b7a82` to `#8fb6b5`, stone `#34505a`, light line `#cfe6df`, brass `#8a6b3c` and `#c19c5c`, lamplight `#ffe2a6`. "It is all one clock" holds here.

- **New:** where it meets another land. Above it the Belfry sticks out of the grass, with ivy up to its middle. Roots of the meadow have found their way into the uppermost rooms, a little sand or snow lies where a wall is broken.
- Its haze is now what tells it apart: no other land has teal air. The new drawings of the others keep away from it.
- **Its creatures** are things that got up and walk: brass, iron, wood, one yellow round eye with a slit. **This eye belongs to the city alone.**

## The creatures: they may share how they move, never how they look

**Changed on 2026-12-25 by decision 69.** What a creature is and looks like is now in a sheet for each land, first [the Meadow](creatures-meadow.md), and every one has to pass [the seven questions](creatures.md). My older table of families, with one body dressed differently in each land, is gone: it made them plain.

- **Shared:** the way of moving (hop, walk, rush, fly, dig) and its rules in code, and its timing where it fits.
- **Not shared:** outline, body, face, material, what it carries, and how it changes when hurt. Each creature has its own parts, drawn for it.
- **The test:** as black shapes side by side, no two may be taken for relatives of one body. Another colour, another hat or another material on the same shape is not a new creature.
- **The exception is a family that is meant to be seen as one,** the Gulps. All are drops of jelly, and what they have swallowed gives each its outline.
- **What it costs:** I had hoped that a second member of a family would take a third to a half of the first one's work. That saving is gone, except for the code of its movement.

### Eyes: who is dangerous

- **Mobs that attack** have eyes that catch the light and are seen in the dark, in pale yellow or white. How many and what shape is each creature's own. **Small harmless animals** have plain dark eyes and never shine. So in the dark you know what looks at you.
- The table of lands has two exceptions, and they are the point of those Mobs: the Snow Owl, seen by its shadow, and the Dripstone.
- **No Mob has white oval eyes in a dark mask.** That is the players' face. No evil brows, no grins, no lolling tongues.

### What holds for all of them

- **Gulps are not drops with a face.** No pointed top, no mouth, no smile: others have made that one famous. Two dark eyes swim about inside, never quite level, and what it swallowed sticks out at the top.
- **No angry brows.** They give every creature the same face. How it stands says that it is cross.
- **Nobody here has drowned, frozen or burned.** The dead are old and busy; no drawing shows how they died.
- **Undead here are polite, tired or busy,** not cruel: no blood, no grinning skulls. If a skull is seen, it is small and has a hat.
- **How large it may be drawn:** no more than 0.2 of a Block over its body on each side ([numbers of the Mobs](mob-numbers.md)). Horns, ears, tails and wings do not count, as arms and legs do not.
- **The Lodger,** a chest on many small legs with somebody shy inside, is teal like every chest, because it is a real one. No teeth, no tongue: a chest that bites belongs to other games.

### What to draw first

One creature to the end, before a second is begun: [the Hill Ram, as a test of painted creatures](../design-system/test-hill-ram.md). How they are made is decided after it ([painted or drawn](../design-system/painted.md)).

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
