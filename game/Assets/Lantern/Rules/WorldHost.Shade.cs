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
            public Guid CalledBy;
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
            }
        }

        private Guest CallsShade(MobState bird)
        {
            Guest best = null;
            int number = 0;
            float distance = float.PositiveInfinity;
            foreach (var pair in guests)
            {
                Guest guest = pair.Value;
                if (!guest.Stands || !(guest.Seen is Body body) || !KindShade.Calls(world, bird, body, guest.Life))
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
            if (clock >= visit.Coming.Value + 8)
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
                visit.Steps += elapsed * KindShade.Flight;
            while (at != to && visit.Steps >= 1)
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
                visit.Steps = 0;
                it = it.Doing(MobAct.Goes, clock);
            }
            MobsThere.Set(id, it);
        }
    }
}
