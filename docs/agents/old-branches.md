# Branches on `origin` that can be deleted

Checked on 2026-12-25 against `origin/next-playtest` (`51a58613`). **Nothing has been deleted:** the Producer reviews and deletes.

**Base and live branches intentionally excluded from deletion:** `origin/main` (`4422fd5c`), `origin/next-playtest` (`51a58613`), and `origin/docs/queue-1` (active queue branch). `origin/first-playable` is not merged into `next-playtest` and stays.

- **Section 1 — Wholly inside `origin/next-playtest`:** 282 branches (`git branch -r --merged origin/next-playtest`, excluding the 3 live/base branches above).
- **Section 2 — Unmerged `merge/*`, `check/*`, `count/*` whose code is already merged:** 28 branches (only temporary `tools/rules/breaks/*.toml` count files sit above their merge-base with `next-playtest`).
- **Total candidates to delete:** 310 branches.
- **Section 3 — Unmerged `merge/*`, `check/*`, `count/*` NOT to delete yet:** 14 branches (contain unmerged code or active counts).

## 1. Wholly inside `origin/next-playtest`

| Branch | Last commit | Why it can go |
|---|---|---|
| `origin/art/creatures-verdict` | `3a0ad221` | Wholly inside `next-playtest` (merged) — docs: the painted creatures judged; how a painting becomes game art; the Hill Ram as a test; families share moves only (decision 69) [skip ci] |
| `origin/art/first-minutes` | `68eb6a14` | Wholly inside `next-playtest` (merged) — docs: record the Workbench verdict and spacing for adjacent benches [skip ci] |
| `origin/art/first-world` | `622ec6c1` | Wholly inside `next-playtest` (merged) — docs: every picture for the first World has its PASS |
| `origin/art/four-lands` | `10d5f648` | Wholly inside `next-playtest` (merged) — docs: the new names of the Mobs in the look of the lands; the Snow Guard is a snowman (#64) [skip ci] |
| `origin/art/gulp-moves` | `596be28f` | Wholly inside `next-playtest` (merged) — art: Great-Uncle Gulp as one line through 16 points, a moving picture in plain colours; the writer of moving pictures on its own [skip ci] |
| `origin/art/hill-ram-master` | `8610ca69` | Wholly inside `next-playtest` (merged) — docs: where the orange pixels of the Hill Ram's master are [skip ci] |
| `origin/art/hill-ram-moves` | `8461afe9` | Wholly inside `next-playtest` (merged) — art: the Hill Ram trots, both horns glow, its acorns are seen [skip ci] |
| `origin/art/hill-ram-parts` | `de0a21b5` | Wholly inside `next-playtest` (merged) — art: painted earth with drawn grass is the ground I recommend; the painted tufts fail on narrow ledges [skip ci] |
| `origin/art/hill-ram-sheet-b` | `e46f3197` | Wholly inside `next-playtest` (merged) — art: sheet B of the Hill Ram has its PASS; the colour step; words for sheets A, C and D (decision 69) [skip ci] |
| `origin/art/lands-look` | `63e2a949` | Wholly inside `next-playtest` (merged) — docs: lands' look: the shared bodies of the table, the Lodger, the toads for later [skip ci] |
| `origin/art/masks` | `3f75031a` | Wholly inside `next-playtest` (merged) — docs: rules for the masks, flames and hands, danger colours in every land, and the Artist's list [skip ci] |
| `origin/art/masks-parts` | `1637b4b9` | Wholly inside `next-playtest` (0 commits of its own; branched before decision 74 hold) — Merge docs/queue-1: tickets for back walls (#89) and rooms (#90), and the queue [skip ci] |
| `origin/art/masks-sheet-1` | `65e6e77d` | Wholly inside `next-playtest` (merged) — art: Reed's fire without horns, Glim's mask no longer a hood [skip ci] |
| `origin/art/masks-sheet-2` | `9646344a` | Wholly inside `next-playtest` (merged) — art: heads, sheet 2: the raised fist in the swing and the open hand in the run are seen; where the thread's picture begins [skip ci] |
| `origin/art/masks-verdict-2` | `19e0726f` | Wholly inside `next-playtest` (merged) — art: pass sheet 2 and brief the Artist on motion, parts and displays [skip ci] |
| `origin/art/meadow-ground` | `36f939fa` | Wholly inside `next-playtest` (merged) — art: the Long Meadow's ground twice, to compare: day, dark with one lamp, without colour [skip ci] |
| `origin/art/meadow-paintings` | `3220868d` | Wholly inside `next-playtest` (merged) — art: record the final Meadow passes and placement tests [skip ci] |
| `origin/check/ground-red` | `20f2346e` | Wholly inside `next-playtest` (trial merge / check branch already landed) — test: silt, stream beds, rubble and ores of the larger World, not written yet (#73) [skip ci] |
| `origin/check/lands-merge` | `b2cfc264` | Wholly inside `next-playtest` (trial merge / check branch already landed) — Merge next-playtest into the lands of #66 |
| `origin/check/next-lost` | `112b2943` | Wholly inside `next-playtest` (trial merge / check branch already landed) — Merge fix/lost-while-told: whoever is lost while the Host speaks is let go at the next Tick [skip ci] |
| `origin/check/next-mobs` | `5b62a623` | Wholly inside `next-playtest` (trial merge / check branch already landed) — Merge feat/meadow-mobs: Hill Ram, Crowcoat and Chimney Mole, messages version 12 (#70) [skip ci] |
| `origin/check/next-mobs-2` | `09a4fdd6` | Wholly inside `next-playtest` (trial merge / check branch already landed) — Merge next-playtest into the trial merge of #70 [skip ci] |
| `origin/chore/await-producer-instructions` | `115bedce` | Wholly inside `next-playtest` (merged) — docs: the proof for the final commit 436032b, with the output of the fresh clone; only QA's last answer is open |
| `origin/chore/game-design-role` | `dacf1503` | Wholly inside `next-playtest` (merged) — docs: fit the first area rules to the room sheet |
| `origin/chore/project-design` | `3ab10b63` | Wholly inside `next-playtest` (merged) — fix: a Ghost is bright enough to be found, also in front of a pillar |
| `origin/design/game-ui-ux` | `fc39eca3` | Wholly inside `next-playtest` (merged) — feat: the beads of Light stand in groups that each pay for one heal |
| `origin/docs/2j-slice-0` | `2a501c0f` | Wholly inside `next-playtest` (merged) — docs: three things settled while building slice 0 of 2j [skip ci] |
| `origin/docs/after-first-run` | `4237bb35` | Wholly inside `next-playtest` (merged) — docs: all tests have run in Unity; how to run them again, what was found and what is still open (#13) |
| `origin/docs/audition-verdict` | `6a770be4` | Wholly inside `next-playtest` (merged) — docs: sort the 64 workshop pictures and rank the next Meadow paintings [skip ci] |
| `origin/docs/boss-rooms` | `2e7f9c2e` | Wholly inside `next-playtest` (merged) — docs: boss rooms, all 25, with what does not fit |
| `origin/docs/box-answers` | `5cdcac1f` | Wholly inside `next-playtest` (merged) — docs: the Grumpy Box and the Doorknocker in detail (#54) |
| `origin/docs/chamber-kinds` | `29aaaed3` | Wholly inside `next-playtest` (merged) — docs: the 19 kinds of chambers, as rules with examples (#73, places slice 5) [skip ci] |
| `origin/docs/check-falling-merge` | `32959551` | Wholly inside `next-playtest` (merged) — test: the entry for Blocks in objects follows the line that #53 changed (#47) |
| `origin/docs/colours-looked-at` | `6a179436` | Wholly inside `next-playtest` (merged) — docs: one rule for how dark a coat is drawn, and a Chalk that is not the thread's colour |
| `origin/docs/count-lands` | `a7c9659f` | Wholly inside `next-playtest` (merged) — docs: count lands, bosses, Mobs and weapons against Terraria's list [skip ci] |
| `origin/docs/count-lands-2` | `043c41a4` | Wholly inside `next-playtest` (merged) — docs: second verdict on the lands and creatures after mends [skip ci] |
| `origin/docs/coverage-2` | `775465a2` | Wholly inside `next-playtest` (merged) — docs: second round of Terraria coverage check against final sheets and roadmap |
| `origin/docs/coverage-round-4` | `f3bb80a1` | Wholly inside `next-playtest` (merged) — docs: coverage round 4, section 10, contradictions, and final summary |
| `origin/docs/coverage-round-5` | `476971ce` | Wholly inside `next-playtest` (merged) — docs: coverage, round 5: which lines carry the mark |
| `origin/docs/coverage-round-6` | `2c8db50a` | Wholly inside `next-playtest` (merged) — docs: coverage, round 6: 85 covered, 37 partly; the new gaps by kind and owner |
| `origin/docs/coverage-round-7` | `8386c62a` | Wholly inside `next-playtest` (merged) — docs: coverage, round 7: 112 covered, 10 partly; six new faults, and what waits for whom |
| `origin/docs/coverage-round-8` | `1e6560d5` | Wholly inside `next-playtest` (merged) — docs: coverage, round 8: 118 covered, 4 partly; seven new faults, and a heading whose links live on |
| `origin/docs/coverage-user-list` | `42df4ec0` | Wholly inside `next-playtest` (merged) — docs: add summary counts and role-grouped gap list to coverage-user-list.md |
| `origin/docs/creature-names` | `eeab7cbb` | Wholly inside `next-playtest` (merged) — docs: Mole Mitts becomes Dirty Fingernails, searched [skip ci] |
| `origin/docs/daylight-strength` | `d9fcdd32` | Wholly inside `next-playtest` (merged) — docs: how strongly daylight lights the ground in the Bright and the Dim (#60) |
| `origin/docs/downpipe-body` | `2a6cc175` | Wholly inside `next-playtest` (merged) — docs: the Downpipe can be hit 2 wide while it leans out; a Block in front of a mouth shuts it (#48) |
| `origin/docs/enough-for-four` | `d3ce3b29` | Wholly inside `next-playtest` (merged) — docs: enough for four players: plants grow again, flat stones are for each player once (#46, #51) |
| `origin/docs/filling-gaps` | `d94f5ae2` | Wholly inside `next-playtest` (merged) — docs: filling the gaps, part 2: every open row of the user's list, 25 harder bosses, the two questions |
| `origin/docs/find-each-other-screens` | `1c87eb17` | Wholly inside `next-playtest` (merged) — docs: arrows droop and pings name things by the Game Designer's rules (#55) |
| `origin/docs/finds-and-sources` | `a203602f` | Wholly inside `next-playtest` (merged) — docs: how far you see in a storm, what a screen is in Blocks, Dust Goggles in numbers, the Strongbox Walker's warning |
| `origin/docs/first-area-rooms` | `fd9b7510` | Wholly inside `next-playtest` (merged) — docs: fit the room sheet to the Game Designer's check |
| `origin/docs/first-weapons` | `7b87f4fd` | Wholly inside `next-playtest` (merged) — docs: the first nine weapons in buildable detail (#25) |
| `origin/docs/first-world-maker` | `2ed3c662` | Wholly inside `next-playtest` (merged) — docs: first World maker spec, sections 6 and 7 (#46) |
| `origin/docs/flames-from-step-3` | `6f5a1387` | Wholly inside `next-playtest` (merged) — docs: all twelve spare flames where a World of step 3 has them (fault 23, #17) |
| `origin/docs/gaps-applied` | `c62f2f95` | Wholly inside `next-playtest` (merged) — docs: the balance of the whole game, calculated by a script; boss health, groups, helpers and Big Sparks changed |
| `origin/docs/gear-and-growing` | `d86a9957` | Wholly inside `next-playtest` (merged) — docs: gear and growing, counts put right |
| `origin/docs/gear-screen` | `9e1e0331` | Wholly inside `next-playtest` (merged) — docs: the Shots row waits for Rope (#76) |
| `origin/docs/great-places` | `42f347fd` | Wholly inside `next-playtest` (merged) — docs: the Mother Lode's room, the Old Mine and the Great Cave; pipe mouths beside ledges (#73) [skip ci] |
| `origin/docs/group-places` | `fc4e938f` | Wholly inside `next-playtest` (merged) — docs: the boss places, a thing for a group in each land, the road shows its chambers, the Large World's order [skip ci] |
| `origin/docs/gulp-plot` | `59c2f7ec` | Wholly inside `next-playtest` (merged) — docs: Great-Uncle Gulp has swallowed the pond's cottage; his lamp beside the plot [skip ci] |
| `origin/docs/heads-measured` | `b20fbb6b` | Wholly inside `next-playtest` (merged) — docs: sheet 1 of the new heads passed; its measured heights in the rules [skip ci] |
| `origin/docs/held-things-light` | `11d683f6` | Wholly inside `next-playtest` (merged) — docs: what a Lantern Spirit holds, throws or shoots is shown as in the file (#43, #49) |
| `origin/docs/kettle-answers` | `2fd747e5` | Wholly inside `next-playtest` (merged) — docs: the Walking Kettle in detail (#56) [skip ci] |
| `origin/docs/lands` | `37e3e567` | Wholly inside `next-playtest` (merged) — docs: the Sand Gulp, exactly (#87) [skip ci] |
| `origin/docs/lands-fit` | `dcdf7f6b` | Wholly inside `next-playtest` (merged) — docs: the lands fit the three World sizes; the Long Meadow's ground (#64) |
| `origin/docs/lands-recipe` | `27ce2cbc` | Wholly inside `next-playtest` (merged) — docs: ticket drafts, the lands recipe (Q20) and falling sand (Q21) [skip ci] |
| `origin/docs/last-bosses` | `699e91ab` | Wholly inside `next-playtest` (merged) — docs: Clockwork Mole and Splash Can in the recipes |
| `origin/docs/last-gaps` | `ab143d21` | Wholly inside `next-playtest` (merged) — docs: the last gaps: eleven answers, twelve recipes, and six places where sheets disagreed |
| `origin/docs/last-names` | `5b13b841` | Wholly inside `next-playtest` (merged) — docs: say which chests the found looks come from |
| `origin/docs/last-numbers` | `c41f2f50` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into docs/last-numbers |
| `origin/docs/last-seeds` | `915a81c1` | Wholly inside `next-playtest` (merged) — docs: seeds, what the maker cannot do yet, and doubts (#17) |
| `origin/docs/last-three` | `5a72d43c` | Wholly inside `next-playtest` (merged) — docs: the last three mini bosses in numbers, the price of Mob statues |
| `origin/docs/living-world` | `c6167b95` | Wholly inside `next-playtest` (merged) — docs: living World, part 7, seeds (#17) |
| `origin/docs/lode-and-run` | `6e17b009` | Wholly inside `next-playtest` (merged) — docs: ordinary stone for the Mother Lode, packed sand for Neverback's run [skip ci] |
| `origin/docs/low-note-listens` | `dd55ca1f` | Wholly inside `next-playtest` (merged) — docs: the Low Note listens along the middle of the body, also when it runs in the floor (#53) |
| `origin/docs/machines-and-building` | `aff94541` | Wholly inside `next-playtest` (merged) — docs: machines and building, part 8, fishing, plants and animals (#17) |
| `origin/docs/maker-round-2` | `08c9dfc8` | Wholly inside `next-playtest` (merged) — docs: Ember ore, the second Library, 12 spare flames (#17) |
| `origin/docs/meadow-ticket` | `4c0d3d41` | Wholly inside `next-playtest` (merged) — docs: the pond green follows Great-Uncle Gulp's place in boss-fights.md |
| `origin/docs/mill-tree` | `760c2797` | Wholly inside `next-playtest` (merged) — docs: the mill, the dead tree and the small things of the Long Meadow drawn (#72) [skip ci] |
| `origin/docs/mob-answers` | `69f44d65` | Wholly inside `next-playtest` (merged) — docs: answers for #48: how large every Mob is, gaps, near, where and how often a Mob comes, standing still, pipe mouths |
| `origin/docs/mob-answers-2` | `29a99bee` | Wholly inside `next-playtest` (merged) — docs: how the Silt Diver, the Moth Lamp and the Button Thief behave, in numbers (#52) |
| `origin/docs/mob-sizes` | `63dc6902` | Wholly inside `next-playtest` (merged) — docs: the Button Thief's body is 1.5 high, as drawn; what of the Thief, the Diver and the Moth Lamp can be hit (#52) |
| `origin/docs/more-bosses` | `cde100e8` | Wholly inside `next-playtest` (merged) — docs: waking things made only from materials that exist |
| `origin/docs/names-nine` | `d4289585` | Wholly inside `next-playtest` (merged) — docs: names, ninth round: the record; Flag Bearer and Planet furniture |
| `origin/docs/names-round-9` | `eeb5b008` | Wholly inside `next-playtest` (merged) — Merge origin/next-playtest into docs/names-round-9: words follow decision 63 |
| `origin/docs/names-step-2` | `2344a68e` | Wholly inside `next-playtest` (merged) — docs: check step 2 names in names-checked.md [skip ci] |
| `origin/docs/names-three` | `ba298f1d` | Wholly inside `next-playtest` (merged) — docs: seven better names in the gear and screens sheets (#17) |
| `origin/docs/names-two` | `57a36220` | Wholly inside `next-playtest` (merged) — docs: the new names in our words, places checked, one list of Firsts (#17) |
| `origin/docs/old-hush-answers` | `950ae97c` | Wholly inside `next-playtest` (merged) — docs: Old Hush among Blocks: what breaks, leaving, losing, how many count, his cards (#50) |
| `origin/docs/old-worlds` | `252becfe` | Wholly inside `next-playtest` (merged) — docs: an old World never lacks what the main road needs; 10 rare finds placed |
| `origin/docs/one-light-formula` | `83047159` | Wholly inside `next-playtest` (merged) — docs: one formula for how bright a picture is shown, with an example to test against (#43, #60) |
| `origin/docs/people-and-firsts` | `520d50ca` | Wholly inside `next-playtest` (merged) — docs: people, part 7, names checked, contradictions and doubts (#17) |
| `origin/docs/ping-answers` | `7f7b3146` | Wholly inside `next-playtest` (merged) — docs: arrows and pings in detail (#55) |
| `origin/docs/ping-ten-seconds` | `4aca58cf` | Wholly inside `next-playtest` (merged) — docs: a ping never lasts longer than 10 seconds (#55) |
| `origin/docs/places-two` | `703aa611` | Wholly inside `next-playtest` (merged) — docs: places, two sentences made plain (#17) |
| `origin/docs/plan-biomes` | `e12c1ee5` | Wholly inside `next-playtest` (merged) — docs: fit the Districts to the Game Designer's boss check |
| `origin/docs/proposal-art-director` | `a0fffdc4` | Wholly inside `next-playtest` (merged) — docs: shorten the Art Director's answer to 700 words |
| `origin/docs/proposal-game-designer` | `d39c02a3` | Wholly inside `next-playtest` (merged) — docs: the Game Designer's view of the Terraria proposal |
| `origin/docs/proposal-level-designer` | `0b190006` | Wholly inside `next-playtest` (merged) — docs: the Level Designer's answer on the Terraria proposal |
| `origin/docs/proposal-marketing` | `6cde7479` | Wholly inside `next-playtest` (merged) — docs: add marketing evaluation of Terraria proposal |
| `origin/docs/research-terraria-fighting` | `4acf2dba` | Wholly inside `next-playtest` (merged) — docs(research): add Part 8 (combat QoL) and Top 10 synthesis to terraria-fighting |
| `origin/docs/research-terraria-world` | `8e20fefc` | Wholly inside `next-playtest` (merged) — docs(research): add Terraria Parts 9-10 and top 10 priorities |
| `origin/docs/room-answers` | `77f9a5c3` | Wholly inside `next-playtest` (merged) — docs: Old Hush without his Clapper, two gaps for Slam and Toll, hooks that let go at the Keeper |
| `origin/docs/round-7-answers` | `cbb92b71` | Wholly inside `next-playtest` (merged) — docs: 10 rare finds in every Small World, counted apart from flames and wicks |
| `origin/docs/round-8-answers` | `6d0cb805` | Wholly inside `next-playtest` (merged) — Merge next-playtest |
| `origin/docs/round-8-places` | `cc2e5b14` | Wholly inside `next-playtest` (merged) — Merge next-playtest into docs/round-8-places |
| `origin/docs/sandbox-agree` | `6e1d7d03` | Wholly inside `next-playtest` (merged) — docs: the sheets agree again on twelve points, and no waking item can run out (#23, #32) |
| `origin/docs/sandbox-bosses` | `b5c7d715` | Wholly inside `next-playtest` (merged) — docs: bosses for a World that can be dug, and all their weapons (#30) |
| `origin/docs/sandbox-coverage` | `f3df4420` | Wholly inside `next-playtest` (merged) — docs(sandbox): add Terraria feature coverage audit (#31) and fix reforge lock duration |
| `origin/docs/sandbox-crafting` | `a5c94e2e` | Wholly inside `next-playtest` (merged) — docs: jars, the Games Post and the bundle in the crafting sheet (#32) |
| `origin/docs/sandbox-design` | `58a48d0f` | Wholly inside `next-playtest` (merged) — docs: rewrite the design for the sandbox, with new glossary words (#18) |
| `origin/docs/sandbox-events` | `4d9afc58` | Wholly inside `next-playtest` (merged) — docs: second evil, moon dial, first-step fixes and special seeds (#33) |
| `origin/docs/sandbox-liquids` | `e0e07edd` | Wholly inside `next-playtest` (merged) — docs: the four liquids, air, carrying and their cost online (#34) |
| `origin/docs/sandbox-look` | `ebe38397` | Wholly inside `next-playtest` (merged) — docs: warnings pass on every ground; how Blocks look is complete (#22) |
| `origin/docs/sandbox-mobs` | `95b8a99a` | Wholly inside `next-playtest` (merged) — docs: match each Mob's armour piece to its set's stage (#29) |
| `origin/docs/sandbox-modes` | `52f5a44b` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into docs/sandbox-modes |
| `origin/docs/sandbox-names` | `ed1708ae` | Wholly inside `next-playtest` (merged) — docs: our words page and the glossary follow the renaming (#23) |
| `origin/docs/sandbox-tech` | `35044916` | Wholly inside `next-playtest` (merged) — docs: how the World of Blocks is built (#21) |
| `origin/docs/sandbox-ui` | `5fba60c8` | Wholly inside `next-playtest` (merged) — docs: buttons, screens and comfort for the sandbox (#24) |
| `origin/docs/sandbox-ui-2` | `9f76711e` | Wholly inside `next-playtest` (merged) — docs: pings, the Long Thread, modes, effects and QA's list on screen (#24) |
| `origin/docs/sandbox-weapons` | `18f00418` | Wholly inside `next-playtest` (merged) — docs: fit weapons and drops to the World sheet, add finds and picks (#19) |
| `origin/docs/sandbox-words` | `17610704` | Wholly inside `next-playtest` (merged) — docs: say how the names were checked, with the full results (#23) |
| `origin/docs/sandbox-world` | `f36e05f8` | Wholly inside `next-playtest` (merged) — docs: say the Belfry is drawn small (#20) |
| `origin/docs/screens-two` | `cd88167d` | Wholly inside `next-playtest` (merged) — docs: second screen sheet done, with a check of its keys, places and sketches (#17) |
| `origin/docs/server-plan` | `5bf92a54` | Wholly inside `next-playtest` (merged) — docs: the server program on paper: what it is, how it runs, how a sleeping one is found |
| `origin/docs/side-drawings` | `d0713134` | Wholly inside `next-playtest` (merged) — docs: where the maker strews firs, cacti and herbs, with a count of the worst World [skip ci] |
| `origin/docs/signposts` | `5c859a3b` | Wholly inside `next-playtest` (merged) — docs: a signpost at each border of the Meadow; hooks up the White Stair for the Reel [skip ci] |
| `origin/docs/silksong-style` | `eeb8c80c` | Wholly inside `next-playtest` (merged) — docs: brief the single Meadow trial in daylight and lamplight [skip ci] |
| `origin/docs/slot-names` | `23ad5b57` | Wholly inside `next-playtest` (merged) — docs: six new names for small lights, Reels and what lasts for good; the words of the Gear page (#76) [skip ci] |
| `origin/docs/sound-verdict` | `4558cd3d` | Wholly inside `next-playtest` (merged) — docs: the Game Director's verdict on the sounds of steps 1 and 2 [skip ci] |
| `origin/docs/step-2-answers` | `62a3c8a9` | Wholly inside `next-playtest` (merged) — docs: the Reel: one flight to a Block until you land, and the hop carries you over the edge |
| `origin/docs/step-2-tickets` | `ee628949` | Wholly inside `next-playtest` (merged) — docs: a draft of step 2, its spec and its tickets |
| `origin/docs/street-level` | `03b767dc` | Wholly inside `next-playtest` (merged) — docs: street places of the Small World stand level with the street |
| `origin/docs/thread-answers` | `178629d1` | Wholly inside `next-playtest` (merged) — docs: answers for #40: which Block the thread takes, and never the floor without exact aim |
| `origin/docs/three-lands` | `773fc515` | Wholly inside `next-playtest` (merged) — docs: the near way down is columns 360 to 379, as #72 built it [skip ci] |
| `origin/docs/torn-holes` | `85eee76f` | Wholly inside `next-playtest` (merged) — docs: one torn hole in the back wall of each large chamber, as step 34 (decision 65) |
| `origin/docs/torn-holes-edges` | `28839a9a` | Wholly inside `next-playtest` (merged) — docs: no straight side of a torn hole is longer than 2 Blocks (step 34, C61) |
| `origin/docs/two-lights-meet` | `2796cf05` | Wholly inside `next-playtest` (merged) — docs: platforms and house boards count as brown in the dark (#43) |
| `origin/docs/view-behind` | `13ec5715` | Wholly inside `next-playtest` (merged) — docs: the view behind the World, its layers, sizes and a test picture |
| `origin/docs/view-behind-answers` | `0c3ca4c1` | Wholly inside `next-playtest` (merged) — docs: the view behind: city from the daylight row, the camera height it is measured from, wide screens |
| `origin/docs/view-clock-and-cave` | `4005dc77` | Wholly inside `next-playtest` (merged) — docs: the clock's face in the Dim, and the far cave as tall pillars instead of a net (#60) |
| `origin/docs/weapon-answers` | `17dd8605` | Wholly inside `next-playtest` (merged) — docs: answers for #49: the beat's judged press, holding, dash, platforms, stuck flames, time steps |
| `origin/docs/weapon-answers-2` | `7aac7624` | Wholly inside `next-playtest` (merged) — docs: the Street Lamp, Nine Skips and the Low Note in detail (#53) |
| `origin/docs/weapons-by-step` | `282f682f` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into docs/weapons-by-step |
| `origin/docs/words-find-each-other` | `4768d830` | Wholly inside `next-playtest` (merged) — docs: words of step 1 for arrows, pings and the two lists (#55) |
| `origin/docs/words-gaps` | `a440a899` | Wholly inside `next-playtest` (merged) — docs: names of seeds and celebrations, events of the seasons, the thank-you (#23) |
| `origin/docs/words-step-2` | `83a232c3` | Wholly inside `next-playtest` (merged) — docs: the 11 lines the Game Designer sent back, and names as the code spells them [skip ci] |
| `origin/docs/words-weapons` | `52a839b5` | Wholly inside `next-playtest` (merged) — docs: four weapons and five Accessories, names checked (#23) |
| `origin/docs/world-800` | `846c7595` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into docs/world-800 |
| `origin/docs/world-gaps` | `67cebf12` | Wholly inside `next-playtest` (merged) — docs: small events, locked chests, seeds, machine edges, celebrations and slopes (#31) |
| `origin/feat/areas-on-gulp` | `982b438c` | Wholly inside `next-playtest` (merged) — Merge feat/gulp into the larger World (#73, #69) [skip ci] |
| `origin/feat/bag-rules` | `048ec11f` | Wholly inside `next-playtest` (merged) — fix: reading a bag no longer counts joins twice; 32 parts in all already bounds it (#44) |
| `origin/feat/big-spark` | `2784cfc3` | Wholly inside `next-playtest` (merged) — Merge next-playtest: Soft Landing, Stay There, the Porch Light (#79) |
| `origin/feat/block-table` | `20279349` | Wholly inside `next-playtest` (merged) — refactor: the messages ask the Block table which kinds there are (#65) |
| `origin/feat/boss-parts` | `23812381` | Wholly inside `next-playtest` (merged) — A boss with several parts: everybody hears of them, and a hit says which one it is on (#74) [skip ci] |
| `origin/feat/boss-threads` | `467cf2d6` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/boss-threads (#74) [skip ci] |
| `origin/feat/bright-and-dim` | `e7dd9cf7` | Wholly inside `next-playtest` (merged) — test: the entries of the beds move into the clock's list (2A) |
| `origin/feat/brow-plate` | `c028320e` | Wholly inside `next-playtest` (merged) — Merge branch 'feat/reel' into feat/brow-plate |
| `origin/feat/burning` | `648c1192` | Wholly inside `next-playtest` (merged) — test: a planted mistake of Burning that compiles (#82) [skip ci] |
| `origin/feat/button-mice` | `e822c58b` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/button-mice: Great-Uncle Gulp's other four weapons and the Owlet |
| `origin/feat/chamber-kinds` | `71cdff19` | Wholly inside `next-playtest` (merged) — The border test leaves out what a chamber of the side lands puts in itself (#73) |
| `origin/feat/check-without-unity` | `6e640af7` | Wholly inside `next-playtest` (merged) — feat: check.py reads pictures and sounds to the end and refuses text with zero bytes |
| `origin/feat/city-chambers` | `ddfed34f` | Wholly inside `next-playtest` (merged) — test: the Cellars come to every slot of the City without a way down [skip ci] |
| `origin/feat/city-checks` | `7a05717b` | Wholly inside `next-playtest` (merged) — fix: two questions of the checks that no World could ever fail (#73) [skip ci] |
| `origin/feat/city-finds` | `f6ebafdf` | Wholly inside `next-playtest` (merged) — test: the chest under the near way down goes elsewhere where a den's is too near (#73) [skip ci] |
| `origin/feat/city-ground` | `3f36945f` | Wholly inside `next-playtest` (merged) — test: two planted mistakes that only cost tries, not Blocks, are gone (#73) [skip ci] |
| `origin/feat/compose-game-audio` | `c51a4ce2` | Wholly inside `next-playtest` (merged) — refactor: the win is heard only through GameSound; the last old sound code and settings are gone |
| `origin/feat/craft-rules` | `e6d6213f` | Wholly inside `next-playtest` (merged) — test: take the rules of QA's findings out once each (#45) |
| `origin/feat/dig-rules` | `e5c27e73` | Wholly inside `next-playtest` (merged) — Merge origin/next-playtest into feat/dig-rules (#41) |
| `origin/feat/dim-little-by-little` | `c0df7bdf` | Wholly inside `next-playtest` (merged) — test: two old break entries whose lines the Dim changed are in dim-falls now (#67) [skip ci] |
| `origin/feat/downpipe-body` | `d223e836` | Wholly inside `next-playtest` (merged) — test: the list follows the Downpipe's longer body (#48) |
| `origin/feat/fall-messages` | `030ee17c` | Wholly inside `next-playtest` (merged) — test: the last gaps in falling's planted mistakes (#47) [skip ci] |
| `origin/feat/falling-ground` | `87947146` | Wholly inside `next-playtest` (merged) — test: what falls on another never comes to lie under it (#75) |
| `origin/feat/falling-rules` | `7b930c4d` | Wholly inside `next-playtest` (merged) — test: what the lists missed: a second theft, more than a full place owed, a shut door over a room, and a room that has not arrived (#47, #51) |
| `origin/feat/fight-messages` | `8860caae` | Wholly inside `next-playtest` (merged) — test: two planted mistakes of #61 compile now, so they are counted [skip ci] |
| `origin/feat/find-each-other` | `1d93122f` | Wholly inside `next-playtest` (merged) — test: the list that takes each rule of #55 out once |
| `origin/feat/find-rules` | `6bd14b21` | Wholly inside `next-playtest` (merged) — test: the eleventh flame is one that was not taken before (#51) |
| `origin/feat/flying-mobs` | `7ecf757c` | Wholly inside `next-playtest` (merged) — The Owlet's down and its Round Eyes come from the meadow's chests too (#71) |
| `origin/feat/four-players` | `6201ae66` | Wholly inside `next-playtest` (merged) — test: glowbuds grow while no lampcap is missing, and the other way round (#62) |
| `origin/feat/game-items` | `4cba26e9` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/game-items: his fight is saved (#76) |
| `origin/feat/gameplay-programming` | `0fcbce03` | Wholly inside `next-playtest` (merged) — fix: the pause menu is in front of the fade after a loss and drops waiting presses; turning camera shake off ends a running shake (compiles, not run) |
| `origin/feat/give-health` | `795c000e` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/give-health: armour and the Rest potion (#74) [skip ci] |
| `origin/feat/great-places` | `4a3e57ee` | Wholly inside `next-playtest` (merged) — tool: a run stopped before its tests began shows nothing |
| `origin/feat/gulp` | `1b853ffe` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/gulp: Old Hush and the Mobs' attacks are in, messages are version 6 (#69) [skip ci] |
| `origin/feat/hush-messages` | `9c116050` | Wholly inside `next-playtest` (merged) — Merge next-playtest into the messages of Old Hush (#63) [skip ci] |
| `origin/feat/hush-rules` | `2aab3de4` | Wholly inside `next-playtest` (merged) — test: a shove beside a wave misses it (#50) |
| `origin/feat/kettle-messages` | `2f4df28d` | Wholly inside `next-playtest` (merged) — Merge next-playtest into the Kettle's messages: Great-Uncle Gulp's fight (#56, #74) [skip ci] |
| `origin/feat/kettle-on-gulp` | `4c253bb9` | Wholly inside `next-playtest` (merged) — test: the blow of a part joined to the Kettle's baton does not send it (#56) [skip ci] |
| `origin/feat/kettle-rules` | `af83c555` | Wholly inside `next-playtest` (merged) — fix: no steam to a Ghost, a pull-out's kick takes the lamp up, a dead stone kicks nothing (#56) |
| `origin/feat/land-blocks` | `efb08ec5` | Wholly inside `next-playtest` (merged) — test: an unknown land is the first number without one (#81) [skip ci] |
| `origin/feat/lands-hold` | `10cf8c52` | Wholly inside `next-playtest` (merged) — test: six planted mistakes of the lands that nobody noticed (#73, #81) |
| `origin/feat/lands-in` | `29868184` | Wholly inside `next-playtest` (merged) — fix: undercut sand falls when what held it is taken (#75, #73) |
| `origin/feat/light-rules` | `91f5c7c7` | Wholly inside `next-playtest` (merged) — tools: the list drops the two changes to the line that is gone (#43) |
| `origin/feat/little-bridge` | `0ce1cd9c` | Wholly inside `next-playtest` (merged) — Merge feat/little-uncle into feat/little-bridge: tests for four gaps (#74) |
| `origin/feat/little-uncle` | `c783f3b0` | Wholly inside `next-playtest` (merged) — tool: two planted mistakes follow the baton's one condition (#74) [skip ci] |
| `origin/feat/loose-end` | `d5688d2e` | Wholly inside `next-playtest` (merged) — Join next-playtest at version 32 with both lands' combat, chests and approved Loose End rules (#87) |
| `origin/feat/loose-ground` | `6120e498` | Wholly inside `next-playtest` (merged) — test: the two entries about Rubble's line have its new text (#75) |
| `origin/feat/maker-areas` | `f9b7bc5e` | Wholly inside `next-playtest` (merged) — test: meadow soil is Block 12 (#73) |
| `origin/feat/meadow-burrows` | `f4336b99` | Wholly inside `next-playtest` (merged) — test: stairs end in a burrow and never below it, a flat burrow is noticed (#72) [skip ci] |
| `origin/feat/meadow-ground` | `2e39a77f` | Wholly inside `next-playtest` (merged) — fix: a long flat of the Meadow holds several stretches for Mobs (#72) |
| `origin/feat/meadow-mobs` | `0f42fbfa` | Wholly inside `next-playtest` (merged) — test: a Mob that has walked and stands says nothing more, and is told when it goes back (#70) [skip ci] |
| `origin/feat/meadow-places` | `e6164ca6` | Wholly inside `next-playtest` (merged) — feat: the empty plot, the lamp nobody has lit and two signposts in the Long Meadow (#72, slice 3b) [skip ci] |
| `origin/feat/meadow-stretches` | `ea1f8bf2` | Wholly inside `next-playtest` (merged) — fix: between the start and the Belfry the stall plot touches the Belfry (#72) |
| `origin/feat/meadow-trees` | `dcb044cf` | Wholly inside `next-playtest` (merged) — test: the way up to an oak's hook is open, trees are 5 to 8 high and keep away from both sides of the dark wood (#72) [skip ci] |
| `origin/feat/mob-attacks` | `3e7eff4c` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/mob-attacks: the lands fit the Worlds [skip ci] |
| `origin/feat/mob-rules` | `865ab67b` | Wholly inside `next-playtest` (merged) — merge: next-playtest into feat/mob-rules (#48) |
| `origin/feat/mob-rules-2` | `08ae76ee` | Wholly inside `next-playtest` (merged) — test: the small list has run; it goes again (#52) |
| `origin/feat/pause-menu-settings` | `388d682d` | Wholly inside `next-playtest` (merged) — feat: pause menu with Controls and Settings, and Settings on the start screen |
| `origin/feat/pegs-cellar` | `f202fcc7` | Wholly inside `next-playtest` (merged) — Merge feat/city-chambers into feat/pegs-cellar [skip ci] |
| `origin/feat/pond-stick` | `4922290a` | Wholly inside `next-playtest` (merged) — Merge feat/ten-drops into feat/pond-stick: the mended count of planted mistakes (#74) [skip ci] |
| `origin/feat/porch-light` | `484b0c2e` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/porch-light: Soft Landing and Stay There |
| `origin/feat/reel` | `bfc41cbe` | Wholly inside `next-playtest` (merged) — The Reel: a message that did nothing is gone; the lamp takes the table's place on every PC (#86) |
| `origin/feat/rest-potion` | `8d8e5057` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into feat/rest-potion |
| `origin/feat/sand-gulp` | `c00be50a` | Wholly inside `next-playtest` (merged) — Join the side lands and Still Coming to the Sand Gulp and keep both lands' chest lists (#87) |
| `origin/feat/save-in-pieces` | `db5a17c2` | Wholly inside `next-playtest` (merged) — test: two gaps in the list for the choosing screen (#42) |
| `origin/feat/save-rules` | `83138c79` | Wholly inside `next-playtest` (merged) — test: three gaps in saving that the list found (#42) |
| `origin/feat/save-uncle` | `a53248e0` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/save-uncle: Boss Parts (#74) [skip ci] |
| `origin/feat/saved-finds` | `2e9fe21b` | Wholly inside `next-playtest` (merged) — feat: what a Button Thief holds is owed to its owner all the while, so it is saved with them (#51, #52) |
| `origin/feat/send-world` | `b143b4f3` | Wholly inside `next-playtest` (merged) — tool: a change in the list of sending that compiles again (#39) |
| `origin/feat/side-ground` | `ca5868f9` | Wholly inside `next-playtest` (merged) — test: a side land may have a little less stone than 1 in 25 (#73) [skip ci] |
| `origin/feat/side-layout` | `934632cc` | Wholly inside `next-playtest` (merged) — test: the seed chooses the ways down, whatever the order (#73) [skip ci] |
| `origin/feat/side-pieces` | `a82419b7` | Wholly inside `next-playtest` (merged) — The list meadow-ground fits again, and what was decided for the drawn pieces [skip ci] |
| `origin/feat/side-plants` | `df5ff0f8` | Wholly inside `next-playtest` (merged) — Four older tests know the side lands: their trees, herbs and pots, and the last step of the stairs (#73, #81) |
| `origin/feat/side-roads` | `f771b89e` | Wholly inside `next-playtest` (merged) — test: chance may leave only a few pots in the burrows (#73) [skip ci] |
| `origin/feat/sleepy-bells` | `df559fcb` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/sleepy-bells: the Big Spark |
| `origin/feat/soft-landing` | `91d53c21` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/soft-landing: gifts, boat, falling ground and #83; new message numbers (#74) [skip ci] |
| `origin/feat/stay-there` | `6d3cb7e2` | Wholly inside `next-playtest` (merged) — Merge feat/soft-landing into feat/stay-there: next-playtest with #83; random messages of every kind (#74) [skip ci] |
| `origin/feat/take-from-the-world` | `bd51c63d` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into feat/take-from-the-world |
| `origin/feat/ten-drops` | `3207dd54` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/ten-drops: the mended count of planted mistakes (#74) [skip ci] |
| `origin/feat/thread-messages` | `46660bfb` | Wholly inside `next-playtest` (merged) — test: a lamp post is held by its top, and a thread on something unknown is no ending (#63) [skip ci] |
| `origin/feat/thread-on-blocks` | `a1f728ab` | Wholly inside `next-playtest` (merged) — test: with the mouse a floor may be taken, so ask without one (#40) |
| `origin/feat/uncle-attacks` | `e453387b` | Wholly inside `next-playtest` (merged) — test: the second player stands nearer to the third little uncle (#74) [skip ci] |
| `origin/feat/uncle-boat` | `bc9a25ab` | Wholly inside `next-playtest` (merged) — test: the tree does not stand aside in a hole that is still to be filled; one check for free room (#74) [skip ci] |
| `origin/feat/uncle-gifts` | `ff5c6b4b` | Wholly inside `next-playtest` (merged) — Merge check/next-mobs-2 into feat/uncle-gifts: #70, Armour and health (#74) [skip ci] |
| `origin/feat/uncle-place` | `54b6a447` | Wholly inside `next-playtest` (merged) — fix: what QA found in Great-Uncle Gulp's place (#74) [skip ci] |
| `origin/feat/uncle-rooted` | `f657d8d6` | Wholly inside `next-playtest` (merged) — feat: when a garden wall turns Great-Uncle Gulp round, he spits next (#74) [skip ci] |
| `origin/feat/uncle-shapes` | `6db4aac0` | Wholly inside `next-playtest` (merged) — test: Great-Uncle Gulp's water runs through a row of Platforms (#74) [skip ci] |
| `origin/feat/uncle-slurp` | `7b626bf7` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/uncle-slurp: falling and the weapons meet Great-Uncle Gulp (#74) [skip ci] |
| `origin/feat/uncle-things` | `22af32aa` | Wholly inside `next-playtest` (merged) — fix: what QA found in Great-Uncle Gulp (#74) [skip ci] |
| `origin/feat/view-behind` | `08bbb7ae` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/view-behind |
| `origin/feat/visits` | `c23d9a65` | Wholly inside `next-playtest` (merged) — feat: the same Saves refuse everybody while a Saver works (#42) |
| `origin/feat/weapon-messages` | `b5b0ac33` | Wholly inside `next-playtest` (merged) — test: the Host sees where the attacker runs (#63) [skip ci] |
| `origin/feat/weapon-rules` | `9de16d07` | Wholly inside `next-playtest` (merged) — fix: QA's six findings on the first weapons (#49) |
| `origin/feat/weapon-rules-2` | `2455cf96` | Wholly inside `next-playtest` (merged) — test: read how far the Low Note listens from words that the sheet keeps (#53) |
| `origin/feat/weapon-rules-3` | `70cd122b` | Wholly inside `next-playtest` (merged) — Merge remote-tracking branch 'origin/next-playtest' into feat/weapon-rules-3 |
| `origin/feat/weapons-on-kettle` | `d14d5890` | Wholly inside `next-playtest` (merged) — Merge next-playtest into the weapons (#63, #56, #69) [skip ci] |
| `origin/feat/which-land` | `333783b8` | Wholly inside `next-playtest` (merged) — test: a file of the sixth version, the lands' break list, and two tests that laid their snow too low (#66) |
| `origin/feat/whitewood-balls` | `9585fe15` | Wholly inside `next-playtest` (merged) — test: a ball has no parts, and the sheet's newer sentence about when Still Coming throws (#85) |
| `origin/feat/whitewood-beetle` | `68abfba7` | Wholly inside `next-playtest` (merged) — test: also sixteen kinds of Mobs stand near enough to be heard of (#85) |
| `origin/feat/whitewood-breaths` | `9ff4a3a3` | Wholly inside `next-playtest` (merged) — Merge feat/whitewood-balls into feat/whitewood-breaths |
| `origin/feat/whitewood-coats` | `40f9866b` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/whitewood-coats: the sheet of the Sleepy Bells |
| `origin/feat/whitewood-ice` | `d2f61072` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/whitewood-ice |
| `origin/feat/world-lock` | `7d8ba3b9` | Wholly inside `next-playtest` (merged) — tool: the list for saves follows a rule that moved to PackedRecord (#42) |
| `origin/feat/world-maker` | `3bb66d91` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/world-maker: crafting and visits; number 2 of what a file may hold is one entry (#46) |
| `origin/feat/world-messages` | `1d695816` | Wholly inside `next-playtest` (merged) — test: the list for what Host and Guest say to each other, and its bytes measured on GitHub (#61) |
| `origin/feat/world-objects` | `b374c8ff` | Wholly inside `next-playtest` (merged) — Merge next-playtest into feat/world-objects: a Downpipe that leans out keeps Blocks from its mouth (#59) |
| `origin/feat/world-rules` | `6062149d` | Wholly inside `next-playtest` (merged) — fix: no Chunk outside the World is packed, no sickness that does not exist, no World too big; a test for each rule (#58) |
| `origin/fix/box-notes` | `0f6471a0` | Wholly inside `next-playtest` (merged) — Merge next-playtest into fix/box-notes; the Doorknocker shares KnownKinds 3 with the lands (#54, #66) [skip ci] |
| `origin/fix/find-each-other-notes` | `1443dae7` | Wholly inside `next-playtest` (merged) — test: the entries of QA's three notes move into the real lists (#55) |
| `origin/fix/hush-notes` | `b708b352` | Wholly inside `next-playtest` (merged) — test: the breaks of QA's three notes are in Old Hush's list (#50) |
| `origin/fix/lost-while-told` | `430d95aa` | Wholly inside `next-playtest` (merged) — refactor: what is worn needs no guard of its own for whoever is lost: the Host lets go of them with the next step (#76) |
| `origin/fix/pond-empty-plot` | `14f97eca` | Wholly inside `next-playtest` (merged) — fix: the empty plot does not take the shape of a Pond on a Stick, nor hide the ground under it |
| `origin/fix/steady-memory-test` | `a85af4a7` | Wholly inside `next-playtest` (merged) — test: two planted mistakes about the memory of a save [skip ci] |
| `origin/merge/balls` | `e191a917` | Wholly inside `next-playtest` (merge branch already landed) — Merge feat/whitewood-balls: Still Coming (#85, slice 2), joined with the Button Mice; Messages.Version 30 |
| `origin/merge/beetle` | `2a138ed7` | Wholly inside `next-playtest` (merge branch already landed) — fix: the glass of a Summer Beetle is told with every other loose thing, not once more (#85) |
| `origin/merge/breaths` | `ec94ad7a` | Wholly inside `next-playtest` (merge branch already landed) — Merge feat/whitewood-breaths with the side lands: Nine Breaths; white hide in the Whitewood's pots, Hold Your Breath in its chests; messages version 31 (#85) |
| `origin/merge/button-mice` | `4567ce85` | Wholly inside `next-playtest` (merge branch already landed) — Button Mice: the body at the eighth bite, whatever comes with it (#84) |
| `origin/merge/four-weapons` | `5a533140` | Wholly inside `next-playtest` (merge branch already landed) — Merge feat/little-bridge: Great-Uncle Gulp's other four weapons, Ten Drops, Pond on a Stick, Little Uncle and Little Bridge (#74); Messages.Version 28 |
| `origin/merge/ice` | `1dd1a3b6` | Wholly inside `next-playtest` (merge branch already landed) — The Summer Beetle melts clear ice (#85), joined with the Sand Gulp and the Loose End |
| `origin/merge/lands` | `3e088aff` | Wholly inside `next-playtest` (merge branch already landed) — Merge next-playtest into the lands [skip ci] |
| `origin/merge/loose-end` | `a1012642` | Wholly inside `next-playtest` (merge branch already landed) — Messages version 34: the Sand Gulp and the Loose End (#87) |
| `origin/merge/reel` | `b8567501` | Wholly inside `next-playtest` (merge branch already landed) — Messages version 33: the Reel |
| `origin/merge/seven-coats` | `476c058c` | Wholly inside `next-playtest` (merge branch already landed) — Little Uncle asks a Mob for its room as Seven Coats does (#85) |
| `origin/test/first-run` | `b4627e82` | Wholly inside `next-playtest` (merged) — test: the Bell's drawing order is read from its prefab, so the test also works on its own |
| `origin/test/safe-waits` | `8f91b557` | Wholly inside `next-playtest` (merged) — test: a warning is judged by the time its picture was drawn at |
| `origin/test/stricter-two` | `06a98e90` | Wholly inside `next-playtest` (merged) — test: hooks are checked behind the living Bell, and a swing must turn the figure within one frame |
| `origin/tool/break-rules` | `25c6d289` | Wholly inside `next-playtest` (merged) — feat: hard stone and cold iron ore are Items; the list and two tests for digging (#41, #44) |
| `origin/tool/even-parts` | `a0ddb4bf` | Wholly inside `next-playtest` (merged) — tool: a run stopped before its tests began shows nothing |
| `origin/tool/memory-limit` | `710e70e7` | Wholly inside `next-playtest` (merged) — tool: a test that takes memory for ever fails, and not GitHub's machine |
| `origin/tool/recipe-check` | `c6620374` | Wholly inside `next-playtest` (merged) — tool: small events of the Biomes are not World Events (#13 first) |
| `origin/tool/rules-turns` | `a1787278` | Wholly inside `next-playtest` (merged) — tool: heavy runs take turns and let the PC rest; what a power cut leaves blocks nobody |
| `origin/tool/speed-alone` | `b93f74b1` | Wholly inside `next-playtest` (merged) — Merge next-playtest into tool/speed-alone: the mended sheet |

## 2. Unmerged `merge/*`, `check/*` and `count/*` whose work is already merged

None of these has any non-break code differing from `origin/next-playtest` since its merge-base; each only holds a temporary `tools/rules/breaks/*.toml` commit used for a GitHub count run on work that is now merged.

| Branch | Last commit | Why it can go |
|---|---|---|
| `origin/check/boat-again` | `d0c03139` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/boat-again.toml`) — check: the older planted mistakes changed by feat/uncle-boat (#74) [skip ci] |
| `origin/check/bridge-rest` | `5b67cbb5` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/bridge-rest.toml`) — One more entry to count (#74) [skip ci] |
| `origin/check/chest-again` | `f90c8fb3` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/chest-again.toml`) — Only for counting: do not merge [skip ci] |
| `origin/check/city-again` | `c9bc3118` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/city-again.toml`) — check: older planted mistakes changed by feat/city-checks [skip ci] |
| `origin/check/drops-three` | `ad2bdaf1` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/drops-three.toml`) — Merge feat/ten-drops [skip ci] |
| `origin/check/falling-again` | `c5d31526` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/falling-again.toml`) — check: older planted mistakes changed by feat/falling-ground [skip ci] |
| `origin/check/falls-again` | `5c535853` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/falls-again.toml`) — check: the one entry of loose-falls again [skip ci] |
| `origin/check/gifts-again` | `e5fb2b78` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/gifts-again.toml`) — check: the older planted mistake changed by feat/uncle-gifts (#74) [skip ci] |
| `origin/check/gulp-older` | `a7367111` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/gulp-all.toml`, `tools/rules/breaks/gulp-older.toml`) — Count the 57 new and six changed entries in one slot (#87) [skip ci] |
| `origin/check/land-again` | `8aa854fc` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/land-again.toml`) — check: older planted mistakes changed by feat/land-blocks [skip ci] |
| `origin/check/lands-last` | `aa386bf6` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/lands-last.toml`) — For counting only: the last eight entries of the lands [skip ci] |
| `origin/check/lands-six` | `d16b65d0` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/lands-six.toml`) — count: what was changed after the lands' first count [skip ci] |
| `origin/check/lands-three` | `2c01fa85` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/lands-three.toml`) — count: the three that nobody noticed [skip ci] |
| `origin/check/loose-end-all` | `543c52b3` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/loose-all.toml`) — Count the 84 Loose End checks and 13 changed entries after the join (#87) [skip ci] |
| `origin/check/mob-again` | `c09e16b8` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/mob-again.toml`) — check: the one entry of mob-messages that nobody noticed [skip ci] |
| `origin/check/mobs-again` | `0f0b2b5f` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/again.toml`) — check: older planted mistakes whose code #70 changed [skip ci] |
| `origin/check/owlet-again` | `1326c8b2` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/owlet-again.toml`) — check: older planted mistakes that the Owlet changed (never merged) [skip ci] |
| `origin/check/porch-older` | `fe7706a2` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/porch-older.toml`) — check: the three older entries that the Porch Light changed (#78) [skip ci] |
| `origin/check/reel-older` | `ac51cdcd` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/reel-older.toml`) — Count again: two older mistakes the Reel changed [skip ci] |
| `origin/check/save-again` | `39daf530` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/save-again.toml`) — check: older planted mistakes changed by feat/save-uncle [skip ci] |
| `origin/check/soft-one` | `9ffd9324` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/soft-one.toml`) — check: one planted mistake again (#74) [skip ci] |
| `origin/check/stack-last` | `cfbdf2ee` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/stack-last.toml`) — Only for counting: what is still uncounted in the stack (#74) [skip ci] |
| `origin/check/stack-rest` | `c6877e6d` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/stack-rest.toml`) — Only for counting: entries the merge changed (#74) [skip ci] |
| `origin/check/stay-again` | `2bc2e2bd` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/stay-again.toml`) — check: the seven older entries that Stay There rewrote, not to be merged (#74) [skip ci] |
| `origin/check/stay-swing` | `0e00c23d` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/stay-swing.toml`) — check: one entry of stay-there again (#74) [skip ci] |
| `origin/check/stay-three` | `30c3b83e` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/stay-three.toml`) — Merge feat/stay-there [skip ci] |
| `origin/check/weapons-rest` | `868e0fce` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/weapons-rest.toml`) — check: three new planted mistakes of Stay There, and the older one changed by Pond on a Stick (#74) [skip ci] |
| `origin/check/whitewood-older` | `7600d4cc` | All code is in `next-playtest`; only throwaway count file(s) unmerged (`tools/rules/breaks/whitewood-older.toml`) — Count again: eight older mistakes the Whitewood changed [skip ci] |

## 3. Keep for now: `merge/*`, `check/*` and `count/*` whose code is NOT in `origin/next-playtest`

Listed for safety so none of these is deleted by mistake.

| Branch | Last commit | Non-break files above merge-base | Note |
|---|---|---|---|
| `origin/check/camel-first` | `5c22798f` | 57 | Cover a projectile cut, doors and the owner's full body (#87) [skip ci] |
| `origin/check/ice-again` | `185dd7a1` | 7 | check: older planted mistakes changed by feat/ice [skip ci] **Note: `feat/ice` (`Ice.cs`, #81 slice 2) is not in `next-playtest` yet.** |
| `origin/check/ice-one` | `8431d670` | 51 | count: the one that nobody noticed [skip ci] |
| `origin/check/kind-shade-all` | `7cce83be` | 41 | Keep all 74 changed breaks in the Kind Shade count (#87) [skip ci] |
| `origin/check/rooms-all` | `f6c25d86` | 91 | Count: the three rooms lists as one [skip ci] |
| `origin/check/shade-parts` | `43869692` | 41 | Share six drops across a bird and show ground Helpers its nearest part (#87) [skip ci] |
| `origin/check/tracks-all` | `4fdb4dba` | 18 | Count both edges of a trail and the revised fall of its prints (#87) [skip ci] |
| `origin/check/tracks-two` | `43ec1e6c` | 18 | Run only tracks-two here while tracks-all counts separately (#87) [skip ci] |
| `origin/check/walls-3-faces` | `9d04465b` | 74 | Count: back walls 3 and faces in one list [skip ci] |
| `origin/count/bat` | `b9cc2654` | 51 | count: the Umbrella Bat and what it changed [skip ci] |
| `origin/count/frost` | `747b44d3` | 36 | count: the Frost Gulp and what it changed [skip ci] |
| `origin/count/icicle` | `28953025` | 94 | count: the Icicle, the thread moves and what they changed [skip ci] |
| `origin/merge/tracks` | `ff18f32b` | 61 | Merge Nobody's Tracks (#87) into what has the Whitewood's Mobs, version 36 |
| `origin/merge/whitewood` | `f6daa52a` | 51 | test: a Frost Gulp stopped as it comes down leaves no ice (#85) |
