# Build plan: boss, Ghosts and the Tether together

For #8 part 2, #9 part 2 and #10. Written from `first-playable` (18b3bb1), `issue-7-tether-friends` (8ce4e0c), `issue-8-boss` (e73529e) and `issue-9-ghosts` (e601853). Nothing here was run in Unity. Numbers are starting values. The questions in section 4 have recommended answers, and the plan is written as if they were accepted.

## 1. Merging the three branches

**Textual: no conflicts.** `git merge-tree --write-tree` was run on every pair and on three-branch merges in different orders. All were clean and ended in the same tree. `issue-12-playtest-kit` also merges cleanly on top, and can go in at any time.

**Order: #7, then #9, then #8.** The text result does not depend on it, but a test failure then points at one branch. #7 changes the Tether's core, #9 changes what falling means, #8 is almost all new files. After each merge run `python tools/unity.py`, and commit anything Unity rewrites (`DefaultPrefabObjects.asset`, prefabs).

**Behaviour that a clean merge gets wrong:**

| Branches | What goes wrong | Fixed in |
|---|---|---|
| #8 + #9 | `BellBoss` does not listen to `FightDirector.Restarted`. Everyone gets up and the boss keeps its health, broken Clapper and attack | A |
| #7 + #9 | The Tether can attach and tap while the screens fade to restart. `LanternTether` does not check `GhostView.IsFadingOut` | Step 0 |
| #7 + #9 | `FightDirector.Restart` does not call `EndTethers()`. The teleport drops most threads, but the Host should end them | Step 0 |
| #7 + #9 | `LanternGhost.OnInput` calls `TakeControl` every step, which would cancel a pull of a Ghost at once | C |
| #7 + #9 | A fallen player in #7's tests now floats as a Ghost, or both restart, where before they stayed put. `AFallenPlayerCannotHoldOrBeHeldOrPulled` and `Ending.FriendBecomesAGhost` should still pass, but check them | Merge |

## Step 0: seams (one person, one commit, before splitting)

These are the only places where the two builders would meet.

- `LanternTether.Friend.cs`:
  - `internal event Action PulledByFriend`: in `RequestPull`, raise `friend.PulledByFriend` once the pull is allowed, before `friend.Pull(...)`.
  - `internal bool HeldFast` (owner only): while true, `OnInputRead` (in `LanternTether.cs`) skips `BreakFree()`, so a snared player who mashes jump cannot refuse the rescue.
  - `internal bool HostHolds(LanternTether friend)`: returns `HangsFrom(friend)`.
- `LanternTether.FixedUpdate`: treat `GhostView.IsFadingOut` like `input.Off`.
- `FightDirector.Restart`: call `GetComponent<LanternTether>().EndTethers()` for each player.
- Tests: a thread pressed during the fade does not attach; both threads are gone after a restart.

## 2A. The boss in the game (#8 part 2)

### Arena and start

**Player sees:** the game room is the boss arena. The Bell hangs still. Jumping and hitting its Clapper from below starts the fight. When everyone falls, the screens fade, both stand at the start and a fresh fight begins by itself. After a win the Bell hangs again 8 s later.

**Host decides** all of it.

- `BossArena.prefab`:
  - add `RoomBounds` (min -15, -1; max 15, 13) for `FollowCamera`;
  - add `TetherTarget` to `HookLeft`, `HookCentre`, `HookRight`, numbers 1 to 3, each with a small square and a `glow` child like "Practice hook" in `TestRoom.prefab`.
- `Playable.unity`: replace the `TestRoom` instance with `BossArena` at (0, -1). The spawn points (-2, 0) and (2, 0) then drop onto its floor, so `LanternGhost.StartPlace` needs no change.
- New `RoomBoss` (a small `MonoBehaviour` like `RoomDummy`): once this PC is Host and `Playing`, find the `BossArena` and call `SpawnBell(session.Network)`. `GameSceneStart` adds it instead of `RoomDummy`. Delete `RoomDummy`; `TrainingDummy` stays for tests.
- `BellBoss`:
  - `UpdateWeakPoint`: the Clapper is also unshielded while `Waiting`.
  - `clapper.Hurt` while `Waiting`: queue `Waiting`, then `Fighting` (queued because it happens inside a hit, as `OnClapperBroken` does). The first of the two restores the Clapper's health.
  - `OnStartServer` / `OnStopServer`: add and remove a handler on `FightDirector.For(NetworkManager).Restarted`. It calls `StartFight()` if the phase is `Fighting` or `Breaking`, and nothing if the boss is already `Defeated`.
  - In `Defeated`, call `ResetFight()` after `defeatResetSeconds` (8).
- `BellLook`: a boss health bar, and "Hit the clapper to begin" while `Waiting` (text in `UiText`).

### Snare

**Player sees:** a diamond appears over one player for 1.0 s. That player is then bound where they are (dropping to the floor if in the air) for up to 4 s, then takes 2 damage. The friend frees them by tapping the Tether on them, or by hitting the Snare 3 times. The Bell makes no other attack meanwhile.

**Who decides:** the Host chooses it, catches, counts hits, frees and hurts. The caught player's own PC holds them still (ADR 0001).

- `BellPattern.cs`: add `BellMove.Snare` and `SnarePattern` (`Warning` 1, `Length` 5, `Rim` stays at home, `Touches` false). Add its case in `BellPattern.For`, and in the damage switch in `BellBoss.Announce` (0). Both switches have a `_` case that would otherwise make it a Toll.
- `BellBoss.ChooseAttack`: allow Snare only if there are two or more players and none `IsFallen`, `firstSnareSeconds` (10) have passed since the fight started, and `snareCooldownSeconds` (20) since the last Snare. Target from `chooser.NextTarget`, as now.
- `BellBoss`: `SyncVar<NetworkObject> snared`. In `RunOnHost`:
  - warning over: check the target is still there and standing, set `snared`, `ResetHealth` on the Snare, subscribe to the target's `PulledByFriend`;
  - hold over: clear `snared`, call `LanternVitals.Hurt(2)`;
  - freed by a pull or by hits, friend gone, or friend fallen: clear `snared`, `CancelAttack(rim.x)`, set `nextAttackAt` a rest away. No damage.
  - Every other way out (`CancelAttack`: Clapper breaking, defeat, reset, restart) must also clear `snared` and unsubscribe.
- New child `Snare` on `BellBoss.prefab`: a trigger collider and new `SnareHealth : Damageable`, placed on the snared player by every PC, shielded otherwise. `TakeHit` refuses the snared player's own blade. Health is `snareHits` × `CombatSettings.bladeDamage`; react on `Broken`.
- New `SnareHold : IMovementControl` (no sideways speed, gravity only). On the owner's PC, while `snared` is its own player: `TakeControl` if `!IsControlled` and set `HeldFast`; otherwise `ReleaseControl` and clear it. A pull takes over by itself.
- `BellLook`: the mark and the bindings, shape and colour.

### Weak point opened by the Tether

**Player sees:** after the Clapper breaks, a glowing point can be attached to while the Bell is stuck. Holding it keeps the Bell down and open for 2 s; the friend's hits do double. The thread then drops. Once per Slam. Alone (or with the friend a Ghost) it opens by itself for 1 s, as now.

**Who decides:** the holder's PC attaches and swings; the Host opens, times and doubles.

- New `BellWeakPoint : TetherTarget` on a child of `Bell` at `WeakPointPosition`, number 1, with a glow. `CanTether` is true while `IsWeakPointExposed` and this Slam's pull is not used up (`SyncVar<int>` holding the spent attack's number). Because `CanTether` turns false before the Bell rises, the thread drops instead of yanking the holder up.
- `BellBoss.RunOnHost`: the holder is the standing player whose `LanternTether.Shown` is this target. On a new holder call `HoldWeakPointOpen(weakPointHeldSeconds, vitals)`. When they are gone or the 2 s are over, call `LetGoOfWeakPoint()` and mark the Slam spent.
- `BellBoss.Announce`: `byItself` becomes "fewer than two players standing" (or the setting).
- `BellSettings.asset`: `weakPointOpensByItselfForTwo` off. `heldDamageMultiplier` is already 2.

**New numbers in `BellSettings`:** `snareWarningSeconds` 1, `snareHoldSeconds` 4, `snareDamage` 2, `snareHits` 3, `snareCooldownSeconds` 20, `firstSnareSeconds` 10, `weakPointHeldSeconds` 2, `defeatResetSeconds` 8.

### Tests for A

New files on `BellTestBase`, with `EnterArena(badConnection: true)` (150 ms, 2% loss) and a `ScriptedTether` on each spirit. Where it says "both ways", use `[Values]` for Host or Guest.

| Test | Expect |
|---|---|
| Hit the Clapper while waiting, both ways | Fighting on both screens; full boss and Clapper health |
| Everyone falls in the second phase | Within 3 s: both up at the start, health 80, Clapper whole, fighting |
| Win, then wait | Bell hangs again and can be restarted |
| Snare left alone, both ways | Held player cannot run, jump or dash; 2 damage once, on both screens |
| Friend taps the snared player, both ways, while the held one mashes jump | Free, no damage |
| Friend hits 3 times; snared player hits | Free after 3; own hits change nothing |
| Snare ended by friend leaving, Clapper breaking, restart, `ResetFight` | Nobody stays held, no damage |
| Snare rules, many quick attacks | None alone, with a Ghost, before 10 s or within 20 s |
| Hold the weak point, both ways | Open and Bell down 2 s; friend's hit counts 2, holder's 1; thread then drops; refused again that Slam |
| Let go early | Shuts on both screens |
| The real game scene | Arena and 3 hooks with different numbers, one Bell seen by Host and Guest |

Existing tests to update: `HurryUp` and `CopySettings` in `BellTestBase` (no random Snare: set `firstSnareSeconds` high), the two tests that rely on self-opening with two players (set the flag), the `childCount` 0 assert on hooks in `BellRulesTests`, `MenuTests.AssertTheGameSceneIsWhole` (expects `TestRoom`) and `CombatRoomTests` (expects the dummy in the scene).

## 2B. A Ghost shoves the boss's rings (#9 part 2)

The issue asks for "one small way to help". The shove exists but `FightDirector.Shoved` has no listener, and `first-fight.md` says it knocks away a ring or loosens a Snare. So B is needed.

**Player sees:** the Ghost presses attack near a Toll ring or a Slam's wave and it vanishes on both screens. Once every 6 s; reach 2.5.

**Who decides:** the Ghost's PC asks (already built); the Host picks what is in reach and tells everyone.

- `BellBoss`: listen to `FightDirector.Shoved` next to `Restarted`. For a running `TollPattern`, remove every ring within `radius` of the Ghost: distance from `Centre`, between the ring's `Radius` `hostGraceSeconds` ago and now, so a Guest's late shove still counts.
- `TollPattern.Remove(int ring)` makes `Radius` return -1 (`Touches` and `BellLook` follow). Same for one side of `SlamPattern.Waves` (question 9).
- `BellBoss`: `ObserversRpc` carrying the attack's number and the ring or side, like `KeepDown`.
- The Snare is left out: no Ghost can exist during one (question 8).
- Tests (bad connection): a Guest Ghost's shove removes the near ring on both screens and the standing Host is not hurt by it; a far ring stays; the same for a wave.

## 2C. Support through the Tether (#10)

### Passing Light

**Player sees:** while tethered to a standing friend, hold heal. After 0.8 s, 3 Light moves to them. The thread turns gold meanwhile. One press, one pass.

**Who decides:** the holder's PC asks; the Host times it and moves the Light in one step.

- New partial `LanternTether.Light.cs`. It reads heal in the `InputRead` handler. While holding a standing friend it sends start/stop to the Host and sets `input.HealHeld = false`, and keeps doing so until heal is let go. So nobody self-heals by accident and `LanternVitals.ShouldStandStill` never ends the thread. This works because `LanternTether` subscribes before `CombatControls`; a test must cover it.
- Host: remember the link `Id` at the start. After `lightPassSeconds`, if that link is still on the same standing friend: `amount = min(3, giver.Light, CombatSettings.maxLight - friend.Light)`, then `AddLight(-amount)` and `AddLight(amount)`.
- Releasing, or anything that drops the thread (knockback, jump, dash, pause, Ghost, restart), cancels with nothing moved.
- `SyncVar<bool>` for the gold line on both screens. `TetherSettings`: `lightPassAmount` 3, `lightPassSeconds` 0.8.

### Holding and pulling a Ghost

**Player sees:** a Ghost can be chosen like a friend. Holding draws the thread but gives no swing, and reviving takes 1.5 s instead of 2.5 while standing close. Tapping pulls the Ghost to you, stopping there. The Ghost can jump or dash to break it.

**Who decides:** as for friends. The Ghost's PC moves the Ghost and has the last word; the Host times the revive.

- `LanternTether.CanBeHeld` and `CanBePulled` return true.
- `LanternTether.Attach` on a fallen friend: no `TakeControl`, no `RefreshAirDash`. In `Release` no `KeepMomentum`; in `OnInputRead` jump and dash drop the thread but are neither used up nor given momentum. Drop it on `vitals.KnockedBack` too, since no control is taken to cancel.
- Host: remember in `HostAttach` whether the friend was fallen. `Update` ends the Tether when that changes, so falling and reviving both end it (today it relies on `CanBeHeld`). The holder's PC counts the same change as "lost" at once.
- `LanternGhost.OnInput`: do not `TakeControl` while `LanternTether.IsPulled`.
- `FriendPull`: for a fallen player, set velocity to zero as it ends, and `EndPull` keeps no momentum. Otherwise a Ghost drifts on past revive range.
- `FightDirector.ReviveSeconds`: return `tetheredReviveSeconds` (new in `FallSettings`, 1.5) if `friend` `HostHolds` the Ghost. Progress is already a share, so switching keeps it.

### Tests for C

On `FriendTetherRig` (`Play`, `Hold`, `Tap`; already 150 ms and 2% loss), each with Host and Guest as holder.

| Test | Expect |
|---|---|
| Pass Light | 3 moves after 0.8 s; the sum is unchanged on both screens |
| Giver has 2; friend has 8; friend has 9 | Moves 2; 1; 0 |
| Let go at 0.4 s, knockback, friend jumps | Nothing moves |
| Heal held while tethered, then thread released with heal still held | No self-heal, `ShouldStandStill` never true |
| Hold a Ghost | Holder runs and jumps as usual; thread on both screens |
| Revive | About 1.5 s tethered, 2.5 s not |
| Tap a Ghost that is away, on the floor and above | Ends within `reviveDistance` of the holder and stays there |
| Ghost jumps during a pull | Stops; no new pull for 0.5 s |
| Friend falls while swung from; Ghost revived while held; restart | Tether gone on both screens |
| Alone | Heal works as before |

Update #7's `AFallenPlayerCannotHoldOrBeHeldOrPulled`: a fallen player still cannot hold, but can now be held and pulled.

## 3. Two builders

Do the merges and step 0 first. Then both branch from that commit. No file below is in both columns.

| | Builder "Boss" (A and B) | Builder "Support" (C) |
|---|---|---|
| Code | `Runtime/Boss/*`, `RoomBoss`, `GameSceneStart`, `RoomDummy` (delete), `UiText` | `Runtime/Tether/*`, `Runtime/Fight/*` |
| Scene and prefabs | `Playable.unity`, `BossArena.prefab`, `BellBoss.prefab`, `DefaultPrefabObjects.asset` | none |
| Data | `BellSettings.asset` | `Tether.asset`, `FallSettings.asset` |
| Tests | `Bell*`, `MenuTests`, `CombatRoomTests` | `FriendTether*`, `ReviveTests`, `FallTestBase`, new ones |
| Docs | `CLAUDE.md` | `docs/tether-between-players.md` |

- `LanternSpirit.prefab`, `TestRoom.prefab`, `CombatControls`, `LanternVitals`, `HostGuestRig`, `CombatTestBase`, `ScriptedTether`: nobody needs to edit them. If one turns out to be needed, say so before editing.
- B only subscribes to `FightDirector`; it does not edit it. Support gives its `CLAUDE.md` lines to Boss.
- Edit the scene and prefabs with Unity (a one-off `-executeMethod` script through `python tools/unity.py`), so FishNet registers the new `NetworkBehaviour`s. Only one Editor at a time; the script queues.
- Merge "Support" first (no assets), then "Boss".

## 4. Open questions

None of these changes `docs/design.md`. The lead accepted every recommended answer on 2026-12-23 for the first playable test. The user can still change any of them after playing.

| # | Question | Recommended answer |
|---|---|---|
| 1 | Should the game scene be only the boss arena, dropping the practice room and dummy? | Yes. The spec says one room. `TestRoom.prefab` stays for tests |
| 2 | How does the fight start? | Someone hits the Clapper, so a friend can join first |
| 3 | After everyone falls, does the fight begin by itself? | Yes: fastest way to "again" |
| 4 | Show boss health? | Yes, a plain bar, so players can tell how close they were |
| 5 | Can the Bell attack while someone is snared? Can the Snare be dodged? | No to both: it is the teamwork test |
| 6 | Can the snared player break their own Snare? When is the first one? | No. Not before 10 s |
| 7 | Weak point: once per Slam, holding required (a tap is not enough)? With the friend a Ghost, does it open by itself? | Yes to all |
| 8 | "Loosens a snare" can never happen, because Snare needs both standing and nothing else attacks during it. | Leave it out. Revisit if Snare ever overlaps other attacks |
| 9 | With the Clapper broken there is no Toll, so a Ghost has nothing to shove. May it also knock away a Slam's wave? | Yes (adds to `first-fight.md`) |
| 10 | Passing Light: less than 3 available or less than 3 room? Must the friend be hurt? Must the giver stand still? | Move what fits. No. No |

Not covered, on purpose: pulling distant players into a fight and teleporting from a checkpoint (design.md, "Bosses"). With one room neither applies yet.
