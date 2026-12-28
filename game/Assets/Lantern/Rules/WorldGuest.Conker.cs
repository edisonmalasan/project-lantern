using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, Conker> conkers = new Dictionary<int, Conker>();

        /// <summary>By player. On confirmation of an Anchor, free that use with Hand.Wound.</summary>
        public IReadOnlyDictionary<int, Conker> Conkers => conkers;

        /// <summary>Send Use on each Blow, keeping the use number. On Cast send this instead, even for a tap.</summary>
        public void CastConker(Blow blow, Body player)
        {
            if (IsIn)
                Ask(MessageKind.CastConker, player, writer => Messages.Write(writer, blow));
        }

        private bool HearOfConkers(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Conker)
                return false;
            (int player, Conker nut) = Messages.ReadAll(reader, r =>
            {
                int maker = r.ReadInt32();
                if (!PackedRecord.ReadYesOrNo(r))
                    return (maker, (Conker)null);
                Blow blow = Messages.ReadBlow(r, maker);
                bool flying = PackedRecord.ReadYesOrNo(r);
                Spot? anchor = PackedRecord.ReadYesOrNo(r) ? Messages.ReadSpot(r) : (Spot?)null;
                return (maker, new Conker(blow, flying, anchor));
            });
            if (nut == null)
                conkers.Remove(player);
            else
                conkers[player] = nut;
            return true;
        }
    }
}
