using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>The kind of place a thing comes from, in the order of docs/sandbox/ticket-ask-crumb.md, section 5.</summary>
    public enum SourceKind
    {
        Sold,
        /// <summary>For Claim tickets, on a Night of Lost Things.</summary>
        Stall,
        /// <summary>For bringing lost twins together on such a Night.</summary>
        Pairs,
        /// <summary>Crumb gives it to you, for Peg.</summary>
        Quest,
        Made,
        Gather,
        Wild,
        Ground,
        MobOften,
        Boss,
        Pots,
        Chests,
        MobRare,
        Start,
        PaintPot
    }

    /// <summary>One entry in the "It comes from" row of Ask Crumb (#100).</summary>
    public readonly struct Source : IEquatable<Source>
    {
        public readonly SourceKind Kind;
        public readonly ResidentKind Seller;
        public readonly int Coins;
        /// <summary>For Stall: its price.</summary>
        public readonly int Tickets;
        /// <summary>For Made: the station, or None if made by hand.</summary>
        public readonly ItemKind Station;
        public readonly ObjectKind Object;
        public readonly MobKind Mob;
        public readonly int Boss;

        private Source(SourceKind kind, ResidentKind seller = ResidentKind.None, int coins = 0,
            ItemKind station = ItemKind.None, ObjectKind obj = ObjectKind.None, MobKind mob = MobKind.None, int boss = 0, int tickets = 0)
        {
            Kind = kind;
            Seller = seller;
            Coins = coins;
            Station = station;
            Object = obj;
            Mob = mob;
            Boss = boss;
            Tickets = tickets;
        }

        public static Source Sold(ResidentKind seller, int coins) => new Source(SourceKind.Sold, seller: seller, coins: coins);
        public static Source Stall(int tickets) => new Source(SourceKind.Stall, tickets: tickets);
        public static readonly Source Pairs = new Source(SourceKind.Pairs);
        public static readonly Source Quest = new Source(SourceKind.Quest);
        public static Source Made(ItemKind station) => new Source(SourceKind.Made, station: station);
        public static Source Gather(ObjectKind kind) => new Source(SourceKind.Gather, obj: kind);
        public static readonly Source Wild = new Source(SourceKind.Wild);
        public static readonly Source Ground = new Source(SourceKind.Ground);
        public static Source MobOften(MobKind mob) => new Source(SourceKind.MobOften, mob: mob);
        public static Source Beaten(int boss) => new Source(SourceKind.Boss, boss: boss);
        public static readonly Source Pots = new Source(SourceKind.Pots);
        public static readonly Source Chests = new Source(SourceKind.Chests);
        public static Source MobRare(MobKind mob) => new Source(SourceKind.MobRare, mob: mob);
        public static readonly Source Start = new Source(SourceKind.Start);
        public static readonly Source PaintPot = new Source(SourceKind.PaintPot);

        public bool Equals(Source other) => Kind == other.Kind && Seller == other.Seller && Coins == other.Coins
            && Station == other.Station && Object == other.Object && Mob == other.Mob && Boss == other.Boss
            && Tickets == other.Tickets;

        public override bool Equals(object other) => other is Source source && Equals(source);

        public override int GetHashCode() => HashCode.Combine(Kind, Seller, Coins, Station, Object, Mob, Boss, Tickets);

        public static bool operator ==(Source left, Source right) => left.Equals(right);
        public static bool operator !=(Source left, Source right) => !left.Equals(right);

        public override string ToString() => Kind switch
        {
            SourceKind.Sold => $"Sold({Seller}, {Coins})",
            SourceKind.Stall => $"Stall({Tickets})",
            SourceKind.Made => $"Made({Station})",
            SourceKind.Gather => $"Gather({Object})",
            SourceKind.MobOften => $"MobOften({Mob})",
            SourceKind.Boss => $"Boss({Boss})",
            SourceKind.MobRare => $"MobRare({Mob})",
            _ => Kind.ToString()
        };
    }

    /// <summary>
    /// Where every Item comes from, read from the tables that are already in the rules: docs/sandbox/ticket-ask-crumb.md,
    /// section 5 (#100, slice 1). Nothing is written by hand except what has no table of its own.
    /// </summary>
    public static class Sources
    {
        private static readonly MobKind[] AllMobs = ((MobKind[])Enum.GetValues(typeof(MobKind)))
            .Where(kind => kind != MobKind.None)
            .OrderBy(kind => (int)kind)
            .ToArray();

        private static readonly BlockType[] AllBlocks = ((BlockKind[])Enum.GetValues(typeof(BlockKind)))
            .Where(kind => kind != BlockKind.None)
            .Select(BlockType.Of)
            .ToArray();

        /// <summary>Every place this Item comes from, in the surest-first order of section 5, none twice.</summary>
        public static IReadOnlyList<Source> Of(ItemKind kind)
        {
            Item.Of(kind);
            var sources = new List<Source>();
            FindPlace[] places = ActivePlaces();

            // 1. Sold by a Resident.
            foreach (Offer offer in Prices.Sold)
                if (offer.Thing.Kind == kind)
                    Add(Source.Sold(offer.Seller, offer.Coins));

            // 1b. At the stall of the Night.
            foreach (StallGood good in Stall.Stock)
                if (good.Kind == kind)
                    Add(Source.Stall(good.Tickets));

            // 1c. Own lines: what is given for a pair of twins, and what Crumb gives for Peg.
            if (kind == ItemKind.ClaimTicket)
                Add(Source.Pairs);
            if (Item.IsBun(kind))
                Add(Source.Quest);

            // 2. Made by a recipe.
            foreach (Recipe recipe in Recipe.All)
                if (recipe.Makes.Any(one => one.Kind == kind))
                    Add(Source.Made(recipe.Station));

            // 3. A tree, a heap, an old bed, also what falls at its foot.
            foreach (Gather line in Gather.All)
                if (!line.Gives.IsNothing && line.Gives.Thing.Kind == kind && !IsWild(line)
                    || line.AtFoot is LootLine foot && foot.Item == kind)
                    Add(Source.Gather(line.Kind));

            // 4. Lies or grows there, where the object is the thing itself.
            if (Gather.All.Any(line => !line.Gives.IsNothing && line.Gives.Thing.Kind == kind && IsWild(line)))
                Add(Source.Wild);

            // 5. Natural ground.
            if (AllBlocks.Any(block => block.IsNatural && Gives(block, kind)))
                Add(Source.Ground);

            // 6. A Mob, often (1 in 3 or better).
            var rareMobs = new List<MobKind>();
            foreach (MobKind mob in AllMobs)
            {
                int rank = MobRank(mob, kind);
                if (rank == 2)
                    Add(Source.MobOften(mob));
                else if (rank == 1)
                    rareMobs.Add(mob);
            }

            // 7. A boss.
            foreach (BossPrize prize in BossPrize.All)
                if (Gives(prize, kind))
                    Add(Source.Beaten(prize.Boss));

            // 8. Pots.
            if (IsInPots(kind, places))
                Add(Source.Pots);

            // 9. Chests.
            if (IsInChests(kind, places))
                Add(Source.Chests);

            // 10. A Mob, with luck (rarer than 1 in 3).
            foreach (MobKind mob in rareMobs)
                Add(Source.MobRare(mob));

            // 11. From the start.
            if (IsFromStart(kind))
                Add(Source.Start);

            // Own line: the three painter's tools come free with a pot of paint when missing (2K-4).
            if (kind is ItemKind.Brush or ItemKind.PaintRoller or ItemKind.Scraper)
                Add(Source.PaintPot);

            // Non-natural ground counts only if nothing else gives the thing (cut sandstone).
            if (sources.Count == 0 && AllBlocks.Any(block => !block.IsNatural && Gives(block, kind)))
                Add(Source.Ground);

            return sources;

            void Add(Source source)
            {
                if (!sources.Contains(source))
                    sources.Add(source);
            }
        }

        private static bool IsWild(Gather line) =>
            !line.Gives.IsNothing && line.Kind.ToString() == line.Gives.Thing.Kind.ToString();

        private static bool Gives(BlockType block, ItemKind kind) =>
            block.Gives == kind || block.GivesAsPlatform == kind;

        private static bool IsOften(int a, int b) => a * 3 >= b;

        // 0: does not drop it. 1: rarer than 1 in 3. 2: 1 in 3 or better.
        private static int MobRank(MobKind mob, ItemKind kind)
        {
            int rank = 0;
            foreach (LootLine line in MobDrops.LinesOf(mob))
                if (line.Item == kind)
                    rank = Math.Max(rank, IsOften(line.Odds.A, line.Odds.B) ? 2 : 1);
            if (mob == MobKind.Gulp)
                foreach (GulpInside inside in GulpInside.All)
                    if (!inside.Gives.IsNothing && inside.Gives.Thing.Kind == kind)
                        rank = Math.Max(rank, IsOften(inside.Share, 100) ? 2 : 1);
            // Own lines: no table lists the Hill Ram's acorns (OwnOak), the pack's third-defeat Thigh Bone (AddPackReward) or
            // what a Cross Boot gives once in a Night.
            if (mob == MobKind.HillRam && kind == ItemKind.Acorn)
                rank = 2;
            if (mob == MobKind.CrossBoot && kind == MobDrops.CalmedBoot.Item)
                rank = 1;
            if (mob == MobKind.NobodysTracks && kind == ItemKind.ThighBone)
                rank = Math.Max(rank, 1);
            return rank;
        }

        private static bool Gives(BossPrize prize, ItemKind kind) =>
            prize.Material.Kind == kind
            || prize.Weapons.Contains(kind)
            || prize.First == kind
            || prize.Remembered == kind
            // Own line: what Great-Uncle Gulp leaves in the World after his first defeat.
            || prize.Boss == Uncle.Number && Array.IndexOf(Uncle.Swallows, kind) >= 0;

        private static FindPlace[] ActivePlaces() =>
            new[] { Finds.Roofline, Finds.UnderStreets }.Concat(Finds.Lands.Select(one => one.Place)).ToArray();

        private static bool IsInPots(ItemKind kind, FindPlace[] places)
        {
            foreach (PotRow row in Finds.PotRows)
            {
                if (row.Step > Finds.LastStep)
                    continue;
                FindPlace[] withWeight = places.Where(place => row.Weights[(int)place.Column] > 0).ToArray();
                if (withWeight.Length == 0)
                    continue;
                if (row.What == FindThing.Item && row.Item == kind)
                    return true;
                if (row.What == FindThing.SpecialShots && IsSpecialShot(kind, withWeight))
                    return true;
            }
            return false;
        }

        private static bool IsInChests(ItemKind kind, FindPlace[] places)
        {
            // Own line: their chests are placed by the World's Plan alone.
            if (kind == ItemKind.GrumpyBox || kind == ItemKind.LowNote)
                return true;
            foreach (ChestRow row in Finds.ChestRows)
            {
                if (row.Step > Finds.LastStep)
                    continue;
                bool found = row.What switch
                {
                    FindThing.Item => row.Item == kind,
                    FindThing.Metal or FindThing.FirstWorldMetal => kind == ItemKind.BrassBar,
                    FindThing.Material => places.Any(place => place.Materials.Contains(kind)),
                    FindThing.SpecialShots => IsSpecialShot(kind, places),
                    FindThing.SomethingSpecial => places.Any(place => place.Specials.Contains(kind)),
                    FindThing.RestPotion => kind == ItemKind.RestPotion,
                    _ => false
                };
                if (found)
                    return true;
            }
            return false;
        }

        private static bool IsSpecialShot(ItemKind kind, IEnumerable<FindPlace> places) =>
            Finds.SpecialShots.Contains(kind) && places.Any(place => Item.Of(kind).Stage <= Math.Max(place.Stage, 2));

        private static bool IsFromStart(ItemKind kind)
        {
            Bag start = Bag.ToStartWith();
            for (int place = 0; place < Bag.Places; place++)
                if (!start[place].IsNothing && start[place].Thing.Kind == kind)
                    return true;
            return start.Gear.Any(piece => piece.Value.Kind == kind);
        }
    }
}
