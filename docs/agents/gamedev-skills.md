# Game development skills

General game-making guides are installed on the development PC, outside this repo:

`C:\Users\Edison\.agents\skills\gamedev-skills\<name>\SKILL.md`

Before starting a task, read the "Read first" skills for it. They are advice: `docs/design.md`, `docs/first-fight.md`, the ADRs and `CLAUDE.md` win when they disagree. Much of the example code is for Godot, so take the idea, not the code. There is no Unity multiplayer skill: for networking, use the ADRs, the FishNet source and the tests.

| Task | Read first | Also useful |
|---|---|---|
| Any Unity code | `unity-csharp-scripting` | `unity-scriptableobjects` for data files |
| Movement, dash, Tether swing | `platformer`, `unity-physics` | `physics-tuning` |
| Controls and rebinding | `unity-input-system` | `input-systems` |
| Blade hits, knockback, screen shake | `game-feel` | `audio-design` |
| Boss and enemies | `game-ai` | `ai-behavior-trees-utility-ai`, only if a simple state machine is not enough |
| Rooms, gaps, hooks | `level-design`, `platformer` | `unity-tilemap-2d` once there is real art |
| Camera | `camera-systems` | `game-feel` for shake |
| Health display and menus | `game-ui-ux` | |
| Slow or stuttering game | `performance-optimization` | |
| Playtest build | `unity-build-pipeline` | `unity-build-size` |

Later, not for the first playable test: `create-game-assets`, `unity-animation`, `game-visuals`, `shader-programming` (art); `audio-design` (music); `save-systems`, `survival-crafting`, `rpg`, `dialogue-systems` (the full game's progression, crafting, Quests and saves); `game-docs`; `steam-publish`.

Not for this game: everything for Godot, Unreal, Roblox, Phaser, three.js and the other engines, and the guides for other kinds of game.

## Tools worth running

Run from the repo root with Python. Neither starts Unity.

- `platformer/scripts/jump_tuner.py --height 3.5 --apex-time 0.36 --fall-mult 1.7 --max-fall 20 --tile 1 --tick 50 --run-speed 9 --cut 0.45 --integrator half`: jump height, air time and gap reach for the numbers in `Movement.asset`.
- `unity-csharp-scripting/scripts/check_unity_project.py game`: broken `.meta` files and missing scripts. Slow (over 2 minutes) while other agents use the disk.

## Rules taken from the skills

- Size a required gap at about 0.7 of the **measured** reach, and a landing at least half a unit below the top of the jump.
- Never change `Time.timeScale` for a hit pause: it would disturb the network. Pause only the attacker's picture.
- Shake the camera, never the character. Keep freezes under 0.15 seconds, and never more than three bright flashes a second.
- After an instant move (respawn, restart), the camera cuts to the new place instead of sliding there.
- Keep the camera's **view** inside the room, not just its centre.
- When a playtester calls something floaty or heavy, change one number at a time.
