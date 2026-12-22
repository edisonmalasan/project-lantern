# Each player's PC controls its own movement; the Host decides everything else

Online play uses FishNet 4.7.5, with its local connection first and Steam added behind the same interface. Each player's own PC decides where their Lantern Spirit is, so jumps and dashes respond at once. The Host decides damage, Light, enemies, bosses, Boss Parts and the World.

## Considered options

- **Host controls all movement, with prediction and correction.** Stops cheating, but corrections cause visible snaps in a precise platformer, and it is much harder to build and debug.
- **Netcode for GameObjects.** Officially supports Unity 6.7, but version 3 brings in the Entities packages. It is the fallback if FishNet fails on Unity 6.7.
- **Photon Fusion.** Ties online play to a paid cloud service and cannot use Steam's relay.

## Consequences

- A Guest could cheat their own position. This is acceptable because players only join by invitation and rivalry prizes are decorations.
- FishNet has not been confirmed on Unity 6.7. The first task must prove it before anything is built on top.
- When Steam is added, use the current Steamworks.NET release (2025.165.0 on 2026-12-22), not the older version named in [the research](../research/unity-networking-choice.md).
