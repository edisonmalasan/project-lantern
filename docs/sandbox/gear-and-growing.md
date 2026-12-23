# Gear, and how you grow

Written 2026-12-24 by the Game Designer (AI) after [decision 33](../decisions.md) and [QA's strict check](coverage-user-list.md), sections 4 to 7. It adds to [the weapons sheet](weapons-and-rarity.md) and [the crafting sheet](crafting-and-home.md); where it differs, this one wins, and it says so. **Paper only: nothing here is built or played.** Names are working names, all numbers first guesses.

**How to read it.** "Step" is when we build it. "Stage" is how far the player is. A recipe "10 brass" means bars. Bosses and Events named here are in [more bosses and events](more-bosses-and-events.md).

**What steps 1 to 4 must know already** (foundations, nothing to see):

| Foundation | Step |
|---|---|
| Every roll goes through one function that takes Luck (section 1). Luck is 0 | 1 |
| A pick has a **power** and a **speed**, a Block has a **hardness**: numbers, not kinds of pick (section 2) | 1 |
| A thing in the bag can carry a **list of what was joined into it** (section 4) and a Tuning. Things that are the same in every way (kind, stage, Tuning, colour, list) share one place, up to 99 | 1 |
| Everything that changes you (gear, potion, dish, placed helper) is one kind of entry: *which number, how much, until when, from where* (section 5) | 3 |

## 1. Luck

### The number

**Luck is one whole number for each player, from −20 to +50.** Without anything it is 0. It is the sum of what is in the table below, then cut to those limits.

### The roll

Every chance in the game is written "`a` in `b`" (a Chiming thing is 1 in 25).

```
Roll(a, b, luck):
    if a >= b: yes                         (sure things stay sure, no number is drawn)
    r = a whole number from 0 to 100*b - 1
    yes, if r < a * (100 + luck)
```

So each point of Luck makes a chance one hundredth larger **than it was**: +50 turns 1 in 100 into 3 in 200.

**How many** (1 to 3 of a material, the coins in a pot): draw once. With Luck above 0, `Roll(luck, 100, 0)`: on yes draw again and keep the **higher**. With Luck below 0, the same with `−luck`, and keep the **lower**.

- **The Host rolls,** once for each player, with that player's Luck at that moment. For a Mob: when it is beaten. For a chest: when you first open it.
- **The end of bad luck stays:** at twice the odds a thing is certain, whatever your Luck is.

**Tests**

| Given | `r` below | Chance |
|---|---|---|
| 1 in 10, Luck 0 | 100 of 1,000 | 1 in 10 |
| 1 in 10, Luck 50 | 150 of 1,000 | 3 in 20 |
| 1 in 25, Luck −20 | 80 of 2,500 | 4 in 125 |
| 1 in 1, Luck −20 | not drawn | certain |
| 2 in 3, Luck 50 | 300 of 300 | certain |
| sources worth 95 | – | Luck is 50 |
| 49 misses in a row at 1 in 25, Luck −20 | – | the 50th is certain |

### What it touches, and what not

| Luck changes | Luck never changes |
|---|---|
| Special things and second materials from Mobs | Anything you need to go on: boss pieces, first wins, Quests |
| The special thing in a chest and in a drowned box | The special things you fish up, which stay as listed (their sheet), and how often a drowned box comes |
| Whether something you find already has a Tuning | Damage, Clean Hits, anything in a fight. We have no luck there |
| How many of a material or of coins | What a boss lets you choose |
| Golden small animals, the gardener's extra seed, the saved ingredient (section 9) | When World Events come, how a World is made |
| A trophy, half an hour, the find in a tree | Races, duels, golf |

### What gives it

| Source | Luck | How long | Step |
|---|---|---|---|
| **The right lamp:** a lit lamp of this Biome's own kind within 12 Blocks | +5 | while near | 5 |
| **Doorstep Sitter:** a small stone figure with a pipe, found under 1 felled tree in 60. Put it down facing you as you come home | +5, only one counts | within 40 Blocks | 5 |
| **A beetle on your sleeve:** stand still near a wind-up beetle for 3 seconds, and it climbs on | +10 | 8 minutes | 5 |
| **A celebration** in your Base, for all who were there | +10 | until the next Dim | 5 |
| **A kite in the air** | +5 (their sheet says +1; on this scale it is 5) | while it flies | 7 |
| **Coins in undo water,** see below | up to +20 | runs out slowly | 8 |
| **Luck potion,** three sizes | +10, +20, +30 | 5, 10, 15 minutes | 5 |
| ***Bent Farthing***, an Accessory (chests, 1 in 40) | +5 | worn | 5 |
| ***Glass Marble***, one of the seven upgrades (section 6) | +5 | for good | 8 |
| **Hurting a beetle, a sparrow or a golden animal** | −10 | 8 minutes | 5 |
| **An open umbrella in a room that counts** | −5 | while open | 5 |
| **Breaking a mirror** | −10 | 7 minutes (it was going to be years) | 5 |
| ***Soot Feather***, an Accessory: 8% more damage, and | −15 | worn | 5 |

**Coins in undo water:** throw coins in and they come back to nobody. `L` = +4 for 10 Mobs' worth, +8 for 50, +14 for 250, +20 for 1,000, by the prices of the furthest stage you have reached. It falls by 1 every minute. A new throw counts only if it is more than what is left.

All together would be 95, so nobody needs all. Time runs only while you play, and is saved with the character.

### Shown

**We say it openly.** On the Gear page beside Armour: *Luck +17*. Choose it, and it lists where each part comes from and how long it lasts. The notebook gives both odds: *"1 in 25. With your Luck today, 1 in 21."* (`100 × b ÷ (a × (100 + Luck))`, rounded.) A player who does not want to think about it switches the line off for themselves.

**This changes** the weapons sheet, section 10, "No hidden luck": there is Luck now, and it is not hidden.

