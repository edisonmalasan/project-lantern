using System;
using System.IO;

namespace Lantern.Rules
{
    // The Guest has neither the last lamps nor the waiting and falling pieces. A Changed message
    // cannot tell a landing from a placement. These events travel once on the reliable, ordered line,
    // including to the Host's own player. They are never part of a Chunk or a welcome.
    internal enum WorldCue : byte
    {
        Lamp = 1,
        Trickle = 2,
        Lands = 3
    }

    public sealed partial class WorldHost
    {
        // The end of the fade in docs/sounds/first-world.json, measured from the centre of the Spot.
        private static bool HearsCue(Body listener, Spot at)
        {
            const float across = 12.5f, up = 7f, fade = 3.5f;
            float dx = Math.Abs(listener.X - (at.X + 0.5f)), dy = Math.Abs(listener.Y - (at.Y + 0.5f));
            return Math.Max(dx, dy * across / up) < across + fade;
        }

        private void TellCue(WorldCue kind, Spot at, int player = 0)
        {
            byte[] message = null;
            foreach (Guest guest in Everybody())
                if (guest.Seen is Body listener && HearsCue(listener, at))
                    guest.Send(message ??= Messages.Write(MessageKind.WorldCue, writer =>
                    {
                        writer.Write((byte)kind);
                        Messages.Write(writer, at);
                        if (kind == WorldCue.Lamp)
                            writer.Write(player);
                    }));
        }
    }

    public sealed partial class WorldGuest
    {
        /// <summary>A standing player's most recent lamp changed. Play lamp-touched only for Player.</summary>
        public event Action<int, Spot> LampTouched;

        /// <summary>The lowest Block of a piece began its half second of dust. It may yet be supported.</summary>
        public event Action<Spot> LooseTrickle;

        /// <summary>The foot of a piece came to rest, including when brought down for a save.</summary>
        public event Action<Spot> LooseLands;

        private void HearCue(BinaryReader reader)
        {
            var cue = Messages.ReadAll(reader, r =>
            {
                var kind = (WorldCue)r.ReadByte();
                Spot at = Messages.ReadSpot(r);
                return (Kind: kind, At: at, Player: kind == WorldCue.Lamp ? r.ReadInt32() : 0);
            });
            if (!World.Contains(cue.At))
                return;
            switch (cue.Kind)
            {
                case WorldCue.Lamp:
                    if (lives.TryGetValue(cue.Player, out LifeNow life) && life.State == LifeState.Stands)
                        LampTouched?.Invoke(cue.Player, cue.At);
                    break;
                case WorldCue.Trickle:
                    LooseTrickle?.Invoke(cue.At);
                    break;
                case WorldCue.Lands:
                    LooseLands?.Invoke(cue.At);
                    break;
            }
        }
    }
}
