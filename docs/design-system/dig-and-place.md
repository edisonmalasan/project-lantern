# Digging and placing: how it looks

By the Artist, 2026-12-26. **Passed by the Art Director the same day, with one change: the quieter aim frame, now in. Nothing here has run in Unity.** For the Lead Programmer and the Item Programmer. The words are those of `WorldHand` on `feat/world-hand`.

![Digging in silt and stone, up, down, on the thread, with axe and hammer, and placing: full light above, a third below](pictures/dig-and-place.png)

![The same, two seconds that move](pictures/dig-moving.png)

| What | File |
|---|---|
| All numbers, and the six moves in the form of `mask-motion.json` | [dig-and-place.json](art/dig-and-place.json), made by the script below |
| The moves and the few sums, to carry over to C# | [dig-motion.js](art/dig-motion.js) |
| **The game's next `mask-motion.json`,** ready to copy: [see below](#into-the-game) | [mask-motion-next.json](art/mask-motion-next.json), made by `motion` |
| Tools in the hand, 160 pixels a Block | `hand-…` in [hand.png](../sandbox/look/step-1/hand.png). New: `hand-hammer`, the plain Hammer |
| Cracks | `crack-firm-1` to `-3`, `crack-loose-1` to `-3` in `ground.png` |
| Aim frame, crumbs | `aim`, `aim-far`, `aim-no`, `crumb-1` to `-9` in `marks.png` |

Cracks, frame and crumbs were drawn already and fit the plain Blocks of pass 0 as well. All of these are in [first-world.json](art/first-world/first-world.json), pass 1.

## Dig

**There is no clock in it.** The pose is a function of `Progress`, so the blow falls when the rules count it.

```text
seconds   what the Block takes: `takes` in WorldHand.Work
blows   = max(1, round(seconds / 0.33))
time    = Progress × blows, without its whole part. At Progress 1 it is 1
far     = min(1, seconds / blows / 0.2)     quicker blows than 0.2 s swing less far
pose    = from the blow's pose (time 0) to the move at `time`, by `far`
```

- **Time 0 and 1 are both the blow.** So the tool is in the rock at once when the button goes down, and the blow that breaks one Block is the first on the next.
- Pick 1 in Loose ground: 1 blow of 0.33 s. In Firm ground: 2 of 0.33 s. Axe 1: 5 of 0.3 s. Hammer 1: 1 of 0.33 s. `check` reads the times out of the rules and prints all of them.
- **One move for pick, axe and hammer.** Only the picture in the hand differs: `tools` in the JSON, by power.

| Starts | When |
|---|---|
| `digLevel` | `Progress` rises, and the middle of `Target` is less than 45° above or below the shoulder |
| `digUp`, `digDown` | The same, more than 45° up or down |
| The other direction | `Target` changes. Blend for 0.06 s, as between all moves |
| Ends | `Use` is let go, `Target` is null or `Why` is not None. Fade out in 0.08 s, as `Act` does |

- **It lies on top,** as a swing of the blade does with `Act`: legs, lift and crouch come from the move below, so digging goes on while running. Only who stands idle gets its legs too.
- **Both hands hold the tool. On the thread, or bent in a gap 1 Block high, only the front arm digs:** then take `arms[2]`, `arms[3]`, `weapon` and the front hand from it, and leave lean, head and the other arm as they are.
- **`digUp` turns the tool over** (`turnedOver` in the JSON): draw it with `sy = -1`, so that the edge strikes and not its back.
- The player turns to the Spot. If it is straight above or below them, they stay as they are.
- A Spot may be 5 Blocks away. The swing stays the same size, and cracks and crumbs show where it lands.

![Each move step by step, and the cracks on all kinds of Block](pictures/dig-moments.png)

## Place

`placeUp`, `placeLevel`, `placeDown`: one push of the front hand, 0.16 s, chosen by the same 45°. The first picture is nearly all the way out already, because the Block is there at once.

- **Starts** when something was put down, and again from its beginning with the next one, also in the middle of a push. **Ends** by itself.
- The Block in the hand is its icon, 0.4 Blocks large, 0.12 in front of the hand. The other hand is free, so it goes on the thread too.
- `Pick` and `TakeBack` use the same push: the hand reaches there.

## Cracks

- **On `Target` and `Second`:** stage = 1 + floor(3 × `Progress`), at most 3. So 1 is there with the first blow.
- `kinds` in the JSON says which of the two sets a Block has: Loose ground `crack-loose`, Firm `crack-firm`. **Firm ones at 0.65 strength** (`cracks`): at full strength they were louder than the players.
- They lie on the Block as it is, lit like it. No tint, no panel. They are gone when `Progress` goes back to 0. A tree and a back wall get none, only crumbs.

## Aim frame

Only on the player's own PC, its middle on the middle of the Block. It shines by itself, but quieter than the players: strengths are in `aim` in the JSON.

| `Why` | Picture | Strength |
|---|---|---|
| None | `aim` on `Target` | 0.75 |
| None | `aim` on `Second` | 0.5 |
| TooFar | `aim-far`, corners only | 1: its half strength is in the picture |
| Anything else | `aim-no`, the frame broken in two | 0.75 |

## Crumbs

- **2 at each blow, 5 when the Block breaks.** They fly from the side that faces the player. When digging down, from the upper side.
- Half a second, then gone. The last 0.1 s they shrink. Gone too when they meet the ground: nothing stays behind.
- Which picture and which colour: `kinds`. Speeds, fall and size: `crumbs`. `crumb()` in dig-motion.js is the whole sum. They are pictures only: chance may differ from PC to PC.
- They lie **behind** the players, so no face is ever covered. Multiply the picture by the colour × 2.6.

## Into the game

For ticket U10. [mask-motion-next.json](art/mask-motion-next.json) is the game's own file with the six moves put in after `hurt`. All that was there is the same, byte for byte: the 14 old moves, each mask's move in a gap, and the rest. `check` compares the two files and the form of each new move and key.

1. Copy it over `game/Assets/Lantern/Resources/Figures/mask-motion.json`. Its `.meta` stays.
2. In the same commit, `SpiritMove` gets the names in this order. The file goes by number, so the order counts:

| Idle … Hurt | DigUp | DigLevel | DigDown | PlaceUp | PlaceLevel | PlaceDown | Gap |
|---|---|---|---|---|---|---|---|
| 0 … 13, as today | 14 | 15 | 16 | 17 | 18 | 19 | 20, was 14 |

- **Nothing sends or saves these numbers today,** so `Gap` may move.
- The new file with the old C# still plays: Unity would never ask for the six. The new C# with the old file breaks. `check-csharp.mjs` says so if only one of the two has changed.
- From then on `build-parts.mjs all` writes all 20 by itself. I tried that in a copy of the folders, not in `game/`.
- `turnedOver` is not in the file, because it holds for one move only: the tool is turned over in `DigUp`.
- `check-csharp.mjs` does not compare the six in C# yet. Whoever writes U10 adds them there: `sample()` in dig-motion.js is what they should give.

## Settled

- **A row:** holding the button keeps placing Blocks, at most one each 0.16 s. Objects are one for each press. `WorldHand` does so on `feat/world-hand`.
- **What `WorldHand` tells the picture:** `Action`, `Duration`, `Progress` (1 on the last blow) and `Push` with its Spot.
- **The six moves in C#, and what a friend's PC is told:** ticket U10 in [unity-side.md](../sandbox/unity-side.md).
- **Open:** where the hammer comes in. It has its own ticket later.

## Make it again

```text
node docs/design-system/tools/dig-and-place.mjs            the JSON
node docs/design-system/tools/dig-and-place.mjs check      a second
node docs/design-system/tools/dig-and-place.mjs motion     mask-motion-next.json
node docs/design-system/tools/dig-and-place.mjs picture    also: moments, moving. Up to half a minute each
```

`check` looks at: the blow at `Progress` 1 for every tool and power, the tool furthest out at the blow, both hands on the handle, feet on the ground, the front hand never behind the mask, tools and crumbs at least 8 from every danger colour (nearest: Timber crumbs 11.7), and the game's 14 moves unchanged.
