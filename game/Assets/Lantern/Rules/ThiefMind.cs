namespace Lantern.Rules
{
    public enum ThiefPhase
    {
        /// <summary>It waits, or walks up to a player it sees.</summary>
        Sneaks,
        /// <summary>It giggles and lifts its arm.</summary>
        Warns,
        /// <summary>It runs with what it took.</summary>
        Flees,
        /// <summary>It took nothing, and runs all the same.</summary>
        RunsOff,
        Rests
    }

    /// <summary>What the Host must see to now.</summary>
    public enum ThiefDoes
    {
        Nothing,
        /// <summary>The warning has ended: grab, if the player is still near, and say what came of it with Grabbed.</summary>
        Grabs,
        /// <summary>It has run long enough: Thefts.GiveUp.</summary>
        GivesUp
    }

    /// <summary>What one Button Thief is about, one for each. The Host's.</summary>
    public sealed class ThiefMind
    {
        /// <summary>So long after the Light has left it, it gets up.</summary>
        public const double GetsUpAfter = 0.5;

        /// <summary>After a grab that took nothing, and after it rests.</summary>
        public const double RunsOffFor = 3, RestsFor = 10;

        private double since, unlit;

        public ThiefPhase Phase { get; private set; }

        /// <summary>Frozen, pretending to be luggage.</summary>
        public bool IsLuggage { get; private set; }

        /// <summary>A player is near enough: begins the warning, if it is sneaking and no luggage.</summary>
        public bool Warn()
        {
            if (Phase != ThiefPhase.Sneaks || IsLuggage)
                return false;
            Turn(ThiefPhase.Warns);
            return true;
        }

        /// <summary>isLit as ButtonThief.IsLit says. While it holds something no Light stops it.</summary>
        public ThiefDoes Passes(double seconds, bool isLit)
        {
            since += seconds;
            if (Phase == ThiefPhase.Flees)
            {
                if (since < ButtonThief.GivesUpAfter)
                    return ThiefDoes.Nothing;
                Turn(ThiefPhase.Rests);
                return ThiefDoes.GivesUp;
            }
            if (isLit)
            {
                IsLuggage = true;
                unlit = 0;
                if (Phase == ThiefPhase.Warns)
                    Turn(ThiefPhase.Sneaks);
            }
            else if (IsLuggage && (unlit += seconds) >= GetsUpAfter)
                IsLuggage = false;

            // As a float, or 0.8 s would fall short of the warning by a hair.
            if (Phase == ThiefPhase.Warns && (float)since >= Mob.Of(MobKind.ButtonThief).Warning)
            {
                Turn(ThiefPhase.RunsOff);
                return ThiefDoes.Grabs;
            }
            if (Phase == ThiefPhase.RunsOff && since >= RunsOffFor)
                Turn(ThiefPhase.Rests);
            else if (Phase == ThiefPhase.Rests && since >= RestsFor)
                Turn(ThiefPhase.Sneaks);
            return ThiefDoes.Nothing;
        }

        /// <summary>After Grabs: whether it got anything.</summary>
        public void Grabbed(bool tookSomething)
        {
            if (tookSomething)
                Turn(ThiefPhase.Flees);
        }

        /// <summary>It had to give back: it is taken away, its owner leaves or the World closes.</summary>
        public void GaveBack() => Turn(ThiefPhase.Rests);

        private void Turn(ThiefPhase phase)
        {
            Phase = phase;
            since = 0;
        }
    }
}
