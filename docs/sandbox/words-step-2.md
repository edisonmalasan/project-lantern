# The words of step 2

Written 2026-12-25 by the Writer (AI) for [step 2](step-2.md). It goes on from [the words of step 1](words-step-1.md) and keeps [its rules](words-step-1.md#how-to-use-it): code says the key, never the text; at most 60 characters with the longest thing in the brackets; no button is ever named. **On paper only: nobody has seen these lines on a screen.**

**Already written elsewhere:** the signposts ([step 1](words-step-1.md#the-signposts-at-the-borders-of-the-long-meadow-step-2)), Crumb's tips, the rumours and the line after each boss ([the people](people-and-firsts.md#6-what-to-do-next-crumbs-tips)), the bag and the Gear page ([later steps](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a)).

**Counted in the brackets:** 16 letters for a player, 22 for an `{item}`, 5 for a `{resident}` (Crumb, Peg), 4 figures for a number.

## 1. Items

### Blocks and back walls

| Key | Name | `.card` | Code |
|---|---|---|---|
| `block.snow` | Snow | Loose. No thread holds on it. | Snow |
| `block.frozen_soil` | Frozen soil | Cold and firm. Your thread holds on it. | FrozenSoil |
| `block.ice` | Ice | Firm, but you slide on it and keep your speed. | Ice |
| `block.sand` | Sand | Loose. Dig under it, and it comes down. | Sand, PackedSand |
| `block.sandstone` | Raw sandstone | Firm. It holds up all that sand. | Sandstone |
| `block.cut_sandstone` | Cut sandstone | Somebody built with this, long ago. Now you can too. | CutSandstone |
| `block.clear_ice` | Clear ice | You can see through it. No pick opens it. | ClearIce, never in a bag |

`block.meadow_soil` stands with [the Blocks of step 1](words-step-1.md#1-blocks): you dig it on the first evening.

| Key | Name | `.card` |
|---|---|---|
| `wall.stone` | Stone back wall | The cheapest way to close a room. |
| `wall.timber` | Timber back wall | Makes a room warm to look at. |
| `wall.brick` | Brick back wall | Neat, and it stays neat. |
| `wall.glass` | Glass back wall | A window. Daylight comes in, and you look out. |

**The hammer** gets another card now. The key stays: `item.hammer.card`, *Takes down back walls, and what you built.* From the slice on in which it shapes Blocks (2D), and for good: *Shapes Blocks, and takes down back walls.* The names of the shapes: [below](#the-shapes-of-a-block).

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

A find works [only while it is worn](ticket-accessory-places.md), hidden or not. While it lies in the bag, `card.wear_it` stands below the card. `.more` is a second line, always shown under the first. For the twelve finds of ticket 3H.2 the lines were written anew on 2026-12-29: **the game puts its own number into `{number}`,** so a card stays true when a number changes.

| Key | Name | `.card` | `.more` |
|---|---|---|---|
| `item.lamplighter_brow` | Lamplighter brow plate | A lamplighter's badge, bent to fit your brow. | |
| `item.lamplighter_coat` | Lamplighter coat | It smells of oil and early mornings. | |
| `item.lamplighter_boots` | Lamplighter boots | They know every street in the city. | |
| `item.felt_soles` | Felt Soles | No sound when you walk or land. Who sleeps, stays asleep. | |
| `item.second_knot` | Second Knot | When an Umbrella Bat opens, you swing on for a moment. | Stuck in the ground, it is a hook. Hold your thread on it. |
| `item.spare_fuse` | Spare Fuse | After a heal your light reaches twice as far for {number} s. | |
| `item.bouncing_boots` | Bouncing Boots | Jump just before you land from high up: you jump higher. | One jump, one bounce. Holding on does nothing. |
| `item.hard_head` | Hard Head | Your dash pushes small Mobs away. | |
| `item.turnip_grin` | Turnip Grin | Only for looks. It grins, so you need not. | |
| `item.dirty_fingernails` | Dirty Fingernails | You dig soil and loose ground faster. | |
| `item.round_eyes` | Round Eyes | In the dark you see the outline of Mobs from further away. | Only you see it. Tell your friends. |
| `item.one_more_coat` | One More Coat | Go {number} seconds without a hit, and the next takes half. | After every hit it counts from the start. |
| `item.hold_your_breath` | Hold Your Breath | Stand still, and Mobs that are not near do not see you. | Nine Breaths does not feel you either. Moving ends it. |
| `item.bucket_and_spade` | Bucket and Spade | Loose ground that you dig gives twice as much. | What somebody put there gives no more than before. |
| `item.soft_landing` | Soft Landing | Fall far, and you land on jelly. Jump high from it. | |
| `item.reel` | Reel | Tap a hook with your thread, and you fly to it. | |

*Turnip Grin* and *Wooden Head* change nothing but the picture, so their cards say so. *Shopping List* and *Wooden Head* stand [in section 5](#things-to-wear-and-to-use).

| Key | Text | When |
|---|---|---|
| `card.wear_it` | Works only while you wear it. | An Accessory in the bag. It takes the place of `card.from_bag`, *Works from your bag*, which is no longer true |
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

The seven of the lands are [in section 5](#5-the-weapons-of-the-lands-and-what-is-only-on-paper). As in step 1, `.thread` is shown only when that part is built; (2) is a note for the programmers. **`.more` before a line** means: its key is `.more`, not `.thread`, and it is shown without any thread.

| Key | Name | `.card` | `.trick` | `.thread` |
|---|---|---|---|---|
| `item.pond_on_a_stick` | Pond on a Stick | A lump of pond. It hits like the last thing it hit. | Hit a stone, then a Mob. Try a bed. Try a tree. | On your thread: it hits all around you. |
| `item.stay_there` | Stay There | Spits jelly. Say its name to a Mob beside a wall. | It pushes small Mobs. Against a wall they stick. | On your thread: your speed makes the shot faster. |
| `item.ten_drops` | Ten Drops | Ten drops in one throw. Best against a crowd. | Each Mob gets one. Spare drops share: six on one at most. | On your thread: more drops gather round your hand. |
| `item.little_uncle` | Little Uncle | Great-Uncle Gulp's nephew. He takes after him. | Hold to pour him into a hole. Its shape becomes his. | Tap your thread on him, and he flies to you. (2) |
| `item.bell_pull` | Bell Pull | A cord hangs down wherever you point. Pull it. | Big Spark: up to eight lit lamps near you strike too. | `.more`: Both use Big Spark at once: lamps you share flash again. |
| `item.sleepy_bells` | Sleepy Bells | Three bells sleep above you. They fall on Mobs. | They hang where there is a ceiling. In the open they sulk. | Swing into one, and all three drop at once. |
| `item.under_glass` | Under Glass | Puts a jar over a small Mob. | Hit the jar. It rings, and enemies close to it are hurt. | Pull the jar along with your thread. |
| `item.porch_light` | Porch Light | Sends moths. They mean well. | Hold to hang the lamp up. Moths gather. Hold again. | Thread on a friend: the moths look after them. |
| `item.button_mice` | Button Mice | Three mice. They bite, and they bring you things. | Eight bites on one Mob find something in its pocket, once. | `.more`: Point at a friend and throw: a mouse carries it there. |

### Things you place

| Key | Name | `.card` |
|---|---|---|
| `item.boat` | Boat | Great-Uncle Gulp had it in him. Stand on it. |
| `item.apple_tree` | Apple tree | Your thread holds at its top. The apples are gone. |
| `item.turnip_lamp` | Turnip lamp | It was a head once. Now it has a bright idea. |
| `item.cone_lamp` | Cone lamp | Two fir cones on ice. The ice does not mind the flame. |
| `item.shade_lamp` | Shade lamp | A torn shade on one long bone. The light is as good as new. |

The three lamps shine as far as any lamp, and count as the light of a room. The turnip is drawn without a face, so its card does not speak of one.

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

**Decided by the Producer on 2026-12-25.** The UI/UX Designer's sheets have the same name.

**Changed everywhere it is read:** all sheets, `tools/recipes.json`, `Item.cs` and `RecipeTests.cs`. The Item Programmer did the last three, and the recipe check finds 0 problems.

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
| `mob.nine_breaths` | Nine Breaths | It feels warmth. Put a lamp between you, go 3 Blocks back. |
| `mob.umbrella_bat` | Umbrella Bat | Icicles drip. This one does not. Do not stand under it. |
| `mob.summer_beetle` | Summer Beetle | Stand still with your light, and it gives you summer. |
| `mob.sand_gulp` | Sand Gulp | Hit it, and it runs apart. Run after the little flag. |
| `mob.kind_shade` | Kind Shade | It gives you shade when you are hurt. Do not stay long. |
| `mob.nobodys_tracks` | Nobody's Tracks | Footprints and nobody in them. They do not like planks. |
| `mob.pantomime_camel` | Pantomime Camel | Two actors in one camel. The back one kicks. |
| `mob.loose_end` | Loose End | It is coming undone. Tap the tip that trails behind it. |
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
| `help.reel_stair` | Tap from hook to hook | First time you aim at the bottom hook of the White Stair with the Reel. Trial: [slice 5](ticket-first-two-hours.md) |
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
| `place.open_sky` | The Open Sky |

**The Bright and the Dim** need no words: you see them. Only this, once for each character:

| Key | Text | When |
|---|---|---|
| `clock.first_dim` | This is the Dim. Stay near a light. | The first one you see |
| `clock.first_bright` | The Bright is back. So are you. | The first after it |
| `clock.all_in_bed` | Everybody is in bed. The clock runs faster. | |
| `clock.not_all_in_bed` | {number} of {need} are in bed. | Somebody lies down, others do not |

## 4. Crumb, Peg and a room for them

The screens are [the UI/UX Designer's](screens-two.md). Where a sentence there differs from one here, this one wins; [the list](#the-screens-sentences-one-by-one) says which. Crumb and Peg are *they*.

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
| `ask.bun` | Carry the bun to Peg | Crumb, until Peg has it |
| `ask.door` | Where does your door go? | Peg, until it hangs |
| `help.talk` | Talk to {resident} | Help line: near a Resident who is awake, exactly while the list would open |
| `help.choose` | Choose | Help line, while the list is open |
| `help.close` | Close | The same. Not `menu.back`: it closes everything |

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
| `shop.just_sold.card` | Same price, until a minute after the shop closes. | A sale can be taken back, however the shop closed |
| `shop.today` | {number} of 5 are still here for you today | Rest potion |
| `shop.sold` | Sold: {item} | In the corner |
| `shop.bought` | Bought: {item} | In the corner |
| `swap.give` | You give 3 of | Left side |
| `swap.get` | You get 1 of | Right side |
| `swap.line` | 3 × {item} for 1 × {get} | "×", so that no word needs a plural |
| `swap.final` | A swap cannot be taken back. | Under both sides, always |
| `swap.enough` | enough for {number} times | |
| `swap.enough.one` | enough for once | |
| `swap.unknown` | And {number} you do not know yet. | |
| `swap.unknown.one` | And one you do not know yet. | |

**Refusals**

| Key | Text | When |
|---|---|---|
| `refuse.coins` | {number} coins short | In place of the price's button |
| `refuse.coins.one` | 1 coin short | |
| `refuse.sold_out` | No more for you today. | Five Rest potions. At the Night's stall: one of each thing for each player |
| `refuse.sold_out.do` | There are new ones in the next Bright. | Under it, at Crumb's only |
| `refuse.sell_ground` | Crumb has enough ground already. | Stone, soil, snow, sand |
| `refuse.sell_boss` | This is a piece of a boss. Keep it. | |
| `refuse.no_room_all` | No room for all {number}. | Taking back: only some of it would fit |
| `refuse.sell_little` | This is worth less than a coin. | First tools, hammers, a hook, a Platform |
| `refuse.sell_quest` | Somebody is waiting for this. | A thing of a Quest: the bun |
| `refuse.sell_nothing` | You have nothing that Crumb would take. | Sell is empty |
| `refuse.swap_three` | It takes 3 from one pile. | A pile of 1 or 2, or Swap is empty |
| `refuse.shop_hit` | The shop closed, because somebody was hit. | You or the Resident |

A favourite is `refuse.favourite`, a full bag `refuse.bag_full`: the same words as everywhere.

### "What is this for?"

| Key | Text | When |
|---|---|---|
| `for.have` | You have {number} | |
| `for.bag` | In your bag: {number} | |
| `for.chest` | In chests near you: {number} | All within 16 Blocks together: chests have no names yet |
| `for.make` | You make from it | Row 1 |
| `for.swap` | You can swap it for | Row 2 |
| `for.wanted` | Somebody wants it | Row 3 |
| `for.wakes` | It wakes | Not in step 2 |
| `for.from` | It comes from | Row 4 in step 2 |
| `for.nothing` | nothing | A row without an answer |
| `for.nobody` | nobody | The same, row 3 |
| `for.more` | and {number} more | |
| `for.stronger` | a stronger weapon | Row 1: what brass bars also do |
| `for.crumb_sells` | Crumb sells it: {number} coins | From here on: where it comes from |
| `for.made` | {station}: you make it | *Workbench: you make it* |
| `for.wild` | It lies or grows there. Look around. | Flat stone, lampcap, plants |
| `for.dig` | The ground. Dig for it. | |
| `for.often` | {mob}, often | Always, or 1 in 3 |
| `for.beaten` | {mob}, when beaten | A boss |
| `for.pots` | Pots | |
| `for.chests` | Chests you find | |
| `for.rare` | {mob}, with luck | Rarer than 1 in 3 |
| `for.stall` | The stall, Night of Lost Things: {number} tickets | After `for.crumb_sells` and `for.peg_sells`: The Other Boot, 10, and *Returned Post*, 15 from step 3 on |
| `for.start` | You had it from the start. | First tools, the first lamps |
| `for.crumb_pays` | Crumb: {number} coins each | Row 3 |
| `for.crumb_pays.one` | Crumb: 1 coin each | |
| `for.unknown` | And {number} things you do not know yet. | |
| `for.unknown.one` | And one thing you do not know yet. | |
| `for.choose` | Which thing? | You asked Crumb: now choose from your bag |
| `crumb.for_nothing` | *"No idea. But I'd keep it."* | No row names anything. Crumb would not buy it either |

A tree, a heap and an old bed stand there with their name from [Things in the World](#things-in-the-world). Which line comes when: [ticket 2I](ticket-ask-crumb.md).

### "What now?"

The words are those of [Crumb's tips](people-and-firsts.md#6-what-to-do-next-crumbs-tips); here they get their keys. The first is the hint, `.plain` comes when you ask again. They keep the rule of the tips, at most 12 words, so four of them are longer than 60 characters, the longest 69: **Crumb's balloon needs two lines.**

| Key | Text | Until |
|---|---|---|
| `now.room` | *"I could bake, if I had a roof. I'm not hinting."* | Crumb has a room |
| `now.room.plain` | *"Walls, back walls, a door, light, table, chair. Then I move in."* | |
| `now.forge_2` | *"Dig down far enough, and the earth turns to brass. Truly."* | A Forge 2 stands |
| `now.forge_2.plain` | *"Bring brass from the Sunk City below. Build a Forge 2."* | |
| `now.old_hush` | *"The bell hasn't rung for ages. I miss it. Nobody hits it."* | Old Hush is beaten |
| `now.old_hush.plain` | *"Go into the Belfry. Jump, and strike the Clapper under the bell."* | |
| `now.old_hush.help` | *"It leans before it falls. Bread does that too."* | Only after three lost fights |
| `now.ringing_wood` | *"There's a small wood in the snow. It rings. There's no wind."* | Somebody was there |
| `now.ringing_wood.plain` | *"Look for the ringing wood beside the frozen fall."* | |
| `now.sandglass` | *"A hill flashes in the Dunes. Yesterday it flashed further left."* | Somebody was there |
| `now.sandglass.plain` | *"Look for the flash in the Dunes, near the Meadow."* | |
| `now.all_told` | *"I've told you all I know. Now you tell me something."* | The next step is built |
| `now.all_told.plain` | *"Go where you have not been yet. Most of it is below."* | |
| `now.all_told.snow` | *"Take four lamps. Look for the Great Cave under the snow."* | In place of `.plain`, if the cave lies under the Whitewood and nobody has been there. Trial: [slice 1](ticket-first-two-hours.md) |
| `now.all_told.sand` | *"Take four lamps. Look for the Great Cave under the sand."* | The same under the Dunes |
| `rumour.great_uncle_gulp` | *"The village pond likes being fed. Three courses a day, all different."* | He is beaten. Told once a Forge 2 stands |
| `rumour.nobody_home` | *"The crooked house has a light on. The sign says EMPTY. Hm."* | Nobody Home is beaten. Told from the first smoke on |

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
| `room.no_door` | A door is missing. | |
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
| `wall.daylight` | daylight comes through | Under the glass one |
| `wall.none_of` | none | Under a kind you have nothing for |
| `help.wall_back` | Work on the back | First time a Block with a back wall is in your hand |
| `refuse.wall_block` | A Block stands in front of it. | |
| `refuse.wall_there` | Take the old wall down first. | |
| `refuse.wall_beside` | It needs a Block or a back wall beside it. | |
| `refuse.wall_bag` | Your bag has no room for back walls. | One Block would become four |
| `refuse.wall_none` | You have nothing to make this wall from. | |
| `help.wall_natural` | This wall gives nothing back | The hammer, in front of a natural wall |
| `paint.title` | Paint | |
| `paint.brush` | Brush | On the card of colours: the tool in your hand. In the bag it is `item.brush` |
| `paint.roller` | Roller | |
| `paint.scraper` | Scraper | |
| `paint.sells` | {colour}: Peg sells it, {number} coins. | A colour you have no pot of |
| `paint.enough` | {colour}: enough for {number} Blocks | |
| `paint.none_of` | No {colour}. Peg sells it. | |
| `paint.none` | No paint. Peg sells it. | |
| `refuse.paint` | Paint does not hold here. | |
| `item.paint_pot` | Pot of paint | Its colour stands beside it |
| `item.paint_pot.card` | Enough for 30 Blocks or back walls. | |
| `item.brush` | Paintbrush | |
| `item.brush.card` | Paints one Block, or the wall behind it. | |
| `item.paint_roller` | Paint roller | Not `item.roller`: there is a Snow Roller, a weapon |
| `item.paint_roller.card` | Paints nine at once. It uses paint for nine, too. | |
| `item.scraper` | Scraper | |
| `item.scraper.card` | Takes paint off. You do not get it back. | |
| `for.paint_pot` | A pot of paint, if you have none | "What is this for?": where brush, roller and scraper come from. Also true for a lost one |
| `paint.danger` | Only danger is red, pink, violet or orange. | At the foot of the card of colours, the first time it is open |
| `help.paint_bag` | Your paintbrush is in your bag | With the button of the bag. The first brush has come, and it is not in the quick bar |
| `help.paint` | Hold to paint | First time the brush or the roller is in your hand |
| `help.paint_colour` | Choose a colour | The same, once you have two colours. With the button for the next kind, held |

"9 of 12" while you draw is `craft.have_of`, from step 1.

The names of the colours are `colour.` and [their names](machines-and-building.md#the-27-colours). At a boss's place or the World's edge it is `refuse.protected`, *This has to stay.*

### The shapes of a Block

For the hammer (2D) and for placing, in the order in which the button for the next kind goes through them. The name stands on the build strip, name and `.card` under the seven pictures.

| Key | Name | `.card` | Code (`BlockShape`) |
|---|---|---|---|
| `shape.full` | Full Block | It fills its whole place. | Full, 0 |
| `shape.half` | Half Block | Only the bottom half. Jump to get onto it. | Half, 5 |
| `shape.rises_right` | Slope, up to the right | Under your feet. Walk right, and you go up. | RisesRight, 1 |
| `shape.rises_left` | Slope, up to the left | Under your feet. Walk left, and you go up. | RisesLeft, 2 |
| `shape.ceiling_right` | Ceiling, up to the right | Over your head. Walk right, and you get more room. | CeilingRisesRight, 3 |
| `shape.ceiling_left` | Ceiling, up to the left | Over your head. Walk left, and you get more room. | CeilingRisesLeft, 4 |
| – | `block.platform`, from [step 1](words-step-1.md#1-blocks) | `block.platform.card` | Platform, 6 |

| Key | Text | When |
|---|---|---|
| `build.reach` | Reach {number} | On the build strip, between `build.front` and `build.more` |
| `help.shape` | Next shape | In build mode, with the button for the next kind |
| `help.hammer` | Strike a Block to shape it | First time the hammer works on the front |

**"Up to the right"** is the way you walk to go up, and the same way a ceiling gets higher. **Measured** at 27 high: the longest strip, *Ceiling, up to the right · Front · Reach 5 · 9999 more*, takes 627 of 676 in Segoe UI and Arial. "Ceiling slope" would be too wide. In Verdana (721), or a third longer in another language, the strip needs two lines.

### The two first Quests

**Hand on the bun** (Crumb) and **Hang the door** (Peg). No list, no counter: they say it, and `{place}` is never needed.

| Key | Text | When |
|---|---|---|
| `quest.bun` | Hand on the bun | Its name |
| `quest.bun.ask` | *"I was handing somebody this bun. Would you?"* | Crumb gives it, also while Peg still sleeps. Then the line follows that says where Peg is, [below](#peg-moves-in) |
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
| `quest.door.ask` | *"I was hanging a door. It hung me. Shall we finish?"* | You ask Peg about the door in their room, and they take it down |
| `quest.door.where` | *"I marked the frame. Any door will do. A good one."* | Asked again |
| `help.door_frame` | Hang the door here | Within reach of the marked frame, only while no door is in it |
| `quest.door.done` | *"Open. Shut. Open. Oh, that's lovely. Do it again."* | |
| `quest.reward` | From {resident} | The first line: the bun's reward is from Crumb, the door's from Peg. Then `pickup.line` for each thing; three pots are one line with three colour patches |
| `quest.reward_coins` | + {number} coins | The last of them |

### Peg moves in

New with [ticket 2J](ticket-peg.md). All else that Peg says stands above.

| Key | Text | When |
|---|---|---|
| `quest.bun.left` | *"Far to the left, {number} Blocks down. A door fell on Peg."* | Crumb, after `quest.bun.ask`, `quest.bun.where` and `quest.bun.cold`, as long as Peg sleeps |
| `quest.bun.right` | *"Far to the right, {number} Blocks down. A door fell on Peg."* | The same, if Peg is on the other side |
| `quest.bun.lamp` | *"Peg is by the first lamp, telling it it's crooked."* | In the same place, while Peg waits by the first lamp |
| `quest.bun.home` | *"Peg left the lamp for a room. It has walls."* | In the same place, once Peg lives in a room. On the way there Crumb adds nothing |
| `peg.own_way` | *"I came my own way. No, it isn't on any plan."* | Peg, instead of the greeting, at the first talk after coming to the lamp [by a way of their own](ticket-peg.md#2-the-way-home). Once in a World, to whoever talks first. Never if Peg walked all the way |
| `quest.bun.out` | *"Somebody is running with it already. Run beside them."* | You ask Crumb, and a friend or a friend's mouse carries the warm bun. If it lies on the ground, you get a new one with `quest.bun.where` |
| `quest.bun.all` | {name} brought Peg the bun. | For all others |
| `quest.door.all` | {name} hung Peg's door. | For all others |
| `quest.reward_owed` | Bag full. It waits. | Under the reward, if not all of it had room. Also under what Nobody Home gives. One line, so no longer than this |
| `shop.peg_only_sells` | Peg only sells. Crumb takes everything. | At the foot of Peg's page, always. It refuses nothing |
| `refuse.bun_chest` | In there it would only be forgotten. | You put the bun into a chest, warm or cold |
| `for.peg_sells` | Peg sells it: {number} coins | "What is this for?": where it comes from, after `for.crumb_sells` |
| `for.quest_bun` | Crumb gives it to you, for Peg. | The same, for the bun, warm or cold |

### The Night of Lost Things, on the plain bar

For [ticket 2R](ticket-night-of-lost-things.md). Checked against it on 2026-12-28.

| Key | Text | When |
|---|---|---|
| `night.lost_things` | The Night of Lost Things | Its name |
| `night.warn_left` | A stall wants to open to the left when the Dim begins. | With the warning, 60 seconds before the Dim, for 10 seconds. Within 3 Blocks of the counter no line |
| `night.warn_right` | A stall wants to open to the right when the Dim begins. | |
| `night.start_left` | Bring twins together. The stall stands to the left. | The first 10 seconds, also for whoever joins later: from then on |
| `night.start_right` | Bring twins together. The stall stands to the right. | |
| `night.start_here` | Bring twins together. The stall is right here. | You stand at the counter |
| `night.no_stall_left` | The stall to the left cannot open like this. | [Its place](night-stall.md#the-ground-already-there) is not free |
| `night.no_stall_right` | The stall to the right cannot open like this. | |
| `night.no_stall_here` | The stall cannot open here like this. | You stand in its place |
| `night.pairs` | {number} of {need} pairs | |
| `night.pairs_reached` | All {need} pairs | Exactly the goal, until the next pair |
| `night.pairs_all` | All {need} pairs, and {number} more | Beyond the goal: 1 or more |
| `night.tickets` | Tickets {number} | Your own |
| `night.cross` | It is cross. Beat it, and it calms down. | Once a night |
| `night.dawn` | Everything wanders home. {number} pairs. | 5 seconds |
| `night.dawn.one` | Everything wanders home. One pair. | |
| `night.dawn.none` | Everything wanders home. | No pair at all |
| `shop.stall` | The stall | On top of its page, where Crumb's shop has a name |
| `shop.tickets` | {number} tickets | A price at the stall |
| `shop.tickets_own` | You have {number} tickets | On its page, where Crumb's says `shop.coins` |
| `shop.tickets_own.one` | You have 1 ticket | |
| `refuse.tickets` | {number} tickets short | TooFewTickets. In place of the price's button |
| `refuse.tickets.one` | 1 ticket short | |
| `refuse.stall_gone` | Dawn came first. You keep your tickets. | ShopShut at the stall: you pressed Buy just as it left |
| `refuse.sell_ticket` | Keep these. The stall takes them. | You want to sell or swap a Claim ticket at Crumb's |
| `refuse.twin_held` | A friend is holding this one. | Your thread is aimed at a twin on a friend's thread |
| `shop.soon` | soon | Under what hangs there pale. It has no button, so NotForSale needs no words |

| Key | Name | `.card` |
|---|---|---|
| `item.claim_ticket` | Claim ticket | For twins brought together. The stall takes it, even later. |

**When you ask Crumb what a ticket is for,** two rows have an answer, so `crumb.for_nothing` is not said:

| Key | Text | When |
|---|---|---|
| `for.stall_takes` | The stall, Night of Lost Things | Row 3, somebody wants it |
| `for.pairs` | Night of Lost Things: bring twins together | Row 4, it comes from. The only line there |

**Why the stall cannot open.** Under `night.no_stall_left`, `_right` or `_here`, for 10 seconds: the first of these that is true, with its second line. They come **with the warning, 60 seconds before the Dim**, while it can still be mended, and once more if it is still not free when the Dim begins. Then the night comes in a later Dim. So no line says "tonight", and none promises that it opens the very next time: there may be a second reason.

| Key | Text | `.do` | When, in this order |
|---|---|---|---|
| `night.wait_floor` | Its ground has holes, or is not firm. | Use firm, whole Blocks, flat as before. | A floor cell is missing, loose or not full |
| `night.wait_air` | Something is standing in its place. | Clear the place, up to 14 Blocks high. | A Block or an object is in the way |
| `night.wait_built` | Something is built too near, above or below. | Take it away: 10 deep below, 16 high above. | 10 Blocks from the stall or less |
| `night.wait_boss` | A boss is awake. | The Night waits for another Dim. | A boss fights at the warning or when the Dim begins |

**Why "above or below":** the place itself reaches 12 Blocks to each side of the stall, so what is built beside it is never too near. Only what lies under its ground, or over its 14 Blocks of air, can be.

**While the night runs,** nobody digs or builds on the stall's place. *This has to stay.* is no answer for somebody who wants to build, so this case has its own line:

| Key | Text | Code (`Refusal`) |
|---|---|---|
| `refuse.protected.stall` | Not while the stall is here. | StallProtected: the stall's place, until dawn |

### The Other Boot and who drops it

For [ticket 2S](ticket-boot.md). It needs no refusal of its own: too few tickets is `refuse.tickets`, a full bag `refuse.bag_full`.

| Key | Name | `.card` | `.trick` | `.more` | `.thread` |
|---|---|---|---|---|---|
| `item.other_boot` | The Other Boot | One big old boot on a long lace. You kick with it. | Stop, and the other one drops where you last kicked. | Every kick makes it bigger, up to eight. It spares friends. | On your thread: you kick all around you, harder at speed. |
| `mob.cross_boot` | Cross Boot | It has lost its other one. Jump, and hook its lace. | | | |
| `mob.cross_umbrella` | Cross Umbrella | It snaps shut and dives. One step aside, and it is stuck. | | | |

**Where it comes from,** when you ask Crumb: **two lines,** `for.stall` with 10, then `for.rare` with `mob.cross_boot` (*Cross Boot, with luck*). A test that is content with one source would miss the other.

### The Lost Postman

For [ticket 2T](ticket-postman.md). He has two kinds of letters, and they must not sound the same: **the letter** is the one that lies there and wants to go to its door, and it never comes into a bag. **The map letter** is a thing in the bag.

| Key | Name | `.card` | `.trick` | `.more` |
|---|---|---|---|---|
| `mob.lost_postman` | Lost Postman | He has lost the doors. Hit a letter back, or deliver one. | | |
| `item.stamp` | Stamp | From a Lost Postman. It has come a long way. | | |
| `item.map_letter` | Map letter | Read it. It marks the nearest chest you have not opened. | | |
| `item.returned_post` | Returned Post | Stiff white letters, thrown flat like cards. | A hit writes an address. For 5 seconds your shots find it. | Your friends' shots find it too, even round corners. |

| Key | Text | When |
|---|---|---|
| `help.letter_bat` | Hit a letter back | With the swing button, from his warning on, until your first letter went back this night |
| `letter.friend` | Do not hit him. A friend has his letter. | A friend first sees him follow a carrier, 5 seconds |
| `help.letter_take` | Take it. Its door is near | Near a letter that lies there, with the button |
| `help.letter_door` | Bring the letter to its door | You carry it: the first 5 seconds, without a button |
| `letter.thanks` | The right door! At last. Thank you. | He says it as he bows. For all who get the gift, 5 seconds |
| `letter.back` | He has his letter back. | For whoever carried it: time over, its door is gone, or somebody hit him |
| `help.letter_read` | Read the map | The map letter is in your hand |
| `letter.named` | It shows a chest. Follow the mark. | You have read it, 5 seconds |
| `refuse.letter_named` | Find the marked chest first. | NotNeeded, and one is marked. The letter stays |
| `refuse.letter_none` | No chest left. Try another World. | NotNeeded, and none is marked. The letter stays |

- `help.letter_bat` and `letter.friend` came from the UI/UX Designer; the Producer took them on 2026-12-26. Looked at again on 2026-12-28: the first stays, the second now says why.
- **All ten fit in one line in the place of the help line** (676 wide, 560 beside a button), in Segoe UI, Arial and Verdana, also a third longer.
- **The stamp's card promises nothing:** no recipe of step 2 takes one. The card of *Returned Post* does not say where it comes from, for from step 3 on it also hangs at the stall.

### Nobody Home

For [ticket 2L](ticket-nobody-home.md). What you see has no words: the glow, what lies on the floor, the open stove, the shadow of what falls in.

| Key | Text | When |
|---|---|---|
| `home.name` | Nobody Home | On the boss bar |
| `home.start` | The sign says EMPTY. It would rather not be. | The door shuts. It is the hint that you can also move in |
| `home.likes_light` | A light. The house likes that. | A light has counted |
| `home.likes_table` | Somewhere to eat. The house likes that. | A table or a barrel has counted |
| `home.likes_chair` | Somewhere to sit. The house likes that. | A chair or a bench has counted |
| `home.tipped` | It fell over. Next time, stand beside it. | A Gust tips the thing whose turn it is. Once in a fight |
| `home.again` | The house still has a light on. Go in to try again. | After a loss, where you wake |
| `home.lost.quarter` | Nobody Home was a quarter won. | After a loss: blows and things together |
| `home.lost.half` | Nobody Home was half won. | |
| `home.lost.most` | Nobody Home was three quarters won. | |
| `home.won` | Somebody lives here now. | It is won, once: [the line after the boss](people-and-firsts.md#7-one-line-after-each-boss) |
| `home.wait` | Make room. The house wants to sit down. | Won, and you stand where a wall or a door will be |
| `home.yours` | The house is yours. Its door says if anything is missing. | It has sat down |
| `help.home_in` | Walk on, the door lets you in | Help line without a button: you stand outside, within 3 Blocks of a shutter, and the house fights |
| `refuse.home` | Not while the house fights. | A solid Block inside. Going home says `refuse.boss_awake` |

- **After a loss there is no line with "hits"** as for the other bosses: whoever furnished has hit nothing. Less than a quarter: only `home.again`.
- To sit down is `help.sit`, a shutter is `refuse.protected.wall`: both are there.

| Key | Name | `.card` |
|---|---|---|
| `item.house_nail` | House nail | Holds whatever would like to stay. |
| `item.latchkey` | Latchkey | Going home takes you to your bed. |
| `item.house_door` | House door | It has a sign: EMPTY. |
| `item.house_table` | House table | It has a sign: EMPTY. |
| `item.house_chair` | House chair | It has a sign: EMPTY. |
| `item.house_bed` | House bed | It has a sign: EMPTY. |
| `item.house_chest` | House chest | It has a sign: EMPTY. Not always true. |
| `item.house_lamp` | House lamp | It has a sign: EMPTY. |
| `mob.nobody_home` | Nobody Home | An empty house that wants somebody to live in it. |

**The *Latchkey*** has a second line, `item.latchkey.more`, below. Both come with [slice 8](ticket-going-home.md); until then the card is *Warm, as if somebody had just come home.*

### Going home

For [the ticket](ticket-going-home.md) (#101); how it looks is in [its own sheet](screens-going-home.md). Only the traveller reads these, but for the sign over them, which has no words.

| Key | Text | When (`HomeResult`) |
|---|---|---|
| `controls.home` | Hold Heal for 3 seconds to go home when you cannot heal. | In the list of the controls |
| `help.home_key` | Hold to go home | In place of `help.last_lamp`, with a Latchkey on |
| `home.full` | Hold 3 seconds to return to your last lamp. | The ring begins, at full health |
| `home.low` | Too little Light to heal. Hold 3 s for your last lamp. | The ring begins, hurt and short of Light |
| `home.key_full` | Hold 3 seconds to go home. | The same two with a Latchkey on, until the Host says where to |
| `home.key_low` | Too little Light to heal. Hold 3 seconds to go home. | |
| `help.bed_filling` | Going to your bed... | Bed. Without a key it is `help.last_lamp_filling`: Lamp |
| `bed.missed` | You cannot use your bed. Going to your last lamp... | MissedBed |
| `home.heal` | Release and press again to heal. | Heal: the Host found enough Light |
| `home.thread` | A thread is holding you here. | Thread |
| `home.ghost` | Help your friend's Ghost first. | Ghost |
| `home.changed` | Your way home changed. Try again. | Changed |
| `home.blocked` | No room to stand by a lamp. | Blocked |
| `home.night` | Wait until the Night of Lost Things ends. | Night |
| `home.fight` | Get clear of the fight first. | Fight |
| `home.bun` | Give Peg the bun first. | Bun |
| `home.letter` | Deliver the letter first. | Letter: you carry the Postman's letter, by day too |
| `home.retry` | Stand still and try again. | Retry |
| `help.rest_here` | Rest here to set your bed | At a bed |
| `bed.mine` | This is your bed now. | Rested |
| `bed.missing` | You cannot rest here. | NoBed |
| `item.latchkey.more` | If you cannot use it, you return to your last lamp. | Under the Latchkey's card |

- **Already there:** Boss is `refuse.boss_awake`, Hit is `map.hit`, ground that has not come is `refuse.not_arrived`. Lamp, Arrived and Cancelled need nothing more.
- **Shorter than in the ticket:** `home.low` had 70 characters. The key's card is two lines with two keys, as it is drawn.
- **Two have no number in the rules:** with a thread on a twin `home.thread` comes, which is true too. The Paper Man is not built.

| Key | Text | When |
|---|---|---|
| `home.twin` | Let go of the lost thing first. | Your thread is on a twin |
| `home.paper` | Put the Paper Man down first. | You carry him |

If the House furniture becomes a skin on the Timber pieces, the names stay and only the keys may change. *House nail* and *Latchkey* are plain words; nobody has searched them.

### Making a character: the mask, not the lamp

These take the place of the `who.lamp` row and of `lamp.round`, `lamp.tall`, `lamp.wide` and `lamp.hood` in [step 1](words-step-1.md#11-who-are-you-and-where-to). `lamp.mine` stays: that is a real lamp. **`flame.` stays the colour,** because it is written so already; the shape of the fire is `fire.`

| Key | Text | Key | Text |
|---|---|---|---|
| `who.mask` | Mask | `who.fire` | Flame |
| `mask.round` | Round | `fire.wild` | Wild |
| `mask.long` | Long | `fire.spire` | Spire |
| `mask.wheel` | Wheel | `fire.mane` | Mane |
| `mask.half` | Half | `fire.comet` | Comet |
| `who.colour` | Colour | `who.of` | {number} of {need} |

| Key | Text |
|---|---|
| `who.looks_only` | Only for looks. Hits and jumps are the same for everybody. |

### The screens' sentences, one by one

Against [the UI/UX Designer's sheet](screens-two.md) as it stands on `docs/screens-step-2`, commit b10d0f56. **PASS:** taken over as it is, or shorter with the same sense. **RETURN:** please put my sentence into the drawing.

| Screen | Result | What to change, and why |
|---|---|---|
| Event bar | **PASS** | – |
| Making a character | **PASS** | All rows, all names, the line under them |
| Paint | **PASS** | *No paint left* is now *No paint*, so that "left" is only a side |
| "What is this for?" | **PASS** | – |
| Crumb's shop: the greeting | **RETURN** | *"Mind the third step."* is Peg's line. Crumb: *"Fresh today. I can't promise which today."* |
| Crumb's shop: "4 of 5 left for you today" | **RETURN** | *4 of 5 are still here for you today*: "left", as above |
| Crumb's shop: "Crumb has enough stone." | **RETURN** | *Crumb has enough ground already.* It is also said of sand and snow |
| Crumb's shop: "You need this for a Quest." | **RETURN** | *Somebody is waiting for this.* It says why |
| Crumb's shop: "A favourite.", "No place in your bag." | **RETURN** | The sentences of step 1, `refuse.favourite` and `refuse.bag_full` |
| Crumb's shop: "It takes 3.", "You need 3 of the same material." | **RETURN** | One sentence for both: *It takes 3 of the same kind.* |
| Crumb's shop: Swap | **RETURN** | New line `swap.final`, because a swap cannot be taken back |
| The door: headings in capitals | **RETURN** | As written here. Whoever draws may show them large; the text itself has no capitals |
| The door: "6 left, 3 up" | **RETURN** | *6 to the left, 3 up.* "6 left" also means "6 remain" |
| The door: "Too large, or open somewhere far off. A room has 400 at most." | **RETURN** | *More than 400 inside, or open somewhere far off.* The old one has 63 characters |
| The door: "Crumb stays. But something is open: 6 left." | **RETURN** | Two lines: `room.lives_open`, then `room.gap` |
| The door: "A light and a chair are missing." | **RETURN** | *Two things are missing: Light, Chair.* Other languages cannot build the first one from pieces |
| The door: sick ground | **RETURN** | *Sick ground is only 7 Blocks away. It needs 12.* Without the side; not in step 2 anyway |
| Back walls: "32 left" | **RETURN** | *32 more* |
| Back walls: "A Block stands before it." | **RETURN** | *in front of it*: "before" is also a time |
| Back walls: "It needs a Block or a wall beside it." | **RETURN** | *a back wall*: walls are Blocks to a player |
| Back walls: "This cannot be changed." | **RETURN** | *This has to stay.* The sentence of step 1, `refuse.protected` |
| Back walls: the rest | **PASS** | *No glass left* is *You have nothing to make this wall from* |

## 5. The weapons of the lands, and what is only on paper

For [ticket 2j](ticket-land-weapons.md). They need no change when a slice is built, unless a rule changes.

### The seven weapons

| Key | Name | `.card` | `.trick` | `.more` | `.thread` |
|---|---|---|---|---|---|
| `item.conker` | Conker | A chestnut on a string. It has beaten all the others. | Hold to swing it round you. Let go, and it flies. | Let the string wind round a post, and it goes on alone. | On your thread: the faster you fly, the harder it hits. |
| `item.icicle` | Icicle | Cold and quick. It breaks, and that is the good part. | Four hits on one Mob leave a splinter in it. | Hit the splinter, you or a friend. A friend hits harder. | On your thread: it hits all around you, harder at speed. |
| `item.thigh_bone` | Thigh Bone | Flies out and comes back. Somebody may want to play. | Every third hit on a small Mob, it brings the bone back. | While it stands there and looks at you, hit it. | On your thread: it circles you, harder at speed, then flies. |
| `item.snow_roller` | Snow Roller | Rolls a ball of snow. The further, the bigger. | It lies there as a step. A blow sends it on. | A friend can hit your ball too. | On your thread: the ball takes your speed along. |
| `item.camel_spit` | Camel Spit | It is what it says. It has no manners. | The third one on the same Mob goes in its eyes. | Leave it alone too long, and it spits at a friend. | On your thread: it runs along to whatever the thread holds. |
| `item.cold_nose` | Cold Nose | A white animal. In the snow you see only its nose. | Stand still, and it hides. Its next bite is twice as hard. | It brings back what fell into a hole. | Tap your thread on it, and it comes at once. |
| `item.long_sting` | Long Sting | A whip with a sting. It also reaches behind a Mob. | Your helpers go for whom it stung. | When that one falls, the sting jumps to the next. | Thread on a Mob: the whip finds it without aiming. |

**`.thread` is new (2026-12-28),** from [slice 0 and each weapon's own part](ticket-land-weapons.md). It is shown only once that part is built. `.more` needs no thread. The whip's mark, *+15%*, stands on the card as a number.

### Materials

| Key | Name | `.card` |
|---|---|---|
| `item.chestnut` | Chestnut | From a round tree of the Long Meadow. Mind your head. |
| `item.bone` | Bone | From Nobody's Tracks. So there was somebody after all. |
| `item.long_bone` | Long bone | From a Kind Shade. It held up the shade. |
| `item.striped_skin` | Striped skin | From a Kind Shade. It looks like a good umbrella. |
| `item.sacking` | Sacking | From a Pantomime Camel. It smells of two actors. |
| `item.bandage` | Bandage | From a Loose End. There is always more of it. |
| `item.dripstone` | Dripstone | It took nine hundred years. You took a minute. |
| `item.leather` | Leather | From a Scatter Stone. It was a purse once. |
| `item.crystal` | Crystal | From a Geode Crab. It rings when you tap it. |
| `item.gem` | Gem | Chime Mites drop one, with luck. It catches every light. |

**There is no *Piece of ice*:** what a Frost Gulp or an Umbrella Bat drops, and what a recipe takes, is the Block, `block.ice`.

### Things to wear and to use

| Key | Name | `.card` | `.more` |
|---|---|---|---|
| `item.thumb_skates` | Thumb Skates | On ice you turn as easily as on grass. | |
| `item.parasol_hat` | Parasol Hat | Hold up while you fall, and you fall slower. | |
| `item.shopping_list` | Shopping List | Names up to three Mobs of this land you have not met yet. | |
| `item.wooden_head` | Wooden Head | Only for looks: half of a camel. The front half. | It fits over a Turnip Grin. |
| `item.miners_bird` | Miner's Bird | A small light that flies to ore within 8 Blocks. | |
| `item.patience` | Wait For It | Stand still for 5 seconds: your next hit counts double. | |
| `item.good_pick_hand` | Good Pick Hand | Every tenth Block you dig falls at one stroke. | |
| `item.one_real_pebble` | One Real Pebble | Throw it, and it comes back. The others were not real. | |
| `item.bookends` | Bookends | A lamp in two halves. Put something between them. | |
| `item.big_spoon` | Big Spoon | Digs loose ground, three Blocks at a time. | |

**The *Parasol Hat* does not speak of heat yet,** because no heat hurts anybody yet. When it does, `item.parasol_hat.more` is *Heat does not hurt you.*

**On the card of the *Shopping List*,** for whoever wears it alone. How it looks is in [its own sheet](screens-worn-finds.md):

| Key | Text | When |
|---|---|---|
| `shopping.here` | Still to meet in this land: | Over one to three names, each the Mob's own `mob.` name, one to a line |
| `shopping.none` | You have met everybody here. They remember you. | Nobody of this land's list is left. No line at all before the land is known, and none in a land without a list, today the Caverns |

## 6. Which names nobody has searched

**Searched on 2026-12-25 and found nowhere,** in 26 game wikis, in the text of Terraria's wiki and among the names of games on Steam. *Zenith* went through as a test each time and was found. [What that cannot show](names-checked.md).

- **Names of this sheet:** Brow Plate, Brow Guard, Umbrella Bat, Loose End (as a whole name), Bouncing Boots, Hard Head, Turnip Grin, Round Eyes, One More Coat, Felt Soles, Second Knot, Spare Fuse, Bucket and Spade, Thumb Skates, Parasol Hat, Wooden Head, Shopping List, Miner's Bird, Good Pick Hand, One Real Pebble, Big Spoon, Memory Lamp, Rest Potion.
- **Materials:** Summer Gem, Moss Wool, Root Horn, Patch Cloth, Turnip Lantern, Dandelion Down, Frost Mint, Saltwort, Striped Skin, White Hide, Long Bone.
- **Quests:** Hand on the Bun, Hang the Door.

**Found, and what I think**

| Name | Who has it | How strong |
|---|---|---|
| Hold Your Breath | A game on Steam; a small game in WarioWare | Stays: an everyday phrase, and ours is a thing to wear |
| Soft Landing | World of Warcraft | Stays: an everyday phrase |
| Bookends, Dripstone | One wiki each | Stay: ordinary words |
| Visor (not taken) | Several games | – |

The Mobs, the bosses and the weapons were searched before: [the names that were checked](names-checked.md).

**Nobody has searched these.** I would leave most of them so: they are plain words for plain things.

- **Plain words:** *Turnip lamp*, *Cone lamp* and *Shade lamp*; all Blocks and back walls; the materials that are not named above (jelly, honey, fur, claw, bone, sacking and so on); tree, pot, scrap heap, signpost and the other things of the World; the things of the *Lamplighter* set.
- ***Midair Pause*** (step 7b) is searched, and free. **If Marketing uses them:** *Dirty Fingernails* together with its picture, and the names of the lands in other languages.

**Marketing has searched since:** *Wait For It*, *Brow Plate*, *Reel*, *Crumb*, *Peg*, *Boat* and *Apple Tree*. [All may stay](names-checked.md#step-2-names-marketing-2026-12-25).

**Too close to each other in our own sheets: decided on 2026-12-25**

| These two | Decided |
|---|---|
| *Patience* (to wear, step 2) and *Long Patience* (a boss) | The thing is now *Wait For It*. The key stays `item.patience` |
| *Hold Your Breath* (step 2) and *Held Breath* (step 7b) | The first stays. The later one is now *Midair Pause.* Marketing searched it on 2026-12-25: it is free |
| *Hard Head* and *Wooden Head* (both step 2) | Both stay |

## 7. What is still open

**Words that are missing, because the thing is not settled yet**

| What | Waits for |
|---|---|
| The two things that hang pale at the stall: the Outfit piece and the *Odd Glove* | Their steps. Until then only `shop.soon` stands there |
| What a Mob's card in the notebook shows beside its line | Step 4 |
| Making a character: eyes, brow, metal, coat | Step 4 |

**Where the sheets left something open, and what I wrote**

1. **"Since the third Bright".** I wrote *since Bright 3*, because a number needs no list of words. Somebody must save the day on which a Resident moved in.
2. **The seven weapons of the lands and their Tether moves:** settled on 2026-12-28, see section 5.
3. **The notebook's voice.** Is it nobody's, or does somebody write it? One line, the Lucky Gulp's, depends on it.
4. **Names over 22 letters** for later brow plates of one Class: [section 2](#2-the-brow-plate-which-was-the-lamp-cage).
