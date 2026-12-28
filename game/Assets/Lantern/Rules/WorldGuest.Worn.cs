using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // What is put on and taken off, and what this PC knows of what everybody wears (#76).
    public sealed partial class WorldGuest
    {
        private static readonly SortedDictionary<WearPlace, Thing> Nothing = new SortedDictionary<WearPlace, Thing>();
        private readonly Dictionary<int, SortedDictionary<WearPlace, Thing>> worn = new Dictionary<int, SortedDictionary<WearPlace, Thing>>();

        /// <summary>
        /// The visible gear of this player, tools too, for drawing them. This PC's own player is there as well. Empty for
        /// somebody who is not here.
        /// </summary>
        public IReadOnlyDictionary<WearPlace, Thing> WornBy(int player) => worn.TryGetValue(player, out SortedDictionary<WearPlace, Thing> theirs) ? theirs : Nothing;

        /// <summary>Draw one mask on the face and one hat above it, even with spare copies.</summary>
        public (bool Grin, bool Hat) CostumesOf(int player)
        {
            var shown = WornBy(player).Values;
            return (shown.Any(piece => piece.Kind == ItemKind.TurnipGrin), shown.Any(piece => piece.Kind == ItemKind.WoodenHead));
        }

        /// <summary>The owner's Gear card. Refresh the same LandShown as the picture every LandShown.Every.</summary>
        public IReadOnlyList<MobKind> StillToMeet(LandShown shown) =>
            lives.TryGetValue(Player, out LifeNow life) && life.State == LifeState.Stands && character.Bag.IsWearing(ItemKind.ShoppingList)
                ? ShoppingList.Of(shown.Now, character.Met) : System.Array.Empty<MobKind>();

        /// <summary>What the same card says instead of names, with the same LandShown.</summary>
        public ShoppingSays ShoppingSays(LandShown shown) =>
            lives.TryGetValue(Player, out LifeNow life) && life.State == LifeState.Stands && character.Bag.IsWearing(ItemKind.ShoppingList)
                ? ShoppingList.Says(shown.Now, character.Met) : Rules.ShoppingSays.Nothing;

        /// <summary>
        /// Puts on what lies in this place of the bag, as Bag.Wear. With no choice, an Accessory needs a free place.
        /// </summary>
        public Refusal Wear(int bagPlace, Body player, WearPlace? wanted = null)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || thing == null)
                return Refusal.Changed;
            if (character.Bag.WhereToWear(thing, wanted) is not WearPlace where)
                return Refusal.NoRoom;
            if (!character.Bag.IsOpen(where))
                return Refusal.Changed;
            if (!where.Fits(thing))
                return Refusal.Changed;
            Ask(MessageKind.Wear, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
                Messages.Write(writer, where);
            }, new Moving { Changes = place => !place.IsInChest && place.Number == bagPlace, Worn = where });
            return Refusal.None;
        }

        /// <summary>Hide or show the picture of one Accessory place. Its effects stay on.</summary>
        public Refusal HideWear(WearPlace where, bool hidden, Body player)
        {
            if (!IsIn || where.Kind != WearKind.Accessory || !character.Bag.IsOpen(where) || IsMoving(where))
                return Refusal.Changed;
            Ask(MessageKind.HideWear, player, writer =>
            {
                Messages.Write(writer, where);
                writer.Write(hidden);
            }, new Moving { Worn = where });
            return Refusal.None;
        }

        /// <summary>Takes off what is worn there, into the bag. The Host says NoRoom if the bag is full.</summary>
        public Refusal TakeOff(WearPlace where, Body player)
        {
            Thing thing = character.Bag.Worn(where);
            if (!IsIn || thing == null)
                return Refusal.Changed;
            Ask(MessageKind.TakeOff, player, writer =>
            {
                Messages.Write(writer, where);
                PackedBag.Write(writer, thing);
            }, new Moving { Worn = where });
            return Refusal.None;
        }

        /// <summary>Whether the Host was asked to change what is worn there, and has not answered yet.</summary>
        public bool IsMoving(WearPlace where) => moving.Values.Any(one => one.Worn == where);

        private void HearOfWorn(BinaryReader reader)
        {
            (int player, WearPlace where, Thing thing) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadWearPlace(r), Messages.ReadSeen(r)));
            if (!where.IsOpen || thing != null && !where.Fits(thing))
                throw new InvalidDataException("That cannot be worn there.");
            if (!worn.TryGetValue(player, out SortedDictionary<WearPlace, Thing> theirs))
                worn.Add(player, theirs = new SortedDictionary<WearPlace, Thing>());
            if (thing == null)
                theirs.Remove(where);
            else
                theirs[where] = thing;
        }
    }
}
