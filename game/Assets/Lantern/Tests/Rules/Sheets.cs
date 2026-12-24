using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Reads the tables of the design sheets, so that a test can hold the game to them.</summary>
    internal static class Sheets
    {
        /// <summary>
        /// A file of the repository, found upwards from this very file, so that it is the same under tools/rules.py and
        /// in Unity. Where the tests run without the sources, as in a built player, the test is skipped. In the
        /// repository without the file it fails.
        /// </summary>
        public static string Read(string path, [CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, path);
                if (File.Exists(file))
                    return File.ReadAllText(file).Replace("\r\n", "\n");
                if (Directory.Exists(Path.Combine(folder.FullName, "game", "Assets")))
                    Assert.Fail($"{file} is missing.");
            }
            Assert.Ignore($"The sources are not here, so there is no {path} to compare with.");
            return null;
        }

        /// <summary>
        /// The rows of the first table from the line on that begins so, as cells without their stars. The head and the
        /// line under it are left out.
        /// </summary>
        public static List<string[]> Table(string text, string from)
        {
            var lines = text.Split('\n').SkipWhile(line => !line.StartsWith(from)).SkipWhile(line => !line.StartsWith("|"));
            List<string[]> rows = lines.TakeWhile(line => line.StartsWith("|")).Skip(2)
                .Select(line => line.Trim().Trim('|').Split('|').Select(cell => cell.Replace("*", "").Trim()).ToArray()).ToList();
            Assert.IsNotEmpty(rows, $"The table at \"{from}\" was not found.");
            return rows;
        }
    }
}
