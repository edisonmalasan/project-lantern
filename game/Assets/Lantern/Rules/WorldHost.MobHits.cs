namespace Lantern.Rules
{
    // What everybody near hears of a blow at a Mob, stopped or not, one for each blow. Burning is none: it would flood the
    // line.
    public sealed partial class WorldHost
    {
        // Whether something that the Mob carries stops a blow from there. Then everybody near hears so.
        private bool Stopped(HitTarget target, Body from)
        {
            if (target.On != HitOn.Mob || !IsGuarded(target.Number, from))
                return false;
            TellMobHit(target.Number, from, blocked: true);
            return true;
        }

        // from: null for one from above.
        private void TellMobHit(int mob, Body? from, bool blocked)
        {
            if (!MobsThere.Has(mob))
                return;
            MobSide side = from is Body origin ? SideOf(MobsThere[mob].Room, origin) : MobSide.Above;
            byte[] message = Messages.Write(MessageKind.MobHit, writer =>
            {
                writer.Write(mob);
                writer.Write((byte)side);
                writer.Write(blocked);
            });
            foreach (Guest guest in Everybody())
                if (guest.Mobs.ContainsKey(mob))
                    guest.Send(message);
        }

        // As a gate sees it: over or under it first, else to the left or the right of its middle.
        private static MobSide SideOf(Body mob, Body from) =>
            from.Y - from.Height / 2 >= mob.Y + mob.Height / 2 - Body.Touch ? MobSide.Above
            : from.Y + from.Height / 2 <= mob.Y - mob.Height / 2 + Body.Touch ? MobSide.Below
            : from.X < mob.X ? MobSide.Left : MobSide.Right;
    }
}
