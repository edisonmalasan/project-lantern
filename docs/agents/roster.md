# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 20:00)

| Role | On | Then |
|---|---|---|
| Producer | Merging, routing, waiting on queued counts (`check/loose-end-all` `51772137995` running, `count/frost` `51775102082`, `feat/back-walls-2` `51777410660`, `check/tracks-all` `51777421995`). Waiting on user's verdict on the Silksong trial (`art/meadow-style-trial`, `873ee2f1`) and on the five listening files (`sound/steps-1-2`, `d9bff4cb`). Merged: `ticket-land-weapons.md` (`f693df8f`, `#91` open), `docs/queue-1` (`c94a4765`) | Start `check/kind-shade-all` (`7cce83be`, 74 breaks) once `51781237408` is green; route Game Director to review `sound/steps-1-2` (`d9bff4cb`) when a slot & memory > 1 GB open |
| Lead Programmer | [#91](https://github.com/edisonmalasan/project-lantern/issues/91) (2j): fixed QA's 1 missed break on `feat/thread-moves` (rules running `51781420066`) and started `feat/icicle` (rules running `51781447744`). `#85` Frost Gulp (`count/frost` `51775102082` queued) and Umbrella Bat green | Finish `#91` slices, then S3 & S4 of sound plan |
| Item Programmer | [#80](https://github.com/edisonmalasan/project-lantern/issues/80) *Bell Pull* (`feat/bell-pull`, rules running `51781204547`). [#90](https://github.com/edisonmalasan/project-lantern/issues/90) rooms: `feat/rooms-2` (`918f6c2d`) **QA PASS**, `feat/rooms-3` (`c3c1f081`) green, awaiting review. [#89](https://github.com/edisonmalasan/project-lantern/issues/89): `feat/back-walls` 29/29, `check/walls-older` 7/7, `feat/back-walls-2` queued | Finish `#80` (*Bell Pull*, *Under Glass*, new cards) and `#88` faces |
| Gameplay Programmer | [#87](https://github.com/edisonmalasan/project-lantern/issues/87) Singing Dunes: `check/tracks-two` (`51779767338`) **2 of 2 noticed**; `feat/kind-shade` (`0db12976`) **QA PASS** pending `51781237408` (`check/kind-shade-all` `7cce83be` ready, 74 breaks); working on Pantomime Camel | Finish `#87` remaining Dunes Mobs |
| QA Tester | **PASSED** `feat/rooms-2` (`918f6c2d`) and `feat/kind-shade` (`0db12976`, pending `51781237408`). Re-checking `feat/thread-moves` (fixed) and `feat/rooms-3` (`c3c1f081`) | Review `feat/icicle`, `feat/bell-pull` and Pantomime Camel |

**Memory:** free memory is ~572 MB (below the 1 GB floor), so no new role starts until memory clears 1 GB.

**Visual art hold (decision 74):** **[style.md](../design-system/style.md)** is merged (`518598c9`). The Designer's Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) has the **Art Director's PASS** (`cb08c442`) and waits for the user's verdict. **No other painting, repaint or old-style assembly starts before the user judges the trial.**

**First sounds & Mobs ready for review and ears:** after the Game Director's verdict on files 1–4 (`1e2d2b42`), the Sound Composer pushed three follow-up commits on `sound/steps-1-2`: `e9a5a6ba` (two mends: brick is clay, soil is earth), `af7b56de` (plan tables updated with all mends + four build-in rules), and `d9bff4cb` (`docs/sounds/5-mobs.wav` — the first six Mobs and the Stray Hand, with its page). All five listening files together are **9.6 of 10 MB**; nothing is in the game. Next: **Game Director** reviews `e9a5a6ba..d9bff4cb` on what can be measured, and the **user** listens.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Game Director | **Next in once slot & memory > 1 GB:** review `sound/steps-1-2` (`e9a5a6ba..d9bff4cb`: two mends, updated plan tables, and `docs/sounds/5-mobs.wav` with its page) on what can be measured | Slot / memory > 1 GB | – |
| 3 | Level Designer | **Can start** (once slot & memory > 1 GB): [look at merged `ticket-lands-places.md`, crooked house before and after, Crumb's way home, Night of Lost Things](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after) | Slot / memory > 1 GB | Game Designer |
| 4 | Sound Composer | **Done (`sound/steps-1-2`, `d9bff4cb`):** 5 listening files (9.6 of 10 MB — digging, placing, 5 Rarities, picking up/crafting/refusal, first six Mobs & Stray Hand), two mends (`e9a5a6ba`) and updated plan tables (`af7b56de`). Sleeps until Game Director review and user's ears | Game Director, user's ears | Game Director (measurable), user (by ear) |
| 5 | Artist and Animator | **Held on visual style under decision 74** ([style.md](../design-system/style.md)) until the user judges `art/meadow-style-trial` (`873ee2f1`). Masks' parts (`art/masks-parts`) and HUD must follow `style.md` (Script); the 14 Meadow and 5 opening paintings (`88532db7`) wait for the trial verdict too. **Only the wireframe review of `docs/screens-step-2` (`c1e2abf9`) is unaffected** | User trial verdict (art); slot/memory (screens review) | Art Director (pictures), Lead Programmer (parts) |
| 6 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits only for the Artist's review of masks and room for pictures | Artist (review) | Artist |
| 7 | Game Designer | **Done and merged:** `ticket-land-weapons.md` (`f693df8f`, [#91](https://github.com/edisonmalasan/project-lantern/issues/91) open). Sleeps until next design work or Level Designer review | – | – |
| 8 | Designer | **Single trial for decision 74 PASSED by Art Director** (`art/meadow-style-trial`, `873ee2f1`, recorded in `cb08c442`). Sleeps until user verdict (no other repaint) | User trial verdict | Art Director (PASS) |
| 9 | Art Director | **PASSED `art/meadow-style-trial` (`873ee2f1`, `cb08c442`).** Sleeps until user verdict and Artist's next art/motion proof | User trial verdict | – |
| 10 | Writer Designer | **Done and merged:** `docs/words-step-2` (`8b5e87f6`). Sleeps until the next batch of words | – | – |
| 11 | Marketing | **Done:** step 2 names checked and merged (`names-checked.md`). Sleeps until the next batch of names | – | – |

The Game Director (to review `sound/steps-1-2` `d9bff4cb`) and Level Designer sit ahead of the Artist while visual art waits for the user's verdict on the Art Director–passed Silksong style trial (`art/meadow-style-trial`, `873ee2f1`).
