using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public enum SaveRefusal
    {
        NotThere,
        /// <summary>Every copy is damaged.</summary>
        Damaged,
        /// <summary>A newer game made it. Nothing was touched.</summary>
        NewerGame,
        /// <summary>Since this was opened, another copy of the game has saved it. Nothing was touched.</summary>
        SavedElsewhere,
        /// <summary>A Guest's character. Only their own PC writes it.</summary>
        Visitor,
        /// <summary>
        /// The Host's World with this visit in it is not on the disk yet. Until then the character's file stays as it
        /// was before the visit, so that the two fit together.
        /// </summary>
        VisitNotSaved,
        /// <summary>Another copy of the game on this PC has it open. Nothing was touched.</summary>
        OpenElsewhere,
    }

    /// <summary>A World or character was not opened or not saved, for a reason the player must be told.</summary>
    public sealed class SaveRefusedException : Exception
    {
        public readonly SaveRefusal Why;

        public SaveRefusedException(SaveRefusal why, string message, Exception inner = null) : base(message, inner) => Why = why;
    }

    public enum OpenedAs
    {
        Fine,
        /// <summary>The last save was cut off. This is the one before it.</summary>
        LastSaveCutOff,
        /// <summary>The newest file was damaged or gone. This is an older copy: tell the player from when.</summary>
        OlderCopy,
    }

    public readonly struct Opened<T> where T : Saved
    {
        public readonly T It;
        public readonly OpenedAs As;
        /// <summary>When it was saved, in universal time.</summary>
        public readonly DateTime SavedAt;

        internal Opened(T it, OpenedAs how, DateTime savedAt)
        {
            It = it;
            As = how;
            SavedAt = savedAt;
        }
    }

    /// <summary>What the player sees of a World or character before they choose it.</summary>
    public sealed class SaveInfo
    {
        public readonly Guid Id;

        /// <summary>
        /// Why it cannot be opened, or null. Only the beginning of the file was read, so opening may still find
        /// damage. Name, time played and size are missing if it is damaged or from a newer game.
        /// </summary>
        public readonly SaveRefusal? Refusal;
        public readonly string Name;
        public readonly long SecondsPlayed;

        /// <summary>In universal time.</summary>
        public readonly DateTime SavedAt;

        /// <summary>Of a World, in Blocks. 0 for a character.</summary>
        public readonly int Width, Height;

        /// <summary>The same facts, with a reason why it cannot be opened now.</summary>
        public SaveInfo Refused(SaveRefusal why) => new SaveInfo(this, why);

        private SaveInfo(SaveInfo it, SaveRefusal why) : this(it.Id, it.Name, it.SecondsPlayed, it.SavedAt, it.Width, it.Height) =>
            Refusal = why;

        public SaveInfo(Guid id, SaveRefusal refusal)
        {
            Id = id;
            Refusal = refusal;
        }

        public SaveInfo(Guid id, string name, long secondsPlayed, DateTime savedAt, int width, int height)
        {
            Id = id;
            Name = name;
            SecondsPlayed = secondsPlayed;
            SavedAt = savedAt;
            Width = width;
            Height = height;
        }
    }

    /// <summary>
    /// Saves and opens Worlds and characters, one file each. A crash or a power cut at any moment costs at most the
    /// time since the last save. Beside the file lie: .new, the save being written; .bak, the save before; .old1 to
    /// .old3, how it was at the start of the last three sessions that saved; .damaged, the last file that had the
    /// first name and was damaged (damaged copies are not kept, they are written over);
    /// .done, which only says that all was put in its place; .lock, which this program holds open while the World or
    /// character is open. A .lock that nobody holds means nothing, so a crash shuts nobody out.
    /// One folder has one Saves in a program: a second one there would not know what the first has open.
    /// What goes wrong with the disk itself comes out as IOException or UnauthorizedAccessException; nothing is lost
    /// by it, and Save can be called again.
    /// </summary>
    public sealed class Saves
    {
        private const string New = ".new", Backup = ".bak", Damaged = ".damaged", Done = ".done", Lock = ".lock";
        private static readonly string[] Starts = { ".old1", ".old2", ".old3" };
        private static readonly string[] Copies = { "", New, Backup, Starts[0], Starts[1], Starts[2] };

        private readonly IDisk disk;

        // What this game has open, by the names of the files. The disk holds a lock for each.
        private readonly HashSet<string> open = new HashSet<string>();

        /// <summary>A Saver is at work with them, partly on another thread. Until it is done they refuse everybody else.</summary>
        internal bool AreInUse;

        // Files that were read to their end, or were written here. Reading a large World takes most of a second.
        private readonly HashSet<(Guid, long, uint, int)> readable = new HashSet<(Guid, long, uint, int)>();

        public Saves(IDisk disk) => this.disk = disk ?? throw new ArgumentNullException(nameof(disk));

        /// <summary>
        /// It is in every file, so that an older game leaves alone what it cannot know. Raise it by one whenever a
        /// file may hold something that it could not hold before: a new Item, Block, wall, shape, mark, Tuning, mask or flame, or a
        /// larger stack. A test says so if you forget.
        /// 2 is shared: the Items of the first World (#45) and what the World maker brings (#46) both made it 2, and no
        /// player ever had either. Whoever is merged second keeps 2 and joins the lists in SavesTests.
        /// 3 is shared: the Doorknocker (#54) and the lands of fixed places (#66) both made it 3, and no player had had a
        /// game with either.
        /// 4: meadow soil, and Crumb of the larger World (#73).
        /// 5 is shared by all that came after the last game with players: the first Armour (#76), the things of the meadow Mobs
        /// (#70), what Great-Uncle Gulp gives (#74), the places of the Long Meadow (#72), Peg (#73), the ground of the side lands (#81),
        /// what the Dandelion Owlet leaves (#71), the first things of the Whitewood's Mobs (#85), the Reel with
        /// Old Hush's memory lamp (#86), the things of the Singing Dunes (#87), the built back walls with the first hammer (#89),
        /// and the faces (#88).
        /// </summary>
        public const ushort KnownKinds = 5;

        /// <summary>
        /// For the screen where a player chooses: every World on this disk, those of which only a copy is left too.
        /// It reads the files, but does not unpack them. What another copy of the game has open says so.
        /// </summary>
        public IReadOnlyList<SaveInfo> ListWorlds() => List(SavedKind.World);
        public IReadOnlyList<SaveInfo> ListCharacters() => List(SavedKind.Character);

        /// <summary>
        /// The newest whole copy, whatever its name. Changes none of them. Throws SaveRefusedException if there is none,
        /// if a newer game has been here, or if another copy of the game has it open. From now on no other can open it,
        /// until Close or until this program ends, however it ends.
        /// </summary>
        public Opened<SavedWorld> OpenWorld(Guid id) => Open<SavedWorld>(id, SavedKind.World);
        public Opened<SavedCharacter> OpenCharacter(Guid id) => Open<SavedCharacter>(id, SavedKind.Character);

        /// <summary>
        /// For the Host, whose character has entered the World. The World goes first, with the character's bag in it. If
        /// the power goes between the two, that bag counts when they come back, so nothing is lost or there twice.
        /// </summary>
        public void Save(SavedCharacter character, SavedWorld world, DateTime now)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            RefuseToSave(character, now);
            RefuseStranger(character, world);
            Save(world, now);
            Save(character, now);
        }

        /// <summary>
        /// Writes it, and comes back when it is on the disk. Throws SaveRefusedException, and touches nothing, if it is
        /// a visitor, or on a visit that its Host has not saved yet, if a newer game has been here, or if another copy of
        /// the game saved it since it was opened.
        /// </summary>
        public void Save(Saved it, DateTime now)
        {
            RefuseToSave(it, now);
            if (it is SavedCharacter character && character.Coming != Guid.Empty)
                throw TooEarly();
            WriteDown(it, SaveFile.BodyOf(it), now);
            if (it is SavedWorld world)
                world.Visits.WereSaved(world.Visits.Ids(), world.Visits.WhoLeft());
        }

        private void RefuseToSave(Saved it, DateTime now)
        {
            RefuseWhileInUse();
            if (it == null)
                throw new ArgumentNullException(nameof(it));
            RefuseLocalTime(now);
            RefuseVisitor(it);
            if (it.IsBeingSaved)
                throw new InvalidOperationException("A Saver is at work on it: ask that one.");
        }

        /// <summary>
        /// After the last save: other copies of the game may open it again. It does not save. Not needed before the game
        /// ends.
        /// </summary>
        public void Close(Saved it)
        {
            if (it == null)
                throw new ArgumentNullException(nameof(it));
            RefuseWhileInUse();
            LetGo(NameOf(it.Id, SaveFile.KindOf(it)));
        }

        /// <summary>
        /// Holds the lock and does it. If it goes well, the lock stays until Close. If not, only what was open before
        /// stays open: otherwise one refused save would shut the other copy of the game out until this one ends.
        /// </summary>
        private T Holding<T>(string name, Func<T> what)
        {
            if (open.Contains(name))
                return what();
            if (!disk.Hold(name + Lock))
                throw new SaveRefusedException(SaveRefusal.OpenElsewhere, "Another copy of the game has it open.");
            open.Add(name);
            try
            {
                return what();
            }
            catch
            {
                LetGo(name);
                throw;
            }
        }

        private void LetGo(string name)
        {
            if (open.Remove(name))
                disk.LetGo(name + Lock);
        }

        internal void RefuseWhileInUse()
        {
            if (AreInUse)
                throw new InvalidOperationException("A Saver is at work with these Saves: wait until its Saving is over.");
        }

        internal static void RefuseLocalTime(DateTime now)
        {
            if (now.Kind != DateTimeKind.Utc)
                throw new ArgumentException("Files keep universal time: use DateTime.UtcNow.", nameof(now));
        }

        internal static void RefuseVisitor(Saved it)
        {
            if (it is SavedCharacter { IsVisitor: true })
                throw new SaveRefusedException(SaveRefusal.Visitor, "A Guest's character is saved on their own PC.");
        }

        internal static SaveRefusedException TooEarly() =>
            new SaveRefusedException(SaveRefusal.VisitNotSaved, "The World of this visit is not saved yet.");

        internal static void RefuseStranger(SavedCharacter character, SavedWorld world)
        {
            if (!world.Visits.Holds(character))
                throw new ArgumentException("This character has not entered this World.", nameof(character));
        }

        /// <summary>Writes the moment that body holds. It does not look at the World or the bag, so any thread may call it.</summary>
        internal void WriteDown(Saved it, byte[] body, DateTime now)
        {
            SavedKind kind = SaveFile.KindOf(it);
            string name = NameOf(it.Id, kind);
            Holding(name, () => WriteDown(it, kind, name, body, now));
        }

        private bool WriteDown(Saved it, SavedKind kind, string name, byte[] body, DateTime now)
        {
            Dictionary<string, SaveFile> found = Look(name, it.Id, kind);
            string best = BestToRead(found);
            if (best != null && found[best].Number > it.Number)
            {
                if (!Same(found[best].Bytes, it.Unfinished))
                    throw new SaveRefusedException(SaveRefusal.SavedElsewhere, "Another copy of the game has saved this since it was opened.");
                it.Number = found[best].Number;
            }
            if (it.Number >= SaveFile.HighestNumber)
                throw new SaveRefusedException(SaveRefusal.Damaged, "It says that it was saved more often than can be.");
            if (best == New)
            {
                // The last save was written but did not get its place. It gets it before anything is written over it.
                PutInPlace(name, IsWhole(found, ""), found.ContainsKey(""));
                found = Look(name, it.Id, kind);
                best = BestToRead(found);
            }
            if (!it.StartKept && best != null)
                KeepStart(name, found, found[best]);
            it.StartKept = true;

            byte[] bytes = SaveFile.Write(it, body, it.Number + 1, now);
            it.Unfinished = bytes;
            disk.Write(name + New, bytes);
            if (!Same(bytes, disk.Read(name + New)))
                throw new IOException("The disk did not keep what was written.");
            readable.Add(new SaveFile(bytes, kind).Key);
            PutInPlace(name, IsWhole(found, ""), found.ContainsKey(""));
            it.Number++;
            it.Unfinished = null;
            return true;
        }

        private void PutInPlace(string name, bool isWhole, bool isThere)
        {
            if (isThere)
                disk.Move(name, name + (isWhole ? Backup : Damaged));
            disk.Move(name + New, name);
            // Windows may still forget a move. Then .new holds the only copy of this save, and the next one would be
            // written over it. Writing any file to the end makes the moves before it sure.
            disk.Write(name + Done, new byte[] { 1 });
        }

        // The copies move up only as far as the first that is missing or damaged, so that a session that was cut off
        // here and comes again does not push out one more.
        private void KeepStart(string name, Dictionary<string, SaveFile> found, SaveFile start)
        {
            if (IsWhole(found, Starts[0]) && found[Starts[0]].Number == start.Number)
                return;
            int free = 0;
            while (free < Starts.Length - 1 && IsWhole(found, Starts[free]))
                free++;
            for (; free > 0; free--)
                disk.Move(name + Starts[free - 1], name + Starts[free]);
            disk.Write(name + Starts[0], start.Bytes);
        }

        private Opened<T> Open<T>(Guid id, SavedKind kind) where T : Saved
        {
            RefuseWhileInUse();
            if (!Ids(kind).Contains(id))
                throw new SaveRefusedException(SaveRefusal.NotThere, "There is no such file.");
            string name = NameOf(id, kind);
            return Holding(name, () => Read<T>(Look(name, id, kind)));
        }

        private Opened<T> Read<T>(Dictionary<string, SaveFile> found) where T : Saved
        {
            string best;
            Saved it = null;
            while ((best = Best(found)) != null && (it = ReadToTheEnd(found[best])) == null) { }
            if (it == null)
                throw new SaveRefusedException(SaveRefusal.Damaged, "Every copy of it is damaged.");

            OpenedAs how = best != "" && best != New ? OpenedAs.OlderCopy
                : found.ContainsKey(New) && !IsWhole(found, New) ? OpenedAs.LastSaveCutOff
                : OpenedAs.Fine;
            return new Opened<T>((T)it, how, found[best].SavedAt);
        }

        /// <summary>What is in it, or null if it cannot be read. Then it is no longer whole.</summary>
        private Saved ReadToTheEnd(SaveFile file)
        {
            try
            {
                Saved it = file.Open();
                readable.Add(file.Key);
                return it;
            }
            catch (SaveRefusedException)
            {
                return null;
            }
        }

        /// <summary>
        /// For saving: the best copy as Open would find it, so that both judge a file the same way. The file with the
        /// first name is read too, for it may become the backup. The starts of sessions are not: at worst one that
        /// cannot be read keeps its place for three sessions.
        /// </summary>
        private string BestToRead(Dictionary<string, SaveFile> found)
        {
            string ending = IsWhole(found, "") ? "" : Best(found);
            while (ending != null)
            {
                if (!readable.Contains(found[ending].Key))
                    ReadToTheEnd(found[ending]);
                string best = Best(found);
                if (best == ending)
                    break;
                ending = best;
            }
            return ending;
        }

        /// <summary>Every copy there is, by its ending. Throws if one is from a newer game.</summary>
        private Dictionary<string, SaveFile> Look(string name, Guid id, SavedKind kind)
        {
            var found = new Dictionary<string, SaveFile>();
            foreach (string ending in Copies)
            {
                byte[] bytes = disk.Read(name + ending);
                if (bytes == null)
                    continue;
                var file = new SaveFile(bytes, kind, id);
                if (file.IsWhole && file.IsNewer)
                    throw new SaveRefusedException(SaveRefusal.NewerGame, "It was made by a newer game.");
                found.Add(ending, file);
            }
            return found;
        }

        private static bool IsWhole(Dictionary<string, SaveFile> found, string ending) =>
            found.TryGetValue(ending, out SaveFile file) && file.IsWhole;

        /// <summary>The ending of the whole copy with the highest number, or null. Of two that are the same, the first in Copies.</summary>
        private static string Best(Dictionary<string, SaveFile> found)
        {
            string best = null;
            foreach (string ending in Copies)
                if (IsWhole(found, ending) && (best == null || found[ending].Number > found[best].Number))
                    best = ending;
            return best;
        }

        private IReadOnlyList<SaveInfo> List(SavedKind kind)
        {
            RefuseWhileInUse();
            var list = new List<SaveInfo>();
            foreach (Guid id in Ids(kind))
            {
                SaveInfo info = InfoOf(id, kind);
                list.Add(info.Refusal == null && disk.IsHeld(NameOf(id, kind) + Lock) ? info.Refused(SaveRefusal.OpenElsewhere) : info);
            }
            return list;
        }

        private SaveInfo InfoOf(Guid id, SavedKind kind)
        {
            try
            {
                SaveInfo newest = null;
                foreach (SaveFile file in Look(NameOf(id, kind), id, kind).Values.Where(file => file.IsWhole).OrderByDescending(file => file.Number))
                    newest ??= file.Summary();
                return newest ?? new SaveInfo(id, SaveRefusal.Damaged);
            }
            catch (SaveRefusedException newer)
            {
                return new SaveInfo(id, newer.Why);
            }
        }

        private IEnumerable<Guid> Ids(SavedKind kind)
        {
            var ids = new HashSet<Guid>();
            foreach (string file in disk.Names)
                if (file.Length >= 32 && Guid.TryParseExact(file.Substring(0, 32), "N", out Guid id) && id != Guid.Empty)
                    foreach (string ending in Copies)
                        if (file == NameOf(id, kind) + ending)
                            ids.Add(id);
            return ids;
        }

        private static string NameOf(Guid id, SavedKind kind) =>
            id.ToString("N") + (kind == SavedKind.World ? ".world" : ".character");

        private static bool Same(byte[] a, byte[] b) => b != null && a.AsSpan().SequenceEqual(b);
    }
}
