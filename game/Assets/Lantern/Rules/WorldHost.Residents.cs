using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly WorldResidents residents;
        private bool checkPocket;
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
