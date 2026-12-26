using System;

namespace Lantern.Rules
{
    /// <summary>The fixed World of the first evening.</summary>
    public static partial class FeelWorld
    {
        public static SavedWorld New(Guid id, string name) => Read(id, name, Text);

        public static SavedWorld Read(Guid id, string name, string text) => new SavedWorld(id, name, new World(200, 100));
    }
}
