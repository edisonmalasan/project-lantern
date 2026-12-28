using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        // Even the Host's own player needs the question to read the compact reply.
        private readonly Dictionary<int, PaintStroke> strokes = new Dictionary<int, PaintStroke>();

        /// <summary>The open pot and usable full pots, less what this PC already put on the ground.</summary>
        public int PaintLeft(byte colour)
        {
            if (colour == 0 || colour > Block.LastColour)
                return 0;
            int left = character.PaintPots[colour];
            Bag bag = character.Bag;
            for (int place = 1; place < Bag.Places; place++)
            {
                Stack pile = bag[place];
                if (pile.Kind == ItemKind.PaintPot && pile.Thing.Colour == colour && !bag.IsFavourite(place))
                    left += pile.Count * PaintPots.Full;
            }
            return Math.Max(0, left - (guess?.Spent(colour) ?? 0));
        }

        /// <summary>Lay one window of at most 11 by 11, with colour zero to scrape.</summary>
        public Refusal Paint(IEnumerable<Spot> spots, PaintSide side, byte colour, Body player)
        {
            if (!IsIn)
                return Refusal.Protected;
            var stroke = new PaintStroke(spots, side, colour);
            if (stroke.Spots.Any(at => !World.Contains(at) || IsUnknown(at)))
                return Refusal.Changed;
            if (!Painting.HasTool(character.Bag, colour))
                return Refusal.NotInTheBag;
            int number = NextNumber();
            if (guess != null)
            {
                Refusal why = guess.Paint(number, stroke, player);
                if (why != Refusal.None)
                    return why;
            }
            strokes.Add(number, stroke);
            Send(MessageKind.Paint, number, player, stroke.Write);
            return Refusal.None;
        }

        private void HearPaintAnswer(BinaryReader reader)
        {
            var answer = Messages.ReadAll(reader, r =>
            {
                int number = r.ReadInt32();
                if (!strokes.TryGetValue(number, out PaintStroke stroke))
                    throw new InvalidDataException("No such stroke waiting.");
                var why = (Refusal)Messages.ReadUpTo(r, (int)Refusal.NotForSale);
                byte left = Messages.ReadUpTo(r, stroke.Colour == 0 ? 0 : PaintPots.Full - 1);
                Block?[] result = why == Refusal.None ? stroke.ReadResult(r) : null;
                return (number, stroke, why, left, result);
            });
            strokes.Remove(answer.number);
            if (answer.stroke.Colour != 0)
                character.PaintPots[answer.stroke.Colour] = answer.left;
            guess?.AnswerPaint(answer.number, answer.stroke, answer.result);
            Said(answer.why);
        }

        private void HearPainted(BinaryReader reader)
        {
            PaintStroke stroke = Messages.ReadAll(reader, r => PaintStroke.Read(r, World));
            if (!stroke.Spots.Any(IsUnknown))
                guess?.Painted(stroke);
        }
    }
}
