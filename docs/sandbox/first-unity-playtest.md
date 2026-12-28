# First Unity playtest: the first evening (fixed World)

Rewritten 2026-12-28 by the Level Designer (AI) for the real first evening two players can play inside Unity: [the fixed 200 × 100 World](first-playtest-world.md) (`FeelWorld`, with the sky hooks, Station 2 pull ledge, deep pocket, and Cellar 10 lamp) running on the Unity shell (`origin/feat/unity-world`). Plain English, for someone new to Unity playing with one friend. [The approved design](../design.md), [the Step 0 playtest guide](../playtest.md) and [STATE.md](../STATE.md) stand untouched.

**What this evening answers.** Does running, jumping, dashing, digging, placing Blocks and Lamps, picking up drops, swinging from Blocks and hooks, pulling a friend with the Tether, and walking through a lit-then-dark cave feel right in your hands?

---

## Part 1 — Tonight's evening in `FeelWorld` (`feat/unity-world`)

### 1. Before anybody plays

See [Waiting for a running Unity](../agents/waiting-for-unity.md) for the full compile, PlayMode, and asset checklist on `feat/unity-world`. Briefly, before two people sit down:

1. **Unity builds cleanly on a PC or in Unity Cloud** (`#15`): `./game` on `feat/unity-world` compiles with zero errors, `Assets/Lantern/Scenes/World.unity` exists in Build Settings alongside `StartScreen` and `Playable`, and the new PlayMode suites (`TetherTests`, `WorldSessionViewTests`, `WorldViewTests`, `WorldControlsTests`, `WorldSoundTests`, `SpiritFigureTests`) pass.
2. **Budgets hold in a built game** (not just in the Editor): development build stays **under 1 GB** memory, 1 dug Block updates mesh + light in **under 2 ms**, no frame exceeds **16 ms**, and the 51/52 BC7 cut art sheets import cleanly.
3. **Two PCs on the same network** (or two windows on `127.0.0.1` for a quick solo check): **Steam invitations are not wired for `Play your World` yet** (`Invite a friend` stays Step 0 `Play`-only in `GameSession.cs`). Write down the Host PC's local IPv4 address so the friend can type it into `Host address`.

#### Real controls and screen (`Controls.txt` `# World:` & `WorldControls.cs`)

| Action | Keyboard and mouse | Controller | Notes |
|---|---|---|---|
| Move / Climb slope | `A` / `D` or Left / Right arrows | Left stick | `1`-Block steps climb without jumping |
| Drop through `-` Platform | Hold `S` or Down arrow | Left stick down | Stands on top, drops when held down |
| Jump | `Space` | `A` (South) | Tap for a low hop; hold for full `3.5` |
| Dash | `Left Shift` or `K` | `RB` or `B` (East) | Refreshes on ground or when swinging on Tether |
| Use (dig, cut, place, take back) | Hold or press `Left mouse` or `H` | `RT` | Aim with Mouse or Right stick (`Hand aim` box) |
| Tether (hold to swing, tap to pull friend) | `Right mouse` or `L` | `LT` | Aim shows cyan `hook-ring`; friend breaks pull with Jump or Dash |
| Quick bar (`8` slots) | Keys `1`..`8` or Mouse wheel | D-pad Left / Right | `1` = Pick/Axe/Hammer (auto), `2` = Stray Hand, `3` = `2` Lamps, `4..8` = empty (`Q` / tap `LB` swaps weapon) |
| Menu | `Escape` | `Start` | `Resume`, `Controls`, `Settings`, Host: `Save and leave` / Guest: `Leave` (`Alt + Enter` full screen) |

*Note on the quick bar:* each square shows two letters until item art lands (e.g. `La` for `Lamp`, `SH` for `Stray Hand`) and the full name + count (`Lamp × 2`) appears right above the bar.

---

### 2. The walk through `FeelWorld` (`30–40` minutes for two)

Start on the **Host PC** with **`Play your World`** (`"Opening your World..."` — opens `"First evening"`, character `"Wick"`). On the **Guest PC**, type the Host's IP into **`Host address`** (`127.0.0.1` on the same PC) and press **`Join a friend`** (`"Going to your friend..."` → `"The World is coming. One moment."`). Both arrive at `(11.5, 51.4)` beside the first Lamp `(10, 51)`.

| Order | Station & Place (`x`, `y`) | What to do together | What should happen | What would be a fault |
|---:|---|---|---|---|
| **1** | **Start & flat run** (`2..25, 51`) | Both run left and right, test tap vs held jump, dash, switch quick bar `1..8`, try digging First Lamp `(10, 51)`, and Tether each other (tap pull vs hold swing, jump/dash to break, hold `F`/`Y` on tied friend to share Light). | Instant crisp start/stop (`9` Blocks/s); `(10, 51)` refuses (`"The first lamp always stays."`, `dig-refused`); `bar-choose` pip stays local; friend sees you move smoothly without `Bell` music. | Friend missing or wrong size (`0.8 × 0.8`), Bell fight music plays, or you hear the friend's quick-bar clicks. |
| **2a** | **Steps & ceiling slope** (`26..43, 51..57`) | Walk up/down `d` steps (`26..35`) without jumping; walk and crouch under `#` ceiling slope (`37..42, 56..57`) over the stone mound (`51..52`); try jumping straight up onto the high lit perch `(37..42, 57)` (`L` at `(39, 58)`, `o` at `(39, 62)`). | Smooth run over 1-high steps; flame/body duck under `56`; **neither player can jump up to `y = 58`** from Station 2 or `(46, 54)`. Leave Player B waiting at `(46, 54)` (lowest `-` of `#3`). | Spirit snags on 1-high steps or ceiling slopes, fire pokes through stone, or jumping from below reaches `58`. |
| **3 & 2b** | **3-tier `-` tower, drop-through & friend pull** (`45..56, 48..59`) | Player A climbs `-` at `53 → 56 → 59`, drops down through `-` one tier at a time into pit `48..51` (floor `47`), jumps `3` back out, climbs back to `(48, 59)`, jumps left onto ledge `(42, 58)`, tries hook `(39, 62)`, and **taps Tether (`<= 0.18 s`) to pull Player B up from `(46, 54)`** (`5.66 <= 6`). | `S`/`Down` drops one Platform at a time; pit jump clears `y = 50`; Player A pulls Player B smoothly onto `(42, 58)` without clipping stone (`tether-friend`). | Head clips `-` from below, holding Down drops past multiple `-`, pit traps you, or Tether pull fails/clips Player B. |
| **4** | **Three oaks & `14`-wide chasm** (`57..95, 41..56`) | Swing oak-to-oak (`59, 67, 75` at `y = 56`), then cross the `14`-Block gap (`78..91`) using hooks `(81, 55)` and `(88, 55)`. Fall to the pit floor (`y = 41`) once intentionally, climb the west `-` Platforms (`78..80`, `43/46/49`) back to `(77, 51)`, and try digging Frame `E` or the solid pit floor. | `hook-ring` locks ahead without flickering between oaks/floor; pit shows open daylight sky; west `-` climbs safely back out; `14` gap is impossible by jump + dash alone. | Hook aim flickers between hooks and dirt, falling traps you, or a jump + dash clears `78..91` without swinging. |
| **5** | **Soft vs Firm vs Hard ground** (`96..107, 46..51`) | (1) Aim Tether at Silt `s` (`97..99`) & Rubble `r` (`100..102`). (2) Hold `Left mouse`/`RT` with `1` (Pick) on `s` & `r` (`3.0/s`). (3) Undercut `r` (`100..102`) from below (`loose-trickle` → `loose-lands`), and catch another trickling Block by placing a Block under it. (4) Strike ColdIron `i` `(104..105, 51)` & HardStone `h` (`103..106`). Watch each other's pick swings and `"+ 1 Silt"` pickups. | Tether refuses (`"Too loose. Your thread slips off."`); `r` trickles and falls cleanly (or stays silent if supported); `i`/`h` refuse (`"Too hard. This needs a pick with power 3."`); pickups land in quick bar. | Tether holds `s`/`r`, undercut `r` floats in air, digging outruns walking, `i`/`h` break, or friend misses swing animations. |
| **6** | **Tree, brass shaft & building out** (`109..125, 48..56`) | Chop **Tree `T` (`110, 51..55`)** (notice `o (110, 56)` stays above), climb the `d` hill (`112..125`), dig a shaft down (`Body.Reach = 5`) to BrassOre `v` (`117..120, 48..49`), pick up ore, switch quick bar (`4..8`) to dug `MeadowSoil`/`Timber`, hold `Use` (`0.16 s` repeat) to stair-build back out, then dig your own placed Blocks away. | `dig-timber-hit` → `tree-falls` drops Timber cleanly; digging feels instant and shows tool angles; placed Blocks push smoothly (`0.16 s`) and open cleanly when dug back up. | `tree-falls` silent, shaft cuts off-target Spot, `0.16 s` placing skips cells, or placed Blocks cannot be re-dug. |
| **7** | **Dark cave & First Lamp** (`126..150, 35..43`) | Drop down shaft `127..130` (`-` at `50, 48, 46, 43, 40, 37`) into Cave 7 (`135..148`). Observe pitch darkness past your own small light. Place a `Lamp` (`3`) first at `(130, 35)` (far wall `148` stays dark), press `1` to take it back (`lamp-off`), then place it at `(141, 35)` (`lamp-on`), swing on `(142, 42)`, mine `v` (`149..150, 36..38`), take the Lamp back, and climb up `127..130`. | Cave `0` ambient light (neither sky nor Cellar 10 leaks in); `(141, 35)` lights both `(135, 35)` and `(148, 35)`; only the player touching a lamp hears `lamp-touched` if set; `WorldGround` keeps flames bright. | Daylight leaks into `135..148`, dark screen tint dims UI/flames, Lamp refuses to come back on press, or `(142, 42)` line-of-sight breaks wrongly. |
| **8a, 8b & 9** | **Two houses, roof gap & Patio** (`150..187, 50..56`) | Walk past closed `#8a` (`150..161`), spot the 1-Block missing roof hole `(169, 56)` on `#8b` (`164..175`) and plug it with a dug Block (`d` / `#` / `Timber`), then cross Patio `176..187` (`c`, `KK`, `BB`, `L` `(185, 51)`). *(Doors/Chests/Beds do not open yet.)* | Plugging `(169, 56)` sits cleanly under roof sky hooks `(167, 60)` & `(175, 60)`; plain objects (`c`, `KK`, `BB`) render behind player flames. | Cannot reach or fill `(169, 56)`, or built walls/objects draw over player flames. |
| **10** | **Trap cellar & lit deep pocket** (`168..195, 22..44`) | Drop down shaft `192..195` (`-` at `50..37`) past entry **`L` `(189, 35)`** (`30` at `(179, 35)`). Walk left past un-wired `P`/`t`/`:` to see **`48` warm light spilling up** from `(169..170, 34)`! Drop down `-` (`34, 32, 29, 26`) into the **Deep Pocket (`169..180 × 22..31`)**: `L` `(173, 28)` lights floor (`86` at `174, 24`), swing on `(175, 29)`, mine `v` (`178..180, 25..26`), strike `i` `(174..175, 23)` & `h` (`172..177, 22..23`), climb `-` back to `193, 51`. | Entry light shows the cellar at once; pocket light draws you down; `(175, 29)` grabs cleanly from floor `(175, 24)` (`5.1 <= 6`); `i`/`h` refuse with `"Too hard. This needs a pick with power 3."`; `-` climb exits cleanly without tools. | Cellar entrance stays dark, pocket light fails to spill through `(169..170, 34)`, `(175, 29)` out of reach, or pocket traps you. |
| **Return & Save** | **Sky hooks (`183 → 88 → 6`) & 2-PC leave/reload** | From `(183, 51)`, swing west along all **12 sky hooks** (`183, 56 → 175, 60 → 167, 60 → 160, 60 → 152, 60 → 144, 56 → 136, 56 → 128, 56 → 119, 60 → 110, 56 → 102, 56 → 95, 56 → 88, 55`) back to Base. Separate `> 16` Blocks to check sound fade/silence; Guest `Leave`s and rejoins (`< 5 s`); then Guest `Leave`, Host `Save and leave`, and Host reopens `Play your World`. | Smooth `7..9` Block chain with zero drop traps (each hook `<= 5.1` overhead if dropped); distant sounds fade cleanly; late rejoin syncs in `< 5 s` with no doubled sounds; all digs, placed Blocks/Lamps, and quick-bar pickups return intact. | Sky gaps drop you between hooks, far sounds play at full volume, rejoining doubles audio, or saved edits/bags vanish. |

---

### 3. Eight questions about feel (tie each answer to a number)

Ask while or right after playing; write down which station triggered each answer.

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

*(Plus the co-op pacing question added to [first-world-pacing.md](first-world-pacing.md): **"When did you need your friend—or wait for them—while digging, lighting the dark, or crossing a gap?"**)*

---

### 4. What is not in this evening's build yet (do not report as bugs)

- **Steam invitations for `Play your World`:** `Invite a friend` stays disabled in `Play your World` (`overSteam = !world`). Use `Host address` + `Join a friend` on your local network or `127.0.0.1`.
- **Bag screen, crafting & World objects:** `Tab`/Bag screen, Workbench crafting (`179..180, 51`), Chests (`177, 51`), Doors & `RoomCheck` cards (`#8a`/`#8b`), and Bed sleep (`182..183, 51`) are not wired in `WorldControls` yet.
- **Character, Face & new-World seed pickers:** Everyone wakes as `"Wick"` inside the single `"First evening"` (`200 × 100`) save slot; picking seed Worlds or appearances comes later (`#46`).
- **Mobs, Residents, Bosses & traps:** No Crowcoats, Owlets, Moles, Crumb, Peg, Old Hush, Great-Uncle Gulp, or active Pin organ / Trip thread (`(172, 35)` and `(179, 35..38)` in Cellar 10 do not fire or draw trap art in `PlainLook` yet).
- **Falling damage, Ghosts, Weapons & Day/Night:** No hurt/death/Ghost revive yet; `Stray Hand` (`2`) does not swing in the World; sky stays always **Bright** (no Dim cycle); undercut Rubble lands safely without hurting players (`#47`, `#75` later).
- **Music & painted art:** World uses only `WorldSound` effects (Bell fight music stays silent by design) and plain coloured Blocks + cut placeholder squares (`plain-blocks.json` / 51–52 BC7 sheets) until painted Meadow art is loaded.

---

## Part 2 — Later evenings (Steps 2 and 3, after the shell & Boss slices land)

Keep this second part for **later evenings** once Mobs, crafting, Bag/Chest/Door UI, Crumb, Bright/Dim, and Old Hush / Great-Uncle Gulp are wired in Unity (`#45`–`#60`, `first-two-hours.md`). Nothing below runs in `feat/unity-world` yet.

### Later Parts A–D (50 to 60 minutes in a new Small World)

Pace follows [the first two hours](first-two-hours.md). Watch without helping; keep a prepared mid-World save (Forge 2 and a room built) ready for Part D so the evening never stalls on brass digging.

- **Part A — Alone: Dig, swing and set up camp (`12–15` min; Bright 1):** Start a new Small World (`400 × 120` or `800 × 240`), break Scrap heaps, fell a tree, craft a Workbench, dig down when Crumb knocks (minute 4), swing across oaks and Firm Blocks, and build a valid `RoomCheck` shelter before Dim 1 (minute 15).
- **Part B — Alone: First Dim, coming home and going down (`12–15` min; Dim 1 → Bright 2):** Survive Dim 1 (Crowcoats, Owlets, Moles), watch Crumb walk home, visit the crooked house (`Nobody Home`), then dig into the Sunk City for brass and lampcaps.
- **Part C — With a friend: Connect, roam, dig and swing together (`12–15` min):** Invite over Steam ([steam-testing.md](../steam-testing.md)), dig side by side toward Whitewood or Dunes, Tether/pass Light, and test the active `3C.2` Pin organ + Trip thread cellar once wired.
- **Part D — With a friend: One real fight and coming home (`12–15` min):** Upgrade a stage-2 weapon at Forge 2, wake and fight **Old Hush** (`Bell` at `490`, `90` Blocks east) or **Great-Uncle Gulp** (`284`, `116` Blocks west), revive a Ghost, bring drops home, and reload.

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
