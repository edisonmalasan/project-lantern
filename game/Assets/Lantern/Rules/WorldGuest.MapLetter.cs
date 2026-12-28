using System;
using System.IO;

namespace Lantern.Rules
{
    // The letter of the Lost Postman that is a map (#96). It is read with UseUp.
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// The chest that a map letter has named to this player: the arrow at the edge and the mark at the chest, for them
        /// alone. Null if none is. If the Host says NotNeeded to a letter, one is named already (refuse.letter_named), or
        /// this is null and none is left (refuse.letter_none); the letter is still in the bag.
        /// </summary>
        public Spot? NamedChest { get; private set; }

        /// <summary>
        /// A letter was read just now and names this chest: letter.named. Whoever comes back only finds NamedChest as it was.
        /// </summary>
        public event Action<Spot> ChestNamed;

        private bool HearOfMapLetters(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.ChestNamed)
                return false;
            (int news, Spot? chest) = Messages.ReadAll(reader, r =>
            {
                int said = Messages.ReadUpTo(r, 2);
                return (said, said > 0 ? Messages.ReadSpot(r) : (Spot?)null);
            });
            NamedChest = chest;
            if (news == 2)
                ChestNamed?.Invoke(chest.Value);
            return true;
        }
    }
}
