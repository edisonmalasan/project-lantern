# The first nine weapons, ready to build

Written 2026-12-23 by the Game Designer (AI) for step 1 of [the roadmap](roadmap.md), tickets L, O, P and R. What each weapon is stands in [weapons and rarity](weapons-and-rarity.md); this sheet says exactly how it behaves. **Nothing here is built or played.** Times are in seconds. The game counts in steps of 0.02 s, so a time is over in the first step at or after it. Damage per second, throw heights and shot ranges were worked out with a small script; every other number is a first guess.

**Build version 1 of each weapon, play it with a friend, and only then version 2.** If version 1 is not fun in plain shapes, stop and say so: version 2 will not save it.

## 1. In one table

| Order | Weapon | Class, stage | Start | Hit | Rest | Uses a second | Damage | Reach (Blocks) | Ticket |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Stray Hand | Steel 1 | 0 | 0.10 | 0.23 | 3 | 10 | 1.6 | L, first |
| 2 | Springbow, fully tight | Shot 1 | 0.45 | flies | 0.22 | 1.5 | 12 | 24 | L |
| 3 | Pocket Candle | Spark 1 | 0.04 | flies | 0.32 | 2.8 | 8 | 7 | L |
| 4 | Street Lamp | Steel 2 | 0.24 | 0.14 | 0.46 | 1.2 | 35 | 2.8 | O |
| 5 | Nine Skips | Shot 1 | 0.08 | flies | 0.58 | 1.5 | 4, and 2 more for each skip | 25 | O |
| 6 | Low Note | Spark 2 | 0.14 | 0.20 | 0.50 | 1.2 | 26 | 5 | O |
| 7 | Grumpy Box | Flock 2 | 0.90 | 0.10 | 2.00 | one every 3 s | 38 | 2.5 | P |
| 8 | Doorknocker | Steel 2 | 0.04 | 0.08 | 0.12 | 4 | 9 | 1.2 | P |
| 9 | Walking Kettle | Flock 1 | 0.30 | 0.10 | 0.60 | 1 | 9 | walks | R |
| | Baton, held with 7 and 9 | Flock | 0 | 0.10 | 0.23 | 3 | 10 with the box, 7 with the kettle | 1.4 | P |

- **Start:** from the press until it can hurt. **Hit:** how long it can hurt. **Rest:** until the next use. Start, hit and rest together are one full use.
- **The Doorknocker had no numbers.** 9 damage, four times a second, is 36 a second; with its own open door about 43. The other stage 2 weapon of its Class, the Street Lamp, makes 42.
- **Damage is on the new scale:** today's blade does 1, the Stray Hand does 10.

## 2. Rules for all nine

### How a use feels

1. **The press always acts at once.** Holding on does the trick **after** it. Only the Springbow is different: holding is how you wind it.
2. **You never stand still.** You run, jump and swing at full speed during every weapon. The weight is in the start, the sound and the push, not in your legs.
3. **Dash breaks a start off.** Nothing is hit, and the rest is 0.20 s. This is also how you put a wound Springbow away without a shot. During hit and rest a dash works as it does today and changes nothing about the weapon.
4. **A press up to 0.15 s early is remembered,** as today. Holding attack repeats, unless holding is the trick (Springbow, Pocket Candle, Street Lamp, Low Note, the baton).
5. **You cannot attack** while fallen, healing, snared or in the pause menu, as today. A knockback breaks off a start too, with the same rest of 0.20 s.
6. **Aim:** mouse or right stick; without either, the direction you move in; without that, the way you face. The Tether already works like this. A controller's shot bends up to 10 degrees to the nearest Mob.
7. **Each hit gives 1 Light,** once for each use, however many it hit. **A Helper's own hits give none** (new rule): otherwise the Kettle would heal you while you do nothing. Your baton does.
8. **A down hit from any Steel weapon bounces you,** as the blade does today, once for each swing.

### The Big Spark, exactly

By the Game Designer, 2026-12-25, for [#79](https://github.com/edisonmalasan/project-lantern/issues/79). First guesses, not played. For every Spark weapon; what it does is in the weapon's own lines.

| | |
|---|---|
| **How it begins** | Attack is **pressed while Heal is held**; both in the same picture counts. Heal pressed after attack does nothing. Each press casts once, holding repeats nothing and does no trick. At full health it works too |
| **Pressed early** | A press in the last 0.15 s of a rest is remembered, and is a Big Spark if Heal was held at that press |
| **Where you may cast** | **Wherever you may attack**, no other rule: so not as a Ghost, not snared or held fast. Inside Great-Uncle Gulp you may, and it counts double there like every blow |
| **The heal** | A heal that was running ends at the press and costs nothing. **No new heal begins until Heal is let go and pressed again,** or what is left of your Light would go into one. Attack pressed again meanwhile casts again |
| **Passing Light to a friend** on the thread | The same: the passing ends and takes nothing |
| **The price** | 3 Light. *Long Light* and *Reading Lamp* make it cheaper, never below 2. *Lamplighter* does not: it is for heals |
| **When it is taken** | **When it leaves your hand,** at the end of the start. A dash or a knockback before that breaks it off with the usual rest of 0.20 s, and takes nothing. The heal has ended all the same |
| **Too little Light,** at the press | A dry puff, no rest, nothing taken, and a heal that is running **goes on**. If the Light is gone only when it should leave: the puff then, and a rest of 0.20 s |
| **Its hits** | Give no Light. They hold your picture 0.08 s, as a heavy hit |
| **How long** | Start 0.30. Start, hit and rest together are 2.5 plain uses, unless the weapon says otherwise |
| **Who decides** | `Use` leaves with the cast, not with the press, and says that it is a Big Spark. Your PC shows the Light gone at once; the Host works out the price itself, takes it once for each use number, and refuses the cast without enough |

| Weapon | Start | Hit | Rest | What it does |
|---|---|---|---|---|
| **Pocket Candle** | 0.30 | flies | 0.60 | One flame, 14 a second, 12 Blocks. It **hits** what is within a box 0.8 wide and 1.4 high round its middle, and **stops** only when its middle, as thick as a small flame, meets a Block: so it fits through a tunnel. Through Mobs and Platforms. 40 damage, each target once, a boss and its Boss Part as one. It does not stick at the end |
| **Low Note** | 0.30 | 0.20 | 0.60 | All four directions at once, each line by the rules of a plain one: **60** where a plain one does 26, **30** where it does 13, and as long, 5 and 3. A boss behind a Block takes half. A target on two lines is hit once, by the stronger. All four listen, 10 Blocks far |
| **Porch Light** | 0.30 | fly | **0.70** | Eight moths from your hand, 7 damage each, 0.08 s apart, by [the rules of the rush](weapons-by-step.md#porch-light-exactly) with your hand as the lamp, also with a friend on your thread. **Nobody to fly to:** straight on where you aimed, 8 Blocks, and each hits the first target it meets. A lamp that hangs stays and keeps its moths |

**Burning is a ticket of its own,** with the leap of the stuck flames: everybody has to see who burns. Until then the candle's 40 stay 40.

**Tests:** 3 Light, attack while Heal is held: 0 Light, one cast, no heal. 2 Light: a puff, still 2, and the heal goes on if it could. Heal kept held after a cast with 3 Light left: no heal begins. Knocked back 0.29 s after the press: nothing taken. A late, doubled or lost message: taken once. Never below 0. The flame through a tunnel 1 high.

### What the thread does, by Class

| Class | On every weapon of the Class | Needs |
|---|---|---|
| Steel | Attack while you hang on a thread and the swing goes **right round you**: a circle as wide as the weapon's reach. Damage goes up with your speed, from 100% standing still to 150% at 22 a second | Only the swing we have |
| Shot | A shot fired while you hang, or within 0.3 s of letting go, **adds your speed** to its own. Not its damage | Only the swing we have |
| Spark | While you hold a thread and aim along it (within 20 degrees) or not at all, the Light **runs along the thread** at 22 a second and acts at the other end | The thread on a Mob, for Mobs |
| Flock | **Tap** the thread on a Helper and it flies to you, hitting each Mob on the way once | A `TetherTarget` on the Helper |

**The thread on a Mob belongs to ticket K.** Without it, a Spark weapon can use the thread only with friends and hooks.

### Who decides what

It stays as it is today: **the attacker's PC decides that it hit, the Host decides health, and each PC moves only its own player.**

**Helpers are the one exception.** Box and Kettle belong to the Host: it moves them and decides their hits, as it does for Mobs. The hits of your baton are yours.

| Message | From, to | Holds | How often |
|---|---|---|---|
| `Use` | Attacker → Host → the others | Use number, weapon, direction, place, network time, strength | Once for each use. About 20 bytes. For anything you wind or hold it leaves **with the shot**, not with the press, because the strength is not known before |
| `Stopped` | Attacker → Host → the others | Use number | When a dash or a knockback breaks off a start. Otherwise friends would see a Street Lamp blow that never happened |
| `Hits` | Attacker → Host | A list of use number, target and strength | See below |
| `Bat`, `Place`, `TakeBack`, `Kick` | The PC of the player who does it → Host → the others | See each weapon | Rare |

- **Order:** `Hits` and `Stopped` travel after their `Use` in the same ordered channel, so a hit never arrives before its use.
- **Bundling:** the **first hit after a quiet moment goes at once,** and only those of the next 0.1 s are gathered (agreed by the Lead Programmer). The same number of messages in a crowd, but a single hit is up to 0.1 s faster.
- **The Host takes the damage from its own data,** never from the message, and limits the strength it is told: the speed of a swing counts 100% to 150%, and a bow is never tighter than the time since its last shot allows. It refuses a hit if:
  - the use is unknown, or this use already hit this target (a boss and its Boss Part count as one, as today);
  - the player does not carry the weapon;
  - there were more uses in the last 2 seconds than the weapon allows, plus 2, because late messages arrive in bunches;
  - the target is further away than reach plus 2.5 Blocks. For the blade today it is 1.6 plus 2.4. For a shot, measure from its line of flight at that time. On a bad connection the Host can see a fast Guest 2 to 3 Blocks late (an estimate), so 2.5 may be too tight: a test below looks for it.
- **A shot is never sent again while it flies.** Every PC works out the flight from place, direction and time. Move it with a cast from the last place to the next: at 28 a second it goes 0.56 Blocks in one step and could jump through a corner.
- **A shot has two sizes:** a radius of 0.1 for Blocks, so that it fits through a tunnel, and 0.25 for targets, so that a near miss counts.
- **A shot stops where that PC sees a Block.** If a friend has just dug it away, two screens may differ for a moment. Only the attacker's screen counts.

### What a friend sees 150 ms later

With a round trip of 150 ms, news from a Guest reaches the Host after 75 ms, and another Guest after 150 ms. A friend's figure is drawn about 0.2 s in the past.

- **A swing** plays from its beginning when the news arrives. Nobody can tell that it is late, because the figure is late too.
- **A shot** leaves the figure's hand and flies half as fast again until it has caught up with its true place: 0.15 s after the shot on the Host's screen, 0.3 s on another Guest's.
- **A use that arrives more than 0.5 s late** is not shown from its beginning. A shot appears in flight, a swing is left out.
- **The Mob:** your own screen shows flash, number and sound at once. If your hit should kill it, it freezes in its stagger on your screen until the Host says that it is dead, so that a dead Mob never hits back. After 0.5 s without that news it simply goes on: no extra message.
- **Friends' effects** are drawn at half strength, and warnings lie on top of everything.

### Feel, look and sound

- A light hit holds the attacker's picture 0.05 s, as today. A heavy hit (Street Lamp, Big Spark, Grumpy Box, a kicked Kettle) holds it 0.08 s. Never the game's time, never the camera: only Old Hush shakes the camera.
- Effects are pale with the owner's colour at the edge. **Never red, pink, violet or orange,** not even for fire.
- Weapons are dark bronze, black iron and worn wood with a thin pale line where the light falls, drawn by hand like the figures.
- Every sound follows the effects level in `GameOptions`. A friend's weapon sounds at half volume.

### What the code needs once, before the first weapon

1. `MovementInput` knows only `AttackPressed`. It needs **AttackHeld** and an **aim**. `ScriptedInput` needs both too, for the tests.
2. **One settings file for each weapon** with the numbers of its section: start, hit, rest, reach, damage, trick. Tuning a weapon must never need code.
3. `LanternBlade` becomes the first weapon that reads such a file. **Its tests must still pass with today's numbers.** Only then add the second weapon.
4. `Damageable.TakeHit(damage, LanternBlade)` names the blade. It needs "which player, which weapon, which use" instead.
5. **A round hit area** for Steel's circle. Today's blade knows only boxes.
6. **A look for Blocks between you and the target.** Today's blade hits through walls, which nobody notices in an arena without any.

### Tests that every weapon gets

In PlayMode with `HostGuestRig` and `SimulateBadConnection()` (150 ms, 2% lost), as Host **and** as Guest:

1. Used for 10 seconds beside a dummy: number of hits and the dummy's health are right within one use, and the same on both sides after 1 second.
2. The other side sees each use once.
3. One use never hurts one target twice.
4. A made-up hit is refused: too far, too often, a weapon not carried.
5. It lets go cleanly on a knockback, a fall, a restart, a dash during the start, and a swap.
6. A Block between you and the target stops it, except for the Low Note.
7. Swinging on a thread at 22 a second over the bad connection, for 60 seconds: **no honest hit is refused.**
8. A dash during the start: the other side shows no blow.

Each section names only the tests that this weapon needs on top. Tests with Blocks need #36.

## 3. Stray Hand

Today's blade, with a beat. **Everybody starts with it, so it comes first.** No ticket names it yet; it belongs at the start of L.

| | |
|---|---|
| **Use** | Exactly today's swing in four directions: it hurts from the first moment for 0.10 s, then 0.23 s of rest. 1.6 long, 1.0 wide. Push as today |
| **The beat** | A press between 0.10 s before and 0.12 s after the end of the rest is **on the beat**. If the second and the third swing in a row are both on the beat, the third is **the third**, below. A press off the beat begins again at one. **The first press after a swing began is the one that is judged,** however early it is: one that comes too early spoils the beat for the next swing, whatever is pressed after it. So hammering never makes the third |
| **The third** | Reaches 2.6 instead of 1.6, and you step 1 Block forward behind it in 0.06 s. Same damage. After it the count starts again |
| **The step** | Only for swings to the left or right. It stops at a wall and **at the edge of the ground**, with the front of your body 0.1 before it: a weapon never throws you into a hole. Already closer than that: no step, but the long reach stays. None on a thread. In the air it does work: it is a small way to correct a jump |
| **Holding** | Repeats three times a second, but never makes the third. A held swing counts as one, so two presses on the beat after it do. The beat is for those who press. For players who cannot press fast, a later setting keeps the beat for them |
| **Thread** | Steel's circle, 1.6 wide all round, 0.20 s |
| **Friend, 150 ms later** | The swing. The third is marked in `Use`, so the long reach is seen too. The step is ordinary movement of the owner |
| **Blocks** | The hand stops at them with a clink, as today at a shielded thing. No digging |
| **Sound** | A dry clock click at each hit, a soft tick each time the rest ends so that you hear the beat, and on the third the tick, the *tock* and a short ring |
| **Look** | A broad bronze clock hand, longer than your arm; on the third a pale outline of it stands for a moment where it was |
| **Own tests** | Presses 0.09 s early and 0.11 s late make the third; 0.13 s early (remembered, so it still swings) and 0.13 s late do not. A press 0.20 s early and another 0.05 s early do not. Steady presses at 5, 8 and 10 a second for 5 seconds: no third. Held for 5 seconds: no third. The step stops 0.1 before an edge and at a wall |
| **Version 1** | Beat, third, soft tick. That is a day's play already: today's fight with a rhythm in it |
| **Version 2** | The circle on the thread |

**Fun if** a tester hits a dummy that is already dead, only to keep the beat.

## 4. Springbow

Our first shot. **All of Shot stands on it, so its flight gets more care than its looks.**

| | |
|---|---|
| **Use** | Press and hold to wind, let go to shoot. You run, jump and swing meanwhile. After the shot 0.22 s of rest |
| **Three clicks** | At 0.15, 0.30 and 0.45 s. Let go after the first: 4 damage, 14 a second, about 10 Blocks. Second: 8, 20 a second, 16 Blocks. Third: 12, 28 a second, 24 Blocks, which is one screen |
| **A tap** | Shoots by itself at the first click. So a hurried player has a quick, weak bow, and never a press that does nothing |
| **Held longer** | Stays tight as long as you like. A dash or a knockback lets the spring go without a shot; if you still hold attack after the 0.20 s of rest, it winds again from the beginning |
| **Flight** | Falls gently, by 6 a second each second: 1.5 to 2.2 Blocks over the whole way. Life 0.70, 0.80 or 0.85 s. **It goes where the mouse points, not above it:** the player learns the drop |
| **Hit** | One target, then it is gone. A small push. With 12 damage, a Trundler (30) falls to three |
| **Thread** | Your speed is added. From a swing at 15 a second the tight shot reaches 36 Blocks. The fastest it can ever be is 45 a second |
| **Friend, 150 ms later** | Winding is shown by the arm from a small "is winding" mark, not by clicks. The shot flies from the hand and catches up |
| **Blocks** | Stops there and stays stuck for 3 seconds, as a picture on each PC. No light, no hook, nobody can pick it up. It flies through Platforms; slopes and half Blocks stop it as they are shaped |
| **Sound** | *Click, click, click*, each higher than the last, and a mattress spring's *boing* that fits the strength |
| **Look** | A small crossbow of dark wood with a bed spring for a bow, which you see being pressed together in three steps |
| **Own tests** | Damage at each click, on the step before and after. The place of the shot 0.3 s after firing is within 0.3 Blocks on both sides. No shot goes through a wall one Block thick at 45 a second, from 100 angles. Never more than 8 shots of one player in the air: at the ninth the oldest vanishes. Stuck ones do not count |
| **Version 1** | Three clicks, flight, catching up. **Try it over the bad connection before anything else of Shot is built** |
| **Version 2** | Speed from the swing; the bend for controllers; then the first special shot, Rope |

**Fun if** somebody says *boing* aloud.

## 5. Pocket Candle

The first Spark weapon. It fights **and** lights the caves you dig, so it is the best argument for our game in one item.

| | |
|---|---|
| **Use** | A tap throws a flame, 11 a second, straight, 7 Blocks far. 8 damage, then it is gone. The hopping is only drawn |
| **Trick: stick** | Keep holding for 0.40 s after the first flame and the candle glows. Let go: a second flame leaves at once, where you aim **at that moment**, and **sticks to the first Block it meets**. Then the rest of 0.32 begins. A dash does not end the glow; a knockback does, and no second flame flies. If it meets a Mob first, it hits as usual |
| **The stuck flame** | A light 5 Blocks round. Three for each player; a fourth puts out the oldest. Goes out after 120 s, or when its Block is dug. **One for each side of a Block:** a flame that meets one already there renews its 120 s and uses up none of your three; a friend's stays the friend's. Flames fly through Platforms and stick to slopes and half Blocks |
| **Hit it later** | Any hit by any player: it leaps at 16 a second to the nearest Mob within 8 Blocks in clear view, for 8 damage and **Burning** (6 more over 4 s). No Mob near: it only flickers and stays |
| **Big Spark** | Hold Heal and press attack: 3 Light, start 0.30, 40 damage and Burning, 14 a second, 12 Blocks. As big as you are. It goes through Mobs and stops at Blocks. Rest 0.60. It gives no Light by its own hit. **The heal that was starting ends, and costs nothing.** [Exactly](#the-big-spark-exactly) |
| **Thread** | A flame runs to the other end. A hook: it leaps on to a Mob within 3 Blocks. A Mob: it hits. **A friend: it leaps from them to the nearest Mob within 5 Blocks,** so a friend beside the boss is your longer arm |
| **Friend, 150 ms later** | The flame as a shot. The stuck flame appears for you at once, for friends when the Host has said yes. If two hit it together, the first to reach the Host has it |
| **Blocks** | The Host keeps the list of stuck flames by cell and side. Each PC treats them as lamps when it works out the light, so **light itself is still never sent** |
| **Sound** | A soft puff for each flame, a tiny *tk* when one sticks, and a low breath of fire for the Big Spark |
| **Look** | A stub of candle on a brass plate; its flames are pale with your own colour at the edge, never orange |
| **Own tests** | A flame sticks to the same cell on both sides; dig that cell and it is gone on both. Never more than 3. Joining late shows them. The Big Spark takes 3 Light once on a bad connection, and with 2 Light nothing happens but a dry puff. Healing by itself still works |
| **Version 1** | Tap and stick. **In a dark cave with two players this is already fun without a single Mob** |
| **Version 2** | Leaping, the Big Spark, the thread, Burning |

**Watch:** does a player who heals in panic cast instead? If that happens twice in one evening, the Big Spark gets another button.

**Fun if** somebody lights a cave that they had no reason to go into.

## 6. Street Lamp

Weapon, light and hook in one. Slow and enormous beside the Stray Hand.

| | |
|---|---|
| **Use** | Start 0.24 (it rises behind you), hit 0.14 (it comes over), rest 0.46. 2.8 long, 1.2 wide, in four directions. Hits everything it touches. Double push; small Mobs fall over |
| **Trick: plant** | Still holding when the hit is over? Then it stays in the ground, if its foot is on a Firm Block within 2 Blocks of you and 3 cells above are free. Otherwise a dull clonk, and it comes back up |
| **Planted** | A light 8 Blocks round and **a hook 2.6 Blocks up**, for everybody. One for each player. Mobs do not touch it |
| **Pull out** | Attack within 3 Blocks of it: start 0.10, then an upward swing of 0.20 s on both sides of you, 2.8 high, **52 damage**. Small Mobs fly 4 Blocks up. Rest 0.50 |
| **From far away** | Hold attack 0.5 s and it comes back to your hand by itself, without a hit. The quick bar shows an empty outline until then; another weapon works meanwhile |
| **It always comes back** | If the Block under it is dug, if you fall, leave the World or drop out. **It is never a thing lying about,** so it cannot be copied or lost |
| **Thread** | Swing from it, you and your friends. While you swing with the lamp in your hand: Steel's circle, 2.8 round, start 0.24 |
| **Friend, 150 ms later** | Sees it rise and come down. It stands for you at once and for friends after the Host's yes. The Host refuses a protected frame or a taken cell, and it jumps back to your hand |
| **Blocks** | Digs nothing. Scrapes along the ground and stops at walls with sparks |
| **Sound** | A long iron scrape as it rises, then a blow you feel in the floor, with a ring of loose glass at its end |
| **Look** | A bent black lamp post, twice your height, its lamp still lit and swinging late behind the blow |
| **Own tests** | Plant, dig the Block under it: back in the hand on both sides, light and hook gone, and a friend on that hook lets go. Plant and leave the World at the same moment: one lamp, in the bag. Two players on one lamp's hook |
| **Version 1** | Swing, plant, light, hook, pull out. All of it: without the hook it is only a heavy blade |
| **Version 2** | A friend swinging from it turns the lamp, and its arm hits Mobs (17 damage, at most twice a second for each Mob, decided by the PC of the one who swings) |

**In detail.** By the Game Designer, 2026-12-24, for [#53](https://github.com/edisonmalasan/project-lantern/issues/53). First guesses.

- **Where it plants:** 2 columns ahead of you, the way you face; else 1; **else in your own column, so that you can plant it at the edge of a hole you look into.** On the flat top of a Firm Block, from 1 Block above your feet to 1 below. Not on half Blocks, slopes or Platforms. The same after an up or down swing.
- **Its three cells** are taken: nobody can place anything there. Everybody walks through it. The light comes from the top one, and keeps new Mobs away like any lit lamp.
- **"Within 3 Blocks":** from your middle to the nearest point of the post. Further off, a tap does nothing. Only its owner can pull it out or call it, with the Street Lamp in hand. The pull-out hits 2.8 to each side of your middle and 2.8 up from your feet.
- **After pulling it out or calling it back,** holding on does nothing until you press again.
- **Dash** during the start: no blow and no planting. During the hit: it still plants. **A knockback** before the hit is over: no planting.
- **It also comes back** at a restart and when the World closes. Walking far away or taking another weapon leaves it standing.

**Fun if** somebody plants it over a hole just to swing.

## 7. Nine Skips

The best toy for two in this list, and the one most in danger from a slow connection. **Build the bat in the first two days.** If it does not feel fair at 150 ms, Returned Post takes its place, as planned.

| | |
|---|---|
| **Use** | Start 0.08, then the stone leaves at 14 a second where you aim, and falls by 40 a second each second. Rest 0.58 |
| **Skips** | On ground it hops on: 0.2 s and 2.8 Blocks for each hop, a hand's width high. **A wall counts as a skip and turns it round.** Water will count too. Nine skips are 25 Blocks, one screen, 1.8 s. At the ninth it breaks |
| **Damage** | 4, and 2 more for each skip: 22 at the most. It goes **through** Mobs and hits each once for each flight |
| **Bat it back** | Anyone's attack that touches it, with any weapon, also your own when a wall sends it back. It is held for 0.10 s, then flies where the batter aims, a quarter faster (28 at most). The count goes on. After nine it no longer breaks by itself: it lives until 1.8 s after the last bat |
| **Whose hits** | Those of the last player who touched it, decided on that player's PC, with their number on the screen |
| **Thread** | Thrown from a swing, it takes your speed. Version 2: a tap of the thread brings a flying stone to your hand, and you throw it again with its count |
| **Friend, 150 ms later** | The stone flies from the hand and catches up. For the bat, see below |
| **Blocks** | Each PC works out the hops from its own Blocks. If a friend digs away the floor under it, two screens may differ until it is over |
| **Sound** | A clean stone *tk* that climbs nine steps of a scale, so you hear the count, and a bright crack for a bat |
| **Look** | A smooth grey stone with a pale ring for each skip, and the number small beside it |
| **Own tests** | Same number of skips on both sides on level ground, steps and in a pit. Two bats at the same moment: one counts. A rally of 20 bats between Host and Guest with 2% lost: no stone doubled, no hit counted twice |
| **Version 1** | Skips, rising note, walls, the bat |
| **Version 2** | The thread; water, with the Cisterns |

**How the bat works online**

1. The batter's PC sees the touch, holds the stone 0.10 s at the weapon and sends `Bat`: stone, flight number, place, direction, time, count.
2. The Host takes the **first** `Bat` for a flight, raises the flight number and tells everybody. A second one for the same flight is refused, and that player's stone jumps on.
3. On the other PCs the stone has flown on meanwhile. It turns in a curve and flies at double speed until it is right again.
4. Hits reported for an old flight count only if they happened before the bat.

**How wrong it gets** (worked out): between Host and Guest 1.1 Blocks, right again after 0.06 s. Between two Guests 3.0 Blocks, right again after 0.17 s. Without the 0.10 s of holding it would be 2.4 and 4.7. Back over 8 Blocks the stone needs 0.56 s, so there is time to see it and answer. **Closer than about 5 Blocks two Guests will not manage it,** and that is all right.

**In detail.** By the Game Designer, 2026-12-24, for [#53](https://github.com/edisonmalasan/project-lantern/issues/53). First guesses.

- **Every touch of a Block is a skip.** On top of one it hops, a side turns it round, a ceiling turns it down. A half step is a side. On a slope it hops along the slope. On a Platform it hops from above, and flies up through it from below.
- **After a skip** it goes sideways with its whole speed and 4 up, so a batted stone hops further. Thrown straight up or down, it then goes the way you faced.
- **It is also gone** 3 s after its last touch or bat, for example in a deep hole.
- **Your own stone** can be batted by you only once a wall or a ceiling has turned it. After each bat of yours that begins again.
- **Any attack of a player bats:** swing, shot, flame or note, but not a Helper. One use bats a stone once, and can still hit Mobs.
- **Light:** 1 for each flight that hits something, to the player whose flight it is.
- **The Host** refuses a bat that arrives more than 1 s after its time. The batter's count of skips stands if it is at most 1 away from the Host's own; otherwise the Host's counts.

**Fun if** two people forget the Mob in the middle.

## 8. Low Note

The only weapon that is better **because** there are Blocks. Version 1 needs Blocks from the first day, so it cannot be tried in today's arena. It lies in a chest in the Under-streets, and in step 1 Old Hush offers it as the second of his two cards.

| | |
|---|---|
| **Use** | Start 0.14 (you strike the fork), then the note runs out in 0.20 s: a line 5 Blocks long and 1 wide, in four directions. Rest 0.50 |
| **Forward** | Standing on ground, it runs **in the floor** and strikes everything that stands on that floor within 5 Blocks |
| **Up, down, or at a wall** | It goes through solid ground and strikes everything on the line, inside and on the other side |
| **Strength** | 26 if the line enters a solid Block within 1.5 Blocks of you. Only through air: 13, and 3 Blocks far. **A boss takes half if a Block stands between you and it,** as for every such weapon: a wall is no safe place to win from. A note in the floor of open ground strikes it fully |
| **Trick: listen** | If the note reaches a hollow behind at least one solid Block, up to 10 Blocks away, the hollow answers: a lower note, and its outline stands pale in the dark for 2 seconds. Ore does not answer |
| **Holding** | 0.40 s after the strike: the note is **listened to only**, 16 Blocks far instead of 10, and strikes nothing |
| **Thread** | Runs to the other end and strikes with full strength 1.5 round it. The friend or hook there is not hurt |
| **Friend, 150 ms later** | Dust jumps along the line and the hollow answers on their screen too: each PC works out both from the Blocks it knows. **Nothing extra is sent** |
| **Blocks** | Passes through all, changes none. A PC knows only the ground that has arrived. Further away nothing answers, which looks like solid ground: never read more than 20 Blocks out |
| **Sound** | One deep struck fork, felt more than heard, and the answer of a hollow as a second note, lower the bigger it is |
| **Look** | A tuning fork as long as your arm in dark steel; along the line dust jumps from the ground, and that is all you see |
| **Own tests** | A dummy behind 1, 3 and 5 Blocks is hit, behind 6 not. Half strength through air, and against Old Hush through a wall; full strength when he lies on the open floor. The same cave outline on both sides. Never longer than 1 ms for one strike |
| **Version 1** | The four lines, dust, the answer of hollow places |
| **Version 2** | Listening further by holding; the thread; a Big Spark (3 Light, all four directions at once, 60; [exactly](#the-big-spark-exactly)) |

**In detail.** By the Game Designer, 2026-12-24, for [#53](https://github.com/edisonmalasan/project-lantern/issues/53). First guesses.

- **Where it begins:** at the front of your body, at your head going up, at your feet going down.
- **How far through ground:** 5.5 Blocks from the face of the first solid Block, which must be within 1.5 of you. So it always strikes what stands behind 5 Blocks and never what stands behind 6, wherever you stand. In the floor and in the table, 5 stays 5.
- **Is there a Block?** The middle line of the note counts, not its edges. Otherwise every note close above a floor would count as one through ground.
- **Forward, with your feet on ground:** in the floor, with full strength. It follows slopes and steps of one Block, up and down. A gap or a higher step ends it. It strikes what has its feet within 1 Block above that floor. **If a step higher than one Block stands within 1.5 of you, it goes into that wall instead.**
- **A Platform is not ground:** on one, forward goes through air.
- **"Between you and a boss":** no clear line from your middle to any part of its body.
- **Listening:** along the middle line of your body, the way you strike, **also when the note itself runs in the floor:** a hollow in the floor's own row is nearly always open to the air above it. Up to 10 Blocks away it looks for an empty cell behind a solid Block whose air is **not joined to yours**. One that is joined is passed over, and it looks on behind it. The hollow is all the air joined to that cell, no further than 20 Blocks from you; air that is joined to yours only further out counts as not joined. Its size sets how low it answers.

**Fun if** somebody strikes the ground every ten steps although there is no Mob.

## 9. Baton and Grumpy Box

**The baton** comes with every Flock weapon: Stray Hand's swing without beat, 1.4 long, 0.10 hit and 0.23 rest. Holding attack is the order to the Helper: "go there" or "stand there". It is a few lines once section 3 is done.

| | |
|---|---|
| **Put it down** | Hold attack 0.30 s with the Flock weapon in hand: the box flies to the Firm ground you point at, within 4 Blocks. It takes one cell with a free one above. One for each player (it uses one helper key). Hold again elsewhere and it moves |
| **It waits** | For a Mob within 1.5 Blocks at its sides, or anybody standing on its lid. Friends beside it do not set it off |
| **The tune** | 0.90 s, faster and faster. **That is the warning, for you too.** Step off in time and nothing happens to you |
| **The fist** | At a Mob beside it: 2.5 Blocks sideways, 38 damage, a big push. With somebody on the lid: straight up |
| **It throws you** | 8 Blocks up, no damage. You leave the lid at 29.4 a second (a down-hit bounce is 13) and land again after 1.1 s. You can steer, dash and throw your thread. Hold jump or not: the same height |
| **Mobs on the lid** | 38 damage and 8 Blocks up. A boss: only the damage |
| **Then** | 2.0 s of sulking with the lid shut. Together one fist every 3 s |
| **Thread** | Pull a friend or a Mob onto the lid. Version 2: tap the box and it flies to you, hitting on the way |
| **Friend, 150 ms later** | The tune starts when the Host says so, up to 0.15 s late, but it ends at the true time, so it is a little shorter for them |
| **Blocks** | It stands on the ground like a platform: you walk through from the side and stand on top. Dig the ground away and it falls to the next. A low ceiling stops your flight without harm |
| **Sound** | A cheap music box that winds itself up, a *clack*, and a grumble while it sulks |
| **Look** | A painted wooden box in faded green and cream with a worn face on it; the fist is a boxing glove of patched leather on a spring |
| **Own tests** | Thrown 8 Blocks, within 0.2, as Host and as Guest. Step off at 0.8 s: not thrown. Box dug away during the tune: no fist, no throw. Host and Guest on the lid together: both fly. Never two boxes for one player |
| **Version 1** | Box, tune, fist at Mobs, the throw. **Show the throw to a friend first.** It is the joke and the way up in one |
| **Version 2** | Calling it with the thread; the face changes with its mood |

**Who decides:** the Host owns the box: where it stands, when the tune starts, what it does to Mobs. **You are thrown by your own PC:** when you step on the lid, it starts the tune at once and tells the Host. If the Host already started one for a Mob, the earlier start counts. 0.90 s is long enough that both agree before the fist comes.

**In detail.** By the Game Designer, 2026-12-24, for [#54](https://github.com/edisonmalasan/project-lantern/issues/54). First guesses.

- **The baton** is 1.0 wide, in four directions, and does not repeat when held. It swings at the press. Still held 0.30 s after the press, the order goes out. A dash or a knockback before that: no order.
- **Where the box goes:** on the flat top of a Firm Block, not on half Blocks, slopes or Platforms, at most 4 from your middle to the middle of its cell.
  - **You point into the air:** the first Firm ground straight below that point.
  - **You point into the ground:** the first free top straight above, at most 2 Blocks higher. Nobody points at the uppermost Block exactly.
  - **Without a mouse:** the point 3 Blocks along your aim, or just before the first Block in the way, then as above. Aimed down, that is where you stand.
  - **No such place:** a clonk, and it stays where it was.
- **Its cell and the one above** must be free of Blocks, things, lamps and other boxes. While it stands there, nobody can place anything in its cell.
- **What starts the tune:** a Mob whose body is at most 1.5 from one of its sides, at the height of the box, with no Block between; or anybody, player or Mob, whose feet are on the lid and who is not on the way up.
- **Whom the fist hits** is settled when the tune ends. Somebody on the lid: only straight up, and all on it fly. Nobody: towards the nearest Mob within 2.5, and every Mob within 2.5 on that side. No Mob left: it punches the air. It sulks each time. A Block in between stops the fist.
- **Moved during the tune:** no fist. A sulk goes on when it is moved, so there is never more than one fist in 3 s.
- **A tune that a player's PC began** counts if the news is at most 1 s old, the sulk was over at that time, and the Host sees that player within 2 Blocks of the lid. Otherwise that PC stops it.
- **The ground dug away:** it falls to the next thing it can stand on, also a Platform. The tune stops, a sulk goes on. Nothing below, or no free cell there: back to you.
- **It stays** when you fall or walk away: friends can still jump with it. **It comes back** when you leave or drop out, at a restart, when the World closes, when you no longer carry the Grumpy Box, and when you give its helper key to another Helper.

**Fun if** somebody asks a friend to "stand just there".

## 10. Doorknocker

Old Hush's own weapon. Nobody can make it, so nobody has it before winning. **In step 1 each player chooses between this and a Low Note** ([decision 45](../decisions.md)); the other one comes with the next win.

| | |
|---|---|
| **Use** | Start 0.04, hit 0.08, rest 0.12: four a second. 1.2 long, 0.9 wide, four directions. 9 damage, hardly any push, so the target stays in reach. **You stand close, and that is the price** |
| **Three knocks** | Three hits by a Doorknocker on the same target, each within 1 s of the last. **It does not matter whose:** two friends with one each open it together. The Host counts |
| **The door** | The third opens it: Open for 3 s, everybody's hits do a quarter more. A boss 1.5 s. It cannot be opened again until 5 s after it opened |
| **Holding** | Repeats. There is no trick on hold, and it needs none |
| **Thread** | Steel's circle, 1.2 round, which can hit three Mobs at once. Version 2: **pull a friend into the target,** and their arrival counts as the third knock if two are already there |
| **Friend, 150 ms later** | The little door opens when the Host says so, for all at nearly the same time. The attacker's PC opens it at once and closes it again if the Host does not agree |
| **Blocks** | Knocks on them, hollow or full, and does nothing. (A small joke: a knock on a house door opens it) |
| **Sound** | *Knock, knock*, dry and close, the third deeper with the creak of a small hinge; every hit on an open target sounds a little hollow |
| **Look** | A heavy brass ring held by a small stern face, worn on the fist; the door it opens is a finger's width of pale light in the target's side |
| **Own tests** | Host knocks twice, Guest once: open. 1.1 s between two: not open. +25% for both players and for a Helper. Old Hush: 1.5 s, and not again for 5 s. Knocks on the Clapper and the Bell count as one target |
| **Version 1** | Knocks, door, Open. It is the first lasting effect, so its small round picture beside the health is part of it |
| **Version 2** | The pulled friend as the third knock |

**In detail.** By the Game Designer, 2026-12-24, for [#54](https://github.com/edisonmalasan/project-lantern/issues/54). First guesses.

- **A quarter more** is worked out for each hit, halves rounded up: 9 becomes 11, 10 becomes 13, 35 becomes 44, 38 becomes 48. The third knock itself is not raised, the hits after it are.
- **"Within 1 s of the last"** goes by when each swing began, not by when the news arrived. So a Guest loses nothing to the connection.
- **For 5 s after it opened** knocks count for nothing. After that, counting begins at one.
- **On a house door** a knock is the same as using the door, with the same rights, **but it only opens and never shuts.** Otherwise a held button would make it flap four times a second.

**Fun if** the friend waits for the third knock before swinging the Street Lamp.

## 11. Walking Kettle

Ticket R, last. **We do not build path-finding.** The Kettle is allowed to be silly instead.

| | |
|---|---|
| **How it walks** | Runs at 10 a second, a little faster than you, and jumps 3.5 high like you. It runs straight at what it wants and jumps when something is in the way. **Stuck for 1 s, or more than 15 Blocks from you: it turns to steam and stands beside you again.** That one rule replaces everything hard |
| **Whom it takes** | The Mob you last hit with the baton; otherwise the nearest within 10 Blocks of **you** in clear view. None: it trots behind you |
| **Headbutt** | Start 0.30 (it leans back), hit 0.10, rest 0.60. 9 damage, reach 0.8 |
| **It boils** | After five hits: it whistles for up to 8 s and steams, and does not fight meanwhile. Not kicked: it cools down and starts again |
| **Kick it** | Any hit by you or a friend: it flies where the kicker aims, 18 a second for 0.8 s, through Mobs, **27 damage** to each. At a Block it stops with a clang. Then it is a kettle again |
| **A kick back** | A friend may kick it again while it flies, as with Nine Skips, once for each boil. Version 2 |
| **It cannot be hurt.** | Mobs pay it no attention. A Kettle that dies is sad, and one that draws Mobs away would be an Accessory |
| **Thread** | Tap it: it flies to you and hits each Mob on the way for 9 |
| **Friend, 150 ms later** | The Host moves it and decides its hits, as for a Mob, and sends place and mood with the Mobs. So a Guest sees even their own Kettle a little late, which nobody minds in something that runs by itself. **A kick** is felt at once: your PC holds the Kettle at your weapon for 0.10 s and asks the Host, which takes the first kick; then it flies on every screen |
| **Blocks** | It needs one free cell. In narrow holes it often turns to steam. Good: that is a joke that works |
| **Sound** | Small tin steps, *tink* for a headbutt, and a kettle's whistle that everybody knows |
| **Look** | A small dented black kettle on two thin legs, with its spout as a nose and a lid that lifts when it is proud |
| **Own tests** | 60 seconds in a dug World with new holes every second: never inside a Block, never further than 15 Blocks for more than 1.5 s. The owner leaves: the Kettle is gone on every side. The friend's kick counts once. Nobody moves for 2 minutes: only coins drop |
| **Version 1** | Walking, headbutt, steam. Then boil and your own kick |
| **Version 2** | The friend's kick, the thread, steam that hides you |

**In detail.** By the Game Designer, 2026-12-24, for [#56](https://github.com/edisonmalasan/project-lantern/issues/56). First guesses, not played.

- **It comes out** at your first baton swing with the Kettle in hand, and uses one helper key. It stays when you hold something else. **It goes** when you no longer carry it, when its helper key is given to another Helper, when you leave or drop out, at a restart and when the World closes. No button calls it back in step 1.
- **The order** (hold the baton 0.30 s): a Spot within 10 Blocks of you in clear view. It runs there, fights what comes within 4 Blocks of the Spot, also where you cannot see it, and goes back to it. The order ends after 10 s, when the Kettle turns to steam, with a new order, or when you hit a Mob with the baton: **the newest wish wins.**
- **The marked Mob** is its target until that Mob is gone or more than 15 Blocks from you. It need not be in clear view. **The baton of any Flock weapon marks for all your Helpers,** as [a Line](gear-and-growing.md#lines-whips-that-mark) does, and so also ends their orders. The order itself (holding the baton) goes only to the Helper of the weapon in your hand.
- **Trotting:** to 1.5 behind your back, and it stands still while it is within 2.5 of you. Otherwise it would run round you each time you turn.
- **Stuck** means: it wants to go somewhere and has moved less than half a Block in 1 s, sideways or down. Up does not count, so hopping at a wall is stuck and a long fall is not. Standing, leaning back, headbutting and resting are never stuck.
- **After steam because it was stuck,** it leaves that Mob alone for 3 s, marked or not. Otherwise a Mob behind a wall would make it steam every second. Hit the Mob again with the baton, and it tries at once.
- **Steam takes no time.** It appears in the first free cell of these: behind you, in front of you, your own; at your height. In the air it falls from there. Count and whistle go on.
- **Boil:** five headbutts that hit. A kicked flight counts for none. While it whistles it still trots after you, does not fight, and remembers a Mob you mark. Only then can it be kicked. After 8 s without a kick, or after a flight, the count is 0 and it fights at once.
- **The flight** is straight and does not fall. Each Mob is hit once. The first Block stops it, and it drops where it is. Its hits give no Light, as those of all Helpers.
- **You fall:** it sits down where it is, waits and does not fight; no trotting after a Ghost and no steam. The count stays, a whistle runs on, and it can still be kicked. An order ends then. When you are up again, the ordinary rules bring it back to you. At a restart it comes back to you with the count at 0.

**For every Helper that walks:** when it comes and goes, what it does when you fall, whose baton marks for it, and "the newest wish wins". The numbers and the steam are the Kettle's own.

**Fun if** somebody says "well done" to it.

## 12. If it gets too much

- **Smallest set that shows all four Classes:** Stray Hand, Springbow, Pocket Candle and Grumpy Box, each in version 1.
- **Then add in this order,** most joy for the least work: Street Lamp, Doorknocker, Nine Skips, Low Note, Walking Kettle.
- **Cut from the inside first:** every version 2 can wait for step 2 or 3. **Never cut** the soft tick of the Stray Hand, the catching up of shots, or the throw of the Grumpy Box.

## 13. For others

- **Lead Programmer:**
  - Checked against today's code on 2026-12-23. All corrections are in section 2 now.
  - The throw at 29.4 a second is measured in #26.
- **Producer:** the Stray Hand and the thread on a Mob are in no ticket of step 1. I suggest the first in L and the second in K. O also needs C3 and D (hook, digging the ground away, notes through Blocks); L also needs F, because a stuck flame is a lamp.
- **New rules that I decided here:** a Helper's own hits give no Light; holding the Stray Hand never makes the third; the Doorknocker's numbers; a wall counts as a skip; the Kettle turns to steam instead of finding a way; Mobs ignore it.
- **Sound Designer:** nine notes in a scale for the stone, three clicks for the bow, a tick under the Stray Hand. Each of them is information, so they come with version 1.
- **Art Director:** plain shapes are enough for every version 1. The weapon's outline should be told apart at a glance in this order: length, then shape, then light.
- **QA:** the numbers that I trust least are the 0.10 and 0.12 s of the beat, the 0.40 s of holding the candle, and everything about the bat.
