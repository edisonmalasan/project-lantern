using System.Linq;

namespace Lantern.Rules
{
    internal enum ShelfAction : byte { Start = 1, Finish = 2, Take = 3 }

    public sealed partial class WorldGuest
    {
        /// <summary>Until the numbered answer arrives, leave the last confirmed state on screen.</summary>
        public bool ShelfPending => moving.Values.Any(move => move.Shelf);

        /// <summary>Look up the current copy each step. Close the page if it has gone or cannot be used here.</summary>
        public Shelf ShelfInReach(Spot spot, Body player)
        {
            WorldObject it = Objects?[spot];
            if (it?.Shelf == null || !Lives.TryGetValue(Player, out LifeNow life) || life.State != LifeState.Stands
                || Ground != null && Ground.IsUnknown(it.Spot) || !Objects.Reaches(player, it, Body.Reach))
                return null;
            return it.Shelf;
        }

        public Refusal StartBatch(Spot spot, int recipe, Body player) => AskShelf(spot, player, ShelfAction.Start, recipe);
        public Refusal FinishBatch(Spot spot, Body player) => AskShelf(spot, player, ShelfAction.Finish);
        public Refusal TakeBottles(Spot spot, Body player) => AskShelf(spot, player, ShelfAction.Take);

        private Refusal AskShelf(Spot spot, Body player, ShelfAction action, int recipe = 0)
        {
            WorldObject it = Objects?[spot];
            if (it?.Shelf == null)
                return Refusal.NothingThere;
            if (ShelfPending)
                return Refusal.TooFast;
            Ask(MessageKind.Shelf, player, writer =>
            {
                Messages.Write(writer, it.Spot);
                writer.Write(it.Shelf.Number);
                writer.Write((byte)action);
                if (action == ShelfAction.Start)
                    writer.Write(recipe);
            }, new Moving { Shelf = true });
            return Refusal.None;
        }
    }
}
