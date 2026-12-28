# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
2. **Unity half first (decision 77):** U1, U3 and U4 are merged; `feat/unity-world` (`583fb2b9`) joins U1–U10, U4b (`78067842`), U2 fix (`e0354af0`), S1–S5 and `next-playtest` through `3b711ef4` (full `rules` `52195370995` running). The shell stays off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-28, 08:26, read from `t3_thread_list`):** Producer moved to `claudeAgent_2` (shared with Writer); `claudeAgent` (Sound Composer) is out until `2026-12-30, 03:00`; `antigravity_4` (QA Tester, Marketing) is switched off for this project (user decides, `goal.md` rule 7); `codex`, `codex_2`, `codex_3` all answer; `antigravity` until `2027-01-02`; `antigravity_2` until `2026-12-31, 03:00`.
5. **Merged today (`a82f3b4f`):** U3 `feat/world-session`, U4 `feat/chunk-looks`, Hill Ram parts/moves, Crowcoat, Dandelion Owlet, `art/audition-bag-icons` (52 sheets), `docs/first-world-shell-ui` (16 code diffs), `docs/state-1555`, `docs/map-redesign-review`, `docs/words-step-2-3`.

## All roles — one line each (2026-12-28, 08:26, Asia/Manila)

Six slots active right now (5 once the Assistant Producer ends this turn). States and accounts come from `t3_thread_list` and 08:26–08:33 updates.

| Role | Account (model) | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent_2` (`claude-opus-5-6`) | Working (`running`) | Counts (U5/U7/U6 running; U2, U8, U10, U4b next), `52195003277` & `52195370995`, merges, routing | Counts & `rules` runs |
| **Lead Programmer** | `codex_2` (`gpt-6.3-astra`) | Working (started 08:26) | Joined U4b, U2 fix `e0354af0` & `3b711ef4` into `feat/unity-world` (`583fb2b9`) | `52195370995`; `feat/shell-fixes` & `feat/world-cues` |
| **Gameplay Programmer** | `codex_3` (`gpt-6.3-astra`) | Working (`running`) | S5 `#41` `feat/world-cues` (`Messages 55`, Host `150 WorldCue`) | Lead / Item review |
| **Item Programmer** | `codex` (`gpt-6.3-astra`) | Working (started 08:32) | `feat/shell-fixes` (`21eab330`, 13 pre-evening rows from `first-world-shell-ui.md`); next: [Brief 1: review U4b `feat/plain-looks`](briefs.md#1-item-programmer-independent-review-of-u4b-featplain-looks-78067842) | Lead review |
| **UI/UX Designer** | `codex` (`gpt-6.3-astra`) | Working (`running`) | Finished `docs/first-world-shell-ui` (`a82f3b4f`, merged); working on 2 map mends from `docs/map-redesign-review` | Game Designer & Level Designer |
| **Assistant Producer** | `antigravity_3` (`gemini-4-neon`) | Ending now (`08:33`) | `docs/state-1228` (status pages + 3 broken links + `WorldCue 150`) | Producer |
| **Art Director** | `antigravity_3` (`gemini-4-neon`) | Free (`12-26 16:24`) | **[Rank 2 — Brief 2: review `art/audition-bag-icons` (`3a130850`) + Field stone in moss](briefs.md#2-art-director-review-audition-icons-and-paint-field-stone-in-moss)** | Free slot; Producer |
| **Game Designer** | `antigravity_3` (`gemini-4-neon`) | Free (`08:23`) | **[Rank 3 — Brief 3: rule review of merged `docs/words-step-2-3`](briefs.md#3-game-designer-rule-review-of-merged-docswords-step-2-3)** | Free slot; Producer & Writer |
| **Artist and Animator** | `codex_2` (`gpt-6.3-astra`) | Free (`08:28`) | Finished `art/audition-bag-icons` (`3a130850`); next: pack Crowcoat & Dandelion Owlet into Meadow pass 2 (`first-world.json`, like `art/hill-ram-parts`) | Free slot; Art Director & Lead |
| **Writer Designer** | `claudeAgent_2` (`claude-opus-5-6`) | Free (`08:25`) | Nothing now — Brief `h` merged (`6819935c`); shares `claudeAgent_2` with Producer | Game Designer review or new S1/S4 keys |
| **Level Designer** | `antigravity_7` (`gemini-4-hydrogen`) | Free (`12-26 15:01`) | Nothing now — `feat/feel-world-2` & Step-3 places merged; next: check UI/UX's 2 map mends | UI/UX map mends or running Unity |
| **Game Director** | `antigravity_6` (`gemini-4-hydrogen`) | Free (`12-26 15:17`) | Nothing now — pacing & sound files 1–7 passed and merged | Running Unity or new audio |
| **QA Tester** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-26 16:17`) | Account switched off for this project — user must restore or choose another (`goal.md`, rule 7) | User decision |
| **Marketing** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-25 22:14`) | **[Rank 4 — Brief 4: search Pin organ, Hour weight, Popper mine](briefs.md#4-marketing-search-three-new-step-3-trap-names)** (blocked by account) | User decision (`goal.md`, rule 7) |
| **Sound Composer** | `claudeAgent` (`claude-opus-5-6`) | Paused (`12-26 15:16`) | Nothing now — first-evening clips merged; `claudeAgent` out until `2026-12-30, 03:00` | User's ears ([docs/sounds/README.md](../sounds/README.md)) |
| **Extra worker (3f.1)** | `codex` / `codex_2` | Free | Rank 5: [Brief b: `3f.1` Orchard spreading](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) — *after U4b review unless a slot stays empty* | Lead / Item review |
| **Extra worker (Crumb's room)** | `codex` / `codex_2` | Free | Rank 6: [Brief e: `#92` `2G-5` Crumb return](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return) — *closes `#92`* | Lead / Item review |
| **Extra worker (Shop)** | `codex` / `codex_2` | Free | Rank 7: [Brief d: `#94` slice 3 shop swap](briefs.md#d-extra-worker-shop-94-slice-3-the-swap) | Lead / Item review |
| **Extra worker (Nobody Home)** | `codex` / `codex_2` | Free | Rank 8: [Brief c: `#93` slice 5 furnishing clocks](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) | Lead / Item review |

## Independent reviewers for branches waiting for review (while QA Tester is blocked)

| Branch / commit | Author | Independent reviewer(s) who can check it now |
|---|---|---|
| `feat/shell-fixes` (`21eab330`, in work) | Item Programmer | **Lead Programmer** or **Gameplay Programmer** (UI check: **UI/UX Designer**) |
| `feat/world-cues` (in work) | Gameplay Programmer | **Lead Programmer** or **Item Programmer** |
| `feat/plain-looks` (`78067842`, U4b) | Gameplay Programmer | **Item Programmer** (free on `codex`, Rank 1); alternate: **Lead Programmer** |
| `docs/words-step-2-3` (`6b6ae03c`, merged `6819935c`) | Writer Designer | **Game Designer** (free on `antigravity_3`, Rank 3); alternate for clarity/tone: **Game Director** |
| `art/audition-bag-icons` (`3b711ef4`, merged) | Artist and Animator | **Art Director** (visual check, Rank 2); JSON/list: **Lead Programmer** |
| `art/warning-tint-rule` (`8a1edfd7`, unmerged) | Art Director | **Artist and Animator** (or **Producer** — 1 line in `style.md` + `hill-ram-repaint.png`) |
| `docs/first-world-shell-ui` (`a82f3b4f`, merged) & 2 map mends | UI/UX Designer | Shell UI: **Lead** (has 16 diffs, incl. 22 px Leave overlap), **Gameplay/Item** & **Writer** (`†` keys); map mends: **Game Designer** & **Level Designer** (visual: **Art Director**) |

## Ranked next jobs for idle roles (2026-12-28, 08:26 — best first)

Full briefs for ranks 1–4 are in [briefs.md](briefs.md).

| Rank | Role | Unblocked job & ending file | Who needs it & when | Why not busywork | Time |
|---|---|---|---|---|---|
| **1** | **Item Programmer** (on `feat/shell-fixes`; next) | Independent code review of U4b `feat/plain-looks` (`78067842`) → verdict to Producer & Gameplay | Producer (count queue) & Lead **next** (or Lead if free first) | QA Tester is blocked by `antigravity_4`; unblocks U4b's 31-mistake count | 15 min |
| **2** | **Art Director** (free `12-26 16:24`) | Review `art/audition-bag-icons` (`3a130850`) + paint & cut Field stone in moss (`docs/design-system/painted-meadow.md` §2) | Artist's 14 icons (ready now) & pass-2 Meadow ground (under every foot from minute 0) | Unblocks merging 14 bag icons and upgrades Meadow ground; `codex` painting works | 25 min |
| **3** | **Game Designer** (free `08:23`) | Independent rule review of merged `docs/words-step-2-3` (`docs/sandbox/words-step-2.md`, `words-step-3.md`) → short verdict | Writer, UI/UX (updating draft pictures), Producer | Writer's brief requires Game Designer review; catches rule/key drift before UI/UX redraws PNGs | 15 min |
| **4** | **Marketing** (*blocked by `antigravity_4`*) | Search three new trap names (*Pin organ*, *Hour weight*, *Popper mine*) → `docs/research/names-step-3.md` | Writer & Producer before Step-3 code/UI locks names | Real public name check; ready the moment user restores or switches account | 10 min |
| **5** | **Artist & Animator** (free `08:28`) | Pack merged Crowcoat & Dandelion Owlet cuts into Meadow pass 2 (`first-world.json` + moves, like `art/hill-ram-parts`) | Pass-2 painted Meadow (`art/crowcoat` & `art/dandelion-owlet` are already merged & passed) | Completes Meadow creature pass-2 sheets with no waiting on new raster painting | 25 min |
| **6** | **Extra / Item Programmer** | `3f.1` standalone Crumble spreading (`CrumbleSpread.cs`, [Brief b](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one)) | Step 3 round 1 | Zero shared-file clash with Unity shell; independent review by Lead/Gameplay | 30 min |
| **7** | **Extra / Item Programmer** | `#92` `2G-5` Crumb return (`ResidentWays.cs`, [Brief e](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return)) | Closes `#92` | Completes Crumb's Resident loop beside merged stall art | 25 min |
| **8** | **Extra / Item Programmer** | `#94` slice 3 shop swap (`Shops.cs`, [Brief d](briefs.md#d-extra-worker-shop-94-slice-3-the-swap)) | Step 2 shop | Completes core shop swap + `Bag.Holds` reuse | 25 min |
| **9** | **Extra / Item Programmer** | `#93` slice 5 furnishing clocks (`NobodyHome*.cs`, [Brief c](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks)) | Step 2 boss | Advances `#93` and fixes QA's two Cough test notes | 30 min |
| **10** | **Level Designer** (free `12-26 15:01`) | **Nothing now**, because `feat/feel-world-2` and Step-3 places are merged, and Step 4 waits on Unity (decision 76) | Next: check UI/UX's 2 map mends once pushed | Avoids premature Step-4 layout rework | — |
| **11** | **Game Director** (free `12-26 15:17`) | **Nothing now**, because first-World pacing and sound files 1–7 are passed and merged | Next: running Unity or new audio | Avoids busywork before playtest or user listening | — |
| **12** | **Writer Designer** (free `08:25`) | **Nothing now**, because Brief `h` just merged (`6819935c`) and shares `claudeAgent_2` with Producer | Next: mends from Brief 3 or any missing S1/S4 keys | Saves `claudeAgent_2` quota for Producer | — |
| **13** | **Sound Composer** (paused) | **Nothing now**, because first-evening clips are merged, files 1–7 wait for user's ears, and `claudeAgent` is out until `12-30 03:00` | User ([docs/sounds/README.md](../sounds/README.md)) | Account out & audio awaits user verdict | — |
