# Sounds for the first evening in the World

By the Sound Composer, 2026-12-26, for [the first World in Unity](../sandbox/unity-side.md). **Nobody has heard any of this, and nothing here has run in Unity.** Nothing is in `game/` yet.

- **The clips:** [first-world/](first-world), one short file for each. Mono, 16 bits, 22,050 numbers a second, in Git LFS.
- **The list:** [first-world.json](first-world.json) says for each sound what starts it, its files, how loud, who hears it, its pitch and how many at once. Code should read it or copy it, and nobody edits it by hand.
- **Not a listening file.** The clips are as quiet as the game needs them. To listen, take the raised files in [README.md](README.md).

<!-- made: table -->
**36 sounds in 81 files, 838,390 bytes together.**

| Sound | Files | Seconds | Loud | Peak, dB | LUFS | Friend's too | Pitch | At once |
|---|---|---|---|---|---|---|---|---|
| `step-hard` | 3 | 0.05 | 1 | -23.0 | -48 | yes | ±4% | 2 |
| `step-soft` | 3 | 0.08 to 0.09 | 1 | -25.2 | -48 | yes | ±4% | 2 |
| `jump` | 3 | 0.12 | 2 | -23.3 | -43 | yes | ±4% | 2 |
| `land` | 3 | 0.10 | 2 | -19.7 | -42 | yes | ±4% | 2 |
| `dash` | 3 | 0.18 to 0.19 | 2 | -20.2 | -38 | yes | ±4% | 2 |
| `dig-stone-hit` | 3 | 0.08 to 0.09 | 2 | -16.0 | -41 to -40 | yes | ±4% | 3 |
| `dig-stone-break` | 3 | 0.29 | 3 | -13.6 | -34 | yes | ±4% | 3 |
| `dig-ore-hit` | 3 | 0.21 to 0.22 | 2 | -16.8 | -39 | yes | ±4% | 3 |
| `dig-ore-break` | 3 | 0.34 to 0.35 | 3 | -13.7 | -34 | yes | ±4% | 3 |
| `dig-timber-hit` | 3 | 0.16 | 2 | -16.2 | -39 | yes | ±4% | 3 |
| `dig-timber-break` | 3 | 0.25 to 0.26 | 3 | -14.5 | -34 | yes | ±4% | 3 |
| `dig-soil-hit` | 3 | 0.12 | 2 | -16.1 | -39 | yes | ±4% | 3 |
| `dig-soil-break` | 3 | 0.28 | 3 | -14.6 | -34 | yes | ±4% | 3 |
| `dig-loose-hit` | 3 | 0.16 to 0.17 | 2 | -22.3 | -40 | yes | ±4% | 3 |
| `dig-loose-break` | 3 | 0.35 to 0.36 | 3 | -18.5 | -34 | yes | ±4% | 3 |
| `dig-refused` | 1 | 0.19 | 3 | -12.0 | -35 | – | as it is | 1 |
| `place-stone` | 3 | 0.15 | 2 | -16.8 | -39 | yes | ±4% | 3 |
| `place-ore` | 3 | 0.17 | 2 | -18.0 | -39 | yes | ±4% | 3 |
| `place-timber` | 3 | 0.17 | 2 | -16.7 | -39 | yes | ±4% | 3 |
| `place-soil` | 3 | 0.14 | 2 | -17.0 | -39 | yes | ±4% | 3 |
| `place-loose` | 3 | 0.16 | 2 | -20.9 | -39 | yes | ±4% | 3 |
| `tree-falls` | 1 | 1.03 | 4 | -17.2 | -30 | yes | ±4% | 2 |
| `loose-trickle` | 1 | 0.47 | 4 | -17.4 | -35 | yes | ±4% | 2 |
| `loose-lands` | 3 | 0.30 to 0.33 | 3 | -13.0 | -33 | yes | ±4% | 2 |
| `lamp-on` | 1 | 0.32 | 2 | -18.3 | -37 | yes | as it is | 2 |
| `lamp-off` | 1 | 0.19 | 2 | -17.5 | -39 | yes | as it is | 2 |
| `pickup` | 4 | 0.09 | 2 | -21.2 | -41 | – | as it is | 4 |
| `bar-choose` | 1 | 0.03 | 1 | -25.9 | -51 | – | ±4% | 1 |
| `refused` | 1 | 0.24 | 3 | -17.6 | -34 | – | as it is | 1 |
| `tether-hold` | 1 | 0.39 | 3 | -18.9 | -35 | yes | as it is | 2 |
| `tether-let-go` | 1 | 0.23 | 3 | -20.7 | -39 | yes | as it is | 2 |
| `tether-refused` | 1 | 0.12 | 2 | -17.5 | -39 | – | as it is | 1 |
| `tether-friend` | 1 | 0.85 | 5 | -11.9 | -22 | – | as it is | 1 |
| `lamp-touched` | 1 | 0.83 | 4 | -12.8 | -32 | – | as it is | 1 |
| `room-counts` | 1 | 1.23 | 4 | -20.5 | -32 | – | as it is | 1 |
| `room-draught` | 1 | 0.68 | 2 | -28.7 | -38 | – | as it is | 1 |
<!-- end: table -->

*Loud* is the step of [the plan](../sound-direction.md#how-to-read-the-table), LUFS is how loud a person hears it. The files hold their loudness already: play all at volume 1 × `GameOptions.EffectsVolume`.

## Rules for the programmer

1. **Several files take turns,** the next one each time, and most get a new pitch between 0.96 and 1.04. Those with a note always play as they are.
2. **A blow falls with the Artist's move.** `blows = max(1, round(takes / 0.33))` and `n = floor(Progress × blows)`. A hit when `Progress` leaves 0 and each time `n` grows while the Block stays. The blow that takes the Block out is the *break*, in place of the hit.
3. **No hit within 0.1 s after a break.** The blow that ends one Block is the first on the next, and it must sound once. So stone goes hit, hit, break, hit, break, and silt goes hit, break, break, break.
4. **Two Blocks in one swing:** only `Target` sounds.
5. **A tree** takes `dig-timber-hit` for each blow of the axe, then `tree-falls`.
6. **A friend's sounds** play at half volume as far as the screen reaches (12.5 Blocks across, 7 up), then fade out over 3.5 more. They lean to the friend's side, at most half. The sum is in the list under `friends`.
7. **Too many at once:** at one more than `atOnce` the oldest of that sound fades within 0.01 s. Of all together at most 24, and of `pickup` at most 4 in any one second.
8. **Two ways to say no.** `dig-refused` is about the ground: tools in the hand, and `PickTooWeak` or `Protected`. All else that puts a line on the screen is `refused`. `NothingThere`, `AlreadyAnswered`, `TooFast` and `NotYet` stay silent, for nobody did anything wrong.
9. **`tether-friend` is the game's own sound, 6 dB softer,** as the Game Director asked. In the World use this one, and never both.

## Rules status and what still waits for Unity

The rules hooks that these sounds needed are now merged in `next-playtest` (tested in `Lantern.Rules` on GitHub; **none of the World code or audio has been compiled or run in Unity yet**):

| Sound | Rules status on `next-playtest` | Unity shell (`S5`) |
|---|---|---|
| `place-…`, `lamp-on`, `lamp-off`, `tree-falls` | **Merged** (`WorldHand` in U5 and `HandPicture` in U10 report `Deed`, `Target`, `Second`, `Duration` and `Progress`) | Playback waits on `feat/unity-world` until Unity compiles |
| `lamp-touched` | **Merged** (`WorldCues` in S5 rules, `Messages.Version 55`, `WorldGuest.LampTouched`) | Playback waits on `feat/unity-world` until Unity compiles |
| `loose-trickle`, `loose-lands` | **Merged** (`WorldCues` and `LooseFalls` in S5 rules, `WorldGuest.LooseTrickle` / `LooseLands`) | Playback waits on `feat/unity-world` until Unity compiles |
| A friend's blows and placing | **Merged** (`HandPicture`, `WorldHost.Hands`, `WorldGuest.Hands`, `Messages.Version 54`, U10) | Playback waits on `feat/unity-world` until Unity compiles |

`HostRefused` (U1, `feat/feel-world`) and `ThreadEvent` / `ThreadRefusal` (U6, `feat/thread-on-blocks`) are also merged in `next-playtest`. The Unity audio player (`WorldSound.cs`) and the clips under `game/Assets/Lantern/Resources/Audio/World/` stay on `feat/unity-world` until Unity compiles them.

## Not here

- **Unity playback is in `S5` (last in the shell wave),** so [the first evening](../sandbox/first-unity-playtest.md) still does not wait on sound if anything blocks audio; once `feat/unity-world` compiles, `S5` plays these clips. Doors are still inert in the first slice.
- **Music and the sound of the land.** Nothing is made for the World. `GameSound.InGame` would play the Bell's fight, which must stay silent in a World. No music this evening, so that digging can be judged by itself.
- **Waking the baker** (`resident-wakes`). I read "wake" as *where you wake*, for no Resident is there.
- **Doors, the chest, potions:** not made. `craft-done`, the Pin organ and the Trip thread are made (files 4 and 7) and can be cut in the same way when they are wanted.
- **A friend pulled to you:** no sound of its own. The thread lets go, and the friend hears `tether-friend`.

## Measured

<!-- made: compare -->
**The new ones, and what each is nearest to,** in dB over thirds of an octave. We want 7 or more between things that mean something different.

| New | Nearest of the evening | Next | Nearest warning, `hurt` or Rarity |
|---|---|---|---|
| `step-hard` | 5.1 `place-stone` | 6.5 `tether-refused` | 6.0 `moth-lamp-warning` |
| `step-soft` | 4.0 `dig-soil-break` | 4.3 `dig-soil-hit` | 4.9 `bell-toll-warning` |
| `tree-falls` | 8.8 `dig-ore-hit` | 8.9 `dig-stone-hit` | 10.0 `moth-lamp-warning` |
| `loose-trickle` | 9.1 `dig-loose-hit` | 9.6 `dig-loose-break` | 9.6 `wick-snipper-warning` |
| `loose-lands` | 7.2 `dig-stone-break` | 8.2 `dig-soil-hit` | 10.1 `bell-toll-warning` |
| `lamp-on` | 8.2 `step-soft` | 8.4 `step-hard` | 7.4 `bell-toll-warning` |
| `lamp-off` | 7.9 `jump` | 8.1 `dig-soil-break` | 9.1 `trundler-warning` |
| `bar-choose` | 8.2 `lamp-off` | 9.7 `jump` | 8.8 `button-thief-warning-3` |
| `tether-refused` | 6.1 `place-stone` | 6.5 `step-hard` | 6.9 `moth-lamp-warning` |
| `room-counts` | 7.7 `dig-timber-hit` | 8.5 `dig-timber-break` | 8.1 `hurt` |
| `room-draught` | 6.9 `pickup` | 8.2 `lamp-off` | 7.4 `bell-snare-warning` |

**Placing as fast as it goes,** one Block each 0.16 s, and **digging without a pause,** a blow each 0.33 s. *Left over* is how loud the one before still is when the next begins, against its loudest moment.

| | Placing, LUFS | Left over, dB | Digging, LUFS | Left over, dB | Peak of both together, dB |
|---|---|---|---|---|---|
| `stone` | -35.1 | silent | -35.4 | silent | -13.9 |
| `ore` | -35.1 | -60 | -35.0 | -50 | -13.3 |
| `timber` | -35.1 | -49 | -35.0 | silent | -12.6 |
| `soil` | -35.1 | silent | -35.0 | silent | -13.2 |
| `loose` | -35.2 | silent | -33.7 | -44 | -17.3 |

**The loudest moment I could put together** (two dig, two place, things fly into the bag, and a tree, falling ground, a friend's thread, a room and a lamp all at once, nobody softer for being far away): peak -5.6 dB. Nothing clips.
<!-- end: compare -->

**What the numbers say:** placing at full speed is as loud as digging without a pause, and one Block is over before the next. Steps are meant to be near the sound of digging the same ground, for they are the same ground, and they are about 9 LU quieter than a blow. `tether-refused` (6.1) and `room-draught` (6.9) stay a little under 7 from a neighbour. Placing stone is a dull knock and picking up is a short pip, while a slipping string and a slow gust move quite differently in time, which this measure does not see. `step-soft` comes near the Bell's Toll (4.9), but 20 LU and more under it.

**What only an ear can say:**

- Does placing six Blocks a second sound like building, or like a machine?
- Do steps help, or are they one sound too many?
- Is `refused` friendly after the tenth time?
- Does `room-draught` say "there is a gap", and `room-counts` "this is a room"?
- Does a blow come exactly when the tool strikes? That can only be judged in the game.

## Make it again

```text
python tools/first_world_sounds.py make      the clips, the list and the tables on this page
python tools/first_world_sounds.py check     do files, list and page agree: lengths, peaks, loudness, silent ends, sizes
python tools/first_world_sounds.py compare   prints the measures above
```

It needs numpy and takes some seconds. Most sounds come unchanged from [compose_world_sounds.py](../../tools/compose_world_sounds.py). One thing differs: takes that were more than 1 LU louder than their quietest are lowered to that, because they come round every third time (`dig-stone-hit`).
