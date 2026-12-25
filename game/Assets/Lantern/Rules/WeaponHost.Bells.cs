using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WeaponHost
    {
        /// <summary>The Sleepy Bells that are out: Helpers too, and gone when those go. The Host steps them.</summary>
        public BellsOut Bells => Helpers.Bells;
    }

    /// <summary>The Sleepy Bells of everybody, three for each: the Host's list. They are in no file.</summary>
    public sealed class BellsOut
    {
        private readonly List<SleepyBells> all = new List<SleepyBells>();

        public IReadOnlyList<SleepyBells> All => all;

        public SleepyBells Of(int owner) => all.Find(one => one.Owner == owner);

        /// <summary>This player's three. If they were not out, they hang at their next step.</summary>
        public SleepyBells Call(int owner)
        {
            SleepyBells bells = Of(owner);
            if (bells == null)
                all.Add(bells = new SleepyBells(owner));
            return bells;
        }

        /// <summary>They are gone. False if none were out.</summary>
        public bool Remove(int owner) => all.RemoveAll(one => one.Owner == owner) > 0;

        /// <summary>A restart, and the World closing.</summary>
        public void Clear() => all.Clear();
    }
}
