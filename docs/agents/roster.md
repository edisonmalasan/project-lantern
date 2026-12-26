# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues `#61`–`#97`. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
2. **Priority shift (2026-12-26):** the Unity half of the World is not begun ([first-unity-playtest.md](../sandbox/first-unity-playtest.md)). After the tickets now in work, building that half (`docs/sandbox/unity-side.md`) comes **before** more rule slices.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-26, 11:05):** all three `codex` accounts empty since 09:28 (**no new raster paintings**); `antigravity` spent until 2027-01-02; `antigravity_2` until 2026-12-31 03:00; `claudeAgent_2` until 2026-12-27 13:00.
5. **Merged today (through `a82ccb20`):** masks (drawings, motion, C#), painted Gulp & Crumb in motion, masks in all 35 wireframes (`e9aacdf6`), paint tools (`#95` slice 2), Crumb moves into a room (`#92`, `2G-4`), first Unity playtest plan (`03c553f9`), step 3 spec/screens/trap sounds, step 4 open questions (decision 76), Postman (`#96` 1–2), Nobody Home (`#93` 1–4), painted Meadow. **Joined & waiting:** `merge/shop-counter` (count `51879674916`), `feat/trip-thread` (counts `51882388645`, `51887440559`), `merge/forge-3` (join/count).

## All roles — one line each (2026-12-26, 11:05, Asia/Manila)

Six slots active right now (5 once the Assistant Producer ends this turn). Ready briefs live in [briefs.md](briefs.md).

| Role | Account | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent` | Working (`waiting`) | Watching counts (`shop-counter`, `pin-organ`, `trip-thread`) & full runs, merges, routing | Counts finishing; user on Unity / `codex` credits |
| **Lead Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | `3S.2` slice 1 (`feat/live-chunks`), then `docs/sandbox/unity-side.md` (Unity-half plan) | QA on `3S.2`; Producer on `unity-side.md` |
| **Gameplay Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | Finishing trap work (`feat/trip-thread` / `3C.3`), then Unity-half work from `unity-side.md` | QA, Lead Programmer |
| **Item Programmer** | `claudeAgent` (Sonnet) | Working (`running`) | Joining `feat/forge-3` (`merge/forge-3`, Messages 51, Items 147–148, Object 40), then Unity-half work | QA, Lead Programmer |
| **Level Designer** | `antigravity_7` | Working (`running`) | Drawing the small first World for the first Unity evening | Game Designer, Lead Programmer, QA |
| **Assistant Producer** | `antigravity_3` | Ending now (`11:05`) | `docs/queue-3` (`tickets.md` audit `#61`–`#97`, `roster.md`, `briefs.md`, `STATE.md` check) | Producer |
| **QA Tester** | `antigravity_4` | Free (`10:55`) | Next finished branch (`merge/forge-3`, `feat/live-chunks`, `places.toml` `allow_overlap`, or small first World) | First finished branch & > 1 GB RAM |
| **UI/UX Designer** | `antigravity_5` (Hydrogen) | Free (`11:00`) | [Brief i: 1-page first-evening minimal World UI contract (`docs/sandbox/first-world-ui.md`)](briefs.md#i-uiux-designer-first-evening-minimal-world-ui-contract) | Free slot & > 1 GB RAM (spares `claudeAgent`); Producer & Lead review |
| **Artist and Animator** | `claudeAgent` | Free (`10:51`) | [Brief j: BC7 multiple-of-4 first-evening Meadow cut sheets + `SwingOwn` fix](briefs.md#j-artist-and-animator-bc7-ready-first-evening-sheets-and-swingown-fix) | Free slot & > 1 GB RAM; Art Director reviews |
| **Art Director** | `antigravity_3` | Free (`11:00`) | Nothing now (no `codex` raster painting); next: review Brief j sheets or first-World art checks | Artist handoff or `codex` refill |
| **Game Designer** | `antigravity_3` | Free (`10:58`) | Nothing now (`first-unity-playtest.md` & `step-4-questions.md` merged); next: check Level Designer's small first World | Level Designer handoff or Unity playtest results |
| **Game Director** | `antigravity_6` | Free (`10:19`) | Nothing now (files 1–7 passed & merged); next: pacing check on Level Designer's small first World | Level Designer handoff or next sound/feel check |
| **Sound Composer** | `claudeAgent` | Free (`10:14`) | Nothing now — files 1–7 cover the first playable evening and wait for the user's ears | User's listening verdict ([docs/sounds/README.md](../sounds/README.md)) |
| **Writer Designer** | `claudeAgent_2` | Paused (`2026-12-25 22:40`) | [Brief h: remaining step 2 words, 113 `screens-three.md` lines, `map.wait_lamp`, 4 changed traps](briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps) | `claudeAgent_2` resets **2026-12-27, 13:00**; Game Designer & Producer |
| **Marketing** | `antigravity_4` | Asleep (`2026-12-25 22:14`) | Nothing now — no unsearched non-plain names since `names-step-2.md` | New non-plain names from Writer / step 4 |
| **Extra worker (3f.1)** | `claudeAgent` (Sonnet) | Free | [Brief b: `3f.1` Orchard spreading rules](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) — *after the Unity half unless a slot would stay empty* | Unity-half priority; QA & Lead review |
| **Extra worker (Nobody Home)** | `claudeAgent` (Sonnet) | Free | [Brief c: `#93` slice 5 furnishing clocks](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) — *after the Unity half unless a slot would stay empty* | Unity-half priority; QA & Lead review |
| **Extra worker (Shop)** | `claudeAgent` (Sonnet) | Free | [Brief d: `#94` slice 3 shop swap](briefs.md#d-extra-worker-shop-94-slice-3-the-swap) — *after the Unity half unless a slot would stay empty* | Unity-half priority; QA & Lead review |
| **Extra worker (Crumb's room)** | `claudeAgent` (Sonnet) | Free | [Brief e: `#92` `2G-5` Crumb return](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return) — *after the Unity half unless a slot would stay empty* | Unity-half priority; QA & Lead review |
