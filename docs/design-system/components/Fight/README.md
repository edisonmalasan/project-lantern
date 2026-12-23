A short fight that plays by itself, to judge the look in motion.

The two Lantern Spirits use the numbers of `Movement.asset`, and the Bell follows `BellPattern.cs` and `BellSettings.asset`. The Bell is shown after its Clapper has broken, so a friend has to hold its weak point open.

- Judge every new drawing here, at this size, before calling it finished. A character is about 97 pixels tall on a 1080p screen.
- The room is drawn once. Only what moves is drawn again.
- **Call:** `Lantern.Fight(element)` returns `goTo(seconds)` and `run.play(on)`.
