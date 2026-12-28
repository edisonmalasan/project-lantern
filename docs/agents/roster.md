# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`), `feel-world-3` (`2170700c`), and `slope-grass` (`7d390a80`) are merged on `next-playtest` (`9103a643`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 14:18 (`9103a643`):** `#94` Crumb's live stall (`5adb0730`, closed), `#81` cactus pricks (`42ccffca`, `HurtOf 7`, closed), `#91` Conker (`9103a643`, `Messages 59`), `3H.1` accessory-places spec (`546f9c0f`), `2I` review (`e0d9c812`, `#100` opened), `screens-two-night` (`6ba2daea`), `art-bag2-and-npcs` (`2516d6b5`), Night pacing & five cures (`ec3ac943`, `fb427527`), Hammer shape words (`6161da50`) & Peg words (`22977346`).

## All roles — one line each (2026-12-28, 15:08, Asia/Manila)

Five slots active right now (4 once the Assistant Producer ends this turn). Two roles are free; eight roles are paused.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`nobody-fetch-sit` `52241335532`, `paint-strokes` `52243190553`, `thigh-bone` `52244521437`; next `ask-sources`), `next-playtest` `52244739557`, merges, reviews | Counts finishing |
| **Gameplay Programmer** | Working | `#99` Peg `2J-1` (`feat/peg-knocks` `2b26ec2c`, merged `next-playtest`, `rules` `52244981168` running) | Producer review & count |
| **Level Designer** | Working | `#98` `2R-1` (`feat/night-schedule` `7fd135e9`, `Save 16`, `rules` `52244817192` running) | Producer review & count |
| **Game Designer** | Working | `#100` Ask Crumb slice 2 (`feat/ask-met` `b1c4dc24`, `Save 18`, `rules` `52245081694` running) | Producer review & count |
| **Assistant Producer** | Ending now (`15:08`) | `docs/state-1228-7` (status pages, cold-pickup briefs for paused roles, idle-role check) | Producer |
| **Art Director** | Free (`14:30`) | **[Brief A2: review Hill Ram, Crowcoat & Dandelion Owlet motion sheets](briefs.md#a2-art-director-review-hill-ram-crowcoat-and-dandelion-owlet-motion-sheets)** | Producer |
| **Writer Designer** | Free (`14:54`) | **None** for Steps 1–3 (`words-step-2.md` §7 has Step-4 rows only; `words-step-3.md` & `3H.1` complete) | Next Step-3 spec or Unity |
| **Lead Programmer** | Paused | Cold pickup: [`feat/nobody-house-won` (`534f62a7`, `#93` `2L-7`/`2L-8`) & `feat/unity-world` sync](briefs.md#paused--lead-programmer) | Resume or cold pickup |
| **Item Programmer** | Paused | Cold pickup: [`feat/camel-spit` (`751ee148`, `#91`, red `52240458417`)](briefs.md#paused--item-programmer) | Resume or cold pickup |
| **Artist and Animator** | Paused | Cold pickup: [`art/side-lands-plants` (not pushed — start from `9103a643`)](briefs.md#paused--artist-and-animator) | Resume or cold pickup |
| **UI/UX Designer** | Paused | [No unfinished branch](briefs.md#paused--uiux-designer) (`screens-two-night` `6ba2daea` merged; next UI waits on Unity) | Resume & Unity |
| **Game Director** | Paused | [No unfinished branch](briefs.md#paused--game-director) (`review-night-pacing` `ec3ac943` merged) | Resume |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | [No unfinished branch](briefs.md#paused--sound-composer-until-2026-12-30-0300); ready for [Brief 3a](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips) & [Brief 3b](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return `2026-12-30`; user's ears |
| **QA Tester** | Paused | [No unfinished branch](briefs.md#paused--qa-tester) (independent code reviews & Unity `D1–D2` playtests) | Resume |
| **Marketing** | Paused | [No unfinished branch](briefs.md#paused--marketing) (`names-step-3` merged `7be5a42e`) | Resume |

## Roles without work right now — next real unblocked job (no Unity, steps 1–3 only, decision 76)

| Role | Next real unblocked job | Exact source in our pages |
|---|---|---|
| **Art Director** *(free `14:30`)* | Visual review & verdict on the three merged Pass-2 Meadow Mob motion sheets (**Hill Ram**, **Crowcoat**, **Dandelion Owlet** — the only merged Pass-2 motion sheets still without an Art Director verdict) — [Brief A2](briefs.md#a2-art-director-review-hill-ram-crowcoat-and-dandelion-owlet-motion-sheets) | `docs/design-system/hill-ram-parts.md` (`pictures/hill-ram-parts.png`, `hill-ram-charge.png`); `docs/design-system/meadow-mob-moves.md` (`pictures/crowcoat-parts.png`, `dandelion-owlet-parts.png`) |
| **Writer Designer** *(free `14:54`)* | **None.** Every Step-2 & Step-3 wording row is merged (`words-step-2.md` §7 now holds only Step-4 items; `ticket-accessory-places.md:131` confirms `3H.1` needs no new keys; decision 76 holds Step 4) | `docs/sandbox/words-step-2.md:849–855`; `docs/sandbox/ticket-accessory-places.md:129–131` |

*Next code pickups when an active programmer finishes (ready in [briefs.md](briefs.md)):* (1) finish paused `feat/camel-spit` (`751ee148`, `#91` — [Brief P1](briefs.md#p1-next-free-programmer-finish-camel-spit-91-featcamel-spit)); (2) finish paused `feat/nobody-house-won` (`534f62a7`, `#93` `2L-7` + `2L-8` — [Brief P2](briefs.md#p2-next-free-programmer-finish-nobody-home-2l-7-and-2l-8-93-featnobody-house-won)); (3) standalone Step-3 `3H.1` accessory places (`HideWear = 204` — [Brief P3](briefs.md#p3-next-free-programmer-accessory-places-3h1-hidewear-204)).
