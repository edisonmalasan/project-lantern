using System;
using System.Collections.Generic;
using System.IO;

namespace Lantern.Rules
{
    // How the players are, and what this one says of itself: that it was hit, and that it heals.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, LifeNow> lives = new Dictionary<int, LifeNow>();
        private int hurtsByHost;

        /// <summary>How everybody is, this player too, by the numbers of the players.</summary>
        public IReadOnlyDictionary<int, LifeNow> Lives => lives;

        /// <summary>
        /// What the Host says to a hit of this player: what it took, or 0 if it does not count. HurtOf.Host is a hurt that this
        /// PC does not know of yet: show it, and end a heal.
        /// </summary>
        public event Action<HurtBy, int> WasHurt;

        /// <summary>
        /// Something hit this player at this time, by network time. Say it once for each attack, and not while nothing hurts
        /// them. This PC shows the hit and ends a heal by itself.
        /// </summary>
        public void BeHit(HurtBy by, double struck, Body player)
        {
            if (IsIn)
                Ask(MessageKind.BeHit, player, writer =>
                {
                    Messages.Write(writer, by);
                    writer.Write(struck);
                });
        }

        /// <summary>This player holds Heal from now on. Whether it counts is in Lives; if not, this is said again there.</summary>
        public void Heal(Body player)
        {
            if (IsIn)
                Ask(MessageKind.Heal, player, writer => writer.Write(hurtsByHost));
        }

        /// <summary>What a heal costs this player if it begins here and now. This PC shows it before the Host has answered.</summary>
        public int HealCosts(Body player) => IsIn ? Armour.HealCosts(character.Bag, Objects, player) : Vitals.HealCosts;

        /// <summary>They let go of it before it was done.</summary>
        public void StopHeal(Body player)
        {
            if (IsIn)
                Ask(MessageKind.StopHeal, player, writer => { });
        }

        // Whether it was about these.
        private bool HearOfLife(MessageKind kind, BinaryReader reader)
        {
            switch (kind)
            {
                case MessageKind.Life:
                {
                    (int player, LifeNow life) = Messages.ReadAll(reader, r => (r.ReadInt32(), Messages.ReadLife(r)));
                    lives[player] = life;
                    return true;
                }
                case MessageKind.LifeGone:
                    int gone = Messages.ReadAll(reader, r => r.ReadInt32());
                    lives.Remove(gone);
                    worn.Remove(gone);
                    return true;
                case MessageKind.Worn:
                    HearOfWorn(reader);
                    return true;
                case MessageKind.Hurt:
                {
                    (HurtBy by, int damage) = Messages.ReadAll(reader, r => (Messages.ReadHurtBy(r), r.ReadInt32()));
                    if (damage < 0)
                        throw new InvalidDataException("No hit gives health.");
                    if (by.Of == HurtOf.Host)
                        hurtsByHost++;
                    WasHurt?.Invoke(by, damage);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
