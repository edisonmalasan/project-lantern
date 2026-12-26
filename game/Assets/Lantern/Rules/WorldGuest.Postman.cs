using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>The answer for one letter. On a refusal just remove the predicted picture.</summary>
    public enum LetterAction : byte { Refused = 0, Turned = 1, Down = 2 }

    public readonly struct LetterTurn
    {
        public readonly HurtBy Throw;
        public readonly int Shot, Player;
        public readonly LetterAction Action;

        internal LetterTurn(HurtBy by, int shot, int player, LetterAction action)
        {
            Throw = by;
            Shot = shot;
            Player = player;
            Action = action;
        }

        internal byte[] Message() => Messages.Write(MessageKind.LetterTurned, Write);

        private void Write(BinaryWriter writer)
        {
            Messages.Write(writer, Throw);
            writer.Write((byte)Shot);
            writer.Write(Player);
            writer.Write((byte)Action);
        }

        internal static LetterTurn Read(BinaryReader reader)
        {
            HurtBy by = Messages.ReadHurtBy(reader);
            if (by.Of != HurtOf.Mob || by.Part != 0)
                throw new InvalidDataException("There is no throw here.");
            return new LetterTurn(by, Messages.ReadUpTo(reader, 2), reader.ReadInt32(),
                (LetterAction)Messages.ReadUpTo(reader, (int)LetterAction.Down));
        }
    }

    public sealed partial class WorldGuest
    {
        /// <summary>Draw the local swing at once. Only LetterTurned confirms whose blow it was.</summary>
        public event Action<LetterTurn> PredictLetter;
        public event Action<LetterTurn> LetterTurned;

        /// <summary>by is HurtBy.Mob of the throw. Send the bits from MothFan.Clear and the time it touched.</summary>
        public void ReturnLetter(HurtBy by, Blow blow, int mask, double touched, Body player)
        {
            if (!IsIn || mask < 1 || mask > 7 || by.Of != HurtOf.Mob || by.Part != 0)
                return;
            LetterAction action = LostPostman.Bats(Weapon.Find(blow.Weapon)) ? LetterAction.Turned : LetterAction.Down;
            for (int shot = 0; shot < 3; shot++)
                if ((mask & (1 << shot)) != 0)
                    PredictLetter?.Invoke(new LetterTurn(by, shot, Player, action));
            Ask(MessageKind.ReturnLetter, player, writer =>
            {
                writer.Write(by.Number);
                writer.Write(by.Which);
                writer.Write(blow.Use);
                writer.Write((byte)mask);
                writer.Write(touched);
            });
        }
    }
}
