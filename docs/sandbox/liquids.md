# Liquids

Ticket [#34](https://github.com/edisonmalasan/project-lantern/issues/34), map #17. Written 2026-12-23 by the Level Designer. On paper: **nothing here is built or tried, and every number is a guess.** There are four liquids and no others: water, molten brass, wax and undo water. Oil is a material, and silt is a Block.

## 1. The four

| | **Water** | **Molten brass** | **Wax** | **Undo water** |
|---|---|---|---|---|
| Looks | Dark, clear at the edge | Glowing gold, **with a bright orange skin** (danger) | Cream, thick, matte | A perfect mirror, not one ripple |
| Flows | Fast, spreads far | Slow | Very slow, only a few Blocks | **Never.** It hangs where it is, even in mid-air |
| You | Wade and swim | Burns 15% of health a second and **tosses you up**. Never the last of it in one touch | Slow, low jump. **Breaks any fall** | Pass through it: for 3 s you jump higher and fall slowly ([numbers](world.md#hanging-rain-in-numbers)) |
| Mobs | Walkers swim badly; some live in it | Burns them | They stick | Those inside move at half speed |
| Blocks | Held by every full Block | The same: it melts nothing | The same | The same |
| Light | Dims with depth; yours keeps shining | Lights the cave around it | No light | Reflects, so lamps count further |
| Thread | Holds and swings under water, slower | Holds above; a swing that dips in burns | Sticks: a slow swing | Holds, and swings as in air |

Undo water **unmakes** a crafted thing only when you choose it and confirm. Falling in loses nothing. It cannot be multiplied.

### Where two meet

| | Water | Brass | Wax |
|---|---|---|---|
| **Brass** | A hiss and a **brass Block** | | |
| **Wax** | A soft **wax Block** (loose) | **Candied brass** (step 6): a Hard Block, gold-brown, clear like toffee, with a little light | |
| **Undo water** (step 8a) | **Backwards Glass**, a Firm Block at its face, at most 4 for each Spot of undo water | The same | The same |

A Block made this way **gives no metal**, so it cannot be farmed for bars. As a Block it has uses: 10 candied brass make 4 oven tiles, 6 backwards glass a standing mirror ([where liquids meet](filling-gaps.md#where-liquids-meet-row-48-step-6-undo-water-step-8a)). Undo water is not used up by it. The Hush spreads into water and makes it slow; the Crumble leaves it alone.

## 2. Air, swimming and drowning

A Lantern Spirit is a flame in glass, so **what runs out is air in the lamp.**

- **Wading:** one Block deep or less. A splash, nothing else.
- **Swimming:** deeper. Jump is a stroke, as often as you like. Run is slower. One dash, given back at the surface or a hook.
- **Air:** eight bubbles appear round you when your head goes under, about 24 seconds. Your flame flutters and a sound rises at the last two.
- **Out of air:** 5% of health a second. Surfacing fills the lamp in one second.
- **Skim** carries a dash across the top of water and wax, never brass.
- **Friends:** tether a drowning friend while your own head is out, and **air runs down the thread.**

**No surprises.** A Block with liquid behind it drips on its face before you break it (brass glows through). Water that bursts in pushes you; it does not trap you. Holding Heal to reach your lamp works under water.

## 3. Carrying, pumping and building

| Thing | What it does |
|---|---|
| **Bucket** | Scoops and pours one full Block |
| **Never-empty bucket** | Water early and rare; wax and brass late; undo water only after The Keeper ([gear and growing](gear-and-growing.md), section 6) |
| **Pipe and pump** | A pump takes a Block a second from its intake and puts it at the pipe's end. A wire switches it. Nothing is simulated inside the pipe |

**Friends will build:** a water shaft to swim up into the Base; a wax pool under a tall swing tower; a fishing pond (30 Blocks of water or more); a casting line, pouring water on brass, to make bridges.

**In a fight:** water puts out a burn and slows a rushing Mob; brass poured from a hanging bucket burns a crowd; wax holds a Mob still for a friend; a bucket of undo water hung in the air is a higher jump where you want one. **No liquid hurts a boss,** and a boss's place empties of poured brass when the fight starts.

## 4. Cost online: a proposal for the Lead Programmer (#21)

- Each cell holds a **kind and a level from 0 to 8**, about one byte beside its Block.
- It falls, then levels sideways. **No pressure:** it never climbs back up a U-bend.
- **Settle and sleep.** A still cell costs nothing until a neighbour changes. A lone 1/8 film dries up.
- **Only the Host flows it,** 10 steps a second for water, fewer for brass and wax.
- **At most 500 cells awake a step,** and only near a player. The rest wait their turn, so a huge flood is slow, not broken.
- Undo water is a Block that does not block: it never flows, so it is cheap.

| Same on every screen | May differ |
|---|---|
| Which cells hold what, and how full. Half full or more counts as "in it" | Waves, splashes, bubbles, the smooth surface between steps |

Changed cells travel in batches with Block changes. Each PC moves its own player against its own copy. Who counts air and burns is the Lead's choice.

**Draining at the Turning Point: do not flow it.** Sea water carries a mark from the day the World is made. The Host sends one new sea level; every PC removes marked water above it and draws it sinking over 30 seconds. Poured and pumped water loses the mark and stays. A High Tide can use the same trick upwards and down again.

## 5. What comes when

| When | What |
|---|---|
| First playable step | No liquids |
| **Smallest version** (Cisterns) | Water only: filled tanks, flowing when dug into, wading, swimming, air, drips as warning, Skim |
| Next | Buckets, pumps, pipes, the air thread |
| Later | Molten brass, wax, undo water (step 8; until then the Hanging Rain is only a place where you jump higher and fall slowly), never-empty buckets, the draining |

**Try first, two players, slow connection:** dig into the floor of a full tank and watch both screens; swim and swing under water; hand air down the thread.
