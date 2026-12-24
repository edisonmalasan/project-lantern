using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum SaveSize : byte { Small, Medium, Large }

    public sealed class ChoiceRow
    {
        public Guid Id;
        public string Name;
        public long Hours;
        public int? DaysAgo;
        public SaveSize? Size;
        public SaveRefusal? Refusal;
        public bool CanChoose;
    }

    public sealed class ChoiceList
    {
        public IReadOnlyList<ChoiceRow> Rows;
        public int Chosen;
    }

    public static class Chooser
    {
        public static ChoiceList Rows(IReadOnlyList<SaveInfo> list, DateTime now, TimeZoneInfo zone) => throw new System.NotImplementedException();
    }
}
