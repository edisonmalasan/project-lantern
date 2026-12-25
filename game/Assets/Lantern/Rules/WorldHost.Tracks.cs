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
        }

        private readonly Dictionary<int, TrackPack> tracks = new Dictionary<int, TrackPack>();

        public void StepTracks(IReadOnlyList<SeenPlayer> players, AttackTurns turns) { }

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
            var family = new TrackPack();
            int[] ids = pack.Select(MobsThere.Add).ToArray();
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
