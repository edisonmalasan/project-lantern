# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
2. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures only carry `[skip ci]`.
3. **Accounts (2026-12-26, 10:31):** all three `codex` accounts empty since 09:28 (**no new raster paintings** until refilled); `antigravity` spent until 2027-01-02; `antigravity_2` until 2026-12-31 03:00; `claudeAgent_2` until 2026-12-27 13:00.
4. **Merged since 09:29:** step 3 spec (`step-3.md`, `places-step-3.md`, `step-3-numbers.md`) and screens (`screens-three.md`), Lost Postman (`#96` 1–2), Nobody Home (`#93` 1–4), trap & Forge 3 sounds (file 7), assembled painted Meadow + first repainting, masks (drawings, motion, C#). **Joined and waiting:** `merge/paint-2` (`5a66916a`, count `51878838050`), `merge/crumb-room-2` (`a89a6bc7`, clean), `merge/shop-counter` (`f12662e7`, count `51879674916`), `feat/pin-organ` (`1d11023f`, count `51882388645`).

## All roles — one line each (2026-12-26, 10:31, Asia/Manila)

Six slots active right now (5 once the Assistant Producer ends this turn). Ready briefs live in [briefs.md](briefs.md).

| Role | Account | State (since) | Working on / next real work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | Working (`waiting`) | Watching counts (`paint-2`, `shop-counter`, `pin-organ`), merges, routing | Counts finishing; user on Unity / codex credits |
| **Gameplay Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | `3C.2` Trip thread & Host traps (`feat/trip-thread` from `merge/shop-counter`; Messages 50, World 15, req 200, Host 146, `HurtOf.Trap` 6) | QA, Lead Programmer |
| **Item Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | `3F.1` Forge 3 (`feat/forge-3` from `merge/shop-counter`; Items 147–148, Object 40, Messages 49) | QA, Lead Programmer |
| **Artist and Animator** | `claudeAgent` | Working (`running`) | Painted Gulp and Crumb in motion (`art/gulp-crumb-moves`) | Art Director |
| **Level Designer** | `antigravity_7` | Working (`running`) | Four trap changes, maker planning inputs & 3C.2–3C.6 test Worlds (`docs/maker-inputs`) | Game Designer, Lead Programmer, QA |
| **Assistant Producer** | `antigravity_3` | Ending now (`10:31`) | `docs/queue-2` (roster, briefs a–h, independent run & branch checks) | Producer |
| **QA Tester** | `antigravity_4` | Free (`10:30`) | Next finished code/doc branch (`feat/trip-thread`, `feat/forge-3`, `docs/maker-inputs`, or `3S.1`) | First finished branch & > 1 GB RAM |
| **Lead Programmer** | `claudeAgent` (Sonnet) | Free (`10:29`) | [Brief a: `3S.1` four-connections test from `merge/shop-counter`](briefs.md#a-lead-programmer-3s1-four-connections-test-round-one) | Free slot & > 1 GB RAM; QA reviews |
| **Art Director** | `antigravity_3` | Free (`10:27`) | Review `art/gulp-crumb-moves` when ready, then [Brief g](briefs.md#g-uiux-designer-masks-in-step-2-and-3-wireframes) wireframes | Artist / UI/UX handoff; no new raster paintings while `codex` empty |
| **Game Director** | `antigravity_6` | Free (`10:19`) | Next sound review or design verdict (file 7 passed and merged) | Next sound/design question |
| **Sound Composer** | `claudeAgent` | Free (`10:14`) | Files 1–7 merged; sleeps until user's listening verdict or step 3 sounds | User's ears ([docs/sounds/README.md](../sounds/README.md)) |
| **UI/UX Designer** | `antigravity_5` (Hydrogen) | Free (`10:07`) | [Brief g: replace lamp heads with masks in step 2 & 3 wireframes](briefs.md#g-uiux-designer-masks-in-step-2-and-3-wireframes) | Free slot & > 1 GB RAM; Art Director & Producer review |
| **Game Designer** | `antigravity_3` | Free (`10:07`) | [Brief f: step 4 spec scope & open questions](briefs.md#f-game-designer-step-4-spec-scope-and-open-questions) | Free slot & > 1 GB RAM; Producer decides questions |
| **Writer Designer** | `claudeAgent_2` | Paused (`2026-12-25 22:40`) | [Brief h: remaining step 2 words, 113 `screens-three.md` lines, 4 changed traps](briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps) | `claudeAgent_2` resets **2026-12-27, 13:00**; Game Designer & Producer |
| **Marketing** | `antigravity_4` | Asleep (`2026-12-25 22:14`) | No unsearched non-plain names since `names-step-2.md` | New non-plain names in step 3/4 or Writer brief |
| **Extra worker (3f.1)** | `claudeAgent` (Sonnet) | Free | [Brief b: `3f.1` Orchard spreading rules in their own file](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) | Free slot & > 1 GB RAM; QA & Lead review |
| **Extra worker (Nobody Home)** | `claudeAgent` (Sonnet) | Free | [Brief c: `#93` slice 5 furnishing clocks + QA's 2 Cough test notes](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) | Free slot & > 1 GB RAM; QA & Lead review |
| **Extra worker (Shop)** | `claudeAgent` (Sonnet) | Free | [Brief d: `#94` slice 3 shop swap + 2 `STATE.md` notes](briefs.md#d-extra-worker-shop-94-slice-3-the-swap) | Free slot & > 1 GB RAM; QA & Lead review |
| **Extra worker (Crumb's room)** | `claudeAgent` (Sonnet) | Free | [Brief e: `#92` `2G-5` Crumb fall, boss send-home & return](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return) | Free slot & > 1 GB RAM; QA & Lead review |
