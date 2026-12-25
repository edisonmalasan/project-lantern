using System;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private readonly PersonalChests personal = new PersonalChests();

        private void TellAllPersonal(Guest guest)
        {
            foreach (var pair in personal.All)
                if (pair.Value.Owner == guest.Who.Id)
                    TellPersonal(guest, pair.Key, pair.Value.At, PersonalNews.Here);
        }

        private void AtWater(int id, MobState arrived, Spot at, double since)
        {
            foreach (var (player, guest) in Players())
            {
                if (!guest.Stands || !(guest.Seen is Body body) || !body.IsWithin(12, arrived.X, arrived.Y))
                    continue;
                Guid key = personal.Add(guest.Who.Id, at, Roll(player, guest.Who, at, ordinary: true));
                personal.All[key].Left -= since;
                TellCharacter(guest); // The roll may have changed their bad luck.
                if (personal.All[key].Left > 1e-8)
                    TellPersonal(guest, key, at, PersonalNews.Here);
                else
                    personal.All.Remove(key);
            }
            // Send the final place even between the usual tenths of a second.
            foreach (Guest guest in Everybody())
                if (guest.Mobs.ContainsKey(id))
                    TellMob(guest, id);
            MobTakenAway(id);
        }

        private void ExpirePersonal(double passed)
        {
            if (personal.All.Count == 0)
                return;
            foreach (var pair in personal.All.ToArray())
            {
                var entry = pair.Value;
                entry.Left -= passed;
                if (entry.Left > 1e-8)
                    continue;
                personal.All.Remove(pair.Key);
                foreach (Guest guest in Everybody())
                    if (guest.Who.Id == entry.Owner)
                        TellPersonal(guest, pair.Key, entry.At, PersonalNews.Gone);
            }
        }

        private static void TellPersonal(Guest guest, Guid key, Spot at, PersonalNews news, Chest chest = null) =>
            guest.Send(Messages.Write(MessageKind.Personal, writer =>
            {
                writer.Write(key.ToByteArray());
                Messages.Write(writer, at);
                writer.Write((byte)news);
                if (news == PersonalNews.Open)
                    writer.Write(chest.Pack());
            }));

        private void UsePersonal(Asked asked, Guid key, int slot, Thing saw)
        {
            Guest guest = asked.Guest;
            Refusal refusal = Refusal.None;
            if (!personal.All.TryGetValue(key, out var entry) || entry.Owner != guest.Who.Id)
                refusal = Refusal.NothingThere;
            else if (asked.IsFarFromThere || !asked.There.Reaches(entry.At))
                refusal = Refusal.TooFar;
            else
            {
                if (slot == byte.MaxValue)
                {
                    if (entry.Coins > 0)
                    {
                        int coins = entry.Coins;
                        entry.Coins = 0;
                        Give(asked.Player, guest, entry.At, new Loot { Coins = coins });
                    }
                }
                else if (slot >= Chest.Places || saw == null || !entry.Contents.Send(asked.Bag, Lantern.Rules.Place.InChest(slot), saw))
                    refusal = Refusal.Changed;
                TellPersonal(guest, key, entry.At, PersonalNews.Open, entry.Contents);
            }
            Finish(asked, refusal);
        }
    }
}
