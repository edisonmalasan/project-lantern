using System;
using System.Linq;

namespace Lantern.Rules
{
    // Hard Head on the Host: docs/sandbox/ticket-land-weapons.md, section 8 (#91).
    public sealed partial class WorldHost
    {
        private void DashHead(Asked asked, int dash, double start, float x, float y, bool facesLeft)
        {
            Guest guest = asked.Guest;
            if (asked.IsTooFast)
            {
                Finish(asked, Refusal.TooFast);
                return;
            }
            if (dash <= guest.LastDash)
            {
                Finish(asked, Refusal.AlreadyAnswered);
                return;
            }
            guest.LastDash = dash;
            if (!asked.Bag.IsWearing(ItemKind.HardHead))
            {
                Finish(asked, Refusal.NotInTheBag);
                return;
            }
            if (!asked.Seen.IsWithin(WeaponHost.PlaceSlack, x, y))
            {
                Finish(asked, Refusal.TooFar);
                return;
            }
            double time = Math.Max(Math.Max(guest.LastDashAt, clock - WeaponHost.Late), Math.Min(clock + WeaponHost.Ahead, start));
            if (time + 1e-9 < guest.LastDashAt + HardHead.Cooldown)
            {
                Finish(asked, Refusal.TooFast);
                return;
            }
            guest.LastDashAt = time;
            Finish(asked, Refusal.None);

            (_, float left, float bottom, float right, float top) = HardHead.Sweep(world, objects, x, y, facesLeft);
            foreach (int mob in MobsThere.Ids.ToList())
            {
                MobState it = MobsThere[mob];
                // Nobody moves the Lost Postman from his friend, nor out of his bow.
                if (IsAtPeace(mob) || bows.ContainsKey(mob) || IsCaught(mob) || taken.ContainsKey(mob) || jelly.HangingOf(mob) != null || it.IsStuck(clock)
                    || it.Act == MobAct.Spins || it.Act == MobAct.BuildsUp || !jelly.MayPush(mob, clock)
                    || !it.Room.Overlaps(left, bottom, right, top))
                    continue;
                if (!(WallJelly.OrdinaryPush(world, objects, it, !facesLeft, clock, HardHead.PushFar) is MobPush push) || !push.Moves)
                    continue;
                jelly.Pushed(mob, clock);
                MobPushed?.Invoke(mob, push);
            }
        }
    }
}
