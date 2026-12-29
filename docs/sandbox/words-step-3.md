# The words of step 3

Written 2026-12-28 by the Writer (AI) for [step 3](step-3.md) and [its screens](screens-three.md). It goes on from [step 1](words-step-1.md) and [step 2](words-step-2.md) and keeps [their rules](words-step-1.md#how-to-use-it): code says the key, never the text; at most 60 characters with the longest thing in the brackets; no button is ever named. **On paper only: nobody has seen these lines on a screen.**

**If a drawing or a sheet says something else, this sheet counts.** The pictures of the screens still show the drafts.

**Already written elsewhere:** an older World in a newer game, the Gear page and *Thrown away* ([the later words](words-later.md)).

**Of the 113 drafts by the UI/UX Designer** 70 stay as they are, 39 are reworded, and 4 are gone, because another key says the same:

| Gone | Take instead |
|---|---|
| `map.pin_full_personal` | `map.pins_full`, the key in the rules above |
| `map.pin_full_world` | `map.world_full`, the key in the rules above |
| `drink.wait.one` | `drink.wait`: "1 s" needs no other sentence |
| `shelf.wrong` | `item.wrong_potion`: the name of what you get |

`map.pins_full` and the `map.travel_` lines answer a refusal and would be called `refuse.` elsewhere. They keep their names, as the rules of the screens already use them.

## 1. The World map

For [the map](screens-three.md#1-world-map). Reused: `help.close`, `menu.cancel`, `friend.arrow`, both forms of `friend.arrow.far`, `item.lamp`, `refuse.boss_awake`, `object.unlit_lamp`, `chest.title` and the names of lands and places.

| Key | Text | Good to know |
|---|---|---|
| `map.title` | World map |  |
| `map.friends` | Friends |  |
| `map.lamps` | Lamps |  |
| `map.bosses` | Bosses |  |
| `map.shrines` | Shrines |  |
| `map.chests` | Chests |  |
| `map.pins` | Pins |  |
| `map.unseen` | Not seen yet | The hatch |
| `map.move` | Move |  |
| `map.zoom` | Zoom |  |
| `map.marks` | Marks |  |
| `map.friend` | Next friend | For the button that goes from one to the next |
| `map.next` | Next mark |  |
| `map.switch` | Show or hide |  |
| `map.all` | Show all |  |
| `map.pin` | Pin here |  |
| `map.remove` | Take out pin |  |
| `map.owner` | Pinned by {name} | A friend's pin |
| `map.owner_you` | Pinned by you | Your own. New key: the drawing has it, the drafts did not |
| `map.other` | Only {name} can take this pin out. | On another's pin |
| `map.pin_count` | Your pins {have} of {max} · World {world} of {world_max} |  |
| `map.pins_full` | You have 8 pins already. Take one out first. | Your ninth |
| `map.world_full` | This World has all its 32 pins. One must go first. | The 33rd. The rules had this key, the drafts another. It does not say "take one out": you may have none here, and a friend's is not yours to take |
| `map.great` | Great Lamp |  |
| `map.go` | Travel |  |
| `map.here` | To travel, stand by a burning Great Lamp. | Says what for: you may only be looking at the map |
| `map.another` | You are at this one. Choose another. | The lamp you stand at |
| `map.out` | This Great Lamp is out. |  |
| `map.wait_dest` | To: {place} | With a colon: a land is called *The Long Meadow* everywhere, so "To the Long Meadow", as drawn, cannot be made from its name |
| `map.wait_lamp` | Lighting the way | The wait after you asked, at the left end of its line |
| `map.wait_left` | {number} s left | At the right end of the same line, over the bar. It may end sooner. New key: the drawing sets the two apart |
| `map.wait_range` | Stay within 3 Blocks |  |
| `map.travel_cancelled` | Called off. You stay here. | Only if you pressed Cancel. For the other reasons: `map.travel_timeout`, `map.travel_far`, `map.travel_unsafe`, `map.hit`, `map.ghost`, `refuse.boss_awake`, and `map.out` if one of the two lamps goes out, is broken or is taken away. If the connection ends, no line |
| `map.travel_timeout` | The other lamp took too long. Try again. | 10 seconds are over |
| `map.travel_far` | You walked away from the lamp. | More than 3 Blocks |
| `map.travel_unsafe` | No safe ground at that lamp. |  |
| `map.hit` | Something hit you. Wait {number} s. | "Travel in 3 s" sounded as if the trip had begun |
| `map.ghost` | Ghosts cannot travel. Get up first. |  |
| `map.land_full` | This land has a Great Lamp already. |  |

*Lighting the way* was the UI/UX Designer's own third offer for `map.wait_lamp`. It is the only one that says what the player sees happen, and it promises no moment of arrival.

## 2. Gear

For [Gear and Accessories](screens-three.md#2-gear-and-accessories). Reused: [the bag and Gear keys](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a), `item.felt_soles`, `item.thumb_skates`, `shop.swap`, `menu.back`, `refuse.bag_full`, `refuse.favourite`, `quest.reward_owed`. The number in `gear.accessories` is 4 here.

| Key | Text | Good to know |
|---|---|---|
| `gear.press_taken` | Two moves need the same button. Take one off first. |  |
| `item.lead_soles` | Lead Soles |  |
| `item.lead_soles.card` | In the air, hold down and dash: you drop like a stone. |  |
| `item.lead_soles.jump` | Jump as you land, and you go a quarter of the drop higher. | Within 0.3 s |
| `item.lead_soles.limit` | At most 4 Blocks higher. Small Mobs near you fall over. |  |
| `gear.more_room` | One more Accessory, and eight more places in your bag. | The first win over The Last Bite |
| `wick.full` | You hold 15 Light already. Nobody can hold more. | The spare wick is not used up |

"Hold down" is the direction, not a button. The buttons themselves stand beside it, from the bindings.

## 3. Potions and the Brewing Shelf

For [potions](screens-three.md#3-potions-and-effects). Reused: `bag.potions`, `item.rest_potion`, `refuse.potion_none`, `refuse.health_full`, `gear.armour_hit`, `card.set`, `set.lamplighter`, `set.lamplighter.rule`, `menu.cancel`, `help.choose`. From step 3 on `drink.wait` stands in place of `refuse.potion_wait`, and `drink.preview` in place of `shelf.full`.

| Key | Text | Good to know |
|---|---|---|
| `drink.wait` | The next healing potion works in {number} s. | Instead of `refuse.potion_wait` |
| `drink.mark` | Mark for drinking |  |
| `drink.unmark` | Take the mark off | The words of `refuse.favourite` |
| `drink.limit` | Two are marked. Take one mark off first. |  |
| `drink.none` | No marked potion in your bag. | None marked, or none of them left |
| `drink.empty` | No potion is working now. |  |
| `drink.use` | Drink |  |
| `drink.preview` | This ends {item}, {time} left. |  |
| `drink.bag` | Drink it from your bag to swap. | Under `drink.preview`, when you hold or drink from the hand |
| `drink.end` | End effect |  |
| `drink.confirm` | End {item}? {time} left, and no bottle back. |  |
| `shelf.title` | Brewing Shelf |  |
| `shelf.recipes` | Recipes | Over the list |
| `shelf.any_pair` | 2 glass · any other pair | The last row, under the pairs that make something: it gives `item.wrong_potion` |
| `shelf.anyone` | Anyone in reach can take what fits in their bag. | Finished potions belong to nobody |
| `shelf.left` | {number} s left |  |
| `shelf.waiting` | {have} of {max} waiting |  |
| `shelf.finish` | Finish now (1 Light) |  |
| `shelf.take` | Take |  |
| `shelf.busy` | Busy. Wait, or finish it now. | Something is brewing |
| `shelf.take_first` | Take what is finished first. | "The last potion" could also be the newest |
| `shelf.break_brew` | If you break it now, the ingredients drop. |  |
| `shelf.break_done` | If you break it now, {number} potions drop. |  |
| `shelf.break_done.one` | If you break it now, 1 potion drops. |  |

| Key | Name | `.card` |
|---|---|---|
| `item.miners_potion` | Miner's potion | You dig a quarter faster. |
| `item.glow_potion` | Glow potion | Your light reaches twice as far. |
| `item.steady_potion` | Steady potion | Blows push you only half as far. |
| `item.heat_potion` | Heat potion | Burning hurts you only half as much. |
| `item.calm_potion` | Calm potion | Mobs turn up only half as often. |
| `item.loud_potion` | Loud potion | Mobs turn up twice as often. |
| `item.wrong_potion` | Wrong potion | Harmless. For a minute, something about you is odd. |

The cards from *Steady potion* on and the name *Wrong potion* had no draft. Calm and Loud say *how often*, not *how many*: the most that can be there at once stays the same. How long a potion lasts stands on the card as a number.

## 4. Dot, the shop and the wishes

For [Dot](screens-three.md#4-dot-her-last-letter-and-the-shop). Reused: `help.talk`, `ask.shop`, `help.choose`, `help.close`, `shop.buy`, `shop.coins`, `shop.price` and its singular, `item.map_letter`, `refuse.coins`, `refuse.coins.one`, `refuse.bag_full`, `room.lives`, `room.since`, `room.count`, the places and the distances.

| Key | Text | Good to know |
|---|---|---|
| `ask.job` | A job for us? |  |
| `dot.letter` | Deliver the last letter |  |
| `dot.door` | Take it to the marked door in another land. |  |
| `dot.changed` | The letter has a new address. |  |
| `dot.no_door` | It needs a door 150 Blocks away, in another land. |  |
| `dot.each` | For each of us |  |
| `dot.shared` | Anyone here can finish it. Take your time. | There is no time limit |
| `dot.take` | Take the job |  |
| `item.notice_board` | Notice board |  |
| `shop.dot_only_sells` | Dot only sells. Crumb takes everything. |  |
| `shop.changed` | The price has changed. Look, then press again. | It says why your held button stopped |
| `wish.count` | {number} of 4 wishes |  |
| `wish.happy` | Happy |  |
| `wish.near` | {resident} lives near | At most 25 Blocks away |
| `wish.extra` | 3 more furnishings | Beyond the four that a room needs |
| `wish.outside` | Lamp outside |  |
| `wish.off` | {number}% off |  |
| `wish.lit` | Great Lamp lit |  |
| `wish.absent` | No Great Lamp here yet. |  |
| `wish.needs` | It needs one happy Resident or any two within 60 Blocks. | Under a Great Lamp that is out |
| `item.notice_board.card` | Put it up. It shows the job that Dot has for all of you. | No draft |

## 5. One job for the World

For [the jobs](screens-three.md#5-one-job-for-the-world). Reused: `who.of` for counts, `quest.reward`, `pickup.line`, `quest.reward_coins`, `quest.reward_owed`, `help.choose`, `help.close`, `menu.back`. The Mob, plant or land stands on a line of its own.

| Key | Text | Good to know |
|---|---|---|
| `dot.active` | We have a job already. |  |
| `dot.none` | No job today. Try again next Bright. |  |
| `dot.done` | Job done. Come back next Bright. |  |
| `dot.fifth` | An Outfit piece for each of us, too. |  |
| `dot.lamps` | Light the street |  |
| `dot.lamps.do` | Light 5 dead street lamps in the Sunk City. |  |
| `dot.post` | Three letters, three doors | "Right Address" is already [a First](people-and-firsts.md#8-firsts), for a single letter |
| `dot.post.do` | Bring 3 of the Lost Postman's letters to their doors. |  |
| `dot.mob` | Somebody complains |  |
| `dot.mob.do` | Beat 15 of these. | We say *beat* everywhere |
| `dot.plant` | For the window box |  |
| `dot.plant.do` | Bring Dot 10 of these plants. |  |
| `dot.give` | Hand over the plants |  |
| `dot.signs` | What does it say? |  |
| `dot.signs.do` | Read 2 signs that nobody in this World has read. |  |
| `dot.pairs` | Lost and found |  |
| `dot.pairs.do` | Find 5 pairs in one Night of Lost Things. |  |
| `dot.lids` | Three lids |  |
| `dot.lids.do` | Open 3 different chests in one land. |  |
| `dot.floor` | Mind the floor |  |
| `dot.floor.do` | Cross the Sunk Ballroom on the chandeliers. |  |

## 6. The signs along the roads

For [the twelve signs](places-step-3.md#signs-and-the-walk-back--3a3-3b-3l-3m). Two of them, at (682,421) and (1107,421), keep their text [from step 2](words-step-1.md#the-signposts-at-the-borders-of-the-long-meadow-step-2). As there: a sign says something true about what lies ahead and leaves the rest to you. No two say the same, or Dot's *What does it say?* would be dull.

| Key | Text | Feet | What is true about it |
|---|---|---|---|
| `sign.to_orchard` | GROUND PAST ITS BEST | (471,421) | The Bad Orchard: soft patches give way under you after a second |
| `sign.to_big_green` | IT GROWS ON YOU | (1346,421) | The Big Green |
| `sign.to_buried_town` | NO STANDING | (1654,421) | The Leaf Deep: stop, and you sink |
| `sign.to_shore` | TIDE MAY BE LATE | (1864,421) | The far Shore is dry until step 4a brings the water. True before and after |
| `sign.to_shrine_bow` | PLEASE BOW | (414,251) | Bow to the Kneeler, and it lets you pass |
| `sign.to_shrine_ray` | FALL AT YOUR LEISURE | (1372,141) | In the ray everything falls at half speed |
| `sign.to_caps_head` | MIND YOUR HEAD | (332,191) | Caps throw you up |
| `sign.to_caps_feet` | FEET FIRST | (1510,191) | The same: you must land on one |
| `sign.to_wheelhouse` | OILED THIS MORNING | (907,351) | The Oiler lives in the Wheelhouse |
| `sign.to_city` | THE CLOCK IS STILL WRONG | (1105,351) | The way back into the City |

Mirrored Worlds mirror the arrow, never the text. Each is one line of at most 24 letters.

## 7. Traps

For [the six devices](step-3-numbers.md#3c--six-devices). None of them had words. The four changed ones (spring plate, hour weight, steam valve, popper mine) are written after the changes of 2026-12-26.

| Key | Name | `.card` | `.more` |
|---|---|---|---|
| `item.pin_organ` | Pin organ | The red key turns, then five pins fly out in a row. | Tie it to a trip thread, and it waits for that instead. |
| `item.trip_thread` | Trip thread | Tie it to a trap. Whoever crosses it sets the trap off. | Straight across or up. Its ends are at most 16 Blocks apart. |
| `item.spring_plate` | Spring plate | It throws you 8 Blocks up, or 10 to the side. No harm done. | Jump, dash or use your thread to end the flight sideways. |
| `item.hour_weight` | Hour weight | Its chain rattles. It falls, then rolls 20 Blocks at most. | It breaks no Block. A wall stops it, and there it lies. |
| `item.steam_valve` | Steam valve | It whistles, then steams. It hurts and pushes you 6 Blocks. | You are wet afterwards. It starts again by itself. |
| `item.popper_mine` | Popper mine | The fuse burns, then it bursts. It breaks earth and stone. | It works once. Hard rock and what you built stay whole. |

| Key | Text | When |
|---|---|---|
| `trap.thread_end` | The end of your thread sets it off. So you can stand back. | On the card of the four, under `.more`. Not on the pin organ yet. From `3C.2b` on also there, but only while it is not tied: a tied one waits for its trip thread alone |
| `trap.all` | It hurts Mobs, you and your friends alike. | On the cards of pin organ, hour weight, steam valve and popper mine |
| `help.trap_glint` | Something glints. Look before you step | First time a trap glints in your picture, without a button |
| `help.trap_thread` | Set it off with your thread | One of the four is in reach of your thread, until you did it once. From `3C.2b` on also a pin organ that is not tied. With the button of the Tether |
| `help.trap_fly` | Jump or dash to stop flying | First time a spring plate throws you to the side. With the button for Jump. Your thread ends the flight too: that stands on the card, for this line has one button and seven words |

**Two things to know when building:** the end of a Tether counts within half a Block of the mark, and a thread that only passes through sets off nothing but a trip thread. The words promise no more than that. No line says how far the glint reaches.

### When a trap cannot be placed or picked up

The rules are settled in [the Game Designer's review](review-words-step-3.md#2-settled-rules-when-a-trap-cannot-be-placed-or-picked-up-3c2b-and-writer), for `3C.2b`. Only whoever tried it sees the line, and nothing is lost. The order there decides which line comes if two fit.

| Key | Text | When |
|---|---|---|
| `refuse.trap_ground` | It needs a firm Block right under it. | A trap that stands. A level trip thread needs one under each end, an upright one under its lower end |
| `refuse.trap_ceiling` | It needs a firm Block right above it. | The hour weight |
| `refuse.thread_shape` | Straight across or up only, and 1 to 16 Blocks apart. | The trip thread is slanting, too long, or has both ends in one place |
| `refuse.thread_tie` | There is nothing here to tie it to. | You tie a trip thread to an empty Spot or to something that cannot wait for it |
| `refuse.trap_busy` | Only from its quiet side, and only when it is still. | You take it up with the hammer while it warns or fires, or from where it would hit you |

Reused from [step 1](words-step-1.md#8-why-something-does-not-work): `refuse.ghost`, `refuse.not_arrived`, `refuse.no_more`, `refuse.changed`, `refuse.too_far`, `refuse.protected`, `refuse.taken`; from [step 2](words-step-2.md) `refuse.protected.stall`. A full bag is no reason: the trap falls to the ground as a thing.

Tying has its own line because `refuse.cannot_be_placed`, *You cannot place this*, would be wrong there: the thread is placed already.

## 8. Metal

`next-playtest` already has these two Items without words.

| Key | Name | `.card` |
|---|---|---|
| `item.cold_iron_bar` | Cold iron | Melted from hard ore, deep down or under the snow. |
| `station.forge_3` | Forge 3 | It also melts cold iron, and makes weapons stronger still. |

## 9. The Wheelhouse and the rooms along the street

For [ticket 3c](ticket-wheelhouse.md). A line comes with its slice, not before.

| Key | Name | `.card` |
|---|---|---|
| `item.oil` | Oil | From an Oiler. Slippery, and it burns. For later. |
| `item.cog` | Cog | From a Stilt Wheel. For later. |
| `item.spring` | Spring | From a Stilt Wheel, with luck. For later. |
| `item.pipe_brick` | Pipe brick | The walls of the Wheelhouse are made of it. |
| `item.marble` | Marble | From the floor of a ballroom. Too hard for a poor pick. |

`item.gem` is in [step 2](words-step-2.md), and its card now names the Chime Mite.

| Key | Name | `.card` |
|---|---|---|
| `mob.oiler` | Oiler | It leaves oil behind it. Mobs slip on it, and it burns. |
| `mob.stilt_wheel` | Stilt Wheel | It stamps three times, then it is tired. Now! |
| `mob.chime_mite` | Chime Mite | Hit one and the others leap to the sound. Step aside. |

| Key | Name |
|---|---|
| `object.crystal` | Crystal |
| `object.chandelier` | Chandelier |
| `object.music_box` | Music box |
| `place.wheelhouse` | The Wheelhouse |
| `place.sunk_ballroom` | The Sunk Ballroom |
| `place.glass_cave` | The Glass Cave |

| Key | Text | When |
|---|---|---|
| `help.ride` | Hold your thread on it to ride | First time a Stilt Wheel is tired within reach of your thread. With the button of the Tether |
| `help.music_on` | Play the music | At the music box while it is still. With the button for Interact |
| `help.music_off` | Stop the music | The same while it plays |

## 10. What is measured, and what is open

- **Measured** at the sizes in the drawings, in Segoe UI, Arial and Verdana: the reworded lines on the map, on the street, on the Shelf, at Dot's and in the help line fit one line each. In Verdana **and** a third longer the longest of them take two, such as `map.travel_timeout`, `drink.wait`, `shop.changed` and `wish.needs`. For the travel reasons I took the place of the help line, 676 wide, as no drawing shows them. The cards of the traps are within 60 letters, but not measured.
- **The names of the traps** are for Marketing to search: *Pin organ, Hour weight, Popper mine.* *Steam valve, Trip thread* and *Spring plate* are plain words. So are the signs, but *Mind your head* and *No standing* are meant to sound like any street.
- **The game's own type** is not chosen. Measure again then.
- **The lines about placing traps** fit one line at 840 wide. In Verdana and a third longer the two longest take two.
