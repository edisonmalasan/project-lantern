using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The places that Crumb speaks of, in Worlds as the World maker makes them: docs/sandbox/ticket-ask-crumb.md, section 6
    /// (#100, slice 4b). Where they lie is compared with the Blocks and the hooks that stand there.
    /// </summary>
    public sealed class AdvicePlacesTests
    {
        private const int Flat = 190;

        private static SidePart PartOf(MadeWorld made, SideKind kind) =>
            SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).SelectMany(side => side.Parts).Single(part => part.Kind == kind);

        // One World with the piece as drawn, one with it mirrored.
        private static MadeWorld WorldWith(SideKind kind, bool flipped) =>
            Enumerable.Range(1, 40).Select(MeadowGroundTests.Make).First(made => PartOf(made, kind).Flipped == flipped);

        [Test]
        public void TheRingingWoodLiesOnItsIceBesideTheFall([Values] bool flipped)
        {
            MadeWorld made = WorldWith(SideKind.FrozenFall, flipped);
            AdvicePlaces places = AdvicePlaces.Of(made.World, made.Plan);
            Area wood = places.RingingWood.Value;
            Assert.AreEqual((40, 16, Flat + 1), (wood.Width, wood.Height, wood.Y));
            Assert.AreEqual((true, true, true), (places.HasBelfry, places.HasUncleGreen, places.HasCrookedHouse));

            bool HasIce(int x) => made.World[new Spot(x, Flat - 2)].Kind == BlockKind.Ice;
            // A way down may go through it.
            foreach (int x in Enumerable.Range(wood.X, wood.Width).Where(x => !made.Plan.Entrances.Any(way => way.HasColumn(x))))
                Assert.IsTrue(HasIce(x), $"seed {made.Plan.Seed}, column {x}");
            // Between its ice and the fall there is snow.
            Assert.IsFalse(HasIce(flipped ? wood.Right + 1 : wood.X - 1));
        }

        [Test]
        public void OldSandglassHasTheWholeGroundWithBothHooksOverTheBasin([Values] bool flipped)
        {
            MadeWorld made = WorldWith(SideKind.SandglassGround, flipped);
            Area hill = AdvicePlaces.Of(made.World, made.Plan).Sandglass.Value;
            Assert.AreEqual((50, 20, Flat + 1), (hill.Width, hill.Height, hill.Y));
            foreach (int i in new[] { 6, 15 })
            {
                var hook = new Spot(flipped ? hill.Right - i : hill.X + i, Flat + 3);
                Assert.IsTrue(made.Plan.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot == hook), $"seed {made.Plan.Seed}, {hook}");
            }
        }

        [Test]
        public void CrumbSendsUsToTheFourStandsOnEitherSideOfTheWorld()
        {
            var sides = new System.Collections.Generic.HashSet<(bool, bool)>();
            for (int seed = 1; seed <= 40; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                AdvicePlaces places = AdvicePlaces.Of(made.World, made.Plan);
                Area cave = places.GreatCave.Value;
                Area[] parts = made.Plan.Chambers.Where(c => c.Kind == ChamberKind.GreatCave).Select(c => c.Inside).ToArray();
                Assert.AreEqual(4, parts.Length);
                Assert.AreEqual((parts.Min(p => p.X), 48, 90, parts.Max(p => p.Top)), (cave.X, cave.Y, cave.Width, cave.Top));
                // Two shelves of two cut stones and two plinths of three by two, as on the drawing.
                int stones = 0;
                for (int x = cave.X; x <= cave.Right; x++)
                    for (int y = cave.Y; y <= cave.Top; y++)
                        if (made.World[new Spot(x, y)].Kind == BlockKind.CutSandstone)
                            stones++;
                Assert.AreEqual(16, stones, $"seed {seed}");
                bool woodWest = PartOf(made, SideKind.FrozenFall).X < made.World.Width / 2;
                bool caveWest = cave.X < made.World.Width / 2;
                sides.Add((woodWest, caveWest));
                Assert.AreEqual(woodWest != caveWest, places.CaveUnderSand, $"seed {seed}");
            }
            Assert.AreEqual(4, sides.Count);
        }

        [Test]
        public void WhiteStairHasOneBottomHookAmongEveryHookInTheWholeWorld()
        {
            var flips = new System.Collections.Generic.HashSet<bool>();
            for (int seed = 1; seed <= 40; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                WorldObjects objects = WorldObjects.Of(made.World, made.Plan);
                SidePart stair = PartOf(made, SideKind.WhiteStair);
                flips.Add(stair.Flipped);
                Spot[] hooks = objects.All.Where(it => it.Kind == ObjectKind.Hook).Select(it => it.Spot).ToArray();
                Spot[] seven = hooks.Where(s => s.X >= stair.X && s.X <= stair.Right && s.Y > Flat).OrderBy(s => s.Y).ToArray();
                Assert.AreEqual(7, seven.Length, $"seed {seed}");
                CollectionAssert.AreEqual(new[] { seven[0] }, hooks.Where(s => objects.IsBottomOfWhiteStair(s)), $"seed {seed}");
            }
            Assert.AreEqual(2, flips.Count);
        }

        [Test]
        public void WhatAWorldLacksIsNotGiven()
        {
            MadeWorld first = WorldMaker.Make(1, WorldRecipe.First);
            AdvicePlaces places = AdvicePlaces.Of(first.World, first.Plan);
            Assert.AreEqual((true, false, (Area?)null, (Area?)null), (places.HasBelfry, places.HasUncleGreen, places.RingingWood, places.Sandglass));

            Assert.IsFalse(places.HasCrookedHouse);

            Assert.IsNull(places.GreatCave);
            World larger = MeadowGroundTests.Make(1).World;
            Assert.IsNull(AdvicePlaces.Of(larger, new WorldPlan()).GreatCave);
            Assert.IsNull(AdvicePlaces.Of(larger, null).GreatCave);
            places = AdvicePlaces.Of(first.World, null);
            Assert.IsFalse(places.HasCrookedHouse);
            Assert.AreEqual((false, false, (Area?)null, (Area?)null), (places.HasBelfry, places.HasUncleGreen, places.RingingWood, places.Sandglass));
        }

        [Test]
        public void AHostKnowsThePlacesOfTheWorldItOpensAndFindsThem()
        {
            var saved = new SavedWorld(Guid.NewGuid(), "Larger", WorldMaker.Make(1, WorldRecipe.Larger));
            var host = new WorldHost(saved);
            WorldGuest wick = host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Wick", new Bag()), At(saved.Plan.Start));
            double now = 0;
            void Stands(Spot spot)
            {
                host.See(1, At(spot));
                host.Tick(now += 0.05);
            }

            Stands(saved.Plan.Start);
            CollectionAssert.IsEmpty(saved.Been.Places);
            Area wood = host.AdvicePlaces.RingingWood.Value, hill = host.AdvicePlaces.Sandglass.Value;
            Stands(new Spot(wood.X + 20, wood.Y));
            Stands(new Spot(hill.X + 25, hill.Y + 5));
            CollectionAssert.AreEqual(new[] { AdviceLine.RingingWood, AdviceLine.Sandglass }, saved.Been.Places);
            Assert.AreEqual(AdviceLine.Room, wick.Advice.Line);
        }

        private static Body At(Spot spot) => new Body(spot.X + 0.5f, spot.Y + 0.4f, 0.8f, 0.8f);
    }
}
