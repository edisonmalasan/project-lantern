using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A Line's mark belongs to one player. Passing it on never changes either time.</summary>
    public readonly struct LineMark
    {
        public readonly int Owner, Percent;
        public readonly ItemKind Line;
        public readonly HitTarget Target;
        public readonly double Since;
        public readonly bool Passed;
        public double Until => Since + 4;

        internal LineMark(int owner, ItemKind line, HitTarget target, int percent, double since, bool passed = false)
        {
            Owner = owner;
            Line = line;
            Target = target;
            Percent = percent;
            Since = since;
            Passed = passed;
        }
    }

    /// <summary>Keep the bonuses separately from the one instruction that still directs the Helpers.</summary>
    public sealed class LineMarks
    {
        private readonly List<LineMark> all = new List<LineMark>();
        private readonly Dictionary<int, LineMark> follows = new Dictionary<int, LineMark>();
        private readonly Dictionary<int, double> ordered = new Dictionary<int, double>();
        public IReadOnlyList<LineMark> All => all;
        internal event Action<int, int?> Aim;
        internal event Action Changed;

        public int? Enemy(int owner) => follows.TryGetValue(owner, out LineMark mark) ? mark.Target.Enemy : (int?)null;

        public int Raised(int player, int enemy, int damage, double now)
        {
            int percent = 0;
            foreach (LineMark mark in all)
                if (mark.Owner == player && mark.Target.Enemy == enemy && mark.Since <= now && now < mark.Until)
                    percent += mark.Percent;
            return (damage * (100 + Math.Min(25, percent)) + 50) / 100;
        }

        public void Put(int owner, ItemKind line, HitTarget target, int percent, double now)
        {
            Expire(now);
            int previous = all.FindIndex(m => m.Owner == owner && m.Line == line);
            if (previous >= 0 && all[previous].Since > now)
                return;
            if (previous >= 0)
                all.RemoveAt(previous);
            var mark = new LineMark(owner, line, target, percent, now);
            Keep(mark);
            if ((!ordered.TryGetValue(owner, out double order) || order <= now)
                && (!follows.TryGetValue(owner, out LineMark last) || last.Since <= now))
                Direct(mark);
            Changed?.Invoke();
        }

        private void Keep(LineMark mark)
        {
            all.Add(mark);
            LineMark[] here = all.Where(m => m.Owner == mark.Owner && m.Target.Enemy == mark.Target.Enemy)
                .OrderBy(m => m.Since).ToArray();
            if (here.Length > 2)
                all.Remove(here[0]);
        }

        private void Direct(LineMark mark)
        {
            follows[mark.Owner] = mark;
            Aim?.Invoke(mark.Owner, mark.Target.Enemy);
        }

        internal void Order(int owner, double now)
        {
            ordered[owner] = now;
            Stop(owner);
        }

        private void Stop(int owner)
        {
            if (follows.Remove(owner))
                Aim?.Invoke(owner, null);
        }

        internal void Forget(int owner)
        {
            ordered.Remove(owner);
            Stop(owner);
            if (all.RemoveAll(m => m.Owner == owner) > 0)
                Changed?.Invoke();
        }

        internal void Expire(double now)
        {
            if (all.Count == 0 || all.RemoveAll(m => now >= m.Until) == 0)
                return;
            foreach (LineMark mark in follows.Values.Where(m => now >= m.Until).ToArray())
                Stop(mark.Owner);
            Changed?.Invoke();
        }

        internal void Gone(int enemy, HitTarget? next, double now)
        {
            if (all.Count == 0)
                return;
            LineMark[] on = all.Where(m => m.Target.Enemy == enemy).ToArray();
            foreach (LineMark mark in on)
            {
                all.Remove(mark);
                bool directing = follows.TryGetValue(mark.Owner, out LineMark old) && old.Line == mark.Line;
                if (mark.Passed || now >= mark.Until || !(next is HitTarget target))
                {
                    if (directing)
                        Stop(mark.Owner);
                    continue;
                }
                var moved = new LineMark(mark.Owner, mark.Line, target, mark.Percent, mark.Since, true);
                Keep(moved);
                if (directing)
                    Direct(moved);
            }
            if (on.Length > 0)
                Changed?.Invoke();
        }
    }
}
