using System;
using System.Linq;

namespace Lantern.Rules
{
    // One order at a time. An interrupt discards the old fan, ride and hit record before starting its own.
    public sealed partial class WorldGuest
    {
        private NobodyHouse house;
        private BossStrike houseStrike;
        private GustRide ride;
        private CoughFlight cough;
        private GridMover tilt;
        private bool houseHit;

        public MothFan Soot => cough?.Balls;

        private void EndHouseOrder()
        {
            StandUp();
            ride = null;
            cough = null;
            tilt = null;
            houseStrike = null;
            houseHit = false;
        }

        private void BeginHouseOrder(BossState boss, BossAttack order)
        {
            house = new NobodyHouse(boss.Place);
            houseStrike = NobodyOrders.Strike(order, house);
            if (houseStrike is NobodyGust gust)
                ride = new GustRide(house, gust, World, Objects, Ground == null ? null : Ground.IsUnknown);
            if (houseStrike is NobodyCough fan)
                cough = new CoughFlight(fan, World);
            if (order.Move == (int)NobodyMove.Tilt)
                tilt = new GridMover(World, Objects, Ground);
            IsSitting = order.Move == (int)NobodyMove.Calm && order.Target == Player;
        }

        /// <summary>After one's own movement, in Host seconds. Reports hits and returns the carried or drawn body.</summary>
        public Body StepHouse(Body own, double since, double now, bool jumps, bool stands, bool moves = false)
        {
            if (moves || jumps)
                StandUp();
            if (!attacks.TryGetValue(NobodyHome.Number, out BossAttack order) || now <= since || now < order.Begins)
                return own;
            float from = (float)Math.Max(0, since - order.Begins), to = (float)(now - order.Begins);
            if (tilt != null)
            {
                float seconds = Math.Min(to, NobodyHome.TiltSeconds) - from;
                if (seconds <= 0 || !stands || !house.Holds(own))
                    return own;
                float remaining = house.Inside.Right + 1 - own.Width / 2 - own.X;
                return tilt.Across(own, Math.Clamp(3 * seconds, 0, Math.Max(0, remaining)), false, false, out _);
            }
            bool hit = false;
            if (ride != null)
                (own, hit) = ride.Step(own, from, to, jumps, stands);
            else if (cough != null)
                hit = cough.Step(own, from, to, stands);
            else if (stands && !houseHit && houseStrike != null && from < houseStrike.Length)
            {
                // A Fetch can cross the body between two pictures.
                float end = Math.Min(to, houseStrike.Length);
                for (float time = Math.Max(from, houseStrike.Warning); time <= end; time += 1f / 120)
                    if (houseStrike.Hurting(time).Any(strip => strip.Meets(own)))
                    {
                        hit = true;
                        break;
                    }
            }
            if (hit && !houseHit)
            {
                houseHit = true;
                BeHit(HurtBy.Boss(NobodyHome.Number, order.Number), now, own);
            }
            return own;
        }
    }
}
