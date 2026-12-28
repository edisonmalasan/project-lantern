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

        // After the Night's own step, so that at dawn he goes in the same one.
        private void StepNightPostman()
        {
            if (!IsNightRunning)
            {
                if (nightPostman is int still)
                    MobTakenAway(still);
                postmanComes = null;
                return;
            }
            // Of a World that was opened again nobody knows when its stall opened.
            postmanComes ??= (night.OpenedAt ?? clock) + NightPostman.FirstAfter;
            if (nightPostman != null || clock < postmanComes
                || WorldClock.DayLasts - lasting.Clock.IntoDay <= NightPostman.NoneInTheLast)
                return;
            if (!PostmanComes())
                postmanComes = clock + NightPostman.TriesAgain;
        }

        private bool PostmanComes()
        {
            WorldClock time = lasting.Clock;
            List<PlayerThere> players = Everybody().Where(guest => guest.Seen.HasValue).Select(guest => new PlayerThere(guest.Seen.Value,
                time.SurfacePlace, !guest.Stands || guest.Still.HasStoodStill, time.Dimness)).ToList();
            List<Spot> lamps = WarmLamps.Select(lamp => new Spot((int)lamp.X, (int)lamp.Y)).ToList();
            Mob him = Mob.Of(MobKind.LostPostman);
            // Whoever has waited longest for him comes first.
            foreach ((int _, Guest guest) in Players().OrderBy(one => one.Guest.MetPostman).ThenBy(one => one.Player).ToList())
            {
                if (!guest.Stands || guest.Still.HasStoodStill || !(guest.Seen is Body seen) || !NightPostman.MayMeet(world, stallPlot.Value, seen))
                    continue;
                List<Spot> places = NightPostman.Places(world, stallPlot.Value, seen, players, lamps).Where(at => !KeepsMobsOut(him.BodyAt(at))).ToList();
                if (places.Count == 0)
                    continue;
                Body body = him.BodyAt(places[Rolls.Pick(places.Count)]);
                guest.MetPostman = clock;
                nightPostman = MobsThere.Add(new MobState(him.Kind, body.X, body.Y, seen.X > body.X).Doing(MobAct.Goes, clock));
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
