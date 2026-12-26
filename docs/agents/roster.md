# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
2. **Unity half first (decision 77):** [unity-side.md](../sandbox/unity-side.md) is underway — U1 is merged, U2–U8 built as rules, U4b/U10 and the shell (`feat/unity-world`, U9 + S1–S5) are in work. The shell stays off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-26, 15:35, read from `t3_thread_list`):** **`codex`, `codex_2`, `codex_3` answer again** (programmers and UI/UX moved to them; raster painting works again). `antigravity` spent until 2027-01-02; `antigravity_2` until 2026-12-31 03:00; `claudeAgent_2` until 2026-12-27 13:00.
5. **Merged since 14:40 (`1c2921e4`):** live Chunks (`Messages 52`), `3F.3` crafting page, U1 (`feat/feel-world` 1–2), plain Block colours, first-World sheets (1–2) & flattened three, dig-and-place art, first-evening sound clips, pacing check.

## All roles — one line each (2026-12-26, 15:35, Asia/Manila)

Six slots active right now (5 once the Assistant Producer ends this turn). Ready briefs live in [briefs.md](briefs.md). Accounts and states come directly from `t3_thread_list`.

| Role | Account (model) | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent` (`claude-opus-5-6`) | Working (`waiting`) | Watching GitHub counts & runs, merges, routing | Counts & `rules` runs finishing; user on Unity |
| **Lead Programmer** | `codex_2` (`gpt-6.3-astra`) | Working (`running`) | `feat/unity-world` (`2d1e1cc2`): join of U1–U8, shell file split (`unity-side.md §8`), U9 & S2 | Shell parts S1/S3/S4/S5; Unity compile |
| **Gameplay Programmer** | `codex_3` (`gpt-6.3-astra`) | Working (`running`) | U4b `feat/plain-looks` (`cde052c6`, includes `art/plain-blocks-2`), then shell S1 & S3 | QA on U4b; Lead on `feat/unity-world` |
| **Item Programmer** | `codex` (`gpt-6.3-astra`) | Working (`running`) | U10 `feat/friend-digs` (`da80242c`, Messages 54), then shell S4 & S5 | QA on U10; Lead on `feat/unity-world` |
| **Art Director** | `antigravity_3` (`gemini-4-neon`) | Working (`running`) | Directing Crumb's stall painting via `codex` helper (`Paint Crumb's stall (try 1)` ended 15:27); next: pass/cut verdict & review `docs/map-and-delivery-redesign` | Painter retry or Artist handoff |
| **Assistant Producer** | `antigravity_3` (`gemini-4-neon`) | Ending now (`15:35`) | `docs/state-unity-half` (`STATE.md`, `numbers.md`, `roster.md`, `tickets.md`, `waiting-for-unity.md`) | Producer |
| **QA Tester** | `antigravity_4` (`gemini-4-neon`) | Free (`15:32`) | Re-check U8 `feat/world-bar` (`fdb5878a`), then review U4b `feat/plain-looks`, U10 `feat/friend-digs` and shell S1–S5 | Green `rules` run on U8 / U4b / U10 |
| **UI/UX Designer** | `codex` (`gpt-6.3-astra`) | Free (`15:26`) | Pushed `docs/map-and-delivery-redesign` (`3f0a0d96`); next: answer S4 layout questions or step-3 screen mends after review | Art Director & Game Designer review |
| **Artist and Animator** | `claudeAgent` (`claude-opus-5-6`) | Free (`15:24`) | Finished first-World sheets 1–2, flattened three & dig-and-place art; next: cut Crumb's stall sheet once Art Director passes it | Art Director pass on Crumb's stall |
| **Game Director** | `antigravity_6` (`gemini-4-hydrogen`) | Free (`15:17`) | Finished `docs/first-world-pacing` (merged); next: nothing until first Unity playtest or new audio/feel review | Running Unity or new sounds |
| **Sound Composer** | `claudeAgent` (`claude-opus-5-6`) | Free (`15:16`) | Finished `sound/first-world-clips` (merged); next: nothing until user listens ([docs/sounds/README.md](../sounds/README.md)) or S5 asks for clip tweaks | User's ears or S5 integration |
| **Level Designer** | `antigravity_7` (`gemini-4-hydrogen`) | Free (`15:01`) | Finished `feat/feel-world-2` (merged); next: nothing until first Unity playtest gives layout feedback | Running Unity |
| **Game Designer** | `antigravity_3` (`gemini-4-neon`) | Free (`10:58`) | Review `docs/map-and-delivery-redesign` (`3f0a0d96`); no step-4 tickets until step 3 is played in Unity | Producer routing; Unity playtest |
| **Writer Designer** | `claudeAgent_2` (`claude-opus-5-6`) | Paused (`2026-12-25 22:40`) | [Brief h: remaining step 2 words, 113 `screens-three.md` lines, `map.wait_lamp`, 4 changed traps](briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps) | `claudeAgent_2` resets **2026-12-27, 13:00** |
| **Marketing** | `antigravity_4` (`gemini-4-neon`) | Asleep (`2026-12-25 22:14`) | Nothing now — no unsearched non-plain names since `names-step-2.md` | New non-plain names from Writer / step 4 |
| **Extra worker (3f.1)** | `claudeAgent` (Sonnet) | Free | [Brief b: `3f.1` Orchard spreading rules](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) — *after the Unity half unless a slot stays empty* | Unity-half priority; QA & Lead |
| **Extra worker (Nobody Home)** | `claudeAgent` (Sonnet) | Free | [Brief c: `#93` slice 5 furnishing clocks](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) — *after the Unity half unless a slot stays empty* | Unity-half priority; QA & Lead |
| **Extra worker (Shop)** | `claudeAgent` (Sonnet) | Free | [Brief d: `#94` slice 3 shop swap](briefs.md#d-extra-worker-shop-94-slice-3-the-swap) — *after the Unity half unless a slot stays empty* | Unity-half priority; QA & Lead |
| **Extra worker (Crumb's room)** | `claudeAgent` (Sonnet) | Free | [Brief e: `#92` `2G-5` Crumb return](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return) — *after the Unity half unless a slot stays empty* | Unity-half priority; QA & Lead |
