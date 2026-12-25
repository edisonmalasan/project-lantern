namespace Lantern.Rules
{
    public enum AttackPhase
    {
        Ready,
        /// <summary>It shows that the attack is coming.</summary>
        Warning,
        Danger,
        /// <summary>It does nothing.</summary>
        Rest
    }

    /// <summary>
    /// The times of one attack: warning, danger, rest. The Host's, one for each Mob. Whether the Mob may attack at all is
    /// AttackTurns' matter. The Button Thief has ThiefMind instead.
    /// </summary>
    public sealed class MobAttack
    {
        private readonly double warning, danger, rest;
        // When the danger of this attack ends, and how long the rest after it is.
        private double ends, resting;
        private double since;
        private bool begun, dazzled;

        public MobAttack(double warning, double danger, double rest)
        {
            this.warning = warning;
            this.danger = danger;
            this.rest = rest;
        }

        /// <summary>
        /// With the times of this Mob and of the shape of its attack. What a fan of shots pours flies on by itself; a
        /// rush lasts until Over.
        /// </summary>
        public static MobAttack Of(Mob mob) => new MobAttack(mob.Warning, mob.Attack?.LastsFor ?? 0, mob.Rest);

        public AttackPhase Phase => !begun ? AttackPhase.Ready
            : since < warning ? AttackPhase.Warning
            : since < ends ? AttackPhase.Danger : AttackPhase.Rest;

        /// <summary>Begins the warning, if it is ready.</summary>
        public bool Start()
        {
            if (begun)
                return false;
            begun = true;
            dazzled = false;
            since = 0;
            ends = warning + danger;
            resting = rest;
            return true;
        }

        /// <summary>True when the warning ends in this time: now it strikes.</summary>
        public bool Passes(double seconds)
        {
            if (!begun)
                return false;
            bool strikes = since < warning && since + seconds >= warning;
            since += seconds;
            if (since >= ends + resting)
                begun = false;
            return strikes;
        }

        /// <summary>
        /// The danger is over, as when a rush ends: now the Mob rests so long, which after a wall is longer. Nothing
        /// happens when there is no danger.
        /// </summary>
        public void Over(double rest)
        {
            if (Phase != AttackPhase.Danger)
                return;
            ends = since;
            resting = rest;
            if (rest <= 0)
                begun = false;
        }

        /// <summary>Whatever it was doing, it now rests so long, as when the horns of two rams meet.</summary>
        public void Stun(double seconds)
        {
            begun = true;
            since = ends = warning;
            resting = seconds;
        }

        /// <summary>
        /// Somebody's Light is on it while it strikes or rests: it rests so much longer, once for each attack. Call it
        /// in every step in which it is lit.
        /// </summary>
        public void Dazzle(double longer)
        {
            if (dazzled || Phase != AttackPhase.Danger && Phase != AttackPhase.Rest)
                return;
            dazzled = true;
            resting += longer;
        }

        /// <summary>Ready again, whatever it was doing.</summary>
        public void Stop() => begun = false;
    }
}
