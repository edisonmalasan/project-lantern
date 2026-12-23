Every move of a Lantern Spirit, at the speed of the game.

- Legs, arms and head follow keyframes. Cloak, lamp ring and flame are springs that react to speed, so they never need drawing by hand.
- A swing hits from its first frame, so it has no wind-up. The follow-through carries the weight instead.
- A swing or a throw can play over a run or a jump: `Puppet.act()` moves the arms and body while the legs go on.
- The numbers are in `art/lantern-motion.js`, under `CLIPS` and `FEEL`.
