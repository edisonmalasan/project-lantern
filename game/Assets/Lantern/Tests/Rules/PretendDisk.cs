using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// A disk in memory. While it runs it writes down everything that could be on it if the power went, at every step:
    /// a file not begun, empty, half written, or of the right length but full of zeros; a move not done, half done,
    /// or done and then forgotten, because Windows had not written it down yet.
    /// </summary>
    internal sealed class PretendDisk : IDisk
    {
        public readonly Dictionary<string, byte[]> Files;

        /// <summary>What the PC could find when it starts again, had the power gone somewhere so far.</summary>
        public readonly List<Dictionary<string, byte[]>> AfterPowerCut = new List<Dictionary<string, byte[]>>();

        /// <summary>Everything asked of it that changes something, such as "write a.world.new".</summary>
        public readonly List<string> Steps = new List<string>();

        /// <summary>Asked before each step. It may throw, or do something else in between.</summary>
        public Action<string> Before = _ => { };

        /// <summary>What a write really leaves on the disk.</summary>
        public Func<byte[], byte[]> Written = bytes => bytes;

        /// <summary>What goes wrong when a file is read, or null.</summary>
        public Func<string, Exception> Reading = _ => null;

        // What the disk was like after each move that could still be forgotten.
        private readonly List<Dictionary<string, byte[]>> unsure = new List<Dictionary<string, byte[]>>();

        // Which program holds which file open.
        private readonly Dictionary<string, PretendDisk> holders;

        public PretendDisk(Dictionary<string, byte[]> files = null)
            : this(files == null ? new Dictionary<string, byte[]>() : new Dictionary<string, byte[]>(files), new Dictionary<string, PretendDisk>())
        {
        }

        private PretendDisk(Dictionary<string, byte[]> files, Dictionary<string, PretendDisk> holders)
        {
            Files = files;
            this.holders = holders;
            unsure.Add(Copy());
            AfterPowerCut.Add(Copy());
        }

        /// <summary>The same disk, as a second copy of the game sees it.</summary>
        public PretendDisk OtherProgram() => new PretendDisk(Files, holders);

        /// <summary>The program ends without a word. Windows closes its files; they stay where they are.</summary>
        public void Crash()
        {
            foreach (string name in holders.Keys.Where(name => holders[name] == this).ToArray())
                holders.Remove(name);
        }

        public bool Hold(string name)
        {
            if (holders.TryGetValue(name, out PretendDisk holder))
                return holder == this;
            holders[name] = this;
            // Windows makes the file. It may be gone or there after a power cut: nobody reads it.
            Files.TryAdd(name, new byte[0]);
            return true;
        }

        public bool IsHeld(string name) => holders.TryGetValue(name, out PretendDisk holder) && holder != this;

        public void LetGo(string name)
        {
            if (holders.TryGetValue(name, out PretendDisk holder) && holder == this)
                holders.Remove(name);
        }

        public IEnumerable<string> Names => Files.Keys.ToArray();

        public byte[] Read(string name) => Reading(name) is Exception wrong ? throw wrong : Files.TryGetValue(name, out byte[] bytes) ? (byte[])bytes.Clone() : null;

        public void Write(string name, byte[] bytes)
        {
            Step("write " + name);
            foreach (byte[] left in new[] { new byte[0], bytes.Take(bytes.Length / 2).ToArray(), new byte[bytes.Length] })
                foreach (Dictionary<string, byte[]> before in unsure)
                    AfterPowerCut.Add(new Dictionary<string, byte[]>(before) { [name] = left });
            Files[name] = Written((byte[])bytes.Clone());
            unsure.Clear();
            Remember();
        }

        public void Move(string from, string to)
        {
            Step($"move {from} to {to}");
            if (!Files.TryGetValue(from, out byte[] bytes))
                throw new FileNotFoundException(from);
            if (Files.Remove(to))
                AfterPowerCut.Add(Copy());
            Files.Remove(from);
            Files[to] = bytes;
            Remember();
        }

        private void Step(string step)
        {
            Before(step);
            Steps.Add(step);
        }

        private void Remember()
        {
            unsure.Add(Copy());
            AfterPowerCut.Add(Copy());
        }

        private Dictionary<string, byte[]> Copy() => new Dictionary<string, byte[]>(Files);
    }
}
