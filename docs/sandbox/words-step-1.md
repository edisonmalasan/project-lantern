# The words of step 1

Written 2026-12-24 by the Writer (AI) for tickets [#38 to #56](https://github.com/edisonmalasan/project-lantern/issues/37). Every text a player reads in [step 1](roadmap.md#step-1-in-tickets), each with a key. The names come from [our words](words-and-story.md), the numbers from [the crafting sheet](crafting-and-home.md) and [the first nine weapons](first-weapons.md). **On paper only: nobody has seen these lines on a screen.** The words of steps 3 to 8 stand in [a sheet of their own](words-later.md).

## How to use it

- **Code says the key, never the text.** So a word is changed in one place, and other languages can come later.
- **At most 60 characters**, counted with the longest thing that can stand in the brackets: 16 letters for a player's name, 24 for a World, 22 for an item, 4 figures for a number. Longer messages are two lines with two keys: what happened, and `.do`, what to do about it.
- **`{name}`** is filled in by the game. No text uses the same bracket twice. For one and for many there are two keys: `.one` has no number in it.
- **A thing has up to four keys:** `item.lamp` is its name, `item.lamp.card` the line on its card. Weapons also have `.trick` and `.thread`.
- **Help lines** begin with what to do, because the button's picture stands in front of them, as today. Never write a button's name into a text: players may change buttons later.
- **A refusal is not a scolding.** It is short, says the reason, and says what helps if something helps. The broken frame and the sound come every time. **The words come once, and again only after 5 seconds or for another reason**, or a player who digs along a wall reads the same line forty times (a suggestion).

## 1. Blocks

The name of the Block and of the item in the bag is the same. The word behind the key is the name in `BlockKind`.

| Key | Name | `.card` | Code |
|---|---|---|---|
| `block.stone` | Stone | Firm. Your thread holds on it. | Stone |
| `block.rubble` | Rubble | Loose stones. No thread holds on them. | Rubble |
| `block.silt` | Silt | Soft, dark mud. No thread holds on it. | Silt |
| `block.meadow_soil` | Meadow soil | Earth from the meadow. Your thread holds on it. | MeadowSoil |
| `block.timber` | Timber | Wood from beams and street trees. Your thread holds on it. | Timber |
| `block.brass_ore` | Brass ore | Two of these make one brass bar at a forge. | BrassOre |
| `block.hard_stone` | Hard stone | Too hard for your first pick. The Bell pick opens it. | HardStone |
| `block.cold_iron_ore` | Cold iron ore | Metal for later. It lies in hard stone. | ColdIronOre |
| `block.frame` | Old wall | Nobody can dig this. | Frame |
| `block.brick` | Brick | A nicer wall. | – |
| `block.glass` | Glass | For windows, bottles and lamps. | – |
| `block.platform` | Platform | Stand on it. Hold down to drop through. | – |

**A second line on the card of Brass ore,** while a weapon in your bag can still be made better with brass (Trial, [slice 3](ticket-first-two-hours.md)):

| Key | Text |
|---|---|
| `block.brass_ore.upgrade` | One weapon upgrade takes {bars} bars. That's {ore} ore. |

## 2. Things you place

| Key | Name | `.card` |
|---|---|---|
| `item.lamp` | Lamp | Lights 12 Blocks around it. No new Mobs come there. |
| `item.lamp_post` | Lamp post | A light, and a hook for your thread. |
| `item.paper_lantern` | Paper lantern | A soft light that hangs from the ceiling. |
| `item.pearl_lamp` | Pearl lamp | Its light reaches half as far again as a lamp's. |
| `item.hook` | Hook | Your thread holds on it. Put it where you want to swing. |
| `item.chest` | Chest | It has 40 places. Your friends can open it too. |
| `item.door` | Door | Keeps Mobs out. |
| `item.table` | Table | For a room that feels like home. |
| `item.chair` | Chair | Sit down. You have earned it. |
| `item.bed` | Bed | Touch it, and you wake here after a fall. |
| `item.practice_dummy` | Practice dummy | Hit it to see how strong you are. It does not mind. |
| `item.dinner_bell` | Dinner bell | Ring it, and more Mobs come for 5 minutes. Even to lamps. |

### Stations

| Key | Name | `.card` |
|---|---|---|
| `station.hand` | By hand | You can make this anywhere. |
| `station.workbench` | Workbench | Make weapons, lamps, chests and furniture here. |
| `station.forge_2` | Forge 2 | Make metal, glass and tools here. Make weapons stronger. |

## 3. Materials

| Key | Name | `.card` |
|---|---|---|
| `item.scrap` | Scrap | Bits of old metal. Trundlers drop it. |
| `item.brass_bar` | Brass bar | The first good metal. |
| `item.lamp_oil` | Lamp oil | Lamps need it. Look in pots. |
| `item.lampcap` | Lampcap | A mushroom that glows. |
| `item.candle_wax` | Candle wax | From pots, or from three lampcaps. |
| `item.bed_spring` | Bed spring | From old beds in empty houses. It still goes boing. |
| `item.flat_stone` | Flat stone | Good for throwing. Look in dry streams. |
| `item.felt` | Felt | Soft cloth from a Trundler's wheels. |
| `item.snipper_iron` | Snipper iron | Sharp metal from a Wick Snipper. |
| `item.thread_wax` | Thread wax | Keeps thread strong. Wick Snippers drop it. |
| `item.lead_pipe` | Lead pipe | A piece of a Downpipe. Still a bit wet. |
| `item.silt_pearl` | Silt pearl | It shines in the dark. Silt Divers drop it. |
| `item.paper_wing` | Paper wing | From a Moth Lamp's paper moths. Light as air. |
| `item.button` | Button | A Button Thief lost it. Fair is fair. |
| `item.glowbud` | Glowbud | A flower that opens near lit lamps. For later. |
| `item.siltweed` | Siltweed | A plant from the Sunk City. For later. |
| `item.seed` | Seed | Keep it. One day you will have a garden. |
| `item.keepsake` | Keepsake | Somebody loved this once. Keep it for later. |
| `item.bell_bronze` | Bell bronze | Metal from Old Hush. It still hums. |
| `item.clapper_leather` | Clapper leather | Soft leather from inside a bell. For later. |

## 4. Tools and small things

| Key | Name | `.card` |
|---|---|---|
| `item.scrap_pick` | Scrap pick | Digs stone, timber and brass ore. Power 1. |
| `item.bell_pick` | Bell pick | Digs faster, and opens hard stone. Power 3. |
| `item.axe` | Axe | Cuts trees and beams. |
| `item.hammer` | Hammer | Takes down what you built. |
| `item.snipper_axe` | Snipper axe | Cuts twice as fast. |
| `item.snipper_hammer` | Snipper hammer | Works twice as fast. |
| `item.popper` | Popper | Put it down, step back, light it with your thread. Bang. |
| `item.rope_shot` | Rope shot | For Shot weapons. Ties a Mob to the wall. |
| `item.spare_flame` | Spare flame | You have more health now, for good. |

## 5. The nine weapons

**`.thread` is shown only when that part is built.** For two of the nine it still belongs to version 2; the rules have the other seven.

| Key | Name | `.card` | `.trick` | `.thread` |
|---|---|---|---|---|
| `item.stray_hand` | Stray Hand | The hand of a big clock. It misses its clock. | Hit in time with the ticks. The third hit reaches further. | On your thread: it hits all around you. |
| `item.springbow` | Springbow | A small bow with a bed spring. Boing. | Hold until the third click for the strongest shot. | On your thread: your speed makes the shot fly further. |
| `item.pocket_candle` | Pocket Candle | Throws small flames. | Hold: a flame sticks to a wall. Hit it, and it jumps. | On your thread: the flame runs to the other end. |
| `item.street_lamp` | Street Lamp | A whole lamp post. Slow, and very heavy. | Keep holding: it stays in the ground, a light and a hook. | Swing from it. Your friends can too. |
| `item.nine_skips` | Nine Skips | A flat stone. Each skip makes it hit harder. | Hit it back. A friend can hit it back to you. | Tap your thread on the stone to catch it. (2) |
| `item.low_note` | Low Note | One deep note that goes through the ground. | Listen: an empty place behind a wall answers. | On your thread: it hits at the other end. |
| `item.grumpy_box` | Grumpy Box | Put it down. It hits Mobs that come too near. | Stand on its lid, wait for the tune, and fly. | Pull a friend onto the lid. They will thank you. Later. |
| `item.doorknocker` | Doorknocker | Fast and short. Old Hush's own. | Three knocks open a door: then all hits hurt more. | Pull a friend in: that counts as the third knock. (2) |
| `item.walking_kettle` | Walking Kettle | It runs beside you and bumps into Mobs. | When it whistles, kick it. | Tap your thread on it, and it flies to you. |

(2) is a note for the programmers, not part of the text.

| Key | Text | Where |
|---|---|---|
| `class.steel` | Steel | Card |
| `class.shot` | Shot | Card |
| `class.spark` | Spark | Card |
| `class.flock` | Flock | Card |
| `class.steel.card` | You hit from close by. | Card |
| `class.shot.card` | You hit from far away. | Card |
| `class.spark.card` | You use fire, sound and Light. | Card |
| `class.flock.card` | Somebody small fights beside you. | Card |
| `card.big_spark` | Big Spark: costs 3 Light. | Card of a Spark weapon |
| `effect.burning` | Burning | Beside your health, and over a Mob |
| `effect.open` | Open | Over what the third knock opened |

## 6. The six Mobs

The name is read in a ping. **The line is for the notebook of step 4.** In step 1 nothing shows it, so it need not be built yet.

| Key | Name | `.card` |
|---|---|---|
| `mob.trundler` | Trundler | A cart that cannot stop. Jump over it, or show it a wall. |
| `mob.wick_snipper` | Wick Snipper | Walking scissors. It wants your thread, not you. |
| `mob.downpipe` | Downpipe | It spits from old pipes. Close the pipes, all but one. |
| `mob.silt_diver` | Silt Diver | It hears you dig. When the bubbles stop, move! |
| `mob.moth_lamp` | Moth Lamp | Its moths fly to the brightest light. Put a lamp down. |
| `mob.button_thief` | Button Thief | It takes something and runs. Catch it with your thread. |
| `mob.old_hush` | Old Hush | A bell that wants everybody to be quiet. |

## 7. Rarity and an item's card

| Key | Name | `.card` |
|---|---|---|
| `rarity.quiet` | Quiet | It works well. |
| `rarity.ticking` | Ticking | It has a trick of its own. |
| `rarity.chiming` | Chiming | Its trick grows while you use it. |
| `rarity.striking` | Striking | It uses the place around you. |
| `rarity.midnight` | Midnight | It breaks one rule of the game. |
| `rarity.past_midnight` | Past Midnight | Everybody will see it. |

Step 1 has only Quiet and Ticking. The other four are here so that all six keys exist from the start.

| Key | Text |
|---|---|
| `card.rarity` | Rarity {number} of 6: {rarity} |
| `card.class_stage` | {class} weapon, stage {number} |
| `card.hits` | Hits for {number} |
| `card.speed` | {number} a second |
| `card.more` | more than your {item} ({number}) |
| `card.less` | less than your {item} ({number}) |
| `card.faster` | faster than your {item} ({number}) |
| `card.slower` | slower than your {item} ({number}) |
| `card.same` | the same as your {item} |
| `card.trick` | Trick: |
| `card.thread` | Thread: |
| `card.power` | Power {number} |
| `card.favourite` | Favourite: it is never crafted with, stored or thrown away. |

## 8. Why something does not work

### Digging and placing

| Key | Text | Code (`Refusal`) |
|---|---|---|
| – | *No words* | None, NothingThere, AlreadyAnswered |
| `refuse.too_far` | Too far away. | TooFar |
| `refuse.protected` | This has to stay. | Protected, if neither line below fits |
| `refuse.protected.wall` | Nobody can dig these walls. | Protected: the Block is Frame |
| `refuse.protected.under` | Something stands on it. Take that away first. | Protected: under a chest and the like |
| `refuse.pick_too_weak` | Too hard. This needs a pick with power {number}. | PickTooWeak |
| `refuse.tool_weak` | You need a stronger tool. | PickTooWeak, if tool or power is not known |
| `refuse.taken` | Something is there already. | Taken |
| `refuse.nothing_to_hold_on` | It needs a Block beside it, or a wall behind it. | NothingToHoldOn |
| `refuse.somebody_there` | Somebody stands there. | SomebodyThere |
| `refuse.cannot_be_placed` | You cannot place this. | CannotBePlaced |
| `refuse.changed` | A friend was faster. | Changed |
| `refuse.no_more` | You have no more of these. | Your own PC knows |
| `refuse.ghost` | A Ghost cannot dig or build. | Your own PC knows |
| `refuse.chest_not_empty` | This chest is not empty. | For #45 |
| `refuse.first_lamp` | The first lamp always stays. | For #47 |
| `refuse.not_arrived` | This part of the World is still coming. | For #39 |

### Thread, bag, chests and making things

| Key | Text |
|---|---|
| `refuse.thread_loose` | Too loose. Your thread slips off. |
| `refuse.thread_hold` | Your thread cannot hold here. |
| `refuse.thread_covered` | Something is in your thread's way. |
| `refuse.taken_already` | You already took yours. |
| `refuse.flame_limit` | You have all the spare flames you can use. |
| `refuse.bag_full` | Your bag is full. |
| `refuse.chest_full` | This chest is full. |
| `refuse.chest_taken` | A friend already took it. |
| `refuse.chest_far` | You walked away from the chest. |
| `refuse.nothing_nearby` | No chest near you has a place for these things. |
| `refuse.favourite` | This is a favourite. Take the mark off first. |
| `refuse.make_missing` | You need {number} more {item}. |
| `refuse.make_none` | no {item} |
| `refuse.make_station` | You need this near you: {item}. |
| `refuse.make_faster` | A friend used it first. Nothing was lost. |
| `refuse.stage_forge` | This forge cannot make it any stronger. |
| `refuse.no_light` | You need {number} Light. Hit something to get more. |
| `refuse.health_full` | You are not hurt. |
| `refuse.no_room` | There is no room for it here. |
| `refuse.lamp_ground` | It needs firm ground, and room above. |
| `refuse.boss_awake` | Not while a boss is awake. |
| `refuse.just_hit` | Not yet. Something has just hit you. |

`refuse.thread_hold` is also the line when the Host only says `HoldsNoThread`: that can mean several things, and this is true of all of them. `refuse.taken_already` must never become "A friend was faster": the thing is still there for the others.

`refuse.make_none` stands in the list beside a recipe ("no candle wax"), so it begins with a small letter.

## 9. Help lines

The button's picture stands in front: **[E]** *Open the chest*. At most seven words, as today. Those with *today* are in `HudText` already and keep their words.

| Key | Text | When |
|---|---|---|
| `help.jump` | Jump | *today* |
| `help.dash` | Dash | *today* |
| `help.swing` | Hold to swing | *today* |
| `help.heal` | Hold to heal | *today* |
| `help.shove` | Attack to shove | *today* |
| `help.revive` | Stand close to revive your friend | *today* |
| `help.free_friend` | Tap to free your friend | *today* |
| `help.hold_open` | Hold to keep it open | *today* |
| `help.dig` | Hold to dig | First time a pick points at a Block |
| `help.place` | Hold to place | First time a Block is in your hand |
| `help.build_mode` | Build exactly, Block by Block | First time you place ten Blocks |
| `help.quick_bar` | Choose what is in your hand | First new thing in the bag |
| `help.swap` | Back to your weapon | A Mob comes and a tool is in your hand |
| `help.bag` | Open your bag | First thing you pick up |
| `help.open_chest` | Open the chest | Near a chest |
| `help.use_station` | Make something here | Near a station |
| `help.store_nearby` | Hold to fill the chests near you | First full row in the bag |
| `help.light_lamp` | Touch it, and you wake here | Near a lamp that is not your last one |
| `help.bed` | Touch it, and you wake here | Near a bed |
| `help.sit` | Sit down | Near a chair |
| `help.door` | Open the door | Near a door |
| `help.take` | Take it | Near a found weapon or a spare flame |
| `help.pull_lamp` | Attack to pull the lamp out | Near your planted Street Lamp |
| `help.light_popper` | Light it with your thread | A Popper lies near you |
| `help.last_lamp` | Hold to go to your last lamp | You seem stuck: a minute in a small hole (a suggestion) |
| `help.last_lamp_filling` | Going to your last lamp... | While the ring fills |
| `help.ping` | Show your friend something | First time a friend is out of view |

## 10. Bag, chest and making things

| Key | Text | Key | Text |
|---|---|---|---|
| `bag.title` | Bag | `craft.title` | Craft |
| `bag.quick_bar` | In the quick bar | `craft.at` | At: {item} |
| `bag.all` | All | `craft.search` | Search |
| `bag.weapons` | Weapons | `craft.can_now` | Only what I can make now |
| `bag.blocks` | Blocks | `craft.from_chests` | Take from {number} chests near you |
| `bag.materials` | Materials | `craft.make_number` | make {number} |
| `bag.potions` | Potions | `craft.make` | Make 1 |
| `bag.other` | Other | `craft.make_more` | Hold to make more |
| `bag.tools` | Tools | `craft.have_of` | {have} of {need} |
| `bag.sort` | Sort | `craft.in_bag` | bag |
| `bag.store_nearby` | Into chests near you | `craft.in_chest` | chest |
| `bag.throw_away` | Throw away | `craft.you_have` | You have {number} already |
| `bag.favourite` | Favourite | `craft.empty` | Nothing yet. Pick up some things first. |
| `bag.half` | Take half | `craft.uses` | What can this become? |
| `bag.empty` | Empty. Go and find something! | `craft.upgrade` | Make a weapon stronger |
| `chest.title` | Chest | `craft.upgrade_from_to` | It hits for {before} now, and {after} after. |
| `chest.found` | Yours only. Each friend finds their own. | `craft.done` | Made: {item} |
| `chest.add` | Add to what is here | `pickup.line` | + {number} {item} |
| `chest.put_all` | Put all in | `pickup.stored` | {number} {item} into the chest |
| `chest.take_all` | Take all | `bag.throw_sure` | Throw this away for good? |
| `chest.not_for_craft` | Do not use for crafting | `bag.throw_yes` | Hold to throw it away |

**The card of a favourite,** added 2026-12-24. New keys only; nothing above has changed.

| Key | Text | When |
|---|---|---|
| `bag.favourite.card` | Never sold, never stored, never used to make things. | You mark a thing, or look at a marked one |
| `bag.favourite.card.do` | You can still place it, eat it or throw it. | Under it |
| `bag.favourite.off` | Take the mark off | In place of `bag.favourite`, if it has the mark |

"Stored" is said of chests here, as in `pickup.stored`. "Throw" is throwing from the hand; throwing *away* is refused with `refuse.favourite`.

## 11. Who are you, and where to?

| Key | Text |
|---|---|
| `menu.play` | Play |
| `menu.join` | Join a friend |
| `menu.play_world` | Play your World |
| `menu.back` | Back |
| `menu.cancel` | Cancel |
| `who.title` | Who are you? |
| `who.new` | New character |
| `who.lamp` | Lamp |
| `who.flame` | Flame |
| `who.name` | Name |
| `who.surprise` | Surprise me |
| `who.done` | Done |
| `who.line` | Played: {played} |
| `who.line.health` | Health {health}   Light {light} |
| `who.first` | You have no character yet. Make one. It takes a minute. |
| `who.name_empty` | Type a name first, or take this one. |
| `who.name_taken` | You already have a character with this name. |
| `who.colour_taken` | {name} has this colour too. Take another for now. |
| `lamp.round` | Round |
| `lamp.tall` | Tall |
| `lamp.wide` | Wide |
| `lamp.hood` | Hood |
| `flame.gold` | Gold |
| `flame.green` | Green |
| `flame.white` | White |
| `flame.blue` | Blue |
| `where.title` | Where to? |
| `where.new` | New World |
| `where.name` | Name |
| `where.seed` | Seed |
| `where.seed_chance` | by chance |
| `where.seed.card` | The same seed makes the same World. |
| `where.make` | Make this World |
| `where.making` | Making your World. This takes about 20 seconds. |
| `where.made_failed` | This World did not work out. |
| `where.made_failed.do` | Try again, or choose another seed. |
| `where.line` | {played}, last played {when} |
| `where.small` | Small |
| `where.medium` | Medium |
| `where.large` | Large |
| `where.beaten` | Beaten: {boss} |
| `where.lamps` | Lamps lit: {number} |
| `where.first` | You have no World yet. Make one. |
| `where.play` | Play |
| `where.play_invite` | Play and invite |
| `played.less` | less than an hour |
| `played.one` | one hour |
| `played.many` | {number} hours |
| `when.today` | today |
| `when.yesterday` | yesterday |
| `when.days` | {number} days ago |
| `delete.hold` | Hold to delete |
| `delete.kept` | Deleted. You can get it back for 30 days. |
| `delete.list` | Deleted not long ago |
| `delete.back` | Get it back |

`menu.play_world` stands on the start screen only while `menu.play` still starts the fight with the Bell.

**The two lists in step 1** ([how they look](screens-two.md#choosing-a-character-and-a-world-in-step-1)):

- `{played}` is one of the three `played` lines, `{when}` one of the three `when` lines.
- `who.line.health` waits until health and Light are saved. Until then it is left out.
- `where.beaten` and `where.lamps` wait in the same way.
- Why something cannot be opened: the `load` lines in section 12. If the name can be read, the reason stands under it in place of `who.line` or `where.line`. If not, the reason stands where the name would be, with its `.do` under it.

**Names the game suggests.** Characters: *Wick, Reed, Tallow, Glim, Moss, Fern, Tinder, Pip, Ember, Clove, Bramble, Dusk*. Worlds: *Crooked Chimney, Button Row, Lamp End, Odd Street, Kettle Lane, Long Stairs, Tin Roof Hill, Candle Corner, Left Shoe Lane, Nine Doors, Slow Street, Sleepy Square*. They are names, not texts: no keys.

## 12. Saving, loading and joining

| Key | Text |
|---|---|
| `save.saving` | Saving... |
| `save.saved` | Saved. |
| `save.failed` | This could not be saved. Is your disk full? |
| `save.failed.do` | Your last save is safe. We try again in a moment. |
| `save.retry_leave.do` | Nothing is lost yet. Free some space, then try again. |
| `save.ended.do` | What you did since the last save may be lost. |
| `save.elsewhere` | Another copy of the game has saved this in the meantime. |
| `save.elsewhere.do` | That save stays. What you did here cannot be saved. |
| `load.loading` | Opening your World... |
| `load.failed` | Your World or your character could not be opened. |
| `load.failed.do` | Try again. If that does not help, restart your PC. |
| `load.world_newer` | This World is newer than your game. |
| `load.character_newer` | This character is newer than your game. |
| `load.newer.do` | Update the game. Nothing was changed. |
| `load.world_spare` | This World's file was damaged. |
| `load.character_spare` | This character's file was damaged. |
| `load.spare.do` | We opened the last good one, from {when}. |
| `load.none_good` | This file is damaged, and no good copy is left. |
| `load.none_good.do` | We kept the file. |
| `load.in_use` | This World is already open in another game. |
| `load.character_in_use` | This character is already open in another game. |
| `load.in_use.do` | Close it there, then try again. |
| `join.joining` | Going to your friend... |
| `join.arriving` | The World is coming. One moment. |
| `join.version` | Your game and your friend's are different versions. |
| `join.version.do` | Update both games, then join again. |
| `join.already_here` | This character is already in that World. |
| `join.already_here.do` | Wait a moment, then try again. Is it open on another PC? |
| `join.unreadable` | Your friend's game cannot read this character. |
| `join.unreadable.do` | It is safe with you. Update both games, then join again. |
| `join.newer` | Your friend has a newer game than you. |
| `join.newer.do` | Update your game, then join again. |
| `join.older` | Your friend has an older game than you. |
| `join.older.do` | Ask them to update, then join again. |
| `join.full` | This game is full. |
| `join.full.do` | {number} can play here at the same time. |
| `join.no_answer` | No game answered. |
| `join.no_answer.do` | Check the address, and that your friend is playing. |
| `join.bad_address` | This address does not work. |
| `join.bad_address.do` | Check how it is written. |
| `join.steam_no_answer` | Steam could not find your friend's game. |
| `join.steam_no_answer.do` | Are they still playing? Ask for a new invitation. |
| `join.other_game` | That invitation is for a different game. |
| `host.failed` | Your game could not start. |
| `host.failed.do` | Is it already open on this PC? |
| `host.steam_failed` | Steam could not start your game. |
| `host.steam_failed.do` | Close Steam and the game, then open them again. |
| `end.host_left` | {name} closed the game. |
| `end.host_left.do` | What you carry is safe with you. |
| `end.host_closed` | Your friend closed the game. |
| `end.lost` | The connection is gone. |
| `end.lost.do` | You can join again. What you carry is safe. |
| `end.steam_closed` | Steam closed, so the game ended. |

**When a save fails,** `save.failed` comes first, and one second line under it says how things stand:

| When | Second line |
|---|---|
| While playing. The game tries again by itself | `save.failed.do` |
| The Host chose Save and leave. The World is still open and everybody is still in it | `save.retry_leave.do` |
| The game is over, for a Host or a Guest | `save.ended.do` |

**`SavedElsewhere` is another matter:** the disk is not full, and trying again does not help. Then `save.elsewhere` and its `.do` take the place of both. It should not happen, for a World that is open is locked (`load.in_use`).

- `pause.leave_anyway` is there only in the second case. It tries to save once more. If that works, nothing is lost and no line is needed.
- `end.host_left.do` and `end.lost.do` promise that what you carry is safe. Show them only when that save is certain, otherwise the first line alone.

**Different versions:** the game knows only that they differ, not which is newer, so `join.version` does not say. `join.newer` and `join.older` wait until it knows. `join.already_here` comes mostly after a lost connection: the Host has not noticed yet that you are gone.

The pause menu and the settings keep their words of today, and so do *Host address*, *Settings* and *Quit* on the start screen. Three of them, about Steam invitations, are longer than 60 and stand on several lines. I left them alone. The other messages in `UiText` are replaced by the lines above. New is only this:

| Key | Text |
|---|---|
| `pause.last_lamp` | Go to my last lamp |
| `pause.leave` | Save and leave |
| `pause.leave_guest` | Leave |
| `pause.leave_anyway` | Leave without saving |

## 13. Friends

| Key | Text | Where |
|---|---|---|
| `friend.joined` | {name} is here. | Everybody |
| `friend.left` | {name} has left. | Everybody |
| `friend.arrow` | {name} | At the screen's edge, first line. For a ping, its word stands here |
| `friend.arrow.far` | {number} Blocks | Second line, for a friend and for a ping |
| `friend.arrow.far.one` | 1 Block | |
| `friend.fell` | {name} fell. | Everybody |
| `friend.up` | {name} is up again. | Everybody |
| `ping.here` | Here | A Block, nothing, a friend, a lamp, a door or a station; also a chest or a thing in the dark |
| `ping.chest` | A chest | A chest |
| `ping.mob` | {mob} | A Mob: its name |
| `ping.item` | {item} | A thing on the ground |
| `ping.come` | Come | Hold and choose |
| `ping.wait` | Wait | Hold and choose |
| `ping.help` | Help | Hold and choose |
| `ping.look` | Look | Hold and choose |
| `ping.too_many` | Give them a moment. | A fourth ping within 5 seconds |

## 14. Falling and getting up

| Key | Text | When |
|---|---|---|
| `fall.alone` | Back to your last lamp... | Alone, during the 3 seconds |
| `fall.skip` | Skip | After 1 second, with the Jump button |
| `fall.ghost_wait` | A friend can get you up. | You are a Ghost, and a friend is near |
| `fall.ghost_lamp` | Hold to go to your last lamp | A Ghost, no boss awake |
| `fall.ghost_far` | Stay near your friend. | A Ghost 20 Blocks away |
| `fall.friends_far` | Your friends are too far away. | You go to your lamp by yourself |
| `fall.lamp_gone` | Your last lamp is gone. You wake at the one before. | It was dug away |
| `lamp.mine` | You wake here now. | You touched a lamp or a bed |

## 15. Places

A place's name shows for two seconds when you come in, never in a fight.

| Key | Text |
|---|---|
| `place.roofline` | The Roofline |
| `place.under_streets` | The Under-streets |
| `place.lampcap_cellar` | Lampcap Cellar |
| `place.lamplighters_room` | Lamplighter's Room |
| `place.belfry` | The Belfry |
| `place.first` | The clock is stopped. We are starting it. |
| `place.edge` | The World ends here. |

The city itself is `place.sunk_city`, *The Sunk City*, with the other lands in [step 2](words-step-2.md). Its two older names, for the streets above and below, are gone.

`place.first` shows once, when a character stands in a World for the first time.

### The signposts at the borders of the Long Meadow (step 2)

One stands [near each border](ticket-meadow.md) and knows which land lies beyond it. It says something true about that land, and leaves the rest to you.

| Key | Text | What is behind it |
|---|---|---|
| `sign.to_whitewood` | BRAKES WON'T HELP | On ice you keep your speed |
| `sign.to_dunes` | HILLS MAY MOVE | Sand slides, and one of the hills is Old Sandglass |

### The Belfry: what Old Hush's place says

| Key | Text | When |
|---|---|---|
| `hush.sign` | QUIET, PLEASE. | On the sign at the door |
| `hush.sign_small` | It has been quiet for a very long time. | Under it, small |
| `hush.door_lamp` | Light it, and you come back here if you fall. | Near the lamp at the door, before the first fight |
| `hush.door_lamp_lit` | {name} lit the lamp at the Belfry. | For everybody |
| `hush.name` | Old Hush | On the boss bar |
| `hush.start` | Jump, then swing up at the Clapper | *today* |
| `hush.first` | Hit the Clapper to wake Old Hush | You stand under it and nobody has hit it |
| `hush.again` | Give {number} lamp oil to wake Old Hush again | After a win |
| `hush.again_missing` | You need {number} lamp oil. | Not enough |
| `hush.woke` | Shhh. | It wakes |
| `hush.leaving` | Old Hush heals if nobody stays. | The last player goes out of the door |
| `hush.reset` | Old Hush is whole again. | It has healed |
| `hush.your_blocks` | Your Blocks are back in your bag. | What broke in the fight |
| `hush.lost.one` | Old Hush was 1 hit from falling. | After a loss |
| `hush.lost` | Old Hush was {number} hits from falling. | 2 to 10 hits |
| `hush.lost.quarter` | Old Hush was a quarter beaten. | More hits than that |
| `hush.lost.half` | Old Hush was half beaten. | |
| `hush.lost.most` | Old Hush was three quarters beaten. | |
| `hush.retry` | Hit the Clapper to try again | Back at the door |
| `hush.rings` | Watch for the gaps in the rings. | Under it, once in a visit: your first loss alone, from the second on, in which a ring hurt you. Trial: [slice 2](ticket-first-two-hours.md) |
| `hush.won` | One o'clock, says the bell. It is wrong, but it is trying. | It is beaten, once |
| `hush.gift` | Old Hush left something for you. | You alone |
| `hush.gift_choose` | Choose one. There is no hurry. | On the two cards |
| `hush.gift_friend` | Your friend chooses their own. | Under the cards |

The lines about what friends did for each other (*A Ghost was revived twice.*) stay as they are in `HudText`.

## 16. What I doubt

*Points 1, 2, 3, 5 and 7 are decided: [decision 45](../decisions.md).* Old Hush offers the Doorknocker or a Low Note, the hammer and its cards wait for step 2, and there is no Water shot before step 4.

1. **The choice of two weapons.** Ticket #50 lets each player choose one of two, but only the Doorknocker belongs to Old Hush in step 1. His other three come in step 2 ([weapons by step](weapons-by-step.md)). Until then one card stands there, or a second one must be named. The Producer decides.
2. **"Old Hush" or "The Bell".** The bar says *The Bell* today. All sheets call the boss Old Hush, so I use that everywhere and say *the Clapper* for the part you hit. `HudText` and its tests change with it.
3. **Water shot.** The crafting sheet lets the Downpipe drop it in the first World, the roadmap brings it in step 4. I left it out.
4. **Hard stone and cold iron** are in the code, but the first World has none ([the World](world.md), section 10). Their words cost nothing and wait.
5. **The hammer** shapes Blocks from step 2 on. What it does in step 1 is not written anywhere clearly, so its card is careful.
6. **"Silt" and "Rubble"** may be new words for some players. The cards explain both in the first two words.
7. **Letters for a name.** I counted with 16 for a player and 24 for a World. No sheet sets a limit yet.
8. **Send it to us.** `load.none_good.do` needs a place to send it. Until there is one, leave the second sentence out.
9. **The four free lines on found things** (a suitcase, a shopping list) are in [our words](words-and-story.md#how-it-is-told). No ticket of step 1 puts such things into the World.
