using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private sealed class ShadeVisit
        {
            public double Last, Steps;
            public double? Coming;
            public bool Landed;
            public float? WalkTo;
            public Guid CalledBy;
            public double Under, Empty;
            public int Strikes;
            public AttackTurns Turn;
            public readonly Dictionary<Guid, (double Seconds, int Paid)> Guests = new Dictionary<Guid, (double, int)>();

            public void Release(int id)
            {
                Turn?.Give(id);
                Turn = null;
            }
        }

        private readonly Dictionary<int, ShadeVisit> shades = new Dictionary<int, ShadeVisit>();

        /// <summary>After each Tick. The Host already knows who is standing and how hurt they are.</summary>
        public void StepShades(AttackTurns turns)
        {
            foreach (int id in MobsThere.Ids.Where(id => MobsThere[id].Kind == MobKind.KindShade).ToArray())
            {
                if (!shades.TryGetValue(id, out ShadeVisit visit))
                    shades.Add(id, visit = new ShadeVisit { Last = clock });
                double elapsed = clock - visit.Last;
                visit.Last = clock;
                if (!visit.Landed)
                    ApproachShade(id, visit, elapsed);
                else
                    UnderShade(id, visit, elapsed, turns);
            }
        }

        private bool WaitingShade(int id) => MobsThere[id].Act == MobAct.Goes
            && (!shades.TryGetValue(id, out ShadeVisit visit) || !visit.Landed);

        private Guest CallsShade(MobState bird)
        {
            Guest best = null;
            int number = 0;
            float distance = float.PositiveInfinity;
            foreach (var pair in guests)
            {
                Guest guest = pair.Value;
                if (!guest.Stands || shadeAgain.TryGetValue(guest.Who.Id, out double until) && clock + ShadeEpsilon < until
                    || !(guest.Seen is Body body) || !VisibleFrom(guest, body, bird.X, bird.Y)
                    || !KindShade.Calls(world, bird, body, guest.Life))
                    continue;
                float square = (body.X - bird.X) * (body.X - bird.X) + (body.Y - bird.Y) * (body.Y - bird.Y);
                if (square < distance || square == distance && pair.Key < number)
                {
                    best = guest;
                    number = pair.Key;
                    distance = square;
                }
            }
            return best;
        }

        private void ApproachShade(int id, ShadeVisit visit, double elapsed)
        {
            MobState it = MobsThere[id];
            Guest target = CallsShade(it);
            if (visit.Coming == null && target == null)
                return;
            visit.Coming ??= clock;
            if (clock + ShadeEpsilon >= visit.Coming.Value + 8)
            {
                MobTakenAway(id);
                return;
            }
            if (target == null)
                return;
            visit.CalledBy = target.Who.Id;
            if (!(KindShade.Beside(world, objects, target.Seen.Value) is Spot to))
                return;
            Mob line = it.Line;
            Body aim = line.BodyAt(to);
            if (it.Act != MobAct.Flies || it.AimX != aim.X || it.AimY != aim.Y)
                it = it.Doing(MobAct.Flies, clock, aim.X, aim.Y);
            Spot at = MobWalking.PlaceOf(line, it.Room);
            if (!it.IsStuck(clock))
                visit.Steps += elapsed * KindShade.Flight * it.Lasting.TravelFactor(clock, HeldOnThread(id));
            while (at != to && visit.Steps + ShadeEpsilon >= 1)
            {
                visit.Steps--;
                Spot next = FreeWay.Towards(at, p => KindShade.Fits(world, objects, p),
                    p => (p.X - to.X) * (p.X - to.X) + (p.Y - to.Y) * (p.Y - to.Y), 0);
                Body here = line.BodyAt(next);
                it = it.At(here.X, here.Y, here.X >= it.X);
                at = next;
            }
            if (at == to)
            {
                visit.Landed = true;
                visit.WalkTo = target.Seen.Value.X;
                visit.Steps = 0;
                it = it.Doing(MobAct.Goes, clock);
            }
            MobsThere.Set(id, it);
        }

        private readonly Dictionary<Guid, double> shadeAgain = new Dictionary<Guid, double>();
        private const double ShadeEpsilon = 0.000001;

        private void ShadeGone(int id)
        {
            if (!shades.Remove(id, out ShadeVisit visit))
                return;
            visit.Release(id);
            if (visit.CalledBy != Guid.Empty)
                shadeAgain[visit.CalledBy] = clock + 30;
            foreach (Guid who in visit.Guests.Keys)
                shadeAgain[who] = clock + 30;
        }

        // The clock belongs to the character, even when they come back on another connection.
        private int? ShareShade(ShadeVisit visit, MobState it, double elapsed)
        {
            int? nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var pair in guests)
            {
                Guest guest = pair.Value;
                if (!guest.Stands || !(guest.Seen is Body body) || !KindShade.Covers(world, it, body))
                    continue;
                Guid who = guest.Who.Id;
                if (shadeAgain.TryGetValue(who, out double until) && until > clock + ShadeEpsilon)
                    continue;
                visit.Guests.TryGetValue(who, out var time);
                time.Seconds += elapsed;
                int due = (int)Math.Min(6, Math.Floor(time.Seconds + ShadeEpsilon));
                if (due > time.Paid)
                    GiveHealth(pair.Key, 2 * (due - time.Paid));
                visit.Guests[who] = (time.Seconds, due);
                float square = (body.X - it.X) * (body.X - it.X) + (body.Y - it.Y) * (body.Y - it.Y);
                if (square < distance || square == distance && pair.Key < nearest)
                {
                    nearest = pair.Key;
                    distance = square;
                }
            }
            return nearest;
        }

        private void UnderShade(int id, ShadeVisit visit, double elapsed, AttackTurns turns)
        {
            MobState it = MobsThere[id];
            int? nearest = ShareShade(visit, it, elapsed);
            visit.Empty = nearest == null ? visit.Empty + elapsed : 0;
            if (visit.Empty + ShadeEpsilon >= 8)
            {
                MobTakenAway(id);
                return;
            }
            if (visit.Turn != null && (it.Act != MobAct.Warns || !visit.Turn.Has(id)
                || it.X != it.FromX || it.Y != it.FromY))
            {
                visit.Release(id);
                if (it.Act == MobAct.Warns)
                    MobsThere.Set(id, it.Doing(MobAct.Goes, clock));
                return;
            }
            if (it.Act == MobAct.Warns)
            {
                if (clock + ShadeEpsilon < it.Since + it.Line.Warning)
                    return;
                Body beak = KindShade.Beak(it, world);
                visit.Release(id);
                visit.Strikes++;
                MobsThere.Set(id, it.Doing(MobAct.Rests, clock));
                foreach (var pair in guests)
                    if (pair.Value.Stands && pair.Value.Seen is Body body && beak.Height > 0
                        && body.Overlaps(beak.X - beak.Width / 2, beak.Y - beak.Height / 2,
                            beak.X + beak.Width / 2, beak.Y + beak.Height / 2))
                        Hurt(pair.Key, it.Line.Hit, HurtFrom.Mob);
                return;
            }
            if (it.Act == MobAct.Rests)
            {
                if (clock + ShadeEpsilon >= it.Since + it.Line.Rest)
                {
                    if (visit.Strikes == 3)
                        MobTakenAway(id);
                    else
                        MobsThere.Set(id, it.Doing(MobAct.Goes, clock));
                }
                return;
            }
            if (!nearest.HasValue)
                visit.WalkTo = null;
            if (!nearest.HasValue || visit.WalkTo.HasValue)
                FollowShade(id, it, visit, elapsed);
            visit.Under = nearest == null ? 0 : visit.Under + elapsed;
            if (nearest.HasValue && visit.Under + ShadeEpsilon >= 3 && turns.TryTake(id, nearest.Value))
            {
                visit.Turn = turns;
                visit.Under = 0;
                MobsThere.Set(id, MobsThere[id].Doing(MobAct.Warns, clock, MobsThere[id].X, MobsThere[id].Y - it.Line.Height / 2));
            }
        }

        private void FollowShade(int id, MobState it, ShadeVisit visit, double elapsed)
        {
            if (it.IsStuck(clock))
                return;
            visit.Steps += elapsed * TravelSpeed(id);
            if (visit.Steps + ShadeEpsilon < 1)
                return;
            Guest target = guests.Values.FirstOrDefault(g => g.Stands && g.Who.Id == visit.CalledBy);
            if (!(target?.Seen is Body body))
            {
                visit.Steps = 0;
                return;
            }
            while (visit.Steps + ShadeEpsilon >= 1)
            {
                visit.Steps--;
                Spot from = MobWalking.PlaceOf(it.Line, it.Room);
                // Cross to where the caller stood at landing. From then on follow only an empty shade.
                Spot next;
                if (visit.WalkTo is float x)
                {
                    if (Math.Abs(x - it.X) <= 0.5f)
                    {
                        visit.WalkTo = null;
                        break;
                    }
                    next = new Spot(from.X + Math.Sign(x - it.X), from.Y);
                    if (!MobWalking.CanStand(world, it.Line, next))
                    {
                        visit.WalkTo = null;
                        break;
                    }
                }
                else
                    next = MobWalking.Way(world, it.Line, from, body).Next;
                if (next == from || !KindShade.Fits(world, objects, next))
                {
                    visit.Steps = 0;
                    break;
                }
                Body here = it.Line.BodyAt(next);
                it = it.At(here.X, here.Y, here.X >= it.X);
                if (!visit.WalkTo.HasValue && KindShade.Covers(world, it, body))
                    break;
            }
            MobsThere.Set(id, it);
        }
    }
}
