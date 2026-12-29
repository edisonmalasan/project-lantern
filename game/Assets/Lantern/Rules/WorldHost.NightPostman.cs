using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The Lost Postman of the Night of Lost Things (#96, slice 2T-6). One at once, whoever takes him away.
    public sealed partial class WorldHost
    {
        // The number of the one who is about, and when the next one comes. That is null until this Night has begun here.
        private int? nightPostman;
        private double? postmanComes;

        // At the start of the first step of the Bright, before anything can hurt him: else a fire could still beat him,
        // at the odds of the Night, and what a friend carries would be lost.
        private void NightPostmanLeaves()
        {
            if (nightPostman is int still && !lasting.Clock.IsDim)
                MobTakenAway(still);
        }

        private void StepNightPostman()
        {
            if (!IsNightRunning)
            {
                postmanComes = null;
                return;
            }
            // Of a World that was opened again nobody knows when its stall opened.
            postmanComes ??= (night.OpenedAt ?? clock)
                + (night.FirstNightDone ? NightPostman.FirstAfter : NightPostman.InTheFirstNight);
            if (nightPostman != null || clock < postmanComes
                || WorldClock.DayLasts - lasting.Clock.IntoDay <= NightPostman.NoneInTheLast)
                return;
            if (!PostmanComes())
                postmanComes = clock + NightPostman.TriesAgain;
        }

        private bool PostmanComes()
        {
            WorldClock time = lasting.Clock;
            // Whoever has waited longest for him comes first.
            var turns = Players().Where(one => one.Guest.Seen.HasValue).OrderBy(one => one.Guest.MetPostman).ThenBy(one => one.Player)
                .Select(one => (one.Guest, There: new PlayerThere(one.Guest.Seen.Value,
                    time.SurfacePlace, !one.Guest.Stands || one.Guest.Still.HasStoodStill, time.Dimness))).ToList();
            List<PlayerThere> players = turns.Select(one => one.There).ToList();
            List<Spot> lamps = WarmLamps.Select(lamp => new Spot((int)lamp.X, (int)lamp.Y)).ToList();
            Mob him = Mob.Of(MobKind.LostPostman);
            foreach ((Guest guest, PlayerThere there) in turns)
            {
                if (!NightPostman.MayMeet(world, stallPlot.Value, there.Body))
                    continue;
                IReadOnlyList<Spot> places = LeftByTheHouse(him, NightPostman.Places(world, stallPlot.Value, there, players, lamps));
                if (places.Count == 0)
                    continue;
                Body body = him.BodyAt(places[Rolls.Pick(places.Count)]);
                guest.MetPostman = clock;
                nightPostman = MobsThere.Add(new MobState(him.Kind, body.X, body.Y, there.Body.X > body.X).Doing(MobAct.Goes, clock));
                return true;
            }
            return false;
        }

        private void NightPostmanGone(int mob)
        {
            if (mob != nightPostman)
                return;
            nightPostman = null;
            postmanComes = clock + NightPostman.NextAfter;
        }
    }
}
