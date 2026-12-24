using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What the Button Thieves hold, and whose it is. Only the Host has this, one for the World. What a thief holds is
    /// owed to its owner all the while (SavedCharacter.Owed): it goes there in the step in which it leaves the bag, and
    /// from there into the bag or the World in one step. So it is saved with them, and a crash loses and doubles nothing.
    /// When the owner leaves or the World closes, Visits gives them everything back, and the thief holds nothing any more.
    /// A thief is any number that tells them apart.
    /// </summary>
    public sealed class Thefts
    {
        private sealed class Theft
        {
            public SavedCharacter Owner;
            public int Coins;
            public readonly List<Stack> Things = new List<Stack>();
        }

        private readonly SortedDictionary<int, Theft> held = new SortedDictionary<int, Theft>();

        /// <summary>The thieves that hold something.</summary>
        public IEnumerable<int> Thieves => held.Keys.Where(Holds);

        public bool Holds(int thief) => TheftOf(thief) != null;

        // Null too if the owner has left since: then they have it back already.
        private Theft TheftOf(int thief) => held.TryGetValue(thief, out Theft theft) && theft.Owner.Stolen == theft ? theft : null;

        /// <summary>The thief that holds something of theirs, or null. There is one at the most.</summary>
        public int? ThiefOf(Guid owner)
        {
            foreach (int thief in Thieves)
                if (OwnerOf(thief) == owner)
                    return thief;
            return null;
        }

        /// <summary>Whose things it holds. Ask only about a thief that holds something.</summary>
        public Guid OwnerOf(int thief) => held[thief].Owner.Id;

        public IReadOnlyList<Stack> ThingsOf(int thief) =>
            TheftOf(thief)?.Things ?? (IReadOnlyList<Stack>)Array.Empty<Stack>();

        public int CoinsOf(int thief) => TheftOf(thief)?.Coins ?? 0;

        /// <summary>
        /// Takes coins or a material, an even chance if both are there to take. Material: one kind, never from a
        /// favourite place, 3 of it, or fewer so that 1 stays in the bag. Coins: 5 times what a Button Thief drops, but
        /// never the last one. False, and nothing changes, if there is nothing to take, if this thief's hands are full
        /// or if another holds something of this owner's.
        /// </summary>
        public bool Grab(int thief, SavedCharacter owner, Rolls rolls)
        {
            if (Holds(thief) || owner.Stolen != null)
                return false;
            Bag bag = owner.Bag;
            var free = new SortedDictionary<ItemKind, int>();
            for (int place = 0; place < Bag.Places; place++)
            {
                Stack stack = bag[place];
                if (stack.IsNothing || bag.IsFavourite(place) || Item.Of(stack.Kind).Group != ItemGroup.Material)
                    continue;
                free.TryGetValue(stack.Kind, out int before);
                free[stack.Kind] = before + stack.Count;
            }
            var materials = new List<(ItemKind Kind, int Many)>();
            foreach (KeyValuePair<ItemKind, int> kind in free)
            {
                int many = Math.Min(ButtonThief.MaterialTaken, Math.Min(kind.Value, bag.CountOf(kind.Key) - 1));
                if (many > 0)
                    materials.Add((kind.Key, many));
            }
            int money = Math.Min(ButtonThief.MobsWorthOfCoins * Mob.Of(MobKind.ButtonThief).Coins, owner.Coins - 1);
            if (materials.Count == 0 && money <= 0)
                return false;

            var theft = new Theft { Owner = owner };
            if (money > 0 && (materials.Count == 0 || rolls.OneOf(new[] { 1, 1 }) == 0))
            {
                owner.Coins -= money;
                theft.Coins = money;
                owner.Owed.AddCoins(money);
            }
            else
            {
                var even = new int[materials.Count];
                Array.Fill(even, 1);
                (ItemKind kind, int left) = materials[rolls.OneOf(even)];
                for (int place = 0; place < Bag.Places && left > 0; place++)
                {
                    if (bag[place].IsNothing || bag[place].Kind != kind || bag.IsFavourite(place))
                        continue;
                    Stack taken = bag.Take(place, bag[place].Thing, left);
                    theft.Things.Add(taken);
                    owner.Owed.Add(taken);
                    left -= taken.Count;
                }
            }
            owner.Stolen = theft;
            held[thief] = theft;
            return true;
        }

        /// <summary>
        /// Everything straight back to its owner: coins to their purse, things into their bag, or to their feet if there is
        /// no room. Gives the ids of what lies there. For a thief that is beaten or taken away. A thief that holds nothing
        /// gives nothing.
        /// </summary>
        public IReadOnlyList<int> GiveBack(int thief, LooseItems loose, Spot ownersFeet) => Return(thief, loose, ownersFeet, fall: false);

        /// <summary>
        /// Its time is up. The coins go straight back. The things fall at its feet, for anybody to pick up, if the owner
        /// is near (MobSpawning.IsNear); if not, they go straight back too. Gives the ids of what lies in the World.
        /// </summary>
        public IReadOnlyList<int> GiveUp(int thief, bool ownerIsNear, LooseItems loose, Spot itsFeet, Spot ownersFeet) =>
            Return(thief, loose, ownerIsNear ? itsFeet : ownersFeet, fall: ownerIsNear);

        private IReadOnlyList<int> Return(int thief, LooseItems loose, Spot feet, bool fall)
        {
            var lying = new List<int>();
            Theft theft = TheftOf(thief);
            held.Remove(thief);
            if (theft == null)
                return lying;
            SavedCharacter owner = theft.Owner;
            owner.Stolen = null;
            owner.Owed.Take(theft.Things, theft.Coins);
            owner.Coins = Owed.Sum(owner.Coins, theft.Coins);
            foreach (Stack stack in theft.Things)
            {
                Stack rest = fall ? stack : owner.Bag.Add(stack);
                if (!rest.IsNothing)
                    lying.Add(loose.Add(rest, feet));
            }
            // What else was owed had to wait for the thief.
            owner.TakeOwed();
            return lying;
        }
    }
}
