using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private sealed class TrackPack
        {
            public int Beaten;
            public readonly HashSet<Guid> Participants = new HashSet<Guid>();
            public readonly List<int> Members = new List<int>();
            public int Attacker, Target, Previous;
            public AttackTurns Turns;
            public double LastWarning, AloneSince, LastStep;
            public TrackLeap Leap;
            public double Flown;

            public void Release()
            {
                Turns?.Give(Attacker);
                Turns = null;
                Attacker = 0;
                Leap = null;
                Flown = 0;
            }

            public void Gone(int id, double now)
            {
                if (Attacker == id)
                    Release();
                Members.Remove(id);
                if (Members.Count == 1)
                    AloneSince = now;
            }
        }

        private readonly Dictionary<int, TrackPack> tracks = new Dictionary<int, TrackPack>();

        /// <summary>Once after Tick, with the same turns as the other Mobs. Players include those who have fallen.</summary>
        public void StepTracks(IReadOnlyList<SeenPlayer> players, AttackTurns turns)
        {
            foreach (TrackPack pack in tracks.Values.Distinct().ToList())
                StepPack(pack, players, turns);
        }

        private SeenPlayer? NearestToPack(TrackPack pack, IReadOnlyList<SeenPlayer> players)
        {
            SeenPlayer? nearest = null;
            float best = float.PositiveInfinity;
            foreach (int id in pack.Members)
            {
                MobState it = MobsThere[id];
                foreach (SeenPlayer player in players)
                {
                    Body body = player.Body;
                    if (player.HasFallen || !MobSight.Sees(world, it.X, it.Y, body, it.Line.Sight))
                        continue;
                    float dx = body.X - it.X, dy = body.Y - it.Y;
                    float square = dx * dx + dy * dy;
                    if (square < best || square == best && player.Id < nearest.Value.Id)
                    {
                        nearest = player;
                        best = square;
                    }
                }
            }
            return nearest;
        }

        private void StepPack(TrackPack pack, IReadOnlyList<SeenPlayer> players, AttackTurns turns)
        {
            pack.LastStep = clock;
            foreach (int id in pack.Members)
            {
                MobState it = MobsThere[id];
                if (it.Act != MobAct.Rests || clock < it.Since + it.Line.Rest)
                    continue;
                fires.Out(HitTarget.Mob(id));
                MobsThere.Change(id, it.Under(default).Doing(MobAct.Hidden, clock));
            }
            if (pack.Attacker != 0)
            {
                FollowLeap(pack, players);
                return;
            }
            if (!(NearestToPack(pack, players) is SeenPlayer target))
                return;
            foreach (int id in pack.Members.OrderBy(id => id <= pack.Previous))
            {
                MobState it = MobsThere[id];
                if (it.Act != MobAct.Hidden || !TrackLeap.CanStart(world, objects, it, target.Body))
                    continue;
                if (!turns.TryTake(id, target.Id))
                    return;
                pack.Turns = turns;
                pack.Attacker = pack.Previous = id;
                pack.Target = target.Id;
                pack.LastWarning = clock;
                MobsThere.Set(id, it.At(it.X, it.Y, target.Body.X >= it.X)
                    .Doing(MobAct.Warns, clock, target.Body.X, target.Body.Y));
                return;
            }
        }

        private void FollowLeap(TrackPack pack, IReadOnlyList<SeenPlayer> players)
        {
            int id = pack.Attacker;
            MobState it = MobsThere[id];
            if (it.Act == MobAct.Warns)
            {
                if (clock < it.Since + it.Line.Warning)
                    return;
                foreach (SeenPlayer target in players)
                    if (target.Id == pack.Target && !target.HasFallen && TrackLeap.CanStart(world, objects, it, target.Body))
                    {
                        MobState leap = TrackLeap.Launch(it, target.Body, clock);
                        pack.Leap = new TrackLeap(leap);
                        MobsThere.Set(id, leap);
                        return;
                    }
            }
            else if (it.Act == MobAct.Strikes)
            {
                double until = Math.Min(clock - it.Since, pack.Leap.Seconds);
                pack.Flown = pack.Leap.ClearUntil(world, objects, pack.Flown, until);
                Body here = pack.Leap.At(pack.Flown);
                it = it.At(here.X, here.Y, it.FacesRight);
                if (pack.Flown == until && until < pack.Leap.Seconds)
                {
                    MobsThere.Set(id, it);
                    return;
                }
            }
            pack.Release();
            if (it.Act == MobAct.Warns || it.Act == MobAct.Strikes)
                MobsThere.Set(id, it.Doing(MobAct.Rests, clock));
        }

        // Check all three before giving any of them a number. Each takes one place under every nearby cap.
        public IReadOnlyList<int> TryTracks(IReadOnlyList<Spot> places, IReadOnlyList<PlayerThere> players,
            IEnumerable<Spot> lamps)
        {
            if (places.Count != 3)
                return Array.Empty<int>();
            Mob line = Mob.Of(MobKind.NobodysTracks);
            var there = MobsThere.Ids.Select(id => MobsThere[id]).ToList();
            var bodies = there.Select(it => it.Room).ToList();
            var lit = lamps.ToList();
            var pack = new List<MobState>();
            foreach (Spot at in places)
            {
                Body body = line.BodyAt(at);
                if (!SandGulp.StandsOnLoose(world, line, at)
                    || !MobSpawning.MayComeAt(world, body, players, bodies, lit)
                    || bodies.Any(other => other.Overlaps(body.X - line.Width / 2, at.Y, body.X + line.Width / 2, at.Y + line.Height))
                    || players.Any(player => MobSpawning.IsNear(player.Body, body)
                        && there.Any(it => it.Kind == line.Kind && MobSpawning.IsNear(player.Body, it.Room))))
                    return Array.Empty<int>();
                bodies.Add(body);
                pack.Add(new MobState(line.Kind, body.X, body.Y, true).Doing(MobAct.Hidden, clock));
            }
            var family = new TrackPack { LastStep = clock };
            int[] ids = pack.Select(MobsThere.Add).ToArray();
            family.Members.AddRange(ids);
            foreach (int id in ids)
                tracks.Add(id, family);
            return ids;
        }

        // Count defeats, not departures. A new Guest can take an old number but never their reward.
        private bool LastTrack(int mob, IEnumerable<int> players, out List<int> earlier)
        {
            earlier = new List<int>();
            if (!tracks.TryGetValue(mob, out TrackPack pack))
                return false;
            foreach (int player in players)
                if (WhoIs(player) is SavedCharacter who)
                    pack.Participants.Add(who.Id);
            if (++pack.Beaten != 3)
                return false;
            earlier.AddRange(guests.Keys.Where(id => WhoIs(id) is SavedCharacter who && pack.Participants.Contains(who.Id))
                .Except(players).OrderBy(id => id));
            return true;
        }
    }
}
