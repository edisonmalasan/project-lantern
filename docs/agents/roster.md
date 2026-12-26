# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
2. **Unity half first (decision 77):** [unity-side.md](../sandbox/unity-side.md) — U1 merged, U2–U10 & U4b built as rules, `feat/unity-world` (`1eaa4b5b`) joins U1–U8 + U9 & S2, and S1/S3/S4/S5 are in work. The shell stays off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-26, 15:55, read from `t3_thread_list`):** `codex`, `codex_2`, `codex_3` all answer. `antigravity` spent until 2027-01-02; `antigravity_2` until 2026-12-31 03:00; `claudeAgent_2` until 2026-12-27 13:00.
5. **Merged since 15:35 (`71c58a3e`):** `merge/gulp-gate` (`#69` closed, `Messages 53`), `art/crumbs-stall`, `art/hill-ram-repaint`, `art/first-world-sheets-3` (49 sheets, `mask-motion-next.json`, `unity-pictures.md`), `docs/map-and-delivery-redesign`, `#97` closed.

## All roles — one line each (2026-12-26, 15:55, Asia/Manila)

Six slots active right now (5 once the Assistant Producer ends this turn). Accounts and states come directly from `t3_thread_list`.

| Role | Account (model) | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent` (`claude-opus-5-6`) | Working (`running`) | Counts (U2/U3/U4 running; U5–U8, U10, U4b queued), merges, routing | Counts & shell parts |
| **Gameplay Programmer** | `codex_3` (`gpt-6.3-astra`) | Working (`running`) | Shell S1 (`GameSession`/`WorldPost`), then S3 (`WorldView`/`WorldLight`) | Lead on `feat/unity-world`, QA |
| **Item Programmer** | `codex` (`gpt-6.3-astra`) | Working (`running`) | Shell S4 (`feat/world-controls`, `acf0ebfe`), then S5 (`WorldSound`) | Lead on `feat/unity-world`, QA |
| **Art Director** | `antigravity_3` (`gemini-4-neon`) | Working (`running`) | Crowcoat (`Paint Crowcoat (try 1)` finished 15:53), then Ram's red horn, then Dandelion Owlet | `codex` painter helper |
| **Artist and Animator** | `claudeAgent` (`claude-opus-5-6`) | Working (`running` at `15:54`) | Active in thread; next unblocked job once free: [Brief 3: 14 approved audition bag icons](briefs.md#3-artist-and-animator-14-approved-audition-bag-and-quick-bar-icons) | Current turn; Art Director |
| **Assistant Producer** | `antigravity_3` (`gemini-4-neon`) | Ending now (`15:55`) | `docs/state-1555` (`roster`, `STATE`, `tickets`, `numbers`, `briefs`) | Producer |
| **Lead Programmer** | `codex_2` (`gpt-6.3-astra`) | Free (`15:54`) | Finished U9 + S2 (`feat/unity-world` `1eaa4b5b`); ready to join S1/S3/S4/S5 & U4b/U10 | S1/S3/S4/S5 handoffs |
| **QA Tester** | `antigravity_4` (`gemini-4-neon`) | Free (`15:54`) | Just finished at `15:54`; ready for S4 (`feat/world-controls`), S1/S3, or U4b if not just reviewed | Producer routing |
| **UI/UX Designer** | `codex` (`gpt-6.3-astra`) | Free (`15:26`) | **[Rank 1 — Brief 1: Evening-1 shell UI contract for S1 & S4](briefs.md#1-uiux-designer-evening-1-shell-ui-contract-for-s1-and-s4)** | Free slot; Gameplay & Item |
| **Game Designer** | `antigravity_3` (`gemini-4-neon`) | Free (`10:58`) | **[Rank 2 — Brief 2: Rule review of merged `docs/map-and-delivery-redesign`](briefs.md#2-game-designer-rule-review-of-merged-docsmap-and-delivery-redesign)** | Free slot; Producer & UI/UX |
| **Game Director** | `antigravity_6` (`gemini-4-hydrogen`) | Free (`15:17`) | Nothing now — pacing & sound files 1–7 passed and merged | Running Unity or new audio |
| **Sound Composer** | `claudeAgent` (`claude-opus-5-6`) | Free (`15:16`) | Nothing now — all first-evening single clips merged; files 1–7 wait for user's ears | User ([docs/sounds/README.md](../sounds/README.md)) |
| **Level Designer** | `antigravity_7` (`gemini-4-hydrogen`) | Free (`15:01`) | Nothing now — `feat/feel-world-2` & Step-3 places merged; Step 4 waits on Unity (decision 76) | Running Unity |
| **Writer Designer** | `claudeAgent_2` (`claude-opus-5-6`) | Paused (`2026-12-25 22:40`) | [Brief h: remaining step-2 words, 113 `screens-three.md` lines, `map.wait_lamp`, 4 traps](briefs.md#h-writer-designer-remaining-words-113-step-3-lines-and-four-traps) | `claudeAgent_2` resets **2026-12-27, 13:00** |
| **Marketing** | `antigravity_4` (`gemini-4-neon`) | Asleep (`2026-12-25 22:14`) | Nothing now — no unsearched non-plain names since `names-step-2.md` | New non-plain names |
| **Extra worker (3f.1)** | `claudeAgent` (Sonnet) | Free | Rank 4: [Brief b: `3f.1` Orchard spreading](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one) — *after Unity shell unless a slot stays empty* | Unity-shell priority; QA & Lead |
| **Extra worker (Crumb's room)** | `claudeAgent` (Sonnet) | Free | Rank 5: [Brief e: `#92` `2G-5` Crumb return](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return) — *after Unity shell unless a slot stays empty* | Unity-shell priority; QA & Lead |
| **Extra worker (Shop)** | `claudeAgent` (Sonnet) | Free | Rank 6: [Brief d: `#94` slice 3 shop swap](briefs.md#d-extra-worker-shop-94-slice-3-the-swap) — *after Unity shell unless a slot stays empty* | Unity-shell priority; QA & Lead |
| **Extra worker (Nobody Home)** | `claudeAgent` (Sonnet) | Free | Rank 7: [Brief c: `#93` slice 5 furnishing clocks](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks) — *after Unity shell unless a slot stays empty* | Unity-shell priority; QA & Lead |

## Ranked next jobs for free roles (2026-12-26, 15:55 — best first)

Full briefs for ranks 1–3 are in [briefs.md](briefs.md).

| Rank | Role | Unblocked job & ending file | Who needs it & when | Why not busywork | Time |
|---|---|---|---|---|---|
| **1** | **UI/UX Designer** | Evening-1 shell UI contract for S1 & S4 (`docs/sandbox/first-world-shell-ui.md`) | Gameplay (S1) & Item (S4) **now** | `first-world-ui.md` predates `unity-side.md §8`; locks exact StartScreen `SaveWrong`/`JoinRefusal`, `WorldBarView` (`QuickPlace`) and `Refusal` -> `words-step-1.md` keys before S1/S4 guess | 20 min |
| **2** | **Game Designer** | Rule review of merged `docs/map-and-delivery-redesign` (`docs/sandbox/screens-three.md`) | Producer, UI/UX, Writer (before 12-27 13:00) | `b61500a4` merged with no Game Designer or Art Director review; checks fog-of-war, boss secrecy, 5 s hit wait & Postman delivery rules | 15 min |
| **3** | **Artist & Animator** *(currently `running`; queue next)* | Process the 14 Art-Director-approved workshop bag icons (`audition-verdict.md` §1) into `docs/design-system/art/first-world/icons-painted.png` + `first-world.json` | Item (S4 pass 2) & Art Director; unblocked now (Hill Ram motion waits on red horn) | Exact linear-RGB formula & OKLab PASS already done (`ab0d492b`); replaces 14 placeholder quick-bar/bag icons (8 Step-1, 6 Step-2) | 25 min |
| **4** | **Extra worker (3f.1)** | Standalone Crumble spreading rules (`game/Assets/Lantern/Rules/CrumbleSpread.cs`, [Brief b](briefs.md#b-extra-worker-3f1-orchard-spreading-rules-round-one)) | Step 3 round 1 (after Unity shell unless a slot is empty) | Standalone file, zero shared-file conflicts with Unity shell | 30 min |
| **5** | **Extra worker (`#92`)** | Crumb `2G-5` return & boss send-home (`ResidentWays.cs` / `WorldResidents.cs`, [Brief e](briefs.md#e-extra-worker-crumbs-room-92-2g-5-return)) | Closes `#92` (after Unity shell unless a slot is empty) | Completes Crumb's full Resident loop beside today's merged stall art | 25 min |
| **6** | **Extra worker (`#94`)** | Crumb's shop slice 3 swap (`Shops.cs`, [Brief d](briefs.md#d-extra-worker-shop-94-slice-3-the-swap)) | Step 2 shop (after Unity shell unless a slot is empty) | Finishes core shop mechanics + `Bag.Holds` reuse | 25 min |
| **7** | **Extra worker (`#93`)** | Nobody Home slice 5 furnishing clocks (`NobodyHome*.cs`, [Brief c](briefs.md#c-extra-worker-nobody-home-93-slice-5-furnishing-clocks)) | Step 2 boss (after Unity shell unless a slot is empty) | Advances `#93` and fixes QA's two Cough test notes | 30 min |
| **8** | **Level Designer** | **Nothing**, because `feat/feel-world-2` and Step-3 places are merged, and Step 4 waits until Step 3 plays in Unity (decision 76) | — | Avoids premature Step-4 layout rework | — |
| **9** | **Sound Composer** | **Nothing**, because first-evening single clips are merged for S5, and files 1–7 wait for the user's ears (`docs/sounds/README.md`) | — | Avoids uncalibrated audio before listening verdict | — |
| **10** | **Game Director** | **Nothing**, because first-World pacing (`first-world-pacing.md`) and sound files 1–7 are passed and merged | — | Next real judgement needs a running Unity build or new sounds | — |
