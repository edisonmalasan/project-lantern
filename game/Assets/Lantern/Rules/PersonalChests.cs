using System;
using System.Collections.Generic;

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
