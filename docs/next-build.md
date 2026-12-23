# When testing is safe

For stage 2 of the [team plan](team-plan.md). Everything added to `next-playtest` since commit `226fa4a` compiles, but **has not been tested in Unity**.

**Do not start until the Producer says the PC is safe.** If the PC restarts at any point, stop and tell the Producer.

## 1. Tests, in order (Lead Programmer)

Before starting: push everything to GitHub, close the Unity Editor and close Steam. Use a fresh clone if the PC's memory was faulty. Work in PowerShell from the repo root.

**First, the check without Unity:**

```powershell
python tools/check.py
```

A fresh clone also needs `--library PATH`. `PATH` is a `game/Library` folder that Unity made, in another copy of the project.

It must end with `All 7 checks passed`. If its first line says `WITH UNCOMMITTED CHANGES`, stop and run `git status`: a file has changed or is damaged.

**Small groups.** Paste this once:

```powershell
function Test-Group { foreach ($t in $args) {
  python tools/unity.py test ./game --mode PlayMode --filter $t --output "game/TestResults/$t.xml" --timeout 1800 --non-interactive -- -nographics
  if ($LASTEXITCODE -ne 0) { Write-Host "STOP: $t"; break } } }
```

Then run one line at a time. It stops at the first problem. Fix that before the next line.

```powershell
Test-Group GameOptionsTests CameraTests MenuTests SteamSessionTests
Test-Group MovementTests CombatControlsTests HurtAndHealTests BladeTests
Test-Group BellArenaTests BellClapperTests BellFightTests BellSoloTests
Test-Group BellSnareTests BellLossTests BellShakeTests
Test-Group SpiritFigureTests SpiritLookTests GhostTests ReviveTests RestartTests
Test-Group TetherTests TetherCombatTests FriendTetherSupportTests
Test-Group GameSessionTests BellSwingTests BellAttackTests BellWarningViewTests
Test-Group FriendTetherTests CombatViewTests
Test-Group GameSoundTests SoundFileTests PlayerSoundTests TetherSoundTests
Test-Group PictureSheetTests HudTests LossLineTests PromptTests
Test-Group BellRoomShapeTests SparksTests
```

**After every line, look for a crash:**

```powershell
Get-WinEvent -FilterHashtable @{LogName='System'; Id=41,1001; StartTime=(Get-Date).AddHours(-1)} -ErrorAction SilentlyContinue
```

No output is good. Any new line means stop and tell the Producer.

| Line | What it checks |
|---|---|
| 1 | Saved settings, camera shake, menus, inviting through a pretend Steam |
| 2 | Early attack and dash, jump with dash, a late heal |
| 3 | One swing hurts the Clapper or the Bell, and the drawn Bell when hit and broken |
| 4 | Snare, facts after a loss, when the camera shakes |
| 5 | Drawn characters and the Ghost on both screens, starting again |
| 6 | The thread starts at the flame, healing and hits while swinging, passing Light |
| 7 | Starting and joining games, which of the two a swing hurts, the Bell's attacks and how they are drawn, warnings in view |
| 8 | The Tether between players, what a fight shows on screen |
| 9 | Music and sounds. If it seems stuck, it stops by itself after 30 minutes |
| 10 | Plain shapes for missing pictures, health displays and boss bar, the words after a loss, lines of help |
| 11 | The drawn room covers everything solid, sparks, lines behind a dash, the drawn thread |

Which test covers which rule, and what has no test, is in [the status sheet](build-2-status.md).

**Green small groups do not mean finished.** 12 test classes run only in the full run, among them `FriendTetherRandomTests`, `HostGuestTests`, `BellPullTests` and `BellShoveTests`. One more, `RealSteamTests`, runs in neither: it is started by hand with Steam open, see [steam-testing.md](steam-testing.md).

**One full run.** About 25 minutes, or longer in a fresh clone. This gives it 60 minutes, because plain `python tools/unity.py` stops at 30:

```powershell
python tools/unity.py test ./game --mode PlayMode --output game/TestResults/playmode.xml --timeout 3600 --non-interactive -- -nographics
```

It must end with `exit 0`. Exit 8 means a test failed or the code did not compile: look for `Failed` in the `.xml` file.

**The zip.** Commit first, then:

```powershell
python tools/build.py
```

It prints where the zip is. Keep the old plain-shapes zip as a fallback.

## 2. What to look at by hand (you, 30 minutes)

Unzip the new zip and open **Project Lantern.exe**. Write down what feels wrong; you do not need to know why.

**Alone (15 minutes).** If you have a controller, use it for half of this time. Before you press anything: does music play on the start screen? Then press **Play**.

| Try | Good if |
|---|---|
| Run, jump, swing, heal | You always know where you are, and the character looks right, also while falling |
| Look at the new room, the sparks and the thread | Players, attacks and hooks stand out from the city behind. You can see what is solid |
| Dash, swing and run back the other way, go near a hook, get hit once | The dash leaves dust and lines of light. The character turns round at once. The hook you would grab has a turning ring. When hit, the whole character flashes white |
| Press jump and dash together, ten times | You get both every time. Neither press is lost |
| Let a Slam land near you | The shake feels like **weight**. If it feels like the camera **zooms**, say so: the view closes in slightly while it shakes |
| Watch the Slam fall. It lasts only 0.15 seconds | You can see clearly that it falls, and where |
| Look at the health display, the boss bar and the lines of help | You can read them during the fight. Each line of help goes away once you have done it |
| Lose once on purpose | The screen fades to black and back smoothly, all of it. You have time to read how close you were |
| Lose again, and press Escape while it fades | You can read the whole menu on the black |
| Break the Clapper on purpose: stand close and hit it, or swing up from under its middle | You can choose the Clapper or the Bell, and see which one you hit |
| Escape > Controls, then Settings | You can read everything. Shake off stops the shake. Settings are still there after closing the game |
| Listen, then change the Music and Effects levels | No sound is missing, too loud or annoying. Each level changes only what it names. When you beat the Bell, you hear the win once |
| Watch a Toll, the attack with growing rings. It comes only before the Clapper breaks | The picture stays smooth. If it stutters, say so. Win+G can show the frame rate (FPS) |

There is no **Invite** button in this zip, on purpose: Steam play is left out of it. When it shows, also with Steam closed, is checked later with a Steam build.

**The menu in odd windows (5 minutes).** Close the game. In the unzipped folder, click the address bar, type `powershell`, press Enter, and paste one line at a time. Close the game before the next line.

```powershell
& ".\Project Lantern.exe" -screen-fullscreen 0 -screen-width 1024 -screen-height 768
& ".\Project Lantern.exe" -screen-fullscreen 0 -screen-width 600 -screen-height 900
& ".\Project Lantern.exe" -screen-fullscreen 0 -screen-width 1800 -screen-height 500
```

The second is narrow and the third is very wide. In each, open **Controls** and **Settings**. The whole menu should show, only smaller. Are the words still large enough to read? Then press **Play**: the boss bar, the health display and the line of help should not cover each other.

In one of them, click both halves of a setting with the mouse: the left half turns it down, the right half turns it up.

**With a second window (10 minutes).** Paste this twice to open two games:

```powershell
& ".\Project Lantern.exe" -screen-fullscreen 0 -screen-width 960 -screen-height 540
```

Press **Play** in one and start the fight: jump and swing up at the Clapper. While the fight is running, type `127.0.0.1` in the other and press **Join**. Keys reach only the window you clicked last.

- Both windows show the same boss health and the same attack.
- The player who pressed **Play** is gold and the one who joined is green, in both windows. In each window an arrow marks your own.
- Run, swing and heal in one window. The other shows the same.
- Stand near the other player and hold the Tether on them. A ring shows round them first, and the thread goes from flame to flame.
- Let one player fall. You find the Ghost at a glance, also in front of a pillar. Standing next to it brings them back.
- Float the Ghost low over the floor during a Slam, and into the path of a Toll. Good if you never lose sight of the wave or the ring.
- Let both fall. The fight starts again in both windows.

Then try leaving. After each step there must be one piece of music, one Bell and one boss bar once the fight runs, never two:

1. In the joined window: Escape > **Leave**, then **Join** again.
2. In the first window: Escape > **Leave**, then **Play** again.

**Later, with your friends.** At the [playtest](playtest.md), say nothing about the beads of Light beforehand. Afterwards ask: *"What do the larger beads mean?"* Good if they say that a heal is ready.

Also ask: *"Are you colour-blind?"* If somebody is, ask which attacks they mixed up and write them down.

## 3. What you must decide

On 2026-12-23 you left the decisions to the Producer. Those made for you are in [the decision log](decisions.md), and you can undo any of them. **Only the first row still needs you**, because only you can say it.

| Question | What the Producer decided |
|---|---|
| Do you still like the look now that it moves? | You left this to the Producer, who accepted it for this build. Nothing joins the main game before you have seen it run |
| Do outfits belong in the game? | **Yes, kept small:** one at a time, one rule each, no armour points. For example, with the Bell Coat, finishing a heal pushes small enemies away |
| Is this the story: a clock stopped one minute before midnight to hold back a wave? | **Yes.** It explains rules the game already has. The draft is `docs/story.md` on branch `docs/game-narrative-design` |
| Stop hook climbing? Jumping from a hook and grabbing it again climbs 6 to 9 units | **Open until friends have played.** Watch whether they find it and enjoy it. Until then, no locked path may rely on height alone. If it spoils rooms, limit it |
| Do you like the boss line in [plan-bosses.md](plan-bosses.md)? Six main bosses of different kinds, and two optional ones | **Yes**, and build Neverback, the wall-runner, second |
| Do you like your biomes as [Districts](plan-biomes.md)? Six places inside the three areas, each with its own look, sound and one rule for moving. A draft on paper | **Yes** as the direction. The names may still change. It is not part of this build |

**Changes to `design.md`** (section 5 of the [team plan](team-plan.md)). All made on 2026-12-23:

| Change | In short |
|---|---|
| Outfits | Added, kept small |
| Boss rewards | Winning always gives a new move or a weapon. Breaking the Boss Part gives an outfit or an upgrade |
| Weapons | Each has its own Tether move. One new weapon per area |
| Story | Added. Beating a boss changes the city |
| Who draws | The Artist and Animator thread does all art and animation |
| Style | Add "hand-drawn, elegant, with lamp heads and clock parts" |
