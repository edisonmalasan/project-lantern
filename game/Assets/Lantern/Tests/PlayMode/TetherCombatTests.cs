using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The Tether and combat together: what ends a swing, what stops one, and what works during it.</summary>
    public sealed class TetherCombatTests : CombatTestBase
    {
        // Straight above where the Guest stands, in reach from the floor, so "cannot attach" means something.
        private static readonly Vector2 HookPlace = new Vector2(4f, 5.4f);
        /// <summary>Hanging from the hook, clear of the floor.</summary>
        private static readonly Vector2 Hanging = new Vector2(4f, 1.2f);

        private ScriptedTether thread;
        private LanternTether tether, tetherOnHost;
        private GameObject hook;

        [SetUp]
        public void CreateThread() => thread = new ScriptedTether { Steer = Vector2.up };

        [TearDown]
        public void RemoveHook() => Object.Destroy(hook);

        [UnityTest]
        public IEnumerator AKnockbackEndsTheSwingAndIsFelt()
        {
            yield return HangFromTheHook();
            TrainingDummy dummy = null;
            yield return SpawnDummy(FarAway, (onHost, onGuest) => dummy = onGuest);

            Assert.IsTrue(guest.Touched(dummy, 1, (Vector2)guest.transform.position + Vector2.left));
            yield return Steps(1);

            Assert.IsFalse(tether.IsAttached, "the knockback ends the swing");
            CombatSettings combat = CombatSettings.Current;
            Assert.AreEqual(combat.knockbackSpeed, Movement(guest).Velocity.x, 0.1f, "pushed sideways");
            Assert.AreEqual(combat.knockbackUpSpeed, Movement(guest).Velocity.y, 0.1f, "and up");
            yield return NothingShown();

            thread.Press();
            yield return Steps(2);
            Assert.IsFalse(tether.IsAttached, "no catching a hook while being knocked back");

            thread.LetGo();
            yield return new WaitForSeconds(combat.knockbackSeconds);
            yield return Attach();
        }

        [UnityTest]
        public IEnumerator FallingEndsTheSwingAndAFallenPlayerCannotAttach()
        {
            yield return HangFromTheHook();

            Assert.IsTrue(guestOnHost.Hurt(CombatSettings.Current.maxHealth));
            yield return HostGuestRig.WaitUntil(() => guest.IsFallen, "the Guest to fall");
            yield return Steps(2);
            Assert.IsFalse(tether.IsAttached, "falling ends the swing");
            yield return NothingShown();

            yield return Refused("while fallen");

            guestOnHost.Restore();
            yield return HostGuestRig.WaitUntil(() => !guest.IsFallen, "the Guest to get up");
            yield return Attach();
        }

        [UnityTest]
        public IEnumerator AHealingPlayerStandsStillAndCannotAttach()
        {
            yield return HangFromTheHook();
            thread.LetGo();
            yield return Steps(1);
            Place(guest, GuestStart);
            guestOnHost.AddLight(CombatSettings.Current.healCost);
            Assert.IsTrue(guestOnHost.Hurt(1));
            yield return HostGuestRig.WaitUntil(
                () => guest.Health < CombatSettings.Current.maxHealth && guest.Light >= CombatSettings.Current.healCost,
                "the Guest to have something to heal");
            yield return Steps(5);

            guestInput.HealHeld = true;
            yield return Steps(2);
            Assert.IsTrue(guest.ShouldStandStill, "healing");
            yield return Refused("while healing");

            guestInput.HealHeld = false;
            yield return Steps(2);
            yield return Attach();

            // Starting to heal in mid-swing lets go.
            Place(guest, Hanging);
            yield return Steps(2);
            thread.LetGo();
            yield return Steps(1);
            yield return Attach();
            guestInput.HealHeld = true;
            yield return Steps(3);
            Assert.IsTrue(guest.ShouldStandStill, "healing");
            Assert.IsFalse(tether.IsAttached, "healing ends the swing");
            yield return NothingShown();
        }

        [UnityTest]
        public IEnumerator AHealStartedWithAJumpOrDashEndsTheSwingWithoutLaunching([Values] bool dash)
        {
            yield return HangFromTheHook();
            guestOnHost.AddLight(CombatSettings.Current.healCost);
            Assert.IsTrue(guestOnHost.Hurt(1));
            yield return HostGuestRig.WaitUntil(
                () => guest.Health < CombatSettings.Current.maxHealth && guest.Light >= CombatSettings.Current.healCost,
                "the Guest to have something to heal");
            yield return SwingFast();
            float speed = Movement(guest).Velocity.x;

            guestInput.HealHeld = true;
            Press(dash);
            yield return Steps(8);

            Assert.IsTrue(guest.ShouldStandStill, "healing");
            Assert.IsFalse(tether.IsAttached, "healing ends the swing");
            Assert.IsFalse(Movement(guest).IsGrounded, "too low to tell kept speed from none");
            Assert.Less(Movement(guest).Velocity.y, 0f, "no hop");
            Assert.Less(Mathf.Abs(Movement(guest).Velocity.x), speed / 2f, "the swing's speed is not kept");
            yield return NothingShown();
        }

        [UnityTest]
        public IEnumerator AHealThatCannotStartLeavesTheJumpOrDashAlone([Values] bool dash)
        {
            yield return HangFromTheHook();
            yield return SwingFast();

            // Full health, so there is nothing to heal.
            guestInput.HealHeld = true;
            Press(dash);
            yield return Steps(1);

            Assert.IsFalse(guest.ShouldStandStill, "nothing to heal");
            Assert.IsFalse(tether.IsAttached, "left the swing");
            if (dash)
                Assert.IsTrue(Movement(guest).IsDashing, "and dashed");
            else
                Assert.Greater(Movement(guest).Velocity.y, tether.Settings.releaseJumpSpeed - 2f, "with a hop");
        }

        [UnityTest]
        public IEnumerator TheBladeCanBeUsedWhileSwinging()
        {
            yield return HangFromTheHook();
            Damageable dummy = null;
            yield return SpawnDummy(new Vector2(5.3f, Hanging.y),
                (onHost, onGuest) => dummy = onHost.GetComponent<Damageable>());
            int health = dummy.Health;

            guestInput.PressAttack();

            yield return HostGuestRig.WaitUntil(() => dummy.Health < health, "the hit to count");
            Assert.IsTrue(tether.IsAttached, "a swing of the blade does not let go");
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ASwingOnATetherDoesNotLookLikeADashToAFriend()
        {
            yield return HangFromTheHook();
            var moves = new List<SpiritMove>();

            // Through the air, and at the lowest point of a swing that skims the floor.
            foreach (float height in new[] { Hanging.y, 0f })
            {
                yield return FlyOnTheHostsScreen(height, moves);
                Assert.IsNotNull(tetherOnHost.Shown, "The thread held all the time.");
                CollectionAssert.DoesNotContain(moves, SpiritMove.Dash, $"at height {height}");
            }

            // The same flight without a thread is a dash, so it was fast and level enough to be taken for one.
            thread.LetGo();
            yield return NothingShown();
            foreach (float height in new[] { Hanging.y, 0f })
            {
                yield return FlyOnTheHostsScreen(height, moves);
                CollectionAssert.Contains(moves, SpiritMove.Dash, $"at height {height}");
            }
        }

        /// <summary>
        /// Moves only the Host's picture of the Guest, level and nearly as fast as a dash, which is as fast as a
        /// Tether can swing. A real swing is this fast and level only for a moment.
        /// </summary>
        private IEnumerator FlyOnTheHostsScreen(float height, List<SpiritMove> moves)
        {
            var figure = guestOnHost.GetComponent<SpiritFigure>();
            float speed = Movement(guest).Settings.dashSpeed * 0.95f;
            // Further away than cameraCutDistance, so that getting there is not taken for speed.
            var from = new Vector2(20f, height);
            guestOnHost.transform.position = from;
            yield return null;
            moves.Clear();
            for (float startedAt = Time.time; Time.time < startedAt + 0.4f;)
            {
                // After its real place has arrived for this frame, and before the figure is drawn.
                guestOnHost.transform.position = from + Vector2.right * (speed * (Time.time - startedAt));
                yield return null;
                moves.Add(figure.Move);
            }
        }

        [UnityTest]
        public IEnumerator ADownHitBounceEndsTheSwingAndBounces()
        {
            yield return HangFromTheHook();
            yield return SpawnDummy(Hanging + Vector2.down * 1.3f, (onHost, onGuest) => { });
            Assert.IsTrue(tether.IsAttached);

            guestInput.Vertical = -1f;
            guestInput.PressAttack();
            yield return Steps(1);

            Assert.IsFalse(tether.IsAttached, "the bounce ends the swing");
            float bounce = CombatSettings.Current.downHitBounceSpeed;
            Assert.AreEqual(bounce, Movement(guest).Velocity.y, 2f, "and sends the Guest up");
            yield return Steps(5);
            Assert.Greater(guest.transform.position.y, Hanging.y + 0.5f);
            Assert.IsFalse(tether.IsAttached, "holding the button does not catch the hook again");
            yield return NothingShown();
        }

        [Test]
        public void NoControlIsBoundToTwoThingsThatAreUsed()
        {
            // The actions the game reads. Others in the asset are Unity's unused examples.
            var used = new[] { "Move", "Jump", "Dash", "Attack", "Heal", "Tether", "Aim" };
            var bound = new Dictionary<string, string>();
            foreach (string name in used)
            {
                foreach (InputBinding binding in InputSystem.actions.FindActionMap("Player", true)
                             .FindAction(name, true).bindings.Where(binding => !binding.isComposite))
                {
                    Assert.IsFalse(bound.TryGetValue(binding.effectivePath, out string other) && other != name,
                        $"{binding.effectivePath} is bound to {other} and {name}");
                    bound[binding.effectivePath] = name;
                }
            }
        }

        private IEnumerator HangFromTheHook()
        {
            hook = new GameObject("Hook");
            hook.transform.position = HookPlace;
            hook.AddComponent<TetherTarget>().Number = 500;
            yield return Connect();
            tether = guest.GetComponent<LanternTether>();
            tether.InputSource = thread;
            tetherOnHost = On(rig.Host, tether);
            Place(guest, Hanging);
            yield return Steps(2);
            yield return Attach();
            yield return HostGuestRig.WaitUntil(() => tetherOnHost.Shown != null, "the Host to see the Tether");
        }

        /// <summary>Swings down from the side, high above the floor, until moving fast.</summary>
        private IEnumerator SwingFast()
        {
            var from = new Vector2(1.5f, 3.9f);
            thread.LetGo();
            yield return Steps(1);
            Place(guest, from);
            yield return Steps(1);
            thread.Aim = (HookPlace - from).normalized;
            yield return Attach();
            for (int i = 0; i < 100 && Movement(guest).Velocity.x < 9f; i++)
                yield return Steps(1);
            Assert.GreaterOrEqual(Movement(guest).Velocity.x, 9f, "the swing");
        }

        private void Press(bool dash)
        {
            if (dash)
                guestInput.PressDash();
            else
                guestInput.PressJump();
        }

        private IEnumerator Attach()
        {
            thread.Press();
            yield return Steps(2);
            Assert.IsTrue(tether.IsAttached, "the Tether did not attach");
        }

        private IEnumerator Refused(string why)
        {
            thread.Press();
            yield return Steps(3);
            Assert.IsFalse(tether.IsAttached, $"attached {why}");
            Assert.IsNull(tether.Aimed, $"offered {why}");
            thread.LetGo();
            yield return Steps(1);
        }

        private IEnumerator NothingShown() => HostGuestRig.WaitUntil(
            () => tether.Shown == null && tetherOnHost.Shown == null
                && !tether.Line.enabled && !tetherOnHost.Line.enabled,
            "both screens to drop the Tether");
    }
}
