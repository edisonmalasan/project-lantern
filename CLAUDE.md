# Project Lantern

"Project Lantern" is an internal code name. The public name is not chosen: Lanternbound and Tetherlight are both taken on Steam.

A 2D action game in Unity for Windows on Steam, playable alone or with up to three invited friends. One player's own game acts as the server.

- **Goal and state:** `docs/STATE.md` has the user's goal, what is in work and what comes next. Read it first when you lead or pick up work.
- **Design:** `docs/design.md` is the approved design. Do not change a decision in it without asking the user.
- **Words:** `GLOSSARY.md` defines the project's terms. Use them in code, issues and docs.
- **Research:** `docs/research/`.

The user is the only developer and is new to Unity. Explain steps in plain English.

## Unity

- The Unity project lives in `game/`.
- Editor version: Unity 6.7 LTS (`6000.7.1f1`).
- Control Unity with the official `unity` command-line tool. `unity skill show` prints its guide.
- The development PC has 8 GB of memory. Never run more than one Unity Editor at a time, and never start one while another agent is using it.
- Online play is part of every feature from the start. Never build a single-player version to convert later.

### Open and play

Unity Hub > Add > choose the `game` folder (or run `unity open ./game`). In the Project window open `Assets/Lantern/Scenes/StartScreen.unity` and press the Play button, then choose Play (Host, port 7770) or Join. Opening `Playable.unity` instead skips the menu and starts a solo game. Escape or the controller's Start button opens the pause menu.

`GameOptions` holds the player's music level, effects level and camera shake, saved on their PC. Multiply every sound's volume by `MusicVolume` or `EffectsVolume`.

`GameSession` starts, joins and leaves games; screens talk only to it. It uses Steam only in a built game started normally: the Editor, tests and command-line starts stay on the local network. No real Steam connection has run yet; see `docs/steam-testing.md`. To try two copies of a development build on one PC, start them with `-lantern-play` and `-lantern-join 127.0.0.1`.

### Movement

Move with A/D or the arrows, jump with Space, dash with Left Shift or K. On a controller: left stick or D-pad, south button, right shoulder, right trigger or east button.

- Tune numbers in `Assets/Lantern/Settings/Movement.asset` (click it in the Project window; hover a name for help).
- `LanternMovement` runs only on the owner's PC. To push a Lantern Spirit call `AddVelocity`; to drive it for a while call `TakeControl` with an `IMovementControl`. The Host must ask the owner to do either.
- Anything solid must be on the `Ground` layer.
- Tests feed input by setting `LanternMovement.InputSource` to a `ScriptedInput`.

### Combat

Attack with left mouse or J (west button); hold up or down on Move for an up or down swing. Hold F (north button) to heal.

- Tune numbers in `Assets/Lantern/Resources/CombatSettings.asset`.
- Anything the blade can hurt has a `Damageable` and a collider; only the Host changes its health. An attack that hurts players comes from an `AttackSource`.
- Sparks and dust are `Sparks.Of(thing)`: pictures only, never in a danger's colour. Sparks show only on the attacker's PC, dust on both.
- `TakeControl` tells the code it replaces through `IMovementControl.Cancelled`. A knockback takes control, so a swing or pull must let go there.

### Tether

Hold right mouse or L (controller: left trigger or left shoulder) to attach to a glowing hook and swing; left and right pump the swing. Aim with the mouse or right stick, otherwise the movement direction, otherwise up and forward. The hook that would be chosen glows. Let go to fly on with the speed; jump leaves with a hop, dash leaves with a dash.

A friend is a target too. Hold to swing from them; tap (let go within 0.18 s) to pull them to you, onto your ledge if you stand on one. To choose a friend over a nearby hook, point at them with the mouse or right stick. The friend shakes it off by jumping or dashing, and hears a chime when a thread takes hold. Only the holder is moved by a held thread.

- Tune numbers in `Assets/Lantern/Settings/Tether.asset`.
- `LanternTether` (on the Lantern Spirit) swings on the owner's PC and tells the Host only what it is attached to.
- The Tether between players is in `LanternTether.Friend.cs` (messages and the Host's rules), `FriendTarget` (added to every Lantern Spirit as it starts) and `FriendPull`. The rules are in `docs/tether-between-players.md`. Each PC moves only its own player, the Host decides which Tethers exist, and the friend's PC has the last word on being pulled.
- On the Host, `EndTethers()` ends every Tether to and from a player, for a restart. `CanBeHeld` and `CanBePulled` say who may be; a Ghost may.
- Hold heal while tethered to a standing friend to pass them Light; it does not heal you. Numbers are in `Tether.asset`.
- A Ghost can be held (no swing; the revive then takes `tetheredReviveSeconds` in `FallSettings`) or tapped to pull it closer.
- A boss reads a friend's pull through `LanternTether.PulledByFriend`, stops jump and dash from refusing it with `HeldFast`, and asks who holds whom with `HostHolds`.
- Its tests are `FriendTetherTests` and the two-minute `FriendTetherRandomTests`; set `LANTERN_TETHER_SEEDS=1,2,3` before a run to try other seeds.
- It lets go by itself when pushed (`AddVelocity`), when other code calls `TakeControl` or `Teleport`, when the target goes, and while the pause menu is open. It will not attach while other code is in control. A knockback, a down-hit bounce, falling and healing all end it, and a fallen or healing player cannot attach; the blade works while swinging. A friend's pull cancels the pulled player's heal and holds Heal back until it is over.
- To attach to a new kind of target, add a `TetherTarget` to it. Targets may move. One that is part of a networked object is told apart by that object and its `number`; a fixed hook in a room by its `number` alone, so no two may share one. Override `CanTether` to refuse for a while.
- A gap a player can fall into needs a `FallReturn` trigger under it (see `Resources/TestRoom.prefab`).
- Each room states its size with a `RoomBounds` component; the camera keeps its view inside it and cuts straight to the player after an instant move.

### Falling and getting up

A fallen player with a friend standing is a Ghost: Move floats it, attack shoves. A friend standing close revives it. When everyone is down, the screens fade and all start again.

- Tune numbers in `Assets/Lantern/Resources/FallSettings.asset`.
- The code is in `Lantern/Runtime/Fight`. `FightDirector.For(NetworkManager)` is the Host's: listen to `Restarted` to put a fight back, listen to `Shoved` for what a Ghost can knock away, call `RequestRestart` to start over.
- `LanternVitals.IsFallen` means not a living player, Ghost or not.
- A Ghost stays inside the room's `RoomBounds`. `FallReturn` leaves a Ghost alone.
- To push a Ghost, call `AddVelocity` on its owner's PC. It takes control back from anything that calls `TakeControl`.

### How a Lantern Spirit looks

The figures are drawn in `docs/design-system`, and the game shows them with `SpiritFigure`. It is only a picture: it reads what each PC already knows, and nothing in the game reads it.

- To change a drawing or a move, change `docs/design-system/art`, run `node docs/design-system/tools/build-parts.mjs all`, then `masks-parts.mjs check` and `check-csharp.mjs` (both in the same folder; `new-heads.md`, "The parts"). Never edit `Assets/Lantern/Resources/Figures` by hand.
- `SpiritFigure.Show(face)` draws any mask, flame and colour. `SpiritIdentity.FaceOf` says who is whom today: the Host is Wick, the Guest Reed.
- The Lantern Spirit's own SpriteRenderer is see-through but still in charge: switch it off and the figure hides, hold it still and the figure holds still.
- How it is built, and what is still plain shapes: `docs/design-system/unity.md`.

### The boss

The game room is the arena of the boss, the Bell. It hangs still until somebody hits the Clapper under it: jump and swing up. When everyone falls the fight starts again by itself, and a beaten Bell hangs again after 8 seconds.

- With two players standing, a diamond can mark one, who is then snared (held fast for 4 seconds, then hurt). The friend frees them by tapping the Tether on them or hitting the Snare 3 times.
- Once the Clapper is broken, hold the Tether on the glowing point while the Bell is stuck in the floor: it stays down for up to 2 seconds and the friend's hits count double. Alone, it opens by itself.
- One swing hurts the Clapper or the Bell, never both, and gives one Light: the first it touches, or the Clapper if both at once. A new Boss Part gets the same rule by setting its `Damageable.PartOf` on every PC.
- When everyone falls, `BellBoss.Lost` tells every PC, once, how close it was and one thing the team did (`FightLoss`). `FightDirector.Tally` counts it on the Host.
- `BellShake` shakes the camera for a Slam landing, the Clapper breaking and the final blow, and nothing else. `GameOptions.CameraShake` is the player's saved choice.
- A Ghost's shove knocks away a Toll ring or a Slam's wave.
- The room is wider than the screen, so every warning must be in view from either end: a Sweep and a Slam show the area that will hurt right across the room (`BellWarningViewTests`).
- Dangers are red, pink, violet and orange. Players, hooks and threads never use those colours. The Host is drawn as Wick, gold, and the Guest as Reed, taller and green, the same on both screens; a white arrow head marks your own (`SpiritLook`).
- What hurts or can be hit is a box, or a ring for a Toll. Its drawing may be larger while it hurts, never smaller: `node docs/design-system/tools/look.mjs <folder> Hurts --boxes` shows and measures it without Unity.
- Tune numbers in `Assets/Lantern/Resources/BellSettings.asset`.
- The code is in `Lantern/Runtime/Boss`. `BellBoss` holds the Host's rules, each attack is a `BellPattern` class and `BellLook` draws it. `RoomBoss` (added by `GameSceneStart`) hangs the Bell in the scene's `BossArena` once this PC hosts.
- The room is `Resources/BossArena.prefab`, drawn by `RoomLook`: move a box there and its picture moves along, but a box of another size needs a new drawing. `TestRoom.prefab` and the `TrainingDummy` are now only used by tests.
- While snared, `LanternTether.HeldFast` stops jumping and dashing from shaking off the friend who came to pull.
- Tests start from `BellTestBase`, where the Bell attacks only when a test calls `ForceAttack`.

### Sound

`GameSound` plays all music and effects, by watching what this PC already knows. The files in `Assets/Lantern/Resources/Audio` are made by `python tools/compose_audio.py --game` (needs numpy); never edit them by hand. What each sound means: `docs/sound-direction.md`.

### Run the tests

Close the Editor, then from the repo root:

```powershell
python tools/unity.py
```

The script waits its turn if another agent is using Unity, then prints a short summary. For any other `unity` command that starts Unity, add it after the script name, for example `python tools/unity.py run ./game -- -executeMethod ...`. Never start Unity in another way while other agents are working.

- Exit code 0 means everything passed; 8 means a test failed or the project did not compile.
- Results are in `game/TestResults/playmode.xml`: the `<test-run>` line has the totals, and each failed `<test-case>` has a `<message>`. For compile errors, search the command's output for `error CS`.
- A full run takes about 37 minutes, because network tests run in real time; give it `--timeout 5400`. While working, run only what you need: `python tools/unity.py test ./game --mode PlayMode --filter GhostTests --output game/TestResults/part.xml --timeout 1800 --non-interactive -- -nographics`. A fresh clone first imports for several more minutes.
- This runs PlayMode tests only. A new test that needs Unity goes in the PlayMode assembly; a test of a rule goes in `Tests/Rules` (next section).

Network tests use `HostGuestRig` (`Assets/Lantern/Tests/PlayMode`): a real Host and Guest in one process. Call `SimulateBadConnection()` before `Connect()` for 150 ms round trip and 2% loss. A lost reliable message is only delayed (30% longer), and the Host's own player is never delayed.

Steam tests give `GameSession.Create` a `SteamStandIn`: a pretend Steam that connects over the local network.

### Test the rules without Unity

**Not on the development PC for now** (decision 56, it crashes): push, and GitHub's `rules` run says whether it compiles and passes. This covers every command that starts `dotnet` or Unity, also `tools/check.py --only compile`.

```powershell
python tools/rules.py              # all of them
python tools/rules.py WorldTests   # only those whose name contains this
```

- What needs no engine lives in `Lantern/Rules` (assembly `Lantern.Rules`), its tests in `Lantern/Tests/Rules`. What belongs there and how a rule is written: `docs/adr/0002-rules-without-the-engine.md`. Write the test first and see it fail.
- The numbers behind `BlockKind`, `WallKind`, `BlockShape`, `Sickness` and a Block's marks, and the bytes of a packed `Chunk`, are in saved Worlds. Never change one; add new kinds at the end.
- The same holds for `ItemKind`, `Tuning` and the bytes of a packed `Bag`. What is true for each `BlockKind` (firm, hard, what it gives, light, natural, its letter) is one line in the table in `BlockType.cs`, and every rule reads it there; a new Block needs that line, and an item in `Item.cs` if it gives one of its own.
- What is true for each back wall (`WallKind`: what puts it up and what it gives, whether daylight comes through, whether a player built it) is one line in `WallType`. A new one also needs `Block.NewestWall` raised. No Mob appears in front of a built one.
- **Back walls** are put up and taken down with `WorldGuest.PlaceWall` and `BreakWall`. `WallPlacing` and `WallDigging` say where and how fast, `WallBag` what it costs and how many are left (for the build strip). For a box ask `WallPlacing.Box`, then `PlaceWall` for each Spot until it says no. A swing of the hammer is `WallDigging.MostInASwing` high: ask for each. In front of a wall only a Block is in the way. The screen takes its line from the `Refusal`: `WallThere`, `Taken`, `NothingToHoldOn`. What came down is `BlockAnswer.CameDown`.
- `Saves` writes and opens Worlds and characters; nothing else touches those files. While playing, save through a `Saver`: `Ask()` when something should be saved, `Continue(DateTime.UtcNow)` in every picture, `Finish(DateTime.UtcNow)` before leaving. A Guest's PC gives it no World. What is opened is locked for other copies of the game (`SaveRefusal.OpenElsewhere`) until `Saves.Close`, called after the last save, or until the program ends, also by a crash. Whoever plays in a World must enter it first: `world.Visits.Enter(character, Guid.NewGuid())`, the Host's own character too, and `Leave` when they go or their connection breaks. For a Guest the Host then sends the id and the packed character (the Guest's PC calls `StartVisit`), calls `Ask()` at once, and passes on `Saving.VisitsSaved` (the Guest's PC calls `VisitIsSaved`); before that the Guest's PC cannot save. Why: `docs/adr/0002`, How a visit ends. The bytes of `SaveFile` never change their meaning: a new part goes to the end under the next version, and one file of each version stays in `SavesTests`. After adding an Item, Block, wall, shape, mark or Tuning, raise `Saves.KnownKinds` as the failing test says.
- Every chance goes through `Rolls`, with the player's Luck. Things move between bags and the World only through `LooseItems`, so that none is copied or lost. A World has one, `SavedWorld.Loose`, saved with it: give that one to `BlockHost` and `ObjectHost`. Whoever adds or throws says the Spot, and calls `MoveTo` when the thing comes to rest elsewhere. Its ids are good only while the World is open. `TakeChanged` is for one caller, who tells the Guests.
- What pots, chests and other finds give is in `Finds` (`docs/sandbox/finds.md`), and a test compares every row. Drops of every kind are rolled by `Loot` with the character's `BadLuck`, once for each player. `SavedWorld.Finds` holds each character's own contents of found chests.
- **What a player looks like** (#88) is `SavedCharacter.Face`: mask, flame shape and flame colour, 4 of each. To draw somebody read `WorldGuest.FaceOf(player)`, never the character: no two players in a World have the same colour, so whoever comes later may have another one for that visit. A new mask or flame is a number at the end of its enum in `Face.cs`, and `Saves.KnownKinds` goes up.
- With a `SavedCharacter` go the bag, `Coins`, `Finds` (bad luck, spare flames), `Gifts` (what bosses gave, and open cards), `Met` (Mobs and bosses they helped beat; only the Host adds to it) and `Owed`: what belongs to them but is not in the bag, because a thief holds it or there was no room. Whatever leaves the bag that way goes into `Owed` in the same step, never anywhere else, so that no crash loses or doubles it. The Host calls `TakeOwed()` when the bag has changed; it does nothing while a thief holds something of theirs. `Enter` and `Leave` do it by themselves. After any change of these the Host sends `character.Pack()`, and the Guest's PC calls `Follow`.
- `WorldMaker` (`Rules/Making`) makes a World from a seed. Its numbers are in `WorldRecipe`, its random numbers come only from `Chance`, and a new step gets a new step number. `python tools/world.py SEED` draws a World as a PNG in the current folder. If a change is meant to change Worlds, put the new check numbers into `MadeWorldTests`.
- `WorldRecipe.Larger` is the 800 × 240 World of step 2, so far only its size, the ground of its lands and its fixed places (`WorldMaker.Larger.cs`, `docs/sandbox/ticket-lands-maker.md`, slice 2b-1). `WorldCheck` knows only the first World. `WorldMaker.Meadow.cs` lays the Long Meadow's ground in the layout's columns (`ticket-meadow.md`, slice 2).
- `SmallPlan.Draw(seed, attempt, out reason)` gives the Plan of a Small World (2000 × 600, step 3; `docs/sandbox/ticket-small-world.md`): the places, nooks and basins of its table, or null and why. No World is made of it yet. To move a place, change the sheet `docs/sandbox/maker/places.toml` first, then `SmallPlaces`; a test compares them.
- An open Small World keeps its Plan in `WorldPlan.Small`, null in every other World. It is saved whole (file version 23, Plan format 3) and never drawn again, so a changed table or search leaves older Worlds as they are.
- `MeadowLayout.Draw(seed, attempt)` says which pieces and stretches the Long Meadow has and in which columns (`docs/sandbox/ticket-meadow.md`, slice 1); `Mirrored()` turns it round for a Belfry to the left.
- **For now, do not run the rule tests on this PC,** not even a few ([decision 56](docs/decisions.md)): push, and GitHub runs them. Only a few, in about two minutes: `gh workflow run rules.yml --ref <branch> -f only=WorldTests`.
- Runs of `rules.py` and `unity.py` take turns over all worktrees, with 15 seconds of rest in between and 60 after five in a row. The script says for whom it waits; let it. Never call `dotnet test` directly, never run it in a loop, and stop a run you no longer need together with its `dotnet`. The numbers are in `tools/turns.py`; `python tools/turns_test.py` checks it.
- To prove that each rule has a test, write a list in `tools/rules/breaks` (how: the top of `tools/break_rules.py`), push it, and check with `python tools/break_rules.py --fits`. When QA has passed the branch, start it: `gh workflow run breaks.yml --ref <branch> -f list=<name>`, at most three at a time. A push alone starts nothing. GitHub takes each rule out once and shows which test noticed: `gh run list --workflow breaks.yml --branch <branch>`, tables on the run's page. Never count on this PC: the time a run waits for its turn would count as the tests' own. On GitHub the tests run in four parts at once (`rules.py --together`), and the log names the slowest classes; put a new slow class into `SLOW` in `tools/rules.py`. "The tests never end" now means: more than three times as long as without the mistake, and at least 480 seconds. Report the number it prints ("x of y noticed"), never only the green mark: once a green run had checked nothing. Now an empty run fails.
- The first run on a PC downloads the test packages from nuget.org. It uses the .NET kit inside Unity's folder and does not start Unity.

### Weapons

The rules of the Stray Hand, Springbow, Pocket Candle, Street Lamp, Nine Skips and Low Note (`docs/sandbox/first-weapons.md`) are in `Lantern/Rules`. Nothing in the game uses them yet; today's blade is another thing.

- `Hand` reads the button and says when to strike. It knows no aim and no place; the caller makes a `Blow` from its event, and only a `Blow` says what happens then. A blow never asks what is in the hand.
- `Weapon` has one set of numbers for each weapon, `ShotPath` the flight, `ShotsInTheAir` the shots on one PC, `Stride` the step of the third swing.
- Only on the Host: `WeaponHost` answers a use, a hit and a stuck flame; it keeps the `StuckFlames`. Damage always comes from its own numbers.
- A Nine Skips stone: every PC has its `SkipStone` and works it out from its own Blocks. A bat and a hit go to the Host with the flight's number (`Bat`, `HitStone`); `Use` alone puts the stone in the Host's air. Predict with `SkipStone.Bat` before sending `WorldGuest.Bat`. On `BatCorrected`, give that flight and the accepted bat to `SkipStone.CorrectBat` once. Other players receive `Turned` as usual.
- `LowNote.Strike` and `LowNote.Listen` need only the Blow and the Blocks, so nothing extra is sent. A hit goes to `HitNote`, never to `Hit`.
- Street Lamp: tell its `Hand` where the lamp is (`Lamp`), and after a `Plant` or `Recall` event say what became of it before the next `Advance`. The Host answers `Plant`, `Recall` and `Pull` (the blow of a pull-out: the lamp leaves the ground then); its `Lamps` are the World's (`WorldObjects.Lamps`, given to `WeaponHost`). After digging call `Lamps.Unheld`, at a fall `Lamps.Remove`, at a restart `Lamps.Clear`. They are never saved.
- Grumpy Box: its baton's `Hand` says `Order` when attack was held; the owner's PC finds the cell with `GrumpyBoxes.Where` (without a mouse, at `Along`) and the Host answers `PlaceBox`. The Host loops over its `Boxes`: `Wakes` for Mobs and players, `Start`, and after `FiresBy` asks `Strikes` and `BoxHit` for each Mob. A PC whose player steps on a lid starts the tune at once and tells `StartBox`; it throws its own player at `ThrowSpeed` if they are on the lid when the tune ends. After digging call `Settle`, after a bag changed `CheckBox`, at a restart and when the World closes `Clear`.
- Open (`OpenDoors`, the Host's `Doors`) raises every hit the Host answers, and a Doorknocker's hits knock. Say `boss` to `Hit`; call `Doors.Gone` when a target or its fight is gone. A knock on a house door is that PC's `ObjectRequest` with `Wish.Open`: it has the rights of any use and never shuts. Its picture is still to be written.
- Walking Kettle, the first Helper that walks (`Helper`, its numbers in `HelperKind`; a later one is mostly another of those): `Use` calls it out, and `WorldHost.Tick` steps it, so call `See(player, body, facesLeft)`. Every PC has `WorldGuest.Helpers` (place, mood, since when by the Host's clock, `Steams`: do not slide it across when that changes); a Guest's PC asks with `Order` when the baton was held and `Kick` when a use hit a whistling one, and whoever kicks a friend's has helped them. While its player has fallen it sits; `StartAgain` takes it away, and when the World closes call `Helpers.Clear`. What a Helper or a box's fist beats leaves coins only if everybody near stood still (`MobDrops.LeavesCoinsOnly`). Its picture is still to be written.
- Porch Light (`PorchLight`, "Porch Light, exactly" in `docs/sandbox/weapons-by-step.md`): its `Hand` sends a moth, an ordinary shot, and says `Order` when attack was held after it; the owner's PC then calls `WorldGuest.HoldLamp`. The Host hangs the lamp in the air at the player, or clicks it off; its moths rush (`MothRush`) to the friend on the thread, else the enemy hit last, else the nearest, and with nobody there the lamp comes to its player. All of it goes with `WorldHost.Tick`; it is in no file, and to no rule is it a lit lamp. Every PC has `WorldGuest.HungLamps` (`Light` for the picture, `MothsAt` for their number), `Moths` on their way and `Swarms` round friends; when the World closes call `HungLamps.Clear`. Its picture is still to be written.
- Sleepy Bells (`SleepyBells`, "Sleepy Bells, exactly" in the same sheet): three that hang under the ceiling over their player and drop on what walks below. They are Helpers too, in `Helpers.Bells`: whatever takes a Helper away takes them. `Use` calls them out and `WorldHost.Tick` steps them. Every PC has `WorldGuest.Bells` (place, mood, since when by the Host's clock, whether it floats). While its player swings on a thread, a PC calls `RingBells` in every picture. The baton's `Order` is for nobody: do not send it. Their picture is still to be written.
- Long Sting (ticket 2j, Item 152) repeats while held. At the blow, give `WorldGuest.Use` the aim or zero for a live Mob thread. Step `LongSting` with visible bodies and send the contacts with `WorldGuest.Hit`. Give a boss and its linked parts the same enemy number. Draw `WorldGuest.Lines` from the accepted hand to `EndOf` for rays 0 to 120 over 0.10 seconds. Draw the marks in `WorldGuest.LineMarks` until `Until` on the Host clock. `Passed` means the sting has already jumped. The Host applies the bonus and directs the Helpers.
- Cold Nose (ticket 2j, 4a and 4b) uses the Button Mice baton and one walking Helper. Report each jump with `WorldHost.See(..., jumped: true)`, even when the centre has barely moved. Draw only its nose for `HelperMood.Hides`. For `Hauls` and `Holds`, draw the Mob named by `HelperState.TakenMob` where the Host puts it. `Climbs` is the trip down a shaft and back. Draw `Carries` as for a Button Mouse. A thread tap drops the cargo and recalls Cold Nose. Its Workbench recipe uses Nine Breaths drops and its card is `item.cold_nose` in `docs/sandbox/words-step-2.md`.
- Button Mice (`Mice`, "Button Mice, exactly" in the same sheet): three `Helper`s of one player. Draw them from `WorldGuest.HelpersOut`, each with its `Number` and what it `Carries`; `Helpers` has only the first. Nobody kicks them. To send a friend something, ask `Mice.FriendAt` (mouse) or `FriendToward` (right stick) while they are out and give the answer to `WorldGuest.Throw`: a free mouse takes it, else it flies as always. What a mouse carries stays in `LooseItems`, at the mouse's Spot: whoever moves or draws loose things leaves alone what `IsCarried`, and some things lie there for one player only (`IsThereFor`). A Helper with somewhere to go besides its fights gets a `HelperErrand`. Their picture is still to be written.
- Bell Pull (`BellPull`, "Bell Pull, exactly" in the same sheet): at the hand's `Blow` make a `BellPull` of it with all that it can hit. `Cord` is where the cord hangs, `Lamps` which lamps strike (a Big Spark's only), and `By(target)` the `Piece` of the `WeaponHit`, or null. With the mouse, the `Size` of the `Blow` is how far the pointer is as a part of its 6 Blocks, at most 1. The others make the same of `WeaponUsed`, for the picture; when `SharedWith` of two players' pulls is not empty, those lamps flash `FlashAfter` the later one. What that flash hurts is the Host's. Its picture is still to be written.
- Under Glass (`UnderGlass`, "Under Glass, exactly" in the same sheet): an ordinary `Shot`, 1 wide for targets (`Power.Round`); where its jar lands and what it rings is the Host's. Whoever moves the Mobs listens to `MobCaught` (stop its attack and its hop; until `MobLetGo` the Host keeps it as it is and lets it sink) and does not take away one that `IsCaught` for being far. The picture knows a caught one by `MobAct.InJar`, and every jar, hats too, from `WorldGuest.Jars`: one hit less is a ring. A thread on a caught Mob drags it: also the Host's, and whom it runs into hears `MobPushed`. Whatever hurts a Mob or a boss on the Host goes through `Hurt`, or it does not ring; `HurtAlone` is for a ring itself. Its picture is still to be written.
- **Camel Spit** (ticket 2j, section 4) uses `CamelSpit.First` on both sides for the first swept contact. Keep one `CamelSpit` in hand, call `Used` on use and draw `IdleAt` once when it gives a friend. The idle picture sends no attack. `WorldHost.Slow` refreshes Slowed. Use `WorldHost.TravelSpeed` for voluntary travel, or pass the Mob state, time and thread hold to `Hopping.Start`. Attacks and pushes keep their own speed.
- **Misled** keeps the impact point on the Mob. Check real targets for range and turns. `MobState.Doing` applies `AttackAim` to warnings and strikes. For attacks that resolve terrain, use that aim before choosing the landing. Keep the warning through release.
- **Camel Spit casts** use `AlongThread` for either size. During travel check `ThreadSpark.Part` and discard a severed cast. Use `ThreadSpark.Struck` at arrival for an attached enemy or the cone. Otherwise launch `CamelSpit.First` with `CamelSpit.AtEnd`. Off the thread use `CamelSpit.InCone` for the Big Spark. Report hits with their contact time. The Host checks them and creates the ice, including on a miss. Supply the equipment discount through `WorldHost.SparkDiscount` and the local forecast through `WorldGuest.SparkDiscount`.
- **Burning** (`Fires`, "Burning, exactly" in `docs/sandbox/weapons-and-rarity.md`), one of the lasting effects in `Lasting`: a `BigSpark` with a `Burn` sets on fire, and `WorldHost.Tick` takes the health. It is no hit; a Mob's is taken off before `MobBurnt`, a boss's own code takes his off at `BossBurnt` (but for Nobody Home, whom the Host drives: there `BossBurnt` only tells, the health is taken already). Water calls `WorldHost.PutOut`. Whoever is Stuck when they are lit burns twice as well. A PC draws it while `MobState.Lasting.Burns(network time)`, a boss's from `WorldGuest.BossFires`. Its picture is still to be written.
- A blow, shot, note or stone that hits a candle's stuck flame, anybody's: the PC says `WorldGuest.HitFlame` and lets it flicker. If somebody is near, the Host flies it (`FlameLeap`) and every PC hears `FlameLeaps` for the picture. It belongs to whoever stuck it, and whoever hit it has helped them.
- **Small thrown things** that a swarm stops: before a `MothFan` or a bee hurts its own player, a PC asks `WorldGuest.StopsLeft`; if there are any, `MothFan.Stops` says which moth (a bee is 0), then `StopShot` instead of `BeHit`. `ShotStopped` tells the Host's game and the others: `MothFan.TakeOut`. A shot counts as small by its `FanShape.Across`, so a new Mob needs no line.
- Great-Uncle Gulp's four are in `docs/sandbox/uncle-weapons.md`. **Stay There** is an ordinary `Shot`; the Host pushes small Mobs (`Mob.IsSmall`) and hangs them on walls by itself. Whoever moves the Mobs listens on `WorldHost` to `MobPushed` (move it as the `MobPush` says, for a hopping one `Hopping.Push`), to `MobHangs` (stop its attack and its hop; until then the Host keeps it as it is) and to `MobLetGo` (it falls, `MobAttack.Stun` with its rest). The picture knows it by `MobAct.OnWall` and `Since`. **Taking a small Mob along** is one rule for every weapon that does it (`WorldHost.Along.cs`): the weapon's Host code calls `TakeAlong`, `CarriesTo` in every step and `LetGoOfTaken`; falling, leaving, a thread's pull, a wall or the time end it by themselves. Whoever moves the Mobs listens to `MobTaken` as to `MobHangs`, and to the same `MobLetGo`; its act is `MobAct.Along`.
- **Thigh Bone** (section 2 of `docs/sandbox/ticket-land-weapons.md`): at `Blow` sample `WorldGuest.OnThread` and send `Use`. Predict each throw with `new ThighBone(blow)`. Call `Step` with the moving hand, check `Meets` from the last step through this one and send simultaneous contacts together with `WorldGuest.BoneHits`. One hit per enemy for the whole throw, including the release sweep. The Host checks the path, counts damaging small hits in `Marks.CountOf(default, player, ItemKind.ThighBone)`, and owns the run back. Draw `WorldGuest.Bones` by player and use. Step flights towards their owner. Where `Carrier` names a Mob, draw the bone on that Mob until the Host removes it. `Opened` gives the end of a successful delivery's bonus.
- **Snow Roller** (`RollerBall`, section 3 of `docs/sandbox/ticket-land-weapons.md`): at the hand's `Blow` a PC makes its own ball with `RollerBall.Thrown` (null: nothing comes of it) and shows that until `WorldGuest.Rollers` has one of this `Use`, or `RollerGone` says that there is none. Everybody asks a ball with network time: `PlaceAt`, `WideAt`, `Carries` (a one-way step while it lies), and `RiderAt` for the Mobs in its `Riders`. In its first run (`Run` 0) its player's PC asks `Meets` in every step and tells each hit once, with that time. Whoever hits one that lies there tells it as a hit on `HitTarget.Roller(number)`: it rolls on, and from then on the Host alone decides whom it hits. Its picture is still to be written.
- **Ten Drops:** after the hand's `Blow`, ask `TenDrops.Aim` once and put the answer into the `Aims` of the `Blow`; `Use` tells them to everybody. Every PC makes a `DropThrow` of it and calls `FlyTo` in every step with what it sees; only the thrower's PC tells the hits (`WorldGuest.Hit`), as they are. No `Shot`. **More drops on a thread:** give `WorldGuest.LitDrops` to `TenDrops.Aim` as `lit`, also for the Big Spark. `WorldHand.Step` tells the Host when Ten Drops comes into or leaves the hand; without a `WorldHand` call `WorldGuest.ReadyDrops` in every step with whether it is in hand. The Host counts the lights and puts them out, and cuts a throw with more drops than it has lit. Draw `LitDrops` lights round the hand of this PC's own player only: nobody is told of a friend's. Its picture is still to be written.
- **Pond on a Stick:** its head is its strength (`PondHead`). The player's PC keeps a `PondShape` and gives `StrengthAt(time)` to the `Blow`. A swing that hit nobody: ask `PondShape.FirstThing`; if it finds something, `Take` its `HeadOf` and call `WorldGuest.TakeShape`; if it is refused, `Lose`. A sticky head makes its target Stuck: whoever moves the Mobs lets one that `IsStuck` attack, but not go, hop or fly on, and a boss does the same after `WorldHost.BossSticks`, which also says which of its bodies (0 is the boss himself). A new Block or object says its `Head` in its line of the table, or it is a Pond. **Springy:** the Host throws a small Mob up and moves it. While `WorldHost.IsSprung(mob)`, whoever moves the Mobs leaves it alone: end its hop, begin no attack. `MobLetGo` says that it is over, also when a thread's pull ends it in the air (then comes `Pulled`): go on from where it is. `MobLifted` and a mummy that winds itself up end it without `MobLetGo`. **Round:** the Host rolls the head off and hits by itself, so send nothing. Draw it from `WorldGuest.PondHeads` by player (its body, and its way from the last Host time at 8 Blocks a second), and that player's stick without a head meanwhile. Their pictures are still to be written.
- **Little Uncle** (a hill, a guard or a bridge; so far a hole for a ball gives a hill): his baton's `Hand` says `Order` when attack was held. If the player points at him (`LittleUncle.IsAt`), send `WorldGuest.Leave(LeftThing.Uncle, ...)` with that Spot and he comes back; otherwise with the one `LittleHole.Where` gives. Every PC has `WorldGuest.Uncles`; `LittleHole.Measure` at `From` gives the hole he fills, for the picture. Whoever moves the Mobs asks `WorldHost.GuardsFor(mob)`, treats each as one more player it sees, and calls `HurtGuard` when an attack hits one; a boss does neither. While `LittleState.CarriesFeet`, the upper side of its `Body` is a Platform for players, each on their own PC, and never for Mobs; no thread holds on it, and the Host lets nobody build in it. When the World closes call `Uncles.Clear`. His picture is still to be written.
- **Conker** (section 6 of `docs/sandbox/ticket-land-weapons.md`): send `WorldGuest.Use` at each `HandEventKind.Blow`, with the same use number, first aim and the event's network time. On `Cast` send `WorldGuest.CastConker` with the release aim, even for a tap. Sample `OnThread` each time. On switching, send `BreakOff`. Predict with `Conker.Held` or `Conker.Thrown`, `PlaceAt` and `Flight`. Pass the moving body for held turns. Propose each direct hit once per turn or throw at the time from `Meets`. Draw the Host's `WorldGuest.Conkers` by player as soon as they arrive. When an `Anchor` appears, call `Hand.Wound` for its use to free the hand. Only the Host deals wound hits. Its picture is still to be written.
- **Icicle** (`Icicle`; `ticket-land-weapons.md`, section 1): give the `Blow` the strength `Icicle.StrengthAt(WorldGuest.Marks, player, time)`, then `WorldGuest.OnThread`, and say `Hit` for each body that `Icicle.Touches`. The Host counts, breaks it off and plants the splinter. `HitMarks` holds counts, splinters and what grows back, for later weapons too: every PC has `WorldGuest.Marks`, for the pictures of the splinters (`SplintersIn`, `Until`) and of the stump. A boss's own code raises only `damage - WorldHost.DrivenIn` at a weak spot, and adds `DrivenIn` after. Its picture is still to be written.
- **The Other Boot** (`OtherBoot`; `docs/sandbox/ticket-boot.md`): at each `Blow` ask `WorldGuest.OnThread`, send `Use`, and say `Hit` once for each body that `OtherBoot.Touches`. `Bounces` says whether the player bounces off a hit. Every accepted kick casts or widens a shadow, whether it hits or not; nothing extra is sent for it. Whoever moves the Mobs hears its small push from `MobPushed`. For the picture go through `WorldGuest.Kickers` and ask `BootsOf(player, network time)`: `Waiting` is the shadow, `Falling` the boot, its sole at `HeightAt`; both can be there at once, and the player's own kicks count in it before the Host has answered. Whom the falling boot hits is the Host's alone (`WorldHost.BootFall.cs`): no PC sends anything of it, and it neither pushes nor pays Light. A calm lost thing under it goes 3 Blocks, like at any blow. `WorldHost.DropsBoot` is its one blow, for *All My Yesterdays*. Its picture is still to be written.
- **Returned Post** (`ticket-postman.md`, section 5): its hit writes an address (`WorldGuest.Marks.AddressesOn`, look at `Until`), and shots of it, of the Springbow and of Stay There turn to it round corners, everybody's. Keep one `ShotsInTheAir` per PC. After the hand's `Blow` and `OnThread` ask its `Ways.Aim`, `Add` a `Shot` of the answer, and only then `Use`. Give `Advance` all that can be hit, in every step, and `Ways.Aim` and `Advance` also `WorldGuest.Objects`, for a shut door is in the way. A shot with `Follows` hits nobody but that one: never ask `Strikes`; when it has ended, tell the Host its `Struck`, if it is the player's own. At `WorldGuest.ShotFliesStraight` `Add` a new `Shot` of that blow. Its picture is still to be written.
- **On a thread** (`ThreadMoves`, `ThreadSpark`; "What the thread does" in `first-weapons.md`): before `Use`, give the `Blow` of Steel or Shot to `WorldGuest.OnThread` with the player's speed, and that of a Spark to `AlongThread` with the end as drawn. If `ThreadSpark.Runs`, draw a light at `Part` of the thread instead of a shot or a line; at 1 say `Hit` for each of `Struck`. For Pocket Candle and Low Note the end stays where it was when the player let go. Camel Spit is cancelled in transit. If the Mob, Boss Part or friend there is gone, the light goes out. A tap on your own Helper is `Pull(ThreadEnd.OnHelper(...))`, never `Hold`.
- Whatever stops a Mob, by any weapon, first asks `WorldHost.MobStops.MayStop` and then says `Stops`.
- A new weapon needs a test that a caller with no input and no weapon in hand starts its blow twice at the same moment and both hit.

### What is worn, and Armour

`docs/sandbox/gear-and-growing.md`. All in `Lantern/Rules`; the game does not use it yet.

- Everything worn, tools too, lies in one list of the bag: `Bag.Gear`, by `WearPlace` (a `WearKind` and a number). A new kind of thing to wear is a number at the end of `WearKind` and the item's `Item.Worn`: no code of its own. The numbers are saved and sent: never change one.
- Ask with `WorldGuest.Wear`, `TakeOff` and `HideWear`, even as a Ghost. An Accessory goes to the first free open place. When all are full, ask the player which to replace. A single copy frees its bag place for the swap. Taking off needs room.
- A character starts with three Accessory places. Check `Bag.IsOpen` for that character. `WearPlace.Fits` allows all seven so a visitor can wear more. Earlier bags open once with up to three different finds on, giving Soft Landing, Parasol Hat and Thumb Skates first choice.
- Draw everybody from `WorldGuest.WornBy(player)`. The Host sends only visible changes in `MessageKind.Worn`. For the owner's gear page read `Bag.Worn` and `Bag.IsHidden`. Hiding stays with the place through a swap. Effects use `Bag.IsWearing`, which includes hidden finds and joined parts.
- For the two costumes read `WorldGuest.CostumesOf(player)` once per picture. Draw one Turnip Grin on the face and one Wooden Head above it, keeping eyes and flame clear. The owner's Gear card takes Mob names from `StillToMeet(shown)` with the same `LandShown` as the picture, refreshed every `LandShown.Every`. `ShoppingSays(shown)` says why there are none: not known yet, no list in this land, or all met. Hidden gear still works. A Ghost has no List.
- Worn finds (3H.2), slices 3 to 5. Dirty Fingernails adds 25 percentage points on loose ground and the two soils. The Host still allows the best ordinary gear and three Spots per swing. Bucket and Spade doubles only a natural, unlent loose Block dug by hand. One More Coat uses the Host clock, halves the final damage rounded up after 20 seconds and starts again on an accepted hurt, losing the last copy or falling. Going home clears digging progress and keeps the Coat clock.
- For the owner's movement call `WorldGuest.LandingJump` once per step after collision, passing a fresh press and any support. Use the returned height once. `KnotSwing` gives the old top of a naturally opened Umbrella Bat for up to half a second by Host time. The real thread has already ended. The Host sends the ending before the new pose so the owner can check the old hook.
- For Hold Your Breath use `WorldHost.PlayersForMobs()`, `OwletSees` and `ThiefIsLit`. For each listener check `WorldGuest.SilentFeet` for steps and landings. Give `Shining` the Host time for Spare Fuse, then use `Outlines` after the light picture updates for the owner's Round Eyes.
- `Armour` has the points of each piece and stage, and what a hit leaves. Say where a hurt comes from with `HurtFrom`, and `NoArmourHelps` where Armour does not count.
- With the whole *Lamplighter's* set a heal near a player's lit lamp costs less. Its price is fixed when it begins; ask `WorldGuest.HealCosts` before showing it.

### The finds of the lands

`docs/sandbox/ticket-land-weapons.md`, section 8. In `Lantern/Rules`; the game does not use them yet. The first three work only while worn, hidden too.

- **Hard Head:** when its player dashes with it on, call `WorldGuest.DashHead` once with a number that rises with each dash of this visit, the Host's time at the start, the middle of the body, the side and the body. The Host sweeps the way (`HardHead.Sweep`) and pushes each small Mob on it up to 3 Blocks, without damage; not one in its warning or attack, nor the Lost Postman while he follows a friend or bows. Whoever moves the Mobs hears `MobPushed`, as for Stay There, and both share the wait between two pushes with The Other Boot.
- **Thumb Skates:** ask `WorldGuest.IsOnIce(body)` in every step for the player's own movement: Ice, Clear Ice and the strips in `WorldGuest.Ice`. It says no while the skates are worn. How far somebody slides is movement, and still to be written.
- **Parasol Hat:** ask `WorldGuest.FallLimit(usual, up, dashing, forced)` for the fastest fall. It is half while up is held in free fall, never in a dash or a forced move.
- **Turnip lamp, Cone lamp and Shade lamp** (`ObjectKind` 41 to 43, `ItemKind` 162 to 164) are lamps in every rule: 12 Blocks of light, warmth, waking, a room's light. A new lamp is an item in `Item.cs` and a line in `ObjectType` with `shines: 12`, `Head` and `IsRoomLight`.
- The finds of the Caverns (Cave lamp, Good Pick Hand) are not built.

### What is used up

Also in `Lantern/Rules`, and not in the game yet (#77).

- A Guest's PC asks with `WorldGuest.UseUp(place, player)`, for whatever is used up by hand. The Host does what it does and takes one away in the same step. A new one is a line in `UsedUp`; only a new kind of effect needs code, in `WorldHost.UsedUp.cs`.
- The button for a potion: `UsedUp.BestHealing(bag)` says which place. `LifeNow.DrinksAgainAt` says until when none works. That wait belongs to the character while the World is open, also after leaving; only `StartAgain` ends it early.

### Objects in the World

Everything that stands in a World and is no Block is a `WorldObject` in its `WorldObjects`: what the World maker set and what players put down. What is true for each kind is in the table in `ObjectType.cs`. The game does not show them yet.

- Only the Host decides: `ObjectHost` for putting down, taking away and doors, `BlockHost` for digging. Give `BlockHost` the objects and the `LooseItems`, or nothing drops.
- `new SavedWorld(id, name, made)` makes a new World with its objects and Plan.
- **A station that grows** (a Forge 2 into a Forge 3): the later kind names the earlier one with `GrownFrom` in `ObjectType` and does all its recipes. Its recipe is asked with `WorldGuest.Make` like any other; it puts nothing into the bag, and the Host grows the nearest such station where it stands.
- A Guest gets the objects with their Chunk. After any change among them, also in a chest, send `WorldObjects.Pack(chunk)` to those who have that Chunk; their PC calls `ArrivedChunks.ReceiveObjects`.
- The numbers behind `ObjectKind` and the bytes of `PackedObjects` are in saved Worlds: add new kinds at the end.
- **Taking from the World** (#83): what a tree, plant, pot, heap, old bed, flat stone or spare flame gives, and how it is taken, is one line for each kind in `Gather.All`. A new plant is a line there, one in `ObjectType` and, if it grows again, one in `Regrowth`. A land's row for its pots and chests is in `Finds.Lands`.
- On a player's PC: `WorldGuest.Gather(spot, body)`, for a tree when `Gather.SecondsToCut` is over, for a pot when a swing meets it. What is used up is gone there at once, and stands again if the Host says no. A tree comes down from the cut upwards. `Found` tells what they got, for showing it only.
- Heaps, old beds, flat stones, spare flames and the Street Lamp in the stone are there for each player once (`ObjectType.IsForEach`): draw them as taken when `WorldGuest.HasTaken` says so.
- A chest that the World maker set has its own contents for everybody: `WorldGuest.OpenChest`, then `ChestAt(spot)`, for every chest. Never read `WorldObject.Chest` for the picture.
- `WorldHost.Tick` lets plants grow again and tells it.
- For an open World make the Host with `new WorldHost(saved)`: with the longer constructor finds, lamps, bosses or plants that nobody gave it are not saved.
- Loose ground (`BlockType.Falls`, so far Rubble): when a Spot becomes empty, `LooseGround.Above` gives the pieces that come down, without changing the World. `LooseFalls` takes the turns on the Host: half a second of dust, then the piece leaves the World, falls, and is written where it lands. `WorldHost` steps it and hears of every Spot that becomes empty through `Changed`; objects say so by themselves when they go. Call `WorldHost.LooseGroundLandsNow` before **every** save, or what is in the air is lost.
- Its picture: `WorldGuest.LooseTrickle` is the half second of dust. Then draw every piece of `WorldGuest.LooseFalls`: its `Blocks`, the lowest first, upwards from `FootOf(number, network time)` in the column `From.X`. Take them from there in every picture: the row where a piece lands changes when somebody digs or builds under it, and a save ends it early. When it is gone from there its Blocks are in the World, or lie as things. Nothing in the air is solid.
- In the way of loose ground: the Host does it all (`WorldHost.InTheWay.cs`). A player hears `Moved` with `MovedWhy.Pushed`, and `WasHurt` by `HurtOf.Host`. Whoever moves the Mobs listens to `MobLifted`: the Mob is on top or beside it already, its leap is over, and it falls if nothing is under it (`Hopping.Put` for a hopping one).
- A new character's bag comes from `Bag.ToStartWith()`. A better tool goes on by itself in `Bag.Add`.

### What is this for?

`docs/sandbox/ticket-ask-crumb.md`, sections 1 to 5. In `Lantern/Rules`; the game does not use it yet.

- `WorldGuest.WhatIsFor(thing, body)` gives the card, a `WhatFor`: numbers and kinds, never words. Each PC makes it alone and nothing is sent. Make it anew when the bag, a chest near, `Known` or `Met` has changed. For a card reached by a name give the `ItemKind`.
- It names only what this character knows; the rest is `Unknown`. `WhatFor.Stronger` in `Makes` is `for.stronger`. `IsForNothing`: Crumb says `crumb.for_nothing`. `StallTakes` (a Claim ticket) is `for.stall_takes` in the row "Somebody wants it".
- Where a thing comes from is `Sources.Of`, read from the tables. A new recipe, Mob, find or thing at the stall is on the cards by itself.

**"What now?"** (the same sheet, sections 6 and 8) is `WorldGuest.Advice`: one `AdviceLine` for the whole World and the open `Rumours`, numbers and never words. The Host works it out once a second and sends it with the welcome and at each change; nobody asks for it.

- **Its places:** a Host that has the whole `SavedWorld` reads from the Plan whether the Belfry and Great-Uncle Gulp's green are in this World, and where the Ringing Wood's and Old Sandglass's ground lie (`AdvicePlaces.Of`). In a World without a Plan, set `WorldHost.AdvicePlaces` before anybody comes in. What is not there is passed over.
- Who stood in one of the two areas once has found it for all: `SavedWorld.Been`, saved.
- A new line or rumour is a number at the end of `AdviceLine` or `Rumour` (never change one), its place in the order in `Advice.Of`, and comes only together with its fight.
- **The conversation** is `WorldGuest.CrumbTalk`, on each PC alone. Show `help.talk` exactly while `MayOpen(body)`; then `Open`, and `Ask` at each "What now?". `Heard` says which answer (kinds, never words), `Number` and `Count` are for the rings. Call `Step(body, Host time)` in every picture while `IsOpen`: it shuts by itself when they are too far away, hit or fallen, and when Crumb falls or is sent home. Then shut list, balloon and card together, without a line.

### A bed of one's own

Rules only (#101, `docs/sandbox/ticket-going-home.md`, slices 7a and 7b). While `WorldGuest.BedAt(body)` gives a bed and they stand still outside build mode, show `help.rest_here`; Interact calls `Rest(body)`. On `RestAnswered` show `bed.mine` for `Rested`, `bed.missing` for `NoBed` and `home.retry` for `Retry`. No night passes and nobody lies down.

`SavedWorld.Beds` keeps, for each character, the bed they rested in last in this World. Touching a bed changes only `Lamps`. The bed may be gone: the Host asks when somebody goes home.

**The *Latchkey*** (slice 8) is an Accessory: whoever wears it, hidden too, goes home to that bed. While `WorldGuest.HomeKey` is true, show `home.key_full` or `home.key_low` until the preview comes. `HomeAnswer` is then `Bed` (`help.bed_filling`) or `MissedBed` (`bed.missed`: no bed there, or no room at either end, so to the last lamp); without the key it is `Lamp`. The hold goes on after each of the three. If the bed, the lamp or the key changes meanwhile, it ends with `Changed`, and only a fresh press leads elsewhere. `HomeSigns` says for each friend whether to draw a small bed or a lamp over them. Falling and coming in always go by `Lamps`.

### Crumb the baker

Rules only (#92, `docs/sandbox/ticket-crumb.md`). Give the Host the whole `SavedWorld`. Its `Residents` keep the last completed step. The rooms alone keep the home and date. `WorldSession` collects `WorldHost.ResidentChanged` requests and saves them together on the first step when all fights have ended and the Saver is free.

Every PC has `WorldGuest.Residents`, even before the ground arrives. Use one `ResidentListener` per listener. Call `Listen` with the Residents' values, listener body and World clock time even when muted. Lean the flame along the returned direction, play the knock at its gain if audible and show `help.knock` on `First`. A stopped figure is the object at its feet. Draw nobody for a pending return or restoration.

Use `WorldGuest.WakeAim(body)` for the cell to point at and `help.wake_thread`. Hold that object with `Hold` and release with `LetGo`. While `Held.IsWake`, show `help.wake` and draw the thread without moving either body. Never swing, attack along it or take a Reel flight. On `WakeNeedsLight`, show `refuse.no_light` for 1. On `BakerWoke`, show `resident.awake` with the rescuer and `crumb.wake`. Only the rescuer gets `BakerFollows` for `resident.follows`. A later join gets none of those lines.

Draw the walking baker at `ResidentState.FeetAt(now)`, the middle of the feet in Blocks at Host time. Hide a fallen baker. On `WorldGuest.BakerWaits`, show `resident.waits` and `resident.waits.do`. Use `crumb.no_room` here. A late join gets the position and step without the arrival lines.

At the lamp the Host chooses a free room, nobody need have read its card. The card of that room says `WaitingResident`. On `WorldGuest.BakerMovedIn`, show `resident.moved_in`; a late join gets no line. The home and its day are in `SavedWorld.Rooms` alone.

On `WorldGuest.BakerFell`, show `resident.fell`. On `BakerSentHome`, show the trip home even if the feet stayed put. Both are events for those present. After a fall the Host uses the World day to return the baker at the next Bright. A boss sends them home at once and keeps them there through the fight. The room and move-in date stay theirs even if only the lamp is safe.

`WorldHost.Counters` uses the live Crumb and Peg. The Host checks the shopkeeper's footing and position on each request. Each Resident waits to walk until their last customer closes or disconnects. `ResidentBusy` can give other reasons to wait.

Before the first step from the lamp to a room, each Resident waits up to ten Host seconds for standing players within three Blocks, middle to middle (#100, slice 6 and #99, slice 2). The door card already says who is coming. The first tick without a reader ends the wait. A different room or the last shop closing starts a fresh wait. Reading needs no message. The wait stays out of the save.

Report actual damage without a fall through `WorldHost.ResidentHurt`. No step 2 attack hurts Crumb. A fall or a boss sending Crumb home closes every customer's shop before `ResidentUnavailable` tells conversations to end. If the counter disappears, the next check closes all its shops.

### Peg the carpenter

For the Buy tab use `WorldGuest.Counter.Offers` in order (#99, slice 3). While `BuyOnly` is true, show only that tab and always show `FooterKey` (`shop.peg_only_sells`). Peg has no daily limit. Opening Peg's shop hides Crumb's receipts and their minute runs on. Count down `SecondsLeft` locally from the last Counter. Only reopening Crumb's shop within that minute (including the last instant) keeps the rows.

Rules only (#99, `docs/sandbox/ticket-peg.md`, slice 1). Use the same listener, aim, thread and `FeetAt(now)` for both Residents. Peg has separate `PegWoke` (`resident.awake` and `peg.wake`), `PegFollows`, `PegWaits`, `PegMovedIn`, `PegFell` and `PegSentHome` events. Draw one figure per kind. Only interpolate a step with a `Next`. On the first journey Peg can appear by the lamp after ten seconds out of sight. That arrival has no line.

`WorldGuest.Quests` arrives after the players' lives. Count down the warm seconds locally. Only `QuestDone` carries a player's reward and who finished the Quest. The marked Spot is the door Peg came in by and is saved with the World.

The first part of slice 4 adds `Bun` and `ColdBun` to the Rules. Crumb does not give one out yet. Both go to the quick bar first. Use `Item.IsBun` for `refuse.bun_chest` when either end of an exchange would put one in a chest. Crumb refuses both with `NoSale.Quest`. Keep the full bag in messages. Only disk copies omit the bun, including visits and loose things on mice. Entering clears an old bun after choosing the bag and before settling what is owed. Leaving clears it from the bag and the player's mice.

### The Night of Lost Things

Rules only (#98, `docs/sandbox/ticket-night-of-lost-things.md`, slices 1 and 2). `WorldGuest.Night` holds the phase, the plot, the goal and the live twins, `NightNoticed` the lines that are said once. Twins come ten times a second while you are within 100 Blocks, so draw between two places. Both of a pair have the same `Stitch` (0 to 4). `CrossAt` is a time on the Host's clock, 0 while it stands still. A Glove that touches you sets `IsGloveSlowed`: multiply the walking speed by `MoveSpeedScale`.

Moving them (slice 3): tell a blow on a calm one as a hit on `HitTarget.LostThing(id)`: it is shoved, never hurt. `Hold`, `LetGo` and `Pull` take `ThreadEnd.OnLostThing(id)`; the Host moves the twin, nobody swings from it. Before a hold look at `NightTwin.HeldBy`: if it is somebody else, show `refuse.twin_held` (null is nobody, for the first player's number is 0). While `WaitingUntil` (Host time) is not over it stands and looks round. When a pair is found, both are gone from the next state and `PairsScored` has grown; everybody's Claim tickets come as `WorldGuest.Got` with Mob number 0. At `NightGoalReached` ring the stall's bell once and let every twin that nobody holds bow for a second: the Host makes them stand. The Host's game hears `WorldHost.PairScored`. `ClearNightPair` is for tests.

Cross ones (slice 4): a Boot or Umbrella whose time is up is a Mob. `NightTwin.Mood` says so and `MobId` names it in `WorldGuest.Mobs`: draw that Mob, with the twin's `Stitch`. In the last 8 seconds before `CrossAt` show the sign. After each `Tick` call `StepCross` with the shared `AttackTurns`; the Host moves them, so leave them out of whatever else moves Mobs or takes far ones away (`IsCrossTwin`). On a player's own PC ask `CrossBoot.Hits` or `CrossUmbrella.Hits` in every step, say `BeHit` once, and move a kicked player by `CrossBoot.Push`. Draw the dive with `CrossUmbrella.At`. A tap of the thread in the boot's warning trips it. A beaten one leaves `Mobs` and lies there until `CalmedUntil` (`TwinMood.Calmed`); nothing touches it. The Host itself rolls The Other Boot at a Cross Boot's first defeat in the Night (`MobDrops.CalmedBoot`), once for each who took part; a win comes as `WorldGuest.Got` with its Mob number. `WorldHost.CrossBootCalmed` says it to the game afterwards. Their pictures are still to be written.

The stall (slice 5): show its page while `Night.Phase` is `Open`, from `Stall.IsNear` until `Stall.HasLeft` or dawn; the Host has no open page. `Stall.Stock` has its three places, with The Other Boot in the middle; one that is not `IsOnSale` is "soon". Buy with `WorldGuest.BuyStall(kind, body)`. Claim tickets are counted in the bag alone, favourites too. The line with the stall's side shows while `Night.ShowsStart(now)` (Host time), also for whoever joins; not in a World that was opened again.

For what comes with it (slice 6), on the Host: `WorldHost.IsNightRunning`, `StallPlot`, `PairScored` and `CrossBootCalmed`; `Night.WillRunTonight(clock)` in the Bright, from its first `Tick` on; `Night.FirstNightDone`; `Night.OpenedAt` by the Host's clock, null in a World that was opened since. The numbers in `PairScored` can be those of somebody who has just left.

### Light in the World

`Light` (`Lantern/Rules`) works out how bright each Spot of a rectangle is, for the picture. It is not the Light a Lantern Spirit spends. The game does not show it yet.

- Every PC works it out for itself; it is never sent. Keep one `Light` for each rectangle looked at and call `Update` with the rectangle, every `LightSource` and how far daylight reaches (`Light.DaylightInTheBright` or `DaylightInTheDim`). It sees what was dug or placed by itself, and returns the rectangle to draw again.
- Give it `skyFrom`, the lowest row of open sky (`World.SkyFrom`, set by the World maker, saved, and sent to a Guest with `World.PackFacts`), or a back wall missing deep down lets daylight in.
- For drawing, take lamps and daylight apart: `LampsAt` and `DaylightAt`, the second divided by `OpenSky` when that is not 0. How the two become one colour is in `docs/sandbox/look.md`, "How bright a picture is shown". `light[spot]` is the stronger of the two, for rules.
- How far things shine is in `LightSource` and `Light`. A lamp's 12 Blocks is decided, and it is the same in the Dim; the rest are guesses until somebody sees them on a screen.
- Where Mobs may appear goes by the distance to lit lamps, not by brightness.
- How to time it: the top of `LightSpeedTests`.

### The Bright and the Dim

A World's hour is a `WorldClock` (`Lantern/Rules`). The one of the open World is `SavedWorld.Clock`, saved with it. The game does not use it yet, and it is not sent yet.

- The Host's clock counts: `Passes` in every picture, with the seconds times `WorldClock.Speed` (faster while all lie in beds). A Guest's PC makes its own from the Host's `Time` and lets it pass. `Time` is all there is to save or send.
- `Daylight` goes to `Light.Update`, `Dimness` to the picture's colour of day (`docs/sandbox/look.md`). For whoever stands on the surface give `SurfacePlace` and `Dimness` to `PlayerThere`, and both to `Mob.MayComeIn` for a Spot on the surface: the Dim's Mobs come little by little. Who is underground or deep is still the caller's to say; leave `Dimness` out there.

### Mobs in the rules

The first six Mobs, so far without a picture. The Host's, all in `Lantern/Rules`.

- `Mob` holds the numbers of the sheets; a test reads them there.
- `MobWalking.Way` looks 32 Blocks to each side and 20 up and down. Ask it when a Mob has finished a step, its player's Spot changed or a Chunk near it changed, never every frame; digging then counts at once. No chance and no clock in it.
- `MobSpawning` says where and how many, `SpawnClock` when, `MobPatience` when it goes, `StillWatch` who stands still. `PipeMouths` moves the Downpipe: take its mouths from `GroupsIn`, and while it leans out use `LeaningOut` for what can be hit and as one of the others in `Placing`.
- `AttackTurns`: at most 3 attack one player. `TakingPart`, then `MobDrops.Roll(kind, ...)` once for each who did.
- To look for players give a `SeenPlayer` for each. `MobAttack` times warning, danger and rest. Silt Diver: `SiltDiver.Swim` with a `DigHearing`, `BurstsAt`, then a `Burst`. Moth Lamp: `MothLamp.Brightest`, `MobFloating.Way`, `MayPour`, then a `MothFan`.
- An attack is a shape with numbers (`AttackShape`), named in the Mob's line: `BurstShape` (`Burst`), `FanShape` (`MothFan`), `RushShape` (`Rush`) and `LeapShape` (`Leap`). `MobAttack.Of` takes its times from both. A `Rush` lasts until it ends: then call `MobAttack.Over` with `Rest`, or `RestAfterWall` unless it ran its whole way. One shot and reach are not built.
- Button Thief: a `ThiefMind` for each, `ButtonThief.IsLit`, `MobWalking.Away`, and one `Thefts` for the World. What a thief holds is in its owner's `Owed`, so it is saved, and `Leave` gives it back by itself: after that `Thefts.Holds` says no, and the thief's `ThiefMind` needs `GaveBack`.
- A Moth Lamp, a Button Thief and a Crowcoat are of the dark: ask `Mob.MayComeIn` with the place of the Spot before one appears.

### Things that hop, and the Gulp

`docs/sandbox/meadow-mobs.md`. The Host's, all in `Lantern/Rules`; the game does not use them yet.

- A Mob hops if its line in `Mob` has `MobMoves.Hops` and a `HopShape`; it may be at most 1 high. Keep one `Hopping` for each: when `IsReady`, ask `MobWalking.Way` or `Away` and `Start` the hop there. `Push` and `Put` end a hop.
- Say a hop with `Doing(MobAct.Hops, now, landing)`. `Hop.Of(world, mob)` is that hop on every PC. If anything ends it early (`HopStep.Stopped`, a push, a pull), say a new act at once, or the others go on drawing the old one.
- A `Leap` is an attack for any Mob whose line has a `LeapShape`: `MayBegin` before the warning, `Target` at its end, `TryHit` after each `Passes`, then `MobAttack.Over`.
- `Temper` is for every Mob that is calm until it is hit.
- `GulpInside` says what a Gulp ate and what that changes. Its number (`Swallowed`) is sent: never change one, and add new ones at the end. A Gulp is never empty: `new MobState(..., GulpInside.Draw(rolls))`. Beehive: `WorldHost.LetBeesOut` at each hit that does not beat it, `BeesPass` in every step. The Host runs the gate by itself (`WorldHost.Gates.cs`): set `WorldHost.IsCross` from the Mob's `Temper`, or a hurt one is cross. It guards the side that the Gulp faces when it comes. For the picture, `MobState.GateGuardsRight` and `GateTurnsSince` (Host time, 0: still; back to 0 on the same side: the turn was called off).
- `WorldGuest.MobHit` tells everybody who knows a Mob of each blow at it, anybody's: the side, and whether the gate stopped it. Draw sparks and clank from it, not from `HitAnswered`; burning sends none. A new way to hurt a Mob asks `Stopped` before and gives `Hurt` its `origin`.
- Lucky Gulp: one `LuckyRun` for each. When `Hopped` says yes, call `WorldHost.DropCoin`; give `CoinsLeft` to `MobBeaten` as its trail. Call `TouchCoins` for every player who stands, never for a Ghost.
- What a Mob drops comes from `MobDrops.Roll`, not from `LinesOf` alone.

### The Hill Ram, the Crowcoat and the Chimney Mole

`docs/sandbox/meadow-mobs.md`. The Host's, all in `Lantern/Rules`; the game does not use them yet.

- Each new rule of theirs is data in its line of `Mob`. `MobLists.Draw` wants `WorldClock.Time`: no Mole before the first Dim.
- Hill Ram: `new Temper(inTheDark, mob.StampsFor)`, and say `MobAct.Stamps` while `IsStamping`. Run it with `new Rush(mob, body, right)`, so that its oak needs room, then `MobAttack.Over(mob.RestAfter(end))`; after a wall `WorldHost.ShakeOak`. `Rush.Meets` another ram: `MobAttack.Stun` both. Weapons ask for its weak back by themselves; anything else that hurts it goes through `Mob.DamageFrom`.
- Crowcoat: a `CoatMind` for each, `Passes` in every step with `ButtonThief.IsLit` and `CoatMind.GoesFor`. Say `MobAct.Thing` while it `Hangs` (no weapon hits a `Thing`, a `Hidden` one, or a digger in its ground) and `Frozen` while `IsStiff`, and let it act only when `MayAct`. Make its `Swing` when the warning begins. Give `MobSpawning.MayAppear` the other coats as `alike`.
- Chimney Mole: call `SiltDiver` with its line as digger, and `held: true` while a thread is on it. `SiltDiver.Chimney` draws its pipe on every PC. In the ground, say `MobAct.Hidden` while that is null and `Goes` while it shows: only then can a thread hold it (`WorldHost.CanBeHeld`). It digs meadow soil too. Its burst is `new Burst(world, at, (BurstShape)mob.Attack)`; lit on top, `MobAttack.Dazzle(mob.Dazzled)`.
- A `DragOut` for each Mob that digs: `Tapped` at a tap (then `ComesUpAt`), `Burst` at each burst, `KeptUp` when its rest is over.

### The Sand Gulp

`docs/sandbox/first-lands-mobs.md`. In `Lantern/Rules`; the game does not use it yet. It hops and leaps as the Gulp, and `Swallowed` is `Nothing`.

- `WorldHost` does its running apart by itself, at each hit. Whoever moves the Mobs listens to `MobRunsApart` (end its attack and its hop; at `MobStruck` do not push one that is a `MobAct.Flag` or `BuildsUp`), `MobBuildsUp` (its `Hopping` goes on from where it is now; move it only if it falls, is pushed or pulled) and `MobIsWhole` (no rest: its next warning may begin at once).
- While it is a `Flag` nothing hits it, and the shots of every PC fly through. Its `AimX` and `AimY` say where it comes up. Its picture is still to be written.

### The Lost Postman

Rules only (#96, `docs/sandbox/ticket-postman.md`, slices 1 to 4). Whoever moves the Mobs starts his throw with `LostPostman.StartThrow`. On a player's PC draw the three with `LostPostman.Letters` and give its `Passes` `WorldGuest.Objects`, for a shut door stops them, say a hit with `HurtBy.Letter` and a letter that a swing or shot met with `WorldGuest.ReturnLetter`.

- **A letter with a door** is `WorldGuest.LostLetters`, by his number: `At` while it `Lies`, `Carrier`, `Door` (its lower left Spot; 2 wide, 3 high) and `Until` by the Host's clock. He may be gone while it is still carried. Show `help.letter_take` while `LetterToTake(body)` gives one, and take it with `TakeLetter`; E first hands Peg the bun, then takes the letter. No button hands it in: the Host sees the body in the door.
- `LetterEnded` says how it ended, `HandedIn` (`letter.thanks` for whoever got something) or `Lost` (`letter.back` for whoever carried it: that is still in the last `LostLetters`, so keep it). Never guess it from the clock. The things come as `Got` with his number. At `PostmanFollows` show `letter.friend` for 5 seconds, and take it away when he no longer follows.
- **The Host moves him** while his act is `Follows` or `Bows`: whoever moves the Mobs ends his attack and leaves him alone. What fights by itself asks `WhatHelpersSee`, which leaves him out. A player's blow ends the peace. He goes with `MobEnd.Thanked`.
- At dawn say `MobTakenAway`: a carried letter counts on, one that lies there is lost. The Host's game hears `LetterHandedIn` (his number, then the carrier). Whoever carries one cannot go home (`HomeResult.Letter`: show `home.letter`). Nothing of it is saved.
- **The map letter** is read with `UseUp`. `WorldGuest.NamedChest` is the chest to mark, for this player alone, null for none; it is saved with the World. At `ChestNamed` show `letter.named`; whoever comes back gets no line. At `NotNeeded` show `refuse.letter_named` if one is named, else `refuse.letter_none`.
- **He comes** only in the Night of Lost Things, and the Host adds him by itself (`WorldHost.NightPostman.cs`; when, to whom and where: `NightPostman`). Move him and time his throws like any Mob, and say `MobBeaten` or `MobTakenAway` when he is done: 45 seconds later the next may come. He is in no list of `MobLists`; when a land gets him, that needs no change here. At dawn the Host takes him away, so draw him walking off at `MobGone` with `MobEnd.TakenAway`. He takes nobody's place: count the others with `WorldHost.ForSpawn`.
- His pictures are still to be written.

### Four-Hump

Rules only (#87, `docs/sandbox/first-lands-mobs.md`). When the rare day draw gives Four-Hump, call `WorldHost.TryFourHump` with the lower left Spot, the players, lit lamps and the World's clock. Zero means the spawn failed. `WorldHost.Tick` moves it and tries the two ordinary encounters. It needs no attack turn. Its aim is the water. At `WorldGuest.MobGone`, draw a dune for `MobAct.Thing` and water for a trip that reached its aim. Neither changes the ground.

- Use `new WorldHost(saved)` to keep personal chests across saves. `WorldGuest.PersonalChests` gives this character's addresses and Spots. Two trips can finish at the same Spot. Open by address with `OpenPersonal`, read `PersonalChest` and take a slot with `TakePersonal`. Close the view when its address disappears. Nothing can be put in or used from there for crafting.

### Pantomime Camel

Rules only (#87, `docs/sandbox/first-lands-mobs.md`). Call `StepCamels` after each Host tick with the shared `AttackTurns`. The Host owns the warning, loop, capture, two kick strips and the one hit per player. Draw from `Camel.Mouth` to the warned aim, then to the player named by `WorldGuest.CaughtBy`. `Camel.Kick` gives the strips.
- A split retires the old number. For each new number read `MobState.Form` and use `Line` for its current size and movement. Only the front casts and only the back kicks. Give `WorldHost.ForSpawn` to `MobSpawning.MayAppear` to count the pair once near each player. Report a departure through `MobTakenAway` so the other half cannot pay out alone.
- While caught, feed the owner's body, network time, step in seconds and dash to `WorldGuest.StepNoose`. Use its returned body. Keep aim, attacks and dash available. Jump alone does nothing. A dash lets go locally before the Host hears.
- For blows and shots use `Camel.Touches`. Give it the captive's body only for a friend. Tap `ThreadEnd.OnCamelHead` on `Camel.Head` while tight. Use the card `item.camel_spit` in the step 2 words. Its weapon rules come with #91.

### Kind Shade

The bird and the Parasol Hat in `docs/sandbox/first-lands-mobs.md` (#87) are rules only. For the day draw use the ordinary spawning checks, with other birds as `alike`. After each Host tick call `StepShades` with the shared `AttackTurns`. The Host looks at the players it sees, flies to a landing (`Flies`), walks, heals, warns and deals the one beak hit. Nobody sends a second hit for it.

- Draw the full `KindShade.Beak` while it warns. The head is down during `Rests`. For hits use `KindShade.Part` (0 head, 1 left leg, 2 right leg) and `KindShade.Touches` once per blow. The skin stops nothing. Only the Host doubles the damage.
- On the owner's PC use `WorldGuest.FallLimit` for the maximum downward speed. The hat must be worn. Heat and the movement wiring come later.

### Nobody's Tracks

The pack in `docs/sandbox/first-lands-mobs.md`, for the Host. The game does not use it yet.

- For this draw call `WorldHost.TryTracks` with three proposed Spots, the players and lit lamps. It adds all three or none. Never add a single trail. The fourth set of prints is a drawing only.
- After each `Tick` call `StepTracks` once with the players as `SeenPlayer`s and the shared `AttackTurns`. The Host moves the pack. `Hidden` means harmless footprints here. Draw the body from `Warns` through `Rests`. A pull may move it as usual.
- On hearing `Strikes`, keep one `TrackLeap` for that strike, also when joining late. Draw `At` and check `TryHit` with seconds since `MobState.Since`. Stop at the end of the strike. Only the third defeat adds the pack reward. Use `MobTakenAway` for a departure.

### Loose End

The rules are in `docs/sandbox/first-lands-mobs.md`. The game does not use them yet.

- Make an `Arm` once at the warning. Draw `Warned` at `Height`. During the strike, give `Reach` and `TryHit` the seconds since it began. Use `MobState.Line` for the rest after it loses an arm.
- For a tap on `LooseEnd.Tip`, use `WorldGuest.Pull(ThreadEnd.OnLooseEnd(id), body)`. For a hold use the body as usual. The Host times `MobAct.Spins`. End the attack and let it fall if its ground goes.
- At `MobAct.WoundPot` the same Mob has a new body. On the Host keep one `WoundPot`, pass its `Step` to `MobsThere.Set` and call `Put` after a pull or push. Draw the hop with `Hop.Of` while `AimX` is nonzero. On `WorldGuest.PotLanded` move a standing player on their own PC by `WoundPot.Push`, stopping at a wall.

### The traps: Pin organ and Trip thread

The first traps of step 3 (#97; `docs/sandbox/step-3-numbers.md`, 3C), in `Lantern/Rules`. No World has one yet, and they have no picture.

- A World's traps are `SavedWorld.Traps` (`WorldTraps`): `AddOrgan` (tied to a thread or alone) and `AddThread`. They are saved with it, and everybody who is there or joins hears of each. `WorldHost` steps them; nothing else does.
- A thread with its organs runs only while all of it is within 2 Chunks of some player, and its time with it. At most 12 organs turn or fire at once; the rest wait in a saved queue. A trap goes with the Block that it stands on.
- **On a player's PC** call `WorldGuest.SweepTraps` in every step, with where they were and are and the Host's time then and now, and `BeHit` at once for each pin that it gives, unless nothing hurts them yet. It says a crossed thread by itself. Somebody who was put somewhere (a lamp, a door, a load) was there all along: give the same place twice.
- The player's PC says that a pin hit; the Host checks that it can be, and takes Armour off once. A pin that one player claimed hits no other. Mobs cross threads and are hit on the Host alone; a trap counts as nobody's hit.
- `WorldGuest.Traps` is for the picture: `PinAt` says where a pin is.
- `PinOrgan` is the one organ: its `Passes` takes a `TrapBody` for all that is near. A pin's `Hits` damage is final, with Armour and the cap of 60 hundredths in it. `PinOrganState` refuses damaged values with an `ArgumentException`; `WorldTraps.Unpack` then puts a new, idle organ there, so that the World still opens.

### Rooms

`docs/sandbox/ticket-rooms.md`. In `Lantern/Rules`; the game does not use it yet.

- `RoomCheck.FromDoor(world, objects, door, playerX, isBossPlace)` looks at the World as it is now and gives a `FoundRoom`: its `Report` says which of the eight things are right, the nearest gap and the nearest missing back wall, never words. It is the Host's, for a Guest's PC does not have the whole World.
- Who lives where is `SavedWorld.Rooms` (`WorldRooms`), saved with the World: `Assign`, `Vacate`, `HomeOf`, `ReportFor` and `IsFreeRoom` with the door and where the player stands. Ask through it and not through `RoomCheck`, or nobody lives there. The day somebody moves in is the World's own. The numbers of `ResidentKind` are saved: never change one.
- A room is looked at again only after something changed near it. `WorldHost` says so for every Block (`Changed`), back wall and `BossKeeps`; of objects `WorldRooms` hears by itself.
- **The card of a door,** on a player's PC: `WorldGuest.WatchDoor(spot, body)`, then show `DoorSays` in every picture (null: no answer yet), and `StopWatching(body)`. Shut the card when `IsDoorWatched` says no: its door is gone, or the Host would not look at it. The card keeps its side of the door while the player walks. It needs no message of its own from the game. Its picture is still to be written.
- A new lamp, table or chair counts when its line in `ObjectType` says `IsRoomLight`, `IsRoomTable` or `IsRoomChair`.
- A door closes a room open or shut, and so does a Platform; a Block that is switched off does not.

### Which land a place is

`docs/sandbox/lands.md`, "Which land a place is" and "Which Mobs come there". All in `Lantern/Rules`; the game does not use it yet.

- A new land is a number at the end of `LandKind`, a line in `LandTable.Real` (its line, how many are needed, which Blocks and objects count) and, for its Mobs, a list in `MobLists.Real`. No code. The numbers of `LandKind` are saved and sent: never change one.
- No land is ever sent. `LandTable.Real.At(world, objects, spot)` counts it afresh, for whatever the Host decides: a Mob by the Spot where it appears, a fish by the float. For picture, sky and music each PC has one `LandShown` for its player: call `Look` every `LandShown.Every` seconds; null means that the picture waits. On a Guest's PC give it `WorldGuest.Ground`.
- An evil lies on top of a land: `LandHere` has both.
- The World maker sets `World.LowestGround` and the fixed places (`World.Fix`) before anybody comes in; a Guest hears them only then. What lies high up or deep down, such as islands, is a fixed place across the whole width; a smaller one inside it wins. Today's Worlds and all older files are the Sunk City everywhere.
- At each try of `SpawnClock`: take a Spot, `MobLists.Real.Draw(...)` with its land and `MobLists.TimeAt`, then `Mob.MayComeIn` and `MobSpawning.MayAppear` for the Mob that was drawn. If it cannot come, call `FoundNoPlace`; the next try draws anew.

### Falling in a World of Blocks

The rules of [falling](docs/sandbox/modes-and-together.md#2-falling) in `Lantern.Rules`, for the Host. The game does not use them yet; Falling and getting up, above, is what it does today.

- When somebody touches a lamp or bed, call `SavedWorld.Lamps.Touch`; it says no if it does not count. It is saved with the World. `Waking.Place` with `Lamps.Of(character)` says where they wake.
- `Falling.BecomesGhost` when somebody falls, `Falling.GhostGoesToItsLamp` while they are a Ghost, `Falling.PlaysAgain` for the wait and Jump.
- `GhostFloat.Move` in every step on the Ghost's own PC, with the nearest friend who stands.
- `GettingUp.Place` needs the friend's last safe ground. On a Guest's PC give it `ArrivedChunks.IsUnknown`.
- Both places come from `Footing`: room for the body, no drop deeper than 3 Blocks, and a way on by walking or digging.

### The thread on Blocks

Which Block the Tether takes is decided in `Lantern.Rules` (`docs/sandbox/world.md`, Which Block it takes). The World rules and messages are there. Wiring them into Unity is still ahead (S2).

- Keep one `ThreadHand` for the local player, including the Host's. Before each movement step (50 a second), call `Step` with the buttons, body and friends as seen here. `AimX` and `AimY` are a direction from the player. Set `Pointed` for mouse or right stick. `Controlled` means another move has control, never the swing itself.
- Show `Aimed` before a press and `Refusal` at `RefusedAt` on `Refused`. The hand calls `WorldGuest` itself. It uses `ThreadAim` for Blocks and the hook preference. `WorldHost` asks `ThreadHost.Decide` for every Block hold.
- On `TookHold`, swing only if `Swings`, using `Length` and the point (`X`, `Y`). For a friend feed that point through the existing moving tie point. A Ghost gives no swing. Draw other players' threads from `WorldGuest.Threads`.
- On an ending, `Swung` says whether movement had the thread's control. Keep the speed on release or loss, use the existing jump and dash exits, and call `Drop` on takeover or teleport. A wall across a tied thread leaves it tied. Losing the anchor releases it without a tap.
- `CellCast.First` is what a circle meets on its way through the cells: the thread's clear view, and the way of a shot.

### The Reel

`docs/sandbox/world.md`, "The Reel (step 2)". In `Lantern/Rules`; the flight itself, its picture and its sounds are still to be written.

- Only on the owner's PC, and only if `SavedCharacter.HasReel`: ask it where the flight begins. No message of its own: the Host hears what the thread holds, as for a swing. Never look into `BossGifts.Given` for it.
- Let go of the Tether: if `Reel.IsTap(heldFor)` and `ReelTurns.MayFly(end)`, `Reel.To` gives the flight, or null: then the tap does what it does without the Reel. Then `ReelTurns.Flies`. Not while healing, fallen or snared.
- In every step `Moves` is the speed; slide along what is in the way. Over when `IsThere` or `IsTimeUp`, or by a jump, a dash, a hit: ask `Hop(why, across)`. After the hop at a wall ask `Carries` in every step until they land.
- Keep one `ReelTurns` for the player: `Swings` when they hold on to something, `Lands` when they stand, are put somewhere or fall.
- **Who gets it:** everybody in `WorldHost.GivePrize(Hush.Prize, ...)`, at every win; and whoever touches Old Hush's memory lamp (`ObjectKind.MemoryLamp`), which the Host sees by itself. At each win say `WorldBosses.IsBeaten`, then `WorldHost.HushLeavesHisLamp(hall)` in the same step. A World in which he was beaten before gets the lamp when it is opened.
- A new weapon of Old Hush is one more in `Hush.Prize`; a test asks for it as soon as its Item is there. What a boss gives that is in no bag is `BossPrize.Remembered`.

### Great-Uncle Gulp

`docs/sandbox/boss-fights.md`, ticket #74. The Host's, in `Lantern/Rules`; so far which shape a hole gives him, his attacks as shapes, when he does what to whom, what is pulled out of him, his place, how he is woken, how he goes about and how he swallows somebody; not yet his gifts, and that the World remembers him.

- When his wave arrives, ask `UncleMould.Of` once and keep the answer: `Shape`, `HasNotch`, and in `Holes` where he climbs out. It reads the Blocks of that moment. Give it his green, the row of the grass, the first column the wave runs over and how many it runs.
- The numbers of `UncleShape` and `UncleMove` will be sent: never change one.
- An attack of any boss is a `BossStrike`: every PC makes it once from its own World when the warning begins, draws `Warned`, and hurts its own player by `Hurting(time)`. The Host breaks what `Shattered` names. A new one goes through `Strikes.WhatHurtsWasWarnedAndWhatIsWarnedHurts` in the tests.
- His are `UncleFlop` (`.Little` for one of three), `UnclePips`, `UnclePour`, `UncleFall.Topple` and `.Clap`, `UncleRoll`, and `UncleBite`, on an `UncleGreen`; the numbers are in `Uncle`. At `UnclePour.Arrives` the Host asks `UnclePour.Shape` anew, and that is his next shape: keep `UncleForm.Of` it, and give the hole he then stands in as a tower or pancake to the next Pour (`UncleForm.Leaves`), for which it does not count. While he sets he is `UncleMould.Heaps`. While he stands in a hole, say `WorldHost.BossFills` with its `Area`, so that nobody builds into it; when he leaves it, say it with nothing. When the bite is due, the Host takes `UncleBite.Eaten` out of the World; it gives nothing.
- `UncleChooser` says what he does next: `Begin` when he wakes, `Next` in every step, `Over` when an attack is over with its Open time (`BossStrike.Length`; not for a little flop; with `UncleFall.HasTurned`), `Becomes` when he has climbed out. A Pour for nobody goes to his bed.
- Say each attack to the Guests with `WorldHost.BossAttacks` and `UncleOrders.Details`; the Host and every Guest make it with `UncleOrders.Strike`. Every order also says how he looks (`UncleForm`); `UncleForm.Middle` is where his box stands. A boss has one attack at a time: the next order ends the one before on every PC, so send it only when nothing of that one hurts any more.
- `UncleHealth` is his health, as one or as three, and the bulge: `Passes` in every step with the threads on it, `Hurt` for each blow, `Pours` when the wave begins and `Stops` when it stops, `ComesOutAsThree`. Only while `Bulge` says so there is one, and every thread on it lets go when it is gone. At `CameOut` give `LastOut` to `UncleThings.ComesOut`.
- **He is woken** through `UnclePond`: `Eats` in every step while he sleeps; it eats what players threw in, on the day of `SavedWorld.Clock`. True, or a blow on the pond while `IsFed`: `BossFight.Begin` for those near (`UncleGreen.IsNear`). `IsBeaten` when he is, true at his first win in this World.
- **His place:** say `WorldHost.BossKeeps` with `UncleGreen.Pond` once, and `BossFightsOn` with `UncleGreen.Ground` each time he wakes, before `SetBoss`. A friend joins (`BossNews.Joined`): `UncleHealth.Grows`. When he is beaten, all that is still `Inside` comes out; at his first win in this World then say `WorldHost.BossLeaves` for each of `UncleThings.Stay`, in the same step as `IsBeaten`: boat and apple tree stand there as objects once the ground is back. Give `Uncle.Swallows` to `BossFightsOn`: what of them stands on his green when he wakes is gone until the fight is over.
- **On his way:** in his rests ask `UncleChooser.HopsFor`, then `UncleWalk.Hop` says where to; out of a hole `UncleWalk.OutOf`. Both are orders like his attacks (`UncleMove.Hop` and `ClimbsOut`, made with `UncleOrders.Walks`) and hurt nobody.
- **Slurp:** each PC moves its own player, if they are no Ghost, by `UncleSlurp.Draws`, until somebody is in him; not with `AddVelocity` while it gives 0. The Host keeps one `UncleBelly` for each: `Swallows` in every step names who goes in, then `WorldHost.Snare` and `Uncle.SlurpDamage`; `Spits`: `EndSnare`; at `SnareOver` `IsOut`; `IsOver`: `UncleChooser.Over`. A blow from in there: `Hurt(..., isFromInside: true)`; nothing else hurts them.
- Whoever is in him is snared by boss `Uncle.Number`: their PC puts them into `UncleSlurp.Bubble`, lets them move there, calls `WorldGuest.JumpsOut` at a jump (not at a dash, nor when it moves them there), and at `SnareEnd.TimeUp` lets them fly `Uncle.SpitsHigh` high to `SpitsTo`; that fall never hurts.
- **Falling with him:** the `Place` of his `BossState` is `UncleGreen.Ground`, so that whoever falls in a hole is in his fight. Whoever falls inside him is out (`SnareEnd.Over`: their PC does not let them fly), and nobody who has fallen goes in: `Snare` says no, then call `IsOut`. The Host counts no hit on whoever is in him.
- **Weapons on him:** `SeeBoss` with his box, or the pond's while he sleeps, and `BossStruck` gives each blow to `UncleHealth.Hurt`; `isFromInside` if `SnareOf` names that player. His three little ones, the bulge and what lies on the green are his `BossPart`s: say all of them with `WorldHost.SetBossParts` at every change, and where each that can be hit is with `SeeBossPart`: a bulge with `partOf`, the number of its body (0 is he himself), so that one blow hurts one of the two, and with `holdsThread`: `HoldersOf(ThreadEnd.OnBossPart(boss, number))` are those whose thread is on it, and all let go when the part is gone. Then `BossStruck` hears which one from `HitTarget.Part`, and every PC has `WorldGuest.PartsOf`. Never send a movement this way: that is an order. No blow gets anybody out of him, only a friend's thread.
- **Soft Landing,** what his first win gives each character: every PC keeps one `SoftLanding` for its own player, whether they have the thing or not. Call `Lands` in every step, `IsMoved` when they are put somewhere. When it says yes and `Bag.IsWearing(ItemKind.SoftLanding)` is true, call `WorldGuest.LandsOnACushion`. Call `CushionsPass` in every step and draw `Cushions`; if `IsOnACushion`, a jump goes `JellyCushion.JumpsHigh`, then `JumpsFromACushion`. Its picture is still to be written.
- `UncleThings` is what lies on the green: call `Settle` after digging, `Eats` for each player in every step (true: `WorldHost.GiveHealth` with `Uncle.AppleHeals`), `Clear` when the fight is over. `UncleOrders.Strike` needs its `All`, for cart and boat stop Pips.
- `BossFight` says for every boss when a fight begins, who is in it, and when it is left, lost or won: call `Look` often. A boss in open land has a `BossGround`, which `WorldHost.BossFightsOn` keeps: after the fight all goes back to how it was when it woke, and until then natural ground gives nothing. Call `WorldHost.GroundGoesBackNow` before the last save, and `LooseGroundLandsNow` after it.
- What lasts of bosses is `SavedWorld.Bosses`, saved with the World: give it to `WorldHost`, or nothing of it is. `IsBeaten(boss)` at each win (Great-Uncle Gulp's through `UnclePond`), and `HasLeft` once what the first win leaves stands there; `IsStillToLeave` says whether it has still to come. A fight is not saved, but the ground it changed is: a new `WorldHost` lets it go back, before anybody comes in. What only one boss has goes into its own part of `WorldBosses.Pack`.
- What a win gives is a `BossPrize`, such as `Uncle.Prize`: call `WorldHost.GivePrize` once at each win, with those who took part (`BossFight.IsIn`). It draws the two cards and remembers what a character gets only once.
- What is the same for all bosses, such as health for more players, is in `Boss`, and in `BossTurns` that no boss does the same three times and that all are meant in turn: no copies.

### Nobody Home

`docs/sandbox/ticket-nobody-home.md`, boss 3 (#93). Slices 2L-1 through 2L-8 in `Lantern/Rules` cover the house, shutters, stove, Slam, Gust, Cough, furnishing, Fetch, Sit, the won house and its gifts. The game does not use it yet.

- The Host drives him by itself (`WorldHost.NobodyHome.cs`): nobody calls `SetBoss` for him. `NobodyHouse.Find` knows the house by the two hooks and the frame in the saved Plan.
- Each PC moves only its own player, with `new NobodyHouse(state.Place)`: `OutOfTheDoorway` in every step, `LetIn` with the way they walk and whether they stand (both want the World and objects, a Guest also `ArrivedChunks.IsUnknown`; null: stay, and ask again). Also for the picture: `ShowsHomeIn`, `View`, `Smokes` and `IsLit`. All its moves are still to be wired up.
- Whoever lets Mobs appear asks `WorldHost.KeepsMobsOut` beside `MobSpawning.MayAppear`.
- An order of his is made into the attack with `NobodyOrders.Strike`, as Great-Uncle Gulp's is. A new attack is a move in `NobodyMove`, a `BossStrike`, its damage in the Host and one more in what `NobodyChooser` is given as built. His stove is a Boss Part only while it is open; the Host takes off what hits it, so `BossStruck` does not hear of him.
- Once per step after moving one's own player, use the body returned by `WorldGuest.StepHouse`. Give it the step's start and end in Host seconds, whether they jump, whether they stand (a Ghost does not), and whether they move. It runs the Gust ride and Cough flight, reports hits itself and draws a standing player right in a Tilt. Draw the three balls from `WorldGuest.Soot` while present. A new order clears the old movement and soot.
- **The set** rests at the column `NobodyHouse.SetLeft(parts)`. During a Gust ask `NobodyGust.LeftAt` with the time since the warning began. After an interruption the resting part gives the actual stopping place. `Set` is its box and `SetCarries` says who stands on top. Movement on the resting Platform and its picture are still to be written.
- **Fetch** gives one or two pairs in `Details`, each a `NobodyPart` kind and a left column relative to the house. A landed prop's part gives its lower left corner in the World. It is two Blocks wide and high. Leave the glowing or tipped prop out of weapon targets. Hitting another prop opens the stove and tilts the room for three seconds. A thread can hold the stove open two more.
- **Sit** uses `WorldGuest.CanSit` for the prompt and `Sit` for the request. Give both the seat's lowest left Spot, zero for a chair or the live bench part number, and the player's body. `IsSitting` ends on movement, jumping, damage or the end of the order. The two seconds of Calm continue if the sitter stands up early. The Calm and Spent parts carry the seat Spot and `Sitter` for the rest of this fight, including for Guests who join later.
- Keep one `NobodySigns` per PC. Each picture call `Read` with `WorldGuest.PartsOf(NobodyHome.Number)` and the time in seconds. Once `Visible`, show all three bar signs and fill the ones named by `Light`, `Table` and `Chair`. While `Glowing` has a value, use `Glow` for its fill and light `Left` to `Right` at `Floor`. A furnishing part gives the middle of the lower edge. A tipped thing with the turn has its own kind until the Gust ends. The Host alone counts the ten seconds and awards the share.
- On a win the shutters go back and the Host reserves the whole house until the ground, doors and lintels are clear. Draw `NobodyHouse.Outline(state)` while it has a value. Show `home.wait` only when `house.ShowsWait(state, own)`. Each PC hears `WorldGuest.HomeIsYours` once on completion for `home.yours`. Joining a finished house is silent.
- `WorldSession` queues saves on `WorldHost.HouseChanged` for the win and the completed room. A pending win resumes on opening. A finished one keeps later edits.
- Every connected participant gets 12 House nails. Their first win also gives the Latchkey (see A bed of one's own). A prize without weapons keeps earlier cards open. Use `WorldGuest.HomePrizeOwed` for `quest.reward_owed` on the winning step only. Each PC hears it only if its own share could not all fit.
- At the workbench one House nail and six Timber make any one of the six House pieces. They use the same `ObjectKind` as their plain counterparts. Use the placed `WorldObject.Thing` for the picture and for what comes back.

### Find each other

Arrows to friends, pings, and the lists of characters and Worlds, so far without a screen. All in `Lantern/Rules`; the numbers are in the sheets (`screens-two.md`, `modes-and-together.md`).

- `EdgeMarks.Place` says where the arrows and the pings out of view stand. Ask it in every picture with the `Picture` this PC draws and the areas of the display that show now. The screen waits 0.3 s before showing a new arrow.
- `Pings` is the Host's: `Ask(player, body, request)` with the player from the connection, `Passes(seconds)`, `Leave`. Only `TooMany` has a line. A Guest's PC draws what the Host sends.
- `PingAim.At` (mouse) and `PingAim.Toward` (right stick) make the request. Both sides need an `IPingSights`: the Mobs, the things on the ground and what light falls on. In the dark a chest or a thing is only "Here".
- A ping's ring in the picture is half as big in the place of a boss that is awake; that is the drawing's.
- `Chooser.Rows` makes the rows of either list from what `Saves` lists. It gives numbers and reasons, never words. Make it once when the screen opens; pressing Play looks again.

### A whole game (WorldSession)

`WorldSession` (`Lantern/Rules`, U3 of `docs/sandbox/unity-side.md`) is one game of one PC, as Host or Guest. The game does not use it yet; `GameSession` stays the one that makes the lines. Who decides what is in its class comment.

- Carry its bytes (`IPost`; a Guest sends to `WorldSession.TheHost`) and call `Step` in every picture, also between games. `Heard` takes what arrives at both ends.
- Host: `Open`, or `OpenNew` for a World just made; for each line `Connected` (false: end it) and `Disconnected`. Say where each player is with `Host.See`.
- Guest: `Join`, `LineIsUp` when the line is there, `Lost(hostSaidGoodbye)` when it ends. Hold the player still until `Playing`, then put them at `StartsAt`; later `Me.Moved` says where.
- `Leave` returns false when the Host could not save: show `SaveWrong`, then call it again, with `anyway` to lose what is not saved.
- It saves every 5 minutes (not mid-fight), when somebody comes or goes, and at `Save()`.

### Painting together

For #95, call `WorldGuest.Paint` once per stroke, including on the Host. Pass Spots within one 11 by 11 window, a `PaintSide`, colour (0 scrapes) and the player. For continuous painting keep one `PaintDrag` per press, feed `Step` the footprints from `Painting.At` each frame and call `Finish` on release. `PaintLeft` discounts favourites and paint already on its way.

The Host sends a stroke only where it sent the ground. Paint alone never calls `WorldHost.Changed`. On a Guest, route ground changes through `BlockGuess` so that unanswered building, digging and painting stay in order over the latest ground. The shop and the gift of tools with a pot are slice 4.

### What the World looks like

U4 and U7 of `docs/sandbox/unity-side.md`, in `Lantern/Rules`. The game does not use them yet.

- Each PC keeps one `ChunkViews` for its World (a Guest's with `ArrivedChunks.Has`). In every picture call `Look` and do as it says in the same one: draw each Chunk of `draw` with `ChunkPainter.Paint`, in a view made now if there is none, and destroy the views of `free`.
- A painted Chunk is four lists of shapes, back to front: walls, trees, other objects, Blocks: the ground lies over the feet of what stands on it. Draw a list of all Chunks before the next list. Each list of one Chunk fits a mesh with 16-bit indices.
- Colours and shapes are data: `Resources/PlainBlocks.json`, a copy of `docs/design-system/plain-blocks.json` that a test holds to it. Change the sheet, then copy it. `PlainLook.Read` reads it.
- For U7 (#43), keep a `LightPicture` for the World, with `ArrivedChunks.Has` on a Guest. In each picture call `Update` with the view, all `ShiningPlayer`s (yourself and friends, by player number), `LightPicture.Lamps(world, objects, flames, hung)` and `WorldClock.Daylight`. Include sources outside the view. The first evening uses `Light.DaylightInTheBright`.
- Upload only the rectangle it returns, in World coordinates relative to the texture's `Corner`. Width zero means nothing changed. Rows run upwards. `Darkness` is one byte per cell (255 dark). For the colour picture use `Cells` instead, three bytes per cell in order of day, lamp and depth. Smooth day and lamp before applying `Brightness.Of` with the clock's dimness. Use depth only to blend ground towards ink afterwards. See `docs/sandbox/look.md`, "How bright a picture is shown". The shader and texture belong to S3.

### Check without Unity

**Not on the development PC for now** (decision 56, it crashes): push, and GitHub's `rules` run says whether it compiles and passes. This covers every command that starts `dotnet` or Unity, also `tools/check.py --only compile`.

```powershell
python tools/check.py --library PATH   # PATH: a game/Library folder Unity made; leave it out if this copy has one
```

It compiles all code and checks `.meta` files, references, `Resources.Load` paths, files a crash damaged (cut off or filled with zeros), file sizes and the zip's texts. It never starts Unity, so it cannot show that the game works. `python tools/check_test.py --library PATH` proves that each check can fail; run it after changing `check.py`.

### Make a playtest build

Close the Editor, then from the repo root:

```powershell
python tools/build.py        # the zip to give to friends, in game/Builds
python tools/build.py --dev  # a development build: it has -lantern-play and -lantern-join
```

- It leaves out Valve's `steam_api64.dll` (see `docs/third-party.md`), so Steam play does not work in these zips.
- The controls players read, in the pause menu and in the zip, are in `Assets/Lantern/Resources/Controls.txt`. Change them there when a binding changes.
- How to run a session: `docs/playtest.md`.

### Folders (inside `game/Assets`)

- `Lantern/Runtime`: game code (assembly `Lantern`).
- `Lantern/Rules`: rules that need no Unity (assembly `Lantern.Rules`), such as the `World` of Blocks.
- `Lantern/Editor`: Editor-only code (assembly `Lantern.Editor`), such as the build script.
- `Lantern/Resources`: `LanternNetwork.prefab` (FishNet setup, used by `GameSession` and the tests), its variant `LanternNetworkSteam.prefab` (the same through Steam) and `LanternSpirit.prefab`.
- `Lantern/Scenes`, `Lantern/Tests/PlayMode`, `Lantern/Tests/Rules`.
- `DefaultPrefabObjects.asset`: FishNet's list of spawnable prefabs. FishNet updates it; commit it.

### Traps

- Always write the path as `./game`. A bare `game` means "the project named game in Unity Hub", so from another checkout or worktree it silently tests the wrong folder.
- Entering Play mode does not reload scripts, so `static` fields and events keep their values between runs. Reset them yourself.
- More than one `NetworkManager` works only with Persistence set to Allow Multiple, as on `LanternNetwork.prefab`. FishNet's default destroys the second one.
- `unity run` (for one-off `-executeMethod` scripts) quits by itself and rejects `-quit`.
- Harmless, from Unity itself: the very first import logs one `Host type is not matching any asset type ... TraceRenderingLayerMask.urtshader` error, and the Editor sometimes logs an `ArgumentOutOfRangeException` from `UnityEditor.Search` while indexing. Neither came back on reopening.
- A first import can exceed a 10-minute tool timeout. Run it in the background and do not start a second copy.

## Agent skills

### Engineering skills (Matt Pocock)

The user wants these used whenever they fit. If the Skill tool does not list them, read `~/.claude/skills/<name>/SKILL.md` and follow it. `ask-matt` says which one fits.

- Something fails or is flaky: `diagnosing-bugs`. Get a command that shows the fault before explaining it.
- An idea becomes work: `to-spec`, then `to-tickets`. New behaviour: `tdd`. A question only play or a picture can answer: `prototype`.
- Reviewing a change: `code-review`. After a build or a hard bug: `retro`.
- Work and faults that outlive a conversation are GitHub issues, with blocking links and one triage label. Say the issue number in the commit or the report.
- Skills that interview the user (`grilling`) wait until the user is there. Meanwhile the Producer answers for them.

### Game development skills

Before game work, read the skills listed for your task in `docs/agents/gamedev-skills.md`.

### Issue tracker

Issues and specs live in GitHub Issues for `edisonmalasan/project-lantern`. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default labels are used unchanged. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

### Team

When handing off work, requesting a review, or routing across roles, read `docs/agents/team.md` for the 14-role roster and SDD/Unity workflow rules.
