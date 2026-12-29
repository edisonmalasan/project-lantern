using System;

namespace Lantern.Rules
{
    // The jelly of Stay There: docs/sandbox/uncle-weapons.md, section 1. Whoever moves the Mobs hears of it here.
    public sealed partial class WorldHost
    {
        private readonly WallJelly jelly = new WallJelly();

        /// <summary>Which Mob may be stopped now, for everything that stops one.</summary>
        public MobStops MobStops { get; } = new MobStops();

        /// <summary>This Mob is pushed. Move it so, end its hop, and let it fall where the ground ends.</summary>
        public event Action<int, MobPush> MobPushed;

        /// <summary>
        /// This Mob hangs on a wall (MobAct.OnWall). Until MobLetGo it neither moves nor falls, and what it had begun is
        /// over: the Host keeps it as it is, whatever is said of it.
        /// </summary>
        public event Action<int> MobHangs;

        /// <summary>
        /// It hangs, or sits in a jar, no longer, or nothing takes it along any more, or its spring is over: from now on move it
        /// yourself again. It falls if nothing is under it, and begins with the rest after an attack.
        /// </summary>
        public event Action<int> MobLetGo;

        private void JellyHits(int mob, Blow blow)
        {
            if (IsCaught(mob) || taken.ContainsKey(mob) || !jelly.Hit(world, mob, MobsThere[mob], clock))
                return;
            // The wall first: whom it holds is not pushed, and can be as soon as it hangs no longer.
            TendJelly();
            if (MobsThere.Has(mob) && jelly.Push(world, objects, mob, MobsThere[mob], blow.DirX, blow.DirY, clock) is MobPush push)
                MobPushed?.Invoke(mob, push);
        }

        private void TendJelly()
        {
            foreach (int mob in jelly.Watched(clock))
            {
                // Whoever heard of another may have taken it away.
                if (!MobsThere.Has(mob))
                    continue;
                if (jelly.IsLoose(world, objects, mob, clock))
                    LetGoOfWall(mob);
                else if (jelly.HangingOf(mob) is MobState hanging)
                    MobsThere.Set(mob, hanging.With(MobsThere[mob].Health));
                // His thanks are one bow, whatever still sticks to him.
                else if (!bows.ContainsKey(mob) && jelly.TryHang(world, objects, mob, MobsThere[mob], MobStops, clock))
                {
                    MobsThere.Set(mob, jelly.HangingOf(mob).Value);
                    // At once: whoever ends the noose later would take it off the wall.
                    ReleaseCamel(mob);
                    MobHangs?.Invoke(mob);
                }
            }
        }

        // Nothing if it does not hang.
        private void LetGoOfWall(int mob)
        {
            if (!(jelly.HangingOf(mob) is MobState hanging))
                return;
            jelly.LetGo(mob, MobStops, clock);
            MobsThere.Set(mob, hanging.With(MobsThere[mob].Health).Doing(MobAct.Rests, clock));
            MobLetGo?.Invoke(mob);
        }
    }
}
