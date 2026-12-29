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
        /// <summary>Where it came to rest last.</summary>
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
    public sealed partial class WorldGuest
    {
        private readonly SavedCharacter character;
        private readonly Action<byte[]> send;
        private bool hasAsked;
        private ushort stay;
        private int lastNumber;
        private BlockGuess guess;
        private readonly Dictionary<int, LooseThing> loose = new Dictionary<int, LooseThing>();

        /// <summary>send takes the bytes to the Host, on one reliable way that keeps the order.</summary>
        public WorldGuest(SavedCharacter character, Action<byte[]> send)
        {
            this.character = character ?? throw new ArgumentNullException(nameof(character));
            this.send = send ?? throw new ArgumentNullException(nameof(send));
            CrumbTalk = new CrumbTalk(this);
        }

        /// <summary>The Host has let this player in. The ground comes after that: see Ground.</summary>
        public bool IsIn => World != null;

        /// <summary>Why the Host did not let them in, or None.</summary>
        public JoinRefusal Refused { get; private set; }

        // Null until they are in.
        public World World { get; private set; }
        public WorldObjects Objects { get; private set; }

        /// <summary>What lies in the ground that is there, by the Host's numbers.</summary>
        public IReadOnlyDictionary<int, LooseThing> Loose => loose;

        /// <summary>
        /// Which ground is there. The player is held still until Ground.Has(their body). Null for the Host's own player,
        /// who has all of it.
        /// </summary>
        public ArrivedChunks Ground { get; private set; }

        /// <summary>
        /// The end of the Host's own player: they are in, and World and Objects are the true ones. So nothing is shown
        /// before it is decided, which is at once.
        /// </summary>
        internal static WorldGuest OfTheHost(int player, SavedCharacter character, World world, WorldObjects objects, ushort stay, Action<byte[]> send) =>
            new WorldGuest(character, send) { hasAsked = true, Player = player, stay = stay, World = world, Objects = objects };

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

        /// <summary>
        /// The Host said no to something that this PC had asked, for this reason: for the line on the screen. What this PC
        /// refuses itself is what the call gives back, and is not said here.
        /// </summary>
        public event Action<Refusal> HostRefused;

        // A held button must not keep asking for a place the Host has refused. A late answer to a
        // previous press still corrects the World, but cannot rule out a Spot for this press.
        private int? beforePress;
        private readonly Dictionary<Spot, Refusal> refusedPlaces = new Dictionary<Spot, Refusal>();

        internal void BeginPlacing() => beforePress = lastNumber;

        internal void EndPlacing()
        {
            beforePress = null;
            refusedPlaces.Clear();
        }

        internal Refusal RefusedAt(Spot spot) =>
            refusedPlaces.TryGetValue(spot, out Refusal why) ? why : Refusal.None;

        // ---- What the player does

        /// <summary>Digs with the pick that is worn. None if it may: then it is dug here at once, and the Host is asked.</summary>
        public Refusal Dig(Spot spot, Body player)
        {
            if (IsStallProtected(spot))
                return Refusal.StallProtected;
            if (!IsIn)
                return Refusal.Protected;
            int pick = character.Bag.PowerOf(Tool.Pick);
            BlockRequest request;
            Refusal refusal;
            if (guess != null)
                refusal = guess.Dig(spot, pick, player, out request);
            else
            {
                refusal = Digging.MayDig(World, spot, pick, player, Objects.IsProtected);
                request = BlockRequest.Dig(refusal == Refusal.None ? NextNumber() : 0, spot, player.X, player.Y, pick, World[spot]);
            }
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
            if (IsStallProtected(spot))
                return Refusal.StallProtected;
            if (!IsIn)
                return Refusal.Protected;
            Thing thing = Seen(bagPlace);
            Refusal refusal = WorldHost.MayUse(character.Bag, bagPlace, thing, shape);
            if (refusal != Refusal.None)
                return refusal;
            if (!IsLeft(thing))
                return Refusal.NotInTheBag;

            BlockKind kind = Item.Of(thing.Kind).Block;
            BlockRequest request = default;
            refusal = guess != null ? guess.Place(spot, kind, shape, player, others, out request)
                : Placing.MayPlace(World, spot, kind, shape, player, others, Objects.IsProtected);
            if (refusal != Refusal.None)
                return refusal;
            Ask(MessageKind.Place, guess != null ? request.Number : NextNumber(), player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)shape);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            }, Used(thing, bagPlace));
            return Refusal.None;
        }

        // Everything from here on touches a bag, a chest or something everybody uses. It changes when the Host has said
        // so, and not before. None means that the Host was asked.

        /// <summary>Puts an object down out of this place of the bag. spot is its lowest left one.</summary>
        public Refusal PutObject(int bagPlace, Spot spot, Body player, IEnumerable<Body> others)
        {
            if (!IsIn)
                return Refusal.Protected;
            Thing thing = Seen(bagPlace);
            if (thing == null || !IsLeft(thing))
                return Refusal.NotInTheBag;
            ObjectType type = ObjectType.Of(thing.Kind);
            Refusal refusal = type == null ? Refusal.CannotBePlaced
                : Ground != null && WorldObject.SpotsOf(spot, type.Width, type.Height).Any(Ground.IsUnknown) ? Refusal.Protected
                : WorldObject.SpotsOf(spot, type.Width, type.Height).Any(IsStallProtected) ? Refusal.StallProtected
                : Objects.MayPlace(type.Kind, spot, player, others);
            if (refusal != Refusal.None)
                return refusal;
            Ask(MessageKind.PutObject, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            }, Used(thing, bagPlace));
            return Refusal.None;
        }

        /// <summary>Takes the object at this Spot away. It falls down as a thing.</summary>
        public Refusal TakeObject(Spot spot, Body player)
        {
            WorldObject it = IsIn ? Objects[spot] : null;
            if (it == null)
                return Refusal.NothingThere;
            if (it.Spots.Any(IsStallProtected))
                return Refusal.StallProtected;
            if (it.Shelf != null && ShelfPending)
                return Refusal.TooFast;
            Ask(MessageKind.TakeObject, player, writer =>
            {
                Messages.Write(writer, spot);
                writer.Write((byte)it.Kind);
                if (it.Shelf != null)
                    writer.Write(it.Shelf.Number);
            }, it.Shelf == null ? null : new Moving { Shelf = true });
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
            }, Moving.Between(spot, from, to));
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
            }, Moving.Between(spot, from));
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
            }, MovedBy(wish, spot));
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
            }, Moving.InBag(from, to));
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

        public Refusal SortBag(Body player)
        {
            if (!IsIn)
                return Refusal.Changed;
            Ask(MessageKind.SortBag, player, writer => { }, new Moving { Changes = place => !place.IsInChest });
            return Refusal.None;
        }

        /// <summary>The crafting page for this player where they stand, from what their PC knows. Make it when the page opens
        /// and after each answer.</summary>
        public CraftPage CraftingPage(Body player) =>
            CraftPage.Of(character, Objects.ChestsNear(player), Objects.StationsNear(player));

        /// <summary>The card of "What is this for?" for this player where they stand. Nothing is asked. Make it when it opens
        /// and when something changed (WhatFor).</summary>
        public WhatFor WhatIsFor(Thing thing, Body player) => WhatFor.Of(thing, character, Objects.PlacedChestsNear(player));

        /// <summary>Makes something. What is missing for it says Crafting.Check, before this is pressed.</summary>
        public Refusal Make(int recipe, Body player)
        {
            if (!IsIn || recipe < 0 || recipe >= Recipe.All.Count)
                return Refusal.Changed;
            Ask(MessageKind.Make, player, writer => writer.Write((ushort)recipe), new Moving { Recipe = recipe });
            return Refusal.None;
        }

        /// <summary>Makes the weapon in this place of the bag stronger.</summary>
        public Refusal Upgrade(int recipe, int bagPlace, Body player)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || recipe < 0 || recipe >= Recipe.All.Count || thing == null)
                return Refusal.Changed;
            Moving moves = Moving.InBag(bagPlace);
            moves.Recipe = recipe;
            Ask(MessageKind.Upgrade, player, writer =>
            {
                writer.Write((ushort)recipe);
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
            }, moves);
            return Refusal.None;
        }

        /// <summary>
        /// Throws so many from this place of the bag towards a place. Not a favourite. friend: at whom this player points
        /// while their Button Mice are out (Mice.FriendAt, FriendToward). Then a free mouse brings it there, and else it flies.
        /// </summary>
        public Refusal Throw(int bagPlace, int count, float toX, float toY, Body player, int? friend = null)
        {
            Thing thing = Seen(bagPlace);
            if (!IsIn || thing == null || count < 1 || character.Bag.IsFavourite(bagPlace))
                return Refusal.Changed;
            Ask(MessageKind.Throw, player, writer =>
            {
                writer.Write((byte)bagPlace);
                PackedBag.Write(writer, thing);
                writer.Write((ushort)Math.Min(count, character.Bag[bagPlace].Count));
                writer.Write(toX);
                writer.Write(toY);
                writer.Write(friend.HasValue);
                if (friend is int whom)
                    writer.Write(whom);
            }, Moving.InBag(bagPlace));
            return Refusal.None;
        }

        /// <summary>
        /// Picks up what lies loose under this number. Ask whenever the player touches it, as often as you like: while an
        /// answer is on its way, or the bag is full, nothing is sent.
        /// </summary>
        public Refusal PickUp(int id, Body player)
        {
            if (!loose.TryGetValue(id, out LooseThing it))
                return Refusal.NothingThere;
            if (IsPickingUp(id))
                return Refusal.NotYet;
            if (character.Bag.Copy().Add(it.Stack) == it.Stack)
                return Refusal.NoRoom;
            Ask(MessageKind.PickUp, player, writer => writer.Write(id), new Moving { Loose = id });
            return Refusal.None;
        }

        // What this PC shows in a place of the bag, or null.
        private Thing Seen(int bagPlace) => Bag.CanHold(bagPlace) ? character.Bag[bagPlace].Thing : null;

        private Thing Seen(Spot chest, Place place) => place.IsInChest ? ChestAt(chest)[place.Number].Thing : Seen(place.Number);

        private bool HasChest(Spot spot) => ChestAt(spot) != null;

        // Whether there is one more of it than what is on its way into the World already.
        private bool IsLeft(Thing thing)
        {
            Bag left = Left();
            return thing != null && Enumerable.Range(0, Bag.Places).Any(place => left[place].Thing == thing);
        }

        // One rising number for all that is asked.
        private int NextNumber() => ++lastNumber;

        private void Ask(MessageKind kind, Body player, Action<BinaryWriter> holds, Moving moves = null) =>
            Ask(kind, NextNumber(), player, holds, moves);

        private void Ask(MessageKind kind, int number, Body player, Action<BinaryWriter> holds, Moving moves)
        {
            // First, for the Host's own player has the answer before Send is over.
            if (moves != null)
                moving.Add(number, moves);
            Send(kind, number, player, holds);
        }

        private static Moving Used(Thing thing, int bagPlace)
        {
            Moving moves = Moving.InBag(bagPlace);
            moves.Used = thing;
            moves.From = bagPlace;
            return moves;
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
            else if (kind == MessageKind.Left)
                HearLeft(reader);
            else if (kind == MessageKind.HomeAnswer)
                HearHome(reader);
            else if (kind == MessageKind.FriendHand)
                HearHand(reader);
            else if (kind == MessageKind.WorldCue)
                HearCue(reader);
            else if (kind == MessageKind.PaintAnswer)
                HearPaintAnswer(reader);
            else if (kind == MessageKind.Painted)
                HearPainted(reader);
            else if (kind == MessageKind.Changed)
            {
                (Spot spot, Block truth) = Messages.ReadAll(reader, r => (Messages.ReadSpot(r), Messages.ReadBlock(r)));
                guess.Hear(spot, truth);
            }
            else if (kind == MessageKind.BlockAnswer)
            {
                BlockAnswer answer = Messages.ReadAll(reader, ReadAnswer);
                if (answer.Number > beforePress && answer.Refusal != Refusal.None && moving.ContainsKey(answer.Number))
                    refusedPlaces[answer.Spot] = answer.Refusal;
                moving.Remove(answer.Number);
                guess?.Hear(answer);
                Said(answer.Refusal);
            }
            else if (kind == MessageKind.Bag)
            {
                character.Bag.Unpack(Messages.ReadRest(reader));
                character.LearnBag();
            }
            else if (kind == MessageKind.Counter)
                Counter = Messages.ReadAll(reader, ShopNow.Read);
            else if (kind == MessageKind.Objects)
                TakeObjects(reader);
            else if (kind == MessageKind.Done)
            {
                (int number, byte refusal) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadUpTo(r, (int)Refusal.TooFewTickets)));
                // Nobody pressed anything to pick a thing up: that it was gone, or had no room after all, is no news.
                bool wasPickUp = moving.TryGetValue(number, out Moving asked) && asked.Loose != null;
                IsGathered(number);
                HearAnswer(number, (Refusal)refusal);
                HearDoorAnswer(number, (Refusal)refusal);
                if (!wasPickUp)
                    Said((Refusal)refusal);
            }
            else if (kind == MessageKind.Loose)
                HearOfLoose(reader);
            else if (kind == MessageKind.VisitSaved)
                character.VisitIsSaved(Messages.ReadAll(reader, Messages.ReadId));
            else if (kind == MessageKind.Character)
                Follow(Messages.ReadRest(reader));
            else if (kind == MessageKind.Personal)
                HearPersonal(reader);
            else if (kind == MessageKind.Trap)
                HearTrap(reader);
            else if (kind == MessageKind.LetterTurned)
                LetterTurned?.Invoke(Messages.ReadAll(reader, LetterTurn.Read));
            else if (kind == MessageKind.LostLetter)
                HearLostLetter(reader);
            else if (kind == MessageKind.Resident)
                HearResident(reader);
            else if (kind == MessageKind.Quests)
                HearQuests(reader);
            else if (!HearOfMobs(kind, reader) && !HearOfCushions(kind, reader) && !HearOfGulps(kind, reader) && !HearOfThreads(kind, reader)
                && !HearOfWeapons(kind, reader) && !HearOfPorchLights(kind, reader) && !HearOfBells(kind, reader) && !HearOfBurning(kind, reader) && !HearOfJars(kind, reader) && !HearOfFinds(kind, reader) && !HearOfMapLetters(kind, reader)
                && !HearOfLife(kind, reader) && !HearOfFalling(kind, reader) && !HearOfBalls(kind, reader) && !HearOfIce(kind, reader) && !HearOfRooms(kind, reader)
                && !HearOfMarks(kind, reader) && !HearOfRollers(kind, reader) && !HearOfLines(kind, reader) && !HearOfConkers(kind, reader) && !HearOfBones(kind, reader) && !HearOfBoots(kind, reader)
                && !HearOfAdvice(kind, reader) && !HearOfNight(kind, reader)
                && !HearOfLooseGround(kind, reader))
                HearOfBosses(kind, reader);
        }

        // After the answer has been taken in, so that the screen that asks now finds things as they are.
        private void Said(Refusal refusal)
        {
            if (refusal != Refusal.None)
                HostRefused?.Invoke(refusal);
        }

        private void ComeIn(BinaryReader reader)
        {
            (ushort number, int player, Guid visit, byte[] facts, byte[] mine) = Messages.ReadAll(reader, r =>
                (r.ReadUInt16(), r.ReadInt32(), Messages.ReadId(r), PackedRecord.ReadPart(r), PackedRecord.ReadPart(r)));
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
            Player = player;
            World = there;
            Objects = new WorldObjects(there);
            Ground = new ArrivedChunks(there, Objects);
            guess = new BlockGuess(there, spot => Ground.IsUnknown(spot) || Objects.IsProtected(spot), NextNumber, Objects);
            guess.Painter = character;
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
                guess.Refresh(chunk);
                GatherAgain(chunk);
            }
            catch (InvalidDataException)
            {
                AskAgainFor(chunk);
            }
        }

        // Unknown ground again. They come back with what is true then.
        private void HearLeft(BinaryReader reader)
        {
            Chunk[] left = Messages.ReadAll(reader, r =>
            {
                var chunks = new Chunk[r.ReadUInt16()];
                for (int i = 0; i < chunks.Length; i++)
                    chunks[i] = Messages.ReadChunk(r);
                return chunks;
            });
            foreach (Chunk chunk in left)
                if (World.Contains(chunk.Corner))
                {
                    ForgetGathering(chunk);
                    Ground.Forget(chunk);
                }
        }

        private void TakeObjects(BinaryReader reader)
        {
            (Chunk chunk, byte[] packed) = Messages.ReadAll(reader, r => (Messages.ReadChunk(r), Messages.ReadRest(r)));
            try
            {
                Ground.ReceiveObjects(chunk, packed);
                GatherAgain(chunk);
            }
            catch (InvalidDataException)
            {
                AskAgainFor(chunk);
            }
        }

        private void HearOfLoose(BinaryReader reader)
        {
            (int id, LooseThing? it) = Messages.ReadAll<(int, LooseThing?)>(reader, r =>
            {
                int number = r.ReadInt32(), count = r.ReadUInt16();
                if (count == 0)
                    return (number, null);
                Spot spot = Messages.ReadSpot(r);
                return (number, new LooseThing(new Stack(Messages.ReadThing(r), count), spot));
            });
            // Into ground that arrived damaged: it comes again with that Chunk.
            if (it is LooseThing lies && (Ground == null || Ground.Has(Chunk.Of(lies.Spot))))
                loose[id] = lies;
            else
                loose.Remove(id);
        }

        private void Follow(byte[] asTheHostHasIt)
        {
            try
            {
                character.Follow(asTheHostHasIt);
            }
            catch (Exception wrong) when (wrong is ArgumentException or SaveRefusedException)
            {
                throw new InvalidDataException("That is not this character.", wrong);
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
            var cameDown = (WallKind)reader.ReadUInt16();
            if (refusal > Refusal.WallThere && refusal != Refusal.StallProtected
                || !BlockType.IsKnown(cameOut) || shape > Block.NewestShape || !WallType.IsKnown(cameDown))
                throw new InvalidDataException("There is no such answer.");
            return new BlockAnswer(number, spot, refusal, truth, cameOut, cameOutShape: shape, cameDown: cameDown);
        }
    }
}
