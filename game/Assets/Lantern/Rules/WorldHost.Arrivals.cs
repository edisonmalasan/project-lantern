using System.Linq;

namespace Lantern.Rules
{
    // What a WorldSession asks of the Host.
    public sealed partial class WorldHost
    {
        // Whoever has come in from another PC stands where they would wake: by their last lamp, else by the World's first.
        internal void StandsAtItsLamp(int player, float width, float height)
        {
            if (guests.TryGetValue(player, out Guest guest) && guest.Who != null)
                Put(player, guest, Waking.Place(world, objects, lamps.Of(guest.Who.Id), width, height), MovedWhy.Woke);
        }

        internal bool IsAnyFight => IsHomeFighting || bosses.Values.Any(one => one.Now.Phase == BossPhase.Fighting);
    }
}
