using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The traps of the World, which WorldTraps steps. The Host says who sets them off and what their pins do to Mobs. A
    // player's own PC says that it crossed a thread and that a pin hit, and the Host looks whether it can be.
    public sealed partial class WorldHost
    {
        // Who a hit is by when no player dealt it.
        private const int NoPlayer = -1;

        private WorldTraps traps = new WorldTraps();
        // Where each Mob was at the step before, and what everybody was last told of each trap.
        private Dictionary<int, Body> mobsWere = new Dictionary<int, Body>();
        private readonly Dictionary<int, byte[]> trapsTold = new Dictionary<int, byte[]>();
        // The threads that players have said they crossed since the last step.
        private readonly HashSet<int> crossed = new HashSet<int>();

        /// <summary>The traps of this World.</summary>
        public WorldTraps Traps => traps;

        private void StepTraps(double passed)
        {
            if (!(passed > 0))
                return;
            var players = new List<TrapBody>();
            foreach (Guest guest in Everybody())
            {
                if (guest.Seen is Body now && (guest.Stands || guest.Life?.State == LifeState.Ghost))
                    players.Add(new TrapBody(guest.Stands ? TrapBodyKind.Player : TrapBodyKind.Ghost, guest.Who.Id,
                        guest.TrapFrom ?? now, now));
                guest.TrapFrom = guest.Seen;
            }

            var mobs = new List<TrapBody>();
            var numbers = new Dictionary<Guid, int>();
            var are = new Dictionary<int, Body>();
            foreach (int mob in MobsThere.Ids.ToList())
                if (BodyOf(MobsThere[mob]) is Body now)
                {
                    // A trap tells them apart as it does characters, whose ids are never like these.
                    var id = new Guid(mob, 1, 0, new byte[8]);
                    mobs.Add(new TrapBody(TrapBodyKind.Mob, id, mobsWere.TryGetValue(mob, out Body was) ? was : now, now));
                    numbers[id] = mob;
                    are[mob] = now;
                }
            mobsWere = are;

            foreach ((int number, PinEvent what) in traps.Passes(world, clock, passed, players, mobs, IsNearSomebody, crossed))
                if (what.News == PinNews.Hits && numbers.TryGetValue(what.Who, out int mob) && MobsThere.Has(mob))
                {
                    Trap organ = traps.Find(number);
                    int muzzle = organ.At.X + (organ.FacesRight ? 1 : 0);
                    // The pin has stopped at it all the same.
                    var pinFrom = new Body(muzzle, organ.At.Y + 0.5f, 0, 0);
                    if (!Stopped(HitTarget.Mob(mob), pinFrom))
                        Hurt(HitTarget.Mob(mob), NoPlayer, what.Damage, muzzle, byHelper: true, origin: pinFrom);
                }
            crossed.Clear();
            TellTraps();
        }

        // Land that a player's PC has, or soon will.
        private bool IsNearSomebody(Spot spot)
        {
            int x = Chunk.Along(spot.X, world.Width), y = Chunk.Along(spot.Y, world.Height);
            return Everybody().Any(guest => guest.Seen is Body body
                && Math.Abs(Chunk.Along(body.X, world.Width) - x) <= ChunkSender.Around
                && Math.Abs(Chunk.Along(body.Y, world.Height) - y) <= ChunkSender.Around);
        }

        private void CrossLine(Asked asked, int number, float fromX, float fromY, float toX, float toY)
        {
            Trap thread = traps.Find(number);
            Guest guest = asked.Guest;
            // Both ends of their way are near where the Host saw them. A place that is no number is near nothing.
            if (asked.IsTooFast || thread?.Kind != TrapKind.TripThread
                || !guest.SeenNear(fromX, fromY, clock).IsWithin(BlockHost.Behind, fromX, fromY)
                || !guest.SeenNear(toX, toY, clock).IsWithin(BlockHost.Behind, toX, toY))
                return;
            Body from = new Body(fromX, fromY, asked.Seen.Width, asked.Seen.Height),
                to = new Body(toX, toY, asked.Seen.Width, asked.Seen.Height);
            if (TripThread.Crosses(thread.At, thread.End, from, to) && (guest.IsOfTheHost || guest.Has(Chunk.Of(thread.At))))
                crossed.Add(number);
        }

        // What a pin takes of them, if it can have hit them as their PC says; else 0.
        private int PinTakes(HurtBy by, Asked asked, double struck) =>
            !asked.IsFarFromThere && !IsInside(asked.Player, struck)
            && traps.MayHit(by.Number, by.Which, by.Part, asked.Guest.Who.Id, asked.There, struck, clock)
                ? PinOrgan.TakesFromPlayer(asked.Bag.ArmourPoints, asked.Guest.Life.Most)
                : 0;

        // Everybody hears of each trap when it changes.
        private void TellTraps()
        {
            foreach (Trap trap in traps.All)
            {
                byte[] message = TrapSeen.Message(trap);
                if (!trapsTold.TryGetValue(trap.Number, out byte[] told) || !told.SequenceEqual(message))
                {
                    trapsTold[trap.Number] = message;
                    TellEverybody(message);
                }
            }
            foreach (int gone in trapsTold.Keys.Where(number => traps.Find(number) == null).ToList())
            {
                trapsTold.Remove(gone);
                TellEverybody(TrapSeen.Gone(gone));
            }
        }

        private void TellAllTraps(Guest guest)
        {
            foreach (Trap trap in traps.All)
                guest.Send(TrapSeen.Message(trap));
        }
    }
}
