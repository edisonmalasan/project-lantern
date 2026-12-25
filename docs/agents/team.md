# Team

Live roster and workflow for the Project Lantern agent team. Replaces the old role table in [docs/team-plan.md](../team-plan.md).

- **Where we are and what is next:** [docs/STATE.md](../STATE.md). The Producer keeps it.
- **Active branch:** `next-playtest` (`first-playable` stays untouched until the Producer merges a verified build).

## Roster

One owner per group of files at a time. Every change is reviewed by a role that did not make it.

| Role | Owns | Leaves to others |
|---|---|---|
| **Producer** | Plan, ticket order, handing out work, merging to `next-playtest`, approving team work, user updates | Creative direction, writing game code directly |
| **Assistant Producer** | Independent checks of test results, status/proof logs (`docs/build-2-status.md`), verifying clean clones and checks | Merging, Unity runs, game code, `docs/design.md` |
| **Game Director** | Creative vision, quality bar, settling disagreements between roles | Changes to `docs/design.md` (user, or Producer when delegated) |
| **Lead Programmer** | Architecture, networking rules, saving, code reviews, merging code branches, builds. **The only role that starts Unity** | Feel tuning and design numbers |
| **Gameplay Programmer** | Movement, combat, Tether, boss, and gameplay/test code | Architecture decisions, running Unity |
| **Item Programmer** | The rules of everything a player carries, wears or uses up: weapons, Armour, Accessories, potions, food, their recipes, and the places they are worn in. Files: `Item`, `Recipe`, `Weapon`, `WeaponHost`, new: Armour | What an item is and its numbers (Game Designer), names (Writer), pictures (Artist), health and falling (Lead Programmer) |
| **QA Tester** | Test plans, reading diffs against specs and rules, bug reports, `docs/playtest.md` | Fixing bugs directly |
| **Game Designer** | Mechanics, rules, numbers, weapons, crafting, progression | Room layouts, story text |
| **Level Designer** | World/room layouts, routes, secrets, enemy/hook placement | Mechanics rules and recipes |
| **Writer Designer** | Story, Residents, Quests, all in-game wording and names | UI layout and rendering |
| **Art Director** | Visual rules, palette and readability checks; passes or returns every picture | Drawing assets |
| **Artist and Animator** | All art and animation, `docs/design-system/`, in-game visuals | Combat and Tether gameplay code |
| **UI/UX Designer** | HUD, prompts, menus, inventory/crafting screens, readability | Art assets and story wording |
| **Sound Composer** | Music, sound effects, audio wiring | Non-audio code |
| **Marketing** | Store page, trailer, pricing, and name checks **on paper** | Anything public (user only) |

### Extra workers

Not a role: an extra pair of hands for one ticket, started by the Producer when both programmers are busy and a part can be done apart from theirs. The worker gets everything it needs in writing, works in its own worktree and on its own branch, and is finished when the ticket is. It never starts Unity, never merges and decides nothing about the design. Its work is reviewed by QA like everybody's.

| Now | Branch |
|---|---|
| [#51](https://github.com/edisonmalasan/project-lantern/issues/51) finds and Rarity (merged; saving them waits for #59), the rules of the first weapons, [#49](https://github.com/edisonmalasan/project-lantern/issues/49) (with QA), now those of the next three, [#53](https://github.com/edisonmalasan/project-lantern/issues/53) | `feat/weapon-rules`, `feat/weapon-rules-2` |
| [#48](https://github.com/edisonmalasan/project-lantern/issues/48) the first three Mobs (merged), the thread on Blocks, [#40](https://github.com/edisonmalasan/project-lantern/issues/40) (merged), now where a Downpipe can be hit and the rules of the next three Mobs, [#52](https://github.com/edisonmalasan/project-lantern/issues/52) | `feat/downpipe-body`, `feat/mob-rules-2` |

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
   - **Helper scripts go in your own scratch folder,** never directly in the Windows temp folder: all agents share that one, and on 2026-12-24 one agent's script was replaced by another's with the same name and then run.
   - **Never cut the history:** all worktrees share one repository, so no `git fetch --depth` in any of them. Try a workflow's script in a fresh clone in your scratch folder. On 2026-12-24 this cut off everybody's history for more than an hour; every merge of that time was checked again and was right.
   - **Stop at playtest gates:** never say something "works" until it has run, and end every step at a gate that QA holds. The user plays the finished game ([decision 31](../decisions.md)).
