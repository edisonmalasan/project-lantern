using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Lantern.Rules
{
    /// <summary>
    /// A real folder on this PC. It is the only place in these rules that touches a file.
    /// Windows promises that Write is on the disk when it comes back, if the disk itself does not lie about it. It does
    /// not promise that a move happens whole or not at all; Saves is made so that it need not.
    /// Dispose it when the game ends, after the last save: that lets go of everything held at once. The program may live
    /// on, as Unity's Editor does.
    /// </summary>
    public sealed class Folder : IDisk, IDisposable
    {
        // A virus scanner may hold a new file for a moment.
        private const int Tries = 10, MillisecondsBetween = 50;

        // What Windows answers if another program has the file open.
        private const int SharingViolation = 32;

        private readonly string path;
        private readonly Dictionary<string, FileStream> held = new Dictionary<string, FileStream>();
        private bool isOver;

        /// <summary>Makes the folder if it is not there.</summary>
        public Folder(string path)
        {
            this.path = path;
            Directory.CreateDirectory(path);
        }

        public IEnumerable<string> Names => Directory.GetFiles(path).Select(Path.GetFileName);

        public byte[] Read(string name) => Patiently(() =>
        {
            try
            {
                return File.ReadAllBytes(At(name));
            }
            catch (FileNotFoundException)
            {
                return null;
            }
        });

        public void Write(string name, byte[] bytes) => Patiently(() =>
        {
            using var file = new FileStream(At(name), FileMode.Create, FileAccess.Write, FileShare.None);
            file.Write(bytes, 0, bytes.Length);
            file.Flush(flushToDisk: true);
            return true;
        });

        public void Move(string from, string to) => Patiently(() =>
        {
            // Asked again at each try, also after "not found": a Replace that failed half way, or another program, may
            // have taken the old file away.
            if (File.Exists(At(to)))
                File.Replace(At(from), At(to), null, ignoreMetadataErrors: true);
            else
                File.Move(At(from), At(to));
            return true;
        });

        // Others may read it, or a backup program would stumble over it. That keeps others from writing only on Windows.
        public bool Hold(string name)
        {
            if (held.ContainsKey(name))
                return true;
            try
            {
                held[name] = Patiently(() => new FileStream(At(name), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read));
                return true;
            }
            catch (IOException wrong) when ((wrong.HResult & 0xFFFF) == SharingViolation)
            {
                return false;
            }
        }

        // Without Patiently: a list asks this of one file after another. Opening to read is refused by whoever holds it
        // to write, and by nobody who only reads it, such as a backup program.
        public bool IsHeld(string name)
        {
            if (held.ContainsKey(name))
                return false;
            try
            {
                using var file = new FileStream(At(name), FileMode.Open, FileAccess.Read, FileShare.Read);
                return false;
            }
            catch (FileNotFoundException)
            {
                return false;
            }
            catch (IOException theirs) when ((theirs.HResult & 0xFFFF) == SharingViolation)
            {
                return true;
            }
        }

        public void LetGo(string name)
        {
            if (held.Remove(name, out FileStream file))
                file.Dispose();
        }

        public void Dispose()
        {
            isOver = true;
            foreach (FileStream file in held.Values)
                file.Dispose();
            held.Clear();
        }

        // Without the locks a late save would be written behind the back of whoever has it open now.
        private string At(string name) => isOver ? throw new ObjectDisposedException(nameof(Folder)) : Path.Combine(path, name);

        private static T Patiently<T>(Func<T> what)
        {
            for (int left = Tries - 1; ; left--)
            {
                try
                {
                    return what();
                }
                catch (Exception wrong) when (left > 0 && wrong is IOException or UnauthorizedAccessException)
                {
                    Thread.Sleep(MillisecondsBetween);
                }
            }
        }
    }
}
