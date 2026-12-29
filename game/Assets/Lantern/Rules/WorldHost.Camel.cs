using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private sealed class CamelFight
        {
            public readonly HashSet<Guid> Characters = new HashSet<Guid>();
            public int Left;
        }

        private readonly Dictionary<int, CamelFight> halves = new Dictionary<int, CamelFight>();

        // A cap belongs to one player. If either body is near them, it takes one place.
        public IEnumerable<Body> ForSpawn(Body player)
        {
            var counted = new HashSet<CamelFight>();
            foreach (int id in MobsThere.Ids)
            {
                // The Night's own things take nobody's place, and neither does its Postman.
                if (IsCrossTwin(id))
                    continue;
                if (id == nightPostman)
                    continue;
                Body body = MobsThere[id].Room;
                if (MobSpawning.IsNear(player, body) && (!halves.TryGetValue(id, out CamelFight fight) || counted.Add(fight)))
                    yield return body;
            }
        }

        private void RememberCamel(CamelFight fight, IEnumerable<int> players)
        {
            foreach (int player in players)
                if (WhoIs(player) is SavedCharacter who)
                    fight.Characters.Add(who.Id);
        }

        // Count defeats only. If either half went away alive, the fight cannot pay out.
        private bool LastHalf(int id, List<int> players)
        {
            if (!halves.TryGetValue(id, out CamelFight fight))
                return true;
            RememberCamel(fight, players);
            if (--fight.Left != 0)
                return false;
            players.Clear();
            players.AddRange(guests.Keys.Where(i => WhoIs(i) is SavedCharacter who && fight.Characters.Contains(who.Id)).OrderBy(i => i));
            return true;
        }

        // Retire the old number. A late blow, pull or effect on it cannot reach either half.
        private bool SplitCamel(int id)
        {
            MobState it = MobsThere[id];
            if (it.Kind != MobKind.PantomimeCamel || it.Form != MobForm.Whole || it.Health <= 0 || it.Health > it.Line.Health / 2)
                return false;

            var fight = new CamelFight();
            RememberCamel(fight, TakingPart.Of(id, clock));
            fires.Out(HitTarget.Mob(id));
            Remove(id, MobEnd.TakenAway);
            AddHalf(MobForm.Front, it.FacesRight, (it.Health + 1) / 2);
            if (it.Health > 1)
                AddHalf(MobForm.Back, !it.FacesRight, it.Health / 2);
            return true;

            void AddHalf(MobForm form, bool right, int health)
            {
                Mob line = it.Line.InForm(form);
                float x = it.X + (right ? 1 : -1) * (it.Line.Width - line.Width) / 2;
                float y = it.Y - (it.Line.Height - line.Height) / 2;
                var half = new MobState(it.Kind, x, y, right).InForm(form).With(health);
                halves.Add(MobsThere.Add(half.Doing(MobAct.Rests, clock)), fight);
                fight.Left++;
            }
        }

        private sealed class CamelTurn
        {
            public double Last, Steps;
            public AttackTurns Turns;
            public int Player;
            public double? Caught;
            public float Along;
        }

        private readonly Dictionary<int, CamelTurn> camels = new Dictionary<int, CamelTurn>();
        private const double CamelEpsilon = 0.000001;

        /// <summary>After Tick. One turn from the open mouth until the kick or escape.</summary>
        public void StepCamels(AttackTurns turns)
        {
            foreach (int id in MobsThere.Ids.Where(id => MobsThere[id].Kind == MobKind.PantomimeCamel).ToArray())
            {
                if (!MobsThere.Has(id))
                    continue;
                if (!camels.TryGetValue(id, out CamelTurn turn))
                    camels[id] = turn = new CamelTurn { Last = clock };
                double elapsed = clock - turn.Last;
                turn.Last = clock;
                MobState it = MobsThere[id];
                if (turn.Turns != null && (!turn.Turns.Has(id) || it.X != it.FromX || it.Y != it.FromY
                    || it.Act != MobAct.Warns && it.Act != MobAct.Noose && it.Act != MobAct.Tight && it.Act != MobAct.Kicks))
                {
                    StopCamel(id);
                    continue;
                }
                double age = clock - it.Since + CamelEpsilon;
                switch (it.Act)
                {
                    case MobAct.Blind:
                    case MobAct.Rests:
                        if (age >= (it.Act == MobAct.Blind ? Camel.BlindFor : it.Line.Rest))
                            MobsThere.Set(id, it.Doing(MobAct.Goes, clock));
                        break;
                    case MobAct.Warns:
                        if (age >= it.Line.Warning)
                        {
                            turn.Along = 0;
                            it = it.Doing(MobAct.Noose, it.Since + it.Line.Warning, it.AimX, it.AimY);
                            MobsThere.Set(id, it);
                            CastNoose(id, it, turn);
                        }
                        break;
                    case MobAct.Noose:
                        CastNoose(id, it, turn);
                        break;
                    case MobAct.Tight:
                        DrawIn(id, it, turn, age);
                        break;
                    case MobAct.Kicks:
                        if (age >= Camel.KickAfter)
                        {
                            int[] hit = InKick(it).ToArray();
                            StopCamel(id);
                            foreach (int player in hit)
                                Hurt(player, it.Line.Hit, HurtFrom.Mob);
                        }
                        break;
                    case MobAct.Goes:
                        if (it.Form == MobForm.Back)
                            RunBack(id, it, turn, turns, elapsed);
                        else
                            SeekCamel(id, it, turn, turns, elapsed);
                        break;
                }
            }
        }

        private void RunBack(int id, MobState it, CamelTurn turn, AttackTurns turns, double elapsed)
        {
            foreach (int player in InKick(it))
                if (turns.TryTake(id, player))
                {
                    turn.Turns = turns;
                    turn.Player = player;
                    MobsThere.Set(id, it.Doing(MobAct.Kicks, clock));
                    return;
                }
            if (it.IsStuck(clock))
                return;

            // Test the leading foot, including when the split left it between columns.
            int row = (int)Math.Round(it.Y - it.Line.Height / 2);
            float left = (float)elapsed * TravelSpeed(id);
            while (left > 0)
            {
                float step = Math.Min(left, 0.25f);
                int way = it.FacesRight ? 1 : -1;
                float next = it.X + way * step;
                int column = (int)Math.Floor(next + way * (it.Line.Width / 2 - CellCast.Hair));
                var at = new Spot(column, row);
                if (!MobWalking.CanStand(world, it.Line, at) || !CamelFits(it.Line, at))
                {
                    it = it.At(it.X, it.Y, !it.FacesRight);
                    break;
                }
                it = it.At(next, it.Y, it.FacesRight);
                left -= step;
            }
            MobsThere.Set(id, it);
        }

        private void SeekCamel(int id, MobState it, CamelTurn turn, AttackTurns turns, double elapsed)
        {
            Body? nearest = null;
            foreach (var pair in guests.Where(p => p.Value.Stands && p.Value.Seen.HasValue)
                .OrderBy(p => WeaponHost.Gap(p.Value.Seen.Value, it.X, it.Y)).ThenBy(p => p.Key))
            {
                Body body = pair.Value.Seen.Value;
                if (!VisibleFrom(pair.Value, body, it.X, it.Y) || !body.IsWithin(it.Line.Sight, it.X, it.Y))
                    continue;
                MobState facing = it.At(it.X, it.Y, body.X >= it.X);
                var mouth = Camel.Mouth(facing);
                if (Camel.Blocked(world, objects, mouth, (body.X, body.Y), 0) <= 1)
                    continue;
                nearest ??= body;
                if (!body.IsWithin(Camel.Range, mouth.X, mouth.Y) || !turns.TryTake(id, pair.Key))
                    continue;
                turn.Turns = turns;
                turn.Player = pair.Key;
                turn.Steps = 0;
                MobsThere.Set(id, facing.Doing(MobAct.Warns, clock, body.X, body.Y));
                return;
            }
            if (!(nearest is Body target) || it.IsStuck(clock))
                return;
            turn.Steps += elapsed * TravelSpeed(id);
            while (turn.Steps + CamelEpsilon >= 1)
            {
                turn.Steps--;
                Spot from = MobWalking.PlaceOf(it.Line, it.Room);
                Spot next = MobWalking.Way(world, it.Line, from, target).Next;
                if (next == from || !CamelFits(it.Line, next))
                {
                    turn.Steps = 0;
                    break;
                }
                Body at = it.Line.BodyAt(next);
                it = it.At(at.X, at.Y, at.X >= it.X);
            }
            MobsThere.Set(id, it);
        }

        private bool CamelFits(Mob line, Spot at)
        {
            for (int x = 0; x < line.Columns; x++)
                for (int y = 0; y < line.Rows; y++)
                    if (objects.IsShutDoor(new Spot(at.X + x, at.Y + y)))
                        return false;
            return true;
        }

        private void CastNoose(int id, MobState it, CamelTurn turn)
        {
            var mouth = Camel.Mouth(it);
            float dx = it.AimX - mouth.X, dy = it.AimY - mouth.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            float end = length == 0 ? 1 : Math.Min(1, (float)(clock - it.Since) * Camel.Flight / length);
            var from = (mouth.X + turn.Along * dx, mouth.Y + turn.Along * dy);
            var to = (mouth.X + end * dx, mouth.Y + end * dy);
            float first = Camel.Blocked(world, objects, from, to, 0.25f);
            int? caught = null;
            foreach (var pair in guests)
                if (pair.Value.Stands && pair.Value.Seen is Body seen)
                {
                    float at = Camel.First(seen, from, to, 0.25f);
                    if (at < first || at == first && pair.Key < caught)
                    {
                        caught = pair.Key;
                        first = at;
                    }
                }
            turn.Along = end;
            if (caught is int player)
            {
                turn.Player = player;
                turn.Caught = clock;
                Body body = guests[player].Seen.Value;
                MobsThere.Set(id, it.Doing(MobAct.Tight, clock, body.X, body.Y));
            }
            else if (first <= 1 || end >= 1)
                StopCamel(id);
        }

        private void DrawIn(int id, MobState it, CamelTurn turn, double age)
        {
            var mouth = Camel.Mouth(it);
            if (!guests.TryGetValue(turn.Player, out Guest guest) || !guest.Stands || !(guest.Seen is Body body)
                || !body.IsWithin(it.Line.Sight, mouth.X, mouth.Y)
                || Camel.Blocked(world, objects, mouth, (body.X, body.Y), 0) <= 1)
            {
                StopCamel(id);
                return;
            }
            if (age < Camel.TightFor && !body.IsWithin(Camel.Stop + CellCast.Hair, mouth.X, mouth.Y))
                return;
            if (it.Form != MobForm.Front && InKick(it).Any())
            {
                EndNoose(id, turn);
                MobsThere.Set(id, it.Doing(MobAct.Kicks, clock));
            }
            else
                StopCamel(id);
        }

        private IEnumerable<int> InKick(MobState it)
        {
            Body left = Camel.Kick(it, world, objects, false), right = Camel.Kick(it, world, objects, true);
            foreach (var pair in guests)
                if (pair.Value.Stands && pair.Value.Seen is Body body && (Hits(left, body) || Hits(right, body)))
                    yield return pair.Key;

            static bool Hits(Body strip, Body player) => strip.Width > 0 && player.Overlaps(strip.X - strip.Width / 2,
                strip.Y - strip.Height / 2, strip.X + strip.Width / 2, strip.Y + strip.Height / 2);
        }

        private void StopCamel(int id, MobAct next = MobAct.Rests)
        {
            ReleaseCamel(id);
            MobsThere.Set(id, MobsThere[id].Doing(next, clock));
        }

        private void ReleaseCamel(int id)
        {
            if (!camels.TryGetValue(id, out CamelTurn turn))
                return;
            EndNoose(id, turn);
            turn.Turns?.Give(id);
            turn.Turns = null;
        }

        private void EndNoose(int id, CamelTurn turn)
        {
            if (turn.Caught is not double since)
                return;
            turn.Caught = null;
            foreach (Guest guest in Everybody())
                if (guest.Mobs.ContainsKey(id))
                    TellNoose(guest, id, turn.Player, since, false);
        }

        private static void TellNoose(Guest guest, int id, int player, double since, bool start) =>
            guest.Send(Messages.Write(MessageKind.Noose, writer =>
            {
                writer.Write(id);
                writer.Write(player);
                writer.Write(since);
                writer.Write(start);
            }));

        // Only who is caught ends it. A loop on its way or a kick is for whoever else is there.
        private void LeaveCamels(int player)
        {
            foreach (var pair in camels.Where(p => p.Value.Caught != null && p.Value.Player == player).ToArray())
                StopCamel(pair.Key);
        }

        private void EscapeNoose(Asked asked, int id, double since)
        {
            bool caught = camels.TryGetValue(id, out CamelTurn turn) && turn.Player == asked.Player && turn.Caught == since;
            if (caught)
                StopCamel(id);
            Finish(asked, caught ? Refusal.None : Refusal.NothingThere);
        }

        // Validate the actual line, not its bounding rectangle. A cut spends the blow without lighting or hurting anyone.
        private HitAnswer CutNoose(Asked asked, WeaponHit hit)
        {
            int id = hit.Target.Number;
            if (!camels.TryGetValue(id, out CamelTurn turn) || turn.Caught == null || turn.Player == asked.Player
                || !(guests[turn.Player].Seen is Body body) || hit.Time < turn.Caught)
                return new HitAnswer(HitRefusal.NothingThere);
            var mouth = Camel.Mouth(MobsThere[id]);
            if (!body.IsWithin(MobsThere[id].Line.Sight, mouth.X, mouth.Y))
                return new HitAnswer(HitRefusal.TooFar);
            Body? end = Weapons.EndOf(asked.Player, hit.Use, WhereIs);
            Blow? blow = Weapons.BlowOf(asked.Player, hit.Use);
            float dx = body.X - mouth.X, dy = body.Y - mouth.Y;
            int count = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) / 0.15));
            for (int i = 0; i <= count; i++)
            {
                var knot = new Body(mouth.X + dx * i / count, mouth.Y + dy * i / count, 0.3f, 0.3f);
                if (blow is Blow kick && kick.Weapon == ItemKind.OtherBoot && !OtherBoot.IsInView(world, objects, kick, knot))
                    continue;
                HitAnswer answer = Weapons.Hit(asked.Player, hit, knot, world, clock, EnemyOf(hit.Target), objects, end);
                if (answer.Refusal == HitRefusal.TooFar)
                    continue;
                if (answer.Refusal != HitRefusal.None)
                    return answer;
                StopCamel(id);
                return new HitAnswer(HitRefusal.None);
            }
            return new HitAnswer(HitRefusal.TooFar);
        }
    }
}
