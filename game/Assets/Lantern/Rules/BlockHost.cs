using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on the Host: decides, one after the other, every request to dig or place, a Block or a back wall, also those of
    /// the Host's own player, and changes the World.
    /// </summary>
    public sealed class BlockHost
    {
        private readonly World world;
        private readonly Predicate<Spot> isProtected;
        private readonly WorldObjects objects;
        private readonly LooseItems loose;
        // The last request of each player that was answered.
        private readonly Dictionary<int, int> answered = new Dictionary<int, int>();

        /// <summary>
        /// How far a player may be from where the Host sees them. What the Host sees is older, by the way the message
        /// took and by the smoothing of the picture.
        /// </summary>
        internal const float Behind = 3f;

        /// <summary>Where natural ground gives nothing when it is dug, because it will be there again: see BossGround.</summary>
        internal Predicate<Spot> IsLent { get; set; } = spot => false;

        /// <summary>isProtected names Spots that must stay as they are, such as those under a chest.</summary>
        public BlockHost(World world, Predicate<Spot> isProtected = null)
        {
            this.world = world;
            this.isProtected = isProtected;
        }

        /// <summary>
        /// For the game: what stands in the World is protected as WorldObjects says, and what is dug out, or falls
        /// because of it, becomes a loose Item in the same step.
        /// </summary>
        public BlockHost(World world, WorldObjects objects, LooseItems loose)
            : this(world, (objects ?? throw new ArgumentNullException(nameof(objects))).IsProtected)
        {
            this.objects = objects;
            this.loose = loose ?? throw new ArgumentNullException(nameof(loose));
        }

        /// <summary>
        /// player is a number of the caller's choice. seen is where the Host sees that player, and others is everybody
        /// else near by, Mobs too, and never null.
        /// </summary>
        public BlockAnswer Decide(int player, BlockRequest request, Body seen, IEnumerable<Body> others) =>
            Decide(player, request, seen, others, doubleLooseDug: false);

        internal BlockAnswer Decide(int player, BlockRequest request, Body seen, IEnumerable<Body> others, bool doubleLooseDug)
        {
            if (others == null)
                throw new ArgumentNullException(nameof(others));

            Refusal refusal = Judge(player, request, seen, others);
            Block before = world[request.Spot];
            if (refusal != Refusal.None)
                return new BlockAnswer(request.Number, request.Spot, refusal, before);
            if (request.IsWall)
                return ChangeWall(request, before);

            world[request.Spot] = request.IsDig ? before.Dug() : before.Placed(request.Kind, request.Shape);
            return new BlockAnswer(request.Number, request.Spot, Refusal.None, world[request.Spot], before.Kind,
                request.IsDig && loose != null ? DropsOf(request.Spot, before, doubleLooseDug) : null, request.IsDig ? before.Shape : BlockShape.Full);
        }

        private BlockAnswer ChangeWall(BlockRequest request, Block before)
        {
            world[request.Spot] = before.Walled(request.Wall);
            List<Drop> drops = null;
            if (request.Wall == WallKind.None && loose != null)
            {
                drops = new List<Drop>();
                // A natural one gives nothing.
                if (WallType.Of(before.Wall).IsBuilt)
                    drops.Add(new Drop(loose.Add(new Stack(WallType.Of(before.Wall).Item, 1), request.Spot), request.Spot));
                drops.AddRange(objects.LetGoOfWall(request.Spot, loose));
            }
            return new BlockAnswer(request.Number, request.Spot, Refusal.None, world[request.Spot], drops: drops,
                cameDown: request.Wall == WallKind.None ? before.Wall : WallKind.None);
        }

        private List<Drop> DropsOf(Spot spot, Block dug, bool doubleLooseDug)
        {
            var drops = new List<Drop>();
            if (dug.IsPlaced || !IsLent(spot))
            {
                Stack doubled = doubleLooseDug && !dug.IsPlaced && !IsLent(spot) && Digging.GroundOf(dug.Kind) == Ground.Loose
                    && !Item.Dug(dug).IsNothing ? Item.Dug(dug).With(Item.Dug(dug).Count * 2) : default;
                drops.Add(new Drop(doubled.IsNothing ? loose.Add(Item.Dug(dug), spot) : loose.Add(doubled, spot), spot));
            }
            drops.AddRange(objects.LetGo(spot, loose));
            return drops;
        }

        private Refusal Judge(int player, BlockRequest request, Body seen, IEnumerable<Body> others)
        {
            if (answered.TryGetValue(player, out int last) && request.Number <= last)
                return Refusal.AlreadyAnswered;
            answered[player] = request.Number;

            if (!seen.IsWithin(Behind, request.FromX, request.FromY))
                return Refusal.TooFar;
            var there = new Body(request.FromX, request.FromY, seen.Width, seen.Height);
            if (request.IsWall)
                return JudgeWall(request, there);
            if (!request.IsDig)
                return Placing.MayPlace(world, request.Spot, request.Kind, request.Shape, there, others, isProtected);

            Refusal refusal = Digging.MayDig(world, request.Spot, request.Pick, there, isProtected);
            return refusal == Refusal.None && !IsSame(world[request.Spot], request.Seen) ? Refusal.Changed : refusal;
        }

        private Refusal JudgeWall(BlockRequest request, Body there)
        {
            if (request.Wall != WallKind.None)
                return WallPlacing.MayPlace(world, request.Spot, request.Wall, there, spot => objects != null && objects.IsWallProtected(spot));
            Refusal refusal = WallDigging.MayBreak(world, request.Spot, request.Pick, there, spot => objects != null && objects.NeedsWall(spot));
            return refusal == Refusal.None && world[request.Spot].Wall != request.Seen.Wall ? Refusal.Changed : refusal;
        }

        // A Block that an evil or a machine changed meanwhile is still the one the player saw.
        private static bool IsSame(Block a, Block b) => a.Kind == b.Kind && a.Shape == b.Shape && a.IsPlaced == b.IsPlaced;

        /// <summary>The player has left. If they come back, their requests are counted from the start again.</summary>
        public void Forget(int player) => answered.Remove(player);
    }
}
