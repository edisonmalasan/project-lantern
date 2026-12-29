using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // Felling, picking, breaking, searching, and the World maker's chests (#83).
    public sealed partial class WorldGuest
    {
        // What was cut, picked or broken here before the Host has answered, by the number of the request, in that order.
        private readonly SortedDictionary<int, (Chunk Chunk, Spot Spot, ObjectKind Kind)> gathered =
            new SortedDictionary<int, (Chunk, Spot, ObjectKind)>();
        // The objects of those Chunks as the Host said last.
        private readonly Dictionary<Chunk, byte[]> asTheHostSaid = new Dictionary<Chunk, byte[]>();
        private readonly HashSet<Spot> taken = new HashSet<Spot>();
        private readonly Dictionary<Spot, Chest> foundChests = new Dictionary<Spot, Chest>();

        /// <summary>
        /// This player got something out of what was at this Spot, with a friend near by a pot of the friend's too. It is in
        /// their bag already, or owed to them; this is only for showing it. Of a chest it tells the coins alone.
        /// </summary>
        public event Action<Spot, Loot> Found;

        /// <summary>
        /// Cuts, picks, breaks or takes what is at this Spot. None if it may: then what is used up is gone here at once, and
        /// the Host is asked. Of a tree that is all from this Spot upwards; ask when the time of a cut is over
        /// (Gather.SecondsToCut). A swing asks for each pot it meets.
        /// </summary>
        public Refusal Gather(Spot spot, Body player)
        {
            if (!IsIn)
                return Refusal.NothingThere;
            WorldObject it = Objects[spot];
            ObjectKind kind = it?.Kind ?? ObjectKind.None;
            Refusal refusal = Rules.Gather.May(World, Objects, spot, kind, player, character.Bag.PowerOf(Tool.Axe));
            if (refusal != Refusal.None)
                return refusal;
            Moving moves = null;
            if (it.Type.IsForEach)
            {
                if (HasTaken(spot))
                    return Refusal.TakenAlready;
                if (kind == ObjectKind.SpareFlame && character.Finds.Flames >= Finds.MostFlames)
                    return Refusal.HasEnough;
                moves = new Moving { Find = spot };
            }
            int number = NextNumber();
            // The Host's own player has the true objects.
            if (moves == null && Ground != null)
            {
                Chunk chunk = Chunk.Of(it.Spot);
                if (!asTheHostSaid.ContainsKey(chunk))
                    asTheHostSaid.Add(chunk, Objects.Pack(chunk));
                gathered.Add(number, (chunk, spot, kind));
                Objects.UseUp(spot, kind);
            }
            Ask(MessageKind.Gather, number, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)kind);
            }, moves);
            return Refusal.None;
        }

        /// <summary>
        /// Whether this player took theirs here, or is just taking it: it is for the others now, and is shown so.
        /// </summary>
        public bool HasTaken(Spot spot)
        {
            foreach (Moving one in moving.Values)
                if (one.Find == spot)
                    return true;
            return taken.Contains(spot);
        }

        /// <summary>
        /// Opens a chest that the World maker set. When the Host has answered, ChestAt has what is in it for this player.
        /// </summary>
        public Refusal OpenChest(Spot spot, Body player)
        {
            WorldObject it = IsIn ? Objects[spot] : null;
            if (it?.Chest == null || !it.IsOfTheWorld)
                return Refusal.NothingThere;
            Ask(MessageKind.OpenChest, player, writer => Messages.Write(writer, spot));
            return Refusal.None;
        }

        /// <summary>
        /// What this player sees in the chest there: of one that a player put down what is in it, of one of the World maker's
        /// their own contents. Null if there is none, or if they have not opened it since they came in.
        /// </summary>
        public Chest ChestAt(Spot spot)
        {
            WorldObject it = IsIn ? Objects[spot] : null;
            return it?.Chest == null || !it.IsOfTheWorld ? it?.Chest : foundChests.TryGetValue(spot, out Chest found) ? found : null;
        }

        // The Host has said how the objects of this Chunk are. What it has not answered yet stays as this PC shows it.
        private void GatherAgain(Chunk chunk)
        {
            if (!asTheHostSaid.ContainsKey(chunk))
                return;
            asTheHostSaid[chunk] = Objects.Pack(chunk);
            ShowGathered(chunk);
        }

        // A late answer must never put an old Shelf or any other object back into forgotten ground.
        private void ForgetGathering(Chunk chunk)
        {
            if (!asTheHostSaid.Remove(chunk))
                return;
            foreach (int number in gathered.Where(one => one.Value.Chunk == chunk).Select(one => one.Key).ToArray())
                gathered.Remove(number);
        }

        // The Host has answered this request, and has told before what came of it.
        private void IsGathered(int number)
        {
            if (!gathered.Remove(number, out (Chunk Chunk, Spot, ObjectKind) one))
                return;
            Objects.Unpack(one.Chunk, asTheHostSaid[one.Chunk]);
            if (!ShowGathered(one.Chunk))
                asTheHostSaid.Remove(one.Chunk);
        }

        // Whether there is any.
        private bool ShowGathered(Chunk chunk)
        {
            bool any = false;
            foreach ((Chunk Chunk, Spot Spot, ObjectKind Kind) one in gathered.Values)
                if (one.Chunk == chunk)
                {
                    any = true;
                    Objects.UseUp(one.Spot, one.Kind);
                }
            return any;
        }

        // Whether it was about these.
        private bool HearOfFinds(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Taken:
                    taken.UnionWith(Messages.ReadAll(reader, r =>
                    {
                        var spots = new List<Spot>();
                        for (int left = r.ReadUInt16(); left > 0; left--)
                            spots.Add(Messages.ReadSpot(r));
                        return spots;
                    }));
                    return true;
                case MessageKind.FoundChest:
                {
                    (Spot spot, Chest chest) = Messages.ReadAll(reader, r => (Messages.ReadSpot(r), PackedChest.Read(Messages.ReadRest(r))));
                    // Somebody may have it open.
                    if (foundChests.TryGetValue(spot, out Chest there))
                        there.Become(chest);
                    else
                        foundChests.Add(spot, chest);
                    return true;
                }
                case MessageKind.Found:
                {
                    (Spot spot, Loot loot) = Messages.ReadAll(reader, r =>
                    {
                        Spot from = Messages.ReadSpot(r);
                        int light = r.ReadByte();
                        Loot got = Messages.ReadLoot(r);
                        got.Light = light;
                        return (from, got);
                    });
                    Found?.Invoke(spot, loot);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
