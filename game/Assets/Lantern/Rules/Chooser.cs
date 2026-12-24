using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    public enum SaveSize : byte { Small, Medium, Large }

    /// <summary>
    /// One row of the list of characters or of Worlds, as numbers and reasons: the words are the screen's. What is not
    /// known is null. Health, Light, mode, bosses and lamps are not saved yet, so they are not here.
    /// </summary>
    public sealed class ChoiceRow
    {
        public Guid Id;

        /// <summary>Null if it cannot be read. Then the reason stands in its place.</summary>
        public string Name;

        /// <summary>Whole hours played, rounded down.</summary>
        public long Hours;

        /// <summary>Days of this PC's calendar since it was saved: 0 is today, 1 yesterday.</summary>
        public int? DaysAgo;

        /// <summary>Of a World.</summary>
        public SaveSize? Size;

        /// <summary>Why it cannot be chosen, or null.</summary>
        public SaveRefusal? Refusal;

        public bool CanChoose => Refusal == null;
    }

    public sealed class ChoiceList
    {
        public IReadOnlyList<ChoiceRow> Rows;

        /// <summary>The row that is chosen already, or -1: then it is "New World" or "New character".</summary>
        public int Chosen;
    }

    /// <summary>
    /// The list a player chooses from: screens-two.md, "Choosing a character and a World in step 1". Make it once when
    /// the screen opens, so that rows do not change places under the finger.
    /// </summary>
    public static class Chooser
    {
        private const int WidestSmall = 2000, WidestMedium = 3500;
        private const long SecondsOfAnHour = 3600;

        /// <param name="list">What Saves lists: Worlds or characters.</param>
        /// <param name="now">In universal time.</param>
        /// <param name="zone">Where this PC is.</param>
        public static ChoiceList Rows(IReadOnlyList<SaveInfo> list, DateTime now, TimeZoneInfo zone)
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));
            if (zone == null)
                throw new ArgumentNullException(nameof(zone));

            DateTime today = TimeZoneInfo.ConvertTimeFromUtc(now, zone).Date;
            ChoiceRow[] rows = list
                .OrderBy(info => Group(info.Refusal))
                // What cannot be read has no time, and stands after those that have one.
                .ThenByDescending(info => info.SavedAt)
                .ThenBy(info => info.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(info => info.Id)
                .Select(info => Row(info, today, zone))
                .ToArray();
            return new ChoiceList { Rows = rows, Chosen = rows.Length > 0 && rows[0].CanChoose ? 0 : -1 };
        }

        private static int Group(SaveRefusal? refusal) => refusal switch
        {
            null => 0,
            SaveRefusal.OpenElsewhere => 1,
            SaveRefusal.NewerGame => 2,
            _ => 3
        };

        private static ChoiceRow Row(SaveInfo info, DateTime today, TimeZoneInfo zone)
        {
            var row = new ChoiceRow { Id = info.Id, Refusal = info.Refusal };
            if (info.Name == null)
                return row;
            row.Name = info.Name;
            row.Hours = info.SecondsPlayed / SecondsOfAnHour;
            row.DaysAgo = Math.Max(0, (today - TimeZoneInfo.ConvertTimeFromUtc(info.SavedAt, zone).Date).Days);
            if (info.Width > 0)
                row.Size = info.Width <= WidestSmall ? SaveSize.Small
                    : info.Width <= WidestMedium ? SaveSize.Medium : SaveSize.Large;
            return row;
        }
    }
}
