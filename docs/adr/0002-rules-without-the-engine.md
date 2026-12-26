# The rules of the game live in an assembly that knows nothing of Unity

What the World **is** and what may happen in it (which Block is where, what a pick may dig, what is saved, what a seed makes, what a recipe costs) is plain C# in `game/Assets/Lantern/Rules`. Its tests run in seconds with `python tools/rules.py`, without Unity. We need that now because the PC cannot run Unity safely (#15), and we want it afterwards because a full run in Unity takes 37 minutes.

## What belongs there

**Ask: could it be right or wrong with no screen, no clock and no second PC?** Then it is a rule.

| In `Lantern.Rules` | In `Lantern`, as before |
|---|---|
| The World's Blocks, packing them, and a save file's contents | Colliders, pictures, sound, the camera |
| Whether a dig, a placing, a move in the bag or a recipe is allowed, and what it changes | The key press, the swing, the message that carries it |
| Light as numbers, the World maker, the walker that checks a World | The light's picture, the loading screen |
| Which Chunks a Guest still needs, and what a refused dig puts back | FishNet, who is connected, where a player is |
| Tables: Block kinds, recipes, Rarity, drops | The settings a person tunes for feel, such as jump height |

Movement, the Tether's swing and the boss stay where they are. They stand on Unity's physics, and their feel is their rule.

## How a rule is written

- **It is told everything it needs.** Time, a random number and a player's place come in as values. It never looks at a clock, a file, or a static. One exception: `Folder` reads and writes the files of `Saves`. Everything else, `Saves` too, knows only `IDisk`, so that a test can cut the power at every step.
- **It returns what happened** instead of showing it. The game draws and sends the answer.
- **The Host and the Guest call the same rule.** The Guest to show a change at once, the Host to decide. So the two cannot disagree about what is allowed.
- No `UnityEngine`, no FishNet, C# 9, .NET Standard 2.1. Unity (`noEngineReferences`), `tools/check.py` and `tools/rules.py` each refuse anything else.
- **A number that is saved or sent never changes its meaning.** A test holds each one.

## The World's interface

A `World` is read and changed at a `Spot`. Outside it is Frame, which nobody can dig, so callers need not look at the edges. It is handled in `Chunk`s of 32 by 32: `Pack` and `Unpack` for sending and saving, and `VersionOf` for everybody who must work again after a change. There are no events: a reader who comes late, or looks less often, misses nothing.

`World` does not decide who may change it. That is a rule beside it (digging, #41). It does not know which Chunks have arrived at a Guest either (joining late, #39).

A `Block` is changed only through what can happen to it: `Dug`, `Placed`, `Turned` (by an evil) and `Switched` (by a machine). Each keeps what it does not name, so nobody forgets by accident that a player built it.

A packed Chunk has eight bytes for each Spot in version 2. Kind and wall take two each. Shape, marks, Block paint and wall paint take one each. Version 1 has only the first six and opens without paint. Four of the eight mark bits are free, and a new one needs no new format, only the next number in `Saves.KnownKinds` (below). In a paint byte five bits are the colour, two are kept for coatings, one is free. Liquids will be version 3, with versions 1 and 2 still read as "no liquid". How a Block lies in memory may change at any time without touching a saved World.

## Saved files

`Saves` keeps one file for each World and one for each character, named by their ids. `SaveFile` says what is in them: every version begins with the same 40 bytes and ends with a check number. They say what a game must know to read the file: the format, and a number for the known kinds (`Saves.KnownKinds`: Items, Blocks, marks, Tunings, sizes of stacks). A file that needs more than this game knows is from a **newer game**: it is refused, and nothing is touched. A file whose beginning we know but whose rest cannot be read is **damaged**, and the next copy is used. So whoever adds a kind raises the number; a test fails if they forget. A new part goes to the end, under the next version. One file of each version stays in `SavesTests` and must always open.

A save is written beside the old one, forced onto the disk and read back before it takes its place. **We rely on this:** a file is on the disk after `Flush(true)`; and once a later file is, the moves before it are too. **We do not rely on this:** that a move happens whole or not at all (Windows does not promise it), or that a file that was cut off can be told by its length. No test here can cut the real power, and a disk that says "written" too early can break any of it. The backups are for that.

**A boss fight is not saved, but the ground it changed is** (version 7). In a fight in open land natural ground gives nothing, because it comes back afterwards. If the game ended in the middle and the file did not say how the ground was, the holes would stay for ever, in the one place where that boss is fought. So the file holds each changed Spot with the Block that was there, of the same moment as the Blocks and the loose things. To open a file changes nothing; the ground goes back when a `WorldHost` is made, before anybody comes in and before the next save. A Spot where something stands goes on waiting, and is saved again. The same holds for what the boss swallowed when it woke, and for what it leaves behind (version 8): it is in no World while the fight lasts, so the file says where it is to stand.

**Open in one program only.** Whoever opens a World or character holds a small `.lock` file open until `Saves.Close` or the end of the program. A second copy of the game is refused when it opens, not when it saves. What counts is that a program **holds** the file, not that it is there: Windows closes it however a program ends, so a crash or a power cut shuts nobody out. Others may read it, so copies and backups work. It keeps out programs on this PC. Two PCs that share a folder, by a cloud for example, are still caught only at saving.

## How a visit ends

Two PCs hold a copy of a visiting character, and either may crash. The rule: **the bag that fits the World counts, as long as the character has not been in another World since** (`Visits`).

- The World's file keeps the bag of everybody who ever entered it, the Host's own too. So bags and Blocks are always of the same moment.
- Every time somebody enters a World, their own too, is a **visit** with a new id. A character's file carries the last one. If the World knows it, they come straight back, and get the World's bag. If not, their own counts.
- The character's file gets the new id only when the World with that visit is on the Host's disk. Therefore the Host saves at once when somebody joins, and the Guest's PC saves nothing before it hears of it. For the same reason the Host's World is saved before the Host's character. Until then the file carries the visit before, so the World remembers both.
- What a character has learned is never taken back: whichever bag it is: the longer time played, and the spare flames of both copies, ten at most.
- **Everything else goes with the bag:** coins, bad luck, the weapons bosses gave, open cards, and what is owed. So a weapon and the choice it came from are always of the same moment.
- What a thief holds, or what found no room, is **owed** (`Owed`) and part of the character, not of the World. Whichever copy counts, a thing is in the bag or owed, never both and never neither. Coming in and leaving puts it into the bag, as far as there is room; the rest stays owed. Open cards give the first weapon then.
- What lies loose in the World is in the World's file with its Spot, of the same moment as the bags that the World keeps. A thing whose Spot is outside the World or in a solid Block when it is opened comes to the nearest free one.
- The lamps that each character touched last are in the World's file too, not in the character's: they are places in that World. A lamp that is gone stays remembered and is only skipped, so one that comes back counts again.

**What it cannot do:** after a crash a player can go to another World with their own file, instead of coming back. Then what they moved since that file was saved may be there twice or not at all. A player who wants to cheat with their own files still can: this protects friends from crashes, not from each other.

## Considered options

- **Tests in Unity only,** as until now. They still have to run for movement and online play, but they need a safe PC and minutes instead of seconds.
- **Unity's own NUnit file with a small runner of ours,** instead of the packages from nuget.org. It needs no download, but it needs Unity's files on every machine. With the packages, the rules can also be tested on a PC without Unity.
- **A separate project outside `game/`,** given to Unity as a finished DLL. A second build step, and nobody could follow the code from the Editor.

## Consequences

- A passing rule test says nothing about the game on the screen. Every ticket still needs its run in Unity.
- The test files are compiled for Unity too, as `Lantern.Tests.Rules`, so they should run in Unity's test runner. **That has not been tried yet.**
- Two kinds of test project, one of each: a rule goes to `Tests/Rules`, everything else to `Tests/PlayMode`.
- `Lantern.Rules` and Unity both have a type for whole-number places (`Spot`, `Vector2Int`). The game translates between them at its edge.
