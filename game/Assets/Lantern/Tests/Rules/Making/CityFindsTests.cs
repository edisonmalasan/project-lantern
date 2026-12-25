using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What a player finds in the larger World: slice 2b-2d of docs/sandbox/ticket-lands-maker.md, with the numbers of
    /// first-world-maker.md, section 11.
    /// </summary>
    public sealed class CityFindsTests
    {
        // One World, its finds by kind, and who can come to them.
        private sealed class Made
        {
            public readonly World World;
            public readonly WorldPlan Plan;
            public readonly Chamber[] Open;
            public readonly string Of;
            private readonly Walk walk;

            public Made(int seed)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                Of = $"seed {seed}";
                Assert.IsNotNull(made.World, Of);
                World = made.World;
                Plan = made.Plan;
                Open = Plan.Chambers.Where(chamber => !chamber.IsSmallRoom).ToArray();
                // Throws if two things are in one Spot.
                WorldObjects.Of(World, Plan);
                walk = new Walker(World, Plan.Finds).From(Plan.Start, digs: false);
            }

            public Spot[] All(FindKind kind) => Plan.Finds.Where(find => find.Kind == kind).Select(find => find.Spot).ToArray();

            public bool IsAtHand(Spot spot) => Enumerable.Range(-1, 3)
                .Any(across => new[] { 0, 1 }.Any(down => walk.ReachesAndReturns(new Spot(spot.X + across, spot.Y - down))));

            public Chamber ChamberOf(Spot spot) => Plan.Chambers.SingleOrDefault(chamber => chamber.Inside.Contains(spot));

            public bool IsOnTheGrass(Spot spot) => spot.Y == Plan.Surface[spot.X] + 1;

            public Area[] Rooms => Plan.Houses.Select(house => new Area(house.X + 1, house.Y + 1, house.Width - 2, house.Height - 2)).ToArray();
        }

        private static readonly FindKind[] Strewn =
        {
            FindKind.FlatStone, FindKind.ScrapHeap, FindKind.Glowbud, FindKind.Lampcap, FindKind.Pot, FindKind.Chest, FindKind.SpareFlame,
            FindKind.PipeMouth, FindKind.Lamp, FindKind.Bed
        };

        [Test]
        public void TheFindsOfSeedsOneToAHundredAreAsTheSheetSays()
        {
            int west = 0, east = 0;
            for (int seed = 1; seed <= 100; seed++)
            {
                var made = new Made(seed);
                CheckCounts(made);
                foreach (FindKind kind in Strewn)
                    foreach (Spot spot in made.All(kind))
                    {
                        // Those on the pieces of the side lands are SidePiecesTests': one of them is only for two.
                        if (kind == FindKind.Pot && spot.Y > 190 && (spot.X < 208 || spot.X > 591))
                            continue;
                        // Some lie in niches of clear ice: SidePiecesTests and ChambersOfKindsTests.
                        Assert.IsTrue(made.IsAtHand(spot) || kind == FindKind.Pot && new[] { -1, 2 }.Any(up => made.World[new Spot(spot.X, spot.Y + up)].Kind == BlockKind.ClearIce), $"{made.Of}: no way to {kind} at {spot} and back");
                        Assert.AreEqual(BlockKind.None, made.World[spot].Kind, $"{made.Of}: {kind} at {spot}");
                        if (kind != FindKind.PipeMouth)
                            Assert.AreNotEqual(BlockKind.None, made.World[new Spot(spot.X, spot.Y - 1)].Kind, $"{made.Of}: {kind} at {spot} rests on nothing");
                    }
                CheckChests(made);
                CheckCity(made);
                CheckGrass(made);
                CheckStreetLamp(made);
                CheckPots(made);
                west += made.All(FindKind.ScrapHeap).Count(heap => heap.X < 208);
                east += made.All(FindKind.ScrapHeap).Count(heap => heap.X > 591);
            }
            // Heaps lie across the whole width.
            Assert.Greater(west, 500);
            Assert.Greater(east, 500);
        }

        private static void CheckCounts(Made made)
        {
            foreach ((FindKind kind, int least, int most) in new[]
            {
                (FindKind.FlatStone, 90, 110), (FindKind.ScrapHeap, 60, 72), (FindKind.Glowbud, 32, 40), (FindKind.Lampcap, 3 * 28, 3 * 34),
                (FindKind.Pot, 520, 580), (FindKind.Chest, 20, 20), (FindKind.SpareFlame, 2, 2), (FindKind.StreetLamp, 1, 1),
                (FindKind.PipeMouth, 48, 72), (FindKind.Lamp, 2, 2), (FindKind.Bed, 6, 6)
            })
                Assert.That(made.All(kind).Length, Is.InRange(least, most), $"{made.Of}: {kind}");
        }

        private static bool AreNear(Spot one, Spot other) => Math.Abs(one.X - other.X) < 30 && Math.Abs(one.Y - other.Y) < 30;

        private static void CheckChests(Made made)
        {
            WorldPlan plan = made.Plan;
            Spot[] chests = made.All(FindKind.Chest);
            for (int i = 0; i < chests.Length; i++)
                for (int other = 0; other < i; other++)
                    Assert.IsFalse(AreNear(chests[i], chests[other]), $"{made.Of}: {chests[i]} and {chests[other]}");
            Assert.AreEqual(chests.Length, chests.Distinct().Count(), made.Of);

            Chamber[] with = chests.Select(made.ChamberOf).Where(chamber => chamber != null).ToArray();
            Assert.AreEqual(with.Length, with.Distinct().Count(), $"{made.Of}: one in a chamber at most");
            CollectionAssert.Contains(chests, plan.GrumpyBoxChest, made.Of);
            Assert.AreEqual(10, made.ChamberOf(plan.GrumpyBoxChest)?.Inside.Width, $"{made.Of}: Grumpy Box is in the Lamplighter's Room");
            CollectionAssert.Contains(chests, plan.LowNoteChest, made.Of);
            Chamber low = made.ChamberOf(plan.LowNoteChest);
            Assert.IsTrue(low != null && !low.IsUpper && !low.IsSmallRoom, $"{made.Of}: the Low Note is in a lower chamber");
            int near = plan.Entrances[0].X;
            Chamber under = plan.Chambers.Single(chamber => chamber.Floor >= 156 && (chamber.Inside.X - 16) / 48 == (near - 16) / 48);
            // The one in a den was there before. Where it is too near to the whole chamber, that chest goes elsewhere.
            Spot den = chests.Single(chest => plan.Reserved.Any(place => place.Width == 10 && place.Height == 7 && place.Contains(chest)));
            bool isTooNear = AreNear(den, new Spot(under.Inside.X, under.Floor + 1)) && AreNear(den, new Spot(under.Inside.Right, under.Floor + 1));
            Assert.AreEqual(!isTooNear, with.Contains(under), $"{made.Of}: under the near way down");

            // One is in a den, one in the Lamplighter's Room, one on each tall piece of the side lands (SidePiecesTests), one in
            // the tomb over its burrow. The house has one, if no other is too near to it. The ice hall's is one of the upper ones.
            int upper = with.Count(chamber => chamber.IsUpper && !chamber.IsSmallRoom), lower = with.Count(chamber => !chamber.IsUpper && !chamber.IsSmallRoom);
            Area[] rooms = made.Rooms;
            Spot[] inHouses = chests.Where(chest => rooms.Any(room => room.Contains(chest))).ToArray();
            Assert.AreEqual(15, upper + lower + inHouses.Length, made.Of);
            Assert.GreaterOrEqual(upper, isTooNear ? 4 : 5, made.Of);
            Assert.GreaterOrEqual(lower, 9, made.Of);
            Assert.LessOrEqual(inHouses.Length, 1, made.Of);
            int FromStart(Area room) => Math.Min(Math.Abs(room.X - 1 - 400), Math.Abs(room.Right + 1 - 400));
            foreach (Area room in rooms)
                if (inHouses.Length == 0 || FromStart(room) < FromStart(rooms.Single(one => one.Contains(inHouses[0]))))
                    for (int x = room.X; x <= room.Right; x++)
                    {
                        var spot = new Spot(x, room.Y);
                        Assert.IsTrue(made.All(FindKind.Bed).Contains(spot) || chests.Any(chest => AreNear(chest, spot)), $"{made.Of}: a chest could be at {spot}");
                    }
        }

        private static void CheckCity(Made made)
        {
            WorldPlan plan = made.Plan;
            foreach (Spot stone in made.All(FindKind.FlatStone))
                Assert.IsTrue(plan.StreamBeds.Any(bed => bed.Contains(stone)), $"{made.Of}: {stone} is in no stream bed");

            Spot[] flames = made.All(FindKind.SpareFlame);
            Assert.GreaterOrEqual(Math.Abs(flames[0].X - flames[1].X), 150, made.Of);
            foreach (Spot flame in flames)
            {
                Assert.GreaterOrEqual(Math.Abs(flame.X - 400), 80, made.Of);
                Assert.IsTrue(made.Open.Any(chamber => !chamber.IsUpper && chamber.Inside.Contains(flame)), $"{made.Of}: {flame}");
            }

            // Three in a chamber, and none under the side lands but in the Caverns.
            Chamber[] pipes = made.All(FindKind.PipeMouth)
                .Select(pipe => made.Open.Single(chamber => chamber.Inside.Around(1, 0).Contains(pipe))).ToArray();
            Assert.That(pipes.Distinct().Count(), Is.InRange(16, 24), made.Of);
            Assert.IsTrue(pipes.GroupBy(chamber => chamber).All(group => group.Count() == 3), made.Of);
            Assert.IsTrue(pipes.All(chamber => !chamber.IsUpper || chamber.Slot >= 4 && chamber.Slot <= 11), made.Of);

            Chamber[] cellars = plan.Chambers.Where(chamber => chamber.IsSmallRoom && chamber.Inside.Width == 24).ToArray();
            Spot[] lampcaps = made.All(FindKind.Lampcap);
            foreach (Chamber cellar in cellars)
                Assert.That(lampcaps.Count(cellar.Inside.Contains), Is.InRange(28, 34), $"{made.Of}: {cellar.Inside}");
            Chamber room = plan.Chambers.Single(chamber => chamber.IsSmallRoom && chamber.Inside.Width == 10);
            Assert.IsTrue(made.All(FindKind.Lamp).Contains(new Spot(room.Middle, room.Floor)), $"{made.Of}: the Lamplighter's lamp");
        }

        private static void CheckGrass(Made made)
        {
            WorldPlan plan = made.Plan;
            Spot[] glowbuds = made.All(FindKind.Glowbud), heaps = made.All(FindKind.ScrapHeap);
            int lamp = made.All(FindKind.Lamp).Single(spot => spot.Y == 191).X;
            Assert.GreaterOrEqual(glowbuds.Count(bud => Math.Abs(bud.X - lamp) <= 12), 4, made.Of);
            Area near = plan.Entrances[0];
            Assert.IsTrue(glowbuds.Any(bud => bud.X == near.X - 1 || bud.X == near.Right + 1), $"{made.Of}: at the near way down");
            Assert.GreaterOrEqual(heaps.Count(heap => Math.Abs(heap.X - 400) <= 40), 6, made.Of);
            // They grow in the Meadow only.
            Assert.IsTrue(glowbuds.All(bud => bud.X >= 208 && bud.X <= 591), made.Of);
            Area[] rooms = made.Rooms, greatPlaces = GreatPlacesTests.WholesOf(made.World, plan);
            foreach (Spot spot in glowbuds.Concat(heaps))
            {
                if (heaps.Contains(spot) && rooms.Any(room => room.Contains(spot)))
                    continue;
                // A workshop has its own, and the Old Mine: ChambersOfKindsTests and GreatPlacesTests.
                if (heaps.Contains(spot) && (made.ChamberOf(spot)?.Kind == ChamberKind.Workshop || greatPlaces.Any(place => place.Contains(spot))))
                    continue;
                Assert.IsTrue(made.IsOnTheGrass(spot), $"{made.Of}: {spot}");
                Assert.IsFalse(plan.Reserved.Any(place => place.Contains(spot)), $"{made.Of}: {spot} is in a reserved place");
                Assert.IsFalse(plan.Entrances.Any(entrance => entrance.HasColumn(spot.X)), $"{made.Of}: {spot} is over a way down");
            }
        }

        private static void CheckStreetLamp(Made made)
        {
            Spot lamp = made.All(FindKind.StreetLamp).Single();
            string of = $"{made.Of}: {lamp}";
            Assert.That(Math.Abs(lamp.X - 400), Is.InRange(40, 100), of);
            Assert.That(made.Plan.Surface[lamp.X] - lamp.Y, Is.InRange(3, 10), of);
            CollectionAssert.Contains(new[] { BlockKind.MeadowSoil, BlockKind.Stone }, made.World[lamp].Kind, of);
            Assert.IsFalse(made.Plan.Reserved.Any(place => place.Contains(lamp)), of);
        }

        private static void CheckPots(Made made)
        {
            WorldPlan plan = made.Plan;
            Spot[] pots = made.All(FindKind.Pot);
            // Those of the great places are GreatPlacesTests'.
            foreach (Chamber chamber in made.Open.Where(chamber => !chamber.IsGreatPlace))
                Assert.GreaterOrEqual(pots.Count(chamber.Inside.Contains), 2, $"{made.Of}: {chamber.Inside}");
            foreach (Area room in made.Rooms)
                Assert.IsTrue(pots.Count(room.Contains) == 2 || plan.Finds.Count(find => room.Contains(find.Spot)) == room.Width, $"{made.Of}: {room}");
            // One on the highest Platform of the near way down.
            Area near = plan.Entrances[0];
            int highest = 190;
            while (!Enumerable.Range(near.X, 4).Any(x => made.World[new Spot(x, highest - 1)].Kind != BlockKind.None))
                highest--;
            Assert.IsTrue(pots.Any(pot => pot.Y == highest && near.HasColumn(pot.X)), $"{made.Of}: down the near way");
            // And some in the burrows, which are ways like any other.
            Assert.GreaterOrEqual(pots.Count(pot => pot.Y >= 178 && pot.Y <= 181 && !near.HasColumn(pot.X)), 2, $"{made.Of}: in the burrows");
        }

        [Test]
        public void OneCanDigToTheStreetLamp()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                Spot lamp = made.Plan.Finds.Single(find => find.Kind == FindKind.StreetLamp).Spot;
                Walk digging = new Walker(made.World, made.Plan.Finds).From(made.Plan.Start, digs: true);
                Assert.IsTrue(Enumerable.Range(-1, 3).Any(across => Enumerable.Range(-1, 3)
                    .Any(up => digging.ReachesAndReturns(new Spot(lamp.X + across, lamp.Y + up)))), $"seed {seed}: {lamp}");
            }
        }
    }
}
