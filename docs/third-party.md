# Third-party code and files

Every package added from outside Unity, with its licence. Check the licence before adding another.

| What | Version | Source | Licence |
|---|---|---|---|
| FishNet (networking) | 4.7.5, commit `feab0ac4` | <https://github.com/FirstGearGames/FishNet> | FishNet's own licence, **not Apache-2.0** as the research says. It allows royalty-free use in developed games, but not for making another networking product |
| Steamworks.NET (C# for Steam) | 2025.165.0, commit `ea51b029` | <https://github.com/rlabrecque/Steamworks.NET> | MIT. Commercial use allowed; keep the notice |
| FishySteamworks (Steam connection for FishNet) | release 4.1.1, commit `21e85824` | <https://github.com/FirstGearGames/FishySteamworks> | BSD 2-Clause. Commercial use allowed; the game must include the notice. Copy in `game/Assets/ThirdParty/FishySteamworks` |
| Parts inside FishNet: GameKit, code analysis, benchmark demo | the ones in 4.7.5 | come with FishNet | BSD 2-Clause (GameKit) and MIT (the other two). Commercial use allowed; keep the notices |
| Newtonsoft.Json (a Unity package that FishNet needs) | the one Unity installs | Unity Package Manager | MIT. Commercial use allowed; keep the notice |
| Valve's `steam_api64.dll` (comes inside Steamworks.NET) | the one in 2025.165.0 | Valve's Steamworks SDK | **Not MIT.** It belongs to Valve, under the [Steamworks SDK Access Agreement](https://partner.steamgames.com/documentation/sdk_access_agreement) |

**Only for testing the rules on a developer's PC** (`tools/rules`). None of it is in the game or its zip, and the versions are held by `packages.lock.json`:

| What | Version | Source | Licence |
|---|---|---|---|
| NUnit | 3.14.0 | <https://www.nuget.org/packages/NUnit/3.14.0> | MIT |
| NUnit3TestAdapter | 4.6.0 | <https://www.nuget.org/packages/NUnit3TestAdapter/4.6.0> | MIT |
| Microsoft.NET.Test.Sdk, and what it brings | 17.14.1 | <https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.1> | MIT |

## Before selling the game

- **Valve's DLL:** you may ship it with a game once you have joined Steamworks and accepted Valve's agreement, which you must do anyway to publish on Steam. Do not treat the MIT licence of Steamworks.NET as covering it.
- **Notices:** put the Steamworks.NET (MIT) and FishySteamworks (BSD 2-Clause) notices in a credits screen or a text file shipped with the game. Do the same for FishNet and the two rows under it. `tools/build.py` already puts all of these in `THIRD-PARTY-NOTICES.txt`; add a new package to its `NOTICES` list too.
- **Test app 480:** Valve's public test app is for development only. The released game needs its own App ID.
