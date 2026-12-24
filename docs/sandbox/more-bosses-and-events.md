# More bosses, mini bosses and World Events

Written 2026-12-24 by the Game Designer (AI) after [decisions 30 and 33](../decisions.md) and [QA's strict check](coverage-user-list.md). It adds to [the first eleven bosses](bosses-and-their-weapons.md) and [the first World Events](events-and-places.md); where nothing is said here, their rules hold. **Paper only: nothing here is built or played.** All names are working names, all numbers first guesses.

## 1. Rules that all the new ones follow

1. **One idea each, and no idea twice.** If two feel alike in a trial, one changes.
2. **Everybody can be beaten alone.**
3. **What wakes a boss never runs out.** Most need no thing at all. What is made by hand comes from Mobs or a shop. After a first win the memory lamp works as for all others (5 lamp oil).
4. **Hiding never wins.** Each boss has one thing that finds you behind Blocks.
5. **Nothing you need is behind an optional boss.** "Main" means that something on the way to the ending waits for it.
6. A frame around the place, Blocks that break in the fight and come back to your bag, health that grows with friends (a third more for two, twice for three, two and two thirds times for four: [balance](balance.md)): all as before.
7. **Cost:** small (like Nobody Home), middle (like Neverback), large (like The Two Who Went Up).

A weapon in a line is a promise, not a plan. Its numbers are in [all weapons, step by step](weapons-by-step.md#5-the-numbers); each gets its own section in the step in which it is built.

## 2. The new bosses

### The Big Drip · stage 2 · optional · 1,050 health · step 5 · cost: middle

**Two jobs:** the early boss of the Candle Works, and the end of [Drip Night](#drip-night).

- **What you see:** a hill of warm pale wax with a hundred crooked wicks on its head, half of them lit. It leans over you like a big soft uncle.
- **Its one idea: it takes the shape of the hole you dug.** When it flows into a hole it sets after 2 seconds and climbs out in that shape.

| The hole | It comes out as | And then |
|---|---|---|
| Deep and narrow | A tall candle | It topples in one direction. While it lies there, its wicks are in reach |
| Wide and flat | A slab | Slow, and it can only fall on you. Its back is soft |
| Round, about 5 by 5 | A ball | Fast. It rolls, and down into the next hole you dug |
| Three small ones | Three little ones | Each has a third of the health, and they get in each other's way |

- **Attacks:** *Flop* (it swells, 0.8 s, and falls forward), *Drops* (its wicks lean over, and hot drops fall in a row), *Pour* (it melts, runs along the ground and into every tunnel; this is what stops hiding).
- **Digging:** you make its mould. **Building:** a Block in the hole leaves a notch, and a candle with a notch breaks in two. **Light:** a flame close by keeps it soft for longer.
- **Thread:** hold on to a burning wick and pull it out, like a splinter. Three wicks less, and it sets more slowly.
- **How it is woken:** it ends Drip Night. Or light the great wick in any Candle Works with 5 lamp oil.
- **A first win opens:** *Soft Landing*, an Accessory: once in each fall you land on a cushion of wax. **From step 6 on, when liquid wax comes,** also scooping and pouring it, and **moulds**: furniture and statues cast in a hole of your own shape ([how](#casting-in-a-mould)). Whoever won before has it from then on.
- **Weapons:**
  - Steel, **Soft Hammer:** its wax head takes the shape of the last thing it hit, and hits like it: stone is heavy, a spring bounces, a wheel rolls on.
  - Shot, **Seal Gun:** thick drops of sealing wax. A Mob that touches a wall stays there, with your seal on it.
  - Spark, **Ten Wicks:** ten flames in one throw, each to its own target. They light again one by one while you hang on a thread.
  - Flock, **Moulded Friend:** pour it into a hole, and a helper of that shape climbs out: a tall guard, a flat bridge, a rolling ball.
- **Friends will say:** "Dig it narrower!"

#### Casting in a mould

By the Game Designer, 2026-12-24. First guesses. **What the boss does with your hole, you now do yourself.** Step 6: liquid wax comes then, one step after the boss. The great wicks of an earlier win wait in your bag.

1. **Dig a hole** in natural or placed Blocks: closed at the left, the right and below, open above. 1 to 64 free Spots that touch each other, at most 8 wide and 8 deep.
2. **Fill it with liquid wax** to the brim, from a bucket.
3. **Hang a shape wick in it** (5 for 1 great wick, at the Workbench). After 2 seconds the wax has set and stands beside the hole, on the side you stand on.

| The hole is | You get |
|---|---|
| Exactly as wide and as high as a [piece of furniture](filling-gaps.md#how-large-everything-is) | That piece in the Wax theme, or a statue: you choose. If several pieces have this size, among them. What a piece [needs on top](filling-gaps.md#furniture-in-themes-row-95) (a clock its cogs, a lamp its lamp) you still bring |
| Anything else | A **wax statue** of exactly that shape. You can stand on it, dye it, and pick it up with one swing. It counts as furniture, not as Blocks: no Biome, no wall of a room |

| | |
|---|---|
| **Cost** | The wax in the hole and 1 shape wick. No candle wax, no timber |
| **From the bosses** | 25 great wicks for the first win: 125 shapes. 8 for each later one |
| **If it does not work** | Not full, open at the side, too large or no room beside it: the wick goes back into the bag with a soft *no*, and the first faulty Spot blinks. The wax stays |
| **Limits** | 40 statues for each player in a World. Not in a boss place |
| **For the Programmer** | A statue is its width, its height and at most 64 yes or no: 8 bytes and the dye. The Host checks the hole and takes the wax in one step |

### Hold Still · stage 3 · optional · 2,100 health · step 5 · cost: middle

**Job:** the boss of the Hush. A World with the Crumble has Going Down instead; both stand for the same place in the line and give the same amount.

- **What you see:** a pale street without colour. In the middle a photographer's camera as tall as a house, on three wooden legs, under a black cloth. Everything around it hangs in the air like in a picture.
- **Its one idea: its dangers move only while somebody moves.** Stand still, and a thrown glass plate hangs a hand's width from your face. Take a step, and everything goes on by one step.

| Attack | Warning | Answer |
|---|---|---|
| **Plates:** glass plates fly from its bellows, many at once | You see their whole way, because they hang there | Go three steps, stop, look, go on |
| **Flash:** a white cone | The shutter opens a little further with every step anybody takes | Do not be in the cone when it is fully open. It goes through Blocks |
| **Three legs:** it steps over to where you are | One leg is lifted and stays in the air until you move | Walk under it |

- **What does not count as moving:** hitting, **placing a Block**, and **being pulled**. So you may build a wall in front of a hanging plate in complete peace.
- **Digging** counts as moving, but slowly. **Building** is thinking time turned into a wall.
- **Thread:** hanging still on a thread is standing still. And if a friend who stands still pulls you, **nobody moves, and you travel across the whole room for nothing.** That is the moment of this fight. Alone, a hook does it: reel yourself in, and it counts half.
- **With friends:** it moves as much as the one who moves most. So somebody has to say "Stop!"
- **How it is woken:** in every Hush lie **Stopped Hours**, clocks under glass. Break one, and you find something early and good ([the list](#what-lies-in-a-stopped-hour-and-under-a-tired-chain)). The first ever broken in a World also brings a Falling Hour. **Each third one wakes Hold Still.** A new one forms every day, and its own frame stays pale until it is beaten, so there is always one.
- **A first win opens:** **clearing chalk** at Crumb's ([living World](living-world.md), section 3): throw it, and a patch of 5 × 5 sick ground is well again. And *Lens Cap*, an Accessory: stand still for a second, and the first thing that would hit you stops in the air.
- **Weapons:**
  - Steel, **Left Hanging:** every swing stays in the air for 3 seconds, where you made it. Mobs walk into it.
  - Shot, **Flash Pan:** a wide, short flash. Whatever was in the picture stands still for a moment, and the picture falls out for your wall.
  - Spark, **Negative:** throw a square in which light is dark and dark is light. What is inside gets hurt when you put it down, and again when you take it away.
  - Flock, **Family Portrait:** hang a picture on any wall. The people in it lean out and hit whoever walks past.
- **Friends will say:** "Nobody. Move."

**Online:** the Host adds up how much anybody moved and moves the plates by it. Your own PC decides whether one touches you. On a bad connection the plates go on for about 0.15 s after you stop; that must be tried first.

### Going Down · stage 3 · optional · 2,100 health · step 6 · cost: middle

**Job:** the boss of the Crumble.

- **What you see:** a rusty hotel lift, brass gate, a little bell, two green buttons for eyes. You step on the landing, the bell says *ding*, and **the whole floor gives way.**
- **Its one idea: the fight is one long fall.** You, the lift and half a street fall together, down past cellar after cellar, until one of you is beaten. In the game the room stands still and the walls run upwards, as with Nobody Home, so nobody slides about online.

| Attack | Warning | Answer |
|---|---|---|
| **Next Floor:** a slab of street rushes up from below, right across | A dust line and a rising creak, 1.2 s | **Dig a hole through it** before it has carried you up to the ceiling, or stand where it has a gap |
| **Doors:** the gate opens, and it snaps to the left or right | The arrow above the door lights | Be on the other side, or jam the gate |
| **Counterweight:** a great iron weight comes down from above | The cable hums and a shadow grows | Swing aside. It smashes every Block |

- **Digging:** the way through. A better pick means more time to hit. **Building:** a Block placed in the air falls along with you, so it stays where it is, until the next slab sweeps it away. A Block in the gate jams it for 3 seconds.
- **Thread:** take the lift's cable, and you ride on its roof where nothing hits you, for as long as it takes to notice you.
- **With friends:** one digs the hole, the others follow through it.
- **How it is woken:** in every Crumble hang **Tired Chains** with old weights. Cut one, and something useful falls down with it ([the list](#what-lies-in-a-stopped-hour-and-under-a-tired-chain)). **Each third one calls the lift.** They grow rusty again after a day.
- **A first win opens:** the same clearing chalk, and *Handrail*, an Accessory: when ground gives way under you, your thread takes the nearest edge by itself, once in 10 seconds.
- **Weapons:**
  - Steel, **Falling Short:** a short stabbing blade that loses a piece with every hit. Dash, and all the pieces fly back through whatever is in between.
  - Shot, **Rivet Gun:** fast and small. At the tenth rivet everything you riveted comes apart at once.
  - Spark, **Weak Spot:** touch the ground, and it is gone for 2 seconds, and then it is back. Whoever stood on it is in the cellar.
  - Flock, **Lift Boy:** a small lift that goes up and down in one place, hits what it passes, and takes you with it if you step on.
- **Friends will say:** "Which floor?" "All of them."

### What lies in a Stopped Hour and under a Tired Chain

Added on 2026-12-24. Both give the same, each in its own evil; the Hour in step 5, the Chain in step 6. **Each player near it has their own finds,** as with a chest. Odds and amounts are first guesses.

| | Stopped Hour (Hush) | Tired Chain (Crumble) |
|---|---|---|
| **How it breaks** | 60 health, any weapon. The glass rings: Mobs within 20 hear it | 60 health, any weapon, or cut it with the pick. The weight falls: 0.9 s of warning, the hit of an [Hour weight](living-world.md#the-traps-in-numbers) |
| **Always** | 4 Hush glass, 2 Hush dust, 10 Mobs' worth of coins | 4 green bronze, 2 patina, 10 Mobs' worth of coins |
| **Your first one in a World** | Surely one of the four weapons below | The same |
| **Each further one** | One roll in the table | The same |
| **How many** | 6 in a Small World, at least 3 to be reached. **One new one each Bright** until there are 6 again, at least 40 Blocks from any placed Block | The same |

| Of 100 times | You find |
|---|---|
| 25 | **One of four early weapons** that you do not have, one for each Class: *Plumb Bob* (Steel), *Bottle Rocket* (Shot), a *Gem Lamp* (Spark), *Back Stove* (Flock). If you have all four: two Tunings to choose from |
| 10 | *Stopped Button* in the Hush, *Loose Button* in the Crumble. If you have it: 10 Mobs' worth of coins more |
| 20 | 20 special shots of one kind: Chime, Splinter or Wax |
| 20 | 3 lamp oil and 5 oil |
| 15 | 2 Thin Smoke potions |
| 10 | Spare parts: 4 cogs, 2 springs |

- **Luck counts** for the first two lines. No count of misses: after the first sure one nothing here is the only road, for all four weapons can be made.
- **The third one** wakes the boss at once, and what it holds lies there when the fight is over, won or lost. The count belongs to the World and starts again after each waking.

### Special Delivery · stage 4 · optional · 4,000 health · step 6 · cost: middle

**Job:** the boss of the Frost Yard, and the one whose wounds stay when you fall.

- **What you see:** a warehouse gets up. A giant porter of ice crates, frozen coats and rope, with one very small parcel in his hands. He reads the address, sighs a cloud, and starts walking.
- **Its one idea: he has somewhere to go, and you have as long as his walk takes.** There is no room and no frame. He crosses the real World to the other edge, in about three days of the clock. At every Dim he sits down and sleeps. **His wounds never heal:** fall, get up, eat, come back an hour later, and he is as tired as you left him.

| Attack | Warning | Answer |
|---|---|---|
| **Step:** his feet, only for those in the way | The foot hangs in the air for 0.8 s | Dash through under him |
| **Puts Something Down:** a crate as large as a room, on you | He groans and bends one knee | Move. The crate stays as Firm ice for a day, and you may keep it |
| **Cold Breath:** when you have hurt him, a cloud: Cold | He blows on his hands first | A lamp, or his other side. It goes round corners |

- **Digging:** a pit 6 deep holds him for 10 seconds. He steps over anything smaller. **Building:** he walks **round** every Base and never breaks what somebody built; a wall in open country he simply lifts and puts down again behind him, politely.
- **Thread:** the ropes on his back are hooks. Climb up and pull the frozen knots open: each one drops a crate with things in it.
- **If he arrives,** he hands over the parcel, somebody at the World's edge says thank you, and he walks home. You lost nothing. He goes again whenever you ring.
- **How he is woken:** ring the bell on the loading ramp in the Frost Yard. No thing needed. While nobody is near, he stands still, because the World there does.
- **A first win opens:** *Cold Box*, a second small chest of your own that travels with you to every World, beside the Luggage Ticket. And you may open the parcel. (It is a pair of warm socks. They are an Outfit piece, and everybody wants them.)
- **Weapons:**
  - Steel, **Ice Tongs:** grab a small Mob and carry it. Throw it, or hit the others with it.
  - Shot, **Fragile:** shoots a crate, and nobody knows what is inside. Hold to shake it, and you hear which of six it is.
  - Spark, **Cold Breath:** draws a line of ice Blocks in the air that last 8 seconds. A bridge, a wall, or a floor under somebody's feet.
  - Flock, **Shovel Men:** two little men who clear the way in front of you and throw what they shovel.
- **Friends will say:** "He's asleep on the bridge. Whose turn is it?"

### Once Around · stage 6, early · optional · 5,000 health · step 7 · cost: middle

**Job:** the first boss of the Hurry, right after the Turning Point, and the one that **gives riding in the air**.

- **What you see:** a carousel that waited too long for somebody to get on. It has torn itself out of the ground and gallops through the bright streets on its own wooden animals, organ blaring, roof spinning like a saw.
- **Its one idea: on foot you are too slow, so you fight from the saddle.** The street runs past under all of you. Whoever stands on it is carried towards the carousel's roof. But its animals break loose, and each can be caught and ridden.

| Attack | Warning | Answer |
|---|---|---|
| **Roof:** it catches up, saw first | The organ climbs a scale | Be faster: change to a fresh animal. Each runs well for 15 seconds, then it gets tired |
| **Brass Rings:** rings fly past at head height | A row of small bells | Jump through one, and your animal is fresh again. The rim hurts |
| **All Aboard:** it folds its poles down like a rake, through every Block | The lights on its roof go out one by one | Be in the air, or between two poles |

- **The animals differ:** the hare jumps, the pig breaks walls, the swan glides, the snail is slow and cannot be hurt. (Everybody wants the snail once.)
- **Building:** a Block you put down races backwards with the street, **straight into the carousel.** So you throw walls behind you. **Digging:** a hole makes it stumble, and it shows its organ.
- **Thread:** from saddle to saddle. Tap a friend who has fallen off, and they land behind you, and one steers while the other hits.
- **How it is woken:** put 5 tight springs (Humming Tops) into its ticket box and ride once around.
- **A first win opens:** the **Carousel Swan**, the first animal that carries you through the air: it runs, takes off, and glides up to 40 Blocks. Not up, only far. In numbers: it runs 12 a second; press jump, and it hops 3 Blocks up and glides 14 a second, sinking 1 a second. So after 40 Blocks (2.9 s) it is back at the height where it began. Then it folds its wings, and you fall as ever. It can take off again after 1 s on the ground. And *Season Ticket*, an Accessory: you get on and off any ride without losing speed.
- **Weapons:**
  - Steel, **Wild Horse:** a pole with a small horse on it. The longer you turn on the spot, the wider the horse gallops.
  - Shot, **Ring Toss:** throws brass rings that lie round a Mob. Every later ring slides down the same Mob and rings all the others.
  - Spark, **Barrel Organ:** hold, and it plays notes. It plays faster the faster you are moving.
  - Flock, **Wooden Herd:** three small animals run past from behind you, every few seconds, over everything in the way.
- **Friends will say:** "I'm on the snail! Leave me!"

**Online:** the room stands still and the street is moved, as in Going Down turned on its side. Build that one first, and this one costs half.

### The three Works

**The sea has gone down, and the drowned Works of the city start their morning shift, some hundred years late.** Three great machines, each in its own hall, each main, **in any order.** Each keeps one part of what the city needs: *a pattern, a stamp, a line.*

- **Together they open the next metal.** Each gives machine steel. Forge 7 (clock silver) asks for 10 of it, 10 thunder tin and **one part of each of the three.** Which of them you fight first is yours to choose.
- Beat the first, and the whistles of the other two sound across the World. Beat all three, and the **Works whistle** blows once every Bright from then on: the great sleeping buds in the Wild Glasshouse hear it.
- **They are not the old bosses in metal.** Each is a machine that does honest work, and you happen to stand in it.
- **How they are woken:** each hall has a time clock at the door. **Stamp your card.** No thing needed, and it is free again after a loss.

### Follow the Pattern · stage 6 · main · 7,600 health · step 7 · cost: middle

- **What you see:** an embroidery machine as wide as the hall. Eight needles, each taller than you, hang in a row. Above them a great punched card creeps through a brass reader. It stitches a very long flower, and you are in its way.
- **Its one idea: its attacks stand on the card, and you can dig holes in the card.** The card has eight lanes, one for each needle, and moves down one row at every beat. Where the row has a hole, that needle comes down. So everybody can read the next ten beats. And everybody can change them.

| Attack | Warning | Answer |
|---|---|---|
| **Stitch:** the needles come down where the row has holes | The card itself, ten beats ahead; then the lane glows | Stand in a lane without a hole |
| **Running Stitch:** one needle runs sideways across the hall, through every Block, with the thread behind it | A long hum, and the thread goes taut | Jump over it. The thread stays as a line you can walk on |
| **Change of Card:** at two thirds and one third of its health, a new, denser card | A bell | Climb up and get to work |

- **Digging:** punch your own holes. **Building:** plug a hole with a Block, and that needle stays up. **Put a Firm Block in a lane and punch a hole above it: the needle comes down on it and bends.** A bent needle hangs in reach for 6 seconds. That is how you win.
- **Thread:** the only way up to the card. Its unused bobbins are hooks.
- **With friends:** one reads aloud, one punches, two hit. Alone, a bent needle stays bent for longer.
- **Works part:** a pattern card. **A first win opens:** the **punched card** for machines, a timer with eight lanes which you punch yourself. The win gives each player 2; more at the Clock Bench, 2 for 1 pattern card and 1 thunder tin.
- **Weapons:**
  - Steel, **Zip:** one half of a giant zip fastener, straight and flat, with square brass teeth along one edge and a slider with a big tag for a hilt. Every stab leaves a strip of teeth on the Mob. Stab another, and the slider runs across, *zzzip*, and closes the two together.
  - Shot, **Pattern Gun:** paint a shape of up to eight dots; every shot leaves in that shape.
  - Spark, **Patchwork:** throw squares of cloth on a wall. Where two different ones touch, the seam burns.
  - Flock, **Thimble Knights:** three thimbles on legs who stand in front of you, side by side, and let nothing small through.
- **Friends will say:** "Lane four! No, my four!"

### Stop Press · stage 6 · main · 7,600 health · step 7 · cost: middle

- **What you see:** the printing house of the city's newspaper. The room is empty and rather low. Then you notice that the ceiling has a front page on it, in mirror writing, and that it is coming down.
- **Its one idea: the whole ceiling comes down, and it stops on the highest thing in the room.** What stands highest carries it, and you decide what that is.

| Attack | Warning | Answer |
|---|---|---|
| **Edition:** the ceiling, wall to wall, about every 15 seconds | Bells, 3 seconds, and a line on the wall shows how far | Be in a hole at least 2 deep, or beside a pillar that holds it |
| **Ink Roller:** a heavy roller runs along under the plate | It squeaks, and paints its track first | Jump. It presses Blocks flat, and it flows into holes as ink, slow and sticky |
| **Extra! Extra!:** sheets shoot out of the slot, each with a headline about you | A stack rises in the slot | Duck, or ride one |

- **Building:** a Block under the plate breaks when the plate rests on it for 3 seconds; Hard Blocks last three times. **Digging:** the floor is type: small lead letters, quick to dig. They fill in again after each Edition, so no hole is for ever.
- **How you win: tilt it.** Pile up only one side, and the plate comes down crooked. The roller runs down to the low end and jams there, and the works behind it lie open for 8 seconds. The steeper, the longer.
- **Thread:** hooks at both upper edges of the plate. A pull while it is tilted holds it there for 2 seconds more. **With friends,** one on each side.
- **The headlines** are made from what you really did: "LOCAL LANTERN FALLS OFF OWN LADDER".
- **Works part:** a stamp of type metal. **A first win opens:** the **hand press** for your Base: it prints any picture you took and any headline as a poster, and presses a Shaped Block out of 1 Block, a hundred at a time. The win gives each player one. Another: 4 type metal and 10 thunder tin, at the Clock Bench. **Printing costs** 1 paper wing for a poster; a Shaped Block costs its Block and no more.
- **Weapons:**
  - Steel, **Full Stop:** a black ball on a long handle. At the end of three blows comes the Full Stop: everything small in reach simply stops for a second.
  - Shot, **Page One:** folds newspapers and throws them. They unfold in the air and wrap themselves round a head.
  - Spark, **Capital Letters:** type a letter, and it falls from above, as large as a door. Each letter falls differently: O rolls, I stabs, T lands and stays.
  - Flock, **Folded Boy:** a small folded boy runs from Mob to Mob and shouts. Whoever has heard the news takes more from everybody.
- **Friends will say:** "Higher! No, only on MY side!"

### Wrong Number · stage 6 · main · 7,600 health · step 7 · cost: large

- **What you see:** the city's telephone exchange. A wall of brass mouths, each as big as a door, and in the middle a switchboard with twelve arms and a headset, that connects everybody with the wrong people, politely, without a pause.
- **Its one idea: the room has eight mouths, and cords join them in pairs. Whatever goes in at one comes out at the other.** You, your arrows, your Blocks, its own arms. It changes the cords all the time. **And so can you.**

| Attack | Warning | Answer |
|---|---|---|
| **Putting You Through:** an arm reaches into a mouth and comes out of its twin | Both mouths ring, and the cord between them shakes | Look along the cord: where does it end? |
| **Hold the Line:** it hums, and a loud tone runs through all open mouths and fills the room | The hum rises, 2 s | Stand in front of a mouth that has no cord. This one goes through Blocks |
| **Crossed Lines:** all cords change at once | All mouths click | Do not be halfway through one |

- **Thread: this is the fight that belongs to it.** Hold a cord's plug and carry it to another mouth. Join the mouth it is reaching into with the one behind its own back, and **it slaps itself.** Your own thread also works as a cord: hang it between two empty mouths and they are joined for as long as you hold.
- **Building:** a Block in a mouth shuts it, and shuts the twin too. **Digging:** behind the wall run the cords; whoever digs there can cut a pair for the rest of the round.
- **With friends:** two hold one line between them, the third walks through. Alone, a plug stays wherever you put it.
- **Works part:** a coil of talking wire. **A first win opens:** a **pair of telephones**: one must stand in a room of your Base, the other may stand anywhere in the same World. Step in at one end, and you are at the other. One pair for each player. Not into a boss place, and not while you are being hit. The win gives the pair, and there is no recipe: it is never lost. Whoever takes one end down has it back in the bag.
- **Weapons:**
  - Steel, **Long Distance:** a short blade with a door on it. The blow comes out at the place where you last hung up, however far.
  - Shot, **Party Line:** the first four shots make a chain of small mouths; every later shot flies through all of them.
  - Spark, **Hold Music:** put a tune on a Mob. As long as it plays, the Mob waits, and all harm it was dealt comes at the end, at once. Not on bosses: there it only delays.
  - Flock, **Switchboard Operator:** sits on your shoulder and sends every other blow of your friends to whoever you point at.
- **Friends will say:** "I went in there. Why am I behind you?"

**Online:** the Host owns the cords. Whoever walks into a mouth is moved by their own PC, after the Host has said where it leads, so a step through costs one round trip; the ringing hides it. Try this before anything else in this boss.

### Late Bloomer · stage 7 · main · 11,000 health · step 7 · cost: large

**Three jobs:** the boss of the Wild Glasshouse, the end of fast spreading, and the key to the Star Machine.

- **What you see:** a bud as large as a house, green and shut, asleep between broken panes since the hour stopped. When it opens, it is beautiful, and it wants to be **everywhere**.
- **Its one idea: it grows towards the brightest light, and you carry the light.** Its shoots are not thrown at you. They grow, Block by Block, through floors and walls, always to the brightest lamp in the hall. What they have grown through stays as wood.

| Attack | Warning | Answer |
|---|---|---|
| **Shoot:** a shoot grows to the brightest light, through every Block, and swells there into thorns | The tip leans over and rustles | Lead it away: put a lamp where you want it to go, and leave |
| **Pollen:** gold-grey dust falls and makes you sleepy: slow for 4 seconds | The bud shakes itself, 1 s | Under a roof. Or in the smoke of a lamp that has gone out |
| **Roots:** three roots under the floor drink. While one drinks, the bloom heals slowly | The floor swells and gurgles | Dig down and cut it. It grows again after 30 seconds |

- **How you win:** a flower opens only at the end of a shoot that has reached a light. So give it one, high up and far from where you are, climb the wood it has grown there, and hit the open flower. **By the end the empty hall is a tree, and each group has grown a different one.**
- **Building:** a lamp is your steering wheel. Lamps come back to the bag. **Thread:** hang from its shoots; a pull on a tip bends its way by 3 Blocks.
- **With friends:** each carries a lamp, and the one who is brightest is It. Put yours away, and it turns to somebody else. ("My lamp's off. Good luck.")
- **How it is woken:** once all three Works are beaten, a bud stands in the Glasshouse, and a new one every day. Hang three lit lamps around it.
- **A first win opens:**
  - **Fast spreading ends.** Its pollen carried the Hush, the Crumble and the Hurry through the World. From now on they creep half as fast, for good.
  - The **ring key**, which had grown into its heart: it opens the Toad Court, and Long Patience in it.
  - **The Locked Library's night shift:** the deep shelves open, with [four new Mobs](mob-numbers.md#step-7-high-wind-and-the-library-at-night) and the things of stage 7.
  - *Green Thumb*, an Accessory: vines and roots grow a step where you hang still. In numbers: hang on a thread for 1 s, slower than 1 Block a second, and a step 3 wide grows under your feet. It holds you alone and stays 10 s, or until you have left it for 2 s. One at a time; the next needs 3 s. Not where no Block may be placed.
- **Weapons:**
  - Steel, **Pruning Hour:** shears as long as you are. What you cut falls off and lies there as a weapon for once: a Mob's own claw, wheel, or umbrella.
  - Shot, **Seed Catalogue:** every shot plants a seed in what it hits. It grows for 5 seconds. Hit it again early for a little, or wait for a lot.
  - Spark, **Follow the Light:** throw your Light, and a shoot grows after it through everything, along the way you drew.
  - Flock, **Window Box:** a box of flowers that turns to whoever you point at. Water it, and it gets one more flower, up to five.
- **Friends will say:** "Who left their lamp on?"

### All About Me · stage 8 · main · 15,500 health · step 8 · cost: middle

**Job:** the boss of the Star Machine.

- **What you see:** the middle of the great brass globe. A small, very bright, very vain clockwork sun, with a face like an old medal. Seven moons go round it on their rings. It is sure that this is about it.
- **Its one idea: it burns everything it can see, and only the shadow of a moon is safe.** The moons move, so the shadows move, and you move with them. Its light is a danger, so it is orange, with a hard edge to every shadow.

| Attack | Warning | Answer |
|---|---|---|
| **Shine:** always there. In its light you lose a tenth of your health every second | You see the light's edge all the time | Walk in a shadow; change over where two shadows touch |
| **Look at Me:** it swells, and the light gets through everything but a moon | It draws breath, 2 s | A moon's shadow. This stops hiding |
| **Temper:** it throws a moon out of its ring, right across | The ring rattles | Leave that shadow in time. The moon comes back |

- **How you win:** the moons are hooks. **Pull one, and it runs faster or slower on its ring.** Get three to stand in one line, and there is an eclipse: the sun goes dark for 8 seconds, feels ignored, and can be hit from everywhere.
- **Building:** a Block gives shade for 3 seconds, then it melts. Enough for the step from one shadow to the next. **Digging:** the rings are star brass. Dig a gap in one, and its moon stops there. That is a trick for good diggers.
- **With friends:** each takes one moon. Alone, a moon you have stopped stays for 5 seconds.
- **How it is woken:** the seventh moon is missing. Put a Brass Moon back (the Mobs of the Star Machine drop them, and they never run out). No key is needed.
- **A first win opens:** the star brass can be dug and built with; [The Inspection](#the-inspection) may come to a World; and the porter at the Locked Library puts his lamp out.
- *Limelight*, an Accessory: whoever stands in your shadow or behind you takes a fifth less.
- **Weapons:**
  - Steel, **Second Fiddle:** a moon on a short chain that goes round you all the time. Hit it at the right moment, and it takes the long way round.
  - Shot, **Seven Sisters:** seven small moons, one shot each. They come back to you in a wide curve, through everything.
  - Spark, **Bright Idea:** a small sun that stays where you put it and burns whatever it can see. Not you, and not behind walls: so build it a window.
  - Flock, **Hangers-On:** small moons go round **whoever you point at**, friend or Mob. A friend they shield, a Mob they hit.
- **Friends will say:** "Don't look at it. It likes that."

### The One That Got Away · any stage from 6 · optional · 22,000 health · step 7 · cost: middle

**Job:** the sea boss that is worth beating early. It is made for stage 8, hits like stage 8, and can be hooked right after the Turning Point.

- **What you see:** nothing, for a long time. Then your float goes under, the line hums, and the sea **stands up.** Everybody in the city knows somebody who nearly caught it. It wears every hook and every line that ever broke.
- **Its one idea: the whole fight hangs on one line.** You are hooked to it and it to you. It pulls you through the water, out of it, over the roofs of the drowned street and down again. You do not chase it. **You hold on.**

| Attack | Warning | Answer |
|---|---|---|
| **Run:** it drags you through wrecks and masts | A clear way ahead shows between them | Steer left and right on the thread, as on any swing |
| **Leap:** it goes up out of the water and falls on its back | Bubbles, and the line goes steep | Let go at the top, land beside it, hook on again |
| **Dive:** straight down. Below there is no air for long | The line goes straight down | Let go in time. Then you have 10 seconds to catch the line again |
| **Sweep of the tail:** a wall of water over the shore, through every Block | The water draws back, 1.5 s | Be in the air. Nobody wins this from a hut on the beach |

- **A taut line counts double.** While you pull against it, every blow of yours and your friends hurts twice as much. While the line is slack it rests, and heals.
- **If the line is lost for 10 seconds, it gets away,** with all its health. The bait does not come back, but it is easy to get. Next time it wears **your** lost line, and one more hook. By the tenth time it looks like a wreck itself.
- **Building:** posts on the shore. Let the line run round one, and it brakes. Two or three in a row, and you have a plan. **Digging:** a channel leads it into shallow water, where it cannot dive.
- **With friends:** all on one line, one behind the other. If the first lets go, the second has it.
- **How it is woken:** fish at the Wave's Foot with a **Loose Minute**: a tiny bright thing that swims in the Cisterns' black water in the Dim, and is caught with the thread or a bucket. There are always more.
- **A first win opens:** nothing on the way to the ending. But its things are as good as those of the last stage: *Good Leap*, an Accessory that lets you glide 60 Blocks after leaping out of water, and up a little (leave the water at 8 a second or more and hold jump: 5 Blocks up, then 16 a second, sinking 1 a second; after 60 Blocks, or when you let go, you fall as ever); and a tall tale for every Resident.
- **Weapons:**
  - Steel, **Tail End:** a tail fin as a blade. Each blow pushes a wave ahead of it; three waves in a row stand up as one.
  - Shot, **Old Hooks:** shoots hooks on lines. When five are in, pull, and all come out together.
  - Spark, **Fish Story:** a fish of light. **Every time you tell it (throw it again without hitting anything else in between) it is bigger.** Up to house size.
  - Flock, **School's Out:** thirty tiny fish that swim through the air behind you, and become one large one for a second whenever you leap.
- **Friends will say:** "It was THIS big."

### Shall We? · stage 8 · optional · 15,000 health · step 8 · cost: middle

**Two jobs:** the late boss of the Hurry, and the prestige fight.

- **What you see:** a music box as wide as a square, in a ballroom of mirrors. On it stands a porcelain dancer, twice as tall as you, with one crack across her cheek and a skirt of a hundred small mirrors. She curtsies. She has been waiting for this waltz for a very long time.
- **Its one idea: she shows you every dance once, and then you dance it.** First the whole pattern runs through the hall in white: thin lines, no harm, one two three. Then the same again in earnest. So it is not about being fast. It is about remembering.

| Dance | What fills the hall | What to remember |
|---|---|---|
| **Waltz** | Rings of mirror splinters, three beats each | The gap goes one step on with every beat |
| **Mirror** | She on the left, her picture on the right; one of them throws | Which one had the crack on the correct cheek |
| **Ladies' Choice** | She comes to you and turns you round | Give her the beat (jump on one, two, three), and she lets go with a bow |
| **Finale** | Two dances at once | You have seen both |

- **Hiding:** splinters go round corners from mirror to mirror, and the third beat goes through Blocks.
- **Building:** Blocks you put down in the white rehearsal stay for the real dance, so you can prepare your spot. **Digging:** a mirror broken out of the wall takes its splinters out of the dance. **Thread:** from chandelier to chandelier; hanging still on a beat counts as dancing.
- **With friends:** everybody sees the same dance but each has another colour of ribbon on the floor to follow; when two ribbons cross, they swing round each other on the thread.
- **How it is woken:** after Late Bloomer. In the Hurry stands the great music box. Take its crank with your thread and walk around it three times. No thing needed.
- **In the Dim** she is hard and fair. **In the Bright** it is **the Matinee: one touch, and you are out of the dance.** Same dances, shown once, half a beat quicker. Nothing else is stronger, so anybody can train for it in the Dim.
- **A first win opens:** her four weapons, the ballroom as a place to live, and *Two Left Feet*, an Accessory: your dash goes on the beat, and three on the beat make the fourth free.
- **The Matinee's prize** goes to those who danced to the end: **The Encore,** a Past Midnight weapon for any Class. Whatever weapon you used last, it does it again beside you, one beat later, in porcelain. One each, and a small bow that no other player can do.
- **Weapons:**
  - Steel, **Slipper:** a blade on a dancing shoe. On the beat each kick goes further than the last; off the beat you begin again.
  - Shot, **Fan:** nine splinters in a fan. Close it, and they all come back to the handle.
  - Spark, **Three-Four Time:** marks one, two, three on the ground. Whoever stands on the wrong one at the wrong time is sorry.
  - Flock, **Back Row:** four small dancers. They always hit together, in a row, and the row is as long as you have been unhurt.
- **Friends will say:** "One two three, one two three, WALL."

**Colour:** the rehearsal is white and thin, the real dance violet and thick, so nobody mistakes one for the other. Both have their own sound.

### House Rules · stage 8 · main · 16,500 health · step 8 · cost: middle

**Job:** the one before the ending. Beating it starts [The Quarters](#the-quarters).

- **What you see:** the front steps of the Locked Library at night. The night porter comes out, and keeps coming: he is as tall as the door, and the door is tall. On his arm hang enamel signs, in his other hand is a very large rubber stamp. He is perfectly polite.
- **Its one idea: he hangs up rules, and they hold for everybody, also for him.** Whoever breaks one is stamped, right where they are, through any wall.

| Sign | For you | For him |
|---|---|---|
| **NO JUMPING** | Stay on the ground, or hang on the thread (hanging is not jumping) | He cannot step over anything: a low wall holds him |
| **NO STANDING** | Keep moving | He must walk, and walks into whatever you built |
| **NO LIGHTS** | Put your lamp away, and do not use Light | He cannot see you |
| **KEEP LEFT** | The right half of the room is forbidden | For him too. Get him over there |
| **NO SHOUTING** | No weapon that is loud: no Shot, no Poppers | His stamp is silent, and weak |
| **ONE AT A TIME** | Only one may hit him. A small light shows whose turn it is | He too hits only that one |

- **Before a sign counts,** he hangs it up, clears his throat, and reads it out: 2 seconds. First one sign, then two at once, at the end three. No sign hangs longer than 12 seconds, and there is never a pair that cannot be kept; the list of pairs is part of the build.
- **Your answer: move the signs.** Pull one down with the thread, and the rule is off for 10 seconds. Or hang it **where he will break it**: he is stamped by his own stamp, and that hurts more than anything you own. **Stamped by you** he sits down for a while and reads his own rule book.
- **Building:** a sign needs a wall. Dig the wall away, and it has nowhere to hang. Build one, and you decide where.
- **With friends:** one draws him over the line, one hangs the sign. Alone he is slower to notice what you moved.
- **How it is woken:** ring at the Library's front door in the Dim, after All About Me and The Two Who Went Up. No thing needed.
- **A first win opens:** the **Night Desk**, the last bench (it makes the Quarter weapons, and what the Keeper gives), and **The Quarters.** He keeps his job. From now on he holds the door open for you.
- **He is a guard who does his duty,** like all of them. He never says why nobody may go up; only that it is after hours.
- **Weapons:**
  - Steel, **Rubber Stamp:** slow and huge. Whoever is stamped DENIED cannot do its next attack. (A boss does it a little later.)
  - Shot, **Fine Print:** very small, very many. Every tenth shot is the clause that matters.
  - Spark, **By Order:** hang a sign of your own: NO STANDING, NO JUMPING or KEEP OUT. Mobs that break it are hurt.
  - Flock, **Queue Here:** a rope between two brass posts. Mobs line up at it, one behind the other, and that is exactly how you want them.
- **Friends will say:** "You jumped." "I did NOT ju—"

### All Hands · hidden · only in the seed Midnight Sharp · 19,500 health · step 8 · cost: middle

**Job:** the last boss of the joined special seed ([living World](living-world.md), section 7).

- **What you see:** at one minute to midnight the first three wake together, and they fit: **Neverback is the rim, Old Hush hangs in the middle of it, and the sixty fish of The Little Minute are the hands.** It is one clock. It always was.
- **Its one idea: it is a clock, and it does what it shows.** You read the time off it. The fish form two hands; where the great hand points, Old Hush strikes; where the small one points, Neverback runs past next. And when the hands meet, all three strike at once.
- **Digging and building:** all you learned from the three. Loose ground lets the fish through, a wall on the rim turns Neverback over, a low ceiling stops the bell's fall.
- **Thread:** take a hand and hold it. For as long as you hold (at most 3 seconds alone, longer with each friend) the clock shows the wrong time and the three hit one another.
- **How it is woken:** in this seed only. Light the memory lamps of all three in one Dim, 5 lamp oil each. In the seed no other thing waits for it but its own last page.
- **It falls apart one by one,** in the order you choose, and each that is left gets one move of the ones that have gone.
- **A first win opens:** the seed's own ending line in the notebook, a wall clock that shows this fight in small, and *Overtime*, an Accessory: the first blow that would make you fall comes a full minute later, and if you win in that minute, it never comes. Once a day.
- **Weapon,** one for every Class, because it is a clock with four faces: **The Whole Clock.** You choose its form at the Night Desk, and may change it there: a great hand (Steel), a quiver of minutes (Shot), a striking bell (Spark), a small Old Hush who follows you, very proud (Flock).
- **Friends will say:** nothing for a moment. Then: "Oh no. It's *all* of them."

**Cost:** the bosses are there, but three at once on 8 GB must be measured. If it is too much, the fish become the two hands and nothing else, twelve instead of sixty.

## 3. The missing World Events

The rules for all of [our World Events](events-and-places.md) hold here too: 60 seconds' warning, no placed Block broken, nothing taken, no Resident hurt, ignoring one costs nothing, never two at once, never during a boss.

**Waves, Mobs, prices and prizes in numbers:** [Mobs in numbers](mob-numbers.md#3-new-ones-step-by-step).

**New for all Events, old and new:**

- **A bar at the top of the screen** with the Event's name and how far it is, in hours of a small clock face. For Events with waves, also the number of the wave.
- **How many come:** the number for one player is in the table; each friend who is near adds half of it. Health stays the same.
- **Those that come by themselves** come at most once in three days, all taken together. **Those you start** you may start whenever none is running.
- **A World setting, "Quiet World",** switches off everything that comes by itself. What such an Event would open can then be started with its thing.

### Drip Night

*Things fall from the sky, and an early boss ends it.* Stage 1 to 2 · step 5 · cost: small, once the Candle Works and The Big Drip are there

| | |
|---|---|
| **Starts** | After Old Hush, by itself, 1 day in 10. Or put a candle on the highest roof of a World |
| **Warning** | The sky goes the colour of honey, and it smells of candles. First single drops |
| **Its idea** | **It rains wax, and what falls stays lying.** Drops with a wick hop about (three sizes). Beaten or not, each leaves a soft heap, and the World slowly fills with a layer that you can shape, dig and stand on |
| **Goal** | 60 drops with a wick |
| **End** | The heaps run together: **The Big Drip.** It is as large as the wax you left lying. So clean up, or build it a nice deep mould while there is time |
| **Reward** | Much wax, candles in all colours, the boss's things |
| **Alone** | 60 drops, about 6 minutes. Roofs help: a wick that lands on one rolls off to where you want it |

### The Long Dim

*The wild night.* From stage 2 · step 5 · cost: small

| | |
|---|---|
| **Starts** | After Old Hush, 1 Dim in 9, when the moon dial shows the Blank. Or stop a pocket watch at a lit lamp (6 cogs, 1 lamp oil) |
| **Warning** | The World's clock stops with a loud *tock*. All water turns ink blue |
| **Its idea** | **The night does not end by itself. You move the hand.** Each Mob you beat pushes the clock on by a bit. If nobody does anything, it limps on, at a third of its speed, and dawn still comes |
| **What comes** | Every Mob of the place, three times as many, in a hurry, and they knock on doors (they never get in). Small animals are cross for one night, and peck |
| **Fishing** | **What bites climbs out.** Three that come no other way: the **Sunday Suit** (a soaked suit without anybody in it, very stiff), the **Bath Plug** (it pulls you down by its chain) and the **Wet Blanket** (it lies down on the brightest light and puts it out) |
| **End** | The hand reaches the Bright: 80 Mobs, or time. It strikes, and everything goes home, a bit ashamed |
| **Reward** | Two times the chance for rare things. From the fished ones: the **homesick worm**, a bait that brings the fish of the late Biomes to any water, and the *Night Badge* (you hurt more in the Dim) |
| **Alone** | Behind a good door you may sleep it out. Or fish from your own window |

### Toy March

*The raid that frees a Resident.* From stage 3 · step 5 · cost: middle

| | |
|---|---|
| **Starts** | After Old Hush, once anybody has 140 health, 1 day in 8 until the first win, then 1 in 20. Or beat a **tin drum** (8 tin soldiers' buttons, dropped by the single Flag Bearers who walk about on the surface) |
| **Warning** | A drum, very far away, that gets nearer |
| **Its idea** | **An army of 90 tin toy soldiers out of the shop windows marches to one drum.** They step, turn, stop and strike on its beat, all together. Beside the drum they are strong; where nobody hears it they walk into walls |
| **Four kinds** | Riflemen (in rows), Lancers (on wooden horses), Cooks (throw hot soup, slow and wide), Sappers (bring a ladder and climb over your wall; they never break it) |
| **What you do** | The drum cart goes in the middle. Reach the drum with the thread, or by a swing, and **beat it yourself: for ten seconds they march to your beat, wherever you walk.** Into a pit, for instance |
| **End** | At 90, or when somebody unties the small drummer from the cart. He has been trying to say all the time that he does not even like marches |
| **Reward** | **Tam moves in,** a Resident: he sells machine parts and joins two things for coins ([gear and growing](gear-and-growing.md#joining-in-several-steps)). Tin, toy furniture, a tin soldier who salutes your friends |
| **Alone** | 90. The four kinds never use all their moves at once. A trench in front of the house is worth ten friends |

### One Lamp Too Many

*The lamp trial below ground.* Any stage · step 5 · cost: small

| | |
|---|---|
| **Starts** | Once for each player: 100 lit lamps in the Block window round you, in the Under-streets or below. You can also ask for it: put a hundredth lamp down on purpose |
| **Warning** | All lamps bow to you. Then they go out, and one, the oldest, stays |
| **Its idea** | **Your lamps come back on one by one, in the order in which you put them down, and each throws its flame at you.** So you, and only you, know what comes next. If you put them up in a neat row, the attack is a neat row |
| **Goal** | Stay standing until the hundredth has burned, about 90 seconds. Each does little harm. Nobody loses a lamp |
| **End** | They all bow again |
| **Reward** | **The Lamps' Favour,** for good: a choice in your bag, on or off. While on, every lamp you put down **looks and shines** like [the right lamp](gear-and-growing.md#the-right-lamp-for-each-biome) of its Biome, in its own size, and counts as it for Luck. Its light reaches a quarter further. **It stays the lamp it is:** it keeps what it can do, gains nothing that the other lamp can do, and whoever takes it up gets back the lamp that was put down. So also a bit of Luck in Biomes lit with their own lamps: the +5 of the right lamp, not more |
| **Alone** | Always alone. Friends may watch and shout |

**In numbers** (Game Designer, 2026-12-24, first guesses):

| | |
|---|---|
| **A lamp's warning** | It lights up, swells and leans towards you: 0.8 s |
| **Its flame** | Flies straight at where you were at the end of the warning, 9 Blocks a second, half a Block wide. Gone after 30 Blocks or at the first Block or wall |
| **Harm** | A twentieth of your full health, whatever you wear. No effect, no push |
| **Time between two lamps** | 1.2 s for the first 20, 0.9 s for the next 60, 0.6 s for the last 20: 90 s together |
| **So** | Whoever stands still falls after 20 flames. Healing is allowed |
| **Friends** | Nothing touches them, and they cannot stop a flame |
| **If you fall, or go more than 60 Blocks away** | It ends, and all lamps burn as before. Ask again with a hundredth lamp in the next Dim |
| **Which 100** | Of more than 100 lamps the 100 put down last. Those of friends and of the World count too: for lamps nobody put down, the nearest first |

### Opening Night

*Our own defence of one place, in three plays.* Stages 2, 6 and 8 · steps 5, 7 and 8 · cost: large, the dearest Event

**Its idea: you are the stage hands. A small puppet has waited a hundred years for its first night, and the show must not stop.** In the middle stands a little theatre on wheels, on it a puppet who plays with all its heart. From both sides come **the Critics:** Mobs with opera glasses, rotten cabbages, rattles and very loud coughs. They do not want to hurt it. They want it to stop.

| | |
|---|---|
| **Starts** | Buy the theatre from **Cue**, the stage manager. Cue sits asleep in the prompter's box in the Sunk Ballroom and moves in when woken (a Resident). Put it on open ground, 60 wide, and ring the bell |
| **The puppet** | Has courage instead of health. A cabbage takes some, applause gives some. At nought the curtain falls, you keep half of your claps, and may begin again at once |
| **Claps** | Every Critic sent home claps in spite of itself. **Claps** are the money of this Event: during the show for props, afterwards at Cue's |
| **Props** | You set them up between the acts and in them. Each belongs to a Class, everybody may use all, your own Class's are a third cheaper: **Trapdoor** (Steel: opens under three, then shuts), **Spotlight** (Shot: follows a Critic and burns), **Smoke Pot** (Spark: slows a wide stretch), **Cardboard Hero** (Flock: stands in the way and falls over beautifully). At most 6 at once, 2 more for each friend |
| **Digging** | Not within the 60. **Building** too rests there, but the ground before it may be shaped as you like. **Thread:** pull a prop to another place; pull a Critic off the stage by its collar |

| Play | From | Acts | The star of the evening | You get |
|---|---|---|---|---|
| **A Comedy** | Old Hush beaten | 3 | **Quick Study** | Cue's first shelf: props to take home as helpers that stay in one place |
| **A Tragedy** | the Turning Point | 5 | **The Heavy** | The second shelf; props of a second size |
| **The Grand Opera** | All About Me beaten | 7 | first both, then **The Diva** | The third shelf, four weapons' worth of stage things, a box seat for your Base |

**Alone:** half as many Critics in each act, and the puppet ducks behind the scenery when both sides are attacked at once, for 5 seconds, once in an act.

### All Aboard

*The sea raid.* From stage 6 · step 6 · cost: middle

| | |
|---|---|
| **Starts** | After the Turning Point, 1 day in 10. Or hang a **striped flag** on a pole at the Wave's Foot (4 felt, 1 snipper iron, both from Mobs) |
| **Warning** | Shanties, somewhat out of tune. Sails of bath towels on the horizon |
| **Its idea** | **The ships are houses, and whoever wins one keeps it.** The spray rises along the streets, and on it sail wardrobes, bathtubs and garden sheds with crews of **Deck Hands** (deck chairs that got up), **Boarders** (with umbrellas, they float over your wall) and **Gunners** (they fire crockery) |
| **What you do** | Do not wait on your wall. Swing across, clear the crew of a ship, and take the wheel. A ship you have taken runs aground where you steer it, and **stays in the World as a little house of real Blocks, with what is in it** |
| **Goal** | 100 of the crew, or all five ships |
| **End** | The flagship: **The Broadside** |
| **Reward** | The ships. **Mizzen** moves in, a captain who has never seen the sea from the outside (a Resident; sells ship's things). Sea furniture, a cannon for crockery |
| **Alone** | Three ships, one after another. The next one waits politely until the last is decided |

The ships never land on a placed Block. If there is no free ground, they turn into a kit in your bag.

### Visiting Day

*The day of many Mobs, and the thing for the best weapons.* From stage 7 · step 7 · cost: small, because it uses Mobs that are there

| | |
|---|---|
| **Starts** | After the first of the three Works, 1 day in 12, at the first hour of the Bright. Or send **an invitation** (5 kinds of Mob material, 1 paper wing) |
| **Warning** | Somebody has put chairs out. The sky goes the brown of old photographs, although it is noon |
| **Its idea** | **Mobs of different Biomes come visiting, in pairs that have never met, and they get on terribly well.** Two always help each other: a Downpipe holds the Moth Lamp up; an Oiler greases the way for a Trundler; a Kite Warden lends its string to a Button Thief. Twelve such pairs |
| **What you do** | Take the pair apart. The thread is best: pull one, and both stand there and look for each other |
| **Goal** | 120 visitors until the Dim. With the last pair comes **the Green Mother** |
| **Reward** | **Half an hour:** a half of a clock face, 1 in 20 from a pair beaten within 3 seconds of each other. **Two of them make an hour, and an hour is in every one of the best weapons of the game** |
| **Alone** | Pairs come one after the other, never more than two pairs at once |

### The Fair Has Come

*The first of the two great nights.* From stage 7 · step 8 · cost: middle

| | |
|---|---|
| **Starts** | After Late Bloomer. Nail up a **poster** (hand press, 10 half tickets; these fall from the Mobs of the Dim). Only at the beginning of a Dim |
| **Its idea** | **The fair does not pay for beating. It pays for how.** 15 waves in 9 minutes, and the next begins as soon as the last has enough points. The same blow again and again is worth less and less; a new trick pays well: dropped from high up, by its own weapon, by a trap, two at once, by a friend's thread, off a swing |
| **Who comes** | Tin Ducks (they come in rows and flip over), Coconuts (throw themselves), Mirror People (wide, tall, or upside down), and from wave 5 **Give and Take,** from wave 10 **Cartwheel**, at the end two of each |
| **End** | Dawn, or wave 15. After that it goes on with wave 15, for the score |
| **Reward** | Prizes by points, at a stall at the end: you choose. The big one on the top shelf needs wave 15 |
| **Score** | A board in your Base keeps the best nights, and who was there |
| **Alone** | The points needed are counted for one. Traps you have built all count as yours |

### Last Shopping Night

*The second, and the harder one.* From stage 7 · step 8 · cost: large

| | |
|---|---|
| **Starts** | After Late Bloomer. Hang a **SALE sign** on a door that leads nowhere (5 storm cloth, 1 type metal). At the beginning of a Dim |
| **Its idea** | **Behind the door is a department store with 20 floors, and every wave is a floor.** Kitchen, beds, garden, toys, hats, lamps… each floor's goods are what attacks, and each floor's shelves are what you defend yourself with |
| **Between two floors** | 10 seconds in the lift. **Each player takes one thing off the shelf** for this night: a pan (you stop one blow), a mattress (soft landing), a garden hose, a very good hat. So every night becomes another |
| **Who comes** | The goods themselves: Saucepans, Pillows, Rakes, Teddies, Shoes in pairs, Standing Lamps. Floor 7 **Between the Wings,** floor 13 **One Note Less,** floor 20 **What's Yours** |
| **End** | Dawn, or the roof. The store shuts its door, politely, and there is a brick wall again |
| **Reward** | By floors. What the three carry, furniture of every department, and the *Loyalty Card*: one shelf thing of your choice stays with you for good |
| **Score** | Floors, then time |
| **Alone** | One stairway instead of two on each floor. A placed Block here comes back to the bag after each floor |

### The Inspection

*The late raid that starts because a scout got away.* From stage 8 · step 8 · cost: middle

| | |
|---|---|
| **Starts** | After All About Me. Now and then a **Surveyor** walks across the surface: a pair of brass dividers on two thin legs with a notebook. It measures you, your friends and your roof. **If it gets away at the edge of the screen with its notes, they come** (in the next 2 minutes). Pull the notebook out of its hand, and they do not. Want them? Then let it measure |
| **Warning** | It blows a whistle, and every door in the neighbourhood gets a small yellow label |
| **Its idea** | **They measure everything, and where a tape lies, something happens.** Inspectors walk in twos with a tape between them. Whatever is between the two is hit on the next beat. Cut the tape, and both fall over |
| **Who comes** | Tape Men (in twos), Plumb Bobs (hang above you and drop), Folding Rules (long, thin, fast in one line), Stampers (with a small shield of forms) |
| **Goal** | 130 of them, or **Long Division** |
| **Reward** | Two building tools with a longer reach, the *Long Drill* and the *Long Trowel*: both reach 11 instead of 5. Long Division drops them, 1 in 5 each, certain at the 10th ([tools](gear-and-growing.md#pick-or-drill)). For every player at a won Inspection: the *Spirit Level*, 1 in 4, certain at the 8th, an Accessory: a platform stays under you for a second after you walked off it; and the *Paper Airship*, 1 in 20, certain at the 40th. And your Base gets a certificate, with a mark. It is never quite the best |
| **Alone** | Twos come one after the other, and the thread cuts a tape as you swing through it |

### The Quarters

*Four towers, one for each Class, before the ending.* Stage 8 · step 8 · cost: large

The Great Clock strikes four quarters before the hour. They have been missing since it stopped. When House Rules opens the way, **four chime towers** come out of the mist, one in each quarter of the World, at the height of the surface or above it, never within 100 Blocks of a Base.

- **Its idea: each quarter asks for one Class's way of fighting, and the ground there is made for it.** Anybody can win each of them with anything, but whoever does as the tower likes needs half as long.
- **The shell:** a tower's bell hangs in a glass case that nothing breaks. It counts 100: a Mob sent home counts 1, one sent home **in the tower's way** counts 2. The count stays when you fall or leave. At 100 the glass bursts. Then strike the bell, 3,000 health, and the quarter sounds across the World.
- Any order, and you may stop between them for days.

| Quarter | Class | What the place is like | The tower's way | Three Mobs of its own |
|---|---|---|---|---|
| **First Quarter** | Steel | Narrow ledges, everything comes close. Shots get tired after 10 Blocks | From arm's length | Pole Guards, Cannonball Dancers, Boxers on springs |
| **Half Past** | Shot | Wide and open, small islands in the air. What stands far away is marked | From more than 15 Blocks away | Clay Birds, Weather Hens, Glass Riders |
| **Third Quarter** | Spark | Dark, without lamps. Your Light fills twice as fast, and shines twice as far | With Light, or in the light of your lamp | Snuffers, Smoke Rings, Dim Bulbs |
| **On the Hour** | Flock | You get 3 more helper keys. The Mobs go for your helpers first | By helpers, traps, props and friends' pulls | Dog Catchers, Magnets, Brass Nannies |

- **Reward:** each tower gives about 15 **quarters** of its kind for every player. At the Night Desk they make one weapon each, and later the last tools and Armour (gear sheet).

| Quarter weapon | Class | In one line |
|---|---|---|
| **Quarterstaff** | Steel | A long staff that strikes twice at both ends; the fourth blow rings, and the ring runs on through the ground |
| **Half a Chance** | Shot | Each shot splits into two halves that fly to two targets. If both come back to one, it counts four times |
| **Third Wish** | Spark | Two small wishes, then a great one. What the great one is depends on the two before: nine in all |
| **Full House** | Flock | One key, four small helpers of four kinds: one hits, one shoots, one shines, one fetches |

- **When all four have sounded,** there is silence, everywhere, for ten seconds. Then the hand of the Great Clock moves for the first time, by one minute. **Now it can be held:** [The Keeper](bosses-and-their-weapons.md).
- **Alone:** 100 for one; each friend adds 25. No tower asks for two at once.
- **Afterwards** they can be called again by leaving a lamp on the clock's step for a night: more quarters, and The Keeper again.
- **Almost Midnight** stays, and can come from now on until The Keeper is beaten: the hand has moved, so the wave leans for the first time. It is optional. (Producer: not after The Keeper, because then the wave has come down as rain and he no longer drags the hand back.)

### Snowed Under

*The winter raid, small.* From stage 6 · with the season Warm Windows · step 8 · cost: small

Sledges without anybody come down every roof, in rows, with snow figures on them that wear **lost hats** (yours too, if you ever lost one). They want one thing: to be let in where it is warm, and there they melt all over the floor. 80 of them. Their idea: **they are fast downhill and helpless uphill,** so the shape of your street decides the fight. Knock off the hat, and it is only snow. At the end the last sledge brings **Old Year**, a very tired guest with much luggage, a Resident who lives with you as long as the season lasts, or for ever if the World's settings say so. What Old Year sells is for looks only, as with all seasons.

By the Game Designer, 2026-12-24. First guesses, not played.

| | |
|---|---|
| **Starts** | At the beginning of a Dim, while *Warm Windows* runs (by date, by the Host's switch, or won at floor 20 of Last Shopping Night: then at the Dim that ends that one day), in a World after the Turning Point. **The first such Dim of a season: surely.** After that 1 Dim in 4. Never together with a boss or another Event |
| **Or call it** | Hang a **COME IN sign** on your door (10 Ice Blocks, 2 felt), at the beginning of a Dim, only while *Warm Windows* runs. It is used up |
| **Warning** | Sledge bells, far away, and frost flowers grow on every window: 60 seconds before the first sledge |
| **Where** | Sledges come down roofs and slopes 30 to 60 Blocks from a player outdoors, from both sides. They break no Block and open no door; an open one they use |
| **Goal** | 80 figures, four on each sledge, 5 sledges at once at most (alone 2, each friend 1 more) |
| **End** | The 80th figure: the last sledge brings **Old Year**. Or the Bright: what is left melts, Old Year has not come, and the next Dim it may start again, 1 in 4 or by the sign |
| **Reward** | *Old Year* as a guest, once in a season. Every time: 10 Mobs' worth of coins and 5 wrapping paper for each player. Lost hats from the figures, 1 in 25 |
| **Alone** | Sledges from one side only |

## 4. Mini bosses

Their attacks, warnings and odds: [Mobs in numbers](mob-numbers.md#4-the-ten-mini-bosses-in-numbers).

**What a mini boss is:** one large Mob with a name and one idea, a third of its stage's boss health, no frame, no memory lamp. It comes with its Event or its place, again and again. If you leave, it goes. Everything has a warning, as with all Mobs.

**On the ground, away from Events:** one in each land and the Night Cart ([list](creatures-other-lands.md#kinds-by-land)), and the Shrine Guard.

**In the Events: eleven. New bodies on 2026-12-25.** Until then nearly all were things from a shop, a stage or a fairground: a wardrobe, a piano, a folding rule. Now each is a living creature. **What each one does in the fight, its health, its odds and its drops stay.** Names not searched, nothing drawn.

| Its job in Terraria | Ours, and where | Health | What you see, and its one idea | Shows its fight, and how it changes | Drops |
|---|---|---|---|---|---|
| The defence, first star | **Quick Study** · A Comedy | 350 | A thin lizard on long legs, in a skin three sizes too large. It pulls the folds tight, and is **whichever Critic you sent home last**, with that one's move. So choose whom you send home last | *Weak:* it treads on its own skin and falls. Hurt, it mixes two of them up. In the end it steps out of the skin, small, and bows | *Quick Change*: your Outfit's second set on one key |
| The defence, second star | **The Heavy** · A Tragedy | 2,200 | A grey animal like a hill, all chest, no neck, a beard of stiff bristles. **It holds one long note that pushes everything away, and it can hit only while it breathes in.** So count its breath | *Weak:* the chest, wide open while it breathes in. Hurt, it is hoarse, and the note gets shorter. In the end only a whisper comes, and that is beautiful | *Deep Breath*: you hold on under water and against wind |
| The defence, last star | **The Diva** · The Grand Opera | 6,100 | A white bird as tall as the stage. Six tail feathers, long as ropes, hold on to the beams, and on them she swings. She throws thorny roses, and once the whole chandelier. **Every feather you cut takes a direction from her** | *Weak:* where a feather grows. With none left she sings on the ground, much louder. In the end she takes one of the roses and gives it to the puppet | *Bouquet* (Shot): roses that stick in the ground and make a hedge |
| The sea raid's flagship | **The Broadside** · All Aboard | 2,500 | An old whale, scarred, with barnacles as big as buckets, and the raiders ride on it. It has not one blow hole but a row of twelve, from head to tail. **They are the cannons, and it plays a tune on them:** the rear ones fire low and slow, the front ones high and quick. Whoever knows the tune knows the salvo | *Weak:* the hole that has just fired. Hurt, some only drip, and the tune has gaps where you are safe. In the end it shakes off its riders and dives, much lighter | *Grand Entrance* (Steel): an anchor on a rope. You drop it |
| First great night, first | **Give and Take** · The Fair | 3,650 | A bull-necked beast with a bone plate for a forehead, and up its neck twelve pale rings. **It hits you as hard as you hit it:** so many rings light up as your last blow was strong, and that comes back. Many small ones are wiser than a big one | *Weak:* the neck, when all rings are dark. Hurt, rings stay dark for good. In the end it lays its forehead against yours, very gently | *Gold Star*: your fifth blow counts double if you take your time |
| First great night, second | **Cartwheel** · The Fair | 3,650 | A sea star 10 high has come up for the night and walks on its eight arms, one after the other, over and over. In the tip of each arm it carries a Mob, curled up. **Whoever is at the top gets out next.** Ride up yourself, and it carries you round behind itself | *Weak:* the middle, when it stands on two arms. Hurt, it walks on fewer arms and limps. In the end it lies down flat, and one arm crawls off to become another | *Front Seat* (Flock): a young one that two may ride and that turns over whatever is in its way |
| Second great night, first | **Between the Wings** · floor 7 | 3,650 | A bat as large as a barn door hangs from the ceiling, wrapped in itself. It opens its wings and breathes in. On their inside hang all the skins it has ever shed, and whoever was drawn in comes out **in one of them:** for 10 seconds you have a random jump, dash and speed | *Weak:* the breast, while the wings are open. Hurt, the wings tear and light falls through. In the end it wraps itself up again and sleeps | *Winter Coat*: Cold does nothing to you |
| Second great night, second | **One Note Less** · floor 13 | 3,650 | Something in a hole sings a tune that everybody knows. **It jumps out on the last note, and each time it leaves out one more.** Then you see it: a round, soft night bird without a neck, on two legs three times as long as itself | *Weak:* the moment it has to fold its legs again. Hurt, it sings out of tune. In the end it sings the tune whole, once, and stays in its hole | *Spring Heels* (Steel): boots that kick |
| Second great night, last | **What's Yours** · floor 20 | 6,200 | A black and white bird as tall as the hall, with a very straight look. She sticks one of her feathers into everything. **What has a feather belongs to her:** such a Block jumps at you, such a friend cannot hurt her. Pull them off each other, or stick one on her | *Weak:* the bare patch each feather leaves. Hurt, she has fewer and guards them. In the end she stands there plucked, and you may give her one back | *Everything Must Go* (Spark): sticks feathers on things; let go, and they all fly to one spot |
| The late raid | **Long Division** · The Inspection | 6,100 | A stick insect from the Black Above, as long as a street and no thicker than a lamp post, folded up like a bundle of twigs. **It unfolds to an angle, and you see the angle first:** then the whole length falls along that line. It can also fold up. With you in it | *Weak:* the joints, while it lies still. Hurt, it loses its last joint and is shorter by it. In the end only the head is left with two legs, and it runs | *Rule of Thumb* (Shot): draw a straight line; each shot flies along it, whatever is in the way |
| The day of many Mobs | **The Green Mother** · Visiting Day, with the last pair | 2,530 | A slow animal, heavy as a cow and made of moss and root; its whole back is a garden bed. **It never hits you. It plants:** it shakes itself, and what grows there snaps, reaches or rolls. Pull a plant out in its first 2 s, and it is yours to throw ([its attacks](mob-numbers.md#the-three-from-before)) | *Weak:* the bare soil, after it has sown. Hurt, the bed withers in patches. In the end it lies down, and by the next day a small round garden stands there | *Green Hat* (Outfit), 1 in 10; 10 living wood, 3 seeds |

**All eleven are living creatures.** With those of the lands and the bosses that makes 49 of 67.

**Cost:** The Heavy, Give and Take, The Broadside: small, one body with few moves. Quick Study, Between the Wings, One Note Less, the Green Mother: small to middle. Cartwheel and Long Division need many joints that move: middle. The Diva and What's Yours: middle, almost bosses.

**What stays from the shop and the stage** are the Events themselves: a theatre, a fair, a department store, measurers. They are a night's visit, and there it is right.

## 5. The order of everything

**The bosses:** [the line](bosses-and-their-weapons.md#1-the-line), new with the lands. **When each Event is built:** [the roadmap](roadmap.md#the-steps). Here is only what each Event waits for. "Stage" is how far the player is, "step" is when we build it.

| Stage | Event | Needs first | Opens | Step |
|---|---|---|---|---|
| any | One Lamp Too Many | 100 lamps | The Lamps' Favour | 5b |
| 2 | Drip Night | Old Hush | From step 6 liquid wax and moulds | 5b |
| 2 | The Long Dim | Old Hush | Fish of the late lands, early | 5b |
| 2 | Opening Night, A Comedy | Old Hush, Cue woken | Stage props to take home | 5b |
| 3 | Night of Lost Things | Old Hush | From step 4a Lost Property at its end | 2 |
| 3 | Toy March | Old Hush, 140 health | Tam | 5b |
| 6 | All Aboard, with The Broadside | The Turning Point | Mizzen, houses that sailed in | 6 |
| 6 | Opening Night, A Tragedy | The Turning Point | Larger props | 7a |
| 6 on, in winter | Snowed Under | The Turning Point | Old Year | 8b |
| 7 | Visiting Day | one of the three machines | Half an hour | 7b |
| 7 | The Fair Has Come; Last Shopping Night | Late Bloomer | Scores, prizes | 8b |
| 8 | The Inspection; The Grand Opera | All About Me | Building tools; Cue's last shelf | 8a, 8b |
| 8 | **The Quarters** | House Rules | The hand can be held | 8a |
| 8 | Almost Midnight | The Quarters | A banner, the best odds | 8a |

**I walked every lock on paper:** no main boss needs an optional one, and nothing that wakes a boss is used up on a loss. `python tools/recipe_check.py` checks the pieces and the metals.

## 6. For the others

### New places for the Level Designer

| Boss | Place | Inside, wide × high | Notes |
|---|---|---|---|
| The Big Drip | Open ground, or a Candle Works | 40 × 16 | The floor must be dug at least 8 deep |
| Hold Still | A street in the Hush | 36 × 18 | Wherever the Stopped Hour was broken |
| Going Down | A shaft in the Crumble | 24 × 18 | The walls run past |
| Special Delivery | None: he crosses the World on the surface | – | Loading ramp in the Frost Yard. The Host must walk him also where no player is |
| Once Around | A ring street in the Hurry | 50 × 16 | The street runs past |
| Follow the Pattern | Works hall, under the Lamp Streets | 32 × 20 | 8 lanes of 4 |
| Stop Press | Works hall, Deep Halls | 36 × 14 | Floor of type, 6 deep |
| Wrong Number | Works hall, Roofline | 36 × 22 | 8 mouths of 3 × 3 |
| Late Bloomer | Great hall of the Wild Glasshouse | 50 × 36 | 8 of soil below the floor |
| All About Me | The middle of the Star Machine | 44 × 44 | Three rings, seven moons. Door for the ring key |
| The One That Got Away | The Wave's Foot | 140 × 50, sea and shore | No frame. It never goes further |
| Shall We? | Ballroom in the Hurry | 44 × 24 | Made at the Turning Point; reserve it with the World |
| House Rules | The Library's front steps | 40 × 20 | Walls that can be dug, for the signs |
| All Hands | The Great Clock | 40 × 24 | Only in its seed |
| The Quarters | Four towers | 60 × 40 each | Reserved with the World, seen as mist before |

**Changes these make in other sheets.** Decided and made on 2026-12-24 ([decision 36](../decisions.md)):

1. [living-world.md](living-world.md), section 3: creeping is halved after **Late Bloomer**, no longer after Brass Contrary.
2. [events-and-places.md](events-and-places.md): **Almost Midnight** after The Quarters, no longer after The Two Who Went Up.
3. [bosses-and-their-weapons.md](bosses-and-their-weapons.md): **The Keeper** can be fought once The Quarters have sounded. The lift alone is no longer enough. Tall Goodnight's row says stage 6 without a lock; it needs the Turning Point.
4. [crafting-and-home.md](crafting-and-home.md): **Forge 7** also asks for 1 pattern card, 1 type metal and 1 talking wire. 
5. [roadmap.md](roadmap.md): steps 7 and 8 each in two halves.

### New materials for `tools/recipes.json`

A first win gives each player 25 of a boss's material, later ones 8, as before. **No thing here has only a source that ends.**

| Material | From | Used for (so far) | Step |
|---|---|---|---|
| Great wick | The Big Drip | its weapons; moulds from step 6 | 5 |
| Silver plate | Hold Still | its weapons | 5 |
| Lift cable | Going Down | its weapons. Crumb swaps it 1 for 1 with silver plate | 6 |
| Parcel string | Special Delivery | its weapons | 6 |
| Fairground gilt | Once Around | its weapons | 7 |
| Pattern card | Follow the Pattern | Forge 7, its weapons, punched card | 7 |
| Type metal | Stop Press | Forge 7, its weapons, hand press, SALE sign | 7 |
| Talking wire | Wrong Number | Forge 7, its weapons, pair of telephones | 7 |
| Late petal | Late Bloomer | its weapons | 7 |
| Ring key (a key, one for each player) | Late Bloomer | The Toad Court and its highest bowl | 7 |
| Old line | The One That Got Away | its weapons | 7 |
| Medal brass | All About Me | its weapons | 8 |
| Star brass | dug in the Star Machine after All About Me | building; gear | 8 |
| Mirror porcelain | Shall We? | its weapons | 8 |
| Black enamel | House Rules | its weapons, Night Desk | 8 |
| Quarters, four kinds: steel, shot, spark, flock | The Quarters | Quarter weapons, last gear | 8 |
| Tin button | Tin soldiers, Toy March | Tin drum, toy furniture | 5 |
| Clap (money) | Opening Night | Cue's shelves | 5 |
| Half ticket | Mobs of the Dim, after Late Bloomer | Poster | 8 |
| Half an hour | Visiting Day | Hour (2) | 7 |
| Hour | made from 2 half an hour | the best weapons | 8 |

**Things that wake or start something:** stopped watch for The Long Dim (6 cogs, 1 lamp oil), tin drum (8 tin buttons), striped flag (4 felt, 1 snipper iron), invitation (5 kinds of Mob material, 1 paper wing), poster (10 half tickets, at the hand press), SALE sign (5 storm cloth, 1 type metal), COME IN sign for Snowed Under (10 Ice Blocks, 2 felt), Loose Minute (caught in the Cisterns in the Dim), Brass Moon (dropped by Brass Moons), 5 tight springs for Once Around. **Benches:** Night Desk, hand press.

**New Residents named here:** Tam, Cue, Mizzen, Old Year. **New Mobs named here:** about 40. A third are goods or toys that share one body and differ in shape and one move.

**Weapons promised here:** 54 from bosses, 4 from The Quarters, 6 from mini bosses: **64.** With the 62 we have, 126.

## 7. What I doubt

1. **The amount.** 14 bosses, 12 Events, 10 mini bosses, about 40 Mobs and 64 weapons. Drawing them well is far more work than programming them. If something has to wait, wait with 8b first: nothing depends on it.
2. **Hold Still online.** On a slow connection its plates go on for a moment after you stopped. Try it with grey boxes before anybody draws a camera.
3. **Wrong Number** moves players between places by the Host's word. It may feel late. It is also the best use of the thread in the whole game, so I would try it first of the three.
4. **Late Bloomer's shoots change the World's Blocks all the time,** and every PC must see the same tree. I guess a limit of 400 grown Blocks.
5. **Special Delivery walks where no player is.** That may cost the Host too much. The simple way out: he only walks near a player, and otherwise only his place on the map moves.
6. **All About Me's shadows** must be the same for the eye and for the harm. Moons and Blocks as simple shapes, no soft edges.
7. **House Rules forbids whole Classes for up to 12 seconds.** Funny or annoying? A player with one weapon must always have a sign to move.
8. **All Hands on 8 GB:** not measured.
9. **The way to the ending is longer by six fights and The Quarters.** I like it for a World played for weeks. A World setting "Short Way" could let The Keeper wake after The Two, as before.
10. **Two of my bosses use a street that runs past** (Going Down, Once Around). They must not feel like one. If they do, Once Around becomes a real ring you ride through.

