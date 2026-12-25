using System;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        // How much further than 4 the Host may see the player from the cell: their picture is a little late.
        private const float OrderSlack = 1.5f;

        /// <summary>Which targets are open. Every hit that this Host answers goes through it.</summary>
        public OpenDoors Doors { get; } = new OpenDoors();

        /// <summary>
        /// The Grumpy Boxes that stand, as the Host has them. It takes away: Forget for who has left, CheckBox when a bag
        /// changes, Clear at a restart and when the World closes, Settle after digging.
        /// </summary>
        public GrumpyBoxes Boxes { get; }

        /// <summary>A player's PC says that the baton of this use was held: the box goes to this cell.</summary>
        public HitRefusal PlaceBox(int player, int use, World world, Spot cell, ILampRoom room, Body seen, double now)
        {
            Made made = Find(player, use);
            if (made == null || made.Stopped || made.Arrived <= now - Keep)
                return HitRefusal.UnknownUse;
            if (made.Refusal != HitRefusal.None)
                return made.Refusal;
            // Only a box's baton places a box, and each swing once.
            if (made.Blow.Weapon != ItemKind.GrumpyBox || made.Planted)
                return HitRefusal.UnknownUse;
            if (!seen.IsWithin(GrumpyBox.Within + OrderSlack, cell.X + 0.5f, cell.Y + 0.5f))
                return HitRefusal.TooFar;
            if (!Boxes.Stand(world, player, cell, room, now))
                return HitRefusal.NothingThere;
            made.Planted = true;
            Helpers.Remove(player);
            Uncles.Remove(player);
            return HitRefusal.None;
        }

        /// <summary>
        /// A player's PC says that they stepped on a lid and began its tune at this time. If the answer is not None,
        /// that PC stops its tune.
        /// </summary>
        public HitRefusal StartBox(int owner, double at, Body seen, double now)
        {
            GrumpyBox box = Boxes.Of(owner);
            if (box == null)
                return HitRefusal.NothingThere;
            if (!(now - at <= Late))
                return HitRefusal.TooLate;
            if (!box.IsNear(seen))
                return HitRefusal.TooFar;
            at = Math.Min(now + Ahead, at);
            if (box.Start(at))
                return HitRefusal.None;
            return box.StoodAt(at) ? HitRefusal.TooOften : HitRefusal.NothingThere;
        }

        /// <summary>What the fist of a box does to one Mob that its Punch names. It gives no Light.</summary>
        public HitAnswer BoxHit(int enemy, double now) =>
            new HitAnswer(HitRefusal.None, Doors.Raised(enemy, GrumpyBox.Damage, now));

        /// <summary>The same for the lamp that stands: else the item could be handed on, and a second one planted.</summary>
        public bool CheckLamp(int player, Bag bag) =>
            !Carries(bag, ItemKind.StreetLamp, ItemKind.StreetLamp) && Lamps.Remove(player);

        /// <summary>After a bag changed: takes the box away if its owner carries none. True if it did.</summary>
        public bool CheckBox(int player, Bag bag) =>
            !Carries(bag, ItemKind.GrumpyBox, ItemKind.GrumpyBox) && Boxes.Remove(player);
    }
}
