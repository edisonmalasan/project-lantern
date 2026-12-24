using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The few things Saves asks of a disk, so that a test can cut the power at each of them. Names are plain file
    /// names in one folder. Every one throws IOException, or UnauthorizedAccessException, if it cannot be done.
    /// </summary>
    public interface IDisk
    {
        IEnumerable<string> Names { get; }

        /// <summary>The whole file, or null if there is none.</summary>
        byte[] Read(string name);

        /// <summary>
        /// Writes the whole file, over an old one, and comes back when it is on the disk itself. If the power goes
        /// before that, anything may be left of it, and of the old one.
        /// </summary>
        void Write(string name, byte[] bytes);

        /// <summary>
        /// Gives a file another name, in place of the file that had it. If the power goes, the file is whole under one
        /// name or the other, but the one that was replaced may be gone. Even afterwards it may turn out not to have
        /// happened, until the next Write is done.
        /// </summary>
        void Move(string from, string to);

        /// <summary>
        /// Holds a file open, and makes it if there is none, so that no other program can hold it. False if another one
        /// does. The file itself means nothing: it may lie there for ever. Windows lets go when the program ends, also
        /// after a crash. Whoever holds it already may ask again. Others can read and copy it.
        /// </summary>
        bool Hold(string name);

        /// <summary>
        /// Whether another one holds it now. One look: it waits for nothing, makes no file and holds nothing.
        /// </summary>
        bool IsHeld(string name);

        /// <summary>Does nothing if this program does not hold it.</summary>
        void LetGo(string name);
    }
}
