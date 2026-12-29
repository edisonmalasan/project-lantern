# Ticket 3c: the Wheelhouse and the rooms along the street

Written 2026-12-29 by the Writer Designer (AI), for the Producer, the Level Designer, the Game Designer and the Lead Programmer. Read against `next-playtest` at `2654f370` and `feat/small-ground` at `6c362f00`. **On paper. Nothing here is built or played.** Every number marked **Trial** is my first guess.

**In one sentence:** `3c` puts three new Mobs, a ledge that moves with the clock, hooks that swing and a pipe to fall down into the Small World, each as a piece of its own.

**Sources:** [step 3](step-3.md) (row 3c), [the Wheelhouse](places-step-3.md#wheelhouse--3c12) and [the four rooms](places-step-3.md#four-rooms-along-the-way--3c-3a2a), [the City rooms in numbers](step-3-numbers.md#city-rooms), [the City's creatures](step-3-numbers.md#3c-3d-3e-3g-and-3i--creatures-and-weather), [Oiler and Stilt Wheel](mobs.md#9-oiler--stage-3--70-4--34), [Mob numbers](mob-numbers.md), [the lands](lands.md). The tickets of the small ground (3a.2) and of its ores (3b), and `small-city.md`, are on `feat/small-ground` until that is merged.

**Not in it:** the Dark Square (3A.2a), the steam valve (3C.5), the job "Mind the floor" (3M), the Stand-in (step 8), a chest on the middle shelf (step 4).

---

## 1. The slices

| | Slice | Before `feat/small-ground` is merged? | Needs |
|---|---|---|---|
| 1 | **The Oiler and its oil** | **Yes,** on drawn ground | – |
| 2 | **The Stilt Wheel** | **Yes** | – |
| 3 | **Riding it** | **Yes** | 2 |
| 4 | **The Chime Mite** | **Yes** | – |
| 5 | **The clock ledge** | **Yes,** on a drawn hall | – |
| 6 | **Crystals and chandeliers** | **Yes,** on a drawn room | – |
| 7 | **The music box** | **Yes** | – |
| 8 | **The Wheelhouse stands in the World** | No | 1, 2, 5, 3a.2 |
| 9 | **The Sunk Ballroom,** with a stronger Moth Lamp and Button Thief | The two Mobs: yes. The room: no | 6, 7, 3a.2 |
| 10 | **The Glass Cave** | No | 4, 6, 3a.2 |
| 11 | **The Great Pipe, its box, and the whole measured** | No | 8 to 10 |

**Seven slices and a half can start now,** and 1, 2, 4, 5 and 7 need nothing from one another. 8 to 10 touch the maker, so one after the other, and after 3b: both change the Small World's fixed numbers.

---

## 2. Numbers asked for

**Next free at the merge.** I claim none, but for the three with a number below.

| Kind | How many | For |
|---|---|---|
| `MobKind` | 3 | **Oiler is 9 and Stilt Wheel 10:** the enum says that a Mob's number is the one in [the Mobs](mobs.md), and those are free. **Chime Mite: 51.** See contradiction 10 |
| `MobForm` | 1 | The stronger Moth Lamp and Button Thief |
| `MobAct` | 3 | It slipped, it is tired, it is ridden |
| `BlockKind`, with `ItemKind` | 2 each | Pipe brick, marble |
| `ItemKind` | 4 more | Oil, cog, spring, gem |
| `ObjectKind` and `FindKind` | 3 each | Crystal, chandelier, music box |
| `LandKind` | 3 | Wheelhouse, Sunk Ballroom, Glass Cave: section 4 |
| Host message | 3 | Oil on the ground, a moving chandelier, the music |
| Request | 1 | Where the rider steers |
| `Messages.Version` | one step for each of the slices 1, 2, 3, 4, 6, 7, 8, 9 and 10 | Each brings a kind or a message that an older game does not know |
| `SaveFile.Version` | 1 | How far the music has played: slice 7 |
| `Saves.KnownKinds` | as the failing test says | |

**No** new Plan format and **no** new maker step: every place is in the Plan of 3a.1 already, and nothing in these rooms is drawn by chance.

---

## 3. What is there already

| Needed | There |
|---|---|
| Drawings that become ground | `SideDrawing`, `GreatPlace` and C67 of the Large World |
| Footprints, kept free by every shaft, nook and chamber | `SmallPlaces`: `wheelhouse`, `sunk_ballroom`, `glass_cave`, `great_pipe`, `trap_steam_valve` |
| A strip on the ground that makes it slippery | `IceStrip`, `Slippery`, `Ice.SpeedAfter`, `StepIce` |
| Climbing on floor, wall and ceiling | `MobClimbing` (Summer Beetle) |
| A group that comes whole or not at all | `WorldHost.TryTracks` |
| A Mob with other numbers in another form | `MobForm`, `MobState.Line` |
| A weak part that takes double, on the Host alone | `KindShade.Part` |
| A Platform that is no Block and carries feet | `NobodyHouse.SetCarries`, `LittleState.CarriesFeet` |
| An object that is on or off, asked for with the state one wants | `WorldObject.IsOpen` with `Wish.Open` and `Wish.Shut` |
| A chest with its own contents for each character, saved, never rolled again | `WorldGuest.OpenChest`, `SavedWorld.Finds` |
| A small place in a larger land | `World.Fix`: saved, sent, the smallest wins |
| No Mob stopped again and again | `MobStops` |

**New** are the oil's effects on Mobs and fire, the stamps, the ride, the leap to a sound, and a hook that moves.

---

## 4. The rooms in coordinates

The World with the Belfry to the east. **Turned round:** an area begins at `2000 − x − width`, a Spot is `1999 − x`.

| Room | Area | Turned | Inside, in rows one can stand in |
|---|---|---|---|
| Wheelhouse | (914,348) 64 × 26 | from 1022 | 916–975 × 351–371 |
| Sunk Ballroom | (1038,348) 48 × 28 | from 914 | 1040–1083 × 351–373 |
| Glass Cave | (1150,248) 40 × 20 | from 810 | 1152–1187 × 251–265 |
| Great Pipe | (816,140) 20 × 117 | from 1164 | 818–833 × 141–256 |

**"Inside 44 × 24" counts the floor.** So one row less is air: 23, and in the Glass Cave 15.

| Thing | Spots | Turned |
|---|---|---|
| Wheelhouse hooks, row 369 | 919, 925, 931, 937, 943, 949, 955, 961, 967, 973 | 1080 … 1026 |
| The ledge, 8 wide, row 359 | left edge 926 to 958 | left edge 1066 to 1034 |
| Chandeliers, row 357 | 1046, 1058, 1070, 1080 | 953, 941, 929, 919 |
| Steps under them, five wide, row 353 | 1044, 1056, 1068, 1078 | 951, 939, 927, 917 |
| Music box · music chest, row 351 | 1060 · 1076 | 939 · 923 |
| Crystals, row 256 | 1156, 1162, 1168, 1174, 1180 | 843, 837, 831, 825, 819 |
| Crystal case, row 251 | 1184 | 815 |
| Pipe hooks | 827 on 145, 151 … 247: eighteen | 1172 |
| Pipe steps, 828–833 | rows 143, 146 … 248: thirty-six | 1166–1171 |
| Grating box | (821,141) | 1178 |

**Doors:** three rows high in the Wheelhouse, the Ballroom and the Cave (feet at floor + 1). In the Pipe the wall is open as high as the road, six rows: 141–146 and 251–256.

**Three small lands with a rectangle each.** Mobs come by land, so each of the three rooms with Mobs of its own gets a `LandKind` and a `World.Fix` of exactly its area. The Wheelhouse has that [in the lands](lands.md) already. **For everything else they are part of the land round them:** one property, `PartOf`, says Sunk City for the Wheelhouse and the Ballroom, Caverns for the Glass Cave. Finds, the letter to "another land", the map's names and the sky ask through it. So the sheet's sentence stays true: they are not three more lands. The Pipe needs none.

**The ceiling light is a picture.** A lamp keeps Mobs 12 away. As a lit lamp in the middle, on the floor's height, it would close 24 of the Ballroom's 44 columns and 24 of the Cave's 36. It shines in the picture and is no lit lamp to any rule, as the hung Porch Light.

**Anyone may dig and build here,** as everywhere. Crystals, chandeliers and the music box have no Item: nobody takes them away.

**The words** are in [step 3, section 9](words-step-3.md#9-the-wheelhouse-and-the-rooms-along-the-street).

---

## 5. The slices, one by one

Tests first, Host and Guest from the start, the bad connection where something is sent. Lists: `tools/rules/breaks/wheelhouse-N.toml`. All rule tests of the ticket together: **at most 12 s,** on drawn ground.

### Slice 1: the Oiler and its oil

| | |
|---|---|
| **Its line** | Stage 3, 70 health, hit 34, 1 × 1.6, walks 3, warning 0.6, rest 1.8, sees 10, 9 coins |
| **It squirts** | When its player is within 7 with a free line. The aim is their feet when the warning begins. The oil flies there in an arc, 7 far at most, 0.6 wide, 10 Blocks a second across, 2.5 high at the full 7 (**Trial**). It hurts on the way and, for 0.2 s, 2 wide and 1 high where it lands, each player once. A Block in its way ends it there |
| **Its trail** | Oil in each column its middle leaves while it walks, and in the two where the arc lands. **Each piece lies 6 s.** The oil itself hurts nobody |
| **Drops** | Oil, 1 to 3. Second thing: one more oil, 1 in 3, until the Slick shot of step 4. Its boots come with 3G |

**What oil does**

| Who | |
|---|---|
| **A player** | Slides, as on ice (`Ice.SpeedAfter`), and runs 1.25 times as fast there (**Trial**). *Thumb Skates* do not help: they are for ice |
| **A Mob on its feet,** but the Oiler | Slips when its middle comes onto oil while it `Goes`: it lies there 1.5 s (**Trial**), through `MobStops`. A warning or an attack it has begun goes on. What hops, floats, climbs, digs or flies is not touched |
| **Fire** | A stuck flame that touches oil, or a Big Spark that burns, lights it. Pieces that touch burn together. They burn 2 s (**Trial**) and are gone. A Mob with its feet in it burns as by a Pocket Candle (6 over 4 s), for whoever lit it. **It never burns a player:** [that begins in step 5](weapons-and-rarity.md#burning-exactly) |
| **A Block** | Whoever digs the ground away or builds on it removes that column, as with ice |

A strip has at most five columns, so a trail is several. 6 s at 3 a second are 18 columns: **at most 7 strips for each Oiler,** then the oldest goes.

1. *Given* a player 7 away on level ground, *when* it has warned for 0.6 s, *then* the arc lands where they stood as the warning began: whoever stepped 2 aside is not hit, whoever stayed loses 34 once.
2. *Given* a player 7.5 away, *then* it walks nearer. *Given* a wall between them, *then* the arc ends at the wall and the oil lies on this side.
3. *Given* it walks 12 columns, *then* the first is dry 6 s after it was left, and the last still has oil.
4. *Given* a Trundler that rolls onto oil, *then* it lies 1.5 s, and for 3 s after that no oil stops it. *Given* it is in its rush, *then* it goes on.
5. *Given* a circle of oil round three Mobs and a flame put to one end, *then* all of it burns, each Mob whose feet are in it takes 6 over 4 s, and a player in it takes nothing.
6. *Given* a Block placed on one column, *then* that one is dry on both PCs, the others not.
7. *Given* a Guest who joins while oil lies there, *then* it is dry on their PC at the same moment as on the Host's.
8. The thread holds and pulls it as any Mob: held, it walks and spills at half speed. A tap in its warning breaks that off.
9. One win gives 1 to 3 oil to each who took part, 9 coins, and never an Item that does not exist.

*Planted mistakes:* the aim follows the player; the arc goes 8; the oil hurts; oil stays 12 s; the Oiler slips on its own; a rush is stopped; it slips again at once; fire burns the player; fire stops at the seam of two strips; the oldest strip stays; a late Guest counts 6 s anew; the empty special thing is rolled.

*Sent:* the oil, as the ice is. **I would give `IceStrip` a kind and keep one list,** so that whoever asks what is underfoot asks once. *Saved:* nothing.

*Unity later:* the can that tips back with a glug, the arc, the shine on the ground, feet that slide, the flames. The oil must not look like water.

### Slice 2: the Stilt Wheel

| | |
|---|---|
| **Its line** | Stage 3, 70 health, 1.6 × 2.8, walks 5, warning 0.8, rest 1.5, sees 12, 9 coins. It strides over gaps of **4**, climbs 2, and needs room 2 × 3 |
| **It stamps** | When its player's feet are within 3 across and 2 up or down. The place is fixed as the warning begins: 2 wide, 2 high from the ground, at most 3 from its middle. It hurts 0.2 s. **It is the heavy hit, 68,** and its only attack, as the Silt Diver's burst. Walking into it hurts nobody |
| **Three stamps** | After the first and the second it rests 1.5 s. **After the third it is tired for 4 s.** Then it counts anew. A miss counts, a warning that was broken off does not |
| **The planted leg** | In its warning the leg towards the aim is up, the other one stands. **A hit on that one takes double,** once for each blow. Each leg is 0.4 wide and 1.6 high, at the edge of its body |
| **Thread** | It is 1.6 wide, so a tap pulls it 2, not 4. A tap in the warning breaks that off |
| **Drops** | Cog, 1 to 3. **Spring, 1 in 3.** The Folding Wheel comes in step 5 |

1. *Given* a player who stands still, *then* three stamps come 0.8 + 0.2 + 1.5 s apart, and after the third it does nothing for 4 s.
2. *Given* they step back 3 as each warning begins, *then* none hits and it is tired all the same.
3. *Given* a tap in the second warning, *then* that stamp does not count, and it takes three finished ones.
4. *Given* gaps of 4 and of 5 at its height, *then* it goes over the first and not over the second. A Trundler goes over neither.
5. *Given* a tunnel 2 high, *then* it does not come in. In one 3 high it does.
6. *Given* the aim on its right, *then* a blow on its left leg takes double and one on the right leg does not. A blow that touches leg and wheel counts once, as double. After the warning no leg is weak.
7. *Given* it comes onto oil, *then* it slips like any other: the two of the Wheelhouse are each other's worst neighbour.
8. *Given* a Guest who joins while it is tired, *then* they see it tired until the same moment.

*Planted mistakes:* tired after two; the count starts anew at a miss; the stamp is 34; the place follows the player; it strides over 5; every walking Mob now strides over 4; the raised leg is weak; both parts of one blow count; double damage counts on the attacker's PC too; pulled 4.

*Sent:* its state, with the new act "tired". *Saved:* nothing.

*Unity later:* the clatter as the leg goes up, the shadow where it comes down, the wheel that hangs its head when tired.

### Slice 3: riding it

All of this is **Trial:** the Mob sheet has one sentence about it.

1. *Given* it is tired and a player ties their thread to it, with room of 1 × 2 above, *then* the thread draws them up onto the wheel in 0.3 s. The first one rides. A second thread only holds.
2. *When* its 4 s are over, *then* it carries them **8 strides of 4 Blocks,** 0.8 s each, the way the rider holds Move. It crosses gaps of 4 and climbs 2. Where it cannot go it stamps on the spot, hurting nobody, and that is a stride.
3. While it is ridden it attacks nobody and sees nobody.
4. *Then* it throws the rider 6 up, unhurt, rests 1.5 s and is a Mob again. The same when the rider lets go, jumps, is hit or falls, or when the ground goes.
5. *Given* the rider and a friend, *when* the friend beats it, *then* both took part, and the rider simply falls.
6. *Given* a Guest rides with the bad connection, *then* their own PC sets them on the wheel wherever the Host last put it, and no wall ever has them in it: with a Block over the wheel the ride ends before it.
7. *Given* the rider's PC goes away, *then* it rests and is a Mob again.

*Planted mistakes:* a tired one can be ridden with no room above; the second one steers; 9 strides; the stamp on the spot hurts; the rider's friends do not count as taking part; the ride goes on when the thread is gone; the Host moves the Guest itself.

*Sent:* where the rider steers, when that changes; "ridden" and by whom is the state and the thread everybody knows. *Unity later:* the help line `help.ride`, the crank turning under them.

### Slice 4: the Chime Mite

| | |
|---|---|
| **Its line** | Stage 3, a swarm: 18 health, hit 34, 0.7 × 0.7, climbs at 5 on floor, wall and ceiling, warning 0.6, rest 1.2, 2 coins |
| **It hangs** | On a ceiling, as a crystal, and does nothing (`Sleeps`), until a player is within 9 with a free line (**Trial**), or it hears a ring |
| **It leaps** | Straight, 5 far, at 12 a second (**Trial**). It hurts on the way, each player once, and ends at a Block. Then it falls to whatever is under it |
| **A ring** | **Whoever hits one makes it ring, whether it is beaten or not.** All others within 6 of that place turn to it, warn 0.6 s and leap where the sound was, not where anybody is now. **A crystal that a thread takes hold of is heard within 10 (Trial),** so that it wakes those on the ceiling |
| **They come** | 4 to 8 together, all or none, on a ceiling. **As many as there is room for:** alone that is 4 or 5, for [5 Mobs are the most](mobs.md) near one player underground. With fewer than 4 places free none comes |
| **Drops** | Glass, 1 each, always. Gem, 1 in 20, with Luck |

1. *Given* a group of 5 near a player alone and nobody else, *then* no further Mob comes. *Given* 2 Mobs near, *then* a group fails whole.
2. *Given* two players, *then* up to 7 come; the size is drawn once, then cut to the room there is.
3. *Given* mites at 5.9 and 6.1 from one that is hit, *then* the first leaps there after 0.6 s and the second does not move.
4. *Given* a player who hits one and steps 3 aside, *then* nobody hits them.
5. *Given* the real room and mites that hang at row 265, *when* the crystal at column 1168 is rung, *then* one whose middle is 4.0 columns aside (9.99 away) wakes, warns and leaps towards it, and one 4.1 aside (10.03) hangs on. The leap ends after 5, in the air, and it falls to the floor. A mite that is hit is still heard within 6 only.
6. *Given* one is ringing already or is in its leap, *then* a second ring does not start its warning again: no player can keep them still by ringing.
7. *Given* one that dies of a fire, a trap or a Helper, *then* fire rings nothing, the other two do.
8. A blow through three rings three times, from three places; each mite goes to the nearest.
9. A thread on one holds it as any small Mob; it is no hook.

*Planted mistakes:* the beaten one is silent; the radius is 5; a crystal is heard within 6; a mite within 10; they leap at the player; group of 3; the group takes no account of the 5; gem without Luck; 1 to 3 glass; a leap 6 far; a ring begins the warning again; fire rings; they come on the floor.

*Sent:* their states. *Saved:* nothing. *Unity later:* crystal or mite? One must see it by a second look and hear it by a click. The ring as a circle, so that nobody needs the sound.

### Slice 5: the clock ledge

Eight Platforms side by side that are no Blocks. **Every PC works out where they are from the World's clock alone,** so nothing is sent or saved. `t` is `WorldClock.IntoDay`:

- In the Bright the left edge is at `12 + 32 t / 900` from the hall's left end, in the Dim at `44 − 32 (t − 900) / 540`.
- **Turned round it is mirrored:** `56 − edge`. It begins the Bright at the right.

1. `t` = 0, 450, 900, 1170 gives 12, 28, 44, 28; turned 44, 28, 12, 28. From 1439.9 to 0 it does not jump.
2. *Given* a player who stands on it, *then* they move with it by exactly its change in x, also while all sleep and the clock runs five times as fast.
3. *When* they jump or drop through, *then* nothing carries them any more. When they come down on it again it does.
4. *Given* a Block that a player built in its way, *then* the ledge goes on through it, the rider stops at the Block, and then the ledge leaves from under them. Nobody is ever inside a Block.
5. *Given* the World is opened or joined at `t`, *then* the ledge is at its place for `t`, and nobody is moved for the time before.
6. A Ghost goes through it. No thread holds on it. Mobs, loose things and a friend getting up do not count it as ground.
7. Host and Guest differ by less than 0.05 of a Block with the bad connection.

*Planted mistakes:* the Dim takes 900 s; the turned one runs the wrong way; whole Blocks only; it carries somebody in the air above it; a rider is pushed into a Block; opening the World moves the rider; a second ledge at rest; the ordinary clock in place of the World's while all sleep.

*Unity later:* its picture, a hanging chain and slowly turning wheels, and the player's movement, which must take the change in x each step.

**It is slower than the sheet sounds:** 0.036 Blocks a second. See contradiction 1.

### Slice 6: crystals and chandeliers

**A crystal** is a hook that rings. **A chandelier** is a hook that begins to swing when somebody takes hold.

| | |
|---|---|
| **Crystal** | Rings once when a thread takes hold, and tells every PC so. While that thread holds, left and right pump the swing 1.25 times as strongly. The top speed stays |
| **Chandelier, held** | From the moment it starts, its place is `2 × sin(2π t / 4)` beside its rest. Turned round, the other way first |
| **It starts** | **0.25 s after the Host heard of the thread (Trial),** at a time by the Host's clock that everybody is told. Otherwise a Guest would see it jump half a Block when the news arrives |
| **Two threads** | Share one swing. The second changes nothing |
| **Let go** | When the last thread is gone it goes home in a straight line within 1 s. Who takes hold meanwhile goes home with it first, then a new swing begins |

1. Offsets 0, +2, 0, −2, 0 after 0, 1, 2, 3, 4 s, and turned 0, −2, 0, +2, 0.
2. *Given* a second thread at 1.5 s, *then* nothing jumps; *given* the first lets go at 2.5 s, *then* it swings on for the second.
3. *Given* the last lets go at 1 s, *then* it is at +1 half a second later and at rest after 1 s. *Given* a thread takes it at that half second, *then* it goes on home first.
4. *Given* a player in the air on it, *then* the end of their thread moves with it, on every PC. The length does not change.
5. *Given* a Guest who joins at any moment of swing or return, *then* they see the same place as the Host, within 0.1.
6. The Host asks reach and free view of the place where the chandelier **is,** not of its rest, and forgives the Guest half a Block.
7. It is no Block and hurts nobody. A shot flies through it.
8. *Given* the same keys on a crystal and a plain hook, *then* the first gains speed 1.25 times as fast, both end at the same top speed, and after letting go all is as before.
9. A crystal rings once for each hold, not while one hangs on it. A refused hold rings nothing.

*Planted mistakes:* sine for cosine; a period of 2 s; each thread starts it anew; the return takes 2 s; a new hold jumps it home; the late Guest starts from 0; the Host measures to its rest; the crystal raises the top speed; it rings on both PCs of one hold; the turned room swings the same way.

*Sent:* one message for each chandelier when it starts, is let go or comes home, and to whoever joins. *Saved:* nothing: whoever opens a World finds them at rest.

*Unity later:* the swing itself is the player's movement and reads the moving point and the 1.25. Chains, light and shadows that move with it. The crystal's note.

### Slice 7: the music box

1. *Given* it is off, *when* somebody uses it, *then* the music starts for everybody in the room. Used again, it stops and its time goes back to 0.
2. *Given* two players who both saw it off and use it in the same moment, *then* it is on. The request names the state they want, as a door's does.
3. *Given* it plays, *then* its time runs with the Host's tick, whether anybody is in the room or not, and stands still while the game is paused or closed.
4. *Given* a World saved at 73.5 s and opened, *then* it plays on from 73.5 s. An older World opens with it off and at 0.
5. *Given* a Guest joins or walks in, *then* they hear it at the World's place in the tune, not from the start.
6. Outside the room one does not hear it. It gives nothing, wakes nobody and is no help against any Mob.

*Planted mistakes:* two uses switch it off again; the time runs on after it was stopped; saving forgets the time; it begins anew for each who comes in; the older file fails; the Guest's own clock drives it.

*Sent:* its time when it is switched and to whoever joins; on or off goes with the object. *Saved:* one number.

*Unity later:* **the tune does not exist yet;** it is [brief 3c](../agents/briefs.md#3c-sound-composer-next-3-2026-12-30-the-tune-of-the-sunk-ballroom). The file must be able to begin in the middle. With the sound off one sees it: the cylinder turns, and the chandeliers may nod.

### Slice 8: the Wheelhouse stands in the World

[The drawing](places-step-3.md#wheelhouse--3c12) as ground: pipe brick for its shell and floor, 392 of them, teeth of Platforms, ten hooks, the ledge of slice 5, and its small land with **Oiler 50, Stilt Wheel 50.**

**Pipe brick:** firm, hardness 1, gives itself, not natural, so no corner is cut and no evil spreads in it. No recipe makes it yet.

1. C67 takes the room, both ways round: each Spot is as drawn, no Block where `=` is.
2. *Given* the street, *then* one walks through both doors and out again, also a body of 2 × 3, and the rows 351–356 between the teeth are free of solids.
3. The teeth on row 11 are 10 wide, the others 6 (**Trial**). *Given* the clock stands still, *then* all twelve teeth are reached on foot, from either side. The middle shelf is not: with the thread it is, over the hooks from row 365 up.
4. *Given* the ledge at either end, *then* it touches the teeth and one walks onto it. *Given* it at 14 to 42, *then* one gets from it onto the shelf on foot.
5. *Given* any Spot in the room, *then* its land is the Wheelhouse, with every brick dug away too. One column outside it is the Sunk City. Finds and letters say Sunk City for both.
6. *Given* 1000 draws there, *then* only these two come. In the City round it none of them.
7. The steam valve's area (946,350), 20 × 8, holds nothing but its floor.
8. The seed's Plan is the same byte for byte. Small's three fixed numbers are new, those of 400 × 120 and 800 × 240 are not.

*Planted mistakes:* the land goes by the number of bricks; the ledge's row is stamped as Blocks; the doors are two high; a tooth is solid; the turned room keeps its hooks; Oilers come in the whole City; pipe brick is natural; `PartOf` is forgotten in the finds.

*Unity later:* the look of pipe brick in `plain-blocks.json`, steam, the row of buttons, a sound of wheels.

### Slice 9: the Sunk Ballroom

**The two Mobs first,** they can be built now: a Moth Lamp and a Button Thief in the new form have **70 health, hit 34 and 9 coins.** All else is theirs as today: speed, warning, drops, odds. The Ballroom's list asks for this form, 50 to 50.

**Then the room:** its walls of stone, its floor (rows 348–350, 144 Blocks) of **marble,** four chandeliers, their steps, the music box, the music chest.

**Marble:** firm, natural, **hardness 3,** gives itself. Its use comes in step 5, but [a World is never made again](step-3.md), so it is laid now. A beginner cannot dig it.

1. *Given* a strong Moth Lamp, *then* its moths take 34, on a Guest's PC too, and it dies at 70. One in the City has 40 and 26 as before, in the same World at the same time.
2. *Given* a strong thief, *then* it takes at most 5 Mobs' worth of **its own** coins, 45.
3. *Given* a message from before the form, *then* it is refused as every unknown one.
4. C67, both doors, the walk, a body of 2 × 3 below the steps.
5. *Given* the street floor alone, *then* one reaches each step on foot, and from each step its chandelier.
6. *Given* one stands anywhere in the room, *then* there is a Spot where each of the two may appear.
7. The music chest has the ordinary contents of its depth, each character its own.

*Planted mistakes:* every Moth Lamp is strong; the moths still take 26; health 70 and coins 6; the form is lost when it is pulled; the floor is stone; marble has hardness 1; chandeliers at rest in the turned room are one column off.

*Unity later:* the strong ones need a look of their own, or nobody understands why the same Moth Lamp hits harder. The Artist decides.

### Slice 10: the Glass Cave

Natural stone, floor 250, five crystals, the crystal case, its small land with **Chime Mite 100.**

1. C67, both doors, the road at 250 goes through.
2. *Given* the World with it, *then* mites come on the ceiling at row 265 and nowhere outside.
3. *Given* one walks through, *then* from 31 of its 36 columns a crystal is in reach.
4. The crystal case is an ordinary chest for each character.

*Planted mistakes:* the cave belongs to the City; the mites count for the Caverns' list; the hooks are plain ones; the case is one chest for all.

*Unity later:* light in crystal, and which of the crystals up there has legs.

### Slice 11: the Great Pipe, its box, and the whole measured

A pipe of pipe brick from the upper road down to the lower. The floor at 250 is Platforms from wall to wall. **At the left one falls 110 Blocks,** about 6 seconds: nothing in the game hurts for falling. The hooks at 827 catch whoever wants to stop. At the right thirty-six steps lead up again.

1. *Given* the upper road, *then* one walks across, drops down at the left, arrives on the lower road, and climbs back up on foot. Both roads go on on both sides.
2. *Given* the fall, *when* the thread takes a hook at full speed, *then* it holds.
3. The grating box is an ordinary chest at (821,141): each character once, with their own contents. *Given* a full bag, *then* the rest stays in it. *Given* the World is saved in between, *then* nothing is rolled again.
4. C03 counts 23 chests now: 20 strewn and three drawn. The strewn ones keep their 30 Blocks from these.
5. **200 Worlds,** both ways round: 95 of 100 attempts with a Plan pass, in the 5 s and 300 MB that 3a.2, 3b and 3c share. Print the time for the rooms on its own; over 0.1 s, look before going on.
6. The three fixed numbers of Small, new, on Linux and Windows.

*Planted mistakes:* a solid floor at 250; the pipe closes the lower road; a step is missing at 248; the box gives one content for all; it opens again after loading; the three chests are not counted.

*Unity later:* wind and a long whoosh. Whether 6 seconds are fun or long.

---

## 6. Where two pages differ

| | Pages | What I chose |
|---|---|---|
| 1 | The ledge is ["a shortcut"](places-step-3.md#wheelhouse--3c12) and one reaches the shelf from it. But it takes 15 minutes for 32 Blocks, and at 12 it is 4 Blocks from the teeth. With gaps of 5 one can step onto it on foot in **90 s of the 1440 of a day** | **The teeth on row 11 are 4 wider,** 10 in all: then it is 450 s, 7½ of the 24 minutes. Trial (Producer). The Level Designer looks at it on 3 January; slice 8 does not wait |
| 2 | [The living World](living-world.md#which-blocks-and-how-many) counts 190 pipe bricks for the Wheelhouse, [the lands](lands.md) give it a rectangle | The rectangle. Counted: at 128 of 180 places in the hall the window holds fewer than 190, so the land would change as one walks |
| 3 | The rooms "do not create four more lands", but Mobs come by land | A small land that is `PartOf` a real one: section 4 |
| 4 | [The Mob table](mobs.md) has a Wick Snipper in the dark Wheelhouse, Downpipes in the Pipe, and plain Deep Halls | [The numbers of step 3](step-3-numbers.md) are newer: 50/50, 100, 50/50. The Pipe is in the Caverns and gets whoever comes there |
| 5 | A swarm gives its material [1 time in 4](mob-numbers.md), the Chime Mite "always" glass | Always, but 1 and not 1 to 3. The Mob's own line counts |
| 6 | A group of 4 to 8, but at most 5 Mobs near one player underground | The group is cut to what fits and never smaller than 4 |
| 7 | All within 6 hear a ring. The crystals hang on 256, the ceiling is at 265: **no mite that still hangs ever hears a crystal** (9.15 away) | **A crystal is heard within 10,** a mite within 6 as before. Trial (Producer) |
| 8 | Stilt Wheel "34, heavy 68" | The stamp is the heavy one and its only attack. Its 0.8 s are enough: the [rule](mobs.md) asks 0.8 of a heavy hit. The 0.9 in step 3's numbers is for the creatures of the small lands |
| 9 | Boiler Suit boots, Slick shot and Folding Wheel are drops, but none exists in 3c | Nothing in their place, but one more oil for the shot, as the Downpipe does with its pipe. Whoever builds the thing adds the drop. No card promises it earlier |
| 10 | `numbers.md` says the next free Mob is 47. [The Caverns' sheet](first-lands-mobs.md) has given 45 to 50 to its six, and 45 and 46 are now the Night's | **Chime Mite 51,** Cave Gulp 52, Nine Hundred Years 53. 47 to 50 stay with their owners. The next free one is 54 |
| 11 | Marble is [step 5](crafting-and-home.md), the Ballroom stands in step 3 | Lay it now, as 3b lays the later metals |
| 12 | Gem Lamp, Shadow Show and Door Hook are kept for these chests, but "ordinary contents until then" | Ordinary chests from the start. Whoever has opened one before the later step does not get it there: Door Hook has [its second source](finds.md) already, **Shadow Show and the Gem Lamp each need one** when they are built |
| 13 | Wheel parts are "found in the Wheelhouse", music boxes "in the Ballroom", gems in the Cave's ground | None of the three sheets of places has a Spot for them, and no recipe of step 3 needs one. Gems come from the mites. The other two wait for the step that uses them |
| 14 | Shafts turn at 382 in the places, at 402 in the Plan | 402, as built |

---

## 7. Counted on paper

By a script outside the repository, the one of the Sunk City: the Plans of seeds 1 to 1000 (1,335 attempts), each both ways round.

| Of 1000 Plans | |
|---|---|
| A shaft, drift, nook, chamber, passage or Peg's cellar that touches one of the four rooms or the Dark Square | **none** |
| Nearest shaft beside the Wheelhouse · the Ballroom | 29 · 2 columns |
| Nearest nook on the street beside either | 28 columns, in every World |
| A shaft or nook on the signs at 907 and 1105 | none, 16 columns at the least |

| Of the drawings | |
|---|---|
| Wheelhouse | Both doors, all 12 teeth on foot, 2 × 3 passes, the shelf from the ledge at 14 to 42 |
| Ballroom | Doors, 4 steps, 2 × 3 passes. From 20 of 44 columns of the street a chandelier is in reach, from each step always |
| From one chandelier to the next | 12 apart. Hanging at rest, 6 of thread never reach the next one. Swung out by 2 they just do, near the top of the swing. Or one lets go and flies, or lands on the step. **Only playing shows whether that is fun** |
| Glass Cave | Doors. A crystal in reach from 31 of 36 columns |
| Great Pipe | Up, across and down on foot |
| Room for Mobs off the picture | From every column of the three halls at least 8 Spots |

**The walk** counts 3 up and 5 across, so gaps of 4. **Not counted:** the time to make a World, how a swing feels, and whether a gap of 5 is jumped without a dash.

---

## 8. Decided

By the Producer, 2026-12-29. **No question is open.**

1. Three small lands, each `PartOf` a real one (section 4).
2. Marble in the Ballroom's floor now.
3. Riding is the last of the free slices, and nothing waits for it.
4. The teeth on row 11 are 4 wider. Trial.
5. A crystal is heard within 10. Trial.
6. The tune is [brief 3c](../agents/briefs.md#3c-sound-composer-next-3-2026-12-30-the-tune-of-the-sunk-ballroom) for the Sound Composer.
7. Mob numbers: Oiler 9, Stilt Wheel 10, Chime Mite 51.
