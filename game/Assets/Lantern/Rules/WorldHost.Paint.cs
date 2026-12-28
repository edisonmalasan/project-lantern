using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        private Action<Asked> ReadPaint(BinaryReader reader)
        {
            PaintStroke stroke = PaintStroke.Read(reader, world);
            return asked => LayPaint(asked, stroke);
        }

        private void LayPaint(Asked asked, PaintStroke stroke)
        {
            Guest guest = asked.Guest;
            byte colour = stroke.Colour;
            IReadOnlyList<Spot> changed = Array.Empty<Spot>();
            Refusal why;
            if (asked.IsTooFast)
                why = Refusal.TooFast;
            else if (!Painting.HasTool(asked.Bag, colour))
                why = Refusal.NotInTheBag;
            else if (!guest.IsOfTheHost && stroke.Spots.Any(at => !guest.Has(Chunk.Of(at))))
                why = Refusal.Changed;
            else if (asked.IsFarFromThere)
                why = Refusal.TooFar;
            else
                (why, changed) = new Painting(world, objects, IsKept, IsLent)
                    .Apply(guest.Who, asked.There, stroke.Spots, stroke.Side, colour);

            TellBag(guest);
            guest.Send(Messages.Write(MessageKind.PaintAnswer, writer =>
            {
                writer.Write(asked.Number);
                writer.Write((byte)why);
                writer.Write(colour == 0 ? (byte)0 : guest.Who.PaintPots[colour]);
                if (why == Refusal.None)
                    stroke.WriteResult(writer, world);
            }));

            // Paint alone cannot disturb loose ground, threads or rooms. Keep one window per observer.
            if (changed.Count == 0)
                return;
            foreach (Guest other in Everybody())
            {
                if (other == guest || other.IsOfTheHost)
                    continue;
                Spot[] seen = changed.Where(at => other.Has(Chunk.Of(at))).ToArray();
                if (seen.Length != 0)
                    other.Send(Messages.Write(MessageKind.Painted, new PaintStroke(seen, stroke.Side, colour).Write));
            }
        }
    }
}
