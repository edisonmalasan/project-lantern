# Game Project

The language of a 2D action and crafting game that can be played alone or with invited friends.

## Language

**Host**:
The player whose own running game also acts as the server for invited friends.
_Avoid_: Server owner, admin

**Guest**:
A player who joins a **Host**'s game by invitation.
_Avoid_: Client, visitor

**World**:
One saved playthrough owned by a **Host**, including its **Base** and which bosses have been defeated. The map layout is the same in every World.
_Avoid_: Server, map, save

**Base**:
The shared home in a **World**, made of rooms built by the players.
_Avoid_: Town, house

**District**:
A part of the city with its own look, sound and one rule of its own for moving or using the **Tether**. An area holds up to two.
_Avoid_: Biome, zone, level

**Tether**:
A thread of light from a player to a friend, a glowing hook or certain enemies, used to swing, pull or rescue.
_Avoid_: Silk, rope, web

**Ghost**:
A fallen player who can still help the group and can be revived.
_Avoid_: Spectator, dead player

**Lantern Spirit**:
The kind of being every player character is: a small spirit that carries light.
_Avoid_: Hero, bug, avatar

**Light**:
What a **Lantern Spirit** gains by hitting enemies and spends to heal, or passes to a friend through the **Tether**.
_Avoid_: Mana, energy, silk

**Boss Part**:
A breakable piece of a boss that gives its own crafting material.
_Avoid_: Loot, drop

**Outfit**:
A whole suit that a **Lantern Spirit** wears, with one rule of its own and no armour points. Only one is worn at a time.
_Avoid_: Armour, skin, costume

**Resident**:
A character rescued by the players who lives in the **Base** and gives **Quests**.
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
