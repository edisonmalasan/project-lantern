# Step 3 traps · Art Director review of df53f028

Keep the designs. The heavy ink, two planes of iron, worn brass and wax belong beside the [Pin organ and Trip thread](pictures/traps.png). All four read by shape beside Wick and Reed at 77 px per Block in Bright, Dim and one-third grey. Two colour calls in [my earlier brief](painted-bosses-and-traps.md) need correcting to reserve danger colours for places that hurt.

## [Spring plate](pictures/spring-plate.png) · MEND

The raised tread sinks, then the coil opens clearly on floor and wall. Only bodies still touching at 0.50 s launch. The [rules](../sandbox/step-3-numbers.md) give no hit. Replace Snare orange in `spring-plate-warn-1-light` and `spring-plate-warn-2-light` with pale steel `#94abb3`. Keep the ink, direction and own light. Remove their exemption in [warning()](tools/traps-step3.mjs).

## [Hour weight](pictures/hour-weight.png) · MEND

The hanging dial, open drop lane and teeth on all four rolling edges read well. I tested the [assembly’s](traps.md#step-3) 3 × 2 moving casting. The 3 × 3 room mark includes its suspension. At half opacity or above, the top and bottom rows cover only 181 of 231 px, leaving 25 px clear at each corner. Fill the `hour-weight-body` quarter out to 240 × 160 source px. Keep the bevel inside and meet `hour-weight-warn-rim` and `hour-weight-side` at the corners.

In [weight()](tools/trap-moves.mjs), finish taking up slack before 0.90 s. At release it puts the drum 12 screen pixels below the supplied centre. Document `x,y` as Block offsets from the hanging centre, right and down, and `gap` from lower face to floor in Blocks. Add release and 1.00 s fall to the proof.

## [Steam valve](pictures/steam-valve.png) · MEND

Wisp, hollow arrows and solid jet are distinct. All three jet frames fill exactly 77 × 462 px from the mouth for the live 0.70–2.20 s interval. Sweep pink sits 7–18 source px inside the safe nozzle. Move just the three `steam-valve-warn-1-light` through `-3-light` overlays from local y = −160 to −186 before rotation. Keep the metal and twelve jet pieces fixed.

## [Popper mine](pictures/popper-mine.png) · MEND

The tall fuse shortens inside a steady circle. At 0.90 s [mine()](tools/trap-moves.mjs) drops the circle and `popper-mine-burst-1` reaches only 47 px. Keep the 400-source-pixel circle centred on the fuse cell through that single hit frame (192.5 px inclusive). Clear it on the next tick. Replace Slam red in `popper-mine-burst-2` with pale steel and remove its colour exemption. Show 0.90 s in the proof. The 3 × 3 dig stays separate.

## Shared checks

`node docs/design-system/tools/traps.mjs check` passed. All 45 [cuts and hinges](art/first-world/traps-step3.json) match the [sheet](art/first-world/traps-step3.png). Ordinary cuts cleared 11.17 across all light tests. The assembly order is clear. These checks use the saved art and scripted poses. The old hook and thread clear 8 in the comparison picture. Neither appears on this sheet.

Both players clear 8. Wick’s gold hand reaches 9.54 from Snare in the Bright weight proof, below [Wick’s 12](style.md#what-stays-legible). Cool the shared figure’s gold midtones and recheck all four proofs after scaling. Keep the flame.
