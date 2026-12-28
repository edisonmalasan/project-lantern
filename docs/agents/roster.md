# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [Team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is; [tickets.md](tickets.md) audits open issues. Done work is left out; the past is in git.

## Standing rules

1. **At most six roles active at once** (Producer and GitHub waits counted); nobody new starts below **1 GB free memory** (`head -2 /proc/meminfo`).
   **Finished work is reported to the Producer only.** The Producer starts reviewers and tells the Assistant Producer. A message to a resting role starts it, so never message resting roles directly.
2. **Unity half assembled (decision 77):** all rules-only Unity-half pieces (`U1`–`U8`, `U4b`, `U10`, `S5`) are merged on `next-playtest` (`503415a4`). `feat/unity-world` (`3aed95f6`, `Messages 55`) holds the uncompiled shell + 36 planted shell mistakes; keep it off `next-playtest` until Unity compiles it.
3. **No Unity, no `dotnet` on this PC** (tests on GitHub with `-f only`); **never `git fetch --depth`**; **no subagents**; docs/pictures carry `[skip ci]`.
4. **Merged since 12:00 (`503415a4`):** `feat/crumb-return` (`#92` closed, `Messages 56`), `feat/shop-take-back` (`#94` slices 3–4), `art/plain-door-and-oak`, `art/bag-icons-flat`, `docs/art-side-lands` (brief 2a), `docs/names-step-3` (brief m, all 3 trap names stay).

## All roles — one line each (2026-12-28, 13:20, Asia/Manila)

Lead, Item, Artist and UI/UX resumed at `13:20` (note: keep active slots within the 6-role cap). Two roles are free; four roles are paused.

| Role | State | Working on / next ready step 1–3 job | Waits for / reviewed by |
|---|---|---|---|
| **Producer** | Working | Counts (`orchard-spread` `52226100821`, `nobody-furnish` `52225564239`, `feel-world-3` `52227862584`), merges, routing | Counts finishing |
| **Gameplay Programmer** | Working | `#94` slice 5 `feat/shop-live-crumb` (`3fa0e981`, closes `#94`) — next: [Brief 1b (`#93` slice 6)](briefs.md#1b-gameplay-or-item-programmer-93-slice-6-nobody-home-fetch-and-sit) | Review & count |
| **Level Designer** | Working | `feat/slope-grass` (`0ca7c51f`, green `52227484788`), then `#81` `feat/cactus-pricks` (`38e2eb37`, closes `#81`) | Review & count |
| **Art Director** | Working | [Brief 2b (`docs/art-bosses-traps`)](briefs.md#2b-art-director-in-work-step-2-bosses-and-step-3-traps-art-brief) (`docs/art-side-lands` merged) | Producer |
| **Lead Programmer** | Working (`13:20`) | Resumed — next: review `slope-grass`/`shop-live-crumb`/`cactus-pricks`, sync `feat/unity-world` (`3aed95f6` -> `503415a4`), then `3C.3` Spring plate or `#75` slice 3 | Producer |
| **Item Programmer** | Working (`13:20`) | Resumed — next: `#91` remaining 5 land weapons (Conker first; then Thigh Bone, Camel Spit, Cold Nose, Long Sting), `2J` Peg (`ticket-peg.md`), or [Brief 1b (`#93` slice 6)](briefs.md#1b-gameplay-or-item-programmer-93-slice-6-nobody-home-fetch-and-sit) | Lead / Producer review |
| **Artist and Animator** | Working (`13:20`) | Resumed — next: scripted flat-ink icons for `#95` paint tools & `#91`/`#74` weapons (matching `7bdb8ce9`), then `3C.3–6` traps after Brief 2b | Art Director |
| **UI/UX Designer** | Working (`13:20`) | Resumed — next: [Brief U1: finish `wip/screens-three-final-words` (`b83a0569`)](briefs.md#u1-uiux-designer-finish-wipscreens-three-final-words) | Producer |
| **Assistant Producer** | Ending now (`13:20`) | `docs/state-1228-5` (status pages, `step-2`/`step-3` gap audit) | Producer |
| **Game Designer** | Free (`11:58`) | **[Brief 2R: write missing `2R` Night of Lost Things rules ticket spec](briefs.md#2r-game-designer-ticket-spec-for-2r-the-night-of-lost-things)** (unblocks `2S`, `3T`, `3M`, `3E`) | Producer |
| **Writer Designer** | Free (`12:52`) | Finished `docs/names-step-3` (`7be5a42e`) — **nothing unblocked for steps 1–3 now** | New text from `2R` spec if any |
| **Sound Composer** | Paused (until `2026-12-30, 03:00`) | Next on return: [Brief 3a (Step-3 trap/Forge clips)](briefs.md#3a-sound-composer-next-1-2026-12-30-cut-step-3-trap-and-forge-3-clips), then [Brief 3b (Step-2 home/shop/boss sounds)](briefs.md#3b-sound-composer-next-2-2026-12-30-step-2-home-shop-and-boss-sounds) | Return on `2026-12-30`; user's ears |
| **Game Director** | Paused (~5 days from `2026-12-28`) | Paused | Resume |
| **QA Tester** | Paused | Paused | Resume |
| **Marketing** | Paused | Paused (`docs/names-step-3` already finished by Writer) | Resume |

*Unfinished work kept safe:* `wip/screens-three-final-words` (`b83a0569`).

## Step 1–3 gap audit (`step-2.md` & `step-3.md` vs open GitHub issues, 13:20)

- **Step 2 rows missing a GitHub issue & rules:** **`2R` The Night of Lost Things** has no ticket spec (`ticket-night-of-lost-things.md`), no GitHub issue and no rules in `Rules/*.cs`, yet blocks `2S` (`The Other Boot`), `3T` (Hem), `3M` (Dot's `Lost and found`), and `3E` (Event bar). **`2I` Ask Crumb**, **`2J` Peg** (blocks `#95` slice 4), and **`2S` The Other Boot** have merged specs/words but no GitHub issues or rules yet. (`2O` Porch Light and `2P` Button Mice are already in `Rules/*.cs`.)
- **Step 3 rows (`3a`–`3r`, `3A`–`3T`, `3X`):** zero GitHub issues opened yet; `3C.1–2`, `3F.1`/`3F.3`, `3S.1`+`3S.2` slice 1 are merged and `3f.1` (`feat/orchard-spread`) is in count. Independent unblocked Round-1 slices ready now: `3C.3–6` (four remaining traps), `3H.1` (three Accessory places), `3D.1` (Moon dial & weather), `3S.2` slice 2.

## Next real unblocked job for each role that can work today (steps 1–3 only)

| Role | Next real unblocked job (0 helpers each unless noted) | Why / what it unblocks |
|---|---|---|
| **Game Designer** *(free)* | **[Brief 2R: write `docs/sandbox/ticket-night-of-lost-things.md`](briefs.md#2r-game-designer-ticket-spec-for-2r-the-night-of-lost-things)** | Only missing Step-2 rules spec; unblocks `2S`, `3T`, `3M`, `3E` |
| **Gameplay Programmer** *(working `#94` s5)* | **[Brief 1b: `#93` slice 6 Fetch & Sit](briefs.md#1b-gameplay-or-item-programmer-93-slice-6-nobody-home-fetch-and-sit)** (`Messages 58`, after `nobody-furnish` merges) — or `#95` slice 3 / `#96` slice 3 | Advances `#93` or `#95`/`#96` toward closing Step-2 tickets |
| **Item Programmer** *(resumed)* | **`#91` remaining 5 land weapons (Conker first; then Thigh Bone, Camel Spit, Cold Nose, Long Sting)** or **`2J` Peg (`ticket-peg.md`)** (or Brief 1b once `nobody-furnish` merges) | Unblocked pure C# rules; `2J` Peg also unblocks `#95` slice 4 |
| **Lead Programmer** *(resumed)* | **Review `slope-grass` (`0ca7c51f`), `shop-live-crumb` & `cactus-pricks`, sync `feat/unity-world` (`3aed95f6` -> `503415a4`)**; then `3C.3` Spring plate or `#75` slice 3 | Clears ready merges & keeps Unity shell current on `Messages 56` |
| **UI/UX Designer** *(resumed)* | **[Brief U1: finish `wip/screens-three-final-words` (`b83a0569`)](briefs.md#u1-uiux-designer-finish-wipscreens-three-final-words)**; then **nothing** until Unity | Finishes Step-3 screen wording sync & PNGs |
| **Artist and Animator** *(resumed)* | **Scripted flat-ink bag icons** for `#95` paint tools (4), `#91` remaining weapons (5) & `#74` Gulp weapons (4) (matching `7bdb8ce9`); then `3C.3–6` traps after Brief 2b | Closes remaining Step-2 UI/item icons without raster painting |
| **Level Designer** *(working `#81`)* | **Nothing** for Level Design in steps 1–3 after `feat/cactus-pricks` (closes `#81`) | All Step 1–3 places, `places.toml` & playtest guide are merged |
| **Art Director** *(working Brief 2b)* | **Nothing** after Brief 2b (optional small Step-2 brief for `#96` Lost Postman & `#91` weapons; painter's Meadow/Whitewood/Dunes/Bosses queue is already deep) | Avoids over-speccing ahead of art production |
| **Writer Designer** *(free)* | **Nothing** for steps 1–3 (`words-step-1/2/3`, `words-agree`, `names-step-3` all merged) | Next only if `2R` ticket spec adds new player lines |
