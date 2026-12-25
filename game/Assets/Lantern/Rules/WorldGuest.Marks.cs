using System.IO;

namespace Lantern.Rules
{
    // What the Host says of what hits have left behind.
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// Everybody's counted hits, the splinters in bodies for their pictures, and whose weapon grows back. For the next swing
        /// of an Icicle ask Icicle.StrengthAt with it.
        /// </summary>
        public HitMarks Marks { get; } = new HitMarks();

        // Whether it was about these.
        private bool HearOfMarks(MessageKind kind, BinaryReader reader)
        {
            if (kind != MessageKind.Marks)
                return false;
            (HitTarget body, MarksOn marks) = Messages.ReadAll(reader, Messages.ReadMarks);
            Marks.Follow(body, marks);
            return true;
        }
    }
}
