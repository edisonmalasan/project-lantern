# Unity networking choice for Project Lantern

Research date: **2026-12-22**. Target editor: **Unity 6.7 LTS (`6000.7.1f1`)**, 2D (`Physics2D`), Windows first, 1–4 players (**Host** plus up to three invited **Guests** on Steam), 8 GB RAM development PC, $0 paid services budget. Terms match [GLOSSARY.md](../../GLOSSARY.md) and decisions match [docs/design.md](../design.md).

> **Correction (2026-12-23):** FishNet uses its own licence, not Apache-2.0. It allows free use in games but not in competing networking products. See [third-party.md](../third-party.md).
>
> **Correction (2026-12-22):** the current Steamworks.NET release is `2025.165.0`, not `20.0.0` as written below. See [ADR 0001](../adr/0001-players-own-their-movement.md).

## Summary and recommendation

**Recommendation:** Use **[FishNet](https://github.com/FirstGearGames/FishNet)** (`4.7.5R`, Apache-2.0) with its built-in **Tugboat** transport for local development, and add **[FishySteamworks](https://github.com/FirstGearGames/FishySteamworks)** (`4.1.1`) plus **[Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET)** (`20.0.0`) for Steam invitations and free relay.

Project Lantern needs a player-hosted 2D action platformer with zero recurring server bills, low memory use on an 8 GB PC, and a responsive physics-like **Tether** at 50–150 ms round-trip latency. FishNet is free with no player-count limits, supports **Host** mode and owner-controlled movement out of the box, includes free 2D physics prediction (`PredictionRigidbody2D`) if the **Tether** needs it later, swaps from local UDP to Steam without rewriting gameplay, and can run a **Host** plus a **Guest** inside one headless test process. Start with owner-controlled movement, **Host** authority for bosses and rewards, and a soft-spring **Tether**. Smoke-test FishNet compilation on `6000.7.1f1` first, as Unity 6.7 specifically is unverified.

---

## 1. Library comparison

### Summary matrix

| Criterion | Netcode for GameObjects (NGO) | FishNet | Mirror | Netcode for Entities (Unity Netcode) | Photon Fusion 2 |
|---|---|---|---|---|---|
| **Current version & date** | `3.2.1` ([2026-11-05](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.2/manual/changelog.html)) | `4.7.5R` ([~2026-12-07](https://github.com/FirstGearGames/FishNet/releases)) | `v96.11.6` ([2026-11-18](https://github.com/MirrorNetworking/Mirror/releases)) | `7.3.0` (2026-12-06; `com.unity.netcode` docs) | `2.1.4 Stable` ([2026-10-26](https://doc.photonengine.com/fusion/current/getting-started/sdk-download)) |
| **Unity 6.7 (`6000.7`) support** | **Verified** (`3.0.0+` targets `6000.7.0b1+`) | Unity 6 LTS supported; **6.7 specifically unverified** | Unity 6 supported; **6.7 specifically unverified** | **Verified** (`7.x` targets Unity `6.7+`) | Unity 6 certified; **6.7 specifically unverified** |
| **Listen-server (Host) support** | Yes (`StartHost`) | Yes (`ServerManager` + `ClientManager`) | Yes (`StartHost`) | Yes (`Single World Host` mode in `7.x`) | Yes (`GameMode.Host`) |
| **Licence & cost** | Unity Companion License; free for Unity games | **Apache-2.0** core (free, no CCU cap); optional Pro ($50 Asset Store / Sponsors) | **MIT** (free, no CCU cap) | Unity Companion License; free for Unity games | Commercial proprietary; free up to **100 CCU** (1 app), then paid ($95/yr +100 CCU Plus or ~$0.50/CCU/mo) |
| **CSP & rollback for `Physics2D`** | Partial/experimental via `com.unity.netcode` `7.3` (`NETCODE_GAMEOBJECT_PHYSICS2D_EXPERIMENTAL`); native stream targets 3D | **Yes, built into free core** (`Prediction Type = Rigidbody2D`, `PredictionRigidbody2D`, `NetworkCollision2D`) | **No** (snapshot interpolation only; custom CSP required) | **Experimental** (`GhostPhysicsCore2DBody` define); built-in prediction targets 3D DOTS `Unity Physics` | **Yes** (`RunnerSimulatePhysics2D` in Host Mode via Physics Addon; Forecast Physics 2D in Shared Mode) |
| **Owner-controlled movement** | Yes (`NetworkTransform` Owner Authority / `ClientNetworkTransform`) | Yes (`NetworkTransform` Owner Authority) | Yes (`NetworkTransform` `SyncDirection.ClientToServer`) | **No** (strictly server-authoritative) | Only in **Shared Mode** (`StateAuthority`); Host Mode is server-authoritative |
| **Steam transport & SDR** | Community-maintained (`com.community.netcode.transport.facepunch` / `.steamnetworkingsockets`); SDR yes; NGO 3.2 compatibility unverified | `FishySteamworks` (`4.1.1`, Aug 2024) or `Fishpunch` (FishNet `4.7+`); SDR yes; Unity 6 compatible | `FizzySteamworks` (`v5.0.1`, Nov 2021) / `FizzyFacepunch` (Jul 2022); SDR yes; **no official Unity 6 release** | **None** (requires custom `INetworkDriverConstructor` over `SteamNetworkingSockets`) | **Not supported** (locked to Photon Cloud; Steam supported only for auth tickets) |
| **Documentation quality** | Polished Unity manual, but churns fast after NGO 3.0 rewrite | Clean [GitBook](https://fish-networking.gitbook.io/docs) + thorough XML IDE tooltips; fewer YouTube beginner guides | Huge legacy tutorial/Q&A ecosystem; [GitBook](https://mirror-networking.gitbook.io/docs) can feel fragmented across versions | Sparse for 2D / GameObject workflows; assumes DOTS expertise | High-quality official docs, samples, and topology guides |
| **Single-process headless Host + Client test** | **Yes** (`NetcodeIntegrationTest` in PlayMode `-batchmode -nographics`) | **Yes** (supports multiple `NetworkManager` instances in one process over `Tugboat`) | **Limited** (static singletons; requires `MemoryTransport` and careful teardown) | **Yes** (multiple ECS worlds: `ServerWorld` + `ClientWorld` in one process) | **Best-in-class** (`PeerMode.Multiple` runs multiple `NetworkRunner`s in `-batchmode -nographics`) |

### Library-by-library notes

#### 1. Netcode for GameObjects (`com.unity.netcode.gameobjects`)
- **Version & Unity 6.7:** Version `3.0.0` (2026-09-14) raised the minimum editor to `6000.7.0b1` (Unity 6.7 LTS) and took a **hard dependency on `com.unity.netcode` 7.0.0** (pulling in `Entities`, `Burst`, and `Collections`) ([NGO 3.1 changelog](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.1/manual/changelog.html); latest verified patch is `3.2.1` on 2026-11-05, [NGO 3.2 changelog](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.2/manual/changelog.html)).
- **Physics2D & Authority:** Supports owner-authoritative `NetworkTransform` and `NetworkRigidbody2D` (sets non-owners kinematic). NGO `3.x` adds `GhostBehaviour` prediction bridging `com.unity.netcode`, where `Physics2D` (`GhostPhysicsCore2DBody`) is still gated behind `NETCODE_GAMEOBJECT_PHYSICS2D_EXPERIMENTAL` as of `7.3.0`.
- **Steam transport:** Hosted in [Unity-Technologies/multiplayer-community-contributions](https://github.com/Unity-Technologies/multiplayer-community-contributions) (`com.community.netcode.transport.facepunch` and `com.community.netcode.transport.steamnetworkingsockets`), using Steam Networking Sockets / SDR. Community-maintained (not officially supported by Unity); commits addressed NGO 2.x and Unity 6, and clean compatibility with NGO `3.2.1`'s refactored namespaces/assemblies is **unverified**.
- **Automated testing:** Official `Unity.Netcode.TestHelpers.Runtime` (`NetcodeIntegrationTest`) runs multi-instance Host + Client PlayMode tests inside one `-batchmode -nographics` process when `com.unity.netcode.gameobjects` is added to `testables` in `manifest.json`.
- **Fit for Project Lantern:** Pulling `Entities` + `Burst` + `Collections` into a beginner's 2D project increases compile time, memory pressure on 8 GB RAM, and API churn right after the 3.0 convergence.

#### 2. FishNet (`FirstGearGames/FishNet`)
- **Version & Unity 6.7:** Latest GitHub release is [`4.7.5R`](https://github.com/FirstGearGames/FishNet/releases) (published ~2026-12-07). Officially supports Unity 6 LTS, with `4.7.5R` adding Unity 6 / CoreCLR prep fixes; compatibility specifically on `6000.7.1f1` (released 2026-12-09) is **unverified** and must be compile-tested first.
- **Licence & cost:** Core framework is **Apache-2.0** (free for commercial games, no CCU limits). Optional **FishNet Pro** ($50 on Unity Asset Store or via GitHub Sponsors/Patreon) adds server-side collider rewind (`RollbackManager` for hitscan/overlap lag compensation on 2D/3D colliders), which a co-op melee/Tether game does not need to start.
- **Physics2D CSP & Authority:** Built-in client-side prediction (`[Replicate]` / `[Reconcile]`) natively supports `Rigidbody2D` via `NetworkObject` (`Prediction Type = Rigidbody2D`), `PredictionRigidbody2D`, `NetworkCollision2D`, and `NetworkTrigger2D` ([FishNet Docs](https://fish-networking.gitbook.io/docs)). `TimeManager` steps physics on network ticks (`PhysicsMode = TimeManager`). Also supports simple **Owner Authority** on `NetworkTransform`.
- **Steam transport:** Two active options with SDR relay:
  - [`FirstGearGames/FishySteamworks`](https://github.com/FirstGearGames/FishySteamworks) (`v4.1.1`, 2024-08-26), built on [`Steamworks.NET`](https://github.com/rlabrecque/Steamworks.NET) (1-to-1 with Valve C++ docs). Exact runtime status on `FishNet 4.7.5R` + `6000.7.1f1` is **unverified** until tested.
  - [`maxkratt/fishpunch`](https://github.com/maxkratt/fishpunch) (requires Unity `2022.3+`, FishNet `4.7+`, `Facepunch.Steamworks 2.5.2+`; replaces the older `FirstGearGames/FishyFacepunch` last updated 2024-12-10). Exact last commit date of `fishpunch` is **unverified**.
- **Automated testing:** Unlike singleton-locked libraries, FishNet allows multiple `NetworkManager` instances in one process, so a PlayMode test in `-batchmode -nographics` can spin up a Host `NetworkManager` and a Guest `NetworkManager` talking over `Tugboat` (`127.0.0.1`) in a single process.

#### 3. Mirror (`MirrorNetworking/Mirror`)
- **Version & Unity 6.7:** Latest release [`v96.11.6`](https://github.com/MirrorNetworking/Mirror/releases) (2026-11-18). Supports Unity 6; `6000.7.1f1` specifically is **unverified**.
- **Licence & physics:** **MIT License** (free). Supports Client Authority on `NetworkTransform`, but has **no built-in client-side prediction or rollback** for `Physics2D`—only snapshot interpolation.
- **Steam transport:** [`Chykary/FizzySteamworks`](https://github.com/Chykary/FizzySteamworks) (`v5.0.1`, 2021-11-24) and [`Chykary/FizzyFacepunch`](https://github.com/Chykary/FizzyFacepunch) (2022-07-05) have **no official Unity 6 releases**; using them on Unity 6 requires copying source folders manually or relying on unvetted forks.
- **Automated testing:** Uses static singletons (`NetworkServer`, `NetworkClient`, `NetworkManager.singleton`), so single-process tests rely on `MemoryTransport` with strict teardown rather than independent socket-connected `NetworkManager` pairs.

#### 4. Netcode for Entities / Unity Netcode (`com.unity.netcode`)
- **Version & Unity 6.7:** Rebranded from "Netcode for Entities" to **Unity Netcode** (`com.unity.netcode`), version `7.3.0` (2026-12-06), built for Unity `6.7+`. Includes `Single World Host` mode and built-in prediction/rollback.
- **Dealbreakers for Project Lantern:** Strictly **server-authoritative** (no owner-controlled movement); built for DOTS/ECS rather than 2D GameObjects/cut-out skeletal animation; `Physics2D` ghost support is experimental (`NETCODE_GAMEOBJECT_PHYSICS2D_EXPERIMENTAL`); and it has **no Steam transport**—you would have to write a custom `INetworkDriverConstructor` over `SteamNetworkingSockets`.

#### 5. Photon Fusion 2
- **Version & Unity 6.7:** [`2.1.4 Stable`](https://doc.photonengine.com/fusion/current/getting-started/sdk-download) (2026-10-26). Certified for Unity 6; `6000.7.1f1` specifically is **unverified**.
- **Physics2D & Testing:** Offers `RunnerSimulatePhysics2D` (prediction/rollback in Host Mode) and `Forecast Physics 2D` (Shared Mode), and its `PeerMode.Multiple` is the cleanest single-process headless multi-client test setup available.
- **Dealbreakers for Project Lantern:** Commercial proprietary SDK locked to Photon Cloud. **Cannot use Steam Networking Sockets or Steam SDR** (Steam is limited to authentication tickets). Free tier caps at **100 CCU** for one app (20 CCU standard dev); exceeding 100 concurrent players requires paid plans (~$95/year for +100 CCU Plus, or ~$0.50/CCU/month), violating the $0 paid-services rule and creating ongoing costs if a $15 co-op game succeeds.

---

## 2. Movement authority: hybrid vs full Host authority

| Dimension | (a) Owner-controlled movement + Host combat/world authority | (b) Full Host authority + client-side prediction & rollback |
|---|---|---|
| **Local feel (platforming)** | **0 ms input latency**, identical to single-player Silksong-style movement; never snaps or rubber-bands during jumps, dashes, or wall slides | 0 ms **when predictions match**, but any missed timing or external knockback causes sudden rollback snaps 50–150 ms later |
| **Remote player look** | Smoothly interpolated on peers (looks 50–100 ms behind real time, normal in co-op) | Also interpolated for non-owners; local owner still snaps on misprediction |
| **2D `Physics2D` reliability** | High: `Physics2D` runs normally on each owner's machine with zero cross-machine floating-point drift | Fragile: Unity `Physics2D` (Box2D) is not bit-exact across machines; small collisions or coyote-time edge differences trigger repeated rollbacks |
| **Cheating / safety** | A **Guest** could spoof their own position; **Host** still decides boss HP, **Boss Parts**, damage, **Light**, **Quest** state, and **World** saves | **Host** validates every movement step, preventing speed/teleport hacks |
| **Complexity for a beginner** | **Low**: standard Unity movement script + owner-authoritative `NetworkTransform` + Host RPCs for hits/pickups | **High**: tick buffers, input structs, deterministic controllers, `PredictionRigidbody2D` replay, and smoothing visual offsets |

**Verdict for Project Lantern:** Choose **(a) Owner-controlled movement + Host authority for combat, bosses, Light, and World state**.

In [Gabriel Gambetta's Client-Server Architecture series](https://www.gabrielgambetta.com/client-server-game-architecture.html) and [Glenn Fiedler's State Synchronization guide](https://gafferongames.com/post/state_synchronization/), full server authority with prediction and rollback exists primarily to stop untrusted strangers from cheating in competitive games. Project Lantern is **friends-only co-op** (up to 4 invited Steam friends, with cosmetic-only Rivalry awards per [docs/design.md](../design.md)), **precision 2D platforming** (where a 1-pixel rollback snap on a platform ledge ruins feel), and built by a **solo Unity beginner**. Letting each player's PC own its **Lantern Spirit** movement while the **Host** arbitrates enemy AI, boss hits, **Boss Parts**, **Light**, **Quests**, and **World** saves avoids 90% of netcode jitter while keeping shared progression safe from desync.

---

## 3. Synchronising the Tether

### Real-world context from shipped games and developer posts

- **[*Heave Ho 2* (Le Cartel Studio / coherence)](https://coherence.io/):** In their case study *"Physics Impossible: Bringing Heave Ho 2 online"*, a 3-person studio and one coherence engineer brought chaotic hand-grabbing and rope-swinging co-op online. Networked tethers suffer from **error amplification**: a small positional lag on one player stretches the constraint across the link and can launch the partner violently on rollback.
- **[*Teardown* multiplayer (Dennis Gustafsson)](https://blog.voxagon.se/2026/03/13/teardown-multiplayer.html):** Uses a hybrid split—reliable, deterministic command streams for shared world-changing interactions paired with standard state sync for individual player transforms.
- **[*Unravel Two*](https://coherence.io/) & *Chained Together*:** *Unravel Two* used spring-damper yarn physics strictly in local couch co-op; *Chained Together* uses host-authoritative constraints where high speeds or latency risk joint stretching.
- ***Worms* (Ninja Rope), *SpeedRunners*, and *Halo Infinite* (Grappleshot):** Show two practical rules for fast movement tethers: predict the local player's swing arc immediately, and keep terrain/hook anchors deterministic or cleanly state-synced so hooks never snap awkwardly.

### Three concrete Tether designs for Project Lantern

#### Option 1: Clamped Soft-Spring Tether (Owner-Controlled Movement + Reliable Action RPCs) — **Recommended first**
- **How it works:** Both **Lantern Spirits** keep owner-controlled movement. When a **Tether** attaches between Player A and Player B (or to a glowing hook or enemy), the attachment/detachment is confirmed by a reliable RPC through the **Host**. While tethered, each player's local controller reads the partner's latest interpolated position and applies a **clamped elastic spring force / velocity pull** whenever distance exceeds the Tether's taut length. Discrete actions—like a **rescue yank** or passing **Light**—fire reliable RPCs that apply a clean one-shot impulse on the recipient's owning PC.
- **At 50–150 ms RTT:** Local jumping and swinging feel **0 ms instantaneous**. Because the partner's interpolated position lags by ~50–120 ms, fast opposite dashes make the visual thread look slightly stretched for a fraction of a second before the spring pulls them back together.
- **Under packet loss:** If a few position updates drop, the partner briefly slows/extrapolates and the spring force temporarily over- or under-pulls—**clamping the maximum acceleration per frame** prevents physics explosions. Reliable RPCs guarantee attach, yank, and release never get lost.

#### Option 2: Full Host-Simulated Joint with `PredictionRigidbody2D` Rollback
- **How it works:** Both tethered players switch into FishNet `[Replicate]`/`[Reconcile]` physics bodies (`PredictionRigidbody2D`) connected by a 2D distance/spring joint simulated authoritatively on the **Host**, while each **Guest** predicts its own inputs and guesses the partner's latest input.
- **At 50–150 ms RTT:** Whenever the partner suddenly jumps, dashes, or cuts the **Tether**, the **Guest** mispredicts the partner for half an RTT (25–75 ms) + jitter, then rolls back and replays—causing visible **two-player snaps and rubber-banding** during tight platforming.
- **Under packet loss:** Dropped input packets force multi-tick `Physics2D` resimulations on every tick until recovered, spiking CPU cost and amplifying jitter across the joint.

#### Option 3: Active-Actor Anchor Model (Asymmetric Grapple / Rescue Authority)
- **How it works:** Hooks and enemies act as simple static/Host-synced anchors (zero mutual conflict). Between two players, the **Tether** is never symmetric every frame: either one player requests a **swing anchor** (constraining *only the swinger's* arc around the partner's interpolated position without pulling the partner off a ledge), or triggers a **rescue pull** (sending an explicit reliable impulse RPC to reel the partner or **Ghost** in).
- **At 50–150 ms RTT & packet loss:** Zero tug-of-war jitter and zero physics explosions; behaves identically to a single-player grappling hook plus a reliable pull command. Trade-off: two mid-air players cannot simultaneously counterbalance each other's weight like a true two-body pendulum.

**What to build first:** Start with **Option 1 (Clamped Soft-Spring Tether + Reliable Rescue/Light RPCs)**. It keeps platforming crisp, handles all three Tether targets (friends, hooks, enemies) with one code path, and fits Step 1's playtest gate ([docs/design.md](../design.md)). If mutual mid-air swings feel too elastic during the Step 1 friend playtest, add Option 3's anchor-lock flag during active swings—or selectively move *only* tethered state onto FishNet's `PredictionRigidbody2D` (Option 2) without changing networking libraries.

---

## 4. Testing on 8 GB RAM

### Options for running two players on one 8 GB PC

| Option | How it works | Documented / typical RAM | Verdict on 8 GB (~7 GB usable) |
|---|---|---|---|
| **Multiplayer Play Mode (`com.unity.multiplayer.playmode`, `3.0.0`, Feb 2026)** | Runs up to 3 virtual Editor instances alongside the main Editor ([MPPM 3.0 changelog](https://docs.unity3d.com/Packages/com.unity.multiplayer.playmode@3.0/manual/changelog.html)) | Practical minimum **16 GB RAM** (32 GB recommended) + 30+ GB SSD for virtual library clones | **Avoid.** Will exhaust 7 GB usable RAM, thrash Windows pagefile, and violate [CLAUDE.md](../../CLAUDE.md) ("never run more than one Unity Editor at a time"). |
| **1 Built Player + 1 Unity Editor** | Build a Windows executable (Step 1 room), then run the Editor as Host/Guest and the `.exe` as the second player | Unity 6 Editor minimum is **8 GB RAM**; small 2D built player adds ~250–600 MB | **Tight but workable** for Step 1 if browsers/other apps are closed and the test scene stays lightweight. |
| **Headless Host (`-batchmode -nographics`) + 1 Built Player (or Editor)** | Build with Unity **Dedicated Server** sub-target (or launch `.exe -batchmode -nographics`) for Host, plus 1 graphical Guest | Headless minimal Unity server uses **~150–250 MB RAM** (~250–600 MB average) | **Best manual 2-player workflow** when testing two standalone `.exe` builds (~<1 GB total with Editor closed), or saves RAM alongside the Editor. |
| **In-process Host + Client automated tests** | Unity Test Framework PlayMode launched via `Unity.exe -batchmode -nographics -runTests` running two FishNet `NetworkManager`s over `Tugboat` (`127.0.0.1`) | **One Unity process only** (no graphics device, no second Editor or build) | **Primary automated workflow.** Safe for 8 GB RAM and works directly with AI coding agents via the `unity` CLI. |

### Simulating 50–150 ms latency and packet loss

1. **Inside FishNet (quickest):** Enable the **Latency Simulator** built into FishNet's `TransportManager` ([FishNet Docs](https://fish-networking.gitbook.io/docs)) to inject round-trip latency (e.g., 50–150 ms), packet loss (e.g., 1–5%), and out-of-order delivery—including on Host-to-local-Guest testing if desired.
2. **External Windows tool (most realistic):** Use **[clumsy](https://github.com/jagt/clumsy/releases)** (unverified exact latest version; widely cited in Unity multiplayer workflows) on Windows to filter local UDP loopback or Steam ports for standalone `.exe` builds, testing real socket jitter and packet drops outside the Unity Editor.
3. *(Reference)* NGO uses `com.unity.transport`'s `NetworkSimulator` (via `com.unity.multiplayer.tools`), and Mirror provides a `LatencySimulation` transport wrapper.

---

## 5. Steam during development

### Testing Steam invitations before paying the $100 fee

- **Yes, you can test before paying.** Downloading the **Steamworks SDK** is free and does not require paying the $100 recoupable [Steam Direct fee](https://partner.steamgames.com/doc/gettingstarted/directfee).
- Valve provides **[App ID 480 (*Spacewar*)](https://partner.steamgames.com/doc/sdk/spacewar)** inside the SDK specifically as a public sandbox. Placing a `steam_appid.txt` file containing `480` next to your executable (or project root during Editor runs) lets you initialize Steamworks, create Steam Lobbies, send friend invitations via the Steam overlay, and connect over **[Steam Datagram Relay (SDR)](https://partner.steamgames.com/doc/features/multiplayer/datagramrelay)** at $0 cost.

### Limits of App ID 480 (*Spacewar*)

1. **Invite branding & launch:** Invites appear to friends as **"Spacewar"**, not Project Lantern, and joining works cleanly when both players already have your local build open (inviting a friend who does not have the game running tries to launch Spacewar).
2. **Shared global lobby pool:** Thousands of developers (and third-party wrappers) test on App ID 480 concurrently. Any lobby query without a unique custom key/value filter (e.g., `project_lantern_build_id`) will return strangers' lobbies.
3. **No isolated backend data:** Cloud saves, stats, and leaderboards on 480 collide with other testers. You do not get your own store page, Depot, or isolated App ID until you pay the $100 Steam Direct fee.
4. **Two-PC or two-account requirement:** Testing real Steam friend invitations requires two distinct Steam accounts (e.g., a friend's PC, or a second Steam account on another device), because one logged-in Steam client cannot invite itself.

### Local connection first, Steam later—without rewriting?

- **Yes.** FishNet (like NGO and Mirror) separates gameplay code (`NetworkBehaviour`, RPCs, `SyncVar`, `PredictionRigidbody2D`) from the low-level **Transport** (`Tugboat` vs `FishySteamworks` / `Fishpunch`).
- Build Step 1 using **`Tugboat`** (`127.0.0.1` UDP) so automated headless tests and 8 GB local builds need zero Steam client overhead. Optionally wrap it in FishNet's built-in **`Multipass`** transport from day 1.
- When you add Steam invitations, you only swap/add `FishySteamworks` on `NetworkManager` and write a small **session bootstrapper** (~100–200 lines) that creates a Steam Lobby, handles `GameLobbyJoinRequested_t`, and passes the **Host**'s `CSteamID` (`ulong`) to `ClientManager.StartConnection(...)`. Gameplay, boss combat, saves, and **Tether** code do not change.
- *(Note: Photon Fusion cannot do this—its netcode is permanently tied to Photon Cloud.)*

---

## 6. Recommended stack and risks

- **Core networking library:** **[FishNet](https://github.com/FirstGearGames/FishNet)** `4.7.5R` (Apache-2.0)  
  - **Install source (Unity Package Manager Git URL):** `https://github.com/FirstGearGames/FishNet.git?path=Assets/FishNet`
- **Local & automated-test transport:** **Tugboat** (included inside FishNet, built on LiteNetLib; optionally paired with FishNet's built-in **Multipass**).
- **Steamworks C# wrapper (add when testing invites):** **[Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET)** `20.0.0+` (MIT)  
  - **Install source (UPM Git URL):** `https://github.com/rlabrecque/Steamworks.NET.git?path=/com.rlabrecque.steamworks.net#20.0.0` *(check latest `20.x` tag when installing)*
- **Steam transport (add alongside Steamworks.NET):** **[FishySteamworks](https://github.com/FirstGearGames/FishySteamworks)** `4.1.1` (check GitHub releases for any newer `4.x` patch; alternative if you prefer Facepunch syntax: **[maxkratt/fishpunch](https://github.com/maxkratt/fishpunch)** via `https://github.com/maxkratt/fishpunch.git` + Facepunch.Steamworks `2.5.2+`).
- **Steam latency/loss testing tool (outside Unity):** **clumsy** on Windows (for standalone `.exe` packet-loss/delay testing), alongside FishNet's built-in `TransportManager` **Latency Simulator**.

### Main risk

1. **Unity `6000.7.1f1` + `FishySteamworks` (`4.1.1`) integration unverified:** Unity 6.7 LTS released on 2026-12-09, two days after FishNet `4.7.5R` (2026-12-07), and `FishySteamworks` `4.1.1` has not had a tagged release since 2024-08-26. One of them could hit a minor compile warning or API break on `6000.7.1f1`.
2. **Tether feel at 50–150 ms RTT:** Two moving players linked by a spring still feel a brief visual stretch during sudden opposite dashes; only real 2-player playtesting with simulated 100–150 ms RTT (the Step 1 gate) can prove whether Option 1 feels crisp enough.

### What would make me change this recommendation

- **FishNet `4.7.5R` fails to compile or run PlayMode tests on `6000.7.1f1`**, or **`FishySteamworks` / `Fishpunch` breaks on `6000.7.1f1`** without a quick fix -> switch to **NGO `3.2.1`** (native `6000.7` support), provided a quick spike confirms `com.community.netcode.transport.steamnetworkingsockets` compiles on NGO `3.2.1`.
- **The Step 1 playtest shows the soft-spring Tether feels unacceptable unless both players share strict deterministic/rolled-back `Physics2D`**, AND FishNet's `PredictionRigidbody2D` proves too noisy for the user -> switch to **Photon Fusion `2.1.4`** (`RunnerSimulatePhysics2D` + `PeerMode.Multiple`), **only if** the user agrees to accept Photon's 100 CCU free limit and pay for CCU if the game succeeds.

---

## 7. Unverified items

- **Unity `6000.7.1f1` specific compatibility** for FishNet `4.7.5R`, `FishySteamworks` `4.1.1`, `maxkratt/fishpunch`, Mirror `v96.11.6`, and Photon Fusion `2.1.4` (all list Unity 6 / Unity 6 LTS, not `6000.7.1f1` by exact patch number; Unity `6000.7` released 2026-12-09).
- **Exact release date / last commit date of `maxkratt/fishpunch`** (known to require FishNet `4.7+` and Facepunch.Steamworks `2.5.2+`, exact commit date not verified).
- **NGO `3.2.1` runtime compatibility** with `com.community.netcode.transport.facepunch` and `com.community.netcode.transport.steamnetworkingsockets` after NGO `3.0.0`'s assembly/namespace refactor.
- **Exact latest tag of `Steamworks.NET` beyond `20.0.0`** and exact latest release of `clumsy` on Windows.
