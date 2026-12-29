namespace Lantern.Rules
{
    // A dash with Hard Head: docs/sandbox/ticket-land-weapons.md, section 8 (#91).
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// Tells the Host that this dash started at start from (x, y) facing facesLeft. dash rises with each dash
        /// during this visit.
        /// </summary>
        public void DashHead(int dash, double start, float x, float y, bool facesLeft, Body player)
        {
            if (IsIn)
                Ask(MessageKind.DashHead, player, writer =>
                {
                    writer.Write(dash);
                    writer.Write(start);
                    writer.Write(x);
                    writer.Write(y);
                    writer.Write(facesLeft);
                });
        }
    }
}
