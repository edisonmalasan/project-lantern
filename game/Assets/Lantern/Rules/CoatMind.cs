using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What one Crowcoat is about, one for each, the Host's: docs/sandbox/meadow-mobs.md. It is a coat on its pole, which
    /// is a thing (MobAct.Thing), or a Mob that moves only while nobody lights it. Lit is ButtonThief.IsLit.
    /// </summary>
    public sealed class CoatMind
    {
        // Whether it is one of the two that go for its player.
        private bool goes = true;

        /// <summary>hangs: it is a coat on its pole, not one that walked in.</summary>
        public CoatMind(bool hangs) => Hangs = hangs;

        /// <summary>A coat on its pole, and no Mob.</summary>
        public bool Hangs { get; private set; }

        /// <summary>In somebody's Light: it stands stiffly and pretends (MobAct.Frozen).</summary>
        public bool IsStiff { get; private set; }

        /// <summary>It was about and is a coat again: take it away once it is off every screen.</summary>
        public bool LeavesWhenUnseen { get; private set; }

        /// <summary>
        /// Whether it may walk, turn and begin an attack. A third one stands where it is; a warning or swing that it
        /// has begun it ends first.
        /// </summary>
        public bool MayAct(MobAttack attack) => !Hangs && !IsStiff
            && (goes || attack.Phase == AttackPhase.Warning || attack.Phase == AttackPhase.Danger);

        /// <summary>
        /// Call it in every step, with its attack. isNear: a player is within Mob.Sight. goesFor: as GoesFor says of the
        /// player it is after.
        /// </summary>
        public void Passes(bool isDay, bool isNear, bool isLit, bool goesFor, MobAttack attack)
        {
            goes = goesFor;
            if (isDay)
            {
                LeavesWhenUnseen |= !Hangs;
                Hangs = true;
                attack.Stop();
            }
            else if (Hangs && isNear && !isLit)
                Hangs = LeavesWhenUnseen = false;
            IsStiff = !Hangs && isLit;
            // The arm goes down again.
            if (IsStiff && attack.Phase == AttackPhase.Warning)
                attack.Stop();
        }

        /// <summary>
        /// Whether this one is among those that may go for a player: only the nearest to them do, so many as
        /// Mob.MostNearOne. coats are all Crowcoats that are about, those in the Light too, by their number.
        /// </summary>
        public static bool GoesFor(int id, Body player, IReadOnlyDictionary<int, Body> coats)
        {
            float Away(Body coat) => (coat.X - player.X) * (coat.X - player.X) + (coat.Y - player.Y) * (coat.Y - player.Y);
            float mine = Away(coats[id]);
            int nearer = 0;
            foreach (KeyValuePair<int, Body> other in coats)
                if (other.Key != id && (Away(other.Value) < mine || Away(other.Value) == mine && other.Key < id))
                    nearer++;
            return nearer < Mob.Of(MobKind.Crowcoat).MostNearOne;
        }
    }
}
