using System.IO;

namespace Lantern.Rules
{
    internal enum HomeAction : byte { Begin = 1, Cancel = 2, Held = 3, Rest = 4 }
    public enum HomeSign : byte { Clear = 0, Lamp = 1, Bed = 2 }

    // One private answer or one sign for friends. Read the whole packet before changing either.
    internal readonly struct HomeMessage
    {
        public readonly ushort Stay;
        public readonly int Number;
        public readonly HomeResult Result;
        public readonly int Seconds;
        public readonly HomeSign? Sign;

        private HomeMessage(ushort stay, int number, HomeResult result, int seconds, HomeSign? sign = null)
        {
            Stay = stay;
            Number = number;
            Result = result;
            Seconds = seconds;
            Sign = sign;
        }

        /// <summary>The hold goes on, and this is where to. Every other answer ends it.</summary>
        public bool IsPreview => Result is HomeResult.Lamp or HomeResult.Bed or HomeResult.MissedBed;

        public static byte[] Answer(ushort stay, int number, HomeResult result, int seconds) =>
            Messages.Write(MessageKind.HomeAnswer, writer =>
            {
                writer.Write((byte)1);
                writer.Write(stay);
                writer.Write(number);
                writer.Write((byte)result);
                if (result == HomeResult.Hit)
                    writer.Write((byte)seconds);
            });

        public static byte[] Picture(int player, HomeSign sign) =>
            Messages.Write(MessageKind.HomeAnswer, writer =>
            {
                writer.Write((byte)2);
                writer.Write(player);
                writer.Write((byte)sign);
            });

        public static HomeMessage Read(BinaryReader reader)
        {
            byte tag = reader.ReadByte();
            if (tag == 2)
                return new HomeMessage(0, reader.ReadInt32(), HomeResult.None, 0,
                    (HomeSign)Messages.ReadUpTo(reader, (int)HomeSign.Bed));
            if (tag != 1)
                throw new InvalidDataException("Unknown home message.");
            ushort stay = reader.ReadUInt16();
            int number = reader.ReadInt32();
            var result = (HomeResult)Messages.ReadUpTo(reader, (int)HomeResult.MissedBed);
            int seconds = result == HomeResult.Hit ? reader.ReadByte() : 0;
            if (result == HomeResult.None || number <= 0 || result == HomeResult.Hit && (seconds < 1 || seconds > 5))
                throw new InvalidDataException("Invalid answer to a home request.");
            return new HomeMessage(stay, number, result, seconds);
        }
    }
}
