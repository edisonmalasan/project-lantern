using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        /// <summary>Ask for a save after the step that wins the house and the one that finishes it.</summary>
        public event Action HouseChanged;

        private void SettleHome()
        {
            if (lasting.Grounds.TryGetValue(NobodyHome.Number, out BossGround ground) && !ground.IsWhole)
                return;
            if (Everybody().Any(guest => guest.Stands && guest.Seen is Body body && home.WouldCatch(body))
                || Mobs.Any(home.WouldCatch))
                return;

            var changed = new List<Spot>();
            var chunks = new HashSet<Chunk>();
            Spot floor = new Spot(home.Inside.X, home.Inside.Y);
            // Decide support against the finished floor and walls. A lamp on a new back wall can stay.
            foreach (Spot at in SpotsOf(home.Whole))
            {
                Block block = world[at];
                bool inside = home.Inside.Contains(at);
                bool open = inside || at.Y >= floor.Y && at.Y < floor.Y + 2;
                if (block.IsPlaced)
                    loose.Add(Item.Dug(block), floor);
                Block after = open ? block.Dug() : new Block(BlockKind.Timber).InFrontOf(block);
                if (inside && !WallType.Of(block.Wall).IsBuilt)
                    after = after.Walled(WallKind.BuiltTimber);
                if (after.Equals(block))
                    continue;
                world[at] = after;
                changed.Add(at);
            }

            WorldObject[] things = SpotsOf(home.Whole).Select(at => objects[at]).Where(it => it != null).Distinct().ToArray();
            foreach (WorldObject it in things)
            {
                if (it.IsOfTheWorld)
                    continue;
                if (it.Kind != ObjectKind.Door && it.Spots.All(home.Inside.Contains) && objects.IsHeldAt(it.Type, it.Spot))
                    continue;
                ReturnHomeObject(it, floor);
                chunks.Add(Chunk.Of(it.Spot));
            }
            foreach (int side in new[] { 0, 1 })
            {
                MoveOutOfTheWay(side);
                int x = side == 0 ? home.Inside.X - 1 : home.Inside.Right + 1;
                PutInHome(ItemKind.Door, new Spot(x, floor.Y), chunks);
            }

            var kept = new HashSet<int>();
            foreach (WorldObject it in SpotsOf(home.Inside).Select(at => objects[at]).Where(it => it != null).Distinct())
                if (PieceOf(it) is HomePiece piece)
                    kept.Add(piece.Slot);
            if (!kept.Contains(1))
                Supply(ItemKind.Table, 9, chunks);
            if (!kept.Contains(0))
                Supply(ItemKind.Lamp, 8, chunks);
            if (!kept.Contains(2))
                Supply(ItemKind.Chair, 11, chunks);

            lasting.HasLeft(NobodyHome.Number);
            BossKeeps(NobodyHome.Number);
            foreach (Spot at in changed)
                Changed(at);
            foreach (Chunk chunk in chunks)
                TellObjects(chunk);
            TellDoors();
            SetBoss(BossNow(NobodyHome.Number).Value.With(0, 0));
            HouseChanged?.Invoke();
        }

        private void PutInHome(ItemKind kind, Spot at, HashSet<Chunk> chunks)
        {
            objects.Put(new WorldObject(kind, at));
            chunks.Add(Chunk.Of(at));
        }

        // Leave the inside doorstep at either end free. Try the drawn place before the first fit from the left.
        private void Supply(ItemKind kind, int column, HashSet<Chunk> chunks)
        {
            ObjectType type = ObjectType.Of(kind);
            bool Fits(Spot at) => objects.HasRoomFor(type, at) && objects.IsHeldAt(type, at);
            Spot drawn = new Spot(home.Whole.X + column, home.Inside.Y);
            if (Fits(drawn))
            {
                PutInHome(kind, drawn, chunks);
                return;
            }
            for (int x = home.Inside.X + 1; x + type.Width <= home.Inside.Right; x++)
            {
                var at = new Spot(x, home.Inside.Y);
                if (Fits(at))
                {
                    PutInHome(kind, at, chunks);
                    return;
                }
            }
            loose.Add(new Stack(kind, 1), drawn);
        }
    }
}
