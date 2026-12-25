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
        }
    }
}
