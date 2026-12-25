using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What everybody looks like, for everybody to see (#88).
    public sealed partial class WorldHost
    {
        // Somebody comes in. If another has their colour they get the first free one, for this visit only: their character
        // keeps its own, and whoever was there first stays as they are.
        private void ShowsFace(Guest guest)
        {
            List<KeyValuePair<int, Guest>> others = guests.Where(one => one.Value != guest && one.Value.Face != null).ToList();
            Face face = guest.Who.Face;
            bool IsTaken(FlameColour colour) => others.Any(one => one.Value.Face.Value.Colour == colour);
            if (IsTaken(face.Colour))
                foreach (FlameColour colour in Enum.GetValues(typeof(FlameColour)))
                    if (!IsTaken(colour))
                    {
                        face = face.With(colour);
                        break;
                    }
            guest.Face = face;
            foreach (KeyValuePair<int, Guest> one in others)
                guest.Send(AboutFace(one.Key, one.Value.Face.Value));
            TellEverybody(AboutFace(guests.First(one => one.Value == guest).Key, face));
        }

        private static byte[] AboutFace(int player, Face face) => Messages.Write(MessageKind.Face, writer =>
        {
            writer.Write(player);
            SaveFile.Write(writer, face);
        });
    }
}
