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
        // The Big Sparks of this player that the Host has not answered yet, and their Light.
        private readonly List<(int Use, int Costs)> casts = new List<(int, int)>();

        /// <summary>How everybody is, this player too, by the numbers of the players.</summary>
        public IReadOnlyDictionary<int, LifeNow> Lives => lives;

        /// <summary>
        /// The Light of this player, to show and to pay with: what the Host said, less the Big Sparks that it has not
        /// answered yet.
        /// </summary>
        public int LightLeft
        {
            get
            {
                int light = lives.TryGetValue(Player, out LifeNow life) ? life.Light : 0;
                foreach ((int _, int costs) in casts)
                    light -= costs;
                return Math.Max(0, light);
            }
        }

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
            if (by.Of == HurtOf.Trap)
                struckBy.Add((by.Number, by.Which));
            if (!IsIn)
                return;
            // A knock puts them out. What the Host says of them counts again once it has heard of this.
            LitDrops = 0;
            dropChange = NextNumber();
            Ask(MessageKind.BeHit, dropChange, player, writer =>
            {
                Messages.Write(writer, by);
                writer.Write(struck);
            }, null);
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
                    if (life.State != LifeState.Stands)
                    {
                        hands.Remove(player);
                        if (player == Player)
                            ResetWornMoves();
                    }
                    if (player == Player)
                        casts.RemoveAll(one => one.Use <= life.LastCast);
                    return true;
                }
                case MessageKind.LifeGone:
                    int gone = Messages.ReadAll(reader, r => r.ReadInt32());
                    lives.Remove(gone);
                    hands.Remove(gone);
                    threads.Remove(gone);
                    confirmedHolds.Remove(gone);
                    homeSigns.Remove(gone);
                    worn.Remove(gone);
                    feet.Remove(gone);
                    faces.Remove(gone);
                    boots.Remove(gone);
                    return true;
                case MessageKind.Face:
                    HearOfFace(reader);
                    return true;
                case MessageKind.FeetAndLight:
                    HearFeet(reader);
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
                    if (damage > 0)
                        StandUp();
                    WasHurt?.Invoke(by, damage);
                    return true;
                }
                default:
                    return false;
            }
        }
    }
}
