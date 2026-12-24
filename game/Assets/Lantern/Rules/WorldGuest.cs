using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Something that lies in the World for anybody to pick up.</summary>
    public readonly struct LooseThing
    {
        public readonly Stack Stack;
        public readonly Spot Spot;

        internal LooseThing(Stack stack, Spot spot)
        {
            Stack = stack;
            Spot = spot;
        }
    }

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
        private int lastNumber;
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

        // Not written yet: the tests come first.
        public IReadOnlyDictionary<int, LooseThing> Loose { get; } = new Dictionary<int, LooseThing>();
        public Refusal Throw(int bagPlace, int count, float toX, float toY, Body player) => Refusal.PickTooWeak;
        public Refusal PickUp(int id, Body player) => Refusal.PickTooWeak;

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

        // ---- What the player does

        /// <summary>Digs with the pick that is worn. None if it may: then it is dug here at once, and the Host is asked.</summary>
        public Refusal Dig(Spot spot, Body player)
        {
            if (!IsIn)
                return Refusal.Protected;
            Refusal refusal = guess.Dig(spot, character.Bag.PowerOf(Tool.Pick), player, out BlockRequest request);
            if (refusal == Refusal.None)
                Send(MessageKind.Dig, request.Number, player, writer =>
                {
                    Messages.Write(writer, request.Spot);
                    Messages.Write(writer, request.Seen);
                });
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
            Thing thing = Seen(bagPlace);
            Refusal refusal = WorldHost.MayUse(character.Bag, bagPlace, thing, shape);
            if (refusal != Refusal.None)
                return refusal;
            if (!IsLeft(thing))
                return Refusal.NotInTheBag;

            refusal = guess.Place(spot, Item.Of(thing.Kind).Block, shape, player, others, out BlockRequest request);
            if (refusal != Refusal.None)
                return refusal;
            moving.Add(request.Number, thing);
            Send(MessageKind.Place, request.Number, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)shape);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            });
            return Refusal.None;
        }

        // Everything from here on touches a bag, a chest or something everybody uses. It changes when the Host has said
        // so, and not before. None means that the Host was asked.

        /// <summary>Puts an object down out of this place of the bag. spot is its lowest left one.</summary>
        public Refusal PutObject(int bagPlace, Spot spot, Body player, IEnumerable<Body> others)
        {
            if (!IsIn || Ground.IsUnknown(spot))
                return Refusal.Protected;
            Thing thing = Seen(bagPlace);
            if (thing == null || !IsLeft(thing))
                return Refusal.NotInTheBag;
            ObjectType type = ObjectType.Of(thing.Kind);
            Refusal refusal = type == null ? Refusal.CannotBePlaced : Objects.MayPlace(type.Kind, spot, player, others);
            if (refusal != Refusal.None)
                return refusal;
            int number = Ask(MessageKind.PutObject, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            });
            moving.Add(number, thing);
            return Refusal.None;
        }

        /// <summary>Takes the object at this Spot away. It falls down as a thing.</summary>
        public Refusal TakeObject(Spot spot, Body player)
        {
            WorldObject it = IsIn ? Objects[spot] : null;
            if (it == null)
                return Refusal.NothingThere;
            Ask(MessageKind.TakeObject, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)it.Kind);
            });
            return Refusal.None;
        }

        public Refusal UseDoor(Spot spot, bool open, Body player)
        {
            if (!IsIn || Objects[spot]?.Kind != ObjectKind.Door)
                return Refusal.NothingThere;
            Ask(MessageKind.UseDoor, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write(open);
            });
            return Refusal.None;
        }

        /// <summary>Between the bag and the chest at this Spot, or within the chest: as Chest.Move and MoveHalf.</summary>
        public Refusal MoveInChest(Spot spot, Place from, Place to, bool half, Body player)
        {
            if (!HasChest(spot))
                return Refusal.NothingThere;
            if (!from.CanHold || !to.CanHold || Seen(spot, from) == null)
                return Refusal.Changed;
            Ask(MessageKind.MoveInChest, player, writer =>
            {
                Messages.Write(writer, spot);
                Messages.Write(writer, from);
                Messages.Write(writer, to);
                Messages.WriteSeen(writer, Seen(spot, from));
                Messages.WriteSeen(writer, Seen(spot, to));
                writer.Write(half);
            });
            return Refusal.None;
        }

        /// <summary>From the bag into the chest or back, wherever there is room: as Chest.Send.</summary>
        public Refusal SendToOtherSide(Spot spot, Place from, Body player)
        {
            if (!HasChest(spot))
                return Refusal.NothingThere;
            if (!from.CanHold || Seen(spot, from) == null)
                return Refusal.Changed;
            Ask(MessageKind.SendToOtherSide, player, writer =>
            {
                Messages.Write(writer, spot);
                Messages.Write(writer, from);
                PackedBag.Write(writer, Seen(spot, from));
            });
            return Refusal.None;
        }

        public Refusal UseWholeChest(Spot spot, ChestWish wish, Body player)
        {
            if (!HasChest(spot))
                return Refusal.NothingThere;
            Ask(MessageKind.WholeChest, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)wish);
            });
            return Refusal.None;
        }

        /// <summary>As Bag.Move and MoveHalf.</summary>
        public Refusal MoveInBag(int from, int to, bool half, Body player)
        {
            Thing thing = Seen(from);
            if (!IsIn || thing == null || !Bag.CanHold(to))
                return Refusal.Changed;
            Ask(MessageKind.MoveInBag, player, writer =>
            {
                writer.Write((byte)from);
                writer.Write((byte)to);
                PackedBag.Write(writer, thing);
                writer.Write(half);
            });
            return Refusal.None;
        }

        /// <summary>Makes what lies there a favourite, or no longer.</summary>
        public Refusal Mark(int bagPlace, bool favourite, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || thing == null)
                return Refusal.Changed;
            Ask(MessageKind.Mark, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
                writer.Write(favourite);
            });
            return Refusal.None;
        }

        /// <summary>Puts on the tool that lies there.</summary>
        public Refusal Wear(int bagPlace, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || thing == null)
                return Refusal.Changed;
            Ask(MessageKind.Wear, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            });
            return Refusal.None;
        }

        public Refusal SortBag(Body player)
        {
            if (!IsIn)
                return Refusal.Changed;
            Ask(MessageKind.SortBag, player, writer => { });
            return Refusal.None;
        }

        /// <summary>Makes something. What is missing for it says Crafting.Check, before this is pressed.</summary>
        public Refusal Make(int recipe, Body player)
        {
            if (!IsIn || recipe < 0 || recipe >= Recipe.All.Count)
                return Refusal.Changed;
            Ask(MessageKind.Make, player, writer => writer.Write((ushort)recipe));
            return Refusal.None;
        }

        /// <summary>Makes the weapon in this place of the bag stronger.</summary>
        public Refusal Upgrade(int recipe, int bagPlace, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || recipe < 0 || recipe >= Recipe.All.Count || thing == null)
                return Refusal.Changed;
            Ask(MessageKind.Upgrade, player, writer =>
            {
                writer.Write((ushort)recipe);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            });
            return Refusal.None;
        }

        // What this PC shows in a place of the bag, or null.
        private Thing Seen(int bagPlace) => Bag.CanHold(bagPlace) ? character.Bag[bagPlace].Thing : null;

        private Thing Seen(Spot chest, Place place) => place.IsInChest ? Objects[chest].Chest[place.Number].Thing : Seen(place.Number);

        private bool HasChest(Spot spot) => IsIn && Objects[spot]?.Chest != null;

        // Whether there is one more of it than what is on its way into the World already.
        private bool IsLeft(Thing thing)
        {
            Bag bag = character.Bag;
            int have = Enumerable.Range(0, Bag.Places).Where(place => bag[place].Thing == thing).Sum(place => bag[place].Count);
            return moving.Values.Count(other => other == thing) < have;
        }

        // One rising number for all that is asked.
        private int NextNumber() => ++lastNumber;

        private int Ask(MessageKind kind, Body player, Action<BinaryWriter> holds)
        {
            int number = NextNumber();
            Send(kind, number, player, holds);
            return number;
        }

        private void Send(MessageKind kind, int number, Body player, Action<BinaryWriter> holds) =>
            send(Messages.WriteRequest(kind, stay, number, player.X, player.Y, holds));

        // ---- What the Host says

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
            else if (kind == MessageKind.Objects)
                TakeObjects(reader);
            else if (kind == MessageKind.Done)
                moving.Remove(Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadUpTo(r, (int)Refusal.NotInTheBag))).Item1);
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
            guess = new BlockGuess(there, spot => Ground.IsUnknown(spot) || Objects.IsProtected(spot), NextNumber);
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
                AskAgainFor(chunk);
            }
        }

        private void TakeObjects(BinaryReader reader)
        {
            (Chunk chunk, byte[] packed) = Messages.ReadAll(reader, r => (Messages.ReadChunk(r), Messages.ReadRest(r)));
            try
            {
                Ground.ReceiveObjects(chunk, packed);
            }
            catch (InvalidDataException)
            {
                AskAgainFor(chunk);
            }
        }

        private void AskAgainFor(Chunk chunk) =>
            send(Messages.Write(MessageKind.ChunkAgain, writer => Messages.Write(writer, chunk)));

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
