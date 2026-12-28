using System;

namespace Lantern.Rules
{
    // The Sparks that run along a thread: ThreadSpark.
    public sealed partial class WeaponHost
    {
        /// <summary>
        /// Where a use that runs along a thread ends, or null: it does not, or what it ran to is gone. where: where the Host has
        /// that end now. Ask as soon as the use is accepted, for a hook counts though it is taken away meanwhile.
        /// </summary>
        internal Body? EndOf(int player, int use, Func<ThreadEnd, Body?> where)
        {
            Made made = Find(player, use);
            if (made == null || made.Refusal != HitRefusal.None || !ThreadSpark.Runs(made.Blow))
                return null;
            // It has struck there. The first it hit may have been the end itself, and gone by now.
            if (made.Struck.Count > 0)
                return made.End;
            Body? now = where(made.Blow.Thread);
            if (ThreadSpark.IsHook(made.Blow.Thread))
                return made.End ??= now;
            return now == null ? null : made.End ?? now;
        }

        /// <summary>The thread to that has ended, here: what still ran along it ends in the air there.</summary>
        internal void ThreadEnded(int player, ThreadEnd end, Body? at)
        {
            if (!(at is Body there) || !attackers.TryGetValue(player, out Attacker attacker))
                return;
            foreach (Made made in attacker.Uses)
                if (made.End == null && made.Blow.Thread.Equals(end) && ThreadSpark.Runs(made.Blow))
                {
                    made.End = there;
                    made.HasLetGo = true;
                }
        }

        // Once it arrives, judge every later report from the fixed point of release, even if they let go.
        internal bool ReleaseSpit(Blow cast)
        {
            Made made = Find(cast.Player, cast.Use);
            if (made == null || made.Refusal != HitRefusal.None || !ThreadSpark.Runs(made.Blow) || made.Stopped)
                return false;
            if (!cast.IsBig && ThreadSpark.IsOnABody(made.Blow.Thread))
                made.SpitOn = made.Blow.Thread;
            made.Blow = cast;
            return true;
        }

        internal ThreadEnd SpitOn(Blow cast) => Find(cast.Player, cast.Use)?.SpitOn ?? default;

        private HitAnswer HitAlong(Made made, WeaponHit hit, int enemy, Body target, Body? end, double now)
        {
            if (made.Blow.Weapon == ItemKind.CamelSpit || made.Stopped || made.Arrived <= now - Keep || hit.Piece != 0)
                return new HitAnswer(HitRefusal.UnknownUse);
            if (made.Refusal != HitRefusal.None)
                return new HitAnswer(made.Refusal);
            Weapon weapon = find(made.Blow.Weapon);
            // A flame has one target, a note all that are near.
            bool isFlame = weapon.Style == HandStyle.Candle;
            if (made.Struck.Contains((0, enemy)) || isFlame && made.Struck.Count > 0)
                return new HitAnswer(HitRefusal.AlreadyHit);
            if (!(end is Body there))
                return new HitAnswer(HitRefusal.NothingThere);

            ThreadEnd thread = made.Blow.Thread;
            // The hit may be told after they let go, though it was before that. So from a friend it is always the longer way.
            float reach = !isFlame ? ThreadSpark.Round : thread.To == ThreadTo.Player ? ThreadSpark.FromFriend : ThreadSpark.FromHook;
            bool canBe = !isFlame || !ThreadSpark.IsOnABody(thread) || made.HasLetGo || ThreadSpark.IsTiedTo(thread, hit.Target);
            double ran = ThreadSpark.Speed * (Math.Max(0, now - made.Blow.Time) + Ahead);
            if (!(canBe && Gap(there, made.Blow.X, made.Blow.Y) <= ran + Beyond && Gap(target, there.X, there.Y) <= reach + Beyond))
                return new HitAnswer(HitRefusal.TooFar);

            int light = NoEnemyIn(made.Struck) ? 1 : 0;
            made.End = there;
            made.Struck.Add((0, enemy));
            return new HitAnswer(HitRefusal.None, Doors.Raised(enemy, weapon.Of(made.Blow).Damage, now), light);
        }
    }
}
