using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Nobody Home (#93, docs/sandbox/ticket-nobody-home.md). The Host drives him by itself: nobody has to wake him.
    public sealed partial class WorldHost
    {
        // Null in a World without his house.
        private NobodyHouse home;
        private BossFight homeFight;
        // For each doorway, whether its shutter is down in the fight that is on.
        private readonly bool[] isShut = new bool[2];

        /// <summary>
        /// Whether no new Mob may appear with this body, because a house that fights keeps them out. Ask it beside
        /// MobSpawning.MayAppear. One that is inside already stays.
        /// </summary>
        public bool KeepsMobsOut(Body mob) => IsHomeFighting && home.Holds(mob);

        private bool IsHomeFighting => home != null && homeFight.Phase == BossPhase.Fighting;

        private void FindHome()
        {
            bool isWon = lasting.WasBeaten(NobodyHome.Number);
            home = NobodyHouse.Find(world, plan, isWon && !lasting.IsStillToLeave(NobodyHome.Number));
            if (home == null)
                return;
            homeFight = new BossFight(home.Holds, NobodyHome.HealsAfter);
            SetBoss(new BossState(NobodyHome.Number, home.Whole, isWon ? BossPhase.Beaten : BossPhase.Waiting, clock, 1, 0, 0));
        }

        private void StepHome()
        {
            if (home == null || lasting.WasBeaten(NobodyHome.Number))
                return;
            List<BossPlayer> players = guests.Where(one => one.Value.Who != null && one.Value.Seen != null)
                .Select(one => new BossPlayer(one.Key, one.Value.Seen.Value, !one.Value.Stands)).ToList();
            if (homeFight.Phase == BossPhase.Waiting)
            {
                // In the Dim; and at any hour once somebody has met him.
                if ((lasting.Clock.IsDim || lasting.HasMet(NobodyHome.Number))
                    && players.Any(player => !player.IsDown && home.Wakes(player.Body)) && homeFight.Begin(players))
                    HomeShuts();
            }
            else
                HomeGoesOn(homeFight.Look(clock, players));
            if (IsHomeFighting)
                ShutWhatIsClear();
        }

        private void HomeShuts()
        {
            lasting.Met(NobodyHome.Number);
            for (int side = 0; side < isShut.Length; side++)
            {
                isShut[side] = false;
                // The back wall and the air: all that goes back after the fight.
                BossFightsOn(NobodyHome.Number, home.Gaps[side]);
            }
            SetBoss(new BossState(NobodyHome.Number, home.Whole, BossPhase.Fighting, clock, homeFight.Players, 0, 0));
            BossFills(NobodyHome.Number, home.Inside);
        }

        private void HomeGoesOn(BossNews news)
        {
            BossState now = BossNow(NobodyHome.Number).Value;
            if (news == BossNews.Joined)
                SetBoss(now.For(homeFight.Players));
            else if (news == BossNews.Healed || news == BossNews.CanBeWoken)
                SetBoss(now.In(BossPhase.Waiting, clock));
            else if (news == BossNews.Lost)
            {
                SetBoss(now.In(BossPhase.Lost, clock));
                StartAgain(guests.Keys.Where(homeFight.IsIn).ToList(), LampNearHome());
            }
        }

        // The lit lamp that is nearest to the house. No bed: null if there is no lamp at all, and each wakes at their own.
        private Spot? LampNearHome()
        {
            float x = home.Whole.X + home.Whole.Width / 2f, y = home.Inside.Y;
            float Far(Spot at) => (at.X - x) * (at.X - x) + (at.Y - y) * (at.Y - y);
            return objects.All.Where(it => it.Kind != ObjectKind.Bed && LastLamps.Counts(world, it))
                .OrderBy(it => Far(it.Spot)).Select(it => (Spot?)it.Spot).FirstOrDefault();
        }

        // Each doorway by itself, as soon as nobody is in it.
        private void ShutWhatIsClear()
        {
            List<Body> bodies = Everybody().Where(guest => guest.Stands && guest.Seen != null).Select(guest => guest.Seen.Value)
                .Concat(Mobs).ToList();
            for (int side = 0; side < isShut.Length; side++)
            {
                Area gap = home.Gaps[side];
                if (isShut[side] || bodies.Any(body => NobodyHouse.IsInTheWayOf(body, gap)))
                    continue;
                isShut[side] = true;
                for (int x = gap.X; x <= gap.Right; x++)
                    for (int y = gap.Y; y <= gap.Top; y++)
                    {
                        var spot = new Spot(x, y);
                        // Ground for a while, so without the placed mark: it gives nothing when it goes again.
                        world[spot] = new Block(BlockKind.Frame, wall: world[spot].Wall);
                        Changed(spot);
                    }
            }
        }

        // The doorways, from the closing step until their ground is back.
        private bool IsKeptByHome(Spot spot) =>
            home != null && home.Gaps.Any(gap => gap.Contains(spot)) && (IsHomeFighting || IsLent(spot));
    }
}
