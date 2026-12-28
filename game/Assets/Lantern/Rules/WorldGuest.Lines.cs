using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<(int Player, int Use), Blow> lines = new Dictionary<(int, int), Blow>();

        /// <summary>Live sweeps, with the aim the Host accepted. Draw with LongSting.EndOf.</summary>
        public IReadOnlyDictionary<(int Player, int Use), Blow> Lines => lines;

        /// <summary>
        /// Every mark there is, also on a Mob that this PC does not know. Draw each until its Until by the Host's clock.
        /// </summary>
        public IReadOnlyList<LineMark> LineMarks { get; private set; } = System.Array.Empty<LineMark>();

        private bool HearOfLines(MessageKind kind, BinaryReader reader)
        {
            if (kind == MessageKind.LineMarks)
            {
                LineMarks = Messages.ReadAll(reader, r =>
                {
                    var marks = new LineMark[r.ReadByte()];
                    for (int i = 0; i < marks.Length; i++)
                    {
                        int owner = r.ReadInt32();
                        ItemKind lineKey = (ItemKind)r.ReadUInt16();
                        HitTarget target = Messages.ReadTarget(r);
                        int percent = r.ReadByte();
                        double since = Messages.ReadTime(r);
                        bool passed = PackedRecord.ReadYesOrNo(r);
                        if (lineKey != ItemKind.LongSting || percent != LongSting.Percent)
                            throw new InvalidDataException("No such Line mark.");
                        // The Host names whole bodies, and only a Mob can be jumped to.
                        if (target.On is HitOn.Snare or HitOn.Roller || target.On == HitOn.Mob && target.Part != 0
                            || passed && target.On != HitOn.Mob)
                            throw new InvalidDataException("No Line marks that.");
                        for (int before = 0; before < i; before++)
                            if (marks[before].Owner == owner && marks[before].Line == lineKey)
                                throw new InvalidDataException("A Line has one mark.");
                        marks[i] = new LineMark(owner, lineKey, target, percent, since, passed);
                    }
                    return marks;
                });
                return true;
            }
            if (kind != MessageKind.Line)
                return false;
            var line = Messages.ReadAll(reader, r =>
            {
                int player = r.ReadInt32();
                if (!PackedRecord.ReadYesOrNo(r))
                    return (Player: player, Use: r.ReadInt32(), Start: (Blow?)null);
                Blow blow = Messages.ReadBlow(r, player);
                if (blow.Weapon != ItemKind.LongSting || blow.IsBig || (blow.DirX, blow.DirY) == (0f, 0f))
                    throw new InvalidDataException("No such Line.");
                return (Player: player, Use: blow.Use, Start: (Blow?)blow);
            });
            if (line.Start is Blow start)
                lines[(line.Player, line.Use)] = start;
            else
                lines.Remove((line.Player, line.Use));
            return true;
        }
    }
}
