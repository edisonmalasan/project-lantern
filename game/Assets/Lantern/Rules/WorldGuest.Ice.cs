using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of the strips of ice that Frost Gulps leave.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, IceStrip> ice = new Dictionary<int, IceStrip>();

        /// <summary>The strips of ice, for their pictures and for Slippery.IsUnder.</summary>
        public IReadOnlyCollection<IceStrip> Ice => ice.Values;

        /// <summary>Whether the ground or strip under stands is slippery, taking this player's Thumb Skates into account.</summary>
        public bool IsOnIce(Body stands) => IsIn && Slippery.IsUnder(World, Ice, stands, character.Bag);

        /// <summary>The fastest downward fall speed, halved while holding up in free fall with Parasol Hat worn.</summary>
        public float FallLimit(float usual, bool up, bool dashing, bool forced) =>
            ParasolHat.FallLimit(character.Bag, usual, up, dashing, forced);

        // Whether it was about these.
        private bool HearOfIce(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Ice)
                return false;
            (int number, IceStrip? strip) = Messages.ReadAll(reader, r =>
                (r.ReadInt32(), PackedRecord.ReadYesOrNo(r) ? Messages.ReadIce(r) : (IceStrip?)null));
            if (strip is IceStrip there)
                ice[number] = there;
            else
                ice.Remove(number);
            return true;
        }
    }
}
