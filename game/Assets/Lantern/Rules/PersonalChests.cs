using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // Independent of an object at the same Spot. Two trips may even finish in the same place.
    internal sealed class PersonalChests
    {
        internal sealed class Entry
        {
            public Guid Owner;
            public Spot At;
            public double Left = 300;
            public Chest Contents = new Chest();
            public int Coins;
        }

        internal readonly Dictionary<Guid, Entry> All = new Dictionary<Guid, Entry>();

        internal void Write(BinaryWriter writer)
        {
            writer.Write(All.Count);
            foreach (var pair in All.OrderBy(p => p.Key))
            {
                Entry entry = pair.Value;
                writer.Write(pair.Key.ToByteArray());
                PackedRecord.Write(writer, entry.Owner, entry.At);
                writer.Write(entry.Left);
                writer.Write(entry.Coins);
                PackedRecord.WritePart(writer, entry.Contents.Pack());
            }
        }

        internal void Read(BinaryReader reader, World world)
        {
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                var key = new Guid(reader.ReadBytes(16));
                var (owner, at) = PackedRecord.ReadPlace(reader);
                double seconds = reader.ReadDouble();
                int coins = PackedRecord.ReadCount(reader);
                if (key == Guid.Empty || owner == Guid.Empty || !world.Contains(at)
                    || !(seconds > 0 && seconds <= 300) || All.ContainsKey(key))
                    throw new InvalidDataException("Invalid personal chest.");
                All.Add(key, new Entry
                {
                    Owner = owner, At = at, Left = seconds, Coins = coins,
                    Contents = PackedChest.Read(PackedRecord.ReadPart(reader))
                });
            }
        }

        public Guid Add(Guid owner, Spot at, Loot loot)
        {
            var entry = new Entry { Owner = owner, At = at, Coins = loot.Coins };
            for (int i = 0; i < loot.Things.Count; i++)
                entry.Contents.Put(i, loot.Things[i]);
            Guid key = Guid.NewGuid();
            All.Add(key, entry);
            return key;
        }
    }

    internal enum PersonalNews : byte { Gone, Here, Open }
}
