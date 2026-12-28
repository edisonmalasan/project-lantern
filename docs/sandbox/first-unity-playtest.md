# First evening in the World (one printed page)

**Never run in Unity yet — this page is for two players holding it on the first night once the build starts.** You need **two PCs on one home network** (or two copies on one PC). *Home network only — Steam invitations do not open this World yet.*

**Start.** PC 1 presses **`Play your World`** (you wake beside a `Lamp` on grass). Give that PC's home IP address to your friend. PC 2 types it into **`Host address`** (`127.0.0.1` on one PC) and presses **`Join a friend`**.
*Your bar (`1`–`8` or wheel | D-pad Left/Right):* **`1`** auto-picks pick, axe, or hammer; **`2`** is `Stray Hand`; **`3`** holds two `Lamp`s; **`4`–`8`** fill from pickups (`Q` | tap `LB` swaps `Stray Hand`). Pause: **`Escape` | `Start`**; Fullscreen: **`Alt + Enter`**.

### 1. Run, jump, dash, and your friend's Tether
- Run (**`A`/`D` or arrows | Left stick**), hop/jump (**`Space` | `A`**), dash (**`Shift` or `K` | `RB` or `B`**). Try digging the first `Lamp` (**`Left mouse` or `H` | `RT`**) — see *"The first lamp always stays."*
- Aim (**Mouse | Right stick**) at your friend and tap **`Right mouse` or `L` | `LT`** to pull, or hold to swing (jump/dash breaks it; hold **`F` | `Y`** while tied to give Light).
- *See:* Crisp stops, smooth friend movement, no Bell music. *Feel?* Did moving and pulling feel responsive?
- *Write down if this happens:* ______________________________________________________

### 2. Steps, low roof, Platforms, and pulling a friend up
- Walk up/down grass steps without jumping, then under the low rock ceiling (your fire ducks). Climb the three `Platform`s (**`Space` | `A`**), hold **Down** (**`S`/Down | Left stick down**) to drop through one at a time, and jump out of the pit.
- From the top `Platform`, jump left onto the lit ledge above the rock. Leave your friend on the lowest `Platform` below, then **tap Tether** (**`Right mouse` or `L` | `LT`**) from the ledge to pull them up; try the overhead `Hook`.
- *See:* Neither can jump to the ledge from below, yet a friend pulls you up. *Feel?* Were drops and pulls smooth?
- *Write down if this happens:* ______________________________________________________

### 3. Three tall trees and the wide chasm
- Hold **Tether** (**`Right mouse` or `L` | `LT`**) to swing across the three tree `Hook`s, then across the wide chasm ahead. Fall to the bottom once, climb the three left-wall `Platform`s back up, and try digging the `Old wall` (refuses).
- *See:* The ring highlights ahead without flickering; you cannot cross without swinging. *Feel?* Did swings flow and keep speed?
- *Write down if this happens:* ______________________________________________________

### 4. Soft ground, hard stone, a tree, and digging back out
- Aim Tether at `Silt` and `Rubble`: it slips off (*"Too loose. Your thread slips off."*). Hold Use (**`Left mouse`/`H` | `RT`**) with **`1`** to dig them fast, undercut `Rubble` so it trickles and falls (try catching one by placing a block under it), then hit dark `Hard stone` and `Cold iron ore` (*"Too hard. This needs a pick with power 3."*).
- Chop the lone tree (**`1`**), climb the hill, dig down to warm flecks of `Brass ore`, take drops, select `Meadow soil` or `Timber` (**`4`–`8`**), and hold Use to stack Blocks back out — then dig your Blocks down again.
- *See:* `Rubble` falls, pickups appear bottom-right, both see swings. *Feel?* Did digging feel instant and faster on soft earth?
- *Write down if this happens:* ______________________________________________________

### 5. Dark cave, houses, deep room, and swinging home
- Drop down the `Platform` shaft into the dark cave, see darkness past your glow, place a `Lamp` (`3`) near the mouth (far side stays dark), press **`1`** + Use to pick it up, and put it in the middle to light the cave, `Hook`, and `Brass ore`.
- Climb out, fill the missing Block in the second timber house's roof, cross the patio, then drop down the far right `Platform` shaft past its `Lamp` and follow the warm light into the deep room below (`Lamp`, `Hook`, `Brass ore`, `Cold iron ore`), climbing `Platform`s back up.
- From the patio, swing west along all sky `Hook`s home. Walk far apart to test sound fade, have the guest **`Leave`** and rejoin, then finish with **`Leave`** and **`Save and leave`** and reopen **`Play your World`**.
- *See:* No daylight leaks into the cave, warm light draws you down, sky hooks reach home, edits save. *Feel?* Did the dark cave and lower room pull you forward, and did swinging home feel fun?
- *Write down if this happens:* ______________________________________________________

**Not in tonight's build yet (do not hunt for these):** Steam invites for Worlds, full Bag screen, crafting, opening chests/doors or sleeping in beds, naming characters or worlds, random Worlds, enemies, bosses, `Stray Hand` combat, townsfolk, day/night, falling hurt or Ghost revives, active cellar traps (quiet placeholders tonight), music, and painted Meadow art.

---

## Fault checklist (for whoever looks for the cause)

Updated 2026-12-28 by the Level Designer (AI) for [the fixed 200 × 100 World](first-playtest-world.md) (`FeelWorld`, with the sky hooks, Station 2 pull ledge, deep pocket, and Cellar 10 lamp) and `origin/feat/unity-world` (`bde28584`), merged with `origin/next-playtest` (`U2`, `U4b`, `U5`, `U6`, `U8`). **No Unity code here has compiled or run yet.** [The approved design](../design.md), [the Step 0 playtest guide](../playtest.md) and [STATE.md](../STATE.md) stand untouched.

### 1. Before anybody compiles or runs (`waiting-for-unity.md`)

See [Waiting for a running Unity](../agents/waiting-for-unity.md) for the full compile, PlayMode, and asset checklist on `feat/unity-world`. Briefly, before two people sit down:

1. **Unity builds cleanly on a PC or in Unity Cloud** (`#15`): `./game` on `feat/unity-world` compiles with zero errors, `Assets/Lantern/Scenes/World.unity` exists in Build Settings alongside `StartScreen` and `Playable`, and the PlayMode suites (`TetherTests`, `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests`, `SpiritFigureTests`) pass.
2. **Budgets hold in a built game** (not just in the Editor): development build stays **under 1 GB** memory, 1 dug Block updates mesh + light in **under 2 ms**, no frame exceeds **16 ms**, and the 51/52 BC7 cut art sheets import cleanly (`PlainLook` includes open doors, floor/ceiling slopes, half Blocks, and bare soil's broken pale line).
3. **Two PCs on the same network** (or two windows on `127.0.0.1` for a quick solo check): **Steam invitations are disabled for `Play your World`** (`overSteam = !world` in `GameSession.cs`). Write down the Host PC's local IPv4 address for `Host address`.

#### Real controls and screen (`Controls.txt` `# World:`, `DeviceInput.cs`, `WorldControls.cs`, `LanternTether.World.cs`)

| Action | Keyboard and mouse | Controller | Notes |
|---|---|---|---|
| Move / Climb slope | `A` / `D` or Left / Right arrows | Left stick | `1`-Block steps stop; 45° floor slopes walk cleanly (`GridMover`) |
| Drop through `-` Platform | Hold `S` or Down arrow | Left stick down | `LanternMovement.dropThrough` drops on Down alone (no Jump needed) |
| Jump | `Space` | `A` (South) | Tap for a low hop; hold for full `3.5` |
| Dash | `Left Shift` or `K` | `RB` or `B` (East) | `RT` removed from Dash in World; refreshes on ground or Tether swing |
| Use (dig, cut, place, take back) | Hold or press `Left mouse` or `H` | `RT` | Aim with Mouse or Right stick (`WorldAimView` frame) |
| Tether (hold to swing, tap to pull friend) | `Right mouse` or `L` | `LT` | `LB` removed from Tether in World; aim shows cyan `hook-ring`; Jump/Dash breaks pull |
| Give Light (while Tether holds a friend) | Hold `F` | `Y` (North) | Still active via `DeviceInput.heal` + `LanternTether.ReadWorldLight`, though omitted from `# World:` in `Controls.txt` |
| Quick bar (`8` slots) | Keys `1`..`8` or Mouse wheel | D-pad Left / Right | `D-pad` removed from Move in World; `1` = auto tool, `2` = Stray Hand, `3` = `2` Lamps, `4..8` = empty (`Q` / tap `LB` swaps weapon) |
| Menu | `Escape` | `Start` | `Resume`, `Controls`, `Settings`, Host: `Save and leave` / Guest: `Leave` (`Alt + Enter` full screen) |

*Note on the quick bar:* `WorldBarView.cs` draws two letters per slot until item art lands (e.g. `La` for `Lamp`, `SH` for `Stray Hand`) and shows the full name + count (`Lamp × 2`) above the bar.

#### Page-vs-code contradictions checked against `origin/feat/unity-world` (`bde28584`)

- `docs/sandbox/words-step-1.md:30` (`block.platform`) says *"Hold down and jump to drop through"*, whereas `LanternMovement.cs` + `GridMover.cs` drop through on holding **Down alone** (`input.Vertical < -stickThreshold`) without Jump.
- `docs/sandbox/first-world-ui.md:13` lists `Invite (Steam Host)` in `PauseMenu.cs` and Stage 1–2 bindings (`B`, `X`, `Z`, `Tab`, `R`, `G`), whereas `GameSession.cs` + `PauseMenu.cs` hide `Invite` in `Play your World` (home network / `127.0.0.1` only) and `WorldControls.cs` only binds `1`–`8`, wheel, D-pad, `Q`/`LB`, and `Use`.
- `game/Assets/Lantern/Resources/Controls.txt` omits `Heal` / `Give Light` (`F` / `Y`) from its `# World:` list even though `DeviceInput.cs` + `LanternTether.ReadWorldLight` keep it active in the World.
- `docs/sandbox/words-step-1.md` §1 omits `Meadow soil` (`ItemKind.MeadowSoil` in `Item.cs`), even though players dig and place it in `FeelWorld`.

---

### 2. Station fault table in `FeelWorld` (`30–40` minutes for two)

Start on **Host PC** with **`Play your World`** (`"Opening your World..."` — opens `"First evening"`, character `"Wick"`). On **Guest PC**, enter Host IP in **`Host address`** (`127.0.0.1` on the same PC) and press **`Join a friend`** (`"Going to your friend..."` → `"The World is coming. One moment."`). Expected landing spot: `(11.5, 51.4)` beside First Lamp `(10, 51)`.

| Order | Station & Place (`x`, `y`) | What to test together | Expected behaviour | Fault to log |
|---:|---|---|---|---|
| **1** | **Start & flat run** (`2..25, 51`) | Run left/right, tap vs hold jump, dash, switch quick bar `1..8`, try digging First Lamp `(10, 51)`, and Tether each other (`F`/`Y` while tied to share Light). | Crisp start/stop (`9` Blocks/s); `(10, 51)` refuses (`"The first lamp always stays."`, `dig-refused`); `bar-choose` pip stays local; friend moves smoothly without `Bell` music. | Friend missing or wrong size (`0.8 × 0.8`), Bell fight music plays, or you hear the friend's quick-bar clicks. |
| **2a** | **Steps & ceiling slope** (`26..43, 51..57`) | Walk `d` steps (`26..35`) without jumping; walk/crouch under `#` ceiling slope (`37..42, 56..57`) over stone mound (`51..52`); try jumping onto lit perch `(37..42, 57)` (`L` at `(39, 58)`, `o` at `(39, 62)`). | Smooth walk over 1-high steps; flame/body duck under `56`; **neither player can jump up to `y = 58`** from Station 2 or `(46, 54)`. Leave Player B at `(46, 54)`. | Spirit snags on 1-high steps or ceiling slopes, fire pokes through stone, or jumping from below reaches `58`. |
| **3 & 2b** | **3-tier `-` tower, drop-through & friend pull** (`45..56, 48..59`) | Player A climbs `-` (`53 → 56 → 59`), drops through `-` one tier at a time into pit `48..51` (floor `47`), jumps `3` out, climbs back to `(48, 59)`, jumps left onto `(42, 58)`, tests `(39, 62)`, and **taps Tether (`<= 0.18 s`) to pull Player B from `(46, 54)`** (`5.66 <= 6`). | Down drops one `-` at a time; pit jump clears `y = 50`; Player A pulls Player B smoothly onto `(42, 58)` without clipping stone (`tether-friend`). | Head clips `-` from below, holding Down drops past multiple `-`, pit traps you, or Tether pull fails/clips Player B. |
| **4** | **Three oaks & `14`-wide chasm** (`57..95, 41..56`) | Swing oak-to-oak (`59, 67, 75` at `56`), then cross `14`-Block gap (`78..91`) via `(81, 55)` & `(88, 55)`. Fall to pit floor (`y = 41`), climb west `-` (`78..80`, `43/46/49`) back to `(77, 51)`, and try digging `Frame` `E`. | `hook-ring` locks ahead without flickering; pit shows daylight sky; west `-` climbs safely out; `14` gap is impossible by jump + dash alone. | Hook aim flickers between hooks and dirt, falling traps you, or jump + dash clears `78..91` without swinging. |
| **5** | **Soft vs Firm vs Hard ground** (`96..107, 46..51`) | (1) Tether Silt `s` (`97..99`) & Rubble `r` (`100..102`). (2) Hold Use with `1` on `s` & `r` (`3.0/s`). (3) Undercut `r` (`loose-trickle` → `loose-lands`), and support one block before fall. (4) Strike ColdIron `i` `(104..105, 51)` & HardStone `h` (`103..106`). Watch pickups & U10 swings. | Tether refuses (`"Too loose. Your thread slips off."`); `r` trickles and falls (or stays silent if supported); `i`/`h` refuse (`"Too hard. This needs a pick with power 3."`); pickups land in bar. | Tether holds `s`/`r`, undercut `r` floats in air, digging outruns walking, `i`/`h` break, or friend misses swing animations. |
| **6** | **Tree, brass shaft & building out** (`109..125, 48..56`) | Chop **Tree `T` (`110, 51..55`)** (`o (110, 56)` stays), climb `d` hill (`112..125`), dig shaft (`Reach = 5`) to BrassOre `v` (`117..120, 48..49`), pick up ore, switch quick bar (`4..8`) to dug `MeadowSoil`/`Timber`, hold `Use` (`0.16 s`) to stair-build out, and re-dig placed Blocks. | `dig-timber-hit` → `tree-falls` drops Timber; digging feels instant and shows tool angles; placed Blocks push smoothly (`0.16 s`) and open cleanly when dug back up. | `tree-falls` silent, shaft cuts off-target Spot, `0.16 s` placing skips cells, or placed Blocks cannot be re-dug. |
| **7** | **Dark cave & First Lamp** (`126..150, 35..43`) | Drop down `127..130` (`-` `50..37`) into Cave 7 (`135..148`). Note darkness past own glow. Place `Lamp` (`3`) at `(130, 35)` (far wall `148` stays dark), press `1` to pick up (`lamp-off`), place at `(141, 35)` (`lamp-on`), swing on `(142, 42)`, mine `v` (`149..150, 36..38`), take Lamp back, climb up `127..130`. | Cave `0` ambient light; `(141, 35)` lights `(135, 35)` and `(148, 35)`; only player touching new lamp hears `lamp-touched`; `WorldGround` keeps flames bright. | Daylight or Cellar 10 light leaks in, dark overlay dims UI/flames, Lamp won't come back on press, or `(142, 42)` sight breaks. |
| **8a, 8b & 9** | **Two houses, roof gap & Patio** (`150..187, 50..56`) | Pass `#8a` (`150..161`), plug 1-Block missing roof `(169, 56)` on `#8b` (`164..175`) with dug `d`/`#`/`Timber`, cross Patio `176..187` (`c`, `KK`, `BB`, `L` `(185, 51)`). *(Doors/Chests/Beds stay inert.)* | `(169, 56)` plugs cleanly under roof hooks `(167, 60)` & `(175, 60)`; plain objects render behind player flames. | Cannot reach or fill `(169, 56)`, or built walls/objects draw over player flames. |
| **10** | **Trap cellar & lit deep pocket** (`168..195, 22..44`) | Drop down `192..195` (`-` `50..37`) past entry **`L` `(189, 35)`** (`30` at `(179, 35)`), pass un-wired `P`/`t`/`:`, see **`48` warm light spilling up** from `(169..170, 34)`, drop `-` (`34..26`) into **Deep Pocket (`169..180 × 22..31`)**: `L` `(173, 28)` (`86` at `174, 24`), hook `(175, 29)`, `v` (`178..180, 25..26`), `i` `(174..175, 23)` & `h` (`172..177, 22..23`), climb `-` back to `193, 51`. | Entry light shows cellar; pocket spill draws you down; `(175, 29)` grabs from floor `(175, 24)` (`5.1 <= 6`); `i`/`h` refuse (power `3`); `-` exits cleanly without tools. | Cellar entrance stays dark, pocket light fails to spill up, `(175, 29)` out of reach, or pocket traps you. |
| **Return & Save** | **Sky hooks (`183 → 88 → 6`) & 2-PC leave/reload** | From `(183, 51)`, swing west along all **12 sky hooks** (`183, 56 → 175, 60 → 167, 60 → 160, 60 → 152, 60 → 144, 56 → 136, 56 → 128, 56 → 119, 60 → 110, 56 → 102, 56 → 95, 56 → 88, 55`) to Base. Test sound fade `> 16` apart, Guest `Leave` & rejoin (`< 5 s`), then `Leave`, Host `Save and leave`, and reopen `Play your World`. | Smooth `7..9` Block hops (`<= 5.1` overhead if dropped); far sounds fade cleanly; late rejoin `< 5 s` with no doubled audio; edits and bar persist. | Sky gaps drop you between hooks, far sounds stay full volume, rejoining doubles audio, or saved edits/bags vanish. |

---

### 3. Eight questions about feel (tied to place & number)

| # | Question | Where in `FeelWorld` | Number we change from the answer |
|---:|---|---|---|
| **1** | Does starting to run feel sluggish or stopping feel slippery (`runSpeed`, start/stop)? | Station 1 (`2..25, 51`) | `runSpeed` (`9`), `groundAcceleration` (`90`), `groundDeceleration` (`110`) in `game/Assets/Lantern/Settings/Movement.asset` |
| **2** | Do tap vs held jumps (`Space`/`A`) give clean height control, and does holding Down drop one `-` cleanly without dropping past two? | Station 3 (`45..56, 48..59`) | `jumpHeight` (`3.5`), `timeToApex` (`0.36`), `jumpReleaseMultiplier` (`0.45`), `fallGravityMultiplier` (`1.7`), `stickThreshold` (`0.25`) in `Movement.asset` |
| **3** | When chaining swings, does `hook-ring` pick the hook ahead without flickering, and does letting go carry the right speed? | Station 4 (`59..95`) & sky return (`183 → 88`) | `reach` (`6`), `aimHelpDegrees` (`40`), `looseAimDegrees` (`80`), `nearnessWeight` (`0.5`), `swingPush` (`22`), `releaseJumpSpeed` (`13`), `releaseAirDrag` (`6`) in `Tether.asset` |
| **4** | When pulling your friend onto the perch (or snapping free with jump/dash), does the `0.18 s` tap window vs hold feel clear? | Station 2 ledge (`(42, 58)` ↔ `(46, 54)`) | `tapTime` (`0.18`), `pullSpeed` (`18`), `pullTime` (`0.5`), `pullEndSpeed` (`8`) in `game/Assets/Lantern/Settings/Tether.asset` |
| **5** | Does digging feel instant, with soft earth (`s`/`r`) clearly snappier than stone (`d`/`#`) without outrunning a walk? | Station 5 (`96..107`) & Station 6 (`112..125`) | `LooseSpeeds` (`3f`), `FirmSpeeds` (`1.5f`) in `game/Assets/Lantern/Rules/Digging.cs`, and `Body.Reach` (`5f`) in `Body.cs` |
| **6** | While placing Blocks to climb out of your shaft (`0.16 s` hold) and swapping with `1..8` / `Q` / wheel, do controls stay out of each other's way? | Station 6 shaft (`112..125`) & `#8b` gap `(169, 56)` | `PushSeconds` (`0.16`) in `game/Assets/Lantern/Rules/WorldHand.cs` |
| **7** | Does Cave 7 feel dark enough to need a Lamp, and does the pocket glow (`48` at `(170, 35)`) pull your eye downward? | Cave 7 (`135..148 × 35..43`) & Pocket (`169..180 × 22..34`) | `Full` (`60`), `DaylightInTheBright` (`10`), `Air` (`10`) in `game/Assets/Lantern/Rules/Light.cs` and `Lamp` shine (`12`) in `ObjectType.cs` |
| **8** | When rubble falls, picks bounce, pickups fly in, and two players work apart, do the sounds and short bottom lines read clearly without clutter? | Station 5 (`100..105`) & 2-PC separation (`> 16` Blocks) | Volumes/ranges in `docs/sounds/first-world.json` and `2 s` / `5 s` toast timers in `game/Assets/Lantern/Runtime/Hud/WorldBarView.cs` |

*(Plus the co-op pacing question in [first-world-pacing.md](first-world-pacing.md): **"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"**)*

---

## Part 2 — Later evenings (Steps 2 and 3, after the shell & Boss slices land)

Keep this second part for **later evenings** once Mobs, crafting, Bag/Chest/Door UI, Crumb, Bright/Dim, and Old Hush / Great-Uncle Gulp are wired in Unity (`#45`–`#60`, [the first two hours](first-two-hours.md)). Nothing below runs in `feat/unity-world` yet.

### Later Parts A–D (`50–60` minutes in a new Small World)

- **Part A — Alone: Dig, swing and set up camp (`12–15` min; Bright 1):** Start a new Small World (`400 × 120` or `800 × 240`), break Scrap heaps, fell a tree, craft a Workbench, dig down when Crumb knocks (minute 4), swing across oaks and Firm Blocks, and build a valid `RoomCheck` shelter before Dim 1 (minute 15).
- **Part B — Alone: First Dim, coming home and going down (`12–15` min; Dim 1 → Bright 2):** Survive Dim 1 (Crowcoats, Owlets, Moles), watch Crumb walk home, visit the crooked house (`Nobody Home`), then dig into the Sunk City for brass and lampcaps.
- **Part C — With a friend: Connect, roam, dig and swing together (`12–15` min):** Invite over Steam ([steam-testing.md](../steam-testing.md)), dig side by side toward Whitewood or Dunes, Tether/pass Light, and test the active `3C.2` Pin organ + Trip thread cellar once wired.
- **Part D — With a friend: One real fight and coming home (`12–15` min):** Keep a prepared mid-World save ready (`Forge 2`, `Bright 3`); upgrade a stage-2 weapon, wake and fight **Old Hush** (`Bell` at `490`, `90` Blocks east) or **Great-Uncle Gulp** (`284`, `116` Blocks west), revive a Ghost, bring drops home, and reload.

### Later observation sheet (for Steps 2–3 Worlds)

```text
Players: ____________  Date: ________  Build zip: __________________  Steam / LAN: ______
[ ] ASKED TO KEEP PLAYING OR NAMED WHAT THEY WANT TO DO TOMORROW (UNPROMPTED)
    Quote: _____________________________________________________________________________

WHAT TO WATCH (tick or tally; record minute of each First)
  Dig & build:  [ ] Dug smoothly   [ ] Placed Blocks/walls without fighting controls   [ ] Built a valid room
  Tether:       [ ] Swung on oaks/Blocks unprompted   [ ] Snagged floor by mistake (tally: ___)
                [ ] Tethered friend / revived Ghost unprompted   [ ] Laughed when Tether went wrong
  Firsts clock (min): Workbench ___ (<=6) | Crumb ___ (<=14) | Tree swing ___ (<=25)
                      Crooked house ___ (Dim 1-2) | City ___ (<=40) | Dim 1 falls: ___ (<=4)
  Longest dull stretch (min): ___ (worry >12)   First "what now?" (min): ___
  Connection / Steam: Invite worked? [ ] Y [ ] N   Visible lag / wrong Block? _______________

SIX QUESTIONS AFTERWARDS (ask one, wait; never ask "did you like it?" or "was X fun?")
  1. Tell me what happened in your Visit from start to finish.
  2. Which moment stands out most right now?
  3. Was there any point where you were unsure what to do or why something happened?
  4. If you could change one thing about how moving, digging or swinging felt, what would it be?
  5. If we opened this same World again tomorrow, what would you go do first?
  6. When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?

VERDICT FOR THIS EVENING
  [ ] CONTINUE: unprompted pull to keep playing or come back tomorrow.
  [ ] CHANGE:   ran cleanly, but flat. Fix first: ______________________________________
  [ ] STOP:     game, save or connection broke. Fix and rerun; do not count this sheet.
```
