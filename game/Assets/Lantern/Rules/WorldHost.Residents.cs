using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly WorldResidents residents;
        private bool checkPocket;
        private bool checkWay = true;
        private Stack<Spot> wayHome;
        // Acceptance order decides ties, even when two holds begin on the same tick.
        private readonly List<(int Player, int Number, double Due)> waking = new List<(int, int, double)>();

        public ResidentState? Crumb => residents.Crumb;

        /// <summary>Ask the World's Saver for a save. Never save a thread or a half-finished step.</summary>
        public event System.Action ResidentChanged;

        // Only the change that wakes them names a rescuer. A join carries the state alone.
        private static byte[] AboutResident(ResidentState it, int? rescuer = null) =>
            Messages.Write(MessageKind.Resident, writer =>
            {
                it.Write(writer, step: true);
                if (rescuer.HasValue)
                    writer.Write(rescuer.Value);
            });

        private void TellResidents(Guest guest)
        {
            foreach (ResidentState it in residents.All.Values)
                guest.Send(AboutResident(it));
        }

        private void RetryPocket()
        {
            if (!checkPocket)
                return;
            checkPocket = false;
            if (!residents.Restore(world, objects))
                return;
            TellObjects(Chunk.Of(Crumb.Value.Feet));
            TellEverybody(AboutResident(Crumb.Value));
            SaveResidents();
        }

        private void SaveResidents() => ResidentChanged?.Invoke();

        private void WalkHome()
        {
            if (Crumb is not ResidentState it || it.Act != ResidentAct.ToLamp)
                return;
            Spot at = it.Feet;
            double since = it.Next.HasValue ? it.Since : clock;
            if (checkWay || it.Next is Spot next && !ResidentWays.CanStep(world, at, next))
            {
                checkWay = false;
                var ways = new ResidentWays(world, at);
                Spot? goal = ResidentWays.ByLamp(plan, objects,
                    spot => ResidentWays.Stands(world, spot) && ways.Distance(spot).HasValue);
                wayHome = goal is Spot to ? ways.To(to) : null;
                if (wayHome == null || wayHome.Count == 0 || wayHome.Peek() != it.Next)
                    since = clock;
            }

            // A slow tick may finish several steps. No half-step becomes a saved footing.
            while (wayHome != null && wayHome.Count != 0 && clock >= since + ResidentState.StepSeconds)
            {
                at = wayHome.Pop();
                since += ResidentState.StepSeconds;
            }
            bool arrived = wayHome != null && wayHome.Count == 0;
            Spot? step = wayHome != null && !arrived ? wayHome.Peek() : (Spot?)null;
            if (!arrived && at == it.Feet && step == it.Next)
                return;
            var now = new ResidentState(it.Kind, arrived ? ResidentAct.Waiting : ResidentAct.ToLamp, at,
                next: step, since: step.HasValue ? since : 0);
            residents.Set(now);
            TellEverybody(AboutResident(now));
            if (arrived)
                SaveResidents();
        }

        private Refusal MayWake(Guest guest, Body from, Spot feet)
        {
            if (Crumb is not ResidentState it || it.Act != ResidentAct.Stopped || it.Feet != feet
                || objects[feet]?.Kind != ObjectKind.Crumb || !guest.IsOfTheHost && !guest.Has(Chunk.Of(feet)))
                return Refusal.NothingThere;
            if (!guest.Stands || guest.Life.HealsAt.HasValue || guest.Life.Light < 1)
                return Refusal.NotYet;
            return WakeThread.Aim(world, from, feet, guest.IsOfTheHost ? null : guest.Has).HasValue
                ? Refusal.None : Refusal.HoldsNoThread;
        }

        private void StopWaking(int player, Guest guest)
        {
            if (guest.Thread.IsWake)
                EndThread(player, guest);
        }

        private void TendWakeThreads()
        {
            if (waking.Count == 0)
                return;
            foreach (var hold in waking.ToArray())
            {
                if (!guests.TryGetValue(hold.Player, out Guest guest) || guest.ThreadNumber != hold.Number
                    || !guest.Thread.IsWake)
                    continue;
                Spot feet = guest.Thread.Spot;
                if (guest.Seen is not Body from || MayWake(guest, from, feet) != Refusal.None)
                {
                    EndThread(hold.Player, guest);
                    continue;
                }
                if (clock < hold.Due)
                    continue;

                guest.Life.Throw(1);
                var awake = new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, feet);
                residents.Set(awake);
                objects.Remove(objects[feet]);
                EndThreadsOn(ThreadEnd.OnObject(feet));
                TellLives();
                TellObjects(Chunk.Of(feet));
                TellEverybody(AboutResident(awake, hold.Player));
                SaveResidents();
                return;
            }
        }
    }
}
