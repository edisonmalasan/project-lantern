# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), `feel-world-3` (`2170700c`), and `slope-grass` (`7d390a80`) are merged on `next-playtest` (`9103a643`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 14:18 (`9103a643`):** `#94` Crumb's live stall (`5adb0730`, closed), `#81` cactus pricks (`42ccffca`, `HurtOf 7`, closed), `#91` Conker (`9103a643`, `Messages 59`), `3H.1` accessory-places spec (`546f9c0f`), `2I` review (`e0d9c812`, `#100` opened), `screens-two-night` (`6ba2daea`), `art-bag2-and-npcs` (`2516d6b5`), Night pacing & five cures (`ec3ac943`, `fb427527`), Hammer shape words (`6161da50`) & Peg words (`22977346`).

## All roles — one line each (2026-12-28, 16:00, Asia/Manila)

Six roles work right now, the most we allow: Producer, Lead Programmer, Gameplay Programmer, Writer Designer, Level Designer and Artist. The others wait for a place or are paused.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`ask-advice` `52271957454`, `ask-places` `52276701831`, `ask-talk` `52278815618`; next `night-schedule`, `night-twins`, `night-pairs`, `night-cross`, `night-stall`, `nobody-house-won`, `camel-spit`), merges, reviews | Counts finishing |
| **Gameplay Programmer** | Working | `3H.1`, the Accessory places (`feat/accessory-places`) | Producer review & count |
| **Level Designer** | Working | `#99` slice 4, second half (`feat/peg-bun-quest`, on `5f882488`) | Producer review & count |
| **Game Designer** | Back; waits for a free place | `#100` slice 2 is merged; no unfinished branch | Next brief |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Waits for a free place | Frost mint, fir, palm and small plants PASS (merged); next: the cactus cuts and the traps | The Artist |
| **Writer Designer** | Working | `#98` `2R-6`: the whole Night together (`feat/night-whole` on `feat/night-stall`) | Producer review & count |
| **Lead Programmer** | Working | `#93` `2L-8`, the gifts (`feat/nobody-gifts` on `feat/nobody-house-won` `a4c304b5`, which passed review); later the `feat/unity-world` sync | Producer review & count |
| **Item Programmer** | Waits for a free place | Camel Spit (`e2356d0d`) is done and passed review. Next: `#91` Cold Nose, then Long Sting | Next free place |
| **Artist and Animator** | Working | The cactus is mended and merged; now the `3C.3–6` traps (`art/traps-step3`) | Art Director |
| **UI/UX Designer** | Back; waits for a free place | No unfinished branch; next UI waits on Unity | Next brief |
| **Game Director** | Paused | [No unfinished branch](briefs.md#paused--game-director) (`review-night-pacing` `ec3ac943` merged) | Resume |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* `#91` Cold Nose ([ticket](../sandbox/ticket-land-weapons.md), section 5), promised to the Item Programmer.
