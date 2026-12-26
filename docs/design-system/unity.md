# Bringing it into Unity

This page is about the figures the game shows today, with a lamp for a head. The players with masks lie ready beside them in the same folder: [new-heads.md](new-heads.md#the-parts), "The parts".

Agreed with the lead on 2026-12-23. The drawings are code, so they are turned into pictures of parts, and the motion into C#.

## Order

1. **First slice:** Wick and Reed, with idle, run, jump, fall and swing, seen correctly on both PCs. The lead reviews this before anything else is built.
2. The other moves, the Ghost, the hit flash and the Tether's thread.
3. Room and hooks.
4. The Bell and its attacks.
5. Health, Light and the boss bar, which are drawn with OnGUI today, then the menus, which use a Canvas. The typefaces must work in both.

It is built on a branch of its own. The first friends' playtest uses plain shapes and does not wait for it.

## How a Lantern Spirit is built

| Where | What |
|---|---|
| `art/` | The drawings and the motion, as code. Change them here. |
| `game/Assets/Lantern/Resources/Figures` | Made by `node docs/design-system/tools/build-parts.mjs all`. Three sheets for one player, because mask, flame shape and colour are chosen apart: `body-<mask>-<colour>`, `face-<mask>-<colour>` and `fire-<shape>-<colour>`, each a picture and a list of its parts. `mask-motion.json` has every move and every number of the fire. Never change these by hand. The sheets and their sizes: [new-heads.md](new-heads.md), "The parts". |
| `SpiritPictures` | Cuts the picture into parts. |
| `SpiritPuppet` (in `SpiritMotion.cs`) | Plays the moves, swings the coat and blows the fire. |
| `SpiritRig` | Turns a pose into a place and an angle for each part. |
| `SpiritFigure` | Chooses the move and shows it. |

- `node docs/design-system/tools/check-csharp.mjs` proves that the game moves a figure exactly as the drawings do, and `--breaks` that the comparison can fail. Run both after changing `mask-rig.js`, `mask-motion.js`, `lantern-motion.js`, `SpiritMotion.cs` or `SpiritRig.cs`. It needs no running Unity; GitHub runs it on every push that touches these (`figures.yml`), also compiles the drawing code against a stand-in engine and paints the scenes of `look.mjs` (the `painted` download of the run).
- `SpiritFigure` works from what each PC already knows, so there are no network messages for it. A friend's speed is worked out from where they are shown.
- The Lantern Spirit's own SpriteRenderer stays, see-through. When it is switched off the figure hides, unless `GhostView` says it is a Ghost, and when it is held (a hit) the figure holds still. The networking, the tests and other pictures still use it.
- All parts sit under one child called `Visual`. It has two sorting groups, so that two figures never mix: `Body`, at the Lantern Spirit's own order, and `Fire` far behind it (-20), so that a tall flame never covers a hook or a friend's mask. To turn round, `Visual` is flipped, never the root: the root has the collider and the networking.
- `SpiritFigure.Show(face)` says whose sheets are drawn (`SpiritIdentity.FaceOf`: today the Host is Wick and the Guest Reed). `SpiritFigure.Crown` is how high the fire stands, for what goes above it.
- The root is scaled by 0.8, and so is the figure. Its feet are 0.4 below the middle.
- The game mixes light in linear colour, where a faint glow comes out much brighter than on a web page. `SpiritFigure` turns the strength of `glow` and `haze` down to match.
- `SpiritFigure` runs before `LanternTether` each frame, so the thread starts where the figure is drawn in that same frame: your own at the hand (`Hand`), a friend's takes hold at the chest (`Heart`). For a Ghost both are its ember.
- Under a low roof the fire ducks, and in a gap the figure crouches: `SpiritFigure` looks 1.6 units up at four places for ground.
- The drawn swing is as long and as wide as `bladeReach` and `bladeWidth` in `CombatSettings`.
- When taking a picture from a test, draw into a finer picture first (`RGB111110Float`) and copy that, as the game does. Drawn straight into a plain one, faint glows get rings that the game does not have.
- The figure must stay on the box that can be hit. `build-parts.mjs` stops if a move is drawn more than 10 above it.

What the game's own code draws (made with `look.mjs`, scenes Moves, SwingOwn and SwingFriend): `pictures/game-moves.png`, and both screens at the same moment in `game-swing-*.png`.

**Colours:** `node docs/design-system/tools/check-colours.mjs` reads every pixel of the finished pictures in `Drawn`, `Figures` and `Hud`, and fails if a part that is not an attack is painted in a danger's colour. A new part that is an attack must be named in its list `ATTACKS`.

## How everything else is drawn

| Where | What |
|---|---|
| `art/sheets.js` | Which drawings the game needs besides the Lantern Spirits, and round which point each is drawn. |
| `game/Assets/Lantern/Resources/Drawn` | Made by `node docs/design-system/tools/build-sheets.mjs [name]`: a sheet of pictures and a list of what lies where. Never change these by hand. |
| `art/hud.js`, `Resources/Hud` | The pictures of the display on screen, one file each, made by `node docs/design-system/tools/build-hud.mjs`. `HudPictures` finds them by name, and draws a plain shape for one that is missing. `pictures/hud.png` shows them laid out. |
| `PictureSheet` | Cuts a sheet: `PictureSheet.For("dangers")["wave"]`. A missing picture becomes a plain shape of the right size (`PlainShapes`) and one error, so it can never stop the game. |
| `BellLook` | The Bell itself. `BellLook.Attacks.cs` draws what the attacks do in the room. |
| `Resources/Room` | The five layers behind the fight, made by `node docs/design-system/tools/build-room.mjs [name]`. They take about 11 MB of graphics memory, and the floor, walls, ledges and rail (sheet `room`) 2 MB more. |
| `RoomLook` | Draws the Bell's room. The far layers move with the camera, so the hall looks deep. The boxes in `BossArena.prefab` stay what is solid, see-through. If the sheet is missing they are shown as they are. |

- **Look without Unity:** `node docs/design-system/tools/look.mjs <folder> [scene] [--boxes]` runs the game's own `RoomLook`, `BellLook` and `SpiritFigure` in made-up scenes (`tools/look/Scenes.cs`) and paints what they show, with Unity's way of mixing light. It also measures that every box that hurts is covered by a danger. It does not show Unity's effects, the camera or the network, so it does not replace a look at the running game. The pictures `pictures/game-bell*.png`, `game-slam.png`, `game-sweep.png`, `game-toll.png`, `game-snare*.png`, `game-weak-point.png`, `game-room.png` and `game-what-hurts.png` were made with it.
- The Bell's own object is what can hit and be hit, and is never moved by its picture. All that is seen hangs under `Bell/Look`, which squashes, sways and jolts.
- The Bell is narrower at the top than the box that hurts. So while it hurts, the sound it pushes along (`strike-fall`, `strike-sweep`) is drawn round it, larger than the box.

## Done and still to do

| Part | Now |
|---|---|
| Hit flash | Every part turns white, by `Figure.shader` |
| Hit pause | The pose holds still where the hit happened, with the blade stretched out. Only the attacker sees it, and the game runs on |
| Who is who | The Host is Wick and the Guest is Reed on both screens, and a white arrow head marks your own. **Written, not yet run in Unity** |
| The Tether's thread | Drawn by `ThreadLook`, over the Bell and behind the players: a dark edge, a white core and a knot of light where it holds on. It snaps tight as it takes hold. `LanternTether.Line` still says where it is, and its colour and width come from `Tether.asset`. **Written, not yet run in Unity** |
| Sparks and dust | `Sparks`: a burst where the attacker's blade lands, a small grey one for a clink, dust for a landing and a dash. **Written, not yet run in Unity** |
| A friend's heal | Shown. `LanternVitals.ShowsHealing` is for drawing only: the Host tells the others, and no rule may read it. **Written, not yet run in Unity** |
| The Ghost | The same lamp with its flame out. The smoke trails, and the ember grows during a revive (`SpiritFigure.Float`, `SpiritRig.ArrangeGhost`). The revive bar is still plain and sits over the arrow head. **Written, not yet run in Unity** |
| The friend's glow when aimed at | A soft light behind them and the turning ring of a chosen hook (`FriendTarget`). **Written, not yet run in Unity** |
| Dash trail | Thin lines of light left behind (`Sparks.Rush`). **Written, not yet run in Unity** |
| Room and hooks | Drawn. The floor and walls are drawn over a Toll ring that leaves the room (order 4) and the ledges under it (order -4). **Written, not yet run in Unity** |
| The Bell, its attacks and their warnings | Drawn. **Written, not yet run in Unity** |
| Health display, menus | Built by the UI/UX thread; their pictures come from here |

## To measure on the first day Unity may run

**The turf after a dug Block.** The painted meadow's ground has its edge drawn by code, so every dug or placed Block means new turf. Nobody has timed this, and nothing is built yet.

- **Where:** a development build on the development PC (8 GB), window 1920 x 1080. Not the Editor, whose times are not the game's.
- **Scene:** a screen full of turf, with level ground, a step and a ledge of 1 Block.
- **Do:** dig 100 Blocks one by one, then take 9 Blocks in one picture 20 times.
- **Time:** a `ProfilerMarker` round all that rebuilds turf after a change (working out the shape and giving the mesh to the graphics card), in the picture where the Block goes. Note the middle time, the worst time and the bytes of memory thrown away.
- **Too slow:** more than **2 ms** for one Block (the worst of the 100), or more than 4 ms for 9. A picture has 16.7 ms at 60 a second, for everything.

## Keep

- Hit boxes, times and numbers.
- A hit pause stops only the picture on the attacker's PC.
- Danger colours stay red, pink, violet and orange, and nothing else uses them.
- Every warning is seen from both ends of the room.
- The rules the drawing tests protect. A test may change when the art does, but the rule stays, and the report says which tests changed.
- Camera shake is new behaviour, so it is proposed to the lead separately.
