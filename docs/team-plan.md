**Old plan, from before the game became a sandbox** ([decision 15](decisions.md)). [design.md](design.md) wins wherever they differ, and [docs/agents/team.md](agents/team.md) holds the current 14-role roster, thread IDs, and workflow. Good ideas here may be used again.

# Team plan

Written by the Producer on 2026-12-23, after all twelve roles gave their ideas. The Game Director settled the disagreements. [design.md](design.md) is the approved design. The changes in section 5 were made on 2026-12-23.

**The game in one line:** two small lamps joined by a thread of light, saving each other in a city whose clock was stopped one minute before midnight.

**Our rule for size:** few things, finished beautifully. Every role named size as a main worry.

## 1. Who owns what

| Role | Owns | Leaves to others |
|---|---|---|
| Game Director | The vision, and the final choice when roles disagree | Changes to design.md (the user, or the Producer when the user hands them over) |
| Producer | Plan, order of work, handing out tasks, questions for the user | Creative decisions |
| Game Designer | Rules, numbers, weapons, outfits, crafting, `first-fight.md` | Rooms, story |
| Level Designer | Rooms, routes, secrets, where enemies stand | Rules and recipes |
| Writer | Story, Residents, Quests, every line of text, `story.md` | How text is shown |
| Art Director | Rules for the look. Passes or returns every picture | Drawing |
| Artist and Animator | All drawing and animation, `design-system/`, the Bell's and characters' pictures in the game | Combat and Tether code |
| UI/UX Designer | Health display, prompts, menus, readability | Pictures and wording |
| Sound Composer | Music, effects, one sound component | Other code |
| Lead Programmer | Code structure, online rules, saving, reviews, merging, builds. **The only one who starts Unity** | Feel and numbers |
| Gameplay Programmer | Movement, combat, Tether and boss code | Structure |
| QA Tester | Test plans, checking work against its rules, bug reports, `playtest.md` | Fixing |
| Marketing | Store page, trailer and price **on paper**, name checks | Anything public (the user) |

One owner for each group of files at a time. Every piece is reviewed by somebody who did not make it.

## 2. Key decisions and why

| Decision | Why |
|---|---|
| **Make the first fight great before growing the game** | The approved design has a gate: three pairs of friends play first. Nobody has played by hand yet |
| **The setting stays the drowned clockwork city.** Space and kitchen ideas are dropped | It explains rules we already have: health is a flame, a Ghost is a lamp gone out |
| **Dark and elegant, but clearly ours:** lamp heads, bronze clock-hand blades, plain coats, clock parts for decoration | The Director, Art Director and Marketing all said the thin silver sword, torn cloaks and curls looked like *Hollow Knight* or *Silksong*. They are being redrawn |
| **Who you are is the lamp shape and flame colour,** the same on every screen: the Host is Wick (gold), the Guest is Reed (green). An arrow marks your own | Players can say "I'm the green one". Shape helps colour-blind players |
| **Each weapon has its own Tether move** (table below) | No other game in this style has it, and it makes weapons change how you play |
| **Two rewards for each boss.** Winning a main boss before the last always gives a movement ability or a weapon. Breaking the Boss Part gives an outfit or an upgrade | Skill earns extras but never blocks the way. Bosses can be fought again, so nothing is lost |
| **Locked paths open with an ability or a change to the city, never a weapon and never distance alone** | Otherwise new weapons would break old rooms |
| **Beating a boss changes the city:** up to three small changes, which only add routes | The feeling of a world that has moved on, as in *Terraria*, without random maps |

**Weapons** (made from clock hands, which the lamplighters used as tools)

| | How it plays | On the Tether | Arrives |
|---|---|---|---|
| Blade (hour hand) | Quick and close. A down hit bounces you | Cuts all around you while you swing | Now; the swing cut in area 1 |
| Spear (second hand) | Best at the tip. A down hit vaults you forward | Thrown into a large, slow or stunned enemy, it is a hook for everyone for 3 seconds | Area 2 |
| Hammer (pendulum weight) | Slow. Best at breaking Boss Parts | Hits harder the faster you swing | Won at the end of area 2, for use in area 3 |

**Outfits** (proposed). One whole suit at a time, each with one rule and no armour points. Example, the **Bell Coat:** finishing a heal sends out a small ring that pushes small enemies away. A suit changes only coat and shoulders, and never speed, jump or reach. Two in the first area, then at most one per boss.

**Crafting, the same four steps in every area:** explore for a weapon upgrade, beat the boss for the ability or weapon, break its part for the outfit or upgrade, use the ability or the changed city to reach the next area. The bench shows outlines of what you cannot make yet and where to find its material. Nothing drops at random.

## 3. What we build now: the playtest build

**Goal: a playtest build that makes two friends ask for another round.** All of it improves the fight that exists. The current plain-shapes zip stays as a fallback.

The goal is reached in three stages:

1. **Written:** all eight pieces below are on `next-playtest`, they compile, somebody who did not make them has reviewed them, and QA has no serious problem left. This needs no Unity.
2. **Tested:** the PC is safe again, every test passes, the user has played it for 15 minutes and approved the look, and there is a new zip.
3. **Played:** three pairs of friends have played it. Only the user can arrange this.

| # | Piece | Builds it | Checks it |
|---|---|---|---|
| 1 | The new look: characters, Ghost, Bell, room, warnings that work without colour | Artist | Art Director |
| 2 | Attack and dash pressed slightly early still count (written, needs testing) | Gameplay Programmer | Lead Programmer |
| 3 | One swing hurts the Bell **or** its Clapper, whichever it touches first, so breaking it is a choice | Gameplay Programmer | Game Designer, QA |
| 4 | Hits that answer: sparks, dust, a jolt of the Bell. Camera shake with an off switch | Artist (pictures), Gameplay Programmer (camera) | QA |
| 5 | Health and Light display, boss bar, and button prompts that go away once used | UI/UX | Lead Programmer |
| 6 | Pause menu with controls and settings: music, effects, camera shake | Lead Programmer | UI/UX |
| 7 | Music and the ten most useful sounds | Sound Composer | Lead Programmer, then the user's ears |
| 8 | A line after a loss, such as "The Bell was 9 hits from falling. Reed freed Wick twice." | UI/UX, Gameplay Programmer | QA |

**How we work**

1. Each piece is made on its own branch, then collected on `next-playtest`. That branch joins the main game only after the user has seen the look and approved it.
2. Everything is saved to GitHub **before** Unity starts. Only one Unity runs at a time: first a small group of tests, then larger ones, then one full run.
3. **Unity runs again** since 23 December, about 16:30, because the user said the PC is safe ([decision 12](decisions.md)). Any new blue screen stops it. Only the Lead Programmer starts it. Everybody saves to GitHub after every step.
4. We change one thing at a time in the fight. Boss health stays as it is until somebody has timed real wins.

**After the playtest:** if two of three pairs ask for another round, start the first area. If not, fix the feel first.

## 4. What comes later

| Step | What | Not yet |
|---|---|---|
| **First area, small version** | 8 rooms (the draft's 7 plus Long Step, which teaches the dash that Lunge needs), one enemy, scrap, the bench, the Lunge upgrade and the Reel, in plain shapes. Is "explore, beat, craft, open" fun? | Anything saved |
| **First area, full** | 12 rooms, three enemies, blade upgrades, two outfits, checkpoints, saving, the city's first changes, final art and sound | Residents |
| **Before area 2** | Make the game work for 3 and 4 players. Today it allows 2, and this is a large job | |
| **Balanced version** | Areas 2 and 3, spear, hammer, 5 to 6 main bosses, up to 2 optional ones if time allows, Residents with Quests, one Seasonal Event, choosing your character | The larger version |
| **Selling** | Name, store page, a free demo and a trailer, once the first area is solid | Anything public before the user says so |

If time is short, we cut in this order: Tall Goodnight, the Silt Streets, The Two Who Went Up, then extra outfits, optional rooms, extra enemies. The Tether moves go last.

## 5. Proposed changes to design.md (made on 2026-12-23, see the [decision log](decisions.md))

| Now | Proposed |
|---|---|
| Nothing about armour or outfits | Add: one outfit slot, one rule for each outfit, no armour points, about one for each boss |
| "Bosses give materials. Players craft movement abilities from them" | Add: winning always gives the ability's material, and the Boss Part gives the outfit's |
| Three weapon types | Add: each has its own Tether move. They arrive one per area |
| "A drowned clockwork city" | Add the story: the stopped clock, the wave that stands still, bosses as parts of the clock. Beating one changes the city |
| "GPT-6.3 Astra draws. Sonnet 5.6 (high) handles animation" | The Artist and Animator thread draws and animates everything |
| "Dark silhouettes with glowing accents" | Add: hand-drawn, elegant, with lamp heads and clock parts |

## 6. Main risks

- **Nobody has played it.** Tests prove rules, not fun.
- **Being called a clone.** Lamp heads, the thread, and pictures that always show two players are our answer. Some buyers also avoid games with AI-made art, which Steam makes us declare.
- **The PC.** Eleven sudden restarts since 20 December, the last without Unity running, and no memory test result in Windows' records. Unity runs again since the user said the PC is safe ([decision 12](decisions.md)), but the cause was never found.
- **Combinations.** Weapons, outfits, abilities and four players multiply the testing. So each new item changes one rule, and one area is finished before the next begins.
