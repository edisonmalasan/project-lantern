namespace Lantern.Rules
{
    // The letter of the Lost Postman that is a map (#96): docs/sandbox/ticket-postman.md, section 4.
    public sealed partial class WorldHost
    {
        private readonly NamedChests named = new NamedChests();

        // NotNeeded if one is named already or none is left. Their PC knows which of the two it is.
        private Refusal NameChest(Asked asked)
        {
            SavedCharacter who = asked.Guest.Who;
            if (named.Of(who.Id) != null
                || !(NamedChests.Nearest(objects, finds, who.Id, asked.Seen.X, asked.Seen.Y) is Spot chest))
                return Refusal.NotNeeded;
            named.Name(who.Id, chest);
            TellNamedChest(asked.Guest);
            return Refusal.None;
        }

        // For whoever comes in, too.
        private void TellNamedChest(Guest guest)
        {
            Spot? chest = named.Of(guest.Who.Id);
            guest.Send(Messages.Write(MessageKind.ChestNamed, writer =>
            {
                writer.Write(chest != null);
                if (chest != null)
                    Messages.Write(writer, chest.Value);
            }));
        }
    }
}
