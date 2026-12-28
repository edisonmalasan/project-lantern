using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>How a player gets what grows, stands and lies in a World.</summary>
    public enum GatherBy
    {
        /// <summary>One press.</summary>
        Press,
        /// <summary>One cut, which takes Gather.SecondsToCut.</summary>
        Axe,
        /// <summary>Any swing of a weapon or a tool that meets it.</summary>
        Swing
    }

    /// <summary>
    /// What one kind of object gives, one line for each kind (#83). A new plant is a line here, one in ObjectType and,
    /// if it grows again, one in Regrowth. What is used up lies there for anybody, as after digging. What is there for each
    /// player (ObjectType.IsForEach) goes to whoever takes it.
    /// </summary>
    public sealed class Gather
    {
        public static readonly IReadOnlyList<Gather> All = new[]
        {
            new Gather(ObjectKind.Tree, GatherBy.Axe, new Stack(ItemKind.Timber, 1), new LootLine(ItemKind.Chestnut, 1, 1, new Odds(1, 5, 0))),
            new Gather(ObjectKind.Lampcap, GatherBy.Press, new Stack(ItemKind.Lampcap, 1)),
            new Gather(ObjectKind.Glowbud, GatherBy.Press, new Stack(ItemKind.Glowbud, 1)),
            // Rolled for whoever breaks it and for each friend near it: Finds.Pot.
            new Gather(ObjectKind.Pot, GatherBy.Swing),
            new Gather(ObjectKind.ScrapHeap, GatherBy.Press, Finds.ScrapHeap),
            new Gather(ObjectKind.OldBed, GatherBy.Press, Finds.OldBed),
            new Gather(ObjectKind.FlatStone, GatherBy.Press, Finds.FlatStone),
            new Gather(ObjectKind.StreetLamp, GatherBy.Press, Finds.StreetLamp),
            // No thing: more health for good.
            new Gather(ObjectKind.SpareFlame, GatherBy.Press),
            new Gather(ObjectKind.Fir, GatherBy.Axe, new Stack(ItemKind.Timber, 1), new LootLine(ItemKind.FirCone, 1, 2, Odds.Always)),
            new Gather(ObjectKind.Palm, GatherBy.Axe, new Stack(ItemKind.Timber, 1)),
            new Gather(ObjectKind.Cactus, GatherBy.Axe, new Stack(ItemKind.Cactus, 1)),
            new Gather(ObjectKind.FrostMint, GatherBy.Press, new Stack(ItemKind.FrostMint, 1)),
            new Gather(ObjectKind.Saltwort, GatherBy.Press, new Stack(ItemKind.Saltwort, 1))
        };

        public readonly ObjectKind Kind;
        public readonly GatherBy By;

        /// <summary>For each of its Spots. Nothing for a pot and a spare flame.</summary>
        public readonly Stack Gives;

        /// <summary>On top, if it is cut at its foot. Null if there is no such thing.</summary>
        public readonly LootLine? AtFoot;

        public Gather(ObjectKind kind, GatherBy by, Stack gives = default, LootLine? atFoot = null)
        {
            Kind = kind;
            By = by;
            Gives = gives;
            AtFoot = atFoot;
        }

        /// <summary>Null for what gives nothing.</summary>
        public static Gather Of(ObjectKind kind) => All.FirstOrDefault(line => line.Kind == kind);

        /// <summary>
        /// How long one cut takes with an axe of this power, however much comes down. Null without an axe. The player's own PC
        /// lets that time pass and asks then.
        /// </summary>
        public static double? SecondsToCut(int axe) => axe > 0 ? 1.5 / axe : (double?)null;

        /// <summary>What lies there when so many Spots came down. isAll: down to its foot.</summary>
        public IReadOnlyList<Stack> Falls(int down, bool isAll, Rolls rolls, int luck)
        {
            var falls = new List<Stack> { Gives.With(Gives.Count * down) };
            if (isAll && AtFoot is LootLine more && rolls.Happens(more.Odds.A, more.Odds.B, luck))
                falls.Add(new Stack(more.Item, rolls.HowMany(more.Least, more.Most, luck)));
            return falls;
        }

        /// <summary>
        /// Whether this player may take, cut or break what they saw at this Spot, with an axe of this power. Whether they
        /// have taken theirs before is not asked here.
        /// </summary>
        public static Refusal May(World world, WorldObjects objects, Spot spot, ObjectKind seen, Body player, int axe)
        {
            WorldObject there = objects[spot];
            // What lies in a Block is dug out first.
            if (there == null || Of(there.Kind) == null || world[spot].Kind != BlockKind.None)
                return Refusal.NothingThere;
            if (!player.Reaches(spot))
                return Refusal.TooFar;
            if (there.Kind != seen)
                return Refusal.Changed;
            return Of(there.Kind).By == GatherBy.Axe && SecondsToCut(axe) == null ? Refusal.PickTooWeak : Refusal.None;
        }
    }
}
