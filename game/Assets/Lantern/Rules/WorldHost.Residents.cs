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

        private Stack<Spot> WayToLamp(Spot at)
        {
            var ways = new ResidentWays(world, at, plan.Start.Y);
            Spot? goal = ResidentWays.ByLamp(plan, objects,
                spot => ResidentWays.Stands(world, spot) && ways.Distance(spot).HasValue);
            return goal is Spot to ? ways.To(to) : null;
        }

        private void WalkHome()
        {
            if (Crumb is not ResidentState it || it.Act != ResidentAct.ToLamp && it.Act != ResidentAct.Waiting)
                return;
            if (!checkWay && !it.Next.HasValue)
                return;

            Spot at = it.Feet;
            bool dropping = it.Dropping;
            double since = clock;
            bool first = true;
            while (true)
            {
                if (checkWay || wayHome != null && wayHome.Count > 0 && !ResidentWays.CanStep(world, at, wayHome.Peek(), plan.Start.Y))
                {
                    checkWay = false;
                    dropping = ResidentWays.Drops(world, at, dropping);
                    wayHome = dropping || !ResidentWays.Clear(world, at) ? null : WayToLamp(at);
                }
                if (wayHome != null && wayHome.Count == 0)
                {
                    if (it.Act != ResidentAct.Waiting || at != it.Feet)
                        TellBaker(new ResidentState(it.Kind, ResidentAct.Waiting, at));
                    return;
                }

                Spot? step;
                if (wayHome != null)
                    step = wayHome.Peek();
                else if (ResidentWays.Clear(world, at))
                    step = ResidentWays.DownOrOff(world, at, plan.Start.Y, dropping);
                else
                    step = ResidentWays.Escape(world, at);
                if (step?.Y < 0 || step == null && !ResidentWays.Clear(world, at))
                {
                    TellBaker(new ResidentState(it.Kind, ResidentAct.Fallen, at, fellOn: rooms.Day));
                    return;
                }

                // A changed route may still start with the same step. Keep the time already spent on it.
                if (first && step == it.Next)
                    since = it.Since;
                if (step == null || clock < since + ResidentState.StepSeconds)
                {
                    if (at != it.Feet || step != it.Next || dropping != it.Dropping || it.Act != ResidentAct.ToLamp)
                        TellBaker(new ResidentState(it.Kind, ResidentAct.ToLamp, at, next: step,
                            since: step.HasValue ? since : 0, dropping: dropping));
                    return;
                }
                first = false;
                at = step.Value;
                since += ResidentState.StepSeconds;
                if (wayHome == null)
                    checkWay = true;
                else
                    wayHome.Pop();
            }
        }

        private void TellBaker(ResidentState now)
        {
            residents.Set(now);
            TellEverybody(AboutResident(now));
            if (now.Act != ResidentAct.ToLamp)
                SaveResidents();
        }

        private Refusal MayWake(Guest guest, Body from, Spot feet)
        {
            if (Crumb is not ResidentState it || it.Act != ResidentAct.Stopped || it.Feet != feet
                || objects[feet]?.Kind != ObjectKind.Crumb || !guest.IsOfTheHost && !guest.Has(Chunk.Of(feet)))
                return Refusal.NothingThere;
            if (!guest.Stands || guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            if (!WakeThread.Aim(world, from, feet, guest.IsOfTheHost ? null : guest.Has).HasValue)
                return Refusal.HoldsNoThread;
            return guest.Life.Light < 1 ? Refusal.NoLight : Refusal.None;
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
                Refusal why = guest.Seen is Body from ? MayWake(guest, from, feet) : Refusal.TooFar;
                if (why != Refusal.None)
                {
                    // Tell the holder why before everybody hears the ending. Their own PC can answer at once.
                    if (why == Refusal.NoLight)
                        TellDone(guest, hold.Number, why);
                    if (guest.ThreadNumber == hold.Number)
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
