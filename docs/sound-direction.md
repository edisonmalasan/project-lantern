**Draft: the user has not heard it yet.** The playtest build uses the pieces marked below. New on 2026-12-25: [the sounds of steps 1 and 2](#the-sounds-of-steps-1-and-2), a plan.

# How the game sounds

Written 2026-12-23. The [design](design.md) says only that the music is our own. This proposes the rest, for the clockwork city as it stands. If the [setting](research/setting-and-name-options.md) changes, the two threads and the layers still work; the bells and clocks would not.

## Five ideas

1. **Two threads.** Every main tune is two lines that fit together. A small music box is you. A warm bowed string is your friend. Alone you hear a complete tune; with a friend, the second line joins.
2. **It is all one clock.** Ticking sets the pace. It is almost stopped on the start screen and quick in a fight.
3. **D minor, because of bells.** A cast bell has a minor third inside its own sound, so bells and music agree. Good things use D and A, the start of the main tune: the Tether is always those two notes. Danger often leans on E flat, the note that rubs against D.
4. **Every danger can be told apart by ear.** Slam rises and rattles, Sweep falls, Toll strikes three cracked notes, Snare beeps faster and faster. Each warning ends exactly when the danger starts: the game plays it a little faster or slower if its time in `BellSettings.asset` changes. After a large change, make the sound again.
5. **The Bell strikes once.** While it hangs it can only knock, as if bound in cloth. In the fight its Toll is cracked and ugly. The winning hit makes it strike the hour, whole and deep, with all music silent around it. No other sound may be that clear.

## The pieces

| Piece | Where | How it loops |
|---|---|---|
| **Two Threads**, 84 beats a minute, 3/4 | Start screen | 24 bars, 51.4 s, 2 layers |
| **The Bell**, 138 beats a minute, 4/4 | Boss fight | 24 bars, 41.7 s, 4 layers |
| The hour strike | The winning hit | Played once |
| Everyone down, Clapper breaks | Not in the game yet | Played once |

The four layers of *The Bell* start together and never stop; only their loudness changes:

| Layer | Heard when |
|---|---|
| 1 Hanging: clock, hum, muffled knock | Always, except around the hour strike |
| 2 Fighting: drums, strings, the tune | From the first hit on the Clapper until the fight ends |
| 3 Clapper broken: anvils, faster strings, voices | Once the Clapper is off |
| 4 Friend: the second thread | While two players stand. It goes when one falls and returns when they are revived |

## Making the files

```powershell
pip install numpy
python tools/compose_audio.py          # everything, to audio-drafts/
python tools/compose_audio.py --game   # and the files the game uses, to Resources/Audio
```

It writes 48 WAV files to `audio-drafts/`, which Git ignores. Start with the three in `listen/`. Everything is made from plain waves and noise by code that Claude wrote: no samples and no bought assets. Steam asks for AI-made sound to be declared.

**The first sounds of the World** (digging, placing, Rarities, picking up and crafting) come from a script of their own, one group at a time: `python tools/compose_world_sounds.py digging`, then `placing`, `rarities`, `things`. Each writes its sounds to `audio-drafts/world/` and one file for the user's ears to [docs/sounds](sounds/README.md), with what is heard when and all measurements. None is in the game yet.

## In the game

`Runtime/GameSound.cs` plays everything. One sits in each scene: `StartScreen` and `GameSceneStart` add it. It only watches what this PC already knows, so nothing is sent online.

- **Files:** `Resources/Audio`, 19 files, 40 MB in Git LFS. Music is read from disk while it plays; effects are kept in memory. The list is `GAME_FILES` in `tools/compose_audio.py`.
- **Loudness between sounds** is set in `tools/compose_audio.py`. The player's own choice comes from `GameOptions`.
- **Music** starts all layers at one moment and only changes their loudness. It dips under warnings, while the Clapper breaks and when everyone is down.
- **Who hears what:** warnings, hurt, revived and the hour strike play on every screen. Blade hits and clinks play for the attacker, and the Tether chime for the friend it takes hold of.
- **A new effect:** add it to `GameEffect` and `EffectFiles`, and its file to `GAME_FILES`.
- **Tests:** `SoundFileTests`, `GameSoundTests`, `PlayerSoundTests` and `TetherSoundTests`. They count sounds and look at volumes. Only ears can say whether it sounds good.

## The sounds of steps 1 and 2

Planned on 2026-12-25 for [step 1](sandbox/roadmap.md#step-1-in-tickets) and [step 2](sandbox/step-2.md). **On paper: nothing below is made unless its line says so, and nobody has heard any of it.** The Game Director reads it against the five ideas.

### What had to be settled first

1. **The five ideas stay. The clock now belongs to the city.** The World is five lands, not one clockwork theme ([decision 68](decisions.md)). So every land plays the *two threads* tune in its own way, but only the Sunk City ticks. In the other lands the clock is heard at two moments: when the Dim begins and when the Bright begins.
2. **What it is made of tells you what it is.** A Mob sounds like its own body: wood, cloth, jelly, stone, shears. Cracked bronze is Old Hush's alone. Good news is a small clear glass note, and no Mob or Block has a clear note: digging glass only splinters. Your thread is a string, on D and A.
3. **Every Mob warns in the same way:** its own voice, rising, and it stops the moment the attack begins. So you know *when* without knowing the Mob, and *which* once you do.
4. **Never by ear alone.** Everything here also has something to see. What can only be heard is never needed.
5. **When much happens at once, the warnings win.** Order: boss warning, Mob warning at you, you are hurt, a friend needs you, your own hits, all else. The lower ones get quieter for that moment. Of one kind at most 3 sound together, of all at most 24. The four that warn by falling silent (below) are never turned down or cut off while they are near, or a louder sound would make a silence that is no warning.
6. **Four knocks that must not be mixed up:** Crumb and Peg knock three times softly on wood, then pause. The Doorknocker is dry iron, twice. Stone Beard taps stone evenly and never pauses. The hanging Bell is one dull thud in cloth.
7. **Four ticks that must not be mixed up:** the city's clock is far, low and slow. The Stray Hand is near, high and dry. *Ticking* is two of thin glass. `mob-near` is soft wood.
8. **Small bells of ours stay small.** *Low Note, Bell Pull, Sleepy Bells* and *Under Glass* are fork, cord, sleepy tin and glass, all short. Only the winning hour rings out long and clean.

### How to read the table

**Loud** is the highest peak a file gets, before the player's own setting. Final loudness is set by measuring, because a long note sounds louder than a short one with the same peak.

| Loud | Peak | For |
|---|---|---|
| 1 | -22 dB | Under everything: feet, air |
| 2 | -16 dB | Small and frequent: digging, picking up |
| 3 | -12 dB | What you do on purpose |
| 4 | -9 dB | What you did that counts |
| 5 | -6 dB | A Mob's warning, news for you |
| 6 | -4 dB | A boss's danger, you are hurt |

**Who:** *you* = only your PC. *Near* = you, and friends within a screen, at half volume. *All* = everybody in the World, equally loud.

**When:** **1 to 4** are the first sounds, in the order of the brief. **A** comes next, with step 1. **B** comes with step 2. *Has* = in the game today. *Draft* = made on 2026-12-23, not in the game.

`-1..3` means three files that take turns. Each is also played up to 4% higher or lower, so that nothing rattles.

### Digging and placing

The Blocks sort into seven groups by what they are made of. A new Block only names its group.

| Group | Blocks | How it sounds |
|---|---|---|
| `stone` | Stone, hard stone, sandstone, cut sandstone, Frame | Dry crack, middle high |
| `ore` | Brass ore, cold iron ore | The crack, with a short ring of metal |
| `timber` | Timber, house timber, platforms, trees | Hollow knock |
| `brick` | Brick | Clay clack, higher and shorter than stone |
| `soil` | Meadow soil, frozen soil | Dull thud with roots; no ring |
| `loose` | Rubble, silt, sand, packed sand, snow | Only a hiss and crumble |
| `glass` | Glass, ice, clear ice | High, thin, splinters |

| File | It tells you | Who | Loud | When |
|---|---|---|---|---|
| `dig-<group>-hit-1..3` | Your blow landed, and on what | near | 2 | **1** |
| `dig-<group>-break-1..3` | The Block is out | near | 3 | **1** |
| `dig-refused` | Your pick is too weak, or this may not be dug. A dead clank that does not ring, the same for every group | you | 3 | **1** |
| `place-<group>-1..3` | It stands | near | 2 | **2** |
| `loose-trickle` | Ground above is about to come down: half a second of dust | near | 4 | A, *made, [first World](sounds/first-world.md)* |
| `loose-lands-1..3` | It has landed | near | 3 | A, *made, [first World](sounds/first-world.md)* |
| `tree-cut-1..2`, `tree-falls` | The axe works (until `tree-cut` is made, `dig-timber-hit`); the tree comes down | near | 2, 4 | A; `tree-falls` *made, [first World](sounds/first-world.md)* |
| `hammer-shape` | The Block has another shape now | near | 2 | B |
| `paint-1..2` | Colour is on, or off | near | 1 | B |

### Things, bag and crafting

| File | It tells you | Who | Loud | When |
|---|---|---|---|---|
| `rarity-2-ticking` | Tick, tick | you, and whoever sees it drop | 3 | **3** |
| `rarity-3-chiming` | One glass chime | the same | 4 | **3** |
| `rarity-4-striking` | Four quick strokes | all | 4 | **3** |
| `rarity-5-midnight` | Twelve short, dry strokes, faster and faster | all | 5 | **3** |
| `rarity-6-past-midnight` | Twelve short, dry strokes, silence, one more | all | 5 | **3** |
| *none* for Quiet | Silence is right: it just lies there | – | – | – |
| `pickup-1..4` | It is in your bag. Four pitches in turn, very short | you | 2 | **4** |
| `craft-done` | It is made. Latch, then a small warm D and A | near | 3 | **4** |
| `refused` | Not now: something is missing, the bag is full, this cannot stand here, "Already taken". Two felt taps going down | you | 3 | **4** |
| `coin-1..3`, `coins-many` | Coins, and how many | you | 2 | B |
| `chest-open`, `chest-shut` | A chest, by its lid | near | 3 | A |
| `pot-breaks-1..3` | A pot is open | near | 3 | A |
| `heap-search`, `plant-picked` | You took something from a heap, bed or plant | near | 2 | A |
| `spare-flame` | You have more health for good | near | 5 | A |
| `door-open`, `door-shut`, `lamp-on`, `lamp-off` | What it says | near | 2 | A; the lamps *made, [first World](sounds/first-world.md)* |
| `lamp-touched` | You will wake here from now on. One tick of iron and flint, a puff, D and A together on glass | you | 4 | A, *made, file 6* |
| `popper-fuse`, `popper-bang` | Get away; then the hole | near | 5 | A |
| `dinner-bell` | Mobs are coming because somebody rang. A hand bell of tin, no bronze | all | 4 | A |
| `potion`, `eat` | It worked | near | 3 | A |
| `gear-on`, `gear-off` | Something worn has changed | you | 2 | B |

If several things drop at once, only the rarest is heard.

### The first six traps, and the forge

All *made, file 7*. These are the names the game will call them by. A warning is as long as in [3C](sandbox/step-3-numbers.md#3c--six-devices), and it stops when the act begins. *Near* as always: you, and friends within a screen at half volume.

| File | It tells you | Who | Loud | How long, s |
|---|---|---|---|---|
| `pin-organ-warning` | The key turns: five even clicks, one for each pin | near | 5 | 0.6 |
| `pin-organ-pin-1..5` | A pin is shot. Five pipes going down to D, **always in this order,** never at random | near | 4 | 0.2, one every 0.1 |
| `pin-organ-stone` | A pin has met stone | near | 2 | 0.14 |
| `pin-organ-hits` | A pin has met somebody | near | 4 | 0.2 |
| `pin-organ-rests` | The pins go back. The snap at its end: it can shoot again | near | 2 | 2.0, from the moment the last pin stops |
| `trip-thread-touched` | The line has given way. No warning of its own | near | 4 | 0.1 |
| `spring-plate-warning` | A click, and steel drawn tight | near | 5 | 0.5 |
| `spring-plate-throws` | You fly | near | 4 | 0.42 |
| `hour-weight-warning` | The chain rattles | near | 5 | 0.9 |
| `hour-weight-falls` | It comes down. **Cut it off within 0.01 s when it lands** | near | 3 | 0.6 at most; 0.2 in the trial |
| `hour-weight-lands` | It is on the ground, and rolls | near | 5 | 0.6 |
| `hour-weight-rolls` (loop) | It is still rolling. **Fade it out in 0.01 s when it stops** | near | 4 | 1.0, runs on into itself |
| `hour-weight-wall` | It has met a wall and lies still | near | 5 | 0.7 |
| `steam-valve-warning` | It whistles, climbing and never wobbling: a wobble is the Walking Kettle's | near | 5 | 0.7 |
| `steam-valve-jet` | While you hear it, it hurts | near | 4 | 1.5 |
| `steam-valve-ends` | It is over | near | 2 | 0.6 |
| `popper-mine-warning` | The fuse | near | 5 | 0.9 |
| `popper-mine-bang` | The hole | near | 5 | 0.8 |
| `forge-grows` | A Forge 2 is a Forge 3 now | near | 3 | 2.1 |
| `iron-bar-done` | A bar of cold iron: into the water, and laid down | near | 3 | 0.95 |

`popper-fuse` and `popper-bang` above belong to the Popper that is thrown and are not made. Whoever joins or loads in the middle of a warning or a jet hears it from the time already passed, so that it still ends at the right moment.

### Seven rules for whoever builds this into the game

Rules 1 to 4 are from [the verdict on the first sounds](#the-game-directors-verdict-on-the-first-sounds), 5 and 6 from [the one on file 6](#the-game-directors-verdict-on-file-6), 7 from the Producer. Each needs a test in `GameSoundTests`.

| # | Rule | Why |
|---|---|---|
| 1 | **While a boss's warning sounds, digging, placing, picking up and the acts of traps play 6 dB softer** (half as large), your own and your friends' (trap warnings stay full). Down within 0.05 s, up again in 0.2 s. They never stop | At the worst moment digging covers half of one stroke of the Toll, and a steady steam jet drops Toll to 68% and Snare to 76% |
| 2 | **At most 4 `pickup` sounds in any one second.** The rest are silent; the picture shows how many things came | 24 at once are 6 dB louder than one |
| 3 | **In a boss fight only the first stroke of Rarities 4 to 6 plays.** The whole show comes when the fight is over | Midnight gets faster and faster, exactly as Snare does |
| 4 | **After Old Hush the show waits 8 seconds** | His hour must die away first |
| 5 | **While a friend's `hurt` sounds (it plays at half volume), Mob strikes play 6 dB softer** (half as large): down within 0.01 s, held until 0.2 s after `hurt` began, up again in 0.05 s. Strikes only, never the warnings | Under a full blow a friend's hurt can lose almost half of its moments |
| 6 | **A healing that breaks off fades its rise within 0.01 s, and the last note plays only when the healing succeeds,** however late the break comes. So it is two files: `heal-rise`, 0.8 s, and `heal-done`, the note | The note says that health came back |
| 7 | **A Mob's strike on a friend plays 6 dB softer** (half as large) than one on you. When rule 5 holds too, it stays at 6 dB and does not become 12 | You hear at once whom it hit |

### You and your friends

| File | It tells you | Who | Loud | When |
|---|---|---|---|---|
| `step-hard-1..3`, `step-soft-1..3`, `step-snow-1..3` | What you walk on, one step in three sounding: *hard* is stone, ore, brick, timber, glass and ice; *soft* is soil and all loose ground but snow | near | 1 | A; hard and soft *made, [first World](sounds/first-world.md)* |
| `jump-1..3`, `land-1..3`, `dash-1..3` | Your own body answers. Cloth and air, no note | near | 2 | A, *made, file 6* |
| `ice-slide` (loop) | You are sliding | you | 1 | B |
| `tether-hold`, `tether-let-go` | The thread holds, or not. A plucked string, D up to A; back down | near | 3 | A, *made, file 6* |
| `tether-refused` | Not a Firm Block | you | 2 | A, *made, [first World](sounds/first-world.md)* |
| `tether-friend` | A friend has hold of you | the friend held | 5 | *Has* |
| `reel-fly` | You fly to the hook. A string wound up fast | near | 3 | B |
| `hurt` | You, or a friend, lost health | near | 6 | *Has* |
| `heal-rise`, `heal-done`, `light-passed` | Healing, as long as it takes; it has worked (both *made, file 6*, see rule 6); a friend's Light arrives | near | 3 | A |
| `ghost-fall`, `ghost-revived` | A friend is down; is back | all | 5 | A *draft*; *has* |
| `clean-hit` | You dodged well, and this hit was half as strong again. A clear *ting* on A | you | 4 | A |
| `burning` (loop), `stuck`, `cactus` | What is happening to whoever you see it on | near | 2 | B |
| `ping`, `ping-danger` | A friend points at something | all | 4 | A |
| `friend-asks`, `friend-comes`, `friend-leaves` | Somebody wants in, is here, is gone. One soft sound each | all | 3 | A |
| `mob-near` | A Mob is within 10 Blocks while your bag is open. A soft wooden tick, not the glass one of Ticking | you | 4 | A |
| `bar-choose` | Another place of the quick bar is in your hand. One tiny wooden tick, for the wheel turns fast | you | 1 | *made, [first World](sounds/first-world.md)* |
| `menu-move`, `menu-choose`, `menu-back` | Buttons | you | 1, 2 | A, *draft* |

### Weapons

All *near*, start 2, hit 4 unless it says otherwise. Every weapon's files begin with its name.

| Weapon | Files | It tells you | When |
|---|---|---|---|
| Stray Hand | `stray-hand-tick`, `-third`; hits are today's `blade-hit-1..3` | The beat: a soft tick when you may strike again; the third is the strong one | A, first of all weapons |
| Springbow | `springbow-draw-1..3`, `-shot` | Three clicks, each higher: how far it is drawn. Then *boing* | A |
| Pocket Candle | `pocket-candle-puff`, `-sticks` | A flame flies; it holds | A |
| Street Lamp | `street-lamp-rise`, `-lands` | The scrape is the time you must wait. The blow is felt in the floor | A |
| Nine Skips | `nine-skips-1..9`, `-bat` | Nine steps of a scale: you hear the count | A |
| Low Note | `low-note`, `-answer-small`, `-answer-large` | How big the hollow behind the rock is: lower is bigger | A |
| Grumpy Box | `grumpy-box-winds`, `-clack`, `-sulks` | When it will throw. The tune ends exactly there | A |
| Doorknocker | `doorknocker-1..3`, `-open-hit` | The third opens it; hollow while it is open | A |
| Walking Kettle | `kettle-steps`, `-tink`, `-whistle` | The whistle: kick it now. Wobbles, so it is no warning | A |
| Big Spark | `big-spark` with one start, one hit | A low breath of fire: you paid Light. For all Spark weapons | A |
| All Spark weapons | `spark-empty` | Not enough Light. A dry puff | A |
| Sleepy Bells | `sleepy-bells-yawn`, `-clonk` | One is waking; it lands | B |
| Bell Pull | `bell-pull-cord`, `-lamps` | The lamps strike with you | B |
| Under Glass | `under-glass-shuts`, `-ring-1..5`, `-breaks` | How many of the five hits are gone: each ring is higher | B |
| Porch Light | `porch-light-moth`, `-hangs`, `-click` | How it is held; the click sends them all | B |
| Button Mice | `button-mice-bite`, `-found` | Two buttons clap; the eighth bite found something | B |
| The Other Boot | `other-boot-kick`, `-drops-small`, `-drops-large` | A rude thud, then silence for 0.6 s, then how well you waited | B |
| Returned Post | `returned-post-throw`, `-turns` | The letter has found whom it wants | B |
| Conker | `conker-round`, `-winds` | It goes round; it has caught a post and goes on alone | B |
| Icicle | `icicle-hit`, `-snaps`, `-driven` | The fourth hit stuck; now somebody must drive it in | B |
| Snow Roller | `snow-roller` (loop) | Lower as it grows | B |
| Cold Nose | `cold-nose-bite`, `-brings` | It has something for you | B |
| Thigh Bone | `thigh-bone-flies`, `-caught` | Coming back, or a Mob is bringing it | B |
| Camel Spit | `camel-spit`, `-blind` | The third one hit the eyes | B |
| Long Sting | `long-sting` | A whip's crack: your Helpers go there | B |
| Stay There | `stay-there-pock`, `-lets-go` | It sticks; the long *shlupp* says that it falls | B |
| Ten Drops | `ten-drops-1..10` | Ten notes going up, each a hit | B |
| Pond on a Stick | `pond-plop` | It took a shape. Its hit is the group's `break` sound | B |
| Little Uncle | `little-uncle-hup` | He is up | B |
| Soft Landing | `soft-landing` | The cushion caught you | B |

### Mobs

Four sounds for each: **warning** (*near*, 5, as long as its warning), **strike** (4), **hit** (3) and **beaten** (4). *Strike, hit* and *beaten* are shared by what it is made of: `mob-<cloth, wood, metal, jelly, stone, ice>-strike`, `-hit-1..2` and `-beaten`. Only a strike that travels or changes something has a file of its own. So the table has the warnings, `<name>-warning`, and what is special.

| Mob | The warning you hear | When |
|---|---|---|
| Trundler | A creak, leaning back | A |
| Wick Snipper | A rasp, opening | A |
| Downpipe | A gurgle, rising. And `downpipe-runs`: which mouth it goes to | A |
| Silt Diver | Bubbles, **then they stop** | A |
| Moth Lamp | Paper rustles | A |
| Button Thief | A giggle. And `button-thief-runs` | A |
| Gulp, Frost Gulp, Sand Gulp, Cave Gulp | One squeak in four materials: wet, glassy, gritty, deep. Four files, one idea | B |
| Lucky Gulp | None, it only runs: a few falling coins | B |
| Gulp's bees | A buzz that comes nearer | B |
| Hill Ram | Scratching, a snort. And `hill-ram-stamps`: leave, or it gets cross | B |
| Crowcoat | Feathers rustle, straw creaks | B |
| Dandelion Owlet | *Hoo* | B |
| Chimney Mole | The chimney scrapes and sinks. And `chimney-mole-comes` | B |
| Seven Coats | Snow creaks, a lance is lowered | B |
| Still Coming | Snow pressed into a ball; the large one longer and lower | B |
| Nine Breaths | It snores all the time, louder when near. **The snoring stops** | B |
| Umbrella Bat | A thin icy trembling | B |
| Summer Beetle | No attack. A warm hum when it trusts you | B |
| Kind Shade | A long beak clatters | B |
| Nobody's Tracks | Quick puffs in the sand, then a hiss upwards | B |
| Pantomime Camel | The wooden mouth claps open; a rope creaks | B |
| Loose End | Cloth unwinds | B |
| Four-Hump | No attack. Slow bells of clay: come along | B |
| Nine Hundred Years | Dripping all the time. **The drop stops**, dust trickles | B |
| Stone Beard | It taps, louder when near. The tapping stops, the pick lifts | B |
| The Lodger | None. Furniture rattles, a door bell | B |
| Scatter Stone | Many small stones click open | B |
| Geode Crab | Crystals creak apart | B |
| Cross Boot, Cross Umbrella | Leather and lace; a snap | B |
| Lost Postman | Paper crackles as the arm winds. And `letter-batted`, `postman-bow`, `map-read` (*made, file 6*) | B |

**Four warn by falling silent:** Silt Diver, Nine Breaths, Nine Hundred Years and Stone Beard. That is the strongest warning in the plan and the easiest to miss in a loud moment, so each also gets a short quiet sign when the silence begins.

### Bosses

Everything here is heard by *all who are in the fight*. Warnings and landings are 6, the rest 5.

| Boss | Files | It tells you | When |
|---|---|---|---|
| **Old Hush** | `bell-slam-*`, `bell-sweep-warning`, `bell-toll-*`, `bell-snare-warning`, `moment-hour-strike` | As in idea 4 | *Has* |
| | `bell-toll-rim` | A Toll without his Clapper: the rim hits the frame, the same cracked sound | A |
| | `bell-clapper-breaks`, `bell-weak-point`, `everyone-down` | The next part begins; hold here; start again | A, *draft* |
| **Great-Uncle Gulp** | `uncle-eats`, `uncle-wakes` | He has had one of three things; now it starts | B |
| | `uncle-flop-warning`, `-lands` | He swells: a deep breath in, and the weathercock creaks | B |
| | `uncle-pips-warning`, `-pip-1..6` | Pebbles rattle in his cheek; six fall | B |
| | `uncle-pour-warning`, `-pour` | He trembles, then runs like a river. The one that must be known at once | B |
| | `uncle-rises-tower`, `-pancake`, `-ball`, `-three` | Which shape your hole gave him | B |
| | `uncle-topple-warning`, `-clap-warning`, `-roll-warning` | One for each shape, each ending as he falls | B |
| | `uncle-slurp-warning`, `-slurp`, `-inside` (loop), `-spits` | Run. If you are in him, everything else is dull | B |
| | `uncle-bulge`, `uncle-pull` (loop), `uncle-pops-out` | Hold the thread there; nearly; out | B |
| | `uncle-beaten` | A cork, a cow, and the two threads | B |
| **Nobody Home** | `home-door-shuts`, `home-stands-up` | You are in it | B |
| | `home-slam-warning`, `-lands` | Plates rattle, walls stretch: be in the air | B |
| | `home-gust-warning`, `-gust` | The lamp chain creaks to one side: that side | B |
| | `home-cough-warning`, `-cough` | The stove door trembles | B |
| | `home-calmer-1..3` | A lamp, a table, a chair has stood long enough. Each one is a part of the last chord | B |
| | `home-sits-down` | It is yours. The full chord | B |

Boss warnings must be told apart while Mobs and digging go on. I will check it by measuring, as I did with the Bell's.

### The home, Residents and the night

| File | It tells you | Who | Loud | When |
|---|---|---|---|---|
| `knock-crumb`, `knock-peg` | Dig here. Three soft knocks, a pause, louder when nearer, from the side where they are | you, by your place | 4 | B |
| `resident-wakes` | They speak on from the middle of a word | near | 4 | B |
| `crumb-talks-1..4`, `peg-talks-1..4` | Who is speaking. No words: a few notes, warm for Crumb, dry wood for Peg | you | 3 | B |
| `room-counts`, `room-draught` | Somebody can live here; there is a gap | near | 4, 2 | B, *made, [first World](sounds/first-world.md)* |
| `resident-moves-in` | Somebody lives with you. Both threads, four bars | all | 4 | B |
| `shop-sold`, `shop-bought` | Done. Refusal is `refused` | you | 3 | B |
| `quest-done` | A Resident's wish is fulfilled | near | 4 | B |
| `night-begins` | It is the Night of Lost Things. An odd little tune with a gap where its other half belongs | all | 5 | B |
| `night-pair` | Twins together: the gap is filled | near | 4 | B |
| `night-cross` | One has turned cross | near | 5 | B |
| `night-ticket`, `night-ends` | A ticket; dawn | you; all | 3, 4 | B |

### Music of the lands and the sky

One piece for each land, 48 to 64 seconds, built like *The Bell*: layers that start together, and only their loudness changes. Going from one land to the next is one second, as the picture does it.

| Piece | How it sounds | Layers | When |
|---|---|---|---|
| `land-meadow` | Sunny, 3/4, plucked and light. The two threads tune is easiest to know here | Bright, Dim, below, friend | B, first piece |
| `land-city` | Slow ticking, wet echo, far lamps humming | ground, friend | A |
| `land-whitewood` | Few notes and much air: breath, as over the neck of a bottle. No bowed line, which would be a friend who is not there, and no clear glass, which is good news | Bright, Dim, below, friend | B |
| `land-dunes` | A wide low hum that slides, a drum far away | Bright, Dim, below, friend | B |
| `land-caverns` | Hardly music: long low notes, far apart. No falling drops: *Nine Hundred Years* warns by its drop stopping | ground, friend | B |
| `boss-uncle` | Heavy, merry, a round dance that gets quicker as he shrinks | hill, shape, half health, friend | B |
| `boss-home` | A waltz in a house that sways; calmer with each piece of furniture | angry, calmer, friend | B |
| `night-lost-things` | A tune with holes. Each pair closes one | odd, filled, friend | B |

| File | It tells you | Who | Loud | When |
|---|---|---|---|---|
| `dim-begins`, `bright-begins` | Go home; or come out. The clock is wound, once down, once up | all | 4 | B |
| `air-meadow`, `-city`, `-whitewood`, `-dunes`, `-caverns` (loops) | Where you are, with the music off: wind in grass, pipes, silence that creaks, singing sand, a slow draught through the rock (no drops) | you | 1 | A for the city, B |
| `weather-rain`, `-snowfall`, `-sandstorm` (loops) | The weather of your land. They grow over some seconds | you | 2 | B |

- **Friend layer:** plays while a friend is within a screen of you, in every land. It is idea 1, the whole game long.
- **Music also needs silence.** After 3 or 4 rounds a land's piece fades for one or two minutes and only the air is left. People will play this for hours.
- **A boss's music** starts with the first hit or attack and ends before its last sound.

### How much that is, and what I would leave out first

About 350 effect files (counted roughly), most under half a second, and 26 layers of music. The effects are small. The music is about 250 MB if every layer is stereo, or half of that in mono.

If it is too much: first footsteps, then the Dim layers of the Whitewood and the Dunes. **Never:** a warning, digging, the five Rarities, Crumb's knock, the friend layers.

### Open questions

| # | Question | Who | Until then I assume |
|---|---|---|---|
| S1 | The clock ticks only in the Sunk City, and elsewhere only at the change of Bright and Dim. Is idea 2 still itself? | Game Director | **Answered: yes.** [Why](#the-game-directors-verdict) |
| S2 | A friend's layer in every land, or only in fights and at home? | Game Director | **Answered: yes, in every land.** [Why](#the-game-directors-verdict) |
| S3 | Does music in Git LFS have a limit we should keep to? | Lead Programmer | Mono for all layers but the first |
| S4 | Which PC knows that a Block was refused, and at once? `dig-refused` must sound with the blow, not 150 ms later | Lead Programmer | The digger's PC |
| S5 | Do the fights of the four small bosses (the Hedgehog, the Ringing Wood, Old Sandglass, the Mother Lode) come in step 2? Three have their place there, but [step 2](sandbox/step-2.md) names no ticket for a fight | Game Designer | **Answered. No fights in step 2.** Keep the sounds of the places. The four fights and their warnings go with their own tickets from step 3 |
| S6 | Everything above, by ear | The user | Nothing is called good |

### The Game Director's verdict

2026-12-25. Read on paper against the five ideas, [the design](design.md) and the lands; nothing was heard.

**S1: yes.** One great clock stands behind every land ([decision 65](decisions.md)), so hearing it wound twice a day keeps the World one place, while a ticking meadow would be the one dark theme again. Two things may still tick outside the city: a thing with a clock inside it, such as [Nobody Home](sandbox/creatures-meadow.md) behind its wallpaper, and the single tick when you light a dead street lamp, which the design promises in the first minute and which has no line here yet.

**S2: yes, in every land.** "Somebody is with me" is what this game is about, and most of an evening is spent digging, not fighting. As in the Bell's music, the layer goes when that friend falls and returns when they are up; it stays some seconds after they leave the screen, so that it does not flicker, and two or three friends are still one layer.

**The plan as a whole: PASS.** It sounds like one game, because the two threads run through all of it and everything sounds like what it is made of. Each land differs, apart from mends 1 and 2. Digging, placing and picking up can be made now. **Each mend below comes before the sounds it names.**

| # | Mend | Why |
|---|---|---|
| 1 | **Caverns:** no falling drops in `land-caverns` or `air-caverns` | *Nine Hundred Years* warns by its drop stopping. Other drops would hide that |
| 2 | **Whitewood:** neither a bowed line nor clear glass notes. Perhaps breath, as over a bottle | The bowed string is your friend, so alone you would hear somebody who is not there. A clear glass note is good news |
| 3 | **The four that warn by silence** are never turned down or cut off by rule 5 while they are near | Otherwise a louder sound makes a silence that is no warning |
| 4 | **Rarities 5 and 6:** short, dry strokes, not a bell that rings on. After Old Hush the show waits until his hour has died away | Idea 5: only the winning hour is whole and deep |
| 5 | **Four ticks** must be told apart as surely as the four knocks: the city's clock (far, low, slow), the Stray Hand (near, high, dry), Ticking, and `mob-near` | All four can sound in the city within one minute, and two of them ask you to act |

**Nobody will notice these, so do not make them:**

- `place-refused`: play `refused`. `dig-refused` stays, because it tells you something about the ground.
- `wall-down`, `wall-up`: play the group's own sounds, quieter. `paint-scrape`: play `paint-1`.
- Footsteps in seven groups, at the lowest loudness: three are enough, *hard, soft, snow*.
- A `strike` of its own for each Mob: share it by material, like `hit`. The warning's end already says "now". Only a strike that travels or changes something keeps its own.

**What to leave out first, changed:** footsteps, then the Dim layers of the Whitewood and the Dunes. **The friend layers join the "never" list,** because they are idea 1.

### A question for the user: which boss changes the World?

Not about sound; it stands here until the Producer takes it to the user. `design.md` is unchanged.

> Halfway through the game one boss changes your whole World: new Mobs, new metals, new danger. Our first plan gave this to **Long Patience**, the giant who sits still. Since the World became many lands, the newer pages give it to **the Long Herd**: a wall of burning cattle that chases you through the hottest, deepest land. **May the Long Herd be the one?**
>
> **I recommend yes.** You reach the bottom of the World, you run for your life, and when the Herd stops, all the time it held back bursts out: you feel why the World changes. Long Patience stays in the game as a later boss, a giant you climb. If you say no, he has to move back to the middle, and the order of the bosses and metals after him must be planned again.

**If the answer is yes, one thing is still open:** in the first plan the sea also dropped at that moment, because Long Patience let go of the sea gate. He now sits in the Toad Court, so nothing explains it. My proposal is to keep the falling water, because everybody sees it at once wherever they stand, and to give it a new reason: the Herd ran round the fires that drive the city's great pumps, and when it stops, the pumps start. The Game Designer and the Writer should check that before `design.md`, `words-and-story.md` and `events-and-places.md` are changed.

### The Game Director's verdict on the first sounds

2026-12-25, on 44ea5e00 and [its measurements](sounds/README.md). **Read and measured, not heard.** A PASS means: right by the rules and the numbers. It does not mean good; only the user can say that, so none of this goes into the game before they have answered.

I measured two things that the page does not say:

- **How alike two materials are:** how far apart two sounds are over all thirds of an octave from 100 Hz to 13 kHz, in dB (each sound's total made equal, nothing counted below -35, then the root of the mean square). Three takes of one sound are 2 to 3 dB apart, two materials mostly 12 to 14. **I ask for 7 dB between any two groups.** It hears no rhythm and no ringing, so it is a warning sign, not a verdict of its own.
- **The Bell's warnings only while they sound.** Snare and Toll are beeps with silence between them, and the 76% and 81% count that silence too. Counted are the moments less than 20 dB below the warning's loudest, over six different starts of the digging.

| Group | Verdict | What must change |
|---|---|---|
| **1 Digging** | **PASS for stone, ore, timber, glass and `dig-refused`. RETURN for brick, soil and loose** | Mends 1 and 2 |
| **2 Placing** | **PASS, but for brick** | Mend 1 |
| **3 Rarities** | **PASS, all five** | Nothing in the files; two rules for the game, below |
| **4 Picking up, crafting, refused** | **PASS, all three** | Nothing in the files; one rule for a heap |

**Mend 1: brick and loose ground.** Not soil and timber but these two are the closest: 4.5 dB apart when hit, 3.8 when they break, 5.9 when placed. Both are mostly hiss above 2000 Hz. Give brick more clay and less hiss, with fewer and larger pieces when it breaks. **Aim: 7 dB or more from loose ground, and no nearer than 7 to ore.**

**Mend 2: soil and timber.** Their hits are 9.3 dB apart, which is enough, but when they break it is 6.4, and soil's hit has 76% below 500 Hz because of the drum inside it. Soil is a thud of earth, not a drum. **Aim: at most 50% below 500 Hz in `dig-soil-hit`, and 7 dB from timber in both.** That also helps the Bell: soil and timber cover him most.

**Stone and ore may stay close** (5.9 dB dug, 7.9 placed). Ore is stone with metal in it, and the ring says so: 0.09 s against 0.04. If the user cannot hear ore, the ring gets longer, to 0.15 s. **Placed stone, ore and brick:** ore and brick are 8.8 dB apart, which is enough. You see what you place, so this matters less than in digging.

**Rarities 5 and 6 are not like Old Hush.** They are 16 to 17 dB away from his Toll and his hour, further than most materials from each other, and no stroke rings for more than half a second, against almost 8 for his hour. Two rules for the game keep it so:

1. **In a boss fight only the first stroke plays** (already in the plan). Now there is a second reason: Midnight's strokes come faster and faster, exactly as Snare's beeps do.
2. **After Old Hush the show waits 8 seconds,** until his hour has died away.

**The Bell's warnings: clear enough, and digging gives way all the same.** While they sound, all four are on top in 95 to 100% of the moments on average. The worst start gives Toll 84%, over timber; that is one of his three strokes half covered. **So while a boss's warning sounds, digging, placing and picking up, your own and your friends', play 6 dB softer:** down within 0.05 s, up again in 0.2 s. With that and the music's own dip the worst start is 95% or more. Digging does not stop: whoever digs in a fight still hears that they do.

**Picking up is short and soft enough by its numbers:** 0.11 s, no sharp start, 7 dB softer than the Block that breaks before it. **But a heap is not:** 24 at once are 6 dB louder than one, and last over two seconds. **At most 4 pips sound in any one second;** the rest are silent, and the picture shows how many things came.

**Only the user's ears can decide, and all of it stays open:**

- Whether it is pleasant, above all stone and the pip for a whole evening.
- Whether each Block sounds like what it is, and whether the rub before a placed Block feels late.
- Whether each Rarity is more exciting than the last, and whether *Crafting* feels like a reward.
- Whether the two refusals differ, and whether neither scolds. In sound alone `dig-refused` is the nearest of all to his Toll (9.3 dB); it is dead after 0.11 s, so I leave it.
- Whether it all sounds like one game, beside its pictures.

**Next for the Sound Composer, in this order:**

1. The two mends, new files 1 and 2 for the user, and the likeness in dB as a table in the measurements.
2. In the plan above: my five mends in the lines for the Whitewood and the Caverns, footsteps in three kinds, and the new order of what to leave out. They still stand there in the old form.
3. **The next group: the first six Mobs,** Trundler, Wick Snipper, Downpipe, Silt Diver, Moth Lamp and Button Thief: their warnings, `downpipe-runs`, `button-thief-runs`, and the shared `hit` and `beaten` of what they are made of. With them the Stray Hand, because you will hear the two together. This comes first because a warning is the one kind of sound that can make a fight fair or unfair, and it does not hang on the user's taste as much as the others.

**Aims for that group:** each warning ends within 0.02 s of the time in the Mob's sheet. While it sounds it is on top in 90% of its moments, over stone being dug and the Stray Hand. Any two of the six, and each of them and the Bell's four, are 7 dB apart or have a clearly different rhythm. No warning speeds up like Snare or strikes three times like Toll. The Silt Diver's silence begins with its short sign.

### The Game Director's verdict on the second round

2026-12-25, on d9bff4cb: [files 1 to 5](sounds/README.md). **I cannot hear.** Every line says what it rests on: *measured* (from the sounds themselves, with the script's own measures and some more) or *thought* (from the plan, the Mobs' sheet and the style sheet). The user's ear has the last word on all of it.

**In short:** files 1 to 4 PASS. File 5 PASSES but for two warnings, the **Wick Snipper** and the **Moth Lamp**. Nothing else has to wait for those two.

| What | Verdict | Rests on |
|---|---|---|
| Brick, loose ground and soil, dug and placed | **PASS. Mended as asked.** Brick is now 10 to 13 dB from loose ground (it was 4 to 6) and at least 8 from ore. `dig-soil-hit` has 37% below 500 Hz (asked: at most 50), and soil is 9.4 and 7.3 dB from timber | Measured |
| Rarities, picking up, crafting, refused | **PASS,** as before. Only written in a smaller form | Measured |
| Trundler, Downpipe, Button Thief, Silt Diver | **PASS.** Each says what its Mob does, grows until the attack, and ends in time | Measured, and the sheet |
| **Wick Snipper** | **RETURN.** Change 1 | Measured |
| **Moth Lamp** | **RETURN.** Change 2 | Measured |
| Hits, beaten, runs, Stray Hand | **PASS.** Two small wishes, below | Measured |

**The guessing part:** I named all six before opening the answers, from a picture of the sound (which pitches, when), not by ear. So the six are different in fact. Whether a person who hears them once can name them is still open.

**What to change, most important first:**

1. **Wick Snipper: lower and less hiss.** Two faults with one cause, 73% of it lies above 5000 Hz. First, it is made of the same stuff as breaking glass: 3.4 dB from `dig-glass-break` and 4.5 from `dig-glass-hit`, so a friend who digs glass sounds like a danger. Second, it is the harshest thing in all five files: between 2000 and 9000 Hz, where ears tire first, it is about 15 dB louder than a blow on glass. **Aim: middle at 3000 to 4000 Hz, at most 30% above 5000, with some low steel under it; 7 dB or more from all sounds of glass, from the Stray Hand's tick and from the Moth Lamp; still on top in 90% of its moments, now also at the worst start (85% today).**
2. **Moth Lamp: let it rise.** All others climb towards their attack; this one stays where it is (middle 2250 Hz in its first quarter, 2310 in its last) and even gets softer at the end. That breaks rule 3: you would know *which*, but not *when*. **Aim: the middle of its last quarter at least a quarter higher than that of its first, and the last quarter the loudest.** Paper that is pulled tighter and tighter.
3. **`tether-friend`, already in the game, is too loud.** At -16 LUFS it is louder than every one of the Bell's warnings and 7 dB louder than any Mob's. A friendly sound must not be the loudest thing you hear. **Aim: -22 to -24.** It keeps its notes. This one goes with the next change to the game's own sounds, not with file 5.
4. **`downpipe-runs` is nearly the Trundler's creak** in what it is made of (3.4 dB). The rhythm is quite different, clangs against one long creak, so it may stay for now. Better: more pipe, less wood. **Aim: 7 dB.**
5. **Button Thief: three takes of the giggle,** taking turns. A voice that laughs exactly alike a hundred times tires sooner than a creak does. *Thought, not measured.*
6. **`place-brick` a little lower,** if it is easy: since the mend it is as near to `dig-brick-hit` (2.7 dB) as two takes of one sound. Keep it 7 dB from placed stone and ore.

**Is a danger told apart from a friendly sound?** *Measured:* yes. No warning comes nearer than 8 dB to a Rarity, crafting, picking up, a friend's thread or a friend who gets up. The one near thing is `refused`, 5.1 from the Downpipe, 6.8 from the Trundler and 6.9 from the Silt Diver's last bubble; two taps in 0.3 s are another rhythm, and it answers your own button.

**Two warnings at once,** *measured:* each of the six stays on top of any other of the six. Under the Bell's Toll and Sweep the Silt Diver's one bubble can lose almost half. That is the right order, a boss first, and its picture shows it too.

**The Silt Diver's silence,** *measured:* it works only if you heard the bubbles before. You do: while stone is dug and the Stray Hand strikes, they are never covered for longer than 0.16 s, against 0.8 s of real silence.

**The Stray Hand's tick,** *measured:* clear after your own blow, but mostly covered while a friend digs stone beside you. It may stay so soft: the beat can also be seen, and a louder tick would tire.

**Not a fault, so that nobody mends it:** a blow on a wooden Mob is close to dug timber, and one on a cloth Mob to soil (4 to 5 dB). That is rule 2 at work.

**Does it fit the look the user chose?** *Thought, not heard:* **yes, with one thing to add.** [The style sheet](design-system/style.md) asks for large quiet surfaces, few details, no shine on dry things, and one crisp accent where you should look. These sounds do the same: short, dry, each of one material, with the warning as the accent. The Wick Snipper is the exception, a bright sheet from edge to edge. What is missing is the *air* of the pictures: every sound is as close and dry as the next. **The files should stay dry. The game adds the space,** one setting for each land: wet and long in the Sunk City, nearly none in the Meadow, wide in the Caverns. Warnings get little or none of it, so that they still end sharply. Decision 74 is about pictures: nothing here may be made to sound like that game.

**Only the user's ears can decide:** the open list of the first verdict stays, and two are new. Is the giggle funny or tiresome after an evening? Does the silence make you jump away?

**Next for the Sound Composer:** changes 1, 2, 4 and 5 in one new file 5, and 6 with it. Then `mob-<material>-strike`, so that a warning is followed by its blow, and after that you and your friends: `tether-hold`, `tether-let-go`, `heal`, `jump`, `land`, `dash` and `lamp-touched`, which you will hear more than anything but digging.

### The Game Director's verdict on file 6

2026-12-26, on `74da9d35`. **All 16 sounds PASS**, including all three takes of each move. I checked [the measurements](sounds/README.md#6-the-mobs-blows-and-your-own-moves) and tried overlaps. I cannot hear them. The 7 dB test compares the mix of pitches at equal volume. It misses the order of notes, how long they ring and how loud they play.

| Sound | Verdict | What a player can go by |
|---|---|---|
| `jump` | **PASS** | One breath of 0.10 s. Toll strikes three times, 0.30 s apart. Keep all three takes at 6.3 to 7.5 dB from Toll. |
| `land` | **PASS** | A foot dies away in 0.06 s. Cloth strikes for 0.13 s, 3.8 to 4.9 dB away. Even the nearest landing to `hurt` (4.7 dB) lacks the two clashing notes that ring on after the thud. See the test below. |
| `dash` | **PASS** | One rush of air. The letter 6.0 dB away starts with a slap and flutters afterwards. |
| `tether-hold`, `tether-let-go` | **PASS both** | Keep the same string (1.9 dB). D up to A rings for 0.24 s, A down to D for 0.14 s. Letting go is 4 LU quieter. |
| `heal` | **PASS** | The rise lasts the full 0.8 s. Only the last note says health came back. |
| `lamp-touched` | **PASS** | [One tick](design.md), a puff, then D and A together at 0.09 s. One light catching. Even the first 0.06 s alone is 9.8 dB from the Stray Hand's opening and 12.1 from *Ticking*'s. |
| `mob-cloth-strike` | **PASS** | Keep the soft soil sound (4.2 dB). Even closer is cloth beaten (3.6), but that has a second thump at 0.22 s, after the strike has died away. |
| `mob-wood-strike` | **PASS** | Timber should sound like timber (4.5 dB). The knock dies in 0.10 s, half the time of `hurt` (6.5 dB away). |
| `mob-jelly-strike` | **PASS** | Three bubbles fall in quick steps. `hurt` holds its two notes together (5.8 dB away). |
| `mob-metal-strike`, `mob-stone-strike`, `mob-ice-strike` | **PASS all three** | Each is at least 8 dB from every warning. Ice is close to a pick hitting ore (6.7), but its pieces rattle on for 0.25 s against the pick's 0.09 s. |
| `letter-batted` | **PASS** | The slap marks the return straight away. Its flutter is at least 8.4 dB from a Mob warning. |
| `postman-bow`, `map-read` | **PASS both** | The bow sinks, the map unfolds twice 0.20 s apart and is smoothed flat. The Moth Lamp climbs (6.8 and 6.9 dB away). Keep two folds, since the map is also 6.5 dB from Toll's three strokes. |

**Can I tell I lost health when I land?** The three landings are 4.7, 5.7 and 5.5 dB from `hurt`. At play levels `hurt` is 19.5 LU louder (−22.5 against −42 LUFS) and rings for 0.20 s. I started both together with a pick hitting or breaking stone and added one blow. Three landings × six pick sounds × six blows × five starts (−100, −50, 0, +50, +100 ms) gave 540 mixes without music. In all 540, **your own hurt** led by 6 dB in at least one third of an octave in every active window of the [Composer's test](../tools/compose_world_sounds.py) (`stands_out`, silence excluded).

**A friend's hurt** plays at half volume. Against a full blow it lost some windows in 24 mixes, keeping only 56% in the worst. Apply [rule 5](#what-had-to-be-settled-first) when a nearby friend's half-volume `hurt` plays. Turn Mob **strikes** down 6 dB in 0.01 s, hold until 0.20 s from the start of `hurt`, then restore over 0.05 s. Leave warnings alone. That kept every active window in all 540 mixes. Check this in `GameSoundTests` when wired.

**If healing breaks off,** let the rise die in 0.01 s and never play the final note, even if the break comes just before 0.8 s. Start the note only on success.

**Keep the levels.** Stone takes a hit at −39.7 LUFS and breaks at −34. Jump and land (−43, −42) can disappear under a pick. Dash (−38) and the thread (−35 up, −39 down) answer a deliberate move. Healing (−34) lasts longer but comes less often. Blows (−30.1 to −27) stand above a break and below your own hurt. The six Mob warnings led in every active window over repeated jumps and landings, dashes, swings or heals. Against blows the lowest was the Silt Diver's last bubble at 80%, followed by its full silence.

**Three questions for the user's ears.** Keep the run and the thread. Replace the question about weight with a test of harm. File 6 has no `hurt` in it yet. Add one short blind comparison at game levels before asking the first question, with the answers hidden.

1. With the pick going, which landings cost you health? Mix the same landing and cloth blow with and without `hurt`, in shuffled order.
2. At 18.9 s, eyes shut, when does the thread catch and when does it let go?
3. Replay the run at 29.7 s. Which move, if any, would you turn down first?

### The Game Director's verdict on file 7

2026-12-26, on `2891aac1` and [the measurements](sounds/README.md#7-the-first-six-traps-and-the-forge). **All 20 sound entries PASS** (including all five pin pitches) by the rules, names and measured numbers. I cannot hear them; the user's ears decide whether they work in play.

| Sound | Verdict | What a player can go by |
|---|---|---|
| `pin-organ-warning` | **PASS** | Ends at 0.58 s (0.60 s in 3C), 95% mean / 92% worst on top, sharpness −28.8 dB, and 11.0 to 13.6 dB from other warnings in its first 0.2 s. |
| `spring-plate-warning` | **PASS** | Ends at 0.49 s (0.50 s in 3C), 100% on top, sharpness −29.9 dB, and at least 10.8 dB from other warnings in its first 0.2 s. |
| `hour-weight-warning` | **PASS** | Ends at 0.89 s (0.90 s in 3C), 99% mean / 97% worst on top, sharpness −28.5 dB, and 7.9 dB from `bell-toll-warning` in its first 0.2 s (34 continuous links under a hum vs three strokes 0.30 s apart). |
| `steam-valve-warning` | **PASS** | Ends at 0.70 s (0.70 s in 3C), 96% mean / 93% worst on top, quietest sharpness (−33.4 dB), and at least 10.3 dB from other warnings in its first 0.2 s; steady pitch avoids the Walking Kettle's wobble. |
| `popper-mine-warning` | **PASS** | Ends at 0.90 s (0.90 s in 3C), 99% mean / 97% worst on top, sharpness −26.6 dB (softer than the Wick Snipper's −26.3 dB), and at least 9.2 dB from other warnings in its first 0.2 s. |
| `pin-organ-pin-1..5` | **PASS all five** | Five descending pipes to D, always in order; at least 7.8 dB from every warning, Rarity, Block and move. |
| `pin-organ-stone` | **PASS** | 0.14 s at −36.0 LUFS. Closest to `place-ore-3` (5.0 dB), which answers your own press, and at least 7.3 dB from every warning. |
| `pin-organ-hits` | **PASS** | 0.20 s at −29.2 LUFS (12.8 LU louder than `land-2`, 5.2 dB away); at least 7.4 dB from every warning. |
| `pin-organ-rests` | **PASS** | Five soft clicks over 2.00 s ending in a lock snap at −40.3 LUFS; unmistakable rhythm and at least 7.3 dB from every warning. |
| `trip-thread-touched` | **PASS** | Dry 0.10 s cord with no note, so it never mimics `tether-hold`; at least 8.4 dB from every other sound. |
| `spring-plate-throws` | **PASS** | 0.42 s pitch drop right after the 0.50 s click; at least 8.0 dB from every warning. |
| `hour-weight-falls` | **PASS** | Cut within 0.01 s on landing; at least 7.4 dB from every warning. |
| `hour-weight-lands` | **PASS** | Heavy 0.60 s thud at −26.6 LUFS (15.4 LU louder than `land-3` at 4.7 dB); at least 8.1 dB from every warning. |
| `hour-weight-rolls` | **PASS** | 1.00 s loop with a 4 Hz wobble at −28.0 LUFS (faded in 0.01 s on stop). 5.4 dB from `hurt`, which is 5.5 LU louder and holds two clashing notes for 0.20 s; at least 9.9 dB from every warning. |
| `hour-weight-wall` | **PASS** | 0.70 s stop at −26.3 LUFS after the roll; at least 9.8 dB from every warning. |
| `steam-valve-jet` | **PASS** | 1.50 s steady jet at −27.0 LUFS leaving 1500–2700 Hz open so Mob warnings stay 96–100% on top; rule 1 protects boss warnings while it runs. |
| `steam-valve-ends` | **PASS** | 0.60 s tail at −37.0 LUFS; 4.2 dB from `bell-toll-warning` by spectrum, but over 14 LU softer than warnings and only two quiet drips after a 1.5 s hiss. |
| `popper-mine-bang` | **PASS** | 0.80 s boom at −25.5 LUFS, at least 10.8 dB from every warning; `moth-lamp-warning` stays 88% on top over repeated bangs and all other Mob warnings 90–100%. |
| `forge-grows` | **PASS** | 2.10 s of two iron hammer blows, bellows breath and a warm D4–A4–D5 chord with no bell ring; at least 7.5 dB from every warning. |
| `iron-bar-done` | **PASS** | 0.95 s water quench then iron clink and D4–A4 at −34.0 LUFS; 6.7 dB from `bell-sweep-warning` only at equal loudness, against a Loud 6 falling sweep, and plays only when smelting finishes. |

**Rule 1 now covers the acts of traps.** Trap warnings stay at full volume so a trap warning during a boss warning is never hidden, while all trap acts (`pin-organ-*`, `trip-thread-touched`, `spring-plate-throws`, `hour-weight-*`, `steam-valve-jet`, `steam-valve-ends`, `popper-mine-bang`) dip 6 dB on the same 0.05 s / 0.2 s envelope as digging, placing and picking up. To prove it, run `warnings_over` (`stands_out`) in [compose_world_sounds.py](../tools/compose_world_sounds.py) with each trap-act train in `trap_trains` scaled down by 6 dB over the Bell's music and confirm `bell-toll-warning` and `bell-snare-warning` over `steam-valve-jet` recover close to their music-alone marks (92% and 86%), then test trap acts under rule 1 in `GameSoundTests`.

**Healing in two files and a friend's strike at −6 dB (rules 6 and 7) are both right.** Splitting healing into `heal-rise` (0.80 s, 7.0 dB from the nearest warning) and `heal-done` (0.55 s, 10.0 dB from the nearest Bell warning) enforces rule 6 cleanly so broken-off healing never plays the success note. Keeping a Mob's strike on a friend at −6 dB (never −12 dB when rule 5 also holds) matches the *near* rule, lets you hear at once whom the Mob struck without burying the sound, and keeps all 540 friend-`hurt` overlap checks clear.

**The one new question for the user is worth their time.** Asking at 0:00 what each of the five warnings sounds like it is about to do tests the only thing numbers cannot prove—whether human ears read each 0.5–0.9 s warning as the right danger—and keeping it in section 7 preserves the short five-question focus at the top.
