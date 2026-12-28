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
            TellNamedChest(asked.Guest, isNews: true);
            return Refusal.None;
        }

        // 0: none is. 1: this one, as before, for whoever comes in. 2: a letter names it now.
        private void TellNamedChest(Guest guest, bool isNews = false)
        {
            Spot? chest = named.Of(guest.Who.Id);
            guest.Send(Messages.Write(MessageKind.ChestNamed, writer =>
            {
                writer.Write((byte)(chest == null ? 0 : isNews ? 2 : 1));
                if (chest != null)
                    Messages.Write(writer, chest.Value);
            }));
        }
    }
}
