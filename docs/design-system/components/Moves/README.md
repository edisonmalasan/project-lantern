Every move of a Lantern Spirit, at the speed of the game.

- Legs, arms and head follow keyframes. Coat and fire are springs that react to speed, so they never need drawing by hand. Each tongue of fire is one of three drawings, turned and stretched at its root.
- A swing hits from its first frame, so it has no wind-up. The follow-through carries the weight instead.
- A swing or a throw can play over a run or a jump: `Puppet.act()` moves the arms and body while the legs go on.
- The numbers are in `art/mask-motion.js` (`clipsFor`, `FIRE_FEEL`) and, for legs and coat, in `art/lantern-motion.js` (`CLIPS`, `FEEL`).
