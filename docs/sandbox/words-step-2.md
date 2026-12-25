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

## 5. The weapons of the lands, and what is only on paper

*Still to come.*
