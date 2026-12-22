# Third-party code and files

Every package added from outside Unity, with its licence. Check the licence before adding another.

| What | Version | Source | Licence |
|---|---|---|---|
| FishNet (networking) | 4.7.5, commit `feab0ac4` | <https://github.com/FirstGearGames/FishNet> | FishNet's own licence, **not Apache-2.0** as the research says. It allows royalty-free use in developed games, but not for making another networking product |
| Steamworks.NET (C# for Steam) | 2025.165.0, commit `ea51b029` | <https://github.com/rlabrecque/Steamworks.NET> | MIT. Commercial use allowed; keep the notice |
| FishySteamworks (Steam connection for FishNet) | release 4.1.1, commit `21e85824` | <https://github.com/FirstGearGames/FishySteamworks> | BSD 2-Clause. Commercial use allowed; the game must include the notice. Copy in `game/Assets/ThirdParty/FishySteamworks` |
| Valve's `steam_api64.dll` (comes inside Steamworks.NET) | the one in 2025.165.0 | Valve's Steamworks SDK | **Not MIT.** It belongs to Valve, under the [Steamworks SDK Access Agreement](https://partner.steamgames.com/documentation/sdk_access_agreement) |

## Before selling the game

- **Valve's DLL:** you may ship it with a game once you have joined Steamworks and accepted Valve's agreement, which you must do anyway to publish on Steam. Do not treat the MIT licence of Steamworks.NET as covering it.
- **Notices:** put the Steamworks.NET (MIT) and FishySteamworks (BSD 2-Clause) notices in a credits screen or a text file shipped with the game. Do the same for FishNet.
- **Test app 480:** Valve's public test app is for development only. The released game needs its own App ID.
