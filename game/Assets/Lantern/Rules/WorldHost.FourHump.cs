using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly Dictionary<int, FourHump> caravans = new Dictionary<int, FourHump>();

        /// <summary>After the rare draw. As for MobSpawning, at is the lower left. Zero means no trip.</summary>
        public int TryFourHump(Spot at, IReadOnlyList<PlayerThere> players, IEnumerable<Spot> lamps, WorldClock time)
        {
            Mob line = Mob.Of(MobKind.FourHump);
            var centre = new Spot(at.X + 2, at.Y);
            if (time.IsDim || !LandTable.IsSurface(world, centre)
                || LandTable.Real.At(world, objects, centre).Land != LandKind.SingingDunes
                || !MobSpawning.MayAppear(world, line, at, players, ForSpawn, lamps)
                || !(FourHump.Water(world, objects, plan, centre) is Spot water))
                return 0;
            Body body = line.BodyAt(at);
            int id = MobsThere.Add(new MobState(line.Kind, body.X, body.Y, water.X > centre.X)
                .Doing(MobAct.Goes, clock, water.X + 0.5f, water.Y + line.Height / 2));
            caravans.Add(id, new FourHump(centre, water));
            return id;
        }

        private bool Threatened(Body body)
        {
            foreach (int id in MobsThere.Ids)
            {
                MobState mob = MobsThere[id];
                if (mob.Line.IsLeftAlone || mob.Line.Hit == 0 || mob.Act == MobAct.Thing || mob.Act == MobAct.InJar)
                    continue;
                float dx = Math.Max(0, Math.Abs(body.X - mob.X) - (body.Width + mob.Line.Width) / 2);
                float dy = Math.Max(0, Math.Abs(body.Y - mob.Y) - (body.Height + mob.Line.Height) / 2);
                if (dx * dx + dy * dy <= 9)
                    return true;
            }
            return false;
        }

        private void StepCaravans(double passed)
        {
            if (caravans.Count == 0)
                return;
            foreach (var pair in caravans.ToArray())
            {
                int id = pair.Key;
                MobState it = MobsThere[id];
                FourHump.Result result = pair.Value.Walk(world, passed, it, Threatened, out MobState next);
                if (result == FourHump.Result.Walking)
                    MobsThere.Set(id, next);
                else
                    MobTakenAway(id);
            }
        }
    }
}
