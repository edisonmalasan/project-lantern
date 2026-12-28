# Going home · what each player sees

**A fresh hold of Heal takes three seconds.** At full health you get the instruction immediately. If you are hurt and short of Light, the first sentence tells you why you are going home. Let go early to stay. You keep your ore, your health and your Light.

Paper screens for the [revised ticket](https://github.com/edisonmalasan/project-lantern/blob/1ab83162166b06cf74a3ddbda5effad4e025aedf/docs/sandbox/ticket-going-home.md) and the [accepted review](https://github.com/edisonmalasan/project-lantern/blob/0af934768564bb1a4811aed878af6ab6fa64e714/docs/sandbox/review-going-home.md). The [first evening](first-unity-playtest.md) ends at slice 6. Show the lamp and the friend sign then. Add danger and delivery checks with their features. Rest comes in 7, the Latchkey in 8.

## 1. The player holding Heal

| [Full health · keyboard · 1920 × 1080](look/going-home/full-1920.png) | [Hurt · controller · 1280 × 720 · 150%](look/going-home/low-1280.png) |
|---|---|
| ![Wick at 100 of 100, holding F. The ring has filled for 0.81 seconds.](look/going-home/full-1920.png) | ![Wick at 60 of 100 with one Light. The ring has filled for 2.22 seconds on Y.](look/going-home/low-1280.png) |

Use the current binding on the device that started the press. The defaults are **F** and **Y**. Give, Big Spark and Heal each use up the press, even if interrupted. Holding a friend uses it even when no Light can pass. If a friend holds you, you can still heal. A thread in either direction prevents travel. A Ghost keeps the separate one-second `ToLamp` action outside a boss fight.

| When | What the owner sees |
|---|---|
| Eligible after a minute within 2 Blocks | Bound button and `help.last_lamp`, or `help.home_key` with a working key. No ring until pressed. |
| Fresh press at full health | Empty ring and `home.full`, “Hold 3 seconds to return to your last lamp.” |
| Hurt with less than the current heal cost | Ring and `home.low`, “Too little Light to heal. Hold 3 s for your last lamp.” Use `WorldGuest.HealCosts` with the Lamplighter discount. |
| Host confirms the ordinary route | Keep that instruction visible. Give the ring the accessible label `help.last_lamp_filling`. A synchronous reply must leave the first sentence readable. |
| Let go before 3.00 s, walk, jump, dash, attack, use, open a menu or lose control | Clear the ring and button quietly. A pull, snare, new thread or drift over ¼ Block from the starting centre also interrupts. Looking around is fine. Release before trying again. |
| Still held at 3.00 s | Send `Held` once. The ring stays full until the answer. The player can let go and remains vulnerable. The Host must also count three seconds. |
| Success | Clear on the answer, snap once on `Moved`. One ordinary landing sound for each nearby listener. Keep drawing. If ground is missing, show `refuse.not_arrived` and wait for it before enabling movement and actions. |

Register the hold before `Begin`. Match the private `HomeAnswer` by stay and request number. Ignore old replies. The ring measures only this press. Silence never moves anyone. The Host stops waiting after 10 seconds (`home.retry`).

## 2. When the journey stops

| [Six separate replies · 150%](look/going-home/refusals-1280.png) | [A letter during the Night · 150%](look/going-home/letter-1280.png) |
|---|---|
| ![A threat, a recent hit, a delivery, a Ghost, a possible heal and a changed destination.](look/going-home/refusals-1280.png) | ![Deliver the letter first. The door is still 16 Blocks away and 43 seconds remain.](look/going-home/letter-1280.png) |

Clear the ring. **Replace** the button and help with one sign and the Host’s reason. Keep attack warnings, delivery time and direction. Use the [usual refusal behaviour](screens-two.md#1-the-display). Repeat the same reason after five seconds on a fresh attempt, a different reason straight away. A held button cannot retry.

| Result in the pictures | What changed |
|---|---|
| `home.fight` · “Get clear of the fight first.” | A visible attack or warning counts within the greater of 8 Blocks and its reach. Even a Postman at 11 can stop the last step. |
| `map.hit` · “Something hit you. Wait 4 s.” | Use the Host’s remaining seconds rounded up. At exactly 5 seconds after damage the player can try again. |
| `home.letter` · “Deliver the letter first.” | Name the load ahead of a generic Night, thread or fight message. Use `home.bun`, `home.paper` or `home.twin` as appropriate. Keep the load. |
| `home.ghost` · “Help your friend's Ghost first.” | The landing would leave a Ghost without a standing helper within 60 Blocks. Count the traveller at the landing. Check again after each friend leaves, even in the same tick. |
| `home.heal` · “Release and press again to heal.” | The Host found enough Light. Neither action starts on this press. |
| `home.changed` · “Your way home changed. Try again.” | The route, object, origin or key status changed, or the last place to stand disappeared. Another free place at the same destination is fine. |

Use the same space for `refuse.boss_awake`, `home.night`, `home.thread`, `home.blocked`, `bed.missing` and `home.retry`. No place at the outset gives `home.blocked`. Losing it after preview gives `home.changed`.

## 3. What nearby friends see

| [Bright ground](look/going-home/friends-day-1280.png) | [Dark ground](look/going-home/friends-night-1280.png) |
|---|---|
| ![Wick watches Reed return to a lamp and Tallow to a bed in daylight.](look/going-home/friends-day-1280.png) | ![The same signs on the dark street, with the largest text.](look/going-home/friends-night-1280.png) |

Wick sees only the signs. Use the friend variant of `HomeAnswer` for each traveller in `SeesHand` range, including someone first seen mid-hold. Show the flame in its stand for lamp or fallback and the horizontal mattress for the chosen bed. Attach by player number. Clear silently on cancel, refusal, leaving sight, disconnect or completion. No remote progress, destination coordinates or off-screen arrow. Standing friends can split up.

[Greyscale at 1280 × 720 and 150%](look/going-home/grey-1280.png) shows both signs over light and shade, then the other two button combinations at 0.06 s and 3.00 s. Each pane is a crop at play size.

![Two friend views above. Below, Y at full health and F while hurt with too little Light.](look/going-home/grey-1280.png)

## 4. Rest, then the Latchkey

| [Rest · controller](look/going-home/rest-1280.png) | [Rest and its answer above, waiting for the Host below](look/going-home/actions-1280.png) |
|---|---|
| ![Wick stands over the end of a bed. D-pad up. Rest here to set your bed.](look/going-home/rest-1280.png) | ![E sets the bed. After acceptance, This is your bed now. Before the Host answers a later hold, both instructions say go home.](look/going-home/actions-1280.png) |

**7.** Stand still over either half of a placed bed, outside build mode. Bun and letter actions come first. Show `help.rest_here` beside Interact (**E** or **D-pad up**). Tap once. Only after `Rest` succeeds show `bed.mine`. This sets the last bed slept in for this character in this World. Walking past changes only the usual wake list. An old bed for springs cannot be set.

**8.** Show `item.latchkey.card` and, under it, `item.latchkey.more` once the key works. Check `Bag.CountOf` in step 2 and `Bag.IsWearing` from 3H.1. A hidden worn key works. During the first frames show `home.key_full` or `home.key_low`. Both say “go home” until the Host names a route.

[The item card and two independent previews · 1920 × 1080 · 150%](look/going-home/choice-1920.png)

![Going home takes you to your bed. If you cannot use it, you return to your last lamp. Below, the two possible previews.](look/going-home/choice-1920.png)

Use `help.bed_filling` for the saved bed. For a missing or blocked bed, show `bed.missed` **during the hold**. The Host tries the ordinary lamp list, skipping the failed bed. The player can let go before the ring closes. A friend removing the previewed bed at 2.99 s cancels this trip. Only a fresh press can offer the lamp.

## 5. Drawing sizes

Use the [play display](screens-two.md#1-the-display) and [street colours](../design-system/style.md). Coordinates start at the upper left of 1920 × 1080. Multiply everything by ⅔ at 1280 × 720. Set text to 100%, 125% or 150% **before** wrapping. The examples use Segoe UI. Leave the centre clear of panels.

| Piece | Size and placement at 1920 × 1080 |
|---|---|
| Owner’s ring | Centre on the standing figure, 73 above Wick’s feet at (960,752). Radius 99, ink track 11, pale centre 2. Fill 7 clockwise from twelve o’clock through `360 × clamp(elapsed / 3, 0, 1)` degrees. Three 14 × 18 diamond ticks, one per second. A bright point follows the tip. Move the white owner arrow up to y 535. Keep tall flames inside the track by fitting it around the standing silhouette. |
| Friend sign | 65 wide including the dark edge, 72 high with its pointer. Centre 58 above the highest standing flame or spark, including the tall tip on Reed. Leave 19 clear below the pointer. Use a fixed height per look so it stays steady. Inner rim 3, symbol about 40 × 40. |
| Help line | Centre x 960. Use x 610–1310 with 12 padding each side, 676 for text. Default row y 1014–1070. Body 30 semibold, 20 at 720p. For text multiplier `s` the last baseline is `1042 + 10s`, advance `38s`. Wrap upwards at words. `home.low` takes three rows at 150%. Give the build strip room above. |
| Binding or reason | Centre the ornament `43 + 28s` above the first baseline. Square key 46 × 47, round pad 50 across. Scale the shape by 1, 1.10 or 1.24 with text size. Use the current device’s binding glyph. With a confirmed key route put the button 34 left of centre and its sign 35 right. A refusal uses a single centred symbol about 40 across. The tapered lines span 354 at default size. |
| Key card | In the item detail area reserve 820 × 400 for the large example. Centre key art in 80 × 80 at y 60, title 38 at baseline 156, text 30 from baseline 226, advance `40s`. The comparison below it is a separate play view. |

**Paper checks.** From the repository root run `node docs/sandbox/look/going-home/make.mjs --check` to measure both resolutions at all three text sizes. Omit `--check` to draw the ten PNGs. Run `node docs/sandbox/look/going-home/check.mjs` to check dimensions, equal channels on the grey sheet and distance from all four danger colours. The closest exported colour measured 9.28 in OKLab × 100, above the minimum of 8. The two-PC checks in the ticket still need play.
