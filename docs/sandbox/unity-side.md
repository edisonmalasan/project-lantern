# The Unity half of the World

Written 2026-12-26 by the Lead Programmer (AI); status updated against `next-playtest` (`08024676`). It is for [the first evening](first-unity-playtest.md) in [the fixed World](first-playtest-world.md). The aim: on the day Unity may run, we wire things together and invent nothing.

**Where we stand (checked against code on `next-playtest`):** U1, U2, U3, U4, U4b, U5, U6, U7, U8, the rules half of U10 (`Messages.Version 54`), and the rules cues and sound clips of S5 (`Messages.Version 55`, `docs/sounds/first-world.json`) are merged in `next-playtest` and tested in `Lantern.Rules` on GitHub. **None of it has been compiled in Unity.** No `Runtime` script uses `WorldHost`, `WorldGuest`, `WorldSession`, a Chunk or a Bag yet; U9, S1–S4, the six new `SpiritMove` entries / `mask-motion.json` part of U10, and the Unity audio playback part of S5 stay off `next-playtest` until Unity compiles the shell branch (`feat/unity-world`).

## 1. The thinnest slice worth playing

One fixed World, two players, plain coloured Blocks (colours and shapes as data: [plain-blocks.json](../design-system/plain-blocks.json), rules: [plain-blocks.md](../design-system/plain-blocks.md)):

- The Host starts it from one new button on the start screen. The Guest joins by address, as today.
- Run, jump and dash on Blocks. Drop through platforms.
- Hold to dig. What drops is picked up. Place a Block or a lamp from the quick bar.
- Swing from Blocks. The friend's Tether works as today.
- The cave is dark until a lamp lights it.
- The Guest leaves and comes back. The Host closes the game and opens it again. World and bags are as they were.

**Not in it:** Mobs, Old Hush (the next slice), crafting, chests, doors, the Bag screen, a new World from a seed, choosing a World or character (one of each per PC), Bright and Dim (always Bright), falling damage and Ghosts, traps, weapons, Residents, music, painted art. Sounds come in last (S5), and the evening does not wait for them.

## 2. Two halves of each part

The left column (U1–U8, plus the rules halves of U10 and S5) is merged in `next-playtest` and tested in `Lantern.Rules` on GitHub; none of it has been compiled in Unity. The right is the shell, which only Unity can compile and which is not in `next-playtest` yet.

| Part | Without the engine, now | The shell |
|---|---|---|
| The fixed World | A loader for the sheet's text, with its checks as tests | None |
| Walking on Blocks | **A grid mover:** how far a box gets among the Blocks. Platforms, drop through, floor slopes as ramps, unknown ground solid | `LanternMovement` asks through one small interface |
| Host and Guest | **One state machine:** open, enter, hello, each step, save, leave, lost, come back | FishNet carries the bytes and numbers the connections |
| Which ground is drawn | Which Chunk views to make, redraw and free (`Has`, `VersionOf`), with a limit per frame | Make and destroy the objects |
| What a Chunk looks like | A list of coloured squares with edge marks, from Blocks, back walls and objects | Fill a mesh |
| Light | Which lamps and players shine, and for each cell in view: day, lamp light, and how deep in the ground | Upload a texture. The shader of every *lit* picture reads it by [the rule in look.md](look.md#how-bright-a-picture-is-shown). Nothing dark is laid over the screen: it would dim flames, players and icons, which shine by themselves |
| The hand | Aim (mouse, stick) to a cell, how long to hold, what is in hand, the request to `WorldGuest` | Read the buttons into a plain record, draw the aim frame |
| Quick bar | Eight places: what, how many, which is chosen (`WorldHand.Bar`), and the swap to the weapon and back | Draw eight boxes |
| Picking up | Each step, which loose things to ask the Host for (`PickingUp`): within reach, only what has room, once while the answer is on its way, nothing for somebody who has fallen | Call it in every step; show "Your bag is full." when it says `NoRoom`; let the things fly |
| Thread on Blocks | Choose, tie, keep, let go when dug away | `LanternTether` swings from a point; `ThreadLook` draws it |

**The grid mover is the main choice.** Today movement asks Unity about walls in one function only (`Clearance`, a box cast). Step 0 keeps that. In a World the same question is answered from the Blocks' numbers. Then a World needs no Block colliders: nothing to join into boxes, nothing to rebuild after a dig, nothing to catch on. Ten minutes of random running and dashing can be tested on GitHub. The technical plan names this as the fallback if colliders fail; **settled by [decision 77](../decisions.md)**, and `GridMover` (U2) is merged in `next-playtest`.

## 3. What is out of date

| Where | Today |
|---|---|
| [Technical plan](technical-plan.md), "Nothing here is built" | Steps 1 and 2 are built as rules, step 3 in part |
| Its section 2, colliders in chunks | Not needed for walking, now that the grid mover is accepted ([decision 77](../decisions.md)). A mesh for each Chunk still holds |
| Its section 2, slopes need a change to movement | The grid mover does it |
| Its section 6, `world.json` and `blocks.bin` | Replaced by `Saves`: one file for a World, one for a character |
| Its section 7, the wall check reads 8 hits | Still so in `LanternMovement`; the grid mover replaces it in a World |
| Its section 7, the Tether knows a hook by number | Still so in Runtime. The rules hold a Block by its cell (`ThreadAim`, `ThreadHost`) |
| Its section 7, network tests need two physics scenes | Not for ground: each side asks its own World |
| Its section 10, the trial #26 comes first | It never ran. Its measurements move to the first day of the shell (section 6) |
| `GameSession.MaxPlayers` is 2 | Right for this evening. 4 afterwards, as settled |

## 4. Can the shell be compiled without starting Unity here?

**Not fully, by any way I would use today.**

- **On this PC:** `tools/check.py` compiles with the .NET inside Unity, and `dotnet` is off here ([decision 56](../decisions.md)).
- **On GitHub with Unity's own libraries:** no. Our repository is public, and I know of no permission to put them there.
- **On GitHub against our own stand-in** (as the figure drawings do in `docs/design-system/tools/look`): possible. It finds our own typing mistakes and wrong calls into `Lantern.Rules`. It cannot find a wrong use of Unity or FishNet, and the stand-in is more code to keep. Not worth it for a shell this small.
- **Unity Build Automation,** Unity's own cloud, compiles for real. A web search says every account gets free minutes each month (200 on Windows, 100 on Linux); I have not checked that on Unity's page. It needs the user to sign in and give it the repository.

So the shell is written on a branch of its own, `feat/unity-world`, and merged only when Unity has compiled it. Unity will not play while any script has an error, so unfinished shell code must not sit in `next-playtest` and block the Step 0 run.

## 5. Tickets in order

Each is a day or less. Within a wave the three run side by side. L: Lead, G: Gameplay, I: Item. Status below is read from `next-playtest` (`08024676`); **none of the merged code has been compiled in Unity**.

| # | Who | Ticket | Fills | On `next-playtest` |
|---|---|---|---|---|
| **Wave 1** | | | | |
| U1 | I | The fixed World from its sheet, with a rules test | #38 | **Merged** (`Making/FeelWorld*.cs`, `WorldGuest.cs`) |
| U2 | L | The grid mover, with a random test | #38 | **Merged** (`GridMover.cs`) |
| U3 | G | The session state machine, over a pretend line | #39, #42 | **Merged** (`WorldSession*.cs`, `WorldHost.Arrivals.cs`, `IPost.cs`, `Saver.cs`) |
| **Wave 2** | | | | |
| U4, U4b | G | Chunk views and what a Chunk looks like (including open doors, slopes, half Blocks and bare soil) | #38 | **Merged** (`ChunkViews.cs`, `ChunkPainter.cs`, `ChunkShapes.cs`, `PlainLook.cs`, `Json.cs`, `Resources/PlainBlocks.json`) |
| U5 | I | The hand: aim, hold to dig, place | #41 | **Merged** (`WorldHand.cs`, `WorldGuest.cs`) |
| U6 | L | The thread on Blocks, the owner's side | #40 | **Merged** (`ThreadHand.cs`, `ThreadAim.cs`, `ThreadHold.cs`, `CellCast.cs`) |
| **Wave 3** | | | | |
| U7 | G | The light picture | #43 | **Merged** (`LightPicture.cs`, `Brightness.cs`, `Light.cs`) |
| U8 | I | The quick bar and picking up | #44 | **Merged** (`QuickPlace.cs`, `PickingUp.cs`, `WorldHand.cs`, `WorldGuest.cs`) |
| U9 | L | `LanternMovement` asks through the interface; Step 0 unchanged | #38 | **Not merged** (Unity shell branch) |
| U10 | L or G | A friend sees you dig and place: the PC near by is told by the Host what the hand does, at each change; the six moves of the Artist go into the game ([dig-and-place.md](../design-system/dig-and-place.md), notes below). Two new numbers for messages, `Messages.Version` + 1 | #41 | **Rules merged** (`HandPicture.cs`, `WorldHost.Hands.cs`, `WorldGuest.Hands.cs`, `Messages.Version 54`); **Runtime/motion not merged** (`SpiritMove` in `Runtime/Figure/SpiritMotion.cs` and `Resources/Figures/mask-motion.json` still have only the 15 old moves; the six new moves wait in `docs/design-system/art/mask-motion-next.json` for the shell) |
| **Shell** | | | | |
| S1 | G | Bytes over FishNet, the button, the World's scene | #39, #42 | **Not merged** (Unity shell branch) |
| S2 | L | Movement and Tether in a World | #38, #40 | **Not merged** (Unity shell branch) |
| S3 | G | Meshes and the light texture | #38, #43 | **Not merged** (Unity shell branch) |
| S4 | I | Buttons, aim frame, quick bar | #41, #44 | **Not merged** (Unity shell branch) |
| S5 | I | Sounds of the first evening from `docs/sounds/first-world.json` (the Sound Composer's list); no music, and the Bell's fight music must stay silent in a World | #41 | **Rules cues and clips merged** (`WorldCues.cs`, `LooseFalls.cs`, `WorldHost.Falling.cs`, `Messages.Version 55`, `docs/sounds/first-world.json`, `docs/sounds/first-world/`); **Unity audio playback and silencing the Bell's music not merged** (Unity shell branch) |
| **Unity day** | | | | |
| D1 | L | Compile, mend, start one World | | **Waiting for Unity** |
| D2 | L, QA | Two builds play section 1; the measurements below | #26 | **Waiting for Unity** |

**U10, as the Lead Programmer settled it (rules half merged, `Messages.Version 54`):** the friend's PC is told dig or cut, `Target`, the second Spot if there is one, when it began and how long it takes, and when it stops or begins again on the same Spot. Only `Target` and the button would show swings that the Host refused and miss the slower second Block. `WornBy` gives the tool. Each accepted push of a Block is told once. Nothing is sent each step, and none of it changes the World. The six moves come after `Hurt` and before `Gap` in `SpiritMove`; the 14 old numbers stay, and `mask-motion.json` is updated together with `SpiritMotion.cs` in the Unity shell (not yet in `next-playtest`).

**U3, settled on 2026-12-26 and merged** (Producer): whoever comes in stands by their last lamp, else by the World's first, and the Host tells a Guest so with the existing `Moved` message. What `WorldSession` decides and what `GameSession` keeps is in the class comment of `WorldSession`.

**U4 and U4b, as built** (2026-12-26). Grass lies on Meadow soil only under an empty Spot with no back wall ([turf](../design-system/turf.md)). Bare soil takes the sheet's pale line. Open doors, half Blocks and slopes use the [plain drawings](../design-system/plain-blocks.md#for-the-programmer). Where two Blocks meet, only the exposed part of a face gets an outline. Different kinds get one crack along the shared part. Switched-off Blocks, paint and sickness are not drawn. Deep ground sinking into the dark is left to U7.

**U7, as built** (2026-12-26). `LightPicture` gives one byte of darkness per cell. The [colour blend](look.md#how-bright-a-picture-is-shown) also needs day, lamp and ground depth separately, so `Cells` gives those three bytes to S3. The shell smooths them. The light follows a player's middle a quarter of a Block past a cell boundary on each axis independently.

In the 24 × 14 test view, the first picture costs 8,142 cell calculations in `Light`, counting day and lamp separately including the margin. One dig costs 441 by day, 289 in the cave beside the player, and 529 beside a lamp. Each needs a rectangle of 15 cells for the texture. Running 100 Blocks at 9 per second in 667 frames gives 11 full updates and 100 partial updates of 380 cells each. These counts leave the Unity timings below to D2.

U1 comes first in its wave, because U4 and the shell are tried on its World. Its key is the sheet's own: there `K` is a workbench, while `WorldText` uses `K` for a cactus. U9 changes Step 0's movement, so it waits for a Unity run to be proven and goes on the shell's branch.

**Not filled:** #45 (crafting), #46 (new Worlds: the maker is written, the screen is not), #47 (falling: nothing hurts yet). Of #44 only picking up and the quick bar.

## 6. Measure first in Unity

In this order, because each can turn the plan over.

| Question | Good if | If not |
|---|---|---|
| Can the Editor run here at all ([#15](https://github.com/edisonmalasan/project-lantern/issues/15))? | It opens the project and plays | Build in Unity's cloud; nothing else starts before this |
| Memory of a development build standing in the World | Under 1 GB | Fewer Chunk views, smaller textures |
| One dug Block: its mesh and the light | Under 2 ms, no frame over 16 ms | Redraw a part of a Chunk; light a smaller rectangle. Unity runs our rules slower than the .NET on GitHub |
| A Guest joins over real FishNet | Stands in the World within 5 seconds | Smaller messages |
| Digging feels instant | A person says so | Tune; the Guest already shows the dig at once |

## Open questions

All three were settled on 2026-12-26 ([decision 77](../decisions.md)):

1. **Walking by the World's numbers, with no Block colliders?** **Settled: yes.** `GridMover` (U2) is merged in `next-playtest` (not compiled in Unity).
2. **Ask the user to connect Unity Build Automation,** so the shell compiles before the day? **Settled: yes,** ask once; nothing waits for the answer.
3. **The shell on its own branch until it has compiled?** **Settled: yes** (`feat/unity-world`).

## 7. What the grid mover does, and what still needs a collider

`GridMover` (U2) is built. Walking, falling, dashing, a swing stopped by a wall and a friend's pull that ends at a wall all go through `Clearance` today, so U9 sends them to the mover. In a World:

- Only a floor slope lifts a runner. A square step of one Block stops them; they jump.
- Ground that has not arrived is solid.
- U9 calls `PushedOut` in every step, for a Block placed where somebody stands. It moves them to the nearest free place, up first, and at most 2 Blocks.
- U9 passes Down as `dropThrough`, so that a player drops through a Platform. `LanternMovement` has no such thing yet.

| Who uses Unity's colliders | For what | In a World |
|---|---|---|
| The Lantern Spirit's own box | Its size, for movement and `LanternVitals.Body` | Stays |
| `LanternTether`, a line cast | Whether ground hides a hook or a friend | Needs `CellCast.First`, or the thread goes through Blocks (S2) |
| `SpiritFigure`, three questions | Rock at the hand, rock overhead for ducking, ground under a friend | Needs `GridMover.IsFree` and `StandsOn`, or a friend always looks airborne (S2) |
| `LanternBlade`, `Damageable`, `HitFeedback` | The boxes of what can be hit, never ground | Nothing to hit in the first slice. For Mobs and Old Hush, use the rules' weapons (`Hand`, `WorldGuest.Hit`), not colliders |
| Old Hush | Nothing: his body and attacks are numbers in the rules | |
| `AttackSource` | Nothing itself: it tests the player's own box | |
| `FallReturn` | A trigger under a gap | Not used: falls are rules (`Falling`, `Footing`) |
| `BellBoss`, `TrainingDummy`, the Snare's drawing | Their own boxes | Step 0 only |
