# FishySteamworks

The Steam connection for FishNet, copied from <https://github.com/FirstGearGames/FishySteamworks>.

- Release: **4.1.1**, commit `21e858249249e2c322365fe9fefbe865f290b0d9`.
- Do not update to `main` as it was on 2026-12-23 (`96c0c4cd`): it does not compile, because `ServerSocket.cs` calls a `Clear()` method that does not exist. The fix it meant to add only matters when one connection object hosts twice; our session makes a new network for every game.
- Licence: BSD 2-Clause, in `LICENSE.txt`. Commercial use is allowed. A game we give to players must include that notice in its credits or documents.
- The `.cs` files are unchanged. We added `FishySteamworks.asmdef`, and left out `package.json`, the change log and the `SteamManager` package (we use our own `SteamService`).

To update it, replace the `.cs` and `.meta` files with a newer copy and change the commit above.
