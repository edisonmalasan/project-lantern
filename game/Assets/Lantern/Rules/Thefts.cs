using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What the Button Thieves hold, and whose it is. Only the Host has this. A thing goes from a bag to here, and from
    /// here back to the bag or into the World, in one step: it is never in two places and never in none. A thief is any
    /// number that tells them apart; an owner is the character's id. The coins are the caller's, who keeps them.
    ///
    /// Nothing of this is saved. Before a player leaves and before the World is closed, GiveBack all of it.
    /// </summary>
    public sealed class Thefts
    {
        private sealed class Theft
        {
            public Guid Owner;
            public int Coins;
            public readonly List<Stack> Things = new List<Stack>();
        }

        private readonly SortedDictionary<int, Theft> held = new SortedDictionary<int, Theft>();

        /// <summary>The thieves that hold something.</summary>
        public IEnumerable<int> Thieves => held.Keys;

        public bool Holds(int thief) => held.ContainsKey(thief);

        /// <summary>The thief that holds something of theirs, or null. There is one at the most.</summary>
        public int? ThiefOf(Guid owner)
        {
            foreach (KeyValuePair<int, Theft> theft in held)
                if (theft.Value.Owner == owner)
                    return theft.Key;
            return null;
        }

        /// <summary>Whose things it holds. Ask only about a thief that holds something.</summary>
        public Guid OwnerOf(int thief) => held[thief].Owner;

        public IReadOnlyList<Stack> ThingsOf(int thief) =>
            held.TryGetValue(thief, out Theft theft) ? theft.Things : (IReadOnlyList<Stack>)Array.Empty<Stack>();

        public int CoinsOf(int thief) => held.TryGetValue(thief, out Theft theft) ? theft.Coins : 0;

        /// <summary>
        /// Takes coins or a material, an even chance if both are there to take. Material: one kind, never from a
        /// favourite place, 3 of it, or fewer so that 1 stays in the bag. Coins: 5 times what a Button Thief drops, but
        /// never the last one. False, and nothing changes, if there is nothing to take, if this thief's hands are full
        /// or if another holds something of this owner's.
        /// </summary>
        public bool Grab(int thief, Guid owner, Bag bag, ref int coins, Rolls rolls)
        {
            if (Holds(thief) || ThiefOf(owner) != null)
                return false;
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
            int money = Math.Min(ButtonThief.MobsWorthOfCoins * Mob.Of(MobKind.ButtonThief).Coins, coins - 1);
            if (materials.Count == 0 && money <= 0)
                return false;

            var theft = new Theft { Owner = owner };
            if (money > 0 && (materials.Count == 0 || rolls.OneOf(new[] { 1, 1 }) == 0))
            {
                coins -= money;
                theft.Coins = money;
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
                    left -= taken.Count;
                }
            }
            held.Add(thief, theft);
            return true;
        }

        /// <summary>
        /// Everything straight back to its owner: coins to their purse, things into their bag. What has no room lies in
        /// the World; gives the ids, for the caller to put at the owner's feet. For a thief that is beaten or taken
        /// away, an owner who leaves and a World that is closed. A thief that holds nothing gives nothing.
        /// </summary>
        public IReadOnlyList<int> GiveBack(int thief, Bag bag, ref int coins, LooseItems loose) =>
            Return(thief, bag, ref coins, loose, fall: false);

        /// <summary>
        /// Its time is up. The coins go straight back. The things fall at its feet, for anybody to pick up, if the owner
        /// is near (MobSpawning.IsNear); if not, they go straight back too. Gives the ids of what lies in the World.
        /// </summary>
        public IReadOnlyList<int> GiveUp(int thief, Bag bag, ref int coins, bool ownerIsNear, LooseItems loose) =>
            Return(thief, bag, ref coins, loose, fall: ownerIsNear);

        private IReadOnlyList<int> Return(int thief, Bag bag, ref int coins, LooseItems loose, bool fall)
        {
            var lying = new List<int>();
            if (!held.TryGetValue(thief, out Theft theft))
                return lying;
            held.Remove(thief);
            coins += theft.Coins;
            foreach (Stack stack in theft.Things)
            {
                Stack rest = fall ? stack : bag.Add(stack);
                if (!rest.IsNothing)
                    lying.Add(loose.Add(rest));
            }
            return lying;
        }
    }
}
