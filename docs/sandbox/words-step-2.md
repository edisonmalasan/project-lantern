# The words of step 2

Written 2026-12-25 by the Writer (AI) for [step 2](step-2.md). It goes on from [the words of step 1](words-step-1.md) and keeps [its rules](words-step-1.md#how-to-use-it): code says the key, never the text; at most 60 characters with the longest thing in the brackets; no button is ever named. **On paper only: nobody has seen these lines on a screen.**

**Already written elsewhere:** the signposts ([step 1](words-step-1.md#the-signposts-at-the-borders-of-the-long-meadow-step-2)), Crumb's tips, the rumours and the line after each boss ([the people](people-and-firsts.md#6-what-to-do-next-crumbs-tips)), the bag and the Gear page ([later steps](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a)).

**Counted in the brackets:** 16 letters for a player, 22 for an `{item}`, 5 for a `{resident}` (Crumb, Peg), 4 figures for a number.

## 1. Items

### Blocks and back walls

| Key | Name | `.card` | Code |
|---|---|---|---|
| `block.meadow_soil` | Meadow soil | Soft to dig, but firm. Your thread holds on it. | MeadowSoil |
| `block.snow` | Snow | Loose. No thread holds on it. | Snow |
| `block.frozen_soil` | Frozen soil | Cold and firm. Your thread holds on it. | FrozenSoil |
| `block.ice` | Ice | Firm, but you slide on it and keep your speed. | Ice |
| `block.sand` | Sand | Loose. Dig under it, and it comes down. | Sand, PackedSand |
| `block.sandstone` | Raw sandstone | Firm. It holds up all that sand. | Sandstone |
| `block.cut_sandstone` | Cut sandstone | Somebody built with this, long ago. Now you can too. | CutSandstone |
| `block.clear_ice` | Clear ice | You can see through it. No pick opens it. | ClearIce, never in a bag |

| Key | Name | `.card` |
|---|---|---|
| `wall.stone` | Stone back wall | The cheapest way to close a room. |
| `wall.timber` | Timber back wall | Makes a room warm to look at. |
| `wall.brick` | Brick back wall | Neat, and it stays neat. |
| `wall.glass` | Glass back wall | A window. Daylight comes in, and you look out. |

**The hammer** gets another card now. The key stays: `item.hammer.card`, *Takes down back walls, and what you built.* When it shapes Blocks too (2D): *Shapes Blocks, and takes down back walls.*

### Materials of the Long Meadow

| Key | Name | `.card` |
|---|---|---|
| `item.jelly` | Jelly | What is left of a Gulp. It still wobbles. |
| `item.flower_seed` | Flower seed | From a flower bed that a Gulp ate. For later. |
| `item.honey` | Honey | From a beehive inside a Gulp. The bees are not amused. |
| `item.moss_wool` | Moss wool | Wool that grew on a hill. Hill Rams drop it. |
| `item.root_horn` | Root horn | A Hill Ram's horn. It wants to be a tree. |
| `item.acorn` | Acorn | It fell from the oak on a Hill Ram's back. |
| `item.patch_cloth` | Patch cloth | A piece of a Crowcoat's coat. The crows want it back. |
| `item.turnip_lantern` | Turnip lantern | A Crowcoat's head. It came off by itself. |
| `item.dandelion_down` | Dandelion down | From a Dandelion Owlet's face. Do not sneeze. |
| `item.velvet` | Velvet | A Chimney Mole's coat. Very soft, a little sooty. |

### Materials of the Whitewood and the Dunes

| Key | Name | `.card` |
|---|---|---|
| `item.fir_cone` | Fir cone | From a fir of the Whitewood. |
| `item.fur` | Fur | From Seven Coats, who had some to spare. |
| `item.white_hide` | White hide | From Nine Breaths. You would lose it in the snow. |
| `item.claw` | Claw | From Nine Breaths. It is as long as your hand. |
| `item.summer_gem` | Summer gem | A Summer Beetle gave it to you. It is still warm. |
| `item.frost_mint` | Frost mint | Grows in the Whitewood. It tastes like cold air. |
| `item.cactus` | Cactus | From the Dunes. Hold it by the other end. |
| `item.saltwort` | Saltwort | Grows in the Dunes. Everything near it is thirsty. |

### Things to wear

In step 2 there are no places for Accessories yet, and those that already work do so [from the bag](step-2.md#2-open-questions). Then `card.from_bag` stands below the card.

| Key | Name | `.card` |
|---|---|---|
| `item.lamplighter_brow` | Lamplighter brow plate | A lamplighter's badge, bent to fit your brow. |
| `item.lamplighter_coat` | Lamplighter coat | It smells of oil and early mornings. |
| `item.lamplighter_boots` | Lamplighter boots | They know every street in the city. |
| `item.felt_soles` | Felt Soles | Your steps make no sound. Who sleeps, stays asleep. |
| `item.second_knot` | Second Knot | Your thread holds on for half a second more. |
| `item.spare_fuse` | Spare Fuse | After a heal your light reaches twice as far for 5 s. |
| `item.bouncing_boots` | Bouncing Boots | Made by nobody. A Gulp just had them in it. |
| `item.hard_head` | Hard Head | Your dash pushes small Mobs away. |
| `item.turnip_grin` | Turnip Grin | Only for looks. It grins, so you need not. |
| `item.dirty_fingernails` | Dirty Fingernails | You dig soil and loose ground a quarter faster. |
| `item.round_eyes` | Round Eyes | You see Mobs in the dark from further away. |
| `item.one_more_coat` | One More Coat | Not hit for 20 seconds? The next hit takes half. |
| `item.hold_your_breath` | Hold Your Breath | Stand still, and Mobs beyond 6 Blocks do not see you. |
| `item.bucket_and_spade` | Bucket and Spade | Loose ground gives you twice as much. |
| `item.soft_landing` | Soft Landing | Fall far, and you land on jelly. Jump high from it. |
| `item.reel` | The Reel | Tap a hook with your thread, and you fly to it. |

| Key | Text | When |
|---|---|---|
| `card.from_bag` | Works from your bag. | An Accessory in step 2 |
| `card.set` | {set} {have} of {need} | On the card of each piece. `{set}` is `set.lamplighter`, 11 letters |
| `set.lamplighter` | Lamplighter | |
| `set.lamplighter.rule` | All three: near a lamp you placed, a heal costs 2 Light. | Under it |
| `card.armour` | Armour {number} | |
| `reel.got` | The Reel is yours, in every World. | Old Hush gave it, or his memory lamp did |
| `reel.got.do` | Tap a hook with your thread, and you fly to it. | Under it |

### To drink

| Key | Text | When |
|---|---|---|
| `item.rest_potion` | Rest potion | |
| `item.rest_potion.card` | Gives back 30% of your health, at once. | |
| `refuse.potion_wait` | Not yet. Your next potion works in {number} seconds. | Within 60 seconds |
| `refuse.potion_none` | You have no potion to heal with. | The healing key, and none in the bag |

At full health it is `refuse.health_full`, as with a heal.

### Weapons

The seven of the lands are [in section 5](#5-the-weapons-of-the-lands-and-what-is-only-on-paper). As in step 1, `.thread` is shown only when that part is built; (2) is a note for the programmers.

| Key | Name | `.card` | `.trick` | `.thread` |
|---|---|---|---|---|
| `item.pond_on_a_stick` | Pond on a Stick | A lump of pond. It hits like the last thing it hit. | Hit a stone, then a Mob. Try a bed. Try a tree. | On your thread: it hits all around you. |
| `item.stay_there` | Stay There | Spits jelly. Say its name to a Mob beside a wall. | It pushes small Mobs. Against a wall they stick. | On your thread: your speed makes the shot faster. |
| `item.ten_drops` | Ten Drops | Ten drops in one throw. Best against a crowd. | Each drop finds a Mob of its own. | On your thread: more drops gather round your hand. (2) |
| `item.little_uncle` | Little Uncle | Great-Uncle Gulp's nephew. He takes after him. | Hold to pour him into a hole. Its shape becomes his. | Tap your thread on him, and he flies to you. (2) |
| `item.bell_pull` | Bell Pull | A cord hangs down wherever you point. Pull it. | Big Spark: every lamp in view strikes. | Pull together with a friend: the lamps strike twice. |
| `item.sleepy_bells` | Sleepy Bells | Three bells sleep above you. They fall on Mobs. | They hang where there is a ceiling. In the open they sulk. | Swing into one, and all three drop at once. |
| `item.under_glass` | Under Glass | Puts a jar over a small Mob. | Hit the jar. It rings, and everybody near it is hurt. | Pull the jar along with your thread. (2) |
| `item.porch_light` | Porch Light | Sends moths. They mean well. | Hold to hang the lamp up. Moths gather. Hold again. | Thread on a friend: the moths look after them. |
| `item.button_mice` | Button Mice | Three mice. They bite, and they bring you things. | Every eighth bite finds something in the Mob's pockets. | Throw a thing to a friend, and a mouse carries it. (2) |

### Things you place

| Key | Name | `.card` |
|---|---|---|
| `item.boat` | Boat | Great-Uncle Gulp had it in him. Stand on it. |
| `item.apple_tree` | Apple tree | Your thread holds at its top. The apples are gone. |

### Great-Uncle Gulp and what he gives

| Key | Text | When |
|---|---|---|
| `uncle.name` | Great-Uncle Gulp | On the boss bar |
| `uncle.fed_one` | One eye opens. | He ate a first thing |
| `uncle.fed_two` | The other eye opens. He looks at you both ways. | A second one |
| `uncle.had_that` | He has had that already. | He spits it back |
| `uncle.not_food` | He would rather not. | He spits back what nobody should lose |
| `uncle.again` | Hit the pond to try again. | After a lost fight |
| `uncle.again_after_win` | He is full. Feed him again in the next Bright. | On the day he was beaten |
| `uncle.leaving` | He goes back to bed if nobody stays. | The last player leaves |
| `uncle.reset` | He went back to bed. The lawn is as it was. | |
| `uncle.lost.one` | Great-Uncle Gulp was 1 hit from bursting. | After a loss |
| `uncle.lost` | Great-Uncle Gulp was {number} hits from bursting. | 2 to 10 hits |
| `uncle.lost.quarter` | Great-Uncle Gulp was a quarter beaten. | More hits than that |
| `uncle.lost.half` | Great-Uncle Gulp was half beaten. | |
| `uncle.lost.most` | Great-Uncle Gulp was three quarters beaten. | |
| `uncle.gift` | Great-Uncle Gulp left something for you. | You alone |
| `uncle.gift_all` | You have all four. Have some more jelly. | Instead of the cards |
| `uncle.inside` | You are inside him. A friend can pull you out. | He swallowed you |

`hush.gift_choose` and `hush.gift_friend` serve here too.

## 2. The brow plate, which was the lamp cage

**Armour for the head is a brow plate now.** Heads are masks, and the piece is a plate that sits on the brow. The name says what it is and where it sits, the Artist's sheets already call it that, and I found it in none of the games I searched. **In short places** (the Gear page, a table): *Brow*.

| Key | Text | Where |
|---|---|---|
| `wear.brow` | Brow | The place on the Gear page |
| `wear.coat` | Coat | |
| `wear.boots` | Boots | |

**Two others, if the Producer wants one:** *Brow guard*, just as clear, but it sounds like a soldier. *Visor*, shorter, but a visor covers the eyes, and ours must stay clear.

**Changed here:** all sheets but those below.

**For the Item Programmer, all in one step,** because [the check](../../tools/recipe_check.py) and the rule tests compare them. I tried the three files marked * on a copy. **One number changes with it:** at White slag, *and 3 more* becomes *and 2 more*, because its two brow plates then share a name. With that, 0 problems; without it, 1.

| Where | What |
|---|---|
| `tools/recipes.json` * | 35 recipes: *lamp cage* and *cage* become *brow plate*. **Not** *Cage for a small animal* |
| `crafting-and-home.md` *, section 6 | The same names in the recipes and in the table of materials, 31 lines |
| `mobs.md` *, section 5 | The table of drops, 9 lines |
| `Item.cs` | The name "Lamplighter lamp cage" |
| `RecipeTests.cs` | "Lamplighter lamp cage", twice |

**What may stay as it is:** `ItemKind.LamplighterCage` and `WearKind.Cage`. No player reads them, and tests hold them. New names for them are the Lead Programmer's choice; their numbers never change.

**Not mine:** `screens-two.md` is changed on the UI/UX Designer's branch, and decision 37 is history.

**One thing to see to:** *Lamplighter brow plate* has 22 letters, exactly the limit. The later ones for one Class (*Two Halves brow plate, Steel*) are longer. Leave the Class out of the name; it stands on the card anyway.

## 3. Mobs, plants and things in the World

### Mobs

The name is read in a ping. **The line is for the notebook of step 4,** as in step 1; nothing shows it before.

| Key | Name | `.card` |
|---|---|---|
| `mob.gulp` | Gulp | It is what it ate. Look inside first, then hit. |
| `mob.lucky_gulp` | Lucky Gulp | It runs away and loses coins. So do I, on market day. |
| `mob.hill_ram` | Hill Ram | Walk round it. It is a hill until you come too near. |
| `mob.crowcoat` | Crowcoat | Five crows in one coat. Look at it, and it stops acting. |
| `mob.dandelion_owlet` | Dandelion Owlet | Hit it while it takes aim, and its face blows off. |
| `mob.chimney_mole` | Chimney Mole | It hears you dig. Watch for the smoke in the grass. |
| `mob.great_uncle_gulp` | Great-Uncle Gulp | He takes the shape of your hole. So dig a good one. |
| `mob.frost_gulp` | Frost Gulp | It lands and slides on. Step towards it, not back. |
| `mob.seven_coats` | Seven Coats | A very small general in seven coats. Jump over the lance. |
| `mob.still_coming` | Still Coming | The further it walks, the bigger its snowballs. Meet it. |
| `mob.nine_breaths` | Nine Breaths | It feels what is warm. Give it a lamp, and step away. |
| `mob.umbrella_bat` | Umbrella Bat | Icicles drip. This one does not. Do not stand under it. |
| `mob.summer_beetle` | Summer Beetle | Stand still with your light, and it gives you summer. |
| `mob.sand_gulp` | Sand Gulp | Hit it, and it runs apart. Run after the little flag. |
| `mob.kind_shade` | Kind Shade | It gives you shade when you are hurt. Do not stay long. |
| `mob.nobodys_tracks` | Nobody's Tracks | Footprints and nobody in them. They do not like planks. |
| `mob.pantomime_camel` | Pantomime Camel | Two actors in one camel. The back one kicks. |
| `mob.loose_end` | Loose End | It is coming undone. Pull at the end and help. |
| `mob.four_hump` | Four-Hump | It knows the way to water. Walk beside it, and be nice. |
| `mob.cave_gulp` | Cave Gulp | It hangs from the ceiling by its neck. Cut the neck. |
| `mob.nine_hundred_years` | Nine Hundred Years | It falls when somebody steps into its ring. Be quick. |
| `mob.stone_beard` | Stone Beard | He digs to you through the rock. He was digging anyway. |
| `mob.the_lodger` | The Lodger | It lives in a chest and is not at home to visitors. |
| `mob.scatter_stone` | Scatter Stone | A rock with forty eyes. Walk out before the ring closes. |
| `mob.geode_crab` | Geode Crab | Shut, it only rings. Offer it a thread, and it opens. |

"So do I" is somebody's own voice. If the notebook is to have none, take *It runs away and loses coins. Pick up both.*

### Things in the World

**When is such a name read?** Today a ping on them says only [Here](words-step-1.md#13-friends). They get names so that the notebook, a later ping and other languages have one. What is also an item keeps the item's name: lampcap, glowbud, flat stone, cactus, frost mint, saltwort, boat, apple tree and all furniture.

| Key | Name | Code (`ObjectKind`) |
|---|---|---|
| `object.tree` | Tree | Tree |
| `object.fir` | Fir | Fir |
| `object.palm` | Palm | Palm |
| `object.scrap_heap` | Scrap heap | ScrapHeap |
| `object.old_bed` | Old bed | OldBed |
| `object.pot` | Pot | Pot |
| `object.pipe_mouth` | Pipe mouth | PipeMouth |
| `object.unlit_lamp` | Unlit lamp | UnlitLamp |
| `object.signpost` | Signpost | Signpost |
| `object.empty_plot` | Empty plot | EmptyPlot |
| `object.memory_lamp` | Memory lamp | MemoryLamp |
| `object.crumb` | Crumb | Crumb |
| `object.peg` | Peg | Peg |

*Start* is never seen and has no name.

| Key | Text | When |
|---|---|---|
| `plot.note` | Back soon. | The note on the empty plot |
| `refuse.plot` | Somebody lived here. They want to come back. | You dig or build on it |
| `plot.back` | The cottage is back, and it has a free room. | After the first win over Great-Uncle Gulp |
| `refuse.clear_ice` | No pick opens this. Something warm might. | You dig at clear ice |
| `lamp.lit` | {name} lit an old lamp. | Somebody walked past an unlit lamp. For everybody |
| `help.signpost` | Read it | Near a signpost |
| `help.memory_lamp` | Touch it, and the Reel is yours | Near it, only if you lack the Reel |
| `help.reel` | Tap to fly there | First time a hook is in reach, once you have the Reel |
| `help.mint` | Take it. It grows again | First plant of these lands |
| `help.slide` | You slide here. Jump early | First ice |

### Places

As in step 1: two seconds when you come in, never in a fight.

| Key | Text |
|---|---|
| `place.long_meadow` | The Long Meadow |
| `place.whitewood` | The Whitewood |
| `place.singing_dunes` | The Singing Dunes |
| `place.sunk_city` | The Sunk City |
| `place.caverns` | The Caverns |

**The Bright and the Dim** need no words: you see them. Only this, once for each character:

| Key | Text | When |
|---|---|---|
| `clock.first_dim` | This is the Dim. Stay near a light. | The first one you see |
| `clock.first_bright` | The Bright is back. So are you. | The first after it |
| `clock.all_in_bed` | Everybody is in bed. The clock runs faster. | |
| `clock.not_all_in_bed` | {number} of {need} are in bed. | Somebody lies down, others do not |

## 4. Crumb, Peg and a room for them

The screens are [the UI/UX Designer's](screens-two.md). Where a sentence there differs from one here, this one wins. Crumb and Peg are *they*.

### Somebody is knocking

| Key | Text | When |
|---|---|---|
| `help.knock` | Somebody knocks. Dig towards it | The first knock. Seven words, no more |
| `help.wake_thread` | Hold your thread on them | You see a stopped figure |
| `help.wake` | Hold to give 1 Light | Your thread is on them |
| `resident.awake` | {name} woke {resident}. | For everybody |
| `resident.follows` | {resident} comes home with you. | |
| `resident.waits` | {resident} waits at the first lamp. | There is no free room |
| `resident.waits.do` | Build a room, and they move in. | Under it |
| `resident.moved_in` | {resident} has moved in. | For everybody |
| `resident.fell` | {resident} fell. They are back in the next Bright. | |

**What they say.** At most 12 words. The first one is said once, when they wake; after that one of the others by chance, never the same twice in a row.

| Key | Line |
|---|---|
| `crumb.wake` | *"Careful, it's hot. Well. It was hot."* |
| `crumb.hello_1` | *"Fresh today. I can't promise which today."* |
| `crumb.hello_2` | *"Show me your pockets. I like pockets."* |
| `crumb.hello_3` | *"The oven is on. The oven is always on."* |
| `crumb.hello_4` | *"You look hungry. Everybody looks hungry to me."* |
| `crumb.no_room` | *"It's a nice lamp. I'm not hinting."* |
| `peg.wake` | *"Mind the third step. There is no third step."* |
| `peg.hello_1` | *"If it squeaks, it's working. If it doesn't, call me."* |
| `peg.hello_2` | *"I measured twice. Then somebody moved the wall."* |
| `peg.hello_3` | *"Good door, that. I'd know. I was under it."* |
| `peg.hello_4` | *"Paint first, regret later. That's painting."* |
| `peg.no_room` | *"I build rooms. I haven't got one. Funny, that."* |

**On the shop's drawing** Crumb says "Mind the third step." That line is Peg's; `crumb.hello_1` fits there.

### What you can ask

| Key | Text | When |
|---|---|---|
| `ask.shop` | Shop | |
| `ask.what_for` | What is this for? | Crumb |
| `ask.what_now` | What now? | Crumb |
| `ask.bun` | I can carry the bun. | Crumb, until Peg has it |
| `ask.door` | Where does your door go? | Peg, until it hangs |

### The shop

| Key | Text | When |
|---|---|---|
| `shop.buy` | Buy | Tab and button |
| `shop.sell` | Sell | Tab |
| `shop.swap` | Swap | Tab and button |
| `shop.coins` | You have {number} coins | |
| `shop.coins.one` | You have 1 coin | |
| `shop.price` | {number} coins | |
| `shop.price.one` | 1 coin | |
| `shop.each` | {number} coins each, {price} for all | |
| `shop.sell_one` | Sell 1 | |
| `shop.sell_all` | Sell all {number} | |
| `shop.just_sold` | Just sold | Over what you can buy back |
| `shop.just_sold.card` | Same price, until you close the shop. | |
| `shop.today` | {number} of 5 are still here for you today | Rest potion |
| `shop.sold` | Sold: {item} | In the corner |
| `shop.bought` | Bought: {item} | In the corner |
| `swap.give` | You give 3 of | Left side |
| `swap.get` | You get 1 of | Right side |
| `swap.line` | 3 × {item} for 1 × {get} | "×", so that no word needs a plural |
| `swap.enough` | enough for {number} times | |
| `swap.enough.one` | enough for once | |
| `swap.unknown` | And {number} you do not know yet. | |
| `swap.unknown.one` | And one you do not know yet. | |

**Refusals**

| Key | Text | When |
|---|---|---|
| `refuse.coins` | {number} coins short | In place of the price's button |
| `refuse.coins.one` | 1 coin short | |
| `refuse.sold_out` | No more for you today. | Five Rest potions |
| `refuse.sold_out.do` | There are new ones in the next Bright. | Under it |
| `refuse.sell_ground` | Crumb has enough ground already. | Stone, soil, snow, sand |
| `refuse.sell_boss` | This is a piece of a boss. Keep it. | |
| `refuse.sell_quest` | Somebody is waiting for this. | A thing of a Quest: the bun |
| `refuse.sell_nothing` | You have nothing that Crumb would take. | Sell is empty |
| `refuse.swap_three` | It takes 3 of the same kind. | A pile of 1 or 2, or Swap is empty |
| `refuse.peg_buys_nothing` | Peg only sells. Crumb takes everything. | You offer Peg something |
| `refuse.shop_hit` | The shop closed, because somebody was hit. | You or the Resident |

A favourite is `refuse.favourite`, a full bag `refuse.bag_full`: the same words as everywhere.

### "What is this for?"

| Key | Text | When |
|---|---|---|
| `for.have` | You have {number} | |
| `for.bag` | In your bag: {number} | |
| `for.chest` | In a chest: {number} | One line for each chest |
| `for.make` | You make from it | Row 1 |
| `for.swap` | You can swap it for | Row 2 |
| `for.wanted` | Somebody wants it | Row 3 |
| `for.wakes` | It wakes | Row 4 |
| `for.from` | It comes from | Row 5 |
| `for.nothing` | nothing | A row without an answer |
| `for.nobody` | nobody | The same, row 3 |
| `for.more` | and {number} more | |
| `for.often` | {mob}, often | Row 5: always or 1 in 3 |
| `for.rare` | {mob}, with luck | Row 5: rarer |
| `for.crumb_pays` | Crumb: {number} coins each | Row 3 |
| `for.crumb_pays.one` | Crumb: 1 coin each | |
| `for.unknown` | And {number} things you do not know yet. | |
| `for.unknown.one` | And one thing you do not know yet. | |
| `for.choose` | Which thing? | You asked Crumb: now choose from your bag |
| `crumb.for_nothing` | *"No idea. But I'd buy it."* | All five rows are empty |

### What the door tells you

**"Left" is a side here and never "what remains".** So it says *6 to the left,* and elsewhere no line of this section uses "left" for the rest of something.

| Key | Text | When |
|---|---|---|
| `room.not_yet` | Not a room yet | Heading |
| `room.count` | {have} of 8 | |
| `room.free_coming` | A room! {resident} is coming. | Heading: all eight, somebody waits |
| `room.free` | A room, and it is free. | Heading: nobody waits |
| `room.free.do` | Listen for a knock. | Under it |
| `room.lives` | {resident} lives here | Heading |
| `room.since` | since Bright {number} | Under it |
| `room.one_each` | One Resident for each room. | Under it |
| `room.lives_open` | {resident} stays. But something is open. | Somebody lives here, and a wall is gone |

| Under the picture | Key | Text |
|---|---|---|
| The eight names | `room.door` · `room.light` · `room.table` · `room.chair` | Door · Light · Table · Chair |
| | `room.walls` · `room.back` · `room.size` · `room.safe` | Walls · Back · Size · Safe |
| What is so | `room.yes` · `room.missing` · `room.open` | yes · missing · open! |
| | `room.no` · `room.near` · `room.high` · `room.over` | no · too near · {number} high · over 400 |

| Key | Sentence | When, in this order |
|---|---|---|
| `room.gap` | Something is open: {way}. | A gap in the Blocks |
| `room.no_back` | A back wall is missing: {way}. | |
| `room.too_large` | More than 400 inside, or open somewhere far off. | Too large, no gap found |
| `room.too_small` | Too small: {number} inside. It needs 30. | |
| `room.too_low` | Too low. It needs 3 Blocks up to the ceiling. | |
| `room.no_light` | A light is missing. Any kind will do. | |
| `room.no_table` | A table is missing. Any kind will do. | |
| `room.no_chair` | A chair is missing. Any kind will do. | |
| `room.no_two` | Two things are missing: {thing}, {other}. | Two of the three; the names from above |
| `room.no_three` | Still missing: a light, a table and a chair. | All three |
| `room.sick` | Sick ground is only {number} Blocks away. It needs 12. | Not in step 2 |
| `room.boss` | This place belongs to a boss. Nobody moves in here. | |

**`{way}`** is one of these four, or two of them with a comma: *6 to the left, 3 up.*

| `way.left` | `way.right` | `way.up` | `way.down` |
|---|---|---|---|
| {number} to the left | {number} to the right | {number} up | {number} down |

### Back walls and paint

| Key | Text | When |
|---|---|---|
| `build.back_wall` | Back wall | Heading of the four |
| `build.back` | Back | On the build strip |
| `build.front` | Front | On the build strip |
| `build.more` | {number} more | How many you can still put up |
| `help.wall_back` | Work on the back | First time a Block with a back wall is in your hand |
| `refuse.wall_block` | A Block stands in front of it. | |
| `refuse.wall_there` | Take the old wall down first. | |
| `refuse.wall_beside` | It needs a Block or a back wall beside it. | |
| `refuse.wall_bag` | Your bag has no room for back walls. | One Block would become four |
| `refuse.wall_none` | You have nothing to make this wall from. | |
| `help.wall_natural` | This wall gives nothing back | The hammer, in front of a natural wall |
| `paint.title` | Paint | |
| `paint.brush` | Brush | |
| `paint.roller` | Roller | |
| `paint.scraper` | Scraper | |
| `paint.enough` | {colour}: enough for {number} Blocks | |
| `paint.none_of` | No {colour}. Peg sells it. | |
| `paint.none` | No paint. Peg sells it. | |
| `refuse.paint` | Paint does not hold here. | |
| `item.paint_pot` | Pot of paint | Its colour stands beside it |
| `item.paint_pot.card` | Enough for 30 Blocks or back walls. | |

The names of the colours are `colour.` and [their names](machines-and-building.md#the-27-colours). At a boss's place or the World's edge it is `refuse.protected`, *This has to stay.*

### The two first Quests

**Hand on the bun** (Crumb) and **Hang the door** (Peg). No list, no counter: they say it, and `{place}` is never needed.

| Key | Text | When |
|---|---|---|
| `quest.bun` | Hand on the bun | Its name |
| `quest.bun.ask` | *"I was handing somebody this bun. Would you?"* | Crumb gives it, once Peg is awake |
| `quest.bun.where` | *"It's for Peg. Quick, while it's hot."* | Asked again |
| `item.bun` | Bun | |
| `item.bun.card` | For Peg. It stays warm for 5 minutes. | |
| `item.bun_cold` | Cold bun | |
| `item.bun_cold.card` | Too late for Peg. Crumb has another. | |
| `quest.bun.cold` | *"That's a stone. Here. Run this time."* | You bring the cold one back, or ask |
| `quest.bun.cold_peg` | *"I've hung doors softer than that. Ask for a fresh one."* | You bring Peg a cold one |
| `help.bun` | Hand over the bun | Near Peg, with a warm one |
| `quest.bun.done` | *"For me? Still hot! Nobody ever got here hot before."* | Peg |
| `quest.bun.thanks` | *"It got there. All this time, and it got there."* | Crumb, afterwards |
| `quest.door` | Hang the door | Its name |
| `quest.door.ask` | *"I was hanging a door. It hung me. Shall we finish?"* | Peg, once they have a room |
| `quest.door.where` | *"I marked the frame. Any door will do. A good one."* | Asked again |
| `help.door_frame` | Hang the door here | Near the marked frame |
| `quest.door.done` | *"Open. Shut. Open. Oh, that's lovely. Do it again."* | |
| `quest.reward` | From {resident}: {item}, {number} | One line for each thing |
| `quest.reward_coins` | From {resident}: {number} coins | |

## 5. The weapons of the lands, and what is only on paper

*Still to come.*
