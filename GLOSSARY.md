# Game Project

The language of a 2D sandbox game of digging, building and fighting that can be played alone or with invited friends.

## Language

**Host**:
The player whose own running game also acts as the server for invited friends.
_Avoid_: Server owner, admin

**Guest**:
A player who joins a **Host**'s game by invitation.
_Avoid_: Client, visitor

**World**:
One saved playthrough owned by a **Host**: its **Blocks**, its **Base** and how far it has changed. The computer makes each one new.
_Avoid_: Server, map, save

**Visit**:
The time from when a character enters a **World** until they leave it or the connection breaks. Playing in one's own **World** is one too.
_Avoid_: Session

**Layer**:
One of the bands that divide a **World** by depth, from the sky to the bottom.
_Avoid_: Level, floor

**Land**:
A part of a **World** with its own look, sound, **Mobs**, finds and rule for moving or using the **Tether**. Small lands lie inside large ones.
_Avoid_: Biome (the word of older sheets), district, zone, area

**Block**:
The smallest piece of a **World** that can be dug out or placed.
_Avoid_: Tile, cell, cube

**Spot**:
One place in a **World** where a **Block** can be, counted from the bottom left corner.
_Avoid_: Cell, position, coordinate

**Chunk**:
A square of 32 by 32 **Spots**: the piece in which a **World** is sent, saved and shown. Players never see the word.
_Avoid_: Piece, sector, region

**Frame**:
The shell of a handmade place, such as a boss's. Nobody can dig it. The **World** ends in it on every side.
_Avoid_: Bedrock, border

**Firm Block**:
A **Block** strong enough for the **Tether** to hold, such as stone, timber or brass.
_Avoid_: Sound block, solid block

**Turning Point**:
The one moment, halfway through, when beating a certain boss makes a **World** harder and richer for good.
_Avoid_: Hardmode, second half

**Hush**:
Ground where the order to hold has leaked out, so that everything slows and stops. A **World** starts with either this or the **Crumble**.
_Avoid_: Corruption, evil

**Crumble**:
Ground where the order to hold has worn out, so that **Firm Blocks** give way. A **World** starts with either this or the **Hush**.
_Avoid_: Verdigris, rust, corruption

**Hurry**:
Ground where held-back time bursts out, so that everything runs too fast. It appears at the **Turning Point**.
_Avoid_: Overwind, rush

**Bright**:
The longer part of a **World**'s day, when lamps burn high and **Mobs** are gentler.
_Avoid_: Lit, daytime

**Dim**:
The shorter part of a **World**'s day, when lamps burn low and other **Mobs** come out.
_Avoid_: Guttering, night

**Great Lamp**:
A large lamp that players can travel to from any other one they have lit.
_Avoid_: Pylon, teleporter, waypoint

**Long Thread**:
A thread thrown from a lit lamp that carries a player across the **World** to a friend who agrees.
_Avoid_: Teleport, recall, warp

**Base**:
Any place in a **World** where the players have built rooms to live in. A World can have several.
_Avoid_: Town, house

**Tether**:
A thread of light from a player to a friend, a hook, a **Firm Block** or certain other targets.
_Avoid_: Silk, rope, web

**Ghost**:
A fallen player who can still help the group and can be revived.
_Avoid_: Spectator, dead player

**Bundle**:
The materials a fallen player leaves behind and can fetch again.
_Avoid_: Corpse, grave, loot bag

**One Wick**:
A character with a single life: when nobody gets them up, their story ends.
_Avoid_: Hardcore, permadeath

**Steady Hand**:
A switch a player sets for themselves alone, which halves what hits cost them.
_Avoid_: Easy mode, assist mode

**Lantern Spirit**:
The kind of being every player character is: a small spirit that carries light.
_Avoid_: Hero, bug, avatar

**Light**:
What a **Lantern Spirit** gains by hitting **Mobs** and bosses, and spends to heal or to use some weapons.
_Avoid_: Mana, energy, silk

**Boss Part**:
A breakable piece of a boss that gives its own crafting material.
_Avoid_: Loot, drop

**Mob**:
A creature that lives in a **World** and can fight the players, but is not a boss.
_Avoid_: Enemy, monster

**Class**:
A way of fighting that comes from the gear a player holds and wears, not from a choice made once: Steel (close), Shot (far), Spark (with **Light**) or Flock (with **Helpers**).
_Avoid_: Role, job

**Helper**:
A small companion that fights for the player who called it.
_Avoid_: Minion, summon, pet

**Stage**:
One of the eight steps of a **World**'s progress. It sets how strong **Mobs**, metals and gear are.
_Avoid_: Tier, level, phase

**Rarity**:
One of six fixed steps that say how special an item is, never how strong: Quiet, Ticking, Chiming, Striking, Midnight, Past Midnight.
_Avoid_: Tier, quality, level

**Tuning**:
A small random change that one copy of an item carries.
_Avoid_: Modifier, prefix, reforge, enchantment

**Armour**:
Worn pieces that lower the damage a player takes, with a bonus for a full set.
_Avoid_: Outfit, suit

**Accessory**:
A worn item that is not **Armour** and adds one rule of its own.
_Avoid_: Charm, trinket

**Outfit**:
What a **Lantern Spirit** is seen wearing. It changes the look and nothing else.
_Avoid_: Armour, skin, costume, vanity

**Keeper**:
The one who stopped the great clock and holds it still. The last main boss, and no villain.
_Avoid_: Villain, final boss

**Resident**:
A rescued clock figure who lives in a room of a **Base** and offers a service, such as a shop or **Quests**.
_Avoid_: NPC, villager

**Quest**:
A task given by a **Resident** whose progress belongs to the **World** and whose reward goes to every player present.
_Avoid_: Mission, job

**First**:
Something a player did for the first time, kept in their notebook with a small reward.
_Avoid_: Achievement, trophy

**Live Copy**:
The one copy of a **World** that can currently be played and progressed, when the **Host** has shared it with chosen friends.
_Avoid_: Main save, backup

**Seasonal Event**:
A themed set of content tied to a time of the real year, but to no real holiday. It starts by date or when a **Host** switches it on.
_Avoid_: Event (on its own), festival

**World Event**:
A passing danger or wonder that changes the rules of a **World** for a short time, such as an attack on a **Base**. It has nothing to do with the real date.
_Avoid_: Event (on its own), invasion
