using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The cushions of jelly that players with Soft Landing land on. The PC of whoever lands decides.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, JellyCushion> cushions = new Dictionary<int, JellyCushion>();

        private readonly SoftLanding fall = new SoftLanding();
        private double? jumpAt;
        private bool pressedInBoots;

        private void CheckWornMoves()
        {
            DiggingHand?.CheckDiggingRate();
            if (!character.Bag.IsWearing(ItemKind.SecondKnot))
                knot = null;
            if (!character.Bag.IsWearing(ItemKind.BouncingBoots))
                pressedInBoots = false;
        }

        private void ResetWornMoves()
        {
            knot = null;
            fall.IsMoved();
            jumpAt = null;
            pressedInBoots = false;
        }

        /// <summary>
        /// Once per owner movement step, after collision. A new press only. Stands includes a Platform landed on
        /// from above. Supported means water, ledge, forced motion or a thread (including a Knot or a hop just spent).
        /// Returns the jump height to use once, or zero. Movement still applies its speed limit and ceiling check.
        /// </summary>
        public float LandingJump(Body player, double now, bool stands, bool jumpPressed, bool supported = false)
        {
            if (!lives.TryGetValue(Player, out LifeNow life) || life.State != LifeState.Stands)
                return 0;
            supported |= !Held.IsNothing || knot is { } point && now < point.Until;
            bool soft = fall.Lands(player, stands, supported, out float drop);
            if (supported)
            {
                jumpAt = null;
                return 0;
            }
            if (jumpPressed)
            {
                jumpAt = now;
                pressedInBoots = character.Bag.IsWearing(ItemKind.BouncingBoots);
            }
            if (!stands)
                return 0;
            if (soft)
                LandsOnACushion(player, now);
            double? press = jumpAt;
            jumpAt = null;
            if (!press.HasValue || now > press.Value + 0.12)
                return 0;
            CushionsPass(now);
            if (IsOnACushion(player))
            {
                fall.JumpsFromACushion();
                return JellyCushion.JumpsHigh;
            }
            return pressedInBoots && drop >= 5 && character.Bag.IsWearing(ItemKind.BouncingBoots) ? 4f : 3.5f;
        }

        /// <summary>Those that lie there, by their player. Call CushionsPass before you look.</summary>
        public IReadOnlyDictionary<int, JellyCushion> Cushions => cushions;

        /// <summary>
        /// SoftLanding says that this player lands on one, and they wear it: it lies there at once, and the one before is
        /// gone. now is network time.
        /// </summary>
        public void LandsOnACushion(Body player, double now)
        {
            if (!IsIn || !character.Bag.IsWearing(ItemKind.SoftLanding) || !(JellyCushion.Under(World, player, now) is JellyCushion cushion))
                return;
            cushions[Player] = cushion;
            Ask(MessageKind.Cushion, player, writer => Messages.Write(writer, cushion));
        }

        /// <summary>In every step: those go whose time is over, or whose ground is.</summary>
        public void CushionsPass(double now)
        {
            foreach (int player in cushions.Where(one => !one.Value.Lies(World, now)).Select(one => one.Key).ToList())
                cushions.Remove(player);
        }

        /// <summary>Whether this player jumps JellyCushion.JumpsHigh from where they stand. Then tell SoftLanding.</summary>
        public bool IsOnACushion(Body stands) => cushions.Values.Any(cushion => cushion.Carries(stands));

        // Whether it was about these.
        private bool HearOfCushions(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.LandedSoft)
                return false;
            (int player, JellyCushion cushion) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadCushion(r)));
            cushions[player] = cushion;
            return true;
        }
    }
}
