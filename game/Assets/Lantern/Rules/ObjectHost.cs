using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Only on the Host: decides, one after the other, every request to put an object down, to take one away or to
    /// use a door, also those of the Host's own player. A thing goes from a bag into the World, or from the World
    /// among the loose Items, in one step: so it is never in both and never in neither.
    /// </summary>
    public sealed class ObjectHost
    {
        private readonly WorldObjects objects;
        private readonly LooseItems loose;
        // The last request of each player that was answered.
        private readonly Dictionary<int, int> answered = new Dictionary<int, int>();

        public ObjectHost(WorldObjects objects, LooseItems loose)
        {
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.loose = loose ?? throw new ArgumentNullException(nameof(loose));
        }

        /// <summary>
        /// player is a number of the caller's choice, bag is theirs and character the id of theirs. seen is where the
        /// Host sees that player, and others is everybody else near by, Mobs too, and never null.
        /// </summary>
        public ObjectAnswer Decide(int player, ObjectRequest request, Body seen, IEnumerable<Body> others, Bag bag, Guid character)
        {
            if (others == null)
                throw new ArgumentNullException(nameof(others));
            if (bag == null)
                throw new ArgumentNullException(nameof(bag));

            Refusal refusal = Judge(player, request, seen, others, bag, character);
            if (refusal == Refusal.None && request.What == ObjectRequest.Wish.Take)
            {
                // In front of the player lies its Item, as after digging. So a full bag loses nothing.
                Drop dropped = objects.Fall(objects[request.Spot], loose)[0];
                return new ObjectAnswer(request, refusal, null, dropped);
            }
            return new ObjectAnswer(request, refusal, objects[request.Spot]);
        }

        // Placing and doors are done here; taking away gives something back, and is done above.
        private Refusal Judge(int player, ObjectRequest request, Body seen, IEnumerable<Body> others, Bag bag, Guid character)
        {
            if (answered.TryGetValue(player, out int last) && request.Number <= last)
                return Refusal.AlreadyAnswered;
            answered[player] = request.Number;

            if (!seen.IsWithin(BlockHost.Behind, request.FromX, request.FromY))
                return Refusal.TooFar;
            var there = new Body(request.FromX, request.FromY, seen.Width, seen.Height);
            return request.What == ObjectRequest.Wish.Place
                ? Place(request, there, others, bag, character)
                : Change(request, there, others);
        }

        private Refusal Place(ObjectRequest request, Body player, IEnumerable<Body> others, Bag bag, Guid character)
        {
            ObjectType type = request.Thing == null ? null : ObjectType.Of(request.Thing.Kind);
            if (type == null)
                return Refusal.CannotBePlaced;
            Refusal refusal = objects.MayPlace(type.Kind, request.Spot, player, others);
            if (refusal != Refusal.None)
                return refusal;
            if (!bag.Use(request.BagPlace, request.Thing))
                return Refusal.NotInTheBag;
            objects.Put(new WorldObject(request.Thing, request.Spot, character));
            return Refusal.None;
        }

        private Refusal Change(ObjectRequest request, Body player, IEnumerable<Body> others)
        {
            WorldObject it = objects[request.Spot];
            if (it == null)
                return Refusal.NothingThere;
            if (!objects.Reaches(player, it, Body.Reach))
                return Refusal.TooFar;
            if (it.Kind != request.Seen)
                return Refusal.Changed;

            if (request.What == ObjectRequest.Wish.Take)
                return it.IsOfTheWorld ? Refusal.Protected
                    : it.Chest != null && !it.Chest.TakeAway() ? Refusal.NotEmpty
                    : Refusal.None;

            bool open = request.What == ObjectRequest.Wish.Open;
            if (!open && it.IsOpen && others.Append(player).Any(body => WorldObjects.IsIn(body, it.Spots)))
                return Refusal.SomebodyThere;
            it.IsOpen = open;
            objects.Changed(it);
            return Refusal.None;
        }

        /// <summary>The player has left. If they come back, their requests are counted from the start again.</summary>
        public void Forget(int player) => answered.Remove(player);
    }
}
