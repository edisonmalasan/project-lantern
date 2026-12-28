namespace Lantern.Rules
{
    // The Other Boot on the Host: docs/sandbox/ticket-boot.md.
    public sealed partial class WorldHost
    {
        // A kick has hurt this Mob, which is still in one piece. Lightly to the side, and nothing else: no jelly, no stun.
        private void KickPushes(int mob, Blow kick)
        {
            // Beaten by that very kick.
            if (!MobsThere.Has(mob))
                return;
            MobState it = MobsThere[mob];
            if (IsCaught(mob) || taken.ContainsKey(mob) || jelly.HangingOf(mob) != null || it.IsStuck(clock)
                || it.Act == MobAct.Spins || it.Act == MobAct.BuildsUp || !jelly.MayPush(mob, clock))
                return;
            bool right = it.X == kick.X ? !kick.FacesLeft : it.X > kick.X;
            if (!(WallJelly.OrdinaryPush(world, objects, it, right, clock)?.AtMost(OtherBoot.Pushes) is MobPush push) || !push.Moves)
                return;
            jelly.Pushed(mob, clock);
            MobPushed?.Invoke(mob, push);
        }
    }
}
