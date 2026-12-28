using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>The controls as the player reads them, from Resources/Controls.txt. The zip's PLAY-ME uses the same file.</summary>
    internal static class ControlsList
    {
        /// <summary>
        /// Each row is what it does, then keyboard and mouse, then controller; or what it does and one text for both.
        /// </summary>
        public static List<string[]> Rows(bool world = false)
        {
            var rows = new List<string[]>();
            foreach (string line in Resources.Load<TextAsset>("Controls").text.Split('\n'))
            {
                // World-only rows are comments to the fight build's PLAY-ME reader.
                const string prefix = "# World: ";
                bool forWorld = line.StartsWith(prefix, StringComparison.Ordinal);
                if (forWorld != world || !forWorld && line.StartsWith("#", StringComparison.Ordinal) || line.Trim() == "")
                    continue;
                string[] cells = (world ? line.Substring(prefix.Length) : line).Split('|');
                for (int i = 0; i < cells.Length; i++)
                    cells[i] = cells[i].Trim();
                rows.Add(cells);
            }
            return rows;
        }
    }
}
