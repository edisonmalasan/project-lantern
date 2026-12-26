using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<Guid, Spot> personal = new Dictionary<Guid, Spot>();
        private readonly Dictionary<Guid, Chest> openedPersonal = new Dictionary<Guid, Chest>();

        public IReadOnlyDictionary<Guid, Spot> PersonalChests => personal;
        public Chest PersonalChest(Guid key) => openedPersonal.TryGetValue(key, out Chest chest) ? chest : null;

        public Refusal OpenPersonal(Guid key, Body player) => AskPersonal(key, player, byte.MaxValue, null);

        public Refusal TakePersonal(Guid key, int slot, Body player)
        {
            if (slot < 0 || slot >= Chest.Places || !(PersonalChest(key)?[slot].Thing is Thing thing))
                return Refusal.NothingThere;
            return AskPersonal(key, player, (byte)slot, thing);
        }

        private Refusal AskPersonal(Guid key, Body player, byte slot, Thing saw)
        {
            if (!IsIn || !personal.ContainsKey(key))
                return Refusal.NothingThere;
            Ask(MessageKind.UsePersonal, player, writer =>
            {
                writer.Write(key.ToByteArray());
                writer.Write(slot);
                if (slot != byte.MaxValue)
                    Messages.WriteSeen(writer, saw);
            });
            return Refusal.None;
        }

        private void HearPersonal(BinaryReader reader)
        {
            var (key, spot, news, chest) = Messages.ReadAll(reader, r =>
            {
                Guid address = Messages.ReadId(r);
                Spot at = Messages.ReadSpot(r);
                if (address == Guid.Empty || !World.Contains(at))
                    throw new InvalidDataException("No such personal chest.");
                var what = (PersonalNews)Messages.ReadUpTo(r, (int)PersonalNews.Open);
                return (address, at, what, what == PersonalNews.Open ? PackedChest.Read(Messages.ReadRest(r)) : null);
            });
            if (news == PersonalNews.Gone)
            {
                personal.Remove(key);
                if (openedPersonal.Remove(key, out Chest old))
                {
                    old.Become(new Chest());
                    old.TakeAway();
                }
                return;
            }
            personal[key] = spot;
            if (chest != null)
            {
                if (openedPersonal.TryGetValue(key, out Chest there))
                    there.Become(chest);
                else
                    openedPersonal.Add(key, chest);
            }
        }
    }
}
