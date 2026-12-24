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
            /// <summary>While they are here. Null after they left.</summary>
            public SavedCharacter Here;
            /// <summary>How they were when they left.</summary>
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
            if (visit == Guid.Empty || stays.Values.Any(other => other.Visit == visit || other.Before == visit))
                throw new ArgumentException("Every visit needs a new id.", nameof(visit));

            var entered = Entered.AsBrought;
            if (stays.TryGetValue(character.Id, out Stay last))
            {
                if (last.Here != null)
                    return Entered.AlreadyHere;
                SavedCharacter kept = SavedCharacter.Visitor(last.Left);
                character.Learn(kept);
                if (character.Visit == last.Visit || character.Visit == last.Before)
                {
                    character.Bag.Unpack(kept.Bag.Pack());
                    entered = Entered.AsKept;
                }
            }
            stays[character.Id] = new Stay { Visit = visit, Before = character.Visit, Here = character };
            character.Coming = visit;
            return entered;
        }

        public bool IsHere(Guid character) => stays.TryGetValue(character, out Stay stay) && stay.Here != null;

        /// <summary>They left, or their connection broke. The World keeps them as they are now.</summary>
        public void Leave(Guid character)
        {
            if (!IsHere(character))
                throw new ArgumentException("They are not here.", nameof(character));
            Stay stay = stays[character];
            stay.Left = stay.Here.PackAsItIs();
            stay.Here = null;
        }

        /// <summary>Whether it is this very one, and not another copy of the same character.</summary>
        internal bool Holds(SavedCharacter character) => stays.TryGetValue(character.Id, out Stay stay) && stay.Here == character;

        internal Guid[] Ids() => stays.Values.Select(stay => stay.Visit).ToArray();

        /// <summary>The World with these visits is on the disk.</summary>
        internal void WereSaved(IEnumerable<Guid> visits)
        {
            foreach (Guid visit in visits)
                foreach (Stay stay in stays.Values)
                    stay.Here?.VisitIsSaved(visit);
        }

        /// <summary>As it is now, always in the same order.</summary>
        internal byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((ushort)stays.Count);
            foreach (KeyValuePair<Guid, Stay> one in stays.OrderBy(one => one.Key))
            {
                writer.Write(one.Value.Visit.ToByteArray());
                writer.Write(one.Value.Before.ToByteArray());
                SaveFile.WritePart(writer, one.Value.Here?.PackAsItIs() ?? one.Value.Left);
            }
            return bytes.ToArray();
        }

        /// <summary>For a World that is being opened. Throws if anything in it is damaged.</summary>
        internal void Read(BinaryReader reader)
        {
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                var stay = new Stay { Visit = new Guid(reader.ReadBytes(16)), Before = new Guid(reader.ReadBytes(16)), Left = SaveFile.ReadPart(reader) };
                // Add throws if somebody is in it twice.
                stays.Add(SavedCharacter.Visitor(stay.Left).Id, stay);
            }
        }
    }
}
