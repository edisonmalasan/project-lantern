using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What is left in each open pot, by colour 1 to 27. A full pot is still in the bag.</summary>
    public sealed class PaintPots
    {
        public const int Full = 30;
        private readonly byte[] left = new byte[Block.LastColour];

        public byte this[int colour]
        {
            get => left[colour - 1];
            set => left[colour - 1] = value < Full ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        internal void Write(BinaryWriter writer) => writer.Write(left);

        internal void Read(BinaryReader reader)
        {
            for (int colour = 1; colour <= left.Length; colour++)
                this[colour] = reader.ReadByte();
        }

        internal void TakeOver(PaintPots other) => other.left.CopyTo(left, 0);

        /// <summary>One Spot. Open a pot only when the last drop of that colour is gone.</summary>
        internal bool Spend(Bag bag, byte colour)
        {
            if (this[colour] > 0)
            {
                this[colour]--;
                return true;
            }
            for (int place = 1; place < Bag.Places; place++)
            {
                Stack pile = bag[place];
                if (pile.Kind == ItemKind.PaintPot && pile.Thing.Colour == colour && !bag.Take(place, pile.Thing, 1).IsNothing)
                {
                    this[colour] = Full - 1;
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>What a player keeps between two evenings: a World or a character. Saves writes and opens it.</summary>
    public abstract class Saved
    {
        public const int LongestName = 32;

        /// <summary>Never changes, and is the name of the file. The player's own words never become a path.</summary>
        public readonly Guid Id;
        public readonly string Name;

        /// <summary>The number of the save this was opened from or last written as. 0 if it never was.</summary>
        internal long Number;

        /// <summary>
        /// The file of a save that began and did not end well. It may be whole on the disk all the same; by this it is
        /// known again as our own, and not taken for the save of another copy of the game.
        /// </summary>
        internal byte[] Unfinished;

        /// <summary>Whether Saves has kept a copy of how it was before this session.</summary>
        internal bool StartKept;

        /// <summary>A Saver is at work on it.</summary>
        internal bool IsBeingSaved;

        private long secondsPlayed;

        private protected Saved(Guid id, string name, long secondsPlayed)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("It needs an id of its own.", nameof(id));
            if (name == null)
                throw new ArgumentNullException(nameof(name));
            if (!IsName(name))
                throw new ArgumentException($"A name is 1 to {LongestName} letters on one line.", nameof(name));
            Id = id;
            Name = name;
            SecondsPlayed = secondsPlayed;
        }

        public long SecondsPlayed
        {
            get => secondsPlayed;
            set => secondsPlayed = value >= 0
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), value, "Nobody played less than nothing.");
        }

        internal static bool IsName(string name) =>
            !string.IsNullOrWhiteSpace(name) && name.Length <= LongestName && CanBeWritten(name);

        // Half a letter (one of the two halves of an emoji) would come back as another one.
        private static bool CanBeWritten(string name)
        {
            for (int i = 0; i < name.Length; i++)
            {
                if (char.IsControl(name[i]))
                    return false;
                if (char.IsSurrogatePair(name, i))
                    i++;
                else if (char.IsSurrogate(name[i]))
                    return false;
            }
            return true;
        }
    }

    /// <summary>A World with its name. Everything the Host's PC keeps of it.</summary>
    public sealed class SavedWorld : Saved
    {
        public readonly World World;
        internal readonly PackedWorld Packed;
        public readonly Visits Visits = new Visits();

        /// <summary>All that stands in it and is no Block.</summary>
        public readonly WorldObjects Objects;

        /// <summary>What the World maker knew as it made it. Null if it did not come from there.</summary>
        public WorldPlan Plan { get; internal set; }

        public SavedWorld(Guid id, string name, World world, long secondsPlayed = 0) : base(id, name, secondsPlayed)
        {
            World = world ?? throw new ArgumentNullException(nameof(world));
            Packed = new PackedWorld(world);
            Objects = new WorldObjects(world);
            Bosses = new WorldBosses(Clock);
            Rooms = new WorldRooms(World, Objects, Clock);
        }

        /// <summary>What each character has found in it.</summary>
        public readonly WorldFinds Finds = new WorldFinds();

        internal readonly PersonalChests Personal = new PersonalChests();

        /// <summary>
        /// All that lies in it for anybody to pick up. It is saved in the same moment as the bags that the World keeps, so
        /// after a crash a thing is on the ground or in a bag, never both and never neither. There is only this one list.
        /// </summary>
        public readonly LooseItems Loose = new LooseItems();

        /// <summary>Where each character wakes: Waking.Place.</summary>
        public readonly LastLamps Lamps = new LastLamps();

        /// <summary>In which bed each character rested last (#101).</summary>
        public readonly OwnBeds Beds = new OwnBeds();

        /// <summary>What hour it is there. The Host lets it pass while the World is open.</summary>
        public readonly WorldClock Clock = new WorldClock();

        /// <summary>What lasts of its bosses. Give it to WorldHost.</summary>
        public readonly WorldBosses Bosses;

        /// <summary>Who lives in which room.</summary>
        public readonly WorldRooms Rooms;

        /// <summary>What has been bought today in its shops.</summary>
        public readonly WorldShop Shop = new WorldShop();
        /// <summary>Its traps. No World maker sets any yet.</summary>
        public readonly WorldTraps Traps = new WorldTraps();
        public readonly WorldQuests Quests = new WorldQuests();

        /// <summary>Which of the places to be found somebody has stood in at least once (#100).</summary>
        public readonly WorldBeen Been = new WorldBeen();

        /// <summary>Schedule, phase and progress of the Night of Lost Things.</summary>
        public readonly WorldNight Night = new WorldNight();

        /// <summary>The chest that a map letter has named to each character.</summary>
        public readonly NamedChests Named = new NamedChests();

        public WorldResidents Residents { get; internal set; } = new WorldResidents();

        /// <summary>A brand new World, with all that the World maker strewed.</summary>
        public SavedWorld(Guid id, string name, MadeWorld made) : this(id, name, made?.World)
        {
            Plan = made.Plan;
            Objects = WorldObjects.Of(made.World, made.Plan);
            Rooms = new WorldRooms(World, Objects, Clock);
            Residents = WorldResidents.From(Plan, World, Objects, Rooms);
        }
    }

    /// <summary>
    /// A character with their bag. It belongs to a player, not to a World: the player's own PC keeps it, whichever
    /// World they are in.
    /// </summary>
    public sealed class SavedCharacter : Saved
    {
        public readonly Bag Bag;

        /// <summary>
        /// What they look like, as they chose it. In a World somebody else may have the same colour: ask WorldGuest.FaceOf for
        /// how they look there. A change counts from the next World on.
        /// </summary>
        public Face Face { get; set; }

        /// <summary>Their spare flames and their bad luck.</summary>
        public readonly CharacterFinds Finds = new CharacterFinds();

        /// <summary>The weapons that bosses gave them, and the cards that lie open.</summary>
        public readonly BossGifts Gifts = new BossGifts();

        /// <summary>Which Mobs and bosses they have taken part in beating (#100).</summary>
        public readonly Met Met = new Met();

        /// <summary>A tap of the Tether flies them to a hook: Reel. Theirs for good.</summary>
        public bool HasReel => Gifts.Given.Contains(ItemKind.Reel);

        /// <summary>What is theirs and not in the bag now.</summary>
        public readonly Owed Owed = new Owed();
        public readonly PaintPots PaintPots = new PaintPots();

        /// <summary>What Thefts knows of the thief that holds something of theirs now, or null. All of it is in Owed too.</summary>
        internal object Stolen;

        private const char KnownMark = 'K';

        private SortedSet<ItemKind> known = new SortedSet<ItemKind>();

        /// <summary>Every kind that has ever been in their bag, or on them. It is never taken back.</summary>
        public IReadOnlyCollection<ItemKind> Known => known;

        internal void Knows(ItemKind kind) => known.Add(kind);

        /// <summary>All that is in the bag and on them now is known from here on.</summary>
        internal void LearnBag()
        {
            for (int place = 0; place < Bag.Places; place++)
                if (!Bag[place].IsNothing)
                    known.Add(Bag[place].Kind);
            foreach (KeyValuePair<WearPlace, Thing> worn in Bag.Gear)
                known.Add(worn.Value.Kind);
        }

        public byte[] PackKnown() => PackedRecord.Write(KnownMark, writer =>
        {
            writer.Write(known.Count);
            foreach (ItemKind kind in known)
                writer.Write((ushort)kind);
        });

        internal void UnpackKnown(byte[] packed) => known = PackedRecord.Read(packed, KnownMark, reader =>
        {
            var read = new SortedSet<ItemKind>();
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
                read.Add(Item.Of((ItemKind)reader.ReadUInt16()).Kind);
            return read;
        });

        private int coins;

        public int Coins
        {
            get => coins;
            set => coins = value >= 0
                ? value
                : throw new ArgumentOutOfRangeException(nameof(value), value, "Nobody has less than nothing.");
        }

        /// <summary>A Guest's character on the Host's PC. It is never written there.</summary>
        public bool IsVisitor { get; private set; }

        public SavedCharacter(Guid id, string name, Bag bag, long secondsPlayed = 0) : base(id, name, secondsPlayed) =>
            Bag = bag ?? throw new ArgumentNullException(nameof(bag));

        /// <summary>
        /// The last visit to any World that is on that World's disk, or empty. It is in the character's file, and tells
        /// a World whether they come straight back: see Visits.
        /// </summary>
        public Guid Visit { get; internal set; }

        /// <summary>The visit that has begun but is not on the World's disk yet, or empty.</summary>
        internal Guid Coming;

        /// <summary>The visit that counts now, saved or not.</summary>
        internal Guid Latest => Coming != Guid.Empty ? Coming : Visit;

        /// <summary>The World they are in, or have left without a save of it since. Else null.</summary>
        internal Visits In;

        /// <summary>
        /// On a Guest's PC, when the Host has let them in: takes over the bag that counts there. From now on it cannot
        /// be saved here until VisitIsSaved.
        /// </summary>
        public void StartVisit(Guid visit, byte[] asTheHostHasIt)
        {
            if (Coming != Guid.Empty)
                throw new InvalidOperationException("One visit at a time.");
            if (visit == Guid.Empty)
                throw new ArgumentException("Every visit needs a new id.", nameof(visit));
            // It refuses a visitor: only the player's own PC begins a visit.
            Follow(asTheHostHasIt);
            Coming = visit;
        }

        /// <summary>
        /// The Host said that this visit is on their disk (Saving.VisitsSaved). News of another visit changes nothing:
        /// it came late.
        /// </summary>
        public void VisitIsSaved(Guid visit)
        {
            if (visit != Coming || visit == Guid.Empty)
                return;
            Visit = Coming;
            Coming = Guid.Empty;
        }

        /// <summary>
        /// On a Guest's PC during a visit: all that counts there, as the Host has it now (Pack on the Host's PC). Send it
        /// whenever something of it changed. It comes in one piece, so that nothing is in two places here or in none.
        /// </summary>
        public void Follow(byte[] asTheHostHasIt)
        {
            if (IsVisitor)
                throw new InvalidOperationException("Only the player's own PC follows the Host.");
            SavedCharacter there = Visitor(asTheHostHasIt);
            if (there.Id != Id)
                throw new ArgumentException("That is another character.", nameof(asTheHostHasIt));
            TakeOver(there);
            Learn(there);
        }

        /// <summary>
        /// The other copy of this character counts: everything that must fit together is as it is there. The bag, what is
        /// owed, the coins, open paint pots, what bosses gave and the bad luck. What they look like is only the player's to say.
        /// </summary>
        internal void TakeOver(SavedCharacter other)
        {
            int opened = Bag.AccessoryPlaces;
            Bag.Unpack(other.Bag.Pack());
            Bag.OpenAccessoryPlaces(opened);
            Owed.Unpack(other.Owed.Pack());
            Coins = other.Coins;
            PaintPots.TakeOver(other.PaintPots);
            Gifts.Unpack(other.Gifts.Pack());
            Finds.BadLuck.Unpack(other.Finds.BadLuck.Pack());
        }

        /// <summary>
        /// For coming into a World and for leaving it: of the cards that lie open the first is given, and nothing is owed
        /// any longer that has room in the bag.
        /// </summary>
        internal void Settle()
        {
            // Whatever a thief held is only owed from now on.
            Stolen = null;
            ItemKind weapon = Gifts.Settle(Has);
            if (weapon != ItemKind.None)
                Owed.Add(new Stack(weapon, 1));
            TakeOwed();
        }

        /// <summary>Whether such a thing is theirs, in the bag, worn or owed. For BossGifts.Offer.</summary>
        public bool Has(ItemKind kind) => Bag.CountOf(kind) > 0 || Bag.IsWearing(kind) || Owed.Things.Any(stack => stack.Kind == kind);

        /// <summary>This is theirs from now on: into the bag, and what has no room there is owed to them.</summary>
        internal bool Receives(Stack stack)
        {
            Stack rest = Bag.Add(stack);
            if (!rest.IsNothing)
                Owed.Add(rest);
            return !rest.IsNothing;
        }

        /// <summary>
        /// Puts into the bag what they are owed, as far as there is room. The Host asks this when somebody has come in and
        /// when their bag has changed. Nothing moves while a thief holds something of theirs. True if something moved.
        /// </summary>
        public bool TakeOwed() => Stolen == null && !Owed.IsNothing && Owed.GiveTo(Bag, ref coins);

        /// <summary>What a player has learned is never taken back, whichever bag counts: the longer time played, the
        /// spare flames of both, what either had held, and whom either has met.</summary>
        internal void Learn(SavedCharacter other)
        {
            SecondsPlayed = Math.Max(SecondsPlayed, other.SecondsPlayed);
            Finds.Join(other.Finds);
            known.UnionWith(other.known);
            Bag.OpenAccessoryPlaces(other.Bag.AccessoryPlaces);
            Met.Join(other.Met);
        }

        /// <summary>The character as bytes, for the Host of the World they are going to.</summary>
        public byte[] Pack() => IsVisitor || Coming == Guid.Empty
            ? PackAsItIs()
            : throw new InvalidOperationException("It is still on a visit. Open its file again before the next one.");

        /// <summary>
        /// Without the number of the save. Nobody needs it away from its own file, and the thread that writes counts it up.
        /// </summary>
        internal byte[] PackAsItIs(bool forDisk = false) => SaveFile.Write(this, SaveFile.BodyOf(this, forDisk), 0, default);

        /// <summary>
        /// A Guest's character, from what their PC sent. Throws SaveRefusedException if the bytes are damaged or from
        /// a newer game.
        /// </summary>
        public static SavedCharacter Visitor(byte[] packed)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            var visitor = (SavedCharacter)new SaveFile(packed, SavedKind.Character, lowestNumber: 0).Open();
            visitor.IsVisitor = true;
            return visitor;
        }
    }
}
