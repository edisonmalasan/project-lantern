# Testing Steam invitations

## Where this stands

The Steam packages are in the project and compile. **No real Steam connection has ever run.** The PC that wrote this code has no Steam client, so lobbies, invitations, the friend window and play over Steam are all untested.

There is also **no Invite button yet**. Issue #11 adds it, once the session class from issue #4 exists. So:

- **Now:** you can do the one-PC check below.
- **After issue #11:** do the two-PC test.

## One-PC check (now, about 5 minutes)

1. Install Steam from <https://store.steampowered.com>, open it and sign in.
2. Open the project: `unity open ./game` (close it again before running tests from a terminal).
3. In Unity choose **Window > General > Test Runner** and pick the **PlayMode** tab.
4. Find `RealSteamTests`, right-click `RealSteamOpensAMarkedLobby` and choose **Run**.

A green tick means this PC can start Steam and open a lobby marked as ours. Steam may show you as playing "Spacewar" (Valve's test app) until you close Unity. That is expected.

Nobody has run this test yet, so a failure may be a mistake in the test or our code, not in your setup.

If it fails, the message says why.

This test only runs when you pick it. The normal test command skips it. While Steam is open, the normal command also skips `TheRealSteamLibraryLoadsAndReportsSteamMissing`, which only makes sense without Steam.

## Two-PC test (after issue #11)

### What you need

- Two Windows PCs, each with Steam installed.
- Two Steam accounts, one signed in on each PC. One account cannot invite itself.
- The two accounts must be Steam friends. A new account that has never spent money cannot send friend requests, so send the request **from your main account** and accept it on the new one.

### Get the game onto both PCs

1. In Unity: **File > Build Profiles**, choose **Windows**, press **Build**, and pick an empty folder.
2. Copy the whole folder to the second PC (USB stick or cloud drive).
3. If Windows asks whether to allow the game through the firewall, allow it.

The game tells Steam it is app 480 by itself, so it should not need a `steam_appid.txt` file. If it says Steam could not start, try putting a text file with that name, containing only `480`, next to the game's `.exe`.

### Turn the overlay on

The friend window is drawn by the **Steam overlay**. On both PCs: **Steam > Settings > In Game > Enable the Steam Overlay while in-game**.

To check it once Invite exists, start a game over Steam and press **Shift + Tab**. If nothing appears, try adding the game to Steam (**Games > Add a Non-Steam Game to My Library**) and starting it from your Steam library. Test with a built game: the overlay often does not appear inside the Unity Editor.

### The test

Start Steam on both PCs, then the game on both PCs.

| Step | What you should see |
|---|---|
| PC A: start a game | You are in the room, playing as Host |
| PC A: press Invite | Steam's friend list opens over the game |
| PC A: invite the other account | PC B gets a Steam notification about an invitation to Spacewar |
| PC B: accept it (the game is already open) | PC B joins PC A's room, and each player sees both Lantern Spirits |
| PC B: leave | PC A keeps playing |
| PC A: invite again, PC B: accept | PC B is back in the room |
| PC A: leave | PC B returns to the start screen with a clear message |
| Close Steam on one PC, start the game, choose Invite | A clear message says Steam is not running. Playing alone still works |

Best of all, repeat it with the two PCs on **different internet connections** (for example one on a phone hotspot), so the traffic really goes through Steam's relay.

Accepting an invitation while the game is **closed** is not supported: Steam would start Spacewar, not this game.

### If something goes wrong

- The game writes a log at `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Project Lantern\Player.log`. Lines from this project start with `[Lantern]`. Keep the logs from both PCs.
- "Steam is not running": start Steam and sign in first. If one program runs "as administrator" and the other does not, they cannot see each other.
- No invitation arrives: check that the two accounts are friends and both show as online.

## For issue #11: plugging into the session class

This was written while `GameSession` (issue #4) was still being built, so check the names against the real code.

### The classes

`game/Assets/Lantern/Runtime/Steam` is its own assembly, `Lantern.Steam`. Add `"Lantern.Steam"` to the references in `Lantern.asmdef`.

`SteamService`: starts and stops Steam.

- `SteamService.Current`: the one the game uses. Asking for it does not start Steam.
- `TryStart()`: true if Steam is now running. If false, show `Problem` to the player.
- `Stop()`, `IsRunning`, `MySteamId`, `Stopping` (raised while Steam still works).

`SteamLobby`: the lobby friends are invited into.

- `SteamLobby.For(steam, GameSession.MaxPlayers)`: make **one**, right after Steam first starts, and keep it. An invitation accepted while there is none is lost.
- `Create()`, `OpenInviteWindow()`, `Leave()`, `Dispose()`.
- `State`, `LobbyId`, `HostSteamId`, `Message`, `Changed`.
- `HostFound(hostSteamId)`: an invitation was accepted. Join this Host.

### The network prefab

`LanternNetwork.prefab` does **not** change, so local play and tests stay as they are. Add a second prefab beside it:

1. In `Lantern/Resources`, right-click `LanternNetwork` > **Create > Prefab Variant**, and name it `LanternNetworkSteam`.
2. Open it. **Add Component > FishySteamworks**.
3. On that component tick **Peer To Peer**. Without it, the connection uses IP addresses instead of Steam's relay.
4. Drag the FishySteamworks component into the **Transport** field of **Transport Manager**.
5. Leave **Maximum Clients** alone, so the game itself can still turn away an extra player with a message.

A variant copies later changes to the original by itself. To reference FishySteamworks from code, add `"FishySteamworks"` to the asmdef too.

### The session

1. **Play over Steam:** call `SteamService.Current.TryStart()`. If it is true, make the `SteamLobby` (once), load `LanternNetworkSteam` in place of `LanternNetwork`, and call `lobby.Create()` once the server has started. If it is false, show `Problem` and play locally. Steam must be running **before** the network starts.
2. **The Host's own player** needs no change: FishySteamworks ignores the address when the same game is the server.
3. **Invite button:** `lobby.OpenInviteWindow()`. Show `lobby.Message` if it returns false.
4. **`HostFound`:** if a game is running, leave it and wait until the session is idle. Then join with the address `hostSteamId.ToString()` on the Steam prefab. Give this its own method, such as `JoinSteam(ulong)`, so it does not go through the check for typed addresses.
5. **Leaving:** call `lobby.Leave()` when a game ends. **Except** when you are ending it because of `HostFound`: the lobby has already moved to the new one, and `Leave()` would drop it.
6. **Waiting longer:** a first connection through Steam can take longer than over the local network. Allow about 20 seconds before giving up. Keep that timer: FishySteamworks' own connection timeout does not work.
7. **Quitting:** subscribe to `SteamService.Current.Stopping` and stop the network there, so it closes while Steam still works.

Screens keep talking only to the session, so they still do not know which connection is used.
