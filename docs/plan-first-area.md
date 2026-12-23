**Old plan, from before the game became a sandbox** ([decision 15](decisions.md)). [design.md](design.md) wins wherever they differ. Good ideas here may be used again.

**Draft, not approved.**

# The first area: how it plays

Written 2026-12-23. This is step 2 of the build order in the [design](design.md). Nothing here gets built until friends have played the first test and you approve this. All names (rooms, enemies, materials) are working names. All times and costs are guesses until someone plays them.

**The idea:** walk a short route that teaches one thing per room, beat the Bell, craft a new move from its Spring, and use it to open the way up.

## 1. The first 30 minutes

| Minute | Alone | With a friend (where it differs) |
|---|---|---|
| 0–2 | **Wake:** run and jump | The Guest joins. Both try things |
| 2–4 | **Long Step:** first dash, over a pit | One can tap the Tether on the other to pull them across |
| 4–5 | **Base:** see the bench and what you could make | Each player has their own materials and recipes |
| 5–8 | **Scrap Yard:** first enemy, the blade, Light and healing | One draws the enemy, the other hits. Hold heal on the Tether to pass Light |
| 8–9 | Step back into the Base and craft **Lunge** | Both craft their own |
| 9–13 | **Hook Hall:** swing on hooks | A player who keeps falling can be pulled over |
| 13–15 | **Garden** (optional): flying enemy, plants | A friend is something to swing from where there is no hook |
| 15–17 | **Long Walk:** enemies that throw | One rushes, one watches the other's back |
| 17–20 | **Broken Crossing:** everything together | Optional two-lever treasure |
| 20–22 | **Checkpoint.** Open the shortcut, go to the Base, craft | The same |
| 22–28 | **The Bell.** Lose a few times, then win | Snare rescues and the weak point. Revive each other |
| 28–29 | At the Base, craft the **Reel** from the Bell's Spring | Each player crafts their own |
| 29–30 | **Shaft:** tap a high hook and fly up | Climb together |

A new player may well spend longer on the Bell. That is fine: the shortcut makes crafting and coming back quick.

## 2. Map

```mermaid
flowchart LR
    R1[1 Wake] --> R2[2 Long Step]
    R2 <--> R3[3 Base]
    R3 <--> R4[4 Scrap Yard]
    R4 <--> R5[5 Hook Hall]
    R5 <--> R6[6 Garden, optional]
    R5 <--> R7[7 Long Walk]
    R7 <--> R8[8 Broken Crossing]
    R8 <--> R9[9 Checkpoint]
    R9 <--> R10[10 The Bell]
    R9 <-->|"shortcut: lever on the Checkpoint side"| R3
    R3 <-->|needs the Reel| R11[11 Shaft]
    R11 <--> R12[12 High Room]
```

One **screen** is what the camera shows now: about 25 units wide and 14 tall. A Lantern Spirit is 0.8 units.

| Room | Purpose | Screens | Teaches | What blocks the way | What opens it |
|---|---|---|---|---|---|
| 1 Wake | Safe start | 1 | Run, jump | Ledges 3 high, gaps up to 4 | Jumping |
| 2 Long Step | First real skill | 1.5 | Dash | A pit 8 wide | Jump, then dash |
| 3 Base | Home: bench and one room to build | 1 | Crafting | Nothing | – |
| 4 Scrap Yard | First fight | 1.5 | Blade, down hit, heal | A wall of scrap | Cut it down |
| 5 Hook Hall | The Tether | 2 | Hold, swing, let go | A pit 16 wide | Two hooks |
| 6 Garden | Side room, plants | 1.5 | Up and down hits | Nothing | – |
| 7 Long Walk | Ranged danger | 1.5 | Dash past shots, close in | Nothing but enemies | – |
| 8 Broken Crossing | Test of everything | 2 | Swinging with enemies near | Two hook pits | Swinging |
| 9 Checkpoint | Rest before the boss | 1 | Checkpoint, shortcut | Shortcut gate | Hit its lever |
| 10 The Bell | Boss (already built) | 1.2 | – | The Bell | Beating it gives the Bell's Spring |
| 11 Shaft | Try the new move | 1.5, tall | Reel | Ledges 8 high | Reel hooks |
| 12 High Room | Last materials, a view of what comes later | 1 | Reel with enemies | End of the area | – |

**Can every gap be reached?** Worked out from `Movement.asset` and `Tether.asset`, not yet tried in these rooms:

| Move | Reaches | This area asks for at most |
|---|---|---|
| Jump up | 3.5 high | 3 |
| Run and jump | 5.9 far (about 7.5 with every bit of timing help) | 4 |
| Jump and dash | about 10 far | 8, so a plain jump cannot make it |
| Tether | 6 long. The test room's 16 pit with two hooks passes its automated test | Copy that pit exactly |
| Reel | Flies to a hook within 6, then hops 1.5 | Hook 8.5 above the floor, ledge 8 |

A pit never hurts: you return to the side you came from. Every required path can be done alone.

**One thing to check first.** Reading the code (not testing it): on a hook you can press jump, grab again, press jump again, and climb higher each time. So "too high" may not stop a good player. That is why the area's one locked door is a special hook, not a height.

## 3. The new move, made from the Bell's Spring

| Choice | What it does | Opens | Work and risk |
|---|---|---|---|
| **A. Reel** (recommended) | **Tap** the Tether on a hook and you fly to it, hop, and get your dash back | **Reel hooks:** small hooks you cannot swing from. Rooms 11 and 12 | Small. Uses the Tether's button and reuses the friend-pull code. Accidental taps need testing |
| B. Drop | In the air, hold down and dash to slam straight down | Cracked floors | Medium. A new button mix and a new attack to balance |
| C. Second jump | Jump again in the air | High ledges | Very little code, but plain, and friends or hook tricks could skip the ledges |

**Why A:** "tap means pull" is already learned on friends. It makes the Tether, the thing that sets this game apart, matter more. The flying is done by your own PC, and others already see what you are attached to, so it adds almost no online code. It also helps in the Bell fight: fly up out of a Sweep.

A Guest who has not earned it borrows it in the Host's World, as the design says.

## 4. The fast blade and its upgrades

The blade starts as it is now: forward, up and down, 3 swings a second, down hit bounces you. Each upgrade stays on once crafted. There is no menu for swapping them yet.

| Upgrade | What changes in play |
|---|---|
| **Lunge** | Attack during a dash: a long stab that carries you through small enemies |
| **Bounce Edge** | A down hit gives your air dash back, so you can bounce and dash from enemy to enemy |
| **Circle Cut** | Attack while swinging on the Tether: the blade hits all around you |

**Turn Back** (hit a thrown ball back at the thrower) is cut from this area.

## 5. Materials and recipes

| Material | Where from |
|---|---|
| **Scrap** | Scrap piles you cut (3 each) and enemies (1 each) |
| **Glowbud** | Plants |
| **Bell's Spring** | Beating the Bell, always |
| **Clapper**, the Bell's Boss Part | Beating the Bell in a fight where its Clapper was broken |

Everyone present at the win gets the same boss rewards, Ghosts too. Nothing is paid for a fight you lose. The Bell can be fought again, so a missed Clapper costs one more win at most. Only the Reel is ever required. Each player can take each pile and plant once per World, so a friend who joins later misses nothing.

**Smallest version:** one weapon and two outfits.

| Item | Cost | Enough by |
|---|---|---|
| Fast blade | You start with it | Start |
| Lamplighter's Coat (outfit) | You start with it | Start |
| Lunge (blade upgrade) | 6 Scrap | Room 4 |
| Reel (new move) | 1 Bell's Spring | First win |
| Bell Coat (outfit) | 1 Clapper, 6 Scrap | First win with the Clapper broken |

All are made at the Base. This needs 12 Scrap; rooms 4 and 5 hold 15, before the Bell.

**Full version adds:**

| Make | Where | Cost | Enough by |
|---|---|---|---|
| Bounce Edge | Base | 6 Scrap, 2 Glowbud | Checkpoint |
| Circle Cut | Base | 8 Scrap, 3 Glowbud | Checkpoint |
| +1 health (once) | Checkpoint | 4 Glowbud | Checkpoint, if you visited the Garden |
| Lamp Room: +3 Light storage for everyone | Base | 10 Scrap | Any time, one per World |

Together the recipes need 36 Scrap and 9 Glowbud. The rooms hold more, so nobody ever has to farm (enemy drops are extra). The Level Designer may move piles and plants, as long as the totals and the "enough by" column still hold:

| In room | 2 | 4 | 5 | 6 | 7 | 8 | 11 | 12 | Total |
|---|---|---|---|---|---|---|---|---|---|
| Scrap | 3 | 9 | 6 | 3 | 6 | 9 | 3 | 6 | **45** |
| Glowbud | – | 1 | 1 | 4 | 1 | 2 | 2 | 3 | **14** |

### Outfits (added to the design on 2026-12-23, [decision 7](decisions.md))

One is worn at a time, changed at the Base or a checkpoint. An outfit changes one rule. It never changes speed, jump, reach or the size of what can be hit.

| Outfit | Its rule | With a friend |
|---|---|---|
| **Lamplighter's Coat** | Healing takes 0.6 s instead of 0.8 | Passing Light also takes 0.6 s |
| **Bell Coat** | Finishing a heal sends out a small ring that pushes small enemies away. It does no damage and does not move a boss | The ring also clears the space around a friend or Ghost beside you |

**What this breaks:** the Bell Coat is earned after most enemies are behind you, and in the smallest version only room 4 has any, so room 11 needs a Trundler or two to use it on.

### Small rewards for exploring

These make secrets differ from each other. None makes a player stronger, so none needs balancing.

| Reward | What it does | Kept by |
|---|---|---|
| **Street lamp** | Hit a dark lamp in a hidden spot and it stays lit. One more light also shows in the view from the Base | World |
| **Keepsake** | A small object that appears on a shelf at the Base, for everyone to see | World |
| **Thread pattern** | Changes how your Tether is drawn: beads, a braid, dashes. Never its colour, because colours carry meaning | Player |

## 6. Small enemies

Three. **Touching them does not hurt.** Only an attack hurts, and every attack has a clear change of shape and a sound first. Each does 1 damage. The Host runs them. They return after a rest at the checkpoint or a full fall.

| Enemy (hits to beat) | What it does | Warning | Teaches | With two players |
|---|---|---|---|---|
| **Trundler** (3) | Walks, then rushes at you | Stops and leans back, 0.6 s | Jump over, hit after | It rushes one, the other hits it as it passes |
| **Drifter** (2) | Floats, then dives in a straight line | Puffs up, 0.7 s | Up hit, down hit bounce | It picks each player in turn |
| **Lobber** (3) | Stands on a ledge and throws a ball in an arc | Lifts the ball, 0.8 s, and a mark shows where it lands | Watch the mark, dash, get close | Throws twice, one at each player |

## 7. What friends can do (never required)

- Pull each other up and across with a tap, and swing from each other.
- Pass Light, revive a Ghost, and as a Ghost shove a Lobber's ball away.
- **Two levers** in room 8, a screen apart, that must be hit within 1 second of each other. They open a small treasure that no recipe depends on.
- Explore different rooms. From the checkpoint, anyone can jump to a friend who is at the Bell.
- In the Bell fight: rescue from the Snare, and hold the weak point open.

## 8. Size, what is left out, and order of work

**How much to make**

| Thing | Count |
|---|---|
| Rooms | 12 (1 already built) |
| Room pieces | 11: block, hook, reel hook, pit, breakable scrap (wall and pile), plant, lever, gate, checkpoint, bench, build spot |
| Enemies | 3 |
| Short animations for real art | About 35: Lantern Spirit 12, enemies 12, Bell 7, room pieces 4. Most Spirit and Bell ones are needed whatever the map |

**Left out:** other weapons, Residents and Quests, Seasonal Events, enemies you can Tether to, a second boss, a harder Bell, choosing between upgrades, more than one kind of Base room, rivalry, running your World without the Host, and lowering an advanced Guest's power.

**Smallest version worth building first:** rooms 1, 3, 4, 5, 9, 10 and 11, one enemy (Trundler), Scrap only, Lunge, the Reel and the Bell Coat, plain shapes, nothing saved. It answers one question: is "explore, beat, craft, open" fun? If not, do not build the rest.

**Build steps**

1. Pass the first test's gate. Fix what friends found.
2. Test the hook-climbing above and decide whether to keep it.
3. Several rooms in one Unity scene, with the camera moving between them. Add tests that each gap can be crossed, and not without the move it teaches.
4. Checkpoint: falling alone, falling together, and jumping to the Bell.
5. Trundler.
6. Scrap, the bench and recipes (each player's own).
7. The Reel and reel hooks.
8. The Bell stays beaten and gives its Spring, and the Clapper if that was broken. Then the two outfits.
9. **Playtest the smallest version.**
10. Saving: the player's gear and recipes, and the World's progress and Base.
11. The other rooms, two enemies, the other upgrades, shortcut, levers and Lamp Room.
12. Make the Tether between players and the Bell work for 3 and 4 players (today they are built for 2).
13. Real art and sound, then playtest the whole 30 minutes.

## 9. Decisions only you can make

| Question | I recommend |
|---|---|
| Which new move? | The Reel, because it grows out of the Tether and is cheap to build. |
| Do outfits belong in the game? | Yes, if they stay this small: one worn at a time, one rule each. |
| Should winning and breaking a part give different rewards? | Yes. A win always gives the Bell's Spring for the Reel, so nobody is stuck. Breaking the Clapper first adds the Bell Coat's material. |
| Can the Bell be fought again after a win? | Yes, with a lever to wake it, so a friend who joins later can have the fight. |
| When alone, the design says "some materials drop". Which? | Half your Scrap and Glowbud. They wait where you fell until you collect them, however often you fall. Never a Spring or a Clapper. |
| With friends, what if you fall far from everyone and become a Ghost? | After 10 seconds you may choose to return to the checkpoint, so you are not left waiting. |
| Are all blade upgrades on at once? | Yes for this area, and choosing between them comes with the next one. |
| A friend joins after you have taken the scrap and plants. Can they still take them? | Yes, each player once per World, so they can craft too. |
| Is 12 rooms the right size? | Yes, but build the 7-room version first and decide after people play it. |
