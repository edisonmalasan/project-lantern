# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`). Memory is tight today: avoid roles that spawn a second helper unless slots and memory allow.
   **Finished work is reported to the Producer only.** The Producer starts the reviewers and tells the Assistant Producer. A message to a resting role starts it, so three requests at once broke the limit on 2026-12-28 (8 roles, 0.74 GB free). Answering a role that is already at work is fine.
2. **Unity half assembled (decision 77):** `feat/unity-world` (`bde28584`) joins U1–U10, U4b, U2 fix `e0354af0`, U5 fix `371f1fe7`, S1–S5, `feat/shell-fixes` (`a80b831a`), `feat/world-cues` (`77c198f3`), the 3 `WorldCue` sounds (`7b4b0e99`) and `next-playtest` through `19b8a2c1`. Keep the shell off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Accounts (2026-12-28, 09:36, read from `t3_thread_list`):** Producer & Writer share `claudeAgent_2`; `claudeAgent` (Sound Composer) out until `2026-12-30, 03:00`; `codex` (Item Programmer, UI/UX Designer, painter) out of credits since 09:32 (user decides, `goal.md` rule 7); `antigravity_4` (QA Tester, Marketing) switched off for this project (user decides); `codex_2` and `codex_3` answer; `antigravity` until `2027-01-02`; `antigravity_2` until `2026-12-31, 03:00`.
5. **Merged since 09:02 (`29003345`):** U7 `feat/light-picture` (`#43`, count clean), `art/step-2-ui-icons` (`8b5a7f59`, `#90`/`#95`, 34+20 sheets), `docs/words-shelf` (`925b946f`), `docs/state-1228-2` (`8da440ba`), and Producer's report-to-Producer-only rule (`595a8442`).

## All roles — one line each (2026-12-28, 09:36, Asia/Manila)

Five slots active right now (4 once the Assistant Producer ends this turn). States and accounts come directly from `t3_thread_list`.

| Role | Account (model) | State (since) | Working on / next real unblocked work | Waits for / reviewed by |
|---|---|---|---|---|
| **Producer** | `claudeAgent_2` (`claude-opus-5-6`) | Working (`waiting`) | Counts (`world-hand` `52203115470`, `plain-looks` `52201764323` queued; next `world-bar`, `friend-digs`, `world-cues`, `shell-fixes`, `shop`, `crumb-return`), merges, routing | Counts & `rules` `52203234651` |
| **Lead Programmer** | `codex_2` (`gpt-6.3-astra`) | Working (`running`) | Taken over `#94` slice 4 on `feat/shop-take-back` (`93f0029a`, fixing `52203447140`) | Gameplay Programmer review & count |
| **Artist and Animator** | `codex_2` (`gpt-6.3-astra`) | Working (`running`) | Taken over `docs/screens-three-final-words` (`a6f3f622`) | Game Designer / Writer / Producer review |
| **Level Designer** | `antigravity_7` (`gemini-4-hydrogen`) | Working (`running`) | Rewriting `first-unity-playtest.md` on `docs/first-evening-plan` | Producer / Game Director review |
| **Assistant Producer** | `antigravity_3` (`gemini-4-neon`) | Ending now (`09:36`) | `docs/state-1228-3` (status pages, `codex` stop, takeover plan, doc contradiction audit) | Producer |
| **Gameplay Programmer** | `codex_3` (`gpt-6.3-astra`) | Free (`09:37`) | **[Rank 1 — Brief 1: `#93` slice 5, Nobody Home furnishing clocks](briefs.md#1-gameplay-programmer-93-slice-5-nobody-home-furnishing-clocks)** (0 helpers; finished `feat/crumb-return` `eb22d47d`) | Free slot; Lead review |
| **Art Director** | `antigravity_3` (`gemini-4-neon`) | Free (`09:32`) | **[Rank 2 — Brief 2: visual check of merged 14 bag + 36 step-2 UI icons & `warning-tint-rule`](briefs.md#2-art-director-visual-review-of-merged-bag-and-step-2-ui-icons)** (0 helpers; painting paused) | Free slot; Producer |
| **Game Designer** | `antigravity_3` (`gemini-4-neon`) | Free (`08:47`) | **[Rank 3 — Brief 3: reconcile outdated Biome & Hem design pages + `#81` birch ruling](briefs.md#3-game-designer-reconcile-outdated-biome-and-hem-design-pages)** (0 helpers) | Free slot; Producer |
| **Game Director** | `antigravity_6` (`gemini-4-hydrogen`) | Free (`12-26 15:17`) | **[Rank 4 — Brief 4: reconcile `playtest.md`, `playtest-sheet.md`, `first-world-pacing.md` & `sounds/first-world.md`](briefs.md#4-game-director-reconcile-playtest-pacing-and-sound-status-pages)** (0 helpers) | Free slot; Producer |
| **Writer Designer** | `claudeAgent_2` (`claude-opus-5-6`) | Free (`09:33`) | Rank 5: retire `Lamp Streets`/`Sunk Streets` in `words-step-1.md` & mark `words-and-story.md` (0 helpers; shares `claudeAgent_2` with Producer) | Producer `claudeAgent_2` budget |
| **Item Programmer** | `codex` (`gpt-6.3-astra`) | Stopped (`09:32`) | `codex` out of credits since 09:32 — user decides refill or another account (`goal.md`, rule 7) | User decision |
| **UI/UX Designer** | `codex` (`gpt-6.3-astra`) | Stopped (`09:33`) | `codex` out of credits since 09:32 — user decides refill or another account (`goal.md`, rule 7) | User decision |
| **QA Tester** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-26 16:17`) | Account switched off for this project — user must restore or choose another (`goal.md`, rule 7) | User decision |
| **Marketing** | `antigravity_4` (`gemini-4-neon`) | Blocked (`12-25 22:14`) | [Brief m: search *Pin organ*, *Hour weight*, *Popper mine*](briefs.md#m-marketing-search-three-new-step-3-trap-names-blocked-by-account) (0 helpers; blocked by account) | User decision |
| **Sound Composer** | `claudeAgent` (`claude-opus-5-6`) | Paused (`12-26 15:16`) | Nothing now — first-evening clips merged; `claudeAgent` out until `2026-12-30, 03:00` | User's ears ([docs/sounds/README.md](../sounds/README.md)) |
| **Extra worker (3f.1)** | `codex_2` / `codex_3` | Free | [Brief b: `3f.1` Orchard spreading](briefs.md#b-extra--gameplay-programmer-next-3f1-orchard-spreading-rules-round-one) (0 helpers) | Lead / Gameplay review |

## Independent reviewers for branches waiting for review (while QA Tester & Item Programmer are out)

| Branch / commit | Author | Independent reviewer(s) who can check it now |
|---|---|---|
| `feat/shop-take-back` (`93f0029a`, `#94` slice 4, in work) | Lead Programmer | **Gameplay Programmer** (`codex_3`) |
| `docs/screens-three-final-words` (`a6f3f622`, in work) | Artist and Animator | **Game Designer** (`antigravity_3`) or **Writer Designer** (`claudeAgent_2`) |
| `docs/first-evening-plan` (in work) | Level Designer | **Game Director** (`antigravity_6`) or **Producer** |
| `art/audition-bag-icons` (`3b711ef4`) & `art/step-2-ui-icons` (`8b5a7f59`, merged) | Artist and Animator | **Art Director** (`antigravity_3`, Brief 2) |
| `art/warning-tint-rule` (`8a1edfd7`, unmerged) | Art Director | **Artist and Animator** (`codex_2`) or **Producer** |

## Item Programmer & UI/UX Designer jobs while `codex` is out: take over vs wait

| Owner | Job | Take over now (by whom) or wait? | Why |
|---|---|---|---|
| **Item** | `#94` slice 4 (`feat/shop-take-back`) | **Taken over — Lead Programmer** (`codex_2`, in work) | Same `Shops.cs` file; finishes take-back/60 s close |
| **Item** | `#93` slice 5 (`feat/nobody-furnish`, clocks + 2 QA notes) | **Take over — Gameplay Programmer** (`codex_3`, Brief 1) | Pure C# rules, 0 helpers, zero clash with `Shops.cs` |
| **Item** | `#94` slice 5 (live Crumb shop seam, **closes `#94`**) | **Wait for Lead's slice 4**, then **Gameplay or Lead** | Avoids `Shops.cs` conflict; closes whole ticket `#94` |
| **Item** | `3f.1` Orchard spread (`feat/orchard-spread`), `#91` 3 weapons, `#95` slice 3 | **Take over later — Gameplay or Lead** (Brief b) | Pure C# rules, 0 helpers; watch wire-version queue `54→55→56` |
| **Item** | `#44`/`#45` Bag screen & Unity views | **Wait** | Needs running Unity (`D1–D2`) |
| **UI/UX** | `docs/screens-three-final-words` (sync copy + PNGs) | **Taken over — Artist** (`codex_2`, in work) | Scripted SVG/PNG re-render, 0 helpers |
| **UI/UX** | New screen layouts (`2I`/`2J`, Bag `#45` UX) & live 720p focus checks | **Wait for UI/UX Designer** (or running Unity) | Needs dedicated UX layout judgment or live Unity build |
| **Painter** | Field stone in moss, Forge 3, Lucky Gulp & bees | **Wait for `codex` refill / account switch** | Painter helper runs on `codex`; Art Director still runs 0-helper reviews |

## Ranked next jobs for all 5 free roles (2026-12-28, 09:36 — step 2 & 3 only)

Full briefs for ranks 1–4 are in [briefs.md](briefs.md). Every ranked job uses **0 extra helpers**.

| Rank | Role | Unblocked job & ending file | Who needs it & when | Second helper? | Time |
|---|---|---|---|---|---|
| **1** | **Gameplay Programmer** (free `09:37`) | `#93` slice 5 Nobody Home furnishing clocks (`NobodyHome*.cs`, [Brief 1](briefs.md#1-gameplay-programmer-93-slice-5-nobody-home-furnishing-clocks)) — *and independent review of Lead's `feat/shop-take-back` when green* | Advances `#93` & clears QA's 2 Cough notes; zero clash with `Shops.cs` | **No** (0 helpers) | 30 min |
| **2** | **Art Director** (free `09:32`) | Visual check of merged 14 bag icons (`3b711ef4`) + 36 step-2 UI icons (`8b5a7f59`) & `art/warning-tint-rule` (`8a1edfd7`) ([Brief 2](briefs.md#2-art-director-visual-review-of-merged-bag-and-step-2-ui-icons)) | Closes Artist's two merged UI sheets; painting waits for `codex` | **No** (0 helpers) | 15 min |
| **3** | **Game Designer** (free `08:47`) | Reconcile outdated Biome & Hem design pages (`living-world.md`, `crafting-and-home.md`, `gear-and-growing.md`, `roadmap.md`, `seeds.md`, `world.md`) + settle `#81` birch ([Brief 3](briefs.md#3-game-designer-reconcile-outdated-biome-and-hem-design-pages)) | Stops programmers & writers reading retired Biomes / step-4 Hem rules | **No** (0 helpers) | 25 min |
| **4** | **Game Director** (free `12-26 15:17`) | Reconcile `playtest.md`, `playtest-sheet.md`, `first-world-pacing.md` & `sounds/first-world.md` with Decision 31, `feat/feel-world-2` & `bde28584` ([Brief 4](briefs.md#4-game-director-reconcile-playtest-pacing-and-sound-status-pages)) | Brings playtest, pacing & sound status in line with the built evening-1 World | **No** (0 helpers) | 20 min |
| **5** | **Writer Designer** (free `09:33`) | Retire `Lamp Streets` / `Sunk Streets` in `words-step-1.md:76,487–488` & mark `words-and-story.md:140–149,169,284,304` (only when `claudeAgent_2` budget allows) | Removes retired names from step-1 place keys & story glossary | **No** (0 helpers) | 10 min |

## Pages contradicting what is built or decided (audited 09:36; not mended here)

- **Game Designer:**
  - `docs/sandbox/living-world.md:35–42, 50, 68–76, 163–164, 192–193, 206, 208` — live Biome & weather tables still use retired **`Lamp Streets`, `Sunk Streets`, `Frost Yard`, `Salt Flats`, `Wild Glasshouse`** instead of `Long Meadow` / `Sunk City` / `Whitewood` / `Dunes`.
  - `docs/sandbox/crafting-and-home.md:210, 305, 788–813, 881, 903` — says **Hem** arrives after first Lost Property (step 4a) with dyes from step 4, contradicting Decision 75 (`step-3.md` Q2: step 3 after Night of Lost Things for moth thread, no dyes yet); also names retired `Frost Yard`, `Salt Flats`, `Wild Glasshouse`, `Sunk Streets`.
  - `docs/sandbox/gear-and-growing.md:207–208, 214–215, 218`, `docs/sandbox/seeds.md:100, 213, 247, 307`, `docs/sandbox/world.md:98–99, 111, 284, 311, 316, 388`, `docs/sandbox/roadmap.md:137, 154` — still list retired pre-variety Biome names as live layouts/lamps/`#46`.
  - `docs/sandbox/unity-side.md:3–5, 18, 118–122` — still reads *"A plan, nothing built"*, *"no Runtime script uses `WorldHost`"*, *"Sounds come in last"*, and 3 *"Open questions"* already settled in Decision 77 and built on `feat/unity-world` (`bde28584`) *(joint with Lead)*.
- **Game Director:**
  - `docs/playtest.md:3, 36, 59–66` & `docs/playtest-sheet.md:5, 57` — still gate on **"three pairs of friends"** with *"plain shapes"* for Step 0 (`#8`/`#12`), contradicting Decision 31 & `goal.md` (*"QA tests, not friends; user plays the finished game"*) and `first-unity-playtest.md`.
  - `docs/sounds/first-world.md:64–79` — still lists `lamp-touched`, `loose-trickle`, `loose-lands`, U10 friend blows, `HostRefused` & `ThreadEvent` as missing/unmerged and digging sounds as *"not in"* the first slice, contradicting `feat/friend-digs` (`952de02e`), `feat/world-cues` (`77c198f3`), `feat/unity-world` (`bde28584`) & merged `feat/feel-world`.
  - `docs/sandbox/first-world-pacing.md:14, 17, 25–26` — minute-by-minute table & dead-air list still describe the **pre-change** World (flat return walk with *"zero hooks east of 88"*, dark dead-end Cellar 10, no minute-1 friend pull), contradicting the 4 applied changes merged in `feat/feel-world-2` (lines 52–61).
  - `docs/design.md:13, 17, 63, 146, 152` *(leave untouched unless Producer asks)* — still opens with the pre-variety *"drowned clockwork city"* / *"living lamp"* / *"wake on a roof"* and lists `Long Patience` & the old 4 bosses.
- **Writer Designer:**
  - `docs/sandbox/words-step-1.md:76, 487–488` — `place.lamp_streets` still shows retired **`"Lamp Streets"`**, and `item.siltweed` / `place.sunk_streets` still show **`"Sunk Streets"`**.
  - `docs/sandbox/words-and-story.md:140–149, 169, 284, 304` — still lists retired pre-variety Biome names as the live glossary without a superseded banner, and describes Hem under dyes without Decision 75's step-3 note.
