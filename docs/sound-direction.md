**Draft, not approved.** Nothing here is in the game yet.

# How the game sounds

Written 2026-12-23. The [design](design.md) says only that the music is our own. This proposes the rest, for the clockwork city as it stands. If the [setting](research/setting-and-name-options.md) changes, the two threads and the layers still work; the bells and clocks would not.

## Four ideas

1. **Two threads.** Every main tune is two lines that fit together. A small music box is you. A warm bowed string is your friend. Alone you hear a complete tune; with a friend, the second line joins.
2. **It is all one clock.** Ticking sets the pace. It is almost stopped on the start screen and quick in a fight.
3. **D minor, because of bells.** A cast bell has a minor third inside its own sound, so bells and music agree. Good things use D and A, the start of the main tune: the Tether is always those two notes. Danger often leans on E flat, the note that rubs against D.
4. **Every danger can be told apart by ear.** Slam rises and rattles, Sweep falls, Toll strikes three times, Snare beeps faster and faster. Each warning ends exactly when the danger starts, using the times in `BellSettings.asset`. Change one there and its sound must be made again.

## The pieces

| Piece | Where | How it loops |
|---|---|---|
| **Two Threads**, 84 beats a minute, 3/4 | Start screen | 24 bars, 51.4 s, 2 layers |
| **The Bell**, 138 beats a minute, 4/4 | Boss fight | 24 bars, 41.7 s, 4 layers |
| Win, everyone down, Clapper breaks | One moment each | Played once |

The four layers of *The Bell* start together and never stop; only their loudness changes:

| Layer | Heard when |
|---|---|
| 1 Hanging: clock, hum, far bell | Always in the room |
| 2 Fighting: drums, strings, the tune | From the first hit on the Clapper until the fight ends |
| 3 Clapper broken: anvils, faster strings, voices | Once the Clapper is off |
| 4 Friend: the second thread | While two players stand. It goes when one falls and returns when they are revived |

## Making the files

```powershell
pip install numpy
python tools/compose_audio.py
```

It writes 48 WAV files to `audio-drafts/`, which Git ignores. Start with the three in `listen/`. Everything is made from plain waves and noise by code that Claude wrote: no samples and no bought assets. Steam asks for AI-made sound to be declared.

## Putting it in the game (after approval, and once Unity may run again)

- Music and moments stream; effects load into memory. Volume sliders for Music and Effects.
- Each PC plays its own sound from what it already knows (`BellBoss.Phase`, `IsClapperBroken`, `Pattern`, `PatternTime`, `LanternVitals.IsFallen`), so nothing new is sent online.
- A Guest that hears of an attack late starts its warning late, with the full sound, as the picture does.
- Start all four layers with `AudioSource.PlayScheduled` at one time, so they stay together. Change loudness on a bar line, except the first hit, which answers at once.
- Music dips a little under warnings.
- These replace `TetherSound`, `WinSound` and the two sounds inside `HitFeedback`. The Game Designer's unmerged work changes `HitFeedback`, so merge that first.
