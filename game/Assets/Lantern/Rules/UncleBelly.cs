using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The Host's, one for each Slurp: who is inside him, and when he is done. For everybody else that is a Snare
    /// (WorldHost.Snare), so a friend's tap pulls them out, and WorldGuest.JumpsOut is their own way.
    /// </summary>
    public sealed class UncleBelly
    {
        private readonly UncleSlurp slurp;
        private readonly double begins;
        private int? inside;
        private bool hadSomebody;
        // When he spits, and until when he is Open.
        private double spitsAt, openUntil;

        /// <summary>begins: that of its BossAttack.</summary>
        public UncleBelly(UncleSlurp slurp, double begins)
        {
            this.slurp = slurp;
            this.begins = begins;
            openUntil = begins + slurp.Length;
        }

        /// <summary>
        /// In every step, with all who are in the fight and the health they have. Who goes in now, at most one in each
        /// Slurp: say WorldHost.Snare, and take Uncle.SlurpDamage from them. If two come at once it is the nearer one.
        /// </summary>
        public int? Swallows(double now, IEnumerable<(BossPlayer Player, int Health)> players)
        {
            if (hadSomebody)
                return null;
            List<BossPlayer> caught = players.Where(one => !one.Player.IsDown && one.Health > Uncle.SlurpDamage)
                .Select(one => one.Player).Where(player => slurp.Catches((float)(now - begins), player.Body)).ToList();
            if (caught.Count == 0)
                return null;
            hadSomebody = true;
            spitsAt = now + Uncle.Inside;
            openUntil = double.PositiveInfinity;
            inside = caught.OrderBy(player => Math.Abs(player.Body.X - slurp.Bubble.X)).First().Id;
            return inside;
        }

        /// <summary>The time is up: say WorldHost.EndSnare. Their own PC lets them fly.</summary>
        public bool Spits(double now) => inside != null && now >= spitsAt;

        /// <summary>
        /// They are out, however that came: at WorldHost.SnareOver, or if WorldHost.Snare said no. by is who freed them, if
        /// somebody did; after a friend's pull he coughs for longer.
        /// </summary>
        public void IsOut(double now, int? by)
        {
            if (inside == null)
                return;
            openUntil = now + (by != null && by != inside ? Uncle.SlurpOpenPulled : Uncle.SlurpOpen);
            inside = null;
        }

        /// <summary>The attack is over, with the time he is Open: for UncleChooser.Over.</summary>
        public bool IsOver(double now) => now >= openUntil;
    }
}
