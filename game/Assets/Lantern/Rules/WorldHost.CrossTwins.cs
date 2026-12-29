using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Boots and umbrellas of the Night that turned cross: the Host moves these Mobs, and beating one calms it (#98, slice 2R-4).
    public sealed partial class WorldHost
    {
        /// <summary>So long after it turned cross no warning of its begins.</summary>
        private const double CrossQuiet = 2;
        private const double CrossRounding = 1e-6;

        private sealed class CrossFight
        {
            public int Twin, Target;
            public double? Last, QuietUntil;
            public AttackTurns Turns;
            public Hopping Hops;
            // Where this code left it. If it is elsewhere, something moved it.
            public (float X, float Y) At;

            public void Release(int mob)
            {
                Turns?.Give(mob);
                Turns = null;
            }
        }

        // By their number as Mobs.
        private readonly Dictionary<int, CrossFight> crossTwins = new Dictionary<int, CrossFight>();

        /// <summary>
        /// A Cross Boot is beaten for the first time in this Night, by these players, Ghosts too. Each of them has had their one
        /// chance of The Other Boot (MobDrops.CalmedBoot), and has heard of it.
        /// </summary>
        public event Action<IReadOnlyList<int>> CrossBootCalmed;

        /// <summary>Whether this Mob is a lost thing of the Night. The Host moves it, and nobody takes it away.</summary>
        public bool IsCrossTwin(int mob) => crossTwins.ContainsKey(mob);

        // Every cross one is a Mob, and no other. Whatever ended a cross one, it leaves nothing.
        private void TendCross()
        {
            foreach (int mob in crossTwins.Keys.Where(mob => !night.IsCross(crossTwins[mob].Twin)).ToList())
                Remove(mob, MobEnd.TakenAway);
            foreach ((int twin, LostThingKind kind, float x, float y, bool facesRight) in night.CrossWithoutMob())
            {
                MobKind mobKind = kind == LostThingKind.Boot ? MobKind.CrossBoot : MobKind.CrossUmbrella;
                (float X, float Y) at = InPlot(x, y);
                int mob = MobsThere.Add(new MobState(mobKind, at.X, at.Y, facesRight).Doing(MobAct.Goes, clock));
                crossTwins.Add(mob, new CrossFight { Twin = twin, At = at });
                night.IsMob(twin, mob);
            }
        }

        private void CrossGone(int mob)
        {
            if (crossTwins.Remove(mob, out CrossFight fight))
                fight.Release(mob);
        }

        // The night's own record of where they are, for its places and its file.
        private void FollowCross()
        {
            foreach (KeyValuePair<int, CrossFight> one in crossTwins)
                if (night.IsCross(one.Value.Twin))
                    night.CrossIsAt(one.Value.Twin, MobsThere[one.Key].X, MobsThere[one.Key].Y, MobsThere[one.Key].FacesRight);
        }

        // Instead of MobBeaten: no coins, at most The Other Boot, and the same lost thing lies there. False if this is no lost thing.
        private bool Calms(int mob, IEnumerable<int> takingPart, Rolls rolls, Func<int, int> luck, bool byHelper)
        {
            if (!crossTwins.TryGetValue(mob, out CrossFight fight))
                return false;
            MobState it = MobsThere[mob];
            List<int> players = takingPart.Distinct().Where(player => WhoIs(player) != null).OrderBy(player => player).ToList();
            bool gives = !LeavesCoinsOnly(it, byHelper);
            bool isFirst = night.Calms(fight.Twin, it.X, stallPlot.Value, clock);
            Remove(mob, MobEnd.TakenAway);
            isNightTouched = true;
            bool isChance = isFirst && gives && it.Kind == MobKind.CrossBoot;
            foreach (int player in players)
            {
                Guest guest = guests[player];
                bool isNew = guest.Who.Met.Add(it.Kind);
                if (isChance)
                    MayWinABoot(mob, guest, rolls, luck(player));
                else if (isNew)
                    TellCharacter(guest);
            }
            if (isChance && players.Count > 0)
                CrossBootCalmed?.Invoke(players);
            return true;
        }

        // A miss is told with the character, and is no find.
        private static void MayWinABoot(int mob, Guest guest, Rolls rolls, int luck)
        {
            Loot loot = Loot.Roll(new[] { MobDrops.CalmedBoot }, guest.Who.Finds.BadLuck, rolls, luck);
            Takes(guest, loot);
            if (loot.Things.Count > 0)
                guest.Send(Messages.Write(MessageKind.Got, writer =>
                {
                    writer.Write(mob);
                    Messages.Write(writer, loot);
                }));
        }

        // Its lace is caught in the warning: it trips, and kicks nobody.
        private void Trips(int mob)
        {
            if (!crossTwins.TryGetValue(mob, out CrossFight fight) || MobsThere[mob].Kind != MobKind.CrossBoot || MobsThere[mob].Act != MobAct.Warns)
                return;
            fight.Release(mob);
            MobsThere.Set(mob, MobsThere[mob].Doing(MobAct.Rests, clock));
        }

        /// <summary>
        /// Moves the cross lost things. Once after each Tick, with the same turns as the other Mobs. The Host already knows who
        /// stands where.
        /// </summary>
        public void StepCross(AttackTurns turns)
        {
            foreach (int mob in crossTwins.Keys.ToList())
            {
                CrossFight fight = crossTwins[mob];
                double elapsed = clock - (fight.Last ?? clock);
                fight.Last = clock;
                fight.QuietUntil ??= clock + CrossQuiet;
                MobState it = MobsThere[mob];
                if (it.Act != MobAct.Warns && it.Act != MobAct.Strikes)
                    fight.Release(mob);
                // The Host keeps it as it is, in a jar, on a wall or in a snowball, or a spring moves it.
                if (IsSprung(mob) || it.Act is not (MobAct.Goes or MobAct.Hops or MobAct.Warns or MobAct.Strikes or MobAct.Rests))
                {
                    fight.Hops = null;
                    continue;
                }
                (float X, float Y) at = InPlot(it.X, it.Y);
                bool isMoved = at != fight.At;
                it = it.At(at.X, at.Y, it.FacesRight);
                it = it.Kind == MobKind.CrossBoot ? StepBoot(mob, fight, it, turns, elapsed, isMoved) : StepUmbrella(mob, fight, it, turns, elapsed);
                fight.At = (it.X, it.Y);
                MobsThere.Set(mob, it);
            }
        }

        private MobState StepBoot(int mob, CrossFight fight, MobState it, AttackTurns turns, double elapsed, bool isMoved)
        {
            if (it.Act == MobAct.Goes || it.Act == MobAct.Hops)
                return HopsAbout(mob, fight, it, turns, elapsed, isMoved);
            fight.Hops = null;
            it = Sinks(it, WorldNight.FloorOf(stallPlot.Value), TrackLeap.FallSpeed, elapsed);
            if (it.Act == MobAct.Warns && IsOver(it, it.Line.Warning))
                return it.Doing(MobAct.Strikes, clock, it.AimX, it.AimY);
            if (it.Act == MobAct.Strikes && IsOver(it, it.Line.Attack.LastsFor))
            {
                fight.Release(mob);
                return it.Doing(MobAct.Rests, clock);
            }
            return it.Act == MobAct.Rests && IsOver(it, it.Line.Rest) ? it.Doing(MobAct.Goes, clock) : it;
        }

        private MobState HopsAbout(int mob, CrossFight fight, MobState it, AttackTurns turns, double elapsed, bool isMoved)
        {
            Area plot = stallPlot.Value;
            if (fight.Hops == null)
                fight.Hops = new Hopping(it.Line, MobWalking.PlaceOf(it.Line, it.Room));
            else if (isMoved)
                fight.Hops.Put(MobWalking.PlaceOf(it.Line, it.Room));
            HopStep step = fight.Hops.Passes(world, elapsed, HoldersOf(ThreadEnd.OnMob(mob)).Count > 0);
            it = it.At(fight.Hops.Body.X, fight.Hops.Body.Y, it.FacesRight);
            if (it.Act == MobAct.Hops && (step != HopStep.Nothing || isMoved))
                it = it.Doing(MobAct.Goes, clock);
            if (!fight.Hops.IsReady)
                return it;
            Spot at = fight.Hops.At;
            var to = new Spot(at.X, plot.Y + 1);
            if (at == to)
            {
                if (!(NearestInPlot(it) is (int target, Body player)))
                    return it;
                bool right = player.X == it.X ? it.FacesRight : player.X > it.X;
                it = it.At(it.X, it.Y, right);
                if (CrossBoot.Reaches(it.Room, right, player))
                    return Warns(mob, fight, it, turns, target, it.X + (right ? CrossBoot.KickFar : -CrossBoot.KickFar), it.Y);
                int far = Math.Min(it.Line.Hop.Far, (int)Math.Abs(player.X - it.X));
                to = new Spot(Math.Max(plot.X, Math.Min(plot.Right, at.X + (right ? far : -far))), at.Y);
            }
            if (it.IsStuck(clock) || !fight.Hops.Start(world, to))
                return it;
            Body aim = it.Line.BodyAt(to);
            return it.Doing(MobAct.Hops, clock, aim.X, aim.Y);
        }

        private MobState StepUmbrella(int mob, CrossFight fight, MobState it, AttackTurns turns, double elapsed)
        {
            Area plot = stallPlot.Value;
            switch (it.Act)
            {
                case MobAct.Warns:
                    if (!IsOver(it, it.Line.Warning))
                        return it;
                    if (!(InPlot(fight.Target) is Body there))
                    {
                        fight.Release(mob);
                        return it.Doing(MobAct.Goes, clock);
                    }
                    (float x, float y) = CrossUmbrella.End(it.Room, there, it.Line.AttackFar, plot);
                    return it.At(it.X, it.Y, x == it.X ? it.FacesRight : x > it.X).Doing(MobAct.Strikes, clock, x, y);
                case MobAct.Strikes:
                    Body now = CrossUmbrella.At(it, clock);
                    it = it.At(now.X, now.Y, it.FacesRight);
                    if (!IsOver(it, CrossUmbrella.Lasts(it)))
                        return it;
                    fight.Release(mob);
                    return it.Doing(MobAct.Rests, clock);
                case MobAct.Rests:
                    it = Sinks(it, WorldNight.FloorOf(plot), TrackLeap.FallSpeed, elapsed);
                    return IsOver(it, it.Line.Rest) ? it.Doing(MobAct.Goes, clock) : it;
            }
            if (it.IsStuck(clock))
                return it;
            float height = plot.Y + WorldNight.UmbrellaYOffset, step = it.Line.Speed * (float)elapsed;
            bool isUp = Math.Abs(it.Y - height) <= step + 0.001f;
            it = it.At(it.X, isUp ? height : it.Y + Math.Sign(height - it.Y) * step, it.FacesRight);
            if (!(NearestInPlot(it) is (int target, Body player)))
                return it;
            bool right = player.X == it.X ? it.FacesRight : player.X > it.X;
            it = it.At(it.X, it.Y, right);
            if (player.IsWithin(it.Line.AttackFar, it.X, it.Y))
                return isUp ? Warns(mob, fight, it, turns, target, player.X, player.Y) : it;
            return it.At(InPlot(it.X + (right ? step : -step), it.Y).X, it.Y, right);
        }

        private MobState Warns(int mob, CrossFight fight, MobState it, AttackTurns turns, int target, float aimX, float aimY)
        {
            if (clock < fight.QuietUntil - CrossRounding || !turns.TryTake(mob, target))
                return it;
            fight.Turns = turns;
            fight.Target = target;
            return it.Doing(MobAct.Warns, clock, aimX, aimY);
        }

        private bool IsOver(MobState it, double lasts) => clock >= it.Since + lasts - CrossRounding;

        private static MobState Sinks(MobState it, float to, float speed, double elapsed) =>
            it.Y > to ? it.At(it.X, (float)Math.Max(to, it.Y - speed * elapsed), it.FacesRight) : it;

        private (float X, float Y) InPlot(float x, float y)
        {
            Area plot = stallPlot.Value;
            return (Math.Max(WorldNight.LeftOf(plot), Math.Min(WorldNight.RightOf(plot), x)),
                Math.Max(WorldNight.FloorOf(plot), Math.Min(WorldNight.TopOf(plot), y)));
        }

        // Where this player stands, if it is in the plot.
        private Body? InPlot(int player) => guests.TryGetValue(player, out Guest guest) && guest.Stands && guest.Seen is Body seen
            && stallPlot.Value.Contains(new Spot((int)Math.Floor(seen.X), (int)Math.Floor(seen.Y))) ? seen : (Body?)null;

        private (int Player, Body Body)? NearestInPlot(MobState it)
        {
            (int, Body)? nearest = null;
            float best = it.Line.Sight * it.Line.Sight;
            foreach (int player in guests.Keys.OrderBy(player => player))
                if (InPlot(player) is Body body && VisibleFrom(guests[player], body, it.X, it.Y))
                {
                    float across = body.X - it.X, up = body.Y - it.Y, away = across * across + up * up;
                    if (away > best || nearest != null && away == best)
                        continue;
                    nearest = (player, body);
                    best = away;
                }
            return nearest;
        }
    }
}
