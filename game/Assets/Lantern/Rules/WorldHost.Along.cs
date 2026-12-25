using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What can take a small Mob along.</summary>
    public enum TakerKind : byte
    {
        /// <summary>The Mob runs back with a thrown Thigh Bone.</summary>
        Bone = 1,
        /// <summary>It is rolled into a Snow Roller's ball.</summary>
        Ball = 2,
        /// <summary>A Cold Nose has it in its mouth.</summary>
        Nose = 3
    }

    /// <summary>Who takes a Mob along: this thing of this player. Number tells two of one kind apart, such as two balls.</summary>
    public readonly struct Taker : IEquatable<Taker>
    {
        public readonly TakerKind Kind;
        public readonly int Player, Number;

        public Taker(TakerKind kind, int player, int number)
        {
            Kind = kind;
            Player = player;
            Number = number;
        }

        public bool Equals(Taker other) => (Kind, Player, Number) == (other.Kind, other.Player, other.Number);
        public override bool Equals(object other) => other is Taker taker && Equals(taker);
        public override int GetHashCode() => (Kind, Player, Number).GetHashCode();
    }

    // Taking a small Mob along, one rule for every weapon that does: docs/sandbox/ticket-land-weapons.md.
    public sealed partial class WorldHost
    {
        // Between two looks at whether its way is free, in Blocks. Less than any Block is wide.
        private const float AlongPiece = 0.5f;

        // How each is now, and until when.
        private readonly Dictionary<int, (Taker By, double Until, MobState Now)> taken = new Dictionary<int, (Taker, double, MobState)>();

        /// <summary>
        /// Something takes this Mob along (MobAct.Along). Until MobLetGo it neither goes, falls nor attacks by itself, and what
        /// it had begun is over: the Host keeps it as it is, whatever is said of it.
        /// </summary>
        public event Action<int> MobTaken;

        /// <summary>What takes this Mob along now; null if nothing does.</summary>
        public Taker? TakerOf(int mob) => taken.TryGetValue(mob, out (Taker By, double, MobState) one) ? one.By : (Taker?)null;

        /// <summary>Whether this player's things could take that Mob along now.</summary>
        public bool MayTakeAlong(int mob, int player)
        {
            if (!guests.TryGetValue(player, out Guest guest) || !guest.Stands || !CanBeHeld(mob))
                return false;
            MobState it = MobsThere[mob];
            // One that is Stuck, on a wall or already taken along is stopped, and MayStop says no.
            return it.Line.IsSmall && it.HoldsThread && WallJelly.CanBeStopped(world, it) && MobStops.MayStop(mob, clock)
                && it.Act is MobAct.Goes or MobAct.Warns or MobAct.Rests or MobAct.Flees or MobAct.Frozen or MobAct.Hops or MobAct.Stamps
                    or MobAct.Sleeps or MobAct.Bare or MobAct.Blind;
        }

        /// <summary>
        /// This takes the Mob along from now, until then at the latest. False if it may not: then nothing has happened. Of two
        /// at once the first gets it. Move it with CarriesTo. It counts as a stop (MobStops) that ends when it is let go.
        /// </summary>
        public bool TakeAlong(int mob, Taker by, double until)
        {
            if (!(until > clock) || !MayTakeAlong(mob, by.Player))
                return false;
            MobStops.Stops(mob, until);
            taken.Add(mob, (by, until, MobsThere[mob].Doing(MobAct.Along, clock)));
            KeepTaken(mob);
            ReleaseCamel(mob);
            MobTaken?.Invoke(mob);
            return true;
        }

        /// <summary>
        /// It takes the Mob there, its middle, in a straight line. False if it does not have it any more. If something solid is
        /// in the way it gets as far as there is room, and is let go there.
        /// </summary>
        public bool CarriesTo(int mob, Taker by, float x, float y)
        {
            if (!taken.TryGetValue(mob, out (Taker By, double Until, MobState Now) one) || !one.By.Equals(by))
                return false;
            MobState from = one.Now, there = from;
            int pieces = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(x - from.X), Math.Abs(y - from.Y)) / AlongPiece));
            bool isFree = true;
            for (int i = 1; i <= pieces && isFree; i++)
            {
                MobState next = i == pieces ? from.At(x, y, from.FacesRight)
                    : from.At(from.X + (x - from.X) * i / pieces, from.Y + (y - from.Y) * i / pieces, from.FacesRight);
                if (isFree = HasRoomFor(next.Room))
                    there = next;
            }
            taken[mob] = (by, one.Until, there);
            KeepTaken(mob);
            if (!isFree)
                LetGoOfTaken(mob);
            return isFree;
        }

        /// <summary>Whatever takes this Mob along lets it go where it is. Nothing if nothing does.</summary>
        public void LetGoOfTaken(int mob)
        {
            if (!taken.TryGetValue(mob, out (Taker, double, MobState Now) one))
                return;
            taken.Remove(mob);
            MobStops.Stops(mob, clock);
            MobsThere.Set(mob, one.Now.With(MobsThere[mob].Health).Doing(MobAct.Rests, clock));
            MobLetGo?.Invoke(mob);
        }

        // They fell or left.
        private void LetGoOfTakenBy(int player)
        {
            foreach (int mob in taken.Where(one => one.Value.By.Player == player).Select(one => one.Key).ToList())
                LetGoOfTaken(mob);
        }

        private void TendTaken()
        {
            foreach (int mob in taken.Keys.ToList())
                // Whoever heard of another may have ended this one.
                if (!taken.TryGetValue(mob, out (Taker, double Until, MobState) one))
                    continue;
                else if (clock >= one.Until)
                    LetGoOfTaken(mob);
                else
                    KeepTaken(mob);
        }

        // Whoever moves the Mobs may not have heard of it yet.
        private void KeepTaken(int mob) => MobsThere.Set(mob, taken[mob].Now.With(MobsThere[mob].Health));

        private bool HasRoomFor(Body body)
        {
            if (!FreeAir.HasRoom(world, body))
                return false;
            for (int x = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch); x <= (int)Math.Floor(body.X + body.Width / 2 - Body.Touch); x++)
                for (int y = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch); y <= (int)Math.Floor(body.Y + body.Height / 2 - Body.Touch); y++)
                    if (objects.IsShutDoor(new Spot(x, y)))
                        return false;
            return true;
        }
    }
}
