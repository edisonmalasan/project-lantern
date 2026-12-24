using System.Globalization;
using System.Text;

namespace Lantern.Rules
{
    /// <summary>The number that decides a whole World.</summary>
    public static class Seed
    {
        /// <summary>
        /// The number behind what a player typed: digits are that number, any other text is mixed into one. Nothing
        /// for empty text; spaces at the ends do not count. Then the game picks a number and shows it.
        /// </summary>
        public static ulong? FromText(string text)
        {
            text = text?.Trim(' ');
            if (string.IsNullOrEmpty(text))
                return null;
            return ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong number)
                ? number
                : Mix(Encoding.UTF8.GetBytes(text));
        }

        /// <summary>FNV-1a with 64 bits: the same bytes give the same number, everywhere and for ever.</summary>
        internal static ulong Mix(byte[] bytes)
        {
            ulong mixed = 0xCBF29CE484222325;
            foreach (byte one in bytes)
                mixed = unchecked((mixed ^ one) * 0x100000001B3);
            return mixed;
        }
    }
}
