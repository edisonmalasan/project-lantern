using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// A scripted player alone against the whole fight, with the attacks chosen as in the game: it dodges,
    /// hits the stuck bell, breaks the Clapper and finishes through the weak point. Only the health is low.
    /// </summary>
    public sealed class BellSoloTests : BellTestBase
    {
        private int dashedRings, attack;
        private float nextSwingAt;

        [UnityTest]
        public IEnumerator ALonePlayerCanBeatTheBoss()
        {
            // Eight swings in all: a swing that hurts the Clapper does not hurt the Bell.
            settings.soloHealth = 5;
            settings.soloClapperHealth = 3;
            settings.firstAttackSeconds = 0.3f;
            settings.restSeconds = 0.3f;
            // The same choice of attacks on every run.
            Random.InitState(1);
            yield return EnterArena();
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Host to be alone");
            bool broke = false;
            bell.StartFight();

            float deadline = Time.time + 90f;
            while (bell.Phase != BellPhase.Defeated)
            {
                Assert.Less(Time.time, deadline, $"Not beaten: {bell.Health} health left.");
                Assert.IsFalse(host.IsFallen, $"The player fell with {bell.Health} boss health left.");
                broke |= bell.IsClapperBroken;
                Play(bell.Pattern, bell.PatternTime);
                yield return new WaitForFixedUpdate();
            }

            Assert.IsTrue(broke, "The Clapper broke on the way.");
            Assert.AreEqual(0, bell.Health);
        }

        private void Play(BellPattern pattern, float time)
        {
            hostInput.Move = 0f;
            hostInput.JumpHeld = false;
            if (pattern == null || time < 0f)
                return;

            if (pattern.Order.Number != attack)
            {
                attack = pattern.Order.Number;
                dashedRings = 0;
            }
            Vector2 me = InRoom(host);
            switch (pattern)
            {
                case SlamPattern slam:
                    float from = me.x - slam.Order.ToX;
                    if (time < slam.Lands)
                    {
                        // Out from under it, towards the middle of the room if there is a choice.
                        float away = Mathf.Abs(from) > 0.5f ? Mathf.Sign(from) : slam.Order.ToX > 0f ? -1f : 1f;
                        if (Mathf.Abs(slam.Order.ToX + away * 2.6f) > 13f)
                            away = -away;
                        if (Mathf.Abs(from) < 2.6f)
                            hostInput.Move = away;
                    }
                    else if (slam.IsStuck(time) && time > slam.Lands + (Mathf.Abs(from) - 0.2f) / settings.waveSpeed)
                    {
                        // The wave has gone by: close in and hit.
                        if (Mathf.Abs(from) > 1.7f)
                            hostInput.Move = -Mathf.Sign(from);
                        else if (Time.time >= nextSwingAt && (!bell.IsClapperBroken || bell.IsWeakPointOpen))
                        {
                            nextSwingAt = Time.time + 0.36f;
                            SwingTowards(hostInput, -from);
                        }
                    }

                    // A small jump, shortly before the wave arrives.
                    float arrives = slam.Lands + (Mathf.Abs(from) - 1.9f) / settings.waveSpeed - time;
                    if (arrives > 0f && arrives < 0.1f && host.GetComponent<LanternMovement>().IsGrounded)
                        hostInput.PressJump();
                    break;

                case SweepPattern sweep:
                    float near = (me.x - sweep.Rim(time).x) * sweep.Direction - 1.45f;
                    if (sweep.IsSwinging(time) && near < 1f && near > -0.5f)
                        DashTowards(hostInput, -sweep.Direction);
                    break;

                case TollPattern toll:
                    float radius = dashedRings < toll.Count ? toll.Radius(dashedRings, time) : -1f;
                    if (radius >= 0f && Vector2.Distance(me, toll.Centre) - radius < 1.2f)
                    {
                        dashedRings++;
                        DashTowards(hostInput, -me.x);
                    }
                    break;
            }
        }
    }
}
