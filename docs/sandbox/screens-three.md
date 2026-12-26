# What the player sees in step 3

For [The long way down](roadmap.md), from the Game Designer's `step-3.md` at `1a67efde`, especially section 2. These are wireframes. The geography, figures and numbers in a particular picture stand in for a game in progress. Nothing here has been played.

Keep the [display and safe areas](screens-two.md#1-the-display), [one button table](screens-two.md#7-every-button-in-one-table) and [drawing rules](../design-system/style.md#light-movement-and-screens). The measurements below are at 1920 × 1080. Scale the whole picture by ⅔ at 1280 × 720, including the 27 px minimum (18 there). The drawings use Georgia and Segoe UI until the game's type is in place. At 125% and 150% grow the letters first, wrap and give rows more height. Never shrink a line to fit. A thin frame at all four corners always says what a press will do.

Each PC has its own selection. Only the front screen takes presses. Opening, changing device and returning leave one thing chosen. Release a held button before it can act again. A hit drops the whole stack **before drawing that hit**, even from a question. Restore aim, health, warnings and the picture of the blow together. No fade, delayed click, jump or attack from the press that was down. The World keeps going for everyone.

## 1. World map

3B, 3O and Q3. [The first sketch](screens-and-controls.md#map) showed a later game. Only the full map opens now. The small map, Long Thread and permission to travel to friends wait for step 4.

[![Four friends and Reed’s pin in the dark, controller, 1920 × 1080](look/step-3/map-1920.png)](look/step-3/map-1920.png)

[![Wick has opened the map again two seconds after a hit, keyboard, 1280 × 720](look/step-3/lamp-1280.png)](look/step-3/lamp-1280.png)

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
| Close | M, Escape or Tab | B, tap View or Start |

- A tap on a heading or name never falls through to the ground. A drag pans only, even if released on a lamp. For a still pointer use the quarter-second tap rule. Moving by a Spot with an arrow or a nudge can reach both outermost cells. No wrap at the edge.
- When choosing headings, move the four corners there and show the switch and restore prompts. Strike through a hidden sign. Return to the same Spot after a switch, on moving the stick or on pointing back into the World. Your white arrow and the row of people stay. Selecting a hidden friend shows that kind again. Hide the cycling hint when alone. With long names show faces alone above and the whole selected name below.
- Fit 2000 × 600 into 1800 × 540, from (60,230), or 1200 × 360 from (40,153) at 720p. Use the same scale both ways for old Worlds. Double it at each stop through 2×, 4×, 8×, 16×. Keep the chosen Spot under the pointer or frame where the edges permit. At large type put the legend and controls in two lines each and fit the World again in the space between. Keep the reason and Close on screen.
- Spots count from the lower left. At fit, the centre of (x,y) is at (60 + (x + ½) × 0.9, 770 − (y + ½) × 0.9). Undo pan, scale and the inverted height before taking the cell under the cursor. Only accept points inside the map. Sample the **same Spot** for its ink and hit test. At fit one pixel may span two Spots. Never blend known ground into an unseen neighbour. Zoom or nudge to separate them.
- Marks keep their size. At an edge move a mark inward and join it to its Spot with a hairline. Where marks touch, fan them apart the same way. If there is no room, show the first with a count. Space or stick press steps through **all** under the frame, then the ground. Show that hint in place of the friend hint while stacked. Keep the chosen identity through movement and new arrivals. If it goes, return to the ground and require a fresh press.

### What to draw

The hatch is unseen. Plain air, solid ground and the open cuts through it come only from Spots this character has seen lit in this World. From the start of a Visit, what **any** friend lights appears at once for everybody then present, even with the map shut or far away. Add it to each present character's record. On rejoining, keep your own record and get all current pins, then share new light. Never copy another player's earlier exploration or fill in the route to a friend.

| Sign | When the frame reaches it |
|---|---|
| Mask with cut-out eyes | [Face](screens-two.md#the-face-how-the-game-shows-who-somebody-is), name and distance in Blocks. White point over you, ember for a Ghost. A person over hatch gives away no terrain |
| Single cup, even at a boss's door | Known lamp. Empty bowl when out. Cannot take you anywhere |
| Two arms around a cup | Known Great Lamp. Name its land and show fire or an empty cup. See below |
| Arch, split stone, clasp | Known boss's place, shrine, chest. Never list what is inside, show a hidden boss or infer an unopened prize. A personal [map letter](screens-two.md#the-lost-postman-step-2-ticket-2t) keeps its fold for its reader only, even over hatch |
| Pennant | The owner's name and distance. Show their current face if here. Keep the name when they leave |
| Tied bundle | Only when that rule is in play. Keep the day with each of yours |

Use the same distance and singular as the [edge arrow](screens-two.md#arrows-to-friends-and-pings-at-the-edge-step-1). In plain sight or on hatch, press to put down a pin. On **your** pin press again to take it out. On another person's the line explains whose it is. You can place your own there too. Your pin takes priority on that Spot next time. On a lamp use the ground in the stack to pin it. A successful pin shows its pennant to everyone, even if the owner goes, the World closes or the next player has never been here. The Host checks the owner by character, never by name, player number or colour. No deletion from a double click or from holding A. Wait for the answer before another change.

### Travelling

Choose another burning [Great Lamp](crafting-and-home.md#great-lamps) from a burning one. The line offers Travel, free. Use the same press as pinning. If locked, show the lock, the action and one reason. A press there **never** sets a pin. A Ghost can read the map but cannot travel.

1. Check the departure, another destination, both fires and whether a boss is awake. On an unlit lamp show which condition is missing. One happy Resident or two housed Residents within 60 Blocks lights it. A second Great Lamp in the same land is refused at placement.
2. For 5 s after the most recent hit show whole seconds left, rounded up. At exactly 5 s clear the lock. No queued ride. Another hit closes the map and starts the wait afresh.
3. While asking, leave the frame on that lamp. The Host checks both ends again at departure. If a room goes or a boss wakes, stay put and show why. Close or a hit before departure cancels the pending choice. Once accepted, wait for the destination ground and safe footing before giving control back. Never draw a player falling through missing ground. Each traveller gets only their own answer.

**Try it with four.** One digs, one fights, one shops and one follows a pin. Have two put pins on the last Spot together. Leave and return in reverse order. Each can remove just their own. A late fourth sees both flags on hatch until a fresh light reaches there. Compare 4.99 and 5 seconds and lose a room while a Guest tries to leave. Repeat on each device, with a hit over a bag under the map. The first picture after the hit must show play.

## Decisions to check

| Owner | Proposal used in the sketches |
|---|---|
| Game Designer, 3B | Allow a pin on unseen ground and one per owner per Spot. Keep an owner name for a pin whose owner is away. A pin never reveals the Spot |
| Game Designer and Lead, 3O | Use the lamp's normal interaction reach to mean standing at it. Let the Host's departure decision settle a hit or close crossing the request. Refuse a Ghost the trip |

## Lines for the Writer

Drafts only. Buttons come from bindings. Keep the [step 1](words-step-1.md), [step 2](words-step-2.md) and [later](words-later.md) keys wherever possible. For the map reuse `help.close`, `friend.arrow`, both forms of `friend.arrow.far`, `item.lamp`, `object.unlit_lamp`, `chest.title` and existing land and place names.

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
| `map.great` | Great Lamp |
| `map.go` | Travel |
| `map.here` | Stand by a burning Great Lamp. |
| `map.another` | Choose another Great Lamp. |
| `map.out` | This Great Lamp is out. |
| `map.boss` | A boss is awake. |
| `map.hit` | Travel in {number} s. |
| `map.ghost` | Get up first. |
| `map.wait` | Waiting for safe ground. |
| `map.land_full` | This land has a Great Lamp already. |
