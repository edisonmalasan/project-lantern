using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What burns, and the stuck flames that leap (#82). Whether a Mob burns is in its MobState.
    public sealed partial class WorldGuest
    {
        private BossFire[] bossFires = Array.Empty<BossFire>();

        /// <summary>The bosses, and bodies of theirs, that burn. Ask each with network time whether it still does.</summary>
        public IReadOnlyList<BossFire> BossFires => bossFires;

        /// <summary>
        /// Somebody hit a stuck flame, and it flies at the nearest enemy: draw it, FlameLeap.Speed fast. It is no longer in
        /// Flames. What it does there is in the health, and in who burns.
        /// </summary>
        public event Action<LeapingFlame> FlameLeaps;

        /// <summary>
        /// This use of this player hit the flame on this side of this Block, whoever stuck it there. Let it flicker at once;
        /// if there is somebody to leap at, FlameLeaps says so. Not for the candle's flame that sticks: that is Leave.
        /// </summary>
        public void HitFlame(int use, Spot spot, CellSide side, Body player)
        {
            if (IsIn)
                Ask(MessageKind.HitFlame, player, writer =>
                {
                    writer.Write(use);
                    Messages.Write(writer, spot);
                    writer.Write((byte)side);
                });
        }

        // Whether it was about these.
        private bool HearOfBurning(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.BossFires:
                    bossFires = Messages.ReadAll(reader, r => ReadSome(r, r.ReadByte(), Messages.ReadBossFire));
                    return true;
                case MessageKind.FlameLeaps:
                    FlameLeaps?.Invoke(Messages.ReadAll(reader, Messages.ReadLeap));
                    return true;
                default:
                    return false;
            }
        }
    }
}
