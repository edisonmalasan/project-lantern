namespace Lantern.Rules
{
    // Back walls: docs/sandbox/ticket-back-walls.md (#89).
    public sealed partial class WorldHost
    {
        private void PlaceWall(Asked asked, Spot spot, WallKind wall)
        {
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : IsKept(spot) ? Refusal.Protected : WallBag.Take(asked.Bag.Copy(), wall);
            if (refusal != Refusal.TooFast && IsStallProtected(spot))
                refusal = Refusal.StallProtected;
            BlockAnswer answer = refusal == Refusal.None
                ? blocks.Decide(asked.Player, BlockRequest.PlaceWall(asked.Number, spot, asked.There.X, asked.There.Y, wall), asked.Seen, OthersThan(asked.Guest))
                : new BlockAnswer(asked.Number, spot, refusal, world[spot]);
            // In the same step, as for a Block.
            if (answer.Refusal == Refusal.None)
                WallBag.Take(asked.Bag, wall);
            TellBag(asked.Guest, answer.Refusal);
            Tell(asked.Guest, answer);
            if (answer.Refusal == Refusal.None)
                TellPush(asked, WorldHand.Deed.Place, spot);
        }

        private void BreakWall(Asked asked, Spot spot, WallKind saw)
        {
            int hammer = asked.Bag.PowerOf(Tool.Hammer);
            // Out of the same time as digging: they have only one pair of hands. Null without a hammer: then the rules say why.
            double takes = (WallDigging.SecondsFor(hammer) ?? 0) / WallDigging.MostInASwing;
            Refusal refusal = asked.IsTooFast || takes > asked.Guest.Digging ? Refusal.TooFast : IsKept(spot) ? Refusal.Protected : Refusal.None;
            if (refusal != Refusal.TooFast && IsStallProtected(spot))
                refusal = Refusal.StallProtected;
            BlockAnswer answer = refusal == Refusal.None
                ? blocks.Decide(asked.Player, BlockRequest.BreakWall(asked.Number, spot, asked.There.X, asked.There.Y, hammer, saw), asked.Seen, OthersThan(asked.Guest))
                : new BlockAnswer(asked.Number, spot, refusal, world[spot]);
            if (answer.Refusal == Refusal.None)
                asked.Guest.Digging -= takes;
            Tell(asked.Guest, answer);
            // All but the wall itself is what had hung on it, at the same Spot.
            if (answer.Drops.Count > (WallType.Of(answer.CameDown).IsBuilt ? 1 : 0))
                TellObjects(Chunk.Of(spot));
        }
    }
}
