using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // The big boots of The Other Boot, as the Host says, and this player's own a little earlier: docs/sandbox/ticket-boot.md.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, Boots> boots = new Dictionary<int, Boots>();
        // This player's kicks that the Host has said nothing of yet.
        private readonly List<Blow> bootGuesses = new List<Blow>();

        /// <summary>Whose shadows and boots may be to be drawn: ask BootsOf for each.</summary>
        public IEnumerable<int> Kickers
        {
            get
            {
                foreach (int player in boots.Keys)
                    yield return player;
                if (bootGuesses.Count > 0 && !boots.ContainsKey(Player))
                    yield return Player;
            }
        }

        /// <summary>
        /// The shadow that waits over this player's toe and the boot that falls, at this network time. This player's own kicks
        /// count at once; the Host has the last word.
        /// </summary>
        public Boots BootsOf(int player, double now)
        {
            boots.TryGetValue(player, out Boots all);
            if (player == Player)
                foreach (Blow kick in bootGuesses)
                {
                    (float x, float y) = OtherBoot.Toe(World, Objects, kick, Ground);
                    double at = kick.Time;
                    int use = kick.Use;
                    all = all.Kicked(use, at, count => OtherBoot.Shadow(World, Objects, x, y, use, count, at + OtherBoot.Quiet, Ground));
                }
            return all.At(now);
        }

        private void GuessBoot(Blow blow)
        {
            if (OtherBoot.Casts(blow) && double.IsFinite(blow.Time))
                bootGuesses.Add(blow);
        }

        private bool HearOfBoots(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Boot)
                return false;
            (int player, Boots all) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadBoots(r)));
            if (all.AreNone)
                boots.Remove(player);
            else
                boots[player] = all;
            if (player == Player)
                bootGuesses.RemoveAll(kick => kick.Use <= all.LastUse);
            return true;
        }
    }
}
