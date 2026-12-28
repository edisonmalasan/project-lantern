using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // Keep contacts for late proposals after the picture has gone. Only a confirmed hit deals damage.
        private sealed class Sweep
        {
            public LongSting Line;
            public bool Paid, Over;
            public readonly HashSet<int> Struck = new HashSet<int>();
            // The bodies it has hit that are still there, by the number the weapons know them by, and which of them it marked.
            public readonly Dictionary<int, HitTarget> Bodies = new Dictionary<int, HitTarget>();
            public int? Marked;
        }

        private readonly Dictionary<(int Player, int Use), Sweep> lines = new Dictionary<(int, int), Sweep>();

        private IEnumerable<HitTarget> InTheArc()
        {
            foreach (int mob in MobsThere.Ids)
            {
                yield return HitTarget.Mob(mob);
                if (MobsThere[mob].Kind == MobKind.KindShade)
                {
                    yield return HitTarget.Mob(mob, 1);
                    yield return HitTarget.Mob(mob, 2);
                }
                if (MobsThere[mob].Kind == MobKind.PantomimeCamel && MobsThere[mob].Act == MobAct.Tight)
                    yield return HitTarget.Mob(mob, Camel.Buttons);
            }
            foreach (var pair in bosses)
            {
                yield return HitTarget.Boss(pair.Key);
                yield return HitTarget.BossPart(pair.Key);
                yield return HitTarget.Snare(pair.Key);
                foreach (int number in pair.Value.PartBodies.Keys)
                    yield return HitTarget.BossPart(pair.Key, (byte)number);
            }
        }

        private void Trace(LongSting line, double through)
        {
            var targets = new List<(HitTarget, int, Body)>();
            foreach (HitTarget target in InTheArc())
                if (BodyOf(target, line.Blow.Player) is Body body && WeaponHost.Gap(body, line.Blow.X, line.Blow.Y) <= Weapon.LongSting.Of(1).Reach)
                    targets.Add((target, EnemyOf(target), body));
            line.Step(world, objects, targets, through);
        }

        private void StartLine(Blow blow)
        {
            var sweep = new Sweep { Line = new LongSting(blow) };
            lines.Add((blow.Player, blow.Use), sweep);
            Trace(sweep.Line, clock);
            TellEverybody(AboutLine(blow, true));
        }

        private HitAnswer LineHit(Asked asked, WeaponHit hit, int enemy)
        {
            if (hit.Player != asked.Player || hit.Flight != 0 || hit.Piece != 0 ||
                !lines.TryGetValue((asked.Player, hit.Use), out Sweep sweep))
                return new HitAnswer(HitRefusal.UnknownUse);
            LongSting line = sweep.Line;
            if (!(hit.Time >= line.Blow.Time && hit.Time <= line.Until + 1e-6
                && hit.Time >= clock - WeaponHost.Late && hit.Time <= clock + WeaponHost.Ahead))
                return new HitAnswer(HitRefusal.TooLate);
            if (sweep.Struck.Contains(enemy))
                return new HitAnswer(HitRefusal.AlreadyHit);
            if (!sweep.Over)
                Trace(line, Math.Max(clock, hit.Time));
            int damage = line.Damage(enemy, hit);
            if (damage == 0)
                return new HitAnswer(HitRefusal.TooFar);
            sweep.Struck.Add(enemy);
            return new HitAnswer(HitRefusal.None, Weapons.Doors.Raised(enemy, damage, clock));
        }

        // A proposal can arrive after the visible sweep. Keep the original end time and the ray order.
        private void MarkTip(Sweep sweep)
        {
            if (!sweep.Over)
                return;
            foreach (int enemy in sweep.Line.Tips)
            {
                // It may have jumped from there since.
                if (sweep.Marked == enemy)
                    return;
                if (!sweep.Bodies.TryGetValue(enemy, out HitTarget body))
                    continue;
                sweep.Marked = enemy;
                Weapons.Stings.Put(sweep.Line.Blow.Player, sweep.Line.Blow.Weapon, body, LongSting.Percent, sweep.Line.Until);
                return;
            }
        }

        // Whether this whole body is still there after the blow.
        private bool CanBeMarked(HitTarget body) => body.On == HitOn.Mob ? MobsThere.Has(body.Number)
            : body.IsBoss && BossNow(body.Number)?.Phase == BossPhase.Fighting
                && (body.Part == 0 || PartsOf(body.Number).Any(part => part.Number == body.Part));

        private void StepLines()
        {
            Weapons.Stings.Expire(clock);
            if (lines.Count == 0)
                return;
            foreach (var pair in lines.ToArray())
            {
                Sweep sweep = pair.Value;
                if (!sweep.Over)
                {
                    Trace(sweep.Line, clock);
                    if (clock >= sweep.Line.Until)
                    {
                        sweep.Over = true;
                        MarkTip(sweep);
                        TellEverybody(AboutLine(sweep.Line.Blow, false));
                    }
                }
                if (clock > sweep.Line.Until + WeaponHost.Late)
                    lines.Remove(pair.Key);
            }
        }

        private void RemoveLine((int Player, int Use) key)
        {
            if (lines.Remove(key, out Sweep sweep) && !sweep.Over)
                TellEverybody(AboutLine(sweep.Line.Blow, false));
        }

        private void RemoveLinesOf(int player)
        {
            foreach (var key in lines.Keys.Where(key => key.Player == player).ToArray())
                RemoveLine(key);
        }

        // Only defeat passes a sting on: then defeated is where that body was. One that departs or is replaced loses it.
        // old: a body of its own, never a bulge in another, for that one keeps its marks.
        private void EndLineMarks(HitTarget old, Body? defeated)
        {
            int enemy = old.Enemy;
            foreach (Sweep sweep in lines.Values)
                sweep.Bodies.Remove(enemy);
            if (!Weapons.Stings.All.Any(mark => mark.Target.Enemy == enemy))
                return;
            HitTarget? next = null;
            if (defeated is Body from)
            {
                float best = 4 * 4;
                foreach (int id in MobsThere.Ids)
                {
                    MobState mob = MobsThere[id];
                    if (id == enemy || mob.Line.IsLeftAlone || !(BodyOf(mob) is Body body))
                        continue;
                    float dx = body.X - from.X, dy = body.Y - from.Y;
                    float square = dx * dx + dy * dy;
                    if (square > best || square == best && next.HasValue && id > next.Value.Number
                        || CellCast.First(world, from.X, from.Y, body.X, body.Y, 0, false, objects: objects) != null)
                        continue;
                    best = square;
                    next = HitTarget.Mob(id);
                }
            }
            Weapons.Stings.Gone(enemy, next, clock);
        }

        private void TellLineMarks() => TellEverybody(AboutLineMarks());

        private byte[] AboutLineMarks() => Messages.Write(MessageKind.LineMarks, writer =>
        {
            writer.Write((byte)Weapons.Stings.All.Count);
            foreach (LineMark mark in Weapons.Stings.All)
            {
                writer.Write(mark.Owner);
                writer.Write((ushort)mark.Line);
                Messages.Write(writer, mark.Target);
                writer.Write((byte)mark.Percent);
                writer.Write(mark.Since);
                writer.Write(mark.Passed);
            }
        });

        private void TellAllLines(Guest guest)
        {
            foreach (Sweep sweep in lines.Values)
                if (!sweep.Over)
                    guest.Send(AboutLine(sweep.Line.Blow, true));
        }

        private static byte[] AboutLine(Blow blow, bool present) => Messages.Write(MessageKind.Line, writer =>
        {
            writer.Write(blow.Player);
            writer.Write(present);
            if (present)
                Messages.Write(writer, blow);
            else
                writer.Write(blow.Use);
        });
    }
}
