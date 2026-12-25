namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly WorldResidents residents;
        private bool checkPocket;

        public ResidentState? Crumb => residents.Crumb;

        /// <summary>Ask the World's Saver for a save. Never save a thread or a half-finished step.</summary>
        public event System.Action ResidentChanged;

        private static byte[] AboutResident(ResidentState it) =>
            Messages.Write(MessageKind.Resident, writer => it.Write(writer, step: true));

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
            ResidentChanged?.Invoke();
        }
    }
}
