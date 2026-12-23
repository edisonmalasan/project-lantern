using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>
    /// The combat rig inside the boss's room: a Host and a Guest (the Guest at x = 4, the Host at x = -4) and
    /// the Bell, as each side sees it. Attacks only happen when a test asks, unless it changes the settings.
    /// </summary>
    public abstract class BellTestBase : CombatTestBase
    {
        /// <summary>A copy of the data file for this test to change. Both sides use it.</summary>
        protected BellSettings settings;
        /// <summary>The boss on the Host, and the Guest's copy of it.</summary>
        protected BellBoss bell, bellOnGuest;
        protected BossArena arena;

        [NUnit.Framework.SetUp]
        public void CopySettings()
        {
            settings = Object.Instantiate(Resources.Load<BellSettings>("BellSettings"));
            settings.firstAttackSeconds = 1000f;
            // No Snare unless a test asks for one, so that quick attacks are the ones that were there before.
            settings.firstSnareSeconds = 1000f;
            BellSettings.Override = settings;
        }

        [NUnit.Framework.TearDown]
        public void RemoveRoom()
        {
            foreach (BellBoss leftover in Object.FindObjectsByType<BellBoss>(FindObjectsInactive.Include))
                Object.Destroy(leftover.gameObject);
            if (arena != null)
                Object.Destroy(arena.gameObject);
            BellSettings.Override = null;
        }

        /// <summary>Makes every attack over in a moment and harmless, to watch many of them.</summary>
        protected void HurryUp()
        {
            settings.announceSeconds = settings.restSeconds = settings.firstAttackSeconds = 0.05f;
            settings.slamWarningSeconds = settings.sweepWarningSeconds = settings.tollWarningSeconds = 0.1f;
            settings.slamDropSeconds = settings.slamStuckSeconds = settings.slamRiseSeconds = 0.05f;
            settings.sweepRiseSeconds = settings.ringSpacingSeconds = 0.05f;
            settings.waveSpeed = settings.sweepSpeed = settings.ringSpeed = 100f;
            settings.slamDamage = settings.sweepDamage = settings.tollDamage = 0;
        }

        protected IEnumerator EnterArena(bool badConnection = false)
        {
            yield return Connect(badConnection);
            // Its floor lies where the test floor is, so the Lantern Spirits stay where they stand.
            arena = Object.Instantiate(Resources.Load<BossArena>("BossArena"), new Vector3(0f, -0.4f),
                Quaternion.identity);
            rig.AlsoForGuest(arena.gameObject);
            Physics2D.SyncTransforms();
            bell = arena.SpawnBell(rig.Host);
            yield return HostGuestRig.WaitUntil(
                () => rig.Guest.ClientManager.Objects.Spawned.ContainsKey(bell.ObjectId), "the Guest to see the boss");
            bellOnGuest = On(rig.Guest, bell);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Health > 0, "the Guest to learn the boss's health");
        }

        protected IEnumerator StartFight()
        {
            bell.StartFight();
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Phase == BellPhase.Fighting && bellOnGuest.Health == bell.Health
                    && bellOnGuest.Clapper.Health == bell.Clapper.Health,
                "the fight to start on both sides");
        }

        /// <summary>
        /// Breaks the Clapper and waits for the second phase on both sides. The Guest may hear that it broke a moment
        /// before they hear of the pause, so "broken and fighting" on their side alone can still be the first phase.
        /// </summary>
        protected IEnumerator BreakClapper()
        {
            bell.Clapper.TakeHit(bell.Clapper.Health, null);
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Breaking, "the pause to begin");
            yield return HostGuestRig.WaitUntil(
                () => bell.Phase == BellPhase.Fighting && bellOnGuest.Phase == BellPhase.Fighting
                    && bellOnGuest.IsClapperBroken, "the second phase on both sides");
        }

        protected IEnumerator GuestLeaves()
        {
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
        }

        /// <summary>Has the Host make an attack aimed at a player, and waits for the Guest to have it.</summary>
        protected IEnumerator Attack(BellMove move, LanternVitals targetOnHost, float[] gaps = null)
        {
            int number = bell.ForceAttack(move, targetOnHost, gaps);
            NUnit.Framework.Assert.Greater(number, 0, "The Host could not attack.");
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Pattern != null && bellOnGuest.Pattern.Order.Number == number,
                "the attack to reach the Guest");
        }

        /// <summary>Calls the script once per physics step until the Guest's copy of the attack is over.</summary>
        protected IEnumerator PlayOut(Action<BellPattern, float> script = null, float seconds = 12f)
        {
            float deadline = Time.time + seconds;
            while (bellOnGuest.Pattern != null || bell.Pattern != null)
            {
                NUnit.Framework.Assert.Less(Time.time, deadline, "The attack never ended.");
                if (bellOnGuest.Pattern != null)
                    script?.Invoke(bellOnGuest.Pattern, bellOnGuest.PatternTime);
                yield return new WaitForFixedUpdate();
            }
            // Time for the last report to reach the Host.
            yield return new WaitForSeconds(0.4f);
        }

        /// <summary>Keeps a Lantern Spirit in one place on every screen, also in the air.</summary>
        protected IEnumerator HoldAt(LanternVitals spirit, Vector2 there, float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Place(spirit, there);
                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>Where a Lantern Spirit is, measured like the attacks: from the middle of the floor.</summary>
        protected Vector2 InRoom(LanternVitals spirit) => spirit.transform.position - arena.transform.position;

        /// <summary>A drawn part of the Bell, by its name.</summary>
        protected static SpriteRenderer Part(BellBoss boss, string name) =>
            boss.GetComponentsInChildren<SpriteRenderer>(true).First(part => part.name == name);

        /// <summary>Presses dash towards one side, without running there afterwards.</summary>
        protected static void DashTowards(ScriptedInput input, float side)
        {
            input.Move = Mathf.Sign(side);
            input.PressDash();
        }

        /// <summary>Swings towards one side without moving: the stick is pushed too little to run.</summary>
        protected static void SwingTowards(ScriptedInput input, float side)
        {
            input.Move = 0.22f * Mathf.Sign(side);
            input.PressAttack();
        }
    }
}
