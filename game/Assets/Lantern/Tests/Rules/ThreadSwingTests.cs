using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Ten minutes of swinging in the fixed World (#40, U6): ThreadHand says what the thread holds, GridMover where the
    /// body gets. The Swing below is a copy of LanternTether.Swing and Push with the numbers of Tether.asset, and the
    /// Runner is that of GridMoverTests, a copy of LanternMovement's step. The swing from a friend is not in it.
    /// </summary>
    public sealed class ThreadSwingTests
    {
        private const float Dt = 0.02f, Half = 0.4f;

        [Test]
        public void TenMinutesOfSwingingNeverEndInABlockAndAreNeverFasterThanTheSettings()
        {
            SavedWorld feel = FeelWorld.New(Guid.NewGuid(), "Feel");
            World world = feel.World;
            var mover = new GridMover(world, feel.Objects);
            var host = new WorldHost(feel);
            Body start = Waking.Place(world, feel.Objects, new Spot[0], 2 * Half, 2 * Half);
            WorldGuest guest = host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Reed", Bag.ToStartWith()), start);
            var tether = new ThreadHand(guest, new ThreadTuning());
            var runner = new GridMoverTests.Runner(mover, start);
            var swing = new Swinging(runner, mover, tether);
            var random = new Random(1);
            var nobody = new ThreadFriend[0];

            double now = 0;
            bool held = false, jumpHeld = false;
            float move = 0, aimX = 0, aimY = 1;
            bool pointed = true;
            int onBlocks = 0, onHooks = 0, dug = 0, swungSteps = 0;
            float fastest = 0;
            const int Steps = 30000;
            for (int i = 0; i < Steps; i++)
            {
                if (i % 1500 == 1499)
                {
                    tether.Drop(runner.Body);
                    Body there;
                    do
                        there = new Body(random.Next(1, world.Width - 1) + 0.5f, random.Next(1, world.Height - 1) + Half,
                            2 * Half, 2 * Half);
                    while (!mover.IsFree(there));
                    runner = new GridMoverTests.Runner(mover, there);
                    swing = new Swinging(runner, mover, tether);
                }
                if (random.Next(20) == 0)
                    move = random.Next(3) - 1;
                if (random.Next(15) == 0)
                {
                    double way = random.NextDouble() * 2 * Math.PI;
                    (aimX, aimY) = ((float)Math.Cos(way), Math.Abs((float)Math.Sin(way)));
                    pointed = random.Next(4) > 0;
                }
                bool pressed = false;
                if (!held && random.Next(20) == 0)
                    (held, pressed) = (true, true);
                else if (held && random.Next(80) == 0)
                    held = false;
                bool jump = random.Next(45) == 0, dash = random.Next(70) == 0;
                if (jump)
                    jumpHeld = random.Next(4) > 0;

                var input = new ThreadInput
                {
                    Held = held, Pressed = pressed, AimX = aimX, AimY = aimY, Pointed = pointed,
                    MoveX = move, Facing = runner.Facing < 0 ? -1 : 1, Jump = jump, Dash = dash
                };
                ThreadStep news = tether.Step(input, runner.Body, nobody);
                Assert.AreEqual(tether.IsTied, !guest.Held.IsNothing, $"step {i}: the hand and WorldGuest, {news.Event}");
                swing.Move = move;
                switch (news.Event)
                {
                    case ThreadEvent.TookHold:
                        if (tether.End.To == ThreadTo.Block)
                            onBlocks++;
                        else
                            onHooks++;
                        if (tether.Swings)
                            swing.TakeHold();
                        break;
                    case ThreadEvent.LetGo:
                    case ThreadEvent.Lost:
                        runner.ReleaseControl();
                        if (news.Swung && !runner.Grounded)
                            runner.KeepMomentum(swing.N("releaseAirDrag"), swing.N("maxSpeed"));
                        break;
                    case ThreadEvent.Jumped:
                    case ThreadEvent.Dashed:
                        runner.ReleaseControl();
                        bool jumping = !runner.Grounded && jump;
                        if (!runner.Grounded)
                            runner.KeepMomentum(swing.N("releaseAirDrag"), swing.N("maxSpeed"),
                                jumping ? swing.N("releaseJumpSpeed") : 0f);
                        if (jumping)
                            jump = false;
                        break;
                }

                Body before = runner.Body;
                runner.Step(move, jump, jumpHeld, dash);
                Body after = runner.Body;

                Assert.IsTrue(mover.IsFree(after), $"step {i}: in a Block at {after.X}, {after.Y}, {news.Event}");
                float most = swing.N("maxSpeed") + 0.01f;
                Assert.LessOrEqual(Math.Abs(runner.Vx), most, $"step {i}: across");
                Assert.LessOrEqual(Math.Abs(runner.Vy), most, $"step {i}: up or down");
                if (tether.Swings)
                {
                    swungSteps++;
                    float speed = (float)Math.Sqrt(runner.Vx * runner.Vx + runner.Vy * runner.Vy);
                    fastest = Math.Max(fastest, speed);
                    Assert.LessOrEqual(speed, most, $"step {i}: on the thread");
                }
                // A slope lifts by as much as the step across, at most.
                Assert.LessOrEqual(Math.Abs(after.X - before.X), most * Dt, $"step {i}: moved across");
                Assert.LessOrEqual(Math.Abs(after.Y - before.Y), 2 * most * Dt, $"step {i}: moved up or down");

                // The friend digs what they hang from, or puts a Block where they are.
                if (i % 300 == 299 && tether.IsTied && tether.End.To == ThreadTo.Block)
                {
                    Spot spot = tether.End.Spot;
                    world[spot] = world[spot].Dug();
                    host.Changed(spot);
                    dug++;
                }
                if (i % 400 == 399)
                {
                    var spot = new Spot((int)runner.Body.X + random.Next(-1, 2), (int)runner.Body.Y + random.Next(-1, 3));
                    if (world.Contains(spot) && world[spot].Kind == BlockKind.None && feel.Objects[spot] == null)
                    {
                        Block was = world[spot];
                        world[spot] = was.Placed(BlockKind.Stone);
                        Body pushed = mover.PushedOut(runner.Body);
                        if (mover.IsFree(pushed))
                        {
                            runner.Body = pushed;
                            host.Changed(spot);
                        }
                        else
                            world[spot] = was;
                    }
                }

                now += Dt;
                host.See(1, runner.Body);
                host.Tick(now);
                // As LanternMovement will in every step, for what fell or was put where they are.
                runner.Body = mover.PushedOut(runner.Body);
            }

            WorldMessagesTests.Measured($"U6, the fixed World: {Steps} steps, took hold of a Block {onBlocks} times and of a hook "
                + $"{onHooks} times, swung in {swungSteps} steps, {dug} held Blocks dug away, at most {fastest:0.0} Blocks a second on the thread");
            Assert.Greater(onBlocks, 100, "Blocks");
            Assert.Greater(onHooks, 3, "hooks");
            Assert.Greater(swungSteps, 2000, "it swung");
            Assert.Greater(dug, 3, "dug from under the thread");
        }

        // LanternTether's swing round a hook or a Block, without Unity.
        internal sealed class Swinging
        {
            private const float Tight = 0.02f;
            private readonly GridMoverTests.Runner runner;
            private readonly GridMover mover;
            private readonly ThreadHand tether;
            private readonly Dictionary<string, float> numbers = Numbers();
            private bool wasTight;

            public float Move;

            public Swinging(GridMoverTests.Runner runner, GridMover mover, ThreadHand tether)
            {
                this.runner = runner;
                this.mover = mover;
                this.tether = tether;
            }

            public float N(string name) => numbers[name];

            public void TakeHold()
            {
                wasTight = false;
                runner.TakeControl(Step);
            }

            private void Step()
            {
                if (!tether.IsTied)
                    return;
                float x = runner.Body.X, y = runner.Body.Y, ax = tether.X, ay = tether.Y;
                float distance = Long(x - ax, y - ay);
                (float nx, float ny) = Swing(tether.Length);

                // A wall or ceiling in the way of the swing stops it.
                Body reached = mover.Across(runner.Body, nx - x, false, false, out _);
                reached = mover.UpOrDown(reached, ny - y, false, out _);
                if (Long(reached.X - ax, reached.Y - ay) > Math.Max(tether.Length, distance) + 0.005f)
                    (nx, ny) = (x, y);

                float vx = (nx - x) / Dt, vy = (ny - y) / Dt;
                (runner.Vx, runner.Vy) = Clamped(vx, vy, N("maxSpeed"));
            }

            private (float, float) Swing(float length)
            {
                float x = runner.Body.X, y = runner.Body.Y, ax = tether.X, ay = tether.Y;
                float vx = runner.Vx, vy = runner.Vy;
                float rx = x - ax, ry = y - ay, distance = Long(rx, ry);
                float ox = 0, oy = -1;
                if (distance > 0.001f)
                    (ox, oy) = (rx / distance, ry / distance);
                float tx = -oy, ty = ox;

                bool atEnd = distance >= length - Tight || Long(x + vx * Dt - ax, y + vy * Dt - ay) > length;
                float speed = Long(vx, vy);
                float outward = vx * ox + vy * oy;
                bool movingIn = outward < -0.5f;
                if (atEnd && !runner.Grounded && speed > 0.1f)
                {
                    float round = vx * tx + vy * ty, sign = round >= 0f ? 1f : -1f;
                    if (!wasTight && outward >= 0f)
                    {
                        float along = Math.Abs(round);
                        float kept = along + (speed - along) * Math.Min(1f, Math.Max(0f, N("speedKeptWhenCaught") * along / speed));
                        (vx, vy) = (tx * sign * kept, ty * sign * kept);
                    }
                    else if (wasTight && Math.Abs(outward) < 0.25f * speed)
                        (vx, vy) = (tx * sign * speed, ty * sign * speed);
                }

                float steer = Math.Abs(Move) > runner.N("stickThreshold") ? Math.Sign(Move) : 0f;
                runner.Face(steer);
                float height = y - (ay - length);
                bool woundUp = wasTight
                    && 0.5f * (vx * vx + vy * vy) + N("swingGravity") * height >= N("swingGravity") * length;
                if (runner.Grounded)
                {
                    float wanted = steer * runner.N("runSpeed"), most = runner.N("groundAcceleration") * Dt;
                    vx = Math.Abs(wanted - vx) <= most ? wanted : vx + Math.Sign(wanted - vx) * most;
                }
                else
                {
                    if (!woundUp)
                        vx += steer * N("swingPush") * Dt;
                    float slow = Math.Max(0f, 1f - N("swingDrag") * Dt);
                    vx *= slow;
                    vy *= slow;
                }
                vy -= N("swingGravity") * Dt;
                (vx, vy) = Clamped(vx, vy, N("maxSpeed"));
                (runner.Vx, runner.Vy) = (vx, vy);

                float along2 = vx * tx + vy * ty;
                bool walkingIn = runner.Grounded && steer * ox < 0f;
                bool tight = atEnd && !movingIn && !walkingIn && along2 * along2 >= N("swingGravity") * oy * length;
                float nx, ny;
                if (tight)
                {
                    double angle = along2 * Dt / length;
                    nx = ax + (ox * (float)Math.Cos(angle) + tx * (float)Math.Sin(angle)) * length;
                    ny = ay + (oy * (float)Math.Cos(angle) + ty * (float)Math.Sin(angle)) * length;
                }
                else
                {
                    (float cx, float cy) = Clamped(x + vx * Dt - ax, y + vy * Dt - ay, length);
                    (nx, ny) = (ax + cx, ay + cy);
                }
                wasTight = tight || Long(nx - ax, ny - ay) >= length - Tight;
                return (nx, ny);
            }

            private static float Long(float x, float y) => (float)Math.Sqrt(x * x + y * y);

            private static (float, float) Clamped(float x, float y, float most)
            {
                float length = Long(x, y);
                return length <= most ? (x, y) : (x * most / length, y * most / length);
            }

            // The numbers of the Tether asset.
            private static Dictionary<string, float> Numbers([CallerFilePath] string here = "")
            {
                for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
                {
                    string file = Path.Combine(folder.FullName, "game", "Assets", "Lantern", "Settings", "Tether.asset");
                    if (!File.Exists(file))
                        continue;
                    var numbers = new Dictionary<string, float>();
                    foreach (string line in File.ReadAllLines(file))
                    {
                        string[] two = line.Split(':');
                        if (two.Length == 2 && float.TryParse(two[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float number))
                            numbers[two[0].Trim()] = number;
                    }
                    return numbers;
                }
                Assert.Ignore("The sources are not here, so there is no Tether.asset to read.");
                return null;
            }
        }
    }
}
