using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // The wire includes the session number and deadline. The file keeps only remaining play time.
    public sealed partial class Shelf
    {
        private const byte Empty = 0, BrewingNow = 1, Ready = 2;
        private const int MostStacks = 5; // two Glass, two Lampcaps and one Glowbud, even if each came separately

        internal void Write(BinaryWriter writer, bool live)
        {
            if (live)
                writer.Write(Number);
            if (Brews != null)
            {
                writer.Write(BrewingNow);
                writer.Write(Brews.Number);
                writer.Write((byte)Paid.Count);
                foreach (Stack stack in Paid)
                    WriteStack(writer, stack);
                writer.Write(live ? Until : Left);
            }
            else if (!Waiting.IsNothing)
            {
                writer.Write(Ready);
                WriteStack(writer, Waiting);
            }
            else
                writer.Write(Empty);
        }

        private static void WriteStack(BinaryWriter writer, Stack stack)
        {
            writer.Write((byte)stack.Count);
            PackedBag.Write(writer, stack.Thing);
        }

        // Only called on a new Object, before it is put into the World.
        internal void Read(BinaryReader reader, bool live)
        {
            if (live)
                Number = Messages.ReadShelfNumber(reader);
            switch (reader.ReadByte())
            {
                case Empty:
                    return;
                case BrewingNow:
                    ReadBatch(reader, live);
                    return;
                case Ready:
                    Stack bottles = ReadStack(reader);
                    if (bottles.Thing != (Thing)ItemKind.RestPotion || bottles.Count > 2)
                        throw new InvalidDataException("A Shelf holds one or two ready Rest potions.");
                    Waiting = bottles;
                    return;
                default:
                    throw new InvalidDataException("Unknown Brewing Shelf state.");
            }
        }

        private void ReadBatch(BinaryReader reader, bool live)
        {
            Recipe rest = Recipe.All.Single(recipe => recipe.IsBatch);
            if (reader.ReadInt32() != rest.Number)
                throw new InvalidDataException("Unknown Brewing Shelf recipe.");
            int count = reader.ReadByte();
            if (count > MostStacks)
                throw new InvalidDataException("Too many stacks on a Brewing Shelf.");
            var paid = new Stack[count];
            int at = 0;
            foreach (ItemCount need in rest.Needs)
            {
                int left = need.Count;
                while (left > 0)
                {
                    if (at == count)
                        throw new InvalidDataException("Missing ingredients on a Brewing Shelf.");
                    Stack stack = ReadStack(reader);
                    if (stack.Kind != need.Kind || stack.Count > left)
                        throw new InvalidDataException("Wrong ingredients on a Brewing Shelf.");
                    paid[at++] = stack;
                    left -= stack.Count;
                }
            }
            if (at != count)
                throw new InvalidDataException("Extra ingredients on a Brewing Shelf.");
            if (live)
            {
                Until = Messages.ReadTime(reader);
                Brews = rest;
                Paid = Array.AsReadOnly(paid);
                return;
            }
            double seconds = reader.ReadDouble();
            if (!(seconds > 0 && seconds <= Brewing.Seconds))
                throw new InvalidDataException("Invalid time left on a Brewing Shelf.");
            Begin(rest, Array.AsReadOnly(paid));
            Left = seconds;
        }

        private static Stack ReadStack(BinaryReader reader)
        {
            int count = reader.ReadByte(), partsLeft = Thing.MostPartsInAll;
            return new Stack(PackedBag.ReadThing(reader, ref partsLeft), count);
        }
    }
}
