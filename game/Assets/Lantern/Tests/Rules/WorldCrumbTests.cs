using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot Baker = new Spot(163, Ground);

        private void StoppedBaker()
        {
            var plan = new WorldPlan { Start = new Spot(163, Ground + 9), Belfry = new Area(1, 1, 3, 3) };
            plan.Finds.Add(new Find(FindKind.Crumb, Baker));
            objects.Put(new WorldObject(ObjectKind.Crumb, Baker));
            host = new WorldHost(truth, objects, loose, visits, plan: plan);
        }

        [Test]
        public void AGuestHearsOfCrumbBeforeTheGroundArrives()
        {
            StoppedBaker();
            Pc reed = Joined(1, 124);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 136));
            Assert.Less(reed.ToGuest.Sent.FindIndex(message => message[0] == 136),
                reed.ToGuest.Sent.FindIndex(message => message[0] == 66));
            Assert.AreEqual((byte)1, reed.ToGuest.Sent.Single(message => message[0] == 136)[1]);
            Assert.AreEqual(Baker, reed.Guest.Residents[ResidentKind.Crumb].Feet);
            Pc wick = JoinedHere(2, 164, With());
            Assert.AreEqual(ResidentAct.Stopped, wick.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 136));
        }

        [Test]
        public void TheFirstThreeKnocksRepeatAndLeanTheFlameEvenWhenMuted()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163.5f);
            var ear = new ResidentListener();
            var start = new Body(163.5f, Ground + 10, 1, 2);
            ResidentKnock? Hear(double time) => ear.Listen(reed.Guest.Residents.Values, start, time);
            Assert.IsNull(Hear(236));
            Assert.IsNull(Hear(239.99));
            ResidentKnock first = Hear(240).Value;
            Assert.AreEqual((ResidentKind.Crumb, 0f, -1f, true), (first.Kind, first.X, first.Y, first.First));
            Assert.AreEqual(0.7975, first.Gain, 1e-5);
            Assert.IsNull(Hear(240));
            Assert.IsNull(Hear(240.29));
            Assert.IsFalse(Hear(240.3).Value.First);
            Assert.IsNull(Hear(240.59));
            Assert.IsFalse(Hear(240.61).Value.First);
            Assert.IsNull(Hear(243.99));
            Assert.IsFalse(Hear(244).Value.First);
        }

        [Test]
        public void OnlyTheNearestStoppedOneKnocksUpToFortyBlocksThroughStone()
        {
            var crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, Baker);
            var peg = new ResidentState(ResidentKind.Peg, ResidentAct.Stopped, new Spot(167, Ground));
            ResidentKnock? At(float x, params ResidentState[] all) =>
                new ResidentListener().Listen(all, new Body(x, Ground + 1, 1, 2), 240);
            Assert.IsNull(At(123.49f, crumb));
            Assert.AreEqual(0.1, At(123.5f, crumb).Value.Gain, 1e-5);
            Assert.AreEqual(1, At(163.5f, crumb).Value.Gain);
            Assert.AreEqual(1, At(123.5f, crumb).Value.X);
            Assert.AreEqual(-1, At(203.5f, crumb).Value.X);
            Assert.AreEqual(ResidentKind.Crumb, At(165.5f, peg, crumb).Value.Kind);
            Assert.AreEqual(ResidentKind.Peg, At(166, crumb, peg).Value.Kind);
            Assert.IsNull(At(163.5f, new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, Baker)));
        }

        [Test]
        public void TheStoppedBakerAndTheBlockBelowStayUntilWaking()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163.5f);
            foreach (Spot spot in new[] { Baker, new Spot(163, Ground + 1), new Spot(163, Ground - 1) })
                Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(spot, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Gather(Baker, reed.Body));
            Assert.AreEqual(ObjectKind.Crumb, objects[Baker].Kind);
            Assert.IsFalse(objects.IsProtected(new Spot(162, Ground - 1)));
        }

        [Test]
        public void BadNewsOfTheBakerChangesNothing()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163);
            byte[] first = reed.ToGuest.Sent.Single(message => message[0] == 136);
            Assert.AreEqual(8, first.Length);
            foreach (var change in new[] { (1, 2), (2, 0), (2, 9), (4, 2), (6, 2), (7, 2) })
            {
                byte[] bad = (byte[])first.Clone();
                bad[3] = 42;
                bad[change.Item1] = (byte)change.Item2;
                reed.Guest.Hear(bad);
                Assert.AreEqual(1, reed.Guest.Residents.Count);
                Assert.AreEqual(Baker, reed.Guest.Residents[ResidentKind.Crumb].Feet);
            }
        }

        [Test]
        public void FallingRubbleStopsAboveTheBaker()
        {
            StoppedBaker();
            Pile(163, Ground + 4, 1);
            truth[new Spot(163, Ground + 3)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, 163);
            Undercut(163, Ground + 3);
            Play(3);
            Assert.AreEqual($"{Ground + 2}", RubbleIn(truth, 163));
            Assert.AreEqual(ObjectKind.Crumb, reed.Guest.Objects[Baker].Kind);
        }

        [Test]
        public void ASteadyThreadGivesOneLightAndWakesOneBaker()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            Holds(reed, ThreadEnd.OnObject(Baker));
            Assert.AreEqual(3, Life(1).Light);
            Play(0.6);
            Assert.AreEqual(2, reed.Guest.Lives[1].Light);
            Assert.AreEqual(ResidentAct.ToLamp, reed.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.IsNull(objects[Baker]);
            Assert.IsNull(reed.Guest.Objects[Baker]);
            Assert.IsFalse(objects.IsProtected(new Spot(163, Ground - 1)));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void AWorldWithNoFindHasNoBakerOrKnock()
        {
            Pc reed = Joined(1);
            Assert.IsEmpty(reed.Guest.Residents);
            Assert.IsNull(new ResidentListener().Listen(reed.Guest.Residents.Values, reed.Body, 240));
        }
    }
}
