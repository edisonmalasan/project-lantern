using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Whose bag counts when a character enters a World.</summary>
    public enum Entered
    {
        /// <summary>They come for the first time, or have been in another World since. Their own file counts.</summary>
        AsBrought,
        /// <summary>They come straight back. The bag that this World kept counts, for it fits what lies here.</summary>
        AsKept,
        /// <summary>That character is here already. Nothing changed: do not let them in.</summary>
        AlreadyHere,
    }

    /// <summary>
    /// Everybody who ever entered a World, the Host's own character too, each with their bag. It is saved in the World's
    /// file, so bags and World are always of the same moment, whoever crashes.
    /// A character's file says which visit was their last. It says so only once the World with that visit is on the
    /// Host's disk; until then it still says the one before, so the World remembers both.
    /// </summary>
    public sealed class Visits
    {
        private sealed class Stay
        {
            public Guid Visit, Before;
            /// <summary>Who came. Null if that was before the World was opened.</summary>
            public SavedCharacter Who;
            /// <summary>How they were when they left. Null while they are here.</summary>
            public byte[] Left;
        }

        // By the character's id.
        private readonly Dictionary<Guid, Stay> stays = new Dictionary<Guid, Stay>();

        /// <summary>
        /// Lets a character in, and gives them the bag that counts. visit is a new Guid each time, in one's own World
        /// too. For a Guest, send the packed character back afterwards (SavedCharacter.StartVisit), and save at once:
        /// their PC may not save before that.
        /// </summary>
        public Entered Enter(SavedCharacter character, Guid visit)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));
            if (visit == Guid.Empty || stays.Values.Any(other => other.Visit == visit))
                throw new ArgumentException("Every visit needs a new id.", nameof(visit));

            var entered = Entered.AsBrought;
            if (IsHere(character.Id))
                return Entered.AlreadyHere;
            if (character.Coming != Guid.Empty || character.In != null && character.In != this)
                throw new InvalidOperationException("Their last visit is not saved. Wait for that save, or open their file again.");
            if (stays.TryGetValue(character.Id, out Stay last))
            {
                SavedCharacter kept = SavedCharacter.Visitor(last.Left);
                character.Learn(kept);
                if (character.Visit == last.Visit || character.Visit == last.Before)
                {
                    character.TakeOver(kept);
                    entered = Entered.AsKept;
                }
            }
            stays[character.Id] = new Stay { Visit = visit, Before = character.Visit, Who = character };
            character.Coming = visit;
            character.In = this;
            // The saved visit may have replaced the whole bag. Make room before settling debts.
            RemoveBuns(character.Bag);
            character.Settle();
            return entered;
        }

        public bool IsHere(Guid character) => stays.TryGetValue(character, out Stay stay) && stay.Left == null;

        /// <summary>
        /// They left, or their connection broke. Open cards are settled and what they are owed goes into the bag, as far as
        /// it has room: from now on no thief holds anything of theirs. Then the World keeps them as they are. The Host's own character can
        /// still be saved with it, before or after, and again if that fails; until it is, they enter no other World.
        /// </summary>
        public void Leave(Guid character)
        {
            if (!IsHere(character))
                throw new ArgumentException("They are not here.", nameof(character));
            Stay stay = stays[character];
            RemoveBuns(stay.Who.Bag);
            stay.Who.Settle();
            stay.Left = stay.Who.PackAsItIs();
        }

        private static void RemoveBuns(Bag bag)
        {
            for (int place = 1; place < Bag.Places; place++)
                if (Item.IsBun(bag[place].Kind))
                    bag.Put(place, default);
        }

        /// <summary>
        /// Whether this very one, and not another copy of the same character, is here or was nowhere else since.
        /// </summary>
        internal bool Holds(SavedCharacter character) => stays.TryGetValue(character.Id, out Stay stay) && stay.Who == character && stay.Visit == character.Latest;

        internal Guid[] Ids() => stays.Values.Select(stay => stay.Visit).ToArray();

        /// <summary>The visits that are over.</summary>
        internal Guid[] WhoLeft() => stays.Values.Where(stay => stay.Left != null).Select(stay => stay.Visit).ToArray();

        /// <summary>
        /// The World with these visits is on the disk, and those in whoLeft were over in it. Who left while it was
        /// written hears of it too.
        /// </summary>
        internal void WereSaved(Guid[] visits, Guid[] whoLeft)
        {
            foreach (Stay stay in stays.Values.Where(stay => stay.Who != null))
            {
                if (visits.Contains(stay.Visit))
                    stay.Who.VisitIsSaved(stay.Visit);
                if (whoLeft.Contains(stay.Visit) && stay.Who.In == this)
                    stay.Who.In = null;
            }
        }

        /// <summary>As it is now.</summary>
        internal byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((ushort)stays.Count);
            foreach (Stay stay in stays.Values)
            {
                writer.Write(stay.Visit.ToByteArray());
                writer.Write(stay.Before.ToByteArray());
                SaveFile.WritePart(writer, stay.Left ?? stay.Who.PackAsItIs(forDisk: true));
            }
            return bytes.ToArray();
        }

        /// <summary>For a World that is being opened. Throws if anything in it is damaged.</summary>
        internal void Read(BinaryReader reader)
        {
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                var stay = new Stay { Visit = new Guid(reader.ReadBytes(16)), Before = new Guid(reader.ReadBytes(16)), Left = SaveFile.ReadPart(reader) };
                // Even if this visitor never returns, a later save must not copy an old bun.
                SavedCharacter visitor = SavedCharacter.Visitor(stay.Left);
                if (visitor.Has(ItemKind.Bun) || visitor.Has(ItemKind.ColdBun))
                    stay.Left = visitor.PackAsItIs(forDisk: true);
                // Add throws if somebody is in it twice.
                stays.Add(visitor.Id, stay);
            }
        }
    }
}
