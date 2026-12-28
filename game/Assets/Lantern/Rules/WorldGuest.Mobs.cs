using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // What the Host says of Mobs.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, MobState> mobs = new Dictionary<int, MobState>();

        /// <summary>The Mobs near this player, by the Host's numbers. Where they are comes ten times a second.</summary>
        public IReadOnlyDictionary<int, MobState> Mobs => mobs;

        /// <summary>This Mob is no longer in Mobs: how it was last, and why.</summary>
        public event Action<int, MobState, MobEnd> MobGone;

        /// <summary>
        /// What this player got from that Mob, or by a pair of the Night if the number is 0: so many coins, and these things. It is in their bag already, or owed to
        /// them; this is only for showing it.
        /// </summary>
        public event Action<int, int, IReadOnlyList<Stack>> Got;

        /// <summary>The wound pot finished a hop. A player who stands takes WoundPot.Push once.</summary>
        public event Action<int, MobState> PotLanded;

        // Whether it was about Mobs.
        private bool HearOfMobs(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Noose:
                    HearNoose(reader);
                    return true;
                case MessageKind.Mob:
                {
                    (int id, MobState mob) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadMob(r)));
                    bool landed = mobs.TryGetValue(id, out MobState lastPot) && WoundPot.Landed(lastPot, mob);
                    if (nooses.TryGetValue(id, out var catchNow) && (mob.Act != MobAct.Tight || mob.Since != catchNow.Since))
                        LetOut(id, catchNow.Since);
                    mobs[id] = mob;
                    SeesHimFollow(id);
                    if (landed)
                        PotLanded?.Invoke(id, mob);
                    return true;
                }
                case MessageKind.MobsMoved:
                    foreach ((int id, float x, float y, bool facesRight, int health) in Messages.ReadAll(reader, ReadMoved))
                        if (mobs.TryGetValue(id, out MobState before))
                            // Its health first: that may make it lower, and the Host has said where it is then.
                            mobs[id] = before.With(health).At(x, y, facesRight);
                    return true;
                case MessageKind.MobGone:
                {
                    (int id, MobEnd how) = Messages.ReadAll(reader, r => (r.ReadInt32(), (MobEnd)Messages.ReadUpTo(r, (int)MobEnd.Thanked)));
                    if (how == 0)
                        throw new InvalidDataException("It is gone, and not why.");
                    nooses.Remove(id);
                    escaped.Remove(id);
                    rolled.Remove(id);
                    followed.Remove(id);
                    if (mobs.Remove(id, out MobState last))
                        MobGone?.Invoke(id, last, how);
                    return true;
                }
                case MessageKind.MobHit:
                    HearMobHit(reader);
                    return true;
                case MessageKind.Got:
                {
                    (int id, Loot loot) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadLoot(r)));
                    Got?.Invoke(id, loot.Coins, loot.Things);
                    return true;
                }
                default:
                    return false;
            }
        }

        private static List<(int, float, float, bool, int)> ReadMoved(BinaryReader reader)
        {
            var moved = new List<(int, float, float, bool, int)>();
            for (int left = reader.ReadUInt16(); left > 0; left--)
                moved.Add((reader.ReadInt32(), Messages.ReadNumber(reader), Messages.ReadNumber(reader),
                    PackedRecord.ReadYesOrNo(reader), reader.ReadUInt16()));
            return moved;
        }
    }
}
