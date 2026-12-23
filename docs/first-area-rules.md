**Old plan, from before the game became a sandbox** ([decision 15](decisions.md)). [design.md](design.md) wins wherever they differ. Good ideas here may be used again.

# The first area, small version: the rules

Status: draft by the Game Designer, 2026-12-23. Paper only: nothing is built until the friends' playtest says yes. **Every number is a guess** to keep in a settings file, and none has been tried. The rooms are in the Level Designer's `first-area-rooms.md`, compared with this sheet at `8a98155`. Where this differs from [plan-first-area.md](plan-first-area.md), this wins for the small version. Capitalised words are in [GLOSSARY.md](../GLOSSARY.md). Sizes are in units (a Lantern Spirit is 0.8), times in seconds.

## What it must prove

One question: **is "explore, beat, craft, open" fun?** The loop runs twice:

1. Find Scrap, beat Trundlers, craft **Lunge** at the bench, and use it on the way back out.
2. Beat the Bell, craft the **Reel** from its Spring, and use it to climb the Shaft.

Rooms: 1 Wake, 2 Long Step, 3 Base, 4 Scrap Yard, 5 Hook Hall, 6 Checkpoint, 7 The Bell, 8 Shaft. "In a room" means between the room edges in the room sheet. Base and Shaft count as one room.

**Who decides**, as in the Bell fight: each player's own PC moves its player, and decides whether an attack touched them and what their blade touched. The Host decides everything else, and checks what it is told.

## The Trundler

A low clockwork box on wheels. It is not solid, and **touching it never hurts**. Only its rush does.

| Thing | Start value |
|---|---|
| Size, hits to beat | 1.6 wide, 1.2 high; 3 hits, the same for one or two players |
| Walk | 2 a second, up to 3 either side of its place |
| Sees | A standing player within 8 across and 4 up, with nothing solid between |
| Warning | 0.6, after 0.25 of standing still so that a Guest sees all of it |
| Rush | 13 a second for up to 8 units (0.6 s). 1 damage |
| Its ground | Never more than 11 from its place, nor out of its room |
| Tired | 1.0, standing still |

| Moment | What happens | You see | You hear | Who decides |
|---|---|---|---|---|
| **Sees you** | It picks the nearest player it sees. If it sees two, it picks the one it did not rush last. The direction is fixed now | It stops and turns to that side | Its ticking stops | Host |
| **Warns** | Nothing hurts yet. Crossing to its other side makes it miss | It leans back, gets shorter, and its front glows orange | A spring creaks tighter, and snaps as the rush starts | Host, sent once with its start time |
| **Rushes** | A straight line to an end fixed beforehand: 8 units, a wall, or the end of its floor or ground. It never falls off | It leans forward, red in front | A rattle that passes you | The path: Host. Whether it touched you: your PC |
| **Tired** | Then it warns again if it sees anyone and has at least 3 units to rush in. Otherwise it walks back to its place | It sags and puffs | A sigh, then slow ticks | Host |

- **Avoiding it:** a full jump clears it, a tapped hop does not. A dash through it is safe, as with a Sweep. You run at 9, so you cannot outrun it. It hurts you once per rush, as the Bell's attacks do.
- **Hurting it:** at any time, from any side, for 1 Light a hit. A down hit bounces you. An ordinary hit does not stop or push it.
- **Beaten:** it falls apart, and a rush it was making stops counting at once. It cannot be Tethered to.
- **Comes back** at its place, whole, when nobody (Ghosts included) has been in its room for 5 seconds and nobody is within 14 of its place, so it never appears on a screen. Also after everybody falls. The Host decides.

**Two players:** it rushes one, and the other hits it while it is tired.

## Scrap

| Source | Gives | To whom |
|---|---|---|
| Scrap pile, one swing | 3 | Whoever cut it. **Each player can cut each pile once**, so nobody can take yours |
| Trundler, beaten | 1 | Every player in that room, Ghosts included |

- A pile you have cut is a faint outline on your screen, and still whole on your friend's. It gives no Light.
- Your PC shows the cut at once. The Host checks that you have not had this pile, then adds the Scrap. Your count shows for 2 seconds when it changes.
- Four piles stand before the Bell: 12 Scrap. Lunge costs 6, so you may miss half and never need to farm.
- The **scrap wall** in room 4 is separate: 3 hits, gives nothing, and is then gone for everybody.

## The bench

In the Base, stand within 1.5 of it and press **Up** to open it. The Menu button closes it, and so does being moved away. Your controls are off meanwhile, but the game does not stop, and your friend can use it too.

| Shown from the first visit | Cost | Line |
|---|---|---|
| **Lunge** | 6 Scrap | "Attack during a dash: a long stab that stops small enemies" |
| **Reel** | 1 Bell's Spring | "Tap the Tether on a hook: fly to it" |

Each line shows what you have ("4 of 6") and, in words, one of three states: not yet, ready, made. The Reel is listed from the start, so that you know what the Bell is for.

**Crafting:** choose it and press Jump. Your PC asks. The Host checks that you stand, are at the bench (within 3), have the cost and do not own it, then takes the cost and gives the item in one step. A second press does nothing. Both players see a flash and hear one bright strike. It works at once, for the player who made it.

## Lunge

Attack while dashing, without holding up or down. It differs from an ordinary swing in three ways:

| | Ordinary swing | Lunge |
|---|---|---|
| Reach in front | 1.6 | 2.4 |
| Lasts | 0.1 | To the end of the dash, at least 0.1 |
| A Trundler it hits | Goes on | **Is tired at once**, for a full 1.0. A warning or rush ends |

- It does the same 1 damage, once to each enemy it passes, and counts as one of your 3 swings a second.
- It never makes a dash longer, so it opens no path. It never stops the Bell.
- **Seen and heard:** one long thin streak, and a higher, sharper swish.
- **Who decides:** as for any swing. The attacker's PC reports the touch, and the Host checks it and tires the Trundler on every screen.

## The Reel

The button and the choice of target stay as today. What you aimed at decides what happens:

| Pressed on | Let go within 0.18 | Keep holding |
|---|---|---|
| Hook, without the Reel | A very short swing, as today | Swing |
| **Hook, with the Reel** | **You fly to it** | Swing |
| **Reel hook, with the Reel** | You fly at once, on the press | The same. It cannot be swung from |
| Reel hook, without the Reel | Nothing. It is dark and never glows | Nothing |
| Friend or Ghost | **They** fly to you, as today | Swing, or hold the Ghost |

- **Flight:** a straight line at 18 a second from up to 6 away, 0.5 seconds at most. It ends with your middle at the hook. Then you hop: 13 a second upwards, so your feet rise about 1.1 above the hook, with at most 8 a second sideways. Your air dash is back, as on any hook.
- **Ends early:** jump gives the hop there and then, and dash gives a dash. A hit, a friend's pull, falling, the pause menu or a restart ends it with no hop. A ledge or wall in the way does not: you slide along it, and it ends only if the 0.5 seconds run out.
- **Not while** healing, fallen, snared or being pulled.
- **No hovering:** you cannot Reel to the same hook again until you have landed or used another one.
- **Seen and heard:** the thread stays tight and shortens. A quick whirr rises, then clicks on arrival. A Reel hook is a small ring, not a round hook.
- **Who decides:** your own PC, as for a swing. It tells the Host only what you are attached to, so your friend sees the thread.

## Lamps, falling and the Bell

| Situation | Rule | Who decides |
|---|---|---|
| **Lamp** in rooms 3 and 6 | A standing player within 1.5 lights it, and it fills that player's health, not Light. The last one lit or visited is where **everybody** returns, one on each side of it. Until then, that is the start | Host |
| **One of two falls** | A Ghost, as today, kept inside its room. After 10 seconds with no standing friend in that room, it may hold Heal for 1 second to stand up at the lamp with full health. On every screen it goes out like a flame and lights again there, never drawn moving between | Host. Your PC moves you |
| **Alone, or both fall** | As today: fade, full health, no Light, control within 3 seconds. All stand at the lamp, Trundlers are back, and the Bell hangs whole **and waits** | Host |
| **What is kept** | Scrap, crafted things, cut piles, the broken wall, lit lamps. Nothing is dropped | Host |
| **Into the Bell's room** | Press Up at the doorway in room 6. The same way out | Your PC moves you |
| **The fight starts** | The first hit on the Clapper, as today. Anybody elsewhere is moved in, Ghosts too, and the doorway shuts | Host |
| **The Bell is beaten** | It stays beaten. **Every player in the game gets 1 Bell's Spring**, Ghosts too. All stand up fresh, and the doorway opens | Host |
| **The end** | The street lamp at the top of the Shaft is behind a shutter, and a swing at it clinks. The shutter opens for good when anybody Reels to the upper Reel hook. Then one hit lights the lamp for everybody: "That is all for now" | Host |

### Joining late and leaving

- **Joining:** you appear at the lamp, or in the Bell's room during a fight, with full health and nothing else. Every pile is whole for you. If the Bell is beaten, you get a Bell's Spring, so you can make the Reel. Everything else is as the others see it.
- **A Guest leaves:** their Scrap and crafted things go with them. If they join again, they start as above. The Bell keeps its health. If only a Ghost is left, everything restarts, as today.
- **The Host leaves:** the game ends for all, and nothing is saved.

## What is NOT in it

Saving; other enemies; Glowbuds; outfits, so the Clapper gives nothing yet; other upgrades; dropping materials; fighting the Bell again; the shortcut; the two levers; building in the Base; borrowing the Host's moves (it needs characters that are saved); more than 2 players; final art and music.

## For the Lead Programmer: where today's code differs

- `BellBoss.OnRestarted` starts the fight again at once. Here it must wait for the Clapper. `defeatResetSeconds` must not bring a beaten Bell back.
- The Bell aims at every player in the game, wherever they are. That is why everybody is moved in.
- Fixed hooks are found by `number` alone. With all rooms in one scene, numbers must differ across the whole area. The arena uses 1, 2 and 3, and the rooms use 11 to 14.
- One `RoomBounds` covers rooms 1 to 6 and 8, for the camera. A Ghost must be kept in by the room edges instead, and no higher than y 8.
- `CanTether` gives one answer for all players, but a Reel hook's answer depends on this PC's player.
- `hostHitDistance` is 4. A Guest's Lunge reaches 2.4 while moving at 22, and I expect the Host to see them about 2 units behind. It could refuse good hits.

## What to watch in the first hand test

1. Do they go back to the bench without being told, and say what they want to make?
2. After making Lunge, do they use it on the next Trundler by themselves?
3. Is the first Trundler hit on them "my fault", or "I didn't see it"?
4. Does anyone Reel when they meant to swing, or pull a friend when they meant to fly? Count both.
5. After the Bell, do they hurry to the Shaft, or ask "what now?"
6. With two: does one ever wait, bored, while the other is at the bench or far away?

**It is fun enough to build further if** both times something is made, the player goes to try it at once without being told.

## Open questions

| Question | I recommend |
|---|---|
| Should left-over Scrap buy anything? | No. If players ask for more to make, that is the answer we hoped for |
| The design says some materials drop when you fall alone. Now? | Not in this version. It would blur the one question. Add it with saving |
| Is it right to move a friend into the Bell fight from anywhere? | Yes for this version. The full one can ask them first |
| Should the Reel work on ordinary hooks too? | Yes. If the hand test shows many accidental Reels, keep it to Reel hooks |
| May the Bell be fought again here? | No. Restart the game for that. The full version adds the lever |
