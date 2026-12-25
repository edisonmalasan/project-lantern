# The words of the later steps

Written 2026-12-24 by the Writer (AI). It goes on from [the words of step 1](words-step-1.md) and keeps [its rules](words-step-1.md#how-to-use-it): code says the key, never the text; at most 60 characters with the longest thing in the brackets; `.do` is the second line, what to do about it. **On paper only: nobody has seen these lines on a screen.**

Counted here as well: 22 letters for a `{place}`, 24 for a `{pack}`, a `{file}`, a `{column}` or a `{reason}`, 16 for `{keeper}`, who is a player.

## 1. An older World in a newer game (step 3)

For [when a newer game opens an older World](first-world-maker.md#9-when-a-newer-game-opens-an-older-world). It shows once when the World opens, and stays on the World's card.

| Key | Text | When |
|---|---|---|
| `world.updated` | Your World has grown. | The heading, if something was built |
| `world.built` | New here: {place} | One line for each place built |
| `world.built.crates` | What stood there is in crates at the start lamp. | Only if there was something |
| `world.older` | This World is older than some places: | The names stand below it, one to a line |
| `world.older.only_new` | You find them only in a new World. | Under the names |
| `world.older.elsewhere` | What they hold turns up in other chests. | Under that |
| `world.older.enough` | Nothing you need is missing here. | Under that, always |
| `world.moved_you` | Something was built where you stood. | A player who stood or logged out there |
| `world.moved_you.do` | You are at the start lamp now. | |
| `lamp.built_over` | Something was built where your last lamp stood. | Their wake lamp was there |
| `lamp.built_over.do` | You wake at the start lamp now. | |
| `item.moving_crate` | Moving crate | |
| `item.moving_crate.card` | It goes away when it is empty. | |
| `crate.of_player` | Things of {name} | The label: what was in that player's chest |
| `crate.of_place` | From here: {place} | The label: Blocks, furniture and the rest |
| `refuse.crate_not_empty` | This crate is not empty. | Somebody tries to break it |

"New here:" and "From here:" stand before the name, and no sentence is built around it. "The Sea Gate" is one thing and "the Drifting Roofs" are many, so "has been built" would be wrong half the time, and worse in other languages.

## 2. The way to a friend's game (step 4)

For [finding a game](screens-two.md#finding-a-game-friends-and-servers-friends-step-4-servers-step-8b) and [how playing together works](screens-two.md#decided-how-playing-together-works).

| Key | Text | When |
|---|---|---|
| `way.title` | Connection | Over the word and its bars |
| `way.good` | good | Under 80 ms |
| `way.good.card` | You will hardly notice how far apart you are. | |
| `way.slow` | slow | Under 160 ms |
| `way.slow.card` | You see what friends do a little late. | |
| `way.poor` | poor | Above |
| `way.poor.card` | You can play, but fights will be hard. | |
| `way.unknown` | -- | Not known yet |
| `way.unknown.card` | We cannot tell yet. | |
| `join.hidden` | {name} is playing | The Host hides the World's name |
| `join.places` | {number} places free | |
| `join.places.one` | 1 place free | |
| `host.hide_world` | Hide my World's name | A switch in "Together" |
| `host.hide_world.card` | Friends still see what may stop them from joining. | |
| `watch.coming` | The ground around {name} is coming. | Watching goes to another friend |

## 3. Sending somebody away (step 4)

| Key | Text | When |
|---|---|---|
| `away.title` | Send {name} away? | |
| `away.once` | Send away | |
| `away.once.card` | They can join again. | |
| `away.always` | Send away and do not let in again | |
| `away.always.card` | This World stays closed to them. | With Steam |
| `away.no_steam` | This lasts until you close the game. | Without Steam, instead of the card above |
| `away.no_steam.why` | Without Steam we cannot be sure who somebody is. | Under it |
| `away.done` | You sent {name} away. | |
| `away.list` | Not let in | The list, by name |
| `away.list.empty` | Nobody. | |
| `away.let_in` | Let in again | On the list, beside each name |
| `end.sent_away` | {name} sent you out of this game. | The one who has to go. The name is the Host's |
| `end.sent_away.do` | What you carry is safe with you. | |
| `join.not_let_in` | You cannot join this World. | They try again |
| `join.not_let_in.do` | Only its Host can change that. | |

The last two say no reason and blame nobody. A quarrel between friends is not ours to explain.

## 4. A server and its three words (step 8b)

| Key | Text | When |
|---|---|---|
| `server.words` | Its words | Where the three words stand |
| `server.words.ask` | What are the three words of this server? | At the door, the first time |
| `server.words.ask.do` | {keeper} keeps this server and knows them. | |
| `server.words.once` | You are asked only once. | |
| `server.words.wrong` | These are not its words. | |
| `server.words.wrong.do` | Ask {keeper}. They may have changed. | |
| `server.words.show` | Show the words | The eye beside the dots |
| `server.words.hide` | Hide the words | |
| `server.words.change` | Choose new words | For the keeper |
| `server.not_found` | not found: ask {keeper} | In the list |
| `server.not_found.card` | It is off, or it was started again. | |
| `server.kept_by` | kept by {keeper} | |
| `server.not_let_in.do` | Only {keeper} can change that. | Instead of `join.not_let_in.do` |

## 5. Rule packs (step 8b)

For [rule packs](filling-gaps.md#how-both-kinds-of-packs-are-built-step-8b). What stops you is said before you press "Join".

| Key | Text | When |
|---|---|---|
| `pack.world` | This World has other rules: {pack} | On its card and before joining |
| `pack.world.hidden` | This World has other rules. | The Host hides the World's name |
| `pack.world.card` | No Firsts here, and a character stays in this World. | |
| `pack.coming` | The rules of this World are coming. | While they are sent |
| `pack.refused` | This World's rules do not work in your game. | A Guest: the check said no |
| `pack.refused.do` | You did not join. Nothing of yours was changed. | |
| `pack.refused.tell` | Tell your friend what stands here: | Over the next two lines |
| `pack.where` | {file}, row {number} | |
| `pack.why` | {column}: {reason} | |
| `pack.why.low` | too low | A `{reason}` |
| `pack.why.high` | too high | |
| `pack.why.missing` | missing | |
| `pack.why.unreadable` | cannot be read | |
| `pack.why.new` | our game does not have it | A new Item, weapon, Mob or Block ([decision 63](../decisions.md)) |
| `pack.why.fixed` | may never be changed | Warnings, danger colours, the 90% limit |
| `pack.too_large` | These rules are too large to send. | Over 1 MB |
| `pack.take_out` | Take this rule pack out | The Host |
| `pack.take_out.card` | This World goes on with our rules, for good. | No other pack can take its place |
| `pack.not_used` | This pack was not used: {pack} | The Host's own list |

## 6. The bag and the Gear page (steps 1 to 5a)

For [the bag](screens-two.md#the-bag) and [the Gear page](screens-two.md#gear-in-three-leaves-step-3-grows-to-8b). Step 2 needs only the lines marked 2, and Tools those marked 1. The words that are not here are in [step 1](words-step-1.md): a full bag is `refuse.bag_full`, a boss `refuse.boss_awake`, a hit just now `refuse.just_hit`, a favourite `refuse.favourite`.

**What a thing's list says.** One word for each sort, because nobody wears a cart.

| Key | Text | When | Step |
|---|---|---|---|
| `list.wear` | Wear | Armour, Accessories | 2 |
| `list.wear_looks` | Wear for looks | It can be seen on you | 3 |
| `list.wear_all` | Wear in every set | A worn thing | 4 |
| `list.take_off` | Take off | A worn thing | 2 |
| `list.use_tool` | Use this one | A pick, an axe, a hammer | 1 |
| `list.load` | Load | Special shots | with Rope |
| `list.unload` | Unload | A loaded shot | with Rope |
| `list.take_along` | Take along | Pet, light, ride, cart, Reel | 4 |
| `list.put_away` | Put away | The same, if it is with you | 4 |

**The page**

| Key | Text | When | Step |
|---|---|---|---|
| `gear.title` | Gear | The page | 1 |
| `gear.worn` | Worn | First tab | 3 |
| `gear.looks` | Looks | Second tab | 3 |
| `gear.strength` | Strength | Third tab | 3 |
| `gear.armour` | Armour | Row | 2 |
| `gear.tools` | Tools | Row | 1 |
| `gear.with_you` | With you | Row: pet, light, ride, cart, Reel | 4 |
| `gear.shots` | Shots, used from left to right | Row | with Rope |
| `gear.accessories` | Accessories: {open} of {number} | Row | 3 |
| `gear.of_yours` | Of yours | Row on Looks: thread's end, Helpers | 4 |
| `gear.fits` | Fits here: | You press a place | 1 |
| `gear.fits_none` | Nothing in your bag fits here. | | 1 |
| `gear.armour_hit` | Armour {armour}: a hit of {hit} costs you {cost} | | 2 |
| `gear.swap_one` | Swap which one? | No Accessory place is free | 3 |
| `gear.swap_kind` | You wear two of this kind already. Swap which one? | | 3 |
| `gear.closed` | Opens after a boss further on. | A closed Accessory place | 3 |
| `gear.closed_boss` | {name} opens this. | The same, once you have met that boss | 3 |
| `gear.reel_empty` | Old Hush's Reel. It is always yours. | Card of the empty Reel place | 5a |
| `gear.cart_empty` | A hand trolley. You pump, it squeaks. | Card of the empty cart place | 5a |
| `looks.seen` | Seen | Heading of the three answers | 3 |
| `looks.as_worn` | What you wear | First answer | 3 |
| `looks.nothing` | Nothing | Second answer | 3 |
| `looks.change` | Change | | 3 |
| `set.kind_full` | Set {number} has two of this kind already. | After "Wear in every set" | 4 |
| `set.not_with_you` | Not with you | A thing of the set is missing | 4 |
| `set.sell` | Set {number} uses this. Sell it? | | 4 |
| `shelf.full` | This ends {item}, {time} left. Drink it? | A third potion of a shelf | 3 |

**Thrown away** (step 3)

| Key | Text | When |
|---|---|---|
| `bag.thrown` | Thrown away | Beside the place |
| `bag.thrown.card` | Gone when you throw away the next thing. | Its card |
| `bag.thrown.now` | Thrown away: {item}, {number} | On the place that is now empty |
| `bag.thrown.now.one` | Thrown away: {item} | The same, for one thing |
| `bag.thrown.now.do` | Press again to get it back. | Under it |

**What I changed in the drawing:** "As worn" is now "What you wear", as the line above it says "you wear". "Not now: something just hit you" was a second sentence for one we have. No sentence names the kind any more ("the moving kind"): the picture of the kind stands there, and a name would need another ending in many languages. "Pushes out" is now "This ends".

## 7. Small lights, Reels and what lasts for good (steps 5a to 8a)

For [every place a player has](gear-and-growing.md#every-place-a-player-has). How the names were searched: [names](names-checked.md#small-lights-reels-and-what-lasts-for-good).

| Key | Name | `.card` | Step |
|---|---|---|---|
| `item.pilot_light` | Pilot Light | It walks ahead of you, and stops where the ground does. | 5a |
| `item.nervous_bulb` | Nervous Bulb | It goes out when you are hit. Give it a moment. | 5a |
| `item.lost_firefly` | Lost Firefly | Ping a place, and it flies there and lights it. | 6 |
| `item.tea_tray_moon` | Tea Tray Moon | A wide, cold light. It puts a ring under Mobs near you. | 8a |
| `item.hasty_reel` | Hasty Reel | Fast, but a small hop. It has somewhere to be. | 5a |
| `item.springy_reel` | Springy Reel | Slow to arrive, but it throws you high. | 5a |
| `item.breadcrumb_reel` | Breadcrumb Reel | It leaves three small lights. Your friends see them too. | 5a |
| `item.dangling_reel` | Dangling Reel | You hang there for a moment, and you can hit. | 6 |
| `item.rude_reel` | Rude Reel | Tap a Mob, fly to it, hop off its head. No harm done. | 7a |
| `item.two_hop_reel` | Two-Hop Reel | Two flights before you land, never to the same Block. | 7a |
| `item.halfway_reel` | Halfway Reel | Tap a friend. You both fly, and meet in the middle. | 7b |
| `item.slice` | Slice Bigger Than You | Eat it once. Then you can craft from twice as far. | 8a |
| `item.hold_a_broom` | How to Hold a Broom | For all Residents here. They hit harder and last longer. | 6 |
| `item.hold_two_brooms` | How to Hold Two Brooms | The next lesson. They hit harder and last longer still. | 7b |

| Key | Text | When |
|---|---|---|
| `book.read` | Every Resident here has read it now. | After reading, to all in the World |
| `refuse.book_read` | This World has read it already. | A second copy |
| `refuse.slice_eaten` | You have had yours. It was bigger than you. | A second slice |

## 8. What I doubt

1. **"Slow" and "poor"** are close in meaning. The bars beside them must do half the work.
2. **"Your World has grown."** is friendly, but somebody whose house now stands in crates may not smile. If a trial shows that, take "Your World has changed."
3. **{reason} is put into a line** (`pack.why`). In some languages it must then be a whole sentence. Few people will ever see it, so I left it.
4. **Signs with words in the picture** (COME IN, SALE, the Doormat's WELCOME): the word should be laid over the picture as a text of its own, or each language needs its own drawing.
5. **"Take along" and "Put away"** are for five very different things. If a trial shows that nobody finds them, "Use" and "Stop using" are duller and clear.
