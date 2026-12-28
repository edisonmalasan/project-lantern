# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`). Memory is tight today (~1.1 GB free): avoid roles that spawn a second helper unless slots and memory allow.
   **Finished work is reported to the Producer only.** The Producer starts the reviewers and tells the Assistant Producer. A message to a resting role starts it, so three requests at once broke the limit on 2026-12-28 (8 roles, 0.74 GB free). Answering a role that is already at work is fine.
2. **Unity half assembled (decision 77):** `feat/unity-world` (`1127a53a`) joins U1–U10, U4b, U2 fix `e0354af0`, S1–S5, `feat/shell-fixes` (`a80b831a`), `feat/world-cues` (`55fa9a94`) and `next-playtest` through `19b8a2c1`. Keep the shell off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-28, 09:02, read from `t3_thread_list`):** Producer & Writer share `claudeAgent_2`; `claudeAgent` (Sound Composer) out until `2026-12-30, 03:00`; `antigravity_4` (QA Tester, Marketing) switched off for this project (user decides, `goal.md` rule 7); `codex`, `codex_2`, `codex_3` all answer; `antigravity` until `2027-01-02`; `antigravity_2` until `2026-12-31, 03:00`.
5. **Merged since 08:33 (`19b8a2c1`):** 18 shell words (`c7afa484`), map & Postman redraws (`45365124`, `23baf5c3`), step-3 word review & mends (`dd83c859`, `655437aa`), Crowcoat & Dandelion Owlet moves (`19b8a2c1`, 33+20 sheets).

## All roles — one line each (2026-12-28, 09:02, Asia/Manila)

Four slots active right now (3 once the Assistant Producer ends this turn). States and accounts come directly from `t3_thread_list`.

| Role | Account (model) | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent_2` (`claude-opus-5-6`) | Working (`running`) | Counts (U5/U7/U6 running; U2, U8, U10, U4b, `world-cues`, `shell-fixes` next), merges, routing | Counts finishing |
| **Lead Programmer** | `codex_2` (`gpt-6.3-astra`) | Working (`running`) | `feat/unity-world` (`1127a53a`): joined `shell-fixes` & `world-cues`, connecting the 3 sounds | Full `rules` run; Unity compile |
| **Gameplay Programmer** | `codex_3` (`gpt-6.3-astra`) | Working (`running`) | `feat/crumb-return` (`#92` `2G-5`, res. `Messages.Version 56`, closes `#92`) | Lead / Item review & count |
| **Assistant Producer** | `antigravity_3` (`gemini-4-neon`) | Ending now (`09:02`) | `docs/state-1228-2` (status pages, `WorldCue`/56, Lamp Streets → Sunk City, step-2 audit) | Producer |
| **Item Programmer** | `codex` (`gpt-6.3-astra`) | Free (`08:57`) | **[Rank 1 — Brief 1: `#94` slice 3, Crumb's shop swap](briefs.md#1-item-programmer-94-slice-3-crumbs-shop-swap)** (0 helpers) | Free slot; Lead / Gameplay review |
| **Art Director** | `antigravity_3` (`gemini-4-neon`) | Free (`08:56`) | **[Rank 2 — Brief 2: icon check (0 helpers) + Field stone repaint (1 `codex` helper)](briefs.md#2-art-director-review-audition-icons-and-paint-field-stone-in-moss)** | RAM > 1 GB before painting |
| **Artist and Animator** | `codex_2` (`gpt-6.3-astra`) | Free (`08:56`) | **[Rank 3 — Brief 3: step-2 UI pictures (`screens-two.md`: door card, umbrella, 15 paints, 4 walls)](briefs.md#3-artist-and-animator-step-2-ui-pictures-for-screens-twomd)** (0 helpers) | Free slot; Art Director review |
| **UI/UX Designer** | `codex` (`gpt-6.3-astra`) | Free (`08:57`) | **[Rank 4 — Brief 4: sync step-3 wireframe PNGs with final `words-step-3.md`](briefs.md#4-uiux-designer-sync-step-3-wireframes-with-final-words-step-3md)** (0 helpers) | Free slot; Game Designer & Writer |
| **Game Designer** | `antigravity_3` (`gemini-4-neon`) | Free (`08:47`) | Nothing now — step-3 spec, map review & word review all merged; no step-4 tickets (decision 76) | Running Unity (or `#81` birch ruling) |
| **Writer Designer** | `claudeAgent_2` (`claude-opus-5-6`) | Free (`08:46`) | Nothing now — step-2/3 words & 18 shell words all merged; shares `claudeAgent_2` with Producer | New step-2/3 text needs |
| **Level Designer** | `antigravity_7` (`gemini-4-hydrogen`) | Free (`12-26 15:01`) | Nothing now — `feat/feel-world-2`, step-3 places & map mends merged; step 4 waits on Unity | Running Unity |
| **Game Director** | `antigravity_6` (`gemini-4-hydrogen`) | Free (`12-26 15:17`) | Nothing now — pacing & sound files 1–7 passed and merged | Running Unity or new audio |
| **QA Tester** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-26 16:17`) | Account switched off for this project — user must restore or choose another (`goal.md`, rule 7) | User decision |
| **Marketing** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-25 22:14`) | [Marketing brief: search *Pin organ*, *Hour weight*, *Popper mine*](briefs.md#m-marketing-search-three-new-step-3-trap-names-blocked-by-account) (0 helpers; blocked by account) | User decision (`goal.md`, rule 7) |
| **Sound Composer** | `claudeAgent` (`claude-opus-5-6`) | Paused (`12-26 15:16`) | Nothing now — first-evening clips merged; `claudeAgent` out until `2026-12-30, 03:00` | User's ears ([docs/sounds/README.md](../sounds/README.md)) |
| **Extra worker (3f.1)** | `codex` / `codex_2` | Free | Rank 5: [Brief b: `3f.1` Orchard spreading](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) (0 helpers) | Lead / Item / Gameplay review |
| **Extra worker (Nobody Home)** | `codex` / `codex_2` | Free | Rank 6: [Brief c: `#93` slice 5 furnishing clocks](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) (0 helpers) | Lead / Item / Gameplay review |

## Independent reviewers for branches waiting for review (while QA Tester is blocked)

| Branch / commit | Author | Independent reviewer(s) who can check it now |
|---|---|---|
| `feat/plain-looks` (`78067842`, U4b) | Gameplay Programmer | **Item Programmer** (if Lead's join into `583fb2b9` was not a full review) |
| `feat/crumb-return` (in work, `#92` `2G-5`) | Gameplay Programmer | **Item Programmer** or **Lead Programmer** |
| `art/audition-bag-icons` (`3b711ef4`, merged) | Artist and Animator | **Art Director** (visual check, Rank 2); **Lead Programmer** (list) |
| `art/warning-tint-rule` (`8a1edfd7`, unmerged) | Art Director | **Artist and Animator** or **Producer** |

## Ranked next jobs for all 8 free roles (2026-12-28, 09:02 — step 2 & 3 only)

Full briefs for ranks 1–4 are in [briefs.md](briefs.md). **Second helper?** marks RAM risk while ~1.1 GB is free.

| Rank | Role | Unblocked job & ending file | Who needs it & when | Second helper? | Time |
|---|---|---|---|---|---|
| **1** | **Item Programmer** (free `08:57`) | `#94` slice 3 Crumb's shop swap (`Shops.cs`, [Brief 1](briefs.md#1-item-programmer-94-slice-3-crumbs-shop-swap)) — *or quick U4b check first if needed* | Moves `#94` toward closing a whole step-2 ticket beside `#92` | **No** (0 helpers) | 25 min |
| **2** | **Art Director** (free `08:56`) | Visual check of merged 14 bag icons (`3b711ef4`) + `art/warning-tint-rule` (`8a1edfd7`); then Field stone in moss repaint (`painted-meadow.md` §2, [Brief 2](briefs.md#2-art-director-review-audition-icons-and-paint-field-stone-in-moss)) | Pass-2 Meadow ground & Artist icon sign-off | **No** for review; **Yes (1 `codex` helper)** to paint | 10 + 25 min |
| **3** | **Artist & Animator** (free `08:56`) | Step-2 UI pictures from `screens-two.md` (`8` door-card icons, umbrella face, `15` paint patches, `4` wall swatches → `art/step-2-ui-icons`, [Brief 3](briefs.md#3-artist-and-animator-step-2-ui-pictures-for-screens-twomd)) | Closes open step-2 UI art for `#90` & `#95` | **No** (0 helpers; scripted) | 25 min |
| **4** | **UI/UX Designer** (free `08:57`) | Sync `docs/sandbox/screens-three.md` & re-render affected Step-3 PNGs with final `words-step-3.md` (`85bef50a`, [Brief 4](briefs.md#4-uiux-designer-sync-step-3-wireframes-with-final-words-step-3md)) | Removes draft text from Step-3 screen pictures before Step-3 UI work | **No** (0 helpers) | 20 min |
| **5** | **Extra / Programmer** | `3f.1` standalone Crumble spreading (`CrumbleSpread.cs`, [Brief b](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one)) | Step 3 round 1; zero shared-file clash | **No** (0 helpers) | 30 min |
| **6** | **Extra / Programmer** | `#93` slice 5 Nobody Home furnishing clocks (`NobodyHome*.cs`, [Brief c](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks)) | Advances `#93` & fixes QA's 2 Cough test notes | **No** (0 helpers) | 30 min |
| **7** | **Game Designer** (free `08:47`) | **Nothing now** — step-3 spec, map review & word review are merged; no step-4 tickets (decision 76) | Optional 2-min ruling: keep or drop birch on `#81` | **No** | — |
| **8** | **Writer Designer** (free `08:46`) | **Nothing now** — step-2/3 words & 18 shell words merged; shares `claudeAgent_2` with Producer | Next: any text gap found in Brief 4 | **No** | — |
| **9** | **Level Designer** (free `12-26 15:01`) | **Nothing now** — `feat/feel-world-2`, step-3 places & map mends merged; step 4 waits on Unity | Running Unity | **No** | — |
| **10** | **Game Director** (free `12-26 15:17`) | **Nothing now** — first-World pacing & sound files 1–7 passed and merged | Running Unity or new audio | **No** | — |
