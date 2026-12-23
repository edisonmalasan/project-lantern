# Team

Live roster and workflow for the Project Lantern agent team. Replaces the old role table in [docs/team-plan.md](../team-plan.md).

- **T3 Code environmentId:** `7aca5257-c1a1-4e83-9888-f1ad543e64bb`
- **Active branch:** `next-playtest` (`first-playable` stays untouched until the Producer merges a verified build).
- **Private-repo note:** Thread IDs below are local T3 Code workspace IDs. Strip or move them to a gitignored file before ever making this repo public.

## Roster

One owner per group of files at a time. Every change is reviewed by a role that did not make it.

| Role | Owns | Leaves to others | Thread ID |
|---|---|---|---|
| **Producer** | Plan, ticket order, handing out work, merging to `next-playtest`, approving team work, user updates | Creative direction, writing game code directly | `3f6ed784-3240-4d9f-b6f0-61eb1d323130` |
| **Assistant Producer** | Independent checks of test results, status/proof logs (`docs/build-2-status.md`), verifying clean clones and checks | Merging, Unity runs, game code, `docs/design.md` | `5a72bc2f-5d51-4e46-95cd-72e4b9dc395d` |
| **Game Director** | Creative vision, quality bar, settling disagreements between roles | Changes to `docs/design.md` (user, or Producer when delegated) | `cf57cd30-3074-4c71-a93d-ce86345ec59e` |
| **Lead Programmer** | Architecture, networking rules, saving, code reviews, merging code branches, builds. **The only role that starts Unity** | Feel tuning and design numbers | `a2e21007-11cf-4955-acbb-d2f470f01b49` |
| **Gameplay Programmer** | Movement, combat, Tether, boss, and gameplay/test code | Architecture decisions, running Unity | `5c7bbb99-3d6d-4a5d-aadc-a0abe862a47c` |
| **QA Tester** | Test plans, reading diffs against specs and rules, bug reports, `docs/playtest.md` | Fixing bugs directly | `2b39a0ad-d9ac-4c26-a991-57947095903c` |
| **Game Designer** | Mechanics, rules, numbers, weapons, crafting, progression | Room layouts, story text | `137123fd-3902-4ac2-ba25-9f640e9a5e70` |
| **Level Designer** | World/room layouts, routes, secrets, enemy/hook placement | Mechanics rules and recipes | `dd91d2db-71a9-4920-9582-f7eef98b3b56` |
| **Writer Designer** | Story, Residents, Quests, all in-game wording and names | UI layout and rendering | `0d7c8514-0672-49cc-b27f-5a6cb7ab209d` |
| **Art Director** | Visual rules, palette and readability checks; passes or returns every picture | Drawing assets | `f17ad7da-b5bb-4365-8aee-93ff7f60785c` |
| **Artist and Animator** | All art and animation, `docs/design-system/`, in-game visuals | Combat and Tether gameplay code | `92c39457-f1ed-4bb4-98cb-56f91657448b` |
| **UI/UX Designer** | HUD, prompts, menus, inventory/crafting screens, readability | Art assets and story wording | `ea5fffc7-f589-4d34-9a8c-65c458763815` |
| **Sound Composer** | Music, sound effects, audio wiring | Non-audio code | `02b928c9-3a44-414e-9dfa-22632ec05178` |
| **Marketing** | Store page, trailer, pricing, and name checks **on paper** | Anything public (user only) | `55fca3c7-ca84-4144-8c25-57dd8425776b` |

## Workflow (SDD + Unity guardrails)

Use Matt Pocock's SDD flow with guardrails for Unity on an 8 GB PC:

1. **Single source of truth:** Specs and tickets live in GitHub Issues with blocking links (`docs/agents/issue-tracker.md`). Work one milestone at a time; slice tickets only for the current milestone.
2. **Ticket lifecycle:**
   - The Producer assigns an unblocked ticket to its owning role on a feature branch off `next-playtest`.
   - Use **TDD** (`tdd`) for gameplay rules, networking, saving, and data logic. Use quick prototypes (`prototype`) and hands-on playchecks for feel and visuals.
   - An independent role reviews the diff on both axes—standards and spec (`code-review`)—before merge.
   - The Lead Programmer runs Unity tests and builds on one checkout, then merges to the integration branch (`next-playtest`) and closes the ticket with its commit hash.
3. **Hardware and pacing rules:**
   - **One Unity at a time:** only the Lead Programmer starts Unity, and only when [docs/goal.md](../goal.md) allows Unity runs. Never spin up raw parallel `/implement-spec` Unity worktrees.
   - **Keep active threads small:** run only the roles needed for the current step so the 8 GB PC keeps memory free.
   - **Push after every small step** so no work is lost if the PC restarts.
   - **Stop at playtest gates:** never say something "works" until it has run, and pause at milestone gates for the user to play by hand.
