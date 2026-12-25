namespace Lantern.Rules
{
    /// <summary>
    /// What one Dandelion Owlet is about, one for each, the Host's: docs/sandbox/meadow-mobs.md. It sleeps until it sees
    /// somebody. While it warns its seeds sit loose: a hit or a gust blows them off, and the swoop with them.
    /// </summary>
    public sealed class OwletMind
    {
        /// <summary>How long it sits on the ground without its seeds, or after it has run into something.</summary>
        public const double SitsFor = 2.5;

        /// <summary>So long after they flew off it has all its seeds again.</summary>
        public const double SeedsBackAfter = 6;

        /// <summary>How far its feet are over the ground while it is out of breath: there one hits it.</summary>
        public const float FluttersOver = 2;

        private double bare;

        /// <summary>Its eyes are shut. Nothing but somebody it sees, or a hit, wakes it.</summary>
        public bool IsAsleep { get; private set; } = true;

        public bool HasSeeds => bare <= 0;

        /// <summary>It sits, and does not flutter: after it has run into something, or without its seeds.</summary>
        public bool IsDown { get; private set; }

        /// <summary>Whether it flies its circle and may begin a warning.</summary>
        public bool Flies(MobAttack attack) => !IsAsleep && HasSeeds && attack.Phase == AttackPhase.Ready;

        /// <summary>Call it in every step. seesSomebody: a player is within Mob.Sight along a free line.</summary>
        public void Passes(double seconds, bool seesSomebody)
        {
            if (seesSomebody)
                IsAsleep = false;
            bare -= seconds;
        }

        /// <summary>Somebody hit it, or a strong gust blew on it. True if that blew its seeds off: it falls to the ground.</summary>
        public bool Struck(MobAttack attack)
        {
            IsAsleep = false;
            if (attack.Phase != AttackPhase.Warning)
                return false;
            attack.Stun(SitsFor);
            bare = SeedsBackAfter;
            IsDown = true;
            return true;
        }

        /// <summary>Its swoop is over, one way or the other.</summary>
        public void Ends(Swoop swoop, MobAttack attack)
        {
            IsDown = swoop.HasBumped;
            attack.Over(swoop.HasBumped ? SitsFor : Mob.Of(MobKind.DandelionOwlet).Rest);
        }

        /// <summary>Where it is while it rests: on the ground, or fluttering low over it. It gets there at Mob.Speed.</summary>
        public Body RestsAt(World world, Body body) => FreeAir.Sunk(world, body, IsDown ? 0 : FluttersOver);

        /// <summary>
        /// What everybody sees of it. Without its seeds it sits, and then hurries off on foot, away from the players
        /// (MobWalking.Away), until it has them again.
        /// </summary>
        public MobAct Act(MobAttack attack) => IsAsleep ? MobAct.Sleeps
            : !HasSeeds ? attack.Phase == AttackPhase.Rest ? MobAct.Bare : MobAct.Flees
            : attack.Phase switch
            {
                AttackPhase.Warning => MobAct.Warns,
                AttackPhase.Danger => MobAct.Strikes,
                AttackPhase.Rest => MobAct.Rests,
                _ => MobAct.Goes
            };
    }
}
