// THROWAWAY (ticket #26). Never merged. Each test prints lines that begin with TRIAL.
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using FishNet.Managing;
using Lantern.Trial;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Debug = UnityEngine.Debug;

namespace Lantern.Tests
{
    public abstract class DiggingBase
    {
        protected const int HostLayer = 6, GuestLayer = 20;   // Ground, and a free layer for the Guest's World.
        protected readonly List<Object> made = new();
        protected HostGuestRig rig;
        protected DigWorld hostWorld, guestWorld;
        protected LanternMovement host, guest;
        protected readonly ScriptedInput hostInput = new(), guestInput = new();
        protected readonly ScriptedTether hostThread = new(), guestThread = new();

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f; Time.captureDeltaTime = 0f;
            if (rig != null) yield return rig.Shutdown();
            rig = null;
            foreach (Object thing in made) if (thing != null) Object.Destroy(thing is Component c ? c.gameObject : thing);
            made.Clear();
            yield return null;
        }

        protected static void Say(string what) => Debug.Log("TRIAL " + what);

        protected DigWorld World(NetworkManager net, int w, int h, int layer, ColliderWay way = ColliderWay.Shapes)
        {
            DigWorld world = DigWorld.Make(net, w, h, layer, way); made.Add(world); return world;
        }

        /// <summary>Rolling ground with caves, ceilings and loose holes. The top 50 rows are sky with a few shelves.</summary>
        protected static byte Cave(int x, int y, int h)
        {
            if (y < 2) return DigWorld.Solid;
            float top = h - 50 + 6f * Mathf.PerlinNoise(x * .05f, 3f);
            if (y > top) return y == (int)top + 7 && x % 24 < 8 ? DigWorld.Solid : DigWorld.Air;
            return Mathf.PerlinNoise(x * .09f + 7f, y * .13f + 5f) > .56f ? DigWorld.Air : DigWorld.Solid;
        }

        protected static Vector2 Start(DigWorld world, int x)
        {
            for (int y = world.H - 2; y > 1; y--)
                if (world.Kind(x, y) != DigWorld.Air && world.Kind(x, y + 1) == DigWorld.Air && world.Kind(x, y + 2) == DigWorld.Air)
                    return new Vector2(x + .5f, y + 1.45f);
            return new Vector2(x + .5f, world.H);
        }

        /// <summary>How deep this player's box is inside a Block, 0 if not at all.</summary>
        protected static float Inside(DigWorld world, Vector2 at)
        {
            float worst = 0f;
            for (int y = Mathf.FloorToInt(at.y - .4f); y <= Mathf.FloorToInt(at.y + .4f); y++)
                for (int x = Mathf.FloorToInt(at.x - .4f); x <= Mathf.FloorToInt(at.x + .4f); x++)
                    if (world.Kind(x, y) == DigWorld.Solid)
                        worst = Mathf.Max(worst, Mathf.Min(.9f - Mathf.Abs(at.x - x - .5f), .9f - Mathf.Abs(at.y - y - .5f)));
            return worst;
        }

        /// <summary>Both sides in one World with 150 ms and 2% loss. The Guest's World starts empty.</summary>
        protected IEnumerator Connect(int w, int h, System.Func<int, int, byte> maker, bool bad = true, bool smooth = false)
        {
            rig = new HostGuestRig();
            if (bad) rig.SimulateBadConnection();
            hostWorld = World(rig.Host, w, h, HostLayer);
            hostWorld.Smooth = smooth; hostWorld.Fill(maker);
            yield return rig.Connect(HostOpens);
            guestWorld = World(rig.Guest, w, h, GuestLayer);
            guestWorld.Smooth = smooth;
            guest = Own(rig.Guest); guest.InputSource = guestInput; guest.GetComponent<LanternTether>().InputSource = guestThread;
        }

        private IEnumerator HostOpens()
        {
            hostWorld.Open();
            host = Own(rig.Host); host.InputSource = hostInput; host.GetComponent<LanternTether>().InputSource = hostThread;
            host.Teleport(Start(hostWorld, hostWorld.W / 2));
            yield return null; yield return null;
        }

        protected static LanternMovement Own(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(s => s.IsOwner).GetComponent<LanternMovement>();

        protected static LanternMovement Copy(NetworkManager side) =>
            HostGuestRig.SpiritsSeenBy(side).Single(s => !s.IsOwner).GetComponent<LanternMovement>();

        protected static IEnumerator Steps(int count) { for (int i = 0; i < count; i++) yield return new WaitForFixedUpdate(); }

        protected static string Spread(IEnumerable<double> values)
        {
            double[] v = values.OrderBy(x => x).ToArray();
            return v.Length == 0 ? "none" : $"n {v.Length}, middle {v[v.Length / 2]:0.000}, 95% {v[(int)(v.Length * .95)]:0.000}, worst {v[^1]:0.000}";
        }
    }

    /// <summary>Does the player catch on joined ground or get into it? One player, no network delay.</summary>
    public sealed class DiggingMoveTrial : DiggingBase
    {
        private IEnumerator Alone(ColliderWay way, int w, int h, System.Func<int, int, byte> maker, bool smooth)
        {
            rig = new HostGuestRig();
            yield return rig.Connect();
            hostWorld = World(rig.Host, w, h, HostLayer, way);
            hostWorld.Smooth = smooth; hostWorld.Fill(maker); hostWorld.Open();
            host = Own(rig.Host); host.InputSource = hostInput; host.GetComponent<LanternTether>().InputSource = hostThread;
            Own(rig.Guest).enabled = false;
            hostInput.Move = 0f; hostThread.LetGo();
            host.Teleport(Start(hostWorld, 10));
            yield return null; yield return null; yield return Steps(10);
        }

        [UnityTest]
        public IEnumerator FlatGroundNeverStopsARunOrADash([Values] ColliderWay way)
        {
            // Holes dug under the surface make many joined boxes, and chunk edges come every 32.
            yield return Alone(way, 400, 60, (x, y) => y < 10 && !(y < 9 && (x * 7 + y * 13) % 5 == 0) ? DigWorld.Solid : DigWorld.Air, false);
            int stops = 0, lifts = 0, steps = 0; float low = float.MaxValue, high = float.MinValue;
            foreach (float way2 in new[] { 1f, -1f })
            {
                hostInput.Move = way2;
                yield return Steps(15);
                while (way2 > 0 ? host.Position.x < 385f : host.Position.x > 15f)
                {
                    if (steps % 40 == 0) hostInput.PressDash();
                    yield return new WaitForFixedUpdate();
                    steps++;
                    if (Mathf.Abs(host.Velocity.x) < 8.9f) stops++;
                    if (!host.IsGrounded) lifts++;
                    low = Mathf.Min(low, host.Position.y); high = Mathf.Max(high, host.Position.y);
                    if (steps > 9000) break;
                }
            }
            Say($"flat {way}: steps {steps}, stopped {stops}, left the ground {lifts}, height {low:0.0000} to {high:0.0000}");
            Assert.AreEqual(0, stops); Assert.AreEqual(0, lifts);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TenMinutesOfRandomMovesNeverEndInsideABlock([Values] ColliderWay way, [Values] bool smooth)
        {
            yield return Alone(way, 400, 120, (x, y) => Cave(x, y, 120), smooth);
            var random = new System.Random(26);
            var thread = host.GetComponent<LanternTether>();
            Time.timeScale = 8f;
            float worst = 0f; int inside = 0, swings = 0, dashes = 0, throws = 0, stuck = 0, still = 0, deep = 0; Vector2 was = host.Position;
            for (int step = 0; step < 30000; step++)
            {
                if (step % 12 == 0)
                {
                    hostInput.Move = random.Next(5) switch { 0 => 0f, 1 => -1f, 2 => -1f, _ => 1f } * (step / 3000 % 2 == 0 ? 1f : -1f);
                    int act = random.Next(10);
                    if (act < 3) hostInput.PressJump(); else hostInput.JumpHeld = act < 6;
                    if (act == 7 || act == 3) { hostInput.PressDash(); dashes++; }
                    // The Grumpy Box's throw: 29.4 a second, up from the ground.
                    if (act == 8 && host.IsGrounded) { host.Bounce(29.4f); throws++; }
                    if (hostThread.Held && random.Next(4) == 0) hostThread.LetGo();
                    else if (!hostThread.Held && Ceiling(random) is { } above) { hostThread.Aim = (above.Position - host.Position).normalized; hostThread.Press(); }
                }
                bool attached = thread.IsAttached;
                yield return new WaitForFixedUpdate();
                if (!attached && thread.IsAttached) swings++;
                float depth = Inside(hostWorld, host.Position);
                if (depth > .03f) { inside++; if (depth > .1f && deep++ < 5) Say($"  inside by {depth:0.000} at {host.Position}, speed {host.Velocity}, on thread {thread.IsAttached}"); }
                worst = Mathf.Max(worst, depth);
                still = Vector2.Distance(was, host.Position) < .001f && hostInput.Move != 0f ? still + 1 : 0; was = host.Position;
                if (still == 100) stuck++;
                if (host.Position.y < 0f || host.Position.x < 1f || host.Position.x > 399f || still > 150)
                {
                    if (host.Position.y < 0f) Say("  fell out of the World");
                    still = 0; hostThread.LetGo(); yield return Steps(1);
                    host.Teleport(Start(hostWorld, 20 + random.Next(360))); yield return null;
                }
            }
            Say($"random {way}, slopes and steps {smooth}: steps 30000, swings {swings}, dashes {dashes}, throws at 29.4 {throws}, steps inside a Block {inside}, deepest {worst:0.000}, pushed for 2 s without moving {stuck}");
            Assert.Less(worst, .1f);
        }

        private CellTarget Ceiling(System.Random random)
        {
            Vector2 at = host.Position;
            for (int i = 0; i < 12; i++)
            {
                int x = Mathf.FloorToInt(at.x) + random.Next(-4, 5), y = Mathf.FloorToInt(at.y) + random.Next(2, 6);
                int cell = hostWorld.Cell(x, y);
                if (cell >= 0 && hostWorld.Kind(cell) == DigWorld.Solid && hostWorld.Kind(x, y - 1) == DigWorld.Air) return hostWorld.Target(cell);
            }
            return null;
        }

        /// <summary>Flat, up four, flat, down four; then single steps up and down.</summary>
        private static byte Hill(int x, int y)
        {
            if (y < 10) return DigWorld.Solid;
            int u = x - 30, h = y - 10;
            if (u >= 0 && u < 4) return h < u ? DigWorld.Solid : h == u ? DigWorld.SlopeRight : DigWorld.Air;
            if (u >= 4 && u < 12) return h < 4 ? DigWorld.Solid : DigWorld.Air;
            if (u >= 12 && u < 16) return h < 15 - u ? DigWorld.Solid : h == 15 - u ? DigWorld.SlopeLeft : DigWorld.Air;
            int s = x - 60;
            if (s >= 0 && s < 30) { int tall = s < 15 ? s / 5 + 1 : 3 - (s - 15) / 5; return h < tall ? DigWorld.Solid : DigWorld.Air; }
            return DigWorld.Air;
        }

        [UnityTest]
        public IEnumerator SlopesAndSingleSteps([Values] ColliderWay way, [Values] bool dash)
        {
            if (way == ColliderWay.Tiles) Assert.Ignore("Slopes are only made for the Shapes way.");
            yield return Alone(way, 128, 40, Hill, true);
            foreach (float side in new[] { 1f, -1f })
            {
                hostInput.Move = 0f; host.Teleport(new Vector2(side > 0 ? 24f : 98f, 10.45f)); yield return Steps(10);
                hostInput.Move = side;
                yield return Steps(6);
                int stops = 0, lifts = 0, steps = 0; float jump = 0f; string where = ""; Vector2 was = host.Position;
                while ((side > 0 ? host.Position.x < 98f : host.Position.x > 24f) && steps < 1500)
                {
                    if (dash && steps % 25 == 0) hostInput.PressDash();
                    yield return new WaitForFixedUpdate(); steps++;
                    if (Mathf.Abs(host.Velocity.x) < 8.9f) stops++;
                    if (!host.IsGrounded) { lifts++; if (lifts < 40 && !where.EndsWith($"{host.Position.x:0} ")) where += $"{host.Position.x:0} "; }
                    jump = Mathf.Max(jump, Mathf.Abs(host.Position.y - was.y)); was = host.Position;
                }
                Say($"slopes, dash {dash}, side {side}: steps {steps}, below full speed {stops}, off the ground {lifts} (near x {where}), biggest height change in a step {jump:0.00}, ended at {host.Position}");
            }
        }

        [UnityTest]
        public IEnumerator LandingOnASlopeStandsStill()
        {
            yield return Alone(ColliderWay.Shapes, 128, 40, Hill, true);
            foreach (float x in new[] { 31f, 31.5f, 32.3f, 43.2f, 44.7f })
            {
                hostInput.Move = 0f; host.Teleport(new Vector2(x, 20f)); yield return Steps(60);
                Vector2 a = host.Position; yield return Steps(50);
                Say($"landing at x {x}: grounded {host.IsGrounded}, slides {Vector2.Distance(a, host.Position):0.0000} in a second");
            }
        }
    }

    /// <summary>What it costs, without a second player.</summary>
    public sealed class DiggingCostTrial : DiggingBase
    {
        [UnityTest]
        public IEnumerator OneBlock([Values] ColliderWay way)
        {
            DigWorld world = World(null, 400, 120, HostLayer, way);
            world.Fill((x, y) => Cave(x, y, 120));
            world.AlsoRound.Add(new Vector2(200f, 50f));
            yield return null; yield return null;
            Say($"cost {way}: first building of a chunk, ms: {Spread(world.RebuildMs)}");
            world.RebuildMs.Clear();
            var random = new System.Random(1); var frames = new List<double>();
            for (int i = 0; i < 400; i++)
            {
                int cell = world.Cell(random.Next(150, 250), random.Next(20, 80));
                world.Try(cell, world.Kind(cell) == DigWorld.Air ? DigWorld.Solid : DigWorld.Air);
                yield return null; frames.Add(Time.unscaledDeltaTime * 1000.0);
            }
            Say($"cost {way}: one changed Block, ms: {Spread(world.RebuildMs)}; frames, ms: {Spread(frames)}");
        }

        [UnityTest]
        public IEnumerator FourPlacesAndTwentyEightWalkers([Values] ColliderWay way)
        {
            DigWorld world = World(null, 2000, 600, HostLayer, way);
            var clock = Stopwatch.StartNew();
            world.Fill((x, y) => Cave(x, y, 600));
            Say($"places {way}: filling 2000 x 600 took {clock.ElapsedMilliseconds} ms");
            var places = new[] { new Vector2(200, 300), new Vector2(700, 200), new Vector2(1200, 400), new Vector2(1700, 100) };
            world.AlsoRound.AddRange(places);
            var random = new System.Random(2); var walkers = new List<Walker>();
            foreach (Vector2 at in places)
                for (int i = 0; i < 7; i++)
                {
                    var w = new GameObject("Walker").AddComponent<Walker>(); made.Add(w);
                    Vector2 p = at + new Vector2(random.Next(-20, 20), random.Next(-10, 10));
                    int guard = 0; while (world.Kind(world.Cell(p)) != DigWorld.Air && guard++ < 200) p.y += 1f;
                    w.At = p;
                }
            yield return null; yield return null;
            Say($"places {way}: building {world.RebuildMs.Count} chunks took {world.RebuildMs.Sum():0} ms in one frame");
            world.RebuildMs.Clear(); Walker.Ms = 0; int steps = 0; var frames = new List<double>();
            for (float until = Time.time + 20f; Time.time < until;)
            {
                foreach (Vector2 at in places)
                    if (random.Next(10) == 0)
                    {
                        int cell = world.Cell(at + new Vector2(random.Next(-6, 7), random.Next(-6, 7)));
                        world.Try(cell, world.Kind(cell) == DigWorld.Air ? DigWorld.Solid : DigWorld.Air);
                    }
                yield return null; steps++; frames.Add(Time.unscaledDeltaTime * 1000.0);
            }
            Say($"places {way}: {steps} frames, ms: {Spread(frames)}; a changed chunk, ms: {Spread(world.RebuildMs)}; 28 walkers a physics step, ms: {Walker.Ms / Mathf.Max(1, Walker.Steps / 28):0.000}");
        }

        /// <summary>A plain walking box: turns at walls, falls off edges.</summary>
        private sealed class Walker : MonoBehaviour
        {
            public static double Ms; public static int Steps;
            public Vector2 At; private float side = 1f, fall; private readonly RaycastHit2D[] hits = new RaycastHit2D[32];
            private void FixedUpdate()
            {
                var clock = Stopwatch.StartNew();
                var filter = new ContactFilter2D(); filter.SetLayerMask(1 << HostLayer);
                bool Hit(Vector2 way, float far) { int n = Physics2D.BoxCast(At, Vector2.one * .76f, 0f, way, filter, hits, far + .02f); for (int i = 0; i < n; i++) if (Vector2.Dot(hits[i].normal, way) < -.5f) return true; return false; }
                if (Hit(new Vector2(side, 0f), .08f)) side = -side; else At.x += side * .08f;
                fall = Hit(Vector2.down, Mathf.Max(.05f, fall)) ? 0f : Mathf.Min(fall + .02f, .4f);
                At.y -= fall;
                Ms += clock.Elapsed.TotalMilliseconds; Steps++;
            }
        }

        [UnityTest]
        public IEnumerator SaveAndLoad()
        {
            foreach ((int w, int h) in new[] { (400, 120), (2000, 600) })
            {
                DigWorld a = World(null, w, h, HostLayer), b = World(null, w, h, HostLayer);
                a.Fill((x, y) => Cave(x, y, h)); b.Fill((x, y) => 0);
                string path = Path.Combine(Application.temporaryCachePath, $"trial-{w}.bin");
                foreach (string end in new[] { "", ".new", ".bak" }) File.Delete(path + end);
                var clock = Stopwatch.StartNew(); a.Save(path); long save = clock.ElapsedMilliseconds;
                a.Save(path);
                clock.Restart(); b.Load(path); long load = clock.ElapsedMilliseconds;
                Say($"saving {w} x {h}: {new FileInfo(path).Length / 1024} KB, one byte a cell, saved in {save} ms, loaded in {load} ms, same {a.Copy().SequenceEqual(b.Copy())}");
                Assert.IsTrue(a.Copy().SequenceEqual(b.Copy()));
                foreach (string end in new[] { "", ".new", ".bak" }) File.Delete(path + end);
                yield return null;
            }
        }
    }

    /// <summary>Two players, 150 ms round trip, 2% loss.</summary>
    public sealed class DiggingTogetherTrial : DiggingBase
    {
        private IEnumerator GuestArrives()
        {
            float asked = Time.realtimeSinceStartup;
            guestWorld.Open();
            yield return HostGuestRig.WaitUntil(() => guestWorld.Here(guest.Position) && !guest.IsControlled, "the ground under the Guest", 30f);
            float under = Time.realtimeSinceStartup - asked;
            yield return HostGuestRig.WaitUntil(() => guestWorld.ChunksHere == guestWorld.ChunkCount, "the whole World", 60f);
            Say($"joining: ground under the Guest after {under:0.00} s, all {guestWorld.ChunkCount} chunks after {Time.realtimeSinceStartup - asked:0.00} s, {hostWorld.BytesOfChunks} bytes");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator BothDigAndPlaceSideBySideAndAgree([Values(1, 2, 3)] int seed, [Values] bool sameBlocks)
        {
            yield return Connect(400, 120, (x, y) => Cave(x, y, 120));
            // The Host digs while the Guest is still receiving the World.
            var random = new System.Random(seed);
            Vector2 start = Start(hostWorld, 200);
            guest.Teleport(start + Vector2.right * 2f);
            yield return GuestArrives();
            host.Teleport(start); guest.Teleport(Start(guestWorld, 202));
            yield return new WaitForSeconds(.5f);
            int hostDid = 0, guestDid = 0; float until = Time.time + 60f, next = 0f; int spot = 0;
            while (Time.time < until)
            {
                if (Time.time >= next)
                {
                    next = Time.time + .11f;   // nine a second each
                    if (random.Next(12) == 0) { hostInput.Move = random.Next(-1, 2); guestInput.Move = random.Next(-1, 2); if (random.Next(2) == 0) hostInput.PressJump(); if (random.Next(2) == 0) guestInput.PressJump(); }
                    if (random.Next(6) == 0) spot = random.Next(1000);
                    if (Vector2.Distance(host.Position, guest.Position) > 5f) { hostInput.Move = Mathf.Sign(guest.Position.x - host.Position.x); guestInput.Move = 0f; }
                    Vector2 mid = (host.Position + guest.Position) / 2f;
                    int Pick(Vector2 by, int s) => sameBlocks ? hostWorld.Cell(mid + new Vector2(s % 5 - 2, s / 5 % 5 - 2)) : hostWorld.Cell(by + new Vector2(random.Next(-3, 4), random.Next(-3, 4)));
                    int a = Pick(host.Position, spot), b = Pick(guest.Position, spot);
                    if (a >= 0 && a / 400 > 2 && hostWorld.Try(a, hostWorld.Kind(a) == 0 ? (byte)1 : (byte)0)) hostDid++;
                    if (b >= 0 && b / 400 > 2 && guestWorld.Try(b, guestWorld.Kind(b) == 0 ? (byte)1 : (byte)0)) guestDid++;
                }
                yield return null;
            }
            hostInput.Move = guestInput.Move = 0f;
            yield return new WaitForSeconds(1f);
            int differ = hostWorld.Copy().Zip(guestWorld.Copy(), (x, y) => x == y ? 0 : 1).Sum();
            Say($"together, seed {seed}, both on the same Blocks {sameBlocks}: Host did {hostDid}, Guest asked {guestDid}, taken back {guestWorld.Refused} ({100f * guestWorld.Refused / Mathf.Max(1, guestDid):0.0}%), after 1 s: different cells {differ}, unanswered {guestWorld.Waiting}");
            Assert.AreEqual(0, differ); Assert.AreEqual(0, guestWorld.Waiting);
        }

        [UnityTest]
        public IEnumerator JoiningWhileTheHostDigs()
        {
            yield return Connect(400, 120, (x, y) => Cave(x, y, 120));
            guest.Teleport(Start(hostWorld, 203));
            float asked = Time.realtimeSinceStartup; guestWorld.Open(); float under = -1f; int dug = 0;
            var random = new System.Random(5);
            while (guestWorld.ChunksHere < guestWorld.ChunkCount && Time.realtimeSinceStartup - asked < 60f)
            {
                int cell = hostWorld.Cell(host.Position + new Vector2(random.Next(-4, 5), random.Next(-4, 5)));
                if (cell > 0 && hostWorld.Try(cell, hostWorld.Kind(cell) == 0 ? (byte)1 : (byte)0)) dug++;
                if (under < 0f && guestWorld.Here(guest.Position)) under = Time.realtimeSinceStartup - asked;
                yield return null;
            }
            float all = Time.realtimeSinceStartup - asked;
            yield return new WaitForSeconds(1f);
            int differ = hostWorld.Copy().Zip(guestWorld.Copy(), (x, y) => x == y ? 0 : 1).Sum();
            Say($"joining while the Host changed {dug} Blocks: ground after {under:0.00} s, all after {all:0.00} s, {hostWorld.BytesOfChunks} bytes, different cells {differ}, Guest inside a Block by {Inside(guestWorld, guest.Position):0.00}");
            Assert.AreEqual(0, differ); Assert.Less(under, 5f);
        }

        [UnityTest]
        public IEnumerator TheThreadHoldsABlockAndLetsGoWhenAFriendDigsIt()
        {
            // A floor and a ceiling four above it.
            yield return Connect(128, 40, (x, y) => y < 10 || y == 15 ? DigWorld.Solid : DigWorld.Air);
            guest.Teleport(new Vector2(66f, 10.45f)); host.Teleport(new Vector2(62f, 10.45f));
            yield return GuestArrives();
            yield return new WaitForSeconds(.5f);
            int cell = guestWorld.Cell(67, 15);
            guestThread.Aim = (guestWorld.Target(cell).Position - guest.Position).normalized; hostWorld.Target(cell);
            guestThread.Press();
            var mine = guest.GetComponent<LanternTether>(); var seen = Copy(rig.Host).GetComponent<LanternTether>();
            yield return HostGuestRig.WaitUntil(() => mine.IsAttached, "the Guest to hold the Block");
            yield return HostGuestRig.WaitUntil(() => seen.Shown is CellTarget t && t.CellNumber == cell && t.World == hostWorld, "the Host to see it");
            guestInput.Move = 1f; yield return new WaitForSeconds(.5f);
            float dug = Time.realtimeSinceStartup;
            Assert.IsTrue(hostWorld.Try(cell, DigWorld.Air), "The Host digs the Block.");
            yield return null;
            Assert.IsNull(seen.Shown, "Gone from the Host's screen at once.");
            yield return HostGuestRig.WaitUntil(() => !mine.IsAttached, "the Guest to let go");
            Say($"thread: the Guest let go {1000f * (Time.realtimeSinceStartup - dug):0} ms after the Host dug the Block");
        }
    }
}
