using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Things that lie loose fly to whoever stands near (screens-and-controls.md, Picking up). This is the player's own
    /// PC saying which of them to ask the Host for; the Host says who gets a thing. Call Step in every step.
    /// </summary>
    public sealed class PickingUp
    {
        private readonly WorldGuest guest;
        private readonly SavedCharacter character;
        // When each was asked for last, by this clock. What the Host refuses is not asked again at once.
        private readonly Dictionary<int, double> asked = new Dictionary<int, double>();
        private double time;
        private bool saidFull;

        public PickingUp(WorldGuest guest, SavedCharacter character)
        {
            this.guest = guest ?? throw new ArgumentNullException(nameof(guest));
            this.character = character ?? throw new ArgumentNullException(nameof(character));
        }

        /// <summary>
        /// seconds: since the step before. It gives NoRoom when something within reach does not fit into the bag: once,
        /// until a place has been free again.
        /// </summary>
        public Refusal Step(double seconds, Body player)
        {
            time += seconds;
            if (!guest.IsIn || !guest.Lives.TryGetValue(guest.Player, out LifeNow life) || life.State != LifeState.Stands)
                return Refusal.None;

            // For the Host's own player an answer comes before asking is over, and takes a thing out of the list.
            KeyValuePair<int, LooseThing>[] loose = guest.Loose.ToArray();
            // The bag as it will be: what is on its way takes its room first.
            Bag after = character.Bag.Copy();
            foreach (KeyValuePair<int, LooseThing> one in loose)
                if (guest.IsPickingUp(one.Key))
                    after.Add(one.Value.Stack);
            if (Enumerable.Range(Bag.ToolPlace + 1, Bag.Places - 1).Any(place => after[place].IsNothing))
                saidFull = false;

            bool isFull = false;
            foreach (KeyValuePair<int, LooseThing> one in loose)
            {
                if (guest.IsPickingUp(one.Key) || !player.Reaches(one.Value.Spot))
                    continue;
                // So long one does not get what one threw oneself, and no thing is asked for more often.
                if (asked.TryGetValue(one.Key, out double last) && time - last < LooseItems.ThrowerWaits)
                    continue;
                if (after.Add(one.Value.Stack) == one.Value.Stack)
                    isFull = true;
                else
                {
                    asked[one.Key] = time;
                    guest.PickUp(one.Key, player);
                }
            }
            if (!isFull || saidFull)
                return Refusal.None;
            saidFull = true;
            return Refusal.NoRoom;
        }
    }
}
