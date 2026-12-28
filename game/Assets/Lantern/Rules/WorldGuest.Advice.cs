namespace Lantern.Rules
{
    // What the Host says of Crumb's "What now?".
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// What Crumb tells now. It comes with the welcome and again whenever it changes: nobody asks for it. Null only until
        /// then.
        /// </summary>
        public Advice Advice { get; private set; }
    }
}
