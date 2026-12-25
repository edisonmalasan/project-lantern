using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Sand Gulp runs apart when it is hit, and builds itself up again: docs/sandbox/first-lands-mobs.md.
    public sealed partial class WorldHost
    {
        private sealed class Sand
        {
            /// <summary>When it last ran apart.</summary>
            public double Since;
            /// <summary>Null when it has come to where it builds itself up.</summary>
            public SandFlag Flag;
            /// <summary>How it goes along; what is said of it meanwhile does not count.</summary>
            public MobState AsFlag;
            /// <summary>When it began to build itself up; null before and after.</summary>
            public double? BuildsSince;
        }

        // For each that has run apart.
        private readonly Dictionary<int, Sand> sands = new Dictionary<int, Sand>();

        /// <summary>
        /// A hit has made this Sand Gulp run apart (MobAct.Flag): its attack and its hop are over, and that hit does not push
        /// it. Until MobBuildsUp the Host moves it, whatever is said of it.
        /// </summary>
        public event Action<int> MobRunsApart;

        /// <summary>
        /// It is here now and builds itself up (MobAct.BuildsUp). Move it only if it falls, is pushed or pulled; it does
        /// nothing else, and the Host keeps that act until MobIsWhole.
        /// </summary>
        public event Action<int> MobBuildsUp;

        /// <summary>It is itself again, and need not rest: its next warning may begin at once.</summary>
        public event Action<int> MobIsWhole;

        // it: after the blow that came from this column. Null if that does not make it run apart.
        private MobState? RunsApart(int mob, MobState it, int damage, float? from)
        {
            if (it.Kind != MobKind.SandGulp || damage <= 0 || it.Health == 0 || it.IsStuck(clock)
                || it.Act == MobAct.OnWall || it.Act == MobAct.Strikes || it.Act == MobAct.Hops
                || sands.TryGetValue(mob, out Sand last) && clock < last.Since + SandGulp.Again)
                return null;
            Spot at = MobWalking.PlaceOf(it.Line, it.Room);
            if (!SandGulp.StandsOnLoose(world, it.Line, at))
                return null;
            var flag = new SandFlag(it.Line, at, from is float x && x != it.X ? x < it.X : it.FacesRight, clock);
            Spot end = flag.Ends(world, objects);
            var sand = sands[mob] = new Sand { Since = clock };
            if (end == at)
            {
                sand.BuildsSince = clock;
                return it.Doing(MobAct.BuildsUp, clock);
            }
            Body there = it.Line.BodyAt(end);
            sand.Flag = flag;
            sand.AsFlag = it.Doing(MobAct.Flag, clock, there.X, there.Y);
            return sand.AsFlag;
        }

        private void TellItRunsApart(int mob)
        {
            if (sands[mob].Flag != null)
                PutOut(HitTarget.Mob(mob));
            MobRunsApart?.Invoke(mob);
            // Whoever heard of it may have taken it away.
            if (sands.TryGetValue(mob, out Sand sand) && sand.BuildsSince != null)
                MobBuildsUp?.Invoke(mob);
        }

        // By the blow of this moment, which then does no more to it.
        private bool HasJustRunApart(int mob) => sands.TryGetValue(mob, out Sand sand) && sand.Since == clock;

        private void TendSand()
        {
            foreach (int mob in sands.Keys.ToList())
                // Whoever heard of another may have taken it away.
                if (sands.TryGetValue(mob, out Sand sand))
                {
                    if (sand.Flag != null)
                        FlagGoes(mob, sand);
                    else if (sand.BuildsSince is double since)
                        BuildsUp(mob, sand, since);
                }
        }

        private void FlagGoes(int mob, Sand sand)
        {
            sand.Flag.Step(world, objects, clock);
            Body body = sand.Flag.Body;
            MobState it = sand.AsFlag.At(body.X, body.Y, sand.AsFlag.FacesRight);
            if (!sand.Flag.IsOver)
            {
                MobsThere.Set(mob, it);
                return;
            }
            sand.Flag = null;
            sand.BuildsSince = clock;
            MobsThere.Set(mob, it.Doing(MobAct.BuildsUp, clock));
            MobBuildsUp?.Invoke(mob);
        }

        private void BuildsUp(int mob, Sand sand, double since)
        {
            if (clock < since + SandGulp.Builds)
            {
                MobsThere.Set(mob, MobsThere[mob].Doing(MobAct.BuildsUp, since));
                return;
            }
            sand.BuildsSince = null;
            MobsThere.Set(mob, MobsThere[mob].Doing(MobAct.Goes, clock));
            MobIsWhole?.Invoke(mob);
        }
    }
}
