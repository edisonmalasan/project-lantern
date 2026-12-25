using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a boss gives to each player at every win: docs/sandbox/bosses-and-their-weapons.md, section 6.</summary>
    public sealed class BossPrize
    {
        public readonly Stack Material;

        /// <summary>One of them at each win, to choose from two cards.</summary>
        public readonly IReadOnlyList<ItemKind> Weapons;

        /// <summary>Only at the first win of a character, in whichever World. None if it gives no such thing.</summary>
        public readonly ItemKind First;

        /// <summary>
        /// Whoever has not got it has it from now on, for good and in every World. It is in no bag, so a full one does not
        /// matter. None if it gives no such thing.
        /// </summary>
        public readonly ItemKind Remembered;

        public BossPrize(Stack material, IEnumerable<ItemKind> weapons, ItemKind first = ItemKind.None, ItemKind remembered = ItemKind.None)
        {
            Material = !material.IsNothing ? material : throw new ArgumentException("Every win gives its material.", nameof(material));
            Weapons = weapons.ToArray();
            First = first;
            Remembered = remembered;
        }

        /// <summary>
        /// Into the bag, or owed if there is no room, and the cards lie open. In one step, so that they are saved together.
        /// Only the Host.
        /// </summary>
        internal void GiveTo(SavedCharacter who, Rolls rolls)
        {
            BossGift gift = who.Gifts.Offer(Weapons, who.Has, rolls);
            if (gift.Settled != ItemKind.None)
                who.Receives(new Stack(gift.Settled, 1));
            if (First != ItemKind.None && who.Gifts.GivesOnce(First))
                who.Receives(new Stack(First, 1));
            if (Remembered != ItemKind.None)
                who.Gifts.GivesOnce(Remembered);
            who.Receives(Material.With(Material.Count + gift.Material));
        }
    }
}
