# Who has work, and what comes next for each role

Kept by the **Assistant Producer**, read by the Producer in every round. [The team sheet](team.md) says what each role owns; [STATE.md](../STATE.md) says where the build is.

## The rules of a round

1. **At most six roles work at the same time,** the Producer and those who only wait for GitHub counted too.
2. **One more starts only while more than 1 GB of memory is free,** measured just before: `head -2 /proc/meminfo` in Git Bash. Below that nobody new starts; the queue waits.
3. When a role ends, the next line of the queue starts. A role with nothing real to do stays asleep: no busywork.
4. Whoever ends a piece of work pushes it and tells the Assistant Producer and the Producer: branch, commit, what is left open. Somebody else reviews it.
5. No Unity and no `dotnet` on this PC. Every push of sheets or pictures only carries `[skip ci]`.

6. **Before a line goes out, its brief is read:** [briefs.md](briefs.md) has lines 2 to 8, each ready to be sent.

## Working now (2026-12-25, 19:10)

| Role | On | Then |
|---|---|---|
| Producer | Waiting on `check/loose-end-all` (`51772137995`) to merge Sand Gulp, Loose End and clear-ice thawing (`count/ice` `51769976561`: 9 of 9 noticed). Waiting on user's verdict on the Silksong style trial (`art/meadow-style-trial`, `873ee2f1`) and on `codex_2` credits. Merged: `art/first-minutes` (`88532db7`), decision 74 + `docs/design-system/style.md` (`518598c9`), `#86` the Reel (`b8567501`, `Messages.Version` 33, closed), `feat/brow-plate` (`a0cf8226`) | Merge Loose End + Sand Gulp + ice; start Sound Composer once free memory > 1 GB |
| Lead Programmer | `#85` Whitewood Mobs: Frost Gulp (`feat/whitewood-frost`, `count/frost` `51775102082` queued) and Umbrella Bat (`feat/whitewood-bat-groups`, rules green `51774216028`). Also peer-reviewing `feat/nobodys-tracks` (`8c7e0571`) while QA is on limit | Finish `#85`, then S3 & S4 of sound plan |
| Item Programmer | [#89](https://github.com/edisonmalasan/project-lantern/issues/89) back walls (`feat/back-walls-2`, rules green `51774862053`; `check/walls-older` `51771448520` 7 of 7 noticed; `feat/back-walls` `51771422096` running) and [#88](https://github.com/edisonmalasan/project-lantern/issues/88) faces (`feat/faces`, rules running `51774883597`). Also peer-reviewing Frost Gulp and Umbrella Bat while QA is on limit | Finish `#89` and `#88`, then [#90](https://github.com/edisonmalasan/project-lantern/issues/90) (2F) or `#80` |
| Game Designer | Fixing the land weapons plan (`docs/design-step-2b`, ticket 2j and stage 2 balance) | Hand off 2j for review |
| Writer Designer | Fixing the 11 lines of game text from the Game Designer's review ([review-words-step-2.md](../sandbox/review-words-step-2.md)) on `docs/words-step-2` | Merge `docs/words-step-2` |

**Stopped on account limits:**
- **Art Director** and **Gameplay Programmer:** `codex_2` ran out of credits at 18:58; both wait for the user to refill or move them. `feat/nobodys-tracks` (`8c7e0571`, rules green) is safely pushed; no Kind Shade code was written yet.
- **QA Tester:** `antigravity_4` usage limit reached; resets about 21:18. Lead Programmer and Item Programmer are covering peer reviews until QA returns.
- **Free slot & memory:** one slot opens when the Assistant Producer ends this turn, with free memory at ~736 MB (below the 1 GB floor). **Sound Composer** is next in once memory clears 1 GB.

**Visual art hold (decision 74):** **[style.md](../design-system/style.md)** is merged (`518598c9`). The Designer pushed the single Silksong style trial (`art/meadow-style-trial`, `873ee2f1`), shown to the user before the Art Director's verdict while `codex_2` is paused. **No other painting, repaint or old-style assembly starts before the user judges the trial.**

**For the programmers, open and blocked by nothing:** [#89](https://github.com/edisonmalasan/project-lantern/issues/89) (2C, back walls and the hammer, [spec](../sandbox/ticket-back-walls.md), in work) and [#90](https://github.com/edisonmalasan/project-lantern/issues/90) (2F, a room that counts, [spec](../sandbox/ticket-rooms.md), starts after `#89`). Crumb, the shop, Peg and paint all wait for those two.

## The queue, first line first

| # | Role | Work | Blocked by | Reviewed by |
|---|---|---|---|---|
| 1 | Assistant Producer | Back online; keeps this sheet and the briefs, reads finished counts | – | Producer |
| 2 | Sound Composer | **Next in once free memory > 1 GB.** Sound plan PASSED and merged (`3bdb920f`, five mends, four cuts). Ready for [part 2, the first sounds](briefs.md#3-sound-composer-the-first-sounds-of-steps-1-and-2) — digging, placing and picking up now; each mend before the sounds it names | Free memory > 1 GB | Game Director, on paper. **Only the user can hear them** |
| 3 | Level Designer | **Can start** (after Sound Composer): [look at merged `ticket-lands-places.md`, crooked house before and after, Crumb's way home, Night of Lost Things](briefs.md#8-level-designer-a-look-at-what-was-built-and-the-crooked-house-before-and-after) | Slot / memory | Game Designer |
| 4 | Artist and Animator | **Held on visual style under decision 74** ([style.md](../design-system/style.md)) until the user judges `art/meadow-style-trial` (`873ee2f1`). Masks' parts (`art/masks-parts`) and HUD must follow `style.md` (Script); the 14 Meadow and 5 opening paintings (`88532db7`) wait for the trial verdict too. **Only the wireframe review of `docs/screens-step-2` (`c1e2abf9`) is unaffected** | User trial verdict (art); slot/memory (screens review) | Art Director (pictures), Lead Programmer (parts) |
| 5 | UI/UX Designer | **Done with Writer's sentences** on `docs/screens-step-2` (`c1e2abf9`, 0 faults in `screens_check.py`). Wireframes got **Stays** in `style.md`. Waits only for the Artist's review of masks and room for pictures | Artist (review) | Artist |
| 6 | Designer | **Single trial for decision 74 pushed:** `art/meadow-style-trial` (`873ee2f1`, from `309fe0e4`) — `meadow-style-day.png`, `meadow-style-night.png`, `meadow-style.md` (nearest Snare 11.26 day / 10.28 night; around Wick 12.49 / 12.84; all 4 LFS pointers verified). Shown to user; sleeps until verdict (no other repaint). Earlier 5 opening paintings (`68eb6a14`) are merged (`88532db7`) | User trial verdict; Art Director (`codex_2`) | Art Director |
| 7 | Writer Designer | **Working now:** applying the Game Designer's 11-line review ([review-words-step-2.md](../sandbox/review-words-step-2.md)) to `docs/words-step-2` (`feat/brow-plate` already merged `a0cf8226`) | – | Game Designer |
| 8 | Game Designer | **Working now:** fixing the land weapons plan (`docs/design-step-2b`, [ticket 2j and stage 2 balance](briefs.md#7-game-designer-the-ticket-of-2j-remaining-exactly-of-2h-and-the-balance-of-stage-2)) | – | QA, Lead Programmer |
| 9 | Art Director | **Stopped (`codex_2` credits).** Style sheet [style.md](../design-system/style.md) merged (`518598c9`). Next when back: independent review of `art/meadow-style-trial` (`873ee2f1`), then Artist's motion proof / repaints after user verdict | `codex_2` credits | – |
| 10 | Game Director | Sound plan **PASS** merged (`3bdb920f`). **Nothing in hand** — sleeps until the first sounds or another design question comes up | Sound Composer (first sounds) | – |
| 11 | Marketing | **Done:** step 2 names checked and merged (`names-checked.md`). Sleeps until the next batch of names | – | – |

The Sound Composer and Level Designer sit ahead of the Artist while visual art waits for the user's verdict on the Silksong style trial (`art/meadow-style-trial`, `873ee2f1`).
