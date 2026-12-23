# Project Lantern: game design

Status: approved by the user on 2026-12-22. Changed on 2026-12-23 by the Producer, after the user left the decisions to them. Every change, and what it said before, is in [the decision log](decisions.md).

> **Being rewritten.** On 2026-12-23 the user decided that the game gets all the features of Terraria ([decision 15](decisions.md)). Until the new version is here, these parts of this page no longer hold: a handmade World that is always the same, terrain that cannot be dug, three weapon types, no armour points, no weapon that opens an area, small crafting, and the build order after step 1. Still true: Lantern Spirits, the look, the movement, the Tether, up to four friends with one as the Host, online from the first day, and nothing lost forever.

"Project Lantern" is an internal code name. The public name is still open: Lanternbound and Tetherlight are both [taken on Steam](research/concept-competitors-and-name.md). Terms in capitals are defined in [GLOSSARY.md](../GLOSSARY.md). Market evidence is in [the first research report](research/steam-player-hosted-sandbox.md) and [the competitor check](research/concept-competitors-and-name.md), which rates this concept as mixed.

## The game in one paragraph

A 2D action game in which small Lantern Spirits relight a drowned clockwork city, whose great clock was stopped one minute before midnight to hold back a wave. Fights are fast and precise. Players beat bosses and craft what they leave into weapons, outfits, and movement abilities that open new areas. It can be finished alone, or with up to three invited friends on the Host's own PC.

## Principles

1. **Combat and movement come first.** When crafting or building conflicts with them, combat and movement win.
2. **Multiplayer is optional for players, not for the code.** Online play is built in from the first test.
3. **Inspired by Silksong's quality of feel, not its content.** Characters, art, music, map and story are our own.
4. **Nothing is lost forever.** Players do not lose gear on death or miss Seasonal Event rewards for good.

## Play

| Area | Decision |
|---|---|
| World | Fully handmade, and the same layout in every World. Terrain cannot be dug. The city has **Districts**, each with its own look, sound and one rule for moving or the **Tether**. Beating a boss changes the city in the same way in every World, and only adds routes |
| Progression | Each main boss before the last gives the material for a new movement ability or a new weapon, always, by winning. Breaking its **Boss Part** gives the material for an outfit or an upgrade. Abilities and changes to the city open new areas; weapons never do |
| Weapons | Three types: fast blade, long spear, heavy hammer. Upgrades change how a weapon plays, not only its damage. Each type has its own Tether move |
| Outfits | One worn at a time, each with one rule and no armour points. At most one for each boss. If time is short, keep at least the first area's two. A Boss Part whose outfit is cut gives an upgrade instead |
| Materials | From enemies, Boss Parts, and plants or scrap found while exploring |
| Crafting | At the Base, with small upgrades at checkpoints. No hunger, item breakage or long grinding |
| Healing | Hitting enemies fills Light, and healing spends it |
| Tether | Attaches to friends, glowing hooks and some enemies. Every required path can be finished alone |
| Quests | Rescued Residents move into the Base. They give handmade story Quests and small repeatable ones |
| Replay value | Harder boss versions with new parts, different weapon builds, Seasonal Events. Harder versions open after the ending, and each changes one rule |

## Playing together

| Area | Decision |
|---|---|
| Group | Up to 4 players including the Host, by invitation. Each has their own screen and may explore separately |
| Team play | Launch-and-finish combos, passing Light through the Tether, Tether swings and rescues |
| Death with friends | The player becomes a Ghost until revived. If everyone falls, all return to the checkpoint and the boss resets |
| Death alone | Straight back to the checkpoint. Some materials drop, never gear |
| Bosses | Every boss is a different kind of body and movement. Up to two more are optional, if time allows, and woken by the players. Slightly more health per player, plus attacks that test teamwork. Nearby players are pulled in, and others can teleport from a checkpoint before the fight |
| Base | Each player can build a room that gives the group a bonus |
| Rivalry | Awards after bosses, races, and duels that both players accept. Prizes are decorations only |

### Who owns what

- **The player keeps** their character, gear and recipes when they leave.
- **The World keeps** the Base, defeated bosses, Residents and Quest progress.
- **A Guest who is behind** borrows the Host's movement abilities while in that World.
- **A Guest who is ahead** keeps their gear, with its power lowered to suit the World.
- **If the Host is offline**, chosen friends can continue the World. Only one Live Copy exists at a time.

## Seasonal Events

Each adds a themed version of an existing boss, recipes and decorations. They start by date, or whenever the Host switches them on, and work offline.

## Production

| Area | Decision |
|---|---|
| Engine | Unity, 2D |
| First platform | Windows on Steam, with controller and keyboard from the start |
| Developer | One person, full time, new to Unity, working with AI agents |
| Art style | Hand-drawn and elegant: dark silhouettes with glowing accents, lamp heads and clock parts. Characters are jointed cut-outs |
| Art and animation | The Artist and Animator thread draws and animates everything. The Art Director reviews |
| Spending | No bought assets. Steam's $100 fee is unavoidable. RAM is upgraded only if Unity struggles |
| Selling | About $15, a free demo, no paid items. Early Access only once the first area and online play are solid |

AI-made content that ships in the game has to be described in Steam's content survey.

## Build order

1. **First playable test:** one room, one boss, the Tether, two players online, placeholder art.
2. **First area:** real art, one weapon with upgrades, crafting, Base, checkpoints, saves.
3. **Balanced version:** three areas of up to two Districts each, 5 to 6 main bosses, up to 2 optional ones if time allows, three weapons, Residents and Quests, rivalry features, one Seasonal Event.
4. **Larger version:** only if Balanced does well.

**Gate after step 1:** three pairs of friends play. Continue if at least two pairs ask for another round without being prompted. Otherwise, fix the feel before adding anything.

## Main risks

- **Size.** Balanced was estimated at 1.5 to 2.5 years before all six co-op ideas and Quests were added. That is optimistic for a first Unity project. Bosses of different kinds and Districts add more work, so we cut in this order: Tall Goodnight, the Silt Streets, The Two Who Went Up, then extra outfits. The Balanced list is a ceiling, not a promise. When the first area is finished, we compare the time it took with the plan and cut the list before starting area 2.
- **The Tether online.** Two moving players joined by physics over a delayed connection is the hardest technical part. The first test exists to answer it.
- **Feel.** Agents can write and test code, but a person must judge whether it is fun.
- **Similarity to Silksong.** Players will compare them. The Tether, co-op and setting must stand out.
- **AI-made art.** Style may drift between images, and some players dislike it.
- **Hardware.** The development PC reports about 7 GB of usable memory, which is tight for Unity plus a second running game.

## Still to check

- A public name that is free to use.
- Which Unity networking library to use, and whether movement feels good over a slow connection.
