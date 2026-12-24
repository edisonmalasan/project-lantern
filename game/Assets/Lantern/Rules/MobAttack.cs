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
        private double since;
        private bool begun;

        public MobAttack(double warning, double danger, double rest)
        {
            this.warning = warning;
            this.danger = danger;
            this.rest = rest;
        }

        /// <summary>For the Silt Diver or the Moth Lamp. What the Moth Lamp pours flies on by itself.</summary>
        public static MobAttack Of(Mob mob) =>
            new MobAttack(mob.Warning, mob.Moves == MobMoves.Digs ? Burst.LastsFor : 0, mob.Rest);

        public AttackPhase Phase => !begun ? AttackPhase.Ready
            : since < warning ? AttackPhase.Warning
            : since < warning + danger ? AttackPhase.Danger : AttackPhase.Rest;

        /// <summary>Begins the warning, if it is ready.</summary>
        public bool Start()
        {
            if (begun)
                return false;
            begun = true;
            since = 0;
            return true;
        }

        /// <summary>True when the warning ends in this time: now it strikes.</summary>
        public bool Passes(double seconds)
        {
            if (!begun)
                return false;
            bool strikes = since < warning && since + seconds >= warning;
            since += seconds;
            if (since >= warning + danger + rest)
                begun = false;
            return strikes;
        }

        public void Over(double rest) => throw new System.NotImplementedException();

        /// <summary>Ready again, whatever it was doing.</summary>
        public void Stop() => begun = false;
    }
}
