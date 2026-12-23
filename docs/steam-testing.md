# Testing Steam invitations

## Where this stands

The Host can invite a friend from the pause menu, and the friend joins through Steam. Tests check this with a pretend Steam and the local network.

**No real Steam connection has ever run.** The PC that wrote this code has no Steam client, so lobbies, invitations, the friend window and play over Steam are all **not tested**.

### When the game uses Steam

- A **built game**, started the normal way, uses Steam if Steam is running when you press **Play**.
- Closing Steam ends a game that was using it. Closing means **Steam > Exit**: the window's **X** only hides Steam. You can open it again without restarting the game.
- The **Unity Editor** and command-line starts (`-lantern-play`, `-lantern-join`) never use Steam.
- **Play** without Steam works as usual. **Join** with a typed address always uses the local network.

## One-PC check (about 5 minutes)

1. Install Steam from <https://store.steampowered.com>, open it and sign in.
2. Open the project: `unity open ./game` (close it again before running tests from a terminal).
3. In Unity choose **Window > General > Test Runner** and pick the **PlayMode** tab.
4. Find `RealSteamTests`, click `RealSteamOpensAMarkedLobby` and press **Run Selected**.

A green tick means this PC can start Steam and open a lobby marked as ours. Steam may show you as playing "Spacewar" (Valve's test app) until you close Unity. That is expected.

Nobody has run this test yet, so a failure may be a mistake in the test or our code, not in your setup.

If it fails, the message says why. The Editor learns which Steam app this is from `game/steam_appid.txt`, which is already in the project and contains only `480`. Do not delete it.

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

The game tells Steam it is app 480 by itself, so it should not need a `steam_appid.txt` file. If it says Steam could not start, put a text file with that name, containing only `480`, next to the game's `.exe`.

### Add the game to Steam and turn the overlay on

The friend list is drawn by the **Steam overlay**, which normally appears only in games started from Steam. So on **both PCs**:

1. **Steam > Settings > In Game > Enable the Steam Overlay while in-game**.
2. **Games > Add a Non-Steam Game to My Library > Browse**, pick the game's `.exe` and add it.
3. Start the game from your Steam library. Press **Shift + Tab** to check that the overlay appears.

### The test

Start Steam on both PCs first, then the game on both PCs. Leave PC B on the start screen.

| Step | What you should see |
|---|---|
| PC A: press **Play** | You are in the room, playing as Host |
| PC A: press **Escape** (controller: **Start**) | The pause menu shows Resume, **Invite a friend**, Controls, Settings and Leave |
| PC A: choose **Invite a friend** | Steam's friend list opens over the game |
| PC A: invite the other account | PC B gets a Steam notification about an invitation to Spacewar |
| PC B: accept it | PC B says "Joining...", then joins PC A's room, and each player sees both Lantern Spirits |
| PC B: open the pause menu | There is no Invite button for a Guest |
| PC B: choose **Leave** | PC A keeps playing |
| PC A: invite again, PC B: accept | PC B is back in the room |
| PC A: choose **Leave** | PC B returns to the start screen with "The Host left the game." |
| Both PCs: press **Play**. PC A invites; PC B accepts while still in its own game | PC B leaves its own game and joins PC A |
| PC A: while hosting, choose **Steam > Exit** | Within about 10 seconds both PCs return to the start screen. PC A says "Steam closed, so the game ended." and PC B says "Lost the connection to the Host." |
| PC A: with Steam still closed, press **Play**, then choose **Invite a friend** | Playing alone works. A message says Steam is not running and what to do |
| PC A: choose **Leave**, open Steam again, wait a few seconds, press **Play** and invite; PC B: accept | PC B joins, without either game being restarted |

Best of all, repeat it with the two PCs on **different internet connections** (for example one on a phone hotspot), so the traffic really goes through Steam's relay.

Accepting an invitation while the game is **closed** is not supported: Steam would start Spacewar, not this game.

### What to watch

Nobody has seen these with real Steam. Note which happen:

- Does Steam start without a `steam_appid.txt` next to the built game?
- Is a real invitation ever called "for a different game"? That would mean the lobby's details arrive after the game looks at them.
- Do the friend list and invitations still work when the game is started as a non-Steam game?
- Does an invitation sent in the first seconds after opening the game work? Steam's overlay and relay take a moment to get ready.
- When you choose **Steam > Exit** during a game, does the game stay open? Steam may close a game it started itself.

### If something goes wrong

- The game writes a log at `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Project Lantern\Player.log`. Lines from this project start with `[Lantern]`. Keep the logs from both PCs.
- "Steam is not running": start Steam and sign in first. If one program runs "as administrator" and the other does not, they cannot see each other.
- No invitation arrives: check that the two accounts are friends and both show as online.
- "Could not reach the Host through Steam": the game gives up after 20 seconds. Check that the Host is still playing, then ask for a new invitation.
