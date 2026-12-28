using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The same test for the prompt and for the Host. A bench is never looked up in WorldObjects.
    internal static class NobodySeats
    {
        internal static bool Marker(byte kind) => kind == (byte)NobodyPart.Calm || kind == (byte)NobodyPart.Spent;

        internal static Refusal Check(NobodyHouse house, WorldObjects objects, IReadOnlyList<BossPart> parts,
            int player, LifeState state, Body body, Spot seat, byte bench)
        {
            if (state != LifeState.Stands && state != LifeState.Ghost)
                return Refusal.NotYet;
            if (!house.Holds(body) || !house.Inside.Contains(seat))
                return Refusal.TooFar;

            int width, height;
            if (bench == 0)
            {
                WorldObject chair = objects[seat];
                if (chair == null || chair.Spot != seat || !chair.Type.IsRoomChair)
                    return Refusal.Changed;
                width = chair.Type.Width;
                height = chair.Height;
            }
            else
            {
                if (!parts.Any(p => p.Number == bench && p.Kind == (byte)NobodyPart.Bench && p.X == seat.X && p.Y == seat.Y))
                    return Refusal.Changed;
                width = height = 2;
            }

            int spent = 0;
            foreach (BossPart part in parts)
            {
                if (Marker(part.Kind))
                {
                    if (++spent >= 4 || part.Kind == (byte)NobodyPart.Calm || part.Sitter == player
                        || part.X == seat.X && part.Y == seat.Y)
                        return Refusal.NotYet;
                }
                if ((part.Kind == (byte)NobodyPart.TippedChair || part.Kind == (byte)NobodyPart.TippedTurnChair)
                    && part.X == seat.X + width / 2f && part.Y == seat.Y)
                    return Refusal.NotYet;
            }
            if (!house.Inside.Contains(new Spot(seat.X + width - 1, seat.Y + height - 1)))
                return Refusal.TooFar;
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    if (body.Reaches(new Spot(seat.X + x, seat.Y + y)))
                        return Refusal.None;
            return Refusal.TooFar;
        }
    }
}
