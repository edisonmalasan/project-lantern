using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What the head of the Pond on a Stick has become: docs/sandbox/uncle-weapons.md, section 3. In the order of its
    /// table: a thing that belongs to two rows takes the one further down. One more than the number is the strength of the
    /// blow, which is sent: never change one.
    /// </summary>
    public enum PondHead : byte
    {
        Pond = 0,
        /// <summary>It hits harder.</summary>
        Heavy = 1,
        /// <summary>It reaches further.</summary>
        Plank = 2,
        /// <summary>To throw small Mobs up. Not built yet: it hits as a plain pond.</summary>
        Springy = 3,
        /// <summary>To roll off the stick. Not built yet: it hits as a plain pond.</summary>
        Round = 4,
        /// <summary>Whom it hits is Stuck.</summary>
        Sticky = 5,
        /// <summary>It lights the place round it, which is the picture's matter.</summary>
        Shining = 6
    }

    /// <summary>
    /// The head of one player's Pond on a Stick: it takes the shape of what it hit last, for a while. The player's own PC
    /// has one, and the Host has its own for each player.
    /// </summary>
    public sealed class PondShape
    {
        /// <summary>So many seconds it keeps a shape, counted from the swing that took it.</summary>
        public const double Lasts = 10;

        private PondHead head;
        private double from = double.NegativeInfinity;

        /// <summary>The swing that began to strike at this time took it. It counts from the next one on.</summary>
        public void Take(PondHead taken, double struck)
        {
            head = taken;
            from = struck;
        }

        /// <summary>The Host did not agree: it is a plain pond again.</summary>
        public void Lose() => head = PondHead.Pond;

        /// <summary>For a swing that strikes then.</summary>
        public PondHead At(double time) => time < from + Lasts ? head : PondHead.Pond;

        /// <summary>For the Blow of a swing that strikes then.</summary>
        public int StrengthAt(double time) => StrengthOf(At(time));

        public static int StrengthOf(PondHead head) => (int)head + 1;

        /// <summary>
        /// The first thing in the way of a swing that hit nobody, or null: straight from the player's middle, in one of the
        /// four directions, as far as it reaches. Tell the Host with WorldGuest.TakeShape.
        /// </summary>
        public static Spot? FirstThing(World world, WorldObjects objects, Blow swing)
        {
            float reach = Weapon.PondOnAStick.Of(swing.Strength).Reach * swing.Size;
            bool upright = Math.Abs(swing.DirY) > Math.Abs(swing.DirX);
            int way = (upright ? swing.DirY : swing.DirX) < 0 ? -1 : 1;
            float middle = upright ? swing.Y : swing.X;
            var own = new Spot((int)Math.Floor(swing.X), (int)Math.Floor(swing.Y));
            for (int i = 0; i == 0 || Math.Abs((upright ? own.Y : own.X) + i * way + (way > 0 ? 0 : 1) - middle) <= reach; i++)
            {
                Spot at = upright ? new Spot(own.X, own.Y + i * way) : new Spot(own.X + i * way, own.Y);
                if (HeadOf(world, objects, at) != null)
                    return at;
            }
            return null;
        }

        /// <summary>What this Spot makes of the head, for Take; null if nothing is there. An object goes before a Platform it stands in.</summary>
        public static PondHead? HeadOf(World world, WorldObjects objects, Spot spot)
        {
            Block block = world[spot];
            // Nobody sees what lies in a Block, nor where players appear, and the empty plot is only kept free.
            if (!block.IsSolid && objects[spot] is WorldObject there && there.Kind != ObjectKind.Start && there.Kind != ObjectKind.EmptyPlot)
                return ObjectType.Of(there.Kind).Head;
            return block.CarriesFeet ? BlockType.Of(block.Kind).Head : (PondHead?)null;
        }
    }
}
