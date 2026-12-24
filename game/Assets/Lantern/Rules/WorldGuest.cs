using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A Guest's end of everything that is said about the World. Make a new one for each time of joining. It shows what
    /// its player digs at once, asks the Host, and puts right what the Host says is otherwise. A message that cannot be
    /// is dropped, and never makes it throw.
    /// Use it from one thread.
    /// </summary>
    public sealed class WorldGuest
    {
        private readonly SavedCharacter character;
        private readonly Action<byte[]> send;
        private bool hasAsked;
        private ushort stay;
        private BlockGuess guess;
        // What was placed here and not answered yet, by the number of the request. It still lies in the bag.
        private readonly Dictionary<int, Thing> moving = new Dictionary<int, Thing>();

        /// <summary>send takes the bytes to the Host, on one reliable way that keeps the order.</summary>
        public WorldGuest(SavedCharacter character, Action<byte[]> send)
        {
            this.character = character ?? throw new ArgumentNullException(nameof(character));
            this.send = send ?? throw new ArgumentNullException(nameof(send));
        }

        /// <summary>The Host has let this player in. The ground comes after that: see Ground.</summary>
        public bool IsIn => World != null;

        /// <summary>Why the Host did not let them in, or None.</summary>
        public JoinRefusal Refused { get; private set; }

        // Null until they are in.
        public World World { get; private set; }
        public WorldObjects Objects { get; private set; }

        /// <summary>Which ground is there. The player is held still until Ground.Has(their body).</summary>
        public ArrivedChunks Ground { get; private set; }

        /// <summary>Asks to be let in. Once only.</summary>
        public void Join()
        {
            if (hasAsked)
                throw new InvalidOperationException("Make a new one to join again.");
            byte[] packed = character.Pack();
            hasAsked = true;
            send(Messages.Write(MessageKind.Hello, writer =>
            {
                writer.Write(Messages.Version);
                writer.Write(packed);
            }));
        }

        /// <summary>Digs with the pick that is worn. None if it may: then it is dug here at once, and the Host is asked.</summary>
        public Refusal Dig(Spot spot, Body player)
        {
            if (!IsIn)
                return Refusal.Protected;
            Refusal refusal = guess.Dig(spot, character.Bag.PowerOf(Tool.Pick), player, out BlockRequest request);
            if (refusal == Refusal.None)
                send(Messages.Write(MessageKind.Dig, writer =>
                {
                    writer.Write(stay);
                    writer.Write(request.Number);
                    Messages.Write(writer, request.Spot);
                    writer.Write(request.FromX);
                    writer.Write(request.FromY);
                    Messages.Write(writer, request.Seen);
                }));
            return refusal;
        }

        /// <summary>
        /// Places a Block out of this place of the bag. None if it may: then it is there at once, and the Host is asked.
        /// It leaves the bag when the Host has said so. others are all other players and Mobs near by.
        /// </summary>
        public Refusal Place(int bagPlace, Spot spot, BlockShape shape, Body player, IEnumerable<Body> others)
        {
            if (!IsIn)
                return Refusal.Protected;
            Bag bag = character.Bag;
            Thing thing = Bag.CanHold(bagPlace) ? bag[bagPlace].Thing : null;
            Refusal refusal = WorldHost.MayUse(bag, bagPlace, thing, shape);
            if (refusal != Refusal.None)
                return refusal;
            int have = Enumerable.Range(0, Bag.Places).Where(place => bag[place].Thing == thing).Sum(place => bag[place].Count);
            if (moving.Values.Count(other => other == thing) >= have)
                return Refusal.NotInTheBag;

            refusal = guess.Place(spot, Item.Of(thing.Kind).Block, shape, player, others, out BlockRequest request);
            if (refusal != Refusal.None)
                return refusal;
            moving.Add(request.Number, thing);
            send(Messages.Write(MessageKind.Place, writer =>
            {
                writer.Write(stay);
                writer.Write(request.Number);
                Messages.Write(writer, request.Spot);
                writer.Write(request.FromX);
                writer.Write(request.FromY);
                writer.Write((byte)request.Shape);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            }));
            return Refusal.None;
        }

        // Not written yet: the tests come first.
        public Refusal PutObject(int bagPlace, Spot spot, Body player, IEnumerable<Body> others) => Refusal.PickTooWeak;
        public Refusal TakeObject(Spot spot, Body player) => Refusal.PickTooWeak;
        public Refusal UseDoor(Spot spot, bool open, Body player) => Refusal.PickTooWeak;
        public Refusal MoveInChest(Spot spot, Place from, Place to, bool half, Body player) => Refusal.PickTooWeak;
        public Refusal SendToOtherSide(Spot spot, Place from, Body player) => Refusal.PickTooWeak;
        public Refusal UseWholeChest(Spot spot, ChestWish wish, Body player) => Refusal.PickTooWeak;
        public Refusal MoveInBag(int from, int to, bool half, Body player) => Refusal.PickTooWeak;
        public Refusal Mark(int bagPlace, bool favourite, Body player) => Refusal.PickTooWeak;
        public Refusal Wear(int bagPlace, Body player) => Refusal.PickTooWeak;
        public Refusal SortBag(Body player) => Refusal.PickTooWeak;
        public Refusal Make(int recipe, Body player) => Refusal.PickTooWeak;
        public Refusal Upgrade(int recipe, int bagPlace, Body player) => Refusal.PickTooWeak;

        /// <summary>What the Host sent.</summary>
        public void Hear(byte[] message)
        {
            if (message == null || message.Length == 0)
                return;
            try
            {
                using BinaryReader reader = Messages.Open(message);
                Hear((MessageKind)message[0], reader);
            }
            catch (InvalidDataException)
            {
                // It changed nothing. The game goes on.
            }
        }

        private void Hear(MessageKind kind, BinaryReader reader)
        {
            if (!IsIn)
            {
                if (hasAsked && Refused == JoinRefusal.None && kind == MessageKind.Welcome)
                    ComeIn(reader);
                else if (hasAsked && kind == MessageKind.Refused)
                    Refused = ReadRefused(reader);
            }
            else if (kind == MessageKind.Chunk)
                TakeChunk(reader);
            else if (kind == MessageKind.Changed)
            {
                (Spot spot, Block truth) = Messages.ReadAll(reader, r => (Messages.ReadSpot(r), Messages.ReadBlock(r)));
                guess.Hear(spot, truth);
            }
            else if (kind == MessageKind.BlockAnswer)
            {
                BlockAnswer answer = Messages.ReadAll(reader, ReadAnswer);
                moving.Remove(answer.Number);
                guess.Hear(answer);
            }
            else if (kind == MessageKind.Bag)
                character.Bag.Unpack(Messages.ReadRest(reader));
        }

        private void ComeIn(BinaryReader reader)
        {
            (ushort number, Guid visit, byte[] facts, byte[] mine) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), Messages.ReadId(r), PackedRecord.ReadPart(r), PackedRecord.ReadPart(r)));
            World there = World.FromFacts(facts);
            try
            {
                character.StartVisit(visit, mine);
            }
            catch (Exception wrong) when (wrong is ArgumentException or SaveRefusedException)
            {
                throw new InvalidDataException("The Host let somebody else in.", wrong);
            }

            stay = number;
            World = there;
            Objects = new WorldObjects(there);
            Ground = new ArrivedChunks(there, Objects);
            guess = new BlockGuess(there, spot => Ground.IsUnknown(spot) || Objects.IsProtected(spot));
        }

        // What another version of the game may say behind this is not looked at. A reason that this one does not know
        // can only come from another version.
        private static JoinRefusal ReadRefused(BinaryReader reader)
        {
            int why = reader.BaseStream.ReadByte();
            if (why <= 0)
                throw new InvalidDataException("They say no, and not why.");
            return why <= (int)JoinRefusal.CharacterUnreadable ? (JoinRefusal)why : JoinRefusal.OtherVersion;
        }

        private void TakeChunk(BinaryReader reader)
        {
            (Chunk chunk, byte[] packed) = Messages.ReadAll(reader, r => (Messages.ReadChunk(r), Messages.ReadRest(r)));
            if (!World.Contains(chunk.Corner))
                return;
            try
            {
                Ground.Receive(chunk, packed);
            }
            catch (InvalidDataException)
            {
                send(Messages.Write(MessageKind.ChunkAgain, writer => Messages.Write(writer, chunk)));
            }
        }

        private static BlockAnswer ReadAnswer(BinaryReader reader)
        {
            int number = reader.ReadInt32();
            Spot spot = Messages.ReadSpot(reader);
            var refusal = (Refusal)reader.ReadByte();
            Block truth = Messages.ReadBlock(reader);
            var cameOut = (BlockKind)reader.ReadUInt16();
            var shape = (BlockShape)reader.ReadByte();
            if (refusal > Refusal.NotInTheBag || cameOut > Block.NewestKind || shape > Block.NewestShape)
                throw new InvalidDataException("There is no such answer.");
            return new BlockAnswer(number, spot, refusal, truth, cameOut, cameOutShape: shape);
        }
    }
}
