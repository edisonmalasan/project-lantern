# Pin organ and Trip thread: the pictures

By the Artist, 2026-12-26. **Drawn by [a script](tools/traps.mjs), not painted. Nothing here has run in Unity. Waits for the Art Director.** Numbers come from [step 3, 3C](../sandbox/step-3-numbers.md), times also from [the sounds](../sounds/7-traps.wav).

![Both traps at true size](pictures/traps.png)

All parts are in [traps.png](art/first-world/traps.png) at 160 pixels a Block, with their list in [traps.json](art/first-world/traps.json) in the form `PictureSheet` reads.

## Pin organ

A little street organ whose pipes lie on their side. It faces right; for left it is mirrored. Its place is the middle of its foot, and the muzzles end at the edge of its Spot, where the pins begin.

**The warning is told five times, and only once by colour:**

1. The lid goes up on its bellows: the organ grows by a third.
2. The key turns, in five jerks.
3. Five tips come out of the pipes and say which way they will fly.
4. The key gets a dark edge and a pale line inside.
5. The key turns bright red.

In the dark, key and tips shine by themselves. The third row of the picture is without any colour.

| Seconds since it was set off | Body | Key |
|---|---|---|
| Before | `pin-organ-ready` | `pin-organ-key`, level |
| 0.00, 0.12, 0.24, 0.36, 0.48 | `pin-organ-warning-1` to `-5`, with `…-light` over it | `pin-organ-key-turns`. At each of these moments 72 degrees more, within 0.05 s: the five clicks of the sound |
| 0.60, 0.70, 0.80, 0.90, 1.00 | `pin-organ-fires-1` to `-5`: so many have left. `…-light` over the first four | Stands still, still bright, until 1.05 |
| Then, until it rests | `pin-organ-rests-0` | `pin-organ-key`, level |
| 0.15 s after the rest begins, then every 0.34 s | `pin-organ-rests-1` to `-4`: so many are back | The same |
| At the snap, 0.09 s before it is ready | `pin-organ-ready` | The same |

- **Where the key sits:** 0.16 to the left of the middle and 0.47 up. Mirrored with the organ.
- **A pin:** `pin`. Its 0,0 is the tip, so it goes exactly where `TrapSeen.PinAt` says. **It lies behind its own organ,** so that it comes out of the pipe, and over everything else but players.
- **How high each pin flies:** 0.78, 0.65, 0.52, 0.39 and 0.26 above the floor, the first pin highest. This is for the eye only. By the rules a pin hits the whole height of its Block, so each of these lies inside what hurts.
- **At rest,** `trap-glint` flashes on its key every 2 seconds, so that it is seen in the dark. As for the thread below: within 12.5 Blocks, with Good Eyes within 20.
- **While it waits its turn** (at most 12 move at once) it looks as at rest.

## Trip thread

Old twisted string between two little posts. **It is nothing like a player's thread:** thin, dull, knotted and dead straight, and it has no light of its own. A player's thread is thick, blue-white, and shines.

| Part | Where |
|---|---|
| `trip-thread-stake` | At both ends of a level thread, and at the lower end of an upright one. 0,0 is the eye, in the middle of its Spot; the foot stands on the floor |
| `trip-thread-nail` | At the upper end of an upright one |
| `trip-thread-line-1`, `-2` | One Block of string, from the middle of one Spot to the middle of the next. Take the two in turn. Upright: a quarter turn. So 1 to 16 pieces |
| `trip-thread-loose` | Hangs from both eyes for the second after somebody touched it. The string is gone then |
| `trap-glint` | A flash that runs along the thread from one end to the other, every 2 seconds, taking half a second. By its own light |

- **The glint shows** when the player is within 12.5 Blocks, with Good Eyes within 20.
- **Tied again:** in the last 0.15 s before it is ready the string grows back from both ends.
- The dot of dark red wax in each eye is the small warning colour that [every trap has](../sandbox/living-world.md#6-traps).

## Make them again

`node docs/design-system/tools/traps.mjs` draws the sheet, `… check` looks at every part, `… picture` makes the picture above. `check` says: every part is whole, and none that is no warning comes nearer than 11.9 to the colour of a danger. The limit is 8.

## Questions

1. **Does the glint run too often?** Every 2 seconds is my guess. *For the Game Designer, after somebody has walked past one.*
