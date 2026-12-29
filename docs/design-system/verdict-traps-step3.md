# Step 3 traps · Art Director review of 935729d8

All four pass after the changes requested at `4be3ef93`. I checked the [assembly](traps.md#step-3) against the [rules](../sandbox/step-3-numbers.md) and read the revised pictures beside Wick and Reed at 77 px per Block in Bright, Dim and one-third grey.

| Trap | Verdict | What changed |
|---|---|---|
| [Spring plate](pictures/spring-plate.png) | **PASS** | Both pale steel chevrons show the launch direction on floor and wall, even in grey. They vanish at 0.50 s as the coil opens. No Snare orange remains. |
| [Hour weight](pictures/hour-weight.png) | **PASS** | The iron fills all 231 × 154 px, including the corners. The bevel stays inside the teeth. Slack ends at 0.88 s. The centre is on its mark at release and two Blocks down at 1.00 s. The rolling rim goes dark on stopping. |
| [Steam valve](pictures/steam-valve.png) | **PASS** | All three pink lights sit beyond the safe nozzle, inside the first cell. The hollow warning lane and solid 77 × 462 px jet still start at the mouth. |
| [Popper mine](pictures/popper-mine.png) | **PASS** | The full 192.5 px radius stays centred on the fuse cell through tick 54. Tick 55 drops the circle and leaves a pale steel flash. The smaller dig is distinct. |

`node docs/design-system/tools/traps.mjs check` passed. All 45 [cuts and hinges](art/first-world/traps-step3.json) match the [sheet](art/first-world/traps-step3.png). The saved proofs put Wick 12.37–12.48 from Snare. Only the proofs have been cooled.

## Shared Wick art

Keep [Wick’s minimum of 12](style.md#what-stays-legible) for both. The original 9.54 was the cape trim. I misidentified it as the hand in the first review.

- **Cape trim** — In [lantern-art.js](art/lantern-art.js) set `WHO.wick.cloak[2]` to `#957a49` and `WHO.wick.line` to `#e1c786`. Keep the dark folds.
- **Hand** — In [mask-art.js](art/mask-art.js) set `TONE.wick.shade` to `#8c805a` and the adjoining blade guard highlight to `#b7a777` (was `#c0a468`). Keep the palm, mask and flame.

The guard alone still reached 11.95 after changing the cloth and hand. With all four tones substituted in memory and the proof filter off, the lowest reading across the four Bright and Dim placements was 12.22. Recheck after export.
