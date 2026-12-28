using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lantern.Rules
{
    // As much of JSON as our own data files need: neither Unity nor the tests have a reader without a package. An object
    // is a Dictionary<string, object>, a list a List<object>, a number a double.
    internal static class Json
    {
        private const int Deepest = 32;

        /// <summary>Throws FormatException if the text is not one whole value.</summary>
        public static object Read(string text)
        {
            int at = 0;
            object value = Value(text, ref at, 0);
            Space(text, ref at);
            if (at != text.Length)
                throw new FormatException($"There is more behind the value, at {at}.");
            return value;
        }

        private static object Value(string text, ref int at, int depth)
        {
            if (depth > Deepest)
                throw new FormatException("It is nested too deeply.");
            Space(text, ref at);
            if (Takes(text, ref at, '{'))
            {
                var members = new Dictionary<string, object>();
                while (!Takes(text, ref at, '}'))
                {
                    if (members.Count > 0)
                        Needs(text, ref at, ',');
                    Space(text, ref at);
                    string name = Word(text, ref at);
                    Needs(text, ref at, ':');
                    if (!members.TryAdd(name, Value(text, ref at, depth + 1)))
                        throw new FormatException($"\"{name}\" is there twice.");
                }
                return members;
            }
            if (Takes(text, ref at, '['))
            {
                var items = new List<object>();
                while (!Takes(text, ref at, ']'))
                {
                    if (items.Count > 0)
                        Needs(text, ref at, ',');
                    items.Add(Value(text, ref at, depth + 1));
                }
                return items;
            }
            if (at < text.Length && text[at] == '"')
                return Word(text, ref at);
            int from = at;
            while (at < text.Length && (char.IsLetterOrDigit(text[at]) || text[at] == '-' || text[at] == '+' || text[at] == '.'))
                at++;
            string plain = text.Substring(from, at - from);
            return plain switch
            {
                "true" => true,
                "false" => false,
                "null" => null,
                _ => double.TryParse(plain, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) && double.IsFinite(number)
                    ? (object)number : throw new FormatException($"\"{plain}\" is no value, at {from}.")
            };
        }

        private static string Word(string text, ref int at)
        {
            if (at >= text.Length || text[at] != '"')
                throw new FormatException($"A word in quotes belongs at {at}.");
            var word = new StringBuilder();
            for (at++; at < text.Length; at++)
            {
                char next = text[at];
                if (next == '"')
                {
                    at++;
                    return word.ToString();
                }
                if (next == '\\')
                {
                    // Our files use no other escapes.
                    if (++at >= text.Length || text[at] != '"' && text[at] != '\\' && text[at] != '/')
                        throw new FormatException($"An escape that is not read, at {at}.");
                    next = text[at];
                }
                word.Append(next);
            }
            throw new FormatException("A word has no end.");
        }

        private static void Space(string text, ref int at)
        {
            while (at < text.Length && char.IsWhiteSpace(text[at]))
                at++;
        }

        private static bool Takes(string text, ref int at, char mark)
        {
            Space(text, ref at);
            if (at >= text.Length || text[at] != mark)
                return false;
            at++;
            return true;
        }

        private static void Needs(string text, ref int at, char mark)
        {
            if (!Takes(text, ref at, mark))
                throw new FormatException($"'{mark}' belongs at {at}.");
        }
    }
}
