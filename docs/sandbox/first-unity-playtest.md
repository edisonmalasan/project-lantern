# First evening in the World

**Never run in Unity yet — this guide is for two players holding it on the first night once the build starts.** You need **two PCs on one home network**. Steam invitations do not open this World yet.

**Before you start.** On Windows, open Command Prompt, type `ipconfig`, and read the IPv4 Address line under your Wi-Fi or Ethernet adapter. Your friend types that address into **`Host address`**.

**Trying it alone first.** Start the game twice on your PC. In the first window press **`Play your World`**. In the second, type `127.0.0.1` into **`Host address`** and press **`Join a friend`**. The second window has its own character.

### Buttons (the only time you need this list)

| What | Keyboard and mouse | Controller |
|---|---|---|
| Walk | A, D, or Left and Right arrows | Left stick |
| Jump | Space | A |
| Drop down through a Platform | Tap S or Down arrow (hold for all) | Tap Left stick down (hold for all) |
| Dash | Left Shift or K | RB or B |
| Aim | Mouse | Right stick |
| Use (dig, cut, place, pick back up) | Left mouse or H | RT |
| Tether (swing, or pull a friend) | Right mouse or L | LT |
| Choose a bar slot | 1 to 8, or Mouse wheel | D-pad Left or Right |
| Swap to or from Stray Hand | Q | Tap LB |
| Pause menu | Escape | Start |
| Fullscreen window | Alt + Enter | — |

### 1. Start, walk, and pull each other
1. First player: press **`Play your World`** to wake beside a lit Lamp.
2. Second player: type the IP address in **`Host address`** and press **`Join a friend`**.
3. Walk left and right on the flat grass.
4. Try short hops, full jumps, and dashes.
5. Switch through slots 1 to 3 (tools, Stray Hand, two Lamps).
6. Aim at your friend and tap Tether to pull them.
7. Hold Tether on your friend to swing.
8. Have the pulled friend jump or dash to break free.

- *Look for:* Crisp stops, no Bell music, and both players moving smoothly.
- *How did it feel?* How did moving, jumping and pulling your friend feel — anything sluggish, slippery or surprising?
- *Write down if this happens:* _______________________________________________________________________

### 2. Steps, Platforms, and the high ledge
1. Walk up and down the grass steps without jumping.
2. Jump up the three Platforms.
3. Tap Down to drop back through the Platforms one floor at a time, or hold Down to drop through all of them.
4. Jump left from the top Platform onto the lit ledge above the rock.
5. Have your friend wait on the lowest Platform right below that ledge.
6. Aim down at your friend and tap Tether to pull them up beside you.
7. Try swinging from the Hook above the ledge too.

- *Look for:* Steps climb smoothly, and nobody jumps up from below.
- *How did it feel?* How did dropping through Platforms and pulling your friend up feel?
- *Write down if this happens:* _______________________________________________________________________

### 3. Three tall trees and the wide chasm
1. Aim overhead and hold Tether to swing from tree Hook to tree Hook.
2. Keep swinging across the wide chasm ahead using the two Hooks above it.
3. Drop to the bottom once and climb the three left-wall Platforms out.

- *Look for:* A ring highlights the Hook ahead cleanly, and you can climb out.
- *How did it feel?* How did chaining swings across the trees and chasm feel — where did speed carry or drop?
- *Write down if this happens:* _______________________________________________________________________

### 4. Digging, loose ground, and building back out
1. Aim Tether at pale Silt and Rubble to see your thread slip off.
2. Choose slot 1 and hold Use to dig Silt and Rubble.
3. Chop down the lone tree with slot 1.
4. Climb the grassy hill and dig down to flecks of Brass ore.
5. Pick up the drops and choose Meadow soil or Timber in your bar.
6. Jump, aim at the space your feet just left and press Use. Land on the new Block. Repeat to climb out.

- *Look for:* Soft earth breaks fast, loose Rubble falls, and pickups land in your bar.
- *How did it feel?* How did digging soft ground versus stone feel, and what stood out when placing Blocks?
- *Write down if this happens:* _______________________________________________________________________

### 5. Dark cave, houses, deep room, and swinging home
1. Drop down the Platform shaft into the dark cave.
2. Choose slot 3 and Use to set a Lamp in the middle.
3. Jump to grab the cave Hook and swing, then dig the Brass ore.
4. Take your Lamp back with slot 1, then climb back out.
5. The doors are shut. Stack three Blocks of Meadow soil or Timber, leaving two empty spaces between the stack and the first house. Stop on top, then hold Jump and Right together to reach the roof. Jump across to the next roof and fill the hole beside you.
6. Cross the patio and climb down the far right shaft.
7. Follow the warm glow down into the deep room below.
8. Switch back to slot 1 to mine its Brass ore, then climb the Platforms back to the grass.
9. From the patio, swing west along all the high sky Hooks home.
10. Finish with **`Leave`** and **`Save and leave`**, then reopen **`Play your World`**.

- *Look for:* Warm light pulls you below the cellar, sky Hooks reach home, and edits save.
- *How did it feel?* What drew you into the cave and lower room, and how did the trip back home feel?
- *Write down if this happens:* _______________________________________________________________________

**Not in tonight's build yet (do not hunt for these):** Steam invitations for Worlds, the full Bag screen, crafting, opening chests or doors, sleeping in beds, naming characters or worlds, random Worlds, enemies, bosses, Stray Hand combat, townsfolk, day and night, falling hurt, Ghost revives, active cellar traps, music, and painted Meadow art.

---

## Fault checklist (for whoever looks for the cause)

Updated 2026-12-28 by the Level Designer (AI) for [the fixed 200 × 100 World](first-playtest-world.md) (`FeelWorld`, with the sky hooks, Station 2 pull ledge, deep pocket, and Cellar 10 lamp) and `origin/feat/unity-world` (`bde28584`), merged with `origin/next-playtest` (`U2`, `U4b`, `U5`, `U6`, `U8`). **No Unity code here has compiled or run yet.** [The approved design](../design.md), [the Step 0 playtest guide](../playtest.md) and [STATE.md](../STATE.md) stand untouched.

### 1. Before anybody compiles or runs (`waiting-for-unity.md`)

See [Waiting for a running Unity](../agents/waiting-for-unity.md) for the full compile, PlayMode, and asset checklist on `feat/unity-world`. Briefly, before two people sit down:

1. **Unity builds cleanly on a PC or in Unity Cloud** (`#15`): `./game` on `feat/unity-world` compiles with zero errors, `Assets/Lantern/Scenes/World.unity` exists in Build Settings alongside `StartScreen` and `Playable`, and the PlayMode suites (`TetherTests`, `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests`, `SpiritFigureTests`) pass.
2. **Budgets hold in a built game** (not just in the Editor): development build stays **under 1 GB** memory, 1 dug Block updates mesh + light in **under 2 ms**, no frame exceeds **16 ms**, and the 51/52 BC7 cut art sheets import cleanly (`PlainLook` includes open doors, floor/ceiling slopes, half Blocks, and bare soil's broken pale line).
3. **Two PCs on the same home network:** **Steam invitations are disabled for `Play your World`** (`overSteam = !world` in `GameSession.cs`). Write down the Host PC's local IPv4 address for `Host address` (to try it alone, start the game twice on one PC and join `127.0.0.1`: the second window keeps its own character in the folder `FirstEvening-second`).

#### Real controls and screen (`Controls.txt` `# World:`, `DeviceInput.cs`, `WorldControls.cs`, `LanternTether.World.cs`)

| Action | Keyboard and mouse | Controller | Notes |
|---|---|---|---|
| Move / Climb slope | `A` / `D` or Left / Right arrows | Left stick | `1`-Block steps stop; 45° floor slopes walk cleanly (`GridMover`) |
| Drop through `-` Platform | Tap `S` or Down arrow (hold for all) | Tap Left stick down (hold for all) | `LanternMovement.dropThrough` drops on Down alone (no Jump needed); holding continues through lower Platforms |
| Jump | `Space` | `A` (South) | Tap for a low hop; hold for full `3.5` |
| Dash | `Left Shift` or `K` | `RB` or `B` (East) | `RT` removed from Dash in World; refreshes on ground or Tether swing |
| Use (dig, cut, place, take back) | Hold or press `Left mouse` or `H` | `RT` | Aim with Mouse or Right stick (`WorldAimView` frame) |
| Tether (hold to swing, tap to pull friend) | `Right mouse` or `L` | `LT` | `LB` removed from Tether in World; aim shows cyan `hook-ring`; Jump/Dash breaks pull |
| Give Light (while Tether holds a friend) | Hold `F` | `Y` (North) | Active via `DeviceInput.heal` + `LanternTether.ReadWorldLight` (listed under `# World:` in `Controls.txt`) |
| Quick bar (`8` slots) | Keys `1`..`8` or Mouse wheel | D-pad Left / Right | `D-pad` removed from Move in World; `1` = auto tool, `2` = Stray Hand, `3` = `2` Lamps, `4..8` = empty (`Q` / tap `LB` swaps weapon) |
| Menu | `Escape` | `Start` | `Resume`, `Controls`, `Settings`, Host: `Save and leave` / Guest: `Leave` (`Alt + Enter` full screen) |

*Note on the quick bar:* `WorldBarView.cs` draws two letters per slot until item art lands (e.g. `La` for `Lamp`, `SH` for `Stray Hand`) and shows the full name + count (`Lamp × 2`) above the bar.

#### Page-vs-code contradictions checked against `origin/feat/unity-world` (`cd558e8a`)

- `docs/sandbox/first-world-ui.md:13` lists `Invite (Steam Host)` in `PauseMenu.cs` and Stage 1–2 bindings (`B`, `X`, `Z`, `Tab`, `R`, `G`), whereas `GameSession.cs` + `PauseMenu.cs` hide `Invite` in `Play your World` (home network only) and `WorldControls.cs` only binds `1`–`8`, wheel, D-pad, `Q`/`LB`, and `Use`.

---

### 2. Station fault table in `FeelWorld` (`30–40` minutes for two)

Start on **Host PC** with **`Play your World`** (`"Opening your World..."` — opens `"First evening"`, character `"Wick"`). On **Guest PC**, enter Host IP in **`Host address`** and press **`Join a friend`** (`"Going to your friend..."` → `"The World is coming. One moment."`). Expected landing spot: `(11.5, 51.4)` beside First Lamp `(10, 51)`.

| Order | Station & Place (`x`, `y`) | What to test together | Expected behaviour | Fault to log |
|---:|---|---|---|---|
| **1** | **Start & flat run** (`2..25, 51`) | Run left/right, tap vs hold jump, dash, switch quick bar `1..8`, try digging First Lamp `(10, 51)`, and Tether each other. | Crisp start/stop (`9` Blocks/s); `(10, 51)` refuses (`"The first lamp always stays."`, `dig-refused`); `bar-choose` pip stays local; friend moves smoothly without `Bell` music. | Friend missing or wrong size (`0.8 × 0.8`), Bell fight music plays, or you hear the friend's quick-bar clicks. |
| **2a** | **Steps & stone overhang** (`26..43, 51..57`) | Walk `d` steps (`26..35`) without jumping; walk under `#` stone overhang (`37..39, 56..57`) over stone mound (`51..52`); try jumping onto lit perch `(37..42, 57)` (`L` at `(39, 58)`, `o` at `(39, 62)`). | Smooth walk over cut 45° slopes (`Slopes.ShapeAt`); **neither player can jump up to `y = 58`** from Station 2 or `(44, 54)`. Leave Player B at `(44, 54)`. | Spirit snags on cut slopes, or jumping from below reaches `58`. |
| **3 & 2b** | **3-tier `-` tower, drop-through & friend pull** (`44..56, 48..59`) | Player A climbs `-` (`53 → 56 → 59`), taps Down to drop one `-` at a time and holds Down to drop through all into pit `48..51` (floor `47`), jumps `3` out, climbs back to `(48, 59)`, lands on `(40..42, 58)`, tests `(39, 62)`, and **taps Tether (`<= 0.18 s`) to pull Player B from `(44, 54)`** (`5.00..5.66 <= 6`). | Tap Down drops one `-`; hold Down drops past several `-`; pit jump clears `y = 50`; Player A pulls Player B cleanly onto `(40..42, 58)` without clipping or falling (`tether-friend`). | Head clips `-` from below, tap Down drops past multiple `-`, pit traps you, or Tether pull fails/drops Player B off the ledge. |
| **4** | **Three oaks & `14`-wide chasm** (`57..95, 41..56`) | Swing oak-to-oak (`59, 67, 75` at `56`), then cross `14`-Block gap (`78..91`) via `(81, 55)` & `(88, 55)`. Fall to pit floor (`y = 41`), climb west `-` (`78..80`, `43/46/49`) back to `(77, 51)`, and try digging `Frame` `E`. | `hook-ring` locks ahead without flickering; pit shows daylight sky; west `-` climbs safely out; `14` gap is impossible by jump + dash alone. | Hook aim flickers between hooks and dirt, falling traps you, or jump + dash clears `78..91` without swinging. |
| **5** | **Soft vs Firm vs Hard ground** (`96..107, 46..51`) | (1) Tether Silt `s` (`97..99`) & Rubble `r` (`100..102`). (2) Hold Use with `1` on `s` & `r` (`3.0/s`). (3) Undercut `r` (`loose-trickle` → `loose-lands`), and support one block before fall. (4) Strike ColdIron `i` `(104..105, 51)` & HardStone `h` (`103..106`). Watch pickups & U10 swings. | Tether refuses (`"Too loose. Your thread slips off."`); `r` trickles and falls (or stays silent if supported); `i`/`h` refuse (`"Too hard. This needs a pick with power 3."`); pickups land in bar. | Tether holds `s`/`r`, undercut `r` floats in air, digging outruns walking, `i`/`h` break, or friend misses swing animations. |
| **6** | **Tree, brass shaft & building out** (`109..125, 48..56`) | Chop **Tree `T` (`110, 51..55`)** (`o (110, 56)` stays), climb `d` hill (`112..125`), dig shaft (`Reach = 5`) to BrassOre `v` (`117..120, 48..49`), pick up ore, switch quick bar (`4..8`) to dug `MeadowSoil`/`Timber`, jump and place each Block in the space your feet cleared, try holding `Use` between jumps (`0.16 s` between placements), and re-dig placed Blocks. | `dig-timber-hit` → `tree-falls` drops Timber; digging feels instant and shows tool angles; placed Blocks push smoothly (`0.16 s`) and open cleanly when dug back up. | `tree-falls` silent, shaft cuts off-target Spot, `0.16 s` placing skips cells, or placed Blocks cannot be re-dug. |
| **7** | **Dark cave & First Lamp** (`126..150, 35..43`) | Drop down `127..130` (`-` `50..37`) into Cave 7 (`135..148`). Note darkness past own glow. Place `Lamp` (`3`) at `(130, 35)` (far wall `148` stays dark), press `1` to pick up (`lamp-off`), place at `(141, 35)` (`lamp-on`), swing on `(142, 42)`, mine `v` (`149..150, 36..38`), take Lamp back, climb up `127..130`. | Cave `0` ambient light; `(141, 35)` lights `(135, 35)` and `(148, 35)`; only player touching new lamp hears `lamp-touched`; `WorldGround` keeps flames bright. | Daylight or Cellar 10 light leaks in, dark overlay dims UI/flames, Lamp won't come back on press, or `(142, 42)` sight breaks. |
| **8a, 8b & 9** | **Two houses, roof gap & Patio** (`150..187, 50..56`) | Stack three Blocks at `(147, 51..53)`. Both make a full jump from rest on the stack onto roof `#8a` (`150..161`), then across to `#8b` (`164..175`). Stand beside `(169, 56)`, fill it with dug `d`/`#`/`Timber` and cross Patio `176..187` (`c`, `KK`, `BB`, `L` `(185, 51)`). *(Doors/Chests/Beds stay inert.)* | `(169, 56)` plugs cleanly under roof hooks `(167, 62)` & `(175, 62)`; plain objects render behind player flames. | Cannot reach or fill `(169, 56)`, or built walls/objects draw over player flames. |
| **10** | **Trap cellar & lit deep pocket** (`168..195, 22..44`) | Drop down `192..195` (`-` `50..37`) past entry **`L` `(189, 35)`** (`30` at `(179, 35)`), pass un-wired `P`/`t`/`:`, see **`48` warm light spilling up** from `(169..170, 34)`, drop `-` (`34..26`) into **Deep Pocket (`169..180 × 22..31`)**: `L` `(173, 28)` (`86` at `174, 24`), hook `(175, 29)`, `v` (`178..180, 25..26`), `i` `(174..175, 23)` & `h` (`172..177, 22..23`), climb `-` back to `193, 51`. | Entry light shows cellar; pocket spill draws you down; `(175, 29)` grabs from floor `(175, 24)` (`5.1 <= 6`); `i`/`h` refuse (power `3`); `-` exits cleanly without tools. | Cellar entrance stays dark, pocket light fails to spill up, `(175, 29)` out of reach, or pocket traps you. |
| **Return & Save** | **Sky hooks (`183 → 88 → 6`) & 2-PC leave/reload** | From `(183, 51)`, swing west along all **12 sky hooks** (`183, 56 → 175, 62 → 167, 62 → 160, 62 → 152, 62 → 144, 56 → 136, 56 → 128, 56 → 119, 62 → 110, 56 → 102, 56 → 95, 56 → 88, 55`) to Base. Test sound fade `> 16` apart, Guest `Leave` & rejoin (`< 5 s`), then `Leave`, Host `Save and leave`, and reopen `Play your World`. | Smooth `7..9` Block hops (`<= 5.1` overhead over ground, `5.5` over `57` roofs) both ways; far sounds fade cleanly; late rejoin `< 5 s` with no doubled audio; edits and bar persist. | Sky hooks clip `#8b`/hill roofs, far sounds stay full volume, rejoining doubles audio, or saved edits/bags vanish. |

---

### 3. Eight questions about feel (tied to place & number)

| # | Question | Where in `FeelWorld` | Number we change from the answer |
|---:|---|---|---|
| **1** | Does starting to run feel sluggish or stopping feel slippery (`runSpeed`, start/stop)? | Station 1 (`2..25, 51`) | `runSpeed` (`9`), `groundAcceleration` (`90`), `groundDeceleration` (`110`) in `game/Assets/Lantern/Settings/Movement.asset` |
| **2** | Do tap vs held jumps (`Space`/`A`) give clean height control, and does tapping vs holding Down drop one `-` cleanly or fall through all? | Station 3 (`44..56, 48..59`) | `jumpHeight` (`3.5`), `timeToApex` (`0.36`), `jumpReleaseMultiplier` (`0.45`), `fallGravityMultiplier` (`1.7`), `stickThreshold` (`0.25`) in `Movement.asset` |
| **3** | When chaining swings, does `hook-ring` pick the hook ahead without flickering, and does letting go carry the right speed? | Station 4 (`59..95`) & sky return (`183 → 88`) | `reach` (`6`), `aimHelpDegrees` (`40`), `looseAimDegrees` (`80`), `nearnessWeight` (`0.5`), `swingPush` (`22`), `releaseJumpSpeed` (`13`), `releaseAirDrag` (`6`) in `Tether.asset` |
| **4** | When pulling your friend onto the perch (or snapping free with jump/dash), does the `0.18 s` tap window vs hold feel clear? | Station 2 ledge (`(41, 58)` ↔ `(44, 54)`) | `tapTime` (`0.18`), `pullSpeed` (`18`), `pullTime` (`0.5`), `pullEndSpeed` (`8`) in `game/Assets/Lantern/Settings/Tether.asset` |
| **5** | Does digging feel instant, with soft earth (`s`/`r`) clearly snappier than stone (`d`/`#`) without outrunning a walk? | Station 5 (`96..107`) & Station 6 (`112..125`) | `LooseSpeeds` (`3f`), `FirmSpeeds` (`1.5f`) in `game/Assets/Lantern/Rules/Digging.cs`, and `Body.Reach` (`5f`) in `Body.cs` |
| **6** | While placing Blocks to climb out of your shaft (`0.16 s` hold) and swapping with `1..8` / `Q` / wheel, do controls stay out of each other's way? | Station 6 shaft (`112..125`) & `#8b` gap `(169, 56)` | `PushSeconds` (`0.16`) in `game/Assets/Lantern/Rules/WorldHand.cs` |
| **7** | Does Cave 7 feel dark enough to need a Lamp, and does the pocket glow (`48` at `(170, 35)`) pull your eye downward? | Cave 7 (`135..148 × 35..43`) & Pocket (`169..180 × 22..34`) | `Full` (`60`), `DaylightInTheBright` (`10`), `Air` (`10`) in `game/Assets/Lantern/Rules/Light.cs` and `Lamp` shine (`12`) in `ObjectType.cs` |
| **8** | When rubble falls, picks bounce, pickups fly in, and two players work apart, do the sounds and short bottom lines read clearly without clutter? | Station 5 (`100..105`) & 2-PC separation (`> 16` Blocks) | Volumes/ranges in `docs/sounds/first-world.json` and `2 s` / `5 s` toast timers in `game/Assets/Lantern/Runtime/Hud/WorldBarView.cs` |

*(Plus the co-op pacing question in [first-world-pacing.md](first-world-pacing.md): **"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"**)*

---

## Part 2 — Later evenings (Steps 2 and 3, after the shell & Boss slices land)

Keep this second part for **later evenings** once Mobs, crafting, Bag/Chest/Door UI, Crumb, Bright/Dim, and Old Hush / Great-Uncle Gulp are wired in Unity (`#45`–`#60`). Nothing below runs in `feat/unity-world` yet. **It is measured against [the first two hours](first-two-hours.md)**, whose minutes are the World's clock with nobody asleep: write down that clock, not the one on the wall.

### A whole evening without hints

Try one first-time player alone, then two first-time friends together from the start in another fresh World. Use fresh characters on Normal and the same build. Compare [the two walks](first-two-hours.md#two-players-and-one-minute-by-minute) **afterwards**. Keep the prepared saves and instructions below for separate checks. A guided fight cannot fill a missing first on this sheet.

Say “This is your World. Play as you would at home. You can stop when you want.” At first control start a timer alongside the World clock. Note any sleep, break, reload or help given. Stop at 120 minutes or when they choose to leave. Before asking anything, write down their last words about coming back. Ask the friends separately.

### Later Parts A–E

Always the World of step 2, `800 × 240`: the `400 × 120` World has no Crumb and no crooked house. Parts A to D take 50 to 60 minutes. **Part E is an evening of its own.** Best of all is one whole evening of two hours from minute 0, nobody helping: then only the sheet below counts.

- **Part A — Alone: Dig, swing and set up camp (`15` min; Bright 1):** Start a new World, break Scrap heaps, fell a tree, craft a Workbench, dig down when Crumb knocks (minute 4), swing across oaks, and begin a room before Dim 1 (minute 15). *Watch:* whether anybody runs into the City before it is dark, and whether anybody sees the smoke from minute 12 on or hears of the house from Crumb.
- **Part B — Alone: First Dim, a bed, and going down (`15` min; Dim 1 → Bright 2):** Survive Dim 1 (Crowcoats, Owlets, Moles), visit the crooked house (`Nobody Home`), watch Crumb move in, make a House bed and rest in it, dig into the Sunk City for brass and lampcaps, **and come home by holding Heal**. *Watch:* whether they find out by themselves that holding Heal brings them home.
- **Part C — With a friend: Connect, roam, dig and swing together (`12–15` min):** Invite over Steam ([steam-testing.md](../steam-testing.md)), dig side by side toward Whitewood or Dunes, Tether/pass Light, and look for Peg. The `3C.2` Pin organ + Trip thread cellar is step 3; try it here once it is wired.
- **Part D — With a friend: One real fight and coming home (`12–15` min):** Keep [a prepared save](first-playtest-world.md#2-the-prepared-world-for-part-d-one-real-fight-and-coming-home) ready (`Forge 2`, `Bright 3`); upgrade a stage-2 weapon, wake and fight **Old Hush** (`Bell` at `490`, `90` Blocks east) or **Great-Uncle Gulp** (`284`, `116` Blocks west), revive a Ghost, bring drops home, and reload.
- **Part E — The first Night of Lost Things (`15` min; once alone, once with a friend):** Another prepared save, **minute 85, 2 minutes before Dim 4**: as in Part D, but Old Hush fell in Bright 3, both have the Reel, a weapon of stage 2 and 2 Rest potions, and nothing is built within 10 Blocks of the stall. Say nothing about twins, tickets or the Lost Postman. Stop a few minutes after dawn. *Watch:* the first pair, the first thing that turns cross, the first throw of letters, and what they do once they have *The Other Boot*.

### Later observation sheet (for Steps 2–3 Worlds)

One for each player. Worry beyond the number in brackets. For each blank distinguish a missing feature, no opportunity, a missed clue, a failed attempt and choosing something else. A player without a Map letter cannot tell us how well the arrow works.

```text
Player: _____________  Date: ________  Build zip: __________________  Steam / LAN: ______
Part(s) or whole evening: ____________  Alone / with ____ friends
Seed ___ Host / Guest ___ Trial rules in build ___ First control ___ Breaks / help ___ Stop ___
Real minutes played        15      30      45      60      75      90     105     120
World day and hour        ____    ____    ____    ____    ____    ____    ____    ____
Light / coins if visible  ____    ____    ____    ____    ____    ____    ____    ____
Last new thing            ____    ____    ____    ____    ____    ____    ____    ____
Trying now / waiting      ____    ____    ____    ____    ____    ____    ____    ____
Who paid Light at each rescue ___ Bun cold / replaced ___ Who waited for Peg or ore ___
Key worn ___ Bed rested in ___ New lamp touched ___ Intended / actual return ___ Refusal ___
Night warning ___ Opened ___ First letters ___ Tickets per pair ___ Who saw the arrow ___
[ ] ASKED TO KEEP PLAYING OR NAMED WHAT THEY WANT TO DO TOMORROW (UNPROMPTED)
    Quote: _____________________________________________________________________________

WHAT TO WATCH (tick or tally; record minute of each First)
  Dig & build:  [ ] Dug smoothly   [ ] Placed Blocks/walls without fighting controls   [ ] Built a valid room
  Tether:       [ ] Swung on oaks/Blocks unprompted   [ ] Snagged floor by mistake (tally: ___)
                [ ] Tethered friend / revived Ghost unprompted   [ ] Laughed when Tether went wrong
  Firsts clock (World's minute):
    Bright 1    Workbench ___ (6) | Crumb ___ (14) | Tree swing ___ (25) | Wears a find ___ (25)
    Dim 1       Crooked house: went in ___ (Dim 2), beaten ___  tries ___ | falls in Dim 1 ___ (4)
    Home        Own bed ___ (50) | Holds Heal to go home ___ (never)   by mistake (tally: ___)
    Below       City ___ (not before 15 with all, 40) | Peg free ___ (not before 15, 60)
                Took the bun ___  it was warm / cold / forgotten   Said it was too far or too hard? [ ]
    Bosses      Weapon of stage 2 ___ (55) | Great-Uncle Gulp ___ (75)
                Old Hush ___ (95)  in the Bright / in the Dim   (after 72 the Night comes at 111)
    Lands       Whitewood ___ | Dunes ___
  The Night:    Opened ___  or waited, because ____________   First pair ___ s after it opened
                Pairs ___  Tickets ___  The Other Boot after ___ s: bought / dropped   Then they: ________
                Lost Postman: batted a letter [ ]  carried one to its door [ ]  fell to him (tally: ___)
                Read a map letter [ ]  and went to the chest [ ]
  Count (first 10 minutes, then any 10 in the City):  Mobs beaten ___ / ___   Hits taken ___ / ___
  Wanted to heal with too little Light (tally): ___   Friend passed Light (tally): ___
  Coins at minute 24 ___ (about 80)  48 ___ (about 500)  96 ___ (about 800)   Last thing bought: ________
  Longest time without anything new (min): ___ (12)  from minute ___   First "what now?" (min): ___
  Slept in a bed to skip a Dim? [ ]  which: ___
  Connection / Steam: Invite worked? [ ] Y [ ] N   Visible lag / wrong Block? _______________

SIX QUESTIONS AFTERWARDS (ask one, wait; never ask "did you like it?" or "was X fun?")
  1. Tell me what happened in your Visit from start to finish.
  2. Which moment stands out most right now?
  3. Was there any point where you were unsure what to do or why something happened?
  4. If you could change one thing about how moving, digging or swinging felt, what would it be?
  5. If we opened this same World again tomorrow, what would you go do first?
  6. When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?

ONE MORE, only about what they played (choose the one where you saw something odd)
  Bun:          What did Crumb want from you, and when did you go?
  Going home:   How did you get back up from the City?
  House:        What made the house give up?
  Night:        What was going on that night? What did you do with your tickets?
  Lost Postman: What did he want?
  Coins:        What are you saving for?
  Bed:          Where did you expect to end up when you held that button? Why there?
  Worn find:    What changed when you put it on? How could you tell?
  Friends:      What could you see that your friend couldn't? How did you meet up again?
  After dawn:   What made you choose where to go next?

VERDICT FOR THIS EVENING
  [ ] CONTINUE: unprompted pull to keep playing or come back tomorrow.
  [ ] CHANGE:   ran cleanly, but flat. Fix first: ______________________________________
  [ ] STOP:     game, save or connection broke. Fix and rerun; do not count this sheet.
```

### What an answer changes

[Changes 1 to 5](first-two-hours.md#what-i-recommend) are made as Trial (Producer, 2026-12-29). So the evening tests them: the first five rows say what we do if it still goes wrong.

| We see | Then |
|---|---|
| Two or more run into the City with the bun before Dim 2, and fall or give up | Crumb has it only once a Forge 2 stands. Nobody asks Crumb for it at all: back to "as soon as Crumb is awake" |
| Old Hush falls after minute 72, and the time until 111 is the longest dull time | The first Night comes in the same Dim, if he falls in the Bright |
| Somebody falls to the Lost Postman before their third pair | He comes after 180 s already. Next step: in the first Night he throws one letter at a time, not three |
| *The Other Boot* within 2 minutes, and nobody brings pairs any more | The stall needs a second thing |
| Nobody goes to the crooked house in the first two Dims, though Crumb tells of it | Crumb says it unasked, once, in the first Dim |
| Coins are only counted, never spent, after minute 48 | A thing for coins in step 2; ask the Game Designer |
