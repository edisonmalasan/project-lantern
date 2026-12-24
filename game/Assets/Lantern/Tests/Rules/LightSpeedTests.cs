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
    /// How long light takes. It writes the times down, and fails only if something has gone badly wrong: a build
    /// machine is too unsteady to hold the game's 2 ms. For the times of an optimised build, set Configuration=Release
    /// in the environment of tools/rules.py, run LightSpeedTests, and read lantern-light-times.txt in the temp folder.
    /// </summary>
    public sealed class LightSpeedTests
    {
        private const int Runs = 200;

        [Test]
        public void TimesForOneScreenAndForOneChange()
        {
            // A World of the first step's size: ground up to row 80 with back walls, caves in it, and open sky.
            var random = new Random(1);
            var world = new World(400, 120);
            for (int y = 0; y <= 80; y++)
                for (int x = 0; x < 400; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            for (int cave = 0; cave < 260; cave++)
            {
                int atX = random.Next(400), atY = random.Next(78), wide = random.Next(3, 14), high = random.Next(2, 6);
                for (int y = Math.Max(atY - high, 0); y <= Math.Min(atY + high, 80); y++)
                    for (int x = Math.Max(atX - wide, 0); x < Math.Min(atX + wide, 400); x++)
                        world[new Spot(x, y)] = world[new Spot(x, y)].Dug();
            }

            // A screen of 25 by 14 and 16 Spots round it, half above the ground, with more lights than a game will have.
            var corner = new Spot(176, 52);
            const int Width = 57, Height = 46;
            var sources = new List<LightSource>();
            for (int i = 0; i < 6; i++)
                sources.Add(LightSource.Lamp(new Spot(180 + 9 * i, 66)));
            for (int i = 0; i < 4; i++)
                sources.Add(LightSource.Spirit(new Spot(200 + 2 * i, 72), 9, 9));
            for (int i = 0; i < 12; i++)
                sources.Add(LightSource.Lampcap(new Spot(182 + 4 * i, 60)));

            var light = new Light(world);
            void Update(Spot at) => light.Update(at, Width, Height, sources, Light.DaylightInTheBright);
            var beside = new Spot(corner.X + 1, corner.Y);
            var dug = new Spot(205, 73);
            var lamp = LightSource.Lamp(new Spot(196, 75));

            // Every other run undoes the one before, so each measured run has something to do.
            var times = new List<string>
            {
                Time("a whole screen", run => Update(run % 2 == 0 ? beside : corner)),
                Time("one Block dug or placed", run =>
                {
                    world[dug] = run % 2 == 0 ? new Block(BlockKind.Stone) : default;
                    Update(corner);
                }),
                Time("one lamp placed or taken", run =>
                {
                    if (run % 2 == 0)
                        sources.Add(lamp);
                    else
                        sources.RemoveAt(sources.Count - 1);
                    Update(corner);
                }),
                Time("a player one Spot further", run =>
                {
                    sources[6] = LightSource.Spirit(new Spot(200 + run % 2, 72), 9, 9);
                    Update(corner);
                }),
                // Its time holds the writing of the 341 Blocks too.
                Time("a whole Chunk changed", run =>
                {
                    for (int y = 64; y < 96; y++)
                        for (int x = 192; x < 224; x++)
                            if ((x + y) % 3 == 0)
                                world[new Spot(x, y)] = run % 2 == 0 ? new Block(BlockKind.Silt) : default;
                    Update(corner);
                }),
                Time("nothing changed", run => Update(corner))
            };

            bool optimised = !(typeof(Light).Assembly.GetCustomAttribute<DebuggableAttribute>()?.IsJITOptimizerDisabled ?? false);
            string report = $"Light, {(optimised ? "optimised" : "debug")} build, {Runs} runs each:\n" + string.Join("\n", times);
            TestContext.Progress.WriteLine(report);
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "lantern-light-times.txt"), report + "\n");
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
