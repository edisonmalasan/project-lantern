using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The strips of ice that Frost Gulps leave.
    public sealed partial class WorldHost
    {
        /// <summary>So many strips of one Mob are there at the most. They stay when it is beaten.</summary>
        public const int MostStrips = 3;

        // By their numbers, the oldest first.
        private readonly SortedDictionary<int, (int Mob, IceStrip Strip)> ice = new SortedDictionary<int, (int, IceStrip)>();
        private int lastIce;

        /// <summary>The strips that are there now.</summary>
        public IEnumerable<IceStrip> Ice => ice.Values.Select(one => one.Strip);

        /// <summary>
        /// This Mob's slide is over, however it ended: ice lies where it slid. Its oldest strip goes if there would be too
        /// many. One that did not get away leaves none.
        /// </summary>
        public void LeavesIce(int mob, Slide slide)
        {
            if (!(IceStrip.Of(slide, clock)?.Now(world, clock) is IceStrip strip))
                return;
            List<int> its = ice.Where(one => one.Value.Mob == mob).Select(one => one.Key).ToList();
            if (its.Count >= MostStrips)
                RemoveIce(its[0]);
            ice.Add(++lastIce, (mob, strip));
            TellEverybody(AboutIce(lastIce));
        }

        private void FreezeSpit(Blow cast)
        {
            if (CamelSpit.Frost(world, objects, cast) is IceStrip strip)
            {
                ice.Add(++lastIce, (0, strip));
                TellEverybody(AboutIce(lastIce));
            }
        }

        private void ForgetFrost(int player)
        {
            foreach (int id in ice.Where(pair => pair.Value.Strip.Maker == player).Select(pair => pair.Key).ToList())
                RemoveIce(id);
        }

        private void StepIce()
        {
            foreach (int number in ice.Keys.ToList())
            {
                (int mob, IceStrip before) = ice[number];
                if (!(before.Now(world, clock) is IceStrip strip))
                    RemoveIce(number);
                else if (!strip.Equals(before))
                {
                    ice[number] = (mob, strip);
                    TellEverybody(AboutIce(number));
                }
            }
        }

        private void RemoveIce(int number)
        {
            ice.Remove(number);
            TellEverybody(AboutIce(number));
        }

        // Whether it is still there, and then all of it.
        private byte[] AboutIce(int number) => Messages.Write(MessageKind.Ice, writer =>
        {
            writer.Write(number);
            bool isThere = ice.TryGetValue(number, out (int, IceStrip Strip) one);
            writer.Write(isThere);
            if (isThere)
                Messages.Write(writer, one.Strip);
        });

        private void TellAllIce(Guest guest)
        {
            foreach (int number in ice.Keys)
                guest.Send(AboutIce(number));
        }
    }
}
