using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The cushions of jelly that players with Soft Landing land on. The PC of whoever lands decides.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, JellyCushion> cushions = new Dictionary<int, JellyCushion>();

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
