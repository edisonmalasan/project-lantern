# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 21:48)

| Role | On | Then |
|---|---|---|
| Producer | Merging, routing, watching counts (`count/bat` `51787948864`, `check/walls-3-faces` `51787952430`, `check/kind-shade-all` `51782158965`). Counts prepared, not launched: `count/ice-player` (`ffeca99f`, 13) and `count/land-weapons` (`e0355d02`, 272; weapons follow `check/rooms-all`). Merged: `names-step-2.md` (`ca16ac4e`), trial approved as direction (`0a40f5d4`) | Review/merge `docs/places-step-2` (`147f48f4`, Lead PASS), 2H (`f46deb53`, Lead PASS) and 2I (`197c3c4d`); wake Sound Composer & Artist at 23:00 |
| Lead Programmer (`codex_2`) | Done with `#81` `feat/ice-player` (`9eb9be8c`, green `51793781333`, sent to QA) and `#91` `feat/snow-roller` (`89c253d6`, green `51793863579`, sent to QA); **PASSED** 2G (`147f48f4`) and 2H (`f46deb53`) | Next `#91` slices, reading Pantomime Camel, S3 & S4 of sound plan |
| Item Programmer (`codex_2`) | QA's six findings on *Under Glass* (`#80`), rooms count (`#90`) | Build 2G Crumb (from `docs/places-step-2` `147f48f4`), then 2H/2I |
| Gameplay Programmer (`codex_2`) | Pantomime Camel (`feat/camel`, from `merge/kind-shade`, `#87`) | Four-Hump and rest of `#87` |
| QA Tester | Reviewing `merge/whitewood`, `feat/ice-player` (`9eb9be8c`), `feat/icicle`, `feat/snow-roller` (`89c253d6`), 2H (`f46deb53`) and 2I (`197c3c4d`) | Next finished branches |

**Merge note (ice + Icicle):** retain `Slippery.Ground` and `HasStrip`, with `Ice` or `ClearIce` slippery and `Snow` only for `IsInTheCold`; check `ice.toml` and `frost-gulp.toml` at merge.

**Counts**
- **Running:** `count/bat` (`51787948864`), `check/walls-3-faces` (`51787952430`), `check/kind-shade-all` (`51782158965`).
- **Prepared (not launched):** `count/ice-player` (`ffeca99f`, 13), `count/land-weapons` (`e0355d02`, 272; follows `check/rooms-all`).
- **Done:** Nobody's Tracks **57 of 57**, back walls 2 and 3 **57 of 57**, Frost Gulp **79 of 80** with the last one now tested on `merge/whitewood`.

**Paused until 23:00 (5-hour limit; Producer wakes them):**
- **Sound Composer:** a new file 5 (`docs/sounds/5-mobs.wav`).
- **Artist and Animator:** reviewing the masks of `docs/screens-step-2` (`c1e2abf9`), then `art/masks-parts` and Long Meadow assembly under [style.md](../design-system/style.md) (trial approved as direction in `0a40f5d4`).

**Account empty since 20:05 (credits; user decides whether to refill or move):**
- **Game Designer**, **Art Director**, **Designer.**

**Visual direction settled (`0a40f5d4`):** **[style.md](../design-system/style.md)** is the rule, and the **Long Meadow trial (`art/meadow-style-trial`, `873ee2f1`) is approved as the direction** by the Producer (with the Art Director's three tweaks; the user may still say otherwise). Paint one land at a time, the Long Meadow first.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Keeps this sheet, the briefs and [old-branches.md](old-branches.md); reads finished counts | – | Producer |
| 2 | Lead Programmer | **Working now (`codex_2`):** missing `feat/ice`, reads Pantomime Camel & 2H shop, Snow Roller (`#91`) | – | QA |
| 3 | Item Programmer | **Working now (`codex_2`):** QA's six findings on *Under Glass* (`#80`), rooms count (`#90`), then 2G (`147f48f4`) → 2H/2I | – | QA |
| 4 | Gameplay Programmer | **Working now (`codex_2`):** Pantomime Camel (`feat/camel`, `#87`); Sand Gulp & Loose End merged (`5f32ba76`), Nobody's Tracks counted (57 of 57), Kind Shade counting (`51782158965`) | – | Lead Programmer (Camel), QA |
| 5 | QA Tester | **Working now:** reviewing `merge/whitewood`, Icicle (`feat/icicle`), Snow Roller, 2H (`a9b93926`) and 2I (`197c3c4d`) | – | – |
| 6 | Sound Composer | **Paused until 23:00:** a new file 5 (`docs/sounds/5-mobs.wav`, after Game Director review of `d9bff4cb`). Files 1–4 + updated plan tables (`e9a5a6ba`, `af7b56de`) wait for user's ears | 23:00 limit (Producer wakes) | Game Director (measurable), user (by ear) |
| 7 | Artist and Animator | **Paused until 23:00:** review the masks of `docs/screens-step-2` (`c1e2abf9`), then `art/masks-parts` and Long Meadow under [style.md](../design-system/style.md) (trial approved as direction `0a40f5d4`) | 23:00 limit (Producer wakes) | Art Director (pictures), Lead Programmer (parts) |
| 8 | Level Designer | **Done (Brief 8 complete on `docs/places-step-2`, `147f48f4`):** `ticket-crumb.md` (2G, includes Lead's review — use `147f48f4` for implementation), `crooked-house.md` (2L, `311f97c9`), `night-stall.md` (2R, `f9dbcc53`), three yes answers in `ticket-lands-places.md` (`b1edfcd0`); Python checks passed (128 enclosed Spots, 5 twin pairs 12–28 apart, valid shafts across all 120 Whitewood & 42 Dunes layouts). Open: Game Designer (Resident fall triggers & LD review), Writer (blocked stall lines). Sleeps until next work | Review & merge | Game Designer, Lead Programmer (2G done) |
| 9 | Writer Designer | **Done (2H & 2I):** `docs/ticket-shop` (`a9b93926`) and `docs/ticket-ask-crumb` (`197c3c4d`, with QA & Lead). Next small item when free: blocked stall lines for 2R (`night-stall.md`) and Tether lines for `#91` | QA / merge | QA, Lead Programmer |
| 10 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits for the Artist's mask review at 23:00 | Artist (23:00 review) | Artist |
| 11 | Marketing | **Done and merged:** `docs/research/names-step-2.md` (`ca16ac4e`, all names stay; *Conker* never in advertising). Sleeps until next batch of names | – | – |
| 12 | Game Director | Reviewed `sound/steps-1-2` (`d9bff4cb`); sleeps until the Sound Composer's new file 5 | Sound Composer (new file 5) | – |
| 13 | Game Designer | **Account empty (since 20:05):** `ticket-land-weapons.md` (`#91`) merged (`f693df8f`). Waiting when back: review `docs/places-step-2` (`147f48f4`) and Resident fall triggers | Account credits (user) | – |
| 14 | Art Director | **Account empty (since 20:05):** PASSED `art/meadow-style-trial` (`873ee2f1`, approved as direction `0a40f5d4`). Sleeps until credits return | Account credits (user) | – |
| 15 | Designer | **Account empty (since 20:05):** `art/meadow-style-trial` (`873ee2f1`) approved as direction (`0a40f5d4`). Next when back: Long Meadow repaints under `style.md` | Account credits (user) | Art Director |

Level Designer finished Brief 8 (`docs/places-step-2` `147f48f4`) and Marketing merged `names-step-2.md` (`ca16ac4e`), bringing active roles back within the 6-role cap once the Assistant Producer ends this turn.
