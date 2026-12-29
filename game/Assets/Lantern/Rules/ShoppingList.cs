using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What the Shopping List's Gear card has to say: names, or why there are none.</summary>
    public enum ShoppingSays
    {
        /// <summary>It is not worn, or its player has fallen: no card.</summary>
        Nothing,
        /// <summary>The first land is not counted yet.</summary>
        NotKnownYet,
        /// <summary>No Mob comes by itself in this land.</summary>
        NoListHere,
        Names,
        MetEverybody
    }

    /// <summary>
    /// Up to three Mobs of the player's current base land that this character has not met yet, shown privately on the
    /// Shopping List's Gear card (ticket-worn-finds.md, slice 2).
    /// </summary>
    public static class ShoppingList
    {
        public const int Most = 3;

        /// <summary>
        /// Mobs still to meet in this land, in the printed order of Day, Night, Below, InWeather and Rare. Empty before the
        /// first land is known, in a land with no list, or once all of it are met.
        /// </summary>
        public static IReadOnlyList<MobKind> Of(LandHere? here, Met met, MobLists lists = null)
        {
            if (met == null)
                throw new ArgumentNullException(nameof(met));
            if (!(here is LandHere land))
                return Array.Empty<MobKind>();
            MobList list = (lists ?? MobLists.Real).Of(land.Land);
            var seen = new HashSet<MobKind>();
            var remaining = new List<MobKind>(Most);
            void Take(MobKind kind)
            {
                if (remaining.Count < Most && kind != MobKind.None && seen.Add(kind) && !met.Has(kind))
                    remaining.Add(kind);
            }
            foreach (MobShare one in list.Day)
                Take(one.Kind);
            foreach (MobShare one in list.Night)
                Take(one.Kind);
            foreach (MobShare one in list.Below)
                Take(one.Kind);
            foreach ((Weather _, MobShare joins) in list.InWeather)
                Take(joins.Kind);
            foreach ((MobKind kind, MobTime[] _) in list.Rare)
                Take(kind);
            return remaining;
        }

        /// <summary>Whether Of has names in this land, and if not, why.</summary>
        public static ShoppingSays Says(LandHere? here, Met met, MobLists lists = null)
        {
            if (Of(here, met, lists).Count > 0)
                return ShoppingSays.Names;
            if (!(here is LandHere land))
                return ShoppingSays.NotKnownYet;
            MobList list = (lists ?? MobLists.Real).Of(land.Land);
            return list.Day.Length + list.Night.Length + list.Below.Length + list.InWeather.Length + list.Rare.Length == 0
                ? ShoppingSays.NoListHere : ShoppingSays.MetEverybody;
        }
    }
}
