# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), `feel-world-3` (`2170700c`), and `slope-grass` (`7d390a80`) are merged on `next-playtest` (`9103a643`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 14:18 (`9103a643`):** `#94` Crumb's live stall (`5adb0730`, closed), `#81` cactus pricks (`42ccffca`, `HurtOf 7`, closed), `#91` Conker (`9103a643`, `Messages 59`), `3H.1` accessory-places spec (`546f9c0f`), `2I` review (`e0d9c812`, `#100` opened), `screens-two-night` (`6ba2daea`), `art-bag2-and-npcs` (`2516d6b5`), Night pacing & five cures (`ec3ac943`, `fb427527`), Hammer shape words (`6161da50`) & Peg words (`22977346`).

## All roles — one line each (2026-12-28, 20:45, Asia/Manila)

Six roles work right now, the most we allow: Producer, Writer Designer, Level Designer, Item Programmer, Gameplay Programmer and Game Designer. The others wait for a place or are paused.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`night-pairs`, `night-stall`, `nobody-house-won`; next `nobody-gifts`, `night-whole`, `accessory-places`, `camel-spit`, `cold-nose`, `boot-shadow`), merges (`merge/night-cross`), reviews | Counts finishing |
| **Gameplay Programmer** | Working | Going home, slices 1, 2+3 and 5a+5b (`feat/going-home`). `3H.1` waits for its count | Producer review & count |
| **Level Designer** | Working | `#99` slice 5, the door in Peg's room (`feat/peg-door`) | Producer review & count |
| **Game Designer** | Working | Reviews The Other Boot, `2S-1` and `2S-2` (`feat/boot-shadow`) | Producer |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Waits for a free place | All four step-3 traps PASS (merged `32455d30`) | Next: the House furniture |
| **Writer Designer** | Working | `2S-3`, the big boot falls (`feat/boot-fall`). `2S-1` and `2S-2` are done and in review | Producer review & count |
| **Lead Programmer** | Paused | `feat/unity-world` is up to date with `45eccc78`, rules green; [what to check at the first compile](waiting-for-unity.md) is written on that branch. Next: reviews | Resume |
| **Item Programmer** | Working | `#91` Cold Nose, second slice: carrying and fetching (`feat/cold-nose-fetch`). Next: Long Sting | Producer review & count |
| **Artist and Animator** | Paused | Wick's four tones are done (`art/house-furniture` `9033e649`). Next: the six House pieces and eight icons on that branch | Resume; then Art Director |
| **UI/UX Designer** | Waits for a free place | The [going-home screens](../sandbox/screens-going-home.md) are done and merged | Next brief |
| **Game Director** | Paused | Review of going home is written: mend, then build (`docs/review-going-home`) | Resume |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* `#96` slices 3–5, `#95` slice 4, `#75` slice 3.
