using System;

namespace Lantern.Rules
{
    // Crumb's "What now?" (#100, docs/sandbox/ticket-ask-crumb.md, section 8): the Guests do not know enough for it.
    public sealed partial class WorldHost
    {
        private AdvicePlaces advicePlaces = new AdvicePlaces();

        /// <summary>
        /// Which places Crumb may speak of. Set it before anybody comes in: until then none is in this World, and Crumb tells of
        /// none.
        /// </summary>
        public AdvicePlaces AdvicePlaces
        {
            get => advicePlaces;
            set => advicePlaces = value ?? throw new ArgumentNullException(nameof(value));
        }
    }
}
