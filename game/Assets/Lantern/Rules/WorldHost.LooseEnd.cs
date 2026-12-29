using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // A tap on the bandage, not a pull on the body. See docs/sandbox/first-lands-mobs.md.
    public sealed partial class WorldHost
    {
        private readonly Dictionary<int, double> spunAt = new Dictionary<int, double>();

        private Refusal MaySpin(Asked asked, int mob)
        {
            if (!CanBeHeld(mob))
                return Refusal.NothingThere;
            MobState it = MobsThere[mob];
            if (!(LooseEnd.Tip(world, it) is Body tip))
                return Refusal.NothingThere;
            if (IsCaught(mob) || taken.ContainsKey(mob) || it.Act == MobAct.Strikes || spunAt.TryGetValue(mob, out double began) && clock < began + LooseEnd.Again)
                return Refusal.NotYet;
            return MayReachHook(asked, tip.X, tip.Y);
        }

        private void Spin(int mob, int player)
        {
            LetGoOfWall(mob);
            if (!MobsThere.Has(mob))
                return;
            ComeLoose(mob);
            MobState hurt = MobsThere[mob].Taking(LooseEnd.Cost, clock);
            TakingPart.Hit(mob, player);
            if (hurt.Health == 0)
            {
                MobsThere.Change(mob, hurt);
                MobBeaten(mob, TakingPart.Of(mob, clock), Rolls, Luck);
                return;
            }
            spunAt[mob] = clock;
            MobsThere.Change(mob, hurt.Doing(MobAct.Spins, clock));
        }

        // The fight and its participants stay. All effects on the old body end.
        private bool WindUp(int mob, MobState it)
        {
            if (!(LooseEnd.WindsUp(world, objects, it.Room) is Spot at))
                return false;
            EndThreadsOn(ThreadEnd.OnMob(mob));
            spunAt.Remove(mob);
            mobPulledAt.Remove(mob);
            sprung.Remove(mob);
            jelly.Gone(mob);
            jars.Gone(HitTarget.Mob(mob));
            taken.Remove(mob);
            EndLineMarks(HitTarget.Mob(mob), null);
            Weapons.Marks.Gone(HitTarget.Mob(mob));
            MobStops.Gone(mob);
            fires.Out(HitTarget.Mob(mob));
            Weapons.Doors.Gone(HitTarget.Mob(mob).Enemy);
            Follow(HitTarget.Mob(mob), null);
            Body body = Mob.WoundPot.BodyAt(at);
            var pot = new MobState(it.Kind, body.X, body.Y, it.FacesRight).Doing(MobAct.WoundPot, clock);
            MobsThere.Change(mob, pot.With(Mob.WoundPot.Health));
            return true;
        }

        private void TendSpins()
        {
            foreach (int mob in spunAt.Keys.ToList())
            {
                double began = spunAt[mob];
                MobState it = MobsThere[mob];
                if (clock < began + LooseEnd.SpinFor)
                    MobsThere.Set(mob, it.Doing(MobAct.Spins, began));
                else if (it.Act == MobAct.Spins)
                    MobsThere.Set(mob, it.Doing(MobAct.Goes, clock));
                if (clock >= began + LooseEnd.Again)
                    spunAt.Remove(mob);
            }
        }
    }
}
