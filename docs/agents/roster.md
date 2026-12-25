# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 19:37)

| Role | On | Then |
|---|---|---|
| Producer | Merging, routing, waiting on queued counts (`check/loose-end-all` `51772137995`, `count/frost` `51775102082`, `feat/back-walls-2` `51777410660`, `check/tracks-all` `51777421995`). Waiting on user's verdict on the Art Director–passed Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) and on the Sound Composer's 4 listening files (`sound/steps-1-2`, `44ea5e00`). Merged: `docs/words-step-2` (`8b5e87f6`), `docs/queue-1` (`dd66c739`) | Route Game Director review of `sound/steps-1-2` (`44ea5e00`) and QA re-check of `feat/nobodys-tracks` (`f555e0f2`) |
| Lead Programmer | `feat/thread-moves` (slice 0 of 2j: weapon rules on a thread). `#85` Frost Gulp (`count/frost` `51775102082` queued) and Umbrella Bat (`feat/whitewood-bat-groups` green) | Finish `feat/thread-moves`, then S3 & S4 of sound plan |
| Item Programmer | [#90](https://github.com/edisonmalasan/project-lantern/issues/90) rooms (`feat/rooms-2`, rules running `51778578203`). [#89](https://github.com/edisonmalasan/project-lantern/issues/89) back walls: `feat/back-walls` (`51771422096`) **29 of 29 noticed**, `check/walls-older` (`51771448520`) **7 of 7 noticed**, `feat/back-walls-2` (`51777410660`) queued. Also [#88](https://github.com/edisonmalasan/project-lantern/issues/88) faces | Finish `#90` and `#88`, then `#80` (*Bell Pull*, *Under Glass*) |
| Gameplay Programmer | [#87](https://github.com/edisonmalasan/project-lantern/issues/87) Singing Dunes: pushed Nobody's Tracks test fixes (`feat/nobodys-tracks` `f555e0f2`, rules running `51778832355`; `check/tracks-two` `43ec1e6c` ready) and Kind Shade (`feat/kind-shade` `dbf3bd9f`, 60 new breaks, rules running `51778699427`) | Finish `#87` remaining Dunes Mobs |
| QA Tester | Reviewing `feat/thread-moves`. Just **PASSED** `docs/sandbox/ticket-land-weapons.md` (`ecb2626e` on `docs/design-step-2b`, two minor Spark notes) | Re-check `feat/nobodys-tracks` (`559c99f0..f555e0f2`), then `feat/kind-shade` (`dbf3bd9f`) and `feat/rooms-2` |

**Memory:** free memory is ~565 MB (below the 1 GB floor), so no new role starts until memory clears 1 GB.

**Visual art hold (decision 74):** **[style.md](../design-system/style.md)** is merged (`518598c9`). The Designer's Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) now has the **Art Director's PASS** (`cb08c442`) and waits for the user's verdict. **No other painting, repaint or old-style assembly starts before the user judges the trial.**

**First sounds ready for review and ears:** the Sound Composer finished `sound/steps-1-2` (`44ea5e00`) — digging, placing, 5 Rarities, picking up, crafting and refusal (4 `.wav` listening files, 8.6 MB together, `docs/sounds/README.md` with 17 questions for the user's ears, and `tools/compose_world_sounds.py`). Next: **Game Director** reviews what can be measured, then the **user** listens.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Game Director | **Next in once slot & memory > 1 GB:** review the Sound Composer's first sounds on `sound/steps-1-2` (`44ea5e00`) on what can be measured (`docs/sounds/README.md`, `tools/compose_world_sounds.py`, mends honoured) | Slot / memory > 1 GB | – |
| 3 | Level Designer | **Can start** (once slot & memory > 1 GB): [look at merged `ticket-lands-places.md`, crooked house before and after, Crumb's way home, Night of Lost Things](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after) | Slot / memory > 1 GB | Game Designer |
| 4 | Game Designer | **`ticket-land-weapons.md` (`ecb2626e` on `docs/design-step-2b`) PASSED QA audit** (two minor Spark arrival notes to clarify before Spark commit 3). Waits for Lead Programmer review and merge | Lead Programmer / merge | QA (PASS), Lead Programmer |
| 5 | Sound Composer | **Done (part 2, first sounds):** `sound/steps-1-2` (`44ea5e00`) — 4 listening files (8.6 MB) + `docs/sounds/README.md` (17 questions) + `tools/compose_world_sounds.py`. Sleeps until Game Director review and user's ears | Game Director, user's ears | Game Director (measurable), user (by ear) |
| 6 | Artist and Animator | **Held on visual style under decision 74** ([style.md](../design-system/style.md)) until the user judges `art/meadow-style-trial` (`873ee2f1`). Masks' parts (`art/masks-parts`) and HUD must follow `style.md` (Script); the 14 Meadow and 5 opening paintings (`88532db7`) wait for the trial verdict too. **Only the wireframe review of `docs/screens-step-2` (`c1e2abf9`) is unaffected** | User trial verdict (art); slot/memory (screens review) | Art Director (pictures), Lead Programmer (parts) |
| 7 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits only for the Artist's review of masks and room for pictures | Artist (review) | Artist |
| 8 | Designer | **Single trial for decision 74 PASSED by Art Director** (`art/meadow-style-trial`, `873ee2f1`, recorded in `cb08c442`). Sleeps until user verdict (no other repaint) | User trial verdict | Art Director (PASS) |
| 9 | Art Director | **PASSED `art/meadow-style-trial` (`873ee2f1`, `cb08c442`).** Sleeps until user verdict and Artist's next art/motion proof | User trial verdict | – |
| 10 | Writer Designer | **Done and merged:** `docs/words-step-2` (`8b5e87f6`). Sleeps until the next batch of words | – | – |
| 11 | Marketing | **Done:** step 2 names checked and merged (`names-checked.md`). Sleeps until the next batch of names | – | – |

The Game Director (to review `sound/steps-1-2` `44ea5e00`) and Level Designer sit ahead of the Artist while visual art waits for the user's verdict on the Art Director–passed Silksong style trial (`art/meadow-style-trial`, `873ee2f1`).
