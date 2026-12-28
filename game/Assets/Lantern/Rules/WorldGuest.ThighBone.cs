using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<(int Player, int Use), ThighBone> bones = new Dictionary<(int, int), ThighBone>();

        /// <summary>Each throw on its own. Step a flight towards its player's hand. With a carrier draw it on that Mob.</summary>
        public IReadOnlyDictionary<(int Player, int Use), ThighBone> Bones => bones;

        /// <summary>Send simultaneous contacts together so the Host can order them before a catch.</summary>
        public void BoneHits(IEnumerable<WeaponHit> contacts, double now, Body player)
        {
            if (!IsIn)
                return;
            foreach (WeaponHit hit in contacts)
            {
                hits.Add(hit);
                if (hits.Count >= MostHits)
                    SendHits(now, player);
            }
            SendHits(now, player);
        }

        private bool HearOfBones(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.ThighBone)
                return false;
            (int player, int use, ThighBone bone) = Messages.ReadAll(reader, r =>
            {
                int maker = r.ReadInt32();
                if (!PackedRecord.ReadYesOrNo(r))
                    return (maker, r.ReadInt32(), (ThighBone)null);
                Blow blow = Messages.ReadBlow(r, maker);
                double at = Messages.ReadTime(r);
                float x = Messages.ReadNumber(r), y = Messages.ReadNumber(r);
                bool returning = PackedRecord.ReadYesOrNo(r);
                int? mob = PackedRecord.ReadYesOrNo(r) ? r.ReadInt32() : (int?)null;
                return (maker, blow.Use, new ThighBone(blow, at, x, y, returning, mob));
            });
            if (bone == null)
                bones.Remove((player, use));
            else
                bones[(player, use)] = bone;
            return true;
        }
    }
}
