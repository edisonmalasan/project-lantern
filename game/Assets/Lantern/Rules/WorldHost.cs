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
        private readonly ObjectHost things;
        private readonly Dictionary<int, Guest> guests = new Dictionary<int, Guest>();
        private ushort stays;

        public WorldHost(World world, WorldObjects objects, LooseItems loose, Visits visits)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.visits = visits ?? throw new ArgumentNullException(nameof(visits));
            blocks = new BlockHost(world, objects, loose);
            things = new ObjectHost(objects, loose);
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
            things.Forget(player);
            if (guest.Who != null)
                visits.Leave(guest.Who.Id);
        }

        // Not written yet: the tests come first.
        public WorldGuest JoinHere(int player, SavedCharacter character) => null;
        public event Action<int> CameIn { add { } remove { } }
        public event Action<int, int, float, float> Thrown { add { } remove { } }
        public void CharacterChanged(int player) { }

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
            else
                Decide(player, guest, kind, reader);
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

        // One rising number for all that a player asks, so each thing is done once, and in the order they did it.
        private void Decide(int player, Guest guest, MessageKind kind, BinaryReader reader)
        {
            // The whole message is read before anything is done, also before its number counts.
            (ushort stay, int number, float x, float y, Action<Asked> does) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), r.ReadInt32(), r.ReadSingle(), r.ReadSingle(), ReadWish(kind, r)));
            if (!(guest.Seen is Body seen) || stay != guest.Stay || number <= guest.LastRequest)
                return;
            guest.LastRequest = number;
            does(new Asked(player, guest, number, seen, x, y));
        }

        /// <summary>Who asks, under which number, and from where.</summary>
        private readonly struct Asked
        {
            public readonly int Player, Number;
            public readonly Guest Guest;
            /// <summary>Where the Host sees them, and where they were on their own PC.</summary>
            public readonly Body Seen, There;

            public Bag Bag => Guest.Who.Bag;
            public bool IsFarFromThere => !Seen.IsWithin(BlockHost.Behind, There.X, There.Y);

            public Asked(int player, Guest guest, int number, Body seen, float x, float y)
            {
                Player = player;
                Guest = guest;
                Number = number;
                Seen = seen;
                There = new Body(x, y, seen.Width, seen.Height);
            }
        }

        // What the rest of the message asks for. A new kind of request needs a line here and what it does.
        private Action<Asked> ReadWish(MessageKind kind, BinaryReader r)
        {
            switch (kind)
            {
                case MessageKind.Dig:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Block saw = Messages.ReadBlock(r);
                    return asked => Dig(asked, spot, saw);
                }
                case MessageKind.Place:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var shape = (BlockShape)Messages.ReadUpTo(r, (int)Block.NewestShape);
                    int place = r.ReadByte();
                    Thing thing = Messages.ReadThing(r);
                    return asked => Place(asked, spot, shape, place, thing);
                }
                case MessageKind.PutObject:
                {
                    Spot spot = Messages.ReadSpot(r);
                    int place = r.ReadByte();
                    Thing thing = Messages.ReadThing(r);
                    return asked => UseObject(asked, ObjectRequest.Place(asked.Number, spot, asked.There.X, asked.There.Y, place, thing));
                }
                case MessageKind.TakeObject:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var saw = (ObjectKind)r.ReadByte();
                    return asked => UseObject(asked, ObjectRequest.Take(asked.Number, spot, asked.There.X, asked.There.Y, saw));
                }
                case MessageKind.UseDoor:
                {
                    Spot spot = Messages.ReadSpot(r);
                    bool open = PackedRecord.ReadYesOrNo(r);
                    return asked => UseObject(asked, ObjectRequest.UseDoor(asked.Number, spot, asked.There.X, asked.There.Y, open));
                }
                case MessageKind.MoveInChest:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Place from = Messages.ReadPlace(r), to = Messages.ReadPlace(r);
                    Thing saw = Messages.ReadSeen(r), sawThere = Messages.ReadSeen(r);
                    bool half = PackedRecord.ReadYesOrNo(r);
                    return asked => UseChest(asked, spot, chest => half
                        ? chest.MoveHalf(asked.Bag, from, saw, to, sawThere)
                        : chest.Move(asked.Bag, from, saw, to, sawThere));
                }
                case MessageKind.SendToOtherSide:
                {
                    Spot spot = Messages.ReadSpot(r);
                    Place from = Messages.ReadPlace(r);
                    Thing saw = Messages.ReadThing(r);
                    return asked => UseChest(asked, spot, chest => chest.Send(asked.Bag, from, saw));
                }
                case MessageKind.WholeChest:
                {
                    Spot spot = Messages.ReadSpot(r);
                    var wish = (ChestWish)Messages.ReadUpTo(r, (int)ChestWish.ForCrafting);
                    return asked => UseChest(asked, spot, chest => Do(chest, wish, asked.Bag));
                }
                case MessageKind.MoveInBag:
                {
                    int from = r.ReadByte(), to = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    bool half = PackedRecord.ReadYesOrNo(r);
                    return asked => UseBag(asked, half ? asked.Bag.MoveHalf(from, to, saw) : asked.Bag.Move(from, to, saw));
                }
                case MessageKind.Mark:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    bool favourite = PackedRecord.ReadYesOrNo(r);
                    return asked => UseBag(asked, asked.Bag.Mark(place, saw, favourite));
                }
                case MessageKind.Wear:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    return asked => UseBag(asked, asked.Bag.Wear(place, saw));
                }
                case MessageKind.SortBag:
                    return asked =>
                    {
                        asked.Bag.Sort();
                        UseBag(asked, true);
                    };
                case MessageKind.Make:
                {
                    int recipe = r.ReadUInt16();
                    return asked => Craft(asked, chests => Crafting.Make(recipe, asked.Bag, chests, objects.StationsNear(asked.Seen)));
                }
                case MessageKind.Upgrade:
                {
                    int recipe = r.ReadUInt16(), place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    return asked => Craft(asked, chests => Crafting.Upgrade(recipe, place, saw, asked.Bag, chests, objects.StationsNear(asked.Seen)));
                }
                default:
                    throw new InvalidDataException("There is no such request.");
            }
        }

        // ---- Blocks

        private void Dig(Asked asked, Spot spot, Block saw)
        {
            // The message does not say which pick: the Host knows which one they wear.
            int pick = asked.Bag.PowerOf(Tool.Pick);
            BlockAnswer answer = blocks.Decide(asked.Player, BlockRequest.Dig(asked.Number, spot, asked.There.X, asked.There.Y, pick, saw),
                asked.Seen, OthersThan(asked.Guest));
            Tell(asked.Guest, answer);
            // The first is the Block itself, the others are objects that lost their hold.
            foreach (Chunk chunk in answer.Drops.Skip(1).Select(drop => Chunk.Of(drop.Spot)).Distinct())
                TellObjects(chunk);
        }

        private void Place(Asked asked, Spot spot, BlockShape shape, int place, Thing thing)
        {
            Refusal refusal = MayUse(asked.Bag, place, thing, shape);
            BlockAnswer answer = refusal == Refusal.None
                ? blocks.Decide(asked.Player, BlockRequest.Place(asked.Number, spot, asked.There.X, asked.There.Y, Item.Of(thing.Kind).Block, shape),
                    asked.Seen, OthersThan(asked.Guest))
                : new BlockAnswer(asked.Number, spot, refusal, world[spot]);
            // In the same step, so the Block is never in both and never in neither.
            if (answer.Refusal == Refusal.None)
                asked.Bag.Use(place, thing);
            TellBag(asked.Guest, answer.Refusal);
            Tell(asked.Guest, answer);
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

        // ---- Objects, chests, the bag and crafting: their PC shows nothing of it before the Host has said so

        private void UseObject(Asked asked, ObjectRequest request)
        {
            // Of a door or a wide thing they may have named any Spot. It belongs to the Chunk of its lowest left one.
            Spot spot = objects[request.Spot]?.Spot ?? request.Spot;
            ObjectAnswer answer = things.Decide(asked.Player, request, asked.Seen, OthersThan(asked.Guest), asked.Bag, asked.Guest.Who.Id);
            if (answer.Refusal == Refusal.None)
                TellObjects(Chunk.Of(spot));
            Finish(asked, answer.Refusal);
        }

        private void UseChest(Asked asked, Spot spot, Func<Chest, bool> use)
        {
            WorldObject it = objects[spot];
            Refusal refusal = it?.Chest == null ? Refusal.NothingThere
                : asked.IsFarFromThere || !objects.Reaches(asked.There, it, Body.Reach) ? Refusal.TooFar
                : Refusal.None;
            if (refusal == Refusal.None)
            {
                int before = it.Chest.Version;
                if (!use(it.Chest))
                    refusal = Refusal.Changed;
                if (it.Chest.Version != before)
                    TellObjects(Chunk.Of(it.Spot));
            }
            Finish(asked, refusal);
        }

        private static bool Do(Chest chest, ChestWish wish, Bag bag)
        {
            switch (wish)
            {
                case ChestWish.AddToWhatIsHere: return chest.AddToWhatIsHere(bag) > 0;
                case ChestWish.PutAllIn: return chest.PutAllIn(bag) > 0;
                case ChestWish.TakeAll: return chest.TakeAll(bag) > 0;
                case ChestWish.Sort:
                    chest.Sort();
                    return true;
                case ChestWish.NotForCrafting: return chest.SetNotForCrafting(true);
                case ChestWish.ForCrafting: return chest.SetNotForCrafting(false);
                default: return false;
            }
        }

        private void UseBag(Asked asked, bool done) => Finish(asked, done ? Refusal.None : Refusal.Changed);

        private void Craft(Asked asked, Func<IEnumerable<Chest>, CraftAnswer> craft)
        {
            // Which chests are near says the Host, from where it sees them.
            List<Chest> near = objects.ChestsNear(asked.Seen).ToList();
            int[] before = near.Select(chest => chest.Version).ToArray();
            bool done = craft(near).Yes;
            List<Chest> changed = near.Where((chest, i) => chest.Version != before[i]).ToList();
            if (changed.Count > 0)
                foreach (Chunk chunk in objects.All.Where(it => changed.Contains(it.Chest)).Select(it => Chunk.Of(it.Spot)).Distinct().ToList())
                    TellObjects(chunk);
            Finish(asked, done ? Refusal.None : Refusal.Changed);
        }

        private static void Finish(Asked asked, Refusal refusal)
        {
            TellBag(asked.Guest, refusal);
            asked.Guest.Send(Messages.Write(MessageKind.Done, writer =>
            {
                writer.Write(asked.Number);
                writer.Write((byte)refusal);
            }));
        }

        // ---- What they must know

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

        // refusal is what is said to the request that this comes with.
        private static void TellBag(Guest guest, Refusal refusal = Refusal.None)
        {
            // What they saw in their bag may not have been so.
            if (refusal == Refusal.NotInTheBag || refusal == Refusal.Changed)
                guest.BagTold = 0;
            Bag bag = guest.Who.Bag;
            if (guest.BagTold == bag.Version)
                return;
            guest.BagTold = bag.Version;
            guest.Send(Messages.Write(MessageKind.Bag, writer => writer.Write(bag.Pack())));
        }

        // ---- What everybody must know

        /// <summary>
        /// Something else than a request changed an object of this Chunk, put one there or took one away: a tree that
        /// fell, a pot that broke. Say so at once, each time.
        /// </summary>
        public void ObjectsChanged(Chunk chunk) => TellObjects(chunk);

        private void TellObjects(Chunk chunk)
        {
            byte[] message = null;
            foreach (Guest guest in Everybody())
                if (guest.Chunks.HasSent(chunk))
                    guest.Send(message ??= Messages.Write(MessageKind.Objects, writer =>
                    {
                        Messages.Write(writer, chunk);
                        writer.Write(objects.Pack(chunk));
                    }));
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
