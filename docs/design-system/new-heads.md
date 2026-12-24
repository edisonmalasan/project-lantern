# New heads and hands: what has to be drawn again

For the Artist, by the Art Director, 2026-12-24. The rules are in [README.md](README.md#the-players-mask-flame-and-hands). The approved sketch is number 1 in [mask-or-hair.html](../concepts/heads/mask-or-hair.html), its code in `docs/concepts/heads/source/`.

**Order:** sheet 1, PASS by the Art Director, **a look by the user**, then sheet 2, then everything else.

## Sheet 1: the four, standing

**PASS by the Art Director, 2026-12-24:** `pictures/heads-1.png`, branch `art/masks-sheet-1`, 65e6e77. **Now it waits for the user's look;** sheet 2 does not begin before that. What follows is the brief it was drawn from.

One picture of 1920 x 1080. All at game size: 77 pixels for a Block, the figure at 0.8.

1. **Black shapes:** the four with flame at full health; the four at the last flame; the four masks alone without flame.
2. **In colour on six grounds:** dark cave, the city, green land by day (bright sky, grass), white snow, yellow sand, open blue sky. All four on each.
3. **Twice as large:** the four in the cave and on snow, for eyes, edge and hands.

### What is right in the sketch, keep it

I looked at it at game size on all six grounds. The players are seen on every one, the eyes hold, and the four black shapes differ at once. The dark coats and the outline do that on snow and sand, the fire does it in the cave.

### What has to become better

| | Now | Wanted |
|---|---|---|
| All flames | Even, smooth locks, like combed hair | Fire: unequal tongues, some torn off, no lock beside its twin. From nine, six and five pieces to **four tongues at most** |
| Wick | Golden spikes standing up | Lower and wilder at the sides, one high tongue, leaning back. Tips brown-gold: today the way from gold to brown comes as near as 10 to a Snare's orange; 12 is the least |
| Glim | Blue, swept back in even spikes | One long tail that thins out and breaks up, the two short ones clearly smaller |
| Reed | Two locks hang down beside the mask like braids | Fire does not hang. Let them blow back, or leave them out |
| Tallow | An even star with points all round | A mane: longer above and behind, short under the chin, never the same length twice |
| Masks of Wick and Tallow | At game size nearly the same dark face | Wick's smooth and round, Tallow's clearly wider, with three or four large notches |
| Marks inside the masks | Fine lines that blur | At most three, larger |
| The loose thread in the hand | White, gone in front of snow and sky | With its dark edge |
| Glow round the figure | A smudge on snow | A quarter as strong by day |

## Sheet 2, after the user's look

- The other nine poses, and a new one: **bent forward in a gap 1 Block high.**
- The flame at five, three and one flames of health; ducking under a roof 2 Blocks and 1.5 Blocks high.
- The four Ghosts: floating, and half revived.
- Eyes at rest are a little stern already, so "fierce" must be clearly another shape. The hand's distance from the middle of the body, measured in the leaning poses (standing: 0.44).
- Two masks with each other's flame, to prove that they can be chosen freely.
- One brow plate in its three widths on the four masks, and one hat, to prove the rule about what is worn. More are not drawn now.

## After that: everything that still shows a lamp head

| What | Where |
|---|---|
| Heads, flame, hands, arms, Ghost | `art/lantern-art.js` (`HEAD`, `HEART`, `flame`, `head`, `ghost`, the arm in `spirit`) |
| Parts for Unity: tongues, mask, eyes, hands, embers instead of glass, front, hood and loose | `art/lantern-rig.js`, `tools/build-parts.mjs`; then `Resources/Figures`, all four players |
| Movement: four tongues that follow late, sparks, ducking | `art/lantern-motion.js`. The C# side (`SpiritMotion.cs`, `SpiritRig.cs`, `SpiritFigure.cs`) is the Lead Programmer's, and `check-csharp.mjs` must agree again |
| Where your own thread begins: a new point `Hand`. `Heart` stays, for a friend's thread | `heartOf`, `HEART`, `SpiritFigure`; tell the Lead Programmer when `Hand` exists, and `LanternTether` follows. `SpiritRig.Most` (26 pictures) must go up |
| Health display: the badge with the head, lit and as a Ghost | `art/hud.js`, `art/world-art.js` (`playerHud`), `tools/build-hud.mjs`, `Resources/Hud`. The five flames in cradles stay |
| Arrow to a friend, sign on the map, sign over the head | `friend-arrow` in step 1's small signs: the mask with its flame as one filled shape, clear at 24 pixels |
| Components and their texts | `components/`: Spirits, Moves, Ghost, PlayerDisplay, Fight, Tether, Weapons, Menu, Prompt, Cover, `bundle.js`, `index.html` |
| Pictures | `pictures/`: `spirits`, `four`, `fight`, `ghost`, `snare`, `snare-mark`, `slam`, `sweep`, `sweep-warning`, `toll`, `weak-point`, `hud`, and all `game-*` with a player in them |
| Contact sheets of step 1 with a player for size | Only when one is made again anyway |

**Not yours, passed to others through the Producer:** the screen for making a character still offers 8 lamps, 3 kinds of glass and white enamel (`docs/sandbox/screens-two.md`); Armour still speaks of a *lamp cage* (`weapons-and-rarity.md`); found lamps, glasses and metals (`filling-gaps.md`).

## Left over from step 1

Three built back walls without a picture: stone, brick, glass. Between sheets, while somebody else looks at something.
