**Draft: the user has not heard it yet.** The playtest build uses the pieces marked below.

# How the game sounds

Written 2026-12-23. The [design](design.md) says only that the music is our own. This proposes the rest, for the clockwork city as it stands. If the [setting](research/setting-and-name-options.md) changes, the two threads and the layers still work; the bells and clocks would not.

## Five ideas

1. **Two threads.** Every main tune is two lines that fit together. A small music box is you. A warm bowed string is your friend. Alone you hear a complete tune; with a friend, the second line joins.
2. **It is all one clock.** Ticking sets the pace. It is almost stopped on the start screen and quick in a fight.
3. **D minor, because of bells.** A cast bell has a minor third inside its own sound, so bells and music agree. Good things use D and A, the start of the main tune: the Tether is always those two notes. Danger often leans on E flat, the note that rubs against D.
4. **Every danger can be told apart by ear.** Slam rises and rattles, Sweep falls, Toll strikes three cracked notes, Snare beeps faster and faster. Each warning ends exactly when the danger starts: the game plays it a little faster or slower if its time in `BellSettings.asset` changes. After a large change, make the sound again.
5. **The Bell strikes once.** While it hangs it can only knock, as if bound in cloth. In the fight its Toll is cracked and ugly. The winning hit makes it strike the hour, whole and deep, with all music silent around it. No other sound may be that clear.

## The pieces

| Piece | Where | How it loops |
|---|---|---|
| **Two Threads**, 84 beats a minute, 3/4 | Start screen | 24 bars, 51.4 s, 2 layers |
| **The Bell**, 138 beats a minute, 4/4 | Boss fight | 24 bars, 41.7 s, 4 layers |
| The hour strike | The winning hit | Played once |
| Everyone down, Clapper breaks | Not in the game yet | Played once |

The four layers of *The Bell* start together and never stop; only their loudness changes:

| Layer | Heard when |
|---|---|
| 1 Hanging: clock, hum, muffled knock | Always, except around the hour strike |
| 2 Fighting: drums, strings, the tune | From the first hit on the Clapper until the fight ends |
| 3 Clapper broken: anvils, faster strings, voices | Once the Clapper is off |
| 4 Friend: the second thread | While two players stand. It goes when one falls and returns when they are revived |

## Making the files

```powershell
pip install numpy
python tools/compose_audio.py          # everything, to audio-drafts/
python tools/compose_audio.py --game   # and the files the game uses, to Resources/Audio
```

It writes 48 WAV files to `audio-drafts/`, which Git ignores. Start with the three in `listen/`. Everything is made from plain waves and noise by code that Claude wrote: no samples and no bought assets. Steam asks for AI-made sound to be declared.

## In the game

`Runtime/GameSound.cs` plays everything. One sits in each scene: `StartScreen` and `GameSceneStart` add it. It only watches what this PC already knows, so nothing is sent online.

- **Files:** `Resources/Audio`, 19 files, 40 MB in Git LFS. Music is read from disk while it plays; effects are kept in memory. The list is `GAME_FILES` in `tools/compose_audio.py`.
- **Loudness between sounds** is set in `tools/compose_audio.py`. The player's own choice comes from `GameOptions`.
- **Music** starts all layers at one moment and only changes their loudness. It dips under warnings, while the Clapper breaks and when everyone is down.
- **Who hears what:** warnings, hurt, revived and the hour strike play on every screen. Blade hits and clinks play for the attacker, and the Tether chime for the friend it takes hold of.
- **A new effect:** add it to `GameEffect` and `EffectFiles`, and its file to `GAME_FILES`.
- **Tests:** `SoundFileTests`, `GameSoundTests`, `PlayerSoundTests` and `TetherSoundTests`. They count sounds and look at volumes. Only ears can say whether it sounds good.
