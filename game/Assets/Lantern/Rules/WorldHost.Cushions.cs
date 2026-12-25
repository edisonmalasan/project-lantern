using System;

namespace Lantern.Rules
{
    // Who landed on a cushion of jelly. Their own PC decided it, and the Host passes it on if it can be.
    public sealed partial class WorldHost
    {
        // So late may a landing be said, in seconds.
        private const double LandingLate = 1;

        private void LandSoft(Asked asked, JellyCushion cushion)
        {
            Refusal refusal = asked.Bag.CountOf(ItemKind.SoftLanding) == 0 ? Refusal.NotInTheBag
                : asked.IsFarFromThere || !cushion.Carries(asked.There) || !asked.There.Reaches(cushion.On) ? Refusal.TooFar
                : cushion.Since < clock - LandingLate || !cushion.Lies(world, clock) ? Refusal.NothingThere
                : Refusal.None;
            Finish(asked, refusal);
            if (refusal != Refusal.None)
                return;
            // No clock is so far ahead that it would lie there for longer.
            var lies = new JellyCushion(cushion.X, cushion.Feet, cushion.On, Math.Min(cushion.Since, clock));
            TellOthers(asked.Guest, Messages.Write(MessageKind.LandedSoft, writer =>
            {
                writer.Write(asked.Player);
                Messages.Write(writer, lies);
            }));
        }
    }
}
