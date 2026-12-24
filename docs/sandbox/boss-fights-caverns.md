# The boss fights of the Caverns

Written 2026-12-25 by the Game Designer (AI). The table of all, and the rules that are the same for all: [the boss fights](boss-fights.md). Bodies, entrances and ends: [the creatures of the Caverns](creatures-caverns.md). **First guesses; nothing here is built or played.**

### The Mother Lode · mini boss · stage 3

About 700 health, the same for one player and for four. Step 2, deep in the Caverns, for whoever has the weapons of stage 3 or good friends.

**The fight in one sentence:** it swims in rock like a fish in the sea, and you dig its sea away.

**Its place.** A cave with rock all round, 36 wide and 20 high altogether, and at least half of that is natural stone: a pillar in the middle, thick walls, a floor 5 deep. **It is ordinary stone, also where hard stone lies all round:** its warmth has made the rock brittle, and every pick can dig here. The World maker looks for such a place and sets the vein there. Outside it is the frame. When it wakes again, the rock is whole.

| Attack | You see before | What happens | The answer |
|---|---|---|---|
| **Points** | The golden line runs along the floor under your feet | Where it lay, points of crystal shoot up. They stand for 3 s | Off the line. Or stand on built Blocks: there it cannot swim |
| **Leap** | It gathers at one place in the wall, bright as a lamp, and dust falls there | Straight through the cave into the rock on the other side. **Only now is it in the open** | One step aside, and strike the line as it passes. A thread on it holds it in the air, 1.5 s |
| **Calls the Ore** | **Every ore in the cave begins to glow** | All of it flies to it, out of all walls, and it wears the pieces: a coat of 150 | Not between ore and vein. Behind a Block: that breaks, and you are whole. Whoever has dug the ore out before leaves it naked |
| **Fork,** from half health | The line trembles and splits | It leaps as three. Two of them are only copper | **Carry a light near it: gold shines yellow, copper stays red-brown.** Strike the right one |

**Its sea.** It can swim only in natural stone, and can turn only where the stone is 2 thick or more.

- **Dig rock away,** and it has fewer ways. You see its road light up faintly before each move, so you can cut it off.
- **Where you put built Blocks,** it cannot go in. A wall lined with planks is shut.
- **If it must leap and finds no rock on the other side,** it falls on the ground and wriggles there, 4 s Open. That is your aim.
- It never fills rock in again.

**At half its health** the coat stays off for good, and so it is quicker: 12 a second instead of 8. And it *Forks*.

**The moment everybody will talk about: "It has only the one stone left."** Somebody has dug and dug, and in the middle of an empty cave one last lump hangs in the air, 2 × 2, gold inside, going round and round. And all of you stand round it, quite still, with raised weapons. Who strikes the stone?

| Players | |
|---|---|
| **Two** | One digs, the other waits where it must come out. One holds it with the thread in the leap, the other strikes |
| **Three and four** | One wall each. *Points* run after two of you, one after the other |
| **A Ghost** | Floats through rock, and so it can be **in there with it.** It sees the whole vein, bright, while you see only what lies at the surface. Its shove frightens it out: it must *Leap,* once in 12 s |
| **Alone** | You do not need to dig all. **Dig a ring round yourself,** 2 wide: whatever it does, it must leap over. Held by your own thread it hangs for 1 s |

| Boss | Attack | Warning, s | Damage | Size and speed | Open, s |
|---|---|---|---|---|---|
| The Mother Lode | Points | 0.7 | 34 | 8 long, points 2 high, 1 free between two | 0 |
| The Mother Lode | Leap | 0.8 | heavy 68 | 1 thick, 20 long, 14 a second | on its way; 4.0 if it finds no rock |
| The Mother Lode | Calls the Ore | 1.2 | 34 | Pieces of 1, 12 a second, from all sides. At least 20 s apart, at most twice | 1.0 |
| The Mother Lode | Fork, below half | 1.0 | 34 | Three lines, each 10 long, 4 apart, 14 a second | on its way |

- The ore you knock off its coat is yours. What it called out of the walls is no more in the walls: the cave does not give more ore than it had.
- **Ore dug before you wake it** you may keep. Greed is a plan here: it makes the fight easier.
- **In rock it cannot be hurt.** If it has not leapt for 10 s, it does so next.

**Smallest version:** Points, Leap, digging away, the last stone. Then Calls the Ore, then Fork with the light.

**For the programmers:** a way through cells that are natural stone and hang together, made by the Host like a Mob's way, asked anew after each dug Block near it. It is a pure rule, so it can be tested without Unity.

**What I doubt:** digging takes long: 36 × 20 half full are 360 Blocks. Nobody should dig all of it, about 60 at the right places are enough. If grey boxes say more than 90, its place gets smaller.

**Tests:** the last lump dug while it is inside (it falls and lies Open); two separate pieces of rock; a player who has dug themselves in; it never leaves the frame; built and dug again as natural (what a player has placed is never natural stone).

### The Other Two, what was missing

Stage 7, optional, 11,000 health for both together, step 8a. In the tables they still have their old name, The Two Who Went Up, until their step. **Stands as it was:** [the design](bosses-and-their-weapons.md#the-two-who-went-up--stage-7--11000-health), [the numbers](bosses-and-their-weapons.md): Tripwire, Sling, Catch, and at most 12 Blocks that they dig or place.

**The fight in one sentence:** they do everything you do, also the best thing: they get each other up.

**A new rule, and it is the heart of it.** At two thirds, at one third and at the end one of them sinks to their knees, whoever has taken more. **And the other drops everything, runs there, throws their thread and pulls them up, 2.5 s, as you would.**

- **If you let them,** both get up, and have 400 health back.
- **If you keep them apart for 6 s,** by a wall, a pit, a thread on whoever is running, or because you stand between, then this third is won, and they shake hands about it.
- Nobody may strike the one who kneels: blows go through. It would not be decent, and it does nothing.
- At the end it is the same once more. Then the other sits down too, and laughs.

**A new attack, *Floor Gone*:** she kneels, and the ground under one of you glows; then it is a hole 4 deep, and he puts a lid on it. Dig yourself out, or be pulled. It hurts nobody, but takes one of you away for as long as your friends let it.

**The moment everybody will talk about: "She got me up!"** Once in the fight, when one of you is a Ghost and no friend can come, one of the two stops, says *wait, wait,* throws a thread on the Ghost and gets them up. Then she takes three steps back and it goes on. With two players and more, once for all of you.

| Players | |
|---|---|
| **Two** | Two against two: the truest form. Watch whom you have hurt more, that one will kneel |
| **Three and four** | They have a third pair of hands: the forty lamps on his back light up, and an old *Watchman* of theirs carries Blocks for them. Not a third fighter, only more building: 20 Blocks at once |
| **A Ghost** | They see it, and nod to it. It can lift the lid of a *Floor Gone* with its shove |
| **Alone** | One of them sits down: *that would not be fair.* The other fights, and the first gives you advice, and gets the other up only if you let 10 s pass |

| Boss | Attack | Warning, s | Damage | Size and speed | Open, s |
|---|---|---|---|---|---|
| The Two Who Went Up | Floor Gone | 0.8 | none | 2 wide, 4 deep, under one player. The lid is one Block thick. At least 12 s apart | 1.5, she who digs |

**The light:** their cave has forty lamps, all of them found. It is the only bright place in the deep Caverns, and stays so.

**Smallest version:** the three old attacks, getting each other up. They dig with *Floor Gone* and build nothing but the lid. Then ladders and lift, then *"She got me up".* If two such opponents are too much work, they stay out: nobody needs them for the way.

**What I doubt:** getting up twice can make a long fight longer. If somebody fails to part them three times, they stay on their knees at the fourth by themselves.

**Tests:** both reach a third in the same moment (the one with less health kneels); the kneeling one is walled in (that counts as apart); a Ghost is got up by a friend and by her in the same moment; the last player standing falls while she is on her way: nobody restarts, she arrives.
