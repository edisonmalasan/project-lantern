# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), `feel-world-3` (`2170700c`), and `slope-grass` (`7d390a80`) are merged on `next-playtest` (`9103a643`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 14:18 (`9103a643`):** `#94` Crumb's live stall (`5adb0730`, closed), `#81` cactus pricks (`42ccffca`, `HurtOf 7`, closed), `#91` Conker (`9103a643`, `Messages 59`), `3H.1` accessory-places spec (`546f9c0f`), `2I` review (`e0d9c812`, `#100` opened), `screens-two-night` (`6ba2daea`), `art-bag2-and-npcs` (`2516d6b5`), Night pacing & five cures (`ec3ac943`, `fb427527`), Hammer shape words (`6161da50`) & Peg words (`22977346`).

## All roles — one line each (2026-12-28, 22:02, Asia/Manila)

Working now: Producer, Gameplay Programmer, Item Programmer, Level Designer, Writer Designer and Art Director. That is six, the most at one time.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`going-home`, `paint-tools`, `camel-spit`, `cold-nose`; next `falling-news`, `cold-nose-fetch`, `long-sting`), merges (`merge/paint`, `merge/sand`, `merge/home`), reviews | Counts finishing |
| **Gameplay Programmer** | Working | Mends The Other Boot (`feat/boot-mend`) after the Game Designer's review. Going home (`feat/going-home-2`) and your own bed (`feat/own-bed` `9e929be0`) passed, and the *Latchkey* by a helper (`feat/latchkey` `a912954e`) | Review & count |
| **Level Designer** | Working | `#91`, the finds of the lands: lamps, Hard Head, recipes (`feat/land-finds`). The painter's tools (`feat/paint-tools` `f872cb6b`) and the door in Peg's room (`feat/peg-door` `6e1b3dac`) passed their reviews and wait for their counts | Producer review & count |
| **Game Designer** | Free | Reviewed The Other Boot: mend. Next: a second look at the mend | A free place |
| **Assistant Producer** | Paused until 2026-12-31, 19:00 | The Producer keeps the pages meanwhile | Producer |
| **Art Director** | Working | A second look at the House furniture, the [lamps of the lands](../design-system/land-lamps.md) and icon sheets 3 to 6 (`verdict/house-and-lamps`) | Producer |
| **Writer Designer** | Working | `#96` slice 6, the Lost Postman comes in the Night (`feat/postman-night`). Slices 3 to 5 passed their reviews (`feat/returned-post` `0cb23b13`) | Producer review & count |
| **Lead Programmer** | Free | `feat/unity-world` is up to date with `45eccc78`, rules green; [what to check at the first compile](waiting-for-unity.md) is written on that branch. Next: bring that branch up to date again, after the merges | A free place |
| **Item Programmer** | Working | Joins Camel Spit, Cold Nose and Long Sting (`merge/weapons`) | Counts |
| **Artist and Animator** | Free | Helpers drew every bag icon ([sixth sheet](../design-system/bag-icons-6.md)) and the [lamps of the lands](../design-system/land-lamps.md) (merged). Their own second drawing of the House furniture (`art/house-furniture`) is not used: the thatched set was merged first | A free place |
| **UI/UX Designer** | Free | The [going-home screens](../sandbox/screens-going-home.md) are done and merged | A free place |
| **Game Director** | Free | Going home passed their second look, on paper | A free place |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|

*Next code pickup for a free programmer:* `#96` slices 5 and 6.
