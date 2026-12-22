# Testing Steam invitations

## Where this stands

The Host can invite a friend from the pause menu, and the friend joins through Steam. Tests check this with a pretend Steam and the local network.

**No real Steam connection has ever run.** The PC that wrote this code has no Steam client, so lobbies, invitations, the friend window and play over Steam are all **not tested**.

### When the game uses Steam

- A **built game**, started the normal way, uses Steam if Steam is already running when you press **Play**. Open Steam before the game.
- The **Unity Editor** and command-line starts (`-lantern-play`, `-lantern-join`) never use Steam.
- **Play** without Steam works as usual. **Join** with a typed address always uses the local network.

## One-PC check (about 5 minutes)

1. Install Steam from <https://store.steampowered.com>, open it and sign in.
2. Open the project: `unity open ./game` (close it again before running tests from a terminal).
3. In Unity choose **Window > General > Test Runner** and pick the **PlayMode** tab.
4. Find `RealSteamTests`, right-click `RealSteamOpensAMarkedLobby` and choose **Run**.

A green tick means this PC can start Steam and open a lobby marked as ours. Steam may show you as playing "Spacewar" (Valve's test app) until you close Unity. That is expected.

Nobody has run this test yet, so a failure may be a mistake in the test or our code, not in your setup.

If it fails, the message says why.

This test only runs when you pick it. The normal test command skips it. While Steam is open, the normal command also skips `TheRealSteamLibraryLoadsAndReportsSteamMissing`, which only makes sense without Steam.

## Two-PC test

### What you need

- Two Windows PCs, each with Steam installed.
- Two Steam accounts, one signed in on each PC. One account cannot invite itself.
- The two accounts must be Steam friends. A new account that has never spent money cannot send friend requests, so send the request **from your main account** and accept it on the new one.

### Get the game onto both PCs

1. In Unity on your main PC: **File > Build Profiles**, choose **Windows**, leave **Development Build** unticked, press **Build**, and pick a new empty folder.
2. Copy the whole folder to the second PC (USB stick or cloud drive).
3. If Windows asks whether to allow the game through the firewall, allow it.

The game tells Steam it is app 480 by itself, so it should not need a `steam_appid.txt` file. If it says Steam could not start, try putting a text file with that name, containing only `480`, next to the game's `.exe`.

### Turn the overlay on

The friend list is drawn by the **Steam overlay**. On both PCs: **Steam > Settings > In Game > Enable the Steam Overlay while in-game**.

The overlay may not appear in a game started by double-clicking its `.exe`. To check, press **Shift + Tab** in the game. If nothing appears, close the game, add it to Steam (**Games > Add a Non-Steam Game to My Library > Browse**, pick the game's `.exe`) and start it from your Steam library.

### The test

Start Steam on both PCs first, then the game on both PCs. Leave PC B on the start screen.

| Step | What you should see |
|---|---|
| PC A: press **Play** | You are in the room, playing as Host |
| PC A: press **Escape** (controller: **Start**) | The pause menu shows Resume, **Invite a friend** and Leave |
| PC A: choose **Invite a friend** | Steam's friend list opens over the game |
| PC A: invite the other account | PC B gets a Steam notification about an invitation to Spacewar |
| PC B: accept it | PC B says "Joining...", then joins PC A's room, and each player sees both Lantern Spirits |
| PC B: open the pause menu | There is no Invite button for a Guest |
| PC B: choose **Leave** | PC A keeps playing |
| PC A: invite again, PC B: accept | PC B is back in the room |
| PC A: choose **Leave** | PC B returns to the start screen with "The Host left the game." |
| Both PCs: press **Play**. PC A invites; PC B accepts while still in its own game | PC B leaves its own game and joins PC A |
| Close Steam on one PC, start the game, press **Play**, choose **Invite a friend** | A message says Steam is not running and what to do. Playing alone still works |

Best of all, repeat it with the two PCs on **different internet connections** (for example one on a phone hotspot), so the traffic really goes through Steam's relay.

Accepting an invitation while the game is **closed** is not supported: Steam would start Spacewar, not this game. Opening Steam while the game already waits on the start screen is not noticed until you press **Play**.

### If something goes wrong

- The game writes a log at `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Project Lantern\Player.log`. Lines from this project start with `[Lantern]`. Keep the logs from both PCs.
- "Steam is not running": start Steam and sign in first. If one program runs "as administrator" and the other does not, they cannot see each other.
- No invitation arrives: check that the two accounts are friends and both show as online.
- "Could not reach the Host through Steam": the game gives up after 20 seconds. Check that the Host is still playing, then ask for a new invitation.
