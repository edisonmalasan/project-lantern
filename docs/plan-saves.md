# Plan: saving

Status: **draft, not approved.** A plan on paper. Nothing here is built until friends have played the first test. Words in capitals are defined in [GLOSSARY.md](../GLOSSARY.md). The rules come from [design.md](design.md) and [ADR 0001](adr/0001-players-own-their-movement.md).

**In short:** two kinds of small, readable file. Each PC writes only its own. A new file is written beside the old one, then swapped in. The fight itself is never saved, so the plan holds if the fight changes.

## 1. What is saved, and where

| File | Holds | Written by |
|---|---|---|
| **Character file** (one per character) | Name, character id, movement abilities, weapons and their upgrades, health and Light upgrades, recipes, materials | Only the PC of the player who owns it |
| **World file** (one per World) | World id and name, owner, Base rooms (and who built each), defeated bosses, opened shortcuts, one-time finds and which characters have taken each, Residents, Quest progress, lit checkpoints, the current checkpoint, chosen friends and history (section 6), the owner's abilities (decision 7) | Only the PC that is Host at that moment |

A **Guest's character file stays on the Guest's PC**; the Host is told only what it needs to run the game (section 4). Residents and Quests are added to the World file when they exist, not before.

**Format:** JSON (plain text you can open in Notepad), read and written with `JsonUtility`, which is built into Unity. No database and no new package. It cannot store lookup tables, so materials are a simple list:

```json
{ "version": 1, "id": "7f3a…", "name": "Wick",
  "abilities": [], "upgrades": ["lunge"],
  "materials": [ { "id": "scrap", "count": 6 } ], "recipes": ["spring-edge"] }
```

Files store fixed short names (`"bell"`, `"lunge"`; these are examples) and counts. Never Unity objects, positions inside a fight, or a boss's health. The numbers behind those names stay in settings assets, like `CombatSettings.asset`, so tuning never changes a file.

**Where:** Unity's folder for user files, in a folder per Steam account, as [Valve advises](https://partner.steamgames.com/doc/features/cloud). Without Steam, use the last account seen, or `local`.

```
C:\Users\<name>\AppData\LocalLow\<company>\<game>\saves\<Steam ID or local>\
    characters\<character id>.json
    worlds\<world id>\world.json
```

- `<company>` and `<game>` come from Unity's project settings (today `DefaultCompany` and `Project Lantern`). Changing them moves the folder. See decision 1.
- Tests and the Editor use their own folders, so they never touch real progress.
- Two copies on one PC (for testing) need separate folders: a development option `-lantern-saves <folder>`. A file already open in one copy cannot be opened by another.

## 2. When it saves, and how nothing gets corrupted

| Moment | World file (Host) | Character file (each PC) |
|---|---|---|
| A boss is beaten | Yes | Yes, its materials |
| A shortcut is opened or a one-time find taken | Yes | Yes, if it gave something |
| A Boss Part or other material is gained | | Yes (after the fight, if in one) |
| Crafting, upgrading, changing weapon | | Yes |
| A checkpoint is rested at | Yes | Yes |
| Base room built or changed | Yes | Yes, if materials were spent |
| Resident rescued, Quest progress or reward | Yes | Yes, the reward |
| Death alone (materials lost) | | Yes, at once, so quitting cannot undo it |
| Leaving or closing the game | Yes | Yes |

Nothing is written in the middle of a fight: what you gain there is written when it ends, won or lost. After a crash you lose at most where you were standing and the fight you were in.

When a boss is beaten, the Host sends out materials and saves its own **before** the World records the defeat. If the power goes in between, players get the fight again, not an empty reward.

**Writing a file safely** (the same code for both kinds):

1. Write the whole new file as `world.json.new`.
2. Force it onto the disk (`FileStream.Flush(true)`), then read it back to check it.
3. Swap it in with `File.Replace`, which keeps the previous one as `world.json.bak` (the very first time, just rename it).

**Loading:** try `world.json`, then `.new`, then `.bak`, then older spare copies, and use the first that reads fully. A cut-off file does not. Tell the player when a spare was used, and keep the broken file aside.

**Spare copies:** the previous version, plus the file as it was at the start of each of the last three sessions (in case a bug writes a valid but wrong file). If writing fails (disk full), say so on screen, keep the old file and try again at the next moment above.

## 3. Versions and old files

Every file starts with `"version": 1`. Characters and Worlds are numbered separately.

| The file's version is | The game does |
|---|---|
| The same as the game's | Loads it |
| Older | Keeps a copy (`world.v1.bak`), then runs one small step per version: 1 to 2, 2 to 3 |
| Newer | Refuses, writes nothing, and says to update the game |

- Never delete an old step. Keep one sample file of each version in the tests.
- Prefer only adding fields. If one must be renamed or removed, keep a copy of the old C# class for that step to read.
- A name the game no longer knows (a removed recipe) stays in the file and is ignored.

## 4. Joining

This fits the existing `RoomDoor`, which already has a Guest say hello and the Host welcome them. The Host's own player goes through the same steps, so playing alone and online share one path.

| Step | Sent | Contents |
|---|---|---|
| Guest to Host | Hello | Game version, character id and name, abilities, upgrades |
| Host to Guest | Welcome | World id and name, defeated bosses, Base, Residents, Quests, checkpoints, the abilities being lent |
| Either way, later | Changes | A new upgrade or ability, a boss beaten, a reward |

It is a few kilobytes. A different game version is refused with a clear message. A Guest does not save the World, except a chosen friend (section 6). An accepted invitation joins at once, so the game uses the last character played (or makes one).

**Borrowing and lowering.** Both are worked out while playing and never written to the Guest's file.

- **Abilities in a World = your own + the Host's.** A Guest who is behind borrows; one who is ahead keeps theirs.
- **Power:** each World has a cap that rises with the bosses it has beaten (a small table in a settings asset). Damage, health and Light use the lower of your own value and the cap. Changes to how a weapon *plays* are kept.

The Host works out each player's numbers and puts them on their Lantern Spirit. Today health and blade damage come from one shared settings asset, so this needs changing. The cap can wait until there is a second area. Movement abilities are applied on the owner's PC (ADR 0001).

Materials and recipes gained as a Guest are the Guest's to keep. The World's progress stays with the World.

## 5. Checkpoints

| Situation | Where you go |
|---|---|
| Opening a World | Its current checkpoint |
| Joining as a Guest | The same checkpoint |
| Death alone | Straight back to it; some materials are left behind |
| Death with friends | You are a Ghost. Nobody moves |
| Everyone falls | All to it, together, and the boss resets |

A World has **one** current checkpoint for everyone, set by resting at a lamp (a button press, not walking past). Every lamp rested at stays lit, for the later teleport to a boss fight. This replaces today's "where you appeared" start place (`LanternGhost.StartPlace`).

## 6. The offline Host and the Live Copy

**The honest part:** with no online service of our own, the game **cannot guarantee** that only one copy of a World is played. It can make two copies unlikely, notice them, and never silently destroy one.

**The simplest version:**

1. The owner chooses friends. While one of them is in the game, the Host sends them each new World file.
2. If the owner is offline, a chosen friend picks that World and hosts it. The screen shows how old their copy is.
3. Each World file keeps a **history**: one line per session that changed something (random id, who hosted, date, number of changes).
4. When two copies meet in a game, compare histories. A copy is merely *behind* if the other holds all its lines with the same numbers (its last line may have a lower one); take the other. Otherwise they have **split**: the owner picks one and the other is kept as a spare. Nothing is merged, and characters keep everything from both.
5. Before opening a shared World, ask Steam whether a chosen friend is already hosting it, and offer to join instead ([GetFriendGamePlayed](https://partner.steamgames.com/doc/api/ISteamFriends#GetFriendGamePlayed) and [lobby data](https://partner.steamgames.com/doc/api/ISteamMatchmaking#RequestLobbyData)). This needs a test with real Steam.

| What can go wrong | Result |
|---|---|
| A friend played yesterday; the owner plays today without having met them | A split, caught when they next meet; one side is set aside |
| Two friends host it at once while Steam cannot see them | The same |
| A removed friend still has an old copy | They can play it, but the owner's game no longer accepts it |
| Somebody copies or edits files by hand | Not stopped (section 7) |

**Steam Cloud** backs up one player's files and moves them between that player's own PCs. It does **not** share a World between friends.

- [Auto-Cloud](https://partner.steamgames.com/doc/features/cloud) needs no code: in Steam's settings pages, point it at the `saves` folder, `*.json` only, so half-written and spare files stay local.
- Files upload after the game closes and download before it starts. After a crash or power cut the cloud may be behind.
- If the same file changed on two PCs (often after Offline Mode), Steam [asks the player which to keep](https://help.steampowered.com/en/faqs/view/68D2-35AB-09A9-7678), and the other is lost.
- It needs the game's own App ID (the $100 fee already in the design), not the shared test ID used now.

## 7. Cheating

**Accepted:** editing your own files, giving yourself materials, faking your position (ADR 0001), a Host editing their World. These are invited friends, and rivalry prizes are decorations.

**Still checked**, mostly so that a bug or a bad file cannot break someone else's game:

- The Host accepts only known names, levels in range, short text and short lists from a Guest.
- The World's power cap applies to whatever a Guest claims.
- Only the Host changes the World's progress.
- A World file is accepted only from the owner or a chosen friend, has a size limit, and is read as data only.
- Anything from another PC that becomes part of a file path must be a plain id (letters and digits). Otherwise it could write outside the save folder.

## 8. The first area

**Left out on purpose:** Live Copy sharing (decision 6), the power cap (nobody can be far ahead with one area), Residents, Quests, Seasonal Events, rivalry, extra weapons, saving anywhere or mid-fight, merging two copies, anti-cheat, and our own Steam Cloud code.

**Build steps.** These are the saving steps; the rooms and crafting they need come from the first area's own plan. Each has a test with a Host and a Guest (`HostGuestRig`), with separate folders.

| # | Build | The test proves |
|---|---|---|
| 1 | Safe write and load, the folders | A cut-off file, a leftover `.new` and a newer version are handled; Host and Guest write only their own folders |
| 2 | Character files; hello and welcome carry them and the game version | The Host sees the Guest's character; a different version is refused |
| 3 | World files and a screen to pick a World and character; a beaten boss is remembered | After reopening, the boss is still beaten, on both PCs |
| 4 | Checkpoints | Everyone returns to the lamp a Guest rested at; reopening starts there |
| 5 | Materials from Boss Parts; loss on death alone | A Guest's materials are in the Guest's file only |
| 6 | Crafting one ability; borrowing | A Guest uses the Host's ability; their file is unchanged |
| 7 | One Base room, one shortcut, one one-time find | A Guest uses each; all stay after reopening |
| 8 | Steam: folder per account, then Auto-Cloud | By hand, on two real PCs |

The version steps of section 3 are built the first time the format changes, with a sample version 1 file as the test. The current code allows 2 players (`GameSession.MaxPlayers`); nothing in these files assumes a number.

## 9. Decisions for you

| # | Question | Recommendation |
|---|---|---|
| 1 | What names go in the folder path? | Choose the company and public names before friends have progress worth keeping, or we add a one-time move of the folder. |
| 2 | One character, or several to pick from? | Three character slots and three World slots, so a new World can start with a fresh character. |
| 3 | Does a Guest who is ahead keep extra abilities and weapon moves? | Keep them and lower only the numbers. |
| 4 | Does the power cap (later) apply to the Host too? | Yes, one rule for everyone, so a strong character cannot flatten a new World. |
| 5 | How is a World shared, given "one Live Copy" cannot be guaranteed for free? | Send copies to chosen friends and catch splits, rather than lend-and-return, which fails if the owner forgets to lend before going offline. |
| 6 | When is sharing built? | After the first area, with the history line in the World file from version 1. |
| 7 | When a friend hosts for the owner, which abilities are lent? | Also those the owner last had there, so nobody is stuck behind a path they could pass before. |
| 8 | Who gets a boss's materials? | Every player present gets their own share, kept in their character file. |
| 9 | *(Also in the [first area](plan-first-area.md).)* Are materials left behind on death alone recoverable? | Yes, pick them up where you fell (the character file remembers the spot), which fits "nothing is lost forever". |
| 10 | *(Also in the first area.)* Can a beaten boss be fought again? | Yes, by choice, so friends can still earn its materials. |
