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
            public readonly Dictionary<int, double> Fractions = new Dictionary<int, double>();
            public double? BlockedSince;
            public bool Pursuing;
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
                Fractions.Remove(id);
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
                    if (player.HasFallen || guests.TryGetValue(player.Id, out Guest guest) && !VisibleFrom(guest, body, it.X, it.Y)
                        || !MobSight.Sees(world, it.X, it.Y, body, it.Line.Sight))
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
            double elapsed = clock - pack.LastStep;
            pack.LastStep = clock;
            foreach (int id in pack.Members.ToArray())
            {
                MobState it = MobsThere[id];
                if (it.Act == MobAct.Rests && clock >= it.Since + it.Line.Rest)
                {
                    fires.Out(HitTarget.Mob(id));
                    MobsThere.Change(id, it.Under(it.Lasting.Burning(0, 0).Stuck(0)).Doing(MobAct.Hidden, clock));
                }
                if (MobsThere[id].Act == MobAct.Hidden)
                    SettlePrints(id);
                else if (MobsThere[id].Act is MobAct.Warns or MobAct.Rests && !IsSprung(id))
                    FallsAsABody(id, elapsed);
            }
            if (pack.Attacker != 0)
                FollowLeap(pack, players);
            if (!(NearestToPack(pack, players) is SeenPlayer target))
            {
                if (pack.Pursuing && pack.Attacker == 0)
                    WaitForGround(pack);
                return;
            }
            pack.Pursuing = true;
            bool waiting = pack.Members.Count == 1 && clock < Math.Max(pack.AloneSince, pack.LastWarning) + 6;
            bool ground = TrackLeap.OnLoose(world, target.Body);
            int chosen = 0;
            if (pack.Attacker == 0 && !waiting && ground)
                foreach (int id in pack.Members.OrderBy(id => id <= pack.Previous))
                    if (HasApproach(MobsThere[id], target.Body))
                    {
                        chosen = id;
                        break;
                    }
            if (pack.Attacker != 0 || chosen != 0 || waiting && ground || pack.Members.Any(id => MobsThere[id].Act is MobAct.Rests or MobAct.InJar or MobAct.Along))
                pack.BlockedSince = null;
            else if (WaitForGround(pack))
                return;
            for (int i = 0; i < pack.Members.Count; i++)
            {
                int id = pack.Members[i];
                MobState it = MobsThere[id];
                pack.Fractions.TryGetValue(id, out double fraction);
                fraction += elapsed * TravelSpeed(id);
                int steps = (int)Math.Floor(fraction + 1e-8);
                pack.Fractions[id] = fraction - steps;
                if (it.Act != MobAct.Hidden || !TrackLeap.OnLoose(world, it.Room))
                    continue;
                float offset = waiting ? (it.X < target.Body.X ? -10 : 10)
                    : (target.FacesRight ? 1 : -1) * (i == 0 ? 6 : i == 1 ? -6 : -8);
                float goal = target.Body.X + (chosen == id ? 0 : offset);
                for (int step = 0; step < steps && Math.Abs(goal - it.X) >= 1; step++)
                {
                    if (chosen == id && TrackLeap.CanStart(world, objects, it, target.Body))
                        break;
                    if (!(NextPrint(it, goal) is MobState next))
                        break;
                    it = next;
                }
                MobsThere.Set(id, it);
                if (id != chosen || !TrackLeap.CanStart(world, objects, it, target.Body))
                    continue;
                if (!turns.TryTake(id, target.Id))
                    continue;
                pack.Turns = turns;
                pack.Attacker = pack.Previous = id;
                pack.Target = target.Id;
                pack.LastWarning = clock;
                MobsThere.Set(id, it.At(it.X, it.Y, target.Body.X >= it.X)
                    .Doing(MobAct.Warns, clock, target.Body.X, target.Body.Y));
            }
        }

        private void SettlePrints(int id)
        {
            MobState it = MobsThere[id];
            float ground = TrackLeap.LiesAt(world, it.Room);
            if (it.Y > ground)
                MobsThere.Set(id, it.At(it.X, ground, it.FacesRight));
        }

        // Cut short by a wall it is still in the air, and its ground may be dug away under it.
        private void FallsAsABody(int id, double seconds)
        {
            MobState it = MobsThere[id];
            float lies = TrackLeap.LiesAt(world, it.Room);
            if (it.Y > lies)
                MobsThere.Set(id, it.At(it.X, (float)Math.Max(lies, it.Y - TrackLeap.FallSpeed * seconds), it.FacesRight));
        }

        private bool WaitForGround(TrackPack pack)
        {
            pack.BlockedSince ??= clock;
            if (clock < pack.BlockedSince.Value + 8)
                return false;
            foreach (int id in pack.Members.ToArray())
                MobTakenAway(id);
            return true;
        }

        // Look ahead without moving, so a blocked trail does not keep the other two waiting.
        private bool HasApproach(MobState it, Body target)
        {
            if (it.Act != MobAct.Hidden || !TrackLeap.OnLoose(world, it.Room))
                return false;
            while (true)
            {
                if (TrackLeap.CanStart(world, objects, it, target))
                    return true;
                if (Math.Abs(it.X - target.X) < 1 || !(NextPrint(it, target.X) is MobState next))
                    return false;
                it = next;
            }
        }

        private MobState? NextPrint(MobState it, float x)
        {
            bool right = x > it.X;
            Spot at = MobWalking.PlaceOf(it.Line, it.Room);
            if (!(SandGulp.Next(world, objects, it.Line, at, right) is Spot next))
                return null;
            Body body = it.Line.BodyAt(next);
            return it.At(body.X, body.Y, right);
        }

        private void FollowLeap(TrackPack pack, IReadOnlyList<SeenPlayer> players)
        {
            int id = pack.Attacker;
            MobState it = MobsThere[id];
            if (it.Act == MobAct.Warns)
            {
                if (clock < it.Since + it.Line.Warning)
                    return;
                if (it.AttackAim(clock) is (float x, float y))
                {
                    var shape = (LeapShape)it.Line.Attack;
                    float to = Math.Clamp(x, it.X - shape.Far, it.X + shape.Far);
                    float ground = TrackLeap.LiesAt(world, new Body(to, y, it.Line.Width, 0));
                    var end = new Body(to, ground + it.Line.Height / 2, it.Line.Width, it.Line.Height);
                    if (TrackLeap.CanStart(world, objects, it, end))
                    {
                        MobState leap = TrackLeap.Launch(it, end, clock);
                        pack.Leap = new TrackLeap(leap);
                        MobsThere.Set(id, leap);
                        return;
                    }
                }
                else foreach (SeenPlayer target in players)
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
            var bodies = new List<Body>();
            var lit = lamps.ToList();
            var pack = new List<MobState>();
            foreach (Spot at in places)
            {
                Body body = line.BodyAt(at);
                if (!SandGulp.StandsOnLoose(world, line, at)
                    || !MobSpawning.MayComeAt(world, body, players, near => ForSpawn(near).Concat(bodies), lit)
                    || there.Select(it => it.Room).Concat(bodies).Any(other => other.Overlaps(body.X - line.Width / 2, at.Y, body.X + line.Width / 2, at.Y + line.Height))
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
