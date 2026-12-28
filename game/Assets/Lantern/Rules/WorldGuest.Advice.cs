using System.IO;

namespace Lantern.Rules
{
    // What the Host says of Crumb's "What now?".
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// What Crumb tells now. It comes with the welcome and again whenever it changes: nobody asks for it. Null only until
        /// then.
        /// </summary>
        public Advice Advice { get; private set; }

        /// <summary>This player's conversation with Crumb about it.</summary>
        public CrumbTalk CrumbTalk { get; }

        // Whether it was about this.
        private bool HearOfAdvice(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Advice)
                return false;
            Advice = Messages.ReadAll(reader, r =>
            {
                var line = (AdviceLine)r.ReadByte();
                var rumours = new Rumour[r.ReadByte()];
                for (int i = 0; i < rumours.Length; i++)
                    rumours[i] = (Rumour)r.ReadByte();
                // It says no to what this game does not know.
                return new Advice(line, rumours);
            });
            return true;
        }
    }
}
