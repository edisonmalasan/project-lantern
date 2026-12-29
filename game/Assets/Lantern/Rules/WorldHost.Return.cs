using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Sources of a hit on a Resident. None can hurt one in step 2.</summary>
    public enum ResidentAttack { Mob, CrossBoot, Blade, Boss, Trap, WorldEvent }

    public sealed partial class WorldHost
    {
        /// <summary>Other reasons to wait before a voluntary step, in addition to the live shop.</summary>
        public Func<ResidentKind, bool> ResidentBusy { get; set; }

        /// <summary>End conversations on a fall or when sent home. The shops have already closed.</summary>
        public event Action<ResidentKind> ResidentUnavailable;

        private static readonly HashSet<ResidentAttack> harmful = new HashSet<ResidentAttack>();

        public bool HitResident(ResidentKind who, ResidentAttack attack) =>
            harmful.Contains(attack) && ResidentFalls(who);

        /// <summary>Report health actually lost without falling. No step 2 attack deals such damage.</summary>
        public bool ResidentHurt(ResidentKind who, int damage)
        {
            if (!residents.All.TryGetValue(who, out ResidentState it) || !IsAwake(it) || damage <= 0)
                return false;
            CloseShops(who, ShopClosed.ResidentHit);
            return true;
        }

        private static bool IsAwake(ResidentState it) => it.Act == ResidentAct.ToLamp || it.Act == ResidentAct.Waiting
            || it.Act == ResidentAct.ToRoom || it.Act == ResidentAct.Housed;

        public bool ResidentFalls(ResidentKind who)
        {
            if (!residents.All.TryGetValue(who, out ResidentState it) || !IsAwake(it))
                return false;
            Fall(it, it.Feet);
            return true;
        }

        private Walk WalkOf(ResidentKind who)
        {
            if (!walks.TryGetValue(who, out Walk walk))
                walks.Add(who, walk = new Walk());
            return walk;
        }

        private void Fall(ResidentState it, Spot at)
        {
            ForgetPromise(WalkOf(it.Kind));
            if (it.Kind == ResidentKind.Peg)
                pegThankUntil = null;
            walks.Remove(it.Kind);
            TellBaker(new ResidentState(it.Kind, ResidentAct.Fallen, at, fellOn: rooms.Day));
        }

        // Resolve an overdue return before even the first join. Ask for its save on the first tick.
        private void ReturnOnOpening()
        {
            foreach (ResidentState it in residents.All.Values.ToArray())
                if (it.Act == ResidentAct.ReturnPending || it.Act == ResidentAct.Fallen && rooms.Day > it.FellOn)
                    saveOwed |= BringBack(it, WalkOf(it.Kind));
        }

        // No route is required. Keep the date and the assignment even when only the lamp is safe.
        private bool BringBack(ResidentState it, Walk walk, bool sentHome = false)
        {
            walk.Way = null;
            walk.StopWaiting();
            ForgetPromise(walk);
            if (it.Kind == ResidentKind.Peg)
                pegThankUntil = null;
            Spot? homeSpot = rooms.ReturnSpot(it.Kind);
            Spot? feet = homeSpot ?? ResidentWays.ByLamp(plan, objects, at => ResidentWays.Stands(world, at) && LampFree(it.Kind, at));
            walk.Check = feet.HasValue;
            if (!feet.HasValue && it.Act == ResidentAct.ReturnPending)
                return false;
            ResidentAct act = homeSpot.HasValue ? ResidentAct.Housed
                : feet.HasValue ? ResidentAct.Waiting : ResidentAct.ReturnPending;
            TellBaker(new ResidentState(it.Kind, act, feet ?? it.Feet), sentHome);
            return true;
        }

        private void SendResidentsHome(int boss, Area place)
        {
            bool InPlace(Spot feet) => place.Contains(feet) || place.Contains(new Spot(feet.X, feet.Y + 1));

            foreach (ResidentState it in residents.All.Values.ToArray())
            {
                if (!IsAwake(it) || !InPlace(it.Feet) && !(it.Next is Spot next && InPlace(next)))
                    continue;
                Walk walk = WalkOf(it.Kind);
                if (walk.HeldBy == boss)
                    continue;
                walk.HeldBy = boss;
                BringBack(it, walk, sentHome: true);
            }
        }

        private void ReleaseResidents(int boss)
        {
            foreach (Walk walk in walks.Values)
                if (walk.HeldBy == boss)
                {
                    walk.HeldBy = null;
                    walk.Check = true;
                }
        }
    }
}
