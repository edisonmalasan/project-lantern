# Going home · Game Director review

**MEND** [the build ticket](ticket-going-home.md) before coding. Keep the three seconds. The [way out of a hole](world.md#the-checks) should cost nothing and take only the player who asked. Two things can go wrong today. A shot can reach farther than the danger check, and leaving can send a friend's Ghost away.

## What to build first

For the [first evening](first-unity-playtest.md), make four pieces from §6. Keep the tests when joining slices.

1. **1** — Find safe ground by the last lamp. Keep the normal touch list, including beds. No change to saves.
2. **2 + 3** — One fresh press, one use. Keep the Host clock, interruptions and checks for a thread at either end.
3. **5a + 5b** — Test the request through arrival together. Keep the release at 2.99 s, delayed replies, two arrivals at one lamp and missing ground.
4. **6** — Show the ring and the reason. After the swing home, touch the first lamp, dig a hole and try cancelling and finishing on both PCs. Check that holding a friend spends the press even when both have full Light. Nobody needs to lose Light to prove this.

Keep **4** for the first build with danger or deliveries. Add each check with its feature. Join **7a + 7b** as “Rest and remember” and keep **8** for the Latchkey. Leave sleep, the key and their prompts out of the first evening.

## What must change

- **Heal (§§1, 5).** Keep [one job per press](screens-two.md). Healing, giving Light and Big Spark spend it even if interrupted. At full health show “Hold 3 seconds to return to your last lamp.” When hurt and short of Light show “Too little Light to heal. Hold 3 seconds to return to your last lamp.” Show the bound button and ring immediately. If the Host finds you can heal, stay put and say “Release and press again to heal.” Never start either action on that same hold.
- **Danger (§2).** Keep the boss, Night, cargo and 5-second damage checks. For a visible Mob warning or attacking, use the greater of 8 Blocks and its attack reach. A [Moth Lamp](../../game/Assets/Lantern/Rules/Mob.cs) firing from 9 and a Postman firing from 11 must interrupt even at 2.99 s. Keep the stone wall and mere pursuit exceptions. Name the load, for example “Deliver the letter first.”
- **Friends (§§2, 4).** Before each move, refuse if it would leave a Ghost with no standing friend within [60 Blocks](modes-and-together.md#2-falling). Say “Help your friend's Ghost first.” Test two helpers leaving together. Only the first may leave if the second is now needed. Standing friends can split up freely. Show nearby friends a small lamp or bed over the traveller while the ring fills. Clear it silently on cancellation. On arrival play one ordinary landing sound nearby. Never fake a lamp touch or a heal.
- **Destination (§§3–5).** Keep [decision 23](../decisions.md) and the [bed rule](modes-and-together.md#2-falling). Rest by deliberate Interact sets the last bed slept in here. Walking past changes only where you wake. Say “Rest here to set your bed.” The key card should read “Going home takes you to your bed. If you cannot use it, you return to your last lamp.” Preview the actual choice, including fallback. If that destination changes during the hold, cancel with “Your way home changed. Try again.” Test a friend removing the bed at 2.99 s.

The return can save a walk back with ore. Allow it. A lamp you passed in the cellar can bring you back **there**, so never promise Base. Keep [chosen travel and visits to friends](../design.md) separate. No destination list and no need to prove you are trapped.
