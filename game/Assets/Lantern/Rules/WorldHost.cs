using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// The Host's end of everything that is said about the World. It hears what Guests ask, decides it by the rules, and
    /// tells everybody what they must know. The bytes it hands out go to that Guest on one reliable way that keeps the
    /// order. Nothing a Guest sends is believed, and nothing they send makes it throw.
    /// Use it from one thread.
    /// </summary>
    public sealed class WorldHost
    {
        /// <summary>The longest message a Guest may send. A character with a full bag is far shorter.</summary>
        public const int MostBytes = 65_536;

        private sealed class Guest
        {
            public Action<byte[]> Send;
            // Told apart from every other stay, so that what is still on its way from the last one is not taken for this.
            public ushort Stay;
            public bool WasRefused;
            // Null until they were let in.
            public SavedCharacter Who;
            public ChunkSender Chunks;
            // Where the Host sees them. Null until the game has said so.
            public Body? Seen;
            public int LastRequest;
            // The Version of their bag that they were told of.
            public int BagTold;
        }

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Visits visits;
        private readonly BlockHost blocks;
        private readonly Dictionary<int, Guest> guests = new Dictionary<int, Guest>();
        private ushort stays;

        public WorldHost(World world, WorldObjects objects, LooseItems loose, Visits visits)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.visits = visits ?? throw new ArgumentNullException(nameof(visits));
            blocks = new BlockHost(world, objects, loose);
        }

        /// <summary>
        /// Somebody's PC is there. player is a number of the caller's choice, and send takes the bytes to that PC. They
        /// are in the World only after their Hello.
        /// </summary>
        public void Connect(int player, Action<byte[]> send)
        {
            if (send == null)
                throw new ArgumentNullException(nameof(send));
            guests.Add(player, new Guest { Send = send, Stay = ++stays });
        }

        /// <summary>They left, or the connection broke. The World keeps their bag, and forgets all else.</summary>
        public void Disconnect(int player)
        {
            if (!guests.TryGetValue(player, out Guest guest))
                return;
            guests.Remove(player);
            blocks.Forget(player);
            if (guest.Who != null)
                visits.Leave(guest.Who.Id);
        }

        /// <summary>Whether they were let in.</summary>
        public bool IsIn(int player) => guests.TryGetValue(player, out Guest guest) && guest.Who != null;

        /// <summary>Their character as the Host has it, which is the true one. Null if they were not let in.</summary>
        public SavedCharacter WhoIs(int player) => guests.TryGetValue(player, out Guest guest) ? guest.Who : null;

        /// <summary>Every Mob, so that nobody is built in. Looked through anew each time it is needed.</summary>
        public IEnumerable<Body> Mobs { get; set; } = Array.Empty<Body>();

        /// <summary>Where the Host sees this player now. Their own movement says it, not these messages.</summary>
        public void See(int player, Body body)
        {
            if (guests.TryGetValue(player, out Guest guest))
                guest.Seen = body;
        }

        /// <summary>Sends the Chunks whose turn it is, and a bag that has changed. Call it several times a second. now is the Host's clock in seconds.</summary>
        public void Tick(double now)
        {
            foreach (Guest guest in Everybody())
            {
                TellBag(guest);
                if (guest.Seen is Body seen)
                    for (byte[] packed; (packed = guest.Chunks.Next(seen, now, out Chunk chunk)) != null;)
                        guest.Send(Messages.Write(MessageKind.Chunk, writer =>
                        {
                            Messages.Write(writer, chunk);
                            writer.Write(packed);
                        }));
            }
        }

        /// <summary>Something else than a request changed this Spot, such as an evil. Say so at once, each time.</summary>
        public void Changed(Spot spot) => TellChanged(spot, null);

        public void ObjectsChanged(Chunk chunk) { }

        /// <summary>What this player's PC sent. A message that cannot be is dropped.</summary>
        public void Hear(int player, byte[] message)
        {
            if (!guests.TryGetValue(player, out Guest guest) || message == null || message.Length == 0 || message.Length > MostBytes)
                return;
            try
            {
                using BinaryReader reader = Messages.Open(message);
                Hear(player, guest, (MessageKind)message[0], reader);
            }
            catch (InvalidDataException)
            {
                // It changed nothing. The game goes on.
            }
        }

        private void Hear(int player, Guest guest, MessageKind kind, BinaryReader reader)
        {
            if (kind == MessageKind.Hello && guest.Who == null && !guest.WasRefused)
                LetIn(guest, reader);
            else if (guest.Who == null)
                return;
            else if (kind == MessageKind.ChunkAgain)
                guest.Chunks.AskAgain(Messages.ReadAll(reader, Messages.ReadChunk));
            else if (kind == MessageKind.Dig)
                Dig(player, guest, reader);
            else if (kind == MessageKind.Place)
                Place(player, guest, reader);
        }

        // ---- Joining

        private void LetIn(Guest guest, BinaryReader reader)
        {
            // Another version may have written everything behind this number in another way.
            ushort version;
            try
            {
                version = reader.ReadUInt16();
            }
            catch (EndOfStreamException)
            {
                return;
            }
            if (version != Messages.Version)
            {
                Refuse(guest, JoinRefusal.OtherVersion);
                return;
            }

            SavedCharacter character;
            try
            {
                character = SavedCharacter.Visitor(Messages.ReadRest(reader));
            }
            catch (SaveRefusedException)
            {
                Refuse(guest, JoinRefusal.CharacterUnreadable);
                return;
            }
            var visit = Guid.NewGuid();
            if (visits.Enter(character, visit) == Entered.AlreadyHere)
            {
                Refuse(guest, JoinRefusal.AlreadyHere);
                return;
            }

            guest.Who = character;
            guest.Chunks = new ChunkSender(world, objects);
            guest.BagTold = character.Bag.Version;
            guest.Send(Messages.Write(MessageKind.Welcome, writer =>
            {
                writer.Write(guest.Stay);
                writer.Write(visit.ToByteArray());
                PackedRecord.WritePart(writer, world.PackFacts());
                PackedRecord.WritePart(writer, character.Pack());
            }));
        }

        private static void Refuse(Guest guest, JoinRefusal why)
        {
            guest.WasRefused = true;
            guest.Send(Messages.Write(MessageKind.Refused, writer =>
            {
                writer.Write((byte)why);
                writer.Write(Messages.Version);
            }));
        }

        // ---- What they ask for

        private void Dig(int player, Guest guest, BinaryReader reader)
        {
            // The pick is not in it: the Host knows which one they wear.
            int pick = guest.Who.Bag.PowerOf(Tool.Pick);
            (ushort stay, BlockRequest request) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), BlockRequest.Dig(r.ReadInt32(), Messages.ReadSpot(r), r.ReadSingle(), r.ReadSingle(), pick, Messages.ReadBlock(r))));
            if (!(guest.Seen is Body seen) || !IsNew(guest, stay, request.Number))
                return;

            Tell(guest, blocks.Decide(player, request, seen, OthersThan(guest)));
        }

        private void Place(int player, Guest guest, BinaryReader reader)
        {
            (ushort stay, int number, Spot spot, float x, float y, BlockShape shape, int place, Thing thing) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), r.ReadInt32(), Messages.ReadSpot(r), r.ReadSingle(), r.ReadSingle(), (BlockShape)r.ReadByte(), (int)r.ReadByte(), Messages.ReadThing(r)));
            if (!(guest.Seen is Body seen) || !IsNew(guest, stay, number))
                return;

            Bag bag = guest.Who.Bag;
            Refusal refusal = MayUse(bag, place, thing, shape);
            BlockAnswer answer = refusal == Refusal.None
                ? blocks.Decide(player, BlockRequest.Place(number, spot, x, y, Item.Of(thing.Kind).Block, shape), seen, OthersThan(guest))
                : new BlockAnswer(number, spot, refusal, world[spot]);
            // In the same step, so the Block is never in both and never in neither.
            if (answer.Refusal == Refusal.None)
                bag.Use(place, thing);
            // What they saw in their bag was not so.
            if (answer.Refusal == Refusal.NotInTheBag)
                guest.BagTold = 0;
            TellBag(guest);
            Tell(guest, answer);
        }

        /// <summary>Whether this lies in that place of the bag, and is a Block that can have this shape.</summary>
        internal static Refusal MayUse(Bag bag, int place, Thing thing, BlockShape shape)
        {
            if (!Bag.CanHold(place) || thing == null || bag[place].Thing != thing)
                return Refusal.NotInTheBag;
            Item item = Item.Of(thing.Kind);
            return item.Block == BlockKind.None || (item.Shape == BlockShape.Platform) != (shape == BlockShape.Platform)
                ? Refusal.CannotBePlaced
                : Refusal.None;
        }

        private IEnumerable<Body> OthersThan(Guest guest) =>
            Everybody().Where(other => other != guest && other.Seen != null).Select(other => other.Seen.Value).Concat(Mobs);

        private void Tell(Guest guest, BlockAnswer answer)
        {
            guest.Send(Messages.Write(MessageKind.BlockAnswer, writer =>
            {
                writer.Write(answer.Number);
                Messages.Write(writer, answer.Spot);
                writer.Write((byte)answer.Refusal);
                Messages.Write(writer, answer.Truth);
                writer.Write((ushort)answer.CameOut);
                writer.Write((byte)answer.CameOutShape);
            }));
            if (answer.Refusal == Refusal.None)
                TellChanged(answer.Spot, guest);
        }

        // One rising number for all that a player asks, so each thing is done once, and in the order they did it.
        private static bool IsNew(Guest guest, ushort stay, int number)
        {
            if (stay != guest.Stay || number <= guest.LastRequest)
                return false;
            guest.LastRequest = number;
            return true;
        }

        // ---- What everybody must know

        private static void TellBag(Guest guest)
        {
            Bag bag = guest.Who.Bag;
            if (guest.BagTold == bag.Version)
                return;
            guest.BagTold = bag.Version;
            guest.Send(Messages.Write(MessageKind.Bag, writer => writer.Write(bag.Pack())));
        }

        // Whoever does not have the Chunk gets the change inside it.
        private void TellChanged(Spot spot, Guest knows)
        {
            byte[] message = null;
            foreach (Guest guest in Everybody())
                if (guest != knows && guest.Chunks.HasSent(spot))
                    guest.Send(message ??= Messages.Write(MessageKind.Changed, writer =>
                    {
                        Messages.Write(writer, spot);
                        Messages.Write(writer, world[spot]);
                    }));
        }

        // A list of its own, for somebody may be lost while it is sent to them.
        private List<Guest> Everybody() => guests.Values.Where(guest => guest.Who != null).ToList();
    }
}
