using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Other Boot on the Host: docs/sandbox/ticket-boot.md.
    public sealed partial class WorldHost
    {
        private sealed class Kicker
        {
            internal Boots Boots;
            // Where the waiting one hangs.
            internal float ToeX, ToeY;
            // How its player looked at the last kick.
            internal bool FacesLeft;
            internal bool IsNews;
            // Null unless one falls.
            internal Sole Sole;
        }

        private readonly SortedDictionary<int, Kicker> kickers = new SortedDictionary<int, Kicker>();

        /// <summary>This player's shadow and falling boot as they are now.</summary>
        public Boots BootsOf(int player) => kickers.TryGetValue(player, out Kicker one) ? one.Boots : default;

        // Brings all of them up to the Host's clock. Until it leaves, a shadow goes by the Blocks as they are.
        private void StepBoots()
        {
            // A blow of the sole may end another's.
            foreach (KeyValuePair<int, Kicker> there in kickers.ToList())
            {
                Kicker one = there.Value;
                Boots before = one.Boots;
                if (before.Waiting is BootShadow waits)
                    one.Boots = new Boots(before.LastUse,
                        OtherBoot.Shadow(world, objects, one.ToeX, one.ToeY, waits.Use, waits.Count, waits.Leaves), before.Falling);
                if (one.Sole != null)
                    Falls(there.Key, one);
                // Also if its whole fall is over by now.
                Boots released = one.Boots.Released(clock);
                if (one.Boots.Waiting != null && released.Waiting == null)
                {
                    one.Boots = released;
                    BootShadow falls = released.Falling.Value;
                    one.Sole = new Sole(falls, one.ToeY, OtherBoot.Cover(world, objects, falls, one.ToeY, falls.Top), one.FacesLeft);
                    Falls(there.Key, one);
                }
                one.Boots = one.Boots.At(clock);
                if (one.Boots.Falling == null)
                    one.Sole = null;
                one.IsNews |= !one.Boots.Equals(before);
            }
        }

        // This kick was accepted, whether it hits or not. It counts from now, whatever its player's PC says of the time.
        private void CastsShadow(Blow kick)
        {
            if (!OtherBoot.Casts(kick))
                return;
            if (!kickers.TryGetValue(kick.Player, out Kicker one))
                kickers.Add(kick.Player, one = new Kicker());
            (one.ToeX, one.ToeY) = OtherBoot.Toe(world, objects, kick);
            one.FacesLeft = kick.FacesLeft;
            one.Boots = one.Boots.Kicked(kick.Use, clock,
                count => OtherBoot.Shadow(world, objects, one.ToeX, one.ToeY, kick.Use, count, clock + OtherBoot.Quiet));
            one.IsNews = true;
        }

        // They fell. Until they stand again no kick of theirs is accepted.
        private void EndBoots(int player)
        {
            if (!kickers.TryGetValue(player, out Kicker one) || one.Boots.AreNone)
                return;
            one.Boots = new Boots(one.Boots.LastUse, null, null);
            one.IsNews = true;
            one.Sole = null;
        }

        private void TellBoots()
        {
            foreach (KeyValuePair<int, Kicker> one in kickers.Where(one => one.Value.IsNews).ToList())
            {
                one.Value.IsNews = false;
                TellEverybody(AboutBoots(one.Key));
                if (one.Value.Boots.AreNone)
                    kickers.Remove(one.Key);
            }
        }

        private void TellAllBoots(Guest guest)
        {
            foreach (int player in kickers.Where(one => !one.Value.Boots.AreNone).Select(one => one.Key).ToList())
                guest.Send(AboutBoots(player));
        }

        private byte[] AboutBoots(int player) => Messages.Write(MessageKind.Boot, writer =>
        {
            writer.Write(player);
            Messages.Write(writer, kickers[player].Boots);
        });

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
