# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 20:55)

| Role | On | Then |
|---|---|---|
| Producer | Merging, routing, watching counts (`count/bat` `51787948864`, `check/walls-3-faces` `51787952430`, `check/kind-shade-all` `51782158965`), reviewing [old-branches.md](old-branches.md). Merged: Sand Gulp, Loose End and melting ice (`5f32ba76`, `Messages.Version` 34) | Wake the five 23:00 roles; merge Whitewood, Tracks, Back Walls/Faces and Kind Shade as counts finish |
| QA Tester | Reviewing `merge/whitewood`, Icicle (`feat/icicle`), Snow Roller | Next finished branches from the 23:00 wave |
| Writer Designer | Writing `ticket-shop.md` (2H, Crumb's shop) | Hand off `ticket-shop.md` for review |
| Marketing | Searching new names (*Midair Pause* and any open step 2 names) | Sleeps until next batch of names |

**Counts**
- **Running:** `count/bat` (`51787948864`), `check/walls-3-faces` (`51787952430`), `check/kind-shade-all` (`51782158965`).
- **Done:** Nobody's Tracks **57 of 57**, back walls 2 and 3 **57 of 57**, Frost Gulp **79 of 80** with the last one now tested on `merge/whitewood`.

**Paused until 23:00 (5-hour limit; Producer wakes them):**
- **Lead Programmer:** reads the Pantomime Camel, then the Snow Roller (`#91`).
- **Item Programmer:** Pantomime Camel (`feat/pantomime-camel`, taken over from `check/camel-first` `5c22798f`), QA's six findings on *Under Glass* (`#80`), and the rooms count (`#90`).
- **Sound Composer:** a new file 5 (`docs/sounds/5-mobs.wav`).
- **Level Designer:** [brief 8](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after), starting with `ticket-crumb.md` (2G) first.
- **Artist and Animator:** reviewing the masks of `docs/screens-step-2` (`c1e2abf9`).

**Account empty since 20:05 (credits; user decides whether to refill or move):**
- **Gameplay Programmer**, **Game Designer**, **Art Director**, **Designer.** Nothing is lost (all pushed).

**Visual art hold (decision 74):** **[style.md](../design-system/style.md)** is merged (`518598c9`). The Designer's Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) has the **Art Director's PASS** (`cb08c442`) and waits for the user's verdict. **No other painting, repaint or old-style assembly starts before the user judges the trial.**

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet, the briefs and [old-branches.md](old-branches.md); reads finished counts | – | Producer |
| 2 | QA Tester | **Working now:** reviewing `merge/whitewood`, Icicle (`feat/icicle`), Snow Roller | – | – |
| 3 | Writer Designer | **Working now:** `ticket-shop.md` (2H, Crumb's shop) | – | Game Designer / Producer |
| 4 | Marketing | **Working now:** checking names (*Midair Pause* and open step 2 names) | – | – |
| 5 | Lead Programmer | **Paused until 23:00:** reads the Pantomime Camel, then the Snow Roller (`#91`) | 23:00 limit (Producer wakes) | QA |
| 6 | Item Programmer | **Paused until 23:00:** Pantomime Camel (`feat/pantomime-camel`), QA's six findings on *Under Glass* (`#80`), and the rooms count (`#90`) | 23:00 limit (Producer wakes) | Lead Programmer (Camel), QA |
| 7 | Sound Composer | **Paused until 23:00:** a new file 5 (`docs/sounds/5-mobs.wav`, after Game Director review of `d9bff4cb`). Files 1–4 + updated plan tables (`e9a5a6ba`, `af7b56de`) wait for user's ears | 23:00 limit (Producer wakes) | Game Director (measurable), user (by ear) |
| 8 | Level Designer | **Paused until 23:00:** [brief 8](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after), **`ticket-crumb.md` (2G) first**, then crooked house before/after, Night of Lost Things and `ticket-lands-places.md` notes | 23:00 limit (Producer wakes) | Game Designer / Producer |
| 9 | Artist and Animator | **Paused until 23:00:** review the masks of `docs/screens-step-2` (`c1e2abf9`, unaffected by decision 74). Masks' parts (`art/masks-parts`), HUD and painting work stay **held** until user verdict on `art/meadow-style-trial` (`873ee2f1`) | 23:00 limit (screens); user trial verdict (art) | Art Director (pictures), Lead Programmer (parts) |
| 10 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits for the Artist's mask review at 23:00 | Artist (23:00 review) | Artist |
| 11 | Game Director | Reviewed `sound/steps-1-2` (`d9bff4cb`); sleeps until the Sound Composer's new file 5 | Sound Composer (new file 5) | – |
| 12 | Gameplay Programmer | **Account empty (since 20:05):** Sand Gulp and Loose End merged (`5f32ba76`, `v34`); Nobody's Tracks counted (57 of 57); Kind Shade counting (`51782158965`); Pantomime Camel handed to Item Programmer | Account credits (user) | QA |
| 13 | Game Designer | **Account empty (since 20:05):** `ticket-land-weapons.md` (`#91`) merged (`f693df8f`). Sleeps until credits return | Account credits (user) | – |
| 14 | Art Director | **Account empty (since 20:05):** PASSED `art/meadow-style-trial` (`873ee2f1`, `cb08c442`). Sleeps until credits return and user trial verdict | Account credits (user), user trial verdict | – |
| 15 | Designer | **Account empty (since 20:05):** `art/meadow-style-trial` (`873ee2f1`) PASSED by Art Director. Sleeps until credits return and user trial verdict | Account credits (user), user trial verdict | Art Director (PASS) |

Only QA, Writer Designer, Marketing and the Producer are running right now; the Producer wakes the five 5-hour-limit roles at 23:00, and the four empty-account roles wait for the user.
