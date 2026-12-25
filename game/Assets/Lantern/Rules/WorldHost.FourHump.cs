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
            caravans.Add(id, new FourHump(centre, water, time));
            return id;
        }

        private void IntoADune(int id)
        {
            MobsThere.Set(id, MobsThere[id].Doing(MobAct.Thing, clock));
            MobTakenAway(id);
        }

        private void TryEncounter(MobState it, WorldClock time)
        {
            // Four-Hump already occupies the rare place, so this is always an ordinary draw.
            var here = new LandHere(LandKind.SingingDunes);
            MobKind kind = MobLists.Real.Draw(here, MobTime.Day, Weather.None, 0, new[] { it.Kind }, Rolls, time.Time);
            if (kind == MobKind.None)
                return;
            Mob line = Mob.Of(kind);
            int x = (int)it.X + (it.FacesRight ? 19 : -19);
            int y = FourHump.Surface(world, x);
            var at = new Spot(x, y);
            if (y < 0 || !world.Contains(at) || LandTable.Real.At(world, objects, at).Land != here.Land)
                return;
            var players = Everybody().Where(g => g.Seen.HasValue).Select(g =>
                new PlayerThere(g.Seen.Value, time.SurfacePlace, !g.Stands || g.Still.HasStoodStill, time.Dimness)).ToArray();
            var lit = WarmLamps.Select(l => new Spot((int)l.X, (int)l.Y));
            var alike = MobsThere.Ids.Where(id => MobsThere[id].Kind == kind).Select(id => MobsThere[id].Room);
            if (!MobSpawning.MayAppear(world, line, at, players, ForSpawn, lit, alike) || KeepsMobsOut(line.BodyAt(at)))
                return;
            Body body = line.BodyAt(at);
            MobsThere.Add(new MobState(kind, body.X, body.Y, !it.FacesRight));
        }

        private bool Threatened(Body body)
        {
            foreach (int id in MobsThere.Ids)
            {
                MobState mob = MobsThere[id];
                // Only what a player could see and what could hurt somebody now. A wound pot's line hits for nothing.
                if (mob.Line.IsLeftAlone || mob.Line.Hit == 0 || BodyOf(mob) == null
                    || mob.Act is MobAct.InJar or MobAct.OnWall or MobAct.Along)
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
                FourHump trip = pair.Value;
                double end = trip.Elapsed + passed;
                while (trip.Elapsed < end)
                {
                    double encounter = trip.Encounter;
                    double until = end + 1e-8 >= encounter ? encounter : end;
                    double left = until - trip.Elapsed;
                    FourHump.Result result = trip.Walk(world, ref left, MobsThere[id], Threatened, out MobState next);
                    trip.Elapsed = until;
                    MobsThere.Set(id, next);
                    if (result == FourHump.Result.Dune)
                        IntoADune(id);
                    else if (result == FourHump.Result.Water)
                        AtWater(id, next, trip.Destination, end - until + left);
                    else if (until == encounter)
                        TryEncounter(next, trip.Time);
                    if (result != FourHump.Result.Walking)
                        break;
                }
            }
        }
    }
}
