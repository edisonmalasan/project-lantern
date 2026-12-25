# Long Meadow · one morning, one night

[Day](meadow-style-day.png) · [Night](meadow-style-night.png) · [Trial brief](../style.md#trial-for-the-designer) · [Exact words](../art/meadow-trial/words.txt)

I drew a [placement sketch](../art/meadow-trial/placement.png) for the open valley, mill and oak. It was the only image sent with the words to the built-in image generator. The [result](../art/meadow-trial/clearing.png) supplies the sky, hills, mill, hedge and oak as one painted backdrop. These stay together for this fixed camera.

I drew the [plants, earth, turf and near silhouettes](../art/meadow-trial/ground.mjs) and [the Gulp, Wick, lamp, separate flame and Crumb](../art/meadow-trial/figures.mjs) in paths. The [compositor](../tools/meadow-style.mjs) makes these layers once, including the grass from seed 8623. Both exports use the same pixels and anchors. The figures stand on y = 752 at x = 652, 883, 1076 and 1192. One Block is 77 px. Night changes the air and light and brings out the stars. No second drawing or alignment pass.

Run `node docs/design-system/tools/meadow-style.mjs` from the root for both 1920 × 1080 PNGs. This is a still lighting study. It uses the Meadow daylight colours and [linear light blend](../../sandbox/look.md#how-bright-a-picture-is-shown) with a falloff drawn for these positions. Moving light, parallax, digging and combat have yet to be tested.

| Nearest danger after export, OKLab × 100 | Day | Night |
|---|---:|---:|
| Full picture, minimum 8 | 11.26 | 10.28 |
| Around Wick, minimum 12 from Snare | 12.49 | 12.84 |

Snare was nearest in all four checks. I also checked the figures and lamp pool at 16 quarter-pixel offsets by sampling the finished pictures in linear light and rounding to eight bits. The lowest results across those positions were 10.28 on the bun and 12.36 around Wick. I checked both pictures at full size and at 480 × 270 in colour and grey.