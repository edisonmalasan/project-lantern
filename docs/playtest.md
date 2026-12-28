# Running a playtest (Step 0 Bell fight)

**This guide is for the Step 0 Bell fight only (`Play`).** For the first evening in the World (`Play your World`), use [First evening in the World](sandbox/first-unity-playtest.md) instead (never compiled or run in Unity yet).

A playtest is watching people play without helping them. You learn what the game does by itself. The goal is the gate in the [design](design.md): three pairs of friends play the Bell fight, and the project continues if at least two pairs ask for another round without being prompted.

Print one [observation sheet](playtest-sheet.md) for each pair. Run the real sessions once the boss fight is finished ([issue #8](https://github.com/edisonmalasan/project-lantern/issues/8)); the sheet asks about it.

## Make the build

1. Close the Unity Editor.
2. In a terminal in the project folder, run `python tools/build.py`. It can take several minutes.
3. The last lines show where the zip is (in `game/Builds`). Its name holds the date and the commit, so you know which version each pair played.

If it warns about uncommitted changes, commit first. If it says the build failed, no zip was made.

The zip holds the game, `PLAY-ME.txt` (controls and how to join) and the licences of other people's code. It leaves out Valve's Steam file, which may not be handed out until you have joined Steamworks ([why](third-party.md)).

Before the first pair:

- Unzip it on your PC and open the game twice. Choose **Play** in one, and **Join** with `127.0.0.1` in the other.
- Try the zip on a second PC that does not have Unity.

## Connect two people

| Where | How |
|---|---|
| Same PC | Join `127.0.0.1`. Only for checking the build: keyboard and controller reach one window at a time |
| Same home network | The Host presses **Play**. The friend types the Host's address and presses **Join**. `PLAY-ME.txt` shows how to find it |
| Over the internet | Needs Steam. **It has not been tested**, and this zip cannot do it. Do not open router ports |

So for now, run each session with both PCs on one home network. The first real Steam test is in [Testing Steam invitations](steam-testing.md). The plan is to pass it on two PCs before the friends' playtest.

## Run the session (30 to 45 minutes)

1. **Set up (5 minutes).** Let them unzip, read `PLAY-ME.txt` once and start the game. Say: *"This is an early test with plain shapes. We are testing the game, not you. Please say out loud what you are thinking. I will stay quiet and will not help while you play."*
2. **Alone (5 minutes).** Each presses **Play** on their own PC (Step 0 Bell fight; for a World, see [First evening in the World](sandbox/first-unity-playtest.md)).
3. **Together (20 to 25 minutes).** One Host, one friend.
4. **End.** Say *"That is the time I planned"*, then wait. Do not ask if they want another round. If they ask, let them play it.

While they play:

- Do not explain, hint or defend the game. If they ask you something, say *"What do you think?"*
- Stay quiet through silences and mistakes.
- Write down what they do and say, not what you think it means.
- Step in only if the game itself breaks. Note it on the sheet.

## Ask afterwards (5 to 10 minutes)

Ask one, then wait. Write their words.

1. Tell me what happened in there.
2. What do you remember most?
3. What was confusing, if anything?
4. What would you change?

Do not ask "Did you like it?" or "Was the Tether fun?". People are polite, and the question tells them the answer.

## Decide what happens next (Step 0 Bell fight)

Fill in the decision on each [Step 0 sheet](playtest-sheet.md) the same day. A session that broke does not count: fix it and run it again.

After three pairs play the Bell fight, count those who asked for another round without being prompted:

- **Two or three: continue.**
- **None or one: change.** Fix the feel before adding anything. Start with what two or more pairs struggled with, then test again.

Write the Bell fight result, and the list of fixes if there is one, on [issue #12](https://github.com/edisonmalasan/project-lantern/issues/12). The first evening in the World is judged separately on [First evening in the World](sandbox/first-unity-playtest.md).
