# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 21:37)

| Role | On | Then |
|---|---|---|
| Producer | Merging, routing, watching counts (`count/bat` `51787948864`, `check/walls-3-faces` `51787952430`, `check/kind-shade-all` `51782158965`). Merged: `old-branches.md` & roster (`ea8450bb`), `STATE.md` corrected for unmerged `feat/ice` (`6b799d40`) | Bring back to ≤ 6 active roles; wake Sound Composer and Artist at 23:00; delete old branches only after user says yes |
| Lead Programmer (`codex_2`) | Bringing over missing `feat/ice` (`#81` slice 2), reading Pantomime Camel, Snow Roller (`#91`) | Rest of `#91`, S3 & S4 of sound plan |
| Item Programmer (`codex_2`) | QA's six findings on *Under Glass* (`#80`), rooms count (`#90`) | Finish `#80` and `#88` |
| Gameplay Programmer (`codex_2`) | Back on Pantomime Camel (`feat/pantomime-camel`, `#87`) | Four-Hump and rest of `#87` |
| Level Designer (`codex_2`) | [Brief 8](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after), `ticket-crumb.md` (2G) first | Crooked house before/after, Night of Lost Things, `ticket-lands-places.md` notes |
| QA Tester | Reviewing `merge/whitewood`, Icicle (`feat/icicle`), Snow Roller | Next finished branches |
| Writer Designer | Writing `ticket-shop.md` (2H, Crumb's shop) | Hand off `ticket-shop.md` for review |
| Marketing | Running again: `docs/research/names-step-2.md` on `docs/names-search` (*Midair Pause* and the seven weapons of `#91`) | Sleeps until next batch of names |

*(Ten roles are briefly active as accounts came back; Assistant Producer is ending its turn now to free a slot toward the 6-role cap.)*

**Counts**
- **Running:** `count/bat` (`51787948864`), `check/walls-3-faces` (`51787952430`), `check/kind-shade-all` (`51782158965`).
- **Done:** Nobody's Tracks **57 of 57**, back walls 2 and 3 **57 of 57**, Frost Gulp **79 of 80** with the last one now tested on `merge/whitewood`.

**Paused until 23:00 (5-hour limit; Producer wakes them):**
- **Sound Composer:** a new file 5 (`docs/sounds/5-mobs.wav`).
- **Artist and Animator:** reviewing the masks of `docs/screens-step-2` (`c1e2abf9`).

**Waiting (not started while over the 6-role cap / awaiting user trial verdict):**
- **Game Designer**, **Art Director**, **Designer** (wait for user's verdict on `art/meadow-style-trial` `873ee2f1` and a free slot).

**Visual art hold (decision 74):** **[style.md](../design-system/style.md)** is merged (`518598c9`). The Designer's Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) has the **Art Director's PASS** (`cb08c442`) and waits for the user's verdict. **No other painting, repaint or old-style assembly starts before the user judges the trial.**

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet, the briefs and [old-branches.md](old-branches.md); reads finished counts | – | Producer |
| 2 | Lead Programmer | **Working now (`codex_2`):** missing `feat/ice`, reads Pantomime Camel, Snow Roller (`#91`) | – | QA |
| 3 | Item Programmer | **Working now (`codex_2`):** QA's six findings on *Under Glass* (`#80`), rooms count (`#90`) | – | QA |
| 4 | Gameplay Programmer | **Working now (`codex_2`):** Pantomime Camel (`feat/pantomime-camel`, `#87`); Sand Gulp & Loose End merged (`5f32ba76`), Nobody's Tracks counted (57 of 57), Kind Shade counting (`51782158965`) | – | Lead Programmer (Camel), QA |
| 5 | Level Designer | **Working now (`codex_2`):** [brief 8](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after), **`ticket-crumb.md` (2G) first**, then crooked house before/after, Night of Lost Things and `ticket-lands-places.md` notes | – | Game Designer / Producer |
| 6 | QA Tester | **Working now:** reviewing `merge/whitewood`, Icicle (`feat/icicle`), Snow Roller | – | – |
| 7 | Writer Designer | **Working now:** `ticket-shop.md` (2H, Crumb's shop) | – | Game Designer / Producer |
| 8 | Marketing | **Working now:** `docs/research/names-step-2.md` on `docs/names-search` (*Midair Pause* and the seven weapons of `#91`) | – | – |
| 9 | Sound Composer | **Paused until 23:00:** a new file 5 (`docs/sounds/5-mobs.wav`, after Game Director review of `d9bff4cb`). Files 1–4 + updated plan tables (`e9a5a6ba`, `af7b56de`) wait for user's ears | 23:00 limit (Producer wakes) | Game Director (measurable), user (by ear) |
| 10 | Artist and Animator | **Paused until 23:00:** review the masks of `docs/screens-step-2` (`c1e2abf9`, unaffected by decision 74). Masks' parts (`art/masks-parts`), HUD and painting work stay **held** until user verdict on `art/meadow-style-trial` (`873ee2f1`) | 23:00 limit (screens); user trial verdict (art) | Art Director (pictures), Lead Programmer (parts) |
| 11 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits for the Artist's mask review at 23:00 | Artist (23:00 review) | Artist |
| 12 | Game Director | Reviewed `sound/steps-1-2` (`d9bff4cb`); sleeps until the Sound Composer's new file 5 | Sound Composer (new file 5) | – |
| 13 | Game Designer | `ticket-land-weapons.md` (`#91`) merged (`f693df8f`). Sleeps until a free slot | 6-role cap | – |
| 14 | Art Director | PASSED `art/meadow-style-trial` (`873ee2f1`, `cb08c442`). Sleeps until user trial verdict | User trial verdict | – |
| 15 | Designer | `art/meadow-style-trial` (`873ee2f1`) PASSED by Art Director. Sleeps until user trial verdict | User trial verdict | Art Director (PASS) |

Lead Programmer, Item Programmer, Gameplay Programmer and Level Designer now run on `codex_2`, and Marketing is running again; Sound Composer and Artist wake at 23:00.
