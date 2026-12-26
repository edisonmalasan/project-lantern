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
        // Give a refused request time, but a smaller stack means somebody has taken some already.
        private readonly Dictionary<int, (double At, int Count)> asked = new Dictionary<int, (double, int)>();
        private readonly List<int> expired = new List<int>();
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

            expired.Clear();
            foreach (var request in asked)
                if (time - request.Value.At >= LooseItems.ThrowerWaits
                    || !guest.Loose.TryGetValue(request.Key, out LooseThing left) || left.Stack.Count < request.Value.Count)
                    expired.Add(request.Key);
            foreach (int id in expired)
                asked.Remove(id);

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
                if (asked.ContainsKey(one.Key))
                    continue;
                if (after.Add(one.Value.Stack) == one.Value.Stack)
                    isFull = true;
                else
                {
                    asked[one.Key] = (time, one.Value.Stack.Count);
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
