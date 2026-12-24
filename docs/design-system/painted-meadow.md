# What the Long Meadow needs as paintings

By the Art Director, 2026-12-25, for [decision 69](../decisions.md). **A list and one recommendation. Nothing is ordered.** It counts only if the user wants the painted look and [the Hill Ram](test-hill-ram.md) passes its last two checks. How the land looks: [the first five lands](../sandbox/lands-look.md#1-the-long-meadow).

**The rule behind the list:** code decides the shape, painting gives the surface. We never ask for a finished piece of ground or a finished view, only for things that a script lays out. Then nothing has to fit without a seam but the two fillings.

## The 14 paintings

| | Painting | What is on it | What code does with it |
|---|---|---|---|
| **1** | **Master of the land** | One view: ground cut open, grass, flowers, an oak, hedge, hills, mill, clouds. The master of the Hill Ram goes along with the request | Nothing. It is the model for the other 13, and never in the game |
| **2** | Earth | One even area, 16 x 16 Blocks, no light from a side | Closes the seams; sinks it into the dark; darker, it is the back wall too |
| **3** | Field stone in moss | As earth | As earth |
| **4** | **Grass edge** | About 12 tufts: upright, hanging over, for slopes and for ends | Sets them along the edge, never two alike side by side; bends them in the wind |
| **5** | In the earth | Pebbles, roots, crumbs, an old boot | Strews them, each at a fixed place in the World |
| **6** | Flowers and high grass | White, pale blue, pale yellow; no red. Each stalk alone | Sets, bends |
| **7** | Hazel and bushes | About 4, stems apart from leaves | Sets, bends |
| **8** | Oak, wood | Trunk in pieces, stump, branches, the long bare one for the hook | Puts together trees of several heights |
| **9** | Oak, leaves | About 6 clumps | Hangs them on, lets them sway |
| **10** | Clouds | About 5 | Lays them out over the sky |
| **11** | Far hills | About 4 single hills, pale | Layer 1 behind |
| **12** | Middle hills | About 4 single hills with meadow | Layer 2 |
| **13** | Trees and hedges from afar | About 8 | Set on the hills and as layer 3 |
| **14** | The mill | House, sails apart | Turns the sails |

**14 paintings, up to 42 tries** at three each. The Hill Ram took 5 paintings. Cottages, furniture, Crumb's stall and the Belfry are not counted: they are Blocks and objects with lists of their own. Another land will need about as many again (a guess), because hardly a thing here grows anywhere else.

## What stays drawn as code

- **The shape of every Block** and its edge: digging, placing, slopes, cracks, the frame round the aimed Block. It changes with every Block that is dug, and must tell the exact truth about where one can stand.
- **The two lines of the edge,** dark outside, light inside. Players read the ground by them, and so painted grass may stand at most 0.3 of a Block over it.
- **What players build:** neat cut pieces that join in every direction. Perhaps with a painted filling later.
- **The sky's colour run,** stars, fireflies, rain, all light, day and night. One set of paintings serves both.
- **Players, warnings, weapons, the thread, hooks, signs and display,** as before.

## What can go wrong

- **It gets too loud.** Our painted test Meadow is lovely to look at, but blades and flowers cover all of it, and players would drown there. Hence: fine detail only at the edge, everything behind pale and a little soft, nothing painted in front of the players.
- **The earth may look soft.** At 1024 pixels for 16 Blocks it has 64 for a Block, a little more than our drawn ground (60), and creatures have 160.
- **The seams** of the two fillings are closed by a script that does not exist yet.
- **Graphics memory:** about 20 MB, estimated, not measured.
- **The comparison was not quite fair.** In the ram's contact sheet the drawn Meadow is without its soft shading, so its grass looks harder there than in [the real one](../sandbox/look/lands/four-lands.png). Part of the gap costs no painting at all.

## My recommendation

**Try three paintings first: 1, 2 and 4** (master, earth, grass edge). The Artist lays them into the same picture with ram and player, beside the drawn ground with its full shading and thinner, dark green lines on the grass. Then one look decides:

- **Painted is clearly better:** the other eleven, the far view first.
- **Hardly a difference:** ground stays code, and only the far view is painted (10 to 14, with the master from the trial).

This changes [my earlier advice](painted.md) that ground simply stays as it is. Seeing the ram beside it changed my mind: a rich creature on plain ground is the danger I named there.
