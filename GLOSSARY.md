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

**Layer**:
One of the bands that divide a **World** by depth, from the sky to the bottom.
_Avoid_: Level, floor

**Biome**:
A part of a **World** with its own look, sound, **Mobs**, finds and rule for moving or using the **Tether**.
_Avoid_: District, zone, area

**Block**:
The smallest piece of a **World** that can be dug out or placed.
_Avoid_: Tile, cell, cube

**Firm Block**:
A **Block** strong enough for the **Tether** to hold, such as stone, timber or brass.
_Avoid_: Sound block, solid block

**Turning Point**:
The one moment, halfway through, when beating a certain boss makes a **World** harder and richer for good.
_Avoid_: Hardmode, second half

**Base**:
Any place in a **World** where the players have built rooms to live in. A World can have several.
_Avoid_: Town, house

**Tether**:
A thread of light from a player to a friend, a hook, a **Firm Block** or certain other targets.
_Avoid_: Silk, rope, web

**Ghost**:
A fallen player who can still help the group and can be revived.
_Avoid_: Spectator, dead player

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
A way of fighting (close, far, with **Light** or with helpers) that comes from the gear a player wears, not from a choice made once.
_Avoid_: Role, job

**Rarity**:
One of a fixed row of steps that says how special an item is.
_Avoid_: Tier, quality, level

**Modifier**:
A small random change that one copy of an item carries.
_Avoid_: Prefix, reforge, enchantment

**Armour**:
Worn pieces that lower the damage a player takes, with a bonus for a full set.
_Avoid_: Outfit, suit

**Accessory**:
A worn item that is not **Armour** and adds one rule of its own.
_Avoid_: Charm, trinket

**Outfit**:
What a **Lantern Spirit** is seen wearing. It changes the look and nothing else.
_Avoid_: Armour, skin, costume, vanity

**Resident**:
A rescued character who lives in a room of a **Base** and offers a service, such as a shop or **Quests**.
_Avoid_: NPC, villager

**Quest**:
A task given by a **Resident** whose progress belongs to the **World** and whose reward goes to every player present.
_Avoid_: Mission, job

**Live Copy**:
The one copy of a **World** that can currently be played and progressed, when the **Host** has shared it with chosen friends.
_Avoid_: Main save, backup

**Seasonal Event**:
A themed set of content tied to a real-world holiday, such as Halloween or Christmas. It starts by date or when a **Host** switches it on.
_Avoid_: Event (on its own), festival

**World Event**:
A passing danger or wonder that changes the rules of a **World** for a short time, such as an attack on a **Base**. It has nothing to do with the real date.
_Avoid_: Event (on its own), invasion
