using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Two minutes of random play on a bad connection, both players running, jumping, dashing, holding and
    /// tapping. To try other seeds, set LANTERN_TETHER_SEEDS to a list such as 1,2,3 before the run.
    /// </summary>
    public sealed class FriendTetherRandomTests : FriendTetherRig
    {
        private const int Steps2Minutes = 6000;
        private const float StepSeconds = 0.02f;

        private static int[] Seeds() =>
            (Environment.GetEnvironmentVariable("LANTERN_TETHER_SEEDS") ?? "1")
            .Split(',').Select(int.Parse).ToArray();

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator TwoMinutesOfRandomPlayStaysWithinTheLimits([ValueSource(nameof(Seeds))] int seed)
        {
            Debug.Log($"Random Tether test, seed {seed}.");
            var random = new System.Random(seed);
            yield return Play(hostHolds: false, holderX: -2f, friendX: 2f);

            // A small room: walls, two platforms and three hooks.
            Block(-15f, FloorTop, -14f, 30f);
            Block(14f, FloorTop, 15f, 30f);
            Block(-9f, 2f, -5f, 2.5f);
            Block(4f, 2.5f, 8f, 3f);
            TetherTarget[] hooks = { Hook(-7f, 7f), Hook(0f, 6f), Hook(7f, 7f) };

            var players = new[]
            {
                new Player(holder, holderTether, holderOnHost, friendOnHolder, holderInput, holderThread),
                new Player(friend, friendTether, friendOnHost, holderOnFriend, friendInput, friendThread),
            };
            var measured = new Measured();

            for (int step = 0; step < Steps2Minutes; step++)
            {
                foreach (Player player in players)
                    player.Act(random, hooks);
                yield return Steps(1);
                foreach (Player player in players)
                    player.Measure(measured, settings);
            }

            Debug.Log($"Seed {seed}: top speed while tethered or pulled {measured.Speed:F2}, largest speed change " +
                      $"{measured.Change:F2}, farthest seen {measured.Distance:F2}, longest disagreement " +
                      $"{measured.Disagreement * StepSeconds:F2} s, longest pull {measured.Pull * StepSeconds:F2} s, " +
                      $"tethered {measured.Tethered * StepSeconds:F1} s, pulls {holderTether.PullsStarted} and " +
                      $"{friendTether.PullsStarted}.");

            foreach (Player player in players)
                player.Rest();
            yield return Steps(50);
            Assert.IsFalse(holderTether.IsAttached || friendTether.IsAttached, "attached 1 s after both let go");
            Assert.IsTrue(NothingShown(), "a thread is drawn 1 s after both let go");

            string with = $"seed {seed}";
            Assert.LessOrEqual(measured.Speed, settings.maxSpeed + 0.01f, $"speed, {with}");
            Assert.LessOrEqual(measured.Change, 6.5f, $"speed change in one step, {with}");
            Assert.LessOrEqual(measured.Distance, 9.5f, $"distance seen by the holder, {with}");
            Assert.LessOrEqual(measured.Disagreement * StepSeconds, 1f, $"disagreement with the Host, {with}");
            Assert.LessOrEqual(measured.Pull * StepSeconds, 0.54f, $"longest pull, {with}");
            Assert.GreaterOrEqual(measured.Tethered * StepSeconds, 5f, $"time tethered, {with}");
            Assert.Greater(holderTether.PullsStarted + friendTether.PullsStarted, 0, $"pulls, {with}");
        }

        private sealed class Measured
        {
            public float Speed, Change, Distance;
            public int Disagreement, Pull, Tethered;
        }

        /// <summary>One player pressing things at random, and what is measured of them.</summary>
        private sealed class Player
        {
            private readonly LanternMovement movement;
            private readonly LanternTether tether, onHost, other;
            private readonly ScriptedInput input;
            private readonly ScriptedTether thread;

            private int moveSteps, jumpSteps, holdSteps, disagreed, pulled;
            private bool pressed, wasTethered;
            private Vector2 lastVelocity;
            private bool wasAirborne;

            public Player(LanternMovement movement, LanternTether tether, LanternTether onHost, LanternTether other,
                ScriptedInput input, ScriptedTether thread)
            {
                this.movement = movement;
                this.tether = tether;
                this.onHost = onHost;
                this.other = other;
                this.input = input;
                this.thread = thread;
            }

            public void Act(System.Random random, TetherTarget[] hooks)
            {
                pressed = false;
                Vector2 toFriend = (Vector2)other.transform.position - movement.Position;

                if (--moveSteps <= 0)
                {
                    moveSteps = random.Next(10, 60);
                    // Too far apart, mostly head back.
                    input.Move = toFriend.magnitude > 5f && random.Next(4) > 0
                        ? Mathf.Sign(toFriend.x)
                        : random.Next(-1, 2);
                }

                if (jumpSteps > 0 && --jumpSteps == 0)
                    input.JumpHeld = false;
                if (random.NextDouble() < 0.012)
                {
                    input.PressJump();
                    jumpSteps = random.Next(3, 20);
                    pressed = true;
                }
                if (random.NextDouble() < 0.006)
                {
                    input.PressDash();
                    pressed = true;
                }

                if (thread.Held)
                {
                    if (--holdSteps <= 0)
                        thread.LetGo();
                }
                else if (random.NextDouble() < 0.04)
                {
                    int choice = random.Next(10);
                    Vector2 aim = choice < 8 ? toFriend : hooks[random.Next(hooks.Length)].Position - movement.Position;
                    thread.Aim = aim.normalized;
                    thread.Press();
                    holdSteps = random.Next(5) < 2 ? random.Next(2, 8) : random.Next(20, 150);
                    pressed = true;
                }

                lastVelocity = movement.Velocity;
                wasAirborne = !movement.IsGrounded;
                wasTethered = OnFriend;
            }

            public void Rest()
            {
                input.Move = 0f;
                input.JumpHeld = false;
                thread.LetGo();
            }

            private bool OnFriend => tether.IsAttached && tether.Shown != null && tether.Shown.Number == -1;

            public void Measure(Measured measured, TetherSettings settings)
            {
                Vector2 velocity = movement.Velocity;
                if (tether.IsAttached || tether.IsPulled)
                    measured.Speed = Mathf.Max(measured.Speed, velocity.magnitude);

                if (OnFriend)
                {
                    measured.Tethered++;
                    measured.Distance = Mathf.Max(measured.Distance,
                        Vector2.Distance(movement.Position, other.transform.position));
                    // Not landings, walls (which stop one direction dead) or the player's own presses.
                    bool stopped = velocity.x == 0f || velocity.y == 0f;
                    if (wasTethered && wasAirborne && !movement.IsGrounded && !stopped && !pressed)
                        measured.Change = Mathf.Max(measured.Change, Vector2.Distance(velocity, lastVelocity));
                }

                TetherLink shared = onHost.Shared;
                bool agreed = tether.IsAttached == shared.Attached &&
                    (!tether.IsAttached || tether.AttachmentId == shared.Id);
                disagreed = agreed ? 0 : disagreed + 1;
                measured.Disagreement = Mathf.Max(measured.Disagreement, disagreed);

                pulled = tether.IsPulled ? pulled + 1 : 0;
                measured.Pull = Mathf.Max(measured.Pull, pulled);
            }
        }
    }
}
