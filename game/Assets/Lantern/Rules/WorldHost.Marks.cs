using System.Linq;

namespace Lantern.Rules
{
    // What hits leave behind for later ones: HitMarks. The Icicle and Camel Spit count on a body and the Thigh Bone on the thrower.
    public sealed partial class WorldHost
    {
        /// <summary>
        /// How much of the damage that BossStruck is being told of comes from a driven splinter. Nothing raises that part, such
        /// as a weak spot.
        /// </summary>
        public int DrivenIn { get; private set; }

        // It did damage. body, and how many counted: both from before the blow, which may have beaten it. newBody: another stands in its place, and has nothing on it. The fallen gain nothing.
        private void CountHit(Asked asked, Blow blow, HitTarget body, int before, bool newBody, double impact)
        {
            if (blow.Weapon == ItemKind.CamelSpit && !blow.IsBig && body.On == HitOn.Mob && asked.Guest.Stands
                && !newBody && MobsThere.Has(body.Number) && MobsThere[body.Number].Health > 0)
            {
                int count = (before + 1) % CamelSpit.Every;
                Weapons.Marks.Count(body, asked.Player, blow.Weapon, count);
                if (count == 0)
                    Mislead(body.Number, asked.Guest.SeenAt(impact), CamelSpit.Misleads, CamelSpit.Wait);
                return;
            }
            if (blow.Weapon != ItemKind.Icicle || !asked.Guest.Stands)
                return;
            HitMarks marks = Weapons.Marks;
            bool isThere = !newBody && CanBurn(body);
            bool breaks = before + 1 >= Icicle.BreaksAt;
            if (isThere)
                marks.Count(body, asked.Player, blow.Weapon, breaks ? 0 : before + 1);
            if (!breaks)
                return;
            marks.Breaks(asked.Player, blow.Weapon, clock,
                Slippery.IsInTheCold(world, Ice, asked.Seen) ? Icicle.RegrowsInTheCold : Icicle.Regrows);
            if (isThere)
                marks.Plant(body, new Splinter(asked.Player, blow.Weapon, clock, clock + Icicle.Sticks), Icicle.MostInOne);
        }

        private void TellMarks()
        {
            Weapons.Marks.Passes(clock);
            foreach (HitTarget body in Weapons.Marks.TakeChanged())
                TellEverybody(AboutMarks(body));
        }

        private void TellAllMarks(Guest guest)
        {
            foreach (HitTarget body in Weapons.Marks.Bodies.ToList())
                guest.Send(AboutMarks(body));
        }

        // All that is on this body now.
        private byte[] AboutMarks(HitTarget body) => Messages.Write(MessageKind.Marks, writer => Messages.WriteMarks(writer, body, Weapons.Marks.Of(body)));
    }
}
