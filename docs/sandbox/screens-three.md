# What the player sees in step 3

For [The long way down](roadmap.md), from the Game Designer's `step-3.md` and `step-3-numbers.md` at `2df3d268`, especially section 2. These are wireframes. The geography, figures and numbers in a particular picture stand in for a game in progress. Nothing here has been played.

Keep the [display and safe areas](screens-two.md#1-the-display), [one button table](screens-two.md#7-every-button-in-one-table) and [drawing rules](../design-system/style.md#light-movement-and-screens). The measurements below are at 1920 × 1080. Scale the whole picture by ⅔ at 1280 × 720, including the 27 px minimum (18 there). The drawings use Georgia and Segoe UI until the game's type is in place. At 125% and 150% grow the letters first, wrap and give rows more height. Never shrink a line to fit. A thin frame at all four corners always says what a press will do.

Each PC has its own selection. Only the front screen takes presses. Opening, changing device and returning leave one thing chosen. Release a held button before it can act again. A hit drops the whole stack **before drawing that hit**, even from a question. Restore aim, health, warnings and the picture of the blow together. No fade, delayed click, jump or attack from the press that was down. The World keeps going for everyone.

## 1. World map

3B, 3O and Q3. [The first sketch](screens-and-controls.md#map) showed a later game. Only the full map opens now. The small map, Long Thread and permission to travel to friends wait for step 4.

[![Reed’s pin over unseen ground, controller, 1920 × 1080](look/step-3/map-1920.png)](look/step-3/map-1920.png)

[![Wick chooses a pin to remove when both limits are full, controller, 1280 × 720](look/step-3/pins-1280.png)](look/step-3/pins-1280.png)

[![Wick has opened the map again two seconds after a hit, keyboard, 1280 × 720](look/step-3/lamp-1280.png)](look/step-3/lamp-1280.png)

[![Live waiting cue at the origin Great Lamp while destination ground loads, controller, 1280 × 720](look/step-3/travel-1280.png)](look/step-3/travel-1280.png)

### Finding a place

| Action | Keyboard and mouse | Controller |
|---|---|---|
| Open on yourself, with the whole World in view | M | Hold View past ¼ s. Letting go leaves it open |
| Move the frame, then pan at the margin | Point, drag the ground, or use WASD or arrows | Left stick. A nudge moves one Spot, holding moves faster |
| Zoom out or in about the chosen Spot | Wheel down or up, Q or E | LT or RT |
| Centre on the previous or next person, including yourself | Page Up or Page Down, or click their name above | LB or RB. Wrap in the order above |
| Next mark in the same place | Space | Press right stick |
| Hide or show a kind of mark | Click its heading or use 1–6 in order. 7 restores all | D-pad left and right choose the heading, up switches it, down restores all |
| Do what the bottom line says | Short left click on the map, or Enter | A |
| Return to play or the screen underneath, with its frame restored | M, Escape or Tab | B, tap View or Start |

- A tap on a heading or name never falls through to the ground. A drag pans only, even if released on a lamp. For a still pointer use the quarter-second tap rule. Moving by a Spot with an arrow or a nudge can reach both outermost cells. No wrap at the edge.
- When choosing headings, move the four corners there and show the switch and restore prompts. Strike through a hidden sign. Return to the same Spot after a switch, on moving the stick or on pointing back into the World. Your white arrow and the row of people stay. Selecting a hidden friend shows that kind again. Hide the cycling hint when alone. With long names show faces alone above and the whole selected name below.
- Use 2, 1 (default), ½ or ¼ Blocks per reference pixel. The legend sits below the terrain. The 1800 × 540 viewport starts at (60,152). At the widest view centre the 2000 × 600 World in it as a 1000 × 300 rectangle starting at (460,272). Scale all coordinates by ⅔ at 720p. Keep the chosen Spot under the pointer where edges permit. At large type reduce the viewport and allow panning. The map pictures illustrate layout only.
- At the widest view centre (x,y) at (460 + (x + ½)/2, 572 − (y + ½)/2). Undo display scaling, pan, zoom and inverted height. Ignore margins. Choose the nearest visible mark within 12 reference pixels inclusive, tie by stable id. Otherwise floor each World coordinate. A nudge reaches individual Spots. Aggregate only seen cells in each 2 × 2. Never reveal a hidden icon.
- Marks keep their size. At an edge move a mark inward and join it to its Spot with a hairline. Where marks touch, fan them apart the same way. If there is no room, show the first with a count. Space or stick press steps through **all** under the frame, then the ground. Show that hint in place of the friend hint while stacked. Keep the chosen identity through movement and new arrivals. If it goes, return to the ground and require a fresh press.

### What to draw

Use round portraits for people, an arch for a landmark and a pennant for a pin. Keep the four bright corners on the selection. Read down from the terrain to the filters, the chosen mark and the buttons. The clock tower, mill and trees in these drawings illustrate known land. Never add an object to the map from the World seed or suggest a path through unseen ground.

The hatch is unseen. Plain air, solid ground and the open cuts through it come only from Spots this character has seen lit in this World. From the start of a Visit, each lit Spot whose centre is within 12 Blocks of **any** standing player’s centre appears at once for everybody then present, even with the map shut or far away. Add it to each present character's record. Draw held Chunks directly, and draw unheld land seen earlier from the character's bounded seen-picture plus its changes (one byte per Spot, up to 1.2 MB before run packing). A discovered bit alone never draws unheld land. On rejoining, keep your own record and get all current pins, then share new light. Never copy another player's earlier exploration or fill in the route to a friend.

| Sign | When the frame reaches it |
|---|---|
| Mask with cut-out eyes | [Face](screens-two.md#the-face-how-the-game-shows-who-somebody-is), name and distance in Blocks. White point over you, ember for a Ghost. A person over hatch gives away no terrain |
| Single cup, even at a boss's door | Known lamp. Empty bowl when out. Cannot take you anywhere |
| Two arms around a cup | Known Great Lamp. Name its land and show fire or an empty cup. See below |
| Arch, split stone, clasp | Known boss's place, shrine, chest. Never list what is inside, show a hidden boss or infer an unopened prize. A personal [map letter](screens-two.md#the-lost-postman-step-2-ticket-2t) keeps its fold for its reader only, even over hatch |
| Pennant | The owner's name and distance. Show their current face if here. Keep the name when they leave |
| Tied bundle | Only when that rule is in play. Keep the day with each of yours |

Use the same distance and singular as the [edge arrow](screens-two.md#arrows-to-friends-and-pings-at-the-edge-step-1). In plain sight or on hatch, press to put down a pin. Each owner may keep at most **8 pins** in a World, and **32 in all** across all owners including absent ones. Re-pinning your own `(owner, Spot)` updates that pin in place even at either limit without changing either count. Trying to place a 9th personal or 33rd World pin on a new Spot is refused (`map.pins_full`, `map.world_full`) without replacing anything. On **your** pin press again to explicitly take it out (`map.remove`), freeing a place in both counts. On another person's the line explains whose it is. You can place your own there too. Your pin takes priority on that Spot next time. On a lamp use the ground in the stack to pin it. A successful pin shows its pennant to everyone, even if the owner goes, the World closes or the next player has never been here. The Host checks the owner by character, never by name, player number or colour. No deletion from a double click or from holding A. Wait for the answer before another change.

### Travelling

Keep the two waits distinct. The lock on the map counts down until the player may ask to travel. After they ask, the line on the street shrinks from 10 seconds to zero. It shows how long the Host will keep trying. The player can arrive at any time before it runs out. Put the actual binding beside **Cancel** (`menu.cancel`) and keep the range visible.

Choose another burning [Great Lamp](crafting-and-home.md#great-lamps) from a burning one within 3 Blocks inclusive of your standing body centre. The line offers Travel, free. Use the same press as pinning. If locked, show the lock, the action and one reason. A press there **never** sets a pin. A Ghost can read the map but cannot travel.

1. Check the departure, another destination, both fires and whether a boss is awake. On an unlit lamp show which condition is missing. One happy Resident or two housed Residents within 60 Blocks lights it. A second Great Lamp in the same land is refused at placement.
2. For 5 s after the most recent hit show whole seconds left, rounded up. At exactly 5 s clear the lock. No queued ride. Another hit closes the map and starts the wait afresh.
3. On requesting travel, **close the map back to live play at the origin lamp** (never a black screen). Show a small non-blocking cue at the lower right naming the destination, the 10-second maximum wait and the Cancel key (`E` or `DP up`), while keeping health, friends and warnings clear. The traveller stays live and vulnerable and can move, jump, dash, attack, heal, press Cancel or walk past 3 Blocks of the origin lamp to call it off. While waiting, `tap E` / `tap DP up` cancels travel first and does not also interact with a nearby Resident, door, chest or Brewing Shelf on that same press; a fresh press afterwards returns to ordinary Use. Refuse a second pending transfer while one waits.
4. Once destination Chunks arrive for that traveller, the PC sends `"ready"` tied to this Visit and transfer id. The Host waits at most **10 s**, then checks origin range, standing/not Ghost, both lamps, boss, damage wait and landing footing, reserving the nearest supported clear safe unoccupied Spot at foot height within three columns (tie left) in one atomic step. If called off (10 s timeout, Cancel, leaving 3 Blocks, a hit before departure, becoming a Ghost, boss wake, lamp gone/unlit, no safe footing or leaving), the Host clears the temporary preload, leaves the traveller at the origin lamp with no extra cooldown (a hit keeps its 5 s wait), clears the cue and shows a brief non-blocking reason (`map.travel_cancelled`, `map.travel_timeout`, `map.travel_far`, `map.travel_unsafe`). A later hit applies at arrival without reversing travel. Never draw a player falling through missing ground. Each traveller gets only their own answer.

**Try it with four.** One digs, one fights, one shops and one follows a pin. Have two put pins on the last Spot together. Leave and return in reverse order. Each can remove just their own. A late fourth sees both flags on hatch until a fresh light reaches there. Compare 4.99 and 5 seconds and lose a room while a Guest tries to leave. Repeat on each device, with a hit over a bag under the map. The first picture after the hit must show play.

## 2. Gear and Accessories

3A, 3G, 3H, 3J, 3K and Q2/Q10. Keep just these rows of [Gear](screens-two.md#gear-in-three-leaves-step-3-grows-to-8b). No saved sets, Class Pins, dyes, vaults, followers or Accessory outfits. Old Hush's Reel works without a place.

[![A third moving Accessory offers just the two legal swaps, 1920 × 1080](look/step-3/swap-1920.png)](look/step-3/swap-1920.png)

[![After The Last Bite, hide the skates while keeping their grip, 1280 × 720](look/step-3/looks-1280.png)](look/step-3/looks-1280.png)

### Picking a place

Tab or tap View opens Bag. Page Down or RB takes you to Gear. Click a tab, press Z/X or LT/RT for Worn, Looks and Strength in a loop. Open on Worn at the last valid place, brow first. Use mouse or arrows, left stick or D-pad. Across stays in a row. Up or down takes the nearest column, left on a tie. Keep the same place between tabs where possible. From Tools go to the nearest Armour place. Return to the tool you left. Click, Enter or A chooses. Escape or B backs out one choice, then closes.

| Tab | First row | Next row | Card |
|---|---|---|---|
| Worn | Brow, coat, boots, then pick, axe, hammer | Accessories 1–3, a flat line for 4 until earned | Name, kind sign, effect, conditions and controls. Only with Rope, insert four shot places above Accessories |
| Looks | Brow, coat, boots in the same columns | Visible Accessories with a show or hide choice in their own columns | What friends see. Equals means as worn, a crossed eye means hidden. Name both what is seen and what works |
| Strength | Armour and last hit, then set count and actual bonus | Each working Accessory by place, then the timed effects below | Select a row for source, amount or action, condition and time if any. No last hit yet means Armour alone |

On Worn a press opens [what fits](screens-two.md#gear-in-three-leaves-step-3-grows-to-8b). Scroll further rows of eight into view as needed. Compare the incoming effect with the one you would lose. Press again to swap. Take off from the list, or Ctrl+Enter, Ctrl+click or tap X on a filled place. With no room show `refuse.bag_full` and leave it on. A place without candidates keeps its frame and says `gear.fits_none`. A step 2 Accessory now works only when worn. Retire `card.from_bag` here.

### From the bag

1. Choose the find, Q or Y, then Wear. Fill the first free legal place. If full, `gear.swap_one` offers just the possible exchanges. The outgoing item goes straight into the freed bag cell.
2. **Refuse a third of one kind even with a free place.** Change nothing. `gear.swap_kind` offers just those two worn candidates. In the picture Lead Soles can replace Felt Soles or Thumb Skates. They cannot replace Second Knot. Select one and confirm, or back out to the original bag cell. If two moves need the same press, only a swap removing that clash is legal. If none is legal, say why. A stale choice never moves another item.
3. Preview locally. The Host accepts one change, then everyone sees it. Friends see neither the bag nor the comparison. On joining, show each accepted appearance. Two friends can change independently.
4. Show the actual bindings on Lead Soles. In the air hold down and dash (S or Down with Left Shift or K, left stick down with RB or B). Jump with Space or A within 0.3 s of landing. Show the extra quarter of the drop, capped at four Blocks. Running Start and Second Step stay in step 6.

For Armour, Wear for looks is the second line, first for an Outfit. The three places hold actual pieces under 3K. Choosing *Nothing* hides the piece and leaves it there. *What you wear* returns it to the bag, or refuses if full. For visible Accessories the two choices simply toggle the drawing. No second item fits there yet. Never hide a mask, eyes, flame or the reason for a move. Neither hiding an Accessory nor showing a different coat changes Strength.

### Earning the fourth place

- The flat line gives `gear.closed` on inspection, then `gear.closed_boss` once **The Last Bite** is known. A credited character's first win opens place 4 and bag cells 41–48 together. Show the fourth square and sixth row. Eight quick places remain separate, giving 56 in all. A repeat pays neither again. Compare a returning winner with a friend who missed it, also in another World.
- A spare wick used in hand (left mouse or H, RT) raises maximum Light by 3, from 9 to 12 to 15. Add three bead places. At 15 keep the wick. It never changes either grid.
- Keep [Thrown away](screens-two.md#the-bag) below the new row. T in Bag or the list on Q/Y discards. Press the emptied cell immediately to restore, or choose the dashed place later. Full means it waits. Another discard replaces it, a favourite cannot, and T outside still throws to the ground. At large type scroll the comparison with wheel or right stick. Keep the chosen item, action and refusal visible.
- **Shrine gifts (`3A.4`):** waking an intact shrine's hand in Use reach grants one personal tool per character, saved by World, shrine and character. If the bag is full when claimed, write the gift to `Owed` in the same step and show `quest.reward_owed` in the lower-right pickup notice. It enters the bag automatically when room opens, with no second grant on reload.

## 3. Potions and effects

3I and Q4. [Brewing](crafting-and-home.md#brewing-try-things) gives **two timed effects in all** until step 5. A healing bottle has its own wait. Each player sees only their own times. A friend drinking never spends a bottle of yours or resets your clock.

[![Three players, inspecting the older potion and the separate healing wait, 1920 × 1080](look/step-3/effects-1920.png)](look/step-3/effects-1920.png)

[![Four friends, third potion preview before Drink in Bag with controller, 1280 × 720](look/step-3/third-1280.png)](look/step-3/third-1280.png)

### Brewing on the Shelf

[![A batch brewing on the Shelf, saved with 40 s left, controller, 1280 × 720](look/step-3/shelf-1280.png)](look/step-3/shelf-1280.png)

[![One finished potion waiting on the Shelf for whoever takes it, keyboard, 1280 × 720](look/step-3/shelf-take-1280.png)](look/step-3/shelf-take-1280.png)

- Press E or tap D-pad up at a Brewing Shelf (`3I.1`). The Shelf holds one batch and saves its exact ingredients and remaining play time with the World (e.g. saving after 20 s reopens with 40 s left), or any uncollected finished potions still on it.
- Starting a batch takes 2 glass and a valid pair (60 s to brew), or any unmatched pair of valid brewing ingredients for two Wrong potions. Refuse missing materials, unavailable recipes or an occupied Shelf (`shelf.busy`, `shelf.take_first`). Leaving has no effect.
- Spend 1 Light (`shelf.finish`) to complete a brewing batch at once. At zero it finishes once; never charge Light for an already finished batch.
- Finished potions stay on the Shelf for any player in Use reach (`shelf.take`). The Host handles collection in receipt order, transfers only what fits and leaves any remainder on the Shelf.
- Breaking a brewing Shelf drops the original ingredients including both glass. Breaking a finished Shelf drops only the uncollected potions.

### One press for health

- Tap R or D-pad down, released within ¼ s. Use the best healing potion in the bag, first place on a tie. Rest restores 30% of full health at once, capped at full. In hand, use left mouse or H, RT. Either way the 60 s wait is shared by all healing potions. A tap never drinks a timed one. On a controller leave build mode first. No drinking while fallen, a Ghost or in the pause menu.
- After the eight quick places, x486–598, y1014–1070, show a bottle with a cross and the number left. While waiting, replace the count with whole seconds rounded up and a shortening line. Keep the count on the bag card. At zero restore the count, a hollow bottle and 0 if none. Never put this timer among the good effects.
- On a tap, a running wait shows `drink.wait` (the step 3 wording for `refuse.potion_wait`) with the current seconds. Otherwise no bottle gives `refuse.potion_none`, then full health gives `refuse.health_full`. No payment on refusal. A long line wraps above the help line when free. A build strip takes priority, so let the message replace its description briefly and keep the tool and count. The wait survives falling, waking and rejoining that open World. Closing the World or restarting a lost boss fight clears the healing wait.

### Hold for the marked ones

Select a timed potion in Bag, Q or Y, then Mark for drinking. The small bottle and tick by its name follow that kind through sorting, separate from the favourite star. Repeat to remove the tick. Allow two marked kinds at once. A third mark gives `drink.limit`. Show the same sign on every matching pile. Holding R or D-pad down past ¼ s tries one per marked kind in bag order, once until release. It never also heals. No usable marks gives `drink.none`. Offer Drink in the list for a single bottle. Both the hand and the list use the same replacement rule.

| Before | What a press does |
|---|---|
| Empty place | Start the effect for 5 minutes unless its recipe gives another time |
| Same effect already running | Refresh to full duration, once. Never add the two amounts or durations. Move it to the newer end |
| Two different effects running | Before spending, show the incoming name and `drink.preview` (the `shelf.full` warning without *"Drink it?"*) with the oldest name and live time left. Keep both running |
| Bag preview | Show the warning on selection. Drink uses one dose immediately. Back out before Drink to keep it. No confirmation prompt |
| Same request twice or contents changed | The Host validates the dose and applies once against live effects, expiring effects first. Refresh the display |

A hold or hand use may start or refresh effects without displacing one. For a replacement show the oldest effect with `drink.bag` and keep the dose. Open Bag to preview and Drink. Never queue a replacement.

### Reading and ending an effect

- Use [the existing strip](screens-two.md#what-runs-on-you-up-to-eight-and-three), x108–438, y188–224. Two cut squares, each with its own picture, shrinking edge and minutes and seconds. Pick for Miner’s, rays for Glow. In the last ten seconds show whole seconds, with two gentle edge pulses per second. Keep harmful discs by the name. In a boss fight only effects ending within a minute stay in the strip. The three friend rows stay put.
- Tab or tap View, Page Down or RB, then Z or LT from Worn to Strength. Move down to the potion with arrows, stick or D-pad, or point. Read source, effect and remaining time. Click, Enter or A on End effect asks for confirmation, initially Cancel. Choose End effect and press again. No bottle back. Never offer this on Armour, a harmful effect or the healing wait.
- The Host supplies amount, source and expiry. On falling keep the effects ticking. On rejoining, reconstruct current times without replaying the drink. When an effect expires, clear it at once. Focus the remaining row or the heading, with no action until a fresh press. With none, show `drink.empty` on Strength and clear the strip.
- At large type give the strip the unused space from x48 to 494 and show seconds alone if needed. In the warning, scroll the details above it, keeping the old effect, time and both choices together. Only show potions that can actually be made. No recipes waiting for water or later ingredients.

**Try it.** Hold across ¼ s with only Rest, then tap with only Glow. Refresh A after B and try C. B must be named before it goes. Let B expire during preview, take a hit, and repeat while a friend drinks. Check the 60 s wait with a timed effect ending first, at 1 s and at zero.

## 4. Dot, her last letter and the shop

3L, 3N and 3O. Use [Crumb's knock and waking](ticket-crumb.md) for the heap of letters, then [the balloon](screens-two.md#ask-crumb-step-2-ticket-2i). Talk to Dot within 3 Blocks with E or a tap of D-pad up. Shop comes first, then the job. Point or press up/down on arrows, stick or D-pad, then click or Enter, A. Leave build mode first on a controller. A fresh press opens the chosen line. Never buy or accept with the press that opened it. Escape or B goes back from a question, then closes. A hit, leaving reach or Dot falling closes the conversation.

[![Dot’s first offer to two players at World stage 3, 1920 × 1080](look/step-3/letter-1920.png)](look/step-3/letter-1920.png)

### The last letter comes first

- The Host names a door in **another land at least 150 Blocks from Dot**. Check 149 against 150. The offer gives the land and distance, a board and the actual coins per person, then Take the job. One click, Enter or A starts the World's Quest. Back leaves the offer. No eligible door means the reason replaces the action. Keep Shop available.
- A stamped envelope on the map and over the door belongs to this job alone. Keep the hatch behind it. Reuse the [Postman's door arrow](screens-two.md#the-lost-postman-step-2-ticket-2t) for direction and changing distance, with Dot's stamp instead of the Postman's seal. Count it as a separate mark at the edge. No 45 s clock or private chest fold. Anybody can stand at that door to finish. Reaching it needs no press that might also open a room card.
- If that door goes, erase both marks together. Show the nearest eligible replacement measured from Dot, breaking ties left then lower. Name the new land and distance. If none exists, keep the job and show `dot.no_door` without an arrow until one qualifies. No second acceptance, payout or lost progress.
- Every player present at completion gets one notice board and 10 M in coins, including someone away from the door. The picture uses the [stage 3 rate](crafting-and-home.md#what-comes-in) of 9 coins per M. Never put M on screen. This delivery counts neither as a Postman delivery nor towards the five repeat jobs.

### Wishes at the door and at the till

[![Dot’s shop, three wishes met and a burning Great Lamp, 1280 × 720](look/step-3/shop-1280.png)](look/step-3/shop-1280.png)

- At an occupied, sound [door](screens-two.md#what-the-door-tells-you-step-2), keep the Resident, date and 8 of 8. In the space freed by the eight room pictures put the same four marks as in the shop, in two rows. Each has a tick or open circle with a dash, and words. Keep the first two room faults instead if the room breaks. The live door card takes no focus. The shop still shows the current marks.
- Read across in the same order everywhere. [Preferred land and neighbour](people-and-firsts.md), three extra furnishings beyond the four required, and a lit lamp outside the door. The neighbour counts at 25 Blocks, not at 26. Give the number of wishes met, then Happy at 3 or 4. Zero gives the usual price. At large type use a single column in the shop, and keep the four signs, count and lamp on the door with the full explanations in the shop.
- Under the marks, show whether the land's Great Lamp exists and burns. If out, say what lights it. Count homes within 60 Blocks inclusive. One happy Resident or two housed Residents suffice. A happy shopkeeper can be too far away. The outside lamp for the fourth wish is an ordinary lamp. At the map's locked cup use the same reason. No pet count or universal lamp here.
- At any Resident's shop show a purchase discount of 5% per met wish, at most 20%. Show full price, arrow and actual price. Round the discounted **total** up once. Three wishes turn 90 into 77. If a friend changes a wish while you hold Buy, stop repeating. Show the new quote and `shop.changed`. Require release and a fresh press before any changed price is charged. Sales, buyback, swaps and Quest rewards keep their terms.
- Dot uses [Peg's single page](screens-two.md#peg-and-the-two-first-quests-step-2-ticket-2j). Buy a notice board or a map letter, each 90 coins before wishes. Move up/down, click or Enter, A buys. Too few coins shows `refuse.coins`. No room shows `refuse.bag_full`. Stay on that row, spend nothing. Place a board from the hand as furniture. Read the map letter by [2T](ticket-postman.md), including its existing refusals. Only the reader gets the chest.

## 5. One job for the World

3M and Q6. [Dot's eight repeat jobs](crafting-and-home.md#quests-steps-2-to-4) use one card. Crumb's bun and Peg's door keep [their own rules](screens-two.md#peg-and-the-two-first-quests-step-2-ticket-2j). Neither blocks Dot or fills a place on this card.

| At the board | In play |
|---|---|
| [![First repeat offer at the board, 1280 × 720](look/step-3/offer-1280.png)](look/step-3/offer-1280.png) | [![Two-line reminder after a friend helps, 1280 × 720](look/step-3/reminder-1280.png)](look/step-3/reminder-1280.png) |
| [![The same World has three lamps lit already, 1920 × 1080](look/step-3/active-1920.png)](look/step-3/active-1920.png) | [![Completing the last letter with a full bag, 1280 × 720](look/step-3/reward-1280.png)](look/step-3/reward-1280.png) |

### Ask, help and finish

1. Ask Dot for a job or read a notice board with E or tap D-pad up. Same offer on every board, including one you bought early. Read the goal, place or target, shared count and reward. Click, Enter or A on Take the job accepts for everyone. Escape or B leaves the offer alone. Hold never accepts again. At large type scroll the body with wheel or right stick. Keep the action and the reason at the foot.
2. If two accept, the Host starts it once. Everyone looking sees the **same** progress. If a second request loses the race, show `dot.active` and the active card, never a second offer. Move the frame to Close. A click, Enter or A there, Escape or B closes. Coming late shows the live job on inspection, with no old acceptance or reward.
3. At the next Bright after the last letter, try **Light the street** first if at least five distinct dead street lamps remain in the Lamp Streets. Every Bright the Host draws and saves the coming Dim once, including whether the Night of Lost Things will come. Reopening, saving, sleeping and joining do not reroll it. A [Blank moon](world.md#the-moon-dial) alone promises nothing. A job taken yesterday stays through Bright with its progress. No expiry, countdown, discard or second job. A completed job waits for the next Bright. No consecutive repeat.
4. Show only a feasible offer. Recheck when taken. With no eligible job, show `dot.none` and Close. If too few remain at offer or acceptance, try Right address then each possible job in table order. Never create lamps. Give a changed target or newly impossible offer a fresh read before acceptance. No player loses a spent ingredient on refusal.
5. A progress change puts the title and count among picked-up things for 3 s. Replace the previous count in place. Never move health, the help line, a delivery timer or the Event bar. If busy, keep only the newest count. In a boss fight hide the reminder. The card stays available at the board and Dot. At 150% or with a long title use the job's sign and count in the corner, full words on the card.

| Job | The card tracks |
|---|---|
| Light the street | Five different dead street lamps lit in the Lamp Streets. Each filled lamp has a flame and the number advances |
| Right address | Three accepted Postman deliveries. No credit for a bat, Dot's own letter or opening a named chest |
| Somebody complains | Name the Mob from a visited place and count to 15. A shared defeat adds one |
| For the window box | Name the plant and count 10 handed in. Use the hand-in line at Dot. Show only what the Host took |
| What does it say? | Two distinct signposts nobody in this World has read. Omit the offer if fewer remain |
| Lost and found | Five pairs in one Night of Lost Things. Offer only ahead of the saved Night. Use this job's own count. A missed Night resets its pair count, never the job |
| Three lids | Three distinct chests in one land. Show the qualifying land with the first opening. Count each chest once even with four sets of contents |
| Mind the floor | Entry door, chandeliers and far door of a Sunk Ballroom. Mark the next step. Touching the floor or leaving early resets only that player’s attempt |

### What each person receives

The Host pays once at completion. No claim button. Everybody then in this World, even a Ghost or a friend in another land, gets the full reward. Use [the job table](crafting-and-home.md#quests-steps-2-to-4) times the value of one Mob at the furthest stage reached. Show coins. At stage 3, five lamps pay 180 coins each. **Every fifth completed repeat** also gives an Outfit piece to each. Show that extra on the offer and active card before accepting.

Use [Peg's reward panel](screens-two.md#peg-and-the-two-first-quests-step-2-ticket-2j) for 5 s. From Dot, the item if any, the coins and, only for a player without room, `quest.reward_owed`. Coins arrive now. The Host holds the item for that character and gives it when there is room. Never undo the Quest. If a timer needs the bottom row or a long item needs two lines, wait for the space or show the item and its reason together after the coins. A hit closes an open card and never takes back an accepted reward. Someone arriving afterwards gets neither payment nor announcement.

**Try it.** Two friends light the fifth lamp together while another reads the board and a fourth has a full bag. Repeat on the fifth job. Leave, reload and make room. Exactly one count changes, each present person is paid once and only the waiting item comes through later. Repeat with a missed Night, two doors tied for nearest and a World with just one unread sign.

## Checking the drawings

Run `node docs/sandbox/look/step-3/map.mjs` from the root. Use the same command with `gear.mjs`, `potions.mjs`, `dot.mjs` and `jobs.mjs` in turn. Each measures the labels it draws, checks for type under 27 and closes the renderer between pictures. [The common drawing code](look/step-3/screen.mjs) uses greyscale edges for type. Subpixel text put orange on gold letters.

The [delivery](look/postman/carried-1920.png) and travel studies use [one street display](look/street-hud.mjs). Run `node docs/sandbox/look/postman/make.mjs` for delivery. Across the three map views and the two street views the nearest pixel to a danger measured 9.09 in OKLab × 100, above the required 8.

The separate `python tools/screens_check.py` checks the buttons, display rectangles and text sketches in [the second sheet](screens-two.md). It does not see these pictures. On 26 December the longest of the drafts below was measured across Segoe UI, Arial and Verdana with a third more room needed, up to 150% type, a 16-letter name and a 22-letter item.

- Reserve up to four lines of 60 for a long preview on a 462-wide card, or above the footer in Bag. Keep the oldest effect, live time and `Drink` / `Back` clear. The two short prompts for drinking on hold fit one line in 600, leaving room for a sign.
- At large type a single reward line can take two rows in 336. Page the notice one part at a time in the same corner, name and coins first, then the item and any full-bag reason. Give each part 5 s. Keep the named item on the card if a long translation cannot fit even alone. Keep the waiting symbol until the bag has room.
- The map's explanation may take a whole row of 1750, under the name and distance. The final type, translated copy, controller focus in motion and network behaviour still need a playtest.

## Game Designer decisions and Writer check

| Owner | Decision or remaining check |
|---|---|
| 3B | Allow one pin per character per Spot, including unseen ground. Keep the owner id and last name shown while away. Never reveal ground. Refuse a ninth personal or 33rd World pin, counting absent owners. Re-pinning your own Spot updates it in place at either limit without changing counts. |
| 3O | Standing only, no Ghosts. Use 3 Blocks inclusive centre to centre. Close map back to live play with destination cue, 10 s max wait and `E` / `DP up` Cancel. Host departure settles the race. A later hit applies at arrival. |
| 3H | Thumb Skates count as moving. Permit duplicate names subject to two per kind and no conflicting moves on one press. |
| 3I | Refresh counts as newest, tie by Host order. Mark two different timed kinds at most. A third mark leaves both ticks. Wrong is cosmetic for 60 s, uses neither place and cannot be marked. Defer replacements to Bag; show warning on `Drink` selection with no confirmation prompt. Batch ownership stays with the Brewing Shelf and World save. |
| 3A.4 | Shrine hand gifts save by World, shrine and character; a full bag writes to `Owed` in the same step and reuses `quest.reward_owed`. |
| 3L | Save the address with the World. No carrier or bag item. Replace a lost door automatically under Q6, even if the person who accepted has left. |
| 3N–3O | Count each lamp independently within 60 inclusive. Door and shop show the room land’s lamp. Show the other known lamp on the map too. |
| 3M | Every board mirrors Dot from the next Bright after the letter. At five remaining offer the lamp job. At four or fewer skip ahead without adding lamps. |
| 3M | Hand 10 plants to Dot. First chest fixes the land. Count two signs unread in the World. Track each crossing separately per player. Floor contact or leaving resets only that attempt. Keep an unfinished job through a missed Night, clearing only that Night’s pairs. |
| Writer | Check the drafts below, especially the healing wait now that other potions exist and the names shared with Firsts. Remeasure in the final type |

**Rule review of `b61500a4` (`3f0a0d96`, five redrawn PNGs and `screens-three.md` diff) — 2026-12-28 (Game Designer): MEND (2 rule/geography mends + 3 text-key notes for the Writer).**

- **Passes:** (1) **Fog-of-war & hatch secrecy** (`map-1920.png`, `pins-1280.png`, `lamp-1280.png`): every boss, shrine, chest and landmark sits inside the revealed terrain mask with no hidden contents leaked, and pins over unseen hatch (including Reed's selected pin under its glow) reveal zero terrain; widest-view projection math (`(460, 272)`, `572 − (y + ½)/2`) matches the `1800 × 540` viewport at `(60, 152)`. (2) **Great Lamp 5 s hit lock & 10 s live waiting cue** (`lamp-1280.png`, `travel-1280.png`): `lamp-1280.png` shows the 3 s remaining lock (`2 s` after a hit), dimmed `Enter Travel` with no queued request or pin fallback, and Wick within 3 Blocks of the origin burning Great Lamp; `travel-1280.png` closes the map back to live vulnerable play at the origin lamp with party HUD/quick bar clear, shrinking 10 s bar (`7 s left`), `Stay within 3 Blocks`, and `DP up` `Cancel`. (3) **Owner pins** (`map-1920.png`, `pins-1280.png`): Reed's pin shows `Only Reed can take this pin out.` while keeping `A Pin here` open for your own pin; Wick's own pin at `8 of 8 · World 32 of 32` offers explicit `A Take out pin`. Absent-owner rules in the prose match `3B.2` (neither wireframe depicts an absent owner). (4) **Postman delivery HUD** (`carried-1920.png` vs `ticket-postman.md` & `screens-two.md`): Event bar (`12 of 30 pairs` for 2 players, `Tickets 14`), Postman following without throwing, sealed letter with no danger colour, right-edge door mark (`16 Blocks` within 12–20), lower-right 45 s ring (`43 s`), and buttonless `help.letter_door` (valid during the first 5 s) all pass.
- **Mend 1 — Great Lamp & Small World land geography (`map-1920.png`, `lamp-1280.png`, `travel-1280.png`, `carried-1920.png`):** `map-1920.png` and `lamp-1280.png` place both burning Great Lamps side by side on one continuous green surface (clock tower beside windmill), while the destination says `The Long Meadow`. Under `3O.1` only **one Great Lamp per land** is allowed, and under [places-step-3.md](places-step-3.md#1-where-the-walk-begins--3a-3b-3c) the **Sunk City lies underground below the Long Meadow (`682–1107, 270–410`)** while the Meadow's surface neighbours are snowy **Whitewood** and sandy **Singing Dunes**. On the next redraw of `atlas.mjs`/`map.mjs`, put the two Great Lamps clearly in **two different lands** (e.g. origin underground in the Sunk City, or across a visible snow/sand border). Also note that the open-air clock-tower bridge in `travel-1280.png` and `carried-1920.png` is an illustrative street placeholder only: in play the Sunk City is underground and the Night of Lost Things stall stands on the Long Meadow surface (`ticket-postman.md` §6). *(Minor non-blocking note on `map-1920.png` / `pins-1280.png`: the far-right revealed cave pocket with a chest is disconnected from all tunnels — legal only as an earlier Visit's saved seen-picture.)*
- **Mend 2 — `map.pins_full` vs `map.world_full` / `map.pin_full_world` at the 32-World limit (`screens-three.md:52, 267–269`):** line 52 references `map.world_full`, which is missing from the key table (lines 268–269 use `map.pin_full_personal` and `map.pin_full_world`). In addition, `map.pins_full` (`Take out a pin to mark a new spot.`) is only true when this player owns a pin they can remove (as in `pins-1280.png` at `8 of 8`): if the World is `32 of 32` while this player holds `0 of 8`, they cannot remove another owner's pin, so a refusal on a new Spot must show the World-full line (`map.pin_full_world`), never `map.pins_full`.
- **Text-key notes sent directly to the Writer (do not edit `Lines for the Writer` here):** (1) add `map.owner_you` (`Pinned by you`) used in `pins-1280.png` (missing from the table, which only has `map.owner`); (2) align `map.world_full` (line 52) with `map.pin_full_world` (line 269) and distinguish the `32 of 32` / `0 of 8` refusal from `map.pins_full`; (3) `travel-1280.png` splits `Finding a safe spot` (left) and `7 s left` (right) into two labels above the bar, whereas line 276 joins them into one `map.wait_lamp` key (`Finding a safe spot · {number} s left`) — split into `map.wait_lamp` + `{number} s left` (or reuse `shelf.left`) and check `To the Long Meadow` vs `The Long Meadow` capitalization on `map.wait_dest`.

## Lines for the Writer

Drafts only. Buttons come from bindings. Keep the [step 1](words-step-1.md), [step 2](words-step-2.md) and [later](words-later.md) keys wherever possible. For the map reuse `help.close`, `friend.arrow`, both forms of `friend.arrow.far`, `item.lamp`, `refuse.boss_awake`, `object.unlit_lamp`, `chest.title` and existing land and place names.

| Proposed key | Text |
|---|---|
| `map.title` | World map |
| `map.friends` | Friends |
| `map.lamps` | Lamps |
| `map.bosses` | Bosses |
| `map.shrines` | Shrines |
| `map.chests` | Chests |
| `map.pins` | Pins |
| `map.unseen` | Unseen |
| `map.move` | Move |
| `map.zoom` | Zoom |
| `map.marks` | Marks |
| `map.friend` | Friend |
| `map.next` | Next mark |
| `map.switch` | Show or hide |
| `map.all` | Show all |
| `map.pin` | Pin here |
| `map.remove` | Take out pin |
| `map.owner` | Pinned by {name} |
| `map.other` | Only {name} can take this pin out. |
| `map.pin_count` | Your pins {have} of {max} · World {world} of {world_max} |
| `map.pins_full` | Take out a pin to mark a new spot. |
| `map.pin_full_personal` | 8 of 8 pins used. Take one out first. |
| `map.pin_full_world` | All 32 World pins used. |
| `map.great` | Great Lamp |
| `map.go` | Travel |
| `map.here` | Stand by a burning Great Lamp. |
| `map.another` | Choose another Great Lamp. |
| `map.out` | This Great Lamp is out. |
| `map.wait_dest` | To {place} |
| `map.wait_lamp` | Finding a safe spot · {number} s left |
| `map.wait_range` | Stay within 3 Blocks |
| `map.travel_cancelled` | Travel cancelled. |
| `map.travel_timeout` | Travel timed out. |
| `map.travel_far` | Stepped too far from the lamp. |
| `map.travel_unsafe` | No safe ground there. |
| `map.hit` | Travel in {number} s. |
| `map.ghost` | Get up first. |
| `map.land_full` | This land has a Great Lamp already. |

For Gear reuse [the bag and Gear keys](words-later.md#6-the-bag-and-the-gear-page-steps-1-to-5a), `item.felt_soles`, `item.thumb_skates` and its card, `shop.swap`, `menu.back`, `refuse.bag_full` and `refuse.favourite`. The number in `gear.accessories` is 4 here.

| Proposed key | Text |
|---|---|
| `gear.press_taken` | Two moves need the same button. Take one off first. |
| `item.lead_soles` | Lead Soles |
| `item.lead_soles.card` | Hold down and dash in the air to drop fast. |
| `item.lead_soles.jump` | Jump within 0.3 s to gain a quarter of the drop. |
| `item.lead_soles.limit` | Up to 4 Blocks higher. Small Mobs nearby fall over. |
| `gear.more_room` | Another Accessory and eight more places in your bag. |
| `wick.full` | You already have 15 Light. |

For potions reuse `bag.potions`, `item.rest_potion`, `refuse.potion_none`, `refuse.health_full`, `gear.armour_hit`, `card.set`, `set.lamplighter`, `set.lamplighter.rule`, `menu.cancel` and `help.choose`. The old `refuse.potion_wait` now sounds as if it blocks timed potions too, and `shelf.full` in [later words](words-later.md) ended with *"Drink it?"* for the retired confirmation prompt. The `drink.wait*` and `drink.preview` lines below replace them in step 3.

| Proposed key | Text |
|---|---|
| `drink.wait` | Healing potion in {number} s. |
| `drink.wait.one` | Healing potion in 1 s. |
| `drink.mark` | Mark for drinking |
| `drink.unmark` | Stop drinking this on hold |
| `drink.limit` | Two marked already. Take one mark off first. |
| `drink.none` | No marked potions. |
| `drink.empty` | No potion is working now. |
| `drink.use` | Drink |
| `drink.preview` | This ends {item}, {time} left. |
| `drink.bag` | Replace in Bag |
| `drink.end` | End effect |
| `drink.confirm` | End {item} with {time} left? |
| `shelf.title` | Brewing Shelf |
| `shelf.left` | {number} s left |
| `shelf.waiting` | {have} of {max} waiting |
| `shelf.finish` | Finish now (1 Light) |
| `shelf.take` | Take |
| `shelf.busy` | Shelf busy until done. |
| `shelf.take_first` | Take the last potion first. |
| `shelf.wrong` | Wrong mixture |
| `shelf.break_brew` | Saved with the World. Break drops ingredients. |
| `shelf.break_done` | Occupied until empty. Break drops {number} potions. |
| `shelf.break_done.one` | Occupied until empty. Break drops 1 potion. |
| `item.miners_potion` | Miner’s potion |
| `item.miners_potion.card` | Dig a quarter faster. |
| `item.glow_potion` | Glow potion |
| `item.steady_potion` | Steady potion |

For Dot reuse `help.talk`, `ask.shop`, `help.choose`, `help.close`, `shop.buy`, `shop.coins`, `shop.price` and the singular forms, `item.map_letter` and its card, `refuse.coins`, `refuse.coins.one`, `refuse.bag_full`, `room.lives`, `room.since`, `room.count`, `place.sunk_streets`, `place.long_meadow` and the distance keys. Keep the name Dot.

| Proposed key | Text |
|---|---|
| `ask.job` | A job for us? |
| `dot.letter` | Deliver the last letter |
| `dot.door` | Take it to the marked door in another land. |
| `dot.changed` | The letter has a new address. |
| `dot.no_door` | We need a door in another land, 150 Blocks away or more. |
| `dot.each` | For each of us |
| `dot.shared` | Anyone here can finish it. Take your time. |
| `dot.take` | Take the job |
| `item.notice_board` | Notice board |
| `shop.dot_only_sells` | Dot only sells. Crumb takes everything. |
| `shop.changed` | The price changed. Check it before you buy. |
| `wish.count` | {number} of 4 wishes |
| `wish.happy` | Happy |
| `wish.near` | {resident} nearby |
| `wish.extra` | 3 extra furnishings |
| `wish.outside` | Lamp outside |
| `wish.off` | {number}% off |
| `wish.lit` | Great Lamp lit |
| `wish.absent` | No Great Lamp here yet. |
| `wish.needs` | Within 60 Blocks, house one happy Resident or any two. |

For jobs use `who.of` for counts, `quest.reward`, `pickup.line`, `quest.reward_coins`, `quest.reward_owed`, `help.choose`, `help.close` and `menu.back`. Use the named Mob, plant or land on its own line, so the goal fits with long names.

| Proposed key | Text |
|---|---|
| `dot.active` | We have a job already. |
| `dot.none` | No job today. Try again next Bright. |
| `dot.done` | Job done. Come back next Bright. |
| `dot.fifth` | An Outfit piece for each of us, too. |
| `dot.lamps` | Light the street |
| `dot.lamps.do` | Light 5 dead street lamps in the Lamp Streets. |
| `dot.post` | Right address |
| `dot.post.do` | Bring 3 of the Lost Postman's letters to their doors. |
| `dot.mob` | Somebody complains |
| `dot.mob.do` | Defeat 15 of these. |
| `dot.plant` | For the window box |
| `dot.plant.do` | Bring Dot 10 of these plants. |
| `dot.give` | Hand over the plants |
| `dot.signs` | What does it say? |
| `dot.signs.do` | Read 2 signs nobody here has read. |
| `dot.pairs` | Lost and found |
| `dot.pairs.do` | Find 5 pairs in one Night of Lost Things. |
| `dot.lids` | Three lids |
| `dot.lids.do` | Open 3 different chests in one land. |
| `dot.floor` | Mind the floor |
| `dot.floor.do` | Cross the Sunk Ballroom on the chandeliers. |
