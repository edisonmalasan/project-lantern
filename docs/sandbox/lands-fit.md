# Do the lands fit, and the Long Meadow

Written 2026-12-25 by the Level Designer (AI) for [the lands](lands.md). **Paper only; every size is a guess** until a World has been made and walked. A screen is 25 × 14 Blocks; 200 columns are about eight screens, some 20 seconds of walking.

## 1. The answer: keep the three World sizes

**Narrower lands, not a wider World and not fewer lands.** With the widths below, everything of a Small World fits 2000 columns. It costs nothing in memory or saving. The Game Designer's 2,150 counted generous lands and counted the mixing strips on top; a strip is part of the two lands it joins (8 columns of each).

One change in height: **the ground of a Small World moves down from row 450 to 420,** so that the Black Above gets 60 rows. At 450 it had 40, and All About Me's room alone is 52 high.

### Width of a Small World

"Least" is where the land stops feeling like a place or cannot hold its boss. Mini bosses get no frame; each needs open ground of about 40 columns inside its land, which every width below has.

| Land, west to east | Least | **Recommended** | What sets the least |
|---|---|---|---|
| Edge | 2 | 2 | |
| Shore | 150 | **150** | The One That Got Away: open sea 140 × 50 |
| Locked Library | 100 | **120** | Museum hall and front steps, one above the other, about 50 wide each, and a way past |
| Bad Orchard or Throat | 180 | **190** | The apple hall or the living cave, about 44 × 30, and ground to spread |
| Whitewood | 200 | **220** | Slow Winter walks and needs no room; ice halls below |
| **Long Meadow** | 400 | **426** | Start, Belfry, crooked house, stall, mill, the pond (60), the dark wood (70), House Oak, cottages |
| Singing Dunes | 200 | **240** | Tomb, Shared Water, Stop Press's open sand |
| Big Green | 220 | **300** | Toad Court (about 90), Honeypot Nest and Late Bloomer's hall below |
| One land of our own | 180 | **220** | Its boss, taken as 54 × 30 (no sheet gives a size) |
| Shore | 100 | **130** | Lost Property's night; no open sea needed |
| Edge | 2 | 2 | |
| **Sum** | 1,734 | **2,000** | |

The seed may mirror the whole line. **The start is in the Meadow,** not at column 1000: with the order above it lies near column 900. All places of the Meadow are counted from the start, as in [the 800 × 240 World](first-world-maker.md#11-the-larger-world-of-step-2-800--240).

### Medium and Large

| Land | Small | Medium, 3500 | Large, 5000 |
|---|---|---|---|
| Edges | 4 | 4 | 4 |
| Two Shores | 280 | 360 | 440 |
| Locked Library | 120 | 180 | 240 |
| Evil | 190 | 290 | 380 |
| Whitewood | 220 | 340 | 450 |
| Long Meadow | 426 | 660 | 800 |
| Singing Dunes | 240 | 360 | 480 |
| Big Green | 300 | 456 | 600 |
| Our own, 250 or 268 each above Small | 220 (one) | 850 (three: 283 each) | 1,606 (six: 268 each) |
| **Sum** | **2,000** | **3,500** | **5,000** |

Medium has its three lands of our own and Large all six, each at least as wide as Small's one. Order for those: one or two between Big Green and the eastern Shore, then one between Library and evil, then between the evil and the Whitewood. **Never beside the Meadow:** nothing on the way to the ending may lie behind them except a Shore or the Library.

### Depth

| Band, rows | Small, 600 | Medium, 900 | Large, 1200 |
|---|---|---|---|
| Black Above | 540–599 | 810–899 | 1080–1199 |
| High Islands | 475–539 | 712–809 | 950–1079 |
| Open sky (from ground + 48) | 468–474 | 708–711 | 948–949 |
| **Ground** | **420** | **660** | **900** |
| Each land's own underground (burrows, ice halls, tombs, green caves) | 300–419 | 470–659 | 640–899 |
| Sunk City, under the Meadow only | 270–410 | 420–650 | 580–890 |
| Caverns, with Lampcap caves, the small lands, the Other Two, Wrong Number | 70–299 | 105–469 | 140–639 |
| Low Fires | 0–69 | 0–104 | 0–139 |

- **In the sky:** the four towers stand in the High Islands band, the Great Clock and All About Me's room side by side in the Black Above, Crosswind among the islands.
- **The Long Herd** has the whole length of the Low Fires; the Cinder Grove takes about 100 columns at each end of it.
- **The Meadow's boss rooms** are all on top; Nobody Home's is its own house.

### Which lies next to which, and why that order

`Shore · Library · Evil · Whitewood · MEADOW · Dunes · Big Green · our own · Shore`

1. **The Meadow,** with the Sunk City straight down: Gulp, Nobody Home, Old Hush. Stage 1 and 2.
2. **Its two neighbours, Whitewood and Dunes,** open ground that a first pick can deal with. A look to either side shows where you have not been.
3. **One step further:** the evil behind the snow (its boss is next on the way), the Big Green behind the sand (Late Bloomer and the Toad Court, much later).
4. **At the ends:** the Library by one sea, a long way from the start, because it is wanted only after the evil; our own land by the other, because nothing on the main road needs it.

Danger rises with the walk outwards. Nothing forces it: a brave player may walk into the evil in the first hour, as in Terraria.

### What it costs

| | Small | Medium | Large |
|---|---|---|---|
| Blocks | 1.2 million | 3.15 million | 6 million |
| In memory, about 8 bytes each with paint (guess) | 10 MB | 25 MB | 48 MB |

The other answers would cost: 2200 columns, a tenth more memory, save and making time for Small; 660 rows instead of moving the ground, another tenth. **The memory is not the doubt; the World maker's walker and its checks are,** on a Large World above all. No number is needed from the Lead Programmer for this answer; a measured making time is needed before Medium or Large is promised.

## 2. Low Fires, High Islands, Black Above

The guesses of [the lands table](lands-table.md) against these places. **Weather, small animals and chest looks fit as they are.** What needs care:

| Guess | Verdict |
|---|---|
| **Low Fires:** cinderwort grows wild | Fits if the maker lays patches of ashy soil; black rock grows nothing |
| Slag Pike in molten rock | Fits from the version with molten rock. A World of step 3 must already hold the **dry basins** for it, as it holds tanks ([decision 60](../decisions.md)) |
| Rain turns to steam, you see 12 | Fits: the screen is 25 wide, so 12 is about your own half |
| Its finds | [Decision 64](../decisions.md) lays them "in step 8"; the lands bring the Low Fires in step 6. **They should be laid with the land, in step 6** (Producer) |
| **High Islands:** Cloud Trout in ponds, gale poppy | Each island that has them needs soil and a **watertight bowl** in it; a check like C33. About 8 islands in a Small World, 3 with a pond |
| Folding Wings in the first nest | Fits. A builder can reach it early; I would let them |
| It rains below you | Fits: the islands start 55 rows above the ground |
| **Black Above:** no water, no herb, falling lights every time | Fits. The falling lights must not break the Great Clock's frame |

## 3. What is new in the ground itself

For the Lead Programmer. "Simplest" is what I would build first; each can also be left out, and the picture alone stays.

| Land | New | Simplest version |
|---|---|---|
| Big Green | Streams rise by 2 in rain | The maker lists each stream with two water heights; the Host switches them. Needs water (step 4). Until then: picture only |
| Loose Fen | Drifting rafts | A raft is a moving platform on a straight line between two posts, to and fro. Your thread turns it round. No free floating, no physics |
| Lost Coat | Hills that go tight | Two shapes of a marked rectangle, both made by the maker; the Host swaps the Blocks and throws up whoever stands there. Not while a player's Block is inside |
| Leaf Deep | Run on the leaves, sink when you stand | One Block kind that is not solid; above running speed it holds your feet. Movement only |
| Lightning Fields | Two stones that throw and hold | A charge on the player from the last stone touched. First: the same kind is a jump pad, the other slows your fall. Walking on ceilings later or never |
| Loud Range | The ground keeps the beat | Drum skin is a jump pad that works on the World clock's beat; a string is a launcher |
| Picnic | Each food behaves | One number for each Block kind: sponge bounces, butter is ice, jam slows. Food "carried off": a thing on the ground goes after a while |
| Low Fires | Molten ground, hot air | Molten rock waits for liquids; hot air is a marked column that pushes up |
| High Islands, Black Above | Gusts; low weight | A push, and a smaller pull downwards, by the player's row. No Blocks |
| Bad Orchard | Soft ground gives way | The falling Block that sand needs anyway, after 1 s under feet |
| Throat | The ground twitches | A small shove when you run; picture mostly |
| Hurry | Everything bounces | Jump pad, and the faster speed already designed |
| Sunk City | Ledges move with the clock | The moving platform of the raft |

So **four things carry nearly all of it:** a falling Block, a jump pad, a moving platform, and a push by place. Only the leaves, the charge and the folding hills are their own.

## 4. The Long Meadow, built first

For the 800 × 240 World: columns 208 to 591, start 400, ground rows 186 to 196. The columns are for the Belfry to the right; to the left, a place at `x`, `w` wide, stands at `800 − x − w`.

### Ground forms

| Form | Shape | What you do there |
|---|---|---|
| Flat green | level, high grass, one oak | learn to move; Gulps |
| Rolling hill | up 4 to 8 over 30 columns, steps of 1 | see far; kites later |
| Oak grove | 3 to 5 oaks 8 to 12 high, 6 to 9 apart | **the first thread swings,** crown to crown |
| Stream hollow | down 3, stepping stones; the water is a picture until step 4 | jumps; frogs in rain |
| Bank with a burrow | a face 3 high with a ledge, a hole under it | the way underground |
| Fallen trunk | a ditch 4 deep, a trunk across | two roads: over, or through the ditch with its pot |
| Cottages | houses on the flat, gardens | beds, pots, shelter |

No step between two columns is over 2, but at a bank, which has its ledge.

### The stretches

The Meadow is cut into stretches of about a screen. **The places stand where the table says.** The seed draws the form of the ground in the stretches marked "drawn", the heights and the trees everywhere else, and no form lies twice side by side.

| Columns | Stretch | What makes it its own | Seen from there |
|---|---|---|---|
| 208–235 | drawn: flat green or hill, turning into the next land | first trees of snow or sand | the other land |
| 236–295 | The village green and Gulp's pond | below | the mill |
| 296–343 | **the stall's plot** (311–340) and the way down at 298–301 | a wide bare field, a stile | the pond behind you |
| 344–393 | drawn (344–359), then **the near way down** (360–385): a bank with the hole in it | a glowbud at the lip, a pot below | the start lamp |
| 394–419 | Start | the lamp, two oaks, open sky | **the Belfry and the mill at once** |
| 420–463 | **the crooked house** (440–459) on a lane | a fence, an overgrown garden | its one lit window |
| 464–485 | drawn; at first try an oak grove | the first swings, a nest with a pot | the Belfry, large |
| 486–525 | the Belfry | city stone breaking out of the grass around it | the way down |
| 526–555 | **the mill hill,** up to row 196, the way down at 528–531 | the mill, its sails as moving hooks later | the whole Meadow |
| 556–591 | **the dark wood** and the dead tree (step 3 wakes it), its ground drawn | trunks close together, little daylight | eyes, at night |

**One stretch differs from the next** by four things, and each stretch must have at least three: its form, its tallest thing, one small animal or plant that is only there, and something to find (a pot, a chest, a burrow, a nest). So there is always the next thing to walk to.

### Great-Uncle Gulp's pond

- **Where:** columns 236 to 295, the village green, on the far side of the start from the Belfry: about 100 columns, ten seconds' walk, so a new player finds it in the first evening without stumbling into it in the first minute.
- **The pond:** in the middle, a basin 16 wide and 3 deep with gentle sides; **the boss is the water** (14 wide, 9 high when it stands up), so no water rules are needed. Until then it is drawn as a picture in the basin, and you wade through it.
- **The fight:** 60 columns of level ground, no tree in it, sky open. Three cottages at each end as walls to jump onto. Nothing of the maker's lies on the green that the fight could bury.
- **Waking him:** three different things thrown in on one day ([his sheet](creatures-meadow.md#boss-great-uncle-gulp)).

### Under the Meadow

Rows 177 to 185 are the Meadow's own: **burrows** 3 high that wind between three or four **dens** (8 × 5, one with a chest), entered at the banks. From row 176 down the Sunk City begins, and the three ways down break through into it: the change from brown earth to brass is the first great surprise.

### What the maker needs for it

- Stretches as a list in the recipe: fixed ones with columns, drawn ones from a bag of forms.
- Forms as small rules on the surface line; trunk bridge, bank and basin as little stamps. Burrows as tunnels with round turns.
- The mill, the pond basin, the dead tree: three handmade stamps. The dead tree's place is kept from step 2 on.
- From [the counting](lands.md#which-land-a-place-is): meadow soil is 4 in 5 of the ground, stone only in patches; a saved number for the lowest dry ground; and the check of 400.
- This changes [my section 11](first-world-maker.md#11-the-larger-world-of-step-2-800--240): 8 to 10 cottages instead of 10 to 14 houses, and the entrances of slot columns 5 and 10 at 298 and 528.

## What I doubt

- The widths hold paper rooms. No land has been walked; 120 columns for the Library may feel like one building and no land.
- No sheet gives sizes for most of the new bosses' rooms. I took 44 to 60 wide.
- Moving the ground to 420 changes every row in [places-two](places-two.md), which the lands make me write anew in any case.
- So much is fixed that only four stretches are drawn in the 800 World. Two seeds will look much alike there; a Small World's Meadow has room for more.

## For others

- **Producer:** the Low Fires' finds in step 6 or 8; my old places sheet is rewritten only when step 3 comes near, unless you want it now.
- **Lead Programmer:** section 3; time the maker on 2000 × 600 early.
- **Game Designer:** room sizes of your new bosses; a second pond or none when Gulp is beaten.
