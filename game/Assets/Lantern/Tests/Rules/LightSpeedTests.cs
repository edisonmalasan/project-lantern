using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// How long light takes. It fails only if something has gone badly wrong: a build machine is too unsteady to hold
    /// the game's 2 ms. To read the times of an optimised build, set in the environment of tools/rules.py
    /// Configuration=Release and LANTERN_LIGHT_TIMES to the file to write them to, and run LightSpeedTests.
    /// </summary>
    public sealed class LightSpeedTests
    {
        private const int Runs = 200;

        // A screen of 25 by 14 and 16 Spots round it.
        private static readonly Spot Corner = new Spot(176, 52);
        private const int Width = 57, Height = 46;

        // A World of the first step's size: ground up to row 80 with back walls, caves in it, and open sky. Half the
        // screen is above the ground, and there are more lights than a game will have.
        [Test]
        public void TimesForAScreenOfGroundAndSky()
        {
            var random = new Random(1);
            World world = Ground(80);
            for (int cave = 0; cave < 260; cave++)
            {
                int atX = random.Next(400), atY = random.Next(78), wide = random.Next(3, 14), high = random.Next(2, 6);
                for (int y = Math.Max(atY - high, 0); y <= Math.Min(atY + high, 80); y++)
                    for (int x = Math.Max(atX - wide, 0); x < Math.Min(atX + wide, 400); x++)
                        world[new Spot(x, y)] = world[new Spot(x, y)].Dug();
            }
            var sources = new List<LightSource>();
            for (int i = 0; i < 6; i++)
                sources.Add(LightSource.Lamp(new Spot(180 + 9 * i, 66)));
            for (int i = 0; i < 12; i++)
                sources.Add(LightSource.Lampcap(new Spot(182 + 4 * i, 60)));

            Measure("A screen of ground and sky", world, sources);
        }

        // The most there is to do: nothing stops the light anywhere, and lamps stand every 8 Spots.
        [Test]
        public void TimesForAScreenInAWideOpenCave()
        {
            World world = Ground(119);
            for (int y = 0; y < 120; y++)
                for (int x = 0; x < 400; x++)
                    world[new Spot(x, y)] = world[new Spot(x, y)].Dug();
            var sources = new List<LightSource>();
            for (int y = 40; y < 112; y += 8)
                for (int x = 163; x < 248; x += 8)
                    sources.Add(LightSource.Lamp(new Spot(x, y)));

            Measure($"A wide open cave with {sources.Count} lamps", world, sources);
        }

        // The start of the first World: half street and sky, half ground. The Block that is dug is one of the street.
        [Test]
        public void TimesForTheStreetOfTheFirstWorld()
        {
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.First);
            var sources = new List<LightSource>();
            for (int i = 0; i < 6; i++)
                sources.Add(LightSource.Lamp(new Spot(180 + 9 * i, 83)));

            Measure("The street of the first World", made.World, sources, WorldRecipe.First.FlatRow, WorldRecipe.First.FlatRow + 2, WorldRecipe.First.FlatRow + 1);
        }

        private static World Ground(int top)
        {
            var world = new World(400, 120);
            for (int y = 0; y <= top; y++)
                for (int x = 0; x < 400; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        private static void Measure(string where, World world, List<LightSource> sources, int dugRow = 73, int lampRow = 75, int playerRow = 72)
        {
            int player = sources.Count;
            for (int i = 0; i < 4; i++)
                sources.Add(LightSource.Spirit(new Spot(200 + 2 * i, playerRow), 9, 9));
            var light = new Light(world);
            void Update(Spot at) => light.Update(at, Width, Height, sources, Light.DaylightInTheBright);
            var beside = new Spot(Corner.X + 1, Corner.Y);
            var dug = new Spot(205, dugRow);
            var lamp = LightSource.Lamp(new Spot(196, lampRow));
            Block there = world[dug];

            // Every other run undoes the one before, so each measured run has something to do.
            var times = new List<string>
            {
                Time("a whole screen", run => Update(run % 2 == 0 ? beside : Corner)),
                Time("one Block dug or placed", run =>
                {
                    world[dug] = run % 2 == 0 ? there.Placed(BlockKind.Stone) : there.Dug();
                    Update(Corner);
                }),
                Time("one lamp placed or taken", run =>
                {
                    if (run % 2 == 0)
                        sources.Add(lamp);
                    else
                        sources.RemoveAt(sources.Count - 1);
                    Update(Corner);
                }),
                Time("a player one Spot further", run =>
                {
                    sources[player] = LightSource.Spirit(new Spot(200 + run % 2, playerRow), 9, 9);
                    Update(Corner);
                }),
                // Its time holds the writing of the 341 Blocks too.
                Time("a third of a Chunk changed", run =>
                {
                    for (int y = 64; y < 96; y++)
                        for (int x = 192; x < 224; x++)
                            if ((x + y) % 3 == 0)
                                world[new Spot(x, y)] = run % 2 == 0 ? world[new Spot(x, y)].Placed(BlockKind.Silt) : world[new Spot(x, y)].Dug();
                    Update(Corner);
                }),
                Time("nothing changed", run => Update(Corner))
            };

            bool optimised = !(typeof(Light).Assembly.GetCustomAttribute<DebuggableAttribute>()?.IsJITOptimizerDisabled ?? false);
            string report = $"{where}, {(optimised ? "optimised" : "debug")} build, {Runs} runs each:\n" + string.Join("\n", times) + "\n";
            TestContext.Progress.WriteLine(report);
            string file = Environment.GetEnvironmentVariable("LANTERN_LIGHT_TIMES");
            if (!string.IsNullOrEmpty(file))
                File.AppendAllText(file, report);
        }

        private static string Time(string what, Action<int> run)
        {
            // Until the code has been compiled as well as it will be.
            for (int i = 0; i < 100; i++)
                run(i);
            var took = new double[Runs];
            var watch = new Stopwatch();
            for (int i = 0; i < Runs; i++)
            {
                watch.Restart();
                run(i);
                took[i] = watch.Elapsed.TotalMilliseconds;
            }
            Array.Sort(took);
            Assert.Less(took[Runs / 2], 100, what);
            return $"  {what,-26} middle {took[Runs / 2]:0.000} ms, 99 of 100 under {took[Runs * 99 / 100]:0.000} ms";
        }
    }
}
