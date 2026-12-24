using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of Mobs.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, MobState> mobs = new Dictionary<int, MobState>();

        /// <summary>The Mobs near this player, by the Host's numbers. Where they are comes ten times a second.</summary>
        public IReadOnlyDictionary<int, MobState> Mobs => mobs;

        /// <summary>This Mob is no longer in Mobs: how it was last, and why.</summary>
        public event Action<int, MobState, MobEnd> MobGone;

        /// <summary>
        /// What this player got from that Mob: so many coins, and these things. It is in their bag already, or owed to
        /// them; this is only for showing it.
        /// </summary>
        public event Action<int, int, IReadOnlyList<Stack>> Got;

        // Whether it was about Mobs.
        private bool HearOfMobs(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Mob:
                {
                    (int id, MobState mob) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadMob(r)));
                    mobs[id] = mob;
                    return true;
                }
                case MessageKind.MobsMoved:
                    foreach ((int id, float x, float y, bool facesRight, int health) in Messages.ReadAll(reader, ReadMoved))
                        if (mobs.TryGetValue(id, out MobState before))
                            mobs[id] = before.At(x, y, facesRight).With(health);
                    return true;
                case MessageKind.MobGone:
                {
                    (int id, MobEnd how) = Messages.ReadAll(reader, r => (r.ReadInt32(), (MobEnd)Messages.ReadUpTo(r, (int)MobEnd.OutOfReach)));
                    if (how == 0)
                        throw new InvalidDataException("It is gone, and not why.");
                    if (mobs.Remove(id, out MobState last))
                        MobGone?.Invoke(id, last, how);
                    return true;
                }
                case MessageKind.Got:
                {
                    (int id, int coins, List<Stack> things) = Messages.ReadAll(reader, r =>
                    {
                        int mob = r.ReadInt32(), money = r.ReadInt32();
                        if (money < 0)
                            throw new InvalidDataException("Nobody gets less than nothing.");
                        var got = new List<Stack>();
                        for (int left = r.ReadByte(); left > 0; left--)
                        {
                            int count = r.ReadUInt16();
                            got.Add(new Stack(Messages.ReadThing(r), count));
                        }
                        return (mob, money, got);
                    });
                    Got?.Invoke(id, coins, things);
                    return true;
                }
                default:
                    return false;
            }
        }

        private static List<(int, float, float, bool, int)> ReadMoved(BinaryReader reader)
        {
            var moved = new List<(int, float, float, bool, int)>();
            for (int left = reader.ReadUInt16(); left > 0; left--)
                moved.Add((reader.ReadInt32(), Messages.ReadNumber(reader), Messages.ReadNumber(reader),
                    PackedRecord.ReadYesOrNo(reader), reader.ReadUInt16()));
            return moved;
        }
    }
}
