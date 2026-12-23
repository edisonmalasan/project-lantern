# The Tether between two players

Status: accepted by the lead agent for issue #7, 2026-12-23, and built for it the same day. It is tested in Unity between a Host and a Guest on a simulated bad connection. **Nobody has played it yet**, so the developer has not judged the feel. It extends the hook Tether from issue #5. Terms are in [GLOSSARY.md](../GLOSSARY.md).

The code is `LanternTether.Friend.cs`, `LanternTether.Light.cs`, `FriendTarget.cs` and `FriendPull.cs` in `game/Assets/Lantern/Runtime/Tether/`. Passing Light and helping a Ghost (section 6) were added for issue #10.

In this document the **holder** is the player whose thread it is, and the **friend** is the player it is attached to.

## 1. Options and recommendation

| Option | Good | Bad |
|---|---|---|
| **Two-way limited spring** (the spec's first choice) | Both feel each other's weight | A loop: each reacts to an old picture of the other. Safe settings depend on the connection |
| **One physics joint, run by the Host** | Exact | The Guest's own movement would lag or snap. Goes against [ADR 0001](adr/0001-players-own-their-movement.md) |
| **One-way Tether** (the spec's one-sided anchor) | No loop. Same swing as on a hook. The friend's fighting is never disturbed | The friend does not feel the holder's weight |

**Recommendation: build the one-way Tether first.** Only the holder is moved by the thread. The friend is moved only by a **tap**, which is one short pull with a fixed end. The spring's useful idea stays: the pull on the holder has a limit.

This swaps the order in the spec (#1), which tries the spring first. A well-damped spring did survive my simulation, so this is a choice for safety and simplicity, not proof that a spring must fail.

## 2. The rules

**Each PC moves only its own player. The Host decides which Tethers exist. The friend's PC has the last word on being pulled.**

| Situation | What happens |
|---|---|
| Friend stands | The holder swings exactly as on a hook. The friend feels nothing |
| Friend runs, falls or swings on a hook | The holder is towed, within the limits below. The thread is slack when the friend comes closer |
| Both in the air | The same. The friend's fall is unchanged, so two falling players do not hold each other up |
| Both press at once | Only one Tether may join two players. The first request to reach the Host wins and the other is refused. With more players, refuse any Tether that would close a ring |
| Tap: let go within 0.18 s | The thread ends and the friend's PC pulls the friend towards the holder. If the friend is already hanging from you, your button does only this (still on letting go) |
| A friend and a hook are both near | The usual aim decides. Point within `friendPointDegrees` of the friend with the mouse or right stick and the friend wins |
| Someone becomes a Ghost | The Host ends every Tether to or from them. A new press can then hold the Ghost (section 6) |

**The holder's PC, every physics step:**

1. Move a private **tie point** towards the friend's drawn position with `Vector2.SmoothDamp` (`friendSmoothing`, at most `maxSpeed`). Never swing from the drawn position itself: it moves once per frame, so a steady run of 9 looks like anything from 4.5 to 18 when read in physics steps.
2. Swing as on a hook, but with speed measured relative to the tie point. Leave out the hook's "arriving speed carries into the swing" (`speedKeptWhenCaught`): with a moving friend it can throw a player who was still.
3. Limit how much the thread changes the speed in one step to `friendPullLimit` × 0.02 s. What is left over becomes stretch, taken back at `friendCatchUp`.
4. Limit the total speed to `maxSpeed`.

A hook swing stops dead against a wall or ceiling. A swing from a friend does not: ordinary movement stops at the wall, and the thread stretches until it breaks.

**The pull, on the friend's PC**, is an `IMovementControl`, not a push. A single push cannot do the job: rising 6 units needs √(2 × 54 × 6) = 25 units per second, above the limit of 22. The friend goes **straight up until level with the holder, then across**. A straight line catches under the edge of the ledge the holder stands on. It ends near the holder, after `pullTime`, or on the friend's jump, dash or knockback. It is ignored during a dash, a paused game, or the 0.5 s after a break.

The place to go to is taken once, as the pull starts. A friend already higher than it flies straight there. "Near the holder" counts only once level, or the friend would drop off below the edge. A pull takes over from anything else moving the friend, a hook swing or a knockback included. A friend pulled off the floor can still make an ordinary late jump in the first 0.1 s.

An accepted pull cancels the friend's heal, keeping the Light, and none can start until the pull is over: healing means almost standing still ([first-fight.md](first-fight.md)). A Heal still held then starts a new one from zero.

### Messages

All are reliable: they can be late but not lost. Positions keep using `NetworkTransform`, unreliable, 30 times a second. Each attachment has an `id` that counts up, so a late message cannot end a newer Tether.

| Message | From → to | Meaning |
|---|---|---|
| `ShareAttach(owner, number, id)` | holder → Host | "I attached." The Host first clears this holder's old link, even if it then refuses |
| `ShareDetach(id)` | holder → Host | "I let go" |
| `RequestPull(friend)` | holder → Host | Sent instead of `ShareDetach` after a tap |
| `ShakeOff()` | friend → Host | "Whoever holds me, stop." Sent on a jump, dash or instant move while their screen shows a thread on them, and whenever a pull of theirs ends |
| `EndTether(id, refused)` | Host → holder | Refused, or ended by someone else |
| `Pull(holder)` | Host → everyone, on the friend | The friend's PC moves; the others draw the thread for `pullTime` |
| `PullOver()` | Host → everyone but the friend | Sent on each `ShakeOff`: a pull that ended early stops being drawn |
| `link` (exists, add `id`) | Host → everyone | What to draw, also for late joiners |

`EndTether` is needed as well as `link`. An attach and its end within one network tick may be merged, and the holder would never hear that it ended.

### What each side sees

- **Holder:** everything at once. After a tap, the thread flies out for about 0.25 s, which hides the wait for the pull to begin.
- **Friend:** the thread appears after about 0.1 s, with a glow and sound. The holder is drawn where they were. If the friend stands still this is right. If the friend runs, the holder seems to trail behind (section 7).

### Why the two views cannot feed each other

At 150 ms round trip a friend is drawn about **0.21 s** in the past: 0.075 s of travel, the rest waiting for network ticks and smoothing. Error = delay × speed:

| Friend | Speed | Drawn behind by |
|---|---|---|
| Runs | 9 | 1.9 units |
| Falls | 20 | 4.2 units |
| Swings at the limit | 22 | 4.6 units |

- **Two-way spring:** a loop. Holding a hanging player (gravity 50) with 1 unit of sag needs a stiffness of 50 to 60. Delay adds energy like negative damping of about stiffness × delay = 60 × 0.21 ≈ 13 per second, so it needs about that much real damping, and more on a worse connection.
- **One-way:** the holder's position never changes the friend's movement, so delay makes the picture late but cannot build up. The remaining ways back are closed: two Tethers at once is refused, and a pull ends the Tethers joining the pair, happens one at a time and lasts at most 0.5 s.
- **Pull limit:** the thread adds at most 250 × 0.02 = 5 units per second in one step. Holding a circle at full speed needs 22² ÷ length + 50, so threads shorter than about 2.4 units stretch a little at top speed.
- **Break distance** uses what the holder sees, so delay adds nothing to it. The Host does not check distance: with both views late, a fair limit would be about 17 units.

## 3. How it always ends

| Cause | Who decides | Result |
|---|---|---|
| Holder lets go, jumps, dashes or pauses | Holder's PC | At once, keeping speed |
| Friend jumps or dashes | Friend's PC | A pull stops at once. The holder drops about 0.1 s later through `ShakeOff` and `EndTether` |
| Farther than `reach × breakStretch` = 9 | Holder's PC | At once |
| Holder is knocked back, falls into a `FallReturn`, or is moved instantly | Holder's PC | At once |
| Friend is knocked back | Nobody | It holds, unless stretched too far |
| Friend is moved instantly | Friend's PC | Sends `ShakeOff` |
| Refused, both at once, friend or holder becomes a Ghost, held Ghost is revived, restart | Host | `EndTether`. A restart calls `EndTethers()` |
| While the screens fade for a restart | Each PC | No thread starts, and a pull is ignored or stops |
| Holder or friend disconnects or leaves | Host, when their player is removed | `link` cleared; the other PC sees its target vanish and lets go |
| Host leaves | Everyone | The session ends |

**Nobody can stay stuck**, because each PC can free its own player without waiting for a message:

- The holder only has to let go of the button. After a refusal, a new press is needed.
- The friend is never moved by a held thread. A pull has its own timer on the friend's PC.
- If a connection goes silent, `GameSession` removes the player after 8 s. Until then the holder hangs from a still friend and can let go.
- Safety net: if a holder's PC and `link` disagree for more than 1 s of real time, the holder lets go and sends `ShareDetach` again.

**The 0.5 s rule** (`reattachDelay`). After any ending, that friend cannot be attached to or pulled. The Host and the friend's PC each time it, and either may refuse. A pull counts as 0.5 s of pull **plus** 0.5 s free, and the free time starts again when the pull really ends. Constant tapping moved a friend 21% of the time in simulation, and the friend can cancel every pull.

- The holder's PC waits too: it does not highlight or attach to the friend for 0.5 s after letting go, or 1 s after its own tap. Without this the holder would swing for a moment and then be refused. A refusal starts no wait.
- The friend's PC times only its own jumps, dashes, moves and pulls, and allows 0.1 s for an uneven connection. The Host times every ending.

**Same moment:** if a pull meets the friend's jump or dash, the friend wins. If both tap, the Host performs only the first pull.

## 4. Starting numbers

Keep from `TetherSettings`: `reach` 6, `breakStretch` 1.5, `minLength` 1.5, `maxSpeed` 22, and the swing values. Add, in units and seconds:

| Name | Start | Meaning |
|---|---|---|
| `friendSmoothing` | 0.06 | `SmoothDamp` time of the tie point |
| `friendPullLimit` | 250 | Most the thread can change the holder's speed, per second |
| `friendCatchUp` | 6 | Speed at which stretch is taken back |
| `tapTime` | 0.18 | Letting go sooner is a tap |
| `pullSpeed` | 18 | Speed of a pulled friend |
| `pullTime` | 0.5 | Longest pull |
| `pullStop` | 1.2 | Distance from the holder at which it ends |
| `pullEndSpeed` | 8 | Most speed kept afterwards |
| `pullAimHeight` | 0.5 | Aim this far above the holder, to clear the ledge |
| `reattachDelay` | 0.5 | Free time after any ending |
| `friendPointDegrees` | 10 | Pointing this close to a friend chooses them over a hook |
| `attachSoundVolume` | 0.5 | Loudness of the friend's chime |
| `lightPassAmount` | 3 | Most Light moved by one press of heal |
| `lightPassSeconds` | 0.8 | How long heal is held before it moves |
| `lightPassColor` | gold | The thread's colour meanwhile |
| `lightPassWidth` | 0.22 | Its width meanwhile, so colour is not the only sign |

`tetheredReviveSeconds` (1.5) is in `FallSettings`, with the other revive numbers.

## 5. Tests

Use `HostGuestRig` with `SimulateBadConnection()`, and run each with the Host and then the Guest as holder. They are in `FriendTetherTests` and `FriendTetherRandomTests`. The random test uses seed 1; set `LANTERN_TETHER_SEEDS` (for example `1,2,3,4,5`) to run others.

| Test | Limit |
|---|---|
| **Two minutes of random movement**, printed seed, both players running, jumping, dashing, holding and tapping | While tethered or pulled: speed ≤ 22.01. While tethered: speed change in one step in the air ≤ 6.5, not counting landings, walls or own presses; distance seen by the holder ≤ 9.5. Holder and `link` disagree ≤ 1 s. No pull > 0.54 s. At least 5 s tethered, or the test proves nothing. After both let go, no Tether or line within 1 s |
| Swing from a standing friend | Same path as a hook within 0.1 units for 3 s, starting with the thread tight; the friend does not move |
| Friend runs, falls, swings on a hook | Speed change ≤ 6.5 per step, stretch ≤ 2.5 |
| Tap from a ledge: friend level, falling beside it, on the floor below its edge, hanging | On the ledge within 1.2 s of the tap |
| Friend jumps, then dashes | A pull stops the same step; the holder is free within 0.4 s |
| Both hold, then both tap, in the same step | One Tether left within 0.5 s; exactly one pull |
| Attach again after each ending | Refused 0.4 s and allowed 1 s after the ending; for a pull, count from its end. To test the Host alone the holder's own wait is switched off; a Guest then asks at 0.3 s, as the request takes about 0.1 s to arrive |
| Every row of section 3 | Both screens show nothing within 1 s; the player runs normally |
| Friend disconnects mid-swing and mid-pull | The other is free within 0.5 s of the removal |

Traps:

- An ordinary jump out of a dash already reaches 27.7, so apply the speed limit only while the Tether is acting.
- `TetherTarget.All` is shared by the Host and Guest in one process. Skip targets that belong to another `NetworkManager`.
- When a friend is removed, `link.Owner` becomes empty and `TetherTarget.Find` would look for a room hook with the same number. Give friends a number that no hook uses.

## 6. Passing Light and helping a Ghost

**Passing Light.** Hold heal while the thread is on a standing friend. The holder's PC asks, and keeps that press away from healing until heal is let go, even if the thread drops, so nobody heals by accident. The Host waits `lightPassSeconds`, then, if the same link `id` is still there and both stand, moves `min(lightPassAmount, holder's Light, friend's room)` in one step. Letting go of heal or the thread, or anything else that ends the thread, moves nothing. The thread is gold and wider meanwhile, on both screens. One press passes once. The holder need not stand still or be hurt, and nor need the friend.

**Holding a Ghost.** A Ghost is chosen like a friend. The thread only joins the two: the holder runs as usual, with no swing. Jump and dash drop it and still jump and dash; so does a knockback, a pause, an instant move or anything else taking over the holder's movement. Standing within revive distance, the holder revives in `tetheredReviveSeconds` instead of `reviveSeconds`. A Ghost cannot hold anyone.

**Pulling a Ghost.** The same tap. The Ghost's PC moves the Ghost, and jump or dash stops the pull. A Ghost stops where the pull ends, instead of keeping speed, so it stays within its friend's reach.

**For the boss (#8):**

- **Snare:** the same tap. The Host is told through `LanternTether.PulledByFriend` once a pull is allowed. While the owner's `HeldFast` is true, jumping and dashing do not refuse the rescue.
- **Weak point:** a `TetherTarget` on the boss's networked object. On the Host, a player is on it while their `LanternTether.Shown` is that target.

| Test (`FriendTetherSupportTests`, Host and Guest each as holder) | Expect |
|---|---|
| Pass Light | 3 moves after 0.8 s; the sum is the same on both screens |
| Giver has 2; friend has 8; friend has 9; giver has none | Moves 2; 1; 0; 0 |
| Interrupted by either player, a fall or the Host | Nothing moves |
| Thread dropped with heal still held | No heal until a new press |
| Hold a Ghost, run, jump | No swing; the jump is ordinary and drops the thread |
| Revive | About 1.5 s tethered, 2.5 s not |
| Tap a Ghost on the floor or above | Ends within revive distance and stays |
| Ghost jumps or dashes during a pull | Stops; no new pull for 0.5 s |

**More than two players (not built):** `FriendSideStep` remembers only one holder, so with 3 or 4 players a friend must track, hear and shake off every holder.

## 7. What only people can judge

| If it feels bad like this | Try first |
|---|---|
| The friend sees the holder trail behind. **The biggest open question:** in simulation the thread looked up to 4.3 units too long when the friend ran, and 7.6 when falling | On the friend's screen only, shift the drawn holder by how far the friend moved in the last 0.4 s |
| Swings end too often because a fighting friend keeps jumping | Let only dash shake a holder off. The friend is not held, so they lose nothing. This changes [first-fight.md](first-fight.md), so ask first |
| Being towed is jerky, or feels like rubber | Raise `friendSmoothing` to 0.1 for jerky; raise `friendPullLimit` to 350 for rubber |
| The pull feels late (about 0.23 s) | A stronger throw animation and sound, then a higher `pullSpeed` |
| "I cannot feel my friend" | A small lean and sound on the friend. Only then compare a two-way spring with strong damping |

## How this was checked

A throwaway Python copy of the movement, the hook swing and FishNet's position smoothing: two PCs, 50 physics steps and 30 network ticks a second, 150 ms round trip, 2% loss. It is not Unity, and it cannot judge feel.

| Two minutes of random play | Runs | Top speed while tethered | Biggest usual jolt in one step (99.9%) | Longest holder/Host disagreement |
|---|---|---|---|---|
| **This proposal** | 50 | 22.0 | 6.1 | 0.32 s |
| Same, 300 ms and 10% loss | 20 | 22.0 | 6.1 | 0.70 s |
| Hook code pointed at a friend, unchanged | 50 | 22.0 | 22.3 | 0.32 s |
| Two-way spring, stiffness 60, damping 10 | 50 | 27.7 (a normal dash-jump) | 13.0 | 0.32 s |

- In a separate test of the spring alone at 0.21 s delay, damping 3 grew from 1.5 to 5 units of wobble and never settled. Damping 10 settled.
- With both players holding each other on the ground, neither could move away. That is why it is refused.
- The up-then-across pull put the friend on the ledge in every run of the four ledge cases in section 5. A straight pull managed only the level one. Nobody can be pulled up through a ledge.
- With the friend still, the swing followed the hook's path exactly.
- Disconnecting, Ghosts, `FallReturn` and knockback were reasoned through, not simulated.
