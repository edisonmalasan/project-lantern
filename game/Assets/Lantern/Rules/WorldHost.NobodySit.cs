using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // In Host order. Both the player and the floor Spot stay spent, even if either goes away.
        private readonly List<BossPart> seats = new List<BossPart>();

        private Refusal Sit(Asked asked, double since, Spot seat, byte bench)
        {
            if (!IsHomeFighting || bosses[NobodyHome.Number].Now.Since != since)
                return Refusal.Changed;
            if (asked.IsFarFromThere || !(asked.Guest.Seen is Body here) || !home.Holds(here))
                return Refusal.TooFar;
            if (!homeFight.IsIn(asked.Player))
                return Refusal.NotYet;
            Refusal why = NobodySeats.Check(home, objects, PartsOf(NobodyHome.Number), asked.Player,
                asked.Guest.Life.State, asked.There, seat, bench);
            if (why != Refusal.None)
                return why;

            InterruptHouse();
            seats.Add(new BossPart((byte)NobodyPart.Calm, NextPart(), 0, seat.X, seat.Y, asked.Player));
            BossAttacks(NobodyHome.Number, (int)NobodyMove.Calm, asked.Player, clock, home.Stove.X, seat.X, seat.Y, bench);
            homeNextAttack = clock + NobodyHome.CalmSeconds;
            TellHomeParts();
            return Refusal.None;
        }

        private bool IsCalm => seats.Count != 0 && seats[seats.Count - 1].Kind == (byte)NobodyPart.Calm;

        private void EndCalm()
        {
            int last = seats.Count - 1;
            BossPart seat = seats[last];
            seats[last] = new BossPart((byte)NobodyPart.Spent, seat.Number, 0, seat.X, seat.Y, seat.Sitter);
        }

        // Stop the set where it really is. The next Gust continues from that edge toward the same end.
        private void InterruptHouse()
        {
            BossThere there = bosses[NobodyHome.Number];
            if (there.Attack is BossAttack order)
            {
                dangers.Remove(HurtBy.Boss(NobodyHome.Number, order.Number));
                EndAttack(there);
            }
            if (homeStrike is NobodyGust gust)
            {
                setLeft = gust.LeftAt((float)(clock - homeStrikeBegan)) - home.Whole.X;
                StandFurnitureUp(clock);
            }
            if (IsCalm)
                EndCalm();
            homeStrike = null;
            openStove = 0;
            isStoveHeld = false;
        }
    }
}
