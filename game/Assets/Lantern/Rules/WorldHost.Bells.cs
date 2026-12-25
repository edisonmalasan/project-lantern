using System;
using System.Linq;

namespace Lantern.Rules
{
    // The Sleepy Bells (#80): the Host steps them and tells everybody, as it does with the Helpers that walk.
    public sealed partial class WorldHost
    {
        private void StepBells(double passed)
        {
            double dt = Math.Min(passed, LongestStep);
            foreach (SleepyBells bells in Weapons.Bells.All.ToArray())
            {
                if (dt <= 0 || !guests.TryGetValue(bells.Owner, out Guest guest) || !(guest.Seen is Body seen))
                    continue;
                var near = WhatHelpersSee();
                foreach (BellHit hit in bells.Step(world, seen, guest.Stands, EnemiesNow(near), clock, dt))
                    HelperHits(near, hit.Enemy, bells.Owner, hit.Damage, new Body(hit.X, hit.Y, 0, 0), hit.FromX, fromAbove: true);
            }
        }

        // The whole list. Where they only moved on, ten times a second is enough.
        private void TellBells(Guest guest)
        {
            (int Owner, SleepyBell Bell)[] there = Weapons.Bells.All.SelectMany(all => all.Bells.Select(bell => (all.Owner, bell))).ToArray();
            (int Owner, SleepyBell Bell)[] told = guest.Bells;
            if (there.SequenceEqual(told))
                return;
            bool onlyMoved = there.Length == told.Length
                && there.Zip(told, (now, before) => now.Owner == before.Owner && now.Bell.DiffersOnlyInPlace(before.Bell)).All(same => same);
            // The Host's own player has no line that could be too full.
            if (onlyMoved && !guest.IsOfTheHost && clock < guest.BellsNext)
                return;
            guest.Bells = there;
            guest.BellsNext = clock + MobsEvery;
            guest.Send(Messages.Write(MessageKind.Bells, writer =>
            {
                writer.Write(clock);
                writer.Write((byte)(there.Length / SleepyBells.Many));
                for (int i = 0; i < there.Length; i++)
                {
                    if (i % SleepyBells.Many == 0)
                        writer.Write(there[i].Owner);
                    Messages.Write(writer, there[i].Bell);
                }
            }));
        }

        // Somebody who swings touched one on their own PC. Those that hang are for everybody where the Host has them.
        private void Ring(Asked asked, int owner)
        {
            bool rings = !asked.IsFarFromThere && !asked.Guest.Thread.IsNothing && !asked.Guest.Thread.IsWake
                && Weapons.Bells.Of(owner)?.Ring(asked.There, clock) == true;
            // As whoever kicks a friend's Kettle.
            if (rings)
                TakingPart.Helped(asked.Player, owner, clock);
            Finish(asked, rings ? Refusal.None : Refusal.NothingThere);
        }
    }
}
