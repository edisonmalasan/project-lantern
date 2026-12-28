using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private (Pc, WorldHand) HangsWithDrops()
        {
            ARoomToSwingIn();
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.TenDrops, 1)), (2, new Stack(ItemKind.StrayHand, 1)));
            Use(hand, reed, new HandInput { Choose = 1 }, Tick);
            Holds(reed, OnHook);
            return (reed, hand);
        }

        private Blow Toss(Pc pc, int many, bool big = false)
        {
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.TenDrops, ItemKind.TenDrops,
                pc.Body.X, pc.Body.Y, 1, 0, now, isBig: big, aims: new HitTarget[many]);
            pc.Guest.Use(blow, pc.Body);
            return blow;
        }

        [Test]
        public void LitDropsStayAfterReleaseAndGoOnceWithTheThrowOnASlowLine()
        {
            (Pc reed, _) = HangsWithDrops();
            Pc wick = Joined(2);
            Fight(5);
            reed.Guest.LetGo(reed.Body);
            Fight(1);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            int mob = Dummy(164);
            Blow thrown = Toss(reed, 15);
            Fight(0.4);
            Assert.AreEqual(15, seen?.Aims.Count);
            Assert.AreEqual(15, new DropThrow(seen.Value).Drops.Count);
            Assert.IsFalse(ThreadSpark.Runs(seen.Value));
            Hit(reed, thrown, HitTarget.Mob(mob), 14);
            Fight(0.5);
            Assert.AreEqual(59995, Mobs[mob].Health);
            seen = null;
            Fight(2);
            Toss(reed, 11);
            Fight(0.5);
            Assert.IsNull(seen);
        }
    }
}
